using UnityEngine;
namespace UDT3.UI
{
    public sealed class LifeNpcPresentation : MonoBehaviour
    {
        public NpcMediaCatalog media;
        [Tooltip("비우면 실제 방문/사건에 따라 선택합니다.")] public string previewNpcId="";
        private void OnValidate()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.delayCall+=()=> { if(this==null || !gameObject.scene.IsValid() || !gameObject.scene.isLoaded)return; var flow=GetComponentInParent<FlowSceneController>(); if(flow!=null)Apply(flow); };
#endif
        }
        public void Apply(FlowSceneController flow) { flow.npcMedia=media; flow.previewNpcId=previewNpcId; }
        private CorePresentationView lastCoreView;
        private string lastCoreNpc="";
        public string CurrentNpc(UDT3.DebugTools.HalfMonthPlanPlayTest activeLife)
        {
            if(activeLife!=null && activeLife.CoreHost!=null && activeLife.CoreHost.IsCoreActive)return "";
            if(!string.IsNullOrEmpty(previewNpcId))return previewNpcId;
            return activeLife!=null ? activeLife.CurrentPresentationNpcId : "";
        }
    }
}