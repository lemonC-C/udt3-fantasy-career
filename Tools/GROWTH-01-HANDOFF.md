# GROWTH-01 — 확정 계획의 성장 계산·미리보기

2026-09-19 Owner의 “좋아. 다음단계로 가자.”에 따라 PLAN-01 다음 기능을 진행한다.
최소 단위는 CURRENT에서 확정된 XP와 성장식을 Unity에 연결하는 것이다.
미확정 비용·기력·피로 수치를 채워 실제 활동 실행 전체를 완성한 것으로 처리하지 않는다.

## 다시 확인한 정본

| 값 | 적용 | 근거 |
| --- | --- | --- |
| 능력 시작 10·상한 100 | 순수 계산의 경계 | 03 CURRENT IMPLEMENTATION OVERRIDE, 03-7 P0 BALANCE LOCK |
| `NextXP(S)=8+floor((S-10)/2)` | 다음 능력 +1 비용 | 동일 |
| 수련 Primary XP 8·혼자 쉬기 0 | 기존 승인 카드에 8/8/0 입력 | 동일 |
| 반복 자체로 XP를 감산하지 않음 | 반복 카드도 각 XP 합산 | 03 §7 CURRENT |
| Routine은 JobEvidence를 직접 주지 않음 | Job/Style/Memory 쓰기 없음 | 03 §7 CURRENT, 03-6 |
| 누적 XP 100/250/450/700/1000/1350/1750/2200/2700 | 능력 20/30/40/50/60/70/80/90/100 Anchor | 03-7 P0 BALANCE LOCK |

소스:

- [03. 능력치·활동·성장·해금 구조](https://app.notion.com/p/3d65072731a781d2bc19fb92bca46462)
- [03-7. P0 BALANCE LOCK](https://app.notion.com/p/3d65072731a7815db452e26b753858d7)
- [03-6. CURRENT NUMERIC SOURCE](https://app.notion.com/p/3d65072731a78184acb2cc5b072b7a6f)
- [03-8. 활동 연결 CURRENT](https://app.notion.com/p/3d85072731a7816398c5f6d8333ba53d)
- [13-7. Production Workflow §12](https://app.notion.com/p/3db5072731a78134a85ceb67c604af19): 작은 생활 루프에서 결과로 Gold/피로/능력치/Familiarity 중 일부 변화부터 구현 가능.

Notion은 읽기만 수행했다. 문서의 과거 예시·CANDIDATE 지시는 현행 승인으로 간주하지 않는다.

## 구현

- `StatGrowthCalculator`: 총 XP로 능력·현재 단계의 진행 XP·다음 +1 비용·상한 초과량을 계산하는 순수 함수.
- `PlanGrowthPreviewCalculator`: 외부 카드 조회 함수를 받아 각 칸의 XP를 해당 Stat에 합산한다. 특정 활동·Stat ID를 공통 계산기에 넣지 않는다.
- `ActivityPlanCatalog`: 승인된 두 수련과 집 휴식 카드의 `primaryXp`만 추가한다. 활동 실행 스키마 전체를 LOCK하지 않는다.
- `HalfMonthPlanPlayTest`: 확정 계획에서만 계산 결과를 표시한다. 재편집 시 미리보기를 숨기고, 다시 확정하면 새 계획으로 계산한다.

미리보기는 **능력 10·XP 0에서 해당 반달 계획만 계산**한다. 실제 PlayerState를 읽거나 쓰지 않는다.
계산을 여러 번 조회해도 XP가 추가되지 않는다. 반환 결과는 입력 계획·다른 반환 결과와 독립적이다.
집 휴식은 성장 XP 0으로 계산하며, 회복을 실제 적용했다고 표시하지 않는다.

## 검증할 기준 예시

| 계획 | 예상 성장 |
| --- | --- |
| 체력 수련 4회 | 체력 XP32 → 능력13, 진행 XP7/9 |
| 체력 수련 2회 + 기민 수련 1회 + 집 휴식 1회 | 체력 XP16 → 12, 기민 XP8 → 11 |
| 집 휴식 4회 | 성장 XP0, 성장 대상 없음 |

## Canon Handoff Gap — 실제 정산 전에 남은 계약

1. **활동 강도 예산:** 기본 기력·각 카드 기력 비용·반달 갱신 규칙이 미확정이다. 03-6의 100은 예시다.
2. **지속 피로:** 개인수련 +4·집 휴식 −50 등은 03-7 §7과 03-6에서 후보로 남아 있다. 범위 제한·고피로 영향·능력에 따른 부담 완화도 구체 계약이 필요하다.
3. **XP 저장 의미와 상한:** 기존 `StatStateEntry.xp`를 현재 단계 진행량으로 사용할지 누적량으로 사용할지 명시적인 저장 계약이 없다. [11-3 Runtime Data Contract CANDIDATE §3-2](https://app.notion.com/p/3d85072731a781c399a7ff75c36a2543)는 100 이후 overflow 정책을 별도 결정한다고 명시한다.
4. **실제 실행 및 저장 경계:** 한 칸씩 결과를 확인할 때와 한 반달 종료 때의 commit·중복 반영 방지·저장/재개 경계를 정해야 한다. 기존 HalfMonthPlan의 확정은 실행 완료가 아니다.

계산기의 `XpBeyondCap`은 수학적으로 남은 양이다. 버림·보관·전환 중 어느 정책도 승인하거나 실행하지 않는다.
`XpIntoCurrentValue`의 cap 시 0 역시 표시 계산 결과이며 기존 Save의 `xp`를 0으로 쓰라는 뜻이 아니다.

이번 기능은 이 Gap을 우회해 실제 정산을 확정하지 않는다. 신규 Stable ID, 비용·피로 임시값,
기존 Save 변환, 온보딩 완료 Flag, 날짜 진행은 추가하지 않는다. SaveVersion은 3이다.

## 테스트 및 전달

메뉴는 기존 **UDT3 > Play Tests > 반달 활동 계획 테스트 실행**을 그대로 사용한다.
네 자리를 채워 계획을 확정하면 성장 미리보기가 표시된다.
자동 검증은 `Tools/Run-PlanPlayTestAudit.ps1 -IncludeGrowthAudit`로 성장 산술·계획·실제 Play·기존 Calendar/C01/C02를 순서대로 수행한다.

최종 검증 결과는 `GROWTH-01-RESULTS.md`에 기록한다.
