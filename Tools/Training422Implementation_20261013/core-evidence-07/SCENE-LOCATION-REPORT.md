# Schema2 장소 조회·진단 검증 결과

승인 규칙: Node의 명시 장소 우선 → Event 대표 장소 fallback → 둘 다 없으면 Canon Gap. 이번 단계는 데이터 metadata·공통 조회·읽기 진단 준비이며 현행 장소를 추측하지 않았다.

| 항목 | 결과 |
| --- | --- |
| 새 장소 기능 자체 검사 | 145 PASS |
| 지원 legacy / 현재 content schema | 1 / 2 |
| 현재 노드 / 장소 ERROR / 장소 GAP | 45 / 0 / 45 |
| SaveVersion / 이 legacy audit의 Import 권한 | 16 / HOLD |

현재45개 장소 GAP은 위치별 진단이며 미확정45개의 신규 Location ID를 뜻하지 않는다. 기존 Registry ERROR20/GAP24와는 검사 범위가 다르므로 합산하지 않는다. background/연출 소비와 실제 Node 장소 배치는 후속 콘텐츠 연결 범위다.

## 현재 장소 진단 전문

| Event | Node | Schema/content | resolved/source | Location | 설명 |
| --- | --- | --- | --- | --- | --- |
| EV_CORE_C01 | N_C01_OPEN_00 | 1/1 | False/None |  | Canon Handoff Gap: Node and Event locations are both empty. |
| EV_CORE_C01 | N_C01_SIGNAL_01 | 1/1 | False/None |  | Canon Handoff Gap: Node and Event locations are both empty. |
| EV_CORE_C01 | N_C01_AUTONOMY_02 | 1/1 | False/None |  | Canon Handoff Gap: Node and Event locations are both empty. |
| EV_CORE_C01 | N_C01_RESP_03 | 1/1 | False/None |  | Canon Handoff Gap: Node and Event locations are both empty. |
| EV_CORE_C01 | N_C01_A_APPROACH | 1/1 | False/None |  | Canon Handoff Gap: Node and Event locations are both empty. |
| EV_CORE_C01 | N_C01_B_APPROACH | 1/1 | False/None |  | Canon Handoff Gap: Node and Event locations are both empty. |
| EV_CORE_C01 | N_C01_C_APPROACH | 1/1 | False/None |  | Canon Handoff Gap: Node and Event locations are both empty. |
| EV_CORE_C01 | N_C01_D_APPROACH | 1/1 | False/None |  | Canon Handoff Gap: Node and Event locations are both empty. |
| EV_CORE_C01 | N_C01_A_STYLE | 1/1 | False/None |  | Canon Handoff Gap: Node and Event locations are both empty. |
| EV_CORE_C01 | N_C01_B_STYLE | 1/1 | False/None |  | Canon Handoff Gap: Node and Event locations are both empty. |
| EV_CORE_C01 | N_C01_C_STYLE | 1/1 | False/None |  | Canon Handoff Gap: Node and Event locations are both empty. |
| EV_CORE_C01 | N_C01_D_STYLE | 1/1 | False/None |  | Canon Handoff Gap: Node and Event locations are both empty. |
| EV_CORE_C01 | N_C01_A_STYLE_RESULT | 1/1 | False/None |  | Canon Handoff Gap: Node and Event locations are both empty. |
| EV_CORE_C01 | N_C01_A_BASIC_GATE | 1/1 | False/None |  | Canon Handoff Gap: Node and Event locations are both empty. |
| EV_CORE_C01 | N_C01_B_BASIC_GATE | 1/1 | False/None |  | Canon Handoff Gap: Node and Event locations are both empty. |
| EV_CORE_C01 | N_C01_C_EXECUTE | 1/1 | False/None |  | Canon Handoff Gap: Node and Event locations are both empty. |
| EV_CORE_C01 | N_C01_C_RESULT | 1/1 | False/None |  | Canon Handoff Gap: Node and Event locations are both empty. |
| EV_CORE_C01 | N_C01_D_EXECUTE | 1/1 | False/None |  | Canon Handoff Gap: Node and Event locations are both empty. |
| EV_CORE_C01 | N_C01_D_RESULT | 1/1 | False/None |  | Canon Handoff Gap: Node and Event locations are both empty. |
| EV_CORE_C01 | N_C01_A_BASIC_ACTION | 1/1 | False/None |  | Canon Handoff Gap: Node and Event locations are both empty. |
| EV_CORE_C01 | N_C01_A_RESULT_BASIC_SKIPPED | 1/1 | False/None |  | Canon Handoff Gap: Node and Event locations are both empty. |
| EV_CORE_C01 | N_C01_B_BASIC_ACTION | 1/1 | False/None |  | Canon Handoff Gap: Node and Event locations are both empty. |
| EV_CORE_C01 | N_C01_B_RESULT_STYLE_ONLY | 1/1 | False/None |  | Canon Handoff Gap: Node and Event locations are both empty. |
| EV_CORE_C01 | N_C01_A_DEEP_GATE | 1/1 | False/None |  | Canon Handoff Gap: Node and Event locations are both empty. |
| EV_CORE_C01 | N_C01_A_DEEP_ACTION | 1/1 | False/None |  | Canon Handoff Gap: Node and Event locations are both empty. |
| EV_CORE_C01 | N_C01_A_RESULT_BASIC | 1/1 | False/None |  | Canon Handoff Gap: Node and Event locations are both empty. |
| EV_CORE_C01 | N_C01_A_RESULT_DEEP | 1/1 | False/None |  | Canon Handoff Gap: Node and Event locations are both empty. |
| EV_CORE_C01 | N_C01_RECOVERY_00 | 1/1 | False/None |  | Canon Handoff Gap: Node and Event locations are both empty. |
| EV_CORE_C01 | N_C01_NAME_00 | 1/1 | False/None |  | Canon Handoff Gap: Node and Event locations are both empty. |
| EV_CORE_C01 | N_C01_COMPLETE | 1/1 | False/None |  | Canon Handoff Gap: Node and Event locations are both empty. |
| EV_CORE_C01 | N_C01_B_RESULT_BASIC | 1/1 | False/None |  | Canon Handoff Gap: Node and Event locations are both empty. |
| EV_CORE_C02 | N_C02_OPEN_00 | 1/1 | False/None |  | Canon Handoff Gap: Node and Event locations are both empty. |
| EV_CORE_C02 | N_C02_ASSIGN_01 | 1/1 | False/None |  | Canon Handoff Gap: Node and Event locations are both empty. |
| EV_CORE_C02 | N_C02_STATE_02 | 1/1 | False/None |  | Canon Handoff Gap: Node and Event locations are both empty. |
| EV_CORE_C02 | N_C02_VISUAL_SEED_03 | 1/1 | False/None |  | Canon Handoff Gap: Node and Event locations are both empty. |
| EV_CORE_C02 | N_C02_RESP_04 | 1/1 | False/None |  | Canon Handoff Gap: Node and Event locations are both empty. |
| EV_CORE_C02 | N_C02_A_ENTER | 1/1 | False/None |  | Canon Handoff Gap: Node and Event locations are both empty. |
| EV_CORE_C02 | N_C02_A_STYLE | 1/1 | False/None |  | Canon Handoff Gap: Node and Event locations are both empty. |
| EV_CORE_C02 | N_C02_B_ENTER | 1/1 | False/None |  | Canon Handoff Gap: Node and Event locations are both empty. |
| EV_CORE_C02 | N_C02_B_STYLE | 1/1 | False/None |  | Canon Handoff Gap: Node and Event locations are both empty. |
| EV_CORE_C02 | N_C02_C_ENTER | 1/1 | False/None |  | Canon Handoff Gap: Node and Event locations are both empty. |
| EV_CORE_C02 | N_C02_C_STYLE | 1/1 | False/None |  | Canon Handoff Gap: Node and Event locations are both empty. |
| EV_CORE_C02 | N_C02_D_ENTER | 1/1 | False/None |  | Canon Handoff Gap: Node and Event locations are both empty. |
| EV_CORE_C02 | N_C02_D_STYLE | 1/1 | False/None |  | Canon Handoff Gap: Node and Event locations are both empty. |
| EV_CORE_C02 | N_C02_RECONVERGE_90 | 1/1 | False/None |  | Canon Handoff Gap: Node and Event locations are both empty. |

## 실제 Core Asset 읽기 SHA

| Asset | SHA-256 |
| --- | --- |
| Assets/_UDT3/Data/CoreEvents/C01_Test.asset | bf75042ad31c7184e5b224c30a8318ccf3dfaa130b53ad0bca3fd41f4eaf3435 |
| Assets/_UDT3/Data/CoreEvents/C02_Test.asset | aa3c543ec76e3852a2da208bb36f4a3d8cbff9e4624e41b99ef5cefa1439c440 |

## 검수 경계

READ_ONLY: current location audit does not invoke builders, SaveAssets or Registry writes.

Existing C02 responsibility audit runs later in this isolated project only. It rebuilds the isolated C02 fixture and covers legacy C01 7 routes/C02 4 branches/disk resume.

No current Node/Event place was backfilled. No visual background consumer, new Core graph, Canon ID adoption, Save migration or Owner UI play was completed.
