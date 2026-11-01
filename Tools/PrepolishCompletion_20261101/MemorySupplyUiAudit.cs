#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UDT3.Core;
using UDT3.DebugTools;
using UDT3.Runtime;
using UDT3.State;
using UDT3.UI;
namespace UDT3.EditorTools
{
    // Two declared domain fixtures; real production template, reader, OnGUI and queue preflights.
    [InitializeOnLoad] public static class MemorySupplyUiAudit
    {
        const string Key="UDT3.MemorySupplyUi.",Root="D:/unity/project/UDT3/Review/prepolish_completion_20261101";
        static readonly BindingFlags Flags=BindingFlags.Instance|BindingFlags.NonPublic;
        static HalfMonthPlanPlayTest ui;static EditorWindow game;static int stage,draw,knownDraw;static double due;static string pageKey="";
        static bool Active=>SessionState.GetBool(Key+"Active",false);
        static int Case{get=>SessionState.GetInt(Key+"Case",0);set=>SessionState.SetInt(Key+"Case",value);}
        [Serializable]sealed class PixelProof
        {
            public string image;public int width,height,brightPixels,totalPixels,minimumChannel,maximumChannel;
            public double nonBlackPercent;public bool nonBlack;
        }
        [Serializable]sealed class Report
        {
            public string status,error,scope;public int checks,cases,screenshots;public bool ownerSaveAccess,productionWritten,nativeOnGUI;
            public bool activityQueuePreflight,resultQueuePreflight,queuedOwnedAck,restartBoundaryBlocked,npcThreeLines,abilityResult,apiAndOnGuiPass,visualPass,fixtureCurtainsReleased;
            public List<PixelProof> pixelProofs=new List<PixelProof>();
            public List<string> images=new List<string>();
        }
        static MemorySupplyUiAudit(){if(Active)Attach();}
        public static void Execute()
        {
            Need(Application.dataPath.Replace('\\','/')=="D:/Temp/UDT3TrustQuestAudit_20261020/Assets"&&Application.companyName=="UDT3_AutomatedAudit"&&Application.productName=="C02ResponsibilityConfirm","Exact owned clone required");
            Need(!EditorApplication.isPlayingOrWillChangePlaymode&&!Active,"Edit mode required");
            Need(SystemInfo.graphicsDeviceType!=UnityEngine.Rendering.GraphicsDeviceType.Null,"GUI rendering required; no -nographics");
            foreach(string file in new[]{"npc-before.json","ability-before.json","ability-after.json"})Need(File.Exists(Root+"/memory-ui-fixtures/"+file),"Actual domain fixture missing: "+file);
            SessionState.SetBool(Key+"OldFull",GameReleaseProfile.IsFullAlpha);SessionState.SetBool(GameReleaseProfile.EditorSelectionKey,true);
            SessionState.SetBool(Key+"OldPlay",EditorSettings.enterPlayModeOptionsEnabled);EditorSettings.enterPlayModeOptionsEnabled=false;
            string folder=Root+"/memory-native-ui-"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");Directory.CreateDirectory(folder);
            SessionState.SetString(Key+"Output",folder);SessionState.SetString(Key+"Error","");SessionState.SetString(Key+"Capture","");
            SessionState.SetInt(Key+"Checks",0);SessionState.SetInt(Key+"Captures",0);SessionState.SetInt(Key+"Lines",0);
            foreach(string flag in new[]{"ActivityPreflight","ResultPreflight","OwnedAck","RestartBlocked","AbilityResult","ActionRan","CurtainsReleased"})SessionState.SetBool(Key+flag,false);
            foreach(string name in new[]{"npc-memory-dialogue","npc-memory-result","ability-memory-result"})SessionState.SetString(Key+"Pixel."+name,"");
            EditorSceneManager.OpenScene(FlowSceneController.ScenePath(GameFlowScreen.Life),OpenSceneMode.Single);
            foreach(var flow in UnityEngine.Object.FindObjectsByType<FlowSceneController>(FindObjectsInactive.Include))flow.enabled=false;
            foreach(var life in UnityEngine.Object.FindObjectsByType<HalfMonthPlanPlayTest>(FindObjectsInactive.Include)){Set(life,"persistLifeProgress",false);Set(life,"requireChiefOnboarding",false);life.gameObject.SetActive(false);}
            game=EditorWindow.GetWindow(typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView"));game.position=new Rect(70,50,1280,800);game.Show();game.Focus();
            Case=0;SessionState.SetFloat(Key+"Deadline",(float)EditorApplication.timeSinceStartup+300);SessionState.SetBool(Key+"Active",true);Attach();EditorApplication.EnterPlaymode();
        }
        static void Attach(){EditorApplication.update-=Tick;EditorApplication.update+=Tick;Application.logMessageReceived-=Log;Application.logMessageReceived+=Log;}
        static void Log(string text,string stack,LogType type){if(Active&&(type==LogType.Error||type==LogType.Exception||type==LogType.Assert))SessionState.SetString(Key+"Error",text+"\n"+stack);}
        static void Need(bool yes,string message){SessionState.SetInt(Key+"Checks",SessionState.GetInt(Key+"Checks",0)+1);if(!yes)throw new InvalidOperationException(message);}
        static void Tick()
        {
            if(!Active)return;
            try
            {
                Need(EditorApplication.timeSinceStartup<SessionState.GetFloat(Key+"Deadline",0),"Memory UI timeout stage"+stage);
                Need(string.IsNullOrEmpty(SessionState.GetString(Key+"Error","")),SessionState.GetString(Key+"Error",""));EditorApplication.QueuePlayerLoopUpdate();
                if(Case>=2){if(!EditorApplication.isPlayingOrWillChangePlaymode)Finish(true,"");return;}
                if(!EditorApplication.isPlaying)return;
                if(ui==null){Spawn();return;}
                ui.GetComponentInParent<FlowSceneController>()?.ApplyPresentation();if(ui.DrawCount<2||Time.realtimeSinceStartupAsDouble<due)return;
                Need(!ui.PersistenceEnabled&&!ui.IsSaveBlocked,"Fixture may not use Owner persistence or blocked UI");
                if(stage==0){Bind(Load(Case==0?"npc-before":"ability-before"));draw=ui.DrawCount;stage=1;return;}
                if(ui.DrawCount<=draw+1||ui.IsScreenTransitioning)return;
                if(Case==0)Npc();else Ability();
            }
            catch(Exception e){Finish(false,e.ToString());}
        }
        static void Spawn()
        {
            var template=Resources.FindObjectsOfTypeAll<HalfMonthPlanPlayTest>().FirstOrDefault(x=>x.gameObject.scene.IsValid()&&x.name!="Memory native UI fixture");
            Need(template!=null,"Production life template missing");ui=UnityEngine.Object.Instantiate(template,template.transform.parent);ui.name="Memory native UI fixture";
            Set(ui,"persistLifeProgress",false);Set(ui,"requireChiefOnboarding",false);ui.gameObject.SetActive(true);if(ui.CoreHost!=null)ui.CoreHost.enabled=false;
            var flow=ui.GetComponentInParent<FlowSceneController>();if(flow!=null){var session=FlowSession.Get();session.masterVolume=0;session.effectsVolume=0;Set(flow,"activeLife",ui);Set(flow,"session",session);}
            ReleaseFixtureEntranceCurtains();due=Time.realtimeSinceStartupAsDouble+.5;stage=0;
        }
        static void ReleaseFixtureEntranceCurtains()
        {
            // This harness disables the normal scene-entry owner. Explicitly release its retained black cover.
            // Only the fixture prelude is changed; production scenes and the actual memory actions remain unchanged.
            SceneFlowCurtain.Get().Cancel();FlowScreenFade.Get().Reveal();
            Need(SceneFlowCurtain.Get().Alpha<=.005f&&!SceneFlowCurtain.Get().IsAnimating&&FlowScreenFade.Get().Opacity<=.005f,"Fixture entrance curtain did not clear");
            SessionState.SetBool(Key+"CurtainsReleased",true);
        }
        static RunState Load(string name)
        {
            Need(RunStateJsonSerializer.TryDeserialize(File.ReadAllText(Root+"/memory-ui-fixtures/"+name+".json"),out var run)&&run.TryUpgradeLegacyVersion(),"Validated actual memory fixture "+name);
            Need(FullGameMemorySupply.ValidateState(run,out var why),"Actual memory source: "+why);return run;
        }
        static void Bind(RunState run)
        {
            ui.StopAllCoroutines();Call("ResetMemorySupplyPresentation");Call("ReleaseFullStoryReader");Set(ui,"fullStoryFading",false);Set(ui,"localPresentationBusy",false);Set(ui,"localBlackAlpha",0f);
            var resources=AssetDatabase.LoadAssetAtPath<LifeResourceDefinition>("Assets/_UDT3/Data/System/LifeResources_Prototype.asset");var cal=new LifeCalendar(3,5,4);
            Need(CoreXpPlanBaseline.TryCreate(run,run.LifeProgress,run.PlayerState,out var baseline,out var why),"Actual life baseline: "+why);
            Need(HalfMonthXpProgression.TryRestore(cal,run.PlayerState,ui.Catalog.IsKnownActivity,id=>ProgressionActivityRules.ResolveGrowth(ui.Catalog.FindCard(id),run.ProgressionProfile),
                StatXpOverflowPolicy.Discard,run.LifeProgress,resources.CreatePolicy(),id=>resources.Resolve(ui.Catalog,id),out var progress,out why,LifeResourceCheckpoint.AllowsCoreResourceChanges(run,run.LifeProgress),baseline),"Actual paid life restore: "+why);
            // Explicit presentation-only fixture premises. This is not a claim that guided onboarding was played.
            foreach(string tag in new[]{HalfMonthPlanPlayTest.ChiefOnboardingCompleteTag,HalfMonthPlanPlayTest.ChiefFirstGuideCompleteTag,HalfMonthPlanPlayTest.ChiefSecondGuideCompleteTag,HalfMonthPlanPlayTest.ChiefFreeGuideAcknowledgedTag,HalfMonthPlanPlayTest.MemoryGuideCompleteTag})run.MemoryState.SetGlobalTag(new StableId(tag),true,out _);
            Set(ui,"lifeRunState",run);Set(ui,"progression",progress);Set(ui,"configuredResources",resources.CreatePolicy());Set(ui,"saveBlocked",false);Set(ui,"loadBlocked",false);Call("ResetEditingUi");
            Set(ui,"currentScreen",PlanScreen.Results);Set(ui,"resultActivitySlot",progress.Settlement.NextSlotIndex-1);Set(ui,"visualPlan",progress.Plan);Set(ui,"visualReceiptCount",progress.Settlement.Receipts.Count);
            Set(ui,"growthAnimationStart",Time.realtimeSinceStartupAsDouble-100);Set(ui,"activityPresentationStart",-1d);Set(ui,"activityDayLastTick",-1d);
            Set(ui,"homePresentationStart",-1d);Set(ui,"visitResultFadeStart",-1d);Set(ui,"localPresentationBusy",false);Set(ui,"menuEntering",false);Set(ui,"localBlackAlpha",0f);Set(ui,"menuPresentationAlpha",1f);Set(ui,"lifePresentationStarted",true);
            ReleaseFixtureEntranceCurtains();pageKey="";knownDraw=ui.DrawCount;due=Time.realtimeSinceStartupAsDouble+.25;
        }
        static void Npc()
        {
            if(stage==1)
            {
                Need(ui.CanAdvanceActivity,"Actual Next must be enabled on third paid source");Need(ui.LifeRunState.MemoryCards.Entries.Count==0&&ui.LifeRunState.TrustQuests.PendingMemoryCardClaims.Count==2,"Two vested claims before NPC scene");
                SessionState.SetBool(Key+"ActionRan",false);Queue("QueueActivityResult",()=>SessionState.SetBool(Key+"ActionRan",true));stage=2;draw=ui.DrawCount;return;
            }
            if(stage==2)
            {
                Need(ui.IsMemorySupplyPresentation&&!SessionState.GetBool(Key+"ActionRan",false),"QueueActivityResult skipped memory preflight");
                SessionState.SetBool(Key+"ActivityPreflight",true);
                if(ui.IsMemorySupplyResult){Need(SessionState.GetInt(Key+"Lines",0)==3,"NPC scene did not display three actual lines");stage=3;draw=ui.DrawCount;return;}
                var reader=ui.GetComponentInChildren<PrologueScreenView>(true);if(reader==null||reader.IsPageTransitioning)return;
                string key=ui.MemorySupplyPresentationKey;
                if(pageKey!=key){pageKey=key;knownDraw=ui.DrawCount;return;}
                if(ui.DrawCount<=knownDraw+1)return;ui.RevealMemorySupplyText();if(!reader.TextComplete||string.IsNullOrEmpty(ui.MemorySupplyPresentedText))return;
                Need(ui.LifeRunState.MemoryCards.Entries.Count==0,"NPC entitlement captured before its scene finished");
                if(key.EndsWith(":1",StringComparison.Ordinal)&&!Capture("npc-memory-dialogue"))return;
                Need(ui.AdvanceMemorySupplyScene(),"Actual NPC reader advance");SessionState.SetInt(Key+"Lines",SessionState.GetInt(Key+"Lines",0)+1);draw=ui.DrawCount;return;
            }
            if(stage==3)
            {
                Need(ui.IsMemorySupplyResult&&ui.LifeRunState.MemoryCards.Entries.Count==1&&ui.LifeRunState.MemoryCards.EquippedCardIds.All(string.IsNullOrEmpty),"NPC one card and no auto-equipment");
                Need(FullGameMemorySupply.GetNextNpcBeat(ui.LifeRunState)!=null,"Second vested claim must remain queued");if(!Capture("npc-memory-result"))return;
                QueueOwned(()=>{Need(ui.AcknowledgeMemorySupplyResult(),"Queued NPC result ACK");SessionState.SetBool(Key+"OwnedAck",true);});stage=4;draw=ui.DrawCount;return;
            }
            if(stage==4)
            {
                Need(!ui.IsMemorySupplyPresentation&&SessionState.GetBool(Key+"OwnedAck",false),"Owned ACK queue was dropped while story input is locked");
                RunState loaded=null;Need(RunStateJsonSerializer.TrySerialize(ui.LifeRunState,out var json)&&RunStateJsonSerializer.TryDeserialize(json,out loaded)&&loaded.TryUpgradeLegacyVersion(),"NPC acquisition + durable boundary restart");
                File.WriteAllText(SessionState.GetString(Key+"Output","")+"/npc-after-ack.json",json);Bind(loaded);stage=5;draw=ui.DrawCount;return;
            }
            if(stage==5)
            {
                Need(!ui.IsMemorySupplyPresentation&&FullGameMemorySupply.GetNextNpcBeat(ui.LifeRunState)!=null,"Restart must retain the second entitlement");
                Need(ui.TryOpenMemorySupplyAtBoundary(out bool opened,out var reason)&&!opened,"Same paid result boundary reopened second memory: "+reason);
                Need(ui.LifeRunState.MemoryCards.Entries.Count==1,"Restart duplicated first memory");SessionState.SetBool(Key+"RestartBlocked",true);
                SessionState.SetBool(Key+"ActionRan",false);Queue("QueueResultProgress",()=>SessionState.SetBool(Key+"ActionRan",true));stage=6;draw=ui.DrawCount;return;
            }
            if(stage==6)
            {
                if(!SessionState.GetBool(Key+"ActionRan",false))return;
                Need(!ui.IsMemorySupplyPresentation&&ui.LifeRunState.MemoryCards.Entries.Count==1,"Consumed boundary preflight changed memory");
                SessionState.SetBool(Key+"ResultPreflight",true);Next();
            }
        }
        static void Ability()
        {
            if(stage==1)
            {
                Need(ui.IsResultReviewComplete&&ui.LifeRunState.MemoryCards.Entries.Count==0,"Complete actual activity result before ability acquisition");
                SessionState.SetBool(Key+"ActionRan",false);Queue("QueueResultProgress",()=>SessionState.SetBool(Key+"ActionRan",true));stage=2;draw=ui.DrawCount;return;
            }
            if(stage==2)
            {
                Need(ui.IsMemorySupplyResult&&!SessionState.GetBool(Key+"ActionRan",false),"QueueResultProgress did not intercept qualified ability");
                var expected=Load("ability-after").MemoryCards.Entries.Single();var own=ui.LifeRunState.MemoryCards.Entries.Single();
                Need(own.CardId==expected.CardId&&own.RouteId==expected.RouteId&&own.CompletionEvidenceId==expected.CompletionEvidenceId&&own.Imprint.Total==5,"Native acquisition differs from actual domain source fixture");
                Need(ui.LifeRunState.MemoryCards.EquippedCardIds.All(string.IsNullOrEmpty),"Ability auto-equipped");if(!Capture("ability-memory-result"))return;
                SessionState.SetBool(Key+"AbilityResult",true);QueueOwned(()=>Need(ui.AcknowledgeMemorySupplyResult(),"Queued ability ACK"));stage=3;draw=ui.DrawCount;return;
            }
            if(stage==3)
            {
                Need(!ui.IsMemorySupplyPresentation,"Ability ACK not consumed by OnGUI");RunState loaded=null;Need(RunStateJsonSerializer.TrySerialize(ui.LifeRunState,out var json)&&RunStateJsonSerializer.TryDeserialize(json,out loaded)&&loaded.TryUpgradeLegacyVersion(),"Ability UI whole-state restart");Bind(loaded);stage=4;draw=ui.DrawCount;return;
            }
            if(stage==4)
            {
                Need(ui.TryOpenMemorySupplyAtBoundary(out bool opened,out var why)&&!opened&&ui.LifeRunState.MemoryCards.Entries.Count==1,"Ability result replay after restart: "+why);Next();
            }
        }
        static void Queue(string method,Action action)
        {
            Need(typeof(HalfMonthPlanPlayTest).GetField("pendingUiAction",Flags).GetValue(ui)==null,"Prior GUI action still queued");
            typeof(HalfMonthPlanPlayTest).GetMethod(method,Flags).Invoke(ui,new object[]{action});
            Need(typeof(HalfMonthPlanPlayTest).GetField("pendingUiAction",Flags).GetValue(ui)!=null,"Actual "+method+" preflight rejected before queue");
        }
        static void QueueOwned(Action action)=>Queue("QueueOwnedStoryAction",action);
        static bool Capture(string name)
        {
            string path=SessionState.GetString(Key+"Output","")+"/"+name+".png";
            if(SceneFlowCurtain.Get().IsAnimating||SceneFlowCurtain.Get().Alpha>.005f||FlowScreenFade.Get().IsBusy||FlowScreenFade.Get().Opacity>.005f)return false;
            if(SessionState.GetString(Key+"Capture","")!=name){SessionState.SetString(Key+"Capture",name);ScreenCapture.CaptureScreenshot(path);return false;}
            if(!File.Exists(path))return false;byte[] bytes;try{bytes=File.ReadAllBytes(path);}catch(IOException){return false;}if(bytes.Length<4000)return false;
            int end=bytes.Length-8;if(bytes[end]!=73||bytes[end+1]!=69||bytes[end+2]!=78||bytes[end+3]!=68)return false; // Wait for a complete IEND chunk.
            var proof=InspectPng(path,bytes);
            Need(proof.nonBlack,"Captured PNG is black/blank: "+name+" bright="+proof.nonBlackPercent.ToString("F3")+"% range="+proof.minimumChannel+".."+proof.maximumChannel);
            SessionState.SetString(Key+"Pixel."+name,JsonUtility.ToJson(proof));
            SessionState.SetInt(Key+"Captures",SessionState.GetInt(Key+"Captures",0)+1);return true;
        }
        static PixelProof InspectPng(string path,byte[] bytes)
        {
            var texture=new Texture2D(2,2,TextureFormat.RGBA32,false);
            try
            {
                if(!ImageConversion.LoadImage(texture,bytes))throw new InvalidOperationException("PNG decode failed: "+path);
                var pixels=texture.GetPixels32();int bright=0,minimum=255,maximum=0;
                foreach(var pixel in pixels)
                {
                    int high=Math.Max(pixel.r,Math.Max(pixel.g,pixel.b));int low=Math.Min(pixel.r,Math.Min(pixel.g,pixel.b));
                    minimum=Math.Min(minimum,low);maximum=Math.Max(maximum,high);if(pixel.a>0&&high>24)bright++;
                }
                double percent=pixels.Length==0?0:bright*100d/pixels.Length;
                return new PixelProof{image=Path.GetFileName(path),width=texture.width,height=texture.height,brightPixels=bright,totalPixels=pixels.Length,
                    minimumChannel=minimum,maximumChannel=maximum,nonBlackPercent=percent,
                    nonBlack=texture.width>=640&&texture.height>=360&&percent>=1&&maximum-minimum>=16};
            }
            finally{UnityEngine.Object.DestroyImmediate(texture);}
        }
        static void Next(){Case++;stage=0;draw=ui.DrawCount;SessionState.SetString(Key+"Capture","");if(Case>=2)EditorApplication.ExitPlaymode();else due=Time.realtimeSinceStartupAsDouble+.25;}
        static void Set(object target,string name,object value){var f=target.GetType().GetField(name,Flags);Need(f!=null,"Production fixture field "+name);f.SetValue(target,value);}
        static void Call(string name){var m=typeof(HalfMonthPlanPlayTest).GetMethod(name,Flags);Need(m!=null,"Production fixture method "+name);m.Invoke(ui,null);}
        static void Finish(bool pass,string error)
        {
            pass&=Case==2&&SessionState.GetInt(Key+"Captures",0)==3;
            var r=new Report{status=pass?"PASS":"FAIL",error=error,checks=SessionState.GetInt(Key+"Checks",0),cases=Case,screenshots=SessionState.GetInt(Key+"Captures",0),nativeOnGUI=true,
                activityQueuePreflight=SessionState.GetBool(Key+"ActivityPreflight",false),resultQueuePreflight=SessionState.GetBool(Key+"ResultPreflight",false),queuedOwnedAck=SessionState.GetBool(Key+"OwnedAck",false),restartBoundaryBlocked=SessionState.GetBool(Key+"RestartBlocked",false),npcThreeLines=SessionState.GetInt(Key+"Lines",0)==3,abilityResult=SessionState.GetBool(Key+"AbilityResult",false),
                scope="Two controlled current-profile actual-domain fixtures: NPC two vested100 claims + third paid performance, and fourth paid performance eligible for ability. Production template/OnGUI/reader and real QueueActivityResult/QueueResultProgress/owned ACK. Explicit guide-complete presentation tags avoid replaying onboarding; initial20/Gold10000/affinity are synthetic fixture inputs. No Owner save, natural reachability, native OS device-input or Owner acceptance claim."};
            r.apiAndOnGuiPass=pass&&r.activityQueuePreflight&&r.resultQueuePreflight&&r.queuedOwnedAck&&r.restartBoundaryBlocked&&r.npcThreeLines&&r.abilityResult;
            r.fixtureCurtainsReleased=SessionState.GetBool(Key+"CurtainsReleased",false);
            foreach(string name in new[]{"npc-memory-dialogue","npc-memory-result","ability-memory-result"})
            {
                string json=SessionState.GetString(Key+"Pixel."+name,"");if(!string.IsNullOrEmpty(json))r.pixelProofs.Add(JsonUtility.FromJson<PixelProof>(json));
            }
            r.visualPass=r.fixtureCurtainsReleased&&r.pixelProofs.Count==3&&r.pixelProofs.All(x=>x.nonBlack);
            pass=r.apiAndOnGuiPass&&r.visualPass;r.status=pass?"PASS":"FAIL";
            if(!r.visualPass)r.error=(r.error??"")+"\nVisual verification failed: three rendered non-black PNGs are required.";
            r.scope+=" The normal scene-entry owner is disabled, so the harness explicitly releases its curtain before binding each fixture. PASS additionally requires decoded PNGs with at least1% pixels brighter than24/255 and channel range>=16; API/OnGUI and visual results are reported separately.";
            string folder=SessionState.GetString(Key+"Output",Root);r.images=Directory.GetFiles(folder,"*.png").Select(Path.GetFileName).OrderBy(x=>x).ToList();File.WriteAllText(folder+"/memory-ui-audit.json",JsonUtility.ToJson(r,true));
            SessionState.SetBool(Key+"Active",false);EditorApplication.update-=Tick;Application.logMessageReceived-=Log;SessionState.SetBool(GameReleaseProfile.EditorSelectionKey,SessionState.GetBool(Key+"OldFull",false));EditorSettings.enterPlayModeOptionsEnabled=SessionState.GetBool(Key+"OldPlay",false);
            if(EditorApplication.isPlaying)EditorApplication.ExitPlaymode();Debug.Log("MEMORY_SUPPLY_NATIVE_UI "+r.status+" "+error);EditorApplication.Exit(pass?0:1);
        }
    }
}
#endif
