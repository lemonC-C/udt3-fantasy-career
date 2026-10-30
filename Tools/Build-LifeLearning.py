"""Approved v09 content with CURRENT costs and chief exception. No relationship rewards."""
import json, hashlib
from pathlib import Path
ROOT=Path(__file__).resolve().parents[1]
SOURCE=ROOT/'Tools/LifeCompletion_20261004/learn-v09-source.json'
d=json.loads(SOURCE.read_text(encoding='utf-8-sig'))
assert hashlib.sha256(Path(d['source']).read_bytes()).hexdigest()==d['sha256']
mapping={
 '약초사':('HERBALIST','IDENTIFY_HERBS'), '대장장이':('BLACKSMITH','FORGE_RING'),
 '재봉사':('TAILOR','MAKE_TRAVEL_BAG'), '마을경비':('GUARD','PATROL_ROUTE'),
 '창고지기':('STOREKEEPER','LOGISTICS'), '마부':('COACHMAN','CART_ROUTE'),
 '시장상인':('MERCHANT','TRADE_JUDGMENT'), '교관':('INSTRUCTOR','STAMINA_BASIC'),
 '사냥꾼':('HUNTER','READ_TRACKS'), '여관주인':('INNKEEPER','GUEST_OPERATIONS'),
 '악사':('MUSICIAN','COMPOSE_PERFORMANCE'), '서기관':('SCRIBE','COMPARE_RECORDS')}
stats=dict(체력='STAMINA',지식='KNOWLEDGE',재주='CRAFT',기민='AGILITY',관찰='OBSERVATION',직감='INTUITION',공감='EMPATHY',창의='CREATIVITY')
q=lambda s:json.dumps(s,ensure_ascii=False)
def with_particle(label):
 code=ord(label[-1])
 return label+('과' if 0xAC00<=code<=0xD7A3 and (code-0xAC00)%28 else '와')
cards=[]; bindings=[]; ledger=[]
for role,(npc,task) in mapping.items():
 title,stat,desc=d['learnDef'][role]; aid=f'ACT_LEARN_{npc}_{task}'; owner='NPC_'+npc
 results=d['learnResult'][role]
 stage=0 if npc=='INSTRUCTOR' else 2
 cards.append(f'''  - activityId:
      value: {aid}
    modeId:
      value: LEARN
    primaryStatId:
      value: STAT_{stats[stat]}
    displayName: {q(title)}
    primaryStatLabel: {q(stat)}
    primaryXp: 20
    ownerNpcId:
      value: {owner}
    description: {q(desc)}
    requirementKind: {3 if stage else 0}
    requiredRelationStage: {stage}
    lockReason: {q('믿고 맡기는 사이 이상 필요' if stage else '')}
    unlockHint: {q(with_particle(role)+' 충분히 익숙해지고 실제 신뢰를 쌓아야 배울 수 있어요.' if stage else '')}
    resultDefinition:
      rule: 4
      selectionKey: {q('learnResult:'+role)}
      occurrenceUpperBounds: []
      promotionStatThreshold: 0
      fatigueThresholds: []
      repeatText: {q(d['repeatFollow'])}
      bands:
      - key: result
        texts:
'''+''.join('        - '+q(x)+'\n' for x in results))
 bindings.append(f'''  - activityId:
      value: {aid}
    ownerNpcId:
      value: {owner}
    efficiencyStatId:
      value:
    overrideGold: 0
    goldDelta: 0
''')
 ledger.append(dict(activityId=aid,npcId=owner,sourceRole=role,title=title,statId='STAT_'+stats[stat],
     description=desc,requiredStage=stage,results=results,repeatText=d['repeatFollow']))
marker='  # LIFE-COMPLETION-LEARN-BEGIN\n'
for rel,rows in [('Assets/_UDT3/Data/System/ActivityPlanCatalog.asset',cards),('Assets/_UDT3/Data/System/LifeResources_Prototype.asset',bindings)]:
 p=ROOT/rel; before=p.read_text(encoding='utf-8-sig').split(marker)[0].split('  - activityId:\n      value: ACT_LEARN_HERBALIST_IDENTIFY_HERBS')[0].rstrip()+'\n'
 p.write_text(before+''.join(rows),encoding='utf-8')
out=dict(status='ADOPTED_UNDER_OWNER_IMPLEMENTATION_DELEGATION_20261004',authority=d['sourceAuthority'],
 sourceSha256=d['sha256'],cards=ledger,heldChief=d['chiefRestriction'],
 voicePolicy='Prior-work dialogue not auto-connected. Exact result prose and repeat lesson text only. No new dialogue or relationship rewards.')
(ROOT/'Tools/LifeCompletion_20261004/learning-content-ledger.json').write_text(json.dumps(out,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
print('12 learning cards, 24 exact results, source hash verified; chief held; runtime IDs adopted under delegation.')
