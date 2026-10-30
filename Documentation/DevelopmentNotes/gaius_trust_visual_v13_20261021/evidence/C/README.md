# 온보딩 완료→첫 계획 안내 C 화면 검증

이 폴더의 `staging/TrustQuestOnboardingVisualControl.cs`는 아직 실행 clone에 설치하지 않은 소스다. B Editor가 실행 중인 동안 원본·clone·B 하네스는 바꾸지 않는다. C 화면을 이미 실행했거나 통과했다고 주장하지 않는다.

## B 종료 후 설치·실행

1. root가 B의 실제 플레이 증거와 저장을 보존하고 owned Editor를 정상 종료한다. 해당 PID와 clone UnityLockfile이 없음을 확인한다. 원본 사용자 Editor는 유지한다.
2. 교착의 수정 전 재현을 위해 첫 C 실행에서는 clone의 기존 `HalfMonthPlanPlayTest.ChiefGuide.cs`를 유지한다. 원본과 clone의 해당 파일 SHA를 각각 증거에 기록한다. Core 원고·C03 등은 이번 작업 대상이 아니다.
3. staging 소스 한 파일을 clone의 `Assets/_UDT3/Scripts/Editor/TrustQuestOnboardingVisualControl.cs`로 복사한다. 기존 B 소스를 덮어쓰지 않는다.
4. 아래 C 진입점을 기동한다. `-quit`와 `-nographics`는 제외한다.

```powershell
& 'D:/unity/6000.6.0f1/Editor/Unity.exe' -batchmode -projectPath 'D:/Temp/UDT3TrustQuestAudit_20261020' -executeMethod UDT3.EditorTools.TrustQuestOnboardingVisualControl.Execute -trustVisualWidth 1280 -trustVisualHeight 720 -trustVisualRoute boot -trustVisualFixture fresh_onboarding -logFile 'D:/CodexData/temp/UDT3-TrustQuestVisual-20261021C/unity-visual.log'
```

클래스는 `UDT3.EditorTools.TrustQuestOnboardingVisualControl`, 회사는 `UDT3_AutomatedAudit`, 제품은 **`TrustQuestOnboardingVisual20261021C`**, IPC는 **`D:/CodexData/temp/UDT3-TrustQuestVisual-20261021C`**다. 기존 B 저장·제품·IPC와 분리된다. 새 C 저장 또는 fixture_receipt가 이미 있으면 덮어쓰지 않는다. 재접속은 C의 `Resume` 진입점을 사용한다.

수정 전 온보딩 완료 직후의 실제 화면·상태·저장을 보존하고 C Editor를 정상 종료한다. 종료와 clone 잠금 해제를 확인한 뒤 root가 승인된 `HalfMonthPlanPlayTest.ChiefGuide.cs` 한 파일만 clone에 복사하고 SHA를 기록한다. 같은 C 저장은 새 fixture를 만들지 않고 다음 진입점으로 이어간다.

```powershell
& 'D:/unity/6000.6.0f1/Editor/Unity.exe' -batchmode -projectPath 'D:/Temp/UDT3TrustQuestAudit_20261020' -executeMethod UDT3.EditorTools.TrustQuestOnboardingVisualControl.Resume -logFile 'D:/CodexData/temp/UDT3-TrustQuestVisual-20261021C/unity-visual-resume.log'
```

## 초기 시험 상태

초기 fixture는 정상 후프롤로그 생활의 최소 상태만 준비한다.

- Gold0, 피로0, 친밀0, 의뢰0, 재료0, 일반 방문 완료0.
- 3월초 offset0, 빈 미확정 계획, 정산 영수증 없음.
- 플레이어 이름과3월5일 생일은 명시적인 초기 시험 입력이다.
- 실제04_InGame의 초기 Core 정의와 Full18 seed calendar를 등록·검증한다. Core 완료나 보상을 만들지 않는다.
- 설정하는 태그는 `FLAG_PROLOGUE_COMPLETE`와 `TAG_FLOW_CHIEF_ONBOARDING_REQUIRED`뿐이다.
- 온보딩 완료·친밀 기록·첫/둘째 계획 안내·경제 안내 완료 태그를 미리 넣지 않는다. 대사 node/line·선택 커서도 주입하지 않는다.

따라서 Boot→Title→Continue→최초 홈→방문→마을 광장→온보딩 대사·두 선택→마지막 대사까지 실제 입력으로 진행한다. B처럼 이미 끝낸 slot0의 과거 결과 화면은 없다. 실제 마지막 온보딩 입력이 촌장 친밀+1 영수증, 온보딩 완료 태그와 첫 계획 안내 상태를 생성한다. 그 생성 결과를 하네스가 대신 만들거나 확인 처리하지 않는다.

## 입력·증거 계약

IPC 형식은 B와 같다. 문자열 cmdid는 고유해야 하며 result.json의 같은 cmdid가 completed/failed가 된 뒤 다음 명령을 보낸다.

```json
{"cmdid":"001","action":"status"}
```

```json
{"cmdid":"002","action":"click","target":"이어하기"}
```

```json
{"cmdid":"003","action":"mouse-click","x":640,"y":550}
```

`click`은 실제 UGUI raycast와 pointer 이벤트를 사용한다. `mouse-click`은 InputSystem 가상 Mouse의 실제 down/up 이벤트다. 좌표는 렌더 이미지의 좌측 상단 원점이다. `imgui-click`, `focus`, `resize`, `screenshot`, `restart`, `quit`도 지원한다. 현재 화면의 정렬·해상도를 확인한 뒤 좌표를 정한다.

```json
{"cmdid":"004","action":"screenshot","file":"onboarding-last-line.png"}
```

ScreenCapture 요청 뒤 실제 PNG의 IEND·디코딩·해상도를 확인해 완료한다. 스크린샷 이름은 재사용하지 않는다. `resize`는1280×720 또는1920×1080만 허용한다.

## 자연 포인터 반복 시 확인할 상태

온보딩 마지막까지 반복할 때는 `chiefOnboardingPending`, `chiefNode`, `chiefLineIndex`, `chiefChoosing`, `dialogueTextComplete`, `dialogueInteractionReady`, `authoredPageTransitioning`, 현재 화면 텍스트를 함께 본다. 다음 입력은 텍스트가 끝나고 전환이 끝난 새 프레임에서 보낸다. 선택 화면이면 실제 선택지에 포인터 입력을 보낸다. sourceText 전체와 실제 표시 text가 다를 수 있으므로 승인된 authored presentation을 수정하지 않는다.

상태에는 원래 Text/Button의 실제 좌표·활성/상호작용 여부·OnGUI DrawCount·Application.isFocused도 있다. W1 등을 위해 제품의 포커스 가드를 지우는 우회는 없다. 현재 실제 화면 진척은 root가 확인한다.

## 첫 안내 정지 문제의 검증 순서

1. 마지막 온보딩 대사와 종료 입력을 캡처한다. 실제 종료 fade→홈 복귀를 기다린다.
2. 촌장 친밀 팝업이 생기는지 확인한다. `memory.pendingAffinityNpc=NPC_CHIEF`, `pendingAffinityDelta=1`, `shouldPresentTrustNotice=true`가 핵심이다. 완료 태그만 가진 시험 저장으로는 이 충돌을 재현할 수 없다.
3. 팝업을 **5초 이상** 그대로 두고 상태와 PNG를 남긴다. 첫 계획 안내가 친밀 팝업 뒤에서 자동 확인되면 안 된다. `chiefGuidePopupStarted`와 첫 안내 ACK 태그를 확인한다.
4. 친밀 팝업 확인 버튼이 활성인지, 실제 raycast/포인터로 닫히는지 확인한다. 친밀을 추가로 지급해서는 안 된다.
5. 그 다음 ‘마을 사람들을 만나보자.’ 또는 선택 분기에 따른 첫 계획 안내가 표시되는지 확인한다.
6. 화면 터치 또는 표시된 뒤5초 대기로 첫 안내를 확인하고, 안내가 지정한 스케줄/활동만 선택 가능한지 확인한다. 나머지 계획·다른 홈 메뉴가 조기에 풀리는지도 함께 본다.

`memory`와 `disk`는 별도로 기록한다. `chiefFirstGuidePending`, `chiefPopupOpen`, `chiefScheduleBlocking`, `isGuidePopupReady`, `chiefGuidePopupStarted`, `shouldPresentTrustNotice`, 촌장 친밀과 pending 영수증ID, globalTags를 이용해 화면과 저장의 순서를 대조한다. `valid=true`는 SaveVersion21 표시이며 전체 의미 검증 PASS를 뜻하지 않는다.

## 구현·검증 범위

staging 소스는 현재 원본 Runtime227소스와 Editor179소스에 추가해 실제 Unity Roslyn 입력으로 전체 타입 컴파일한다. 결과는 `compile/compile_report.json`이다. 이 검사는 Unity 실행·화면 재현·버튼 성공을 대신하지 않는다. 이 작성 작업에서는 원본·B clone·B 하네스·저장을 변경하거나 Unity를 기동하지 않았다.
