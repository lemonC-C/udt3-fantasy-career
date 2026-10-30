using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UDT3.ExplorationPreview
{
    /// <summary>Pointer state only; clicks never submit a second movement command.</summary>
    public sealed class ExplorationDirectionKey : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        private ExplorationDirectionalPad owner;
        private Image face;
        public Vector2Int Direction { get; private set; }

        internal void Initialize(ExplorationDirectionalPad pad, Vector2Int direction, Image keyFace)
        {
            owner = pad;
            Direction = direction;
            face = keyFace;
            SetPressed(false);
        }

        internal void SetPressed(bool pressed)
        {
            if (face == null) return;
            face.color = pressed ? new Color(.72f,.82f,.72f,1) : UDT3.UI.GameGuiTheme.ButtonColor;
            face.rectTransform.offsetMin = Vector2.zero;
            face.rectTransform.offsetMax = Vector2.zero;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left) owner?.Press(this, eventData.pointerId);
        }

        public void OnPointerUp(PointerEventData eventData) { owner?.Release(this, eventData.pointerId); }
        public void OnPointerExit(PointerEventData eventData) { owner?.Release(this, eventData.pointerId); }
        private void OnDisable() { owner?.Release(this); }
    }
}
