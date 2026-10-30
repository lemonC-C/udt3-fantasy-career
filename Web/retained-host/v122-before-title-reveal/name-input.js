(() => {
  "use strict";

  // Names stay in this DOM field and the running Unity instance. They are never
  // added to telemetry, storage, URLs, attributes, or diagnostic messages.
  const stage = document.getElementById("game-stage");
  const canvas = document.getElementById("unity-canvas");
  if (!stage || !canvas) return;

  let active = null;
  let input = null;
  let observer = null;
  let retryTimer = null;
  let composing = false;
  let compositionEndedAt = -Infinity;
  let pendingValue = null;
  let pendingFocus = null;
  let lastValue = "";
  let lastFocus = false;
  const sameRequest = id => active && String(id) === String(active.requestId);
  const stop = event => event.stopPropagation();

  function scheduleRetry() {
    if (retryTimer !== null || !active) return;
    retryTimer = window.setTimeout(() => {
      retryTimer = null;
      flush();
    }, 100);
  }

  function flush() {
    if (!active || (!pendingValue && !pendingFocus)) return;
    const unity = window.udt3UnityInstance;
    if (!unity || typeof unity.SendMessage !== "function") { scheduleRetry(); return; }
    const request = active;
    try {
      // Apply the completed value before restoring Unity keyboard focus.
      for (const method of ["ApplyName", "SetFocus"]) {
        const payload = method === "ApplyName" ? pendingValue : pendingFocus;
        if (!payload) continue;
        unity.SendMessage(request.target, method, JSON.stringify(payload));
        if (active !== request) return;
        if (method === "ApplyName" && pendingValue === payload) {
          pendingValue = null;
          lastValue = payload.value;
        } else if (method === "SetFocus" && pendingFocus === payload) {
          pendingFocus = null;
          lastFocus = payload.focused;
        }
      }
    } catch (_) {
      // A scene/instance may be changing. Keep only the latest pending values.
      scheduleRetry();
    }
  }

  function sendValue() {
    if (!active || !input || composing) return;
    const value = input.value;
    if (value === (pendingValue ? pendingValue.value : lastValue)) return;
    pendingValue = { requestId: active.requestId, value };
    flush();
  }

  function sendFocus(focused) {
    if (!active) return;
    if (focused === (pendingFocus ? pendingFocus.focused : lastFocus)) return;
    pendingFocus = { requestId: active.requestId, focused };
    flush();
  }

  function place() {
    if (!active || !input) return;
    const bounds = active.rect;
    const area = canvas.getBoundingClientRect();
    const container = stage.getBoundingClientRect();
    input.style.left = `${area.left - container.left + bounds.x * area.width}px`;
    input.style.top = `${area.top - container.top + bounds.y * area.height}px`;
    input.style.width = `${bounds.width * area.width}px`;
    input.style.height = `${bounds.height * area.height}px`;
    input.style.fontSize = `${active.fontSize * area.height}px`;
    input.style.visibility = area.width > 0 && area.height > 0 ? "visible" : "hidden";
  }

  function validConfig(config) {
    return config && config.target === "UDT3WebNameInput" &&
      ["string", "number"].includes(typeof config.requestId) &&
      String(config.requestId).length > 0 && config.rect &&
      ["x", "y", "width", "height"].every(key => Number.isFinite(config.rect[key])) &&
      config.rect.width > 0 && config.rect.height > 0;
  }

  function update(config) {
    if (!validConfig(config) || !sameRequest(config.requestId)) return false;
    active.rect = { ...config.rect };
    if (Number.isFinite(config.fontSize) && config.fontSize > 0) active.fontSize = config.fontSize;
    if (/^#[a-fA-F0-9]{6}$/.test(config.color || "")) input.style.color = config.color;
    if (typeof config.placeholder === "string") input.placeholder = config.placeholder;
    if (Number.isInteger(config.maxLength) && config.maxLength > 0) input.maxLength = config.maxLength;
    // Unity can echo a value while the IME owns unfinished text. The user's
    // composition wins; applying that echo later would undo the committed name.
    if (!composing && typeof config.value === "string" && input.value !== config.value) {
      const focused = document.activeElement === input;
      const start = input.selectionStart, end = input.selectionEnd;
      input.value = config.value;
      pendingValue = null;
      lastValue = input.value;
      if (focused && start !== null && end !== null)
        input.setSelectionRange(Math.min(start, input.value.length), Math.min(end, input.value.length));
    }
    place();
    flush();
    return true;
  }

  function hide(requestId) {
    if (!active || (requestId !== undefined && requestId !== null && !sameRequest(requestId))) return false;
    // Scene exit discards unfinished composition; C# also restores its saved
    // keyboard-capture flag when this field's owner is disabled/destroyed.
    pendingValue = null;
    pendingFocus = null;
    if (lastFocus) {
      pendingFocus = { requestId: active.requestId, focused: false };
      flush();
    }
    active = null;
    if (retryTimer !== null) window.clearTimeout(retryTimer);
    retryTimer = null;
    observer?.disconnect();
    observer = null;
    window.removeEventListener("resize", place);
    document.removeEventListener("fullscreenchange", place);
    window.visualViewport?.removeEventListener("resize", place);
    if (input) {
      input.value = "";
      input.blur();
      input.remove();
    }
    input = null;
    composing = false;
    compositionEndedAt = -Infinity;
    pendingValue = null;
    pendingFocus = null;
    lastValue = "";
    lastFocus = false;
    return true;
  }

  function show(config) {
    if (!validConfig(config)) return false;
    if (sameRequest(config.requestId)) return update(config);
    hide();
    active = { target: config.target, requestId: config.requestId, rect: { ...config.rect },
      fontSize: Number.isFinite(config.fontSize) && config.fontSize > 0 ? config.fontSize : 24 / 720 };
    input = document.createElement("input");
    input.id = "udt3-name-input";
    input.className = "unity-name-input";
    input.type = "text";
    input.inputMode = "text";
    input.autocomplete = "off";
    input.autocapitalize = "off";
    input.spellcheck = false;
    input.enterKeyHint = "done";
    input.setAttribute("autocorrect", "off");
    input.setAttribute("aria-label", "이름");
    input.maxLength = Number.isInteger(config.maxLength) && config.maxLength > 0 ? config.maxLength : 20;
    input.placeholder = typeof config.placeholder === "string" ? config.placeholder : "이름";
    input.value = typeof config.value === "string" ? config.value : "";
    input.style.color = /^#[a-fA-F0-9]{6}$/.test(config.color || "") ? config.color : "#192a51";
    lastValue = input.value;
    const field = input, request = active;
    const current = () => input === field && active === request;

    input.addEventListener("focus", event => { stop(event); if (current()) sendFocus(true); });
    input.addEventListener("blur", event => {
      stop(event);
      if (!current()) return;
      composing = false;
      sendValue();
      sendFocus(false);
    });
    input.addEventListener("compositionstart", event => { stop(event); if (current()) composing = true; });
    input.addEventListener("compositionupdate", stop);
    input.addEventListener("compositionend", event => {
      stop(event);
      if (!current()) return;
      composing = false;
      compositionEndedAt = Date.now();
      sendValue();
    });
    input.addEventListener("input", event => {
      stop(event);
      if (current() && !event.isComposing) sendValue();
    });
    input.addEventListener("keydown", event => {
      stop(event);
      if (!current()) return;
      const imeKey = composing || event.isComposing || event.keyCode === 229;
      if (event.key === "Enter") {
        // The first Enter belongs to the IME. Never submit or advance the game.
        if (!imeKey) {
          event.preventDefault();
          if (Date.now() - compositionEndedAt >= 80) sendValue();
        }
      } else if (event.key === "Escape" && !imeKey) {
        event.preventDefault();
        input.blur();
      }
    });
    for (const name of ["keyup", "keypress", "beforeinput", "pointerdown", "pointerup", "click", "dblclick", "contextmenu"])
      input.addEventListener(name, stop);
    stage.appendChild(input);
    if (typeof window.ResizeObserver === "function") {
      observer = new window.ResizeObserver(place);
      observer.observe(canvas);
      observer.observe(stage);
    }
    window.addEventListener("resize", place);
    document.addEventListener("fullscreenchange", place);
    window.visualViewport?.addEventListener("resize", place);
    place();
    return true;
  }

  window.UDT3NameInput = Object.freeze({ show, update, hide });
  for (const name of ["udt3:quit-request", "udt3:demo-complete", "pagehide"])
    window.addEventListener(name, () => hide());
})();
