# CURRENT · W7 대화창 유지 / 별도 선택 팝업 — 2026-10-13

상태: Owner 수정안 구현·범위를 구분한 실제 Native Unity 검수 PASS·Owner 플레이 확인 가능. W7진행중·확정완료7/13=53.85%·Save17유지. 이 비율은 단계 완료 비율이며 게임/데모 출시 완성률이 아니다.

## Owner 결정

이전 REVIEW의 ‘대화창을 숨기고 선택 팝업’은 Owner의 ‘대화창이 사라지지는 않고, 그 위에 팝업이 떠오르게’ 요청으로 대체된다. **마지막 대사와 대화창은 그대로 남고, 별도 팝업이 그 위 전경에 등장한다.** 하단 대사/중앙 설명 위치를 유지하고 가능한 한 팝업이 원문을 가리지 않게 배치한다. 대사를 다 읽은 확인 입력 뒤 선택 팝업이 열리며 항목을 직접 누르면 다음 대화로 진행한다.

이번 작업은 Chief 온보딩·일반 NPC 방문·Core 책임/방법/능력 추가 선택의 공통 표시 변경이다. 선택 문구·Stable ID·Branch/Job/Style/조건·정산·대사·저장 데이터는 다시 작성하지 않는다. 새 대형 제목이나 주인공 문구도 추가하지 않는다.

## 실제 화면과 입력

팝업은 크림색 반투명 패널·얇은 세이지 테두리·은은한 작은 그림자, 옅은 세이지 버튼으로 표시한다. 버튼은 에이투지체14/왼쪽정렬/한 열이다. 높이35가 시작 기준이고 NativeText 실측 결과에 따라 긴 항목만 늘어난다. 기본 폭은 논리화면70%이며 중앙 지문과5개 장문이 함께 있을 때 폭/안쪽여백/간격을 조정해 보호한 본문과 한 화면에 담는다. 폰트 축소·문구 줄임·휠 스크롤은 사용하지 않는다.

실제 Native4/5행 화면에서 Core 상단 이벤트 제목 일부가 선택 패널에 가려진 것을 발견해 Core만 상단84논리픽셀을 보호하도록 보완했다. 공통 UI는 호출자가 지정하는 minimumTop을 받고, 일반 생활 화면은 기존16 기본값을 그대로 사용한다. 하단 대사는 그 위의 공간을 사용하고, 중앙 지문과 장문4/5행을 함께 표시할 때는 제목·지문을 피하는 아래 공간을 사용할 수 있다. 원래 본문 위치와 폰트·입력 시점은 변경하지 않는다.

팝업은0.18초 fade와 아래8논리픽셀에서 올라오는 짧은 이동으로 나타난다. 대화창 자체와 배경은 함께 페이드하지 않는다. 기존dim0.70과 큰중앙NPC/데모Normal13 구도를 유지하며 선택 중 NPC이미지를 숨기는 기존 규칙을 적용한다. 마우스 hover/press는 기존 Native 버튼 피드백을 재사용한다. 선택지밖 클릭으로 닫기/넘기기/선택이 발생하지 않고X/취소/별도확인버튼도 추가하지 않는다.

타이핑 중에는 선택 불가. Core 선택 노드에 표시할 본문이 있으면 완성 후에도 대사는 남고 기존‘다음’/화면클릭으로 읽었다고 확인해야 팝업이 열린다. 선택 노드 자체에 본문이 없는 Chief/일반방문/Core에서는 **그 직전 마지막 대사를 넘긴 클릭이 이미 확인 입력**이므로 선택 노드 진입 후 팝업이 열린다. 빈 화면을 한 번 더 누르게 하지 않는다. 모든 선택은0.18초 등장 시간과 기존 scene/growth/save 입력 잠금이 끝난 뒤 가능하다.

팝업이 열리면 이전 pointer snapshot을 비우고, 열기 입력의release가 선택이나 다음 답변까지 진행시키지 않도록 한다. 선택 성공 후에는 새 노드/본문의 타입라이터를 시작하고 이전 선택 API를 다시 실행할 수 없다. 팝업 열기/등장 자체는 선택 효과나 저장 Operation을 실행하지 않는다.

## 마지막 원문의 보존과 이어하기

Chief FIRST/SECOND1/SECOND2/SECOND3는 원본JSON에서lines0이다. 승인 자료의 유일한 next/targets 선행 노드를 찾아 OPEN 또는 해당 REPLY의 마지막 원문을 읽는다. 기존‘화자 | 본문’/R31~R33 곡선따옴표 화자 판독을 같은 Parser로 사용한다. 노드·원문·선택·완료 태그는 변경하지 않는다.

일반 NPC의 Choice 노드도lines0이다. 그 Choice로 이어지는 유일한 노드의 마지막 원문을 표시한다. 저장의 UsesConditionalOpening 값에 따라 기존 Session.LinesFor와 동일한 승인 기본/조건부 opening을 읽고 실제 저장된 PlayerName 토큰을 기존 Resolver로 치환한다. World/Core 조건을 다시 해석해 다른 대사를 만들지 않는다. 이 원문 유지 상태는 UI캐시이며 Save17에 새 필드를 넣지 않는다. 저장된 pending Choice에서 새 UI로 재개할 때도 승인 graph로 원문을 다시 읽는다.

Core는 방금 확인한 같은 Event의 실제 presentation 본문을 우선 보존하고, 캐시가 없는 본문 없는 Choice 재개는 유일한 승인 선행 chain의 Resolver 결과만 읽는다. 다중 선행/루프/없는 자료에서는 대사를 추측하지 않으며 선택 진행 자체를 임의 문구 때문에 막지 않는다. 조건/Operation을 재실행해 본문을 찾지 않는다. 기존 책임/방법1회 기록과 checkpoints는runner의 권위값이다.

## 구조와 변경 파일

신규 UI/ChoicePopupPresentation.cs: ChoicePopupOption은Text/Enabled만 받고 Game ID·보상·분기 규칙을 소유하지 않는다. Sprite/폰트는 기존 palette/typography를 사용한다. NativeText 높이 실측과 보호본문 공간, popup alpha/move 및 button 렌더링만 공통화한다.

신규 Debug/HalfMonthPlanPlayTest.ChoicePopup.cs: 승인 마지막 원문 복원·팝업 표시/입력 시계·보호본문 UI. ChiefOnboarding.cs는공통Parser/새popup/partial본문차단, RoutineDialogue.cs는공통popup/선택입력guard, HalfMonthPlanPlayTest.cs는IsVisitReady가popup등장대기도반영하도록 연결한다. CorePresentationView.cs는본문확인→popup·선택APIguard·retained본문·NPC선택숨김을 연결하고 기존scene입장/퇴장/검정프레임callback을 유지한다.

현재씬 생성/검수에 쓰는 Editor의 SceneUiCoreCaptureAudit.cs, SceneUiLifeCaptureAudit.cs, CoreProductionPlayModeAudit.cs도 새 확인/등장 대기에 맞추어 갱신한다. 기존 고대 검수 스크립트/과거 Tools 증거를 모두 재실행한 것으로 보고하지 않는다.

원고/데이터/씬 baseline은 protected-content-baseline.json과 비교하며 코드 수정 전 백업을 이 폴더에 보존한다. Production 씬·미디어·폰트·NPC PNG·Core/생활JSON을 직접 바꾸지 않는다. 초기 준비 컴파일에서 RoutineDialogue.cs의공통UInamespace누락을 발견해using UDT3.UI로수정했다. Error0이 확인되기 전 실제 기능 검수로 진행하지 않았다.

## 검수와 한계

별도 프로젝트 D:/CodexData/temp/UDT3-Training422-20261013과 전용 저장에서 Chief 대표 경로의 책임 선택2회·13명 첫 생활 선택·바룩 pending Choice 실제 디스크 재개, Core C01/C05의 현재 책임 선택·방법2·능력 추가2를 집중 검수했다. partial/확인/팝업중입력/부모대사보존/실측/선택1회·기존 runner와 저장상태 동등성 PASS. 최종 컴파일 Error0·게임 Runtime Error0·코드/메타/Editor adapter12개 Main/격리 SHA 일치·보호 콘텐츠20개 원본/Main/격리 SHA 일치. Owner Editor와 실제 저장은 보존했으며 격리 Unity는 종료됐다. Save17유지.

현재 본편 C05_Phase7.asset의 책임 선택은4개(MESSENGER/TRADER/PROPHET/LEADER)다. Tools/C05ResonanceStaging_20261007/adoption.json에 채택된 다섯 번째 수호자 책임 문구·연결은 OWNER_ADOPTED_BINDINGS_NOT_LIVE_IMPORTED 상태이며 별도 fragment로 보관되어 있다. 이번 팝업에서 C05 실행을5개로 승격하지 않는다. 장문5개 표시 검수는 기존 승인 fragment의 원문을 읽는 공통 Native UI 전용 fixture로 구분하고, 본편 C05 저장·완료 동등성 검수는 실제4개 정본을 기준으로 한다. 5개 표시 fixture는 신규 ID나 Branch/JobEvidence/Save를 기록하지 않는다.

모바일 실기기의 터치 크기·모든Core18/모든NPC분기 전수재검수·새줄/글자별 저장구조 도입은 이번 범위가 아니다. 과거dim70대표88검사 및전환전체11,839검사/22PNG는 당시 기록으로 보존한다.

### 실제 검수 결과와 증거

Chief의 빈 FIRST/SECOND 노드2회와13 NPC 첫 Choice에서 승인 직전 원문·역할·하단/중앙 위치를 유지했다. Native 버튼은 AtoZ14의 viewScale/canvasScale 실측, 기본35높이, 실제 label.preferredHeight가 보이는 영역 안에 들어가는지를 확인했다. 배경 dim 실제 image alpha0.70·선택 중 NPC숨김·팝업 밖 입력 무효·별도 닫기/취소 없음도 확인했다.

바룩은 선택 직전 실제 격리 디스크 checkpoint를 저장하고 새 Runtime UI 인스턴스로 재개했다. 저장된 RunState·기력/피로/Gold/관계·진행 노드·파일 fingerprint를 대조하고 기존 선택을1회 적용한 뒤 완료했다. 같은 Unity 프로세스의 새 인스턴스 검수이며 Editor 프로세스 전체 재실행 검수로 표현하지 않는다.

C01대표 경로는 책임4·방법2·능력gate2의 실제 팝업3회, C05대표 경로는 책임4·방법2의 팝업2회였다. 각각 완료 RunState 전체가 동일 선택의 기존 canonical runner 결과와 같았고 마지막 검정 Repaint 후 종료 callback은각1회였다. 잘못된 선택·중복 입력·선택 뒤 첫 응답을 release로 건너뛰는 경우는 차단됐다.

Native05에서 이 기능 범위와 집계까지 통과한 뒤 **검수 전용 MonoBehaviour를 Editor 폴더에서 부착하는 오류**로 통합 실행은 종료됐다. 따라서 전체 통합 실행 성공이라고 쓰지 않는다. 남은 표시 전용5행은 별도 Native07에서21확인으로 통과했다. 실제 PNG로 찾은 제목 가림은 Core minimumTop84로 수정하고 Native08에서800×450의 실제C05책임4/Native선택1회 및 표시 전용5행만 다시 검수했다. 최신 집중 검수294확인(프레임/timeout guard 포함) PASS, C05의 CHO_C05_RESP_MESSENGER와 JobEvidence각1회·다음 N_C05_MESSENGER_ANCHOR 원문이 느린 타이핑으로 시작·중복/잔여 클릭 차단·제목/본문/팝업 비겹침·모든 선택 문구 fit를 확인했다. 이 마지막 변경은 배치 계산만이며 생활의 기본16/입력 규칙은 유지했다.

최신 증거는 choice-popup-play-report.json, evidence/title-safe-popup-report.json, native-title-safe-08.log, source-parity-final.json, native-final-protected-files.json이다. 실제 PNG는 총17장이고 이전15장은 evidence/before-title-fix에 보존했다. 현재 배치의 최종2장은 evidence/core-C05-responsibility4-title-safe-800x450.png와 evidence/layout-five-staging-text-title-safe-800x450.png다. 실패했던 준비/검수 로그와 원인별 수정은 audit-run-history.json에 남겼다. 과거 검사의 숫자를 이번 확인 수에 합치지 않았다.

## Owner 플레이

Unity Play를 중지하고 Assets/_UDT3/Scenes/GameFlow/04_InGame.unity를 다시 연 뒤 실행한다. 온보딩 또는 방문 한 곳에서 마지막 대사를 확인하면 원래 대화창과 대사가 남은 채 그 위에 선택 팝업이 뜨는지 본다. 문구를 읽기 쉬운지, 팝업이 본문을 가리지 않는지, 클릭/터치 뒤 다음 대사가 건너뛰지 않고 처음부터 나타나는지 확인한다.

Core에서는 상단 제목·중앙 지문이 그대로 보이면서 선택 팝업이 둘을 가리지 않는지 한 장면만 확인하면 된다. 전체13명/18Core/저장 시나리오를 다시 수동 검수하도록 요청하는 것은 아니다.

이전 검토안: https://app.notion.com/p/3f85072731a781eea1bbdb196ae0841e

기존dim70/입장·퇴장/데모 이미지 연결의 이전 적용 기록: https://app.notion.com/p/3f85072731a78151a7dfc1f9cc98c944

최신 Notion 구현·검수 정본: https://app.notion.com/p/3f85072731a7811ab2f2ea760c65a745
