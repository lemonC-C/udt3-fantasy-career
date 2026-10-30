# ‘계속하기’ 본편 실행 반영 수정 — 2026-10-16

Owner가 마지막 결과에 계속 ‘확인’이 보인다고 제보했다. 본편 소스는 ‘계속하기’였지만, 실제 Library/ScriptAssemblies/Assembly-CSharp.dll의 HalfMonthPlanPlayTest.DrawResultActions 메서드 IL 문자열은 ‘확인’이었다. 씬의 textOverride가 원인이 아니며12_Results.unity에는 비어 있지 않은 textOverride가 없었다.

본편 Play를 키보드 Ctrl+P로 종료한 것을 확인했다. 단순 Refresh/소스 timestamp 변경으로 갱신되지 않아 Project 검색에서 실제 HalfMonthPlanPlayTest MonoScript를 선택하고 Assets/Reimport를 실행했다. 본편 로그에서 해당 소스 GUID/경로의 재가져오기와 ‘AssetDatabase observed changes in script compilation related files’에 따른 컴파일 요청을 확인했다.

실제 본편 Assembly-CSharp.dll이 새로 생성된 뒤 Mono.Cecil로 DrawResultActions의 문자열 상수를 다시 읽었다. 첫 결과 버튼 문구는 ‘계속하기’로 확인됐다. COMPILED-CAPTION.json에 컴파일 메서드/문구/DLL 시간을 보존했다. DLL을 수동 패치하거나 격리 DLL을 본편에 복사하지 않았다.

앞선 문구 변경 보고는 소스 반영만 확인한 상태로, 실제 Editor 실행 반영 검증이 부족했다. 이번에 정정한다. 본편 직접 재가져오기·실제 컴파일 결과 확인이며, 새 전체 플레이를 실행했다고 기록하지 않는다. 앞서 중앙 정렬/4활동 진행 검수는 유효하다.

게임 소스의 문구·중앙 정렬·진행 콜백은 앞선 요청대로 유지한다. Save20/원고/씬/Runtime 규칙 변경 없음. Owner는 새 Play에서 기존 저장으로 이어하면 새 문구를 확인할 수 있다. W0–W6완료7/13≈54%, W7 확장 HOLD 유지.
