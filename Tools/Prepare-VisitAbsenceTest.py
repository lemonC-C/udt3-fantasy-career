from pathlib import Path
import uuid
root=Path(__file__).resolve().parent.parent
editor=root/'Assets/_UDT3/Scripts/Editor'
for name in ['RoutineVisitFactsAudit.cs','NpcAutomaticAudit.cs','Npc13Stage0Audit.cs','NpcFirstVisitAudit.cs','RoutineDialogueAudit.cs','DialogueRehearsalAudit.cs','RoutineSituationAudit.cs']:
    p=editor/name
    s=p.read_text(encoding='utf-8-sig')
    s=s.replace('CurrentSaveVersion==10','CurrentSaveVersion==11').replace('CurrentSaveVersion == 10','CurrentSaveVersion == 11')
    s=s.replace('migrated.SaveVersion==10','migrated.SaveVersion==RunState.CurrentSaveVersion')
    s=s.replace('SaveVersion:10','SaveVersion:11').replace('SaveVersion 10','SaveVersion 11')
    if name=='RoutineSituationAudit.cs':
        s=s.replace('Replace("\\"saveVersion\\":10",','Replace("\\"saveVersion\\":"+RunState.CurrentSaveVersion,')
    if name=='RoutineDialogueAudit.cs':
        s=s.replace('\\\\s*10','\\\\s*'+str(11))
    p.write_text(s,encoding='utf-8')
p=root/'Assets/_UDT3/Scenes/NpcVisitAbsencePlayTest.unity'
s=(p.parent/'Npc13AutomaticPlayTest.unity').read_text(encoding='utf-8-sig')
s=s.replace('Npc13AutomaticPlayTest','NpcVisitAbsencePlayTest').replace('npc13_auto_slot0.json','npc_absence_slot0.json')
s=s.replace('  enableRoutineAutomaticTest: 1','  enableRoutineAutomaticTest: 1\n  enableVisitAbsenceTest: 1')
p.write_text(s,encoding='utf-8')
p=editor/'NpcVisitAbsencePlayTestMenu.cs'
s=(editor/'Npc13AutomaticPlayTestMenu.cs').read_text(encoding='utf-8-sig')
s=s.replace('Npc13AutomaticPlayTestMenu','NpcVisitAbsencePlayTestMenu').replace('Npc13AutomaticPlayTest','NpcVisitAbsencePlayTest').replace('Npc13AutomaticMenu','NpcVisitAbsenceMenu')
s=s.replace('npc13_auto_slot0.json','npc_absence_slot0.json').replace('13 NPC 대화 자동 선정 테스트 실행','방문 헛걸음 테스트 실행 (첫 활동 부재)')
p.write_text(s,encoding='utf-8')
for p in (root/'Assets/_UDT3').rglob('*'):
    if p.is_file() and p.suffix in ['.cs','.unity'] and not Path(str(p)+'.meta').exists():
        Path(str(p)+'.meta').write_text('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n',encoding='utf-8')
