// Device sync tokens: the admin password only signs a person in; syncing runs on a device token.
// Run: node scripts/sync_token.js
const { spawn } = require('child_process'); const fs = require('fs'), path = require('path'), os = require('os');
const tmp = fs.mkdtempSync(path.join(os.tmpdir(), 'hc-sync-'));
let fail = 0; const ok = (c, m) => { console.log((c ? 'PASS ' : 'FAIL ') + m); if (!c) fail++; };
const wait = ms => new Promise(r => setTimeout(r, ms));

async function start(port, env) {
  const srv = spawn('node', [path.join(__dirname, '..', 'server.js')], {
    env: Object.assign({}, process.env, { PORT: String(port), ADMIN_PASSWORD: 'test-pass', DATA_FILE: path.join(tmp, 'data.json') }, env || {}) });
  srv.stderr.on('data', d => process.env.VERBOSE && console.error('[srv]', String(d).trim()));
  const base = 'http://127.0.0.1:' + port;
  const j = async (m, p, b, t) => {
    const r = await fetch(base + p, { method: m, headers: Object.assign({ 'Content-Type': 'application/json' }, t ? { Authorization: 'Bearer ' + t } : {}), body: b === undefined ? undefined : JSON.stringify(b) });
    let d = null; try { d = await r.json(); } catch (e) { } return { s: r.status, d: d || {} };
  };
  for (let i = 0; i < 150; i++) { try { if ((await fetch(base + '/health')).ok) break; } catch (e) { } await wait(100); }
  return { j, stop: () => new Promise(r => { srv.on('exit', r); srv.kill(); }) };
}

(async () => {
  const srv = await start(3981); const j = srv.j;
  const admin = (await j('POST', '/api/login', { username: 'Admin', password: 'test-pass' })).d.token;
  ok(!!admin, 'admin login with the password');

  const bad = await j('POST', '/api/sync-token', { label: 'no id' }, admin);
  ok(bad.s === 400, 'sync-token needs a deviceId');
  const noTok = await j('POST', '/api/sync-token', { deviceId: 'D1' });
  ok(noTok.s === 401, 'sync-token requires an admin session');
  const issued = await j('POST', '/api/sync-token', { deviceId: 'D1', label: 'dev PC' }, admin);
  const dev = issued.d.token;
  ok(issued.s === 200 && !!dev && issued.d.role === 'sync', 'admin issues a device token');

  const got = await j('GET', '/api/state', undefined, dev);
  ok(got.s === 200, 'device token can pull state');
  const put = await j('PUT', '/api/state', { state: { v: 1, employees: [{ id: 'E1' }] } }, dev);
  ok(put.s === 200, 'device token can push state');
  const again = await j('GET', '/api/state', undefined, dev);
  ok(again.s === 200 && (again.d.state || {}).employees.length === 1, 'push by device token is readable');

  ok((await j('POST', '/api/devices/enrol-code', { emp: 'E1' }, dev)).s === 401, 'device token cannot enrol a phone');
  ok((await j('POST', '/api/devices/approve', {}, dev)).s === 401, 'device token cannot approve devices');
  ok((await j('POST', '/api/punches/type', { changes: [] }, dev)).s === 401, 'device token cannot edit punches');
  ok((await j('POST', '/api/login', { username: 'Admin', password: 'wrong' })).s === 401, 'wrong password still refused');
  ok((await j('GET', '/api/state', undefined, 'garbage')).s === 401, 'forged token refused');

  const listed = await j('GET', '/api/sync-devices', undefined, dev);
  ok(listed.s === 200 && listed.d.devices.length === 1 && listed.d.devices[0].deviceId === 'D1', 'device token sees only its own entry');
  const all = await j('GET', '/api/sync-devices', undefined, admin);
  ok(all.s === 200 && all.d.devices.length === 1, 'admin sees the full list');

  const second = await j('POST', '/api/sync-token', { deviceId: 'D2', label: 'server PC' }, admin);
  const d2 = second.d.token;
  ok(!!d2, 'a second PC gets its own token');
  await j('PUT', '/api/state', { state: { v: 2, employees: [] } }, dev);   // a push without syncDevices must not log devices out
  const after = await j('GET', '/api/sync-devices', undefined, admin);
  ok(after.d.devices.length === 2, 'a state push keeps the device list');
  ok((await j('GET', '/api/state', undefined, d2)).s === 200, 'second token still valid after a push');

  const rev = await j('POST', '/api/sync-devices/revoke', { deviceId: 'D2' }, admin);
  ok(rev.s === 200 && rev.d.revoked === true, 'admin revokes D2');
  ok((await j('GET', '/api/state', undefined, d2)).s === 401, 'revoked token is refused at once');
  ok((await j('GET', '/api/state', undefined, dev)).s === 200, 'other devices unaffected');

  const reissued = await j('POST', '/api/sync-token', { deviceId: 'D1', label: 'dev PC again' }, admin);
  ok(reissued.s === 200 && reissued.d.token !== dev, 'same device id re-issues a fresh token');
  const lst = await j('GET', '/api/sync-devices', undefined, admin);
  ok(lst.d.devices.length === 1, 're-issue replaces the old entry, no duplicates');

  await srv.stop();
  console.log(fail ? 'FAILURES: ' + fail : 'ALL PASS'); process.exit(fail ? 1 : 0);
})().catch(e => { console.error('crashed:', e); process.exit(1); });
