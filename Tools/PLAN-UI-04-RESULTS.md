# PLAN-UI-04 — 활동별 순차 확인 결과

2026-09-20. Unity6.6 /6000.6.0f1. **PASS**.

계획 실행은 첫번째 활동만 정산하고 기록 화면을 연다. 해당 일정이 회색에서 Mode 색으로 변하며 현재 활동의 XP 게이지와 장면을 보여준다.
약1.8초 연출 후 '다음'으로2→3→4번을 진행한다. 지난 일정은 색을 유지하고 대기 일정은 회색이다.
현재 단계가 끝나기 전에는 다음을 누를 수 없고, 네번째 연출 후에만 다음 반달·수동 사건 연결이 활성화된다.

## 검증

증거: `D:/CodexData/temp/UDT3-Plan-UI-04/attempt-01/`

- 세 Unity 프로세스 Exit0. C# 오류0·경고0, 감사 실패0.
-1100×799 /980×510 /480×799에서 체력→체력→기민→휴식4단계 순차 Play PASS.
- 각 단계의 실제 정산: 체력11/0 →체력12/0 →기민11/0 →휴식 변화 없음. 모든 단계에서 같은 날짜 유지.
- 현재 Receipt의 시작값과 끝값 사이 중간 게이지를 실제 Repaint에서 관측했다. 이전 능력의 재연출과 미래 능력의 조기 상승은 없다.
- 각 연출 중 Player 전체 JSON과 이미 발행된 영수증 불변. XP는 다음 활동 진입 때 하나씩만 반영한다.
- 연출 중 요청·중복 요청·틀린 순서·이전 Plan 요청을 거부한다. 휴식XP0도 완료 후 정상 진행한다.
- 메인 복귀 중 Next 거부, 재진입 시 동일 Plan·정산·현재 장면·준비 상태 유지. XP와 연출을 다시 시작하지 않는다.
- 마지막 확인 후 다음 반달 진입, 기존 성장·120반달·C01 7 Route·C02 책임/디스크 저장/재개·생활/Core 실제 복귀 PASS.
- 독립 달력·Bootstrap 실제 Play PASS.
- `plan-play.log`: **SequentialActivity:PASS**, **CompactLayout:PASS**, **GaugeAnimation:PASS**, **Errors:0**.

PNG55장을 생성했다. 낮은 화면의 단계1~4 색·장면·게이지·버튼 상태, 세로 화면3단계와 기본 화면4단계 완료를 직접 확인했다.
자동 검사는 공개 API·실제 Repaint·화면 영역·표시 수치를 검사한다. 모든 버튼의 물리 클릭이나 픽셀 자체를 자동 판정한 것은 아니다.
UI의 다음 반달·Core 진입은 마지막 연출 완료를 다시 확인한다. 기존 저수준 public 정산/달력 API는 회귀 검사용으로 유지한다.

## 보존

`protection-check.json`: Assets/Packages/ProjectSettings296개 중 UI/Editor 감사 C#2개 변경, 추가·삭제0.
제작과 복제본 Scripts202개 해시 일치. Runtime·Core·State·콘텐츠·씬·Packages·ProjectSettings는 동일하다.
제작 Save main 해시 동일, tmp/bak 없음. RunState 구조·SaveVersion3·Stable ID 유지. Notion 수정 없음.

이미지·애니메이션 에셋은 아직 준비 중이며, 기존 활동명과 실제 영수증의 XP 안내만 사용한다.
생활 진행은 메모리 전용이라 Play 종료 시 초기화된다.

실행: **Play 종료 → Assets > Refresh (Ctrl+R) → UDT3 > Play Tests > 반달 활동 계획 테스트 실행**.
플레이 안내: [PLAN-01-PLAYTEST.md](PLAN-01-PLAYTEST.md).
