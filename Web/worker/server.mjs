import { handleTelemetry } from "./telemetry.mjs";

// The assembly script replaces this object with byte-preserving base64 assets.
const EMBEDDED_ASSETS =
/* UDT3_EMBEDDED_ASSETS_START */
{}
/* UDT3_EMBEDDED_ASSETS_END */;
const STREAMED_ASSETS =
/* UDT3_STREAMED_ASSETS_START */
{}
/* UDT3_STREAMED_ASSETS_END */;
const UPLOADS_ENABLED = /* UDT3_UPLOADS_ENABLED */ true;

export const MAX_UPLOAD_BYTES = 20 * 1024 * 1024;
const UPLOAD_PREFIX = "/__udt3-upload/";
const IMMUTABLE_CACHE = "private, max-age=31536000, immutable, no-transform";
const encoder = new TextEncoder();
const BUILD_KEY = /^unity\/Build\/([a-f0-9]{24})\/([A-Za-z0-9_-][A-Za-z0-9._-]*\.(?:loader\.js|data\.unityweb|framework\.js\.unityweb|wasm\.unityweb))$/;
const MEDIA_KEY = /^unity\/media\/([a-f0-9]{24})\/([A-Za-z0-9_-][A-Za-z0-9._-]*\.bundle\.gz)$/;
const CHUNK_KEY = /^unity\/chunks\/[a-f0-9]{24}-[0-9]{4}\.bin$/;

function validKey(key) {
  return BUILD_KEY.test(key) || MEDIA_KEY.test(key) || CHUNK_KEY.test(key);
}

function contentType(key) {
  return key.endsWith(".loader.js") ? "text/javascript; charset=utf-8" : "application/octet-stream";
}

function reply(status, message, head = false, extraHeaders = {}) {
  return new Response(head ? null : message, {
    status,
    headers: { "Content-Type": "text/plain; charset=utf-8", "Cache-Control": "no-store", "X-Content-Type-Options": "nosniff", ...extraHeaders },
  });
}

function json(status, value) {
  return new Response(JSON.stringify(value), {
    status,
    headers: { "Content-Type": "application/json; charset=utf-8", "Cache-Control": "no-store", "X-Content-Type-Options": "nosniff" },
  });
}

function hex(bytes) {
  return Array.from(new Uint8Array(bytes), (value) => value.toString(16).padStart(2, "0")).join("");
}

async function authorized(request, secret) {
  const supplied = request.headers.get("X-UDT3-Upload-Token");
  if (typeof secret !== "string" || secret.length < 32 || !supplied || supplied.length > 1024) return false;
  const [expectedHash, actualHash] = await Promise.all([
    crypto.subtle.digest("SHA-256", encoder.encode(secret)),
    crypto.subtle.digest("SHA-256", encoder.encode(supplied)),
  ]);
  const expected = new Uint8Array(expectedHash);
  const actual = new Uint8Array(actualHash);
  let difference = 0;
  for (let index = 0; index < expected.length; index += 1) difference |= expected[index] ^ actual[index];
  return difference === 0;
}

async function readUpload(request, declaredLength) {
  if (!request.body) throw Object.assign(new Error("Upload body is required."), { status: 400 });
  const reader = request.body.getReader();
  // A fixed bound avoids retaining chunks plus a second complete body copy.
  const bytes = new Uint8Array(declaredLength);
  let length = 0;
  try {
    for (;;) {
      const { value, done } = await reader.read();
      if (done) break;
      if (length + value.byteLength > declaredLength || length + value.byteLength > MAX_UPLOAD_BYTES) {
        await reader.cancel();
        throw Object.assign(new Error("Upload body exceeds its declared length."), { status: 413 });
      }
      bytes.set(value, length);
      length += value.byteLength;
    }
  } finally {
    reader.releaseLock();
  }
  if (length !== declaredLength) throw Object.assign(new Error("Content-Length does not match the upload body."), { status: 400 });
  return bytes;
}

function sameObject(object, bytes, sha256) {
  return object?.size === bytes && object.customMetadata?.sha256 === sha256;
}

async function upload(request, env, url) {
  if (!await authorized(request, env.UDT3_UPLOAD_SECRET)) return reply(403, "Upload authorization failed.");
  if (request.method !== "PUT" && request.method !== "POST") return reply(405, "Use PUT or POST.", false, { Allow: "PUT, POST" });
  if (url.search || url.hash) return reply(400, "Upload URLs must not contain a query or fragment.");
  const key = url.pathname.slice(UPLOAD_PREFIX.length);
  if (!validKey(key)) return reply(400, "Upload path is not an allowed content-addressed Unity asset.");
  const origin = request.headers.get("Origin");
  if (origin && origin !== url.origin) return reply(403, "Cross-origin uploads are not allowed.");
  if (request.headers.has("Content-Encoding")) return reply(400, "Upload original file bytes without Content-Encoding.");
  const rawLength = request.headers.get("Content-Length");
  if (!rawLength || !/^[0-9]+$/.test(rawLength)) return reply(411, "Content-Length is required.");
  const length = Number(rawLength);
  if (!Number.isSafeInteger(length) || length <= 0 || length > MAX_UPLOAD_BYTES) return reply(413, "Upload must contain 1 through 20971520 bytes.");
  const expectedSha = request.headers.get("X-Content-SHA256");
  if (!expectedSha || !/^[a-f0-9]{64}$/.test(expectedSha)) return reply(400, "X-Content-SHA256 must contain a lowercase SHA-256 hex digest.");
  if (!env.BUCKET) return reply(503, "R2 storage is unavailable.");

  const bytes = await readUpload(request, length);
  const actualSha = hex(await crypto.subtle.digest("SHA-256", bytes));
  if (actualSha !== expectedSha) return reply(422, "Upload SHA-256 does not match its body.");
  const buildMatch = BUILD_KEY.exec(key) || MEDIA_KEY.exec(key);
  if (buildMatch && buildMatch[1] !== actualSha.slice(0, 24)) return reply(422, "Build path hash does not match its body.");
  // Chunk path hashes identify the complete original asset, not each chunk.
  const existing = await env.BUCKET.head(key);
  if (existing) {
    return sameObject(existing, length, actualSha)
      ? json(200, { key, bytes: length, sha256: actualSha, alreadyPresent: true })
      : reply(409, "This immutable key already contains different or unverified content.");
  }
  const stored = await env.BUCKET.put(key, bytes, {
    onlyIf: new Headers({ "If-None-Match": "*" }),
    sha256: actualSha,
    httpMetadata: { contentType: contentType(key), cacheControl: IMMUTABLE_CACHE },
    customMetadata: { sha256: actualSha },
  });
  if (!stored) {
    const winner = await env.BUCKET.head(key);
    return sameObject(winner, length, actualSha)
      ? json(200, { key, bytes: length, sha256: actualSha, alreadyPresent: true })
      : reply(409, "Another upload already claimed this immutable key.");
  }
  return json(201, { key, bytes: length, sha256: actualSha, alreadyPresent: false });
}

function embeddedResponse(asset, key, head) {
  const headers = new Headers({
    "Content-Type": asset.contentType,
    "Cache-Control": key.startsWith("unity/") ? IMMUTABLE_CACHE : "no-store",
    "Content-Length": String(asset.bytes),
    "X-Content-Type-Options": "nosniff",
  });
  if (asset.sha256) headers.set("ETag", `"${asset.sha256}"`);
  const body = head ? null : Uint8Array.from(atob(asset.bodyBase64), (character) => character.charCodeAt(0));
  return new Response(body, { headers });
}

async function unityResponse(request, env, key, head) {
  if (!validKey(key)) return reply(404, "Unity asset not found.", head);
  if (!env.BUCKET) return reply(503, "R2 storage is unavailable.", head);
  const object = head ? await env.BUCKET.head(key) : await env.BUCKET.get(key);
  if (!object) return reply(404, "Unity asset not found.", head);
  const headers = new Headers({
    "Content-Type": contentType(key),
    "Content-Length": String(object.size),
    "Cache-Control": IMMUTABLE_CACHE,
    "X-Content-Type-Options": "nosniff",
  });
  if (object.httpEtag) headers.set("ETag", object.httpEtag);
  if (object.customMetadata?.sha256) headers.set("X-Content-SHA256", object.customMetadata.sha256);
  // AssetBundle gzip is decoded by the browser before Unity reads LZ4 content.
  // .unityweb keeps its existing loader-managed decompression contract.
  if (MEDIA_KEY.test(key)) headers.set("Content-Encoding", "gzip");
  return new Response(head ? null : object.body, { headers, ...(MEDIA_KEY.test(key) ? { encodeBody: "manual" } : {}) });
}

function streamedResponse(env, asset, head) {
  if (!env.BUCKET) return reply(503, "R2 storage is unavailable.", head);
  const headers = new Headers({
    "Content-Type": "application/octet-stream",
    "Content-Length": String(asset.bytes),
    "Cache-Control": IMMUTABLE_CACHE,
    "X-Content-Type-Options": "nosniff",
    "X-Content-SHA256": asset.sha256,
    ETag: `"${asset.sha256}"`,
  });
  if (asset.encoding === "gzip") headers.set("Content-Encoding", "gzip");
  if (head) return new Response(null, { headers, ...(asset.encoding === "gzip" ? { encodeBody: "manual" } : {}) });

  let reader = null;
  let chunkIndex = 0;
  let chunkBytes = 0;
  let totalBytes = 0;
  let terminal = false;
  async function cleanReader(reason) {
    const current = reader;
    reader = null;
    if (!current) return;
    try { await current.cancel(reason); }
    catch { /* Preserve the original stream failure or cancellation. */ }
    finally { current.releaseLock(); }
  }
  const source = new ReadableStream({
    async pull(controller) {
      try {
        while (!terminal) {
          if (!reader) {
            if (chunkIndex === asset.chunks.length) {
              if (totalBytes !== asset.bytes) throw new Error("Unity asset length mismatch.");
              terminal = true;
              controller.close();
              return;
            }
            const chunk = asset.chunks[chunkIndex];
            const object = await env.BUCKET.get(chunk.url);
            // R2 get cannot be aborted. Dispose of a late body after client cancellation.
            if (terminal) {
              if (object?.body) await object.body.cancel();
              return;
            }
            if (!object?.body || object.size !== chunk.bytes) {
              if (object?.body) await object.body.cancel();
              throw new Error("Unity chunk is missing or has an invalid length.");
            }
            reader = object.body.getReader();
            chunkBytes = 0;
          }
          const current = reader;
          const { value, done } = await current.read();
          if (terminal) return;
          const chunk = asset.chunks[chunkIndex];
          if (done) {
            current.releaseLock();
            reader = null;
            if (chunkBytes !== chunk.bytes) throw new Error("Unity chunk body is truncated.");
            chunkIndex += 1;
            continue;
          }
          if (chunkBytes + value.byteLength > chunk.bytes || totalBytes + value.byteLength > asset.bytes) throw new Error("Unity chunk body exceeds its declared length.");
          chunkBytes += value.byteLength;
          totalBytes += value.byteLength;
          controller.enqueue(value);
          return;
        }
      } catch {
        if (!terminal) {
          terminal = true;
          await cleanReader();
          controller.error(new Error("Unity asset stream failed. Please retry."));
        }
      }
    },
    async cancel(reason) {
      terminal = true;
      await cleanReader(reason);
    },
  }, { highWaterMark: 0 });
  // Workers derives Content-Length from a FixedLengthStream, rather than a header alone.
  const body = typeof globalThis.FixedLengthStream === "function"
    ? source.pipeThrough(new globalThis.FixedLengthStream(asset.bytes))
    : source;
  return new Response(body, { headers, ...(asset.encoding === "gzip" ? { encodeBody: "manual" } : {}) });
}

export function createWorker(assets = EMBEDDED_ASSETS, uploadsEnabled = UPLOADS_ENABLED, streamedAssets = STREAMED_ASSETS) {
  return {
    async fetch(request, env = {}) {
      const head = request.method === "HEAD";
      try {
        const url = new URL(request.url);
        const telemetry = await handleTelemetry(request, env, url);
        if (telemetry) return telemetry;
        if (url.pathname.startsWith(UPLOAD_PREFIX)) {
          if (!uploadsEnabled || !env.UDT3_UPLOAD_SECRET) return reply(404, "Not found.", head);
          return await upload(request, env, url);
        }
        if (request.method !== "GET" && !head) return reply(405, "Use GET or HEAD.", false, { Allow: "GET, HEAD" });
        const key = url.pathname === "/" ? "index.html" : url.pathname.slice(1);
        if (Object.hasOwn(assets, key)) return embeddedResponse(assets[key], key, head);
        if (Object.hasOwn(streamedAssets, key)) return streamedResponse(env, streamedAssets[key], head);
        if (key.startsWith("unity/")) return await unityResponse(request, env, key, head);
        return reply(404, "Not found.", head);
      } catch (error) {
        if (error.status) return reply(error.status, error.message, head);
        // Provider errors can contain infrastructure details; never echo them.
        return reply(503, "Asset service is unavailable. Please retry.", head);
      }
    },
  };
}

export default createWorker();
