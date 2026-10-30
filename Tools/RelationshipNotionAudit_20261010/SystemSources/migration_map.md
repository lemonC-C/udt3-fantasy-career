Here is the result of "fetch" for the Page with URL https://app.notion.com/p/3d85072731a78153b7afdd52cdeeb366 as of 2026-09-11T13:23:22.376Z:
<page url="https://app.notion.com/p/3d85072731a78153b7afdd52cdeeb366" icon="🧾">
<ancestor-path>
<parent-page url="https://app.notion.com/p/3d65072731a7812191edc31da302a69a" title="13. 전체 설계 워크플로우 · 결정 게이트 · 남은 과제"/>
<ancestor-2-page url="https://app.notion.com/p/3d65072731a78183b0c1ec8d93b48f2a" title="우당탕 원정대 : 내 판타지 직업은? — 게임 기획서·SSOT"/>
</ancestor-path>
<properties>
{"title":"13-5. Historical → Current Migration Map v1.0 — 구형 구조 폐기·유지·대체 근거"}
</properties>
<iconMetadata>{"type":"emoji","emoji":"🧾"}</iconMetadata>
<content>
<callout icon="🧾" color="gray_bg">
	**v1.0 MIGRATION MAP / 2026-09-11**
	이 문서는 과거 설계를 지우지 않고도 개발자가 잘못 구현하지 않도록 **구형 규칙 → 현행 규칙 → 변경 이유 → 영향 범위**를 매핑한다. `HISTORICAL`은 실패한 아이디어라는 뜻이 아니라 **현재 구현에는 사용하지 않는 설계 이력**이라는 뜻이다.
</callout>
## 1. 시간 구조
<table fit-page-width="true" header-row="true">
<tr>
<td>과거</td>
<td>현행</td>
<td>이유</td>
<td>영향</td>
</tr>
<tr>
<td>1년 / 72 Activity</td>
<td>5년 / 480 Activity</td>
<td>생활·관계·경제·전문화가 한 해에 지나치게 압축됨</td>
<td>Calendar, XP, Gold, 관계, 이벤트 수 전부 재설계</td>
</tr>
<tr>
<td>월2계획 × 3 Activity</td>
<td>월2계획 × 4 Activity</td>
<td>8 Mode 사이 실제 선택 여유 확보</td>
<td>Planner UI, Energy/Fatigue, Expanded Resolver</td>
</tr>
<tr>
<td>3막 4개월×3</td>
<td>Y1\~Y5 연차 Arc</td>
<td>세 친구와 플레이어 역할 성장을 장기 생활로 표현</td>
<td>서사 페이싱, Gate, 친구 Growth</td>
</tr>
<tr>
<td>5.5\~6.5h</td>
<td>10\~14h 첫 회차</td>
<td>5년 구조에 맞는 생활 밀도</td>
<td>Skip/QuickAdd 등 다회차 가속 필수</td>
</tr>
</table>
## 2. Core Event 수
### 과거
- 15개 핵심 이벤트.
- 3막 균등 배치.
- 총 60 행동 선택지.
### 현행
- **Core20 = 연 4회 × 5년**.
- 사건 순서 정체성 고정, 정확 반달은 Calendar Resolver.
- C19/C20은 Finale ensemble 예외.
### 변경 이유
- U/D/T 각각 4회의 성장 Focus를 확보하면서도 공동/NPC 중심 사건 8회를 둘 수 있음.
- 세계가 세 친구만을 위해 돌아가는 느낌 완화.
## 3. Core 배치 방식
### 과거
- 특정 월/주 고정 배치.
### 중간안
- 매년 2·5·8·11개월 고정.
### 현행
- 계절당 1 Core.
- 허용 반달 Window + RunSeed Weight.
- C01 Y1 5월 후반 우선 고정.
- C20 Y5 12\~1월.
### 변경 이유
- 계절 서사 유지 + 다회차 달력 다양성.
- 같은 생일/이름 플레이에서도 완전히 같은 일정 반복 방지.
## 4. Activity 구조
### 과거 10개 내용형 활동
몸 단련 / 책과 기록 / 공방 / 재료 연구 / 공동작업 / 시장·교역 / 탐방 / 음악·이야기 / 친구 / 휴식.
### 현행 8개 목적형 Mode
개인수련 / 일하기 / 배우기 / 방문 / 혼자 쉬기 / 친구와 쉬기 / 탐방 / 의뢰·공동작업.
### 핵심 변화
- 과거는 `무슨 능력을 올리나`가 상위 메뉴였음.
- 현행은 `왜 시간을 쓰나`가 상위 메뉴이고 **NPC/장소/세부 Task가 하위 Card**.
### 장점
- 동일 NPC와 Work/Learn/Visit/Request의 관계가 다르게 느껴짐.
- 52개 이상 카드를 한 화면에 늘어놓는 문제 완화.
- 경제 선택과 관계 선택이 더 선명.
## 5. 능력 스케일
<table fit-page-width="true" header-row="true">
<tr>
<td>과거</td>
<td>현행</td>
</tr>
<tr>
<td>10\~50</td>
<td>10\~100</td>
</tr>
<tr>
<td>16/24/32/40 단계</td>
<td>연차별 Core Basic/Deep: 16/28→30/42→40/54→48/64→56/72</td>
</tr>
<tr>
<td>Activity +2/+1</td>
<td>XP 누적 + 비선형 NextXP</td>
</tr>
</table>
### 이유
- 5년 동안 성장량을 표현하기에 10\~50은 압축됨.
- 능력치를 `선택 가능/불가능`보다 Core의 **깊이**에 연결하기 위함.
## 6. 능력치와 Core Branch
### 과거
- 2차 방법에 Stat Gate가 붙는 안.
### 현행
`1차 Job 책임 → 2차 Style 방법 → 3차 Basic Stat → 4차 Same-stat Deep → Result`.
### 바뀐 이유
- 능력이 낮아서 자기다운 해결 방식 자체를 선택 못하는 문제 제거.
- Stat은 `나는 누구인가`가 아니라 `얼마나 깊이 해낼 수 있나`로 역할 정리.
## 7. Job 판정
### 유지
- 10직업 명칭.
- Dominant Output.
- 능력치와 독립.
- Evidence Event 저장.
- 가까운 두 길 가능.
### 폐기/재산정
- 15 Core 전용 +2/+3/+4.
- 막별 Primary 정확 균등.
- 과거 동률 확률.
### 현행 작업 순서
20 Core Responsibility를 먼저 완성 → JobEvidence Global Audit → 필요한 최소 조정 → 최종 점수식 LOCK.
## 8. Style 판정
### 유지
E/I · S/N · T/F · J/P 정의와 비우열 원칙.
### 과거
15 Core + 회고6 → 축당9 → 총36.
### 현행
Core20 실제 2차 Method를 먼저 작성 → 자연스럽게 관찰된 축을 수집 → 전체 분포/Job 상관 감사 → 새 Matrix LOCK.
### 이유
Style 균형 때문에 사건 방법을 왜곡하지 않기 위함.
## 9. 관계
### 과거
단일 relationshipPoints → Stage.
### 현행
- Familiarity = 함께 살아온 반복.
- TrustEvidence = 의미 있는 책임/약속 근거.
- Stage = 둘의 조합.
### 이유
방문만 반복해서 깊은 신뢰를 얻는 미연시식 파밍 방지.
## 10. 친구 관계
### 과거 검토 가능성
친구별 호감도/친밀도 수치.
### 현행
U/D/T는 시작부터 친한 친구. 숫자 없음. `friendMemoryTag / growthFlag`.
### 이유
세 친구를 공략 대상으로 만들지 않고 공동 성장 서사 유지.
## 11. NPC 설계
### 과거
EventOwner 필요에 따라 NPC를 먼저 만드는 방식.
### 현행
**World-first:** 13인 Tier A → Global Audit → Deep → Deployment → 5년 Network PASS.
### 이유
사건 편의를 위해 NPC 전문성·성격·권한이 흔들리는 문제 방지.
## 12. NPC 출연
### 과거 위험
- 중요한 일 → 촌장.
- 정보 → 서기관.
- 운송 → 항상 마부.
### 현행
- 사건 책임을 먼저 분해.
- Deployment Eligibility 검사.
- Direct Action/Handoff 우선.
- Coordination/Community는 실제 조건이 있을 때만.
## 13. 마을 규모
### 과거 잠재 위험
13 NPC가 마을 직업 전체를 대표.
### 현행
- 약 200명 생활권.
- 13 NPC는 반복적으로 깊게 추적하는 대표 전문 인물.
- Background Society가 평범한 노동을 수행.
### 이유
Named NPC가 일주일 사라지면 마을 전체가 멈추는 비현실성 방지.
## 14. Random / Optional
### 유지
조건 후보와 실제 발동 분리.
### 과거 빈도
48반달에서 20\~30 Expanded.
### 현행
120반달 기준 재산정 예정.
### 구현 불변
- Active Run Pool.
- HalfMonth Resolver.
- No Event.
- 최대1.
- Save deterministic.
## 15. Calendar Randomness
### 과거
이벤트 시점 고정 중심.
### 현행
RunSeed weighted placement.
### 이유
다회차에서 서사 인과는 유지하면서 정확 일정 반복을 줄임.
## 16. Gold 경제
### 과거
경제 수치 후보가 여러 문서에 흩어짐.
### 현행 Source
- 시작60.
- 평균 기본 품삯12.25.
- 배우기60.
- 친구휴식5.
- 책 바룩18 / 루디아32.
- 장비/교육/탐방/축제/원정 Sink 범위 LOCK.
### 철학
Gold가 생존세가 되지 않고 `배움과 다른 준비 중 무엇을 택할지` 묻는 선택 자원.
## 17. Finale
### 과거 위험
최종 위기 = 큰 보스/한 화면 집결.
### 현행
C19 신호탑 → C20 길을 삼키는 폭풍.
- multi-phase.
- 여러 장소.
- Phase Presence Map.
- 폭풍을 죽이는 것이 아니라 끊긴 관계/길/물자/연락/약속을 다시 잇는다.
## 18. 세계관 시간 문장
### 폐기
`원정을 떠나기 전 마지막 한 해`.
### 현행
`원정을 떠나기 전 다섯 번의 사계절을 함께 살며 역할이 선명해지는 시간`.
## 19. 구현 구조
### 과거 v1 데이터 예
- currentWeek.
- relationshipPoints.
- Choice에 Stat Requirement.
### 현행 v2
- halfMonthIndex.
- RunSeed/CalendarState.
- Familiarity + TrustEvidence.
- 1차/2차 Stat Gate 금지.
- Event Graph + ResultOperation.
- MemoryTag/WorldState.
### 정본
<mention-page url="https://app.notion.com/p/3d85072731a781c399a7ff75c36a2543"/>.
## 20. 문서 읽기 규칙
1. 페이지 상단 `CURRENT / OVERRIDE`를 먼저 본다.
2. `⚪ HISTORICAL / SUPERSEDED`는 구현 금지.
3. 같은 숫자가 다르면 최신 통합 명세와 Source Map을 확인.
4. 전문 영역의 최신 LOCK이 통합 요약보다 상세하면 세부 LOCK 우선.
5. 새 변경은 Historical 기록을 삭제하지 않고 이유를 추가한다.
</content>
</page>
