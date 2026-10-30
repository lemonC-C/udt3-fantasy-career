"""One new2training+terrain/carry capacity test; preserves primary results.

Also independently checks campaign summary arithmetic and replays the stored
early-memory plan for its64declared seeds. Writes only its matching JSON.
"""
from __future__ import annotations
from collections import Counter, defaultdict
import hashlib
import importlib.util
import json
from pathlib import Path
import statistics
import sys

sys.dont_write_bytecode=True
HERE=Path(__file__).resolve().parent
OUTPUT=HERE/'exploration_training_supply_sensitivity.json'
PRIMARY=HERE/'solve_life_curriculum_results.json'


def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()


def load_module(name,path):
    spec=importlib.util.spec_from_file_location(name,path)
    module=importlib.util.module_from_spec(spec);sys.modules[name]=module;spec.loader.exec_module(module)
    return module


def distribution(values):
    xs=sorted(values);n=len(xs)
    return {'minimum':xs[0],'p10':xs[int((n-1)*.1)],'median':statistics.median(xs),
            'p90':xs[int((n-1)*.9)],'maximum':xs[-1],'mean':statistics.mean(xs)}


def close(actual,expected):
    if isinstance(expected,dict):
        assert set(actual)==set(expected),(set(actual),set(expected))
        for k,v in expected.items():close(actual[k],v)
    elif isinstance(expected,(list,tuple)):
        assert len(actual)==len(expected)
        for a,b in zip(actual,expected):close(a,b)
    elif isinstance(expected,(int,float)) and expected is not None:
        assert abs(actual-expected)<1e-9,(actual,expected)
    else:assert actual==expected,(actual,expected)


def audit_campaign(data,solver):
    groups=defaultdict(list)
    for row in data['seed_results']:
        groups[row['plan_id'],row['lesson_stars'],row['adaptive_training']].append(row)
        f=row['final']
        assert len(f['xp'])==len(f['stats'])==9
        assert all(0<=x<=1305 for x in f['xp'])
        assert f['stats']==[solver.stat_from_xp(x) for x in f['xp']]
        assert sum(f['xp'])+f['cap_waste_xp']==f['total_awarded_xp']
        assert f['cap_count']==sum(s==100 for s in f['stats'])
        assert f['npc_cards']==sum(a==100 for a in f['affinity'].values())
        assert sum(n for k,n in row['counts'].items() if k.startswith('completed_'))+row['counts'].get('skipped_faint',0)==480
    for summary in data['summaries']:
        rows=groups[summary['plan_id'],summary['lesson_stars'],summary['adaptive_training']]
        assert len(rows)==summary['runs']==64
        assert sorted(r['seed'] for r in rows)==list(range(20261020,20261084))
        targets=[data['stat_order'].index(s) for s in summary['targets']]
        stat_ok=lambda r:all(r['final']['stats'][i]==100 for i in targets)
        rel_ok=lambda r:all(r['final']['affinity'][n]==100 for n in summary['relation_targets'])
        assert sum(stat_ok(r) for r in rows)==summary['goal_stats_runs']
        if summary['relation_targets']:assert sum(rel_ok(r) for r in rows)==summary['goal_relations_runs']
        else:assert summary['goal_relations_runs'] is None
        assert sum(stat_ok(r) and rel_ok(r) for r in rows)==summary['both_goals_runs']
        mappings={'cap_count':lambda r:r['final']['cap_count'],
                  'npc_card_count':lambda r:r['final']['npc_cards'],
                  'completed_quests':lambda r:r['final']['completed_quests'],
                  'gold':lambda r:r['final']['gold'],
                  'awarded_xp':lambda r:r['final']['total_awarded_xp'],
                  'skipped_faint':lambda r:r['counts'].get('skipped_faint',0),
                  'lesson_replaced_by_visit':lambda r:r['counts'].get('trust_lesson_gate',0),
                  'budget_replacements':lambda r:sum(r['counts'].get(k,0) for k in ['insufficient_gold','insufficient_half_energy'])}
        for key,getter in mappings.items():close(distribution([getter(r) for r in rows]),summary[key])
        close([statistics.mean(r['final']['stats'][i] for r in rows) for i in range(9)],summary['final_stat_means'])
    assert len(groups)==12 and len(data['seed_results'])==768
    assert sum(sum(e['xp']) for e in data['events'])==930
    hashes={str(p):{'recorded':h,'current':sha(Path(p)),'matches':sha(Path(p))==h} for p,h in data['source_sha256'].items()}
    assert all(r['matches'] for r in hashes.values())
    return {'status':'PASS','seed_records':768,'summary_groups_recomputed':12,
            'goals_distributions_stat_means_and_slot_XP_state_sums':'PASS',
            'source_hashes':hashes,'replayed_primary_768_here':False,
            'scope':'Arithmetic/state conservation checked from stored768records; underlying chronology/engine implementation not independently reimplemented.'}


def audit_early(data,campaign,primary_plans):
    plan=data['plan'];runs=[]
    for seed in range(20261020,20261084):
        result=campaign.Campaign(seed,lesson_stars=2,adaptive_training=True).replay(plan)
        runs.append(result)
    summary=data['summary']
    expected={'goal_stats_runs':sum(all(r['final']['stats'][i]==100 for i in [3,4,5]) for r in runs),
              'six_relations_runs':sum(all(r['final']['affinity'][n]==100 for n in plan['relation_targets']) for r in runs),
              'cap_count':distribution([r['final']['cap_count'] for r in runs]),
              'card_count':distribution([r['final']['npc_cards'] for r in runs]),
              'first_card_sequence':distribution([min(c['sequence'] for c in r['card_awards']) for r in runs if r['card_awards']]),
              'priority_card_sequence':distribution([next(c['sequence'] for c in r['card_awards'] if c['npc']=='뵈뵈') for r in runs if any(c['npc']=='뵈뵈' for c in r['card_awards'])]),
              'priority_card_awarded_runs':sum(any(c['npc']=='뵈뵈' for c in r['card_awards']) for r in runs),
              'first_card_year_counts':dict(Counter(str(min(r['card_awards'],key=lambda c:c['sequence'])['year']) for r in runs if r['card_awards']))}
    for k,v in expected.items():close(v,summary[k])
    original=next(p for p in primary_plans['plans'] if p['id']=='normal_insight3_rel6')
    assert Counter(a['mode'] for a in original['actions'])==Counter(a['mode'] for a in plan['actions'])
    def choices(p):return Counter((a['name'],a['mode'],a['owner'],tuple(a['xp'])) for a in p['actions'])
    before,after=choices(original),choices(plan)
    removed=list((before-after).elements());added=list((after-before).elements())
    assert len(removed)==len(added)==2
    assert all(a[1]=='visit' for a in removed+added)
    assert {a[2] for a in removed}=={'브나야','다비다'} and all(a[2]=='뵈뵈' for a in added)
    hashes={str(p):{'recorded':h,'current':sha(Path(p)),'matches':sha(Path(p))==h} for p,h in data['source_sha256'].items()}
    assert all(r['matches'] for r in hashes.values())
    date=campaign.CALENDAR[132]
    return {'status':'PASS','independent_readonly_replays':64,'recomputed_summary_fields':expected,
            'same480_mode_counts_and_exactly2visit_recipient_changes':'PASS','first_card_sequence133_calendar_row':date,
            'source_hashes':hashes,
            'limits':['Reuses the same campaign implementation, not an independent mechanics engine.',
                      'The2unused-provider first visits are removed: early sensitivity relaxes the all13visited witness condition; this is declared, not a new player restriction.',
                      'Same tariff/mode counts do not mean identical realized XP or Gold: changed order, wages byyear, exploration time/encounters can change them.',
                      '64seed frequencies describe this declared plan/model; not measured human accuracy or a global optimality proof.']}


def main():
    campaign_path=HERE/'campaign_results.json';early_path=HERE/'early_memory_sensitivity.json'
    inputs=[PRIMARY,HERE/'solve_life_curriculum.py',campaign_path,early_path,HERE/'campaign_model.py',HERE/'run_campaign.py',HERE/'campaign_plans.json']
    before={p:p.read_bytes() for p in inputs}
    primary=json.loads(before[PRIMARY].decode('utf-8'))
    solver=load_module('v8_new_training_supply_solver',HERE/'solve_life_curriculum.py')
    catalog_path=solver.OLD/'math/curriculum_milp_results.json'
    routes_path=solver.OLD/'routes/route_calculations.json'
    events_path=solver.OLD/'math/common_event_three_caps_verification.json'
    for p in (catalog_path,routes_path,events_path):before[p]=p.read_bytes()
    catalog=json.loads(before[catalog_path].decode('utf-8'))
    options=solver.make_options(catalog['catalog_old_training'])
    added_training=[o for o in catalog['catalog_new_training'] if o['name'].startswith('신규_')]
    assert [o['xp'] for o in added_training]==[[8,4,4,0,0,0,0,0,0],[0,0,0,4,4,8,0,0,0]]
    options += [{**o,'owner':None} for o in added_training]
    carry=primary['exploration_supply_sensitivity']['added_option']
    options.append(carry)
    quarters={n:int(v*4) for n,v in primary['scene_affinity_by_npc'].items()}
    case=solver.solve_case('tight6_new2training_terrain_carry_capacity','tight',list(range(6)),options,
                           json.loads(before[routes_path].decode('utf-8')),
                           json.loads(before[events_path].decode('utf-8'))['fixed_event_catalog'],quarters,False)
    print(json.dumps({k:case.get(k) for k in ['id','minimum_target_deficit_xp','final_stats','cap_waste_xp']},ensure_ascii=True),flush=True)
    sys.path.insert(0,str(HERE));campaign=load_module('v8_campaign_readonly_audit',HERE/'campaign_model.py')
    campaign_audit=audit_campaign(json.loads(before[campaign_path].decode('utf-8')),solver)
    early_audit=audit_early(json.loads(before[early_path].decode('utf-8')),campaign,
                            json.loads(before[HERE/'campaign_plans.json'].decode('utf-8')))
    result={'date':'2026-10-20','status':'ONE_SEPARATE_CAPACITY_SENSITIVITY_AND_READONLY_CAMPAIGN_SUMMARY_AUDIT',
            'primary_results_unchanged':True,'stat_order':solver.STATS,'case':case,
            'comparison_minimum_target_deficit_xp':{'old7_terrain_only':847,'old7_terrain_plus_carry':427,
                                                   'new9_terrain_plus_carry':case.get('minimum_target_deficit_xp')},
            'additional_existing_proposals':{'training':added_training,'exploration_carry':carry},
            'campaign_summary_audit':campaign_audit,'early_memory_replay_audit':early_audit,
            'limits':['NoXPunitincrease:training16,exploration24,total8610,480slots,common930,actual8work/12proposedmentor/providerfirstvisitconstraintsunchanged.',
                      'This capacity model does not enforce year2release; new2training options are usable in any year here. The campaign comparison separately releases adaptive choice fromyear2.',
                      'No actual mentor/Trust/book unlock,physicalcarrying availability,itemweight,region/calendar/resourceorcombatfeasibilityproof.',
                      'This is one new capacity condition, not a change to primary5case/static or adaptive campaign results.'],
            'read_only_source_sha256':{str(p):hashlib.sha256(b).hexdigest() for p,b in before.items()}}
    for p,b in before.items():assert p.read_bytes()==b,p
    OUTPUT.write_text(json.dumps(result,ensure_ascii=False,indent=2,allow_nan=False),encoding='utf-8')
    json.loads(OUTPUT.read_text(encoding='utf-8'))
    assert sha(PRIMARY)==hashlib.sha256(before[PRIMARY]).hexdigest()
    print(json.dumps({'capacity_deficit':case.get('minimum_target_deficit_xp'),'campaign_audit':'PASS768records12groups',
                      'early_memory_audit':'PASS64replays','primary_sha_unchanged':sha(PRIMARY)},ensure_ascii=True))


if __name__=='__main__':main()
