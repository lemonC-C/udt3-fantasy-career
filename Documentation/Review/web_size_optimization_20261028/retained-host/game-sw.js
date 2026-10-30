/* Stream content-addressed Unity files without duplicating the full payload. */
"use strict";
const BUILD_VERSION = "feb21f0a4a7249bfc2c8459a";
const FILES = {"unity/Build/6833a3e489a38a752881d42f/WebBuildV122Manuscripts_20261028.data.unityweb":{"bytes":528459251,"chunks":[{"url":"unity/chunks/6833a3e489a38a752881d42f-0000.bin","bytes":20971520},{"url":"unity/chunks/6833a3e489a38a752881d42f-0001.bin","bytes":20971520},{"url":"unity/chunks/6833a3e489a38a752881d42f-0002.bin","bytes":20971520},{"url":"unity/chunks/6833a3e489a38a752881d42f-0003.bin","bytes":20971520},{"url":"unity/chunks/6833a3e489a38a752881d42f-0004.bin","bytes":20971520},{"url":"unity/chunks/6833a3e489a38a752881d42f-0005.bin","bytes":20971520},{"url":"unity/chunks/6833a3e489a38a752881d42f-0006.bin","bytes":20971520},{"url":"unity/chunks/6833a3e489a38a752881d42f-0007.bin","bytes":20971520},{"url":"unity/chunks/6833a3e489a38a752881d42f-0008.bin","bytes":20971520},{"url":"unity/chunks/6833a3e489a38a752881d42f-0009.bin","bytes":20971520},{"url":"unity/chunks/6833a3e489a38a752881d42f-0010.bin","bytes":20971520},{"url":"unity/chunks/6833a3e489a38a752881d42f-0011.bin","bytes":20971520},{"url":"unity/chunks/6833a3e489a38a752881d42f-0012.bin","bytes":20971520},{"url":"unity/chunks/6833a3e489a38a752881d42f-0013.bin","bytes":20971520},{"url":"unity/chunks/6833a3e489a38a752881d42f-0014.bin","bytes":20971520},{"url":"unity/chunks/6833a3e489a38a752881d42f-0015.bin","bytes":20971520},{"url":"unity/chunks/6833a3e489a38a752881d42f-0016.bin","bytes":20971520},{"url":"unity/chunks/6833a3e489a38a752881d42f-0017.bin","bytes":20971520},{"url":"unity/chunks/6833a3e489a38a752881d42f-0018.bin","bytes":20971520},{"url":"unity/chunks/6833a3e489a38a752881d42f-0019.bin","bytes":20971520},{"url":"unity/chunks/6833a3e489a38a752881d42f-0020.bin","bytes":20971520},{"url":"unity/chunks/6833a3e489a38a752881d42f-0021.bin","bytes":20971520},{"url":"unity/chunks/6833a3e489a38a752881d42f-0022.bin","bytes":20971520},{"url":"unity/chunks/6833a3e489a38a752881d42f-0023.bin","bytes":20971520},{"url":"unity/chunks/6833a3e489a38a752881d42f-0024.bin","bytes":20971520},{"url":"unity/chunks/6833a3e489a38a752881d42f-0025.bin","bytes":4171251}]}};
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
