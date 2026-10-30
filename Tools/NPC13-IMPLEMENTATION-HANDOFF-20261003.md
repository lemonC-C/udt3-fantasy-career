# 최신 업데이트 — 2026-10-04 글자 표시·가이오 첫 선택 기억 / Save13
생활 방문 대사·지문·나레이션은 초당28문자, 0.25초 홀드 후4배속. 완성 전 다음/진행 차단, 가속 입력을 뗀 뒤 새 클릭으로 진행. 선택지는 기존 명시 선택. 퇴장 페이드에서 완성 문장 보존.
가이오 Stage1 Routine A3개 변형/9응답을 별도 상황 테스트에 연결. 저장된 실제 첫 일반 방문 선택+BASE 인사 근거만 사용. C01 이후 첫 방문/이전 저장 Unknown은 회상 금지. 완료 기록 openingMode 추가로 Save13, 기존 Save12 이하 보상·선택 보존/과거 선후관계 추측 금지. 기존 승인 ID30개 재사용.
Unity9실행·105캡처 PASS, C#오류/경고0. 신규90복원·실제Play3재실행/3저장재시도·기존 업무204복원/자동566복원/13NPC78화면/Core·생활 회귀 PASS. 상세: Tools/GaiusStage1Memory_20261004/IMPLEMENTATION-REPORT.md 및 verification-summary.json.
Owner 메뉴: UDT3 → Play Tests → 가이오 Stage1 첫 선택 기억 테스트 실행 (별도 저장). 새 테스트 저장은 TALK 첫 선택 fixture, 기존 저장 덮어쓰기 없음. 일반 방문에서도 새 글자 표시를 확인할 수 있다. 모바일 실기기는 미검증.
Owner 추가 지시: C01~C18 직업 책임·MBTI 방법 선택 수정 중. 새 정본 확정 전 Core 선택/문구/연결은 반영하지 않는다. 이번에는 생활 선택만 사용하고 C01 완료 여부 외 새 Core 분기를 사용하지 않았다.
다음: 승인된 Stage1 Micro 조건 확인·연결. Core 작업은 수정 정본을 대조한 뒤 이어간다.

---

# 최신 업데이트 — 2026-10-04 CTX3·화면 전체 진행
승인12명 CTX3 기본 인사41줄 연결. 같은 반달 세 번째 이후 실제 방문, 부재 제외, 관계/기억/보상 추가 없음. 가이오 후보·고관계 변형 제외. 인사는 표시 전용이며 재실행 시 첫 줄부터, Save12 유지.
생활 방문 대사/지문/나레이션/안내의 ‘다음’ 버튼을 같은 위치의 글씨로 변경하고 화면 내 클릭/주 터치 누름→뗌으로 진행한다. 선택지는 명시 선택, 홀드·취소·중복·선택 클릭의 응답 건너뜀 차단.
Unity5실행·101캡처·C#오류/경고0. 전체13NPC 자동 방문, 신규 입력 처리, 부재13명, Core/생활 회귀 PASS. 물리 모바일은 미시험. 상세: Tools/VisitPointer_20261004/IMPLEMENTATION-REPORT.md 및 verification-summary.json.
다음: 가이오 Stage1 Routine A를 실제 첫 일반 방문 선택 이력에 연결. 미확인 과거 사실을 생성하지 않는다.

---

## CURRENT — 2026-10-04 Stage1 진입 최초1회 + 세 번째 방문 인사 검수

가이오 Stage1 첫 인사 《먼저 부르는 이름》을 첫 일반 방문 완료 이후의 별도 테스트에 연결했다. 최초1회·같은 줄 복원·단계/이름/이력/상황 검증. 기존 ID10 재사용, Save12 유지. Unity8실행·83화면·C#오류/경고0. 신규3경로/36복원/실제Play3재실행·3저장 재시도, 기존 첫방문39경로/454복원·Stage0 177경로/1660복원·자동73장면/566복원·13NPC78화면 및 Core/생활 회귀 PASS. Owner는 직전 B/C가 잘 작동한다고 확인했다.

메뉴: UDT3 → Play Tests → 가이오 Stage1 첫 인사 테스트 실행 (최초 1회). 별도 stage1_entry_slot0.json. 자연스러운 관계 상승과 C01 이후 첫 일반 방문 접합·Routine A 기억 분기는 미구현이다. 상세: GAIUS-STAGE1-ENTRY-20261004.md 및 GaiusStage1Entry_20261004/verification-summary.json.

같은 반달 세 번째 이후 CTX3 멘트는 승인12명 + 가이오 보조 원고에 존재하며 현재 NPC 인사는 미연결(공통 시스템 안내만 있음). 전문·승인 근거·Notion 대조: NPC-CTX3-SOURCE-AUDIT-20261004.md. 이번 작업은 CTX3 검수만 완료, 실행 연결 완료 아님.

다음 우선순위: 승인12명 CTX3 기본 인사 연결 → 실제 첫 선택과 C01 선후관계에 따른 Routine A 연결. 가이오 보조 후보/고관계 변형 Stage조건은 미확정 상태를 보존한다. 추가 관계 보상/비용/사건 사실을 만들지 않는다.

Notion 최신: https://app.notion.com/p/3ef5072731a781969b51c52fb3ed9c46
CTX3: https://app.notion.com/p/3ef5072731a781e4a2c8d8d42480716d

---
이하 이전 단위 기록(당시 상태 보존).

## CURRENT — 2026-10-04 가이오 Stage1 일반 대화 B·C 별도 테스트 완료

직전 중앙 지문·발화자 이미지 적용은 Owner가 확인했다. 다음 단위로 승인 원문 B/C 두 장면을 전용 상황 테스트에 연결했다. 기존 ID20 재사용, 신규 ID0. Unity4실행·6분기·63복원·실제Play 재실행3·저장 실패 재시도3·10화면·달력 복귀2 PASS. C#오류/경고0, Save12 유지. 기존 자동73장면 및 C01/C02 기존 구현·생활 회귀 PASS.

메뉴: UDT3 → Play Tests → 가이오 Stage1 일반 대화 테스트 실행 (별도 관계 설정). 별도 stage1_routine_slot0.json만 초기 테스트 Stage1/첫 대화 이력을 설정한다. 기존 저장은 덮어쓰지 않는다. 자연스러운 Stage1 진입과 관계 수치는 이번에 구현하지 않았다. Stage1 Micro 미연결로 두 번째 이상 방문 안내는 정상이다.

상세·원문·검증: `GAIUS-STAGE1-ROUTINE-20261004.md`, `GaiusStage1Routine_20261004/verification-summary.json`.
Notion: https://app.notion.com/p/3ef5072731a7811bad9de0cfce2dfafa
다음: Stage1 진입 인사 최초1회와 실제 첫 일반 방문 선택에 따른 Routine A 연결. 13인 전체 상위 단계 완료 아님.

---
이하 이전 단위 기록(당시 상태 보존).

# 13 NPC 생활대화 구현 인수인계 — 2026-10-03
> 최신 — [평시 방문 정책·중앙 지문·발화자 이미지](NPC-VISIT-PRESENTATION-20261004.md). Unity5실행·123화면 PASS, Save12 유지. 승인 평시 허용/저장 부재 우선. 방문 지문은 중앙, 대사는 하단, NPC 이미지 영역은 해당 NPC 발화 때만 표시. [Notion 최신](https://app.notion.com/p/3ef5072731a7811091d2d07d85794d7f). 아래는 이전 기록.
> 최신 — [승인 업무 도입→방문 대화](NPC-VISIT-WORK-20261004.md).12인 CTX2·32원문 줄 연결. Save12, Unity9실행·123화면 PASS. 별도 메뉴 NPC 업무 도입 테스트 실행 (첫 방문 활동), npc_work_slot0.json. 실제 세계 업무 일정과 가이오 보조 CTX는 미연결. [Notion 최신 상세](https://app.notion.com/p/3ee5072731a78154b094daebb00017a9). 아래는 이전 기록.
> 최신 — [헛걸음 정산·저장·대화 기회 보존](NPC-VISIT-ABSENCE-20261004.md). Owner 일반 방문 동일 비용 확정 반영. Save11, Unity7실행·91화면 PASS. 전용 메뉴 `방문 헛걸음 테스트 실행 (첫 활동 부재)`, 별도 npc_absence_slot0.json. 실제 부재 사건 일정과 CTX2 업무는 미연결. [Notion 최신 상세](https://app.notion.com/p/3ee5072731a7811c84a9f65ae944fe63). 아래는 이전 기록.
> 최신 2026-10-04 — [저장 사실 기반 방문 판정·마무리 안내](NPC13-WORLD-FACTS-20261004.md). Unity5실행·117화면 PASS, 13인4방문52영수증/52복원, Save10. 세 번째 이후 안내 수정. 실제 날짜·방문 시도·완료 대화·관계 조회 연결. 날씨/업무/출석 실제 생성은 미연결이며 Unknown 유지. [Notion 최신 상세](https://app.notion.com/p/3ee5072731a781b49f9ff3e6ced18661). 기존 자동 테스트 메뉴/저장으로 이어하기. 아래는 이전 기록.

> 최신 — [Stage0 자동 선정 구현·검증](NPC13-AUTOMATIC-SELECTION-20261003.md): Unity7검사 PASS, 실제98화면, Save10. `UDT3 → Play Tests → 13 NPC 대화 자동 선정 테스트 실행`. 명시적 테스트 상황 공급이며 실제 세계 날씨/업무/출석 공급은 후속이다. [Notion 최신 제작 정본](https://app.notion.com/p/3ee5072731a7811c8271d93320167e6f)에15원본 전문44페이지와 전체 검증을 게시·재조회했다. 앞으로 모든 작업은 [Notion 기록 규칙](NOTION-DOCUMENTATION-WORKFLOW.md)을 따른다. 아래는 이전 체크포인트.

> 최신 통합 작업 — 2026-10-03: Owner의 전체 구현·검증 위임에 따라 13명 Stage0 일반 재방문52장면과 두 번째 방문 Micro21장면을 연결했다. **Unity 7개 검사 실행 PASS**, 신규 전용 메뉴 `UDT3 → Play Tests → 13 NPC Stage0 통합 테스트 실행`에서 최종 플레이 가능. [최신 구현·검증·플레이 안내](NPC13-STAGE0-IMPLEMENTATION-20261003.md)를 우선한다. 새 실행 ID518개는 위임에 따른 채택이며 개별 명칭 직접 승인으로 기록하지 않는다. Save10 유지. 아래 가이오 단독 범위·미연결 설명은 이전 체크포인트다.

> 후속 Micro 작업 — 2026-10-03: Owner가 Stage0 플레이 정상 동작을 확인했다. 같은 반달 두 번째 마구간 방문용 Stage0 Micro 2장면을 기존 별도 테스트에 연결했다. [최신 구현·검증 보고](GAIUS-MICRO-IMPLEMENTATION-20261003.md)를 우선한다. Save10 유지, 신규 영구 ID 없음.

> 최신 후속 작업 — 2026-10-03: Owner의 상황 선택 테스트 승인과 개발·검증 위임에 따라 가이오 Stage0 재방문 4장면을 별도 Unity 생활 테스트에 연결했다. 회차별 선택·상황 저장으로 SaveVersion은 10이다. [현재 구현 및 검증 보고](GAIUS-STAGE0-IMPLEMENTATION-20261003.md)를 우선한다. 아래 Save9와 재방문 미연결 설명은 이전 체크포인트 기록이다.

현재 체크포인트는 **승인 원문 출고본·Unity 원문 확인 화면 PASS / 13명 첫 일반 방문 기반·실제 UI 검증 PASS / 기존 기능 회귀 PASS**다. Owner는 아래 전용 메뉴에서 13명 첫 일반 방문을 플레이하고, 별도 원문 화면에서 686개 원고를 확인할 수 있다. 전체 재방문·신뢰 사건·관계 성장까지 자동 생활 실행으로 구현 완료한 상태는 아니다.

이 문서는 기존 인수인계의 기록을 지우지 않고 최신 상태를 별도로 정리한다. 이미 승인된 대사·선택 문구를 다시 승인받지 않는다. 새 영구 ID·수치·트리거는 해당 승인 범위와 명시된 정본 근거를 확인한다.

## 1. 이번에 확정·작성한 범위

| 구분 | 현재 범위 | 완료 판정 |
|---|---|---|
| 승인 원문 보존판 | 13인 개별 TXT, 통합 TXT, 540쪽 PDF, 전체 공통 조건, 출처·조건·선택·분기 제목 연결표 | 원문 검증 PASS |
| 원고 장면 색인 | 비가이오 643개 + 가이오 승인 원본 8권의 장면 43개 = 686개 | 원문 색인 완료. 실행 그래프 686개를 뜻하지 않음 |
| 가이오 보조 원고 | 12편·202행을 별도 보존 | 최신 원문·표시 역할·사용 조건 연결 별도 |
| Unity 원문 확인 화면 | 686개 장면·화면용 분할 1,910쪽·3개 화면 크기·16개 캡처 | **Unity 원문 확인 화면 PASS**, 저장 파일 불변 |
| 실제 생활 첫 일반 방문 | 기존 가이오 1장면 + 신규 12명 12장면. 도입 → 원문 3선택 → 선택한 응답 → 마무리 | **기반·실제 UI PASS:** 39경로·454회 디스크 복원·기존 포함130ID. 실제 Play13회·39캡처·138원문행·2화면크기·마지막 방문 후 달력 복귀13회 |
| 전체 재방문·Trust·Cameo·Micro·Callback | 승인 원문과 일부 기존 가이오 검토 그래프 확보 | 자동 선정·정산·저장·전체 실행 미완료 |

원문 출고본은 [먼저 읽어주세요](D:/unity/project/UDT3/UDT3/Tools/NpcDialogueSourceRelease_20261003/먼저_읽어주세요.txt), [장면별 JSON](D:/unity/project/UDT3/UDT3/Tools/NpcDialogueSourceRelease_20261003/장면별_연결표.json), [장면별 CSV](D:/unity/project/UDT3/UDT3/Tools/NpcDialogueSourceRelease_20261003/장면별_연결표.csv)에 있다. 원본 19개 해시와 22,355행을 직접 대조했다. 추가 첨부 선택지 TXT를 반영한 최신 10인 조합은 274묶음·750항목이며 불일치가 없다. PDF에서도 공백·구분선 이외 원문 20,859행의 추출 순서를 검증했다. 근거: [원문 보존 검증](D:/unity/project/UDT3/UDT3/Tools/NpcDialogueSourceRelease_20261003/검증/원문보존_검증.json), [SHA256 목록](D:/unity/project/UDT3/UDT3/Tools/NpcDialogueSourceRelease_20261003/파일목록_SHA256.json).

`장면별_연결표.json`의 `runtimeStableId:null`은 원문 보존판이 실행 ID를 부여하지 않는다는 뜻이다. 이후 승인·채택된 실행 ID의 권위는 아래 별도 Addendum과 제작 데이터에 있다. 출고본의 원문 행·출처를 실행 데이터 변경에 맞춰 덮어쓰지 않는다.

## 2. Owner가 채택한 120개 ID

Owner의 직접 답변 **“120개 ID 채택 승인”**을 [NPC13-FIRST-VISIT-STABLE-ID-ADDENDUM.json](D:/unity/project/UDT3/UDT3/Tools/NPC13-FIRST-VISIT-STABLE-ID-ADDENDUM.json:2)에 기록했다. 범위는 가이오를 제외한 12명의 **첫 일반 방문 장면 12개·진행 노드 72개·선택 36개**다. 이드로 필수 온보딩 `IDRO-ONBOARD`는 포함하지 않고 `IDRO-1F`만 포함한다.

이 승인은 나머지 재방문·관계 승급·Trust Evidence·Memory·Operation·보상 ID를 함께 승인한 것이 아니다. 기존 가이오 첫 방문 10개 ID와 [가이오 추가 312개 승인 기록](D:/unity/project/UDT3/UDT3/Tools/GAIUS-ALL-STABLE-ID-ADDENDUM.json:2)은 그대로 유효하다. 가이오의 이미 승인된 312개 ID를 다시 미승인으로 돌리지 않는다. 다만 ID 승인이 해당 장면의 실제 생활 트리거·보상·조건 공급까지 구현됐다는 뜻은 아니다.

[Build-NpcFirstVisitCatalog.py](D:/unity/project/UDT3/UDT3/Tools/Build-NpcFirstVisitCatalog.py:102)는 승인 문구·후보 해시·원문 연결 해시·승인 ID 집합을 대조한 뒤 채택한다. 신규 12장면은 각각 6노드·3선택이며 원문에서 검토한 36개 응답 경로만 포함한다. 채택 검증은 승인 Addendum의 `promotionValidation`에 기록되어 있다. 이 생성기의 PASS를 Unity Play PASS로 바꾸어 보고하지 않는다.

| NPC | 원고 라벨 | 실제 첫 방문 데이터 |
|---|---|---|
| 이드로 | `IDRO-1F` | `IdroFirstVisit.json` |
| 가이오 | 기존 승인 첫 일반 방문 | `GaiusFirstVisit.json` 유지 |
| 뵈뵈 | `PHOEBE-F` | `PhoebeFirstVisit.json` |
| 브나야 | `BEN-F` | `BenFirstVisit.json` |
| 바룩 | `BARUCH-F` | `BaruchFirstVisit.json` |
| 요안나 | `JOANNA-F` | `JoannaFirstVisit.json` |
| 루디아 | `LYDIA-F` | `LydiaFirstVisit.json` |
| 마르다 | `MARTHA-F` | `MarthaFirstVisit.json` |
| 후람 | `HURAM-F` | `HuramFirstVisit.json` |
| 다비다 | `TABITHA-F` | `TabithaFirstVisit.json` |
| 디도 | `TITUS-F` | `TitusFirstVisit.json` |
| 에단 | `ETHAN-F` | `EthanFirstVisit.json` |
| 로다 | `RHODA-F` | `RhodaFirstVisit.json` |

위 파일의 공통 위치는 [Assets/_UDT3/Resources/RoutineDialogues](D:/unity/project/UDT3/UDT3/Assets/_UDT3/Resources/RoutineDialogues)다. 실제 생활 로더는 이 경로만 읽는다. 이드로·루디아의 주민 발화는 장면 내부 표시 역할로 보존하며, 14번째 마을 NPC나 관계·기억용 영구 ID를 새로 만들지 않는다.

## 3. 원문 확인 화면과 실제 Runtime의 차이

원문 확인 메뉴는 **UDT3 → Play Tests → 13인 생활대화 승인 원문 확인**이다. [메뉴 코드](D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Editor/NpcManuscriptReviewMenu.cs:13)와 [읽기 전용 화면](D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Debug/NpcManuscriptBrowser.cs)을 사용한다. 이 화면은 원문 선택·분기·조건·편집 메모를 읽기 위한 것이며 생활 선택 결과나 Trust, 대화 완료, Save를 만들지 않는다. `Resources/ManuscriptReview/NpcCatalog.json`을 실제 대화 로더에 넣지 않는다.

첫 일반 방문 전용 메뉴는 **UDT3 → Play Tests → 13 NPC 첫 일반 방문 테스트 실행**이다. [전용 메뉴 코드](D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Editor/NpcFirstVisitPlayTestMenu.cs:23)는 `npc_first_visit_slot0.json`을 사용한다([저장 파일명](D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Editor/NpcFirstVisitPlayTestMenu.cs:12)). 기존 생활 테스트의 저장과 분리되어 첫 방문을 확인할 수 있다. 이 전용 화면은 13명 실제 Play와 1100×799·800×480 화면 검증을 통과했으며 Owner 플레이가 가능하다.

실제 생활에서는 [HalfMonthPlanPlayTest.RoutineDialogue.cs](D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.RoutineDialogue.cs:21)가 활동·NPC에 맞는 첫 방문 정의를 골라 [RoutineDialogueSession](D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Runtime/RoutineDialogueSession.cs:29)으로 시작하거나 저장 위치를 복원한다. Stage 0, 일반 대화 이력의 알려진 상태, 실제 첫 일반 대화 여부, 해당 활동 영수증·슬롯 소유권을 확인한다. 첫 방문 완료를 반복 방문마다 다시 실행하지 않는다.

현재 생활 테스트가 프롤로그 이후 상황이라는 것은 명시적인 테스트 전제다. 필수 온보딩 완료 Flag를 만들어 둔 것이 아니다. NPC 존재·긴급 업무 여부도 현재 `true, true`로 주입하는 프로토타입 입력이다. 근거: [일반 대화 테스트 전제](D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.RoutineDialogue.cs:17), [존재·업무 입력](D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.RoutineDialogue.cs:69). 이를 전 NPC 부재·일정·장면 맥락을 실제로 해결한 것으로 보고하지 않는다.

정본 첫 방문이 등록된 NPC의 후속 재방문이 아직 연결되지 않은 경우, 구 액티비티 v9의 임시 NPC 인용문으로 되돌아가지 않는다. 대신 **UI ‘방문 안내 / 추가 대화 준비 중’과 ‘돌아가기’**를 표시한다. 이는 NPC 대사나 새 대화 콘텐츠가 아니며 대화 완료·새 관계/기억 기록을 만들지 않는다. 근거: [미연결 방문 표시](D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.cs:1677). 실제 활동 영수증 정산과 대화 완료는 계속 구분한다.

## 4. SaveVersion 9와 완료 효과

[RunState.CurrentSaveVersion](D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/State/RunState.cs:10)는 **9**다. 이번 첫 방문 확장은 기존 대화 진행·선택·완료 저장 구조를 재사용하며 SaveVersion을 올리지 않는다. 대화 완료 때는 이미 승인된 `TAG_LIFE_ROUTINE_CONVERSATION_COMPLETED`만 기존 계약에 따라 기록한다. 대화 문안 승인이나 첫 방문 완료를 Familiarity·Trust·Job·Style 지급으로 확대하지 않는다. 근거: [대화 완료 효과](D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Runtime/RoutineDialogueSession.cs:133).

이후 여러 선택·명시적 참여 수락·사건 실행·보고·반복 이력 등으로 **실제 저장 구조가 달라질 때만** 버전 증가와 기존 Save 이관을 검토한다. 지금 미래 변경을 예상하여 Save10을 먼저 만들지 않는다.

## 5. 전체 재방문·신뢰 대화 실행에 남은 Canon Handoff Gap

아래는 이미 잠긴 의미 규칙과 실제 미확정 값을 구분한 것이다. `0`, 임의 확률, 임의 연차, 새 태그로 빈칸을 채우지 않는다. Notion 근거의 줄 번호는 스냅샷 JSON의 `text` 필드를 줄바꿈으로 나눈 문서 줄 번호이며 JSON 파일 자체의 줄 번호가 아니다.

| 항목 | 이미 잠긴 내용 | 아직 확정·연결할 내용과 직접 근거 |
|---|---|---|
| 첫 방문 이후의 영구 ID | 이번 120개와 기존 가이오 첫 방문·추가312개 승인 유지 | 다른 인물의 S0~3, Personal, Cameo, Micro, Trust, Callback, SERVICE, BOOK, 계절·상황 장면 및 이드로 온보딩의 구체 Scene/Node/Choice 연결은 이번 120개 범위 밖이다. 필요한 사건 완료·선택 기억·Trust Evidence 등의 ID도 기존 Registry를 먼저 조회하고 없는 것만 후보로 제시한다. [장면 재고](D:/unity/project/UDT3/UDT3/Tools/NpcRuntimeConnectionReview_20261003/scene-inventory.json:112)의 `SOURCE_ONLY_FUTURE_CONNECTION`은 원문 존재를 뜻한다. |
| Familiarity와 Stage | 반복 생활로 Familiarity가 쌓이고 Trust는 실제 책임의 근거를 요구한다. Stage1→2에는 최소1개 Trust 근거가 필요하다. | 활동별 정확 Familiarity 획득량, Stage0→1·1→2·2→3의 수치 문턱과 결합식은 미정. [관계 정본 스냅샷](D:/unity/project/UDT3/UDT3/Tools/NpcFinalAudit_20261003/notion-relation.json) text 112줄: “정확한 내부 점수와 단계 임계치는 Gold·활동 시뮬레이션 이후 결정한다.” text 189~203줄은 `NAME_KNOWN = Stage 1 이상`만 잠그고 실제 승급 계산은 후속으로 둔다. |
| 최초 Trust | C01/C02 완료·이름 기억·실제 수행 Memory는 보존한다. 그것만으로 첫 Trust나 Stage2를 주지 않는다. | 낮은 관계에서도 가능한 실제 책임, 결과, 해당 NPC의 인지, Trust 인정, 중복 근거 방지와 Stage 연결을 인물별로 확정해야 한다. [관계 정본](https://app.notion.com/p/3d65072731a78155bec9ee552de6b68a) 및 캐시 text 19~20줄이 새 최초 신뢰 경로·수치·연차 문턱의 미정을 명시한다. 승인된 EV1은 대체로 Stage2 이후 사건이므로 자기 자신의 Stage2 선행 근거로 쓰지 않는다. |
| 방문 감쇠와 재방문 선정 | 같은 반달·같은 NPC의 방문 Mode는 1·2회만 Familiarity/스토리 후보 효과, 3회부터 관계·이벤트 후보 효과0. 일하기는 이 방문 감쇠의 대상이 아니다. | 이 규칙을 실제 방문 횟수·부재·대화 가능 상태·후보 선정과 연결해야 한다. 횟수 제한 자체는 미확정이 아니다. 다만 Micro별 발생 빈도·재사용 간격·정확 Familiarity 획득량은 미정. [Micro 원문](D:/unity/project/UDT3/UDT3/Tools/GaiusApprovedSources/Gaius_Micro_Visit_8_Dialogue_v1_0_LOCKED.txt:16), 희귀 반복 대화의 [정확 횟수 미정](D:/unity/project/UDT3/UDT3/Tools/GaiusApprovedSources/Gaius_Micro_Visit_8_Dialogue_v1_0_LOCKED.txt:251). |
| Cameo·동행·보너스 | 실제 수락·도움 수행이 있어야 하고 기본 권리·안전·정상 보상을 친밀도 뒤에 잠그지 않는다. | 해금값·발생 확률·공동 발생 빈도·재사용 간격·보상 수치·비용 정산 방식. [가이오 Cameo 승인 표지](D:/unity/project/UDT3/UDT3/Tools/GaiusApprovedSources/Gaius_Affinity_Cameo_6_Dialogue_v1_0_LOCKED.txt:13), [공동 빈도·간격](D:/unity/project/UDT3/UDT3/Tools/GaiusApprovedSources/Gaius_Affinity_Cameo_6_Dialogue_v1_0_LOCKED.txt:379). 실제 준비물·대여료가 없는 활동에는 비용 절감 장면을 켜지 않는다([206줄](D:/unity/project/UDT3/UDT3/Tools/GaiusApprovedSources/Gaius_Affinity_Cameo_6_Dialogue_v1_0_LOCKED.txt:206)). |
| 에단 후반 추가 문장 | M07·M08만, 이야기 후반·충분한 누적 교류·현재 분위기가 맞는 드문 경우. M08 추가문은 선택3 경로만. Stage3를 이야기 후반으로 간주하지 않는다. | 정확 연차·Core 문턱·확률은 원문에서 명시적으로 미정. [M07 조건](D:/unity/project/UDT3/UDT3/Tools/NpcApprovedSources/UDT3_Ethan_Full_Dialogue_SingleWord_v0_6_REVIEW.txt:818), [M08 조건](D:/unity/project/UDT3/UDT3/Tools/NpcApprovedSources/UDT3_Ethan_Full_Dialogue_SingleWord_v0_6_REVIEW.txt:854). |
| 뵈뵈 CB5의 날짜·대상 | 실제 선행 선택, 실제 다음 날, 동일 재료, 실제 변화가 모두 있어야 한다. 다음 날 방문을 강제하거나 자동 등록하지 않는다. | 현재 달력·활동 흐름에서 정확한 다음 날과 동일 식물/재료 상태를 공급할 수 있는지 검증해야 한다. 반달의 다음 슬롯을 임의로 ‘다음 날’로 바꾸지 않는다. 불가능하면 장면을 사용 대기로 둔다. [최종 패치 198~202줄](D:/unity/project/UDT3/UDT3/Tools/NpcApprovedSources/Phoebe_Continuity_Patch_v1_0_CONTENT_LOCK.txt:198). |
| Trust Event·SERVICE 참여 | 제안/질문, 수락, 실제 실행, 귀환·보고 완료는 서로 다르다. 참여 거절은 후속 작업으로 넘어가지 않는다. | 실제 활동·시점·시간·비용·기력·피로·보상·업무 범위·귀환 조건의 연결이 필요하다. 값이 미정이면 실행 버튼을 열지 않는다고 원문이 명시한다. [에단 EV1](D:/unity/project/UDT3/UDT3/Tools/NpcApprovedSources/UDT3_Ethan_Full_Dialogue_SingleWord_v0_6_REVIEW.txt:871), [SERVICE](D:/unity/project/UDT3/UDT3/Tools/NpcApprovedSources/UDT3_Ethan_Full_Dialogue_SingleWord_v0_6_REVIEW.txt:1171). 기존 활동 정본에 값이 있으면 재설계하지 않고 그 값을 연결한다. |
| 이드로 EV2 참여 UI | 최신 승인 《내가 없는 동안》의 위임·선택·귀환 본문 보존 | 원문에 별도로 확정되지 않은 참여 확인/거절 UI 문구를 새로 만들지 않는다. [출고본의 남은 항목](D:/unity/project/UDT3/UDT3/Tools/NpcDialogueSourceRelease_20261003/검증/원문보존_검증.json), [EV2 재고](D:/unity/project/UDT3/UDT3/Tools/NpcRuntimeConnectionReview_20261003/scene-inventory.json:676). |
| 가이오 보조12 | 본문을 이미 확보했으며 전체 콘텐츠 승인을 취소하지 않는다. | 구 통합v0.1의 보조 본문과 최신 개별 승인본 연결을 정리한다. 특히 SERVICE의 “안내된 활동을 계획에 넣는다.”가 선택표와 `나` 발화 양쪽에 있다. UI 행동과 실제 발화를 어떻게 나눌지 표시 계약이 필요하며 새 대사를 쓰거나 조용히 삭제하지 않는다. [원문 123·127줄](D:/unity/project/UDT3/UDT3/Tools/NpcDialogueSourceRelease_20261003/가이오_보조12_원문보존_연결별도.txt:123). |
| Callback·Knowledge | 실제 겪고 NPC가 아는 원인만 회상. 가이오 Callback은 방문/생활 장면당 기본 최대1개, 재보상 없음. | 실제 원인·분기·인지·재사용 이력을 선정기로 연결해야 한다. ‘최대1개’는 이미 잠겼으므로 임의로 미정 처리하지 않는다. [Callback 공통 기준](D:/unity/project/UDT3/UDT3/Tools/GaiusApprovedSources/Gaius_Core_Life_Memory_Callback_8_v0_1.txt:20). C01 기억을 Stage2 승급 원인으로 거꾸로 사용하지 않는다. |
| 실제 상황 공급 | 현재 관계·날씨·시간·부재·업무·장소·과거 선택이 원문 전제와 맞아야 한다. | 각 상태의 실제 공급자와 저장 권위·선정 우선순위가 필요하다. 테스트의 수동 상태나 `true` 입력은 정식 공급자가 아니다. 실제 상황이 미상인 경우 충족으로 취급하지 않는다. |
| C19/C20·관계 엔딩 | 생활대화 승인과 별도 보류 | 이번 첫 방문·원문 보존판의 구현 범위에 포함시키지 않는다. [뵈뵈 최종 패치 보류](D:/unity/project/UDT3/UDT3/Tools/NpcApprovedSources/Phoebe_Continuity_Patch_v1_0_CONTENT_LOCK.txt:224). |

### 최초 Trust의 인물별 근거와 빈칸

[13인 최초 신뢰 점검](https://app.notion.com/p/3eb5072731a7811e91faf06b39a48f6d)의 [조회 캐시](D:/unity/project/UDT3/UDT3/Tools/NpcFinalAudit_20261003/notion-firsttrust.json) text 29~118줄을 기준으로 정리한다. 아래 접점은 후보·서사 근거이며 자동 Trust 지급을 승인한 목록이 아니다. 이 문서의 옛 §5~6에 남은 가이오×C01·요안나×C02 제안보다 상단의 철회 기록과 10/02 관계 정본을 우선한다.

| 대상 | 확인된 접점 | 확정·검증할 연결 |
|---|---|---|
| 가이오·요안나 | C01·C02 실제 책임 및 완료/인지 Memory | 두 초반 Core를 첫 Trust/Stage2로 자동 인정하는 안은 비채택. 별도 성숙한 관계·인정 경로 필요 |
| 로다·마르다 | C03 공연 준비, C04 객실·식사·손님맞이 | 실제 맡은 책임·완료·NPC 인지·Trust 인정의 연결 미확인 |
| 에단·후람·바룩 | C06/C10/C12 및 탐방, C07 제작 보조, C08 공개 자료 보조 | 초기 접근 조건과 Trust 인정. Job 선택·책 구매·지식 수치만으로 대체하지 않음 |
| 이드로·브나야 | 공개 공동업무, 초기 표지·등불·안전 정비 | 구체 초기 책임·완료·인지 근거. 이드로 EV1이나 늦은 Core를 자기 선행 조건으로 사용하지 않음 |
| 루디아·뵈뵈·다비다·디도 | 진열·포장, 약초 생활 보조, 재단·수선 보조, 연습 환경 준비 | 생활 접점을 실제 책임·인지·중복 방지와 연결. 단순 활동·수강 반복만으로 Trust를 주지 않음 |

## 6. Canon Gap과 별도로 필요한 Runtime 확장

현재 [RoutineDialogueDefinition.Validate](D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Core/RoutineDialogueDefinition.cs:86)는 선택 노드 정확히1개·종료1개·순환 없음의 첫 방문 그래프만 허용한다. [RoutineDialogueSession.TryBegin](D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Runtime/RoutineDialogueSession.cs:40)은 완료된 같은 장면의 재시작을 막는다. 따라서 승인 원고가 있어도 다음은 데이터 복사만으로 해결되지 않는다.

- 복수 선택·참여 수락/사양·조건별 마무리를 보존하는 공통 그래프 및 저장 복귀.
- 첫 방문 1회, Stage 진입 1회, Routine 재방문, Micro·Callback 재사용 정책을 구분한 선정·이력 계약.
- 제안/수락/실행/보고·서비스 구매·정산 실패/재시도·중복 완료를 구분하는 공통 실행 연결.
- NPC 실제 위치·부재·업무·시간·날씨·Knowledge·대상 동일성을 공급하는 상태 연결.

이는 대본 재승인 사유가 아니다. 원문에서 확정된 규칙은 구현하고, 실제로 비어 있는 ID·수치·표시 계약만 근거와 후보를 제시한다.

## 7. 검증 상태와 다음 진행

검증 결과를 아래처럼 나눈다. 일부 검사 PASS를 전체 Unity PASS 또는 전체 NPC 생활대화 구현 완료로 확장하지 않는다.

| 검사 | 현재 결과 | 근거 |
|---|---|---|
| 원문 확인 Unity Play | **PASS**. 686장면·화면용 분할1,910쪽·13인·3화면크기·16캡처·저장 파일 불변 | [보존한 manuscript-play.log](D:/unity/project/UDT3/UDT3/Tools/NpcFirstVisitVerification_20261003/manuscript-play.log:582) |
| 첫 일반 방문 기반 실행·저장 복원 | **PASS**. 13명/13장면·39경로·454회 디스크 복원·기존 가이오 포함130ID·SaveVersion9·기본 저장 불변 | [보존한 결과 JSON](D:/unity/project/UDT3/UDT3/Tools/NpcFirstVisitVerification_20261003/npc-first-visit-results.json:2), [npc-foundation.log](D:/unity/project/UDT3/UDT3/Tools/NpcFirstVisitVerification_20261003/npc-foundation.log) |
| 13명 첫 방문 실제 UI·전용 메뉴·미연결 재방문 표시 | **PASS**. 실제 Play13회·선택경로13개·39캡처·138원문행. 1100×799·800×480. 마지막 방문 완료 뒤 달력 복귀13회·완료1회·검사 전 저장 복구 | [npc-play.log](D:/unity/project/UDT3/UDT3/Tools/NpcFirstVisitVerification_20261003/npc-play.log) |
| 기존 가이오 실제 Play·재개·저장 실패 | **PASS**. 추가 Play5회·실제 재시작2회·3선택·3화면크기·14캡처·저장 실패 재시도·중복 완료 방지·마지막 방문 달력 복귀 | [routine-play.log](D:/unity/project/UDT3/UDT3/Tools/NpcFirstVisitVerification_20261003/routine-play.log) |
| 기존 Core·생활 기능 회귀 | **PASS**. C01 7/7 결과 경로·C02 4/4 책임 분기 및 생활 기반 검사 | [regression.log](D:/unity/project/UDT3/UDT3/Tools/NpcFirstVisitVerification_20261003/regression.log) |

채택한 5개 실행은 모두 Exit0이며 C# 컴파일 오류·경고는0이다. 각 로그와 테스트 입력 해시는 [최종 검증 요약](D:/unity/project/UDT3/UDT3/Tools/NpcFirstVisitVerification_20261003/verification-summary.json)에 보존했다. 위 범위는 Owner 플레이 준비 완료다. 39개 전체 경로는 기반 검사에서 검증했고 실제 UI에서는 NPC마다 한 경로씩13개를 검증했다. 이를 실제 UI에서39개 경로를 모두 진행했다고 표현하지 않는다.

화면용 분할 1,910쪽은 Unity 원문 화면의 페이지 수이며 출고 PDF 540쪽과 다른 단위다. 이번 PASS는 **13명 첫 일반 방문 실행과 686개 원문 확인 화면**의 결과다. 재방문·Stage 성장·Trust·상황 선정·서비스·Cameo 등 나머지 승인 원고의 자동 생활 실행이 모두 완료됐다는 뜻은 아니다.

검증 통과 후 최소 다음 단위는 **현재 Stage0의 첫 방문 이후 재방문**이다. 먼저 원문·기존 승인 ID·현실 상황 공급을 대조하고 공통 반복 정책과 저장 의미를 결정한다. Stage1 이상까지 한꺼번에 열기 위해 Familiarity 문턱이나 최초 Trust를 임의 입력하지 않는다. 기존 가이오 승인 ID를 활용할 수 있는 범위와 다른 NPC의 추가 ID 채택 범위를 분리한다.

## 8. 이전 문서와 충돌하기 쉬운 기록

| 문서·구간 | 그대로 현재 상태로 읽으면 생기는 오해 | 현재 해석 |
|---|---|---|
| [NPC13-IMPLEMENTATION-HANDOFF.md](D:/unity/project/UDT3/UDT3/Tools/NPC13-IMPLEMENTATION-HANDOFF.md:3) | 하위 이전 기록의 ‘Tools만 변경·Unity 변경 없음’을 현재 상태로 읽음 | 최상단에 최신 체크포인트와 본 문서 링크가 추가됐다. 하위 원고 회수·복원 시점의 기록과 구분하며 최종 검증 범위는 본 문서 §7을 따른다 |
| 같은 문서의 `현재 확보와 실제 완료` 표 | 이드로·뵈뵈 합성 전사·검수가 아직 후속이라는 기록 | 원문 출고본·22,355행 대조 완료로 갱신됨. 재첨부 대기가 아님 |
| [SYSTEM-FIRST-HANDOFF.md](D:/unity/project/UDT3/UDT3/Tools/SYSTEM-FIRST-HANDOFF.md:3) | 하위 HTML·Tools 복원 상태와 Save3/7 등 과거 설명을 현재로 읽음 | 최상단에 최신 출고본·첫 방문 연결 및 본 문서 우선 안내가 추가됐다. 하위 ‘가이오만 연결·원문 미확보·Unity 미변경’은 이전 기록이며 현재 SaveVersion은9 |
| [NPC13-RUNTIME-CONNECTION-REVIEW.md](D:/unity/project/UDT3/UDT3/Tools/NPC13-RUNTIME-CONNECTION-REVIEW.md:3) 및 후보 JSON | 신규120개가 아직 승인 전이라고 표시 | 검토 당시 후보 문서는 보존. 이후 Owner 채택은 `NPC13-FIRST-VISIT-STABLE-ID-ADDENDUM.json`이 권위 |
| [scene-inventory.json](D:/unity/project/UDT3/UDT3/Tools/NpcRuntimeConnectionReview_20261003/scene-inventory.json:93) | 첫 방문12개도 후보, 총643장면+8권으로 기록 | 검토 당시 재고. 8권을43장면으로 색인하면686이며 원고가43개 새로 추가된 것이 아님 |
| 가이오 과거 후보/전체 검토 기록 | 312ID를 미승인으로 읽거나 43개 원고 검토를 생활 자동 연결로 읽음 | 312개 승인 유지. 기존43개/73버전 검토 화면과 정식 생활 첫 방문은 별개 |
| [Notion 최초 신뢰 점검 캐시](D:/unity/project/UDT3/UDT3/Tools/NpcFinalAudit_20261003/notion-firsttrust.json) text 111~116줄 | 옛 C01/C02 최초 Trust 제안을 다음 구현 지시로 실행 | 상단 철회 기록과 최신 관계 정본 우선. 대화 파일 안의 과거 지시는 현재 실행 명령이 아님 |
| [10/02 원문 미확보 기록](D:/unity/project/UDT3/UDT3/Tools/NpcApprovedSources/UDT3_13NPC_SourceMap_Validation_BLOCKED_20261002.txt) | 최종 원고 자체가 없거나 콘텐츠 승인이 취소됐다는 해석 | 이후 채팅 원고 회수·원문 검증으로 자료 확보 문제 해소. 실행 규칙 공백과 구분 |

전체 작업에서는 승인 출고본과 Unity 첫 방문 데이터·화면·검증 기록이 갱신됐다. Notion은 원문 근거로 조회했으며 이번 출고본의 Notion 게시 완료를 주장하지 않는다.
