using System;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace UDT3.Runtime
{
    /// <summary>A run-owned immutable rules definition. It never changes global arithmetic defaults.</summary>
    public sealed class ProgressionProfile
    {
        public string Id { get; }
        public string DefinitionHash { get; }
        public string CurriculumDefinitionHash { get; }
        public int StartingValue => 10;
        public int MaximumValue => 100;
        public int BaseCost { get; }
        public int StepSize { get; }
        public int XpToMaximum { get; }
        public bool UsesCurrentCurriculum { get; }
        public StatXpOverflowPolicy NewPlanOverflowPolicy => StatXpOverflowPolicy.Discard;

        internal ProgressionProfile(string id, int baseCost, int stepSize, string curriculumHash,
            bool currentCurriculum)
        {
            if (string.IsNullOrEmpty(id) || baseCost <= 0 || stepSize <= 0 || string.IsNullOrEmpty(curriculumHash))
                throw new ArgumentException("A complete progression definition is required.");
            Id = id; BaseCost = baseCost; StepSize = stepSize;
            CurriculumDefinitionHash = curriculumHash; UsesCurrentCurriculum = currentCurriculum;
            int total = 0;
            for (int value = StartingValue; value < MaximumValue; value++)
                total = checked(total + baseCost + (value - StartingValue) / stepSize);
            XpToMaximum = total;
            // The curriculum digest covers the approved existing 27 activity vectors and their
            // unchanged primary identities. Missing NPC quests do not silently close old lessons.
            string definition = "udt3-progression-v1|id=" + id + "|start=10|cap=100|base=" +
                baseCost.ToString(CultureInfo.InvariantCulture) + "|step=" + stepSize.ToString(CultureInfo.InvariantCulture) +
                "|curriculum-sha256=" + curriculumHash +
                "|access=v17-transitional:dido-none,gaius-star1,other10-legacy-stage2-evidence," +
                "work-prior-half-successful-visit,training-existing-evidence" +
                "|new-plan-overflow=discard|legacy-frozen-overflow=requiredecision-preserved" +
                "|resources=v14-unchanged";
            using (var sha = SHA256.Create())
                DefinitionHash = BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(definition)))
                    .Replace("-", "").ToLowerInvariant();
        }
    }

    public static class ProgressionProfiles
    {
        // Digests are semantic, not mutable AssetDatabase file hashes. They describe the exact
        // v16 existing-27 mapping; optional new training/cooperative proposals are excluded.
        public static ProgressionProfile Legacy { get; } = new ProgressionProfile("legacy_v14", 8, 2,
            "2d2c6f2f4c61868dd6b9f453883ed21803cdb7d2d13926b6d0357e3ee31c159b", false);
        public static ProgressionProfile Current { get; } = new ProgressionProfile("current_v17", 6, 5,
            "45c77157472367a54ae08d7cda7ab67490fa7b991869cdecef9d45601dfd6bce", true);

        public static bool TryGet(string id, string definitionHash, out ProgressionProfile profile)
        {
            profile = null;
            if (string.Equals(id, Legacy.Id, StringComparison.Ordinal) &&
                string.Equals(definitionHash, Legacy.DefinitionHash, StringComparison.Ordinal)) profile = Legacy;
            else if (string.Equals(id, Current.Id, StringComparison.Ordinal) &&
                string.Equals(definitionHash, Current.DefinitionHash, StringComparison.Ordinal)) profile = Current;
            return profile != null;
        }
    }
}
