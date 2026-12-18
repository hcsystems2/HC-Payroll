// Fingerprints in the cloud: sign-in needed, encrypted at rest, newest wins, removals are kept, /dev is separate.
// Run: node scripts/fingerprints_test.js
const { spawn } = require('child_process'); const fs = require('fs'), path = require('path'), os = require('os'), crypto = require('crypto');
const tmp = fs.mkdtempSync(path.join(os.tmpdir(), 'hc-fp-'));
let fail = 0; const ok = (c, m) => { console.log((c ? 'PASS ' : 'FAIL ') + m); if (!c) fail++; };
const wait = ms => new Promise(r => setTimeout(r, ms));
const KEY = crypto.randomBytes(32).toString('base64'), OTHER = crypto.randomBytes(32).toString('base64');
const DATA = path.join(tmp, 'data.json');

async function start(port, key) {
  const env = Object.assign({}, process.env, { PORT: String(port), ADMIN_PASSWORD: 'test-pass', DATA_FILE: DATA });
  delete env.DATABASE_URL; delete env.FP_KEY; if (key) env.FP_KEY = key;
  const srv = spawn('node', [path.join(__dirname, '..', 'server.js')], { env, stdio: ['ignore', 'pipe', 'pipe'] });
  const base = 'http://127.0.0.1:' + port;
  const j = async (m, p, b, t) => { const r = await fetch(base + p, { method: m, headers: Object.assign({ 'Content-Type': 'application/json' }, t ? { Authorization: 'Bearer ' + t } : {}), body: b ? JSON.stringify(b) : undefined }); let d = null; try { d = await r.json(); } catch (e) { } return { s: r.status, d: d || {} }; };
  for (let i = 0; i < 150; i++) { try { if ((await fetch(base + '/health')).ok) break; } catch (e) { } await wait(100); }
  const L = (await j('POST', '/api/login', { username: 'Admin', password: 'test-pass' })).d.token;
  return { j, L, stop: () => new Promise(r => { srv.on('exit', r); srv.kill(); }) };
}

(async () => {
  try {
    const tpl = crypto.randomBytes(600), b64 = tpl.toString('base64'), tpl2 = crypto.randomBytes(600).toString('base64');
    const F = '/api/fingerprints', one = (emp, finger, p = '/api') => p + '/fingerprints/one?emp=' + emp + '&finger=' + encodeURIComponent(finger);
    const T = Date.now() - 100000;
    let srv = await start(3981, KEY), j = srv.j, L = srv.L;

    ok((await j('GET', F)).s === 401 && (await j('GET', one('E01', 'Left index'))).s === 401 && (await j('PUT', F, { emp: 'E01', finger: 'Left index', updated: T, data: b64 })).s === 401, 'all three need sign-in');
    let r = await j('PUT', F, { emp: 'E01', finger: 'Left index', updated: T, data: b64 }, L);
    ok(r.s === 200 && r.d.ok === true && r.d.stored === true && r.d.updated === T, 'upload is stored: ' + JSON.stringify(r));
    r = await j('GET', one('E01', 'Left index'), null, L);
    ok(r.d.data === b64 && r.d.updated === T, 'download returns the same bytes');
    r = await j('GET', F, null, L);
    ok(JSON.stringify(r.d.items) === JSON.stringify([{ emp: 'E01', finger: 'Left index', updated: T, removed: false }]), 'list has no template data: ' + JSON.stringify(r.d));
    const disk = fs.existsSync(DATA) ? fs.readFileSync(DATA, 'utf8') : '';
    ok(disk.includes('E01') && !disk.includes(b64.slice(0, 40)) && !disk.includes(tpl.toString('hex').slice(0, 40)), 'the stored file holds no readable template');

    r = await j('PUT', F, { emp: 'E01', finger: 'Left index', updated: T - 5000, data: tpl2 }, L);
    ok(r.d.ok === true && r.d.stored === false && r.d.updated === T, 'an older upload is ignored: ' + JSON.stringify(r.d));
    r = await j('PUT', F, { emp: 'E01', finger: 'Left index', updated: T, data: tpl2 }, L);
    ok(r.d.stored === false && (await j('GET', one('E01', 'Left index'), null, L)).d.data === b64, 'an equal time is ignored');
    r = await j('PUT', F, { emp: 'E01', finger: 'Left index', updated: T + 1000, data: tpl2 }, L);
    ok(r.d.stored === true && (await j('GET', one('E01', 'Left index'), null, L)).d.data === tpl2, 'a newer upload wins');

    r = await j('PUT', F, { emp: 'E01', finger: 'Left index', updated: T + 2000, removed: true }, L);
    const li = (await j('GET', F, null, L)).d.items || [];
    ok(r.d.stored === true && li.length === 1 && li[0].removed === true && li[0].updated === T + 2000, 'a removal stays listed as removed');
    r = await j('GET', one('E01', 'Left index'), null, L);
    ok(r.s === 404 && !r.d.data, 'a removed finger has no data');
    r = await j('PUT', F, { emp: 'E01', finger: 'Left index', updated: T + 1500, data: b64 }, L);
    ok(r.d.stored === false, 'an upload older than the removal does not bring the finger back');

    r = await j('PUT', F, { emp: 'E02', finger: 'Right thumb', updated: Date.now() + 1e9, data: b64 }, L);
    ok(r.d.stored === true && r.d.updated <= Date.now() && r.d.updated > Date.now() - 10000, 'a time in the future is cut to server time: ' + r.d.updated);
    await wait(20);
    ok((await j('PUT', F, { emp: 'E02', finger: 'Right thumb', updated: Date.now(), data: tpl2 }, L)).d.stored === true, 'a later enrolment still beats the PC with the fast clock');

    await j('PUT', '/dev/api/fingerprints', { emp: 'DEV1', finger: 'Left index', updated: T, data: b64 }, L);
    const emps = async p => ((await j('GET', p + '/fingerprints', null, L)).d.items || []).map(x => x.emp).sort().join();
    ok(await emps('/api') === 'E01,E02' && await emps('/dev/api') === 'DEV1', 'Development and Production fingerprints are separate');
    ok((await j('GET', one('DEV1', 'Left index'), null, L)).s === 404, 'Production cannot download a Development template');

    const bad = [
      { emp: '../x', finger: 'Left index', updated: T, data: b64 }, { emp: 'E01', finger: '', updated: T, data: b64 }, { emp: 'E01', finger: 'a|b', updated: T, data: b64 },
      { emp: 'E01', finger: 'Left index', updated: 'now', data: b64 }, { emp: 'E01', finger: 'Left index', data: b64 }, { emp: 'E01', finger: 'Left index', updated: T },
      { emp: 'E01', finger: 'Left index', updated: T, data: 'not base64 !!' }, { emp: 'E01', finger: 'Left index', updated: T, data: 'A'.repeat(30000) },
    ];
    const codes = []; for (const b of bad) codes.push((await j('PUT', F, b, L)).s);
    ok(codes.every(s => s === 400), 'bad input is refused: ' + codes.join());

    // live updates: each space tells its own listeners, and nobody else
    const listen = async p => {
      const ac = new AbortController(), got = [];
      const res = await fetch('http://127.0.0.1:3981' + p + '/events', { headers: { Authorization: 'Bearer ' + L }, signal: ac.signal });
      if (res.ok) (async () => { try { for await (const c of res.body) got.push(...Buffer.from(c).toString().split('\n').filter(x => x.startsWith('data: ')).map(x => x.slice(6))); } catch (e) { } })();
      return { res, got, stop: () => ac.abort(), take: async () => { await wait(150); return got.splice(0).join(); } };
    };
    ok((await fetch('http://127.0.0.1:3981/api/events')).status === 401 && (await j('GET', '/api/version')).s === 401, 'events and version need sign-in');
    const prod = await listen('/api'), dev = await listen('/dev/api');
    ok(prod.res.status === 200 && /event-stream/.test(prod.res.headers.get('content-type')), 'the event stream opens');
    await prod.take(); await dev.take();
    await j('PUT', '/dev/api/fingerprints', { emp: 'DEV2', finger: 'Left index', updated: T, data: b64 }, L);
    let a = await dev.take(), b = await prod.take();
    ok(a === 'fp' && b === '', 'a Development fingerprint tells Development only: ' + a + ' / ' + b);
    await j('PUT', '/dev/api/fingerprints', { emp: 'DEV2', finger: 'Left index', updated: T - 1, data: b64 }, L);
    ok(await dev.take() === '', 'an ignored upload tells nobody');
    await j('PUT', '/api/state', { state: { v: 1, employees: [] } }, L);
    a = await prod.take(); ok(a === 'state' && await dev.take() === '', 'saving the app data says state: ' + a);
    await j('POST', '/api/punch/kiosk', { emp: 'E01', date: '2026-03-02', t: '08:00', type: 'IN' }, L);
    a = await prod.take(); ok(a === 'punches', 'a time record says punches: ' + a);
    await j('POST', '/api/punches/clear', { confirm: 'CLEAR' }, L);
    a = await prod.take(); ok(a === 'punches', 'clearing time records says punches: ' + a);
    const kept = async p => (await fetch('http://127.0.0.1:3981' + p, { headers: { Authorization: 'Bearer ' + L } })).headers.get('cache-control');
    ok(await kept('/api/state') === 'no-store' && await kept('/api/fingerprints') === 'no-store', 'answers with data are not to be kept by the PC');
    r = await j('GET', '/api/version', null, L);
    const st = await j('GET', '/api/state', null, L), top = Math.max(...((await j('GET', F, null, L)).d.items.map(x => x.updated)));
    ok(r.d.state === st.d.updated && r.d.fp === top, 'version matches the app data and newest fingerprint: ' + JSON.stringify(r.d));
    prod.stop(); dev.stop();
    await srv.stop();

    srv = await start(3982, OTHER); j = srv.j; L = srv.L;
    r = await j('GET', one('E02', 'Right thumb'), null, L);
    ok(r.s === 422 && !r.d.data, 'a template saved with another key gives an error: ' + r.s);
    ok((await j('GET', F, null, L)).d.items.length === 2, 'the list still works with another key');
    await srv.stop();

    for (const [port, key, name] of [[3983, '', 'no FP_KEY'], [3984, 'too-short', 'a bad FP_KEY']]) {
      srv = await start(port, key); j = srv.j; L = srv.L;
      const s = [(await j('GET', F, null, L)).s, (await j('GET', one('E02', 'Right thumb'), null, L)).s, (await j('PUT', F, { emp: 'E02', finger: 'Right thumb', updated: Date.now(), data: b64 }, L)).s];
      ok(s.every(x => x === 503), name + ': all three answer 503: ' + s.join());
      await srv.stop();
    }
  } catch (e) { console.log(e.stack); fail++; }
  try { fs.rmSync(tmp, { recursive: true, force: true }); } catch (e) { }
  console.log(fail ? fail + ' FAILED' : 'ALL PASSED'); process.exit(fail ? 1 : 0);
})();
