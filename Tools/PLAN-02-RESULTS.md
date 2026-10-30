# PLAN-02 — XP 계획과 다음 반달 연결 검증 결과

2026-09-19. Unity 6.6 / 6000.6.0f1. **PASS**.
4칸의 XP 처리를 마친 뒤 성장을 유지하고 다음 반달의 빈 계획으로 이동한다.
기존 XP 누적은 Owner 플레이 확인을 받았고, 이번 작업은 날짜 연결 한 기능이다.

## 실제 동작

- 첫 날짜는1년차3월전반이다. 계획 확정이나 XP 일부 반영만으로 날짜가 바뀌지 않는다.
- 4칸 처리 후 **성장을 유지하고 다음 반달**로3월후반에 이동한다. 다음 완료 계획에서는4월전반으로 이동한다.
- 첫 체력수련4회32XP의13·잔여7을 유지하며, 다음 반달의수련4회 뒤16·잔여10이 된다.
- 다음 계획은 비어 있다. 이전 계획에서 늦게 도착한 XP/이동 요청이나 중복 이동은 거부한다.
- 1년차2월후반 다음은2년차3월전반이다. 마지막5년차2월후반의4칸을 처리하면 날짜·능력·결과를 보존하고 **달력 진행 테스트 완료**를 표시한다.
- 6년차나121번째반달을 생성하지 않는다. 전체 초기화와 Play 재진입은 날짜0·능력10·XP0·빈 계획으로 돌아간다.

## 검사 결과

| 검사 | 결과 |
| --- | --- |
| 미확정·확정만 완료·1~3슬롯 상태에서 이동 | 거부, 날짜·계획·성장·영수증 불변 |
| 4슬롯 완료 후 명시적 이동 | 정확히1반달, 같은 Player·Calendar 유지 |
| 두 반달 성장 | 32XP→13/7, 다음32XP→16/10 |
| 중복/이전 계획의 XP·이동 요청 | 거부, 새 반달에 영향 없음 |
| 3월전반→후반→4월전반 | offset0→1→2, 활동자리1~4→5~8→9~12 |
| 연차 경계 | offset23→24, 1년차2월후반→2년차3월전반 |
| 전체 달력 경계 | 120반달·480슬롯, 마지막offset119·5년차2월후반 |
| 마지막 진입만 한 상태 | 미완료 유지, 마지막4슬롯 필요 |
| 종료 뒤 반복 요청 | 날짜·마지막 계획·영수증 유지, 6년차 없음 |
| 다른 구성 | 1월시작·1년·반달2칸, 24반달48슬롯 PASS |
| 상한 초과 사전 차단·외부 대상 능력 변경 | XP 거부, 날짜 변화 없음 |
| 기존 XP/JSON 검사 | 기존 잔여량·정산·저장 필드 검사 PASS |
| 실제 Plan Play |2회 진입·Repaint·컨트롤·재진입 초기화 PASS |
| C01/C02 | C01 7 Route, C02 책임4 Branch·중복 방지·디스크 Save/Resume 회귀 PASS |
| 독립 달력/Bootstrap | 달력 Play2회·Bootstrap Play1회 PASS |

120반달 경계 검사는 초반 성장 확인 뒤 XP0 휴식으로 진행했다. 이는 휴식 회복·생활 전체 실행·사건 배치·엔딩 콘텐츠가 구현됐다는 뜻이 아니다.

## 증거

격리 제품 이름을 사용하는 복제 프로젝트에서 제작 Save와 분리해 실행했다.

`D:/CodexData/temp/UDT3-Plan-02/attempt-01/`

- `foundation.log`: `HALF MONTH XP PROGRESSION AUDIT PASS`, `PLAN CALENDAR FOUNDATION AUDIT PASS`와 기존 전체 감사 PASS.
- `plan-play.log`: `PLAN PLAY CALENDAR PROGRESSION PASS`, `CalendarProgression:PASS`, `XpSettlement:PASS`, `Errors:0`.
- `calendar-play.log`: 독립 달력과 Bootstrap 실제 Play PASS.
- 세 프로세스 Exit0, C# 오류0·경고0, 감사 실패0, Exception0.
- `plan-screenshots/`: 편집·확정·내용 무효화·부분 XP·완료·다음 반달·연말·새 연차·달력 종료의 실제1100×799 PNG9장.
- 다음 반달, 새 연차, 마지막 종료 화면의 날짜·성장·진행 숫자·버튼 표시를 시각 확인했다.

`D:/CodexData/temp/UDT3-Plan-02/protection-check.json`:

- 기존 Assets/Packages/ProjectSettings286개 중 의도한 UI·Play감사 C#2개만 변경.
- 신규 Runtime·Editor감사 C#2개와 meta2개 추가, 예상 밖 변경·삭제0.
- 감사 복제본과 제작 Script 파일 불일치0.
- 제작 Save·tmp·bak의 존재 여부·SHA-256 불변.
- Bootstrap·콘텐츠 데이터·ProjectSettings·Notion 불변.

## 다음 작업에 남기는 경계

현재 실행 상태는 메모리 범위다. RunState 시간이나 정산 cursor 저장을 추가하지 않았고 **SaveVersion3**이다.
비용·피로·기력·회복·관계·사건·디스크 저장은 아직 연결하지 않았다.
능력100 초과 XP 정책은 미승인 상태이며 기존 `RequireDecision` 사전 차단을 유지한다.
본 테스트의 종료는 게임 엔딩이나 C02 완료를 의미하지 않는다.

재현:

```powershell
& 'D:/unity/project/UDT3/UDT3/Tools/Run-PlanPlayTestAudit.ps1' `
  -IncludeProgressionAudit `
  -IsolatedProject 'D:/CodexData/temp/UDT3-C02-03/Project' `
  -EvidenceDirectory '<기존 로그가 없는 새 절대 경로>'
```

Owner 메뉴: **UDT3 > Play Tests > 반달 활동 계획 테스트 실행**.
플레이 확인은 첫 두 반달의 날짜 이동·성장 유지·초기화만 하면 된다.
