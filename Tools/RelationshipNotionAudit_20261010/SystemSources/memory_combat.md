Here is the result of "fetch" for the Page with URL https://app.notion.com/p/3e65072731a781a0a2bbf79fabae3f35 as of 2026-10-05T15:55:13.362Z:
<page url="https://app.notion.com/p/3e65072731a781a0a2bbf79fabae3f35" icon="🃏">
<ancestor-path>
<parent-page url="https://app.notion.com/p/3d65072731a7812191edc31da302a69a" title="13. 전체 설계 워크플로우 · 결정 게이트 · 남은 과제"/>
<ancestor-2-page url="https://app.notion.com/p/3d65072731a78183b0c1ec8d93b48f2a" title="우당탕 원정대 : 내 판타지 직업은? — 게임 기획서·SSOT"/>
</ancestor-path>
<properties>
{"title":"13-9. 기억 카드 Combat System v0.2 CURRENT LOCKED — Y3+ 희귀 Encounter · 기억전투 Core Loop"}
</properties>
<iconMetadata>{"type":"emoji","emoji":"🃏"}</iconMetadata>
<content>
<callout icon="📌" color="blue_bg">
	2026-10-06 최신 구현·카드 연결 상태: <mention-page url="https://app.notion.com/p/3ef5072731a7819f8485f70a06930805">13-9-5. CURRENT 기억 카드 연결 준비 — Phase7 접수 · 능력 경로 · Canon Gap · 2026-10-06</mention-page>. Phase7 Core 원고는 LOCK 완료, Unity 이식은 별도 진행입니다. 아래 과거 제작 로그의 '다음 P0'나 HOLD는 작성 당시 기록이며 현재 순서는 <mention-page url="https://app.notion.com/p/3f05072731a78133a8cae94f1d5de59b"/>를 따릅니다. 전투 계산·8장/7턴/3축/5결과 규칙은 유지합니다.
</callout>
<callout icon="🔟" color="green_bg">
	**2026-10-05 CURRENT JOB OVERRIDE — Memory / Combat도 10직업 v3.0**
	직업 연계·기억 분포·후속 Job Resolver는 현행 10직업과 C01\~C18 Responsibility72 LOCK을 따른다. 아래의 ‘현행 8직업’ 문구는 2026-10-04 당시의 HISTORICAL override이며 현재 직업 연계 규칙으로 사용하지 않는다.
	전투의 7턴·3축·기세/여유·기억카드 규칙 자체는 이번 Job 정리로 변경하지 않는다.
</callout>
## 최신 제작 인계 — 기억 카드 본편 연결 준비 / 2026-10-05
<mention-page url="https://app.notion.com/p/3ef5072731a7819f8485f70a06930805">13-9-5. CURRENT 기억 카드 연결 준비 — Phase7 접수 · 능력 경로 · Canon Gap · 2026-10-06</mention-page>에 최신 코드/정본 대조와 Canon Handoff Gap을 정리했다. P0-1·P0-1B·P0-2 공통 규칙은 LOCKED다. 실제 비Core 카드의 승인 Capture Route/Imprint/영구 ID 연결표는 이번 조사에서 확인되지 않아 생활 자동 지급은 아직 연결하지 않았다. 다음 최소 단위는 본편과 분리한 기억 보유·중복 방지 공통부 검증이며 실제 지급에는 카드1장의 확정 연결표가 필요하다.
**직업 정본 주의:** 아래 8직업 override는 과거 상태다. <mention-page url="https://app.notion.com/p/3ef5072731a781ff8a74e1ae6f9073c2"/>에서 현행10직업·Core18 책임72개가 OWNER APPROVED/LOCKED로 확정됐다. Style/Stat/Runtime migration까지 완료됐다는 뜻은 아니며, 이번 조사에서 Core·Save14를 수정하지 않았다. 카드 축과 직업의 직접 환산 금지는 유지한다.
T01 UI 최신 근거는 하위13-9-4/04의2026-10-05 기록과 CombatBadge_20261005/play-01의44화면 PASS다. 아래40화면 보고는 이전 스냅샷으로 보존한다.
## 최신 Unity 구현 — T01 독립 기억 전투 / 2026-10-04
<mention-page url="https://app.notion.com/p/3ef5072731a781c9b7d2ccef179ebbb4">13-9-4. CURRENT Unity 기억 전투 T01 — 독립 계산·7턴 테스트 2026-10-04</mention-page>: 승인 v05의8장·7턴·3축·5결과를 독립 Unity 메뉴로 구현했다. 최종 계산832대결·1,028seed, HTML 체험 연결 후 실제 가로2크기·40화면·5결과×2 통과. C#오류/경고0, 기존 생활·Core835파일 및 저장 불변, Save14 유지. **Owner 전투 플레이 확인 대기**다.
전문은 T01 하위01, 최신 구현/검증은 <mention-page url="https://app.notion.com/p/3ef5072731a78197a816f6b5841def27"/>, 계산·정본 계약은03에 보존한다. 이전02 보고는 HISTORICAL 하위로 이동했다. 초기 재로드·입력 검사 문제의 수정 이력도 기록했다. 승인 도입·원본 새싹 이미지·공격/피격 반응·원문 턴 결과·7턴 기록·종료 후 전체 행동 순서를 표시한다. 예시 카드는 실제 생활 획득 기록이 아니고 보상·조우·전투 저장·8직업 기억분포를 연결하지 않았다. 아래 현재 전투 설계·승인 이력은 그대로 유효하며 T01은 그중 독립 계산 시험 범위다.
<callout icon="🃏" color="green_bg">
	**2026-10-04 CURRENT JOB OVERRIDE — 8직업**
	기억 카드 Combat의 실행·통찰·연결 3축, 7턴·여유/기세·숨은 분배 정본은 유지한다.
	직업 연계 대상만 현행 8직업 **수호자 · 치유자 · 개척자 · 장인 · 상인 · 예언자 · 음유시인 · 지도자**로 바뀐다.
	어떤 직업도 기억 축을 전용으로 가지지 않는 원칙은 그대로이며, 장인은 기존 연금술사 표현 자원을, 음유시인은 기존 전령 표현 자원을 필요 시 흡수한다.
	구체적인 8직업 전투 표현·카드 획득 분포는 Core Responsibility Rebuild 이후 별도 감사한다.
</callout>
<callout icon="🃏" color="purple_bg">
	**CURRENT LOCK — 2026-09-26 / T01 HTML Prototype v0.5 체감 승인**
	후반 전투의 **기억 카드 기반 Encounter Core Loop**를 잠근다. 일반전 Prototype Baseline은 `7턴 / 전투 기억 8장 / 카드 합계 5 / 적 위협은 3축 합계만 공개 / 실행·통찰·연결 개별값 숨김 / 차이값만큼 기세·여유 감소 / 사용한 카드는 해당 전투에서 재사용 불가`다. 적의 숨은 분배와 행동 순서는 매 조우 달라질 수 있으며, 플레이어는 행동 묘사와 이전 결과로 추론한다. 수치 밸런스는 후속 테스트에서 조정할 수 있으나 이 Core Loop를 임의로 다른 전투 장르로 대체하지 않는다.
</callout>
## 1. 상위 정본과의 연결
- 현행 5년 구조·Combat 빈도·연차는 <mention-page url="https://app.notion.com/p/3d85072731a781b995f5ef16000eefbb"/>을 유지한다.
- **일반 Combat/위험 Encounter는 Y3 이후**, 3\~5년차 전체에서 **총 6\~10회**를 기준으로 한다.
- 과거 Macro Calendar의 세부 사건명은 현행 지워진 이름 서사와 충돌할 경우 사용하지 않는다. 다만 **Y1\~Y2 생활·관계 축적 → Y3부터 드문 전투 해금**이라는 리듬은 유지한다.
- 전투는 Core/Seasonal/Return Expedition보다 우선하지 않으며, 전투 RPG로 장르가 바뀌지 않게 한다.
## 2. 기억 카드의 역할
- 플레이어는 **Y1\~Y2부터** 활동·사건·NPC 관계·Familiarity/Trust·공동 기억 등 조건을 통해 기억 카드를 얻을 수 있다.
- 카드에는 전투 전에는 의미를 완전히 알 수 없는 **숫자/기호 정보**가 표시될 수 있다.
- 플레이어는 초반에는 카드를 5년의 경험과 기억을 수집하는 요소로 받아들이고, Y3의 첫 전투에서 이 카드들이 실제 위기 해결 자원이라는 사실을 체험하게 하는 방향을 우선 검토한다.
- 카드 획득량·카드 성능이 **직업 판정을 직접 결정하지 않는다**. 직업은 기존대로 Core에서 반복해서 맡은 Primary Responsibility의 흔적으로 판정한다.
- 같은 최종 직업이라도 어떤 활동·관계·능력을 쌓았는지에 따라 보유한 기억 카드와 전투 방식이 달라질 수 있어야 한다.
## 3. 전투 조우와 11종 세계 존재
- 《달려라 달려》의 **캐릭터화된 하단 장애물 11종**을 1편의 드문 Encounter 대상 후보로 사용한다.
- 최신 디자인 기준의 계보는 `T01 새싹 → T02 그루터기 → T03 선인장 → T04 산호 → T05 성벽바위 → T06 기둥 → T07 호수 목재 구조물/이정표 계열 → T08 번개구름 → T09 해골더미 → T10 검은암석 → T11 물방울구름`으로 본다. 정확 표시명은 별도 Asset/Theme SSOT와 재대조해 LOCK한다.
- 이들은 반드시 악한 몬스터일 필요가 없다. 같은 세계에 살아가는 작은 존재·현상·길의 방해자로 보고, 활동 중 영역·물자·환경 때문에 충돌할 수 있다.
- 전투 승리는 살해가 아니라 **기세를 꺾음 / 물러나게 함 / 진정시킴 / 길을 확보함** 등의 표현을 우선 검토한다.
- Y1\~Y2에도 Cameo·소문·멀리서 목격하는 장면은 가능하지만, 일반 카드 전투는 해금하지 않는다.
## 4. 기존 장애물 자산의 전투 번역 후보
- **하단 장애물 11종:** 적/Encounter Actor 후보.
- **테마별 Special 장애물 11종:** 해당 Actor의 대표 기술·패턴 후보.
- **상단 장애물 11종:** 캐릭터가 아닌 전투 환경·위험·Field Condition 후보.
- 예: T01 새싹 Encounter에서 꽃잎바람이 대표 행동으로 등장하고, 주변 상단 구조물은 Field Condition으로 작동하는 식이다.
## 5. Encounter 발생 원칙
- 별도 전투하러 가기 활동을 기본으로 만들지 않는다.
- **일하기 / 탐방 / 의뢰·공동작업 / 특정 Core·Optional Event** 안에서 자연스럽게 발생하는 Encounter로 둔다.
- 예: 약초방 일하기 → 초장 약초 채집 → 특정 연차/계절/History 조건 충족 → 새싹 조우.
- 단순 확률 랜덤 몬스터 소환은 금지한다. 장소 + 연차 + 활동 + 세계 상태 + 미체험 여부 + 필요 시 관계/능력/History를 통과한 후보 중 Resolver가 결정하는 방향을 우선한다.
- 한 회차에서 11종 전부를 반드시 만나게 하지 않는다. 재회차마다 다른 조우가 살아남아야 한다.
## 6. CURRENT LOCK과 남은 미결정 분리
### LOCKED Core Loop
1. 카드의 3축은 **실행 / 통찰 / 연결**.
2. 일반 기억 카드 Prototype Budget은 **합계 5**를 기준으로 하며 0도 허용한다.
3. 일반 Encounter Prototype Baseline은 **7턴 / 전투 기억 8장**.
4. 한 턴에 카드 1장을 사용하고, 사용한 기억은 해당 전투에서 재사용하지 않는다.
5. 적은 실행/통찰/연결 개별값을 숨기고 **합계 위협만 공개**한다.
6. 같은 축의 `플레이어 카드 수치 - 적 숨은 수치` 차이를 그대로 적용한다. 양수면 적 기세 감소, 음수면 플레이어 여유 감소, 0이면 상쇄.
7. 적 기세 0이면 즉시 종료. 플레이어 여유 0이면 기절.
8. **완전 해결 = 전투 종료까지 여유 손실 0**. 그 외는 해결 / 버텨냄 / 후퇴 / 기절로 판정한다.
9. T01 Prototype에서는 숨은 분배와 행동 순서를 매판 바꾸는 방식이 추론 재미를 만든다는 체감을 확인했다.
### 아직 미결정
1. 전체 보유 카드 수 / 실제 덱·손패·드로우 UI를 둘지 여부.
2. 기억 카드의 획득 조건·분배 생성 규칙·중복·깊어짐/효과 부여 방식.
3. 9능력치·NPC 관계·장비·피로가 카드전투에 어디까지 연결되는지.
4. 11종 Actor별 위협 범위·분배 Pool·기세·특수행동·다수전.
5. Encounter 정확 확률·Cooldown·Budget 수치.
6. 결과별 보상 수치.
7. C20 Finale가 일반 규칙을 어떻게 확장하는지.
## 7. 다음 설계 Gate
### Gate A — 카드 1장의 문법
먼저 기억 카드 1장을 완성한다. `획득 출처 → 표시 정보 → 숨은 숫자 → 전투 사용 → 결과 → 기억 Callback`까지 하나로 연결한다.
### Gate B — 3\~5턴 전투 한 판
`약초방 일하기 → 초장 채집 → T01 새싹 조우`를 Reference Encounter로 삼아 3\~5턴짜리 한 판을 종이 프로토타입으로 완성한다.
### Gate C — 숫자와 덱 구조
Reference Encounter를 실제로 돌려본 뒤 카드 숫자 의미, 손패, 드로우, 승리 조건을 결정한다. 숫자를 먼저 정하고 이야기를 끼워 맞추지 않는다.
### Gate D — 직업·능력·관계 연결
카드게임이 직업 판정을 오염시키지 않는지 검증한 뒤 9능력치·10직업·13 NPC 관계를 연결한다.
### Gate E — 11종 확대와 C20
T01이 재미있고 이해 가능할 때만 T02\~T11로 확장한다. C20은 일반 전투 규칙이 잠긴 뒤 별도 Final Payoff 설계를 진행한다.
## 8. 현재 가장 작은 Reference 질문
> **플레이어가 2년 넘게 모아 온 카드 6\~10장 중 몇 장을 손에 들고, T01 새싹의 행동을 읽으며 3\~5턴 동안 무엇을 판단하면 재미있는가?**
이 질문에 답하기 전까지 카드 희귀도·수백 장 수집·복잡한 콤보·11종 전체 밸런스를 먼저 만들지 않는다.
<page url="https://app.notion.com/p/3e65072731a7813b941bcd7fec7f0aa1">13-9-1. 11종 Encounter Actor 행동 설계 v0.1 REVIEW — 실행·통찰·연결 / 기세·여유</page>
<page url="https://app.notion.com/p/3e65072731a781328efee7a626b24153">13-9-2. 기억 카드 전투 기본 대결 공식 v0.1 APPROVED — 숨은 3축 · 차이값 피해 · 제한 턴 기세전</page>
<page url="https://app.notion.com/p/3e65072731a78160a9a5db11e2429642">13-9-3. 7턴 결과 판정 · 여유/기세 · 숨은 분배 v0.5 CURRENT LOCKED</page>
## 9. 2026-09-26 OWNER LOCK — Memory Card Lifecycle P0-1
<callout icon="🔒" color="green_bg">
	**P0-1 기억 카드 생성·획득 문법 LOCK**
	기억 카드는 활동 보상이나 별도 성장 스탯이 아니라, 플레이어가 실제로 살아낸 구체적인 **Memory Beat**가 응결된 것이다. 카드 획득·3축·직업·능력치·관계는 아래 경계를 유지한다.
</callout>
1. **Memory Tag와 Memory Card를 분리한다.** 모든 중요한 경험은 Memory/Callback으로 남을 수 있지만 모든 기억이 전투 카드일 필요는 없다.
2. **카드는 활동 완료 보상이 아니라 구체적인 Memory Beat에서 생성한다.** 장면에 이름을 붙일 수 있고, 플레이어가 실제로 한 행동이 있으며, 기존 기억과 구별되는 경험일 때 카드 후보가 된다.
3. **Memory Beat를 실제로 경험했다면 카드 획득 자체에는 별도 드롭 RNG를 두지 않는다.** 다회차 랜덤은 카드 드롭이 아니라 Memory Beat가 어떤 회차에서 등장하는가에 둔다.
4. **단순 반복 횟수만으로 카드를 지급하지 않는다.** 같은 일하기·배우기·탐방을 반복했다는 이유만으로 카드가 쌓이지 않는다. 반복은 기존 XP·Gold·Familiarity·피로·해금 구조를 따른다.
5. **같은 Memory Family에서 동일 Base Card를 중복 생성하지 않는다.** 비슷한 경험의 반복은 새 카드보다 후속 Variant·Callback·깊어짐 후보로 처리한다.
6. **Familiarity/Trust는 카드의 힘이나 자동 획득 보상이 아니다.** 관계는 Memory Beat가 생길 수 있는 새로운 장면·부탁·Access를 여는 조건으로 사용한다.
7. **성공·부분성공·실패 모두 기억 카드가 될 수 있다.** 실패했다고 약한 카드가 되는 구조를 만들지 않는다.
8. **Y3 첫 일반 Encounter 이전 자연 보장 목표는 Base Memory 약 10장, 기술적 안전선은 8장**으로 둔다. 8장 미만이면 기본 카드를 임의 지급하기보다 자연스러운 Memory Beat를 먼저 보장한다.
9. **한 회차 Base Memory 총량은 약 18\~24장을 1차 제작 목표로 검토한다.** 하드 인벤토리 제한은 두지 않으며 정확 수량은 전체 콘텐츠 Pool 설계 후 튜닝한다.
10. **실행/통찰/연결은 9능력치를 압축해 표현할 수 있지만 능력치 수치에서 자동 계산하지 않는다.** 기본 친연성은 실행↔체력·기민·재주 / 통찰↔지식·관찰·직감 / 연결↔공감·통솔·창의지만 실제 카드 분배는 해당 장면에서 무엇을 했는가를 우선한다.
11. **어떤 직업도 특정 기억 축을 전용으로 가지지 않는다.** 10직업 모두 실행·통찰·연결 세 방식으로 표현될 수 있다.
12. **Y3\~Y4부터 드러나는 직업 흔적은 카드 숫자를 직접 올리지 않는다.** 직업적 성장은 `길의 습관 / 직업적 개입`처럼 위기에서 기억을 사용하는 방식과 상황 처리의 표현을 바꾸는 방향을 우선한다.
13. **다회차 확률은 카드 드롭 확률이 아니라 Memory Beat Resolver에 둔다.** 조건을 통과한 후보 Beat 중 RunSeed·계절·관계·History·최근 기억 Family 등에 따라 가중 선택하고, 실제 Beat를 경험하면 해당 카드는 확정 획득한다.
### 역할 경계
- **9능력치:** 무엇을 잘할 수 있는가.
- **기억 3축:** 그 경험에서 무엇을 했는가.
- **10직업:** 여러 Core에서 반복해서 무엇을 책임졌는가.
- **Familiarity/Trust:** 누구와 얼마나 함께 살았고 왜 서로 믿는가.
- **Memory Card:** 실제로 살아낸 어떤 순간이 이후 위기에서 다시 떠오르는가.
직업 판정은 계속 기존 Core Responsibility/JobEvidence가 담당하며 Memory Card 획득량·분포·성능은 JobEvidence를 직접 증가시키지 않는다.
## 10. 2026-09-26 OWNER LOCK — Memory Candidate Library · 다회차 획득 구조
<callout icon="🔒" color="green_bg">
	**P0-1 후보 Library / Run Collection LOCK**
	게임 전체에는 넓은 Memory Candidate Library가 존재하지만 한 회차에 전부 획득하지 않는다. 카드 수집이 삶의 선택을 지배하지 않도록 **카드 드롭 확률이 아니라 Memory Beat 등장 조건과 가중치**로 다회차 차이를 만든다.
</callout>
### Base Memory Candidate Library — 현행 1차 기준
- **NPC Memory:** 13장 — 핵심 NPC 13명당 대표 후보 1장.
- **Ability Memory:** 9장 — 9능력 각각이 실제 삶에서 빛난 대표 경험 후보 1장.
- **Core Memory:** 20장 — Core20 각각 카드 후보 1장. Core 완료만으로 자동 지급하지 않고 해당 Memory Beat 성립 시 획득.
- **Friend Memory:** 3장 — 우리야·드보라·디모데 각 대표 후보 1장.
- **Festival Memory:** 5장 — 5년간 새봄 대축제 연차별 후보 1장.
- **Seasonal Memory:** 20장 — 5년 × 계절 4회의 Seasonal Event별 후보 1장.
- **Return Memory:** 6\~8장 — 현행 한 회차 Return Expedition 실제 발동 수 기준 후보. 향후 전체 Return Event Pool이 확대되면 Library 수는 별도 재계산 가능.
- **Birthday Memory:** 5장 — 5년의 생일별 후보 1장.
- **현행 단순 합산 Base Candidate 기준:** **81\~83장**.
### Run Memory Collection
- 한 회차 실제 Base Memory 획득 목표는 **약 18\~24장**으로 둔다.
- 81\~83장은 도감 완성 의무가 아니라 **세계에 존재하는 기억 가능성의 Pool**이다.
- 정상 플레이 한 회차에서 모든 후보를 얻을 수 없으며, 다른 RunSeed·생활 선택·관계·History·계절·사건 분기로 다음 회차에서 다른 Memory Beat가 등장할 수 있어야 한다.
- 카드 획득량을 JobEvidence나 직업 판정에 사용하지 않는다.
### 획득 확률 해석 LOCK
- `특정 활동 → 카드 N% 드롭` 구조를 사용하지 않는다.
- 먼저 `Year / Season / Activity / Location / NPC·Friend 관계 / Trust·Familiarity / History / Core·Seasonal Flag / RunSeed / 최근 Memory Family` 등을 이용해 **Memory Beat 후보의 등장 가능성·Weight**를 계산한다.
- Memory Beat가 실제로 등장하더라도 플레이어가 해당 장면·조건을 끝까지 경험하지 않으면 카드가 남지 않을 수 있다.
- **해당 Memory Beat를 실제로 완결해서 경험했다면 카드 획득은 확정**한다.
- 같은 활동을 반복해서 카드 드롭을 노리는 파밍 구조를 만들지 않는다.
### Candidate와 획득의 분리
- **NPC 13명 모두 카드 후보는 존재**하지만 13명 모두 최고 관계를 만들어야 하는 공략은 아니다.
- **9능력 카드 후보는 Stat 수치 달성 업적 카드가 아니다.** 충분히 성장한 능력이 실제 Activity/Event 장면에서 사용되어 기억할 만한 Beat가 성립해야 한다.
- **Core20 모두 후보는 존재**하지만 Core 완료 = 카드 자동 획득이 아니다.
- Festival / Seasonal / Return / Birthday 역시 사건 참석·발생만으로 자동 획득하지 않는다.
- 이번 회차에 얻지 못한 후보는 다음 회차의 다른 조건·RunSeed·History에서 다시 획득 가능성이 생길 수 있다.
### 설계 정체성
> 플레이어가 81\~83장의 카드를 모으기 위해 5년을 사는 것이 아니다. 약 81\~83개의 기억 가능성이 있는 세계를 5년 동안 살아가고, 그중 이번 삶에서 실제로 남은 18\~24개의 기억을 가지고 위기를 맞는다.
이 숫자들은 현행 P0-1 Production Baseline으로 잠근다. 실제 개별 카드 제작 과정에서 Return 전체 Event Pool 확대 등 상위 콘텐츠 정본이 바뀌는 경우 전체 Candidate Library 총량은 변경 이유와 영향 범위를 기록한 뒤 재산정한다.
## 11. 2026-09-26 OWNER LOCK — Memory Capture · 기존 장면 사진 원칙
<callout icon="🔒" color="green_bg">
	**기억 카드는 별도 이벤트가 아니다.**
	이미 진행 중인 Activity·Core·Seasonal·Festival·Return·Birthday·관계 장면에서 실제로 지나온 한 순간을 게임이 **사진처럼 포착해 남기는 것**으로 정의한다. 카드 획득을 위해 별도의 컷신·퀘스트·대화 이벤트를 추가하는 것을 기본값으로 삼지 않는다.
</callout>
### Memory Beat 재정의
- `Memory Beat`는 독립 콘텐츠 단위가 아니라 **기존 장면이 기억으로 남을 조건 묶음**이다.
- 기존 Activity/Event의 본래 결과 처리가 끝난 뒤 Memory Resolver가 해당 장면의 Activity/NPC/관계/선택/History/Callback/연차·계절 조건을 검사한다.
- 조건이 성립하면 다음 활동 또는 결과 화면으로 넘어가는 전환에서 중앙 알림 등 짧은 UI로 `《카드명》 기억 카드를 획득했습니다.`를 표시한다.
- 플레이어 체감은 `카드를 얻기 위한 이벤트를 했다`가 아니라 `방금 지나온 일이 기억으로 남았다`여야 한다.
### NPC Memory 기본 문법
- NPC 13인의 대표 기억은 **Familiarity + Trust + 실제 공동 장면**을 기본 조건으로 한다.
- Familiarity 또는 Trust 임계에 도달했다는 이유만으로 즉시 카드를 지급하지 않는다.
- 둘이 충분한 상태에서 개인수련 중 Cameo, 일하기, 배우기, 탐방, 의뢰·공동작업, Core 등 **기존 콘텐츠 안에서 해당 NPC와 실제로 함께한 장면**이 성립했을 때 Capture할 수 있다.
- 따라서 관계 수치는 카드 화폐가 아니라 **기억으로 남을 장면이 자연스럽게 일어날 수 있는 관계 상태**다.
### 중복·반복
- 동일 Base Memory Card는 **한 회차 1회만 획득**한다.
- 같은 활동·같은 NPC·비슷한 행동을 반복해도 동일 Base Card를 다시 만들지 않는다.
- 반복 경험은 기존 XP/Gold/Familiarity 등 원래 Activity 결과를 유지하며, 필요 시 P0-3의 Callback/깊어짐 조건으로만 사용한다.
### Callback의 획득 참여
- 과거 Core/Seasonal/Activity 선택, NPC Memory Tag, Friend Memory Tag, Promise/Trust Evidence, 이미 보유한 기억 등은 이후 장면의 Memory Capture 조건으로 사용할 수 있다.
- 따라서 어떤 카드는 현재 장면만으로 만들어지지 않고 **과거 사건 + 현재 사건이 이어졌을 때** 비로소 남을 수 있다.
- Callback은 신규 Base Card의 획득 조건과 이후 기존 기억의 깊어짐 조건 양쪽에 사용할 수 있다.
### 한 장면 한 사진
- 한 Activity/Event 종료에서 **신규 Base Memory Card는 원칙적으로 최대 1장**만 획득한다.
- 같은 종료 시점에 Core/NPC/Ability/Seasonal 등 복수 후보가 동시에 성립하면 Memory Resolver가 우선순위·Weight·최근 획득 Family·중복 여부를 보고 하나를 선택한다.
- 여러 장의 카드가 한꺼번에 쏟아져 `사진 한 장`이라는 체감을 깨뜨리지 않는다.
- 기존 기억의 Deepening과 신규 Base Card가 같은 장면에서 동시에 가능한지는 P0-3에서 별도로 결정한다.
### Activity의 위치
- 개인수련·일하기·배우기·방문·혼자 쉬기·친구와 쉬기·탐방·의뢰·공동작업은 별도의 기억 카드 등급이 아니라 **Memory Capture가 일어날 수 있는 기존 생활 표면**이다.
- `활동 기억`이라는 플레이 체감은 유지하되, Base Candidate Library에서는 NPC/Ability/Core/Friend/Festival/Seasonal/Return/Birthday 등 기억의 정체성으로 분류한다.
- 혼자 쉬기처럼 카드화가 부자연스러운 Mode는 기본 Capture 빈도를 0 또는 매우 낮게 둘 수 있다.
### Runtime 기본 흐름
`기존 Activity/Event 진행 → 기존 결과·관계·MemoryTag/History 기록 → 종료 시 Memory Resolver 검사 → 미획득 후보 조건 판정 → 신규 Base Card 최대 1장 Capture → 짧은 획득 알림 → 다음 활동/장면`
이 섹션은 앞의 P0-1 및 Candidate Library LOCK을 구체화하는 현행 해석으로 사용한다.
## 12. 2026-09-26 OWNER LOCK — P0-1B Memory Capture Resolver · Foundation Capture
<callout icon="🔒" color="green_bg">
	**P0-1B Memory Capture Resolver LOCK**
	기억카드는 기존 Activity/Event 안에서 포착하며, 후보군별 조건과 한 장면 한 사진 원칙을 유지한다. 단, C01·C02처럼 관계·History·Callback·성장 조건이 아직 존재하기 어려운 초반 Core에는 **Foundation Capture**를 허용한다.
</callout>
### 1. Capture Hook
- 모든 콘텐츠에 카드를 자동 부착하지 않는다. Memory Card 후보가 실제로 가능한 Activity/Event에만 `Memory Capture Hook`을 둔다.
- 종료 시 해당 장면과 연결된 미획득 후보만 검사한다.
### 2. 후보군별 기본 문법
- **NPC Memory:** Familiarity + Trust + 실제 공동 장면.
- **Ability Memory:** 충분히 성장한 능력이 실제 장면에서 의미 있게 사용되어 결과를 만들었을 때.
- **Core Memory:** 해당 Core 내부 선택·결과·관계·History 조합. 단 초반 Foundation Core는 외부 조건 없이 내부 경로만으로 가능.
- **Friend Memory:** friendMemoryTag / growthFlag + 실제 공동 장면.
- **Festival / Seasonal / Return / Birthday:** 참석·발생만으로 지급하지 않고 해당 장면의 선택·결과·History·Callback이 Capture 조건을 만족할 때.
### 3. Capture Strength
- 같은 종료 시점에 여러 Base Memory 후보가 성립하면 `Signature > Qualified > Ambient` 순으로 우선한다.
- 같은 Strength에서는 미획득 여부, 최근 획득 Family 편중, RunSeed 등을 Resolver 보조 기준으로 사용한다.
- Core·Seasonal 등 다시 돌아오지 않는 **일회성 Event의 Signature Memory**는 반복 가능한 Ability/NPC 후보보다 우선 보호한다.
### 4. Foundation Capture — 초반 무전제 Core 예외
- C01·C02처럼 초반이라 외부 관계·Trust·Callback·고능력치 History를 요구하기 어려운 Core는 **해당 사건 안에서 플레이어가 실제로 만든 경로 자체**를 Memory Capture 조건으로 사용할 수 있다.
- Foundation Capture는 `Core 완료 = 자동 카드`가 아니다. 최소한 **Responsibility / 방법 선택 / 사건 결과·행동 흔적** 중 지정된 내부 증거가 성립해야 한다.
- 외부 조건이 없어도 `이 사건에서 나는 무엇을 맡고, 어떻게 행동했는가`만으로 충분히 기억할 만한 장면이면 Capture 가능하다.
- 하나의 정답 선택지를 만들지 않는다. 같은 Core Memory에 복수의 내부 Capture Route를 둘 수 있으며 서로 다른 Responsibility·방법 조합으로도 같은 기억을 남길 수 있다.
- 초기 Core의 목적은 관계 공략 보상이 아니라 **플레이어가 게임 초반부터 '지나온 사건이 기억 카드로 남는다'는 문법을 체험하게 하는 것**이다.
- Foundation Capture는 C01·C02를 중심으로 사용하고, 이후 연차에는 관계·Ability·History·Callback 조건이 자연스럽게 늘어나므로 남용하지 않는다.
### 5. Early Memory Safety
- C01·C02는 Y1 초반 Memory Pool의 중요한 Seed이므로, 카드 획득 기회가 외부 조건 부족 때문에 구조적으로 막히지 않아야 한다.
- 필요하면 C01 또는 C02 중 최소 하나는 거의 모든 정상 분기에서 Foundation Capture 후보가 성립하도록 설계할 수 있다. 다만 구체적으로 어느 Core를 사실상 첫 카드 보장점으로 삼을지는 개별 Core 카드 제작 때 결정한다.
- 이 보장은 `무료 지급`이 아니라 **정상적인 사건 내부 경로가 충분히 넓게 Capture 조건을 만족하도록 설계하는 것**으로 구현한다.
### 6. Callback
- 과거 Core/Seasonal/Activity 선택, NPC Memory Tag, Friend Memory Tag, Promise/Trust Evidence, 이미 보유한 기억은 이후 Capture Eligibility·Strength·Deepening 조건으로 사용할 수 있다.
### 7. Y3 이전 Memory Opportunity
- Y3 첫 일반 Encounter 이전 자연 보장 목표 약 10장을 유지한다.
- 카드가 부족하면 조건을 무시해 지급하지 않고, 이미 조건을 만족한 Memory Opportunity의 등장 Weight를 조정한다.
이 섹션은 앞의 Memory Capture 사진 원칙을 구체화하는 P0-1B 현행 정본이다.
## 13. 2026-09-26 OWNER LOCK — P0-2 Memory Imprint · 5점 분배 문법
<callout icon="🔒" color="green_bg">
	**P0-2 기억카드 3축 Imprint 문법 LOCK**
	실행/통찰/연결 합계 5는 카드의 고정 스펙이 아니라, **이번 Run에서 그 기억을 실제로 어떻게 살아냈는가**를 압축한 Memory Imprint다. Card Definition과 Run Imprint를 분리한다.
</callout>
### 1. Card Definition과 Run Imprint 분리
- `Memory Card Definition`은 Card ID, 이름, 출처, 이미지/설명, Memory Family, 가능한 Capture Route를 가진다.
- `Memory Imprint`는 해당 Run에서 실제로 성립한 Capture Route에 따라 기록되는 실행/통찰/연결 5점 분배다.
- 같은 Card ID라도 다른 Run의 다른 Route로 획득했다면 다른 Imprint를 가질 수 있다.
### 2. 고정 5점 Budget
- 일반 Base Memory의 실행/통찰/연결 합계는 **5**를 유지한다.
- 기본 Shape는 아래 다섯 종류의 permutation만 사용한다.
- `5/0/0` — 단일 방식이 거의 전부인 선명한 기억.
- `4/1/0` — 한 방식이 압도적이고 다른 하나가 보조.
- `3/2/0` — 두 방식이 모두 핵심이지만 중심이 하나.
- `3/1/1` — 하나가 핵심이고 나머지 두 방식이 보조.
- `2/2/1` — 두 방식이 거의 동등하게 중요하고 세 번째도 관여.
### 3. Axis Evidence → Imprint
- 각 Capture Route는 먼저 실행/통찰/연결을 `0 없음 / 1 보조 / 2 핵심`으로 판정한다.
- `2/0/0 → 5/0/0`.
- `2/1/0 → 4/1/0`.
- `2/2/0 → 3/2/0`이며 어느 축이 3인지 `Memory Focus`로 결정한다.
- `2/1/1 → 3/1/1`.
- `2/2/1 → 2/2/1`.
- 세 축 모두를 동일하게 핵심으로 취급해야 한다면 Capture 장면 정의가 너무 넓은지 먼저 재검토한다.
### 4. Axis 판정 질문
- **실행:** 직접 움직이고, 만들고, 버티고, 다루고, 수행하여 상황을 바꿨는가.
- **통찰:** 관찰하고, 이해하고, 추론하고, 예측하고, 판단하여 해결의 실마리를 찾았는가.
- **연결:** 듣고, 말하고, 설득하고, 안심시키고, 협력하고, 역할을 묶어 사람 사이의 흐름을 바꿨는가.
- 행동 외형보다 장면 안에서 그 행동이 맡은 기능을 본다.
### 5. 직접 변환 금지
- Job/Responsibility에서 기억 축을 직접 변환하지 않는다.
- Style 축에서 기억 축을 직접 변환하지 않는다. `J=실행`, `F=연결` 같은 표를 금지한다.
- Stat 수치·Gate 통과에서 기억 숫자를 직접 더하지 않는다.
- Familiarity/Trust가 기억 숫자를 직접 더하지 않는다.
- 순서는 항상 `조건/선택 → 실제 장면 변화 → Axis Evidence → Imprint`다.
### 6. Capture Route는 Designer-authored
- 런타임이 자유 산술로 5점을 계산하지 않는다.
- 카드마다 서사적으로 가능한 Capture Route와 그 Route의 Imprint를 미리 작성하고 QA한다.
- 모든 카드가 여러 Imprint를 가져야 하는 것은 아니다. 경험 자체가 매우 구체적이면 하나의 고정 Imprint만 가질 수 있다.
- 가변성 자체가 목표가 아니라 **실제 기억과 숫자의 일치**가 목표다.
### 7. Branch Depth 중립
- Core Branch의 길이, Stat Gate 수, 선택 단계 수가 카드 성능을 결정하지 않는다.
- 짧은 Branch도 장면의 의미가 충분하면 긴 Branch와 같은 합계 5의 기억을 얻는다.
- 특히 C01처럼 A/B/C/D의 Variable Branch Depth가 다른 사건에서 깊은 Branch가 구조적으로 더 강한 카드를 얻지 않게 한다.
### 8. Base Imprint 고정
- 획득 시 확정된 5점 Imprint는 해당 Run에서 끝까지 원본 사진으로 보존한다.
- 이후 능력 성장·직업 윤곽·관계 상승으로 3축 숫자를 직접 증가시키지 않는다.
- P0-3의 Deepening은 Callback·고유효과·사용 방식·설명 변화 등을 우선하며 Base Imprint 숫자 자체는 보존하는 방향을 기준으로 한다.
### 9. 메타 도감과 Run 기억첩 분리
- 메타 Library는 `이 기억을 발견했는가`를 기록한다.
- 3축 Imprint는 현재 Run의 기억첩에 속한다.
- 메타 도감에 하나의 정답 스탯을 고정 노출하지 않는다.
### 10. 전투 수평성 의도
- `5/0/0`은 한 축의 강한 전문성, `2/2/1`은 낮은 최고점 대신 유연성을 가진다.
- 높은 숫자가 희귀도/상위 등급을 뜻하지 않는다.
- Shape의 빈도는 전투 티어가 아니라 실제 생활 장면이 얼마나 단일/복합 방식이었는지를 반영한다.
이 섹션을 P0-2 현행 정본으로 잠근다. 다음 Gate는 C01 실제 승인 Branch를 사용해 Capture Route와 Imprint를 제작·검증하는 것이다.
## 14. 2026-09-26 OWNER LOCK — C01 Memory Imprint Reference
<callout icon="🔒" color="green_bg">
	**C01 《물이 넘친 날》은 P0-2의 첫 실제 Reference Card로 사용한다.**
	정상 A/B/C/D Foundation Capture Route에서 같은 Card ID를 얻되, 실제로 수행한 경로에 따라 Run Imprint가 달라진다. Branch 깊이와 Stat Gate 수는 카드의 상위/하위 등급을 만들지 않는다.
</callout>
### C01 Reference Imprint
- **A-Base:** 실행4 / 통찰1 / 연결0 — 막힌 물목의 표면 걸림을 직접 정리해 통수를 회복.
- **A-재주16:** 실행3 / 통찰2 / 연결0 — 힘이 걸린 방향을 살피고 기존 도구로 큰 가지를 안전하게 풀어냄.
- **A-재주28:** 실행3 / 통찰2 / 연결0 — 수문 가이드의 경미한 뒤틀림을 읽고 기존 구조를 다시 부드럽게 움직이도록 정렬.
- **B-Base:** 실행3 / 통찰2 / 연결0 — 약화 지점/이어진 물자국을 읽고 실제 보호 구간을 보강.
- **B-체력16:** 실행4 / 통찰1 / 연결0 — 큰 들돌을 옮겨 약해진 밑부분까지 추가로 받침.
- **C-Base:** 실행2 / 통찰2 / 연결1 — 필요한 물자를 실제 조건에 맞춰 이어 옮기며 인계 흐름을 유지.
- **D-Base:** 실행1 / 통찰1 / 연결3 — 현재 통행 상태를 이해하고 아래쪽 주민에게 정확히 전달해 이동 판단을 가능하게 함.
### Reference 해석
- C01에는 `5/0/0`이 없어도 된다. Distribution Shape를 사건마다 억지로 균등 배치하지 않는다.
- J/P, S/N, T/F 선택 자체를 Memory Axis로 직접 환산하지 않는다.
- A-Deep28이 A-Base보다 더 높은 총점을 갖지 않는다. 더 깊은 Branch는 더 강한 카드가 아니라 **다른 경험의 깊이**다.
- C01은 초반 첫 기억 문법을 가르치는 Foundation Capture 지점으로 사용하며, 정상 A/B/C/D 경로가 모두 `MEM_CORE_C01` 후보를 성립시킬 수 있게 한다.
- 같은 `MEM_CORE_C01`이라도 Run Imprint는 실제 수행 경로에 따라 위 Reference 중 하나로 저장한다.
<page url="https://app.notion.com/p/3ef5072731a781c9b7d2ccef179ebbb4">13-9-4. CURRENT Unity 기억 전투 T01 — 독립 계산·7턴 테스트 2026-10-04</page>
<page url="https://app.notion.com/p/3ef5072731a7819f8485f70a06930805">13-9-5. CURRENT 기억 카드 연결 준비 — Phase7 접수 · 능력 경로 · Canon Gap · 2026-10-06</page>
</content>
</page>
