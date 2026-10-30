# LIFE-03-01 — 재주 개인수련 승인·연결

**최신 UI15 PASS / Save8 유지:** 개인수련은 팝업 대신 중앙3행 카드 화면이다. 제목 B21 / XP·기력·피로 R17 / 기존 설명 R13. 체력·기민·재주를 한 화면에서 바로 선택하며 하단 활동 종류로 버튼을 사용한다. 기존 다음 페이지 안내를 대체한다. 격리12Play/119PNG·C# 오류/경고/감사 실패0. [검증 기록](PLAN-UI-15-RESULTS.md). 아래 문서는 이전 이력이다.

2026-09-20. 앞선 재주 개인수련1개 연결 및 `ACT_TRAIN_SELF_CRAFT_BASIC` 후보 설명에 대해 Owner가 “좋아. 다음 단계로 진행해보자.”라고 답변했다. 이 카드1개의 채택·실행 연결 승인으로 기록한다. 창의 수련 등 다른39개 후보의 일괄 승인으로 확대하지 않는다.

- Card: ACT_TRAIN_SELF_CRAFT_BASIC / TRAIN_SELF / 매듭·손기술 연습
- Primary: STAT_CRAFT / XP8. 기존 수련 자원 정책: 기력18, 피로+4, 금액0.
- 승인 v09 HTML의 train_craft 설명1개·결과7개를 그대로 연결한다. selectionKey train:train_craft는 기존 HTML 결정적 선택용 키이며 별도 Memory/Flag/Operation ID를 만들지 않는다.
- 기존 Practice 규칙의 횟수1/3/7, 능력24 승급, Seed 선택을 재사용한다. 새 대사·분기 작성은 계속 보류한다.
- Runtime/UI 규칙을 바꾸지 않고 Catalog와 자원 데이터로 연결한다. 기존 UI는 Catalog의 Stat을 읽어 재주 게이지도 표시한다. SaveVersion8 유지. 기존 세 카드와 과거 저장의 정산·이력은 그대로다.
- 현재 독립 생활 테스트에 연결하는 범위이며 촌장 온보딩이 완성된 신규 회차가 아니다.

## 검증

최종 attempt-03 전체6프로세스 Exit0·21Play·108PNG·컴파일 오류0/경고0·감사 실패0 PASS. 재주0/1/2/3/4회 완료 지점의 디스크 저장·복원, 네 수련 후13·잔여XP7, 타 Stat 불변, 자원 정산·중복 차단·완료 달력 ID 보존을 확인했다. 승인 HTML 결과7/7 원문 대조와 전체 결과24/24 경계 검사를 통과했다. 실제 Play의 재주 선택/달력 복귀/초안 비우기와3해상도 배치, 기존 C01 7Route·C02 4책임·생활 저장 재개/예정 사건 회귀가 PASS다. 제작 소스와 격리 검사 소스7개 해시가 일치한다. 증거: D:/CodexData/temp/UDT3-LIFE-03-CRAFT/attempt-03/, verification-summary.json, source-manifest.json. 출시 Player 빌드 검사가 아니라 Editor Play 검사다.

초기 attempt-01은 기존 감사 코드가 휴식을 세 번째 카드로 가정해 실패했다. 카드 추가로 잘못된 대상을 검사한 것이므로 휴식 Stable ID로 대상을 찾도록 수정했다. 실패 상태에서 다음 Play 단계로 진행하지 않았다. attempt-02는 새 카드3개가 한 페이지에 모두 보일 것이라는 감사 기대값에서 중단했다. 기존 팝업은 페이지당2개이므로 첫 페이지2개 검사를 유지하고 재주 선택/달력 복귀/초안 비우기 경로를 실제 Play 감사에 추가했다. 화면을 키우거나 기존 배치를 바꾸지 않았다.

## 플레이 확인

개인수련 → 팝업 하단 다음 → 매듭·손기술 연습을 선택한다. 기존 팝업의 페이지당2개 배치를 유지하므로 재주는 두 번째 페이지에 있다. 재주10·잔여XP0에서 네 칸 모두 재주 수련이면 최종 재주13·잔여XP7, 시작피로0이면 피로16, 시작기력100이면 잔여기력28, 금액 변화0이다. 기존 저장은 현재 재주/XP/피로에서 누적된다.

C01 재주16에는 수련7회, 재주28에는27회가 필요하다. 예정 C01 전24활동만으로 이 카드만 사용해28에 도달할 수 있다고 보장하지 않는다. C01 Gate·배치·XP를 변경하지 않는다.

## 변경 파일

Catalog·자원 asset2개와 기존 Editor 감사4개를 수정했다. 공통 Runtime/State/화면 코드 수정은 없다. 기존 UI14 색상 복귀 상태를 포함한 제작 UI를 이번 격리 검사에 사용한다.

- Assets/_UDT3/Data/System/ActivityPlanCatalog.asset
- Assets/_UDT3/Data/System/LifeResources_Prototype.asset
- Assets/_UDT3/Scripts/Editor/ActivityPlanCatalogAudit.cs
- Assets/_UDT3/Scripts/Editor/ActivityResultAudit.cs
- Assets/_UDT3/Scripts/Editor/HalfMonthPlanPlayModeAudit.cs
- Assets/_UDT3/Scripts/Editor/LifeResourceAudit.cs
