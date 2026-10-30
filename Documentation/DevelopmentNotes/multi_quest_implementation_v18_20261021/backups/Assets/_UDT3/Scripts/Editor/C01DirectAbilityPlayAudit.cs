#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UDT3.Rework;
using UDT3.Rework.DirectAbility;

namespace UDT3.EditorTools
{
    [InitializeOnLoad]
    public static class C01DirectAbilityPlayAudit
    {
        const string Key="UDT3.C01Direct.PlayAudit.";
        const BindingFlags Flags=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
        static readonly int[] Widths={1280,960,800},Heights={720,540,450};
        static readonly HashSet<string> Shots=new HashSet<string>(),Resumed=new HashSet<string>(),Callbacks=new HashSet<string>();
        static readonly HashSet<int> Profiles=new HashSet<int>();
        static Report report;
        static List<Fixture> fixtures;
        static Fixture fixture;
        static C01ReworkGoldenRoute golden;
        static List<string> expectedGroups;
        static string folder,mode="start",displayKey="",awaitingGroup="",capturePath="",captureLabel="",inputKind="",inputBefore="";
        static int index=-1,groupIndex,profile,waitDraw,waitFrame,inputStep;
        static int[] sizeIndices;
        static EditorWindow window;
        static Vector2 pointer;
        static double resizeDeadline,inputDeadline;
        static double menuOpened;
        static string menuState="";
        static int resumedActionIndex=-1;
        static int typingStep;
        static double typingTime,typingSampleTime;
        static float typingSampleRevealed;
        static string typingGroup="";
        static double focusDeadline;
        static bool entered,callback,saveExisted,saveCaptured;
        static byte[] previousSave;
        static string savePath;
        static bool Active=>SessionState.GetBool(Key+"active",false);

        [Serializable] public sealed class Fixture
        { public string id,role,side,ceiling,decision;public int craft,stamina;public bool known; }
        [Serializable] sealed class Report
        {
            public string status="RUNNING",failure="",startedUtc,finishedUtc,sourceSha256;
            public string scope="Actual isolated Unity GUI: Direct40, original source-order and projected groups, three fixed GameViews per reading group and choice; queued GameView mouse choices and virtual Input System mouse/keyboard reader gestures. Default28cps tap/hold/new-click sample and normal-speed execution/menu test; remaining traversal uses explicit audit timing20. No physical-device, normal-growth or fun claim.";
            public int assertions,routes,mainGroups,callbackGroups,layoutChecks,preReadyBlocks,queuedRole,queuedMethod,queuedUse,queuedSkip,queuedKeyboardNext,queuedPointerNext,guiDiskResumes,executionEntryPauseSamples,menuPauses,menuChoiceBlocks,menuLifeBlocks,menuCompleteBlocks,ownedWindowFocusRequests;
            public int[] widths={1280,960,800},heights={720,540,450};
            public float defaultCharactersPerSecond=28,defaultHoldMultiplier=4,auditTimingMultiplier=20;
            public float observedBaseCharactersPerSecond,observedHeldCharactersPerSecond,observedHoldRatio;
            public bool shortTapDidNotAdvance=false,holdReleaseDidNotAdvance=false;
            public bool virtualMouseAdded=false,virtualKeyboardAdded=false;
            public bool normalEntrySample=false,directSessionPerformance=false,previousSaveRestored=false;
            public List<RouteReceipt> routeResults=new List<RouteReceipt>();
            public List<Shot> screenshots=new List<Shot>();
            public List<string> callbackVariants=new List<string>();
            public List<InputReceipt> inputEvents=new List<InputReceipt>();
        }
        [Serializable] sealed class RouteReceipt
        {public string id,actualRoute,actualDepth,decision;public int readingGroups,choices,offers,jobEvidence,styleEvidence;}
        [Serializable] sealed class Shot
        {public string label,path,route,group,phase;public int width,height;}
        [Serializable] sealed class InputReceipt
        {public string action,stage,route,phase,group;public bool readyToChoose,sceneReady,settings;public float x,y,auditSpeed;public Rect popup;}

        static C01DirectAbilityPlayAudit(){if(Active)Attach();}
        public static void Execute()
        {
            C01DirectAbilityAudit.RequireIsolated();
            folder=Argument("-c01DirectEvidence");
            if(string.IsNullOrEmpty(folder))folder=Path.Combine(Path.GetDirectoryName(Application.dataPath),"Tools","C01DirectAbility_20261018","play-audit");
            folder=Path.GetFullPath(folder);
            if(!folder.StartsWith("D:\\",StringComparison.OrdinalIgnoreCase))throw new InvalidOperationException("Direct GUI evidence must stay on D:.");
            Directory.CreateDirectory(folder);SessionState.SetString(Key+"folder",folder);
            SessionState.SetFloat(Key+"deadline",(float)EditorApplication.timeSinceStartup+2400);
            SessionState.SetString(Key+"error","");SessionState.SetBool(Key+"active",true);
            try
            {
                Check(SystemInfo.graphicsDeviceType!=UnityEngine.Rendering.GraphicsDeviceType.Null,"GUI audit requires graphics.");
                C01DirectReviewEditor.EnsureScene();
                EditorSceneManager.playModeStartScene=null;
                EditorSceneManager.OpenScene(C01DirectReviewEditor.ScenePath,OpenSceneMode.Single);
                Attach();EditorApplication.EnterPlaymode();
            }
            catch(Exception error){Fail(error);}
        }
        static void Attach()
        {EditorApplication.update-=Tick;EditorApplication.update+=Tick;Application.logMessageReceived-=Log;Application.logMessageReceived+=Log;}
        static void Log(string message,string stack,LogType type)
        {if(Active&&(type==LogType.Error||type==LogType.Exception||type==LogType.Assert))SessionState.SetString(Key+"error",message);}
        static void Tick()
        {
            if(!Active)return;
            try
            {
                if(folder==null)folder=SessionState.GetString(Key+"folder","");
                Check(EditorApplication.timeSinceStartup<SessionState.GetFloat(Key+"deadline",0),"Direct GUI audit exceeded deadline.");
                Check(SessionState.GetString(Key+"error","")=="","Unity runtime error: "+SessionState.GetString(Key+"error",""));
                if(!EditorApplication.isPlaying)return;
                var ui=UnityEngine.Object.FindAnyObjectByType<C01DirectReviewView>();
                if(ui==null||ui.Content==null)return;
                window?.Repaint();EditorApplication.QueuePlayerLoopUpdate();
                if(!entered)
                {
                    entered=true;report=new Report{startedUtc=DateTime.UtcNow.ToString("o"),sourceSha256=ui.Content.sourceSha256};
                    if(Mouse.current==null){InputSystem.AddDevice<Mouse>("C01DirectAuditMouse");report.virtualMouseAdded=true;}
                    if(Keyboard.current==null){InputSystem.AddDevice<Keyboard>("C01DirectAuditKeyboard");report.virtualKeyboardAdded=true;}
                    Write();
                    fixtures=Fixtures(ui.Content);savePath=ui.SavePath;saveExisted=File.Exists(savePath);previousSave=saveExisted?File.ReadAllBytes(savePath):null;saveCaptured=true;
                    SetProfile(0,ui);return;
                }
                if(mode=="start"){if(Fresh(ui))Start(ui);return;}
                if(mode=="input"){InputTick(ui);return;}
                if(mode=="typing"){TypingTick(ui);return;}
                if(!Fresh(ui))return;
                if(capturePath!=""&&!FinishCapture(ui))return;
                Drive(ui);
            }
            catch(Exception error){Fail(error);}
        }
        public static List<Fixture> Fixtures(C01ReworkContent content)
        {
            var result=new List<Fixture>();
            foreach(var r in content.goldenRoutes)
                foreach(bool use in r.depth=="BASE"?new[]{false}:new[]{true,false})
                    result.Add(new Fixture{id=r.id+(r.depth=="BASE"?"_NOT_OFFERED":use?"_USE":"_SKIP"),role=r.roleId,side=r.side,ceiling=r.depth=="BASE"?"NONE":r.depth,decision=r.depth=="BASE"?"NOT_OFFERED":use?"USE":"SKIP",craft=r.roleId=="A"?(r.depth=="DEEP"?28:r.depth=="BASIC"?16:10):10,stamina=r.roleId=="B"&&r.depth=="BASIC"?16:10,known=r.nameKnown});
            return result;
        }
        static void Start(C01DirectReviewView ui)
        {
            if(++index>=fixtures.Count){Finish();return;}
            fixture=fixtures[index];callback=false;groupIndex=0;displayKey=awaitingGroup="";Profiles.Clear();
            string depth=fixture.decision=="USE"?fixture.ceiling:"BASE";
            golden=ui.Content.goldenRoutes.Single(r=>r.roleId==fixture.role&&r.side==fixture.side&&r.depth==depth&&r.nameKnown==fixture.known);
            expectedGroups=Groups(ui,golden.beats);
            ui.BackToSetup();ui.SetReviewConditions("검토자",fixture.craft,fixture.stamina,fixture.known);ui.SetReviewSafety(true,true);
            ui.ConfigureAuditTiming(index==0?1:20);if(index==0)FocusOwnedWindow();ui.BeginReview();
            Check(ui.Session?.Phase=="Opening","GUI failed to start an independent session.");
            Check(ui.charactersPerSecond==28&&ui.heldSpeedMultiplier==4,"Default text timing changed.");
            mode="drive";Mark(ui);
        }
        static List<string> Groups(C01DirectReviewView ui,IEnumerable<C01ReworkBeat> beats)
        {
            var result=new List<string>();
            foreach(var beat in beats){var g=ui.Presentation.GetGroup(beat.id);Check(g!=null,"Source beat lacks projection: "+beat.id);if(result.Count==0||result[result.Count-1]!=g.id)result.Add(g.id);}
            return result;
        }
        static void Drive(C01DirectReviewView ui)
        {
            var s=ui.Session;Check(s!=null&&!ui.IsSetup,"GUI returned to setup.");
            Check(ui.SaveFailure=="","GUI save failure: "+ui.SaveFailure);Check(s.Validate(out string reason),"Invalid GUI state: "+reason);
            if(awaitingGroup!="")
            {
                if(s.CurrentBeat!=null&&ui.CurrentGroupId==awaitingGroup)return;
                awaitingGroup="";displayKey="";Profiles.Clear();SetProfile(0,ui);return;
            }
            if(s.Phase=="AbilityExecution")
            {
                Check(s.State.abilityDecision=="USE"&&s.State.actualSourceDepth=="NONE","Execution pre-recorded an outcome.");
                if(!ui.IsSceneReady&&resumedActionIndex>=0){Check(s.State.executionActionIndex==resumedActionIndex,"Entry fade completed an unrendered ability action.");report.executionEntryPauseSamples++;return;}
                if(report.menuPauses==1&&ui.IsSceneReady){BeginInput(ui,"menu-execution",new Rect(1140,18,110,36));return;}
                if(s.State.executionActionIndex==1&&fixture.ceiling=="DEEP"&&!Resumed.Contains("partial-action"))Resume(ui,"partial-action");
                if(!Shots.Contains("ability-execution")&&profile==0)Capture(ui,"ability-execution");
                return;
            }
            if(s.Phase=="LifeReady")
            {
                Check(groupIndex==expectedGroups.Count&&groupIndex>=12&&groupIndex<=14,"Main confirmation count differs from projected12–14 groups.");
                VerifyCompleted(ui,false);
                if(report.menuLifeBlocks==0){if(!ui.IsLifeScene||!ui.IsSceneReady)return;BeginInput(ui,"menu-life",new Rect(1140,18,110,36));return;}
                if(!ui.VisitGaius(fixture.side=="J"))return;
                callback=true;groupIndex=0;displayKey="";
                var cb=ui.Content.FindCallback(s.SelectedOutcome.callbackId);
                expectedGroups=Groups(ui,ui.Content.namePrefix.Concat(fixture.side=="J"?cb.confirmed:cb.fallback));
                Callbacks.Add(cb.id+(fixture.side=="J"?":CONFIRMED":":FALLBACK"));Mark(ui);return;
            }
            if(s.Phase=="Complete")
            {
                Check(callback&&groupIndex==expectedGroups.Count,"Callback group confirmation count mismatch.");
                VerifyCompleted(ui,true);
                if(report.menuCompleteBlocks==0){BeginInput(ui,"menu-complete",new Rect(1140,18,110,36));return;}
                report.routeResults.Add(new RouteReceipt{id=fixture.id,actualRoute=s.State.actualSourceRoute,actualDepth=s.State.actualSourceDepth,decision=s.State.abilityDecision,readingGroups=Groups(ui,golden.beats).Count,choices=s.State.choiceCount,offers=s.State.abilityOfferCount,jobEvidence=s.State.jobEvidenceCount,styleEvidence=s.State.styleEvidenceCount});
                report.routes++;Write();mode="start";Mark(ui);return;
            }
            string key=s.CurrentBeat!=null?ui.CurrentGroupId:s.Phase;
            if(displayKey!=key){displayKey=key;Profiles.Clear();SetProfile(0,ui);return;}
            if(s.CurrentBeat!=null)
            {
                if(!ui.CanContinue)
                {
                    if(index==0&&groupIndex==0){Check(!ui.Next(),"Next bypassed entry, animation or typing.");report.preReadyBlocks++;}
                    if(index==0&&groupIndex==0&&ui.IsSceneReady&&!ui.IsTextComplete&&Revealed(ui)>=1)
                    {
                        if(!Application.isFocused)
                        {
                            if(focusDeadline==0){FocusOwnedWindow();focusDeadline=EditorApplication.timeSinceStartup+4;}
                            Check(EditorApplication.timeSinceStartup<focusDeadline,"Owned GameView could not obtain Windows focus for the default pointer test.");return;
                        }
                        Check(Mouse.current!=null,"No Mouse device in the graphical audit.");typingStep=0;typingGroup=ui.CurrentGroupId;typingSampleTime=EditorApplication.timeSinceStartup;typingSampleRevealed=Revealed(ui);mode="typing";Mark(ui);
                    }
                    return;
                }
                Check(groupIndex<expectedGroups.Count&&ui.CurrentGroupId==expectedGroups[groupIndex],"Displayed group/source order differs: "+fixture.id+" "+ui.CurrentGroupId);
                var group=ui.Presentation.GetGroup(s.CurrentBeat.id);
                string text=string.Join("\n",group.fragments.Select(f=>ui.Presentation.Text(f,s.State.playerName)));
                Check(ui.PresentedText==text,"Actually painted projection text differs: "+group.id);
                if(index==0&&groupIndex==0)report.normalEntrySample=true;
            }
            else if(!ui.IsReadyToChoose)return;
            VerifyLayout(ui);Profiles.Add(profile);
            string shot=ShotLabel(ui);
            if(shot!=""&&!Shots.Contains(shot)){Capture(ui,shot);return;}
            if(Profiles.Count<3){SetProfile(Enumerable.Range(0,3).First(p=>!Profiles.Contains(p)),ui);return;}
            if(profile!=0){SetProfile(0,ui);return;}
            if(s.Phase=="RoleChoice")
            {
                Check(s.State.jobEvidenceCount==0&&s.State.styleEvidenceCount==0,"Intent granted performance evidence.");
                if(report.menuChoiceBlocks==0){BeginInput(ui,"menu-choice",new Rect(1140,18,110,36));return;}
                if(report.queuedRole==0){BeginInput(ui,"role",ui.ChoiceRects[Array.FindIndex(ui.Content.roles,r=>r.id==fixture.role)]);return;}
                Check(ui.ChooseRole(fixture.role),"GUI role action failed.");AfterInput(ui);return;
            }
            if(s.Phase=="MethodChoice")
            {
                Check(s.State.jobEvidenceCount==0&&s.State.styleEvidenceCount==0,"Method intent created evidence.");
                if(report.queuedMethod==0){BeginInput(ui,"method",ui.ChoiceRects[Array.FindIndex(s.CurrentRole.methods,m=>m.side==fixture.side)]);return;}
                Check(ui.ChooseMethod(fixture.side),"GUI method action failed.");AfterInput(ui);return;
            }
            if(s.Phase=="AbilityChoice")
            {
                Check(s.State.baseCompleted&&s.State.actualMastery=="NONE"&&s.State.jobEvidenceCount==1&&s.State.styleEvidenceCount==1,"Ability menu did not follow actual base work.");
                if(!Resumed.Contains("ability-choice")){string retained=ui.RetainedGroupId;ui.ConfigureAuditTiming(1);Resume(ui,"ability-choice");Check(retained!=""&&ui.RetainedGroupId==retained,"Restored ability choice lost its base-performance context.");AfterInput(ui);return;}
                bool use=fixture.decision=="USE";
                if(use&&report.queuedUse==0||!use&&report.queuedSkip==0){BeginInput(ui,use?"use":"skip",ui.ChoiceRects[use?0:1]);return;}
                ChooseAbility(ui,use);return;
            }
            if(s.CurrentBeat!=null)
            {
                if(index==0&&groupIndex==1&&!Resumed.Contains("performed-before-advance")){Resume(ui,"performed-before-advance");Check(!ui.CanContinue,"Restored performed beat accepted Next before its full text frame.");AfterInput(ui);return;}
                if(index==0&&groupIndex==1&&report.menuPauses==0){BeginInput(ui,"menu-story",new Rect(1140,18,110,36));return;}
                if(index==0&&groupIndex==1&&report.queuedKeyboardNext==0){ConfirmGroup(ui);BeginInput(ui,"keyboard",Rect.zero);return;}
                if(!callback&&s.Phase=="Name"&&!Resumed.Contains("name")){Resume(ui,"name");AfterInput(ui);return;}
                ConfirmGroup(ui);Check(ui.Next(),"GUI Next failed.");Mark(ui);
            }
        }
        static void ConfirmGroup(C01DirectReviewView ui)
        {awaitingGroup=ui.CurrentGroupId;groupIndex++;if(callback)report.callbackGroups++;else report.mainGroups++;if(index==0&&groupIndex==1)ui.ConfigureAuditTiming(20);}
        static void ChooseAbility(C01DirectReviewView ui,bool use)
        {
            var before=ui.Session.State.actualActions.ToArray();Check(ui.ChooseAbility(use),"GUI ability choice failed.");
            Check(ui.Session.State.actualMastery=="NONE"&&ui.Session.State.actualActions.SequenceEqual(before),"Ability input recorded uncompleted mastery.");
            if(use&&!Resumed.Contains("use-intent"))Resume(ui,"use-intent");AfterInput(ui);
        }
        static void AfterInput(C01DirectReviewView ui)
        {displayKey="";Profiles.Clear();Mark(ui);}
        static void VerifyLayout(C01DirectReviewView ui)
        {
            Check(ui.TextFits,"Text overflow at "+Widths[profile]+"x"+Heights[profile]+": "+ui.OverflowDetail);report.layoutChecks++;
            if(ui.Session.CurrentBeat==null)
            {
                int count=ui.Session.Phase=="RoleChoice"?4:2;
                Check(ui.ChoiceRects.Length==count,"Choice rectangle count differs.");
                foreach(var rect in ui.ChoiceRects)Check(rect.width>0&&rect.height>0&&rect.x>=0&&rect.y>=0&&rect.xMax<=1280&&rect.yMax<=720,"Choice clipped outside virtual viewport.");
                if(ui.RetainedGroupId!=""){var retained=ui.Presentation.groups.Single(g=>g.id==ui.RetainedGroupId);Check(ui.PresentedText==string.Join("\n",retained.fragments.Select(f=>ui.Presentation.Text(f,ui.Session.State.playerName))),"Choice backdrop lost its actually displayed base work.");}
            }
        }
        static void VerifyCompleted(C01DirectReviewView ui,bool consumed)
        {
            var s=ui.Session;var st=s.State;
            Check(st.actualSourceRoute==golden.id&&st.actualSourceDepth==golden.depth&&st.actualMastery==(golden.depth=="BASE"?"NONE":golden.depth),"GUI actual depth/source differs from completed actions.");
            Check(st.actualActions.SequenceEqual(s.SelectedOutcome.actualActions),"GUI completion action ledger differs.");
            Check(st.jobEvidenceCount==1&&st.styleEvidenceCount==1&&st.evidenceReceiptIds.Count==1&&st.styleSide==fixture.side,"GUI duplicated or lost responsibility/JP evidence.");
            Check(st.capacityDepth==fixture.ceiling&&st.abilityDecision==fixture.decision&&st.abilityOfferCount==(fixture.ceiling=="NONE"?0:1)&&st.choiceCount==(fixture.ceiling=="NONE"?2:3),"GUI ability menu ceiling/one-use contract differs.");
            Check(st.npcNameKnown&&st.eventCompleted&&st.callbackQualified&&st.completionReceiptIds.Count==1&&st.callbackConsumed==consumed&&st.callbackReceiptIds.Count==(consumed?1:0),"GUI name/completion/callback receipt differs.");
            Check(st.abilitySource=="fixture"&&st.craftSnapshot==fixture.craft&&st.staminaSnapshot==fixture.stamina,"GUI fixture was mislabeled or its frozen stats changed.");
            var beats=golden.beats.AsEnumerable();
            if(consumed){var cb=ui.Content.FindCallback(s.SelectedOutcome.callbackId);beats=beats.Concat(ui.Content.namePrefix).Concat(fixture.side=="J"?cb.confirmed:cb.fallback);}
            Check(st.performedBeatIds.SequenceEqual(beats.Select(b=>b.id)),"Grouped GUI omitted, reordered or invented source performance receipts.");
        }
        static void Resume(C01DirectReviewView ui,string label)
        {
            var old=ui.Session;string json=JsonUtility.ToJson(old.State);Check(ui.SaveReview(),"GUI disk save failed at "+label);
            ui.BackToSetup();Check(ui.ResumeReview(),"GUI disk resume failed at "+label+": "+ui.SaveFailure);
            Check(!ReferenceEquals(old,ui.Session)&&JsonUtility.ToJson(ui.Session.State)==json,"GUI restore changed pending action/receipt state.");
            resumedActionIndex=ui.Session.Phase=="AbilityExecution"?ui.Session.State.executionActionIndex:-1;
            Resumed.Add(label);report.guiDiskResumes++;Mark(ui);
        }
        static string ShotLabel(C01DirectReviewView ui)
        {
            string phase=ui.Session.Phase;
            if(ui.Session.CurrentBeat!=null)
            {
                var group=ui.Presentation.GetGroup(ui.Session.CurrentBeat.id);
                if(group.fragments.Any(f=>f.mode=="dialogue")&&group.fragments.Any(f=>f.mode!="dialogue"))
                    return "mixed-"+group.id+"-"+Widths[profile]+"x"+Heights[profile];
            }
            if(index==0&&phase=="RoleChoice")return "role-choice-"+Widths[profile]+"x"+Heights[profile];
            if(profile!=0)return "";
            if(phase=="AbilityChoice")return "ability-choice";
            if(phase=="Outcome"&&fixture.role=="A")return fixture.decision=="SKIP"?"outcome-A-skip":"outcome-A-"+ui.Session.State.actualSourceDepth;
            if(phase=="Callback")return fixture.side=="J"?"callback-confirmed":"callback-fallback";
            return "";
        }
        static void BeginInput(C01DirectReviewView ui,string kind,Rect rect)
        {
            inputKind=kind;inputBefore=kind=="keyboard"||kind.StartsWith("menu-")?ui.CurrentGroupId:ui.Session.Phase;inputStep=0;inputDeadline=EditorApplication.timeSinceStartup+12;
            mode="input";
            if(kind=="keyboard"){Check(Keyboard.current!=null,"Keyboard missing.");InputSystem.QueueStateEvent(Keyboard.current,new KeyboardState(UnityEngine.InputSystem.Key.Space));}
            else
            {
                float scale=Mathf.Min(Screen.width/1280f,Screen.height/720f);
                pointer=new Vector2((Screen.width-1280*scale)*.5f+rect.center.x*scale,(Screen.height-720*scale)*.5f+rect.center.y*scale);
                QueuePointer(EventType.MouseDown);
            }
            TraceInput(ui,"begin");
            Mark(ui);
        }
        static void InputTick(C01DirectReviewView ui)
        {
            Check(EditorApplication.timeSinceStartup<inputDeadline,"Actual queued input did not reach UI: "+inputKind);
            if(!Fresh(ui))return;
            if(inputStep==0)
            {
                if(inputKind=="keyboard")InputSystem.QueueStateEvent(Keyboard.current,new KeyboardState());else QueuePointer(EventType.MouseUp);
                inputStep=1;Mark(ui);return;
            }
            if(inputStep==1){TraceInput(ui,"after-release");inputStep=2;}
            if(inputKind.StartsWith("menu-"))
            {
                bool open=(bool)typeof(C01DirectReviewView).GetField("settings",Flags).GetValue(ui);
                if(inputKind=="menu-background")
                {
                    Check(ui.Session.Phase=="RoleChoice"&&open,"Review menu allowed an actual background responsibility click.");
                    Check(!ui.IsReadyToChoose,"Choice remains enabled behind review menu.");report.menuChoiceBlocks++;
                    BeginInput(ui,"menu-choice-close",new Rect(1008,250,222,36));return;
                }
                if(inputKind=="menu-life-background"||inputKind=="menu-complete-background")
                {
                    bool life=inputKind=="menu-life-background";
                    Check(open&&!ui.IsSetup&&ui.Session.Phase==(life?"LifeReady":"Complete"),"Review menu allowed a background follow-up/restart click.");
                    if(life)report.menuLifeBlocks++;else report.menuCompleteBlocks++;
                    BeginInput(ui,"menu-choice-close",new Rect(1008,250,222,36));return;
                }
                if(inputKind=="menu-choice-close")
                {if(open)return;mode="drive";AfterInput(ui);return;}
                if(inputKind=="menu-close")
                {
                    if(open)return;
                    Check(!(bool)typeof(C01DirectReviewView).GetField("processing",Flags).GetValue(ui),"Closing review menu scheduled story Next.");
                    report.menuPauses++;if(ui.Session.Phase=="AbilityExecution")ui.ConfigureAuditTiming(20);
                    mode="drive";AfterInput(ui);return;
                }
                if(!open)return;
                if(inputKind=="menu-choice")
                {BeginInput(ui,"menu-background",ui.ChoiceRects[Array.FindIndex(ui.Content.roles,r=>r.id==fixture.role)]);return;}
                if(inputKind=="menu-life"||inputKind=="menu-complete")
                {Check(!ui.VisitGaius(false),"Public follow-up action bypassed the review menu.");BeginInput(ui,inputKind+"-background",new Rect(340,408,600,36));return;}
                if(menuState==""){menuState=JsonUtility.ToJson(ui.Session.State);menuOpened=EditorApplication.timeSinceStartup;}
                Check(JsonUtility.ToJson(ui.Session.State)==menuState&&!ui.CanContinue&&!ui.Next(),"Review menu advanced story or completed an obscured ability action.");
                if(EditorApplication.timeSinceStartup-menuOpened<1)return;
                menuState="";BeginInput(ui,"menu-close",new Rect(1008,250,222,36));return;
            }
            if(inputKind=="keyboard")
            {if(ui.Session.CurrentBeat!=null&&ui.CurrentGroupId==inputBefore)return;report.queuedKeyboardNext++;}
            else
            {
                if(ui.Session.Phase==inputBefore)return;
                if(inputKind=="role"){Check(ui.Session.State.roleId==fixture.role,"Mouse selected wrong role.");report.queuedRole++;}
                else if(inputKind=="method"){Check(ui.Session.State.methodSide==fixture.side,"Mouse selected wrong method.");report.queuedMethod++;Resume(ui,"method-intent");}
                else
                {
                    bool use=inputKind=="use";Check(ui.Session.State.abilityDecision==(use?"USE":"SKIP"),"Mouse selected wrong ability decision.");
                    if(use){report.queuedUse++;Check(ui.Session.State.actualSourceDepth=="NONE"&&ui.Session.State.actualMastery=="NONE","USE click alone completed mastery.");Resume(ui,"use-intent");}else report.queuedSkip++;
                }
            }
            mode="drive";AfterInput(ui);
        }
        static void TraceInput(C01DirectReviewView ui,string stage)
        {report.inputEvents.Add(new InputReceipt{action=inputKind,stage=stage,route=fixture.id,phase=ui.Session?.Phase,group=ui.CurrentGroupId,readyToChoose=ui.IsReadyToChoose,sceneReady=ui.IsSceneReady,settings=(bool)typeof(C01DirectReviewView).GetField("settings",Flags).GetValue(ui),x=pointer.x,y=pointer.y,popup=ui.ChoicePopupRect,auditSpeed=(float)typeof(C01DirectReviewView).GetField("auditSpeed",Flags).GetValue(ui)});}
        static void QueuePointer(EventType type)
        {EditorGUIUtility.QueueGameViewInputEvent(new Event{type=type,button=0,mousePosition=pointer,clickCount=1});window.Repaint();EditorApplication.QueuePlayerLoopUpdate();}
        static float Revealed(C01DirectReviewView ui)=>(float)typeof(C01DirectReviewView).GetField("revealed",Flags).GetValue(ui);
        delegate bool WindowCallback(IntPtr hwnd,IntPtr extra);
        [DllImport("user32.dll")] static extern bool EnumWindows(WindowCallback callback,IntPtr extra);
        [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr hwnd,out uint process);
        [DllImport("user32.dll")] static extern bool ShowWindow(IntPtr hwnd,int show);
        [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr hwnd);
        [DllImport("user32.dll")] static extern IntPtr SetActiveWindow(IntPtr hwnd);
        [DllImport("user32.dll")] static extern IntPtr SetFocus(IntPtr hwnd);
        [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern int GetWindowText(IntPtr hwnd,System.Text.StringBuilder text,int max);
        static void FocusOwnedWindow()
        {
            uint own=(uint)System.Diagnostics.Process.GetCurrentProcess().Id;
            IntPtr chosen=IntPtr.Zero;
            EnumWindows((hwnd,extra)=>{GetWindowThreadProcessId(hwnd,out uint pid);if(pid==own){var text=new System.Text.StringBuilder(256);GetWindowText(hwnd,text,256);if(text.ToString().IndexOf("Game",StringComparison.OrdinalIgnoreCase)>=0){chosen=hwnd;return false;}}return true;},IntPtr.Zero);
            if(chosen==IntPtr.Zero)chosen=System.Diagnostics.Process.GetCurrentProcess().MainWindowHandle;
            if(chosen!=IntPtr.Zero){ShowWindow(chosen,5);SetForegroundWindow(chosen);SetActiveWindow(chosen);SetFocus(chosen);}
            window?.Focus();window?.Repaint();report.ownedWindowFocusRequests++;
        }
        static void StoryMouse(bool pressed)
        {
            var state=new MouseState{position=new Vector2(Screen.width*.4f,Screen.height*.5f)};
            if(pressed)state=state.WithButton(MouseButton.Left);
            InputSystem.QueueStateEvent(Mouse.current,state);
        }
        static void TypingTick(C01DirectReviewView ui)
        {
            if(!Fresh(ui))return;
            double now=EditorApplication.timeSinceStartup;
            if(typingStep<8)Check(ui.CurrentGroupId==typingGroup,"Partial text tap or hold advanced the story.");
            if(typingStep==0)
            {
                if(now-typingSampleTime<.18)return;
                report.observedBaseCharactersPerSecond=(Revealed(ui)-typingSampleRevealed)/(float)(now-typingSampleTime);
                Check(report.observedBaseCharactersPerSecond>=15&&report.observedBaseCharactersPerSecond<=42,"Observed default typing rate differs materially from28cps.");
                StoryMouse(true);typingTime=now;typingStep=1;Mark(ui);return;
            }
            if(typingStep==1)
            {if(now-typingTime<.06)return;Check(!ui.IsTextComplete,"Short-tap sample ended after the sentence.");StoryMouse(false);typingTime=now;typingStep=2;Mark(ui);return;}
            if(typingStep==2)
            {
                if(now-typingTime<.06)return;
                Check(!(bool)typeof(C01DirectReviewView).GetField("processing",Flags).GetValue(ui),"Short partial-text tap queued Next.");
                report.shortTapDidNotAdvance=true;StoryMouse(true);typingTime=now;typingStep=3;Mark(ui);return;
            }
            if(typingStep==3)
            {
                float held=(float)typeof(C01DirectReviewView).GetField("heldSeconds",Flags).GetValue(ui);
                Check(now-typingTime<2,"Pointer hold did not reach the real input reader.");
                if(held<.25f)return;
                Check(!ui.IsTextComplete,"Hold threshold reached after the complete sentence.");
                typingSampleTime=now;typingSampleRevealed=Revealed(ui);typingStep=4;Mark(ui);return;
            }
            if(typingStep==4)
            {
                if(now-typingSampleTime<.10)return;
                report.observedHeldCharactersPerSecond=(Revealed(ui)-typingSampleRevealed)/(float)(now-typingSampleTime);
                report.observedHoldRatio=report.observedHeldCharactersPerSecond/report.observedBaseCharactersPerSecond;
                Check(report.observedHoldRatio>=2.5f&&report.observedHoldRatio<=5.8f,"Observed held typing did not accelerate around4x.");
                typingStep=5;Mark(ui);return;
            }
            if(typingStep==5)
            {
                if(!ui.CanContinue)return;
                report.normalEntrySample=true;Check(ui.RevealedText==ui.PresentedText,"Full painted text differs from the presented sentence.");
                StoryMouse(false);typingStep=6;typingTime=now;Mark(ui);return;
            }
            if(typingStep==6)
            {
                if(now-typingTime<.08)return;
                Check(!(bool)typeof(C01DirectReviewView).GetField("processing",Flags).GetValue(ui),"Releasing a hold that completed typing queued Next.");
                report.holdReleaseDidNotAdvance=true;StoryMouse(true);typingTime=now;typingStep=7;Mark(ui);return;
            }
            if(typingStep==7)
            {if(now-typingTime<.06)return;StoryMouse(false);ConfirmGroup(ui);typingTime=now;typingStep=8;Mark(ui);return;}
            Check(now-typingTime<10,"Fresh completed-text click did not advance exactly one group.");
            if(ui.CurrentGroupId==typingGroup)return;
            Check(ui.CurrentGroupId==expectedGroups[1],"One fresh completed-text click skipped more than one group.");
            report.queuedPointerNext++;mode="drive";AfterInput(ui);
        }
        static void Capture(C01DirectReviewView ui,string label)
        {if(capturePath!=""||Shots.Contains(label))return;captureLabel=label;capturePath=Path.Combine(folder,label+".png");ScreenCapture.CaptureScreenshot(capturePath);Mark(ui);}
        static bool FinishCapture(C01DirectReviewView ui)
        {
            if(!File.Exists(capturePath)||new FileInfo(capturePath).Length<100)return false;
            byte[] bytes;try{bytes=File.ReadAllBytes(capturePath);}catch(IOException){return false;}
            int width=(bytes[16]<<24)|(bytes[17]<<16)|(bytes[18]<<8)|bytes[19],height=(bytes[20]<<24)|(bytes[21]<<16)|(bytes[22]<<8)|bytes[23];
            Check(width==Widths[profile]&&height==Heights[profile],"Captured screenshot dimensions differ.");
            report.screenshots.Add(new Shot{label=captureLabel,path=capturePath,route=fixture.id,group=ui.CurrentGroupId,phase=ui.Session.Phase,width=width,height=height});
            Shots.Add(captureLabel);capturePath=captureLabel="";return true;
        }
        static void Mark(C01DirectReviewView ui){waitDraw=ui.DrawCount;waitFrame=Time.frameCount;window?.Repaint();EditorApplication.QueuePlayerLoopUpdate();}
        static bool Fresh(C01DirectReviewView ui)
        {if(Screen.width!=Widths[profile]||Screen.height!=Heights[profile]){Check(EditorApplication.timeSinceStartup<resizeDeadline,"GameView resize timed out.");return false;}return ui.DrawCount>waitDraw&&Time.frameCount>waitFrame;}
        static void SetProfile(int value,C01DirectReviewView ui)
        {
            var asm=typeof(EditorWindow).Assembly;var view=asm.GetType("UnityEditor.GameView");
            if(sizeIndices==null)
            {
                var sizesType=asm.GetType("UnityEditor.GameViewSizes");var groupType=asm.GetType("UnityEditor.GameViewSizeGroupType");var sizeType=asm.GetType("UnityEditor.GameViewSize");var kindType=asm.GetType("UnityEditor.GameViewSizeType");
                var sizes=typeof(ScriptableSingleton<>).MakeGenericType(sizesType).GetProperty("instance",BindingFlags.Public|BindingFlags.Static).GetValue(null);
                var group=sizesType.GetMethod("GetGroup",Flags).Invoke(sizes,new[]{Enum.Parse(groupType,"Standalone")});var add=group.GetType().GetMethod("AddCustomSize",Flags);
                var ctor=sizeType.GetConstructor(Flags,null,new[]{kindType,typeof(int),typeof(int),typeof(string)},null);sizeIndices=new int[3];
                for(int i=0;i<3;i++){add.Invoke(group,new[]{ctor.Invoke(new[]{Enum.Parse(kindType,"FixedResolution"),(object)Widths[i],Heights[i],"Direct "+Widths[i]+"x"+Heights[i]})});sizeIndices[i]=(int)group.GetType().GetMethod("GetTotalCount",Flags).Invoke(group,null)-1;}
            }
            window=EditorWindow.GetWindow(view,true);window.position=new Rect(60,40,1360,850);view.GetProperty("selectedSizeIndex",Flags).SetValue(window,sizeIndices[value]);
            window.Show();window.Focus();window.Repaint();profile=value;resizeDeadline=EditorApplication.timeSinceStartup+20;Mark(ui);
        }
        static void RestoreSave()
        {if(!saveCaptured)return;if(saveExisted)File.WriteAllBytes(savePath,previousSave);else if(File.Exists(savePath))File.Delete(savePath);if(report!=null)report.previousSaveRestored=true;saveCaptured=false;}
        static void Finish()
        {
            Check(report.routes==40&&report.routeResults.Count==40,"Direct40 GUI coverage incomplete.");
            Check(report.queuedRole>0&&report.queuedMethod>0&&report.queuedUse>0&&report.queuedSkip>0&&report.queuedKeyboardNext>0,"Actual queued UI input coverage incomplete.");
            Check(report.normalEntrySample&&report.preReadyBlocks>0,"Normal entry/typing gate not observed.");
            Check(report.queuedPointerNext==1&&report.shortTapDidNotAdvance&&report.holdReleaseDidNotAdvance,"Default mouse tap/hold/new-click contract incomplete.");
            Check(report.guiDiskResumes>=6&&Callbacks.Count==14,"GUI save/actual-depth callback coverage incomplete.");
            Check(report.menuPauses==2&&report.executionEntryPauseSamples>0,"Menu-pause or resumed execution-entry coverage incomplete.");
            Check(report.menuChoiceBlocks==1,"Menu background-choice blocking was not verified.");
            Check(report.menuLifeBlocks==1&&report.menuCompleteBlocks==1,"Menu follow-up/restart blocking was not verified.");
            RestoreSave();report.callbackVariants=Callbacks.OrderBy(x=>x).ToList();report.status="PASS";report.finishedUtc=DateTime.UtcNow.ToString("o");Write();
            SessionState.SetBool(Key+"active",false);EditorApplication.update-=Tick;
            Debug.Log("[UDT3 DIRECT] GUI PLAY AUDIT PASS | Direct40 | Three viewports | Queued role/method/USE/SKIP/Space | "+folder);EditorApplication.Exit(0);
        }
        static void Fail(Exception error)
        {
            SessionState.SetBool(Key+"active",false);EditorApplication.update-=Tick;Application.logMessageReceived-=Log;
            if(report==null)report=new Report();report.status="FAIL";report.failure=error.ToString();report.finishedUtc=DateTime.UtcNow.ToString("o");
            try{RestoreSave();Write();}catch(Exception writeError){Debug.LogError(writeError.Message);}
            Debug.LogError("[UDT3 DIRECT] GUI PLAY AUDIT FAIL | "+error.Message);EditorApplication.Exit(1);
        }
        static void Write(){if(!string.IsNullOrEmpty(folder))File.WriteAllText(Path.Combine(folder,"play-audit.json"),JsonUtility.ToJson(report,true));}
        static void Check(bool ok,string message){if(report!=null)report.assertions++;if(!ok)throw new InvalidOperationException(message);}
        static string Argument(string key){var args=Environment.GetCommandLineArgs();for(int i=0;i+1<args.Length;i++)if(args[i]==key)return args[i+1];return "";}
    }
}
#endif
