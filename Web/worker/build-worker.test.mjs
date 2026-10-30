import test from "node:test";
import assert from "node:assert/strict";
import { createHash } from "node:crypto";
import { mkdtemp, mkdir, readFile, writeFile, readdir, rm } from "node:fs/promises";
import { tmpdir } from "node:os";
import { resolve, dirname } from "node:path";
import { fileURLToPath } from "node:url";
import { promisify } from "node:util";
import { execFile } from "node:child_process";

const run = promisify(execFile);
const root = resolve(dirname(fileURLToPath(import.meta.url)), "..");
const builder = resolve(root, "tools/build-worker.mjs");
const digest = (bytes) => createHash("sha256").update(bytes).digest("hex");

test("assembly accepts encoded remote bundle routes and rejects undeclared browser encoding", async () => {
  await fixture(async ({ input,output,manifest })=>{
    const reportPath=resolve(input,"packaging-report.json");const report=JSON.parse(await readFile(reportPath,"utf8"));
    const bytes=Buffer.from("compressed media payload fixture"),hash=digest(bytes);
    const url=`unity/media/${hash.slice(0,24)}/prologue.bundle.gz`;
    const chunk={url:`unity/chunks/${hash.slice(0,24)}-0000.bin`,bytes:bytes.length};
    const media={url,sha256:hash,bytes:bytes.length,chunks:[chunk],encoding:"gzip"};
    report.files.push(media);await writeFile(reportPath,JSON.stringify(report));
    await run(process.execPath,[builder,"--input",input,"--output",output,"--manifest",manifest,"--disable-uploads"]);
    const source=await readFile(resolve(output,"server/index.js"),"utf8");
    const worker=(await import(`data:text/javascript;base64,${Buffer.from(source).toString("base64")}`)).default;
    const response=await worker.fetch(new Request(`https://demo.invalid/${url}`),{BUCKET:{get:async key=>{assert.equal(key,chunk.url);return {size:bytes.length,body:new Response(bytes).body};}}});
    assert.equal(response.headers.get("Content-Encoding"),"gzip");assert.equal(response.headers.get("X-Content-SHA256"),hash);
    assert.deepEqual(Buffer.from(await response.arrayBuffer()),bytes);
    delete media.encoding;await writeFile(reportPath,JSON.stringify(report));
    await assert.rejects(run(process.execPath,[builder,"--input",input,"--output",output,"--manifest",manifest]),/browser gzip/);
    media.encoding="gzip";media.url=url.replace("media/","Build/");await writeFile(reportPath,JSON.stringify(report));
    await assert.rejects(run(process.execPath,[builder,"--input",input,"--output",output,"--manifest",manifest]),/route type/);
  });
});

test("new host retains previous loader and streamed routes, with optional collector bundled", async () => {
  await fixture(async ({ input, output, manifest }) => {
    const previousLoader = Buffer.from("window.previousUnityLoader = true;\n");
    const loaderHash = digest(previousLoader), oldBytes = Buffer.from("previous Unity data"), oldHash = digest(oldBytes);
    const loaderUrl = `unity/Build/${loaderHash.slice(0,24)}/Previous.loader.js`;
    const dataUrl = `unity/Build/${oldHash.slice(0,24)}/Previous.data.unityweb`;
    const chunk = { url: `unity/chunks/${oldHash.slice(0,24)}-0000.bin`, bytes: oldBytes.length };
    await mkdir(dirname(resolve(input,loaderUrl)), { recursive: true });
    await writeFile(resolve(input,loaderUrl),previousLoader);
    await writeFile(resolve(input,"telemetry-client.js"),"globalThis.collectorReady = true;");
    const retained=resolve(input,"..","retained"); await mkdir(retained);
    await writeFile(resolve(retained,"previous.json"),JSON.stringify({ files: [
      { url:loaderUrl, bytes:previousLoader.length, sha256:loaderHash },
      { url:dataUrl, bytes:oldBytes.length, sha256:oldHash, chunks:[chunk] }
    ] }));
    const result=await run(process.execPath,[builder,"--input",input,"--output",output,"--manifest",manifest,"--disable-uploads","--retain-reports",retained]);
    const report=JSON.parse(result.stdout);assert.equal(report.embeddedFiles,8);assert.equal(report.streamedFiles,2);
    const source=await readFile(resolve(output,"server/index.js"),"utf8");
    const worker=(await import(`data:text/javascript;base64,${Buffer.from(source).toString("base64")}`)).default;
    assert.equal(await(await worker.fetch(new Request("https://demo.invalid/"+loaderUrl))).text(),previousLoader.toString());
    assert.equal((await worker.fetch(new Request("https://demo.invalid/telemetry-client.js"))).status,200);
    const body=await worker.fetch(new Request("https://demo.invalid/"+dataUrl),{BUCKET:{get:async()=>({size:oldBytes.length,body:new Response(oldBytes).body})}});
    assert.deepEqual(Buffer.from(await body.arrayBuffer()),oldBytes);
  });
});

async function fixture(callback) {
  const directory = await mkdtemp(resolve(tmpdir(), "udt3-worker-test-"));
  try {
    const input = resolve(directory, "input");
    const output = resolve(directory, "output");
    await mkdir(input);
    const loader = Buffer.from("window.createUnityInstance = async function() {};\n");
    const loaderUrl = `unity/Build/${digest(loader).slice(0, 24)}/Demo.loader.js`;
    const streamedBytes = Buffer.from("chunked Unity data");
    const dataHash = digest(streamedBytes);
    const dataUrl = `unity/Build/${dataHash.slice(0, 24)}/Demo.data.unityweb`;
    const chunks = [streamedBytes.subarray(0, 8), streamedBytes.subarray(8)].map((bytes, index) => ({ url: `unity/chunks/${dataHash.slice(0, 24)}-${String(index).padStart(4, "0")}.bin`, bytes: bytes.length }));
    const files = {
      "index.html": Buffer.from("<!doctype html><p>검증 🌊</p>\r\n"),
      "host.css": Buffer.from("body { background: black; }\n"),
      "host.js": Buffer.from("window.hostReady = true;\n"),
      "game-sw.js": Buffer.from('const BUILD_VERSION = "test-version";\n'),
      "build-manifest.json": Buffer.from(JSON.stringify({ version: "test-version", loaderUrl, config: { dataUrl }, requiresServiceWorker: false })),
      [loaderUrl]: loader,
    };
    for (const [key, bytes] of Object.entries(files)) {
      const path = resolve(input, key);
      await mkdir(dirname(path), { recursive: true });
      await writeFile(path, bytes);
    }
    await mkdir(resolve(input, "unity/chunks"), { recursive: true });
    await writeFile(resolve(input, `unity/chunks/${"a".repeat(24)}-0000.bin`), Buffer.from([31, 139, 0, 255]));
    await writeFile(resolve(input, "packaging-report.json"), JSON.stringify({ version: "test-version", files: [{ url: dataUrl, sha256: dataHash, bytes: streamedBytes.length, chunks }] }));
    const manifest = resolve(directory, "hosting.json");
    await writeFile(manifest, JSON.stringify({ project_id: "existing-test-site", d1: null, r2: { binding: "BUCKET" } }));
    await callback({ input, output, manifest, files, dataUrl, chunks, streamedBytes });
  } finally {
    // This is only the freshly created OS temporary fixture, never the checkout.
    assert.ok(directory.startsWith(resolve(tmpdir(), "udt3-worker-test-")));
    await rm(directory, { recursive: true, force: true });
  }
}

test("assembly emits only ESM+manifest, preserves all six text assets byte-for-byte and disables writes", async () => {
  await fixture(async ({ input, output, manifest, files, dataUrl, streamedBytes }) => {
    const result = await run(process.execPath, [builder, "--input", input, "--output", output, "--manifest", manifest, "--disable-uploads"]);
    const report = JSON.parse(result.stdout);
    assert.equal(report.embeddedFiles, 6);
    assert.equal(report.uploadsEnabled, false);
    assert.equal(report.streamedFiles, 1);
    assert.equal(report.streamedBytes, streamedBytes.length);
    assert.equal(report.requiresServiceWorker, false);
    assert.deepEqual((await readdir(output)).sort(), [".openai", "server"]);
    assert.deepEqual(await readdir(resolve(output, "server")), ["index.js"]);
    assert.deepEqual(await readdir(resolve(output, ".openai")), ["hosting.json"]);
    assert.deepEqual(JSON.parse(await readFile(resolve(output, ".openai/hosting.json"), "utf8")), JSON.parse(await readFile(manifest, "utf8")));
    const source = await readFile(resolve(output, "server/index.js"), "utf8");
    const worker = (await import(`data:text/javascript;base64,${Buffer.from(source).toString("base64")}`)).default;
    for (const [key, bytes] of Object.entries(files)) {
      const response = await worker.fetch(new Request(`https://demo.invalid/${key}`));
      assert.equal(response.status, 200, key);
      assert.deepEqual(Buffer.from(await response.arrayBuffer()), bytes, key);
    }
    const upload = await worker.fetch(new Request(`https://demo.invalid/__udt3-upload/unity/chunks/${"a".repeat(24)}-0000.bin`, { method: "POST", body: "closed" }), { UDT3_UPLOAD_SECRET: "this-valid-secret-must-not-enable-disabled-uploads" });
    assert.equal(upload.status, 404);
    assert.doesNotMatch(source, /this-valid-secret/);
    assert.equal((await worker.fetch(new Request(`https://demo.invalid/unity/chunks/${"a".repeat(24)}-0000.bin`))).status, 503);
    const virtualHead = await worker.fetch(new Request(`https://demo.invalid/${dataUrl}`, { method: "HEAD" }), { BUCKET: {} });
    assert.equal(virtualHead.status, 200);
    assert.equal(Number(virtualHead.headers.get("Content-Length")), streamedBytes.length);
    assert.equal((await virtualHead.arrayBuffer()).byteLength, 0);
  });
});

test("assembly refuses a static manifest without changing input or output", async () => {
  await fixture(async ({ input, output, manifest, files }) => {
    await writeFile(manifest, JSON.stringify({ project_id: "existing-test-site", static: { directory: "dist" } }));
    await assert.rejects(run(process.execPath, [builder, "--input", input, "--output", output, "--manifest", manifest]), /must remove static/);
    assert.deepEqual(await readFile(resolve(input, "index.html")), files["index.html"]);
    await assert.rejects(readdir(output), { code: "ENOENT" });
  });
});

test("assembly refuses source overwrite and unrelated files in output", async () => {
  await fixture(async ({ input, output, manifest }) => {
    await assert.rejects(run(process.execPath, [builder, "--input", input, "--output", input, "--manifest", manifest]), /must not be the input/);
    await mkdir(output);
    await writeFile(resolve(output, "do-not-delete.txt"), "retained");
    await assert.rejects(run(process.execPath, [builder, "--input", input, "--output", output, "--manifest", manifest]), /unrelated files/);
    assert.equal(await readFile(resolve(output, "do-not-delete.txt"), "utf8"), "retained");
  });
});

test("assembly rejects mismatched SW version and loader content hash", async () => {
  await fixture(async ({ input, output, manifest, files }) => {
    await writeFile(resolve(input, "game-sw.js"), 'const BUILD_VERSION = "wrong-version";');
    await assert.rejects(run(process.execPath, [builder, "--input", input, "--output", output, "--manifest", manifest]), /versions do not match/);
    await writeFile(resolve(input, "game-sw.js"), files["game-sw.js"]);
    const loader = Object.keys(files).find((key) => key.endsWith(".loader.js"));
    await writeFile(resolve(input, loader), "changed loader bytes");
    await assert.rejects(run(process.execPath, [builder, "--input", input, "--output", output, "--manifest", manifest]), /Loader bytes do not match/);
  });
});

test("assembly rejects invalid stream metadata, order, sum and manifest data mapping", async () => {
  await fixture(async ({ input, output, manifest }) => {
    const reportPath = resolve(input, "packaging-report.json");
    const original = JSON.parse(await readFile(reportPath, "utf8"));
    for (const change of [
      (report) => { report.files[0].chunks.reverse(); },
      (report) => { report.files[0].chunks[0].bytes += 1; },
      (report) => { report.files[0].chunks[0].bytes = 20971521; },
      (report) => { report.files[0].sha256 = "0".repeat(64); },
      (report) => { report.version = "old-version"; },
      (report) => { report.files = []; },
    ]) {
      const changed = structuredClone(original);
      change(changed);
      await writeFile(reportPath, JSON.stringify(changed));
      await assert.rejects(run(process.execPath, [builder, "--input", input, "--output", output, "--manifest", manifest]));
    }
  });
});
