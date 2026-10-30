using System;
using System.Globalization;

namespace UDT3.Runtime
{
    /// <summary>A selected friend's scene; presentation data only, with no relationship or reward writes.</summary>
    public sealed class FriendRestScene
    {
        public string FriendId { get; }
        public string FriendName { get; }
        public string ActivityTitle { get; }
        public string IllustrationKey { get; }
        public string BackgroundModeId { get; }
        public string ExecutionText { get; }
        public string CompletedText { get; }

        internal FriendRestScene(string friendId, string friendName, string activityTitle,
            string illustrationKey, string backgroundModeId, string executionText, string completedText)
        {
            FriendId = friendId;
            FriendName = friendName;
            ActivityTitle = activityTitle;
            IllustrationKey = illustrationKey;
            BackgroundModeId = backgroundModeId;
            ExecutionText = executionText;
            CompletedText = completedText;
        }
    }

    /// <summary>Direct friend choices, with the seeded assignment retained for existing saved activities.</summary>
    public static class FriendRestPresentation
    {
        public const string ActivityId = "ACT_REST_FRIEND";
        public const string PrimaryStatId = "STAT_LEADERSHIP";
        public const int PrimaryXp = 5;
        public const string UriyaActivityId = "ACT_REST_FRIEND_URIYA";
        public const string DeborahActivityId = "ACT_REST_FRIEND_DEBORAH";
        public const string TimothyActivityId = "ACT_REST_FRIEND_TIMOTHY";
        public const int ChoicePrimaryXp = 8;
        public const int ChoiceSecondaryXp = 4;

        // The prototype's ordered pool is Uriya, Deborah, Timothy. Do not reorder it.
        private static readonly FriendRestScene[] Scenes =
        {
            new FriendRestScene("FRIEND_URIYA", "우리야", "우리야와 산책",
                "ART_REST_FRIEND_WALK", "REST_FRIEND_WALK",
                "우리야와 나란히 걸으며 서로 편한 속도에 걸음을 맞춘다.",
                "우리야와 천천히 산책하며 서로의 걸음에 속도를 맞췄다. 길을 돌아오는 동안 몸과 마음의 긴장을 풀었다."),
            new FriendRestScene("FRIEND_DEBORAH", "드보라", "드보라와 소풍",
                "ART_REST_FRIEND_PICNIC", "REST_FRIEND_PICNIC",
                "드보라와 돗자리를 펴고 간식을 나누며 느긋하게 쉰다.",
                "드보라와 돗자리를 펴고 간식을 나눠 먹었다. 서로 편한 자리를 살피며 느긋하게 쉬었다."),
            new FriendRestScene("FRIEND_TIMOTHY", "디모데", "디모데와 차 한잔",
                "ART_REST_FRIEND_TEA", "REST_FRIEND_TEA",
                "디모데와 차를 나눠 마시며 번갈아 이야기를 듣고 잠시 쉰다.",
                "디모데와 차를 나눠 마시며 서로의 이야기를 들었다. 서두르지 않고 대화를 이어 가며 한숨 돌렸다.")
        };

        public static bool IsDirectActivity(string activityId) => activityId == UriyaActivityId ||
            activityId == DeborahActivityId || activityId == TimothyActivityId;

        public static bool IsFriendActivity(string activityId) => activityId == ActivityId || IsDirectActivity(activityId);

        public static string SecondaryStatIdFor(string activityId)
        {
            switch (activityId)
            {
                case UriyaActivityId: return "STAT_STAMINA";
                case DeborahActivityId: return "STAT_EMPATHY";
                case TimothyActivityId: return "STAT_INTUITION";
                default: return null;
            }
        }

        public static FriendRestScene Resolve(string activityId, int runSeed, int halfMonthOffset, int slotIndex)
        {
            switch (activityId)
            {
                case UriyaActivityId: return Scenes[0];
                case DeborahActivityId: return Scenes[1];
                case TimothyActivityId: return Scenes[2];
                case ActivityId: return Resolve(runSeed, halfMonthOffset, slotIndex);
                default: throw new ArgumentException("Unknown friend activity.", nameof(activityId));
            }
        }

        public static FriendRestScene Resolve(int runSeed, int halfMonthOffset, int slotIndex)
        {
            if (halfMonthOffset < 0) throw new ArgumentOutOfRangeException(nameof(halfMonthOffset));
            if (slotIndex < 0 || slotIndex > 3) throw new ArgumentOutOfRangeException(nameof(slotIndex));
            // v0.9 friendFor(slot): floor(r01("friend:" + S.p + ":" + slot) * 3).
            string label = runSeed.ToString(CultureInfo.InvariantCulture) + "|friend:" +
                halfMonthOffset.ToString(CultureInfo.InvariantCulture) + ":" + slotIndex.ToString(CultureInfo.InvariantCulture);
            uint hash = 2166136261u;
            unchecked { foreach (char codeUnit in label) hash = (hash ^ codeUnit) * 16777619u; }
            int index = (int)((ulong)hash * (uint)Scenes.Length >> 32);
            return Scenes[index];
        }
    }
}
