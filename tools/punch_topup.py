"""Diff legacy punches.csv vs cloud punch table; top up ONLY the missing rows via /api/punch/kiosk.
Chronology: kiosk rows get device='kiosk',mode='OFFICE',method='reader' (server-hardcoded).
Ordering: per (emp,date) push TIME DESCENDING so cooldownLeft diff<0 never 429s.
Dry by default; --push to send. Prints exact counts. No secrets logged."""
import sys, json, csv, time, urllib.request, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import zoho_pull as Z

SC = r"C:\Users\User\AppData\Local\hermes\cache\scratch"
PUSH = "--push" in sys.argv

def main():
    cfg = json.load(open(Z.SETTINGS, encoding="utf-8"))
    pw = Z.dpapi(cfg["StartupPw"])
    base = cfg["Api"].rstrip("/")
    tok = Z.api(base, None, "POST", "/api/login", {"username": cfg["User"], "password": pw})["token"]
    have = set()
    ps = Z.api(base, tok, "GET", "/api/punches?since=0")["punches"]
    for p in ps:
        have.add((p["emp"], p["date"], p["t"], p["type"]))
    cmap = json.load(open(SC + r"\code_map.json"))["by_code"]
    want, unmapped, badtime = [], 0, 0
    seen = set()
    for r in csv.reader(open(SC + r"\punches.csv", encoding="utf-8-sig")):
        if len(r) < 4 or not r[0].strip():
            continue
        code = r[0].strip()
        emp = cmap.get(code)
        if not emp:
            unmapped += 1
            continue
        d, tm = r[1].strip(), r[2].strip()[:5]
        typ = "IN" if r[3].strip() == "1" else "OUT"
        if len(d) != 10 or len(tm) != 5 or not tm[2] == ":" or typ not in ("IN", "OUT"):
            badtime += 1
            continue
        key = (emp, d, tm, typ)
        if key in seen:
            continue
        seen.add(key)
        if key not in have:
            want.append({"emp": emp, "date": d, "t": tm, "type": typ})
    # dedupe exact csv repeats done via seen; sort per (emp,date) by time DESC
    want.sort(key=lambda x: (x["emp"], x["date"], x["t"]), reverse=True)
    dec = [w for w in want if "2026-12-01" <= w["date"] <= "2026-12-15"]
    print(f"cloud rows {len(ps)} | legacy mapped {len(seen)} | unmapped-rows skipped {unmapped} | badtime {badtime}")
    print(f"MISSING total {len(want)} | of which Dec1-15 {len(dec)} | emps touched {len(set(w['emp'] for w in want))}")
    # cooldown-collision precheck: existing last(id-order) punch per emp/date? impossible offline,
    # but DESC order makes diff<0 vs any already-later time -> safe by construction.
    if not PUSH:
        print("DRY RUN - add --push to send. sample:", json.dumps(want[:4]))
        json.dump(want, open(SC + r"\missing.json", "w"))
        return
    t0 = time.time()
    hdr = {"Content-Type": "application/json", "Authorization": "Bearer " + tok}

    def kiosk(w):
        req = urllib.request.Request(base + "/api/punch/kiosk", data=json.dumps(w).encode(), headers=hdr, method="POST")
        try:
            with urllib.request.urlopen(req, timeout=30) as r:
                return r.status, json.loads(r.read())
        except urllib.error.HTTPError as e:
            return e.code, {}
    ok = blocked = err = 0
    for i, w in enumerate(want):
        try:
            code, _ = kiosk(w)
        except Exception as e:
            code = "EXC:" + str(e)[:60]
        if code == 200:
            ok += 1
        elif code == 429:
            blocked += 1
        else:
            err += 1
            print("ERR", code, w)
        if (i + 1) % 500 == 0:
            print(f"  {i+1}/{len(want)} ok {ok} 429 {blocked} err {err} rate {(i+1)/(time.time()-t0):.1f}/s")
    print(f"DONE pushed {ok} | 429 {blocked} | err {err} in {time.time()-t0:.0f}s")
    json.dump(want, open(SC + r"\missing.json", "w"))

main()
