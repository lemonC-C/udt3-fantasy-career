import { readFileSync, writeFileSync, mkdirSync } from 'node:fs';
import vm from 'node:vm';
import assert from 'node:assert/strict';
const plugin = readFileSync(new URL('./unity-adapters/Plugins/WebGL/SitesGameplayTelemetry.jslib', import.meta.url), 'utf8');
const calls = [];
const context = {
  LibraryManager: { library: {} }, mergeInto: (target, source) => Object.assign(target, source),
  window: { dispatchEvent: event => calls.push(event) },
  CustomEvent: class { constructor(type, options) { this.type = type; this.detail = options.detail; } },
  UTF8ToString: value => value, JSON
};
vm.runInNewContext(plugin, context);
const api = context.LibraryManager.library;
let assertions = 0;
const need = (condition, label) => { assertions++; assert.ok(condition, label); };
const json = JSON.stringify({ schemaVersion: 1, build: 'v121', gameRunKey: 'a'.repeat(32), counts: Array(8).fill(0), observations: [] });
for (const value of [undefined, false, 0, 1, 'true', null]) {
  context.window.__udt3TelemetryAllowed = value;
  need(api.UDT3TelemetryAllowed() === 0, 'Only strict true gives consent');
  api.UDT3TelemetrySnapshot(json);
  need(calls.length === 0, 'No event while consent absent');
}
context.window.__udt3TelemetryAllowed = true;
need(api.UDT3TelemetryAllowed() === 1, 'Explicit consent');
api.UDT3TelemetrySnapshot(json);
need(calls.length === 1 && calls[0].type === 'udt3:telemetry', 'Native callback event');
need(calls[0].detail.gameRunKey === 'a'.repeat(32), 'Parsed snapshot payload');
context.window.__udt3TelemetryAllowed = false;
api.UDT3TelemetrySnapshot(json);
need(calls.length === 1, 'Revocation checked again at emission');
context.window.__udt3TelemetryAllowed = true;
for (const invalid of ['{', '', JSON.stringify({ schemaVersion: 2, build: 'v121' }), JSON.stringify({ schemaVersion: 1, build: 'old' }), ' '.repeat(131073)]) {
  api.UDT3TelemetrySnapshot(invalid);
  need(calls.length === 1, 'Malformed/version/size payload rejected');
}
api.UDT3TelemetrySnapshot(JSON.stringify({ schemaVersion: 1, build: 'v122', gameRunKey: 'b'.repeat(32), counts: Array(8).fill(0), observations: [] }));
need(calls.length === 2 && calls[1].detail.build === 'v122', 'New v122 callback retains build');
context.window.__udt3TelemetryAllowed = false;
api.UDT3TelemetrySnapshot(JSON.stringify({ schemaVersion: 1, build: 'v122' }));
need(calls.length === 2, 'Revocation applies to v122 too');
context.window.__udt3TelemetryAllowed = true;
for (const build of ['v123', 'V122', null]) {
  api.UDT3TelemetrySnapshot(JSON.stringify({ schemaVersion: 1, build }));
  need(calls.length === 2, 'Closed supported-build allowlist');
}
const csharp = readFileSync(new URL('./unity-adapters/Scripts/Runtime/SitesGameplayTelemetryBridge.cs', import.meta.url), 'utf8');
for (const token of ['JsonUtility.ToJson(run)', 'run.PlayerState', 'run.RunSeed', 'Application.Quit'])
  need(!csharp.includes(token), `No unwanted source ${token}`);
need(csharp.includes('if (UDT3TelemetryAllowed() != 1) return;'), 'Consent before payload construction');
need(csharp.includes('catch (Exception)'), 'Optional analytics never interrupts gameplay');
const receipt = { status: 'PASS', assertions, scope: 'JS consent/version/size/error bridge contract + C# source allowlist; C# runtime separately audited by Unity helper.' };
mkdirSync('D:/unity/project/UDT3/Review/dialogue_log_title_v122_20261027', { recursive: true });
writeFileSync('D:/unity/project/UDT3/Review/dialogue_log_title_v122_20261027/telemetry_bridge_js_audit.json', JSON.stringify(receipt, null, 2));
console.log(JSON.stringify(receipt));
