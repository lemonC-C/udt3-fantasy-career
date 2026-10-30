# W3 C02 승인 전문 회수 · 활성 원고 연결 검토

작성: 2026-10-06. **원문 회수와 정적 연결 계획 완료 / Runtime 구현·완주 미검증 / 신규 중립 수행 Node1개 Owner 채택 대기**.

이 자료는 Runtime packet이 아니다. Production Asset, live Catalog, Registry, Save, Notion은 수정하지 않았다. 입력 원고의 대사와 나레이션을 창작하거나 바꾸지 않았다. 줄바꿈 공백을 합친 exact source span만 활성 계획에 포함했다.

## 전문과 근거를 보존한 파일

- `source-excerpts.json`: native Notion20페이지 전문·메타데이터, 승인 PDF11쪽 원문, Final Choices TXT C02 전문, 기존 typed ledger의 C02 항목 복사. 문서 표제에 REVIEW가 남은 부분도 후속 승인 범위·이력과 함께 원문 그대로 보존한다.
- `source-excerpts.txt`: 같은 PDF/TXT/Notion 전문을 사람이 읽고 상하위 문서로 보관하기 위한 원본 모음.
- `active-presentation-plan.json`: SourceNode·Choice·Gate 조건에 연결할 활성 문장별 화자, 표시 역할, 원문 위치와 SHA256. 실제 직렬화 모델·Asset으로 import하는 파일이 아니다.
- `ACTIVE-FULL-MANUSCRIPT-PLAN.md`: 활성 제안 전문과 모든 제외 원문·사유를 펼친 검토본.
- `prepare-source-plan.py`: 위 읽기 자료를 반복 생성하고 every active exact span을 검증하는 독립 authoring 도구. 원고·Asset·Registry·Save·Notion 입력을 변경하지 않는다.

회수 범위는 **Notion20페이지, 승인 PDF physical9/12/20–25/111/114/115의11페이지, Final TXT C02 한 사건 전문**이다. PDF의 physical 번호는 실제 파일의 1부터 시작하는 페이지 번호이며 지면에 인쇄된 번호와 다르다.

PDF SHA256: `19810cdd559310e04a2ae51b4ad465aab73a71ab5e669e1f5467ef8210924627`.

Final Choices TXT SHA256: `5f6d1544c0407cb230638507b1ce790f5d23f75e427dfec9a55102232a77b7d8`.

Notion native fetch 전문은 각 페이지별 `exactTextSha256`과 last-edited 시점을 보존한다. 오리지널 페이지에 후속 승인 callout과 이전 REVIEW 본문이 함께 있는 것을 그대로 기록하며, 옛 본문 상태를 임의로 현행 승인으로 바꾸지 않는다.

## 정본 우선순위

승인 PDF physical9에는 Part II 통합 원고에 역사적 편집 주석이 남을 수 있으며 Part I·III·IV의 현재 정본이 우선한다고 명시되어 있다. Physical12의 우선순위는 Final Responsibility → Check/Method Trigger → Primary Style → Method Execution → 사건별 Story Beat/Common Reveal/CONTENT LOCK → 충돌하는 통합 Full Draft는 Migration/Historical이다.

따라서 최신 Method의 실제 수행·반응과 옛 원고의 고정 계획·역할 선배치가 충돌하면 최신 Method를 우선한다. 충돌하지 않는 공통 도입, 오전→오후, 요안나, 작업표 회수, 선택한 책임의 정상 완료와 인계를 보존한다. 옛 원문을 지우지 않고 하위 이력으로 남긴다. 빈 문장을 새 대사로 보충하지 않는다.

## 이미 SOURCE_READY인 최신 C02

| 책임 | Job | Method 축 | 실제 추가 Stat | 진단 결과 |
| --- | --- | --- | --- | --- |
| A 장인 | JOB_ARTISAN | J/P | 재주16 Basic 실제 수행 → 재주28 Deep | A BASE/BASIC/DEEP3개 |
| B 지도자 | JOB_LEADER | T/F | 없음 | B BASE1개 |
| C 상인 | JOB_TRADER | E/I | 없음 | C BASE1개 |
| D 전령 | JOB_MESSENGER | J/P | 없음 | D BASE1개 |

목표는 **12경로·6결과**다. A는 Method2×정상 깊이3=6경로, B/C/D는 각 Method2×BASE1=2경로다. `RES_C02_COMPLETE`는 공통 완료 ID이며 일곱 번째 진단 결과가 아니다. 재주가28이어도 실제16 수행 전 Deep를 열 수 없다. B/C/D에 옛 지식·창의·통솔 등 Stat을 승계하지 않는다.

확정 선택 원문은 Final Choices TXT 및 PDF physical21–24/114–115에 있다. 네 책임과 여덟 Method, Basic/대안·Deep/대안4문구를 exact 문자열로 보존했다. 기존 `RES_C02_A_BASIC/DEEP`를 StatVariant에 사용하는 계약은 별도 신규 VAR ID 생성이 아니다.

장소는 `LOC_COMMON_WAREHOUSE_SOUTH_GENERAL_03`, 공통 완료 Memory는 `MEM_C02_NAMED_ZONE_COMPLETED`다. Reward NONE, 추가 카드·자동 Trust·자동 Familiarity0, 새 Reveal0. 지워진 흔적은 무언의 Visual Seed뿐이며 문장·조사 버튼·Memory·Flag로 바꾸지 않는다.

## 활성 연결 제안

| 구간 | 기존 Node·조건 | 표시·수행 경계 |
| --- | --- | --- |
| 공통 도입 | OPEN_00 → ASSIGN_01 → STATE_02 → VISUAL_SEED_03 → RESP_04 | 승인 상세 공통 원고. Visual Seed Node는 표시 문장0 |
| A | ENTER → STYLE → PREP_J/P → REPAIR_BASE → CRAFT16/28 | 최신 수리 Method 이후 기본 사용 성공. 높이 한 칸 이동은16 확인 뒤, 여러 기존 높이 재사용은 실제16 뒤28 확인 후 |
| A 결과 | RESULT_BASE/BASIC/DEEP | 해당 깊이 결과와 요안나 A 인계1회. A/B 공용 오후 입고로 |
| B | ENTER → TEAM_SETUP → STYLE_TF → COORDINATE(선택T/F) → RESULT | 합류까지 먼저, 역할분배는 최신 T/F 수행1회. 기존 공통 멈춤·재개·정상 인계 보존 |
| C | ENTER → PREP_AM → PM_ARRIVAL → STYLE_EI → **중립 수행 Node 후보** → RESULT | 실제 오후 입고1회 뒤 E/I 분류. 수행 장면을 보기 전에 RESULT checkpoint를 만들지 않음 |
| D | ENTER → TEMP_NOTE_AM → PM_ARRIVAL → FINAL_PLACEMENT → STYLE_JP → RECORD_J/P → COMPARE → HANDOFF(선택J/P) → RESULT | 최종 위치 확정 후 최신 인계 Method. 옛 기록방식 선택 수행을 추가로 반복하지 않음 |
| A/B 오후 | PM_ARRIVAL_80 | 실제 입고1회. C/D는 이미 자체 입고를 보여주어 이 Node를 반복하지 않음 |
| 공통 마무리 | CLOSE_90의 실제 Branch 조건 → COMPLETE_99 | 실제 마친 일 한 줄과 모든 마무리 발화·연출을 CLOSE에서 읽은 후 COMPLETE. 완료 callback 전에 전문 확인 |

신규 Dialogue/Text/Variant Stable ID는 만들지 않는다. 기존 SourceNode·선택조건으로 표시할 수 있는 순수 원고 계획이다. `PLAYER`와 요안나 기존 `NPC_STOREKEEPER`만 영구 화자 ID로 참조하고 작업자1/2·다음 작업자·사용 담당자는 원문 표시명과 빈 speakerId를 쓴다. 배경 인물의 영구 ID를 추측하지 않는다.

D의 J 원문은 RECORD_J에서 실제 알려진 항목과 주의점을 기록하고 HANDOFF에서 위→아래 설명·마지막 질문·현장 반응을 표시한다. P의 옛 기록 Method는 제외하고 RECORD_P에는 승인된 공통 대조 문장만 둔다. 같은 대조는 J에도 한 번씩 있고 COMPARE에서 반복하지 않는다. 실제 P 질문 시작·설명·종료 확인·한 물건 찾기·반응은 HANDOFF에 둔다. P의 기본 위치표는 승인 오전 임시 확인과 최종 대조 자료를 사용한다. COMPARE는 완성 위치표를 가지고 운반인에게 가는 준비와 요안나 접속만, RESULT는 요안나 인계와 위치표 보존16–18행뿐이다. 구체 좌우 배치가 계속 REVIEW인 원문을 정본 좌표로 확정하지 않는다.

D 수신자 동일성은 승인 Notion 최상단에 “오후 운반인을 다음 작업자로 연결하고”로 명시되어 있다. 양쪽 인계에서 상대가 공용 끈을 직접 찾아 포장재를 묶는 기존 승인 기본완료 증거도 보존한다. old13 중 좌우 위치를 제외한 세 exact span을 실제 찾기로 사용하고 old15의 포장재 묶기를 한 번씩 표시한다. J는 old14의 승인 반응, P는 최신 PDF24 반응을 쓴다. P의 최신 “실제로 한 물건을 찾아간 뒤”와 기존 공용 끈 찾기는 같은 수행 경계의 원문 교차 연결이며 두 번 찾기로 재생하지 않는다. 이 의미 근거는 `sourceMeaningBindings`와 원본 callout에 남긴다.

## 활성/이전 분리

| 충돌 범위 | 활성 사용 | 하위 전문 보관 |
| --- | --- | --- |
| A 옛 도구 먼저/가진 도구부터 Method | 최신 PDF21 실제 고정점 순서/반응 조정·빈 상자 시험 | 14-10-4의 옛 Method 두 전문 |
| B 옛 E/I 및 선택 전 역할 선배치 | 합류 첫4행까지 공통, 최신 PDF22 T/F에서 역할분배1회. 기존 공통 조율은 작업자 멈춤/재개·세 사람 작업 지속3행만 | 14-10-6 옛 E/I와 setup5–8행 및 플레이어가 상자를 건네는 old공통3행 |
| C 옛 내일 포대·끈/천 보관 계획 | 사용 계획을 펼치는 공통 연출과 안전한 자리 확인, 최신 PDF23 E/I | 고정 내일 계획·천 보관 발화와 그 문맥에 의존하는 질문 |
| C 옛 J/P/고정 내일 묶음 결과 | E의 당일 천/보관 끈, I의 오늘 일부 사용 확인. 결과는 비워둔 곳 보고·요안나 완료·정리 | 옛 J/P 실행 및 결과의 내일 묶음 완료 주장. 임의 대체 보고 작성0 |
| D 옛 기록순서 J/P 및 고정 좌우 전달 | 최신 PDF24 인계순서 J/P, 동일 정보 총량, 한 번의 실제 공용 끈 찾기·사용과 인계 | 옛 기록 Method, fixedhandoff09–12·13의 REVIEW 좌우 위치, P에서만 old14 반응. 공통 실제사용은 남김 |
| 지워진 표식/효과음 문자 | silent visual cue와 audio cue 제작 참고 | 원문 표기 전문. 대사창·나레이션에는 넣지 않음 |

각 제외 span의 정확한 원문·Notion page·행·문자 범위·SHA·제외 이유는 `historicalExclusions`에 있다. PDF의 First action/Beat/현장 반응/Residue만 표시 원고로 사용하며 Guard·Stat Handoff·A/B 동일 비교·Migration·Evidence 설계 규칙은 플레이어 문구로 노출하지 않는다. 현장 반응의 인용 대사는 NPC에게 분리하고 저작 문장을 추가하지 않았다.

## 남아 있는 Canon Handoff Gap1

**미승인 후보 `N_C02_C_CLASSIFY` / SCENE Node1개**. 이 문서는 후보 문자열을 검토 표시에만 사용한다. Root가 승인 질문을 접수 중이며 이 자료는 승인 응답을 소급 주장하지 않는다.

현재 approved C graph에는 Style 확인 후 Result 진입 전 별도 중립 수행 Node가 없다. 기존 `N_C02_C_EXECUTE_J/P`를 E/I로 재해석하거나 PM_ARRIVAL에 실제 분류를 앞당겨 넣지 않는다. 공통 Runner는 RESULT에 들어갈 때 Active ResultNode 상태를 먼저 기록한다. Style 확정 후 바로 RESULT로 들어가면 그 상태가 STYLE_CONFIRMED Disk Save에 포함되므로 E/I 수행 원고 전체를 RESULT에 붙이는 것은 수행 전 결과 기록이다. 일반 RESULT 진입 자체에 별도의 자동 Disk checkpoint가 있는 것은 아니다.

최신 Notion `11-4-N-B`(3f05072731a7818c8797e5b4febc4482)는 `C02_C_METHOD_ACTION_BINDING = GAP`이며 이 대안은 이전 Owner29개 문자열 채택 범위에 포함되지 않는다고 명시한다. 회수·대조한 정본에서 이 중립 수행 Node의 별도 이전 exact 승인은 확보하지 못했다. 전체 Notion에 존재하지 않는다는 무제한 검색 결론을 주장하지 않는다.

이 후보1개가 채택되면 원고·Choice·Job·Style·Gate·Result·Location·Memory의 나머지 연결은 기존 승인 ID를 사용할 수 있다. 데이터/공통 Runner의 actual checkpoint·완료 transaction·재개 동작은 Root의 독립 candidate 구현·Unity 검증으로 입증한다.

## 정적 검수 결과와 한계

현재 계획은 **41표시 그룹·208표시 문장·기존 target Node34개·후보 C Action 두 Choice 그룹**, 책임4·Style8·Stat 선택/대안4, 제외 원문60span이다. 숫자는 전체 회수 원고 수량이나 Runtime 최종 Line 수가 아니라 조건별 정적 표시 제안의 합이다. 마지막 공통 Closing은 네 책임 조건에 각각 원문을 복사하여 각 경로에서 하나만 보이는 계획이라 중복 집계된다.

정적 검수에서208개 활성 문장의 exact source span과 기존 target Node/Choice의 typed ApprovedExisting 근거를 확인했다. 원문 줄바꿈을 제외한 문구 편집0, 새 영구 ID 등록0, 새 대사0. 후보 채택 검수와 최신 의미 근거는 기존 ID 문자열 승인과 구분한다.

Unity Runtime12경로6결과·checkpoint·Disk Save·Resume·Completion receipt·Visual Seed 비기록·기존 C01/C02 회귀는 아직 이 자료의 PASS 범위가 아니다. Runtime 데이터로 사용하기 전 Root의 승인 접수·Builder·실행 검증이 필요하다. 오류가 있으면 W4로 진행하지 않는다.
