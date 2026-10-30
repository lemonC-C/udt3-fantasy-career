# Core Production Migration Audit

Status: CORE_PRODUCTION_MIGRATION_PASS / Save15 / 1935 assertions.

New detached synthetic Save3-Save15 fixtures only. No Owner save is loaded or written. All audit disk files stay in the explicit fresh external evidence directory, outside production Assets and Owner save directories.

C01 legacy choices and C02 Foundation responsibility histories are generated using preserved local Schema1 definitions. C02 Foundation has no completion implementation: completed raw-history cases and intermediate B E/I / C J/P cases are explicitly synthetic, not actual Owner histories or previously implemented completion.

Raw EventMemory, completed events and old active snapshots are preserved. Obsolete Job/Style source records move verbatim to distinct history arrays, outside current counts and duplicate guards. IDs are never translated between axes/jobs.

| Fixture | Input class | Version | Strategy | Current Job/Style | Archived Job/Style | Resume | Followup |
|---|---|---|---|---|---|---|---|
| EARLY_EMPTY_V14 | LOCAL_LEGACY_EMPTY | 14→15 | RestartCleanOpening | 0/0 | 0/0 | True | False |
| C01_A_OLD_METHOD_ACTIVE | LOCAL_SCHEMA1_RUNTIME_GENERATED | 14→15 | PreserveResponsibilityAtStyle | 1/0 | 0/1 | True | True |
| C01_A_OLD_METHOD_COMPLETED | LOCAL_SCHEMA1_RUNTIME_GENERATED | 14→15 | PreserveCompletedHistory | 1/0 | 0/1 | True | False |
| C01_B_OLD_METHOD_ACTIVE | LOCAL_SCHEMA1_RUNTIME_GENERATED | 14→15 | PreserveResponsibilityAtStyle | 1/0 | 0/1 | True | True |
| C01_B_OLD_METHOD_COMPLETED | LOCAL_SCHEMA1_RUNTIME_GENERATED | 14→15 | PreserveCompletedHistory | 1/0 | 0/1 | True | False |
| C01_C_COMPATIBLE_P_ACTIVE | LOCAL_SCHEMA1_RUNTIME_GENERATED | 14→15 | PreserveStyleAtCurrentAction | 1/1 | 0/0 | True | True |
| C02_B_LOCAL_JOB_ACTIVE | LOCAL_SCHEMA1_FOUNDATION_RUNTIME_GENERATED | 14→15 | RestartCleanOpening | 0/0 | 1/0 | True | True |
| C02_B_LOCAL_JOB_RAW_COMPLETED | SYNTHETIC_COMPLETION_WITH_LOCAL_FOUNDATION_TUPLE | 14→15 | PreserveCompletedHistory | 0/0 | 1/0 | True | False |
| C02_D_LOCAL_JOB_ACTIVE | LOCAL_SCHEMA1_FOUNDATION_RUNTIME_GENERATED | 14→15 | RestartCleanOpening | 0/0 | 1/0 | True | True |
| C02_D_LOCAL_JOB_RAW_COMPLETED | SYNTHETIC_COMPLETION_WITH_LOCAL_FOUNDATION_TUPLE | 14→15 | PreserveCompletedHistory | 0/0 | 1/0 | True | False |
| C02_B_INTERMEDIATE_METHOD_ACTIVE | SYNTHETIC_DOCUMENT_INTERMEDIATE_TUPLE | 14→15 | PreserveResponsibilityAtStyle | 1/0 | 0/1 | True | True |
| C02_B_INTERMEDIATE_METHOD_COMPLETED | SYNTHETIC_DOCUMENT_INTERMEDIATE_TUPLE | 14→15 | PreserveCompletedHistory | 1/0 | 0/1 | True | False |
| C02_C_INTERMEDIATE_METHOD_ACTIVE | SYNTHETIC_DOCUMENT_INTERMEDIATE_TUPLE | 14→15 | PreserveResponsibilityAtStyle | 1/0 | 0/1 | True | True |
| C02_C_INTERMEDIATE_METHOD_COMPLETED | SYNTHETIC_DOCUMENT_INTERMEDIATE_TUPLE | 14→15 | PreserveCompletedHistory | 1/0 | 0/1 | True | False |
| C02_A_CURRENT_TUPLE_V14 | SYNTHETIC_V14_CURRENT_LOOKING_TUPLE_NO_RECEIPT | 14→15 | PreserveStyleAtCurrentAction | 1/1 | 0/0 | True | True |
| C02_D_CURRENT_TUPLE_V14 | SYNTHETIC_V14_CURRENT_LOOKING_TUPLE_NO_RECEIPT | 14→15 | PreserveStyleAtCurrentAction | 1/1 | 0/0 | True | True |
| EXACT_CURRENT_SAVE15_POSITION | CURRENT_RUNTIME_GENERATED | 15→15 | CurrentFreshOpening | 1/1 | 0/0 | True | False |
| UNKNOWN_EVENT_RAW_PRESERVED | SYNTHETIC_OPAQUE_UNIMPLEMENTED_EVENT_SENTINEL | 14→15 | UNKNOWN_EVENT_NOT_INTERPRETED | 1/1 | 0/0 | False | False |
| GLOBAL_RETIRED_INVENTOR_RAW | SYNTHETIC_OPAQUE_UNIMPLEMENTED_EVENT_SENTINEL | 14→15 | UNKNOWN_EVENT_NOT_INTERPRETED | 0/1 | 1/0 | False | False |
| STRUCTURAL_LEGACY_V3 | SYNTHETIC_GENUINE_OLD_FIELD_SET | 3→15 | RestartCleanOpening | 0/0 | 0/0 | False | False |
| STRUCTURAL_LEGACY_V4 | SYNTHETIC_GENUINE_OLD_FIELD_SET | 4→15 | RestartCleanOpening | 0/0 | 0/0 | False | False |
| STRUCTURAL_LEGACY_V5 | SYNTHETIC_GENUINE_OLD_FIELD_SET | 5→15 | RestartCleanOpening | 0/0 | 0/0 | False | False |
| STRUCTURAL_LEGACY_V6 | SYNTHETIC_GENUINE_OLD_FIELD_SET | 6→15 | RestartCleanOpening | 0/0 | 0/0 | False | False |
| STRUCTURAL_LEGACY_V7 | SYNTHETIC_GENUINE_OLD_FIELD_SET | 7→15 | RestartCleanOpening | 0/0 | 0/0 | False | False |
| STRUCTURAL_LEGACY_V8 | SYNTHETIC_GENUINE_OLD_FIELD_SET | 8→15 | RestartCleanOpening | 0/0 | 0/0 | False | False |
| STRUCTURAL_LEGACY_V9 | SYNTHETIC_GENUINE_OLD_FIELD_SET | 9→15 | RestartCleanOpening | 0/0 | 0/0 | False | False |
| STRUCTURAL_LEGACY_V10 | SYNTHETIC_GENUINE_OLD_FIELD_SET | 10→15 | RestartCleanOpening | 0/0 | 0/0 | False | False |
| STRUCTURAL_LEGACY_V11 | SYNTHETIC_GENUINE_OLD_FIELD_SET | 11→15 | RestartCleanOpening | 0/0 | 0/0 | False | False |
| STRUCTURAL_LEGACY_V12 | SYNTHETIC_GENUINE_OLD_FIELD_SET | 12→15 | RestartCleanOpening | 0/0 | 0/0 | False | False |
| STRUCTURAL_LEGACY_V13 | SYNTHETIC_GENUINE_OLD_FIELD_SET | 13→15 | RestartCleanOpening | 0/0 | 0/0 | False | False |

Every listed fixture passed second-run idempotence and actual save/load/save determinism. Unknown sentinels have no implemented graph and therefore no graph-resume claim.

| Rejection | Reason | State unchanged |
|---|---|---|
| NULL_DEFINITIONS | Saved state and current definitions are required. | True |
| NULL_DEFINITION_ENTRY | The definition list contains a null entry. | True |
| DUPLICATE_CURRENT_EVENT | Current definitions have an empty/duplicate event or invalid content version. | True |
| UNSUPPORTED_SCHEMA | A definition uses an unsupported content schema version. | True |
| ACTIVE_JOB_RECEIPT_MISMATCH | Active responsibility/job staging does not match its raw job receipt. | True |
| ACTIVE_STYLE_WITHOUT_RECEIPT | Active style staging is missing its raw observation receipt. | True |
| COMPLETION_WITHOUT_RAW_MEMORY | Completion and historical event memory do not agree for EV_CORE_C01. | True |
| NO_UNIQUE_CURRENT_STYLE_ANCHOR | A preserved responsibility requires exactly one current Style anchor. | True |
| STRUCTURAL_UPGRADE_REQUIRED_FIRST | Save15 Core history envelope or active event identity is invalid. | True |
| CURRENT_RECEIPT_WITH_INCOMPATIBLE_OBSERVATION | A versioned current-content receipt contains incompatible current evidence for EV_CORE_C01. | True |
| DUPLICATE_CURRENT_RAW_RECEIPT | Save15 Core history envelope or active event identity is invalid. | True |
| INVALID_PLAYER_BEFORE_OLD_MEANING_MIGRATION | Save15 Core history envelope or active event identity is invalid. | True |
| STAMPED_ACTIVE_STYLE_RECEIPT_MISMATCH | Stamped active style staging differs from its current observation receipt. | True |
| STAMPED_ACTIVE_RESPONSIBILITY_RECEIPT_MISMATCH | Stamped active responsibility/job staging differs from its current job receipt. | True |
| STAMPED_STYLE_AGGREGATE_DIVERGENCE | Stamped current style counts differ from current observation totals. | True |
| OLD_VERSION_SAVE15_RECEIPT_SMUGGLING | Older envelope rejects nonempty new receipt/archive payload. | True |

The outer guarded runner executes latest 14 C01 and 12 C02 canonical routes plus legacy regressions before actual Asset promotion. This audit reads that external evidence and separately checks promoted references and migration; it never rebuilds legacy Assets. Automatic confirmations and manual audit snapshots retain their separate labels in current-regression evidence.

Limitations: No implemented C08, C20 or EndingSnapshot migration is claimed. Unknown-event sentinels test preservation only. UI graphical timing, dialogue cursor persistence, life scheduling and Owner-save field inspection are separate W5 checks.
