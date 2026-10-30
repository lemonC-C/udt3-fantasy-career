#if UNITY_EDITOR
using System;
using UDT3.State;
namespace UDT3.EditorTools
{
    // Existing migration audits must model fields that really existed before Save14.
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
            foreach (var name in new[]{"purchaseSchemaVersion","purchases"})
                while(json.IndexOf("\""+name+"\":",StringComparison.Ordinal)>=0)
                    json=RoutineDialogueAudit.WithoutProperty(json,name);
            return json;
        }
    }
}
#endif
