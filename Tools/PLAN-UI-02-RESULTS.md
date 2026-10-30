# PLAN-UI-02 — 화면 분리 검증 결과

2026-09-19. Unity6.6 / 6000.6.0f1. **PASS**.
달력4칸 → 활동8종류 → 하위 활동 팝업 → 선택 후 달력 복귀를 구현했다.
Owner가 답변한 대로4칸을 모두 채워야 **계획 실행**이 활성화된다.

## 구현

- 반달 달력은 현재 연차·월·전후반과 네 활동 영역을 표시한다. 각 영역을 누르면 즉시 활동 종류 화면으로 이동한다.
- 종류8개는 기존 카탈로그에서 읽는다. 종류를 누르면 하위 활동 모달이 열리고, 항목 선택 후 달력에 반영한다.
- 활동 교체·자리 비우기, 팝업 닫기, 종류 화면에서 달력으로 돌아가기를 제공한다.
- 달력의 취소는 테스트 메인으로 이동한다. 초안·능력·날짜를 유지하며 스케줄 시작으로 같은 계획에 돌아온다.
- 실행은 기존 ConfirmPlan/ApplySlotXp API를 순서대로 사용한다. 수련4회는 XP32→체력13·잔여7이며, 반복 실행으로 재지급하지 않는다.
- 날짜는 기존 다음 반달 버튼에서 이동한다. 결과 화면의 C01 수동 진입과 실제 완료 후 복귀도 유지한다.
- 아이보리 배경과 세이지·살구·연보라 계열, 둥근 카드·버튼·수첩 표현을 적용했다.
- 최초에는 제어 코드와 표현 코드를 partial 파일로 분리했다. 실제 Editor의 새 파일 컴파일 누락을 확인한 후 기존 MonoScript 하나로 다시 합쳤다. 공통 Runtime과 데이터는 변경하지 않았다.

## 검증

| 항목 | 결과 |
| --- | --- |
| 달력→종류→팝업→배치→달력 | PASS |
| 빈 계획/1~3칸 실행 | 거부, 계획·XP 불변 |
| 4칸 실행 | 확정 및4개 XP 영수증 생성, 같은 날짜 유지 |
| 실행 반복 | 추가 XP 및 영수증 생성 없음 |
| 팝업 닫기·뒤로가기·취소·메인 재진입 | 초안과 같은 계획 참조 보존 |
| 팝업 중 배경 이동 및 다른 Mode 카드 요청 | 거부 |
| 미연결 Mode 팝업 | 준비 안내, 임의 카드 생성 없음 |
| 사건 중 신규 화면 조작 | 모두 차단 |
| 좁은 Game View |480×799 달력·팝업 렌더와 가독성 확인 |
| 기존 계획·성장·정산·달력 |120반달·480슬롯·정산 중복 방지·기존 성장식 PASS |
| Core | C01 메모리7 Route·기존 C01/C02 디스크 Save/Resume 회귀 PASS |
| 실제 Core 화면 연결 | 진입·완료·생활 복귀·후속 성장 PASS |
| 독립 달력·Bootstrap | 실제 Play 및 UI 중복 방지 PASS |

화면 감사는 실제 Unity Play와 OnGUI Repaint에서 공개 조작 API를 호출하며 화면 상태를 검사한다.
모든 버튼의 마우스 클릭을 자동 재현했다는 뜻은 아니다. 모달의 GUI 배경 비활성화와 Layout 시점 전환은 코드 리뷰도 병행했다.
좁은 화면 검사는 Editor Game View이며 모바일 기기 빌드 검증은 후속이다.

## 최종 증거

`D:/CodexData/temp/UDT3-Plan-UI-02/attempt-02/`

- foundation.log: 성장·계획·정산·달력·Life/Core 및 기존 C01/C02 감사 PASS.
- plan-play.log: **PLAN PLAY NAVIGATION PASS**, **Navigation:PASS**, **LifeCoreVisit:PASS**, **Errors:0**.
- calendar-play.log: 독립 달력2회·Bootstrap1회 실제 Play PASS.
- 세 프로세스 Exit0, C# 오류0·경고0·감사 실패0·Exception0.
- plan-screenshots/: PNG22장. 신규 화면9장과 기존 결과/달력/Core13장.
- 신규 캡처: schedule-calendar, activity-kinds, training-popup, unavailable-popup, schedule-ready, home-cancelled, schedule-results, schedule-narrow, training-popup-narrow.

attempt-01도 전체 검사를 통과했다. 이후 캡처에서 확인한 제목의 hover 대비를 보완하고 모달 휠 입력 처리를 개선해 attempt-02에서 다시 검증했다.
모달이 열린 동안 배경 ScrollViewScope의 handleScrollWheel을 false로 설정한다. 이 공개 속성은 해당 ScrollView의 휠 처리 여부를 제어한다. [Unity 공식 API](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/GUILayout.ScrollViewScope-handleScrollWheel.html)
최종 캡처의 결과 제목 대비를 다시 확인했다. 나머지 기존 확인 캡처와 동일한 이미지는 SHA-256으로 대조했다.

## 파일 보존

`D:/CodexData/temp/UDT3-Plan-UI-02/protection-check.json`:

- 기준296개 →298개. 기존 UI/Editor 감사2개 변경, Presentation C# 및meta2개 신규, 삭제0.
- 공통 Runtime·Core·State·콘텐츠 데이터·씬·Packages·ProjectSettings는 기준과 동일.
- 검사 복제본과 실제 Scripts204개(meta 포함) 해시 일치, 불일치0.
- 제작 Save main 해시 동일, tmp/bak은 계속 없음.
- Notion 수정 없음. SaveVersion3 유지.

현재 선택 가능한 하위 활동은 기존 수련2종·집 휴식1종이다. 나머지6개 Mode는 준비 안내를 표시한다.
이번 실행은 XP 부분만 적용하며 생활 디스크 저장·피로·회복·비용·자동 사건 일정은 아직 연결하지 않았다.

실행: **UDT3 > Play Tests > 반달 활동 계획 테스트 실행**.
상세 조작: [PLAN-01-PLAYTEST.md](PLAN-01-PLAYTEST.md).

## 후속: 실제 Editor 검은 화면 수정

위 증거는 최초 화면 구현의 격리 프로젝트 검증 기록이다. Owner의 검은 화면 보고 후 실제 제작 DLL에서 화면 콜백 누락을 확인했다.
표현 코드를 기존 씬이 참조하는 C#에 합친 수정본으로 전체 감사·실제 Play·화면 이동을 다시 통과했다.
최신 증거와 적용 절차는 [PLAN-UI-02-BLACKSCREEN-FIX.md](PLAN-UI-02-BLACKSCREEN-FIX.md)에 있다.
제작 Editor의 Play를 종료하고 Assets > Refresh 후 다시 실행해야 새 컴파일 결과가 반영된다.
