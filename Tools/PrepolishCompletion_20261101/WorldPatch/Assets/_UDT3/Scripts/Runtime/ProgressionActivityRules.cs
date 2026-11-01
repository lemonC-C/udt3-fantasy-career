using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using UDT3.Core;
using UnityEngine;

namespace UDT3.Runtime
{
    /// <summary>Versioned XP definitions only. Names, requirements, prices and presentation stay in their existing assets.</summary>
    public static class ProgressionActivityRules
    {
        private const string ResourcePath = "Growth/ProgressionCurriculumV17";
        private const string PayloadHash = "7fc4a840d00bce1dfde63af8965b830dd572f4ffaf4fc4c9b2bbfec2d328840d";
        private static Dictionary<string, Entry> definitions;

        [Serializable] private sealed class Document
        {
            public int version;
            public string legacyDigest, currentDigest;
            public Entry[] rows;
        }
        [Serializable] private sealed class Entry
        {
            public string activityId, primaryStatId;
            public Grant[] legacy, current;
        }
        [Serializable] private sealed class Grant
        {
            public string statId;
            public int xp;
        }

        public static ActivityGrowthInput ResolveGrowth(PlanActivityCard card, ProgressionProfile profile)
        {
            if (card == null) return null;
            if (profile == null || !ProgressionProfiles.TryGet(profile.Id, profile.DefinitionHash, out var registered))
                throw new InvalidOperationException("등록된 회차 성장 규칙이 필요합니다.");
            EnsureDefinitions();
            if (JointWorkPresentation.IsJointActivity(card.ActivityId.Value))
                return JointWorkPresentation.GrowthInput(card);
            if (FriendRestPresentation.IsDirectActivity(card.ActivityId.Value))
            {
                string secondary = FriendRestPresentation.SecondaryStatIdFor(card.ActivityId.Value);
                if (card.ModeId.Value != "REST_FRIEND" ||
                    card.PrimaryStatId.Value != FriendRestPresentation.PrimaryStatId ||
                    card.PrimaryXp != FriendRestPresentation.ChoicePrimaryXp || card.SecondaryXpRewards.Count != 1 ||
                    card.SecondaryXpRewards[0].StatId.Value != secondary ||
                    card.SecondaryXpRewards[0].Xp != FriendRestPresentation.ChoiceSecondaryXp)
                    throw new InvalidOperationException("친구별 휴식 경험치 정의가 일치하지 않습니다.");
                var choiceInput = new ActivityGrowthInput(card.ActivityId.Value, new List<ActivityStatXpGrant> {
                    new ActivityStatXpGrant(FriendRestPresentation.PrimaryStatId, FriendRestPresentation.ChoicePrimaryXp),
                    new ActivityStatXpGrant(secondary, FriendRestPresentation.ChoiceSecondaryXp)
                });
                choiceInput.Validate();
                return choiceInput;
            }
            // Additive activity: retain the immutable 42-entry curriculum and its
            // profile hashes so existing runs keep their frozen XP contracts.
            if (card.ActivityId.Value == FriendRestPresentation.ActivityId)
            {
                if (card.ModeId.Value != "REST_FRIEND" ||
                    card.PrimaryStatId.Value != FriendRestPresentation.PrimaryStatId ||
                    card.PrimaryXp != FriendRestPresentation.PrimaryXp || card.SecondaryXpRewards.Count != 0)
                    throw new InvalidOperationException("친구와 쉬기 경험치 정의가 일치하지 않습니다.");
                var friendInput = new ActivityGrowthInput(FriendRestPresentation.ActivityId,
                    FriendRestPresentation.PrimaryStatId, FriendRestPresentation.PrimaryXp);
                friendInput.Validate();
                return friendInput;
            }
            if (!definitions.TryGetValue(card.ActivityId.Value, out var entry) ||
                !string.Equals(entry.primaryStatId, card.PrimaryStatId.Value ?? "", StringComparison.Ordinal))
                throw new InvalidOperationException("회차의 활동 경험치 정의가 일치하지 않습니다: " + card.ActivityId.Value);
            Grant[] source = registered.UsesCurrentCurriculum ? entry.current : entry.legacy;
            var grants = new List<ActivityStatXpGrant>(source.Length);
            foreach (var grant in source) grants.Add(new ActivityStatXpGrant(grant.statId, grant.xp));
            var input = new ActivityGrowthInput(card.ActivityId.Value, grants);
            input.Validate();
            return input;
        }

        private static void EnsureDefinitions()
        {
            if (definitions != null) return;
            var asset = Resources.Load<TextAsset>(ResourcePath);
            if (asset == null) throw new InvalidOperationException("회차별 활동 경험치 자료가 없습니다.");
            string hash;
            using (var sha = SHA256.Create())
                hash = BitConverter.ToString(sha.ComputeHash(asset.bytes)).Replace("-", "").ToLowerInvariant();
            if (hash != PayloadHash) throw new InvalidOperationException("회차별 활동 경험치 자료의 버전이 일치하지 않습니다.");
            var document = JsonUtility.FromJson<Document>(asset.text);
            if (document == null || document.version != 1 || document.rows == null || document.rows.Length != 42 ||
                document.legacyDigest != ProgressionProfiles.Legacy.CurriculumDefinitionHash ||
                document.currentDigest != ProgressionProfiles.Current.CurriculumDefinitionHash)
                throw new InvalidOperationException("회차별 활동 경험치 정의가 올바르지 않습니다.");
            var parsed = new Dictionary<string, Entry>(StringComparer.Ordinal);
            foreach (var row in document.rows)
            {
                if (row == null || string.IsNullOrWhiteSpace(row.activityId) || row.primaryStatId == null ||
                    row.legacy == null || row.current == null || parsed.ContainsKey(row.activityId))
                    throw new InvalidOperationException("중복되거나 누락된 활동 경험치 정의가 있습니다.");
                Validate(row.activityId, row.primaryStatId, row.legacy);
                Validate(row.activityId, row.primaryStatId, row.current);
                parsed.Add(row.activityId, row);
            }
            definitions = parsed;
        }

        private static void Validate(string activityId, string primary, Grant[] grants)
        {
            if ((primary.Length == 0 && grants.Length != 0) ||
                (primary.Length != 0 && (grants.Length == 0 || grants[0]?.statId != primary)))
                throw new InvalidOperationException("활동의 주능력 정의가 일치하지 않습니다: " + activityId);
            var copy = new List<ActivityStatXpGrant>();
            foreach (var grant in grants)
            {
                if (grant == null) throw new InvalidOperationException("활동 경험치 항목이 누락됐습니다.");
                copy.Add(new ActivityStatXpGrant(grant.statId, grant.xp));
            }
            new ActivityGrowthInput(activityId, copy).Validate();
        }
    }
}
