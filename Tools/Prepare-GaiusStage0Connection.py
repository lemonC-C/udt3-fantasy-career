"""Prepare approved Stage0 source graphs, without enabling gameplay or inventing context."""
import copy
import hashlib
import json
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
OUT = ROOT / 'Tools/GaiusStage0Preparation_20261003'
SOURCE = ROOT / 'Tools/GaiusApprovedSources/Gaius_FirstVisit_Stage0_Dialogue_v1_0_LOCKED.txt'
EXPECTED_SOURCE = '160dbed286d2c6b4c6f24bdcdd3ed8b01ff6f8c86326bc1c6ffc607bc62f047a'

def read(path):
    return json.loads(path.read_text(encoding='utf-8-sig'))

def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()

def main():
    assert sha(SOURCE) == EXPECTED_SOURCE, 'Approved source changed'
    source_lines = SOURCE.read_text(encoding='utf-8-sig').splitlines()
    ledger = read(ROOT / 'Tools/GAIUS-ALL-STABLE-ID-ADDENDUM.json')
    assert ledger['status'] == 'OWNER_APPROVED'
    approved = {entry['id'] for entry in ledger['entries']}
    catalog = read(ROOT / 'Assets/_UDT3/Resources/DialogueRehearsal/GaiusCatalog.json')
    source_row_count = 0
    def verify_row(row):
        nonlocal source_row_count
        assert row['sourceFile'] == SOURCE.name
        raw = source_lines[row['sourceLine'] - 1]
        assert '|' in raw and raw.split('|', 1)[1].strip() == row['text'], row
        assert not row.get('whenChoiceId') and not row.get('reviewControl'), row
        source_row_count += 1

    scenes = []
    identifiers = []
    routes = []
    for suffix in 'ABCD':
        scene_id = 'DLG_COACHMAN_STAGE0_ROUTINE_' + suffix
        selected = [s for s in catalog['scenes'] if s['sceneId'] == scene_id]
        assert len(selected) == 1
        scene = copy.deepcopy(selected[0])
        assert scene['productionReady'] is False and len(scene['takes']) == 1
        take = scene['takes'][0]
        nodes = {n['id']: n for n in take['nodes']}
        assert len(nodes) == len(take['nodes']) == 6
        ids = [scene_id] + list(nodes)
        for node in nodes.values():
            assert not node['notice']
            for line in node['lines']:
                verify_row(line)
            for choice in node['choices']:
                verify_row(choice)
                ids.append(choice['id'])
        assert len(ids) == len(set(ids)) == 10 and set(ids) <= approved
        identifiers.extend(ids)
        opening = nodes[take['openingNodeId']]
        decision = nodes[opening['nextNodeId']]
        assert opening['lines'] and len(decision['choices']) == 3
        assert not decision['lines'] and not decision['nextNodeId']
        visited = {opening['id'], decision['id']}
        endings = set()
        for choice in decision['choices']:
            reply = nodes[choice['nextNodeId']]
            close = nodes[reply['nextNodeId']]
            assert reply['lines'] and close['lines'] and not close['nextNodeId']
            assert not reply['choices'] and not close['choices']
            visited.update((reply['id'], close['id']))
            endings.add(close['id'])
            routes.append({'sceneId': scene_id, 'choiceId': choice['id'],
                           'path': [opening['id'], decision['id'], reply['id'], close['id']],
                           'sourceLineCount': sum(len(n['lines']) for n in (opening, reply, close))})
        assert visited == set(nodes) and len(endings) == 1
        scenes.append(scene)
    assert len(set(identifiers)) == len(identifiers) == 40 and len(routes) == 12
    # These are implementation readiness notes, not executable condition IDs or world facts.
    package = {'status': 'APPROVED_EXPLICIT_SITUATION_TEST',
               'productionReady': False, 'sourceSha256': EXPECTED_SOURCE,
               'existingApprovedIds': identifiers, 'newStableIds': [],
               'requiredExistingFirstVisit': 'DLG_COACHMAN_FIRST_VISIT',
               'requiredStage': 0, 'contextProviderDecision': 'OWNER_APPROVED_EXPLICIT_TEST_SITUATION_20261003',
               'automaticSceneOrder': None, 'reuseInterval': None,
               'relationshipRewards': None, 'scenes': scenes}
    result = {'status': 'PASS_SOURCE_IDS_AND_BRANCHES_ONLY', 'scenes': 4,
              'existingApprovedIds': 40, 'newStableIds': 0, 'routes': routes,
              'sourceRowsChecked': source_row_count, 'gameplayEnabled': False,
              'saveSchemaChanged': False, 'unityExecutionTested': False}
    OUT.mkdir(parents=True, exist_ok=True)
    for name, data in [('approved-stage0-graphs.json', package), ('source-validation.json', result)]:
        path = OUT / name
        content = json.dumps(data, ensure_ascii=False, indent=2) + '\n'
        if not path.exists() or path.read_text(encoding='utf-8') != content:
            path.write_text(content, encoding='utf-8')
    print(json.dumps({k: v for k, v in result.items() if k != 'routes'}, ensure_ascii=False))

if __name__ == '__main__':
    main()
