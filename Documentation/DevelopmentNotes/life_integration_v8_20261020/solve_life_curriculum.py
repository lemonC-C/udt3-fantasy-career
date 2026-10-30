"""v8 aggregate/year-count curriculum feasibility; no runtime/source writes.

Fixed Primary1305, A annual mode counts, common930 fixed control rewards,
old7training, actual8work owners,12proposed mentor rewards excluding Idro,
old3friend rewards, and exactly one existing exploration vector. Gates,
actual wages/budgets, combat, delivery chronology are NOT solved here.
"""
from __future__ import annotations

import hashlib
import importlib.util
import itertools
import json
from pathlib import Path
import sys
import warnings

sys.dont_write_bytecode = True
sys.path.insert(0, 'D:/CodexData/tmp/udt_growth_math_deps')
import numpy as np
from scipy.optimize import Bounds, LinearConstraint, milp

HERE = Path(__file__).resolve().parent
ROOT = HERE.parent.parent
OLD = ROOT / 'output/growth_redesign_20261020'
OUTPUT = HERE / 'solve_life_curriculum_results.json'
STATS = ['STA', 'AGI', 'DEX', 'KNOW', 'OBS', 'PRED', 'EMP', 'LEAD', 'CREA']
NPCS = ['이드로', '가이오', '뵈뵈', '브나야', '바룩', '요안나', '루디아', '마르다', '후람', '다비다', '디도', '에단', '로다']
TARGET_RELATIONS = ['이드로', '가이오', '뵈뵈', '바룩', '요안나', '루디아']
WORK_WAGE = {'후람':14, '바룩':11, '다비다':12, '뵈뵈':12, '요안나':13, '루디아':13, '마르다':12, '로다':11}
WAGE_YEAR = [100, 108, 116, 124, 132]
CAP = 1305


def stat_from_xp(xp: int) -> int:
    stat = 10
    while stat < 100 and xp >= 6 + (stat - 10) // 5:
        xp -= 6 + (stat - 10) // 5
        stat += 1
    return stat


def wage_without_efficiency(owner: str, year: int) -> int:
    return (WORK_WAGE[owner] * WAGE_YEAR[year - 1] + 50) // 100


def make_options(catalog: list[dict]) -> list[dict]:
    rows = []
    for old in catalog:
        mode, name = old['mode'], old['name']
        owner = name.split('_')[0] if mode in ('work', 'learn') else None
        include = mode in ('train', 'friend', 'home') or (mode == 'work' and owner in WORK_WAGE) or (
            mode == 'learn' and owner != '이드로') or name == '탐방_지형관측'
        if include:
            rows.append({'name':name, 'mode':mode, 'owner':owner, 'xp':old['xp']})
    rows += [{'name':f'방문_{npc}', 'mode':'visit', 'owner':npc, 'xp':[0]*9} for npc in NPCS]
    assert sum(r['mode'] == 'train' for r in rows) == 7
    assert sum(r['mode'] == 'work' for r in rows) == 8
    assert sum(r['mode'] == 'learn' for r in rows) == 12
    assert sum(r['mode'] == 'friend' for r in rows) == 3
    assert [r['xp'] for r in rows if r['mode'] == 'explore'] == [[4,0,0,0,12,8,0,0,0]]
    assert not any(r['mode'] == 'request' for r in rows)
    return rows


def solve_case(case_id: str, route: str, targets: list[int], options: list[dict],
               routes: dict, events: list[dict], scene_quarters: dict,
               relation_six: bool = False) -> dict:
    annual = []
    for old in routes['A']['profiles'][route]['annual_slots']:
        row = dict(old)
        row['explore'] += row.pop('request')
        annual.append(row)
    n, n_target = len(options), len(targets)
    nx = 5 * n
    provider_start = nx + n_target + 9
    size = provider_start + len(NPCS)
    objective = np.zeros(size)
    objective[nx:nx+n_target] = 1_000_000
    objective[nx+n_target:provider_start] = 100
    for year in range(1, 6):
        for j, opt in enumerate(options):
            if opt['mode'] == 'work':
                objective[(year-1)*n+j] = -.01 * wage_without_efficiency(opt['owner'], year)
    constraints, lows, highs = [], [], []
    def add(row, low=-np.inf, high=np.inf):
        constraints.append(row); lows.append(low); highs.append(high)
    for year, counts in enumerate(annual):
        assert sum(counts.values()) == 96
        for mode, count in counts.items():
            row = np.zeros(size)
            row[year*n:(year+1)*n] = [int(o['mode'] == mode) for o in options]
            add(row,count,count)
    event_xp = np.array([sum(e['xp'][s] for e in events) for s in range(9)], dtype=int)
    for pos, stat in enumerate(targets):
        row = np.zeros(size)
        row[:nx] = [options[i % n]['xp'][stat] for i in range(nx)]
        row[nx+pos] = 1
        add(row,CAP-event_xp[stat])
    for stat in range(9):
        row = np.zeros(size)
        row[:nx] = [options[i % n]['xp'][stat] for i in range(nx)]
        row[nx+n_target+stat] = -1
        add(row,high=CAP-event_xp[stat])
    for npc_index, npc in enumerate(NPCS):
        row = np.zeros(size)
        row[:nx] = [int(options[i % n]['mode'] == 'visit' and options[i % n]['owner'] == npc) for i in range(nx)]
        if relation_six:
            add(row.copy(),1)
        else:
            # Only actual work/learning providers need a first visit in base
            # routes. All13firstvisits is a distinct normal relation6 test.
            row[provider_start+npc_index] = -1
            add(row,0)
            provider = np.zeros(size)
            provider[:nx] = [int(options[i % n]['mode'] in ('work','learn') and options[i % n]['owner'] == npc) for i in range(nx)]
            provider[provider_start+npc_index] = -480
            add(provider,high=0)
    upper_bounds=np.full(size,np.inf)
    upper_bounds[provider_start:]=1
    if relation_six:
        for npc in TARGET_RELATIONS:
            row = np.zeros(size)
            row[:nx] = [({'visit':16,'work':8,'learn':16}.get(options[i % n]['mode'],0)
                          if options[i % n]['owner'] == npc else 0) for i in range(nx)]
            # Final supply check only. Three earned handovers add2+3+4=9;
            # no claim that these rewards occur before thresholds/deliveries.
            add(row,400-scene_quarters[npc]-36)
    with warnings.catch_warnings():
        warnings.filterwarnings('ignore',message='Unrecognized options detected.*')
        result = milp(objective, integrality=np.ones(size),
                      bounds=Bounds(np.zeros(size),upper_bounds),
                      constraints=LinearConstraint(np.array(constraints),np.array(lows),np.array(highs)),
                      options={'time_limit':25,'mip_rel_gap':0,'threads':1,'random_seed':0})
    out = {'id':case_id,'route':route,'targets':[STATS[s] for s in targets],
           'target_indices':targets,'relation_six_constraint':relation_six,
           'first_visit_rule':'all13atleast1' if relation_six else 'actualworkorlearningprovidersonlyatleast1',
           'optimizer_status':int(result.status),'optimizer_message':result.message,
           'witness_found':result.x is not None,'annual_mode_counts':annual,
           'scope':'Aggregate/year-count feasibility only; no chronology,resource-budget,Trust/book unlock or actual delivery/combat proof.'}
    if result.x is None:
        return out
    chosen = np.rint(result.x[:nx]).astype(int).reshape(5,n)
    rows, activity, wages = [], np.zeros(9,dtype=int), 0
    affinity = {npc:{'visit':0,'work':0,'learn':0} for npc in NPCS}
    for y in range(5):
        for j, opt in enumerate(options):
            count = int(chosen[y,j])
            if not count:
                continue
            rows.append({'year':y+1,**opt,'count':count})
            activity += count*np.array(opt['xp'])
            if opt['mode'] == 'work':
                wages += count*wage_without_efficiency(opt['owner'],y+1)
            if opt['owner'] in affinity and opt['mode'] in ('visit','work','learn'):
                affinity[opt['owner']][opt['mode']] += count
        for mode,count in annual[y].items():
            assert sum(int(chosen[y,j]) for j,o in enumerate(options) if o['mode'] == mode) == count
    total = activity+event_xp
    deficits = {STATS[s]:max(0,CAP-int(total[s])) for s in targets}
    waste = sum(max(0,int(x)-CAP) for x in total)
    assert len(rows)>0 and sum(r['count'] for r in rows)==480
    expected_total = routes['A']['profiles'][route]['activity_xp_total']+930
    assert int(sum(total)) == expected_total
    affinity_rows=[]
    for npc,counts in affinity.items():
        if relation_six or counts['work'] or counts['learn']:
            assert counts['visit']>=1
        direct=4*counts['visit']+2*counts['work']+4*counts['learn']
        available=direct+scene_quarters[npc]/4
        final_if_three_delivered=min(100,available+9)
        if relation_six and npc in TARGET_RELATIONS:
            assert final_if_three_delivered>=100
        affinity_rows.append({'npc':npc,**counts,'scene_affinity':scene_quarters[npc]/4,
                              'direct_affinity':direct,'affinity_before_handovers':available,
                              'max_final_if_three_actual_handovers':final_if_three_delivered,
                              'handovers_required_and_chronology_unverified':True})
    out.update({'minimum_target_deficit_xp':sum(deficits.values()) if result.status==0 else None,
                'incumbent_target_deficit_xp':sum(deficits.values()),'target_deficits':deficits,
                'all_targets_reach100':not any(deficits.values()),'mip_gap':float(result.mip_gap),
                'activity_xp':int(sum(activity)),'event_xp':930,'total_xp':int(sum(total)),
                'raw_xp_by_stat':total.tolist(),'final_stats':[stat_from_xp(min(CAP,int(x))) for x in total],
                'final_cap_count':int(sum(x>=CAP for x in total)),'cap_waste_xp':int(waste),
                'work_income_without_stat_efficiency_or_costs':wages,
                'curriculum_counts':rows,'npc_contact_totals':affinity_rows})
    return out


def main():
    files=[OLD/'math/curriculum_milp_results.json',OLD/'math/common_event_three_caps_verification.json',
           OLD/'routes/route_calculations.json',ROOT/'output/exploration_affinity_v2_20261020/affinity_calculate.py']
    before={p:p.read_bytes() for p in files}
    catalog=json.loads(before[files[0]].decode('utf-8'))
    common=json.loads(before[files[1]].decode('utf-8'))
    routes=json.loads(before[files[2]].decode('utf-8'))
    spec=importlib.util.spec_from_file_location('v8_affinity_scenes_readonly',files[3])
    affinity=importlib.util.module_from_spec(spec);sys.modules[spec.name]=affinity;spec.loader.exec_module(affinity)
    scenes=affinity.scene_catalog(False)
    scene_quarters=dict(zip(affinity.NPCS,affinity.event_totals(scenes)))
    assert len(scenes)==54
    options=make_options(catalog['catalog_old_training'])
    events=common['fixed_event_catalog'];assert sum(e['total'] for e in events)==930
    previous=json.loads(OUTPUT.read_text(encoding='utf-8')) if OUTPUT.exists() else {}
    historical=previous.get('historical_all13_constraint_cases',previous.get('cases',[]))
    cases=[];tight5_candidates=[]
    todo=[('normal_insight3_base','normal',[3,4,5],False),
          ('tight_physical_insight6_base','tight',list(range(6)),False),
          ('life_insight3_base','life',[3,4,5],False)]
    todo += [(f'tight_best5_exclude_{STATS[s]}','tight',[t for t in range(6) if t!=s],False) for s in range(6)]
    todo += [('normal_insight3_rel6','normal',[3,4,5],True)]
    for case_id,route,targets,rel in todo:
        row=solve_case(case_id,route,targets,options,routes,events,scene_quarters,rel)
        if case_id.startswith('tight_best5'):
            tight5_candidates.append(row)
            if len(tight5_candidates)==6:
                feasible=[r for r in tight5_candidates if r.get('witness_found')]
                if feasible:
                    best=min(feasible,key=lambda r:(r['incumbent_target_deficit_xp'],r['cap_waste_xp'],-r['work_income_without_stat_efficiency_or_costs']))
                    best={**best,'selected_exclusion_case_id':best['id'],'id':'tight_physical_insight5_best'}
                    cases.append(best)
                else:
                    cases.append({'id':'tight_physical_insight5_best','route':'tight','witness_found':False,'reason':'Allsixpossibleexcludedtargetcasesinfeasibleunderactual-providerfirstvisitconstraints'})
        else:
            cases.append(row)
        print(json.dumps({k:row.get(k) for k in ['id','witness_found','minimum_target_deficit_xp','final_stats','cap_waste_xp']},ensure_ascii=False),flush=True)
        # Save progressive complete-case results for the parent scheduler.
        output={'date':'2026-10-20','status':'v8 aggregate initial-proposal feasibility, not full life simulation',
                'stat_order':STATS,'cap_xp':CAP,'catalog':options,'cases':cases,
                'historical_all13_constraint_cases':historical,
                'tight5_exclusion_candidates':[{'id':r['id'],'targets':r['targets'],'witness_found':r.get('witness_found'),
                                               'minimum_target_deficit_xp':r.get('minimum_target_deficit_xp'),
                                               'final_stats':r.get('final_stats'),'cap_waste_xp':r.get('cap_waste_xp')} for r in tight5_candidates],
                'event_catalog_common930':events,'scene_catalog_affinity_sample':scenes,
                'scene_affinity_by_npc':{n:q/4 for n,q in scene_quarters.items()},
                'objective':'Lexicographic-scale:targetdeficit1e6,capwaste100,thenminus.01timesrealownerwagewithoutstatefficiency. Modecountsfixed;actualGoldcosts/timingareexternal.',
                'limits':['OnlyexistingXPtotals/vectors,noXPboostsoradditionalrewards.',
                          'Base routes require a first visit only for NPCs actually used for work/learning. The normal relation6case additionally requiresall13firstvisits. Yearcountsarechoices,notavailablecalendarproof.',
                          'Learninguses12mentorrewardproposals,excludingIdro. Runtimefreebasicmentor isDido(NPC_INSTRUCTOR),notBenaiah;allothercurrentmentorsStage2+Trust. NoLPunlocktimingconstraints.',
                          'Allrequestslotsmergeintoexplore;singleexistingSTA4OBS12PRED8vector;handoverextraXP0/slot0assumption.',
                          'Common930eventsarefixedsyntheticcontrolvectors;fullopportunitiesassumed. Affinity54scenecastsareexplicitsamples.',
                          'Relation6finalsupplyincludesconditional3actualhandovers+9;30/60/90threshold/delivery/eventtimingnotprovedorprepaidbythisLP.',
                          'PositiveoptimaldeficitisexactmissingtargetXPunderthesefixedconstraints;foundpathisnotanactualinUnityplaythrough.'],
                'source_sha256':{str(p):hashlib.sha256(b).hexdigest() for p,b in before.items()}}
        best=[r for r in cases if r['id']=='tight_physical_insight5_best' and r.get('witness_found')]
        if best:
            choice=min(best,key=lambda r:(r['incumbent_target_deficit_xp'],r['cap_waste_xp'],-r['work_income_without_stat_efficiency_or_costs']))
            output['best_tight5_case_id']=choice['id']
        OUTPUT.write_text(json.dumps(output,ensure_ascii=False,indent=2,allow_nan=False),encoding='utf-8')
        json.loads(OUTPUT.read_text(encoding='utf-8'))
    for p,b in before.items():
        assert p.read_bytes()==b,p
    print('PASS:allmodecounts/480actions/fixedtotalXP/contactminimum/inputimmutability')


def carry_supply_sensitivity():
    """One additional parent-requested capacity condition; primary cases stay."""
    files=[OLD/'math/curriculum_milp_results.json',OLD/'math/common_event_three_caps_verification.json',
           OLD/'routes/route_calculations.json']
    before={p:p.read_bytes() for p in files}
    catalog=json.loads(before[files[0]].decode('utf-8'))
    common=json.loads(before[files[1]].decode('utf-8'))
    routes=json.loads(before[files[2]].decode('utf-8'))
    output=json.loads(OUTPUT.read_text(encoding='utf-8'))
    primary_snapshot=json.dumps(output['cases'],ensure_ascii=False,sort_keys=True)
    options=make_options(catalog['catalog_old_training'])
    added={'name':'탐방_의뢰품운반_공급민감도','mode':'explore','owner':None,
           'xp':[12,8,4,0,0,0,0,0,0]}
    assert sum(added['xp'])==24
    options.append(added)
    quarters={npc:int(points*4) for npc,points in output['scene_affinity_by_npc'].items()}
    case=solve_case('tight6_terrain_plus_fetch_carry_capacity','tight',list(range(6)),options,
                    routes,common['fixed_event_catalog'],quarters,False)
    output['exploration_supply_sensitivity']={
        'status':'Separate new parent research assumption; capacity comparison only, not primary replay',
        'base_scope':'Primary tight6deficit847 belongs to terrain-only fixed exploration rewards.',
        'added_option':added,'existing_terrain_vector':[4,0,0,0,12,8,0,0,0],
        'source_of_added_vector':'Unchanged old request_woodcarry STA12AGI8DEX4 reclassified as actual fetched-item carrying experience.',
        'unchanged':'Each outing remains24XP, same480slots/modecounts/common930/actual8work/12mentor/old7train/providerfirstvisits. NoextraXP ormanualminigame.',
        'unverified':'Actual item weight, regional carrying opportunities, acquisition/delivery timing, gates, resource/economy and combat are unvalidated. This is not a proven six-cap five-year playthrough.',
        'case':case}
    assert json.dumps(output['cases'],ensure_ascii=False,sort_keys=True)==primary_snapshot
    OUTPUT.write_text(json.dumps(output,ensure_ascii=False,indent=2,allow_nan=False),encoding='utf-8')
    json.loads(OUTPUT.read_text(encoding='utf-8'))
    for p,b in before.items():assert p.read_bytes()==b,p
    print(json.dumps({k:case.get(k) for k in ['id','minimum_target_deficit_xp','target_deficits','final_stats','cap_waste_xp']},ensure_ascii=False))


if __name__=='__main__':
    if '--sensitivity-only' not in sys.argv:
        main()
    carry_supply_sensitivity()
