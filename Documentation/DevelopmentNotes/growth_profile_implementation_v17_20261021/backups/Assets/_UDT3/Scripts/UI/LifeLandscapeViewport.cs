using UnityEngine;

namespace UDT3.UI
{
    /// <summary>Keep the landscape layout inside the display's safe area; scenery stays fullscreen.</summary>
    public static class LifeLandscapeViewport
    {
        public static Rect Resolve(float screenWidth, float screenHeight, Rect bottomLeftSafeArea,
            out float scale, out Vector2 size)
        {
            screenWidth = Mathf.Max(1, screenWidth); screenHeight = Mathf.Max(1, screenHeight);
            float left = Mathf.Clamp(bottomLeftSafeArea.xMin, 0, screenWidth);
            float right = Mathf.Clamp(bottomLeftSafeArea.xMax, 0, screenWidth);
            float bottom = Mathf.Clamp(bottomLeftSafeArea.yMin, 0, screenHeight);
            float top = Mathf.Clamp(bottomLeftSafeArea.yMax, 0, screenHeight);
            if (right <= left || top <= bottom)
            { left = bottom = 0; right = screenWidth; top = screenHeight; }
            float width = right - left, height = top - bottom;
            // Existing life/Core layout uses 1120 x 630 logical units. Full HD multiplies by 12/7:
            // body/button 14 -> 24px, story 16 -> ~28px, auxiliary 12 -> ~20px, heading 21 -> 36px.
            // Use the same scale in large and small windows; keep wide/portrait surplus outside the UI.
            scale = Mathf.Min(width / 1120f, height / 630f);
            size = new Vector2(Mathf.Min(1120, width / scale), Mathf.Min(630, height / scale));
            return new Rect(left + (width - size.x * scale) * .5f,
                screenHeight - top + (height - size.y * scale) * .5f, size.x * scale, size.y * scale);
        }
    }
}
