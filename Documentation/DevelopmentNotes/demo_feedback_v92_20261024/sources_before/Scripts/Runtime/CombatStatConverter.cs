using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using UDT3.Core;
using UDT3.State;
namespace UDT3.Runtime
{
    /// <summary>Value-only encounter snapshot. No PlayerState, rule object or mutable stat entry is retained.</summary>
    public sealed class CombatStatSnapshot
    {
        public CombatVector BaseValues { get; }
        public int InitialComposure { get; }
        public IReadOnlyDictionary<string,int> StatValues { get; }
        internal CombatStatSnapshot(CombatVector bases,int composure,Dictionary<string,int> values)
        { BaseValues=bases;InitialComposure=composure;StatValues=new ReadOnlyDictionary<string,int>(new Dictionary<string,int>(values,StringComparer.Ordinal)); }
    }
    /// <summary>Read-only stat projection. Does not load/save, award XP or choose an encounter's comparison or enemy tuning.</summary>
    public static class CombatStatConverter
    {
        public static bool TryCapture(PlayerState player,CombatStatConversionDefinition rules,
            out CombatStatSnapshot snapshot,out string reason)
        {
            snapshot=null;reason="COMBAT_STAT_SOURCE_REQUIRED";
            if(player==null || rules==null)return false;
            try { rules.Validate(); }
            catch(ArgumentException){reason="COMBAT_STAT_RULES_INVALID";return false;}
            var values=new Dictionary<string,int>(StringComparer.Ordinal);var sums=new long[3];long all=0;
            foreach(var mapping in rules.Axes)
            foreach(string id in mapping.StatIds)
            {
                if(!player.TryGetStatProgress(id,out int value,out _))
                {reason="COMBAT_STAT_MISSING_OR_DUPLICATE:"+id;return false;}
                if(value<rules.MinimumStatValue || value>rules.MaximumStatValue)
                {reason="COMBAT_STAT_OUT_OF_RANGE:"+id;return false;}
                values.Add(id,value);sums[(int)mapping.Axis]+=value;all+=value;
            }
            long denominator=3L*rules.AxisScale;
            var bases=new CombatVector(Quantize(sums[0],denominator,rules.AxisRounding),
                Quantize(sums[1],denominator,rules.AxisRounding),Quantize(sums[2],denominator,rules.AxisRounding));
            int composure=Quantize(all,values.Count,rules.ComposureRounding);
            snapshot=new CombatStatSnapshot(bases,composure,values);reason=null;return true;
        }
        private static int Quantize(long numerator,long denominator,CombatStatRounding rounding)
        {
            // Round only the final quotient. Integer arithmetic specifies exact .5 behaviour.
            return checked((int)(rounding==CombatStatRounding.Floor ? numerator/denominator :
                (2*numerator+denominator)/(2*denominator)));
        }
    }
}
