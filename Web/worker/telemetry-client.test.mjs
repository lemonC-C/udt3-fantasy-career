import test from "node:test";
import assert from "node:assert/strict";
import vm from "node:vm";
import { randomUUID } from "node:crypto";
import { readFile } from "node:fs/promises";

const source = await readFile(new URL("../web-host/telemetry-client.js", import.meta.url), "utf8");
const sandbox = vm.createContext({ setTimeout, clearTimeout });
vm.runInContext(source, sandbox);
const createCollector = sandbox.UDT3TelemetryFactory;
async function startExplicit(item) { await item.collector.setConsent(true); return item.collector.startRequested(); }
const KEY = "udt3_optional_statistics_v1";
const plain = value => JSON.parse(JSON.stringify(value));
const deferred = () => { let resolve, reject; const promise = new Promise((a, b) => { resolve = a; reject = b; }); return { promise, resolve, reject }; };
const tick = async () => { for (let i = 0; i < 12; i++) await Promise.resolve(); };
const json = (status, value) => new Response(JSON.stringify(value), { status, headers: { "Content-Type": "application/json" } });
function memoryStorage(initial = {}) {
  const values = new Map(Object.entries(initial)), writes = [];
  return { values, writes, getItem: key => values.get(key) ?? null, setItem(key, value) { values.set(key, value); writes.push([key, value]); } };
}
function fixture(options = {}) {
  const storage = options.storage || memoryStorage(), calls = [], permits = [], messages = [], timers = new Map();
  let nextTimer = 0;
  const request = async (path, init = {}) => {
    const entry = { path, ...init, bodyValue: init.body ? JSON.parse(init.body) : undefined }; calls.push(entry);
    if (options.handler) { const answer = await options.handler(entry, calls); if (answer !== undefined) return answer; }
    if (path === "/api/telemetry/session" && init.method === "POST") return json(201, { sessionId: randomUUID(), token: "t".repeat(43), consentVersion: "2026-10-27" });
    if (path === "/api/telemetry/session" && init.method === "DELETE") return json(200, { deleted: true });
    if (path === "/api/telemetry/events") return json(200, { accepted: true, ignoredStale: false });
    throw new Error("Unexpected fixture request");
  };
  const collector = createCollector({ storage, fetch: request, uuid: randomUUID,
    noticeVersion: options.noticeVersion === undefined ? "2026-10-29" : options.noticeVersion,
    onAllowed: value => permits.push(value), onStatus: text => messages.push(text),
    setTimer: (fn, delay) => { const id = nextTimer++; timers.set(id, { fn, delay }); return id; },
    clearTimer: id => timers.delete(id) });
  return { collector, storage, calls, permits, messages, timers, saved: () => JSON.parse(storage.getItem(KEY)) };
}
function detail(overrides = {}) {
  return { schemaVersion: 1, build: "v121", gameRunKey: "a".repeat(32), reason: "ACTIVITY_XP_APPLIED", halfMonthOffset: 0,
    type: "I???", counts: [0, 1, 0, 0, 0, 0, 0, 0], job: "", completed: false,
    observations: [{ occurrenceId: "ACTIVITY:0:0", ruleVersion: "GAME_ACTIVITY_FREQUENCY_V1_20261027",
      choiceId: "ACT_REST_HOME", questionId: "ACTIVITY_COMPLETION", activityId: "ACT_REST_HOME", side: "I",
      origin: "captured", counted: true, halfMonthOffset: 0, slotIndex: 0,
      availabilityKnown: false, availableChoiceIds: [] }], ...overrides };
}
const eventCalls = item => item.calls.filter(call => call.path === "/api/telemetry/events");

test("factory works without DOM; no matching notice produces no requests or accepted snapshots", async () => {
  const item = fixture({ noticeVersion: null });
  assert.equal(typeof createCollector, "function"); assert.equal(item.collector.status().consent, false);
  assert.equal(item.collector.status().connected, false); assert.equal(item.collector.accept(detail()), false);
  assert.equal(await item.collector.startRequested(), false); assert.equal(await item.collector.flush(), false);
  assert.equal(item.calls.length, 0); assert(!item.permits.includes(true));
});
test("opt-in sends only explicit consent version and random browser ID; gate opens after success", async () => {
  const wait = deferred();
  const item = fixture({ handler: call => call.method === "POST" && call.path.endsWith("session") ? wait.promise : undefined });
  const connection = startExplicit(item); await tick();
  assert.equal(item.collector.status().consent, true); assert.equal(item.collector.status().connected, false);
  assert.equal(item.collector.accept(detail()), false);
  assert.deepEqual(Object.keys(item.calls[0].bodyValue).sort(), ["consent", "consentVersion", "visitorId"]);
  assert.equal(item.calls[0].bodyValue.consent, true); assert.equal(item.calls[0].bodyValue.consentVersion, "2026-10-27");
  assert.match(item.calls[0].bodyValue.visitorId, /^[a-f0-9-]{36}$/); assert.equal(item.calls[0].credentials, "same-origin");
  wait.resolve(json(201, { sessionId: randomUUID(), token: "t".repeat(43) }));
  assert.equal(await connection, true); assert.equal(item.collector.status().connected, true); assert.equal(item.permits.at(-1), true);
});
test("same run maps to one anonymous UUID, increments sequence and sends only newest queued snapshot", async () => {
  const item = fixture(); await startExplicit(item);
  const first = detail(), second = detail({ counts: [0, 2, 0, 0, 0, 0, 0, 0], completed: true });
  assert.equal(item.collector.accept(first), true); assert.equal(item.collector.accept(second), true);
  const queued = Object.values(item.saved().pending);
  assert.equal(queued.length, 1); assert.equal(queued[0].sequence, 2); assert.equal(queued[0].completed, true);
  assert.notEqual(queued[0].analyticsRunId, second.gameRunKey); assert.match(queued[0].analyticsRunId, /^[a-f0-9-]{36}$/);
  assert.equal(item.timers.size, 1);
  assert.equal(await item.collector.flush(), true); assert.equal(eventCalls(item).length, 1);
  assert.equal(eventCalls(item)[0].bodyValue.sequence, 2); assert.equal(Object.keys(item.saved().pending).length, 0);
  item.collector.accept(detail({ completed: false })); await item.collector.flush();
  assert.equal(eventCalls(item)[1].bodyValue.completed, true);
});
test("PII, save blobs, file paths and Unity run key are stripped at both whitelist levels", async () => {
  const item = fixture(); await startExplicit(item);
  const value = detail({ playerName: "private player", birthday: "private birthday", fullSave: { private: true }, seed: 1234, source: "N:/private" });
  Object.assign(value.observations[0], { playerName: "private player", fullSave: "private save", source: "C:/private", nodeId: "PRIVATE_EXTRA" });
  assert.equal(item.collector.accept(value), true); await item.collector.flush();
  const payload = eventCalls(item)[0].bodyValue;
  assert.deepEqual(Object.keys(payload).sort(), ["analyticsRunId", "build", "completed", "counts", "halfMonthOffset", "job", "observations", "reason", "schemaVersion", "sequence", "type"]);
  assert.deepEqual(Object.keys(payload.observations[0]).sort(), ["activityId", "availabilityKnown", "availableChoiceIds", "choiceId", "counted", "halfMonthOffset", "occurrenceId", "origin", "questionId", "ruleVersion", "side", "slotIndex"]);
  for (const fragment of ["private player", "private birthday", "private save", "N:/private", "C:/private", value.gameRunKey, "PRIVATE_EXTRA"])
    assert(!JSON.stringify(payload).includes(fragment));
});
test("payload arrays are copied and C# nullable optional strings/alternatives are normalized", async () => {
  const item = fixture(); await startExplicit(item);
  const value = detail({ job: null }); value.observations[0].activityId = null; value.observations[0].availableChoiceIds = null;
  assert.equal(item.collector.accept(value), true); value.counts[1] = 999;
  value.observations[0].activityId = "CHANGED_AFTER_ACCEPT";
  await item.collector.flush();
  const payload = eventCalls(item)[0].bodyValue;
  assert.equal(payload.counts[1], 1); assert.equal(payload.job, ""); assert.equal(payload.observations[0].activityId, "");
  assert.deepEqual(payload.observations[0].availableChoiceIds, []);
});
test("empty flush before first save does not trap a resolved flushing promise", async () => {
  const item = fixture(); await startExplicit(item);
  assert.equal(await item.collector.flush(), true); assert.equal(eventCalls(item).length, 0);
  item.collector.accept(detail()); assert.equal(await item.collector.flush(), true);
  assert.equal(eventCalls(item).length, 1);
  assert.equal(await item.collector.flush(), true);
  item.collector.accept(detail()); assert.equal(await item.collector.flush(), true);
  assert.equal(eventCalls(item).length, 2);
});
test("offline pending data survives reload and resumes with same mapped run and sequence", async () => {
  let offline = true;
  const first = fixture({ handler: call => { if (call.path.endsWith("events") && offline) throw new Error("offline"); } });
  await startExplicit(first); first.collector.accept(detail());
  assert.equal(await first.collector.flush(), false);
  const pending = Object.values(first.saved().pending)[0]; assert.equal(pending.sequence, 1);
  assert(first.timers.size > 0);
  offline = false;
  const resumed = fixture({ storage: first.storage });
  assert.equal(resumed.collector.status().consent, true); assert.equal(resumed.collector.status().connected, false);
  assert.equal(await resumed.collector.flush(), false);
  assert.equal(resumed.calls.length, 0);
  await resumed.collector.startRequested();
  assert.equal(await resumed.collector.flush(), true);
  assert.equal(resumed.calls.filter(call => call.path.endsWith("session")).length, 0);
  assert.equal(eventCalls(resumed)[0].bodyValue.analyticsRunId, pending.analyticsRunId);
  assert.equal(eventCalls(resumed)[0].bodyValue.sequence, 1);
  assert.equal(Object.keys(resumed.saved().pending).length, 0);
});
test("new snapshot arriving during an in-flight send remains queued until its own send", async () => {
  const response = deferred(); let intercepted = false;
  const item = fixture({ handler: call => {
    if (call.path.endsWith("events") && !intercepted) { intercepted = true; return response.promise; }
  } });
  await startExplicit(item); item.collector.accept(detail());
  const firstFlush = item.collector.flush(); await tick();
  assert.equal(eventCalls(item).length, 1);
  item.collector.accept(detail({ counts: [0, 2, 0, 0, 0, 0, 0, 0] }));
  response.resolve(json(200, { accepted: true })); await firstFlush;
  assert.equal(Object.values(item.saved().pending)[0].sequence, 2);
  await item.collector.flush(); assert.equal(eventCalls(item).length, 2);
  assert.equal(eventCalls(item)[1].bodyValue.sequence, 2); assert.equal(Object.keys(item.saved().pending).length, 0);
});
test("withdrawal deletes only this collection session and leaves unrelated game storage intact", async () => {
  const storage = memoryStorage({ unityGameSave: "keep-this-save", PlayerPrefs: "keep-prefs" });
  const item = fixture({ storage }); await startExplicit(item); item.collector.accept(detail());
  const token = item.saved().session.token;
  assert.equal(await item.collector.removeRecords(), true);
  const deletion = item.calls.find(call => call.method === "DELETE");
  assert.equal(deletion.headers.Authorization, "Bearer " + token); assert.equal(deletion.keepalive, true);
  assert.deepEqual(plain(item.collector.status()), { consent: false, enabled: false, collectionMode: "disabled", started: true, connected: false, deletionPending: false });
  assert.equal(item.saved().session, null); assert.deepEqual(item.saved().pending, {}); assert.deepEqual(item.saved().runs, {});
  assert.equal(storage.values.get("unityGameSave"), "keep-this-save"); assert.equal(storage.values.get("PlayerPrefs"), "keep-prefs");
  assert(storage.writes.every(([key]) => key === KEY)); assert.equal(item.collector.accept(detail()), false);
});
test("failed withdrawal stops collection immediately and retains credential for later deletion", async () => {
  let offline = true;
  const item = fixture({ handler: call => call.method === "DELETE" && offline ? json(503, {}) : undefined });
  await startExplicit(item); item.collector.accept(detail());
  assert.equal(await item.collector.removeRecords(), false); assert.equal(item.collector.status().connected, false);
  assert.equal(item.collector.status().consent, false); assert.equal(item.collector.status().deletionPending, true);
  assert(item.saved().session.token); assert.deepEqual(item.saved().pending, {});
  assert.equal(item.collector.accept(detail()), false); assert.equal(await item.collector.flush(), false);
  offline = false; assert.equal(await item.collector.removeRecords(), true); assert.equal(item.saved().session, null);
});
test("withdrawal while a send is in flight cannot resurrect or replay pending records", async () => {
  const response = deferred();
  const item = fixture({ handler: call => call.path.endsWith("events") ? response.promise : undefined });
  await startExplicit(item); item.collector.accept(detail());
  const flushing = item.collector.flush(); await tick();
  assert.equal(await item.collector.removeRecords(), true);
  response.resolve(json(200, { accepted: true })); assert.equal(await flushing, false);
  assert.equal(item.collector.status().consent, false); assert.deepEqual(item.saved().pending, {});
  assert.equal(eventCalls(item).length, 1); assert.equal(await item.collector.flush(), false);
});
test("withdrawal during session connection removes the late-created session before enabling collection", async () => {
  const response = deferred();
  const item = fixture({ handler: call => call.path.endsWith("session") && call.method === "POST" ? response.promise : undefined });
  const connecting = startExplicit(item); await tick();
  await item.collector.setConsent(false);
  response.resolve(json(201, { sessionId: randomUUID(), token: "late".padEnd(43, "x") }));
  assert.equal(await connecting, false); assert.equal(item.collector.status().connected, false);
  assert.equal(item.calls.filter(call => call.method === "DELETE").length, 1);
  assert.equal(item.saved().session, null); assert.equal(item.saved().consent, false);
});
test("failed cleanup of late session is retained as pending deletion, never a consented session", async () => {
  const response = deferred(); let canDelete = false;
  const item = fixture({ handler: call => {
    if (call.path.endsWith("session") && call.method === "POST") return response.promise;
    if (call.method === "DELETE" && !canDelete) return json(500, {});
  } });
  const connecting = startExplicit(item); await tick(); await item.collector.setConsent(false);
  response.resolve(json(201, { sessionId: randomUUID(), token: "late".padEnd(43, "x") }));
  assert.equal(await connecting, false); assert.equal(item.collector.status().consent, false);
  assert.equal(item.collector.status().deletionPending, true); assert(item.saved().session.token);
  assert.equal(item.collector.accept(detail()), false);
  canDelete = true; assert.equal(await item.collector.removeRecords(), true);
});
test("invalid JSON local settings recover to non-consent without touching game storage", async () => {
  const storage = memoryStorage({ [KEY]: "{invalid", gameSave: "preserved" });
  const item = fixture({ storage });
  assert.equal(item.collector.status().consent, false); assert.equal(await item.collector.startRequested(), false);
  assert.equal(item.calls.length, 0); assert.equal(storage.values.get("gameSave"), "preserved");
});
test("invalid main snapshot shapes are rejected without HTTP events", async () => {
  const item = fixture(); await startExplicit(item);
  for (const value of [null, detail({ gameRunKey: "typed-name" }), detail({ counts: [] }), detail({ build: "old" }),
    detail({ observations: null }), detail({ observations: Array.from({ length: 129 }, () => ({})) })])
    assert.equal(item.collector.accept(value), false);
  await item.collector.flush(); assert.equal(eventCalls(item).length, 0);
});
test("pending queue is bounded to eight latest game runs", async () => {
  const item = fixture(); await startExplicit(item);
  for (let index = 1; index <= 9; index++) item.collector.accept(detail({ gameRunKey: index.toString(16).padStart(32, "0") }));
  assert.equal(Object.keys(item.saved().pending).length, 8); await item.collector.flush(); assert.equal(eventCalls(item).length, 8);
});

test("rapid opt-in, withdrawal and re-opt-in replaces the stale connection with a fresh session", async () => {
  const firstResponse = deferred(); let first = true;
  const item = fixture({ handler: call => {
    if (call.path.endsWith("session") && call.method === "POST" && first) { first = false; return firstResponse.promise; }
  } });
  const initial = startExplicit(item); await tick();
  await item.collector.setConsent(false);
  const replacement = startExplicit(item); await tick();
  assert.equal(item.calls.filter(call => call.method === "POST").length, 1);
  firstResponse.resolve(json(201, { sessionId: randomUUID(), token: "late".padEnd(43, "x") }));
  assert.equal(await initial, false); assert.equal(await replacement, true);
  assert.equal(item.calls.filter(call => call.method === "DELETE").length, 1);
  assert.equal(item.calls.filter(call => call.method === "POST").length, 2);
  assert.equal(item.collector.status().consent, true); assert.equal(item.collector.status().connected, true);
  assert.equal(item.saved().session.token, "t".repeat(43));
  assert.equal(item.collector.accept(detail()), true); assert.equal(await item.collector.flush(), true);
  assert.equal(eventCalls(item).length, 1);
});

test("initial offline connection retries automatically while consent remains and cancels on withdrawal", async () => {
  let offline = true;
  const item = fixture({ handler: call => {
    if (call.path.endsWith("session") && call.method === "POST" && offline) throw new Error("offline");
  } });
  assert.equal(await startExplicit(item), false);
  assert.equal(item.collector.status().connected, false); assert.equal(item.collector.status().consent, true);
  const [id, retry] = [...item.timers.entries()][0]; assert.equal(retry.delay, 10000);
  offline = false; item.timers.delete(id); retry.fn(); await tick(); await tick();
  assert.equal(item.collector.status().connected, true); assert.equal(item.calls.filter(call => call.method === "POST").length, 2);
  assert.equal(item.collector.accept(detail()), true); assert.equal(await item.collector.flush(), true);

  const stopped = fixture({ handler: call => { if (call.method === "POST") throw new Error("offline"); } });
  assert.equal(await startExplicit(stopped), false); assert.equal(stopped.timers.size, 1);
  const stale = [...stopped.timers.values()][0];
  await stopped.collector.setConsent(false); assert.equal(stopped.timers.size, 0);
  stale.fn(); await tick(); assert.equal(stopped.calls.length, 1); assert.equal(stopped.collector.status().connected, false);
});

test("null and non-object C# observation rows are safely rejected instead of throwing", async () => {
  const item = fixture(); await startExplicit(item);
  for (const row of [null, undefined, 17, "invalid"]) {
    let result;
    assert.doesNotThrow(() => { result = item.collector.accept(detail({ observations: [row] })); });
    assert.equal(result, false);
  }
  assert.equal(await item.collector.flush(), true); assert.equal(eventCalls(item).length, 0);
});

test("new v122 games preserve their build in the strict outgoing payload while v121 still transmits", async () => {
  const item = fixture(); await startExplicit(item);
  assert.equal(item.collector.accept(detail()), true);
  assert.equal(item.collector.accept(detail({ build: "v122", gameRunKey: "b".repeat(32) })), true);
  assert.equal(item.collector.accept(detail({ build: "v123" })), false);
  assert.equal(await item.collector.flush(), true);
  assert.deepEqual(eventCalls(item).map(call => call.bodyValue.build), ["v121", "v122"]);
  const latest = eventCalls(item)[1].bodyValue;
  assert.deepEqual(Object.keys(latest).sort(), ["analyticsRunId", "build", "completed", "counts", "halfMonthOffset", "job", "observations", "reason", "schemaVersion", "sequence", "type"]);
  assert.equal(latest.sequence, 1); assert.equal(Object.keys(item.saved().runs).length, 2);
});

test("offline legacy v121 pending and run IDs survive v122 resume without a duplicate start or retagging", async () => {
  const first = fixture({ handler: call => { if (call.path.endsWith("events")) throw new Error("offline"); } });
  await startExplicit(first); assert.equal(first.collector.accept(detail()), true);
  assert.equal(await first.collector.flush(), false);
  const old = first.saved(), pending = Object.values(old.pending)[0];
  // This is the exact pre-v122 map shape, whose cohort field did not exist.
  for (const run of Object.values(old.runs)) delete run.build;
  first.storage.setItem(KEY, JSON.stringify(old));
  const resumed = fixture({ storage: first.storage });
  assert.equal(await resumed.collector.startRequested(), true);
  const initialPending = Object.values(resumed.saved().pending)[0];
  assert.equal(initialPending.analyticsRunId, pending.analyticsRunId); assert.equal(initialPending.build, "v121");
  assert.equal(resumed.collector.accept(detail({ build: "v122", counts: [0, 2, 0, 0, 0, 0, 0, 0] })), true);
  const upgraded = Object.values(resumed.saved().pending)[0];
  assert.equal(upgraded.analyticsRunId, pending.analyticsRunId); assert.equal(upgraded.sequence, pending.sequence + 1);
  assert.equal(upgraded.build, "v121"); assert.equal(upgraded.counts[1], 2);
  assert.equal(Object.keys(resumed.saved().runs).length, 1); assert.equal(Object.keys(resumed.saved().pending).length, 1);
  assert.equal(await resumed.collector.flush(), true);
  assert.equal(eventCalls(resumed)[0].bodyValue.build, "v121");
  assert.equal(eventCalls(resumed)[0].bodyValue.analyticsRunId, pending.analyticsRunId);
  assert.equal(resumed.calls.filter(call => call.path.endsWith("session")).length, 0);
});

test("untouched v121 pending drains alongside a new v122 run, with the first-build cohort fixed per run", async () => {
  const first = fixture({ handler: call => { if (call.path.endsWith("events")) throw new Error("offline"); } });
  await startExplicit(first); first.collector.accept(detail()); await first.collector.flush();
  const pending = Object.values(first.saved().pending)[0];
  const resumed = fixture({ storage: first.storage }); await resumed.collector.startRequested();
  resumed.collector.accept(detail({ build: "v122", gameRunKey: "b".repeat(32) }));
  // Loading the same run through an older tab must not relabel its first cohort.
  resumed.collector.accept(detail({ build: "v121", gameRunKey: "b".repeat(32) }));
  assert.equal(Object.keys(resumed.saved().runs).length, 2); assert.equal(Object.keys(resumed.saved().pending).length, 2);
  assert.equal(await resumed.collector.flush(), true);
  assert.deepEqual(eventCalls(resumed).map(call => call.bodyValue.build), ["v121", "v122"]);
  assert.equal(eventCalls(resumed)[0].bodyValue.analyticsRunId, pending.analyticsRunId);
  assert.equal(eventCalls(resumed)[0].bodyValue.sequence, pending.sequence);
  assert.equal(eventCalls(resumed)[1].bodyValue.sequence, 2);
});

test("fresh notice is enabled without consent, but nothing connects or queues until actual Start", async () => {
  const item = fixture();
  assert.deepEqual(plain(item.collector.status()), { consent: false, enabled: true, collectionMode: "notice", started: false, connected: false, deletionPending: false });
  assert.equal(item.saved().visitorId, null);
  assert.equal(item.collector.accept(detail({ build: "v122" })), false);
  assert.equal(await item.collector.flush({ keepalive: true }), false);
  assert.equal(await item.collector.enableCollection(), true);
  assert.equal(await item.collector.flush({ keepalive: true }), false);
  assert.equal(item.calls.length, 0); assert.equal(item.timers.size, 0);
  assert.equal(await item.collector.startRequested(), true);
  assert.deepEqual(Object.keys(item.calls[0].bodyValue).sort(), ["collectionMode", "noticeVersion", "visitorId"]);
  assert.equal(item.calls[0].bodyValue.collectionMode, "notice");
  assert.equal(item.calls[0].bodyValue.noticeVersion, "2026-10-29");
  assert(!Object.hasOwn(item.calls[0].bodyValue, "consent"));
  assert(!Object.hasOwn(item.calls[0].bodyValue, "consentVersion"));
  assert.equal(item.collector.status().consent, false);
  assert.equal(item.collector.status().connected, true);
  assert.equal(item.collector.accept(detail({ build: "v122", type: "I???", completed: true, job: "제작자" })), true);
  assert.equal(await item.collector.flush(), true);
  const payload = eventCalls(item)[0].bodyValue;
  assert.equal(payload.type, "I???"); assert.equal(payload.completed, true); assert.equal(payload.job, "제작자");
  assert.equal(payload.observations[0].choiceId, "ACT_REST_HOME");
  assert.equal(item.saved().consent, false); assert.equal(item.saved().collectionMode, "notice");
});

test("notice-session rejection never falls back to claiming explicit consent", async () => {
  const item = fixture({ handler: call => call.path.endsWith("session") && call.method === "POST" ? json(422, {}) : undefined });
  assert.equal(await item.collector.startRequested(), false);
  const [id, retry] = [...item.timers.entries()][0]; item.timers.delete(id); retry.fn(); await tick(); await tick();
  assert.equal(item.calls.length, 2);
  assert(item.calls.every(call => call.bodyValue.collectionMode === "notice" && !Object.hasOwn(call.bodyValue, "consent")));
  assert.equal(item.collector.status().enabled, true); assert.equal(item.collector.status().consent, false);
  assert.equal(item.collector.status().connected, false); assert.equal(item.collector.accept(detail()), false);
});

test("notice startup retries offline, keeps full snapshots queued, and stop cancels later callbacks", async () => {
  let offline = true;
  const item = fixture({ handler: call => call.method === "POST" && call.path.endsWith("session") && offline ? json(503, {}) : undefined });
  assert.equal(await item.collector.startRequested(), false);
  assert.equal(item.collector.status().consent, false);
  const [id, retry] = [...item.timers.entries()][0]; item.timers.delete(id); offline = false; retry.fn(); await tick(); await tick();
  assert.equal(item.collector.status().connected, true);
  assert.equal(item.collector.accept(detail()), true);
  assert.equal(await item.collector.flush(), true);
  const calls = item.calls.length;
  await item.collector.stopCollection();
  retry.fn(); await tick(); assert.equal(item.calls.length, calls + 1);
  assert.equal(item.collector.status().enabled, false); assert.equal(item.collector.status().consent, false);
});

test("legacy explicit participation preserves its session, mapped run and recorded mode", async () => {
  const first = fixture(); await startExplicit(first); first.collector.accept(detail());
  const before = first.saved();
  delete before.collectionMode; delete before.collectionEnabled; delete before.noticeVersion;
  first.storage.setItem(KEY, JSON.stringify(before));
  const restored = fixture({ storage: first.storage });
  assert.equal(restored.collector.status().enabled, true);
  assert.equal(restored.collector.status().collectionMode, "explicit_opt_in");
  assert.equal(restored.collector.status().consent, true);
  assert.equal(await restored.collector.flush(), false); assert.equal(restored.calls.length, 0);
  assert.equal(await restored.collector.startRequested(), true);
  assert.equal(await restored.collector.enableCollection(), true);
  assert.equal(await restored.collector.flush(), true);
  assert.equal(restored.calls.filter(call => call.path.endsWith("session")).length, 0);
  assert.deepEqual(restored.saved().session, before.session);
  assert.equal(eventCalls(restored)[0].bodyValue.analyticsRunId, Object.values(before.pending)[0].analyticsRunId);
  assert.equal(restored.saved().collectionMode, "explicit_opt_in");
});

test("legacy false and pending deletion are never automatically enabled by the new notice", async () => {
  const legacy = { consent: false, visitorId: null, session: null, runs: {}, pending: {}, deletionPending: false };
  for (const value of [legacy, { ...legacy, deletionPending: true, session: { sessionId: randomUUID(), token: "t".repeat(43) } }]) {
    const item = fixture({ storage: memoryStorage({ [KEY]: JSON.stringify(value) }) });
    assert.equal(item.collector.status().enabled, false);
    assert.equal(await item.collector.startRequested(), false);
    assert.equal(await item.collector.flush(), false);
    assert.equal(item.collector.accept(detail()), false);
    assert.equal(item.calls.length, 0);
    if (value.session) assert.deepEqual(item.saved().session, value.session);
  }
});

test("notice stop/delete persists across reload and re-enable is a new notice session, not consent", async () => {
  const storage = memoryStorage({ unityGameSave: "game-save", PlayerPrefs: "prefs" });
  const first = fixture({ storage }); await first.collector.startRequested(); first.collector.accept(detail());
  const oldToken = first.saved().session.token;
  assert.equal(await first.collector.stopCollection(), true);
  assert.equal(first.calls.find(call => call.method === "DELETE").headers.Authorization, "Bearer " + oldToken);
  const restored = fixture({ storage });
  assert.equal(restored.collector.status().enabled, false); assert.equal(await restored.collector.startRequested(), false);
  assert.equal(restored.calls.length, 0);
  assert.equal(await restored.collector.enableCollection(), true);
  assert.equal(restored.calls[0].bodyValue.collectionMode, "notice"); assert(!Object.hasOwn(restored.calls[0].bodyValue, "consent"));
  assert.equal(restored.collector.status().consent, false);
  assert.equal(storage.values.get("unityGameSave"), "game-save"); assert.equal(storage.values.get("PlayerPrefs"), "prefs");
});

test("notice enable before Start only changes settings and cannot create a hidden collecting session", async () => {
  const item = fixture(); await item.collector.stopCollection();
  assert.equal(await item.collector.enableCollection(), true);
  assert.equal(item.collector.status().enabled, true); assert.equal(item.calls.length, 0);
  assert.equal(await item.collector.flush({ keepalive: true }), false);
  assert.equal(item.calls.length, 0); assert.equal(item.collector.accept(detail()), false);
  assert.equal(await item.collector.startRequested(), true); assert.equal(item.calls.length, 1);
});

test("notice stop during connection deletes the late session and cannot resurrect on reload", async () => {
  const response = deferred();
  const item = fixture({ handler: call => call.path.endsWith("session") && call.method === "POST" ? response.promise : undefined });
  const pending = item.collector.startRequested(); await tick();
  await item.collector.stopCollection();
  response.resolve(json(201, { sessionId: randomUUID(), token: "late".padEnd(43, "x") }));
  assert.equal(await pending, false);
  assert.equal(item.calls.filter(call => call.method === "DELETE").length, 1);
  assert.equal(item.collector.status().enabled, false); assert.equal(item.saved().session, null);
  const restored = fixture({ storage: item.storage });
  assert.equal(await restored.collector.startRequested(), false); assert.equal(restored.calls.length, 0);
});

test("failed notice stop persists deletion-only credentials across reload without reconnecting", async () => {
  let canDelete = false;
  const item = fixture({ handler: call => call.method === "DELETE" && !canDelete ? json(503, {}) : undefined });
  await item.collector.startRequested(); item.collector.accept(detail());
  assert.equal(await item.collector.stopCollection(), false);
  const restored = fixture({ storage: item.storage });
  assert.equal(restored.collector.status().deletionPending, true);
  assert.equal(restored.collector.status().enabled, false); assert.equal(await restored.collector.startRequested(), false);
  assert.equal(restored.calls.length, 0); assert.equal(restored.collector.accept(detail()), false);
  canDelete = true; assert.equal(await item.collector.removeRecords(), true);
});

test("no matching footer leaves fresh storage absent, so deployment mix cannot invent a refusal or start collection", async () => {
  const storage = memoryStorage();
  const mixed = fixture({ storage, noticeVersion: null });
  assert.equal(await mixed.collector.startRequested(), false); assert.equal(await mixed.collector.enableCollection(), false);
  assert.equal(mixed.calls.length, 0); assert.equal(storage.getItem(KEY), null);
  const updated = fixture({ storage });
  assert.equal(updated.collector.status().enabled, true);
  assert.equal(await updated.collector.startRequested(), true); assert.equal(updated.calls.length, 1);
});

test("old HTML/new script blocks stored notice sessions, but keeps existing explicit opt-in usable", async () => {
  const notice = fixture(); await notice.collector.startRequested();
  const hiddenNotice = fixture({ storage: notice.storage, noticeVersion: null });
  assert.equal(hiddenNotice.collector.status().enabled, false); assert.equal(await hiddenNotice.collector.startRequested(), false);
  assert.equal(await hiddenNotice.collector.flush(), false); assert.equal(hiddenNotice.calls.length, 0);
  const explicit = fixture(); await startExplicit(explicit);
  const restoredExplicit = fixture({ storage: explicit.storage, noticeVersion: null });
  assert.equal(restoredExplicit.collector.status().enabled, true);
  assert.equal(await restoredExplicit.collector.startRequested(), true);
  assert.equal(restoredExplicit.collector.status().consent, true);
});

test("malformed or unreadable stored settings fail closed and cached extra private fields are never sent", async () => {
  for (const value of ["{broken", "null", "{}", JSON.stringify({ consent: false, runs: {}, pending: {} })]) {
    const item = fixture({ storage: memoryStorage({ [KEY]: value }) });
    assert.equal(await item.collector.startRequested(), false); assert.equal(item.calls.length, 0);
  }
  const unreadable = fixture({ storage: { getItem() { throw new Error("blocked"); }, setItem() {} } });
  assert.equal(await unreadable.collector.startRequested(), false); assert.equal(unreadable.calls.length, 0);
  const corrupted = fixture(); await corrupted.collector.startRequested(); corrupted.collector.accept(detail());
  const saved = corrupted.saved(); Object.values(saved.pending)[0].playerName = "private-name";
  corrupted.storage.setItem(KEY, JSON.stringify(saved));
  const restored = fixture({ storage: corrupted.storage });
  assert.equal(restored.collector.status().enabled, false); assert.equal(await restored.collector.startRequested(), false);
  assert.equal(await restored.collector.flush(), false); assert.equal(restored.calls.length, 0);
});

function domFixture({ noticeVersion = "2026-10-29", oldMarkup = false, storage = memoryStorage(), storageGetterThrows = false } = {}) {
  const elements = new Map(), calls = [], windowEvents = new Map(), documentEvents = new Map();
  for (const id of ["statistics-settings", "statistics-status", "statistics-settings-open", "statistics-delete", "statistics-settings-close",
    ...(oldMarkup ? ["statistics-settings-consent", "statistics-settings-save"] : ["statistics-notice", "statistics-notice-details", "statistics-enable", "statistics-stop"])]) {
    elements.set(id, { hidden: false, textContent: "", dataset: id === "statistics-notice" ? { noticeVersion } : {}, listeners: new Map(),
      addEventListener(name, handler) { this.listeners.set(name, handler); },
      showModal() { this.open = true; }, close() { this.open = false; } });
  }
  const document = { visibilityState: "visible", getElementById: id => elements.get(id) || null,
    addEventListener(name, handler) { documentEvents.set(name, handler); } };
  const sandbox = vm.createContext({ document, localStorage: storage, crypto: { randomUUID }, setTimeout, clearTimeout,
    fetch: async (path, init) => { calls.push({ path, ...init, bodyValue: init.body ? JSON.parse(init.body) : undefined });
      return init.method === "POST" && path.endsWith("session")
        ? json(201, { sessionId: randomUUID(), token: "t".repeat(43) }) : json(200, { accepted: true, deleted: true }); },
    addEventListener(name, handler) { windowEvents.set(name, handler); } });
  if (storageGetterThrows) Object.defineProperty(sandbox, "localStorage", { get() { throw new Error("storage access denied"); } });
  vm.runInContext(source, sandbox);
  return { sandbox, calls, elements, windowEvents, documentEvents, document, storage,
    click(id) { elements.get(id).listeners.get("click")(); } };
}

test("new DOM footer enables notice mode and pagehide/visibility cannot collect before actual Start", async () => {
  const item = domFixture();
  const collector = item.sandbox.UDT3Telemetry;
  assert.equal(collector.status().enabled, true); assert.equal(collector.status().consent, false);
  assert.equal(item.sandbox.__udt3TelemetryAllowed, false);
  item.click("statistics-notice-details"); assert.equal(item.elements.get("statistics-settings").open, true);
  assert.equal(item.calls.length, 0);
  item.document.visibilityState = "hidden"; item.documentEvents.get("visibilitychange")();
  item.windowEvents.get("pagehide")(); await tick();
  item.windowEvents.get("udt3:telemetry")({ detail: detail() });
  assert.equal(item.calls.length, 0);
  assert.equal(await collector.startRequested(), true); assert.equal(item.sandbox.__udt3TelemetryAllowed, true);
  assert.equal(item.calls[0].bodyValue.collectionMode, "notice"); assert(!Object.hasOwn(item.calls[0].bodyValue, "consent"));
  item.windowEvents.get("udt3:telemetry")({ detail: detail() });
  item.windowEvents.get("pagehide")(); await tick(); await tick();
  assert.equal(item.calls.filter(call => call.path.endsWith("events")).length, 1);
  assert.equal(item.calls.find(call => call.path.endsWith("events")).keepalive, true);
  item.click("statistics-stop"); await tick(); await tick();
  assert.equal(collector.status().enabled, false); assert.equal(item.sandbox.__udt3TelemetryAllowed, false);
  assert.equal(item.elements.get("statistics-enable").hidden, false);
  item.click("statistics-enable"); await tick(); await tick();
  assert.equal(collector.status().enabled, true); assert.equal(collector.status().consent, false);
  assert.equal(item.calls.filter(call => call.method === "POST" && call.path.endsWith("session")).length, 2);
  collector.stop();
});

test("old DOM mixed with new script has no missing-element crash and cannot auto-enable notice", async () => {
  const item = domFixture({ oldMarkup: true });
  const collector = item.sandbox.UDT3Telemetry;
  assert.equal(collector.status().enabled, false);
  assert.equal(await collector.startRequested(), false); assert.equal(item.calls.length, 0);
  assert.equal(item.storage.getItem(KEY), null);
  item.click("statistics-settings-open"); assert.equal(item.elements.get("statistics-settings").open, true);
  // Old checkbox/save markup has no auto-consent listener in the notice client.
  assert.equal(item.elements.get("statistics-settings-save").listeners.size, 0);
  collector.stop();
});

test("wrong-version DOM footer cannot authorize notice collection", async () => {
  const item = domFixture({ noticeVersion: "old" });
  assert.equal(item.sandbox.UDT3Telemetry.status().enabled, false);
  assert.equal(await item.sandbox.UDT3Telemetry.startRequested(), false);
  item.windowEvents.get("pagehide")(); await tick();
  assert.equal(item.calls.length, 0); item.sandbox.UDT3Telemetry.stop();
});

test("DOM localStorage getter failure cannot masquerade as a fresh notice-enabled browser", async () => {
  const item = domFixture({ storageGetterThrows: true });
  assert.equal(item.sandbox.UDT3Telemetry.status().enabled, false);
  assert.equal(item.sandbox.UDT3Telemetry.status().consent, false);
  assert.equal(await item.sandbox.UDT3Telemetry.startRequested(), false);
  item.document.visibilityState = "hidden"; item.documentEvents.get("visibilitychange")();
  item.windowEvents.get("pagehide")(); await tick();
  assert.equal(item.calls.length, 0);
  assert.equal(item.sandbox.__udt3TelemetryAllowed, false);
  item.sandbox.UDT3Telemetry.stop();
});

test("overlapping stop/delete/re-enable share one deletion and cannot orphan or clobber the replacement session", async () => {
  const deletion = deferred(), serverSessions = new Map(); let posts = 0;
  const item = fixture({ handler: call => {
    if (call.path.endsWith("session") && call.method === "POST") {
      const session = { sessionId: randomUUID(), token: ("server-" + ++posts).padEnd(43, "x") };
      serverSessions.set(session.token, session.sessionId); return json(201, session);
    }
    if (call.method === "DELETE") return deletion.promise.then(response => {
      if (response.ok) serverSessions.delete(call.headers.Authorization.slice(7)); return response;
    });
  } });
  await item.collector.startRequested(); const previous = item.saved().session;
  const stop = item.collector.stopCollection(); await tick();
  const duplicateDelete = item.collector.removeRecords();
  const reenable = item.collector.enableCollection(); await tick();
  assert.equal(duplicateDelete, stop);
  assert.equal(item.calls.filter(call => call.method === "DELETE").length, 1);
  assert.equal(posts, 1); assert.equal(item.collector.status().enabled, false);
  deletion.resolve(json(200, { deleted: true }));
  assert.equal(await stop, true); assert.equal(await duplicateDelete, true); assert.equal(await reenable, true);
  const replacement = item.saved().session;
  assert.notEqual(replacement.sessionId, previous.sessionId);
  assert.equal(posts, 2); assert.equal(serverSessions.size, 1);
  assert.equal(serverSessions.get(replacement.token), replacement.sessionId);
  await tick(); await tick();
  assert.deepEqual(item.saved().session, replacement);
  assert.equal(item.collector.status().enabled, true); assert.equal(item.collector.status().connected, true);
  assert.equal(item.collector.status().consent, false); assert.equal(item.collector.accept(detail()), true);
  assert.equal(await item.collector.flush(), true);
  assert.equal(eventCalls(item)[0].headers.Authorization, "Bearer " + replacement.token);
});

test("a shared failed deletion blocks re-enable until one later successful retry cleans the old session", async () => {
  const firstDelete = deferred(), serverSessions = new Map(); let posts = 0, deletes = 0;
  const item = fixture({ handler: call => {
    if (call.path.endsWith("session") && call.method === "POST") {
      const session = { sessionId: randomUUID(), token: ("server-" + ++posts).padEnd(43, "x") };
      serverSessions.set(session.token, session.sessionId); return json(201, session);
    }
    if (call.method === "DELETE") {
      deletes++;
      if (deletes === 1) return firstDelete.promise;
      serverSessions.delete(call.headers.Authorization.slice(7)); return json(200, { deleted: true });
    }
  } });
  await item.collector.startRequested(); const previous = item.saved().session;
  const stop = item.collector.stopCollection(); await tick();
  const duplicateDelete = item.collector.removeRecords(); const reenable = item.collector.enableCollection(); await tick();
  assert.equal(duplicateDelete, stop); assert.equal(deletes, 1);
  firstDelete.resolve(json(503, {}));
  assert.equal(await stop, false); assert.equal(await duplicateDelete, false); assert.equal(await reenable, false);
  assert.equal(item.collector.status().enabled, false); assert.equal(item.collector.status().connected, false);
  assert.equal(item.collector.status().deletionPending, true); assert.deepEqual(item.saved().session, previous);
  assert.equal(await item.collector.startRequested(), false); assert.equal(posts, 1); assert.equal(serverSessions.size, 1);
  assert.equal(await item.collector.enableCollection(), true);
  assert.equal(deletes, 2); assert.equal(posts, 2); assert.equal(serverSessions.size, 1);
  const replacement = item.saved().session;
  assert.notEqual(replacement.sessionId, previous.sessionId);
  assert.equal(serverSessions.get(replacement.token), replacement.sessionId);
  assert.equal(item.collector.status().enabled, true); assert.equal(item.collector.status().deletionPending, false);
});
