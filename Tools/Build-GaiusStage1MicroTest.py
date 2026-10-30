"""Compile approved Micro 03/04/06; do not synthesize a world schedule or effects."""
import hashlib
import json
import sys
import uuid
from pathlib import Path

sys.stdout.reconfigure(encoding='utf-8')
ROOT = Path(__file__).resolve().parents[1]
SOURCE = ROOT / 'Tools/GaiusApprovedSources/Gaius_Micro_Visit_8_Dialogue_v1_0_LOCKED.txt'
EXPECTED = 'f6b2b3afb49a2ff9cae3d10dd2be4fe39e37b541eaf596d5d8db99624b564d7e'
DEST = ROOT / 'Assets/_UDT3/Resources/Stage1MicroTests'
OUT = ROOT / 'Tools/LifeCompletion_20261004'

def write(path, value):
    path.parent.mkdir(parents=True, exist_ok=True)
    if not path.exists() or path.read_text(encoding='utf-8') != value:
        path.write_text(value, encoding='utf-8')

def meta(path):
    target = Path(str(path)+'.meta')
    if not target.exists():
        write(target, 'fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n'+
              ('folderAsset: yes\nDefaultImporter:\n' if path.is_dir() else 'TextScriptImporter:\n')+
              '  externalObjects: {}\n')

def main():
    assert hashlib.sha256(SOURCE.read_bytes()).hexdigest() == EXPECTED
    rows = SOURCE.read_text(encoding='utf-8-sig').splitlines()
    catalog = json.loads((ROOT/'Assets/_UDT3/Resources/DialogueRehearsal/GaiusCatalog.json').read_text(encoding='utf-8-sig'))
    ledger = json.loads((ROOT/'Tools/GAIUS-ALL-STABLE-ID-ADDENDUM.json').read_text(encoding='utf-8-sig'))
    assert ledger['status'] == 'OWNER_APPROVED'
    approved = {entry['id'] for entry in ledger['entries']}
    DEST.mkdir(parents=True, exist_ok=True); meta(DEST)
    checked = []
    for number, expected_count in [('03',8), ('04',7), ('06',7)]:
        scene = next(s for s in catalog['scenes'] if s['sceneId']=='DLG_COACHMAN_MICRO_'+number)
        assert len(scene['takes']) == 1 and scene['conditions'].startswith('Stage 1 이상.')
        take = scene['takes'][0]
        assert len(take['nodes'])==1 and not take['notice']
        node = take['nodes'][0]
        assert not node['choices'] and not node['nextNodeId'] and not node['notice']
        assert {scene['sceneId'],node['id']} <= approved
        lines, source_rows = [], []
        for row in node['lines']:
            assert row['sourceFile']==SOURCE.name and not row.get('whenChoiceId')
            speaker, text = rows[row['sourceLine']-1].split('|',1)
            assert speaker.strip()==row['speaker'] and text.strip()==row['text']
            sp = row['speaker']; assert sp in ['연출','나','가이오']
            lines.append(dict(speakerKind='Narration' if sp=='연출' else 'Dialogue',
                speakerId='' if sp=='연출' else 'PLAYER' if sp=='나' else 'NPC_COACHMAN',
                speakerLabel='' if sp=='연출' else sp,text=row['text']))
            source_rows.append(row['sourceLine'])
        assert len(lines)==expected_count
        data=dict(schemaVersion=1,contentVersion=1,sceneId=scene['sceneId'],npcId='NPC_COACHMAN',activityId='ACT_VISIT_COACHMAN',
            openingNodeId=node['id'],requiredStage=1,allowHigherStages=True,requiresKnownFirstGeneralConversation=False,
            completionGlobalTagId='',repeatable=True,choiceFree=True,avoidImmediateRepeat=True,
            requiredCompletedSceneId='DLG_COACHMAN_FIRST_VISIT',situationTitle=scene['title'],situationText=scene['conditions'],
            requiredVisitOrdinal=2,nodes=[dict(nodeId=node['id'],kind='End',lines=lines,choices=[],nextNodeId='')],
            authoringMetadata=dict(sourceFile=SOURCE.name,sourceSha256=EXPECTED,sourceLines=source_rows,
                scope='Explicit situation only; Stage 1 or above; no invented day/weather/work/relationship/reward; no Core choices',newStableIds=0))
        path=DEST/('GaiusMicro'+number+'.json')
        write(path,json.dumps(data,ensure_ascii=False,indent=2)+'\n');meta(path)
        checked.append(dict(sceneId=scene['sceneId'],sourceLines=source_rows,existingApprovedIds=[scene['sceneId'],node['id']],
            outputSha256=hashlib.sha256(path.read_bytes()).hexdigest()))
    # Base 01/02 are approved for Stage0 and above; preserve their text and IDs.
    for number in ['01','02']:
        path=ROOT/('Assets/_UDT3/Resources/RoutineSituationTests/GaiusMicro'+number+'.json')
        data=json.loads(path.read_text(encoding='utf-8-sig'))
        assert data['situationText'].startswith('Stage 0 이상.') and data['requiredStage']==0
        data['allowHigherStages']=True
        data['authoringMetadata']['scope']='Stage0-and-above base take only; explicit situation test; no automatic weather, rewards or relationship promotion'
        write(path,json.dumps(data,ensure_ascii=False,indent=2)+'\n')
    result=dict(status='PASS_SOURCE_ONLY',scenes=3,sourceLines=22,existingApprovedIds=6,newStableIds=0,
        sourceSha256=EXPECTED,scenesVerified=checked,baseMicro01And02='Stage0 or above, original base take only',
        unityValidation='Pending separate parent-run isolated audit; no runtime PASS claimed')
    write(OUT/'stage1-micro-source-validation.json',json.dumps(result,ensure_ascii=False,indent=2)+'\n')
    # Full source, not a dialogue summary; approval wrapper and production notes retained.
    write(OUT/'Gaius-Micro-Approved-Full-Source.txt',SOURCE.read_text(encoding='utf-8-sig'))
    print('Stage1 Micro: 3 scenes / 22 exact source rows / 6 existing IDs; base01/02 Stage0+ preserved. SOURCE PASS only.')

if __name__=='__main__': main()
