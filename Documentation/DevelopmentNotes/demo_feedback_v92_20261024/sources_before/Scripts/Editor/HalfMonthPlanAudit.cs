#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UDT3.Runtime;

namespace UDT3.EditorTools
{
    /// <summary>Memory-only behavior audit. Execute does not load assets or access saves.</summary>
    public static class HalfMonthPlanAudit
    {
        // Technical fixtures only: these strings are never game content, assets, or saved IDs.
        private const string A = "@audit-only/a";
        private const string B = "@audit-only/b";

        [MenuItem("UDT3/Debug/Life/Run Plan Foundation Audit")]
        public static void Execute()
        {
            try
            {
                AuditConstructionAndBounds();
                AuditEditingAndIncompletePlans();
                AuditConfirmationAndSnapshots();
                AuditCatalogChanges();
                AuditAlternateSizeAndFreshInstance();
                Debug.Log("[UDT3] PLAN FOUNDATION AUDIT PASS | PartialPlans:REJECTED" +
                    " | RepeatedActivities:ALLOWED | InvalidEdits:UNCHANGED | Confirmation:LOCKED" +
                    " | Snapshots:READ_ONLY_AND_INDEPENDENT | CatalogRevalidation:PASS" +
                    " | AlternateSlotCounts:PASS | FreshInstance:EMPTY | AssetAndSaveWrites:NONE");
            }
            catch (Exception exception)
            {
                Debug.LogError("[UDT3] PLAN FOUNDATION AUDIT FAIL | " + exception.Message);
                throw;
            }
        }

        // Regression also invokes the existing C02 audit, which writes only in an isolated batch copy.
        public static void ExecuteWithRegression()
        {
            string persistent = Path.GetFullPath(Application.persistentDataPath)
                .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            if (!Application.isBatchMode || Application.isPlaying ||
                Application.companyName != "UDT3_AutomatedAudit" ||
                Application.productName != "C02ResponsibilityConfirm" ||
                !string.Equals(Path.GetFileName(persistent), "C02ResponsibilityConfirm", StringComparison.Ordinal) ||
                !string.Equals(Path.GetFileName(Path.GetDirectoryName(persistent)),
                    "UDT3_AutomatedAudit", StringComparison.Ordinal))
                throw new InvalidOperationException("Plan regression requires a disposable isolated batch project.");

            Execute();
            LifeCalendarAudit.Execute();
            C02ResponsibilityConfirmAudit.Execute();
            Debug.Log("[UDT3] PLAN FOUNDATION REGRESSION PASS | Plan:PASS | Calendar:PASS | C01/C02:PASS");
        }

        private static void AuditConstructionAndBounds()
        {
            HashSet<string> catalog = Catalog();
            ExpectThrows<ArgumentOutOfRangeException>(() => new HalfMonthPlan(0, catalog.Contains), "Zero slots");
            ExpectThrows<ArgumentOutOfRangeException>(() => new HalfMonthPlan(-1, catalog.Contains), "Negative slots");
            ExpectThrows<ArgumentNullException>(() => new HalfMonthPlan(4, null), "Null catalog predicate");
            HalfMonthPlan plan = new HalfMonthPlan(4, catalog.Contains);
            Require(plan.SlotCount == 4 && !plan.IsConfirmed, "Initial plan state");
            for (int i = 0; i < plan.SlotCount; i++) Require(plan.GetSlot(i) == null, "Initial slot must be null");
            Set(plan, 0, A);
            Set(plan, 3, B);
            foreach (int slot in new[] { -1, 4, int.MinValue, int.MaxValue })
            {
                ExpectThrows<ArgumentOutOfRangeException>(() => plan.GetSlot(slot), "Invalid GetSlot " + slot);
                ExpectEditFailure(plan, slot, A, false, HalfMonthPlanFailure.InvalidSlot);
                ExpectEditFailure(plan, slot, null, true, HalfMonthPlanFailure.InvalidSlot);
            }
            ExpectSnapshotFailure(plan, true, HalfMonthPlanFailure.NotConfirmed);
        }

        private static void AuditEditingAndIncompletePlans()
        {
            HalfMonthPlan plan = new HalfMonthPlan(4, Catalog().Contains);
            for (int filled = 0; filled < 4; filled++)
            {
                ExpectSnapshotFailure(plan, false, HalfMonthPlanFailure.IncompletePlan);
                Set(plan, filled, A); // Repeated activities are valid; no implicit uniqueness rule.
            }
            Set(plan, 1, B);
            Set(plan, 1, B);
            Require(plan.GetSlot(0) == A && plan.GetSlot(1) == B && plan.GetSlot(2) == A &&
                plan.GetSlot(3) == A, "Replacing/repeating one slot altered the order or other slots");
            foreach (string id in new[] { null, "", " ", "\t\n" })
                ExpectEditFailure(plan, 1, id, false, HalfMonthPlanFailure.InvalidActivityId);
            foreach (string id in new[] { "@audit-only/missing", A.ToUpperInvariant(), " " + A, A + " " })
                ExpectEditFailure(plan, 1, id, false, HalfMonthPlanFailure.UnknownActivity);
            Require(plan.TryClearSlot(1, out HalfMonthPlanFailure failure) && failure == HalfMonthPlanFailure.None &&
                plan.GetSlot(1) == null, "Clearing an occupied slot");
            ExpectSnapshotFailure(plan, false, HalfMonthPlanFailure.IncompletePlan);
            Set(plan, 1, B);
            plan.BeginEdit();
            Require(!plan.IsConfirmed && plan.GetSlot(1) == B, "BeginEdit must preserve the current selection");
        }

        private static void AuditConfirmationAndSnapshots()
        {
            HalfMonthPlan plan = new HalfMonthPlan(4, Catalog().Contains);
            Fill(plan);
            Require(plan.TryConfirm(out IReadOnlyList<string> snapshot, out HalfMonthPlanFailure failure) &&
                failure == HalfMonthPlanFailure.None && plan.IsConfirmed, "Complete plan confirmation");
            ExpectValues(snapshot, A, B, A, B);
            ExpectReadOnly(snapshot);
            ExpectEditFailure(plan, 0, B, false, HalfMonthPlanFailure.AlreadyConfirmed);
            ExpectEditFailure(plan, 1, null, true, HalfMonthPlanFailure.AlreadyConfirmed);
            ExpectSnapshotFailure(plan, false, HalfMonthPlanFailure.AlreadyConfirmed);
            Require(plan.TryGetConfirmed(out IReadOnlyList<string> retrieved, out failure) &&
                failure == HalfMonthPlanFailure.None, "Read confirmed plan");
            ExpectValues(retrieved, A, B, A, B);
            ExpectReadOnly(retrieved);

            plan.BeginEdit();
            Require(!plan.IsConfirmed && plan.GetSlot(0) == A && plan.GetSlot(1) == B,
                "BeginEdit must unlock and retain selections");
            ExpectSnapshotFailure(plan, true, HalfMonthPlanFailure.NotConfirmed);
            Set(plan, 0, B);
            Require(plan.TryClearSlot(1, out failure) && failure == HalfMonthPlanFailure.None, "Clear after BeginEdit");
            ExpectValues(snapshot, A, B, A, B);
            ExpectValues(retrieved, A, B, A, B);
            Set(plan, 1, A);
            Require(plan.TryConfirm(out IReadOnlyList<string> revised, out failure) &&
                failure == HalfMonthPlanFailure.None, "Reconfirm edited plan");
            ExpectValues(revised, B, A, A, B);
            ExpectValues(snapshot, A, B, A, B);
            ExpectValues(retrieved, A, B, A, B);
        }

        private static void AuditCatalogChanges()
        {
            HashSet<string> catalog = Catalog();
            HalfMonthPlan plan = new HalfMonthPlan(4, catalog.Contains);
            Fill(plan);
            catalog.Remove(B);
            ExpectSnapshotFailure(plan, false, HalfMonthPlanFailure.UnknownActivity);
            catalog.Add(B);
            Require(plan.TryConfirm(out IReadOnlyList<string> snapshot, out HalfMonthPlanFailure failure) &&
                failure == HalfMonthPlanFailure.None, "Confirmation after restoring catalog entry");
            catalog.Remove(A);
            ExpectSnapshotFailure(plan, true, HalfMonthPlanFailure.UnknownActivity);
            Require(plan.IsConfirmed, "Failed revalidation must not silently unlock the plan");
            ExpectValues(snapshot, A, B, A, B);
            catalog.Add(A);
            Require(plan.TryGetConfirmed(out IReadOnlyList<string> restored, out failure) &&
                failure == HalfMonthPlanFailure.None && plan.IsConfirmed, "Read after restoring catalog entry");
            ExpectValues(restored, A, B, A, B);
        }

        private static void AuditAlternateSizeAndFreshInstance()
        {
            foreach (int count in new[] { 1, 7 })
            {
                HalfMonthPlan plan = new HalfMonthPlan(count, Catalog().Contains);
                Require(plan.SlotCount == count, "Slot count must be data-driven");
                Fill(plan);
                Require(plan.TryConfirm(out IReadOnlyList<string> snapshot, out HalfMonthPlanFailure failure) &&
                    failure == HalfMonthPlanFailure.None && snapshot.Count == count, "Alternate size confirmation");
                HalfMonthPlan fresh = new HalfMonthPlan(count, Catalog().Contains);
                Require(!fresh.IsConfirmed, "A new instance inherited confirmation");
                for (int i = 0; i < count; i++) Require(fresh.GetSlot(i) == null, "A new instance inherited selections");
                ExpectSnapshotFailure(fresh, false, HalfMonthPlanFailure.IncompletePlan);
            }
        }

        private static HashSet<string> Catalog() => new HashSet<string>(StringComparer.Ordinal) { A, B };
        private static void Fill(HalfMonthPlan plan)
        {
            for (int i = 0; i < plan.SlotCount; i++) Set(plan, i, i % 2 == 0 ? A : B);
        }
        private static void Set(HalfMonthPlan plan, int slot, string id)
        {
            Require(plan.TrySetSlot(slot, id, out HalfMonthPlanFailure failure) &&
                failure == HalfMonthPlanFailure.None && plan.GetSlot(slot) == id, "Valid selection at slot " + slot);
        }
        private static string[] CopySlots(HalfMonthPlan plan)
        {
            string[] copy = new string[plan.SlotCount];
            for (int i = 0; i < copy.Length; i++) copy[i] = plan.GetSlot(i);
            return copy;
        }
        private static void ExpectUnchanged(HalfMonthPlan plan, string[] before, bool confirmed)
        {
            Require(plan.IsConfirmed == confirmed, "Rejected operation changed confirmation state");
            ExpectValues(CopySlots(plan), before);
        }
        private static void ExpectEditFailure(HalfMonthPlan plan, int slot, string id, bool clear, HalfMonthPlanFailure expected)
        {
            string[] before = CopySlots(plan);
            bool confirmed = plan.IsConfirmed;
            HalfMonthPlanFailure failure;
            bool accepted = clear ? plan.TryClearSlot(slot, out failure) : plan.TrySetSlot(slot, id, out failure);
            Require(!accepted && failure == expected, "Expected edit rejection: " + expected + "; got " + failure);
            ExpectUnchanged(plan, before, confirmed);
        }
        private static void ExpectSnapshotFailure(HalfMonthPlan plan, bool retrieve, HalfMonthPlanFailure expected)
        {
            string[] before = CopySlots(plan);
            bool confirmed = plan.IsConfirmed;
            IReadOnlyList<string> snapshot;
            HalfMonthPlanFailure failure;
            bool accepted = retrieve ? plan.TryGetConfirmed(out snapshot, out failure) : plan.TryConfirm(out snapshot, out failure);
            Require(!accepted && failure == expected && snapshot == null, "Expected null snapshot rejection: " + expected);
            ExpectUnchanged(plan, before, confirmed);
        }
        private static void ExpectReadOnly(IReadOnlyList<string> snapshot)
        {
            IList<string> mutable = snapshot as IList<string>;
            Require(mutable != null && mutable.IsReadOnly, "Snapshot must expose a read-only collection");
            ExpectThrows<NotSupportedException>(() => mutable[0] = B, "Snapshot index mutation");
            ExpectThrows<NotSupportedException>(() => mutable.Clear(), "Snapshot collection mutation");
        }
        private static void ExpectValues(IReadOnlyList<string> actual, params string[] expected)
        {
            Require(actual != null && actual.Count == expected.Length, "Snapshot/selection length");
            for (int i = 0; i < expected.Length; i++) Require(actual[i] == expected[i], "Snapshot/selection order at " + i);
        }
        private static void ExpectThrows<T>(Action action, string label) where T : Exception
        {
            try { action(); }
            catch (T) { return; }
            throw new InvalidOperationException(label + " did not throw " + typeof(T).Name);
        }
        private static void Require(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException(message);
        }
    }
}
#endif
