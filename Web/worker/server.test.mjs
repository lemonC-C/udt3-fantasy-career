import test from "node:test";
import assert from "node:assert/strict";
import { createHash } from "node:crypto";
import { gzipSync, gunzipSync } from "node:zlib";
import { createWorker, MAX_UPLOAD_BYTES } from "./server.mjs";

const secret = "local-mock-only-not-a-hosted-secret-0000000000";
const digest = (bytes) => createHash("sha256").update(bytes).digest("hex");
const chunkKey = `unity/chunks/${"a".repeat(24)}-0000.bin`;
const buildKey = (bytes, name = "Demo.wasm.unityweb") => `unity/Build/${digest(bytes).slice(0, 24)}/${name}`;

class Bucket {
  objects = new Map();
  putCalls = 0;
  async head(key) {
    const object = this.objects.get(key);
    return object ? { ...object, body: undefined } : null;
  }
  async get(key) {
    const object = this.objects.get(key);
    return object ? { ...object, body: new Response(object.bytes).body } : null;
  }
  async put(key, value, options) {
    this.putCalls += 1;
    assert.equal(options.onlyIf.get("If-None-Match"), "*");
    if (this.objects.has(key)) return null;
    const bytes = Uint8Array.from(value);
    assert.equal(options.sha256, digest(bytes));
    const object = { key, bytes, size: bytes.length, customMetadata: options.customMetadata, httpEtag: `"etag-${this.putCalls}"`, httpMetadata: options.httpMetadata };
    this.objects.set(key, object);
    return object;
  }
}

test("remote media gzip upload retains encoded length/hash and browser decoding header", async () => {
  const raw=Buffer.from("LZ4 AssetBundle wire fixture");const bytes=gzipSync(raw);
  const key=`unity/media/${digest(bytes).slice(0,24)}/prologue.bundle.gz`;
  const BUCKET=new Bucket(),worker=createWorker(),env={BUCKET,UDT3_UPLOAD_SECRET:secret};
  assert.equal((await worker.fetch(uploadRequest(key,bytes),env)).status,201);
  const response=await worker.fetch(new Request(`https://demo.invalid/${key}`),env);
  assert.equal(response.status,200);assert.equal(response.headers.get("Content-Encoding"),"gzip");
  assert.equal(response.headers.get("Content-Length"),String(bytes.length));
  assert.equal(response.headers.get("X-Content-SHA256"),digest(bytes));
  assert.deepEqual(gunzipSync(Buffer.from(await response.arrayBuffer())),raw);
  const bad=`unity/media/${"0".repeat(24)}/life.bundle.gz`;
  assert.equal((await worker.fetch(uploadRequest(bad,bytes),env)).status,422);
  const head=await worker.fetch(new Request(`https://demo.invalid/${key}`,{method:"HEAD"}),env);
  assert.equal(head.headers.get("Content-Encoding"),"gzip");assert.equal((await head.arrayBuffer()).byteLength,0);
});

test("chunked remote media preserves one gzip stream across chunks and keeps HEAD read-free",async()=>{
  const raw=Buffer.from("Remote assets should decode only once in the browser.");const bytes=gzipSync(raw),hash=digest(bytes);
  const key=`unity/media/${hash.slice(0,24)}/life.bundle.gz`;
  const chunks=[bytes.subarray(0,11),bytes.subarray(11)].map((b,i)=>({url:`unity/chunks/${hash.slice(0,24)}-${String(i).padStart(4,"0")}.bin`,bytes:b.length}));
  const BUCKET=new Bucket();for(let i=0;i<chunks.length;i++)BUCKET.objects.set(chunks[i].url,{size:chunks[i].bytes,bytes:i?bytes.subarray(11):bytes.subarray(0,11)});
  const worker=createWorker({},false,{[key]:{bytes:bytes.length,sha256:hash,chunks,encoding:"gzip"}});
  let reads=0;const env={BUCKET:{get:async k=>{reads++;return BUCKET.get(k);}}};
  const head=await worker.fetch(new Request(`https://demo.invalid/${key}`,{method:"HEAD"}),env);
  assert.equal(head.status,200);assert.equal(head.headers.get("Content-Encoding"),"gzip");assert.equal(reads,0);
  const response=await worker.fetch(new Request(`https://demo.invalid/${key}`),env);
  assert.deepEqual(gunzipSync(Buffer.from(await response.arrayBuffer())),raw);assert.equal(reads,2);
});

function uploadRequest(key, bytes, { method = "PUT", headers = {}, path = null } = {}) {
  return new Request(`https://demo.invalid${path ?? `/__udt3-upload/${key}`}`, {
    method,
    headers: { "X-UDT3-Upload-Token": secret, "X-Content-SHA256": digest(bytes), "Content-Length": String(bytes.length), ...headers },
    body: method === "GET" || method === "HEAD" ? undefined : bytes,
  });
}

test("POST upload preserves binary bytes; GET and HEAD retain length, hash and MIME without Content-Encoding", async () => {
  const bytes = Uint8Array.from([31, 139, 0, 255, 128, 9, 10]);
  const key = buildKey(bytes);
  const BUCKET = new Bucket();
  const worker = createWorker();
  const env = { BUCKET, UDT3_UPLOAD_SECRET: secret };
  const created = await worker.fetch(uploadRequest(key, bytes, { method: "POST" }), env);
  assert.equal(created.status, 201);
  const response = await worker.fetch(new Request(`https://demo.invalid/${key}`), env);
  assert.equal(response.status, 200);
  assert.deepEqual(new Uint8Array(await response.arrayBuffer()), bytes);
  assert.equal(response.headers.get("Content-Length"), String(bytes.length));
  assert.equal(response.headers.get("X-Content-SHA256"), digest(bytes));
  assert.equal(response.headers.get("Content-Encoding"), null);
  assert.equal(response.headers.get("Content-Type"), "application/octet-stream");
  assert.match(response.headers.get("Cache-Control"), /private.*immutable/);
  const head = await worker.fetch(new Request(`https://demo.invalid/${key}`, { method: "HEAD" }), env);
  assert.equal(head.status, 200);
  assert.equal(head.headers.get("Content-Length"), String(bytes.length));
  assert.equal((await head.arrayBuffer()).byteLength, 0);
});

test("chunk hash prefix belongs to its original asset; request body still requires its own SHA256", async () => {
  const bytes = Buffer.from("chunk whose hash differs from the complete file");
  const BUCKET = new Bucket();
  const response = await createWorker().fetch(uploadRequest(chunkKey, bytes), { BUCKET, UDT3_UPLOAD_SECRET: secret });
  assert.equal(response.status, 201);
  assert.notEqual(digest(bytes).slice(0, 24), "a".repeat(24));
  assert.equal(BUCKET.objects.get(chunkKey).customMetadata.sha256, digest(bytes));
});

test("same upload is idempotent and immutable conflicts cannot overwrite", async () => {
  const bytes = Buffer.from("first chunk");
  const BUCKET = new Bucket();
  const worker = createWorker();
  const env = { BUCKET, UDT3_UPLOAD_SECRET: secret };
  assert.equal((await worker.fetch(uploadRequest(chunkKey, bytes), env)).status, 201);
  const repeat = await worker.fetch(uploadRequest(chunkKey, bytes), env);
  assert.equal(repeat.status, 200);
  assert.equal((await repeat.json()).alreadyPresent, true);
  assert.equal((await worker.fetch(uploadRequest(chunkKey, Buffer.from("different chunk")), env)).status, 409);
  assert.deepEqual(BUCKET.objects.get(chunkKey).bytes, Uint8Array.from(bytes));
  assert.equal(BUCKET.putCalls, 1);
});

test("concurrent equal uploads use a conditional put and both succeed safely", async () => {
  const bytes = Buffer.from("concurrent chunk");
  const BUCKET = new Bucket();
  const worker = createWorker();
  const env = { BUCKET, UDT3_UPLOAD_SECRET: secret };
  const results = await Promise.all([worker.fetch(uploadRequest(chunkKey, bytes), env), worker.fetch(uploadRequest(chunkKey, bytes), env)]);
  assert.deepEqual(results.map((result) => result.status).sort(), [200, 201]);
  assert.equal(BUCKET.objects.size, 1);
});

test("no secret, wrong secret, short configured secret and disabled production endpoint reject writes", async () => {
  const bytes = Buffer.from("private write");
  const BUCKET = new Bucket();
  const worker = createWorker();
  assert.equal((await worker.fetch(uploadRequest(chunkKey, bytes), { BUCKET })).status, 404);
  assert.equal((await worker.fetch(uploadRequest(chunkKey, bytes, { headers: { "X-UDT3-Upload-Token": "incorrect" } }), { BUCKET, UDT3_UPLOAD_SECRET: secret })).status, 403);
  assert.equal((await worker.fetch(uploadRequest(chunkKey, bytes), { BUCKET, UDT3_UPLOAD_SECRET: "short" })).status, 403);
  assert.equal((await createWorker({}, false).fetch(uploadRequest(chunkKey, bytes), { BUCKET, UDT3_UPLOAD_SECRET: secret })).status, 404);
  assert.equal(BUCKET.putCalls, 0);
});

test("unsupported methods, paths, query, cross-origin and encoded uploads reject writes", async () => {
  const bytes = Buffer.from("restricted path");
  const env = { BUCKET: new Bucket(), UDT3_UPLOAD_SECRET: secret };
  const worker = createWorker();
  for (const key of ["host.js", "unity/Build/nohash/Demo.loader.js", `unity/Build/${"a".repeat(24)}/bad.html`, `unity/chunks/${"a".repeat(24)}-0.bin`, `unity/chunks/${"a".repeat(24)}-0000.bin%2fextra`]) {
    assert.equal((await worker.fetch(uploadRequest(key, bytes), env)).status, 400, key);
  }
  assert.equal((await worker.fetch(uploadRequest(chunkKey, bytes, { method: "PATCH" }), env)).status, 405);
  assert.equal((await worker.fetch(uploadRequest(chunkKey, bytes, { path: `/__udt3-upload/${chunkKey}?overwrite=1` }), env)).status, 400);
  assert.equal((await worker.fetch(uploadRequest(chunkKey, bytes, { headers: { Origin: "https://other.invalid" } }), env)).status, 403);
  assert.equal((await worker.fetch(uploadRequest(chunkKey, bytes, { headers: { "Content-Encoding": "gzip" } }), env)).status, 400);
  assert.equal(env.BUCKET.putCalls, 0);
});

test("digest and Build path mismatches reject before R2 mutation", async () => {
  const bytes = Buffer.from("checked bytes");
  const env = { BUCKET: new Bucket(), UDT3_UPLOAD_SECRET: secret };
  const worker = createWorker();
  assert.equal((await worker.fetch(uploadRequest(chunkKey, bytes, { headers: { "X-Content-SHA256": "0".repeat(64) } }), env)).status, 422);
  assert.equal((await worker.fetch(uploadRequest(chunkKey, bytes, { headers: { "X-Content-SHA256": "bad" } }), env)).status, 400);
  assert.equal((await worker.fetch(uploadRequest(`unity/Build/${"0".repeat(24)}/Demo.wasm.unityweb`, bytes), env)).status, 422);
  assert.equal(env.BUCKET.putCalls, 0);
});

test("20MiB boundary succeeds, larger declarations and actual body overruns fail", async () => {
  const worker = createWorker();
  const env = { BUCKET: new Bucket(), UDT3_UPLOAD_SECRET: secret };
  const maximum = new Uint8Array(MAX_UPLOAD_BYTES);
  assert.equal((await worker.fetch(uploadRequest(chunkKey, maximum), env)).status, 201);
  const small = Buffer.from("123");
  assert.equal((await worker.fetch(uploadRequest(chunkKey, small, { headers: { "Content-Length": String(MAX_UPLOAD_BYTES + 1) } }), env)).status, 413);
  assert.equal((await worker.fetch(uploadRequest(chunkKey, small, { headers: { "Content-Length": "2" } }), env)).status, 413);
  assert.equal((await worker.fetch(uploadRequest(chunkKey, small, { headers: { "Content-Length": "4" } }), env)).status, 400);
  const missingLength = uploadRequest(chunkKey, small);
  missingLength.headers.delete("Content-Length");
  assert.equal((await worker.fetch(missingLength, env)).status, 411);
});

test("embedded files preserve non-ASCII UTF8 bytes, host cache controls and loader address", async () => {
  const bytes = Buffer.from("<!doctype html><p>검은 바다 🌊</p>\n");
  const loader = Buffer.from("window.createUnityInstance = function() {};\n");
  const asset = (data, contentType) => ({ bodyBase64: data.toString("base64"), bytes: data.length, sha256: digest(data), contentType });
  const loaderKey = buildKey(loader, "Demo.loader.js");
  const worker = createWorker({ "index.html": asset(bytes, "text/html; charset=utf-8"), [loaderKey]: asset(loader, "text/javascript; charset=utf-8") });
  const response = await worker.fetch(new Request("https://demo.invalid/"));
  assert.deepEqual(Buffer.from(await response.arrayBuffer()), bytes);
  assert.equal(response.headers.get("Cache-Control"), "no-store");
  const loaderResponse = await worker.fetch(new Request(`https://demo.invalid/${loaderKey}`));
  assert.deepEqual(Buffer.from(await loaderResponse.arrayBuffer()), loader);
  assert.match(loaderResponse.headers.get("Cache-Control"), /immutable/);
  const head = await worker.fetch(new Request("https://demo.invalid/", { method: "HEAD" }));
  assert.equal(head.headers.get("Content-Length"), String(bytes.length));
  assert.equal((await head.arrayBuffer()).byteLength, 0);
});

test("missing Unity files remain 404, never HTML; provider errors are sanitized", async () => {
  const worker = createWorker();
  assert.equal((await worker.fetch(new Request(`https://demo.invalid/${chunkKey}`), { BUCKET: new Bucket() })).status, 404);
  assert.equal((await worker.fetch(new Request(`https://demo.invalid/${chunkKey}`))).status, 503);
  const failed = await worker.fetch(new Request(`https://demo.invalid/${chunkKey}`), { BUCKET: { async get() { throw new Error("internal-token-must-not-escape"); } } });
  assert.equal(failed.status, 503);
  assert.doesNotMatch(await failed.text(), /internal-token/);
  assert.equal((await worker.fetch(new Request("https://demo.invalid/unknown"))).status, 404);
  assert.equal((await worker.fetch(new Request("https://demo.invalid/", { method: "POST" }))).status, 405);
});

function streamFixture(overrides = {}) {
  const bytes = [Buffer.from([31, 139, 0, 255]), Buffer.from([128, 7, 9])];
  const complete = Buffer.concat(bytes);
  const sha256 = digest(complete);
  const key = buildKey(complete, "Demo.data.unityweb");
  const chunks = bytes.map((part, index) => ({ url: `unity/chunks/${sha256.slice(0, 24)}-${String(index).padStart(4, "0")}.bin`, bytes: part.length }));
  const calls = [];
  const BUCKET = {
    async get(url) {
      calls.push(url);
      const index = chunks.findIndex((chunk) => chunk.url === url);
      return { size: bytes[index].length, body: new Response(bytes[index]).body };
    },
    ...overrides,
  };
  return { worker: createWorker({}, false, { [key]: { bytes: complete.length, sha256, chunks } }), key, chunks, bytes, complete, BUCKET, calls };
}

test("virtual asset streams chunks sequentially with exact bytes, length and no encoding", async () => {
  const fixture = streamFixture();
  const response = await fixture.worker.fetch(new Request(`https://demo.invalid/${fixture.key}`), { BUCKET: fixture.BUCKET });
  assert.equal(response.status, 200);
  assert.equal(response.headers.get("Content-Length"), String(fixture.complete.length));
  assert.match(response.headers.get("Cache-Control"), /no-transform/);
  assert.equal(response.headers.get("Content-Encoding"), null);
  assert.deepEqual(Buffer.from(await response.arrayBuffer()), fixture.complete);
  assert.deepEqual(fixture.calls, fixture.chunks.map((chunk) => chunk.url));
});

test("virtual HEAD reads no R2 objects and returns the complete length", async () => {
  const fixture = streamFixture();
  const response = await fixture.worker.fetch(new Request(`https://demo.invalid/${fixture.key}`, { method: "HEAD" }), { BUCKET: fixture.BUCKET });
  assert.equal(response.status, 200);
  assert.equal(Number(response.headers.get("Content-Length")), fixture.complete.length);
  assert.equal((await response.arrayBuffer()).byteLength, 0);
  assert.deepEqual(fixture.calls, []);
});

test("missing chunks, wrong object size, truncation, overflow and read/get errors fail the virtual stream", async () => {
  const cases = [
    async () => null,
    async () => ({ size: 5, body: new Response(new Uint8Array(5)).body }),
    async () => ({ size: 4, body: new Response(new Uint8Array(3)).body }),
    async () => ({ size: 4, body: new Response(new Uint8Array(5)).body }),
    async () => { throw new Error("private R2 error"); },
    async () => ({ size: 4, body: new ReadableStream({ pull(controller) { controller.error(new Error("private read error")); } }) }),
  ];
  for (const get of cases) {
    const fixture = streamFixture({ get });
    const response = await fixture.worker.fetch(new Request(`https://demo.invalid/${fixture.key}`), { BUCKET: fixture.BUCKET });
    await assert.rejects(response.arrayBuffer(), /Unity asset stream failed/);
  }
});

test("cancel closes the active chunk and never starts the next chunk", async () => {
  let canceled = 0;
  let gets = 0;
  const fixture = streamFixture({
    async get() {
      gets += 1;
      return { size: 4, body: new ReadableStream({ pull(controller) { controller.enqueue(new Uint8Array([1])); }, cancel() { canceled += 1; } }) };
    },
  });
  const response = await fixture.worker.fetch(new Request(`https://demo.invalid/${fixture.key}`), { BUCKET: fixture.BUCKET });
  const reader = response.body.getReader();
  assert.equal((await reader.read()).value.length, 1);
  await reader.cancel("client stopped");
  assert.equal(canceled, 1);
  assert.equal(gets, 1);
});

test("cancel while R2 get is pending disposes of the late body without enqueueing", async () => {
  let resolveGet;
  let canceled = 0;
  let gets = 0;
  const pending = new Promise((resolve) => { resolveGet = resolve; });
  const fixture = streamFixture({ get() { gets += 1; return pending; } });
  const response = await fixture.worker.fetch(new Request(`https://demo.invalid/${fixture.key}`), { BUCKET: fixture.BUCKET });
  const reader = response.body.getReader();
  const reading = reader.read();
  await Promise.resolve();
  await reader.cancel("client stopped during get");
  resolveGet({ size: 4, body: new ReadableStream({ cancel() { canceled += 1; } }) });
  assert.equal((await reading).done, true);
  await new Promise((resolve) => setImmediate(resolve));
  assert.equal(canceled, 1);
  assert.equal(gets, 1);
});

test("Workers FixedLengthStream receives the total byte count and passes the exact body", async () => {
  const previous = globalThis.FixedLengthStream;
  let expectedLength;
  globalThis.FixedLengthStream = class extends TransformStream {
    constructor(length) { super(); expectedLength = length; }
  };
  try {
    const fixture = streamFixture();
    const response = await fixture.worker.fetch(new Request(`https://demo.invalid/${fixture.key}`), { BUCKET: fixture.BUCKET });
    assert.deepEqual(Buffer.from(await response.arrayBuffer()), fixture.complete);
    assert.equal(expectedLength, fixture.complete.length);
  } finally {
    if (previous === undefined) delete globalThis.FixedLengthStream;
    else globalThis.FixedLengthStream = previous;
  }
});
