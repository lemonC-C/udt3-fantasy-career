# PLAN-01 공통 계획 코드 — 검증 결과

2026-09-18. **공통 계획 코드와 기존 기능 회귀 PASS. 활동 콘텐츠·Plan Play 화면은 승인 대기.**

## 구현

신규 `Assets/_UDT3/Scripts/Runtime/HalfMonthPlan.cs`는 정본 활동 ID를 정의하지 않고,
슬롯 수와 외부 catalog 조회 함수를 받아 선택·교체·삭제·확정·재편집을 처리한다.
확정본은 배열 복사 후 읽기 전용으로 감싼다. 확정 시와 확정본 조회 시 catalog를 다시 검사한다.
오류나 미완성 계획을 거부해도 기존 선택을 보존한다.

확정은 계획 구조가 완성됐다는 의미다. 해금·Gold·기력 조건을 통과한 실행 허가가 아니다.
날짜 전진·XP·피로·Gold·Memory·JobEvidence·실제 저장은 연결하지 않았다.
RunState와 SaveVersion은 변경하지 않았으며 현재 버전은 3이다.

신규 Editor 감사의 `@audit-only/...` 문자열은 메모리 안의 기술 표본이다.
실제 활동 asset·Registry·Save에서 사용할 콘텐츠 ID를 등록한 것이 아니다.
후보 ID는 `Tools/PLAN-01-CONTENT-APPROVAL.md`에만 있으며 승인을 기다린다.

## 실행 환경

- Unity 6000.6.0f1, Windows, batch Edit Mode.
- 격리 프로젝트: `D:/CodexData/temp/UDT3-C02-03/Project`.
- 회사명 `UDT3_AutomatedAudit`, 제품명 `C02ResponsibilityConfirm` 확인 후 실행.
- 원본 프로젝트를 배치 실행하지 않았으며 기존 사용자 Editor도 종료하지 않았다.
- `Tools/Run-PlanFoundationAudit.ps1`을 구문 검사하고 실제 실행했다.
- 이 실행은 Plan Play 화면·물리 클릭·모바일 빌드 검사가 아니다.

## 검사 결과

| 검사 | 결과 |
| --- | --- |
| 새 Runtime·Editor 코드 Unity 컴파일 | PASS |
| 빈 계획·1~3칸 계획 확정 거부 | PASS |
| 반복 배치·교체·삭제·슬롯 순서 유지 | PASS |
| 잘못된 인덱스·빈 ID·unknown ID 거부 후 상태 보존 | PASS |
| ID의 대소문자·앞뒤 공백을 임의 보정하지 않음 | PASS |
| 확정 후 변경·이중 확정 거부 | PASS |
| 다시 편집·재확정·선택 보존 | PASS |
| 확정본 직접 수정 차단·이후 편집과 독립성 | PASS |
| 선택 후 / 확정 후 catalog 변경 재검사 | PASS |
| 대체 슬롯 수 1·7, 신규 인스턴스 초기화 | PASS |
| 기존 달력 120반달 왕복·480자리·경계·대체 설정 | PASS |
| C01 7경로·C02 책임 4경로 | PASS |
| C02 JobEvidence 중복 방지·디스크 Save/Resume | PASS |
| C01 보존·C02 미완료·Style/발견 상태 임의 생성 없음 | PASS |
| 기존 Assets/Packages/ProjectSettings 파일 256개 | SHA256 불변 |
| 실제 사용자 Save와 tmp/bak | 존재 여부·SHA256 불변 |
| Unity 프로세스 종료 | 0 |

계획 코드는 정적 리뷰에서도 Canon ID 하드코딩·Save 의존·계약 결함을 발견하지 못했다.
위 검사는 실행 가능한 출시 생활 루프 전체의 검증을 뜻하지 않는다.

## 로그 해석

프로젝트 컴파일 오류·감사 실패·예외는 없고, C01/C02 감사는 `Errors:0`이다.
Unity 초기 라이선스 연결에서는 기존 감사 때도 나온 access token 갱신 메시지가 있었다.
같은 실행에서 이어서 `Successfully resolved entitlement details`,
`Successfully updated license`가 기록된 뒤 모든 검사가 실행되고 정상 종료했다.
이 초기 연결 메시지를 프로젝트 코드 오류로 집계하거나 로그 전체에 오류 문자열이 없다고 주장하지 않는다.

## 증거 / 재현

`D:/CodexData/temp/UDT3-Plan-01-Foundation/`:

- `plan-foundation-regression.log`: Plan → Calendar → C01/C02 순차 실행 결과.
- `exit-code.txt`: 0.
- `source-before.json`: 기존 소스 256개 해시.
- `save-before.json`: 실제 사용자 Save·tmp·bak의 존재/해시.
- `verification-summary.json`: 보호 파일·Save의 작업 후 대조 결과.

확인한 종료 표식:

```text
PLAN FOUNDATION AUDIT PASS
LIFE CALENDAR AUDIT PASS
C02-03 RESPONSIBILITY AUDIT PASS
PLAN FOUNDATION REGRESSION PASS | Plan:PASS | Calendar:PASS | C01/C02:PASS
```

새 격리 복사본을 사용하는 재현 명령:

```powershell
& 'D:/unity/project/UDT3/UDT3/Tools/Run-PlanFoundationAudit.ps1'
```

이번 실행은 동일 스크립트에 기존 격리 프로젝트와 증거 경로를 전달해 캐시를 재사용했다.
원본 기존 파일은 수정하지 않았고 Runtime/Editor .cs와 .meta 4개, 검사 도구·문서를 추가했다.
기존 인계/검토 문서만 현재 상태에 맞춰 갱신했다. Notion과 원본 HTML은 수정하지 않았다.

## 다음 경계

Owner가 `PLAN-01-CONTENT-APPROVAL.md`의 구체 ID·표시명·연결을 승인하면,
8개 상위 분류와 최소 3개 카드를 독립 Unity 계획 화면에 연결한다.
이후 실제 Play 초기화·조작·재진입·화면 검증을 마친 뒤 사용자 테스트 메뉴를 전달한다.
