from pathlib import Path
import json,re
root=Path('Assets/_UDT3');html=Path('C:/Users/미디어사역자/Downloads/FF/udt_activity_planning_v09.html').read_text(encoding='utf-8')
roles=[('HERBALIST','약초사','뵈뵈','OBSERVATION','관찰','DRY_HERBS'),('TAILOR','재봉사','다비다','CRAFT','재주','MENDING_ASSIST'),('STOREKEEPER','창고지기','요안나','INTUITION','예측','DELIVERY_SORT'),('MERCHANT','시장상인','루디아','INTUITION','예측','STALL_ASSIST'),('INNKEEPER','여관주인','마르다','EMPATHY','공감','ROOM_TABLE_PREP'),('MUSICIAN','악사','로다','CREATIVITY','창의','PERFORMANCE_PREP'),('SCRIBE','서기관','바룩','KNOWLEDGE','지식','DOCUMENT_COPY')]
def quote(s):return json.dumps(s,ensure_ascii=False)
def v9(role):
 block=html[html.index('const WORKDEF'):html.index('const LEARNDEF')]
 return json.loads(re.search(r'"'+role+r'":(\[[^\n]+\])',block).group(1))
voice=html[html.index('const WORKVOICE'):html.index('const TRAINVOICE')]
a=root/'Data/System/ActivityPlanCatalog.asset';s=a.read_text(encoding='utf-8-sig');r=root/'Data/System/LifeResources_Prototype.asset';rs=r.read_text(encoding='utf-8-sig');cards=[];bindings=[];report=[]
for npc,role,name,stat,label,suffix in roles:
 aid='ACT_WORK_'+npc+'_'+suffix;title,_,desc=v9(role)
 v=re.search(r'"'+role+r'":\{[^\n]+res:(\[[^\n]+\])\}',voice).group(1)
 texts=json.loads(v)
 # The approved NPC task revision narrows herb classification to drying work under Phoebe's judgement.
 if npc=='HERBALIST':
  title='약초 말리기';desc='종류는 내가 나눠뒀어.';texts=['뵈뵈: 이제 잎 사이로 바람은 들어가네.\n뵈뵈: 어디까지 말랐는지는 내가 마저 볼게.']
 cards.append(f'''  - activityId:
      value: {aid}
    modeId:
      value: WORK
    primaryStatId:
      value: STAT_{stat}
    displayName: {quote(title)}
    primaryStatLabel: {quote(label)}
    primaryXp: 10
    familiarityGain: 2
    ownerNpcId:
      value: NPC_{npc}
    description: {quote(desc)}
    requirementKind: 4
    requiredEvidenceId:
      value: ACT_VISIT_{npc}
    lockReason: {quote(name+'와 실제 만남 이후 다음 반달부터 가능')}
    unlockHint: {quote(name+'와 일반 방문 대화를 마치면 다음 반달부터 선택할 수 있어요.')}
    resultDefinition:
      rule: 4
      selectionKey: work:{npc.lower()}:basic
      bands:
      - key: result
        texts:
'''+''.join('        - '+quote(t)+'\n' for t in texts))
 bindings.append(f'''  - activityId:
      value: {aid}
    ownerNpcId:
      value: NPC_{npc}
    efficiencyStatId:
      value: STAT_{stat}
    overrideGold: 0
    goldDelta: 0
''')
 report.append({'activityId':aid,'npcId':'NPC_'+npc,'npc':name,'title':title,'stat':'STAT_'+stat,'xp':10,'familiarityGain':2,'source':'PHOEBE-T1 revision' if npc=='HERBALIST' else 'Owner approved activity planning v09 WORKDEF/WORKVOICE','resultTexts':texts})
s=s.replace('  cards:\n','  cards:\n'+''.join(cards),1);a.write_text(s,encoding='utf-8-sig')
rs=rs.replace('  cards:\n','  cards:\n'+''.join(bindings),1);r.write_text(rs,encoding='utf-8-sig')
Path('Tools/SecondHalfGuide_20261015/work-bindings.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
print('Added 7 work cards and resource bindings; kept existing Huram card unchanged')
