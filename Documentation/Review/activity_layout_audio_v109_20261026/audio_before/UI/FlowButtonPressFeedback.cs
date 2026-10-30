using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
namespace UDT3.UI
{
    [RequireComponent(typeof(Button))]
    public sealed class FlowButtonPressFeedback : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler, ISubmitHandler
    {
        [Range(.8f,1)] public float pressedScale=.965f;
        [Min(1)] public float releaseSpeed=12;
        private Button button;
        private Vector3 restingScale;
        private bool held, inside;
        private float amount, pulseUntil;
        private int pointer;
        public float PressAmount => amount;
        private void Awake() { button=GetComponent<Button>(); UiAccentPalette.Apply(transform);BlueBackgroundForeground.Attach(gameObject); }
        private void OnEnable() { restingScale=transform.localScale; }
        public void OnPointerDown(PointerEventData e) { if(e.button!=PointerEventData.InputButton.Left || !button.IsInteractable()) return; pointer=e.pointerId; held=inside=true; amount=1; transform.localScale=restingScale*pressedScale; }
        public void OnPointerUp(PointerEventData e) { if(e.pointerId==pointer) held=false; }
        public void OnPointerEnter(PointerEventData e) { inside=true; }
        public void OnPointerExit(PointerEventData e) { inside=false; }
        public void OnSubmit(BaseEventData e) { if(button.IsInteractable()) pulseUntil=Time.unscaledTime+.08f; }
        private void LateUpdate()
        {
            bool pressed=button.IsInteractable() && (held && inside || Time.unscaledTime<pulseUntil);
            amount=pressed ? 1 : Mathf.MoveTowards(amount,0,Time.unscaledDeltaTime*releaseSpeed);
            transform.localScale=restingScale*Mathf.Lerp(1,pressedScale,amount);
        }
        private void OnApplicationFocus(bool focus) { if(!focus) held=false; }
        private void OnDisable() { held=inside=false; amount=pulseUntil=0; transform.localScale=restingScale; }
    }
}
