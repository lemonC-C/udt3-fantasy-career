from pathlib import Path
import json,os
OUT=Path(__file__).resolve().parents[1]
BASE=Path('N:/개인/0게임개발/UDT3/output/demo_route_validation_v20_20261021/routes_expected.json')
expected=json.loads(BASE.read_text(encoding='utf-8-sig'))['routes'][0]['halves']
files=['A0_all4_complete.save.json','A1_stable_result.save.json','A2_stable_result.save.json','A3_stable_result.save.json','A4_stable_result.save.json','A5_stable_result.save.json']
rows=[];checks=0
for h,name in enumerate(files):
 p=OUT/'validation/native_ui/visit'/name
 if not p.exists():rows.append(dict(half=h,status='NOT_YET_OBSERVED'));continue
 actual=json.loads(p.read_text(encoding='utf-8-sig'));e=expected[h];after=e['afterFourActivities'];fail=[]
 def check(ok,msg):
  global checks
  checks+=1
  if not ok:fail.append(msg)
 player=actual['playerState'];stats={i['statId']['value']:i for i in player['stats']}
 for stat,values in after['stats'].items():
  for key in ['value','xp']:check(stats[stat][key]==values[key],stat+':'+key)
 for key in ['gold','fatigue','energyBudgetCurrent']:check(player[key]==after[key],key)
 rel={x['npcId']['value']:x['familiarity']for x in actual['relationStates']['npcRelations']}
 for npc,v in after['affinity'].items():check(rel.get(npc,0)==v,'affinity:'+npc)
 settle=actual['lifeProgress']['settlement'];check(settle['nextSlotIndex']==4,'four settled')
 check(actual['lifeProgress']['activityIds']==e['activityIds'],'plan sequence')
 check(len(settle['receipts'])==4,'exact four receipts')
 for i,receipt in enumerate(settle['receipts']):
  activity=e['activities'][i];check(receipt['activityId']==activity['activityId'],'receipt activity')
  vec={receipt['statId']:receipt['awardedXp']} if receipt['statId'] else {}
  for ar in receipt['additionalStatReceipts']:vec[ar['statId']]=ar['awardedXp']
  exp={v['statId']:v['xp']for v in activity['executedXpVector']};check(vec==exp,'receipt XP vector')
  for key,field in [('gold','Gold'),('fatigue','Fatigue'),('energyBudgetCurrent','Energy')]:
   for side in ['before','after']:check(receipt['resources'][side+field]==activity['before' if side=='before' else 'afterActivityAndRequiredDialogueComplete'][key],'receipt resources '+side+field)
 check(actual['trustQuests']['completions']==[],'no synthetic quest completions')
 rows.append(dict(half=h,status='PASS' if not fail else 'MISMATCH',failures=fail,source=str(p)))
result=dict(scope='Actual fresh-game settlement snapshots compared with prior independent arithmetic for same six explicit activity plans. Source drift separately inventoried; a mismatch is not silently rebaselined. Includes updated revisit affinity expectation; no synthetic state.',checks=checks,halves=rows)
p=OUT/'natural_A_comparison.json';t=Path(str(p)+'.stage');t.write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8');os.replace(t,p)
print(json.dumps(result,ensure_ascii=False))
