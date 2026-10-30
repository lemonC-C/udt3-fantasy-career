# LIFE-CORE-01 — 생활에서 기존 사건으로 진입하고 복귀

2026-09-19. Owner가 PLAN-02를 “좋아. 잘 되는거 같아. 다음으로”로 확인했다.
다음 한 기능은 **XP 처리가 끝난 생활 계획 → 기존 C01 수동 테스트 → 실제 완료 → 같은 생활 계획 복귀**다.

## 근거와 콘텐츠 범위

- [13-7 CURRENT Unity Production Workflow §12~14](https://app.notion.com/p/3db5072731a78134a85ceb67c604af19): 최소 생활 선택으로 능력 등이 변하고, 기존 사건에 진입한 뒤 생활 화면으로 복귀해야 한다.
- Owner는 신규 분기·대사 제작을 보류하고 시스템 연결을 우선하도록 지시했다. 완성된 C01 데이터와 UI를 그대로 검증 표본으로 사용한다.
- 실제 Catalog가 참조하는 `Assets/_UDT3/Data/CoreEvents/C01_Test.asset`을 사용한다. 비슷한 구경로 `Data/CoreEvent/C01_Test.asset`과 혼동하지 않는다.
- 버튼은 **기존 사건 연결 테스트 (수동)**다. 1년차3월에 자동으로 C01이 발생한다거나 실제 Seed Calendar 배치가 완성됐다는 뜻이 아니다.
- 새로운 대사·책임/Style ID·분기·Result·Memory ID는 만들지 않는다. C02의 미확정 영역은 연결하지 않는다.

## 실행 계약

1. 현재 반달4칸의 XP 처리를 모두 마쳐야 수동 진입할 수 있다. 전체 달력이 끝난 경우에는 진입하지 않는다.
2. 진입할 때 기존 계획·날짜·XP 영수증을 그대로 보관하고, 생활과 Core의 **같은 PlayerState 참조**를 공유한다.
3. 기존 `CoreEventRunner`의 선택·StatGate·Completion 규칙으로 C01을 진행한다. 성장한 능력은 실제 Gate에서 읽힌다.
4. 사건 중에는 생활 계획 선택·XP·다음 반달·초기화를 막는다.
5. `COMPLETE` 노드 + 해당 사건의 완료 Flag + 해당 EventMemory가 모두 있어야 복귀를 허용한다. 노드 위치만 바꿔 완료를 흉내 내지 않는다.
6. 복귀는 화면만 전환한다. 날짜나 계획을 재생성하거나 XP를 다시 지급하지 않는다.
7. 사건의 실제 Memory·JobEvidence·Style 기록은 메모리에 유지한다. 같은 테스트 세션에서 완료한 사건에 다시 진입할 수 없다.
8. 복귀 후 기존 다음 반달 버튼으로 계속 육성할 수 있다. 전체 초기화·Play 재진입 때는 방문 기록도 초기화한다.

## 디스크 저장 경계

기존 Runner는 Start에서 자동으로 Debug Save를 읽고, 선택·완료 시 같은 Save에 checkpoint를 쓴다.
이 경로를 그대로 생활 테스트에 붙이면 제작 Save를 덮어쓸 수 있으므로 **인스턴스별 메모리 실행 모드**를 먼저 구성한다.

- 새 Runner를 비활성 GameObject에 만들고 메모리 모드를 고정한 다음 상태를 연결한다.
- `TryAutoBoot`는 파일 경로/존재 조회 전에 메모리 모드를 확인한다.
- checkpoint 확정은 메모리 상태만 유지하고 FileStore/디스크 Coordinator로 들어가지 않는다.
- 컴포넌트의 메모리 모드는 초기화 실패·스크립트 재로드에도 유지되어 디스크 fallback을 하지 않는다.
- 기존 Bootstrap Runner는 기본 디스크 경로를 그대로 사용한다. C01/C02 디스크 Save/Resume 회귀를 별도로 수행한다.
- Core UI를 해당 Runner에 명시적으로 연결한다. 연결한 Runner가 없어졌다고 다른 Runner를 전역 검색하지 않는다.

RunState에는 저장 필드를 추가하지 않는다. 기존 Player를 받는 초기화 overload만 추가하여 **SaveVersion3**을 유지한다.
Core RunState의 기존 debug halfMonthIndex=0을 실제 생활 날짜로 재해석하지 않는다. 생활 날짜와 방문 복귀 위치는 메모리 조율자가 보유한다.

## 구현 경계

이 단계는 생활↔사건 연결 한 기능이다. 생활 진행의 디스크 저장·중간 재개, 비용·피로·기력·회복, 자동 사건 일정, NPC 새 대사, 새 C02 분기는 아직 포함하지 않는다.
능력100 초과 XP 정책은 여전히 별도 Owner 답변 대기이며 기존 차단을 유지한다.
기존 C01의 Memory와 선택 기록이 저장되는 것은 이번 Play 메모리 범위다. 게임 종료 뒤 기록 복원까지 완료했다고 설명하지 않는다.

## 검증 기준

- 32XP의 체력13·잔여7을 유지한 채 진입·복귀, 다음 반달32XP 후16·잔여10.
- C01 기존7 Result Route를 메모리 실행으로 완료, 디스크 기존7 Route 및 C02 책임4 Branch도 회귀.
- 중복 진입·미완료 복귀·반복 복귀·사건 중 생활 조작 차단.
- 실제 책임·Style 선택과 Completion으로 EventMemory/JobEvidence/Style 각각1회 기록.
- 원래 날짜·계획·XP 처리 개수 유지, C02·비관련 자원 불변.
- 기존 Save가 존재하는 경우에도 메모리 모드가 읽거나 덮어쓰지 않음.
- 실제 Unity Plan/Core UI 전환과 완료/복귀 버튼, Play 재진입 초기화.
- 제작 Save main/tmp/bak·정본 콘텐츠·Bootstrap 불변.

메뉴는 **UDT3 > Play Tests > 반달 활동 계획 테스트 실행**을 유지한다.
결과는 `LIFE-CORE-01-RESULTS.md`에 기록한다.
