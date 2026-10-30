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
    /// <summary>Data-driven date gating against real activity receipts and existing C01 data.</summary>
    public static class LifeCoreScheduleAudit
    {
        private const string C01 = "EV_CORE_C01";
        private const string C02 = "EV_CORE_C02";
        private const string Training = "ACT_TRAIN_SELF_STAMINA_BASIC";
        private const string Agility = "ACT_TRAIN_SELF_AGILITY_BASIC";
        private const string Rest = "ACT_REST_HOME";
        private const string Prologue = "FLAG_PROLOGUE_COMPLETE";
        private static readonly string[] Activities = { Training, Training, Agility, Rest };

        public static void ExecuteWithRegression()
        {
            LifeResourceAudit.ExecuteWithRegression();
            Execute();
            Debug.Log("[UDT3] LIFE CORE SCHEDULE FOUNDATION AUDIT PASS");
        }

        [MenuItem("UDT3/Debug/Life/Run Life Core Schedule Audit")]
        public static void Execute()
        {
            Require(Application.isBatchMode && !Application.isPlaying && Application.companyName == "UDT3_AutomatedAudit" &&
                Application.productName == "C02ResponsibilityConfirm", "Schedule audit requires the isolated batch project.");
            string defaultBefore = Fingerprint(RunStateFileStore.GetDebugSavePath());
            string lifePath = Path.Combine(Application.persistentDataPath, RunStateFileStore.DebugFolderName, "life_slot0.json");
            string lifeBefore = Fingerprint(lifePath);
            var catalog = AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
            var calendarData = AssetDatabase.LoadAssetAtPath<LifeCalendarDefinition>("Assets/_UDT3/Data/System/LifeCalendar.asset");
            // The preserved fixed-C01 control has its own identity; current/seed schedules coexist.
            LifeCoreScheduleDefinition schedule = AssetDatabase.LoadAssetAtPath<LifeCoreScheduleDefinition>(
                "Assets/_UDT3/Data/System/LifeCoreSchedule_Test.asset");
            Require(schedule != null, "Preserved legacy C01 schedule control is missing.");
            LifeResourceDefinition resources = OnlyAsset<LifeResourceDefinition>();
            Require(catalog != null && calendarData != null, "Existing life assets missing.");
            LifeCalendar calendar = calendarData.CreateCalendar();
            string contentBefore = JsonUtility.ToJson(schedule) + JsonUtility.ToJson(resources) + JsonUtility.ToJson(catalog) + JsonUtility.ToJson(calendarData);
            schedule.Validate(calendar); resources.Validate(catalog);
            Require(schedule.Entries.Count == 1, "Only the complete C01 may be scheduled in the current slice.");
            LifeCoreScheduleEntry entry = schedule.Entries[0];
            Require(entry.CoreEvent != null && entry.CoreEvent.EventId.Value == C01 && entry.Year == 1 && entry.Month == 5 && entry.Half == 2,
                "C01 schedule does not use the locked first-year May-late window.");
            Require(!string.IsNullOrWhiteSpace(entry.WindowId) && entry.RequiredFlagIds.Count == 1 && entry.RequiredFlagIds[0].Value == Prologue,
                "C01 schedule lost its exact prerequisite or window identity.");
            Require(calendar.GetOffset(entry.Year, entry.Month, entry.Half) == 5 && calendar.GetDate(5).LastActivitySlotNumber == 24,
                "C01 must become due after activity24 at offset5.");
            string coreBefore = JsonUtility.ToJson(entry.CoreEvent);
            var player = PlayerState.CreateLifeInitialState(60);
            var life = new HalfMonthXpProgression(calendar, player, catalog.IsKnownActivity,
                id => Growth(catalog, id), StatXpOverflowPolicy.RequireDecision, resources.CreatePolicy(), id => resources.Resolve(catalog, id));
            RunState run = RunState.CreateDebugInitialState(C01, entry.CoreEvent.OpeningNodeId.Value, player);
            run.SetLifeProgress(life.CaptureState(), 0, false);
            string untouchedMemory = JsonUtility.ToJson(run.MemoryState);
            int applied = 0;
            for (int half = 0; half <= 5; half++)
            {
                Require(life.HalfMonthOffset == half, "The life calendar skipped a half-month.");
                Require(!run.EventStates.IsCompleted(C01), "C01 completed before its actual event ran.");
                for (int slot = 0; slot < 4; slot++) Require(life.Plan.TrySetSlot(slot, Activities[slot], out _), "Schedule fixture selection failed.");
                Require(life.TryConfirmPlan(out _), "Schedule fixture resource confirmation failed.");
                for (int slot = 0; slot < 4; slot++)
                {
                    LifeCoreScheduleResult before = Evaluate(schedule, calendar, life, run, true);
                    Require(before.Status == (half == 5 ? LifeCoreScheduleStatus.WaitingForActivities : LifeCoreScheduleStatus.None),
                        "An unfinished or early plan exposed C01: date" + half + " slot" + slot + " status" + before.Status);
                    Require(life.TryApplySlot(life.Plan, slot, out _, out _), "Schedule fixture activity failed.");
                    applied++;
                }
                LifeCoreScheduleResult ready = Evaluate(schedule, calendar, life, run, true);
                Require(ready.Status == (half == 5 ? LifeCoreScheduleStatus.Due : LifeCoreScheduleStatus.None),
                    "C01 due boundary disagrees with the completed 4-slot plan.");
                if (half < 5) Require(life.TryStartNextPlan(life.Plan, out _), "Pre-C01 next half-month failed.");
            }
            Require(applied == 24 && life.Settlement.IsComplete && life.HalfMonthOffset == 5, "Did not execute exactly24 real activity receipts before C01.");
            Require(Evaluate(schedule, calendar, life, run, false).Status == LifeCoreScheduleStatus.MissingPrerequisite,
                "C01 ignored its prologue prerequisite.");
            Require(JsonUtility.ToJson(run.MemoryState) == untouchedMemory && !run.MemoryState.ContainsGlobalTag(Prologue),
                "A test prerequisite was written into RunState as a fake completed prologue.");
            Require(LifeCoreScheduleResolver.Evaluate(schedule, calendar, 6, true, run.EventStates.IsCompleted, id => id == Prologue).Status == LifeCoreScheduleStatus.Overdue,
                "Skipping an unfinished due Core was silently accepted.");
            AuditInvalidData(schedule, calendar, run);

            var owner = new GameObject("Schedule audit actual C01") { hideFlags = HideFlags.HideAndDontSave };
            owner.SetActive(false);
            try
            {
                var runner = owner.AddComponent<CoreEventRunner>();
                var visit = new LifeCoreVisit(life, entry.CoreEvent, runner);
                HalfMonthPlan enteredPlan = life.Plan;
                string playerBefore = JsonUtility.ToJson(player);
                Require(visit.TryEnter(enteredPlan, out string reason), "Due real C01 entry failed: " + reason);
                Require(!visit.TryEnter(enteredPlan, out _) && !visit.TryReturn(out _), "Core lifecycle allowed duplicate entry or unfinished return.");
                CompleteExistingC01(runner);
                Require(visit.CanReturn && visit.RunState.EventStates.IsCompleted(C01) &&
                    !visit.RunState.EventStates.IsCompleted(C02) && visit.RunState.MemoryState.FindEventMemoryRecord(C01) != null,
                    "Existing C01 did not complete with its real memory, or unfinished C02 was fabricated.");
                Require(LifeCoreScheduleResolver.Evaluate(schedule, calendar, 5, true,
                    visit.RunState.EventStates.IsCompleted, id => id == Prologue).Status == LifeCoreScheduleStatus.None,
                    "Completed C01 remained due.");
                Require(visit.TryReturn(out _) && !visit.TryReturn(out _) && life.HalfMonthOffset == 5 &&
                    ReferenceEquals(life.Plan, enteredPlan) && JsonUtility.ToJson(player) == playerBefore,
                    "Real C01 return did not preserve the same settled date5 plan/player.");
                Require(life.TryStartNextPlan(enteredPlan, out _) && life.HalfMonthOffset == 6,
                    "Completed C01 could not proceed to date6.");
                for (int offset = 6; offset < calendar.TotalHalfMonths; offset++)
                    Require(LifeCoreScheduleResolver.Evaluate(schedule, calendar, offset, true,
                        visit.RunState.EventStates.IsCompleted, id => id == Prologue).Status == LifeCoreScheduleStatus.None,
                        "A completed C01 or unfinished C02 was scheduled later in the slice.");
                Require(!visit.RunState.MemoryState.ContainsGlobalTag(Prologue), "Event execution fabricated the prologue test prerequisite.");
            }
            finally { UnityEngine.Object.DestroyImmediate(owner); }
            Require(defaultBefore == Fingerprint(RunStateFileStore.GetDebugSavePath()) && lifeBefore == Fingerprint(lifePath), "Schedule foundation touched a save slot.");
            Require(contentBefore == JsonUtility.ToJson(schedule) + JsonUtility.ToJson(resources) + JsonUtility.ToJson(catalog) + JsonUtility.ToJson(calendarData) &&
                coreBefore == JsonUtility.ToJson(entry.CoreEvent), "Schedule audit changed content assets.");
            Debug.Log("[UDT3] LIFE CORE SCHEDULE AUDIT PASS | Due:Y1_M05_H2 | Offset:5 | Activities:24 | PendingSlots:4/4" +
                " | EarlyAndMissingPrerequisite:REJECTED | Overdue:BLOCKED | Prerequisite:TEST_CONTEXT_ONLY" +
                " | RealC01Completion:PASS | ReturnDate:5 | NextDate:6 | C02:NOT_SCHEDULED | Duplicates:REJECTED | SaveAndData:UNCHANGED | Errors:0");
        }

        private static LifeCoreScheduleResult Evaluate(LifeCoreScheduleDefinition schedule, LifeCalendar calendar,
            HalfMonthXpProgression life, RunState run, bool prologue) => LifeCoreScheduleResolver.Evaluate(schedule, calendar,
                life.HalfMonthOffset, life.Settlement != null && life.Settlement.IsComplete, run.EventStates.IsCompleted, id => prologue && id == Prologue);

        private static void AuditInvalidData(LifeCoreScheduleDefinition schedule, LifeCalendar calendar, RunState run)
        {
            foreach (int offset in new[] { -1, calendar.TotalHalfMonths })
                Require(LifeCoreScheduleResolver.Evaluate(schedule, calendar, offset, true, run.EventStates.IsCompleted, id => true).Status == LifeCoreScheduleStatus.InvalidData,
                    "Invalid calendar offset was accepted.");
            Require(LifeCoreScheduleResolver.Evaluate(null, calendar, 5, true, run.EventStates.IsCompleted, id => true).Status == LifeCoreScheduleStatus.InvalidData,
                "Missing schedule silently removed a required event.");
            var duplicate = UnityEngine.Object.Instantiate(schedule);
            duplicate.hideFlags = HideFlags.HideAndDontSave;
            try
            {
                var serialized = new SerializedObject(duplicate);
                SerializedProperty entries = serialized.FindProperty("entries");
                Require(entries != null && entries.arraySize == 1, "Schedule serialized entries not found.");
                entries.InsertArrayElementAtIndex(0); serialized.ApplyModifiedPropertiesWithoutUndo();
                Require(duplicate.Entries.Count == 2, "Duplicate fixture was not created.");
                Require(LifeCoreScheduleResolver.Evaluate(duplicate, calendar, 5, true, run.EventStates.IsCompleted, id => true).Status == LifeCoreScheduleStatus.InvalidData,
                    "Duplicate schedule could execute C01 twice.");
            }
            finally { UnityEngine.Object.DestroyImmediate(duplicate); }
        }

        private static void CompleteExistingC01(CoreEventRunner runner)
        {
            for (int steps = 0; steps < 32; steps++)
            {
                CoreNode node = runner.CoreEvent.FindNode(runner.RunState.CurrentNodeId.Value);
                Require(node != null, "Existing C01 node missing.");
                if (node.NodeType.Value == CoreNodeTypeIds.Complete) return;
                if (node.NodeType.Value == CoreNodeTypeIds.ResponsibilityChoice) Require(runner.SelectResponsibilityBranch("C"), "Existing C01 C branch failed.");
                else if (node.NodeType.Value == CoreNodeTypeIds.StyleChoice) Require(runner.SelectStyleOption(true), "Existing C01 Style selection failed.");
                else Require(runner.AdvanceToNextNode(), "Existing C01 could not advance.");
            }
            throw new InvalidOperationException("Existing C01 never reached completion.");
        }
        private static ActivityGrowthInput Growth(ActivityPlanCatalog catalog, string id)
        { PlanActivityCard card = catalog.FindCard(id); return card == null ? null : new ActivityGrowthInput(card.ActivityId.Value, card.PrimaryStatId.Value, card.PrimaryXp); }
        private static T OnlyAsset<T>() where T : UnityEngine.Object
        { string[] guids = AssetDatabase.FindAssets("t:" + typeof(T).Name); Require(guids.Length == 1, "Expected one " + typeof(T).Name); return AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guids[0])); }
        private static string Fingerprint(string path) => Hash(path) + "|" + Hash(path + ".tmp") + "|" + Hash(path + ".bak");
        private static string Hash(string path)
        { if (!File.Exists(path)) return "ABSENT"; using (SHA256 sha = SHA256.Create()) return File.GetLastWriteTimeUtc(path).Ticks + ":" + Convert.ToBase64String(sha.ComputeHash(File.ReadAllBytes(path))); }
        private static void Require(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); }
    }
}
#endif
