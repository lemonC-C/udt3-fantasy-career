using UnityEngine;
namespace UDT3.UI {
    [DisallowMultipleComponent]
    public sealed class SceneFlowGroup : MonoBehaviour {
        [InspectorName("이 묶음의 역할")] [TextArea(2,5)] public string purpose;
    }
}
