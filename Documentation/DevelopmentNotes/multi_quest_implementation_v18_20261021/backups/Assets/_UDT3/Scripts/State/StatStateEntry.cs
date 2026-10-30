using System;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;

namespace UDT3.State
{
    [Serializable]
    public class StatStateEntry
    {
        [SerializeField] private StableId statId;
        [SerializeField] private int value;
        // Residual progress below the cap. Cap excess follows only an explicitly supplied policy.
        [SerializeField] private int xp;

        public StableId StatId => statId;
        public int Value => value;
        public int Xp => xp;

        public StatStateEntry(
            StableId statId,
            int value,
            int xp)
        {
            this.statId = statId;
            this.value = value;
            this.xp = xp;
        }

        public void SetValueForDebug(
            int newValue)
        {
            value = newValue;
        }

        internal bool TryApplyXp(int amount, StatXpOverflowPolicy policy,
            out StatXpChange change, out StatXpFailure failure)
        {
            if (!StatXpRules.TryCalculate(statId.Value, value, xp, amount, policy, out change, out failure))
                return false;
            // All validation and arithmetic have completed before either serialized field changes.
            value = change.AfterValue;
            xp = change.AfterXp;
            return true;
        }

        // Only PlayerState's all-grant preflight calls this. No validation can fail mid-commit.
        internal void CommitValidatedXp(StatXpChange change)
        { value = change.AfterValue; xp = change.AfterXp; }
    }
}
