from pathlib import Path
import hashlib
import json
import re

here = Path(__file__).resolve().parent
repo = here.parents[1]
audit = here / 'audit-01'

def read(path):
    return json.loads(path.read_text(encoding='utf-8-sig'))

def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()

def write_json(name, value):
    (here / name).write_text(json.dumps(value, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')

def write_md(name, value):
    value = re.sub(r'(?<![`:/A-Za-z0-9_-])[A-Za-z0-9_-]+\.(?:md|json|cs|py|ps1|meta)(?![`A-Za-z0-9_])', lambda match: '`' + match.group(0) + '`', value)
    (here / name).write_text(value.rstrip() + '\n', encoding='utf-8')

runtime = read(audit / 'core-c02-phase7-report.json')
runner = read(audit / 'runner-summary.json')
independent = read(here / 'independent-candidate-verification.json')
manifest = read(here / 'candidate-manifest.json')
packet = read(here / 'c02-phase7-candidate.json')
assert runner['exitCode'] == runner['compileErrors'] == runner['compileWarnings'] == 0
assert runner['allMarkersPresent'] and runner['ownerSave'] == runner['productionSource'] == 'UNCHANGED'
assert runtime['routes'] == 12 and runtime['results'] == 6 and runtime['policyProbes'] == 8
assert runtime['candidateReferenceErrors'] == runtime['candidateReferenceGaps'] == 0
assert runtime['c01CandidateRegressionPassed'] and runtime['legacyRegressionPassed']
assert independent['errors'] == 0 and independent.get('rootExecutedRuntimeEvidenceReview'), 'Final independent Runtime review is required.'
assert independent['rootExecutedRuntimeEvidenceReview']['status'] == 'ROOT_EXECUTION_EVIDENCE_CHECKED'
assert manifest['candidateSha256'] == sha(here / 'c02-phase7-candidate.json')
before = read(audit / 'source-manifest-before.json')
assert before == read(audit / 'source-manifest-after.json')
assert (audit / 'owner-save-fingerprint-before.txt').read_bytes() == (audit / 'owner-save-fingerprint-after.txt').read_bytes()

workflow = {'completed': ['W0', 'W1', 'W2', 'W3'], 'currentCompletedStage': 'W3', 'next': 'W4',
            'total': 13, 'ratio': 4 / 13, 'percent': 400 / 13, 'reportPercent': 31,
            'scope': 'latest canon transition stage count, not whole-game/shipping/time percentage'}
receipt = {'status': 'W3_C02_CANDIDATE_ACCEPTED / LIVE_PROMOTION_PENDING_W4', 'date': '2026-10-06',
           'workflow': workflow, 'candidateSha256': sha(here / 'c02-phase7-candidate.json'),
           'manifestSha256': sha(here / 'candidate-manifest.json'),
           'runtimeReportSha256': sha(audit / 'core-c02-phase7-report.json'),
           'runnerSummarySha256': sha(audit / 'runner-summary.json'),
           'independentReportSha256': sha(here / 'independent-candidate-verification.json'),
           'adoption1Sha256': sha(here / 'adoption1.json'), 'ledgerSha256': sha(here / 'canon-source-ledger.json'),
           'saveVersion': 14, 'productionImportAccepted': False, 'productRenderPassClaimed': False,
           'remainingGates': ['W4_SAVE_MEANING_MIGRATION_AND_LIVE_CATALOG', 'W5_GRAPHICAL_AND_LIFE_INTEGRATION_OWNER_PLAY'],
           'manifestPolicy': 'The executed pre-acceptance manifest and previous preparation snapshots are preserved. This separate receipt closes candidate Runtime/source acceptance; graphical and live/migration gates remain.'}
write_json('CANDIDATE-ACCEPTANCE.json', receipt)
write_json('WORKFLOW-CURRENT.json', workflow)

canon_auto = sum(row['automaticCheckpoints'] for row in runtime['routeRows'])
canon_manual = sum(row['manualAuditSnapshots'] for row in runtime['routeRows'])
report = f'''# W3 최신 C02 후보 구현·수용 — 4/13 약31%

2026-10-06. W3 네 번째 단계 완료: 최신 C02 candidate 수용. Production Catalog·과거 저장 이행은 W4, 실제 생활/화면 대표 플레이는 W5다. SaveVersion14를 유지한다.

## 실제 검수 결과

| 항목 | 결과 |
| --- | --- |
| 최신 C02 | 12경로 / 6결과 / 경계·자발적 skip8개 |
| C02 assertion | {runtime['assertions']} |
| C02 Disk Resume | {runtime['diskResumes']} = 자동확정{runtime['automaticCheckpoints']} + 수동 검수 저장{runtime['manualAuditSnapshots']} |
| 정본12경로 재개 | {canon_auto + canon_manual} = 자동{canon_auto} + 수동{canon_manual} |
| 별도8정책 재개 | {runtime['diskResumes'] - canon_auto - canon_manual} |
| 중복 완료 재저장 probe | {runtime['idempotentCompletionCheckpoints']} / 상태·기억 불변 |
| source/후보/증거 독립 검수 | {independent['checksPerformed']}검사 / 오류0 |
| 최신 C01 재실행 | 14경로7결과 / 4971검사 / Disk Resume172 |
| 기존 회귀 | C01 7경로·C02 책임4 / Registry85·Staging200·Location145 |
| C02 typed 참조 | ERROR0 / GAP0 |
| C# 컴파일 | 오류0 / 경고0 / Unity exit0 |
| 입력/기존 저장 보존 | 보호 입력{len(before)}파일 동일 / Owner Save fingerprint 동일 |

이전 Location 감사의 GAP45는 옛 scene별 장소 backfill 미구현 진단이며 새 C02 참조 GAP가 아니다. 후보 Event Location은 모든41Node에서 read-only 조회를 통과했다. 이 보고는 Registry6 전체 채택이나 현행 Catalog 전체 최신화 PASS를 선언하지 않는다.

## 구현된 동작

공통 책임 선택에서 확정한 Branch의 JobEvidence1개만 기록한다. Method 확정 시 Style1개만 기록하고, 수행 시작 SCENE에서 STYLE_CONFIRMED 자동 저장한다. 승인된 N_C02_C_CLASSIFY1개가 상인 E/I 수행과 기존 Result를 분리한다. 결과는 RESULT 진입 시 Active ResultNode로 기록하고 완료99에서 공통 Memory1개·EventMemory1개·EventCompleted1개가 확정된다.

장인은 재주16 Basic 실제 행동을 거쳐야 재주28 Deep Gate에 들어간다. 재주28이어도 Basic을 건너뛰면 BASE다. 27은 DEEP 잠금, 28에서 Deep를 자발적으로 건너뛰면 BASIC이다. 지도자/상인/전령에는 능력 추가 선택이나 옛 학문16 선택을 붙이지 않았다.

C01을 실제 완료한 Save14에서 transient Catalog로 C02에 handoff한 뒤 clean opening을 확인했다. 책임·Style·능력·완료 자동 checkpoint, Scene/Result 검수용 수동 snapshot을 disk에서 재읽고 generic autoBoot으로 재개했다. 재개는 Node Operation을 재적용하지 않으며 명시적 재적용 probe도 증거와 상태를 바꾸지 않는다. 같은 Event의 다른 책임/Method와 재시작은 거부한다.

## 원고·ID·완료 bridge

원고208문장·선택16문구, SourceNode33block·조건39variant를 승인 출처와 대조했다. 새 영구 Dialogue/Variant/Text ID를 만들지 않고 기존 SourceNode/Choice/Gate/destination fallback을 사용했다. 지도자 T/F의 실제 조율, 상인 E/I 분류, 전령 J/P 실제 인계·공용끈 찾기/사용1회를 표시한다. C/D 입고는 각자1회이며 공통 오후 입고를 다시 지나지 않는다.

Operation13개는 Job4·Style8·공통 Memory setter1개다. OP_C02_WRITE_EVENT_MEMORY는 승인 출처 provenance로 보존하고, 기존 CoreCompletionCommitter→EventMemoryCommitter 완료 transaction에 연결했다. 별도 native handler나 saved Operation receipt가 있었다고 주장하지 않는다.

지워진 표시는 silent Visual Seed이고 발견 Memory/Flag/Reveal/Journal로 기록하지 않는다. 미승인 Branch Memory4개, 자동 Trust/Familiarity, 카드·금전·보상은 추가하지 않았다. Player/resources/inventory·NPC관계·Life/Routine/Visit 상태와 이전 C01 증거/기억이 C02 전후 동일하다.

## 변경 파일과 버전

새 Editor Builder/Audit와 .meta4개, 후보 JSON/manifest·W3 전용 대장·Owner1 채택·source 연결·실행 도구/증거만 추가했다. 기존 C01/C02 Production Asset와 Catalog, shared Runtime/UI/RunState 코드의 의미를 바꾸지 않았다. generic data=content, code=rules 구조를 유지한다. Save14와 후보 ContentSchema2/ContentVersion2다.

실행 전 검토에서 감사의 B/D Operation 기대값을 실제 승인 suffix로 바로잡았고, Stat Gate의 연결을 generic Runner의 실제 conditionRoutes[0] 계약으로 바로잡았다. 수정 후 정적 검수와 Unity 첫 실행 audit-01을 통과했다. 최종 packet을 실행한 뒤 내용이나 manifest를 고쳐 PASS로 만들지 않았다.

## 검수 한계와 다음 단계

이번은 transient candidate Runtime 수용이다. live Catalog 적용과 Owner Save migration, 문장 단위 cursor 저장, 실제 배경/타이핑/클릭/생활 통합 화면을 통과한 것으로 확대하지 않는다. Save14는 Core 대사 cursor를 저장하지 않으며 재개하면 checkpoint Node 첫 문장부터 보일 수 있다. silent Visual Seed/빈 B_ENTER의 실제 UI placeholder 처리도 W5에서 확인한다.

다음 한 기능 W4는 과거 선택/직업/방법 이력 의미를 보존하면서 최신 C01/C02를 실제 Catalog에 적용하는 작업이다. 실제 저장 구조 변경이 필요해 구현할 때만 SaveVersion을 증가시킨다. 마이그레이션·다시 실행·무관한 NPC/Life 상태·모든 현행 참조 오류0을 확인하고 W5 Owner 대표 플레이로 연결한다.

원고 전문과 이전 준비/검수 기록은 기존 하위 문서를 그대로 보존했다. 실행 당시 manifest의 pending 문구는 historical 입력 상태이고 새 CANDIDATE-ACCEPTANCE.json이 W3 후보 수용 권위값이다.
'''
write_md('CURRENT-IMPLEMENTATION-REPORT.md', report)

stages = [('W0', '기준선·격리 접수', '완료'), ('W1', 'Registry·Schema·출처 준비', '완료'),
          ('W2', '최신 C01 후보', '완료'), ('W3', '최신 C02 후보 완주', '완료'),
          ('W4', '저장 의미 이행·실제 Catalog', '다음'), ('W5', '생활↔새 Core 대표 플레이', '대기'),
          ('W6', 'C03~C18·세계 Calendar', '대기'), ('W7', '생활8모드·관계 공급', '대기'),
          ('W8', '기억 획득·Save·편성', '대기'), ('W9', '본편 전투·정산', '대기'),
          ('W10', 'C19·C20·엔딩·회고', '대기'), ('W11', '5년·PC/모바일 통합', '대기'),
          ('W12', '폴리싱·출시 후보', '대기')]
wf = '# 현재 워크플로우 — W3 완료·W4 다음·4/13 약31%\n\n'
wf += 'W0~W12 총13단계 중 W0·W1·W2·W3 완료, 4/13=30.77% 약31%. 이 수치는 정본 이행 단계 비율이며 전체 게임 제작률·출시율·시간 비율이 아니다. W3 후보 검수 범위는100%다.\n\n| 단계 | 작업 | 상태 |\n| --- | --- | --- |\n'
wf += '\n'.join('| ' + ' | '.join(row) + ' |' for row in stages)
wf += '\n\nC03~C18 전체를 W6에서 연차별로 확장하고 C19/C20은 W10에서 적용한다. C02까지만 개발한다는 뜻이 아니다. 단계별 Error0을 유지하며, W4 적용 이후 W5에서 Owner가 생활4활동→최신C01→중단/재개→최신C02→생활복귀를 대표 플레이한다.\n\n이전 WORKFLOW-PROGRESS.md는 준비 당시3/13·미승인 후보 기록이다. 현재 상태는 이 문서와 WORKFLOW-CURRENT.json/CANDIDATE-ACCEPTANCE.json을 우선한다.\n'
write_md('WORKFLOW-CURRENT.md', wf)

sid = lambda value: value['value']
mapping = '# C02 후보 연결·Operation·선택 문구 전문\n\n'
mapping += 'ContentSchema2·ContentVersion2·Save14. 41Node·Job4+Style8+Memory1 Operation·6payload. 신규 영구 ID는 Owner 채택 N_C02_C_CLASSIFY1개만이다.\n\n## 책임·방법\n\n| Branch | Job | Axis |\n| --- | --- | --- |\n'
mapping += '\n'.join('| ' + branch + ' | ' + job + ' | ' + manifest['branchAxes'][branch] + ' |' for branch, job in manifest['stableBranchJobs'].items())
mapping += '\n\n## 승인 선택 문구16개\n\n| 기존 표시 참조 | 승인 원문 |\n| --- | --- |\n'
mapping += '\n'.join('| ' + sid(row['sourceId']) + ' | ' + row['text'].replace('|', '\\|') + ' |' for row in packet['presentationTexts'])
mapping += '\n\n## 실행 Operation13개\n\n| ID | Type | Key | Source Choice |\n| --- | --- | --- | --- |\n'
mapping += '\n'.join('| ' + ' | '.join([sid(row['operationId']), sid(row['type']), sid(row['key']), sid(row['sourceChoiceId'])]) + ' |' for row in packet['resultOperations'])
mapping += '\n\nOP_C02_WRITE_EVENT_MEMORY는 별도 실행 Operation이 아니라 완료 transaction의 승인 provenance다. common setter는 COMPLETE99에서만 실행한다.\n\n## Node41 연결표\n\n| Node | Type | 다음 | ChoiceSet / Gate | Node Operation |\n| --- | --- | --- | --- | --- |\n'
mapping += '\n'.join('| ' + ' | '.join([sid(row['nodeId']), sid(row['nodeType']), sid(row['nextNodeId']), sid(row['choiceSetId']) or ', '.join(map(sid, row['conditionRoutes'])), ', '.join(map(sid, row['resultOperationIds']))]) + ' |' for row in packet['nodes'])
mapping += '\n\n## 승인 능력 Gate2개\n\n| Gate | Stage | Stat | 요구 | 실제 행동 | 건너뛰기/잠금 다음 |\n| --- | --- | --- | --- | --- | --- |\n'
mapping += '\n'.join('| ' + ' | '.join([sid(row['gateId']), sid(row['stage']), sid(row['statId']), str(row['requiredValue']), sid(row['enabledNextNodeId']), sid(row['lockedNextNodeId'])]) + ' |' for row in packet['statGates'])
mapping += '\n\n원고208문장과 조건/출처 및 충돌60구간 전문은 이전 준비 보고의 원고 전체 페이지에 보존한다. 후보33 SourceNode block·39variant는 그 원문을 참조하며 화자와 선택 조건을 그대로 유지한다.\n'
write_md('CANDIDATE-CONNECTION-MAP.md', mapping)
print(json.dumps({'status': receipt['status'], 'workflowPercent': workflow['reportPercent'], 'protectedFiles': len(before), 'independentChecks': independent['checksPerformed']}, ensure_ascii=True))
