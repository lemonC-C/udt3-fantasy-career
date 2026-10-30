"""One-time import of the owner's approved v77 prose. Existing assets are guarded."""
from pathlib import Path
import hashlib
import json
import os
import re
import uuid

folder = Path(__file__).resolve().parent
project = Path('D:/unity/project/UDT3/UDT3')
source = folder.parent / 'second_trust_dialogue_approval_v80_20261024/approved_second13.json'
packet = json.loads(source.read_text(encoding='utf-8-sig'))
assert packet['status'] == 'OWNER_APPROVED_NOT_UNITY_IMPORTED'

def atomic(path, data):
    if isinstance(data, str):
        data = data.encode('utf-8')
    path.parent.mkdir(parents=True, exist_ok=True)
    stage = path.with_name(path.name + '.stage')
    assert not stage.exists()
    stage.write_bytes(data)
    os.replace(stage, path)
    assert path.read_bytes() == data

code_path = project / 'Assets/_UDT3/Scripts/Core/TrustQuestDefinition.cs'
original = code_path.read_bytes()
code = original.decode('utf-8-sig')
atomic(folder / 'baseline/TrustQuestDefinition.cs', original)
# Some constant declarations share a line and a single `const string` prefix.
constants = dict(re.findall(r'\b(\w+)\s*=\s*"([^"]*)"', code))
entries = []
for match in re.finditer(r'new\s+TrustQuestDefinition\((.*?)\)', code, re.S):
    tokens = list(re.finditer(r'"(?:\\.|[^"\\])*"|[A-Za-z_]\w*|\d+', match.group(1)))
    assert len(tokens) == 18, match.group(0)
    values = []
    for token in tokens:
        t = token.group()
        values.append(json.loads(t) if t.startswith('"') else None if t == 'null'
                      else int(t) if t.isdigit() else constants[t])
    entries.append((match, tokens, values))
assert len(entries) == 39
baseline = []
for _, _, v in entries:
    canonical = '\n'.join(['trust_quest_rules_v1', v[0], v[1], str(v[10]), str(v[11]), v[12] or '',
                           v[4], str(v[7]), v[6], v[8], v[13], '1', '2'])
    baseline.append({'questId': v[0], 'definitionHash': hashlib.sha256(canonical.encode()).hexdigest()})
atomic(folder / 'rules_before.json', json.dumps({'records': baseline}, ensure_ascii=False, indent=2) + '\n')

required_keys = ['request_received', 'request_reminder', 'insufficient', 'stock_ready',
                 'before_handoff', 'completed', 'revisit', 'lesson_intro', 'leave_without_change']
replacements = []
changed = []
gaius = project / 'Assets/_UDT3/Resources/TrustQuests/GaiusFirstTrust.json'
gaius_hash = hashlib.sha256(gaius.read_bytes()).hexdigest()
for row in packet['records']:
    m, tokens, v = next(e for e in entries if e[1][0].group() == row['contract']['questConstant'])
    c = row['contract']
    assert row['status'] == 'OWNER_APPROVED_NOT_UNITY_IMPORTED'
    assert v[2] == row['npc'] and v[3] == c['title'] and v[5] == c['item']
    assert v[6] == c['unit'] and v[7] == c['quantity'] and v[8] == c['regionId']
    assert v[9] == c['region'] and v[10] == 2 and v[11] == 60 and v[14] is None
    resource = c['questConstant'].removesuffix('QuestId')
    path = project / f'Assets/_UDT3/Resources/TrustQuests/{resource}.json'
    assert not path.exists() and not path.with_suffix('.json.meta').exists()
    material = f'{v[5]} {v[7]}{v[6]}'
    ending = ord(material[-1])
    closed = 0xAC00 <= ending <= 0xD7A3 and (ending - 0xAC00) % 28 != 0
    # Preserve the six existing factual system nodes exactly; no new NPC prose.
    facts = {
        'request_reminder': f'{v[9]} · {material}',
        'insufficient': f'인계할 물품이 부족합니다.\n{material}{"이" if closed else "가"} 필요합니다.',
        'stock_ready': f'필요한 물품을 보유하고 있습니다.\n{material}',
        'revisit': '완료한 의뢰입니다.',
        'lesson_intro': ('얻은 신뢰는 관계도에서 확인할 수 있습니다.' if not v[17]
                         else v[2] + '의 기본수업을 새 계획에 넣을 수 있습니다.'),
        'leave_without_change': '물품을 인계하지 않았습니다.'
    }
    authored = {'request_received': row['blocks']['request'],
                'before_handoff': row['blocks']['handover'],
                'completed': row['blocks']['completed']}
    runtime = {
        'schemaVersion': 1, 'contentVersion': 1, 'questId': v[0], 'npcId': v[1], 'handoverSceneId': v[13],
        'nodes': [{'key': key, 'lines': authored[key] if key in authored
                   else [{'speaker': '연출', 'text': facts[key]}]} for key in required_keys],
        'authoringMetadata': {
            'title': c['title'], 'contentDomain': 'TRUST_QUEST_DIALOGUE',
            'contentApprovalStatus': 'USER_APPROVED_20261024',
            'approvedRevision': 'v79_OWNER_APPROVED_v80', 'approvedSourceSha256': hashlib.sha256(source.read_bytes()).hexdigest(),
            'sourceFile': str(source), 'approvedNodeKeys': list(authored),
            'commonNodes': 'The other six nodes retain CreateSystem factual text; no new authored NPC lines.',
            'allowedUse': 'Village trust quest presentation only. Never an enemy action name, description or combat clue.',
            'transactionBoundary': 'before_handoff exactly once before commit; completed only after successful item debit and reward commit.',
            'effects': 'NONE'
        }
    }
    data = (json.dumps(runtime, ensure_ascii=False, indent=2) + '\n').encode('utf-8')
    meta = ('fileFormatVersion: 2\nguid: ' + uuid.uuid4().hex +
            '\nTextScriptImporter:\n  externalObjects: {}\n  userData:\n  assetBundleName:\n  assetBundleVariant:\n')
    atomic(folder / 'runtime_resources' / path.name, data)
    atomic(folder / 'runtime_resources' / (path.name + '.meta'), meta)
    atomic(path, data)
    atomic(path.with_suffix('.json.meta'), meta)
    begin = m.start(1) + tokens[14].start()
    end = m.start(1) + tokens[14].end()
    replacements.append((begin, end, json.dumps('TrustQuests/' + resource)))
    changed.append({'npc': v[2], 'questId': v[0], 'resourcePath': 'TrustQuests/' + resource,
                    'file': str(path), 'sha256': hashlib.sha256(data).hexdigest(), 'authoredNodes': list(authored)})

for begin, end, value in sorted(replacements, reverse=True):
    code = code[:begin] + value + code[end:]
code = code.replace('All thirteen first quests have approved dialogue. The other twenty-six retain factual system presentation.', 'All thirteen first and thirteen second quests have approved dialogue. Thirteen third quests retain factual system presentation.')
assert code != original.decode('utf-8-sig') and len(changed) == 13
assert code_path.read_bytes() == original
atomic(code_path, (b'\xef\xbb\xbf' if original.startswith(b'\xef\xbb\xbf') else b'') + code.encode('utf-8'))
assert hashlib.sha256(gaius.read_bytes()).hexdigest() == gaius_hash
atomic(folder / 'dialogue_integration.json', json.dumps({'records': changed, 'gaiusOriginalSha256': gaius_hash,
       'commonNodeCountPreservedPerQuest': 6, 'newRuntimeDialogueCount': 13,
       'rulesChanged': False, 'saveMigration': False}, ensure_ascii=False, indent=2) + '\n')
print('Imported 13 approved second scripts. 39 rule identities and Gaius prose preserved; six factual nodes retained per script.')
