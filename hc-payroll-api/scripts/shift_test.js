// A forgotten Time Out must not block the next morning's Time In. The server clock is fixed at 08:00 Manila. Run: node scripts/shift_test.js
const { spawn } = require('child_process'); const fs = require('fs'), path = require('path'), os = require('os');
const data = path.join(os.tmpdir(), 'hc-shift-' + process.pid + '.json'), clock = path.join(os.tmpdir(), 'hc-clock-' + process.pid + '.js');
fs.writeFileSync(clock, "const R = Date.now, off = Date.parse('2026-12-10T00:00:00Z') - R(); Date.now = () => R() + off; const D = Date; global.Date = class extends D { constructor(...a) { super(...(a.length ? a : [D.now()])); } };");
const env = Object.assign({}, process.env, { PORT: '3978', ADMIN_PASSWORD: 'test-pass', DATA_FILE: data }); delete env.DATABASE_URL;
const srv = spawn('node', ['-r', clock, path.join(__dirname, '..', 'server.js')], { env, stdio: ['ignore', 'pipe', 'inherit'] });
const base = 'http://127.0.0.1:3978'; let fail = 0;
const ok = (c, m) => { console.log((c ? 'PASS ' : 'FAIL ') + m); if (!c) fail++; };
const j = async (m, p, b, t) => { const r = await fetch(base + p, { method: m, headers: Object.assign({ 'Content-Type': 'application/json' }, t ? { Authorization: 'Bearer ' + t } : {}), body: b ? JSON.stringify(b) : undefined }); let d = null; try { d = await r.json(); } catch (e) { } return { s: r.status, d }; };
(async () => {
  await new Promise(r => setTimeout(r, 1200));
  const t = (await j('POST', '/api/login', { username: 'Admin', password: 'test-pass' })).d.token;
  const shifts = [{ code: 'DAY', in: '08:00', out: '17:00' }, { code: 'NIGHT', in: '22:00', out: '06:00' }, { code: 'LATE', in: '16:00', out: '03:00' }];
  const employees = [{ id: 'E01', shift: 'DAY' }, { id: 'E02', shift: 'NIGHT' }, { id: 'E03', shift: 'DAY' }];
  await j('PUT', '/api/state', { state: { v: 1, employees, shifts, schedule: { 'E03|2026-12-09': 'LATE' } } }, t);
  const phone = async emp => { const pin = (await j('POST', '/api/pins/reset', { emp }, t)).d.pins[emp]; return j('POST', '/api/punch', { emp, pin, lat: 14.5, lng: 121 }); };
  const timedIn = (emp, tm) => j('POST', '/api/punch/kiosk', { emp, date: '2026-12-09', t: tm, type: 'IN' }, t);
  await timedIn('E01', '14:30'); await timedIn('E02', '22:00'); await timedIn('E03', '16:30');
  const a = await phone('E01'); ok(a.s === 200 && a.d.type === 'IN', 'day shift ended 6h+ ago: next morning is a new Time In (got ' + a.s + ' ' + JSON.stringify(a.d) + ')');
  const b = await phone('E02'); ok(b.s === 200 && b.d.type === 'OUT', 'night shift still open: it is a Time Out (got ' + b.s + ' ' + JSON.stringify(b.d) + ')');
  const c = await phone('E03'); ok(c.s === 200 && c.d.type === 'OUT', 'the scheduled shift counts, not the usual one: still open, so Time Out (got ' + c.s + ' ' + JSON.stringify(c.d) + ')');
  console.log(fail ? fail + ' FAILED' : 'ALL PASSED'); srv.kill(); try { fs.unlinkSync(data); fs.unlinkSync(clock); } catch (e) { } process.exit(fail ? 1 : 0);
})();
