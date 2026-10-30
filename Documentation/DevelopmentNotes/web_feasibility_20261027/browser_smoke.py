"""Serve the real Unity Web build locally and inspect it through Edge.

No Unity state, save fixture, JS gameplay bridge, or custom game HTML is injected.
The default mode captures startup; interactive mode accepts native-input commands.

Examples:
  python -X utf8 browser_smoke.py --mode capture --wait 25
  python -X utf8 browser_smoke.py --mode interactive --wait 25

Interactive stdin accepts one JSON object per line, for example:
  {"action":"click","x":640,"y":400,"wait":3,"name":"new_game"}
  {"action":"type","text":"WebCheck","name":"name_typed"}
  {"action":"press","key":"Enter","wait":2}
  {"action":"reload","wait":15,"name":"reloaded"}
  {"action":"storage","name":"saved_before_reload"}
  {"action":"quit"}

Coordinates are CSS viewport pixels. Capture first, then choose real UI positions.
Console/network evidence and every command are written beside this script.
"""

from __future__ import annotations

import argparse
import datetime as dt
import functools
import hashlib
import json
import mimetypes
import os
from pathlib import Path
import re
from http.server import SimpleHTTPRequestHandler, ThreadingHTTPServer
import sys
import threading
import time

sys.dont_write_bytecode = True
if hasattr(sys.stdout, "reconfigure"):
    sys.stdout.reconfigure(encoding="utf-8")

PLAYWRIGHT_DEPS = Path(
    "N:/개인/0게임개발/UDT3/Resonance_F_v0_2/20261007/qa-deps"
)
if PLAYWRIGHT_DEPS.is_dir():
    sys.path.insert(0, str(PLAYWRIGHT_DEPS))

from playwright.sync_api import sync_playwright  # noqa: E402


DEFAULT_BUILD = Path("D:/Temp/UDT3WebFeasibility_20261027_01/WebBuild")
DEFAULT_PROFILE = Path("D:/Temp/UDT3WebFeasibility_20261027_01/browser-profile")
EDGE = Path("C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe")


def utc_now():
    return dt.datetime.now(dt.timezone.utc).isoformat()


def safe_name(value):
    return re.sub(r"[^A-Za-z0-9_.-]+", "_", str(value)).strip("._")[:90] or "capture"


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--build", type=Path, default=DEFAULT_BUILD)
    parser.add_argument("--profile", type=Path, default=DEFAULT_PROFILE)
    parser.add_argument("--output", type=Path, default=Path(__file__).resolve().parent)
    parser.add_argument("--edge", type=Path, default=EDGE)
    parser.add_argument("--port", type=int, default=18767)
    parser.add_argument("--width", type=int, default=1280)
    parser.add_argument("--height", type=int, default=720)
    parser.add_argument("--wait", type=float, default=25.0,
                        help="Seconds to observe after navigation; load may continue.")
    parser.add_argument("--mode", choices=("capture", "interactive", "actions"),
                        default="capture")
    parser.add_argument("--actions-file", type=Path)
    parser.add_argument("--headed", action="store_true")
    args = parser.parse_args()

    build = args.build.resolve()
    if not (build / "index.html").is_file():
        parser.error(f"Actual Unity build index.html does not exist: {build}")
    if not args.edge.is_file():
        parser.error(f"Installed Edge executable does not exist: {args.edge}")
    if args.mode == "actions" and not args.actions_file:
        parser.error("--mode actions requires --actions-file")
    args.output.mkdir(parents=True, exist_ok=True)
    args.profile.mkdir(parents=True, exist_ok=True)
    capture_dir = args.output / "browser_captures"
    capture_dir.mkdir(exist_ok=True)
    index_bytes = (build / "index.html").read_bytes()
    index_text = index_bytes.decode("utf-8-sig")
    auto_sync_matches = re.findall(
        r'''["']?autoSyncPersistentDataPath["']?\s*:\s*(true|false)\b''',
        index_text,
    )
    auto_sync_values = sorted(set(value == "true" for value in auto_sync_matches))
    auto_sync_value = auto_sync_values[0] if len(auto_sync_values) == 1 else None
    run_id = dt.datetime.now(dt.timezone.utc).strftime("%Y%m%dT%H%M%S_%fZ")
    report_file = args.output / f"browser_smoke_{run_id}.json"
    events_file = args.output / f"browser_events_{run_id}.jsonl"
    events = []
    actions = []
    screenshots = []
    storage_inspections = []
    report = {
        "status": "RUNNING",
        "startedUtc": utc_now(),
        "buildDirectory": str(build),
        "origin": f"http://127.0.0.1:{args.port}",
        "browser": str(args.edge),
        "headless": not args.headed,
        "profile": str(args.profile.resolve()),
        "initialViewport": {"width": args.width, "height": args.height},
        "mode": args.mode,
        "scope": "Actual Unity canvas startup and explicitly recorded native input only.",
        "noGameplayStateInjection": True,
        "noBuildFileModification": True,
        "rawIndex": build.name.casefold() != "pagespreview",
        "rawIndexClassification": "directory-name: PagesPreview is a prepared host, otherwise supplied Unity build",
        "indexSha256": hashlib.sha256(index_bytes).hexdigest(),
        "indexAutoSyncPersistentDataPath": auto_sync_value,
        "indexAutoSyncLiteralOccurrences": len(auto_sync_matches),
        "indexAutoSyncInspection": "Literal true/false settings in supplied index.html only; null means absent or conflicting",
        "autoSyncSettingModified": False,
        "autoSyncSettingModifiedByThisScript": False,
        "actions": actions,
        "screenshots": screenshots,
        "storageInspections": storage_inspections,
        "eventsFile": str(events_file),
    }
    events_lock = threading.Lock()

    def emit(kind, **data):
        item = {"utc": utc_now(), "kind": kind, **data}
        with events_lock:
            events.append(item)
            with events_file.open("a", encoding="utf-8") as handle:
                handle.write(json.dumps(item, ensure_ascii=False) + "\n")
        return item

    def save_report():
        with events_lock:
            snapshot = list(events)
        report["eventCounts"] = {
            key: sum(event["kind"] == key for event in snapshot)
            for key in sorted({event["kind"] for event in snapshot})
        }
        report["consoleErrors"] = [
            event for event in snapshot
            if event["kind"] == "console" and event.get("type") == "error"
        ]
        report["pageErrors"] = [event for event in snapshot if event["kind"] == "pageerror"]
        report["failedRequests"] = [
            event for event in snapshot if event["kind"] == "requestfailed"
        ]
        report_file.write_text(json.dumps(report, ensure_ascii=False, indent=2),
                               encoding="utf-8")

    class Handler(SimpleHTTPRequestHandler):
        def guess_type(self, path):
            uncompressed = path
            for suffix in (".gz", ".br"):
                if uncompressed.endswith(suffix):
                    uncompressed = uncompressed[:-len(suffix)]
                    break
            if uncompressed.endswith(".wasm"):
                return "application/wasm"
            if uncompressed.endswith(".js"):
                return "application/javascript"
            if uncompressed.endswith((".data", ".unityweb")):
                return "application/octet-stream"
            return mimetypes.guess_type(uncompressed)[0] or "application/octet-stream"

        def end_headers(self):
            path = self.path.split("?", 1)[0]
            if path.endswith(".gz"):
                self.send_header("Content-Encoding", "gzip")
            elif path.endswith(".br"):
                self.send_header("Content-Encoding", "br")
            # .unityweb is intentionally NOT given Content-Encoding: Unity fallback
            # decompresses these payloads itself, if the build uses that option.
            self.send_header("Cache-Control", "no-store")
            self.send_header("X-Content-Type-Options", "nosniff")
            super().end_headers()

        def log_message(self, message, *values):
            emit("http", message=message % values)

    server = ThreadingHTTPServer(("127.0.0.1", args.port),
                                 functools.partial(Handler, directory=str(build)))
    server_thread = threading.Thread(target=server.serve_forever, daemon=True)
    server_thread.start()
    emit("server_started", origin=report["origin"], directory=str(build))
    print(json.dumps({"status": "STARTING", "report": str(report_file),
                      "origin": report["origin"]}), flush=True)
    context = None
    try:
        with sync_playwright() as pw:
            context = pw.chromium.launch_persistent_context(
                user_data_dir=str(args.profile), executable_path=str(args.edge),
                headless=not args.headed,
                viewport={"width": args.width, "height": args.height},
                args=["--disable-background-networking", "--no-first-run"],
            )
            page = context.pages[0] if context.pages else context.new_page()
            page.set_default_timeout(30000)
            page.on("console", lambda message: emit(
                "console", type=message.type, text=message.text,
                location=message.location))
            page.on("pageerror", lambda error: emit("pageerror", text=str(error)))
            page.on("requestfailed", lambda request: emit(
                "requestfailed", url=request.url, method=request.method,
                failure=request.failure))
            page.on("response", lambda response: emit(
                "response", url=response.url, status=response.status,
                headers=response.headers))
            page.on("crash", lambda: emit("crash"))
            page.on("dialog", lambda dialog: (
                emit("dialog", type=dialog.type, message=dialog.message), dialog.dismiss()))

            def observe(name):
                filename = f"{run_id}_{len(screenshots):03d}_{safe_name(name)}.png"
                path = capture_dir / filename
                page.screenshot(path=str(path), full_page=True, timeout=60000)
                snapshot = page.evaluate("""() => ({
                    title: document.title,
                    url: location.href,
                    visibleHostText: document.body.innerText.slice(0, 5000),
                    canvas: Array.from(document.querySelectorAll('canvas')).map(c => ({
                        id: c.id, width: c.width, height: c.height,
                        rect: {x:c.getBoundingClientRect().x, y:c.getBoundingClientRect().y,
                               width:c.getBoundingClientRect().width,
                               height:c.getBoundingClientRect().height}
                    })),
                    resources: performance.getEntriesByType('resource').map(r => ({
                        name:r.name, duration:r.duration,
                        transferSize:r.transferSize, encodedBodySize:r.encodedBodySize,
                        decodedBodySize:r.decodedBodySize
                    }))
                })""")
                item = {"utc": utc_now(), "name": name,
                        "path": str(path), "observation": snapshot}
                screenshots.append(item)
                save_report()
                print(json.dumps({"status": "CAPTURED", "name": name,
                                  "path": str(path), "report": str(report_file)},
                                 ensure_ascii=False), flush=True)
                return item

            def execute(command):
                action = command.get("action", "screenshot")
                item = {"utc": utc_now(), "command": command}
                actions.append(item)
                if action == "quit":
                    item["result"] = "stop_requested"
                    return False
                try:
                    if action == "click":
                        page.mouse.click(float(command["x"]), float(command["y"]),
                                         button=command.get("button", "left"),
                                         click_count=int(command.get("count", 1)))
                    elif action == "move":
                        page.mouse.move(float(command["x"]), float(command["y"]))
                    elif action == "press":
                        page.keyboard.press(command["key"])
                    elif action == "type":
                        page.keyboard.type(command["text"],
                                           delay=float(command.get("delay", 60)))
                    elif action == "reload":
                        page.reload(wait_until="domcontentloaded", timeout=180000)
                    elif action == "resize":
                        page.set_viewport_size({"width": int(command["width"]),
                                                "height": int(command["height"])})
                    elif action == "storage":
                        # This reads persisted IDBFS records only. It never calls
                        # FS.syncfs, writes a store, changes a save, or evaluates
                        # caller-supplied JavaScript.
                        inspection = page.evaluate(r"""async () => {
                            const result = {
                                origin: location.origin,
                                inspectedUtc: new Date().toISOString(),
                                transactionMode: 'readonly',
                                syncRequested: false,
                                databases: []
                            };
                            if (!indexedDB.databases) {
                                result.error = 'indexedDB.databases() is unavailable';
                                return result;
                            }
                            const definitions = await indexedDB.databases();
                            const compact = value => {
                                const fields = {};
                                let count = 0;
                                const walk = (node, path, depth) => {
                                    if (depth > 12 || count >= 80 || node == null) return;
                                    if (Array.isArray(node)) {
                                        if (/decisions|activityHistory|choiceHistory/i.test(path)) {
                                            fields[path + '.length'] = node.length;
                                            count++;
                                        }
                                        return;
                                    }
                                    if (typeof node !== 'object') return;
                                    for (const [key, val] of Object.entries(node)) {
                                        if (count >= 80) break;
                                        const next = path ? path + '.' + key : key;
                                        const wanted = /^(playerName|characterName|saveVersion|schemaVersion|version|phase|currentPhase|runId|halfMonth|halfMonthIndex|year|month|day|isCompleted|completed)$/i.test(key)
                                            || (/^(name|displayName)$/i.test(key) && /player|profile|character/i.test(path));
                                        if (wanted && ['string', 'number', 'boolean'].includes(typeof val)) {
                                            fields[next] = typeof val === 'string' ? val.slice(0, 160) : val;
                                            count++;
                                        }
                                        if (val && typeof val === 'object') walk(val, next, depth + 1);
                                        else if (typeof val === 'string' && /json|payload|state|run/i.test(key)
                                                && /^[\[{]/.test(val.trim())) {
                                            try { walk(JSON.parse(val), next + '(parsed)', depth + 1); }
                                            catch (_) { /* Not an embedded JSON document. */ }
                                        }
                                    }
                                };
                                walk(value, '', 0);
                                return fields;
                            };
                            for (const definition of definitions) {
                                const info = {name: definition.name, version: definition.version,
                                              stores: [], files: []};
                                result.databases.push(info);
                                if (!definition.name) continue;
                                let database;
                                try {
                                    database = await new Promise((resolve, reject) => {
                                        const request = indexedDB.open(definition.name);
                                        request.onupgradeneeded = () => {
                                            // Abort instead of creating anything if the DB
                                            // disappeared after the databases() snapshot.
                                            request.transaction.abort();
                                            reject(new Error('Database disappeared; create/upgrade aborted'));
                                        };
                                        request.onerror = () => reject(request.error || new Error('open failed'));
                                        request.onsuccess = () => resolve(request.result);
                                        request.onblocked = () => reject(new Error('Database open blocked'));
                                    });
                                    info.stores = Array.from(database.objectStoreNames);
                                    if (!info.stores.includes('FILE_DATA')) continue;
                                    const entries = await new Promise((resolve, reject) => {
                                        const rows = [];
                                        const transaction = database.transaction('FILE_DATA', 'readonly');
                                        const cursorRequest = transaction.objectStore('FILE_DATA').openCursor();
                                        cursorRequest.onsuccess = () => {
                                            const cursor = cursorRequest.result;
                                            if (!cursor) return;
                                            rows.push({key: cursor.key, value: cursor.value});
                                            cursor.continue();
                                        };
                                        cursorRequest.onerror = () => reject(cursorRequest.error);
                                        transaction.oncomplete = () => resolve(rows);
                                        transaction.onerror = () => reject(transaction.error);
                                        transaction.onabort = () => reject(transaction.error || new Error('readonly transaction aborted'));
                                    });
                                    // Hash/parse after the readonly transaction completes;
                                    // no awaits are inserted into a live IDB transaction.
                                    for (const entry of entries) {
                                        const value = entry.value || {};
                                        let bytes = null;
                                        const content = value.contents;
                                        if (content instanceof ArrayBuffer) bytes = new Uint8Array(content);
                                        else if (ArrayBuffer.isView(content)) bytes = new Uint8Array(content.buffer, content.byteOffset, content.byteLength);
                                        else if (content instanceof Blob) bytes = new Uint8Array(await content.arrayBuffer());
                                        else if (Array.isArray(content)) bytes = Uint8Array.from(content);
                                        else if (typeof content === 'string') bytes = new TextEncoder().encode(content);
                                        const timestamp = value.timestamp instanceof Date
                                            ? value.timestamp.toISOString() : (value.timestamp ?? null);
                                        const file = {key: String(entry.key), timestamp,
                                                      size: bytes ? bytes.byteLength : null,
                                                      mode: value.mode ?? null};
                                        if (bytes && /\.json$/i.test(file.key)) {
                                            const digest = await crypto.subtle.digest('SHA-256', bytes);
                                            file.sha256 = Array.from(new Uint8Array(digest), x => x.toString(16).padStart(2, '0')).join('');
                                            try { file.jsonSummary = compact(JSON.parse(new TextDecoder().decode(bytes))); }
                                            catch (error) { file.jsonParseError = String(error); }
                                        }
                                        info.files.push(file);
                                    }
                                } catch (error) {
                                    info.error = String(error);
                                } finally {
                                    if (database) database.close();
                                }
                            }
                            return result;
                        }""")
                        storage_name = command.get("name", "storage")
                        storage_path = args.output / (
                            f"browser_storage_{run_id}_{len(storage_inspections):03d}_{safe_name(storage_name)}.json"
                        )
                        storage_path.write_text(json.dumps(inspection, ensure_ascii=False, indent=2),
                                                encoding="utf-8")
                        storage_inspections.append({"utc": utc_now(), "name": storage_name,
                                                    "path": str(storage_path),
                                                    "databases": inspection.get("databases", [])})
                        item["storagePath"] = str(storage_path)
                        emit("storage_readonly", path=str(storage_path))
                        print(json.dumps({"status": "STORAGE_CAPTURED", "name": storage_name,
                                          "path": str(storage_path)}, ensure_ascii=False), flush=True)
                    elif action not in ("wait", "screenshot", "status"):
                        raise ValueError(f"Unknown native-input action: {action}")
                    seconds = max(0.0, min(float(command.get("wait", 0)), 60.0))
                    if seconds:
                        page.wait_for_timeout(seconds * 1000)
                    item["result"] = "executed"
                    observe(command.get("name", action))
                except Exception as error:
                    item["result"] = "command_failed"
                    item["error"] = str(error)
                    emit("command_error", command=command, error=str(error))
                    save_report()
                    print(json.dumps({"status": "COMMAND_ERROR", "error": str(error)},
                                     ensure_ascii=False), flush=True)
                return True

            page.goto(report["origin"] + "/", wait_until="domcontentloaded", timeout=180000)
            if args.wait:
                page.wait_for_timeout(max(0.0, args.wait) * 1000)
            observe("startup")
            print(json.dumps({"status": "READY", "mode": args.mode,
                              "commands": "JSON lines on stdin in interactive mode"}), flush=True)
            if args.mode == "actions":
                for command in json.loads(args.actions_file.read_text(encoding="utf-8-sig")):
                    if not execute(command):
                        break
            elif args.mode == "interactive":
                while True:
                    line = sys.stdin.readline()
                    if not line:
                        break
                    if not line.strip():
                        continue
                    try:
                        command = json.loads(line)
                        if not isinstance(command, dict):
                            raise ValueError("Command must be a JSON object")
                    except (ValueError, TypeError) as error:
                        print(json.dumps({"status": "INVALID_COMMAND", "error": str(error)}),
                              flush=True)
                        continue
                    if not execute(command):
                        break
            report["status"] = "OBSERVATION_COMPLETED"
            report["finishedUtc"] = utc_now()
            save_report()
            emit("intentional_browser_close")
            context.close()
            context = None
    except Exception as error:
        report["status"] = "FAILED"
        report["error"] = str(error)
        report["finishedUtc"] = utc_now()
        emit("script_error", error=str(error))
        save_report()
        raise
    finally:
        if context is not None:
            try:
                context.close()
            except Exception:
                pass
        server.shutdown()
        server.server_close()
        save_report()
        print(json.dumps({"status": report["status"], "report": str(report_file),
                          "events": str(events_file)}, ensure_ascii=False), flush=True)
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
