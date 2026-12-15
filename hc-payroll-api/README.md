# hc-payroll (Railway: cloud database + API)

Not a website. It is the cloud database and API that two clients talk to:
- the payroll app (WebView2, runs locally) via `client/hc-sync.js`
- employee phones via `POST /api/punch`

## Deploy (Railway)
1. New project `hc-payroll` -> add **Postgres** -> add a service from this folder/repo.
2. Service variables: `DATABASE_URL` (reference the Postgres one), `ADMIN_PASSWORD` (long random), optional `TOKEN_SECRET`, `ALLOWED_ORIGINS`, `GEOFENCE_M`/`SITE_LAT`/`SITE_LNG`.
3. Tables are created on first start. Check `GET /health`.

## API
| Route | Auth | Purpose |
|---|---|---|
| `POST /api/login {password}` | none (rate-limited) | admin token (12 h) |
| `GET/PUT /api/state` | admin | whole app state (punches merged from the punches table) |
| `GET /api/punches?since=id` | admin | new phone punches |
| `POST /api/pins/reset {emp}` or `{emps:[]}` | admin | new 6-digit PIN, returned once |
| `POST /api/punch {emp,pin,mode,lat,lng,device}` | employee PIN | server sets time (Manila) and IN/OUT |

Every `/api/...` route also exists as `/dev/api/...` for Development mode. It uses its own `dev_` tables and never touches Production data. Phones only use Production.

PIN: 5 bad tries locks that employee for 15 min. Missing GPS or outside geofence -> punch is flagged.

## WebView2 client
Before the app script: `window.HC_API='https://<app>.up.railway.app'; window.HC_PASSWORD='...'` then load `client/hc-sync.js`.
Local test: `npm i && npm test` (file store, no Postgres needed).
