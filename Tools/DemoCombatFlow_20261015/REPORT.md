# Demo combat flow — 2026-10-15

CURRENT UPDATE: Owner approved both questions and supplied the final one-page Martha text. See Tools/DemoCombatOwnerLock_20261015/REPORT.md for production approval, the Core authoring-key fix and full actual-scene route PASS. The pending-content statements below are retained as the earlier implementation history.

## Scope and readiness

Implemented the C01-after encounter scene owner, frozen actual-stat/equipped-card input, replayable combat checkpoints, loss aftermath, interrupted-plan advance, recovery interaction receipt and Owner-authored demo ending. Production content is deliberately NOT marked ready for a full Owner playthrough: two asynchronous questions are pending (demo reward/penalty scope and missing Martha recovery dialogue). `DemoFlow.json.resultRewardPolicyConfirmed` remains false and `recoveryLines` remains empty. No candidate dialogue has been inserted into production or treated as approved. Independent QA injects explicit fixture-only content/policy for testing these paths.

Workflow remains W7 expansion HOLD / D2 inventory completed / demo first-combat integration under verification and content gates. Major milestones 7/13 (~54%); this is not a release-completeness estimate.

## Owner decisions applied

- Retreat: home notice “후퇴 후 아무것도 할 수 없어 집으로 돌아왔다.”, then next half-month. The original missing space in “없어집으로” is normalized only.
- Faint: inn notice “기절 후 마을 사람에 의해 구조되어 여관에서 깨어났다.”, short Martha exchange, familiarity +1 once, then next half-month.
- Both loss outcomes skip all remaining activities. Future XP, wages, costs, visits and interactions are not executed. Already completed activity receipts and Core rewards are preserved. No invented injury, fatigue conversion, item deletion or healing fee.
- Black ending narration: “아직 준비가 부족해...”
- Then rounded popup: “우당탕원정대:내 판타지 직업은? 데모를 플레이 해주셔서 감사합니다.\n정식버전을 위해 응원해주세요.”
- Full text must be visible before continuing; mouse/touch hold accelerates narration. The final popup is displayed in full; acknowledge anywhere to finish. Build calls Application.Quit; Unity Editor stops Play mode. It does not close the Unity Editor application.

## Existing test material reviewed

Unity MemoryCombatPlayTest / FourMenus / MemoryCombatPrototype; original v05 HTML; Notion approved v05 full source, 7-turn results contract, 56-document combat audit, current combat/input records, and all three Martha approved-source volumes. Kept the prior opponent upper-right / vigor upper-left / composure lower-right / four menus and curved memory hand lower-left layout. Independent review restart/debug footer and enemy-distribution diagnostics do not appear in run mode.

Reward sources approve directions only: PerfectResolve basic+extra, Resolve basic, Endure slight reduction, Retreat reduction, Faint none. Neither exact XP/Gold nor reduction ratios are locked. General activity rewards must not be fabricated. Owner question pending: for the separate C01-after demo encounter, use no additional XP/Gold or monetary deduction while applying the newly approved activity skip. This does not choose general-encounter multipliers.

No dedicated post-faint Martha script was found in the three approved-source volumes or current runtime dialogue data. The candidate “깼구나. 마을 사람들이 데려다줬어.” / “오늘은 더 돌아다니지 말고 푹 쉬어.” remains REVIEW, awaiting Owner answer. Native QA uses English AUDIT fixture lines instead, never shipping them.

## Production architecture

- DemoCombatFlow + Resources/Combat/DemoFlow.json own demo-only orchestration and approved strings; C01 content ID is data. Eligibility checks current C01 completion, matching completion half-month, no active Core visit and a settled plan. An old save already past that completion half-month is not backfilled with an encounter.
- Existing MemoryCombatPlayTest has an explicitly configured run mode. It restores its session from RunCombatState, saves after each decision/advance/outcome and returns completion to the owning flow. Independent fixture/reset behavior remains separate.
- RunCombatState saves the resolved definition, card IDs/imprints, name, source half-month, decisions, advance/result flags, aftermath phase, recovery page and interaction receipt. Resume replays validated decisions; it does not draw enemy tuning again, recalculate stats or reload live card imprints.
- Four equal vigor bonuses are resolved once using a stable integer mix of RunSeed, source half-month and blueprint ID. The resolved definition is persisted before input. Ordinary runtime rules contain no C01-specific branch.
- HalfMonthXpProgression can explicitly interrupt a confirmed plan. Its history counts completed activities and skipped slots separately. Ordered previous-calendar IDs retain completed colors; skipped positions remain empty. An incomplete previous plan cannot be copied as a complete schedule.
- NPCRelationState's existing unscheduled interaction method records Martha +1; the combat completion receipt prevents repeats, without consuming the next planned activity's interaction index or awarding Trust.
- Save failure keeps input blocked until retry succeeds. Unknown/malformed inputs are rejected; existing saves are not silently reset.

## Save20 and migration

RunState now stores a combat checkpoint and skipped-slot history, so SaveVersion increases from 19 to 20. Version19 upgrades preserve all existing state and start with no historical combat. Pre20 saves containing injected combat/skip data are rejected. Save20 presence and decision-field checks reject missing or corrupt checkpoint fields. Existing immutable LegacySnapshots preserves the exact original v19 file on first v20 write. Sixteen existing Editor audit files' current-version assertions were updated; historical Tools reports remain unchanged.

## Verification

- Isolated Unity batch compile PASS.
- Final state audit: 25,568 assertions; 256 sessions (79 Retreat / 177 Faint); 4,450 checkpoint round-trip/replays. Covers 0/1 card, used-card preservation, replay-before/after advance, phase restoration, Martha +1 exactly once, interruption after each of slots1–4, no future rewards/costs, previous-calendar completed/empty positions, subsequent normal advance, Save19 upgrade, exact old-file backup, malformed/missing field rejection and isolated disk resume.
- Native audit: 7,003 checks and 12 captured screens across 0/1 card, battle, outcome, loss notices, recovery pages, next-half transition and both ending screens. Images inspected; corrected stretched popup corners to match rounded panels and removed the standalone-test footer from run mode. Screens are fixture QA, not a claim that unapproved recovery text is shipping.
- A first native run caught use of the legacy Input API in a project configured for the Input System. Fixed to Input System mouse/touch; final native run has no such error. Earlier failed/preliminary logs remain historical only.
- C01/C02 Save20 regression: current C01 14 routes/7 results/4,971 assertions/172 resumes; C02 12 routes/6 results/9,283 assertions/298 resumes/8 policy probes plus legacy controls. Machine reports declare Save20; some inherited log captions still say Save19 or Save18, and are not used as version authority.
- All executable testing runs in disposable projects. No Owner save or manuscript asset was used as a test fixture.

## Limits and next work

The current demo spawns the encounter after C01 and its already-settled half-month; it does not add Y3+ random encounters or a first-activity spawn. Generic interruption at slots1–4 is tested for later use. No general reward multiplier/settlement redesign, additional cards or specials is introduced. Scene orchestration QA starts from explicit fixture states rather than replaying the full prologue-to-C01 story in the UI.

Before Owner end-to-end play: resolve the two content/policy questions, apply only approved production content, then replay the actual prologue→onboarding→C01→battle→aftercare→ending path. Full Editor script-domain reload in an active battle and mobile device builds are not covered by this pass.
