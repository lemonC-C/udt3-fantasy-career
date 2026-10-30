Here is the result of "fetch" for the Page with URL https://app.notion.com/p/3d65072731a7813091aef9e79fd84b11 as of 2026-09-11T13:15:57.607Z:
<page url="https://app.notion.com/p/3d65072731a7813091aef9e79fd84b11" icon="🎲">
<ancestor-path>
<parent-page url="https://app.notion.com/p/3d65072731a781d2bc19fb92bca46462" title="03. 능력치 · 활동 · 성장 · 해금 구조"/>
<ancestor-2-page url="https://app.notion.com/p/3d65072731a78183b0c1ec8d93b48f2a" title="우당탕 원정대 : 내 판타지 직업은? — 게임 기획서·SSOT"/>
</ancestor-path>
<properties>
{"title":"03-5. Expanded Resolver · 다회차 발동 규칙 v1.0 LOCKED"}
</properties>
<iconMetadata>{"type":"emoji","emoji":"🎲"}</iconMetadata>
<content>
<callout icon="✅" color="green_bg">
	**2026-09-11 CURRENT OVERRIDE — Resolver 구조 유지 / 구형 빈도 수치 재산정**
	`Eligible ≠ Triggered`, RunSeed Active Pool, 반달 4 Activity 종료 후 후보 일괄 수집, `No Event`, 최대 1 Expanded, 같은 Save deterministic 재현이라는 **Resolver 구조는 현행 정본**이다.
	다만 아래 `48개 반달 전체 20~30회`는 과거 시간구조의 빈도 후보이므로 **⚪ HISTORICAL**이다. 현행은 **120반달 / 480 Activity**이며 전체 Expanded 체감량은 C01 Vertical Slice와 Y1 콘텐츠 밀도를 확인한 뒤 재산정한다. 구현 데이터는 <mention-page url="https://app.notion.com/p/3d85072731a781c399a7ff75c36a2543"/>의 ExpandedState/Resolver를 따른다.
</callout>
<callout icon="🎲" color="purple_bg">
	**v1.0 LOCKED — 조건 충족과 실제 발동을 분리한다**
	Expanded Activity는 `조건을 만족하면 무조건 보는 보상`이 아니다. 플레이어의 생활 선택이 **후보를 만들고**, 회차마다 다른 Hidden Run Pool과 반달별 Resolver가 실제 발동 여부를 결정한다. 따라서 같은 계획을 세워도 새 회차에서는 다른 작은 이야기를 발견할 수 있다.
</callout>
## 1. 절대 원칙
- **Eligible ≠ Triggered.** 조건을 만족해도 Expanded는 발생하지 않을 수 있다.
- Expanded가 나오지 않은 Routine도 정상적인 완성 결과다.
- Expanded에 메인서사 이해에 필수인 정보, 필수 캐릭터 성장, 필수 보상을 독점시키지 않는다.
- Core Event의 필수 정보는 Core 본문 자체에서 항상 제공한다. Expanded를 본 플레이어는 설명 대신 **Recognition Callback**을 얻는다.
- 같은 세이브를 불러와 발동 결과만 다시 굴리는 방식은 막는다.
## 2. 두 단계 Resolver
### Stage A — Run Pool
새 게임 시작 시 `RunSeed`를 만든다. 이 Seed를 기준으로 Optional Expanded 중 이번 회차에서 실제 발동 가능성이 있는 **Active Run Pool**을 만든다.
- 일반 Micro/Callback/Opportunity는 일부만 Active.
- Rare Expanded는 더 낮은 활성 가중치 사용 가능.
- Core/Seasonal처럼 반드시 필요한 콘텐츠는 이 Pool을 사용하지 않는다.
- 같은 RunSeed와 같은 게임 상태에서는 같은 Active/Dormant 결과를 재현한다.
### Stage B — Half-Month Resolver
반달의 4개 Activity를 모두 확정한 뒤 아래 순서로 처리한다.
1. 네 Activity가 만든 Expanded 후보를 모두 수집한다.
2. Required Flag / Relation / Skill / Season / Cooldown을 검사한다.
3. Active Run Pool에 없는 후보를 제거한다.
4. 해당 반달의 Narrative Load Budget을 검사한다. Core/큰 Seasonal과 충돌하면 Expanded를 억제할 수 있다.
5. `No Event`도 포함한 발생 판정을 한다.
6. 발동하기로 했다면 남은 후보 중 가중치로 최대 1개를 선택한다.
7. 선택되지 않은 후보는 조건이 유지되면 이후 다시 후보가 될 수 있지만 끝까지 나오지 않을 수도 있다.
## 3. 활동 순서 공략 방지
- Expanded는 `Activity 1을 먼저 실행했으니 그 이벤트가 선점`하는 구조로 만들지 않는다.
- **4개 계획 전체를 보고 후보 Pool을 만든 뒤** Resolver가 선택한다.
- 따라서 같은 네 활동을 순서만 바꿨다고 Expanded 종류가 의도치 않게 바뀌지 않는 것을 기본 원칙으로 한다.
## 4. Save/Load와 다회차
- `RunSeed`는 새 회차 시작 시 생성하고 세이브에 저장한다.
- 같은 세이브를 다시 불러오면 같은 PlanIndex + 같은 후보 상태의 Resolver 결과는 동일해야 한다.
- **새 게임을 시작했을 때만** 다른 RunSeed로 새로운 Optional 조합이 가능하다.
- 사용자가 세이브/로드를 자유롭게 해도 다회차 콘텐츠가 `확률 리세마라`가 되지 않게 한다.
## 5. 초기 빈도 후보
정확한 확률은 LOCK하지 않고 프로토타입으로 조정한다.
- 반달당 Expanded 최대 **1회**.
- 후보가 있어도 `No Event` 가능.
- ⚪ **HISTORICAL:** 과거 48개 반달 구조에서는 실제 Expanded 체감량을 약 20\~30회 후보로 검토했다. **현행 120반달에서는 이 숫자를 사용하지 않으며 후속 밀도 시뮬레이션으로 재산정한다.**
- 첫해 봄 6개 반달 테스트에서는 **1\~3회 정도**가 자연스러운지 우선 본다.
- 같은 NPC의 Expanded는 1\~2 계획 단위 Cooldown 후보.
- 최근에 Expanded가 적었던 후보의 가중치를 조금 올릴 수 있지만 **100% 보장 Pity는 두지 않는다.**
## 6. 후보 우선순위는 `중요도`이지 `보장`이 아니다
초기 Weight 방향 후보:
- 최근 Core의 직접 Aftermath Callback: 높음.
- 이미 시작된 Optional Chain의 후속: 높음.
- 새로운 NPC Opportunity/Invitation: 중간.
- 일반 Micro Incident: 중간.
- 같은 NPC의 최근 반복 Variant: 낮음.
단, 높은 Weight도 `무조건 발생`을 뜻하지 않는다.
## 7. Expanded 데이터 필드 후보
```plain text
ExpandedId
OwnerNpcId
TriggerTaskIds[]
RequiredFlags[]
ForbiddenFlags[]
RelationMin
SkillTierMin
SeasonWindow
RunActivationWeight
EncounterWeight
PriorityGroup
CooldownPlans
OncePerRun
ChainGroup
SemanticTags[]
ResultMemoryTags[]
```
## 8. 콘텐츠 계층 분리
<table fit-page-width="true" header-row="true">
<tr>
<td>층</td>
<td>발동 성격</td>
<td>필수 정보</td>
<td>다회차 역할</td>
</tr>
<tr>
<td>Core Event</td>
<td>서사상 보장</td>
<td>가능</td>
<td>선택·Callback 변화</td>
</tr>
<tr>
<td>Seasonal Event</td>
<td>달력 기반 보장/명시 조건</td>
<td>비필수 권장</td>
<td>준비 결과 변화</td>
</tr>
<tr>
<td>Personal Event</td>
<td>별도 관계 규칙</td>
<td>캐릭터 성장 가능</td>
<td>조건에 따른 차이</td>
</tr>
<tr>
<td>Expanded Activity</td>
<td>**Optional / 비보장**</td>
<td>금지</td>
<td>회차별 발견 차이의 핵심</td>
</tr>
</table>
## 9. QA PASS
- 같은 활동 조건을 만족해도 Expanded가 없는 회차가 정상적으로 재미있는가.
- Expanded가 없어도 E01 등 Core를 100% 이해할 수 있는가.
- 새 게임 RunSeed를 바꾸면 같은 24슬롯 계획에서도 다른 Expanded 조합이 실제로 나오는가.
- 같은 세이브를 반복 로드해도 결과가 바뀌지 않는가.
- 반달에 두 Expanded가 겹쳐 대화 피로가 생기지 않는가.
- 선택되지 않은 후보가 다음 계획에 다시 등장해도 인과가 아직 유효한가.
- 특정 Expanded를 못 봤다고 성장/엔딩이 손해라는 느낌이 없는가.
## 10. 바로 다음 구현
첫해 봄 3개월 HTML 프로토타입을 v0.2로 수정한다.
- RunSeed 표시/고정.
- Hidden Active Run Pool 생성.
- 반달 4 Activity 종료 후 후보 일괄 수집.
- `No Event` 포함 Resolver.
- 같은 Seed 재현 / 새 Seed 다회차 비교 버튼.
- 개발자 패널에서만 Candidate / Active / Selected 이유 확인.
</content>
</page>
