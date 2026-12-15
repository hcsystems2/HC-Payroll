// The Development space (/dev/api) must never read or change Production data, and the other way round.
// Run: node scripts/dev_space.js
const { spawn } = require('child_process'); const fs = require('fs'), path = require('path'), os = require('os');
const tmp = fs.mkdtempSync(path.join(os.tmpdir(), 'hc-dev-'));
let fail = 0; const ok = (c, m) => { console.log((c ? 'PASS ' : 'FAIL ') + m); if (!c) fail++; };
const wait = ms => new Promise(r => setTimeout(r, ms));
const TABLES = /\b(app_state|punches|punches_emp_date|devices|enrol_codes|employee_pins|fingerprints)\b/;
const named = sql => sql.replace(/\bdev_(app_state|punches_emp_date|punches|devices|enrol_codes|employee_pins|fingerprints)\b/g, '');   // what is left after the dev names are taken out

async function start(port, extra, args = []) {
  const env = Object.assign({}, process.env, { PORT: String(port), ADMIN_PASSWORD: 'test-pass' }, extra);
  env.FP_KEY = Buffer.alloc(32, 7).toString('base64');
  if (!extra.DATABASE_URL) delete env.DATABASE_URL;
  const srv = spawn('node', [...args, path.join(__dirname, '..', 'server.js')], { env, stdio: ['ignore', 'pipe', 'pipe'] });
  const base = 'http://127.0.0.1:' + port;
  const j = async (m, p, b, t) => { const r = await fetch(base + p, { method: m, headers: Object.assign({ 'Content-Type': 'application/json' }, t ? { Authorization: 'Bearer ' + t } : {}), body: b ? JSON.stringify(b) : undefined }); let d = null; try { d = await r.json(); } catch (e) { } return { s: r.status, d: d || {} }; };
  for (let i = 0; i < 150; i++) { try { if ((await fetch(base + '/health')).ok) break; } catch (e) { } await wait(100); }
  return { j, stop: () => new Promise(r => { srv.on('exit', r); srv.kill(); }) };
}
const login = async j => (await j('POST', '/api/login', { username: 'Admin', password: 'test-pass' })).d.token;

async function fileStore() {
  const srv = await start(3978, { DATA_FILE: path.join(tmp, 'data.json') }), j = srv.j;
  const A = '/api', D = '/dev/api';
  const L = await login(j);
  ok(!!(await j('POST', D + '/login', { username: 'Admin', password: 'test-pass' })).d.token, 'dev login works with the same user and password');
  ok((await j('GET', D + '/state')).s === 401, 'dev state requires auth');
  await j('PUT', A + '/state', { state: { v: 1, employees: [{ id: 'P1' }] } }, L);
  await j('PUT', D + '/state', { state: { v: 1, employees: [{ id: 'T1' }] } }, L);
  const ids = async p => (((await j('GET', p + '/state', null, L)).d.state || {}).employees || []).map(e => e.id).join();
  const punches = async p => ((await j('GET', p + '/punches', null, L)).d.punches || []).map(x => x.emp).join();
  ok(await ids(A) === 'P1', 'Production state holds only Production data');
  ok(await ids(D) === 'T1', 'Development state holds only Development data');
  await j('POST', D + '/punch/kiosk', { emp: 'T1', date: '2026-12-01', t: '08:00', type: 'IN' }, L);
  ok(await punches(A) === '' && await punches(D) === 'T1', 'a Development time record stays in Development');
  await j('POST', A + '/punch/kiosk', { emp: 'P1', date: '2026-12-01', t: '08:00', type: 'IN' }, L);
  await j('POST', D + '/punches/clear', { confirm: 'CLEAR' }, L);
  ok(await punches(A) === 'P1' && await punches(D) === '', 'clearing Development records keeps Production records');
  const code = (await j('POST', D + '/devices/enrol-code', { emp: 'T1' }, L)).d.code;
  ok(!!code && (await j('POST', A + '/device/register', { emp: 'T1', code, publicKey: 'x'.repeat(120) })).s === 401, 'a Development phone code does not work on Production');
  await j('POST', D + '/reset', { confirm: 'RESET' }, L);
  ok(await ids(A) === 'P1' && (await j('GET', D + '/state', null, L)).d.state === null, 'resetting Development keeps Production');
  // a time record that reaches the empty cloud first must not cost the PC its own records on the first upload
  const rec = (emp, t) => ({ emp, date: '2026-12-02', t, type: 'IN' });
  await j('POST', D + '/punch/kiosk', rec('T4', '08:04'), L);
  await j('PUT', D + '/state', { state: { v: 1, punches: [rec('T1', '08:01'), rec('T2', '08:02'), rec('T4', '08:04')] } }, L);
  ok(await punches(D) === 'T4,T1,T2', 'the first upload adds this PC records to ones already there, without doubles: ' + await punches(D));
  await j('PUT', D + '/state', { state: { v: 1, punches: [rec('T9', '09:00')] } }, L);
  ok(await punches(D) === 'T4,T1,T2', 'later saves do not import time records');
  await srv.stop();
}

async function postgres() {
  const log = path.join(tmp, 'sql.log'), env = { DATABASE_URL: 'fake', FAKE_PG_LOG: log, DATA_FILE: path.join(tmp, 'unused.json') };
  const read = () => fs.existsSync(log) ? fs.readFileSync(log, 'utf8').split('\n').filter(Boolean).map(l => JSON.parse(l)) : [];
  const args = ['-r', path.join(__dirname, 'fake-pg.js')];
  let srv = await start(3979, env, args), j = srv.j;
  const boot = read();
  ok(boot.length === 2 && boot.filter(s => s.includes('dev_')).length === 1 && boot.filter(s => s.includes('dev_')).every(s => !TABLES.test(named(s))), 'start-up creates a separate set of dev_ tables');
  const L = await login(j);
  const calls = async p => {
    fs.writeFileSync(log, '');
    await j('GET', p + '/state', null, L); await j('PUT', p + '/state', { state: { v: 1 } }, L); await j('GET', p + '/punches', null, L); await j('GET', p + '/devices', null, L);
    await j('PUT', p + '/fingerprints', { emp: 'T1', finger: 'Left index', updated: 1, data: 'AAAA' }, L); await j('GET', p + '/fingerprints', null, L); await j('GET', p + '/fingerprints/one?emp=T1&finger=Left%20index', null, L);
    await j('POST', p + '/pins/reset', { emp: 'T1' }, L); await j('POST', p + '/reset', { confirm: 'RESET' }, L); await j('POST', p + '/punches/clear', { confirm: 'CLEAR' }, L);
    return read();
  };
  const dev = await calls('/dev/api');
  ok(dev.length > 0 && dev.every(s => !TABLES.test(named(s))), 'Development requests only name dev_ tables');
  const prod = await calls('/api');
  ok(prod.length > 0 && prod.every(s => !s.includes('dev_')), 'Production requests never name dev_ tables');
  await srv.stop();
  fs.writeFileSync(log, '');
  srv = await start(3980, Object.assign({ FAKE_PG_FAIL_DEV: '1' }, env), args); j = srv.j;
  let alive = false; try { alive = (await j('GET', '/health')).s === 200 && (await j('GET', '/api/state', null, L)).s === 200; } catch (e) { }
  ok(alive, 'Production still serves when the dev tables cannot be set up');
  let gone = false; try { gone = (await j('GET', '/dev/api/state', null, L)).s === 404; } catch (e) { }
  ok(gone, 'Development answers 404 when its tables cannot be set up');
  await srv.stop();
}

(async () => {
  try { await fileStore(); await postgres(); } catch (e) { console.log(e.stack); fail++; }
  try { fs.rmSync(tmp, { recursive: true, force: true }); } catch (e) { }
  console.log(fail ? fail + ' FAILED' : 'ALL PASSED'); process.exit(fail ? 1 : 0);
})();
