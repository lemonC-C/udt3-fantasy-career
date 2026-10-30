"""Compile three approved Stage1 first-choice memory variants for explicit, isolated situation tests.

No natural relationship progression or Stage1 entry order is enabled by this package.
"""
import hashlib
import json
import sys
import uuid
from pathlib import Path

sys.stdout.reconfigure(encoding='utf-8')
ROOT = Path(__file__).resolve().parents[1]
SOURCE = ROOT / 'Tools/GaiusApprovedSources/Gaius_Stage1_Dialogue_v1_0_LOCKED.txt'
DEST = ROOT / 'Assets/_UDT3/Resources/Stage1MemoryTests'

def write(path, text):
    path.parent.mkdir(parents=True, exist_ok=True)
    if not path.exists() or path.read_text(encoding='utf-8') != text:
        path.write_text(text, encoding='utf-8')

def meta(path):
    target = Path(str(path) + '.meta')
    if not target.exists():
        write(target, 'fileFormatVersion: 2\nguid: ' + uuid.uuid4().hex + '\n' +
              ('folderAsset: yes\nDefaultImporter:\n' if path.is_dir() else 'TextScriptImporter:\n') +
              '  externalObjects: {}\n')

def main():
    lines = SOURCE.read_text(encoding='utf-8-sig').splitlines()
    catalog = json.loads((ROOT/'Assets/_UDT3/Resources/DialogueRehearsal/GaiusCatalog.json').read_text(encoding='utf-8'))
    ledger = json.loads((ROOT/'Tools/GAIUS-ALL-STABLE-ID-ADDENDUM.json').read_text(encoding='utf-8'))
    assert ledger['status'] == 'OWNER_APPROVED'
    approved = {e['id'] for e in ledger['entries']}
    evidence = []
    DEST.mkdir(exist_ok=True); meta(DEST)
    for suffix in ['A_TALK','A_WORK','A_HORSE']:
        scene = next(s for s in catalog['scenes'] if s['sceneId'] == 'DLG_COACHMAN_STAGE1_ROUTINE_' + suffix)
        assert len(scene['takes']) == 1
        take = scene['takes'][0]
        nodes, mapped, ids = [], [], [scene['sceneId']]
        for n in take['nodes']:
            ids.append(n['id']); output = []
            for row in n['lines']:
                assert row['sourceFile'] == SOURCE.name and not row.get('whenChoiceId')
                raw = lines[row['sourceLine'] - 1].split('|', 1)
                assert raw[0].strip() == row['speaker'] and raw[1].strip() == row['text']
                mapped.append(row['sourceLine'])
                sp = row['speaker']; assert sp in ['연출', '나', '가이오']
                output.append(dict(speakerKind='Narration' if sp == '연출' else 'Dialogue',
                    speakerId='' if sp == '연출' else 'PLAYER' if sp == '나' else 'NPC_COACHMAN',
                    speakerLabel='' if sp == '연출' else sp, text=row['text']))
                # The old rehearsal omitted this authored sound cue. Preserve it as central
                # stage text until audio is supplied; do not invent a sound asset or spoken line.
                if suffix == 'B' and row['sourceLine'] == 296:
                    sp, cue = lines[296].split('|', 1)
                    assert sp.strip() == '효과음' and cue.strip() == '달그락.'
                    output.append(dict(speakerKind='Narration', speakerId='', speakerLabel='', text=cue.strip()))
                    mapped.append(297)
            choices = []
            for c in n['choices']:
                assert c['sourceFile'] == SOURCE.name and not c.get('reviewControl')
                assert lines[c['sourceLine'] - 1].split('|', 1)[1].strip() == c['text']
                mapped.append(c['sourceLine']); ids.append(c['id'])
                choices.append(dict(choiceId=c['id'], text=c['text'], nextNodeId=c['nextNodeId']))
            assert not n['notice']
            nodes.append(dict(nodeId=n['id'], kind='Choice' if choices else 'Lines' if n['nextNodeId'] else 'End',
                              lines=output, choices=choices, nextNodeId=n['nextNodeId']))
        assert len(ids) == len(set(ids)) == 10 and set(ids) <= approved
        expected = [i for i in range(min(mapped),max(mapped)+1) if '|' in lines[i-1] and
                    lines[i-1].split('|',1)[0].strip() in ['연출','효과음','나','가이오','1','2','3']]
        assert sorted(mapped) == expected
        data = dict(schemaVersion=1, contentVersion=1, sceneId=scene['sceneId'], npcId='NPC_COACHMAN',
                    activityId='ACT_VISIT_COACHMAN', openingNodeId=take['openingNodeId'], requiredStage=1,
                    requiresKnownFirstGeneralConversation=False, completionGlobalTagId='', repeatable=True,
                    requiredCompletedSceneId='DLG_COACHMAN_FIRST_VISIT', situationTitle=scene['title'],
                    situationText=scene['conditions'], requiredVisitOrdinal=1, nodes=nodes,
                    requiredPriorChoiceId='CH_COACHMAN_FIRST_VISIT_'+suffix[2:],requiredPriorOpeningMode='BASE',
                    authoringMetadata=dict(scope='Explicit isolated Stage1 situation test only; not natural entry progression',
                        sourceFile=SOURCE.name, sourceSha256=hashlib.sha256(SOURCE.read_bytes()).hexdigest(),
                        sourceLines=mapped, stableIds='Existing OWNER_APPROVED ledger', soundCuePolicy='Central text placeholder, no audio asset'))
        target = DEST / ('GaiusStage1' + suffix + '.json')
        write(target, json.dumps(data, ensure_ascii=False, indent=2) + '\n'); meta(target)
        evidence.append(dict(sceneId=scene['sceneId'], existingApprovedIds=ids, sourceLines=mapped,
                             outputSha256=hashlib.sha256(target.read_bytes()).hexdigest()))
    report = dict(status='PASS_SOURCE_COVERAGE', scenes=3, branches=9, newStableIds=0,
                  sourceSha256=hashlib.sha256(SOURCE.read_bytes()).hexdigest(), scenesVerified=evidence)
    write(ROOT/'Tools/GaiusStage1Memory_20261004/source-validation.json', json.dumps(report,ensure_ascii=False,indent=2)+'\n')
    print('Stage1 A: 3 prior-choice variants, 9 routes, 30 existing approved IDs; exact source coverage PASS.')

if __name__ == '__main__':
    main()
