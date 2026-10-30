"""Chronological witnesses for reallocated v9 five-year activity counts.

The aggregate optimizer's per-year NPC/course allocations are not retained:
the ordering heuristic preserves FIVE-YEAR exact counts and this limitation
is recorded in the output, rather than claiming the annual MILP was replayed.
"""
import copy
import hashlib
import json
from pathlib import Path
from replay_curriculum_v9 import WholeHalfCampaign, m, distribution, OLD, HERE
from run_campaign import make_plan


def main():
    inputs=[HERE/'curriculum_audit.json', HERE/'curriculum_proposal.json',
            OLD/'resource_schedule_support.json', Path(__file__).resolve()]
    manifest={str(p):hashlib.sha256(p.read_bytes()).hexdigest() for p in inputs}
    cases=m.read(inputs[0])['aggregate_v9_capacity']['cases']
    selected=['v9_normal_insight3_relation6_old7_terrain',
              'v9_tight_five_excluding_KNOW_old7_terrain']
    summaries=[];plans=[];representatives=[];seed_results=[]
    for name in selected:
        case=copy.deepcopy(next(c for c in cases if c['id']==name))
        candidates=[make_plan(case,m.read(inputs[2]),k) for k in range(4)]
        plan=min(candidates,key=lambda p:len(p['preflight_unresolved_slots']))
        plans.append(plan)
        runs=[WholeHalfCampaign(20261020+k,lesson_stars=1,adaptive_training=True).replay(plan)
              for k in range(32)]
        indices=[m.STATS.index(s) for s in plan['targets']]
        goal=lambda r:all(r['final']['stats'][i]==100 for i in indices)
        rel=lambda r:all(r['final']['affinity'][n]==100 for n in plan['relation_targets'])
        summary=dict(plan_id=name,targets=plan['targets'],mode_counts=plan['mode_counts'],runs=32,
                     goal_stats_runs=sum(goal(r) for r in runs),
                     goal_relations_runs=sum(rel(r) for r in runs) if plan['relation_targets'] else None,
                     both_runs=sum(goal(r) and rel(r) for r in runs),
                     cap_count=distribution([r['final']['cap_count'] for r in runs]),
                     card_count=distribution([r['final']['npc_cards'] for r in runs]),
                     per_stat_ranges={s:[min(r['final']['stats'][i] for r in runs),
                                         max(r['final']['stats'][i] for r in runs)] for i,s in enumerate(m.STATS)},
                     min_gold=min(a['gold_after'] for r in runs for a in r['actions']),
                     min_energy=min(a['energy_left'] for r in runs for a in r['actions']),
                     executed_counts=[r['counts'] for r in runs])
        summaries.append(summary)
        representatives.append(runs[0])
        for r in runs:seed_results.append(dict(plan_id=name,seed=r['seed'],final=r['final'],counts=r['counts']))
        print(json.dumps({k:v for k,v in summary.items() if k!='executed_counts'},ensure_ascii=True),flush=True)
    assert manifest=={str(p):hashlib.sha256(p.read_bytes()).hexdigest() for p in inputs}
    out=dict(status='CONDITIONAL_REORDERED_FIVE_YEAR_WITNESS_NOT_ANNUAL_OR_UNITY_PROOF',date='2026-10-20',
             runs=len(seed_results),summaries=summaries,plans=plans,representatives=representatives,
             seed_results=seed_results,source_sha256=manifest,sources_unchanged=True,
             limits=['Preserves each candidate five-year activity count, not the MILP per-year NPC/course allocation.',
                     'Ordering may repair locked activities to visit before confirmation and choose adaptive fixed16XP training.',
                     'No optional cooperative activity or extra XP; all v9 replay assumptions remain applicable.',
                     'Does not prove first-year podium targets, festival championships, all39quests or a global optimum.'])
    (HERE/'reallocated_chronology.json').write_text(json.dumps(out,ensure_ascii=False,indent=2),encoding='utf-8')


if __name__=='__main__':main()
