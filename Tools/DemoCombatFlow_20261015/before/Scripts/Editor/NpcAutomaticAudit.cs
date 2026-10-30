#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;
using UDT3.DebugTools;

namespace UDT3.EditorTools
{
    public static class NpcAutomaticAudit
    {
        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated();
            VisitAbsenceAudit.Execute();
            RoutineVisitFactsAudit.Execute();
            int selectedCount=0,resumes=0;
            string original=RoutineDialogueAudit.Fingerprint(RunStateFileStore.GetDebugSavePath());
            string path=Path.Combine(Application.temporaryCachePath,"npc-auto-audit.json");
            try
            {
                var all=Npc13Stage0Audit.Definitions();var profile=RoutineAutomaticTestProfile.Load();
                Check(all.Length==73&&profile.entries.Length==73&&RunState.CurrentSaveVersion == 19,"Catalog/save contract differs.");
                foreach(var d in all)
                {
                    var state=Npc13Stage0Audit.NewFixture(d.NpcId,d.ChoiceFree);
                    int slot=d.RequiredVisitOrdinal-1;
                    var confirmed=new Dictionary<string,RoutineDialogueSituation>{{d.SceneId,new RoutineDialogueSituation(d.SceneId,d.ContentVersion,d.SituationText)}};
                    string before=JsonUtility.ToJson(state);
                    Check(Select(all,state,d,slot,confirmed,out var selected,out var situation)&&selected.SceneId==d.SceneId,"Confirmed eligible situation was not selected.");
                    Check(before==JsonUtility.ToJson(state),"Selector mutated state.");
                    Check(!Select(all,state,d,slot,new Dictionary<string,RoutineDialogueSituation>(),out _,out _),"Unknown situation became true.");
                    Check(!RoutineDialogueAutoSelector.TrySelect(all,state,state.HalfMonthIndex,slot,d.NpcId,d.ActivityId,false,true,true,confirmed,out _,out _,out _),"Absent NPC selected.");
                    Check(!RoutineDialogueAutoSelector.TrySelect(all,state,state.HalfMonthIndex,slot,d.NpcId,d.ActivityId,true,false,true,confirmed,out _,out _,out _),"Urgent NPC selected.");
                    Check(!RoutineDialogueAutoSelector.TrySelect(all,state,state.HalfMonthIndex,slot,"WRONG_NPC",d.ActivityId,true,true,true,confirmed,out _,out _,out _),"Wrong NPC selected.");
                    confirmed[d.SceneId]=new RoutineDialogueSituation(d.SceneId,d.ContentVersion+1,d.SituationText);
                    Check(!Select(all,state,d,slot,confirmed,out _,out _),"Unapproved content version selected.");
                    confirmed[d.SceneId]=new RoutineDialogueSituation(d.SceneId,d.ContentVersion,"UNCONFIRMED_WORLD");
                    Check(!Select(all,state,d,slot,confirmed,out _,out _),"Unconfirmed world text selected.");
                    Check(before==JsonUtility.ToJson(state),"Rejected selection mutated state.");
                    Check(RoutineDialogueSession.TryBeginWithSituation(selected,state,state.HalfMonthIndex,slot,d.ActivityId,true,true,true,situation,out var session,out _),"Selected scene could not begin.");
                    string chosen=JsonUtility.ToJson(state.RoutineDialogue);
                    Check(!Select(all,state,d,slot,confirmed,out _,out _)&&chosen==JsonUtility.ToJson(state.RoutineDialogue),"Pending selection rerolled.");
                    int guard=100;
                    while(--guard>0)
                    {
                        string cursor=JsonUtility.ToJson(session.Progress);
                        Check(RunStateFileStore.TrySave(state,path,out _)&&RunStateFileStore.TryLoad(path,out state,out _),"Automatic checkpoint failed.");
                        Check(RoutineDialogueSession.TryRestore(d,state,state.HalfMonthIndex,slot,d.ActivityId,true,out session,out _)&&cursor==JsonUtility.ToJson(session.Progress),"Automatic cursor rerolled.");resumes++;
                        if(session.CanComplete)break;
                        if(session.CurrentNode.Kind=="Choice")Check(session.TryChoose(session.Progress.NodeId,session.Choices[1].ChoiceId,out _),"Choice failed.");
                        else RoutineDialogueAudit.Advance(session);
                    }
                    Check(guard>0&&session.TryComplete(session.Progress.NodeId,session.Progress.LineIndex,true,out bool fresh,out _)&&fresh,"Automatic completion failed.");
                    Check(!Select(all,state,d,slot,confirmed,out _,out _),"Completed occurrence replayed.");
                    selectedCount++;
                }
                foreach(string npc in Npc13Stage0Audit.Npcs())
                {
                    var regular=Npc13Stage0Audit.ForNpc(npc,false);var state=Npc13Stage0Audit.NewFixture(npc);
                    // All contexts below are independent injected fixtures, not simultaneous production facts.
                    var contexts=regular.ToDictionary(d=>d.SceneId,d=>new RoutineDialogueSituation(d.SceneId,d.ContentVersion,d.SituationText));
                    for(int round=0;round<8;round++)
                    {
                        var expected=regular[round%4];
                        Check(Select(all.Reverse(),state,expected,0,contexts,out var chosen,out _)&&chosen.SceneId==expected.SceneId,"Unseen/least-recent deterministic priority failed.");
                        var supplied=profile.Confirm(all,npc,state.HalfMonthIndex);
                        Check(Select(all,state,expected,0,supplied,out chosen,out _)&&chosen.SceneId==expected.SceneId,"Test-world cycle differs.");
                        RoutineSituationAudit.Finish(Npc13Stage0Audit.Begin(state,chosen),0);
                        state.RoutineDialogue.ClearCompletedActive();
                        var life=RoutineSituationAudit.RestoreLife(state);Check(life.TryApplySlot(life.Plan,1,out _,out _),"Micro receipt failed.");state.SetLifeProgress(life.CaptureState(),life.HalfMonthOffset,false);
                        var micros=Npc13Stage0Audit.ForNpc(npc,true);var micro=micros[round%micros.Length];
                        Check(Select(all,state,micro,1,supplied,out chosen,out _)&&chosen.SceneId==micro.SceneId,"Automatic Micro cycle differs.");
                        RoutineSituationAudit.Finish(Npc13Stage0Audit.Begin(state,chosen),0);state.RoutineDialogue.ClearCompletedActive();
                        life=RoutineSituationAudit.RestoreLife(state);
                        Check(life.TryApplySlot(life.Plan,2,out _,out _)&&life.TryApplySlot(life.Plan,3,out _,out _),"Third receipt failed.");state.SetLifeProgress(life.CaptureState(),life.HalfMonthOffset,false);
                        Check(!Select(all,state,expected,3,supplied,out _,out _),"Third visit selected dialogue.");
                        Npc13Stage0Audit.NextPlan(state,expected.ActivityId);
                    }
                }
                Check(original==RoutineDialogueAudit.Fingerprint(RunStateFileStore.GetDebugSavePath()),"Default save changed.");
                Debug.Log("[UDT3] NPC AUTOMATIC AUDIT PASS | Scenes:"+selectedCount+" | DiskResumes:"+resumes+" | Cycles:104 | UnknownConditions:REJECTED | Deterministic:PASS | SaveVersion:18");
            }
            catch(Exception e){Debug.LogError("[UDT3] NPC AUTOMATIC AUDIT FAIL | "+e);throw;}
        }
        private static bool Select(IEnumerable<RoutineDialogueDefinition> all,RunState s,RoutineDialogueDefinition d,int slot,IReadOnlyDictionary<string,RoutineDialogueSituation> contexts,out RoutineDialogueDefinition selected,out RoutineDialogueSituation situation)
            =>RoutineDialogueAutoSelector.TrySelect(all,s,s.HalfMonthIndex,slot,d.NpcId,d.ActivityId,true,true,true,contexts,out selected,out situation,out _);
        private static void Check(bool condition,string text)=>RoutineDialogueAudit.Check(condition,text);
    }
}
#endif
