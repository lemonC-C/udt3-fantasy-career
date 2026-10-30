from pathlib import Path
import json
import hashlib
import shutil

ROOT = Path(__file__).resolve().parent
WORKFLOW = ROOT.parent / 'workflow_state.json'
DATE = '2026-10-19'

def read(name):
    return json.loads((ROOT / name).read_text(encoding='utf-8'))

def write(path, data):
    path.write_text(json.dumps(data, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')

def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()

checks = read('verification.json')
assert checks['allPassed']
assert (checks['changedNarrations'], checks['choiceItemsReviewed'], checks['choiceItemsChanged']) == (19, 314, 141)
notion = read('notion_publication_receipt.json')
assert all(not x['missing'] and not x['truncated'] and not x['unknownCount'] for x in notion['fullTextReadBack'])
baseline = read('source_baseline.json')
source_checks = [{'path': x['path'], 'unchanged': Path(x['path']).is_file() and sha(Path(x['path'])) == x['sha256']} for x in baseline]
assert all(x['unchanged'] for x in source_checks)
write(ROOT / 'source_integrity_final.json', {'date': DATE, 'scope': '56 captured source/reference/runtime authoring files; not a claim about every file in the Unity project', 'allUnchanged': True, 'files': source_checks})

legacy_path = ROOT / 'legacy_rework_workflow_state_20261018.json'
if not legacy_path.exists():
    shutil.copyfile(WORKFLOW, legacy_path)
legacy = json.loads(legacy_path.read_text(encoding='utf-8'))
legacy_current = legacy['current']
independent = {
    'date': DATE,
    'status': 'NO_MANDATORY_MEANING_CHANGE_FOUND',
    'rootReview': 'All 141 changed choice labels and 19 narration edits read against the first-canon role, method, condition and outcome context. No new dialogue or event facts introduced.',
    'reviewedEditFiles': [
        {'path': str(ROOT / 'edits' / name), 'sha256': sha(ROOT / 'edits' / name), 'independentReviewer': reviewer}
        for name, reviewer in [
            ('C01-C06_edits.json', '/root/firstcanon_light_y2_y3'),
            ('C07-C12_edits.json', '/root/firstcanon_light_y1_y2a'),
            ('C13-C18_edits.json', '/root/firstcanon_light_y1_y2a')
        ]
    ],
    'specificBoundaryChecks': [
        'C16 Bard E interaction retains exchange of two memories without implying agreement.',
        'C18 Healer retains rest and voluntary rejoining choice, not mandatory resumption.',
        'C13 reserve minimum and immediate refill threshold remain unchanged.',
        'C15 Patch03 blind verification vs prior mid-result sharing is recorded as an original implementation tension, not redesigned.'
    ],
    'limits': 'Editorial/static review. Not a playtest, psychometric validation, proof of fun or normal-growth reachability. Quoted-dialogue counter checks alone do not prove unquoted content order; full allowed-replacement construction and final reader review are separate evidence.'
}
write(ROOT / 'independent_review.json', independent)

full_name = 'C01-C18_1차원고_나레이션_선택지_표현수정_REVIEW_20261019.txt'
choice_name = 'C01-C18_선택지만_REVIEW_20261019.txt'
diff_name = 'C01-C18_문구_전후비교_20261019.txt'
package = {
    'id': 'FIRST_CANON_LIGHT_EDIT_20261019',
    'date': DATE,
    'status': 'REVIEW_TEXT_COMPLETE_NOT_APPLIED',
    'request': read('editorial_contract.json')['request'],
    'baseline': read('sources/source_info.json'),
    'sourceLayers': {'narrativePhysicalPages': [14, 108], 'skillRemapPhysicalPages': [112, 144], 'finalChoicesPhysicalPages': [147, 164], 'C08ApprovedPatch01PhysicalPage': 197, 'gameFormPatch03SummaryPhysicalPage': 194},
    'scope': 'C01-C18 first-canon narration and choice wording only; no structural or dialogue rewrite.',
    'counts': {'events': 18, 'narrationsChanged': 19, 'choicesReviewed': 314, 'choicesChanged': 141, 'choicesRetained': 173, 'roles': 72, 'methodChoices': 144, 'activeBasicActions': 37, 'sameStatDeepActions': 12},
    'deliverables': {'fullManuscript': str(ROOT / full_name), 'choicesOnly': str(ROOT / choice_name), 'beforeAfterWithTwoPerspectives': str(ROOT / diff_name), 'perEventDirectory': str(ROOT / 'events')},
    'verification': {'staticChecks': str(ROOT / 'verification.json'), 'independentReview': str(ROOT / 'independent_review.json'), 'finalSourceIntegrity': str(ROOT / 'source_integrity_final.json'), 'notionReadback': str(ROOT / 'notion_publication_receipt.json')},
    'notion': {'mainUrl': notion['main']['url'], 'fullTextPages': notion['yearPages'], 'history': notion['history']},
    'workflow': {'scope': 'Only this first-canon wording-review package production, not whole game or old rework program', 'stage': 'LC03', 'stageNumber': 3, 'stagesTotal': 3, 'productionPercent': 100, 'newWordingApproval': 'AWAITING_USER_REVIEW', 'legacyState': str(legacy_path)},
    'preserved': ['All original dialogue/quotes/lyrics', 'Event and scene order', 'Original role order and method axes', 'Stat requirements and optional-use/skip rules', 'Original outcome and reward boundaries', 'C11 DATA_PENDING', 'C18 Stat0', 'Original source stat label 직감'],
    'runtimeChanged': False,
    'latestExecutable': legacy_current.get('latestExecutable'),
    'latestExecutableScope': 'Existing implementation retained, not rolled back or updated to this manuscript.',
    'next': 'User manuscript review of changed wording. No automatic structural rework or Unity adoption.',
    'limitations': ['No game/runtime test in this wording-only task.', 'Original C15 method/game-form boundary and C11 unresolved quantities remain explicit rather than invented.', 'Original source approval is preserved; new wording is REVIEW.']
}
write(ROOT / 'review_package.json', package)

state = {
    'schemaVersion': 6,
    'baselineVersion': 'FIRST_CANON_LIGHT_EDIT_20261019',
    'date': DATE,
    'project': legacy.get('project'),
    'progressScope': '이번 C01-C18 1차 원고 복귀·나레이션·선택지 표현 정리 검토본 제작. 게임 전체·Unity 적용·이전 대규모 개편의 진행률과 별개.',
    'baselineDecision': {'userQuote': package['request'], 'source': package['baseline'], 'authority': '사용자의 원고 기준 복귀·표현 수정 실행 지시. 새 문구 전문 승인이나 Unity 롤백 승인이 아니다.'},
    'progressContract': {'denominator': 100, 'unit': 'limited wording review package', 'productionAndApprovalSeparate': True, 'previousProgressNotTransferred': True},
    'workflows': [
        {'id': 'LC01', 'title': '1차 원문·승인 부록 기준 확인', 'weight': 20, 'productionPercent': 100, 'status': 'complete'},
        {'id': 'LC02', 'title': 'C01-C18 나레이션·선택지 표현 정리', 'weight': 60, 'productionPercent': 100, 'status': 'complete'},
        {'id': 'LC03', 'title': '원문 대조·독립 검토·TXT·Notion 기록', 'weight': 20, 'productionPercent': 100, 'status': 'complete'}
    ],
    'current': {'activeWorkflow': 'LC03', 'activeTask': 'LC03-REVIEW-RELEASE', 'stageNumber': 3, 'stagesTotal': 3, 'status': '검토본 제작·원문 대조·전체 전문 Notion 게시 확인 완료. 새 문구 사용자 검토 대기.', 'overallProductionPercent': 100, 'overallApprovalPercent': 0, 'approvalPercentMeaning': '새 표현 검토본의 승인율만 표시; 1차 승인 원문의 승인 지위와 이전 구현 승인율을 취소·변경하지 않음.', 'workflowProductionPercent': 100, 'latestReviewPackage': str(ROOT / 'review_package.json'), 'notionReviewUrl': notion['main']['url'], 'nextTask': 'USER_WORDING_REVIEW', 'nextDeliverable': '사용자 검토 피드백에 따른 제한된 문구 수정', 'latestExecutable': legacy_current.get('latestExecutable'), 'latestExecutableScope': package['latestExecutableScope']},
    'legacyPlan': {'status': 'SUPERSEDED_FOR_MANUSCRIPT_BASELINE_PRESERVED_AS_HISTORY', 'path': str(legacy_path), 'sha256': sha(legacy_path), 'historicalProgress': {'WF02': legacy_current['workflowProductionPercent'], 'production': legacy_current['overallProductionPercent'], 'approval': legacy_current['overallApprovalPercent']}, 'approvalEvidencePreservedVerbatimInSnapshot': True, 'previousNextTaskNotAutomaticallyContinued': legacy_current.get('nextTask')},
    'implementation': {'changed': False, 'userEditsPreserved': True, 'saveChanged': False},
    'reviewGates': [{'id': 'LIGHT_WORDING_OWNER_REVIEW', 'state': 'awaiting_user_review', 'scope': '19 narration changes and 141 choice-wording changes; original source unchanged', 'approved': False}],
    'notion': package['notion'],
    'changeLog': [{'date': DATE, 'change': '1차 정본을 새 원고 작업 기준으로 복귀. 후속 개편 보존/하위 보관. 이번 제한된 제작 분모를20/60/20으로 새로 분리.', 'oldPlanProductionPercent': 37, 'newLimitedTaskProductionPercent': 100, 'comparableProgress': False}]
}
write(ROOT / 'light_edit_workflow_state.json', state)
write(WORKFLOW, state)
assert json.loads(WORKFLOW.read_text(encoding='utf-8'))['current']['latestReviewPackage'] == str(ROOT / 'review_package.json')
assert sha(legacy_path) == state['legacyPlan']['sha256']
print(json.dumps({'status': 'FINAL_PACKAGE_PREPARED', 'sourceFilesUnchanged': len(source_checks), 'events': 18, 'narrationsChanged': 19, 'choicesReviewed': 314, 'choicesChanged': 141, 'notionFullTextReadBack': True, 'workflowScope': state['progressScope'], 'productionPercent': 100, 'newWordingApproval': 'AWAITING_USER_REVIEW'}, ensure_ascii=False))
