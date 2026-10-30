# 바룩 재방문 친밀 −4: 원인 및 생산 원고 연결 범위

2026-10-21. 실제 입력은 UI 담당이 수행했고, 이 문서는 기록된 QA 상태·정확히 일치하는 저장 사본과 생산 소스/에셋을 읽어 독립 대조했다. 생산/clone 편집, UI 명령, 원본 저장 경로 접근은0이다. `routes_expected.json` 원본 기대값은 변경하지 않았다.

## 확인된 관측

`route_comparison_A_stable_h0_h5_002.json`은 실제 존재한 안정6개(.json+.save.json)만 비교했다. 회사/제품/clone/runId/Current/profileHash 및 원문사본 SHA가 모두 정상이고 거절0이다.

|반달offset|바룩 기대|바룩 실제|차이|
|---|---:|---:|---:|
|0|4|4|0|
|1|6|6|0|
|2|10|10|0|
|3|16|12|−4|
|4|20|16|−4|
|5|22|18|−4|

모든6개 종료 경계의9능력·잔여XP·기력·피로·Gold·실제4activity ID·소유1/장착0·imprint222는 기대와 일치한다. 최종77G/피로0/기력49이며 능력[17,13,15,20,17,11,10,10,13]도 일치한다. 6개 마지막 슬롯 경계만 직접 넣은 보고서이므로 나머지18개 개별 완료 순간은 이 보고서에서 미관측이다. UI 담당의24활동 입력 증거와 혼동하지 않는다.

`82cc6713911c43508c532c247fecc8ed.json`의 실제 표시 기록은 “방문 안내 / 지금은 나눌 수 있는 대화가 없어요. / 다음”이다. h3 종료 원문의 routine.completed는 h0 `DLG_SCRIBE_FIRST_VISIT`만 포함하며, h3 바룩 재방문 완료 기록은 없다. 바룩 마지막 의미 교류 index13은 h3 근무다.

## 직접 원인과 +4의 조건

1. `LoadRoutineDefinitions`는 생산에서 RoutineDialogues17개를 기본 로드한다. 이 중13개는 NPC별 첫 대화,4개는 가이오의 ordinary revisit다. 바룩 생산 기본 원고는 `BaruchFirstVisit.json` 한 개뿐이다.
2. `TrySelectOrdinaryRevisit`는 ordinaryRevisit=true, NPC/activity 일치 후보만 고른다. 바룩 후보는0이다.
3. 최초 대화는 nonrepeatable이라 완료한 sceneId로 다시 시작하면 `SCENE_ALREADY_COMPLETED`로 정상 거절한다. 이는 잘못된 이력키 충돌이 아니다. 첫 방문 owner(0,0,ACT_VISIT_SCRIBE)와 h3 owner(3,0,ACT_VISIT_SCRIBE)는 다르다. 반대로 최초 원고를 매번 다시 시작하도록 중복검사를 완화하면 기존 완료·선택 기록을 훼손한다.
4. `ObserveResults`는 연결할 원고가 없으면 IsRoutineDialogueUnavailable과 빈 preview를 설정한다. `FinishVisitPresentation`의 주석과 실행은 preview 종료가 일정 진행만 한다고 명시한다.
5. 친밀+4는 `RoutineDialogueSession.TryComplete`가 실제 End 마지막 문장에 도달하고 상호작용 영수증을 기록할 때 지급한다. `visitGreeting`이 실제 연결된 완료도 별도 +4 경로다. 방문 비용/활동영수증 자체는 대화완료 증거가 아니므로 fallback을 닫는 것만으로 +4를 만들지 않는다.
6. CTX3 인사는 현재 반달 DialogueVisitOrdinal>=3에서만 붙는다. h3 방문은 이전 반달까지의 누적 두 번째 방문이어도, **현재 반달의 첫 번째**라 ordinal1이다. 그래서 CTX3도 적용되지 않는다.

따라서 마지막 클릭 누락·상점 선택·공유 completion tag 충돌이 원인이 아니다. 이 경로의 기대값은 ‘모든 예정 방문에 실제 대화가 연결되어 완료된다’는 가정을 포함했는데, h3에서 현재 생산 콘텐츠가 그 가정을 충족하지 못했다. 알려진 미연결을 실패로 보존하며 실제18을 새 기대22 대신 몰래 채택하지 않는다. 새 XP·돈·친밀 보상/대사는 생성하지 않았다.

## 승인 원문 자산은 어디까지 있는가

- `Resources/Npc13SituationTests/SCRIBE_STAGE0_ROUTINE_A.json` — 날짜도 한 줄, Stage0, 재방문, 현재 반달 방문ordinal1, 선택3개가 있는6노드/13발화.
- `.../SCRIBE_STAGE0_ROUTINE_B.json` — 책갈피의 긴 꼬리, 같은 구조·조건.
- `.../SCRIBE_STAGE0_ROUTINE_C.json` — 같은 말 다른 글씨, 같은 구조·조건.
- `.../SCRIBE_STAGE0_ROUTINE_D.json` — 쓰지 않는 시간, 같은 구조·조건.
- `.../SCRIBE_MICRO_01.json` — 마침표에서 고개를 들고, 같은 반달 두 번째 실제 방문 ordinal2, Stage0이상, choiceFree, 바로반복방지,1노드/5발화.
- `Resources/VisitPreludes/BARUCH-CTX2.json` — 공개 문서 마지막 줄을 확인하는2발화 도입. 본 대화 대체가 아니며 기존 test/prelude 조건에 종속된다.
- `Resources/VisitGreetings/BARUCH-CTX3.json` — 반복 방문 인사. 앞서 말한 반달ordinal>=3 조건이 있다.
- `Stage1RoutineTests/Stage1EntryTests/Stage1MemoryTests/Stage1MicroTests`에는 바룩 자료가 없다. 현재 그 폴더들의 owner는 가이오뿐이다. Stage0 원고를 Stage1이라고 부르거나 준비됐다고 보고하지 않는다.

4routine+micro1의 metadata는 `OWNER_DELEGATED_IMPLEMENTATION`, `context: Explicit situation test only`다. `Tools/NPC13-STAGE0-STABLE-ID-ADDENDUM.json`은 2026-09-30 content lock과 사용자 위임에 의한13 NPC Stage0/second-visit Micro의 ID 채택을 기록한다. 즉 **승인한 문구와 ID는 존재**하지만 **생산 자동선택에 이미 승격된 대화는 아니다**.

## flags0의 의미

실제04_InGame의 routineSituation/Stage1Routine/Stage1Entry/Stage1Memory/Stage1Micro/Npc13Situation/Automatic flags는 전부0이다. 이들 필드는 독립 검수용 입력을 켜는 구조다. `RoutineAutomaticTestProfile`은 purpose=`EXPLICIT_TEST_WORLD_ONLY`를 요구하고, 클래스 주석도 scripted test world이며 production weather/NPC simulation이 아니라고 명시한다.

새 온보딩 기획 때문에 이미 생산 연결된 바룩 대화를 의도적으로 제거했다는 근거는 이번 소스·인계자료 읽기에서 찾지 못했다. 확인 가능한 것은 현재 테스트와 생산 경로의 분리다. 따라서 ‘단순 실수로 flag를 꺼 놓았다’는 설명도 확정할 수 없다.

## 이번D에서 할 일과 E 이전 연결 단위

이번D에서는 실제 회차를 보존하여 C01/전투까지 계속 검증하고, 바룩 친밀 −4만 알려진 콘텐츠 미연결로 분리한다. 이드로·다른 NPC/성장·가격·카드를 바꾸거나 회차에 보상4를 주입할 이유가 없다.

**단순 flag1줄 또는 원고 파일 이동은 안전한 최소 수정이 아니다.**

- 폴더만 옮기면 explicit situation이 여전히 필요하여 생산에서 자동 시작되지 않는다.
- ordinaryRevisit=true만 바꾸면 기존4routine의 선택이 있는 구조, 상황/ordinal 조건이 choiceFree인 ordinary 계약과 충돌한다.
- broad flag를 켜면67개 NPC situation 원고와 테스트용 상황 확인 프로필을 함께 노출하며, 실제로 없는 업무/세계 상태를 확인된 것으로 만들 위험이 있다.
- 실제 대화가 새로 가능해지면 친밀+4 누적, 친밀30 의뢰 도착, 신뢰 후 분기, 재접속과 반복 보상 방지까지 파급된다. 문구 승인과 무관하게 생산 eligibility/selection/기존저장 버전 계약을 정해야 한다.

권장 다음 단위는 **생산 일반 재방문 계약 확정 → 바룩 Stage0 승인 원고의 제한된1건을 생산 조건으로 연결 → 실제 완료+4/중복0/저장복원/친밀30 도착 검수 → 다른 NPC로 확장**이다. 기존 문구·선택을 재사용하고 미확인 세계 사실을 자동 확정하지 않는 별도 production selector/eligibility가 필요하다. 이것은 전반 활동 보상·관계 연결에 속하므로, D 검수 도중 몰래 고치기보다 다음E 전 단계로 범위를 명시해 진행할 근거가 충분하다. 본 문서는 구현하지 않는다.

추가 읽기 이슈: CTX3 원문은 “추가 친밀도와 특별 이야기 효과는 없습니다.”라고 하지만 현재 greeting 완료 코드는 +4를 기록한다. h3는ordinal1이라 이 경로에 들어가지 않았으므로 이번 −4의 원인이 아니다. 반복 방문 제한/교류 기본 보상과 안내 문구 일치 여부를 별도 검수해야 한다. 실제3회방문을 시험했다고 주장하지 않는다.

파일 원문 hash·조건·승인 metadata는 같은 이름의 `.json`에 보존했다. 원본 기대값과 이미 생성한 QA 증거·보고서는 덮어쓰지 않았다.
