using UnityEngine;
using UnityEngine.UI;
namespace UDT3.UI
{
    /// <summary>A real, editable Canvas control bound to the existing game presentation.</summary>
    public sealed class SceneUiControl : MonoBehaviour
    {
        [HideInInspector] public string key, kind, group;
        [HideInInspector] public Vector2 generatedPosition, generatedSize;
        [HideInInspector] public int generatedFontSize;
        [HideInInspector] public Sprite generatedSprite;
        [Header("씬에서 편집하는 표시 설정")]
        public Vector2 positionOffset;
        public Vector2 sizeOffset;
        public int fontSizeOverride;
        public Sprite spriteOverride;
        public Font fontOverride;
        public bool overrideImageColor,overrideTextColor;
        public Color imageColor=Color.white,textColor=Color.white;
        [TextArea] public string textOverride;
        public Image image;
        public Text label;
        public Button button;
        // Preserve the already captured geometry across hot reload. Otherwise the explicit
        // offsets are captured again from the native RectTransform and applied a second time.
        [HideInInspector] public bool initialized;
        [HideInInspector] public Vector2 authoredPositionOffset, authoredSizeOffset;
    }
}
