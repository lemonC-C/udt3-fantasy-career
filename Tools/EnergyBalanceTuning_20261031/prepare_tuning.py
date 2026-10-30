from pathlib import Path
import hashlib,re,shutil,uuid
ROOT=Path('D:/unity/project/UDT3/UDT3'); CLONE=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
HERE=Path(__file__).resolve().parent; OUT=Path('D:/unity/project/UDT3/Review/energy_balance_tuning_20261031')
def main():
    OUT.mkdir(parents=True,exist_ok=True)
    for p in (ROOT/'Assets/_UDT3/Scripts').rglob('*'):
        if p.is_file():
            dest=CLONE/p.relative_to(ROOT);dest.parent.mkdir(parents=True,exist_ok=True)
            if not dest.exists() or hashlib.sha256(p.read_bytes()).digest()!=hashlib.sha256(dest.read_bytes()).digest():shutil.copy2(p,dest)
    source=(ROOT/'Tools/FirstYearBalance_20261031/FirstYearBalanceAudit.cs').read_text(encoding='utf-8-sig')
    source=source.replace('FirstYearBalanceAudit','EnergyBalanceTuningAudit').replace('D:/unity/project/UDT3/Review/first_year_balance_20261031',OUT.as_posix())
    source=re.sub(r'resources\.Resolve\(catalog,([^\)]+)\)',r'Resolve(\1)',source)
    source=source.replace('public string id,name,preset,scope;', 'public string id,name,preset,scope,variant;')
    source=source.replace('public int half,budget,startGold,reservedGold,energy,unusedEnergy;', 'public int half,budget,startGold,reservedGold,energy,unusedEnergy,requestedEnergy; public bool requestedOverBudget;')
    source=source.replace('public string status="RUNNING",failure,createdUtc,growthProfile,definitionHash,seedFile;', 'public Tuning tuning; public string status="RUNNING",failure,createdUtc,growthProfile,definitionHash,seedFile;')
    source=source.replace('id="p"+preset+', 'variant=active.id,id="p"+preset+')
    source=source.replace('energy=plan.Sum(id=>Resolve(id).EnergyCost),activities=plan.ToList()', 'energy=plan.Sum(id=>Resolve(id).EnergyCost),requestedEnergy=lastRequestedEnergy,requestedOverBudget=lastRequestedEnergy>progress.ResourceBudgetLimit,activities=plan.ToList()')
    marker='            bool buyBooks=(preset==1||preset==2||preset==5)'
    assert marker in source
    source=source.replace(marker,'            lastRequestedEnergy=modes.Sum(m=>active.costs[Array.IndexOf(ModeIds,m)]);\n'+marker)
    start=source.index('        public static void Execute()')
    end=source.index('        static Scenario Simulate(',start)
    driver=r'''
        [Serializable] public sealed class Tuning {public string id,name;public int[] costs;public bool pressure;}
        [Serializable] public sealed class VariantReceipt {public string id,status,path;public int scenarios,assertions;}
        [Serializable] public sealed class Suite {public string status="RUNNING",failure;public bool productionChanged,ownerSaveAccess;public List<VariantReceipt> variants=new List<VariantReceipt>();}
        static readonly string[] ModeIds={"TRAIN_SELF","WORK","LEARN","VISIT","REST_HOME","REST_FRIEND","EXPLORE","REQUEST_WORK"};
        static readonly int[] CurrentCosts={18,23,24,10,0,8,32,24}, ACosts={22,28,30,12,0,12,40,30}, BCosts={26,30,32,14,0,14,42,32};
        static readonly Tuning[] Tunings={
            new Tuning{id="current",name="현행",costs=CurrentCosts},
            new Tuning{id="energy_A",name="기력 A",costs=ACosts},
            new Tuning{id="energy_B",name="기력 B",costs=BCosts},
            new Tuning{id="fatigue_only",name="피로 P",costs=CurrentCosts,pressure=true},
            new Tuning{id="A_plus_fatigue",name="기력 A + 피로 P",costs=ACosts,pressure=true},
            new Tuning{id="B_plus_fatigue",name="기력 B + 피로 P",costs=BCosts,pressure=true},
            new Tuning{id="A_refined",name="기력 A·탐방38 + 피로 P",costs=new[]{22,28,30,12,0,12,38,30},pressure=true}
        };
        static Tuning active;static int lastRequestedEnergy;
        static ActivityResourceInput Resolve(string id)
        {
            var original=resources.Resolve(catalog,id);string mode=catalog.FindCard(id).ModeId.Value;
            int index=Array.IndexOf(ModeIds,mode);Need(index>=0,"Unknown activity mode in tuning");
            int fatigue=original.FatigueDelta;
            if(active.pressure)switch(mode){case "TRAIN_SELF":fatigue=5;break;case "WORK":fatigue+=2;break;case "LEARN":fatigue=8;break;
                case "VISIT":fatigue=2;break;case "REST_HOME":fatigue=-40;break;case "REST_FRIEND":fatigue=-15;break;
                case "EXPLORE":fatigue=12;break;case "REQUEST_WORK":fatigue=8;break;}
            return new ActivityResourceInput(id,original.GoldDeltaBase,active.costs[index],fatigue,original.IsWage,original.EfficiencyStatId,original.WageBonusPercent);
        }
        public static void Execute()
        {
            var suite=new Suite();int exit=1;
            bool refinedOnly=Array.IndexOf(Environment.GetCommandLineArgs(),"-udt3EnergyRefined")>=0;
            string suitePath=Review+(refinedOnly?"/refined_suite.json":"/suite.json");
            try{
                Need(Application.isBatchMode&&Path.GetFullPath(Application.dataPath).Replace('\\','/')=="D:/Temp/UDT3TrustQuestAudit_20261020/Assets"&&Application.companyName=="UDT3_AutomatedAudit","Isolated clone required");
                calendar=AssetDatabase.LoadAssetAtPath<LifeCalendarDefinition>("Assets/_UDT3/Data/System/LifeCalendar.asset").CreateCalendar();
                catalog=AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
                resources=AssetDatabase.LoadAssetAtPath<LifeResourceDefinition>("Assets/_UDT3/Data/System/LifeResources_Prototype.asset");
                policy=resources.CreatePolicy();catalog.Validate();resources.Validate(catalog);
                books=VisitPurchaseDefinition.FromJson(UnityEngine.Resources.Load<TextAsset>("VisitPurchases/Books").text);
                dialogues=UnityEngine.Resources.LoadAll<TextAsset>("RoutineDialogues").Select(t=>RoutineDialogueDefinition.FromJson(t.text)).ToList();
                foreach(var entry in RoutineDialogueProductionCatalog.Entries){var d=RoutineDialogueDefinition.FromJson(UnityEngine.Resources.Load<TextAsset>(entry.Resource).text);if(!dialogues.Any(x=>x.SceneId==d.SceneId))dialogues.Add(d);}
                const string seedFile="D:/unity/project/UDT3/Review/first_year_balance_20261031/actual-tutorial-seed.json";
                string seed=File.ReadAllText(seedFile);Need(RunStateJsonSerializer.TryDeserialize(seed,out var initial),"Actual tutorial seed invalid");
                Need(initial.HalfMonthIndex==2&&initial.ValidateProgressionProfile(),"Expected actual eight-slot seed");
                string[] names={"균형·혼자휴식", "균형·친구회복", "수련 집중", "일 집중", "배움 투자", "관계 중심", "탐방 포함", "휴식 위주", "수입·성장 병행", "균형·친구회복(책 없음)", "친구휴식 반복", "균형·혼자회복(동일3활동)"};
                foreach(var tuning in Tunings.Where(t=>refinedOnly?t.id=="A_refined":t.id!="A_refined")){
                    active=tuning;int firstCheck=checks;
                    var report=new Report{createdUtc=DateTime.UtcNow.ToString("o"),seedFile=seedFile,tuning=tuning,
                        growthProfile=initial.ProgressionProfile.Id,definitionHash=initial.ProgressionProfile.DefinitionHash,xpToMaximum=initial.ProgressionProfile.XpToMaximum};
                    report.scope+=" Hypothetical resource-input overlay for April-February only; source definitions, XP grants, prices, fatigue budgets, calendar, unlock rules and saves remain unchanged. Chosen-plan repairs are a declared greedy policy, not global player optimization.";
                    foreach(var c in catalog.Cards)report.activities.Add(new Activity{id=c.ActivityId.Value,name=c.DisplayName,mode=c.ModeId.Value,owner=c.OwnerNpcId.Value,
                        requirement=c.RequirementKind.ToString(),evidence=c.RequiredEvidenceId.Value,lockReason=c.LockReason,requiredStage=c.RequiredRelationStage,requiredStars=c.RequiredTrustStars,familiarityGain=c.FamiliarityGain,
                        availableAtSeed=Gate(initial,2,c),selectableNewPlan=c.ActivityId.Value!=FriendRestPresentation.ActivityId,
                        resource=Input(Resolve(c.ActivityId.Value)),grants=Grants(ProgressionActivityRules.ResolveGrowth(c,initial.ProgressionProfile))});
                    foreach(int preset in Enumerable.Range(0,names.Length))foreach(bool birthday in new[]{false,true}){
                        foreach(int outcome in preset==6?new[]{0,12,24}:new[]{0})report.scenarios.Add(Simulate(seed,preset,names[preset],outcome,birthday));
                    }
                    report.status="PASS";report.assertions=checks-firstCheck;
                    string path=Review+"/variant_models_"+tuning.id+".json";File.WriteAllText(path,JsonUtility.ToJson(report,true));
                    suite.variants.Add(new VariantReceipt{id=tuning.id,status=report.status,path=path,scenarios=report.scenarios.Count,assertions=report.assertions});
                    File.WriteAllText(suitePath,JsonUtility.ToJson(suite,true));
                    report=null;GC.Collect();
                }
                suite.status="PASS";exit=0;
            }catch(Exception error){suite.status="FAIL";suite.failure=error.ToString();Debug.LogException(error);}
            finally{File.WriteAllText(suitePath,JsonUtility.ToJson(suite,true));EditorApplication.Exit(exit);}
        }
'''
    source=source[:start]+driver+source[end:]
    assert source.count('resources.Resolve(catalog,')==1
    assert 'requestedEnergy=lastRequestedEnergy' in source and 'variant=active.id' in source
    target=CLONE/'Assets/_UDT3/Scripts/Editor/EnergyBalanceTuningAudit.cs'
    target.write_text(source,encoding='utf-8',newline='\n')
    meta=Path(str(target)+'.meta')
    if not meta.exists():meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid5(uuid.NAMESPACE_URL,'udt3-energy-balance-20261031').hex+'\n',encoding='utf-8')
    (HERE/'Executed').mkdir(exist_ok=True);shutil.copy2(target,HERE/'Executed'/target.name)
    print('Prepared isolated resource-overlay experiments; no production data changed.')
if __name__=='__main__':main()
