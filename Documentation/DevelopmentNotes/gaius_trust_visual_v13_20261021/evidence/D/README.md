# 첫 가이드 타이머 D 전용 초기 fixture

D는 **온보딩 완료 직후의 친밀 알림과 첫 가이드 타이머를 분리 검증하는 초기 시험 상태**다. 자연 온보딩 완주나 새 게임 성장의 증거가 아니다. 그 앞의 실제 온보딩·같은 저장 Resume 경로는 C 결과로 별도 보고한다. 기존 C에서 이미 저장된 첫 가이드 ACK는 지우지 않는다.

소스는 `staging/TrustQuestOnboardingVisualControlD.cs`에만 준비했다. 이 작성 작업에서는 원본·clone·C 저장을 수정하거나 Unity를 실행하지 않았다. root가 소유 Editor 종료와 clone 잠금 해제를 확인한 뒤 신규 소스를 `D:/Temp/UDT3TrustQuestAudit_20261020/Assets/_UDT3/Scripts/Editor/TrustQuestOnboardingVisualControlD.cs`로 설치한다. C 하네스는 덮어쓰지 않는다. clone의 ChiefGuide는 승인된 타이머/확인 버튼 수정본이어야 하며 최초 fixture 영수증에 실제 소스 SHA를 기록한다.

## 실행과 격리

클래스는 `UDT3.EditorTools.TrustQuestOnboardingVisualControlD`, 회사/제품은 `UDT3_AutomatedAudit / TrustQuestOnboardingVisual20261021D`, IPC는 `D:/CodexData/temp/UDT3-TrustQuestVisual-20261021D`다. 실제 저장은 D 전용 persistentDataPath 아래 `UDT3_DebugSave/game_flow_prototype_slot0.json`만 허용한다. 기존 D 저장·백업·임시 저장·fixture 영수증·초기 snapshot이 있으면 새 Execute는 덮어쓰지 않고 중단한다.

```powershell
& 'D:/unity/6000.6.0f1/Editor/Unity.exe' -batchmode -projectPath 'D:/Temp/UDT3TrustQuestAudit_20261020' -executeMethod UDT3.EditorTools.TrustQuestOnboardingVisualControlD.Execute -trustVisualWidth 1280 -trustVisualHeight 720 -trustVisualRoute boot -trustVisualFixture pending_chief_notice -logFile 'D:/CodexData/temp/UDT3-TrustQuestVisual-20261021D/unity-visual.log'
```

`-quit`와 `-nographics`는 넣지 않는다. 같은 D 저장을 이어야 하면 새 fixture를 만들지 않는 `UDT3.EditorTools.TrustQuestOnboardingVisualControlD.Resume`을 사용한다. IPC 형식과 실제 포인터/스크린샷·focus·resize·restart·quit 계약은 C와 같고, 모든 cmdid는 D에서 고유해야 한다. `result.json`의 같은 cmdid가 completed/failed가 된 뒤 다음 명령을 보낸다.

## 명시적인 초기 준비

초기화는 Play 전에만 수행한다. 실제04_InGame Core 정의·새 seeded run·실제 Full18 달력·빈 미확정 생활 계획을 사용한다. Gold0, 피로0, 가이오 친밀0, 의뢰·재료·방문 이력0이며 활동 정산은 없다.

촌장 친밀은 수치만 대입하지 않고 실제 온보딩 종료와 같은 서비스 `TrustQuestService.TryRecordUnscheduledAffinity(run, "NPC_CHIEF", 1, "CHIEF_ONBOARDING", ...)`로0→1과 영수증1개를 생성한다. 영수증은 `InteractionIndex=-1`, `HalfMonthOffset=0`, `ActualDelta=1`, `FeedbackAcknowledged=false`, `NextPendingAffinityGain`과 동일함을 확인한다. 완료 태그의 친밀 기록 표식을 함께 넣으므로 로드시 중복 지급되는 상태를 만들지 않는다.

실제 C에서 자연 입력으로 선택한 **FIRST_2 + SELF_PREPARATION(두 번째 선택2, 첫 활동 TRAIN_SELF)** 분기를 사용한다. 아래11개 태그가 명시적인 초기 이력이다.

- `FLAG_PROLOGUE_COMPLETE`
- `TAG_FLOW_CHIEF_ONBOARDING_REQUIRED`
- `TAG_UI_CHIEF_ONBOARDING_VISIT_GUIDE_ACKNOWLEDGED`
- `TAG_UI_CHIEF_VISIT_MENU_SEEN`
- `TAG_FLOW_CHIEF_ONBOARDING_FAMILIARITY_RECORDED`
- `TAG_FLOW_CHIEF_ONBOARDING_COMPLETED`
- `TAG_FLOW_CHIEF_ONBOARDING_FIRST_2`
- `TAG_FLOW_CHIEF_ONBOARDING_SELF_PREPARATION`
- `TAG_FLOW_CHIEF_ONBOARDING_V2_COMPLETED`
- `TAG_UI_CHIEF_SCHEDULE_GUIDE_V3_STARTED`
- `TAG_UI_ECONOMY_GUIDE_V4_ELIGIBLE`

첫/둘째 계획 안내 ACK·완료, 자유 활동 ACK와 `SECOND_1`은 넣지 않으며 미설정을 검사한다. 대사 커서·가이드 타이머·입력 가능 여부는 주입하지 않는다. 초기 저장을 정상 serializer로 다시 읽어 달력·pending 영수증·첫 가이드 ACK/완료 미설정을 재검사한다.

root가 최초 Execute하면 `fixture_receipt.json`에 범위·분기·태그·영수증ID·달력 배치 수·현재 ChiefGuide/ChiefOnboarding 소스 SHA·초기 저장 SHA를 기록하고, **`initial_fixture_save.json`**에 최초 D 저장을 별도 보존한다. 이 snapshot은 초기 시험 입력의 표본이며 실제 플레이 결과 저장으로 혼용하지 않는다. 이 staging 작성 시점에는 실제 저장을 아직 생성하지 않았다.

## 타이머의 최소 실증 순서

1. 실제 Boot→Title→이어하기로04_InGame Home에 들어간다. `shouldPresentTrustNotice=true`, `memory.chiefFamiliarity=1`, `pendingAffinityNpc=NPC_CHIEF`, `pendingAffinityDelta=1`, 첫 가이드 ACK=false를 확인하고 친밀 팝업 PNG를 남긴다.
2. 아무 입력 없이 **7초 이상** 기다린 뒤 상태와 PNG를 다시 남긴다. 친밀 팝업이 계속 앞에 있고, 첫 가이드 ACK=false·첫 가이드 완료=false·`chiefGuidePopupStarted=-1`이어야 한다. `chiefPopupOpen`은 논리 상태이므로 이것만으로 실제 가이드가 보인다고 판정하지 않는다.
3. 실제 활성 ‘확인’ 버튼을 raycast/포인터로 클릭한다. 친밀은1에 머물고 pending 영수증만 확인되어야 한다. 이후 실제 첫 가이드가 표시되는지 관찰한다.
4. `isGuidePopupReady=true`와 `chiefGuidePopupStarted>=0`인 **실제 첫 가이드 표시/타이머 시작 시점**을 기록한다. 여기에 다시 아무 입력 없이5초 이상 기다려 첫 가이드 ACK=true·팝업 닫힘을 확인한다. 앞의 친밀 팝업 대기 시간을 이5초에 포함하지 않는다.
5. 화면의 Schedule 하이라이트와 `chiefGuideHighlights`, 첫 가이드 pending=true·완료=false, `chiefActiveGuideMode=TRAIN_SELF`를 확인한다. 활동 선택 전이므로 첫 가이드 완료 태그가 true가 되면 안 된다. 필요하면 실제 Schedule→첫 칸→TRAIN_SELF 카드까지 확인하되 타이머 실증과 후속 입력의 범위를 구분한다.

친밀 알림 앞에서 첫 가이드가 숨겨진 동안 ACK되지 않았고, 알림 확인 뒤 실제로 표시된 가이드만5초 후 ACK되면 타이머 차단 수정의 해당 경로를 통과한 것으로 기록할 수 있다. 시간 경과·보상·가이드 ACK를 하네스 명령으로 강제하는 기능은 없다.

## 사전 검사 결과

현재 원본 Runtime227소스와 Editor179소스에 D staging을 추가한 전체 타입 컴파일은 오류0(기존 Editor 경고6)으로 통과했다. 결과는 `compile/compile_report.json`이다. 독립 소스 검토에서도 확인된 P1은 없었다. 이는 실제 화면 성공 판정을 대신하지 않으며 D의 실제 실행 결과는 아직 미판정이다.
