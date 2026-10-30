# 최신 업데이트 — 2026-10-04 생활 통합·전투 정본 검수 / Save14
Owner의 1–5단계 구현·검수 위임 범위에서 승인 기능을 연결하고 자동 검사했다. 가이오 Stage1 Micro03/04/06 3편·22문장, 배우기12종·24결과, 시장/도서관의 책2권 구입과 수련 해금, 안전영역·가로 화면·중단/복귀 입력을 반영했다. 실제 구매 영수증 저장 구조가 추가되어 Save14이며 이전 저장은 빈 거래 목록으로 이관한다.
최종 Unity4실행·110화면·통합11검증 단위 PASS. 재실행10회·저장 실패 재시도8회. 기존13NPC·C01/C02·생활 회귀, 구매17복원·배우기24복원·Micro139복원 통과. C#오류/경고0, 제작/격리검사835파일 해시 일치. 초벌 실패와 수정 근거는 별도 보존. 상세: Tools/LifeCompletion_20261004/IMPLEMENTATION-REPORT.md 및 verification-summary.json.
Owner 메뉴: UDT3 → Play Tests → 방문 책 구입·수련 해금 테스트 (별도 저장·240G), 가이오 Stage1 짧은 방문 테스트 실행 (별도 상황 설정). 첫 메뉴는 활동 시작→시장 대화→책 구매, 두 번째는 두 번째 마구간 방문의 상황5개가 준비된 별도 테스트. 기존 저장을 초기화하지 않는다.
관계 자연승급·첫 Trust·실제 세계 상황·촌장 희귀 수업은 CURRENT 계약이 미정이므로 남아 있다. 원문686개가 실행686장면이라는 뜻이 아니다. 물리 모바일 기기/빌드 미검증. Core 책임·MBTI와 증거/후속 연결 HOLD.
전투: Notion전용4+연관52페이지·첨부66메시지 분석 완료. Tools/CombatAudit_20261004/COMBAT-CANON-AUDIT.md. 8장/7턴/3축·최신8직업 확인, 카드 획득/저장/조우/보상 계약은 별도. 전투 Runtime 구현 없음. 다음 독립 단위 후보는 확정된 전투 계산 Unity 시험이다.
Notion 최신: https://www.notion.so/3ef5072731a78159966fe9aa69599c61
전투 분석: https://www.notion.so/3ef5072731a7814f8c10de942cb76f30
승인 전문과 검증을 상위에 연결하고 이전13번 보고는 HISTORICAL 하위로 이동했다.

---
이하 이전 체크포인트를 당시 상태 그대로 보존한다.

# 최신 업데이트 — 2026-10-04 글자 표시·가이오 첫 선택 기억 / Save13
후속 UI 수정: 중앙 나레이션 영역의 텍스트를 MiddleLeft로 변경(일반 생활 대화·사전 연출·반복 인사). 왼쪽→오른쪽 표시, 패널 위치/속도/입력/Save13 유지. 별도 Unity 컴파일 및 Stage1 Entry 3분기·36복원 PASS. Tools/NarrationAlignment_20261004/IMPLEMENTATION-REPORT.md 참조.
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

# 13 NPC 생활 대화 전체 구현 인수인계
> 최신 — [평시 방문 정책·중앙 지문·발화자 이미지](NPC-VISIT-PRESENTATION-20261004.md). Unity5실행·123화면 PASS, Save12 유지. 승인 평시 허용/저장 부재 우선. 방문 지문은 중앙, 대사는 하단, NPC 이미지 영역은 해당 NPC 발화 때만 표시. [Notion 최신](https://app.notion.com/p/3ef5072731a7811091d2d07d85794d7f). 아래는 이전 기록.
> 최신 — [승인 업무 도입→방문 대화](NPC-VISIT-WORK-20261004.md).12인 CTX2·32원문 줄 연결. Save12, Unity9실행·123화면 PASS. 별도 메뉴 NPC 업무 도입 테스트 실행 (첫 방문 활동), npc_work_slot0.json. 실제 세계 업무 일정과 가이오 보조 CTX는 미연결. [Notion 최신 상세](https://app.notion.com/p/3ee5072731a78154b094daebb00017a9). 아래는 이전 기록.
> 최신 — [헛걸음 정산·저장·대화 기회 보존](NPC-VISIT-ABSENCE-20261004.md). Owner 일반 방문 동일 비용 확정 반영. Save11, Unity7실행·91화면 PASS. 전용 메뉴 `방문 헛걸음 테스트 실행 (첫 활동 부재)`, 별도 npc_absence_slot0.json. 실제 부재 사건 일정과 CTX2 업무는 미연결. [Notion 최신 상세](https://app.notion.com/p/3ee5072731a7811c84a9f65ae944fe63). 아래는 이전 기록.
> 최신 2026-10-04 — [저장 사실 기반 방문 판정·마무리 안내](NPC13-WORLD-FACTS-20261004.md). Unity5실행·117화면 PASS, 13인4방문52영수증/52복원, Save10. 세 번째 이후 안내 수정. 실제 날짜·방문 시도·완료 대화·관계 조회 연결. 날씨/업무/출석 실제 생성은 미연결이며 Unknown 유지. [Notion 최신 상세](https://app.notion.com/p/3ee5072731a781b49f9ff3e6ced18661). 기존 자동 테스트 메뉴/저장으로 이어하기. 아래는 이전 기록.

> 최신 — [Stage0 자동 선정 구현·검증](NPC13-AUTOMATIC-SELECTION-20261003.md): Unity7검사 PASS, 실제98화면, Save10. `UDT3 → Play Tests → 13 NPC 대화 자동 선정 테스트 실행`. 명시적 테스트 상황 공급이며 실제 세계 날씨/업무/출석 공급은 후속이다. [Notion 최신 제작 정본](https://app.notion.com/p/3ee5072731a7811c8271d93320167e6f)에15원본 전문44페이지와 전체 검증을 게시·재조회했다. 앞으로 모든 작업은 [Notion 기록 규칙](NOTION-DOCUMENTATION-WORKFLOW.md)을 따른다. 아래는 이전 체크포인트.

> 최신 통합 작업 — 2026-10-03: Owner의 전체 구현·검증 위임에 따라 13명 Stage0 일반 재방문52장면과 두 번째 방문 Micro21장면을 연결했다. **Unity 7개 검사 실행 PASS**, 신규 전용 메뉴 `UDT3 → Play Tests → 13 NPC Stage0 통합 테스트 실행`에서 최종 플레이 가능. [최신 구현·검증·플레이 안내](NPC13-STAGE0-IMPLEMENTATION-20261003.md)를 우선한다. 새 실행 ID518개는 위임에 따른 채택이며 개별 명칭 직접 승인으로 기록하지 않는다. Save10 유지. 아래 가이오 단독 범위·미연결 설명은 이전 체크포인트다.

> 후속 Micro 작업 — 2026-10-03: Owner가 Stage0 플레이 정상 동작을 확인했다. 같은 반달 두 번째 마구간 방문용 Stage0 Micro 2장면을 기존 별도 테스트에 연결했다. [최신 구현·검증 보고](GAIUS-MICRO-IMPLEMENTATION-20261003.md)를 우선한다. Save10 유지, 신규 영구 ID 없음.

> 최신 후속 작업 — 2026-10-03: Owner의 상황 선택 테스트 승인과 개발·검증 위임에 따라 가이오 Stage0 재방문 4장면을 별도 Unity 생활 테스트에 연결했다. 회차별 선택·상황 저장으로 SaveVersion은 10이다. [현재 구현 및 검증 보고](GAIUS-STAGE0-IMPLEMENTATION-20261003.md)를 우선한다. 아래 Save9와 재방문 미연결 설명은 이전 체크포인트 기록이다.

## 최신 체크포인트 — 2026-10-03 첫 일반 방문 13명 연결

현재 작업 상태는 [2026-10-03 구현 인수인계](NPC13-IMPLEMENTATION-HANDOFF-20261003.md)를 따른다. 아래는 원고 회수 과정의 이전 기록이다. 원문 보존 출고본 686장면·540쪽과 Unity 읽기 화면을 만들었고, Owner의 **“120개 ID 채택 승인”**에 따라 나머지 12명 첫 일반 방문을 기존 가이오와 같은 공통 실행기에 연결했다. SaveVersion은 9다.

원문 화면 686장면 및 첫 방문 39경로·454개 저장 지점 재개 검사가 통과했다. 실제 13명 화면·달력 복귀, 가이오 저장 실패/재개, 기존 생활·C01/C02 회귀까지 최종 5개 검사 실행이 통과했다. [검증 증거](NpcFirstVisitVerification_20261003/verification-summary.json). 첫 일반 방문 전용 Unity 메뉴에서 Owner 플레이가 가능하다. 재방문·관계 성장·최초 Trust 등 미확정 운영 조건은 전체 연결 완료로 표시하지 않는다. 원문 미확보 상태와 아래 ‘Unity 변경 없음’은 과거 체크포인트에 한정된다.

2026-10-02. Owner: **“13npc의 생활 대화를 전부 승인하고 확정할테니, 전체 작업을 진행해줘.”**

현행 13 NPC 생활 대화 콘텐츠와 전체 구현 작업의 승인을 기록한다. 같은 대사를 다시 승인받지 않는다. 아직 작성되지 않은 문장·수치, 등록되지 않은 영구 ID를 이 문장으로 임의 확정하지 않는다. 이전 가이오 Stage0 단독 제안보다 이번 전체 범위가 우선한다.

## 2026-10-03 현재 — Downloads.zip 대조 및 생활대화 읽기용 전문 복원

Owner의 복원 요청에 따라 인물별13개 TXT, 통합TXT, 검색 가능한 HTML, 행별 출처와 원본 사본을 작성했다. [복원 결과](NPC13-MANUSCRIPT-RESTORATION-RESULTS.md). 출력: `NpcLifeDialogueRestored_20261003/`, 전체ZIP: `UDT3_13NPC_생활대화_복원본_20261003.zip`.

이드로56원고 단위·뵈뵈53장면·기존10인534장면을 수록했고 가이오 승인8원본은 조건/변형 포함 전체 보존했다. 22,355행 출처 재대조·주요 패치/유지 분기 검사 PASS. 가이오 보조12는 원문 자체를 별도 부록에 보존했으며, 최신판 연결 및 SERVICE의 UI명령형 발화 충돌이 남는다. 원고 복원과 실제 게임 연결을 구분한다. Unity/Save9/Notion 변경 없음.

## 이전 체크포인트 — 이드로·뵈뵈 원문 위치 및 승인 근거 확보

새 첨부 대화기록871쪽에서 이드로 최신 패치와 “기존 유지”의 바탕 원문, 뵈뵈 최신53장면의 합성 근거를 확인했다. **두 명의 전체 파일 재첨부를 기다리던 상태는 해소됐다.** [전체 점검](NPC13-CHAT-RECOVERY-20261003.md), [이드로 장면별 근거](NPC13-IDRO-CHAT-SOURCE-MAP.md), [뵈뵈 장면별 근거](NPC13-PHOEBE-CHAT-SOURCE-MAP.md). 원본 PDF와871페이지 추출을 `NpcApprovedSources`에 보존하고 해시를 확인했다.

다음은 원문 전사·부분 패치 합성·통합 색인·분기 검수다. 이미 작성된10인534장면 색인은 유지하며, 이번 소스맵만으로13인 Unity 구현이나 전체 원문 전사 검증 완료를 보고하지 않는다. 미등록 Stable ID와 실행 조건은 별도이며 Save9/Unity/Notion 변경은 없다. p.602 전체 승인, p.631 후속 적용 승인을 확인했고 C01/C02 완료로 첫Trust/Stage2를 여는 안은 계속 비채택이다.

## 이전 수입 이력 — 에단 원문 확보 (아래 미확보 판단은 10/03 회수로 갱신)

**후속 첨부8개 대조:** [추가 패치 검토](NPC13-ADDITIONAL-PATCH-REVIEW.md). 뵈뵈 네 장면의 APPLIED/CONTENT_LOCK 원본TXT를 확보했고 승인 표지 외 본문 바이트는 동일하다. 루디아 첫 방문 승인TXT는 현행v0.5와 일치한다. 이드로 Final Voice Audit는 대사 전문이 아니며, 이드로·뵈뵈 나머지 전문 미확보 상태는 유지한다.

Owner가 제공한 `Downloads/새 폴더 (10)`의 7개 파일을 원문 그대로 `NpcApprovedSources`에 보존했다. 에단v0.6 TXT·PDF와 통합v0.5 PDF 세 파일은 승인 대장의 SHA-256과 모두 일치한다. `Import-EthanApprovedManuscript.py`로 에단53장면/27선택 묶음/74항목을 원문 줄 번호와 함께 수입했다. ETHAN-S1B-Q01의 3번 문구도 승인값과 일치한다.

현행10인 원문 색인은 **534장면/274선택 묶음**이다. 기존v0.5 에단53개를 v0.6으로 교체했으며 이중 집계하지 않았다. 원본 수입 검사만 PASS이고 Unity 그래프·생활 연결·저장 재생 완료는 아니다. `ethan-v06-import-validation.json`, `attachment-20261002-manifest.json`, `ten-npc-current-source-index.json` 참조.

이번 자료의 v0.4 Findings/Analysis는 이전 검수 근거다. 현행v0.5/v0.6을 과거 문구로 덮어쓰거나 수정 제안을 자동 재적용하지 않는다. 최초 Trust 점검 TXT도 REVIEW이며 최신 Notion의 C01/C02 최초 Trust 비채택 기록을 뒤집는 승인으로 해석하지 않는다.

이 첨부 직후 추가로 필요했던 전체 원문은 **이드로·뵈뵈 두 명**이었다. 이 상태는 위10/03 대화기록 회수로 갱신했다. 에단 별도 선택지TXT는 독립 대조용으로 추가할 수 있으나 전문TXT에 실제74항목이 있어 원문 수입을 막지 않는다. 제작 코드·Save9·Notion은 이 수입으로 변경하지 않았다.

## 현재 확보와 실제 완료

| 대상 | 현행 기준 | 이번 확인 결과 |
|---|---|---|
| 가이오 | 승인 TXT 8개 + 현재 승인 대장 | 기존 43개/73버전 검토 구현 유지. 실제 생활은 기존 첫 방문 연결 |
| 루디아·브나야·바룩·요안나·마르다·후람·다비다·디도·로다 | 통합 v0.5의 비에단 9인 | 원본 PDF SHA 일치. 481개 장면·247개 선택 묶음 추출 및 원본 페이지 연결 완료 |
| 에단 | 개별 SingleWord v0.6, 53개 장면 | 최신 TXT/PDF 확보·승인해시 일치. 53장면/27선택 묶음/74항목 수입 완료. 구v0.5 제외 |
| 이드로 | 최종 v2.0, 9/29 사용자 편집 및 후속 Patch | 10/03 PDF에서 최신 패치와 생략 구간의 바탕 원문·승인 확보. 장면별 소스맵 완료; 합성 전사·검수 후속 |
| 뵈뵈 | Herbal Life 최종 v2.0 + Continuity Patch | 10/03 PDF49장면+기존 최종TXT4장면으로53장면 회수 근거 확보. 장면별 소스맵 완료; 전사·검수 후속 |

9인 원본: `NpcApprovedSources/UDT3_Remaining_10_NPC_Dialogue_v0_5_REVIEW_FULL.pdf`.
SHA-256: `d35c4a042dc4afb2d4edb8aad3f11bceb433b8d9446c71e69caca6bc6bf2657e`.

`Import-NpcApprovedManuscripts.py`는 원본 해시가 다르면 수입을 거절한다. 393쪽 원문 추출·좌표와 원고 순서를 보존하고, 장면과 선택 묶음을 원래 페이지에 연결한다. PDF 내부 객체 순서가 화면 순서와 다른 마르다 176쪽은 실제 페이지를 보고 좌표순 정렬로 해결했다. 대본 자체를 수정한 것이 아니다.

`v05-nine-npc-source-index.json`은 **제작용 원문 색인**이다. 제작 메모와 사용 조건까지 보존하며 아직 플레이용 그래프가 아니다. `sourceSceneLabel`과 선택 묶음 표기는 원고 식별자이고 `runtimeSceneId=null`이다. 미승인 영구 ID를 등록하지 않았다.

검사: 원본 전체 534장면/274선택 묶음 수록량·중복 없음, 현행9인 481/247, 구 에단53개 제외, 모든 추출 행의 원본 좌표 연결 PASS. `NpcApprovedSources/v05-import-validation.json` 참조. 선택 경로 재생·Unity Play·경제 검증 PASS를 뜻하지 않는다.

## 이전 원문 요청 목록 — 10/03 PDF 회수로 2·3번 재첨부 대기 해소

1. **에단 확보 완료:** 전문TXT에 선택74항목이 포함되어 있다. 별도 선택지TXT 미확보는 원문 수입의 장애가 아니다.
2. **이드로:** 최신 승인 전체 TXT 또는 기존 바탕 원문과 승인 패치 전체. 특히 `Idro_Onboarding_Stage0_Patch_v1_0_CONTENT_LOCK.txt`, `Idro_Stage1_Voice_Prop_Patch_v1_0_CONTENT_LOCK.txt`, `Idro_Stage2_Voice_Prop_Patch_v1_0_CONTENT_LOCK.txt` 및 Stage3·Personal·Cameo·Micro·Trust·Callback·보조 대화의 최종 수정문. Notion 요약의 ‘기존 유지’와 생략 구간을 새 대사로 채우지 않는다.
3. **뵈뵈:** Herbal Life 최신 전체 TXT와 최종 보조 패치. `Phoebe_Auxiliary_Final_Patch_v1_0_CONTENT_LOCK.txt`를 포함한다. `Phoebe_Continuity_Patch_v1_0_APPLIED.txt`는 네 장면 패치이며 전체 대본의 대체물이 아니다. 그 네 장면은 Notion에서도 전문 확인이 가능하다.
4. **통합 v0.5 선택지 TXT:** `UDT3_Remaining_10_NPC_Choices_Only_v0_5_REVIEW.txt`가 있으면 PDF와 독립 대조한다. PDF에는 선택지가 있으므로 이 파일 하나만 없는 것은 9인 본문 확보를 막지 않는다.

조사 범위: Downloads/FF 및 Downloads, 두 Unity 작업 루트, Codex 첨부 폴더의 관련 파일명과 TXT/MD 본문. Notion 현행 승인·개별 정본·검색도 대조했다. ‘파일 미확보’는 승인되지 않았다는 뜻이 아니다. 다른 대화의 첨부를 Notion의 승인 요약만으로 내려받을 수 있다고 가정하지 않는다.

## 이후 구현 순서와 완료 기준

1. 최신 원본 13인 통합: 충돌 시 개별 최종 패치 우선. 원문·조건·분기·연출 출처 보존. 에단의 말수와 실제 후반 조건, 이드로 온보딩과 일반 방문 구분 유지.
2. 영구 ID 연결: 기존 NPC 역할 ID와 가이오 승인 ID 유지. 나머지 장면·노드·선택의 미등록 ID는 구체 연결표로 한 번에 제시한다. Owner의 기존 신규 Stable ID 승인 규칙을 유지한다. 원고의 `BEN-F` 등을 자동으로 Save 권위 ID로 승격하지 않는다.
3. 공통 대화 그래프와 13인 재생 검증: 참여 확인/거절 종료, 복수 선택, 조건별 마무리, UI 안내와 실제 대사 분리. 책 설명과 실제 구매·의뢰 설명과 수락을 구분한다.
4. 생활 연결·저장: 반복 방문마다 실제 선택·완료·입장 조건을 보존하고 저장 실패/재개를 검증한다. 새 저장 구조가 실제 추가될 때만 버전을 증가시킨다. 기존 Save9와 C01/가이오 첫 방문을 보존한다.
5. 상황 공급·선정: NPC 존재/업무·날씨·시간·관계·인지·회상 이력에 맞는 장면만 사용한다. 조건 미입력을 true로 채우지 않는다. 실제 게임 발생 정책과 별도 테스트 조건을 구분한다.
6. 미확정 운영 규칙은 별도 최소 연결안으로 확정: Familiarity/Stage 수치·최초 Trust 경로, 동행·Cameo 정산, 후보 중 선택·재사용 간격 등. 현재 대사 승인을 이 수치들의 승인으로 해석하지 않는다.
7. 전체 NPC 경로·저장·재개·중복 완료 방지·부재/바쁨·개인수련 해금·책 구매·생활 자원 정산·C01 회귀 통과 후 Owner Unity Play 테스트를 제공한다. 검사 전에는 완료로 표시하지 않는다.

## 변경 범위

이번 작업은 Tools의 원본 보존·추출 도구·색인·복원 읽기본·승인/인수인계 기록이다. Unity 제작 코드·장면·Save9·Notion 본문은 변경하지 않았다. 13인 전체 구현은 **가이오 보조 문안의 연결 충돌 및 영구 ID/운영 규칙·런타임 연결이 남아 있는 진행 중 작업**이다.

## 정본 링크

- [전체 승인 및 해시](https://app.notion.com/p/3eb5072731a78136acc7c4d88e37cf3f)
- [이드로 최종 정본](https://app.notion.com/p/3e25072731a781c8b90bff50d9d6f785)
- [뵈뵈 최종 정본](https://app.notion.com/p/3e95072731a781ebafb9dad0a18938a4)
- [뵈뵈 네 장면 보완 전문](https://app.notion.com/p/3ea5072731a781ffa6f1cff370247548)

Notion 승인·개별 정본·Registry의 현재 응답을 `NpcApprovedSources/notion-*.json`에 보존했다. 저장된 응답은 감사 시점 사본이며 차후 최신 Notion을 대체하지 않는다.
