using UnityEngine;
namespace UDT3.UI
{
    public sealed class FlowTransitionSettings : MonoBehaviour
    {
        [Header("화면 전환 시간")]
        [Min(0)] public float fadeOut=0;
        [Min(0)] public float fadeIn=0;
        [Header("다음 화면의 음악")]
        [Min(0)] public float musicDelay=1;
        [Min(0)] public float musicFadeIn=1;
        private void OnValidate()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.delayCall+=()=> { if(this==null || !gameObject.scene.IsValid() || !gameObject.scene.isLoaded)return; var flow=GetComponentInParent<FlowSceneController>(); if(flow!=null)Apply(flow); };
#endif
        }
        public void Apply(FlowSceneController flow) { flow.screenFadeOut=fadeOut; flow.screenFadeIn=fadeIn; flow.bgmStartDelay=musicDelay; flow.bgmFadeIn=musicFadeIn; }
    }
}
