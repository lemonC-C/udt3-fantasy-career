"""Build a local, self-contained review artifact. Does not modify game data."""
from pathlib import Path
import json

BASE = Path(__file__).resolve().parent
inputs = json.loads((BASE / 'npc_balance_inputs.json').read_text(encoding='utf-8'))
evidence = json.loads((BASE / 'npc_sources/npc_evidence_summary.json').read_text(encoding='utf-8'))
by_key = {n['key']: n for n in evidence['npcs']}
for npc in inputs['adults']:
    npc['source_url'] = by_key[npc['evidence_key']]['evidence_url']
    npc['source_facts'] = by_key[npc['evidence_key']]['facts']
payload = json.dumps(inputs, ensure_ascii=False).replace('</', '<\\/')
page = r'''<!doctype html>
<html lang="ko"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1">
<title>새봄 대축제 NPC 능력치 검토 · 2026-10-20</title>
<style>
:root{--bg:#f5f1e8;--paper:#fffdf7;--ink:#282f2b;--muted:#65716b;--line:#d8ded3;--green:#32664f;--amber:#80541e}
*{box-sizing:border-box}body{margin:0;background:var(--bg);color:var(--ink);font:15px/1.65 system-ui,'Malgun Gothic',sans-serif}
main{max-width:1280px;margin:auto;padding:24px}h1{font-size:28px;margin:0 0 8px}h2{font-size:20px;margin:0 0 12px}h3{margin:0 0 10px;font-size:17px}
p{margin:9px 0}.sub,small{color:var(--muted)}.panel{background:var(--paper);border:1px solid var(--line);padding:20px;border-radius:14px;margin:16px 0}.note{background:#fff4d9;border-left:4px solid #bd9547;padding:12px 15px}.controls{display:grid;grid-template-columns:2fr 1fr 1.5fr 1fr;gap:14px}label{display:block;font-size:13px;color:var(--muted)}select{width:100%;padding:10px;border:1px solid var(--line);border-radius:7px;color:var(--ink);background:white;margin-top:5px}
.cards{display:grid;grid-template-columns:repeat(3,1fr);gap:14px}.card{border:1px solid var(--line);border-radius:10px;padding:16px}.big{font-size:26px;color:var(--green);font-weight:700}.scroll{overflow:auto}table{border-collapse:collapse;width:100%;font-size:13px;white-space:nowrap}th,td{text-align:left;padding:9px 10px;border-bottom:1px solid var(--line)}th{color:var(--muted);font-weight:600}.player{background:#e5f0df;font-weight:700}.excluded{color:var(--muted)}a{color:var(--green)}.bar{height:8px;background:#e8e8de;border-radius:5px;overflow:hidden;margin:4px 0}.bar>i{display:block;height:100%;background:#658d70}.legend{font-size:12px;color:var(--muted)}.tag{font-size:11px;color:var(--amber)}details{margin-top:12px}summary{cursor:pointer}.sources li{margin:6px 0}
@media(max-width:850px){main{padding:14px}.controls,.cards{grid-template-columns:1fr}.panel{padding:15px}h1{font-size:23px}}
</style></head><body><main>
<h1>새봄 대축제 · NPC 능력치 검토</h1>
<p class="sub">2026-10-20 · 현재 노션 인물 설정 + 첨부 성장곡선 대조 · 모든 NPC 숫자는 새 밸런스 제안</p>
<div class="note">아래 지수는 대회 난도를 비교하기 위한 임시 모형입니다. 장작 개수·물고기 마릿수·실제 심사 점수나 승률을 뜻하지 않습니다. 무예 승패와 종합우승은 산출하지 않습니다.</div>
<section class="panel"><h2>비교 조건</h2><div class="controls">
<label>플레이어 XP 배분<select id="profile"></select></label>
<label>축제 연차<select id="year"><option value="1">첫 번째 축제</option><option value="2">두 번째 축제</option><option value="3">세 번째 축제</option><option value="4">네 번째 축제</option><option value="5" selected>다섯 번째 축제</option></select></label>
<label>참가층 비교<select id="roster"><option value="full">적격 성인 전원 + 친구 3명</option><option value="selected">성인 2명 + 친구 3명 편성 실험</option></select></label>
<label>비교식<select id="model"><option value="proxy">장작·낚시 기하평균</option><option value="arithmetic">세 종목 모두 산술평균</option></select></label>
</div><p id="condition" class="legend"></p><p id="rosterWarning" class="note" hidden></p></section>
<section class="panel"><h2>해당 시점의 플레이어</h2><div id="playerStats" class="scroll"></div><p id="budget" class="legend"></p></section>
<section class="panel"><h2>세 생활 대회의 모형 순위</h2><div id="leaderboards" class="cards"></div><p class="legend">동일한 비교값은 공동 순위입니다. 반올림해 표시한 지수가 같아도 원래 비교값에 차이가 있을 수 있습니다. 음악회 점수는 세 항목 동일 비중을 가정합니다.</p></section>
<section class="panel"><h2>5회 축제에서의 성장과 순위</h2><div id="timeline" class="scroll"></div><p class="legend">첫해 3월 시작, 매년 4월 중간을 12·108·204·300·396활동으로 가정합니다. 활동별 실제 순서를 검증한 실행 경로가 아닙니다. 음악회 성장은 통솔 XP 공급 보완을 전제로 합니다.</p></section>
<section class="panel"><h2>NPC 13명 · 제안 수치</h2><div id="npcTable" class="scroll"></div><p class="legend">성인 기본 수치는 5회 동안 고정하는 비교안입니다. 근거가 적은 영역의 낮은 숫자는 설정상 무능을 확정한 것이 아닙니다. 축제 경쟁자 수치만 낮추기보다 참가층과 역할을 함께 정해야 합니다.</p></section>
<section class="panel"><h2>인물 설정 근거</h2><div id="evidence"></div></section>
<section class="panel"><h2>계산에서 남겨둔 조건</h2>
<ul><li>연 725XP는 첨부의 96활동 생활 프리셋이며 강제 비율이나 실측 평균이 아닙니다.</li>
<li>첨부의 후보 성장식은 노션 최신 정본에서 같은 식으로 확정되었습니다. 개인수련은 주4 + 보조2 + 보조2, 총8XP입니다.</li>
<li>현재 반복 생활 활동에 통솔 XP 공급이 없습니다. 연결 집중 경로는 공급을 보완한 뒤 실제 활동·비용·해금으로 다시 검증해야 합니다.</li>
<li>후람의 장작 참가 제외, 에단의 낚시 참가 제외, 음악 심사위원 로다·이드로·바룩의 음악 참가 제외는 운영 제안입니다.</li>
<li>성인 2명 편성은 접근성을 비교하는 실험입니다. 전원 출전 결과가 아니며, 종합우승의 출전 기회 형평성을 검증하지 않았습니다.</li>
<li>친구 3명의 성장 수치·출전은 제안입니다. 노션에 정해진 능력치로 표현하지 않습니다.</li>
<li>현재 전투의 적 기력은 플레이어 평정을 기준으로 생성되며, NPC 9스탯 연결과 토너먼트 승패 규칙은 아직 없습니다. 아래 전투축·평정은 환산 참고값입니다.</li></ul>
<ul class="sources"><li><a href="https://app.notion.com/p/3d65072731a7815db452e26b753858d7">현재 성장곡선·경제 기준</a></li><li><a href="https://app.notion.com/p/3d65072731a781d2bc19fb92bca46462">능력치·개인수련 4·2·2</a></li><li><a href="https://app.notion.com/p/3d65072731a7814cb91dcfa2dcac9a8a">NPC 주2·보조2 생활 커버리지 기준안</a></li><li><a href="https://app.notion.com/p/3d65072731a7810fb5bde8abc58cb8b2">세 친구 성장 서사</a></li></ul>
</section></main><script>
const DATA=__DATA__;
const $=id=>document.getElementById(id), KEYS=['wood','fishing','music'],NAMES={wood:'장작패기',fishing:'낚시',music:'음악회'};
const escape=s=>String(s).replace(/[&<>"']/g,c=>({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[c]));
function stat(xp){let s=10;while(s<100){const c=8+Math.floor((s-10)/2);if(xp+1e-8<c)break;xp-=c;s++;}return s;}
function cum(s){let x=0;for(let v=10;v<s;v++)x+=8+Math.floor((v-10)/2);return x;}
function player(p,year){const xp=DATA.annual_total_xp*DATA.festival_elapsed_slots[year-1]/96;return{name:'플레이어',kind:'player',stats:p.shares.map(w=>stat(xp*w)),xp};}
function friends(year){const years=DATA.festival_elapsed_slots[year-1]/96;return DATA.friends.map(f=>({...f,kind:'friend',stats:f.shares.map((w,i)=>stat(f.initial_xp[i]+f.annual_total_xp*years*w))}));}
function raw(s,key,model){const j=KEYS.indexOf(key)*3,a=s.slice(j,j+3);return key==='music'||model==='arithmetic'?a.reduce((x,y)=>x+y,0):a.reduce((x,y)=>x*y,1);}
function index(s,key,model){const x=raw(s,key,model);return key==='music'||model==='arithmetic'?x/3:Math.cbrt(x);}
function ranking(p,y,key,roster,model){const names=DATA.proposed_entry_pools.selected[key],adults=DATA.adults.filter(n=>!n.excluded_events.includes(key)&&(roster==='full'||names.includes(n.name)));const all=[...adults.map(n=>({...n,kind:'adult'})),...friends(y),player(p,y)];all.sort((a,b)=>raw(b.stats,key,model)-raw(a.stats,key,model)||a.name.localeCompare(b.name,'ko'));return all.map((n,i)=>({...n,rank:1+all.filter(a=>raw(a.stats,key,model)>raw(n.stats,key,model)).length,value:index(n.stats,key,model)}));}
function triplets(s){return [s.slice(0,3).join(' · '),s.slice(3,6).join(' · '),s.slice(6,9).join(' · ')];}
function combat(s){return [0,3,6].map(i=>Math.floor(s.slice(i,i+3).reduce((a,b)=>a+b,0)/30+0.5));}
function render(){const p=DATA.player_profiles.find(x=>x.key===$('profile').value),y=+$('year').value,roster=$('roster').value,model=$('model').value,pl=player(p,y);const head='<tr><th>대상</th><th>체력 · 기민 · 재주</th><th>지식 · 관찰 · 예측</th><th>공감 · 통솔 · 창의</th><th>전투 실행 · 통찰 · 연결</th><th>평정 참고</th></tr>';
$('condition').textContent=`${y}회 축제 · 누적 ${DATA.festival_elapsed_slots[y-1]}활동 · 능력 XP ${pl.xp.toFixed(1)} · 성인 수치는 고정 · ${model==='proxy'?'장작·낚시 기하평균 / 음악 산술평균':'세 종목 산술평균'} 비교`;
$('rosterWarning').hidden=roster!=='selected';$('rosterWarning').textContent='이 편성에서는 강한 성인 일부가 참가하지 않습니다. 초중반 접근성의 비교 실험이며 확정 출전명단이나 공정한 종합우승안이 아닙니다.';
$('playerStats').innerHTML='<table>'+head+'<tr class="player"><td>플레이어</td>'+triplets(pl.stats).map(x=>'<td>'+x+'</td>').join('')+'<td>'+combat(pl.stats).join(' · ')+'</td><td>'+Math.floor(pl.stats.reduce((a,b)=>a+b,0)/9)+'</td></tr></table>';
$('budget').textContent=`각 능력 도달에 사용한 XP ${pl.stats.map(cum).reduce((a,b)=>a+b,0)} / 배분한 XP ${pl.xp.toFixed(1)}. 차이는 다음 +1을 향한 잔여 XP입니다.`;
$('leaderboards').innerHTML=KEYS.map(key=>{const r=ranking(p,y,key,roster,model),me=r.find(n=>n.kind==='player');return '<div class="card"><h3>'+NAMES[key]+'</h3><div class="big">'+me.rank+'위 <small>/ '+r.length+'명</small></div><p class="legend">플레이어 비교지수 '+me.value.toFixed(2)+'</p><table><tr><th>순위</th><th>참가자</th><th>지수</th></tr>'+r.map(n=>'<tr class="'+(n.kind==='player'?'player':'')+'"><td>'+n.rank+'</td><td>'+escape(n.name)+'</td><td>'+n.value.toFixed(2)+'</td></tr>').join('')+'</table></div>';}).join('');
$('timeline').innerHTML='<table><tr><th>축제</th><th>전체 XP</th><th>실행 3능력</th><th>통찰 3능력</th><th>연결 3능력</th><th>장작 순위</th><th>낚시 순위</th><th>음악 순위</th></tr>'+[1,2,3,4,5].map(yr=>{const q=player(p,yr);return '<tr class="'+(yr===y?'player':'')+'"><td>'+yr+'회</td><td>'+q.xp.toFixed(1)+'</td>'+triplets(q.stats).map(x=>'<td>'+x+'</td>').join('')+KEYS.map(k=>'<td>'+ranking(p,yr,k,roster,model).find(n=>n.kind==='player').rank+'위</td>').join('')+'</tr>';}).join('')+'</table>';
$('npcTable').innerHTML='<table>'+head.replace('<th>대상</th>','<th>NPC</th>')+DATA.adults.map(n=>'<tr><td><a href="'+n.source_url+'">'+escape(n.name)+'</a> <small>'+escape(n.job)+'</small></td>'+triplets(n.stats).map(x=>'<td>'+x+'</td>').join('')+'<td>'+combat(n.stats).join(' · ')+'</td><td>'+Math.floor(n.stats.reduce((a,b)=>a+b,0)/9)+'</td></tr>').join('')+'</table>';
}
$('profile').innerHTML=DATA.player_profiles.map(p=>'<option value="'+p.key+'"'+(p.key==='wood75'?' selected':'')+'>'+escape(p.label)+'</option>').join('');
$('evidence').innerHTML=DATA.adults.map(n=>'<details><summary>'+escape(n.name)+' · '+escape(n.basis)+'</summary><ul>'+n.source_facts.map(t=>'<li>'+escape(t)+'</li>').join('')+'</ul><a href="'+n.source_url+'">현재 Deep Bible 원문</a></details>').join('');
['profile','year','roster','model'].forEach(id=>$(id).addEventListener('change',render));render();
</script></body></html>'''
output = BASE / '새봄_대축제_NPC_능력치_검토.html'
output.write_text(page.replace('__DATA__', payload), encoding='utf-8')
print(json.dumps({'output': str(output), 'bytes': output.stat().st_size, 'npc_count': len(inputs['adults'])}, ensure_ascii=False))
