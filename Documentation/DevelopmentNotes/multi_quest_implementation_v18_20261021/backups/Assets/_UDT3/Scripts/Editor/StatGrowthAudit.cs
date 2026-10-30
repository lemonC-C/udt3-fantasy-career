#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;

namespace UDT3.EditorTools
{
    /// <summary>Independent numeric fixtures for growth previews; never applies XP or writes saves.</summary>
    public static class StatGrowthAudit
    {
        // Technical fixtures only: never registered, written as content, or saved.
        private const string A = "@audit-only/growth-a", B = "@audit-only/growth-b", Rest = "@audit-only/no-growth";
        private const string StatA = "@audit-only/stat-a", StatB = "@audit-only/stat-b";
        [MenuItem("UDT3/Debug/Life/Run Stat Growth Audit")]
        public static void Execute()
        {
            try
            {
                AuditStartingSteps();
                AuditLockedAnchors();
                AuditInvalidInputs();
                AuditCapAndLargeInputs();
                AuditRepeatability();
                AuditFromCurrentProgress();
                AuditPreviewComposition();
                AuditPreviewIsolation();
                AuditPreviewRejections();
                AuditApprovedCatalogProjection();
                Debug.Log("[UDT3] STAT GROWTH AUDIT PASS | StartingValue:10 | MaximumValue:100" +
                    " | LockedAnchors:10 | AnchorBoundaries:PASS | InitialSteps:PASS" +
                    " | InvalidInputs:REJECTED | CapNeighborhood:201 | LongMaxValue:NO_OVERFLOW" +
                    " | Repeatability:PASS | FromCurrentProgress:PASS | PreviewStepsAndTotals:PASS | NoGrowth:PASS" +
                    " | PreviewReadOnlyAndIndependent:PASS | InvalidPreviewInputs:REJECTED" +
                    " | ApprovedThreeCardProjection:PASS | AssetPlayerStateAndSaveWrites:NONE");
            }
            catch (Exception exception)
            {
                Debug.LogError("[UDT3] STAT GROWTH AUDIT FAIL | " + exception.Message);
                throw;
            }
        }

        // The existing regression writes isolated test saves; reject ordinary projects before running it.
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
                throw new InvalidOperationException("Growth preview regression requires a disposable isolated batch project.");

            Execute();
            ActivityPlanCatalogAudit.ExecuteWithRegression();
            Debug.Log("[UDT3] GROWTH PREVIEW FOUNDATION AUDIT PASS");
        }

        private static void AuditStartingSteps()
        {
            Require(StatGrowthCalculator.StartingValue == 10 && StatGrowthCalculator.MaximumValue == 100,
                "Locked growth limits changed.");
            Expect(0, 10, 0, 8, 0);
            Expect(1, 10, 1, 8, 0);
            Expect(7, 10, 7, 8, 0);
            Expect(8, 11, 0, 8, 0);
            Expect(15, 11, 7, 8, 0);
            Expect(16, 12, 0, 9, 0);
            Expect(24, 12, 8, 9, 0);
            Expect(25, 13, 0, 9, 0);
            Expect(32, 13, 7, 9, 0);
            Expect(33, 13, 8, 9, 0);
            Expect(34, 14, 0, 10, 0);
            int[] values = { 10, 11, 12, 13, 18, 19, 20, 48, 49, 50, 98, 99 };
            int[] next = { 8, 8, 9, 9, 12, 12, 13, 27, 27, 28, 52, 52 };
            for (int i = 0; i < values.Length; i++)
                Require(StatGrowthCalculator.NextXp(values[i]) == next[i], "Next XP mismatch at " + values[i]);
        }

        private static void AuditLockedAnchors()
        {
            // Independent CURRENT LOCKED fixtures; never derive these expectations from the calculator.
            int[] values = { 10, 20, 30, 40, 50, 60, 70, 80, 90, 100 };
            long[] totals = { 0, 100, 250, 450, 700, 1000, 1350, 1750, 2200, 2700 };
            int[] next = { 8, 13, 18, 23, 28, 33, 38, 43, 48, 0 };
            int[] previousNext = { 0, 12, 17, 22, 27, 32, 37, 42, 47, 52 };
            for (int i = 0; i < values.Length; i++)
            {
                Require(StatGrowthCalculator.CumulativeXpForValue(values[i]) == totals[i],
                    "Cumulative XP anchor mismatch at " + values[i]);
                if (i > 0) Expect(totals[i] - 1, values[i] - 1, previousNext[i] - 1, previousNext[i], 0);
                Expect(totals[i], values[i], 0, next[i], 0);
                Expect(totals[i] + 1, values[i], i == values.Length - 1 ? 0 : 1,
                    next[i], i == values.Length - 1 ? 1 : 0);
            }
        }

        private static void AuditInvalidInputs()
        {
            foreach (int value in new[] { int.MinValue, -1, 0, 9, 100, 101, int.MaxValue })
                ExpectThrows<ArgumentOutOfRangeException>(() => StatGrowthCalculator.NextXp(value), "Invalid NextXp " + value);
            foreach (int value in new[] { int.MinValue, -1, 0, 9, 101, int.MaxValue })
                ExpectThrows<ArgumentOutOfRangeException>(() => StatGrowthCalculator.CumulativeXpForValue(value),
                    "Invalid cumulative target " + value);
            foreach (long xp in new[] { long.MinValue, -2700L, -1L })
                ExpectThrows<ArgumentOutOfRangeException>(() => StatGrowthCalculator.Evaluate(xp), "Negative XP " + xp);
        }

        private static void AuditCapAndLargeInputs()
        {
            // Explicit upper thresholds also catch an off-by-one conversion immediately before the cap.
            for (long xp = 2600; xp <= 2800; xp++)
            {
                if (xp < 2648) Expect(xp, 98, xp - 2596, 52, 0);
                else if (xp < 2700) Expect(xp, 99, xp - 2648, 52, 0);
                else Expect(xp, 100, 0, 0, xp - 2700);
            }
            Expect(2700, 100, 0, 0, 0);
            Expect(2701, 100, 0, 0, 1);
            Expect(5400, 100, 0, 0, 2700);
            Expect(int.MaxValue, 100, 0, 0, (long)int.MaxValue - 2700);
            Expect(long.MaxValue - 1, 100, 0, 0, long.MaxValue - 2701);
            Expect(long.MaxValue, 100, 0, 0, long.MaxValue - 2700);
        }

        private static void AuditRepeatability()
        {
            foreach (long xp in new[] { 0L, 8L, 24L, 32L, 99L, 100L, 2699L, 2700L, 2701L, long.MaxValue })
            {
                StatGrowthResult before = StatGrowthCalculator.Evaluate(xp);
                StatGrowthCalculator.Evaluate(725);
                StatGrowthCalculator.Evaluate(long.MaxValue);
                StatGrowthResult after = StatGrowthCalculator.Evaluate(xp);
                Require(before.TotalXp == after.TotalXp && before.Value == after.Value &&
                    before.XpIntoCurrentValue == after.XpIntoCurrentValue && before.XpToNextValue == after.XpToNextValue &&
                    before.XpBeyondCap == after.XpBeyondCap && before.IsAtCap == after.IsAtCap,
                    "Evaluation depends on preceding calls at XP " + xp);
            }
        }

        private static void AuditFromCurrentProgress()
        {
            string saveBefore = SaveSnapshot();
            PlayerState player = PlayerState.CreateDebugInitialState();
            Require(player.SetStatValueForDebug("STAT_STAMINA", 13) &&
                player.TryGetStatValue("STAT_STAMINA", out _), "Current-value read fixture failed.");
            string playerBefore = JsonUtility.ToJson(player);
            player.TryGetStatValue("STAT_STAMINA", out int currentValue);
            // Progress 7 is an independent arithmetic fixture. Do not interpret StatStateEntry.Xp here.
            ExpectResult(StatGrowthCalculator.EvaluateFromProgress(currentValue, 7, 8), 40, 14, 6, 10, 0);
            ExpectResult(StatGrowthCalculator.EvaluateFromProgress(99, 51, 8), 2707, 100, 0, 0, 7);
            ExpectResult(StatGrowthCalculator.EvaluateFromProgress(100, 7, 8), 2715, 100, 0, 0, 15);
            ExpectResult(StatGrowthCalculator.EvaluateFromProgress(10, 7, 0), 7, 10, 7, 8, 0);
            ExpectResult(StatGrowthCalculator.EvaluateFromProgress(13, 7, 0), 32, 13, 7, 9, 0);
            ExpectResult(StatGrowthCalculator.EvaluateFromProgress(99, 51, 0), 2699, 99, 51, 52, 0);
            ExpectResult(StatGrowthCalculator.EvaluateFromProgress(100, 0, 0), 2700, 100, 0, 0, 0);
            ExpectResult(StatGrowthCalculator.EvaluateFromProgress(100, 7, 0), 2707, 100, 0, 0, 7);

            StatGrowthResult first = StatGrowthCalculator.EvaluateFromProgress(13, 7, 8);
            StatGrowthResult second = StatGrowthCalculator.EvaluateFromProgress(first.Value, (int)first.XpIntoCurrentValue, 8);
            ExpectResult(second, 48, 15, 4, 10, 0);
            Require(second.Equals(StatGrowthCalculator.EvaluateFromProgress(13, 7, 16)),
                "Split additions differ from one combined addition.");
            StatGrowthResult cap = StatGrowthCalculator.EvaluateFromProgress(99, 51, 8);
            // Carrying the small mathematical excess tests composition, not a persisted cap policy.
            StatGrowthResult beyond = StatGrowthCalculator.EvaluateFromProgress(100, (int)cap.XpBeyondCap, 8);
            Require(beyond.Equals(StatGrowthCalculator.EvaluateFromProgress(99, 51, 16)),
                "Arithmetic cap excess was lost between composed calls.");
            Require(first.Equals(StatGrowthCalculator.EvaluateFromProgress(13, 7, 8)),
                "Current-progress calculation depends on earlier calls.");

            long capWithIntProgress = 2700L + int.MaxValue;
            ExpectResult(StatGrowthCalculator.EvaluateFromProgress(100, int.MaxValue, 0),
                capWithIntProgress, 100, 0, 0, int.MaxValue);
            foreach (StatGrowthResult wide in new[] {
                StatGrowthCalculator.EvaluateFromProgress(10, 0, long.MaxValue),
                StatGrowthCalculator.EvaluateFromProgress(13, 7, long.MaxValue - 32),
                StatGrowthCalculator.EvaluateFromProgress(100, int.MaxValue, long.MaxValue - capWithIntProgress) })
                ExpectResult(wide, long.MaxValue, 100, 0, 0, long.MaxValue - 2700);
            foreach (int value in new[] { int.MinValue, 9, 101, int.MaxValue })
                ExpectThrows<ArgumentOutOfRangeException>(() => StatGrowthCalculator.EvaluateFromProgress(value, 0, 0),
                    "Invalid current value " + value);
            foreach (int progress in new[] { int.MinValue, -1 })
                ExpectThrows<ArgumentOutOfRangeException>(() => StatGrowthCalculator.EvaluateFromProgress(100, progress, 0),
                    "Negative current progress " + progress);
            foreach (long award in new[] { long.MinValue, -1L })
                ExpectThrows<ArgumentOutOfRangeException>(() => StatGrowthCalculator.EvaluateFromProgress(13, 7, award),
                    "Negative added XP " + award);
            foreach (int value in new[] { 10, 13, 99 })
            {
                int cost = value == 10 ? 8 : value == 13 ? 9 : 52;
                ExpectThrows<ArgumentOutOfRangeException>(() => StatGrowthCalculator.EvaluateFromProgress(value, cost, 0),
                    "Non-normalized progress at " + value);
                ExpectThrows<ArgumentOutOfRangeException>(() => StatGrowthCalculator.EvaluateFromProgress(value, int.MaxValue, 0),
                    "Excess non-cap progress at " + value);
            }
            ExpectThrows<OverflowException>(() => StatGrowthCalculator.EvaluateFromProgress(10, 1, long.MaxValue),
                "Current progress plus added XP overflow");
            ExpectThrows<OverflowException>(() => StatGrowthCalculator.EvaluateFromProgress(13, 7, long.MaxValue - 31),
                "Cumulative current XP plus added XP overflow");
            ExpectThrows<OverflowException>(() => StatGrowthCalculator.EvaluateFromProgress(100, int.MaxValue,
                long.MaxValue - capWithIntProgress + 1), "Cap arithmetic overflow");
            Require(JsonUtility.ToJson(player) == playerBefore, "Arithmetic calculation changed the PlayerState read fixture.");
            Require(SaveSnapshot() == saveBefore, "Arithmetic calculation changed save existence or bytes.");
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

        private static void AuditPreviewComposition()
        {
            Dictionary<string, ActivityGrowthInput> content = PreviewContent();
            Func<string, ActivityGrowthInput> resolve = id => content.TryGetValue(id, out var value) ? value : null;
            PlanGrowthPreview repeated = PlanGrowthPreviewCalculator.Evaluate(new[] { A, A, A, A }, resolve);
            Require(repeated.TotalXp == 32 && repeated.Steps.Count == 4 && repeated.Stats.Count == 1,
                "Four repeated activities must accumulate 32 XP in one stat.");
            ExpectStat(repeated, StatA, 32, 13, 7, 9);
            int[] values = { 10, 11, 12, 12, 13 };
            long[] into = { 0, 0, 0, 8, 7 };
            int[] next = { 8, 8, 9, 9, 9 };
            for (int i = 0; i < 4; i++)
            {
                ActivityGrowthStep step = repeated.Steps[i];
                Require(step.SlotIndex == i && step.ActivityId == A && step.StatId == StatA && step.AwardedXp == 8,
                    "Repeated preview step lost its identity/order.");
                ExpectResult(step.Before, i * 8L, values[i], into[i], next[i], 0);
                ExpectResult(step.After, (i + 1) * 8L, values[i + 1], into[i + 1], next[i + 1], 0);
            }
            PlanGrowthPreview mixed = PlanGrowthPreviewCalculator.Evaluate(new[] { A, B, A, Rest }, resolve);
            Require(mixed.TotalXp == 24 && mixed.Steps.Count == 4 && mixed.Stats.Count == 2,
                "Mixed preview totals or stat grouping changed.");
            ExpectStat(mixed, StatA, 16, 12, 0, 9);
            ExpectStat(mixed, StatB, 8, 11, 0, 8);
            ExpectResult(mixed.Steps[1].Before, 0, 10, 0, 8, 0);
            ExpectResult(mixed.Steps[2].Before, 8, 11, 0, 8, 0);
            Require(mixed.Steps[3].ActivityId == Rest && mixed.Steps[3].StatId == "" &&
                mixed.Steps[3].AwardedXp == 0, "No-growth step was lost or assigned a stat.");
            ExpectResult(mixed.Steps[3].After, 0, 10, 0, 8, 0);
            foreach (string emptyStat in new[] { null, "" })
            {
                PlanGrowthPreview none = PlanGrowthPreviewCalculator.Evaluate(new[] { Rest, Rest, Rest, Rest },
                    id => new ActivityGrowthInput(id, emptyStat, 0));
                Require(none.TotalXp == 0 && none.Stats.Count == 0 && none.Steps.Count == 4,
                    "A no-growth plan manufactured stat growth.");
                foreach (ActivityGrowthStep step in none.Steps)
                    ExpectResult(step.After, 0, 10, 0, 8, 0);
            }
            PlanGrowthPreview wide = PlanGrowthPreviewCalculator.Evaluate(new[] { A, A, A, A },
                id => new ActivityGrowthInput(id, StatA, int.MaxValue));
            long total = 4L * int.MaxValue;
            Require(wide.TotalXp == total && wide.Stats.Count == 1, "Preview accumulation overflowed 32-bit XP.");
            ExpectResult(wide.Stats[0].Growth, total, 100, 0, 0, total - 2700);
        }

        private static void AuditPreviewIsolation()
        {
            Dictionary<string, ActivityGrowthInput> content = PreviewContent();
            Func<string, ActivityGrowthInput> resolve = id => content.TryGetValue(id, out var value) ? value : null;
            string[] ids = { A, B, A, Rest };
            PlanGrowthPreview old = PlanGrowthPreviewCalculator.Evaluate(ids, resolve);
            PlanGrowthPreview again = PlanGrowthPreviewCalculator.Evaluate(ids, resolve);
            Require(old.TotalXp == again.TotalXp && old.Steps.Count == again.Steps.Count &&
                old.Stats.Count == again.Stats.Count, "Repeated preview changed shape.");
            for (int i = 0; i < ids.Length; i++)
            {
                Require(old.Steps[i].ActivityId == ids[i] && again.Steps[i].ActivityId == ids[i] &&
                    old.Steps[i].SlotIndex == again.Steps[i].SlotIndex &&
                    old.Steps[i].StatId == again.Steps[i].StatId && old.Steps[i].AwardedXp == again.Steps[i].AwardedXp &&
                    old.Steps[i].Before.Equals(again.Steps[i].Before) && old.Steps[i].After.Equals(again.Steps[i].After),
                    "Preview changed input order or produced non-repeatable steps.");
            }
            IList<ActivityGrowthStep> steps = old.Steps as IList<ActivityGrowthStep>;
            IList<StatGrowthPreview> stats = old.Stats as IList<StatGrowthPreview>;
            Require(steps != null && steps.IsReadOnly && stats != null && stats.IsReadOnly,
                "Preview collections must be read-only.");
            ExpectThrows<NotSupportedException>(() => steps[0] = steps[1], "Preview step mutation");
            ExpectThrows<NotSupportedException>(() => stats.Clear(), "Preview stat mutation");
            ids[0] = Rest;
            content[A] = new ActivityGrowthInput(A, StatA, 16);
            content.Remove(B);
            Require(old.TotalXp == 24 && old.Steps[0].ActivityId == A && old.Steps[0].AwardedXp == 8,
                "Previous preview aliased mutable inputs.");
            ExpectStat(old, StatA, 16, 12, 0, 9);
            ExpectStat(old, StatB, 8, 11, 0, 8);
            ExpectThrows<InvalidOperationException>(() => PlanGrowthPreviewCalculator.Evaluate(ids, resolve),
                "Preview after resolver content removal");
        }

        private static void AuditPreviewRejections()
        {
            Dictionary<string, ActivityGrowthInput> content = PreviewContent();
            Func<string, ActivityGrowthInput> resolve = id => content.TryGetValue(id, out var value) ? value : null;
            ExpectThrows<ArgumentNullException>(() => PlanGrowthPreviewCalculator.Evaluate(null, resolve), "Null preview input");
            ExpectThrows<ArgumentNullException>(() => PlanGrowthPreviewCalculator.Evaluate(new[] { A }, null), "Null resolver");
            ExpectThrows<ArgumentException>(() => PlanGrowthPreviewCalculator.Evaluate(Array.Empty<string>(), resolve), "Empty preview");
            foreach (string id in new[] { null, "", " ", "\t", " " + A, A + " ", "@audit-only/has space" })
                ExpectThrows<ArgumentException>(() => PlanGrowthPreviewCalculator.Evaluate(new[] { id }, resolve), "Invalid preview ID");
            foreach (string id in new[] { "@audit-only/unknown", A.ToUpperInvariant() })
                ExpectThrows<InvalidOperationException>(() => PlanGrowthPreviewCalculator.Evaluate(new[] { id }, resolve),
                    "Unknown exact preview ID");
            ExpectThrows<InvalidOperationException>(() => PlanGrowthPreviewCalculator.Evaluate(new[] { A },
                _ => new ActivityGrowthInput(B, StatA, 8)), "Mismatched resolved activity ID");
            foreach (ActivityGrowthInput invalid in new[] {
                new ActivityGrowthInput(A, StatA, -1), new ActivityGrowthInput(A, "", 8),
                new ActivityGrowthInput(A, null, 8), new ActivityGrowthInput(A, " ", 0),
                new ActivityGrowthInput(A, StatA + " ", 8) })
                ExpectThrows<InvalidOperationException>(() => PlanGrowthPreviewCalculator.Evaluate(new[] { A }, _ => invalid),
                    "Invalid XP/stat content binding");
        }

        private static void AuditApprovedCatalogProjection()
        {
            ActivityPlanCatalog catalog = AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>(
                "Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
            Require(catalog != null, "Approved activity catalog is missing.");
            string before = EditorJsonUtility.ToJson(catalog);
            string[] ids = { "ACT_TRAIN_SELF_STAMINA_BASIC", "ACT_TRAIN_SELF_AGILITY_BASIC",
                "ACT_REST_HOME", "ACT_TRAIN_SELF_STAMINA_BASIC" };
            var plan = new HalfMonthPlan(4, catalog.IsKnownActivity);
            for (int i = 0; i < ids.Length; i++) Require(plan.TrySetSlot(i, ids[i], out _), "Approved plan setup failed.");
            Require(plan.TryConfirm(out var confirmed, out _), "Approved plan did not confirm.");
            PlanGrowthPreview preview = PlanGrowthPreviewCalculator.Evaluate(confirmed, id =>
            {
                PlanActivityCard card = catalog.FindCard(id);
                return card?.CreateGrowthInput();
            });
            Require(preview.TotalXp == 24 && preview.Steps.Count == 4 && preview.Stats.Count == 4,
                "Approved multi-stat training cards did not produce the expected preview.");
            ExpectStat(preview, "STAT_STAMINA", 10, 11, 2, 8);
            ExpectStat(preview, "STAT_AGILITY", 8, 11, 0, 8);
            ExpectStat(preview, "STAT_INTUITION", 4, 10, 4, 8);
            ExpectStat(preview, "STAT_CREATIVITY", 2, 10, 2, 8);
            Require(plan.IsConfirmed && EditorJsonUtility.ToJson(catalog) == before, "Preview mutated plan/catalog state.");
            for (int i = 0; i < ids.Length; i++)
                Require(plan.GetSlot(i) == ids[i] && confirmed[i] == ids[i], "Preview mutated a confirmed selection.");
        }

        private static Dictionary<string, ActivityGrowthInput> PreviewContent() =>
            new Dictionary<string, ActivityGrowthInput>(StringComparer.Ordinal) {
                { A, new ActivityGrowthInput(A, StatA, 8) }, { B, new ActivityGrowthInput(B, StatB, 8) },
                { Rest, new ActivityGrowthInput(Rest, "", 0) } };
        private static void ExpectStat(PlanGrowthPreview preview, string id, long xp, int value, long into, int next)
        {
            int matches = 0;
            foreach (StatGrowthPreview stat in preview.Stats) if (stat.StatId == id)
            {
                matches++;
                ExpectResult(stat.Growth, xp, value, into, next, 0);
            }
            Require(matches == 1, "Preview must contain exactly one entry for stat " + id);
        }

        private static void Expect(long total, int value, long into, int next, long beyond)
        {
            ExpectResult(StatGrowthCalculator.Evaluate(total), total, value, into, next, beyond);
        }
        private static void ExpectResult(StatGrowthResult result, long total, int value, long into, int next, long beyond)
        {
            Require(result.TotalXp == total && result.Value == value && result.XpIntoCurrentValue == into &&
                result.XpToNextValue == next && result.XpBeyondCap == beyond && result.IsAtCap == (value == 100),
                "Growth result mismatch at XP " + total + ": Value=" + result.Value +
                ", Into=" + result.XpIntoCurrentValue + ", Next=" + result.XpToNextValue +
                ", Beyond=" + result.XpBeyondCap);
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
