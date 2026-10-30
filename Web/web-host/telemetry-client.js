(function (scope) {
  "use strict";
  const KEY = "udt3_optional_statistics_v1";
  const CONSENT_VERSION = "2026-10-27";
  const NOTICE_VERSION = "2026-10-29";
  const BUILDS = new Set(["v121", "v122"]);
  const uuidPattern = /^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$/i;
  const record = value => value && typeof value === "object" && !Array.isArray(value);
  const snapshotKeys = ["schemaVersion", "build", "analyticsRunId", "sequence", "reason", "halfMonthOffset", "type", "counts", "job", "completed", "observations"];
  const observationKeys = ["occurrenceId", "ruleVersion", "choiceId", "questionId", "activityId", "side", "origin", "counted", "halfMonthOffset", "slotIndex", "availabilityKnown", "availableChoiceIds"];
  const onlyKeys = (value, keys) => record(value) && Object.keys(value).every(key => keys.includes(key));
  function validSavedState(value) {
    return record(value) && typeof value.consent === "boolean" && typeof value.deletionPending === "boolean" &&
      (value.visitorId === null || (typeof value.visitorId === "string" && uuidPattern.test(value.visitorId))) &&
      (value.session === null || (record(value.session) && uuidPattern.test(value.session.sessionId || "") &&
        typeof value.session.token === "string" && /^[A-Za-z0-9_-]{43}$/.test(value.session.token))) &&
      record(value.runs) && record(value.pending) &&
      Object.values(value.runs).every(run => record(run) && uuidPattern.test(run.id || "") &&
        Number.isSafeInteger(run.sequence) && run.sequence >= 0 && typeof run.completed === "boolean" &&
        (run.build === undefined || BUILDS.has(run.build))) &&
      Object.values(value.pending).every(snapshot => onlyKeys(snapshot, snapshotKeys) &&
        snapshot.schemaVersion === 1 && BUILDS.has(snapshot.build) && uuidPattern.test(snapshot.analyticsRunId || "") &&
        Number.isSafeInteger(snapshot.sequence) && snapshot.sequence > 0 && Array.isArray(snapshot.counts) && snapshot.counts.length === 8 &&
        Array.isArray(snapshot.observations) && snapshot.observations.length <= 128 &&
        snapshot.observations.every(observation => onlyKeys(observation, observationKeys)));
  }
  const blank = (enabled = false) => ({ consent: false, collectionEnabled: enabled,
    collectionMode: enabled ? "notice" : "disabled", noticeVersion: enabled ? NOTICE_VERSION : null,
    visitorId: null, session: null, runs: {}, pending: {}, deletionPending: false });
  function createCollector(options) {
    const storage = options.storage;
    const request = options.fetch;
    const uuid = options.uuid;
    const notify = options.onStatus || (() => {});
    const setTimer = options.setTimer || setTimeout;
    const clearTimer = options.clearTimer || clearTimeout;
    const noticeAvailable = options.noticeVersion === NOTICE_VERSION;
    let state, stored = null, unreadable = false;
    try { stored = storage.getItem(KEY); state = JSON.parse(stored || "null"); } catch { unreadable = true; state = null; }
    if (!validSavedState(state)) {
      // Only a genuinely fresh browser receives the notice default. A damaged,
      // unreadable or previously stored refusal must never become an opt-in.
      state = blank(stored === null && !unreadable && noticeAvailable);
    } else if (state.collectionMode === undefined) {
      state.collectionEnabled = state.consent === true && !state.deletionPending;
      state.collectionMode = state.collectionEnabled ? "explicit_opt_in" : "disabled";
      state.noticeVersion = null;
    } else if (state.deletionPending || state.collectionEnabled !== true ||
        !["notice", "explicit_opt_in"].includes(state.collectionMode) ||
        (state.collectionMode === "explicit_opt_in" && !state.consent)) {
      state.consent = false; state.collectionEnabled = false; state.collectionMode = "disabled";
    } else if (state.collectionMode === "notice") {
      state.consent = false;
      // Notice changes are visible in the footer and recorded as notice, never consent.
      state.noticeVersion = NOTICE_VERSION;
    }
    let started = false, allowed = false, timer = null, connecting = null, flushing = null, removing = null, generation = 0;
    const enabled = () => state.collectionEnabled === true && !state.deletionPending &&
      (state.collectionMode === "explicit_opt_in" || noticeAvailable);
    const permit = (value) => { allowed = value; options.onAllowed?.(value); };
    const persist = () => { try { storage.setItem(KEY, JSON.stringify(state)); } catch { notify("통계 설정을 이 브라우저에 저장하지 못했습니다."); } };
    const status = () => ({ consent: state.consent, enabled: enabled(), collectionMode: state.collectionMode,
      started, connected: allowed, deletionPending: state.deletionPending });
    // A temporary old-HTML/new-script mix is not a refusal: leave a genuinely
    // absent setting absent until the matching visible notice is available.
    if (stored !== null || unreadable || noticeAvailable) persist();
    const cancelTimer = () => { if (timer !== null) clearTimer(timer); timer = null; };
    function schedule(delay = 800) {
      cancelTimer();
      if (started && enabled() && Object.keys(state.pending).length) timer = setTimer(() => { timer = null; void flush(); }, delay);
    }
    async function connect() {
      if (!started || !enabled()) return false;
      if (state.session?.sessionId && state.session?.token) { permit(true); return true; }
      if (connecting) return connecting;
      const current = generation;
      const collectionMode = state.collectionMode;
      connecting = Promise.resolve().then(async () => {
        try {
          state.visitorId ||= uuid(); persist();
          const response = await request("/api/telemetry/session", {
            method: "POST", headers: { "Content-Type": "application/json" }, credentials: "same-origin",
            body: JSON.stringify(collectionMode === "notice"
              ? { collectionMode: "notice", noticeVersion: NOTICE_VERSION, visitorId: state.visitorId }
              : { consent: true, consentVersion: CONSENT_VERSION, visitorId: state.visitorId }),
          });
          if (!response.ok) throw new Error("session");
          const session = await response.json();
          if (!session.sessionId || !session.token) throw new Error("session-shape");
          if (current !== generation || !enabled()) {
            // A stop during connection must not leave a collecting session behind.
            try {
              const deleted = await request("/api/telemetry/session", { method: "DELETE", headers: { Authorization: "Bearer " + session.token }, credentials: "same-origin" });
              if (!deleted.ok && deleted.status !== 401 && deleted.status !== 404) throw new Error("delete-stale-session");
            } catch {
              state.session = { sessionId: session.sessionId, token: session.token };
              state.consent = false; state.collectionEnabled = false; state.collectionMode = "disabled";
              state.deletionPending = true; persist();
              notify("통계 수집은 중단됐습니다. 연결 후 기록 삭제를 다시 시도해 주세요.");
            }
            return false;
          }
          state.session = { sessionId: session.sessionId, token: session.token };
          persist(); permit(true); notify("플레이 통계 수집 중"); return true;
        } catch {
          permit(false); notify("통계 연결을 기다리고 있습니다. 게임은 계속할 수 있습니다.");
          if (started && enabled()) {
            cancelTimer(); timer = setTimer(() => { timer = null; void connect(); }, 10000);
          }
          return false;
        }
        finally { connecting = null; }
      });
      return connecting;
    }
    function removeRecords() {
      // Stop/delete/re-enable can overlap while the network is slow. All callers
      // await the same deletion so a late old response cannot clear a new session.
      if (removing) return removing;
      permit(false); generation++; cancelTimer();
      state.consent = false; state.collectionEnabled = false; state.collectionMode = "disabled";
      state.pending = {}; state.deletionPending = !!state.session; persist();
      if (!state.session) { state = blank(); persist(); notify("통계 미참여"); return Promise.resolve(true); }
      const session = state.session;
      removing = Promise.resolve().then(async () => {
        try {
          const response = await request("/api/telemetry/session", {
            method: "DELETE", headers: { Authorization: "Bearer " + session.token }, credentials: "same-origin", keepalive: true,
          });
          if (!response.ok && response.status !== 401 && response.status !== 404) throw new Error("delete");
          state = blank(); persist(); notify("통계 기록을 삭제했습니다."); return true;
        } catch { state.deletionPending = true; persist(); notify("통계 수집은 중단됐습니다. 연결 후 기록 삭제를 다시 시도해 주세요."); return false; }
        finally { removing = null; }
      });
      return removing;
    }
    async function enable(mode) {
      if (mode === "notice" && !noticeAvailable) return false;
      if (state.deletionPending && !await removeRecords()) return false;
      // Existing explicit participation and its session/run IDs remain explicit.
      if (mode === "notice" && enabled()) return started ? connect() : true;
      state.consent = mode === "explicit_opt_in";
      state.collectionEnabled = true; state.collectionMode = mode;
      state.noticeVersion = mode === "notice" ? NOTICE_VERSION : null; persist();
      if (connecting) await connecting;
      if (!enabled()) return false;
      if (!started) { notify("게임 시작 후 플레이 통계가 연결됩니다."); return true; }
      return connect();
    }
    const setConsent = value => value ? enable("explicit_opt_in") : removeRecords();
    const enableCollection = () => enable("notice");
    function accept(detail) {
      if (!started || !allowed || !enabled() || !state.session) return false;
      if (!detail || detail.schemaVersion !== 1 || !BUILDS.has(detail.build) ||
          !/^[a-f0-9]{32}$/i.test(detail.gameRunKey || "") || !Array.isArray(detail.counts) || detail.counts.length !== 8 ||
          !Array.isArray(detail.observations) || detail.observations.length > 128 ||
          detail.observations.some(row => !row || typeof row !== "object")) return false;
      const mapKey = state.session.sessionId + ":" + detail.gameRunKey;
      const run = state.runs[mapKey] ||= { id: uuid(), sequence: 0, completed: false, build: detail.build };
      // A resumed game keeps its first recorded build cohort and analytics ID.
      // Pre-v122 mappings have no build field and belong to the v121 cohort.
      run.build ??= "v121";
      if (!BUILDS.has(run.build)) return false;
      run.sequence++; run.completed ||= detail.completed === true;
      const observations = detail.observations.map((row) => ({
        occurrenceId: row.occurrenceId, ruleVersion: row.ruleVersion, choiceId: row.choiceId,
        questionId: row.questionId, activityId: row.activityId || "", side: row.side, origin: row.origin,
        counted: row.counted, halfMonthOffset: row.halfMonthOffset, slotIndex: row.slotIndex,
        availabilityKnown: row.availabilityKnown,
        availableChoiceIds: Array.isArray(row.availableChoiceIds) ? [...row.availableChoiceIds] : [],
      }));
      state.pending[run.id] = { schemaVersion: 1, build: run.build, analyticsRunId: run.id, sequence: run.sequence,
        reason: detail.reason, halfMonthOffset: detail.halfMonthOffset, type: detail.type,
        counts: [...detail.counts], job: detail.job || "", completed: run.completed, observations };
      // Keep one newest snapshot per run, rather than replaying every intermediate save.
      const queued = Object.keys(state.pending);
      while (queued.length > 8) delete state.pending[queued.shift()];
      persist(); schedule(); return true;
    }
    async function flush(settings = {}) {
      if (!started || !enabled() || !await connect()) return false;
      if (flushing) return flushing;
      if (Object.keys(state.pending).length === 0) return true;
      cancelTimer(); const current = generation;
      flushing = Promise.resolve().then(async () => {
        try {
          for (const [runId, payload] of Object.entries(state.pending)) {
            if (current !== generation || !enabled()) return false;
            const response = await request("/api/telemetry/events", {
              method: "POST", credentials: "same-origin", keepalive: settings.keepalive === true,
              headers: { "Content-Type": "application/json", Authorization: "Bearer " + state.session.token },
              body: JSON.stringify(payload),
            });
            if (!response.ok) throw new Error("events");
            if (current !== generation || !enabled()) return false;
            if (state.pending[runId]?.sequence === payload.sequence) delete state.pending[runId];
            persist();
          }
          notify("플레이 통계 수집 중"); return true;
        } catch { notify("통계 전송을 기다리고 있습니다. 게임은 계속할 수 있습니다."); return false; }
        finally { flushing = null; if (enabled() && Object.keys(state.pending).length) schedule(10000); }
      });
      return flushing;
    }
    return { status, setConsent, enableCollection, stopCollection: removeRecords, accept, flush, removeRecords,
      startRequested: () => { started = true; return enabled() ? connect() : Promise.resolve(false); },
      stop: () => { permit(false); cancelTimer(); } };
  }
  scope.UDT3TelemetryFactory = createCollector;
  if (!scope.document) return;
  let storage;
  try { storage = scope.localStorage; } catch {
    // Unavailable storage cannot establish that a browser has no prior refusal.
    storage = { getItem() { throw new Error("statistics-storage-unavailable"); },
      setItem() { throw new Error("statistics-storage-unavailable"); } };
  }
  const preferences = document.getElementById("statistics-settings");
  const statusText = document.getElementById("statistics-status");
  let collector;
  const refresh = () => {
    if (!collector) return;
    const current = collector.status();
    const enableButton = document.getElementById("statistics-enable");
    const stopButton = document.getElementById("statistics-stop");
    if (enableButton) enableButton.hidden = current.enabled;
    if (stopButton) stopButton.hidden = !current.enabled;
  };
  const notice = document.getElementById("statistics-notice");
  collector = createCollector({ storage, fetch: scope.fetch.bind(scope), uuid: () => scope.crypto.randomUUID(),
    noticeVersion: notice?.dataset?.noticeVersion,
    onAllowed: value => { scope.__udt3TelemetryAllowed = value; },
    onStatus: text => { if (statusText) statusText.textContent = text; refresh(); } });
  scope.__udt3TelemetryAllowed = false;
  scope.UDT3Telemetry = collector;
  const openDetails = () => {
    refresh();
    if (statusText) statusText.textContent = collector.status().enabled
      ? (collector.status().connected ? "플레이 통계 수집 중" : "게임 시작 후 플레이 통계가 연결됩니다.")
      : (collector.status().deletionPending ? "수집은 중단됐으며 기록 삭제를 기다리고 있습니다." : "플레이 통계 수집이 중단되어 있습니다.");
    preferences?.showModal();
  };
  document.getElementById("statistics-settings-open")?.addEventListener("click", openDetails);
  document.getElementById("statistics-notice-details")?.addEventListener("click", openDetails);
  document.getElementById("statistics-enable")?.addEventListener("click", () => { void collector.enableCollection(); });
  document.getElementById("statistics-stop")?.addEventListener("click", () => { void collector.stopCollection(); });
  document.getElementById("statistics-delete")?.addEventListener("click", () => { void collector.removeRecords(); });
  document.getElementById("statistics-settings-close")?.addEventListener("click", () => preferences?.close());
  refresh();
  scope.addEventListener("udt3:telemetry", event => { collector.accept(event.detail); });
  document.addEventListener("visibilitychange", () => { if (document.visibilityState === "hidden") void collector.flush({ keepalive: true }); });
  scope.addEventListener("pagehide", () => { void collector.flush({ keepalive: true }); });
})(globalThis);
