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
    public static class VisitPreludeAudit
    {
        internal static VisitPreludeDefinition[] Definitions()=>Resources.LoadAll<TextAsset>("VisitPreludes")
            .Select(a=>VisitPreludeDefinition.FromJson(a.text)).OrderBy(d=>d.NpcId,StringComparer.Ordinal).ToArray();
        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated();var defs=Definitions();Check(defs.Length==12,"Expected 12 approved owners.");
            Check(defs.Select(d=>d.PreludeId).Distinct().Count()==12&&defs.All(d=>d.NpcId!="NPC_COACHMAN"),"Duplicate or unapproved owner.");
            string path=Path.Combine(Application.temporaryCachePath,"visit-prelude-audit.json");int resumes=0,routes=0;
            var cards=AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
            foreach(var d in defs)
            {
                var prior=Npc13Stage0Audit.NewFixture(d.NpcId);
                Check(VisitOutcomeRecorder.TryRecordAbsence(prior,cards,d.ActivityId,0,"",true,out _),"Migration absence fixture failed.");
                string absenceBefore=JsonUtility.ToJson(prior.VisitAbsences[0]),playerBefore=JsonUtility.ToJson(prior.PlayerState);
                string legacy=RoutineDialogueAudit.WithoutProperty(LegacyPurchaseFixture.Strip(JsonUtility.ToJson(prior)),"visitPrelude").Replace("\"saveVersion\":"+RunState.CurrentSaveVersion,"\"saveVersion\":11");
                var migrated=JsonUtility.FromJson<RunState>(legacy);
                Check(migrated.TryUpgradeLegacyVersion()&&migrated.SaveVersion==RunState.CurrentSaveVersion&&migrated.VisitPrelude==null&&
                    JsonUtility.ToJson(migrated.VisitAbsences[0])==absenceBefore&&JsonUtility.ToJson(migrated.PlayerState)==playerBefore,"Save11 erased absence or resources.");
                foreach(int kind in new[]{0,1,2})
                {
                    var s=Npc13Stage0Audit.NewFixture(d.NpcId,kind==2);
                    RoutineDialogueDefinition next;
                    if(kind==0)
                    {
                        var life=s.LifeProgress;int offset=s.HalfMonthIndex;var player=s.PlayerState;
                        s=RunState.CreateDebugInitialState("EV_CORE_C01","N_C01_OPEN_00",player);s.SetLifeProgress(life,offset,false);
                        next=Resources.LoadAll<TextAsset>("RoutineDialogues").Select(x=>RoutineDialogueDefinition.FromJson(x.text)).Single(x=>x.NpcId==d.NpcId);
                    }
                    else next=Npc13Stage0Audit.ForNpc(d.NpcId,kind==2)[0];
                    int slot=kind==2?1:0;
                    Check(RoutineDialogueSession.TryBeginWithSituation(next,s,s.HalfMonthIndex,slot,d.ActivityId,true,true,true,
                        kind==0?null:new RoutineDialogueSituation(next.SceneId,next.ContentVersion,next.SituationText),out var main,out string reason),reason);
                    string before=JsonUtility.ToJson(s);
                    foreach(var input in new[]{new bool?[]{null,true,false},new bool?[]{false,true,false},new bool?[]{true,null,false},new bool?[]{true,false,false},new bool?[]{true,true,null},new bool?[]{true,true,true}})
                        Check(!VisitPreludeSession.TryBegin(d,s,main,input[0],input[1],input[2],true,"",out _,out _),"Unknown/unsafe work was accepted.");
                    Check(before==JsonUtility.ToJson(s),"Rejected prelude mutated save.");
                    Check(VisitPreludeSession.TryBegin(d,s,main,true,true,false,true,"",out var prelude,out reason),reason);
                    var legacy12=JsonUtility.FromJson<RunState>(LegacyPurchaseFixture.Strip(JsonUtility.ToJson(s)).Replace("\"saveVersion\":"+RunState.CurrentSaveVersion,"\"saveVersion\":12"));
                    string preludeBefore=JsonUtility.ToJson(legacy12.VisitPrelude);
                    Check(legacy12.TryUpgradeLegacyVersion()&&legacy12.SaveVersion==RunState.CurrentSaveVersion&&preludeBefore==JsonUtility.ToJson(legacy12.VisitPrelude),"Save12 prelude migration lost its cursor.");
                    string unchanged=Effects(s),mainCursor=JsonUtility.ToJson(main.Progress);
                    Check(!main.TryAdvance(main.Progress.NodeId,main.Progress.LineIndex,out _)&&!main.TryComplete(main.Progress.NodeId,main.Progress.LineIndex,true,out _,out _),"Main dialogue bypassed prelude.");
                    Check(!VisitPreludeSession.TryBegin(d,s,main,true,true,false,true,"",out _,out _),"Pending prelude replayed.");
                    Check(!JsonUtility.FromJson<RunState>(LegacyPurchaseFixture.Strip(JsonUtility.ToJson(s)).Replace("\"saveVersion\":"+RunState.CurrentSaveVersion,"\"saveVersion\":11")).TryUpgradeLegacyVersion(),"Save11 envelope accepted prelude payload.");
                    int count=0;
                    while(!prelude.Progress.Completed)
                    {
                        int line=prelude.Progress.LineIndex;
                        Check(RunStateFileStore.TrySave(s,path,out _)&&RunStateFileStore.TryLoad(path,out s,out _)&&
                            VisitPreludeSession.TryRestore(d,s,out prelude,out reason),"Prelude disk resume failed: "+reason);resumes++;
                        Check(prelude.Progress.LineIndex==line&&prelude.CurrentLine.Text==d.Lines[line].Text,"Prelude line changed on resume.");
                        Check(RoutineDialogueSession.TryRestore(next,s,s.HalfMonthIndex,slot,d.ActivityId,true,out main,out reason),reason);
                        Check(!main.TryAdvance(main.Progress.NodeId,main.Progress.LineIndex,out _),"Restored main bypassed prelude.");
                        var wrong=VisitPreludeDefinition.FromJson(JsonUtility.ToJson(d).Replace("\"contentVersion\":1","\"contentVersion\":2"));
                        Check(!VisitPreludeSession.TryRestore(wrong,s,out _,out _),"Changed prelude version restored.");
                        Check(prelude.TryAdvance(line,out reason),reason);
                        Check(!prelude.TryAdvance(line,out _),"Stale line input advanced twice.");
                        Check(Effects(s)==unchanged&&JsonUtility.ToJson(main.Progress)==mainCursor,"Prelude granted effects or moved target.");
                        count++;
                    }
                    Check(count==d.Lines.Count,"Missing authored lines.");
                    Check(RunStateFileStore.TrySave(s,path,out _)&&RunStateFileStore.TryLoad(path,out s,out _)&&
                        VisitPreludeSession.TryRestore(d,s,out prelude,out _)&&prelude.Progress.Completed,"Finished prelude lost.");resumes++;
                    Check(RoutineDialogueSession.TryRestore(next,s,s.HalfMonthIndex,slot,d.ActivityId,true,out main,out reason),reason);
                    Check(!VisitPreludeSession.TryBegin(d,s,main,true,true,false,true,"",out _,out _),"Finished prelude replayed.");
                    RoutineSituationAudit.Finish(main,0);
                    Check(RunStateFileStore.TrySave(s,path,out _)&&RunStateFileStore.TryLoad(path,out s,out _)&&s.VisitPrelude.Completed,"Target completion failed.");resumes++;
                    Npc13Stage0Audit.NextPlan(s,d.ActivityId);
                    Check(RunStateFileStore.TrySave(s,path,out _)&&RunStateFileStore.TryLoad(path,out s,out _),"Next calendar invalidated completed prelude.");resumes++;
                    routes++;
                }
            }
            Debug.Log("[UDT3] VISIT PRELUDE AUDIT PASS | NPCs:12 | AuthoredLines:32 | First+Regular+MicroRoutes:"+routes+" | DiskResumes:"+resumes+" | Save11AbsenceMigration:12 | UnknownUnsafe:REJECTED | Effects:NONE | Replay:REJECTED | SaveVersion:17");
        }
        static string Effects(RunState s)=>JsonUtility.ToJson(s.PlayerState)+JsonUtility.ToJson(s.MemoryState)+JsonUtility.ToJson(s.RelationStates)+
            JsonUtility.ToJson(s.EventStates)+JsonUtility.ToJson(s.JobEvidenceState)+JsonUtility.ToJson(s.StyleState)+s.RoutineDialogue.Completed.Count;
        static void Check(bool value,string reason)=>RoutineDialogueAudit.Check(value,reason);
    }
}
#endif
