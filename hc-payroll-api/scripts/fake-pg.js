// Test stand-in for the pg module: writes every SQL statement to FAKE_PG_LOG and returns no rows.
const Module = require('module'); const fs = require('fs');
class Pool {
  async query(sql) {
    fs.appendFileSync(process.env.FAKE_PG_LOG, JSON.stringify(sql) + '\n');
    if (process.env.FAKE_PG_FAIL_DEV === '1' && sql.includes('dev_')) throw new Error('fake: dev tables cannot be created');
    return { rows: [] };
  }
}
const load = Module._load;
Module._load = function (request, ...rest) { return request === 'pg' ? { Pool } : load.call(this, request, ...rest); };
