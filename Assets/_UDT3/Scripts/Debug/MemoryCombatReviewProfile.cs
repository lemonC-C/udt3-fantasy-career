using System;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;
namespace UDT3.DebugTools
{
    /// <summary>Independent encounter settings. Comparison/enemy tuning remain REVIEW; stat conversion is separately Owner-approved.</summary>
    [Serializable] public sealed class MemoryCombatReviewProfile
    {
        public bool reviewOnly;
        public int defaultCardCount;
        public CombatVector resolvedBaseValues;
        public CombatAxisComparison comparison;
        public static MemoryCombatReviewProfile Load()
        {
            var asset=Resources.Load<TextAsset>("CombatTests/FourMenuReviewV06");
            if(asset==null)throw new InvalidOperationException("Four-menu REVIEW inputs missing.");
            var result=JsonUtility.FromJson<MemoryCombatReviewProfile>(asset.text);
            if(result==null || !result.reviewOnly || result.defaultCardCount<0 || result.defaultCardCount>8)
                throw new ArgumentException("Invalid four-menu REVIEW profile.");
            return result;
        }
        public static CombatStatConversionDefinition LoadOwnerStatRules()
        {
            var asset=Resources.Load<TextAsset>("CombatTests/OwnerStatConversionV1");
            if(asset==null)throw new InvalidOperationException("Owner-approved combat stat conversion missing.");
            return CombatStatConversionDefinition.FromJson(asset.text);
        }
        public CombatEncounterDefinition CreateForPlayer(CombatEncounterDefinition baseline,int cardCount,
            PlayerState player,out CombatStatSnapshot snapshot)
        {
            if(!CombatStatConverter.TryCapture(player,LoadOwnerStatRules(),out snapshot,out string reason))
                throw new ArgumentException(reason);
            return CreateResolved(baseline,cardCount,snapshot.BaseValues,snapshot.InitialComposure);
        }
        // Retained historical resolved-input fixture for comparison audits; not the default Play source.
        public CombatEncounterDefinition Create(CombatEncounterDefinition baseline,int cardCount) =>
            CreateResolved(baseline,cardCount,resolvedBaseValues,baseline.InitialComposure);
        private CombatEncounterDefinition CreateResolved(CombatEncounterDefinition baseline,int cardCount,
            CombatVector bases,int composure)
        {
            if(baseline==null)throw new ArgumentNullException(nameof(baseline));
            baseline.Validate();
            if(cardCount<0 || cardCount>baseline.Cards.Count)throw new ArgumentOutOfRangeException(nameof(cardCount));
            var cards=new CombatCardDefinition[cardCount];
            for(int i=0;i<cardCount;i++)cards[i]=baseline.Cards[i];
            var actions=new CombatActionDefinition[7];
            for(int i=0;i<actions.Length;i++)actions[i]=baseline.Actions[i];
            return CombatEncounterDefinition.CreateAxisSelection(cards,actions,baseline.EnemyValues,
                composure,baseline.InitialVigor,bases,comparison);
        }
    }
}
