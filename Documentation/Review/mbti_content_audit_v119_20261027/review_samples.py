from pathlib import Path
import json, collections
p=Path(__file__).resolve().parent
d=json.loads((p/'dialogue_inventory.json').read_text(encoding='utf-8'))
c=json.loads((p/'core_inventory.json').read_text(encoding='utf-8'))
groups=collections.defaultdict(list)
for r in d['uniqueProductionChoices']:groups[r['questionId']].append(r)
balanced={pair:[] for pair in ('EI','SN','TF','JP')}
for q,rows in groups.items():
    sides={r['recommendedGameDraft'].get('side') for r in rows if r['recommendedGameDraft'].get('weight',0)>0}
    for pair in balanced:
        if set(pair)<=sides:balanced[pair].append(q)
samples=[]
for npc in ('NPC_CHIEF','NPC_TAILOR','NPC_BLACKSMITH','NPC_SCRIBE'):
    samples.extend([r for r in d['uniqueProductionChoices'] if r['npcId']==npc][:6])
out=dict(dialogueSummary=d['summary'],balancedDraftQuestions=balanced,
    samples=[{k:r[k] for k in ('choiceId','displayText','existing','recommendedGameDraft','optionalGameFlavorCandidate','proposalReason')}for r in samples],
    coreSummary=c['counts'],coreInference=c['existing_demo_inference'],coreOptions=c['current_demo_core']['options'][:4])
print(json.dumps(out,ensure_ascii=True))
