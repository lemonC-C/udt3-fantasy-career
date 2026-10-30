# Web demo media optimization — 2026-10-29

Selected candidate C keeps game version `0.1.4-demo.rc5.v122`, company `DefaultCompany`, product `UDT3`, the existing save layout, all fourteen registered scenes, and the current consent-gated statistics behavior. Main Unity source and source image pixels are unchanged. This is a smaller startup package, not scene-by-scene streaming.

| Build | Download bytes | Role |
| --- | ---: | --- |
| Published baseline | 539730724 | Original v122 payload |
| A | 278695431 | Remove unused demo media and compress eligible full-size illustrations |
| B | 137241326 | Additionally scale 35 backgrounds; rejected because important backgrounds became visibly coarse |
| C | 174276509 | Selected: restore nine title/story/combat backgrounds to A quality |

The reduction from baseline is 67.7105%. The loader, framework and WebAssembly are included in these figures; historical retained routes do not add to a player's selected download.

## Final policy

- Only the owned disposable Web clone is modified. Never apply these helpers to the production Unity project.
- Remove demo-disabled exploration Resources and the editor manuscript-review catalog from Resources, without deleting their source files. Clear unused autumn/winter life references. Keep spring and summer, winter prologue media, all NPC portraits/expressions, C01, and the pasture combat track. Summer is reachable after retreat/faint recovery advances to June.
- Apply WebGL-only DXT Crunch quality100 to 64 eligible images while preserving their original effective imported dimensions and defaults. Preserve maps, logos, fonts, UI, sliced textures and card lettering.
- The second pass scales exactly 35 hash/GUID-pinned backgrounds to 1024x576. The final pass restores the six prologue backgrounds, C01, battle, and spring entrance/title background to their exact pre-second-pass settings and dimensions. Thus 26 backgrounds remain scaled in C. The home background was never part of this second-pass manifest.
- Source image pixels, GUIDs, other-platform/default settings, game rules, manuscript text, saves, audio settings and animation HOLD are preserved.

## Evidence and future rebuilds

The scripts here are the exact guarded helpers used for the three candidates, preserved for provenance. They deliberately reference the owned clone and the original evidence directory; they are not a generic production build entry point. Execute methods are `UDT3.EditorTools.WebSizeBuild.Execute`, `WebSizeBuildSecond.Execute`, and `WebSizeBuildThird.Execute`, in that order. Use fresh output directories. Do not run production-source synchronization over an already pruned clone: it can recreate excluded Resources and duplicate GUIDs.

Original evidence: `D:/unity/project/UDT3/Review/web_size_optimization_20261028`.

Before reusing the policy after content changes, reconcile current manuscripts/catalogs, demo reachability, spring/summer recovery, the pinned background hashes, and the existing Web audio/name-input/telemetry adapters. A source hash mismatch is a review stop, not permission to ignore it. Do not blindly carry this demo pruning into a full release.

The build reports include the historical B settings; use the final C receipt and independent final verification when assessing the selected package. Browser testing, deployment and Notion readback are recorded in the evidence directory. Owner play approval is separate from automated/browser verification.

## WebP

Unity converts source image formats into runtime texture formats, so replacing the source PNGs with WebP is not equivalent to making this packed data file smaller. Separate browser-delivered WebP plus decoding/loading should be evaluated with the later streaming design. No WebP conversion or new streaming architecture is part of this change.

Sources: [Unity 6.6 texture formats](https://docs.unity.com/en-us/engine/6000.6/manual/materials-and-shaders/textures/textures-getting-started/texture-compression-formats/fundamentals), [WebP](https://developers.google.com/speed/webp).
