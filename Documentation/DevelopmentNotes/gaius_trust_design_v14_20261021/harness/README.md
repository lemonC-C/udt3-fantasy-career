# v14 디자인 검수 하네스 — 설치 전 staging

이 폴더에는 실제 프로젝트에 넣지 않는 검수 전용 Editor 도구만 있다. 원본 소스·씬·사용자 저장·clone 본체는 이 준비 작업에서 변경하거나 실행하지 않았다.

## 실행 범위

- 설치할 파일: `TrustQuestDesignVisualControl.cs` 한 개를 검수 clone의 `Assets/_UDT3/Scripts/Editor/` 아래로 복사한다. 기존 B/C/D 하네스와 클래스명·SessionState·제품·IPC가 모두 다르다.
- 허용 프로젝트는 `D:/Temp/UDT3TrustQuestAudit_20261020`만이다.
- 회사/제품: `UDT3_AutomatedAudit / TrustQuestDesign20261021`.
- IPC 및 캡처: `D:/CodexData/temp/UDT3-TrustQuestDesign-20261021`.
- 같은 이름의 기존 QA 저장·초기 영수증이 있으면 새로 덮어쓰지 않는다. 이미 시작한 검수는 `Resume`을 사용한다.
- 실제 사용자 Editor PID61628과 사용자 저장은 사용하지 않는다.

실행 진입점은 `UDT3.EditorTools.TrustQuestDesignVisualControl.Execute`이다. 그래픽 활성 batch Editor를 사용하고 `-nographics`와 `-quit`를 지정하지 않는다. 제품 변경이 다른 검수의 설정을 덮지 않도록 clone ProjectSettings를 실행 전에 보관하고 마지막에 복구한다.

기본 매개변수는 `-trustVisualRoute boot -trustVisualFixture threshold26 -trustVisualSeed 77 -trustVisualWidth 1280 -trustVisualHeight 720`이다. 실제 Boot→Title→이어하기→04_InGame을 거친다. 시작 UI를 빠르게 확인할 목적이라면 `-trustVisualRoute ingame`도 지원하나 그 결과를 전체 씬 진입 검증으로 보고하지 않는다.

## 초기 fixture와 실제 입력의 경계

기본 fixture는 기존 v13 B와 동일한 첫 방문 slot0 정산 영수증 및 완료 이력을 만든다. **Gold200·친밀26·마른풀0·3월 전반·다음 활동slot1** 상태이다. 초기 친밀22를 설정하고 실제 첫 방문 세션을 준비 단계에 완료하여 +4 영수증으로26을 만든다. 온보딩/계획/경제 가이드 완료 태그는 시험 대상을 좁히기 위해 미리 설정한다. 최초 첫 방문 이력은 자연 플레이 결과가 아니다.

새로 추가된 초기 입력은 **RunSeed77**이다. Play 시작 전, 달력 배치 생성 전에 한 번 설정한다. 이 seed는 실제 탐방 엔진의 임의 경로를 재현하기 위한 것으로, 탐방 RNG·재료·시간·조우를 Play 중 변경하지 않는다. 초기 저장 사본과 SHA256·seed·조건은 `fixture_receipt.json`과 `initial_fixture_save.json`에 보존한다.

정상 재방문 대사를 실제 포인터로 끝내면 친밀26→30과 의뢰 도착이 발생해야 한다. 이후 의뢰/탐방 계획/확정/이동/조우/전투/인계/수업 입력도 실제 표시된 UI만 사용한다. 하네스에는 게임 진행 서비스·시간가속·재료지급·퀘스트완료·직접 대화커서 변경 명령이 없다.

`prestock3` fixture는 별도 시험 세션에서만 허용한다. 처음부터 친밀30·마른풀3을 준비한 조건이며 획득 플레이 증거가 아니다. 기본 제품에서 이미 검수를 시작했다면 이 variant로 새 실행하지 않는다.

## 대표 조우 경로의 사전 계산

현재 엔진의 xorshift32와 발견/조우 순서를 별도 계산한 결과, **RunSeed77·halfMonth1·slot0·실행/통찰/연결 평균10·수동휴식 없이 이동**에서는36타일 이동 후 첫 조우, 그전 마른풀3묶음 발견이 예상된다. `seed_oracle.py`가 이 계산을 재현한다. 이 계산은 실제 엔진/화면 검증을 대신하지 않는다. UI에서 해당 첫 탐방을3월 후반 첫 칸에 넣어 실행하고 상태/저장 영수증과 대조한다. 기본 B의 기존 seed0은 같은 자리에서 조우가 없었으므로 전투 디자인 검수에 적합하지 않았다.

## 명령

동봉한 `qa_control.py`는 새 IPC 폴더를 기본값으로 사용하고 입력 영수증을 v14의 `input_log/`에 저장한다. 폴더/제품을 혼동하지 않는다.

```text
python qa_control.py status
python qa_control.py click "버튼의 실제 텍스트"
python qa_control.py click --x 640 --y 660
python qa_control.py mouse-click --x 640 --y 350
python qa_control.py screenshot --file 010_quest_1280.png
python qa_control.py resize --width 1920 --height 1080
python qa_control.py focus
python qa_control.py restart
python qa_control.py quit
```

좌표는 캡처된 화면의 왼쪽 위를 원점으로 한다. 버튼 텍스트가 중복되면 status의 계층 전체 경로를 지정한다. UGUI 입력은 최전면 raycast에서 대상이 실제 활성 버튼인지 검사한 뒤 pointer-down/up/click을 보낸다. 단순 다음 문구/화면 어디든 누르기는 InputSystem Mouse의 새 down/up을 사용한다. 모든 명령 결과의 success는 입력 전송 성공이며, 게임 동선 성공은 후속 상태와 캡처로 별도 판단한다.

## 새 디자인 감사 필드

기존 frame/focus/DrawCount/실제 화면/메모리·디스크 요약에 다음을 추가했다.

- 모든 실제 Text의 폰트/크기/두께/정렬/색/행간/줄바꿈·넘침 설정.
- UI 요소와 부모 패널의 계층 경로 및 화면 Rect.
- Text의 실제 cachedTextGenerator 정점 경계와 로컬 Rect 포함 여부, preferredHeight 비교.
- 활성 Image의 실제 색/스프라이트/부모 Rect/alpha, RectMask2D 유무.
- 기존 대화 글자 표시 완료 여부, 입력 준비, 알림 표시 조건, 온보딩/첫 가이드 여부.
- 저장 요약의 실제 RunSeed.
- `explorationCombat`: 공통 전투 view의 실제 표시 여부·입력 차단·결과·데모 자동종료 비활성·전투 가이드·DrawCount·표시문구/경계·배경·애니메이션/표시 게이지, 연결된 세션의 현재 턴·기다림·승패·실제 여유/기세·카드 사용 상태·직전 축 대응 및 손실량. 없는 view는 available=false, 읽기 예외는 error로 격리한다. 진행·복원 callback을 호출하지 않는다.

`textGeometryFits=false`는 자동 불합격이 아니다. 그림자·outline·baseline·여백·타이핑 중 화면을 함께 확인하고 의도한 범위 밖으로 실제 글자가 잘리는 경우만 UI 문제로 판정한다. TextGenerator 경계는 정지 렌더링의 한 프레임 기준이며 애니메이션 전체를 검증하지 않는다.

## 회귀 및 미검증 범위

이 staging은 아직 Unity에서 컴파일하거나 실행하지 않았다. root가 현재 UI 변경 완료 후 clone 설치·컴파일·렌더링을 수행한다. 기존 TrustQuestAudit의18시나리오/2,152단언 절차는 별도로 유지하며, 해당 도구의 기존 제품 guard를 변경하지 않는다. UI 검수와 API 회귀는 서로 대신하지 않는다.

첫 가이드 회귀가 필요하면 기존 C/D 전용 QA 저장과 하네스를 독립적으로 재사용한다. 사용자의 개인 저장은 복사·해시·열람하지 않는다. 다른 NPC 의뢰·지역·원고·실제 출시 빌드·자연 성장0→30은 이 검수 범위가 아니다.
