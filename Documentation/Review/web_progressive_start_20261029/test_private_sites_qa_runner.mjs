import test from 'node:test';
import assert from 'node:assert/strict';
import { randomBytes } from 'node:crypto';
import { EventEmitter } from 'node:events';
import { PassThrough, Writable } from 'node:stream';
import { launchPrivateQA, readPrivateAuthorization, validatedArgs } from './private_sites_qa_runner.mjs';

function ttyInput() {
  const input = new PassThrough(); const modes = [];
  input.isTTY = true; input.isRaw = false;
  input.setRawMode = value => { modes.push(value); input.isRaw = value; return input; };
  return { input, modes };
}
function collector() {
  let text = '';
  return { stream: new Writable({ write(chunk, encoding, done) { text += chunk.toString(); done(); } }), text: () => text };
}

test('private TTY record is hidden, restored, consumed once and leaves commands intact', async () => {
  const token = randomBytes(48).toString('base64url');
  const { input, modes } = ttyInput();
  const pending = readPrivateAuthorization(input);
  assert.deepEqual(modes, [true]);
  const frame = JSON.stringify({ token });
  input.write(frame.slice(0, 17));
  input.write(frame.slice(17) + '\r\n{"op":"status"}\n');
  const result = await pending;
  assert.equal(result.token, token); assert.equal(result.pending, '{"op":"status"}\n');
  assert.deepEqual(modes, [true, false]); input.destroy();
});

test('malformed private input and EOF restore echo mode without revealing input', async () => {
  for (const kind of ['bad-json', 'extra-key', 'eof', 'control-value']) {
    const token = randomBytes(48).toString('base64url');
    const { input, modes } = ttyInput();
    const pending = readPrivateAuthorization(input);
    if (kind === 'bad-json') input.end(token + '\n');
    else if (kind === 'extra-key') input.end(JSON.stringify({ token, other: token }) + '\n');
    else if (kind === 'control-value') input.end(JSON.stringify({ token: token + '\n' }) + '\n');
    else input.end(JSON.stringify({ token }));
    await assert.rejects(pending, error => !String(error).includes(token));
    assert.deepEqual(modes, [true, false]); input.destroy();
  }
});

test('fake child receives secret only in memory env; streamed logs are redacted', async () => {
  const token = randomBytes(40).toString('base64url') + '"\\end';
  const { input, modes } = ttyInput(); const out = collector(), err = collector();
  const inherited = { SystemRoot: process.env.SystemRoot || 'C:/Windows', DEBUG: 'pw:*', PWDEBUG: '1', PYTHONINSPECT: '1' };
  let observed, commands = '';
  const child = new EventEmitter();
  child.stdin = new Writable({ write(chunk, encoding, done) { commands += chunk.toString(); done(); } });
  child.stdout = new PassThrough(); child.stderr = new PassThrough();
  const spawnImpl = (command, args, options) => {
    observed = { command, args: [...args], options: { ...options, env: { ...options.env } } };
    setImmediate(() => {
      const escaped = JSON.stringify(token).slice(1, -1);
      child.stdout.write('diagnostic: ' + token.slice(0, 19)); child.stdout.write(token.slice(19) + '\n');
      child.stderr.write('escaped: ' + escaped.slice(0, 31)); child.stderr.write(escaped.slice(31) + '\n');
      child.stdout.end(); child.stderr.end(); setImmediate(() => child.emit('close', 0, null));
    });
    return child;
  };
  const result = launchPrivateQA({ input, output: out.stream, error: err.stream,
    args: ['--url', 'https://fixture.chatgpt.site', '--interactive'], env: inherited, spawnImpl, announce: false });
  input.end(JSON.stringify({ token }) + '\n{"op":"close"}\n');
  assert.equal((await result).code, 0);
  assert.equal(observed.options.env.UDT3_SITES_QA_AUTH, token);
  assert.equal(observed.options.env.DEBUG, undefined); assert.equal(observed.options.env.PWDEBUG, undefined);
  assert.equal(observed.options.env.PYTHONINSPECT, undefined); assert.equal(inherited.UDT3_SITES_QA_AUTH, undefined);
  assert.ok(observed.args.includes('--strict-autoplay')); assert.ok(!JSON.stringify(observed.args).includes(token));
  assert.equal(observed.options.windowsHide, true); assert.deepEqual(observed.options.stdio, ['pipe', 'pipe', 'pipe']);
  assert.equal(commands, '{"op":"close"}\n'); assert.deepEqual(modes, [true, false]);
  assert.ok(!out.text().includes(token)); assert.ok(!err.text().includes(JSON.stringify(token).slice(1, -1)));
  assert.ok(out.text().includes('[redacted]')); assert.ok(err.text().includes('[redacted]'));
});

test('public Sites args are fixed and strict autoplay cannot be bypassed', () => {
  const args = validatedArgs(['--url', 'https://fixture.chatgpt.site', '--smoke']);
  assert.ok(args.includes('--strict-autoplay'));
  for (const bad of [
    ['--url', 'http://fixture.chatgpt.site'], ['--url', 'https://other.example'],
    ['--url', 'https://fixture.chatgpt.site?private=value'],
    ['--url', 'https://fixture.chatgpt.site', '--package-root', 'anything'],
    ['--url', 'https://fixture.chatgpt.site', '--token', 'forbidden']
  ]) assert.throws(() => validatedArgs(bad));
});
