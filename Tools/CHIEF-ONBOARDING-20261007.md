# 첫 촌장 대화와 생활 메뉴 — 2026-10-07

사용자 요청: 첫 방문은 촌장만 열고, 촌장과의 대화 이후 다른 메뉴를 연다.

## 근거

- Notion 03-6: 새 회차 첫 계획은 모든 상위 Activity Mode 비활성, 방문 !만 활성. 하위는 촌장과 대화하기 하나. 실제 대화 완료 뒤 일반 계획 메뉴 정상화.
- 승인 원문: https://app.notion.com/p/3ee5072731a78132bffdf63d7e93a192 의 IDRO-ONBOARD. 일반 첫 방문 IDRO-1F와 별개.
- Tools/ACTIVITY-PLANNING-V09-REVIEW.md §7, 원본 v09 485~500/616~638: 슬롯 0 사용. 필수 온보딩은 일반 생활 대화·공감 해금 근거가 아님.
- 장면별_연결표.csv: IDRO-ONBOARD RESTORED_APPROVED_SOURCE. Build-ChiefOnboarding.py가 승인 원문만 18노드/9경로로 연결하며 원문 전문·SHA를 JSON에 보존한다.

## 적용 범위

- GameFlow 04_InGame 새 회차: 0G, 피로0, 기본 기력100. 프롤로그 완료 후 첫 생활 저장에 실제 FLAG_PROLOGUE_COMPLETE와 온보딩 필요 상태를 기록한다.
- 방문 ! → 촌장과 대화하기 → 승인 원문의 두 선택 → 공통 마무리 → 완료 저장 → 일반 계획 편집.
- 화면과 API 모두 일반 활동 선택·계획 확정을 차단한다. 대화 클릭/선택만으로 잠금이 풀리지 않는다.
- 슬롯·달력·Gold·기력·피로·XP·Job/Style·Familiarity/Trust·일반 방문 횟수·공감 해금은 변경하지 않는다.
- 실제 완료와 실제 두 선택만 기존 MemoryState GlobalTags에 기록한다. 새 저장 필드는 없으며 SaveVersion16 유지.
- 기술 ID: TAG_FLOW_CHIEF_ONBOARDING_REQUIRED / TAG_FLOW_CHIEF_ONBOARDING_COMPLETED / TAG_FLOW_CHIEF_ONBOARDING_FIRST_1~3 / TAG_FLOW_CHIEF_ONBOARDING_SECOND_1~3. 기존 작성 라벨을 Runtime ID로 재사용하지 않는다.
- 필요 상태가 없는 기존 회차 저장은 그대로 이어간다. 온보딩 완료 이력을 소급 생성하지 않는다. 독립 기존 생활 테스트의 기본값은 온보딩 비활성.
- 완료 전 중단하면 저장된 생활 시작 상태에서 촌장 대화를 처음부터 진행한다. 완료 후 재개하면 일반 메뉴 개방이 유지된다. 대화 줄 위치 재개는 이번 구현 범위가 아니다.
- 상위 메뉴 개방은 하위 카드의 책/관계/실제 방문 조건을 면제하지 않는다. 미연결 일하기 등은 반투명 비활성 버튼으로 남긴다.

## 기존 테스트 UI 재사용

- 첫 촌장 방문도 기존 생활 화면의 배경·날짜·기력·피로·Gold 표시, 활동 종류 카드, 장소 카드와 대화 패널 스타일을 사용한다.
- 미개방 상위 버튼과 하위 카드는 알파를 낮추고 실제 클릭을 차단한다. 상위 카드의 `준비 중` 문구를 제거했다.
- 첫 화면은 방문 !만 활성화되고 방문 가능 수는 1로 표시한다. 장소 화면에는 촌장만 활성화되고 다른 NPC는 흐리게 남는다.
- 촌장 대화 완료 뒤에는 실제 사용 가능한 카드가 있는 Mode를 활성화한다. 조건 미충족·미연결 Mode는 비활성으로 유지한다.
- 본 변경은 기존 IMGUI 테스트 UI를 재사용한다. UI 오브젝트를 Canvas 하이어라키에 개별 생성하는 변경은 포함하지 않는다.

## 검증

UI 재사용 후 최신 검증: 실제 Unity Play 9경로·644검사 PASS. 첫 방문 이외 7 Mode 차단, 완료 후 사용 가능한 Mode 활성화, 미연결 4 Mode의 API 선택 차단을 추가 확인했다. 새 GameView 캡처에서 방문 !의 숫자가 1이고 다른 버튼이 흐리게 표시되는 것을 확인했다. 본 프로젝트와 격리 프로젝트의 수정 C# 3개 SHA가 일치한다. 최신 로그: Tools/chief-shared-ui-verified.log.

ChiefOnboardingPlayAudit: 격리 Unity 실제 Play에서 9선택 경로, 잘못된 호출 차단, 완료 전/후 디스크 복원, 비용·관계·일반 대화 효과 없음, 반복 완료 차단을 검사한다.
실행 결과는 Tools/chief-onboarding-validation.json을 확인한다. 소스/원문 생성만으로 Play PASS를 주장하지 않는다.

최종: 실제 Unity Play 9경로·527검사 PASS. 완료 전/후 디스크 복원과 비용·관계·일반대화 무변경, 촌장 NPC 미디어 소유자/생활 복귀 확인. GameView 초기 화면 캡처에서 방문 !만 활성화된 표시를 직접 확인했다. 수정 Runtime/JSON/씬의 본 프로젝트와 격리 프로젝트 SHA 일치. 원래 Domain Reload 비활성 검증 환경의 Play 진입 정체는 격리 프로젝트에서 Domain Reload 활성 및 PlayerLoop 요청으로 해소했다. 본 프로젝트 EditorSettings는 변경하지 않았다.
