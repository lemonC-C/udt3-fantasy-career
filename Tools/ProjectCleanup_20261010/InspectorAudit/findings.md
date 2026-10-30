# Inspector and presentation compatibility audit — 2026-10-10

Scope: current `Assets/_UDT3/Scripts/UI`, life partial scripts, their serialized references, and editor consumers. Read-only analysis preceded the listed Inspector edits. No scene assets or Unity processes were changed by this subtask.

## Implemented without changing gameplay or serialized data

- `Editor/SceneUiControlInspector.cs`: position/size corrections first, text options only when a Text connection exists, image options only when an Image connection exists. Internal key/group/generated geometry and Image/Text/Button references are visible read-only in a collapsed foldout. Color selectors appear only when their override is enabled. No geometry is reset.
- `Editor/SceneUiRendererInspector.cs`: replaces the long list of preview buttons with a child-object dropdown and explicit Preview/Find actions. Canvas/rounded sprite/font references moved into Advanced. Preview preserves the old explicit activation behavior and Undo support; no rebuild or auto-save operation was added.
- `Editor/SceneViewInspectors.cs`: twelve scene view editors expose presentation choices first and put operational links in an Advanced foldout. Wiring stays editable when opened. Script references are read-only.
- `UI/BootLogoView.cs`: `appear` hidden. `disappear` was already hidden. The visible timing is `hold`, and the header now describes the actual instant screen transition.
- `UI/TitleTextEntrance.cs`: keeps live `backgroundWait`, `lineWait`, and `charactersPerSecond` visible; hides compatibility `menuWait`, `menuFadeSeconds`, and `dimFadeSeconds`.
- New editor files have generated Unity .meta GUIDs. No existing GUID was replaced. Searches found no duplicate CustomEditor registration for these types.

## Verified obsolete runtime details; retain only when external compatibility needs them

| Class / member | Evidence | Safe immediate action / limit |
|---|---|---|
| `BootLogoView.appear`, `disappear` | `Update` sets `logo.alpha=1`; transition happens only once `t>=hold`. Editor setup helpers still assign the old fields. | Hide (done); deleting requires updating legacy builders as well. |
| `TitleTextEntrance.menuWait`, `menuFadeSeconds` | Forwarded to `TitleScreenView.RevealInitialMenu`, which ignores both arguments and yields no frame. | Hide (done); preserve API and serialized fields for old authoring/test helpers. |
| `TitleTextEntrance.dimFadeSeconds` | Declaration only; dim color is assigned immediately. | Hide (done). |
| `LifeNpcPresentation.lastCoreView`, `lastCoreNpc` | Declaration-only references; `CurrentNpc` now short-circuits active Core events and reads actual visit ID. | Can delete these private, nonserialized fields. |
| `FlowScreenFade.FadeTo`, `initialBlackHeld`, Canvas overlay creation | Transition/Hold/Reveal are immediate; private fade iterator has no caller. Older black-frame audit still subscribes to `InitialBlackFrameRendered`. | Remove dead overlay machinery while retaining public compatibility API. Root owns this change. |
| `HalfMonthPlanPlayTest.viewTransitionAction` / `viewFadingOut` | No assignment ever sets action non-null or fading-out true in all life partials. `UpdateViewTransition` is unreachable work. | Separate cleanup can remove dead transition branch while preserving `pendingUiAction`, visit result actions, growth animation, and input guards. |
| `LifeMenuView.status` | Only declaration in runtime script; builder may still serialize a reference. | No gameplay use; remove only after serialized scene/builders checked. |
| `FlowSession.nextSceneMusicDelay` | Declaration only in runtime class. Current delay comes from `FlowTransitionSettings.musicDelay` -> controller -> `PrepareSceneMusic`. | Hide or remove after editor references checked. Do not remove active music fade logic. |

## Required compatibility, not dead settings

- `FlowSceneController` already hides its legacy 40+ serialized settings and wiring. Its existing custom editor in `SplitFlowSceneBuilder.cs` lists the split scene components. The fields are still populated by `Bind`/`Apply`, consumed by scene presentation/navigation, and referenced by authoring helpers; deleting the whole legacy bridge is a migration rather than cosmetic cleanup.
- `CharacterCreationView.monthData/dayData` remain required even though the Dropdown GameObjects are hidden. They own the valid day option count and listeners; visible month/day wheels synchronize with them. Removing hidden Dropdowns breaks birthday validation unless rewritten and tested.
- `SceneUiControl.key`, `kind`, `group`, `generated*`, and internal Image/Text/Button links are required for stable native control reuse and retained user geometry. They should be hidden or read-only, not deleted.
- `HalfMonthPlanPlayTest.pendingUiAction` must run during a Layout event; it is independent of removed screen transitions and is required for robust native button action handling.
- `FlowUiTransition.content` still toggles alpha and interaction immediately on seamless scene entry. Remove only by replacing the display-state behavior in the controller, not by deleting the component alone.
- `LifeSceneView.stateTemplate` and its disabled template are required for instantiating each live session. Do not treat every inactive GameObject as obsolete.
- Test-named life feature flags enable implemented routines, entries, memory, absences and automatic activities. They are not inherently dead because their names contain `Test`.
- Button press feedback, text typing, XP growth interpolation, calendar completion color interpolation and BGM crossfade remain active approved effects. Removing screen fades does not authorize deleting these.

## Asset evidence relevant to hierarchy cleanup

- `01_Title.unity`: inactive GameObject `1396506805` has live serialized `TitleLogoEntrance` component (`1396506807`) and references the replaced image logos. `m_IsActive:0` at original line 3567. Current active title uses `TitleTextEntrance` (`c39d9030538a4546bedcbd74e69e2a1c`). Removing that inactive legacy image-title subtree is safe in the current title after confirming no persistent UI references leave the subtree. Preserve external title image files as source/reference art.
- Old `GameFlowPrototype` (`1645d3a7ea354ff41b8019cf0e5a9243`) is still serialized in `Assets/_UDT3/Scenes/GameFlowPrototype.unity`; it is not the active split five-scene route. It is historical/test compatibility, not unreferenced source.
- `CoreEventMinimalUiController` remains in `Assets/Scenes/Bootstrap.unity`; also used by life Core test/host fallback. Do not delete based only on production Core using `CorePresentationView`.
- Old authoring/test helpers (for example `TypedTitlePlayAudit`, `CreationEntrancePlayAudit`, `UiOpacityTransitionSetup`, and `FlowTransitionTimingUpdater`) contain historical black-screen/time/opacity expectations or setters. They can restore rejected configurations if run. Archive/hide those entry points rather than rerunning them as current setup.

## Required root validation

1. Compile Editor assembly and verify new editor registrations are unique.
2. Open serialized properties for each CustomEditor target; assert the named properties resolve. Use an OnGUI context if actually drawing Inspector methods.
3. Existing boot/title/creation/prologue/life navigation, birthday wheel validation, native UI buttons and template instantiation regression.
4. Verify user-authored result offsets and current learning/training card layout survive the scene cleanup. No Inspector change here writes any RectTransform or game data.
