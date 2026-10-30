# 첫 자유 홈의 기억카드 가이드·씬 BGM 퇴장 보완 — 2026-10-16

구현 및 격리 Unity6000.6.0f1 Play 검증 완료. SaveVersion20 유지. W7 HOLD/W0–W6완료7/13≈54% 대단계 기준 유지.

## 기억카드

날짜 조건(HalfMonthOffset2)을 제거했다. 기존 필수 가이드가 끝난 후 홈으로 돌아오는 첫 진입에서 시작한다. ShowScreen(Home)에 진입 검사를 연결하되 초기/이전 저장 복원 중에는 기존 스케줄 가이드를 먼저 복원한 뒤 새 가이드 여부를 판단한다. 가이드 중간 홈이나 달력에 있는 동안에는 시작하지 않는다.

동일한 팝업/메뉴/보관함/저장 Spotlight와 저장 성공 완료 규칙을 유지했다. 기존 APRIL 이름의5개 Stable String UI 태그는 저장 호환을 위해 그대로 사용한다. 완료한 이전4월 가이드도 다시 실행하지 않는다. 날짜나 보상/원고/카드를 새로 만들지 않았다. 진행 중 원고와 결과/confirmed plan 저장이 있어도 미완료 카드 가이드의 기존 단계 복원을 우선할 수 있도록 초기화 마지막에도 복원한다.

## BGM

이미 SceneFlowDirector.Route.musicFadeOut이 세 목적지에1초로 연결되어 있고 Custom Inspector의 ‘현재 음악 페이드 아웃 · 초’에서 조절할 수 있다. 01_Title→Life,02_CharacterCreation→Prologue,03_Prologue→Life의 경로 값은 유지했다. OWNER-GUIDE.md에 정확한 편집 순서를 제공한다.

기존 FlowSceneController는 시각 전환 완료 콜백에서 음악 아웃을 시작하고 즉시 Load하여 다음 씬의 PrepareSceneMusic가 이전 음악을 중단할 수 있었다. 이제 SceneFlowDirector.Exit가 시각 퇴장과 함께 BeginSceneTransition을 실행하고 음악 아웃 종료 후 완료 콜백을 호출한다. FlowSceneController의 중복 시작은 제거했다. 음악이 화면보다 길 때는 전환/입력 차단을 유지하며 남은 시간을 기다린다. 정상 완료 직전 IsBusy를 해제하여 씬 unload가 정상 handoff 커튼을 취소하지 않도록 했다.

keepBackgroundAndMusic인 타이틀↔캐릭터 이동은 음악 아웃 없이 기존 유지 흐름을 따른다. 음악 시작/교체 cue와 원고의 페이드 설정은 이 퇴장 설정과 별개다.

## 검증

PASS | Checks:3855 | MarchFirstHome | CalendarNoTrigger | AprilFirstHome | Popup5Seconds | HomeLock | NativeCardLock | Selection | SaveOnly | DiskResumeAllStages | SaveFailureRollback | CompletionUnlock | NoReplay | ExistingEquipped | NormalDeckRegression | BgmExit1Second | CustomBgmDuration | LongFadeWait | ZeroFade | SeamlessMusicPreserved

3월 첫 자유 홈 진입/달력에서 미발생/4월 기존 가이드 없는 홈 진입, 팝업5초/수동 닫기, Native 저장만 허용, 단계별 저장 복원, 의도적 저장 실패 rollback/원본 보존/복구, 완료 후 자유 조작·미반복·이미 장착 카드 유지 PASS.

실제 FlowSession AudioSource의 BGM 아웃1/.25/1.4/0초와 볼륨 보간·단조 감소, 시각 단계보다 긴 fade의 완료 전 콜백 차단/IsBusy·raycast 입력막 유지, keep 경로의 동일 볼륨 유지 PASS. BGM 테스트는 실제 컴포넌트의 목적지 콜백까지 실행하고 실제 세 목적지 씬 파일의 설정 연결도 확인했다. 전체 부트/타이틀/프롤로그/데모를 이번에 새로 완주한 검증이나 실제 음원의 청감 평가는 아니다. 검사 수에는 프레임별 반복 보호 조건이 포함된다.

최종 로그 unity-audit-complete.log에는 의도한 저장 실패1건이 포함된다. C# 오류/예상 밖 예외 없음. 회사명 UDT3_PrologueAudit의 격리 임시 저장만 사용했다. 실제Owner세이브는 사용하지 않았다.

변경 전5소스는 before, 최종 소스/검수본 SHA256 일치와 기존3경로 음악 값은 INTEGRITY.json, 최종 검수 소스는 HomeMemoryGuideAudit.cs.txt, 결과와 단계 화면은 같은 폴더에 보존했다.

Owner는 가이드를 마친 뒤 달력 뒤로가기로 기억카드를 확인하고, 각 씬 전환 편집기의 음악 퇴장 시간을 바꿔 청감을 확인한다.
