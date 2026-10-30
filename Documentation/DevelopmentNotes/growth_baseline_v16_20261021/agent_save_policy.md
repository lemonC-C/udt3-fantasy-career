# v16 저장·성장 규칙 적용 정책 검토

**최종 통합본 안내:** 이 보조 감사는 검토 당시 대안을 보존한다. 최종 주 문서 `적용_기준표_검토안.md`와 `baseline_contract.json`의 미채택 권고는 **신규 회차 Discard + 기존 회차도 적용 경계 이후 새로 확정하는 계획부터 Discard, 이미 확정된 정책·영수증은 보존**이다. 아래의 ‘기존 미래계획 정책은 별도 선택’은 검토 당시 미결 상태의 설명이며, 현재의 통합 권고 선택을 대체하지 않는다. 회차의 곡선/커리큘럼 고정과 계획별 초과정책 버전을 구분한다. 어떤 정책도 실제 적용하거나 저장에 이관하지 않았다.

검토일: 2026-10-21. **기존 회차는 기존 곡선·잔여XP·확정 입력/영수증을 그대로 유지하고, 새 회차만 새 전체 커리큘럼 프로필로 시작하는 정책은 구현 가능하다. 현재 코드에는 회차별 성장 프로필이 없으므로 아직 적용된 정책은 아니다.** 이번 작업은 원본 코드·씬·저장·Editor를 변경하지 않는 읽기 전용 조사와 별도 Python 수학 검산이다. 실제 Unity 컴파일·저장 이관·플레이 검증을 실행하지 않았다. 노션은 새로 조회하지 않았다.

## 1. 현재 코드에서 확인한 사실

| 항목 | 실제 상태·근거 |
|---|---|
| 성장 계산 | `StatGrowthCalculator.NextXp`는 `8+floor((value-10)/2)`. 시작10, 상한100, 10→100은2,700XP. `EvaluateFromProgress`는 상한 미만의 잔여XP가 다음 비용보다 작은 정상형이어야 한다. |
| 저장 XP 의미 | `StatStateEntry.xp`는 누적XP가 아니라 현재 값의 잔여 진행이다. 상한에서는 명시한 초과 정책에 따라 남은 XP다. 전생애 누적 XP를 별도로 저장하지 않는다. |
| 적용과 미리보기 | `StatXpRules`, `PlayerState.TryApplyGrowthInput`, `PlanGrowthPreviewCalculator`, `PlanXpSettlement.ValidProgress`, 홈 경험치 표시와 결과 게이지가 같은 static 계산기를 직접 사용한다. 공식 한 줄을 전역 교체하면 재개 검증과 UI도 함께 바뀐다. |
| 확정 계획 | `LifeXpSettlementState`는 활동별 복수 능력 XP 입력, 각 능력 Before/After/DiscardedXp 영수증, 현재 expectedStats, OverflowPolicy, 자원 입력·시작 상태·구매 이력·탐방 실제XP를 저장한다. 확정 활동의 XP는 현재 카탈로그에서 다시 가져오지 않는다. |
| 재개 검증 | `PlanXpSettlement.TryRestore`는 보상량뿐 아니라 과거 영수증의 계산 결과와 잔여 보상을 현재 `StatXpRules`로 재검산한다. 따라서 보상을 동결해도 곡선을 바꾸면 정상 영수증이 거절될 수 있다. 자원 복원에서도 XP로 상승한 효율 능력의 경로를 사용한다. |
| 탐방 특례 | 실제 중단 XP로 낮춘 입력과 **확정 당시24XP 입력**을 따로 저장한다. 후속 임금/비용은 확정 당시 전망으로 유지한다. 이 둘을 새 커리큘럼으로 덮으면 기존 계약을 잃는다. |
| 현재 상한 정책 | 본편 생성·복원은 `StatXpOverflowPolicy.RequireDecision`을 전달한다. 초과XP가 생기면 `CapPolicyPending`; 전체 계획의 사전 계산이 실패한다. 딱100에 도달하고 초과0인 경우는 통과한다. 상한100 능력에 XP가 배정되는 혼합 활동도 막힐 수 있다. |
| 현행 버전 이관 | 현재 SaveVersion21이다.3~20의 명시적 이관이 있고, 과거에 없던 부가XP·의뢰 완료·카드 소유를 추정해 만들지 않는다. SaveVersion은 파일 형식이며 성장 규칙 버전이 아니다. |
| 저장 보호 | `TryLoad`는 파일을 읽고 분리된 객체를 이관하며 그 자체로 파일을 쓰지 않는다. `TrySave`는 tmp→File.Replace를 사용한다. `LegacySnapshots`는 **파일 버전이 증가할 때만** 원본 바이트를 별도 보존한다. 동일21에서 규칙만 바꾸면 이 보존 조건은 작동하지 않는다. `.bak`도 성공 저장 뒤 지워지므로 영구 백업으로 간주할 수 없다. |

## 2. 권고 정책: 기존 회차와 신규 회차를 분리

아래는 구현 전 적용 기준 권고이며 새 영구ID 등록이나 규칙 적용이 아니다.

- **기존 회차:** 구곡선2,700XP, 현재 능력값/잔여XP, 완료 영수증, 미실행 확정 입력, 임금·비용 전망, 구매/의뢰/전투/탐방 상태를 정확히 보존한다. 현재 호환 기준은 v14의 실제 보상 조합이다. 개인수련4/2/2와 가이오28/6/6 등 이미 들어간 혼합 구성을 일괄20XP나 새16/14/40으로 환원하지 않는다.
- **기존 회차의 다음 미확정 계획:** 해당 회차의 호환 카탈로그를 사용한다. 현재 draft의 활동ID는 보존하되, 미확정 draft에 과거 금액/보상이 동결되어 있었다고 주장하지 않는다. 이전 버전의 미확정 기대수치 전체를 저장하지 않았으므로 임의 복원이 불가능하다.
- **신규 회차 후보:** 새곡선 `6+floor((value-10)/5)`의1,305XP, 개인수련16/일14/배움40의 전체 커리큘럼과 디도0별 입문 예외를 하나의 버전 묶음으로 고정한다. 구/새 단가를 메뉴별로 즉석 혼합하지 않는다. 세부 분배·게이트·자원 정의의 정본 버전도 함께 참조한다.
- **후보 상한 처리:**100 초과XP는 소멸시키고 타능력 전환·보상 배율·무료 재분배를 하지 않는 `Discard`를 권고한다. 표시상 지급XP 총량과 실제 누적된 유효XP·소멸XP를 혼동하지 않는다. 이 권고는 기존 확정 계획의 RequireDecision을 바꾸는 권한이 아니다.
- **기존 회차의 알려진 제약:** RequireDecision을 그대로 보존하면 후반 상한 때문에 미래 계획이 거절될 수 있다. 기존 미확정 미래계획부터 Discard를 도입할지는 별도 정책 선택이다. 바꾼다면 적용 경계/새 계획의 정책 버전을 기록하고 이미 확정한 정책은 유지해야 한다. 이번 검토에서는 어느 쪽도 실제 적용하지 않았다.

## 3. 능력값 보존과 누적XP 재환산은 다른 작업

| 구곡선 상태 | 구곡선에서 재구성한 유효XP | 동일 유효XP를 새곡선에 넣은 결과 |
|---|---:|---|
|10 / 잔여7|7|11 / 잔여1|
|16 / 잔여8|62|19 / 잔여4|
|50 / 잔여27|727|72 / 잔여1|
|99 / 잔여51|2,699|100 / 초과1,394|
|100 / 잔여0|2,700|100 / 초과1,395|

**권고안은 위 재환산을 하지 않는다.** 기존 값과 잔여XP를 구곡선으로 계속 해석한다. 단순히 값/잔여 숫자를 새곡선에 복사하는 방식도 안전하지 않다. 예를 들어10/7은 구비용8 아래의 정상 상태지만 새비용6 이상이라 invalid다. 구곡선의 정상 잔여 상태2,700개 중1,395개가 새곡선에 그대로 복사하면 정상형을 벗어난다. 이것은 가능한 정수 상태 수의 비교이며 실제 플레이어 발생 확률이 아니다.

값만50으로 유지하고 잔여27을 새비용14 미만으로 잘라내거나 비례환산하는 방식은 XP를 변경한다. 누적 유효XP를 보존하면 값이72로 뛰고 전투·능력 선택·품삯 효율도 바뀐다. 세 방식은 동일한 이관으로 부를 수 없다. 상한에서 과거 Discard로 소멸한 XP나 이전 계획들의 전체 수령 XP는 현재 값/잔여만으로 복원할 수 없다. 현재/일부 영수증을 전생애 XP 이력으로 확대하지 않는다.

## 4. 회차 프로필 고정과 미존재 필드 계약

1. `SaveVersion`과 별개로 회차에 **규칙 프로필 ID/버전 및 정의 해시**를 저장하는 명시적 envelope를 설계한다. 성장곡선·전체 커리큘럼·초과 처리·자원/게이트 참조 버전을 한 묶음으로 식별한다. 새 enum 기본0이 자동으로 최신안이 되게 만들지 않는다.
2. 새 게임 생성에서 첫 자동저장 전에 프로필을 결정한다. 이후 이어하기·씬 전환·PC/Web 이동·일반 설정 변경으로 최신 프로필에 바뀌지 않는다. 프로필 선택은 순수 불변 인스턴스로 전달하고 전역 static 가변 스위치를 쓰지 않는다.
3. 원문 JSON에서 프로필 필드가 없는 **진짜 구저장(기존 지원 버전≤21)**만 기존 의미 검증을 거쳐 legacy 호환 프로필을 붙인다. 가이오40XP나 능력 수치로 후보 프로필 여부를 추론하지 않는다. 가이오40XP는 이미 구곡선으로 동작하는 실제 사례다.
4. 미래 프로필 필수 형식에서 필드 누락/빈값/미등록ID/정의 해시 불일치가 있으면 자동 최신/자동 legacy로 복구하지 않는다. 읽기 실패로 분류하고 원본을 보존한다. 새필드가 구버전 선언에 끼어 있는 경우도 출처를 검사해 무시하지 않는다.
5. 미확정은 프로필 카탈로그, 확정은 frozen 입력, 완료는 원래 영수증이 우선한다. 그 영수증의 산술 검증은 회차의 원래 성장곡선과 당시 overflow 정책으로 한다. 저장 재개는 재지급이 아니다.
6. 프로필 추가가 파일 형식 변경을 필요로 한다면 다음 SaveVersion은 별도 채택한다. 이번 문서에서22를 이미 구현·채택된 형식으로 선언하지 않는다. 기존21→새형식은 정확 바이트 백업과 검증을 갖춘 별도 이관이다.

## 5. 실제 구현 시 함께 바꿔야 하는 경로

- `StatGrowthCalculator`의 순수 프로필별 Next/Cumulative/Evaluate와 `StatXpRules`의 정규화/상한 처리.
- `PlayerState`의 단일/복수 능력 사전 검사와 원자 커밋. 혼합 활동 한 능력이 상한이어도 후보 Discard에서 다른 유효 grant는 그대로 적용한다.
- `PlanGrowthPreviewCalculator`, 확정 계획 생성, 영수증 복원/검산, 남은 보상 검산, 임금 효율 전망, 프로필 카탈로그/자원 resolver.
- 홈 다음XP/게이지와 결과 애니메이션의 Cumulative/Evaluate. 내부 계산은 후보인데 표시만 구곡선인 상황을 금지한다.
- `RunState`/JSON field-presence 검사/Save 이관, 확정 정책 검사, old primary-only→multi-grant 이관, 탐방24XP 원본/실제XP 이중 원장의 의미.
- 기존 API·UI·소스 기반 문서의 profile 판정. UI 생성 디자인과 사용자 인스펙터 보정은 숫자 프로필 변경과 분리한다.

## 6. 실패 시 원본 보존과 재시도

이관은 **원문 바이트 읽기→불변 백업/해시→분리 객체에서 원래 규칙 검증→프로필 부착/형식 이관→모든 frozen 영수증·자원·탐방/의뢰/전투 envelope 검증→후보 파일 직렬화·재읽기 검증→원자 교체** 순서가 적절하다. 현재 저장기에는 후보 직렬화 후 재읽기 검증까지 구현되어 있지 않으므로 추가 검증 단위다. 실패 파일을 덮어쓰거나 새 초기 상태로 대신 저장하지 않는다. 파일 형식이 같아도 규칙 이관에는 명시적 원본 보관이 필요하다.

게임 행동이 메모리에서 이미 커밋된 후 저장에 실패한 경우는 이관 전 실패와 구분한다. 기존처럼 입력을 잠그고 동일 스냅샷을 재저장하며 XP·카드·소비·친밀을 다시 적용하지 않는다. 구프로필 정의를 제거해 old 저장의 재개를 막지 않는다. 모르는 프로필/내용을 현재 카탈로그로 바꿔 읽는 것도 금지한다.

## 7. 수학 검산과 검증 한계

동봉 `agent_save_policy.json`은2곡선의 정확 임계값·정상 잔여 상태·상한/초과 정책·혼합3능력 분배를 독립 Python 정수 모형으로 검산한 결과를 포함한다. 구/새 누적 비용2,700/1,305를 확인했고, 임의 초기값의 정확 상태와 위 재환산 표를 계산했다. 최대 int 보관/초과 실패도 모형에 포함했다.

이 결과는 실제 C# 서비스 실행·Unity 컴파일·Save21 이관·생산 저장의 정상 재개 증거가 아니다. 실제 구현 뒤에는 기존/새 프로필 각각의 미확정·0/1/3/4칸 완료·과거 단일/현재 복수 XP·탐방 부분XP+후속 임금·상한0/정확/초과·구 확정20과 현 가이오40·실패 저장 재시도·잘못된/미등록 프로필을 격리 Unity에서 검증해야 한다.

## 8. 근거 파일

- `D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Runtime/StatGrowthCalculator.cs`
- `D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Runtime/StatXpChange.cs`
- `D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/State/StatStateEntry.cs`
- `D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/State/PlayerState.cs`
- `D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Runtime/PlanGrowthPreview.cs`
- `D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Runtime/PlanXpSettlement.cs`
- `D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/State/LifeProgressState.cs`
- `D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Runtime/HalfMonthXpProgression.cs`
- `D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/State/ExplorationXpOutcomeState.cs`
- `D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Runtime/RunStateJsonSerializer.cs`
- `D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/State/RunState.cs`
- `D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Runtime/RunStateFileStore.cs`
- `D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.cs`와 `.Home.cs`
- `N:/개인/0게임개발/UDT3/output/lesson_curriculum_v9_20261020/curriculum_proposal.json` — 후보이며 실제 전체 적용본이 아님.
