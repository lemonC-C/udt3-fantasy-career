# C02 Phase7 수행 원고 · Node 표시 순서 독립 검토

작성: 2026-10-06. **읽기 검토 / 원고 연결 제안 / Runtime 미실행**.

이 문서는 최신 승인 원문과 기존 장면의 시간 순서를 비교한다. 새 대사·Node·Dialogue·Variant·Operation·Save 필드를 채택하는 문서가 아니다. `N_C02_C_CLASSIFY`는 별도 Owner 검토 중인 후보이며 여기서 승인하거나 등록하지 않는다. 현재 Production Asset과 SaveVersion 14를 유지한다. 아래의 Node 연결은 candidate 생성 전 검토안이다.

## 1. 읽은 원천과 우선순위

1. [Phase7 전체 제작 정본 PDF](C:/Users/미디어사역자/Downloads/UDT3_Full_Production_Canon_Phase7_v1_0_OWNER_LOCKED_20261005.pdf): 물리 21–24쪽 C02 Method 8 variants, 114쪽 C02 Basic16/Deep28. SHA256 `19810cdd559310e04a2ae51b4ad465aab73a71ab5e669e1f5467ef8210924627`.
2. [C01·C02 Method Execution OWNER APPROVED](https://app.notion.com/p/3f05072731a7810ba837d4b232f58a0c?pvs=204): §5–8의 C02 J/P·T/F·E/I·J/P 실행. 구체 표시 문장은 PDF exact span를 우선하며, 요약형 Notion 문장을 PDF 문장과 임의로 혼합하지 않는다.
3. [C02 A 통합 대화표 APPROVED](https://app.notion.com/p/3e45072731a781cf9837df1fcc7de6b8?pvs=204): A 기초수리·큰 상자·재주16·재주28·결과 3개·A 인계의 순서.
4. [C02 D 통합 원고 APPROVED](https://app.notion.com/p/3e55072731a781b7a192f59796d08071?pvs=204): 오전 임시 확인부터 오후 운반인·최종표·실제 정보 사용·요안나 인계. 첫 green 승인 callout가 본문에 남은 과거 REVIEW 표지를 승인 범위 안에서 역사 기록으로 구분한다. 좌우 배치·아트 좌표는 여전히 별도 검수 대상이다.
5. [Y1 Basic Stat Remap OWNER APPROVED](https://app.notion.com/p/3f05072731a781bd9347f4799046a990?pvs=204), [Y1 Same-stat Deep OWNER APPROVED](https://app.notion.com/p/3f05072731a781e2be76df1950b30999?pvs=204): 기초 성공 후 선택적 Basic16, 실제 Basic 수행 후에만 Deep28.
6. [Primary Style Y1 OWNER APPROVED](https://app.notion.com/p/3ef5072731a781eb9942deaa959f0122?pvs=204), [전체 Method OWNER APPROVED 상위 문서](https://app.notion.com/p/3f05072731a781888fa4fd1ebc24bc8c?pvs=204): 최신 Method 의미 및 승인 범위.
7. [B 실행·공통 마무리 APPROVED](https://app.notion.com/p/3e55072731a781ff9eb0d1163c7b6b0d?pvs=204)와 여기서 승인을 명시한 [B 기존 전체 대화표](https://app.notion.com/p/3e45072731a78132b65fefbd3fd876c6?pvs=204): 최신 T/F 수행과 옛 E/I 수행의 분리, 공통 작업 결과 보존.

검토 입력은 [source-excerpts.json](D:/unity/project/UDT3/UDT3/Tools/CoreC02Phase7_20261006/source-excerpts.json)의 `notionPages[].text` 및 `pdf.excerpts[].text`, [active-presentation-plan.json](D:/unity/project/UDT3/UDT3/Tools/CoreC02Phase7_20261006/active-presentation-plan.json)의 표시 후보다. 이 검토는 승인 원천의 exact span와 시간 순서에 대한 검토이며, source packet 자체의 독립 hash 재검증·Unity 실행 PASS를 대신하지 않는다.

## 2. 최신 Method 8개와 결과 경계

| 책임·방법 | 반드시 선택 직후 구분되어야 하는 실제 수행 | 동일 성공 및 다음 경계 |
| --- | --- | --- |
| A/J | 손볼 순서 결정 → 받침 → 뒤 고정점 → 앞 흔들림 → 빈 상자 시험 | 선반 정상 사용. 큰 상자 높이 문제를 드러낸 뒤 재주16 Gate |
| A/P | 가장 크게 흔들리는 곳 → 하단 → 다시 흔들기 → 반응에 맞춰 고정점 → 빈 상자 시험 | J와 같은 정상 사용 및 같은 재주16 Gate |
| B/T | 병목 발견 → 운반 배치 → 받는 자리 배치 → 플레이어 정리 연결 | 세 흐름이 겹치지 않고 지속. Stat 없음 |
| B/F | 현재 물건·구역 확인 → 운반 중인 사람 유지 → 위치 아는 사람 받기 → 플레이어 남은 정리 | T와 같은 작업 완료. Stat 없음 |
| C/E | 사용자와 상자 개봉 → 현장 답에 맞춰 즉시 사용/보관 분류 | 물자 사용/보관 연결. Stat 없음 |
| C/I | 입고표·사용 계획 비교 → 명확한 묶음 분리 → 애매한 상자만 사용자 확인 | E와 같은 연결. Stat 없음 |
| D/J | 위치표·주의점 순서 정리 → 위에서 아래 설명 → 마지막 질문 확인 | 전체 위치·주의점 전달. Stat 없음 |
| D/P | 기본 위치표 → 첫 질문 → 관련 주의 → 다음 질문 → 전체 항목 확인 | J와 같은 정보 총량. 실제 물건 찾기 반응은 한 번만 |

`SCENE`의 수행 원고를 보기도 전에 `RESULT`에 들어가지 않도록 한다. [CoreEventRunner](D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Runtime/CoreEventRunner.cs)의 `EnterNode`는 RESULT 진입 즉시 Active Result를 기록한다. `SelectStyleOption`은 선택 결과 Node에 진입한 뒤 `STYLE_CONFIRMED` 디스크 저장을 수행한다. 따라서 최신 C의 수행 원고를 C_RESULT에만 붙이는 연결은 이미 결과 상태로 저장되는 경계 문제가 있다. C 별도 후보의 승인 대기를 유지한다.

일반 SCENE 간 이동은 그 자체로 자동 디스크 저장을 뜻하지 않는다. 원고 문장 커서는 Save14에 저장되지 않으므로 재개 시 checkpoint Node의 첫 문장을 다시 볼 수 있다. **화면 원고 재표시와 Evidence/Memory 중복 적용은 다른 검증 항목**이다.

## 3. D: 최신 방법은 기록 양식보다 실제 인계 방식

옛 D/J는 물건 목록을 먼저 적고 위치를 채우고, 옛 D/P는 현장을 보며 이름·위치를 함께 적는 방식이었다. 최신 Phase7 D/J·P는 **인계 순서를 먼저 정하기 / 다음 작업자의 질문 순서에 맞춰 인계하기**다. 옛 선택 문구·각 3행의 수행을 최신 Method와 함께 모두 재생하면 Style 선택 한 번에 서로 다른 관찰 과정을 두 번 수행하게 된다. 옛 전문은 하위 원천으로 보존하고 최신 선택·실행 구간에서는 제외한다.

### 3-1. 수신자 정체성은 원문 근거가 있다

D 기존 승인 callout는 다음을 명시한다.

> 이번에 승인한 후반: 오후 운반인을 다음 작업자로 연결하고, 요안나가 허락한 공용 끈을 위치표와 안내로 직접 찾아 포장재를 묶게 한다.

최신 Method 문서의 범위는 기존 승인 Story Beat·대사·공통 결과를 보존하고, 최신 방법의 실제 실행 층을 추가하는 것이다. 현재 읽은 최신 원천에는 위 수신자를 다른 사람으로 교체하거나 동일 인물 연결을 폐기하는 지시가 없다. 따라서 **운반인과 다음 작업자의 동일성은 단어가 비슷해서 추정한 연결이 아니라 기존 승인에 명시된 연결**이다. 구체 고유 NPC ID·초상화·이름은 이 근거만으로 추가하지 않는다.

### 3-2. 기존 ID만 쓰는 최소 표시 소유권 제안

| 기존 Node | J 표시 구간 | P 표시 구간 | 순서 조건 |
| --- | --- | --- | --- |
| `N_C02_D_ENTER` | old01–02 책임 수락 | 동일 | 다른 책임 수행을 끼워 넣지 않음 |
| `N_C02_D_TEMP_NOTE_AM` | old03 오전 임시 메모 | 동일 | 아직 움직이는 물건 최종 위치는 비워둠 |
| `N_C02_D_PM_ARRIVAL` | old04 오후 입고 | 동일 | 입고는 경로 안에서 한 번 |
| `N_C02_D_FINAL_PLACEMENT` | old05 최종 배치 안정·오전 메모·전달표 작성 직전 | 동일 | 선택 전에 최신 Trigger를 충족 |
| `N_C02_D_STYLE` | 최신 J 선택 | 최신 P 선택 | Style 확정·기록 한 번 |
| `N_C02_D_RECORD_J/P` | J: PDF24 첫 행동·Beat1 + old06 대조 exact span | P: old06 대조 exact span | 옛 기록 Method 3행은 재생하지 않음. 두 경로 모두 공통 대조 한 번 |
| `N_C02_D_COMPARE` | old07–08 완성표를 들고 수신자에게 감·공용 끈 허락 | 동일 | 질문형 수행 전에 수신자와 기본 위치표 존재 확보 |
| `N_C02_D_HANDOFF` | PDF24 Beat2–3·되묻기·전체 이해 확인·선택한 잔상 | PDF24 질문형 첫 행동·Beat1–4·실제 찾기와 반응·전체 인계·선택한 잔상 | 실제 고른 Style에 해당하는 조건 Variant 한 개만 |
| `N_C02_D_RESULT` | J 실제 정보 사용 증거 + 공통 D 인계 | P 재탐색 없이 실제 정보 사용 마무리 + 공통 D 인계 | 상세 권고는 아래 3-3. 결과·인계 각각 한 번 |

`RECORD_J/P`를 최신 방법의 독립 선택으로 재해석하지 않는다. 이미 승인된 Node를 준비·대조를 담는 기존 장면 경계로만 사용하는 검토안이다. 그래프 승인·exact-source 검증을 이 문서가 대신하지 않는다.

P RECORD의 최소 source-backed 표시문은 old06에서 옛 기록 Method를 참조하는 첫 문장만 제외한 **연속 원문 구간**이다.

> 맡은 구역과 기록을 대조하고, 빠진 항목·마지막 변경·사용 보류·예약 안내를 확인한다.

이를 RECORD_P에 두면 COMPARE에서 같은 대조를 다시 재생하지 않는다. J도 같은 대조를 한 번만 수행한다. 이는 P가 J와 같은 순서로 작성한다는 추가 대사가 아니다. old05의 오전 메모·최종 위치, old06의 대조, old07의 완성표가 P의 ‘기본 위치표’를 연결한다. 표를 새로 만드는 질문·작성 대사를 창작하지 않는다.

빈 RECORD_P를 화면상 무표시로 통과한다고 가정하면 안 된다. [CoreEventMinimalUiController](D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/UI/CoreEventMinimalUiController.cs:859)는 presentation 없는 Node를 placeholder로 표시하고, SCENE은 ‘다음’ 입력으로 이동한다. 현재 Runtime은 빈 장면 자동 건너뛰기를 제공하지 않는다. 새 코드 없이 빈 장면을 없애려면 위처럼 승인 exact span를 소유시키거나, 후보 그래프 자체에서 우회하고 도달 불가 Node를 정의에서 제외해야 한다. 후자의 경우 원본 Asset·Registry에서 옛 ID를 삭제하는 작업과 혼동하지 않는다.

### 3-3. 실제 물건 찾기와 작업 이어가기: 중복과 누락을 함께 피한다

최신 P 현장 반응은 **실제로 한 물건을 찾아간 뒤**의 확인이다. 이를 HANDOFF에서 보여준 뒤 옛13–15의 ‘같은 끈 다시 찾기 → 찾았다는 반응 → 묶기’를 그대로 모두 재생하면 첫 찾기와 두 번째 찾기가 겹친다. 반대로 옛09–15를 모두 제외하고 RESULT에 old16–18만 두면 최신 J에는 실제 사용 장면이 없고 P에만 찾기 장면이 남는다.

기존 D 승인 callout와 old18 뒤 설명은 종이 완성 선언보다 **수신자가 안내를 사용해 자기 일을 이어가는 장면**을 공통 완료 증거로 요구한다. 최신 Method가 이를 폐기했다는 원문은 현재 확인되지 않았다. 다음의 최소 원문 추출을 검토한다.

- J는 old13에서 REVIEW 좌우 배치를 담은 구절을 제외하고, 각각 연속 원문인 ‘운반인이 위치표와 실제 선반을 번갈아 확인한다.’ / ‘공용 끈을 찾아온다.’ / ‘플레이어가 끈을 대신 가져다주지 않는다.’를 source span 별로 보존하여 actual find를 한 번 표시한다. 이 구간을 한 문장으로 새로 합성하지 않는다.
- P는 최신 PDF24 actual find와 최신 반응을 이미 HANDOFF에서 한 번 보여준다. old13의 다시 찾기·old14의 중복 반응은 P에서 출력하지 않는다.
- old15의 공용 끈으로 포장재를 묶고 예약·보류 구역을 건드리지 않는 원문은 두 방법의 actual-use 결과로 한 번만 이어 붙일 수 있다. 실제 물건 찾기 완료 뒤에 둔다. 최신 P의 불특정 ‘한 물건’과 기존 승인 공용 끈을 연결한 범위는 기존 동일 수신자·동일 공통 결과 보존 근거로 표시하고, 새 물건이나 장소를 만들지 않는다.
- old16–18의 플레이어 완료 보고·요안나 작업대 인계·최종 위치표 보존·임시 메모 정리는 공통 RESULT의 마지막에 한 번 유지한다.

위 권고는 ‘옛 좌우 배치가 실제 맵 검증되었다’는 승인이 아니다. 원천의 해당 위치 예시는 하위 역사 기록에 전문 보존하고 실제 지도 좌표로 자동 채택하지 않는다. old10의 보류·예약 정보, old11의 고정 설명순서를 P의 최신 질문 수행보다 먼저 통째로 재생하여 P도 이미 J 순서로 전달한 것처럼 만드는 연결도 제외한다.

대안으로 P actual find를 HANDOFF에서 RESULT로 옮길 수는 있지만, 이때 최신 PDF 원문의 반응·Basic Success 순서 소유권을 함께 다시 검수해야 한다. 두 방식 중 하나만 사용한다. 본 문서는 현재 계획처럼 P actual find를 HANDOFF에 두고 J actual find·공통 use만 RESULT에서 보완하는 방향을 추천한다.

## 4. A: 높이 변경은 Basic16 수행 이후이며, 확인된 기존 원고에는 선행 변경이 없다

검토 가설은 ‘옛 A Method에 가운데 선반판 높이 변경이 들어 있어 최신 Basic16을 고르기 전에 이미 수행했을 수 있다’였다. **읽은 A 통합 승인 원문에서 이 문제는 발견되지 않았다.** 옛 장면2 J/P는 도구 준비·받침 복구·고정쇠 조임이고, 가운데 판을 실제로 위 홈에 끼우는 것은 장면4 재주16 수행이다. 최신 Method 역시 받침·고정점·흔들림·빈 상자 시험까지만 수행한다.

옛 A 장면3은 큰 상자를 대보아 높이가 맞지 않는 것을 드러내고, 판과 기존 홈을 본 뒤 ‘가운데 판을 올리면 여기도 들어가겠는데.’라고 **가능성을 생각하는 장면**이다. 이것을 이미 판을 올린 행동으로 바꾸지 않는다.

| 기존 Node | 표시 소유권 | 금지할 선행 행동 |
| --- | --- | --- |
| `N_C02_A_ENTER` | old 장면1 수락·선반·도구 상황 | Stat 동작 시작 |
| `N_C02_A_STYLE` | 최신 J/P 선택·Trigger | 옛 도구 준비 선택 문구 병행 |
| `N_C02_A_PREP_J/P` | PDF21 실제 고른 수리 Method·빈 상자 시험·해당 현장 반응 | 가운데 판 높이 변경·물건 실제 채우기 |
| `N_C02_A_REPAIR_BASE` | old 장면3 기초수리 확인·큰 상자 높이 문제·기존 홈 관찰 | 완성 결과·청소·최종 인계 선행 |
| `N_C02_A_CRAFT16_GATE` | Phase7 exact Basic 선택/대안 | 조건 수치만으로 자동 Basic 지급 |
| `N_C02_A_CRAFT16_ACTION` | old 장면4 호환 실행·최신 Basic 원문: 기존 한 칸 위 홈 | 새 장치·구멍·공간 추가 |
| `N_C02_A_CRAFT28_GATE` | 실제 Basic 중 드러난 맞물림 걸림·최신 Deep 선택/대안 | Basic 미수행에서 Deep 진입 |
| `N_C02_A_CRAFT28_ACTION` | 물건 넣기 전 판을 다시 빼 기존 홈 손질·여러 기존 높이 시험·오늘 높이 복귀·작업자 빈 판 시험 | 결과 물건을 채워놓고 다시 반복 적재 |
| `N_C02_A_RESULT_BASE/BASIC/DEEP` | 실제 선택 깊이 한 결과·old 장면6 실제 물건 배치·old 장면7 도구 정리/요안나 인계 한 번 | 다른 두 결과 연속 출력·기초수리 재실행 |

Method의 **빈 상자 시험**과 결과의 **실제 사용할 물건 재배치**는 목적과 순서가 다르다. Basic-only의 한 높이 확보를 Deep 결과로 소급하지 않는다. Deep의 빈 판 재사용 시험도 Basic 미수행 경로에는 표시하지 않는다. old ‘됐다.’, 실제 적재, 최종 도구 정리·인계는 각각 해당 장면에서 한 번만 유지한다.

옛 A의 도구 준비 Method·옛 선택 문구는 최신 방법과 중복되므로 하위 전문으로 보존한다. old Gate 대안과 최신 Phase7 대안의 표현이 다른 부분은 latest exact choice 권위값을 따른다. 여기서 문구를 하나로 합성하거나 새로 다듬지 않는다.

## 5. B/C의 같은 검토 원칙

B 최신 T/F는 역할 배치를 선택할 순간이므로 old B 공통 도입에서 플레이어가 역할을 먼저 다 정해주고 작업자1/2가 확정 수락하는 행을 그대로 출력하면 최신 선택 전 이미 배치가 끝난다. 두 사람이 원래 일을 마친 뒤 합류하는 old 도입은 유지할 수 있지만, 최신 선택과 같은 역할 배치 설명은 중복하지 않는다. 최신 Method 뒤 old 정상 멈춤/재개·최종 빈 상자 결과를 연결할 때 플레이어 역할을 새로 바꾸는 행은 제외하거나 원천 구간을 다시 대조한다. 정리하면서 상자를 건네는 행 자체가 최신 역할과 반드시 모순인 것은 아니므로 단어 하나만으로 전부 폐기하지 않는다.

C 최신 현장 반응의 천 ‘오늘 사용’과 옛 계획 원고의 천 ‘보관/다음 날’이 충돌하는 구간은 latest Method를 우선한다. 두 원고를 이어 붙여 같은 천이 사용·보관된 것으로 만들지 않는다. C의 미승인 수행 Node gap은 원고 구간 추출과 별개로 유지한다.

## 6. 구현 전과 실행 후 검증을 구분한다

현재 이 문서는 정적 검토다. candidate를 생성하지 않았으며 다음 항목은 root의 구현·검증 단계에서 실제 결과를 기록해야 한다.

1. source exact: 각 표시행의 원천 파일/페이지·raw span·hash가 맞고, 새 문장 합성·미승인 고유 ID가 없는지 확인한다. 제외 원고 전문과 제외 이유를 보존한다.
2. D J/P 조건: 각 `RECORD_J/P`, `HANDOFF`, 필요시 RESULT의 실제 Style 조건이 현재 선택과 맞는다. 질문 P를 COMPARE의 수신자 도착보다 앞에 출력하지 않는다. 기본 위치표·공통 대조는 한 번, actual find/use·요안나 인계는 필요한 소유 위치에서 한 번이다.
3. A 6경로: J/P 각각 NONE/BASIC/DEEP. 재주15·16·27·28, 수치 충분하지만 자발적 skip, 실제 Basic 없이 Deep 금지. 높이 변경이 CRAFT16_ACTION 이전에 나타나지 않는지 표시행 순서까지 검사한다.
4. 전체 목표 12경로·6결과: A6/B2/C2/D2. B/C/D는 Stat 없음, 결과 기록은 실제 선택 책임 하나, 다른 책임의 수행은 표시하거나 보상하지 않는다.
5. 저장 경계: STYLE_CONFIRMED 후 수행 시작 Node, 일반 Node 수동 checkpoint fixture, RESULT 기록, COMPLETE transaction의 각 지점을 구분해 저장·Restore한다. NodeOperations 재적용·Job/Style Evidence 중복·공통 Memory 중복·Reward/Trust/Gold/카드 변화가 없는지 검증한다.
6. Save14·Production: 공통 저장 구조와 현재 C01/C02 Production Asset·Catalog가 바뀌지 않았음을 hash/검증 보고서로 확인한다. legacy regression과 최신 candidate 검증의 결과를 나누어 보고한다.
7. UI 한계: SourceNode fallback·조건 Variant 선택이 맞아도 줄별 진행 재개와 실제 컷 연출이 완성되었다고 말하지 않는다. 빈 Scene placeholder, 불필요한 클릭, 같은 동작 두 번 표시를 실제 Play 검수 항목으로 남긴다.

**결론:** A의 선행 높이 변경 결함은 읽은 승인 원고에서 확인되지 않았다. D는 기존 Node만으로 최신 인계 순서를 표현할 수 있으나, 원문 대조·기본표·수신자 도착·선택별 실제 인계·공통 실사용·최종 위치표 보존의 표시 소유권을 명확히 해야 한다. D 실제 사용을 모두 지우거나 P가 같은 물건을 두 번 찾는 연결을 피하고, 새 대사로 빈 장면을 채우지 않는다. C의 수행 경계 ID gap은 계속 별도 Owner 승인 대기다.
