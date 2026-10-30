#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;
namespace UDT3.EditorTools
{
    public static class Npc13Stage0Audit
    {
        internal static RoutineDialogueDefinition[] Definitions()=>new[]{"RoutineSituationTests","Npc13SituationTests"}
            .SelectMany(folder=>Resources.LoadAll<TextAsset>(folder)).Select(a=>RoutineDialogueDefinition.FromJson(a.text)).OrderBy(d=>d.SceneId,StringComparer.Ordinal).ToArray();
        internal static string[] Npcs()=>Definitions().Select(d=>d.NpcId).Distinct().OrderBy(n=>n,StringComparer.Ordinal).ToArray();
        internal static RoutineDialogueDefinition[] ForNpc(string npc,bool micro)=>Definitions().Where(d=>d.NpcId==npc&&d.ChoiceFree==micro).ToArray();
        internal static RunState NewFixture(string npc,bool micro=false)
        {
            var first=Resources.LoadAll<TextAsset>("RoutineDialogues").Select(a=>RoutineDialogueDefinition.FromJson(a.text)).Single(d=>d.NpcId==npc);
            var cards=AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
            var dates=AssetDatabase.LoadAssetAtPath<LifeCalendarDefinition>("Assets/_UDT3/Data/System/LifeCalendar.asset");
            var costs=AssetDatabase.LoadAssetAtPath<LifeResourceDefinition>("Assets/_UDT3/Data/System/LifeResources_Prototype.asset");
            var player=PlayerState.CreateLifeInitialState(60);player.SetPlayerName("테스트");
            var life=new HalfMonthXpProgression(dates.CreateCalendar(),player,cards.IsKnownActivity,
                id=>{var c=cards.FindCard(id);return c==null?null:new ActivityGrowthInput(id,c.PrimaryStatId.Value,c.PrimaryXp);},
                StatXpOverflowPolicy.RequireDecision,costs.CreatePolicy(),id=>costs.Resolve(cards,id));
            SetPlan(life,first.ActivityId);
            var state=RunState.CreateDebugInitialState("EV_CORE_C01","N_C01_OPEN_00",player);state.SetLifeProgress(life.CaptureState(),0,false);
            Check(RoutineDialogueSession.TryBegin(first,state,0,0,first.ActivityId,true,true,true,out var session,out string reason),reason);
            RoutineSituationAudit.Finish(session,0);state.RoutineDialogue.ClearCompletedActive();
            if(micro){Check(life.TryApplySlot(life.Plan,1,out _,out _),"Second receipt failed.");state.SetLifeProgress(life.CaptureState(),0,false);}
            else NextPlan(state,first.ActivityId);
            return state;
        }
        private static void SetPlan(HalfMonthXpProgression life,string activity)
        {
            string[] ids={activity,activity,"ACT_REST_HOME",activity};
            for(int i=0;i<4;i++)Check(life.Plan.TrySetSlot(i,ids[i],out _),"Plan slot failed.");
            Check(life.TryConfirmPlan(out _)&&life.TryApplySlot(life.Plan,0,out _,out _),"Plan receipt failed.");
        }
        internal static void NextPlan(RunState state,string activity)
        {
            state.RoutineDialogue.ClearCompletedActive();var life=RoutineSituationAudit.RestoreLife(state);
            while(!life.Settlement.IsComplete)Check(life.TryApplySlot(life.Plan,life.Settlement.NextSlotIndex,out _,out _),"Remaining receipt failed.");
            Check(life.TryStartNextPlan(life.Plan,out _),"Next plan failed.");SetPlan(life,activity);
            state.SetLifeProgress(life.CaptureState(),life.HalfMonthOffset,false);
        }
        internal static RoutineDialogueSession Begin(RunState state,RoutineDialogueDefinition d)
        {
            Check(RoutineDialogueSession.TryBeginWithSituation(d,state,state.HalfMonthIndex,d.RequiredVisitOrdinal-1,d.ActivityId,true,true,true,
                new RoutineDialogueSituation(d.SceneId,d.ContentVersion,d.SituationText),out var session,out string reason),d.SceneId+": "+reason);return session;
        }
        private static string Unrelated(RunState s)=>JsonUtility.ToJson(s.PlayerState)+JsonUtility.ToJson(s.MemoryState)+JsonUtility.ToJson(s.RelationStates)+JsonUtility.ToJson(s.EventStates)+JsonUtility.ToJson(s.LifeProgress);
        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated();int routes=0,resumes=0;
            string root=Argument("-npc13Evidence");Check(Path.IsPathRooted(root),"Evidence root required.");Directory.CreateDirectory(root);
            string original=RoutineDialogueAudit.Fingerprint(RunStateFileStore.GetDebugSavePath());
            try
            {
                var all=Definitions();Check(all.Length==73&&Npcs().Length==13&&all.Count(d=>d.ChoiceFree)==21,"Catalog scope differs.");
                Check(RunState.CurrentSaveVersion == 17,"Unexpected Save version.");
                foreach(var d in all)
                {
                    d.Validate();Check(d.RequiredStage==0&&d.Repeatable&&d.CompletionGlobalTagId=="","Stage0 scope/effect differs.");
                    for(int branch=0;branch<(d.ChoiceFree?1:3);branch++)
                    {
                        var state=NewFixture(d.NpcId,d.ChoiceFree);string before=Unrelated(state);var s=Begin(state,d);
                        string path=Path.Combine(root,d.SceneId+"-"+branch+".json");int guard=200;
                        while(--guard>0)
                        {
                            string cursor=JsonUtility.ToJson(s.Progress);string text=s.CurrentText;
                            Check(RunStateFileStore.TrySave(state,path,out _)&&RunStateFileStore.TryLoad(path,out state,out _),"Disk round trip failed.");
                            Check(RoutineDialogueSession.TryRestore(d,state,state.HalfMonthIndex,d.RequiredVisitOrdinal-1,d.ActivityId,true,out s,out string reason),reason);
                            Check(cursor==JsonUtility.ToJson(s.Progress)&&text==s.CurrentText,"Cursor/text changed on reload.");resumes++;
                            if(s.CanComplete)break;
                            Check(!s.TryComplete(s.Progress.NodeId,s.Progress.LineIndex,true,out _,out _),"Early completion accepted.");
                            if(s.CurrentNode.Kind=="Choice")
                            {string node=s.Progress.NodeId;Check(s.TryChoose(node,s.Choices[branch].ChoiceId,out reason),reason);Check(!s.TryChoose(node,"STALE",out _),"Stale choice accepted.");}
                            else RoutineDialogueAudit.Advance(s);
                        }
                        Check(guard>0&&s.TryComplete(s.Progress.NodeId,s.Progress.LineIndex,true,out bool fresh,out _)&&fresh,"Completion failed.");
                        string done=JsonUtility.ToJson(state);
                        Check(s.TryComplete(s.Progress.NodeId,s.Progress.LineIndex,true,out bool again,out _)&&!again&&done==JsonUtility.ToJson(state),"Duplicate completion changed state.");
                        Check(before==Unrelated(state)&&state.RoutineDialogue.Completed.Count==2,"Unexpected effect or history.");
                        Check(d.ChoiceFree==string.IsNullOrEmpty(s.Progress.ChoiceId),"Micro fake choice / missing regular choice.");
                        Check(RunStateFileStore.TrySave(state,path,out _)&&RunStateFileStore.TryLoad(path,out state,out _),"Completed reload failed.");
                        Check(RoutineDialogueSession.TryRestore(d,state,state.HalfMonthIndex,d.RequiredVisitOrdinal-1,d.ActivityId,true,out s,out _)&&s.IsComplete,"Completion resume failed.");resumes++;
                        state.RoutineDialogue.ClearCompletedActive();
                        Check(!RoutineDialogueSession.TryBeginWithSituation(d,state,state.HalfMonthIndex,d.RequiredVisitOrdinal-1,d.ActivityId,true,true,true,new RoutineDialogueSituation(d.SceneId,d.ContentVersion,d.SituationText),out _,out _),"Same occurrence replayed.");
                        NextPlan(state,d.ActivityId);
                        if(d.ChoiceFree)
                        {
                            var regular=ForNpc(d.NpcId,false)[0];RoutineSituationAudit.Finish(Begin(state,regular),0);state.RoutineDialogue.ClearCompletedActive();
                            var life=RoutineSituationAudit.RestoreLife(state);Check(life.TryApplySlot(life.Plan,1,out _,out _),"Repeat Micro receipt failed.");state.SetLifeProgress(life.CaptureState(),life.HalfMonthOffset,false);
                        }
                        RoutineSituationAudit.Finish(Begin(state,d),(branch+1)%3);
                        Check(RunStateFileStore.TrySave(state,path,out _)&&RunStateFileStore.TryLoad(path,out state,out _)&&state.RoutineDialogue.Completed.Count==(d.ChoiceFree?4:3),"Repeated history lost.");
                        routes++;
                    }
                    Eligibility(d);
                }
                Check(original==RoutineDialogueAudit.Fingerprint(RunStateFileStore.GetDebugSavePath()),"Default save changed.");
                string report="NPC13 STAGE0 AUDIT PASS | NPCs:13 | Scenes:73 | Routes:"+routes+" | DiskResumes:"+resumes+" | RepeatHistory:PASS | Eligibility:PASS | Effects:UNCHANGED | SaveVersion:17";
                File.WriteAllText(Path.Combine(root,"foundation-summary.txt"),report);Debug.Log("[UDT3] "+report);
            }
            catch(Exception e){Debug.LogError("[UDT3] NPC13 STAGE0 AUDIT FAIL | "+e);throw;}
        }
        private static void Eligibility(RoutineDialogueDefinition d)
        {
            var s=NewFixture(d.NpcId,d.ChoiceFree);int slot=d.RequiredVisitOrdinal-1;string before=JsonUtility.ToJson(s);
            var context=new RoutineDialogueSituation(d.SceneId,d.ContentVersion,d.SituationText);
            Check(!RoutineDialogueSession.TryBegin(d,s,s.HalfMonthIndex,slot,d.ActivityId,true,true,true,out _,out _),"Missing situation allowed.");
            Check(!RoutineDialogueSession.TryBeginWithSituation(d,s,s.HalfMonthIndex,slot,d.ActivityId,false,true,true,context,out _,out _),"Absent NPC allowed.");
            Check(!RoutineDialogueSession.TryBeginWithSituation(d,s,s.HalfMonthIndex,slot,d.ActivityId,true,false,true,context,out _,out _),"Urgent NPC allowed.");
            Check(!RoutineDialogueSession.TryBeginWithSituation(d,s,s.HalfMonthIndex,slot,d.ActivityId,true,true,false,context,out _,out _),"Wrong context allowed.");
            Check(!RoutineDialogueSession.TryBeginWithSituation(d,s,s.HalfMonthIndex,slot,d.ActivityId,true,true,true,new RoutineDialogueSituation(d.SceneId,d.ContentVersion,"INVALID"),out _,out _),"Wrong snapshot allowed.");
            Check(before==JsonUtility.ToJson(s),"Rejected start mutated state.");
            s.RelationStates.GetOrCreate(d.NpcId).SetStageForDebug(1);
            Check(!RoutineDialogueSession.TryBeginWithSituation(d,s,s.HalfMonthIndex,slot,d.ActivityId,true,true,true,context,out _,out _),"Wrong Stage allowed.");
        }
        private static string Argument(string name){var args=Environment.GetCommandLineArgs();for(int i=0;i+1<args.Length;i++)if(args[i]==name)return args[i+1];return "";}
        private static void Check(bool value,string reason)=>RoutineDialogueAudit.Check(value,reason);
    }
}
#endif
