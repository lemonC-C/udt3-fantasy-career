import test from 'node:test';
import assert from 'node:assert/strict';
import {PassThrough} from 'node:stream';
import {EventEmitter} from 'node:events';
import {validatedArgs,readPrivateAuthorization,launchPrivateQA} from './private_sites_qa_runner.mjs';

test('live statistics flag is explicit and strict autoplay stays enabled',()=>{
  const args=validatedArgs(['--url','https://qa.example.chatgpt.site','--interactive','--live-statistics']);
  assert(args.includes('--live-statistics'));assert(args.includes('--strict-autoplay'));
  for(const bad of [['--url','https://user:secret@qa.example.chatgpt.site'],['--url','https://evil.example'],['--url','https://qa.example.chatgpt.site?token=secret'],['--url','https://qa.example.chatgpt.site','--token','secret']])
    assert.throws(()=>validatedArgs(bad),/QA arguments|public HTTPS Sites/);
});
test('private record is read without argv or a file and later commands remain pending',async()=>{
  const input=new PassThrough(),token='private-'+('z'.repeat(2500));
  const result=readPrivateAuthorization(input);
  input.write(JSON.stringify({token})+'\n{"op":"status"}\n');
  const parsed=await result;assert.equal(parsed.token,token);assert.equal(parsed.pending,'{"op":"status"}\n');
});
test('runner passes private authorization only in ephemeral child env and redacts output',async()=>{
  const input=new PassThrough(),output=new PassThrough(),error=new PassThrough();let out='',err='',captured;
  output.on('data',x=>out+=x);error.on('data',x=>err+=x);
  const token='private-fixture-token';const env={DEBUG:'pw:*',PWDEBUG:'1',OTHER:'kept'};
  const promise=launchPrivateQA({input,output,error,args:['--url','https://qa.example.chatgpt.site','--interactive','--live-statistics'],env,announce:false,
    spawnImpl(executable,args,options){
      captured={executable,args,env:{...options.env},windowsHide:options.windowsHide};
      const child=new EventEmitter();child.stdin=new PassThrough();child.stdout=new PassThrough();child.stderr=new PassThrough();
      queueMicrotask(()=>{child.stdout.end('safe '+token+' tail');child.stderr.end('problem '+token);setImmediate(()=>child.emit('close',0,null));});return child;
    }});
  input.write(JSON.stringify({token})+'\n');const result=await promise;
  assert.equal(result.code,0);assert.equal(captured.windowsHide,true);assert.equal(captured.env.UDT3_SITES_QA_AUTH,token);
  assert(!captured.args.some(x=>x.includes(token)));assert(!('DEBUG' in captured.env));assert(!('PWDEBUG' in captured.env));
  assert(!out.includes(token));assert(!err.includes(token));assert(out.includes('[redacted]'));assert(!('UDT3_SITES_QA_AUTH' in env));
});
test('malformed private input never echoes supplied value',async()=>{
  const input=new PassThrough();const result=readPrivateAuthorization(input);
  input.write('{"token":"secret","extra":true}\n');
  await assert.rejects(result,error=>!error.message.includes('secret')&&error.message.includes('rejected'));
});
