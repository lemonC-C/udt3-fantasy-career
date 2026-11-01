CoreGrowthPatch / delegated prepolish development policy / 2026-11-01

Candidate files only. No production or clone edit and no Unity execution by this agent.

Install Assets subtree over current production/owned clone only after root review.
Existing FirstYearV1.json must stay byte-identical:
7024058ca2f83a81cf2e225f4ea22950ee09bbc54c05e72d9f44d09e463b12f5
New FullGameV2.json pinned SHA-256:
15b2128cb3d13c23d1bbf4d9a5870c8dba0437f7371ca19142eb4dc5dbf9039c

Definitions
- TryLoad(out definition,out reason): newest V2 for new Save26 entry.
- TryLoad(version,hash,out definition,out reason): pinned V1 or V2 only.
- TryParsePinned accepts either exact pinned source, rejects byte mutation.
- Branch/Route/FrozenRoute BaseXp derives from the three existing amount rows.
- V1 raw definition, first-year16vectors/48routes, existing serialized ledger1
  fields and all pending/paid receipts are preserved. No new FrozenRoute field.
- Save25 new-entry helper keeps V1; Save26 new-entry helper uses V2.
- Existing frozen entry controls its own policy at resume/completion, even inSave26.

Required migration hook, owned by root:
  CoreXpRewardService.PreserveUnsupportedLegacyActive(this);
Call once in genuine Save25 -> Save26 migration BEFORE changing saveVersion.
It preserves pendingV1 entries/positive receipts and marks unquoted old completed/
actually-entered active Core as zero-reward legacy exclusions. A clean initial
placeholder is not marked entered. Do not invoke as a generic per-frame rule.

New C05-C18 policy
- Existing authored responsibility/used gate selects three explicit related stats.
- Per-event base18/24/30/36/42, BASIC replaces0 with6/8/10/12/14,
  DEEP replaces BASIC with12/16/20/24/28. No new gates or diagnostic choices.
- All18Core/72responsibilities/242legal method-ending rows from actual content.
- NONE144/BASIC74/DEEP24; aggregate8040 across mutually exclusive fixtures.
- One-run base-only total516, actual-depth opportunity cap782, not a play forecast.
- C19/C20 absent from this XP definition and remain non-diagnostic XP0.
- New vectors are this delegated development policy, not historical Owner approval.

Evidence and reproduction
  python build_resource.py
  python independent_verify.py
Static independent check currently PASS11,029; source and before/after growth bounds.
Read Review/prepolish_completion_20261101/core-growth/full-game-vectors.json for
actual source responsibility text, rationale, source hashes and annual budgets.

Owned actual-runner audit prepared for root, not executed here:
  python build_audit.py
Install both Tests/PrepolishCoreXpAudit*.cs files into owned clone Editor directory,
with fresh unique meta GUIDs, then execute:
  UDT3.EditorTools.PrepolishCoreXpAudit.Execute
It covers242actual runner routes at syntheticstat70, exact payment, current life
baseline, JSON/resume/duplicate/ACK; V1 saved-entry completion and positive receipt,
mixed V1/V2 history restore, synthetic prior unsupportedC05 zero reward migration,
and mandatory first combat0XP/Gold policy regression.
The compatibility audit reads only the previous audit's two owned artifacts:
  D:/unity/project/UDT3/Review/core_xp_apply_20261031/frozen-entry-fixture.json
  D:/unity/project/UDT3/Review/core_xp_apply_20261031/pending-reward-fixture.json
These files are never rewritten. No actual Owner save read/write.

After actual execution:
  python independent_verify.py --engine D:/unity/project/UDT3/Review/prepolish_completion_20261101/core-growth/grant-paths.json
Do not mark engine/native UI or natural five-year gameplay PASS from static data.
