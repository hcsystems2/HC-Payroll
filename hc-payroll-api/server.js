'use strict';
// HC Payroll API. Stores the app state + punches in Postgres (Railway) or a JSON file (local dev).
// Clients: (1) the WebView2 payroll app (bearer token from /api/login), (2) employee phones (/clock + /api/punch).
const express = require('express');
const crypto = require('crypto');
const path = require('path');
const fs = require('fs');

const PORT = process.env.PORT || 3000;
const ADMIN_PASSWORD = process.env.ADMIN_PASSWORD || '';
const TOKEN_SECRET = process.env.TOKEN_SECRET || ADMIN_PASSWORD;
const ALLOWED_ORIGINS = (process.env.ALLOWED_ORIGINS || '*').split(',').map(s => s.trim());
const GEOFENCE_M = Number(process.env.GEOFENCE_M || 0); // 0 = don't check
const SITE_LAT = Number(process.env.SITE_LAT || 0), SITE_LNG = Number(process.env.SITE_LNG || 0);

if (!ADMIN_PASSWORD) { console.error('ADMIN_PASSWORD env var is required'); process.exit(1); }

// ---------- storage ----------
async function makeStore() {
  if (process.env.DATABASE_URL) {
    const { Pool } = require('pg');
    const pool = new Pool({ connectionString: process.env.DATABASE_URL, ssl: process.env.PGSSL === 'off' ? false : { rejectUnauthorized: false } });
    await pool.query(`CREATE TABLE IF NOT EXISTS app_state (id int PRIMARY KEY, data jsonb NOT NULL, updated_at timestamptz NOT NULL DEFAULT now());
      CREATE TABLE IF NOT EXISTS punches (id bigserial PRIMARY KEY, emp text NOT NULL, date text NOT NULL, t text NOT NULL, type text NOT NULL, mode text, method text, site text, status text, device text, lat double precision, lng double precision, created_at timestamptz NOT NULL DEFAULT now());
      CREATE INDEX IF NOT EXISTS punches_emp_date ON punches(emp, date);
      CREATE TABLE IF NOT EXISTS employee_pins (emp text PRIMARY KEY, salt text NOT NULL, hash text NOT NULL, tries int NOT NULL DEFAULT 0, locked_until timestamptz);`);
    return {
      kind: 'postgres',
      async getState() { const r = await pool.query('SELECT data, updated_at FROM app_state WHERE id=1'); return r.rows[0] ? { data: r.rows[0].data, updated: r.rows[0].updated_at } : null; },
      async putState(d) { await pool.query('INSERT INTO app_state(id,data,updated_at) VALUES(1,$1,now()) ON CONFLICT(id) DO UPDATE SET data=$1, updated_at=now()', [d]); },
      async listPunches(since) { const r = await pool.query('SELECT * FROM punches WHERE id>$1 ORDER BY id', [since || 0]); return r.rows.map(rowToPunch); },
      async addPunch(p) { const r = await pool.query('INSERT INTO punches(emp,date,t,type,mode,method,site,status,device,lat,lng) VALUES($1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11) RETURNING *', [p.emp, p.date, p.t, p.type, p.mode, p.method, p.site, p.status, p.device, p.lat, p.lng]); return rowToPunch(r.rows[0]); },
      async setPunchStatus(id, status) { await pool.query('UPDATE punches SET status=$2 WHERE id=$1', [id, status]); },
      async lastPunch(emp, date) { const r = await pool.query('SELECT * FROM punches WHERE emp=$1 AND date=$2 ORDER BY id DESC LIMIT 1', [emp, date]); return r.rows[0] ? rowToPunch(r.rows[0]) : null; },
      async getPin(emp) { const r = await pool.query('SELECT * FROM employee_pins WHERE emp=$1', [emp]); return r.rows[0] || null; },
      async setPin(emp, salt, hash) { await pool.query('INSERT INTO employee_pins(emp,salt,hash,tries,locked_until) VALUES($1,$2,$3,0,NULL) ON CONFLICT(emp) DO UPDATE SET salt=$2,hash=$3,tries=0,locked_until=NULL', [emp, salt, hash]); },
      async pinFail(emp) { const r = await pool.query("UPDATE employee_pins SET tries=tries+1, locked_until=CASE WHEN tries+1>=5 THEN now()+interval '15 minutes' ELSE locked_until END WHERE emp=$1 RETURNING tries, locked_until", [emp]); return r.rows[0]; },
      async pinOk(emp) { await pool.query('UPDATE employee_pins SET tries=0, locked_until=NULL WHERE emp=$1', [emp]); },
    };
  }
  // local JSON-file store (dev/testing only)
  const file = process.env.DATA_FILE || path.join(__dirname, 'data.json');
  let db = { state: null, updated: null, punches: [], pins: {}, nid: 1 };
  try { db = Object.assign(db, JSON.parse(fs.readFileSync(file, 'utf8'))); } catch (e) { }
  const flush = () => fs.writeFileSync(file, JSON.stringify(db));
  return {
    kind: 'file',
    async getState() { return db.state ? { data: db.state, updated: db.updated } : null; },
    async putState(d) { db.state = d; db.updated = new Date().toISOString(); flush(); },
    async listPunches(since) { return db.punches.filter(p => p.id > (since || 0)); },
    async addPunch(p) { const q = Object.assign({}, p, { id: db.nid++ }); db.punches.push(q); flush(); return q; },
    async setPunchStatus(id, status) { const p = db.punches.find(x => x.id === id); if (p) { p.status = status; flush(); } },
    async lastPunch(emp, date) { const a = db.punches.filter(p => p.emp === emp && p.date === date); return a[a.length - 1] || null; },
    async getPin(emp) { return db.pins[emp] || null; },
    async setPin(emp, salt, hash) { db.pins[emp] = { emp, salt, hash, tries: 0, locked_until: null }; flush(); },
    async pinFail(emp) { const p = db.pins[emp]; p.tries++; if (p.tries >= 5) p.locked_until = new Date(Date.now() + 15 * 60000).toISOString(); flush(); return p; },
    async pinOk(emp) { const p = db.pins[emp]; if (p) { p.tries = 0; p.locked_until = null; flush(); } },
  };
}
function rowToPunch(r) { return { id: Number(r.id), emp: r.emp, date: r.date, t: r.t, type: r.type, mode: r.mode, method: r.method, site: r.site, status: r.status, device: r.device, lat: r.lat, lng: r.lng }; }

// ---------- auth ----------
const sign = s => crypto.createHmac('sha256', TOKEN_SECRET).update(s).digest('base64url');
function makeToken(role) { const body = Buffer.from(JSON.stringify({ role, exp: Date.now() + 12 * 3600e3 })).toString('base64url'); return body + '.' + sign(body); }
function readToken(tok) {
  if (!tok) return null; const [b, s] = tok.split('.'); if (!b || !s) return null;
  const good = sign(b); if (s.length !== good.length || !crypto.timingSafeEqual(Buffer.from(s), Buffer.from(good))) return null;
  try { const o = JSON.parse(Buffer.from(b, 'base64url').toString()); return o.exp > Date.now() ? o : null; } catch (e) { return null; }
}
const safeEq = (a, b) => { const x = Buffer.from(String(a)), y = Buffer.from(String(b)); return x.length === y.length && crypto.timingSafeEqual(x, y); };
function adminOnly(req, res, next) { const t = readToken((req.headers.authorization || '').replace(/^Bearer /, '')); if (!t) return res.status(401).json({ error: 'unauthorized' }); req.auth = t; next(); }
const hashPin = (pin, salt) => crypto.scryptSync(String(pin), salt, 32).toString('hex');
const loginTries = new Map();

// ---------- helpers ----------
const phNow = () => { const d = new Date(Date.now() + 8 * 3600e3); const iso = d.toISOString(); return { date: iso.slice(0, 10), t: iso.slice(11, 16) }; }; // Asia/Manila (UTC+8)
function meters(a, b, c, d) { const R = 6371000, r = x => x * Math.PI / 180, dl = r(c - a), dg = r(d - b); const h = Math.sin(dl / 2) ** 2 + Math.cos(r(a)) * Math.cos(r(c)) * Math.sin(dg / 2) ** 2; return 2 * R * Math.asin(Math.sqrt(h)); }
function mergePunches(clientP, serverP) { const m = new Map(serverP.map(p => [p.id, p])); (clientP || []).forEach(p => { if (m.has(p.id)) m.set(p.id, Object.assign({}, m.get(p.id), { status: p.status })); }); return [...m.values()].sort((a, b) => a.id - b.id); }

(async () => {
  const store = await makeStore();
  const app = express();
  app.disable('x-powered-by');
  app.use(express.json({ limit: '25mb' }));
  app.use((req, res, next) => {
    const o = req.headers.origin;
    if (o && (ALLOWED_ORIGINS.includes('*') || ALLOWED_ORIGINS.includes(o))) { res.setHeader('Access-Control-Allow-Origin', o); res.setHeader('Vary', 'Origin'); }
    res.setHeader('Access-Control-Allow-Headers', 'Content-Type, Authorization'); res.setHeader('Access-Control-Allow-Methods', 'GET,POST,PUT,OPTIONS');
    if (req.method === 'OPTIONS') return res.sendStatus(204); next();
  });

  app.get('/health', (q, r) => r.json({ ok: true, store: store.kind }));

  // admin login (payroll app)
  app.post('/api/login', (req, res) => {
    const ip = req.ip, rec = loginTries.get(ip) || { n: 0, until: 0 };
    if (rec.until > Date.now()) return res.status(429).json({ error: 'too many attempts, try later' });
    if (safeEq((req.body || {}).password || '', ADMIN_PASSWORD)) { loginTries.delete(ip); return res.json({ token: makeToken('admin'), expiresInHours: 12 }); }
    rec.n++; if (rec.n >= 8) { rec.until = Date.now() + 10 * 60000; rec.n = 0; } loginTries.set(ip, rec);
    res.status(401).json({ error: 'wrong password' });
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
    // seed: if server has no punches yet, import the client's (demo) punches once
    let punches = server;
    if (!server.length && Array.isArray(st.punches) && st.punches.length) { for (const p of st.punches) await store.addPunch({ emp: p.emp, date: p.date, t: p.t, type: p.type, mode: p.mode, method: p.method, site: p.site, status: p.status, device: p.device, lat: null, lng: null }); punches = await store.listPunches(0); }
    else for (const p of (st.punches || [])) { const sp = server.find(x => x.id === p.id); if (sp && sp.status !== p.status) await store.setPunchStatus(p.id, p.status); }
    const copy = Object.assign({}, st); delete copy.punches; delete copy.pid;
    await store.putState(copy);
    res.json({ ok: true, punches: punches.length });
  });
  app.get('/api/punches', adminOnly, async (req, res) => res.json({ punches: await store.listPunches(Number(req.query.since || 0)) }));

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
    const { date, t } = phNow(); const last = await store.lastPunch(emp, date);
    if (last && last.t === t) return res.status(409).json({ error: 'already punched this minute' });
    const type = last && last.type === 'IN' ? 'OUT' : 'IN';
    const lat = Number(b.lat), lng = Number(b.lng), hasGps = Number.isFinite(lat) && Number.isFinite(lng) && b.lat !== null;
    let status = 'ok', mode = ['OFFICE', 'SITE'].includes(b.mode) ? b.mode : 'OFFICE';
    if (!hasGps) status = 'flag';
    else if (GEOFENCE_M > 0 && mode === 'OFFICE' && meters(lat, lng, SITE_LAT, SITE_LNG) > GEOFENCE_M) status = 'flag';
    const p = await store.addPunch({ emp, date, t, type, mode, method: 'phone', site: 'HQ', status, device: String(b.device || '').slice(0, 80), lat: hasGps ? lat : null, lng: hasGps ? lng : null });
    res.json({ ok: true, type: p.type, date: p.date, t: p.t, status: p.status });
  });

  // API only. The payroll UI stays local (WebView2). Optional bare phone test page, off by default:
  if (process.env.ENABLE_CLOCK_PAGE === '1') app.get('/clock', (q, r) => r.sendFile(path.join(__dirname, 'public', 'clock.html')));
  app.get('/', (q, r) => r.type('text').send('HC Payroll API'));

  app.use((err, req, res, next) => { console.error(err); res.status(500).json({ error: 'server error' }); });
  app.listen(PORT, () => console.log(`hc-payroll api on :${PORT} (store: ${store.kind})`));
})().catch(e => { console.error(e); process.exit(1); });
