import { readFile, writeFile } from 'node:fs/promises';
import { createHash } from 'node:crypto';
const review = 'D:/unity/project/UDT3/Review/title_reveal_v122_20261027';
const site = 'D:/unity/project/UDT3/Sites/udt3-unity-demo-20261019';
const origin = 'https://udt3.happycurry1.chatgpt.site';
const expected = JSON.parse(await readFile(`${review}/build-manifest.json`, 'utf8'));
const checks = [];
function check(condition, name) { if (!condition) throw Error(name); checks.push(name); }
async function request(path, options = {}) {
  return fetch(new URL(path, origin), { ...options, redirect: 'manual', signal: AbortSignal.timeout(60000) });
}
const [page, script, manifest, admin] = await Promise.all([
  request('/'), request('/name-input.js'), request('/build-manifest.json'), request('/api/admin/stats')
]);
check(page.status === 200 && script.status === 200 && manifest.status === 200, 'public host and new script reachable');
const html = await page.text();
check(html.includes('src="./name-input.js"') && html.includes('>내 판타지 직업은?</h1>'), 'current host title and native-input script linked');
const scriptBytes = Buffer.from(await script.arrayBuffer());
const hash = bytes => createHash('sha256').update(bytes).digest('hex');
check(hash(scriptBytes) === hash(await readFile(`${site}/web-host/name-input.js`)), 'published input script SHA matches source');
const current = await manifest.json();
check(current.version === expected.version, 'new content-addressed Unity version active');
check(current.config.companyName === 'DefaultCompany' && current.config.productName === 'UDT3', 'browser save identity preserved');
check(current.requiresServiceWorker === false, 'service worker remains disabled');
check(admin.status === 401, 'anonymous statistics access remains denied');
const retained = [
  `${site}/retained-packages/f823407fe0e430f01c57db1e.json`,
  `${site}/retained-packages/f3c4b4c37deeba1531165dd4.json`,
  `${site}/retained-packages/4e1b96a96e424712ec13f756.json`,
  `${site}/retained-packages/2b6424e277e0bacf35ceca9c.json`,
  `${site}/retained-packages/${current.version}.json`
];
for (const filename of retained) {
  const report = JSON.parse(await readFile(filename, 'utf8'));
  for (const asset of report.files) {
    if (asset.url.endsWith('.loader.js')) {
      const response = await request(`/${asset.url}`);
      const bytes = Buffer.from(await response.arrayBuffer());
      check(response.status === 200 && bytes.length === asset.bytes && hash(bytes) === asset.sha256, `retained/current loader SHA verified: ${asset.url}`);
      continue;
    }
    const response = await request(`/${asset.url}`, { method: 'HEAD' });
    check(response.status === 200 && Number(response.headers.get('content-length')) === asset.bytes && response.headers.get('x-content-sha256') === asset.sha256, `retained/current asset verified: ${asset.url}`);
  }
}
const disabled = await request('/__udt3-upload/unity/not-an-asset', { method: 'PUT', body: new Uint8Array() });
check(disabled.status === 404, 'temporary upload endpoint disabled');
const result = { status: 'PASS', origin, buildVersion: current.version, checks, actualOsImeTypingTested: false };
await writeFile(`${review}/published-verification.json`, JSON.stringify(result, null, 2));
console.log(JSON.stringify({ status: result.status, checks: checks.length, buildVersion: result.buildVersion, actualOsImeTypingTested: false }));
