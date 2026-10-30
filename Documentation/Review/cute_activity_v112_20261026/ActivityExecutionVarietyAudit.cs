#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;

public static class ActivityExecutionVarietyAudit
{
    const string Evidence="D:/unity/project/UDT3/Review/cute_activity_v112_20261026/";
    static readonly List<string> Checks=new List<string>();
    public static void Execute()
    {
        try{Export();EditorApplication.Exit(0);}
        catch(Exception ex){File.WriteAllText(Evidence+"execution_variety_failure.txt",ex.ToString());EditorApplication.Exit(1);}
    }
    public static void Export()
    {
        if(!Application.isBatchMode || Application.isPlaying || Path.GetFullPath(Application.dataPath).Replace('\\','/')!="D:/Temp/UDT3TrustQuestAudit_20261020/Assets")
            throw new Exception("Owned clone and batch Edit mode required.");
        Directory.CreateDirectory(Evidence);Checks.Clear();
        var card=new PlanActivityCard();
        JsonUtility.FromJsonOverwrite("{\"activityId\":{\"value\":\"@audit-only-execution\"},\"description\":\"Original menu\",\"executionDescription\":\"Legacy performing fallback\",\"executionVariants\":[\"Inspect material\",\"Prepare tools\",\"Follow the task\",\"Check the task\"]}",card);
        string before=JsonUtility.ToJson(card);var randomBefore=UnityEngine.Random.state;
        foreach(int seed in new[]{0,1,-1,int.MinValue,int.MaxValue})
        foreach(int occurrence in new[]{1,2,3,17,int.MaxValue})
        {
            var lines=new HashSet<string>(StringComparer.Ordinal);
            for(int day=1;day<=4;day++)
            {
                string line=ActivityExecutionTextResolver.Resolve(card,seed,occurrence,day);
                Require(line==ActivityExecutionTextResolver.Resolve(card,seed,occurrence,day),"Repeated draw rerolled the line");
                lines.Add(line);
                if(occurrence<int.MaxValue)
                    Require(ActivityExecutionTextResolver.Resolve(card,seed,occurrence+1,day)==ActivityExecutionTextResolver.Resolve(card,seed,occurrence,day+1),"Next occurrence did not rotate its starting line");
            }
            Require(lines.Count==4,"Four displayed days repeated a performing line");
        }
        Checks.Add("PASS | Five seed extremes and five occurrence cases keep four days unique, stable and rotating");
        string invariant=ActivityExecutionTextResolver.Resolve(card,-123456789,7,4);
        var previous=CultureInfo.CurrentCulture;
        try{CultureInfo.CurrentCulture=CultureInfo.GetCultureInfo("ar-SA");Require(ActivityExecutionTextResolver.Resolve(card,-123456789,7,4)==invariant,"Locale changed selection");}
        finally{CultureInfo.CurrentCulture=previous;}
        Require(JsonUtility.ToJson(card)==before,"Selecting text changed card data");
        Require(UnityEngine.Random.state.Equals(randomBefore),"Selecting text consumed global randomness");
        var view=card.ExecutionVariants as IList<string>;
        Require(view!=null && view.IsReadOnly,"Variant view is mutable");
        Reject<NotSupportedException>(()=>view[0]="changed","Read-only collection");
        Checks.Add("PASS | Culture independent; no source writes or global random consumption; immutable variant view");
        var legacy=new PlanActivityCard();
        JsonUtility.FromJsonOverwrite("{\"description\":\"Original menu\",\"executionDescription\":\"Legacy performing fallback\"}",legacy);
        Require(ActivityExecutionTextResolver.Resolve(legacy,0,1,1)=="Legacy performing fallback","Missing variants lost execution fallback");
        JsonUtility.FromJsonOverwrite("{\"executionDescription\":\"   \",\"executionVariants\":[]}",legacy);
        Require(ActivityExecutionTextResolver.Resolve(legacy,0,1,1)=="Original menu","Legacy single-description fallback failed");
        Require(ActivityExecutionTextResolver.Resolve(null,0,1,1)=="","Null card produced prose");
        Reject<ArgumentOutOfRangeException>(()=>ActivityExecutionTextResolver.Resolve(card,0,0,1),"Zero occurrence");
        Reject<ArgumentOutOfRangeException>(()=>ActivityExecutionTextResolver.Resolve(card,0,1,0),"Zero day");
        Reject<ArgumentOutOfRangeException>(()=>ActivityExecutionTextResolver.Resolve(card,0,-1,1),"Negative occurrence");
        Reject<ArgumentOutOfRangeException>(()=>ActivityExecutionTextResolver.Resolve(card,0,1,-1),"Negative day");
        Checks.Add("PASS | Missing/empty legacy variants and original menu fallback preserved; invalid day/occurrence rejected");
        var catalog=AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
        string catalogBefore=EditorJsonUtility.ToJson(catalog);catalog.Validate();int varied=0;
        foreach(var item in catalog.Cards)
        {
            if(item.ModeId.Value!="WORK" && item.ModeId.Value!="LEARN")continue;
            Require(item.ExecutionVariants.Count==4,"Expected four execution variants: "+item.ActivityId.Value);
            var lines=new HashSet<string>(StringComparer.Ordinal);
            for(int day=1;day<=4;day++)lines.Add(ActivityExecutionTextResolver.Resolve(item,123456789,1,day));
            Require(lines.Count==4,"Authored activity repeats across four days: "+item.ActivityId.Value);varied++;
        }
        Require(varied==20,"Expected eight work and twelve lesson activities");
        Require(EditorJsonUtility.ToJson(catalog)==catalogBefore,"Catalog changed during selection audit");
        Checks.Add("PASS | Twenty real work/lesson activities each supply four distinct daily lines");
        File.WriteAllLines(Evidence+"execution_variety_audit.txt",Checks);
    }
    static void Require(bool value,string reason){if(!value)throw new Exception(reason);}
    static void Reject<T>(Action action,string reason)where T:Exception
    {
        try{action();}catch(T){return;}throw new Exception(reason+" was not rejected");
    }
}
#endif
