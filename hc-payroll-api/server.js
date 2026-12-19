'use strict';
// HC Payroll API. Stores the app state + punches in Postgres (Railway) or a JSON file (local dev).
// Clients: (1) the WebView2 payroll app (bearer token from /api/login), (2) employee phones (/clock + /api/punch).
const express = require('express');
const crypto = require('crypto');
const path = require('path');
const fs = require('fs');

const PORT = process.env.PORT || 3000;
const ADMIN_PASSWORD = process.env.ADMIN_PASSWORD || '';
const ADMIN_USER = (process.env.ADMIN_USER || 'Admin').toLowerCase();
const TOKEN_SECRET = process.env.TOKEN_SECRET || ADMIN_PASSWORD;
const ALLOWED_ORIGINS = (process.env.ALLOWED_ORIGINS || '*').split(',').map(s => s.trim());
const GEOFENCE_M = Number(process.env.GEOFENCE_M || 0); // 0 = don't check
const SITE_LAT = Number(process.env.SITE_LAT || 0), SITE_LNG = Number(process.env.SITE_LNG || 0);

if (!ADMIN_PASSWORD) { console.error('ADMIN_PASSWORD env var is required'); process.exit(1); }

// ---------- storage ----------
// prefix '' is Production. prefix 'dev_' is the Development space: same shape, its own tables (or its own file).
const TABLES = /\b(punches_emp_date|login_emp_time|app_state|punches|logins|zoho_leaves|devices|enrol_codes|employee_pins|fingerprints)\b/g;
async function makeStore(prefix = '') {
  if (process.env.DATABASE_URL) {
    const { Pool } = require('pg');
    const pool = new Pool({ connectionString: process.env.DATABASE_URL, ssl: process.env.PGSSL === 'off' ? false : { rejectUnauthorized: false } });
    const run = (sql, args) => pool.query(sql.replace(TABLES, prefix + '$1'), args);   // every statement goes through here
    await run(`CREATE TABLE IF NOT EXISTS app_state (id int PRIMARY KEY, data jsonb NOT NULL, updated_at timestamptz NOT NULL DEFAULT now());
      CREATE TABLE IF NOT EXISTS punches (id bigserial PRIMARY KEY, emp text NOT NULL, date text NOT NULL, t text NOT NULL, type text NOT NULL, mode text, method text, site text, status text, device text, lat double precision, lng double precision, created_at timestamptz NOT NULL DEFAULT now());
      CREATE INDEX IF NOT EXISTS punches_emp_date ON punches(emp, date);
      CREATE TABLE IF NOT EXISTS devices (id text PRIMARY KEY, emp text NOT NULL, pubkey text NOT NULL, model text, status text NOT NULL DEFAULT 'approved', created_at timestamptz NOT NULL DEFAULT now(), claim jsonb);
      ALTER TABLE punches ADD COLUMN IF NOT EXISTS city text;
      ALTER TABLE devices ADD COLUMN IF NOT EXISTS claim jsonb;
      ALTER TABLE devices ADD COLUMN IF NOT EXISTS last_claim jsonb;
      CREATE TABLE IF NOT EXISTS enrol_codes (emp text PRIMARY KEY, salt text NOT NULL, hash text NOT NULL, expires timestamptz NOT NULL, tries int NOT NULL DEFAULT 0);
      CREATE TABLE IF NOT EXISTS employee_pins (emp text PRIMARY KEY, salt text NOT NULL, hash text NOT NULL, tries int NOT NULL DEFAULT 0, locked_until timestamptz);
      CREATE TABLE IF NOT EXISTS zoho_leaves (id bigserial PRIMARY KEY, at timestamptz NOT NULL DEFAULT now(), form text, data jsonb NOT NULL);
CREATE TABLE IF NOT EXISTS logins (id bigserial PRIMARY KEY, at timestamptz NOT NULL DEFAULT now(), user_name text, ip text, agent text, device text, lat double precision, lng double precision, city text, ok boolean NOT NULL DEFAULT true);
      CREATE INDEX IF NOT EXISTS login_emp_time ON logins(at DESC);
      CREATE TABLE IF NOT EXISTS fingerprints (emp text NOT NULL, finger text NOT NULL, data text, updated bigint NOT NULL, removed boolean NOT NULL DEFAULT false, PRIMARY KEY(emp, finger));`);
    return {
      kind: 'postgres',
      async resetAll() { await run('DELETE FROM app_state; DELETE FROM punches;'); },
      async removeDevice(id) { await run('DELETE FROM devices WHERE id=$1', [id]); },
      async clearPunches() { await run('DELETE FROM punches'); },
      async stateUpdated() { const r = await run('SELECT updated_at FROM app_state WHERE id=1'); return r.rows[0] ? r.rows[0].updated_at : null; },
      async getState() { const r = await run('SELECT data, updated_at FROM app_state WHERE id=1'); return r.rows[0] ? { data: r.rows[0].data, updated: r.rows[0].updated_at } : null; },
      async putState(d) { await run('INSERT INTO app_state(id,data,updated_at) VALUES(1,$1,now()) ON CONFLICT(id) DO UPDATE SET data=$1, updated_at=now()', [d]); },
      async listPunches(since) { const r = await run('SELECT * FROM punches WHERE id>$1 ORDER BY id', [since || 0]); return r.rows.map(rowToPunch); },
      async addZohoLeave(form, data) { await run('INSERT INTO zoho_leaves(form,data) VALUES($1,$2)', [form, data]); },
      async listZohoLeaves() { const r = await run('SELECT * FROM zoho_leaves ORDER BY id DESC LIMIT 500'); return r.rows.map(z => ({ id: String(z.id), at: z.at, form: z.form, data: z.data })); },
      async addLogin(x) { await run('INSERT INTO logins(user_name,ip,agent,device,lat,lng,city,ok) VALUES($1,$2,$3,$4,$5,$6,$7,$8)', [x.user, x.ip, x.agent, x.device, x.lat, x.lng, x.city, x.ok !== false]); },
      async listLogins(limit) { const r = await run('SELECT * FROM logins ORDER BY id DESC LIMIT $1', [Math.min(limit || 500, 2000)]); return r.rows.map(l => ({ id: String(l.id), at: l.at, user: l.user_name, ip: l.ip, agent: l.agent, device: l.device, lat: l.lat, lng: l.lng, city: l.city, ok: l.ok })); },
      async addPunch(p) { const r = await run('INSERT INTO punches(emp,date,t,type,mode,method,site,status,device,lat,lng) VALUES($1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11) RETURNING *', [p.emp, p.date, p.t, p.type, p.mode, p.method, p.site, p.status, p.device, p.lat, p.lng]); return rowToPunch(r.rows[0]); },
      async setPunchCity(id, city) { await run('UPDATE punches SET city=$2 WHERE id=$1', [id, city]); },
      async setPunchType(id, type) { await run('UPDATE punches SET type=$2 WHERE id=$1', [id, type]); },
      async setPunchTime(id, t) { await run('UPDATE punches SET t=$2 WHERE id=$1', [id, t]); },
      async getPunch(id) { const r = await run('SELECT * FROM punches WHERE id=$1', [id]); return r.rows[0] ? rowToPunch(r.rows[0]) : null; },
      async setPunchStatus(id, status, method) { await run('UPDATE punches SET status=$2, method=COALESCE($3, method) WHERE id=$1', [id, status, method || null]); },
      async lastPunch(emp, date) { const r = await run('SELECT * FROM punches WHERE emp=$1 AND date=$2 ORDER BY id DESC LIMIT 1', [emp, date]); return r.rows[0] ? rowToPunch(r.rows[0]) : null; },
      async getDevice(id) { const r = await run('SELECT * FROM devices WHERE id=$1', [id]); return r.rows[0] || null; },
      async addDevice(d) { await run('INSERT INTO devices(id,emp,pubkey,model,status) VALUES($1,$2,$3,$4,$5)', [d.id, d.emp, d.pubkey, d.model, d.status]); },
      async listDevices() { const r = await run('SELECT id,emp,model,status,created_at,claim,last_claim FROM devices ORDER BY created_at DESC'); return r.rows; },
      async setDeviceClaim(id, claim) { await run('UPDATE devices SET claim=$2 WHERE id=$1', [id, claim ? JSON.stringify(claim) : null]); },
      async approveDeviceClaim(id) { await run("UPDATE devices SET emp=claim->>'emp', last_claim=claim, claim=NULL, status='approved' WHERE id=$1 AND claim IS NOT NULL", [id]); },
      async setDeviceStatus(id, status) { await run('UPDATE devices SET status=$2 WHERE id=$1', [id, status]); },
      async setDeviceEmp(id, emp) { await run("UPDATE devices SET emp=$2, status='approved' WHERE id=$1", [id, emp]); },
      async setEnrol(emp, salt, hash, expires) { await run('INSERT INTO enrol_codes(emp,salt,hash,expires,tries) VALUES($1,$2,$3,$4,0) ON CONFLICT(emp) DO UPDATE SET salt=$2,hash=$3,expires=$4,tries=0', [emp, salt, hash, expires]); },
      async getEnrol(emp) { const r = await run('SELECT * FROM enrol_codes WHERE emp=$1', [emp]); return r.rows[0] || null; },
      async enrolTry(emp) { await run('UPDATE enrol_codes SET tries=tries+1 WHERE emp=$1', [emp]); },
      async delEnrol(emp) { await run('DELETE FROM enrol_codes WHERE emp=$1', [emp]); },
      async getPin(emp) { const r = await run('SELECT * FROM employee_pins WHERE emp=$1', [emp]); return r.rows[0] || null; },
      async setPin(emp, salt, hash) { await run('INSERT INTO employee_pins(emp,salt,hash,tries,locked_until) VALUES($1,$2,$3,0,NULL) ON CONFLICT(emp) DO UPDATE SET salt=$2,hash=$3,tries=0,locked_until=NULL', [emp, salt, hash]); },
      async pinFail(emp) { const r = await run("UPDATE employee_pins SET tries=tries+1, locked_until=CASE WHEN tries+1>=5 THEN now()+interval '15 minutes' ELSE locked_until END WHERE emp=$1 RETURNING tries, locked_until", [emp]); return r.rows[0]; },
      async pinOk(emp) { await run('UPDATE employee_pins SET tries=0, locked_until=NULL WHERE emp=$1', [emp]); },
      async listFingerprints() { const r = await run('SELECT emp, finger, updated, removed FROM fingerprints ORDER BY emp, finger'); return r.rows.map(x => ({ emp: x.emp, finger: x.finger, updated: Number(x.updated), removed: !!x.removed })); },
      async getFingerprint(emp, finger) { const r = await run('SELECT data, updated, removed FROM fingerprints WHERE emp=$1 AND finger=$2', [emp, finger]); const x = r.rows[0]; return x ? { data: x.data, updated: Number(x.updated), removed: !!x.removed } : null; },
      // one statement, so two PCs saving at the same moment cannot let the older one win
      async putFingerprint(f) { const r = await run('INSERT INTO fingerprints(emp,finger,data,updated,removed) VALUES($1,$2,$3,$4,$5) ON CONFLICT(emp,finger) DO UPDATE SET data=$3, updated=$4, removed=$5 WHERE fingerprints.updated < $4 RETURNING emp', [f.emp, f.finger, f.data, f.updated, f.removed]); return r.rows.length > 0; },
    };
  }
  // local JSON-file store (dev/testing only)
  const base = process.env.DATA_FILE || path.join(__dirname, 'data.json');
  const file = prefix ? base.replace(/(\.[^./\\]*)?$/, '-dev$1') : base;
  let db = { state: null, updated: null, punches: [], pins: {}, nid: 1, logins: [], devices: [], enrol: {}, fingerprints: {} };
  try { db = Object.assign(db, JSON.parse(fs.readFileSync(file, 'utf8'))); } catch (e) { }
  const flush = () => fs.writeFileSync(file, JSON.stringify(db));
  return {
    kind: 'file',
    async resetAll() { db.state = null; db.updated = null; db.punches = []; db.nid = 1; flush(); },
    async removeDevice(id) { db.devices = db.devices.filter(d => d.id !== id); flush(); },
    async clearPunches() { db.punches = []; db.nid = 1; flush(); },
    async stateUpdated() { return db.state ? db.updated : null; },
    async getState() { return db.state ? { data: db.state, updated: db.updated } : null; },
    async putState(d) { db.state = d; db.updated = new Date().toISOString(); flush(); },
    async listPunches(since) { return db.punches.filter(p => p.id > (since || 0)); },
    async addZohoLeave(form, data) { (db.zl = db.zl || []).push({ id: String(Date.now()) + Math.random().toString(36).slice(2, 5), at: new Date().toISOString(), form, data }); flush(); },
    async listZohoLeaves() { return (db.zl || []).slice().reverse().slice(0, 500); },
    async addLogin(x) { db.logins.push(Object.assign({ id: String(Date.now()) + Math.random().toString(36).slice(2, 6), at: new Date().toISOString() }, x)); if (db.logins.length > 2000) db.logins = db.logins.slice(-2000); flush(); },
    async listLogins(limit) { return db.logins.slice().reverse().slice(0, Math.min(limit || 500, 2000)); },
    async addPunch(p) { const q = Object.assign({}, p, { id: db.nid++ }); db.punches.push(q); flush(); return q; },
    async setPunchCity(id, city) { const p = db.punches.find(x => x.id === id); if (p) { p.city = city; flush(); } },
    async setPunchType(id, type) { const p = db.punches.find(x => x.id === id); if (p) { p.type = type; flush(); } },
    async setPunchTime(id, t) { const p = db.punches.find(x => x.id === id); if (p) { p.t = t; flush(); } },
    async getPunch(id) { return db.punches.find(x => x.id === id) || null; },
    async setPunchStatus(id, status, method) { const p = db.punches.find(x => x.id === id); if (p) { p.status = status; if (method) p.method = method; flush(); } },
    async lastPunch(emp, date) { const a = db.punches.filter(p => p.emp === emp && p.date === date); return a[a.length - 1] || null; },
    async getDevice(id) { return db.devices.find(d => d.id === id) || null; },
    async addDevice(d) { db.devices.push(Object.assign({ created_at: new Date().toISOString() }, d)); flush(); },
    async listDevices() { return db.devices.map(d => ({ id: d.id, emp: d.emp, model: d.model, status: d.status, created_at: d.created_at, claim: d.claim || null, last_claim: d.last_claim || null })); },
    async setDeviceClaim(id, claim) { const d = db.devices.find(x => x.id === id); if (d) { d.claim = claim || null; flush(); } },
    async approveDeviceClaim(id) { const d = db.devices.find(x => x.id === id); if (d && d.claim) { d.emp = d.claim.emp; d.last_claim = d.claim; d.claim = null; d.status = 'approved'; flush(); } },
    async setDeviceStatus(id, status) { const d = db.devices.find(x => x.id === id); if (d) { d.status = status; flush(); } },
    async setDeviceEmp(id, emp) { const d = db.devices.find(x => x.id === id); if (d) { d.emp = emp; d.status = 'approved'; flush(); } },
    async setEnrol(emp, salt, hash, expires) { db.enrol[emp] = { emp, salt, hash, expires, tries: 0 }; flush(); },
    async getEnrol(emp) { return db.enrol[emp] || null; },
    async enrolTry(emp) { if (db.enrol[emp]) { db.enrol[emp].tries++; flush(); } },
    async delEnrol(emp) { delete db.enrol[emp]; flush(); },
    async getPin(emp) { return db.pins[emp] || null; },
    async setPin(emp, salt, hash) { db.pins[emp] = { emp, salt, hash, tries: 0, locked_until: null }; flush(); },
    async pinFail(emp) { const p = db.pins[emp]; p.tries++; if (p.tries >= 5) p.locked_until = new Date(Date.now() + 15 * 60000).toISOString(); flush(); return p; },
    async pinOk(emp) { const p = db.pins[emp]; if (p) { p.tries = 0; p.locked_until = null; flush(); } },
    async listFingerprints() { return Object.values(db.fingerprints).map(f => ({ emp: f.emp, finger: f.finger, updated: f.updated, removed: f.removed })).sort((a, b) => (a.emp + '|' + a.finger).localeCompare(b.emp + '|' + b.finger)); },
    async getFingerprint(emp, finger) { return db.fingerprints[emp + '|' + finger] || null; },
    async putFingerprint(f) { const k = f.emp + '|' + f.finger, old = db.fingerprints[k]; if (old && old.updated >= f.updated) return false; db.fingerprints[k] = Object.assign({}, f); flush(); return true; },
  };
}
function rowToPunch(r) { return { id: Number(r.id), emp: r.emp, date: r.date, t: r.t, type: r.type, mode: r.mode, method: r.method, site: r.site, status: r.status, device: r.device, lat: r.lat, lng: r.lng, city: r.city || null }; }

// ---------- auth ----------
const sign = s => crypto.createHmac('sha256', TOKEN_SECRET).update(s).digest('base64url');
function makeToken(role, space) { const body = Buffer.from(JSON.stringify({ role, space: space || 'prod', exp: Date.now() + 12 * 3600e3 })).toString('base64url'); return body + '.' + sign(body); }
function readToken(tok) {
  if (!tok) return null; const [b, s] = tok.split('.'); if (!b || !s) return null;
  const good = sign(b); if (s.length !== good.length || !crypto.timingSafeEqual(Buffer.from(s), Buffer.from(good))) return null;
  try { const o = JSON.parse(Buffer.from(b, 'base64url').toString()); return o.exp > Date.now() ? o : null; } catch (e) { return null; }
}
const safeEq = (a, b) => { const x = Buffer.from(String(a)), y = Buffer.from(String(b)); return x.length === y.length && crypto.timingSafeEqual(x, y); };
function adminGate(req, res, next) { const t = readToken((req.headers.authorization || '').replace(/^Bearer /, '')); if (!t) return res.status(401).json({ error: 'unauthorized' }); req.auth = t; next(); }
const hashPin = (pin, salt) => crypto.scryptSync(String(pin), salt, 32).toString('hex');
const loginTries = new Map();

// ---------- fingerprint templates are encrypted before they are stored ----------
// FP_KEY = 32 random bytes, base64. Without it the fingerprint endpoints are off. Losing it means enrolling again.
const fpKey = (() => { const k = Buffer.from(process.env.FP_KEY || '', 'base64'); return k.length === 32 ? k : null; })();
// emp and finger are bound to the cipher text, so a row moved to another employee does not decrypt
function seal(plain, aad) { const iv = crypto.randomBytes(12), c = crypto.createCipheriv('aes-256-gcm', fpKey, iv); c.setAAD(Buffer.from(aad)); const body = Buffer.concat([c.update(plain), c.final()]); return [iv, c.getAuthTag(), body].map(b => b.toString('base64')).join('.'); }
function unseal(sealed, aad) { const [iv, tag, body] = String(sealed).split('.').map(x => Buffer.from(x, 'base64')); const d = crypto.createDecipheriv('aes-256-gcm', fpKey, iv, { authTagLength: 16 }); d.setAAD(Buffer.from(aad)); d.setAuthTag(tag); return Buffer.concat([d.update(body), d.final()]); }
function fpOn(req, res, next) { if (!fpKey) return res.status(503).json({ error: 'fingerprint cloud is not set up (FP_KEY)' }); next(); }
const fpEmp = v => typeof v === 'string' && /^[A-Z0-9_-]{1,20}$/.test(v), fpFinger = v => typeof v === 'string' && /^[A-Za-z0-9 _-]{1,40}$/.test(v);

// ---------- helpers ----------
const phNow = () => { const d = new Date(Date.now() + 8 * 3600e3); const iso = d.toISOString(); return { date: iso.slice(0, 10), t: iso.slice(11, 16) }; }; // Asia/Manila (UTC+8)
function meters(a, b, c, d) { const R = 6371000, r = x => x * Math.PI / 180, dl = r(c - a), dg = r(d - b); const h = Math.sin(dl / 2) ** 2 + Math.cos(r(a)) * Math.cos(r(c)) * Math.sin(dg / 2) ** 2; return 2 * R * Math.asin(Math.sqrt(h)); }
function mergePunches(clientP, serverP) { const m = new Map(serverP.map(p => [p.id, p])); (clientP || []).forEach(p => { if (m.has(p.id)) m.set(p.id, Object.assign({}, m.get(p.id), { status: p.status })); }); return [...m.values()].sort((a, b) => a.id - b.id); }

// same-employee cooldown (minutes) from the app policy; blocks accidental double scans
async function cooldownLeft(store, emp, date, t, type) {   // only repeating the SAME action (IN after IN) is blocked; IN then OUT is always allowed
  const st = await store.getState(); const gap = Number(process.env.PUNCH_COOLDOWN_MIN || (st && st.data.policy && st.data.policy.punchCooldownMin) || 10);
  if (!gap || gap <= 0) return 0; const last = await store.lastPunch(emp, date); if (!last) return 0; if (type && last.type !== type) return 0;
  const toM = x => Number(x.slice(0, 2)) * 60 + Number(x.slice(3, 5)); const diff = toM(t) - toM(last.t);
  return diff >= 0 && diff < gap ? gap - diff : 0;
}

// the punch the next one answers: today's, or a Time In from the last 18 hours still waiting for its Time Out (night shift)
async function openPunch(store, emp, date, t) {
  const last = await store.lastPunch(emp, date); if (last) return last;
  const y = new Date(Date.parse(date + 'T00:00:00Z') - 864e5).toISOString().slice(0, 10), prev = await store.lastPunch(emp, y);
  if (!prev || prev.type !== 'IN') return null;
  const mins = x => Number(x.slice(0, 2)) * 60 + Number(x.slice(3, 5));
  if (1440 - mins(prev.t) + mins(t) > 18 * 60) return null;
  // same rule as the desktop app: a shift that ended 6 hours ago is closed (it waits for approval), so it cannot swallow today's Time In
  const st = await store.getState(), d = (st && st.data) || {}, shifts = d.shifts || [], who = (d.employees || []).find(e => e.id === emp) || {};
  const code = (d.schedule || {})[emp + '|' + y] || who.shift, shift = shifts.find(s => s.code === code) || shifts.find(s => s.code === who.shift) || shifts[0];
  if (!shift) return prev;
  const end = mins(shift.out) + (mins(shift.out) <= mins(shift.in) ? 1440 : 0);
  return end > mins(prev.t) && 1440 + mins(t) >= end + 360 ? null : prev;
}

// one Time In and one Time Out per day (rejected records do not count). Returns why a phone punch must be refused.
async function dayBlock(store, emp, date, t, type) {
  const mine = (await store.listPunches(0)).filter(p => p.emp === emp && p.status !== 'rejected');
  const open = await openPunch(store, emp, date, t), isOpen = open && open.type === 'IN';
  const todayIn = mine.filter(p => p.date === date && p.type === 'IN').pop(), todayOut = mine.filter(p => p.date === date && p.type === 'OUT').pop();
  if (type === 'IN') return isOpen ? 'Already timed in at ' + open.t : todayIn ? 'Already timed in today at ' + todayIn.t : '';
  return !isOpen && todayOut ? 'Already timed out at ' + todayOut.t : '';
}

// ---------- the API, built once per space ----------
function createApi(saved, space) {
  space = space || 'prod';
  // each space has its own password and its tokens only work in that space (a Production token is refused on /dev and the reverse)
  const spacePw = space === 'dev' ? (String(process.env.DEV_PASSWORD || '').replace(/^null$/, '')) : ADMIN_PASSWORD;
  const adminOnly = (req, res, next) => adminGate(req, res, () => (req.auth.space || 'prod') === space ? next() : res.status(401).json({ error: 'unauthorized' }));
  const app = express.Router();
  // payroll answers must not stay as readable copies in a PC's browser cache
  app.use('/api', (req, res, next) => { res.setHeader('Cache-Control', 'no-store'); next(); });

  // live updates: every change to this space's data is announced to the PCs listening to this space
  const listeners = new Set();
  const tell = what => listeners.forEach(res => res.write('data: ' + what + '\n\n'));
  const store = Object.assign({}, saved);
  for (const [fn, what] of Object.entries({ putState: 'state', resetAll: 'state', addPunch: 'punches', setPunchStatus: 'punches', setPunchCity: 'punches', clearPunches: 'punches', putFingerprint: 'fp' }))
    store[fn] = async (...args) => { const out = await saved[fn](...args); if (out !== false) tell(what); return out; };

  // admin login (payroll app)
  app.post('/api/login', (req, res) => {
    const ip = req.ip, tryKey = space + '|' + ip, rec = loginTries.get(tryKey) || { n: 0, until: 0 };   // counted per space and per address
    if (rec.until > Date.now()) return res.status(429).json({ error: 'too many attempts, try later' });
    if (!spacePw) return res.status(503).json({ error: 'this space has no password set on the server' });
    const body = req.body || {}, userOk = String(body.username || '').trim().toLowerCase() === ADMIN_USER, pwOk = !!spacePw && safeEq(body.password || '', spacePw);
    // audit: who signed in, from which PC and where (the app sends its GPS, the proxy gives the IP). Never blocks a sign-in.
    const aud = { user: String(body.username || '').trim() || '(none)', ip, agent: String(req.headers['user-agent'] || '').slice(0, 200), device: String(body.device || '').slice(0, 120) || null, lat: Number.isFinite(+body.lat) ? +body.lat : null, lng: Number.isFinite(+body.lng) ? +body.lng : null, city: String(body.city || '').slice(0, 120) || null };
    store.addLogin(Object.assign({}, aud, { ok: userOk && pwOk })).catch(() => { });
    if (userOk && pwOk) { loginTries.delete(tryKey); return res.json({ token: makeToken('admin', space), expiresInHours: 12 }); }
    rec.n++; if (rec.n >= 8) { rec.until = Date.now() + 10 * 60000; rec.n = 0; } loginTries.set(tryKey, rec);
    res.status(401).json({ error: 'wrong username or password' });
  });

  // Zoho Forms "Leave Request" -> the payroll's leave approval queue.
  // Zoho Forms > Settings > Integrations > Webhooks posts each submission here (JSON). The shared secret ZOHO_LEAVE_SECRET is set on Railway; it is
  // sent as ?secret=... on the webhook URL. Nothing here reads or stores a Zoho login: Zoho pushes, we only receive.
  app.post('/api/zoho/leave', express.urlencoded({ extended: true }), async (req, res) => {
    const want = String(process.env.ZOHO_LEAVE_SECRET || '');
    if (!want) return res.status(503).json({ error: 'ZOHO_LEAVE_SECRET is not set on the server' });
    if (!safeEq(String(req.query.secret || req.headers['x-secret'] || ''), want)) return res.status(401).json({ error: 'wrong secret' });
    const data = req.body && typeof req.body === 'object' ? req.body : {};
    if (!Object.keys(data).length) return res.status(400).json({ error: 'empty submission' });
    await store.addZohoLeave(String(process.env.ZOHO_LEAVE_FORM_ID || '1452249000000773354'), data);
    res.json({ ok: true });
  });
  app.get('/api/zoho/leaves', adminOnly, async (req, res) => res.json({ leaves: await store.listZohoLeaves() }));

  // login audit (admin only, nothing is deleted, sign-ins keep piling up newest first)
  app.get('/api/logins', adminOnly, async (req, res) => res.json({ logins: await store.listLogins(+req.query.limit) }));

  // link to the PRIVATE releases repo (GITHUB_REPO = owner/name). GitHub decides who can open it; the server holds no GitHub token.
  // kiosk.key for an unattended attendance PC: only after a successful sign-in on the site. The key never ships inside the public zip.
  app.get('/api/kiosk-key', adminOnly, (req, res) => {
    const k = String(process.env.KIOSK_KEY || ''); if (k.length < 32) return res.status(503).json({ error: 'KIOSK_KEY is not set on the server' });
    res.set('Cache-Control', 'no-store'); res.set('Content-Disposition', 'attachment; filename="kiosk.key"'); res.type('text/plain').send(k);
  });
  app.get('/api/app-link', adminOnly, (req, res) => {
    const repo = String(process.env.GITHUB_REPO || '').trim();
    if (!/^[\w.-]+\/[\w.-]+$/.test(repo)) return res.status(503).json({ error: 'GITHUB_REPO is not set on the server' });
    // direct file link: GitHub redirects "latest/download/<asset>" to the newest release's zip, so the button starts the download.
    res.json({ url: 'https://github.com/' + repo + '/releases/latest/download/HC-Payroll-win-x64.zip', page: 'https://github.com/' + repo + '/releases/latest' });
  });

  // app state (admin). Punches live in their own table; the client's copy is merged, never authoritative.
  app.get('/api/state', adminOnly, async (req, res) => {
    const s = await store.getState(); if (!s) return res.json({ state: null });
    const st = s.data; st.punches = await store.listPunches(0); st.pid = (st.punches.at(-1) || { id: 0 }).id + 1;
    res.json({ state: st, updated: s.updated });
  });
  app.put('/api/state', adminOnly, async (req, res) => {
    const st = req.body && req.body.state; if (!st || typeof st !== 'object') return res.status(400).json({ error: 'state required' });
    const server = await store.listPunches(0);
    // seed: on the first upload (or while the server has no punches) import the client's records, skipping any already here
    const seed = !server.length || !(await store.getState()), same = p => server.some(x => x.emp === p.emp && x.date === p.date && x.t === p.t && x.type === p.type);
    let punches = server;
    if (seed && Array.isArray(st.punches) && st.punches.length) { for (const p of st.punches) if (!same(p)) await store.addPunch({ emp: p.emp, date: p.date, t: p.t, type: p.type, mode: p.mode, method: p.method, site: p.site, status: p.status, device: p.device, lat: null, lng: null }); punches = await store.listPunches(0); }
    else for (const p of (st.punches || [])) { const sp = server.find(x => x.id === p.id); if (sp && sp.status !== p.status && !(p.status === 'flagged' && sp.status !== 'flagged')) await store.setPunchStatus(p.id, p.status); }
    const copy = Object.assign({}, st); delete copy.punches; delete copy.pid;
    await store.putState(copy);
    res.json({ ok: true, punches: punches.length });
  });
  app.get('/api/punches', adminOnly, async (req, res) => res.json({ punches: await store.listPunches(Number(req.query.since || 0)) }));

  // Correct the IN/OUT type of existing punches (e.g. a night-shift punch saved the wrong way round). Type only, nothing else.
  // Body: { changes: [{ id, type: 'IN'|'OUT' }], apply: true }. Without apply:true it is a dry run and changes nothing.
  app.post('/api/punches/type', adminOnly, async (req, res) => {
    const list = (req.body || {}).changes;
    if (!Array.isArray(list) || !list.length || list.length > 500) return res.status(400).json({ error: 'send changes: [{id, type}] (1-500)' });
    const plan = [];
    for (const c of list) {
      const id = Number(c && c.id); const type = c && c.type;
      if (!Number.isInteger(id) || !['IN', 'OUT'].includes(type)) return res.status(400).json({ error: 'invalid change', change: c });
      const p = await store.getPunch(id); if (!p) return res.status(404).json({ error: 'no punch with id ' + id });
      plan.push({ id, emp: p.emp, date: p.date, t: p.t, from: p.type, to: type, noop: p.type === type });
    }
    if ((req.body || {}).apply !== true) return res.json({ ok: true, dryRun: true, plan });
    for (const x of plan) if (!x.noop) { await store.setPunchType(x.id, x.to); console.log('AUDIT punch type', JSON.stringify({ by: req.auth && req.auth.u, at: new Date().toISOString(), id: x.id, emp: x.emp, date: x.date, t: x.t, from: x.from, to: x.to })); }
    res.json({ ok: true, dryRun: false, changed: plan.filter(x => !x.noop).length, plan });
  });

  // Correct the clock time of existing punches. Each change must state the time it expects to find (from) so a stale list can never overwrite a newer value.
  // Body: { changes: [{ id, from: 'HH:MM', to: 'HH:MM' }], apply: true }. Without apply:true it is a dry run.
  app.post('/api/punches/time', adminOnly, async (req, res) => {
    const list = (req.body || {}).changes, hm = /^([01]\d|2[0-3]):[0-5]\d$/;
    if (!Array.isArray(list) || !list.length || list.length > 500) return res.status(400).json({ error: 'send changes: [{id, from, to}] (1-500)' });
    const plan = [];
    for (const c of list) {
      const id = Number(c && c.id);
      if (!Number.isInteger(id) || !hm.test(String(c.from)) || !hm.test(String(c.to))) return res.status(400).json({ error: 'invalid change', change: c });
      const p = await store.getPunch(id); if (!p) return res.status(404).json({ error: 'no punch with id ' + id });
      if (String(p.t).slice(0, 5) !== c.from) return res.status(409).json({ error: 'punch ' + id + ' is at ' + p.t + ', not ' + c.from + '; nothing changed', change: c });
      plan.push({ id, emp: p.emp, date: p.date, type: p.type, from: p.t, to: String(p.t).length > 5 ? c.to + String(p.t).slice(5) : c.to, noop: String(p.t).slice(0, 5) === c.to });
    }
    if ((req.body || {}).apply !== true) return res.json({ ok: true, dryRun: true, plan });
    for (const x of plan) if (!x.noop) { await store.setPunchTime(x.id, x.to); console.log('AUDIT punch time', JSON.stringify({ by: req.auth && req.auth.u, at: new Date().toISOString(), id: x.id, emp: x.emp, date: x.date, type: x.type, from: x.from, to: x.to })); }
    res.json({ ok: true, dryRun: false, changed: plan.filter(x => !x.noop).length, plan });
  });

  // attendance kiosk (scanner PC): signed-in app records a punch; server stamps nothing but validates and stores it
  app.post('/api/punch/kiosk', adminOnly, async (req, res) => {
    const b = req.body || {}; const emp = String(b.emp || '').trim().toUpperCase();
    if (!/^[A-Z0-9_-]{1,20}$/.test(emp) || !/^\d{4}-\d\d-\d\d$/.test(b.date || '') || !/^\d\d:\d\d$/.test(b.t || '') || !['IN', 'OUT'].includes(b.type)) return res.status(400).json({ error: 'invalid punch' });
    const wait = await cooldownLeft(store, emp, b.date, b.t, b.type); if (wait) return res.status(429).json({ error: 'already punched, try again in ' + wait + ' min' });
    const p = await store.addPunch({ emp, date: b.date, t: b.t, type: b.type, mode: b.mode === 'SITE' ? 'SITE' : 'OFFICE', method: ['reader', 'manual', 'fp', 'face'].includes(b.method) ? b.method : 'reader', site: String(b.site || 'HQ').slice(0, 20), status: b.status === 'flagged' ? 'flagged' : 'ok', device: 'kiosk', lat: null, lng: null });
    res.json({ ok: true, punch: p });
  });

  // ===== Attendance screen with nobody signed in: open by design (no key, no password) =====
  // It can only (1) read TODAY's time in/out as emp + time + type + site, and (2) add a time in/out. No payroll data, no edit, no delete.
  app.get('/api/kiosk/punches', async (req, res) => {
    const today = phNow().date, all = await store.listPunches(0);
    res.json({ punches: all.filter(p => p.date === today && p.status !== 'rejected').map(p => ({ id: p.id, emp: p.emp, date: p.date, t: p.t, type: p.type, mode: p.mode, method: p.method, site: p.site, status: p.status })) });
  });
  app.post('/api/kiosk/punch', async (req, res) => {
    const b = req.body || {}; const emp = String(b.emp || '').trim().toUpperCase();
    if (!/^[A-Z0-9_-]{1,20}$/.test(emp) || !/^\d{4}-\d\d-\d\d$/.test(b.date || '') || !/^\d\d:\d\d$/.test(b.t || '') || !['IN', 'OUT'].includes(b.type)) return res.status(400).json({ error: 'invalid punch' });
    { const st0 = await store.getState(); if (!st0 || !(st0.data.employees || []).some(e => e.id === emp)) return res.status(404).json({ error: 'employee not found' }); }   // only people in the database can punch
    const wait = await cooldownLeft(store, emp, b.date, b.t, b.type); if (wait) return res.status(429).json({ error: 'already punched, try again in ' + wait + ' min' });
    const p = await store.addPunch({ emp, date: b.date, t: b.t, type: b.type, mode: b.mode === 'SITE' ? 'SITE' : 'OFFICE', method: ['reader', 'manual', 'fp', 'face'].includes(b.method) ? b.method : 'reader', site: String(b.site || 'HQ').slice(0, 20), status: b.status === 'flagged' ? 'flagged' : 'ok', device: 'kiosk', lat: null, lng: null });
    res.json({ ok: true, punch: p });
  });

  // ===== Unattended kiosk: sign-in-free, key-protected, READ-ONLY roster + fingerprint pull =====
  // The kiosk PC holds KIOSK_KEY (set once on Railway and once on the PC). No person signs in, no admin password.
  // It can only read: (1) id + display name, (2) which fingers exist, (3) one template at a time. Nothing else, nothing written.
  const kioskKey = (req, res, next) => {
    const want = String(process.env.KIOSK_KEY || ''); if (process.env.FULL_SYNC === 'open') return next(); if (want.length < 32) return res.status(503).json({ error: 'kiosk key is not set up (KIOSK_KEY)' });
    const got = String(req.get('x-kiosk-key') || ''); if (!safeEq(got, want)) return res.status(401).json({ error: 'unauthorized' });
    next();
  };
  const kioskHits = new Map();   // simple per-IP brake so a stolen/guessing client cannot scrape everything quickly
  const kioskBrake = (req, res, next) => {
    const k = req.ip, now = Date.now(), h = (kioskHits.get(k) || []).filter(t => now - t < 60000); h.push(now); kioskHits.set(k, h);
    if (h.length > 120) return res.status(429).json({ error: 'slow down' }); next();
  };
  app.get('/api/kiosk/roster', kioskBrake, kioskKey, async (req, res) => {
    const st = await store.getState(), emps = ((st && st.data.employees) || []);
    res.json({ employees: emps.filter(e => e.status !== 'Resigned' && e.status !== 'Terminated').map(e => ({ id: e.id, name: e.name })) });
  });
  app.get('/api/kiosk/fingerprints', kioskBrake, kioskKey, fpOn, async (req, res) => res.json({ items: await store.listFingerprints() }));   // emp, finger, updated, removed - no template
  app.get('/api/kiosk/fingerprints/one', kioskBrake, kioskKey, fpOn, async (req, res) => {
    const emp = req.query.emp, finger = req.query.finger; if (!fpEmp(emp) || !fpFinger(finger)) return res.status(400).json({ error: 'emp and finger required' });
    const f = await store.getFingerprint(emp, finger); if (!f || f.removed || !f.data) return res.status(404).json({ error: 'fingerprint not found' });
    let plain; try { plain = unseal(f.data, emp + '|' + finger); } catch (e) { return res.status(422).json({ error: 'cannot decrypt this fingerprint (FP_KEY changed?)' }); }
    res.set('Cache-Control', 'no-store'); res.json({ data: plain.toString('base64'), updated: f.updated });
  });

  // ===== Old-DB bridge: password-free, add-only (spec section 12). X-Bridge-Key = BRIDGE_KEY, separate from the admin password and KIOSK_KEY. =====
  // It can read only emp id + legacy code, and the punch history; it can only ADD: a punch, a fingerprint that does not exist yet, one new employee.
  // It can never overwrite or delete, read names/rates, or touch the whole-state document.
  const bridgeKey = (req, res, next) => {
    const want = String(process.env.BRIDGE_KEY || ''); if (process.env.FULL_SYNC === 'open') return next(); if (want.length < 32) return res.status(503).json({ error: 'bridge key is not set up (BRIDGE_KEY)' });
    if (!safeEq(String(req.get('x-bridge-key') || ''), want)) return res.status(401).json({ error: 'unauthorized' });
    next();
  };
  const bridgeHits = new Map();
  const bridgeBrake = (req, res, next) => {
    const k = req.ip, now = Date.now(), h = (bridgeHits.get(k) || []).filter(t => now - t < 60000); h.push(now); bridgeHits.set(k, h);
    if (h.length > 600) return res.status(429).json({ error: 'slow down' }); next();
  };
  const bridgeAudit = (req, what) => store.addLogin({ user: 'bridge: ' + what, ip: req.ip, agent: String(req.get('user-agent') || '').slice(0, 120), device: String(req.get('x-bridge-pc') || '').slice(0, 40) || null, lat: null, lng: null, city: null, ok: true }).catch(() => { });
  const legacyOf = e => String(e.legacyCode || (/^E/.test(e.id || '') ? String(e.id).slice(1) : '')).trim();
  let bridgeLock = Promise.resolve();   // one employee write at a time, so two adds cannot overwrite each other
  const bridgeSerial = fn => { const run = bridgeLock.then(fn, fn); bridgeLock = run.catch(() => { }); return run; };

  app.get('/api/bridge/employees', bridgeBrake, bridgeKey, async (req, res) => {
    const st = await store.getState();
    res.json({ employees: ((st && st.data.employees) || []).map(e => ({ id: e.id, legacyCode: legacyOf(e) })) });
  });
  app.get('/api/bridge/punches', bridgeBrake, bridgeKey, async (req, res) => {
    const since = String(req.query.since || ''); if (!/^\d{4}-\d\d-\d\d$/.test(since)) return res.status(400).json({ error: 'since=YYYY-MM-DD required' });
    const all = await store.listPunches(0);
    res.json({ punches: all.filter(p => p.date >= since && p.status !== 'rejected').map(p => ({ id: p.id, emp: p.emp, date: p.date, t: p.t, type: p.type, mode: p.mode, method: p.method, site: p.site, status: p.status })) });
  });
  app.post('/api/bridge/punch', bridgeBrake, bridgeKey, async (req, res) => {
    const b = req.body || {}; const emp = String(b.emp || '').trim().toUpperCase();
    if (!/^[A-Z0-9_-]{1,20}$/.test(emp) || !/^\d{4}-\d\d-\d\d$/.test(b.date || '') || !/^\d\d:\d\d$/.test(b.t || '') || !['IN', 'OUT'].includes(b.type)) return res.status(400).json({ error: 'invalid punch' });
    const st0 = await store.getState(); if (!st0 || !(st0.data.employees || []).some(e => e.id === emp)) return res.status(404).json({ error: 'employee not found' });
    const dup = (await store.listPunches(0)).some(p => p.emp === emp && p.date === b.date && p.type === b.type && p.status !== 'rejected');
    if (dup) return res.status(409).json({ error: 'this person already has a ' + b.type + ' on ' + b.date, duplicate: true });   // one IN and one OUT per person per day
    const p = await store.addPunch({ emp, date: b.date, t: b.t, type: b.type, mode: 'OFFICE', method: 'legacy', site: String(b.site || 'HQ').slice(0, 20), status: 'ok', device: 'bridge', lat: null, lng: null });
    bridgeAudit(req, 'punch ' + emp + ' ' + b.date + ' ' + b.t + ' ' + b.type);
    res.json({ ok: true, punch: p });
  });
  app.put('/api/bridge/fingerprints', bridgeBrake, bridgeKey, fpOn, async (req, res) => {
    const b = req.body || {};
    if (!fpEmp(b.emp) || !fpFinger(b.finger) || !Number.isSafeInteger(b.updated) || b.updated <= 0) return res.status(400).json({ error: 'emp, finger and updated required' });
    if (!(typeof b.data === 'string' && b.data.length <= 20000 && b.data.length % 4 === 0 && /^[A-Za-z0-9+/]+={0,2}$/.test(b.data))) return res.status(400).json({ error: 'data required' });
    const st0 = await store.getState(); if (!st0 || !(st0.data.employees || []).some(e => e.id === b.emp)) return res.status(404).json({ error: 'employee not found' });
    if (await store.getFingerprint(b.emp, b.finger)) return res.status(409).json({ error: 'a fingerprint (or removal mark) already exists for this person and finger; the bridge never overwrites' });
    const stored = await store.putFingerprint({ emp: b.emp, finger: b.finger, data: seal(Buffer.from(b.data, 'base64'), b.emp + '|' + b.finger), updated: Math.min(b.updated, Date.now()), removed: false });
    if (stored) bridgeAudit(req, 'fingerprint ' + b.emp + ' ' + b.finger);
    res.json({ ok: true, stored: !!stored });
  });
  app.post('/api/bridge/employees', bridgeBrake, bridgeKey, (req, res) => bridgeSerial(async () => {
    const b = req.body || {}, code = String(b.legacyCode || '').trim().toUpperCase();
    if (!/^[A-Z0-9_-]{1,18}$/.test(code)) return res.status(400).json({ error: 'legacyCode required' });
    const id = 'E' + code, rate = Number(b.rate);
    const text = v => String(v == null ? '' : v).trim().slice(0, 80);
    if (!text(b.name) || !text(b.dept) || !text(b.position) || !(rate > 0) || !/^\d{4}-\d\d-\d\d$/.test(b.hired || '')) return res.status(400).json({ error: 'name, dept, position, rate (>0) and hired (YYYY-MM-DD) are required' });
    const st = await store.getState(); if (!st) return res.status(409).json({ error: 'the cloud has no data yet; seed it from the app first' });
    const data = st.data, list = data.employees || [];
    if (list.some(e => e.id === id || legacyOf(e) === code)) return res.status(409).json({ error: 'employee ' + id + ' already exists', exists: true });
    const extra = {}; for (const k of ['alias', 'tin', 'sss', 'philhealth', 'pagibig', 'atm']) if (b[k] != null && String(b[k]).trim()) extra[k] = text(b[k]);
    const emp = Object.assign({ id, legacyCode: code, name: text(b.name), dept: text(b.dept), position: text(b.position), rate, hired: b.hired, status: 'Active' }, extra);
    await store.putState(Object.assign({}, data, { employees: list.concat(emp) }));
    bridgeAudit(req, 'employee ' + id);
    res.json({ ok: true, id });
  }));

  // wipe app state + punches (PINs are kept). The app then re-seeds the cloud from its demo data on next start.
  app.post('/api/reset', adminOnly, async (req, res) => {
    if (!req.body || req.body.confirm !== 'RESET') return res.status(400).json({ error: 'send {"confirm":"RESET"}' });
    await store.resetAll(); res.json({ ok: true });
  });


  // ===== Phone app: device-bound biometric punches =====
  // The phone creates a key pair in its secure hardware that can only be used after the phone's own fingerprint/face unlock.
  // The server stores only the PUBLIC key of an approved device. A punch is accepted only with a fresh signature from that key,
  // i.e. only when a fingerprint enrolled on that registered phone just authorised it. No PIN per punch.
  const nonces = new Map(), sessions = new Map();   // short-lived, in memory
  const sweep = () => { const n = Date.now(); for (const [k, v] of nonces) if (v.exp < n) nonces.delete(k); for (const [k, v] of sessions) if (v.exp < n) sessions.delete(k); };
  setInterval(sweep, 60000).unref();
  const toPem = b64 => '-----BEGIN PUBLIC KEY-----\n' + b64.match(/.{1,64}/g).join('\n') + '\n-----END PUBLIC KEY-----\n';
  function shortName(e) {   // old-app rule: Alias, else first name
    const al = String(e.alias || '').trim(); if (al) return al;
    const n = String(e.name || '').trim(); const f = n.includes(',') ? ((n.split(',')[1] || '').trim().split(/\s+/)[0] || n.split(',')[0].trim()) : n.split(/\s+/)[0];
    return f ? f.charAt(0).toUpperCase() + f.slice(1).toLowerCase() : e.id;
  }
  function verifySig(pubB64, data, sigB64) { try { return crypto.verify('sha256', Buffer.from(data), toPem(pubB64), Buffer.from(sigB64, 'base64')); } catch (e) { return false; } }

  app.post('/api/devices/enrol-code', adminOnly, async (req, res) => {   // admin: one-time code to register one employee's phone
    const emp = String((req.body || {}).emp || '').trim().toUpperCase(); if (!/^[A-Z0-9_-]{1,20}$/.test(emp)) return res.status(400).json({ error: 'emp required' });
    const code = String(crypto.randomInt(10000000, 100000000)), salt = crypto.randomBytes(8).toString('hex');
    await store.setEnrol(emp, salt, hashPin(code, salt), new Date(Date.now() + 24 * 3600e3).toISOString());
    res.json({ emp, code, validHours: 24 });
  });
  app.get('/api/devices', adminOnly, async (req, res) => res.json({ devices: await store.listDevices() }));
  app.post('/api/devices/status', adminOnly, async (req, res) => {
    const b = req.body || {}; if (!['approved', 'revoked'].includes(b.status)) return res.status(400).json({ error: 'status' });
    await store.setDeviceStatus(String(b.id || ''), b.status); res.json({ ok: true });
  });
  app.post('/api/device/register', async (req, res) => {   // phone: employee code + one-time code + the phone's public key
    const b = req.body || {}, emp = String(b.emp || '').trim().toUpperCase();
    if (!/^[A-Z0-9_-]{1,20}$/.test(emp) || !/^\d{8}$/.test(String(b.code || '')) || typeof b.publicKey !== 'string' || b.publicKey.length < 80 || b.publicKey.length > 400) return res.status(400).json({ error: 'invalid request' });
    const rec = await store.getEnrol(emp);
    if (!rec || new Date(rec.expires) < new Date() || rec.tries >= 5) return res.status(401).json({ error: 'code invalid or expired' });
    if (!safeEq(hashPin(b.code, rec.salt), rec.hash)) { await store.enrolTry(emp); return res.status(401).json({ error: 'code invalid or expired' }); }
    const s = await store.getState(); if (s && !(s.data.employees || []).some(e => e.id === emp)) return res.status(404).json({ error: 'employee not found' });
    const id = crypto.randomUUID(); await store.addDevice({ id, emp, pubkey: b.publicKey, model: String(b.model || '').slice(0, 80), status: 'approved' }); await store.delEnrol(emp);
    res.json({ ok: true, deviceId: id });
  });
  // Open enrolment: the phone creates its fingerprint-locked key and registers WITHOUT a code. It stays 'pending' (cannot punch) until HR links it to an employee.
  const enrolHits = new Map(), claims = new Map();
  app.post('/api/device/enroll', async (req, res) => {
    const b = req.body || {}; if (typeof b.publicKey !== 'string' || b.publicKey.length < 80 || b.publicKey.length > 400) return res.status(400).json({ error: 'invalid request' });
    const ip = req.ip || '', h = (enrolHits.get(ip) || []).filter(t => Date.now() - t < 3600e3); if (h.length >= 10) return res.status(429).json({ error: 'too many requests, try later' });
    const pend = (await store.listDevices()).filter(d => d.status === 'pending').length; if (pend >= 200) return res.status(429).json({ error: 'too many phones waiting for HR' });
    h.push(Date.now()); enrolHits.set(ip, h);
    const id = crypto.randomUUID(); await store.addDevice({ id, emp: '', pubkey: b.publicKey, model: String(b.model || '').slice(0, 80), status: 'pending' });
    res.json({ ok: true, deviceId: id, code: id.slice(0, 6).toUpperCase() });
  });
  app.post('/api/devices/assign', adminOnly, async (req, res) => {   // HR links a waiting phone to an employee
    const b = req.body || {}, emp = String(b.emp || '').trim().toUpperCase(); const d = await store.getDevice(String(b.id || ''));
    if (!d) return res.status(404).json({ error: 'phone not found' });
    const s = await store.getState(); if (!/^[A-Z0-9_-]{1,20}$/.test(emp) || (s && !(s.data.employees || []).some(e => e.id === emp))) return res.status(404).json({ error: 'employee not found' });
    await store.setDeviceEmp(d.id, emp); res.json({ ok: true });
  });
  app.post('/api/device/status', async (req, res) => {   // phone asks whether HR has linked it yet
    const d = await store.getDevice(String((req.body || {}).deviceId || '')); if (!d) return res.status(404).json({ error: 'phone not registered' });
    const s = await store.getState(), e = d.emp && s && (s.data.employees || []).find(x => x.id === d.emp);
    const who = d.claim ? d.claim.emp : d.emp, { date } = phNow();
    const today = who ? (await store.listPunches(0)).filter(p => p.emp === who && p.date === date).map(p => ({ t: p.t, type: p.type, mode: p.mode, status: p.status })) : [];
    res.json({ status: d.status, linked: d.status === 'approved' && !!d.emp, pending: !!d.claim, name: e ? e.name : null, code: d.id.slice(0, 6).toUpperCase(), today });
  });
  app.post('/api/device/where', async (req, res) => {   // phone shows On-site / External site before scanning
    const lat = Number((req.body || {}).lat), lng = Number((req.body || {}).lng); if (!Number.isFinite(lat) || !Number.isFinite(lng)) return res.json({ known: false });
    const st = await store.getState(), S = st ? st.data : {}; if (!(S.sites || []).length) return res.json({ known: true, mode: 'OFFICE', site: 'Head office', inside: true, meters: 0 });
    let near = null; for (const x of S.sites) { const dm = meters(lat, lng, x.lat, x.lng); if (!near || dm < near.d) near = { x, d: dm }; }
    const inside = near.d <= near.x.radius; res.json({ known: true, mode: (!inside || near.x.kind === 'SITE') ? 'SITE' : 'OFFICE', site: near.x.name || near.x.id, inside, meters: Math.round(near.d) });
  });
  app.post('/api/device/challenge', async (req, res) => {
    const d = await store.getDevice(String((req.body || {}).deviceId || ''));   // unlinked ('pending') phones still get a challenge so the fingerprint is checked first; /verify then says it is not linked
    if (!d || (d.status !== 'approved' && d.status !== 'pending')) return res.status(403).json({ error: 'device not registered' });
    const nonce =crypto.randomBytes(24).toString('base64url'); nonces.set(nonce, { dev: d.id, exp: Date.now() + 120000 });
    res.json({ nonce });
  });
  app.post('/api/device/verify', async (req, res) => {   // step 1: signed challenge proves the fingerprint on a registered phone
    const b = req.body || {}, n = nonces.get(String(b.nonce || ''));
    if (!n || n.dev !== b.deviceId || n.exp < Date.now()) return res.status(401).json({ error: 'challenge expired, try again' });
    nonces.delete(b.nonce);
    const d = await store.getDevice(n.dev); if (!d || (d.status !== 'approved' && d.status !== 'pending')) return res.status(403).json({ error: 'device not registered' });
    if (!verifySig(d.pubkey, 'hc-verify|' + b.nonce, String(b.signature || ''))) return res.status(401).json({ error: 'fingerprint not accepted' });
    const rename = b.rename === true;
    if (!rename && d.status === 'approved' && d.emp && !d.claim) return res.json(await scanResult(d, d.emp, false));
    if (!rename && d.claim) return res.json(await scanResult(d, d.claim.emp, true));   // name typed, waiting for HR: Time In/Out still recorded (unverified)
    // fingerprint is proven (this is the gateway); now the person types their name. No list of names is ever sent to the phone.
    const ct = crypto.randomBytes(24).toString('base64url'); claims.set(ct, { dev: d.id, exp: Date.now() + 300000, tries: 0 });
    return res.json({ needsName: true, claimToken: ct });
  });
  async function scanResult(d, emp, unverified) {
    const st = await store.getState(); const e = st && (st.data.employees || []).find(x => x.id === emp);
    const { date, t } = phNow(); const last = await openPunch(store, emp, date, t); const token = crypto.randomBytes(24).toString('base64url');
    sessions.set(token, { emp, dev: d.id, unverified: !!unverified, exp: Date.now() + 60000 });
    const today = (await store.listPunches(0)).filter(p => p.emp === emp && p.date === date).map(p => ({ t: p.t, type: p.type, mode: p.mode, status: p.status }));
    return { token, name: e ? shortName(e) : emp, emp, next: last && last.type === 'IN' ? 'OUT' : 'IN', today, validSeconds: 60, unverified: !!unverified };
  }
  const norm = s => String(s || '').toLowerCase().normalize('NFD').replace(/[\u0300-\u036f]/g, '').replace(/[^a-z0-9 ]+/g, ' ').replace(/\s+/g, ' ').trim();
  function matchEmployee(emps, typed) {   // the typed name must match exactly one active employee (any order, "Last, First" or "First Last", alias, or ID)
    const q = norm(typed); if (q.length < 2) return { error: 'Type your full name' };
    const qt = q.split(' ').sort().join(' '), hits = [];
    for (const e of emps) {
      if (e.active === false) continue;
      const n = norm(e.name), nt = n.split(' ').sort().join(' '), al = norm(e.alias), id = norm(e.id);
      const ntoks = new Set(n.split(' ')), contains = q.split(' ').length >= 2 && q.split(' ').every(w => ntoks.has(w));
      if (q === id || q === n || qt === nt || (al && q === al) || contains) hits.push(e);
    }
    if (hits.length === 1) return { emp: hits[0] };
    return { error: hits.length ? 'More than one employee matches. Type your full name.' : 'No employee found with that name.' };
  }
  async function cityOf(lat, lng) {   // reverse lookup for HR: which city the phone is in
    try {
      const ac = new AbortController(), tm = setTimeout(() => ac.abort(), 4000);
      const r = await fetch('https://nominatim.openstreetmap.org/reverse?format=jsonv2&zoom=10&lat=' + lat + '&lon=' + lng, { headers: { 'User-Agent': 'hc-payroll-cloud/1.0' }, signal: ac.signal }); clearTimeout(tm);
      const a = (await r.json()).address || {}; return a.city || a.town || a.municipality || a.village || a.suburb || a.county || a.state || '';
    } catch (e) { return ''; }
  }
  app.post('/api/device/claim', async (req, res) => {   // first scan (or "not you?"): the person types their name; HR approves later
    const b = req.body || {}, c = claims.get(String(b.claimToken || '')); if (!c || c.exp < Date.now()) return res.status(401).json({ error: 'scan again' });
    if (++c.tries > 5) { claims.delete(b.claimToken); return res.status(429).json({ error: 'Too many tries. Scan again.' }); }
    const d = await store.getDevice(c.dev); if (!d || (d.status !== 'pending' && d.status !== 'approved')) return res.status(403).json({ error: 'device not registered' });
    const lat = Number(b.lat), lng = Number(b.lng); if (!Number.isFinite(lat) || !Number.isFinite(lng)) return res.status(400).json({ error: 'Location is required' });
    const st = await store.getState(), m = matchEmployee(st ? (st.data.employees || []) : [], b.name); if (m.error) return res.status(404).json({ error: m.error });
    if (d.status === 'approved' && d.emp === m.emp.id) return res.status(409).json({ error: 'This phone is already approved for you.' });
    claims.delete(b.claimToken);
    await store.setDeviceClaim(d.id, { emp: m.emp.id, lat, lng, city: await cityOf(lat, lng), at: new Date().toISOString() });
    res.json(await scanResult(d, m.emp.id, true));
  });
  // HR decisions
  app.post('/api/devices/approve', adminOnly, async (req, res) => {   // bind the phone to the employee it claimed; earlier unverified Time In/Out become normal
    const d = await store.getDevice(String((req.body || {}).id || '')); if (!d || !d.claim) return res.status(404).json({ error: 'nothing to approve' });
    const emp = d.claim.emp; await store.approveDeviceClaim(d.id);
    for (const p of await store.listPunches(0)) if (p.device === d.id && p.emp === emp && p.method === 'phone-bio-unverified' && p.status === 'flagged') await store.setPunchStatus(p.id, 'approved', 'phone-bio');
    res.json({ ok: true, emp });
  });
  app.post('/api/devices/remove', adminOnly, async (req, res) => {   // delete a phone record (test phones etc.); app data untouched
    const d = await store.getDevice(String((req.body || {}).id || '')); if (!d) return res.status(404).json({ error: 'phone not found' });
    await store.removeDevice(d.id); res.json({ ok: true });
  });
  app.post('/api/punches/clear', adminOnly, async (req, res) => {   // delete every Time In/Out record on the cloud; app data and phones untouched
    if (!req.body || req.body.confirm !== 'CLEAR') return res.status(400).json({ error: 'send {"confirm":"CLEAR"}' });
    await store.clearPunches(); res.json({ ok: true });
  });
  app.post('/api/devices/reject', adminOnly, async (req, res) => {   // decline the claim; an already-approved phone keeps its old employee
    const d = await store.getDevice(String((req.body || {}).id || '')); if (!d) return res.status(404).json({ error: 'phone not found' });
    await store.setDeviceClaim(d.id, null); if (d.status !== 'approved' || !d.emp) await store.setDeviceStatus(d.id, 'revoked');
    res.json({ ok: true });
  });
  app.post('/api/device/punch', async (req, res) => {   // step 2: choose IN/OUT within 60 s of the scan
    const b = req.body || {}, ses = sessions.get(String(b.token || ''));
    if (!ses || ses.exp < Date.now()) return res.status(401).json({ error: 'scan again' });
    if (!['IN', 'OUT'].includes(b.type)) return res.status(400).json({ error: 'type' });
    if (b.lat == null || b.lng == null || !Number.isFinite(Number(b.lat)) || !Number.isFinite(Number(b.lng))) return res.status(400).json({ error: 'Location is required to Time In/Out' });   // phone must send its location
    sessions.delete(b.token);
    const { date, t } = phNow();
    const taken = await dayBlock(store, ses.emp, date, t, b.type); if (taken) return res.status(429).json({ error: taken });
    const wait = await cooldownLeft(store, ses.emp, date, t, b.type);
    if (wait) return res.status(429).json({ error: 'Time ' + (b.type === 'OUT' ? 'Out' : 'In') + ' already recorded. Try again in ' + wait + ' min' });
    const lat = Number(b.lat), lng = Number(b.lng), gps = b.lat != null && b.lng != null && Number.isFinite(lat) && Number.isFinite(lng);
    const st = await store.getState(), S = st ? st.data : {}; let mode = 'OFFICE', status = 'ok', site = 'HQ';
    if (!gps) status = 'flagged';
    else if ((S.sites || []).length) {
      let near = null; for (const x of S.sites) { const dm = meters(lat, lng, x.lat, x.lng); if (!near || dm < near.d) near = { x, d: dm }; }
      const inside = near.d <= near.x.radius; site = near.x.id;
      if (!inside || near.x.kind === 'SITE') { mode = 'SITE'; const tp = (S.travel || []).some(v => v.emp === ses.emp && v.date === date && v.status === 'approved'); if (S.policy && S.policy.requireTravelPass && !tp) status = 'flagged'; }
    }
    if (ses.unverified) { const dv = await store.getDevice(ses.dev); if (dv && dv.status === 'approved' && dv.emp === ses.emp && !dv.claim) ses.unverified = false; }   // HR approved after the scan
    const siteFlag = status === 'flagged';
    if (ses.unverified) status = 'flagged';   // phone not approved by HR yet: still recorded, waits for approval
    const p = await store.addPunch({ emp: ses.emp, date, t, type: b.type, mode, method: ses.unverified ? 'phone-bio-unverified' : 'phone-bio', site, status, device: ses.dev, lat: gps ? lat : null, lng: gps ? lng : null });
    if (gps) cityOf(lat, lng).then(c => c && store.setPunchCity(p.id, c)).catch(() => { });   // city lookup after replying, so the phone is never kept waiting
    res.json({ ok: true, type: p.type, t: p.t, date: p.date, mode: p.mode, flagged: status === 'flagged', unverified: !!ses.unverified, reason: ses.unverified ? 'phone' : siteFlag ? 'location' : '' });
  });

  // fingerprints (admin). The newest change of an employee's finger wins; a removal is kept so every PC deletes its copy.
  app.get('/api/fingerprints', adminOnly, fpOn, async (req, res) => res.json({ items: await store.listFingerprints() }));
  app.get('/api/fingerprints/one', adminOnly, fpOn, async (req, res) => {
    const emp = req.query.emp, finger = req.query.finger; if (!fpEmp(emp) || !fpFinger(finger)) return res.status(400).json({ error: 'emp and finger required' });
    const f = await store.getFingerprint(emp, finger); if (!f || f.removed || !f.data) return res.status(404).json({ error: 'fingerprint not found' });
    let plain; try { plain = unseal(f.data, emp + '|' + finger); } catch (e) { return res.status(422).json({ error: 'cannot decrypt this fingerprint (FP_KEY changed?)' }); }
    res.json({ data: plain.toString('base64'), updated: f.updated });
  });
  app.put('/api/fingerprints', adminOnly, fpOn, async (req, res) => {
    const b = req.body || {}, removed = b.removed === true;
    if (!fpEmp(b.emp) || !fpFinger(b.finger) || !Number.isSafeInteger(b.updated) || b.updated <= 0) return res.status(400).json({ error: 'emp, finger and updated required' });
    if (!removed && !(typeof b.data === 'string' && b.data.length <= 20000 && b.data.length % 4 === 0 && /^[A-Za-z0-9+/]+={0,2}$/.test(b.data))) return res.status(400).json({ error: 'data required' });
    const updated = Math.min(b.updated, Date.now());   // a PC with a fast clock must not beat every later change
    const stored = await store.putFingerprint({ emp: b.emp, finger: b.finger, data: removed ? null : seal(Buffer.from(b.data, 'base64'), b.emp + '|' + b.finger), updated, removed });
    const now = stored ? null : await store.getFingerprint(b.emp, b.finger);
    res.json({ ok: true, updated: now ? now.updated : updated, stored });
  });

  app.get('/api/events', adminOnly, (req, res) => {
    res.writeHead(200, { 'Content-Type': 'text/event-stream', 'Cache-Control': 'no-cache', 'X-Accel-Buffering': 'no' });
    res.write(': hello\n\n');
    const beat = setInterval(() => res.write(': beat\n\n'), 25000);
    listeners.add(res); res.on('close', () => { clearInterval(beat); listeners.delete(res); });
  });
  // the same news for a PC whose live channel is down
  app.get('/api/version', adminOnly, async (req, res) => res.json({ state: await store.stateUpdated(), fp: Math.max(0, ...(await store.listFingerprints()).map(f => f.updated)) }));

  // PIN admin
  app.post('/api/pins/reset', adminOnly, async (req, res) => {
    const emps = req.body && Array.isArray(req.body.emps) ? req.body.emps : (req.body && req.body.emp ? [req.body.emp] : []);
    if (!emps.length) return res.status(400).json({ error: 'emp or emps required' });
    const out = {}; for (const e of emps) { const pin = String(crypto.randomInt(100000, 1000000)), salt = crypto.randomBytes(8).toString('hex'); await store.setPin(e, salt, hashPin(pin, salt)); out[e] = pin; }
    res.json({ pins: out }); // shown once; give to the employee
  });

  // phone: employee code + PIN -> punch. Server decides time (Manila), type alternates IN/OUT, client can't set them.
  app.post('/api/punch', async (req, res) => {
    const b = req.body || {}; const emp = String(b.emp || '').trim().toUpperCase(), pin = String(b.pin || '');
    if (!/^[A-Z0-9_-]{1,20}$/.test(emp) || !/^\d{4,8}$/.test(pin)) return res.status(400).json({ error: 'invalid code or PIN' });
    const rec = await store.getPin(emp);
    if (!rec) return res.status(401).json({ error: 'wrong code or PIN' });
    if (rec.locked_until && new Date(rec.locked_until) > new Date()) return res.status(429).json({ error: 'locked, try again later' });
    if (!safeEq(hashPin(pin, rec.salt), rec.hash)) { await store.pinFail(emp); return res.status(401).json({ error: 'wrong code or PIN' }); }
    await store.pinOk(emp);
    const s = await store.getState(); const known = s && (s.data.employees || []).some(e => e.id === emp);
    if (s && !known) return res.status(404).json({ error: 'employee not found' });
    const { date, t } = phNow(); const last = await openPunch(store, emp, date, t);
    const wait = await cooldownLeft(store, emp, date, t, req.body && req.body.type); if (wait) return res.status(429).json({ error: 'already punched, try again in ' + wait + ' min' });
    const type = last && last.type === 'IN' ? 'OUT' : 'IN';
    const taken = await dayBlock(store, emp, date, t, type); if (taken) return res.status(429).json({ error: taken });
    const lat = Number(b.lat), lng = Number(b.lng), hasGps = Number.isFinite(lat) && Number.isFinite(lng) && b.lat !== null;
    let status = 'ok', mode = ['OFFICE', 'SITE'].includes(b.mode) ? b.mode : 'OFFICE';
    if (!hasGps) status = 'flagged';
    else if (GEOFENCE_M > 0 && mode === 'OFFICE' && meters(lat, lng, SITE_LAT, SITE_LNG) > GEOFENCE_M) status = 'flagged';
    const p = await store.addPunch({ emp, date, t, type, mode, method: 'phone', site: 'HQ', status, device: String(b.device || '').slice(0, 80), lat: hasGps ? lat : null, lng: hasGps ? lng : null });
    res.json({ ok: true, type: p.type, date: p.date, t: p.t, status: p.status });
  });

  return app;
}

(async () => {
  const store = await makeStore();
  let devStore = null;   // Production must start even if the Development space cannot be set up
  try { devStore = await makeStore('dev_'); } catch (e) { console.error('Development space unavailable:', e.message); }
  const app = express();
  app.set('trust proxy', 1);                       // Railway's proxy: use each PC's real address for sign-in counting and the audit
  app.disable('x-powered-by');
  app.use(express.json({ limit: '25mb' }));
  app.use((req, res, next) => {
    const o = req.headers.origin;
    if (o && (ALLOWED_ORIGINS.includes('*') || ALLOWED_ORIGINS.includes(o))) { res.setHeader('Access-Control-Allow-Origin', o); res.setHeader('Vary', 'Origin'); }
    res.setHeader('Access-Control-Allow-Headers', 'Content-Type, Authorization'); res.setHeader('Access-Control-Allow-Methods', 'GET,POST,PUT,OPTIONS');
    if (req.method === 'OPTIONS') return res.sendStatus(204); next();
  });

  app.get('/health', (q, r) => r.json({ ok: true, store: store.kind }));
  if (devStore) app.use('/dev', createApi(devStore, 'dev'));   // /dev/api/...  Development
  app.use(createApi(store, 'prod'));                            // /api/...      Production

  // API only. The payroll UI stays local (WebView2). Optional bare phone test page, off by default:
  if (process.env.ENABLE_CLOCK_PAGE === '1') app.get('/clock', (q, r) => r.sendFile(path.join(__dirname, 'public', 'clock.html')));
  app.get('/', (q, r) => r.sendFile(path.join(__dirname, 'public', 'site.html')));   // sign-in + menu + Download Payroll App

  app.use((err, req, res, next) => { console.error(err); res.status(500).json({ error: 'server error' }); });
  app.listen(PORT, () => console.log(`hc-payroll api on :${PORT} (store: ${store.kind})`));
})().catch(e => { console.error(e); process.exit(1); });
