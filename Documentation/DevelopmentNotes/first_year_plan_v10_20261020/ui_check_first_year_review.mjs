// Real Edge headless QA. No packages; only Node built-ins and local CDP.
import fs from 'node:fs';
import path from 'node:path';
import {fileURLToPath,pathToFileURL} from 'node:url';
import {spawn} from 'node:child_process';
import {createHash} from 'node:crypto';
const folder=path.dirname(fileURLToPath(import.meta.url));
const qa=path.join(folder,'ui_qa');fs.mkdirSync(qa,{recursive:true});
const profile=path.join(qa,'edge_profile_'+Date.now());fs.mkdirSync(profile);
const exe='C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe';
const browser=spawn(exe,['--headless=new','--disable-gpu','--no-first-run','--no-default-browser-check','--disable-extensions','--remote-debugging-port=0','--user-data-dir='+profile,'about:blank'],{windowsHide:true,stdio:'ignore'});
const sleep=ms=>new Promise(r=>setTimeout(r,ms));
const errors=[];const checks=[];
let socket;
function check(name,ok,detail){checks.push({name,passed:!!ok,detail});if(!ok)throw new Error(name+': '+JSON.stringify(detail));}
try{
 let port;
 for(let i=0;i<100;i++){const p=path.join(profile,'DevToolsActivePort');if(fs.existsSync(p)){port=Number(fs.readFileSync(p,'utf8').split('\n')[0]);break;}await sleep(100);}
 if(!port)throw new Error('Headless Edge did not publish its CDP port');
 const target=await(await fetch(`http://127.0.0.1:${port}/json/new?about:blank`,{method:'PUT'})).json();
 socket=new WebSocket(target.webSocketDebuggerUrl);
 await new Promise((r,j)=>{socket.onopen=r;socket.onerror=j;});
 let id=0;const pending=new Map();
 socket.onmessage=event=>{const m=JSON.parse(event.data);if(m.id){const p=pending.get(m.id);if(!p)return;pending.delete(m.id);m.error?p.reject(new Error(JSON.stringify(m.error))):p.resolve(m.result);}else if(m.method==='Runtime.exceptionThrown')errors.push(m.params.exceptionDetails);};
 const send=(method,params={})=>new Promise((resolve,reject)=>{const n=++id;pending.set(n,{resolve,reject});socket.send(JSON.stringify({id:n,method,params}));});
 const evaluate=async expression=>{const r=await send('Runtime.evaluate',{expression,returnByValue:true,awaitPromise:true});if(r.exceptionDetails)throw new Error(JSON.stringify(r.exceptionDetails));return r.result.value;};
 await send('Runtime.enable');await send('Page.enable');
 await send('Emulation.setDeviceMetricsOverride',{width:1440,height:1080,deviceScaleFactor:1,mobile:false});
 await send('Page.navigate',{url:pathToFileURL(path.join(folder,'first_year_review.html')).href});
 for(let i=0;i<100;i++){if(await evaluate('!!window.reviewDebug'))break;await sleep(100);}
 const initial=await evaluate(`({actions:reviewDebug.actionCount,halves:reviewDebug.halfCount,domActions:document.querySelectorAll('[data-action]').length,domHalves:document.querySelectorAll('.half').length,overflow:document.documentElement.scrollWidth>innerWidth,summary:[...document.querySelectorAll('.metric strong')].map(x=>x.textContent),source:reviewDebug.sourceHash})`);
 const latestHash=createHash('sha256').update(fs.readFileSync(path.join(folder,'year_plan_results.json'))).digest('hex');
 check('exact_frozen_source_hash',initial.source===latestHash,{html:initial.source,source:latestHash});
 check('96_actions_24_halves',initial.actions===96&&initial.halves===24&&initial.domActions===96&&initial.domHalves===24,initial);
 check('desktop_no_horizontal_overflow',!initial.overflow,initial.overflow);
 await evaluate(`document.querySelector('[data-action="0"]').focus()`);
 await send('Input.dispatchKeyEvent',{type:'keyDown',key:'ArrowRight',code:'ArrowRight',windowsVirtualKeyCode:39});
 check('keyboard_next_action',await evaluate('reviewDebug.selected===1'));
 await send('Input.dispatchKeyEvent',{type:'keyDown',key:'End',code:'End',windowsVirtualKeyCode:35});
 check('keyboard_half_end',await evaluate('reviewDebug.selected===3'));
 await evaluate(`reviewDebug.jump(37)`);await sleep(100);
 check('first_lesson_jump',await evaluate(`reviewDebug.selected===36&&document.querySelector('#inspector h2').textContent.includes('수레')`));
 const expected=JSON.parse(fs.readFileSync(path.join(folder,'year_plan_results.json'),'utf8')).first_year;
 const visible=await evaluate(`({gold:document.querySelectorAll('.metric strong')[3].textContent,gates:[...document.querySelectorAll('#panel-quests tbody tr')].map(x=>x.textContent),canonBadge:document.querySelectorAll('.canon-badge').length,firstYear:JSON.parse(document.getElementById('review-data').textContent).first_year.final})`);
 check('exact_source_year_end',visible.firstYear.gold===expected.final.gold&&JSON.stringify(visible.firstYear.stats)===JSON.stringify(expected.final.stats),{actual:visible.firstYear,expected:expected.final});
 check('canonical_badge_only_C01',visible.canonBadge===1,visible.canonBadge);
 check('gate_npc_names_not_generic',visible.gates.some(x=>x.includes('가이오'))&&!visible.gates.some(x=>x.includes('NPC')),visible.gates);
 await evaluate(`document.getElementById('tab-plan').focus()`);
 await send('Input.dispatchKeyEvent',{type:'keyDown',key:'ArrowRight',code:'ArrowRight',windowsVirtualKeyCode:39});
 check('keyboard_tab_navigation',await evaluate(`reviewDebug.selectedTab==='quests'&&!document.getElementById('panel-quests').hidden`));
 await evaluate(`reviewDebug.setTab('plan');reviewDebug.jump(1);window.scrollTo(0,0)`);await sleep(100);
 fs.writeFileSync(path.join(qa,'desktop.png'),Buffer.from((await send('Page.captureScreenshot',{format:'png',captureBeyondViewport:false})).data,'base64'));
 await send('Emulation.setDeviceMetricsOverride',{width:390,height:844,deviceScaleFactor:1,mobile:true});await sleep(150);
 await evaluate(`reviewDebug.jump(37);window.scrollTo(0,0)`);await sleep(100);
 const mobile=await evaluate(`({width:innerWidth,scrollWidth:document.documentElement.scrollWidth,inspectorInTimeline:document.getElementById('inspector').parentElement.id==='timeline',selectedHalf:document.getElementById('inspector').previousElementSibling?.dataset.half})`);
 check('mobile_no_horizontal_overflow',mobile.scrollWidth<=mobile.width,mobile);
 check('mobile_inline_inspector',mobile.inspectorInTimeline&&mobile.selectedHalf==='10',mobile);
 await evaluate(`reviewDebug.jump(1);window.scrollTo(0,0)`);await sleep(100);
 fs.writeFileSync(path.join(qa,'mobile.png'),Buffer.from((await send('Page.captureScreenshot',{format:'png',captureBeyondViewport:false})).data,'base64'));
 for(const name of ['quests','calendar','stories']){await evaluate(`reviewDebug.setTab('${name}');window.scrollTo(0,0)`);check('mobile_'+name+'_no_overflow',await evaluate('document.documentElement.scrollWidth<=innerWidth'));}
 const language=await evaluate(`({replacementCharacters:(document.body.textContent.match(/\\uFFFD/g)||[]).length,japaneseKana:(document.body.textContent.match(/[\\u3040-\\u30ff]/g)||[]).length})`);
 check('korean_text_no_replacement_or_japanese_labels',language.replacementCharacters===0&&language.japaneseKana===0,language);
 check('browser_runtime_exceptions',errors.length===0,errors);
 const receipt={date:new Date().toISOString(),browser:'Microsoft Edge headless via local CDP',external_packages:false,source_sha256:initial.source,checks,errors,screenshots:['ui_qa/desktop.png','ui_qa/mobile.png'],limits:['One representative input path; seeded campaign not rerun.','No Unity or user save accessed.','Visual screenshots plus DOM and keyboard checks; not a product playtest.']};
 fs.writeFileSync(path.join(qa,'ui_check_result.json'),JSON.stringify(receipt,null,2)+'\n');
 console.log(JSON.stringify({passed:checks.length,receipt:path.join(qa,'ui_check_result.json'),summary:initial.summary}));
 await send('Browser.close').catch(()=>{});
}catch(error){fs.writeFileSync(path.join(qa,'ui_check_result.json'),JSON.stringify({date:new Date().toISOString(),checks,errors,failure:String(error)},null,2)+'\n');console.error(error);process.exitCode=1;}finally{socket?.close();browser.kill();}
