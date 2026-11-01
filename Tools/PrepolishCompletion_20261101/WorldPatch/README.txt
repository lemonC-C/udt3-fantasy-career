WorldPatch — delegated implementation 2026-11-01

Scope / status
Initial delivery was candidate Assets only. Root's later explicit subtask authorization allowed production source integration:
latest world6 Runtime updates + joint integration9 files are installed, with original files preserved in before_production_20261102 / before_joint_integration_20261102.
The owned Unity clone, Unity execution, Owner save, browser profile and network remain untouched by this agent.
This is implementation under the latest autonomous-production delegation, not a retroactive Owner LOCK.
Seasonal events and all-result cinemagraphs remain HOLD. Approved Core/birthday manuscript bytes are not changed.

Root integration contract
1. RunState [SerializeField] WorldProgressState worldProgress; public WorldProgressState WorldProgress => worldProgress.
   Fresh factories: CreateEmpty(0). old Save<26: CreateEmpty(Math.Min(120,HalfMonthIndex+1)). No historic occurrences, cards or events backfilled.
   WorldProgress null cannot silently become a current schema. WorldSaveEnvelope requires the actual field for Save26.
   Unity nullable-object phantom issue: stored ownership uses hasCalendar + activeIndex/list, not nullable instance existence.
2. Root serializer calls WorldSaveEnvelope.Validate(rawRunJson,run,new LifeCalendar(3,5,4),out reason) while reading Save26,
   and WorldEventService.Validate on current-state writes. Old raw save branches preserve their existing validations, then migrate.
3. Root enables world events only in owned full alpha. Public demo remains untouched.
   After the actual four-slot plan/Core completion and existing birthday presentation/ACK, call TryBeginDueAfterPlan.
   If began=true, show world; if false with success, continue normal boundary. An incomplete prerequisite is an explicit error, not a reroll.
   Block next plan / Home planning while WorldProgress.IsActive.
4. Commands mutate only the caller-owned RunState synchronously. Root checkpoints the whole run after every successful command;
   root UI must use its existing rollback policy if disk/checkpoint commit fails. No standalone save path is called here.
5. World result continues with TryComplete then TryAcknowledge. Active occurrence/cursor and all commands resume from storage.

Public world API
TryEnsureCalendar(run,calendar,out reason)
GetPending(run,calendar): WorldCalendarPlacement or null
TryBeginDueAfterPlan(run,calendar,out bool began,out reason)
GetView(run): WorldEventView or null
Advance(run,occurrenceId,expectedCursor,out reason); SkipDialogue(run,id,out reason)
Choose(run,id,choiceId,out reason)
TryComplete(run,calendar,id,out reason); TryAcknowledge(run,id,out reason)
Validate(run,calendar,out reason)

WorldEventView fields are read-only by convention and detached from saved data. Kind/Phase select screens.
Dialogue uses SpeakerId/Text. BackgroundKey is Korean source key: 새봄 대축제 / 마을 광장; root maps to its media catalog.
Choices are separate UI controls. Summary / RewardText are result descriptions; CanAdvance/Complete/Acknowledge identify actions.
Use existing cream/white/navy/blue game UI and NPC/profile lookup. No new menu palette is introduced.

Festival API / animation
Choose view choice IDs FESTIVAL_CONTEST:0..3. Four disciplines each participate once, arbitrary order; then FESTIVAL_FINISH.
GetCompetitionView(run): Kind,Tick,MaximumTick32,Title,Rows,Overall,three counter labels.
TickCompetition(run,id,expectedTick,out reason) from automatic clock (suggest0.15s/tick). Repeated/stale commands reject.
At Tick32 call ResolveCompetition. UI click timing never affects score. Wood/fishing count shown equals ranked record.
Music Row.JudgeScores = Rhoda/Idro/Baruch; audience60% + three judges40%, in consistent integer score units.
Three public friend profiles and two run-seeded adults compete in each life discipline. Host/judges excluded.
Adult first-festival 13x9 stats + annual3/2/1 specialty growth and fixed friend year tables adopted from growth/festival v10 as delegated runtime policy.
Rank ties use a frozen seed hash; overall1st/2nd/3rd =5/3/1 points. Entry0G, no numeric tournament prize.

Combat API (team and festival martial both reuse MemoryCombatSession)
GetBattle(run,out MemoryCombatSession,out reason)
GetBattleDefinition(run,out CombatEncounterDefinition,out reason) — validated frozen definition copy for native UI adapter
GetBattlePresentation(run,out WorldBattlePresentationInfo,out reason) — copy + PlayerTeamLabel/EnemyTeamLabel/TeamMembers/EnemyCount
DecideBattle(run,id,expectedTurn,CombatAxis,cardIndex,out reason)
AdvanceBattleTurn(run,id,out reason)
TryEscapeBattleTurn(run,id,expectedTurn,out bool escaped,out reason) — TEAM only, deterministic50%, failed attempt spends turn
CompleteBattle(run,id,out reason) — requires finished native session; festival advances bracket, team goes to result
Do not display hidden enemy values/axes from definition JSON or intermediate receipts. Existing action title/description is the cue.
0..8 equipped owned memory cards are frozen per match, single use in that battle; no minimum8 gate.
Five native outcomes remain unchanged. World faint/retreat does not silently change life Gold/XP/fatigue.
Team choices TEAM_PICK:<actorId> toggle1..2 selected companions, TEAM_START begins. No personality score changes.
Support role labels exposed by RoleLabel. Player +1/2 companions against2/3 actor opposition with frozen authored year roles.
Martial8-person bracket uses actual seven-turn NPC simulations and actual player battles, including semifinal-loser bronze match.
There is no fake player victory or click-derived rank.

Calendar
Fresh full18: Festival5 at April half2, Return7 inY2..5, CalendarCombat8 inY3..5. Core placements are never shifted/rebuilt.
Final February offsets118/119 are reserved for root's 480-activity/C19/C20/finale flow.
Legacy future rules are optional and filtered from next half. Conflicting frozen legacy anchors are retained and skipped by world playback.
World calendar snapshot is pinned to definition/Core fingerprint, seed, runId and birthday; resume recomputes for equality, never replaces it.

Rewards / memory supply
Three new base cards MEM_WORLD_FESTIVAL_FIRST / RETURN_FIRST / TEAM_FIRST, first completed family occurrence only.
Later same-family events still have a completion record but do not rewrite first imprint or duplicate a card.
WorldScene1|occurrence and WorldComplete1|occurrence bind acquisition to actual completion; generic StandardFive imprint sums5.
No XP, Gold, fatigue, energy, affinity, MBTI, job evidence, material or inventory direct writes.
This avoids corrupting life-plan resource/XP restoration. Any later numeric world payout needs a persistent external-grant baseline contract.

Joint work
IDs: ACT_JOINT_CHIEF_PREPARE_MARKET / ACT_JOINT_BLACKSMITH_REPAIR_CART / ACT_JOINT_SCRIBE_SORT_RECORDS
Mode REQUEST_WORK; respective NPC CHIEF/BLACKSMITH/SCRIBE real trust1; Leadership12 + Intuition/Craft/Knowledge8;
Energy30/Fatigue8/Gold16(flat, non-wage)/NPC familiarity2. JointWorkPresentation.ResourceInput provides explicit rule.
ProgressionActivityRules adds branch before immutable42-entry lookup; existing V17 bytes/hash/profile hashes unchanged.
Editor isolated-only PrepolishJointWorkBuilder.Execute adds3cards to ActivityPlanCatalog; original card IDs untouched.
Root must:
 - allow REQUEST_WORK joint cards in ActivityPlanCatalog.Validate familiarity binding (currently WORK/LEARN only);
 - resolve JointWorkPresentation.ResourceInput before generic resource catalog lookup;
 - present request/joint submenu, show joint cards and trust gate;
 - include joint activity in existing result familiarity receipt path (gain2), not a new popup;
 - map joint result art to existing anonymous shared-work illustration and NPC workplace background.
Birthday tokens remain WORK/LEARN only; joint work does not consume or create those tokens.

Verification tools (root executes)
Install Tests/PrepolishWorldAudit.cs into isolated Assets/_UDT3/Scripts/Editor, never production.
Call UDT3.EditorTools.PrepolishWorldAudit.Execute batch; outputs Review/prepolish_completion_20261101/world-events/domain-audit.json.
Prioritizes actual empty-state RunState serialize/deserialize,32-seed deterministic calendar matrix,480 actual synthetic0XP slots,
20 world events, native battles/tournament, cursor replay after every command, duplicate rejection and world numeric immutability.
Synthetic completion markers isolate world scheduling; full-story/Core-history/production UI must be validated by root's independent integration runner.
