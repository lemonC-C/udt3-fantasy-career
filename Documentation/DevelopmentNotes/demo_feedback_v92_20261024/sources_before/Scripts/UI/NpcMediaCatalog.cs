using System;
using System.Collections.Generic;
using UnityEngine;
namespace UDT3.UI
{
    [Serializable] public sealed class NpcPortraitExpression { public string label; public Sprite sprite; }
    [Serializable] public sealed class NpcMediaEntry
    {
        public string npcId, displayName;
        public string characterName;
        // Normalized portrait crop, measured from the top-left of the sprite.
        public Rect relationshipFaceCrop = new Rect(.25f,.035f,.5f,.25f);
        public Texture2D background;
        public Sprite backgroundSprite,portraitSprite;
        public NpcPortraitExpression[] expressions = Array.Empty<NpcPortraitExpression>();
        public SeasonalBackgrounds seasons=new SeasonalBackgrounds();
        public AudioClip bgm;
        [Range(0,1)] public float volume = .6f;
    }
    [CreateAssetMenu(menuName="UDT3/UI/NPC Background and BGM")]
    public sealed class NpcMediaCatalog : ScriptableObject
    {
        public List<NpcMediaEntry> entries = new List<NpcMediaEntry>();
        public NpcMediaEntry Find(string id) => entries.Find(x => x != null && x.npcId == id);
    }
}

