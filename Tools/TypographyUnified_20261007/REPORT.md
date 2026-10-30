## 최신 CURRENT — 타이틀 패널 제외 모든 게임 글씨14

2026-10-07 추가 Owner 요청으로 생성/이어하기/프롤로그/생활/NPC/Core/기억 전투 글씨를14포인트로 맞췄다. 타이틀 본문 패널의 기존 크기는 유지한다. 글꼴 파일은 기존 에이투지체4Regular를 유지한다. 자동 폰트 축소를 끄고 카드 높이를 확보했다. 실제 FlowPresentationPlayAudit108검사, 온보딩9경로, 첫 일하기3경우 및 WORK/LEARN/TRAIN_SELF 카드 렌더링 회귀 PASS. 자세한 범위와 근거는 ../FLOW-PRESENTATION-20261007.md를 따른다. 아래 ‘다른 글자 크기 유지’ 문구는 이 변경 이전의 기록이다.

## 이전 CURRENT — 2026-10-07 전체 글꼴 통일 · Owner 지시 반영

최신 Owner 지시로 제목·설명·대사·나레이션·숫자·선택지의 모든 공통 글꼴을 에이투지체 4Regular로 통일했다. 아래 이전 기록의 KERISKEDU / 학교안심 알림장 역할 배정은 역사 기록이며 현재 구현 기준은 이 절이다. 대사 원문과 Stable ID는 변경하지 않았다.

### 구현 범위

GameTypography의 Title / OutlineTitle / Interface / Story / Choice 5역할은 Assets/_UDT3/UI/Fonts/에이투지체/에이투지체-4Regular.ttf를 공통 참조한다. 책임·방법·능력 추가·NPC 생활 대화·대화 검수 선택지 문구는 마지막 Owner 승인 크기 14로 통일했다. 기존 책임 선택 버튼 높이 35와 다른 글자 크기·화면 배치는 유지한다. 기존 Bootstrap 선택지 표시도 14로 맞췄다.

### 검증 및 저장

TypographyAudit PASS: 5역할 폰트 참조, Embedded Font Data, Bootstrap UI 연결, 씬 의존성을 확인했다. 격리된 Unity 실제 Play 검증 PASS: 활동 48개, C01/C02 완료와 실제 Play 재시작 이어하기, 선택지 표시 및 글자 잘림 검사, 이전 일정 편집 복사. 검증 보고 48,138 checks PASS. 이번에는 기존 전체 18코어 검증을 반복하지 않고 해당 UI 변경 범위를 검증했다.

첨부 Owner 로그는 C01 완료 뒤 HalfMonth 5와 C02 완료 뒤 HalfMonth 11에서 CORE_RETURNED Saved:true를 확인했고, 최종 HALF_MONTH_ADVANCED는 HalfMonth 12 / AppliedSlots 0 / SaveVersion 16이다. 이번 수정은 저장 구조·보상·판정·대사·영구 ID를 변경하지 않으며 SaveVersion 16을 유지한다. 검증은 별도 프로젝트에서 수행하여 Owner 저장을 덮어쓰지 않는다. 실행 중 글꼴 캐시 갱신을 위해 Play를 종료 후 다시 시작하면 된다. 저장 삭제는 필요하지 않다.

### 진행 상태 및 근거

현재 W5/W5.5–W6 통합 최종 Owner Play 검수 단계. 확정 완료 5/13 = 38.46%는 유지하며 두 번째 코어 테스트만으로 전체 단계 승인을 추정하지 않는다. 로컬 근거: Tools/TypographyUnified_20261007/font-audit.log, play.log, evidence/quick-play-report.json, C01/C02 선택지 스크린샷. 기존 변경 파일은 before 폴더에 보관했다.

---
