# 가이오 전체 원고 조사 및 Stable ID 후보

작성일: 2026-10-02. **조사 이력. 후속 Owner 답변으로 신규 ID 312개가 채택됐다.** 등록 근거는 `GAIUS-ALL-STABLE-ID-ADDENDUM.json`이다. 후보 JSON은 승인 이전의 원본으로 보존한다. 아래 후보 표기는 조사 당시 상태이며 현재 등록을 취소하지 않는다.
Runtime·Save·Notion 등록, 신규 대사 작성, 기존 Core 수정은 하지 않았다.

- 정확한 신규 ID 전수 목록: [GAIUS-ALL-ID-CANDIDATE.json](GAIUS-ALL-ID-CANDIDATE.json). 각 항목에 종류·원본 파일·절·용도를 기록했다.
- 최신 조건 정본 검토: [GAIUS-ALL-CANON-AUDIT.md](GAIUS-ALL-CANON-AUDIT.md).
- 원문: [GaiusApprovedSources](GaiusApprovedSources). 8개 파일 전체를 읽었고 제공된 SHA256와 모두 일치했다.
- 기존 첫방문 승인10개: [GAIUS-FIRST-VISIT-STABLE-ID-ADDENDUM.json](GAIUS-FIRST-VISIT-STABLE-ID-ADDENDUM.json). 재발급하지 않는다.
- [가이오 승인 기록 v1.6](https://app.notion.com/p/3e35072731a781478f8ecc7320bbd117)의 마지막 2026-09-22 항목에 Callback8 전체·우선순위·재사용·Knowledge Guard도 승인되어 있다. 파일명 v0_1 및 내부 CANDIDATE는 당시 표기다. 원문 승인과 이번 신규 ID 승인은 다르다.

## 조사량과 후보 규모

| 원본 | 본문 묶음 | 실제 조건별 대본 | 플레이어 선택 |
|---|---:|---:|---|
| FirstVisit·Stage0 | 첫방문1 + Routine4 | 5 | 각3, 첫방문3은 이미 구현 |
| Stage1 | 진입1 + Routine3 | 6 | A를 TALK/WORK/HORSE로 분리, 각3 |
| Stage2 | 진입1 + Routine3 | 4 | 각3; B만 별도 참여확인2 추가 |
| Stage3 | 진입1 + Routine2 + Personal1 | 4 | 각3 |
| Cameo | 6 | 6 | A만 탑승/사양2; 나머지 선형 |
| Micro | 8 | 8 | 08만3; 01~07 선형 |
| Trust | 2 | 2 | EV1 초대는 S2 B 재사용, 현장3; EV2 초대3→수락2→현장3 |
| Callback | 8 | 8 | 새 선택 없음. 실제 과거 선택으로 분기 |
| 합계 | **41** | **43** | 기존 첫방문을 제외한 Choice 후보72 |

43은 조건별 원고 컨테이너 수다. Callback8은 새 독립 사건8개가 아니며, Cameo 반복6문장과 조건부 대사를 추가 사건으로 세지 않는다.

**신규 후보312개 = Scene42 + Node198 + Choice72.**
기본 그래프276개에, 원문에 실제 있는 반복/조건/결과 문장을 재개 시 고정할 노드36개를 더했다. 비용·보상·Trust Operation·새 NPC·아이템·날씨 Flag ID는 만들지 않았다.

선택 번호와 의미는 원고 순서에 연결한다. Choice ID 승인만으로 한국어 문구나 수치가 새로 승인되는 것은 아니다. 제작 메모는 대사로 표시하지 않는다.

## 신규 장면 컨테이너 전체

일반3선택은 OPEN→CHOICE→REPLY_01/02/03→CLOSE. JSON에는 모든 Node와 의미별 Choice ID를 정확한 전체 문자열로 기록했다.

| Scene ID 후보 | 원문 제목 | 원문 / 절 | 구조·발생 조건 |
|---|---|---|---|
| `DLG_COACHMAN_STAGE0_ROUTINE_A` | 오늘은 돌아서 왔어 | FirstVisit·Stage0 02 | 3선택; 비 뒤 흙길·운행 귀환; 눈/빙판에는 사용하지 않음 |
| `DLG_COACHMAN_STAGE0_ROUTINE_B` | 남겨둔 빈칸 | FirstVisit·Stage0 03 | 3선택; 적재 전; 빈칸은 돌아올 짐을 위한 공간 |
| `DLG_COACHMAN_STAGE0_ROUTINE_C` | 이쪽은 아직 식사 중 | FirstVisit·Stage0 04 | 3선택; 말 식사·비긴급·울타리 밖 |
| `DLG_COACHMAN_STAGE0_ROUTINE_D` | 마부도 쉬는 시간 | FirstVisit·Stage0 05 | 3선택; 운행과 정리 완료; 휴식 보상 없음 |
| `DLG_COACHMAN_STAGE1_ENTRY` | 먼저 부르는 이름 | Stage1 01 | 3선택; 실제 Stage1 진입 최초1회; 이름 인지 필요 |
| `DLG_COACHMAN_STAGE1_ROUTINE_A_TALK` | 짐 얘기 말고 | Stage1 02 A-1 | 3선택; 실제 첫방문 TALK 선택 이력 필요 |
| `DLG_COACHMAN_STAGE1_ROUTINE_A_WORK` | 오늘은 끈을 바꾸는 날 | Stage1 02 A-2 | 3선택; 실제 첫방문 WORK 선택 이력 필요 |
| `DLG_COACHMAN_STAGE1_ROUTINE_A_HORSE` | 오늘은 졸고 있네 | Stage1 02 A-3 | 3선택; 실제 첫방문 HORSE 선택 이력 필요 |
| `DLG_COACHMAN_STAGE1_ROUTINE_B` | 네 쪽에서는 보였구나 | Stage1 03 | 3선택; 정지·빈 수레·고임목·말 분리; 달그락 효과음 |
| `DLG_COACHMAN_STAGE1_ROUTINE_C` | 네가 챙긴다면 | Stage1 04 | 3선택; 도시락 준비; 가상 취향 대화이며 물품 소비 없음 |
| `DLG_COACHMAN_STAGE2_ENTRY` | 같이 준비하는 사람 | Stage2 01 | 3선택; 실제 Stage2 및 Trust 근거; C01 기억=새 Trust 지급으로 해석 금지 |
| `DLG_COACHMAN_STAGE2_ROUTINE_A` | 꺼낼 사람의 자리 | Stage2 02 | 3선택; 안전한 준비물 바구니 정리; 별도 노동/수련 아님 |
| `DLG_COACHMAN_STAGE2_ROUTINE_C` | 이번엔 후람한테 | Stage2 04 | 3선택; 수레는 실제 후람에게 수리 중; 가이오는 마구간에 있음 |
| `DLG_COACHMAN_STAGE3_ENTRY` | 같이 길을 보는 사람 | Stage3 01 | 3선택; 실제 Stage3 진입 최초1회; 과거 동행 횟수를 가정하지 않음 |
| `DLG_COACHMAN_STAGE3_ROUTINE_A` | 쉬어갈 자리 | Stage3 02 | 3선택; 다음 길의 희망 대화; 출발/식사/피로회복 자동 처리 없음 |
| `DLG_COACHMAN_STAGE3_ROUTINE_B` | 오늘은 내가 좀 지쳤네 | Stage3 03 | 3선택; 당일 실제2회 나눠 운송·돌봄 완료·비긴급; 수정 승인된 2번 사용 |
| `DLG_COACHMAN_STAGE3_PERSONAL` | 괜찮다는 말 | Stage3 04 | 3선택; Stage3+C01 실제 완료; 최초 깊은 개인 대화1회 |
| `DLG_COACHMAN_MICRO_08` | 오늘도 이 자리 | micro 08 | 3선택; Stage2+·실제 누적/최근 방문·함께 앉은 이력; 횟수 임계값 미정 |
| `DLG_COACHMAN_STAGE2_ROUTINE_B` | 말을 데려가기 전에 — 방문 초대 | Stage2 03 | 5선택; 초대3 → 별도수락2; EV1 현장과 상태를 구분 |
| `DLG_COACHMAN_CAMEO_A` | 돌아갈 땐 같이 타 | cameo 01 | 2선택; 체력 수련 후·동일 귀가 방향·안전한 빈자리 |
| `DLG_COACHMAN_CAMEO_B` | 이쪽은 바퀴로 옮기자 | cameo 02 | 선형; 공동창고 일하기의 남은 운반; 실제 손수레 여유 |
| `DLG_COACHMAN_CAMEO_C` | 아까 걸어봤는데 | cameo 03 | 선형; 탐방 접근로2개 이용 가능·당일 실제 걸어본 구간 |
| `DLG_COACHMAN_CAMEO_E` | 이 덮개 같이 쓰자 | cameo 05 | 선형; 가랑비 공동작업·남은 보호작업·덮개 여유 |
| `DLG_COACHMAN_CAMEO_F` | 끈만 당기지 말고 | cameo 06 | 선형; 남은 이동 전·감당 가능한 짐 재배치·실제 동의 |
| `DLG_COACHMAN_CAMEO_D` | 오늘 쓸 거면 빌려줄게 | cameo 04 | 선형; 실제 대여료 일부 절감; 차용/귀환 시점 분리 |
| `DLG_COACHMAN_MICRO_01` | 걸상만 한 칸 | micro 01 | 선형; Stage0+·낮볕·여유 있는 그늘 |
| `DLG_COACHMAN_MICRO_02` | 오늘은 빗소리가 더 크네 | micro 02 | 선형; Stage0+·실제 비·안전한 지붕·보호 완료 |
| `DLG_COACHMAN_MICRO_03` | 수레는 깨끗한데 | micro 03 | 선형; Stage1+·수레 외부 흙 닦기 완료 |
| `DLG_COACHMAN_MICRO_04` | 노래는 거기까지 | micro 04 | 선형; Stage1+·정리 후 콧노래; C03 단서 아님 |
| `DLG_COACHMAN_MICRO_05` | 물부터 한 모금 | micro 05 | 선형; Stage2+·말 돌봄 완료·가이오 물잔 |
| `DLG_COACHMAN_MICRO_06` | 수레 없이 걷는 길 | micro 06 | 선형; Stage1+·운행/돌봄 완료·귀가 동선 겹침 |
| `DLG_COACHMAN_MICRO_07` | 지붕 위에 남은 해 | micro 07 | 선형; Stage2+·일과 끝·실제 저녁빛 |
| `DLG_COACHMAN_TRUST_01_FIELD` | 말을 데려가기 전에 — 현장 | trust 01 / 1-2~1-4 | 3선택; Stage2+·별도수락·현장실행·실제귀환; 초대는 STAGE2_ROUTINE_B 재사용 |
| `DLG_COACHMAN_TRUST_02` | 돌아올 짐까지 | trust 02 / 2-1~2-5 | 8선택; Stage3; 초대3 → 수락2 → 현장3, 후속 미완료와 완료 구분 |
| `DLG_COACHMAN_CALLBACK_01` | 물소리가 제자리로 돌아오던 날 | callback Callback 01 | 선형; C01 ARTISAN 실제 책임·완료·해당 가이오 Memory; 독립 새 방문/사건으로 세지 않는 삽입 콘텐츠 |
| `DLG_COACHMAN_CALLBACK_02` | 가장자리가 더 무너지지 않게 | callback Callback 02 | 선형; C01 GUARDIAN 실제 책임·완료·해당 가이오 Memory; 독립 새 방문/사건으로 세지 않는 삽입 콘텐츠 |
| `DLG_COACHMAN_CALLBACK_03` | 수레는 멈춰도 짐은 움직였지 | callback Callback 03 | 선형; C01 TRADER 실제 책임·완료·해당 가이오 Memory; 독립 새 방문/사건으로 세지 않는 삽입 콘텐츠 |
| `DLG_COACHMAN_CALLBACK_04` | 내가 못 움직일 때 네가 움직였지 | callback Callback 04 | 선형; C01 MESSENGER 실제 책임·완료·해당 가이오 Memory; 독립 새 방문/사건으로 세지 않는 삽입 콘텐츠 |
| `DLG_COACHMAN_CALLBACK_05` | 같이 본 건 같이 말한다 | callback Callback 05 | 선형; Trust01 현장 실제완료·실제 선택1개만; 독립 새 방문/사건으로 세지 않는 삽입 콘텐츠 |
| `DLG_COACHMAN_CALLBACK_06` | 받는 방법도 하나는 아니었지 | callback Callback 06 | 선형; Trust02 실제완료·실제 운송/인계상태·실제 선택1개만; 독립 새 방문/사건으로 세지 않는 삽입 콘텐츠 |
| `DLG_COACHMAN_CALLBACK_07` | 내가 괜찮다고 해도 | callback Callback 07 | 선형; Stage3 개인대화완료 + 현재 작은 이상을 실제 발견해 말함; 독립 새 방문/사건으로 세지 않는 삽입 콘텐츠 |
| `DLG_COACHMAN_CALLBACK_08` | 오늘은 먼저 말할게 | callback Callback 08 | 선형; Stage3 RoutineB 실제완료 + 현재 피곤한 상황; 독립 새 방문/사건으로 세지 않는 삽입 콘텐츠 |

## 반복과 조건부 문구

| 원문 | 조건·변형 | 후보 저장 경계 |
|---|---|---|
| 첫방문 §06 / Stage1 §05 | C01 이후 일반방문은 이미 아는 이름으로 인사. 이름 질문/Stage1 인사 중복 금지, 현재 Stage 유지 | 첫방문 기존 조건부 도입 유지. Stage1 C01_OPEN 후보1 |
| Stage1 RoutineA | 실제 첫방문 TALK/WORK/HORSE 중1. 이력 없으면 A 생략, B/C 사용 | Scene3개. C01완료만으로 선택을 추정하지 않음 |
| Stage2 진입 | 실제 C01 책임 회수1줄4종. 다른 Trust 원인은 해당 승인 문구 필요 | MEMORY_C01_* 노드4. C01 기억은 Trust 자동 획득 근거가 아님 |
| Cameo A~F | 같은 장면을 이미 봤을 때 짧은 재등장1줄씩6 | REPEAT 노드6. A의 수락/사양과 실제 도움·정산 조건 유지 |
| Cameo B | 실제 수레장에 앉아 머문 이력 때 마지막 말 교체 | KNOWN_VISIT_CLOSE |
| Cameo D | 가까운 사이 반환 안내1줄 교체. 원 안내와 중복 금지 | CLOSE_RELATION_GUIDANCE. 정확 관계 조건 확인 필요 |
| Cameo D | 차용한 활동의 실제 정상 귀환 뒤 반환 | LOAN/RETURN. 대여료0이면 Gold 생성 금지 |
| Micro01 | Stage2+ 및 실제 함께 앉은 이력 | CLOSE_RELATION_OPEN. 첫말과 다음 그늘 설명2개 대체 |
| Micro05 | Stage3 | STAGE3_CLOSE. 기존 마지막 말/추가질문 생략 |
| Micro08 | 이미 본 이력·최근 잦은 방문 유지 | REPEAT_OPEN 후 원래3선택 |
| Trust01 | 관찰1/2/3 중 실제 선택만 귀환 결과에 회수 | RESULT_01/02/03 |
| Trust02 | 실제 운송방식1/2/3의 귀환1줄 | RETURN_01/02/03 |
| Trust02 | Stage3 Personal 실제완료 때 마지막 문장1개 교체 | PERSONAL_CLOSE |
| Callback01~04,08 | 원문에 작성된 짧은 재회수 | REPEAT 노드5 |
| Callback05/06 | 실제 완료한 선택 A/B/C → 공통Closing | VARIANT_A/B/C 및 CLOSE. 새 선택 아님 |
| Callback07 | 실제 확인 결과 문제 없을 때만2줄 | CHECKED_CLEAR |

변형을 기본 본문 뒤에 전부 덧붙이지 않는다. 원문 위치를 대체하거나 명시된 조건부 뒤에만 붙인다. Callback05/06/07의 일반적인 짧은 재회수 전부가 작성되어 있는 것은 아니므로 임의 축약하지 않는다.

## 다중 단계 그래프와 미완료 분기

**Trust01:** STAGE2_ROUTINE_B 초대3선택 → 시간/비용/진행 안내 → 별도 참여2선택 → 수락/사양. 수락 후 실제 실행 시점에 TRUST_01_FIELD 도착 → 관찰3선택 → 해당 반응 → 공통 귀환 → 선택별 결과1줄.

- Trust 원고 §1-1은 Stage2 RoutineB 재수록이다. 별도 Scene·Choice를 만들거나 현장에서 또 초대하지 않는다.
- 초대3개 어느 것을 골라도 실제 참여를 다시 확인한다. 수락만으로 완료·Trust를 주지 않는다.
- 정상 현장3선택은 같은 신뢰 가치. 실제 현장 완료/귀환 뒤1건의 근거 방향만 승인되어 있고 정산 Operation ID/수치는 미정이다.
- 마른 관찰 자리가 없으면 INACCESSIBLE 원문4줄을 사용하되 완료·보수·Trust 처리는 미정이다.
- 주민은 scene-local 화자이며 영구 NPC ID를 만들지 않는다.

**Trust02:** INVITE_OPEN → 초대3 → 각각 반응 → CONFIRM(별도2) → ACCEPT/DECLINE → 실제 실행일 FIELD_OPEN → 현장3 → 해당 실행 → 귀환/선택별1줄/마지막말.

- 초대3은 합류하며 현장 결과를 미리 정하지 않는다.
- **최종 참여확인의 플레이어 대사/버튼 문구는 원문에 없다.** 상태명과 가이오의 수락/사양 반응만 있다. ACCEPT/DECLINE ID는 동작 후보이지 대사 승인값이 아니다.
- 현장1: 기다렸다가6자루 실제 수령/귀환.
- 현장2: 오늘4자루, 내일2자루 후속 운송 확인. 내일 도착을 오늘 완료했다고 쓰지 않는다.
- 현장3: 오늘 다른 운송인의2자루 인계 예정. 실제 확인 전에는 도착 완료가 아니다. 운반비는 창고 예산이며 플레이어 지갑에서 임의 차감하지 않는다.
- 개인대화 미완료이면 고백 회수 문구를 생략한다.
- §2-5 CHANGED_CONTEXT는 상황변경 가이오3줄만 있는 부품이다. 상세 재조정/실패분기·정산을 완성한 것으로 취급하지 않는다.
- 제분소 담당자/다른 운송인은 scene-local 화자. 요안나는 자동 등장하지 않는다.

## 원문 변수·기억 연결

| 원문 표기/조건 | 처리 |
|---|---|
| [플레이어 이름] | 실제 이름. 첫방문 데이터의 [PLAYER_NAME] 토큰과 연결 가능. 다른 신상/성격 자동 작성 금지 |
| [실제 신뢰 근거와 일치하는 회수 대사 한 줄] | Stage2 진입 제작 삽입 위치. 화면 표시 금지. C014종만 원문 작성되어 있음 |
| GAIUS_MEM_C01_ARTISAN / GUARDIAN / TRADER / MESSENGER | 기존 MEM_NPC_COACHMAN_C01_* 4개에 대응. alias 신규 등록 금지 |
| C01_COMPLETE / C01_PRIMARY_JOB / Primary Responsibility | 설명용 표기. 실제 C01 완료와 책임 선택, NPC Knowledge를 각각 확인 |
| 초대선택/참여확정/현장선택 | 별도 사실. 마지막 Choice 하나로 앞선 결정을 덮어쓰지 않음 |
| 완료 이력 / 이미 본 장면 / 실제 함께 앉은 이력 | 단순 방문 횟수로 추정하지 않고 실제 완료·선택·결과에서 읽음 |
| 최근 자주 방문 / Stage / 친밀 효과 해금 | 정확 임계값 미정. 강제 해금을 정상 게임으로 취급하지 않음 |
| 날씨·시간·일정·말/수레·운송/인계 | 실제 장면 사실이 맞아야 함. 미구현 조건을 무조건 true로 만들지 않음 |

기존 Core의 DLG_COACHMAN_C01_CALLBACK_ARTISAN/GUARDIAN/TRADER/MESSENGER/NONE은 별도 DialogueOption ID다. 이번 DLG_COACHMAN_CALLBACK_01..04 원고 컨테이너로 바꾸거나 문구를 덮어쓰지 않는다. 기존 Core·7route 회귀 유지.

## 확인된 사항과 남은 Gap

확인된 사항:

- Callback8은 Notion에서 전체 승인됨. 내부 CANDIDATE를 현재 미승인으로 오인하지 않는다.
- 2026-09-30 관계 수정 우선: **C01 완료만으로 첫 Trust·Stage2 지급 금지.** 이미 성숙한 별도 관계에서 실제 C01 기억을 회수하는 것은 별도다.
- 신규312 ID는 생성 폴더와 이 후보 파일을 제외한 repo 텍스트 검색에서 기존 사용 ID와 충돌하지 않았다.
- 원문8개 SHA256 일치. 새 한국어 대사·Operation·Memory·NPC ID를 만들지 않았다.

남은 Gap:

1. Stage 임계값과 최초 비-C01 Trust 경로, 실제 관계 조건 binding.
2. Routine/Micro/관계진입/새 사건의 resolver 우선순위. Micro라서 중요 대화를 무조건 덮지 않는 경계만 승인됨.
3. Callback 서두와 §09의 순서 차이. 최대1개·맥락일치·실제기억·연속반복 금지는 분명하지만 하나의 고정 rank를 임의 확정하면 안 됨.
4. Cameo 해금·확률·재사용 간격·정확 피로/대여료 보정과 계획 시점 비용/저장 계약.
5. Trust 슬롯·기력·피로·Gold·XP·예약·취소·재발·Operation ID, EV1 악화/EV2 조건변경 상세.
6. EV2 최종 참여 버튼 문구, 일부 Callback의 반복 축약문.
7. 장면별 환경/부재/비긴급/도구/동선/후속 인계의 실제 데이터 연결.

## 공통 Runtime에 필요한 경계

현재 첫방문 단일 선택·완료 구조를 여러 Scene에 복사하는 것만으로 전체를 지원할 수 없다.

- 선형/단일/다중 선택을 처리하는 공통 그래프. 가이오 전용 조건을 공통 runner에 하드코딩하지 않음.
- 여러 선택 기록, 실제 선택 Node, 조건부 Node와 문구 위치를 재개 시 동일하게 보존.
- 일회성 첫방문/관계진입/Personal, 반복 Routine/Micro/Cameo, 삽입 Callback의 완료 범위를 구분.
- 초대 수락/미래 현장, 대여/정상 귀환, 인계 예정/실제 완료의 단계 구분.
- 재생·저장 실패 재시도·중단 후 재개에서도 완료 보상과 Trust 중복 방지.
- 배경인물은 scene-local 화자; 효과음/침묵/지문은 원문 연출 유지.
- SaveVersion은 실제 RunState 저장구조 변경 때만 검토. 이 조사는 SaveVersion을 바꾸지 않음.

가장 작은 다음 단위는 **ID 후보 승인 후 Stage0 Routine4 + 선형 장면을 지원하는 공통 기반**이다. 환경조건을 실제로 연결하지 못한 장면은 격리 검토 화면에서 확인하고 정상 생활 자동출현으로 가장하지 않는다. 이후 Stage1 기억 연결, Micro, 조건이 채워진 Stage2~3, Trust 현장, Cameo/Callback으로 검증을 넓힐 수 있다.

