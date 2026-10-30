"""Read-only balance forecast. Proposed multi-stat rewards are never imported into Unity.

Resource-valid schedules are conditional on relevant unlocks; they are not full
story/relationship simulations. Existing RequireDecision cap is respected.
"""
import csv
import hashlib
import itertools
import json
import math
import pathlib
import random
import yaml

ROOT = pathlib.Path(__file__).resolve().parents[2]
OUT = pathlib.Path(__file__).resolve().parent
DATA = ROOT / 'Assets/_UDT3/Data/System'
STATS = ['STAMINA','KNOWLEDGE','AGILITY','CRAFT','OBSERVATION','EMPATHY','LEADERSHIP','CREATIVITY','INTUITION']
LABELS = ['체력','지식','기민','재주','관찰','공감','리더십','창의','예측']
GROUPS = [[0,2,8],[1,4,7],[2,7,0],[3,4,7],[4,5,7],[5,4,1],[7,8,1]]

def asset(name):
    text = (DATA/name).read_text(encoding='utf-8-sig')
    return yaml.safe_load(text[text.index('MonoBehaviour:'):])['MonoBehaviour']

CAT = asset('ActivityPlanCatalog.asset')
RES = asset('LifeResources_Prototype.asset')
CAL = asset('LifeCalendar.asset')
assert CAL['yearCount'] == 5 and CAL['activitiesPerHalfMonth'] == 4
MODES = {m['modeId']['value']:m for m in RES['modes']}
WAGE = next(w for w in RES['wages'] if w['npcId']['value']=='NPC_BLACKSMITH')
assert len([c for c in CAT['cards'] if c['modeId']['value']=='WORK']) == 1
assert {c['primaryXp'] for c in CAT['cards'] if c['modeId']['value']=='LEARN'} == {20}
assert {c['primaryXp'] for c in CAT['cards'] if c['modeId']['value']=='TRAIN_SELF'} == {8}

def threshold(v):
    # Independent closed form for paired increasing costs.
    n=v-10; k=n//2
    return 16*k+k*(k-1)+(8+k if n%2 else 0)

THRESHOLDS = [threshold(v) for v in range(10,101)]
def value(xp):
    import bisect
    return 10+bisect.bisect_right(THRESHOLDS,xp)-1

def validate_growth():
    assert threshold(100)==2700
    for v in range(10,101):
        independent=sum(8+(i-10)//2 for i in range(10,v))
        assert threshold(v)==independent
    for xp in range(3001):
        remaining=xp; v=10
        while v<100 and remaining>=8+(v-10)//2:
            remaining-=8+(v-10)//2;v+=1
        assert value(xp)==v

def energy(fatigue):
    return RES['baseEnergyBudget']-min(RES['maximumEnergyPenalty'],
        sum(fatigue>=t for t in RES['fatigueThresholds'])*RES['energyPenaltyPerStep'])

def reward(action,weights):
    result=[0]*9
    if action.startswith('T'):
        group=GROUPS[int(action[1:])]
        for i,weight in zip(group,weights):result[i]+=weight
    elif action.startswith('L'): result[int(action[1:])]=20
    elif action=='W': result[3]=10
    return result

def effects(action,xp,year):
    if action=='W':
        efficiency=100+sum(value(xp[3])>=t for t in RES['efficiencyThresholds'])*RES['efficiencyBonusPerTierPercent']
        wage=(WAGE['baseWage']*RES['wageYearPercents'][year-1]*efficiency+5000)//10000
        return wage,MODES['WORK']['energyCost'],WAGE['fatigueDelta']
    mode='TRAIN_SELF' if action.startswith('T') else 'LEARN' if action.startswith('L') else 'REST_HOME'
    m=MODES[mode]
    return m['goldDelta'],m['energyCost'],m['fatigueDelta']

def can_apply(action,xp,gold,left,year,weights):
    dg,cost,df=effects(action,xp,year)
    return gold+dg>=0 and cost<=left and all(x+d<=2700 for x,d in zip(xp,reward(action,weights)))

def simulate(name,weights,policy,start_gold=0,delay_slots=0,seed=0,**options):
    rng=random.Random(seed);xp=[0]*9;gold=start_gold;fatigue=0
    trace=[];checkpoints=[];train_count=0;learn_count=0;cap_at={};counts={};rejections=0
    for half in range(120):
        budget=energy(fatigue);left=budget;year=half//24+1
        for slot in range(4):
            index=half*4+slot
            if index<delay_slots:
                priorities=['R'] # sensitivity, no fictional relationship points.
            else:
                train='T'+str(train_count%7 if options.get('balanced') else options.get('train',0))
                target='L'+str(options.get('target',0))
                if policy=='none':priorities=['R']
                elif policy=='passive_train':priorities=[train,'R'] if half%2==0 and slot==0 else ['R']
                elif policy=='moderate_train':priorities=[train,'R'] if slot<3 else ['R']
                elif policy=='maximum_train':priorities=[train,'R']
                elif policy=='passive_learn':priorities=[target,'W','R'] if half%8==0 and slot==3 else ['W','R'] if gold<60 else ['R']
                elif policy=='learn_focus':
                    priorities=['R'] if fatigue>=options.get('rest_at',60) else [target,'W','R']
                elif policy=='work_focus':priorities=['R'] if fatigue>=options.get('rest_at',60) else ['W','R']
                elif policy=='mixed':
                    if fatigue>=options.get('rest_at',60):priorities=['R']
                    elif rng.random()<options.get('learn_probability',.4):priorities=[target,'W',train,'R']
                    else:priorities=[train,'R']
                else:raise ValueError(policy)
            action=next(a for a in priorities if can_apply(a,xp,gold,left,year,weights))
            rejections+=int(action!=priorities[0])
            before=dict(gold=gold,fatigue=fatigue,energy=left,xp=list(xp))
            dg,cost,df=effects(action,xp,year)
            xp=[x+d for x,d in zip(xp,reward(action,weights))]
            gold+=dg;left-=cost;fatigue=max(0,min(100,fatigue+df))
            counts[action]=counts.get(action,0)+1
            train_count+=action.startswith('T');learn_count+=action.startswith('L')
            for i,x in enumerate(xp):
                if x>=2700 and LABELS[i] not in cap_at:cap_at[LABELS[i]]=index+1
            trace.append(dict(index=index+1,halfMonth=half+1,slot=slot+1,year=year,action=action,budget=budget,before=before,
                after=dict(gold=gold,fatigue=fatigue,energy=left,xp=list(xp))))
        if half%24==23:checkpoints.append(dict(year=year,values=[value(x) for x in xp],xp=list(xp),gold=gold))
    # Replay independently from every recorded action; verifies affordability,
    # fixed halfmonth budgets, exact payroll rounding, fatigue clamping and cap.
    rg=start_gold;rf=0;rx=[0]*9
    for half in range(120):
        remaining=energy(rf)
        for row in trace[half*4:half*4+4]:
            assert row['before']==dict(gold=rg,fatigue=rf,energy=remaining,xp=list(rx))
            assert can_apply(row['action'],rx,rg,remaining,row['year'],weights)
            dg,ec,fd=effects(row['action'],rx,row['year'])
            rg+=dg;remaining-=ec;rf=max(0,min(100,rf+fd));rx=[x+d for x,d in zip(rx,reward(row['action'],weights))]
            assert row['after']==dict(gold=rg,fatigue=rf,energy=remaining,xp=list(rx))
    assert sum(counts.values())==480 and rg==gold and rx==xp
    return dict(name=name,weights=weights,startGold=start_gold,unlockDelaySlots=delay_slots,seed=seed,
        assumption='Resource/cap-valid given stated unlock availability; no relationship/story simulation',
        counts=counts,training=train_count,learning=learn_count,work=counts.get('W',0),rest=counts.get('R',0),
        values=[value(x) for x in xp],xp=xp,gold=gold,fatigue=fatigue,capReachedAtActivity=cap_at,
        fallbackChoices=rejections,annual=checkpoints,trace=trace)

def main():
    validate_growth();results=[]
    for weights in ([2,1,1],[4,2,2]):
        for name,policy,opts in [
            ('육성 없음','none',{}),('소극적 균등 수련','passive_train',{'balanced':True}),
            ('수련3+휴식1 균등','moderate_train',{'balanced':True}),
            ('최대 수련 균등','maximum_train',{'balanced':True}),
            ('최대 수련 체력 집중','maximum_train',{}),
            ('저빈도 배우기 체력','passive_learn',{'target':0}),
            ('배우기 체력 집중·일은 재주','learn_focus',{'target':0}),
            ('배우기 재주 집중·일도 재주','learn_focus',{'target':3}),
            ('일하기 재주 집중','work_focus',{}),
            ('수련·배우기 체력 혼합','mixed',{'target':0,'learn_probability':.5})]:
            # stable technical scenario names translated for the report below.
            for start in (0,60):results.append(simulate(name,weights,policy,start,**opts))
    sweep=[]
    for probability,rest_at,delay,start,seed in itertools.product([.1,.25,.5,.75,1], [30,60,80,100], [0,24,48,96], [0,60], range(8)):
        result=simulate('mixed-sensitivity',[4,2,2],'mixed',start,delay,seed,target=0,learn_probability=probability,rest_at=rest_at)
        sweep.append({k:v for k,v in result.items() if k!='trace'}|{'learnProbability':probability,'restAt':rest_at})
    summary=[{k:v for k,v in r.items() if k!='trace'} for r in results]
    (OUT/'scenarios.json').write_text(json.dumps(summary,ensure_ascii=False,indent=2),encoding='utf-8')
    (OUT/'sensitivity.json').write_text(json.dumps(sweep,ensure_ascii=False,indent=2),encoding='utf-8')
    with (OUT/'scenarios.csv').open('w',encoding='utf-8-sig',newline='') as f:
        w=csv.writer(f);w.writerow(['scenario','weights','startGold','training','learning','work','rest']+LABELS+['gold','fatigue','capReachedAtActivity'])
        for r in summary:w.writerow([r['name'],str(r['weights']),r['startGold'],r['training'],r['learning'],r['work'],r['rest']]+r['values']+[r['gold'],r['fatigue'],str(r['capReachedAtActivity'])])
    with (OUT/'annual.csv').open('w',encoding='utf-8-sig',newline='') as f:
        w=csv.writer(f);w.writerow(['scenario','weights','startGold','year']+LABELS+['gold'])
        for r in summary:
            for a in r['annual']:w.writerow([r['name'],str(r['weights']),r['startGold'],a['year']]+a['values']+[a['gold']])
    (OUT/'representative-plans.json').write_text(json.dumps([{k:v for k,v in r.items() if k in ['name','weights','startGold','trace']} for r in results if r['startGold']==0 and r['weights']==[4,2,2]],ensure_ascii=False),encoding='utf-8')
    files=['Assets/_UDT3/Data/System/ActivityPlanCatalog.asset','Assets/_UDT3/Data/System/LifeResources_Prototype.asset','Assets/_UDT3/Data/System/LifeCalendar.asset','Assets/_UDT3/Scripts/Runtime/StatGrowthCalculator.cs','Assets/_UDT3/Scripts/Runtime/ActivityResourceRules.cs','Assets/_UDT3/Scripts/Runtime/StatXpChange.cs']
    validation=dict(status='PASS',kind='Independent numeric projection, not Unity Play',growthValues=91,growthXpComparisons=3001,
        schedules=len(results)+len(sweep),replayedActivities=480*(len(results)+len(sweep)),
        limitations=['All required unlocks assumed available after delay; no fabricated relationship/trust gains',
            'No optional/Core reward or friend/explore XP; no paid gear/book/setup costs',
            'Current catalog only one WORK/12 LEARN; future planned work may change economic paths',
            '2/1/1 and4/2/2 are proposals, not imported',
            'RequireDecision: reject positive XP exceeding2700; reached100 stat stops earning'],
        sources={name:hashlib.sha256((ROOT/name).read_bytes()).hexdigest() for name in files},
        primaryOnlyLearningBound={str(g):math.floor((480*22+g)/82) for g in (0,60)},
        maximalObservedMixedStamina=max(x['values'][0] for x in sweep),
        minimalObservedMixedStamina=min(x['values'][0] for x in sweep))
    (OUT/'verification.json').write_text(json.dumps(validation,ensure_ascii=False,indent=2),encoding='utf-8')
    print(json.dumps(validation,ensure_ascii=False,indent=2))
    for r in summary:
        if r['startGold']==0:print(r['name'],r['weights'],r['training'],r['learning'],r['work'],r['rest'],r['values'],r['gold'],r['capReachedAtActivity'])

if __name__=='__main__': main()
