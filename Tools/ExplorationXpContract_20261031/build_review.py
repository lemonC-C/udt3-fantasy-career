"""Build a local, review-only exploration reward proposal from completed evidence.

Does not edit Assets, saves, builds, or hosted content. The browser calculator is
an arithmetic illustration, never an execution of the Unity game.
"""
from pathlib import Path
import hashlib
import html
import json

ROOT=Path('D:/unity/project/UDT3/UDT3')
OUT=Path('D:/unity/project/UDT3/Review/exploration_xp_contract_20261031')
def read(name): return json.loads((OUT/name).read_text(encoding='utf-8-sig'))
def write(name,data): (OUT/name).write_text(json.dumps(data,ensure_ascii=False,indent=2)+'\n',encoding='utf-8',newline='\n')
def sha(p): return hashlib.sha256(p.read_bytes()).hexdigest()

def main():
    actual=read('actual-api-probe.json'); independent=read('independent_comparison.json')
    assert actual['status']=='PASS' and len(actual['routes'])==22
    assert all(c['roundTrip'] and c['lifeRestored'] and c['valid'] for c in actual['routes'])
    assert all(c['lifeRestored'] for c in actual['settlementCrosschecks'])
    assert independent['productionChanged'] is False
    previous=read('source_manifest_before.json')
    changed=[r['path'] for r in previous['files'] if sha(ROOT/r['path'])!=r['sha256']]
    assert not changed, changed
    write('source_manifest_after.json',{'status':'UNCHANGED','baselineCommit':previous['baselineCommit'],
        'comparedFiles':len(previous['files']),'changed':changed,'files':previous['files']})
    proposal={
      'status':'REVIEW_NOT_APPROVED_NOT_APPLIED','date':'2026-10-31','sourceSaveVersion':25,
      'candidateName':'A1 successful whole-step capacity','appliesTo':'New manual-map outings only after a future approval and implementation',
      'formula':{'executionSum':'S = frozen sum of the three Execution stats, integer30..300',
        'tilesPerDay':'T=(510+3*S)/10','capacity':'floor(H*(510+3*S)/240)',
        'xp':'min(24,floor(24*MovedTiles/capacity))','totalHours':[72,96],
        'integerArithmetic':True,'cap':24,'quantization':'Integer achievable whole-step capacity, not exactly floor(24*walkingHours/H)'},
      'allocation':independent['current']['fullVector'],
      'partialAllocation':'Existing largest-remainder proportional allocation, conserving total XP',
      'counted':['Successful outdoor movement, including revisits, pathfinding, return and map transitions'],
      'notDirectXp':['Rest','Encounter and combat entry time','Escape time','Blocked movement','Terminal clock padding'],
      'materials':'Existing first-visit material/quest inventory and occurrence receipts unchanged; no new kill/drop XP or Gold',
      'resources':{'energy':38,'fatigue':12,'earlyReturnOrFaint':'Full committed resource cost; keep earned movement XP and secured materials'},
      'limits':['Active patrol still earns XP and incurs real cost/risk; this does not eliminate all intentional repetition',
        'Maximum24 XP per slot exceeds training16, while XP/energy is lower; no universal dominance claim',
        'Synthetic fixture stats and a pinned RunSeed0 are not a player-average forecast',
        'No physical UI play or full host unlock test in this audit; no new build or public deployment'],
      'migrationProposal':{'saveVersionCandidate':26,'mapSchemaRemains':4,
        'oldPolicy':0,'newPolicy':1,'legacyActiveAndSettled':'Keep the old time-based result for all existing active/settled outings, including automatic schema3',
        'receiptInputs':['policy identity/version/hash','movedTiles','frozen execution','totalHours','awardedXp','existing run/half/slot'],
        'crosscheck':'For new policy1 records, bind latest Progress to matching Outcome at settlement and both save boundaries; rederive historical policy1 outcomes from frozen causes. Old policy0 completed outcomes retain existing ledger validation and are never required to invent missing causes.',
        'coreContract':'Retain feature introduction25 and existing positive Core receipts. Accept25..Current where appropriate; do not shift feature thresholds to26'},
      'nextSteps':['Approve or revise XP policy','Implement policy and backward-compatible saved reward causes','Verify legacy/current saves, atomic settlement and actual result UI','Then review C05-C18 XP and long-term growth/economy'],
      'productionChanged':False,'publicDemoUpdated':False,'seasonalEventsHold':True,
      'evidence':{'actual-api-probe.json':sha(OUT/'actual-api-probe.json'),'independent_comparison.json':sha(OUT/'independent_comparison.json')}
    }
    write('proposal.json',proposal)
    data=json.dumps({'actual':actual,'independent':{'assertions':independent['assertions'],
        'boundaryVerification':{k:v for k,v in independent['boundaryVerification'].items() if k!='rows'},
        'conditionalTraces':independent['conditionalTraces']},'proposal':proposal},ensure_ascii=False).replace('</','<\\/')
    template=r'''<!doctype html>
<html lang="ko"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
<title>탐방 XP · 보상 계약 검토</title>
<style>
:root{--navy:#192a51;--blue:#1098f7;--ink:#182033;--muted:#59677a;--line:#dce5ef;--paper:#fff;--bg:#f2f6fa}
*{box-sizing:border-box}body{margin:0;background:var(--bg);color:var(--ink);font:16px/1.65 system-ui,'Malgun Gothic',sans-serif}
main{max-width:1120px;margin:auto;padding:44px 24px 64px}h1{font-size:36px;line-height:1.25;margin:15px 0}h2{font-size:24px;margin:0 0 18px}h3{font-size:17px;margin:0 0 8px}p{margin:9px 0}section{background:var(--paper);border:1px solid var(--line);border-radius:18px;padding:28px;margin-top:22px}a{color:#0873b4}button,select,input{font:inherit}button,select{border:1px solid var(--line);border-radius:10px;background:white;color:var(--navy);padding:9px 13px}button{cursor:pointer}button:hover{background:var(--blue);color:white}.tag{display:inline-block;font-size:13px;font-weight:700;border-radius:20px;padding:5px 12px;background:#e1f2ff;color:var(--navy)}.tag.review{background:#fff0ce}.lead{font-size:20px;max-width:820px}.subtle{color:var(--muted);font-size:14px}.grid{display:grid;grid-template-columns:1fr 1fr;gap:16px}.tile{border:1px solid var(--line);border-radius:12px;padding:20px}.tile strong{font-size:30px;color:var(--navy)}.tile.blue{background:#eaf6ff}.callout{padding:14px 18px;border-left:4px solid var(--blue);background:#edf8ff;margin-top:16px;border-radius:0 10px 10px 0}table{border-collapse:collapse;width:100%;font-size:14px}th,td{text-align:left;padding:12px;border-bottom:1px solid var(--line);vertical-align:top}th{color:var(--navy);background:#f5f8fc;white-space:nowrap}.scroll{overflow:auto}.num{text-align:right;font-variant-numeric:tabular-nums}.controls{display:flex;align-items:end;gap:18px;flex-wrap:wrap;margin:10px 0 22px}label{display:flex;flex-direction:column;gap:7px;color:var(--muted);font-size:14px}input[type=range]{width:100%;accent-color:var(--blue)}.wide{flex:1;min-width:220px}.metric{font-size:32px;font-weight:800;color:var(--navy)}.bar{height:12px;border-radius:8px;background:#e8edf3;overflow:hidden}.fill{height:100%;background:var(--blue)}.stats{display:flex;gap:10px;flex-wrap:wrap;margin-top:16px}.stats span{padding:6px 11px;border-radius:8px;background:#f0f5fb;color:var(--navy)}code{white-space:normal;word-break:break-word;background:#f1f4f8;padding:2px 5px;border-radius:4px;font-size:13px}summary{cursor:pointer;color:var(--navy);font-weight:700}details{margin-top:18px}ul,ol{padding-left:22px}.footer{margin-top:28px;color:var(--muted);font-size:13px}.pill{white-space:nowrap;color:#0873b4;font-weight:700}
@media(max-width:680px){main{padding:25px 14px}h1{font-size:29px}h2{font-size:22px}section{padding:20px 17px}.grid{grid-template-columns:1fr}.lead{font-size:18px}th,td{padding:10px 8px}select{max-width:100%}}
</style>
<main>
<span class="tag review">검토안 · 게임 미적용</span> <span class="tag">2026.10.31 · 탐방 XP</span>
<h1>탐방은 움직인 만큼 성장하도록</h1>
<p class="lead">최대 <b>24XP</b>는 유지하고, 실제로 걸은 이동량으로 지급하는 안을 권장합니다. 휴식만 반복하는 보상은 없애고, 정상적인 왕복과 귀환은 그대로 인정합니다.</p>
<p class="subtle">승인된 코어 XP·기력·피로 적용본은 유지합니다. 이번 산출물은 설계·검산이며 새 알파나 공개 데모에 적용하지 않았습니다.</p>
<section>
<h2>먼저 확인한 문제</h2>
<div class="grid"><div class="tile"><h3>현재 실제 동작</h3><strong>제자리 휴식 → 24XP</strong><p>6시간 휴식을 3일 탐방에서 12회, 4일 탐방에서 16회 반복하면 이동·조우·획득이 없어도 최대 XP를 받습니다.</p></div><div class="tile blue"><h3>추천 후보 A1</h3><strong>제자리 휴식 → 0XP</strong><p>실제로 성공한 이동 수만 누적합니다. 휴식은 여유 회복, 발견은 재료 확보라는 각자의 역할을 가집니다.</p></div></div>
<p class="subtle">위 현재 동작은 격리된 Unity의 실제 이동·휴식·정산 API로 재현했습니다. 추천 수치는 저장된 실제 행동에 대입한 후보 계산이며, 아직 게임 지급식이 아닙니다.</p>
</section>
<section>
<h2>보상 역할을 이렇게 나눕니다</h2>
<div class="scroll"><table id="actions"><thead><tr><th>행동</th><th>추천 XP</th><th>보상·비용</th></tr></thead><tbody>
<tr><td>새로운 길·돌아오는 길 걷기</td><td>실제 성공한 이동 인정</td><td>통행 가능한 왕복·길찾기·맵 이동도 같은 기준</td></tr>
<tr><td>휴식</td><td>직접 XP 0</td><td>6시간을 쓰고 여유 회복</td></tr>
<tr><td>발견</td><td>추가 XP 없음</td><td>기존 재료·의뢰 물품을 획득. 같은 칸 재방문으로 재추첨하지 않음</td></tr>
<tr><td>전투·도주</td><td>진입·도주 시간으로 XP가 늘지 않음</td><td>기존 여유·시간·위험 유지. 별도 처치 XP·골드 신설 없음</td></tr>
<tr><td>조기 귀환·기절</td><td>그때까지 번 이동 XP 유지</td><td>확보한 물품 유지. 활동 비용 기력38·피로+12 유지</td></tr>
<tr><td>막힌 방향 입력·마지막 남은 시간 채움</td><td>직접 XP 0</td><td>실제 이동 수가 늘지 않은 경우</td></tr>
</tbody></table></div>
<div class="callout">능력치 분배는 기존 <b>체력4 · 관찰12 · 예측8</b>의 비율을 유지합니다. 일부 XP만 받으면 기존 정수 배분 규칙으로 합계가 정확히 맞도록 나눕니다.</div>
</section>
<section id="calculator">
<h2>이동량에 따른 XP를 직접 비교</h2>
<p class="subtle">이 계산기는 실제 길·조우·여유를 시뮬레이션하지 않습니다. 선택한 속도에서 시간 안에 완성 가능한 이동 수와 XP만 계산합니다.</p>
<div class="controls"><label>탐방 기간<select id="hours"><option value="72">3일 · 72시간</option><option value="96">4일 · 96시간</option></select></label><label>실행 소속 세 능력치의 합<select id="sum"><option value="30">30 · 평균10</option><option value="75">75 · 평균25</option><option value="150">150 · 평균50</option><option value="300">300 · 평균100 (산술 경계)</option></select></label><label class="wide">성공한 이동 <span id="moveLabel"></span><input id="moves" type="range" min="0" max="180" value="0"></label></div>
<div class="grid"><div class="tile"><h3>추천 지급량</h3><div id="xp" class="metric" aria-live="polite"></div><div class="bar"><div id="xpFill" class="fill"></div></div><div id="allocation" class="stats"></div></div><div class="tile"><h3>계산 근거</h3><p id="capacity"></p><p id="walkTime"></p><p id="exactTime" class="subtle"></p></div></div>
<p><button id="zero">제자리 휴식</button> <button id="half">최대 이동량의 절반</button> <button id="full">이동만 가득 채운 산술 상한</button> <button id="export">검토안 JSON 받기</button></p>
<details><summary>마지막 한 칸의 반올림 문제를 피하는 방법</summary><p>실행 평균25·3일은 이론상 220.5칸을 걸을 시간이지만, 게임에서 완성할 수 있는 것은 220칸입니다. 이동 시간 비율을 그대로 내림하면 최대한 걸어도 23XP에 멈춥니다. 가능한 온칸 수인 220칸을 분모로 두면 최대 24XP가 됩니다. 남은 0.163시간 자체에 보상을 주는 계산은 아닙니다.</p><p><code>S = 진입 당시 실행 소속 3능력치 합</code><br><code>최대 이동 수 = floor(H × (510 + 3S) / 240)</code><br><code>XP = min(24, floor(24 × 성공 이동 수 / 최대 이동 수))</code></p></details>
</section>
<section>
<h2>현재 엔진의 실제 행동에 대입한 비교</h2>
<p class="subtle">RunSeed0·서쪽 초장의 통제 경로입니다. ‘기본10’ 등은 모든 능력치를 같은 수치로 고정한 시험 조건이며, 일반 플레이어의 평균 보상이나 확률을 예측한 표가 아닙니다.</p>
<div class="scroll"><table id="actual"><thead><tr><th>통제 경로</th><th>기간</th><th>이동</th><th>휴식</th><th>조우</th><th>현재 XP</th><th>추천 XP</th></tr></thead><tbody></tbody></table></div>
<div class="callout">조기 귀환과 실제 기절 경로도 확인했습니다. 추천안은 이미 수행한 이동을 남깁니다. <b>기절 보상 몰수나 귀환길 반감 규칙을 추가하지 않습니다.</b></div>
<details><summary>계산 조건과 실제 검수의 차이</summary><p>22경로는 실제 Unity 도메인 명령과 현재 지급·저장·복구를 실행했습니다. 후보 XP는 그 결과의 이동량에 별도로 대입했습니다. 화면 클릭·페이드·자연 플레이·C01 필수 전투 해금은 이번 검수 범위가 아닙니다.</p><p>별도의 산술 검산은 542개 능력치 합/기간 경계와 190,961개 이동량을 대조했습니다. 120개 조건부 행동 예시는 실제 맵 경로나 무작위 전투 결과가 아닙니다. 능력치100 시험은 계산 상한용이며, 실제 엔진은 이미 상한에 도달한 능력치의 XP를 버립니다.</p></details>
</section>
<section>
<h2>다른 활동과의 비용 균형</h2>
<div class="scroll"><table id="costs"><thead><tr><th>활동</th><th>기력</th><th>기본 XP</th><th>피로</th><th>함께 얻거나 쓰는 것</th></tr></thead><tbody>
<tr><td>개인수련</td><td>22</td><td>16</td><td>+5</td><td>수련할 능력 선택</td></tr><tr><td>일하기</td><td>28</td><td>14</td><td>+6~10</td><td>임금·친밀도</td></tr><tr><td>배우기 · 확인한 기본 항목</td><td>30</td><td>40</td><td>+8</td><td>60G 비용·해금 조건</td></tr><tr><td>친구와 쉬기</td><td>12</td><td>12</td><td>−15</td><td>5G 비용·동행 활동</td></tr><tr><td>탐방</td><td>38</td><td>이동량에 따라 최대24</td><td>+12</td><td>재료·의뢰 진행, 조우·기절 위험</td></tr>
</tbody></table></div>
<p>탐방의 최대 XP/기력은 <b>0.632</b>, 개인수련은 <b>0.727</b>입니다. 다만 한 슬롯 총량은 탐방이 더 크므로, 어느 활동이 무조건 유리하다고 단정하지 않습니다.</p><p>양호 기력100에서 <b>탐방38 + 일28 + 수련22 + 친구12 = 100</b>입니다. 피곤 기력80에서는 이 조합이 불가능하고, 수련을 혼자 쉬기로 바꾸면 78이 됩니다. 탐방을 넣는 비용은 이미 분명합니다.</p>
<p class="subtle">생일·추가 임금·상위 수업 등의 특수 조건은 위 기본 비교에서 제외했습니다. 재료의 골드 환산가와 전투 승률도 임의로 가정하지 않았습니다.</p>
</section>
<section>
<h2>비교한 대안과 남는 한계</h2>
<div class="scroll"><table><thead><tr><th>대안</th><th>장점</th><th>이번 판단</th></tr></thead><tbody>
<tr><td>A1 · 성공한 이동량</td><td>제자리 휴식 보상 제거, 기존 저장의 이동 수 활용</td><td><span class="pill">추천</span> · 정상 왕복을 인정</td></tr><tr><td>B1 · 이동 + 전투·도주 시간</td><td>조우로 빼앗긴 시간도 인정</td><td>전투·도주로도 성장량이 늘어 전투 비중을 높일 수 있음</td></tr><tr><td>C1 · 재방문 이동은 절반</td><td>두 칸 반복 이동 보상 축소</td><td>정상 귀환·길찾기도 감소, 추가 설명·저장 근거 필요</td></tr>
</tbody></table></div>
<p>추천안에서도 <b>직접 계속 왕복하면 XP를 받습니다.</b> 활동 비용·시간·조우 위험을 부담하며, 같은 칸의 물품은 다시 뽑지 않습니다. 이 단계에서는 정상적인 길찾기까지 벌주지 않는 쪽을 권합니다.</p>
</section>
<section>
<h2>적용 단계에서 지킬 조건</h2>
<ol><li>기존 진행 중·완료 탐방은 예전 시간식으로 마무리하고, 새로 시작하는 수동 탐방에만 새 정책을 적용합니다.</li><li>새 정책의 이동량·진입 능력·기간·정책을 보상 기록에 남겨, 다음 탐방을 시작한 뒤에도 그 지급을 재검증합니다. 기존 완료 기록에 없는 이동 원인을 새로 요구하지 않습니다.</li><li>새 정책의 정산과 저장 양쪽에서 탐방 원인과 지급량을 교차 확인하고, 중복 지급을 막습니다.</li><li>저장 형식을 올리더라도 Save25 코어 보상 기록과 생일·기력·피로 규칙을 보존합니다.</li><li>기존 저장·조기귀환·기절·중간 재개와 결과 화면을 검수한 뒤 새 내부 알파를 만듭니다.</li></ol>
<p class="subtle">현재 공개 UI는 상태에서 계산한 XP를 정산으로 전달합니다. 합성 API 점검에서는 그 값과 다른 0/12/24를 전달해도 저장·복구가 통과했습니다. 실제 UI 문제나 플레이어 변조를 시연한 것이 아니라, 다음 정책에 원인 교차검증을 함께 넣어야 한다는 근거입니다.</p>
<details><summary>증거 파일과 상세 계약</summary><ul><li><a href="actual-api-probe.json">현재 엔진의 실제 이동·정산·저장 점검</a></li><li><a href="independent_comparison.json">독립 산술과 조건부 행동 120건</a></li><li><a href="independent_actual_comparison.json">실제 실행 결과의 독립 대조</a></li><li><a href="minimal-contract-notes.txt">저장·정산·코어 호환 상세 계약</a></li><li><a href="source_manifest_after.json">생산 574파일 변경 없음 확인</a></li><li><a href="proposal.json">미승인 추천안 원문</a></li></ul></details>
</section>
<p class="footer">다음 순서: 탐방 보상 정책 확정 → 지급·저장·결과 연결 → C05~C18 배분 → 장기 성장·경제 검산.<br>계절 사건은 HOLD. 이 문서만으로 제작률이나 5년 밸런스 완료를 선언하지 않습니다.</p>
</main>
<script id="evidence" type="application/json">__DATA__</script>
<script>
const DATA=JSON.parse(document.getElementById('evidence').textContent);
const $=id=>document.getElementById(id);
function allocation(xp){const weights=[4,12,8],values=weights.map(w=>Math.floor(w*xp/24));let n=xp-values.reduce((a,b)=>a+b,0);let order=[0,1,2].sort((a,b)=>(weights[b]*xp%24)-(weights[a]*xp%24)||a-b);for(let k=0;k<n;k++)values[order[k]]++;return values}
function update(reset=false){let h=+$('hours').value,s=+$('sum').value,t=(510+3*s)/10,cap=Math.floor(h*(510+3*s)/240);$('moves').max=cap;if(reset)$('moves').value=0;let m=Math.min(cap,+$('moves').value),xp=Math.min(24,Math.floor(24*m/cap));$('moveLabel').textContent=`${m} / ${cap}칸`;$('xp').textContent=`${xp} / 24 XP`;$('xpFill').style.width=(xp/24*100)+'%';$('allocation').innerHTML=allocation(xp).map((n,i)=>`<span>${['체력','관찰','예측'][i]} +${n}</span>`).join('');$('capacity').textContent=`하루 ${t.toFixed(1)}칸 · 시간만으로 가능한 온칸 수 ${cap}칸`;$('walkTime').textContent=`실제 걷기 ${(m*24/t).toFixed(3)}시간 / 전체 ${h}시간`;$('exactTime').textContent=`비교용 정확한 걷기 시간 비율 내림: ${Math.min(24,Math.floor(24*(m*24/t)/h+1e-9))}XP. 추천안은 온칸 수를 기준으로 계산합니다.`}
$('hours').onchange=()=>update(true);$('sum').onchange=()=>update(true);$('moves').oninput=()=>update();$('zero').onclick=()=>{$('moves').value=0;update()};$('half').onclick=()=>{$('moves').value=Math.floor(+$('moves').max/2);update()};$('full').onclick=()=>{$('moves').value=$('moves').max;update()};
$('export').onclick=()=>{const a=document.createElement('a');a.href=URL.createObjectURL(new Blob([JSON.stringify(DATA.proposal,null,2)],{type:'application/json'}));a.download='exploration-xp-proposal-review.json';a.click();setTimeout(()=>URL.revokeObjectURL(a.href),1000)};
let rows=[...DATA.actual.camping.map(c=>({title:'제자리 휴식',h:c.totalHours,m:c.movedTiles,c:c.camps,e:c.encounters,old:c.finalXp,xp:0}))];
for(const c of DATA.actual.routes){if(c.name.startsWith('late-')||c.initialStat===100)continue;let name=c.name.startsWith('patrol')?'두 칸 왕복':c.name.startsWith('frontier')?'새 길 우선':c.name.startsWith('early')?'출구로 조기귀환':'잘못된 대응 후 기절';rows.push({title:`${name} · 기본${c.initialStat}`,h:c.totalHours,m:c.moved,c:c.camps,e:c.encounters,old:c.currentXp,xp:c.normalizedMovementXp})}
$('actual').tBodies[0].innerHTML=rows.map(c=>`<tr><td>${c.title}</td><td>${c.h/24}일</td><td>${c.m}칸</td><td>${c.c}회</td><td>${c.e}회</td><td>${c.old}</td><td><b>${c.xp}</b></td></tr>`).join('');update();
</script></html>'''
    (OUT/'review.html').write_text(template.replace('__DATA__',data),encoding='utf-8',newline='\n')
    print(json.dumps({'status':'REVIEW_NOT_APPROVED_NOT_APPLIED','actualChecks':actual['checks'],
        'actualRoutes':len(actual['routes']),'independentArithmeticChecks':independent['assertions'],
        'productionFilesUnchanged':len(previous['files']),'review':str(OUT/'review.html')},ensure_ascii=False))

if __name__=='__main__':main()
