using UnityEngine;
namespace UDT3.UI
{
    public sealed class FlowNpcActor : MonoBehaviour
    {
        public string npcId;
        public Sprite portrait,background;
        public SeasonalBackgrounds seasons=new SeasonalBackgrounds();
        public AudioClip music;
        [Range(0,1)] public float musicVolume=.6f;
        public static FlowNpcActor Find(string id)
        { foreach(var actor in FindObjectsByType<FlowNpcActor>(FindObjectsInactive.Include)) if(actor.npcId==id)return actor; return null; }
    }
}

