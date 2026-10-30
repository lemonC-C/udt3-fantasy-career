# 가이오 첫 신뢰의뢰 화면 QA 제어 도구

소스는 `D:/Temp/UDT3TrustQuestAudit_20261020/Assets/_UDT3/Scripts/Editor/TrustQuestVisualControl.cs` 한 파일이다. 원본 프로젝트를 실행하거나 수정하는 도구가 아니다. Execute는 정확히 이 격리 프로젝트 경로에서만 실행된다. 실제 화면 검증 결과를 미리 PASS로 표시하지 않는다.

## 최초 실행

root가 격리 Editor의 다른 실행이 없는지 확인한 뒤 실행한다. **`-quit`, `-nographics`는 넣지 않는다.** 원본 Editor는 그대로 둔다.

```powershell
& 'D:/unity/6000.6.0f1/Editor/Unity.exe' -batchmode -projectPath 'D:/Temp/UDT3TrustQuestAudit_20261020' -executeMethod UDT3.EditorTools.TrustQuestVisualControl.Execute -trustVisualWidth 1280 -trustVisualHeight 720 -trustVisualRoute boot -trustVisualFixture threshold26 -logFile 'D:/CodexData/temp/UDT3-TrustQuestVisual-20261021B/unity-visual.log'
```

초기화 시 clone의 회사/제품을 `UDT3_AutomatedAudit / TrustQuestVisual20261021B`로 설정하고 `Application.persistentDataPath`가 정확히 이 namespace인지 검사한다. 기존 저장이나 `fixture_receipt.json`이 있으면 덮어쓰지 않고 중단한다. identity 변경이 Application에 즉시 반영되지 않아 중단한 경우, 같은 clone을 재실행한다. 원본 `DefaultCompany/UDT3` 저장에는 접근하지 않는다.

기본 진입은 **실제 Boot→Title→사용자의 Continue 입력→04_InGame**이다. 초기 fixture는 기존 `game_flow_prototype_slot0.json` 계약을 이용한다. `-trustVisualRoute ingame`은 04_InGame에서 바로 시작하며 Boot/Title 검증은 생략했다고 기록해야 한다.

같은 QA 저장으로 Editor를 다시 열 때는 `-executeMethod UDT3.EditorTools.TrustQuestVisualControl.Resume`을 쓴다. Resume는 fixture를 다시 만들지 않는다. 실행 중 `restart`도 Play를 재진입할 뿐 상태를 초기화하지 않는다.

## 명시적인 초기 시험 입력

초기화가 끝나면 `fixture_receipt.json`에 범위와 저장 SHA를 남긴다. 이는 자연 플레이로 얻은 성과가 아니다.

- Gold200을 계획 확정과 정산 전에 생성한다.
- 친밀22를 초기 입력하고, 최초 승인 일반대화를 초기 준비에서 완료해 +4 영수증과 함께26이 된다. 그 초기 팝업은 확인 처리한다. 이후 실제 화면의 정상 방문 완료가 +4→30을 만드는지 관찰한다.
- 3월초·offset0, slot0 첫 방문의 실제 정산 영수증과 완료 history가 있다. 다음 정상 방문은 slot1이다. 처음 계획은 방문/방문/휴식/휴식으로 확정되어 있다. 첫 방문 history와 같은 반달의 완전히 빈 draft는 정상 저장 검증상 동시에 만들 수 없으므로, 최초 인게임은 실행 결과 화면일 수 있다.
- 기본 재료는0이다. `prestock3` 변형은 **최초 Execute에서만** 친밀26→초기 첫 방문 후30·마른풀3으로 준비한다. 추가 탐방 없이 인계하는 별도 초기 시험용이며 기본26 시나리오와 합쳐 보고하지 않는다.
- 온보딩 완료·친밀 기록·첫/둘째 안내 완료·자유칸 확인·기억 안내 완료 태그를 초기 시험 근거로 기록한다. 이후 경제 안내가 새로 끼어들지 않도록 일/배움 안내와 자유칸 안내의 완료·확인 태그도 초기 시험 상태로 표시한다. 이들은 QA 범위를 좁히기 위한 명시적 입력이지 실제 튜토리얼 플레이를 검증한 근거가 아니다.
- `ChiefScheduleGuideStartedTag`는 넣지 않는다. offset0의 slot0/1 강제 잠금과 경제 안내 자동 등록을 피하기 위함이다. 제품 코드의 가이드 조건은 수정하지 않는다.
- 터미널 fixture는 현재 제공하지 않는다. 기존 terminal API 검증과 이 화면 하네스를 혼동하지 않는다.

Play가 시작된 뒤 시간·재료·보상·의뢰 완료·대화 진행을 강제로 적용하는 명령은 없다. 실제 진행은 버튼/포인터 이벤트만 사용한다.

## IPC

제어 폴더는 `D:/CodexData/temp/UDT3-TrustQuestVisual-20261021B`이다. root가 `command.json`을 임시 파일에 완성한 후 같은 볼륨에서 교체하는 방식으로 보낸다. 문자열 `cmdid`는 매번 고유해야 한다. 같은 id는 영속 ledger와 SessionState로 한 번만 접수한다. **result.json의 cmdid 일치와 state=completed/failed를 기다린 뒤 다음 명령을 보낸다.** 중복 id를 보내 재시도를 유도하지 않는다.

```json
{"cmdid":"001","action":"status"}
```

```json
{"cmdid":"002","action":"click","target":"이어하기"}
```

```json
{"cmdid":"003","action":"click","x":640,"y":360}
```

`click`은 활성·표시·상호작용 가능한 UGUI Button을 찾고, 지정 좌표에서 `EventSystem.RaycastAll`의 최상위 hit가 그 버튼인지 검증한다. 그 뒤 실제 pointer-down/up/click 인터페이스 이벤트를 전달한다. `target`은 status의 정확한 path, name 또는 버튼 텍스트이며 하나로 식별되어야 한다. 다른 항목에 가려져 있으면 실패한다. 좌표는 **렌더 이미지 좌측 상단 원점의 픽셀**이다. 호스트의 OpenQuest/ApplySlot/ChooseDialogue 같은 기능 API는 호출하지 않는다.

```json
{"cmdid":"004","action":"screenshot","file":"04-quest-arrival.png"}
```

스크린샷은 ScreenCapture 요청 직후 성공 처리하지 않는다. 실제 PNG 파일과 IEND, 디코딩, 요청 해상도를 확인한 뒤 result를 완료한다. 같은 파일명을 덮어쓰지 않는다. 산출물은 `screenshots/`에 저장된다.

```json
{"cmdid":"005","action":"resize","width":1920,"height":1080}
```

지원 해상도는1280×720과1920×1080이다. 고정 GameView target을 사용하고 Screen 크기와 프레임 진행까지 기다린다.

다른 명령은 `focus`, `restart`, `quit`이다. quit는 소유한 clone Editor만 종료하며 QA 저장을 지우지 않는다. `restart`는 같은 저장에서 Boot/인게임 진입을 반복한다.

IMGUI가 실제로 남아 있는 화면에는 `imgui-click`+x/y가 있다. GameView의 gameMouseOffset/gameMouseScale을 반대로 적용해 툴바·확대·DPI를 보정하고 SendEvent로 런타임 OnGUI 입력을 보낸다. 해당 내부 변환이 없으면 임의 좌표로 진행하지 않고 실패한다. `mouse-click`+x/y는 ENABLE_INPUT_SYSTEM일 때 가상 Mouse에 QueueStateEvent down/up을 보낸다. 이 두 경로는 실제 화면 상태 변화로 작동을 확인해야 한다. UGUI와 IMGUI 입력을 한 명령에 중복 전송하지 않는다. 좌표 변환 기준은 [Unity 공식 GameView 소스](https://github.com/Unity-Technologies/UnityCsReference/blob/master/Editor/Mono/GameView/GameView.cs)의 gameMousePosition 계산이다.

## 상태와 검증 한계

`status.json`에는 활성 Text/Button의 이름·경로·텍스트·worldRect·좌측 상단 원점 screenRect·alpha·interactable, 실제 호스트 화면·피드백·LastPageLabels·필수 rect·OnGUI DrawCount, live/디스크 Save21의 친밀·재료·별·의뢰·실제 탐방 시간/여유/발견 수를 기록한다. 디스크는 전용 QA 파일만 읽는다. `memory`와 `disk`를 구분한다. saveVersion21 표시는 전체 저장 의미 검증 PASS를 뜻하지 않는다.

`applicationFocused`, `focusedWindow`, `gameViewFocused`, `drawCount`, 프레임 번호를 함께 본다. W1은 원래 코드에서 Application.isFocused=false이면 멈춘다. GameView.Focus 호출만으로 실제 OS 포커스가 생긴다고 보장하지 않는다. 필요하면 root가 **소유한 clone 창만** 활성화한다. 제품의 포커스 가드나 탐방 시간을 수정해 우회하지 않는다.

result의 입력 성공은 이벤트 전달 성공이며 게임 진행 성공이나 자연 플레이 완료가 아니다. 텍스트·상태 변화와 실제 PNG를 함께 확인한다. Boot 메뉴·UGUI Raycast·ScreenCapture·원시 포인터의 실제 동작은 root가 Editor를 기동한 뒤 확인해야 한다.

작성 단계에서는 Unity를 기동하지 않았다. 기존 격리 Unity의 실제 Editor Roslyn 응답 입력으로 전체 Editor 소스를 컴파일해 exit0을 확인했다. 이 검사는 화면 실행이나 렌더링 검증을 대신하지 않는다.

## B 세션 변경 근거

첫 세션에서 Continue 실제 입력 뒤 초기 fixture의 달력 배치 누락이 확인됐다. 원본 게임 버그가 아니라 시험 입력의 누락이다. 첫 세션의 저장·스크린샷·fixture_v1_calendar_failure.json은 보존한다. B 세션은 별도 product와 제어 폴더를 사용한다. 초기 run 생성 직후, LifeProgress를 설정하기 전에 실제 04_InGame의 LifeCorePlayTest.PrepareCalendar(fresh:true)로 Full18 배치를 생성한다. 저장 직전에는 fresh:false로 다시 검증한다. 실제 Play 중 달력 배치나 의뢰 상태를 주입하지 않는다. B 세션은 root가 별도로 실행하고 실제 화면 결과를 확인해야 한다.

## B 초기 결과 화면 복원 기록

B의 Boot→Title→Continue→04_InGame 진입 후, 초기 시험에서 이미 완료한 slot0 첫 방문의 과거 결과 화면이 한 번 복원됐다. 이 위치의 ‘지금은 나눌 수 있는 대화가 없어요.’ 표시와 친밀26 유지는 새 일반 방문의 실패가 아니다. 같은 활동 소유자의 대화를 중복 완료하지 않는 복원 경계다. 실제 입력으로 그 화면을 넘긴 뒤 slot1에서는 「감아 두는 줄」의 나레이션과 ‘어, 왔어? 이 줄만 걸어두면 돼.’가 정상 표시되는 것을 root가 확인했다. 해당 시점은 대사 완료 전이므로 친밀26이 정상이다. 이 기록은 재방문 완료·친밀30 도달 또는 의뢰 도착까지 검증했다는 뜻이 아니다.
