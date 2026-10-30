# 현재 활동·자원·해금과 v9 커리큘럼 매핑 — v16 보조 감사

2026-10-21. 읽기 전용 추출이며 Unity 적용·실제 게임 실행·사용자 저장 검사는 하지 않았다. 이번 사용자 승인은 기준표 제작이며, 새 전역 수치와 모든 해금이 이미 채택·구현됐다는 뜻이 아니다.

## 범위와 현재 사실

- 실제 카탈로그42카드: 탐방1·일8·수련7·집휴식1·방문13·수업12. 이 문서는 수련7+일8+수업12=27행을 전부 매핑한다.
- 일하기 NPC당4개씩 총32개 독립 활동 등록은 이 카탈로그에서 확인되지 않는다. 기존8개를 누락하지 않았으며, 존재하지 않는 ID나 32개 구현 완료를 만들지 않았다.
- 현재 수련8(4/2/2), 일10(주능력만), 수업11개20(주능력만) + 가이오1개40(28/6/6). 친밀은 현재 일2·수업4다.
- 수업 접근은 가이오★1, 디도 조건없음, 나머지10개 구Stage≥2+유효TrustEvidence다. v9 당시의 “다른11개 모두 구Stage”는 현재 상태가 아니다.

## 40 / 14 / 16의 정확한 의미

- 현재4+2+2=8 → 제안8+4+4=16. 50/25/25 비율 유지·총량2배. 기존8에 새16을 더하는 보너스가 아니다.
- 현재 주10만=10 → 제안 주10+보조4=14. 주능력량 유지·총량1.4배. 기존10에 새14를 중복 지급하지 않는다.
- 현재 주20만=20 → 제안 주28+보조6+보조6=40. 총량2배·주능력량1.4배·70/15/15 비율. 가이오는 현재 이미40이므로 추가+40이 아니다.

세 모드의 총 보상액을 통일된 배율로 올리는 안이 아니다. 주·보조의 실제 행동 의미가 유지되어야 하며, 신규2수련과 별도4협동 활동은 기본27개 매핑에 포함되지 않는다. 성장1305안도 전체 코드에 아직 적용되지 않았다.

## 공통 자원·금액 계산

|모드|실제 Gold|기력|피로|v9 권고 자원 변경|
|---|---|---:|---:|---|
|개인수련|0|18|+4|없음|
|일하기|NPC 기본품삯 × 연차 × 효율, 마지막1회 반올림|23|NPC별|없음|
|배우기|−60G|24|+6|없음|

일 품삯은 고정 보장액이 아니라 기본액이다. 연차 계수는100/108/116/124/132%, 효율 스탯20/40/60/80마다+5%다. 계산은 `floor((기본품삯×연차%×효율%+5000)/10000)`이며 활동 XP 지급 전 스탯을 쓴다. 앞 칸의 확정 성장은 다음 칸 품삯 투영에 반영한다. v9/v10의 효율 보너스 제외 모형과 다르다.
반달 기력은 피로0~29/30~59/60~79/80~100에100/90/80/70. 중간 휴식은 피로를 줄일 뿐 해당 반달 기력을 환급하지 않는다.

## 수련7종

|ID · 활동|현재 XP → v9 제안|현재 Gold / 기력 / 피로|현재 해금 → v9 권고|
|---|---|---|---|
|`ACT_TRAIN_SELF_STAMINA_BASIC`<br>맨몸 기초 단련|체력4 + 기민2 + 예측2 =8 → 체력8 + 기민4 + 예측4 =16|0G / 18 / +4|없음 → 기존 책·대화 경험 조건 유지|
|`ACT_TRAIN_SELF_KNOWLEDGE_BASIC`<br>읽고 요약하기|지식4 + 관찰2 + 창의2 =8 → 지식8 + 관찰4 + 창의4 =16|0G / 18 / +4|BOOK_KNOWLEDGE_PRIMER 보유 → 기존 책·대화 경험 조건 유지|
|`ACT_TRAIN_SELF_AGILITY_BASIC`<br>발놀림·균형 연습|기민4 + 창의2 + 체력2 =8 → 체력4 + 기민8 + 창의4 =16|0G / 18 / +4|없음 → 기존 책·대화 경험 조건 유지|
|`ACT_TRAIN_SELF_CRAFT_BASIC`<br>매듭·손기술 연습|재주4 + 관찰2 + 창의2 =8 → 재주8 + 관찰4 + 창의4 =16|0G / 18 / +4|없음 → 기존 책·대화 경험 조건 유지|
|`ACT_TRAIN_SELF_OBSERVATION_BASIC`<br>관찰기록법 따라하기|관찰4 + 공감2 + 창의2 =8 → 관찰8 + 공감4 + 창의4 =16|0G / 18 / +4|BOOK_OBSERVATION_METHOD 보유 → 기존 책·대화 경험 조건 유지|
|`ACT_TRAIN_SELF_EMPATHY_BASIC`<br>대화 되짚어보기|공감4 + 관찰2 + 지식2 =8 → 지식4 + 관찰4 + 공감8 =16|0G / 18 / +4|TAG_LIFE_ROUTINE_CONVERSATION_COMPLETED 태그 → 기존 책·대화 경험 조건 유지|
|`ACT_TRAIN_SELF_CREATIVITY_BASIC`<br>짧은 이야기·도안 만들기|창의4 + 예측2 + 지식2 =8 → 지식4 + 예측4 + 창의8 =16|0G / 18 / +4|없음 → 기존 책·대화 경험 조건 유지|

## 일하기8종 전체

|ID · 활동|현재 XP → v9 제안|현재 Gold / 기력 / 피로|현재 해금 → v9 권고|
|---|---|---|---|
|`ACT_WORK_HERBALIST_DRY_HERBS`<br>뵈뵈 · 약초 말리기|관찰10 =10 → 관찰10 + 지식4 =14|기본+12G·연차/효율변동 / 23 / +6|이전 반달 일반방문 완료: ACT_VISIT_HERBALIST → 기존 이전 반달 일반방문 조건 유지; 새 별 조건 없음|
|`ACT_WORK_TAILOR_MENDING_ASSIST`<br>다비다 · 수선 보조|재주10 =10 → 재주10 + 관찰4 =14|기본+12G·연차/효율변동 / 23 / +5|이전 반달 일반방문 완료: ACT_VISIT_TAILOR → 기존 이전 반달 일반방문 조건 유지; 새 별 조건 없음|
|`ACT_WORK_STOREKEEPER_DELIVERY_SORT`<br>요안나 · 배송물자 분류|예측10 =10 → 예측10 + 관찰4 =14|기본+13G·연차/효율변동 / 23 / +7|이전 반달 일반방문 완료: ACT_VISIT_STOREKEEPER → 기존 이전 반달 일반방문 조건 유지; 새 별 조건 없음|
|`ACT_WORK_MERCHANT_STALL_ASSIST`<br>루디아 · 가판 정리·판매 보조|예측10 =10 → 예측10 + 공감4 =14|기본+13G·연차/효율변동 / 23 / +6|이전 반달 일반방문 완료: ACT_VISIT_MERCHANT → 기존 이전 반달 일반방문 조건 유지; 새 별 조건 없음|
|`ACT_WORK_INNKEEPER_ROOM_TABLE_PREP`<br>마르다 · 객실·식탁 준비|공감10 =10 → 공감10 + 관찰4 =14|기본+12G·연차/효율변동 / 23 / +6|이전 반달 일반방문 완료: ACT_VISIT_INNKEEPER → 기존 이전 반달 일반방문 조건 유지; 새 별 조건 없음|
|`ACT_WORK_MUSICIAN_PERFORMANCE_PREP`<br>로다 · 공연 준비 보조|창의10 =10 → 창의10 + 관찰4 =14|기본+11G·연차/효율변동 / 23 / +4|이전 반달 일반방문 완료: ACT_VISIT_MUSICIAN → 기존 이전 반달 일반방문 조건 유지; 새 별 조건 없음|
|`ACT_WORK_SCRIBE_DOCUMENT_COPY`<br>바룩 · 문서 분류·필사 보조|지식10 =10 → 지식10 + 관찰4 =14|기본+11G·연차/효율변동 / 23 / +4|이전 반달 일반방문 완료: ACT_VISIT_SCRIBE → 기존 이전 반달 일반방문 조건 유지; 새 별 조건 없음|
|`ACT_WORK_BLACKSMITH_COLD_HORSESHOE_SORT`<br>후람 · 말굽 고치기 보조|재주10 =10 → 재주10 + 관찰4 =14|기본+14G·연차/효율변동 / 23 / +8|이전 반달 일반방문 완료: ACT_VISIT_BLACKSMITH → 기존 이전 반달 일반방문 조건 유지; 새 별 조건 없음|

## 기본 수업12종

|ID · 활동|현재 XP → v9 제안|현재 Gold / 기력 / 피로|현재 해금 → v9 권고|
|---|---|---|---|
|`ACT_LEARN_HERBALIST_IDENTIFY_HERBS`<br>뵈뵈 · 약재 판별 배우기|관찰20 =20 → 관찰28 + 지식6 + 재주6 =40|-60G / 24 / +6|Stage≥2 + 유효 TrustEvidence → 실제 첫 신뢰의뢰 인계 후 ★1; 별도 일반방문 조건 추가 안 함|
|`ACT_LEARN_BLACKSMITH_FORGE_RING`<br>후람 · 철제 고리 제작 배우기|재주20 =20 → 재주28 + 체력6 + 관찰6 =40|-60G / 24 / +6|Stage≥2 + 유효 TrustEvidence → 실제 첫 신뢰의뢰 인계 후 ★1; 별도 일반방문 조건 추가 안 함|
|`ACT_LEARN_TAILOR_MAKE_TRAVEL_BAG`<br>다비다 · 여행용 가방 제작 배우기|창의20 =20 → 창의28 + 재주6 + 공감6 =40|-60G / 24 / +6|Stage≥2 + 유효 TrustEvidence → 실제 첫 신뢰의뢰 인계 후 ★1; 별도 일반방문 조건 추가 안 함|
|`ACT_LEARN_GUARD_PATROL_ROUTE`<br>브나야 · 경계·순찰 동선 배우기|기민20 =20 → 기민28 + 관찰6 + 예측6 =40|-60G / 24 / +6|Stage≥2 + 유효 TrustEvidence → 실제 첫 신뢰의뢰 인계 후 ★1; 별도 일반방문 조건 추가 안 함|
|`ACT_LEARN_STOREKEEPER_LOGISTICS`<br>요안나 · 물류·장부 흐름 배우기|예측20 =20 → 예측28 + 지식6 + 관찰6 =40|-60G / 24 / +6|Stage≥2 + 유효 TrustEvidence → 실제 첫 신뢰의뢰 인계 후 ★1; 별도 일반방문 조건 추가 안 함|
|`ACT_LEARN_COACHMAN_CART_ROUTE`<br>가이오 · 수레·길 판단 배우기|기민28 + 관찰6 + 예측6 =40 → 기민28 + 관찰6 + 예측6 =40|-60G / 24 / +6|신뢰★1 → 실제 첫 신뢰의뢰 인계 후 ★1; 별도 일반방문 조건 추가 안 함|
|`ACT_LEARN_MERCHANT_TRADE_JUDGMENT`<br>루디아 · 가격·교역 판단 배우기|예측20 =20 → 예측28 + 지식6 + 공감6 =40|-60G / 24 / +6|Stage≥2 + 유효 TrustEvidence → 실제 첫 신뢰의뢰 인계 후 ★1; 별도 일반방문 조건 추가 안 함|
|`ACT_LEARN_INSTRUCTOR_STAMINA_BASIC`<br>디도 · 기초 체력훈련 배우기|체력20 =20 → 체력28 + 기민6 + 관찰6 =40|-60G / 24 / +6|없음 → 디도: 관계·방문 무관 유지|
|`ACT_LEARN_HUNTER_READ_TRACKS`<br>에단 · 흔적 읽기 배우기|관찰20 =20 → 관찰28 + 예측6 + 지식6 =40|-60G / 24 / +6|Stage≥2 + 유효 TrustEvidence → 실제 첫 신뢰의뢰 인계 후 ★1; 별도 일반방문 조건 추가 안 함|
|`ACT_LEARN_INNKEEPER_GUEST_OPERATIONS`<br>마르다 · 손님 응대·운영 배우기|공감20 =20 → 공감28 + 관찰6 + 예측6 =40|-60G / 24 / +6|Stage≥2 + 유효 TrustEvidence → 실제 첫 신뢰의뢰 인계 후 ★1; 별도 일반방문 조건 추가 안 함|
|`ACT_LEARN_MUSICIAN_COMPOSE_PERFORMANCE`<br>로다 · 연주·이야기 구성 배우기|창의20 =20 → 창의28 + 공감6 + 관찰6 =40|-60G / 24 / +6|Stage≥2 + 유효 TrustEvidence → 실제 첫 신뢰의뢰 인계 후 ★1; 별도 일반방문 조건 추가 안 함|
|`ACT_LEARN_SCRIBE_COMPARE_RECORDS`<br>바룩 · 기록 대조 배우기|지식20 =20 → 지식28 + 관찰6 + 예측6 =40|-60G / 24 / +6|Stage≥2 + 유효 TrustEvidence → 실제 첫 신뢰의뢰 인계 후 ★1; 별도 일반방문 조건 추가 안 함|

가이오의 현재40XP/★1은 이미 연결된 구현이며, 이 표를 적용한다고 다시+40을 더하지 않는다. 이미 확정된 과거20XP 가이오 계획도 실제 호스트의 구 영수증 보존 분기를 따른다. 디도 무조건 접근은 무료수업을 뜻하지 않는다(60G).

## 해금·협동·통솔의 지위

- 현재 일8종은 실제 일반방문 완료의 다음 반달부터 열린다. 온보딩/부재/예약/같은 반달 이전 칸 방문은 대체 증거가 아니다. v9도 이 규칙을 유지하며 기본 일에 새 별 조건을 얹지 않는다.
- v9 기본 수업 권고는 디도0별·관계/방문 무관, 나머지11명★1이다. 실제 첫 의뢰 인계가 필요하고, 구Stage2를 새2별로 복사하지 않는다. 가이오만 이 새 게이트가 현재 구현됐다.
- 별은 XP 배율이 아니다. ★2 응용/협동 수업도40, ★3는 개인 이야기·약속·역할 회수이며 무료수업·13번째 이드로 무조건수업·자동추가XP를 만들지 않는다.
- 같은 반달의 미래 의뢰 완료로 아직 잠긴 뒤 수업을 선예약할 수 없다. 네 칸은 확정 시점의 접근·돈·기력으로 검사한다. 새 해금은 다음 편집 가능한 계획부터다.
- 가이오/브나야 보조XP를 정당화하려면 이동·위치/속도 조절을 실제로 수행해야 한다. 바룩 예측6은 출처·시기·빠진 순서 추론을 추가한 과제 제안이며, 설명만 들었다고 자동 지급하는 값이 아니다.

|미등록 제안|XP|권고 문턱·자원|
|---|---|---|
|반복작업|체력8 + 기민4 + 재주4|신규수련안. ID/해금 미등록. 2년차 허용은 계산 모형 가정.|
|현장가설|지식4 + 관찰4 + 예측8|신규수련안. ID/해금 미등록. 2년차 허용은 계산 모형 가정.|
|마르다 · 공동 식탁·객실 준비|통솔10 + 공감4|★2 제안·실제 동석자/역할조율 장면 필요; +12G 기본품삯·기력23·피로+6|
|로다 · 합동 리허설 준비|통솔10 + 창의4|★2 제안·실제 동석자/역할조율 장면 필요; +11G 기본품삯·기력23·피로+4|
|마르다 · 공동 준비의 역할 나누기 배우기|통솔28 + 공감6 + 관찰6|★2 제안·실제 동석자/역할조율 장면 필요; −60G·기력24·피로+6|
|로다 · 함께 부르는 후렴 맞추기 배우기|통솔28 + 공감6 + 창의6|★2 제안·실제 동석자/역할조율 장면 필요; −60G·기력24·피로+6|

기본29행동(현재27+미등록 수련2)의 통솔XP는0이지만, 게임 전체 통솔 공급이0이거나★2 뒤에만 성장한다는 뜻은 아니다. v8~v10 모형의 친구휴식에는 아래 공급이 있다. 현재 실제 카탈로그는 REST_FRIEND 모드만 있고 카드0개이므로 이 배분도 생산 구현과 구분한다.

|친구휴식 모형|총8XP 배분|
|---|---|
|친구_지형산책|체력4 + 관찰2 + 공감2|
|친구_이야기구성|지식2 + 공감2 + 창의4|
|친구_약속정리|예측2 + 공감2 + 통솔4|

v10은 주로 친구_이야기구성을 예약하므로 그 친구휴식에서는 통솔을 직접 받지 않는다. 실제 Core/계절의 통솔·친밀은 참석자와 행동이 정해진 뒤 별도 작성해야 하며 합성사건 표본을 자동 구현으로 승격하지 않는다.

## 적용 전 해결할 충돌

- **P0 MIXED_GLOBAL_BASELINE**: 현재 수련8·일10·대부분 수업20, 가이오만40/★1. v9 전역40/14/16/1305 계산안과 현재 생산 수치가 혼재한다. 다음 처리: 이 기준표를 제작용 입력으로 사용하되 전역 채택 및 적용 시점을 별도로 확정한다.
- **P0 GROWTH_AND_FROZEN_SAVE**: 성장곡선은 실제2700, 제안1305. 현재(value,잔여XP)와 확정 계획/보상 영수증을 새 공식에 그대로 검증하면 복원 실패 가능. 다음 처리: 신규회차·기존 회차·이미 확정된 계획의 성장규칙 버전/변환 계약을 구현 전에 정한다.
- **P0 LEGACY_GATE_REMAINING10**: 가이오를 제외한 잠금 수업10개는 아직 Stage2+TrustEvidence. 새 별을 Stage 숫자로 복사하면 서사·수업 게이트가 충돌한다. 다음 처리: 새 NPC별 첫 의뢰 실제 완료→★1 수업 평가로 명시 연결. 디도 예외와 구 확정 수업 영수증 보존.
- **P0 SAME_HALF_GATING**: 계획은 네 칸을 확정 시점에 검사한다. 앞 탐방에서 얻을 미래★1로 뒤 수업을 예약할 수 없다. 다음 처리: 새 해금은 다음 편집 가능한 계획에서 표시. 이미 확정된 계획은 비용/XP/영수증을 일괄 교체하지 않는다.
- **P1 SEMANTIC_SECONDARY_XP**: 보조XP는 자동 보너스가 아니라 실제 수행 근거가 있는 고정 배분. 가이오/브나야는 이동·위치조절, 바룩 예측6은 출처/시기/순서 추론 과제를 원고에 포함할 때의 제안. 다음 처리: 원고·수행 기록과 배분을 대조하고 실제로 하지 않은 행동 XP를 지급하지 않는다.
- **P1 LEADERSHIP_SCOPE**: 기본29(현27+미등록수련2)에 통솔XP가 없다. 그러나 친구_약속정리 모형에 통솔4가 있고 Core/계절의 실제 참여 행동도 별도 출처다. 다음 처리: 통솔은★2 이후에만 오른다고 단정하지 않는다. 친구·사건·협동 경로를 각각 실제 콘텐츠와 매핑한다.
- **P1 WORK8_NOT32**: 현 카탈로그 WORK는8개 ID다. NPC당4개씩 총32개 독립 활동이 실제 등록됐다는 증거가 이 카탈로그에는 없다. 다음 처리: 기존8개 전체를 이번 표에 포함. 별도32업무 제작을 완료했다고 추정하거나 신규ID를 생성하지 않는다.
- **P1 MODEL_ECONOMY_NOT_CURRENT**: v9/v10 모델은 임금 효율 보너스 제외·책50G 혼합 예약비·일회 상자 수입·현재 강제 경제가이드/60G 제외 조건을 사용했다. 다음 처리: 실제 자원식·가이드·현재 품목 가격·구현된 수입만 넣은 대조표로 재검산한다.
- **P1 HISTORIC_V9_CURRENT_LABELS**: v9 JSON의 current_runtime affinity1/가이오20·구Stage/Save20 설명은 당시 조사 상태다. 현재 친밀 일2·배움4·가이오40/★1·Save21과 구분해야 한다. 다음 처리: v9 원문은 보존하고 현재 칼럼은 현 에셋/코드에서 별도 추출한다.

## 확인한 소스와 검수 한계

27개 카탈로그 ID와 자원 바인딩을 일대일 매핑했고,7/8/12개 개수·현재 XP·제안16/14/40 총량·기본 수업 게이트10/1/1을 구조적으로 검사했다. 소스 SHA256은 JSON에 남겼으며 읽기 전후 동일하다. Unity 실행·실제 사용자 저장·원본 Editor·노션 갱신은 하지 않았다.

- `catalog`: [ActivityPlanCatalog.asset](D:/unity/project/UDT3/UDT3/Assets/_UDT3/Data/System/ActivityPlanCatalog.asset)
- `resources`: [LifeResources_Prototype.asset](D:/unity/project/UDT3/UDT3/Assets/_UDT3/Data/System/LifeResources_Prototype.asset)
- `catalog_contract`: [ActivityPlanCatalog.cs](D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Core/ActivityPlanCatalog.cs)
- `resource_resolver`: [LifeResourceDefinition.cs](D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Core/LifeResourceDefinition.cs)
- `resource_rules`: [ActivityResourceRules.cs](D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Runtime/ActivityResourceRules.cs)
- `access_evaluator`: [ActivityAccessEvaluator.cs](D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Runtime/ActivityAccessEvaluator.cs)
- `host`: [HalfMonthPlanPlayTest.cs](D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.cs)
- `growth`: [StatGrowthCalculator.cs](D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Runtime/StatGrowthCalculator.cs)
- `stat_state`: [StatStateEntry.cs](D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/State/StatStateEntry.cs)
- `settlement`: [PlanXpSettlement.cs](D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Runtime/PlanXpSettlement.cs)
- `v9`: [curriculum_proposal.json](N:/개인/0게임개발/UDT3/output/lesson_curriculum_v9_20261020/curriculum_proposal.json)
- `v9_notes`: [curriculum_notes.md](N:/개인/0게임개발/UDT3/output/lesson_curriculum_v9_20261020/curriculum_notes.md)
- `v8_friend`: [solve_life_curriculum_results.json](N:/개인/0게임개발/UDT3/output/life_integration_v8_20261020/solve_life_curriculum_results.json)
- `v10_policy`: [year_plan_calculate.py](N:/개인/0게임개발/UDT3/output/first_year_plan_v10_20261020/year_plan_calculate.py)
