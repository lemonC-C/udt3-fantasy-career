# W3 최신 C02 완주 준비 — 수행 경계 후보 1개 Owner 검토

작성: 2026-10-06. 현재 상태: **W3 진행 중 / Canon Handoff Gap 1개 / Runtime 완주 미검증**.

현재 워크플로우는 W0~W12 총13단계 중 **W0·W1·W2 3개 완료, 3/13=23.08%, 약23%**다. W3는 네 번째 단계이며 아직 완료로 계산하지 않는다. 이 비율은 최신 정본 전환 단계의 완료 비율이며 전체 게임 제작률·출시 준비율·시간 비율이 아니다.

## 이번에 진행한 작업

최신 C02 책임·방법·능력 추가 행동 원문과 기존 generic Runner의 확정·저장·재개 경계를 대조했다. C02 Runtime Sample v2만으로 최신 원고를 구현했다고 주장하지 않고, Phase7 최신 Method·Basic·Deep·Migration Audit가 바꾼 부분을 분리한다.

기존 typed ID108개를 검토했다. C02 전용 승인91개와 글로벌17개가 포함되며, 옛 Method Node4개를 제외한 기존 참조 예상치는104개다. 이 수량은 실제 생성된 candidate의 참조 수가 아니다. 신규 중립 수행 Node1개는 별도 미승인 후보이며 승인 근거 공백0이라는 기존 ID 검토 수치에 포함하지 않는다.

## 최신 확정 범위

| 책임 | Job | 방법 축 | 실제 능력 추가 행동 | 경로·결과 |
| --- | --- | --- | --- | --- |
| A 장인 | JOB_ARTISAN | AXIS_JP | 재주16 실제 Basic → 재주28 Deep | 6경로·3결과 |
| B 지도자 | JOB_LEADER | AXIS_TF | 없음 | 2경로·1결과 |
| C 상인 | JOB_TRADER | AXIS_EI | 없음 | 2경로·1결과 |
| D 전령 | JOB_MESSENGER | AXIS_JP | 없음 | 2경로·1결과 |

합계 목표는 **12경로·6결과**다. 장인 외 책임에 옛 능력 선택을 붙이지 않는다. Deep는 재주 수치만 높다고 지급하지 않고 실제 Basic 수행 뒤에만 가능하다.

장소는 승인된 `LOC_COMMON_WAREHOUSE_SOUTH_GENERAL_03`. 공통 Memory는 `MEM_C02_NAMED_ZONE_COMPLETED` 1개다. Reward NONE, 카드·Trust·Familiarity·Reveal 추가 없음. 지워진 표시는 Visual Seed로만 표시하고 발견 Memory/Flag를 기록하지 않는다. 미승인 Branch Memory4개는 연결하지 않는다.

책임 및 Style 문자열 채택과 실제 수행 그래프의 검수는 구분한다. 이전 Owner29개 채택으로 C02 B/C Style10개는 승인됐지만, 상인 E/I 수행 시작 Node의 채택까지 포함된 것은 아니다.

## Canon Handoff Gap — 새 영구 Node 후보 1개

현재 승인된 상인 Node에는 선택 확정 후 실제 분류 작업을 보여주고 Result에 들어가기 전 머무를 중립 수행 Node가 없다. `N_C02_C_EXECUTE_J/P`를 E/I로 재해석하지 않는다.

**미승인 후보: `N_C02_C_CLASSIFY`**

후보 연결은 두 승인 E/I Choice → 이 SCENE Node → 기존 `N_C02_C_RESULT`다. SourceNode fallback과 실제 Choice 조건으로 승인된 E/I 수행 원문만 표시한다. 새로운 선택·대사·보상·메모리·Operation은 추가하지 않는다.

공통 Runner는 RESULT 진입 즉시 Active ResultNode를 기록한다. 따라서 수행 원문을 기존 Result Node에만 붙이면 장면을 보기 전에 STYLE_CONFIRMED 저장이 이미 결과 상태가 된다. 별도 SCENE Node는 **선택 확정 → 수행 시작 저장 → 수행 지문 확인 → Result** 경계를 유지하기 위한 최소 연결이다.

Owner 검토 전문에는 exact 후보 필드, 기존 Node를 쓰지 않는 이유, 두 Choice 연결, 저장 시점표, 12경로6결과 기대값, 자동 checkpoint와 검수용 수동 fixture의 구분을 담는다. **승인 전에는 candidate graph·Registry·Assets에 등록하지 않는다.**

## 추가 영구 ID 없이 사용할 기술 계약

- BASIC/DEEP payload의 `statVariantId`에는 기존 승인 `RES_C02_A_BASIC/DEEP`를 사용하는 기존 staging 계약을 따른다. C02 정본에 별도 VAR ID가 있었다고 주장하지 않는다.
- 원문에 등장하는 Dialogue37개와 TXT key 일부는 현재 typed ledger 미수용이다. 기존 SourceNode·Choice·Gate·destination Node fallback으로 표시하고 새 영구 Dialogue/Text ID를 만들지 않는다.
- `OP_C02_WRITE_EVENT_MEMORY`는 승인 문자열이지만 현재 일반 ResultOperationResolver에는 독립 handler가 없다. 기존 CompletionPayload → CoreCompletionCommitter → EventMemoryCommitter의 generic 완료 transaction으로 매핑할 계획이다. unsupported Node Operation 실행을 성공이라고 기록하지 않고, 이 bridge의 실제 동작·중복 방지·저장 receipt는 W3 runtime 검증 대상이다.
- 현재 Core line cursor는 Save14에 저장하지 않는다. 수행 장면 중 재실행하면 checkpoint Node의 첫 문장부터 다시 보일 수 있다. Node·Evidence exactly once와 문장 단위 화면 재개를 구분한다.

## 원고 전문·이전 내용 보존

최신 Method/Basic/Deep가 옛 Story 원고와 충돌하는 부분은 명시된 정본 우선순위로 활성 범위를 선택한다. 빠진 문장을 임의 창작해 채우지 않는다. 옛 원고 전문과 제외 사유를 하위 기록에 남기고, 활성 원고와 같은 우선순위로 섞지 않는다.

C 상인의 옛 천 보관 계획과 최신 E 현장 반응의 천 당일 사용이 충돌하는 구간은 최신 Method를 우선한다. 구체 문장·출처·활성/이전 구분은 원고 연결 검토 전문에서 확인한다.

## 승인 후 수행할 다음 한 기능

새 Node ID1개 채택을 접수하면 **C02 full candidate 생성·완주 검증**을 한 기능으로 진행한다. Production Catalog 이행은 아직 하지 않는다.

수용 기준은 최신12경로6결과, 승인 원문 대조, 책임 JobEvidence1회, Style1회, Basic 실제 수행 전 Deep 금지, 완료 EventMemory1개, C/D 입고 반복 없음, Visual Seed 비기록, 선택/수행/결과/완료 Resume, 재완료 무효, 기존 C01/C02 회귀다. 오류가 하나라도 있으면 W4로 넘어가지 않는다.

W4에서 과거 저장 의미 보존과 실제 Catalog 적용을 검증하고 W5에서 생활 계획 → 새C01 → 저장/재개 → 새C02 → 생활 복귀의 Owner 대표 플레이를 요청한다. C03~C18은 W6에서 연차별로 전부 적용한다.

## 이번 준비 검수의 최종 범위

Notion20페이지 전문, Phase7 PDF11페이지와 Final TXT C02 전문을 회수·보관했다. 활성 정적 연결 계획은41그룹·208표시 문장과 책임4·Method8·추가 행동/대안4문구이며, 충돌하거나 대체된 이전 구간60개도 원문·출처·제외 이유와 함께 보존했다. 이 수량은 조건별 표시 계획의 합계이며 Runtime 최종 Line 수나 실제 Unity 통과 경로 수가 아니다.

지도자의 옛 상자 건네기 역할과 전령의 중복 찾기는 제거하고, 양쪽 전령 방법에서 공용 끈을 실제 찾아 사용하는 승인 결과를1회씩 유지했다. 원문 위치·화자·문자 범위·SHA-256를 연결표에 남겼다. 게시 후 전문·조건·출처를 다시 읽어 누락을 확인한다. 새 C02 Runtime은 ID 채택 접수 후 생성·검증한다.

208개 표시 문장과16개 선택 문구를 포함한 독립 준비·실원본 대조는6171검사·오류0으로 종료했다. 이는 원문과 정적 연결 준비의 PASS이며 Unity Runtime12경로6결과 PASS가 아니다. 상세 독립 검수와 한계는 하위11-4-P-G에 보존한다.

## 이번 보고의 한계

이번은 자료 회수·ID 근거·공통 API 경계의 준비 검토다. 새 C02 Runtime 완주 PASS, Unity 화면 PASS, Save 이행 PASS 또는 W3 완료를 선언하지 않는다. 코드·Production Asset·Catalog·RunState 저장 구조 변경 없이 문서 작업만 진행하며 SaveVersion14를 유지한다.

