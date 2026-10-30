# Music room fades, Stop and slider alignment — 2026-10-29

Native play validation passed81 assertions with0 music UI errors: actual imported title audio gain ramps, stop/reset and repeat cancellation, pause/resume, empty/paused/rapid close and re-entry, and measured slider geometry. All6 slider samples have identical bar and handle world centerY, with authored thumb heights preserved. Web/Windows release builds and publication are recorded separately when complete; Owner play approval is not implied.

Release builds passed: Windows0errors/0warnings; Web0errors/3existing TextMeshPro compile-cost warnings. Real local browser controls/rendering passed with0 runtime errors and no injected game state. The new asset version is `1be90f141ae533f5dbc43db1`, startup75,175,166bytes (+6,793bytes over Sites28). Existing audio/image wire bundles are byte-identical. Native gain samples provide fade evidence; browser speaker output and a forced network-load cancellation are not claimed. Final public verification is recorded separately in Notion.

Apply this source overlay after `tools/music-room` (Sites28). It contains only the changed runtime files, a new guarded Web builder, and the isolated native play audit. Main and Web FlowSession variants remain distinct. Soundtrack assets, heard-track keys, gameplay save identity, progressive media groups and telemetry policy are unchanged.

Title music fades out over0.6s on entry and then pauses. Selected room music fades in over0.6s. On return, room audio fades out before the title audio resumes at its paused position and fades in. The title menu waits for the audio handoff before accepting input. Immediate disable/destruction still force-cleans its ownership state.

The square Stop control cancels the song request and gain ramp, stops playback and resets position to0; Pause preserves position. The shared progressive-media download remains available to the game when a room request is cancelled.

Both seek and volume sliders use a zero-height handle container on the track centerline. Unity's Slider.UpdateVisuals may stretch the non-travel anchors, so the handle's own vertical offset is0 and its authored height is preserved. The audit measures actual world centers at0,.5,1 for both sliders.

Source byte hashes and build/test evidence are under this directory. `MusicRoomPolishWebBuild` retains all earlier serialized/media/save guards and explicitly reviews the new source delta. Earlier source/evidence under `tools/music-room` remains historical to Sites28.
