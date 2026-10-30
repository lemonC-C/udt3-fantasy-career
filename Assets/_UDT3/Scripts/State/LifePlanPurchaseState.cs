using System;
using UnityEngine;

namespace UDT3.State
{
    /// <summary>A unique inventory purchase between already frozen activity effects.</summary>
    [Serializable]
    public sealed class LifePlanPurchaseState
    {
        [SerializeField] private int boundarySlotCount, price, beforeGold, afterGold;
        [SerializeField] private string itemId, sellerNpcId;
        public int BoundarySlotCount => boundarySlotCount;
        public int Price => price;
        public int BeforeGold => beforeGold;
        public int AfterGold => afterGold;
        public string ItemId => itemId;
        public string SellerNpcId => sellerNpcId;
        internal LifePlanPurchaseState(int boundary, string item, string seller, int cost, int gold)
        {
            boundarySlotCount = boundary; itemId = item; sellerNpcId = seller;
            price = cost; beforeGold = gold; afterGold = gold - cost;
        }
    }
}
