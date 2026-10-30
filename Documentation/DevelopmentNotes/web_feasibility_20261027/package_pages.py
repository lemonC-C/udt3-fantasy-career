"""Create a separate Cloudflare Pages package from an unchanged Unity Web build.

The source build is read only. Files over 20 MiB become static chunks; a same-
origin service worker streams their original bytes to Unity's original URLs.
Compressed, chunked Unity files require Unity Decompression Fallback (.unityweb).
No Cloudflare account, deployment, telemetry, or runtime C# changes are involved.
"""

from __future__ import annotations

import argparse
import hashlib
import json
import mimetypes
from pathlib import Path
import re
import shutil


MIB = 1024 * 1024
CHUNK_BYTES = 20 * MIB
MAX_PUBLIC_BYTES = 25 * MIB
DEFAULT_SOURCE = Path("D:/Temp/UDT3WebFeasibility_20261027_01/WebBuild")
DEFAULT_DEST = Path("D:/Temp/UDT3WebFeasibility_20261027_01/PagesPreview")
CHUNK_DIRECTORY = "__udt3_pages_chunks__"
SERVICE_WORKER_NAME = "game-sw.js"


def digest_file(path: Path) -> str:
    with path.open("rb") as stream:
        return hashlib.file_digest(stream, "sha256").hexdigest()


def collect_files(root: Path) -> list[Path]:
    return sorted((path for path in root.rglob("*") if path.is_file()),
                  key=lambda path: path.relative_to(root).as_posix())


def patch_index(original: str, version: str) -> str:
    # Unity's standard template calls the global once inside script.onload.
    # An async wrapper preserves its Promise chain without changing the loader.
    call = re.compile(r"(?<![\w$.])(?:window\.)?createUnityInstance(?=\s*\()")
    if len(call.findall(original)) != 1:
        raise ValueError("Expected one createUnityInstance call in the Unity index.html")
    patched = call.sub("window.udt3PagesCreateUnityInstance", original, count=1)
    bootstrap = BOOTSTRAP.replace("__VERSION__", json.dumps(version))
    closing_head = re.search(r"</head\s*>", patched, flags=re.IGNORECASE)
    if closing_head is None:
        raise ValueError("Unity index.html is missing </head>")
    return (patched[:closing_head.start()] + "\n<script>\n" + bootstrap
            + "\n</script>\n" + patched[closing_head.start():])


def package(source: Path, destination: Path) -> dict:
    source = source.resolve(strict=True)
    destination = destination.resolve()
    if not source.is_dir() or not (source / "index.html").is_file():
        raise ValueError("Source must contain a completed Unity Web index.html")
    if not (source / "Build").is_dir():
        raise ValueError("Source must contain Unity's Build directory")
    if source == destination or source.is_relative_to(destination) or destination.is_relative_to(source):
        raise ValueError("Source and destination must be separate, non-nested directories")
    if destination.exists() and (not destination.is_dir() or any(destination.iterdir())):
        raise ValueError("Destination must be new or empty; existing files are never deleted")
    if (source / SERVICE_WORKER_NAME).exists() or (source / CHUNK_DIRECTORY).exists():
        raise ValueError("Source contains a reserved Pages packaging path")

    source_files = collect_files(source)
    source_names = [path.relative_to(source).as_posix() for path in source_files]
    index_original = (source / "index.html").read_text(encoding="utf-8-sig")
    records: list[dict] = []
    routes: dict[str, dict] = {}
    destination.mkdir(parents=True, exist_ok=True)

    for original in source_files:
        relative = original.relative_to(source).as_posix()
        size = original.stat().st_size
        digest = digest_file(original)
        record = {"path": relative, "bytes": size, "sha256": digest}
        target = destination / relative
        if size > CHUNK_BYTES:
            if relative == "index.html" or relative == "_headers":
                raise ValueError(f"Cannot virtualize the entry/configuration file: {relative}")
            if original.suffix.lower() in {".gz", ".br"}:
                raise ValueError(
                    f"Chunked compressed file needs Decompression Fallback (.unityweb): {relative}"
                )
            chunks = []
            chunk_directory = destination / CHUNK_DIRECTORY
            chunk_directory.mkdir(exist_ok=True)
            combined = hashlib.sha256()
            with original.open("rb") as stream:
                part = 0
                while block := stream.read(CHUNK_BYTES):
                    chunk_path = f"{CHUNK_DIRECTORY}/{digest}-{part:04d}.bin"
                    chunk_target = destination / chunk_path
                    block_digest = hashlib.sha256(block).hexdigest()
                    if chunk_target.exists():
                        if digest_file(chunk_target) != block_digest:
                            raise ValueError("Unexpected chunk-name collision")
                    else:
                        chunk_target.write_bytes(block)
                    combined.update(block)
                    chunks.append({"url": chunk_path, "bytes": len(block), "sha256": block_digest})
                    part += 1
            if combined.hexdigest() != digest:
                raise ValueError(f"Source changed while splitting {relative}")
            record["chunks"] = chunks
            content_type = mimetypes.guess_type(relative)[0] or "application/octet-stream"
            if original.suffix.lower() == ".unityweb":
                content_type = "application/octet-stream"
            routes[relative] = {"bytes": size, "sha256": digest,
                                "contentType": content_type, "chunks": chunks}
        else:
            target.parent.mkdir(parents=True, exist_ok=True)
            shutil.copyfile(original, target)
            if digest_file(target) != digest:
                raise ValueError(f"Copied file differs from source: {relative}")
        records.append(record)

    version = hashlib.sha256(json.dumps(records, sort_keys=True).encode("utf-8")).hexdigest()[:24]
    (destination / "index.html").write_text(patch_index(index_original, version), encoding="utf-8")
    worker = SERVICE_WORKER.replace("__VERSION__", json.dumps(version)).replace(
        "__ROUTES__", json.dumps(routes, ensure_ascii=True, separators=(",", ":")))
    (destination / SERVICE_WORKER_NAME).write_text(worker, encoding="utf-8")
    headers_path = destination / "_headers"
    original_headers = headers_path.read_text(encoding="utf-8") if headers_path.exists() else ""
    headers_path.write_text(original_headers.rstrip() + "\n\n" + HEADERS, encoding="utf-8")

    # Read the actual package again. Verification does not trust bytes held in
    # memory while writing, and never rebuilds the full large file in memory.
    for record in records:
        relative = record["path"]
        if "chunks" in record:
            combined = hashlib.sha256()
            total = 0
            for chunk in record["chunks"]:
                chunk_file = destination / chunk["url"]
                if chunk_file.stat().st_size != chunk["bytes"] or digest_file(chunk_file) != chunk["sha256"]:
                    raise ValueError(f"Chunk verification failed: {chunk['url']}")
                with chunk_file.open("rb") as stream:
                    while block := stream.read(MIB):
                        combined.update(block)
                        total += len(block)
            if combined.hexdigest() != record["sha256"] or total != record["bytes"]:
                raise ValueError(f"Reassembled package differs from source: {relative}")
        elif relative not in {"index.html", "_headers"}:
            if digest_file(destination / relative) != record["sha256"]:
                raise ValueError(f"Package file changed: {relative}")

    if [path.relative_to(source).as_posix() for path in collect_files(source)] != source_names:
        raise ValueError("Source file list changed during packaging; wait for the build to finish")
    for record in records:
        original = source / record["path"]
        if original.stat().st_size != record["bytes"] or digest_file(original) != record["sha256"]:
            raise ValueError(f"Source changed during packaging: {record['path']}")

    public_files = collect_files(destination)
    largest = max(public_files, key=lambda path: path.stat().st_size)
    maximum = largest.stat().st_size
    if maximum >= MAX_PUBLIC_BYTES:
        raise ValueError(f"Public file is not below 25 MiB: {largest.relative_to(destination)}")
    if len(public_files) > 20_000:
        raise ValueError("Package exceeds the Pages Free limit of 20,000 public files")
    report = {
        "version": version, "source": str(source), "destination": str(destination),
        "sourceUnchanged": True, "allReconstructedSha256Match": True,
        "chunkBytes": CHUNK_BYTES, "streamedFiles": len(routes),
        "sourceTotalBytes": sum(record["bytes"] for record in records),
        "publicTotalBytes": sum(path.stat().st_size for path in public_files),
        "publicFileCount": len(public_files), "maxPublicFileBytes": maximum,
        "largestPublicFile": largest.relative_to(destination).as_posix(),
        "sourceIndexSha256": next(record["sha256"] for record in records if record["path"] == "index.html"),
        "packagedIndexSha256": digest_file(destination / "index.html"),
        "notes": ["Local package only; not deployed to Cloudflare.",
                  "No telemetry or game C# modifications.",
                  "Source Build paths are retained as service-worker virtual URLs.",
                  "Chunked Unity compressed files use Unity Decompression Fallback."],
        "files": records,
    }
    report_path = destination.parent / f"{destination.name}.packaging-report.json"
    report_path.write_text(json.dumps(report, ensure_ascii=False, indent=2), encoding="utf-8")
    return {"report": str(report_path), **{key: report[key] for key in (
        "version", "destination", "sourceUnchanged", "allReconstructedSha256Match",
        "streamedFiles", "sourceTotalBytes", "publicFileCount", "maxPublicFileBytes")}}


BOOTSTRAP = r'''"use strict";
(() => {
  const expectedVersion = __VERSION__;
  const workerUrl = new URL("game-sw.js", window.location.href);
  let readiness;

  function controllerVersion(controller) {
    return new Promise((resolve) => {
      const channel = new MessageChannel();
      const finish = (value) => {
        clearTimeout(timer);
        channel.port1.close();
        resolve(value);
      };
      const timer = setTimeout(() => finish(null), 750);
      channel.port1.onmessage = (event) => finish(event.data?.version ?? null);
      try {
        controller.postMessage({ type: "UDT3_PAGES_VERSION" }, [channel.port2]);
      } catch (_) {
        finish(null);
      }
    });
  }

  async function prepare() {
    if (!("serviceWorker" in navigator) || !window.isSecureContext) {
      throw new Error("이 웹 데모는 HTTPS 또는 localhost의 서비스 워커 지원 브라우저가 필요합니다.");
    }
    const deadline = Date.now() + 45000;
    const timeout = (promise) => new Promise((resolve, reject) => {
      const timer = setTimeout(() => reject(new Error("게임 파일 준비 시간이 초과되었습니다.")),
                               Math.max(0, deadline - Date.now()));
      promise.then((value) => { clearTimeout(timer); resolve(value); },
                   (error) => { clearTimeout(timer); reject(error); });
    });
    await timeout(navigator.serviceWorker.register(workerUrl.href, {
      scope: new URL("./", workerUrl).href, updateViaCache: "none",
    }));
    await timeout(navigator.serviceWorker.ready);
    while (Date.now() < deadline) {
      const controller = navigator.serviceWorker.controller;
      if (controller && controller.scriptURL === workerUrl.href
          && await timeout(controllerVersion(controller)) === expectedVersion) {
        return;
      }
      await timeout(new Promise((resolve) => setTimeout(resolve, 100)));
    }
    throw new Error("현재 버전의 게임 서비스 워커를 준비하지 못했습니다.");
  }

  window.udt3PagesReady = () => readiness ??= prepare();
  window.udt3PagesCreateUnityInstance = async (...args) => {
    await window.udt3PagesReady();
    if (typeof window.createUnityInstance !== "function") {
      throw new Error("Unity 실행 함수를 찾을 수 없습니다.");
    }
    args[1] = { ...args[1], autoSyncPersistentDataPath: true };
    const instance = await window.createUnityInstance(...args);
    window.udt3UnityInstance = instance;
    return instance;
  };
})();'''


SERVICE_WORKER = r'''/* Reassemble static Unity chunks without an extra whole-file Blob. */
"use strict";
const BUILD_VERSION = __VERSION__;
const FILES = __ROUTES__;
const SCOPE = new URL(self.registration.scope);
self.addEventListener("install", (event) => event.waitUntil(self.skipWaiting()));
self.addEventListener("activate", (event) => event.waitUntil(self.clients.claim()));
self.addEventListener("message", (event) => {
  if (event.data?.type === "UDT3_PAGES_VERSION") {
    event.ports[0]?.postMessage({ version: BUILD_VERSION });
  }
});
self.addEventListener("fetch", (event) => {
  const url = new URL(event.request.url);
  if (url.origin !== SCOPE.origin || !url.pathname.startsWith(SCOPE.pathname)) return;
  let key;
  try { key = decodeURIComponent(url.pathname.slice(SCOPE.pathname.length)); }
  catch (_) { return; }
  const file = FILES[key];
  if (!file || !["GET", "HEAD"].includes(event.request.method)) return;
  event.respondWith(streamFile(event.request, file));
});

function streamFile(request, file) {
  // These are original compressed .unityweb bytes. Each .bin is an arbitrary
  // byte range, not a standalone gzip stream. Unity's fallback handles decoding.
  const headers = {
    "Content-Type": file.contentType, "Content-Length": String(file.bytes),
    "Cache-Control": "no-store", "X-UDT3-Build": BUILD_VERSION,
  };
  if (request.method === "HEAD") return new Response(null, { headers });
  const abort = new AbortController();
  let part = 0, reader = null, bytes = 0, currentBytes = 0, expected = 0;
  const body = new ReadableStream({
    async pull(controller) {
      try {
        for (;;) {
          if (reader) {
            const result = await reader.read();
            if (!result.done) {
              currentBytes += result.value.byteLength;
              bytes += result.value.byteLength;
              if (currentBytes > expected || bytes > file.bytes) {
                throw new Error("Unity asset chunk exceeds its declared size");
              }
              controller.enqueue(result.value);
              return;
            }
            if (currentBytes !== expected) throw new Error("Unity asset chunk is incomplete");
            reader.releaseLock();
            reader = null;
          }
          if (part >= file.chunks.length) {
            if (bytes !== file.bytes) throw new Error("Unity asset length mismatch");
            controller.close();
            return;
          }
          const chunk = file.chunks[part++];
          const response = await fetch(new URL(chunk.url, SCOPE), {
            credentials: "same-origin", cache: "force-cache", signal: abort.signal,
          });
          if (!response.ok || !response.body
              || (response.headers.get("Content-Type") || "").includes("text/html")) {
            throw new Error("Unity asset chunk request failed: " + response.status);
          }
          expected = chunk.bytes;
          currentBytes = 0;
          reader = response.body.getReader();
        }
      } catch (error) {
        abort.abort();
        if (reader) reader.cancel().catch(() => {});
        controller.error(error);
      }
    },
    cancel() {
      abort.abort();
      if (reader) return reader.cancel();
    },
  });
  return new Response(body, { headers });
}'''


HEADERS = f'''# Cloudflare Pages static assets; no Functions or R2 are used.
/{SERVICE_WORKER_NAME}
  Cache-Control: no-store
/{CHUNK_DIRECTORY}/*
  Content-Type: application/octet-stream
  Cache-Control: public, max-age=31536000, immutable, no-transform
'''


def main() -> None:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--source", type=Path, default=DEFAULT_SOURCE)
    parser.add_argument("--dest", type=Path, default=DEFAULT_DEST)
    args = parser.parse_args()
    print(json.dumps(package(args.source, args.dest), ensure_ascii=False, indent=2))


if __name__ == "__main__":
    main()
