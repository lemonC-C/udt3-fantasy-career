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
    public static class Stage1EntryAudit
    {
        private static int resumes;
        internal static RoutineDialogueDefinition Load(int index) => RoutineDialogueDefinition.FromJson(
            Resources.Load<TextAsset>("Stage1EntryTests/GaiusStage1Entry").text);
        internal static HalfMonthXpProgression RestoreLife(RunState state)
        {
            var cards = AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
            var dates = AssetDatabase.LoadAssetAtPath<LifeCalendarDefinition>("Assets/_UDT3/Data/System/LifeCalendar.asset");
            var costs = AssetDatabase.LoadAssetAtPath<LifeResourceDefinition>("Assets/_UDT3/Data/System/LifeResources_Prototype.asset");
            Check(HalfMonthXpProgression.TryRestore(dates.CreateCalendar(), state.PlayerState, cards.IsKnownActivity,
                id => { var c=cards.FindCard(id); return c==null?null:new ActivityGrowthInput(id,c.PrimaryStatId.Value,c.PrimaryXp); },
                StatXpOverflowPolicy.RequireDecision, state.LifeProgress, costs.CreatePolicy(), id=>costs.Resolve(cards,id),
                out var life,out string reason), reason);
            return life;
        }
        internal static RunState NewFixture()
        {
            var state=RoutineDialogueAudit.NewFixture();
            Check(RoutineDialogueSession.TryBegin(RoutineDialogueAudit.LoadDefinition(),state,0,0,RoutineDialogueAudit.VisitId,
                true,true,true,out var first,out string reason),reason);
            Finish(first,0);
            Check(state.RelationStates.GetOrCreate(RoutineDialogueAudit.NpcId).SetStageForDebug(1),"Stage1 test setup failed.");
            NextVisit(state);
            return state;
        }
        internal static void NextVisit(RunState state)
        {
            state.RoutineDialogue.ClearCompletedActive();
            var life=RestoreLife(state);
            while(!life.Settlement.IsComplete)Check(life.TryApplySlot(life.Plan,life.Settlement.NextSlotIndex,out _,out _),"Remaining receipt failed.");
            Check(life.TryStartNextPlan(life.Plan,out _),"Next half month failed.");
            string[] ids={RoutineDialogueAudit.VisitId,RoutineDialogueAudit.VisitId,"ACT_REST_HOME",RoutineDialogueAudit.VisitId};
            for(int i=0;i<4;i++)Check(life.Plan.TrySetSlot(i,ids[i],out _),"Next plan failed.");
            Check(life.TryConfirmPlan(out _) && life.TryApplySlot(life.Plan,0,out _,out _),"Next first visit failed.");
            state.SetLifeProgress(life.CaptureState(),life.HalfMonthOffset,false);
        }
        internal static RoutineDialogueSession Begin(RunState state,RoutineDialogueDefinition definition)
        {
            Check(RoutineDialogueSession.TryBeginWithSituation(definition,state,state.HalfMonthIndex,0,definition.ActivityId,
                true,true,true,new RoutineDialogueSituation(definition.SceneId,definition.ContentVersion,definition.SituationText),
                out var session,out string reason),reason);
            return session;
        }
        internal static void Finish(RoutineDialogueSession session,int branch)
        {
            int guard=100;
            while(!session.CanComplete && --guard>0)
            {
                if(session.CurrentNode.Kind=="Choice")Check(session.TryChoose(session.Progress.NodeId,session.Choices[branch].ChoiceId,out _),"Choose failed.");
                else RoutineDialogueAudit.Advance(session);
            }
            Check(guard>0 && session.TryComplete(session.Progress.NodeId,session.Progress.LineIndex,true,out bool fresh,out _) && fresh,"Completion failed.");
        }
        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated();resumes=0;
            string root=Path.Combine(Application.temporaryCachePath,"Stage1EntryAudit",Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
            string original=RoutineDialogueAudit.Fingerprint(RunStateFileStore.GetDebugSavePath());
            try
            {
                for(int scene=0;scene<1;scene++)for(int branch=0;branch<3;branch++)Route(scene,branch,root);
                Eligibility();Migration(root);
                Check(original==RoutineDialogueAudit.Fingerprint(RunStateFileStore.GetDebugSavePath()),"Default save changed.");
                Debug.Log("[UDT3] STAGE1 ENTRY AUDIT PASS | Scenes:1 | Branches:3 | DiskResumes:"+resumes+
                    " | OnceAcrossVisits:PASS | DuplicateCompletion:REJECTED | SituationSnapshot:PASS | Save9Migration:PASS | ResourcesRelationsMemory:UNCHANGED | SaveVersion:16");
            }
            catch(Exception e){Debug.LogError("[UDT3] STAGE1 ENTRY AUDIT FAIL | "+e.Message);throw;}
        }
        private static string Unrelated(RunState s)=>JsonUtility.ToJson(s.PlayerState)+JsonUtility.ToJson(s.MemoryState)+
            JsonUtility.ToJson(s.RelationStates)+JsonUtility.ToJson(s.EventStates)+JsonUtility.ToJson(s.LifeProgress);
        private static void Route(int scene,int branch,string root)
        {
            var d=Load(scene);d.Validate();var state=NewFixture();string before=Unrelated(state);
            var session=Begin(state,d);string path=Path.Combine(root,scene+"-"+branch+".json");int guard=100;
            while(--guard>0)
            {
                string cursor=JsonUtility.ToJson(session.Progress);
                Check(RunStateFileStore.TrySave(state,path,out _) && RunStateFileStore.TryLoad(path,out state,out _),"Stage1 disk round trip failed.");
                Check(RoutineDialogueSession.TryRestore(d,state,state.HalfMonthIndex,0,d.ActivityId,true,out session,out string reason),reason);
                Check(cursor==JsonUtility.ToJson(session.Progress),"Snapshot/cursor changed after disk resume.");resumes++;
                if(session.CanComplete)break;
                if(session.CurrentNode.Kind=="Choice")
                {
                    string old=session.Progress.NodeId;
                    Check(session.TryChoose(old,session.Choices[branch].ChoiceId,out reason),reason);
                    Check(!session.TryChoose(old,"STALE_TEST_INPUT",out _),"Stale choice accepted.");
                }
                else RoutineDialogueAudit.Advance(session);
            }
            Check(guard>0,"Loop in Stage1 graph.");
            Check(session.TryComplete(session.Progress.NodeId,session.Progress.LineIndex,true,out bool fresh,out _) && fresh,"End failed.");
            string completed=JsonUtility.ToJson(state);
            Check(session.TryComplete(session.Progress.NodeId,session.Progress.LineIndex,true,out fresh,out _) && !fresh && completed==JsonUtility.ToJson(state),"Duplicate end changed facts.");
            Check(state.RoutineDialogue.Completed.Count==2 && before==Unrelated(state),"Stage1 added extra effects.");
            Check(RunStateFileStore.TrySave(state,path,out _) && RunStateFileStore.TryLoad(path,out state,out _),"Completed save failed.");
            state.RoutineDialogue.ClearCompletedActive();
            Check(!RoutineDialogueSession.TryBeginWithSituation(d,state,state.HalfMonthIndex,0,d.ActivityId,true,true,true,
                new RoutineDialogueSituation(d.SceneId,d.ContentVersion,d.SituationText),out _,out _),"Same activity replayed.");
            NextVisit(state);
            string next=JsonUtility.ToJson(state);
            Check(!RoutineDialogueSession.TryBeginWithSituation(d,state,state.HalfMonthIndex,0,d.ActivityId,true,true,true,
                new RoutineDialogueSituation(d.SceneId,d.ContentVersion,d.SituationText),out _,out string blocked) && blocked=="SCENE_ALREADY_COMPLETED",
                "Completed Stage1 entry replayed on another visit.");
            Check(next==JsonUtility.ToJson(state),"Rejected entry replay changed state.");

        }
        private static void Eligibility()
        {
            var d=Load(0);var state=NewFixture();string before=JsonUtility.ToJson(state);
            foreach(int wrongStage in new[]{0,2,3})
            {
                state.RelationStates.GetOrCreate(d.NpcId).SetStageForDebug(wrongStage);
                string snapshot=JsonUtility.ToJson(state);
                Check(!RoutineDialogueSession.TryBeginWithSituation(d,state,1,0,d.ActivityId,true,true,true,
                    new RoutineDialogueSituation(d.SceneId,d.ContentVersion,d.SituationText),out _,out _),"Wrong relationship stage accepted.");
                Check(snapshot==JsonUtility.ToJson(state),"Rejected stage changed state.");
            }
            state.RelationStates.GetOrCreate(d.NpcId).SetStageForDebug(1);
            string originalName=state.PlayerState.PlayerName;
            JsonUtility.FromJsonOverwrite("{\"playerName\":\"\"}",state.PlayerState);
            string unnamed=JsonUtility.ToJson(state);
            Check(!RoutineDialogueSession.TryBeginWithSituation(d,state,1,0,d.ActivityId,true,true,true,
                new RoutineDialogueSituation(d.SceneId,d.ContentVersion,d.SituationText),out _,out _),"Entry invented a player name.");
            Check(unnamed==JsonUtility.ToJson(state),"Rejected unnamed entry changed state.");
            state.PlayerState.SetPlayerName(originalName);


            Check(!RoutineDialogueSession.TryBegin(d,state,1,0,d.ActivityId,true,true,true,out _,out _),"Missing explicit situation accepted.");
            Check(!RoutineDialogueSession.TryBeginWithSituation(d,state,1,0,d.ActivityId,true,true,true,
                new RoutineDialogueSituation(d.SceneId,d.ContentVersion,"wrong situation"),out _,out _),"Wrong situation accepted.");
            var context=new RoutineDialogueSituation(d.SceneId,d.ContentVersion,d.SituationText);
            Check(!RoutineDialogueSession.TryBeginWithSituation(d,state,1,0,d.ActivityId,false,true,true,context,out _,out _) &&
                !RoutineDialogueSession.TryBeginWithSituation(d,state,1,0,d.ActivityId,true,false,true,context,out _,out _),"Absent/urgent NPC accepted.");
            Check(before==JsonUtility.ToJson(state),"Rejected begin mutated state.");
            var noFirst=RoutineDialogueAudit.NewFixture();
            noFirst.RelationStates.GetOrCreate(d.NpcId).SetStageForDebug(1);
            Check(!RoutineDialogueSession.TryBeginWithSituation(d,noFirst,0,0,d.ActivityId,true,true,true,context,out _,out _),"Missing first conversation accepted.");
            var life=RestoreLife(state);Check(life.TryApplySlot(life.Plan,1,out _,out _),"Second visit fixture failed.");
            state.SetLifeProgress(life.CaptureState(),1,false);
            Check(!RoutineDialogueSession.TryBeginWithSituation(d,state,1,1,d.ActivityId,true,true,true,context,out _,out _),"Routine used Micro visit ordinal.");
            state=NewFixture();Begin(state,d);
            foreach(string patch in new[]{"{\"repeatable\":true}","{\"situation\":{\"explicitlySelectedForTest\":false}}","{\"situation\":{\"confirmedText\":\"wrong\"}}"})
            {
                var corrupt=JsonUtility.FromJson<RunState>(JsonUtility.ToJson(state));JsonUtility.FromJsonOverwrite(patch,corrupt.RoutineDialogue.Active);
                Check(!RoutineDialogueSession.TryRestore(d,corrupt,1,0,d.ActivityId,true,out _,out _),"Corrupt situation accepted.");
            }
        }
        private static void Migration(string root)
        {
            var state=RoutineDialogueAudit.NewFixture();var d=RoutineDialogueAudit.LoadDefinition();
            Check(RoutineDialogueSession.TryBegin(d,state,0,0,d.ActivityId,true,true,true,out var s,out _),"Legacy fixture begin failed.");
            for(int step=0;step<100;step++)
            {
                // Genuine Save9 has schema1 and no repeat/situation fields. Empty default fields are removed below.
                string json=LegacyPurchaseFixture.Strip(JsonUtility.ToJson(state)).Replace("\"saveVersion\":"+RunState.CurrentSaveVersion,"\"saveVersion\":9").Replace("\"schemaVersion\":2","\"schemaVersion\":1");
                json=System.Text.RegularExpressions.Regex.Replace(json,",\"repeatable\":false,\"situation\":(?:null|\\{[^{}]*\\})","");
                string path=Path.Combine(root,"legacy-"+step+".json");File.WriteAllText(path,json);string bytes=RoutineDialogueAudit.Fingerprint(path);
                Check(RunStateFileStore.TryLoad(path,out var migrated,out _) && migrated.SaveVersion==RunState.CurrentSaveVersion,"Save9 migration failed.");
                Check(bytes==RoutineDialogueAudit.Fingerprint(path) && Unrelated(state)==Unrelated(migrated),"Migration changed legacy bytes/effects.");
                Check(RoutineDialogueSession.TryRestore(d,migrated,0,0,d.ActivityId,true,out var restored,out _) && restored.CurrentText==s.CurrentText &&
                    restored.Progress.ChoiceId==s.Progress.ChoiceId && restored.IsComplete==s.IsComplete,"Legacy cursor changed.");
                if(s.IsComplete)break;
                if(s.CanComplete)Check(s.TryComplete(s.Progress.NodeId,s.Progress.LineIndex,true,out _,out _),"Legacy end failed.");
                else if(s.CurrentNode.Kind=="Choice")Check(s.TryChoose(s.Progress.NodeId,s.Choices[0].ChoiceId,out _),"Legacy choice failed.");
                else RoutineDialogueAudit.Advance(s);
            }
        }
        private static void Check(bool value,string reason)=>RoutineDialogueAudit.Check(value,reason);
    }
}
#endif
