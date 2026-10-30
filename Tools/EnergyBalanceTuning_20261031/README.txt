2026-10-31 기력·피로 조정 후보 비교

상태: 계산 및 독립 검산 완료. 게임 미적용, Owner 자연 플레이 검수 전.
7안 × 28경로 = 196경로 / 17,248활동 / 4,312반달 계획.
독립 수식 422,416검사 PASS. 결과 화면 브라우저 15검사 PASS.

원본 게임의 기력예산100/80/50/20, XP·임금·수업료·해금·Save24는 변경하지 않았다.
자원 비용과 피로·회복만 검사 clone의 입력으로 덮어쓴 가상 후보들이다.
계절 이벤트 HOLD와 공개 데모를 유지한다. Owner 개인 저장은 사용하지 않았다.

도구
- prepare_tuning.py: 검증된 FirstYearBalanceAudit를 바탕으로 clone 전용 검사기를 생성한다.
- Executed/EnergyBalanceTuningAudit.cs: 실제 실행한 후보 비교 엔진 검사 소스.
- independent_verify_tuning.py: 원본 리소스와 별도 후보 선언·수식으로 원장을 재계산한다.
- constraint_frontier.py: 4칸의 2,376개 구조상 유효 순서와 예산/소지금112조건을 비교한다.
- build_review.py: 검증된 수치에서 HTML·CSV·요약과 재현용gzip을 생성한다.
- validate_review.cjs: 비교 화면의 상호작용·데스크톱·모바일 폭을 확인한다.

검사 도구는 기존 D: 작업 경로와 Unity 검사 clone을 사용한다. 새 환경에서는 경로와
clone 준비를 먼저 확인한다. 생산 프로젝트에 검사기를 넣지 않는다.
원본6안의 suite.json과 추가 보완안의 refined_suite.json을 구분한다.
새 후보 없이 기존 검사 원장으로 보고서만 다시 생성할 수 있다.

백업 결과: Documentation/Review/energy_balance_tuning_20261031
원장 variant_models_*.json은 각각 동명의 .json.gz로 압축해 보관한다.
해제한 JSON SHA는 final_receipt.json 및 independent_tuning_verification.json과 같다.
이전 기준선의 models.json도 first_year_balance_20261031/models.json.gz에서 해제한다.
source_manifest.json은 사용한559원본의 SHA를 기록한다.

해석 범위: 실제 온보딩8활동 이후 통제 서비스 모형88활동이다.
196회 자연 UI 완주나 전체5년·모든 의뢰·탈진 후 체감 검수 완료를 뜻하지 않는다.
세부 가정·추천 이유·남은 공백은 HTML 및 기력피로_정밀비교_보고서.txt를 따른다.
