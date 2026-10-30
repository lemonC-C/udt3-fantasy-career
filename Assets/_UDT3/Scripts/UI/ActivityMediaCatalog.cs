using System;
using UnityEngine;
namespace UDT3.UI {
    [Serializable] public sealed class ActivityModeMedia { public string modeId; public SeasonalBackgrounds seasons=new SeasonalBackgrounds(); }
    [CreateAssetMenu(menuName="UDT3/UI/Activity Seasonal Media")]
    public sealed class ActivityMediaCatalog : ScriptableObject {
        public ActivityModeMedia[] entries=Array.Empty<ActivityModeMedia>();
        public Sprite ForMode(string mode,int month){foreach(var entry in entries)if(entry!=null&&entry.modeId==mode)return entry.seasons?.ForMonth(month);return null;}
    }
}
