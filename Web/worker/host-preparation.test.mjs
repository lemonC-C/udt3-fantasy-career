import test from "node:test";
import assert from "node:assert/strict";
import vm from "node:vm";
import { readFile } from "node:fs/promises";

const source = await readFile(new URL("../web-host/host.js", import.meta.url), "utf8");
const html = await readFile(new URL("../web-host/index.html", import.meta.url), "utf8");
const tick = async () => { for (let i = 0; i < 50; i++) await Promise.resolve(); };
const deferred = () => { let resolve, reject; const promise = new Promise((a, b) => { resolve = a; reject = b; }); return { promise, resolve, reject }; };
class Target {
  listeners = new Map();
  addEventListener(type, callback) {
    if (!this.listeners.has(type)) this.listeners.set(type, new Set());
    this.listeners.get(type).add(callback);
  }
  removeEventListener(type, callback) { this.listeners.get(type)?.delete(callback); }
  event(type, values = {}) {
    return [...(this.listeners.get(type) || [])].map(callback => callback({ type, ...values }));
  }
}
function manifest(extra = {}) {
  return { version: "progressive-test", loaderUrl: "unity/Build/" + "a".repeat(24) + "/game.loader.js",
    config: { dataUrl: "unity/data.unityweb", frameworkUrl: "unity/framework.js.unityweb", codeUrl: "unity/code.wasm.unityweb",
      companyName: "DefaultCompany", productName: "UDT3", productVersion: "0.1.4-demo.rc5.v122" },
    totalBytes: 174 * 1024 * 1024, startupBytes: 20 * 1024 * 1024, startupReadiness: "unity-message", requiresServiceWorker: false, ...extra };
}
function fixture(options = {}) {
  const document = new Target(), window = new Target(), nodes = new Map(), calls = [], network = [], timers = new Map();
  let nextTimer = 0, creates = 0, reloads = 0, starts = 0, quits = 0, fullscreen = 0, audio = 0, flushes = 0;
  class Element extends Target {
    style = {}; dataset = {}; attributes = {}; hidden = false; disabled = false; textContent = "";
    setAttribute(name, value) { this.attributes[name] = value; }
    focus() { document.activeElement = this; }
    remove() { this.removed = true; }
  }
  for (const id of ["game-host", "unity-canvas", "host-overlay", "host-title", "host-eyebrow", "host-message", "host-note", "loading-region", "loading-progress", "progress-fill", "loading-percent", "download-size", "host-actions", "primary-action", "fullscreen-action", "error-details", "error-text"]) nodes.set(id, new Element());
  nodes.get("host-title").textContent = "내 판타지 직업은?";
  nodes.get("host-eyebrow").textContent = "우당탕 원정대";
  document.getElementById = id => nodes.get(id);
  document.documentElement = options.fullscreen ? { requestFullscreen() { fullscreen++; return Promise.resolve(); } } : {};
  document.fullscreenEnabled = true;
  document.head = { appendChild(script) { calls.push({ type: "loader", src: script.src }); queueMicrotask(() => script.onload()); } };
  document.createElement = () => new Element();
  window.location = { href: "https://demo.invalid/", reload() { reloads++; } };
  window.setTimeout = (fn, delay) => { const id = ++nextTimer; timers.set(id, { fn, delay }); return id; };
  window.clearTimeout = id => timers.delete(id);
  window.UDT3Telemetry = { startRequested() { starts++; return Promise.resolve(false); }, flush() { flushes++; return Promise.resolve(false); } };
  window.AudioContext = class {
    state = "suspended"; sampleRate = 48000; destination = {};
    resume() { audio++; this.state = "running"; return Promise.resolve(); }
    createBuffer() { return {}; }
    createBufferSource() { return { connect() {}, start() {}, disconnect() {} }; }
  };
  const instance = { SendMessage(...args) { calls.push({ type: "message", args }); if (options.sendThrows) throw new Error("bridge missing"); }, Quit() { quits++; return Promise.resolve(); } };
  const instanceReady = deferred();
  window.createUnityInstance = (_canvas, config, progress) => {
    creates++; calls.push({ type: "create", config }); progress(0.25); progress(1);
    if (options.earlyReady) window.event("udt3:prepared", { detail: { ready: true } });
    return options.waitInstance ? instanceReady.promise : Promise.resolve(instance);
  };
  const sandbox = vm.createContext({ window, document, navigator: {}, URL, Date, console: { debug() {} },
    fetch: async (url, init) => {
      network.push({ url: String(url), init });
      if (options.fetchThrows) throw new Error("offline");
      return { ok: true, status: 200, url: "https://demo.invalid/build-manifest.json", json: async () => options.manifest || manifest() };
    } });
  vm.runInContext(source, sandbox);
  return { window, document, instance, instanceReady, nodes, calls, network, timers,
    state: () => nodes.get("game-host").dataset.state,
    click: (id = "primary-action") => nodes.get(id).event("click"),
    ready: () => window.event("udt3:prepared", { detail: { ready: true } }),
    counts: () => ({ creates, reloads, starts, quits, fullscreen, audio, flushes }),
    expire: delay => { for (const [id, timer] of [...timers]) if (timer.delay === delay) { timers.delete(id); timer.fn(); } } };
}

test("HTML shows the title immediately with Start disabled before script initialization", () => {
  assert.match(html, /data-state="preparing"/);
  assert.match(html, /id="primary-action"[^>]*disabled/);
  assert.match(html, /<h1[^>]*>내 판타지 직업은\?<\/h1>/);
});

test("page automatically prepares one engine without starting play, audio or statistics", async () => {
  const item = fixture();
  assert.equal(item.state(), "preparing"); assert.equal(item.nodes.get("primary-action").disabled, true);
  await tick();
  assert.equal(item.network.length, 1); assert.equal(item.counts().creates, 1);
  assert.equal(item.state(), "preparing"); assert.equal(item.counts().starts, 0); assert.equal(item.counts().audio, 0);
  assert.equal(item.nodes.get("host-title").textContent, "내 판타지 직업은?");
  assert.equal(item.nodes.get("download-size").textContent, "시작 자료 20 MB");
  item.ready(); await tick();
});

test("prepared media and engine are both required; actual Start immediately reveals the existing instance once", async () => {
  const item = fixture(); await tick();
  item.click(); assert.equal(item.counts().starts, 0); assert.equal(item.state(), "preparing");
  item.window.event("udt3:prepared", { detail: { ready: false } }); await tick();
  assert.equal(item.nodes.get("primary-action").disabled, true);
  item.ready(); await tick();
  assert.equal(item.state(), "ready"); assert.equal(item.nodes.get("primary-action").disabled, false);
  assert.equal(item.nodes.get("host-overlay").hidden, false);
  item.click();
  assert.equal(item.state(), "playing"); assert.equal(item.nodes.get("host-overlay").hidden, true);
  assert.equal(item.nodes.get("unity-canvas").attributes["aria-hidden"], "false");
  assert.deepEqual(item.calls.filter(x => x.type === "message").map(x => x.args), [["UDT3 Web Preparation", "BeginPlaying"]]);
  assert.equal(item.counts().starts, 1); assert.equal(item.counts().creates, 1); assert.equal(item.counts().audio, 1);
  item.click();
  assert.equal(item.counts().creates, 1); assert.equal(item.counts().starts, 1); assert.equal(item.counts().reloads, 0);
});

test("an early native-ready event cannot reveal Start before createUnityInstance resolves", async () => {
  const item = fixture({ earlyReady: true, waitInstance: true }); await tick();
  assert.equal(item.state(), "preparing"); assert.equal(item.nodes.get("primary-action").disabled, true);
  item.instanceReady.resolve(item.instance); await tick();
  assert.equal(item.state(), "ready"); assert.equal(item.nodes.get("primary-action").disabled, false);
});

test("hashed execution and remote-media files share immutable caching while unrelated URLs do not", async () => {
  const item = fixture(); await tick();
  const cache = item.calls.find(x => x.type === "create").config.cacheControl;
  assert.equal(cache("https://demo.invalid/unity/Build/" + "a".repeat(24) + "/game.data.unityweb"), "immutable");
  assert.equal(cache("https://demo.invalid/unity/media/" + "b".repeat(24) + "/prologue.bundle.gz"), "immutable");
  assert.equal(cache("https://demo.invalid/unity/media/latest/prologue.bundle.gz"), "no-store");
  assert.equal(cache("https://demo.invalid/build-manifest.json"), "no-store");
  item.ready(); await tick();
});

test("legacy staged manifests prepare automatically without requiring or sending the new bridge", async () => {
  const old = manifest(); delete old.startupReadiness; delete old.startupBytes;
  const item = fixture({ manifest: old }); await tick();
  assert.equal(item.state(), "ready"); assert.equal(item.nodes.get("download-size").textContent, "시작 자료 174 MB");
  item.click(); assert.equal(item.state(), "playing"); assert.equal(item.counts().creates, 1);
  assert.equal(item.calls.filter(x => x.type === "message").length, 0);
});

test("a native preparation failure remains retryable and late readiness cannot expose the game", async () => {
  const item = fixture(); await tick();
  item.window.event("udt3:preparation-error", { detail: { message: "다음 화면을 준비하지 못했습니다." } }); await tick();
  assert.equal(item.state(), "error"); assert.equal(item.nodes.get("primary-action").disabled, false);
  assert.equal(item.nodes.get("primary-action").textContent, "다시 시도");
  item.ready(); await tick(); assert.equal(item.state(), "error");
  item.click(); assert.equal(item.counts().reloads, 1); assert.equal(item.counts().starts, 0);
});

test("failure before the engine promise resolves is latched and does not become ready later", async () => {
  const item = fixture({ waitInstance: true }); await tick();
  item.window.event("udt3:preparation-error", { detail: { message: "연결을 확인해 주세요." } });
  assert.equal(item.state(), "error");
  item.ready(); item.instanceReady.resolve(item.instance); await tick();
  assert.equal(item.state(), "error"); assert.equal(item.counts().starts, 0);
});

test("missing native readiness times out to retry rather than showing an unusable Start", async () => {
  const item = fixture(); await tick(); item.expire(300000); await tick();
  assert.equal(item.state(), "error"); assert.match(item.nodes.get("error-text").textContent, /준비.*초과/);
  assert.equal(item.counts().starts, 0); assert.equal(item.nodes.get("primary-action").disabled, false);
});

test("invalid startup metadata and offline initialization never start Unity or a play session", async () => {
  for (const options of [{ manifest: manifest({ startupBytes: 999 * 1024 * 1024 }) }, { fetchThrows: true }]) {
    const item = fixture(options); await tick(); assert.equal(item.state(), "error");
    assert.equal(item.counts().creates, 0); assert.equal(item.counts().starts, 0);
  }
});

test("fullscreen and audio are requested only from Start, not background preparation", async () => {
  const item = fixture({ fullscreen: true }); await tick(); item.click("fullscreen-action");
  assert.equal(item.counts().fullscreen, 0); assert.equal(item.counts().audio, 0);
  item.ready(); await tick(); item.click("fullscreen-action");
  assert.equal(item.state(), "playing"); assert.equal(item.counts().fullscreen, 1); assert.equal(item.counts().audio, 1);
});

test("save errors can return to the same game without creating an instance or recording another Start", async () => {
  const item = fixture(); await tick();
  item.window.event("udt3:save-error", { detail: { message: "not entered" } });
  assert.equal(item.state(), "preparing");
  item.ready(); await tick(); item.click();
  item.window.event("udt3:save-error", { detail: { message: "저장 확인 필요" } });
  assert.equal(item.state(), "save-error"); assert.equal(item.nodes.get("primary-action").textContent, "게임으로 돌아가기");
  item.click(); assert.equal(item.state(), "playing");
  assert.equal(item.counts().creates, 1); assert.equal(item.counts().starts, 1);
});

test("quit still requires confirmed saving and only reloads after the existing instance quits", async () => {
  const item = fixture(); await tick(); item.ready(); await tick(); item.click();
  item.window.event("udt3:quit-request", { detail: { saved: false } }); await tick();
  assert.equal(item.state(), "save-error"); assert.equal(item.counts().quits, 0); assert.equal(item.counts().reloads, 0);
  item.click(); item.window.event("udt3:quit-request", { detail: { saved: true } }); await tick();
  assert.equal(item.counts().quits, 1); assert.equal(item.counts().reloads, 1); assert.equal(item.counts().flushes, 1);
  assert.equal(item.window.udt3UnityInstance, null);
});
