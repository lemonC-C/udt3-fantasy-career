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
        public static string SaveFileName
        {
            get
            {
#if UNITY_EDITOR
                // Isolated batch play checks must never borrow an existing player's slot.
                if (Application.companyName == "UDT3_AutomatedAudit")
                {
                    string audit = UnityEditor.SessionState.GetString("UDT3.Audit.SaveFileOverride", "");
                    if (audit.StartsWith("birthday_integration_audit_", System.StringComparison.Ordinal) &&
                        System.IO.Path.GetFileName(audit) == audit && audit.EndsWith(".json", System.StringComparison.Ordinal)) return audit;
                }
#endif
                return IsFullAlpha ? "full_alpha_slot0.json" : "game_flow_prototype_slot0.json";
            }
        }
        public static string PolicyResource => IsFullAlpha ? "Production/FirstYearAlpha" : "Demo/ExperiencePolicy";
    }
}
