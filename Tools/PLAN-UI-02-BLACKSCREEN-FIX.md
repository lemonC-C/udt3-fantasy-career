# PLAN-UI-02 — 검은 화면 수정

2026-09-19. Owner가 실제 Unity Play에서 검은 화면과 Console 오류0을 보고했다.
수정본은 격리 프로젝트의 전체 감사와 실제 Unity Play를 통과했다. 열린 제작 Editor의 재컴파일·Owner 재확인은 별도로 필요하다.

## 확인한 원인

제작 프로젝트의 실제 `Library/ScriptAssemblies/Assembly-CSharp.dll`에는
`HalfMonthPlanPlayTest.Awake`, `OnEnable`, `ResetPlan`, `ExecuteSelectedPlan`이 있었지만
화면 진입점 `OnGUI`, `DrawCalendarScreen`, `OnDisable`, `ReleaseVisuals`는 없었다.
해당 컴파일 입력에도 본문 C#만 있고 새로 분리한 Presentation C#은 없었다.
씬의 스크립트 GUID와 활성 상태·데이터 참조는 정상이고 Game View의 IMGUI 표시도 켜져 있었다.

직전 검사를 통과한 복제본에는 두 C# 파일과 화면 메서드가 모두 포함돼 있었다.
실제 소스 파일과 복제본의 해시만 비교해 실제 Editor의 컴파일 입력 누락을 잡지 못했다.
partial 파일에만 있던 Unity 콜백이 빠져도 본문은 컴파일 가능하므로 오류 없이 화면이 비었다.
왜 제작 Editor가 새 파일을 아직 가져오지 않았는지는 확정하지 않았다.

## 수정

- 화면 코드를 기존 씬이 참조하는 `HalfMonthPlanPlayTest.cs` 안으로 합쳤다.
- 분리했던 `HalfMonthPlanPlayTest.Presentation.cs`와 그 meta만 제거했다.
- 기존 MonoScript GUID는 유지한다. 화면 배치·조작·성장·날짜·사건 규칙은 그대로다.
- 새 파일의 가져오기 여부에 따라 화면 콜백만 빠지는 의존성을 제거했다.
- 저장 구조·정본 콘텐츠·신규 ID 변경은 없다. SaveVersion3이다.

## 검증과 보존

증거: `D:/CodexData/temp/UDT3-Plan-UI-02-BlackScreen/`

- `compilation-evidence.json`: 수정 전 제작 DLL의 SHA-256과 메서드 존재 여부. 수정 후 복제본 DLL에서는 검사한8개 메서드가 모두 존재한다.
- `attempt-01/foundation.log`: 계획·성장·정산·120반달·C01 7 Route·C02 책임/Save/Resume 회귀 PASS.
- `attempt-01/plan-play.log`: 실제 Play 진입2회 모두 OnGUI 호출, 화면 이동·4칸 실행·Core 완료/복귀 PASS.
- `attempt-01/calendar-play.log`: 독립 달력 및 Bootstrap 실제 Play PASS.
- 세 프로세스 Exit0, C# 오류0·경고0, 감사 실패0.
- 실제 Play PNG22장 생성. 수정 후 달력과 팝업을 직접 확인했다.
- `protection-check.json`: 기준298개→296개. 기존 UI C# 1개 변경, 분리 파일/meta 2개 제거만 발생.
- 복제본과 제작 Scripts202개(meta 포함) 해시 일치, 누락·추가 없음.
- 공통 Runtime·Core·State·데이터·씬·Packages·ProjectSettings는 기준과 동일.
- 제작 Save main 해시 동일, tmp/bak 없음. Notion 수정 없음.

감사는 격리 Unity에서 공개 조작 API와 실제 OnGUI 렌더를 확인한다.
사용자의 열린 Unity를 조작하거나 모든 버튼을 물리 마우스로 자동 클릭했다는 뜻은 아니다.

## 실제 Editor에서 적용

1. 현재 Play를 종료한다.
2. **Assets > Refresh (Ctrl+R)** 후 Import/Compile이 끝나기를 기다린다.
3. **UDT3 > Play Tests > 반달 활동 계획 테스트 실행**으로 진입한다.

아이보리 배경의 반달 달력과 활동 자리4칸이 보여야 한다.
열린 제작 Editor가 수정본을 다시 컴파일하기 전에는 이전 검은 화면이 남을 수 있다.
