# v22 탐방 기절 회복 연결 — 검수 설계

상태: 구현 API 확정 전 검수 준비. 실제 Unity 검수 결과가 아니다. 생산 소스·clone·원본 Editor·사용자 저장은 조작하지 않는다. 실행 담당자는 `new_content_ui_audit` 한 명이다.

## 이번 구현의 계약

root의 최소 구현안은 기존 Save23·필드·탐방 schema1/2/3을 바꾸지 않고, 기존 ExplorationPhase 여섯 값 뒤에 RecoveryNotice / RecoveryDialogue / RecoveryAffinity를 추가하는 것이다. 기존 enum의 숫자를 바꾸면 안 된다.

기절 후 순서는 탐방의 실제 부분XP 정산 → MarkSettled → 회복 안내 → 마르다 대사 → 친밀+1 영수증 → 공통 친밀 토스트 ACK → 남은 활동 스킵·다음 반달 한 번이다. 선행 읽기 문서의 ‘회복 후 XP정산’ 제안과 다르므로 이번 감사는 root가 정한 새 순서를 검사한다.

회복 중에는 XP가 이미 정산되어 IsSettled가 true이지만 IsRecoveryPending도 true다. 따라서 기존 IsExplorationUnsettled의 사용처는 회복 중 계획 실행이나 새 탐방을 허용하는 우회 경로가 되지 않아야 한다. 회복 중인 원고·재고·부분XP·전투 정의·RNG·카드 사용 원장·프로필은 원본을 보존한다.

기존 `Combat/DemoFlow.json`의 안내와 마르다 한 줄을 그대로 재사용하며 새 NPC 대사를 만들지 않는다. 별도의 RunCombatState를 생성해 C01 데모 엔딩 소유권을 끌어오지 않는다. 새 친밀 source는 root 계약의 `EXPLORATION_RECOVERY:<runId>:<half>:<slot>`을 사용한다.

## 초기 fixture

실제 현재 콘텐츠·규칙으로 새 Current 회차를 만들고 명시적인 능력10·seed3·E2·첫 활동 탐방·나머지 세 활동 계획을 초기 fixture로 구성한다. 활동 시간은 실제 소유 UI의 `ActivitySlotDurationHours(0)`에서 얻으며 첫 칸96시간을 사용한다. 이후 진행은 실제 Advance / BeginCombat / 올바른 축 대응 / CompleteCombat 및 소유 UI의 물품 획득·부분XP 정산 API를 사용한다. 진행 중 phase나 능력을 강제로 올려 회복으로 보내지 않는다.

v21의 독립 벡터는 0기준 index62가72시간, index72가96시간인 seed3 사례다. 두 경우 모두 이동77타일, 조우4회, 재료1개, 경과시간 약22.48시간, 전투 중 Faint였다. 첫 칸96시간 기준 부분XP는 `floor(24*22.48/96)=5`이다. 72시간/XP7은 실제3일 슬롯과 선행 정산 조건을 갖췄을 때만 별도 확인한다. 이 벡터의 저장 상태 단편은 baseline/qa_recovery_inputs에 있으나 새 감사가 그것을 완성 회차라고 가장해서 주입하지 않는다. 새 API가 동일 탐방 규칙을 보존했는지 실제 엔진으로 다시 만든다.

초기 설명에서 vector62를1기준 번호로 잘못 읽어 seed2와 연결한 부분은 이 문서에서 정정했다. 원래 기대100벡터와 실제 v21 증거는 바꾸지 않았다. seed2는 약24.72시간·6조우·재료0개/Faint이므로 재료 보존 대표 사례와 다르다.

이 초기 fixture는 검수 조건이지 자연 육성 도달 증거가 아니다. 실제 생활 달력과 다른 72/96시간 fixture를 쓴 경우 보고서에 명시한다. 추가로 입장 여유가 반올림0인 분기는 별도의 명시적 경계 fixture로 분리한다.

## 필수 검사

| 그룹 | 확인할 계약 |
|---|---|
| enum/저장 외피 | 기존 phase0..5 숫자·Save23·schema/필수 raw 필드·genuine20/21/22/23 유지 |
| 실제 기절→안내 | FinishExplorationActivity가 XP5·물품1 보존 후 Notice로 이동, 달력0 유지·잔여3칸 미실행 |
| 안내→대사 | 안내 전 잘못된 완료·ACK·달력직행 거절, 다음 입력은 Dialogue로만 이동 |
| 대사→친밀 | 원고는 기존 마르다 한 줄, 완료로 친밀 정확히+1 및 한 영수증만 생성 |
| ACK 선후 | 안내/대사 중 ACK로 건너뛰기 불가, 이번 미ACK 영수증이 남아 있으면 FinishRecovery 거절 |
| FIFO | 기존 미확인 친밀 영수증이 앞에 있으면 순서 보존, 다른 의뢰 공지를 회복 ACK 대신 소모하지 않음 |
| 친밀100 | 실제 증가0인 회복 영수증에도 정상 완료 가능, 보이지 않는 상승 토스트를 기다리며 정지하지 않음 |
| 달력1회 | 이번 회복 ACK 후 기존 계획의 남은3활동을 skip, 다음 반달 한 번, 완료 재호출·재접속으로 중복0 |
| 저장 재개 | Notice / Dialogue / Affinity 미ACK / ACK완료 / 다음 반달에서 각각 저장·재개, XP·재료·친밀·영수증 중복0 |
| 저장 실패 | QA 전용 실패 경로에서 안내/대사/ACK/달력 경계 차단과 재시도, 원문·영수증·일회 정산 보존 |
| 소유권/불법 전이 | 다른 회차·반달·슬롯·비기절·미정산·대사미완료·이미완료 호출 거절, 실패 시 변경0 |
| 기존 전투 | 다른 축 대응은 상대 행동축의 순수 피해, 일반 후퇴/무피해 계속·카드 재사용 제한·구 다중 조우 유지 |
| C01 회귀 | 기존 기절 회복 source와 +1·ACK bridge, 7턴 직접 데모 엔딩·위협5·카드222·원고 변경0 |

회복의 저장 정합성은 단순히 enum 값이 유효한지만 검사해서는 부족하다. 회복 단계에는 원래 탐방의 Faint·부분XP 정산 영수증·같은 source half/slot이 있어야 한다. RecoveryPending인데 이미 source보다 다음 반달인 상태를 받아 중복으로 달력을 전진시키면 안 된다. 완료 단계만 기존 Settled의 과거 반달 허용 계약으로 돌아간다.

## API 감사와 화면 검수를 구분

전용 C# 감사는 exact clone·회사·제품·EditMode를 확인하고 `Run()` bool만 제공한다. Editor 종료나 제품명 변경은 wrapper가 담당한다. 준비 제품명은 `ExplorationRecoveryV2220261021`이며 실행 담당자와 확인한다. 출력은 소유 QA persistent/V22/짧은GUID에만 저장한다.

게임 소유 UI를 비활성 테스트 오브젝트로 구성해 실제 Finish/Continue/ACK/Save API를 검증할 수 있지만, 이것을 화면 렌더링이나 실제 포인터 검수라고 보고하지 않는다. 여관 배경·마르다 이미지·텍스트 누적/줄바꿈·타자 완료·press/release·토스트 표시 후5초·레이어·메뉴 차단·클릭 중복 방지는 별도의 native 검수 목록이다. 실행 환경 문제로 못 보면 ‘미검수’로 남긴다.

v21에서 확인된 Unity JsonUtility의 elapsedHours 1ULP 왕복 차이는 숨기지 않는다. 원문과 standalone double probe 재현을 보존하고, 해당 숫자 한 토큰 외에는 정확히 비교한다. 시간은 유한·절대차1e-9 이하 조건에 한정하며, 회복 phase·XP·정수·RNG·전투정의·영수증에는 허용오차를 적용하지 않는다.

현재 작성된 항목은 검수 설계다. API 확정 및 실제 실행 전 PASS·검수율100%로 표시하지 않는다.
