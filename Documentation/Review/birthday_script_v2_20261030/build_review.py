from pathlib import Path
import hashlib, html, json, re, sys
sys.stdout.reconfigure(encoding='utf-8')
root=Path(__file__).resolve().parent
v1=root.parent/'birthday_script_v1_20261030'
files=['01_scope_and_approval.txt']+[f'02_year{y}_full_script.txt' for y in range(2,6)]+['03_npc_year2_to5.txt']
texts={n:(root/n).read_text(encoding='utf-8') for n in files}
assert all('\ufffd' not in t for t in texts.values())
pattern=r'\d{2}\. ([^\n|]+) \| (NPC_[A-Z_]+)\n([^\n]+)'
parts=re.split(r'\n([2-5])년차 — [^\n]+\n',texts[files[-1]])
years={}
for i in range(1,len(parts),2):
    y=int(parts[i]);npcs=[dict(name=n.strip(),id=ident,line=line) for n,ident,line in re.findall(pattern,parts[i+1])]
    assert len(npcs)==13 and len({n['id'] for n in npcs})==13
    raw=texts[f'02_year{y}_full_script.txt'];script=raw.split('[통본 시작]\n',1)[1].split('\n[통본 끝]',1)[0]
    assert script.count('[참석 NPC A]')==script.count('[참석 NPC B]')==1
    years[y]=dict(title=raw.splitlines()[0],status='REVIEW · 새 원고',script=script,npcs=npcs)
approved=(v1/'03_year1_npc_lines.txt').read_text(encoding='utf-8')
npcs=[]
for b in approved.split('\n\n'):
    if ' / NPC_' in b:
        head,line=b.split('\n',1);name,ident=head.split(' / ');npcs.append(dict(name=name,id=ident,line=line))
assert len(npcs)==13
assert next(n['line'] for n in npcs if n['id']=='NPC_HERBALIST')=='생일 축하해. 이 순간으로 치유되길 바래.'
assert next(n['line'] for n in npcs if n['id']=='NPC_HUNTER')=='축하해.'
raw=(v1/'02_year1_full_script.txt').read_text(encoding='utf-8')
s='나레이션\n'+raw.split('\n\n나레이션\n',1)[1].split('\n\n마무리 연출\n',1)[0]
s=s.replace('[참석 NPC A 축하 대사]\n03_year1_npc_lines.txt에서 해당 인물 대사1개 삽입.','[참석 NPC A]').replace('[참석 NPC B 축하 대사]\n다른 참석 인물이 있을 때만 해당 인물 대사1개 삽입. A와 B 외 나머지 NPC 대사는 재생하지 않는다.','[참석 NPC B]')
years[1]=dict(title=raw.splitlines()[0],status='OWNER APPROVED · 1년차 승인본',script=s,npcs=npcs)
raw=texts['02_year4_full_script.txt']
memory=raw.split('\n우리야\n처음엔 문 앞에서',1)[1].split('\n연결 메모',1)[0]
memory='우리야\n처음엔 문 앞에서'+memory.strip('\n')
old=years[4]['script'].split('우리야\n그런데 왜 다들 식탁만 봐?',1)[1].split('\n\n[참석 NPC A]',1)[0]
old='우리야\n그런데 왜 다들 식탁만 봐?'+old
years[4]['memoryScript']=years[4]['script'].replace(old,memory)
assert years[4]['memoryScript']!=years[4]['script'] and years[4]['memoryScript'].count('처음엔 문 앞에서')==1
options='<option value="">참석자 없음</option>'+''.join(f'<option value="{n["id"]}">{n["name"]}</option>' for n in npcs)
yearopts=''.join(f'<option value="{y}">{y}년차</option>' for y in range(1,6))
details=''.join(f'<details><summary>{html.escape(n)}</summary><pre>{html.escape(texts[n])}</pre></details>' for n in files)
data=json.dumps(years,ensure_ascii=False).replace('</','<\\/')
page='''<!doctype html><html lang="ko"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>생일 원고 v2 — 1~5년차</title>
<style>body{margin:0;background:#edf2f8;color:#192a51;font:17px/1.85 system-ui,sans-serif}main{max-width:940px;margin:auto;padding:35px 24px 70px}h1{font-size:30px;line-height:1.4}h2{font-size:23px}.note{background:#e7f4ff;border-left:5px solid #1098f7;padding:20px;border-radius:14px}.panel,details{background:white;border-radius:16px;padding:24px;margin-top:20px}label{display:inline-block;margin:0 18px 12px 0}select{display:block;font:inherit;padding:7px 14px;background:white;color:#192a51;border:1px solid #bccde0;border-radius:8px}pre{font:inherit;white-space:pre-wrap;word-break:keep-all}summary{font-weight:700;cursor:pointer}.sub{font-size:14px;color:#5b6d87}.status{display:inline-block;padding:3px 12px;border-radius:20px;background:#fff0d5}#script{color:#202d3e}#memoryRow{display:block}.approved{background:#e7f4ff!important}</style>
<main><h1>생일 원고 v2 — 1~5년차</h1><p class="note"><b>1년차 승인 / 2~5년차 검토용 / 게임 미반영</b><br>뵈뵈·에단의1년차 대사는 사용자 지정 문구로 수정했습니다. 연차별 통본과 참석자 두 명을 바꿔 읽을 수 있습니다. 실제 친밀도 선발이나 게임 저장을 읽지 않습니다.</p>
<section class="panel"><label>연차<select id="year">YEARS</select></label><label>참석 NPC A<select id="a">OPTIONS</select></label><label>참석 NPC B<select id="b">OPTIONS</select></label><label id="memoryRow"><input type="checkbox" id="memory">1년차 기본 생일 완료 기록이 있는 경우의4년차 대체 대사 보기 — 검토 가정</label><h2 id="heading"></h2><span id="status" class="status"></span><p id="info" class="sub"></p><pre id="script"></pre></section>
<h2>새 원고 전문과 적용 메모</h2>DETAILS<p><a href="../birthday_script_v1_20261030/review.html">1년차 승인본 전문 보기</a></p></main>
<script>const data=DATA;const year=document.querySelector('#year'),a=document.querySelector('#a'),b=document.querySelector('#b'),memory=document.querySelector('#memory');function render(){let y=Number(year.value),d=data[y],seen=new Set();function line(id){if(!id||seen.has(id))return '';seen.add(id);let n=d.npcs.find(x=>x.id===id);return n.name+'\\n'+n.line;}let text=(y===4&&memory.checked)?d.memoryScript:d.script;text=text.replace('[참석 NPC A]',line(a.value)).replace('[참석 NPC B]',line(b.value));document.querySelector('#script').textContent=text.replace(/\\n{3,}/g,'\\n\\n');document.querySelector('#heading').textContent=d.title;const badge=document.querySelector('#status');badge.textContent=d.status;badge.classList.toggle('approved',y===1);document.querySelector('#memoryRow').style.display=y===4?'block':'none';document.querySelector('#info').textContent=a.value&&a.value===b.value?'같은 NPC는 한 번만 표시합니다.':'참석자 선택과 기억 조건은 검토용입니다. 실제 게임 상태를 확인한 결과가 아닙니다.';}year.value='2';a.value='NPC_HERBALIST';b.value='NPC_HUNTER';year.onchange=a.onchange=b.onchange=memory.onchange=render;render();
if(new URLSearchParams(location.search).has('verify')){let count=0;const check=(v,msg)=>{if(!v)throw Error(msg);count++;};for(let y=1;y<=5;y++){year.value=String(y);render();check(!document.querySelector('#script').textContent.includes('[참석 NPC'),'unfilled slot '+y);check(document.querySelector('#heading').textContent.startsWith(y+'년차'),'year '+y);}year.value='1';render();check(document.querySelector('#script').textContent.includes('생일 축하해. 이 순간으로 치유되길 바래.'),'approved Phoebe');check(document.querySelector('#script').textContent.includes('에단\\n축하해.'),'approved Ethan');year.value='4';memory.checked=false;render();const base=document.querySelector('#script').textContent;memory.checked=true;render();const changed=document.querySelector('#script').textContent;check(base!==changed&&changed.includes('처음엔 문 앞에서'),'memory swap');check(!changed.includes('그런데 왜 다들 식탁만 봐?'),'memory replaces');b.value=a.value;render();check(document.querySelector('#script').textContent.split('뵈뵈\\n').length===2,'no duplicate NPC');year.value='2';memory.checked=false;a.value='NPC_HERBALIST';b.value='NPC_HUNTER';render();let p=document.createElement('pre');p.id='proof';p.textContent=JSON.stringify({status:'PASS',checks:count});document.body.append(p);}</script></html>'''
page=page.replace('YEARS',yearopts).replace('OPTIONS',options).replace('DETAILS',details).replace('DATA',data)
(root/'review.html').write_text(page,encoding='utf-8')
manifest={'status':'Y1_APPROVED_Y2_Y5_REVIEW_NOT_IMPLEMENTED','yearlySceneCount':5,'newNpcLineCount':52,'sourceFiles':{n:hashlib.sha256((root/n).read_bytes()).hexdigest() for n in files},'approvedYear1':{n:hashlib.sha256((v1/n).read_bytes()).hexdigest() for n in ['02_year1_full_script.txt','03_year1_npc_lines.txt']}}
(root/'manifest.json').write_text(json.dumps(manifest,ensure_ascii=False,indent=2),encoding='utf-8')
body='<callout icon="✍️" color="yellow_bg">\n2~5년차 새 원고 REVIEW. 1년차 승인/두 대사 수정은 반영했으나, 이 페이지의 새4개 통본·52개 NPC대사·기억 대체안은 아직 미승인이다. 실제 게임 연결/보상/저장 변경 없음.\n</callout>\n\n'
body+='기준: <mention url="https://app.notion.com/p/4095072731a78193b94afc41cc43f465" />\n\n'
for n in files:body+='## '+n+'\n\n```text\n'+texts[n].rstrip()+'\n```\n\n원본 SHA-256: `'+manifest['sourceFiles'][n]+'`\n\n'
(root/'notion_body.txt').write_text(body,encoding='utf-8')
print(json.dumps({'newScenes':4,'newNpcLines':52,'reviewBytes':(root/'review.html').stat().st_size},ensure_ascii=False))

# Preserve navigation to the superseding attendance-based manuscript.
from pathlib import Path as _Path
_notice = '<p style="background:#fff0d5;padding:20px;border-left:5px solid #1098f7;border-radius:12px"><b>이전 연차별 원고</b><br>현재 기준은 인물별 실제 생일 참석 횟수입니다. 이 페이지의 연차별 배치는 현행안에서 제외했습니다. <a href="../birthday_attendance_v3_20261030/review.html">최신 참석 횟수별 원고 열기</a></p>'
_review = _Path(__file__).resolve().parent / 'review.html'
_markup = _review.read_text(encoding='utf-8')
if _notice not in _markup: _review.write_text(_markup.replace('<main>', '<main>' + _notice, 1), encoding='utf-8')

# Link to fixed-friends v4 superseding preview.
from pathlib import Path as _V4Path
_v4notice='<p style="background:#fff0d5;padding:20px;border-left:5px solid #1098f7;border-radius:12px"><b>이전 생일 원고</b><br>최신 기준은 친구 셋 고정 참석·NPC 친밀 상위 두 명입니다. <a href="../birthday_fixed_friends_v4_20261030/review.html">최신 수정 원고 열기</a></p>'
_v4page=_V4Path(__file__).resolve().parent/'review.html'
_v4html=_v4page.read_text(encoding='utf-8')
if _v4notice not in _v4html: _v4page.write_text(_v4html.replace('<main>','<main>'+_v4notice,1),encoding='utf-8')
