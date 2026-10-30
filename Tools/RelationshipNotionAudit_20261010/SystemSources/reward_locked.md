Here is the result of "fetch" for the Page with URL https://app.notion.com/p/3e25072731a7815abb66cef9bb2f6515 as of 2026-09-21T12:24:39.235Z:
<page url="https://app.notion.com/p/3e25072731a7815abb66cef9bb2f6515" icon="🎁">
<ancestor-path>
<parent-page url="https://app.notion.com/p/3d65072731a78155bec9ee552de6b68a" title="17-3. 마을 NPC Familiarity · Trust 관계 시스템 v1.2 LOCKED"/>
<ancestor-2-page url="https://app.notion.com/p/3d65072731a781939725f5613aca0d99" title="17. EventOwner · NPC 캐릭터 바이블 · 반응 대사 시스템"/>
<ancestor-3-page url="https://app.notion.com/p/3d65072731a78183b0c1ec8d93b48f2a" title="우당탕 원정대 : 내 판타지 직업은? — 게임 기획서·SSOT"/>
</ancestor-path>
<properties>
{"title":"17-3-1. CURRENT 관계 보상 · 방문 동기 · Finale Support v1.0 LOCKED"}
</properties>
<iconMetadata>{"type":"emoji","emoji":"🎁"}</iconMetadata>
<content>
<callout icon="🔒" color="green_bg">
	**v1.0 LOCKED — 2026-09-21**
	플레이어가 직접 이해하고 관리해야 하는 관계 요소는 **친밀도(Familiarity) + 신뢰(Trust)** 두 축만 사용한다. Stage, Trust Evidence, Memory Tag는 내부 판정 데이터이며 별도 세 번째 관계 수치로 노출하지 않는다.
</callout>
## 1. 플레이어에게 보이는 핵심 의미
<table fit-page-width="true" header-row="true">
<tr>
<td>요소</td>
<td>쌓이는 방식</td>
<td>직관적 의미</td>
<td>주요 보상</td>
</tr>
<tr>
<td>친밀도</td>
<td>방문·일하기·배우기·탐방 등 함께 보내는 생활 시간</td>
<td>**이 사람이 내 일상에 자연스럽게 등장한다**</td>
<td>생활 개입, 짧은 도움, 피로/XP/Gold/준비비 등 소규모 상황 보너스, 새 대화</td>
</tr>
<tr>
<td>신뢰</td>
<td>중요한 책임 수행·약속 이행·Core/Expanded/Personal 사건</td>
<td>**중요한 순간에 이 사람이 나를 믿고 돕는다**</td>
<td>특별 부탁, 고급 배우기/Access, 위험 상황 지원, Finale 지원</td>
</tr>
<tr>
<td>친밀도+신뢰</td>
<td>생활 시간과 의미 있는 경험이 모두 충분함</td>
<td>**우리 사이에 특별한 관계 결과가 생긴다**</td>
<td>Personal/Expanded 사건, 깊은 Callback, Finale Variant, NPC별 보너스 엔딩</td>
</tr>
</table>
## 2. 친밀도 Gameplay Payoff — NPC가 먼저 찾아오는 일상
- 친밀도가 충분한 NPC는 플레이어가 해당 NPC를 직접 방문하지 않은 활동에서도 **낮은 빈도의 생활 개입 이벤트**로 등장할 수 있다.
- 개입은 NPC의 직업·성격·현재 위치와 인과적으로 맞아야 한다. 단순 랜덤 버프 캐릭터가 되지 않는다.
- 개입은 기본 Activity 보상을 대체하지 않고 작은 보너스로 붙는다.
- 예시:
	- 디도: 개인수련 중 자세 교정 → 해당 수련 XP 소폭 추가.
	- 뵈뵈/마르다: 일하기 중 상태를 챙김 → 이번 활동 피로 증가 일부 완화.
	- 가이오: 탐방 동선에서 마주침 → 이동 피로/준비 부담 완화 또는 길 정보 추가.
	- 에단/브나야: 현장 활동에서 위험 신호를 먼저 알려줌 → 위험/손실 후보 완화.
	- 바룩: 기록·지식 계열 활동에서 관련 자료 한 줄을 건넴 → 지식/관찰 보조 결과.
	- 루디아/요안나: 필요한 소모품·물자 흐름을 연결 → 비용·Gold·준비 Variant.
- 화면에는 장면을 먼저 보여준 뒤 **\[친밀 효과\]**로 실제 수치 변화를 짧게 표시한다.
- 친밀 효과는 최적 공략의 필수 버프가 아니라, 좋아하는 NPC와 시간을 보낸 사실이 생활 전반에서 돌아오는 보너스다.
## 3. 신뢰 Gameplay Payoff — 중요한 순간의 지원
- 신뢰는 반복 방문만으로 상승하지 않는다. **왜 이 NPC가 플레이어를 믿는지 설명 가능한 Trust Evidence**가 필요하다.
- 신뢰가 쌓이면:
	1. 중요한 부탁/기간 한정 Optional Event.
	2. 고급 배우기·특별 자료·작업대·권한 등 Access.
	3. 탐방/위기에서 더 큰 역할 위임.
	4. C19\~C20 Finale에서 자발적 지원 후보.
- Finale 지원은 플레이어가 NPC를 소환하는 방식보다 **NPC가 스스로 합류하거나 자기 자리에서 지원하는 방식**을 우선한다.
- 전투 참가가 자연스럽지 않은 NPC에게 전투원 역할을 강제하지 않는다. 각 NPC의 전문성으로 지원한다.
	- 경비: 위험 차단/통제.
	- 약초사: 회복/부상 대응.
	- 마부: 이동/우회로/수레 지원.
	- 창고지기: 비축 물자 지원.
	- 대장장이/재봉사: 장비·수선 지원.
	- 사냥꾼: 위험 경로·흔적 지원.
	- 촌장: 사람·자원·지원선 조정.
	- 그 외 NPC도 각 Deep Character Bible의 Competence Boundary를 따른다.
## 4. 사건과 관계의 인과
**관계 수치가 사건 자체를 생성하는 것이 기본이 아니다.**
- 세계에서 먼저 생활 문제·계절 변화·Optional Seed가 발생한다.
- 현재 친밀도·신뢰에 따라 NPC가 플레이어에게 **얼마나 말하는가 / 무엇을 부탁하는가 / 어디까지 맡기는가**가 달라진다.
- 방문은 그 가능성을 발견하는 대표 접점이다.
- 예외적으로 Personal Event는 관계 조건을 Trigger로 사용할 수 있으나, 그 사건이 왜 지금 생기는지 세계 내부 원인이 별도로 있어야 한다.
## 5. 방문의 역할
- 초반: NPC와 생활 기능 발견, 일하기/탐방 등 해금.
- 중반: 좋아하는 NPC와 친밀도를 쌓고, 새 대화·생활 개입·Optional Seed를 발견.
- 후반: 신뢰 기반의 특별 부탁·지원·Finale 가능성을 회수.
- 방문은 XP/Gold 효율 활동이 아니라 **5년 동안 누구와 가까이 살아갈지 선택하는 관계 투자 활동**이다.
### 같은 반달 반복
- 1회차: 정규 방문 대화 + 친밀/Story 후보.
- 2회차: 별도 관계 파밍 버튼이 아니라, 해당 NPC를 좋아해 다시 찾아간 플레이어를 위한 **짧은 일상 재방문 장면**을 우선 검토한다. 보상 수치는 작거나 없을 수 있다.
- 3회차 이상: 기존 감쇠 원칙 유지. 시간/기력은 소비하되 관계·특별 이벤트 파밍 효과 없음.
## 6. 💬 새로운 이야기 표시
- 방문 가능한 NPC에게 **새로운 의미 있는 대화/기회가 생겼을 때만** 작은 말풍선 표시를 사용할 수 있다.
- Routine 대사가 있다는 이유만으로 표시하지 않는다.
- 표시 후보:
	- 새로운 관계 단계 대화.
	- 최근 Core/Memory Callback.
	- 계절·세계 변화에 대한 새 이야기.
	- Optional/Personal Event Seed.
	- 새 Access/구매/특별 선택.
- 기존 상위 메뉴의 `!`는 새 기능이 실제 해금됐을 때만 사용한다는 규칙을 유지한다.
## 7. 관계 기반 Ending Payoff
- 친밀도와 신뢰가 충분히 높은 NPC는 5년 Finale와 원정 출발 장면에서 **NPC별 관계 보너스 Variant**를 가질 수 있다.
- 모든 NPC를 고정 파티원으로 만들지 않는다. Character Bible과 마을 역할을 우선한다.
- 가능한 형태:
	- 원정 동행형.
	- 첫 구간/배웅 구간 동행형.
	- 장비·물자·기록·치료 등 출발 지원형.
	- 마지막 약속/회고형.
- 후속작의 고정 캐스트를 강제 변경하지 않도록, 영구 파티 합류보다 **이번 원정의 특정 구간 동행/지원**을 기본 안전선으로 둔다.
- 관계 보너스 엔딩은 기본 직업/Style 엔딩을 대체하지 않고 추가 후일담으로 붙는다.
## 8. 개발 내부 데이터와 UI 분리
- 내부적으로는 기존 `stage`, `trustEvidenceIds[]`, `memoryTags[]`, `completedPersonalEventIds[]`를 유지할 수 있다.
- 플레이어에게 새로운 세 번째 관계 게이지를 추가하지 않는다.
- Memory는 대사·Callback·엔딩 Variant의 조건으로 사용하며 별도 육성 수치로 관리하게 하지 않는다.
## 9. PASS 기준
- 친밀도가 높아졌을 때 NPC가 플레이어의 **일상에 들어왔다**는 느낌이 있는가.
- 신뢰가 높아졌을 때 NPC가 **중요한 순간에 맡기거나 도와준다**는 차이가 보이는가.
- 관계 효과가 NPC 고유 직업/성격과 연결되는가.
- 특정 NPC를 좋아해 반복 방문한 선택이 후반부까지 실제 게임 경험으로 돌아오는가.
- 관계 공략이 모든 능력/경제 공략의 필수가 되지는 않는가.
- C19/C20 지원 및 엔딩 Variant가 후속작 Canon을 과도하게 고정하지 않는가.
</content>
</page>
