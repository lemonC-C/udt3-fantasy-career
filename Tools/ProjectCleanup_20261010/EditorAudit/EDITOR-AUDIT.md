# Editor entry points and obsolete UI migrations — 2026-10-10

The original review phase was read-only; no Unity was launched. The separate JSON manifest preserves each migration helper's script GUID, SHA-256, menu paths, auto-initialize flag, and actual C# references. Authorized cleanup subsequently applied the changes recorded below.

## Confirmed reversible quarantine set

Move these 24 `.cs` files together with their existing `.cs.meta` files outside Assets, into `Tools/ProjectCleanup_20261010/LegacyEditor`. This removes old commands and polling callbacks from compilation while preserving exact restoration. The only C# dependency within this set is `FooterConsistencySetup -> DateHeaderCleanupSetup`; the set has no C# references from other Assets scripts.

| File | Why no longer belongs in the active editor toolset |
| --- | --- |
| CreationEntranceSetup | Completed title-background carry and creation-screen shade migration; reapplying overwrites authored backgrounds and positions. |
| CreationPrologueUiUpdater | Completed form/prologue migration; old automatic marker callback reconstructs authored UI and resets fonts to 24/28/36. |
| DateHeaderCleanupSetup | Completed one-off date-caption migration; hardcodes native generated positions. |
| EntranceMenuSetup | Completed background/CanvasGroup reparenting migration; runtime entry handling now provides the behavior. |
| FlowBootSpriteSetup | Sprite slots already exist; old menu writes legacy FlowSceneController slots and can recreate a logo Image. |
| FlowFullHdSetup | Full HD already applied; old menu scales all child rectangles/fonts and rewrites PlayerSettings. |
| FlowTransitionTimingUpdater | Explicit conflict: marker callback restores scene fades to 2 seconds and logo fade to 1 second after screen transitions were removed. |
| FooterConsistencySetup | Completed footer migration; calls DateHeaderCleanupSetup and rewrites authored buttons. The log says White65 despite source now using .9. |
| HeaderCaptionSetup | Completed menu/resource-heading font and onboarding-label repair. |
| HeaderReadabilitySetup | Completed top-header migration; reconstructs header positions/overrides. Log White65 is historical; current source uses .9. |
| HomeCardLayoutSceneUpdater | Completed home/training/activity layout migration; deletes entire authored groups and replays Life.json. It can restore old .4/1 opacity rather than the latest disabled white .9 treatment. |
| HomeHubSceneUpdater | Completed home introduction; deletes eight entire authored groups, then reconstructs from capture files. |
| HomeProgressSceneUpdater | Completed stats/relations migration; deletes and recreates groups from Life.json. |
| InstantNavigationSetup | Completed zero-screen-transition migration; current scene settings and runtime already provide the result. |
| LearningCardsLayoutSetup | Latest learning-card migration has been applied; it deletes card objects and recreates the capture. Keep evidence, not an active one-off updater. |
| LifeMenuSceneUpdater | Completed pause menu/save slot builder; destroys authored menus and rebuilds positions from historical constants. |
| MenuQuitSetup | Completed ordered menu/quit-confirmation and creation-background fix. |
| OnboardingNotificationSceneUpdater | Completed first-visit notification migration; deletes and recreates entire groups from Life.json. |
| PopupReadabilitySetup | Completed save popup sizing and white-opacity migration. |
| ReadabilityFooterSetup | Explicit conflict: restores title background wait/dim fade to 1 second and older 24-size footer typography; latest navigation has no screen/UI fades. |
| ResultLayoutSetup | Latest result layout migration applied; replays capture and zeros user offsets. Repeated execution could erase subsequent Inspector edits. |
| ScheduleCardLayoutSetup | Latest schedule width/spacing migration applied; old helper rewrites generated rectangles. |
| TitleLogoSceneUpdater | Explicit conflict: recreates old three-image title logo/animation, superseded by the white typed title. |
| UiOpacityTransitionSetup | Explicit conflict: restores scene fades to 2 seconds; latest user request removed screen transitions entirely. |

### Reference checks

- Searched all 332 C# files under Assets for candidate class references, including plain string literals used for reflection/`executeMethod` dispatch. Only the internal FooterConsistency dependency was found.
- Searched all non-meta/non-media Assets content for the 24 exact script GUIDs using `rg -l -F -f candidate-guids.txt`: no references found. These static Editor tools are not scene or prefab components.
- No pending `*.request` or `*.running` files under Tools were found at audit time. Old marker watchers are a future rollback risk; their presence alone does not prove the current Editor is spontaneously reverting UI.
- Tools build receipts confirm these migrations were applied: home, onboarding, stats/relations, training, instant navigation, schedule cards, result layout, and learning cards all have completion logs. The latest result/learning helpers are finished migrations, not uncompleted production authoring operations.
- Historical logs intentionally retain earlier alpha/font/fade values. Do not interpret old receipt text as the current scene state.

## Must remain active or have dependencies extracted first

| Tool | Confirmed dependency and action |
| --- | --- |
| SceneUiSceneBuilder | Provides capture flushing, generated-sprite import, and private FixedGameView used via reflection by 11+ Play audits. Keep these capabilities. Its broad Apply menu replays all capture data and must be hidden or require an isolated QA project. Its `apply-scenes.request` polling path also needs to be retired or guarded. |
| SplitFlowSceneBuilder | Contains the FlowSceneController custom inspector, five scene-opening commands, and common music/NPC catalog selectors. Keep. Generate builds missing scenes from the old prototype; avoid broad regeneration as an ordinary editing command. |
| FlowMenuCreationLayout | SceneUiSceneBuilder references its ButtonSpritePath constant. Do not remove the file until the constant is extracted. Its old Apply menu destroys/rebuilds title buttons and creation form; hide or isolate that entry point. |
| FlowTitleBootLayout | SplitFlowPlayAudit.Execute calls Apply. Keep API while that historical QA remains. Hide/isolate the obsolete scene-rebuild menu and retire its automatic request hook. It can recreate the title's old outer menu box. |
| TypedTitleSceneUpdater | TypedTitlePlayAudit.Execute calls ApplyIsolated. Retain this QA fixture setup or extract it with the audit. Automatic owner-editor `apply-typed-title-v1.request` hook should retire; its Apply destroys the user's typed-title root and positions. |
| SceneMediaSetup | SceneMediaPlayAudit.Execute calls Validate. Keep validator and isolated media fixture functions; Execute already requires an isolated project. |
| GameFlowSceneBuilder | SplitFlowSceneBuilder uses Path; GameFlowPlayAudit calls Generate. Keep API while historical prototype QA remains; hide the old monolithic-game-flow menu and retire owner-editor request hook. |
| CurrentScenePlayPolicy | Required user-facing current-open-scene Play policy. Clears lingering forced start scenes while idle, temporarily pins the active GameFlow scene at Play entry, and clears it on return. Do not remove. It does set enterPlayModeOptionsEnabled=false intentionally. |
| SceneUiRendererInspector | Current authored-scene preview and advanced asset fields; keep. |
| UdtTestWorkbench / UdtWorkbenchCorePlay | Current 28-test/data-edit/evidence workbench, dedicated save contracts, and Core18 rehearsal launcher; keep. Workbench inventory resolves menu strings, so retain the referenced menus. |
| Foundation/Play/Composite/CoreProduction audit families | Preserve active regression and historical fixture tools. A static class may look unused in Assets but still be invoked via `-executeMethod` from external QA. Removing migration helpers is safer than broadly deleting audits. |

## Other confirmed command risks

- `C01TestDataBuilder.RebuildC01TestData` is an exposed old data-rebuild menu. It writes the legacy C01_Test asset and unconditionally repairs every Bootstrap `coreEvent` reference to that legacy asset. `RepairReference` has no current-schema guard. Recommend restricting the mutating entry to isolated QA while retaining validation/fixture APIs.
- `C02TestDataBuilder` has active dependencies from C02FoundationImportDebugTools and C02ResponsibilityConfirmAudit. Retain it, and isolate its rebuilding entry; validation APIs remain useful.
- `CoreEventCatalogBuilder.RebuildCatalogAndWireBootstrap` already detects a current-schema catalog and calls the accepted production promotion path. It is not a confirmed current-catalog rollback bug. Keep its constants and QA API because CoreProductionImport/CoreProductionAuditEntry depend on them.
- Build Settings contain five GameFlow scenes plus Bootstrap; old individual test scenes are not enabled build entries. Bootstrap remains a legacy regression fixture used by multiple audits and debug commands. Removing its enabled build entry could be considered separately; deleting its asset would break valid tests.
- Rehearsal launchers deliberately override `playModeStartScene` only after explicit menu selection and restore the prior value using SessionState. Their InitializeOnLoad hooks recover cancelled/stale sessions; they are not arbitrary startup forcing.
- CoreEventMinimalUiBootstrap is a runtime initialization path, but it exits when there is no active CoreEventRunner and creates UI only when a controller is missing. Its removal cannot be justified solely by having an InitializeOnLoad-like attribute.

## Scope and limitations

This audit establishes reference safety and known overwrite behavior from current source plus stored migration receipts. It does not claim historical Play assertions are compatible with the newest UI, and it does not validate Unity's current unsaved Editor/session state. The root task should verify the quarantined assembly compiles and run current navigation/UI/scene audits in the isolated clone before applying scene cleanup.

## Authorized cleanup applied

- MAIN and the isolated QA clone each now have the exact 24 migration helper scripts and their 24 existing meta files archived outside Assets. `LegacyEditor/archive-receipt.json` in each project records before/after SHA-256 checks for every file; all 48 files per project retained identical bytes. Nothing was deleted.
- Added `LegacyEditorToolPolicy` using the existing strict disposable-batch/project/save-location guard from `RoutineDialogueAudit.RequireIsolated`. Historical rebuild entry points now log a concrete warning and return before mutation in the main Editor. The message directs ordinary editing to current scene objects/Settings and individual testing to the existing workbench.
- Guarded seven entry points across six retained source files: GameFlowSceneBuilder.Open/Generate, FlowMenuCreationLayout.Apply, FlowTitleBootLayout.Apply, TypedTitleSceneUpdater.Apply, C01TestDataBuilder.RebuildC01TestData, and C02TestDataBuilder.RebuildC02FoundationData.
- Removed obsolete owner-editor automatic request hooks from GameFlowSceneBuilder, FlowTitleBootLayout, and TypedTitleSceneUpdater. Their isolated fixture APIs remain intact.
- Validators, constants, public API signatures, and existing test-workbench menu strings were retained. SceneUiSceneBuilder and SplitFlowSceneBuilder were not changed by this subtask.
- BeforeGuards holds the six original source/meta pairs. `guard-copy-receipt.json` proves the seven changed/new source/meta pairs copied identically from MAIN to QA.
- Unity compilation and Play validation are deliberately left to the root task's controlled isolated run; this subtask did not launch Unity or alter user saves/scenes/ProjectSettings.

## Historical native UI prefab snapshots

The main project also contained 31 exported native UI snapshots under `Assets/_UDT3/Prefabs/SceneUI`: Life 19, Core 7, Combat 4, Title 1. The 31 prefab GUIDs and five folder-meta GUIDs were searched across all Assets, not only the five current GameFlow scenes. No consumers were found. These assets are outside Resources, have no assigned asset-bundle names, and the project has no Addressables/AssetBundle loading code or configuration. Active code mentions this folder only as an output path for `SaveAsPrefabAsset` in SceneUiSceneBuilder and the isolated TypedTitleSceneUpdater; nothing loads these snapshots.

The learning snapshot still contains the older description/XP/cost row and DrawTrainingScreen keys, so dragging it into a scene could restore an obsolete UI. These snapshots were independently exported objects, not the source of the current authored scene objects.

Following root authorization, the MAIN `SceneUI` folder plus its sibling `SceneUI.meta` have been moved to `Tools/ProjectCleanup_20261010/LegacyNativeUiPrefabs/SceneUI`. All 67 files (31 prefab/meta pairs plus five folder metas) retain identical before/after SHA-256 checks in `LegacyNativeUiPrefabs/archive-receipt.json`. No current scene was replaced from a prefab; the current generated sprites under `Assets/_UDT3/UI/SceneObjects/Generated` remain intact. The QA snapshot folder was not moved while the root's Unity process was running; root owns the subsequent isolated copy cleanup.

The per-prefab GUID/hash/path manifest is `EditorAudit/native-ui-prefab-snapshots.json`. A separate preexisting historical audit path in SceneUiCoreCaptureAudit refers to `Assets/_UDT3/Prefabs/MemoryCombatPlayTest.prefab`, which was already absent before this snapshot archive; it is not one of the 31 archived assets.

## Final review of obsolete visual audits

An additional eight-file dependency-closed set is eligible for reversible archival. The six audits validate visuals or timing expressly superseded by the user's latest decisions; their two old fixture builders are referenced only within this same set.

| File | Concrete obsolete assertion/dependency |
| --- | --- |
| TypedTitlePlayAudit | Requires initial black frame, partial black-to-white reveal, full blackout, a delayed menu, and preserved typed title while Continue opens. Current transitions are instantaneous and Continue hides the title content. |
| BootTitleSequencePlayAudit | Requires the old TitleLogoEntrance image objects, partial scene fades, two-second logo delay, and delayed menu fade. |
| TitleLogoPlayAudit | Requires the abandoned three-image logo and clockwise question-mark bounce; additionally expects those title logos visible in Continue. |
| SplitFlowPlayAudit | Applies the old FlowTitleBootLayout before Play; requires both partial and full black fade frames. |
| FlowPresentationPlayAudit | Requires old black70 buttons, scene fade 2/2, title music fading before CharacterCreation, and delayed CharacterCreation BGM. Current shared background/music and zero screen transitions contradict these conditions. |
| CreationEntrancePlayAudit | Requires plain-before-dim timing, observed outgoing/incoming UI fades, and a busy black fade into Prologue. Current navigation intentionally removed those phases. |
| TypedTitleSceneUpdater | Only remaining C# caller is TypedTitlePlayAudit. Can retire with that obsolete audit; no current scene component depends on this static class. |
| FlowTitleBootLayout | Only remaining C# caller is SplitFlowPlayAudit. Can retire with that obsolete audit; its old rebuild menu has no current workbench dependency. |

Evidence: `obsolete-visual-audit-candidates.json` records exact scripts, meta GUIDs, hashes, internal and external references. All Assets code was checked, then the eight script GUIDs and class-name strings were searched across non-code Assets. No external references exist. Workbench inventory and executable Tools scripts contain no dispatch references. Internal edges are only TypedTitlePlayAudit -> TypedTitleSceneUpdater and SplitFlowPlayAudit -> FlowTitleBootLayout. Following root authorization, all eight scripts and their meta files were archived in MAIN outside Assets; all 16 before/after hashes matched. QA was left untouched while its Unity pipeline was running.

Preserve SceneUiCoreCaptureAudit: its missing prefab load is an **unused local variable**, while the actual test loads the existing MemoryCombatPlayTest scene and checks Core18/combat behavior. A missing, unused AssetDatabase lookup does not invalidate that audit. Also preserve TitleMenuFadePlayAudit: despite its historical name/log wording, it asserts no fade duration or partial-opacity phase and still checks valid background/music preservation under instantaneous navigation. BootSceneSmokeAudit, GameFlowPlayAudit's standalone historical prototype, HomeProgressPlayAudit, all current menu/media/life audits, and the C01/C02 foundation and composite validations are outside the proposed obsolete set.

## Final applied state of this subtask

- MAIN contains 32 archived historical Editor scripts (24 UI migration helpers and eight obsolete visual audit/fixture scripts), plus one archived obsolete runtime script, TitleLogoEntrance. Their existing meta files remain with them and every archive receipt records identical SHA-256 hashes before and after each move. The separate native UI snapshot archive contains 31 prefabs and five folder metas (67 files).
- TitleLogoEntrance was archived only after the root removed its remaining TitleScreenView fallback and copied the cleaned current scenes. A fresh search across all MAIN Assets found zero external class/string references and zero consumers of GUID `a694e4bf8820472ba0a28c951a7db7b6`. `title-logo-runtime-closure.json` records this closure. Current TitleTextEntrance remains active.
- `LegacyVisualAudits/archive-receipt.json` now covers nine scripts and 18 files: eight Editor scripts and one runtime script. The QA visual-audit and prefab archives remain the root's responsibility after its pipeline finishes; this subtask did not mutate QA Assets during those runs.
- SceneUiCoreCaptureAudit remains active. A single unused AssetDatabase lookup for the already-absent MemoryCombatPlayTest prefab was removed after confirming its local variable had no use. `BeforeUnusedCaptureLookup` preserves the exact source/meta before this edit. The existing scene-based Core18 and combat checks were retained.
- The original seven guarded mutator entries lost two entries when FlowTitleBootLayout and TypedTitleSceneUpdater were archived. The root added guards to SceneUiSceneBuilder.Apply and SplitFlowSceneBuilder.Generate. The **current total is seven protected mutation entries across six active source files**: GameFlowSceneBuilder.Open/Generate, FlowMenuCreationLayout.Apply, C01TestDataBuilder.RebuildC01TestData, C02TestDataBuilder.RebuildC02FoundationData, SceneUiSceneBuilder.Apply, and SplitFlowSceneBuilder.Generate. Earlier guard-copy receipts describe their original stage, not this final count.
- Earlier preserve/retain recommendations for TypedTitleSceneUpdater and FlowTitleBootLayout were superseded by the later dependency-closed visual-audit archive. Earlier notes that this subtask left the central builders unchanged are accurate for that stage; the root subsequently protected their broad mutation entry points.
- `final-editor-cleanup-proof.json` records active guard calls, preserved archive counts/hashes, the exact one-line capture edit, and MAIN-only final archival scope. No Unity process was launched by this subtask. Compilation and Play outcomes are reported by the root's controlled isolated run.
