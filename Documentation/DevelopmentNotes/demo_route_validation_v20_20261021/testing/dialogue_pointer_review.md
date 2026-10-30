# 정상 대사 반복 입력 도구 검토

작성자는 원본/clone Editor를 조작하지 않았고 command.json을 쓰거나 도구를 실행하지 않았다. 입력 담당자는 기존 UI 검수 담당자 한 명이다.

`prepare_gui_helper.py`는 clone의 Editor 도구를 생성하는 준비 스크립트이므로 Play 도중 다시 실행하면 안 된다. 반복 입력을 위해 이 스크립트나 생산 입력 가드를 바꿀 필요는 없다. 기존 하네스의 `mouse-click`은 실제 InputSystem mouse down→최대5초 hold→up→후속 프레임이며, 실제 창 소유권/포커스 검사를 유지한다.

`advance_chief.py`는 legacy `IsVisitTextComplete`로 hold를 결정한다. 편집 원고가 활성화된 대사는 별도의 CommonDialoguePlayback→PrologueScreenView가 소유하므로, 이미 수집하는 `prologueComplete`·`prologueTransitioning`·page/reading을 우선 쓰면 불필요한 짧은 클릭과 IPC 왕복을 줄일 수 있다. 일반 방문에도 같은 차이가 있다. 플레이 시간이나 글자 수를 강제 변경할 필요는 없다.

제안 파일 `advance_dialogue_limited.py`는 기본 실행 시 현재 상태를 읽고 다음 동작 제안만 출력한다. 실제 입력은 단독 입력 담당자가 명시적으로 `--dispatch`를 줄 때 기존 route_client만 사용한다. 다른 반복 스크립트/직접 IPC 쓰기를 먼저 중지해야 한다. 서로 다른 드라이버의 동시 사용을 이 파일이 허용하거나 해결하는 것은 아니다.

- 기존 foreground/typing/transition guard를 기다린다. 창 포커스를 자동으로 뺏거나 가드를 완화하지 않는다.
- 첫/둘째 선택, 일반 선택/상점/확인 UI, 친밀/의뢰 공지, 저장 실패, 게임 오류, 다른 씬 앞에서는 멈춘다.
- 자동으로 선택·공지 ACK·계획 편성·최종 결과 계속하기를 하지 않는다.
- `--allow-result-next`를 명시했을 때에만 중간 Results의 실제 활성 `다음` 버튼을 raycast pointer로 누른다. `계속하기`에서는 멈춘다. 이 옵션을 쓰지 않으면 모든 방문 결과에서 담당자 검토를 기다린다.
- x/y는 담당자가 이미 화면으로 확인한 렌더 좌표를 직접 지정한다. 그 자리에 native Button이 있으면 생 입력과 클릭 중복을 피하려고 멈춘다.
- 입력마다 기존 transport가 command/result/status를 기록한다. IPC 타임아웃/파일 충돌은 재입력하지 않고 예외로 멈춘다. 같은 명령을 수락했는지 모르는 상태에서 새 UUID로 반복하지 않는다.

사용 예시의 X/Y는 담당자가 검증한 실제 좌표로 대체한다.

`python advance_dialogue_limited.py visit --scope visit --x X --y Y`

위 명령은 읽기 전용 계획 확인이다. 단독 입력 담당자가 이를 확인하고 다른 드라이버가 종료됐음을 확인한 뒤에만 `--dispatch`를 추가한다. 이번 작성자는 두 명령 모두 실행하지 않았다.

이 도구의 성공 종료는 게임 검증 PASS가 아니다. 선택·결과·영수증·화면 증거의 판정은 계속 담당자가 수행한다.
