# PLAN-01 — Unity 계획 화면 검증 결과

2026-09-19, **Owner Play 전달 준비 완료**. Owner의 직접 플레이 평가는 아직 수행하지 않았다.

승인된 8 Mode·3 Card를 데이터 카탈로그에 연결했다. 별도 씬에서 반달 4칸 선택·교체·삭제·확정·재편집·초기화를 제공한다.
실행 메뉴: **UDT3 > Play Tests > 반달 활동 계획 테스트 실행**.

## 최종 실행 결과

Unity 6.6 / 6000.6.0f1. 실제 제작 프로젝트를 batch로 열지 않고
`D:/CodexData/temp/UDT3-C02-03/Project`의 격리 복사본에서 검증했다.
복사본의 company/product와 persistentDataPath를 검사한 후 실행하므로 제작 Save와 분리된다.

최종 증거: `D:/CodexData/temp/UDT3-Plan-01-Play/attempt-02`.

| 검증 | 결과 |
| --- | --- |
| Catalog의 정확한 승인 8 Mode·3 Card·Stat 연결 | PASS |
| 잘못된 Catalog 16종, 중복·누락·불완전 참조 거부 | PASS |
| 빈/부분 계획·잘못된 ID·잘못된 슬롯 거부 | PASS |
| 반복 배치·교체·삭제·확정·재편집·재확정·초기화 | PASS |
| 확정 후 변경 거부·읽기 전용 snapshot·이전 snapshot 독립성 | PASS |
| 확정 후 카탈로그 변경 감지 및 실제 화면의 재편집 안내 | PASS |
| 계획 Play 2회 진입, 실제 OnGUI Repaint 2회, 재진입 빈 계획 | PASS |
| 기존 편집 씬/dirty 상태·이전 non-null Play 시작 씬 복구 | PASS |
| 계획 씬에 Core Runner/UI 없음, Save 파일 불변 | PASS |
| 달력 120반달·480활동·연차 경계·종료 경계 | PASS |
| 기존 날짜 Play 2회·Bootstrap Play 1회·Core UI 정상 | PASS |
| C01 7/7 Result Route, C02 4/4 책임 분기 | PASS |
| C02 JobEvidence 1회·재실행 중복 방지·C01 보존·Resume | PASS |
| C02 Style 0·Completed false·발견 Memory/Flag 쓰기 없음 | PASS |

최종 `foundation.log`, `plan-play.log`, `calendar-play.log` 모두 종료코드 **0**.
C# 컴파일 오류·경고, Exception, Audit Fail은 세 로그 모두 **0건**이다.
Play 감사의 Error/Exception/Assert 감시도 **Errors:0**이다.

Unity 시작 시 기존 환경과 동일한 Licensing access-token 진단이 출력된 뒤 entitlement/license 복구 성공이 기록된다.
위의 오류 0건은 프로젝트 컴파일과 감사 실행 범위를 뜻하며 시작 로그의 모든 Error 문자열이 없다는 주장은 아니다.

## 실제 화면 검토

최종 실행에서 생성된 다음 PNG를 직접 열어 확인했다.

- `attempt-02/plan-screenshots/editing.png`: 한국어 활동 분류·3 Card·4칸 선택 표시·확정 버튼.
- `attempt-02/plan-screenshots/confirmed.png`: 확정 순서 요약·변경 차단·다시 편집 버튼.
- `attempt-02/plan-screenshots/catalog-invalid.png`: 성공 안내 대신 변경 안내, 재편집 가능.
- `attempt-02/calendar-play.png`: 기존 날짜 흐름 UI 정상.

GameView의 1100×799 캡처에서 한글·줄바꿈·패널 배치를 확인했다.
하단 초기화 버튼은 화면 높이에 따라 스크롤로 접근한다.
자동 검사는 컨트롤러 명령과 실제 화면 렌더링을 검사했다. 사람의 마우스 조작감 평가는 Owner Play에서 확인한다.
모바일 기기·플랫폼 빌드 검증은 이번 범위에 포함하지 않는다.

## 보호 확인

- 작업 전 존재한 Assets/Packages/ProjectSettings **260개 파일의 SHA-256 변경 없음**.
- 이번 기능의 코드·데이터·씬·meta **14개 파일 신규 추가**. 기존 공통 실행기나 C01/C02 데이터를 덮어쓰지 않았다.
- 제작 Save 및 `.tmp`/`.bak`의 존재 여부·SHA-256 변경 없음. SaveVersion **3** 유지.
- 후보 CSV는 승인된 3행만 `OWNER_APPROVED_PLAN_METADATA`, 나머지 **40행**은 `CANDIDATE_NOT_APPROVED`.
- Notion 수정, 새 대사, 미승인 콘텐츠 ID 등록 없음.

보호 근거: 증거 루트의 `source-before.json`, `save-before.json`, `protection-result.json`, `new-source-files.json`.
최종 로그 요약: `attempt-02/log-summary.json`.

## 검토 중 보완

첫 실행도 통과했으나 추가 코드 리뷰에서 확정 화면이 카탈로그 변경 전 snapshot을 계속 표시할 수 있는 경로를 발견했다.
중복 캐시를 제거하고 화면에서 `TryGetConfirmed`로 다시 확인하게 했다.
원본 asset을 건드리지 않는 메모리 복사본 오류 주입으로 실패 안내·재편집·원본 복구를 확인한 뒤 최종 전체 검사를 다시 실행했다.
첫 실행 증거는 `attempt-01`에 보존했다.

## 재현

`Tools/Run-PlanPlayTestAudit.ps1`이 새 격리 프로젝트를 만들고 기본 검사 → 계획 Play → 기존 날짜/Bootstrap Play를 순서대로 실행한다.
`-UnityEditor`, `-IsolatedProject`, `-EvidenceDirectory`를 지정할 수 있다.
기존 증거 폴더 덮어쓰기를 거절하며, 격리 company/product가 아닌 프로젝트 재사용과 제작 경로 중첩도 거절한다.
중간 실패 시 다음 검사로 넘어가지 않는다.

## 후속 경계

현재는 계획 조작까지다. 활동 실행·XP·Gold·피로·날짜 진행·생활 저장은 아직 연결하지 않았다.
다음 기능은 Owner 플레이 피드백 반영 후, 실행에 필요한 CURRENT 값과 남은 Canon Gap을 확인해서 별도 단위로 진행한다.

실행 안내: [PLAN-01-PLAYTEST.md](PLAN-01-PLAYTEST.md)

승인 기록: [PLAN-01-APPROVED-HANDOFF.md](PLAN-01-APPROVED-HANDOFF.md)
