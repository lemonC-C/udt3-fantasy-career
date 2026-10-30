using UnityEngine;
namespace UDT3.UI {
    [CreateAssetMenu(menuName="UDT3/Audio/Demo Combat Music")]
    public sealed class DemoCombatAudio:ScriptableObject {
        public AudioClip battle,ending;
        [Range(0,1)] public float volume=.6f;
    }
}
