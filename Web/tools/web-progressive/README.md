# Progressive Web startup — frozen implementation source

**Status: corrected Web player built and representative local browser checks passed for asset version `d7c0e0e33fe116e30b968bbb`.** These are reproducible implementation inputs. Public deployment and hosted checks are recorded separately in Notion; this is not owner play approval or a full-content completion claim. The install manifest's original status records its capture phase. Current local gates are in `release-validation.json`.

The baseline is the selected C Web demo: game `0.1.4-demo.rc5.v122`, Sites22 source `4702372187069303931a6d2bf74ac51a716e34cc`, asset version `5ff5e8070c47066cff8360f8`, 174,276,509 startup bytes. Save identity remains company `DefaultCompany`, product `UDT3` and the same save schema. The main Unity/Windows project is never modified by this installer or build helper.

## Inputs and guards

- `source/Assets/...` contains the exact frozen runtime overlay, including metadata. It includes the latest reload recovery, deferred audio playback, keyboard/input quarantine, title replay code and delayed scene-binding fix.
- `editor/ProgressiveWebBuild.cs` is the revised extraction/build helper captured from the active root task; its source hash matched the owned clone at capture.
- `install-manifest.json` pins the payload, the four existing-file overrides, both baseline manifests and the captured build-helper hash.
- `baseline-c-files.json` pins the clean C clone's Assets, Packages and ProjectSettings. `main-source-baseline.json` pins the 3,520 unchanged main-project files. New content or unknown edits cause an explicit stop; they are not permission to overwrite later work.

`install.py` accepts only `D:/CodexData/temp/UDT3-Sites-Web-20261019/ProjectProgressive`. Start with a **fresh clean copy of baseline C** at that path. Do not copy a transformed clone or synchronize production source over extracted media: doing so can recreate Resources and duplicate GUIDs. The installer rejects an existing `Resources/WebProgressiveMediaManifest.asset`, `_WebProgressiveMedia` directory, an Editor lock, unreviewed files, altered payload or changed main source. It does not reset or delete anything.

```text
python tools/web-progressive/install.py --check
python tools/web-progressive/install.py
```

Installer guard tests use disposable fixtures and do not write a real Unity project:

```text
python -B tools/web-progressive/install_test.py
```

The four full-file runtime overrides are `FlowSceneController.cs`, `FlowSession.cs`, `ActivityIllustrationMedia.cs` and `HalfMonthPlanPlayTest.VisitMap.cs`. Each existing target must exactly match its pinned baseline C source or its already-installed frozen version. All other new payload files must be absent or identical. Available `.meta` files and the exact `WebProgressive/link.xml` are installed with the code.

Scene binding owners are captured at sceneLoaded even when media is still downloading. This preserves exact component identities while the aspect-ratio layout reparents Canvas children during a LIFE wait or Retry. Scene unload releases that cache, and re-entry captures new owners. The fix passed full-runtime API compilation, six hierarchy regression scenarios, actual save restoration and a fresh LIFE503 -> real Retry -> Home recovery in the rebuilt player. The first unactivated candidate failed these lifecycle paths; its reports are retained. A warm Continue hold experiment captured no request because of Unity caching, so it is not presented as a deliberately delayed Continue gate.

Keep the baseline C Web adapters for asynchronous narrative audio, Korean name input, telemetry, quit/persistence and the fourteen registered UI scenes. This package does not replace those adapters or copy an old whole combat-flow implementation. The baseline manifests detect accidental changes to them.

## Build

After installation, launch only the owned clone with Unity6000.6, batch mode and WebGL target. Execute:

```text
UDT3.EditorTools.ProgressiveWebBuild.Execute
```

The helper is deliberately pinned to the owned clone and the original review/output paths. It keeps fourteen local UI scene shells and small data, extracts selected media into two groups, checks binding and non-media values, builds WebGL and produces gzip wire bundles with raw LZ4 bundle content:

- `prologue`: actual prologue media required before the Start button becomes ready.
- `life`: remaining life, map, NPC, activity-result and combat media, prepared after the actual Start click while the prologue is read.

Selected large Resources images move outside Resources without changing GUIDs. Dynamic activity/map lookups are redirected through the manifest. Bundle owners and scene field bindings are hydrated before the appropriate view initializes. Bundles remain loaded for the demo so dialogue-log portraits and active audio references remain valid. The schema is defined by `WebProgressiveMediaManifest.cs`; it never stores direct references to the remote media in the base manifest.

Use a fresh output. A successful existing output is protected. A completed, owned transform can be retried only under the helper's recorded transform checks; the installer itself refuses transformed projects. Do not bypass a fingerprint/hash failure or manually label it PASS. Reconcile new content and re-pin manifests through a reviewed task instead.

`editor/retry-evidence/` preserves the independent Retry helper and frozen inputs used for the already-transformed clone. It performs BuildPlayer without extracting again, verifies 2,456 serialized/meta files, 145 media files, nine owners and fourteen scenes before and after, and retains the original manifest and wire bundles byte for byte. A fresh baseline installation uses the normal helper with the final runtime overlay instead. `.gitattributes` disables newline conversion for this byte-pinned source folder.

## Browser and hosting contract

The corresponding Site host and Worker changes must ship together with this runtime. This source folder alone does not update the website.

- Host manifest uses `startupReadiness: "unity-message"` and records base/startup/full wire sizes separately.
- The browser initializes Unity behind the light title and enables Start only after the Unity instance and `udt3:prepared` event are ready.
- Actual Start sends `BeginPlaying` to `UDT3 Web Preparation` before revealing the canvas. Hidden Unity input and audio are held, then restored; title music playback starts inside the trusted click and the existing title reveal replays.
- The runtime additionally emits `udt3:preparation-progress` and `udt3:preparation-error`.
- Bundle URLs are `/unity/media/<wire-sha24>/<group>.bundle.gz`. Hosting must send `Content-Encoding: gzip`; the browser decodes to raw LZ4 bytes and Unity checks the raw CRC. Runtime must not gunzip twice.
- Preserve existing public audience, versioned old asset routes, save identity and animation application HOLD. The original progressive release used statistics default OFF/explicit consent. The later host notice policy (2026-10-29) automatically enables full per-run collection for a fresh browser with the matching visible notice; explicit prior stop/deletion decisions remain disabled. Notice provenance is separate from explicit consent, and preparation alone never creates a collection session. This host policy does not change the frozen Unity runtime or establish a legal processing basis.

Attempt 4 passed the media transform: 145 files, 226 media entries, 180 asset bindings, 58 scene bindings and fourteen scene shells. Source-media hashes, non-media serialized values and absence of selected media from the base passed their guards. Earlier attempts stopped at serialization and owner-lifetime guards. The final helper resolves semantic scene-reference identity and includes only actual prologue speakers. The corrected build has zero errors and three existing TMP optimization notices. Base wire size is 36,302,459 bytes, startup including prologue is 75,141,493, and LIFE is 100,284,463. Total wire size is 175,425,956; startup size is not the full game size.

Local strict-autoplay checks cover readiness with no user activation, zero prestart LIFE/statistics requests, same-instance Start and native game audio activation, all37 prologue pages, Home/map/first Huram result, actual save restoration and fresh503/Retry/Home recovery. No game state or owner profile was injected. C01, combat, ending and all NPC expressions were not played. Software WebGL measured about1.4..2.4seconds to observed post-release animation frames; a fast CSS state change does not prove a zero-time visible start.

Validation must cover: cold and warm loads, no life request before Start, disabled hidden input/audio, click-to-title transition, real audio activation without an autoplay override, prologue/home media, retry without rewards advancing, result illustrations, normal reload/Continue and unchanged main source. Record the exact tested scope; do not infer every browser, every old save or every later combat path from a single representative pass.

Review/evidence directory: `D:/unity/project/UDT3/Review/web_progressive_start_20261029`.
