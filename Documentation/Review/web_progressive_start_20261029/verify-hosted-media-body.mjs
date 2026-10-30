import {readFile,writeFile} from 'node:fs/promises';
import {createReadStream} from 'node:fs';
import {createGunzip} from 'node:zlib';
import {Readable} from 'node:stream';
import {createHash} from 'node:crypto';
import path from 'node:path';
async function input(){
  if(process.stdin.isTTY)process.stdin.setRawMode(true);
  process.stdin.setEncoding('utf8');
  process.stdout.write('Ready for private media verification JSON on stdin (input is hidden).\n');
  return await new Promise((resolve,reject)=>{
    let value='';const onData=chunk=>{value+=chunk;if(!/[\r\n]/.test(value))return;
      process.stdin.off('data',onData);if(process.stdin.isTTY)process.stdin.setRawMode(false);process.stdin.pause();
      try{resolve(JSON.parse(value.trim()));}catch{reject(new Error('Invalid private input'));}};
    process.stdin.on('data',onData);
  });
}
async function digest(stream){const hash=createHash('sha256');let bytes=0;for await(const block of stream){hash.update(block);bytes+=block.length;}return{bytes,sha256:hash.digest('hex')};}
try{
  const config=await input();const report=JSON.parse(await readFile(path.join(config.package,'packaging-report.json'),'utf8'));
  const checks=[];
  for(const row of report.files.filter(row=>row.group!=='base')){
    async function* wire(){for(const part of row.chunks??[row])yield*createReadStream(path.join(config.package,part.url));}
    const expected=await digest(Readable.from(wire()).pipe(createGunzip()));
    const response=await fetch('https://udt3.happycurry1.chatgpt.site/'+row.url,{
      headers:{'OAI-Sites-Authorization':config.authorization},redirect:'manual',signal:AbortSignal.timeout(240000)});
    if(response.status!==200||response.headers.get('content-encoding')!=='gzip'||Number(response.headers.get('content-length'))!==row.bytes)throw new Error(row.group+': HTTP/encoding/length mismatch');
    const actual=await digest(response.body);
    if(actual.bytes!==expected.bytes||actual.sha256!==expected.sha256)throw new Error(row.group+': decoded media body mismatch');
    checks.push({group:row.group,url:row.url,wireBytes:row.bytes,wireSha256:row.sha256,decodedBytes:actual.bytes,decodedSha256:actual.sha256,status:'PASS'});
    process.stdout.write(JSON.stringify({group:row.group,status:'PASS',decodedBytes:actual.bytes})+'\n');
  }
  const result={status:'PASS',phase:'Sites23_media_stage',version:report.version,hostedTestBypassUsed:true,checks};
  await writeFile(config.reportPath,JSON.stringify(result,null,2)+'\n');
  process.stdout.write(JSON.stringify({status:'PASS',mediaBodies:checks.length})+'\n');
}catch(error){process.stderr.write(error.message+'\n');process.exitCode=1;}
