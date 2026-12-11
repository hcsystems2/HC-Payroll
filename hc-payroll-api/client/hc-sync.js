/* HC Payroll cloud sync shim — include in the local WebView2 page BEFORE the app script.
   Config (set before loading, e.g. via WebView2 AddScriptToExecuteOnDocumentCreated or a <script>):
     window.HC_API = 'https://<your-app>.up.railway.app'; window.HC_USER = 'Admin'; window.HC_PASSWORD = '<admin password>';
   Behaviour: on load, pulls state from the cloud DB into localStorage (sync XHR, so the app boots with it);
   every app save() is pushed back (debounced); punches from phones are polled every 20 s.
   If the cloud is unreachable the app keeps working from localStorage and retries. */
(function () {
  var KEY = 'hcp-wireframe-v2', API = (window.HC_API || '').replace(/\/$/, ''), PW = window.HC_PASSWORD || '', USER = window.HC_USER || 'Admin';
  if (!API) return;
  var cloudEmpty = false, token = null, setItem = Storage.prototype.setItem, pushing = false, timer = null;
  function xhr(method, path, body, async) {
    var x = new XMLHttpRequest(); x.open(method, API + path, !!async); x.setRequestHeader('Content-Type', 'application/json');
    if (token) x.setRequestHeader('Authorization', 'Bearer ' + token); if (async) x.timeout = 8000; return x;
  }
  function login() {
    try { var x = xhr('POST', '/api/login', null, false); x.send(JSON.stringify({ username: USER, password: PW })); if (x.status === 200) token = JSON.parse(x.responseText).token; } catch (e) { }
    return !!token;
  }
  function pull() {
    if (!token && !login()) return;
    try { var x = xhr('GET', '/api/state', null, false); x.send(); if (x.status === 401) { token = null; return; }
      var st = x.status === 200 && JSON.parse(x.responseText).state; if (st) setItem.call(localStorage, KEY, JSON.stringify(st)); else if (x.status === 200) cloudEmpty = true; } catch (e) { }
  }
  function push() {
    if (pushing) return; pushing = true;
    var s = localStorage.getItem(KEY); if (!s) { pushing = false; return; }
    var x = xhr('PUT', '/api/state', null, true);
    x.onloadend = function () { pushing = false; if (x.status === 401) { token = null; if (login()) schedule(); } else if (x.status !== 200) schedule(15000); };
    x.send(JSON.stringify({ state: JSON.parse(s) }));
  }
  function schedule(ms) { clearTimeout(timer); timer = setTimeout(function () { if (!token) login(); push(); }, ms || 1500); }
  Storage.prototype.setItem = function (k, v) { setItem.apply(this, arguments); if (k === KEY) schedule(); };
  window.hcPostPunch = function (p, cb) {   // kiosk: store a punch in the cloud; cb(serverPunch) or cb(null) if offline (retried by the poller)
    function send() { if (!token && !login()) return cb(null);
      var x = xhr('POST', '/api/punch/kiosk', null, true);
      x.onloadend = function () { if (x.status === 200) { try { cb(JSON.parse(x.responseText).punch); } catch (e) { cb(null); } } else if (x.status === 401) { token = null; cb(null); } else cb(null); };
      x.send(JSON.stringify({ emp: p.emp, date: p.date, t: p.t, type: p.type, mode: p.mode === 'OUT SA SITE' ? 'SITE' : 'OFFICE', method: p.method, site: p.site, status: p.status })); }
    send();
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
  function pollPunches() {            // pick up phone punches, and HR/phone approvals made in the cloud
    if (!token) return;
    var x = xhr('GET', '/api/punches?since=0', null, true);
    x.onload = function () { if (x.status !== 200 || typeof S === 'undefined' || !S) return;
      var p = JSON.parse(x.responseText).punches, have = {}; (S.punches || []).forEach(function (q) { have[q.id] = 1; });
      var changed = false; p.forEach(function (q) { var l = (S.punches || []).find(function (z) { return z.id === q.id; }); if (l && (l.status !== q.status || l.method !== q.method)) { l.status = q.status; l.method = q.method; changed = true; } });   // cloud is the source of truth for phone punches
      var add = p.filter(function (q) { return !have[q.id]; });
      if (changed && !add.length) { setItem.call(localStorage, KEY, JSON.stringify(S)); if (typeof render === 'function') render(); }
      if (add.length) { S.punches = (S.punches || []).concat(add); S.pid = Math.max.apply(null, S.punches.map(function (q) { return q.id; })) + 1; setItem.call(localStorage, KEY, JSON.stringify(S)); if (typeof render === 'function') render(); } };
    x.send();
  }
  window.hcPollPunches = pollPunches; setInterval(pollPunches, 10000);
})();
