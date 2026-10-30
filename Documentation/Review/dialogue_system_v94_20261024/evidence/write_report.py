from pathlib import Path
import json,shutil
root=Path('D:/unity/project/UDT3/Review/dialogue_system_v94_20261024');root.mkdir(parents=True,exist_ok=True)
report='''# 대화 시스템·공통 UI v94 검수 인계 — 2026-10-24

## 최종 승인 기준
- 기본 UI 팔레트: 검정 #000000, 흰색 #FFFFFF, 파랑 #1098F7, 크림 #FFF5D5, 남색 #192A51.
- 큰 대화창·팝업·정보 패널은 불투명 흰색. 크림색은 작은 버튼과 보조 요소, 남색은 본문과 주요 버튼, 파랑은 선택·활성 강조에 사용.
- 빨간 알림 점, 분홍 친밀도, 기억카드 축 테두리, 피로 단계·활동 분류·전투 결과의 의미 있는 기능색은 유지.
- 독립 프롤로그 씬에서는 자동·로그·스킵을 표시하지 않는다. 인게임의 공통 원고 재생에는 유지한다.
- 자동 아이콘은 중앙 A와 원형 화살표. 기존 재생 삼각형 아이콘은 교체.

## 구현
- 홀드 배속 제거. 타이핑 중 첫 클릭은 현재 문장 전체 표시, 다음 새 클릭은 다음 문장으로 진행.
- 인게임 대화창 오른쪽 위에 자동·로그·스킵. 자동은 문장 완료 후 대기, 로그에는 완료한 문장만 기록, 스킵은 선택지에서 멈춤.
- 로그는 현재 실행 세션의 최대 400개 기록이며 저장 파일에 영구 보존하지 않음. 타이틀/캐릭터 생성에 돌아가면 초기화.
- 중앙 선택지: 이전 화면 블러·dim, 선택지별 분리된 박스와 중앙 정렬. 선택지가 열릴 때 도구를 선택지 묶음 위로 이동하여 네 번째 선택지와의 겹침 해결.
- 대화창 폭 약 48%, 긴 문장은 높이 확장. 이름은 크게 굵게, 직업은 작고 다른 색. 이름/직업은 기존 NPC 미디어 자료를 사용하며 모르는 직업은 임의 생성하지 않음.
- 다음 안내는 원 안의 >. 흰 패널에는 남색, 배경 위 나레이션에는 흰색.
- 원고·대사·선택지·MBTI 점수·보상·음악·기존 전환 시간은 이 작업에서 변경하지 않음.

## 확인한 근거
- Unity 정적/로직 검사 71건 통과: 대화창 3크기·긴 문장 경계, 기존 NPC 직업 대응, 홀드/일반 재생 속도 동일 등.
- 실제 Windows 창: 바룩 방문에서 클릭 즉시 표시, 자동 진행, 로그 중 일시정지, 로그 닫기, 스킵 확인/취소를 확인.
- 실제 Windows C01: 스킵이 네 책임 선택지 앞에서 정지하고 선택 증거를 임의 기록하지 않는 것을 확인. 네 선택지와 도구 위치가 겹치지 않는 것을 추가 확인.
- 최신 흰 패널 버전: 새 게임 → 캐릭터 생성 → 프롤로그에서 도구 없음, 클릭으로 현재 문장 완성, 런타임 오류 없음 확인.
- 팔레트/기능색 보존 소스 검사 통과. 최신 Windows Player 빌드는 오류 0·경고 0. 기존 Editor 도구의 obsolete 경고 및 URP 설정 경고는 별도이며 전체 Editor 경고가 0이라는 뜻은 아님.
- 배포용 Assembly에서 임시 WindowsV94Probe 및 세 C01 자동실행 smoke 클래스가 제외된 것을 검사.

## 실행본·원본
- 최신 검수본: D:/unity/project/UDT3/Builds/UDT3_Demo_RC3_v94_white/UDT3Demo_RC3.exe
- 해당 폴더의 Data·UnityPlayer 등 동반 파일과 함께 보관해야 함. 실행 파일만 복사하면 안 됨.
- 이전 v94/ palette/ final 폴더는 최신 요청 전 중간 빌드이므로 white 폴더를 검수에 사용.
- 실제 원본 프로젝트: D:/unity/project/UDT3/UDT3. 배포 빌드는 기존 소유 QA 복제 프로젝트에서 생성.
- 사용자 저장과 RC1/RC2는 수정하지 않음. QA는 UDT3_AutomatedAudit/UDT3_DialogueV94QA 별도 저장 공간 사용.
- 복제 프로젝트의 빌드 설정·임시 smoke 래핑을 원래대로 복구하고 임시 빌드 도구를 제거함.

## 한계·다음 확인
- 이번 변경의 중심은 실제 생활·방문·공통 원고·운영 코어 UI. 은퇴한 Rework 검토 씬의 과거 배속 코드는 변환 대상이 아님.
- 최신 버전으로 데모 처음부터 엔딩까지 수동 전수 플레이, 전 기기 해상도·장문 전수 확인, 프레임 시간 측정은 완료했다고 보지 않음.
- 기존 출시 워크플로우의 T1~T3 승인 상태를 유지하며 T4 최종 출시 검수는 열려 있음. 이번 UI 검수는 전체 게임 완성률을 뜻하지 않음.
- N 드라이브 읽기는 되지만 신규 폴더 쓰기가 응답하지 않아 N의 PROJECT_CONTEXT/HANDOFF는 v94로 갱신하지 못함. 추정으로 갱신됐다고 표시하지 말 것. 이 D 드라이브 보고서와 evidence를 현재 v94 인계 자료로 사용.

## 향후 수정 진입점
- 팔레트: Assets/_UDT3/Scripts/UI/GameUiPalette.cs
- 대화창과 아이콘: UI/DialogueVisuals.cs
- 자동·로그·스킵: UI/DialogueReaderUI.cs
- 선택지: UI/ChoicePopupPresentation.cs, UI/DialogueChoiceBackdrop.cs
- 독립 프롤로그/공통 재생 구분: UI/PrologueScreenView.cs의 sequenceMode 및 BindReader
- 검증: Editor/DialogueUiV94Audit.cs. 증거는 이 문서 옆 evidence 폴더 참조.
'''
(root/'UI_개편_검수보고.md').write_text(report,encoding='utf-8')
print(root)
