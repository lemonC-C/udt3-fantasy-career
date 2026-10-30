/* Stream content-addressed Unity files without duplicating the full payload. */
"use strict";
const BUILD_VERSION = "d7c0e0e33fe116e30b968bbb";
const FILES = {"unity/Build/5f3c02a510cf784d1e5f61a0/WebBuildProgressiveRetry_20261029.data.unityweb":{"bytes":24948022,"chunks":[{"url":"unity/chunks/5f3c02a510cf784d1e5f61a0-0000.bin","bytes":20971520},{"url":"unity/chunks/5f3c02a510cf784d1e5f61a0-0001.bin","bytes":3976502}]},"unity/media/68587419851d590467453bdc/prologue.bundle.gz":{"bytes":38839034,"chunks":[{"url":"unity/chunks/68587419851d590467453bdc-0000.bin","bytes":20971520},{"url":"unity/chunks/68587419851d590467453bdc-0001.bin","bytes":17867514}]},"unity/media/5df7c4eebfbff4aecb0214f9/life.bundle.gz":{"bytes":100284463,"chunks":[{"url":"unity/chunks/5df7c4eebfbff4aecb0214f9-0000.bin","bytes":20971520},{"url":"unity/chunks/5df7c4eebfbff4aecb0214f9-0001.bin","bytes":20971520},{"url":"unity/chunks/5df7c4eebfbff4aecb0214f9-0002.bin","bytes":20971520},{"url":"unity/chunks/5df7c4eebfbff4aecb0214f9-0003.bin","bytes":20971520},{"url":"unity/chunks/5df7c4eebfbff4aecb0214f9-0004.bin","bytes":16398383}]}};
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
