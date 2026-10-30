"""Same480slots/XP: prioritize one memory before widening six relationships."""
from collections import Counter
import copy
import hashlib
import json
from pathlib import Path
import statistics
import campaign_model as m
from run_campaign import make_plan, distribution

HERE=Path(__file__).resolve().parent

def main():
    sources=[HERE/'solve_life_curriculum_results.json',HERE/'campaign_model.py',HERE/'run_campaign.py']
    before={str(p):hashlib.sha256(p.read_bytes()).hexdigest() for p in sources}
    case=copy.deepcopy(next(c for c in m.read(sources[0])['cases'] if c['id']=='normal_insight3_rel6'))
    case['id']='normal_insight3_rel6_early_memory'
    # Two visits to unused providers are redirected to the same first-memory NPC.
    # This changes no activity count, XP, cost or affinity tariff. Meeting all13
    # villagers was an old witness condition, not a user-imposed requirement.
    transferred=[]
    for row in case['curriculum_counts']:
        if row['mode']=='visit' and row['owner'] in ['브나야','다비다'] and not transferred.count(row['owner']):
            transferred.append(row['owner']);row['owner']='뵈뵈';row['name']='방문_뵈뵈'
    assert len(transferred)==2
    plan=make_plan(case,m.read(HERE/'resource_schedule_support.json'),0,first_memory='뵈뵈')
    assert len(plan['actions'])==480
    runs=[m.Campaign(20261020+k,lesson_stars=2,adaptive_training=True).replay(plan) for k in range(64)]
    summary={'id':plan['id'],'runs':64,'first_memory_priority':'뵈뵈','visit_redirected_from':transferred,
             'same_slot_count':480,'same_mode_counts':plan['mode_counts'],
             'goal_stats_runs':sum(all(r['final']['stats'][i]==100 for i in [3,4,5]) for r in runs),
             'six_relations_runs':sum(all(r['final']['affinity'][n]==100 for n in plan['relation_targets']) for r in runs),
             'cap_count':distribution([r['final']['cap_count'] for r in runs]),
             'card_count':distribution([r['final']['npc_cards'] for r in runs]),
             'first_card_sequence':distribution([min(c['sequence'] for c in r['card_awards']) for r in runs if r['card_awards']]),
             'priority_card_sequence':distribution([next(c['sequence'] for c in r['card_awards'] if c['npc']=='뵈뵈') for r in runs if any(c['npc']=='뵈뵈' for c in r['card_awards'])]),
             'priority_card_awarded_runs':sum(any(c['npc']=='뵈뵈' for c in r['card_awards']) for r in runs),
             'first_card_year_counts':dict(Counter(min(r['card_awards'],key=lambda c:c['sequence'])['year'] for r in runs if r['card_awards']))}
    median=summary['first_card_sequence']['median']
    rep=min(runs,key=lambda r:abs(min(c['sequence'] for c in r['card_awards'])-median))
    output={'date':'2026-10-20','status':'CONDITIONAL_ORDERING_SENSITIVITY_NOT_OPTIMALITY',
            'summary':summary,'representative':rep,'plan':plan,
            'source_sha256':before,'sources_unchanged':before=={str(p):hashlib.sha256(p.read_bytes()).hexdigest() for p in sources},
            'limits':['Separate ordering/visit-allocation variant; not a change to primary campaign tables.',
                      'No extra XP or higher affinity gain, no new card condition. Same lesson2star mapping and proposed adaptive training.',
                      'Visited-all13 requirement is relaxed only for two unused providers. It is not a player constraint.',
                      'Different ordering changes encounter profiles and quest timing; observed seed frequencies are conditional, not human play rates.']}
    assert output['sources_unchanged']
    (HERE/'early_memory_sensitivity.json').write_text(json.dumps(output,ensure_ascii=False,indent=2),encoding='utf-8')
    print(json.dumps(summary,ensure_ascii=True),flush=True)

if __name__=='__main__':main()
