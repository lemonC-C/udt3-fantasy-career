#if UNITY_EDITOR
using System;
using UDT3.State;
using UnityEngine;
namespace UDT3.EditorTools
{
    // Existing migration audits must model fields that really existed before Save14/17.
    internal static class LegacyPurchaseFixture
    {
        internal static bool HasEmptyCurrentSchema(LifeProgressState life)
        {
            var settlement = life?.Settlement;
            return settlement == null || (settlement.PurchaseSchemaVersion == 1 &&
                settlement.Purchases != null && settlement.Purchases.Count == 0);
        }

        internal static string Strip(string json)
        {
            // A historical fixture must not discard real secondary rewards to look old.
            // Existing visit fixtures have empty XP arrays, so only the schema extension is removed.
            var frozen = JsonUtility.FromJson<RunState>(json)?.LifeProgress?.Settlement;
            if (frozen != null)
            {
                if (frozen.Entries != null) foreach (var entry in frozen.Entries)
                    if (entry?.AdditionalXpInputs != null && entry.AdditionalXpInputs.Count != 0)
                        throw new InvalidOperationException("A legacy fixture cannot erase real secondary XP inputs.");
                if (frozen.Receipts != null) foreach (var receipt in frozen.Receipts)
                    if (receipt?.AdditionalStatReceipts != null && receipt.AdditionalStatReceipts.Count != 0)
                        throw new InvalidOperationException("A legacy fixture cannot erase real secondary XP receipts.");
            }
            foreach (var name in new[]{"purchaseSchemaVersion","purchases","xpGrantSchemaVersion","additionalXpInputs","additionalStatReceipts"})
                while(json.IndexOf("\""+name+"\":",StringComparison.Ordinal)>=0)
                    json=RoutineDialogueAudit.WithoutProperty(json,name);
            return json;
        }
    }
}
#endif
