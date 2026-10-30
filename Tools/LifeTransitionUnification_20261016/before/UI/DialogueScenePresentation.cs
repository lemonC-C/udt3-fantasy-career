using UnityEngine;

namespace UDT3.UI
{
    /// <summary>Presentation timing only. Dialogue cursors, rewards and saved effects belong to their runners.</summary>
    public readonly struct DialogueSceneFrame
    {
        public readonly float DimAlpha, BlackAlpha, ContentAlpha;
        public readonly bool CanInteract;
        public DialogueSceneFrame(float dim, float black, float content, bool ready)
        { DimAlpha = dim; BlackAlpha = black; ContentAlpha = content; CanInteract = ready; }
    }

    public static class DialogueScenePresentation
    {
        public const float BackgroundRevealDuration = .24f;
        public const float BackgroundHoldDuration = .42f;
        public const float DimDuration = .24f;
        public const float EntryDuration = BackgroundRevealDuration + BackgroundHoldDuration + DimDuration;
        public const float UndimDuration = .24f;
        public const float ExitBackgroundHoldDuration = .28f;
        public const float BlackoutDuration = .24f;
        public const float ExitDuration = UndimDuration + ExitBackgroundHoldDuration + BlackoutDuration;
        public const float BackgroundDimAlpha = .70f;

        private static float Ease(double elapsed, float duration) =>
            Mathf.SmoothStep(0, 1, Mathf.Clamp01((float)elapsed / duration));

        public static DialogueSceneFrame Entry(double elapsed)
        {
            float dim = Ease(elapsed - BackgroundRevealDuration - BackgroundHoldDuration, DimDuration);
            return new DialogueSceneFrame(BackgroundDimAlpha * dim,
                1 - Ease(elapsed, BackgroundRevealDuration), dim, elapsed >= EntryDuration);
        }

        public static DialogueSceneFrame Exit(double elapsed) => new DialogueSceneFrame(
            BackgroundDimAlpha * (1 - Ease(elapsed, UndimDuration)),
            Ease(elapsed - UndimDuration - ExitBackgroundHoldDuration, BlackoutDuration),
            1 - Ease(elapsed, .16f), false);

        // The full sprite extends below the viewport. Its lower body is behind the dialogue panel,
        // matching the Owner's reference without cropping or stretching the original bitmap.
        public static Rect PortraitRect(Vector2 viewSize) => new Rect(
            viewSize.x * (.5f - .386f * .5f), viewSize.y * .067f,
            viewSize.x * .386f, viewSize.y * 1.186f);
    }
}
