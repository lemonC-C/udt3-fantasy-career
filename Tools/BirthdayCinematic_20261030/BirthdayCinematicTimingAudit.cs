#if UNITY_EDITOR
using System;
using UDT3.UI;

namespace UDT3.EditorTools
{
    // Pure frame calculations only. No GameObjects, scene activation, clocks,
    // player state, resource grants, save reads, or save writes.
    public static class BirthdayCinematicTimingAudit
    {
        public const string Scope = "Pure birthday entry/exit timing and background handoff. This audit does not claim live UI, scene sequencing, persistence, or rendered-frame verification.";
        private const float Tolerance = .00001f;
        private static int assertions;

        public static int Run()
        {
            assertions = 0;
            Near(BirthdayScenePresentation.EntryFadeOutDuration, 1, "Outgoing background fades for one second");
            Near(BirthdayScenePresentation.BackgroundRevealDuration, 1, "Birthday background reveals for one second");
            Near(BirthdayScenePresentation.BackgroundHoldDuration, 1, "Birthday background remains clear for one second");
            Near(BirthdayScenePresentation.DimDuration, .5f, "Dim fades for half a second");
            Near(BirthdayScenePresentation.EntryDuration, 3.5f, "Entry duration");
            Near(BirthdayScenePresentation.EntryDuration,
                BirthdayScenePresentation.EntryFadeOutDuration + BirthdayScenePresentation.BackgroundRevealDuration +
                BirthdayScenePresentation.BackgroundHoldDuration + BirthdayScenePresentation.DimDuration,
                "Entry stages compose without an additional black hold");
            Near(BirthdayScenePresentation.ExitFadeOutDuration, 1, "Result fades out for one second");
            Near(BirthdayScenePresentation.ExitBlackHoldDuration, 1, "Exit holds full black for one second");
            Near(BirthdayScenePresentation.ExitDuration, 2, "Exit duration");
            Near(BirthdayScenePresentation.ExitDuration,
                BirthdayScenePresentation.ExitFadeOutDuration + BirthdayScenePresentation.ExitBlackHoldDuration,
                "Exit stages compose");

            Entry(-1, 0, 0, 0, false, false);
            Entry(0, 0, 0, 0, false, false);
            Entry(.25, 0, .15625f, 0, false, false);
            Entry(.5, 0, .5f, 0, false, false);
            Entry(.75, 0, .84375f, 0, false, false);
            Entry(1, 0, 1, 0, false, true);
            Entry(1.25, 0, .84375f, 0, false, true);
            Entry(1.5, 0, .5f, 0, false, true);
            Entry(1.75, 0, .15625f, 0, false, true);
            Entry(2, 0, 0, 0, false, true);
            Entry(2.5, 0, 0, 0, false, true);
            Entry(3, 0, 0, 0, false, true);
            Entry(3.125, .109375f, 0, .15625f, false, true);
            Entry(3.25, .35f, 0, .5f, false, true);
            Entry(3.375, .590625f, 0, .84375f, false, true);
            Entry(3.5, .7f, 0, 1, true, true);
            Entry(4, .7f, 0, 1, true, true);

            const double epsilon = .0001;
            Require(!BirthdayScenePresentation.UsesBirthdayBackground(1 - epsilon), "No background handoff before full black");
            Require(BirthdayScenePresentation.UsesBirthdayBackground(1), "Background handoff begins at full black");
            Require(BirthdayScenePresentation.UsesBirthdayBackground(1 + epsilon), "Background handoff stays active after full black");
            Require(!BirthdayScenePresentation.Entry(3.5 - epsilon).CanInteract, "No input immediately before entry completes");
            Require(BirthdayScenePresentation.Entry(3.5).CanInteract, "Input starts when entry completes");
            Require(BirthdayScenePresentation.Entry(3.5 + epsilon).CanInteract, "Input stays ready after entry completes");

            Exit(-1, 0);
            Exit(0, 0);
            Exit(.25, .15625f);
            Exit(.5, .5f);
            Exit(.75, .84375f);
            Exit(1, 1);
            Exit(1.5, 1);
            Exit(2, 1);
            Exit(3, 1);

            // Sampling independently checks the bounds and stage order between the
            // exact boundary/midpoint assertions above.
            float previousEntryBlack = 0, previousDim = 0, previousExitBlack = 0;
            for (int step = 0; step <= 400; step++)
            {
                double elapsed = step / 100.0;
                var frame = BirthdayScenePresentation.Entry(elapsed);
                Unit(frame.BlackAlpha, "Entry black alpha is bounded");
                Unit(frame.DimAlpha, "Entry dim alpha is bounded");
                Unit(frame.ContentAlpha, "Entry content alpha is bounded");
                Require(frame.CanInteract == (elapsed >= 3.5), "Entry interaction follows the final boundary");
                Require(BirthdayScenePresentation.UsesBirthdayBackground(elapsed) == (elapsed >= 1),
                    "Background handoff follows the full-black boundary");
                if (elapsed <= 1)
                    Require(frame.BlackAlpha + Tolerance >= previousEntryBlack, "Outgoing black grows monotonically");
                else if (elapsed <= 2)
                    Require(frame.BlackAlpha <= previousEntryBlack + Tolerance, "Incoming black clears monotonically");
                else
                    Near(frame.BlackAlpha, 0, "Black stays clear after background reveal");
                if (elapsed < 3)
                {
                    Near(frame.DimAlpha, 0, "No dim during background reveal or clear hold");
                    Near(frame.ContentAlpha, 0, "No dialogue during background reveal or clear hold");
                }
                Require(frame.DimAlpha + Tolerance >= previousDim, "Dim grows monotonically");
                Near(frame.DimAlpha, .7f * frame.ContentAlpha, "Content and dim share their fade fraction");
                previousEntryBlack = frame.BlackAlpha;
                previousDim = frame.DimAlpha;

                var exit = BirthdayScenePresentation.Exit(elapsed);
                Unit(exit.BlackAlpha, "Exit black alpha is bounded");
                Require(exit.BlackAlpha + Tolerance >= previousExitBlack, "Exit black grows monotonically");
                Near(exit.ContentAlpha, 1, "Exit retains the result behind its black overlay");
                Require(!exit.CanInteract, "Exit never accepts dialogue input");
                if (elapsed >= 1) Near(exit.BlackAlpha, 1, "Black remains opaque through and after the exit hold");
                previousExitBlack = exit.BlackAlpha;
            }
            return assertions;
        }

        private static void Entry(double elapsed, float dim, float black, float content, bool ready, bool birthdayBackground)
        {
            var frame = BirthdayScenePresentation.Entry(elapsed);
            Near(frame.DimAlpha, dim, "Entry dim at " + elapsed);
            Near(frame.BlackAlpha, black, "Entry black at " + elapsed);
            Near(frame.ContentAlpha, content, "Entry content at " + elapsed);
            Require(frame.CanInteract == ready, "Entry interaction at " + elapsed);
            Require(BirthdayScenePresentation.UsesBirthdayBackground(elapsed) == birthdayBackground,
                "Entry background at " + elapsed);
        }

        private static void Exit(double elapsed, float black)
        {
            var frame = BirthdayScenePresentation.Exit(elapsed);
            Near(frame.BlackAlpha, black, "Exit black at " + elapsed);
            Near(frame.ContentAlpha, 1, "Exit result content at " + elapsed);
            Require(!frame.CanInteract, "Exit interaction at " + elapsed);
        }

        private static void Unit(float actual, string label) =>
            Require(!float.IsNaN(actual) && !float.IsInfinity(actual) && actual >= 0 && actual <= 1, label);

        private static void Near(float actual, float expected, string label) =>
            Require(!float.IsNaN(actual) && !float.IsInfinity(actual) && Math.Abs(actual - expected) <= Tolerance,
                label + "; expected " + expected + ", actual " + actual);

        private static void Require(bool condition, string message)
        {
            assertions++;
            if (!condition) throw new InvalidOperationException("Birthday cinematic timing audit: " + message);
        }
    }
}
#endif
