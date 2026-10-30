# CURRENT · Owner 후속 dim 70% 적용 — 2026-10-13

Owner 요청: 기존 배경 dim이 약하므로 알파70 정도로 강화한다. 이를 검정 배경 막의 불투명도70%, Unity 알파0.70으로 적용했다. 이전0.28은28%였다.

Production 변경은 `Assets/_UDT3/Scripts/UI/DialogueScenePresentation.cs`의 `BackgroundDimAlpha = .28f` → `.70f` 한 줄이다. 수정 전 원본과 바이트 비교로 이 한 줄 외 변화 없음 확인. 공통 helper를 사용하는 일반 방문·이드로 온보딩·Core UI에 함께 적용된다.

입장에서는0→0.70, 퇴장에서는0.70→0으로 dim을 전환한다. NPC/대화창은 dim 전경 레이어이므로 선명하게 유지한다. 전환 시간·밝은 배경 유지 시간·큰 중앙 NPC 구도·데모 기본13명·타이핑/입력·대사/선택·비용/보상·저장구조는 그대로다. Save17, W7진행중, 확정완료7/13=53.85% 유지.

이번 검수는 한 줄 색상 조정에 필요한 컴파일과 대표 Native 화면 확인으로 제한한다. 이전 전체11,839검사/13방문/C01·C02경로/22PNG는0.28 적용 당시의 기록으로 보존하며,0.70 코드에서 전체를 다시 실행했다고 주장하지 않는다. 이전 증거는 `Tools/DialogueSceneDemo_20261013`에 유지한다.

최종 검수 PASS: 기존 Native 준비 틀로 이드로 첫 발화800×450 한 화면만 확인했다. 대표 프레임88검사에서 실제dim0.70, NPC/대화창alpha1, dim이인물뒤에있음, 큰중앙구도/비율/본문영역을 확인했다. 컴파일/실행 오류0, Main/격리 helper SHA일치, 승인 원고·기존 상태·보호 저장 불변. Owner Unity3개는 유지하고 검수 Unity는 종료했다. 전체 경로 테스트를 반복하지 않았다.

현재 소스 증거: `source-change-report.json`과 수정 전 helper 백업. 실제 화면 `evidence/chief-dim70-800x450.png`, `evidence/dim70-focused-report.json`, `native-dim70.log`를 보존한다. Root도 실제 PNG를 확인했다. Notion 최신 연출 문서와 워크플로우/NPC 정본을 포함한5개 페이지 상단에70%현재값을 기록하고 읽기 재확인했다. 아래28%기록은 당시 검수 이력으로 남긴다.

최신 연출 문서: https://app.notion.com/p/3f85072731a78151a7dfc1f9cc98c944
