import assert from 'node:assert/strict';
import fs from 'node:fs';
import vm from 'node:vm';
import path from 'node:path';
import {fileURLToPath} from 'node:url';

const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..');
const worker = fs.readFileSync(path.join(root, 'dist/game-sw.js'), 'utf8');
const listeners = {};
let failNext = false;
const sandbox = {
  URL, Response, ReadableStream, AbortController,
  self: {registration: {scope: 'https://demo.invalid/'},
         addEventListener: (name, handler) => {listeners[name] = handler;},
         skipWaiting: async () => {}, clients: {claim: async () => {}}},
  fetch: async (url) => {
    if (failNext) { failNext = false; return new Response('Not found', {status: 404}); }
    const asset = path.join(root, 'dist', new URL(url).pathname.slice(1));
    return new Response(fs.readFileSync(asset), {headers: {'Content-Type': 'application/octet-stream'}});
  }
};
vm.createContext(sandbox);
vm.runInContext(worker, sandbox);
const report = JSON.parse(fs.readFileSync(path.join(root, 'packaging-report.json')));
const large = report.files.filter(file => file.chunks);
for (const file of large) {
  let promise;
  listeners.fetch({request: {url: 'https://demo.invalid/' + file.url, method: 'GET'},
                   respondWith(value) {promise = value;}});
  assert(promise, 'Large file must be intercepted');
  const response = await promise;
  assert.equal(Number(response.headers.get('Content-Length')), file.bytes);
  const data = Buffer.from(await response.arrayBuffer());
  const original = fs.readFileSync(path.join(report.sourceBuild, 'Build', file.source));
  assert(data.equals(original), 'Streamed file must match Unity output byte-for-byte');
  let head;
  listeners.fetch({request: {url: 'https://demo.invalid/' + file.url, method: 'HEAD'},
                   respondWith(value) {head = value;}});
  assert.equal((await head).body, null);
  failNext = true;
  let failure;
  listeners.fetch({request: {url: 'https://demo.invalid/' + file.url, method: 'GET'},
                   respondWith(value) {failure = value;}});
  await assert.rejects((await failure).arrayBuffer(), /request failed/);
}
console.log(JSON.stringify({status: 'PASS', streamedFilesChecked: large.length,
  checks: ['byte parity', 'content length', 'HEAD', 'HTTP failure propagation']}));
