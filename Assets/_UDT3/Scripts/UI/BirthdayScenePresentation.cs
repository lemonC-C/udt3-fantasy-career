using UnityEngine;
namespace UDT3.UI
{
    public static class BirthdayScenePresentation
    {
        public const float EntryFadeOutDuration=1, BackgroundRevealDuration=1, BackgroundHoldDuration=1, DimDuration=.5f;
        public const float EntryDuration=EntryFadeOutDuration+BackgroundRevealDuration+BackgroundHoldDuration+DimDuration;
        public const float ExitFadeOutDuration=1, ExitBlackHoldDuration=1, ExitDuration=ExitFadeOutDuration+ExitBlackHoldDuration;
        private static float Ease(double time,float seconds)=>Mathf.SmoothStep(0,1,Mathf.Clamp01((float)(time/seconds)));
        public static bool UsesBirthdayBackground(double elapsed)=>elapsed>=EntryFadeOutDuration;
        public static DialogueSceneFrame Entry(double elapsed)
        {
            float black=elapsed<EntryFadeOutDuration ? Ease(elapsed,EntryFadeOutDuration) : 1-Ease(elapsed-EntryFadeOutDuration,BackgroundRevealDuration);
            float content=Ease(elapsed-EntryFadeOutDuration-BackgroundRevealDuration-BackgroundHoldDuration,DimDuration);
            return new DialogueSceneFrame(DialogueScenePresentation.BackgroundDimAlpha*content,black,content,elapsed>=EntryDuration);
        }
        public static DialogueSceneFrame Exit(double elapsed)=>new DialogueSceneFrame(0,Ease(elapsed,ExitFadeOutDuration),1,false);
    }
}
