using UnityEngine;

namespace UDT3.UI
{
    /// <summary>Reuses the existing traveller sheet for the activity presentation.</summary>
    [CreateAssetMenu(menuName = "UDT3/UI/Activity Performer Media")]
    public sealed class ActivityPerformerMedia : ScriptableObject
    {
        public Texture2D sheet;
        [Min(1)] public int columns = 4;
        [Min(1)] public int rows = 3;
    }
}
