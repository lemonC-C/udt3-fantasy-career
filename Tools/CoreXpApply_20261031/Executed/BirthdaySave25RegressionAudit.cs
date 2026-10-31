#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;
using UnityEditor;
using UnityEngine;

namespace UDT3.EditorTools
{
    /// <summary>
    /// Birthday/Save25 domain checks using only new in-memory fixtures. Synthetic zero-XP
    /// activity inputs exercise real plan/receipt/calendar boundaries, not production balance.
    /// No owner file, default save slot, scene, network, or disk save API is accessed.
    /// </summary>
    public static class BirthdaySave25RegressionAudit
    {
        // Optional isolated-batch checks live outside the production Editor assembly.
        // Keep this module independently compilable without a Tools-folder helper.
        public static Action<RunState> ReservedWorkEnvelopeAudit;
        public static Action<RunState> PaidUnconsumedWorkEnvelopeAudit;
        private const string ActivityId = "ACT_TRAIN_SELF_STAMINA_BASIC";
        private static int assertions, resumes, settledSlots, celebrations, consumedBonusTokens, expiredBonusTokens;
        [Serializable] private sealed class Receipt
        {
            public string status, scope;
            public int assertions, memoryResumes, settledActivitySlots, completedBirthdays, fiveYearBirthdays;
            public int consumedBirthdayBonusTokens, expiredUnusedBirthdayBonusTokens;
            public bool readOwnerSave, usedSyntheticActivityRules;
        }
        private sealed class Fixture
        {
            public readonly LifeCalendar Calendar = new LifeCalendar(3, 5, 4);
            public readonly LifeResourcePolicy ResourcePolicy = new LifeResourcePolicy(100, 0, 100, 30, 0, 80,
                new[] { 100, 100, 100, 100, 100 }, Array.Empty<int>(), 0,
                new[] { 30, 60, 80 }, new[] { 20, 50, 80 });
            public RunState Run;
            public HalfMonthXpProgression Life;
            public readonly Func<string, bool> IsKnown;
            public readonly Func<string, ActivityGrowthInput> ResolveGrowth;
            public readonly Func<string, ActivityResourceInput> ResolveResource;
            public Fixture(int month = 3, int day = 1, IReadOnlyList<PlanActivityCard> bonusCards = null)
            {
                var cardMap = (bonusCards ?? Array.Empty<PlanActivityCard>()).ToDictionary(x => x.ActivityId.Value, StringComparer.Ordinal);
                IsKnown = id => Known(id) || cardMap.ContainsKey(id);
                ResolveGrowth = id => Known(id) ? Growth(id) : cardMap.TryGetValue(id, out var card) ? card.CreateGrowthInput() : null;
                ResolveResource = id => Known(id) ? ResourcesFor(id) : cardMap.TryGetValue(id, out var card)
                    ? new ActivityResourceInput(id, card.ModeId.Value == "WORK" ? 16 : 0, 5, 4,
                        card.ModeId.Value == "WORK", card.ModeId.Value == "WORK" ? card.PrimaryStatId.Value : null) : null;
                var player = PlayerState.CreateLifeInitialState(100);
                Check(player.SetPlayerName("생일 합성 검수") && player.TrySetBirthday(Calendar, month, day), "Synthetic identity failed.");
                Run = RunState.CreateDebugInitialState("EV_CORE_C01", "N_C01_OPEN_00", player);
                Life = new HalfMonthXpProgression(Calendar, player, IsKnown, ResolveGrowth, StatXpOverflowPolicy.RequireDecision,
                    ResourcePolicy, ResolveResource);
                Sync();
                Check(Run.SaveVersion == RunState.CurrentSaveVersion && Run.Birthdays != null && Run.Birthdays.EligibleFromHalfMonthOffset == 0,
                    "A fresh Save25 fixture did not start with an empty current birthday ledger.");
            }
            public void Sync() => Run.SetLifeProgress(Life.CaptureState(), Life.HalfMonthOffset, false);
            public void Settle()
            {
                for (int slot = 0; slot < 4; slot++) Check(Life.Plan.TrySetSlot(slot, ActivityId, out _), "Synthetic activity choice failed.");
                Check(Life.TryConfirmPlan(out var failure), "Synthetic plan could not be confirmed: " + failure);
                for (int slot = 0; slot < 4; slot++)
                {
                    Check(Life.TryApplySlot(Life.Plan, slot, out _, out failure), "Synthetic activity settlement failed: " + failure);
                    settledSlots++;
                }
                Sync();
            }
            public void Next()
            {
                Check(Life.TryStartNextPlan(Life.Plan, out var failure), "Birthday blocked the next life plan: " + failure);
                Sync();
            }
        }
        private static bool Known(string id) => id == ActivityId;
        private static ActivityGrowthInput Growth(string id) => Known(id) ? new ActivityGrowthInput(id, (string)null, 0) : null;
        private static ActivityResourceInput ResourcesFor(string id) => Known(id) ? new ActivityResourceInput(id, 0, 5, 4) : null;

        public static void Execute()
        {
            if (Application.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("Birthday integration audit requires EditMode.");
            assertions = resumes = settledSlots = celebrations = consumedBonusTokens = expiredBonusTokens = 0;
            Check(RunState.CurrentSaveVersion >= 24, "Birthday integration requires Save25.");
            FiveYearCalendar();
            FewerGuests();
            UnscheduledMeetings();
            MigrationAndEnvelope();
            BonusReceipts();
            var result = new Receipt { status = "PASS", assertions = assertions, memoryResumes = resumes,
                settledActivitySlots = settledSlots, completedBirthdays = celebrations, fiveYearBirthdays = 5,
                consumedBirthdayBonusTokens = consumedBonusTokens, expiredUnusedBirthdayBonusTokens = expiredBonusTokens, readOwnerSave = false,
                usedSyntheticActivityRules = true,
                scope = "Pure-memory birthday service + real plan/calendar receipts + Save25 JSON. Not a Core story playthrough, UI playtest, production balance test or disk-save test." };
            string path = "D:/unity/project/UDT3/Review/core_xp_apply_20261031/birthday-save25-regression.json";
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(path, JsonUtility.ToJson(result, true));
            Debug.Log("[UDT3] BIRTHDAY INTEGRATION AUDIT PASS | Assertions:" + assertions + " | FiveYearCalendar:120half/480slots/5birthdays" +
                " | CursorMemoryResumes:" + resumes + " | TopMetNPCsAndTies:PASS | FirstAttendanceInFifthBirthday:PASS" +
                " | DuplicateReward:UNCHANGED | Legacy23:NONRETROACTIVE | Save25MissingLedger:REJECTED | OwnerSaveAccess:False");
        }

        private static void FiveYearCalendar()
        {
            var fixture = new Fixture();
            // Three equal, genuinely recorded interaction candidates. Affinity ties use ID order.
            Meet(fixture.Run, "NPC_HERBALIST", 20, 0);
            Meet(fixture.Run, "NPC_CHIEF", 20, 0);
            Meet(fixture.Run, "NPC_BLACKSMITH", 20, 0);
            // A deliberately high number alone must never fabricate an actual meeting.
            var neverMet = fixture.Run.RelationStates.GetOrCreate("NPC_HUNTER");
            JsonUtility.FromJsonOverwrite("{\"familiarity\":99}", neverMet);
            Check(!BirthdayService.HasMet(fixture.Run, "NPC_HUNTER") && neverMet.LastMeaningfulInteractionIndex == -1,
                "Affinity alone created encounter evidence.");
            for (int offset = 0; offset < fixture.Calendar.TotalHalfMonths; offset++)
            {
                Check(fixture.Life.HalfMonthOffset == offset, "Calendar offset diverged.");
                if (offset == 96) Meet(fixture.Run, "NPC_HUNTER", 0, offset);
                fixture.Settle();
                bool expectedBirthday = offset % 24 == 0;
                if (offset == 0)
                {
                    fixture.Run.SetLifeProgress(fixture.Life.CaptureState(), offset, true);
                    Check(!BirthdayService.TryBegin(fixture.Run, fixture.Calendar, out _, out _), "A Core-active boundary admitted a birthday.");
                    fixture.Sync();
                }
                bool began = BirthdayService.TryBegin(fixture.Run, fixture.Calendar, out var occurrence, out string reason);
                Check(began == expectedBirthday, "Birthday due-ness differs from the recurring calendar: " + reason);
                if (began)
                {
                    int ordinal = offset / 24 + 1;
                    Check(occurrence.CelebrationNumber == ordinal && occurrence.HalfMonthOffset == offset &&
                        occurrence.CalendarYear == 1225 + ordinal - 1, "Birthday ordinal/date binding is incorrect.");
                    Check(occurrence.Attendees.Count == 5 && occurrence.Attendees.Take(3).Select(x => x.ParticipantId)
                        .SequenceEqual(BirthdayDialogueCatalog.FixedFriendIds) && occurrence.Attendees.Take(3).All(x => x.IsFriend && x.AttendanceNumber == 0),
                        "The three fixed friends were not preserved without individual attendance counters.");
                    var npcs = occurrence.Attendees.Where(x => !x.IsFriend).ToArray();
                    if (ordinal < 5)
                        Check(npcs.Select(x => x.ParticipantId).SequenceEqual(new[] { "NPC_BLACKSMITH", "NPC_CHIEF" }) &&
                            npcs.All(x => x.AttendanceNumber == ordinal), "Top-two known NPC affinity selection or ID tie-break changed.");
                    else
                    {
                        Check(npcs[0].ParticipantId == "NPC_HUNTER" && npcs[0].AttendanceNumber == 1 &&
                            npcs[1].ParticipantId == "NPC_BLACKSMITH" && npcs[1].AttendanceNumber == 5,
                            "An individual attendance was inferred from the fifth birthday.");
                        Check(BirthdayService.TryGetDialogue(occurrence, out var dialogue, out reason), reason);
                        Check(dialogue.Lines.Single(x => x.SpeakerId == "NPC_HUNTER").Text == "축하해.",
                            "Ethan's first attendance did not use the short approved line.");
                    }
                    Check(BirthdayService.TryBegin(fixture.Run, fixture.Calendar, out var same, out reason) && ReferenceEquals(same, occurrence),
                        "Re-entering an active birthday replaced its frozen participant selection.");
                    Check(!BirthdayService.TryComplete(fixture.Run, fixture.Calendar, occurrence.OccurrenceId, out _),
                        "A birthday paid rewards before its final line.");
                    Check(BirthdayService.TryAdvance(fixture.Run, occurrence.OccurrenceId, 0, out reason), reason);
                    string advanced = JsonUtility.ToJson(fixture.Run.Birthdays);
                    Check(!BirthdayService.TryAdvance(fixture.Run, occurrence.OccurrenceId, 0, out _) && advanced == JsonUtility.ToJson(fixture.Run.Birthdays),
                        "A stale click advanced the dialogue twice.");
                    Check(BirthdayService.TryAdvance(fixture.Run, occurrence.OccurrenceId, 1, out reason), reason);
                    RoundTrip(fixture);
                    occurrence = fixture.Run.Birthdays.Active;
                    Check(occurrence != null && occurrence.LineIndex == 2 && occurrence.CelebrationNumber == ordinal,
                        "Mid-dialogue JSON resume moved the saved cursor or scene.");
                    Check(BirthdayService.TrySkipToLast(fixture.Run, occurrence.OccurrenceId, out reason), reason);
                    RoundTrip(fixture);
                    occurrence = fixture.Run.Birthdays.Active;
                    Check(occurrence.LineIndex == occurrence.LineCount - 1 && !occurrence.RewardsCommitted,
                        "Skip or final-line resume paid an unfinished birthday.");
                    int energy = fixture.Run.PlayerState.EnergyBudgetCurrent, gold = fixture.Run.PlayerState.Gold;
                    Check(fixture.Run.PlayerState.Fatigue > 0, "Synthetic fatigue fixture did not exercise recovery.");
                    string stats = StatSnapshot(fixture.Run.PlayerState);
                    var beforeAffinity = occurrence.Attendees.ToDictionary(x => x.ParticipantId,
                        x => fixture.Run.RelationStates.GetFamiliarityOrDefault(x.ParticipantId), StringComparer.Ordinal);
                    Check(BirthdayService.TryComplete(fixture.Run, fixture.Calendar, occurrence.OccurrenceId, out reason), reason);
                    celebrations++;
                    Check(fixture.Run.PlayerState.Fatigue == 0 && fixture.Run.PlayerState.EnergyBudgetCurrent == energy && fixture.Run.PlayerState.Gold == gold,
                        "Birthday recovery changed energy or Gold, or failed to clear fatigue.");
                    Check(StatSnapshot(fixture.Run.PlayerState) == stats, "Birthday recovery changed stat progress.");
                    foreach (var participant in occurrence.Attendees)
                        Check(fixture.Run.RelationStates.GetFamiliarityOrDefault(participant.ParticipantId) == Math.Min(100, beforeAffinity[participant.ParticipantId] + 10),
                            "A friend or NPC affinity reward differs from the capped +10 contract.");
                    string after = JsonUtility.ToJson(fixture.Run);
                    Check(BirthdayService.TryComplete(fixture.Run, fixture.Calendar, occurrence.OccurrenceId, out reason) &&
                        after == JsonUtility.ToJson(fixture.Run), "Retrying birthday completion duplicated or changed a reward.");
                    Check(!BirthdayService.TryBegin(fixture.Run, fixture.Calendar, out _, out _) && fixture.Run.Birthdays.Occurrences.Count == ordinal,
                        "A completed birthday was added again at the same date.");
                    RoundTrip(fixture);
                }
                if (offset + 1 < fixture.Calendar.TotalHalfMonths) fixture.Next();
            }
            Check(fixture.Run.Birthdays.Occurrences.Count == 5 && fixture.Run.Birthdays.Occurrences.All(x => x.RewardsCommitted),
                "Five-year recurring birthday count differs.");
            Check(fixture.Run.Birthdays.AttendanceCount("NPC_BLACKSMITH") == 5 && fixture.Run.Birthdays.AttendanceCount("NPC_CHIEF") == 4 &&
                fixture.Run.Birthdays.AttendanceCount("NPC_HUNTER") == 1 && fixture.Run.Birthdays.AttendanceCount("NPC_HERBALIST") == 0 &&
                fixture.Run.Birthdays.AttendanceCount("FRIEND_URIYA") == 0, "Individual/fixed-friend attendance history was miscounted.");
            foreach (string friend in BirthdayDialogueCatalog.FixedFriendIds)
                Check(fixture.Run.RelationStates.GetFamiliarityOrDefault(friend) == 50, "Fixed friend did not receive five +10 birthday rewards.");
        }

        private static void FewerGuests()
        {
            foreach (int guestCount in new[] { 0, 1 })
            {
                var fixture = new Fixture();
                if (guestCount == 1) Meet(fixture.Run, "NPC_CHIEF", 10, 0);
                fixture.Settle();
                Check(BirthdayService.TryBegin(fixture.Run, fixture.Calendar, out var occurrence, out string reason), reason);
                Check(occurrence.Attendees.Count == 3 + guestCount, "Fewer known NPCs changed the fixed-friend selection.");
                Check(BirthdayService.TryGetDialogue(occurrence, out var sequence, out reason), reason);
                Check(sequence.Lines.Count(x => BirthdayDialogueCatalog.IsRegularNpcId(x.SpeakerId)) == guestCount,
                    "A missing guest was invented in the dialogue.");
                Check(BirthdayService.TrySkipToLast(fixture.Run, occurrence.OccurrenceId, out reason) &&
                    BirthdayService.TryComplete(fixture.Run, fixture.Calendar, occurrence.OccurrenceId, out reason), reason);
                celebrations++;
                RoundTrip(fixture);
            }
        }

        private static void MigrationAndEnvelope()
        {
            var fixture = new Fixture(); fixture.Settle();
            Check(RunStateJsonSerializer.TrySerialize(fixture.Run, out string current), "Current synthetic Save25 could not serialize.");
            string missing = WithoutBirthday(current, fixture.Run);
            Check(!RunStateJsonSerializer.TryDeserialize(missing, out _), "Save25 silently accepted a missing birthday ledger.");
            Check(!RunStateJsonSerializer.TryDeserialize(current.Replace("\"birthdayProgress\":" + JsonUtility.ToJson(fixture.Run.Birthdays),
                "\"birthdayProgress\":null"), out _), "Save25 silently accepted a null birthday ledger.");
            string legacy = WithoutCoreXp(missing, fixture.Run).Replace("\"saveVersion\":"+RunState.CurrentSaveVersion, "\"saveVersion\":23").Replace(",\"wageBonusPercent\":0", "");
            Check(legacy != missing, "Synthetic Save23 fixture retained the current version.");
            Check(RunStateJsonSerializer.TryDeserialize(legacy, out var migrated), "Genuine legacy Save23 was rejected.");
            Check(migrated.TryUpgradeLegacyVersion(), "Genuine legacy Save23 did not migrate to the current birthday envelope.");
            Check(migrated.SaveVersion == RunState.CurrentSaveVersion && migrated.Birthdays.EligibleFromHalfMonthOffset == fixture.Run.HalfMonthIndex + 1 &&
                migrated.Birthdays.Occurrences.Count == 0, "Legacy migration fabricated past birthdays or an incorrect eligibility floor.");
            fixture.Run = migrated;
            RestoreLife(fixture);
            Check(!BirthdayService.TryBegin(fixture.Run, fixture.Calendar, out _, out _) && fixture.Run.Birthdays.Occurrences.Count == 0,
                "Migrating an existing birthday-half plan paid a retroactive birthday.");
            fixture.Next();
            fixture.Settle();
            Check(!BirthdayService.TryBegin(fixture.Run, fixture.Calendar, out _, out _), "The next half-month replayed the skipped old birthday.");
            RoundTrip(fixture);
            string mixed = current.Replace("\"saveVersion\":"+RunState.CurrentSaveVersion, "\"saveVersion\":23");
            Check(!RunStateJsonSerializer.TryDeserialize(mixed, out _), "A legacy version carrying a new birthday ledger was accepted.");
        }

        private static void UnscheduledMeetings()
        {
            var fixture = new Fixture();
            var chief = fixture.Run.RelationStates.GetOrCreate("NPC_CHIEF");
            JsonUtility.FromJsonOverwrite("{\"familiarity\":100}", chief);
            Check(!BirthdayService.HasMet(fixture.Run, "NPC_CHIEF"), "Capped affinity alone fabricated onboarding.");
            Check(TrustQuestService.TryRecordUnscheduledAffinity(fixture.Run, "NPC_CHIEF", 1, "CHIEF_ONBOARDING", out var receipt, out string reason), reason);
            Check(receipt.ActualDelta == 0 && chief.LastMeaningfulInteractionIndex == -1 && BirthdayService.HasMet(fixture.Run, "NPC_CHIEF"),
                "A recorded actual onboarding at the affinity cap was treated as an unknown NPC.");
            Check(TrustQuestService.TryRecordUnscheduledAffinity(fixture.Run, "NPC_HUNTER", 10, "Birthday1|AUDIT_NEGATIVE_MEETING_PROOF", out _, out reason), reason);
            Check(!BirthdayService.HasMet(fixture.Run, "NPC_HUNTER"), "The birthday's own affinity receipt fabricated earlier meeting evidence.");
            fixture.Settle();
            Check(BirthdayService.TryBegin(fixture.Run, fixture.Calendar, out var occurrence, out reason), reason);
            Check(occurrence.Attendees.Count == 4 && occurrence.Attendees[3].ParticipantId == "NPC_CHIEF",
                "Actual onboarding proof or rejection of self-generated birthday evidence changed selection.");
        }

        private static void BonusReceipts()
        {
            Check(BirthdayService.BonusPercent == 25, "Birthday bonus differs from the approved temporary +25% rule.");
            var catalog = AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
            Check(catalog != null, "Actual activity identities are missing from the bonus audit.");
            var herbalWork = BonusCard(catalog, "NPC_HERBALIST", "WORK");
            var herbalLearn = BonusCard(catalog, "NPC_HERBALIST", "LEARN");
            var smithWork = BonusCard(catalog, "NPC_BLACKSMITH", "WORK");
            var smithLearn = BonusCard(catalog, "NPC_BLACKSMITH", "LEARN");
            var allCards = new[] { herbalWork, herbalLearn, smithWork, smithLearn };
            foreach (bool independentNpcs in new[] { false, true })
            {
                var fixture = new Fixture(bonusCards: allCards);
                Meet(fixture.Run, "NPC_HERBALIST", 20, 0); Meet(fixture.Run, "NPC_BLACKSMITH", 20, 0);
                fixture.Settle();
                Check(BirthdayService.TryBegin(fixture.Run, fixture.Calendar, out var occurrence, out string reason), reason);
                Check(BirthdayService.TrySkipToLast(fixture.Run, occurrence.OccurrenceId, out reason), reason);
                IReadOnlyList<PlanActivityCard> eligible = independentNpcs ? allCards : new[] { herbalWork, herbalLearn, smithWork };
                Check(BirthdayService.TryComplete(fixture.Run, fixture.Calendar, occurrence.OccurrenceId, eligible, out reason), reason);
                celebrations++;
                Check(fixture.Run.Birthdays.BonusTokens.Count == (independentNpcs ? 4 : 3) &&
                    fixture.Run.Birthdays.BonusTokens.All(x => !x.Consumed && x.ValidHalfMonthOffset == 1),
                    "Birthday completion did not freeze one token per eligible NPC and category for the next half-month.");
                fixture.Next();
                var chosen = independentNpcs ? new[] { herbalWork, smithWork, herbalLearn, smithLearn }
                    : new[] { herbalWork, herbalWork, herbalLearn, herbalLearn };
                for (int slot = 0; slot < chosen.Length; slot++)
                    Check(fixture.Life.Plan.TrySetSlot(slot, chosen[slot].ActivityId.Value, out _), "Bonus plan activity selection failed.");
                fixture.Sync();
                // This fixture explicitly grants the first matching occurrence. The actual UI
                // reservation/decorator selection is checked separately by the PlayMode audit.
                Func<int, bool> receives = slot => independentNpcs || slot == 0 || slot == 2;
                fixture.Life.SetSlotRewardDecorators((slot, input) =>
                {
                    if (!receives(slot) || chosen[slot].ModeId.Value != "LEARN") return input;
                    return new ActivityGrowthInput(input.ActivityId, input.XpGrants.Select(x => new ActivityStatXpGrant(x.StatId, x.Xp + x.Xp / 4)));
                }, (slot, input) =>
                {
                    if (!receives(slot) || chosen[slot].ModeId.Value != "WORK") return input;
                    return new ActivityResourceInput(input.ActivityId, input.GoldDeltaBase, input.EnergyCost, input.FatigueDelta,
                        input.IsWage, input.EfficiencyStatId, 25);
                });
                string unconsumed = JsonUtility.ToJson(fixture.Run.Birthdays);
                Check(fixture.Life.TryPreviewResourcePlan(out _, out var failure), "Birthday resource preview failed: " + failure);
                Check(fixture.Life.TryPreviewResourcePlan(out _, out failure) && JsonUtility.ToJson(fixture.Run.Birthdays) == unconsumed,
                    "A repeated resource preview consumed birthday rewards.");
                Check(fixture.Life.TryConfirmPlan(out failure), "Birthday plan confirmation failed: " + failure);
                fixture.Sync();
                ReservedWorkEnvelopeAudit?.Invoke(fixture.Run);
                Check(JsonUtility.ToJson(fixture.Run.Birthdays) == unconsumed && fixture.Run.Birthdays.BonusTokens.All(x => !x.Consumed),
                    "Confirming a plan consumed birthday rewards before execution.");
                Check(BirthdayService.TryQuoteBonus(fixture.Run, herbalWork, 0, 16, fixture.ResolveGrowth(herbalWork.ActivityId.Value), out var early, out reason)
                    && early != null, "Available work bonus could not be quoted: " + reason);
                Check(!BirthdayService.TryConsumeBonus(fixture.Run, early, out _) && JsonUtility.ToJson(fixture.Run.Birthdays) == unconsumed,
                    "An unpaid activity consumed the available birthday token.");
                Check(BirthdayService.TryQuoteBonus(fixture.Run, herbalWork, 1, 16, fixture.ResolveGrowth(herbalWork.ActivityId.Value), out var stale, out reason)
                    && stale != null, reason);
                Check(BirthdayService.TryQuoteBonus(fixture.Run, smithWork, 3, 16, fixture.ResolveGrowth(smithWork.ActivityId.Value), out var unusedQuote, out reason)
                    && unusedQuote != null, reason);
                if (!independentNpcs)
                    Check(BirthdayService.FindAvailableBonus(fixture.Run, smithLearn, 1) == null,
                        "A lesson that was not eligible at the birthday gained a later token.");
                // An unknown card is a deliberate negative fixture, never registered or saved.
                var lateLesson = JsonUtility.FromJson<PlanActivityCard>("{\"activityId\":{\"value\":\"ACT_BIRTHDAY_AUDIT_LATE_LESSON\"}," +
                    "\"modeId\":{\"value\":\"LEARN\"},\"ownerNpcId\":{\"value\":\"NPC_HERBALIST\"}}");
                Check(BirthdayService.FindAvailableBonus(fixture.Run, lateLesson, 1) == null,
                    "A later lesson was added to the frozen eligible activity list.");
                RoundTrip(fixture); // Confirmed, unpaid decorated inputs must restore without consuming them.
                Check(fixture.Run.Birthdays.BonusTokens.All(x => !x.Consumed), "Resuming an unpaid plan consumed birthday tokens.");
                int startingGold = fixture.Run.PlayerState.Gold;
                for (int slot = 0; slot < 4; slot++)
                {
                    var card = chosen[slot]; var baseXp = fixture.ResolveGrowth(card.ActivityId.Value);
                    Check(fixture.Life.TryApplySlot(fixture.Life.Plan, slot, out var receipt, out failure), "Birthday bonus activity failed: " + failure);
                    settledSlots++; fixture.Sync();
                    if (receives(slot) && card.ModeId.Value == "WORK")
                        PaidUnconsumedWorkEnvelopeAudit?.Invoke(fixture.Run);
                    int expectedGoldExtra = receives(slot) && card.ModeId.Value == "WORK" ? 4 : 0;
                    int expectedXpExtra = receives(slot) && card.ModeId.Value == "LEARN" ? baseXp.XpGrants.Sum(x => x.Xp / 4) : 0;
                    Check(receipt.ResourceChange.BonusGoldDelta == expectedGoldExtra && receipt.TotalAwardedXp == baseXp.TotalXp + expectedXpExtra,
                        "Actual paid receipt differs from the separate +25% work/learning reward.");
                    Check(BirthdayService.TryQuoteBonus(fixture.Run, card, slot, receipt.ResourceChange.BaseGoldDelta, baseXp, out var quote, out reason), reason);
                    if (receives(slot))
                    {
                        Check(quote != null && quote.ExtraGold == expectedGoldExtra && quote.TotalExtraXp == expectedXpExtra,
                            "The reward quote does not match the actual decorated receipt.");
                        Check(BirthdayService.TryConsumeBonus(fixture.Run, quote, out reason), reason); consumedBonusTokens++;
                        string paid = JsonUtility.ToJson(fixture.Run.Birthdays);
                        Check(BirthdayService.TryConsumeBonus(fixture.Run, quote, out reason) && paid == JsonUtility.ToJson(fixture.Run.Birthdays),
                            "Retrying the same receipt changed or duplicated token consumption.");
                        if (slot == 0)
                        {
                            Check(!BirthdayService.TryConsumeBonus(fixture.Run, stale, out _) && paid == JsonUtility.ToJson(fixture.Run.Birthdays),
                                "A stale quote consumed the same NPC/category at a different slot.");
                            Check(BirthdayService.FindAvailableBonus(fixture.Run, smithWork, 1) != null,
                                "One NPC's work consumed another NPC's independent work bonus.");
                        }
                        RoundTrip(fixture);
                    }
                    else Check(quote == null, "A repeated activity obtained a second bonus in the same NPC/category.");
                }
                Check(fixture.Run.PlayerState.Gold - startingGold == (independentNpcs ? 40 : 36),
                    "Actual plan Gold did not include two base wages and only the permitted extra rewards.");
                Check(fixture.Run.Birthdays.BonusTokens.Count(x => x.Consumed) == (independentNpcs ? 4 : 2),
                    "A category was consumed too often or an independent participant reward was lost.");
                if (!independentNpcs)
                {
                    var unused = fixture.Run.Birthdays.BonusTokens.Single(x => x.NpcId == "NPC_BLACKSMITH" && x.ModeId == "WORK");
                    Check(!unused.Consumed && BirthdayService.FindAvailableBonus(fixture.Run, smithWork, 1) != null,
                        "An unchosen participant's reward was consumed.");
                    fixture.Next();
                    Check(!unused.Consumed && BirthdayService.FindAvailableBonus(fixture.Run, smithWork, 2) == null,
                        "An unused token remained usable after the immediately next half-month.");
                    Check(!BirthdayService.TryConsumeBonus(fixture.Run, unusedQuote, out _), "An old half-month quote consumed an expired reward.");
                    Check(BirthdayService.TryQuoteBonus(fixture.Run, smithWork, 0, 16, fixture.ResolveGrowth(smithWork.ActivityId.Value), out var expired, out reason)
                        && expired == null, "An expired reward reappeared in a later plan.");
                    expiredBonusTokens++;
                    RoundTrip(fixture);
                }
            }
        }
        private static PlanActivityCard BonusCard(ActivityPlanCatalog catalog, string npc, string mode)
        {
            var card = catalog.Cards.Where(x => x.OwnerNpcId.Value == npc && x.ModeId.Value == mode)
                .OrderBy(x => x.ActivityId.Value, StringComparer.Ordinal).FirstOrDefault();
            Check(card != null, "Required production NPC/category identity is missing: " + npc + "/" + mode);
            return card;
        }

        private static string WithoutCoreXp(string json, RunState state)
        {
            string field = "\"coreXpRewards\":" + JsonUtility.ToJson(state.CoreXpRewards);
            Check(json.IndexOf(field, StringComparison.Ordinal) >= 0 && json.IndexOf(field, json.IndexOf(field, StringComparison.Ordinal) + field.Length,
                StringComparison.Ordinal) < 0, "Cannot identify exactly one synthetic birthday JSON field.");
            if (json.Contains(field + ",")) return json.Replace(field + ",", "");
            Check(json.Contains("," + field), "Birthday field cannot be removed from synthetic JSON.");
            return json.Replace("," + field, "");
        }
        private static string WithoutBirthday(string json, RunState state)
        {
            string field = "\"birthdayProgress\":" + JsonUtility.ToJson(state.Birthdays);
            Check(json.IndexOf(field, StringComparison.Ordinal) >= 0 && json.IndexOf(field, json.IndexOf(field, StringComparison.Ordinal) + field.Length,
                StringComparison.Ordinal) < 0, "Cannot identify exactly one synthetic birthday JSON field.");
            if (json.Contains(field + ",")) return json.Replace(field + ",", "");
            Check(json.Contains("," + field), "Birthday field cannot be removed from synthetic JSON.");
            return json.Replace("," + field, "");
        }
        private static void Meet(RunState run, string npc, int affinity, int interactionIndex)
        {
            Check(run.RelationStates.GetOrCreate(npc).TryAddFamiliarity(affinity, interactionIndex) && BirthdayService.HasMet(run, npc),
                "A synthetic meaningful interaction was not recorded.");
        }
        private static void RoundTrip(Fixture fixture)
        {
            string birthdayBefore = JsonUtility.ToJson(fixture.Run.Birthdays);
            Check(RunStateJsonSerializer.TrySerialize(fixture.Run, out string json), "Birthday memory JSON serialization failed.");
            Check(RunStateJsonSerializer.TryDeserialize(json, out var restored), "Birthday memory JSON deserialization failed.");
            Check(restored.TryUpgradeLegacyVersion(), "Birthday memory state validation failed after JSON resume.");
            Check(JsonUtility.ToJson(restored.Birthdays) == birthdayBefore, "JSON resume changed birthday selection, cursor, counters or reward receipts.");
            fixture.Run = restored; RestoreLife(fixture); resumes++;
        }
        private static void RestoreLife(Fixture fixture)
        {
            Check(fixture.Run.Birthdays.Validate(fixture.Run, out string reason) &&
                BirthdayService.ValidateCalendarBinding(fixture.Run, fixture.Calendar, out reason), reason);
            bool committed = fixture.Run.Birthdays.HasCompletedAt(fixture.Run.HalfMonthIndex);
            Check(HalfMonthXpProgression.TryRestore(fixture.Calendar, fixture.Run.PlayerState, fixture.IsKnown, fixture.ResolveGrowth, StatXpOverflowPolicy.RequireDecision,
                fixture.Run.LifeProgress, fixture.ResourcePolicy, fixture.ResolveResource, out var life, out reason, committed), reason);
            fixture.Life = life;
        }
        private static void Check(bool condition, string reason)
        { assertions++; if (!condition) throw new InvalidOperationException(reason); }
        private static string StatSnapshot(PlayerState player) => string.Join("|", player.Stats.Select(x =>
            x.StatId.Value + ":" + x.Value + ":" + x.Xp));
    }
}
#endif
