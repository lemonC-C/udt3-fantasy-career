"""Approved Stage0 content for explicit situation tests; never an automatic world selector."""
import hashlib,json,runpy,uuid
from pathlib import Path

ROOT=Path(__file__).resolve().parents[1]
runpy.run_path(str(ROOT/'Tools/Prepare-GaiusStage0Connection.py'),run_name='__main__')
package=json.loads((ROOT/'Tools/GaiusStage0Preparation_20261003/approved-stage0-graphs.json').read_text(encoding='utf-8'))
out=ROOT/'Assets/_UDT3/Resources/RoutineSituationTests'
out.mkdir(exist_ok=True)
def write(path,data):
    text=json.dumps(data,ensure_ascii=False,indent=2)+'\n'
    if not path.exists() or path.read_text(encoding='utf-8')!=text:path.write_text(text,encoding='utf-8')
def meta(path):
    target=Path(str(path)+'.meta')
    if target.exists():return
    body='folderAsset: yes\nDefaultImporter:\n' if path.is_dir() else 'TextScriptImporter:\n'
    target.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n'+body+'  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n',encoding='utf-8')
meta(out)
for scene in package['scenes']:
    take=scene['takes'][0]
    nodes=[]
    for n in take['nodes']:
        lines=[dict(speakerKind='Narration' if x['speaker']=='연출' else 'Dialogue',
            speakerId='' if x['speaker']=='연출' else 'PLAYER' if x['speaker']=='나' else 'NPC_COACHMAN',
            speakerLabel='' if x['speaker']=='연출' else x['speaker'],text=x['text']) for x in n['lines']]
        nodes.append(dict(nodeId=n['id'],kind='Choice' if n['choices'] else 'Lines' if n['nextNodeId'] else 'End',lines=lines,
            choices=[dict(choiceId=c['id'],text=c['text'],nextNodeId=c['nextNodeId']) for c in n['choices']],nextNodeId=n['nextNodeId']))
    data=dict(schemaVersion=1,contentVersion=1,sceneId=scene['sceneId'],npcId='NPC_COACHMAN',activityId='ACT_VISIT_COACHMAN',
        openingNodeId=take['openingNodeId'],requiredStage=0,requiresKnownFirstGeneralConversation=False,completionGlobalTagId='',
        repeatable=True,requiredCompletedSceneId='DLG_COACHMAN_FIRST_VISIT',situationTitle=scene['title'],situationText=scene['conditions'],
        requiredVisitOrdinal=1,nodes=nodes,authoringMetadata=dict(context='Owner-approved explicit situation test only',
            sourceSha256=package['sourceSha256'],newStableIds=0,sceneSelection='Manual; no automatic order or probability',
            rewardPolicy='No new relation/Trust/Job/Style/economic effects; ordinary activity settlement only',
            visitPolicy='Routine only on first visit of the half-month; second-visit Micro remains separate'))
    path=out/('GaiusStage0'+scene['sceneId'][-1]+'.json');write(path,data);meta(path)
print('STAGE0 TEST CATALOG: 4 scenes / 12 choices / 40 existing approved IDs / no automatic world selection')
