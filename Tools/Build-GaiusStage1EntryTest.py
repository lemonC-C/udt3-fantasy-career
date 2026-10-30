"""Approved post-first-visit Stage1 entry: one authored greeting, once per run.

The C01-before-any-general-visit alternate remains outside this explicit test.
"""
import hashlib,json,sys,uuid
from pathlib import Path
sys.stdout.reconfigure(encoding='utf-8')
ROOT=Path(__file__).resolve().parents[1]
SOURCE=ROOT/'Tools/GaiusApprovedSources/Gaius_Stage1_Dialogue_v1_0_LOCKED.txt'
def write(path,text):
    path.parent.mkdir(parents=True,exist_ok=True)
    if not path.exists() or path.read_text(encoding='utf-8')!=text:path.write_text(text,encoding='utf-8')
def meta(path):
    p=Path(str(path)+'.meta')
    if not p.exists():write(p,'fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n'+('folderAsset: yes\nDefaultImporter:\n' if path.is_dir() else 'TextScriptImporter:\n')+'  externalObjects: {}\n')
def main():
    rows=SOURCE.read_text(encoding='utf-8-sig').splitlines()
    catalog=json.loads((ROOT/'Assets/_UDT3/Resources/DialogueRehearsal/GaiusCatalog.json').read_text(encoding='utf-8'))
    ledger=json.loads((ROOT/'Tools/GAIUS-ALL-STABLE-ID-ADDENDUM.json').read_text(encoding='utf-8'))
    assert ledger['status']=='OWNER_APPROVED'
    approved={e['id'] for e in ledger['entries']}
    scene=next(s for s in catalog['scenes'] if s['sceneId']=='DLG_COACHMAN_STAGE1_ENTRY')
    take=scene['takes'][0];assert take['label']=='기본 원문'
    nodes=[];mapped=[];ids=[scene['sceneId']]
    for n in take['nodes']:
        assert not n['notice'];ids.append(n['id']);lines=[];choices=[]
        for x in n['lines']:
            assert x['sourceFile']==SOURCE.name and not x.get('whenChoiceId')
            raw=rows[x['sourceLine']-1].split('|',1)
            assert raw[0].strip()==x['speaker'] and raw[1].strip()==x['text']
            sp=x['speaker'];assert sp in ['연출','가이오','나'];mapped.append(x['sourceLine'])
            lines.append(dict(speakerKind='Narration' if sp=='연출' else 'Dialogue',speakerId='' if sp=='연출' else 'PLAYER' if sp=='나' else 'NPC_COACHMAN',speakerLabel='' if sp=='연출' else sp,text=x['text']))
        for c in n['choices']:
            assert c['sourceFile']==SOURCE.name and not c.get('reviewControl')
            assert rows[c['sourceLine']-1].split('|',1)[1].strip()==c['text']
            ids.append(c['id']);mapped.append(c['sourceLine'])
            choices.append(dict(choiceId=c['id'],text=c['text'],nextNodeId=c['nextNodeId']))
        nodes.append(dict(nodeId=n['id'],kind='Choice' if choices else 'Lines' if n['nextNodeId'] else 'End',lines=lines,choices=choices,nextNodeId=n['nextNodeId']))
    assert len(ids)==len(set(ids))==10 and set(ids)<=approved
    expected=[i for i in range(min(mapped),max(mapped)+1) if '|' in rows[i-1] and rows[i-1].split('|',1)[0].strip() in ['연출','가이오','나','1','2','3']]
    assert sorted(mapped)==expected
    data=dict(schemaVersion=1,contentVersion=1,sceneId=scene['sceneId'],npcId='NPC_COACHMAN',activityId='ACT_VISIT_COACHMAN',
        openingNodeId=take['openingNodeId'],requiredStage=1,requiresActualPlayerName=True,requiresKnownFirstGeneralConversation=False,
        completionGlobalTagId='',repeatable=False,requiredCompletedSceneId='DLG_COACHMAN_FIRST_VISIT',requiredVisitOrdinal=1,
        situationTitle=scene['title'],situationText=scene['conditions'],nodes=nodes,
        authoringMetadata=dict(sourceFile=SOURCE.name,sourceSha256=hashlib.sha256(SOURCE.read_bytes()).hexdigest(),sourceLines=mapped,
            scope='Explicit test after recorded first general visit; Stage1 is externally set, no progression rewards',
            excluded='C01-before-first-general-visit alternate, Routine A memory variants, natural relationship progression'))
    dest=ROOT/'Assets/_UDT3/Resources/Stage1EntryTests';dest.mkdir(exist_ok=True);meta(dest)
    target=dest/'GaiusStage1Entry.json';write(target,json.dumps(data,ensure_ascii=False,indent=2)+'\n');meta(target)
    report=dict(status='PASS_SOURCE_COVERAGE',scenes=1,branches=3,newStableIds=0,existingApprovedIds=ids,sourceLines=mapped,
        sourceSha256=hashlib.sha256(SOURCE.read_bytes()).hexdigest(),outputSha256=hashlib.sha256(target.read_bytes()).hexdigest())
    write(ROOT/'Tools/GaiusStage1Entry_20261004/source-validation.json',json.dumps(report,ensure_ascii=False,indent=2)+'\n')
    print('Entry: source lines and 10 existing approved IDs verified; 3 branches; once-only.')
if __name__=='__main__':main()
