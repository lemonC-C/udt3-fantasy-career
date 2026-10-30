using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
namespace UDT3.UI
{
    [RequireComponent(typeof(InputField))]
    public sealed class InputPlaceholderOnFocus : MonoBehaviour,ISelectHandler,IDeselectHandler
    {
        private InputField input;private CanvasGroup hint;private bool selected;
        private void Awake() { input=GetComponent<InputField>(); if(input.placeholder!=null)hint=input.placeholder.GetComponent<CanvasGroup>() ?? input.placeholder.gameObject.AddComponent<CanvasGroup>(); }
        private void OnEnable() { if(input==null)input=GetComponent<InputField>();selected=EventSystem.current!=null&&EventSystem.current.currentSelectedGameObject==gameObject;Refresh(); }
        public void OnSelect(BaseEventData data) { selected=true;Refresh(); }
        public void OnDeselect(BaseEventData data) { selected=false;if(input.placeholder!=null)input.placeholder.enabled=string.IsNullOrEmpty(input.text);if(hint!=null)hint.alpha=1; }
        private void LateUpdate() { Refresh(); }
        private void Refresh() { if(input.placeholder!=null)input.placeholder.enabled=!selected&&!input.isFocused&&string.IsNullOrEmpty(input.text);if(hint!=null)hint.alpha=selected||input.isFocused ? 0 : 1; }
    }
}
