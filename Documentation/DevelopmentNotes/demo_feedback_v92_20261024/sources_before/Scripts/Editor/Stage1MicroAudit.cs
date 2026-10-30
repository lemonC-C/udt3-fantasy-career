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
    public static class Stage1MicroAudit
    {
        private static int resumes;
        internal static RoutineDialogueDefinition Load(int index) => RoutineDialogueDefinition.FromJson(
            Resources.Load<TextAsset>("Stage1MicroTests/GaiusMicro0"+"346"[index]).text);
        internal static RunState NewFixture(int stage=1)
        {
            // Explicit test history, never a production relationship promotion.
            var state=Stage1RoutineAudit.NewFixture();
            Stage1RoutineAudit.Finish(Stage1RoutineAudit.Begin(state,Stage1RoutineAudit.Load(0)),0);
            state.RoutineDialogue.ClearCompletedActive();
            var life=Stage1RoutineAudit.RestoreLife(state);
            Check(life.TryApplySlot(life.Plan,1,out _,out _),"Second visit fixture failed.");
            state.SetLifeProgress(life.CaptureState(),life.HalfMonthOffset,false);
            Check(state.RelationStates.GetOrCreate(RoutineDialogueAudit.NpcId).SetStageForDebug(stage),"Explicit fixture stage failed.");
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
            RoutineDialogueAudit.RequireIsolated();resumes=0;
            string root=Path.Combine(Application.temporaryCachePath,"Stage1MicroAudit",Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
            string before=RoutineDialogueAudit.Fingerprint(RunStateFileStore.GetDebugSavePath());
            try
            {
                for(int scene=0;scene<3;scene++)
                {
                    var d=Load(scene);
                    for(int stage=1;stage<=3;stage++)Route(d,stage,root);
                    Eligibility(d);
                }
                // The two previously connected base takes explicitly allow Stage0 and above.
                for(int scene=0;scene<2;scene++)
                {
                    var d=RoutineMicroAudit.Load(scene);
                    for(int stage=0;stage<=3;stage++)Route(d,stage,root);
                }
                var exact=Stage1RoutineAudit.Load(0);
                Check(exact.SupportsStage(1)&&!exact.SupportsStage(0)&&!exact.SupportsStage(2)&&!exact.SupportsStage(3),
                    "Existing exact-stage routine broadened without authoring.");
                Check(before==RoutineDialogueAudit.Fingerprint(RunStateFileStore.GetDebugSavePath()),"Default save changed.");
                Debug.Log("[UDT3] STAGE1 MICRO AUDIT PASS | NewScenes:3 | NewSourceLines:22 | BaseTakesReused:2 | StageRoutes:17 | DiskResumes:"+resumes+
                    " | MinimumStage:PASS | ExactStageRegression:PASS | ExplicitSituation:REQUIRED | VisitOrdinal:2_ONLY | RepeatGuard:PASS | ExtraEffects:NONE | SaveVersion:"+RunState.CurrentSaveVersion);
            }
            catch(Exception e){Debug.LogError("[UDT3] STAGE1 MICRO AUDIT FAIL | "+e.Message);throw;}
        }
        private static void Route(RoutineDialogueDefinition d,int stage,string root)
        {
            var state=NewFixture(stage);var session=Begin(state,d);
            string effects=Effects(state),path=Path.Combine(root,d.SceneId+"-"+stage+".json");
            int count=d.Nodes[0].Lines.Count;
            var cards=AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
            var calendar=AssetDatabase.LoadAssetAtPath<LifeCalendarDefinition>("Assets/_UDT3/Data/System/LifeCalendar.asset").CreateCalendar();
            Check(RoutineVisitFacts.TryCapture(state,calendar,cards,d.ActivityId,1,out var facts,out _)&&
                facts.MatchesStoredPrerequisites(d,out _),"Stored-fact filter disagrees with allowed stage.");
            Check(!d.SupportsStage(-1)&&!d.SupportsStage(4),"Out-of-domain relationship stage accepted.");
            Check(!session.TryComplete(session.Progress.NodeId,0,true,out _,out _),"Early completion accepted.");
            Check(!session.TryChoose(session.Progress.NodeId,"UNAUTHORED_CHOICE",out _),"Micro invented a choice.");
            for(int line=0;line<count;line++)
            {
                string cursor=JsonUtility.ToJson(session.Progress);
                Check(session.Progress.LineIndex==line&&session.CurrentText==d.Nodes[0].Lines[line].Text,"Source/cursor mismatch.");
                Check(RunStateFileStore.TrySave(state,path,out _)&&RunStateFileStore.TryLoad(path,out state,out _),"Micro disk round trip failed.");
                Check(RoutineDialogueSession.TryRestore(d,state,state.HalfMonthIndex,1,d.ActivityId,true,out session,out string why),why);
                Check(cursor==JsonUtility.ToJson(session.Progress),"Micro resume changed saved context or cursor.");resumes++;
                if(line<count-1)RoutineDialogueAudit.Advance(session);
            }
            Check(state.RoutineDialogue.Completed.Count==2&&session.CanComplete,"Completed too early.");
            Check(session.TryComplete(session.Progress.NodeId,count-1,true,out bool fresh,out _)&&fresh,"Micro completion failed.");
            string completed=JsonUtility.ToJson(state);
            Check(session.TryComplete(session.Progress.NodeId,count-1,true,out fresh,out _)&&!fresh&&completed==JsonUtility.ToJson(state),"Duplicate completion changed state.");
            Check(effects==Effects(state)&&state.RoutineDialogue.Completed[2].ChoiceId=="","Dialogue added rewards or choice.");
            Check(RunStateFileStore.TrySave(state,path,out _)&&RunStateFileStore.TryLoad(path,out state,out _)&&
                RoutineDialogueSession.TryRestore(d,state,state.HalfMonthIndex,1,d.ActivityId,true,out session,out _)&&session.IsComplete,"Complete resume failed.");resumes++;
            state.RoutineDialogue.ClearCompletedActive();
            Check(!RoutineDialogueSession.TryBeginWithSituation(d,state,state.HalfMonthIndex,1,d.ActivityId,true,true,true,
                Context(d),out _,out _),"Same activity replayed.");
            Check(RoutineDialogueSession.IsImmediateRepeatBlocked(d,state,2,1),"Immediate repeat guard failed.");
        }
        private static void Eligibility(RoutineDialogueDefinition d)
        {
            var state=NewFixture(0);string snapshot=JsonUtility.ToJson(state);
            Check(!RoutineDialogueSession.TryBeginWithSituation(d,state,1,1,d.ActivityId,true,true,true,Context(d),out _,out string reason)&&
                reason=="STAGE_NOT_SUPPORTED"&&snapshot==JsonUtility.ToJson(state),"Stage0 accepted or mutated state.");
            state=NewFixture();snapshot=JsonUtility.ToJson(state);
            Check(!RoutineDialogueSession.TryBegin(d,state,1,1,d.ActivityId,true,true,true,out _,out _),"Missing physical situation accepted.");
            Check(!RoutineDialogueSession.TryBeginWithSituation(d,state,1,1,d.ActivityId,true,true,true,
                new RoutineDialogueSituation(d.SceneId,d.ContentVersion,"Unconfirmed"),out _,out _),"Wrong world situation accepted.");
            Check(!RoutineDialogueSession.TryBeginWithSituation(d,state,1,1,d.ActivityId,false,true,true,Context(d),out _,out _)&&
                !RoutineDialogueSession.TryBeginWithSituation(d,state,1,1,d.ActivityId,true,false,true,Context(d),out _,out _),"Absent/urgent NPC accepted.");
            Check(snapshot==JsonUtility.ToJson(state),"Rejected eligibility changed state.");
            var first=Stage1RoutineAudit.NewFixture();
            Check(!RoutineDialogueSession.TryBeginWithSituation(d,first,1,0,d.ActivityId,true,true,true,Context(d),out _,out _),"Micro ran on first visit.");
            var life=Stage1RoutineAudit.RestoreLife(state);
            Check(life.TryApplySlot(life.Plan,2,out _,out _)&&life.TryApplySlot(life.Plan,3,out _,out _),"Third visit fixture failed.");
            state.SetLifeProgress(life.CaptureState(),1,false);
            Check(!RoutineDialogueSession.TryBeginWithSituation(d,state,1,3,d.ActivityId,true,true,true,Context(d),out _,out _),"Micro ran on third visit.");
            state=NewFixture(2);Begin(state,d);
            state.RelationStates.GetOrCreate(d.NpcId).SetStageForDebug(0);
            Check(!RoutineDialogueSession.TryRestore(d,state,1,1,d.ActivityId,true,out _,out _),"Restore ignored minimum stage.");
            state.RelationStates.GetOrCreate(d.NpcId).SetStageForDebug(3);
            Check(RoutineDialogueSession.TryRestore(d,state,1,1,d.ActivityId,true,out _,out _),"Restore rejected approved higher stage.");
            JsonUtility.FromJsonOverwrite("{\"situation\":{\"confirmedText\":\"wrong\"}}",state.RoutineDialogue.Active);
            Check(!RoutineDialogueSession.TryRestore(d,state,1,1,d.ActivityId,true,out _,out _),"Restore ignored context corruption.");
        }
        private static RoutineDialogueSituation Context(RoutineDialogueDefinition d)=>new RoutineDialogueSituation(d.SceneId,d.ContentVersion,d.SituationText);
        private static string Effects(RunState s)=>JsonUtility.ToJson(s.PlayerState)+JsonUtility.ToJson(s.MemoryState)+
            JsonUtility.ToJson(s.RelationStates)+JsonUtility.ToJson(s.EventStates)+JsonUtility.ToJson(s.LifeProgress);
        private static void Check(bool value,string reason)=>RoutineDialogueAudit.Check(value,reason);
    }
}
#endif
