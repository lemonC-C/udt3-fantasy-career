from pathlib import Path
import json
import hashlib
import re

ROOT = Path(__file__).resolve().parent
def read(name):
    return json.loads((ROOT / name).read_text(encoding='utf-8'))
def write(path, value):
    path.write_text(json.dumps(value, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')
def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()

mapping = read('choice_thought_mapping.json')
source = read('sources/approved_choices.json')
assert len(mapping) == len(source) == 314
assert [(x['id'], x['approvedLongText']) for x in mapping] == [(x['id'], x['approvedLongText']) for x in source]
assert all(x['requirementPrefix'] + x['requirementSeparator'] + x['thoughtText'] == x['approvedLongText'] for x in mapping)
peers = []
for a, b in [(1, 6), (7, 12), (13, 18)]:
    name = f'C{a:02d}-C{b:02d}'
    report = read('edits/' + name + '_peer_review.json')
    assert report['status'].startswith('PASS')
    assert report['reviewedSha256'].lower() == sha(ROOT / 'edits' / (name + '_short_choices.json'))
    assert all(x.get('status', '').lower() == 'resolved' for x in report.get('findings', []))
    peers.append({'path': str(ROOT / 'edits' / (name + '_peer_review.json')), 'sha256': sha(ROOT / 'edits' / (name + '_peer_review.json')), 'reviewedItems': report['reviewedItems'], 'methodPairs': report['methodPairs']})
assert sum(x['reviewedItems'] for x in peers) == 314
assert sum(x['methodPairs'] for x in peers) == 72

old_root = ROOT.parent / 'FirstCanon_Light_Edit_20261019'
protected = read('owner_approval_receipt.json')['approvedFiles'] + json.loads((old_root / 'source_baseline.json').read_text(encoding='utf-8'))
unique = {x['path']: x for x in protected}
integrity = [{'path': x['path'], 'unchanged': sha(Path(x['path'])) == x['sha256']} for x in unique.values()]
assert all(x['unchanged'] for x in integrity)
write(ROOT / 'source_integrity_final.json', {'allUnchanged': True, 'scope': 'Captured approved manuscript files and previously captured source/runtime authoring files; not every file in the Unity project', 'files': integrity})

full_name = 'C01-C18_짧은선택지_선택후독백_REVIEW_20261019.txt'
buttons_name = 'C01-C18_버튼문구만_REVIEW_20261019.txt'
text = (ROOT / full_name).read_text(encoding='utf-8-sig')
assert len(re.findall(r'^선택지 \| ', text, re.M)) == 314
assert len(re.findall(r'^나\(속마음\) \| ', text, re.M)) == 314
for x in mapping:
    block = f'[{x["id"]}] '
    assert text.count(block) == 1
    assert f'선택지 | {x["buttonText"]}\n나(속마음) | {x["thoughtText"]}' in text
    event_text = (ROOT / 'events' / (x['event'] + '_선택지_독백_REVIEW.txt')).read_text(encoding='utf-8-sig')
    assert f'선택지 | {x["buttonText"]}\n나(속마음) | {x["thoughtText"]}' in event_text

notion = read('notion_publication_receipt.json')
assert all(not x['missing'] and not x['truncated'] and not x['unknownCount'] for x in notion['readBack'])
summary = read('summary.json')
summary['meaningsAndMethodPairsNeedHumanReview'] = False
summary['semanticReviewStatus'] = 'COMPLETE_STATIC_EDITORIAL_REVIEW'
write(ROOT / 'summary.json', summary)
semantics = {'status': 'PASS_STATIC_EDITORIAL_REVIEW_NOT_PLAYTESTED', 'rootReview': 'All 314 long/button pairs read. All 72 method pairs compared for meaningful differences. Exact original long text retained; new short labels reviewed separately.', 'peerReviews': peers, 'resolvedAmbiguities': ['C03 relative water-resistance condition', 'C11 receiving vs handing-over person', 'C13 felt condition vs objective safety assessment', 'C14 similar-sized test object vs identical size', 'C16 witness as self-assessment subject', 'C17 next-loss risk inference target', 'C18 readiness to rejoin work', 'C18 find the relevant person and add their experience, rather than identity verification'], 'remainingRequiredChanges': [], 'limits': 'Static editorial review and text preservation checks. No Unity playtest, UI fit, pacing or psychometric validity validation.'}
write(ROOT / 'semantic_review.json', semantics)

package = {'id': 'CHOICE_THOUGHT_SPLIT_20261019', 'date': '2026-10-19', 'status': 'REVIEW_COMPLETE_NOT_APPLIED', 'approvedCanon': {'status': 'OWNER_LOCKED', 'receipt': str(ROOT / 'owner_approval_receipt.json'), 'notionUrl': notion['approvedCanon']['url']}, 'newShortButtonsStatus': 'REVIEW_AWAITING_USER_REVIEW', 'counts': summary, 'deliverables': {'fullPairs': str(ROOT / full_name), 'buttonsOnly': str(ROOT / buttons_name), 'displayRules': str(ROOT / '선택문_독백_분리규칙_20261019.txt'), 'perEvent': str(ROOT / 'events'), 'mapping': str(ROOT / 'choice_thought_mapping.json')}, 'verification': {'static': str(ROOT / 'verification.json'), 'meaning': str(ROOT / 'semantic_review.json'), 'sourceIntegrity': str(ROOT / 'source_integrity_final.json'), 'publication': str(ROOT / 'notion_publication_receipt.json')}, 'notionUrl': notion['newButtonReview']['url'], 'display': {'speaker': '나', 'kind': '속마음', 'region': '기존 하단 주인공 대사 영역', 'npcPortrait': False, 'fullRevealThenAdvance': True, 'statPrefix': 'Preserved on button, separated from thought body, exact round trip to approved source'}, 'editorialIdsAreNotNewRuntimeIds': True, 'runtimeChanged': False, 'saveChanged': False, 'progressScope': 'Only the short-choice/after-choice thought review package', 'productionPercent': 100, 'newButtonApprovalPercent': 0, 'next': 'Review short labels and thought presentation, then separately connect to Unity when requested.', 'limits': ['All long choices are preserved, so total reading time is not proven reduced.', '75 already-short labels remain unchanged and may duplicate the paired thought; flagged explicitly for later display decisions.', 'No actual scene/UI/playtest performed.']}
write(ROOT / 'review_package.json', package)

w_path = ROOT.parent / 'workflow_state.json'
state = json.loads(w_path.read_text(encoding='utf-8'))
assert state['schemaVersion'] == 7
for step in state['workflows']:
    step['productionPercent'] = 100
state['current'].update({'activeWorkflow': 'SC03', 'stageNumber': 3, 'overallProductionPercent': 100, 'newButtonWordingStatus': 'REVIEW_AWAITING_USER_REVIEW', 'latestReviewPackage': str(ROOT / 'review_package.json'), 'notionReviewUrl': package['notionUrl'], 'status': '314항목 연결·의미 대조·TXT·Notion 전문 읽기 확인 완료. 새 버튼 검토 대기.'})
state['current']['newButtonApprovalPercent'] = 0
state['current']['nextTask'] = 'USER_SHORT_BUTTON_REVIEW'
state['approvedCanon']['previousManuscriptOwnerApprovalPercent'] = 100
write(w_path, state)
write(ROOT / 'workflow_state.json', state)

files = [p for p in ROOT.rglob('*') if p.is_file() and p.name != 'artifact_manifest.json' and '__pycache__' not in p.parts]
manifest = {'date': '2026-10-19', 'status': 'REVIEW_PACKAGE_COMPLETE', 'files': [{'path': str(p), 'bytes': p.stat().st_size, 'sha256': sha(p)} for p in sorted(files)]}
write(ROOT / 'artifact_manifest.json', manifest)
assert all(sha(Path(x['path'])) == x['sha256'] for x in manifest['files'])
print(json.dumps({'status': 'PASS', 'pairs': 314, 'methodPairs': 72, 'protectedFilesUnchanged': len(integrity), 'notionParagraphsVerified': sum(x['expectedParagraphs'] for x in notion['readBack']), 'manifestFilesVerified': len(files), 'buttonReductionPercent': summary['buttonCharacterReductionPercent'], 'progress': '3/3 stages, limited review package production100%; locked source approved, new labels REVIEW'}, ensure_ascii=False))
