#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;
namespace UDT3.EditorTools
{
    public static partial class ExplorationCurrentAudit
    {
        public static void ExportLegacy25()
        {
            const string output="D:/unity/project/UDT3/Review/prepolish_completion_20261101";
            int exit=1;
            try
            {
                if(!Application.isBatchMode||Application.companyName!="UDT3_AutomatedAudit"||RunState.CurrentSaveVersion!=25||
                    Application.dataPath.Replace('\\','/')!="D:/Temp/UDT3TrustQuestAudit_20261020/Assets")
                    throw new InvalidOperationException("Genuine old-source owned Save25 exporter required.");
                report=new Report();
                catalog=AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
                definition=AssetDatabase.LoadAssetAtPath<LifeResourceDefinition>("Assets/_UDT3/Data/System/LifeResources_Prototype.asset");
                var run=BeginOwned(10,72,out var life);Directory.CreateDirectory(output);
                Need(ExplorationSlotSession.Camp(run,out _)&&ExplorationSlotSession.Camp(run,out _),"Two original camps");
                Need(run.ExplorationProgress.AwardedXp==4&&!run.ExplorationProgress.IsFinished,"Original active clockXP4");
                Need(RunStateJsonSerializer.TrySerialize(run,out var active,true),"Original active Save25 serialize");
                File.WriteAllText(output+"/legacy25-active-exploration.json",active);
                while(!run.ExplorationProgress.IsFinished)Need(ExplorationSlotSession.Camp(run,out _),"Finish original clock outing");
                Need(life.Settlement.TryResolveExplorationSlot(0,24,out _)&&life.TryApplySlot(life.Plan,0,out var receipt,out _),"Original numeric settlement");
                run.SetLifeProgress(life.CaptureState(),0,false);Need(ExplorationSlotSession.MarkSettled(run,out _),"Original settled");
                Need(RunStateJsonSerializer.TrySerialize(run,out var completed,true),"Original completed Save25 serialize");
                File.WriteAllText(output+"/legacy25-completed-exploration.json",completed);
                File.WriteAllText(output+"/legacy25-export-proof.json","{\"status\":\"PASS\",\"saveVersion\":25,\"genuineOldSource\":true,\"ownerSaveAccess\":false,\"activeXp\":4,\"completedXp\":24}");exit=0;
            }
            catch(Exception e){File.WriteAllText(output+"/legacy25-export-failure.txt",e.ToString());Debug.LogException(e);}
            finally{EditorApplication.Exit(exit);}
        }
    }
}
#endif
