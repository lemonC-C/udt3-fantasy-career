# LIFE-01 — 생활 RunState 저장·이어하기

2026-09-20. **PASS**. 최종 검증은 `LIFE-01-RESULTS.md`에 기록했다.

## 범위

생활 달력·초안 네 칸·계획 확정·활동별 고정 XP 입력·반영 영수증·다음 처리 위치를
기존 RunState에 포함한다. 생활과 C01은 같은 Player/Memory/Relation/Evidence 상태를 공유한다.
복원은 이미 지급한 XP나 Core Node Operation을 다시 실행하지 않는다.

저장 구조가 실제 변경되어 SaveVersion은 4다. 버전 3은 기존 필드를 그대로 유지하며
메모리에서만 4로 변환한다. 기존 파일을 읽었다는 이유로 덮어쓰지 않는다.
버전 3의 디버그 halfMonthIndex로 생활 이력을 추정하지 않는다.

## 저장과 재개

- 같은 RunStateJsonSerializer/RunStateFileStore의 임시 파일·원자 교체 경로를 사용한다.
- 생활 테스트는 `UDT3_DebugSave/life_slot0.json` 슬롯을 사용한다. 기존 Core 테스트의
  `u2_debug_slot0.json`은 유지한다. 서로 별도의 Player 사본을 저장하는 방식이 아니라,
  생활 회차 하나의 RunState에 생활과 사건 상태를 함께 담는다.
- 슬롯 배치·비우기·계획 확정/재편집·XP 한 칸 반영·반달 이동을 자동 저장한다.
- Core 진입과 실제 완료 후 복귀를 저장한다. Core 내부는 기존 책임/Style/Stat/Completion
  확정 체크포인트를 유지한다. 대화 이동이나 Style Anchor 진입만으로 저장 위치를 바꾸지 않는다.
- Play 재실행은 저장된 계획과 현재 활동 기록을 복원한다. 현재 활동의 게이지 연출은 다시 볼 수
  있지만 경험치는 재지급하지 않는다. 대사는 마지막 확정 Core 체크포인트에서 재개한다.
- 저장 실패 시 처리한 메모리 상태를 보존하고 입력을 막는다. 재시도는 같은 상태를 기록할 뿐
  XP·Memory·Evidence를 다시 적용하지 않는다. 잘못된 복원 데이터는 기존 파일을 유지한 채 차단한다.
- 새 생활 회차의 Gold는 CURRENT 60G다. 기존 잔액을 60G로 보정하지 않는다.

## 이번 네 단계의 남은 경계

이 저장 구현은 자원 정산·활동40후보 승인·사건 자동 발생 전체가 끝났다는 의미가 아니다.
다음 자료에서 이미 승인된 구현 범위와 실제 추가 승인 대상을 구분한다.

- [LIFE-02 경제 검토](LIFE-02-ECONOMY-OWNER-REVIEW.md)
- [LIFE-03 활동 검토](LIFE-03-ACTIVITY-OWNER-REVIEW.md)
- [LIFE-04 사건 검토](LIFE-04-EVENT-OWNER-REVIEW.md)

13-7과03-6이 허용한 기력·피로 등 세부 수치는 명시적인 프로토타입 설정으로 조정할 수 있다.
독립 생활 테스트의 프롤로그 이후 맥락도 기존 승인 범위다. 이를 정본 수치나 실제 프로로그 완료
기록으로 위조하지 않는다. 신규 Book/Trigger/Memory ID와 C02 Style/Completion은 보호한다.

## 검증 실행

`Tools/Run-PlanPlayTestAudit.ps1 -IncludePersistenceAudit`는 격리된 Unity 프로젝트에서
기존 회귀 → 생활/계획 Play → 달력 Play → 저장 재실행 Play를 순서대로 실행한다.
기존 메모리 검증에는 `-udtLifeMemoryAudit`를 명시하여 기존 초기화 테스트 계약을 유지한다.
새 저장 Play 감사는 이 인자 없이 실제 생활 저장을 사용한다.

Owner에게는 네 단계가 준비되기 전 플레이 테스트 완료를 요청하지 않는다.
