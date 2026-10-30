from pathlib import Path
import hashlib, html, json, re, sys
sys.stdout.reconfigure(encoding='utf-8')
root=Path(__file__).resolve().parent
files=['01_rules.txt']+[f'02_scene{n}.txt' for n in range(1,6)]+['03_npc_attendance_lines.txt']
texts={n:(root/n).read_text(encoding='utf-8') for n in files}
assert all('\ufffd' not in s for s in texts.values())
npcs={};parts=re.split(r'\n([1-5])회 참석\n',texts[files[-1]])
for i in range(1,len(parts),2):
    rows=re.findall(r'([^\n]+) / (NPC_[A-Z_]+)\n([^\n]+)',parts[i+1]);assert len(rows)==13
    for name,ident,line in rows:npcs.setdefault(ident,{'name':name,'lines':{}})['lines'][parts[i]]=line
assert len(npcs)==13 and all(set(n['lines'])==set('12345') for n in npcs.values())
old=(root.parent/'birthday_script_v1_20261030/03_year1_npc_lines.txt').read_text(encoding='utf-8')
approved={ident:line for _,ident,line in re.findall(r'([^\n]+) / (NPC_[A-Z_]+)\n([^\n]+)',old)}
assert len(approved)==13 and all(npcs[k]['lines']['1']==v for k,v in approved.items())
assert not any(re.search(r'(?:또(?:\s|[.!?,])|다시|이번에도|매년)',line) for n in npcs.values() for k,line in n['lines'].items() if k!='1')
scenes={}
for n in range(1,6):
    raw=texts[f'02_scene{n}.txt'];s=raw.split('[통본 시작]\n',1)[1].split('\n[통본 끝]',1)[0]
    assert s.count('[참석 NPC A]')==s.count('[참석 NPC B]')==1
    assert all(name+'\n' in s for name in ['우리야','드보라','디모데'])
    assert '[우리야 축하말]' not in s and '목소리를 높인다' in s
    scenes[str(n)]={'title':raw.splitlines()[0],'text':s}
opts=''.join(f'<option value="{k}">{v["name"]}</option>' for k,v in npcs.items())
counts=''.join(f'<option value="{n}">{n}회</option>' for n in range(1,6))
sceneopts=''.join(f'<option value="{n}">{v["title"]}</option>' for n,v in scenes.items())
details=''.join(f'<details><summary>{html.escape(n)}</summary><pre>{html.escape(texts[n])}</pre></details>' for n in files)
data=json.dumps({'npcs':npcs,'scenes':scenes},ensure_ascii=False).replace('</','<\\/')
page='''<!doctype html><html lang="ko"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>생일 원고 v4 — 친구 셋과 함께</title>
<style>body{margin:0;background:#edf2f8;color:#192a51;font:17px/1.85 system-ui,sans-serif}main{max-width:1000px;margin:auto;padding:32px 24px 70px}h1{font-size:30px;line-height:1.4}h2{font-size:23px}.note{background:#e7f4ff;border-left:5px solid #1098f7;padding:18px 22px;border-radius:14px}.panel,details{background:white;border-radius:16px;padding:24px;margin-top:20px}.row{display:flex;flex-wrap:wrap;gap:18px}label{display:block;font-size:15px}select{display:block;font:inherit;padding:8px 12px;background:white;color:#192a51;border:1px solid #b7cce3;border-radius:8px;margin-top:4px;max-width:100%}pre{font:inherit;white-space:pre-wrap;word-break:keep-all}summary{cursor:pointer;font-weight:700}.sub{font-size:14px;color:#596f8b}button{font:inherit;background:#192a51;color:white;border:0;border-radius:9px;padding:8px 14px;cursor:pointer;margin:0 8px 10px 0}button:hover{background:#1098f7}.card{flex:1;min-width:220px;background:#f4f7fb;padding:16px;border-radius:12px}.fixed{padding:12px 16px;border-radius:10px;background:#e7f4ff;font-weight:650}.badge{display:inline-block;background:#fff0d5;border-radius:20px;padding:3px 12px;font-size:14px}#script{color:#202d3e;font-size:18px}</style>
<main><p style="background:#e7f4ff;padding:16px;border-left:5px solid #1098f7;border-radius:10px"><b>제출한 수정본 반영 완료</b><br>수정12곳이 반영되고4·5번째 공통 대화를 새로 쓴 버전입니다. <a href="../birthday_user_revision_v5_20261030/review.html">새 원고 보기</a> · <a href="../birthday_user_revision_v5_20261030/editor.html">새 원고 이어서 수정하기</a><br>이전 편집기의 임시 수정은 그대로 남겨 두었습니다.</p><h1>생일 원고 v4<br>친구 셋과, 나를 축하해 주는 사람들</h1><p class="note"><b>친구 셋 고정 · 일반 NPC 친밀 상위 두 명</b><br>친구별 횟수 선택을 없애고 이전의 생활 대화를 복원했습니다. NPC 축하말은 각자의 실제 참석 횟수로만 바뀝니다. 반복을 강조하는 표현은 덜어냈습니다.</p>
<section class="panel"><h2>생일 장면 읽기</h2><p><a href="editor.html">문구 직접 고치기 →</a></p><button id="first">첫 생일</button><button id="late">다섯 번째 생일 · NPC 첫 참석</button><label>플레이어의 생일 공통 장면<select id="scene">SCENES</select></label><p class="fixed">고정 참석 친구: 우리야 · 드보라 · 디모데</p><div class="row"><div class="card"><label>친밀도 1위 NPC — 검토용 선택<select id="a">OPTIONS</select></label><label>이 NPC의 이번 참석 횟수<select id="ac">COUNTS</select></label></div><div class="card"><label>친밀도 2위 NPC — 검토용 선택<select id="b">OPTIONS</select></label><label>이 NPC의 이번 참석 횟수<select id="bc">COUNTS</select></label></div></div><p class="sub" id="info"></p><p class="sub">이 화면은 원고 읽기용입니다. NPC 선택은 예시이며 실제 만남·친밀도·참석 저장을 읽지 않습니다. 게임 연결 시 친밀도 순으로 두 명을 선정합니다.</p></section>
<section class="panel"><h2 id="heading"></h2><span class="badge">복원한 공통 장면과 수정 대사 REVIEW · 게임 미반영</span><pre id="script"></pre></section><h2>전체 원고와 기준</h2>DETAILS</main>
<script>const data=DATA;const $=x=>document.querySelector(x);const scene=$('#scene'),a=$('#a'),b=$('#b'),ac=$('#ac'),bc=$('#bc');let selected=[];
function render(){if(a.value===b.value)b.value=Object.keys(data.npcs).find(id=>id!==a.value);for(const s of [ac,bc]){for(const o of s.options)o.disabled=Number(o.value)>Number(scene.value);if(Number(s.value)>Number(scene.value))s.value=scene.value;}const d=data.scenes[scene.value];selected=[];function line(id,count){let n=data.npcs[id];selected.push({id,count:Number(count),line:n.lines[count]});return n.name+'\\n'+n.lines[count];}$('#script').textContent=d.text.replace('[참석 NPC A]',line(a.value,ac.value)).replace('[참석 NPC B]',line(b.value,bc.value));$('#heading').textContent=d.title;$('#info').textContent='친구 셋은 항상 참석 / '+data.npcs[a.value].name+' '+ac.value+'회 · '+data.npcs[b.value].name+' '+bc.value+'회';}
function preset(late){scene.value=late?'5':'1';a.value='NPC_HERBALIST';b.value='NPC_HUNTER';ac.value=bc.value='1';render();}$('#first').onclick=()=>preset(false);$('#late').onclick=()=>preset(true);[scene,a,b,ac,bc].forEach(s=>s.onchange=render);preset(false);
if(new URLSearchParams(location.search).has('verify')){let checks=0;const check=(x,m)=>{if(!x)throw Error(m);checks++;};for(let n=1;n<=5;n++){scene.value=String(n);render();let s=$('#script').textContent;check(['우리야','드보라','디모데'].every(x=>s.includes(x+'\\n')),'fixed friends '+n);check(!s.includes('['),'no unfilled slots '+n);}preset(true);check(selected.find(x=>x.id==='NPC_HUNTER').line==='축하해.','late first Ethan');check(selected.find(x=>x.id==='NPC_HERBALIST').line==='생일 축하해. 이 순간으로 치유되길 바래.','approved Phoebe');check(!document.querySelector('[data-friend]'),'no friend counters');for(const [id,n] of Object.entries(data.npcs)){a.value=id;b.value=Object.keys(data.npcs).find(x=>x!==id);for(let k=1;k<=5;k++){ac.value=String(k);render();check(selected.find(x=>x.id===id).line===n.lines[k],'NPC '+id+k);}}a.value='NPC_HERBALIST';b.value='NPC_HUNTER';ac.value='2';bc.value='5';render();check(selected[0].count===2,'A independent');check(selected[1].count===5,'B independent');a.value=b.value='NPC_HUNTER';render();check(selected[0].id!==selected[1].id,'unique guests');scene.value='1';render();check(selected.every(x=>x.count===1),'count bound');preset(false);const p=document.createElement('pre');p.id='proof';p.textContent=JSON.stringify({status:'PASS',checks});document.body.append(p);}</script></html>'''
page=page.replace('SCENES',sceneopts).replace('OPTIONS',opts).replace('COUNTS',counts).replace('DETAILS',details).replace('DATA',data)
(root/'review.html').write_text(page,encoding='utf-8')
manifest={'status':'FIXED_FRIENDS_5_COMMON_SCENES_NPC_ATTENDANCE_REVIEW_NOT_IMPLEMENTED','commonScenes':5,'fixedFriends':['FRIEND_URIYA','FRIEND_DEBORAH','FRIEND_TIMOTHY'],'friendCounterControls':0,'npcLines':65,'approvedFirstNpcLinesExact':True,'sources':{n:hashlib.sha256((root/n).read_bytes()).hexdigest() for n in files}}
(root/'manifest.json').write_text(json.dumps(manifest,ensure_ascii=False,indent=2),encoding='utf-8')
body='<callout icon="🎂" color="yellow_bg">\n2026-10-30 사용자 수정: 친구 셋은 모든 생일 고정 참석, 일반 NPC만 친밀 상위 두 명 선정. 친구별 참석 대사 선택을 폐기하고 이전 v1/v2의 생활 대화를 복원한다. NPC는 자신의 실제 참석 횟수로 선택하되 반복 의무감이 드는 표현을 개편한다. 새 패키지 REVIEW이며 게임 미반영이다.\n</callout>\n\n'
body+='기준: <mention url="https://app.notion.com/p/4095072731a78193b94afc41cc43f465" />\n\n이전 참석 기준판(대체 이력): <mention url="https://app.notion.com/p/4095072731a781878547db967e9d26d3" />\n\n'
for n in files:body+='## '+n+'\n\n```text\n'+texts[n].rstrip()+'\n```\n\n원본 SHA-256: `'+manifest['sources'][n]+'`\n\n'
body+='로컬 검토 화면: `D:/unity/project/UDT3/Review/birthday_fixed_friends_v4_20261030/review.html`\n'
(root/'notion_body.txt').write_text(body,encoding='utf-8')
print(json.dumps({'commonScenes':5,'friendCounters':0,'npcLines':65,'approvedFirstNpcLinesExact':True,'reviewBytes':(root/'review.html').stat().st_size}))
