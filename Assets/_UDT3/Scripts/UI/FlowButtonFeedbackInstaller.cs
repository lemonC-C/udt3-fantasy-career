using UnityEngine;
using UnityEngine.UI;
namespace UDT3.UI
{
    public sealed class FlowButtonFeedbackInstaller : MonoBehaviour
    {
        private void Awake() { UiAccentPalette.Apply(transform); foreach(var button in GetComponentsInChildren<Button>(true)) if(button.GetComponent<FlowButtonPressFeedback>()==null) button.gameObject.AddComponent<FlowButtonPressFeedback>(); }
    }
}
