# Additional runtime and saved-data audit — 2026-10-10

Scope: 153 C# source files under `Assets/_UDT3/Scripts`, excluding Editor; all `.unity`, `.prefab` and `.asset` script GUID references under Assets; cross-check of low-reference field/class identifiers against Editor callers and resource JSON. Identifier counts are discovery evidence, not a reason to delete serialized fields.

## Confirmed unused / unreachable candidates

- `FlowSession.nextSceneMusicDelay`: declaration only across runtime and Editor. The real delay comes from `FlowTransitionSettings.musicDelay` through `FlowSceneController.bgmStartDelay` to `FlowSession.PrepareSceneMusic`.
- `TitleLogoEntrance.bounceDistance`: declaration only; its old inactive scene still serializes `45`. Current title is text. The old logo source is retained historical compatibility unless that source and its authoring tools are deliberately archived.
- `LifeMenuView.changing`: only assigned false; guards never block on it after the immediate popup conversion. `status` has no runtime read or write and current life scene serializes `fileID:0`.
- `TitleScreenView.switchingMenu`: only assigned false; guards can be simplified, but `waitingForEntrance` is functional and must remain for title typing/menu reveal order.
- `CorePresentationView.EntryFadeDuration=0`, `entryStarted`, and its final fade drawing branch: entry transition always false. The branch contains division by zero guarded by that false condition. The public `IsEntryTransitionActive` can remain returning false for test/API compatibility while unreachable black-overlay code is removed.
- `HalfMonthPlanPlayTest.CanCopyPreviousSchedule` / `CopyPreviousSchedule`: current runtime/Editor search only finds their own definitions/internal call; user removed the button. They are public compatibility candidates, not needed by current UI. The lower-level `HalfMonthXpProgression` copy support may still be useful tested API and should not be removed merely with UI removal.
- `LifeNpcPresentation.lastCoreView/lastCoreNpc` and life view fade machinery were separately confirmed and are owned by the root cleanup.

## Required or deliberate data, including low-reference fields

- Every MonoBehaviour discovered has a serialized scene/prefab reference or a live runtime/Editor creation path. No entire current component class is provably unused just from the project-wide reference check.
- `CorePresentationView`, `FlowSession`, `FlowScreenFade` have zero serialized script references but are created at runtime. Do not remove based on asset GUID counts.
- `FlowFooterRow` appears only once as a C# identifier yet is serialized in five UI assets/scenes. Its ExecuteAlways layout work is required.
- Dedicated test scenes still bind `GameFlowPrototype`, `LifeCalendarPlayTest`, `DialogueRehearsalPlayTest`, `MemoryCombatPlayTest`, `CoreProductionPlayTest`, and debug readers. Historical/test classification permits moving their launchers away from the current workflow; it does not prove safe source or asset deletion.
- `LifeResourceDefinition.tuningNote` has no runtime read because it records authoring rationale. Its asset contains the approved v09 tuning explanation and review path. Keep it as documentation.
- `LifeResourceDefinition.restSuggestionThreshold` is validated and exposed but not currently rendered as a rest suggestion. Keep this planned configuration; do not claim the rest hint feature is implemented.
- `State` collections and their public properties may have no direct consumer today but form the save schema, migration contract or future domain capability. Preserve existing StableIds, JSON shape and save version. No save migration is required for Inspector-only grouping.
- `ResultOperationTypeIds` defines future IDs such as `SET_PROMISE_STATE` and `WRITE_HISTORY_LOG`; these are not current executable operations. `ResultOperationResolver` currently implements job selection, style observation, global memory tag and NPC memory tag only. Current asset/resource searches found no usage of the unimplemented operation IDs. Keep future vocabulary separate from claiming completed functionality.
- Resource fixtures with test names are loaded with `Resources.Load/LoadAll`; GUID-only dependency scans miss these dynamic references. The enabled optional life switches genuinely activate their approved content.
- Generated home/training/activity icons, trust stars and portrait placeholders are registered into `presentationTextures`; they are released on life destruction. Removing their runtime generation would remove existing UI unless replaced by assigned assets.

## Production prerequisite still depended on an old test list

Before the root migration, current `04_InGame` serialized `testSatisfiedPrerequisites=[FLAG_PROLOGUE_COMPLETE]`. `LifeCorePlayTest.PendingSchedule` passed `HasTestPrerequisite` directly to the resolver, and it read only the test list. Fresh flow already writes the actual saved `FLAG_PROLOGUE_COMPLETE` in `HalfMonthPlanPlayTest.ResetPlan` when chief onboarding is required.

Minimal correction proposed to the root:

1. Expose a nonserialized read-only `RequiresChiefOnboarding` property.
2. Resolve `MemoryState.ContainsGlobalTag(flagId)` first.
3. Permit the old explicit test-list fallback only when `planUi.RequiresChiefOnboarding==false`.
4. Never write fake completed flags while checking prerequisites.

C01 requires the prologue global flag. C02 has no required global flags and requires actual `EV_CORE_C01` completion, so its event completion gate remains intact. Pure resolver foundation tests supply their own callbacks and are unaffected; standalone life fixtures retain their explicit rehearsal fallback.

Required strict regression cases: real flow present tag succeeds with empty test list; real flow absent tag fails even with the list populated; standalone test fallback succeeds without changing MemoryState; missing both fails; existing C01 complete/return/date advance and C02 required-event checks remain unchanged.

## Inspector grouping added

`SceneViewInspectors.cs` now covers all 26 actual serialized life settings without changing them: activity/calendar/resource/font sources and typing rate first; initial test defaults, functional optional content switches, result textures, persistence and renderer wiring in separate folds. `LifeCorePlayTest` exposes event/catalog/schedule and folds temporary prerequisites and operational plan wiring. `expected-view-properties.json` lists all 14 view editor targets and 102 expected serialized properties for Unity-side validation.
