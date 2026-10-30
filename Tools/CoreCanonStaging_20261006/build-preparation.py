"""Build source-backed, read-only preparation inputs. Never creates game IDs or Assets."""
import copy
import hashlib
import json
from collections import Counter
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
HERE = Path(__file__).resolve().parent
OLD_LEDGER = ROOT / 'Tools/RegistryValidation_20261006/canon-source-ledger.json'

def read(path):
    return json.loads(path.read_text(encoding='utf-8-sig'))

def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()

def utf_sha(text):
    return hashlib.sha256(text.encode('utf-8')).hexdigest()

def write(path, data):
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_text(json.dumps(data, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')

def relative(path):
    return path.relative_to(ROOT).as_posix()

recovery = read(HERE / 'source-recovery.json')
wiring = read(HERE / 'exact-wiring-review.json')
old = read(OLD_LEDGER)
ledger = copy.deepcopy(old)
checks = []
source_by_id = {s['id']: s for s in recovery['sources']}
for source in recovery['sources']:
    raw = source['rawFetchText']
    body = raw.split('<content>', 1)[1].rsplit('</content>', 1)[0]
    checks.append({'kind': 'NOTION_SOURCE_TEXT_AND_BODY_SHA', 'source': source['id'],
                   'pass': utf_sha(raw) == source['rawFetchTextSha256'] and utf_sha(body) == source['contentSha256']})
    if source.get('cachePath'):
        checks.append({'kind': 'NOTION_CACHE_FILE_SHA', 'source': source['cachePath'],
                       'pass': sha(ROOT / source['cachePath']) == source['cacheFileSha256']})
    ledger['sources'].append({k: source[k] for k in
        ('id', 'url', 'title', 'declaredStatus', 'contentSha256', 'rawFetchTextSha256')})

index = {entry['id']: entry for entry in ledger['entries']}
added = upgraded = 0
for row in recovery['resolved']:
    assert row['approvalStatus'] == 'SOURCE_VERIFIED_OWNER_APPROVED_EXISTING'
    refs = row['sourceRefs']
    assert refs
    for ref in refs:
        source = source_by_id[ref['sourceId']]
        assert ref['contentSha256'] == source['contentSha256']
        assert row['id'] in ref['excerpt']
    proof = '; '.join(ref['url'] + ' ' + ref['section'] + ' line ' + str(ref['contentLine']) for ref in refs)
    if row['id'] in index:
        entry = index[row['id']]
        assert entry['status'] not in ('Tombstone', 'Historical', 'Candidate', 'CurrentTargetReview')
        assert entry['kind'] == row['kind']
        upgraded += entry['status'] != 'ApprovedExisting'
        entry['source'] += '; ' + proof
        entry['notes'] += '; ' + row['latestSemanticNote']
    else:
        entry = {'id': row['id'], 'kind': row['kind'], 'status': 'ApprovedExisting',
                 'source': proof, 'notes': row['latestSemanticNote'], 'currentTargetReview': False}
        ledger['entries'].append(entry)
        index[row['id']] = entry
        added += 1
    entry['status'] = 'ApprovedExisting'
    entry['recoveredSourceRefs'] = refs
    entry['latestSemanticStatus'] = row['latestSemanticStatus']

ledger['entries'].sort(key=lambda e: e['id'])
ledger['previousVerification'] = ledger['verification']
ledger['verification'] = dict(ledger['verification'],
    entries=len(ledger['entries']), uniqueIds=len(index),
    countsByStatus=dict(Counter(e['status'] for e in ledger['entries'])),
    countsByKind=dict(Counter(e['kind'] for e in ledger['entries'])),
    sourceRecoveryExactIds=len(recovery['resolved']), addedEntries=added, upgradedEntries=upgraded,
    unresolvedExactIds=[r['id'] for r in recovery['unresolved']],
    latestMeaningIsNotApprovedByExistingIdApproval=True, liveNotionRecheckPerformedByThisAgent=True)
ledger['scope'] = 'Derived read-only source evidence after W1; recovered approval of exact legacy strings never approves new meanings. No Runtime registration or Save migration.'
ledger['derivation'] = {'source': relative(OLD_LEDGER), 'sha256': sha(OLD_LEDGER),
    'recovery': relative(HERE / 'source-recovery.json'), 'sha256Recovery': sha(HERE / 'source-recovery.json')}
ledger['sourceInputs'] = sorted(set(ledger['sourceInputs'] +
    [relative(OLD_LEDGER), relative(HERE / 'source-recovery.json'), relative(HERE / 'exact-wiring-review.json'),
     relative(Path(__file__))] + [s['cachePath'] for s in recovery['sources'] if s.get('cachePath')]))
assert len(index) == len(ledger['entries'])
write(HERE / 'canon-source-ledger.json', ledger)

sources = []
keys_by_url = {}
for source in wiring['sources']:
    if 'id' in source:
        path = HERE / 'wiring-sources' / (source['id'] + '.json')
        write(path, source)
        key = source['id']
        keys_by_url[source['url'].split('?', 1)[0]] = key
        status = 'REVIEW' if source['id'] == '3f05072731a781ab9b62ea1454c6d1ea' else 'CURRENT_LOCKED'
    else:
        path = Path(source['path'])
        key = 'phase7-approved-choices-source'
        status = 'OWNER_APPROVED'
        checks.append({'kind': 'OWNER_LOCKED_CHOICES_SHA', 'source': source['path'],
                       'pass': sha(path) == source['sha256']})
    sources.append({'key': key, 'path': relative(path) if path.is_relative_to(ROOT) else path.as_posix(),
                    'sha256': sha(path), 'approvalStatus': status})

def proof(field, approved=None):
    support = field['sources'][0]
    key = keys_by_url[support['url'].split('?', 1)[0]] if 'url' in support else 'phase7-approved-choices-source'
    status = field['status']
    if approved is None:
        approved = status in ('MeaningLocked', 'ApprovedExistingId', 'ApprovedExistingMeaningRetained',
                               'ApprovedExistingId_ApprovedMeaning', 'ApprovedExistingResultId_MeaningRetained')
    return {'sourceKey': key, 'locator': support.get('section', 'C01/C02 exact source row'),
            'approvalStatus': 'APPROVED' if approved else 'REVIEW'}

events = []
for event_id in ('EV_CORE_C01', 'EV_CORE_C02'):
    asset = next(a for a in wiring['localAssets'] if event_id[8:] in a['path'])
    refs = []
    ops = []
    for row in [r for r in wiring['rows'] if r['eventId'] == event_id]:
        target = row['target']
        for key, kind in (('jobId', 'Job'), ('responsibilityChoiceId', 'Choice'),
                          ('axisId', 'StyleAxis'), ('styleChoiceSetId', 'ChoiceSet')):
            field = target[key]
            if field['value'] is not None:
                refs.append({'id': field['value'], 'kind': kind,
                    'propertyPath': 'targetRows[' + row['jobDisplay'] + '].' + key, 'meaningProof': proof(field)})
        job = target['jobOperation']
        ops.append({k: v for k, v in job['value'].items() if k != 'applyAtNodeId'} |
                   {'keyKind': 'Job', 'meaningProof': proof(job)})
        for method in target['methods']:
            for key, kind in (('sideId', 'StyleSide'), ('choiceId', 'Choice')):
                field = method[key]
                if field['value'] is not None:
                    refs.append({'id': field['value'], 'kind': kind,
                        'propertyPath': 'targetRows[' + row['jobDisplay'] + '].methods[' + method['authoringMethodLabel'] + '].' + key,
                        'meaningProof': proof(field)})
            operation = method['operation']
            if operation['value'] is not None:
                ops.append(operation['value'] | {'keyKind': 'StyleAxis', 'meaningProof': proof(operation)})
    expected_choices = [r['target']['responsibilityChoiceId']['value'] for r in wiring['rows'] if r['eventId'] == event_id]
    assert len(expected_choices) == 4 and len(set(expected_choices)) == 4 and all(expected_choices)
    events.append({'eventId': event_id, 'currentAssetPath': asset['path'], 'currentAssetSha256': asset['sha256'],
        'expectedResponsibilityChoiceIds': expected_choices,
        'meaningProof': {'sourceKey': 'phase7-approved-choices-source', 'locator': event_id[8:] + ' exact target graph not yet approved', 'approvalStatus': 'REVIEW'},
        'openingNodeId': '', 'nodes': [], 'choiceSets': [], 'gates': [], 'operations': ops,
        'completions': [], 'references': refs})

blockers = [{'code': gap['kind'], 'eventId': '', 'propertyPath': 'exact-wiring-review.remainingGaps',
             'message': gap['topic'] + ': ' + gap['detail']} for gap in wiring['remainingGaps']
            if gap['kind'] != 'CanonHandoffGap_OptionalCandidate']
for row in recovery['unresolved']:
    blockers.append({'code': 'EXISTING_ID_APPROVAL_SOURCE_NOT_RECOVERED', 'eventId': 'EV_CORE_C01',
                     'propertyPath': row['id'], 'message': row['latestSemanticNote']})
manifest = {'schemaVersion': 1, 'mode': 'READ_ONLY', 'registryPath': relative(HERE / 'canon-source-ledger.json'),
            'registrySha256': sha(HERE / 'canon-source-ledger.json'), 'sources': sources, 'events': events,
            'blockers': blockers,
            'preparationScope': 'Known target references/operations only. Exact target graphs intentionally absent and blocked. Current asset graphs are not relabeled as target graphs.'}
write(HERE / 'staging-manifest.json', manifest)
verification = {'status': 'PASS' if all(c['pass'] for c in checks) else 'REVIEW_REQUIRED', 'checks': checks,
    'counts': ledger['verification'], 'scope': 'Source byte/body integrity and exact legacy string approval recovery; not latest graph acceptance.'}
write(HERE / 'SOURCE-INTEGRITY-VERIFICATION.json', verification)
print(json.dumps({'sourceIntegrity': verification['status'], 'checks': len(checks),
    'ledgerEntries': len(ledger['entries']), 'added': added, 'upgraded': upgraded,
    'unresolvedExactIds': len(recovery['unresolved']), 'targetEvents': len(events),
    'targetGraphsComplete': False, 'importReady': False}, ensure_ascii=False))
if verification['status'] != 'PASS':
    raise SystemExit(1)
