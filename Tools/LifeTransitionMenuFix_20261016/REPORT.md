# 인게임 전환 편집기 메뉴 누락 수정

이전 안내에서 격리 프로젝트의 컴파일만 확인하고 본편 Unity에 메뉴가 실제 등록됐는지 확인하지 못했다. 본편의 컴파일 입력 목록과 Editor DLL에 새 LifeTransitionSettingsWindow 타입이 없는 상태였다. 메뉴 문자열의 한글 경로나 우선순위 문제는 아니었다.

메뉴와 편집창을 이미 컴파일되는 SceneFlowDirectorEditor.cs에 통합했다. 별도 신규 편집기 파일/meta는 before에 보관 후 정리했다. 기존 씬 전환 인스펙터에 ‘인게임 내부 전환 시간 열기’ 버튼을 추가했다. 시간 필드는 한국어로 표시하고 편집창 최소 폭을 확보했다.

본편 실제 Unity Editor의 DLL에서 창 타입을 확인했고, Windows 메뉴 트리에서 UDT3 → 화면 전환 → 인게임 내부 전환 시간의 등록을 확인했다. 해당 메뉴를 직접 클릭하여 편집창이 표시되고 기존 생활 템플릿의 값이 보이는 것까지 확인했다. 새 컴파일 오류와 편집창 예외는 없다.

게임 Runtime17소스와 인게임 씬1개는 이전186검사 통과본과 해시가 같다. 이번에는 게임 Play를 반복하지 않고 실제 편집기 접근을 검증했다. 프롤로그/대사/저장/Stable ID/Save20 변경 없음. 대단계7/13≈54%, W7 HOLD 유지.

증거: RESULT.json, LIVE-MENU.json, OPENED-WINDOWS.json, verified-transition-editor.png, main-editor-open.log. 이전 작업의 검증 기록은 그 시점의 역사 기록으로 보존한다.
