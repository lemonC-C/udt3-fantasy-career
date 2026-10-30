#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;
using UDT3.DebugTools;
namespace UDT3.EditorTools
{
    public static class CombatStatConversionAudit
    {
        private static int checks,cases;
        private static CombatStatConversionDefinition rules;
        private static void Check(bool yes,string message){checks++;if(!yes)throw new InvalidOperationException(message);}
        private static CombatStatSnapshot Capture(PlayerState p)
        { Check(CombatStatConverter.TryCapture(p,rules,out var snapshot,out string reason),"Valid capture rejected: "+reason);return snapshot; }
        private static void UnchangedRejection(PlayerState p,CombatStatConversionDefinition r)
        {
            string before=p==null?"null":JsonUtility.ToJson(p);
            Check(!CombatStatConverter.TryCapture(p,r,out var s,out _) && s==null,"Invalid source/rules accepted.");
            Check(before==(p==null?"null":JsonUtility.ToJson(p)),"Failed capture repaired/mutated source.");
        }
        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated();checks=cases=0;
            rules=MemoryCombatReviewProfile.LoadOwnerStatRules();
            Check(RunState.CurrentSaveVersion == 20,"SaveVersion changed.");
            Check(rules.AxisRounding==CombatStatRounding.NearestHalfUp && rules.ComposureRounding==CombatStatRounding.Floor &&
                rules.AxisScale==10 && rules.MinimumStatValue==10 && rules.MaximumStatValue==100,"Owner arithmetic policy differs.");
            string[][] expected={new[]{"STAT_STAMINA","STAT_AGILITY","STAT_CRAFT"},new[]{"STAT_KNOWLEDGE","STAT_OBSERVATION","STAT_INTUITION"},new[]{"STAT_EMPATHY","STAT_LEADERSHIP","STAT_CREATIVITY"}};
            foreach(var m in rules.Axes)for(int i=0;i<3;i++)Check(m.StatIds[i]==expected[(int)m.Axis][i],"Owner stat ID grouping changed.");
            // Every possible sum 30..300 for each axis, using a valid value triple realizing that sum.
            foreach(var mapping in rules.Axes)
            for(int sum=30;sum<=300;sum++)
            {
                var p=PlayerState.CreateDebugInitialState();int excess=sum-30;
                for(int i=0;i<3;i++){int extra=Math.Min(90,excess);excess-=extra;Check(p.SetStatValueForDebug(mapping.StatIds[i],10+extra),"Fixture stat missing.");}
                string before=JsonUtility.ToJson(p);var s=Capture(p);
                Check(s.BaseValues.Get(mapping.Axis)==(sum+15)/30 && s.InitialComposure==(sum+60)/9,"Threshold/.5/single-round oracle mismatch.");
                foreach(var other in rules.Axes)if(other.Axis!=mapping.Axis)Check(s.BaseValues.Get(other.Axis)==1,"Another axis was affected.");
                Check(before==JsonUtility.ToJson(p),"Capture mutated stats/progress/gold/energy/fatigue.");cases++;
            }
            var random=new System.Random(20261014);
            for(int n=0;n<1000;n++)
            {
                var p=PlayerState.CreateLifeInitialState(120);long all=0;int[] sums=new int[3];
                foreach(var mapping in rules.Axes)foreach(string id in mapping.StatIds)
                {int value=random.Next(10,101);p.SetStatValueForDebug(id,value);all+=value;sums[(int)mapping.Axis]+=value;}
                string before=JsonUtility.ToJson(p);var s=Capture(p);
                for(int a=0;a<3;a++)Check(s.BaseValues.Get((CombatAxis)a)==(sums[a]+15)/30,"Random independent axis oracle differs.");
                Check(s.InitialComposure==all/9 && s.StatValues.Count==9 && JsonUtility.ToJson(p)==before,"Random composure/count/no-mutation oracle differs.");cases++;
            }
            Boundaries();Malformed();FrozenSnapshot();PlayBridge();
            MemoryCombatFourMenuRuleAudit.Execute();
            Debug.Log("[UDT3] COMBAT STAT CONVERSION AUDIT PASS | Assertions:"+checks+" | NumericalCases:"+cases+" | AxisSums:271x3 | RandomSnapshots:1000 | AxisRounding:NEAREST_HALF_UP | ComposureRounding:FLOOR | NineIds:EXACT | MissingDuplicateRangeNull:REJECTED | SnapshotFrozen:PASS | SourceMutation:NONE | PlayBridge:PASS | LegacyAndFourMenu:PASS | SaveVersion:18");
        }
        private static void Boundaries()
        {
            foreach(int value in new[]{10,14,15,20,25,100})
            {
                var p=PlayerState.CreateDebugInitialState();foreach(var m in rules.Axes)foreach(string id in m.StatIds)p.SetStatValueForDebug(id,value);
                var s=Capture(p);Check(s.BaseValues.Execution==(3*value+15)/30 && s.BaseValues.Insight==s.BaseValues.Execution &&
                    s.BaseValues.Connection==s.BaseValues.Execution && s.InitialComposure==value,"Uniform boundary wrong.");
            }
            var maximumMean=PlayerState.CreateDebugInitialState();int count=0;
            foreach(var m in rules.Axes)foreach(string id in m.StatIds)maximumMean.SetStatValueForDebug(id,count++==0?15:16);
            Check(Capture(maximumMean).InitialComposure==15,"143/9 must floor to15, not round16.");
            var partial=PlayerState.CreateDebugInitialState();partial.SetStatValueForDebug("STAT_STAMINA",14);partial.SetStatValueForDebug("STAT_AGILITY",15);partial.SetStatValueForDebug("STAT_CRAFT",15);
            Check(Capture(partial).BaseValues.Execution==1,"Intermediate average double-rounded.");
        }
        private static void Malformed()
        {
            UnchangedRejection(null,rules);UnchangedRejection(PlayerState.CreateDebugInitialState(),null);
            foreach(int bad in new[]{-1,0,9,101,int.MaxValue})
            {var p=PlayerState.CreateDebugInitialState();p.SetStatValueForDebug("STAT_INTUITION",bad);UnchangedRejection(p,rules);}
            var source=PlayerState.CreateDebugInitialState();var items=new List<StatStateEntry>();foreach(var s in source.Stats)items.Add(s);
            // Serialize supported DTO arrays, then deliberately replace the saved stat-list fixture.
            items.RemoveAt(0);var missing=PlayerState.CreateDebugInitialState();JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(new StatList{stats=items.ToArray()}),missing);UnchangedRejection(missing,rules);
            items.Clear();foreach(var s in source.Stats)items.Add(s);items.Add(items[0]);var duplicate=PlayerState.CreateDebugInitialState();JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(new StatList{stats=items.ToArray()}),duplicate);UnchangedRejection(duplicate,rules);
            foreach(string patch in new[]{"{\"stats\":null}","{\"stats\":[]}","{\"stats\":[null]}"})
            {var p=PlayerState.CreateDebugInitialState();JsonUtility.FromJsonOverwrite(patch,p);UnchangedRejection(p,rules);}
            string raw=JsonUtility.ToJson(rules);
            foreach(string patch in new[]{"{\"axisScale\":0}","{\"axisRounding\":8}","{\"composureRounding\":-1}","{\"axes\":[]}","{\"maximumStatValue\":9}"})
            {var bad=CombatStatConversionDefinition.FromJson(raw);JsonUtility.FromJsonOverwrite(patch,bad);UnchangedRejection(PlayerState.CreateDebugInitialState(),bad);}
            var unknown=CombatStatConversionDefinition.FromJson(raw.Replace("STAT_INTUITION","STAT_PREDICTION"));UnchangedRejection(PlayerState.CreateDebugInitialState(),unknown);
            var repeated=CombatStatConversionDefinition.FromJson(raw);JsonUtility.FromJsonOverwrite("{\"statIds\":[\"STAT_STAMINA\",\"STAT_STAMINA\",\"STAT_CRAFT\"]}",repeated.Axes[0]);UnchangedRejection(PlayerState.CreateDebugInitialState(),repeated);
        }
        [Serializable] private sealed class StatList{public StatStateEntry[] stats;}
        private static void FrozenSnapshot()
        {
            var p=PlayerState.CreateDebugInitialState();var s=Capture(p);
            p.SetStatValueForDebug("STAT_STAMINA",100);Check(s.BaseValues.Execution==1 && s.InitialComposure==10 && s.StatValues["STAT_STAMINA"]==10,"Snapshot retained mutable player source.");
            bool rejected=false;try{((IDictionary<string,int>)s.StatValues)["STAT_STAMINA"]=99;}catch(NotSupportedException){rejected=true;}
            Check(rejected && s.StatValues["STAT_STAMINA"]==10,"Snapshot dictionary mutable.");
        }
        private static void PlayBridge()
        {
            var go=new GameObject("Stat conversion bridge audit");var ui=go.AddComponent<MemoryCombatPlayTest>();
            try
            {
                var p=PlayerState.CreateDebugInitialState();var baseline=MemoryCombatPrototype.Load().CreateEncounter(1014);
                ui.ConfigureForPlayerReview(baseline,1,p);
                Check(ui.StatSnapshot!=null && ui.Session.BaseValues.Execution==1 && ui.Session.InitialComposure==10 && ui.Session.InitialVigor==baseline.InitialVigor,"Bridge ignored owner source or changed enemy tuning.");
                var session=ui.Session;var snap=ui.StatSnapshot;p.SetStatValueForDebug("STAT_STAMINA",100);
                Check(session.BaseValues.Execution==1 && snap.StatValues["STAT_STAMINA"]==10,"Running encounter retroactively grew.");
                var malformed=PlayerState.CreateDebugInitialState();malformed.SetStatValueForDebug("STAT_STAMINA",9);bool rejected=false;
                try{ui.ConfigureForPlayerReview(baseline,1,malformed);}catch(ArgumentException){rejected=true;}
                Check(rejected && ReferenceEquals(ui.Session,session) && ReferenceEquals(ui.StatSnapshot,snap),"Invalid new capture replaced current encounter.");
                ui.ConfigureForPlayerReview(baseline,1,p);Check(ui.Session.BaseValues.Execution==4 && ui.Session.InitialComposure==20,"Next encounter did not recapture player growth.");
                var playerBefore=JsonUtility.ToJson(p);Check(ui.ChooseAxis(CombatAxis.Execution) && ui.CommitDecision(ui.Session,0),"Converted value cannot decide.");
                Check(ui.Session.LastReceipt.BaseAxisValue==4 && JsonUtility.ToJson(p)==playerBefore,"Decision modified source or used wrong base.");
                foreach(int count in new[]{0,1,8}){ui.ConfigureForPlayerReview(baseline,count,PlayerState.CreateDebugInitialState());Check(ui.Session.Cards.Count==count && ui.Session.InitialComposure==10,"0/1/8 bridge failed.");}
            }
            finally{UnityEngine.Object.DestroyImmediate(go);}
        }
    }
}
#endif
