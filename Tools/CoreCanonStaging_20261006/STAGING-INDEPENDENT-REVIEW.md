# Checked Core Staging 독립 코드 검토 — 2026-10-06

상태: **보완판 독립 재검토 완료 — A~D 해결 확인**. Editor 전용 선언 manifest의 정적 수용 검사에 한정한 검토다. Runtime receipt·디스크 Save exactly once·C19/C20·원고 import 완료를 판정하지 않는다. 코드/Runtime/데이터/Save/Notion을 수정하지 않았다. 아래 초기 발견 기록은 이력으로 보존하며, 최종 결론은 6~8절을 따른다.

## 1. 읽은 파일과 범위

- `Assets/_UDT3/Scripts/Editor/CoreCanonStagingValidation.cs`
- `Assets/_UDT3/Scripts/Editor/CoreCanonStagingSelfTest.cs`
- `Assets/_UDT3/Scripts/Editor/StableIdRegistryValidation.cs`
- `Assets/_UDT3/Scripts/Runtime/CoreEventRunner.cs`
- `Assets/_UDT3/Scripts/State/ActiveCoreEventState.cs`
- `Tools/CoreCanonStaging_20261006/STAGING-CONTRACT-REVIEW.md`
- 회수한 C01/C02 LOCKED Runtime Sample과 최신 Style/Result 의미.

검토 중 파일은 병렬 구현 중이므로 아래 행 번호는 초기 보완 전 읽기 판을 가리킨다. 1차 재현 당시 source SHA-256:

- Validation: `36532c791b2f40b825dffa58f8cc33f00ee1f01ad3f7169b456ac19cb28110ab`
- SelfTest: `7035c30fd706c1ca3d47ae9184655d8aa6422cee5e6016247bae8e14248a297e`

PowerShell Add-Type로 세 Editor 파일을 메모리에만 컴파일하고 SelfTest의 private 기술 Fixture factory를 reflection으로 호출했다. 변형은 메모리 DTO에만 적용했다. Positive 기술 Fixture의 이름·승인 라벨은 게임 Canon 승인이 아니다.

## 2. 재현 결과 — 초기 판

```text
baseline_two_responsibilities: accepted=True,errors=0,gaps=0,codes=
arbitrary_meaning_locator: accepted=True,errors=0,gaps=0,codes=
canon_valid_empty_stat_variant: accepted=False,errors=1,gaps=0,codes=STAGING_EXACT_ID_MISSING
canon_same_result_as_stat_variant: accepted=False,errors=1,gaps=0,codes=STAGING_ID_KIND_MISMATCH
same_ids_new_axis_old_proof_unchanged: accepted=True,errors=0,gaps=0,codes=
deep_without_basic: accepted=True,errors=0,gaps=0,codes=
```

## 3. 발견사항과 필요한 경계

### A. 새 의미 승인을 자동 증명하지 않는 선언 검사

초기 `Proof()`는 sourceKey가 source 표에서 resolve되고, locator가 빈 문자열이 아니며, proof.approvalStatus=APPROVED, source.approvalStatus=CURRENT_LOCKED 또는 OWNER_APPROVED이면 통과한다. locator가 실제 원문 항목을 가리키는지, 그 항목이 해당 ID·axis·operation payload를 승인했는지는 검사하지 않는다.

재현 1: event meaningProof.locator를 `THIS_LOCATOR_IS_NOT_IN_THE_VERIFIED_SOURCE`로 바꿔도 PASS.

재현 2: 기존 A Style Choice/Operation ID와 meaningProof를 모두 유지한 채 axis J/P를 S/N으로 바꾸고 options/Operation의 sides/payload도 S/N으로 맞추면 PASS. 승인된 AXIS_SN/STYLE_S/STYLE_N 토큰이 Registry에 존재한다는 사실은 기존 ID에 새 의미를 부여하는 승인이 아니다.

원문 SHA 검사는 sourceKey가 가리키는 파일 bytes의 불변성을 검증한다. 의미의 진실성이나 source approval의 자기 선언을 증명하지 않는다. 이 도구가 원문 항목·정확 tuple을 자동 해석하지 않는다면 출력은 **DECLARED_PROOF_STRUCTURAL_PASS**처럼 선언/구조 검사로 한정하고, “원문 의미 자동 증명 없음”을 limitation에 명시해야 한다. 실제 manifest의 proof 승인 상태는 별도 독립 exact-wiring 검토의 셀 상태에서 파생해야 한다. Root는 이 방향으로 보완 예정이라고 회신했다. 현재 실제 manifest는 미확정 공백 때문에 BLOCKED를 유지해야 한다.

### B. 정상 StatVariant의 빈 값·ResultState 재사용을 거부

초기 347행은 completion.statVariantId를 필수 `StatVariant` kind로 검사한다. C01/C02의 BASE/NONE 완료는 승인 source에서 variant를 빈 값으로 허용하고, BASIC/DEEP은 `RES_*`의 ResultState 값을 variant에도 사용한다.

빈 값은 EXACT_ID_MISSING, `RES_TEST`를 그대로 사용하는 기술 Fixture는 ID_KIND_MISMATCH로 거부됐다. 이는 정본의 정상 데이터에 대한 false ERROR다. 빈 variant는 선택 값으로 두고, 값이 있을 때는 실제 Registry kind/승인 계약을 사용해야 한다. Root는 optional variant와 현실 kind를 보완 예정이라고 회신했다.

### C. 4개 책임 중 2개만 남긴 scope가 PASS

초기 283행은 Responsibility option>=2를 허용하며 Positive 기술 Fixture도 책임 2개다. 코드 limitation이 C01~C18 준비 범위라고 쓰므로 C01/C02의 표준 4-choice 책임 중 일부를 빠뜨린 staging도 PASS로 볼 수 있다.

Source proof만으로 누락의 존재를 자동 발견하지 않으므로 event별 `expectedResponsibilityChoiceIds` exact 4개와 실제 Responsibility options가 같은 집합인지 검사해야 한다. 표시 순번으로 A/B를 추정하지 않는다. Root는 이 검사를 보완 예정이라고 회신했다.

### D. Basic 없이 Deep 진입하는 Graph가 PASS

초기 `Walk()`는 경로의 책임·Job·Style·Result 수만 추적하고 Basic 실제 enabled 경로와 Basic statId를 추적하지 않는다. Style 이후 바로 `STAT_GATE_DEEP`, requiredValue=28, enabled/locked 모두 Result로 가는 기술 Graph가 PASS했다.

일반 Core 계약은 Deep가 Basic 실제 수행 경로에서만 도달하고 같은 Stat을 사용하도록 요구한다. 최소 정적 검사는 Basic의 enabled 경로를 지났는지와 그 statId를 path 상태로 전달해야 한다. Basic의 locked/continue 경로로 Deep를 연결한 경우도 차단해야 한다. 해당 규칙을 이번 도구 범위에서 다루지 않는다면 Deep/Gate profile을 unsupported로 차단하고 PASS 검사 범위에서 명시적으로 제외해야 한다. Runtime receipt 검사와는 별개인 Graph 계약이다.

## 4. 초기 판에서 확인한 보호 장치

- Empty manifest/events/sources/graph를 ERROR로 막는다. 빈 그래프는 PASS하지 않는다.
- Source/Registry/current Asset의 SHA 형식·실제 verified path/hash 누락·불일치를 ERROR로 막는다. meaningProof 자체에 SHA 필드가 없어도 sourceKey→checked source hash 연결로 bytes 검사는 수행된다. 따라서 proof SHA 필드가 없다는 이유만으로 별도 오류를 주장하지 않는다.
- Node/Set/Gate/Operation의 중복·미해결 대상·cycle·unreachable 참조를 검사한다.
- Job/Style Operation의 Event/Choice/key/value와 1-choice/1-operation cardinality를 검사한다.
- Job effect가 선택 전 쓰이거나 다른 Responsibility의 effect를 선택 경로에 붙이면 오류다.
- Node에 Style Operation을 다시 부착하면 STYLE_DOUBLE_CONSUMER 오류다. 각 supported Complete 경로는 책임·Job·primary Style·Result 각 1개를 요구한다.
- CurrentTargetReview/Tombstone/Candidate/Historical/ObservedUnverified ID를 승인값으로 올리지 않는다.
- `liveImportAccepted=false`를 항상 유지한다. 실제 imported Asset, Source schema2, Runtime receipt exactly once, 디스크 Save/Resume PASS를 선언하지 않는다.

## 5. 최종 검토 기준

보완판에서 A~D의 대응을 다시 읽고, 기대 책임 누락/빈 variant/Result variant/Basic-less Deep/반대 Stat Deep/Basic locked 경로 Deep를 재현해야 한다. 출력과 실제 manifest가 독립 source 검토의 미확정 상태를 그대로 유지하는지도 확인한다. 자기 선언 원문 locator의 의미 자동 증명은 도구 기능으로 보고하지 않는다.

1~5절은 initial finding 기록이며 최신 승인이나 Unity 최종 실행 PASS의 증거가 아니다.

## 6. 보완판 재검토 — 완료

보완판을 읽고 원본 파일을 변경하지 않은 PowerShell Add-Type 메모리 컴파일로 SelfTest 전체를 실행했다. **200 assertions PASS**. 별도의 독립 probe 13개를 추가 실행했다. 게임 ID·원고·Asset·manifest·Save는 만들거나 변경하지 않았다. 정상 기술 Fixture의 binding을 새로 만드는 두 Variant probe는 이미 승인된 계약을 가정한 테스트용 Oracle일 뿐, 실제 후보의 승인 절차가 아니다.

재검토 대상 SHA-256:

- StableIdRegistryValidation: `b018705e5e6f56a9431870652a066d7b02073ca39e463f6679d1c96c3503b2e5`
- CoreCanonStagingValidation: `a3e18d17669dce301b0d87c3ea72a9f03790b72e6da5ae1418d8f22da1db92d2`
- CoreCanonStagingSelfTest: `f8ad97788a009845f12697a85cba0081c8f77c9f159cd2b17c835e1873443c33`

| 초기 발견 | 보완 확인 | 최종 판정 |
| --- | --- | --- |
| A. locator/승인 metadata만으로 새 의미가 통과 | 별도 `independentlyApprovedMeaningBindings`를 필수로 요구한다. Event 전체 및 Node/Set/Option/Gate/Operation/Completion/reference 레코드의 canonical SHA가 sourceKey·locator·approvalStatus를 포함해 독립 binding과 같아야 한다. 누락은 GAP, 불일치는 ERROR다. | 해결. 원문 의미 자동 해석은 계속 하지 않는다. |
| B. 정상 빈 Variant/ResultState Variant 거부 | 빈 Variant 허용. 값이 있을 때 Registry의 실제 StatVariant 또는 ResultState domain/승인 상태로 검사한다. | 해결. 정상 두 계약 PASS, Job 등 다른 kind는 BLOCKED. |
| C. 책임 2개만 남은 그래프가 통과 | expectedResponsibilityChoiceIds는 exact unique 4개이며 실제 Responsibility Choice 집합과 같아야 한다. 승인 Branch 4개가 서로 달라야 한다. | 해결. 책임 누락/기대 집합 불일치/Branch 중복 BLOCKED. |
| D. Basic 없이 Deep 진입 | 경로별 BasicPerformedStats와 enabled Gate의 pending Action stage/stat을 추적한다. Basic 실제 Action 수행 후 같은 Stat Deep만 허용하며, enabled Gate가 Action 없이 다른 Gate/Choice/Result/Complete로 가면 오류다. | 해결. 직접 Deep/Basic locked→Deep/다른 Stat Deep/Action 건너뛰기 BLOCKED. |

독립 probe 결과:

```text
CoreCanonStagingSelfTest assertions=200
four_responsibilities_positive: status=DECLARED_PROOF_STRUCTURAL_PASS,accepted=True,live=False,errors=0,gaps=0
missing_independent_binding: status=BLOCKED,accepted=False,live=False,errors=0,gaps=42,codes=STAGING_MEANING_BINDING_UNVERIFIED
arbitrary_meaning_locator: status=BLOCKED,accepted=False,live=False,errors=1,gaps=0,codes=STAGING_MEANING_BINDING_MISMATCH
full_axis_payload_change_old_binding: status=BLOCKED,accepted=False,live=False,errors=6,gaps=0,codes=STAGING_MEANING_BINDING_MISMATCH
empty_stat_variant_approved_fixture: status=DECLARED_PROOF_STRUCTURAL_PASS,accepted=True,live=False,errors=0,gaps=0
result_stat_variant_approved_fixture: status=DECLARED_PROOF_STRUCTURAL_PASS,accepted=True,live=False,errors=0,gaps=0
two_responsibilities_only: status=BLOCKED,accepted=False,live=False,errors=18,gaps=0,codes=STAGING_MEANING_BINDING_MISMATCH|STAGING_RESPONSIBILITY_SCOPE_MISMATCH|STAGING_BRANCH_SCOPE_INVALID|STAGING_EVIDENCE_CHOICE_MISSING|STAGING_NODE_UNREACHABLE|STAGING_SET_UNREACHABLE|STAGING_OPERATION_UNREACHABLE
empty_graph: status=BLOCKED,accepted=False,live=False,errors=33,gaps=0,codes=STAGING_MEANING_BINDING_MISMATCH|STAGING_GRAPH_EMPTY|STAGING_OPENING_MISSING|STAGING_NODE_TARGET_MISSING|STAGING_SET_UNREACHABLE|STAGING_OPERATION_UNREACHABLE
gate_positive: status=DECLARED_PROOF_STRUCTURAL_PASS,accepted=True,live=False,errors=0,gaps=0
deep_without_basic: status=BLOCKED,accepted=False,live=False,errors=5,gaps=0,codes=STAGING_MEANING_BINDING_MISMATCH|STAGING_DEEP_BASIC_REQUIRED
basic_enabled_skips_action: status=BLOCKED,accepted=False,live=False,errors=10,gaps=0,codes=STAGING_MEANING_BINDING_MISMATCH|STAGING_STAT_ACTION_BYPASSED|STAGING_NODE_UNREACHABLE|STAGING_GATE_UNREACHABLE
basic_locked_goes_deep: status=BLOCKED,accepted=False,live=False,errors=6,gaps=0,codes=STAGING_MEANING_BINDING_MISMATCH|STAGING_DEEP_BASIC_REQUIRED
other_stat_deep: status=BLOCKED,accepted=False,live=False,errors=6,gaps=0,codes=STAGING_MEANING_BINDING_MISMATCH|STAGING_DEEP_BASIC_REQUIRED
```

이번 재검토에서 초기 false PASS/false ERROR는 재현되지 않았다. Job/Style 검사는 선택당 Operation cardinality와 모든 terminal path의 Job 1·Style 1 소비를 검사한다. duplicate Job 부착, 다른 책임의 Job effect, Style Operation 노드 재부착은 SelfTest의 negative assertion으로 차단을 확인했다. 이는 정적 Graph 계약의 확인이며 Runtime 재실행 receipt 보장은 아니다.

## 7. 승인/증거 신뢰 경계

`DECLARED_PROOF_STRUCTURAL_PASS`는 독립 exact-mapping 승인 binding을 입력으로 받았을 때 선언과 Graph의 구조가 일치한다는 뜻이다. 현재 후보에서 ComputeBinding을 호출해 얻은 SHA를 승인 Oracle로 복사하면 승인 증거가 생기지 않는다. Oracle 생산자는 최신 source revision·정확 항목·현행 의미 유효성을 별도 검토해야 한다. 검증된 source bytes SHA도 원문 의미를 자동 승인하지 않는다. Source가 갱신되면 동일 sourceKey/locator라는 이유로 과거 의미 binding을 이어 쓰지 않고 독립 검토를 다시 수행해야 한다.

과거 exact ID 승인과 현재 새 의미 승인은 여전히 분리한다. C01 A/B의 과거 Style ID 승인을 회수했다는 사실은 Phase7의 다른 axis/payload로 같은 ID를 바꾸어도 된다는 뜻이 아니다. 실제 manifest의 unresolved proof 및 empty Graph를 승인으로 채우지 않았다.

## 8. 실제 입력과 Root 통합 실행의 상태

실제 staging-manifest는 C01/C02 준비 상태다. 아직 원문 exact tuple·진행 ID 등 Canon Gap이 남아 있으며 nodes/choiceSets가 비어 있고 declared blockers가 존재한다. Root는 실제 independent meaning Oracle을 빈 상태로 유지했다. 이 입력이 BLOCKED되는 것은 검사 도구가 실패한 것이 아니라 미승인 정본 공백을 차단한 결과다.

Root가 전달한 격리 Unity audit-01 결과는 Registry SelfTest 85 + Staging SelfTest 200 = **285 assertions PASS**, CurrentErrors 20 / SourceGaps 24, target 준비 manifest ERROR 50 / GAP 122, `liveImportAccepted=false`다. 이 숫자는 Root 실행 보고를 인용한 것이며 본 검토자가 Unity를 별도로 재실행한 결과는 아니다. 코드/source-recovery/manifest/cache 입력 및 원본 Save 불변 여부는 Root의 통합 evidence가 권위값이다.

독립 최종 결론: **이번 Editor 전용 read-only 선언/구조 검사 보완판에 추가 차단성 코드 결함을 발견하지 않았다. A~D는 해결됐다. 실제 C01/C02 최신 import는 미승인 공백 때문에 BLOCKED이며, Runtime/Save/원고 import를 승인하지 않는다.**
