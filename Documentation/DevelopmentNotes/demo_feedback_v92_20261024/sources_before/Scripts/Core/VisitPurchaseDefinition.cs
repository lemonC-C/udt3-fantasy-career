using System;
using System.Collections.Generic;
using UnityEngine;

namespace UDT3.Core
{
    [Serializable]
    public sealed class VisitPurchaseItem
    {
        [SerializeField] private string itemId, title;
        public string ItemId => itemId;
        public string Title => title;
    }

    [Serializable]
    public sealed class VisitPurchaseSeller
    {
        [SerializeField] private string npcId, activityId, introduction, successText;
        [SerializeField] private int minimumStage, price;
        public string NpcId => npcId;
        public string ActivityId => activityId;
        public string Introduction => introduction;
        public string SuccessText => successText;
        public int MinimumStage => minimumStage;
        public int Price => price;
    }

    [Serializable]
    public sealed class VisitPurchaseDefinition
    {
        [SerializeField] private int contentVersion;
        [SerializeField] private VisitPurchaseItem[] items;
        [SerializeField] private VisitPurchaseSeller[] sellers;
        public IReadOnlyList<VisitPurchaseItem> Items => Array.AsReadOnly(items);
        public IReadOnlyList<VisitPurchaseSeller> Sellers => Array.AsReadOnly(sellers);
        public VisitPurchaseItem FindItem(string id) => Array.Find(items, i => i.ItemId == id);
        public VisitPurchaseSeller FindSeller(string npcId) => Array.Find(sellers, s => s.NpcId == npcId);
        public static VisitPurchaseDefinition FromJson(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) throw new ArgumentException("Visit purchase content is empty.");
            var value = JsonUtility.FromJson<VisitPurchaseDefinition>(json);
            if (value == null) throw new ArgumentException("Visit purchase content is null.");
            value.Validate();
            return value;
        }
        public void Validate()
        {
            if (contentVersion < 1 || items == null || items.Length == 0 || sellers == null || sellers.Length == 0)
                throw new ArgumentException("Visit purchase content is incomplete.");
            var ids = new HashSet<string>(StringComparer.Ordinal);
            foreach (var item in items)
                if (item == null || !ValidId(item.ItemId) || string.IsNullOrWhiteSpace(item.Title) || !ids.Add(item.ItemId))
                    throw new ArgumentException("Invalid or duplicate purchase item.");
            ids.Clear();
            foreach (var seller in sellers)
                if (seller == null || !ValidId(seller.NpcId) || !ValidId(seller.ActivityId) || !ids.Add(seller.NpcId) ||
                    seller.MinimumStage < 0 || seller.MinimumStage > 3 || seller.Price <= 0 ||
                    string.IsNullOrWhiteSpace(seller.Introduction) || string.IsNullOrWhiteSpace(seller.SuccessText))
                    throw new ArgumentException("Invalid or duplicate purchase seller.");
        }
        private static bool ValidId(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return false;
            foreach (char c in value) if (char.IsWhiteSpace(c)) return false;
            return true;
        }
    }
}
