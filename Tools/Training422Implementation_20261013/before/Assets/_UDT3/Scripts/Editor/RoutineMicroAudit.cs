#if UNITY_EDITOR
using System;
using System.IO;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;
namespace UDT3.EditorTools
{
    public static class RoutineMicroAudit
    {
        internal static RoutineDialogueDefinition Load(int i)=>RoutineDialogueDefinition.FromJson(Resources.Load<TextAsset>("RoutineSituationTests/GaiusMicro0"+(i+1)).text);
        internal static RunState NewFixture()
        {
            var state=RoutineSituationAudit.NewFixture();
            RoutineSituationAudit.Finish(RoutineSituationAudit.Begin(state,RoutineSituationAudit.Load(0)),0);
            state.RoutineDialogue.ClearCompletedActive();
            var life=RoutineSituationAudit.RestoreLife(state);
            Check(life.TryApplySlot(life.Plan,1,out _,out _),"Second visit fixture failed.");
            state.SetLifeProgress(life.CaptureState(),life.HalfMonthOffset,false);
            return state;
        }
        internal static RoutineDialogueSession Begin(RunState state,RoutineDialogueDefinition d)
        {
            Check(RoutineDialogueSession.TryBeginWithSituation(d,state,state.HalfMonthIndex,1,d.ActivityId,true,true,true,
                new RoutineDialogueSituation(d.SceneId,d.ContentVersion,d.SituationText),out var s,out string reason),reason);
            return s;
        }
        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated();int resumes=0;
            string root=Path.Combine(Application.temporaryCachePath,"RoutineMicroAudit",Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);
            try
            {
                for(int i=0;i<2;i++)
                {
                    var d=Load(i);var state=NewFixture();var s=Begin(state,d);
                    string effects=Effects(state),path=Path.Combine(root,i+".json");
                    Check(!s.TryComplete(s.Progress.NodeId,0,true,out _,out _),"Early Micro completion accepted.");
                    Check(!s.TryChoose(s.Progress.NodeId,"UNAUTHORED_CHOICE",out _),"Invented Micro choice accepted.");
                    for(int line=0;line<7;line++)
                    {
                        Check(s.Progress.LineIndex==line&&s.CurrentLine.Text==d.Nodes[0].Lines[line].Text,"Micro source/cursor mismatch.");
                        Check(RunStateFileStore.TrySave(state,path,out _)&&RunStateFileStore.TryLoad(path,out state,out _),"Micro disk save/load failed.");
                        Check(RoutineDialogueSession.TryRestore(d,state,1,1,d.ActivityId,true,out s,out string reason),reason);resumes++;
                        if(line<6)RoutineDialogueAudit.Advance(s);
                    }
                    Check(s.CanComplete&&state.RoutineDialogue.Completed.Count==2,"Last Micro line completed early.");
                    Check(s.TryComplete(s.Progress.NodeId,6,true,out bool fresh,out _)&&fresh,"Choice-free completion failed.");
                    string complete=JsonUtility.ToJson(state);
                    Check(s.TryComplete(s.Progress.NodeId,6,true,out fresh,out _)&&!fresh&&complete==JsonUtility.ToJson(state),"Micro completion duplicated.");
                    Check(state.RoutineDialogue.Completed.Count==3&&state.RoutineDialogue.Completed[2].ChoiceId==""&&effects==Effects(state),"Micro fabricated choice or rewards.");
                    Check(RunStateFileStore.TrySave(state,path,out _)&&RunStateFileStore.TryLoad(path,out state,out _)&&
                        RoutineDialogueSession.TryRestore(d,state,1,1,d.ActivityId,true,out s,out _)&&s.IsComplete,"Completed Micro resume failed.");resumes++;
                    state.RoutineDialogue.ClearCompletedActive();
                    Check(!RoutineDialogueSession.TryBeginWithSituation(d,state,1,1,d.ActivityId,true,true,true,
                        new RoutineDialogueSituation(d.SceneId,d.ContentVersion,d.SituationText),out _,out _),"Same receipt replayed Micro.");
                    Check(RoutineDialogueSession.IsImmediateRepeatBlocked(d,state,2,1),"Immediate-repeat content guard failed.");
                    var life=RoutineSituationAudit.RestoreLife(state);
                    Check(life.TryApplySlot(life.Plan,2,out _,out _)&&life.TryApplySlot(life.Plan,3,out _,out _),"Third visit fixture failed.");
                    state.SetLifeProgress(life.CaptureState(),1,false);
                    Check(!RoutineDialogueSession.TryBeginWithSituation(d,state,1,3,d.ActivityId,true,true,true,
                        new RoutineDialogueSituation(d.SceneId,d.ContentVersion,d.SituationText),out _,out _),"Micro played on third visit.");
                    RoutineSituationAudit.NextVisit(state);
                    RoutineSituationAudit.Finish(RoutineSituationAudit.Begin(state,RoutineSituationAudit.Load(1)),0);
                    state.RoutineDialogue.ClearCompletedActive();life=RoutineSituationAudit.RestoreLife(state);
                    Check(life.TryApplySlot(life.Plan,1,out _,out _),"Later second visit failed.");
                    state.SetLifeProgress(life.CaptureState(),life.HalfMonthOffset,false);
                    RoutineSituationAudit.Finish(Begin(state,d),0);
                    Check(state.RoutineDialogue.Completed.Count==5&&RunStateFileStore.TrySave(state,path,out _)&&
                        RunStateFileStore.TryLoad(path,out state,out _)&&state.RoutineDialogue.Completed.Count==5,"Later Micro occurrence lost history.");resumes++;
                    var first=RoutineSituationAudit.NewFixture();
                    Check(!RoutineDialogueSession.TryBeginWithSituation(d,first,1,0,d.ActivityId,true,true,true,
                        new RoutineDialogueSituation(d.SceneId,d.ContentVersion,d.SituationText),out _,out _),"Micro played on first visit.");
                    var missing=NewFixture();Check(!RoutineDialogueSession.TryBegin(d,missing,1,1,d.ActivityId,true,true,true,out _,out _),"Micro invented weather.");
                    // Old decision scenes still require the authored choice despite allowing choice-free repeats elsewhere.
                    var regular=RoutineSituationAudit.NewFixture();var normal=RoutineSituationAudit.Begin(regular,RoutineSituationAudit.Load(0));
                    var end=normal.Definition.Nodes[normal.Definition.Nodes.Count-1];
                    JsonUtility.FromJsonOverwrite("{\"nodeId\":\""+end.NodeId+"\",\"lineIndex\":"+(end.Lines.Count-1)+"}",normal.Progress);
                    Check(!normal.TryComplete(end.NodeId,end.Lines.Count-1,true,out _,out _)&&
                        !RoutineDialogueSession.TryRestore(normal.Definition,regular,1,0,normal.Definition.ActivityId,true,out _,out _),"Regular choice bypassed.");
                }
                var freshState=RoutineDialogueAudit.NewFixture();var firstDefinition=RoutineDialogueAudit.LoadDefinition();
                Check(RoutineDialogueSession.TryBegin(firstDefinition,freshState,0,0,firstDefinition.ActivityId,true,true,true,out var firstSession,out _),"Fresh first visit failed.");
                RoutineSituationAudit.Finish(firstSession,0);freshState.RoutineDialogue.ClearCompletedActive();
                var freshLife=RoutineSituationAudit.RestoreLife(freshState);
                Check(freshLife.TryApplySlot(freshLife.Plan,1,out _,out _),"First half-month second visit failed.");
                freshState.SetLifeProgress(freshLife.CaptureState(),0,false);
                RoutineSituationAudit.Finish(Begin(freshState,Load(0)),0);
                Check(freshState.RoutineDialogue.Completed.Count==2,"Fresh first conversation did not lead to second-visit Micro.");
                Debug.Log("[UDT3] ROUTINE MICRO AUDIT PASS | Scenes:2 | SourceLines:14 | DiskResumes:"+resumes+" | NoInventedChoice:PASS | VisitOrdinal:2_ONLY | ImmediateRepeat:REJECTED | DuplicateCompletion:REJECTED | ResourcesRelationsMemory:UNCHANGED | SaveVersion:16");
            }
            catch(Exception e){Debug.LogError("[UDT3] ROUTINE MICRO AUDIT FAIL | "+e.Message);throw;}
        }
        private static string Effects(RunState s)=>JsonUtility.ToJson(s.PlayerState)+JsonUtility.ToJson(s.MemoryState)+JsonUtility.ToJson(s.RelationStates)+JsonUtility.ToJson(s.EventStates)+JsonUtility.ToJson(s.LifeProgress);
        private static void Check(bool value,string reason)=>RoutineDialogueAudit.Check(value,reason);
    }
}
#endif
