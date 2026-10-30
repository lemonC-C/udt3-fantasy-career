using UnityEngine;

namespace UDT3.DebugTools
{
    public sealed partial class HalfMonthPlanPlayTest
    {
        [SerializeField] private bool enableStage1MicroTest;
        public bool Stage1MicroTestEnabled => enableStage1MicroTest;
    }
}
