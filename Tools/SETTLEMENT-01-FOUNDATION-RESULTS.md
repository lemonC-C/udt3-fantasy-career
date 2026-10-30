# SETTLEMENT-01 — 승인 전 현재 능력 계산 기반

2026-09-19. **순수 계산 기반 PASS / XP 저장·상한 정책 Owner 답변 대기**.
실제 XP 반영 및 정산 완료 기능이 구현됐다는 뜻이 아니다.

## 변경

`StatGrowthCalculator.EvaluateFromProgress(value, progressXp, awardedXp)`를 추가했다.
현재 능력의 누적 임계 XP + 단계 진행 XP + 새 XP를 계산하여 능력·현재 단계 진행량·상한 초과량을 반환한다.
PlayerState.xp를 읽거나 수정하지 않는다. 결과는 정책 선택 전 수학적 계산이다.

- 13 / 진행7 + 8 → 14 / 진행6.
- 99 / 진행51 + 8 → 100 / 상한 초과7.
- 100 / 산술 초과7 + 8 → 100 / 산술 초과15.
- 마지막 예시는 보관 정책 승인이 아니라 초과량 계산의 독립 검증이다.

## 검증

Unity6000.6.0f1 격리 프로젝트에서 `UDT3.EditorTools.StatGrowthAudit.ExecuteWithRegression`을 실행했다.

- 현재 진행에서의 성장·0XP·분할 합산·입력 순서 독립: PASS.
- 잘못된 능력·음수·임계 이상 비정규 진행량 거부: PASS.
- 큰 입력 및 합계 overflow 거부: PASS.
- PlayerState 읽기 fixture·Save 파일 불변: PASS.
- 기존 성장·Catalog·계획·Calendar·C01 7경로·C02 4책임 분기 회귀: PASS.
- 종료코드0, C# 컴파일 오류·경고·Exception·Audit Fail0.

증거: `D:/CodexData/temp/UDT3-Settlement-01/foundation.log`, `foundation-exit-code.txt`, `log-summary.json`.
정적 검사와 격리 batch 검증이며, 이번에는 UI를 수정하지 않아 Play 화면 검사를 반복하지 않았다.
Unity 시작 시 기존 Licensing access-token 진단 뒤 라이선스 복구가 성공한 환경이다.

기록한 소스280개 중 예상한 계산기·감사 코드2개만 변경되었다.
PlayerState·StatStateEntry·RunState·UI·데이터·저장 파일은 변경하지 않았다. SaveVersion3 유지.
제작 Save/.tmp/.bak의 존재와 SHA-256 불변은 `protection-result.json`에 기록했다.

## 다음 조건

[SETTLEMENT-01-OWNER-REVIEW.md](SETTLEMENT-01-OWNER-REVIEW.md)의 잔여 XP 의미와100 초과 XP 처리 선택 후
XP 쓰기·계획 슬롯 중복 방지·다음 계획 누적·Unity 실행 화면을 연결한다.
답변 전에는 후보를 승인값으로 간주하지 않는다. 기력·피로·날짜·생활 저장 계약은 이 승인에 포함하지 않는다.
