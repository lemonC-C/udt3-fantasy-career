TMP serialization / Material keyword forensic probe · 2026-11-02

This is an investigation tool, not an exception to the literal source guard.
Root's frozen build-input ledger contains3203files; its post-build inventory found17FontAsset
differences.10assets have an unsigned componentGlyphIDs suffix,9have UNDERLAY_ON moved
from valid to invalid,2have both. Production remains the original frozen input.

Entry: UDT3.EditorTools.TMPSerializationProbe.Execute
Install TMPSerializationProbe.cs into the owned isolated clone Editor folder and run in Edit mode.
Only companyUDT3_AutomatedAudit/productC02ResponsibilityConfirm at the exact
D:/Temp/UDT3TrustQuestAudit_20261020 path is accepted. Existing ForceText serialization is required.
The tool never changes global settings, launches a build, reads a user save, writes production,
repairs an existing clone asset, invokes SaveAssets or loosens the source fingerprint guard.

Inputs (read-only)
- Review/prepolish_completion_20261101/build-input-source-fingerprints.json
- Review/prepolish_completion_20261101/post-build-source-differences.json
- The17production FontAssets and the17post-build clone FontAssets, each checked against inventory SHA.
- All3203production and existing-clone files are fingerprinted for unchanged-input detection.

Temporary asset writes (only Root executing the tool)
Creates a new Assets/UDT3_TMPSerialization_Audit_<GUID> folder with17case/before+after pairs.
Both variants retain the same original file name in separate folders, preserving name-derived
hash semantics. Each copy gets a distinct new meta GUID; original meta/importer settings and
local subasset fileIDs are otherwise retained. Only these temporary assets are imported,
ForceReserializeAssets(ReserializeAssets)-written and reimported. The unique temporary folder
is deleted at the end with a resolved path boundary check. Existing font assets are never restored.

Native comparisons
1. Read the actual uint array count/values from SerializedObject at every ligature record.
   Independently decode the raw little-endian hex payload; an optional u is recognized only for
   calculating the expected numeric list, never removed from an input or assumed equivalent.
2. Canonicalize every serialized font property, the entire FontFeatureTable, face metrics,
   glyph/character tables and atlas references. Only temporary GUID object aliases are normalized;
   external references retain GUID+localID. Canonical proof text is written separately.
3. Compare atlas dimensions/format/mip count/readability, full serialized texture state and raw
   pixel SHA when readable, including embedded and referenced atlas textures.
4. Keep material raw valid/invalid keyword lists separate from native effective state:
   actual shader identity, shader's UNDERLAY_ON declaration, IsKeywordEnabled, shaderKeywords,
   enabledLocalKeywords, all saved properties, render queue/instancing/GI state. Material serialized
   hashes are reported separately so a valid-to-invalid migration is not silently discarded.
5. Force-reserialize only the two new copies. Record whether the before copy obtains the
   post-build raw suffix/keyword form, whether both full temporary texts converge, and whether
   a fresh reimport preserves all font/texture/material effective semantics.

Output
Review/prepolish_completion_20261101/font-serialization-semantics.json
Review/prepolish_completion_20261101/FontSerializationProof/<case>-pair.json
  and full native font/feature canonical text for before/after and reserialized variants.
Unsupported property types, importer warnings/errors, mismatched native values, nonconverging
temporary text, changed production/existing-clone fingerprints or cleanup failure keep the result
DIFFERENCE_OR_LIMITATION_REQUIRES_REVIEW. If every declared comparison succeeds the tool records
SEMANTIC_EQUIVALENCE_OBSERVED, not a release PASS. releaseApproval remains false in either case.

Important process boundary
The tool checks existing fingerprints before EditorApplication.Exit. Unity's official Editor
quitting callbacks run afterward. Root must repeat its independent3203-file inventory after the
process exits. Neither this probe nor observed semantic equivalence proves when/why the prior
build changed those files, or authorizes packaging a different source revision.

Preparation validation
python -X utf8 Tools/PrepolishCompletion_20261101/FontSerializationProbe/compile_probe.py
Roslyn/API compile only, no Unity or clone access. Initial static compilation passed.
Only Root executes the native experiment. Actual import/equivalence results remain unclaimed
until that run completes.
