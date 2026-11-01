NPC callback source supply and checkpoint candidate — 2026-11-02

Integration owner: root. This folder is a candidate only. The child did not run Unity,
change production/clone files, read Owner saves, or inspect a browser profile.

Files to integrate
Assets/_UDT3/Scripts/State/RunCallbackProgressState.cs
Assets/_UDT3/Scripts/State/MemoryState.Callbacks.cs
Assets/_UDT3/Scripts/Runtime/CallbackDefinition.cs
Assets/_UDT3/Scripts/Runtime/CallbackService.cs
Assets/_UDT3/Scripts/Runtime/CallbackSaveEnvelope.cs
Assets/_UDT3/Resources/Callbacks/ApprovedSourceV1.json
CallbackDomainAudit.cs is audit-only: root places it under the owned clone Editor.

RunState integration (root)
1. Existing MemoryState declaration becomes `public partial class MemoryState`.
   Its existing callbackConsumedIds field is reused; never discard old IDs.
2. Add serialized `RunCallbackProgressState callbackProgress`, getter CallbackProgress.
   Fresh state and originalVersion <26 upgrade use CreateEmpty(). Reject a meaningful
   old-version CallbackProgress payload BEFORE upgrade. Save26 state is required.
3. Call CallbackSaveEnvelope.ValidateRaw(json,run,out reason) at both serializer
   boundaries, and CallbackService.ValidateState(run,out reason) for semantics.
   Empty old missing/null checkpoint is accepted; nonempty old checkpoint is rejected.
4. UI after the actual ordinary visit conversation finishes, before its result panel:
   TryBeginForVisit(run,catalog,slot,activityId,out reason). If true, render GetView.
   Advance(run,expectedCallbackId,expectedLineIndex,out reason) completes at the last
   line. Only Complete writes the consumed ID + one completion receipt.
5. For third-plus greeting-only visits, record actual final-line exit with
   TryRecordCompletedGreetingVisit(run,catalog,slot,activityId,greetingId,lastLineIndex,out reason).
   A missing absence or paid activity receipt alone is NEVER meeting evidence.
   The greeting must be an existing matching Resources/VisitGreetings definition,
   with its final line reached, and earlier positive first-conversation evidence.
6. While IsActive is true, lock advancement of activity, plan, calendar, Core, and
   unrelated full-scene transition. Save after mutation. Resume the saved cursor;
   do not choose a newer candidate on restore. Hide the result/next button meanwhile.
   After Complete, retain the visit background and fade in the existing result panel.

External API
GetNextForVisit(run,ActivityPlanCatalog,slot,activityId,out reason) — read-only selector
TryBeginForVisit(...) — creates exactly one active occurrence for this paid visit
GetView(run) — CallbackId/NpcId/Title/SpeakerId/SpeakerName/Text/IsNarration/IsPlayer/
  LineIndex/LineCount/IsLastLine; original exact text, common player-name token expansion
Advance(run,expectedCallbackId,expectedLineIndex,out reason)
Complete(run,expectedCallbackId,expectedLineIndex,out reason) — only at last line
TryRecordCompletedGreetingVisit(...) — idempotent exact same proof
IsActive(run), ValidateState(run,out reason)
CallbackSaveEnvelope.ValidateRaw(json,run,out reason)

Source and authority
Original: Tools/W7WorldConnection_20261007/callback-source-inventory.json, 96 entries,
12 remaining NPCs x8. Original status is SOURCE_INVENTORY_PASS_NOT_RUNTIME_PASS.
Resource preserves all 1,344 original source rows, page/line/file, notices and REVIEW
annotations. 344 main spoken/stage-direction lines are displayable. Four separately
authored alternatives/short repetitions are preserved as deferred variants rather
than concatenated into a contradictory new scene. Gaius content is not replaced.
The source's per-entry REVIEW/proposed-condition warnings remain true; this is a
CURRENT DELEGATED CONSERVATIVE ADAPTATION, not a retrospective individual approval.

Current actual eligibility
Eight callbacks have a direct NPC speaker in the current mandatory Core opening:
IDRO-CB7/C17, BARUCH-CB4/C08, JOANNA-CB4/C02, JOANNA-CB5/C05,
MARTHA-CB4/C04, HURAM-CB4/C07, ETHAN-CB4/C06, RHODA-CB4/C03.
Require completed Core + its actual memory + current content-version migration stamp
CurrentFreshOpening or RestartCleanOpening. PreserveCompletedHistory or mid-Core
migration does not invent witness attendance. Current/absent visit cannot substitute
for the completed visit conversation or greeting proof. RHODA-CB4 allows all four
C03 responsibilities, not only Bard, and preserves the unfilled missing verse.

The other 88 original conditions depend on prior personal/micro/Trust scenes,
current work/urgency/weather/safety, or NPC knowledge not supplied by current runtime.
They stay false until explicit positive evidence exists. Their requiredSceneIds use
EXACT original scene identities. Numbered material quests do not stand in for a
different original Trust Event with the same ordinal. Any multiple Core references
remain conjunctive conservatively until a source contract explicitly separates them.
Unmodeled current facts use FACT_CALLBACK_CONTEXT_<SOURCE_ID> scoped to one paid
visit by ContextFactForOwner(fact,half,slot,activity), e.g. `...@12:0:ACT_VISIT_...`.
An old rainy/safe context can never unlock every future visit. This module does not
manufacture such facts or replay original side effects to obtain them.

No reward duplication
No XP, Gold, familiarity, Trust, Job/Style evidence, calendar advancement, original
scene completion, global/NPC memory-tag grant, or relationship change occurs here.
Only the existing callbackConsumedIds ledger and new occurrence checkpoint mutate.
One callback per paid activity, consumed once per source ID, never on mere entry.
Active/completed receipts bind run/half/slot/activity, paid receipt, positive presence,
   source proof, definition SHA and immutable trigger seal. Line index and its exact
   advanced-source-line prefix are the mutable active cursor. A cursor-only edit is
   rejected. The active List has 0/1 elements to avoid Unity null phantoms.

Verification
python -X utf8 build_callback_resources.py — deterministic source extraction
python -X utf8 verify_callback_sources.py — original row/order and line provenance
Root alone executes UDT3.EditorTools.CallbackDomainAudit.Execute in owned clone.
Its scope is module commands with real paid-visit/routine dialogue completions plus
synthetic completed-Core witnesses: eight routes, four C03 roles, cursor JSON resume,
raw rejection, eligibility, owner exactly-once, zero resource/diagnostic changes.
This is not 96 naturally reachable scenes, physical UI validation, or a five-year play.

Remaining content boundary
88 source-context gates have no current positive providers. Source texts and selector
support are supplied, but those scenes must not be reported as naturally playable.
Completing them requires their named original cause scenes/current-context systems;
the source rows and per-entry conservativeReason identify the missing prerequisites.

Integration update 2026-11-02: after the subsequent explicit root delegation, the child integrated production RunState, RunStateJsonSerializer, MemoryState partial and the Callback source files, plus the new CallbackPresentation partial. The three root-owned Main/DialoguePointer/FlowScenePresentation files remain unmodified by the child; exact hooks are in root-hook-integration.txt. Unity/clone execution remains root-only.
