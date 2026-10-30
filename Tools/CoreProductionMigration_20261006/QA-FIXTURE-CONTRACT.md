# W4 migration QA implementation contract

This describes prepared checks, not executed PASS. Root alone launches the guarded disposable Unity project.

Entry: `UDT3.EditorTools.CoreProductionMigrationAudit.Execute`.

Arguments: `-registryEvidence <run>/current-regression` and `-coreMigrationEvidenceDirectory <run>/migration`. The latter directory must not already exist. Both are under the same dedicated `Tools/CoreProductionMigration_20261006/audit-N` evidence run, outside the disposable project. Owner saves are neither inputs nor destinations.

The outer runner executes latest C01/C02 and existing regressions before new Assets are created, restores original legacy Asset bytes, prepares current Assets, then explicitly promotes current Catalog references. This migration audit performs no AssetDatabase save, legacy builder rebuild, scene mutation, Unity launch or Notion write. It reads the external before-promotion 14/12-route reports separately from actual promoted-reference assertions.

Prepared matrix: 30 migration fixtures, 11 old structural versions, 6 matching Schema1 resume controls, 16 rejection probes and 9 migrated followup paths. These numbers may change if execution reveals a real boundary that needs another probe; reported counts come from actual output, not this plan.

| Input group | Cases | Expected semantic handling |
|---|---:|---|
| Early empty Save14 | 1 | Clean current opening with preserved unrelated state |
| Actual local C01 A/J and B/S | 4 | Incomplete: preserve Job and archive old Style, rewind current Style anchor. Complete: preserve raw Memory/completion and archive stale Style only |
| Actual local C01 C/P | 1 | Preserve matching Job/Style tuples, show current action from its option destination |
| Actual local C02 B Guardian / D Inventor | 2 | Archive changed Job; restart clean C02 opening |
| Synthetic completed local C02 tuples | 2 | Preserve raw completed history; archive obsolete Job. Foundation never implemented completion, so these are not actual historical runtime completion fixtures |
| Synthetic intermediate C02 B Leader E/I / C Trader J/P | 4 | Incomplete: preserve compatible Job, archive stale Style, rewind current Style anchor. Complete: preserve raw history, exclude stale Style from counts |
| Synthetic Save14 current-looking C02 A/J and D/P | 2 | With no content receipt, preserve exact tuples but re-show the current authored action, clear prior depth/result staging |
| Exact current Save15 with actual Basic confirmation | 1 | Content receipt makes migration a no-op; preserve exact current action/depth |
| Unknown event sentinels | 2 | Do not infer graph/history semantics. Global exact retired Inventor policy archives raw Job without renaming it to Alchemist; unknown Style remains raw/current |
| Genuine old field sets Save3 through Save13 | 11 | Existing structural chain followed by current content reconcile, with old missing history remaining unknown |

All rows verify deterministic actual save/load/save and second-run idempotence. Known-event rows preserve full Player/NPC/Life/routine/absence/seed/date state, full raw Memory and completion stores. Raw Job and Style receipts must remain byte-equivalent in either current or historical arrays. Current Style counts must equal surviving observations. Read-only owned runner binding must cause neither checkpoint nor Node operation replay. Nine incomplete paths then select/continue actual current content to verify that archives do not block a fresh current Style/Job and that completion is written once.

The rejection matrix includes null/duplicate/unsupported definitions, inconsistent active Job or Style provenance, completion without raw Memory, a missing current Style anchor, missing prior structural upgrade, a forged current-content receipt carrying obsolete Style, duplicate current evidence and Save15 receipt smuggling into Save14. Four additional failures cover invalid PlayerName before old-meaning mutation, stamped active Style or responsibility differing from current evidence, and a stamped Style total differing from current observations. Expected rejection uses pure APIs, so deliberate invalid input does not create a Unity Error log. Complete planning must finish before archive/node/count/receipt mutations.

A target-version receipt prevents a repeated rewind but does not bless corrupted later saved state. Known stamped positions are validated without mutation. Only `PreserveCompletedHistory` completion receipts exempt the deliberately retained old active Job/Style tuple, while the completed Node/Memory pair is still checked. Stamped Style counts must contain every existing canonical side exactly once and equal surviving current observations. Historical observations are excluded. Unstamped legacy migration continues its explicit post-plan count rebuild; stamped inconsistencies are rejected without repair.

Canonical references: Notion 11-4-Q-G (`3f15072731a78193addde7778b342ffd`) was read freshly, as was Save15 v0.1 REVIEW (`3f05072731a781d0a357d7f0fd81dafe`). REVIEW examples are not treated as previously implemented runtime behavior. C08, C20, EndingSnapshot, full-world migration and dialogue cursor persistence are explicitly outside these checks. W5 graphical presentation and life integration remain separate.

Reports: `migration/core-production-migration-report.json`, `migration/CORE-PRODUCTION-MIGRATION-REPORT.md`, plus preserved before/after/roundtrip fixture JSON under `migration/fixtures/`. Automatic followup checkpoints are named separately; they do not claim automatic ordinary-node or line-cursor saves.
