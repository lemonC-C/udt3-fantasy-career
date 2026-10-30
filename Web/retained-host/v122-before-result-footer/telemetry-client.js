(function (scope) {
  "use strict";
  const KEY = "udt3_optional_statistics_v1";
  const CONSENT_VERSION = "2026-10-27";
  const BUILDS = new Set(["v121", "v122"]);
  const blank = () => ({ consent: false, visitorId: null, session: null, runs: {}, pending: {}, deletionPending: false });
  function createCollector(options) {
    const storage = options.storage;
    const request = options.fetch;
    const uuid = options.uuid;
    const notify = options.onStatus || (() => {});
    const setTimer = options.setTimer || setTimeout;
    const clearTimer = options.clearTimer || clearTimeout;
    let state;
    try { state = JSON.parse(storage.getItem(KEY) || "null"); } catch { state = null; }
    if (!state || typeof state.consent !== "boolean" || !state.runs || !state.pending) state = blank();
    let allowed = false, timer = null, connecting = null, flushing = null, generation = 0;
    const permit = (value) => { allowed = value; options.onAllowed?.(value); };
    const persist = () => { try { storage.setItem(KEY, JSON.stringify(state)); } catch { notify("통계 설정을 이 브라우저에 저장하지 못했습니다."); } };
    const status = () => ({ consent: state.consent, connected: allowed, deletionPending: state.deletionPending });
    const cancelTimer = () => { if (timer !== null) clearTimer(timer); timer = null; };
    function schedule(delay = 800) {
      cancelTimer();
      if (state.consent && Object.keys(state.pending).length) timer = setTimer(() => { timer = null; void flush(); }, delay);
    }
    async function connect() {
      if (!state.consent || state.deletionPending) return false;
      if (state.session?.sessionId && state.session?.token) { permit(true); return true; }
      if (connecting) return connecting;
      const current = generation;
      connecting = Promise.resolve().then(async () => {
        try {
          state.visitorId ||= uuid(); persist();
          const response = await request("/api/telemetry/session", {
            method: "POST", headers: { "Content-Type": "application/json" }, credentials: "same-origin",
            body: JSON.stringify({ consent: true, consentVersion: CONSENT_VERSION, visitorId: state.visitorId }),
          });
          if (!response.ok) throw new Error("session");
          const session = await response.json();
          if (!session.sessionId || !session.token) throw new Error("session-shape");
          if (current !== generation || !state.consent) {
            // A consent change during connection must not leave a collecting session behind.
            try {
              const deleted = await request("/api/telemetry/session", { method: "DELETE", headers: { Authorization: "Bearer " + session.token }, credentials: "same-origin" });
              if (!deleted.ok && deleted.status !== 401 && deleted.status !== 404) throw new Error("delete-stale-session");
            } catch {
              state.session = { sessionId: session.sessionId, token: session.token };
              state.consent = false; state.deletionPending = true; persist();
              notify("통계 수집은 중단됐습니다. 연결 후 기록 삭제를 다시 시도해 주세요.");
            }
            return false;
          }
          state.session = { sessionId: session.sessionId, token: session.token };
          persist(); permit(true); notify("통계 참여 중"); return true;
        } catch {
          permit(false); notify("통계 연결을 기다리고 있습니다. 게임은 계속할 수 있습니다.");
          if (state.consent && !state.deletionPending) {
            cancelTimer(); timer = setTimer(() => { timer = null; void connect(); }, 10000);
          }
          return false;
        }
        finally { connecting = null; }
      });
      return connecting;
    }
    async function removeRecords() {
      permit(false); generation++; cancelTimer();
      state.consent = false; state.pending = {}; state.deletionPending = !!state.session; persist();
      if (!state.session) { state = blank(); persist(); notify("통계 미참여"); return true; }
      try {
        const response = await request("/api/telemetry/session", {
          method: "DELETE", headers: { Authorization: "Bearer " + state.session.token }, credentials: "same-origin", keepalive: true,
        });
        if (!response.ok && response.status !== 401 && response.status !== 404) throw new Error("delete");
        state = blank(); persist(); notify("통계 기록을 삭제했습니다."); return true;
      } catch { state.deletionPending = true; persist(); notify("통계 수집은 중단됐습니다. 연결 후 기록 삭제를 다시 시도해 주세요."); return false; }
    }
    async function setConsent(value) {
      if (!value) return removeRecords();
      if (state.deletionPending && !await removeRecords()) return false;
      state.consent = true; persist();
      if (connecting) await connecting;
      if (!state.consent || state.deletionPending) return false;
      return connect();
    }
    function accept(detail) {
      if (!allowed || !state.consent || !state.session) return false;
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
      if (!state.consent || !await connect()) return false;
      if (flushing) return flushing;
      if (Object.keys(state.pending).length === 0) return true;
      cancelTimer(); const current = generation;
      flushing = Promise.resolve().then(async () => {
        try {
          for (const [runId, payload] of Object.entries(state.pending)) {
            if (current !== generation || !state.consent) return false;
            const response = await request("/api/telemetry/events", {
              method: "POST", credentials: "same-origin", keepalive: settings.keepalive === true,
              headers: { "Content-Type": "application/json", Authorization: "Bearer " + state.session.token },
              body: JSON.stringify(payload),
            });
            if (!response.ok) throw new Error("events");
            if (current !== generation || !state.consent) return false;
            if (state.pending[runId]?.sequence === payload.sequence) delete state.pending[runId];
            persist();
          }
          notify("통계 참여 중"); return true;
        } catch { notify("통계 전송을 기다리고 있습니다. 게임은 계속할 수 있습니다."); return false; }
        finally { flushing = null; if (state.consent && Object.keys(state.pending).length) schedule(10000); }
      });
      return flushing;
    }
    return { status, setConsent, accept, flush, removeRecords,
      startRequested: () => state.consent ? connect() : Promise.resolve(false),
      stop: () => { permit(false); cancelTimer(); } };
  }
  scope.UDT3TelemetryFactory = createCollector;
  if (!scope.document) return;
  let storage;
  try { storage = scope.localStorage; } catch { storage = { getItem: () => null, setItem: () => {} }; }
  const checkbox = document.getElementById("statistics-consent");
  const preferences = document.getElementById("statistics-settings");
  const settingsCheckbox = document.getElementById("statistics-settings-consent");
  const statusText = document.getElementById("statistics-status");
  const collector = createCollector({ storage, fetch: scope.fetch.bind(scope), uuid: () => scope.crypto.randomUUID(),
    onAllowed: value => { scope.__udt3TelemetryAllowed = value; },
    onStatus: text => { if (statusText) statusText.textContent = text; } });
  scope.__udt3TelemetryAllowed = false;
  scope.UDT3Telemetry = collector;
  checkbox.checked = collector.status().consent;
  settingsCheckbox.checked = checkbox.checked;
  checkbox.addEventListener("change", () => { settingsCheckbox.checked = checkbox.checked; void collector.setConsent(checkbox.checked); });
  document.getElementById("statistics-settings-open").addEventListener("click", () => {
    settingsCheckbox.checked = collector.status().consent; preferences.showModal();
  });
  document.getElementById("statistics-settings-save").addEventListener("click", () => {
    checkbox.checked = settingsCheckbox.checked; void collector.setConsent(settingsCheckbox.checked); preferences.close();
  });
  document.getElementById("statistics-delete").addEventListener("click", () => {
    checkbox.checked = false; settingsCheckbox.checked = false; void collector.removeRecords();
  });
  document.getElementById("statistics-settings-close").addEventListener("click", () => preferences.close());
  scope.addEventListener("udt3:telemetry", event => { collector.accept(event.detail); });
  document.addEventListener("visibilitychange", () => { if (document.visibilityState === "hidden") void collector.flush({ keepalive: true }); });
  scope.addEventListener("pagehide", () => { void collector.flush({ keepalive: true }); });
})(globalThis);
