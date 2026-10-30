# 촌장 대화 입력 · 씬/BGM 전환 · 14포인트

2026-10-07 사용자 요청을 반영했다. 기존 승인 원문과 저장/보상 규칙은 유지한다.

## 대화 넘기기

근거: Tools/VisitPointer_20261004/IMPLEMENTATION-REPORT.md 및 기존 HalfMonthPlanPlayTest.DialoguePointer/TextReveal.

- 촌장 온보딩도 화면 전체 마우스/주 터치의 누름→뗌 한 쌍으로 진행한다. 버튼 배경을 없애고 기존 위치의 ‘다음’ 글씨만 남긴다.
- 기존 타이핑·홀드 가속 처리를 공유한다. 글자가 완성되기 전에 누르기 시작한 입력, 누름 없는 뗌, 중복 뗌, 취소/화면 밖 터치, 선택지 배경 입력은 진행하지 않는다.
- 선택지 버튼은 유지한다. 선택한 입력의 release가 응답 첫 줄을 건너뛰지 않는다.
- 씬의 검은 페이드 동안 대화 입력과 타이핑 진행을 차단한다.
- 비선택 노드의 마지막 문장을 넘기면 다음 노드로 바로 연결한다. 예전의 빈 대화 패널에서 한 번 더 누르는 단계를 제거했다. 마지막 문장 이후 완료를 저장하며 온보딩의 비용·일반 대화 보상은 추가하지 않는다.

## 화면과 BGM

- 기본 화면 페이드 아웃3초 / 페이드 인1초.
- FlowSceneController.Load가 화면 전환 시작과 함께 BGM3초 페이드 아웃을 시작한다.
- 새 씬 Start에서 음악을 무음으로 대기시킨다. 1초 후 해당 씬의 선택된 BGM을3초에 걸쳐 페이드 인한다.
- 화면 전환 중 반복되는 음악 요청은 다음 곡만 예약하며 outgoing fade를 덮어쓰거나 delay를 매 프레임 다시 시작하지 않는다.
- 같은 음악을 사용하는 타이틀/생성 화면은 일시정지한 트랙을 이어 재생할 수 있다. 서로 다른 곡이 Inspector에 지정돼 있으면 그 개별 설정을 우선한다. 사용자가 지정한 AudioClip/음량을 변경하지 않았다.
- 같은 타이틀 씬의 이어하기 확인 패널은 화면만 전환하고 타이틀 음악을 유지한다. 실제 이어하기로 InGame 씬에 진입할 때 화면/BGM 페이드 및 지연을 적용한다.
- Inspector: 각 씬 FlowSceneController의 screenFadeOut, screenFadeIn, bgmStartDelay, bgmFadeIn. 기본값은3/1/1/3이다. 테스트하려면 Stop 후 값을 수정하고 Play한다.

## 글씨 크기

- 본편 Title 패널의 기존 크기는 유지한다. 같은 씬의 별도 이어하기 확인 패널은14포인트다.
- 캐릭터 생성·프롤로그·생활·NPC 대사/선택·Core·기억 전투 등 런타임 UI 스타일을14로 맞췄다. GameFlow의 실제 uGUI Text도14이며 best-fit 축소를 끈다.
- 생활/코어의 긴 문구가 자동으로11포인트 등으로 내려가던 축소 처리를 제거했다. 글꼴 파일·역할 배정은 변경하지 않았다.
- 1~4개 활동 카드도 충분한 설명/비용 공간을 갖게 기본 높이를 늘렸다. 폰트를 줄여 겹침을 감추지 않는다.
- Boot Sprite 로고의 Rect 크기/Scale은 기존 Inspector 설정을 따른다. 텍스트 대체 로고만14로 맞췄다.
- SplitFlowSceneBuilder로 새로 생성하는 비타이틀 씬에도 같은 글씨 정책을 적용한다.

## 실제 검증

- FlowPresentationPlayAudit PASS,108검사: 새 게임/생성 및 이어하기/생활의 화면3초out, BGMout, 새 씬 첫1초무음 및3초gain ramp, 촌장 mouse/touch 입력/잘못된 입력 차단/선택 응답 보호/검은 페이드 잠금, 비타이틀 uGUI 및 생활 GUIStyle14 확인.
- 생성 화면은 실제 지정 MP3로 검증했다. InGame BGM이 미지정인 검증 환경에서는 disposable Play 인스턴스에만 기존 start MP3를 넣어 delay/ramp를 확인했다. 본 프로젝트의 음악 배정은 수정하지 않았다. 이는 실제 AudioSource/gain 검사이며 사용자 스피커 청취나 물리 모바일 기기 테스트를 의미하지 않는다.
- ChiefOnboardingPlayAudit 회귀 PASS:9경로608검사. 비용·관계·일반 대화 보상 없음 및 완료 전/후 디스크 복원 유지.
- FirstWorkPlayAudit 회귀 PASS: 정상/부재/타 NPC3경우, 반복·저장 재개·중복 지급 차단. 추가로 WORK/LEARN/TRAIN_SELF picker를 실제 렌더링하여14포인트 카드 설명·잠금·비용이 겹치지 않는지 검사했다.
- 최신 근거: flow-presentation-validation.json, flow-presentation-final.log, chief-after-presentation.log, work-after-presentation.log, chief-dialogue-current-input.png, work-picker-font14.png.
- 저장 삭제나 기존 회차의 자원 초기화는 필요하지 않다. 글꼴/입력 스크립트 반영은 Play를 종료 후 다시 시작해 확인한다.
