using UDT3.Core;

namespace UDT3.Runtime
{
    public static class PresentationTextResolver
    {
        public static string Resolve(
            CoreEventDefinition eventDefinition,
            string sourceId,
            string fallbackText = "")
        {
            if (eventDefinition == null ||
                string.IsNullOrWhiteSpace(sourceId))
            {
                return fallbackText ?? "";
            }

            string resolved =
                eventDefinition.FindPresentationText(
                    sourceId);

            return string.IsNullOrWhiteSpace(resolved)
                ? fallbackText ?? ""
                : resolved;
        }
    }
}
