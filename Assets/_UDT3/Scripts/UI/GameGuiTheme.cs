using System;
using System.Collections.Generic;
using UnityEngine;

namespace UDT3.UI
{
    /// <summary>Presentation styles shared with the approved life and visit screens.</summary>
    public sealed class GameGuiTheme : IDisposable
    {
        public static readonly Color Ink = new Color32(55, 72, 60, 255);
        public static readonly Color MutedInk = new Color32(103, 116, 102, 255);
        public static readonly Color PageColor = new Color32(246, 243, 235, 255);
        public static readonly Color PanelColor = new Color32(255, 253, 249, 230);
        public static readonly Color ButtonColor = GameUiPalette.Blue;
        public static readonly Color PrimaryColor = GameUiPalette.Navy;
        public static readonly Color SceneColor = new Color(.78f, .83f, .79f);
        private readonly GameTypography typography;
        private readonly List<Texture2D> textures = new List<Texture2D>();
        private readonly Dictionary<string, GUIStyle> labels = new Dictionary<string, GUIStyle>();
        private readonly Dictionary<Rect, float> buttonPress = new Dictionary<Rect, float>();
        private int pressedControl;
        private Rect pressedButton;
        public GUIStyle Panel { get; }
        public GUIStyle GlassPanel { get; }
        public GUIStyle ButtonStyle { get; }
        public GUIStyle PrimaryButtonStyle { get; }

        public GameGuiTheme(GameTypography fonts)
        {
            typography = fonts != null ? fonts : throw new ArgumentNullException(nameof(fonts));
            fonts.Validate();
            Panel = new GUIStyle { border = new RectOffset(24, 24, 24, 24) };
            Panel.normal.background = Texture(PanelColor);
            GlassPanel = new GUIStyle(Panel);
            GlassPanel.normal.background = Texture(new Color32(255, 253, 249, 132));
            ButtonStyle = new GUIStyle(GUI.skin.button)
            {
                font = typography.InterfaceFont, fontSize = 14, fontStyle = FontStyle.Normal,
                wordWrap = true, alignment = TextAnchor.MiddleCenter,
                border = new RectOffset(12, 12, 12, 12),
                padding = new RectOffset(10, 10, 4, 4), margin = new RectOffset()
            };
            SetButtonColors(ButtonStyle, Texture(ButtonColor, true, 12), Texture(PanelColor, true, 12), Ink);
            PrimaryButtonStyle = new GUIStyle(ButtonStyle) { font = typography.TitleFont };
            SetButtonColors(PrimaryButtonStyle, Texture(PrimaryColor, true, 12),
                Texture(GameUiPalette.Navy, true, 12), Color.white);
        }

        public GUIStyle Label(int size, GameTextRole role, TextAnchor anchor = TextAnchor.MiddleLeft, bool muted = false)
        {
            string key = size + ":" + role + ":" + anchor + ":" + muted;
            if (labels.TryGetValue(key, out GUIStyle cached)) return cached;
            var style = typography.CreateStyle(GUI.skin.label, role);
            if(role==GameTextRole.Story)style.name="UDT3.DialogueBody";
            style.fontSize = role == GameTextRole.Story ? 13 : role == GameTextRole.Title || role == GameTextRole.OutlineTitle ? (size >= 29 ? 21 : 14) : size <= 13 ? 12 : 14; style.wordWrap = true; style.alignment = anchor;
            style.padding = new RectOffset(); style.margin = new RectOffset();
            SetTextColors(style, muted ? MutedInk : Ink);
            labels.Add(key, style); return style;
        }

        public GUIStyle Choice(int size = 14)
        {
            var result = new GUIStyle(ButtonStyle)
            {
                font = typography.ChoiceFont, fontSize = 14, alignment = TextAnchor.MiddleLeft,
                padding = new RectOffset(18, 18, 8, 8)
            };
            SetButtonColors(result,Texture(PanelColor,true,12),Texture(GameUiPalette.Blue,true,12),Ink);
            return result;
        }

        public bool Button(Rect rect, string text, GUIStyle style)
        {
            if(SceneUiRenderer.Current!=null) return SceneUiRenderer.Current.Button(rect,text,style);
            bool hover = GUI.enabled && rect.Contains(Event.current.mousePosition);
            int before = GUIUtility.hotControl;
            bool down = Event.current.type == EventType.MouseDown && Event.current.button == 0;
            // Native capture keeps release-outside cancellation and disabled input unchanged.
            bool clicked = GUI.Button(rect, GUIContent.none, GUIStyle.none);
            if (down && before != GUIUtility.hotControl && GUIUtility.hotControl != 0)
            { pressedControl = GUIUtility.hotControl; pressedButton = rect; buttonPress[rect] = 1; }
            bool held = GUI.enabled && GUIUtility.hotControl != 0 &&
                GUIUtility.hotControl == pressedControl && pressedButton == rect;
            buttonPress.TryGetValue(rect, out float amount);
            if (Event.current.type == EventType.Repaint)
            {
                amount = held && hover ? 1 : Mathf.MoveTowards(amount, 0, Time.unscaledDeltaTime * 12);
                if (amount > 0) buttonPress[rect] = amount; else buttonPress.Remove(rect);
                Matrix4x4 matrix = GUI.matrix; Color color = GUI.color;
                float scale = 1 - .035f * amount;
                GUI.matrix = matrix * Matrix4x4.Translate(new Vector3(rect.center.x, rect.center.y + 2 * amount, 0)) *
                    Matrix4x4.Scale(new Vector3(scale, scale, 1)) *
                    Matrix4x4.Translate(new Vector3(-rect.center.x, -rect.center.y, 0));
                if (hover) GUI.color = color * new Color(.96f, .96f, .96f, 1);
                if (!GUI.enabled) GUI.color *= new Color(1, 1, 1, .45f);
                style.Draw(rect, new GUIContent(text), hover, held && hover, false, false);
                GUI.matrix = matrix; GUI.color = color;
            }
            return DialogueAdvanceAudio.Click(clicked);
        }

        public static void SetTextColors(GUIStyle style, Color color) =>
            style.normal.textColor = style.hover.textColor = style.active.textColor = style.focused.textColor = color;

        private static void SetButtonColors(GUIStyle style, Texture2D normal, Texture2D hover, Color text)
        {
            style.normal.background = style.focused.background = normal;
            style.hover.background = style.active.background = hover;
            SetTextColors(style, text);style.normal.textColor=style.focused.textColor=UiAccentPalette.TextOn(normal,text);style.hover.textColor=style.active.textColor=UiAccentPalette.TextOn(hover,text);
        }

        private Texture2D Texture(Color color, bool rounded = true, float radius = 20)
        {
            Texture2D result = CreateTexture(color, rounded, radius);
            textures.Add(result); return result;
        }

        public static Texture2D CreateTexture(Color color, bool rounded = true, float radius = 20, int width = 64, int height = 64)
        {
            Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false)
            { hideFlags = HideFlags.HideAndDontSave, wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            color=UiAccentPalette.Replace(color);
            Color[] pixels = new Color[width * height];
            for (int y = 0; y < height; y++) for (int x = 0; x < width; x++)
            {
                Color pixel = color;
                if (rounded)
                {
                    float dx = Mathf.Max(radius - (x + .5f), (x + .5f) - (width - radius));
                    float dy = Mathf.Max(radius - (y + .5f), (y + .5f) - (height - radius));
                    float distance = Mathf.Sqrt(Mathf.Max(dx, 0) * Mathf.Max(dx, 0) + Mathf.Max(dy, 0) * Mathf.Max(dy, 0));
                    pixel.a *= Mathf.Clamp01(radius - distance + .5f);
                }
                pixels[y * width + x] = pixel;
            }
            texture.SetPixels(pixels); texture.Apply(); return texture;
        }

        public void Dispose()
        {
            foreach (var texture in textures)
                if (texture != null)
                {
                    if (Application.isPlaying) UnityEngine.Object.Destroy(texture);
                    else UnityEngine.Object.DestroyImmediate(texture);
                }
            textures.Clear(); labels.Clear(); buttonPress.Clear();
        }
    }
}

