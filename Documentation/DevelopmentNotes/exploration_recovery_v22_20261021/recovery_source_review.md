# v22 탐방 기절 회복 대화 연결 — 읽기 검토

검토: 2026-10-21. 생산·clone 수정, Editor 조작, 사용자/QA 저장 접근 없이 현재 소스를 읽었다. 작업·Unity 경로의 상위 AGENTS.md 파일은 이번 조회에서 발견되지 않았으며 대화에 주어진 AGENTS 지침을 따른다. 현재 사용자 증상을 UI에서 직접 재현한 보고가 아니라, 이를 설명하는 확정된 소스 연결 누락의 분석이다.

## 1. 원인

`HalfMonthPlanPlayTest.TrustQuests.cs:420`의 FinishExplorationActivity는 부분 탐방XP를 정산하고 MarkSettled한 뒤, LastOutcome==Faint이면 곧바로 다음 계획으로 이동하여 홈을 띄운다(425~441). 마르다 대사, 회복 페이지, 친밀+1 호출은 없다. 탐방 전투 끝은 `ExplorationSlotSession.cs:253~262`에서 탐방 상태를 Finished/Faint로 만들 뿐 별도 C01 회복 플로를 시작하지 않는다.

기존 마르다 원고는 `Resources/Combat/DemoFlow.json`에 남아 있다.

- 기절 안내: “기절 후 마을 사람에 의해 구조되어 여관에서 깨어났다.”
- 화자: NPC_INNKEEPER / 마르다
- 현 저장 원고: “깼구나. 마을 사람들이 데려다줬어. 더 돌아다니지 말고 푹 쉬어.”

따라서 원고 손실이나 글자 레이어 문제가 아니다. 탐방 귀환에 이 원고를 표시하는 상태·뷰 연결이 빠져 있다. 새 대사 작성은 필요하지 않다.

## 2. C01의 이미 구현된 계약

1. `RunCombatState.BeginAftermath:88~92`: 완료 전투가 Faint면 FaintNotice로 간다.
2. `DismissNotice:94~99`: 기절 안내 뒤 RecoveryDialogue로 간다.
3. `DemoCombatFlow.ContinuePresentation`: 타자가 끝나고 입력을 받으면 AdvanceRecoveryPage, 마지막 줄 뒤 CompleteRecovery를 호출하고 COMBAT_AFTERMATH를 저장한다.
4. `RunCombatState.CompleteRecovery(run...):111~122`: 동일 RunCombatState의 소유권을 확인하고, `COMBAT_RECOVERY:<blueprintId>:<sourceHalfMonth>` 근거로 마르다 친밀+1을 한 번 기록한다. FamiliarityGranted와 AdvanceCalendar 전환을 같은 회복 체크포인트에 남긴다.
5. `HalfMonthPlanPlayTest.Combat.cs:11~25`: 이번 회복 영수증이 미ACK인 동안 달력 전진을 막는다. 이전 미확인 친밀 영수증은 공통 FIFO 순서로 표시한다. 의뢰 도착/완료 공지를 회복의 대체 ACK로 소모하지 않는다.
6. `DemoCombatFlow.Update/Draw`: 생활 컴포넌트가 disabled인 동안 Tick/Draw bridge로 같은 공통 토스트를 그린다. 저장 실패 시 재시도 UI가 우선이며 진행을 막는다.
7. `AdvanceAfterCombat:67~82`: 회복 친밀 ACK가 끝난 뒤 남은 활동을 건너뛰고 반달을 한 번 전진한다. 이후 C01은 데모 종료로 연결한다.

회복 대화 마지막 줄과 친밀도 원장, 토스트 ACK, 달력 전진은 각각 다른 경계다. ‘대사가 나왔다’만 확인해 나머지까지 완료했다고 판단하면 안 된다.

## 3. 권장 최소 통합 지점

`FinishExplorationActivity`의 기절 분기에서 즉시 정산/달력 전진을 하지 않고, 탐방 소유자의 저장 가능한 회복 단계를 먼저 연다. 권장 순서는 다음과 같다.

탐방 Finished/Faint → 구조·여관 안내 → 마르다1줄 → 마르다 친밀+1 영수증 → 기존 공통 친밀 토스트 표시/ACK → 기존 부분XP 정산·MarkSettled → 남은 활동 건너뛰기·다음 반달 홈.

- 원고·여관 배경·마르다 초상화는 기존 DemoFlow 리소스/FlowNpcActor/NpcPresentationMedia에서 읽는다. C01의 문구나 엔딩은 바꾸지 않는다.
- 회복 단계와 대사 페이지는 탐방의 halfMonthOffset/slotIndex에 소유권이 묶인 지속 상태로 남긴다. 새 일반 방문 활동이나 예정되지 않은 별도 시간/Gold/XP를 만들 필요는 없다.
- 기존 FinishExplorationActivity의 XP 정산·MarkSettled·TryInterruptAndStartNextPlan은 회복이 끝난 후 한 번만 실행한다. 이 지점까지 탐방을 IsExplorationUnsettled로 유지하면 다른 메뉴/다른 활동이 먼저 실행되는 것을 막을 수 있다.
- 공통 토스트에는 탐방 회복에 한정한 허용 경로가 필요하다. 현 TrustNoticeBoundary는 IsExplorationUnsettled일 때 false이므로 친밀+1만 호출하면 토스트가 숨는다(`TrustQuests.cs:51~60`). 이미 C01을 위해 좁힌 CanPresentCombatRecoveryAffinity처럼, 이번 탐방 회복 영수증이 존재하는 단계에서만 원래 토스트를 허용한다. 전역 탐방 가드나 모든 전투 가드를 해제하지 않는다.
- 공통 토스트의 620×60, 20pt, 닫기 없음, 어디든 클릭 또는 실제 표시 완료 후5초, receipt ACK·저장 실패 차단을 그대로 재사용한다(`TrustQuests.cs:561~642`). 회복에 관계없는 의뢰 공지는 달력 전진의 대체 조건으로 쓰지 않는다.
- 새 회복 뷰는 생활 소유자 안에서 전담하고, C01 DemoCombatFlow의 시작/엔딩 로직을 탐방용으로 호출하지 않는다. 공통 표시 코드를 추출하더라도 전투·생활 정산 권한은 각각 기존 소유자가 유지한다.

## 4. 저장·중복 방지 주의

**RunCombatState를 탐방 기절 용도로 억지 생성하면 안 된다.** CompleteRecovery(run...)는 ReferenceEquals(run.CombatProgress,this)를 요구하고, DemoCombatFlow는 해당 상태가 생기면 생활을 disable한 뒤 데모 종료까지 소유한다. 기존 C01 전투 체크포인트를 덮거나 탐방에서 데모가 종료되는 충돌 위험이 있다. 외부 탐방 세션을 C01과 다른 소유자로 구분한 기존 adapter 계약도 보존해야 한다.

**Action/delegate만으로 회복을 기다리면 재시작에 유실된다.** DeferAfterTrustNotices/afterTrustNotices는 화면 실행 중 연결용이다. 새 회복 단계를 이것만으로 표현하지 말고 탐방 저장 상태를 기준으로 재바인딩해야 한다.

권장 회복 친밀 근거는 회차 내 반달+슬롯으로 안정적으로 식별되는 별도 occurrence다(예: `EXPLORATION_RECOVERY:<half>:<slot>`; 이는 제안이며 생산 ID를 채택하지 않았다). 한 탐방이 기절하면 그 탐방은 끝나므로 조우마다 보상을 주는 키로 만들지 않는다. TrustQuestService.TryRecordUnscheduledAffinity/ApplyAffinity는 동일 NPC+source를 다시 호출하면 같은 영수증을 돌려주므로 이를 재사용한다(168~188). 회복 대사 완료와 영수증 생성, 단계 전환을 하나의 저장 체크포인트로 확정한다.

친밀100이면 ActualDelta=0이다. 이 경우 친밀 상승 토스트를 기다리며 영구 정지하지 않아야 한다. 이번 영수증의 ActualDelta>0 && !FeedbackAcknowledged인 경우만 회복 토스트 대기를 요구한다. 다른 pending 친밀 영수증은 FIFO 순서를 유지하되, 이번 회복 영수증이 ACK되면 더 뒤에 생긴 다른 공지까지 모두 소모하도록 범위를 확대하지 않는다.

Save23의 기존 schema1/2/3 탐방 원문은 신규 회복 필드가 없다. 새로운 탐방 회복 상태를 추가하면 구 payload는 허용된 기본값/명시 이관 규칙으로 읽고, 신규 회복 상태에는 필수 필드와 단계/페이지/원장 정합성을 엄격히 검사해야 한다. 새 필드를 모든 옛 payload에 무조건 요구하면 genuine20/21/22 및 v18~v21 탐방 재개를 깨뜨린다(`ExplorationSaveEnvelope.cs:6~29`). 외부 SaveVersion을 바꿀지 탐방 내부 스키마를 확장할지는 root 구현 계약으로 정하고, 이 문서에서는 임의 확정하지 않았다.

아직 Finished/Faint이고 미정산인 기존 저장은 회복으로 들어갈 수 있는 최소 호환 대상이다. 이미 Settled이고 다음 반달로 넘어간 과거 탐방에 대사/친밀을 소급 재생하면 안 된다. 기존 보관품·부분XP·확정 영수증·Current/Legacy 프로필·전투 정의·RNG·카드 사용 원장을 보존한다.

저장 실패 시 회복 입력·친밀 ACK·최종 정산·달력 전진을 모두 막고 기존 재시도를 사용한다. 메모리 상태가 진전되었더라도 성공 저장 전에는 다음 화면을 공개하지 않아야 한다.

## 5. 최소 대표 검수

| 경계 | 실제 확인할 것 |
|---|---|
| 새 탐방 전투에서 기절 | 여관 안내→마르다 초상/현재원고1줄, 홈으로 즉시 건너뛰지 않음 |
| 반올림 입장여유0으로 직접 기절 | 7턴 세션이 없어도 같은 회복을 표시 |
| 안내/마르다 대사 도중 재시작 | 같은 회복 단계·페이지 복원, 원고/친밀/XP 중복0 |
| 마지막 대사 이후 토스트 전 재시작 | 마르다 친밀 정확히+1, 동일 영수증, 공통 토스트 표시 |
| 토스트 표시/ACK 후 재시작 | 미ACK이면 재표시, ACK면 중복표시·친밀증가 없이 다음 반달 |
| 최종 정산/달력 전진 후 재시작 | 부분XP1회, 물품 보존, 남은 활동 미실행, 반달+1 한 번 |
| 친밀100·기존 pending 토스트·저장 실패 | 0증가 대기정지 없음, FIFO·기존620×60·저장 재시도 우선 |
| C01 조기 기절·7턴 직접 엔딩 회귀 | 기존 대사/친밀 bridge/데모 종료 경로가 탐방 연결에 영향받지 않음 |

현재 이 표는 검수 제안이며 이번 작업에서 실행·통과하지 않았다. 생산 수정0.

## 6. root 최소안 추가 검토

root는 새 직렬화 필드나 SaveVersion 변경 없이 기존 ExplorationPhase enum 뒤에 RecoveryNotice/RecoveryDialogue/RecoveryAffinity를 추가하고, 회복 중에는 XP정산 완료라는 의미의 IsSettled=true와 IsRecoveryPending를 분리하는 최소안을 제시했다. 기존 마르다 배열은 같은 화자의 한 발화로 합쳐 표시하므로 별도 페이지 필드는 필요하지 않다. 현재 승인 원고가1줄인 범위에서는 이 방법이 더 작다. 앞 절의 ‘페이지필드’는 필수 요구가 아니라 여러 페이지 회복을 위한 제안이었으며 이 최소안으로 대체할 수 있다.

이 경우 반드시 보완해야 할 실제 상태 기반 경계는 다음과 같다.

- ExplorationSlotSession.Begin은 이전 탐방의 IsSettled만 검사한다. XP정산 뒤 회복 중인 슬롯보다 큰 다음 슬롯을 시작하면 기존 조건으로는 통과할 수 있으므로 IsRecoveryPending를 직접 거절해야 한다. 화면 가드만으로 공개 API를 보호할 수 없다.
- TrustQuestService.CanHandOver도 실제 탐방이 !IsSettled인지만 검사한다. caller가 context.RecoveryPending=false로 주었더라도 실제 ExplorationProgress.IsRecoveryPending면 인계를 거절해야 한다.
- IsFinished는 회복을 포함하는 IsSettled와 일치해야 한다. 저장 전투 정의가 없는 입장여유0 직접기절은 기존 검증에서 IsFinished && Faint를 요구하므로 회복enum을 추가하며 이 조건을 깨면 안 된다.
- 같은 반달/XP영수증/LastOutcomeFaint/margin0, Notice·Dialogue에서는회복친밀영수증없음, Affinity에서는정확한NPC+source영수증있음이라는 제안은 정합적이다. 친밀100의ActualDelta0은 대기 없이 마쳐야 한다.
- source 제안은 `EXPLORATION_RECOVERY:<runId>:<half>:<slot>`이며 친밀 증가는+1이다. root가 채택한 source 형식을 기준으로 원장과 검증을 일치시키면 된다. 이 문서에서 생산 구현은 하지 않았다.
