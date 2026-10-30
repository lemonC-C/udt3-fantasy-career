using System;
using UnityEngine;

namespace UDT3.State
{
    /// <summary>A confirmed absence tied to an already settled activity; no second settlement.</summary>
    [Serializable]
    public sealed class VisitOutcomeState
    {
        [SerializeField] private int halfMonthOffset;
        [SerializeField] private string npcId;
        [SerializeField] private string sourceEventId;
        [SerializeField] private bool explicitTest;
        [SerializeField] private LifeXpReceiptState receipt;
        public int HalfMonthOffset => halfMonthOffset;
        public string NpcId => npcId;
        public string SourceEventId => sourceEventId;
        public bool ExplicitTest => explicitTest;
        public LifeXpReceiptState Receipt => receipt;
        public bool Matches(int offset, int slot, string activity) => halfMonthOffset == offset &&
            receipt != null && receipt.SlotIndex == slot && receipt.ActivityId == activity;
        internal bool IsValid => halfMonthOffset >= 0 && !string.IsNullOrWhiteSpace(npcId) && receipt != null &&
            receipt.SlotIndex >= 0 && receipt.SlotIndex < 4 && !string.IsNullOrWhiteSpace(receipt.ActivityId) &&
            receipt.AwardedXp == 0 && string.IsNullOrEmpty(receipt.StatId) && !receipt.HasAdditionalXpPayload &&
            receipt.HasResources && receipt.Resources != null &&
            receipt.Resources.BeforeGold>=0 && receipt.Resources.AfterGold>=0 && receipt.Resources.BeforeEnergy>=0 &&
            receipt.Resources.AfterEnergy>=0 && receipt.Resources.BeforeFatigue>=0 && receipt.Resources.AfterFatigue>=0 &&
            (explicitTest ? string.IsNullOrEmpty(sourceEventId) : !string.IsNullOrWhiteSpace(sourceEventId));
        internal VisitOutcomeState(int offset, string npc, string eventId, bool test, LifeXpReceiptState settled)
        { halfMonthOffset=offset; npcId=npc; sourceEventId=eventId ?? ""; explicitTest=test; receipt=settled; }
    }
}
