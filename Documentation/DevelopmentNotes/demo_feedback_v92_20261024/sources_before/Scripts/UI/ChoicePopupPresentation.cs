using System.Collections.Generic;
using UnityEngine;

namespace UDT3.UI
{
    public readonly struct ChoicePopupOption
    {
        public readonly string Text;
        public readonly bool Enabled;
        public ChoicePopupOption(string text, bool enabled = true)
        { Text = text ?? ""; Enabled = enabled; }
    }

    /// <summary>Shared choice visuals only. Callers retain authored dialogue and own every decision.</summary>
    public static class ChoicePopupPresentation
    {
        public const float RevealDuration = .18f;
        private static GameTypography fonts;
        private static GameGuiTheme theme;
        private static GUIStyle border, shadow, optionStyle;
        private static readonly List<Texture2D> textures = new List<Texture2D>();
        private static readonly TextGenerator measure = new TextGenerator();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset()
        {
            theme?.Dispose(); theme = null; fonts = null;
            foreach (var texture in textures) if (texture != null) Object.Destroy(texture);
            textures.Clear(); border = shadow = optionStyle = null;
        }

        private static GUIStyle Panel(Color color)
        {
            var texture = GameGuiTheme.CreateTexture(color, true, 12);
            textures.Add(texture);
            var style = new GUIStyle { border = new RectOffset(12, 12, 12, 12) };
            style.normal.background = texture;
            return style;
        }

        private static void Ensure(GameTypography typography)
        {
            if (theme != null && fonts == typography && optionStyle.normal.background != null) return;
            Reset(); fonts = typography; theme = new GameGuiTheme(typography);
            border = Panel(new Color32(161, 182, 161, 230));
            shadow = Panel(new Color(0, 0, 0, .16f));
            optionStyle = theme.Choice(14);
            optionStyle.padding = new RectOffset(18, 18, 5, 5);
        }

        private static float TextHeight(string text, float width)
        {
            float scale = GUI.matrix.MultiplyVector(Vector3.right).magnitude;
            var native = SceneUiRenderer.Current;
            if (native != null && native.canvas != null) scale /= native.canvas.scaleFactor;
            scale = Mathf.Max(.01f, scale);
            var settings = new TextGenerationSettings
            {
                font = fonts.ChoiceFont, fontSize = Mathf.Max(1, Mathf.RoundToInt(14 * scale)),
                fontStyle = FontStyle.Normal, color = Color.white, textAnchor = TextAnchor.MiddleLeft,
                lineSpacing = 1, scaleFactor = 1, richText = false,
                horizontalOverflow = HorizontalWrapMode.Wrap, verticalOverflow = VerticalWrapMode.Overflow,
                generationExtents = new Vector2(Mathf.Max(1, width * scale), 10000),
                updateBounds = true
            };
            float nativeHeight = measure.GetPreferredHeight(text, settings) / scale;
            if (native == null)
                nativeHeight = Mathf.Max(nativeHeight, optionStyle.CalcHeight(new GUIContent(text), width + optionStyle.padding.horizontal) - optionStyle.padding.vertical);
            return Mathf.Ceil(nativeHeight);
        }

        public static int Draw(Vector2 viewSize, Rect retainedPanel, IReadOnlyList<ChoicePopupOption> options,
            GameTypography typography, double openedAt, bool inputReady, out Rect popupRect, out bool textsFit,
            float minimumTop = 16)
        {
            Ensure(typography);
            int count = options?.Count ?? 0;
            popupRect = Rect.zero; textsFit = true;
            if (count == 0) return -1;
            const float margin = 16, separation = 12;
            float top = Mathf.Max(margin, minimumTop);
            bool protectedPanel = retainedPanel.width > 0 && retainedPanel.height > 0;
            float above = protectedPanel ? Mathf.Max(0, retainedPanel.y - separation - top) : viewSize.y - top - margin;
            float below = protectedPanel ? Mathf.Max(0, viewSize.y - margin - retainedPanel.yMax - separation) : 0;
            float room = Mathf.Max(above, below);
            float width = Mathf.Min(viewSize.x * .70f, viewSize.x - 32);
            float padding = 12, gap = 6, height = 0;
            var heights = new float[count];
            for (int attempt = 0; attempt < 5; attempt++)
            {
                height = padding * 2 + gap * (count - 1);
                for (int i = 0; i < count; i++)
                {
                    heights[i] = Mathf.Max(35, TextHeight(options[i].Text, width - padding * 2 - optionStyle.padding.horizontal) + optionStyle.padding.vertical + 2);
                    height += heights[i];
                }
                if (height <= room) break;
                padding = attempt >= 2 ? 6 : 8; gap = attempt >= 2 ? 3 : 4;
                width = Mathf.Min(viewSize.x - 32, width + viewSize.x * .08f);
            }
            bool fitsAbove = height <= above;
            float y = !protectedPanel ? Mathf.Clamp(viewSize.y * .55f - height * .5f, top, viewSize.y - margin - height)
                : fitsAbove ? retainedPanel.y - separation - height
                : retainedPanel.yMax + separation;
            textsFit = height <= room;
            // A too-large authored option set remains fully visible, with diagnostics flagging overlap.
            y = Mathf.Clamp(y, top, Mathf.Max(top, viewSize.y - margin - height));
            float reveal = Mathf.SmoothStep(0, 1, Mathf.Clamp01((float)(Time.realtimeSinceStartupAsDouble - openedAt) / RevealDuration));
            popupRect = new Rect((viewSize.x - width) * .5f, y + (1 - reveal) * 8, width, height);
            Color beforeColor = GUI.color; bool beforeEnabled = GUI.enabled;
            GUI.color = beforeColor * new Color(1, 1, 1, reveal);
            SceneUiDrawing.Box(new Rect(popupRect.x, popupRect.y + 4, width, height), GUIContent.none, shadow, "ChoicePopupShadow");
            SceneUiDrawing.Box(popupRect, GUIContent.none, border, "ChoicePopupBorder");
            SceneUiDrawing.Box(new Rect(popupRect.x + 1, popupRect.y + 1, width - 2, height - 2), GUIContent.none, theme.Panel, "ChoicePopupPanel");
            float rowY = popupRect.y + padding;
            int clicked = -1;
            for (int i = 0; i < count; i++)
            {
                var rect = new Rect(popupRect.x + padding, rowY, width - padding * 2, heights[i]);
                bool active = inputReady && reveal >= 1 && options[i].Enabled;
                GUI.enabled = beforeEnabled && active;
                if (reveal < 1)
                {
                    SceneUiDrawing.Box(rect, GUIContent.none, optionStyle, "ChoicePopupOption");
                    SceneUiDrawing.Label(rect, options[i].Text, optionStyle, "ChoicePopupOptionText");
                }
                else if (SceneUiRenderer.Current != null
                    ? SceneUiRenderer.Current.Button(rect, options[i].Text, optionStyle, "ChoicePopupOption")
                    : theme.Button(rect, options[i].Text, optionStyle)) clicked = i;
                rowY += heights[i] + gap;
            }
            GUI.enabled = beforeEnabled; GUI.color = beforeColor;
            return clicked;
        }
    }
}
