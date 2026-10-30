# Checked Core staging contract review — 2026-10-06

This review prepares an Editor-only, read-only acceptance checker. It does not create Core assets, invoke existing builders, wire Catalog/Bootstrap, migrate saves, approve IDs, or import dialogue. Tool schema numbers and fixture strings are not game Stable IDs.

## Current code evidence

- `Assets/_UDT3/Scripts/Core/CoreEventDefinition.cs`: the current ScriptableObject owns Nodes, Responsibility/Style sets, Stat Gates, Result Operations, presentation text/blocks, and Completion payloads. It does not yet own event-level `locationId` or a current content schema version field.
- `CoreNode.cs`: `sceneLocationId` already exists. Dialogue may resolve through an explicit block ID or a block's `sourceNodeId` fallback. Absence of a Dialogue ID alone is not proof of missing dialogue.
- `C01TestDataBuilder.cs`, `C02TestDataBuilder.cs`, `CoreEventCatalogBuilder.cs`: rebuilding writes Assets and can wire Bootstrap. The checked staging process must not invoke them.
- `ResultOperationData.cs`: Job/Style effects bind an Operation ID to a Type, key/value, source Event, and source Choice. Having a valid ID is not sufficient to establish the correct payload or timing.
- `CoreEventRunner.cs`: Responsibility advances to the selected branch; attached node Operations are then applied. Style uses an Operation resolved by source Choice. Static staging can validate attachment and payload, but cannot prove disk receipt behavior without runtime regression tests.
- `StableIdRegistryValidation.cs` and `StableIdRegistryProjectScan.cs`: source-backed ID approval and current graph/Evidence validation already exist. `ApprovedExisting` is approval of the string/domain, not approval of a newly assigned Job/axis/branch meaning.
- `RoutineDialogueDefinition.cs`: living dialogue JSON has schemaVersion 1; its graph rules differ from Core data. The Phase 8 target is **Core Content Schema 2** with location override/fallback. It is not an instruction to relabel the living dialogue format as schema 2.

## Minimal external manifest

Root metadata: `schemaVersion=1`, `mode=READ_ONLY`, `registryPath`, `registrySha256`, `sources`, `events`, `blockers`.

Sources carry `key`, `path`, `sha256`, and `approvalStatus`. Only a source explicitly classified `CURRENT_LOCKED` or `OWNER_APPROVED` can support an accepted record. The caller independently computes file SHA-256 and passes a verified path→hash dictionary. The checker performs no File I/O. A matching hash verifies the bytes being checked, not the truth of a self-declared approval; source classification must come from the independent canon review.

Each meaningful record carries `meaningProof = {sourceKey, locator, approvalStatus}`. Record acceptance requires `approvalStatus=APPROVED`, a nonempty exact source locator, an independently verified supporting source, and an approved source classification. `REVIEW`, absent source, or empty locator leaves it BLOCKED. This requirement is separate from Registry string approval.

An event includes `eventId`, `currentAssetPath`, `currentAssetSha256`, `openingNodeId`, `expectedResponsibilityChoiceIds`, `meaningProof`, `nodes`, `choiceSets`, `gates`, `operations`, `completions`, and optional additional `references`. The standard profile requires an independent expected scope of four exact Responsibility IDs, matching all actual Responsibility choices and four distinct approved Branch slots. Nodes and choices describe the actual proposed graph rather than inferring A/B from presentation order. Unresolved records are omitted with explicit blockers, never filled with invented IDs.

The concrete DTO names/fields will be supplied with `CoreCanonStagingValidation.cs`. Source keys and finding codes are local diagnostic metadata, not IDs registered in gameplay or Save.

## Required acceptance checks

1. Manifest version/mode, nonempty event scope, source/Registry/current Asset path+SHA consistency, duplicate source keys/paths, and every explicit blocker.
2. Exact ID kind and namespace, existing Registry approval, and independent meaning/source approval. Tombstone, Historical, Candidate, Review, ObservedUnverified, missing ID, or mismatched kind prevents acceptance. No ID aliases or legacy meaning conversion. Every approved meaningful record must also match a caller-supplied independent exact-record binding; hashing the candidate itself is not approval.
3. Nonempty graph, unique declarations, existing opening/next/choice/gate/operation targets, supported node shapes, no cycles, no unreachable declarations, and complete terminal paths. An empty graph must never report PASS.
4. Style axes and distinct sides; exactly one Job Operation per Responsibility and one Style Operation per Style choice; source Event/Choice and key/value consistency; branch path Job placement and primary Style use. Static checks must not be represented as runtime exactly-once receipt tests.
5. Every Result has a matching Completion mapping. BASE/NONE may retain the existing approved empty `statVariantId`; nonempty variants may use an existing approved ResultState string or an approved StatVariant domain entry. No value is renamed or converted. Additional Stable references remain typed and source backed. A source/ID/content approval cannot be inferred from its presence in a local Asset.
6. An enabled Stat Gate must consume its matching Action before another Gate/Choice/Result/Complete. Deep requires an actual Basic Action for the same Stat on that path; an enabled Gate cannot merely be traversed and treated as an executed Action.

The output distinguishes `stagingAccepted` from `liveImportAccepted`. The latter remains **false** in this tool even when a fully sourced manifest passes. Positive status is deliberately `DECLARED_PROOF_STRUCTURAL_PASS`: raw source locator and original meaning are not automatically interpreted by this checker. Independent exact-mapping review must produce the approved binding oracle. Save compatibility, Core schema 2 adaptation, and runtime regression acceptance are separate subsequent work. C19/C20 special scene profiles are excluded from accepted scope.

## Implemented API and concrete DTO fields

`CoreCanonStagingValidation.Validate(manifest, ledger, verifiedHashes, independentlyApprovedMeaningBindings)` returns `CoreCanonStagingReport`. The optional fourth argument defaults to no bindings; this deliberately blocks meaningful records. Each dictionary key is `MeaningBindingKey(eventId, propertyPath)`, each value is `ComputeBinding(independentlyApprovedRecord)` SHA-256. `ComputeBinding` sorts public fields and distinguishes strings, primitives, arrays and nulls without File I/O; source proof fields are included. The caller must parse the ledger from the verified registryPath bytes and must not generate approval bindings from unchecked candidates.

Binding property paths are `meaningProof` for the Event record, `nodes[ID]`, `choiceSets[ID]`, `choiceSets[ID].options[ID]`, `gates[ID]`, `operations[ID]`, `completions[RESULT_NODE_ID]`, and `references.<propertyPath>` for additional references. All are local diagnostic locations.

- Node: `nodeId`, `nodeType`, `nextNodeId`, `choiceSetId`, `sceneLocationId`, `conditionRoutes`, `resultOperationIds`, `meaningProof`.
- Choice set: `choiceSetId`, `kind=RESPONSIBILITY|STYLE`, `branchId`, `axisId`, `meaningProof`, `options`.
- Option: `choiceId`, `branchId`, `jobId`, `sideId`, `nextNodeId`, `meaningProof`.
- Gate: `gateId`, `stage`, `statId`, `requiredValue`, `enabledNextNodeId`, `lockedNextNodeId`, `meaningProof`.
- Operation: `operationId`, `type`, `key`, `value`, `keyKind`, `sourceEventId`, `sourceChoiceId`, `meaningProof`.
- Completion: `sourceResultNodeId`, `resultStateId`, `statVariantId`, `meaningProof`, `references`.
- Additional reference: `id`, `kind`, `propertyPath`, `meaningProof`.

`CoreCanonStagingSelfTest.Run()` returns its assertion count and throws on any failure. The positive fixture contains four actual Branches and complete Responsibility→Job→Style→Result→Complete paths. A second positive profile exercises Basic/Deep enabled and locked paths. Approval/binding fixtures are captured before negative mutation; they are technical test values, not canon declarations. Negative checks include coordinated axis/side/Operation changes while retaining approval labels, missing independent bindings, locator changes, incomplete four-choice scope, missing Stat Actions, Deep without same-Stat Basic, source hash changes, unapproved/tombstone IDs, empty graph, and missing Completion. Unity execution and final PASS reporting belong to the Root's isolated audit.

## Current use

The current C01/C02 target mapping remains preparation material. Missing exact linkage, REVIEW-only declarations, and unresolved save semantics require explicit BLOCKED/DRY-RUN output. The checker can still prove that malformed or incomplete manifests are rejected. Tests use isolated synthetic DTOs and Registry entries; they never create production content.
