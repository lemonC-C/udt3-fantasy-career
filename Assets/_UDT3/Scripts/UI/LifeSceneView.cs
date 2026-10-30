using System;
using System.IO;
using UnityEngine;
namespace UDT3.UI
{
    public sealed class LifeSceneView : MonoBehaviour
    {
        public UDT3.DebugTools.HalfMonthPlanPlayTest stateTemplate;
        public SceneUiRenderer lifeUi,coreUi;
        public InGameSceneHost sceneHost;
        private FlowSceneController flow; private FlowSession session;
        private UDT3.DebugTools.HalfMonthPlanPlayTest lifeTemplate => stateTemplate;
        private UDT3.DebugTools.HalfMonthPlanPlayTest activeLife;
        private static string SavePath => FlowSceneController.SavePath;
        public UDT3.DebugTools.HalfMonthPlanPlayTest ActiveLife => activeLife;
        public void Initialize(FlowSceneController owner) { flow=owner; session=FlowSession.Get(); OpenLife(); }
        private void ShowTitle() => flow.ShowTitle();
        public void Bind(FlowSceneController f) { f.lifeTemplate=stateTemplate; stateTemplate.sceneUi=lifeUi; }
        private void OpenLife()
        {
            try
            {
                lifeTemplate.ConfigureFlowStorage();
                if(session.startFresh)
                {
                    if(!lifeTemplate.ConfigureInitialIdentity(session.playerName,session.month,session.day)) throw new InvalidOperationException("캐릭터 정보 적용 실패");
                    string stamp=DateTime.UtcNow.Ticks.ToString();
                    foreach(string suffix in new[]{"",".bak",".tmp"}) if(File.Exists(SavePath+suffix)) File.Move(SavePath+suffix,SavePath+"."+stamp+suffix+".previous");
                }
                activeLife=Instantiate(lifeTemplate,lifeTemplate.transform.parent); activeLife.name="Live Session · 생활과 C01~C18";
                activeLife.ConfigureFlowOnboarding();
                if(session.startFresh)activeLife.ConfigureCompletedPrologueMemory(session.completedPrologueMemory);
                activeLife.gameObject.SetActive(true);
                if(activeLife.IsSaveBlocked)throw new InvalidOperationException("첫 생활 저장에 실패했습니다.");
                session.startFresh=false;session.completedPrologueMemory=null;
                var combatFlow=gameObject.GetComponent<DemoCombatFlow>()??gameObject.AddComponent<DemoCombatFlow>();
                combatFlow.Initialize(flow,activeLife);
                if(activeLife.DidCapturePrologueMemory){activeLife.ConfigurePostPrologueReveal();activeLife.enabled=false;MemoryAcquisitionNotice.Show(this,activeLife,()=>{if(activeLife!=null)activeLife.enabled=true;});}
                if(activeLife.IsSaveBlocked) throw new InvalidOperationException("생활 저장을 복원하지 못했습니다. Console을 확인하세요.");
            }
            catch(Exception e) { session.feedback=e.Message; Debug.LogError("[UDT3 Flow] "+e.Message); ShowTitle(); }
        }
        public void ReturnToTitle() { if(activeLife!=null&&!activeLife.SaveLifeProgress("FLOW_RETURN_TITLE")) return; ShowTitle(); }
    }
}
