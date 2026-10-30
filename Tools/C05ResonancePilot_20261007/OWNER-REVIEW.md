# F 구조 채택 기록 · C05 수호자 국소 제작 검토 packet
검수일: 2026-10-07 KST.
상태: **F 구조 OWNER APPROVED / C05 실행 개요 REVIEW / Canon Handoff Gap / Runtime 미활성**.
현재 W5.5, 큰 단계 완료 5/13 = 38.46%(약38%). 이 문서는 국소 제작 준비이며 W5/W6 완료를 의미하지 않는다.

## 이번 Owner 승인 범위
Owner의 “좋아. 승인할게 진행하자.”를 직전 제안에 연결하여 기록한다.
- 기본 Final4를 삭제·교체하지 않는다.
- Bonus는 한 Core 최대1, 같은 Job을 중복 제시하지 않는다.
- 실제 선택만 해당 Core의 Primary Evidence1회. Bonus 노출만으로 Selected를 주지 않는다.
- 실제 제시된 책임은 Opportunity에 포함하며, 진입 snapshot을 저장하여 재개 시 같은 선택지를 복원한다.
- 미제시는 거절로 해석하지 않는다. 전체 Ending 이력과 최근 실제 노출 관심은 분리한다.
- 첫 국소 제작 검토는 C05 수호자 한 Branch로 제한한다.

**승인으로 간주하지 않는 것:** Simulator 누적2회/최근6/Cooldown1/가중치, 전범위 R 허용, 새 Branch 전문·축·방법 문구·Stable ID, Unity F 자동 활성화. 이 값들은 REVIEW 또는 Canon Handoff Gap으로 남긴다. 원본 A~E 및 Final72·Method144·Result121은 덮어쓰지 않는다.

## 현재 출처와 코드 확인
- [13-11 F 방향·실험 결과](https://app.notion.com/p/3f15072731a781f48ef5c882971890c2)
- [Y2 Final 책임 정본](https://app.notion.com/p/3ef5072731a781bb98abd83a8f836976)
- [C05 수호자 후보 원문](https://app.notion.com/p/3ef5072731a781fe9a87d39dc38e3974)
- [C05·C06 최신 Method 전문](https://app.notion.com/p/3f05072731a78110815dce64adc8bbc0)
- [Y2 Method 교차 검수](https://app.notion.com/p/3f05072731a7813dbb23c230a2925852)
- [C05 Result/Reward/Memory/Callback Wiring](https://app.notion.com/p/3f05072731a781919480d055c80a0b58)
- [통합 수정 원고 v1.3·승인 경계](https://app.notion.com/p/3e85072731a781d495faf8d5f02d0906)

주요 코드: CoreEventDefinition.cs, ResponsibilityChoiceSet.cs, ResponsibilityChoiceOption.cs, StyleChoiceSet.cs, CoreEventRunner.cs의 SelectResponsibilityBranch, JobEvidenceState.cs, RunState.cs, CoreEventCatalog_Phase7PlayTest.asset.
현재 선택 실행기는 definition의 option→branch 진입을 사용한다. 가변 option 목록은 있지만 F 후보 resolver·실제노출 ledger·진입 표시 snapshot이 이미 구현되었다는 뜻은 아니다. 기존 Debug A/B/C/D 버튼은 별도이며 다섯 선택지 UI 검수는 후속 작업이다. Phase7 테스트 Catalog는 C01/C02 두 Asset을 참조하고 현재 Assets에 C05 Runtime Asset은 없다. 이번 packet을 작성했다고 C05 테스트가 가능해진 것으로 기록하지 않는다. RunState.CurrentSaveVersion=16.

## 보존하는 네 책임과 수호자 독립성
기본 선택지 원문·순서:
1. 전령: 사람들의 기억과 기록으로 확인한 배송지를 짐을 나를 사람에게 정확히 전하고, 잘못 들은 곳이 없는지 확인해야 한다.
2. 상인: 목적지가 확인된 물자의 약속·수량·필요를 보고, 실제로 보낼 출고 묶음을 맞춰야 한다.
3. 예언자: 지워진 라벨의 위치와 양상을 비교해, 다음으로 더 확인하거나 격리할 짐을 좁혀야 한다.
4. 지도자: 배송지 확인·물자 분류·운송 확인의 역할과 결과를 넘길 순서를 맞춰야 한다.

수호자 Candidate Hook 전문:
> 확인되지 않은 짐을 별도 구역에 두고 잘못 출고·혼입되지 않게 지킨다.

Candidate Guard 전문:
> 물리 보호 Output은 가능하나 현재 Final4보다 우선순위 낮음.

Fit R이다. Hook은 제작 재료이며 승인된 1차 Responsibility UI 문구로 승격하지 않는다.

|책임|주된 Output|수호자가 가져오지 않을 역할|
|---|---|---|
|전령|배송지와 확인 정도를 운송자에게 정확히 인계|목적지 판정·전달을 대신하지 않음|
|상인|약속·수량·필요를 맞춘 첫 출고 묶음|출고 편성·대체 물자 결정을 대신하지 않음|
|예언자|다음 확인·격리 대상 범위 좁히기|어떤 짐을 격리해야 하는지 새로 추리하지 않음|
|지도자|확인→분류→운송 역할과 인계 순서|전체 작업자 배치·물류 순서를 재설계하지 않음|
|수호자 Reserve|이미 미확인으로 분리한 짐의 혼입·오출고 방지 상태 유지|기존 담당자의 확인 권한을 빼앗지 않음|

C05 선택 전 이력상 수호자 기본 기회는 C01/C04다. 실제로 선택한 이력만 사용하고 임의로 두 번 고른 상태를 생성하지 않는다. C01/C04를 모두 고른 경우 누적2회 실험값에서는 후보 자격이 생긴다. 이 예시는 실험 설명이며 누적2의 출시 LOCK이 아니다.

## 두 실행 방식 검토안 — 대사·축·UI 문구 미확정
다음은 이번 제작 검토에서 만든 **실행 개요 후보**다. 원문 인용, OWNER CONTENT LOCK, 게임 Stable ID가 아니다. NPC 신규 대사와 Style 축은 만들지 않았다.

### 검토안 1 · 사전 구역 분리
1. 기존 작업자가 확인 전으로 둔 짐의 구역을 먼저 구분.
2. 운송 동선과 섞이는 지점에서 분리 상태 유지.
3. 출고가 움직인 뒤에도 미확인 묶음이 별도 구역에 남는지 확인.
검토할 독립 화면 행동: 구역을 먼저 분리하고 혼입 접점을 지키는 흐름.
기존 작업자의 확인 전 판정과 기존 출고 결정을 바꾸지 않는다.

### 검토안 2 · 이동 접점 확인
1. 짐이 이동하는 접점에서 확인 전 묶음의 혼입 여부 확인.
2. 이미 확인된 물자는 기존 운송자가 출고.
3. 미확인 묶음이 이동 중 정상 출고에 섞이지 않도록 분리 상태 유지.
검토할 독립 화면 행동: 실제 이동 접점마다 혼입을 차단하는 흐름.
‘먼저 구역을 정하지 않아 더 위험한 선택’으로 표현하지 않는다.

두 방법은 서로 다른 Immediate Action을 갖되 기본 성공·필수 진실·Stat 접근·보상·Trust 우열이 없어야 한다. 같은 책임의 두 방식으로 성립하는지 원고 검수 후 축을 확정한다. J/P처럼 보인다는 이유만으로 기존 축이나 방법을 복사하지 않는다.
공통 성공의 검토 정의: 정상 출고는 진행되고, 확인 전 묶음은 정상 출고에 섞이지 않는 물리 상태가 유지된다. 이것도 최종 Result 대사/지문으로 임포트하지 않는다.

## 노드 연결 검토표 — 논리 역할이며 신규 ID 아님
|순서|장면/처리 역할|승인·공백|
|---|---|---|
|1|기존 C05 공통 도입·Shared Commitment|기존 4책임의 물류 문제와 등장인물 권한 보존|
|2|표시 전 F 후보 해석·기본4+승인된Bonus snapshot|구조 승인, 수치 정책·snapshot Runtime 계약 미완성|
|3|실제 선택 확정→책임 confirm 진입|원문·Choice/Branch/Confirm ID 미확정|
|4|Primary JobEvidence 1회·반복 operation 차단|기존 공통 규칙 유지, 신규 operation binding 미확정|
|5|같은 수호자 책임 안 두 Method 선택·실행|축·두 UI문구·Trigger/Check/실행 지문 미확정|
|6|수호자 실제 보호 상태 Result 기록|최종 Result 전문·ID 미확정|
|7|기존 Common Result/Reveal 합류→완료·저장|공통 공개는 여기서만, 기존 Callback 지식 범위 보존|

승인된 Reveal 식별값 REVEAL_C05_CURRENT_ERASURE_CONFIRMED는 기존 출처 참조다. 새 게임 ID를 등록하지 않았다. 노드 논리 명칭을 Save의 권위 ID로 사용하지 않는다.

## Runtime 채택 시 최소 기술 계약
1. data=content, code=rules. Reserve 적합성·Guard·실제 승인 콘텐츠 whitelist를 데이터로 둔다. 공통 runner 안에 C05 조건문을 추가하지 않는다.
2. 기존4 및 Bonus의 Stable String ID 목록·순서·정책/data version·Seed·해석 이유를 실제 첫 표시 전 저장한다. 저장 성공 전에 새로운 선택을 받지 않는다.
3. 같은 Event×Job 기회는 한 번 기록한다. 후보가 되었어도 표시하지 않았다면 기회가 아니다. 표시 후 선택하지 않은 Bonus도 Opportunity에 포함한다.
4. 선택은 저장된 표시 집합의 승인 Choice ID로만 받는다. 선택/confirm/operation/완료 뒤 재개에서 Evidence가 중복되지 않아야 한다.
5. Ending 전체 이력과 최근 관심 이력을 분리한다. historicalSelections는 구형 의미 보존이므로 F 자격에 임의 합산하지 않는다.
6. 옛 저장에서 보지 않은 Bonus 노출을 만들어 넣지 않는다. 과거 기본4를 복원할 수 있는 정확 콘텐츠 버전과 미완료 Core의 표시 계약을 먼저 닫는다.
7. 이번 문서·packet은 RunState 변경이 없어 Save16 유지. 실제 ledger/snapshot 구조를 구현할 때에만 SaveVersion을 올린다.

## Canon Handoff Gap
- 수호자 Responsibility 최종 표시 원문.
- Trigger와 이미 미확인으로 분류한 대상/운송 접점/소품·NPC 권한.
- 두 Method의 확정 축·버튼 원문·Immediate Action·Execution·Response/Guard.
- 같은 기본 성공의 Result 원문 및 기존 공통 마무리 연결 원문.
- Choice/Branch/Node/Method/Result/Operation의 승인 Stable ID 연결.
- 실제 제작된 후보만 제시하는 whitelist, 수치 정책 채택, snapshot/exposure ledger 저장 이행.
- Unity 4/5선택 표시·C01/C02 회귀·선택 전후/Method/결과 재개 검수.

새 원고 전문과 ID가 없는 상태에서 Production 이식을 진행하지 않는다. 이것은 추가 임의 승인 요구가 아니라, 기존 Owner의 ‘대사와 Stable ID를 추측하지 않는다’ 규칙에 따른 콘텐츠 경계다. 현재까지는 실행 개요 검토 packet 완성이다.

## 검증 및 보존
출처/기본4의 원문·순서·Job·후보 Hook/R 분류·미승인 수치/ID·추가보상 금지·점수/재개 경계 등22검사 PASS. 상태는 PASS_PREPARATION_NOT_RUNTIME, runtimeReady=false이며 공백을 숨기지 않는다.
신규 대사0, 게임StableID 등록0, 실제 C05 Import0, F 본편 활성화0. 별도 Tools packet과 노션 제작 기록만 작성했다.
산출물: D:/unity/project/UDT3/UDT3/Tools/C05ResonancePilot_20261007/ 의 pilot-packet.json, validate-packet.py, validation.json, notion-source-snapshots.json, OWNER-REVIEW.md.
구형 W1 진행15% 기록은 당시 이력이며 현재 보고에 사용하지 않는다. 현재 W5.5/5of13/약38%를 유지한다.

## 현재 C05 정본 발췌 전문 · 보존
### Y2 Final Responsibility
# C05 《없어진 목적지》 — KEEP
**Shared Commitment:** 배송지 훼손·확인 가능한 기록·출고 대기 물자·여러 확인 작업이 동시에 존재한다.
<table fit-page-width="true" header-row="true">
<tr>
<td>Job</td>
<td>1차 Responsibility UI 후보</td>
<td>Start · Span</td>
<td>Done</td>
</tr>
<tr>
<td>전령</td>
<td>**사람들의 기억과 기록으로 확인한 배송지를 짐을 나를 사람에게 정확히 전하고, 잘못 들은 곳이 없는지 확인해야 한다.**</td>
<td>SOON · SAME_DAY</td>
<td>운송자가 정확한 목적지를 이해하고 출고 가능</td>
</tr>
<tr>
<td>상인</td>
<td>**목적지가 확인된 물자의 약속·수량·필요를 보고, 실제로 보낼 출고 묶음을 맞춰야 한다.**</td>
<td>SAME_DAY</td>
<td>확인된 물자가 필요한 곳으로 나갈 묶음으로 편성됨</td>
</tr>
<tr>
<td>예언자</td>
<td>**지워진 라벨의 위치와 양상을 비교해, 다음으로 더 확인하거나 격리할 짐을 좁혀야 한다.**</td>
<td>SAME_DAY</td>
<td>다음 확인/격리 범위가 좁아짐</td>
</tr>
<tr>
<td>지도자</td>
<td>**배송지 확인·물자 분류·운송 확인의 역할과 결과를 넘길 순서를 맞춰야 한다.**</td>
<td>SAME_DAY</td>
<td>확인·분류·운송 인계가 한 흐름으로 작동</td>
</tr>
</table>
**Reserve / Guard:** 수호자 Reserve. 자연 마모가 아니라 현재 사람 손의 훼손이라는 Common Reveal은 공통.
### 현재 네 책임의 Method 실행 전문
# C05 《없어진 목적지》
## 1. 전령 — T/F
**Trigger:** 배송지가 충분히 확인되고 실제 운송자·수령처가 정해져 인계 직전.
### A — 확인 정도를 같은 형식으로 붙여 넘긴다
- **Immediate Action:** 플레이어가 각 짐 표시에 확인됨 / 확인 전 / 모름을 같은 위치·형식으로 적는다.
- **Execution:** 배송지 이름 표시 → 확인 근거 한 줄 → 아직 모르는 부분 별도 표시 → 운송자에게 묶음째 인계.
- **Response:** 운송자가 한 짐을 들어 올리며 “이건 목적지는 확인됐고, 받는 사람만 현장에서 다시 보는 거지?”라고 되짚는다.
- **Basic Success:** 운송자는 확인된 배송지와 미확인 범위를 섞지 않고 이해한다.
- **Residue:** 모든 짐에 같은 구조의 작은 인계표가 붙는다.
### B — 운송자가 결정할 순서로 같은 사실을 묶어 전한다
- **Immediate Action:** 플레이어가 첫 수레의 적재 순서를 보고 그 수레에 필요한 목적지·주의점부터 꺼낸다.
- **Execution:** 첫 적재 묶음 정보 → 경로상 주의점 → 남은 미확인 범위 → 다음 수레 정보 순으로 전달.
- **Response:** 운송자가 “그럼 이 둘은 먼저 싣고, 이건 확인될 때까지 남기는 거네.”라고 판단을 되짚는다.
- **Basic Success:** A와 동일한 사실 총량과 정확도로 인계 완료.
- **Guard:** B가 ‘더 친절한 설명’으로 우위가 되지 않는다.
## 2. 상인 — E/I
**Trigger:** 목적지·수량·약속·현재 재고가 한자리에 놓임.
### A — 보내는 사람·받는 사람·운송자와 조건을 바로 맞춘다
- **Immediate Action:** 플레이어가 첫 출고 묶음을 가운데 놓고 세 사람에게 필요한 수량·받는 시점·실을 수 있는 양을 바로 확인한다.
- **Execution:** 수량 조정 → 적재 가능량 확인 → 수령 시점 확인 → 현장에서 묶음 확정.
- **Response:** 운송자가 “이 정도면 한 번에 갈 수 있어.”라고 운송 조건만 확인한다.
- **Basic Success:** 약속·수량·재고가 맞는 실제 출고 묶음이 완성된다.
- **Residue:** 확정된 묶음 옆에 세 조건이 한 번에 체크된다.
### B — 한 출고안을 먼저 완성한 뒤 빈칸만 확인한다
- **Immediate Action:** 플레이어가 약속·수량·재고를 표에 맞춰 첫 출고안을 끝까지 작성한다.
- **Execution:** 가능한 수량 계산 → 묶음 구성 → 남은 미확인 수령 시점만 당사자에게 질문 → 출고안 확정.
- **Response:** 받는 사람이 “그 시간만 맞으면 이 수량으로 괜찮아요.”라고 빈칸만 채운다.
- **Basic Success:** A와 동일.
- **Guard:** I가 사람 확인을 생략하는 방식으로 보이지 않는다.
## 3. 예언자 — S/N
**Trigger:** 여러 지워진 라벨이 위치·형태와 함께 나란히 놓임.
### A — 지워진 위치·모양·짐 종류를 하나씩 직접 비교한다
- **Immediate Action:** 플레이어가 라벨들을 한 줄로 놓고 지워진 자리의 높이·폭·남은 자국을 각각 표시한다.
- **Execution:** 첫 라벨 확인 → 두 번째와 직접 비교 → 짐 종류 기록 → 서로 다른 항목을 따로 남김.
- **Response:** 주변 기록 담당자가 “같아 보이는 것도 있고, 전혀 다른 것도 있네.”라고 현재 상태만 확인한다.
- **Basic Success:** 다음으로 더 확인하거나 격리할 짐 범위가 좁아진다.
- **Residue:** 라벨별 차이가 보이는 비교표가 남는다.
### B — 반복되는 지워짐의 연결과 순서를 본다
- **Immediate Action:** 플레이어가 라벨의 지워진 부분과 짐 이동 순서를 함께 놓는다.
- **Execution:** 반복되는 위치 묶기 → 같은 이동 구간 표시 → 예외 라벨 분리 → 다음 확인 범위 정리.
- **Response:** 기록 담당자가 “이 구간을 지난 짐부터 다시 보면 되겠네.”라고 확인 범위만 되짚는다.
- **Basic Success:** A와 동일.
- **Guard:** 범인·의도·‘지우는 자’를 추론하거나 공개하지 않는다.
## 4. 지도자 — T/F
**Trigger:** 확인·분류·운송이 동시에 열려 같은 짐을 두고 인계가 충돌.
### A — 공정이 막히는 자리부터 역할을 붙인다
- **Immediate Action:** 플레이어가 멈춰 선 짐이 어느 단계에서 막혔는지 먼저 짚는다.
- **Execution:** 확인 담당 보강 → 분류 대기 줄 정리 → 운송 인계 위치 지정.
- **Response:** 한 작업자가 “확인 끝난 것만 이쪽으로 넘기면 되는 거죠?”라고 흐름을 확인한다.
- **Basic Success:** 세 단계가 서로 덮어쓰지 않고 차례로 이어진다.
- **Residue:** 짐이 단계별 대기 위치로 분리된다.
### B — 이미 가진 정보와 다음 인계를 이어갈 사람을 보고 나눈다
- **Immediate Action:** 플레이어가 누가 어떤 짐의 확인 과정을 이미 알고 있는지 먼저 확인한다.
- **Execution:** 확인 이력을 아는 사람은 분류까지 이어 맡김 → 운송 담당에게 직접 인계 → 빈 역할만 다른 사람으로 채움.
- **Response:** 담당자가 “내가 이 묶음은 끝까지 넘길게.”라고 연결을 확인한다.
- **Basic Success:** A와 동일.
- **Guard:** 사람 사정을 봐주는 ‘착한 선택’이 아니라 정보·책임 연속성 기준.
---
### 현재 Result·Reward·Memory·Callback 연결 전문
# C05 Result / Reward / Memory / Callback Wiring v0.1 REVIEW
# 1. Common Result
모든 Branch 공통:
- 목적지가 확인된 정상 출고는 다시 움직인다.
- 확인되지 않은 묶음은 정상 출고와 섞이지 않는다.
- 문제 라벨은 별도 보관되어 후속 검증이 가능하다.
- 누가 지웠는지·왜 지웠는지는 미확정이다.
# 2. Responsibility Result
## 전령
- BASE: 확인된 배송지 / 미확인 범위 / 주의점이 실제 운송자에게 왜곡 없이 인계됨.
- Stat/Deep 없음.
- Residue: 짐마다 확인 정도가 보이는 인계표 또는 동일 정보 총량의 전달 결과.
## 상인
- BASE: 약속·수량·재고가 맞는 실제 첫 출고 묶음 확정.
- BASIC 직감30: 지연 시 바꿔 넣을 예비 대체 묶음 1개 준비.
- DEEP 직감42: 예비 묶음의 우선 투입 운송편까지 지정.
- Residue: 첫 출고는 그대로 나가고, 수행 깊이에 따라 예비 묶음/우선편 표식이 추가됨.
## 예언자
- BASE: 더 확인하거나 격리할 짐 범위가 좁아짐.
- BASIC 관찰30: 같은 방식으로 훼손됐을 가능성이 높은 묶음 하나를 추가 격리 표시.
- DEEP 없음.
- Residue: 라벨 비교표 + 수행 시 추가 격리표.
## 지도자
- BASE: 확인·분류·운송 세 단계가 서로 덮어쓰지 않고 이어짐.
- Stat/Deep 없음.
- Residue: 단계별 대기 위치와 인계 구조.
# 3. Result State
Authoring Alias:
- MESSENGER_BASE
- TRADER_BASE / TRADER_BASIC / TRADER_DEEP
- PROPHET_BASE / PROPHET_BASIC
- LEADER_BASE
- COMPLETE
최종 Stable Result ID는 Registry 단계에서 확정한다.
# 4. Common Story Reveal
공통 마지막 문제 라벨에서:
- 자연 마모·습기·번짐이 아니라 종이 표면을 일부러 문질러 없앤 흔적임이 확인된다.
- 목적지 부분만 골라 지워진 사실이 드러난다.
- 범인·의도는 미확정.
Runtime 계약의 StoryRevealState 예시:
**REVEAL_C05_CURRENT_ERASURE_CONFIRMED**
Wiring:
- SET_STORY_REVEAL / REVEAL_C05_CURRENT_ERASURE_CONFIRMED
- 공통 Reconvergence에서만 기록.
- Basic/Deep node에 기록 금지.
Runtime ID 패턴 예시에는 **FLAG_STORY_C05_ERASURE_CONFIRMED** 표기도 별도로 존재한다. Phase 5 Authoring에서는 RevealState와 WorldFlag를 동시에 쓰는 것으로 확정하지 않고, 실제 Runtime Pack에서 중복 여부를 Registry Audit한다.
# 5. Event Memory
공통 History 후보:
- MEM_C05_DESTINATION_ERASURE_INCIDENT
- MEM_C05_ERASURE_CONFIRMED
Branch 후보:
- MEM_C05_RESP_MESSENGER
- MEM_C05_RESP_TRADER
- MEM_C05_RESP_PROPHET
- MEM_C05_RESP_LEADER
실제 Responsibility 하나만 기록한다.
Stat/Deep은 EventMemoryRecord의 statDepthReached/resultStateId로 구분하고 깊이별 MemoryTag를 과다 생성하지 않는다.
# 6. Reward Policy
**RewardPolicy = NONE.**
- 공동창고 정상 출고 복구와 현재형 지워짐 확정이 핵심.
- Gold/도구/Access 자동 보상 없음.
- 직감30/42·관찰30으로 보상 크기 차등 없음.
# 7. Core Memory Card Opportunity
**CORE_MEMORY_C05 = CANDIDATE / autoCapture=false.**
후보 Beat는 목적지가 사라져 실제 생활이 멈춘 현장을 정상화한 경험.
카드 제목·3축·Capture Route는 Memory Card 별도 Gate에서 확정한다.
# 8. Callback
## JOANNA-CB5 《목적지가 빠진 뒤》
기존 승인 원문 조건:
- C05 실제 완료.
- 요안나가 아는 공통 물류 사실만.
회수 의미:
- 물건은 있었지만 목적지를 읽지 못해 출고가 멈췄던 일.
- 이후 목적지와 수량을 함께 확인하는 생활 습관.
**Phase 5 판정: ACTIVE CALLBACK SOURCE / Core Detail Integration PASS.**
Knowledge Scope:
- 요안나는 공통 출고 혼선·정상화·지워진 목적지 사실을 안다.
- 특정 Branch의 Stat/Deep 세부는 직접 보았거나 인계받은 범위에서만.
- 범인·의도는 Callback에서 확정 금지.
가이오는 Support로 공통 사실을 알 수 있지만 이번 대조에서 C05 전용 승인 Callback을 별도 확인하지 못했으므로 새 문안을 만들지 않는다.
# 9. Relationship / Trust
- Auto Familiarity: 0 신규 정의.
- Auto Trust: 0.
- Trust Evidence: 0 신규 정의.
- Callback 재생으로 Trust/Job/Style/Gold 재지급 금지.
# 10. Runtime Operation Sketch
- SET_EVENT_RESULT — 실제 BASE/BASIC/DEEP.
- SET_STORY_REVEAL — REVEAL_C05_CURRENT_ERASURE_CONFIRMED.
- SET_MEMORY_TAG — 공통/실제 Branch History 후보.
- WRITE_HISTORY_LOG.
- ADD_REWARD 없음.
- ADD_TRUST_EVIDENCE 없음.
**C05 Wiring v0.1 — INTERNAL PASS / OWNER REVIEW.**

