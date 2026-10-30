using System;
using System.Collections.Generic;
using UnityEngine;
namespace UDT3.Core
{
    // Arithmetic options only, never saved Stable IDs.
    public enum CombatStatRounding { Floor=0, NearestHalfUp=1 }
    [Serializable] public sealed class CombatStatAxisMapping
    {
        [SerializeField] private CombatAxis axis;
        [SerializeField] private string[] statIds;
        public CombatAxis Axis => axis;
        public IReadOnlyList<string> StatIds => Array.AsReadOnly(statIds??Array.Empty<string>());
    }
    /// <summary>Content owns stat grouping, range and explicitly selected rounding policies.</summary>
    [Serializable] public sealed class CombatStatConversionDefinition
    {
        [SerializeField] private int contentVersion=1,minimumStatValue,maximumStatValue,axisScale;
        [SerializeField] private CombatStatRounding axisRounding,composureRounding;
        [SerializeField] private CombatStatAxisMapping[] axes;
        public int MinimumStatValue=>minimumStatValue;
        public int MaximumStatValue=>maximumStatValue;
        public int AxisScale=>axisScale;
        public CombatStatRounding AxisRounding=>axisRounding;
        public CombatStatRounding ComposureRounding=>composureRounding;
        public IReadOnlyList<CombatStatAxisMapping> Axes=>Array.AsReadOnly(axes??Array.Empty<CombatStatAxisMapping>());
        public static CombatStatConversionDefinition FromJson(string json)
        {
            if(string.IsNullOrWhiteSpace(json))throw new ArgumentException("Combat stat rules missing.");
            var result=JsonUtility.FromJson<CombatStatConversionDefinition>(json);
            if(result==null)throw new ArgumentException("Combat stat rules null.");result.Validate();return result;
        }
        public void Validate()
        {
            if(contentVersion!=1 || minimumStatValue<=0 || maximumStatValue<minimumStatValue || axisScale<=0 ||
                axes==null || axes.Length!=3 || axisRounding<CombatStatRounding.Floor || axisRounding>CombatStatRounding.NearestHalfUp ||
                composureRounding<CombatStatRounding.Floor || composureRounding>CombatStatRounding.NearestHalfUp)
                throw new ArgumentException("Combat stat conversion contract invalid.");
            var seenAxes=new HashSet<CombatAxis>();var seenStats=new HashSet<string>(StringComparer.Ordinal);
            foreach(var mapping in axes)
            {
                if(mapping==null || mapping.Axis<CombatAxis.Execution || mapping.Axis>CombatAxis.Connection ||
                    !seenAxes.Add(mapping.Axis) || mapping.StatIds.Count!=3)throw new ArgumentException("Exactly three distinct axes of three stats required.");
                foreach(var id in mapping.StatIds)
                    if(string.IsNullOrWhiteSpace(id) || id.Trim()!=id || !seenStats.Add(id))
                        throw new ArgumentException("Stat IDs must be exact, unique authority strings.");
            }
        }
    }
}
