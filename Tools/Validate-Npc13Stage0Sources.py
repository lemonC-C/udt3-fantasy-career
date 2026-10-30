"""Independent source-coordinate, speaker, branch and adopted-ID validation.

Does not import or run the catalog builder. No runtime text is generated here.
"""
from pathlib import Path
import collections
import hashlib
import json
import re

ROOT = Path(__file__).resolve().parents[1]
OUT = ROOT / 'Tools/Npc13Stage0Verification_20261003'


def read(path):
    return json.loads(path.read_text(encoding='utf-8-sig'))


def main():
    edition = read(ROOT / 'Tools/NpcDialogueSourceRelease_20261003/장면별_연결표.json')
    sources = {e['sourceLabel']: e for e in edition['scenes'] if e.get('sourceLabel')}
    connections = read(OUT / 'connections.json')['scenes']
    ledger = read(ROOT / 'Tools/NPC13-STAGE0-STABLE-ID-ADDENDUM.json')
    ids, counts, hashes = [], collections.Counter(), {}
    for entry in connections:
        source = sources[entry['sourceLabel']]
        rows = entry['sourceRows']
        assert rows == source['rows']
        assert hashlib.sha256('\n'.join(r['text'] for r in rows).encode()).hexdigest() == source['sourceTextSha256']
        asset_path = ROOT / entry['asset']
        asset = read(asset_path)
        hashes[entry['asset']] = hashlib.sha256(asset_path.read_bytes()).hexdigest()
        assert asset['sceneId'] == entry['sceneId']
        assert asset['requiredStage'] == 0 and asset['repeatable']
        assert asset['completionGlobalTagId'] == ''
        assert asset['requiredVisitOrdinal'] == (2 if asset['choiceFree'] else 1)
        nodes = asset['nodes']
        text_nodes = [n for n in nodes if n['kind'] != 'Choice']
        assert len(text_nodes) == len(entry['blocks'])
        used = []
        for node, block in zip(text_nodes, entry['blocks']):
            assert len(node['lines']) == len(block)
            for actual, line in zip(node['lines'], block):
                assert actual == {k: v for k, v in line.items() if k != 'sourceRowIndices'}
                rr = [rows[i]['text'] for i in line['sourceRowIndices']]
                speaker = '연출' if line['speakerKind'] == 'Narration' else line['speakerLabel']
                if rr[0] == speaker:
                    rr = rr[1:]
                else:
                    assert rr[0].startswith(speaker + ' '), (entry['sourceLabel'], rr)
                    rr[0] = rr[0][len(speaker):].lstrip()
                    if rr[0].startswith('| '):
                        rr[0] = rr[0][2:]
                assert '\n'.join(rr) == line['text'], entry['sourceLabel']
                if speaker == '연출':
                    assert line['speakerId'] == ''
                elif speaker == '나':
                    assert line['speakerId'] == 'PLAYER'
                elif speaker == entry['npc']:
                    assert line['speakerId'] == asset['npcId']
                else:
                    assert speaker in ('주민', '주민 A', '주민 B', '지나가던 주민')
                    assert line['speakerId'].startswith('LOCAL:')
                used.extend(line['sourceRowIndices'])
                counts['verbatimDisplayedLines'] += 1
        assert len(used) == len(set(used)), entry['sourceLabel']
        choice_nodes = [n for n in nodes if n['kind'] == 'Choice']
        if not asset['choiceFree']:
            assert len(choice_nodes) == 1 and len(choice_nodes[0]['choices']) == 3
            for i, (actual, origin) in enumerate(zip(choice_nodes[0]['choices'], entry['choices'])):
                raw = '\n'.join(rows[j]['text'] for j in origin['sourceRowIndices'])
                expected = re.sub(r'^(?:[123]\.|[①②③])\s*', '', raw)
                assert actual['text'] == expected
                assert actual['nextNodeId'] == text_nodes[i + 1]['nodeId']
                assert text_nodes[i + 1]['nextNodeId'] == text_nodes[-1]['nodeId']
                counts['verbatimChoices'] += 1
            if entry['npc'] not in ('이드로', '뵈뵈'):
                # Independent approved choice extraction from source release, not builder mapping.
                groups = [g for g in source['choiceGroups'] if g.get('choices')]
                assert len(groups) == 1
                assert [c['text'] for c in choice_nodes[0]['choices']] == [c['text'] for c in groups[0]['choices']]
            # No omitted speaker rows in regular scene body (headings/notes are intentionally excluded).
            rendered = set(used)
            for i, row in enumerate(rows):
                t = row['text']
                if t in ('나', '연출', entry['npc']) or any(t.startswith(s + ' | ') for s in ('나', '연출', entry['npc'])):
                    assert i in rendered, (entry['sourceLabel'], 'omitted speaker', i)
        else:
            assert not choice_nodes and len(nodes) == 1 and nodes[0]['kind'] == 'End'
            assert asset['avoidImmediateRepeat']
        ids.append(asset['sceneId'])
        ids.extend(n['nodeId'] for n in nodes)
        ids.extend(c['choiceId'] for n in nodes for c in n['choices'])
        counts['micro' if asset['choiceFree'] else 'regular'] += 1
    assert len(ids) == len(set(ids)) == 518
    assert set(ids) == {e['id'] for e in ledger['entries']}
    assert counts['regular'] == 48 and counts['micro'] == 19
    report = dict(status='PASS', newScenes=67, newIds=518, **counts,
                  sourceEditionSha256=hashlib.sha256((ROOT / 'Tools/NpcDialogueSourceRelease_20261003/장면별_연결표.json').read_bytes()).hexdigest(),
                  assetSha256=hashes, scope='Independent verbatim, speaker, regular branch, graph ID and ledger checks; Unity checks reported separately')
    (OUT / 'independent-source-validation.json').write_text(json.dumps(report, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')
    print('NPC13 SOURCE AUDIT PASS', dict(counts), 'IDs:', len(ids))


if __name__ == '__main__':
    main()
