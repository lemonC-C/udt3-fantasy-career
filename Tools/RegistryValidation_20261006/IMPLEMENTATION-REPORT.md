작성 상태: **CURRENT W1 구현 근거 / PREPARED · DRY-RUN**. Editor 전용 후보 Registry와 읽기 전용 검증기를 추가했다. 검증기 자체는 통과했으나 현행 C01/C02 Catalog의 정본 수용은 통과하지 않았다. Registry v6 LOCK, Core20 구현, Save15 이동을 완료했다고 선언하지 않는다.

## 1. 이번에 구현한 것

- 승인·검토·관찰 출처를 구분한 1,251개 exact 문자열을 ApprovedExisting / CurrentTargetReview / Historical / Tombstone / Candidate / ObservedUnverified로 분류한 후보 대장.
- 요구 목록 Job10·Stat9·Axis4·Side8·Event20, 중복·namespace·typed reference·enum domain·폐기/후보 현행 참조 검사.
- 현재 Catalog의 Asset 참조를 통한 scope 구분. 확인된 과거 C01은 path+GUID+출처로 식별하며 다른 Catalog 밖 Core는 Unclassified 오류로 보고한다.
- Node·Choice Set·Gate·Operation의 연결, 도달하지 못하는 Node, Dialogue의 SourceNode fallback, Completion/Presentation source Node 검사.
- 책임/Style 선택과 실제 Evidence Operation의 Event·Choice·Key·Side·개수 일치 검사.
- 정본 의미와 현재 C01/C02의 8개 책임 tuple 비교, 저장 의미 공백 6개 보고.
- Asset 재생성·ApplyModifiedProperties·SaveAssets·Owner Save load/write 경로가 없는 읽기 검사와 격리 실행 도구.

게임 공통 Runtime에는 C01/C02 전용 분기를 넣지 않았다. 의미 비교값은 별도 JSON에 두고 generic Editor 검사기가 읽는다. SaveVersion14와 기존 Core/NPC/Life 데이터·원문은 유지했다.

## 2. 실제 실행과 보호 결과

최종 기준은 **audit-02**다. audit-01은 57개 assertion이 통과한 첫 실행이며 코드 리뷰 보완 후 아래 최종 실행으로 대체한다. 이전 로그는 삭제하지 않았다.

| 항목 | 최종 결과 |
| --- | --- |
| Unity | 6000.6.0f1, 격리 프로젝트, batchmode/nographics/quit |
| 프로세스 종료 / C# 오류 / C# 경고 | 0 / 0 / 0 |
| 검증기 자체 검사 | 85 assertion PASS |
| 후보 대장 구조·요구 목록 | PASS, 1,251개 |
| 실제 current / historical Core | 2 / 1 |
| current 참조 / 실제 관찰된 ID | 667 / 225 |
| 현행 ERROR / 출처·의미 GAP 참조 | 33 / 206 |
| 서로 다른 ERROR ID / GAP ID | 23 / 82 |
| 책임 의미 비교 / 저장 정책 공백 | 8행 / 6개 |
| 실행 입력 Asset·JSON 해시 | 47파일, 검사 전후 일치 |
| 원본 source manifest | 992파일, 실행 전후 일치 |
| Owner 저장 fingerprint | 실행 전후 UNCHANGED |
| 출처 파일·캐시·최신 Notion 비교 | 14검사 PASS |
| Registry v6 / 현행 Catalog / Save 이동 | NOT_LOCKED / NOT_PASS / 미실행 |

85개에는 duplicate·잘못된 namespace/type·알 수 없는 값·Tombstone current/historical·미승인 후보·관찰 값·필수 domain 누락/추가·Axis/Side 경합·exact case·손상 Evidence payload·새 데이터의 미분류·잘못된 historical GUID·입력 불변성 검사가 포함된다.

Exit0은 검증기가 데이터를 읽고 오류를 정확히 보고했다는 근거다. 현행 데이터 오류0의 근거로 쓰지 않는다. Unity 환경 진단 문자열과 C# compile error도 구분한다. 화면 변경이 없어 이번에는 그래픽 Play를 다시 실행하지 않았다.

## 3. 실제 ERROR 판정의 구성

| 분류 | 참조 위치 수 | 의미 |
| --- | --- | --- |
| CURRENT_TOMBSTONE_REFERENCE | 7 | 현재 C02의 과거 Job/Operation/Node 정의와 참조 |
| GRAPH_CHOICE_SET_MISSING | 4 | C02 네 Style Node의 Set 연결 없음 |
| GRAPH_UNREACHABLE_NODE | 1 | N_C02_RECONVERGE_90 미연결 |
| JOB_MEANING_CONFLICT | 2 | C02 B 수호자→지도자, D 발명가→전령 의미 차이 |
| STYLE_DEFINITION_MISSING | 4 | C02 네 책임의 Style 정의 없음 |
| STYLE_MEANING_CONFLICT | 2 | C01 장인 J/P·수호자 S/N와 최신 축의 차이 |
| UNREGISTERED_REFERENCE | 13 | 이번 출처 대장에서 근거를 확인하지 못한 CUE/TXT/Window/Flag 참조 |

**UNREGISTERED_REFERENCE는 Canon에 그 ID가 없다는 뜻이 아니다.** C01 Sample·기존 추가 인계·실제 Builder 등에서 근거를 더 회수해야 한다. 이번 대장의 범위만으로 Owner에게 다시 ID 승인을 요청하지 않는다.

GAP206도 206개의 새로운 미확정 설계라는 뜻이 아니다. 현재 82개 ID의 여러 참조 위치에서 출처 또는 현재 의미를 확인하지 못한 결과다. 로컬 정의와 문자열 출현을 승인 근거로 승격하지 않았다. 전체 개별 위치·출처·문제 설명은 아래 검사 전문에 보존한다.

## 4. 과거 승인 대장을 보존한 범위

NPC Addendum 네 개의 960개 unique ID, 업무 도입 PRELUDE12, 수련7·배우기12·방문13·혼자 쉬기1의 활동33, Mode8, 책2·일반 생활 대화 해금 태그1을 보존했다. 기존 107개 Core dry-run으로 전체 생활/NPC 대장을 교체하지 않았다.

정확한 상태별 수는 ApprovedExisting1197 / CurrentTargetReview13 / Tombstone15 / Candidate12 / Historical1 / ObservedUnverified13이다. REVIEW 목표를 기존 승인값으로 쓰거나 Tombstone을 새 의미로 재사용하지 않는다.

기술 enum은 타입별 domain으로 분리했다. FINALE_PAYOFF나 AMBIENT/FOCUS의 서로 다른 타입 간 동일 표기를 영구 ID 중복으로 오검출하지 않는다. 이 분리는 문자열 Alias가 아니다.

## 5. Review·폐기·미승인 후보의 정확 문자열

다음 표는 이번 인입 대장의 상태이며 신규 승인 요청 또는 Runtime 등록이 아니다. 기존 승인 항목 전문과 전체 1,251개 목록은 local canon-source-ledger.json 및 기존 승인 대장에 보존돼 있다.

| exact 문자열 | 종류 | 상태 |
| --- | --- | --- |
| CHO_C02_B_STYLE_E | Choice | Tombstone |
| CHO_C02_B_STYLE_F | Choice | CurrentTargetReview |
| CHO_C02_B_STYLE_I | Choice | Tombstone |
| CHO_C02_B_STYLE_T | Choice | CurrentTargetReview |
| CHO_C02_C_STYLE_E | Choice | CurrentTargetReview |
| CHO_C02_C_STYLE_I | Choice | CurrentTargetReview |
| CHO_C02_C_STYLE_J | Choice | Tombstone |
| CHO_C02_C_STYLE_P | Choice | Tombstone |
| SET_C02_B_STYLE_EI | ChoiceSet | Tombstone |
| SET_C02_B_STYLE_TF | ChoiceSet | CurrentTargetReview |
| SET_C02_C_STYLE_EI | ChoiceSet | CurrentTargetReview |
| SET_C02_C_STYLE_JP | ChoiceSet | Tombstone |
| JOB_ALCHEMIST | Job | CurrentTargetReview |
| JOB_INVENTOR | Job | Tombstone |
| N_C02_RECONVERGE_90 | Node | Tombstone |
| PAYOFF_C20_ALCHEMIST_A | Payoff | CurrentTargetReview |
| PAYOFF_C20_INVENTOR_A | Payoff | Tombstone |
| PAYOFF_SET_C20_SLOT_1 | PayoffSet | CurrentTargetReview |
| OP_C02_B_ADD_JOB | ResultOperation | Tombstone |
| OP_C02_B_STYLE_E | ResultOperation | Tombstone |
| OP_C02_B_STYLE_F | ResultOperation | CurrentTargetReview |
| OP_C02_B_STYLE_I | ResultOperation | Tombstone |
| OP_C02_B_STYLE_T | ResultOperation | CurrentTargetReview |
| OP_C02_C_STYLE_E | ResultOperation | CurrentTargetReview |
| OP_C02_C_STYLE_I | ResultOperation | CurrentTargetReview |
| OP_C02_C_STYLE_J | ResultOperation | Tombstone |
| OP_C02_C_STYLE_P | ResultOperation | Tombstone |
| OP_C02_D_ADD_JOB | ResultOperation | Tombstone |
| REVEAL_C03_PATH_GLYPH | StoryReveal | Candidate |
| REVEAL_C04_OUTSIDER_WARNING | StoryReveal | Candidate |
| REVEAL_C06_DAMAGED_LEDGER_CONFIRMED | StoryReveal | Candidate |
| REVEAL_C07_NAME_PLATE_DELIBERATELY_GROUND | StoryReveal | Candidate |
| REVEAL_C10_CONFLICTING_FIELD_NOTES | StoryReveal | Candidate |
| REVEAL_C11_RECORD_ORDER_ANOMALY | StoryReveal | Candidate |
| REVEAL_C12_HE_STAYED_BEHIND | StoryReveal | Candidate |
| REVEAL_C14_CURRENT_RECORD_THEFT_CONFIRMED | StoryReveal | Candidate |
| REVEAL_C15_POST_RETURN_SIGHTINGS_RECORDED | StoryReveal | Candidate |
| REVEAL_C16_SCAPEGOAT_PHRASE_RECORDED | StoryReveal | Candidate |
| REVEAL_C17_BLAME_PRECEDES_PROBLEM_SOLVING | StoryReveal | Candidate |
| FLAG_STORY_C18_SELF_PROOF_PRESSURE | WorldFlag | Candidate |

## 6. 다음 같은 동기화 묶음에서 처리할 것

1. 13건의 대장 미해결 참조와 C01 local ID의 출처를 회수한다. 승인된 ID를 새 후보로 다시 만들지 않는다.
2. C01은 책임의 의미를 기준으로 exact Choice·Set·Operation·Result·Branch Memory 연결을 정리한다. 화면의 1/2 순번으로 A/B를 교환하지 않는다.
3. C02는 기존 승인 지도자·전령 Job Operation과 최신 책임/축을 연결하되, 옛 Operation 문자열에 새 의미를 덮지 않는다.
4. checked staging/import와 Schema2 장소 처리 기반을 독립 단위로 준비한다.
5. 새 C01/C02를 각각 검증하고 기존 Save14의 의미 호환·실제 필요한 이행을 검사한다.
6. 현재 Catalog 전체의 관련 ERROR와 미해소 조건이 닫힌 뒤 본편 적용을 판단한다.

이번 도구 준비를 A 전체 PASS로 쓰거나 C02를 검사에서 제외해 오류0을 만들지 않는다. 소스·정본 근거로 결정 가능한 일반 구현은 위임 범위에서 진행한다. 끝까지 남는 정확 ID/설계 의미 공백만 별도 Canon Handoff Gap으로 보고한다.

## 7. 수정 파일과 실행 재현

Editor 도구:
- Assets/_UDT3/Scripts/Editor/StableIdRegistryValidation.cs
- Assets/_UDT3/Scripts/Editor/StableIdRegistryProjectScan.cs
- Assets/_UDT3/Scripts/Editor/StableIdRegistrySelfTest.cs
- Assets/_UDT3/Scripts/Editor/StableIdRegistryAudit.cs

데이터와 실행 도구:
- Tools/RegistryValidation_20261006/canon-source-ledger.json
- Tools/RegistryValidation_20261006/semantic-targets.json
- Tools/RegistryValidation_20261006/verify-source-provenance.py
- Tools/Run-RegistryValidationAudit.ps1

실제 실행:
```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File Tools/Run-RegistryValidationAudit.ps1 -EvidenceDirectory D:/unity/project/UDT3/UDT3/Tools/RegistryValidation_20261006/audit-02
```

재실행은 이전 evidence를 덮어쓰지 않는 새 폴더를 지정한다. runner가 원본/격리 경로·회사/제품명·잠금·복사 해시·Owner 저장·원본 source 전후를 확인한다. 위 audit-02 경로는 이미 사용된 근거이므로 다시 지정해 덮어쓰면 안 된다.

Local 상세 근거: D:/unity/project/UDT3/UDT3/Tools/RegistryValidation_20261006. 최종 로그는 audit-02/registry-validation.log, 구조화 결과는 registry-report.json, 실행 요약은 runner-summary.json이다. 아래에 검수 전문을 별도 하위 페이지로 보존한다.

## 8. Owner 플레이

이번 변경은 Editor 검증 기반이라 게임 화면과 선택 흐름에 변화가 없다. 지금 Owner에게 추가 플레이를 요구하지 않는다. 새 정본 C01/C02와 생활 복귀의 자동·Unity 실행 검수를 완료한 뒤 첫 통합 플레이 항목을 정리한다.

전체 실행 기준: <mention-page url="https://app.notion.com/p/3f05072731a78193806bfd25d95ec996"/>.

