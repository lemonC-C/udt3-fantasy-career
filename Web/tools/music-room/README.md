# Title music room — 2026-10-29

Prepublication validation passed: actual Unity play audit102 checks, local browser pointer/keyboard/reload/remote-song/playlist-wrap checks with0 runtime errors, and existing host regression suite114/114. Windows build:0 errors/0 warnings; Web:0 errors and3 existing TextMeshPro compilation-cost warnings. The new asset version is `37e138f87ccdd1b811f75be4`; startup75,168,373bytes, only26,880bytes above the previous build. Publication evidence is recorded separately in Notion after deployment; this is not Owner play approval.

This is the additive Unity source overlay for the music-room release. Apply it after the existing `tools/web-progressive` transform/late-binding overlay, never by restoring the main project Assets directory over the transformed Web clone.

`web/` contains the exact 24 source/metadata/catalogue files used by the Web build. `source-manifest.json` records their byte hashes and target paths. Main Unity shares the UI and service scripts; `main/` keeps its distinct FlowSession, full native catalogue, and isolated play audit. No MP3, scene, balance, dialogue, or gameplay-save asset is replaced by this overlay.

The right-hand catalogue has 33 currently wired BGM entries. Listening records use stable clip GUIDs under the browser/device-local `UDT3.MusicRoom.Heard.v1.` PlayerPrefs keys, separately from gameplay saves. Only actual audible gameplay FlowSession sources record listening; loading and music-room previews do not unlock songs. Old plays without listening records cannot be reconstructed. Unavailable demo content stays locked.

The player supports direct single-song play, checked-song playlists in catalogue order, play/pause, previous/next, seek, music volume, and repeat off/all/one. Clearing the last selected playlist entry stops playback and cancels its load. Entering the room pauses gameplay music; leaving resumes its original position.

The Web catalogue references only the already-local title song. Other entries resolve from existing resident progressive-media groups; no remote MP3 references are restored to the initial build. Main and Web FlowSession variants must remain separate.

Build provenance is in `evidence/`. `MusicRoomWebBuild.Execute` requires the controlled transformed clone and exact reviewed input file, preserves the original 2,456 serialized inputs and 145 media/GUID checks, and compares reviewed sources before and after building. It reuses the original wire bundles byte-for-byte. The native audit runs only in the isolated audit project and uses two explicitly labelled 0.8-second test clips to check natural completion and repeat behavior. Those clips are never packaged in the game.
