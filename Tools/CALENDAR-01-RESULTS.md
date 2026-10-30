# CALENDAR-01 검증 결과 — 2026-09-18

**최종 판정: 이번 시간 기반·Unity Editor Play 테스트 범위 PASS.**
전체 생활 루프, 활동 정산, 사건 달력 배치, PC/모바일 출시 빌드 완료 판정은 아니다.

## 실행 환경과 결과

Unity 6000.6.0f1, Windows Editor. 프로젝트의 Domain Reload 비활성 설정을 유지했다.
기존 격리 프로젝트 `D:/CodexData/temp/UDT3-C02-03/Project`에 변경 파일을 반영하고
감사 전용 회사명/제품명으로 각 검사 진입점을 순서대로 실행했다.
원본 프로젝트를 batch로 열거나 원본 플레이 Save를 검사 대상으로 사용하지 않았다.

| 검사 | 결과 |
| --- | --- |
| Unity 컴파일 | 새 코드 컴파일 오류 없음 |
| 3월 시작·120반달 날짜 왕복 | 120/120 PASS |
| 활동 자리 순번·누락·중복 | 480/480 PASS |
| 12월→1월·2월→다음 연차 3월·최종 경계 | PASS |
| 잘못된 입력·정수 overflow·대체 데이터 설정 | PASS |
| 기존 C01 7개 경로·C02 책임 선택 4개 경로 | PASS |
| Core 디스크 저장·재개·JobEvidence 중복 방지 | PASS |
| 실제 사용자 메뉴로 Calendar Play 진입 | 2회 PASS |
| 전진·후진·날짜 이동·처음으로 초기화 | PASS |
| 비영(非零) 위치에서 종료 후 Play 재진입 | 처음 위치로 초기화 PASS |
| 임시 Play 시작 씬 설정의 원상복원 | PASS |
| Calendar 씬의 Core Runner/UI 혼입 | 없음 |
| Calendar 전후 격리 Save / tmp / bak | 존재 여부·바이트 불변 |
| 기존 Bootstrap Play 부팅·Core UI 자동 생성 | 1회 PASS, Core UI 1개 |
| Game View 실제 OnGUI 및 화면 캡처 | 두 Play 모두 OnGUI 실행, PNG 직접 확인 |
| 최종 Play 감사의 Error / Exception / Assert | 0 |
| 실제 사용자의 기존 Save SHA256 | 작업 전후 동일 |

Play 감사는 실제 MonoBehaviour와 씬에서 버튼이 연결된 public 핸들러를 호출한다.
물리 마우스 클릭·체감 사용성은 Owner 플레이 테스트 항목이다. 스크린샷에서는
한글 글꼴·버튼·날짜 표시를 확인했다. 작은 Game View에서는 세로로 스크롤한다.

## 발견하고 수정한 문제

첫 Play 검사에서 `Calendar controller/data did not initialize`를 검출하여 다음 단계로
넘어가지 않고 원인을 확인했다. 씬과 데이터 참조는 정상이었지만 Play 진입 중 Unity의
스크립트 재로드 후 비직렬화 계산 객체가 null이 됐다. `Awake`에서 테스트 위치를 초기화하고,
`OnEnable`에서 데이터로 계산 객체를 다시 생성하도록 바꾼 후 동일 환경에서 재검사 PASS했다.

기존 Core UI는 모든 씬에서 자동 생성되고 있었다. 활성 CoreEventRunner가 있을 때만
생성하도록 공통 조건을 추가했고, Calendar UI 분리와 Bootstrap UI 생성을 실제 Play에서 검사했다.

## 증거

증거 폴더: `D:/CodexData/temp/UDT3-Calendar-01/`

- `calendar-audit.log`: `LIFE CALENDAR AUDIT PASS`, 종료 코드 0.
- `core-regression.log`: `C02-03 RESPONSIBILITY AUDIT PASS`, C01 7/7·C02 4/4·Errors 0, 종료 코드 0.
- `calendar-play-verified.log`: `LIFE CALENDAR PLAY MODE AUDIT PASS`, Calendar 2회·Bootstrap 1회·Errors 0.
- `calendar-play.png`: 실제 Game View 캡처.
- `calendar-play.log`, `calendar-play-diagnostic.log`: 수정 전 실패 및 원인 진단 기록.
- `source-before.json`, `save-before.json`: 변경 전 보호 파일·사용자 Save 해시.

원본의 기존 파일 중 변경은 `CoreEventMinimalUiController.cs`의 UI 생성 조건뿐이다.
기존 데이터·RunState·Bootstrap·프로젝트 설정은 작업 전 SHA256과 같다.
새 모듈·달력 데이터·테스트 씬·검사 도구·문서를 추가했다. SaveVersion은 **3**이다.
신규 콘텐츠 Stable ID, 미승인 C02 Style/분기/대사, Notion 정본 수정은 없다.

재현용 `Tools/Run-CalendarPlayTestAudit.ps1`은 신규 격리 복사본에서 같은 진입점들을 실행한다.
이번 세션에서는 준비된 격리 복사본으로 실행했으며, 재현용 PowerShell 파일은 구문 검사를 통과했다.
