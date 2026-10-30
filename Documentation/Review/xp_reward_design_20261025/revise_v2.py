"""Owner clarification: terminal BASIC/DEEP; leadership from friend rest/cooperation.
Design artifacts only. Existing live modes have no playable cards for these two
activities, so all F/C numbers below are proposals, not current game behavior.
"""
from pathlib import Path
from collections import Counter
import csv
import hashlib
import json
from calculate import (ROOT, OUT, STATS, STAT_NAMES, T, W, rows, resources,
                       resource_cards, wages, evaluate)

old=json.loads((OUT/'calculations.json').read_text(encoding='utf-8'))
assert all(hashlib.sha256(Path(p).read_bytes()).hexdigest()==h for p,h in old['sourceHashes'].items())


def core_reward(u, depth, battle=False):
    assert depth in ('NONE','BASIC','DEEP')
    bonus={'NONE':0,'BASIC':u,'DEEP':2*u}[depth]
    return dict(base=3*u, terminalBonus=bonus, battle=u if battle else 0,
                total=3*u+bonus+(u if battle else 0))


def budget(f):
    return 100 if f<30 else 80 if f<60 else 50 if f<80 else 20


def leadership_model(coop_period, friend_rest):
    """2W + T/C + V/R/F; paid F replaces recovery, not an extra fifth slot."""
    xp=Counter({s:0 for s in STATS}); counts=Counter(); gold=fatigue=work_i=train_i=0
    annual=[]; trace=[]; gross=0
    for h in range(120):
        chosen='COOP' if coop_period and (h+1)%coop_period==0 else T[train_i%len(T)]
        if chosen!='COOP': train_i+=1
        recovery='FRIEND' if friend_rest and fatigue>=30 and gold>=5 else 'REST' if fatigue>=30 else 'VISIT'
        plan=[W[work_i%8],W[(work_i+1)%8],chosen,recovery]
        work_i+=2
        def attrs(c):
            return (8,-20,-5) if c=='FRIEND' else (24,6,0) if c=='COOP' else resources(c)
        if sum(attrs(c)[0] for c in plan)>budget(fatigue):
            # Recovery must remain possible under exhausted budgets; no energy refund.
            plan=[plan[0],chosen,'REST','REST']
            if sum(attrs(c)[0] for c in plan)>budget(fatigue): plan=['REST']*4
        before_gold,before_fatigue=gold,fatigue
        assert sum(max(0,-attrs(c)[2]) for c in plan)<=gold
        energy=budget(fatigue)
        for c in plan:
            ec,fd,gd=attrs(c)
            if c in W:
                stat=rows[c]['primaryStatId']
                efficiency=100+5*sum(evaluate(xp[stat])['value']>=m for m in (20,40,60,80))
                gd=(gd*[100,108,116,124,132][h//24]*efficiency+5000)//10000
            energy-=ec; gold+=gd; fatigue=max(0,min(100,fatigue+fd))
            assert energy>=0 and gold>=0
            counts['W' if c in W else 'T' if c in T else c]+=1
            grants=[dict(statId='STAT_LEADERSHIP',xp=5)] if c=='FRIEND' else [dict(statId='STAT_LEADERSHIP',xp=13)] if c=='COOP' else rows.get(c,{}).get('current',[])
            for g in grants: xp[g['statId']]+=g['xp']; gross+=g['xp']
        trace.append(dict(half=h+1,plan=plan,beforeGold=before_gold,afterGold=gold,
                          beforeFatigue=before_fatigue,afterFatigue=fatigue,
                          energyBudget=budget(before_fatigue),energyUsed=budget(before_fatigue)-energy))
        if (h+1)%24==0:
            annual.append(dict(year=(h+1)//24,leadershipXp=xp['STAT_LEADERSHIP'],
                               leadershipValue=evaluate(xp['STAT_LEADERSHIP'])['value'],
                               grossXp=gross,counts=dict(counts)))
    assert sum(counts.values())==480
    discarded=sum(evaluate(x)['discarded'] for x in xp.values())
    return dict(coopPeriodHalves=coop_period,friendRecovery=friend_rest,
                counts=dict(counts),grossXp=gross,effectiveXp=gross-discarded,discardedXp=discarded,
                leadershipXp=xp['STAT_LEADERSHIP'],leadershipValue=evaluate(xp['STAT_LEADERSHIP'])['value'],
                leadershipDiscarded=evaluate(xp['STAT_LEADERSHIP'])['discarded'],
                gold=gold,endFatigue=fatigue,annual=annual,trace=trace,
                assumptions=['All work/train/F/C choices unlocked; no onboarding/absence/other spending.',
                             'F: leadership5,8energy,-20fatigue,-5G. C:leadership13,24energy,+6fatigue,0G assumed.',
                             'No current playable F/C cards; these are candidate resource models.',
                             'C replaces a training slot. F replaces V/rest; no added fifth slot.',
                             'Event XP excluded; current wage feedback from actual production grants applied.'])


year_rows=[]
for year,u in enumerate((6,8,10,12,14),1):
    no=[core_reward(u,k)['total'] for k in ('NONE','BASIC','DEEP')]
    yes=[core_reward(u,k,True)['total'] for k in ('NONE','BASIC','DEEP')]
    assert yes==[4*u,5*u,6*u]
    year_rows.append(dict(year=year,base=3*u,basicBonus=u,deepBonus=2*u,battle=u,
                          noBattleBase=no[0],noBattleBasic=no[1],noBattleDeep=no[2],
                          withBattleBase=yes[0],withBattleBasic=yes[1],withBattleDeep=yes[2]))
assert [core_reward(6,k)['total'] for k in ('NONE','BASIC','DEEP')]==[18,24,30]
assert [core_reward(6,k,True)['total'] for k in ('NONE','BASIC','DEEP')]==[24,30,36]
assert core_reward(6,'DEEP',True)['total']!=18+6+12+6
models=[leadership_model(0,True),leadership_model(2,False),
        leadership_model(2,True),leadership_model(1,True)]
core_totals=dict(baseOnlyNoBattle=600,allBasicNoBattle=800,allDeepNoBattle=1000,
                 battlePool=[0,200],maximumAllDeepAllBattle=1200,
                 sensitivity=dict(baseShare=.40,basicOnlyShare=.35,deepShare=.25,
                                  noBattle=770,halfBattles=870,allBattles=970,
                                  probabilitiesAreAssumptions=True))
result=dict(version=2,date='2026-10-25',status='DESIGN_UPDATED_NOT_IMPLEMENTED',
            confirmedOwnerDirections=['First tier: finish event using first ability after job/style choices.',
                                      'Deep tier: finish event using advanced ability.',
                                      'Leadership life XP sources: rest with friends and cooperative work.'],
            note='Exclusive terminal tier represents the same previous staged total, not a user demand to remove cumulative rewards.',
            years=year_rows,coreTotals=core_totals,leadershipProposals=dict(friend=5,cooperation=13),
            models=models,unchangedLifeEvidence='calculations.json',sourceHashes=old['sourceHashes'])
(OUT/'calculations_v2.json').write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8')
with (OUT/'종료단계별_코어_XP_v2.csv').open('w',newline='',encoding='utf-8-sig') as f:
    w=csv.DictWriter(f,fieldnames=list(year_rows[0]));w.writeheader();w.writerows(year_rows)
with (OUT/'리더십_공급_모형_v2.csv').open('w',newline='',encoding='utf-8-sig') as f:
    simple=[{k:v for k,v in m.items() if k not in ('annual','trace','assumptions')} for m in models]
    # Convert the count mapping to a stable JSON field in the raw CSV.
    for m in simple:m['counts']=json.dumps(m['counts'],ensure_ascii=False)
    w=csv.DictWriter(f,fieldnames=list(simple[0]));w.writeheader();w.writerows(simple)

report='''XP 보상 설계안 v2 — 2026-10-25
상태: 사용자 용어·리더십 공급 방향 반영. 지급량은 제안이며 게임에는 미반영.
이 문서와 calculations_v2.json이 v1의 코어 해석·리더십 추가경로 제안을 대체한다.
v1 생활 성장식/기력/임금/수련 DP 계산은 그대로 유효하다.

1. 사용자가 명확히 한 사건 진행과 종료 단계

직업 선택 → MBTI 선택 → 1차 능력 수행으로 종료 또는 심화 능력 수행으로 종료.
1차는 실행/통찰/연결을 뜻하지 않는다. 2차는 세부9능력치를 뜻하는 구분도 아니다.
현재 런타임의 실제 수행 영수증 BASIC/DEEP와 같은 종료 깊이 구분으로 이해한다.
직업/MBTI 선택 자체에는 클릭별 XP를 붙이지 않는다.

정산 표현은 사건 종료 시 최종 깊이 하나를 선택한다.
기본 보상 + 종료 단계 보너스(기본0 / 1차U / 심화2U) + 실제 전투 보상.
심화2U는 이전 초안의 1차U+심화추가U와 같은 총액이다.
사용자가 누적 보상 금지를 별도로 지시한 것으로 해석하지 않는다.
심화로 끝났을 때 1차U와 심화2U를 다시 함께 더하면 과지급이다.

연차   기본보상  1차종료보너스  심화종료보너스  실제전투
1년차    18          +6             +12           +6
2년차    24          +8             +16           +8
3년차    30         +10             +20          +10
4년차    36         +12             +24          +12
5년차    42         +14             +28          +14

전투 전 총액(기본종료 / 1차종료 / 심화종료):
1년18 / 24 / 30, 2년24 / 32 / 40, 3년30 / 40 / 50,
4년36 / 48 / 60, 5년42 / 56 / 70.
실제 전투가 있으면 위 표의 전투분만 한 번 더한다.
1년차 전투 포함 총액은24 / 30 / 36이다. 이전 데모 예시와 총액은 같다.
전투가 없는 사건에 전투 보상을 자동으로 붙이지 않는다.
전투가 없는 해결에도 같은 추가 XP를 주는 안은 별도 제안이지 확정 규칙이 아니다.

판정은 선택 버튼 클릭이 아니라 실제 수행 완료 영수증을 근거로 한다.
실제 코드 ActiveCoreEventState.RecordStatDepth는 DEEP 뒤 BASIC으로 내려가지 않으며,
C01SequentialContent는 최종 수행 행동에서 종료 깊이를 하나로 재구성한다.
선택·수행 도중에는 보상을 선지급하지 않고 완료 시점에 정산하여 중복과 자기해금을 막는다.

2. 전투는 별도 분리

코어 전투: 연차별U만 코어 지급 계약에1회 포함. 독립전투12XP를 다시 더하지 않는다.
데모 마지막 전투:1년차 코어 전투6XP. 기본/1차/심화 종료에 따른 총액24/30/36.
독립 달력 전투:이전 제안 승리12/패배6/도주0 유지, 아직 미승인 수치.
탐방 전투:탐방 슬롯24XP 안에서만 배분하는 이전 제안 유지, 추가 중복 없음.

3. 20코어 장기 예산 정정

첨부의 연4개×5년20개를 가정할 때:
모두 기본종료600 / 모두1차종료800 / 모두심화종료1000 XP(전투 제외).
모든 사건의 실제 전투분은 최대200XP이므로 최댓값은1200XP.
전투 개수뿐 아니라 발생 연차에 따라6/8/10/12/14가 달라 실제 배치별로 합산한다.
기본40%/1차종료35%/심화종료25%는 계산용 예시이고 관측한 유저 확률이 아니다.
이 가정이면 코어 전투 전770, 연차별 전투비율50%일 때870, 모두전투일 때970XP.

계절200+축제50+귀환36~48+독립전투승리72~120=기타사건358~418.
따라서 전투없는 기본종료부터 모든심화+모든코어전투까지의 사건예산은958~1618이다.
모든 코어에 전투U를 자동 포함한 v1의 하한1158은 더 이상 일반 하한으로 사용하지 않는다.
기본 사건 불참/전투 패배/도주까지 포함한 전체유저 획득최솟값을 뜻하는 범위는 아니다.
실제 게임은18코어이고 모든 분기에 심화가 있는 것은 아니므로1200은 설계상한이다.
가상의C19/C20/없는심화보상을 현재회차에 생성하지 않는다.

4. 리더십의 반복 생활 공급원 — 사용자 방향 반영

친구와 쉬기와 공동작업에서 리더십 XP를 얻는다.
기존 v1의 '리더십 개인수련·수업 새로 추가' 권고는 이 공급원 설계로 대체한다.
사용자는 성장 공급원을 정했으며 지급량은 아직 지정하지 않았다. 아래5/13은 검수 초안이다.

활동             리더십XP 제안   기력   피로    비용/보상
친구와 쉬기           5           8    -20     5G 소비
공동작업             13          24     +6     금액 미정

5와13은 기존 기획 자료의 친구휴식/의뢰·공동작업 PrimaryXP 값에 맞춘 첫 후보이다.
현재 신규 커리큘럼16/14/40이 친구휴식·공동작업에 자동 적용된 것으로 보지 않는다.
이 후보는 둘 다 해당 XP 전부를 리더십에 지급한다. 보조XP를 임의로 덧붙이지 않는다.
친구휴식은 회복·관계와 함께 소량 성장, 공동작업은 리더십의 주 성장 경로다.
친구 대상은 기존 친구 배정·기억 규칙에 따르며 이 설계 때문에 새 선택지를 강요하지 않는다.
공동작업은 실제로 활동슬롯1개를 써 수행하는 작업이다.
이미 바꾼 재료의뢰의 메뉴 즉시인계에 슬롯이나 반복 리더십XP를 새로 붙이지 않는다.
의뢰인계0XP와 공동작업13XP를 분리한다. 동일한 재료인계로 무한 성장할 수 없다.
현재 모드 자원설정은 있지만 두 모드의 일반 실행카드는0개다.
즉 이 공급원이 이미 v105에서 플레이 가능해졌다는 뜻은 아니다.
실제 구현은 대상 카드·완료증거·저장 계약과 연결해야 하며 이번에 가짜카드를 만들지 않았다.

5. 친구휴식은 기존 슬롯을 대체해 계산

혼자쉬기는피로-50,친구와쉬기는-20이므로 같은 횟수를 단순 대체하면 회복이 부족해진다.
리더십5×원래휴식횟수만 더해서 장기 성장을 예상하면 안 된다.
다음 모형은120반달×4칸 안에서 활동을 실제로 대체하고,
원래NPC 임금/피로/연차/능력효율/기력/계획시5G지출조건을 반영하여 재생했다.
공동작업 금액은 미정이어서0G로 가정했다. 돈까지 확정된 밸런스가 아니다.
모든 해금 가능/온보딩·결석·책·신뢰·다른지출 생략. 사건XP 제외.

MODEL_ROWS

리더십100에는1305XP가 필요하므로 공동작업만101회 또는 친구휴식만261회이다.
이 횟수는 XP 산술이며 돈·해금·피로·다른활동의 기회비용을 포함한 권장횟수가 아니다.
초과XP는 현재 규칙처럼 버리며 무관한 능력치로 자동 이전하지 않는다.
기존5년5280/6768XP에5×친구횟수+13×공동횟수를 단순 추가하지 않는다.
공동작업은 수련/일/방문 등 한 칸을, 친구휴식도 방문/혼자쉬기 등 한 칸을 대체한다.

6. 검증 범위

종료단계별3가지×전투유무×5연차의30가지 보상 합계를 검산했다.
기본600/1차800/심화1000/전투최대200 및 확률가정770/870/970을 독립검산했다.
리더십4개 모형×480=1920슬롯의기력/골드/피로와 XP 보존식을 검사했다.
게임소스/자산/빌드/사용자저장은 변경하지 않았다. Unity 본편 플레이 검수가 아니다.

관련파일:calculations_v2.json,종료단계별_코어_XP_v2.csv,리더십_공급_모형_v2.csv,
XP_보상_설계_계산기_v2.html.
원래생활계산근거:calculations.json과calculate.py의91개성장식/DP/2400슬롯 모형.
친구XP5근거:Tools/ACTIVITY-CARD-CANDIDATES-v02.md,Tools/ACTIVITY-PLANNING-V09-REVIEW.md.
공동XP13후보근거:Tools/LIFE-03-ACTIVITY-OWNER-REVIEW.md. 구현중인최신XP로오해하지않는다.
'''
labels=['친구휴식만추가','월1회공동·혼자휴식','월1회공동·친구휴식','반달1회공동·친구휴식']
lines=[]
for label,m in zip(labels,models):
    lines.append(f"{label}: {dict(m['counts'])}; 총XP{m['grossXp']}, 리더십XP{m['leadershipXp']}, 능력{m['leadershipValue']}, 리더십폐기{m['leadershipDiscarded']}.")
report=report.replace('MODEL_ROWS','\n'.join(lines))
(OUT/'XP_보상_설계안_v2.txt').write_text(report,encoding='utf-8-sig')
table=''.join(f"<tr><td>{r['year']}년차</td><td>{r['noBattleBase']}</td><td>{r['noBattleBasic']}</td><td>{r['noBattleDeep']}</td><td>+{r['battle']}</td></tr>" for r in year_rows)
page='''<!doctype html><html lang="ko"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>UDT3 XP 보상 설계 v2</title><style>*{box-sizing:border-box}body{margin:0;background:#f1f4f8;color:#192a51;font:16px/1.7 system-ui,'Malgun Gothic',sans-serif}main{max-width:960px;margin:auto;padding:28px 18px}section{background:white;border-radius:16px;padding:24px;margin:20px 0}h1{font-size:26px;line-height:1.4}h2{font-size:20px}table{width:100%;border-collapse:collapse}td,th{padding:10px 5px;border-bottom:1px solid #e2e8f0;text-align:right}td:first-child,th:first-child{text-align:left}.note{border-left:3px solid #1098f7;padding-left:14px}label{display:block;margin:14px 0}input{font:inherit;color:inherit;padding:5px;border:1px solid #bdcce1;border-radius:6px}input[type=range]{width:55%;vertical-align:middle}.num{font-size:25px;font-weight:bold}a{color:#096eaf}.muted{color:#52647e;font-size:14px}.cards{display:flex;gap:12px;flex-wrap:wrap}.card{flex:1;min-width:180px;background:#f1f6fb;padding:14px;border-radius:10px}</style><main><h1>XP 보상 설계 v2</h1><p>직업 선택 → MBTI 선택 → 1차 또는 심화 능력으로 사건 종료. 리더십의 생활 공급원은 친구와 쉬기와 공동작업입니다.</p><p class="note">사용자 방향을 반영한 설계안입니다. 아래 지급량과 새 활동 연결은 게임에 아직 적용하지 않았습니다.</p><section><h2>최종 종료 단계로 정산</h2><p>기본 보상 + 종료 단계 보너스 하나 + 실제 전투 보상. 심화 보너스는 이전1차+심화추가분의 총액으로 표시합니다.</p><table><tr><th>연차</th><th>기본 종료</th><th>1차 종료</th><th>심화 종료</th><th>실제 전투</th></tr>TABLE</table><p class="muted">종료3열은 전투 전 총액입니다. 전투가 있으면 마지막 열을 한 번 더합니다.</p></section><section><h2>20코어 XP 예산 비교</h2><p class="muted">첨부 장기안의20개 기준입니다. 현재 실제18코어/분기별 판정기회와 다릅니다. 아래 비율은 실측값이 아닌 계산 가정입니다.</p><label>1차 종료 비율 <input id="basic" type="range" min="0" max="100" value="35"><b id="bv"></b></label><label>심화 종료 비율 <input id="deep" type="range" min="0" max="100" value="25"><b id="dv"></b></label><p id="base"></p><label>각 연차의 코어 전투 비율 <input id="fight" type="range" min="0" max="100" value="50"><b id="fv"></b></label><div class="cards"><div class="card">코어 전투 전<div class="num" id="before"></div></div><div class="card">코어 전투 합계<div class="num" id="battle"></div></div><div class="card">코어 총합<div class="num" id="total"></div></div></div></section><section><h2>리더십 생활 성장</h2><table><tr><th>활동</th><th>리더십XP 후보</th><th>기력</th><th>피로</th></tr><tr><td>친구와 쉬기</td><td>5</td><td>8</td><td>−20</td></tr><tr><td>공동작업</td><td>13</td><td>24</td><td>+6</td></tr></table><p>친구휴식은5G 소비, 공동작업의 금액은 미정입니다. 기존 자료의5/13을 첫 후보로 사용하며, 사용자가 지급량까지 확정한 것으로 보지 않습니다.</p><p>재료의뢰의 메뉴 즉시인계에는 슬롯이나 반복XP를 붙이지 않습니다. 공동작업은 실제로 한 슬롯을 사용해 수행하는 별도 활동입니다.</p><p class="muted">두 모드는 현재 자원 설정만 있고 일반 실행카드는0개입니다. 생활480칸에 추가하는 것이 아니라 기존 활동을 대체해 계산해야 합니다.</p><p><a href="XP_보상_설계안_v2.txt">수정 설계서</a> · <a href="calculations_v2.json">수정 계산 근거</a> · <a href="리더십_공급_모형_v2.csv">리더십 모형</a></p></section></main><script>
function calculate(basic,deep,fight){basic=Math.max(0,Math.min(100,basic));deep=Math.max(0,Math.min(100-basic,deep));fight=Math.max(0,Math.min(100,fight));const before=600+2*basic+4*deep,battle=2*fight;return {basic,deep,base:100-basic-deep,fight,before,battle,total:before+battle};}
const $=id=>document.getElementById(id);function update(){const x=calculate(+$('basic').value,+$('deep').value,+$('fight').value);$('deep').value=x.deep;for(const [id,k] of [['bv','basic'],['dv','deep'],['fv','fight']])$(id).textContent=x[k]+'%';$('base').textContent='기본 종료 비율 '+x.base+'% · 세 종료 단계는 서로 겹치지 않습니다.';for(const id of ['before','battle','total'])$(id).textContent=x[id].toLocaleString('ko-KR')+' XP';}for(const id of ['basic','deep','fight'])$(id).addEventListener('input',update);update();
</script></html>'''.replace('TABLE',table)
(OUT/'XP_보상_설계_계산기_v2.html').write_text(page,encoding='utf-8')
# Keep already-shared v1 links useful without hiding their historical content.
previous_report=OUT/'XP_보상_설계안_v1.txt'
previous_text=previous_report.read_text(encoding='utf-8-sig')
if not previous_text.startswith('[v2로 대체됨]'):
    previous_report.write_text('[v2로 대체됨] 코어 종료 단계와 리더십 공급원은 XP_보상_설계안_v2.txt를 참조하세요. 아래는 이전 검토 기록입니다.\n\n'+previous_text,encoding='utf-8-sig')
previous_page=OUT/'XP_보상_설계_계산기.html'
previous_html=previous_page.read_text(encoding='utf-8')
if 'data-v2-notice' not in previous_html:
    previous_html=previous_html.replace('<div class="wrap">','<div class="wrap"><p data-v2-notice class="note">이전 검토안입니다. 종료 단계와 리더십 공급원을 반영한 <a href="XP_보상_설계_계산기_v2.html">v2 계산기</a>를 사용하세요.</p>',1)
    previous_page.write_text(previous_html,encoding='utf-8')
print(json.dumps(dict(version=2,coreTotals=core_totals,leadershipModels=[{k:v for k,v in m.items() if k not in ('annual','trace','assumptions')} for m in models],report=str(OUT/'XP_보상_설계안_v2.txt')),ensure_ascii=False,indent=2))
