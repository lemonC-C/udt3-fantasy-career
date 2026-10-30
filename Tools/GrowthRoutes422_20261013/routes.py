"""Expanded conditional route analysis, fixed training XP=4/2/2.
Does not write Assets, player saves or adopt numerical canon.
"""
import csv
import hashlib
import importlib.util
import itertools
import json
import pathlib
import random

OUT=pathlib.Path(__file__).resolve().parent
ROOT=OUT.parents[1]
spec=importlib.util.spec_from_file_location('previous_forecast',ROOT/'Tools/GrowthForecast_20261013/forecast.py')
base=importlib.util.module_from_spec(spec);spec.loader.exec_module(base)
LABELS=base.LABELS
WEIGHTS=[4,2,2]
LEARN_STATS=sorted({base.STATS.index(c['primaryStatId']['value'].removeprefix('STAT_'))
    for c in base.CAT['cards'] if c['modeId']['value']=='LEARN'})
assert LEARN_STATS==[0,1,2,3,4,5,7,8]

def advance(action,xp,gold,left,fatigue,year):
    dg,cost,df=base.effects(action,xp,year)
    return [x+d for x,d in zip(xp,base.reward(action,WEIGHTS))],gold+dg,left-cost,max(0,min(100,fatigue+df))

def eligible(action,xp,gold,left,year,cap_mode):
    dg,cost,df=base.effects(action,xp,year)
    return gold+dg>=0 and cost<=left and (cap_mode!='require_decision' or
        all(x+d<=2700 for x,d in zip(xp,base.reward(action,WEIGHTS))))

def run(config,start_gold=0,delay=0,rest_at=100,cap_mode='require_decision',seed=0):
    rng=random.Random(seed);xp=[0]*9;gold=start_gold;fatigue=0;counts={}
    actions=[];annual=[];cap_at={};cursor=0;train_cursor=0;learn_cursor=0
    train_set=config.get('train',[0]);learn_set=config.get('learn',[0])
    tp=config.get('train_parts',1);lp=config.get('learn_parts',0)
    cycle=['T']*tp+['L']*lp
    planned_min=config.get('min_counts')
    quota_used=[0]*7;fallbacks=0;cap_skips=0
    for half in range(120):
        budget=base.energy(fatigue);left=budget;year=half//24+1
        for slot in range(4):
            index=half*4+slot
            locked=index<delay
            wants_rest=locked or fatigue>=rest_at or (config.get('rest_last') and slot==3)
            if config.get('passive') and not (half%2==0 and slot==0):wants_rest=True
            if planned_min:
                candidates=sorted(range(7),key=lambda i:quota_used[i]/planned_min[i] if planned_min[i] else float('inf'))
                trains=['T'+str(i) for i in candidates if planned_min[i]]
            elif config.get('weakest_training'):
                # Greedy balancing only, not a proof of global optimality.
                order=sorted(train_set,key=lambda i:-sum(w/(xp[j]+100) for j,w in zip(base.GROUPS[i],WEIGHTS)))
                trains=['T'+str(i) for i in order]
            else:
                order=train_set[train_cursor%len(train_set):]+train_set[:train_cursor%len(train_set)]
                trains=['T'+str(i) for i in order]
            if config.get('weakest_learning'):
                order=sorted(learn_set,key=lambda i:(xp[i],i))
            else:
                order=learn_set[learn_cursor%len(learn_set):]+learn_set[:learn_cursor%len(learn_set)]
            learns=['L'+str(i) for i in order]
            wanted=('L' if rng.random()<config['probability'] else 'T') if 'probability' in config else cycle[cursor%len(cycle)]
            primary=trains if wanted=='T' else learns
            if wants_rest:priorities=['R']
            elif wanted=='T':priorities=primary+['R']
            else:
                # The intended T:L ratio refers to successful growth choices.
                # Funding work and necessary rests consume extra real slots.
                priorities=primary+['W']+(trains if config.get('fallback_training') else [])+['R']
            good=[a for a in priorities if eligible(a,xp,gold,left,year,cap_mode)]
            assert good
            action=good[0];fallbacks+=action!=priorities[0]
            if cap_mode=='require_decision' and not wants_rest:
                cap_skips+=sum(any(x+d>2700 for x,d in zip(xp,base.reward(a,WEIGHTS))) for a in primary)
            xp,gold,left,fatigue=advance(action,xp,gold,left,fatigue,year)
            assert gold>=0 and left>=0 and 0<=fatigue<=100
            actions.append(action);counts[action]=counts.get(action,0)+1
            if action.startswith('T'):
                train_cursor+=1;quota_used[int(action[1:])]+=1
            if action.startswith('L'):learn_cursor+=1
            if action.startswith(wanted):cursor+=1
            for i,x in enumerate(xp):
                if x>=2700:cap_at.setdefault(LABELS[i],index+1)
        if half%24==23:
            annual.append(dict(year=year,xp=list(xp),values=[base.value(x) for x in xp],gold=gold,fatigue=fatigue))
    assert sum(counts.values())==480
    summary=dict(name=config['name'],config=config,weights=WEIGHTS,startGold=start_gold,delaySlots=delay,
        restAt=rest_at,capMode=cap_mode,seed=seed,counts=counts,
        training=sum(n for a,n in counts.items() if a.startswith('T')),
        learning=sum(n for a,n in counts.items() if a.startswith('L')),
        work=counts.get('W',0),rest=counts.get('R',0),xp=xp,values=[base.value(x) for x in xp],
        gold=gold,fatigue=fatigue,capReachedAtActivity=cap_at,annual=annual,
        fallbacks=fallbacks,capSkippedCandidates=cap_skips,actions=actions)
    return summary

def configs():
    names=['맨몸','읽기','발놀림','매듭','관찰기록','대화회고','이야기·도안']
    result=[dict(name=f'수련 집중 {name}',train=[i],train_parts=1,learn_parts=0) for i,name in enumerate(names)]
    pairs=[('몸·발놀림',[0,2]),('읽기·관찰',[1,4]),('매듭·도안',[3,6]),('관찰·대화',[4,5]),('읽기·도안',[1,6]),('예측 보조 집중',[0,6])]
    result.extend(dict(name='수련 2종 '+n,train=t,train_parts=1,learn_parts=0) for n,t in pairs)
    result.extend([
        dict(name='수련 3종 지식·관찰·공감',train=[1,4,5],train_parts=1,learn_parts=0),
        dict(name='수련 7종 균등',train=list(range(7)),train_parts=1,learn_parts=0),
        dict(name='수련 7종 약한 능력 우선',train=list(range(7)),train_parts=1,learn_parts=0,weakest_training=True),
        dict(name='수련 8능력 최저값 최적 분배',train=list(range(7)),train_parts=1,learn_parts=0,min_counts=[96,0,51,99,0,99,102]),
        dict(name='소극적 수련 7종',train=list(range(7)),train_parts=1,learn_parts=0,passive=True),
        dict(name='수련 7종 매반달 휴식1',train=list(range(7)),train_parts=1,learn_parts=0,rest_last=True),
    ])
    result.extend(dict(name=f'배우기 집중 {LABELS[i]}',learn=[i],train_parts=0,learn_parts=1) for i in LEARN_STATS)
    result.extend(dict(name='배우기 '+n,learn=t,train_parts=0,learn_parts=1) for n,t in [
        ('2종 체력·기민',[0,2]),('2종 지식·창의',[1,7]),('2종 재주·창의',[3,7]),
        ('3종 지식·관찰·공감',[1,4,5]),('8능력 균등',LEARN_STATS)])
    result.append(dict(name='배우기 8능력 약한 능력 우선',learn=LEARN_STATS,train_parts=0,learn_parts=1,weakest_learning=True))
    for tp,lp in [(3,1),(1,1),(1,3)]:
        for suffix,t,l in [('체력 한 목표',[0],[0]),('재주 한 목표',[3],[3]),('창의 한 목표',[6],[7]),
            ('2목표 체력·재주',[0,3],[0,3]),('3목표 지식·관찰·공감',[1,4,5],[1,4,5]),
            ('수련7종·배움8능력',list(range(7)),LEARN_STATS)]:
            result.append(dict(name=f'수련:배움 {tp}:{lp} {suffix}',train=t,learn=l,train_parts=tp,learn_parts=lp))
    for p in [.25,.5,.75]:
        result.append(dict(name=f'자유 혼합 배움시도 {int(p*100)}%',train=list(range(7)),learn=LEARN_STATS,probability=p,
            train_parts=1,learn_parts=1,fallback_training=True,weakest_learning=True,weakest_training=True))
    return result

def main():
    base.validate_growth();cs=configs();representatives=[];n=0
    with (OUT/'runs.jsonl').open('w',encoding='utf-8') as raw:
        for config,start,delay,rest,cap in itertools.product(cs,[0,60],[0,24,48,96],[30,60,80,100],['require_decision','preserve_projection']):
            seeds=range(4) if 'probability' in config else [0]
            for seed in seeds:
                r=run(config,start,delay,rest,cap,seed);r['id']=n;n+=1
                raw.write(json.dumps(r,ensure_ascii=False,separators=(',',':'))+'\n')
                if start==0 and delay==0 and rest==100 and cap=='require_decision' and seed==0:
                    representatives.append({k:v for k,v in r.items() if k!='actions'})
        # Rich-money diagnostics isolate XP distribution from economic scarcity.
        # Not a legal zero-gold starting route or policy recommendation.
        for config in [dict(name='자금 충분 진단·배우기 한 능력',learn=[0],train_parts=0,learn_parts=1),
                       dict(name='자금 충분 진단·배우기 8능력',learn=LEARN_STATS,train_parts=0,learn_parts=1)]:
            r=run(config,30000,0,100,'require_decision');r['id']=n;n+=1
            r['fundingDiagnostic']=True;raw.write(json.dumps(r,ensure_ascii=False,separators=(',',':'))+'\n')
            representatives.append({k:v for k,v in r.items() if k!='actions'})
    (OUT/'representatives.json').write_text(json.dumps(representatives,ensure_ascii=False,indent=2),encoding='utf-8')
    with (OUT/'representatives.csv').open('w',encoding='utf-8-sig',newline='') as f:
        w=csv.writer(f);w.writerow(['경로','수련','배움','일','휴식']+LABELS+['잔액','100도달 활동번호'])
        for r in representatives:w.writerow([r['name'],r['training'],r['learning'],r['work'],r['rest']]+r['values']+[r['gold'],str(r['capReachedAtActivity'])])
    with (OUT/'annual.csv').open('w',encoding='utf-8-sig',newline='') as f:
        w=csv.writer(f);w.writerow(['경로','연차']+LABELS+['잔액'])
        for r in representatives:
            for a in r['annual']:w.writerow([r['name'],a['year']]+a['values']+[a['gold']])
    sources=list(json.loads((ROOT/'Tools/GrowthForecast_20261013/verification.json').read_text(encoding='utf-8'))['sources'])
    snapshot=dict(status='PARENT_CALCULATION_PASS_INDEPENDENT_REPLAY_PENDING',runs=n,activities=n*480,
        configs=len(cs),representatives=len(representatives),weights=WEIGHTS,
        sources={p:hashlib.sha256((ROOT/p).read_bytes()).hexdigest() for p in sources},
        limitations=['Conditional unlock availability, not full narrative/relationship schedule',
        'Training4/2/2 is an analysis assumption, not imported',
        'preserve_projection is a separately labelled counterfactual to current cap policy',
        'start30000 is a funding diagnostic only','No extra event XP, equipment or book purchase setup'])
    (OUT/'snapshot.json').write_text(json.dumps(snapshot,ensure_ascii=False,indent=2),encoding='utf-8')
    print(json.dumps({k:v for k,v in snapshot.items() if k!='sources'},ensure_ascii=False,indent=2))

if __name__=='__main__':main()
