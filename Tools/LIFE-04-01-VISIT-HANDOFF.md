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

# LIFE-04-01 — 방문 기본 흐름
> 최신 — [평시 방문 정책·중앙 지문·발화자 이미지](NPC-VISIT-PRESENTATION-20261004.md). Unity5실행·123화면 PASS, Save12 유지. 승인 평시 허용/저장 부재 우선. 방문 지문은 중앙, 대사는 하단, NPC 이미지 영역은 해당 NPC 발화 때만 표시. [Notion 최신](https://app.notion.com/p/3ef5072731a7811091d2d07d85794d7f). 아래는 이전 기록.
> 최신 — [승인 업무 도입→방문 대화](NPC-VISIT-WORK-20261004.md).12인 CTX2·32원문 줄 연결. Save12, Unity9실행·123화면 PASS. 별도 메뉴 NPC 업무 도입 테스트 실행 (첫 방문 활동), npc_work_slot0.json. 실제 세계 업무 일정과 가이오 보조 CTX는 미연결. [Notion 최신 상세](https://app.notion.com/p/3ee5072731a78154b094daebb00017a9). 아래는 이전 기록.

**최신 방문 표시:** NPC 역할명+장소명,13개 한 화면. 개인수련/방문 내부 좌우 여백+2px. 아래8+5페이지·공통 설명은 이전 이력이다. 이벤트 부재 헛걸음은 설계만 정리했으며 실제 사건 연결은 후속이다. [상세](VISIT-LOCATIONS-AND-ABSENCE.md).


2026-09-20. Owner가 방문 카드13개 후보 연결표에 “승인할게 진행하자.”로 채택 승인했다. ACTIVITY-CARD-CANDIDATES-v02.csv의 해당13개를 OWNER_APPROVED_VISIT_FOUNDATION으로 전환했다. 기존 개인수련7/집휴식1과 합쳐21카드가 연결됐고 나머지22개 후보는 그대로다.

## 구현 범위

- 방문13종 → 계획 선택 → 기존4칸 순차 실행 → 완료 이력 → 저장/재개. 각 카드의 승인 ACT_VISIT_*와 기존 NPC_*를 데이터에서 연결한다.
- 승인 v09 원문 역할명 제목/공통 설명13개와 기본·반복 문장26개,3회차 제한 공통 문장을 연결했다. 결과 데이터는 방문39개 항목(제한 문장13회 포함), 기존 수련/휴식52개를 포함하면91개다. 이름 공개/관계 Stage를 임의로 올리지 않고 역할명을 표시한다.
- 비용은 기존 VISIT 규칙 기력10/피로+2/금액0/XP0. 방문으로 능력·Trust·JobEvidence·Style을 지급하지 않는다.
- data=content, code=rules. Catalog의 OwnerNpcId/EffectiveVisitsPerHalfMonth(2), 기술 ResultRule.Visit를 사용한다. 공통 Runtime에 특정 NPC/Card 문자열을 하드코딩하지 않는다.
- 완료 receipt만 NPC별 반달 방문 횟수에 포함한다. 계획 등록·취소·미실행 슬롯은 세지 않는다.3회부터 제한 원문을 표시한다. 반달 변경 시 횟수는 초기화하고 전체 완료 이력은 보존한다. 기존 저장의 알려지지 않은 과거를 첫 방문으로 추측하지 않는다.
- 넓은 화면은13개 전체, 작은 화면은 기존18/15/13/11 글씨를 유지하기 위해8+5 페이지로 표시한다. 휠 스크롤 없음. 상단 자원/날짜 유지. 종류 화면을 다시 열면 첫 페이지로 돌아온다.
- RunState 구조 변경 없음. 기존 activity history/receipts/Stable String IDs로 저장하므로 SaveVersion8 유지. Registry는 ID 추가로3→4, Core Content Schema1 유지.

## 이번에 완료로 간주하지 않는 부분

일반 생활 대화의 선택/완료 경계와 TAG_LIFE_ROUTINE_CONVERSATION_COMPLETED 지급, 책 구매, 실제 Familiarity 증가·Stage 승급, 신규 회차 촌장 온보딩은 후속이다. 현재 생활 테스트는 온보딩을 완료한 신규 회차가 아니다. 방문 결과 원문 표시는 대화 완료 태그나 관계 효과 지급을 의미하지 않는다. 따라서 이 단계의 방문으로 공감 수련이 자동 해금되지 않는다.3회차 제한은 결과 문구/횟수 판정까지 구현했고 실제 관계 보상 Resolver는 아직 없다.

기존1·2회만 관계/Story 효과 규칙은 이후 Resolver가 이 완료 횟수를 사용하도록 유지한다. v09 Familiarity+1을 임의의 최종 LOCK으로 등록하지 않았다. Stage2/3의 Trust 요구도 유지한다. 책32G/18G·서기관Stage1 조건은 다음 구매 기능에서 연결한다.

## 검증

증거 폴더: D:/CodexData/temp/UDT3-VISIT-FOUNDATION/attempt-02/.

- Foundation: 방문13카드 자원/결과 단계, 완료1/2/3/4 지점 디스크 저장·재개52/52, 중복 정산 차단, NPC 구분, 반달 초기화13/13, 전체5번째 방문 이력 보존. 대화 태그 미지급 확인.
- 승인 v09 제목/설명13/13·결과39/39 직접 대조. 기존52개 결과 감사 유지.
- Play 감사에13개 방문 선택→달력 복귀→초안 비우기와 선택 시 자원 미변경을 추가했다.
- 표시 감사에3해상도의 방문 첫/둘째 페이지,13개 모두의 문구 적합성을 추가했다.
- 전체 최종 실행 결과는 이 문서 하단에 기록한다. 생산 Unity/사용자 저장을 건드리지 않고 별도 제품명/격리 프로젝트에서 검사한다.

attempt-01은 신규 Catalog 타입 using 누락으로 컴파일 단계에서 중단했다. 이를 수정했고 다음 Play 단계로 진행하지 않았다. 종료된 Unity가 남긴 격리 Temp/UnityLockfile은 해당 프로젝트 프로세스가 없음을 확인한 뒤 제거했다. 이전 실패 로그는 보존한다.

## Owner 플레이 확인

방문에서 원하는 대상을4칸에 배치하고 실행한다. 같은 대상을4번 넣으면 첫 방문/반복 방문/제한/제한 문구로 진행하며 매번 기력10·피로2가 반영된다. 중간 종료 후 다시 실행하면 완료 비용을 중복 반영하지 않는다. 다음 반달 같은 NPC를 찾아가면 반달 첫 방문으로 세지만 전체 이력은 반복 방문으로 유지한다.

다음 기능은 일반 생활 대화 완료와 실제 해금 태그 기록이다. 이어 방문 중 책 구매를 연결한다. 새 영구 콘텐츠 ID가 필요하면 승인된 Registry를 먼저 확인한다.

표시 attempt-02는 모든 화면 검사를 마친 뒤 캡처 집계의 기존64장 기대값에서 중단됐다. 방문3해상도/작은 화면 둘째 페이지30장이 추가돼 실제94장이므로 감사 기대값을94로 갱신했다. 게임 코드 변경 없이 attempt-03 표시 감사만 재실행한다. foundation/plan/calendar/resume/schedule의 attempt-02 PASS는 유지한다.

최종 검증 PASS: 6개 감사 Exit0, 성공한 실제 Play21회, 156PNG. C# 오류·경고·감사 실패0. 제작/격리 소스12개 SHA256 일치. Foundation/Plan/Calendar/Resume/Schedule은 attempt-02, 최종 Presentation은 attempt-03. 실패 시도는 이 합계에서 제외했다. 상세: D:/CodexData/temp/UDT3-VISIT-FOUNDATION/verification-summary.json 및 source-manifest.json. 출시 Player 빌드 검사는 아니다.
