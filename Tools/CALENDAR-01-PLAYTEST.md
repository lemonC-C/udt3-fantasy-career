# CALENDAR-01 — Unity 시간 흐름 플레이 테스트

## 실행

1. Unity의 UDT3 프로젝트에서 스크립트 가져오기와 컴파일이 끝날 때까지 기다린다.
2. 상단 `UDT3 > Play Tests > 시간 흐름 테스트 실행`을 클릭한다.
3. Game 탭에서 버튼을 눌러 본다. 끝나면 상단 Play 버튼을 다시 눌러 종료한다.

메뉴가 별도의 `Assets/_UDT3/Scenes/CalendarPlayTest.unity`를 실행한다.
원래 열었던 Bootstrap은 유지하고 Play 종료 후 기존 시작 씬 설정을 복원한다.
씬을 직접 열고 Play를 눌러도 실행할 수 있지만 기존 Bootstrap과 Additive로 함께 실행하지 않는다.

## Owner가 확인할 것

- 처음에는 **1년차 3월 전반**이 보이고 다음 반달을 누르면 후반으로 이동하는가?
- **1년차 마지막 반달** 버튼 다음에 **다음 반달**을 누르면 **2년차 3월 전반**인가?
- **5년 흐름의 마지막 반달**에서 **5년차 2월 후반**, 활동 자리 **477~480**이 표시되고 다음 버튼이 비활성화되는가?
- 글자와 버튼을 읽기 편한가? Play를 종료하고 다시 실행하면 처음부터 시작하는가?

## 이번 구현 범위

CURRENT 02-1 / 14-1에 LOCK된 3월 시작, 연차당 3월~다음 2월, 5년·120반달·480활동 자리의
날짜 계산과 미리보기다. 시작월·기간·활동 수는 `LifeCalendar.asset` 데이터에서 읽고
공통 `LifeCalendar` 계산기로 처리한다. 신규 콘텐츠 Stable ID는 없다.

화면의 활동 자리는 계획 가능한 자리의 순번이다. Gold·피로·XP 정산이나 활동 실행 횟수가 아니다.
기존 `RunState.halfMonthIndex`와 연결하지 않았고 디스크 저장도 하지 않는다. SaveVersion 3 유지.
사건 배치, 실제 엔딩, 생활 저장/복원, 새 분기와 대사는 아직 포함하지 않는다.

Core UI의 자동 생성은 활성 CoreEventRunner가 있는 경우로 한정했다.
이는 씬 이름이나 C02를 검사하지 않는 공통 조건이며, 별도 달력 화면에 사건 대기 패널이 겹치는 것을 막는다.

## Codex 검증 절차

`Tools/Run-CalendarPlayTestAudit.ps1`은 원본 Assets/Packages/ProjectSettings를 복사하고
회사명/제품명을 자동 감사용으로 바꾼 격리 프로젝트에서 순서대로 실행한다.
오류가 있으면 뒤 단계는 실행하지 않는다.

1. 120개 날짜 왕복 변환, 480자리 연속성, 월/연차 경계, 마지막 날짜, 잘못된 입력, 다른 설정.
2. 기존 C01 7경로 및 C02 책임 선택 4경로·중복 방지·저장/재개 회귀.
3. 실제 Play 진입, 달력 컨트롤 동작, 종료 후 재진입 초기화, 기존 Core UI 부팅.

검증 결과와 범위는 `Tools/CALENDAR-01-RESULTS.md`에 기록한다.
이 테스트는 Unity Editor 기준이다. 출시 전 PC·모바일 실제 빌드는 별도로 검사한다.

## 근거

- [02-1 CURRENT 시간 규모](https://app.notion.com/p/3d75072731a781a995bef5284bd31abd)
- [14-1 CURRENT 연차/반달 기준](https://app.notion.com/p/3d75072731a78112825ff35ff732240c)
- [13-7 최소 생활 루프](https://app.notion.com/p/3db5072731a78134a85ceb67c604af19)
