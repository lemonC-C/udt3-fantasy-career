# LIFE-03-02 — 개인수련 7종과 해금 증거

**최신 카드 배치:** 제목18 → 설명15 → 잠금 아이콘·해금조건13 → 결과11. 잠긴 글자는 흐리게 표시한다. 기존 폰트·카드 색·해금 규칙·Save8 유지. [변경·검증](TRAINING-CARD-LAYOUT-RESULTS.md). 아래19/14/13 표기는 이전 이력이다.


2026-09-20. Owner의 “개인수련을 전부 만들어줘” 요청 범위로 기존 개인수련 후보 네 개를 채택했다. 해금 증거 세 ID는 별도 질문에 “3개 ID 채택 승인”으로 명시 승인됐다. 다른 활동 후보에 대한 일괄 승인이 아니다.

| Card ID | v09 표시명 | 능력 | 초기 상태 |
| --- | --- | --- | --- |
| ACT_TRAIN_SELF_STAMINA_BASIC | 맨몸 기초 단련 | STAT_STAMINA | 선택 가능 |
| ACT_TRAIN_SELF_KNOWLEDGE_BASIC | 읽고 요약하기 | STAT_KNOWLEDGE | 입문서 필요 |
| ACT_TRAIN_SELF_AGILITY_BASIC | 발놀림·균형 연습 | STAT_AGILITY | 선택 가능 |
| ACT_TRAIN_SELF_CRAFT_BASIC | 매듭·손기술 연습 | STAT_CRAFT | 선택 가능 |
| ACT_TRAIN_SELF_OBSERVATION_BASIC | 관찰기록법 따라하기 | STAT_OBSERVATION | 관찰 기록법 필요 |
| ACT_TRAIN_SELF_EMPATHY_BASIC | 대화 되짚어보기 | STAT_EMPATHY | 일반 생활 대화 완료 필요 |
| ACT_TRAIN_SELF_CREATIVITY_BASIC | 짧은 이야기·도안 만들기 | STAT_CREATIVITY | 선택 가능 |

현재 독립 생활 테스트 기준이다. 신규 회차의 촌장 온보딩은 별도 후속이다. 수련7종 + 집휴식1개를 연결했고 전체43후보 중 나머지35개는 미승인 후보로 유지한다.

## 해금 계약

- 지식: v09 원문 `책 필요 · 《기초 학문 입문서》`. 기존 PlayerState.InventoryIds의 `BOOK_KNOWLEDGE_PRIMER`를 읽는다.
- 관찰: v09 원문 `책 필요 · 《관찰 기록법》`. 같은 저장 목록의 `BOOK_OBSERVATION_METHOD`를 읽는다.
- 책 구매 경로는 시장상인 방문 대화32G / 서기관 Stage1 이상 방문 대화18G다. 독립 구매 활동 슬롯을 추가하지 않는다.
- 공감: v09 원문 `실제 대화 경험 1회 이상 필요`. 기존 MemoryState.GlobalTags의 `TAG_LIFE_ROUTINE_CONVERSATION_COMPLETED`를 읽는다. 온보딩 이후 실제 일반 생활 대화 완료만 해당하며 첫 촌장 필수 대화와 Core 완료는 제외한다.
- 실제 방문·책 구매·일반 생활 대화 완료 흐름은 아직 후속 구현이다. 이번 기능은 이미 저장된 증거에 따른 해금 평가와 잠금 UI/실행 차단이다. 테스트 fixture 외에는 해금 증거를 생성하지 않는다.
- 증거 없음/다른 ID는 해금하지 않는다. 카드 선택·계획 확정·정산 진입에서 검사하며, 정산 중 현재 활동도 재검사한다. 과거 활동 이력의 ID 유효성과 현재 선택 가능 여부는 분리한다.
- 새 규칙 필드는 Catalog 콘텐츠에만 추가했다. InventoryIds/GlobalTags 저장 구조를 그대로 쓰므로 SaveVersion8 유지. Notion Stable ID Registry는 추가 등록에 따라2→3, Core Content Schema는1 유지한다.

## 콘텐츠와 화면

- 승인 원본: `C:/Users/미디어사역자/Downloads/FF/udt_activity_planning_v09.html`. 원본의 제목·설명7개와 수련 결과49개를 그대로 연결했다. 집휴식3개 포함 결과52개다. 새 대사나 분기를 작성하지 않았다.
- 비용/성장은 후속 CURRENT가 우선: 수련XP8 / 기력18 / 피로+4 / 금액0. 원본의 옛 XP값을 복구하지 않는다. Practice 횟수1/3/7, 능력24, Seed 기반 결과 규칙을 재사용한다.
- 개인수련7개를4+3으로 중앙 배치한다. 잠긴3개는 회색, 원문 잠금 이유를 표시하며 클릭/hover 시 하단에 해금 경로가 보인다. 잠긴 카드는 계획에 등록되지 않는다.
- 5~8개 두 행 카드는 최대높이168. 폭900 이하에서는 가로 가용 영역을 사용해 긴 제목·비용·설명·잠금 사유를 담는다. 제목19/비용14/설명13과 상단11 여백은 유지한다. 13/16개는 기존 배치다.
- 결과 게이지는 이번 계획이 실제 사용하는 능력만 표시한다. 최대4종일 때2열로 배치한다. 내부 활동 전환 무페이드, 날짜·자원 헤더·휴식 바로 선택 등 기존 승인 UX를 유지한다.

## 검증과 플레이 범위

최종 PASS: 6개 감사 실행 Exit0 / 성공한 실제 Play21회 / PNG126개 / 컴파일 오류·경고·감사 실패0. 변경한 제작·격리 소스13개 SHA256 일치. 최종 증거 및 소스 해시: `D:/CodexData/temp/UDT3-TRAINING-ALL/verification-summary.json`, `source-manifest.json`. 실패 시도는 별도 보존하며 이 수치에 포함하지 않는다.

- attempt-02 foundation: 7종 해금/우회 차단/증거 디스크 저장 및 재개7/7/중복 차단 PASS. 승인 원문 설명8/8·결과52/52 PASS. 기존 C01 7Route/C02 4Branch·성장·피로·일정·이력 회귀 PASS.
- 같은 attempt-02의 calendar-play, life-resume, life-schedule: 실제 날짜 진행·저장/재개·예정 Core 완료/복귀 PASS.
- attempt-03 presentation: 최종 컴팩트 배치의10Play·3해상도·64PNG PASS. 최소800×480에서 실제 기력/피로와 잠금 설명까지 화면 안에 표시함을 직접 확인했다.
- attempt-05 plan-play: 최종 코드로2Play·55PNG·잠긴3카드 선택 거절·초안·정산·순차 결과·날짜·C01 진입/복귀 PASS. 출시 Player 빌드 검사가 아닌 격리 Editor Play 검사다. 생산 Unity와 사용자 저장을 조작하지 않는다.

실패 이력도 보존했다. attempt-01은 추가한 검사에서 두 수련 후 성장 기대값을 잘못 적어 중단됐고, 정상값12/잔여XP0으로 검사만 수정했다. attempt-02의 최소 화면 설명 넘침은 작은 화면 카드 폭을 넓혀 해결했다. attempt-03/04의 plan-play 별도 호출은 정식 실행기의 `-udtLifeMemoryAudit` 옵션을 누락해 메모리 전용 검사와 실제 자원/저장 모드가 섞여 실패했다. attempt-03에는 스크린샷 옵션 이름 오타도 있었다. attempt-05에서 정식 실행기의 메모리 전용·캡처 옵션으로 다시 검사해 통과했다. 이 잘못된 호출들은 성공으로 계산하지 않는다.

Owner 확인: 개인수련에7개가 보이는지, 잠긴3개 클릭 시 일정에 들어가지 않고 안내가 보이는지, 창의 등 열린 수련 선택→실행→결과→재실행 이어하기를 확인하면 된다. 실제 구매·일반 대화를 통한 세 항목 해금 플레이는 해당 후속 기능을 연결한 뒤 확인한다.
