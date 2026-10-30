"""Static four-slot feasibility, independent of Unity's simulation output.

This enumerates choices, not player probabilities. It assumes the representative
cards are unlocked and the exploration introduction is complete. It does not
invent quest, income, XP, NPC absence, or year-specific availability outcomes.
"""
from pathlib import Path
from collections import Counter
from itertools import product
import hashlib,json,re,statistics

ROOT=Path('D:/unity/project/UDT3/UDT3')
OUT=Path('D:/unity/project/UDT3/Review/energy_balance_tuning_20261031')
MODES=('TRAIN_SELF','WORK','LEARN','VISIT','REST_HOME','REST_FRIEND','EXPLORE','REQUEST_WORK')
ABBR=dict(zip(MODES,('T','W','L','V','R','F','E','Q')))
SELECTABLE=MODES[:7]
BASE_ENERGY=(18,23,24,10,0,8,32,24)
A_ENERGY=(22,28,30,12,0,12,40,30)
B_ENERGY=(26,30,32,14,0,14,42,32)
REFINED_ENERGY=(22,28,30,12,0,12,38,30)
# WORK is the current blacksmith's +8, or +10 with the proposed +2 package.
BASE_FATIGUE=(4,8,6,2,-50,-20,9,6)
P_FATIGUE=(5,10,8,2,-40,-15,12,8)
GOLD={'TRAIN_SELF':0,'WORK':14,'LEARN':-60,'VISIT':0,'REST_HOME':0,'REST_FRIEND':-5,'EXPLORE':0}
PRODUCTIVE={'TRAIN_SELF','WORK','LEARN','EXPLORE'}
RECOVERY={'REST_HOME','REST_FRIEND'}
VARIANTS=[
    ('current','현행',BASE_ENERGY,BASE_FATIGUE),
    ('energy_A','기력 A만',A_ENERGY,BASE_FATIGUE),
    ('energy_B','기력 B만',B_ENERGY,BASE_FATIGUE),
    ('fatigue_only','피로 P만',BASE_ENERGY,P_FATIGUE),
    ('A_plus_fatigue','기력 A+피로 P',A_ENERGY,P_FATIGUE),
    ('B_plus_fatigue','기력 B+피로 P',B_ENERGY,P_FATIGUE),
    ('A_refined','기력 A+피로 P·탐방38 보완',REFINED_ENERGY,P_FATIGUE),
]
PATTERNS={
    'WORK4':('WORK',)*4,
    'TRAIN4':('TRAIN_SELF',)*4,
    'LEARN4':('LEARN',)*4,
    'WTTR':('WORK','TRAIN_SELF','TRAIN_SELF','REST_HOME'),
    'WTTF':('WORK','TRAIN_SELF','TRAIN_SELF','REST_FRIEND'),
    'WWTF':('WORK','WORK','TRAIN_SELF','REST_FRIEND'),
    'WFFF':('WORK','REST_FRIEND','REST_FRIEND','REST_FRIEND'),
    'TTTF':('TRAIN_SELF','TRAIN_SELF','TRAIN_SELF','REST_FRIEND'),
    'WWWR':('WORK','WORK','WORK','REST_HOME'),
    'LLWF':('LEARN','LEARN','WORK','REST_FRIEND'),
    'EWTF':('EXPLORE','WORK','TRAIN_SELF','REST_FRIEND'),
}

def energy_budget(fatigue):
    assert 0<=fatigue<=100
    return 100 if fatigue<30 else 80 if fatigue<60 else 50 if fatigue<80 else 20

def clamp_fatigue(plan,initial,by_mode):
    value=initial;requested_recovery=actual_recovery=0
    for mode in plan:
        change=by_mode[mode]
        after=max(0,min(100,value+change))
        if change<0:
            requested_recovery-=change
            actual_recovery+=value-after
        value=after
    return value,requested_recovery,actual_recovery

def percentile(values,fraction):
    a=sorted(values)
    if not a:return None
    return a[int((len(a)-1)*fraction)]

def source_contract():
    path=ROOT/'Assets/_UDT3/Data/System/LifeResources_Prototype.asset'
    source=path.read_text(encoding='utf-8-sig')
    # Read the exact current mode blocks independently; no Unity report is input.
    current={}
    for mode in MODES:
        match=re.search(r'  - modeId:\s*\n\s+value: '+mode+r'\n(?P<body>.*?)(?=\n  - modeId:|\n  wages:)',source,re.S)
        assert match,mode
        body=match.group('body')
        current[mode]={key:int(re.search(r'\b'+key+r': (-?\d+)',body).group(1)) for key in ('energyCost','fatigueDelta','goldDelta')}
    assert tuple(current[m]['energyCost'] for m in MODES)==BASE_ENERGY
    assert tuple(current[m]['fatigueDelta'] for m in MODES if m!='WORK')==tuple(BASE_FATIGUE[i] for i,m in enumerate(MODES) if m!='WORK')
    assert re.search(r'value: NPC_BLACKSMITH\s+baseWage: 14\s+fatigueDelta: 8',source)
    assert re.search(r'fatigueThresholds: \[30, 60, 80\]',source)
    assert re.search(r'fatigueEnergyPenalties: \[20, 50, 80\]',source)
    assert current['LEARN']['goldDelta']==-60 and current['REST_FRIEND']['goldDelta']==-5
    catalog=ROOT/'Assets/_UDT3/Data/System/ActivityPlanCatalog.asset'
    card_source=catalog.read_text(encoding='utf-8-sig')
    visit=re.search(r'  - activityId:\s*\n\s+value: ACT_VISIT_BLACKSMITH\n(.*?)(?=\n  - activityId:|\Z)',card_source,re.S).group(1)
    assert re.search(r'effectiveVisitsPerHalfMonth: 2\b',visit)
    assert re.search(r'value: NPC_BLACKSMITH\b',visit)
    return {'resourcePath':path.relative_to(ROOT).as_posix(),'sha256':hashlib.sha256(path.read_bytes()).hexdigest(),
            'catalogPath':catalog.relative_to(ROOT).as_posix(),'catalogSha256':hashlib.sha256(catalog.read_bytes()).hexdigest(),
            'visitRepresentative':'ACT_VISIT_BLACKSMITH','effectiveVisitsPerHalfMonth':2,'currentModeInputs':current}

def pattern_analysis(key,plan,energy,fatigue):
    cost=sum(energy[m] for m in plan)
    expense=sum(max(0,-GOLD[m]) for m in plan)
    boundaries=[]
    for initial in (0,29,30,59,60,79,80,100):
        after,requested,actual=clamp_fatigue(plan,initial,fatigue)
        budget=energy_budget(initial)
        boundaries.append({'startingFatigue':initial,'budget':budget,'energyFeasible':cost<=budget,
                           'energyLeft':budget-cost if cost<=budget else None,'shortfall':max(0,cost-budget),
                           'endingFatigue':after,'nextBudget':energy_budget(after),'requestedRecovery':requested,'actualRecovery':actual})
    # This isolates the fatigue/energy feedback. It assumes funds for each plan;
    # it is not a cash-sustainable gameplay simulation.
    start=0;trajectory=[];blocked=None
    for number in range(1,121):
        budget=energy_budget(start)
        if cost>budget:
            blocked={'planNumber':number,'startingFatigue':start,'budget':budget,'shortfall':cost-budget};break
        after,_,_=clamp_fatigue(plan,start,fatigue)
        trajectory.append({'planNumber':number,'startingFatigue':start,'budget':budget,'endingFatigue':after,'nextBudget':energy_budget(after)})
        start=after
    return {'pattern':key,'modes':list(plan),'energyCost':cost,'reservedGold':expense,
            'growthActivityCount':sum(m in PRODUCTIVE for m in plan),'recoveryActivityCount':sum(m in RECOVERY for m in plan),
            'boundaries':boundaries,'repeatEnergyOnly':{'scope':'Funds assumed sufficient each time; no growth, wage, birthday or planner repair. Energy/fatigue feedback only.',
                'successfulPlans':len(trajectory),'firstBlockedPlan':blocked,'trajectory':trajectory}}

def analyze():
    OUT.mkdir(parents=True,exist_ok=True)
    previous=None
    existing=OUT/'frontier.json'
    if existing.exists():
        previous=json.loads(existing.read_text(encoding='utf-8'))
    source=source_contract()
    plans=[p for p in product(SELECTABLE,repeat=4) if p.count('VISIT')<=2]
    assert len(plans)==2376
    report={'status':'PASS','scope':'Static ordered four-slot plans, category-level representative unlocked cards; not observed player probabilities, not a full year route.',
            'factorDesign':'3 energy levels x 2 fatigue packages = 6 factor combinations, plus one separate exploration38 refinement (A_refined). Proposed numbers are not production tuning.',
            'source':source,'baseUnfilteredPlans':7**4,'structuralPlans':len(plans),'excludedVisitOverQuota':25,
            'assumptions':['All seven representative activity categories available; EXPLORE assumes first mandatory combat already completed.',
                           'VISIT uses one representative NPC and is capped at two visits per half-month. Different-NPC visit combinations are intentionally not expanded.',
                           'REQUEST_WORK is excluded because no actually selectable ordinary cooperative card is assumed.',
                           'Positive wages are not spendable at registration. Reserved Gold is the sum of negative costs, without netting income.',
                           'No XP distribution, wage efficiency, item collection, encounters, absence, birthday, quest completion or optimal player probability model is included.',
                           'Unused energy averages weight abstract feasible plans equally; this is a mathematical diagnostic, not expected player behavior.'],
            'variants':[]}
    for identifier,name,energy_values,fatigue_values in VARIANTS:
        energy=dict(zip(MODES,energy_values));fatigue=dict(zip(MODES,fatigue_values))
        variant={'id':identifier,'name':name,'energy':energy,'fatigue':fatigue,'cells':[],'patterns':[]}
        for budget,initial_fatigue in ((100,0),(80,30),(50,60),(20,80)):
            for gold in (0,20,60,120):
                cash=[p for p in plans if sum(max(0,-GOLD[m]) for m in p)<=gold]
                feasible=[p for p in cash if sum(energy[m] for m in p)<=budget]
                left=[budget-sum(energy[m] for m in p) for p in feasible]
                cash_three=[p for p in cash if sum(m in PRODUCTIVE for m in p)==3 and sum(m in RECOVERY for m in p)==1]
                feasible_three=[p for p in feasible if sum(m in PRODUCTIVE for m in p)==3 and sum(m in RECOVERY for m in p)==1]
                next_budgets=Counter(energy_budget(clamp_fatigue(p,initial_fatigue,fatigue)[0]) for p in feasible)
                variant['cells'].append({'budget':budget,'representativeStartingFatigue':initial_fatigue,'gold':gold,
                    'cashEligiblePlans':len(cash),'energyBlockedPlans':len(cash)-len(feasible),
                    'energyBlockedShare':(len(cash)-len(feasible))/len(cash),
                    'feasiblePlans':len(feasible),'feasibleShareOfCashEligible':len(feasible)/len(cash),
                    'feasibleGrowthCounts':dict(sorted(Counter(sum(m in PRODUCTIVE for m in p) for p in feasible).items())),
                    'threeGrowthOneRecoveryCashEligible':len(cash_three),'threeGrowthOneRecoveryFeasible':len(feasible_three),
                    'threeGrowthOneRecoveryBlockedShare':None if not cash_three else 1-len(feasible_three)/len(cash_three),
                    'feasibleWithoutAnyRecovery':sum(not any(m in RECOVERY for m in p) for p in feasible),
                    'unusedEnergy':{'mean':statistics.mean(left),'median':statistics.median(left),'p10':percentile(left,.1),'p90':percentile(left,.9),'min':min(left),'max':max(left)},
                    'nextBudgetCounts':{str(k):v for k,v in sorted(next_budgets.items())},
                    'nextBudgetLowerPlans':sum(count for next_budget,count in next_budgets.items() if next_budget<budget)})
                assert all(sum(energy[m] for m in p)<=budget and sum(max(0,-GOLD[m]) for m in p)<=gold for p in feasible)
        for key,plan in PATTERNS.items():variant['patterns'].append(pattern_analysis(key,plan,energy,fatigue))
        report['variants'].append(variant)
    if previous:
        original={v['id']:v for v in previous['variants'] if v['id']!='A_refined'}
        final={v['id']:v for v in report['variants']}
        assert len(original)==6
        assert all(json.loads(json.dumps(final[key]))==value for key,value in original.items()),'Original factor results changed during the separate refinement'
        report['originalSixResultsUnchanged']=True
    (OUT/'frontier.json').write_text(json.dumps(report,ensure_ascii=False,indent=2)+'\n',encoding='utf-8',newline='\n')
    lines=['기력 조정안 — 정적 4슬롯 선택공간 독립 계산','',
           '기력3수준×피로2수준의6요인조합 + 탐방38보완1안 =7안. 계절 HOLD. 생산 수치 변경 없음.',
           '분모: 7종×4순서=2401에서 동일NPC방문3~4회25개를 제외한2376개.',
           '각 칸은 먼저 시작Gold로지출예약이 가능한 계획을 고른 뒤, 기력 때문에 차단된 비율을 계산한다.',
           '실제유저확률/첫해해금률/자연플레이평균이 아니다. 대표카드가 열려 있고 첫전투도 완료되었다는 정적 조건이다.',
           '', '예산100·Gold60에서 기력제약이 걸리는 정적조합 비율']
    for v in report['variants']:
        c=next(x for x in v['cells'] if x['budget']==100 and x['gold']==60)
        lines.append(f"{v['id']}: {c['energyBlockedPlans']}/{c['cashEligiblePlans']} = {c['energyBlockedShare']:.2%}; 가능{c['feasiblePlans']}, 가능조합평균잔여{c['unusedEnergy']['mean']:.2f}")
    lines+=['','대표계획 기력소비 / 시작피로0일때 종료피로 / 같은계획 반복중 첫기력차단',
            'W=후람일,T=수련,L=디도수업,V=동일NPC방문,R=혼자휴식,F=친구휴식,E=탐방.']
    for v in report['variants']:
        lines.append('\n'+v['id'])
        for key in ('WORK4','TRAIN4','WTTR','WTTF','WWTF','WFFF','TTTF','LLWF','EWTF'):
            p=next(x for x in v['patterns'] if x['pattern']==key)
            b=p['boundaries'][0];blocked=p['repeatEnergyOnly']['firstBlockedPlan']
            lines.append(f"{key}: 기력{p['energyCost']}, 예약Gold{p['reservedGold']}, 피로0→{b['endingFatigue']}, 반복차단={'120회까지없음' if blocked is None else str(blocked['planNumber'])+'번째계획/예산'+str(blocked['budget'])}")
    lines+=['', '판단에 필요한 구분',
            '- 현행 WTTF는67기력만 쓰고후람피로8+수련4+4-친구20으로피로0에복귀한다. 기력만 올리는A/B도같은피로0루프를유지하므로 잔여바는줄어도 회복선택을추가로강요하지 않는다.',
            '- 피로P는 WTTF의피로를매회5씩늘린다. 현행비용이라면피로30의80예산에도67이들어가므로 피로60의50예산까지같은계획이계속가능하다. A/B비용은84/96이므로피로30의80예산에서같은계획이막힌다.',
            '- WTTR은현행59/A72/B82. B계열은피로30의80예산에서같은3생산활동+혼자회복도들어가지않아 계획을더바꿔야한다. A계열은들어가고P의혼자회복40으로피로를낮출수있다.',
            '- 별도A_refined는A+P의탐방기력만40→38로낮춘보완안이다. EWTF는기존A+P102로양호100에서도막히지만,A_refined100은정확히들어간다. 피로30의80예산에서는여전히선택제약이걸린다. 원래6요인조합의값과결과는바꾸지않았다.',
            '- WFFF는현행47/A64/B72로여전히여유가남는다. 휴식·교류중심계획까지모두100기력을소모하게만드는것은성장활동제약과다른목표다.',
            '- 예약비용은 L60G/F5G. 예를들어LLWF는125G가필요해이번120G정적칸에서도돈으로차단된다. 앞칸W의미래임금을사용해허용하지않았다.',
            '- 4개슬롯이이미시간제약이므로 잔여기력0 자체를목표로하면모든회복행동에추가비용을과하게붙일수있다. 실제로무엇을포기/대체해야하는지와피로구간전환을함께봐야한다.',
            '- 반복차단 진단은 매계획에돈이충분하다는전제의기력/피로피드백만계산했다. 학습비/친구비와임금의연간지속가능성은root의실제도메인모형을따른다.']
    (OUT/'frontier.txt').write_text('\n'.join(lines)+'\n',encoding='utf-8',newline='\n')
    print(json.dumps({'status':report['status'],'variants':len(report['variants']),'cells':sum(len(v['cells']) for v in report['variants']),'structuralPlans':len(plans),'sourceSha256':source['sha256']},ensure_ascii=True))
    return report

if __name__=='__main__':analyze()
