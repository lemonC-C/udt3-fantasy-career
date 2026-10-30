Here is the result of "fetch" for the Page with URL https://app.notion.com/p/3e25072731a7812ebccad95f1d34ea5c as of 2026-09-21T12:28:13.837Z:
<page url="https://app.notion.com/p/3e25072731a7812ebccad95f1d34ea5c" icon="📊">
<ancestor-path>
<parent-page url="https://app.notion.com/p/3d65072731a78155bec9ee552de6b68a" title="17-3. 마을 NPC Familiarity · Trust 관계 시스템 v1.2 LOCKED"/>
<ancestor-2-page url="https://app.notion.com/p/3d65072731a781939725f5613aca0d99" title="17. EventOwner · NPC 캐릭터 바이블 · 반응 대사 시스템"/>
<ancestor-3-page url="https://app.notion.com/p/3d65072731a78183b0c1ec8d93b48f2a" title="우당탕 원정대 : 내 판타지 직업은? — 게임 기획서·SSOT"/>
</ancestor-path>
<properties>
{"title":"17-3-3. NPC Dialogue Production Budget v0.1 CANDIDATE — 5년·다회차 대사 제작량"}
</properties>
<iconMetadata>{"type":"emoji","emoji":"📊"}</iconMetadata>
<content>
<callout icon="📊" color="blue_bg">
	**v0.1 CANDIDATE — 2026-09-21**
	목표는 5년·480슬롯·13 NPC·다회차를 감당하면서도 모든 방문을 고유 대본으로 만드는 과잉 제작을 피하는 것이다. 아래 수치는 **출시용 풍성한 목표치 후보**이며 Owner 승인 전 LOCK하지 않는다.
</callout>
## 1. 플레이 빈도 기준
- 현행 균형 프리셋은 연간 96 Activity 중 방문 약 10회 → 5년 약 **50회 방문**을 대표 기준으로 본다.
- 관계 중심 플레이는 약 70\~100회 방문도 자연스럽다.
- 특정 NPC를 매 반달 1회 찾으면 5년 **120회**, 2회 찾으면 **240회**까지 가능하다.
- 따라서 120\~240개의 완전 고유 대본을 한 NPC에게 작성하지 않는다. 상태 기반 Pool·계절·Callback·선택 분기·짧은 재방문 장면을 조합한다.
## 2. NPC 1명당 권장 제작량 — Rich Target
<table fit-page-width="true" header-row="true">
<tr>
<td>계층</td>
<td>NPC당 권장</td>
<td>13 NPC 합계</td>
<td>성격</td>
</tr>
<tr>
<td>첫 일반 방문</td>
<td>1</td>
<td>13</td>
<td>3선택 정규 대화</td>
</tr>
<tr>
<td>Stage0 Routine</td>
<td>4</td>
<td>52</td>
<td>이드로 A\~D가 Reference</td>
</tr>
<tr>
<td>Stage1 Routine</td>
<td>3</td>
<td>39</td>
<td>낯익은 사이의 변화</td>
</tr>
<tr>
<td>Stage2 Routine</td>
<td>2\~3</td>
<td>26\~39</td>
<td>신뢰·작은 책임 공유</td>
</tr>
<tr>
<td>Stage3 Routine</td>
<td>2\~3</td>
<td>26\~39</td>
<td>깊은 관계·판단 공유</td>
</tr>
<tr>
<td>같은 반달 2회차 Micro</td>
<td>6\~8</td>
<td>78\~104</td>
<td>2\~4블록, 선택 없음 또는 매우 짧음</td>
</tr>
<tr>
<td>계절/연차 Flavor</td>
<td>4\~6</td>
<td>52\~78</td>
<td>Opening/Closing Variant 중심</td>
</tr>
<tr>
<td>Core/Memory Callback</td>
<td>6\~8</td>
<td>78\~104</td>
<td>과거 행동 구체 회수</td>
</tr>
<tr>
<td>친밀 효과 Cameo</td>
<td>4\~6</td>
<td>52\~78</td>
<td>다른 Activity에 NPC가 먼저 등장</td>
</tr>
<tr>
<td>Trust/Personal/Optional</td>
<td>2</td>
<td>26</td>
<td>30초\~2분 중형/장형 장면</td>
</tr>
<tr>
<td>Finale Support</td>
<td>1</td>
<td>13</td>
<td>C19/C20 자발 지원</td>
</tr>
<tr>
<td>관계 보너스 Ending</td>
<td>1</td>
<td>13</td>
<td>NPC별 출발/동행/지원/약속 Variant</td>
</tr>
</table>
**권장 총량:** NPC당 약 **35\~42개 고유 관계/방문 콘텐츠 단위**, 13명 전체 약 **455\~546개**. 이드로 온보딩 같은 특수 장면은 별도다.
## 3. 대사 블록 환산 후보
- 정규 3선택 Routine 1개: 약 11\~16개 작성 블록.
- Micro/Cameo/Callback 1개: 약 2\~5블록.
- Personal/Optional: 약 20\~35블록.
- Finale/Ending: 약 6\~12블록.
- 위 Rich Target을 실제 문장으로 환산하면 **방문·관계 계층만 약 3,500\~4,500개의 고유 작성 블록**이 현실적인 상한 후보다.
- 5,000블록을 넘기기 시작하면 새 문장 수보다 상태 QA·중복 검수·Voice 유지 비용이 급격히 커지므로, 먼저 3,500\~4,500 범위에서 실제 플레이 반복감을 측정한다.
## 4. 제작량을 늘릴 때 우선순위
1. 새 Routine 수를 무작정 늘리기보다 **Stage 변화가 느껴지는 대화**를 우선한다.
2. 다음으로 친밀 효과 Cameo와 Memory Callback을 늘린다. 같은 NPC가 다른 Activity에 나타나므로 체감 다양성이 크다.
3. 최애 NPC 플레이를 위해 값싼 Micro 장면을 충분히 만든다. 긴 대사보다 2\~4블록 생활 순간 6\~8개가 반복 피로를 더 잘 줄인다.
4. Personal/Optional은 NPC당 2개를 먼저 완성한 뒤 실제 플레이에서 부족할 때 3번째를 추가한다.
5. 계절 Flavor는 전체 대본을 새로 쓰지 않고 Opening/소품/한두 문장만 바꾼다.
## 5. 다회차 대응 원칙
- 다회차 다양성은 랜덤 대사 숫자를 끝없이 늘리는 방식이 아니다.
- `Year + Season + Familiarity/Trust + Core Memory + Recent Activity + Personal Event State`로 후보 Pool을 달리한다.
- 동일 Routine의 플레이어 선택을 바꾸면 다른 반응을 볼 수 있어, 하나의 장면도 다회차 가치가 있다.
- RunSeed가 달라져 사건/생활 배치가 달라지면 Callback 순서도 달라질 수 있다.
- 이미 본 장면 빠른 Skip/요약 기능과 함께 사용한다.
## 6. 제작 단계 권장
### P1 — 기준 NPC 1명 완성
이드로를 기준으로 Stage0\~3 + Micro + 친밀 Cameo + Personal + Finale + Ending까지 완성해 실제 5년 반복감을 검증한다.
### P2 — 4명 Pilot
이드로 + 서로 Voice/기능이 크게 다른 3명을 더 선택해 제작량·중복률·작업시간을 측정한다.
### P3 — 13명 확장
Pilot에서 장면당 평균 블록 수와 반복 체감이 확인된 뒤 13명 전체로 확장한다.
## 7. Historical Scale 처리
<callout icon="⚪" color="gray_bg">
	기존 <mention-page url="https://app.notion.com/p/3d65072731a7819f88c1ed2614bb17b0"/>의 `Routine 377~624블록 / 전체 1,100~1,600블록`은 5년·480슬롯·친밀 Cameo·Finale 관계 회수 이전의 **초기 규모 추정**으로 보존한다. 현행 제작 예산은 이 문서에서 새로 검증한다.
</callout>
## 8. Owner Review Gate
- Rich Target 35\~42개/NPC가 과도하지 않은가.
- Stage1\~3 Routine을 3/2\~3/2\~3개로 두는 것이 충분한가.
- 같은 반달 2회차 Micro 6\~8개가 최애 NPC 반복 방문을 충분히 받쳐주는가.
- 방문·관계 계층 3,500\~4,500블록 상한을 실제 제작 목표로 잠글지 Pilot 후 재조정할지 결정한다.
</content>
</page>
