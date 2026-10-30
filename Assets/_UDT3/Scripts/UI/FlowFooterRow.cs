using UnityEngine;
namespace UDT3.UI
{
    [ExecuteAlways]
    public sealed class FlowFooterRow : MonoBehaviour
    {
        public RectTransform viewport;
        void LateUpdate()
        {
            if(viewport==null)return;
            var rect=(RectTransform)transform;
            rect.sizeDelta=viewport.rect.size;
            rect.position=viewport.TransformPoint(viewport.rect.center);
        }
    }
}
