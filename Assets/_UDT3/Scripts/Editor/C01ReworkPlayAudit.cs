#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UDT3.Rework;

namespace UDT3.EditorTools
{
    // Real rendered GUI traversal. Pure session assertions run separately before Play.
    [InitializeOnLoad]
    public static class C01ReworkPlayAudit
    {
        const string Key = "UDT3.C01Rework.PlayAudit.";
        const BindingFlags Flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        static readonly int[] Widths = { 1280, 960, 800 }, Heights = { 720, 540, 450 };
        static readonly HashSet<string> Resumed = new HashSet<string>();
        static readonly HashSet<string> CallbackCoverage = new HashSet<string>();
        static readonly HashSet<string> Captured = new HashSet<string>();
        static readonly HashSet<int> ProfilesSeen = new HashSet<int>();
        static readonly List<C01ReworkBeat> CallbackBeats = new List<C01ReworkBeat>();
        static Report report;
        static RouteReport routeReport;
        static C01ReworkGoldenRoute route;
        static C01ReworkGoldenRoute[] selectedRoutes;
        static string mode = "Start", cursor = "", timingExemptCursor = "", pendingCapture = "", pendingCaptureLabel = "";
        static string pointerKind = "", pointerCursor = "", resumeJson = "", resumeLabel = "", resumePhase = "", resumeBeat = "", resumeCursor = "";
        static int routeIndex = -1, readingIndex, callbackIndex, profile, waitDraw = -1, waitFrame = -1, pointerStep;
        static int[] sizeIndices;
        static EditorWindow window;
        static Vector2 pointerPosition;
        static double viewportDeadline, pointerDeadline;
        static bool entered, worldConfirmed;
        static bool Active => SessionState.GetBool(Key + "active", false);
        static bool VisualSmoke => SessionState.GetBool(Key + "visualSmoke", false);
        static string Folder => SessionState.GetString(Key + "folder", "");

        [Serializable] sealed class Report
        {
            public string status = "RUNNING", scope = "28 approved routes plus two high-stat safety fallback fixtures rendered once; every beat and both decisions fit-tested in all three fixed GameViews. One default .55s animation per beat. At least three queued mouse actions; remaining traversals use public GUI actions.";
            public string contentVersion, sourceSha256, failure = "", startedUtc, finishedUtc;
            public string pureSessionScope = "The separate pure-session/save audit still checks all 28 approved routes before graphical Play.";
            public bool visualSmoke;
            public int expectedGoldenRoutes = 28, expectedSafetyRoutes = 2;
            public int assertions, routes, extraSafetyRoutes, renderedMainBeats, renderedCallbackBeats, layoutChecks, animationBlockedSamples, pointerNexts, pointerRoles, pointerMethods, publicNexts, publicRoles, publicMethods;
            public int[] viewportWidths = {1280,960,800}, viewportHeights = {720,540,450};
            public float defaultAnimationSeconds = .55f;
            public bool acceleratedAnimation = false, directlyPerformedSessionBeats = false, playerFunValidated = false;
            public List<RouteReport> routeResults = new List<RouteReport>();
            public List<Shot> screenshots = new List<Shot>();
            public List<ResumeReceipt> guiDiskResumes = new List<ResumeReceipt>();
            public List<PointerReceipt> actualQueuedMouse = new List<PointerReceipt>();
            public List<string> callbackVariants = new List<string>();
        }
        [Serializable] sealed class RouteReport
        {
            public string id, sourceGoldenRouteId, role, side, depth;
            public bool initiallyKnown, worldConfirmed, safetyFixture;
            public int craftFixture, staminaFixture;
            public int readingUnits, decisions;
            public List<BeatReceipt> main = new List<BeatReceipt>(), callback = new List<BeatReceipt>();
            public List<StateReceipt> states = new List<StateReceipt>();
        }
        [Serializable] sealed class BeatReceipt { public string id, phase, speaker, text; public int viewportMask; public bool performed; }
        [Serializable] sealed class StateReceipt { public string label, stateJson; }
        [Serializable] sealed class Shot { public string label, path, route, beat, phase; public int width, height; }
        [Serializable] sealed class ResumeReceipt { public string label, route, phase, beat, stateSha256; public bool distinctSessionObject, identicalState, actualRenderedCursor; }
        [Serializable] sealed class PointerReceipt { public string action, route, beforeCursor, afterCursor; public float x, y; public int width, height; }

        static C01ReworkPlayAudit() { if (Active) Attach(); }

        public static void Execute()
        {
            C01ReworkReviewEditor.RequireIsolated();
            SessionState.SetBool(Key + "visualSmoke", Environment.GetCommandLineArgs().Contains("-c01VisualSmoke"));
            try
            {
                Check(SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null, "Graphical audit needs a graphics device.");
                C01ReworkSessionAudit.Execute();
                string root = Path.Combine(Path.GetDirectoryName(Application.dataPath), "Tools", "CoreC01Rework_20261017", "play-audit");
                string run = Path.Combine(root, DateTime.UtcNow.ToString("yyyyMMdd_HHmmss_fff")+(VisualSmoke?"_visual-smoke":""));
                Directory.CreateDirectory(run);
                SessionState.SetString(Key + "folder", run);
                SessionState.SetBool(Key + "entered", false);
                SessionState.SetString(Key + "runtimeError", "");
                SessionState.SetFloat(Key + "deadline", (float)EditorApplication.timeSinceStartup + 1200);
                SessionState.SetBool(Key + "active", true);
                C01ReworkReviewEditor.EnsureScene();
                EditorSceneManager.playModeStartScene = null;
                EditorSceneManager.OpenScene(C01ReworkReviewEditor.ScenePath, OpenSceneMode.Single);
                Attach();
                EditorApplication.EnterPlaymode();
            }
            catch (Exception error) { Fail(error); }
        }

        static void Attach()
        {
            EditorApplication.update -= Tick; EditorApplication.update += Tick;
            Application.logMessageReceived -= Log; Application.logMessageReceived += Log;
        }
        static void Log(string message, string stack, LogType type)
        {
            if (Active && (type == LogType.Error || type == LogType.Exception || type == LogType.Assert))
                SessionState.SetString(Key + "runtimeError", message);
        }
        static void Tick()
        {
            if (!Active) return;
            try
            {
                Check(EditorApplication.timeSinceStartup < SessionState.GetFloat(Key + "deadline", 0), "1200-second Play audit deadline exceeded.");
                string error = SessionState.GetString(Key + "runtimeError", "");
                Check(string.IsNullOrEmpty(error), "Runtime error: " + error);
                if (!EditorApplication.isPlaying) return;
                var ui = UnityEngine.Object.FindAnyObjectByType<C01ReworkPlayTest>();
                if (ui == null || ui.Content == null) return;
                window?.Repaint(); EditorApplication.QueuePlayerLoopUpdate();
                if (!entered)
                {
                    Check(!SessionState.GetBool(Key + "entered", false), "Unexpected domain reload during graphical traversal.");
                    entered = true; SessionState.SetBool(Key + "entered", true);
                    selectedRoutes=VisualSmoke?SelectVisualRoutes(ui.Content):ui.Content.goldenRoutes;
                    report = new Report { startedUtc = DateTime.UtcNow.ToString("o"), contentVersion = ui.Content.version, sourceSha256 = ui.Content.sourceSha256,
                        visualSmoke=VisualSmoke,expectedGoldenRoutes=selectedRoutes.Length,expectedSafetyRoutes=VisualSmoke?0:2 };
                    if(VisualSmoke)report.scope="Visual smoke: exactly eight source-golden ASK routes, all four roles crossed with J/P; A DEEP, B BASIC, C/D BASE. Every selected beat and both decisions are compared at all three fixed GameViews with default .55s animation. Queued mouse role/method/Next and one GUI disk resume are included. Only encountered callbacks are claimed; this is not the full 28+2 GUI audit or an image-quality verdict.";
                    SetProfile(0, ui); return;
                }
                if (mode == "Start") { if (Fresh(ui)) StartRoute(ui); return; }
                if (mode == "Pointer") { DrivePointer(ui); return; }
                if (mode == "Resume") { VerifyResume(ui); return; }
                Drive(ui);
            }
            catch (Exception error) { Fail(error); }
        }

        static void StartRoute(C01ReworkPlayTest ui)
        {
            routeIndex++;
            int normalCount=selectedRoutes.Length;
            if (routeIndex >= normalCount+(VisualSmoke?0:2)) { Finish(); return; }
            bool safety=routeIndex>=normalCount;
            route = safety ? ui.Content.goldenRoutes.First(r=>r.roleId=="A"&&r.side=="J"&&r.nameKnown&&r.depth==(routeIndex==normalCount?"BASE":"BASIC")) : selectedRoutes[routeIndex];
            int craft = route.roleId == "A" ? route.depth == "DEEP" ? 28 : route.depth == "BASIC" ? 16 : 10 : 10;
            int stamina = route.roleId == "B" && route.depth == "BASIC" ? 16 : 10;
            if(safety){craft=28;stamina=16;}
            ui.BackToSetup(); ui.SetReviewConditions("검토자", craft, stamina, route.nameKnown);
            if(safety)ui.SetReviewSafety(routeIndex==normalCount+1,false);
            ui.BeginReview();
            Check(ui.Session != null && ui.Session.Phase == "Opening", "GUI BeginReview did not enter Opening.");
            Check(string.IsNullOrEmpty(ui.SaveFailure), ui.SaveFailure);
            worldConfirmed = route.side == "J";
            routeReport = new RouteReport { id=safety?"SAFETY_"+route.depth+"_"+route.id:route.id,sourceGoldenRouteId=route.id,role=route.roleId,side=route.side,depth=route.depth,initiallyKnown=route.nameKnown,worldConfirmed=worldConfirmed,safetyFixture=safety,craftFixture=craft,staminaFixture=stamina };
            readingIndex = callbackIndex = 0; cursor = ""; timingExemptCursor = "";
            CallbackBeats.Clear(); ProfilesSeen.Clear(); mode = "Drive"; Mark(ui);
        }

        static C01ReworkGoldenRoute[] SelectVisualRoutes(C01ReworkContent content)
        {
            var result=new List<C01ReworkGoldenRoute>();
            foreach(string roleId in new[]{"A","B","C","D"})
                foreach(string side in new[]{"J","P"})
                {
                    string depth=roleId=="A"?"DEEP":roleId=="B"?"BASIC":"BASE";
                    result.Add(content.goldenRoutes.Single(r=>r.roleId==roleId&&r.side==side&&r.depth==depth&&!r.nameKnown));
                }
            Check(result.Count==8&&result.Select(r=>r.id).Distinct().Count()==8,"Visual smoke source-golden selection is not exactly eight unique routes.");
            return result.ToArray();
        }
        static bool ShouldResume(string label)=>routeIndex==0&&!Resumed.Contains(label)&&(!VisualSmoke||label=="method-intent");
        static string VisualShot(C01ReworkPlayTest ui)
        {
            if(!VisualSmoke)return "";
            string phase=ui.Session.Phase;
            bool method=phase=="Method"&&ui.Session.State.beatIndex==ui.Session.CurrentMethod.beats.Length-1;
            bool outcome=phase=="Outcome"&&ui.Session.State.beatIndex==0;
            return method||outcome?"visual-"+(method?"method-":"outcome-")+route.id+"-"+Widths[profile]+"x"+Heights[profile]:"";
        }

        static void Drive(C01ReworkPlayTest ui)
        {
            Check(ui.Session != null && !ui.IsSetup, "Review unexpectedly returned to setup.");
            Check(string.IsNullOrEmpty(ui.SaveFailure), "GUI save failure: " + ui.SaveFailure);
            var session = ui.Session; var beat = session.CurrentBeat;
            if (cursor != session.CursorKey)
            {
                cursor = session.CursorKey; ProfilesSeen.Clear(); SetProfile(0, ui); return;
            }
            // Observe the real Update-driven animation, never call PerformCurrentBeat here.
            if (beat != null && !ui.AnimationComplete && cursor != timingExemptCursor)
            {
                Check(!session.State.performedBeatIds.Contains(beat.id), "Beat performed before default animation completed: " + beat.id);
                Check(!ui.CanContinue, "Next became enabled before animation completion.");
                report.animationBlockedSamples++;
            }
            if (!Fresh(ui)) return;
            // Freeze each selected visual checkpoint until its normal animation completes,
            // then capture the same performed spatial state at all three resolutions.
            string visualShot=VisualShot(ui);
            if(visualShot!=""&&!ui.CanContinue)return;
            VerifyRendered(ui);
            if (pendingCapture != "") { if (!FinishCapture(ui)) return; }
            if (!ProfilesSeen.Contains(profile))
            {
                if (session.Phase == "RoleChoice" && routeIndex == 0 &&
                    !Capture(ui,"role-choice-"+Widths[profile]+"x"+Heights[profile])) return;
                if(visualShot!=""&&!Capture(ui,visualShot))return;
                ProfilesSeen.Add(profile);
                if (ProfilesSeen.Count < 3) { SetProfile(ProfilesSeen.Count,ui); return; }
                SetProfile(0,ui); return;
            }
            if (profile != 0) { SetProfile(0,ui); return; }
            Check(ProfilesSeen.Count == 3, "A GUI cursor was not checked at all three viewports.");

            if (session.Phase == "RoleChoice")
            {
                Check(session.State.jobEvidenceCount == 0 && session.State.styleEvidenceCount == 0, "Evidence exists before role selection.");
                if (routeIndex == 0 && report.pointerRoles == 0)
                {
                    int index=Array.FindIndex(ui.Content.roles,r=>r.id==route.roleId);
                    BeginPointer(ui,"Role",ui.ChoiceRects[index]); return;
                }
                Check(ui.ChooseRole(route.roleId), "Public GUI role choice failed."); report.publicRoles++; routeReport.decisions++;
                Snapshot(ui,"role-intent-only"); Mark(ui); return;
            }
            if (session.Phase == "MethodChoice")
            {
                if (routeIndex == 0 && !Capture(ui,"method-choice")) return;
                Check(session.State.jobEvidenceCount == 0 && session.State.styleEvidenceCount == 0, "Role intent incorrectly granted evidence.");
                if (routeIndex == 0 && report.pointerMethods == 0)
                {
                    int index=Array.FindIndex(session.CurrentRole.methods,m=>m.side==route.side);
                    BeginPointer(ui,"Method",ui.ChoiceRects[index]); return;
                }
                Check(ui.ChooseMethod(route.side), "Public GUI method choice failed."); report.publicMethods++; routeReport.decisions++;
                Check(session.State.jobEvidenceCount == 0 && session.State.styleEvidenceCount == 0, "Method intent incorrectly granted evidence.");
                Snapshot(ui,"method-intent-only");
                if(ShouldResume("method-intent")) { Resume(ui,"method-intent"); return; }
                Mark(ui); return;
            }
            if (session.Phase == "LifeReady")
            {
                Check(readingIndex == route.beats.Length && readingIndex == (route.nameKnown?19:21), "GUI reading count differs from approved 19/21.");
                Check(routeReport.decisions == 2, "A route had other than two decisions.");
                VerifyCompleted(ui,false);
                if(ShouldResume("event-completed")) { Resume(ui,"event-completed"); return; }
                Snapshot(ui,"event-completed");
                var callback=ui.Content.FindCallback(session.SelectedOutcome.callbackId);
                CallbackBeats.AddRange(ui.Content.namePrefix);
                CallbackBeats.AddRange(worldConfirmed?callback.confirmed:callback.fallback);
                Check(ui.VisitGaius(worldConfirmed),"GUI life visit failed."); Mark(ui); return;
            }
            if (session.Phase == "Complete")
            {
                VerifyCompleted(ui,true);
                Check(callbackIndex==CallbackBeats.Count,"Callback rendered beat count differs.");
                string before=JsonUtility.ToJson(session.State);
                Check(!ui.VisitGaius(!worldConfirmed) && JsonUtility.ToJson(session.State)==before,"Consumed callback replayed or mutated the receipt.");
                Check(!ui.Next() && JsonUtility.ToJson(session.State)==before,"Complete GUI advanced twice.");
                CallbackCoverage.Add(session.SelectedOutcome.callbackId+"|"+(worldConfirmed?"confirmed":"fallback"));
                Snapshot(ui,"callback-consumed-once"); routeReport.readingUnits=readingIndex;
                report.routeResults.Add(routeReport); if(routeReport.safetyFixture)report.extraSafetyRoutes++;else report.routes++; WriteReport();
                ui.BackToSetup(); mode="Start"; Mark(ui); return;
            }
            Check(beat!=null,"Unknown GUI phase without a beat: "+session.Phase);
            if (session.Phase=="Setup" && !session.CanAdvance && ShouldResume("role-intent"))
            { Resume(ui,"role-intent"); return; }
            if (!ui.CanContinue) return;
            VerifyPerformed(ui);
            if(session.Phase=="Outcome" && session.State.beatIndex==0 && !Capture(ui,"outcome-"+route.roleId+"-"+route.depth))return;
            if(routeReport.safetyFixture && session.Phase=="Outcome" && session.State.beatIndex==0 && !Capture(ui,"safety-high-stat-"+route.depth))return;
            if(session.Phase=="Name" && !Capture(ui,route.nameKnown?"name-known":"name-ask"))return;
            if(session.Phase=="Callback" && session.State.beatIndex==1 && !Capture(ui,worldConfirmed?"life-confirmed":"life-fallback"))return;
            if(session.Phase=="Method" && beat.id==session.CurrentMethod.firstPerformanceBeatId && ShouldResume("first-performance"))
            {Snapshot(ui,"first-performance");Resume(ui,"first-performance");return;}
            if(session.Phase=="Outcome" && session.State.beatIndex==0 && ShouldResume("actual-outcome"))
            {Snapshot(ui,"actual-outcome");Resume(ui,"actual-outcome");return;}
            if(session.Phase=="Callback" && session.State.beatIndex==0 && ShouldResume("callback-cursor"))
            {Resume(ui,"callback-cursor");return;}
            if(routeIndex==0 && report.pointerNexts==0) { BeginPointer(ui,"Next",ui.AdvanceRect);return; }
            RecordBeat(ui); Check(ui.Next(),"Public GUI Next failed."); report.publicNexts++; Mark(ui);
        }

        static C01ReworkBeat ExpectedBeat(C01ReworkPlayTest ui)
        {
            if(ui.Session.Phase=="Callback")
            { Check(callbackIndex<CallbackBeats.Count,"Extra callback beat.");return CallbackBeats[callbackIndex]; }
            Check(readingIndex<route.beats.Length,"Extra main story beat.");return route.beats[readingIndex];
        }
        static void VerifyRendered(C01ReworkPlayTest ui)
        {
            Check(ui.TextFits,"Text overflow at "+Widths[profile]+"x"+Heights[profile]+": "+ui.OverflowDetail);
            report.layoutChecks++;
            var session=ui.Session;
            if(session.CurrentBeat!=null)
            {
                var expected=ExpectedBeat(ui);
                Check(JsonUtility.ToJson(session.CurrentBeat)==JsonUtility.ToJson(expected),"Golden beat/order mismatch: "+route.id+" index "+readingIndex);
                string text=expected.text.Replace("[PLAYER_NAME]","검토자");
                string speaker=expected.speaker=="PLAYER"?"검토자":expected.speaker??"";
                Check(ui.PresentedText==text && ui.PresentedSpeaker==speaker,"Actually rendered text/speaker differs: "+expected.id);
            }
            if(session.Phase=="RoleChoice"||session.Phase=="MethodChoice")
            {
                int length=session.Phase=="RoleChoice"?4:2;
                Check(ui.ChoiceRects.Length==length,"Choice rectangles missing.");
                foreach(Rect rect in ui.ChoiceRects)
                    Check(rect.width>0&&rect.height>0&&rect.x>=0&&rect.y>=0&&rect.xMax<=1280&&rect.yMax<=720,"Choice outside virtual viewport.");
            }
        }
        static void VerifyPerformed(C01ReworkPlayTest ui)
        {
            var session=ui.Session;var state=session.State;var beat=session.CurrentBeat;
            Check(session.CanAdvance&&ui.AnimationComplete&&state.performedBeatIds.Contains(beat.id),"Enabled GUI beat lacks actual performance.");
            foreach(string tag in beat.visual??Array.Empty<string>())Check(ui.VisualState.Contains(tag),"Performed visual state missing: "+tag);
            int first=Array.FindIndex(route.beats,b=>b.id==session.CurrentMethod?.firstPerformanceBeatId);
            bool evidence=first>=0&&(session.Phase=="Callback"||readingIndex>=first);
            Check(state.jobEvidenceCount==(evidence?1:0)&&state.styleEvidenceCount==(evidence?1:0),"Evidence is not paired with first actual performance.");
            Check(state.evidenceReceiptIds.Count==(evidence?1:0),"Evidence receipt duplicated.");
            if(evidence)Check(state.jobId==session.CurrentRole.jobId&&state.styleAxis=="JP"&&state.styleSide==route.side,"Actual job/JP evidence differs.");
            int outcome=Array.FindIndex(route.beats,b=>b.id==session.SelectedOutcome?.beats[0].id);
            bool actual=outcome>=0&&(session.Phase=="Callback"||readingIndex>=outcome);
            Check(state.actualDepth==(actual?route.depth:"NONE"),"Actual depth recorded before/after wrong beat.");
            if(actual)Check(state.actualActions.SequenceEqual(session.SelectedOutcome.actualActions),"Actual action receipt differs from completed outcome.");
            else Check(state.actualActions.Count==0,"Actions exist before their performance.");
            int introduction=Array.FindIndex(route.beats,b=>b.id=="NAME_A02");
            bool knows=route.nameKnown||introduction>=0&&(session.Phase=="Callback"||readingIndex>introduction);
            Check(state.npcNameKnown==knows,"Name memory timing differs from actual introduction.");
            if(session.Phase!="Callback")Check(!state.eventCompleted&&state.completionReceiptIds.Count==0,"Event completed before closing was advanced.");
            else Check(!state.callbackConsumed&&state.callbackReceiptIds.Count==0,"Callback consumed before all displayed text was read.");
            Check(session.Validate(out string reason),"Invalid performed state: "+reason);
        }
        static void VerifyCompleted(C01ReworkPlayTest ui,bool callback)
        {
            var state=ui.Session.State;
            Check(state.eventCompleted&&state.callbackQualified&&state.completionReceiptIds.Count==1,"Event completion receipt is not exactly one.");
            Check(state.actualDepth==route.depth&&state.actualActions.SequenceEqual(ui.Session.SelectedOutcome.actualActions),"Completed outcome/actions differ.");
            Check(state.jobEvidenceCount==1&&state.styleEvidenceCount==1&&state.evidenceReceiptIds.Count==1,"Completed evidence differs.");
            Check(state.npcNameKnown&&state.callbackConsumed==callback&&state.callbackReceiptIds.Count==(callback?1:0),"Name or callback consumption differs.");
            Check(state.abilitySource=="fixture"&&state.craftSnapshot==routeReport.craftFixture&&state.staminaSnapshot==routeReport.staminaFixture,"GUI fixture was relabeled as normal growth or its frozen stats changed.");
            if(routeReport.safetyFixture)
                Check(state.craftSnapshot==28&&state.staminaSnapshot==16&&!state.allowDeep&&state.allowBasic==(route.depth=="BASIC"),"Safety fallback lowered a fixture stat or used the wrong permission.");
        }
        static void RecordBeat(C01ReworkPlayTest ui)
        {
            var beat=ExpectedBeat(ui);var receipt=new BeatReceipt{id=beat.id,phase=ui.Session.Phase,speaker=ui.PresentedSpeaker,text=ui.PresentedText,viewportMask=7,performed=ui.Session.CanAdvance};
            if(ui.Session.Phase=="Callback"){routeReport.callback.Add(receipt);callbackIndex++;report.renderedCallbackBeats++;}
            else{routeReport.main.Add(receipt);readingIndex++;report.renderedMainBeats++;}
        }
        static void Snapshot(C01ReworkPlayTest ui,string label)=>routeReport.states.Add(new StateReceipt{label=label,stateJson=JsonUtility.ToJson(ui.Session.State)});

        static void Resume(C01ReworkPlayTest ui,string label)
        {
            var previous=ui.Session;resumeJson=JsonUtility.ToJson(previous.State);resumeLabel=label;
            Check(ui.SaveReview(),"GUI save failed at "+label);ui.BackToSetup();Check(ui.IsSetup,"BackToSetup failed.");
            Check(ui.ResumeReview(),"GUI disk resume failed at "+label+": "+ui.SaveFailure);
            Check(!ReferenceEquals(previous,ui.Session),"Resume reused the previous session object.");
            Check(JsonUtility.ToJson(ui.Session.State)==resumeJson,"Disk resume immediately changed saved state: "+label);
            resumePhase=ui.Session.Phase;resumeBeat=ui.Session.CurrentBeat?.id??"";resumeCursor=ui.Session.CursorKey;
            timingExemptCursor=ui.Session.CanAdvance?resumeCursor:""; Resumed.Add(label); mode="Resume";cursor="";ProfilesSeen.Clear();Mark(ui);
        }
        static void VerifyResume(C01ReworkPlayTest ui)
        {
            if(!Fresh(ui))return;
            Check(ui.Session.Phase==resumePhase&&(ui.Session.CurrentBeat?.id??"")==resumeBeat&&ui.Session.CursorKey==resumeCursor,"Resumed GUI did not retain the saved cursor: "+resumeLabel);
            var beat=ui.Session.CurrentBeat;
            if(beat!=null)
                Check(ui.PresentedText==beat.text.Replace("[PLAYER_NAME]","검토자")&&ui.PresentedSpeaker==(beat.speaker=="PLAYER"?"검토자":beat.speaker??""),"Resumed GUI cursor did not render saved text.");
            Check(ui.TextFits,"Resumed GUI overflow: "+ui.OverflowDetail);
            report.guiDiskResumes.Add(new ResumeReceipt{label=resumeLabel,route=route.id,phase=ui.Session.Phase,beat=beat?.id??"",stateSha256=C01ReworkSession.Sha256(resumeJson),distinctSessionObject=true,identicalState=true,actualRenderedCursor=true});
            mode="Drive";Mark(ui);
        }

        static void BeginPointer(C01ReworkPlayTest ui,string kind,Rect virtualRect)
        {
            float scale=Mathf.Min(Screen.width/1280f,Screen.height/720f);
            pointerPosition=new Vector2((Screen.width-1280*scale)*.5f+virtualRect.center.x*scale,(Screen.height-720*scale)*.5f+virtualRect.center.y*scale);
            pointerKind=kind;pointerCursor=ui.Session.CursorKey;pointerStep=0;pointerDeadline=EditorApplication.timeSinceStartup+10;
            mode="Pointer";QueuePointer(EventType.MouseDown);Mark(ui);
        }
        static void DrivePointer(C01ReworkPlayTest ui)
        {
            Check(EditorApplication.timeSinceStartup<pointerDeadline,"Queued actual mouse click did not reach GUI: "+pointerKind);
            if(!Fresh(ui))return;
            if(pointerStep==0){QueuePointer(EventType.MouseUp);pointerStep=1;Mark(ui);return;}
            if(ui.Session.CursorKey==pointerCursor)return;
            report.actualQueuedMouse.Add(new PointerReceipt{action=pointerKind,route=route.id,beforeCursor=pointerCursor,afterCursor=ui.Session.CursorKey,x=pointerPosition.x,y=pointerPosition.y,width=Screen.width,height=Screen.height});
            if(pointerKind=="Role")
            {Check(ui.Session.Phase=="Setup"&&ui.Session.State.roleId==route.roleId,"Mouse role selected wrong action.");report.pointerRoles++;routeReport.decisions++;Snapshot(ui,"mouse-role-intent-only");}
            else if(pointerKind=="Method")
            {
                Check(ui.Session.Phase=="Method"&&ui.Session.State.methodSide==route.side,"Mouse method selected wrong action.");
                Check(ui.Session.State.jobEvidenceCount==0&&ui.Session.State.styleEvidenceCount==0,"Mouse intent granted evidence.");report.pointerMethods++;routeReport.decisions++;
                mode="Drive";Resume(ui,"method-intent");return;
            }
            else
            {
                // The painted old beat was verified before the actual queued click.
                var expected=route.beats[readingIndex++];
                routeReport.main.Add(new BeatReceipt{id=expected.id,phase="Opening",speaker=expected.speaker=="PLAYER"?"검토자":expected.speaker??"",text=expected.text.Replace("[PLAYER_NAME]","검토자"),viewportMask=7,performed=true});
                report.renderedMainBeats++;report.pointerNexts++;
            }
            mode="Drive";Mark(ui);
        }
        static void QueuePointer(EventType type)
        {
            EditorGUIUtility.QueueGameViewInputEvent(new Event{type=type,button=0,mousePosition=pointerPosition,clickCount=1});
            window.Repaint();EditorApplication.QueuePlayerLoopUpdate();
        }

        static bool Capture(C01ReworkPlayTest ui,string label)
        {
            if(Captured.Contains(label))return true;
            if(pendingCapture!="")return FinishCapture(ui);
            pendingCaptureLabel=label;pendingCapture=Path.Combine(Folder,label+".png");
            ScreenCapture.CaptureScreenshot(pendingCapture);window.Repaint();EditorApplication.QueuePlayerLoopUpdate();return false;
        }
        static bool FinishCapture(C01ReworkPlayTest ui)
        {
            if(!File.Exists(pendingCapture)||new FileInfo(pendingCapture).Length<100)return false;
            byte[] data;
            try{data=File.ReadAllBytes(pendingCapture);}catch(IOException){return false;}
            Check(data.Length>24&&data[0]==137&&data[1]==80&&data[2]==78&&data[3]==71,"Invalid screenshot PNG.");
            int width=(data[16]<<24)|(data[17]<<16)|(data[18]<<8)|data[19],height=(data[20]<<24)|(data[21]<<16)|(data[22]<<8)|data[23];
            Check(width==Screen.width&&height==Screen.height,"Screenshot size differs from checked viewport.");
            report.screenshots.Add(new Shot{label=pendingCaptureLabel,path=pendingCapture,route=route.id,beat=ui.Session.CurrentBeat?.id??"",phase=ui.Session.Phase,width=width,height=height});
            Captured.Add(pendingCaptureLabel);pendingCapture=pendingCaptureLabel="";return true;
        }
        static void Mark(C01ReworkPlayTest ui){waitDraw=ui.DrawCount;waitFrame=Time.frameCount;window?.Repaint();EditorApplication.QueuePlayerLoopUpdate();}
        static bool Fresh(C01ReworkPlayTest ui)
        {
            if(Screen.width!=Widths[profile]||Screen.height!=Heights[profile])
            {Check(EditorApplication.timeSinceStartup<viewportDeadline,"Fixed GameView resize timed out.");return false;}
            return ui.DrawCount>waitDraw&&Time.frameCount>waitFrame;
        }
        static void SetProfile(int value,C01ReworkPlayTest ui)
        {
            var assembly=typeof(EditorWindow).Assembly;
            var viewType=assembly.GetType("UnityEditor.GameView");
            Check(viewType!=null,"GameView type unavailable.");
            if(sizeIndices==null)
            {
                var sizesType=assembly.GetType("UnityEditor.GameViewSizes");var groupType=assembly.GetType("UnityEditor.GameViewSizeGroupType");
                var sizeType=assembly.GetType("UnityEditor.GameViewSize");var kindType=assembly.GetType("UnityEditor.GameViewSizeType");
                Check(sizesType!=null&&groupType!=null&&sizeType!=null&&kindType!=null,"Fixed GameView reflection API unavailable.");
                var singleton=typeof(ScriptableSingleton<>).MakeGenericType(sizesType);
                var sizes=singleton.GetProperty("instance",BindingFlags.Public|BindingFlags.Static).GetValue(null);
                var group=sizesType.GetMethod("GetGroup",Flags).Invoke(sizes,new[]{Enum.Parse(groupType,"Standalone")});
                var add=group.GetType().GetMethod("AddCustomSize",Flags);
                var constructor=sizeType.GetConstructor(Flags,null,new[]{kindType,typeof(int),typeof(int),typeof(string)},null);
                Check(add!=null&&constructor!=null,"Fixed GameView constructor unavailable.");sizeIndices=new int[3];
                for(int i=0;i<3;i++)
                {
                    add.Invoke(group,new[]{constructor.Invoke(new[]{Enum.Parse(kindType,"FixedResolution"),(object)Widths[i],Heights[i],"WF03 "+Widths[i]+"x"+Heights[i]})});
                    sizeIndices[i]=(int)group.GetType().GetMethod("GetTotalCount",Flags).Invoke(group,null)-1;
                }
            }
            window=EditorWindow.GetWindow(viewType,true);window.position=new Rect(60,40,1360,850);
            var selection=viewType.GetProperty("selectedSizeIndex",Flags);Check(selection!=null,"GameView selectedSizeIndex unavailable.");
            selection.SetValue(window,sizeIndices[value]);window.Show();window.Focus();window.Repaint();
            profile=value;viewportDeadline=EditorApplication.timeSinceStartup+20;Mark(ui);
        }

        static void Finish()
        {
            int expectedRoutes=VisualSmoke?8:28,expectedSafety=VisualSmoke?0:2;
            Check(report.routes==expectedRoutes&&report.extraSafetyRoutes==expectedSafety&&report.routeResults.Count==expectedRoutes+expectedSafety,"GUI route coverage differs from the requested "+(VisualSmoke?"eight-route visual smoke":"28+2 full audit")+".");
            Check(report.pointerRoles>=1&&report.pointerMethods>=1&&report.pointerNexts>=1,"Missing queued actual mouse input coverage.");
            Check(report.guiDiskResumes.Count>=(VisualSmoke?1:4),"Insufficient GUI disk resume coverage for requested mode.");
            Check(CallbackCoverage.Count==(VisualSmoke?8:14),"Rendered callback variants differ from selected route scope.");
            Check(report.animationBlockedSamples>0,"No pre-animation input block was observed.");
            string[] requiredShots=VisualSmoke
                ?new[]{"role-choice-1280x720","role-choice-960x540","role-choice-800x450","method-choice","outcome-A-DEEP","outcome-B-BASIC","outcome-C-BASE","outcome-D-BASE","name-ask","life-confirmed","life-fallback"}
                :new[]{"role-choice-1280x720","role-choice-960x540","role-choice-800x450","method-choice","outcome-A-BASE","outcome-A-BASIC","outcome-A-DEEP","outcome-B-BASE","outcome-B-BASIC","outcome-C-BASE","outcome-D-BASE","name-known","name-ask","life-confirmed","life-fallback","safety-high-stat-BASE","safety-high-stat-BASIC"};
            foreach(string label in requiredShots)
                Check(Captured.Contains(label),"Missing screenshot: "+label);
            if(VisualSmoke)
                foreach(var golden in selectedRoutes)
                    foreach(string phase in new[]{"method","outcome"})
                        for(int i=0;i<3;i++)
                            Check(Captured.Contains("visual-"+phase+"-"+golden.id+"-"+Widths[i]+"x"+Heights[i]),"Missing performed visual checkpoint: "+golden.id+" "+phase+" "+Widths[i]);
            report.callbackVariants=CallbackCoverage.OrderBy(x=>x).ToList();report.status="PASS";report.finishedUtc=DateTime.UtcNow.ToString("o");WriteReport();
            SessionState.SetBool(Key+"active",false);EditorApplication.update-=Tick;
            Debug.Log("[UDT3 G2] C01 REAL GUI PLAY AUDIT PASS | "+(VisualSmoke?"Mode:visualSmoke8 | Routes:8":"Routes:28+2safety")+" | Viewports:3 each cursor | Mouse:role/method/next | DefaultAnimation:.55 | Evidence/action/name/callback receipts | "+Folder);
            EditorApplication.Exit(0);
        }
        static void Check(bool condition,string message)
        {if(report!=null)report.assertions++;if(!condition)throw new InvalidOperationException(message);}
        static void WriteReport()
        {
            if(report==null||string.IsNullOrEmpty(Folder))return;
            string json=JsonUtility.ToJson(report,true);File.WriteAllText(Path.Combine(Folder,"play-audit.json"),json);
            File.WriteAllText(Path.Combine(Path.GetDirectoryName(Folder),report.visualSmoke?"LATEST-VISUAL-SMOKE-RESULT.json":"LATEST-RESULT.json"),json);
        }
        static void Fail(Exception error)
        {
            SessionState.SetBool(Key+"active",false);EditorApplication.update-=Tick;Application.logMessageReceived-=Log;
            if(report==null)
            {
                report=new Report{visualSmoke=VisualSmoke,expectedGoldenRoutes=VisualSmoke?8:28,expectedSafetyRoutes=VisualSmoke?0:2};
                if(VisualSmoke)report.scope="Requested eight-route visual smoke; startup failed before graphical traversal initialization. No GUI coverage claimed.";
            }
            report.status="FAIL";report.failure=error.ToString();report.finishedUtc=DateTime.UtcNow.ToString("o");
            try{WriteReport();}catch(Exception writeError){Debug.LogError("[UDT3 G2] Audit report write failed: "+writeError.Message);}
            Debug.LogError("[UDT3 G2] C01 REAL GUI PLAY AUDIT FAIL | "+error.Message);EditorApplication.Exit(1);
        }
    }
}
#endif

