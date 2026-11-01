C19/C20 ending module patch candidate — 2026-11-01 delegation
===========================================================

Status: READY FOR ROOT INTEGRATION / NO UNITY EXECUTION BY THIS AGENT.
Only this EndingPatch directory and review-source evidence were written.
Production Assets, clone, Owner saves, game processes and public website were not changed.

Patch payload
-------------
Assets/_UDT3/Scripts/State/EndingProgressState.cs
Assets/_UDT3/Scripts/Runtime/EndingNarrativeDefinition.cs
Assets/_UDT3/Scripts/Runtime/EndingResultResolver.cs
Assets/_UDT3/Scripts/Runtime/EndingSequenceService.cs
Assets/_UDT3/Scripts/Runtime/EndingSaveEnvelope.cs
Assets/_UDT3/Resources/Ending/ApprovedNarrativeV1.json
EndingDomainAudit.cs (audit-only Editor helper; do not ship as runtime)

Root integration requirements
-----------------------------
1. RunState: [SerializeField] private EndingProgressState endingProgress;
   public EndingProgressState EndingProgress => endingProgress;
2. Fresh CreateDebugInitialState/CreateSeededLifeInitialState: assign CreateEmpty().
3. Save25 ->26: assign empty state; preserve all old history, rewards and content receipts.
   Add originalVersion<26 && endingProgress?.HasPayload==true rejection before upgrade.
   Save26 requires an actual endingProgress member, including for an empty state.
4. Serializer: invoke EndingSaveEnvelope.ValidateRaw(json,run,out reason) at raw read
   and write boundaries, plus ValidateState(run,out reason) for current state.
   An older save may omit/null the new field or carry only the exact empty shape.
5. Use the existing persistence wrapper after each accepted command. On failure,
   preserve the previous disk checkpoint and prevent further input, just as other flows do.

External API
------------
EndingSequenceService.TryBeginC19(run,out reason)
  Requires an unstarted state and completed C18. Writes no diagnostics/reward.
EndingSequenceService.GetView(run)
  Returns EventId,NodeId,Title,SpeakerId,SpeakerName,Text,LocationId,PhaseNumber,
  IsChoice/Choices,CanAdvance,CanBeginC20,IsResult,IsCompleted,CastIds,Snapshot.
  CastIds are phase-local: no three friends in C19 or the first path/seed scenes.
EndingSequenceService.TryChooseReflection(run,expectedNodeId,choiceId,out reason)
EndingSequenceService.TryAdvance(run,expectedNodeId,out reason)
  Expected cursor blocks double clicks. A line is acknowledged once before it is
  entered in visitedNodes and any reveal/payoff receipt. No hidden MBTI calls.
EndingSequenceService.TryBeginC20(run,out reason)
  Only after C19 is complete. Creates EndingSnapshot exactly once; never re-resolves.
EndingSequenceService.GetSummaryView(run)
  Read the frozen result at C20 completion or after returning from title/reload.
EndingSequenceService.TryAcknowledgeResult(run,out reason)
  Only the final result ACK. Does not itself change scene/title or calendar.
EndingSequenceService.IsNarrativeActive(run)
  True for C19/C20 lines only. IsActive also includes the between-Core/result boundary.
EndingSequenceService.ResultDisplayName(snapshot)
EndingSequenceService.JobDisplayName(jobId)
EndingSequenceService.RepresentativeEvidence(snapshot)
  Uses up to5 actually selected matching events. It does not invent a third event
  when a minimally eligible job has only2 actual Primary choices.

EndingProgressState: Phase, C19Completed, C20Completed, ResultsAcknowledged,
IsNarrativeActive, Snapshot, NodeId, VisitedNodes, ShownPayoffs, StoryFlags, HasPayload.

Host timing decision
--------------------
Root rejected the earlier117-then-February-life proposal because C20 includes
the expedition departure. Play C19 -> C20 -> summary/title after the final480
activities and preceding unheld world/birthday obligations. This is implementation
policy under the current delegation, not an old approved exact-calendar date.

Source and scoring
------------------
Source files and SHA-256 are included in the resource and content-build.json:
3e85072731a78143b057cfcf923ba17b: current approved long narrative.
3f05072731a781c69c3aeb95a89fa570: latest ten-role C20 Payoff Patch02, Alchemist.
3db5072731a78114a7f8dcdfdbee059c: locked special C19/C20 contract.
3da5072731a781b3a188f49af2fd61c3: production matrix and normalization direction.

C19: exact name-erasure paragraphs, locked three choices, exact night/shelter
paragraphs. Every choice rejoins. Ichthys and meeting are unconditional; no C06
discovery prerequisite. Generic zero-diagnostic C19 memory plus story reveal flags.
C20: exact pathless/hope/return/battle/wall/epilogue paragraph order. Ten current
Patch02 payoff texts inserted in two separate battle phases. No invented dialogue.
Superseded inventor output is not mapped to Alchemist. All current ten jobs are distinct.

Score = (actual current Primary selections +1)/(authored presented opportunities +4).
Eligibility: two different completed Cores. closeTwo uses exact rational gap<=3/200.
No stat, gold, relation, secondary tag or new C19/C20 evidence contributes to rank.
C01 opportunity source is the actual SequentialV3 asset, C02-C18 current Phase7 assets.
Actual denominators are in content-build.json. They need not equal old balance tables.

The formula appears under a v1 candidate heading in a matrix whose later owner-lock
text preserves the overall normalization direction. Applying it and the exact current
denominator model is the current delegated implementation policy, not a claim that
an unrecorded exact tuning was separately approved earlier.

Exact affinity ties use latest-selected-Core then stable job ID for deterministic
internal presentation only. Close-two UI must not display first/second rank labels.
All ten scores and all eighteen underlying event records are frozen, with relation
history and game-frequency tendency counts/type. Unobserved/tied axes remain ?.

Legacy archived evidence is never promoted to new current evidence. If an old run
has fewer than18 surviving current Primary records and none has two selections,
the snapshot explicitly says InsufficientEvidence and plays the common finale.
No career is invented. A new full18-primary run cannot reach that fallback.

Save and strictness
-------------------
Frozen input/definition/source/payload digests, owner/half-month, narrative-prefix
receipts, exact completed-memory shape, ordered phase-local payoff receipts and
raw nested schema are validated. Missing/unknown/duplicate raw fields are rejected.
Completed/unfinished C19/C20 do not acquire Job/Style/Stat/XP/Gold rewards.
Snapshot counts and relationships never recalculate from later observations.

The ending resource is versioned immutable content. Later manuscript changes must
retain the old definition or provide explicit cursor migration, rather than replacing
the same resource behind an already sealed ending. New content hashes deliberately
do not bless old cursors silently.

Deliberate source gaps / prepolish limits
---------------------------------------
- This uses the approved novel directly; it does not invent a new screenplay.
  Uncertain quote-speaker attribution remains narration.
- Exact village-records/wall/departure Location IDs are absent from the locked
  minimal sample. Empty location delegates to the established presentation fallback.
  Shelter/pathless use the locked identifiers. Root may map phases to existing artwork.
- The complete Patch02 role prose is used, rather than inventing additional combat
  dialogue. No new interactive combat diagnosis occurs in C20.
- This candidate does not contain new portraits/music; root uses existing assets.

Verification helper
-------------------
Root copies EndingDomainAudit.cs to its owned clone Editor tools and runs
UDT3.EditorTools.EndingDomainAudit.Execute (self exits), or .Run() in a larger suite.
It asserts company/path/batch ownership before creating any fixture.
Report: Review/prepolish_completion_20261101/ending-domain-audit.json.

Checks include all three reflection routes; ten target-biased valid opportunity
histories using actual narrative commands; JSON checkpoint resumes; zero changes
to Player/Job/Style; immutable snapshot; exact ACK; malformed raw fields and cursor/
snapshot/diagnostic corruption; ten single and ninety ordered-pair mathematical/
renderer configurations; exact0.015 boundary and unknown tendency axes.

The100 score/renderer configurations are synthetic. Not every pair is naturally
reachable under the actual18 opportunities and integer choices. Do not describe
them as100 naturally completed full games or a480-activity UI run.

2026-11-02 Unity roundtrip correction: serialized endingSnapshots is a 0/1 List. Absence is [] rather than a null inline serializable EndingSnapshot, because Unity materializes null inline classes as zero-value phantom objects. Existing Snapshot API is unchanged. Null/multiple list, injected empty snapshot, and replacement are rejected. Old undeployed Save26 test fixtures must be regenerated; Save25 remains empty-upgraded. EndingDomainAudit includes empty JSON roundtrip and phantom/duplicate element rejection.
