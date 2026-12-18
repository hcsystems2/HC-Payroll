// Starts the server in file mode and exercises login, state, PIN reset, punch. Run: node scripts/smoke.js
const { spawn } = require('child_process'); const fs = require('fs'), path = require('path'), os = require('os');
const data = path.join(os.tmpdir(), 'hc-smoke-' + process.pid + '.json');
const env = Object.assign({}, process.env, { PORT: '3977', ADMIN_PASSWORD: 'test-pass', DATA_FILE: data }); delete env.DATABASE_URL;
const srv = spawn('node', [path.join(__dirname, '..', 'server.js')], { env, stdio: ['ignore', 'pipe', 'inherit'] });
const base = 'http://127.0.0.1:3977'; let fail = 0;
const ok = (c, m) => { console.log((c ? 'PASS ' : 'FAIL ') + m); if (!c) fail++; };
const j = async (m, p, b, t) => { const r = await fetch(base + p, { method: m, headers: Object.assign({ 'Content-Type': 'application/json' }, t ? { Authorization: 'Bearer ' + t } : {}), body: b ? JSON.stringify(b) : undefined }); let d = null; try { d = await r.json(); } catch (e) { } return { s: r.status, d }; };
(async () => {
  for (let i = 0; i < 150; i++) { try { if ((await fetch(base + '/health')).ok) break; } catch (e) { } await new Promise(r => setTimeout(r, 100)); }   // a cold start can take seconds
  ok((await j('GET', '/api/state')).s === 401, 'state requires auth');
  ok((await j('POST', '/api/login', { username: 'Admin', password: 'bad' })).s === 401, 'bad password rejected');
  ok((await j('POST', '/api/login', { username: 'root', password: 'test-pass' })).s === 401, 'wrong username rejected');
  const t = (await j('POST', '/api/login', { username: 'Admin', password: 'test-pass' })).d.token; ok(!!t, 'login token');
  const st = { v: 1, employees: [{ id: 'E01' }], punches: [{ id: 1, emp: 'E01', date: '2026-12-01', t: '08:00', type: 'IN', mode: 'OFFICE', method: 'face', site: 'HQ', status: 'ok', device: 'x' }], pid: 2 };
  ok((await j('PUT', '/api/state', { state: st }, t)).s === 200, 'put state');
  let g = (await j('GET', '/api/state', null, t)).d.state; ok(g.employees.length === 1 && g.punches.length === 1, 'get state + seeded punch');
  ok((await j('POST', '/api/punch', { emp: 'E01', pin: '123456' })).s === 401, 'punch without pin rejected');
  const pin = (await j('POST', '/api/pins/reset', { emp: 'E01' }, t)).d.pins.E01; ok(/^\d{6}$/.test(pin), 'pin reset');
  const p = await j('POST', '/api/punch', { emp: 'E01', pin, mode: 'OFFICE', lat: 14.5, lng: 121, device: 'smoke' }); ok(p.s === 200 && p.d.type === 'IN', 'phone punch IN');
  g = (await j('GET', '/api/state', null, t)).d.state; ok(g.punches.length === 2, 'punch visible to app');
  ok((await j('POST', '/api/punch', { emp: 'E01', pin, mode: 'OFFICE', lat: 14.5, lng: 121, device: 'smoke' })).s === 429, 'second punch right after is blocked (cooldown)');
  for (let i = 0; i < 5; i++) await j('POST', '/api/punch', { emp: 'E01', pin: '000000' });
  ok((await j('POST', '/api/punch', { emp: 'E01', pin })).s === 429, 'lockout after 5 bad pins');
  ok((await j('POST', '/api/punch', { emp: 'E99', pin: '123456' })).s === 401, 'unknown employee rejected');
  // punch type correction: dry run changes nothing, apply flips IN/OUT only
  { const sp = (await j('GET', '/api/punches', null, t)).d.punches[0]; const flip = sp.type === 'IN' ? 'OUT' : 'IN';
    ok((await j('POST', '/api/punches/type', { changes: [{ id: sp.id, type: flip }] })).s === 401, 'punch type route needs auth');
    ok((await j('POST', '/api/punches/type', { changes: [{ id: sp.id, type: 'X' }] }, t)).s === 400, 'punch type rejects bad type');
    ok((await j('POST', '/api/punches/type', { changes: [{ id: 999999, type: flip }], apply: true }, t)).s === 404, 'punch type rejects unknown id');
    const dry = await j('POST', '/api/punches/type', { changes: [{ id: sp.id, type: flip }] }, t); ok(dry.d.dryRun === true && dry.d.plan[0].from === sp.type, 'punch type dry run reports plan');
    ok((await j('GET', '/api/punches', null, t)).d.punches[0].type === sp.type, 'dry run changed nothing');
    const ap = await j('POST', '/api/punches/type', { changes: [{ id: sp.id, type: flip }], apply: true }, t); ok(ap.d.changed === 1, 'punch type applied');
    const after = (await j('GET', '/api/punches', null, t)).d.punches[0]; ok(after.type === flip && after.t === sp.t && after.date === sp.date && after.emp === sp.emp, 'only the type changed');
    await j('POST', '/api/punches/type', { changes: [{ id: sp.id, type: sp.type }], apply: true }, t); }
  // punch time correction: needs matching "from", dry run changes nothing
  { const sp = (await j('GET', '/api/punches', null, t)).d.punches[0]; const hh = String(sp.t).slice(0, 5); const to = hh === '07:07' ? '07:08' : '07:07';
    ok((await j('POST', '/api/punches/time', { changes: [{ id: sp.id, from: hh, to }] })).s === 401, 'punch time route needs auth');
    ok((await j('POST', '/api/punches/time', { changes: [{ id: sp.id, from: hh, to: '25:99' }] }, t)).s === 400, 'punch time rejects bad time');
    ok((await j('POST', '/api/punches/time', { changes: [{ id: sp.id, from: '03:33', to }], apply: true }, t)).s === 409, 'punch time refuses a stale from');
    ok((await j('POST', '/api/punches/time', { changes: [{ id: sp.id, from: hh, to }] }, t)).d.dryRun === true, 'punch time dry run');
    ok(String((await j('GET', '/api/punches', null, t)).d.punches[0].t).slice(0, 5) === hh, 'time dry run changed nothing');
    ok((await j('POST', '/api/punches/time', { changes: [{ id: sp.id, from: hh, to }], apply: true }, t)).d.changed === 1, 'punch time applied');
    const af = (await j('GET', '/api/punches', null, t)).d.punches[0]; ok(String(af.t).slice(0, 5) === to && af.type === sp.type && af.date === sp.date && af.emp === sp.emp, 'only the time changed');
    await j('POST', '/api/punches/time', { changes: [{ id: sp.id, from: to, to: hh }], apply: true }, t); }
  // night shift: a Time In late yesterday is answered by a Time Out, and a kiosk "flagged" entry is stored as such
  await j('PUT', '/api/state', { state: { v: 1, employees: [{ id: 'E01' }, { id: 'E02' }] } }, t);
  const manila = new Date(Date.now() + 8 * 3600e3), yest = new Date(manila - 864e5).toISOString().slice(0, 10), nowMin = manila.getUTCHours() * 60 + manila.getUTCMinutes();
  const k = await j('POST', '/api/punch/kiosk', { emp: 'E02', date: yest, t: '23:59', type: 'IN', status: 'flagged', method: 'manual' }, t); ok(k.s === 200 && k.d.punch.status === 'flagged', 'kiosk flagged entry keeps its status');
  const pin2 = (await j('POST', '/api/pins/reset', { emp: 'E02' }, t)).d.pins.E02;
  const n = await j('POST', '/api/punch', { emp: 'E02', pin: pin2, lat: 14.5, lng: 121 }); ok(n.s === 200 && n.d.type === (nowMin <= 1079 ? 'OUT' : 'IN'), 'phone punch after midnight closes the night shift');
  // one Time In and one Time Out per day on phones
  await j('PUT', '/api/state', { state: { v: 1, employees: [{ id: 'E01' }, { id: 'E02' }, { id: 'E03' }] } }, t);
  const today = new Date(Date.now() + 8 * 3600e3).toISOString().slice(0, 10);
  for (const [tm, type] of [['00:00', 'IN'], ['00:01', 'OUT']]) await j('POST', '/api/punch/kiosk', { emp: 'E03', date: today, t: tm, type }, t);
  const pin3 = (await j('POST', '/api/pins/reset', { emp: 'E03' }, t)).d.pins.E03;
  const again = await j('POST', '/api/punch', { emp: 'E03', pin: pin3, lat: 14.5, lng: 121 }); ok(again.s === 429 && /already/i.test(again.d.error), 'second Time In on the same day is refused');
  ok((await j('POST', '/api/reset', { confirm: 'RESET' }, t)).s === 200 && !(await j('GET', '/api/state', null, t)).d.state, 'reset wipes state');
  console.log(fail ? fail + ' FAILED' : 'ALL PASSED'); srv.kill(); try { fs.unlinkSync(data); } catch (e) { } process.exit(fail ? 1 : 0);
})();
