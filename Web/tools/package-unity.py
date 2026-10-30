"""Package an unchanged Unity Web output for Sites' individual-asset limit.

Oversize compressed files are streamed by a same-origin service worker from
content-addressed chunks. No Unity assets, dialogue or game rules are reduced.
"""
from pathlib import Path
import argparse
import hashlib
import json
import re
import shutil

CHUNK_BYTES = 20 * 1024 * 1024
ROOT = Path(__file__).resolve().parents[1]


def sha(path):
    with path.open("rb") as stream:
        return hashlib.file_digest(stream, "sha256").hexdigest()


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("build", type=Path)
    parser.add_argument("--output", type=Path)
    parser.add_argument("--server-streaming", action="store_true")
    args = parser.parse_args()
    source = args.build.resolve()
    assert (source / "index.html").is_file(), "Unity index.html missing"
    assert (source / "Build").is_dir(), "Unity Build directory missing"
    public = args.output.resolve() if args.output else ROOT / "dist"
    public.mkdir(parents=True, exist_ok=True)
    target = public / "unity"
    target.mkdir(exist_ok=True)
    chunkdir = target / "chunks"
    chunkdir.mkdir(exist_ok=True)
    records, routes = [], {}
    for item in sorted((source / "Build").iterdir()):
        if not item.is_file():
            continue
        digest = sha(item)
        size = item.stat().st_size
        relative = "unity/Build/" + digest[:24] + "/" + item.name
        record = {"source": item.name, "url": relative, "bytes": size, "sha256": digest}
        if size <= CHUNK_BYTES:
            dest = public / relative
            dest.parent.mkdir(exist_ok=True, parents=True)
            shutil.copyfile(item, dest)
        else:
            urls = []
            combined = hashlib.sha256()
            with item.open("rb") as stream:
                part = 0
                while block := stream.read(CHUNK_BYTES):
                    name = f"{digest[:24]}-{part:04}.bin"
                    (chunkdir / name).write_bytes(block)
                    combined.update(block)
                    urls.append({"url": "unity/chunks/" + name, "bytes": len(block)})
                    part += 1
            assert combined.hexdigest() == digest, "Chunk integrity failure"
            record["chunks"] = urls
            routes[relative] = {"bytes": size, "chunks": urls}
        records.append(record)
    version = hashlib.sha256(json.dumps(records, sort_keys=True).encode()).hexdigest()[:24]
    generated = (source / "index.html").read_text(encoding="utf-8")
    def value(key, fallback):
        match = re.search(r"\b" + key + r"\s*:\s*(\"(?:[^\"\\]|\\.)*\")", generated)
        return json.loads(match.group(1)) if match else fallback
    def asset(suffix):
        found = [r for r in records if r["source"].endswith(suffix)]
        assert len(found) == 1, (suffix, [r["source"] for r in records])
        return found[0]["url"]
    config = {
        "dataUrl": asset(".data.unityweb"),
        "frameworkUrl": asset(".framework.js.unityweb"),
        "codeUrl": asset(".wasm.unityweb"),
        "companyName": value("companyName", "DefaultCompany"),
        "productName": value("productName", "UDT3"),
        "productVersion": value("productVersion", "1.0"),
        "autoSyncPersistentDataPath": True,
    }
    release = re.search(r"(?:^|\.)v(\d+)$", config["productVersion"])
    manifest = {"version": version, "loaderUrl": asset(".loader.js"), "config": config,
                "requiresServiceWorker": bool(routes) and not args.server_streaming, "totalBytes": sum(r["bytes"] for r in records), "release": "v" + release.group(1) if release else "v121"}
    (public / "build-manifest.json").write_text(json.dumps(manifest, ensure_ascii=False, indent=2), encoding="utf-8")
    sw = SERVICE_WORKER.replace("__VERSION__", json.dumps(version)).replace("__ROUTES__", json.dumps(routes, separators=(",", ":")))
    (public / "game-sw.js").write_text(sw, encoding="utf-8")
    report = {"version": version, "sourceBuild": str(source), "files": records,
              "totalBytes": manifest["totalBytes"], "streamedFiles": len(routes),
              "chunkBytes": CHUNK_BYTES, "maxPublicFileBytes": max(p.stat().st_size for p in public.rglob("*") if p.is_file())}
    assert report["maxPublicFileBytes"] < 25 * 1024 * 1024
    (ROOT / "packaging-report.json").write_text(json.dumps(report, ensure_ascii=False, indent=2), encoding="utf-8")
    (public / "packaging-report.json").write_text(json.dumps(report, ensure_ascii=False, indent=2), encoding="utf-8")
    print(json.dumps({k: report[k] for k in ("version", "totalBytes", "streamedFiles", "maxPublicFileBytes")}))


SERVICE_WORKER = r'''/* Stream content-addressed Unity files without duplicating the full payload. */
"use strict";
const BUILD_VERSION = __VERSION__;
const FILES = __ROUTES__;
const SCOPE = new URL(self.registration.scope);
self.addEventListener("install", (event) => event.waitUntil(self.skipWaiting()));
self.addEventListener("activate", (event) => event.waitUntil(self.clients.claim()));
self.addEventListener("message", (event) => {
  if (event.data?.type === "UDT3_VERSION") event.ports[0]?.postMessage({version: BUILD_VERSION});
});
self.addEventListener("fetch", (event) => {
  const url = new URL(event.request.url);
  if (url.origin !== SCOPE.origin || !url.pathname.startsWith(SCOPE.pathname)) return;
  const key = url.pathname.slice(SCOPE.pathname.length);
  const file = FILES[key];
  if (!file || !["GET", "HEAD"].includes(event.request.method)) return;
  event.respondWith(streamFile(event.request, file));
});
function streamFile(request, file) {
  const headers = {"Content-Type": "application/octet-stream", "Content-Length": String(file.bytes),
                   "Cache-Control": "no-store", "X-UDT3-Build": BUILD_VERSION};
  if (request.method === "HEAD") return new Response(null, {headers});
  const abort = new AbortController();
  let part = 0, reader = null, bytes = 0, currentBytes = 0, expected = 0;
  const body = new ReadableStream({
    async pull(controller) {
      try {
        for (;;) {
          if (reader) {
            const result = await reader.read();
            if (!result.done) { currentBytes += result.value.byteLength; bytes += result.value.byteLength; controller.enqueue(result.value); return; }
            if (currentBytes !== expected) throw new Error("Unity asset chunk is incomplete");
            reader.releaseLock(); reader = null;
          }
          if (part >= file.chunks.length) {
            if (bytes !== file.bytes) throw new Error("Unity asset length mismatch");
            controller.close(); return;
          }
          const chunk = file.chunks[part++];
          const response = await fetch(new URL(chunk.url, SCOPE), {credentials: "same-origin", cache: "force-cache", signal: abort.signal});
          if (!response.ok || !response.body || (response.headers.get("Content-Type") || "").includes("text/html"))
            throw new Error("Unity asset request failed: " + response.status);
          expected = chunk.bytes; currentBytes = 0; reader = response.body.getReader();
        }
      } catch (error) { abort.abort(); if (reader) reader.cancel().catch(() => {}); controller.error(error); }
    },
    cancel() { abort.abort(); if (reader) return reader.cancel(); }
  });
  return new Response(body, {headers});
}
'''

if __name__ == "__main__":
    main()
