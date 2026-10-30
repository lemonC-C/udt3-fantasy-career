#if UNITY_EDITOR
using System;
using System.IO;
using System.Security.Cryptography;
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;

namespace UDT3.EditorTools
{
    /// <summary>In-memory plan/calendar coordination audit. No activity completion or disk persistence is implied.</summary>
    public static class HalfMonthXpProgressionAudit
    {
        private const string Training = "@audit-only/progression-training";
        private const string Rest = "@audit-only/progression-zero";
        private const string Stamina = "STAT_STAMINA";

        [MenuItem("UDT3/Debug/Life/Run Half Month XP Progression Audit")]
        public static void Execute()
        {
            string saveBefore = SaveSnapshot();
            try
            {
                AuditConstruction();
                AuditTwoHalfMonthsAndStaleCommands();
                AuditBlockedXpDoesNotAdvance();
                AuditWholeCalendar(new LifeCalendar(3, 5, 4));
                AuditWholeCalendar(new LifeCalendar(1, 1, 2));
                Require(RunState.CreateDebugInitialState("EV_CORE_C01", "N_C01_OPEN_00").SaveVersion == RunState.CurrentSaveVersion && SaveSnapshot() == saveBefore,
                    "SaveVersion or disk save existence/bytes changed.");
                Debug.Log("[UDT3] HALF MONTH XP PROGRESSION AUDIT PASS | UnsettledAdvance:REJECTED" +
                    " | ExplicitAdvance:ONCE | StalePlanCommands:REJECTED | Growth:13/7_TO_16/10" +
                    " | HalfMonths:120 | LastOffset:119 | SixthYear:ABSENT | MarchYearBoundary:PASS" +
                    " | AlternateCalendar:24_HALVES_48_SLOTS | CapAndExternalStateFailure:DATE_UNCHANGED" +
                    " | FailedCommands:UNCHANGED | PlayerAndCalendar:RETAINED | UnrelatedRunState:UNCHANGED" +
                    " | SaveVersion:" + RunState.CurrentSaveVersion + " | RunStateTimeIntegration:NONE | DiskWrites:NONE");
            }
            catch (Exception exception)
            {
                Debug.LogError("[UDT3] HALF MONTH XP PROGRESSION AUDIT FAIL | " + exception.Message);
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
                throw new InvalidOperationException("Plan/calendar regression requires a disposable isolated batch project.");
            Execute();
            PlanXpSettlementAudit.ExecuteWithRegression();
            Debug.Log("[UDT3] PLAN CALENDAR FOUNDATION AUDIT PASS");
        }

        private static void AuditConstruction()
        {
            LifeCalendar calendar = new LifeCalendar(3, 5, 4);
            PlayerState player = PlayerState.CreateDebugInitialState();
            ExpectThrows<ArgumentNullException>(() => new HalfMonthXpProgression(null, player, Known, Resolve,
                StatXpOverflowPolicy.RequireDecision), "Null calendar");
            ExpectThrows<ArgumentNullException>(() => new HalfMonthXpProgression(calendar, null, Known, Resolve,
                StatXpOverflowPolicy.RequireDecision), "Null player");
            ExpectThrows<ArgumentNullException>(() => new HalfMonthXpProgression(calendar, player, null, Resolve,
                StatXpOverflowPolicy.RequireDecision), "Null membership lookup");
            ExpectThrows<ArgumentNullException>(() => new HalfMonthXpProgression(calendar, player, Known, null,
                StatXpOverflowPolicy.RequireDecision), "Null effect resolver");
            ExpectThrows<ArgumentOutOfRangeException>(() => new HalfMonthXpProgression(calendar, player, Known, Resolve,
                (StatXpOverflowPolicy)int.MaxValue), "Undefined cap policy");
            HalfMonthXpProgression flow = Create(calendar, player);
            Require(ReferenceEquals(flow.Calendar, calendar) && ReferenceEquals(flow.Player, player) &&
                flow.HalfMonthOffset == 0 && !flow.IsComplete, "Construction changed identity or start offset.");
            CheckBlank(flow);
            Date(flow, 0, 1, 3, 1, 1, 4);
        }

        private static void AuditTwoHalfMonthsAndStaleCommands()
        {
            RunState run = RunFixture();
            string unrelated = WithoutStats(run);
            var calendar = new LifeCalendar(3, 5, 4);
            HalfMonthXpProgression flow = Create(calendar, run.PlayerState);
            HalfMonthPlan first = flow.Plan;
            RejectNext(flow, null, PlanCalendarFailure.StalePlan);
            RejectApply(flow, null, 0, PlanXpSettlementFailure.OutOfOrder);
            RejectNext(flow, first, PlanCalendarFailure.NotSettled);
            RejectApply(flow, first, -1, PlanXpSettlementFailure.OutOfOrder);
            RejectApply(flow, first, 1, PlanXpSettlementFailure.OutOfOrder);
            RejectApply(flow, first, 0, PlanXpSettlementFailure.NotConfirmed);
            Require(first.TrySetSlot(0, Training, out _), "Partial plan fixture failed.");
            RejectNext(flow, first, PlanCalendarFailure.NotSettled);
            RejectApply(flow, first, 0, PlanXpSettlementFailure.NotConfirmed);
            FillAndConfirm(flow, Training);
            RejectNext(flow, first, PlanCalendarFailure.NotSettled);
            for (int slot = 0; slot < 3; slot++)
            {
                Apply(flow, first, slot, Training);
                RejectNext(flow, first, PlanCalendarFailure.NotSettled);
                Date(flow, 0, 1, 3, 1, 1, 4);
            }
            Apply(flow, first, 3, Training);
            Require(flow.Settlement.IsComplete && !flow.IsComplete, "One completed plan completed the whole calendar.");
            Progress(flow.Player, 13, 7);
            Date(flow, 0, 1, 3, 1, 1, 4); // The fourth XP operation must not advance automatically.
            RejectApply(flow, first, 3, PlanXpSettlementFailure.AlreadyCompleted);
            PlanXpSettlement firstSettlement = flow.Settlement;
            Advance(flow, first);
            Date(flow, 1, 1, 3, 2, 5, 8);
            Progress(flow.Player, 13, 7);
            RejectNext(flow, first, PlanCalendarFailure.StalePlan);
            RejectApply(flow, first, 0, PlanXpSettlementFailure.OutOfOrder);
            RejectNext(flow, flow.Plan, PlanCalendarFailure.NotSettled);

            HalfMonthPlan second = flow.Plan;
            FillAndConfirm(flow, Training);
            for (int slot = 0; slot < 4; slot++) Apply(flow, second, slot, Training);
            Progress(flow.Player, 16, 10);
            Date(flow, 1, 1, 3, 2, 5, 8);
            // The current plan is also complete: an old button event still must not advance it.
            RejectNext(flow, first, PlanCalendarFailure.StalePlan);
            RejectApply(flow, first, 0, PlanXpSettlementFailure.OutOfOrder);
            Require(firstSettlement.Receipts.Count == 4 && firstSettlement.IsComplete &&
                firstSettlement.Receipts[3].Change.AfterValue == 13 && firstSettlement.Receipts[3].Change.AfterXp == 7,
                "The old plan was reapplied or its receipts changed.");
            Advance(flow, second);
            RejectNext(flow, second, PlanCalendarFailure.StalePlan);
            Date(flow, 2, 1, 4, 1, 9, 12);
            Progress(flow.Player, 16, 10);
            Require(ReferenceEquals(flow.Player, run.PlayerState) && ReferenceEquals(flow.Calendar, calendar) &&
                WithoutStats(run) == unrelated && run.SaveVersion == RunState.CurrentSaveVersion,
                "Advancing changed Player identity or unrelated resources/Core/RunState time.");
        }

        private static void AuditBlockedXpDoesNotAdvance()
        {
            PlayerState capped = PlayerState.CreateDebugInitialState();
            SetProgress(capped, 99, 21); // Only the fourth +8 would exceed the cap; full preflight must block all four.
            HalfMonthXpProgression capFlow = Create(new LifeCalendar(3, 5, 4), capped);
            FillAndConfirm(capFlow, Training);
            RejectApply(capFlow, capFlow.Plan, 0, PlanXpSettlementFailure.CapPolicyPending);
            RejectNext(capFlow, capFlow.Plan, PlanCalendarFailure.NotSettled);
            Require(capFlow.Settlement == null, "Rejected cap preflight claimed a session.");
            Date(capFlow, 0, 1, 3, 1, 1, 4);

            PlayerState external = PlayerState.CreateDebugInitialState();
            HalfMonthXpProgression flow = Create(new LifeCalendar(3, 5, 4), external);
            FillAndConfirm(flow, Training);
            Apply(flow, flow.Plan, 0, Training);
            SetProgress(external, 13, 7); // An external writer changed a target after the first receipt.
            RejectApply(flow, flow.Plan, 1, PlanXpSettlementFailure.PlayerStateChanged);
            RejectNext(flow, flow.Plan, PlanCalendarFailure.NotSettled);
            Date(flow, 0, 1, 3, 1, 1, 4);
            Progress(flow.Player, 13, 7);
        }

        private static void AuditWholeCalendar(LifeCalendar calendar)
        {
            RunState run = RunFixture();
            string before = JsonUtility.ToJson(run);
            HalfMonthXpProgression flow = Create(calendar, run.PlayerState);
            int applied = 0;
            HalfMonthPlan previous = null;
            for (int offset = 0; offset < calendar.TotalHalfMonths; offset++)
            {
                Require(flow.HalfMonthOffset == offset && !flow.IsComplete, "Calendar skipped a half-month or completed early.");
                CheckBlank(flow);
                LifeCalendarDate date = flow.CurrentDate;
                Require(date.HalfMonthOffset == offset && date.FirstActivitySlotNumber == applied + 1 &&
                    date.LastActivitySlotNumber == applied + calendar.ActivitiesPerHalfMonth,
                    "Half-month activity numbering skipped or repeated a slot.");
                if (calendar.StartMonth == 3)
                {
                    if (offset == 23) Date(flow, 23, 1, 2, 2, 93, 96);
                    if (offset == 24) Date(flow, 24, 2, 3, 1, 97, 100);
                    if (offset == 119) Date(flow, 119, 5, 2, 2, 477, 480);
                }
                HalfMonthPlan plan = flow.Plan;
                RejectNext(flow, plan, PlanCalendarFailure.NotSettled);
                // Zero-XP content reaches the end without choosing an unapproved cap policy or applying recovery.
                FillAndConfirm(flow, Rest);
                for (int slot = 0; slot < calendar.ActivitiesPerHalfMonth; slot++)
                {
                    RejectNext(flow, plan, PlanCalendarFailure.NotSettled);
                    Apply(flow, plan, slot, Rest);
                    applied++;
                    Require(flow.HalfMonthOffset == offset, "XP completion advanced the date automatically.");
                }
                Require(flow.Settlement.IsComplete && flow.Settlement.Receipts.Count == calendar.ActivitiesPerHalfMonth,
                    "A completed half-month is missing XP receipts.");
                RejectApply(flow, plan, calendar.ActivitiesPerHalfMonth - 1, PlanXpSettlementFailure.AlreadyCompleted);
                if (previous != null)
                {
                    RejectNext(flow, previous, PlanCalendarFailure.StalePlan);
                    RejectApply(flow, previous, 0, PlanXpSettlementFailure.OutOfOrder);
                }
                if (offset < calendar.TotalHalfMonths - 1)
                {
                    Require(!flow.IsComplete, "Non-final half-month set the run-complete flag.");
                    Advance(flow, plan);
                    previous = plan;
                }
                else
                {
                    Require(flow.IsComplete, "Last completed half-month was not marked complete.");
                    for (int attempt = 0; attempt < 3; attempt++) RejectNext(flow, plan, PlanCalendarFailure.EndOfCalendar);
                    Require(flow.HalfMonthOffset == calendar.TotalHalfMonths - 1 && flow.CurrentDate.Year == calendar.YearCount,
                        "End guard created a half-month or year beyond the calendar.");
                }
            }
            Require(applied == calendar.TotalActivitySlots && ReferenceEquals(flow.Calendar, calendar) &&
                ReferenceEquals(flow.Player, run.PlayerState) && JsonUtility.ToJson(run) == before,
                "Full zero-XP calendar changed unrelated RunState/Player data or total slots.");
            if (calendar.StartMonth == 1) Date(flow, 23, 1, 12, 2, 47, 48);
        }

        private static HalfMonthXpProgression Create(LifeCalendar calendar, PlayerState player) =>
            new HalfMonthXpProgression(calendar, player, Known, Resolve, StatXpOverflowPolicy.RequireDecision);
        private static bool Known(string id) => id == Training || id == Rest;
        private static ActivityGrowthInput Resolve(string id) => id == Training
            ? new ActivityGrowthInput(id, Stamina, 8) : id == Rest ? new ActivityGrowthInput(id, "", 0) : null;
        private static void FillAndConfirm(HalfMonthXpProgression flow, string id)
        {
            for (int i = 0; i < flow.Plan.SlotCount; i++) Require(flow.Plan.TrySetSlot(i, id, out _), "Plan selection failed.");
            Require(flow.Plan.TryConfirm(out _, out _), "Plan confirmation failed.");
        }
        private static void CheckBlank(HalfMonthXpProgression flow)
        {
            Require(flow.Plan != null && flow.Plan.SlotCount == flow.Calendar.ActivitiesPerHalfMonth &&
                !flow.Plan.IsConfirmed && flow.Settlement == null, "New half-month retained plan/session state.");
            for (int i = 0; i < flow.Plan.SlotCount; i++) Require(flow.Plan.GetSlot(i) == null, "New plan retained a selection.");
        }
        private static void Apply(HalfMonthXpProgression flow, HalfMonthPlan plan, int index, string id)
        {
            int offset = flow.HalfMonthOffset;
            Require(flow.TryApplySlot(plan, index, out PlanXpReceipt receipt, out PlanXpSettlementFailure failure) &&
                failure == PlanXpSettlementFailure.None && receipt != null && receipt.SlotIndex == index && receipt.ActivityId == id,
                "XP slot application failed: " + failure);
            Require(ReferenceEquals(flow.Plan, plan) && flow.HalfMonthOffset == offset && flow.Settlement.NextSlotIndex == index + 1,
                "XP slot altered date/plan or skipped its receipt cursor.");
        }
        private static void Advance(HalfMonthXpProgression flow, HalfMonthPlan expected)
        {
            int offset = flow.HalfMonthOffset;
            PlayerState player = flow.Player;
            LifeCalendar calendar = flow.Calendar;
            string state = JsonUtility.ToJson(player);
            Require(flow.TryStartNextPlan(expected, out PlanCalendarFailure failure) && failure == PlanCalendarFailure.None,
                "Completed plan could not advance: " + failure);
            Require(flow.HalfMonthOffset == offset + 1 && !ReferenceEquals(flow.Plan, expected) &&
                ReferenceEquals(flow.Player, player) && ReferenceEquals(flow.Calendar, calendar) && JsonUtility.ToJson(player) == state,
                "Advance reset growth, changed identity, or moved more than one half-month.");
            CheckBlank(flow);
        }
        private static void RejectNext(HalfMonthXpProgression flow, HalfMonthPlan plan, PlanCalendarFailure expected)
        {
            var before = new Snapshot(flow);
            Require(!flow.TryStartNextPlan(plan, out PlanCalendarFailure failure) && failure == expected,
                "Wrong calendar rejection: " + failure + ", expected " + expected);
            before.Check(flow);
        }
        private static void RejectApply(HalfMonthXpProgression flow, HalfMonthPlan plan, int index, PlanXpSettlementFailure expected)
        {
            var before = new Snapshot(flow);
            Require(!flow.TryApplySlot(plan, index, out PlanXpReceipt receipt, out PlanXpSettlementFailure failure) &&
                failure == expected && receipt == null, "Wrong XP rejection: " + failure + ", expected " + expected);
            before.Check(flow);
        }
        private sealed class Snapshot
        {
            private readonly PlayerState player;
            private readonly LifeCalendar calendar;
            private readonly HalfMonthPlan plan;
            private readonly PlanXpSettlement settlement;
            private readonly string json;
            private readonly int offset;
            private readonly LifeCalendarDate date;
            private readonly bool complete, confirmed;
            private readonly string[] slots;
            private readonly PlanXpReceipt[] receipts;
            public Snapshot(HalfMonthXpProgression flow)
            {
                player = flow.Player; calendar = flow.Calendar; plan = flow.Plan; settlement = flow.Settlement;
                json = JsonUtility.ToJson(player); offset = flow.HalfMonthOffset; date = flow.CurrentDate;
                complete = flow.IsComplete; confirmed = plan.IsConfirmed;
                slots = new string[plan.SlotCount];
                for (int i = 0; i < slots.Length; i++) slots[i] = plan.GetSlot(i);
                receipts = new PlanXpReceipt[settlement == null ? 0 : settlement.Receipts.Count];
                for (int i = 0; i < receipts.Length; i++) receipts[i] = settlement.Receipts[i];
            }
            public void Check(HalfMonthXpProgression flow)
            {
                Require(ReferenceEquals(player, flow.Player) && ReferenceEquals(calendar, flow.Calendar) &&
                    ReferenceEquals(plan, flow.Plan) && ReferenceEquals(settlement, flow.Settlement) &&
                    json == JsonUtility.ToJson(flow.Player) && offset == flow.HalfMonthOffset && date.Equals(flow.CurrentDate) &&
                    complete == flow.IsComplete && confirmed == flow.Plan.IsConfirmed, "Rejected operation changed flow state.");
                for (int i = 0; i < slots.Length; i++) Require(slots[i] == flow.Plan.GetSlot(i), "Rejected operation changed choices.");
                Require((flow.Settlement == null ? 0 : flow.Settlement.Receipts.Count) == receipts.Length,
                    "Rejected operation changed receipt count.");
                for (int i = 0; i < receipts.Length; i++) Require(ReferenceEquals(receipts[i], flow.Settlement.Receipts[i]),
                    "Rejected operation replaced a receipt.");
            }
        }
        private static void Date(HalfMonthXpProgression flow, int offset, int year, int month, int half, int first, int last)
        {
            LifeCalendarDate date = flow.CurrentDate;
            Require(flow.HalfMonthOffset == offset && date.Year == year && date.Month == month && date.Half == half &&
                date.FirstActivitySlotNumber == first && date.LastActivitySlotNumber == last, "Calendar landmark mismatch at " + offset);
        }
        private static void Progress(PlayerState player, int value, int xp) => Require(
            player.TryGetStatProgress(Stamina, out int actualValue, out int actualXp) && actualValue == value && actualXp == xp,
            "Preserved growth mismatch: expected " + value + "/" + xp);
        private static void SetProgress(PlayerState player, int value, int xp)
        {
            foreach (StatStateEntry entry in player.Stats) if (entry.StatId.Value == Stamina)
            {
                JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(new StatStateEntry(new StableId(Stamina), value, xp)), entry);
                return;
            }
            throw new InvalidOperationException("Memory fixture lacks stamina.");
        }
        private static RunState RunFixture()
        {
            RunState state = RunState.CreateDebugInitialState("EV_CORE_C02", "N_C02_OPEN_00");
            JsonUtility.FromJsonOverwrite("{\"runSeed\":71,\"halfMonthIndex\":9}", state);
            JsonUtility.FromJsonOverwrite("{\"gold\":73,\"fatigue\":9,\"energyBudgetCurrent\":81}", state.PlayerState);
            return state;
        }
        private static string WithoutStats(RunState state)
        {
            RunState copy = JsonUtility.FromJson<RunState>(JsonUtility.ToJson(state));
            JsonUtility.FromJsonOverwrite("{\"stats\":[]}", copy.PlayerState);
            return JsonUtility.ToJson(copy);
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
