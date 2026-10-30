using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UDT3.UI
{
    /// <summary>Editable, finite month/day wheel with drag, scroll and snapping to the centre row.</summary>
    public sealed class FlowBirthdayWheel : MonoBehaviour, IBeginDragHandler, IEndDragHandler, IScrollHandler
    {
        public ScrollRect scroll;
        public Text[] rows;
        public string suffix;
        [Min(1)] public float rowHeight = 48;
        public Color ink = new Color(.16f,.25f,.24f);
        public UnityEvent<int> onValueChanged = new UnityEvent<int>();
        [SerializeField] private int count = 12, value = 1;
        private bool dragging;
        private float snapAfter;
        public int Value => value;
        public int Count => count;
        public void SetRange(int maximum, int selected)
        {
            count = Mathf.Clamp(maximum,1,rows.Length);
            scroll.content.sizeDelta = new Vector2(scroll.content.sizeDelta.x,(count+4)*rowHeight);
            for(int i=0;i<rows.Length;i++) rows[i].gameObject.SetActive(i<count);
            SetValue(selected,false);
        }
        public void SetValue(int selected, bool notify = true)
        {
            int next = Mathf.Clamp(selected,1,count);
            bool changed = next != value; value = next;
            scroll.StopMovement();
            scroll.content.anchoredPosition = new Vector2(0,(value-1)*rowHeight);
            RefreshRows();
            if(changed && notify) onValueChanged.Invoke(value);
        }
        public void CommitSelection()
        {
            SetValue(Mathf.RoundToInt(scroll.content.anchoredPosition.y/rowHeight)+1);
        }
        public void OnBeginDrag(PointerEventData data) { dragging=true; }
        public void OnEndDrag(PointerEventData data) { dragging=false; snapAfter=Time.unscaledTime+.12f; }
        public void OnScroll(PointerEventData data) { snapAfter=Time.unscaledTime+.15f; }
        private void LateUpdate()
        {
            if(scroll==null || scroll.content==null || rows==null || rows.Length==0) return;
            int next=Mathf.Clamp(Mathf.RoundToInt(scroll.content.anchoredPosition.y/rowHeight)+1,1,count);
            if(next!=value) { value=next; onValueChanged.Invoke(value); }
            if(!dragging && Time.unscaledTime>=snapAfter && Mathf.Abs(scroll.velocity.y)<30)
            {
                scroll.StopMovement();
                float target=(value-1)*rowHeight;
                float y=Mathf.Lerp(scroll.content.anchoredPosition.y,target,1-Mathf.Exp(-18*Time.unscaledDeltaTime));
                if(Mathf.Abs(y-target)<.1f) y=target;
                scroll.content.anchoredPosition=new Vector2(0,y);
            }
            RefreshRows();
        }
        private void RefreshRows()
        {
            float position=scroll.content.anchoredPosition.y/rowHeight;
            for(int i=0;i<rows.Length;i++)
            {
                rows[i].text=(i+1)+suffix;
                float distance=Mathf.Abs(i-position);
                rows[i].fontSize=i+1==value ? 28 : 24;
                rows[i].color=new Color(ink.r,ink.g,ink.b,Mathf.Lerp(1,.18f,Mathf.Clamp01(distance/2.5f)));
            }
        }
    }
}
