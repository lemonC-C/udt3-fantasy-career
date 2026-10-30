# 회복 친밀 토스트 bridge — 독립 소스 검토

2026-10-21. 생산3파일과 `before/recovery_affinity`의 수정 전 원문·diff를 읽었다. 생산/clone 편집, Editor 실행, UI/IPC 명령, 실제 저장 경로 접근은 하지 않았다. **이 문서는 실행 PASS 또는 Unity 컴파일 완료 보고가 아니다.**

검토 중 공개 `AdvanceAfterCombat`의 저장 실패 차단 누락을 root에 보고했다. root가 `IsSaveBlocked` 첫 조건을 추가했고, 최종 원문에서 반영을 확인했다. 현재 검토한 변경 범위에서 추가 확정 차단 결함은 발견하지 못했다. 실제 클릭·5초·재시작은 실행 담당의 별도 증거가 필요하다.

## 1. 검토한 최종 파일

| 파일 / Assets/_UDT3/Scripts 기준 | SHA256 |
|---|---|
| UI/DemoCombatFlow.cs | `4d0bb4ab77dca6f650b3593ec69a1dbf25293f32cfe314934557a1620b30aea0` |
| Debug/HalfMonthPlanPlayTest.Combat.cs | `8564f475bc5352f471b978ff18051a4a55d8839091b32f31f039d1f8f0128ebc` |
| Debug/HalfMonthPlanPlayTest.TrustQuests.cs | `38c11cc5f72f659e12dde8e27c8a17dfb4825b218b2a6629fac212a27fc34795` |

Combat partial 최초 bridge 해시는 `15375d4dce37e29fa55fc5be90a959aaac8b77c3c90ca7bae823225356db097e`였고, 위 최종 해시는 저장 실패 첫 조건을 추가한 뒤의 것이다. 최종 검수 clone도 이 최종 해시를 사용해야 한다.

## 2. 타입·컴파일 연결의 정적 확인

- bridge는 기존 `HalfMonthPlanPlayTest`의 동일 `sealed partial` 안에 있다. `EnsureStyles`, `TickAffinityToast`, `DrawAffinityToast`, `pendingUiAction`, `BaseViewMatrix`, `viewWidth/Height/Scale/Origin`, `BeginChiefGuideFrame`, `buttonVisuals`는 실제 기존 private 멤버다. 새 타입을 추정해 호출하지 않는다.
- `AffinityGainReceipt`/`CombatFlowPhase`는 `UDT3.State`, `LifeLandscapeViewport`/`LifeMenuView`/`FlowScreenFade`는 `UDT3.UI`이며 기존 프로젝트에 있다. 추가한 `using System`·`using UnityEngine`은 Action/GUI/Event/Rect/Vector2의 실제 의존성과 맞는다.
- `RunCombatState.BlueprintId/SourceHalfMonth/Phase/FamiliarityGranted`, `TrustQuests.AffinityGains/NextPendingAffinityGain`, `AffinityGainReceipt.SourceOccurrenceId/ActualDelta/FeedbackAcknowledged`는 현재 실제 공개 속성이다.
- 새 지속 필드·Save23 스키마·phase·친밀 지급 API는 추가하지 않았다. 이번 변경은 기존 원장 조회와 표시·ACK·기존 달력 진입의 대기 조건이다.
- **Unity/C# 컴파일러는 이 검토에서 실행하지 않았다.** 타입·접근 범위·메서드 연결이 소스상 일치한다는 판단과 실제 컴파일 통과는 구분한다.

## 3. owner·renderer·표시

`DemoCombatFlow.Update:74–84`는 기존대로 생활 owner를 disabled 상태로 두되, AdvanceCalendar에 미ACK 회복 영수증이 있으면 `TickCombatRecoveryAffinityToast`만 호출하고 반환한다. 생활 Update 전체나 가이드/활동 진행을 다시 켜지 않는다.

`DemoCombatFlow.OnGUI:273`의 기존 `sceneUi.Begin(this,...)`가 활성 DemoFlow를 renderer owner로 유지한다. `DrawCombatRecoveryAffinityToast`는 중첩 Begin을 열지 않는다. 따라서 `SceneUiRenderer.LateUpdate`의 disabled-owner 그룹 숨김 경로에 생활 컴포넌트를 잘못 연결하지 않는다.

`Combat.cs:38–63`은 disabled 생활 OnGUI가 담당하지 못하는 Layout 큐 실행, 실제 `EnsureStyles`, 기존 `LifeLandscapeViewport.Resolve`, 동일 BaseViewMatrix, 기존 DrawAffinityToast만 수행한다. GUI matrix/color/enabled는 finally로 복원한다. 다른 생활 결과창·홈·대사·가이드 전체를 그리지 않는다.

`DemoCombatFlow.Draw:290–311`은 이 대기 동안 기존 여관 배경을 사용하고 회복 대화의 .7 dim을 제외한다. 초상화·마르다 대사·빈 AdvanceCalendar 팝업·다음·엔딩 fade를 추가로 그리기 전에 반환한다. `ContentOpacity=1`을 외부 renderer scope의 End까지 유지해 비활성 생활 화면의 이전 레이어 opacity가 공통 토스트를 숨기지 않게 한다.

토스트 자체는 수정하지 않았다. `TrustQuests.cs:603–642`의 기존620×60·20pt·중앙정렬·닫기 버튼 없음·투명 전체 클릭 shield를 그대로 사용한다. 첫 Repaint부터 페이드가 시작되고, 페이드가 끝난 Repaint에서5초 시작점을 기록한다. 실제 UI가 그려지지 않았는데 대기시간만 소비시키는 새 코드가 없다. 실제 화면·레이어·해상도 결과는 후속 실행 검수 대상이다.

## 4. FIFO와 ACK 범위

달력 gate는 `COMBAT_RECOVERY:<BlueprintId>:<SourceHalfMonth>`의 positive 미ACK 영수증에만 걸린다(`Combat.cs:11–24`). AdvanceCalendar·FamiliarityGranted·현재 반달 일치가 함께 필요하다. ActualDelta0이면 친밀이 오른 것처럼 알림을 새로 만들지 않는다.

실제 표시는 기존 `NextPendingAffinityGain` FIFO를 사용한다. 회복 영수증 앞에 미ACK 친밀 공지가 남아 있다면 하나씩 표시·개별 ACK하고, 회복 영수증까지 ACK되면 gate가 끝난다. 회복 영수증을 앞당겨 기존 receiptId 일치 검사를 우회하지 않는다. bridge는 `DrawTrustNotices` 전체를 호출하지 않으므로 의뢰 도착·완료 공지를 열거나 자동 ACK하지 않는다.

`ShouldPresentTrustNotice`/`CanPresentAffinityToast`의 OR는 disabled owner·해당 회복 영수증·AdvanceCalendar라는 좁은 문맥에만 열린다. 일반 생활 문맥의 `TrustNoticeBoundary`, `CanPresentGuide`, `IsScreenTransitioning` 조건은 유지한다. 외부 문맥에서는 생활의 멈춘 local 연출 타이머를 적용하지 않지만 저장/Core/탐방/미완료 일반대화/실제 메뉴/global fade 차단을 유지한다. 새 OR 사이의 순환 참조는 없다.

`QueueAffinityToastDismiss`는 기존 receiptId 일치·표시 완료·중복 queue 거절을 그대로 유지한다. ACK 직전 외부 회복 문맥을 지역변수로 보존하고, 저장 성공 뒤 그 문맥에서는 `ResumeAfterTrustNotices`를 부르지 않는다. 일반 방문·의뢰의 callback 동작은 그대로이며, 회복 달력 전진 권한은 DemoFlow→AdvanceAfterCombat에 남긴다.

## 5. 저장 실패·재개·중복

| 경계 | 소스 흐름 |
|---|---|
| 마르다 대사 완료 | 기존 CompleteRecovery가 고유 source의 +1/flag/AdvanceCalendar를 같은 생활 체크포인트에 저장한다. bridge는 친밀 지급을 다시 호출하지 않는다. |
| 미ACK 공지 표시 중 | DemoFlow의 AdvanceCalendar 분기가 반환하므로 달력0회. 공개 AdvanceAfterCombat도 pending guard로 거절한다. |
| ACK 성공 | 기존 TryAcknowledgeAffinity→SaveLifeProgress. ACK 저장 성공 다음 Update에만 기존 달력 전진이 호출된다. |
| ACK 메모리 변경 후 저장 실패 | NextPending에서 사라져도 saveBlocked가 먼저 차단한다. root가 추가한 공개API `IsSaveBlocked` 첫 조건도 직접 호출의 달력 변경을 거절한다. 기존 DemoFlow 저장 재시도 UI가 우선이다. |
| ACK 저장 실패 후 재시도 | 같은 메모리의 ACK를 재저장할 뿐 +1을 다시 계산하지 않는다. 성공 전 종료/달력 전진은 차단된다. |
| ACK 저장 전 프로세스 종료 | 마지막 유효 저장의 AdvanceCalendar+미ACK 영수증이면 토스트를 다시 표시한다. 기존 +1 영수증/FamiliarityGranted를 복원하므로 중복 친밀을 지급하지 않는다. |
| ACK 저장 뒤·달력 저장 전 종료 | 회복 receipt가 ACK된 AdvanceCalendar를 복원하면 기존 달력을 한 번 전진한다. |
| 달력 전진 완료 | 기존 source반달+1 검사와 EndingNarration 저장을 유지한다. 다음 Update에 phase 진입 시계가 새로 동기화된다. |

초기 patch에서 공개API는 pending만 검사했다. ACK 저장 실패로 메모리 ACK가 true인 경우에는 직접 호출이 pending guard를 지나갈 수 있었다. DemoFlow의 실제 호출은 기존 saveBlocked 선행 검사로 보호되었지만 공개 API 경계는 부족했다. root가 이를 채택해 `Combat.cs:70`에 `IsSaveBlocked`를 추가했고 최종 해시에서 확인했다. 이 지적을 실제 UI에서 재현한 버그라고 주장하지 않는다.

저장 실패 주입·프로세스 재시작은 이 리뷰에서 실행하지 않았다. 위 표는 현재 제어 흐름과 저장 단위에 대한 소스 검토다.

## 6. 7턴 직접 엔딩과 기존 경로

- `FinishBattle:209–216`의7턴 우선 `BeginDirectDemoEnding`은 변경하지 않았다. 이 경로는 AdvanceCalendar가 아니라 EndingNarration으로 가므로 bridge gate에 걸리지 않는다.
- 정상 입력·상대 행동/축·카드 소비·피해·결정 원장·전투 정의·보상·음악·원고·Save23은 변경하지 않았다.
- 일반 친밀 토스트의 Draw/Tick은 동일하며, 외부 문맥이 아닐 때는 기존 `ResumeAfterTrustNotices`도 그대로 실행된다.
- 이미 수정 전 상태에서 반달6/Completed로 넘어간 미ACK 영수증을 소급 처리하는 patch가 아니다. 재검수는 마르다 대사 완료 전의 genuine153 저장을 별도 복제해 재생하고, 그 사실을 명시해야 한다.

## 7. 남은 실제 증거

genuine153 회복 대사 전 상태에서 마지막 대사 완료→마르다4→5/회복 영수증1개/반달5 유지→공통 토스트 렌더→어디든 클릭 또는 표시 완료 뒤5초 ACK→반달6→엔딩을 확인해야 한다. 미ACK 상태의 재시작에서도 친밀1회·토스트 재표시·ACK 후 달력1회를 확인한다. 이 문서를 그 실행 결과로 대체하지 않는다.

수정 전 실제4표본의 독립 재생은 `root_A_KO_recovery_before_bridge_001.json`에 있다. 6결정·여유14→0·마르다4→5·반달5→6·회복receipt1개/미ACK는 관측됐으나, 그 자료는 새 bridge의 통과 증거가 아니다.
