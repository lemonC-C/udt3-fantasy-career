using UDT3.State;

namespace UDT3.Runtime
{
    public static class CorePrerequisiteEvaluator
    {
        public static bool IsEventCompleted(
            RunState runState,
            string eventId)
        {
            return runState != null &&
                   runState.EventStates != null &&
                   runState.EventStates.IsCompleted(
                       eventId);
        }

        public static bool IsEventNotCompleted(
            RunState runState,
            string eventId)
        {
            return !IsEventCompleted(
                runState,
                eventId);
        }
    }
}
