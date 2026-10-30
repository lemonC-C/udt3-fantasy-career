import { readFile, readdir, stat, writeFile } from 'node:fs/promises';
import path from 'node:path';
import { createHash } from 'node:crypto';

// Runtime credentials arrive only over hidden stdin and are never written.
async function input() {
  if (process.stdin.isTTY) process.stdin.setRawMode(true);
  process.stdin.setEncoding('utf8');
  process.stdout.write('Ready for private asset upload JSON on stdin (input is hidden).\n');
  return await new Promise((resolve, reject) => {
    let value = '';
    const onData = chunk => {
      if (chunk.includes('\u0003')) { reject(new Error('Cancelled')); return; }
      value += chunk;
      if (!value.includes('\n') && !value.includes('\r')) return;
      process.stdin.off('data', onData);
      if (process.stdin.isTTY) process.stdin.setRawMode(false);
      process.stdin.pause();
      try { resolve(JSON.parse(value.trim())); } catch { reject(new Error('Invalid upload JSON')); }
    };
    process.stdin.on('data', onData);
    process.stdin.resume();
  });
}

async function files(root, prefix = '') {
  const out = [];
  for (const item of await readdir(path.join(root, prefix), { withFileTypes: true })) {
    const relative = prefix ? `${prefix}/${item.name}` : item.name;
    if (item.isDirectory()) out.push(...await files(root, relative));
    else if (item.isFile() && !relative.endsWith('.loader.js')) out.push(relative);
  }
  return out.sort();
}

try {
  const config = await input();
  const origin = new URL(config.origin);
  if (origin.protocol !== 'https:' || origin.pathname !== '/' || origin.search || origin.hash) throw new Error('HTTPS site origin required');
  if (!config.uploadToken || !path.isAbsolute(config.assetDirectory)) throw new Error('Missing runtime input');
  const records = [];
  const candidates = await files(config.assetDirectory, 'unity');
  for (const key of candidates) {
    const filename = path.join(config.assetDirectory, key);
    const size = (await stat(filename)).size;
    if (size < 1 || size > 20 * 1024 * 1024) throw new Error(`Asset size is outside the upload contract: ${key}`);
    const bytes = await readFile(filename);
    const sha256 = createHash('sha256').update(bytes).digest('hex');
    let receipt;
    for (let attempt = 0; attempt < 3; attempt++) {
      try {
        const response = await fetch(new URL(`/__udt3-upload/${key}`, origin), {
          method: 'PUT', redirect: 'manual', body: bytes,
          headers: { ...(config.authorization ? { 'OAI-Sites-Authorization': config.authorization } : {}), 'X-UDT3-Upload-Token': config.uploadToken,
            'X-Content-SHA256': sha256, 'Content-Type': 'application/octet-stream', 'Content-Length': String(size) },
          signal: AbortSignal.timeout(180000),
        });
        if (!response.ok || !response.headers.get('content-type')?.includes('application/json')) throw new Error(`Upload returned HTTP ${response.status}: ${key}`);
        receipt = await response.json();
        if (receipt.key !== key || receipt.bytes !== size || receipt.sha256 !== sha256) throw new Error(`Upload receipt mismatch: ${key}`);
        break;
      } catch (error) {
        if (attempt === 2) throw error;
        await new Promise(resolve => setTimeout(resolve, 1000 * (attempt + 1)));
      }
    }
    const check = await fetch(new URL(`/${key}`, origin), { method: 'HEAD', redirect: 'manual',
      headers: config.authorization ? { 'OAI-Sites-Authorization': config.authorization } : {}, signal: AbortSignal.timeout(60000) });
    if (!check.ok || Number(check.headers.get('content-length')) !== size || check.headers.get('x-content-sha256') !== sha256) throw new Error(`Hosted asset verification failed: ${key}`);
    records.push({ key, bytes: size, sha256, hostedHeadVerified: true });
    process.stdout.write(JSON.stringify({ uploaded: records.length, total: candidates.length, key, bytes: size }) + '\n');
  }
  const report = { status: 'PASS', origin: origin.origin, completedAt: new Date().toISOString(), records,
    totalBytes: records.reduce((sum, row) => sum + row.bytes, 0) };
  if (config.reportPath) await writeFile(config.reportPath, JSON.stringify(report, null, 2) + '\n');
  process.stdout.write(JSON.stringify({ status: 'PASS', uploaded: records.length, totalBytes: report.totalBytes }) + '\n');
} catch (error) {
  process.stderr.write(String(error.message || 'Asset upload failed') + '\n');
  process.exitCode = 1;
}
