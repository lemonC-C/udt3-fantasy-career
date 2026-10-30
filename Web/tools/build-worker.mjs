import { createHash } from "node:crypto";
import { readFile, mkdir, readdir, writeFile, rename, rm, realpath } from "node:fs/promises";
import { resolve, relative, isAbsolute, dirname, basename } from "node:path";
import { fileURLToPath } from "node:url";

const projectRoot = resolve(dirname(fileURLToPath(import.meta.url)), "..");
const argumentsList = process.argv.slice(2);
const options = {};
for (let index = 0; index < argumentsList.length; index += 1) {
  const argument = argumentsList[index];
  if (argument === "--disable-uploads") options.disableUploads = true;
  else if (["--input", "--output", "--manifest", "--retain-reports"].includes(argument) && argumentsList[index + 1] && !argumentsList[index + 1].startsWith("--")) {
    options[argument.slice(2)] = argumentsList[++index];
  } else throw new Error(`Unknown or incomplete argument: ${argument}`);
}
if (!options.input || !options.output) throw new Error("Usage: node tools/build-worker.mjs --input <packaged Unity dist> --output <Worker artifact> [--manifest <hosting.json>] [--disable-uploads]");
const inputRoot = await realpath(resolve(options.input));
async function canonicalOutput(path) {
  try { return await realpath(path); }
  catch (error) {
    if (error.code !== "ENOENT") throw error;
    return resolve(await canonicalOutput(dirname(path)), basename(path));
  }
}
// Resolve existing ancestors too: Windows short-name aliases must not bypass the input guard.
const outputRoot = await canonicalOutput(resolve(options.output));
const outputRelative = relative(inputRoot, outputRoot);
if (outputRelative === "" || (!outputRelative.startsWith("..") && !isAbsolute(outputRelative))) throw new Error("Output must not be the input directory or a child of it.");
const manifestPath = resolve(options.manifest ?? resolve(projectRoot, ".openai/hosting.json"));
const hostingManifest = JSON.parse(await readFile(manifestPath, "utf8"));
if (hostingManifest.static != null) throw new Error("Worker hosting manifest must remove static. The build never edits the source manifest.");
if (!hostingManifest.project_id) throw new Error("Preserve the existing project_id in the hosting manifest.");

async function existingFiles(directory, prefix = "") {
  let entries;
  try { entries = await readdir(directory, { withFileTypes: true }); }
  catch (error) { if (error.code === "ENOENT") return []; throw error; }
  const result = [];
  for (const entry of entries) {
    const key = `${prefix}${entry.name}`;
    if (entry.isSymbolicLink()) throw new Error(`Output contains a symbolic link: ${key}`);
    if (entry.isDirectory()) result.push(...await existingFiles(resolve(directory, entry.name), `${key}/`));
    else result.push(key);
  }
  return result;
}
const oldFiles = await existingFiles(outputRoot);
const unexpected = oldFiles.filter((key) => !["server/index.js", ".openai/hosting.json"].includes(key));
if (unexpected.length) throw new Error(`Output contains unrelated files; use an empty Worker output directory: ${unexpected.join(", ")}`);

const buildManifest = JSON.parse(await readFile(resolve(inputRoot, "build-manifest.json"), "utf8"));
const loaderKey = buildManifest.loaderUrl;
if (typeof loaderKey !== "string" || !/^\.?\/?unity\/Build\/[a-f0-9]{24}\/[A-Za-z0-9_-][A-Za-z0-9._-]*\.loader\.js$/.test(loaderKey)) throw new Error("Manifest loaderUrl must be a local content-addressed Unity loader.");
const normalizedLoader = loaderKey.replace(/^\.\//, "").replace(/^\//, "");
const staticFiles = [
  ["index.html", "text/html; charset=utf-8"],
  ["host.css", "text/css; charset=utf-8"],
  ["host.js", "text/javascript; charset=utf-8"],
  ["game-sw.js", "text/javascript; charset=utf-8"],
  ["build-manifest.json", "application/json; charset=utf-8"],
  [normalizedLoader, "text/javascript; charset=utf-8"],
];
const assets = {};
let totalEmbeddedBytes = 0;
for (const [key, contentType] of staticFiles) {
  const path = await realpath(resolve(inputRoot, key));
  const local = relative(inputRoot, path);
  if (local.startsWith("..") || isAbsolute(local)) throw new Error(`Input asset escapes its directory: ${key}`);
  const bytes = await readFile(path);
  if (bytes.byteLength > 1024 * 1024) throw new Error(`Embedded host asset exceeds 1 MiB: ${key}`);
  // The host contract contains only UTF-8 text; decoding here detects accidental binaries.
  new TextDecoder("utf-8", { fatal: true }).decode(bytes);
  const sha256 = createHash("sha256").update(bytes).digest("hex");
  if (key === normalizedLoader && key.split("/")[2] !== sha256.slice(0, 24)) throw new Error("Loader bytes do not match their content-addressed path.");
  assets[key] = { bodyBase64: bytes.toString("base64"), contentType, bytes: bytes.length, sha256 };
  totalEmbeddedBytes += bytes.length;
}
// Optional host features are assembled only when present in this input package.
for (const [key, contentType] of [["telemetry-client.js", "text/javascript; charset=utf-8"], ["name-input.js", "text/javascript; charset=utf-8"]]) {
  let bytes;
  try { bytes = await readFile(resolve(inputRoot, key)); }
  catch (error) { if (error.code === "ENOENT") continue; throw error; }
  if (bytes.byteLength > 1024 * 1024) throw new Error("Optional host file exceeds1MiB.");
  assets[key] = { bodyBase64: bytes.toString("base64"), contentType, bytes: bytes.length,
    sha256: createHash("sha256").update(bytes).digest("hex") };
  totalEmbeddedBytes += bytes.length;
}
if (!buildManifest.version || buildManifest.requiresServiceWorker !== false) throw new Error("This server-streamed R2 package requires a versioned manifest with requiresServiceWorker=false.");
const swText = Buffer.from(assets["game-sw.js"].bodyBase64, "base64").toString("utf8");
const swVersion = /const\s+BUILD_VERSION\s*=\s*(["'])([^"']+)\1/.exec(swText)?.[2];
if (String(buildManifest.version) !== swVersion) throw new Error("Manifest and service-worker versions do not match.");

const report = JSON.parse(await readFile(resolve(inputRoot, "packaging-report.json"), "utf8"));
if (String(report.version) !== String(buildManifest.version) || !Array.isArray(report.files)) throw new Error("Packaging report must match the manifest version and contain files.");
const streamedAssets = {};
const retainedAssets = {};
const buildPath = /^unity\/(?:Build|media)\/([a-f0-9]{24})\/[A-Za-z0-9_-][A-Za-z0-9._-]*\.(?:data\.unityweb|framework\.js\.unityweb|wasm\.unityweb|bundle\.gz)$/;
function streamEncoding(record) {
  const media = record.url.startsWith("unity/media/");
  if (media !== record.url.endsWith(".bundle.gz")) throw new Error("Asset route type does not match its directory.");
  if (media && record.encoding !== "gzip") throw new Error("Media bundles must declare browser gzip decoding.");
  if (!media && record.encoding != null) throw new Error("Unity loader data must not declare browser encoding.");
  return media ? { encoding: "gzip" } : {};
}
if (options["retain-reports"]) {
  const retainedRoot = await realpath(resolve(options["retain-reports"]));
  for (const filename of await readdir(retainedRoot)) {
    if (!filename.endsWith(".json")) continue;
    const retained = JSON.parse(await readFile(resolve(retainedRoot, filename), "utf8"));
    for (const record of retained.files ?? []) {
      if (typeof record.url === "string" && record.url.endsWith(".loader.js")) {
        if (!/^unity\/Build\/[a-f0-9]{24}\/[A-Za-z0-9._-]+\.loader\.js$/.test(record.url) ||
            record.sha256?.slice(0,24) !== record.url.split("/")[2]) throw new Error("Invalid retained loader.");
        if (!assets[record.url]) {
          const bytes = await readFile(resolve(inputRoot, record.url));
          const hash = createHash("sha256").update(bytes).digest("hex");
          if (hash !== record.sha256 || bytes.length !== record.bytes || bytes.length > 1024*1024)
            throw new Error("Retained loader bytes do not match metadata.");
          assets[record.url] = { bodyBase64: bytes.toString("base64"), contentType: "text/javascript; charset=utf-8",
            bytes: bytes.length, sha256: hash };
          totalEmbeddedBytes += bytes.length;
        } else if (assets[record.url].sha256 !== record.sha256) throw new Error("Immutable loader collision.");
      }
      if (!record.chunks) continue;
      if (!buildPath.test(record.url) || !/^[a-f0-9]{64}$/.test(record.sha256) ||
          record.sha256?.slice(0,24) !== record.url.split("/")[2] ||
          !Number.isSafeInteger(record.bytes) || record.bytes <= 0 || !Array.isArray(record.chunks))
        throw new Error("Invalid retained streamed route.");
      let bytes = 0;
      const chunks = record.chunks.map((chunk, index) => {
        const expected = `unity/chunks/${record.sha256.slice(0,24)}-${String(index).padStart(4,"0")}.bin`;
        if (chunk.url !== expected || !Number.isSafeInteger(chunk.bytes) || chunk.bytes <= 0 || chunk.bytes > 20*1024*1024)
          throw new Error("Invalid retained streamed chunk.");
        bytes += chunk.bytes; return { url: chunk.url, bytes: chunk.bytes };
      });
      if (bytes !== record.bytes) throw new Error("Retained streamed length mismatch.");
      retainedAssets[record.url] = { bytes: record.bytes, sha256: record.sha256, chunks, ...streamEncoding(record) };
    }
  }
}
for (const record of report.files) {
  if (typeof record.url === "string" && record.url.endsWith(".loader.js")) continue;
  const pathMatch = typeof record.url === "string" ? buildPath.exec(record.url) : null;
  if (!pathMatch || !Number.isSafeInteger(record.bytes) || record.bytes <= 0 || !/^[a-f0-9]{64}$/.test(record.sha256) || record.sha256.slice(0, 24) !== pathMatch[1]) throw new Error("Streamed asset path, length or SHA256 is invalid.");
  const encoding = streamEncoding(record);
  if (!record.chunks) continue;
  if (Object.hasOwn(streamedAssets, record.url) || !Array.isArray(record.chunks) || record.chunks.length === 0 || record.chunks.length > 10000) throw new Error("Streamed asset routes must be unique and contain ordered chunks.");
  let bytes = 0;
  const chunks = record.chunks.map((chunk, index) => {
    const expected = `unity/chunks/${pathMatch[1]}-${String(index).padStart(4, "0")}.bin`;
    if (chunk.url !== expected || !Number.isSafeInteger(chunk.bytes) || chunk.bytes <= 0 || chunk.bytes > 20 * 1024 * 1024) throw new Error("Streamed asset chunk path, order or length is invalid.");
    bytes += chunk.bytes;
    return { url: chunk.url, bytes: chunk.bytes };
  });
  if (!Number.isSafeInteger(bytes) || bytes !== record.bytes) throw new Error("Streamed asset chunk lengths do not match the complete asset.");
  streamedAssets[record.url] = { bytes: record.bytes, sha256: record.sha256, chunks, ...encoding };
}
const manifestData = buildManifest.config?.dataUrl?.replace(/^\.\//, "");
if (!Object.hasOwn(streamedAssets, manifestData ?? "")) throw new Error("Manifest dataUrl must have a streamed route in the packaging report.");

let workerSource = await readFile(resolve(projectRoot, "worker/server.mjs"), "utf8");
for (const [url, retained] of Object.entries(retainedAssets)) {
  if (streamedAssets[url] && JSON.stringify(streamedAssets[url]) !== JSON.stringify(retained)) throw new Error("Immutable streamed route collision.");
  streamedAssets[url] ||= retained;
}
// Keep the authored modules separate; emit one dependency-free Worker for Sites.
if (workerSource.includes('from "./telemetry.mjs"')) {
  const telemetrySource = await readFile(resolve(projectRoot, "worker/telemetry.mjs"), "utf8");
  workerSource = telemetrySource.replace(/^export\s+/gm, "") + "\n" +
    workerSource.replace(/^import\s+\{\s*handleTelemetry\s*\}\s+from\s+"\.\/telemetry\.mjs";?\r?\n/m, "");
}
const assetsMarker = /\/\* UDT3_EMBEDDED_ASSETS_START \*\/[\s\S]*?\/\* UDT3_EMBEDDED_ASSETS_END \*\//g;
if ([...workerSource.matchAll(assetsMarker)].length !== 1) throw new Error("Worker embedded-assets marker must occur exactly once.");
workerSource = workerSource.replace(assetsMarker, () => `/* UDT3_EMBEDDED_ASSETS_START */\n${JSON.stringify(assets)}\n/* UDT3_EMBEDDED_ASSETS_END */`);
const streamedMarker = /\/\* UDT3_STREAMED_ASSETS_START \*\/[\s\S]*?\/\* UDT3_STREAMED_ASSETS_END \*\//g;
if ([...workerSource.matchAll(streamedMarker)].length !== 1) throw new Error("Worker streamed-assets marker must occur exactly once.");
workerSource = workerSource.replace(streamedMarker, () => `/* UDT3_STREAMED_ASSETS_START */\n${JSON.stringify(streamedAssets)}\n/* UDT3_STREAMED_ASSETS_END */`);
workerSource = workerSource.replace("/* UDT3_UPLOADS_ENABLED */ true", `/* UDT3_UPLOADS_ENABLED */ ${options.disableUploads ? "false" : "true"}`);
// Dynamic import checks the complete, dependency-free module before writing output.
const workerModule = await import(`data:text/javascript;base64,${Buffer.from(workerSource).toString("base64")}`);
if (typeof workerModule.default?.fetch !== "function") throw new Error("Worker must export default.fetch.");
const rootResponse = await workerModule.default.fetch(new Request("https://assembly.invalid/"));
if (rootResponse.status !== 200 || createHash("sha256").update(Buffer.from(await rootResponse.arrayBuffer())).digest("hex") !== assets["index.html"].sha256) throw new Error("Assembled root response does not preserve index.html bytes.");

async function atomicWrite(path, text) {
  await mkdir(dirname(path), { recursive: true });
  const temporary = `${path}.${process.pid}.${Date.now()}.tmp`;
  try { await writeFile(temporary, text); await rename(temporary, path); }
  finally { await rm(temporary, { force: true }); }
}
await atomicWrite(resolve(outputRoot, "server/index.js"), workerSource);
await atomicWrite(resolve(outputRoot, ".openai/hosting.json"), `${JSON.stringify(hostingManifest, null, 2)}\n`);
console.log(JSON.stringify({ output: outputRoot, version: buildManifest.version, embeddedFiles: Object.keys(assets).length, embeddedBytes: totalEmbeddedBytes, streamedFiles: Object.keys(streamedAssets).length, streamedBytes: Object.values(streamedAssets).reduce((total, asset) => total + asset.bytes, 0), requiresServiceWorker: false, workerBytes: Buffer.byteLength(workerSource), uploadsEnabled: !options.disableUploads, files: ["server/index.js", ".openai/hosting.json"] }));
