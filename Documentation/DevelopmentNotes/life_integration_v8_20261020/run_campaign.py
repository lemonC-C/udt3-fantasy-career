"""Build explicit 480-slot orders and replay v8 conditional campaign cases."""
from collections import Counter, defaultdict
import copy
import hashlib
import json
from pathlib import Path
import random
import statistics
import time
import campaign_model as m

HERE=Path(__file__).resolve().parent

def make_plan(case,resource,seed=0,first_memory=None):
    rng=random.Random(seed)
    catalog={}
    counts=Counter()
    for row in case['curriculum_counts']:
        key=row['name']
        catalog[key]={k:row[k] for k in ['name','mode','owner','xp']}
        counts[key]+=row['count']
    original=counts.copy()
    refs=[a['mode'] for h in resource['profiles'][case['route']]['same_annual_counts_resource_only_reschedule']['schedule'] for a in h['actions']]
    assert len(refs)==480 and sum(counts.values())==480
    used=Counter();desired=Counter();aff=Counter();visited={};gold=fatigue=0
    books=False;actions=[];failed=[]
    relation_targets=(['이드로','가이오','뵈뵈','바룩','요안나','루디아'] if case.get('relation_six_constraint') else [])
    for row,reference in zip(m.CALENDAR,refs):
        if row['position']==1:energy_left=100-10*sum(fatigue>=t for t in [30,60,80])
        desired[reference]+=1
        needs=Counter()
        for key,n in counts.items():
            opt=catalog[key]
            if n and opt['mode'] in ['work','learn']:needs[opt['owner']]+=n
        candidates=[]
        for key,n in counts.items():
            if not n:continue
            opt=catalog[key];mode=opt['mode'];owner=opt['owner']
            if m.ENERGY[mode]>energy_left:continue
            price=60 if mode=='learn' else 5 if mode=='friend' else 0
            if gold<price:continue
            if mode in ['work','learn'] and (owner not in visited or visited[owner]>=row['global_half']):continue
            if mode=='train' and any(word in key for word in ['서책','둘러보기']) and not books:continue
            score=8*(used[mode]+1-desired[mode])
            if mode=='visit':
                if owner not in visited and needs[owner]:score-=100+needs[owner]
                elif owner in relation_targets:score-=max(0,100-aff[owner])*.15
                elif owner not in visited:score-=3
                if owner==first_memory and aff[owner]<92:score-=45
            if mode in ['work','learn']:
                score+=aff[owner]*.005
                if owner==first_memory and aff[owner]<92:score-=45
            after_fatigue=max(0,min(100,fatigue+(m.WORK[owner][1] if mode=='work' else m.FATIGUE[mode])))
            if row['position']==4:score+=max(0,after_fatigue-25)*.03
            score+=rng.random()*.3
            candidates.append((score,key))
        if not candidates:
            # Preserve an exact proposed plan even if this ordering heuristic
            # fails a preflight constraint; replay records the real replacement.
            key=min((k for k,n in counts.items() if n),key=lambda k:(catalog[k]['mode']!=reference,k))
            failed.append({'sequence':row['sequence'],'mode':catalog[key]['mode']})
        else:key=min(candidates)[1]
        opt=catalog[key].copy();mode=opt['mode'];owner=opt['owner']
        counts[key]-=1;used[mode]+=1;actions.append(opt)
        energy_left=max(0,energy_left-m.ENERGY[mode])
        if mode=='visit':visited.setdefault(owner,row['global_half']);aff[owner]+=4
        elif mode=='work':gold+=(m.WORK[owner][0]*m.WAGE_YEAR[row['year']-1]+50)//100;aff[owner]+=2
        elif mode=='learn':gold-=60;aff[owner]+=4
        elif mode=='friend':gold-=5
        fatigue=max(0,min(100,fatigue+(m.WORK[owner][1] if mode=='work' else m.FATIGUE[mode])))
        if not books and gold>=50:gold-=50;books=True
    assert not any(counts.values())
    assert Counter(a['name'] for a in actions)==original
    return {'id':case['id'],'route':case['route'],'targets':case['targets'],
            'relation_targets':relation_targets,'actions':actions,'planner_seed':seed,
            'planner':'global fixed curriculum counts ordered against a numeric mode reference; no trust/loot future peeking',
            'preflight_unresolved_slots':failed,
            'aggregate_capacity_final_stats':case['final_stats'],
            'aggregate_capacity_total_xp':case['total_xp'],
            'mode_counts':dict(used)}

def compact(result):
    return {k:v for k,v in result.items() if k not in ['actions','outings','quest_gates','quest_handoffs']}

def distribution(values):
    s=sorted(values);n=len(s)
    return {'minimum':s[0],'p10':s[int((n-1)*.1)],'median':statistics.median(s),
            'p90':s[int((n-1)*.9)],'maximum':s[-1],'mean':statistics.mean(s)}

def main():
    began=time.monotonic()
    inputs=[HERE/'solve_life_curriculum_results.json',HERE/'npc_memory_cards_proposal.json',
            HERE/'resource_schedule_support.json',HERE/'campaign_model.py',
            m.OUT/'exploration_v6_20261020/map_plan.json',m.OUT/'exploration_v6_20261020/quests_catalog.json',
            m.OUT/'combat_exploration_v7_20261020/balance_proposal.json',
            m.OUT/'combat_exploration_v7_20261020/combat_balance_calculate.py']
    manifest={str(p):hashlib.sha256(p.read_bytes()).hexdigest() for p in inputs}
    cases=m.read(inputs[0])['cases'];resources=m.read(inputs[2])
    wanted=['normal_insight3_rel6','life_insight3_base']
    tight=[c for c in cases if c['route']=='tight' and c.get('all_targets_reach100') and len(c.get('targets',[]))==5]
    if tight:wanted.append(tight[0]['id'])
    selected=[next(c for c in cases if c['id']==key) for key in wanted]
    plans=[]
    for case in selected:
        best=None
        for seed in range(12):
            plan=make_plan(case,resources,seed)
            if best is None or len(plan['preflight_unresolved_slots'])<len(best['preflight_unresolved_slots']):best=plan
            if not plan['preflight_unresolved_slots']:break
        plans.append(best)
    (HERE/'campaign_plans.json').write_text(json.dumps({'status':'proposed explicit curriculum orders','plans':plans},ensure_ascii=False,indent=2),encoding='utf-8')
    representatives=[];summaries=[];controls=[];seed_results=[]
    for plan in plans:
        # Controls still apply actual named income, budgets and visit gates.
        for gate in [0,1,2]:
            result=m.Campaign(20261020,combat_enabled=False,lesson_stars=gate).replay(plan)
            controls.append({'control':'no encounter; lesson threshold is a stated mapping scenario',**compact(result)})
        for gate,adaptive in [(1,False),(2,False),(1,True),(2,True)]:
            runs=[]
            for k in range(64):
                seed=20261020+k
                result=m.Campaign(seed,lesson_stars=gate,adaptive_training=adaptive).replay(plan)
                runs.append(result)
                seed_results.append({'plan_id':plan['id'],'lesson_stars':gate,'adaptive_training':adaptive,'seed':seed,
                                     'final':result['final'],'counts':result['counts']})
            targets=[m.STATS.index(t) for t in plan['targets']]
            success=sum(all(r['final']['stats'][i]==100 for i in targets) for r in runs)
            relation_success=sum(all(r['final']['affinity'][n]==100 for n in plan['relation_targets']) for r in runs) if plan['relation_targets'] else None
            both=sum(all(r['final']['stats'][i]==100 for i in targets) and all(r['final']['affinity'][n]==100 for n in plan['relation_targets']) for r in runs)
            summary={'plan_id':plan['id'],'route':plan['route'],'targets':plan['targets'],
                     'relation_targets':plan['relation_targets'],'lesson_stars':gate,'adaptive_training':adaptive,'runs':len(runs),
                     'goal_stats_runs':success,'goal_relations_runs':relation_success,'both_goals_runs':both,
                     'cap_count':distribution([r['final']['cap_count'] for r in runs]),
                     'npc_card_count':distribution([r['final']['npc_cards'] for r in runs]),
                     'completed_quests':distribution([r['final']['completed_quests'] for r in runs]),
                     'gold':distribution([r['final']['gold'] for r in runs]),
                     'awarded_xp':distribution([r['final']['total_awarded_xp'] for r in runs]),
                     'skipped_faint':distribution([r['counts'].get('skipped_faint',0) for r in runs]),
                     'lesson_replaced_by_visit':distribution([r['counts'].get('trust_lesson_gate',0) for r in runs]),
                     'budget_replacements':distribution([sum(r['counts'].get(s,0) for s in ['insufficient_gold','insufficient_half_energy']) for r in runs]),
                     'final_stat_means':[statistics.mean(r['final']['stats'][i] for r in runs) for i in range(9)]}
            summaries.append(summary)
            representative=min(runs,key=lambda r:(abs(r['final']['cap_count']-summary['cap_count']['median']),abs(r['final']['npc_cards']-summary['npc_card_count']['median']),r['seed']))
            representatives.append(representative)
            print(json.dumps({'plan':plan['id'],'gate':gate,'adaptive':adaptive,'caps':summary['cap_count'],'cards':summary['npc_card_count'],'goals':success,'both':both},ensure_ascii=True),flush=True)
        # One paired seeded comparison, explicitly not an optimal-card study.
        for cards in [False,True]:
            result=m.Campaign(20261020,npc_cards_enabled=cards,lesson_stars=1).replay(plan)
            controls.append({'control':'same seed; proposed NPC cards usable' if cards else 'same seed; only ReturnDay usable',**compact(result)})
    after={str(p):hashlib.sha256(p.read_bytes()).hexdigest() for p in inputs}
    assert after==manifest
    result={'date':'2026-10-20','status':'CONDITIONAL_PLANNING_CAMPAIGN_NOT_UNITY_VALIDATION',
            'stat_order':m.STATS,'model':'same480slot plan,real named wages/fatigue,quest stock and sequential gates,affinity100cards,v7battle',
            'seed_scope':{'seeds':64,'first':20261020,'stochastic':'encounters,escape,three cycle order,enemy pool/k,finds,chests','human_error':'none; correct current cue assumed'},
            'summaries':summaries,'controls':controls,'representatives':representatives,'seed_results':seed_results,
            'events':m.EVENTS,'source_sha256':manifest,'sources_unchanged':True,
            'limits':['This is a fixed-order witness/heuristic comparison, not a global life-plan optimum or measured human success rate.',
                      'All field24XP uses the existing terrain-observation vector; no extra requestXP. Alternate transport allocation is separate capacity sensitivity.',
                      'All named XP curricula and nine-stat progression are redesign proposals, not current production rewards.',
                      'Lesson0/1/2star scenarios do not establish equivalence with current legacy RelationStage2; free Dido lesson vector is a redesign proposal.',
                      'Book budget50 is a reserved mixed-shop price assumption; purchase location/time and exact statutory curriculum gates need authored design.',
                      'Scene timing/cast/XP are the declared synthetic common930 control; C19/C20 have unassigned cast and no invented affinity. No optional270.',
                      'Auto hand-in uses no additional slot/XP; NPC presence and travel in town are simplified. KO defers hand-in and event scenes.',
                      'Exploration early combat stops receive24XP times elapsed activity fraction (largest-remainder integer split), a new operating proposal.',
                      'New outings start at full field margin. Life energy/fatigue remain distinct; camp does not refund activity energy32.',
                      'Proposed NPC100cards are fixed representative5point imprints. ReturnDay222capture/equip is assumed; no actual production acquisition asserted.',
                      'Combat3cycleorder only; no all1218 bridge or actor Special effects. No Core forced combat simulation.',
                      'Equipment, paid expedition preparation and prize/gift money are excluded. Chest income is once per chest per run, never repeatable.'],
            'elapsed_seconds':time.monotonic()-began}
    (HERE/'campaign_results.json').write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8')
    print(json.dumps({'plans':len(plans),'seeded_campaigns':len(seed_results),'representatives':len(representatives),'seconds':result['elapsed_seconds']},ensure_ascii=True),flush=True)

if __name__=='__main__':main()
