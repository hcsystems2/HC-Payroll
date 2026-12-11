// Simulates a phone: EC P-256 key (like Android Keystore), enrol, signed challenge, punch. Run: node scripts/device_test.js
const { spawn } = require('child_process'); const crypto = require('crypto'), fs = require('fs'), path = require('path'), os = require('os');
const data = path.join(os.tmpdir(), 'hc-dev-' + process.pid + '.json');
const env = Object.assign({}, process.env, { PORT: '3979', ADMIN_PASSWORD: 'test-pass', DATA_FILE: data }); delete env.DATABASE_URL;
const srv = spawn('node', [path.join(__dirname, '..', 'server.js')], { env, stdio: ['ignore', 'pipe', 'inherit'] });
const base = 'http://127.0.0.1:3979'; let fail = 0; const ok = (c, m) => { console.log((c ? 'PASS ' : 'FAIL ') + m); if (!c) fail++; };
const j = async (m, p, b, t) => { const r = await fetch(base + p, { method: m, headers: Object.assign({ 'Content-Type': 'application/json' }, t ? { Authorization: 'Bearer ' + t } : {}), body: b ? JSON.stringify(b) : undefined }); let d = null; try { d = await r.json(); } catch (e) { } return { s: r.status, d }; };
(async () => {
  await new Promise(r => setTimeout(r, 1200));
  const t = (await j('POST', '/api/login', { username: 'Admin', password: 'test-pass' })).d.token;
  await j('PUT', '/api/state', { state: { v: 1, employees: [{ id: 'E01', name: 'Maria Santos' }, { id: 'E02', name: 'Reyes, Ana B.' }], punches: [], sites: [{ id: 'HQ', name: 'HQ', lat: 14.6, lng: 121, radius: 150, kind: 'OFFICE' }], policy: { requireTravelPass: true, punchCooldownMin: 10 }, travel: [] } }, t);
  const kp = crypto.generateKeyPairSync('ec', { namedCurve: 'prime256v1' }); const pub = kp.publicKey.export({ type: 'spki', format: 'der' }).toString('base64');
  const sign = d => crypto.sign('sha256', Buffer.from(d), kp.privateKey).toString('base64');
  ok((await j('POST', '/api/device/register', { emp: 'E01', code: '12345678', publicKey: pub, model: 'T' })).s === 401, 'register without admin code rejected');
  const code = (await j('POST', '/api/devices/enrol-code', { emp: 'E01' }, t)).d.code; ok(/^\d{8}$/.test(code), 'admin issues enrol code');
  const reg = await j('POST', '/api/device/register', { emp: 'E01', code, publicKey: pub, model: 'Test Phone' }); ok(reg.s === 200 && reg.d.deviceId, 'phone registers');
  ok((await j('POST', '/api/device/register', { emp: 'E01', code, publicKey: pub })).s === 401, 'code is single use');
  const dev = reg.d.deviceId;
  let ch = (await j('POST', '/api/device/challenge', { deviceId: dev })).d.nonce; ok(!!ch, 'challenge issued');
  const other = crypto.generateKeyPairSync('ec', { namedCurve: 'prime256v1' });
  const bad = crypto.sign('sha256', Buffer.from('hc-verify|' + ch), other.privateKey).toString('base64');
  ok((await j('POST', '/api/device/verify', { deviceId: dev, nonce: ch, signature: bad })).s === 401, 'signature from another key rejected');
  ok((await j('POST', '/api/device/verify', { deviceId: dev, nonce: ch, signature: sign('hc-verify|' + ch) })).s === 401, 'nonce is single use');
  ch = (await j('POST', '/api/device/challenge', { deviceId: dev })).d.nonce;
  const v = await j('POST', '/api/device/verify', { deviceId: dev, nonce: ch, signature: sign('hc-verify|' + ch) }); ok(v.s === 200 && v.d.next === 'IN' && v.d.name === 'Maria', 'fingerprint-signed verify accepted');
  ok((await j('POST', '/api/device/punch', { token: 'nope', type: 'IN' })).s === 401, 'punch without scan rejected');
  const p = await j('POST', '/api/device/punch', { token: v.d.token, type: 'IN', lat: 14.6, lng: 121 }); ok(p.s === 200 && p.d.mode === 'OFFICE' && !p.d.flagged && p.d.reason === '', 'punch IN inside office');
  ok((await j('POST', '/api/device/punch', { token: v.d.token, type: 'OUT' })).s === 401, 'session token single use');
  ch = (await j('POST', '/api/device/challenge', { deviceId: dev })).d.nonce; const v2 = await j('POST', '/api/device/verify', { deviceId: dev, nonce: ch, signature: sign('hc-verify|' + ch) });
  ok((await j('POST', '/api/device/punch', { token: v2.d.token, type: 'OUT', lat: 14.6, lng: 121 })).s === 200, 'Time Out right after Time In is allowed');
  const scanAgain = async () => { const c = (await j('POST', '/api/device/challenge', { deviceId: dev })).d.nonce; return j('POST', '/api/device/verify', { deviceId: dev, nonce: c, signature: sign('hc-verify|' + c) }); };
  ok((await j('POST', '/api/device/punch', { token: (await scanAgain()).d.token, type: 'IN', lat: 14.6, lng: 121 })).s === 200, 'Time In right after Time Out is allowed');
  const dup = await j('POST', '/api/device/punch', { token: (await scanAgain()).d.token, type: 'IN', lat: 14.6, lng: 121 }); ok(dup.s === 429 && /Time In already recorded/.test(dup.d.error), 'repeating Time In is blocked (cooldown)');
  // ---- open enrolment: fingerprint gate -> type your name -> still records Time In/Out -> HR approves ----
  const mk = () => { const kp = crypto.generateKeyPairSync('ec', { namedCurve: 'prime256v1' }); return { kp, pub: kp.publicKey.export({ type: 'spki', format: 'der' }).toString('base64') }; };
  const scan = async (id, kp, extra) => { const nn = (await j('POST', '/api/device/challenge', { deviceId: id })).d.nonce; const sg = crypto.sign('sha256', Buffer.from('hc-verify|' + nn), kp.privateKey).toString('base64'); return j('POST', '/api/device/verify', Object.assign({ deviceId: id, nonce: nn, signature: sg }, extra || {})); };
  const o_P = mk(); const o_en = await j('POST', '/api/device/enroll', { publicKey: o_P.pub, model: 'Open Phone' }); ok(o_en.s === 200 && o_en.d.deviceId, 'phone enrols with no code');
  const o_v0 = await scan(o_en.d.deviceId, o_P.kp); ok(o_v0.s === 200 && o_v0.d.needsName && o_v0.d.claimToken && !o_v0.d.people, 'first scan asks for a typed name, no list of names is sent');
  ok((await j('POST', '/api/device/claim', { claimToken: o_v0.d.claimToken, name: 'Nobody Here', lat: 14.6, lng: 121 })).s === 404, 'name that matches no employee is refused');
  ok((await j('POST', '/api/device/claim', { claimToken: o_v0.d.claimToken, name: 'Ana', lat: 14.6, lng: 121 })).s === 404, 'a lone first name is not enough');
  ok((await j('POST', '/api/device/claim', { claimToken: o_v0.d.claimToken, name: 'Ana Reyes' })).s === 400, 'claim needs location');
  const o_cl = await j('POST', '/api/device/claim', { claimToken: o_v0.d.claimToken, name: 'reyes, ana', lat: 14.6, lng: 121 }); ok(o_cl.s === 200 && o_cl.d.unverified && o_cl.d.name === 'Ana' && o_cl.d.token, 'typed name (any order) matches an employee and the phone works right away');
  const o_pu = await j('POST', '/api/device/punch', { token: o_cl.d.token, type: 'IN', lat: 14.6, lng: 121 }); ok(o_pu.s === 200 && o_pu.d.unverified && o_pu.d.flagged, 'Time In is stored while not yet approved (unverified)');
  let o_pl = (await j('GET', '/api/punches', null, t)).d.punches; const o_up = o_pl.find(x => x.emp === 'E02' && x.method === 'phone-bio-unverified'); ok(o_up && o_up.status === 'flagged', 'stored punch is flagged for HR');
  let o_dl = (await j('GET', '/api/devices', null, t)).d.devices.find(x => x.id === o_en.d.deviceId); ok(o_dl && o_dl.claim && o_dl.claim.emp === 'E02' && o_dl.status === 'pending', 'HR sees the claimed employee and where the phone is (claim record)');
  ok((await j('POST', '/api/devices/approve', { id: o_en.d.deviceId })).s === 401, 'approve needs admin');
  ok((await j('POST', '/api/devices/approve', { id: o_en.d.deviceId }, t)).s === 200, 'HR approves: phone is bound to the employee');
  { const dd = (await j('GET', '/api/devices', null, t)).d.devices.find(x => x.id === o_en.d.deviceId); ok(dd && !dd.claim && dd.last_claim && Number(dd.last_claim.lat) === 14.6, 'approved phone keeps its last location'); }
  o_pl = (await j('GET', '/api/punches', null, t)).d.punches; ok(o_pl.find(x => x.id === o_up.id).status === 'approved', 'earlier unverified Time In becomes approved');
  const o_v1 = await scan(o_en.d.deviceId, o_P.kp); ok(o_v1.s === 200 && o_v1.d.emp === 'E02' && !o_v1.d.unverified, 'later scans are fingerprint only');
  // typing a different name later goes back to approval
  const o_v2 = await scan(o_en.d.deviceId, o_P.kp, { rename: true }); ok(o_v2.d.needsName, 'rename asks for a name again');
  const o_c2 = await j('POST', '/api/device/claim', { claimToken: o_v2.d.claimToken, name: 'Maria Santos', lat: 14.6, lng: 121 }); ok(o_c2.s === 200 && o_c2.d.unverified && o_c2.d.emp === 'E01', 'switching to another employee is unverified until HR approves');
  ok((await j('POST', '/api/devices/reject', { id: o_en.d.deviceId }, t)).s === 200, 'HR rejects the switch');
  const o_v3 = await scan(o_en.d.deviceId, o_P.kp); ok(o_v3.d.emp === 'E02' && !o_v3.d.unverified, 'rejected switch: phone keeps its approved employee');
  const o_wh = await j('POST', '/api/device/where', { lat: 14.6, lng: 121 }); ok(o_wh.s === 200 && o_wh.d.known && o_wh.d.mode === 'OFFICE', 'where: inside office');
  await j('POST', '/api/devices/status', { id: o_en.d.deviceId, status: 'revoked' }, t);
  ok((await j('POST', '/api/device/challenge', { deviceId: o_en.d.deviceId })).s === 403, 'revoked phone cannot scan');
  await j('POST', '/api/devices/status', { id: dev, status: 'revoked' }, t);
  ok((await j('POST', '/api/device/challenge', { deviceId: dev })).s === 403, 'revoked phone cannot punch');
  // approval sync: phone status reports approval and today's entries; stale desktop copy cannot un-approve
  const o_st = await j('POST', '/api/device/status', { deviceId: o_en.d.deviceId }); ok(o_st.s === 200 && o_st.d.pending === false && Array.isArray(o_st.d.today), 'phone status reports pending flag and today list');
  const o_up2 = (await j('GET', '/api/punches', null, t)).d.punches.find(x => x.id === o_up.id); ok(o_up2.method === 'phone-bio' && o_up2.status === 'approved', 'approval flips punch method to phone-bio');
  const o_stt = (await j('GET', '/api/state', null, t)).d; o_stt.state.punches = [Object.assign({}, o_up2, { status: 'flagged' })]; await j('PUT', '/api/state', { state: o_stt.state }, t);
  ok((await j('GET', '/api/punches', null, t)).d.punches.find(x => x.id === o_up.id).status === 'approved', 'stale desktop copy cannot un-approve');
  // clean-up tools: app data is never touched
  ok((await j('POST', '/api/devices/remove', { id: o_en.d.deviceId })).s === 401, 'remove phone needs admin');
  ok((await j('POST', '/api/devices/remove', { id: o_en.d.deviceId }, t)).s === 200, 'admin removes a phone');
  ok(!(await j('GET', '/api/devices', null, t)).d.devices.some(x => x.id === o_en.d.deviceId), 'removed phone is gone');
  ok((await j('POST', '/api/punches/clear', {}, t)).s === 400, 'clear punches needs confirm');
  ok((await j('POST', '/api/punches/clear', { confirm: 'CLEAR' }, t)).s === 200 && (await j('GET', '/api/punches', null, t)).d.punches.length === 0, 'punches cleared');
  ok((await j('GET', '/api/state', null, t)).d.state.employees.length > 0, 'app data untouched');
  console.log(fail ? fail + ' FAILED' : 'ALL PASSED'); srv.kill(); try { fs.unlinkSync(data); } catch (e) { } process.exit(fail ? 1 : 0);
})();
