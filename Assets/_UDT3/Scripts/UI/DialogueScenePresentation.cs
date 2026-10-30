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
        public const float BlackHoldDuration = 1;
        public const float BackgroundRevealDuration = 1;
        public const float BackgroundHoldDuration = 1;
        public const float DimDuration = .5f;
        public const float EntryDuration = BlackHoldDuration + BackgroundRevealDuration + BackgroundHoldDuration + DimDuration;
        public const float UndimDuration = 0;
        public const float ExitBackgroundHoldDuration = 0;
        public const float BlackoutDuration = 1;
        public const float ExitDuration = UndimDuration + ExitBackgroundHoldDuration + BlackoutDuration;
        public const float BackgroundDimAlpha = .70f;
        private static readonly DialogueSceneTiming DefaultTiming = DialogueSceneTiming.Default();

        private static float Ease(double elapsed, float duration)
        {
            duration = DialogueSceneTiming.Seconds(duration);
            return duration <= 0 ? (elapsed >= 0 ? 1 : 0) :
                Mathf.SmoothStep(0, 1, Mathf.Clamp01((float)elapsed / duration));
        }

        public static DialogueSceneFrame Entry(double elapsed) => Entry(elapsed, DefaultTiming);

        public static DialogueSceneFrame Entry(double elapsed, DialogueSceneTiming timing)
        {
            timing = timing ?? DefaultTiming;
            float blackHold = DialogueSceneTiming.Seconds(timing.blackHold);
            float reveal = DialogueSceneTiming.Seconds(timing.backgroundFadeIn);
            float hold = DialogueSceneTiming.Seconds(timing.backgroundHold);
            float dim = Ease(elapsed - blackHold - reveal - hold, timing.dimFadeIn);
            return new DialogueSceneFrame(BackgroundDimAlpha * dim,
                1 - Ease(elapsed - blackHold, reveal), dim, elapsed >= timing.EntryDuration);
        }

        public static DialogueSceneFrame Exit(double elapsed) => Exit(elapsed, DefaultTiming);

        public static DialogueSceneFrame Exit(double elapsed, DialogueSceneTiming timing)
        {
            timing = timing ?? DefaultTiming;
            float undim = DialogueSceneTiming.Seconds(timing.dimFadeOut);
            float hold = DialogueSceneTiming.Seconds(timing.exitBackgroundHold);
            float content = 1 - Ease(elapsed, undim);
            return new DialogueSceneFrame(BackgroundDimAlpha * content,
                Ease(elapsed - undim - hold, timing.backgroundFadeOut), content, false);
        }

        // The full sprite extends below the viewport. Its lower body is behind the dialogue panel,
        // matching the Owner's reference without cropping or stretching the original bitmap.
        public static Rect PortraitRect(Vector2 viewSize) => new Rect(
            viewSize.x * (.5f - .386f * .5f), viewSize.y * .067f,
            viewSize.x * .386f, viewSize.y * 1.186f);
    }
}
