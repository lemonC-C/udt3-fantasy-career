#if UNITY_EDITOR
namespace UDT3.EditorTools { public static class TrustQuestDesignFinalAudit { public static void Execute() { TrustQuestAudit.Execute(); ExplorationCombatPresentationAudit.Execute(); } } }
#endif
