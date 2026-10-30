# Demo combat entry input — 2026-10-15

## Status

Actual PlayerState + saved equipped memory cards can now be projected into a frozen ordinary combat definition. This completes the input adapter, not the main-game C01-to-battle scene transition. W7 expansion remains on hold; major milestone count remains 7/13 (~54%), not release completeness. SaveVersion remains 19.

## Production changes

- Core/OrdinaryCombatBlueprint.cs: authored ordinary-action sequence, comparison, enemy values, bonus range and optional card allowlist. No C01 or demo branches in common calculation rules.
- Runtime/CombatRunSnapshotBuilder.cs: explicit RunState or PlayerState/ledger inputs, saved equipped-slot order, saved Imprint authority, fail-closed invalid/missing content, immutable value snapshot and defensive encounter copies. No save writes, auto-equipping, card grants or permanent consumption.
- Resources/Combat/DemoFirstEncounter.json: delegated content ID COMBAT_DEMO_FIRST_ENCOUNTER. Enemy 3/1/1, seven axes E/E/I/E/E/C/E, comparison EnemyActingAxis, vigor bonus 0..3, only CARD_PROLOGUE_RETURN_DAY allowed. Titles/descriptions copied verbatim from existing approved PrototypeV05 actions [0,1,4,2,3,8,0]. Historical test fixture untouched.
- Resources/Combat/OwnerStatConversionV1.json: byte-for-byte copy of approved conversion data into a production resource location. Three axes final half-up rounding; composure floor. Stable STAT_INTUITION retained.

## Validation

Disposable Unity project D:/CodexData/temp/UDT3-Prologue-20261014, company UDT3_PrologueAudit / product PrologueSegmentsAudit. No Owner save access or modification.

Final Unity batch compilation and new adapter audit PASS: 1,749,781 checks, 69,984 battle schedules (4 bonuses x 8 card timings including unused x 2,187 axis schedules), every baseline battle Retreat/Faint. Tests also cover 0/1 equipped demo cards, generic eight/sparse equipment, source slots, RunState serialization restoration, no source mutation, identity, defensive copies, saved Imprint surviving authored-route edits, missing content, invalid ledger/bonus and demo card allowlist rejection. This does not simulate all life/NPC/story paths or constitute scene/UI QA. Higher stat profiles' previous forced-loss tests remain separate evidence.

Initial invocation stopped before tests because a reused isolation guard expected a different audit project; corrected the new harness to require the current disposable project's company/product/path. Final audit ran successfully; production logic did not need a repair.

## Remaining work / decisions

1. Own the encounter start/checkpoint: once-only 0..3 draw, persist resolved input and turn progress, restore without reroll/duplicate use. Equal 25% per value announced as the implementation default this turn, not reported as an older Owner lock. This adapter accepts an explicit validated bonus and does not itself draw or persist it.
2. Connect C01 completion to the existing combat presentation with actual input; preserve general UI and hidden enemy axes. No introduction/aftermath dialogue invented here.
3. Owner question pending: Retreat/Faint use same demo ending with no additional loss, or distinct follow-up consequences. Do not implement an unanswered choice as approved.
4. Confirm authored encounter introduction/aftermath and exact final demo ending text before adding prose. Earlier job-potential ending is a direction, not a finalized script.
5. End-to-end Owner play: 0 equipped versus Return Day equipped, one-turn boost, save/resume, finish to demo ending.

No release date or new completion percentage inferred from this adapter work.
