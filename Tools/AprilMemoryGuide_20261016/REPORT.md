# 4월 전반 기억카드 가이드 — 2026-10-16

상태: 구현/격리 Unity6000.6.0f1 Play 자동 검증 완료. Owner 실제 본편 최종 Play 대기. W7 HOLD, W0–W6완료7/13≈54% 대단계 기준 유지. SaveVersion20 유지.

## 동선

1225년4월전반(HalfMonthOffset2), 기존 새 게임 온보딩 가이드 시작 기록이 있으며 이전 가이드가 끝났고 아직 계획을 실행하지 않은 홈에서 보유 카드가 있으면 시작한다. 이후 달/이미 실행 중인 계획/보유 카드 없는 과거 테스트 상태를 강제로 되돌리지 않는다.

1. 홈 중앙 한줄 팝업: 기억카드를 확인해보세요. 닫기 버튼 없음, 어디든 클릭 또는5초 뒤 닫힘.
2. 기억카드 메뉴만 활성화·노란 맥동 강조, 나머지 어둡게/선택 금지.
3. 메뉴 안에서는 오른쪽 보관함의 실제 카드만 활성화·강조. 빈 슬롯·장착 슬롯·뒤로가기·저장·일반 메뉴는 금지.
4. 선택 즉시 기존 왼쪽 장착 슬롯과 오른쪽 보관함 등록카드 표시 반영. 이미 장착했다면 해제하지 않고 확인만 한다.
5. 카드 입력을 잠그고 하단 저장만 활성화·강조. 저장 성공이 완료 조건이다. 저장 후 기존 저장 팝업을 표시하고 모든 일반 입력을 복구한다.

기존 승인된 왼쪽8장착/오른쪽보관함 배치는 유지했다. 카드 추가지급이나 보상은 없다. 가이드 후에는 기존0~8장 자유편성 규칙을 유지하므로 해제도 가능하다.

## 저장과 UI

기존 MemoryState의 UI 글로벌 태그5개로 시작/팝업확인/메뉴진입/선택/완료를 저장한다. RunState 구조는 바꾸지 않았다.

- TAG_UI_APRIL_MEMORY_GUIDE_STARTED
- TAG_UI_APRIL_MEMORY_GUIDE_ACKNOWLEDGED
- TAG_UI_APRIL_MEMORY_GUIDE_MENU_OPENED
- TAG_UI_APRIL_MEMORY_GUIDE_CARD_SELECTED
- TAG_UI_APRIL_MEMORY_GUIDE_COMPLETED

미확인 팝업, 팝업을 닫고 아직 홈, 카드 선택 전, 저장 전 상태를 각각 이어간다. 완료 저장은 다시 실행하지 않는다. 저장 실패 때 완료 태그를 되돌리고 기존 저장 실패 화면·재시도를 따른다. 카드 선택 자체는 기존 자동 체크포인트를 유지하되 명시 저장 전에는 가이드 완료로 취급하지 않는다.

홈은 기존 ChiefGuide 버튼 제한·70%dim·노란 맥동을 재사용한다. 카드 영역은 기존 MemoryDeckView의 별도 Canvas 때문에 상위 Spotlight Canvas를 추가하여 카드·하단버튼을 함께 dim한다. 허용 영역만 뚫고 나머지는 실제 입력을 가로막는다. 보관함/장착 버튼의 interactable과 API 검사도 함께 적용한다. 기존 설정 메뉴도 IsChiefGuideInputLocked를 따라 비활성화된다.

## 검증

PASS | Checks:2273 | MarchNoGuide | AprilStart | Popup5Seconds | HomeLock | NativeCardLock | Selection | SaveOnly | DiskResumeAllStages | SaveFailureRollback | CompletionUnlock | NoReplay | ExistingEquipped | NormalDeckRegression

격리 회사명 UDT3_PrologueAudit / PrologueSegmentsAudit 저장만 사용했다. 두 반달을 실제 Progression의 휴식4회씩 완료·정산·날짜이동으로 진행하여3월 미발생/4월 시작을 확인했다. 본편Owner 저장은 읽거나 수정하지 않았다.

팝업5초 종료/수동닫기/홈 제한/보관함 카드만 활성화/카드 선택·장착/네이티브 footer 저장만 활성화/재선택과뒤로가기 차단/각 단계 Disk Save 재로드/의도적 파일잠금 저장실패의 완료태그 rollback 및 원본 파일 보존/재시도/정상완료/완료후 해제·스케줄/재실행시 미반복/이미 장착된 카드 유지 PASS. 검사 수에는 프레임별 반복 조건이 포함된다.

최종 로그 unity-audit-native.log에는 파일잠금으로 의도한 Disk Save 실패1건이 포함된다. 이 오류는 복구 검증용 예상 오류이며 C#컴파일 오류나 예상 밖 런타임 예외는 없다. 초기 실행에서 예상 저장 실패를 전체 오류로 취급하던 테스트 판정을 수정한 기록도 보존한다.

01-popup.png,02-home-highlight.png,03-card-highlight.png,04-save-highlight.png를 확인했다. 테스트는 기본 FlowStart를 끈 채 실제 생활 템플릿/UI를 사용하므로 본편 배경 주입은 생략한 격리 화면이다. 본편의 기존 배경/대사/카드 이미지/씬 설정을 바꾸지 않았다. 모든 Core/C01을 새로 완주한 검증은 아니다.

변경 전5파일은 before, 최종 검수 소스는 AprilMemoryGuideAudit.cs.txt, 본편/격리5소스 SHA256 일치는 INTEGRITY.json에 보존한다.

## Owner 최종 Play

새 게임 또는4월전반 시작 전 저장에서3월후반을 마친다. 팝업→기억카드 메뉴→오른쪽 카드→저장 순서와 그 외 입력 차단을 확인한다. 과거4월후반 이후 저장을 강제로4월로 되돌리지는 않는다.
