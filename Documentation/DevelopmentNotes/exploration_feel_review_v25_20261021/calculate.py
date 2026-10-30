"""Review only. Reuse v21 source-audited reference; never access player saves."""
import sys,json,pathlib,statistics,hashlib
ROOT=pathlib.Path(__file__).resolve().parent
sys.path.insert(0,str(ROOT.parent/'exploration_balance_v21_20261021'))
import verify_balance_model as model
cases=[]
for region in ('W1','E2','S2'):
 for stat in (10,14,15,20):
  for card in (False,True):
   rows=[model.one(seed,72,stat,region,'first_turn_222' if card else 'match_no_card',True) for seed in range(1,3001)]
   cases.append(dict(region=region,all9stats=stat,card222_first_turn_each_encounter=card,seeds=3000,
    mean_hours=statistics.fmean(r[1] for r in rows),mean_items=statistics.fmean(r[4] for r in rows),
    normal_return=sum(r[7]=='TimedReturn' for r in rows)/len(rows),
    faint=sum(r[7].startswith('Faint') for r in rows)/len(rows),
    retreat=sum(r[7]=='Retreat' for r in rows)/len(rows),
    at_least_2=sum(r[4]>=2 for r in rows)/len(rows),at_least_3=sum(r[4]>=3 for r in rows)/len(rows),
    median_items=statistics.median(r[4] for r in rows),
    p90_items=sorted(r[4] for r in rows)[2699],
    actual_day_encounters=24*sum(r[0] for r in rows)/sum(r[1] for r in rows)))
source=pathlib.Path('D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts')
hashes={str(p.relative_to(source)):hashlib.sha256(p.read_bytes()).hexdigest() for p in (source/'Runtime/ExplorationSlotSession.cs',source/'State/ExplorationProgressState.cs',source/'Runtime/MemoryCombatSession.cs')}
result=dict(status='OFFLINE_REVIEW_NOT_UNITY_PLAYTEST',samples=72000,seeds='1..3000 per condition; half0 slot0',hours=72,
 assumptions=['All nine stats equal, synthetic sensitivity inputs; not demonstrated natural growth.', 'Correct acting axis every turn. Card equipped when enabled, fresh once each encounter, used turn1.', 'Camp before margin rounds to zero; no early high-margin camping.', 'One item/discovery; production schema3 encounter rates and outcome precedence.', 'Retreat/faint preserve items. Probability >=3 is item readiness, not hand-in or normal completion.'],
 source_sha256=hashes,cases=cases)
(ROOT/'measurement.json').write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8')
for c in cases:
 print(c['region'],c['all9stats'],int(c['card222_first_turn_each_encounter']),round(c['normal_return']*100,1),round(c['mean_items'],2),round(c['at_least_3']*100,1))
