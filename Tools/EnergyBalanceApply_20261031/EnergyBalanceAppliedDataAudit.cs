#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;
namespace UDT3.EditorTools
{
    public static class EnergyBalanceAppliedDataAudit
    {
        const string Review="D:/unity/project/UDT3/Review/energy_balance_apply_20261031";
        [Serializable] sealed class Receipt {public string status="RUNNING",failure;public int assertions,cards,oldCostCases;public bool productionData,frozenResume,newDraftAndNextPlan,ownerSaveAccess;}
        static Receipt r;
        static void Need(bool value,string reason){r.assertions++;if(!value)throw new InvalidOperationException(reason);}
        public static void Run()
        {
            r=new Receipt();string directory=null;
            try
            {
                Need(Application.isBatchMode&&Application.companyName=="UDT3_AutomatedAudit"&&Path.GetFullPath(Application.dataPath).Replace('\\','/')=="D:/Temp/UDT3TrustQuestAudit_20261020/Assets","Owned isolated project required");
                var catalog=AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
                var resources=AssetDatabase.LoadAssetAtPath<LifeResourceDefinition>("Assets/_UDT3/Data/System/LifeResources_Prototype.asset");
                resources.Validate(catalog);var policy=resources.CreatePolicy();
                var modes=new[]{"TRAIN_SELF","WORK","LEARN","VISIT","REST_HOME","REST_FRIEND","EXPLORE","REQUEST_WORK"};
                var costs=new[]{22,28,30,12,0,12,38,30};
                var fatigue=new[]{5,0,8,2,-40,-15,12,8};
                foreach(var card in catalog.Cards)
                {
                    int i=Array.IndexOf(modes,card.ModeId.Value);Need(i>=0,"Known mode");
                    var input=resources.Resolve(catalog,card.ActivityId.Value);Need(input.EnergyCost==costs[i],"Card energy "+card.ActivityId.Value);
                    if(card.ModeId.Value!="WORK")Need(input.FatigueDelta==fatigue[i],"Card fatigue "+card.ActivityId.Value);
                    else Need(input.FatigueDelta>=6&&input.FatigueDelta<=10,"Owner work fatigue");
                    r.cards++;
                }
                foreach(var pair in new[]{new[]{0,100},new[]{29,100},new[]{30,80},new[]{59,80},new[]{60,50},new[]{79,50},new[]{80,20},new[]{100,20}})
                    Need(policy.GetEnergyBudget(pair[0])==pair[1],"Budget threshold "+pair[0]);
                int Energy(params string[] ids)=>ids.Sum(id=>resources.Resolve(catalog,id).EnergyCost);
                string work="ACT_WORK_BLACKSMITH_COLD_HORSESHOE_SORT",train="ACT_TRAIN_SELF_STAMINA_BASIC",friend="ACT_REST_FRIEND_URIYA",explore="ACT_EXPLORE_WEST_PASTURE";
                Need(Energy(work,train,train,friend)==84,"Balanced plan must cost84");
                Need(Energy(explore,work,train,friend)==100,"Healthy exploration composition must cost100");
                Need(resources.Resolve(catalog,work).FatigueDelta+2*resources.Resolve(catalog,train).FatigueDelta+resources.Resolve(catalog,friend).FatigueDelta==5,"Balanced fatigue increment5");
                void ConfirmCase(int startFatigue,bool shouldConfirm,params string[] ids)
                {
                    var player=PlayerState.CreateLifeInitialState(120);
                    JsonUtility.FromJsonOverwrite("{\"fatigue\":"+startFatigue+"}",player);
                    var run=RunState.CreateDebugInitialState("EV_CORE_C01","N_C01_OPEN_00",player);
                    Need(run.TryInitializeProgressionProfile(ProgressionProfiles.Current),"Current profile fixture");
                    var calendar=AssetDatabase.LoadAssetAtPath<LifeCalendarDefinition>("Assets/_UDT3/Data/System/LifeCalendar.asset").CreateCalendar();
                    var life=new HalfMonthXpProgression(calendar,player,catalog.IsKnownActivity,
                        id=>ProgressionActivityRules.ResolveGrowth(catalog.FindCard(id),run.ProgressionProfile),
                        StatXpOverflowPolicy.Discard,policy,id=>resources.Resolve(catalog,id));
                    for(int i=0;i<4;i++)Need(life.Plan.TrySetSlot(i,ids[i],out _),"Budget fixture draft");
                    string before=JsonUtility.ToJson(player);
                    Need(life.TryConfirmPlan(out _)==shouldConfirm,"Whole-plan affordability at fatigue"+startFatigue);
                    Need(before==JsonUtility.ToJson(player),"Confirmation or rejection must not spend resources");
                }
                string rest="ACT_REST_HOME",learn="ACT_LEARN_INSTRUCTOR_STAMINA_BASIC";
                ConfirmCase(0,true,work,train,train,friend);
                ConfirmCase(0,true,explore,work,train,friend);
                ConfirmCase(0,false,work,learn,train,train);
                ConfirmCase(30,false,work,train,train,friend);
                ConfirmCase(30,true,work,learn,train,rest);
                ConfirmCase(80,false,train,rest,rest,rest);
                ConfirmCase(80,true,rest,rest,rest,rest);
                var type=typeof(LifeResourceAudit);
                type.GetField("calendar",BindingFlags.NonPublic|BindingFlags.Static).SetValue(null,
                    AssetDatabase.LoadAssetAtPath<LifeCalendarDefinition>("Assets/_UDT3/Data/System/LifeCalendar.asset").CreateCalendar());
                var production=type.GetMethod("AuditProductionData",BindingFlags.NonPublic|BindingFlags.Static);
                var frozen=type.GetMethod("AuditV09CostHandoff",BindingFlags.NonPublic|BindingFlags.Static);
                Need(production!=null&&frozen!=null,"Existing production and frozen-cost regression methods required");
                production.Invoke(null,new object[]{catalog});
                directory=Path.GetFullPath(Path.Combine(Application.temporaryCachePath,"UDT3_EnergyBalanceApply",Guid.NewGuid().ToString("N")));
                Need(directory.StartsWith(Path.GetFullPath(Application.temporaryCachePath)+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase),"Disposable fixture must stay in audit cache");
                Directory.CreateDirectory(directory);
                frozen.Invoke(null,new object[]{catalog,resources,directory});
                r.oldCostCases=3;r.productionData=r.frozenResume=r.newDraftAndNextPlan=true;r.status="PASS";
            }
            catch(Exception e){r.status="FAIL";r.failure=e.ToString();throw;}
            finally
            {
                Directory.CreateDirectory(Review);File.WriteAllText(Review+"/applied-data-audit.json",JsonUtility.ToJson(r,true));
                if(directory!=null&&Directory.Exists(directory)){foreach(var file in Directory.GetFiles(directory))File.Delete(file);Directory.Delete(directory,false);}
            }
        }
    }
}
#endif
