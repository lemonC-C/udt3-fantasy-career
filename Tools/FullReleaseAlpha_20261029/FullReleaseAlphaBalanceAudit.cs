#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;

namespace UDT3.EditorTools
{
    public static class FullReleaseAlphaBalanceAudit
    {
        const string Review="D:/unity/project/UDT3/Review/full_release_alpha_20261029";
        [Serializable] sealed class Activity {public string id,name,mode,owner,requirements;public int xp,energy,gold,fatigue;public List<Grant> grants=new List<Grant>();}
        [Serializable] sealed class Grant {public string stat;public int xp;}
        [Serializable] sealed class Milestone {public int year,gold,fatigue;public string player;}
        [Serializable] sealed class Scenario {public string name;public int slots,substitutions;public List<Milestone> years=new List<Milestone>();}
        [Serializable] sealed class Report {
            public string status="RUNNING",failure;
            public string scope="Actual progression/resource/XP engine, current immutable profile, 7 synthetic policies x480 slots. All activities assumed unlocked; no onboarding trial Gold, Core/season/event/quest XP or affinity, spending on books, absence or encounters. Exploration uses its full24XP allocation ceiling, not measured discovery income. These are controlled supply models, not observed player runs or full-content approval.";
            public string growthProfile;public int xpToMaximum;
            public List<Activity> activities=new List<Activity>();public List<Scenario> scenarios=new List<Scenario>();
        }
        public static void Execute()
        {
            if(!Application.isBatchMode||Application.companyName!="UDT3_AutomatedAudit")throw new InvalidOperationException("Isolated balance audit required.");
            var report=new Report{growthProfile=ProgressionProfiles.Current.Id,xpToMaximum=ProgressionProfiles.Current.XpToMaximum};
            try{
                var catalog=AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
                var resources=AssetDatabase.LoadAssetAtPath<LifeResourceDefinition>("Assets/_UDT3/Data/System/LifeResources_Prototype.asset");
                var calendar=AssetDatabase.LoadAssetAtPath<LifeCalendarDefinition>("Assets/_UDT3/Data/System/LifeCalendar.asset");
                catalog.Validate();
                foreach(var card in catalog.Cards){
                    var cost=resources.Resolve(catalog,card.ActivityId.Value);var xp=ProgressionActivityRules.ResolveGrowth(card,ProgressionProfiles.Current);
                    var row=new Activity{id=card.ActivityId.Value,name=card.DisplayName,mode=card.ModeId.Value,owner=card.OwnerNpcId.Value,requirements=card.LockReason,
                        xp=xp.TotalXp,energy=cost.EnergyCost,gold=cost.GoldDeltaBase,fatigue=cost.FatigueDelta};
                    foreach(var grant in xp.XpGrants)row.grants.Add(new Grant{stat=grant.StatId,xp=grant.Xp});report.activities.Add(row);
                }
                string work="ACT_WORK_BLACKSMITH_COLD_HORSESHOE_SORT",rest="ACT_REST_HOME";
                string[] train=catalog.Cards.Where(c=>c.ModeId.Value=="TRAIN_SELF").Select(c=>c.ActivityId.Value).ToArray();
                string learn=catalog.Cards.First(c=>c.ModeId.Value=="LEARN"&&c.OwnerNpcId.Value=="NPC_INSTRUCTOR").ActivityId.Value;
                string[] visits=catalog.Cards.Where(c=>c.ModeId.Value=="VISIT").Select(c=>c.ActivityId.Value).ToArray();
                for(int policy=0;policy<7;policy++){
                    var row=new Scenario{name=new[]{"균형","수련 중심","일 중심","배움 투자","관계 중심","탐방 할당상한","휴식 위주"}[policy]};
                    var initialRun=RunState.CreateDebugInitialState("EV_CORE_C01","N_C01_OPEN_00",PlayerState.CreateLifeInitialState(0));if(!initialRun.TryInitializeProgressionProfile(ProgressionProfiles.Current))throw new Exception("Profile bind.");var player=initialRun.PlayerState;
                    Func<string,ActivityGrowthInput> growth=id=>ProgressionActivityRules.ResolveGrowth(catalog.FindCard(id),player.GrowthProfile);
                    var progress=new HalfMonthXpProgression(calendar.CreateCalendar(),player,catalog.IsKnownActivity,growth,StatXpOverflowPolicy.Discard,resources.CreatePolicy(),id=>resources.Resolve(catalog,id));
                    for(int half=0;half<120;half++){
                        string[] desired=policy==0?new[]{work,train[half%train.Length],FriendRestPresentation.UriyaActivityId,rest}:
                            policy==1?new[]{train[half%train.Length],train[(half+1)%train.Length],train[(half+2)%train.Length],rest}:
                            policy==2?new[]{work,work,work,rest}:policy==3?new[]{work,work,learn,rest}:
                            policy==4?new[]{visits[half%visits.Length],FriendRestPresentation.DeborahActivityId,FriendRestPresentation.TimothyActivityId,rest}:
                            policy==5?new[]{ExplorationXpOutcomeState.ActivityId,work,train[half%train.Length],rest}:new[]{rest,rest,rest,rest};
                        for(int slot=0;slot<4;slot++)if(!progress.Plan.TrySetSlot(slot,desired[slot],out _))throw new Exception("Model draft.");
                        if(!progress.TryPreviewResourcePlan(out _,out _)){
                            // Preserve the four-slot limit: finance an unaffordable lesson/friend
                            // by replacing that activity, never by adding a fifth action.
                            for(int slot=0;slot<4;slot++){
                                var card=catalog.FindCard(progress.Plan.GetSlot(slot));
                                if(resources.Resolve(catalog,card.ActivityId.Value).GoldDeltaBase<0){progress.Plan.TrySetSlot(slot,work,out _);row.substitutions++;}
                            }
                        }
                        if(!progress.TryPreviewResourcePlan(out _,out _)){
                            for(int slot=3;slot>=0;slot--){progress.Plan.TrySetSlot(slot,rest,out _);row.substitutions++;if(progress.TryPreviewResourcePlan(out _,out _))break;}
                        }
                        if(!progress.TryConfirmPlan(out var failure))throw new Exception(row.name+" half"+half+" confirm "+failure);
                        for(int slot=0;slot<4;slot++){
                            if(!progress.TryApplySlot(progress.Plan,slot,out _,out failure))throw new Exception("Model apply "+failure);
                            if(progress.TryApplySlot(progress.Plan,slot,out _,out _))throw new Exception("Duplicate model reward accepted.");row.slots++;
                        }
                        if((half+1)%24==0)row.years.Add(new Milestone{year=(half+1)/24,gold=player.Gold,fatigue=player.Fatigue,player=JsonUtility.ToJson(player)});
                        if(half<119&&!progress.TryStartNextPlan(progress.Plan,out _))throw new Exception("Model calendar.");
                    }
                    report.scenarios.Add(row);
                }
                report.status="PASS";
            }catch(Exception e){report.status="FAIL";report.failure=e.ToString();throw;}
            finally{File.WriteAllText(Review+"/balance-models.json",JsonUtility.ToJson(report,true));}
        }
    }
}
#endif
