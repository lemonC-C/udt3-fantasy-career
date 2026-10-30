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
            border = Panel(GameUiPalette.Blue);
            shadow = Panel(new Color(0, 0, 0, .16f));
            optionStyle = theme.Choice(16);
            optionStyle.alignment=TextAnchor.MiddleCenter;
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
                font = fonts.ChoiceFont, fontSize = Mathf.Max(1, Mathf.RoundToInt(16 * scale)),
                fontStyle = FontStyle.Normal, color = Color.white, textAnchor = TextAnchor.MiddleCenter,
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
            DialogueReaderUI.PauseAtChoice(retainedPanel,viewSize);
            if(Application.isPlaying && !DialogueChoiceBackdrop.Draw(viewSize,openedAt))return -1;
            const float margin=24;float top=Mathf.Max(margin,minimumTop),room=viewSize.y-top-margin;
            float width=Mathf.Min(viewSize.x*.64f,900),padding=0,gap=14,height=0;
            var heights=new float[count];
            for(int attempt=0;attempt<4;attempt++){
                height=gap*(count-1);
                for(int i=0;i<count;i++){heights[i]=Mathf.Max(44,TextHeight(options[i].Text,width-optionStyle.padding.horizontal)+optionStyle.padding.vertical+12);height+=heights[i];}
                if(height<=room)break;width=Mathf.Min(viewSize.x-48,width+viewSize.x*.08f);
            }
            textsFit=height<=room;
            float y=Mathf.Clamp((viewSize.y-height)*.5f,top,Mathf.Max(top,viewSize.y-margin-height));
            float reveal=Mathf.SmoothStep(0,1,Mathf.Clamp01((float)(Time.realtimeSinceStartupAsDouble-openedAt)/RevealDuration));
            popupRect=new Rect((viewSize.x-width)*.5f,y+(1-reveal)*8,width,height);
            DialogueReaderUI.PlaceChoiceToolbar(popupRect,viewSize);
            Color beforeColor = GUI.color; bool beforeEnabled = GUI.enabled;
            GUI.color = beforeColor * new Color(1, 1, 1, reveal);
            float rowY = popupRect.y + padding;
            int clicked = -1;
            for (int i = 0; i < count; i++)
            {
                var rect = new Rect(popupRect.x + padding, rowY, width - padding * 2, heights[i]);
                SceneUiDrawing.Box(new Rect(rect.x,rect.y+3,rect.width,rect.height),GUIContent.none,shadow,"ChoiceOptionShadow");
                bool active = inputReady && reveal >= 1 && options[i].Enabled && !DialogueReaderUI.ModalOpen;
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
