using System;
namespace UDT3.Core
{
    // Exact pre-relocation contracts only. Never rewrite historical receipts or grant new items.
    // New arrivals/completions use the current hash; valid old checkpoints retain their recorded hash.
    public static class TrustQuestRegionHistory
    {
        private sealed class Entry
        {
            internal readonly string Quest, CurrentRegion, OldRegion, OldHash, CurrentHash;
            internal Entry(string quest,string current,string old,string hash,string currentHash)
            { Quest=quest; CurrentRegion=current; OldRegion=old; OldHash=hash; CurrentHash=currentHash; }
        }
        private static readonly Entry[] Entries = {
            new Entry("QUEST_GAIUS_TRUST_03", "S2", "N3", "cd6fc247e9a279562b1d4a28683428098f11c2d898c075f6a8de0512415e43bb", "afcd5e54d3d60adc51e64de3b29262d77c3ab491289d993e415819381d4366b1"),
            new Entry("QUEST_BENAIAH_TRUST_03", "W3", "N2", "fc3a52fc6db7d7f62906d95b58755a3e2ff161c7298d4790787f3a6ba6d51920", "3245e437e85ecc71ed1579082ddc03bbd3fcfde0dffec4f39f17da0e89ca9c74"),
            new Entry("QUEST_RHODA_TRUST_03", "N1", "N4", "23f5b35d40e70a8e7f0f896b82cccd4ebf98bb4c057bd41bc19ea929a08897f6", "726f7ba25b31914a1dd99fd92587ed0dd6567878ed57f985c15b72891d755186"),
        };
        private static Entry Find(TrustQuestDefinition definition)
        {
            if(definition==null || definition.DefinitionVersion!=1 || definition.Stage!=3) return null;
            foreach(var entry in Entries)
                if(entry.Quest==definition.QuestId && entry.CurrentRegion==definition.RegionId && entry.CurrentHash==definition.DefinitionHash) return entry;
            return null;
        }
        public static bool AcceptsSavedHash(TrustQuestDefinition definition,string hash)
        {
            if(definition==null || string.IsNullOrEmpty(hash)) return false;
            return hash==definition.DefinitionHash || hash==Find(definition)?.OldHash;
        }
        public static bool AcceptsPickupRegion(TrustQuestDefinition definition,string region)
        {
            if(definition==null || string.IsNullOrEmpty(region)) return false;
            return region==definition.RegionId || region==Find(definition)?.OldRegion;
        }
    }
}
