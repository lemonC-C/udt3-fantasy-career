"""Import approved Stage0-and-above Micro base takes into the explicit situation test."""
import hashlib, json, uuid
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
SOURCE = ROOT / 'Tools/GaiusApprovedSources/Gaius_Micro_Visit_8_Dialogue_v1_0_LOCKED.txt'
EXPECTED = 'f6b2b3afb49a2ff9cae3d10dd2be4fe39e37b541eaf596d5d8db99624b564d7e'
assert hashlib.sha256(SOURCE.read_bytes()).hexdigest() == EXPECTED
rows = SOURCE.read_text(encoding='utf-8-sig').splitlines()
catalog = json.loads((ROOT/'Assets/_UDT3/Resources/DialogueRehearsal/GaiusCatalog.json').read_text(encoding='utf-8-sig'))
ledger = json.loads((ROOT/'Tools/GAIUS-ALL-STABLE-ID-ADDENDUM.json').read_text(encoding='utf-8-sig'))
assert ledger['status'] == 'OWNER_APPROVED'
approved = {e['id'] for e in ledger['entries']}
checked = []
for number in ('01', '02'):
    scene = next(s for s in catalog['scenes'] if s['sceneId'] == 'DLG_COACHMAN_MICRO_'+number)
    take = scene['takes'][0]
    assert len(take['nodes']) == 1 and not take['notice']
    node = take['nodes'][0]
    assert not node['choices'] and not node['nextNodeId'] and not node['notice']
    assert {scene['sceneId'], node['id']} <= approved
    lines = []
    for line in node['lines']:
        assert line['sourceFile'] == SOURCE.name and not line.get('whenChoiceId')
        assert rows[line['sourceLine']-1].split('|',1)[1].strip() == line['text']
        lines.append(dict(speakerKind='Narration' if line['speaker']=='연출' else 'Dialogue',
            speakerId='' if line['speaker']=='연출' else 'PLAYER' if line['speaker']=='나' else 'NPC_COACHMAN',
            speakerLabel='' if line['speaker']=='연출' else line['speaker'], text=line['text']))
        checked.append(line)
    data=dict(schemaVersion=1,contentVersion=1,sceneId=scene['sceneId'],npcId='NPC_COACHMAN',activityId='ACT_VISIT_COACHMAN',
        openingNodeId=node['id'],requiredStage=0,allowHigherStages=True,requiresKnownFirstGeneralConversation=False,completionGlobalTagId='',
        repeatable=True,choiceFree=True,avoidImmediateRepeat=True,requiredCompletedSceneId='DLG_COACHMAN_FIRST_VISIT',
        situationTitle=scene['title'],situationText=scene['conditions'],requiredVisitOrdinal=2,
        nodes=[dict(nodeId=node['id'],kind='End',lines=lines,choices=[],nextNodeId='')],
        authoringMetadata=dict(sourceSha256=EXPECTED,scope='Stage0-and-above base take only; explicit situation test; no automatic weather, rewards or relationship promotion',newStableIds=0))
    path=ROOT/('Assets/_UDT3/Resources/RoutineSituationTests/GaiusMicro'+number+'.json')
    path.write_text(json.dumps(data,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
    meta=Path(str(path)+'.meta')
    if not meta.exists():meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\nTextScriptImporter:\n  externalObjects: {}\n',encoding='utf-8')
out=ROOT/'Tools/GaiusMicroVerification_20261003'
out.mkdir(exist_ok=True)
(out/'source-validation.json').write_text(json.dumps(dict(status='PASS_SOURCE_ONLY',sourceSha256=EXPECTED,existingApprovedIds=4,newStableIds=0,sourceRows=checked),ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
print('Micro Stage0 source PASS: 2 scenes, 14 exact source rows, 4 existing approved IDs, no choice IDs invented.')
