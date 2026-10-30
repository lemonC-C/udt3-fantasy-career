Here is the result of "fetch" for the Page with URL https://app.notion.com/p/3d65072731a7819f88c1ed2614bb17b0 as of 2026-09-21T12:27:04.789Z:
<page url="https://app.notion.com/p/3d65072731a7819f88c1ed2614bb17b0" icon="🗣️">
<ancestor-path>
<parent-page url="https://app.notion.com/p/3d65072731a781d2bc19fb92bca46462" title="03. 능력치 · 활동 · 성장 · 해금 구조"/>
<ancestor-2-page url="https://app.notion.com/p/3d65072731a78183b0c1ec8d93b48f2a" title="우당탕 원정대 : 내 판타지 직업은? — 게임 기획서·SSOT"/>
</ancestor-path>
<properties>
{"title":"03-3. 13 NPC Routine Task · Dialogue Layer Matrix v1.2 LOCKED"}
</properties>
<iconMetadata>{"type":"emoji","emoji":"🗣️"}</iconMetadata>
<content>
<callout icon="🗣️" color="blue_bg">
	**2026-09-21 CURRENT DIALOGUE SCOPE NOTICE**
	방문 대화는 이드로 Reference처럼 **NPC Opening → 플레이어 실제 대사 선택 → NPC 반응**을 기본 문법으로 사용하되, 모든 방문을 고유 대본으로 만들지 않는다. 관계 단계·계절·Memory·최근 활동 상태에 맞는 Pool에서 선택한다. 같은 반달 2회차는 짧은 일상 장면을 우선한다.
	아래의 `Routine 377~624블록 / 전체 1,100~1,600블록`은 초기 제작 규모 추정으로 **HISTORICAL SCALE ESTIMATE**로 보존한다. 5년·480슬롯·13 NPC·친밀 효과·Finale 지원까지 확장된 현행 구조의 새 제작량은 별도 Production Budget으로 다시 산정한다.
	이드로 방문 Reference는 <mention-page url="https://app.notion.com/p/3e25072731a781c8b90bff50d9d6f785"/>을 따른다.
</callout>
<callout icon="🧭" color="green_bg">
	**v1.3 LOCKED — Interaction Discovery QA**
	NPC와의 상시 일하기·배우기·탐방은 `방문 전에 이미 알고 있는 기능`으로 취급하지 않는다. 플레이어가 그 사람을 직접 찾아가 이야기를 나눈 뒤에야 해당 생활 방식이 열린다. 첫 촌장 대화 역시 시스템 설명문이 아니라 원정 약속을 다시 떠올리고 마을 생활을 시작하게 하는 실제 장면으로 작성한다.
	책 판매도 별도 카드가 아니라 시장상인/서기관 방문 대화 안의 선택지로만 노출한다. 대화 선택지와 판매 이유는 현재 관계·보유 책·Gold 상태와 모순되지 않아야 한다.
</callout>
<callout icon="🔒" color="green_bg">
	**v1.0 LOCKED — Dialogue Composition QA**
	NPC 대사는 `Voice Base + Task + Relation + Season/Skill + Memory` 레이어를 사용하되, **모든 레이어를 기계적으로 붙이지 않는다.** 한 생활 장면은 보통 2\~4개 블록만 사용하며, 의미가 겹치는 대사는 제거한다. 13 NPC는 각자의 Voice Bible을 벗어나지 않는다.
</callout>
## Dialogue Semantic Collision Guard
- 각 대사 블록에 `task / weather / trust / memory / safety / humor / emotion / information / reward` 같은 Semantic Tag를 붙인다.
- 같은 장면에서 동일 의미 Tag가 반복되면 가장 중요한 한 블록만 남긴다. 예: Task 설명도 비 이야기, Season Flavor도 비 이야기, Callback도 비 이야기라면 세 번 반복하지 않는다.
- 범용 칭찬 `정말 잘했어 / 역시 너라면`을 관계 성장의 기본 표현으로 사용하지 않는다. **무엇을 잘했는지 구체적인 행동·결과로 말한다.**
- 각 NPC마다 `문장 길이 / 유머 방식 / 권위 수준 / 따뜻함 표현 / 선호 비유 / 하지 않는 표현`을 Voice Bible에 정의한다.
- 관계 상승은 말이 친절해지는 것보다 **맡기는 책임·보여주는 정보·허용하는 공간**이 달라지는 것으로 우선 표현한다.
- Routine 대사는 짧고 기능적이어야 하며, Expanded/Core에서만 장면 밀도를 높인다.
<callout icon="🗣️" color="blue_bg">
	**v0.1 CANDIDATE — 13 NPC의 생활 활동과 대화 레이어를 실제 제작 단위로 정의**
	목표는 각 NPC가 `능력치 상점`이 아니라 **반복해서 찾아가도 맡겨지는 일과 대화가 달라지는 생활 인물**로 느껴지게 하는 것이다. 기본 Task 4개를 우선 목표로 두고, `관계 단계 / 계절 / 숙련 / History Flag`가 같은 Task의 말투와 책임 깊이를 변화시킨다.
</callout>
## 1. 공통 대화 조립 규칙
`Rendered Activity Dialogue = Voice Base + Task Opening + Relation Layer + Season/Skill Flavor + History Callback + Result Line`
- **Voice Base:** NPC 고유 말투. 항상 유지.
- **Task Opening:** 오늘 무엇을 할지 보여주는 핵심 대사.
- **Relation Layer:** 관계 0\~3에 따라 맡기는 책임과 거리감 변화.
- **Season/Skill Flavor:** 계절 또는 숙련 중 가장 관련 높은 1개만 우선 노출해 과잉 대사를 막음.
- **History Callback:** Core/Expanded/약속/MemoryTag가 있을 때 짧게 추가.
- **Result Line:** 활동이 끝난 뒤 NPC가 과정이나 결과를 짚음.
- 모든 레이어를 매번 다 출력하지 않는다. 보통 **2\~4개 레이어**만 조합한다.
## 2. 관계 단계가 바꾸는 것은 친절도가 아니라 책임 깊이
- **Stage 0 처음 만난 사이:** 관찰·보조·기본 안전 업무.
- **Stage 1 낯익은 사이:** 일부 과정을 직접 맡김.
- **Stage 2 믿고 맡기는 사이:** 작은 일 하나를 처음부터 끝까지 맡김.
- **Stage 3 가까운 사이:** 개인적 의미가 있는 일, 희귀 기록·장비·권한과 연결.
## 3. 13 NPC × 기본 Routine Task 4개 초안
<table fit-page-width="true" header-row="true">
<tr>
<td>NPC</td>
<td>Task 1</td>
<td>Task 2</td>
<td>Task 3</td>
<td>Task 4</td>
</tr>
<tr>
<td>촌장</td>
<td>공동 우물 상태 점검</td>
<td>마을 행사 준비</td>
<td>주민 부탁 분류</td>
<td>공동 작업 인원 배치 돕기</td>
</tr>
<tr>
<td>약초사</td>
<td>약초 말리기</td>
<td>약초밭 돌보기</td>
<td>약재 상태 구분하기</td>
<td>외곽 채집 동행</td>
</tr>
<tr>
<td>대장장이</td>
<td>말굽 고치기</td>
<td>도구날 갈기</td>
<td>철제 고리 만들기</td>
<td>망가진 생활도구 수리</td>
</tr>
<tr>
<td>재봉사</td>
<td>옷 수선하기</td>
<td>여행가방 만들기</td>
<td>축제 천장식 만들기</td>
<td>장비 끈·주머니 맞춤 제작</td>
</tr>
<tr>
<td>마을경비</td>
<td>순찰 동행</td>
<td>경계표식 점검</td>
<td>축제 안전선 정비</td>
<td>야간 교대 준비</td>
</tr>
<tr>
<td>창고지기</td>
<td>포장 상자 보강</td>
<td>배송물자 분류</td>
<td>물자장부 정리</td>
<td>출고 동선 점검</td>
</tr>
<tr>
<td>마부</td>
<td>수레바퀴 손보기</td>
<td>외곽 배송 동행</td>
<td>비 온 뒤 길 확인</td>
<td>마구·짐끈 점검</td>
</tr>
<tr>
<td>시장상인</td>
<td>가판 정리</td>
<td>가격표 맞추기</td>
<td>외지 상인 거래 돕기</td>
<td>품절 물건 대체품 찾기</td>
</tr>
<tr>
<td>교관</td>
<td>기초 체력훈련</td>
<td>장애물 코스</td>
<td>모의 대련</td>
<td>짐 들고 이동 훈련</td>
</tr>
<tr>
<td>사냥꾼</td>
<td>숲길 동행</td>
<td>발자국 읽기</td>
<td>야외장비 손질</td>
<td>안전한 채집 구역 표시</td>
</tr>
<tr>
<td>여관주인</td>
<td>객실 준비</td>
<td>큰 식탁 돕기</td>
<td>여행자 이야기 듣기</td>
<td>늦은 손님 맞을 준비</td>
</tr>
<tr>
<td>악사</td>
<td>악기 연습</td>
<td>장터 공연 돕기</td>
<td>옛 노래 배우기</td>
<td>축제 곡 순서 맞추기</td>
</tr>
<tr>
<td>서기관</td>
<td>문서 베껴쓰기</td>
<td>옛 지도 대조</td>
<td>원정 기록 정리</td>
<td>낡은 편지 판독</td>
</tr>
</table>
총 **52개 기본 Routine Task**를 1차 제작 목표로 둔다. 이후 NPC별 1개씩 추가해 최대 65개까지 확장할 수 있다.
## 4. NPC별 관계 깊이 변화 예시
### 대장장이
- S0: `망치는 내가 잡을게. 넌 이쪽을 고정해.`
- S1: `이번엔 두 번 정도 네가 두드려봐.`
- S2: `이 고리는 처음부터 끝까지 네가 만들어.`
- S3: `저쪽 작업대는 네가 써. 다 끝나면 내가 한 번만 볼게.`
### 마부
- S0: `바퀴 옆에 붙어 있어. 내가 말하는 곳만 봐.`
- S1: `소리 이상한 쪽 먼저 찾아봐.`
- S2: `저 앞길은 네가 먼저 확인해도 되겠네.`
- S3: `오늘은 네 판단 믿고 이 수레를 맡겨볼게.`
### 서기관
- S0: `글씨가 흐려도 임의로 채우진 마. 보이는 것만 옮겨.`
- S1: `지난번보다 빠르네. 이 문단은 네가 먼저 읽어봐.`
- S2: `이 기록은 서로 맞지 않는다. 어느 쪽이 더 오래된 건지 네가 대조해.`
- S3: `잠긴 서랍 기록 하나를 보여주마. 네 해석도 듣고 싶어.`
## 5. 계절 Flavor 원칙
계절은 Task 전체를 새로 만드는 것이 아니라 **작업 이유·소품·한두 문장**을 바꾼다.
- 봄: 새 출발, 수리, 농사·외곽길 재개.
- 여름/장마: 습기, 물, 더위, 축제 준비.
- 가을: 수확, 장터, 배송량 증가, 여행객 증가.
- 겨울: 결빙, 보온, 저장, 실내 작업, 출발 준비.
예: `마부 · 수레바퀴 손보기`
- 봄: 겨울 동안 굳은 축과 마른 기름 정리.
- 장마: 진흙이 낀 바퀴와 부식 확인.
- 가을: 수확철 과적 전에 철테 확인.
- 겨울: 미끄러운 길 대비 바퀴·제동 점검.
## 6. 숙련 Layer 원칙
숙련은 `NPC가 더 칭찬한다`가 아니라 **플레이어가 맡는 작업 복잡도 증가**로 표현한다.
- Tier 0: 관찰·정리·단순 보조.
- Tier 1: 한 단계 직접 수행.
- Tier 2: 복수 절차를 스스로 연결.
- Tier 3: 이상 징후 판단·다른 사람에게 설명·특수 Variant.
## 7. History Callback 우선순위
한 Activity에서 Callback이 여러 개 가능하면 아래 우선순위로 최대 1\~2개만 노출한다.
1. 방금 전 Core/Expanded에서 이어지는 직접 Flag.
2. 해당 NPC의 개인 MemoryTag.
3. Reward/Promise 사용 여부.
4. 오래된 일반 Callback.
Callback은 `네가 그때 수호자답게 행동했지`처럼 숨은 직업명을 말하지 않는다. 반드시 **구체적인 행동**을 회상한다.
## 8. Expanded Activity와 Routine의 경계
Routine은 보통 **10\~25초** 안에 끝나는 생활 장면이다.
Expanded는 아래 중 하나가 생길 때만 30초\~2분으로 늘어난다.
- 작업 중 작은 문제 발생.
- NPC가 지난 일을 구체적으로 기억함.
- 새로운 초대/권한/특별 Task 발생.
- 관계 2\~3에서 개인 서사 Seed 발생.
- Core Event의 전조 또는 후일담이 생활 과업에 스며듦.
## 9. 제작 규모 1차 목표
- 기본 Task: **52개**.
- Task Opening + Result 기본 대사: Task당 2\~3블록 → 약 **104\~156블록**.
- NPC 관계 레이어: NPC당 단계별 2\~3블록 → 약 **104\~156블록**.
- 계절 Flavor: NPC당 계절 1\~2블록 → 약 **52\~104블록**.
- 숙련 Layer: NPC당 Tier 1\~3용 1\~2블록 → 약 **39\~78블록**.
- History Callback: NPC당 6\~10개를 1차 목표 → 약 **78\~130블록**.
- Routine 계층만 합계 약 **377\~624개의 고유 대사 블록**으로 시작 가능.
여기에 Expanded Activity 20\~30개, Core/계절행사/친구 장면을 더해 전체 첫 완성본 약 1,100\~1,600블록 목표와 연결한다.
## 10. 다음 검증
1. 52개 Task가 실제로 `능력치 버튼 이름만 바꾼 것`처럼 보이지 않는지 검증.
2. 동일 Family 내에서도 Gold·피로·관계·이벤트 Hook의 선택 이유가 생기는지 검증.
3. 첫해 봄 3개월 24슬롯을 실제 달력으로 구성.
4. 그 24슬롯에서 Expanded Activity 5개만 실제 대본으로 제작.
5. 플레이어가 같은 NPC를 두세 번 방문했을 때 대사의 책임 깊이가 체감되는지 테스트.
---
## 일하기 대화 상태 QA v1.1
<callout icon="🛠️" color="green_bg">
	**LOCK 추가 — ****`일하기`**** 대사는 단순 랜덤 대사 풀이 아니라 상태 기반으로 선택한다.**
	같은 NPC에게 일하러 갔을 때 `첫 근무 / 같은 반달 반복근무 / 이전 근무 이력 / 관계 단계 / 계절·History Flag`를 먼저 판정한 뒤, 그 상태에 맞는 Voice를 출력한다.
</callout>
### 금지 규칙
- **첫 근무에서 ****`오늘도 / 이번에도 / 또 왔네`**** 같은 반복 전제 표현 금지.**
- 이전에 실제로 하지 않은 일을 기억하는 표현 금지.
- 모든 NPC가 동일한 `오늘도 일손으로 왔구나` 템플릿을 공유하지 않는다.
- 같은 반달 같은 일 반복 시에도 완전히 같은 Opening/Result Line을 연속 출력하지 않는다.
### Work Dialogue State
1. `FIRST_WORK_WITH_NPC` — 이 NPC에게 처음 일하러 옴.
2. `RETURN_WORK_OTHER_PLAN` — 과거 반달에 일한 이력이 있음.
3. `REPEAT_WORK_SAME_PLAN_2` — 이번 반달 같은 NPC 일하기 두 번째.
4. `REPEAT_WORK_SAME_PLAN_3PLUS` — 세 번째 이상. 반복 자체는 허용하되 NPC가 작업 리듬·피로·남은 물량을 자연스럽게 언급.
5. `POST_CORE / SEASON / MEMORY` — 현재 일감이 이전 사건·계절 변화와 직접 연결될 때 우선 적용.
### 대사 선택 구조
`Work Opening = NPC Voice + Work State + Current Task + Optional History`
`Work Result = 실제 작업 결과 + 숙련/부담 변화 + 필요 시 관계/계절 반응`
- 대사 풀은 최소 `첫 근무 2종 / 재방문 2종 / 같은 반달 반복 2종 / 결과 3종` 정도를 NPC별 시작 목표로 둔다.
- 랜덤은 **같은 상태 안에서 표현 변주를 고르는 용도**로만 쓴다. 인과 상태 자체를 랜덤으로 바꾸지 않는다.
### 예 — 대장장이
- 첫 근무: `품삯 받으러 왔나? 좋아. 먼저 이 날부터 잡아. 각도는 내가 볼 테니 힘으로 밀진 말고.`
- 과거 근무 있음: `전에 갈던 것보다 오늘 건 날이 두껍다. 같은 힘으로 밀면 끝이 뭉개져.`
- 같은 반달 2회차: `손이 아직 기억하고 있을 때 하나 더 하지. 이번 건 네가 각도부터 잡아봐.`
- 3회차 이상: `오늘 여기서 꽤 오래 있었네. 남은 건 반복 작업이야. 서두르지만 않으면 돼.`
- 결과: `끝을 봐. 번쩍이는 것보다 선이 고른 게 중요해.`
### QA PASS
- NPC 이름을 가려도 말투와 업무 관점이 어느 정도 구별되는가.
- 첫 방문/재방문/연속 근무 표현이 실제 이력과 일치하는가.
- 결과 대사가 추상 칭찬이 아니라 `날의 각도 / 물자의 순서 / 손님의 상태 / 길의 흔적`처럼 해당 NPC의 실제 작업을 말하는가.
- Core Aftermath 일감에서는 과거 사건을 구체적으로 기억하되 직업명·성향명은 말하지 않는가.
## v1.2 LOCKED — 상태 우선 대화·결과 선택
대사 다양성은 무작위 문장 수를 늘리는 방식이 아니라 **현재 상태에 맞는 문장만 후보가 되는 구조**로 만든다.
- `첫 활동 / 과거 경험 있음 / 같은 반달 반복 / 관계 단계 / 계절 / Core·Expanded Flag / 수련 누적횟수`를 먼저 판정한다.
- 조건이 없는 과거형 표현을 금지한다. 첫 근무에 `오늘도`, 첫 방문에 `지난번처럼` 같은 문장은 FAIL이다.
- 의뢰는 `왜 지금 이 부탁이 생겼는가`를 대사 안에서 납득할 수 있어야 하며, 완료 결과는 물건·동선·사람·준비 상태 중 하나의 **실제 변화**를 보여준다.
- 개인수련은 `첫 시도 → 손에 익기 시작 → 작은 안정 → 반복 숙련`처럼 누적 횟수와 현재 능력에 맞춰 결과가 변한다. 같은 수련의 반복 결과를 단순 칭찬 교체로 처리하지 않는다.
- Routine의 동일 Task에도 최소 `first / return / same-half-repeat / high-familiarity or mastery` 상태 후보를 준비하되, 필요한 상태가 없으면 억지로 모든 층을 채우지 않는다.
### Dialogue Plausibility QA
각 출력 전에 아래를 모두 통과해야 한다.
1. **시간 일치:** 아직 겪지 않은 일을 기억하지 않는가.
2. **관계 일치:** 현재 관계보다 지나치게 친밀하거나 권한을 주지 않는가.
3. **업무 일치:** NPC의 실제 직업·생활과 맞는 말인가.
4. **상황 일치:** 계절·날씨·Core 후일담과 충돌하지 않는가.
5. **결과 일치:** 선택한 활동으로 실제 생길 수 있는 변화인가.
6. **Voice 일치:** 이름을 가려도 그 NPC답게 들리는가.
7. **중복 방지:** 같은 의미를 Opening/Result/Callback에서 반복하지 않는가.
## v1.3 LOCKED — Interaction Gate · Field Result Plausibility
- **공감 개인수련 해금 대사**는 실제 상호작용 이후에만 가능하다. 아직 아무 NPC/친구와 대화를 나누지 않은 플레이어에게 `지난 대화를 되짚는다`는 결과 문장을 출력하지 않는다.
- **교관 배우기**는 관계 거리감보다 역할 정체성을 우선한다. 교관의 기본 수업은 처음부터 허용하되, 관계가 깊어지면 `더 중요한 책임을 맡기는 대사`와 고급 Variant가 추가될 수 있다.
- 현장활동은 Owner 역할과 실제 공간 상태를 먼저 확정한 뒤 결과 후보를 만든다. 마부=주변 탐방, 경비=마을 순찰, 사냥꾼=사냥의 정체성을 섞지 않는다.
- 사냥 결과는 `현재 체력 / 현재 피로 / 계절·지역 / 이번 사냥의 실제 경로`를 보고 후보를 제한한다. 체력이 낮고 피로가 높은 상태에서 대형 사냥감·장거리 추적 성공 같은 결과를 금지한다.
- 현장 보상은 결과에서 인과적으로 파생되어야 한다. 잡지 않은 동물의 부산물, 보지 않은 길의 지도 정보, 만나지 않은 인물의 관계 보상을 주지 않는다.
- 모든 결과 텍스트는 **State Filter → Voice/Result Candidate → Semantic Collision Guard → Plausibility Check** 순서로 검증한다.
</content>
</page>
