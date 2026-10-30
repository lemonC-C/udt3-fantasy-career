C01 두 단계 능력 선택 데모 — 플레이 검토 안내
2026-10-18

적용: 기존 Unity 데모에서 새로 진입하는 C01에 책임1 → 방법1 → 조건에 따른 능력 직접 사용을 연결했습니다.
A는 [재주16] 실제 수행 뒤 [재주28] 선택이 열립니다. 2차를 쓰지 않아도 1차 성과는 남습니다.

실행
Windows/UDT3_C01_DemoReview.exe를 실행해 새 게임으로 진행하세요.
검토용 실행본은 UDT3_AutomatedAudit/WF03C01 저장 환경을 사용하므로 원래 Unity 생활 저장과 분리됩니다.
원래 Unity에서도 같은 새 C01이 적용되었습니다. Boot/Title 새 게임이나 C01 진입 전 저장으로 확인하세요.
이미 진행 중이거나 완료한 구 C01 저장은 이전 원고와 S/N·T/F 기록을 보존합니다.

원고 편집
UDT3 → 대화 원고 → C01 개편 원고 전체 편집
실제 에셋: Assets/_UDT3/Resources/CoreEvents/C01_SequentialV3.asset
전체 분기를 한 플레이에서 읽는 것은 아닙니다. 분기별 진행 순서로 편집하세요.
사용자 편집 후 초기 seed 생성기를 다시 실행하면 편집이 덮일 수 있으므로 평소 편집에는 위 메뉴를 사용하세요.

검토할 내용
1. 상황과 책임·방법이 쉽게 이해되는지.
2. 추가 능력을 사용하거나 여기서 마무리했을 때 성과가 명확한지.
3. 새싹 전투와 마지막 '아직 배울 게 많네...'까지 흐름이 자연스러운지.

검수 범위
런타임44경로·능력 경계12·복원1132·디스크56·구버전2, 실제 화면8+편집 경계2경로를 확인했습니다.
Windows는 실제 Boot→Title 후 별도 메모리의 A/J/DEEP/이름 미소개1경로·14묶음·능력2회·9장 캡처를 확인했습니다.
정상 육성/실제 영속 생활 동선 전체/하드웨어 입력/재미 검증 완료를 뜻하지 않습니다.
새 C01 XP·Gold·Trust·카드는0입니다.

빌드 보고서 읽기
build_result.json이 최종 조합 판정입니다.
Windows/c01-sequential-demo-build-report.json은 Editor 종료 전 엄격한 byte 차이 발견을 그대로 보존합니다.
Windows/post_exit_source_verification.json은 종료 후69보호 파일의 원래 hash 일치를 확인합니다.
이 두 기록을 서로 다른 검사 시점으로 구분하세요.
프로젝트 전체 Registry는 별도 발견사항이 남아 있으며 이번 신규 v3 등록 범위 통과와 다릅니다.

상세 검수: verification_summary.json / production_preservation_check.json / evidence/
최신 노션: https://app.notion.com/p/3fd5072731a781a9adefd5777401094f
