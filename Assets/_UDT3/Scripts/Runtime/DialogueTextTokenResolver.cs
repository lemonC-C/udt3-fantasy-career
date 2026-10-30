using UDT3.State;

namespace UDT3.Runtime
{
    /// <summary>
    /// Resolves small, explicit authored dialogue tokens.
    /// This is deterministic and does not generate dialogue.
    /// </summary>
    public static class DialogueTextTokenResolver
    {
        public const string PlayerNameToken =
            "[PLAYER_NAME]";

        public static string Resolve(
            string authoredText,
            RunState runState)
        {
            if (string.IsNullOrEmpty(authoredText))
            {
                return authoredText ?? "";
            }

            if (!authoredText.Contains(
                PlayerNameToken))
            {
                return authoredText;
            }

            string playerName =
                runState?.PlayerState?.PlayerName;

            if (string.IsNullOrWhiteSpace(
                playerName))
            {
                // Preserve the authoring token instead of inventing a name.
                return authoredText;
            }

            return authoredText.Replace(
                PlayerNameToken,
                playerName);
        }
    }
}
