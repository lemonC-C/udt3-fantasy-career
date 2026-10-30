import {readFile,writeFile} from 'node:fs/promises';
import path from 'node:path';
import {createHash} from 'node:crypto';

async function privateInput() {
  if(process.stdin.isTTY) process.stdin.setRawMode(true);
  process.stdin.setEncoding('utf8');
  process.stdout.write('Ready for private verification JSON on stdin (input is hidden).\n');
  return await new Promise((resolve,reject)=>{
    let value='';
    const onData=chunk=>{
      value+=chunk;
      if(!/[\r\n]/.test(value)) return;
      process.stdin.off('data',onData);
      if(process.stdin.isTTY) process.stdin.setRawMode(false);
      process.stdin.pause();
      try {resolve(JSON.parse(value.trim()));} catch {reject(new Error('Invalid private verification input'));}
    };
    process.stdin.on('data',onData);
  });
}
const hash=body=>createHash('sha256').update(body).digest('hex');
const check=(yes,message)=>{if(!yes) throw new Error(message);};
try {
  const config=await privateInput();
  const report=JSON.parse(await readFile(path.join(config.package,'packaging-report.json'),'utf8'));
  const origin='https://udt3.happycurry1.chatgpt.site';
  const checks=[];
  const request=(key,method='GET')=>fetch(new URL('/'+key,origin),{
    method,redirect:'manual',signal:AbortSignal.timeout(120000),
    headers:{'Cache-Control':'no-cache',...(config.authorization?{'OAI-Sites-Authorization':config.authorization}:{})}
  });
  for(const row of report.files) {
    if(config.part==='media'&&row.group==='base') continue;
    const response=await request(row.url,'HEAD');
    check(response.status===200,`${row.url}: HTTP ${response.status}`);
    check(Number(response.headers.get('content-length'))===row.bytes,`${row.url}: length mismatch`);
    const actualHash=response.headers.get('x-content-sha256')??response.headers.get('etag')?.replaceAll('"','');
    check(actualHash===row.sha256,`${row.url}: hash mismatch`);
    check((response.headers.get('content-encoding')??'')===(row.encoding??''),`${row.url}: encoding mismatch`);
    check(response.headers.get('cache-control')?.includes('immutable'),`${row.url}: cache mismatch`);
    checks.push({url:row.url,status:response.status,bytes:row.bytes,sha256:actualHash,contentEncoding:response.headers.get('content-encoding')});
  }
  if(config.part!=='media') {
    for(const name of ['index.html','host.js','host.css','build-manifest.json','telemetry-client.js','name-input.js','game-sw.js']) {
      const response=await request(name==='index.html'?'':name);
      check(response.status===200,`${name}: HTTP ${response.status}`);
      const received=Buffer.from(await response.arrayBuffer());
      const expected=await readFile(path.join(config.package,name));
      const actual=hash(received);
      let sourceBody=received,platformInjectedCloudflareScript=false;
      if(name==='index.html'&&actual!==hash(expected)) {
        const candidates=[...received.toString('utf8').matchAll(/<script\b[^>]*>[\s\S]*?<\/script>/g)].map(match=>match[0]).filter(script=>script.includes('/cdn-cgi/challenge-platform/scripts/jsd/main.js')&&script.includes('window.__CF$cv$params')&&script.startsWith('<script>(function(){function c(){')&&script.length<2048);
        if(candidates.length===1){sourceBody=Buffer.from(received.toString('utf8').replace(candidates[0],''));platformInjectedCloudflareScript=true;}
      }
      if(hash(sourceBody)!==hash(expected)) {
        const token=config.authorization??'';
        const safe=token?received.toString('utf8').split(token).join('[redacted]'):received.toString('utf8');
        const normalizedEqual=received.toString('utf8').replaceAll('\r\n','\n')===expected.toString('utf8').replaceAll('\r\n','\n');
        await writeFile(config.reportPath+'.mismatch.json',JSON.stringify({name,actualHash:actual,expectedHash:hash(expected),actualBytes:received.length,expectedBytes:expected.length,normalizedEqual,containsPrivateAuthorization:!!token&&received.includes(Buffer.from(token))},null,2));
        await writeFile(config.reportPath+'.observed.txt',safe);
        throw new Error(`${name}: source hash mismatch; diagnostic saved`);
      }
      checks.push({url:name,status:response.status,sha256:actual,sourceSha256:hash(sourceBody),platformInjectedCloudflareScript});
    }
    const manifest=JSON.parse(await readFile(path.join(config.package,'build-manifest.json'),'utf8'));
    check(manifest.version===report.version&&manifest.startupReadiness==='unity-message'&&manifest.startupBytes===report.startupBytes,'manifest readiness mismatch');
    const uploadProbe='__udt3-upload/'+(report.files[0].chunks?.[0].url??report.files[0].url);
    for(const [key,expected] of [['api/admin/stats',401],[uploadProbe,404]]) {
      const response=await request(key,key.includes('upload')?'HEAD':'GET');
      check(response.status===expected,`${key}: HTTP ${response.status}, expected ${expected}`);
      checks.push({url:key,status:response.status});
    }
  }
  const result={status:'PASS',origin,version:report.version,part:config.part,hostedTestBypassUsed:!!config.authorization,checks};
  await writeFile(config.reportPath,JSON.stringify(result,null,2)+'\n');
  process.stdout.write(JSON.stringify({status:'PASS',part:config.part,checks:checks.length,version:report.version,hostedTestBypassUsed:!!config.authorization})+'\n');
} catch(error) {process.stderr.write(error.message+'\n');process.exitCode=1;}
