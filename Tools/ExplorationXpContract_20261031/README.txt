탐방 XP·보상 계약 검토 / 2026-10-31

상태: REVIEW_VERIFIED_NOT_APPROVED_NOT_APPLIED. Assets·Owner 저장·공개 사이트·빌드 변경 없음.
기준 커밋: 2ae46d0017d41e4ddbc77d4e519b0a024ed79a27, 생산 Save25.

원본 프로젝트: D:/unity/project/UDT3/UDT3
감사 전용 복제본: D:/Temp/UDT3TrustQuestAudit_20261020
검토 산출물: D:/unity/project/UDT3/Review/exploration_xp_contract_20261031
저장소 사본: Documentation/Review/exploration_xp_contract_20261031

재현 순서
1. 복제본이 현재 기준 소스/데이터로 준비되고 실행 중이 아닌지 확인한다.
   회사 UDT3_AutomatedAudit·제품 C02ResponsibilityConfirm 전용이다.
2. run_current_probe.ps1 실행 후 actual-api-probe.json PASS를 확인한다.
   실제 현재 정책의 이동/휴식/전투/조기귀환/기절/정산/JSON/생활복구 점검이다.
   후보 XP는 출력에서만 비교한다. Native UI를 클릭하는 검수가 아니다.
3. mechanics_audit.py, independent_calculate.py, independent_actual_verify.py 실행.
4. build_review.py 실행. 브라우저 검수는 node validate_review.cjs.
5. finalize_audit.py로 생산574파일 불변과 독립 결과의 원본SHA를 확인하고
   감사 도구와 보고서만 비공개 개발 저장소에 복사한다.

원래 완성된 저장·중간 탐방의 XP 정책은 바꾸지 않는 후보이다. 향후 구현 시
Save26 이행, 정책/이동/진입능력/기간 영수증, 양쪽 저장 경계 교차검증,
기존 Core feature 도입25 경계·지급 영수증 보존 검수가 필요하다.

probe-iteration-notes.txt에 감사 도구의 잘못된 출발점 가정과 수정 이력을 남겼다.
RunSeed0의 통제 결과이며 자연 플레이 빈도·승률·재료 가치의 추정이 아니다.
공개 데모는 업데이트하지 않는다. 새 공식은 별도 정책 검토 후 구현한다.
