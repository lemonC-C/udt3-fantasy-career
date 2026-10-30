using System;
using UnityEngine;
namespace UDT3.UI {
    [CreateAssetMenu(menuName="UDT3/UI/전투·코어 배경 연결",fileName="EncounterPresentationMedia")]
    public sealed class EncounterBackgroundCatalog : ScriptableObject {
        [Serializable] public sealed class CoreBackground { public string eventId; public Sprite image; }
        [Header("전투 기본 배경")] public Sprite battle;
        [Header("코어이벤트별 배경 · 해당 이벤트에만 적용")]
        public CoreBackground[] coreEvents=Array.Empty<CoreBackground>();
        public static EncounterBackgroundCatalog Load()=>Resources.Load<EncounterBackgroundCatalog>("EncounterPresentationMedia");
        public Sprite ForCore(string eventId) {
            if(string.IsNullOrEmpty(eventId))return null;
            foreach(var entry in coreEvents)if(entry!=null && entry.eventId==eventId)return entry.image;
            return null;
        }
    }
}
