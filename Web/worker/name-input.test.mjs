import test from "node:test";
import assert from "node:assert/strict";
import vm from "node:vm";
import { readFile } from "node:fs/promises";

const source = await readFile(new URL("../web-host/name-input.js", import.meta.url), "utf8");
class Target {
  listeners = new Map();
  addEventListener(name, handler) {
    if (!this.listeners.has(name)) this.listeners.set(name, new Set());
    this.listeners.get(name).add(handler);
  }
  removeEventListener(name, handler) { this.listeners.get(name)?.delete(handler); }
  event(type, values = {}) {
    const event = { type, stopped: false, defaultPrevented: false,
      stopPropagation() { this.stopped = true; }, preventDefault() { this.defaultPrevented = true; }, ...values };
    for (const callback of this.listeners.get(type) || []) callback(event);
    return event;
  }
}
function fixture({ connected = true } = {}) {
  const timers = new Map(), calls = [], observers = [], network = [], storage = [], logs = [];
  let nextTimer = 0, now = 1000;
  const document = new Target();
  document.activeElement = null;
  class Element extends Target {
    style = {}; attributes = {}; children = []; dataset = {}; selectionStart = 0; selectionEnd = 0;
    valueWrites = 0; storedValue = "";
    rect = { left: 0, top: 0, width: 1280, height: 720 };
    get value() { return this.storedValue; }
    set value(value) { this.storedValue = value; this.valueWrites++; }
    setAttribute(key, value) { this.attributes[key] = value; }
    appendChild(element) { element.parent = this; this.children.push(element); }
    remove() { this.parent.children = this.parent.children.filter(item => item !== this); }
    getBoundingClientRect() { return this.rect; }
    setSelectionRange(start, end) { this.selectionStart = start; this.selectionEnd = end; }
    focus() {
      if (document.activeElement === this) return;
      document.activeElement?.blur(); document.activeElement = this; this.event("focus");
    }
    blur() {
      if (document.activeElement !== this) return;
      document.activeElement = null; this.event("blur");
    }
  }
  const stage = new Element(), canvas = new Element(), window = new Target();
  document.getElementById = id => id === "game-stage" ? stage : id === "unity-canvas" ? canvas : null;
  document.createElement = tag => { assert.equal(tag, "input"); return new Element(); };
  window.visualViewport = new Target();
  window.setTimeout = (fn, delay) => { const id = ++nextTimer; timers.set(id, { fn, delay }); return id; };
  window.clearTimeout = id => timers.delete(id);
  window.ResizeObserver = class {
    constructor(fn) { this.fn = fn; this.targets = []; this.disconnected = false; observers.push(this); }
    observe(item) { this.targets.push(item); }
    disconnect() { this.disconnected = true; }
  };
  const instance = { SendMessage(target, method, text) { calls.push({ target, method, payload: JSON.parse(text) }); } };
  if (connected) window.udt3UnityInstance = instance;
  const sandbox = vm.createContext({ window, document, Date: { now: () => now },
    fetch: (...args) => network.push(args), localStorage: { setItem: (...args) => storage.push(args) },
    console: { log: (...args) => logs.push(args), debug: (...args) => logs.push(args), error: (...args) => logs.push(args) } });
  vm.runInContext(source, sandbox);
  return { api: window.UDT3NameInput, window, document, stage, canvas, instance, calls, timers, observers, network, storage, logs,
    field: () => stage.children[0], time: value => { now = value; },
    retry() { const jobs = [...timers.values()]; timers.clear(); for (const item of jobs) item.fn(); } };
}
function config(extra = {}) {
  return { target: "UDT3WebNameInput", requestId: "request-1", value: "", placeholder: "이름", maxLength: 20,
    rect: { x: 0.25, y: 0.3, width: 0.3, height: 0.08 }, fontSize: 24 / 720, color: "#192A51", ...extra };
}
const applied = item => item.calls.filter(call => call.method === "ApplyName");
const focus = item => item.calls.filter(call => call.method === "SetFocus");

test("native field occupies the existing canvas name rectangle without auto focus or submit", () => {
  const item = fixture(); assert.equal(item.api.show(config()), true);
  const field = item.field();
  assert.equal(field.type, "text"); assert.equal(field.inputMode, "text"); assert.equal(field.maxLength, 20);
  assert.equal(field.style.left, "320px"); assert.equal(field.style.top, "216px");
  assert.equal(field.style.width, "384px"); assert.equal(field.style.height, "57.6px");
  assert.equal(field.style.fontSize, "24px"); assert.equal(item.document.activeElement, null);
  assert.equal(item.calls.length, 0); assert.equal(item.observers[0].targets.length, 2);
});

test("Korean composition is withheld until complete and sends one complete value", () => {
  const item = fixture(); item.api.show(config()); const field = item.field(); field.focus();
  field.event("compositionstart"); field.value = "ㅎ"; field.event("input", { isComposing: true });
  field.value = "하"; field.event("input", { isComposing: true });
  assert.equal(applied(item).length, 0);
  field.value = "하늘"; field.event("compositionend"); field.event("input", { isComposing: false });
  assert.deepEqual(applied(item).map(call => call.payload.value), ["하늘"]);
  assert.equal(focus(item)[0].payload.focused, true);
});

test("IME Enter and keycode229 preserve composition; regular Enter never advances or blurs", () => {
  const item = fixture(); item.api.show(config()); const field = item.field(); field.focus();
  field.event("compositionstart"); field.value = "한";
  const composing = field.event("keydown", { key: "Enter", isComposing: true, keyCode: 13 });
  assert.equal(composing.stopped, true); assert.equal(composing.defaultPrevented, false);
  const legacy = field.event("keydown", { key: "Enter", keyCode: 229 });
  assert.equal(legacy.defaultPrevented, false); assert.equal(applied(item).length, 0);
  field.event("compositionend");
  const immediate = field.event("keydown", { key: "Enter", keyCode: 13 });
  assert.equal(immediate.defaultPrevented, true); assert.equal(item.document.activeElement, field);
  item.time(1200); const ordinary = field.event("keydown", { key: "Enter", keyCode: 13 });
  assert.equal(ordinary.defaultPrevented, true); assert.equal(item.document.activeElement, field);
  assert.equal(applied(item).length, 1);
});

test("blur commits the full browser value before returning keyboard focus to Unity", () => {
  const item = fixture(); item.api.show(config()); const field = item.field(); field.focus();
  field.event("compositionstart"); field.value = "봄날"; field.blur();
  assert.deepEqual(item.calls.slice(-2).map(call => [call.method, call.payload.value ?? call.payload.focused]),
    [["ApplyName", "봄날"], ["SetFocus", false]]);
});

test("unchanged Unity echoes preserve caret; a stale echo during composition cannot replace the user's result", () => {
  const item = fixture(); item.api.show(config({ value: "가나다" })); const field = item.field();
  field.focus(); field.setSelectionRange(1, 2); const writes = field.valueWrites;
  item.api.update(config({ value: "가나다" }));
  assert.equal(field.valueWrites, writes); assert.equal(field.selectionStart, 1); assert.equal(field.selectionEnd, 2);
  field.event("compositionstart"); field.value = "가나달";
  item.api.update(config({ value: "가나다" })); assert.equal(field.value, "가나달");
  field.event("compositionend"); assert.equal(applied(item).at(-1).payload.value, "가나달");
});

test("latest value and focus are retried when the Unity instance is assigned later", () => {
  const item = fixture({ connected: false }); item.api.show(config()); const field = item.field(); field.focus();
  field.value = "가"; field.event("input"); field.value = "가람"; field.event("input"); field.blur();
  assert.equal(item.timers.size, 1); assert.equal(item.calls.length, 0);
  item.window.udt3UnityInstance = item.instance; item.retry();
  assert.deepEqual(applied(item).map(call => call.payload.value), ["가람"]);
  assert.deepEqual(focus(item).map(call => call.payload.focused), [false]); assert.equal(item.timers.size, 0);
});

test("scene hide clears the name, observer, focus and queued retries; stale requests do not close a new field", () => {
  const item = fixture({ connected: false }); item.api.show(config()); const old = item.field(); old.focus();
  old.value = "지워질 이름"; old.event("input"); const observer = item.observers[0];
  assert.equal(item.api.hide("request-1"), true); assert.equal(old.value, "");
  assert.equal(item.document.activeElement, null); assert.equal(item.timers.size, 0); assert.equal(observer.disconnected, true);
  assert.equal(item.stage.children.length, 0);
  item.api.show(config({ requestId: "request-2", value: "새 이름" }));
  assert.equal(item.api.hide("request-1"), false); assert.equal(item.field().value, "새 이름");
  old.event("focus"); old.event("compositionstart"); item.window.udt3UnityInstance = item.instance; item.retry();
  assert.equal(item.calls.length, 0); item.field().value = "새봄"; item.field().event("input");
  assert.equal(applied(item).at(-1).payload.requestId, "request-2");
});

test("resize, fullscreen and visual viewport changes preserve normalized canvas placement", () => {
  const item = fixture(); item.api.show(config()); const field = item.field();
  item.canvas.rect = { left: 50, top: 70, width: 640, height: 360 };
  item.stage.rect = { left: 40, top: 60, width: 640, height: 360 };
  item.window.event("resize");
  assert.equal(field.style.left, "170px"); assert.equal(field.style.top, "118px"); assert.equal(field.style.fontSize, "12px");
  item.canvas.rect.width = 800; item.document.event("fullscreenchange"); assert.equal(field.style.width, "240px");
  item.canvas.rect.height = 450; item.window.visualViewport.event("resize"); assert.equal(field.style.fontSize, "15px");
  item.api.hide(); assert.equal(item.window.listeners.get("resize").size, 0);
});

test("typing, pointer interaction and Escape do not leak game keyboard events or submit actions", () => {
  const item = fixture(); item.api.show(config()); const field = item.field(); field.focus();
  for (const type of ["pointerdown", "pointerup", "click", "keyup", "keypress", "beforeinput"])
    assert.equal(field.event(type).stopped, true);
  field.value = "한별"; field.event("input");
  assert.equal(field.event("keydown", { key: "Escape", keyCode: 27 }).defaultPrevented, true);
  assert.equal(item.document.activeElement, null); assert.equal(field.value, "한별");
  assert(item.calls.every(call => ["ApplyName", "SetFocus"].includes(call.method)));
});

test("name remains local to DOM value and direct Unity messages; lifecycle cleanup leaves no name residue", () => {
  const item = fixture(); item.api.show(config({ value: "검수용이름" })); const field = item.field();
  assert(!JSON.stringify(field.attributes).includes("검수용이름")); assert.deepEqual(field.dataset, {});
  field.value = "한글닉네임"; field.event("input");
  assert.equal(item.network.length, 0); assert.equal(item.storage.length, 0); assert.equal(item.logs.length, 0);
  item.window.event("udt3:quit-request"); assert.equal(field.value, ""); assert.equal(item.stage.children.length, 0);
});

test("invalid and stale configuration is ignored without creating an unrelated Unity receiver", () => {
  const item = fixture(); assert.equal(item.api.show(config({ target: "OtherObject" })), false);
  assert.equal(item.api.show(config({ rect: { x: 0, y: 0, width: 0, height: 1 } })), false);
  item.api.show(config()); assert.equal(item.api.update(config({ requestId: "stale", value: "stale" })), false);
  assert.equal(item.field().value, ""); assert.equal(item.stage.children.length, 1);
});
