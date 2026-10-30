using UnityEngine;

namespace UDT3.Runtime
{
    /// <summary>Build/editor selection only. It never imports or rewrites another profile's save.</summary>
    public static class GameReleaseProfile
    {
        public const string EditorSelectionKey = "UDT3.FullReleaseAlpha.Enabled";
        public static bool IsFullAlpha
        {
            get
            {
#if UDT3_FULL_ALPHA
                return true;
#elif UNITY_EDITOR
                return UnityEditor.SessionState.GetBool(EditorSelectionKey, false);
#else
                return false;
#endif
            }
        }
        public static string Id => IsFullAlpha ? "full-alpha-v1" : "demo-v122";
        public static string SaveFileName => IsFullAlpha ? "full_alpha_slot0.json" : "game_flow_prototype_slot0.json";
        public static string PolicyResource => IsFullAlpha ? "Production/FirstYearAlpha" : "Demo/ExperiencePolicy";
    }
}
