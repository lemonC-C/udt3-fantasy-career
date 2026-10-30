# PLAN-UI-05 — 날짜·폰트·상태 표시·v09 대조 결과

2026-09-20. Unity6.6 / 6000.6.0f1. **구현 및 격리 Unity 전체 감사 PASS. 현재 SaveVersion6.**

## 반영한 내용

- 1225년3월부터1230년2월까지 기존5년·120반달·480활동. 1225년1월1일 일요일을 기준으로 윤년 없이365일, 매년 같은 월일의 요일+1. 내부1~5연차와 C01/C02 조건은 유지한다.
- 화면 좌측 상단은 `1225년 3월`처럼 실제 연·월만 표시한다. 생일의 유효 월일 계산은 추가했지만 생일 입력/저장/이벤트는 구현하지 않았다.
- 제공 폰트4개를 공유 자산으로 참조한다. 제목/강조 실행은 케듀B, 설명/일반 조작은 케듀R, 기존 대화·지문·선택 본문은 알림장R. Line은 배경에 따른 제목 대안으로 참조한다. OS설치 폰트에 의존하지 않는다.
- 달력 버튼/뒤 패널과 활동8종 버튼을 반투명으로 조정하고 여백을 확보했다. 공통 골드·기력·피로의 위치를 달력/종류 화면에서 유지한다. 하단 선택 개수·기력합계·예상잔액은 제거하고 실행 사전검사는 유지한다.
- 피로0/30/60/80 단계의 초록/노랑/주황/빨강 글자와 상태명을 사용한다. 현재 기력/고정 예산, 현재 피로 기준 다음 일정 기력100/90/80/70을 구분한다.
- 낮은 가로 화면과 세로 화면에서도 능력 게이지·4개 일정·현재 활동 장면·조작 버튼이 겹치지 않도록 배치했다. 기존 한 활동씩 정산/게이지 연출을 유지한다.

v09 HTML과 기획 대화6개629메시지를 CURRENT와 대조했다. 상세 근거/후속합의는 [ACTIVITY-PLANNING-V09-REVIEW.md](ACTIVITY-PLANNING-V09-REVIEW.md). HTML의90G·옛XP·즉시능력+1·과거효율16/24/32/40을 복원하지 않았다. 현재60G·3카드XP8/8/0·잔여XP성장식을 유지한다.

## 저장 변경과 보존

30/60/80은 비등간 경계이므로 저장된 자원 정책에 경계 배열과 정책 스키마를 추가했다. 실제 RunState 직렬화 구조가 바뀌어 SaveVersion6으로 증가했다. 날짜/폰트 때문에 올린 것이 아니다.

v5의 진행 중 계획은 기존30/60/90정책·예산·영수증·잔액을 유지한다. 다음 계획부터 새 정책으로 한 번 갱신한다. v3/v4 이관도 유지하며 파일을 읽는 것만으로 원본을 덮어쓰지 않는다. 누락/위장된v6정책은 거부한다.

Owner실제생활v5저장의 **별도 복사본**을 읽어 이관/복원했다. 기존 Player/XP/자원/날짜/계획/영수증/Event/Job/Style/Memory/Relation 필드가 보존됐고 파일 해시는 불변이다. 활동·날짜 진행·파일 쓰기를 호출하지 않았다.

`OWNER LIFE V5 MIGRATION FIXTURE PASS | Schema:5_to_6 | ExistingFields:PRESERVED | Restore:PASS | FileHash:UNCHANGED | ActivityAndCalendarActions:0 | DiskWrites:NONE`

## 검증 근거

증거 폴더: `D:/CodexData/temp/UDT3-PLAN-UI-05/attempt-01/`.

| Unity 프로세스 | 검증 결과 |
| --- | --- |
| foundation | 달력120offset/2190일·생일/요일·폰트4개/씬빌드의존성·피로8경계·v5커서5경우·v6슬롯4경우·실제Owner저장복사본·기존전체회귀 PASS |
| plan-play | 실제Play2회, 화면이동·가로/낮은창/세로배치·순차활동·XP게이지·기존C01진입/완료/복귀 PASS |
| calendar-play | 날짜테스트Play2회+Bootstrap1회,120날짜·리셋·OnGUI·CoreUI1개 PASS |
| life-resume | 실제Play4회, 초안·활동재개·파일교체실패/재시도·Core체크포인트·복귀저장실패후script reload·중복지급방지 PASS |
| life-schedule | 실제Play2회,6계획24활동·예정일마지막연출확인·C01자동진입/재실행/완료·같은날짜복귀·다음반달이동 PASS |
| life-presentation | 실제Play7회, 피로0/30/60/79/80/100 ×1100×799/980×510/480×799 ×달력/종류, 헤더좌표동일·상태불변·색상/한도·폰트·C01실제대사표시 PASS |

**6프로세스 모두 Exit0, C#오류0·경고0, 감사실패0. 실제Play진입18회.** C01 Route7/7·C02책임4/4·JobEvidence exactly once·NodeOperation재적용없음·C02Style0/미완료·지워진흔적 발견기록없음이 유지됐다.

PNG99장: 기존계획55·날짜1·자원재개3·자동일정3·새표시37. 주요 달력/활동종류/팝업/가로·세로기록/피로색상/실제C01대사 폰트를 직접 확인했다. 새피로표시 PNG는 실제격리저장을 사용한60G장면이다. 기존 plan-play의0G/자원정산전 표시는 XP전용메모리감사이며 실제Owner상태가 아니다.

검사는 실제 Editor Play렌더링과 UI동작메서드 호출을 사용한다. 모든버튼을 OS마우스로 눌렀다는 뜻은 아니며 PC/모바일 Player빌드 검증도 아니다. 기존 대화UI는 폰트만 연결했으며 생활화면의새디자인으로전면교체하지 않았다.

제작 Unity를 조작하지 않았다. Core/생활 원본 슬롯 및 각각의tmp/bak경로 **6/6불변**을 사전/사후 SHA256·존재여부로 확인했다. 격리 프로젝트는 `UDT3_AutomatedAudit/C02ResponsibilityConfirm` 전용저장만 사용하고 원래격리저장도 복원했다.

감사 후 제작 자산420개를 격리 복사본과 비교했다.419개는 SHA256이 동일하고, 기존 Builder 재생성 검사가 만진 `C02_Test.asset`만 빈 `value:` 행의 끝 공백4개가 달랐다. 해당 공백 외 내용 동일과 Builder 직렬화 왕복 PASS를 확인했다. 제작 자산을 이 공백에 맞춰 수정하지 않았다. 입력 HTML 해시도 조사 당시와 동일하다. 자산/코드와 도구·보고서 사본은 `D:/CodexData/temp/UDT3-PLAN-UI-05/Source-after/`, 비교 목록은 `source-audit-manifest.json`에 보관했다.

## 주요 구현 파일

- `Runtime/LifeCalendar.cs`, `Core/LifeCalendarDefinition.cs`, `Data/System/LifeCalendar.asset`: 실제연도·365일·기준요일·생일유효성.
- `UI/GameTypography.cs`, `UI/GameTypography.asset`, `UI/CoreEventMinimalUiController.cs`, `Assets/Scenes/Bootstrap.unity`: 제공폰트참조·역할별스타일·Core연결.
- `Debug/HalfMonthPlanPlayTest.cs`, `Debug/LifeCorePlayTest.cs`, `Debug/LifeCalendarPlayTest.cs`, 관련테스트씬: 공통헤더·반투명배치·폰트공유.
- `Runtime/ActivityResourceRules.cs`, `Core/LifeResourceDefinition.cs`, `Data/System/LifeResources_Prototype.asset`, `State/LifeResourceState.cs`, `State/RunState.cs`: 명시적피로경계·동결정책·Save6이관.
- `Editor/FatiguePolicyAudit.cs`, `Editor/TypographyAudit.cs`, `Editor/LifePresentationPlayModeAudit.cs`, 기존회귀감사·`Tools/Run-PlanPlayTestAudit.ps1`: 경계/호환/실제Play검증.

위경로는 별도표기없으면 Scripts는 `Assets/_UDT3/Scripts/`, Data/UI자산은 `Assets/_UDT3/` 아래다. 콘텐츠식별자와대사는 새로 만들지 않았다.

## Notion과 Owner 실행

명시된Owner요청에 따라 [02-1날짜](https://app.notion.com/p/3d75072731a781a995bef5284bd31abd), [03-6활동/피로](https://app.notion.com/p/3d65072731a78184acb2cc5b072b7a6f), [13-4통합/폰트/UI](https://app.notion.com/p/3d85072731a781b995f5ef16000eefbb), [13-8제작인계](https://app.notion.com/p/3df5072731a78135bfa5db367d0d2f6a)를 갱신하고 재조회했다. 기존본문과과거검증이력은 보존했다.

**Play종료 → Assets > Refresh → UDT3 > Play Tests > 반달 활동 계획 테스트 실행.** 기존생활저장에서 이어가며 초기화는 필요없다. 세부확인은 [PLAN-01-PLAYTEST.md](PLAN-01-PLAYTEST.md).

이번UI/날짜변경은 플레이확인 가능하다. 실행카드는 기존3개다. 체력의육체피로완화·추가Card ID·생일입력/저장·정식온보딩·전체활동/Seed/Core20은 후속범위이며 대사·새분기는 보류한다.
