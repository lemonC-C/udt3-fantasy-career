"""Build explicit test-world schedule from existing approved situation definitions; no source lines changed."""
from pathlib import Path
import json,uuid
root=Path(__file__).resolve().parents[1]
assets=root/'Assets/_UDT3'
defs=[]
for folder in ['RoutineSituationTests','Npc13SituationTests']:
    for p in (assets/'Resources'/folder).glob('*.json'):
        defs.append(json.loads(p.read_text(encoding='utf-8-sig')))
assert len(defs)==73
entries=[]
for npc in sorted({d['npcId'] for d in defs}):
    for micro in [False,True]:
        group=sorted([d for d in defs if d['npcId']==npc and d.get('choiceFree',False)==micro],key=lambda d:d['sceneId'])
        for i,d in enumerate(group):
            entries.append(dict(sceneId=d['sceneId'],contentVersion=d['contentVersion'],confirmedText=d['situationText'],cycleIndex=i,cycleLength=len(group)))
out=assets/'Resources/RoutineAutomaticTestProfile.json'
out.write_text(json.dumps(dict(schemaVersion=1,purpose='EXPLICIT_TEST_WORLD_ONLY',entries=entries),ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
src=assets/'Scripts/Editor/Npc13SituationPlayTestMenu.cs'
new=src.read_text(encoding='utf-8-sig').replace('Npc13Situation','Npc13Automatic').replace('npc13_stage0_slot0','npc13_auto_slot0').replace('13 NPC Stage0 통합 테스트 실행','13 NPC 대화 자동 선정 테스트 실행')
(src.parent/'Npc13AutomaticPlayTestMenu.cs').write_text(new,encoding='utf-8')
scene=assets/'Scenes/Npc13SituationPlayTest.unity'
new=scene.read_text(encoding='utf-8-sig').replace('m_Name: Npc13SituationPlayTest','m_Name: Npc13AutomaticPlayTest').replace('npc13_stage0_slot0','npc13_auto_slot0').replace('  enableNpc13SituationTest: 1','  enableNpc13SituationTest: 1\n  enableRoutineAutomaticTest: 1')
(scene.parent/'Npc13AutomaticPlayTest.unity').write_text(new,encoding='utf-8')
for p in [out,src.parent/'Npc13AutomaticPlayTestMenu.cs',scene.parent/'Npc13AutomaticPlayTest.unity',assets/'Scripts/Debug/RoutineAutomaticTestProfile.cs',assets/'Scripts/Runtime/RoutineDialogueAutoSelector.cs']:
    meta=Path(str(p)+'.meta')
    if not meta.exists():meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n',encoding='utf-8')
print('Automatic test profile: 73 approved situation snapshots, separate scene/save slot.')
