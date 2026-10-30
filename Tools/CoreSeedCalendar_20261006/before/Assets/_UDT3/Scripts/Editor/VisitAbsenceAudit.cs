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
    public static class VisitAbsenceAudit
    {
        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated();
            var cards=AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
            var calendar=AssetDatabase.LoadAssetAtPath<LifeCalendarDefinition>("Assets/_UDT3/Data/System/LifeCalendar.asset").CreateCalendar();
            string path=Path.Combine(Application.temporaryCachePath,"visit-absence-audit.json");
            int count=0;
            foreach(string npc in Npc13Stage0Audit.Npcs())
            {
                var d=Npc13Stage0Audit.ForNpc(npc,false)[0];
                var s=Npc13Stage0Audit.NewFixture(npc);
                var first=Resources.LoadAll<TextAsset>("RoutineDialogues").Select(a=>RoutineDialogueDefinition.FromJson(a.text)).Single(x=>x.NpcId==npc);
                var newPlayer=JsonUtility.FromJson<PlayerState>(JsonUtility.ToJson(s.PlayerState));
                var firstState=RunState.CreateDebugInitialState("EV_CORE_C01","N_C01_OPEN_00",newPlayer);
                firstState.SetLifeProgress(s.LifeProgress,s.HalfMonthIndex,false);
                Check(VisitOutcomeRecorder.TryRecordAbsence(firstState,cards,d.ActivityId,0,"",true,out _),"First absence failed.");
                var firstLife=RoutineSituationAudit.RestoreLife(firstState);
                Check(firstLife.TryApplySlot(firstLife.Plan,1,out _,out _),"First meeting cost failed.");
                firstState.SetLifeProgress(firstLife.CaptureState(),firstLife.HalfMonthOffset,false);
                Check(RoutineDialogueSession.TryBegin(first,firstState,firstState.HalfMonthIndex,1,d.ActivityId,true,true,true,out var firstSession,out _),"Absence skipped first general dialogue.");
                RoutineSituationAudit.Finish(firstSession,0);
                Check(firstState.RoutineDialogue.Completed.Count==1,"First dialogue completion lost.");
                string legacy=LegacyPurchaseFixture.Strip(JsonUtility.ToJson(s)).Replace("\"saveVersion\":"+RunState.CurrentSaveVersion,"\"saveVersion\":10");
                legacy=RoutineDialogueAudit.WithoutProperty(legacy,"visitAbsences");
                var old=JsonUtility.FromJson<RunState>(legacy);
                Check(old.TryUpgradeLegacyVersion() && old.SaveVersion==RunState.CurrentSaveVersion && old.VisitAbsences.Count==0,"Save10 migration failed.");
                Check(RoutineVisitFacts.TryCapture(old,calendar,cards,d.ActivityId,0,out var unknown,out _) && unknown.NpcPresent==null,"Migration invented attendance.");
                string resources=JsonUtility.ToJson(s.PlayerState), memory=JsonUtility.ToJson(s.MemoryState), relation=JsonUtility.ToJson(s.RelationStates);
                int completed=s.RoutineDialogue.Completed.Count;
                var paid=s.LifeProgress.Settlement.Receipts[0].Resources;
                Check(paid.BeforeEnergy-paid.AfterEnergy==10 && paid.AfterFatigue-paid.BeforeFatigue==2 && paid.BeforeGold==paid.AfterGold,"Normal visit cost changed.");
                Check(VisitOutcomeRecorder.TryRecordAbsence(s,cards,d.ActivityId,0,"",true,out string reason),reason);
                Check(VisitOutcomeRecorder.TryRecordAbsence(s,cards,d.ActivityId,0,"",true,out _),"Idempotent retry failed.");
                Check(s.VisitAbsences.Count==1 && resources==JsonUtility.ToJson(s.PlayerState) && memory==JsonUtility.ToJson(s.MemoryState) && relation==JsonUtility.ToJson(s.RelationStates) && completed==s.RoutineDialogue.Completed.Count,"Absence applied extra effects.");
                Check(!VisitOutcomeRecorder.TryRecordAbsence(s,cards,d.ActivityId,0,"EV_CORE_C01",false,out _),"Saved provenance overwritten.");
                Check(!VisitOutcomeRecorder.TryRecordAbsence(s,cards,d.ActivityId,1,"",true,out _),"Future receipt accepted.");
                Check(!RoutineDialogueSession.TryBeginWithSituation(d,s,s.HalfMonthIndex,0,d.ActivityId,true,true,true,new RoutineDialogueSituation(d.SceneId,d.ContentVersion,d.SituationText),out _,out _),"Absence allowed a dialogue.");
                Check(RunStateFileStore.TrySave(s,path,out _) && RunStateFileStore.TryLoad(path,out s,out _),"Absence disk resume failed.");
                Check(RoutineVisitFacts.TryCapture(s,calendar,cards,d.ActivityId,0,out var facts,out _) && facts.NpcPresent==false && !facts.CanMeetUnderCurrentPolicy && facts.VisitAttemptOrdinal==1 && facts.DialogueVisitOrdinal==0,"Saved absence rerolled.");
                string saved=JsonUtility.ToJson(s);
                Check(!JsonUtility.FromJson<RunState>(saved.Replace("\"saveVersion\":"+RunState.CurrentSaveVersion,"\"saveVersion\":10")).TryUpgradeLegacyVersion(),"Old envelope accepted new outcomes.");
                Check(!JsonUtility.FromJson<RunState>(saved.Replace("\"npcId\":\""+npc+"\"","\"npcId\":\"\"")).TryUpgradeLegacyVersion(),"Malformed outcome accepted.");
                var life=RoutineSituationAudit.RestoreLife(s);
                Check(life.TryApplySlot(life.Plan,1,out _,out _),"Real visit receipt failed.");
                s.SetLifeProgress(life.CaptureState(),life.HalfMonthOffset,false);
                Check(RoutineDialogueSession.TryBeginWithSituation(d,s,s.HalfMonthIndex,1,d.ActivityId,true,true,true,new RoutineDialogueSituation(d.SceneId,d.ContentVersion,d.SituationText),out var session,out reason),reason);
                Check(!VisitOutcomeRecorder.TryRecordAbsence(s,cards,d.ActivityId,1,"",true,out _),"Active dialogue converted to absence.");
                RoutineSituationAudit.Finish(session,0);s.RoutineDialogue.ClearCompletedActive();
                Check(life.TryApplySlot(life.Plan,2,out _,out _) && life.TryApplySlot(life.Plan,3,out _,out _),"Remaining activities failed.");
                s.SetLifeProgress(life.CaptureState(),life.HalfMonthOffset,false);
                var micro=Npc13Stage0Audit.ForNpc(npc,true)[0];
                Check(RoutineDialogueSession.TryBeginWithSituation(micro,s,s.HalfMonthIndex,3,d.ActivityId,true,true,true,new RoutineDialogueSituation(micro.SceneId,micro.ContentVersion,micro.SituationText),out session,out reason),reason);
                RoutineSituationAudit.Finish(session,0);
                Check(RunStateFileStore.TrySave(s,path,out _) && RunStateFileStore.TryLoad(path,out s,out _),"Micro after absence failed resume.");
                Check(s.RoutineDialogue.Completed.Count==completed+2 && s.VisitAbsences.Count==1,"Absence consumed a conversation opportunity.");
                s.RoutineDialogue.ClearCompletedActive();life=RoutineSituationAudit.RestoreLife(s);
                Check(life.TryStartNextPlan(life.Plan,out _),"Calendar advance failed.");s.SetLifeProgress(life.CaptureState(),life.HalfMonthOffset,false);
                Check(RunStateFileStore.TrySave(s,path,out _) && RunStateFileStore.TryLoad(path,out s,out _) && s.VisitAbsences.Count==1,"Past absence lost.");
                count++;
            }
            Debug.Log("[UDT3] VISIT ABSENCE AUDIT PASS | NPCs:"+count+" | NormalCost:10/+2 | NoExtraEffects:PASS | DialogueAfterAbsence:REGULAR+MICRO | DiskResumes:39 | Save10Migration:13 | SaveVersion:15");
        }
        private static void Check(bool value,string reason)=>RoutineDialogueAudit.Check(value,reason);
    }
}
#endif
