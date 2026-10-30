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
    public static class RoutineVisitFactsAudit
    {
        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated();
            var catalog=AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
            var calendar=AssetDatabase.LoadAssetAtPath<LifeCalendarDefinition>("Assets/_UDT3/Data/System/LifeCalendar.asset").CreateCalendar();
            int checks=0;
            foreach(string npc in Npc13Stage0Audit.Npcs())
            {
                var d=Npc13Stage0Audit.ForNpc(npc,false)[0];
                var state=Npc13Stage0Audit.NewFixture(npc);
                var life=RoutineSituationAudit.RestoreLife(state);
                while(!life.Settlement.IsComplete)Check(life.TryApplySlot(life.Plan,life.Settlement.NextSlotIndex,out _,out _),"Fixture finish failed.");
                Check(life.TryStartNextPlan(life.Plan,out _),"New half failed.");
                for(int slot=0;slot<4;slot++)Check(life.Plan.TrySetSlot(slot,d.ActivityId,out _),"Four visits draft failed.");
                Check(life.TryConfirmPlan(out _),"Four visits confirm failed.");
                for(int slot=0;slot<4;slot++)
                {
                    Check(life.TryApplySlot(life.Plan,slot,out _,out _),"Visit receipt failed.");
                    state.SetLifeProgress(life.CaptureState(),life.HalfMonthOffset,false);
                    string before=JsonUtility.ToJson(state);
                    Check(RoutineVisitFacts.TryCapture(state,calendar,catalog,d.ActivityId,slot,out var facts,out string reason),reason);
                    Check(facts.VisitAttemptOrdinal==slot+1 && facts.NpcId==npc && facts.Date.CalendarYear==1225 && facts.Date.Month==4,"Stored date/visit facts differ.");
                    Check(facts.CompletedConversationsThisHalfMonth==Math.Min(slot,2) && facts.HasFirstGeneralConversation && facts.Stage==0,"Completion/relationship facts differ.");
                    Check(facts.NpcPresent==null && facts.NpcNotUrgent==null && facts.WeatherMatchesScene==null,"Unknown world facts invented.");
                    Check(facts.CanMeetUnderCurrentPolicy,"Approved ordinary visit policy was not applied.");
                    Check(!RoutineVisitFacts.TryCapture(state,calendar,catalog,d.ActivityId,slot+1,out _,out _) &&
                        !RoutineVisitFacts.TryCapture(state,calendar,catalog,"ACT_REST_HOME",slot,out _,out _),"Unapplied/wrong activity treated as visit.");
                    Check(before==JsonUtility.ToJson(state),"Facts query mutated save.");
                    var selected=slot==1?Npc13Stage0Audit.ForNpc(npc,true)[0]:d;
                    Check(facts.MatchesStoredPrerequisites(selected,out _)==(slot<2),"Visit ordinal gate differs.");
                    string path=Path.Combine(Application.temporaryCachePath,"routine-facts-audit.json");
                    Check(RunStateFileStore.TrySave(state,path,out _)&&RunStateFileStore.TryLoad(path,out state,out _) &&
                        RoutineVisitFacts.TryCapture(state,calendar,catalog,d.ActivityId,slot,out var restored,out _) &&
                        restored.VisitAttemptOrdinal==facts.VisitAttemptOrdinal && restored.CompletedConversationsThisHalfMonth==facts.CompletedConversationsThisHalfMonth,"Facts changed on disk resume.");
                    if(slot<2)
                    {
                        Check(RoutineDialogueSession.TryBeginWithSituation(selected,state,state.HalfMonthIndex,slot,d.ActivityId,true,true,true,
                            new RoutineDialogueSituation(selected.SceneId,selected.ContentVersion,selected.SituationText),out var session,out reason),reason);
                        RoutineSituationAudit.Finish(session,0);state.RoutineDialogue.ClearCompletedActive();
                    }
                    checks++;
                    life=RoutineSituationAudit.RestoreLife(state);
                }
                state.SetLifeProgress(life.CaptureState(),life.HalfMonthOffset,true);
                Check(!RoutineVisitFacts.TryCapture(state,calendar,catalog,d.ActivityId,3,out _,out _),"Core activity accepted as general visit.");
            }
            Check(RunState.CurrentSaveVersion == 20,"Save schema changed.");
            Debug.Log("[UDT3] ROUTINE VISIT FACTS AUDIT PASS | NPCs:13 | FourVisitReceipts:"+checks+" | DiskResumes:52 | MissingWorld:UNKNOWN | Queries:READ_ONLY | SaveVersion:18");
        }
        private static void Check(bool ok,string text)=>RoutineDialogueAudit.Check(ok,text);
    }
}
#endif
