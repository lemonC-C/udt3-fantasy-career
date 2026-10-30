import test from "node:test";
import assert from "node:assert/strict";
import { DatabaseSync } from "node:sqlite";
import { readFile } from "node:fs/promises";
import { createHash, randomUUID } from "node:crypto";
import vm from "node:vm";
import { handleTelemetry } from "./telemetry.mjs";
import { createWorker } from "./server.mjs";

const origin = "https://game.example.test";
const consentVersion = "2026-10-27";
const noticeVersion = "2026-10-29";
const ownerEmail = "owner@example.test";
const hash = value => createHash("sha256").update(value).digest("hex");
const migration = await readFile(new URL("../drizzle/0000_telemetry.sql", import.meta.url), "utf8");
class D1 {
  db = new DatabaseSync(":memory:");
  constructor() { this.db.exec("PRAGMA foreign_keys=ON"); this.db.exec(migration); }
  prepare(sql) {
    const database = this.db;
    return { sql, values: [], bind(...values) { this.values = values; return this; },
      async first() { return database.prepare(sql).get(...this.values) || null; },
      async all() { return { success: true, results: database.prepare(sql).all(...this.values) }; },
      async run() { const value = database.prepare(sql).run(...this.values); return { success: true, meta: { changes: Number(value.changes) } }; } };
  }
  async batch(statements) {
    this.db.exec("BEGIN");
    try {
      const output = statements.map(statement => /^\s*SELECT\b/i.test(statement.sql)
        ? { success: true, results: this.db.prepare(statement.sql).all(...statement.values) }
        : { success: true, results: [], meta: { changes: Number(this.db.prepare(statement.sql).run(...statement.values).changes) } });
      this.db.exec("COMMIT"); return output;
    } catch (error) { this.db.exec("ROLLBACK"); throw error; }
  }
  count(table) { return this.db.prepare(`SELECT COUNT(*) n FROM ${table}`).get().n; }
}
function environment() { return { DB: new D1(), UDT3_STATS_OWNER_EMAIL_SHA256: hash(ownerEmail) }; }
function request(path, body, token, method = "POST", extra = {}) {
  return new Request(origin + path, { method, headers: { Origin: origin, "Content-Type": "application/json",
    ...(token ? { Authorization: "Bearer " + token } : {}), ...extra }, ...(body === undefined ? {} : { body: JSON.stringify(body) }) });
}
async function call(env, path, body, token, method = "POST", headers = {}) {
  const response = await handleTelemetry(request(path, body, token, method, headers), env);
  return { response, value: response.headers.get("content-type").includes("json") ? await response.json() : await response.text() };
}
async function session(env, visitorId = randomUUID()) {
  const result = await call(env, "/api/telemetry/session", { consent: true, consentVersion, visitorId });
  assert.equal(result.response.status, 201); return { ...result.value, visitorId };
}
async function noticeSession(env, visitorId = randomUUID()) {
  const result = await call(env, "/api/telemetry/session", { collectionMode: "notice", noticeVersion, visitorId });
  assert.equal(result.response.status, 201); return { ...result.value, visitorId };
}
const snapshot = (analyticsRunId = randomUUID(), sequence = 1) => ({ schemaVersion: 1, build: "v121", analyticsRunId, sequence,
  reason: "ACTIVITY_XP_APPLIED", halfMonthOffset: 0, type: "I???", counts: [0, 1, 0, 0, 0, 0, 0, 0], job: "", completed: false,
  observations: [observation()] });
function observation(occurrenceId = "ACTIVITY:0:0", overrides = {}) {
  return { occurrenceId, ruleVersion: "GAME_ACTIVITY_FREQUENCY_V1_20261027", choiceId: "ACT_REST_HOME", questionId: "ACTIVITY_COMPLETION",
    activityId: "ACT_REST_HOME", side: "I", origin: "captured", counted: true, halfMonthOffset: 0, slotIndex: 0,
    availabilityKnown: false, availableChoiceIds: [], ...overrides };
}
const ownerHeaders = { "oai-authenticated-user-id": "site-scoped-owner-id", "oai-authenticated-user-email": ownerEmail };
async function stats(env, query = "", headers = ownerHeaders) {
  return call(env, "/api/admin/stats" + query, undefined, undefined, "GET", headers);
}

test("schema-only migration creates bounded tables without runtime DDL", () => {
  const env = environment();
  assert.equal(env.DB.count("telemetry_sessions"), 0); assert.equal(env.DB.count("telemetry_runs"), 0);
  assert.equal(env.DB.count("telemetry_observations"), 0);
  assert.equal(env.DB.db.prepare("PRAGMA foreign_keys").get().foreign_keys, 1);
  assert(!/^\s*(INSERT|UPDATE|DELETE)\b/im.test(migration));
});
test("unrelated routes fall through and server integrates telemetry before GET-only guard", async () => {
  assert.equal(await handleTelemetry(new Request(origin + "/"), {}), null);
  const env = environment();
  const response = await createWorker().fetch(request("/api/telemetry/session", { consent: true, consentVersion, visitorId: randomUUID() }), env);
  assert.equal(response.status, 201);
});
test("legacy explicit consent keeps its exact schema and same-origin mutation requirement", async () => {
  const env = environment(), base = { consent: true, consentVersion, visitorId: randomUUID() };
  for (const body of [{ ...base, consent: false }, { ...base, consentVersion: "old" }, { ...base, playerName: "private" }, { ...base, visitorId: "name" }])
    assert.equal((await call(env, "/api/telemetry/session", body)).response.status, 422);
  assert.equal((await call(env, "/api/telemetry/session", base, undefined, "POST", { Origin: "https://evil.example" })).response.status, 403);
  const noOrigin = new Request(origin + "/api/telemetry/session", { method: "POST", headers: { "Content-Type": "application/json" }, body: JSON.stringify(base) });
  assert.equal((await handleTelemetry(noOrigin, env)).status, 403);
  assert.equal(env.DB.count("telemetry_sessions"), 0);
});
test("notice session records distinct provenance without fabricating explicit consent or changing old sessions", async () => {
  const env = environment(), legacy = await session(env);
  const previous = env.DB.db.prepare("SELECT * FROM telemetry_sessions WHERE id=?").get(legacy.sessionId);
  const created = await noticeSession(env, randomUUID().toUpperCase());
  const row = env.DB.db.prepare("SELECT * FROM telemetry_sessions WHERE id=?").get(created.sessionId);
  assert.equal(created.collectionMode, "notice"); assert.equal(created.noticeVersion, noticeVersion);
  assert(!Object.hasOwn(created, "consent")); assert(!Object.hasOwn(created, "consentVersion"));
  assert.equal(row.consent_version, "notice:2026-10-29"); assert.notEqual(row.consent_version, consentVersion);
  assert.equal(row.visitor_id, created.visitorId.toLowerCase()); assert.equal(row.token_hash, hash(created.token));
  assert(!JSON.stringify(row).includes(created.token));
  assert.deepEqual(env.DB.db.prepare("SELECT * FROM telemetry_sessions WHERE id=?").get(legacy.sessionId), previous);
  assert.equal(legacy.consentVersion, consentVersion); assert.equal(env.DB.count("telemetry_sessions"), 2);
});
test("notice session rejects stale, mixed, falsely opted-in and personal-data request shapes", async () => {
  const env = environment(), base = { collectionMode: "notice", noticeVersion, visitorId: randomUUID() };
  const invalid = [{ ...base, noticeVersion: "old" }, { ...base, collectionMode: "explicit_opt_in" },
    { ...base, consent: true }, { ...base, consent: false }, { ...base, consentVersion },
    { ...base, playerName: "private" }, { ...base, visitorId: "private browser name" },
    { noticeVersion, visitorId: randomUUID() }, { collectionMode: "notice", visitorId: randomUUID() },
    { consent: true, consentVersion: noticeVersion, visitorId: randomUUID() }, null];
  for (const body of invalid) assert.equal((await call(env, "/api/telemetry/session", body)).response.status, 422);
  assert.equal(env.DB.count("telemetry_sessions"), 0);
});
test("notice session also requires same-origin JSON and fails closed on invalid storage", async () => {
  const env = environment(), base = { collectionMode: "notice", noticeVersion, visitorId: randomUUID() };
  assert.equal((await call(env, "/api/telemetry/session", base, undefined, "POST", { Origin: "https://evil.example" })).response.status, 403);
  const noOrigin = new Request(origin + "/api/telemetry/session", { method: "POST", headers: { "Content-Type": "application/json" }, body: JSON.stringify(base) });
  assert.equal((await handleTelemetry(noOrigin, env)).status, 403);
  assert.equal((await call(env, "/api/telemetry/session", base, undefined, "POST", { "Content-Type": "text/plain" })).response.status, 415);
  const broken = { DB: { prepare() { throw new Error("private storage details"); } } };
  const failed = await call(broken, "/api/telemetry/session", base);
  assert.equal(failed.response.status, 503); assert(!JSON.stringify(failed.value).includes("private storage"));
  assert.equal(env.DB.count("telemetry_sessions"), 0);
});
test("notice collection retains complete per-run choices, activities, progress, type and ending statistics", async () => {
  const env = environment(), created = await noticeSession(env), body = snapshot();
  body.build = "v122"; body.completed = true; body.job = "제작자"; body.halfMonthOffset = 5;
  body.counts = [2, 1, 2, 1, 2, 1, 2, 1]; body.type = "ESTJ";
  body.observations.push(observation("0:0:SCENE:Q", { ruleVersion: "GAME_FREQUENCY_V2_20261027",
    activityId: "ACT_VISIT_CHIEF", choiceId: "DEMO_CHIEF_SECOND_1", questionId: "ONBOARDING_SECOND", side: "E",
    availabilityKnown: true, availableChoiceIds: ["DEMO_CHIEF_SECOND_1", "DEMO_CHIEF_SECOND_2"] }));
  const accepted = await call(env, "/api/telemetry/events", body, created.token);
  assert.equal(accepted.response.status, 200); assert.equal(accepted.value.observations, 2);
  const row = env.DB.db.prepare("SELECT * FROM telemetry_runs WHERE id=?").get(body.analyticsRunId);
  assert.equal(row.session_id, created.sessionId); assert.equal(row.half_month_offset, 5);
  assert.equal(row.type, "ESTJ"); assert.deepEqual(JSON.parse(row.counts_json), body.counts);
  assert.equal(row.completed, 1); assert.equal(row.job, "제작자");
  const report = (await stats(env)).value;
  assert.equal(report.summary.startedRuns, 1); assert.equal(report.summary.completedRuns, 1);
  assert.equal(report.activities[0].occurrences, 1); assert.equal(report.choices[0].rawOccurrences, 1);
  assert.equal(report.choices[0].countedOccurrences, 1); assert.equal(report.types[0].type, "ESTJ");
  assert.equal(report.jobs[0].job, "제작자"); assert.equal(report.axes.E, 2); assert.equal(report.axes.I, 1);
  assert.equal((await call(env, "/api/telemetry/events", body, created.token)).value.ignoredStale, true);
  assert.equal(env.DB.count("telemetry_observations"), 2);
  assert(!JSON.stringify(report).includes(created.visitorId)); assert(!JSON.stringify(report).includes(created.sessionId));
});
test("notice snapshots keep the same personal-data whitelist and token/owner boundaries", async () => {
  const env = environment(), notice = await noticeSession(env), legacy = await session(env), body = snapshot();
  for (const invalid of [{ ...body, playerName: "private" }, { ...body, fullSave: "private" },
    { ...body, observations: [{ ...observation(), birthday: "private" }] }])
    assert.equal((await call(env, "/api/telemetry/events", invalid, notice.token)).response.status, 422);
  assert.equal(env.DB.count("telemetry_runs"), 0);
  assert.equal((await call(env, "/api/telemetry/events", body, notice.token)).response.status, 200);
  assert.equal((await call(env, "/api/telemetry/events", { ...body, sequence: 2 }, legacy.token)).response.status, 409);
  assert.equal((await stats(env, "", {})).response.status, 401);
  assert.equal((await stats(env, "", { ...ownerHeaders, "oai-authenticated-user-email": "other@example.test" })).response.status, 403);
});
test("deleting a notice session cascades only its records and leaves legacy records working", async () => {
  const env = environment(), notice = await noticeSession(env), legacy = await session(env);
  await call(env, "/api/telemetry/events", snapshot(), notice.token);
  const legacyRun = snapshot(); await call(env, "/api/telemetry/events", legacyRun, legacy.token);
  assert.equal((await call(env, "/api/telemetry/session", undefined, notice.token, "DELETE")).response.status, 200);
  assert.equal(env.DB.count("telemetry_sessions"), 1); assert.equal(env.DB.count("telemetry_runs"), 1);
  assert.equal(env.DB.count("telemetry_observations"), 1);
  assert.equal(env.DB.db.prepare("SELECT consent_version FROM telemetry_sessions").get().consent_version, consentVersion);
  assert.equal((await call(env, "/api/telemetry/events", snapshot(), notice.token)).response.status, 401);
  assert.equal((await call(env, "/api/telemetry/events", { ...legacyRun, sequence: 2 }, legacy.token)).response.status, 200);
});
test("session stores only token hash, consent and random browser ID", async () => {
  const env = environment(), created = await session(env);
  assert.match(created.token, /^[A-Za-z0-9_-]{43}$/);
  const row = env.DB.db.prepare("SELECT * FROM telemetry_sessions").get();
  assert.equal(row.token_hash, hash(created.token)); assert.equal(row.visitor_id, created.visitorId);
  assert(!JSON.stringify(row).includes(created.token)); assert(!JSON.stringify(row).includes(ownerEmail));
  assert.equal((await call(env, "/api/telemetry/events", snapshot())).response.status, 401);
});
test("replayed snapshots are idempotent; repeated activity slots stay separate", async () => {
  const env = environment(), created = await session(env), body = snapshot();
  assert.equal((await call(env, "/api/telemetry/events", body, created.token)).response.status, 200);
  const replay = await call(env, "/api/telemetry/events", body, created.token);
  assert.equal(replay.value.ignoredStale, true); assert.equal(env.DB.count("telemetry_observations"), 1);
  body.sequence = 2; body.counts[1] = 2;
  body.observations.push(observation("ACTIVITY:0:1", { slotIndex: 1 }));
  assert.equal((await call(env, "/api/telemetry/events", body, created.token)).response.status, 200);
  assert.equal(env.DB.count("telemetry_runs"), 1); assert.equal(env.DB.count("telemetry_observations"), 2);
  const report = (await stats(env, "?build=v121")).value;
  assert.equal(report.activities[0].occurrences, 2); assert.equal(report.activities[0].label, "집에서 푹 쉬기");
  assert.equal(report.axes.I, 2);
});
test("raw repeated dialogue and counted observations remain distinguishable", async () => {
  const env = environment(), created = await session(env), body = snapshot();
  body.counts = [1, 0, 0, 0, 0, 0, 0, 0]; body.type = "E???";
  body.observations = [observation("0:0:SCENE:Q", { ruleVersion: "GAME_FREQUENCY_V2_20261027", activityId: "ACT_VISIT_A", choiceId: "DEMO_CHIEF_SECOND_1", questionId: "ONBOARDING_SECOND", side: "E" }),
    observation("1:0:SCENE:Q", { ruleVersion: "GAME_FREQUENCY_V2_20261027", activityId: "ACT_VISIT_A", choiceId: "DEMO_CHIEF_SECOND_1", questionId: "ONBOARDING_SECOND", side: "E", halfMonthOffset: 1, counted: false })];
  assert.equal((await call(env, "/api/telemetry/events", body, created.token)).response.status, 200);
  const report = (await stats(env, "?build=v121")).value;
  assert.equal(report.choices[0].rawOccurrences, 2); assert.equal(report.choices[0].countedOccurrences, 1);
  assert.equal(report.activities.length, 0); assert.equal(report.axes.E, 1);
  assert(report.choices[0].label.includes("마을 사람들"));
});
test("late sequence cannot regress state, counts, flags or add old observations", async () => {
  const env = environment(), created = await session(env), body = snapshot(undefined, 10);
  body.completed = true; body.job = "제작자"; body.halfMonthOffset = 5;
  await call(env, "/api/telemetry/events", body, created.token);
  const stale = snapshot(body.analyticsRunId, 9); stale.type = "????"; stale.counts[1] = 0;
  stale.observations = [observation("ACTIVITY:0:2", { slotIndex: 2 })];
  assert.equal((await call(env, "/api/telemetry/events", stale, created.token)).value.ignoredStale, true);
  assert.equal(env.DB.count("telemetry_observations"), 1);
  const newer = snapshot(body.analyticsRunId, 11); newer.halfMonthOffset = 1;
  await call(env, "/api/telemetry/events", newer, created.token);
  const row = env.DB.db.prepare("SELECT * FROM telemetry_runs").get();
  assert.equal(row.completed, 1); assert.equal(row.half_month_offset, 5); assert.equal(row.latest_sequence, 11);
});
test("one collection session cannot overwrite another session's run", async () => {
  const env = environment(), a = await session(env), b = await session(env), body = snapshot();
  await call(env, "/api/telemetry/events", body, a.token);
  assert.equal((await call(env, "/api/telemetry/events", { ...body, sequence: 100 }, b.token)).response.status, 409);
  assert.equal(env.DB.db.prepare("SELECT session_id FROM telemetry_runs").get().session_id, a.sessionId);
});
test("concurrent ownership race still rejects the losing session", async () => {
  const env = environment(), a = await session(env), b = await session(env), body = snapshot();
  const results = await Promise.all([call(env, "/api/telemetry/events", body, a.token), call(env, "/api/telemetry/events", body, b.token)]);
  assert.deepEqual(results.map(r => r.response.status).sort(), [200, 409]);
  assert.equal(env.DB.count("telemetry_runs"), 1); assert.equal(env.DB.count("telemetry_observations"), 1);
});
test("invalid snapshots and fields that could carry personal data are rejected", async () => {
  const env = environment(), created = await session(env), base = snapshot();
  const cases = [{ ...base, playerName: "private" }, { ...base, counts: [1] }, { ...base, type: "E???" }, { ...base, sequence: 0 },
    { ...base, job: "real user name" }, { ...base, observations: [{ ...observation(), fullSave: "private" }] },
    { ...base, observations: [observation(), observation()] },
    { ...base, observations: [observation(undefined, { side: "X" })] },
    { ...base, observations: [observation(undefined, { availabilityKnown: true, availableChoiceIds: [] })] },
    { ...base, observations: Array.from({ length: 129 }, (_, i) => observation("ACTIVITY:0:" + i)) }];
  for (const value of cases) assert.equal((await call(env, "/api/telemetry/events", value, created.token)).response.status, 422);
  assert.equal(env.DB.count("telemetry_runs"), 0);
});
test("bounded128 observations insert with fixed query count and no per-event batch explosion", async () => {
  const env = environment(), created = await session(env), body = snapshot();
  body.observations = Array.from({ length: 128 }, (_, i) => observation("ACTIVITY:" + Math.floor(i / 4) + ":" + i % 4,
    { halfMonthOffset: Math.floor(i / 4), slotIndex: i % 4 }));
  let largestBatch = 0; const original = env.DB.batch.bind(env.DB);
  env.DB.batch = statements => { largestBatch = Math.max(largestBatch, statements.length); return original(statements); };
  assert.equal((await call(env, "/api/telemetry/events", body, created.token)).response.status, 200);
  assert.equal(env.DB.count("telemetry_observations"), 128); assert.equal(largestBatch, 3);
});
test("owner-only dashboard uses dispatch identity and exposes no credential", async () => {
  const env = environment();
  const page = await call(env, "/admin", undefined, undefined, "GET");
  assert.equal(page.response.status, 200); assert(page.value.includes('/signin-with-chatgpt?return_to=%2Fadmin')); assert(page.value.includes('target="_top"'));
  assert.equal((await stats(env, "", {})).response.status, 401);
  assert.equal((await stats(env, "", { ...ownerHeaders, "oai-authenticated-user-email": "other@example.test" })).response.status, 403);
  assert.equal((await stats(env, "", { "oai-authenticated-user-email": ownerEmail })).response.status, 401);
  const signed = await call(env, "/admin", undefined, undefined, "GET", ownerHeaders);
  assert.equal(signed.response.status, 200); assert(!signed.value.includes(ownerEmail)); assert(!signed.value.includes(env.UDT3_STATS_OWNER_EMAIL_SHA256));
  for (const source of [...signed.value.matchAll(/<script>([\s\S]*?)<\/script>/g)].map(match => match[1])) assert.doesNotThrow(() => new vm.Script(source));
  assert.equal(signed.response.headers.get("cache-control"), "no-store");
  assert.equal((await stats({ ...env, UDT3_STATS_OWNER_EMAIL_SHA256: undefined })).response.status, 503);
});
test("empty statistics are real zero values, not seeded demonstrations", async () => {
  const report = (await stats(environment())).value;
  assert.equal(report.summary.startedRuns, 0); assert.equal(report.summary.completedRuns, 0); assert.equal(report.summary.browsers, 0);
  assert.equal(report.summary.completionRate, 0); assert.deepEqual(report.activities, []); assert.deepEqual(report.types, []);
  assert.equal(report.axes.E, 0);
});
test("aggregate counts distinguish browsers, runs and completed runs; KST dates filter correctly", async () => {
  const env = environment(), visitor = randomUUID(), a = await session(env, visitor), b = await session(env, visitor);
  const first = snapshot(); first.completed = true;
  await call(env, "/api/telemetry/events", first, a.token);
  await call(env, "/api/telemetry/events", snapshot(), b.token);
  env.DB.db.prepare("UPDATE telemetry_runs SET created_at='2026-10-26T16:00:00.000Z'").run();
  const report = (await stats(env, "?from=2026-10-27&to=2026-10-27&build=v121")).value;
  assert.equal(report.summary.browsers, 1); assert.equal(report.summary.startedRuns, 2); assert.equal(report.summary.completedRuns, 1);
  assert.equal(report.summary.completionRate, 0.5); assert.equal(report.daily[0].date, "2026-10-27");
  assert.equal((await stats(env, "?from=2026-10-26&to=2026-10-26")).value.summary.startedRuns, 0);
  assert.equal((await stats(env, "?build=bad%27")).response.status, 422);
  assert(!JSON.stringify(report).includes(visitor)); assert(!JSON.stringify(report).includes(a.sessionId));
});
test("withdrawal deletes only the collection session and cascades all its raw data", async () => {
  const env = environment(), a = await session(env), b = await session(env);
  await call(env, "/api/telemetry/events", snapshot(), a.token);
  await call(env, "/api/telemetry/events", snapshot(), b.token);
  const deleted = await call(env, "/api/telemetry/session", undefined, a.token, "DELETE");
  assert.equal(deleted.response.status, 200); assert.equal(deleted.value.deleted, true);
  assert.equal(env.DB.count("telemetry_sessions"), 1); assert.equal(env.DB.count("telemetry_runs"), 1); assert.equal(env.DB.count("telemetry_observations"), 1);
  assert.equal((await call(env, "/api/telemetry/events", snapshot(), a.token)).response.status, 401);
});
test("request limits and storage errors produce bounded non-sensitive responses", async () => {
  const env = environment(), base = { consent: true, consentVersion, visitorId: randomUUID() };
  assert.equal((await call(env, "/api/telemetry/session", base, undefined, "POST", { "Content-Length": "999999" })).response.status, 413);
  const huge = new Request(origin + "/api/telemetry/session", { method: "POST", headers: { Origin: origin, "Content-Type": "application/json" }, body: " ".repeat(99000) });
  assert.equal((await handleTelemetry(huge, env)).status, 413);
  assert.equal((await call(env, "/api/telemetry/session", base, undefined, "POST", { "Content-Type": "text/plain" })).response.status, 415);
  const broken = { DB: { prepare() { throw new Error("private database password internal details"); } } };
  const response = await call(broken, "/api/telemetry/session", base);
  assert.equal(response.response.status, 503); assert(!JSON.stringify(response.value).includes("password"));
});

test("v122 ingestion and default dashboard isolate its cohort while explicit v121 statistics remain available", async () => {
  const env = environment(), created = await session(env), old = snapshot(), current = snapshot();
  current.build = "v122"; current.completed = true; current.counts[1] = 2;
  current.observations.push(observation("ACTIVITY:0:1", { slotIndex: 1 }));
  assert.equal((await call(env, "/api/telemetry/events", old, created.token)).response.status, 200);
  assert.equal((await call(env, "/api/telemetry/events", current, created.token)).response.status, 200);
  const latest = (await stats(env)).value, legacy = (await stats(env, "?build=v121")).value;
  assert.equal(latest.filters.build, "v122"); assert.equal(latest.summary.startedRuns, 1);
  assert.equal(latest.summary.completedRuns, 1); assert.equal(latest.axes.I, 2); assert.equal(latest.activities[0].occurrences, 2);
  assert.equal(legacy.filters.build, "v121"); assert.equal(legacy.summary.startedRuns, 1);
  assert.equal(legacy.summary.completedRuns, 0); assert.equal(legacy.axes.I, 1); assert.equal(legacy.activities[0].occurrences, 1);
  const page = await call(env, "/admin", undefined, undefined, "GET", ownerHeaders);
  assert(page.value.includes('id="build" value="v122"'));
  assert.equal(env.DB.count("telemetry_runs"), 2); assert.equal(env.DB.count("telemetry_observations"), 3);
});

test("v122 retains exact snapshot schema, consistency checks and the closed build allowlist", async () => {
  const env = environment(), created = await session(env), base = { ...snapshot(), build: "v122" };
  for (const invalid of [{ ...base, playerName: "private" }, { ...base, schemaVersion: 2 }, { ...base, build: "v123" },
    { ...base, build: "V122" }, { ...base, type: "E???" }, { ...base, observations: [{ ...observation(), birthday: "private" }] }])
    assert.equal((await call(env, "/api/telemetry/events", invalid, created.token)).response.status, 422);
  assert.equal(env.DB.count("telemetry_runs"), 0); assert.equal(env.DB.count("telemetry_observations"), 0);
});

test("existing run cohort stays at its original build across a later accepted build snapshot", async () => {
  const env = environment(), created = await session(env), original = snapshot();
  await call(env, "/api/telemetry/events", original, created.token);
  const resumed = { ...original, sequence: 2, build: "v122", counts: [0, 2, 0, 0, 0, 0, 0, 0] };
  assert.equal((await call(env, "/api/telemetry/events", resumed, created.token)).response.status, 200);
  const row = env.DB.db.prepare("SELECT build,latest_sequence FROM telemetry_runs WHERE id=?").get(original.analyticsRunId);
  assert.equal(row.build, "v121"); assert.equal(row.latest_sequence, 2); assert.equal(env.DB.count("telemetry_runs"), 1);
  assert.equal((await stats(env)).value.summary.startedRuns, 0);
  const old = (await stats(env, "?build=v121")).value;
  assert.equal(old.summary.startedRuns, 1); assert.equal(old.axes.I, 2);
});
