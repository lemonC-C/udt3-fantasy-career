from pathlib import Path
import hashlib
import json

folder = Path(__file__).resolve().parent
root = folder.parents[1]
validation = folder / 'validation'
source = Path('D:/unity/project/UDT3/UDT3')
clone = Path('D:/Temp/UDT3TrustQuestAudit_20261020')

def read(path):
    return json.loads(path.read_text(encoding='utf-8-sig'))

def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()

api = read(validation / 'multi-trust-quest-audit.json')
prior = read(validation / 'previous-profile34-audit.json')
adapter = read(validation / 'adapter-audit.json')
ui = read(validation / 'native_ui_review.json')
manifest = read(validation / 'post_ui_source_manifest.json')
settings = read(validation / 'clone_settings_restoration.json')
processes = read(validation / 'process_preservation.json')
preservation = read(folder / 'source_preservation.json')
fixtures = read(folder / 'fixtures/provenance_manifest.json')
contracts = read(folder / 'registered_contracts.json')

assert api['status'] == prior['status'] == adapter['status'] == 'PASS'
assert api['passed'] == 21 and api['failed'] == 0
assert api['ownAssertions'] == 4914 and sum(c['assertions'] for c in api['cases'][:-1]) == 4913
assert prior['passed'] == 34 and prior['failed'] == 0 and prior['assertions'] == 3262
assert len(adapter['cases']) == 4 and adapter['assertions'] == 11833
assert ui['status'] == 'PASS_WITH_EXPLICIT_SCOPE' and ui['finalScreens'] == 9
assert ui['historicalFailureScreens'] == 2
assert all(not s['unityErrors'] for s in ui['screens'] if s['finalPass'])
assert all(sha(Path(s['file'])) == s['sha256'] for s in ui['screens'])
assert manifest['status'] == 'PASS' and not manifest['unexpectedDifferences']
assert manifest['productionFiles'] == 3020 and manifest['sourceProductionRuntimeByteIdentical']
critical = []
for record in manifest['files']:
    path = record['path']
    if path.startswith('Assets/_UDT3/Scripts/') and not '/Editor/' in path:
        assert sha(source / path) == record['sourceSha256']
        assert record['byteEqual']
        critical.append(path)
assert settings['status'] == 'PASS' and settings['baselineByteEqual']
for record in settings['files']:
    assert record['byteEqual'] and sha(source / record['path']) == sha(clone / record['path']) == record['restoredSha256']
asset_hash = 'ae3ad1e1bf9f8abf11fb616485cc3aeb127e5b52bd99716421429e08121eedc9'
assert settings['restoredSettingsAssetSha256'] == settings['baselineSettingsAssetSha256'] == asset_hash
assert sha(folder / 'baseline/clone_settings_before_v18_namespace.bin') == asset_hash
assert not processes['ownedCloneRemaining'] and not processes['originalEditorControlled']
assert preservation['status'] == 'PASS' and preservation['unchanged'] == 2046
assert not preservation['unexpected'] and not preservation['missing']
assert all(sha(folder / 'fixtures' / f['file']) == f['sha256'] for f in fixtures['fixtures'])
assert len(fixtures['fixtures']) == 6
assert contracts['scope']['registeredRepresentativeQuestCount'] == 5
assert contracts['scope']['expandedNewSystemNodeCount'] == 36
for record in contracts['sources']:
    assert sha(Path(record['absolutePath'])) == record['sha256']

root_review = {
    'status': 'PASS_WITH_EXPLICIT_SCOPE', 'reviewer': 'root',
    'viewedFinalScreens': [s['file'] for s in ui['screens'] if s['finalPass']],
    'viewedPreRepairFailureScreens': [s['file'] for s in ui['screens'] if not s['finalPass']],
    'notes': [
        'List and detail panel repairs visually rechecked.',
        'Shared fixture list has four arrived rows; five is the registered total, not that screen row count.',
        'Completed fixture list distinguishes four completed and one in-progress quest.',
        'Gaius stage2 detail has actual star2 without a fictitious advanced lesson.',
        'Huram, Gaius and Dido existing basic lessons show 28/6/6 and 60G without row overlap.',
        'E2 entry screen is zero tiles with temporary shared pasture art; no full natural campaign claim.'
    ], 'viewport': '1280x720', 'continuousNaturalPlaythrough': False
}
(validation / 'root_native_ui_review.json').write_text(json.dumps(root_review, ensure_ascii=False, indent=2), encoding='utf-8')

final = {
    'date': '2026-10-21', 'status': 'PASS_WITH_EXPLICIT_SCOPE',
    'scope': 'Workflow C representative five registered trust quests across three NPCs; not all39 quests or a complete campaign.',
    'workflow': {'completedRepresentativeStages': ['A','B','C'], 'currentStage': 'C', 'steps': '5/5', 'percent': 100, 'next': 'D', 'overallGamePercent': None},
    'unityVersion': api['unityVersion'], 'saveVersion': api['saveVersion'],
    'api': {'newScenarios': 20, 'newScenarioAssertions': 4913, 'previousResultSummaryChecks': 1, 'outerAggregateGroups': 21, 'ownAssertions': 4914, 'failed': 0, 'exitCode': 0, 'report': 'multi-trust-quest-audit.json'},
    'previousRegression': {'aggregateScenarios': 34, 'assertions': 3262, 'failed': 0, 'report': 'previous-profile34-audit.json'},
    'adapter': {'scenarios': 4, 'assertions': 11833, 'alreadyIncludedAsOnePreviousGroup': True, 'report': 'adapter-audit.json'},
    'nativeUi': {'finalScreens': 9, 'historicalFailureScreens': 2, 'rootViewedFinalScreens': 9, 'viewport': '1280x720', 'input': 'Native Unity Canvas and EventSystem pointer events in explicit pre-Play fixtures', 'newFinalDisplayChangesCompiled': True, 'report': 'native_ui_review.json', 'rootReview': 'root_native_ui_review.json', 'naturalCampaignPlayedFromZero': False, 'allGeometryDiagnosticsClaimedPass': False},
    'registered': {'quests': 5, 'npcCount': 3, 'newQuests': 4, 'systemNarrationNodes': 36, 'remainingOf39': 34, 'regions': ['W1','S1','S2','E2'], 'sharedMaterial': 'RESOURCE_RESIN_LUMPS', 'sharedRequiredTotal': 6, 'completionAffinityRequested': 2, 'newIntermediateOrAdvancedLessonCount': 0},
    'migration': {'genuineFixtureCount': 6, 'versions': [20,21,22], 'save22ProducedByPreviousSerializer': 3, 'priorActualSave22ActiveW1CombatCheckpoint': 1, 'oldRawBytesAndFrozenXpPreserved': True, 'userSaveMigratedDuringThisWork': False},
    'preservation': {'referenceFilesBefore': 2059, 'allowedExistingCodeModified': 13, 'referenceFilesUnchanged': 2046, 'unexpected': [], 'deleted': [], 'finalCloneProductionFiles': 3020, 'currentRuntimeSourcesRehashedByRoot': len(critical), 'cloneOnlyAdaptedAuditFiles': manifest['adaptedTestFiles'], 'cloneSettingsFilesRestored': len(settings['files']), 'settingsAssetSha256': asset_hash, 'baselineCloneSettingsBytesMatch': True, 'remainingOwnedEditors': [], 'originalEditorControlled': False, 'userSaveAccessed': False, 'resourcesScenesDataAndSettingsPreserved': True, 'progressionProfilesAnd42RewardDefinitionsPreserved': True},
    'limits': ['New4 quests have factual system narration only, no approved full NPC scripts.', 'Regional art/enemies temporarily reuse pasture/sprout.', 'Only representative material pools, not all14 regions.', 'A legal fourth simultaneous active quest is unavailable in the3-NPC registered subset; overflow gameplay is not claimed tested.', 'Onboarding two routes, actual first24 slots and card0/1 C01 demo regression remain Workflow D.', 'Natural firstyear and fiveyear growth remain Workflow E.', 'No new XP/Gold/cards, advanced lessons or full release claim.'],
    'notion': 'https://app.notion.com/p/4005072731a781afa1f2c890ff986bbf'
}
notion_receipt = folder / 'notion_final_readback_receipt.json'
if notion_receipt.is_file():
    notion_verified = read(notion_receipt)
    assert notion_verified['status'] == 'PASS'
    final['documentation'] = {
        'notionLatestAndFourParentsReadBack': True,
        'previousNotionBodiesExactPreserved': all(p['previousBodyExactPreserved'] for p in notion_verified['parents']),
        'notionReceipt': '../notion_final_readback_receipt.json',
        'handoffReceipt': '../handoff_preservation_final.json'
    }
(validation / 'final_verification.json').write_text(json.dumps(final, ensure_ascii=False, indent=2), encoding='utf-8')

pending = '현재 C단계5/5 · 95%: 기능검사 통과, 마지막 완료/수업 화면 검수와 테스트 환경 정리 중.'
complete = '현재 C단계5/5 · 100%: 대표5건 구현·기능·제한된 화면 검수 완료. A/B/C 대표 범위 완료, 다음 D. 전체 게임 완성률은 아니다.'
tail = '''

## v18 최종 인수 — 2026-10-21

C의 대표5의뢰 구현·기능·1280×720 화면9종 검수를 완료했다. 최신은 Save23이며 v17 이하의 다음C/Save22 표기는 당시 이력이다. 신규20사례4,913단언+회귀요약1단언, 기존34사례3,262단언은 별도로 모두 통과했다. adapter4/11,833은 기존집계의 상세다. 수정 전 표시 실패2장은 보존하고 통과9장에서 제외했다. 실제 원본/clone3,020파일 대조·29개 설정 바이트 복원·소유Editor종료·원본Editor미조작을 기록했다. 생산 기준2,059중 허용C#13개 외에는 동일하다.

기존 가이오1 원고와 성장 정의/확정XP를 보존했고 새4건은 시스템 나레이션만 사용한다. 지역배경/적은 임시 공유하며 없는 상위수업을 해금하지 않는다. 추적3상한은 있지만 이 대표3NPC 범위로 합법4번째 초과활성 플레이를 검사한 것은 아니다. 자연첫해/5년·전체39의뢰·모든해상도·배포본 완주는 아직이다.

최종 근거: output/multi_quest_implementation_v18_20261021/구현_검증_보고.md, validation/final_verification.json, validation/test_report.md, validation/native_ui_review.json, validation/root_native_ui_review.json, validation/post_ui_source_manifest.json, validation/clone_settings_restoration.json, registered_contracts.json, 화면_문구_전문.txt. 다음 D에서 두 신규가이드·60G·기억카드가이드·실제24칸·C01·카드0/1전투·저장재개를 점검하고 E에서 실제 첫해/5년을 재검산한다.

최신 노션: https://app.notion.com/p/4005072731a781afa1f2c890ff986bbf
'''
handoff = []
for name in ['HANDOFF_20261021.md', 'PROJECT_CONTEXT.md', 'NEW_CHAT_START_20261021.txt']:
    path = root / name
    text = path.read_text(encoding='utf-8-sig')
    if pending in text:
        text = text.replace(pending, complete, 1)
    assert complete in text
    if '## v18 최종 인수 — 2026-10-21' not in text:
        text += tail
    path.write_text(text, encoding='utf-8')
    old = (folder / 'backups' / name).read_text(encoding='utf-8-sig')
    assert old in text
    handoff.append({'file': name, 'previousTextPreserved': True, 'latestAtTop': text.index('v18') < 60, 'finalPercent': 100})
(folder / 'handoff_preservation_final.json').write_text(json.dumps(handoff,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({'status':final['status'],'apiNew':20,'prior':34,'finalUiScreens':9,'runtimeHashesChecked':len(critical),'settingsFiles':len(settings['files']),'handoff':handoff},ensure_ascii=True))
