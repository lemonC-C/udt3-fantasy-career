#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;
using UDT3.UI;

namespace UDT3.EditorTools
{
    public static class LifeCompletionAudit
    {
        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated();
            var catalog = AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
            var data = AssetDatabase.LoadAssetAtPath<LifeResourceDefinition>("Assets/_UDT3/Data/System/LifeResources_Prototype.asset");
            var calendar = AssetDatabase.LoadAssetAtPath<LifeCalendarDefinition>("Assets/_UDT3/Data/System/LifeCalendar.asset").CreateCalendar();
            catalog.Validate(); data.Validate(catalog);
            ActivityGrowthInput Growth(string id) { var c=catalog.FindCard(id); return new ActivityGrowthInput(id,c.PrimaryStatId.Value,c.PrimaryXp); }
            var directory = Path.Combine(Application.temporaryCachePath,"LifeCompletionAudit",Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
            int count=0;
            foreach (var card in catalog.Cards)
            {
                if(card.ModeId.Value!="LEARN") continue;
                count++;
                var player=PlayerState.CreateLifeInitialState(120);
                var state=RunState.CreateDebugInitialState("EV_CORE_C01","N_C01_OPEN_00",player);
                var relation=state.RelationStates.GetOrCreate(card.OwnerNpcId.Value);
                bool open=card.OwnerNpcId.Value=="NPC_INSTRUCTOR";
                Check(ActivityAccessEvaluator.IsAvailable(card,player,state.MemoryState,state.RelationStates)==open,"Initial learning gate");
                relation.SetStageForDebug(1);
                Check(ActivityAccessEvaluator.IsAvailable(card,player,state.MemoryState,state.RelationStates)==open,"Stage1 must not unlock trusted lessons");
                relation.SetStageForDebug(2);
                Check(ActivityAccessEvaluator.IsAvailable(card,player,state.MemoryState,state.RelationStates)==open,"Stage2 without Trust must not bypass gate");
                foreach (string invalid in new[] {
                    "null",
                    "[{\"value\":\"\"}]",
                    "[{\"value\":\" \"}]",
                    "[{\"value\":\"@audit only/trust\"}]",
                    "[{\"value\":\"@audit-only/trust\"},{\"value\":\"\"}]" })
                {
                    JsonUtility.FromJsonOverwrite("{\"trustEvidenceIds\":" + invalid + "}", relation);
                    string invalidBefore = JsonUtility.ToJson(relation);
                    Check(ActivityAccessEvaluator.IsAvailable(card,player,state.MemoryState,state.RelationStates)==open,
                        "Malformed Trust evidence must not unlock a trusted lesson: " + invalid);
                    Check(invalidBefore == JsonUtility.ToJson(relation), "Access check repaired or invented Trust evidence");
                }
                JsonUtility.FromJsonOverwrite("{\"trustEvidenceIds\":[{\"value\":\"@audit-only/trust\"}]}",relation);
                Check(ActivityAccessEvaluator.IsAvailable(card,player,state.MemoryState,state.RelationStates),"Trusted lesson must open without visit condition");
                var life=new HalfMonthXpProgression(calendar,player,catalog.IsKnownActivity,Growth,StatXpOverflowPolicy.RequireDecision,
                    data.CreatePolicy(),id=>data.Resolve(catalog,id));
                life.SetActivityAvailability(id=>ActivityAccessEvaluator.IsAvailable(catalog.FindCard(id),player,state.MemoryState,state.RelationStates));
                foreach(int i in new[]{0,1,2,3}) Check(life.Plan.TrySetSlot(i,i<2?card.ActivityId.Value:"ACT_REST_HOME",out _),"Plan select");
                Check(life.TryConfirmPlan(out _),"Confirm learning");
                string relationBefore=JsonUtility.ToJson(state.RelationStates), memoryBefore=JsonUtility.ToJson(state.MemoryState);
                for(int i=0;i<2;i++)
                {
                    Check(life.TryApplySlot(life.Plan,i,out var receipt,out _),"Apply lesson");
                    Check(player.Gold==120-(i+1)*60 && player.EnergyBudgetCurrent==100-(i+1)*24 && player.Fatigue==(i+1)*6,"Lesson cost");
                    string before=JsonUtility.ToJson(player);
                    Check(!life.TryApplySlot(life.Plan,i,out _,out _) && before==JsonUtility.ToJson(player),"Duplicate lesson");
                    state.SetLifeProgress(life.CaptureState(),life.HalfMonthOffset,false);
                    string path=Path.Combine(directory,count+"-"+i+".json");
                    RunState loaded=null;
                    Check(RunStateFileStore.TrySave(state,path,out _) && RunStateFileStore.TryLoad(path,out loaded,out _),"Lesson disk save/load");
                    Check(HalfMonthXpProgression.TryRestore(calendar,loaded.PlayerState,catalog.IsKnownActivity,Growth,StatXpOverflowPolicy.RequireDecision,
                        loaded.LifeProgress,data.CreatePolicy(),id=>data.Resolve(catalog,id),out var resumed,out _),"Lesson resume");
                    Check(resumed.Settlement.NextSlotIndex==i+1 && loaded.PlayerState.Gold==player.Gold,"Resume replayed payment");
                    if(i==0)
                    {
                        resumed.SetActivityAvailability(id=>ActivityAccessEvaluator.IsAvailable(catalog.FindCard(id),loaded.PlayerState,loaded.MemoryState,loaded.RelationStates));
                        Check(resumed.TryApplySlot(resumed.Plan,1,out _,out _) && loaded.PlayerState.Gold==0 &&
                            loaded.PlayerState.EnergyBudgetCurrent==52 && loaded.PlayerState.Fatigue==12 &&
                            loaded.PlayerState.TryGetStatProgress(card.PrimaryStatId.Value,out int rv,out int rx) && rv==14 && rx==6,
                            "Loaded instance could not finish the next lesson exactly once");
                    }
                }
                Check(relationBefore==JsonUtility.ToJson(state.RelationStates) && memoryBefore==JsonUtility.ToJson(state.MemoryState),"Lessons minted relationship or memory");
                Check(player.TryGetStatProgress(card.PrimaryStatId.Value,out int value,out int xp) && value==14 && xp==6,"Two lessons must grant 40XP");
                var first=ActivityResultResolver.Resolve(card,17,1,true,15,0);
                var repeat=ActivityResultResolver.Resolve(card,17,2,true,15,0);
                var unknown=ActivityResultResolver.Resolve(card,17,1,false,15,0);
                Check(!first.Contains(card.ResultDefinition.RepeatText) && repeat.StartsWith(card.ResultDefinition.RepeatText) &&
                    !unknown.Contains(card.ResultDefinition.RepeatText),"Lesson repetition provenance");
            }
            Check(count==12 && catalog.FindCard("ACT_LEARN_CHIEF_COORDINATE_COMMUNITY")==null,"Only 12 regular lessons");
            Viewports();
            var cycle=new HalfMonthXpProgression(calendar,PlayerState.CreateLifeInitialState(60),catalog.IsKnownActivity,Growth,
                StatXpOverflowPolicy.RequireDecision,data.CreatePolicy(),id=>data.Resolve(catalog,id));
            for(int half=0;half<calendar.TotalHalfMonths;half++)
            {
                for(int i=0;i<4;i++) Check(cycle.Plan.TrySetSlot(i,"ACT_REST_HOME",out _),"Calendar plan");
                Check(cycle.TryConfirmPlan(out _),"Calendar confirm");
                for(int i=0;i<4;i++)Check(cycle.TryApplySlot(cycle.Plan,i,out _,out _),"Calendar apply");
                if(half+1<calendar.TotalHalfMonths)Check(cycle.TryStartNextPlan(cycle.Plan,out _),"Calendar advance");
            }
            Check(cycle.IsComplete && !cycle.TryStartNextPlan(cycle.Plan,out _),"Calendar terminal boundary");
            Debug.Log("[UDT3] LIFE COMPLETION AUDIT PASS | Lessons:12 | DiskResumes:24 | CostsAndDuplicates:PASS | StageTrustGuards:PASS | ResultProvenance:PASS | SafeAreas:8 | CalendarHalfMonths:"+calendar.TotalHalfMonths+" | NaturalRelationGrowth:UNCONFIGURED | SaveVersion:"+RunState.CurrentSaveVersion);
        }
        private static void Viewports()
        {
            foreach(var size in new[]{new Vector2(800,480),new Vector2(1280,720),new Vector2(1920,1080),new Vector2(2340,1080)})
            foreach(bool notch in new[]{false,true})
            {
                Rect safe=notch?new Rect(48,24,size.x-96,size.y-40):new Rect(0,0,size.x,size.y);
                Rect area=LifeLandscapeViewport.Resolve(size.x,size.y,safe,out float scale,out var logical);
                Rect top=new Rect(safe.x,size.y-safe.yMax,safe.width,safe.height);
                Check(area.xMin>=top.xMin-.01 && area.xMax<=top.xMax+.01 && area.yMin>=top.yMin-.01 && area.yMax<=top.yMax+.01,"Controls cross safe area");
                Check(scale>0 && logical.x>=800-.01 && logical.y>=480-.01,"Landscape readable bounds");
            }
            Check(!PlayerSettings.allowedAutorotateToPortrait && !PlayerSettings.allowedAutorotateToPortraitUpsideDown &&
                PlayerSettings.allowedAutorotateToLandscapeLeft && PlayerSettings.allowedAutorotateToLandscapeRight,"Landscape rotation settings");
        }
        private static void Check(bool value,string reason){if(!value)throw new InvalidOperationException("Life completion: "+reason);}
    }
}
#endif
