using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;

namespace UDT3.State
{
    [Serializable]
    public class PlayerState
    {
        [NonSerialized] private ProgressionProfile growthProfile;
        public ProgressionProfile GrowthProfile => growthProfile ?? ProgressionProfiles.Legacy;
        internal bool BindGrowthProfile(ProgressionProfile profile)
        {
            if (profile == null || !ProgressionProfiles.TryGet(profile.Id, profile.DefinitionHash, out var registered) ||
                !ReferenceEquals(profile, registered)) return false;
            growthProfile = registered; return true;
        }
        [SerializeField] private int gold;
        [SerializeField] private int fatigue;
        [SerializeField] private int energyBudgetCurrent;

        [Header("Identity - U3 Technical")]
        [SerializeField] private string playerName;

        [SerializeField] private List<StatStateEntry> stats =
            new List<StatStateEntry>();

        [SerializeField] private List<StableId> inventoryIds =
            new List<StableId>();

        [SerializeField] private List<StableId> accessIds =
            new List<StableId>();

        [SerializeField] private List<StableId> techniqueIds =
            new List<StableId>();

        [SerializeField] private List<StableId> knowledgeIds =
            new List<StableId>();

        [SerializeField] private string birthday;

        public int Gold => gold;
        public int Fatigue => fatigue;
        // A persisted birthday completion owns this zero-slot recovery. Energy is
        // intentionally left alone; the next plan derives its budget from fatigue.
        internal bool TryClearFatigueForBirthday(int expectedFatigue)
        {
            if (fatigue != expectedFatigue || fatigue < 0 || fatigue > 100) return false;
            fatigue = 0;
            return true;
        }
        public int EnergyBudgetCurrent => energyBudgetCurrent;
        public string PlayerName => playerName;
        public IReadOnlyList<StatStateEntry> Stats => stats;
        public IReadOnlyList<StableId> InventoryIds => inventoryIds;

        public bool OwnsItem(string itemId)
        {
            if (inventoryIds == null || string.IsNullOrWhiteSpace(itemId)) return false;
            foreach (StableId item in inventoryIds) if (item.Value == itemId) return true;
            return false;
        }

        // The owning transaction validates the activity boundary and remaining plan first.
        // A unique item and its payment change together on the main thread.
        internal bool TryPurchaseUniqueItem(string itemId, int price, int expectedGold)
        {
            if (!PlanXpSettlement.ValidId(itemId) || price <= 0 || gold != expectedGold || gold < price ||
                inventoryIds == null || OwnsItem(itemId)) return false;
            inventoryIds.Add(new StableId(itemId));
            gold -= price;
            return true;
        }
        // The owning transaction supplies eligibility and a persistent receipt.
        internal bool TryCreditGold(int amount, int expectedGold)
        {
            if(amount <= 0 || gold != expectedGold || (long)gold + amount > int.MaxValue) return false;
            gold += amount;
            return true;
        }
        public IReadOnlyList<StableId> AccessIds => accessIds;
        public IReadOnlyList<StableId> TechniqueIds => techniqueIds;
        public IReadOnlyList<StableId> KnowledgeIds => knowledgeIds;
        public string Birthday => birthday;

        public static PlayerState CreateDebugInitialState()
        {
            PlayerState state =
                new PlayerState
                {
                    // Technical test name only.
                    // Final player-name input UX/schema is not locked yet.
                    playerName = "테스트"
                };

            state.InitializeCanonicalStats();

            return state;
        }

        public static PlayerState CreateLifeInitialState(int startingGold)
        {
            if (startingGold < 0) throw new ArgumentOutOfRangeException(nameof(startingGold));
            PlayerState state = CreateDebugInitialState();
            state.gold = startingGold;
            return state;
        }

        public bool SetPlayerName(
            string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return false;
            }

            playerName =
                value.Trim();

            return true;
        }

        public bool TrySetBirthday(LifeCalendar calendar, int month, int day)
        {
            if (calendar == null || !calendar.IsValidBirthday(month, day)) return false;
            birthday = $"{month:00}-{day:00}";
            return true;
        }

        public bool TryGetStatValue(
            string statId,
            out int value)
        {
            value = 0;

            StatStateEntry entry =
                FindStatEntry(statId);

            if (entry == null)
            {
                return false;
            }

            value =
                entry.Value;

            return true;
        }

        public bool SetStatValueForDebug(
            string statId,
            int value)
        {
            StatStateEntry entry =
                FindStatEntry(statId);

            if (entry == null)
            {
                return false;
            }

            entry.SetValueForDebug(
                value);

            return true;
        }

        /// <summary>Read an exact, unique entry without normalizing or repairing its stored progress.</summary>
        public bool TryGetStatProgress(string statId, out int value, out int xp)
        {
            value = 0;
            xp = 0;
            if (!TryFindUniqueStatEntry(statId, out StatStateEntry entry, out _)) return false;
            value = entry.Value;
            xp = entry.Xp;
            return true;
        }

        /// <summary>
        /// Apply one explicit XP effect atomically. This does not execute an activity,
        /// advance time, save, or provide plan-level duplicate protection.
        /// </summary>
        public bool TryApplyStatXp(string statId, int amount, StatXpOverflowPolicy policy,
            out StatXpChange change, out StatXpFailure failure)
        {
            change = default;
            if (!TryFindUniqueStatEntry(statId, out StatStateEntry entry, out failure)) return false;
            if (!StatXpRules.TryCalculate(statId, entry.Value, entry.Xp, amount, policy,
                out change, out failure, GrowthProfile)) return false;
            entry.CommitValidatedXp(change); return true;
        }

        internal bool TryApplyGrowthInput(ActivityGrowthInput input, StatXpOverflowPolicy policy,
            ActivityResourceChange resources, out IReadOnlyList<StatXpChange> changes, out StatXpFailure failure)
        {
            changes = null; failure = StatXpFailure.InvalidState;
            if (input == null || (resources != null && (!resources.Before.Matches(this) ||
                resources.AfterGold < 0 || resources.AfterEnergy < 0 || resources.AfterFatigue < 0))) return false;
            try { input.Validate(); }
            catch (InvalidOperationException) { return false; }
            catch (OverflowException) { failure = StatXpFailure.Overflow; return false; }
            var entries = new List<StatStateEntry>();
            var prepared = new List<StatXpChange>();
            foreach (var grant in input.XpGrants)
            {
                if (!TryFindUniqueStatEntry(grant.StatId, out StatStateEntry entry, out failure) ||
                    !StatXpRules.TryCalculate(grant.StatId, entry.Value, entry.Xp, grant.Xp,
                        policy, out StatXpChange change, out failure, GrowthProfile)) return false;
                entries.Add(entry); prepared.Add(change);
            }
            // No player field changes until every grant and the one resource effect are valid.
            changes = Array.AsReadOnly(prepared.ToArray());
            for (int i = 0; i < entries.Count; i++) entries[i].CommitValidatedXp(prepared[i]);
            if (resources != null)
            { gold = resources.AfterGold; energyBudgetCurrent = resources.AfterEnergy; fatigue = resources.AfterFatigue; }
            failure = StatXpFailure.None;
            return true;
        }

        // One shared Player instance is authoritative. All resource checks precede XP mutation;
        // after TryApplyXp succeeds only primitive assignments remain. Main-thread use only.
        internal bool TryApplyActivityEffect(ActivityGrowthInput input, StatXpOverflowPolicy policy,
            ActivityResourceChange resources, out StatXpChange change, out StatXpFailure failure)
        {
            change = default;
            if (resources == null) { failure = StatXpFailure.InvalidState; return false; }
            if (!TryApplyGrowthInput(input, policy, resources, out var changes, out failure)) return false;
            if (changes.Count > 0) change = changes[0];
            return true;
        }

        internal void SetLifeEnergyBudget(int budget)
        {
            if (budget < 0) throw new ArgumentOutOfRangeException(nameof(budget));
            energyBudgetCurrent = budget;
        }

        private bool TryFindUniqueStatEntry(string statId, out StatStateEntry entry, out StatXpFailure failure)
        {
            entry = null;
            failure = StatXpFailure.UnknownStat;
            if (string.IsNullOrWhiteSpace(statId)) return false;
            for (int i = 0; i < statId.Length; i++) if (char.IsWhiteSpace(statId[i])) return false;
            if (stats == null)
            {
                failure = StatXpFailure.InvalidState;
                return false;
            }
            StatStateEntry found = null;
            for (int i = 0; i < stats.Count; i++)
            {
                StatStateEntry candidate = stats[i];
                if (candidate == null)
                {
                    failure = StatXpFailure.InvalidState;
                    return false;
                }
                if (!string.Equals(candidate.StatId.Value, statId, StringComparison.Ordinal)) continue;
                if (found != null)
                {
                    failure = StatXpFailure.InvalidState;
                    return false;
                }
                found = candidate;
            }
            if (found == null) return false;
            entry = found;
            failure = StatXpFailure.None;
            return true;
        }

        private StatStateEntry FindStatEntry(
            string statId)
        {
            if (string.IsNullOrWhiteSpace(statId))
            {
                return null;
            }

            for (int i = 0;
                 i < stats.Count;
                 i++)
            {
                StatStateEntry entry =
                    stats[i];

                if (entry != null &&
                    entry.StatId.Value ==
                    statId)
                {
                    return entry;
                }
            }

            return null;
        }

        private void InitializeCanonicalStats()
        {
            stats.Clear();

            AddStat("STAT_STAMINA");
            AddStat("STAT_KNOWLEDGE");
            AddStat("STAT_AGILITY");
            AddStat("STAT_CRAFT");
            AddStat("STAT_OBSERVATION");
            AddStat("STAT_EMPATHY");
            AddStat("STAT_LEADERSHIP");
            AddStat("STAT_CREATIVITY");
            AddStat("STAT_INTUITION");
        }

        private void AddStat(
            string statId)
        {
            stats.Add(
                new StatStateEntry(
                    new StableId(statId),
                    10,
                    0));
        }
    }
}
