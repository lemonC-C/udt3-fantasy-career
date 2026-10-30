from pathlib import Path
import hashlib, html, json, re, sys
sys.stdout.reconfigure(encoding='utf-8')
root=Path(__file__).resolve().parent
files=['01_attendance_rules.txt','02_friend_attendance_lines.txt','03_npc_attendance_lines.txt','04_common_scene.txt']
texts={n:(root/n).read_text(encoding='utf-8') for n in files}
assert all('\ufffd' not in s for s in texts.values())
def parse(text,prefix,count):
    parts=re.split(r'\n([1-5])회 참석\n',text); out={}
    for i in range(1,len(parts),2):
        rows=re.findall(r'([^\n]+) / ('+prefix+r'[A-Z_]+)\n([^\n]+)',parts[i+1])
        assert len(rows)==count,(parts[i],len(rows))
        for name,ident,line in rows:
            out.setdefault(ident,{'name':name,'lines':{}})['lines'][parts[i]]=line
    assert len(out)==count
    assert all(set(x['lines'])==set('12345') for x in out.values())
    return out
friends=parse(texts[files[1]],'FRIEND_',3)
npcs=parse(texts[files[2]],'NPC_',13)
approved=(root.parent/'birthday_script_v1_20261030/03_year1_npc_lines.txt').read_text(encoding='utf-8')
original={ident:line for _,ident,line in re.findall(r'([^\n]+) / (NPC_[A-Z_]+)\n([^\n]+)',approved)}
assert len(original)==13 and all(npcs[k]['lines']['1']==v for k,v in original.items())
assert npcs['NPC_HERBALIST']['lines']['1']=='생일 축하해. 이 순간으로 치유되길 바래.'
assert npcs['NPC_HUNTER']['lines']['1']=='축하해.'
common=texts[files[3]].split('[통본 시작]\n',1)[1].split('\n[통본 끝]',1)[0]
for marker in ['우리야','드보라','디모데','참석 NPC A','참석 NPC B']:
    assert common.count('['+marker+' 축하말]')==1
options='<option value="">참석자 없음</option>'+''.join(f'<option value="{k}">{v["name"]}</option>' for k,v in npcs.items())
numbers=''.join(f'<option value="{n}">{n}회</option>' for n in range(1,6))
friend_controls=''.join(f'<label>{x["name"]}<select data-friend="{k}">{numbers}</select></label>' for k,x in friends.items())
details=''.join(f'<details><summary>{html.escape(n)}</summary><pre>{html.escape(texts[n])}</pre></details>' for n in files)
data=json.dumps({'friends':friends,'npcs':npcs,'common':common},ensure_ascii=False).replace('</','<\\/')
page='''<!doctype html><html lang="ko"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>생일 원고 v3 — 인물별 참석 횟수</title>
<style>body{margin:0;background:#edf2f8;color:#192a51;font:17px/1.85 system-ui,sans-serif}main{max-width:1000px;margin:auto;padding:32px 24px 70px}h1{font-size:30px;line-height:1.4}h2{font-size:23px}h3{font-size:18px;margin:8px 0}.note{background:#e7f4ff;border-left:5px solid #1098f7;padding:18px 22px;border-radius:14px}.panel,details{background:white;border-radius:16px;padding:24px;margin-top:20px}.row{display:flex;flex-wrap:wrap;gap:14px 24px}label{display:block;font-size:15px}select{display:block;font:inherit;padding:7px 12px;background:white;color:#192a51;border:1px solid #b7cce3;border-radius:8px;margin-top:4px}pre{font:inherit;white-space:pre-wrap;word-break:keep-all}summary{cursor:pointer;font-weight:700}.sub{font-size:14px;color:#596f8b}button{font:inherit;background:#192a51;color:white;border:0;border-radius:9px;padding:8px 14px;cursor:pointer;margin:0 8px 8px 0}button:hover{background:#1098f7}.card{flex:1;min-width:200px;background:#f4f7fb;padding:16px;border-radius:12px}.badge{display:inline-block;background:#fff0d5;border-radius:20px;padding:3px 12px;font-size:14px}#summary{background:#e7f4ff;border-radius:10px;padding:12px 16px}#script{color:#202d3e;font-size:18px}</style>
<main><h1>생일 원고 v3<br>각자 함께 축하한 횟수만큼</h1><p class="note"><b>연차 기준 폐기 · 인물별 실제 참석 1~5회</b><br>게임의 다섯 번째 생일이어도 처음 온 NPC는 첫 참석 대사로 축하합니다. 친구 셋도 각자 기록을 사용합니다. 현재는 원고·조합 검토용이며 실제 게임 저장을 읽거나 바꾸지 않습니다.</p>
<section class="panel"><h2>서로 다른 참석 기록으로 읽기</h2><button id="late">다섯 번째 생일 · NPC는 첫 참석</button><button id="mixed">서로 다른 참석 횟수</button><button id="first">모두 첫 참석</button><div class="row"><label>플레이어의 생일 차례 — 대사 단계와 별개<select id="occasion">NUMBERS</select></label></div><p class="sub">아래 횟수는 이번 축하를 포함한 각 인물의 누적 참석입니다. 플레이어의 생일 차례보다 많이 참석할 수는 없습니다. 이 값은 검토용 가정입니다.</p>
<h3>친구별 이번 참석 횟수</h3><div class="row">FRIENDS</div><h3>선정된 NPC와 각자의 이번 참석 횟수</h3><div class="row"><div class="card"><label>참석 NPC A<select id="a">OPTIONS</select></label><label>이번 참석 횟수<select id="ac">NUMBERS</select></label></div><div class="card"><label>참석 NPC B<select id="b">OPTIONS</select></label><label>이번 참석 횟수<select id="bc">NUMBERS</select></label></div></div><p id="summary"></p><p id="info" class="sub"></p></section>
<section class="panel"><h2>오늘의 축하 장면</h2><span class="badge">새 공통 장면·친구 대사·NPC 2~5회는 REVIEW</span><p class="sub">NPC 첫 참석 13개는 기존 승인 문장 그대로 보존했습니다. 친밀한 표현의 변화는 아래 원고 전문에서 인물별로 비교할 수 있습니다.</p><pre id="script"></pre></section><h2>전체 원고와 기록 기준</h2>DETAILS</main>
<script>const data=DATA;const $=x=>document.querySelector(x);const occasion=$('#occasion'),a=$('#a'),b=$('#b'),ac=$('#ac'),bc=$('#bc');const fc=[...document.querySelectorAll('[data-friend]')];let chosenSnapshot=[];
function clamp(){const max=Number(occasion.value);for(const s of [...fc,ac,bc]){for(const o of s.options)o.disabled=Number(o.value)>max;if(Number(s.value)>max)s.value=String(max);}}
function render(){clamp();chosenSnapshot=[];let text=data.common;let summary=[];for(const s of fc){let d=data.friends[s.dataset.friend],n=s.value;summary.push(d.name+' '+n+'회');text=text.replace('['+d.name+' 축하말]',d.name+'\\n'+d.lines[n]);chosenSnapshot.push({id:s.dataset.friend,count:Number(n),line:d.lines[n]});}let seen=new Set();function guest(id,n){if(!id||seen.has(id))return '';seen.add(id);let d=data.npcs[id];summary.push(d.name+' '+n+'회');chosenSnapshot.push({id,count:Number(n),line:d.lines[n]});return d.name+'\\n'+d.lines[n];}text=text.replace('[참석 NPC A 축하말]',guest(a.value,ac.value)).replace('[참석 NPC B 축하말]',guest(b.value,bc.value));ac.disabled=!a.value;bc.disabled=!b.value||b.value===a.value;$('#script').textContent=text.replace(/\\n{3,}/g,'\\n\\n');$('#summary').textContent='플레이어 생일 '+occasion.value+'번째 / '+summary.join(' · ');$('#info').textContent=a.value&&a.value===b.value?'같은 NPC는 한 번만 참석자로 표시합니다.':'횟수는 인물별로 독립적입니다. 중간에 빠진 생일이 있어도 누적 참석만 사용합니다.';}
function preset(kind){occasion.value='5';a.value='NPC_HERBALIST';b.value='NPC_HUNTER';fc.forEach(s=>s.value='5');ac.value=bc.value='1';if(kind==='mixed'){fc[0].value='5';fc[1].value='3';fc[2].value='2';ac.value='1';bc.value='4';}if(kind==='first'){occasion.value='1';fc.forEach(s=>s.value='1');}render();}$('#late').onclick=()=>preset('late');$('#mixed').onclick=()=>preset('mixed');$('#first').onclick=()=>preset('first');[occasion,a,b,ac,bc,...fc].forEach(s=>s.onchange=render);preset('late');
if(new URLSearchParams(location.search).has('verify')){let checks=0;const check=(x,m)=>{if(!x)throw Error(m);checks++;};preset('late');check(chosenSnapshot.find(x=>x.id==='NPC_HUNTER').line==='축하해.','late first Ethan');check(chosenSnapshot.find(x=>x.id==='NPC_HERBALIST').line==='생일 축하해. 이 순간으로 치유되길 바래.','approved Phoebe');check(fc.every(s=>s.value==='5'),'friend5 and npc1 mix');preset('mixed');check(chosenSnapshot.find(x=>x.id==='FRIEND_DEBORAH').count===3,'Deborah independent');check(chosenSnapshot.find(x=>x.id==='FRIEND_TIMOTHY').count===2,'Timothy independent');check(chosenSnapshot.find(x=>x.id==='NPC_HUNTER').count===4,'NPC independent');for(const [id,d] of Object.entries(data.npcs)){a.value=id;b.value='';for(let n=1;n<=5;n++){ac.value=String(n);render();check(chosenSnapshot.find(x=>x.id===id).line===d.lines[n],'NPC line '+id+n);}}for(const s of fc){for(let n=1;n<=5;n++){s.value=String(n);render();check(chosenSnapshot.find(x=>x.id===s.dataset.friend).line===data.friends[s.dataset.friend].lines[n],'friend line');}}a.value=b.value='NPC_HUNTER';ac.value='1';bc.value='5';render();check(chosenSnapshot.filter(x=>x.id==='NPC_HUNTER').length===1,'deduplicate');occasion.value='1';render();check(chosenSnapshot.every(x=>x.count===1),'impossible counts clamp');check(!$('#script').textContent.includes('['),'no unfilled slots');preset('late');const p=document.createElement('pre');p.id='proof';p.textContent=JSON.stringify({status:'PASS',checks});document.body.append(p);}</script></html>'''
page=page.replace('NUMBERS',numbers).replace('FRIENDS',friend_controls).replace('OPTIONS',options).replace('DETAILS',details).replace('DATA',data)
(root/'review.html').write_text(page,encoding='utf-8')
manifest={'status':'ATTENDANCE_RULE_REQUESTED_NEW_COPY_REVIEW_NOT_GAME_IMPLEMENTED','friendLines':15,'npcLines':65,'approvedNpcFirstLinesExact':True,'sources':{n:hashlib.sha256((root/n).read_bytes()).hexdigest() for n in files}}
(root/'manifest.json').write_text(json.dumps(manifest,ensure_ascii=False,indent=2),encoding='utf-8')
body='<callout icon="🎂" color="yellow_bg">\n2026-10-30 사용자 변경: 생일 대사는 연차가 아니라 인물 각자의 실제 누적 생일 참석 횟수1~5에 따라 더 친밀하게 한다. 친구3명도 독립 기록. 새 원고 REVIEW이며 게임 기록/Save23/빌드/공개 웹에 아직 연결하지 않았다.\n</callout>\n\n'
body+='기준/이전 합의: <mention url="https://app.notion.com/p/4095072731a78193b94afc41cc43f465" />\n\n기승인 첫 참석 NPC 원문: <mention url="https://app.notion.com/p/4095072731a7819aa6d3cf90a6bfe737" />\n\n'
for n in files:body+='## '+n+'\n\n```text\n'+texts[n].rstrip()+'\n```\n\n원본 SHA-256: `'+manifest['sources'][n]+'`\n\n'
body+='로컬 검토 화면: `D:/unity/project/UDT3/Review/birthday_attendance_v3_20261030/review.html`\n'
(root/'notion_body.txt').write_text(body,encoding='utf-8')
print(json.dumps({'friends':15,'npcs':65,'firstAttendanceApprovedExact':True,'reviewBytes':(root/'review.html').stat().st_size}))

# Link to fixed-friends v4 superseding preview.
from pathlib import Path as _V4Path
_v4notice='<p style="background:#fff0d5;padding:20px;border-left:5px solid #1098f7;border-radius:12px"><b>이전 생일 원고</b><br>최신 기준은 친구 셋 고정 참석·NPC 친밀 상위 두 명입니다. <a href="../birthday_fixed_friends_v4_20261030/review.html">최신 수정 원고 열기</a></p>'
_v4page=_V4Path(__file__).resolve().parent/'review.html'
_v4html=_v4page.read_text(encoding='utf-8')
if _v4notice not in _v4html: _v4page.write_text(_v4html.replace('<main>','<main>'+_v4notice,1),encoding='utf-8')
