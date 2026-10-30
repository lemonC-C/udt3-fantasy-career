using System;

namespace UDT3.Runtime
{
    public readonly struct ActivityResultGaugeFrame
    {
        public int BeforeValue { get; }
        public int AfterValue { get; }
        public int CurrentValue { get; }
        public int ActualDelta => AfterValue - BeforeValue;
        public int ShownDelta => IsCurrentEndpoint ? CurrentValue - BeforeValue : 0;
        public float Fraction { get; }
        public bool IsCurrentEndpoint { get; }
        internal ActivityResultGaugeFrame(int before, int after, int current, int maximum, bool endpoint)
        {
            BeforeValue = before; AfterValue = after; CurrentValue = current;
            Fraction = (float)current / maximum; IsCurrentEndpoint = endpoint;
        }
    }

    /// <summary>Read-only interpolation over an already applied receipt. Never awards or restores resources.</summary>
    public static class ActivityResultGaugePresentation
    {
        public static ActivityResultGaugeFrame At(int before, int after, int live, int maximum, float progress)
        {
            if (maximum <= 0 || before < 0 || before > maximum || after < 0 || after > maximum || live < 0 || live > maximum)
                throw new ArgumentOutOfRangeException(nameof(maximum));
            if (float.IsNaN(progress) || float.IsInfinity(progress)) throw new ArgumentOutOfRangeException(nameof(progress));
            bool endpoint = live == after;
            double fraction = Math.Max(0, Math.Min(1, progress));
            int shown = endpoint ? (int)Math.Round(before + (after - before) * fraction) : live;
            return new ActivityResultGaugeFrame(before, after, shown, maximum, endpoint);
        }
    }
}
