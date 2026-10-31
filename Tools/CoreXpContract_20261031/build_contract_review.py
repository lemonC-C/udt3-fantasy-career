from pathlib import Path
import csv,hashlib,json,shutil

ROOT=Path('D:/unity/project/UDT3/UDT3');HERE=Path(__file__).resolve().parent
OUT=Path('D:/unity/project/UDT3/Review/core_xp_contract_20261031');OUT.mkdir(exist_ok=True)
LABELS={'STAT_STAMINA':'체력','STAT_AGILITY':'기민','STAT_CRAFT':'재주','STAT_KNOWLEDGE':'지식','STAT_OBSERVATION':'관찰','STAT_INTUITION':'예측','STAT_EMPATHY':'공감','STAT_LEADERSHIP':'리더십','STAT_CREATIVITY':'창의'}
def load(path):return json.loads(path.read_text(encoding='utf-8-sig'))
def sha(path):return hashlib.sha256(path.read_bytes()).hexdigest()
def write(name,data):(OUT/name).write_text(json.dumps(data,ensure_ascii=False,indent=2)+'\n',encoding='utf-8',newline='\n')
def main():
    inventory=load(HERE/'branch-depth-inventory.json');vectors=load(HERE/'proposed-base-vectors.json')
    math=load(OUT/'independent_xp_calculations.json');probe=load(OUT/'core-external-xp-save-probe.json')
    assert probe['status']=='PASS' and math['assertions']>=145
    assert len(vectors['proposals'])==16
    source=load(Path('D:/unity/project/UDT3/Review/energy_balance_tuning_20261031/source_manifest.json'))
    applied=load(Path('D:/unity/project/UDT3/Review/energy_balance_apply_20261031/integration_receipt.json'))
    expected={x['path']:x['sha256'] for x in source['files']}
    expected.update({x['path']:x['after'] for x in applied['productionChanged']})
    assert all(sha(ROOT/p)==digest for p,digest in expected.items()),'Production changed during read-only review'
    proposals={(p['eventId'],p['branchId']):p for p in vectors['proposals']}
    rows=[];endingRows=[];checks=0
    for event in inventory['currentC01ToC04']:
        for branch in event['branches']:
            proposal=proposals[(event['eventId'],branch['branchId'])]
            base=proposal['baseVector'];assert len(base)==len({x['statId'] for x in base})==3
            assert sum(x['xp'] for x in base)==18 and all(x['statId'] in LABELS for x in base)
            checks+=3
            rows.append({'event':event['eventId'],'eventName':event['displayName'],'branch':branch['branchId'],'responsibility':branch['responsibilityText'],
                'depths':branch['availableEndingDepths'],'gates':branch['gates'],'source':event['source'],'version':event['contentVersion'],
                'methods':[o['text'] for s in branch['styleChoices'] for o in s['options']],
                'baseVector':base,'hasWeak':any(x['evidenceStrength']=='WEAK_REVIEW_REQUIRED' for x in base),
                'hasConditional':any(x['evidenceStrength'] in ['CONDITIONAL','WEAK_REVIEW_REQUIRED'] for x in base)})
            for ending in branch['endings']:
                depth=ending['actualEndingDepth'];bonus={'NONE':0,'BASIC':6,'DEEP':12}[depth]
                stat=ending['actualUsedStatId'];grants={x['statId']:x['xp'] for x in base}
                if bonus:assert stat in LABELS;grants[stat]=grants.get(stat,0)+bonus
                assert sum(grants.values())==18+bonus;checks+=1
                endingRows.append({'event':event['eventId'],'branch':branch['branchId'],'styleChoice':ending['styleChoiceId'],
                    'result':ending['resultStateId'],'depth':depth,'actualAbilityStat':stat,'proposedBase':18,'proposedDepthBonus':bonus,
                    'proposedTotal':18+bonus,'proposedGrants':grants,'currentXp':0,'approval':'REVIEW_NOT_APPROVED'})
    assert len(rows)==16 and len(endingRows)==48
    eventCaps=[max(r['proposedTotal'] for r in endingRows if r['event']==e['eventId']) for e in inventory['currentC01ToC04']]
    assert eventCaps==[30,30,24,24] and sum(eventCaps)==108;checks+=2
    weak=[{'event':r['event'],'branch':r['branch']} for r in rows if r['hasWeak']]
    frequencies={sid:sum(any(x['statId']==sid for x in r['baseVector']) for r in rows) for sid in LABELS}
    contract={'status':'REVIEW_NOT_APPROVED_NOT_APPLIED','firstYear':{'base':18,'basicTotal':24,'deepTotal':30,'demoCombatExtra':0,'baseOnlyTotal':72,'existingDepthStructuralCap':108},
        'baseAllocation':'Owner selected 3 relevant stats; x6 and per-role bindings remain review candidates',
        'baseAllocationDecision':{'approvedStatCount':3,'source':'Owner: 관련 능력치 3개에 분배 (추천)','amountsApproved':False,'perRoleBindingsApproved':False},
        'depthEvidence':'Final executed NONE/BASIC/DEEP only; no choice-click reward; DEEP12 replaces BASIC6',
        'grantTiming':'Atomic completion checkpoint after execution evidence; separate qualified combat settlement if ever approved',
        'dedupKey':['runId','eventId','component=CORE_COMPLETION'],
        'definitionVersion':'Stored immutable reward-definition/content/profile hashes, never a new payout identity',
        'saveDesign':'New explicit external-XP ledger and validation contract, likely schema25; not implemented',
        'legacyCompleted':'Preserve old completed events without retroactive reward or invented receipts',
        'jobAndStyle':'No XP for clicks; preserve current count observations; keep CORE origin apart from independent life evidence',
        'approvalRequired':['Reward amounts','Base-stat bindings including weak/conditional rows','Save migration and combat follow-up scope'],
        'runtimeImplementation':False,'publicDemoChanged':False,'seasonalHold':True}
    write('reward_contract_candidate.json',contract)
    write('first_year_ending_rewards.json',{'status':'REVIEW_NOT_APPROVED','endings':endingRows})
    with (OUT/'첫해_16역할_기본XP_검토.csv').open('w',encoding='utf-8-sig',newline='') as f:
        w=csv.writer(f,lineterminator='\n');w.writerow(['코어','역할ID','실제책임','가능종료','기본XP후보','약한근거포함','조건부근거포함'])
        for r in rows:w.writerow([r['event'],r['branch'],r['responsibility'],'/'.join(r['depths']),'+'.join(LABELS[x['statId']]+str(x['xp']) for x in r['baseVector']),r['hasWeak'],r['hasConditional']])
    with (OUT/'첫해_48종료_보상검토.csv').open('w',encoding='utf-8-sig',newline='') as f:
        w=csv.writer(f,lineterminator='\n');w.writerow(['코어','역할','방법ID','결과ID','실제종료깊이','현재XP','기본후보','깊이추가후보','총량후보','추가대상능력'])
        for r in endingRows:w.writerow([r['event'],r['branch'],r['styleChoice'],r['result'],r['depth'],0,18,r['proposedDepthBonus'],r['proposedTotal'],LABELS.get(r['actualAbilityStat'],'없음')])
    for name in ['branch-depth-inventory.json','branch-depth-inventory.txt','proposed-base-vectors.json','proposed-base-vectors.txt','CoreExternalXpSaveProbe.cs']:
        shutil.copy2(HERE/name,OUT/name)
    report='''코어 XP 보상 계약 검토 — 게임 미적용 / 2026-10-31
이전 XP v2의 종료 단계별 총량18/24/30을 현재 실제 분기에 대조했다.
1차=BASIC 수행 완료, 2차=DEEP 수행 완료이며 능력군 구분이 아니다.
직업/MBTI 클릭에는 XP가 없다. DEEP 추가12에는 BASIC 추가6이 포함되어 총30이다.

첫해 네 코어는 기본72, 모든 사건에서 가능한 1차까지96,
존재하는 심화까지 사건별 구조상 상한108(30+30+24+24)이다.
모든 사건에 DEEP30을 넣은120은 현재 구조에서 불가능하다.
실제18코어의 구조상 총량516/674/782는 분기별 기회 합계이며 한 회차에서
전부 달성한 플레이 검증이나 실제 유저 빈도가 아니다. 가짜 C19/C20은 없다.

코어 뒤 데모 첫 전투 추가XP0/Gold0은 기존 Owner LOCK을 유지한다.
이전 미승인 v2의 첫 전투+6은 채택하지 않는다. 미래 명시적 코어 소속 전투의
추가량·실행기록·승패별 정책은 별도이며 이번에 지급하지 않는다.

기본18은 역할의 실제 수행에 관련된3능력에6씩 나누는 검토 후보를 만들었다.
기존 승인 매핑을 추출한 것이 아니다. 같은 역할의 두 방식은 같은 기본 벡터다.
일부 세 번째 능력의 근거가 약해 검토 표시했다. 관찰14/16·기민0/16으로
전체 대안 목록이 치우쳐 있다. 이 빈도는 한 회차의 획득 분포가 아니지만,
배분표 승인 전에 검토할 사항이다. 분배를 맞추려고 원고에 없는 행동을 추가하지 않는다.
현재 표기의 예측/리더십은 기존 자료의 직감/통솔과 동일한 StatId다.

실제 격리 Unity 프로브에서 완료한 생활계획의 사용 능력에 XP1을 추가하니,
실제 성장 API와 JSON 저장은 성공했지만 생활 체크포인트 복구는 거절됐다.
미사용 능력 대조군은 복구됐다. 현재 외부XP0 게임이 깨진 것이 아니라,
새 보상을 연결하려면 현재 생활 원장 뒤의 외부XP 영수증을 함께 검증해야 한다는 증거다.
저장 검사를 끄거나 현재값을 덮어써서 맞추지 않는다. 별도 CORE 원장,
완료 기록과 보상의 단일 커밋, 중복/부분지급 차단, 새 저장 계약이 필요하다.
Save25는 설계 후보이며 이번에 저장 포맷을 바꾸지 않았다.

지급은 버튼 선택 시가 아니라 수행·최종 종료 깊이가 확정된 COMPLETE 체크포인트다.
같은 코어의 후속 판정을 XP로 스스로 해금하지 않는다. 보상 정의/프로필/배분은
정산 당시 동결하고 버전이 바뀌어도 이미 지급한 사건을 새 보상으로 재해석하지 않는다.
기존 완료 사건은 소급 지급하지 않고 과거 무보상 상태를 보존한다.
CORE 출처를 별도로 남겨 생활 독립 성향/직업 근거와 이중 집계되지 않도록 한다.

다음 구현 검수: 보상0/기본/1차/심화, 같은 COMPLETE 재호출, 저장 실패 롤백,
부분 원장 거절, 구저장 완료/진행중/신규, C01 직후 전투의 스탯·여유와 의도된 결과,
첫해 생활/임금/해금까지 코어 보상을 실제로 끼워 넣은 재계산.
현재 계산은 지급량 설계와 종료값 민감도이며 이 전체 구현 검수를 대신하지 않는다.

생산 소스·원고·Owner 저장·공개 데모를 변경하지 않았다. 계절 이벤트 HOLD 유지.
'''
    (OUT/'코어XP_계약_검토.txt').write_text(report,encoding='utf-8',newline='\n')
    payload=json.dumps({'rows':rows,'labels':LABELS,'years':math['yearBudgets'],'contracts':contract},ensure_ascii=False,separators=(',',':')).replace('</','<\\/')
    page='''<!doctype html><html lang="ko"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>코어 XP 보상 검토</title><style>*{box-sizing:border-box}body{margin:0;background:#f3f6fa;color:#27364c;font:15px/1.75 "Malgun Gothic",sans-serif}main{max-width:1180px;margin:auto;padding:30px 22px}h1,h2,h3,strong{color:#192a51}h1{font-size:29px}h2{font-size:21px;margin-top:0}.panel{padding:24px;border:1px solid #dce5ed;border-radius:15px;background:white;margin:20px 0}.badge,.notice{background:#fff2d5;color:#70511b;padding:8px 12px;border-radius:9px}.grid{display:grid;grid-template-columns:repeat(3,1fr);gap:14px}.kpi{background:#eef7ff;padding:16px;border-radius:10px}.kpi strong{display:block;font-size:29px}.muted{color:#65758b}select,button{font:inherit;padding:7px 12px;border:1px solid #b5c8db;border-radius:8px;background:white;color:#192a51;margin:5px}button{cursor:pointer}button:hover{background:#1098f7;color:white}table{border-collapse:collapse;width:100%;font-size:14px}th,td{padding:11px;border-bottom:1px solid #e0e8ef;text-align:left;vertical-align:top}th{background:#f2f6fa;white-space:nowrap}.scroll{overflow:auto}.bar{display:grid;grid-template-columns:70px 1fr 40px;align-items:center;gap:10px}.track{height:12px;background:#e7eff5;border-radius:6px;overflow:hidden}.fill{height:100%;background:#1098f7}.two{display:grid;grid-template-columns:1fr 1fr;gap:25px}p{margin:10px 0}a{color:#0877bd}.weak{color:#a86613}@media(max-width:720px){main{padding:17px 12px}.panel{padding:17px}.grid,.two{grid-template-columns:1fr}h1{font-size:25px}}</style>
<main><span class="badge">보상량·배분 검토 / 게임 미적용</span><h1>코어이벤트 XP를 어떻게 지급할까</h1><p>선택 횟수보다 실제로 마친 행동을 보상하고, 저장·재개에서도 한 번만 지급하는 구조를 준비합니다.</p>
<section class="panel"><div class="grid"><div class="kpi"><strong>18 / 24 / 30</strong>첫해 기본 / 1차 / 심화 총XP 후보</div><div class="kpi"><strong>72 → 최대108</strong>실제 첫해4코어 구조상 합계</div><div class="kpi"><strong>첫 전투 +0</strong>C01 뒤 별도 전투의 기존 확정 유지</div></div><p class="muted">현재 게임의 코어 직접 XP는0입니다. 108은 각 사건에서 가능한 최고 종료를 합친 값이며 한 회차의 공동 달성 검증은 아닙니다.</p></section>
<section class="panel"><h2>종료 단계에 따른 지급 후보</h2><div class="scroll"><table><thead><tr><th>실제 마무리</th><th>기본</th><th>종료 추가</th><th>총XP</th></tr></thead><tbody><tr><td>능력 추가 없이 정상 완료</td><td>18</td><td>0</td><td>18</td></tr><tr><td>1차 능력 수행 완료</td><td>18</td><td>6</td><td>24</td></tr><tr><td>심화 능력 수행 완료</td><td>18</td><td>12</td><td>30</td></tr></tbody></table></div><p>심화12에는 1차6이 포함됩니다. 직업·MBTI 클릭에는 XP가 없고, 실제 마지막 수행 깊이 하나로 정산합니다.</p><p class="notice">첫해16역할 중 능력 선택이 없는 역할이10개입니다. C01·C02의 일부 역할만 심화가 있고 C03·C04는 1차까지 있습니다. 없는 심화나 전투를 보상 때문에 만들지 않습니다.</p></section>
<section class="panel"><h2>첫해 역할별 배분을 비교해보기</h2><p>기본18은 관련3능력×6의 미승인 후보입니다. 근거가 약하거나 조건부인 배분은 따로 표시했습니다. 오른쪽에서 9능력 균등안도 비교할 수 있습니다.</p><div><label>코어 <select id="event"></select></label><label>책임 <select id="branch"></select></label><label>실제 종료 <select id="depth"></select></label><label>기본 분배 <select id="allocation"><option value="three">관련3능력×6 후보</option><option value="nine">9능력×2 비교</option></select></label></div><p id="responsibility"></p><p id="methods" class="muted"></p><div class="two"><div><h3>선택한 종료의 XP 후보</h3><div id="bars"></div><p id="total"></p></div><div><h3>기본 분배 근거</h3><div id="reasons"></div></div></div><p class="muted">능력치 ID는 그대로 사용합니다. 예측은 기존 자료의 직감, 리더십은 통솔과 같은 ID입니다. 위 그래프는 XP 배분이며 능력치 증가량이 아닙니다.</p></section>
<section class="panel"><h2>16개 기본 배분 후보</h2><div class="scroll" id="mapping"></div><p class="notice">관찰14/16·기민0/16으로 대안 목록이 치우쳐 있습니다. 전령3역할의 세 번째 공감은 근거가 약합니다. 이 표는 승인된 직업→능력 공식이 아니며 그대로 구현하는 것을 확정하지 않았습니다.</p><button id="export">검토용 배분표 JSON 받기</button><span class="muted"> 다운로드는 게임에 적용되지 않습니다.</span></section>
<section class="panel"><h2>18개 코어의 장기 총량</h2><div class="scroll" id="years"></div><p class="muted">실제 배치4/4/4/4/2개를 사용합니다. 가짜 C19/C20이나 없는 심화를 포함하지 않습니다. 5년 합516/674/782는 분기 기회 합계이며 실제5년 플레이 결과가 아닙니다.</p></section>
<section class="panel"><h2>지급 기록과 저장이 먼저 필요합니다</h2><p>격리 Unity에서 완료된 생활계획의 사용 능력에 XP1을 추가하자, 성장 API와 JSON 저장은 성공했지만 생활 복구가 거절됐습니다. 미사용 능력 대조군은 복구됐습니다.</p><p>현재 게임은 외부 코어 XP가0이므로 이 문제를 발생시키지 않습니다. 새 XP를 연결할 때는 생활 정산 뒤의 코어 지급 기록을 함께 검증해야 합니다.</p><p><strong>제안:</strong> 코어 완료 기록+보상 영수증을 한 번에 저장하고, 같은 사건의 완료를 다시 호출해도 재지급하지 않습니다. 새 저장 계약은 설계 단계이며 이번에는 Save24를 변경하지 않았습니다.</p><p>기본 보상을 선택 도중 미리 주어 같은 코어의 심화 조건을 스스로 넘기지 않도록, 수행 완료 뒤의 COMPLETE에서 지급합니다. 기존 완료 사건에는 소급 지급하지 않는 방향을 제안합니다.</p></section>
<section class="panel"><h2>다음 구현의 확인 항목</h2><p>보상량과 배분을 확정한 뒤 지급·저장·결과 표시를 연결합니다. 중복 완료·저장 실패·구저장·상한 초과XP·C01 직후 전투를 확인하고, 코어 XP를 실제 시점에 넣어 생활·임금·해금까지 다시 계산해야 합니다.</p><p>현재145개 산술 검산과 종료값 민감도는 이 실제 플레이 재계산을 대신하지 않습니다. 공개 데모·원고·계절 이벤트 보류는 유지합니다.</p><a href="코어XP_계약_검토.txt">설계 검토 전문</a> · <a href="첫해_16역할_기본XP_검토.csv">16역할 CSV</a> · <a href="첫해_48종료_보상검토.csv">48종료 CSV</a> · <a href="core-external-xp-save-probe.txt">저장 경계 재현</a></section>
<script id="data" type="application/json">PAYLOAD</script><script>
const D=JSON.parse(document.getElementById('data').textContent),$=id=>document.getElementById(id),E=x=>String(x??'').replace(/[&<>"']/g,c=>({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[c]));
const eventIds=[...new Set(D.rows.map(r=>r.event))];$('event').innerHTML=eventIds.map(id=>`<option value="${id}">${E(D.rows.find(r=>r.event===id).eventName)}</option>`).join('');
function selected(){return D.rows.find(r=>r.event===$('event').value&&r.branch===$('branch').value)}
function branches(){const rs=D.rows.filter(r=>r.event===$('event').value);$('branch').innerHTML=rs.map(r=>`<option value="${r.branch}">${E(r.branch)}</option>`).join('');depths()}
function depths(){const r=selected();$('depth').innerHTML=r.depths.map(x=>`<option value="${x}">${{NONE:'기본 완료',BASIC:'1차 완료',DEEP:'심화 완료'}[x]}</option>`).join('');render()}
function render(){const r=selected(),depth=$('depth').value,bonus={NONE:0,BASIC:6,DEEP:12}[depth];const values=Object.fromEntries(Object.keys(D.labels).map(x=>[x,0]));if($('allocation').value==='nine')Object.keys(values).forEach(x=>values[x]=2);else r.baseVector.forEach(g=>values[g.statId]+=g.xp);if(bonus){const gate=r.gates.find(g=>g.stage===depth);values[gate.statId]+=bonus}$('bars').innerHTML=Object.entries(values).map(([id,n])=>`<div class="bar"><span>${E(D.labels[id])}</span><div class="track"><div class="fill" style="width:${n/18*100}%"></div></div><strong>${n}</strong></div>`).join('');$('total').textContent=`현재 지급0XP → 후보 총${18+bonus}XP (기본18 + 종료추가${bonus})`;$('responsibility').textContent=r.responsibility;$('methods').textContent='두 방법의 기본 배분은 같습니다: '+r.methods.join(' / ');$('reasons').innerHTML=r.baseVector.map(g=>`<p class="${g.evidenceStrength==='STRONG'?'':'weak'}"><strong>${E(D.labels[g.statId])}</strong> · ${E(g.reason)} <small>[${E(g.evidenceStrength)}]</small></p>`).join('')}
function table(h,rows){return `<table><thead><tr>${h.map(x=>`<th>${E(x)}</th>`).join('')}</tr></thead><tbody>${rows.map(r=>`<tr>${r.map(x=>`<td>${E(x)}</td>`).join('')}</tr>`).join('')}</tbody></table>`}
$('mapping').innerHTML=table(['코어·역할','실제 책임','기본18 후보','검토'],D.rows.map(r=>[r.event.replace('EV_CORE_','')+' '+r.branch,r.responsibility,r.baseVector.map(g=>D.labels[g.statId]+g.xp).join(' · '),r.hasWeak?'약한 근거 포함':r.hasConditional?'조건부 근거 포함':'수행 근거 확인']));
const budgets=[{year:1,b:72,i:96,d:108},{year:2,b:96,i:128,d:160},{year:3,b:120,i:160,d:200},{year:4,b:144,i:192,d:216},{year:5,b:84,i:98,d:98}];$('years').innerHTML=table(['연차','기본 합','1차까지 구조상 상한','심화까지 구조상 상한'],budgets.map(y=>[y.year,y.b,y.i,y.d]));
$('event').onchange=branches;$('branch').onchange=depths;$('depth').onchange=render;$('allocation').onchange=render;$('export').onclick=()=>{const b=new Blob([JSON.stringify({status:'REVIEW_NOT_APPROVED',contract:D.contracts,baseVectors:D.rows},null,2)],{type:'application/json'}),a=document.createElement('a');a.href=URL.createObjectURL(b);a.download='core-xp-base-vectors-review.json';a.click();setTimeout(()=>URL.revokeObjectURL(a.href),1000)};branches();
</script></main></html>'''.replace('PAYLOAD',payload)
    page=page.replace('<h1>코어이벤트 XP를 어떻게 지급할까</h1>','<h1>코어이벤트 XP 보상 검토</h1>')
    page=page.replace('기본18은 관련3능력×6의 미승인 후보입니다.','관련 3능력 분배는 Owner가 선택했습니다. 기본 18XP·각 6XP와 개별 대상은 검토 후보입니다.')
    page=page.replace("g.evidenceStrength==='STRONG'?'':'weak'","['STRONG','SUPPORTED'].includes(g.evidenceStrength)?'':'weak'")
    page=page.replace('E(g.evidenceStrength)',"E(({STRONG:'근거 충분',SUPPORTED:'원문 근거 있음',CONDITIONAL:'추가 검토',WEAK_REVIEW_REQUIRED:'근거 약함'})[g.evidenceStrength]??g.evidenceStrength)")
    (OUT/'review.html').write_text(page,encoding='utf-8',newline='\n')
    write('review_verification.json',{'status':'PASS','assertions':checks,'roleCount':16,'endingCount':48,'firstYearEventCaps':eventCaps,'structuralCap':sum(eventCaps),
          'sourceProtectedFiles':len(expected),'productionModified':False,'ownerSaveAccess':False,'runtimeImplemented':False,'weakRows':weak,'proposedPoolFrequency':frequencies,
          'independentArithmeticAssertions':math['assertions'],'saveProbeStatus':probe['status'],
          'hashes':{p.name:sha(p) for p in [HERE/'branch-depth-inventory.json',HERE/'proposed-base-vectors.json',OUT/'independent_xp_calculations.json',OUT/'core-external-xp-save-probe.json',OUT/'review.html']}})
    print(json.dumps({'status':'REVIEW_READY_NOT_APPLIED','roles':16,'endings':48,'productionProtected':len(expected),'checks':checks}))
if __name__=='__main__':main()
