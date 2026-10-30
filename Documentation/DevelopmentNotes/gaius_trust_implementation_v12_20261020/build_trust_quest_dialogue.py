import hashlib
import json
import re
import uuid
from pathlib import Path

PROJECT = Path('D:/unity/project/UDT3/UDT3')
OUTPUT = Path(__file__).resolve().parent
SOURCE = OUTPUT.parent / 'gaius_trust_quest_v11_20261020/gaius_dialogue_draft.json'
folder = PROJECT / 'Assets/_UDT3/Resources/TrustQuests'
keys = ['request_received', 'request_reminder', 'insufficient', 'stock_ready', 'before_handoff',
        'completed', 'revisit', 'lesson_intro', 'leave_without_change']
draft = json.loads(SOURCE.read_text(encoding='utf-8'))
by_key = {n['draft_node_key']: n for n in draft['draft_nodes']}
assert set(by_key) == set(keys)
source_hash = hashlib.sha256(SOURCE.read_bytes()).hexdigest()
doc = {'schemaVersion': 1, 'contentVersion': 1, 'questId': 'QUEST_GAIUS_TRUST_01',
       'npcId': 'NPC_COACHMAN', 'handoverSceneId': 'DLG_COACHMAN_TRUST_01_HANDOVER',
       'nodes': [{'key': key, 'lines': [{'speaker': line['speaker'], 'text': line['text']}
                                      for line in by_key[key]['lines']]} for key in keys],
       'authoringMetadata': {
           'title': '말이 쉴 자리 — 실제 인계 장면 대사',
           'sourceFileName': str(SOURCE), 'sourceSha256': source_hash,
           'contentApprovalStatus': 'USER_AUTHORIZED_IMPLEMENTATION_20261020',
           'runtimeContract': 'Presentation lines only. Host owns choices, current inventory checks, handover commit, persistence and reward feedback.',
           'nodeKeyContract': 'The nine exact source draft keys are local presentation addresses, not saved StableIds.',
           'registeredSceneBinding': {
               'id': 'DLG_COACHMAN_TRUST_01_HANDOVER', 'kind': 'DialogueScene',
               'status': 'IMPLEMENTATION_SCOPED_ADOPTION',
               'source': 'Accepted v11 first-quest production specification and user instruction to continue the concrete Unity implementation.',
               'canonicalRegistryLockClaimed': False},
           'sceneBoundary': 'Reading lines or an arrival notification never establishes that the receiving scene was entered; the host must separately open the actual safe village receiving scene.',
           'effects': 'NONE'}}
folder.mkdir(parents=True, exist_ok=True)
target = folder / 'GaiusFirstTrust.json'
assert not target.exists(), target
target.write_text(json.dumps(doc, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')
metas = [
    (folder.with_suffix('.meta'), 'folderAsset: yes\nDefaultImporter:\n  externalObjects: {}\n  userData:\n  assetBundleName:\n  assetBundleVariant:\n'),
    (target.with_suffix('.json.meta'), 'TextScriptImporter:\n  externalObjects: {}\n  userData:\n  assetBundleName:\n  assetBundleVariant:\n'),
    (PROJECT / 'Assets/_UDT3/Scripts/Core/TrustQuestDialogueDefinition.cs.meta', '')]
for meta, tail in metas:
    assert not meta.exists(), meta
    meta.write_text('fileFormatVersion: 2\nguid: ' + uuid.uuid4().hex + '\n' + tail, encoding='utf-8')

# Independent structural verification against the accepted draft, not a Unity load claim.
loaded = json.loads(target.read_text(encoding='utf-8'))
assert [n['key'] for n in loaded['nodes']] == keys
for node in loaded['nodes']:
    assert node['lines'] == [{'speaker': line['speaker'], 'text': line['text']}
                             for line in by_key[node['key']]['lines']]
    assert all(x['speaker'] in {'가이오', '나', '연출'} and x['text'].strip() for x in node['lines'])
assert loaded['handoverSceneId'] == 'DLG_COACHMAN_TRUST_01_HANDOVER'
assert not re.search('[\u3040-\u30ff\ufffd]', target.read_text(encoding='utf-8'))
result = {'status': 'STRUCTURAL_SOURCE_MAPPING_PASS_NOT_UNITY_EXECUTION',
          'node_count': len(keys), 'line_count': sum(len(n['lines']) for n in loaded['nodes']),
          'quest_id': loaded['questId'], 'npc_id': loaded['npcId'],
          'handover_scene_id': loaded['handoverSceneId'], 'source_sha256': source_hash,
          'runtime_json_sha256': hashlib.sha256(target.read_bytes()).hexdigest(),
          'independent_runtime_validation': 'TrustQuestDialogueDefinition.FromJson(string) calls Validate(); exact header, nine keys, supported speakers and nonempty lines required.'}
(OUTPUT / 'trust_dialogue_content_checks.json').write_text(json.dumps(result, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')
print(json.dumps(result, ensure_ascii=True))
