using System;
using System.Globalization;
using UDT3.State;

namespace UDT3.Runtime
{
    /// <summary>Versioned exploration reward arithmetic. Map layout/schema and growth curriculum are independent.</summary>
    public static class ExplorationXpPolicy
    {
        public const int IntroductionSaveVersion = 26;
        public const int LegacyTime = 0;
        public const int ManualWholeStep = 1;
        public const int Cap = 24;
        public const string ManualPolicyId = "UDT3.manual-whole-step.v1";
        // SHA-256 of the exact, human-readable Definition below. This is a rules fingerprint, not authentication.
        public const string ManualPolicyHash = "841060a4e70e6455dd50c54329e9e3685919b4dcc6d997d48eb0ff1929621950";
        public const string Definition = "UDT3.manual-whole-step.v1|sum=round(3*execution);tol=1e-7|sum30..300|H72,96|T=(510+3*sum)/10|capacity=floor(H*(510+3*sum)/240)|xp=min(24,floor(24*M/capacity))|M0..capacity|elapsed>=24*M/T-1e-6|weights=4,12,8;largest-remainder;tie=original-index";
        public const double ExecutionSumTolerance = 1e-7;
        public const double TimeTolerance = 1e-6;

        public static bool TryCalculateCapacity(double frozenExecution, int totalHours, out int capacity)
        {
            capacity = 0;
            if ((totalHours != 72 && totalHours != 96) || !Finite(frozenExecution)) return false;
            double sum = frozenExecution * 3;
            if (!Finite(sum) || sum < 30 - ExecutionSumTolerance || sum > 300 + ExecutionSumTolerance) return false;
            int integerSum = (int)Math.Round(sum, MidpointRounding.AwayFromZero);
            if (integerSum < 30 || integerSum > 300 || Math.Abs(sum - integerSum) > ExecutionSumTolerance) return false;
            capacity = (int)((long)totalHours * (510 + 3 * integerSum) / 240);
            return capacity > 0;
        }

        public static bool TryCalculateManual(double frozenExecution, int totalHours, int movedTiles, out int xp)
        {
            xp = 0;
            if (!TryCalculateCapacity(frozenExecution, totalHours, out int capacity) || movedTiles < 0 || movedTiles > capacity) return false;
            xp = Math.Min(Cap, (int)((long)Cap * movedTiles / capacity));
            return true;
        }

        internal static bool ValidateProgress(ExplorationProgressState progress, int saveVersion)
        {
            if (progress == null) return false;
            if (progress.XpPolicyVersion == LegacyTime)
                return string.IsNullOrEmpty(progress.XpPolicyId) && string.IsNullOrEmpty(progress.XpPolicyHash);
            if (saveVersion < IntroductionSaveVersion || progress.XpPolicyVersion != ManualWholeStep || !progress.UsesManualMap ||
                progress.XpPolicyId != ManualPolicyId || progress.XpPolicyHash != ManualPolicyHash ||
                !TryCalculateManual(progress.FrozenExecution, progress.TotalHours, progress.MovedTiles, out _)) return false;
            double speed = 60 + .9 * (progress.FrozenExecution - 10);
            return Finite(progress.ElapsedHours) && progress.ElapsedHours >= 0 && progress.ElapsedHours <= progress.TotalHours &&
                progress.MovedTiles * 24 / speed <= progress.ElapsedHours + TimeTolerance;
        }

        internal static bool ValidateRawProgress(string json, RunState run)
        {
            if (run == null || !ValidateProgress(run.ExplorationProgress, run.SaveVersion)) return false;
            if (run.SaveVersion >= IntroductionSaveVersion)
                return Integer(json, "xpPolicyVersion", run.ExplorationProgress.XpPolicyVersion) &&
                    String(json, "xpPolicyId", run.ExplorationProgress.XpPolicyId ?? "") &&
                    String(json, "xpPolicyHash", run.ExplorationProgress.XpPolicyHash ?? "");
            return AbsentOrZeroInteger(json, "xpPolicyVersion") && AbsentOrEmptyString(json, "xpPolicyId") &&
                AbsentOrEmptyString(json, "xpPolicyHash");
        }

        internal static bool Integer(string json, string field, int expected)
            => MemoryCardSaveEnvelope.Member(json, field, out var value) &&
                int.TryParse(value, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int parsed) && parsed == expected;
        internal static bool Number(string json, string field, double expected)
            => MemoryCardSaveEnvelope.Member(json, field, out var value) &&
                double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out double parsed) && Finite(parsed) && parsed == expected;
        internal static bool String(string json, string field, string expected)
        {
            if (!MemoryCardSaveEnvelope.Member(json, field, out var value) || value == null || value.Length < 2 || value[0] != '"' || value[value.Length - 1] != '"') return false;
            // Policy identifiers/hashes/run owners are canonical runtime values. JsonUtility quotes the value safely.
            try { return UnityEngine.JsonUtility.FromJson<StringValue>("{\"value\":" + value + "}").value == expected; }
            catch (ArgumentException) { return false; }
        }
        internal static bool AbsentOrZeroInteger(string json, string field)
        {
            if (MemoryCardSaveEnvelope.Member(json, field, out _)) return Integer(json, field, 0);
            // A failed Member may be a duplicate/encoded key, not an absent field.
            return !ContainsFieldToken(json, field);
        }
        internal static bool AbsentOrZeroNumber(string json, string field)
        {
            if (MemoryCardSaveEnvelope.Member(json, field, out _)) return Number(json, field, 0);
            return !ContainsFieldToken(json, field);
        }
        internal static bool AbsentOrEmptyString(string json, string field)
        {
            if (MemoryCardSaveEnvelope.Member(json, field, out _)) return String(json, field, "");
            return !ContainsFieldToken(json, field);
        }
        private static bool ContainsFieldToken(string json, string field) => json != null && json.IndexOf("\"" + field + "\"", StringComparison.Ordinal) >= 0;
        private static bool Finite(double value) => !double.IsNaN(value) && !double.IsInfinity(value);
        [Serializable] private sealed class StringValue { public string value; }
    }
}
