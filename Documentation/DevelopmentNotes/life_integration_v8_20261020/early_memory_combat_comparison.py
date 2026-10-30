"""Paired seed comparison of proposed NPC cards on the early-memory plan."""
import hashlib
import json
from pathlib import Path
import statistics
import campaign_model as m

HERE=Path(__file__).resolve().parent

def main():
    path=HERE/'early_memory_sensitivity.json'
    before=hashlib.sha256(path.read_bytes()).hexdigest()
    plan=m.read(path)['plan']
    rows=[]
    for k in range(64):
        results={use:m.Campaign(20261020+k,npc_cards_enabled=use,lesson_stars=2,adaptive_training=True).replay(plan) for use in [False,True]}
        row={'seed':20261020+k}
        for use,name in [(False,'return_only'),(True,'npc_cards_usable')]:
            r=results[use]
            row[name]={'caps':r['final']['cap_count'],'npc_cards':r['final']['npc_cards'],
                       'quests':r['final']['completed_quests'],'retreat':r['counts'].get('battle_Retreat',0),
                       'faint':r['counts'].get('battle_Faint',0),'skipped':r['counts'].get('skipped_faint',0),
                       'combat_loss':sum(o['battle']['composure_lost'] for o in r['outings'] if o['battle']),
                       'battle_card_uses':sum(o['battle']['cards_used'] for o in r['outings'] if o['battle'])}
        rows.append(row)
    summary={'runs_per_arm':64,'plan_id':plan['id'],
             'different_final_or_battle_metrics_seeds':sum(r['return_only']!=r['npc_cards_usable'] for r in rows),
             'per_arm':{name:{key:statistics.mean(r[name][key] for r in rows) for key in rows[0][name]} for name in ['return_only','npc_cards_usable']}}
    output={'date':'2026-10-20','status':'PAIRED_CONDITIONAL_ORDERING_MODEL_NOT_PLAYER_WIN_RATE',
            'summary':summary,'rows':rows,'source_sha256':{str(path):before},
            'sources_unchanged':hashlib.sha256(path.read_bytes()).hexdigest()==before,
            'limits':['Only combat usability changes; affinity100 acquisition remains in both arms.',
                      'Highest-needed card heuristic, eight equipped in acquisition order, correct cue interpretation, v7 three-cycle enemies.',
                      'Equal seed/per-activity random streams; changed travel/quest state can change later observations. No general causal or optimal-card claim.']}
    assert output['sources_unchanged']
    (HERE/'early_memory_combat_comparison.json').write_text(json.dumps(output,ensure_ascii=False,indent=2),encoding='utf-8')
    print(json.dumps(summary,ensure_ascii=True))

if __name__=='__main__':main()
