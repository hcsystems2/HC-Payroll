#!/usr/bin/env python
# Zoho Cash Advance puller — reads submissions with the existing HR-Master Forms token,
# injects new ones into the payroll cloud state as Pending (S71 queue). Dry-run by default.
# Credentials: Zoho via _credentials yamls (machine-local), payroll admin via DPAPI settings.json.
# NOTHING here prints or stores secrets. Never add logging of tokens/passwords.
import argparse, base64, ctypes, json, os, re, sys, urllib.request, urllib.error
from datetime import datetime, timedelta, timezone

REPO = r"C:\Users\User\Desktop\HR Master Automation"
SETTINGS = os.path.expanduser(r"~\AppData\Local\HCPayroll\settings.json")
FORM = "1452249000000862710"
FROM_DATE = "2026-01-01"       # audited authoritative window (HANDOFF §4)
TERMS_DEFAULT = 3              # user ruling: terms default 3
SRC = "Cash Advance Request Form"

def dpapi(b64):
    class DATA_BLOB(ctypes.Structure):
        _fields_ = [("cb", ctypes.c_ulong), ("pb", ctypes.c_void_p)]
    crypt = ctypes.windll.crypt32; kern = ctypes.windll.kernel32
    raw = base64.b64decode(b64)
    buf = ctypes.create_string_buffer(raw, len(raw))          # keep a reference alive across the call
    blob_in = DATA_BLOB(len(raw), ctypes.cast(buf, ctypes.c_void_p))
    blob_out = DATA_BLOB()
    if not crypt.CryptUnprotectData(ctypes.byref(blob_in), None, None, None, None, 1, ctypes.byref(blob_out)):
        raise RuntimeError("dpapi unlock failed")
    try: return ctypes.string_at(blob_out.pb, blob_out.cb).decode("utf-8")
    finally: kern.LocalFree(ctypes.c_void_p(blob_out.pb))

def zoho_records():
    sys.path.insert(0, REPO)
    from shared.zoho_score_source import _api_get
    recs, page = [], 1
    while page <= 20:
        st, d = _api_get(f"/forms/v1/forms/{FORM}/records?limit=100&page={page}")
        if st != 200: raise RuntimeError(f"zoho http {st}")
        got = (d.get("data") or {}).get("records") or []
        recs += got
        if len(got) < 100: break
        page += 1
    return recs

def amt(v):
    try: return round(float(re.sub(r"[^0-9.]", "", str(v)) or "0"), 2)
    except Exception: return 0.0

def build_entries(recs, state, existing_ids, start_id):
    roster = state.get("employees") or []
    def norm(s): return " ".join(str(s or "").upper().split())
    suf = {"JR", "SR", "II", "III", "IV"}
    def nlast(x):  # strip spaces/punct + generational suffix: "DE GUZMAN"=="DEGUZMAN", "LAMANILAO JR."=="LAMANILAO"
        t = re.sub(r"[^A-Z]", "", x.upper())
        for s in ("JR", "SR", "III", "II", "IV"):
            if t.endswith(s) and len(t) > len(s): t = t[:-len(s)]; break
        return t
    def nfirst(x): return re.sub(r"[^A-Z]", "", x.upper())
    from collections import defaultdict
    by_lf = defaultdict(list)
    by_email = {}
    for e in roster:
        nm = norm(e.get("name")); parts = nm.split(",", 1)
        if len(parts) == 2:
            last = nlast(parts[0]); firsttok = (parts[1].strip().split(" ") or [""])[0]
            by_lf[(last, nfirst(firsttok))].append(e["id"])
        em = str(e.get("email") or "").lower().strip()
        if em: by_email[em] = e["id"]
    out = []
    for r in recs:
        rid = str(r.get("id"))
        date = r.get("Date") or ""
        if not rid or rid in existing_ids or date < FROM_DATE: continue
        nm = r.get("Name") or {}
        last_raw = norm(nm.get("Name_Last", "")).replace(",", "").strip()
        first_raw = norm(nm.get("Name_First", "")).replace(",", "").strip()
        last, first = nlast(last_raw), nfirst((first_raw.split(" ") or [""])[0])
        full = f"{last_raw}, {first_raw}" if last_raw else first_raw
        match, amb = None, ""
        em = str(r.get("ADDED_EMAILID") or "").lower().strip()
        if em in by_email: match = by_email[em]
        elif by_lf.get((last, first)):
            c = by_lf[(last, first)]
            match = c[0] if len(c) == 1 else None
            amb = "" if len(c) == 1 else f" AMBIG:{'|'.join(map(str,c))}"
        at = r.get("ADDED_TIME") or ""
        try: recv = datetime.fromisoformat(at.replace("Z", "+00:00")).astimezone(timezone(timedelta(hours=8))).strftime("%Y-%m-%d %H:%M")
        except Exception: recv = at[:16].replace("T", " ")
        reason = (r.get("MultiLine") or "").strip()
        out.append({"id": start_id + len(out), "recv": recv, "employee": full, "match": match,
                    "amount": amt(r.get("SingleLine1")), "terms": TERMS_DEFAULT,
                    "reason": f"{reason} ({SRC} ZR{rid}){amb}", "status": "Pending", "srcIds": [rid]})
    return out

def api(base, tok, method, path, body=None):
    h = {"Content-Type": "application/json"}
    if tok: h["Authorization"] = f"Bearer {tok}"
    req = urllib.request.Request(base + path, method=method,
        data=None if body is None else json.dumps(body).encode(), headers=h)
    with urllib.request.urlopen(req, timeout=90) as r: return json.loads(r.read().decode())

def main():
    ap = argparse.ArgumentParser(); ap.add_argument("--write", action="store_true"); a = ap.parse_args()
    cfg = json.load(open(SETTINGS, encoding="utf-8"))
    base = cfg["Api"].rstrip("/"); pw = dpapi(cfg["StartupPw"])
    recs = zoho_records()
    login = api(base, None, "POST", "/api/login", {"username": cfg["User"], "password": pw})
    tok = login.get("token") or login.get("tok")
    st = api(base, tok, "GET", "/api/state")["state"] or {}
    cur = st.get("zoho") or []
    have = set()
    for z in cur:
        for s in (z.get("srcIds") or []): have.add(str(s))
        rz = z.get("reason") or ""
        m = re.search(r"ZR(\d+)", rz)
        if m: have.add(m.group(1))
    new = build_entries(recs, st, have, max([int(z.get("id") or 0) for z in cur] or [0]) + 1)
    matched = sum(1 for z in new if z["match"])
    print(f"zoho records: {len(recs)} | in-window+unseen: {len(new)} (matched {matched}, no-match {len(new)-matched}) | already in app: {len(cur)}")
    for z in new[:8]:
        print("  ", z["recv"], f'{z["employee"]:<28}', f'PHP {z["amount"]:>10.2f}', "terms", z["terms"], "->", z["match"] or "NO-MATCH", "|", z["reason"][:46])
    if len(new) > 8: print(f"   ... {len(new)-8} more")
    if not a.write: print("DRY RUN — nothing written. Use --write to inject."); return
    if not new: print("nothing new"); return
    st["zoho"] = cur + new
    st["rev"] = int(st.get("rev") or 0) + 1
    st.pop("punches", None); st.pop("pid", None)
    r = api(base, tok, "PUT", "/api/state", {"state": st, "rev": st["rev"]})
    print("PUT result:", json.dumps({k: v for k, v in r.items() if k != 'punches'}) if isinstance(r, dict) else r, "| added:", len(new))

if __name__ == "__main__":
    main()
