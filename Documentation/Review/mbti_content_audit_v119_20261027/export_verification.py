from pathlib import Path
import json,sys
p=Path(__file__).resolve().parent
d=json.loads((p/'dialogue_inventory.json').read_text(encoding='utf-8'))
a=json.loads((p/'activities_inventory.json').read_text(encoding='utf-8'))
c=json.loads((p/'core_inventory.json').read_text(encoding='utf-8'))
effective=[c['current_demo_core']]+[x for x in c['scheduled_catalog_definitions']if x['event_id']!='EV_CORE_C01']
kind=sys.argv[1]
if kind=='dialogue': rows=[dict(id=r['choiceId'],text=r['displayText'])for r in d['uniqueProductionChoices']]
elif kind=='activities': rows=[dict(id=r['activityId'],text=r['name'])for r in a['activities']]
elif kind=='current_core':rows=[dict(id=r['id'],text=r['text'])for r in c['current_demo_core']['options']+c['demo_battle']]
elif kind=='systems':rows=[dict(id='',text=r['label'])for r in a['system_actions']]
elif kind=='auxiliary':rows=[dict(id=r['questId'],text=r['title'])for r in a['quests']]+[dict(id=r['mapId'],text=r['name'])for r in a['explorationMaps']]+[dict(id=r['sceneId'],text=r['sceneId'])for r in d['dialogueFiles']if r['runtimeLoaded']]
elif kind.startswith('full_core_'):
    start=(int(kind[-1])-1)*6
    rows=[dict(id=r['id'],text=r['text'])for e in effective[start:start+6]for r in e['options']]
elif kind=='tests':rows=[dict(id=r['choiceId'],text=r['displayText'])for r in d['testOnlyChoices']]
else:raise ValueError(kind)
print(json.dumps(rows,ensure_ascii=True))
