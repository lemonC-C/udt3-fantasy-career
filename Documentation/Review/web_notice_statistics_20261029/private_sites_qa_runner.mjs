// Private one-record stdin authorization. This runner never writes an input file.
import { spawn } from 'node:child_process';
import { StringDecoder } from 'node:string_decoder';
import { fileURLToPath, pathToFileURL } from 'node:url';
import path from 'node:path';

const harness = path.join(path.dirname(fileURLToPath(import.meta.url)), 'validate_progressive_web.py');
const secretName = 'UDT3_SITES_QA_AUTH';

export function readPrivateAuthorization(input) {
  return new Promise((resolve, reject) => {
    let buffer = '', finished = false;
    const rawBefore = input.isRaw === true;
    const restore = () => {
      if (input.isTTY && typeof input.setRawMode === 'function') input.setRawMode(rawBefore);
      input.off('data', data); input.off('end', ended); input.off('error', failed);
      input.pause();
    };
    const rejectPrivate = () => {
      if (finished) return;
      finished = true; restore(); reject(new Error('Private authorization input was rejected.'));
    };
    const failed = () => rejectPrivate();
    const ended = () => rejectPrivate();
    const data = chunk => {
      const text = String(chunk);
      for (let i = 0; i < text.length; i++) {
        const c = text[i];
        if (c === '\u0003' || c === '\u0004') { rejectPrivate(); return; }
        if (c === '\r' || c === '\n') {
          let record;
          try { record = JSON.parse(buffer); } catch { rejectPrivate(); return; }
          if (!record || Object.keys(record).length !== 1 || typeof record.token !== 'string' ||
              !record.token || record.token.length > 16384 || /[^\x20-\x7e]/.test(record.token)) {
            rejectPrivate(); return;
          }
          let pending = text.slice(i + 1);
          if (c === '\r' && pending.startsWith('\n')) pending = pending.slice(1);
          finished = true; restore(); resolve({ token: record.token, pending }); return;
        }
        if (c === '\b' || c === '\u007f') buffer = buffer.slice(0, -1);
        else buffer += c;
        if (Buffer.byteLength(buffer, 'utf8') > 20000) { rejectPrivate(); return; }
      }
    };
    try {
      if (input.isTTY) {
        if (typeof input.setRawMode !== 'function') { rejectPrivate(); return; }
        input.setRawMode(true); // Raw TTY mode disables terminal echo before input.
      }
      input.setEncoding('utf8');
      input.on('data', data); input.once('end', ended); input.once('error', failed); input.resume();
    } catch { rejectPrivate(); }
  });
}

export function validatedArgs(args) {
  const flags = new Set(['--interactive', '--smoke', '--warm', '--strict-autoplay', '--live-statistics']);
  const values = new Set(['--url', '--out', '--load-timeout']);
  const seen = new Set(); let url;
  for (let i = 0; i < args.length; i++) {
    const flag = args[i];
    if ((!flags.has(flag) && !values.has(flag)) || seen.has(flag)) throw new Error('Invalid QA arguments.');
    seen.add(flag);
    if (values.has(flag)) {
      const value = args[++i];
      if (!value || value.startsWith('--')) throw new Error('Invalid QA arguments.');
      if (flag === '--url') url = new URL(value);
      if (flag === '--load-timeout' && !/^\d{1,7}$/.test(value)) throw new Error('Invalid QA arguments.');
    }
  }
  if (!url || url.protocol !== 'https:' || !url.hostname.endsWith('.chatgpt.site') ||
      url.username || url.password || url.search || url.hash) throw new Error('Only a public HTTPS Sites URL is allowed.');
  return seen.has('--strict-autoplay') ? [...args] : [...args, '--strict-autoplay'];
}

function redactStream(stream, output, token) {
  const variants = [...new Set([token, JSON.stringify(token).slice(1, -1)])];
  const keep = Math.max(...variants.map(value => value.length)) - 1;
  const decoder = new StringDecoder('utf8'); let buffer = '';
  const flush = (text, final) => {
    buffer += text;
    for (const variant of variants) buffer = buffer.split(variant).join('[redacted]');
    const count = final ? buffer.length : Math.max(0, buffer.length - keep);
    if (count) { output.write(buffer.slice(0, count)); buffer = buffer.slice(count); }
  };
  stream.on('data', chunk => flush(decoder.write(Buffer.isBuffer(chunk) ? chunk : Buffer.from(chunk)), false));
  stream.once('end', () => flush(decoder.end(), true));
}

export async function launchPrivateQA({ input = process.stdin, output = process.stdout,
    error = process.stderr, args = process.argv.slice(2), env = process.env, spawnImpl = spawn,
    python = 'python', announce = true } = {}) {
  const qaArgs = validatedArgs(args);
  const privateInput = readPrivateAuthorization(input);
  if (announce) error.write('Awaiting one private authorization JSON record; input is hidden.\n');
  const { token, pending } = await privateInput;
  const childEnv = { ...env, [secretName]: token, PYTHONUNBUFFERED: '1' };
  // Playwright debug logging could record outgoing headers; private QA never enables it.
  for (const name of Object.keys(childEnv))
    if (/^(DEBUG|DEBUG_FILE|PWDEBUG|PWTEST.*|PLAYWRIGHT_(DEBUG|TRACE).*)$/.test(name) || name === 'PYTHONINSPECT') delete childEnv[name];
  let child;
  try { child = spawnImpl(python, ['-B', harness, ...qaArgs], { env: childEnv, stdio: ['pipe', 'pipe', 'pipe'], windowsHide: true }); }
  finally { delete childEnv[secretName]; }
  redactStream(child.stdout, output, token); redactStream(child.stderr, error, token);
  if (pending) child.stdin.write(pending);
  if (input.readableEnded) child.stdin.end(); else input.pipe(child.stdin);
  return await new Promise((resolve, reject) => {
    child.once('error', () => { input.unpipe(child.stdin); reject(new Error('Private QA process could not start.')); });
    child.once('close', (code, signal) => {
      input.unpipe(child.stdin); input.pause();
      resolve({ code: Number.isInteger(code) ? code : 1, signal: signal || null });
    });
  });
}

if (process.argv[1] && pathToFileURL(path.resolve(process.argv[1])).href === import.meta.url) {
  try { const result = await launchPrivateQA(); process.exitCode = result.code; }
  catch { process.stderr.write('Private QA runner stopped. Authorization details are hidden.\n'); process.exitCode = 1; }
}
