namespace UDT3.Core
{
    public static class CoreNodeTypeIds
    {
        public const string Scene = "SCENE";
        public const string ResponsibilityChoice = "RESPONSIBILITY_CHOICE";
        public const string StyleChoice = "STYLE_CHOICE";
        public const string StatGateBasic = "STAT_GATE_BASIC";
        public const string StatActionBasic = "STAT_ACTION_BASIC";
        public const string StatGateDeep = "STAT_GATE_DEEP";
        public const string StatActionDeep = "STAT_ACTION_DEEP";
        public const string NarrativeChoice = "NARRATIVE_CHOICE";
        public const string Result = "RESULT";
        public const string Reconverge = "RECONVERGE";
        public const string FinalePayoff = "FINALE_PAYOFF";
        public const string Complete = "COMPLETE";

        public static bool RequiresPlayerChoice(
            string nodeType)
        {
            return nodeType == ResponsibilityChoice ||
                   nodeType == StyleChoice ||
                   nodeType == NarrativeChoice;
        }

        public static bool RequiresStatResolution(
            string nodeType)
        {
            return nodeType == StatGateBasic ||
                   nodeType == StatGateDeep;
        }
    }
}
