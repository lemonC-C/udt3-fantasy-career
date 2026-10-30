"""Promote the 120 explicitly adopted first-visit IDs without rewriting approved dialogue.

Input candidates remain historical artifacts. This tool touches no save or runtime code.
It verifies all inputs before writing, preserves Unity meta GUIDs and is idempotent.
"""
from pathlib import Path
import copy
import hashlib
import json
import re
import sys
import uuid

sys.stdout.reconfigure(encoding='utf-8')
ROOT = Path(__file__).resolve().parent.parent
TOOLS = ROOT / 'Tools'
REVIEW = TOOLS / 'NpcRuntimeConnectionReview_20261003'
DEST = ROOT / 'Assets/_UDT3/Resources/RoutineDialogues'
LEDGER = TOOLS / 'NPC13-FIRST-VISIT-STABLE-ID-ADDENDUM.json'
CANDIDATE_IDS_SHA256 = '0a0d944981673e01d8bc4b8b45ff181a3a522d6d06be1bd334ee4391e36ceccc'
CONNECTIONS_SHA256 = '843439551ac5c546fbae376a7b2fbe4f773f0052252d8744adf32e8a328782fd'
FILE_MAP = {
    'CHIEF': 'IdroFirstVisit.json',
    'HERBALIST': 'PhoebeFirstVisit.json',
    'GUARD': 'BenFirstVisit.json',
    'SCRIBE': 'BaruchFirstVisit.json',
    'STOREKEEPER': 'JoannaFirstVisit.json',
    'MERCHANT': 'LydiaFirstVisit.json',
    'INNKEEPER': 'MarthaFirstVisit.json',
    'BLACKSMITH': 'HuramFirstVisit.json',
    'TAILOR': 'TabithaFirstVisit.json',
    'INSTRUCTOR': 'TitusFirstVisit.json',
    'HUNTER': 'EthanFirstVisit.json',
    'MUSICIAN': 'RhodaFirstVisit.json',
}


def digest(data):
    return hashlib.sha256(data).hexdigest()


def serialized(data):
    return (json.dumps(data, ensure_ascii=False, indent=2) + '\n').encode('utf-8')


def require(test, message):
    if not test:
        raise ValueError(message)


def read_json(path):
    return json.loads(path.read_text(encoding='utf-8-sig'))


def definition_ids(definition):
    return [definition['sceneId']] + [n['nodeId'] for n in definition['nodes']] + [
        c['choiceId'] for n in definition['nodes'] for c in n['choices']]


def validate_graph(definition):
    require(definition['schemaVersion'] == 1 and definition['contentVersion'] == 1, 'Unsupported content version')
    require(definition['requiredStage'] == 0 and definition['requiresKnownFirstGeneralConversation'], 'First visit guard changed')
    require(definition['completionGlobalTagId'] == 'TAG_LIFE_ROUTINE_CONVERSATION_COMPLETED', 'Unexpected completion effect')
    require(len(definition['nodes']) == 6, 'First visit must have exactly six nodes')
    nodes = {n['nodeId']: n for n in definition['nodes']}
    require(len(nodes) == 6 and len(set(definition_ids(definition))) == 10, 'Duplicate graph IDs')
    require(sum(n['kind'] == 'Choice' for n in nodes.values()) == 1, 'Expected one choice node')
    require(sum(n['kind'] == 'End' for n in nodes.values()) == 1, 'Expected one shared terminal')
    opening = nodes[definition['openingNodeId']]
    require(opening['kind'] == 'Lines', 'Opening is not a line node')
    choice = nodes[opening['nextNodeId']]
    require(choice['kind'] == 'Choice' and len(choice['choices']) == 3, 'Expected three authored choices')
    reached = {opening['nodeId'], choice['nodeId']}
    for node in nodes.values():
        if node['kind'] == 'Choice':
            require(not node['lines'] and not node['nextNodeId'], 'Invalid choice node shape')
        else:
            require(node['lines'] and not node['choices'], 'Empty/invalid line block')
            require(bool(node['nextNodeId']) == (node['kind'] == 'Lines'), 'Invalid line exit')
        for line in node['lines']:
            require(line['text'].strip(), 'Empty authored line')
            require(line['speakerKind'] in ['Narration', 'Dialogue'], 'Invalid speaker kind')
            if line['speakerKind'] == 'Dialogue':
                require(line['speakerId'] in [definition['npcId'], 'PLAYER', 'LOCAL:resident'], 'Unregistered global speaker')
                require(line['speakerLabel'].strip(), 'Missing speaker label')
            if line['speakerId'] == 'LOCAL:resident':
                require(definition['npcId'] in ['NPC_CHIEF', 'NPC_MERCHANT'] and line['speakerLabel'] == '주민', 'Local role escaped its scene')
    terminal_ids = set()
    for option in choice['choices']:
        require(option['text'].strip(), 'Empty choice')
        reply = nodes[option['nextNodeId']]
        require(reply['kind'] == 'Lines', 'Choice bypasses authored response')
        ending = nodes[reply['nextNodeId']]
        require(ending['kind'] == 'End' and not ending['nextNodeId'], 'Missing shared end')
        reached.update([reply['nodeId'], ending['nodeId']])
        terminal_ids.add(ending['nodeId'])
    require(len(reached) == 6 and len(terminal_ids) == 1, 'Unreachable or divergent graph')


def main():
    ledger = read_json(LEDGER)
    require(ledger['approvalStatus'] == 'OWNER_APPROVED', 'Owner ID adoption is required')
    require(ledger['ownerReply'] == '120개 ID 채택 승인', 'Owner approval record does not match this slice')
    candidate_bytes = (REVIEW / 'stable-id-candidates.json').read_bytes()
    require(digest(candidate_bytes) == CANDIDATE_IDS_SHA256 == ledger['candidateSha256'], 'Candidate ID list changed after adoption')
    require(digest((REVIEW / 'first-visit-connections.json').read_bytes()) == CONNECTIONS_SHA256, 'Reviewed source connections changed')
    candidate_ids = json.loads(candidate_bytes)
    require(len(candidate_ids['entries']) == 120, 'Expected 120 adopted IDs')
    approved_ids = {x['id'] for x in ledger['approvedIds']}
    require(approved_ids == {x['id'] for x in candidate_ids['entries']} and len(approved_ids) == 120, 'Approved ID set mismatch')
    validation = read_json(REVIEW / 'validation.json')
    require(validation['status'] == 'PASS_CANDIDATE_SOURCE_AND_GRAPH_CHECKS_ONLY', 'Source review did not pass')
    connections = read_json(REVIEW / 'first-visit-connections.json')['scenes']
    expected_review_hash = {x['sourceLabel']: x['candidateSha256'] for x in validation['details']}
    require(len(connections) == 12, 'Expected twelve first general visits')

    # Prepare and validate every file before any mutation.
    writes = []
    output_records = []
    all_new_ids = []
    all_guids = set()
    for meta in (ROOT / 'Assets').rglob('*.meta'):
        match = re.search(r'^guid: ([0-9a-f]{32})$', meta.read_text(encoding='utf-8-sig'), re.M)
        if match:
            all_guids.add(match.group(1))
    gaius_path = DEST / 'GaiusFirstVisit.json'
    gaius_before = digest(gaius_path.read_bytes())
    target_paths = {DEST / f for f in FILE_MAP.values()}
    existing_ids = set()
    for path in DEST.glob('*.json'):
        if path not in target_paths:
            existing_ids.update(definition_ids(read_json(path)))

    for connection in connections:
        source = REVIEW / connection['candidateFile']
        raw = source.read_bytes()
        require(digest(raw) == expected_review_hash[connection['sourceLabel']], 'Reviewed dialogue candidate changed: ' + source.name)
        candidate = json.loads(raw)
        validate_graph(candidate)
        ids = definition_ids(candidate)
        require(set(ids).issubset(approved_ids) and not existing_ids.intersection(ids), 'ID adoption/collision mismatch')
        all_new_ids += ids
        production = copy.deepcopy(candidate)
        metadata = production['authoringMetadata']
        metadata.update({
            'stableIdApprovalStatus': 'OWNER_APPROVED',
            'stableIdsApprovedOn': ledger['approvedOn'],
            'ownerStableIdApproval': ledger['ownerReply'],
            'stableIdApprovalLedger': 'Tools/NPC13-FIRST-VISIT-STABLE-ID-ADDENDUM.json',
            'productionEnabled': True,
            'requiresIndependentPromotionAfterOwnerIdAdoption': False,
            'historicalCandidateFile': source.relative_to(ROOT).as_posix(),
            'historicalCandidateSha256': digest(raw),
            'sourceConnections': 'Tools/NpcRuntimeConnectionReview_20261003/first-visit-connections.json',
            'runtimeConnectionScope': 'First general conversation in the existing post-prologue life host; authored setting and availability remain explicit context inputs.',
            'localSpeakerKeyContract': 'LOCAL:resident is a scene-local presentation role. It is never registered as a global NPC or written to relation, memory, or Save identity. Display speakerLabel only; do not resolve its portrait through the NPC registry.',
        })
        # Approval metadata changes only; exact runtime fields, line text and branch edges are preserved.
        require({k:v for k,v in production.items() if k != 'authoringMetadata'} ==
                {k:v for k,v in candidate.items() if k != 'authoringMetadata'}, 'Promotion rewrote reviewed content')
        validate_graph(production)
        target = DEST / FILE_MAP[connection['role']]
        data = serialized(production)
        meta = Path(str(target) + '.meta')
        if target.exists():
            require(target.read_bytes() == data, 'Existing production file differs; preserve and review: ' + str(target))
        else:
            writes.append((target, data))
        if meta.exists():
            meta_text = meta.read_text(encoding='utf-8-sig')
            match = re.search(r'^guid: ([0-9a-f]{32})$', meta_text, re.M)
            require(match is not None and 'TextScriptImporter:' in meta_text, 'Invalid existing Unity meta')
            guid = match.group(1)
        else:
            guid = uuid.uuid4().hex
            while guid in all_guids:
                guid = uuid.uuid4().hex
            all_guids.add(guid)
            meta_text = ('fileFormatVersion: 2\nguid: ' + guid + '\nTextScriptImporter:\n'
                         '  externalObjects: {}\n  userData:\n  assetBundleName:\n  assetBundleVariant:\n')
            writes.append((meta, meta_text.encode('utf-8')))
        output_records.append({
            'npc': connection['npc'], 'sourceLabel': connection['sourceLabel'],
            'sceneId': production['sceneId'], 'path': target.relative_to(ROOT).as_posix(),
            'sha256': digest(data), 'metaGuid': guid,
            'candidateFile': source.relative_to(ROOT).as_posix(), 'candidateSha256': digest(raw),
            'nodeCount': len(production['nodes']), 'choiceCount': 3,
            'authoredLineCount': sum(len(n['lines']) for n in production['nodes']),
            'displayOnlyLocalSpeakers': metadata['presentationLocalSpeakerKeys'],
        })
    require(len(all_new_ids) == len(set(all_new_ids)) == 120 and set(all_new_ids) == approved_ids, 'Slice ID count mismatch')

    updated = copy.deepcopy(ledger)
    updated['productionFiles'] = output_records
    updated['promotionValidation'] = {
        'sourceAndGraphChecks': 'PASS', 'sceneCount': 12, 'branchCount': 36,
        'authoredLineCount': sum(x['authoredLineCount'] for x in output_records),
        'newSceneNodeChoiceIds': 120, 'newGlobalNpcIds': 0, 'newOperations': 0,
        'newTrustOrMemoryIds': 0, 'saveVersionChange': False,
        'gaiusSourceSha256Unchanged': gaius_before,
        'saveWritesByBuilder': 0,
        'unityRuntimePlaymodeTests': 'Separate owner of runtime integration must validate; builder does not claim runtime PASS.',
    }
    ledger_bytes = serialized(updated)
    if LEDGER.read_bytes() != ledger_bytes:
        writes.append((LEDGER, ledger_bytes))
    for path, data in writes:
        path.parent.mkdir(parents=True, exist_ok=True)
        path.write_bytes(data)
    require(digest(gaius_path.read_bytes()) == gaius_before, 'Existing Gaius source changed unexpectedly')
    for record in output_records:
        require(digest((ROOT / record['path']).read_bytes()) == record['sha256'], 'Written data hash mismatch')
    print(json.dumps({'status':'PASS', 'scenes':12, 'branches':36, 'adoptedIds':120,
        'authoredLines':sum(x['authoredLineCount'] for x in output_records),
        'filesWritten':len(writes), 'idempotentNoChange':not writes,
        'gaiusUnchanged':True, 'saveWrites':0},ensure_ascii=False))


if __name__ == '__main__':
    main()
