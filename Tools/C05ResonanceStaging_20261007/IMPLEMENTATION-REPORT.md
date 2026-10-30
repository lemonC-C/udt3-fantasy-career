# C05 수호자 승인 ID·데이터 준비 완료 — 2026-10-07

W5.5 · 큰 단계 5/13 약38%. 본 문서는 데이터 준비 결과이며 Unity 플레이 검수 완료가 아니다.

## 1. 이번 완료 범위

Owner 후속 지시 “다음으로 넘어가보자”를 직전 검토표 채택 지시로 기록했다. 구역 기준=J / 이동 접점=P, 신규 Stable ID27개, GUARDIAN_BONUS 별칭을 adoption.json에 잠갔다. 원래 REVIEW 파일을 덮어쓰지 않았다. F 수치·whitelist·전역 활성화 및 새 C05 기본 네 책임 ID는 승인 범위 밖이다.

승인된 7노드·책임 선택1·StyleSet1·Method2·결과1·Operation3·텍스트12키를 기존 Unity 필드 구조에 맞는 fragment로 만들었다. 완성된 CoreEvent JSON과 구별해 artifactKind를 명시하고 liveImportAccepted=false로 둔다. 이 파일은 아직 Unity Asset이 아니다.

## 2. 실제 코드에서 확인한 연결

CoreNode: ENTER에서 Job Operation → ANCHOR → STYLE → 실제 EXECUTE_J/P에서 해당 Style Operation → RESULT → REJOIN. 공통 합류 대상은 아직 null이다.

ADD_JOB_SELECTION의 key는 JOB_GUARDIAN이고, ADD_STYLE_OBSERVATION의 key는 AXIS_JP, value는 STYLE_J 또는 STYLE_P다. Source Choice는 각각 책임 선택과 실제 방식 선택으로 나눴다. 별도 History·Trust·Gold·Memory 지급 Operation을 추가하지 않았다.

현재 CoreEventMinimalUiController는 PresentationText를 ChoiceId로 조회한다. 따라서 TXT 키만 넣으면 승인 문구 대신 키가 표시될 수 있다. fragment에 기존 규칙대로 ChoiceId별 표시문구도 연결했다. 공통 Runtime에 C05 분기 조건을 넣을 필요가 없다.

DialoguePresentationBlock은 sourceNodeId fallback, variantId 빈 값, ALWAYS/fallback=true를 기존 C02 검수 패턴대로 사용할 수 있다. 새로운 Dialogue Block/Variant ID를 임의 생성하지 않았다. 모든 신규 지문은 NARRATION으로 연결하고 새 NPC 대사는 추가하지 않는다. Style 진입의 같은 context는 실제 UI 중복 재생 여부를 Unity에서 확인해야 한다.

## 3. 기존 C05 네 책임·결과 대조

전령 T/F: 확인된 배송지와 미확인 범위를 정확히 인계. BASE 하나.
상인 E/I: 약속·수량·재고에 맞는 출고 묶음. BASE / 직감30 BASIC / 직감42 DEEP.
예언자 S/N: 지워진 라벨 비교로 추가 확인 범위 축소. BASE / 관찰30 BASIC.
지도자 T/F: 확인·분류·운송 역할과 인계 순서 조정. BASE 하나.

기존 결과 7종·방식 경로14개에 수호자 BASE1종·J/P2경로를 더하면 국소 검수 목표는 결과8종·경로16개다. 이는 C05 Bonus가 표시되는 테스트 범위의 목표이며 전역 Final72/Method144/Result121 정본 수량을 자동 변경하지 않는다. 실제 16경로 Unity PASS는 아직 없다.

모든 책임의 공통 결과는 정상 출고 재개 / 확인 전 짐 분리 / 문제 라벨 보관 / 범인·의도 미확정이다. 보상NONE과 기존 요안나 Callback 지식범위를 유지한다.

## 4. 확인된 공백과 정정

Phase8 Registry v6 Migration Spec §7에 REVEAL_C05_CURRENT_ERASURE_CONFIRMED가 기존 확정 ID로 명시돼 있다. 앞선 검토의 'Wiring 예시만 확인'이라는 제한을 해소한다. 이를 새 ID로 만들거나 FLAG_STORY_C05_ERASURE_CONFIRMED와 함께 이중 기록하지 않는다. 단, 실제 공통 Reconvergence 연결과 한번 기록하는 코드는 C05 전체 pack에서 검증해야 한다.

C05 기본 네 책임의 Node/Choice/Set/Result exact binding 및 공통 시작·합류·완료 노드는 현재 Assets와 접수 자료에서 찾지 못했다. 문구 순서를 A~D로 가정하거나 기존 다른 Core ID를 재사용하지 않았다. responsibilitySetId/commonNextNodeId/locationId/openingNodeId가 미연결인 이유다. 장소 의미는 공동창고 출고 공간이지만 어느 exact 장소 ID를 사용할지는 별도 연결 근거가 필요하다.

C05 수호자의 content는 잠겼지만 F 자동선택 정책·실제 노출 ledger·entry snapshot·구저장 migration은 아직 별도 Gate다. 이 fragment를 현재 Catalog에 넣거나 Owner 저장을 변경하지 않았다. Save16 유지.

## 5. 다음 가장 작은 구현 단위

C05 기본 네 책임과 공통 흐름의 exact binding 검토표를 먼저 완성한다. 미확정 Stable ID는 Canon Handoff Gap으로 분리해 Owner 채택 후 등록한다. 이어 전체 C05 checked pack을 만들어 기본14경로와 Bonus2경로를 검수하고, 그 다음 생활 Calendar 진입·저장·복귀를 연결한다. 새로운 책임·대사·성향 문구 재설계는 필요 없다.

## 6. 근거

현재 승인 전문과 연결표: https://app.notion.com/p/3f15072731a781509283c3b86b44cada
CURRENT C05 Final4: https://app.notion.com/p/3ef5072731a781bb98abd83a8f836976
CURRENT C05 Style: https://app.notion.com/p/3ef5072731a7814caf97f51dc8bf4457
C05 Wiring: https://app.notion.com/p/3f05072731a781919480d055c80a0b58
Phase8 Registry migration: https://app.notion.com/p/3f05072731a781ab9b62ea1454c6d1ea

## 7. 승인 원고 전문 보존

아래는 CONTENT LOCK의 원문 전체다. 신규 작성·수정 문구가 아니다.

### opening

배송지가 확인되지 않은 짐은 따로 놓여 있다.

운송자가 확인된 짐을 옮길 때, 따로 둔 짐 곁을 지나게 된다.

### responsibility

확인되지 않은 짐이 정상 출고에 섞이지 않도록, 따로 둔 구역의 분리 상태를 지켜야 한다.

### confirm

당신은 확인 전 짐이 놓인 쪽으로 자리를 옮긴다. 목적지를 확인하는 일과 출고할 묶음을 정하는 일은 각 담당자가 계속한다.

### methodContext

확인 전 짐은 따로 둔 채, 정상 출고가 움직이는 동안 분리 상태를 유지해야 한다.

### trigger

확인 전 묶음이 이미 분리되어 있고, 목적지가 확인된 첫 출고 묶음의 이동 동선이 보인다. 기본 안전을 유지한 상태에서 분리를 어떻게 이어갈지 정하는 순간.

### 방식 1

### reviewLabel

검토안 1 · 구역 기준

### button

확인 전 짐을 둘 자리와 출고 동선을 먼저 나누고, 그 구분을 유지한다.

### immediateAction

이미 분리한 짐의 자리와 첫 출고가 지나갈 길을 먼저 살펴, 서로 섞이지 않을 범위를 정한다.

### narration

당신은 따로 둔 짐의 자리와 첫 출고가 지나갈 길을 번갈아 살핀다.

확인 전 묶음을 분리된 자리 안에 정리하고, 짐이 드나드는 동안 그 구분이 흐트러지지 않게 지킨다.

운송자는 확인된 묶음을 옮긴다. 확인 전 짐은 따로 둔 자리에 남는다.

### response

운송자가 확인된 출고 묶음을 옮기고, 확인 전 묶음은 기존 분리 구역에 남는 모습을 보여준다.

### visualResidue

미확인 짐의 위치와 첫 출고 동선의 구분이 안정된 한 화면으로 남는다.

### 방식 2

### reviewLabel

검토안 2 · 이동 접점

### button

확인 전 짐은 따로 둔 채, 출고 묶음이 움직이는 접점마다 분리 상태를 맞춘다.

### immediateAction

확인 전 짐의 분리는 유지하면서, 첫 출고 묶음이 실제로 움직이는 접점으로 위치를 옮긴다.

### narration

당신은 따로 둔 짐을 그대로 남겨 두고, 첫 출고 묶음이 움직이는 자리에 선다.

짐이 드나드는 접점마다 자리를 맞추며, 확인 전 묶음이 출고 묶음과 섞이지 않도록 분리 상태를 이어간다.

운송자는 확인된 묶음을 옮긴다. 확인 전 짐은 따로 둔 자리에 남는다.

### response

운송자가 확인된 출고 묶음을 옮기고, 확인 전 묶음은 기존 분리 구역에 남는 모습을 보여준다.

### visualResidue

접점에 맞춰 달라지는 플레이어 위치와 유지되는 미확인 짐의 분리가 보인다.

### result

목적지가 확인된 묶음은 출고되고, 확인 전 짐은 별도 구역에 남았다.

확인 작업이 끝나지 않은 짐이 정상 출고에 섞이지 않도록 분리 상태가 유지됐다.

### rejoin

당신은 분리된 짐을 남겨 두고, 따로 보관한 문제 라벨을 함께 확인하는 자리로 돌아간다.

