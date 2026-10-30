import json, collections
from pathlib import Path
p=Path(__file__).resolve().parent
a=json.loads((p/'activities_inventory.json').read_text(encoding='utf-8'))
c=json.loads((p/'core_inventory.json').read_text(encoding='utf-8'))
print(json.dumps(dict(activityKeys=list(a['activities'][0]),sampleActivity=a['activities'][-1],
    battleStages=dict(collections.Counter(r.get('stage')for r in c['demo_battle'])),battleTail=c['demo_battle'][-1],
    books=a['books'],memory=a['memoryCards'],counts=a['counts']),ensure_ascii=True))
