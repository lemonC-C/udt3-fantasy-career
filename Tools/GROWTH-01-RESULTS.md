# GROWTH-01 — 성장 계산·Unity 미리보기 검증 결과

2026-09-19, **PASS — Owner Play 전달 준비 완료**.

후속 Owner 확인: “잘 되는거 같아. 다음으로 진행하자.” — 기본 Play 동작 확인 후 다음 작업 진행 요청.

확정한 반달 계획의 XP를 Stat별로 합산하고 CURRENT 성장식으로 예상 능력을 표시한다.
이번 구현은 초기 능력10·XP0 기준의 미리보기이며 실제 활동 실행·XP 지급·날짜 진행·저장까지 완료한 상태가 아니다.

## 실행 및 증거

- Unity: 6000.6.0f1.
- 격리 프로젝트: `D:/CodexData/temp/UDT3-C02-03/Project`.
- 최종 증거: `D:/CodexData/temp/UDT3-Growth-01/attempt-01`.
- 명령: `Tools/Run-PlanPlayTestAudit.ps1 -IncludeGrowthAudit`.
- `foundation.log`, `plan-play.log`, `calendar-play.log` 모두 종료코드 **0**.
- 세 로그 모두 C# 컴파일 오류·경고·Exception·Audit Fail **0건**, Play 감사 Error/Exception/Assert **0건**.

Unity 시작 로그의 기존 Licensing access-token 진단 뒤 entitlement/license 복구가 성공한다.
위 오류 0건은 프로젝트 컴파일·실행 감사 범위다.

## 통과한 검사

| 영역 | 검증 |
| --- | --- |
| 성장 산술 | 시작10·상한100, 독립 Anchor 10개, 각 Anchor 직전/정확/직후, 초기7/8/16/24/32XP |
| 입력·상한 경계 | 음수·잘못된 능력 거부, 상한 주변201개 값, `long.MaxValue`에서 overflow 없음 |
| 반복 수련 | 4×8XP=32 → 능력13·잔여7/9, 반복 감산 없음 |
| 복수 Stat | 체력16XP→12, 기민8XP→11, 두 결과 분리 |
| 무성장 활동 | 집 휴식4회는0XP·성장 대상 없음, 회복을 적용했다고 처리하지 않음 |
| 불변성 | 결과 읽기 전용·입력과 독립, 기존 결과 보존, 반복 조회 시 가산 없음 |
| 잘못된 콘텐츠 | 없는 ID·다른 ID로 해석·음수XP·Stat 없는 양수XP 거부 |
| 실제 데이터 | 승인3Card XP8/8/0, 기존 Mode·Card·Stat 문자열 유지 |
| Unity Play | 확정 전에 미리보기 없음, 재편집 시 숨김, 재확정 재계산, 실제 성장 OnGUI Repaint |
| 재진입·오류 안내 | 2회 Play 진입·초기화, Catalog 변경 시 미리보기 거부·재편집 안내 |
| 기존 계획 | 반복 배치·교체·삭제·확정 잠금·snapshot 독립성·시작 씬 복구 |
| 기존 시간 흐름 | 120반달·480활동·종료 경계, 날짜 Play2회·Bootstrap Play1회 |
| C01/C02 | C01 7/7 경로·C02 4/4 책임 분기, JobEvidence 1회·Resume 중복 방지·C01 보존 |

성공 marker:

- `STAT GROWTH AUDIT PASS`
- `GROWTH PREVIEW FOUNDATION AUDIT PASS`
- `HALF MONTH PLAN PLAY MODE AUDIT PASS ... GrowthPreview:PASS ... Errors:0`
- `LIFE CALENDAR PLAY MODE AUDIT PASS ... Errors:0`

## 화면 검토

편집·확정·Catalog 오류 화면과 기존 Calendar PNG를 실제로 열어 확인했다.
확정 화면에 **체력10→12 / 경험치+16 / 진행0/9**, **기민10→11 / 경험치+8 / 진행0/8**이 표시된다.
1100×799에서 한글, 계산 기준, 성장 결과, 다시 편집 버튼이 잘려 보이지 않는다.
하단 처음부터 버튼은 스크롤로 접근할 수 있다.

`plan-screenshots/confirmed.png`가 성장 미리보기 증거다. 사람의 실제 클릭 사용성 평가는 Owner가 이어서 진행한다.
모바일 빌드·기기 검증은 수행하지 않았다.

## 보호 및 남은 범위

기록한 소스 snapshot과 비교해 예상한 Catalog·데이터·계획 UI·두 감사 파일 **5개 외 변경 없음**.
새 공통 계산기와 감사 코드를 추가했다. 기존 Core·달력·PlayerState·StatStateEntry·RunState·Save 관련 파일은 변경하지 않았다.
실제 제작 Save 및 `.tmp`/`.bak`의 존재 여부와 SHA-256도 동일하다. **SaveVersion3 유지**.
보호 증거는 상위 증거 폴더의 `source-before.json`, `save-before.json`, `protection-result.json`이다.

100 이후 초과XP는 계산 결과로만 분리했다. 저장·버림·전환을 임의로 결정하지 않았다.
기력 비용·피로 회복·실제 정산/저장 경계는 [GROWTH-01-HANDOFF.md](GROWTH-01-HANDOFF.md)의 Canon Handoff Gap에 남겼다.
신규 Stable ID나 대사, Notion 수정은 없다.

Owner 실행: **UDT3 > Play Tests > 반달 활동 계획 테스트 실행** → 4칸 배치 → **계획 확정**.

자세한 예상값: [PLAN-01-PLAYTEST.md](PLAN-01-PLAYTEST.md)
