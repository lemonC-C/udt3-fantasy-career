#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;

namespace UDT3.EditorTools
{
    /// <summary>Memory fixtures only. Cap-policy branches are technical tests, not a content-policy approval.</summary>
    public static class PlanXpSettlementAudit
    {
        private const string Stamina = "STAT_STAMINA", Agility = "STAT_AGILITY";
        private const string A = "@audit-only/xp-a", B = "@audit-only/xp-b", Rest = "@audit-only/xp-zero";

        [MenuItem("UDT3/Debug/Life/Run Plan XP Settlement Audit")]
        public static void Execute()
        {
            string saveBefore = SaveSnapshot();
            try
            {
                AuditStatApplication();
                AuditCurrentPlayerPreview();
                AuditCapPoliciesAsTechnicalFixtures();
                AuditInvalidStatApplications();
                AuditSessionOrderAndFrozenContent();
                AuditSessionPreflightAndExternalChanges();
                AuditRoundTripAndUnrelatedState();
                AuditSerializedLayout();
                Require(SaveSnapshot() == saveBefore, "Memory settlement audit changed disk save existence/bytes.");
                Debug.Log("[UDT3] PLAN XP SETTLEMENT AUDIT PASS | ResidualXp:PASS | SequentialPlans:PASS" +
                    " | CurrentPlayerPreview:PASS | PreviewProgressReads:ONCE_PER_STAT" +
                    " | CapPending:BLOCKED_WITHOUT_MUTATION | ExplicitCapBranches:TECHNICAL_FIXTURES" +
                    " | InvalidInputsAndStates:REJECTED | FullPreflight:ATOMIC | SlotOrderAndDuplicates:GUARDED" +
                    " | FrozenContent:PASS | ExternalTargetChanges:REJECTED | Receipts:READ_ONLY" +
                    " | NonzeroXpJsonRoundTrip:PASS | UnrelatedState:UNCHANGED | SaveVersion:" + RunState.CurrentSaveVersion +
                    " | SerializedLayout:V" + RunState.CurrentSaveVersion + "_EXPECTED | Scope:MEMORY_XP_API | CursorPersistence:SEPARATE_LIFE_AUDIT | DiskWrites:NONE");
            }
            catch (Exception exception)
            {
                Debug.LogError("[UDT3] PLAN XP SETTLEMENT AUDIT FAIL | " + exception.Message);
                throw;
            }
        }

        public static void ExecuteWithRegression()
        {
            string persistent = Path.GetFullPath(Application.persistentDataPath)
                .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            if (!Application.isBatchMode || Application.isPlaying ||
                Application.companyName != "UDT3_AutomatedAudit" || Application.productName != "C02ResponsibilityConfirm" ||
                Path.GetFileName(persistent) != "C02ResponsibilityConfirm" ||
                Path.GetFileName(Path.GetDirectoryName(persistent)) != "UDT3_AutomatedAudit")
                throw new InvalidOperationException("XP settlement regression requires a disposable isolated batch project.");
            Execute();
            StatGrowthAudit.ExecuteWithRegression();
            Debug.Log("[UDT3] XP SETTLEMENT FOUNDATION AUDIT PASS");
        }

        private static void AuditStatApplication()
        {
            PlayerState current = PlayerFixture(13, 7);
            Apply(current, Stamina, 8, StatXpOverflowPolicy.RequireDecision, 13, 7, 14, 6, 0);
            string beforeZero = JsonUtility.ToJson(current);
            Apply(current, Stamina, 0, StatXpOverflowPolicy.RequireDecision, 14, 6, 14, 6, 0);
            Require(JsonUtility.ToJson(current) == beforeZero, "Zero XP changed a normalized player state.");
            PlayerState repeated = PlayerFixture();
            int[] values = { 10, 11, 12, 12, 13, 14, 15, 16, 16 };
            int[] progress = { 0, 0, 0, 8, 7, 6, 4, 2, 10 };
            for (int i = 0; i < 8; i++)
                Apply(repeated, Stamina, 8, StatXpOverflowPolicy.RequireDecision,
                    values[i], progress[i], values[i + 1], progress[i + 1], 0);
            Apply(repeated, Agility, 8, StatXpOverflowPolicy.RequireDecision, 10, 0, 11, 0, 0);
            Progress(repeated, Stamina, 16, 10);
            Progress(repeated, Agility, 11, 0);
            foreach (StatStateEntry stat in repeated.Stats)
                if (stat.StatId.Value != Stamina && stat.StatId.Value != Agility)
                    Require(stat.Value == 10 && stat.Xp == 0, "An unrelated stat changed.");
        }

        private static void AuditCurrentPlayerPreview()
        {
            PlayerState player = PlayerFixture(13, 7);
            string before = JsonUtility.ToJson(player);
            Dictionary<string, ActivityGrowthInput> content = Content();
            var reads = new Dictionary<string, int>(StringComparer.Ordinal);
            Func<string, ActivityGrowthInput> resolve = id => content.TryGetValue(id, out var item) ? item : null;
            Func<string, StatGrowthProgress> progress = id =>
            {
                reads.TryGetValue(id, out int count);
                reads[id] = count + 1;
                Require(player.TryGetStatProgress(id, out int value, out int xp), "Preview read an unknown/no-stat entry.");
                return new StatGrowthProgress(value, xp);
            };
            PlanGrowthPreview single = PlanGrowthPreviewCalculator.Evaluate(new[] { A }, resolve, progress);
            Require(single.TotalXp == 8 && single.Steps.Count == 1 && single.Stats.Count == 1 &&
                single.Steps[0].AwardedXp == 8 && single.Steps[0].Before.TotalXp == 32 &&
                single.Steps[0].Before.Value == 13 && single.Steps[0].Before.XpIntoCurrentValue == 7 &&
                single.Steps[0].After.TotalXp == 40 && single.Steps[0].After.Value == 14 &&
                single.Steps[0].After.XpIntoCurrentValue == 6,
                "Current-player preview confused newly awarded XP with existing cumulative XP.");
            StatGrowthPreview stat = single.Stats[0];
            Require(stat.StatId == Stamina && stat.AwardedXp == 8 && stat.Before.TotalXp == 32 &&
                stat.Growth.TotalXp == 40 && stat.Growth.Value == 14 && stat.Growth.XpIntoCurrentValue == 6 &&
                reads.Count == 1 && reads[Stamina] == 1, "Current-player stat preview/getter count mismatch.");
            reads.Clear();
            PlanGrowthPreview again = PlanGrowthPreviewCalculator.Evaluate(new[] { A }, resolve, progress);
            Require(again.TotalXp == single.TotalXp && again.Stats[0].Before.Equals(stat.Before) &&
                again.Stats[0].Growth.Equals(stat.Growth) && reads.Count == 1 && reads[Stamina] == 1,
                "Repeated current-player preview changed its result or reread a stat.");
            reads.Clear();
            PlanGrowthPreview mixed = PlanGrowthPreviewCalculator.Evaluate(new[] { A, B, A, Rest }, resolve, progress);
            Require(mixed.TotalXp == 24 && mixed.Stats.Count == 2 && reads.Count == 2 &&
                reads[Stamina] == 1 && reads[Agility] == 1 && mixed.Steps[2].Before.TotalXp == 40 &&
                mixed.Steps[2].After.TotalXp == 48 && mixed.Steps[2].After.Value == 15 &&
                mixed.Steps[2].After.XpIntoCurrentValue == 4 && mixed.Steps[3].AwardedXp == 0,
                "Repeated stat cards did not share one baseline read or the zero-XP entry requested a stat.");
            Require(single.Stats[0].Growth.TotalXp == 40 && single.TotalXp == 8 && JsonUtility.ToJson(player) == before,
                "Preview evaluation mutated PlayerState or an earlier preview.");
        }

        private static void AuditCapPoliciesAsTechnicalFixtures()
        {
            Reject(PlayerFixture(99, 51), Stamina, 8, StatXpOverflowPolicy.RequireDecision, StatXpFailure.CapPolicyPending);
            Reject(PlayerFixture(100, 7), Stamina, 0, StatXpOverflowPolicy.RequireDecision, StatXpFailure.CapPolicyPending);
            Apply(PlayerFixture(99, 51), Stamina, 1, StatXpOverflowPolicy.RequireDecision, 99, 51, 100, 0, 0);
            Apply(PlayerFixture(100, 0), Stamina, 0, StatXpOverflowPolicy.RequireDecision, 100, 0, 100, 0, 0);
            Apply(PlayerFixture(99, 51), Stamina, 8, StatXpOverflowPolicy.Discard, 99, 51, 100, 0, 7);
            PlayerState preserve = PlayerFixture(99, 51);
            Apply(preserve, Stamina, 8, StatXpOverflowPolicy.Preserve, 99, 51, 100, 7, 0);
            Apply(preserve, Stamina, 8, StatXpOverflowPolicy.Preserve, 100, 7, 100, 15, 0);
            Reject(PlayerFixture(100, int.MaxValue), Stamina, 1, StatXpOverflowPolicy.Preserve, StatXpFailure.Overflow);
            Apply(PlayerFixture(100, int.MaxValue), Stamina, int.MaxValue, StatXpOverflowPolicy.Discard,
                100, int.MaxValue, 100, 0, 2L * int.MaxValue);
        }

        private static void AuditInvalidStatApplications()
        {
            PlayerState player = PlayerFixture();
            foreach (string id in new[] { null, "", " ", "@audit-only/unknown", Stamina.ToLowerInvariant(),
                " " + Stamina, Stamina + " " })
            {
                Require(!player.TryGetStatProgress(id, out int value, out int xp) && value == 0 && xp == 0,
                    "Stat lookup normalized or accepted an unknown ID.");
                Reject(player, id, 8, StatXpOverflowPolicy.RequireDecision, StatXpFailure.UnknownStat);
            }
            Reject(player, Stamina, -1, StatXpOverflowPolicy.RequireDecision, StatXpFailure.InvalidAmount);
            Reject(player, Stamina, int.MinValue, StatXpOverflowPolicy.RequireDecision, StatXpFailure.InvalidAmount);
            Reject(player, Stamina, 8, (StatXpOverflowPolicy)int.MaxValue, StatXpFailure.InvalidPolicy);
            foreach (int value in new[] { 9, 101, int.MinValue, int.MaxValue })
                Reject(PlayerFixture(value, 0), Stamina, 8, StatXpOverflowPolicy.RequireDecision, StatXpFailure.InvalidState);
            foreach (int xp in new[] { -1, int.MinValue, 9, int.MaxValue })
                Reject(PlayerFixture(13, xp), Stamina, 8, StatXpOverflowPolicy.RequireDecision, StatXpFailure.InvalidState);
            PlayerState duplicate = PlayerFixture();
            SetStats(duplicate, new StatStateEntry(new StableId(Stamina), 10, 0),
                new StatStateEntry(new StableId(Stamina), 13, 7));
            Require(!duplicate.TryGetStatProgress(Stamina, out int duplicateValue, out int duplicateXp) &&
                duplicateValue == 0 && duplicateXp == 0, "Duplicate stat lookup selected an arbitrary entry.");
            Reject(duplicate, Stamina, 8, StatXpOverflowPolicy.RequireDecision, StatXpFailure.InvalidState);
        }

        private static void AuditSessionOrderAndFrozenContent()
        {
            PlayerState player = PlayerFixture();
            Dictionary<string, ActivityGrowthInput> content = Content();
            HalfMonthPlan plan = ConfirmedPlan(A, A, A, A);
            PlanXpSettlement session = Start(plan, player, content);
            Require(session.SlotCount == 4 && session.NextSlotIndex == 0 && !session.IsComplete &&
                session.Entries.Count == 4 && session.Receipts.Count == 0, "New session state mismatch.");
            RejectSlot(session, player, -1, PlanXpSettlementFailure.OutOfOrder);
            RejectSlot(session, player, 1, PlanXpSettlementFailure.OutOfOrder);
            RejectStart(plan, player, content, StatXpOverflowPolicy.RequireDecision, PlanXpSettlementFailure.AlreadyStarted);
            IList<ActivityGrowthInput> entries = session.Entries as IList<ActivityGrowthInput>;
            IList<PlanXpReceipt> receipts = session.Receipts as IList<PlanXpReceipt>;
            Require(entries != null && entries.IsReadOnly && receipts != null && receipts.IsReadOnly,
                "Session entries/receipts are not read-only.");
            ExpectThrows<NotSupportedException>(() => entries[0] = content[Rest], "Entry mutation");
            ExpectThrows<NotSupportedException>(() => receipts.Clear(), "Receipt mutation");
            // Starting a session freezes resolved effects; later authoring edits do not reinterpret its remaining slots.
            content[A] = new ActivityGrowthInput(A, Agility, 100);
            plan.BeginEdit();
            Require(plan.TrySetSlot(0, Rest, out _), "External plan edit fixture failed.");
            for (int i = 0; i < 4; i++)
            {
                ApplySlot(session, i, A, Stamina, 8);
                if (i < 3) RejectSlot(session, player, i, PlanXpSettlementFailure.OutOfOrder);
            }
            Progress(player, Stamina, 13, 7);
            Progress(player, Agility, 10, 0);
            Require(session.IsComplete && session.NextSlotIndex == 4 && session.Receipts.Count == 4,
                "Completed session did not retain exactly four receipts.");
            RejectSlot(session, player, 3, PlanXpSettlementFailure.AlreadyCompleted);
            PlanXpSettlement next = Start(ConfirmedPlan(A, A, A, A), player, Content());
            for (int i = 0; i < 4; i++) ApplySlot(next, i, A, Stamina, 8);
            Progress(player, Stamina, 16, 10);
            Require(session.Receipts[3].Change.AfterValue == 13 && session.Receipts[3].Change.AfterXp == 7,
                "A later plan changed an earlier receipt.");

            PlanXpSettlement zero = Start(ConfirmedPlan(Rest, Rest, Rest, Rest), player, Content());
            string before = JsonUtility.ToJson(player);
            for (int i = 0; i < 4; i++) ApplySlot(zero, i, Rest, "", 0);
            Require(zero.IsComplete && zero.NextSlotIndex == 4 && JsonUtility.ToJson(player) == before,
                "No-stat zero-XP slots changed the player or failed to advance once.");

            PlayerState mixedPlayer = PlayerFixture(13, 7);
            PlanXpSettlement mixed = Start(ConfirmedPlan(A, B, Rest, A), mixedPlayer, Content());
            ApplySlot(mixed, 0, A, Stamina, 8);
            ApplySlot(mixed, 1, B, Agility, 8);
            ApplySlot(mixed, 2, Rest, "", 0);
            ApplySlot(mixed, 3, A, Stamina, 8);
            Progress(mixedPlayer, Stamina, 15, 4);
            Progress(mixedPlayer, Agility, 11, 0);
            Require(mixed.Receipts[3].Change.BeforeValue == 14 && mixed.Receipts[3].Change.BeforeXp == 6,
                "Mixed-stat settlement lost the earlier target progression.");
        }

        private static void AuditSessionPreflightAndExternalChanges()
        {
            PlayerState player = PlayerFixture();
            Dictionary<string, ActivityGrowthInput> late = Content();
            late[Rest] = new ActivityGrowthInput(Rest, "", 8);
            HalfMonthPlan plan = ConfirmedPlan(A, A, A, Rest);
            RejectStart(plan, player, late, StatXpOverflowPolicy.RequireDecision, PlanXpSettlementFailure.InvalidContent);
            late[Rest] = new ActivityGrowthInput(Rest, "", 0);
            Start(plan, player, late); // A rejected preflight must not consume the plan's one-start token.
            RejectStart(ConfirmedPlan(A, A, A, A), PlayerFixture(99, 21), Content(),
                StatXpOverflowPolicy.RequireDecision, PlanXpSettlementFailure.CapPolicyPending);
            var unconfirmed = new HalfMonthPlan(4, id => id == A);
            RejectStart(unconfirmed, player, Content(), StatXpOverflowPolicy.RequireDecision, PlanXpSettlementFailure.NotConfirmed);
            RejectStart(ConfirmedPlan(A, A, A, A), player, Content(), (StatXpOverflowPolicy)int.MaxValue,
                PlanXpSettlementFailure.InvalidPolicy);
            RejectStart(ConfirmedPlan(A, A, A, A), PlayerFixture(13, 9), Content(), StatXpOverflowPolicy.RequireDecision,
                PlanXpSettlementFailure.InvalidPlayerState);

            PlayerState external = PlayerFixture();
            PlanXpSettlement session = Start(ConfirmedPlan(A, A, A, A), external, Content());
            SetProgress(external, Agility, 20, 0); // Unrelated stat changes do not invalidate a target-only settlement.
            ApplySlot(session, 0, A, Stamina, 8);
            Progress(external, Agility, 20, 0);
            SetProgress(external, Stamina, 13, 7);
            RejectSlot(session, external, 1, PlanXpSettlementFailure.PlayerStateChanged);
            SetStats(external, new StatStateEntry(new StableId(Agility), 20, 0));
            RejectSlot(session, external, 1, PlanXpSettlementFailure.PlayerStateChanged);
        }

        private static void AuditRoundTripAndUnrelatedState()
        {
            RunState run = RunState.CreateDebugInitialState("EV_CORE_C02", "N_C02_OPEN_00");
            JsonUtility.FromJsonOverwrite("{\"runSeed\":71,\"halfMonthIndex\":9}", run);
            JsonUtility.FromJsonOverwrite("{\"gold\":73,\"fatigue\":9,\"energyBudgetCurrent\":81}", run.PlayerState);
            string unrelated = WithoutStats(run);
            PlanXpSettlement session = Start(ConfirmedPlan(A, A, A, A), run.PlayerState, Content());
            for (int i = 0; i < 4; i++) ApplySlot(session, i, A, Stamina, 8);
            Progress(run.PlayerState, Stamina, 13, 7);
            Require(WithoutStats(run) == unrelated, "XP settlement changed unrelated resources/calendar/Core/evidence/memory.");
            Require(RunStateJsonSerializer.TrySerialize(run, out string json), "RunState serialization failed.");
            Require(RunStateJsonSerializer.TryDeserialize(json, out RunState loaded), "RunState deserialization failed.");
            Require(loaded.SaveVersion == RunState.CurrentSaveVersion && run.SaveVersion == RunState.CurrentSaveVersion && WithoutStats(loaded) == unrelated,
                "SaveVersion or unrelated payload changed in JSON round-trip.");
            Progress(loaded.PlayerState, Stamina, 13, 7);
            PlanXpSettlement next = Start(ConfirmedPlan(A, A, A, A), loaded.PlayerState, Content());
            for (int i = 0; i < 4; i++) ApplySlot(next, i, A, Stamina, 8);
            Progress(loaded.PlayerState, Stamina, 16, 10);
            Progress(run.PlayerState, Stamina, 13, 7);
            Require(WithoutStats(loaded) == unrelated, "Post-load growth changed unrelated state.");
            // The deserialized PlayerState continues XP; no settlement cursor/resume contract is implied.
        }

        private static void AuditSerializedLayout()
        {
            Fields(typeof(StatStateEntry), "statId", "value", "xp");
            Fields(typeof(PlayerState), "gold", "fatigue", "energyBudgetCurrent", "playerName", "stats",
                "inventoryIds", "accessIds", "techniqueIds", "knowledgeIds", "birthday");
            Fields(typeof(VisitOutcomeState), "halfMonthOffset", "npcId", "sourceEventId", "explicitTest", "receipt");
            Fields(typeof(VisitPreludeProgress), "preludeId", "contentVersion", "halfMonthOffset", "slotIndex", "npcId", "activityId",
                "nextSceneId", "nextContentVersion", "nextOpeningNodeId", "lineIndex", "lineCount", "completed", "explicitTest", "sourceEventId");
            Fields(typeof(RunState), "visitPrelude", "visitAbsences", "saveVersion", "runId", "runSeed", "halfMonthIndex", "hasLifeProgress", "lifeProgress", "lifeCoreVisitActive", "routineDialogue", "currentEventId", "currentNodeId",
                "activeCoreEventState", "eventStates", "playerState", "memoryState", "relationStates", "jobEvidenceState", "styleState", "coreMigrationReceipts",
                "hasCalendarPlacements", "calendarPlacements");
            Fields(typeof(CalendarPlacementState), "schemaVersion", "runSeed", "rulesFingerprint", "birthdaySnapshot", "placements");
            Fields(typeof(CalendarPlacement), "eventId", "windowId", "halfMonthOffset");
        }

        private static void Apply(PlayerState player, string stat, int amount, StatXpOverflowPolicy policy,
            int beforeValue, int beforeXp, int afterValue, int afterXp, long discarded)
        {
            Require(player.TryApplyStatXp(stat, amount, policy, out StatXpChange change, out StatXpFailure failure) &&
                failure == StatXpFailure.None, "XP application failed: " + failure);
            Require(change.StatId == stat && change.BeforeValue == beforeValue && change.BeforeXp == beforeXp &&
                change.AfterValue == afterValue && change.AfterXp == afterXp && change.AwardedXp == amount &&
                change.DiscardedXp == discarded, "XP change receipt mismatch.");
            Progress(player, stat, afterValue, afterXp);
        }
        private static void Reject(PlayerState player, string stat, int amount, StatXpOverflowPolicy policy, StatXpFailure expected)
        {
            string before = JsonUtility.ToJson(player);
            Require(!player.TryApplyStatXp(stat, amount, policy, out StatXpChange change, out StatXpFailure failure) &&
                failure == expected && change.Equals(default(StatXpChange)), "Wrong stat rejection: " + failure + ", expected " + expected);
            Require(JsonUtility.ToJson(player) == before, "Rejected XP application changed player state.");
        }
        private static void Progress(PlayerState player, string id, int value, int xp)
        {
            Require(player.TryGetStatProgress(id, out int actualValue, out int actualXp) && actualValue == value && actualXp == xp,
                "Stored progression mismatch: " + id + " expected " + value + "/" + xp);
        }
        private static Dictionary<string, ActivityGrowthInput> Content() => new Dictionary<string, ActivityGrowthInput>(StringComparer.Ordinal) {
            { A, new ActivityGrowthInput(A, Stamina, 8) }, { B, new ActivityGrowthInput(B, Agility, 8) },
            { Rest, new ActivityGrowthInput(Rest, "", 0) } };
        private static HalfMonthPlan ConfirmedPlan(params string[] ids)
        {
            var plan = new HalfMonthPlan(ids.Length, id => id == A || id == B || id == Rest);
            for (int i = 0; i < ids.Length; i++) Require(plan.TrySetSlot(i, ids[i], out _), "Plan fixture setup failed.");
            Require(plan.TryConfirm(out _, out _), "Plan fixture confirmation failed.");
            return plan;
        }
        private static PlanXpSettlement Start(HalfMonthPlan plan, PlayerState player, Dictionary<string, ActivityGrowthInput> content)
        {
            string before = JsonUtility.ToJson(player);
            Require(PlanXpSettlement.TryCreate(plan, player, id => content.TryGetValue(id, out var item) ? item : null,
                StatXpOverflowPolicy.RequireDecision, out PlanXpSettlement session, out PlanXpSettlementFailure failure) &&
                failure == PlanXpSettlementFailure.None && session != null, "Session creation failed: " + failure);
            Require(JsonUtility.ToJson(player) == before, "Preflight applied XP before an explicit slot application.");
            return session;
        }
        private static void RejectStart(HalfMonthPlan plan, PlayerState player, Dictionary<string, ActivityGrowthInput> content,
            StatXpOverflowPolicy policy, PlanXpSettlementFailure expected)
        {
            string before = JsonUtility.ToJson(player);
            Require(!PlanXpSettlement.TryCreate(plan, player, id => content.TryGetValue(id, out var item) ? item : null,
                policy, out PlanXpSettlement session, out PlanXpSettlementFailure failure) && failure == expected && session == null,
                "Wrong session preflight rejection: " + failure + ", expected " + expected);
            Require(JsonUtility.ToJson(player) == before, "Rejected preflight changed player state.");
        }
        private static void ApplySlot(PlanXpSettlement session, int slot, string activity, string stat, int xp)
        {
            Require(session.TryApplySlot(slot, out PlanXpReceipt receipt, out PlanXpSettlementFailure failure) &&
                failure == PlanXpSettlementFailure.None && receipt != null, "Slot application failed: " + failure);
            Require(receipt.SlotIndex == slot && receipt.ActivityId == activity && (receipt.StatId ?? "") == stat &&
                receipt.AwardedXp == xp && receipt.HasStat == !string.IsNullOrEmpty(stat) && session.NextSlotIndex == slot + 1 &&
                session.Receipts.Count == slot + 1, "Slot receipt/cursor mismatch.");
            if (!receipt.HasStat) Require(receipt.Change.Equals(default(StatXpChange)), "No-growth receipt manufactured a stat change.");
        }
        private static void RejectSlot(PlanXpSettlement session, PlayerState player, int slot, PlanXpSettlementFailure expected)
        {
            string before = JsonUtility.ToJson(player);
            int cursor = session.NextSlotIndex, count = session.Receipts.Count;
            Require(!session.TryApplySlot(slot, out PlanXpReceipt receipt, out PlanXpSettlementFailure failure) &&
                failure == expected && receipt == null, "Wrong slot rejection: " + failure + ", expected " + expected);
            Require(JsonUtility.ToJson(player) == before && session.NextSlotIndex == cursor && session.Receipts.Count == count,
                "Rejected slot changed state, cursor, or receipt count.");
        }
        private static PlayerState PlayerFixture(int value = 10, int xp = 0)
        {
            PlayerState player = PlayerState.CreateDebugInitialState();
            JsonUtility.FromJsonOverwrite("{\"gold\":73,\"fatigue\":9,\"energyBudgetCurrent\":81}", player);
            SetProgress(player, Stamina, value, xp);
            return player;
        }
        private static void SetProgress(PlayerState player, string id, int value, int xp)
        {
            foreach (StatStateEntry stat in player.Stats) if (stat.StatId.Value == id)
            {
                JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(new StatStateEntry(new StableId(id), value, xp)), stat);
                return;
            }
            throw new InvalidOperationException("Missing memory-fixture stat: " + id);
        }
        [Serializable] private sealed class StatsFixture { public StatStateEntry[] stats; }
        private static void SetStats(PlayerState player, params StatStateEntry[] stats) =>
            JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(new StatsFixture { stats = stats }), player);
        private static string WithoutStats(RunState state)
        {
            RunState copy = JsonUtility.FromJson<RunState>(JsonUtility.ToJson(state));
            SetStats(copy.PlayerState, Array.Empty<StatStateEntry>());
            return JsonUtility.ToJson(copy);
        }
        private static void Fields(Type type, params string[] expected)
        {
            var found = new HashSet<string>(StringComparer.Ordinal);
            foreach (FieldInfo field in type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
                if (field.GetCustomAttribute<SerializeField>() != null ||
                    (field.IsPublic && !field.IsDefined(typeof(NonSerializedAttribute), false))) found.Add(field.Name);
            Require(found.SetEquals(expected), "Serialized layout changed for " + type.Name);
        }
        private static string SaveSnapshot()
        {
            string path = RunStateFileStore.GetDebugSavePath();
            return FileHash(path) + "|" + FileHash(path + ".tmp") + "|" + FileHash(path + ".bak");
        }
        private static string FileHash(string path)
        {
            if (!File.Exists(path)) return "ABSENT";
            using (SHA256 hash = SHA256.Create()) return Convert.ToBase64String(hash.ComputeHash(File.ReadAllBytes(path)));
        }
        private static void ExpectThrows<T>(Action action, string label) where T : Exception
        {
            try { action(); } catch (T) { return; }
            throw new InvalidOperationException(label + " did not throw " + typeof(T).Name);
        }
        private static void Require(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException(message);
        }
    }
}
#endif
