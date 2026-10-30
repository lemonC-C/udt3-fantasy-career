Here is the result of "fetch" for the Page with URL https://app.notion.com/p/3d65072731a781939725f5613aca0d99 as of 2026-10-09T17:25:13.896Z:
<page url="https://app.notion.com/p/3d65072731a781939725f5613aca0d99" icon="🧑‍🤝‍🧑">
<ancestor-path>
<parent-page url="https://app.notion.com/p/3d65072731a78183b0c1ec8d93b48f2a" title="우당탕 원정대 : 내 판타지 직업은? — 게임 기획서·SSOT"/>
</ancestor-path>
<properties>
{"title":"17. EventOwner · NPC 캐릭터 바이블 · 반응 대사 시스템"}
</properties>
<iconMetadata>{"type":"emoji","emoji":"🧑‍🤝‍🧑"}</iconMetadata>
<content>
<page url="https://app.notion.com/p/3ee5072731a7811c8271d93320167e6f">17-0. CURRENT NPC 생활대화 제작 정본·전문·검증 — 2026-10-04</page>
<callout icon="📌" color="green_bg">
	2026-10-03 최신 Unity 구현·승인 원문 전문·검증·다음 작업은 위 제작 정본에서 확인한다. 아래 기획 규칙은 유효하며, 과거 제작 재개 기록은 제작 정본의 HISTORICAL 하위 메뉴에 보존한다.
</callout>
<callout icon="🌐" color="green_bg">
	**2026-09-11 World-first NPC Architecture 선행 LOCK 후보** — 본격적인 Core 대본 작성 전에 <mention-page url="https://app.notion.com/p/3d75072731a781a58088e6859bbc886f">17-7. World-first NPC Architecture v1.0 — 13인 Tier A→Deep Lock→Deployment Contract</mention-page>을 우선 적용한다. **마부를 다른 NPC의 성격 템플릿으로 사용하지 않는다.** 먼저 13명이 5년 동안 함께 살아가는 마을의 기능·권한·자원·정보·의존·시간 구조를 공통 좌표계로 계산하고, `전원 Tier A → 13인 Global Audit → 전원 Deep Lock → 전원 Deployment Contract → Core Event` 순서로 진행한다. <mention-page url="https://app.notion.com/p/3d75072731a78158a2dcd38ca14af2cc">17-6. NPC Deep Character Bible Master Schema v1.0 — 행동·판단·관계·Voice 예측 모델</mention-page>은 **Deep Lock 단계의 공통 검증 스키마**로 사용한다. 마부 v1.0은 이미 잠긴 첫 사례지만 다른 인물을 마부에 맞추지 않고 세계 전역 규칙과 상호 대비를 기준으로 설계한다.
</callout>
<callout icon="🧑‍🤝‍🧑" color="purple_bg">
	**Core Event는 의뢰가 아니라 사건이다.** 주된 NPC가 있어도 그가 플레이어에게 일을 부탁해야 할 필요는 없다. 플레이어는 우연히 목격해 끼어들 수도 있고, 친구와 함께 있다가 사건에 휘말릴 수도 있고, 이미 하던 생활 속에서 자연스럽게 한 몫을 맡을 수도 있다. 중후반에는 누적된 Trust와 역할 때문에 직접 부탁·공적 임무가 자연스러워질 수 있으나, 그것을 Core의 기본 시작 형식으로 사용하지 않는다.
</callout>
## ✅ EventOwner 기본 계약 — `퀘스트 제공자`가 아니라 `사건의 중심 인물`
모든 Core Event는 가능한 한 아래 정보를 가진다.
- `EventOwner`: 사건의 발생·이해·결과와 가장 직접적으로 연결되는 핵심 NPC. **플레이어에게 일을 주는 사람이라는 뜻이 아니다.**
- `ParticipationContext`: 플레이어가 왜 그 장면에 있고, 왜 그냥 지나치지 않거나 지나칠 수 없는가.
- `InvolvementMode`: `우연한 목격 / 함께 하던 생활 / 자발적 참여 / 상황상 피할 수 없음 / 공적 책임 / 직접 의뢰` 중 무엇에 가까운가.
- `RequestReason`: **선택 필드.** 실제로 부탁·위임이 존재하는 사건에서만 사용한다. 특히 초반 Core의 필수 전제로 두지 않는다.
- `OwnerAction`: 사건이 터진 순간 EventOwner 자신은 무엇을 하고 있는가. 플레이어의 선택을 기다리며 멈춰 있어서는 안 된다.
- `Stake`: 아무것도 하지 않으면 NPC/공동체에 어떤 문제가 남는가.
- `RewardDomain`: 이 NPC가 실제로 줄 수 있는 것의 범위.
- `CallbackDomain`: 이후 어떤 사건·장소·활동에서 다시 만날 수 있는가.
- `DialogueProfile`: 고유 말투·관심사·반응 방식.
## NPC 캐릭터 바이블 필드
1. **NPC ID / 직책 / 고유 이름** — 이름은 후속 명명 단계에서 잠글 수 있음.
2. **생활 영역** — 공방, 보급, 시장, 약초, 기록, 길, 음악 등.
3. **이 사람이 원하는 것** — 사건에서의 구체적 목표.
4. **강점** — 플레이어가 배우거나 의지할 수 있는 부분.
5. **빈틈/약점** — 완벽한 안내자가 되지 않게 만드는 인간적 한계.
6. **대사 템포** — 짧고 실무적인가, 비유가 많은가, 질문을 많이 하는가 등.
7. **반복 어휘/비유** — 그 사람만의 언어 습관.
8. **플레이어를 보는 방식** — 아이, 친구의 친구, 미래 원정대 후보, 동료 등.
9. **Reward Deck** — 그 사람의 직업·관계에서 실제로 줄 수 있는 것.
10. **Reactive Dialogue Matrix** — 역할/방식/결과/보상 선택에 따른 반응.
## ✅ 대사 레이어
EventOwner 대사는 완전 고유 문장 수백 개를 직접 쓰는 대신 아래 레이어를 조합한다.
- **Voice Base:** 이 NPC만의 말투와 성격.
- **Primary Reaction:** 플레이어가 무엇을 먼저 책임졌는지에 대한 반응.
- **Method Reaction:** 계획형/적응형 등 해결 방식에 대한 반응.
- **Outcome Reaction:** 예방, 숨은 문제 발견, 두 번째 위기 해결 방식에 대한 반응.
- **Reward Reaction:** 마지막 보상 선택에 대한 반응.
최종 출력은 조립식 문장처럼 보이지 않도록 장면별로 자연스럽게 다듬는다.
## ✅ NPC 출연량 원칙
- 모든 사건에 우리야·드보라·디모데를 강제 출연시키지 않는다.
- 일반/조건부 이벤트는 `플레이어 + EventOwner/NPC`만으로 충분히 진행 가능해야 한다.
- 친구 3명은 각자 Core와 막 전환/공동 사건에서 집중적으로 사용한다.
- 반복 NPC는 **다시 만났을 때 과거 행동을 기억하는 대사**가 있어야 존재감이 생긴다.
## 🧪 E01 첫 EventOwner — 마을 보급관
### 역할
- 공동창고와 이웃 마을 배송·비축을 책임진다.
- 과거 원정대에서 보급·운반을 맡아본 경험이 있다.
- 플레이어에게 `원정의 역할은 먼 길에서만 쓰이는 것이 아니다`라는 감각을 행동으로 보여준다.
### 성격 방향 v0.1
- **실무적이고 빠르다.** 문제가 생기면 장황하게 설명하기보다 손부터 움직인다.
- **사람을 숫자로만 보지 않는다.** 물자를 중요하게 여기지만 사람을 희생해서 지키지는 않는다.
- **약속과 준비를 중요하게 여긴다.** `내일 필요한 걸 오늘 이어놓는다`는 사고방식.
- 플레이어가 돈을 선택해도 판단하지 않는다. 일한 만큼 받는 것을 자연스럽게 인정한다.
### 인간적 빈틈
- 자기 책임 영역이 넓어지면 **혼자 너무 많은 것을 챙기려는 경향**이 있다.
- 현장을 잘 알지만 새로운 방식에는 처음엔 조금 신중하다.
### 대사 템포
- 한 문장 짧게.
- 구체적 사물·시간·수량·길을 자주 언급.
- 추상적인 교훈을 직접 말하지 않는다.
### 반복 표현 후보
- `내일 필요한 걸 오늘 놓치면 안 되지.`
- `일은 손이 아니라 흐름이 막힐 때 멈추는 거야.`
- `일한 만큼 받는 게 맞지.`
- `다음에 네가 손이 필요하면 나부터 찾아와.`
### 금지
- `넌 수호자답구나`처럼 숨은 직업명을 직접 말하지 않는다.
- 플레이어의 선택을 신앙·도덕 평가로 번역하지 않는다.
- 모든 결과를 같은 `잘했어`로 끝내지 않는다.
## ✅ 현재 진행 상태
- 마을 핵심 NPC는 **13명으로 v1.0 LOCKED**.
- 13 NPC × 9 능력치 커버리지 검증 완료.
- 마을 NPC 전용 **관계·신뢰 4단계 시스템**을 추가하고, 과거 선택은 점수보다 `Memory Tag`로 기억하는 구조를 채택한다.
- 우리야·드보라·디모데는 시작부터 친한 친구이므로 관계·신뢰 수치 시스템에서 제외한다.
## ✅ 다음 작업 — World-first Pipeline
1. <mention-page url="https://app.notion.com/p/3d75072731a781a58088e6859bbc886f">17-7. World-first NPC Architecture v1.0 — 13인 Tier A→Deep Lock→Deployment Contract</mention-page>의 World-first NPC Architecture를 검증·잠근다.
2. **13 NPC 전원의 Tier A**를 먼저 작성한다. 마부는 v1.0 정본에서 비교용 Tier A 요약만 추출한다.
3. `Function / Authority / Resource / Information / Dependency / Competence / Perception / Stress / Voice / 5-Year Necessity` 전역 감사를 실시하고 겹침·공백을 먼저 수정한다.
4. 전역 감사가 끝난 뒤 나머지 12 NPC를 <mention-page url="https://app.notion.com/p/3d75072731a78158a2dcd38ca14af2cc">17-6. NPC Deep Character Bible Master Schema v1.0 — 행동·판단·관계·Voice 예측 모델</mention-page> 기준으로 **Deep Lock**한다.
5. 전원 Deep Lock 후 각 NPC의 **Deployment Contract**와 13인 전역 배치·의존·출연 밀도 감사를 완성한다.
6. 그 뒤에만 Core Event 설계로 복귀한다. 기존 C01은 보류 상태로 보존하고 NPC 세계 설계 완료 후 회귀 검증한다.
<page url="https://app.notion.com/p/3d65072731a78197ad27fe09af3c9f98">17-1. 1막 핵심 반복 NPC 로스터 v1.0 LOCKED</page>
<page url="https://app.notion.com/p/3d65072731a7814cb91dcfa2dcac9a8a">17-2. 13 NPC × 9 능력치 커버리지 검증 v1.0</page>
<page url="https://app.notion.com/p/3d65072731a78155bec9ee552de6b68a">17-3. 마을 NPC Familiarity · Trust 관계 시스템 v1.2 LOCKED</page>
<page url="https://app.notion.com/p/3d65072731a7815aa65ae5f7ed725968">17-4. 13 NPC 성격 대비표 · 캐릭터 실루엣 v0.1</page>
<page url="https://app.notion.com/p/3d65072731a781f39fbae874620ae6d1">17-5. 마부 Character Bible v0.1 — E02 EventOwner 후보</page>
<page url="https://app.notion.com/p/3d75072731a78158a2dcd38ca14af2cc">17-6. NPC Deep Character Bible Master Schema v1.0 — 행동·판단·관계·Voice 예측 모델</page>
<page url="https://app.notion.com/p/3d75072731a781a58088e6859bbc886f">17-7. World-first NPC Architecture v1.0 — 13인 Tier A→Deep Lock→Deployment Contract</page>
<page url="https://app.notion.com/p/3d85072731a781eca4cfd817a2accd63">17-8. NPC Deployment Contract Master v1.0 LOCKED — 자연스러운 출연·역할·빈도 경계</page>
<page url="https://app.notion.com/p/3d85072731a781efb011d4e26f3961e7">17-9. 5년 NPC Network/World Simulation Master v1.0 LOCKED — 평시·계절·동시사건·부재·Final 분산 검증</page>
<page url="https://app.notion.com/p/3d85072731a7814da2dcf3bd8a8768c4">17-9-1. 5년 NPC Network/World Simulation v1.0 PASS — 대표 5년 Run · 동시사건 · 부재 · Final Stress</page>
<page url="https://app.notion.com/p/3d85072731a78158baa9cc536105d968">17-10. 마을 Location Bible v0.1 CURRENT — 생활 기능·사건 공간·배경 제작 기준</page>
<page url="https://app.notion.com/p/3f45072731a781c9bcd6eecde7ba58b4">17-11. CURRENT NPC Visual Character Bible v1.0 OWNER LOCKED — 화풍·6표정·한 명씩 제작</page>
</content>
</page>
