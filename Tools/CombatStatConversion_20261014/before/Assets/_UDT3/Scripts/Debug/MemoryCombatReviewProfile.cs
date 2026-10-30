using System;
using UnityEngine;
using UDT3.Core;
namespace UDT3.DebugTools
{
    /// <summary>Independent REVIEW inputs, never a character stat conversion or live encounter.</summary>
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
        public CombatEncounterDefinition Create(CombatEncounterDefinition baseline,int cardCount)
        {
            baseline.Validate();
            if(cardCount<0 || cardCount>8)throw new ArgumentOutOfRangeException(nameof(cardCount));
            var cards=new CombatCardDefinition[cardCount];
            for(int i=0;i<cardCount;i++)cards[i]=baseline.Cards[i];
            var actions=new CombatActionDefinition[7];
            for(int i=0;i<actions.Length;i++)actions[i]=baseline.Actions[i];
            return CombatEncounterDefinition.CreateAxisSelection(cards,actions,baseline.EnemyValues,
                baseline.InitialComposure,baseline.InitialVigor,resolvedBaseValues,comparison);
        }
    }
}
