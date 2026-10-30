(() => {
  "use strict";

  const host = document.getElementById("game-host");
  const canvas = document.getElementById("unity-canvas");
  const overlay = document.getElementById("host-overlay");
  const title = document.getElementById("host-title");
  const eyebrow = document.getElementById("host-eyebrow");
  const message = document.getElementById("host-message");
  const note = document.getElementById("host-note");
  const loadingRegion = document.getElementById("loading-region");
  const progressBar = document.getElementById("loading-progress");
  const progressFill = document.getElementById("progress-fill");
  const progressPercent = document.getElementById("loading-percent");
  const downloadSize = document.getElementById("download-size");
  const actions = document.getElementById("host-actions");
  const primaryAction = document.getElementById("primary-action");
  const fullscreenAction = document.getElementById("fullscreen-action");
  const errorDetails = document.getElementById("error-details");
  const errorText = document.getElementById("error-text");

  let state = "preparing";
  let progress = 0;
  let audioContext;
  let preparationStarted = false;
  let preparationManifest;
  let bridgeReady = false;
  let bridgeFailure;
  let bridgeResolve;
  let bridgeReject;
  let gameEntered = false;

  const fullscreenAvailable = () =>
    typeof document.documentElement.requestFullscreen === "function" &&
    document.fullscreenEnabled !== false;

  fullscreenAction.hidden = !fullscreenAvailable();

  function setState(nextState) {
    state = nextState;
    host.dataset.state = nextState;
    host.setAttribute("aria-busy", String(nextState === "preparing"));
    overlay.hidden = nextState === "playing";
    canvas.tabIndex = nextState === "playing" ? 0 : -1;
    canvas.setAttribute("aria-hidden", String(nextState !== "playing"));
    if (nextState === "playing") canvas.focus({ preventScroll: true });
  }

  function setNote(text = "") {
    note.textContent = text;
    note.hidden = !text;
  }

  function setProgress(value) {
    if (!Number.isFinite(value)) return;
    progress = Math.max(progress, Math.min(1, Math.max(0, value)));
    const percent = Math.round(progress * 100);
    progressFill.style.width = `${percent}%`;
    progressPercent.textContent = `${percent}%`;
    progressBar.setAttribute("aria-valuenow", String(percent));
  }

  function errorDescription(error) {
    if (typeof error === "string") return error;
    return error?.message || "알 수 없는 오류가 발생했습니다.";
  }

  function showError(error, saveFailure = false, saveUnconfirmed = false) {
    const wasRunning = state === "playing";
    setState(saveFailure ? "save-error" : "error");
    eyebrow.textContent = "우당탕 원정대";
    title.textContent = saveUnconfirmed
      ? "저장 상태를 확인하지 못했습니다"
      : saveFailure
        ? "진행 상황을 저장하지 못했습니다"
        : wasRunning
          ? "게임 실행 중 문제가 발생했습니다"
          : "게임을 불러오지 못했습니다";
    message.textContent = saveFailure
      ? "저장 완료가 확인되지 않았습니다. 게임 화면으로 돌아갈 수 있습니다."
      : "잠시 후 다시 시도해 주세요.";
    loadingRegion.hidden = true;
    setNote();
    errorText.textContent = errorDescription(error);
    errorDetails.hidden = false;
    errorDetails.open = false;
    actions.hidden = false;
    primaryAction.textContent = saveFailure && window.udt3UnityInstance
      ? "게임으로 돌아가기"
      : "다시 시도";
    primaryAction.disabled = false;
    fullscreenAction.hidden = true;
    title.focus({ preventScroll: true });
  }

  function unlockAudio() {
    // This is an attempt during a real click, not a claim that Unity audio is ready.
    try {
      const AudioContext = window.AudioContext || window.webkitAudioContext;
      if (!AudioContext) return;
      if (!audioContext || audioContext.state === "closed") audioContext = new AudioContext();
      const resumed = audioContext.resume();
      if (resumed?.catch) resumed.catch(() => {});
      const source = audioContext.createBufferSource();
      source.buffer = audioContext.createBuffer(1, 1, audioContext.sampleRate);
      source.connect(audioContext.destination);
      source.start();
      source.onended = () => source.disconnect();
    } catch (error) {
      console.debug("첫 클릭의 오디오 준비 시도를 완료하지 못했습니다.", error);
    }
  }

  async function enterFullscreen() {
    if (document.fullscreenElement || !fullscreenAvailable()) return;
    try {
      await document.documentElement.requestFullscreen();
    } catch (error) {
      setNote("전체화면을 열지 못해 일반 화면으로 시작합니다.");
      console.debug("전체화면 요청을 완료하지 못했습니다.", error);
    }
  }

  function withTimeout(promise, milliseconds, explanation) {
    let timer;
    const deadline = new Promise((_, reject) => {
      timer = window.setTimeout(() => reject(new Error(explanation)), milliseconds);
    });
    return Promise.race([promise, deadline]).finally(() => window.clearTimeout(timer));
  }

  async function loadManifest() {
    const manifestUrl = new URL("./build-manifest.json", window.location.href);
    const response = await withTimeout(
      fetch(manifestUrl, { cache: "no-store" }),
      30000,
      "게임 파일 목록을 불러오는 시간이 초과되었습니다.",
    );
    if (!response.ok) throw new Error(`게임 파일 목록을 불러오지 못했습니다. (HTTP ${response.status})`);
    let manifest;
    try {
      manifest = await response.json();
    } catch {
      throw new Error("게임 파일 목록을 읽을 수 없습니다.");
    }
    const config = manifest?.config;
    if (
      !manifest ||
      !["string", "number"].includes(typeof manifest.version) ||
      !String(manifest.version).trim() ||
      typeof manifest.loaderUrl !== "string" ||
      !manifest.loaderUrl.trim() ||
      !config ||
      typeof config !== "object" ||
      Array.isArray(config) ||
      typeof manifest.requiresServiceWorker !== "boolean" ||
      !Number.isFinite(manifest.totalBytes) ||
      manifest.totalBytes < 0
    ) {
      throw new Error("게임 파일 정보가 올바르지 않습니다.");
    }
    for (const key of ["dataUrl", "frameworkUrl", "codeUrl", "companyName", "productName", "productVersion"]) {
      if (typeof config[key] !== "string" || !config[key].trim()) {
        throw new Error(`게임 파일 정보에 필요한 항목이 없습니다. (${key})`);
      }
    }
    if (manifest.startupReadiness != null && manifest.startupReadiness !== "unity-message") {
      throw new Error("시작 화면의 준비 정보가 올바르지 않습니다.");
    }
    if (manifest.startupReadiness === "unity-message" &&
        (!Number.isFinite(manifest.startupBytes) || manifest.startupBytes <= 0 || manifest.startupBytes > manifest.totalBytes)) {
      throw new Error("시작 화면의 자료 정보가 올바르지 않습니다.");
    }
    const assetBase = response.url || manifestUrl.href;
    const resolvedConfig = { ...config };
    for (const key of ["dataUrl", "frameworkUrl", "codeUrl"]) {
      resolvedConfig[key] = new URL(config[key], assetBase).href;
    }
    return {
      ...manifest,
      loaderUrl: new URL(manifest.loaderUrl, assetBase).href,
      config: resolvedConfig,
    };
  }

  function readWorkerVersion(controller, timeoutMilliseconds) {
    return new Promise((resolve, reject) => {
      if (typeof window.MessageChannel !== "function" || typeof controller.postMessage !== "function") {
        reject(new Error("서비스 워커 버전 확인에 필요한 메시지 기능을 사용할 수 없습니다."));
        return;
      }
      const channel = new window.MessageChannel();
      let timer;
      let settled = false;
      const finish = (error, version) => {
        if (settled) return;
        settled = true;
        window.clearTimeout(timer);
        channel.port1.onmessage = null;
        channel.port1.onmessageerror = null;
        for (const port of [channel.port1, channel.port2]) {
          try {
            port.close();
          } catch {
            // A transferred port may already be detached from this page.
          }
        }
        if (error) reject(error);
        else resolve(version);
      };
      channel.port1.onmessage = (event) => {
        const version = event.data?.version;
        if (!["string", "number"].includes(typeof version) || !String(version).trim()) {
          finish(new Error("서비스 워커의 버전 응답이 올바르지 않습니다."));
          return;
        }
        finish(null, String(version));
      };
      channel.port1.onmessageerror = () => finish(new Error("서비스 워커의 버전 응답을 읽을 수 없습니다."));
      timer = window.setTimeout(() => {
        finish(new Error("서비스 워커의 버전 확인 응답 시간이 초과되었습니다."));
      }, timeoutMilliseconds);
      try {
        channel.port1.start();
        controller.postMessage({ type: "UDT3_VERSION" }, [channel.port2]);
      } catch (error) {
        finish(new Error(`서비스 워커에 버전 확인 메시지를 보내지 못했습니다. ${errorDescription(error)}`));
      }
    });
  }

  function waitForWorkerChange(workers, observedController, milliseconds) {
    return new Promise((resolve) => {
      let timer;
      const finish = () => {
        workers.removeEventListener("controllerchange", finish);
        window.clearTimeout(timer);
        resolve();
      };
      workers.addEventListener("controllerchange", finish);
      timer = window.setTimeout(finish, milliseconds);
      if (workers.controller !== observedController) finish();
    });
  }

  async function waitForController(scriptUrl, expectedVersion, deadline) {
    const workers = navigator.serviceWorker;
    let lastVersion;
    while (Date.now() < deadline) {
      const controller = workers.controller;
      if (controller?.scriptURL === scriptUrl) {
        try {
          const version = await readWorkerVersion(controller, Math.min(2000, deadline - Date.now()));
          if (workers.controller !== controller) continue;
          lastVersion = version;
          if (Date.now() >= deadline) break;
          if (version === String(expectedVersion)) return;
        } catch (error) {
          if (workers.controller !== controller && Date.now() < deadline) continue;
          throw error;
        }
      }
      const remaining = deadline - Date.now();
      if (remaining > 0) await waitForWorkerChange(workers, controller, Math.min(250, remaining));
    }
    throw new Error(`필요한 버전의 서비스 워커를 45초 안에 확인하지 못했습니다. (필요: ${expectedVersion}, 확인: ${lastVersion ?? "없음"})`);
  }

  async function prepareServiceWorker(expectedVersion) {
    if (!window.isSecureContext || !("serviceWorker" in navigator)) {
      throw new Error("게임 실행에 필요한 서비스 워커를 이 브라우저에서 사용할 수 없습니다.");
    }
    const scriptUrl = new URL("./game-sw.js", window.location.href).href;
    const deadline = Date.now() + 45000;
    const timeRemaining = () => {
      const remaining = deadline - Date.now();
      if (remaining <= 0) throw new Error("서비스 워커 준비 시간이 45초를 초과했습니다.");
      return remaining;
    };
    try {
      await withTimeout(
        navigator.serviceWorker.register(scriptUrl, { scope: "./", updateViaCache: "none" }),
        timeRemaining(),
        "서비스 워커 등록 시간이 초과되었습니다.",
      );
      await withTimeout(
        navigator.serviceWorker.ready,
        timeRemaining(),
        "서비스 워커의 실행 준비 시간이 초과되었습니다.",
      );
      await waitForController(scriptUrl, expectedVersion, deadline);
    } catch (error) {
      throw new Error(`게임 실행에 필요한 서비스 워커를 준비하지 못했습니다. ${errorDescription(error)}`);
    }
  }

  function loadUnityLoader(url) {
    return withTimeout(new Promise((resolve, reject) => {
      const script = document.createElement("script");
      script.src = url;
      script.async = true;
      script.onload = () => {
        if (typeof window.createUnityInstance !== "function") {
          reject(new Error("게임 실행 함수를 찾을 수 없습니다."));
          return;
        }
        resolve();
      };
      script.onerror = () => reject(new Error("게임 실행 파일을 불러오지 못했습니다."));
      document.head.appendChild(script);
    }), 60000, "게임 실행 파일을 불러오는 시간이 초과되었습니다.");
  }

  function expectsPreparationMessage() {
    return preparationManifest?.startupReadiness === "unity-message";
  }

  function waitForPreparationMessage() {
    if (bridgeFailure) return Promise.reject(bridgeFailure);
    if (bridgeReady) return Promise.resolve();
    return withTimeout(new Promise((resolve, reject) => {
      bridgeResolve = resolve;
      bridgeReject = reject;
    }), 300000, "시작 화면을 준비하는 시간이 초과되었습니다.");
  }

  // Unity may finish its startup media before createUnityInstance resolves.
  // Latch the signal, but never expose Start until both conditions are true.
  window.addEventListener("udt3:prepared", (event) => {
    if (event.detail?.ready !== true) return;
    bridgeReady = true;
    bridgeResolve?.();
  });

  window.addEventListener("udt3:preparation-progress", (event) => {
    if (state !== "preparing" || !expectsPreparationMessage()) return;
    const detail = event.detail;
    if (Number.isFinite(detail?.progress)) setProgress(Math.min(0.99, 0.8 + Math.max(0, detail.progress) * 0.2));
    if (typeof detail?.message === "string" && detail.message.trim()) message.textContent = detail.message.slice(0, 100);
  });

  window.addEventListener("udt3:preparation-error", (event) => {
    if (state !== "preparing") return;
    bridgeFailure = new Error(event.detail?.message || "시작 화면을 준비하지 못했습니다.");
    if (bridgeReject) bridgeReject(bridgeFailure);
    else showError(bridgeFailure);
  });

  async function prepareGame() {
    if (preparationStarted) return;
    preparationStarted = true;
    setState("preparing");
    message.textContent = "시작을 준비하고 있어요.";
    primaryAction.disabled = fullscreenAction.disabled = true;
    primaryAction.textContent = "준비 중";
    actions.hidden = false;
    loadingRegion.hidden = false;
    errorDetails.hidden = true;
    setNote();
    setProgress(0);
    try {
      const manifest = await loadManifest();
      preparationManifest = manifest;
      const initialBytes = Number.isFinite(manifest.startupBytes) && manifest.startupBytes > 0
        ? manifest.startupBytes : manifest.totalBytes;
      if (initialBytes > 0) {
        const megabytes = initialBytes / (1024 * 1024);
        downloadSize.textContent = `시작 자료 ${megabytes < 10 ? megabytes.toFixed(1) : Math.round(megabytes)} MB`;
      }
      if (manifest.requiresServiceWorker) {
        await prepareServiceWorker(manifest.version);
      }
      await loadUnityLoader(manifest.loaderUrl);
      const instance = await withTimeout(window.createUnityInstance(canvas, {
        ...manifest.config,
        autoSyncPersistentDataPath: true,
        // The packager includes the content hash in every Unity file URL.
        cacheControl: (url) => {
          const pathname = new URL(url, window.location.href).pathname;
          return /\/unity\/(?:Build|media)\/[a-f0-9]{24}\//.test(pathname) ? "immutable" : "no-store";
        },
      }, (value) => setProgress(expectsPreparationMessage() ? value * 0.8 : value)),
      300000, "게임 실행을 준비하는 시간이 초과되었습니다.");
      window.udt3UnityInstance = instance;
      if (state !== "preparing") return;
      if (expectsPreparationMessage()) {
        message.textContent = "시작 화면을 준비하고 있어요.";
        await waitForPreparationMessage();
      }
      if (state !== "preparing") return;
      setProgress(1);
      setState("ready");
      message.textContent = "준비가 끝났습니다. 시작해 주세요.";
      loadingRegion.hidden = true;
      primaryAction.textContent = "시작하기";
      primaryAction.disabled = fullscreenAction.disabled = false;
    } catch (error) {
      showError(error);
    } finally {
      bridgeResolve = bridgeReject = null;
    }
  }

  function startGame(fullscreen = false) {
    if (state !== "ready" || !window.udt3UnityInstance) return;
    unlockAudio();
    // Fullscreen and audio must still be requested inside the real user click.
    if (fullscreen) void enterFullscreen();
    try {
      if (expectsPreparationMessage()) {
        window.udt3UnityInstance.SendMessage("UDT3 Web Preparation", "BeginPlaying");
      }
      if (state !== "ready") return;
      gameEntered = true;
      void window.UDT3Telemetry?.startRequested();
      setState("playing");
    } catch (error) {
      showError(error);
    }
  }

  primaryAction.addEventListener("click", () => {
    if (state === "ready") {
      startGame();
    } else if (state === "preparing") {
      return;
    } else if (state === "save-error" && window.udt3UnityInstance) {
      unlockAudio();
      setState("playing");
    } else if (state === "error" || state === "complete" || state === "save-error") {
      // Reloading does not clear IndexedDB, localStorage, or Unity save data.
      window.location.reload();
    }
  });

  fullscreenAction.addEventListener("click", () => {
    if (state === "ready") {
      startGame(true);
    } else if (state === "complete" && document.fullscreenElement) {
      const exiting = document.exitFullscreen();
      if (exiting?.catch) exiting.catch((error) => console.debug("전체화면 종료 요청 실패", error));
    }
  });

  document.addEventListener("fullscreenchange", () => {
    if (state === "complete") fullscreenAction.hidden = !document.fullscreenElement;
  });

  canvas.addEventListener("pointerdown", () => {
    if (state === "playing") canvas.focus({ preventScroll: true });
  });

  window.addEventListener("udt3:demo-complete", (event) => {
    if (!gameEntered) return;
    if (event.detail?.saved !== true) {
      showError("데모 종료 신호에 저장 완료 확인이 없습니다.", true, true);
      return;
    }
    document.getElementById("udt3-demo-save-status")?.remove();
    setState("complete");
    eyebrow.textContent = "우당탕 원정대";
    title.textContent = "데모가 끝났습니다";
    message.textContent = "진행 상황을 저장했습니다.";
    setNote("다시 불러와도 저장 데이터는 지우지 않습니다.");
    loadingRegion.hidden = true;
    errorDetails.hidden = true;
    actions.hidden = false;
    primaryAction.textContent = "다시 시작";
    fullscreenAction.textContent = "전체화면 나가기";
    fullscreenAction.hidden = !document.fullscreenElement;
    title.focus({ preventScroll: true });
  });

  window.addEventListener("udt3:save-error", (event) => {
    if (!gameEntered) return;
    const detail = event.detail;
    showError(typeof detail === "string" ? detail : detail?.message || detail?.error || "저장 중 오류가 발생했습니다.", true);
  });

  window.addEventListener("udt3:quit-request", async (event) => {
    if (!gameEntered) return;
    if (event.detail?.saved !== true) { showError("저장 완료를 확인하지 못했습니다.", true, true); return; }
    try {
      void window.UDT3Telemetry?.flush({ keepalive: true });
      if (window.udt3UnityInstance) await window.udt3UnityInstance.Quit();
      window.udt3UnityInstance = null;
      window.location.reload();
    } catch (error) { showError(error, true); }
  });

  window.addEventListener("error", (event) => {
    if ((state === "playing" || state === "preparing") && (event.error || event.message)) {
      bridgeReject?.(event.error || new Error(event.message));
      showError(event.error || event.message);
    }
  });

  window.addEventListener("unhandledrejection", (event) => {
    if (state === "playing" || state === "preparing") {
      bridgeReject?.(event.reason);
      showError(event.reason);
    }
  });

  // The light HTML title is already visible. Preparing Unity does not start a
  // play session, request statistics participation, or grant audio activation.
  void prepareGame();
})();
