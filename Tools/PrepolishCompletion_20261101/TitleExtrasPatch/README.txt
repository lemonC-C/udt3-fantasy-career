Title Options / Memory Gallery — delegated completion policy · 2026-11-02

Why this exists
The actual Title scene had Gallery and Options buttons with interactable=false and no action.
These were not a named HOLD. This patch fills those title-menu gaps under the current autonomous
prepolish completion instruction. It does not claim a previously approved new CG/gallery plan.

Production scope: UI/TitleScreenView.cs and TitleScreenView.Quit.cs receive only initialization,
modal-guard and disposal hooks. Three new title-only files implement the panels and detached
gallery snapshot. Original changed source bytes are preserved under before/. Prepared exact
source/meta copies and SHA256 values are under Assets/... and source-manifest.json.

FullAlpha only
Gallery and Options are enabled only when GameReleaseProfile.IsFullAlpha is true.
The public demo's disabled Gallery/Options behaviour, existing Music/Quit, scene flow and saves
are retained. No scene asset, core/ending/life gameplay source, resource catalogue or save schema changed.

Minimal shared library exception after the first rendered review
World3 cards had empty artworkResource fields, which MemoryCardLibrary.Artwork returned as null.
The library now falls back only for those three exact IDs when no authored path exists:
MEM_WORLD_FESTIVAL_FIRST -> ActivityIllustrations/Anonymous/ART_REST_FRIEND_PICNIC
MEM_WORLD_RETURN_FIRST   -> ActivityIllustrations/Anonymous/ART_VISIT_CONVERSATION
MEM_WORLD_TEAM_FIRST     -> ActivityIllustrations/Anonymous/ART_COOPERATION_GENERIC
These are existing anonymous assets. Original JSON text/IDs/story/routes/Imprint remain unchanged;
a later nonempty authored artworkResource wins. The previous library bytes are under before/.
This supplies functional previews throughout storage/combat/gallery without creating new art or unlocks.
The prepared manifest now contains six production source files and their existing/new meta files (12 total).

Options
Uses the existing FlowSession.SetMusicVolume and SetEffectsVolume, including their existing
PlayerPrefs keys and immediate sound updates. Values persist when the panel closes; there is
no additional audio policy, resolution feature or LifeSceneView/ActiveLife dependency.

Gallery
Reads only FlowSceneController.SavePath for the current release profile via normal validated
RunStateFileStore.TryLoad. No manual-slot aggregation, cross-profile import or unlock invention.
Library definitions supply the inventory; actual saved MemoryCards.Entries determine ownership.
Owned title/description/art and the original saved Imprint are copied into a detached view.
MemoryCardLibrary and MemoryCardFace provide the same existing artwork/card design.
Uncollected cards show a generic locked title/icon and cannot be selected. No unseen title,
description, art or numeric Imprint is revealed. Missing or unreadable saves show an empty/error
guide without creating, rewriting, upgrading on disk, marking seen, equipping or capturing anything.

UI behaviour
Existing palette/white rounded translucent panels, common FlowButtonPressFeedback audio,
0.22-second opening/closing fade and Escape close. Modal opening disables other title actions;
closing restores the exact previous title/menu CanvasGroup state. The catalogue is scrollable,
constrained through GameAspectRatio at 1920x1080, and reused across openings without stale rows.

Public API for native smoke tests
TitleScreenView.ShowOptions / ShowGallery; IsExtraMenuOpen; ExtraMenu (TitleExtrasView).
TitleExtrasView.IsOpen / IsTransitioning / IsGallery; MusicSlider / EffectsSlider;
OwnedCount / TotalCount / LockedCount; DataStatus EMPTY / READY / UNREADABLE;
OwnedCardIds / LockedCardIds; SelectedCardId (empty string when none); DisplayedImprint;
SelectCard(id); RequestClose(); RequestCloseFromEscape(). Native close Button.name is "닫기".

Root-executed GUI test
Install Tests/TitleMenusPlayAudit.cs into the owned isolated clone Editor folder.
Entry: UDT3.EditorTools.TitleMenusPlayAudit.Execute.
Requires the existing audit company/product identity and D:/Temp checkout, actual graphics,
and an actual controlled five-year-final-*.json checkpoint with at least one owned and one locked card.
The test installs a unique audit save override BEFORE any current-profile path access. It never
reads an Owner/default save. EMPTY uses that missing audit path; owned uses a validated copy of
the declared checkpoint written only to that unique audit path. Saved bytes are SHA256-checked
unchanged across selection, close and title return. Audited PlayerPrefs keys/values and temporary
Editor selection/play options are restored separately from the real UI's persistent-setting behaviour.
Every owned card must have an active nonnull front-preview sprite and thumbnail sprite. All three
world fallback sprites are loaded; actually owned world cards are selected and retain their saved first Imprint.
The production Escape adapter is invoked; physical mouse/keyboard and Owner acceptance are not claimed.

Test output
Review/prepolish_completion_20261101/title-menus-ui-audit.json
Review/prepolish_completion_20261101/TitleMenus/<UTC timestamp>/
  options.png, gallery-empty.png, gallery-owned-and-locked.png, title-menus-enabled.png
Captures use actual EndOfFrame rendering and reject near-solid/black textures. Root must still
open the PNGs to inspect panel/content visibility; source/API assertions alone are insufficient.

Static validation
python -X utf8 Tools/PrepolishCompletion_20261101/TitleExtrasPatch/prepare_and_compile.py --compile
Uses production references and Roslyn only; never launches Unity or accesses the audit clone.
The inherited response file's two absent clone-only helper sources are explicitly omitted.
Static compile passed with the actual production source and the new Editor harness. This is
not an executed GUI/runtime test; root owns Unity execution, Windows v5 and final acceptance evidence.
