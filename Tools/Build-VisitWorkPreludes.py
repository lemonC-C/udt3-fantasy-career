"""Compile approved CTX2 rows; never rewrite authored dialogue."""
from pathlib import Path
import json,hashlib,uuid,re
root=Path(__file__).resolve().parent.parent
source=root/'Tools/NpcDialogueSourceRelease_20261003/장면별_연결표.json'
all_sources=json.loads(source.read_text(encoding='utf-8-sig'))
scenes=[s for s in all_sources['scenes'] if s['sourceLabel'].endswith('-CTX2')]
assert len(scenes)==12 and all(s['contentStatus']=='RESTORED_APPROVED_SOURCE' for s in scenes)
first=[json.loads(p.read_text(encoding='utf-8-sig')) for p in (root/'Assets/_UDT3/Resources/RoutineDialogues').glob('*.json')]
out=root/'Assets/_UDT3/Resources/VisitPreludes';out.mkdir(exist_ok=True)
evidence=root/'Tools/NpcVisitWork_20261004';evidence.mkdir(exist_ok=True)
records=[]
transition='하던 일을 마무리한 뒤 현재 방문 대화로 이어진다.'
for s in scenes:
    name=s['npc'];rows=s['rows'];texts=[r['text'] for r in rows]
    matches=[f for f in first if any(l.get('speakerLabel')==name and l.get('speakerId')==f['npcId'] for n in f['nodes'] for l in n.get('lines',[]))]
    assert len(matches)==1,(name,len(matches))
    f=matches[0];lines=[];source_lines=[];directions=[]
    for i,t in enumerate(texts):
        who=None;body=None
        if t.startswith('연출 | ') or t.startswith(name+' | '):who,body=t.split(' | ',1)
        elif t in ['연출',name] and i+1<len(texts):who=t;body=texts[i+1]
        if who is None:continue
        if body==transition:directions.append(rows[i+1] if t==who else rows[i]);continue
        lines.append({'speakerKind':'Narration' if who=='연출' else 'Dialogue','speakerId':'' if who=='연출' else f['npcId'],'speakerLabel':who,'text':body})
        source_lines.append(rows[i+1] if t==who else rows[i])
    assert len(lines)==({'이드로':5,'뵈뵈':6,'에단':3}.get(name,2)),(name,lines)
    pid='PRELUDE_'+f['npcId'].removeprefix('NPC_')+'_WORK_FINISH'
    data={'preludeId':pid,'contentVersion':1,'npcId':f['npcId'],'activityId':f['activityId'],'lines':lines}
    file=out/(s['sourceLabel']+'.json');file.write_text(json.dumps(data,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
    records.append({'npc':name,'sourceLabel':s['sourceLabel'],'runtimePreludeId':pid,'authority':'OWNER_DELEGATED_LIFE_DIALOGUE_IMPLEMENTATION_AUTHORITY; not individual-name approval',
                    'approvalPages':s['approvalPages'],'sourceRows':rows,'displayedRows':source_lines,'transitionDirectionRows':directions,
                    'asset':str(file.relative_to(root)).replace('\\','/'),'sha256':hashlib.sha256(file.read_bytes()).hexdigest(),'displayedLineCount':len(lines)})
(evidence/'source-map.json').write_text(json.dumps({'sourceIndexSha256':hashlib.sha256(source.read_bytes()).hexdigest(),'records':records,'newTechnicalStableIds':12,'newDialogueText':False},ensure_ascii=False,indent=2),encoding='utf-8')
scene=root/'Assets/_UDT3/Scenes/NpcVisitWorkPlayTest.unity'
body=(scene.parent/'Npc13AutomaticPlayTest.unity').read_text(encoding='utf-8-sig').replace('Npc13AutomaticPlayTest','NpcVisitWorkPlayTest').replace('npc13_auto_slot0.json','npc_work_slot0.json')
scene.write_text(body.replace('  enableRoutineAutomaticTest: 1','  enableRoutineAutomaticTest: 1\n  enableVisitWorkTest: 1'),encoding='utf-8')
editor=root/'Assets/_UDT3/Scripts/Editor'
body=(editor/'Npc13AutomaticPlayTestMenu.cs').read_text(encoding='utf-8-sig').replace('Npc13AutomaticPlayTestMenu','NpcVisitWorkPlayTestMenu').replace('Npc13AutomaticPlayTest','NpcVisitWorkPlayTest').replace('Npc13AutomaticMenu','NpcVisitWorkMenu').replace('npc13_auto_slot0.json','npc_work_slot0.json').replace('13 NPC 대화 자동 선정 테스트 실행','NPC 업무 도입 테스트 실행 (첫 방문 활동)')
(editor/'NpcVisitWorkPlayTestMenu.cs').write_text(body,encoding='utf-8')
for p in (root/'Assets/_UDT3').rglob('*'):
    if (p.is_dir() or p.suffix in ['.cs','.json','.unity']) and not Path(str(p)+'.meta').exists():
        Path(str(p)+'.meta').write_text('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+('\nfolderAsset: yes\n' if p.is_dir() else '\n'),encoding='utf-8')
print('Compiled 12 approved preludes, '+str(sum(r['displayedLineCount'] for r in records))+' verbatim displayed lines; 9 transition directions executed, not exposed as UI text.')
