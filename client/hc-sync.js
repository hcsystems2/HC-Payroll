/* HC Payroll cloud sync shim — include in the local WebView2 page BEFORE the app script.
   Config (set before loading, e.g. via WebView2 AddScriptToExecuteOnDocumentCreated or a <script>):
     window.HC_API = 'https://<your-app>.up.railway.app'; window.HC_USER = 'Admin'; window.HC_PASSWORD = '<admin password>';
   Behaviour: on load, pulls state from the cloud DB into localStorage (sync XHR, so the app boots with it);
   every app save() is pushed back (debounced); punches from phones are polled every 20 s.
   If the cloud is unreachable the app keeps working from localStorage and retries.
   Production: HC_ENV='prod', HC_API is the server. Development: HC_ENV='dev', HC_API ends in /dev (its own cloud data). */
(function () {
  var PROD = window.HC_ENV === 'prod', DEV = window.HC_ENV === 'dev';
  var KEY = PROD ? 'hcp-prod' : DEV ? 'hcp-dev' : 'hcp-wireframe-v2', API = (window.HC_API || '').replace(/\/$/, ''), PW = window.HC_PASSWORD || '', USER = window.HC_USER || 'Admin';
  var DEV_TOKEN = window.HC_DEVICE_TOKEN || '';   // syncing runs on this; the password only signs a person in to view payroll
  if (!API) return;
  var cloudEmpty = false, token = DEV_TOKEN || null, setItem = Storage.prototype.setItem, pushing = false, timer = null;
  function notice(msg, kind) {   // what the cloud link is doing, shown on the page itself
    try {
      var el = document.getElementById('hcp-notice');
      if (!el) {
        el = document.createElement('hcp-notice'); el.id = 'hcp-notice';
        el.style.cssText = 'position:fixed;left:12px;bottom:12px;z-index:99999;display:none;max-width:420px;padding:8px 12px;border-radius:8px;font:12px/1.45 system-ui,sans-serif;background:#1c1f26;color:#e8eaef;border:1px solid #3a4050;box-shadow:0 4px 16px rgba(0,0,0,.35)';
        document.documentElement.appendChild(el);
      }
      el.textContent = msg || ''; el.style.display = msg ? 'block' : 'none'; el.setAttribute('data-kind', kind || '');
    } catch (e) { }
  }
  var synced = false, hadLocal = !!localStorage.getItem(KEY);
  /* Production must never write over the cloud with something it did not get from there: not before this PC has
     seen the cloud at least once, and not while existing cloud data is still waiting to be set up (env not marked). */
  function mayPush(st) { return PROD ? (synced || hadLocal) && st.env === 'production' : !DEV || synced || hadLocal; }
  function xhr(method, path, body, async) {
    var x = new XMLHttpRequest(); x.open(method, API + path, !!async); x.setRequestHeader('Content-Type', 'application/json');
    if (token) x.setRequestHeader('Authorization', 'Bearer ' + token); if (async) x.timeout = 15000; return x;
  }
  function login() {
    if (DEV_TOKEN) { token = token || DEV_TOKEN; return true; }   // this PC syncs on its device token; no password needed
    if (!PW) return false;                                       // token was refused and there is no password to fall back on
    try { var x = xhr('POST', '/api/login', null, false); x.send(JSON.stringify({ username: USER, password: PW })); if (x.status === 200) token = JSON.parse(x.responseText).token; } catch (e) { }
    if (!token) { if (ATT) notice('Cloud sync stopped: this PC was not authorised again after the change. Open Settings, sign in with the admin password once, and tick the sync box.', 'bad'); else notice('Cloud sync stopped: sign in again.', 'bad'); }
    return !!token;
  }
  /* DIRTY: this PC has changes the cloud has not confirmed. SEEN: the cloud version this PC's data is based on. */
  var DIRTY = KEY + '-dirty', SEEN = KEY + '-seen', UNSAVED = KEY + '-unsaved';
  var ATT = /[?&]m=att/.test((window.location && window.location.search) || '');   // the attendance screen records time only
  function mark(k, v) { if (v == null) localStorage.removeItem(k); else setItem.call(localStorage, k, String(v)); }
  function read(k) { try { return JSON.parse(localStorage.getItem(k)); } catch (e) { return null; } }
  function fix(q) { if (q.status === 'flag') q.status = 'flagged'; return q; }
  /* the cloud's copy, plus time entries typed or scanned here that have not reached the cloud yet (temporary negative id) */
  function withUnsent(st, local) {
    var waiting = ((local && local.punches) || []).filter(function (q) { return q.id < 0; });
    st.punches = (st.punches || []).map(fix).concat(waiting); return st;
  }
  function pull() {
    if (ATT && !PW) return;   // attendance screen, nobody signed in: time in/out only (see pollPunches); the full data comes only after a sign-in
    if (!token && !login()) return;
    try { var x = xhr('GET', '/api/state', null, false); x.send(); if (x.status === 401) { token = null; return; }
      if (x.status !== 200) return; var res = JSON.parse(x.responseText), st = res.state, local = read(KEY); synced = true;
      if (!st) { cloudEmpty = true; return; }
      var dirty = local && localStorage.getItem(DIRTY), same = localStorage.getItem(SEEN) === String(res.updated);
      mark(SEEN, res.updated);
      if (dirty && same) { local.punches = withUnsent(st, local).punches; setItem.call(localStorage, KEY, JSON.stringify(local)); schedule(); return; }   // edits made while offline
      if (dirty) { mark(UNSAVED, localStorage.getItem(KEY)); mark(DIRTY, null); }
      setItem.call(localStorage, KEY, JSON.stringify(withUnsent(st, local))); } catch (e) { }
  }
  /* another PC saved after this one loaded: keep theirs, set this PC's copy aside, tell the person */
  function conflict(res) {
    var local = read(KEY); mark(UNSAVED, localStorage.getItem(KEY)); mark(DIRTY, null); mark(SEEN, res.updated);
    setItem.call(localStorage, KEY, JSON.stringify(withUnsent(res.state, local)));
    if (window.hcConflict) window.hcConflict();
  }
  function getState(cb) {
    var x = xhr('GET', '/api/state', null, true);
    x.onloadend = function () { var res = null; if (x.status === 200) { try { res = JSON.parse(x.responseText); } catch (e) { } } cb(x.status, res); };
    x.send();
  }
  function retry(status) { pushing = false; if (status === 401) { token = null; if (login()) schedule(); } else schedule(15000); }
  function push() {
    if (ATT) return;
    if (pushing) return schedule();
    var st = read(KEY); if (!st || !mayPush(st)) return;
    pushing = true;
    getState(function (status, res) {
      if (!res) return retry(status);
      var seen = localStorage.getItem(SEEN);
      if (res.state && res.updated && seen !== String(res.updated) && (seen !== null || PROD || DEV)) { pushing = false; return conflict(res); }
      var sent = localStorage.getItem(KEY), body = JSON.parse(sent);
      body.punches = (body.punches || []).filter(function (q) { return !(q.id < 0); });   // unsent entries go one by one through hcPostPunch
      var x = xhr('PUT', '/api/state', null, true);
      /* a cloud with no time records takes ours and numbers them itself: Development reads them back, or they would show twice */
      var renumbered = DEV && body.punches.length && !(res.state && res.state.punches && res.state.punches.length);
      x.onloadend = function () {
        if (x.status !== 200) return retry(x.status);
        getState(function (s2, after) { pushing = false; if (after) mark(SEEN, after.updated); if (localStorage.getItem(KEY) !== sent) return schedule(); mark(DIRTY, null); if (renumbered) window.location.reload(); });
      };
      x.send(JSON.stringify({ state: body }));
    });
  }
  function schedule(ms) { clearTimeout(timer); timer = setTimeout(function () { if (!token) login(); push(); }, ms || 1500); }
  Storage.prototype.setItem = function (k, v) { setItem.apply(this, arguments); if (k === KEY && !ATT) { mark(DIRTY, 1); schedule(); } };
  var sending = {};
  window.hcPostPunch = function (p, cb) {   // kiosk and typed entries: store in the cloud; cb(serverPunch) or cb(null) if offline (retried by the poller)
    var key = p.id; if (sending[key]) return; sending[key] = true;
    function done(sp) { delete sending[key]; cb(sp); }
    if (!token && !login()) return done(null);
    var x = xhr('POST', '/api/punch/kiosk', null, true);
    x.onloadend = function () {
      if (x.status === 200) { try { done(fix(JSON.parse(x.responseText).punch)); } catch (e) { done(null); } }
      else { if (x.status === 401) token = null; if (x.status === 429 && typeof S !== 'undefined' && S) { S.punches = S.punches.filter(function (q) { return q.id !== key; }); if (typeof toast === 'function') toast('That time was already recorded'); } done(null); }
    };
    x.send(JSON.stringify({ emp: p.emp, date: p.date, t: p.t, type: p.type, mode: p.mode === 'OUT SA SITE' ? 'SITE' : 'OFFICE', method: p.method, site: p.site, status: p.status }));
  };
  window.hcApi = function (method, path, body, cb) {   // generic authenticated call for admin screens (phone registration etc.)
    function go(retry) { if (!token && !login()) return cb(0, { error: 'not signed in to the cloud' });
      var x = xhr(method, path, null, true);
      x.onloadend = function () { if (x.status === 401 && !retry) { token = null; return go(true); } var d = null; try { d = JSON.parse(x.responseText); } catch (e) { } cb(x.status, d); };
      x.send(body ? JSON.stringify(body) : null); }
    go(false);
  };
  pull();
  if (cloudEmpty) setTimeout(function () { if (typeof save === 'function') save(); }, 4000); // first run: seed the empty cloud with this PC's data
  function sendUnsent() {
    if (typeof S === 'undefined' || !S) return;
    (S.punches || []).filter(function (q) { return q.id < 0; }).forEach(function (p) {
      window.hcPostPunch(p, function (sp) { if (sp && sp.id) { p.id = sp.id; setItem.call(localStorage, KEY, JSON.stringify(S)); } });
    });
  }
  function pollPunches() {            // pick up phone punches, and HR/phone approvals made in the cloud
    if (!token && !login()) return;
    sendUnsent();
    var x = xhr('GET', '/api/punches?since=0', null, true);
    x.onload = function () { if (x.status !== 200 || typeof S === 'undefined' || !S) return;
      var p = JSON.parse(x.responseText).punches.map(fix), have = {}, byId = new Map(); (S.punches || []).forEach(function (q) { have[q.id] = 1; byId.set(q.id, q); });
      var changed = false; p.forEach(function (q) { var l = byId.get(q.id); if (l && (l.status !== q.status || l.method !== q.method || (l.city || null) !== (q.city || null))) { l.status = q.status; l.method = q.method; l.city = q.city; if (q.lat != null) { l.lat = q.lat; l.lng = q.lng; } changed = true; } });   // cloud is the source of truth for phone punches
      var add = p.filter(function (q) { return !have[q.id]; });
      if (changed && !add.length) { setItem.call(localStorage, KEY, JSON.stringify(S)); if (typeof render === 'function' && !busy()) render(); }
      if (add.length) { S.punches = (S.punches || []).concat(add); S.pid = Math.max.apply(null, [0].concat(S.punches.map(function (q) { return q.id; }))) + 1; setItem.call(localStorage, KEY, JSON.stringify(S)); if (typeof render === 'function' && !busy()) render(); } };
    x.send();
  }
  window.hcPollPunches = pollPunches; setInterval(pollPunches, 10000);

  /* ---- live updates: another PC (or a phone) changed something, take it without waiting ---- */
  var waiting = false, reading = false;
  /* someone is typing, or has filled in something not saved yet: the screen must not be replaced under them */
  function busy() {
    if (typeof document === 'undefined') return false;
    var f = document.activeElement; if (f && /^(INPUT|TEXTAREA|SELECT)$/.test(f.tagName)) return true;
    return Array.prototype.some.call(document.querySelectorAll('input,textarea,select'), function (el) {
      if (el.options) { var d = Array.prototype.findIndex.call(el.options, function (o) { return o.defaultSelected; }); return !el.options[d < 0 ? 0 : d].selected; }
      return el.type === 'checkbox' || el.type === 'radio' ? el.checked !== el.defaultChecked : el.value !== el.defaultValue;
    });
  }
  function keepMine() { return pushing || (!ATT && !!localStorage.getItem(DIRTY)); }   // this PC's own save goes first
  function refresh() {
    waiting = false;
    if (reading || keepMine() || (!token && !login())) return;
    reading = true;
    getState(function (status, res) {
      reading = false; if (status === 401) token = null;
      if (!res || !res.state || localStorage.getItem(SEEN) === String(res.updated) || keepMine()) return;
      if (busy()) { waiting = true; return; }
      synced = true; mark(SEEN, res.updated);
      setItem.call(localStorage, KEY, JSON.stringify(withUnsent(res.state, read(KEY))));
      if (window.hcReload) window.hcReload();
      if (typeof fpSync === 'function') fpSync();
    });
  }
  function heard(what) {
    if (what === 'state') refresh();
    else if (what === 'punches') pollPunches();
    else if (what === 'fp' && typeof fpSync === 'function') fpSync();
  }
  function check() {   // every 10 s in case the live channel is down
    if (!token && !login()) return;
    var x = xhr('GET', '/api/version', null, true);
    x.onloadend = function () {
      if (x.status === 401) token = null; if (x.status !== 200) return;
      var v = null; try { v = JSON.parse(x.responseText); } catch (e) { }
      if (waiting || (v && v.state && localStorage.getItem(SEEN) !== String(v.state))) refresh();
    };
    x.send();
  }
  function listen() {
    if (!token && !login()) return setTimeout(listen, 3000);
    var stop = new AbortController(), quiet = null, text = '', decoder = new TextDecoder();
    function alive() { clearTimeout(quiet); quiet = setTimeout(function () { stop.abort(); }, 60000); }   // the server speaks every 25 s
    fetch(API + '/api/events', { headers: { Authorization: 'Bearer ' + token }, signal: stop.signal }).then(function (r) {
      if (r.status === 401) token = null;
      if (!r.ok) throw new Error('events ' + r.status);
      var stream = r.body.getReader(); alive(); check();   // catch up on what was missed while not listening
      return stream.read().then(function next(part) {
        if (part.done) return;
        alive(); text += decoder.decode(part.value, { stream: true });
        var lines = text.split('\n'); text = lines.pop();
        lines.forEach(function (l) { if (l.indexOf('data: ') === 0) heard(l.slice(6).trim()); });
        return stream.read().then(next);
      });
    }).catch(function () { }).then(function () { clearTimeout(quiet); setTimeout(listen, 3000); });
  }
  if (typeof fetch === 'function' && typeof AbortController === 'function') {
    listen(); setInterval(check, 10000);
    if (typeof document !== 'undefined') document.addEventListener('focusout', function () { if (waiting) setTimeout(refresh, 100); });
  }
})();
