# PLAN-UI-07 — 결과 정리·자원 숫자 연출·작은 활동 선택 버튼

2026-09-20. Unity6000.6.0f1. **구현 및 격리 Unity 통합 검증 PASS. SaveVersion7 유지.**

## 화면 변경

- 기록 화면 오른쪽에서 활동명·일반 설명·현재 능력·누적 횟수를 숨겼다. 왼쪽 일정의 활동명과 선택 팝업의 설명은 유지한다.
- 승인된 결과 원문은 기존 설명과 같은 **KERISKEDU_R, 13**을 사용한다. 그 아래 수치는 **획득 경험치·돈·기력·피로 변화**만 표시한다. 기존 사건 대사·스토리 지문의 알림장R은 유지한다.
- XP 게이지와 오른쪽 상단의 기력·피로·소지 금액 숫자는 **같은1.8초 SmoothStep 진행률**을 사용한다. 작은 숫자 크기는 유지하며, 피로 상태명·색도 현재 표시 중인 피로에 맞춘다.
- 활동 종류는 가로/세로 모두 **4열×2행**이다. 버튼 너비는 최대160, 내용 높이에 맞춘 작은 크기이며 긴 이름은 줄바꿈한다. `달력으로`와 `이 자리 비우기`를 바로 아래에 같은 전체 폭으로 배치하고 하나의 블록으로 본문 중앙에 놓았다.

## 정산·저장 경계

실제 XP·자원은 기존 정산 경로에서 한 번 반영·저장한다. 새 연출은 해당 영수증의 Before→After 값을 화면에서만 보간한다. 현재 자원이 영수증의 최종 값과 다르면 Core 등의 후속 변경을 보호하여 실제 현재 값으로 표시한다. 자원 기록이 없는 옛 XP전용 저장은 이전 자원을 추정하지 않는다.

결과 화면을 떠나면 표시 연출을 완료한다. 메인으로 나갔다 바로 돌아올 때 이미 본 정산 값이 중간 값으로 역행하지 않는다. 다음 활동은 기존 순서대로 한 번씩 실행한다.

승인 문구·결과 선택 규칙·누적 이력·활동 비용·Stable ID·RunState 구조를 변경하지 않았다. 결과 우측의 누적 표시를 숨겨도 반복 결과에 필요한 이력 저장은 유지한다. 따라서 SaveVersion은7이다.

주요 변경 파일은 `Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.cs`와 기존 표시 감사 `Assets/_UDT3/Scripts/Editor/LifePresentationPlayModeAudit.cs`다.

## 검증

증거 폴더: `D:/CodexData/temp/UDT3-PLAN-UI-07/attempt-01/`.

**6프로세스 모두 Exit0, 실제 Play21회, PNG108장. C# 오류0·경고0, 감사 실패0.**

| 프로세스 | Play 진입 | 결과 |
| --- | ---: | --- |
| foundation | 0 | 기존 달력·자원·성장·이력·원문·폰트·저장 이관·C01 Route7/7·C02 책임4/4 PASS |
| plan-play | 2 | 3해상도 UI 흐름·순차 정산·XP 연출·C01 진입/완료/복귀 PASS |
| calendar-play | 3 | 120반달·Bootstrap·재실행 PASS |
| life-resume | 4 | 실제 디스크 재개·실패/재시도·중복 지급 방지·Core 복귀 PASS |
| life-schedule | 2 | 24활동 후 예정 C01·마지막 결과 확인·재개·다음 날짜 PASS |
| life-presentation | 10 | 4열2행/버튼 정렬·결과 라벨/R13·누적9→10/재개·3자원 숫자 보간·메인 왕복/외부 보상 PASS |

새 표시 감사는1100×799·980×510·480×799에서4열2행과 아래 버튼의 정렬을 확인했다. 원문 결과는 유지하고 오른쪽의 활동명·설명·현재 능력·누적 횟수 라벨이 없는 것을 검사했다. 실제 캡처의 가로·세로 활동 선택/결과 화면을 직접 확인했다. 스크롤·겹침 없이 표시됐다.

자원 연출은 격리된 동결 입력에서만 Gold+12를 넣어 검증했다. 제작 카드 보상은 그대로다. 실제 두 번째 활동 정산 직후 이미72→84G·기력82→64·피로4→8이 저장된 상태에서, 화면이 중간값을 거쳐 최종 값에 도달하며 XP와 같은 진행률을 쓰는 것을 확인했다. 연출 중 RunState·Player·계획·디스크 파일은 불변이다. 이후 메인 왕복의 역행 방지와 완료 후 별도 보상+1G의 현재 값 보호도 통과했다.

`LIFE RESOURCE PRESENTATION PASS | GoldEnergyFatigue:MIDDLE_AND_END | XpProgress:SHARED | StateAndDisk:SETTLED_BEFORE_ANIMATION_UNCHANGED | HomeReturn:NO_REWIND | ExternalReward:CURRENT_VALUES | NumericFixture:ISOLATED`

PNG108장은 계획55·날짜1·자원 재개3·자동 일정3·표시46이다. 표시46에는 새 연출의 중간/끝/메인 복귀/외부 보상4장이 포함된다. 기존 XP전용 메모리 검사의 상단‘—’/0G와 기술 fixture의 Gold 보상은 제작 플레이 데이터가 아니다.

제작 Unity는 제어하지 않았다. 제작 Core/생활 원본과 각각의tmp/bak **6경로의 존재 여부·SHA256이 검사 전후 동일**하다. 제작 자산431개와 감사 복사본을 비교해430개는 정확히 같고, 기존 Builder 왕복 검사의 `C02_Test.asset` 행 끝 공백만 다르다. 다른 내용 차이는0이다. 이전 UI06 이후 변경된 제작 자산은 위 UI와 감사 C#2개뿐이다.

비교 근거는 상위 증거 폴더의 `source-audit-manifest.json`, `production-saves-comparison.json` 및 `attempt-01/verification-summary.json`에 있다. 최종 사본은 `Source-after/`에 보관한다. 이 결과는 Editor Play 기준이며 PC/모바일 Player 출시 빌드 검증은 아니다.

Notion [13-4 UI 결정](https://app.notion.com/p/3d85072731a781b995f5ef16000eefbb)과 [13-8 제작 인계](https://app.notion.com/p/3df5072731a78135bfa5db367d0d2f6a)에 최신 표시 결정을 반영하고 재조회했다. 기존 활동/문구/저장 계약은 [UI06 인계](PLAN-UI-06-HANDOFF.md)를 유지하며 화면 표시만 위 UI07이 우선한다.

## 실행

**Play 종료 → Assets > Refresh → UDT3 > Play Tests > 반달 활동 계획 테스트 실행.** 기존 저장에서 이어가면 되며 초기화할 필요 없다. 화면 조작은 [플레이 안내](PLAN-01-PLAYTEST.md)에 정리했다.
