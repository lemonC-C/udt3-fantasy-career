from pathlib import Path
import hashlib, html, json, sys

sys.stdout.reconfigure(encoding='utf-8')
root = Path(__file__).resolve().parent
names = ['01_five_year_outline.txt', '02_year1_full_script.txt', '03_year1_npc_lines.txt', '04_review_notes.txt']
texts = {n: (root/n).read_text(encoding='utf-8') for n in names}
assert all('\ufffd' not in s for s in texts.values())
blocks = texts[names[2]].split('\n\n')
npcs = []
for b in blocks:
    if ' / NPC_' in b:
        head, line = b.split('\n', 1)
        label, ident = head.split(' / ')
        npcs.append({'name':label, 'id':ident, 'line':line})
assert len(npcs) == 13 and len({n['id'] for n in npcs}) == 13
base = texts[names[1]]
script = base.split('\n\n나레이션\n',1)[1]
script = '나레이션\n' + script.split('\n\n마무리 연출\n',1)[0]
options = '<option value="">참석자 없음</option>' + ''.join(f'<option value="{n["id"]}">{n["name"]}</option>' for n in npcs)
details = ''.join(f'<details><summary>{html.escape(n)}</summary><pre>{html.escape(texts[n])}</pre></details>' for n in names)
data=json.dumps({'npcs':npcs,'script':script}, ensure_ascii=False).replace('</','<\\/')
page='''<!doctype html><html lang="ko"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>생일 대본 v1 — 1년차 검토</title>
<style>body{margin:0;background:#edf2f8;color:#192a51;font:17px/1.85 system-ui,sans-serif}main{max-width:920px;margin:auto;padding:35px 24px 70px}h1{line-height:1.4;font-size:29px}h2{font-size:22px}.note{padding:18px 24px;border-left:5px solid #1098f7;background:#e7f4ff;border-radius:12px}.panel,details{background:white;border-radius:16px;padding:24px;margin-top:20px}label{display:inline-block;margin:0 18px 12px 0}select{display:block;font:inherit;color:#192a51;padding:7px 14px;border:1px solid #b9cce2;border-radius:8px;background:white}pre{font:inherit;white-space:pre-wrap;word-break:keep-all;margin:0}#script{color:#202d3e;font-size:18px}summary{cursor:pointer;font-weight:700}details pre{margin-top:20px;font-size:15px}.sub{font-size:14px;color:#586c89}</style>
<main><h1>생일 대본 v1<br>1년차 — 조금 서툰 축하</h1><p class="note"><b>1년차 원고 승인 · 게임 미반영</b><br>1년차 통본과 NPC13명 교체 대사, 1~5년차 구성안입니다. 아래 참석자 선택은 읽기용이며 실제 친밀도 선발을 수행하지 않습니다.</p>
<section class="panel"><h2>1년차 통본 읽기</h2><label>참석 NPC A<select id="a">OPTIONS</select></label><label>참석 NPC B<select id="b">OPTIONS</select></label><p class="sub" id="info"></p><pre id="script"></pre></section><h2>원고 전문 · 구성과 연결 메모</h2>DETAILS</main>
<script>const data=DATA; const a=document.querySelector('#a'), b=document.querySelector('#b');
function render(){let chosen=[a.value,b.value].filter(Boolean);let duplicate=chosen.length!==new Set(chosen).size;
function line(id,seen){if(!id||seen.has(id))return '';seen.add(id);let n=data.npcs.find(x=>x.id===id);return n.name+'\\n'+n.line;}let seen=new Set();
let text=data.script.replace('[참석 NPC A 축하 대사]\\n03_year1_npc_lines.txt에서 해당 인물 대사1개 삽입.',line(a.value,seen)).replace('[참석 NPC B 축하 대사]\\n다른 참석 인물이 있을 때만 해당 인물 대사1개 삽입. A와 B 외 나머지 NPC 대사는 재생하지 않는다.',line(b.value,seen));
document.querySelector('#script').textContent=text.replace(/\\n{3,}/g,'\\n\\n');document.querySelector('#info').textContent=duplicate?'같은 NPC는 한 번만 표시합니다.':'검토 예시입니다. 참석자 선정은 예시이며 원고 승인과 게임 반영은 별도입니다.';}
a.value='NPC_BLACKSMITH';b.value='NPC_INNKEEPER';a.onchange=b.onchange=render;render();</script></html>'''
page=page.replace('OPTIONS',options).replace('DETAILS',details).replace('DATA',data)
(root/'review.html').write_text(page,encoding='utf-8')
body='''<callout icon="🎂" color="yellow_bg">\n생일 대본 v1.1 OWNER_APPROVED. 2026-10-30 뵈뵈/에단 두 줄을 사용자 지정 문구로 수정한 뒤1년차 원고 승인. 게임 미반영. 1년차 기본 통본과 NPC13명 교체 대사, 1~5년차 구성안을 작성했다. 연차2~5 완성 통본·조건별 추억 대사·충돌 변형은 아직 작성하지 않았다.\n</callout>\n\n'''
body+='근거: <mention url="https://app.notion.com/p/4095072731a78193b94afc41cc43f465" />\n\n'
for n in names:
    body+='## '+n+'\n\n```text\n'+texts[n].rstrip()+'\n```\n\n'
(root/'notion_body.txt').write_text(body,encoding='utf-8')
manifest={'status':'Y1_OWNER_APPROVED_NOT_IMPLEMENTED','scope':'Y1 base scene + 13 NPC inserts + Y1-Y5 outlines','npcCount':len(npcs),'sha256':{n:hashlib.sha256((root/n).read_bytes()).hexdigest() for n in names}}
(root/'manifest.json').write_text(json.dumps(manifest,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({'npcCount':len(npcs),'files':names,'reviewBytes':(root/'review.html').stat().st_size},ensure_ascii=False))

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
