# C02-03 구현 결과 — 2026-09-18

**Responsibility Confirm → JobEvidence exactly once → Style Anchor: 자동 검사 PASS.**

## 변경 파일

| 파일 | 변경 이유 |
| --- | --- |
| Assets/_UDT3/Data/CoreEvents/C02_Test.asset | 승인된 네 Job Operation을 기존 ENTER에 연결 |
| Assets/_UDT3/Scripts/Editor/C02TestDataBuilder.cs | 재생성 시 같은 연결 작성, 정확한 payload 및 미확정 영역 검사 |
| Assets/_UDT3/Scripts/Editor/C02ResponsibilityConfirmAudit.cs 및 .meta | C01 회귀·C02 네 분기·저장·재개·중복 방지 자동 감사 |
| Tools/Run-C02ResponsibilityAudit.ps1 | 원본과 저장 파일을 보호하는 복사본 실행 도구 |
| Tools/C02-03-README.md | Unity 메뉴·재현 방법·구현 경계 설명 |

## 실제 검증

Unity 6000.6.0f1에서 격리된 프로젝트 복사본으로 자동 Editor 감사를 실행했다.

| 항목 | 결과 |
| --- | --- |
| C02 자산과 Builder 재생성 결과 | 동일 |
| C01 7개 Result Route 완료 및 디스크 복원 | 7/7 PASS |
| C02 A/B/C/D 책임 확정 및 Style Anchor 진입 | 4/4 PASS |
| 책임 확정 전 C02 JobEvidence | 0개 |
| 책임 확정 후 C02 JobEvidence | 1개, C01 포함 누적 2개 |
| 동일 Operation 재적용 | 추가 기록 없음 |
| 같은 사건의 다른 Primary Job 기록 시도 | 거부, 상태 불변 |
| ENTER 체크포인트 디스크 저장 및 새 Runner 재개 | PASS, Operation 재적용 없음 |
| STYLE 도착 후 디스크 체크포인트 | ENTER 유지, 새 자동 저장 없음 |
| C01 누적 상태 | 보존 |
| C02 Style / 완료 | 0개 / 미완료 |
| 지워진 흔적 발견 Memory / Flag | 없음 |
| 감사 Error / Exception / Assert | 0건 |
| C# 컴파일 오류 / Unity batch 종료 코드 | 0건 / 0 |

공통 Runtime/Core/State 46개 파일, C01 자산, Catalog, Bootstrap의 해시가
작업 시작 시 복사본과 동일하다. 실제 플레이 Save 역시 작업 전 SHA256과 동일하다.
현재 플레이 Save는 SaveVersion 3 / EV_CORE_C02 / N_C02_OPEN_00이다.

전체 로그: `D:/CodexData/temp/UDT3-C02-03/C02-03-audit.log`

```text
C02-03 RESPONSIBILITY AUDIT PASS
BuilderRoundTrip:PASS | C01Routes:7/7 | C02Branches:4/4
ResponsibilityCheckpoint:ENTER | JobEvidencePerC02:1 | TotalJobEvidence:2
DuplicateReplay:UNCHANGED | ResumeNodeOperations:NO_REPLAY
StyleAnchor:NO_AUTOSAVE | C01Preserved:PASS | C02Style:0
C02Completed:False | DiscoveryWrites:ABSENT | SaveVersion:3 | Errors:0
```

## 확인 방법과 남은 경계

Unity 메뉴 `UDT3 > Data > Validate C02 Foundation Data`에서
`C02 Foundation Validation PASS` 및 `JobOperations: 4/4`를 확인할 수 있다.
전체 자동 감사 재현 방법은 C02-03-README.md에 있다.

이번 검증은 자동 Editor 시나리오 검사다. 실제 Game View 연출·대사 품질과
PC/모바일 Player 빌드는 다음 단계에서 확인한다.

Style Choice Set/Choice Stable ID 및 한국어 Style 문구는 여전히 Owner 승인 대기다.
대사 검토는 도입·구역 배정부터 시작하고 상태 제시·무언 Visual Seed, 책임 선택·ENTER,
분기별 Style, 행동·결과, 합류·완료, 요안나 후일 대화 순으로 진행한다.

Notion C02 정본, Stable ID Registry, Production Handoff, Production Workflow에
승인값과 구현 결과를 반영했다. Registry는 기존 ID 추가 규칙에 따라 revision 2이며,
RunState SaveVersion은 3, Content Schema Version은 1을 유지한다.
