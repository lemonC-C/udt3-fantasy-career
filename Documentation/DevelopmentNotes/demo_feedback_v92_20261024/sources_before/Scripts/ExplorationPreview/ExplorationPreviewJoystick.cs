using UnityEngine;
using UnityEngine.EventSystems;

namespace UDT3.ExplorationPreview
{
    /// <summary>Only the detached map preview consumes this input. No life-session owner.</summary>
    public sealed class ExplorationPreviewJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        public RectTransform handle;
        public float radius = 65;
        public Vector2 Direction { get; private set; }
        private int pointer = int.MinValue;
        public void OnPointerDown(PointerEventData data)
        {
            if (pointer != int.MinValue) return;
            pointer = data.pointerId; OnDrag(data);
        }
        public void OnDrag(PointerEventData data)
        {
            if (pointer != data.pointerId) return;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)transform,
                    data.position, data.pressEventCamera, out var local)) return;
            Direction = Vector2.ClampMagnitude(local / Mathf.Max(1, radius), 1);
            if (handle != null) handle.anchoredPosition = Direction * radius;
        }
        public void OnPointerUp(PointerEventData data) { if (data.pointerId == pointer) ResetInput(); }
        public void ResetInput() { pointer = int.MinValue; Direction = Vector2.zero; if (handle != null) handle.anchoredPosition = Vector2.zero; }
        private void OnDisable() => ResetInput();
    }
}
