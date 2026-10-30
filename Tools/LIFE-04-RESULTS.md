# LIFE-04 — 일정·조건에 따른 C01 연결 검증 결과

2026-09-20. Unity6.6 / 6000.6.0f1. **PASS**, SaveVersion5 유지.

## 적용된 흐름

생활 테스트는 1년차3월전반부터 반달마다 네 활동을 처리한다. 정본의 **1년차5월후반·24번째 활동**까지 확인한 다음 `다음`을 누르면 기존 C01로 진입한다. 사건 전에 날짜가 넘어가지 않는다. 실제 C01을 완료하고 생활로 돌아오면 같은5월후반의 계획·영수증·성장·자원을 유지한다. 이후 `다음`에서6월전반의 빈 계획으로 이동한다.

`Core/LifeCoreScheduleDefinition.cs`와 `Data/System/LifeCoreSchedule_Test.asset`이 기존 Event/Window/Flag 참조와 날짜를 제공한다. `Runtime/LifeCoreScheduleResolver.cs`는 이 데이터를 읽어 진입 가능 여부를 판단한다. `Debug/LifeCorePlayTest.cs`와 `HalfMonthPlanPlayTest.cs`가 결과 확인·사건 진입·복귀·다음 날짜 버튼을 연결한다. 공통 Runtime에 C01 전용 날짜나 ID를 넣지 않았다.

독립 U8 테스트에서 승인된 프롤로그 이후 맥락은 씬 설정으로 제공한다. `FLAG_PROLOGUE_COMPLETE`를 실제 RunState나 Memory에 생성하지 않는다. 정식 온보딩 구현을 완료했다고 간주하지 않는다.

잘못된 일정·선행조건 누락·예정일이 지난 미완료 필수 사건은 날짜를 넘기지 않고 차단한다. 실제 graph에서 미완성 선택·누락된 연결/Operation·순환·Completion payload 부재를 검사한다. C02의 미완성 후반을 자동으로 시작하지 않는다.

## 실제 검증

증거: `D:/CodexData/temp/UDT3-LIFE-04/attempt-01/`.

- 다섯 Unity 프로세스 모두 Exit0. C# 오류0·경고0, 감사 오류0.
- Foundation에서 정본 날짜·24개 실제 활동 영수증·미완료4슬롯·빠른 진입·선행조건 누락·기한 경과·중복 일정·미완성 C02 거부 PASS.
- 실제 Play에서 체력2회·기민1회·집휴식1회를6반달 실행했다. 마지막 결과 연출 전 진입과 직접 다음 날짜 우회를 차단했다.
- 24활동 후5월후반의 `다음`으로 실제 C01 opening 진입·저장 PASS. Play 종료 후 두 번째 실제 Play에서 같은 opening·같은 Player·같은 계획 복원, Node Operation 재적용 없음 PASS.
- 기존 C01 C 경로의 실제 완료·기억·직업 근거·방식 기록 각각1회, 같은5월후반 복귀, 이후6월전반 이동, 중복 진입/복귀/지난 버튼 요청 거부 PASS.
- 생활6반달 후 체력19·잔여XP8, 기민15·잔여XP4,60G·기력40·피로0을 확인했다. Core 복귀 후 그대로 유지하며 다음 반달에서 기력만100으로 갱신했다.
- 기존 C01 7 Route·C02 책임4개·정산·120반달·한 화면 UI·순차 게이지·Bootstrap 회귀 PASS.
- 실제4회 Play의 생활 저장/재개, 실제 파일 교체 실패 후 재시도, Core 복귀 저장 실패 후 실제 script reload, 중복 XP/자원/Evidence 방지 회귀 PASS.

현재 감사 소스와 제작 소스의 Scripts·System Data·테스트 씬 해시가 일치한다. 제작 Core 슬롯의 사전 SHA256도 유지됐다. 원본 Unity를 조작하지 않았고 제작 생활 슬롯은 아직 없다. 통과 소스는 `D:/CodexData/temp/UDT3-LIFE-04/Source-after/`에 보관했다.

PNG62장: 기존 계획 화면55장·달력1장·자원 재개3장·자동 일정3장. 자원 재개,24활동 완료,6월전반 화면을 직접 확인했다. 렌더링과 실제 UI 동작 메서드의 검증이며 모든 동작을 OS 마우스로 클릭했다는 뜻은 아니다.

## 아직 남은 범위

LIFE-01 저장·LIFE-02 자원·LIFE-04 C01 일정 연결은 통과했다. LIFE-03 추가 활동은 신규 Card Stable ID 승인 대기다. 현재 실제 실행 카드는 기존3개이며, 최소 확장인 재주/창의2개 ID의 연결표를 `LIFE-03-ACTIVITY-OWNER-REVIEW.md`에 제시했다.

모든8종 활동·전체 Core20·Seed 배치·정식 온보딩·출시 버전의 완료를 뜻하지 않는다. 능력100 초과 XP 정책은 기존 Owner 결정 대기 그대로 유지한다. 새 대사·분기·Notion 수정은 하지 않았다.
