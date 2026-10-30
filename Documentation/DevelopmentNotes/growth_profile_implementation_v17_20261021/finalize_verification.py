"""Aggregate completed owned evidence; no access to user save directories."""
import hashlib
import json
from pathlib import Path

folder = Path(__file__).resolve().parent
validation = folder / 'validation'
def read(path):
    return json.loads(path.read_text(encoding='utf-8-sig'))
def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()
def write(path, value):
    path.write_text(json.dumps(value, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')

api = read(validation / 'progression-profile-audit.json')
adapter = read(validation / 'adapter-audit.json')
ui = read(validation / 'native_ui_review.json')
sync = read(validation / 'post_ui_source_manifest.json')
preserved = read(folder / 'source_preservation_current.json')
notion = read(folder / 'notion_record_receipt.json')
if (folder / 'notion_final_page.json').is_file():
    final_notion = read(folder / 'notion_final_page.json')
    assert all(final_notion['checks'].values())
    notion['latestPageFinalReadback'] = final_notion['checks']
    notion['finalPageSnapshot'] = 'notion_final_page.json'
    write(folder / 'notion_record_receipt.json', notion)
exit_receipt = read(validation / 'final_execution_exit.json')
assert api['status'] == 'PASS' and (api['passed'], api['assertions'], api['failed']) == (34, 3262, 0)
assert adapter['status'] == 'PASS' and len(adapter['cases']) == 4 and adapter['assertions'] == 11833
assert exit_receipt['exitCode'] == 0 and exit_receipt['hasExited']
assert sync['status'] == 'PASS' and sync['productionCodeAndGrowthDefinitionExactMatch']
assert all(row['expectedMatch'] for row in sync['files'])
assert not preserved['deleted'] and not preserved['unexpected_modified']
assert notion['status'] == 'PASS' and all(row['bodyPreservedExact'] for row in notion['checks'])
assert len(ui['finalCaptures']) == 6 and not ui['pixelClippingOrRowOverlapObservedInFinalCaptures']
for capture in ui['finalCaptures']:
    assert sha(Path(capture['copy'])) == capture['sha256']
    assert Path(capture['receipt']).is_file()

source = Path(sync['source'])
clone = Path(sync['clone'])
critical = preserved['modified'] + [
    'Assets/_UDT3/Scripts/Runtime/ProgressionProfile.cs',
    'Assets/_UDT3/Scripts/Runtime/ProgressionActivityRules.cs',
    'Assets/_UDT3/Scripts/Runtime/ProgressionSaveEnvelope.cs',
    'Assets/_UDT3/Scripts/Editor/ProgressionProfileAudit.cs',
    'Assets/_UDT3/Resources/Growth/ProgressionCurriculumV17.json',
]
critical_receipts = []
for relative in critical:
    current_hash, clone_hash = sha(source / relative), sha(clone / relative)
    assert current_hash == clone_hash, relative
    critical_receipts.append(dict(path=relative, sha256=current_hash))

# A process-output stream had been saved with a .json filename. Preserve that
# output as a log, then replace only the receipt with directly rechecked facts.
settings_receipt = validation / 'clone_settings_restored.json'
try:
    read(settings_receipt)
except (ValueError, UnicodeError):
    log = validation / 'logs' / 'clone_restore_process_output.log'
    if not log.exists():
        log.write_bytes(settings_receipt.read_bytes())
baseline_settings = folder / 'clone_project_settings_before_namespace.bin'
cloned_settings = clone / 'ProjectSettings/ProjectSettings.asset'
source_settings = source / 'ProjectSettings/ProjectSettings.asset'
assert baseline_settings.read_bytes() == cloned_settings.read_bytes() == source_settings.read_bytes()
settings = dict(status='PASS', cloneRestoredByteExact=True,
                expectedSha256=sha(baseline_settings), restoredSha256=sha(cloned_settings),
                productionSettingsSha256=sha(source_settings),
                baseline=str(baseline_settings), clone=str(cloned_settings),
                productionSettingsWritten=False,
                originalMislabeledProcessOutput='logs/clone_restore_process_output.log')
write(settings_receipt, settings)

owned_exits = [read(validation / name) for name in [
    'final_execution_exit.json', 'current_visual_fixed_exit.json',
    'legacy_visual_fixed_exit.json', 'current_dido_fixed_exit.json',
    'legacy_dido_fixed_exit.json']]
assert all(item['hasExited'] and item['exitCode'] == 0 for item in owned_exits)
result = {
    'date': '2026-10-21', 'status': 'PASS',
    'scope': 'Workflow B implementation, functional/storage regression and limited native menus; not complete game or demo balance approval.',
    'workflow': {'completed': ['A', 'B'], 'next': 'C', 'currentStageSteps': '5/5', 'currentStagePercent': 100, 'overallGamePercent': None},
    'unityVersion': api['unityVersion'], 'saveVersion': api['saveVersion'],
    'api': {'aggregateItems': 34, 'assertions': 3262, 'failed': 0, 'report': 'progression-profile-audit.json', 'exitCode': 0},
    'adapter': {'scenarios': 4, 'assertions': 11833, 'aggregateAlreadyIncludesOneAdapterGroup': True, 'report': 'adapter-audit.json'},
    'nativeUi': {'screens': 6, 'viewport': ui['viewport'], 'actualPointerMenus': True,
                 'renderedContinuousPlaythrough': False, 'rowOverlapFixVisuallyRechecked': True,
                 'allGeometryFlagsPassClaimed': False, 'report': 'native_ui_review.json'},
    'profile': {'legacy': api['legacyId'], 'current': api['currentId'],
                'legacyDefinitionHash': api['legacyHash'], 'currentDefinitionHash': api['currentHash'],
                'regularNewGameCurrent': True, 'standaloneDebugLegacy': True},
    'preservation': {'originalReferenceTextFiles': preserved['baseline_reference_files'],
                     'allowedExistingCodeModified': len(preserved['modified']),
                     'unmodifiedReferenceFiles': preserved['unmodified'], 'unexpectedModified': [], 'deleted': [],
                     'sourceCloneProductionFiles': sync['productionCodeAndGrowthDefinitionFiles'],
                     'sourceCloneProductionHashesMatch': True, 'criticalCurrentHashes': critical_receipts,
                     'cloneSettingsByteExact': True, 'cloneSettingsSha256': settings['restoredSha256'],
                     'ownedFinalEditorsExited': owned_exits, 'originalEditorControlled': False, 'userSaveAccess': False},
    'notion': {'latestPage': notion['latestPage'], 'fourParentOrSpecBodiesPreservedExactly': True,
               'record': '../notion_record_receipt.json'},
    'limits': ['Explicit profile fixtures and seeded/boundary API states, not natural upbringing.',
               'No all-route first24-slot/C01-card0-or1 balance approval.',
               'No five-year campaign or Windows release build verification.',
               'Native menu checks only at1280x720; some glyph bearing geometry flags remain.'],
    'next': 'C: multiple NPC quests, shared inventory and tiered lesson access; D: real new-guide/C01 regression; E: first-year/five-year balance.',
}
write(validation / 'final_verification.json', result)
report_path = folder / '구현_검증_보고.md'
report = report_path.read_text(encoding='utf-8-sig')
if '## 11. 기록과 최종 증거' not in report:
    report += '\n## 11. 기록과 최종 증거\n\n'
    report += '최신 노션: ' + notion['latestPage'] + ' . 성장·기존 v16 명세·의뢰·탐방의 상단4곳에 연결하고 기존 본문 전체가 정확히 보존됐는지 다시 읽어 확인했다. `notion_record_receipt.json`이 근거다.\n\n'
    report += '최종 프로덕션 코드·성장 정의236개의 원본/clone SHA가 일치한다. 검수 clone 설정은 이전 바이트로 복원했고 마지막 검증용 Editor들은 종료코드0으로 종료했다. `validation/post_ui_source_manifest.json`, `clone_settings_restored.json`, `final_verification.json`, `test_report.md`와6개 최종 PNG를 함께 보관한다.\n\n'
    report += 'HANDOFF_20261021.md·PROJECT_CONTEXT.md·NEW_CHAT_START_20261021.txt도 v17로 갱신했다. 이전 내용은 당시 이력으로 보존했다. 전체 개발의 다음 단계는 C이며 추가 구현을 완료한 것으로 기재하지 않았다.\n'
    report_path.write_text(report, encoding='utf-8')
(folder / '구현_검증_보고.txt').write_text(report, encoding='utf-8')
print(json.dumps({'status': result['status'], 'apiItems': 34, 'uiScreens': 6,
                  'criticalSourceFilesRechecked': len(critical_receipts),
                  'settingsByteExact': True, 'notionBodiesPreserved': 4}, ensure_ascii=False))
