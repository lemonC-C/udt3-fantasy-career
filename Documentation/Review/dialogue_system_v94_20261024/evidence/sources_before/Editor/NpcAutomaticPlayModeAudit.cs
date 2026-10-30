#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UDT3.Core;
using UDT3.DebugTools;
using UDT3.Runtime;
using UDT3.State;
namespace UDT3.EditorTools
{
    [InitializeOnLoad]
    public static class NpcAutomaticPlayModeAudit
    {
        private const string Prefix="UDT3.NpcAutomaticPlayAudit.";
        private static readonly int[] Widths={1100,800}, Heights={799,480};
        private static bool Active=>SessionState.GetBool(Prefix+"Active",false);
        private static int Stage=>Int("Stage");
        private static int Phase=>Int("Phase");
        private static int Fixture=>Int("Fixture");
        private static int Profile=>Int("Profile");
        private static int Round=>Int("Round");
        private static string Npc=>Npc13Stage0Audit.Npcs()[Fixture];
        private static RoutineDialogueDefinition Current=>Npc13Stage0Audit.ForNpc(Npc,false)[Round];
        private static double Elapsed=>EditorApplication.timeSinceStartup-SessionState.GetFloat(Prefix+"StageStart",0);
        private static string LifePath=>ProtectedPath(6);
        private static string ProtectedPath(int index)=>index==0?RunStateFileStore.GetDebugSavePath():
            Path.Combine(Application.persistentDataPath,RunStateFileStore.DebugFolderName,
            new[]{"", "life_slot0.json", "gaius_first_visit_slot0.json", "npc_first_visit_slot0.json",RoutineSituationPlayTestMenu.SaveFileName,Npc13SituationPlayTestMenu.SaveFileName,Npc13AutomaticPlayTestMenu.SaveFileName}[index]);
        static NpcAutomaticPlayModeAudit(){if(Active)Attach();}
        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated();
            Check(!EditorApplication.isPlayingOrWillChangePlaymode && !Active && SystemInfo.graphicsDeviceType!=GraphicsDeviceType.Null,"Graphics/edit mode required.");
            string folder=Argument("-stage0Screenshots");Check(Path.IsPathRooted(folder),"Screenshot path required.");
            Put("ScreenshotDirectory",folder);Put("OriginalStartScene",AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene));
            Put("Error","");Put("CaptureToken","");
            foreach(string key in new[]{"Fixture","Profile","Phase","Entries","Captures","RenderedLines","Calendars","Restarts","ExpectedErrors","Round","Regulars","Micros","LifecyclePhase","LifecycleResets"})Set(key,0);
            for(int f=0;f<7;f++){Put("Original"+f,RoutineDialogueAudit.Fingerprint(ProtectedPath(f)));for(int p=0;p<3;p++)Backup(f,p);}
            SessionState.SetBool(Prefix+"Active",true);SessionState.SetFloat(Prefix+"Deadline",(float)EditorApplication.timeSinceStartup+1500);
            Attach();try{Prepare();SetStage(10);EditorApplication.delayCall+=Enter;}catch(Exception e){Fail(e.Message);}
        }
        private static void Attach()
        {
            EditorApplication.update-=Tick;EditorApplication.update+=Tick;
            EditorApplication.playModeStateChanged-=OnPlay;EditorApplication.playModeStateChanged+=OnPlay;
            Application.logMessageReceived-=CaptureLog;Application.logMessageReceived+=CaptureLog;
        }
        private static void Prepare()
        {
            var state=Npc13Stage0Audit.NewFixture(Npc);Check(RunStateFileStore.TrySave(state,LifePath,out _),"Fixture save failed.");
            Put("InitialPlayer",JsonUtility.ToJson(state.PlayerState));Put("InitialMemory",JsonUtility.ToJson(state.MemoryState));
            Put("InitialRelations",JsonUtility.ToJson(state.RelationStates));Put("First",JsonUtility.ToJson(state.RoutineDialogue.Completed[0]));
            Set("Phase",0);Set("Profile",0);Set("Round",0);
        }
        private static void Enter(){if(!Active)return;try{ShowGameView();Npc13AutomaticPlayTestMenu.StartTest();}catch(Exception e){Fail(e.Message);}}
        private static void OnPlay(PlayModeStateChange state)
        {if(!Active||state!=PlayModeStateChange.EnteredPlayMode)return;Application.runInBackground=true;Set("Entries",Int("Entries")+1);SetStage(11);Set("WaitDraw",0);Set("WaitFrame",0);ShowGameView();}
        private static void Restart(){Set("Restarts",Int("Restarts")+1);SetStage(13);EditorApplication.isPlaying=false;}
        private static void Tick()
        {
            if(!Active)return;
            try
            {
                if(Stage==99){if(!EditorApplication.isPlayingOrWillChangePlaymode||Elapsed>12)Finish(false);return;}
                Check(EditorApplication.timeSinceStartup<SessionState.GetFloat(Prefix+"Deadline",0),"Stage0 Play timed out.");Check(Get("Error")=="",Get("Error"));
                if(Stage==12||Stage==13)
                {
                    if(EditorApplication.isPlayingOrWillChangePlaymode||Elapsed<.5)return;
                    if(Stage==12){if(Fixture==12){Finish(true);return;}Set("Fixture",Fixture+1);Prepare();}
                    SetStage(10);EditorApplication.delayCall+=Enter;return;
                }
                if(Stage!=11||!EditorApplication.isPlaying||Elapsed<.35)return;
                var ui=UnityEngine.Object.FindAnyObjectByType<HalfMonthPlanPlayTest>(FindObjectsInactive.Include);
                Check(ui!=null&&ui.Progression!=null&&ui.PersistenceEnabled&&ui.LifeSavePath==LifePath,"Separate Stage0 host missing.");
                if(!RepaintReady(ui))return;Check(!ui.IsSaveBlocked,"Save blocked: "+ui.Feedback);
                if(ui.IsVisitPurchaseOpen){Check(ui.CloseVisitPurchaseMenu(),"Leave optional book shop without purchase failed.");Mark(ui);return;}
                if(Phase==6){Tail(ui);return;}
                if(!ui.IsVisitReady||ui.IsScreenTransitioning)return;
                Bounds(ui);
                if(CheckLifecycleInputReset(ui))return;
                var d=Current;
                if(Phase==0||Phase==1)
                {
                    Put("InitialPlayer",JsonUtility.ToJson(ui.Player));
                    Check(ui.AutomaticTestEnabled&&!ui.IsAwaitingRoutineSituation&&ui.SituationCandidates.Count==0&&ui.RoutineDialogue?.Definition.SceneId==d.SceneId,"Automatic dialogue not selected.");
                    Check(!ui.ChooseRoutineSituation(d.SceneId)&&!ui.AdvanceActivity()&&!ui.StartNextPlan()&&!ui.ContinueAfterResults(),"Automatic pending dialogue bypassed.");
                    if(Phase==0)
                    {
                        if(!CaptureOnce("automatic-opening-"+Fixture+"-"+Widths[Profile]))return;
                        if(Profile==0){Set("Profile",1);ShowGameView();Mark(ui);return;}
                        Set("Phase",1);if(Fixture==0){Restart();return;}
                    }
                    if(Fixture==0)FailedSave(ui,()=>ui.AdvanceRoutineDialogue());
                    Put("Snapshot",JsonUtility.ToJson(ui.LifeRunState.RoutineDialogue));Set("Phase",2);
                    if(Fixture==0 && Round==0)Restart();else Mark(ui);return;
                }
                var dialogue=ui.RoutineDialogue;
                Check(dialogue!=null&&dialogue.Definition.SceneId==d.SceneId&&dialogue.Progress.Situation.ConfirmedText==d.SituationText,"Situation resume changed.");
                Check(ui.LifeRunState.RoutineDialogue.Completed.Count==1+Round*2,"Unfinished dialogue completed early.");
                Check(ui.IsVisitPresentation&&ui.LastResultPanelRects.Count==0&&ui.LastActivityMediaRect.width==Screen.width,"Visit is not fullscreen.");
                if(Phase==2)
                {Check(Get("Snapshot")==JsonUtility.ToJson(ui.LifeRunState.RoutineDialogue),"Restart changed active occurrence.");Set("Phase",3);Mark(ui);return;}
                if(Phase==3)
                {
                    if(dialogue.CurrentNode.Kind!="Choice"){Read(ui);Check(ui.AdvanceRoutineDialogue(),"Opening failed.");Mark(ui);return;}
                    foreach(var choice in dialogue.Choices)Check(Contains(ui.LastActivityResultLabels,choice.Text),"Choice not drawn.");
                    if(!CaptureOnce("choice-"+Fixture+"-"+Round+"-"+Widths[Profile]))return;
                    if(Profile==1){Set("Profile",0);ShowGameView();Mark(ui);return;}
                    string id=dialogue.Choices[Round%3].ChoiceId;Put("Choice",id);
                    if(Fixture==1 && Round==0)FailedSave(ui,()=>ui.ChooseRoutineDialogueOption(id));else Check(ui.ChooseRoutineDialogueOption(id),"Choice failed.");
                    Check(!ui.ChooseRoutineDialogueOption(id),"Stale choice accepted.");Set("Phase",4);Mark(ui);return;
                }
                if(Phase==4)
                {
                    Read(ui);Check(dialogue.Progress.ChoiceId==Get("Choice"),"Choice changed.");
                    if(!dialogue.CanComplete){Check(ui.AdvanceRoutineDialogue(),"Reply failed.");Mark(ui);return;}
                    if(!CaptureOnce("last-line-"+Fixture+"-"+Round))return;
                    Put("Snapshot",JsonUtility.ToJson(ui.LifeRunState.RoutineDialogue));Set("Phase",5);
                    if(Fixture==0 && Round==0)Restart();else Mark(ui);return;
                }
                if(Phase==5)
                {
                    Check(dialogue.CanComplete&&Get("Snapshot")==JsonUtility.ToJson(ui.LifeRunState.RoutineDialogue),"Final resume changed.");
                    if(Fixture==2 && Round==0)FailedSave(ui,()=>ui.AdvanceRoutineDialogue());
                    Check(ui.AdvanceRoutineDialogue()&&!ui.AdvanceRoutineDialogue(),"Completion exit failed or duplicated.");
                    Check(ui.LifeRunState.RoutineDialogue.Completed.Count==2+Round*2&&ui.LifeRunState.RoutineDialogue.Completed[1+Round*2].ChoiceId==Get("Choice"),"Occurrence not committed once.");
                    Check(JsonUtility.ToJson(ui.Player)==Get("InitialPlayer")&&JsonUtility.ToJson(ui.LifeRunState.MemoryState)==Get("InitialMemory")&&
                        JsonUtility.ToJson(ui.LifeRunState.RelationStates)==Get("InitialRelations"),"Dialogue added resources/relation/memory.");
                    Set("Regulars",Int("Regulars")+1);Set("Phase",6);Mark(ui);return;
                }
            }
            catch(Exception e){Fail("Fixture "+Fixture+" phase "+Phase+": "+e.Message);}
        }
        private static void Read(HalfMonthPlanPlayTest ui)
        {
            string text=ui.RoutineDialogue.CurrentText;
            Check(ui.PresentedActivityResultText==text&&Contains(ui.LastActivityResultLabels,text),"Source line not rendered.");
            Set("RenderedLines",Int("RenderedLines")+1);
        }
        private static bool CheckLifecycleInputReset(HalfMonthPlanPlayTest ui)
        {
            if(Fixture!=0||Int("LifecyclePhase")==2)return false;
            if(Int("LifecyclePhase")==1)
            {
                // Observe another actual Play update/repaint before allowing the normal route to advance.
                Check(Get("LifecycleCursor")==JsonUtility.ToJson(ui.LifeRunState.RoutineDialogue),
                    "Pause/focus recovery auto-advanced the dialogue on the following frame.");
                Set("LifecyclePhase",2);return false;
            }
            if(ui.RoutineDialogue==null||ui.RoutineDialogue.CurrentNode.Kind=="Choice")return false;
            const BindingFlags flags=BindingFlags.Instance|BindingFlags.NonPublic;
            var type=typeof(HalfMonthPlanPlayTest);
            var pointer=type.GetMethod("ProcessDialoguePointer",flags);
            var step=type.GetMethod("StepVisitTextReveal",flags);
            var pending=type.GetField("dialoguePointerSnapshot",flags);
            var held=type.GetField("revealHeldSeconds",flags);
            Check(pointer!=null&&step!=null&&pending!=null&&held!=null,"Lifecycle input audit hooks missing.");
            string cursor=JsonUtility.ToJson(ui.LifeRunState.RoutineDialogue);
            Vector2 position=new Vector2(Screen.width*.5f,Screen.height*.4f);
            foreach(bool pause in new[]{true,false})
            {
                bool touch=!pause;int touchId=touch?41:0;
                pointer.Invoke(ui,new object[]{true,false,touch,touchId,position,false});
                step.Invoke(ui,new object[]{.3f,true});
                Check(pending.GetValue(ui) is string armed&&!string.IsNullOrEmpty(armed)&&(float)held.GetValue(ui)>=.25f,
                    "Lifecycle fixture did not arm a completed-line press and active hold.");
                var callback=type.GetMethod(pause?"OnApplicationPause":"OnApplicationFocus",flags);
                Check(callback!=null,"Application lifecycle callback missing.");
                callback.Invoke(ui,new object[]{pause});
                Check(pending.GetValue(ui)==null&&(float)held.GetValue(ui)==0,
                    "Lost focus/pause retained pending advance or accelerated hold.");
                callback.Invoke(ui,new object[]{!pause});
                pointer.Invoke(ui,new object[]{false,true,touch,touchId,position,false});
                Check(pending.GetValue(ui)==null&&(float)held.GetValue(ui)==0&&
                    cursor==JsonUtility.ToJson(ui.LifeRunState.RoutineDialogue)&&ui.IsVisitReady,
                    "A stale release after focus/pause recovery advanced dialogue or retained held input.");
                Set("LifecycleResets",Int("LifecycleResets")+1);
            }
            Put("LifecycleCursor",cursor);Set("LifecyclePhase",1);Mark(ui);return true;
        }
        private static void FailedSave(HalfMonthPlanPlayTest ui,Func<bool> action)
        {
            string tmp=LifePath+".tmp";Check(!File.Exists(tmp)&&!Directory.Exists(tmp),"Temporary save occupied.");
            string before=RoutineDialogueAudit.Fingerprint(LifePath);Directory.CreateDirectory(tmp);
            try
            {
                SessionState.SetBool(Prefix+"ExpectSaveError",true);
                Check(!action()&&ui.IsSaveBlocked&&!ui.AdvanceRoutineDialogue()&&!ui.AdvanceActivity()&&!ui.StartNextPlan(),"Failed write did not block input.");
                Check(before==RoutineDialogueAudit.Fingerprint(LifePath),"Failed write changed durable state.");
            }
            finally{SessionState.SetBool(Prefix+"ExpectSaveError",false);Directory.Delete(tmp,false);}
            Check(ui.SaveLifeProgress("SITUATION_TEST_RETRY")&&!ui.IsSaveBlocked,"Checkpoint retry failed.");
        }
        private static void Tail(HalfMonthPlanPlayTest ui)
        {
            int count=ui.LifeRunState.RoutineDialogue.Completed.Count;
            Check((count==2+Round*2||count==3+Round*2)&&JsonUtility.ToJson(ui.LifeRunState.RoutineDialogue.Completed[0])==Get("First"),"Visit history changed.");
            if(ui.IsScreenTransitioning||ui.IsGrowthAnimationPlaying)return;
            if(ui.CurrentScreen==PlanScreen.Calendar)
            {
                Check(ui.HalfMonthOffset==2+Round&&!ui.HasPendingRoutineDialogue&&count==3+Round*2,"Did not return to next calendar.");
                Set("Calendars",Int("Calendars")+1);
                SetStage(12);EditorApplication.isPlaying=false;return;
            }
            if(ui.IsVisitPresentation)
            {
                if(!ui.IsVisitReady||ui.RoutineDialogue?.IsComplete==true)return;
                if(ui.ResultActivitySlot==1)
                {
                    var micros=Npc13Stage0Audit.ForNpc(Npc,true);var d=micros[Round%micros.Length];
                    Check(!ui.IsAwaitingRoutineSituation,"Automatic Micro exposed manual picker.");
                    {
                        Check(ui.RoutineDialogue!=null&&ui.RoutineDialogue.Definition.SceneId==d.SceneId&&ui.RoutineDialogue.Definition.ChoiceFree,"Second visit used the wrong dialogue.");
                        Read(ui);Bounds(ui);
                        if(ui.RoutineDialogue.CanComplete)
                        {if(!CaptureOnce("micro-"+Fixture+"-"+Round))return;Set("Micros",Int("Micros")+1);}
                        Check(ui.AdvanceRoutineDialogue(),"Micro advance failed.");
                    }
                    Mark(ui);return;
                }
                Check(!ui.IsAwaitingRoutineSituation&&ui.RoutineDialogue==null&&ui.CurrentVisitFacts?.DialogueVisitOrdinal==3,"Third visit facts changed.");
                if(Npc=="NPC_COACHMAN")
                    Check(ui.VisitGreeting==null&&ui.IsRoutineDialogueUnavailable,"Unapproved Gaius greeting promoted.");
                else
                {
                    Check(ui.VisitGreeting!=null&&!ui.IsRoutineDialogueUnavailable,"Approved greeting missing.");
                    var line=ui.VisitGreeting.Lines[ui.VisitDialogueLineIndex];
                    Check(ui.PresentedActivityResultText==line.Text&&Contains(ui.LastActivityResultLabels,line.Text),"Greeting source line not rendered.");
                    Check(ui.IsVisitNpcSpeaking==(line.SpeakerKind=="Dialogue"),"Greeting portrait speaker mismatch.");
                    Check(!ui.AdvanceActivity()&&!ui.ContinueAfterResults()&&!ui.StartNextPlan(),"Greeting bypassed.");
                }
                string before=JsonUtility.ToJson(ui.LifeRunState);
                bool last=ui.VisitDialogueLineIndex+1>=ui.VisitDialogueLineCount;
                Check(ui.FinishVisitPresentation(),"Greeting advance failed.");
                Check(before==JsonUtility.ToJson(ui.LifeRunState),"Greeting granted effects or mutated save.");
                if(last)Check(!ui.FinishVisitPresentation(),"Greeting exit duplicated.");
            }
            else Check(ui.AdvanceActivity(),"Scheduled rest failed.");
            Mark(ui);
        }
        private static GUIStyle Style(HalfMonthPlanPlayTest ui, string field)
        { var style = typeof(HalfMonthPlanPlayTest).GetField(field, BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(ui) as GUIStyle; Check(style != null, "Actual UI style missing: " + field); return style; }
        private static bool Contains(IReadOnlyList<string> list, string text) { foreach (string item in list) if (item == text) return true; return false; }
        private static void Bounds(HalfMonthPlanPlayTest ui)
        { foreach (Rect rect in ui.LastEssentialUiRects) Check(rect.xMin >= -1 && rect.yMin >= -1 && rect.xMax <= Screen.width + 1 && rect.yMax <= Screen.height + 1, "Dialogue control escaped the viewport: " + rect); }
        private static void Mark(HalfMonthPlanPlayTest ui) { Set("WaitDraw", ui.DrawCount); Set("WaitFrame", Time.frameCount); }
        private static bool RepaintReady(HalfMonthPlanPlayTest ui)
        {
            if (Math.Abs(Screen.width - Widths[Profile]) > 2 || Math.Abs(Screen.height - Heights[Profile]) > 2)
            { Check(EditorApplication.timeSinceStartup < SessionState.GetFloat(Prefix + "ViewportDeadline", 0), "Requested GameView resize timed out."); return false; }
            return ui.DrawCount > Int("WaitDraw") && Time.frameCount >= Int("WaitFrame") + 2;
        }
        private static void ShowGameView()
        {
            SessionState.SetFloat(Prefix + "ViewportDeadline", (float)EditorApplication.timeSinceStartup + 12);
            Type type = typeof(UnityEditor.Editor).Assembly.GetType("UnityEditor.GameView"); Check(type != null, "GameView type missing.");
            EditorWindow window = EditorWindow.GetWindow(type); window.position = new Rect(80, 60, Widths[Profile], Heights[Profile] + 21);
            window.Show(); window.Focus(); window.Repaint();
        }
        private static bool CaptureOnce(string name)
        {
            if (Get("CaptureToken") == name && SessionState.GetBool(Prefix + "CaptureDone", false)) return true;
            string path = Path.Combine(Get("ScreenshotDirectory"), name + ".png");
            if (Get("CaptureToken") != name)
            {
                Directory.CreateDirectory(Get("ScreenshotDirectory")); Check(!File.Exists(path), "Use a fresh screenshot directory: " + name);
                Put("CaptureToken", name); SessionState.SetBool(Prefix + "CaptureDone", false);
                SessionState.SetFloat(Prefix + "CaptureStart", (float)EditorApplication.timeSinceStartup); ScreenCapture.CaptureScreenshot(path); return false;
            }
            Check(EditorApplication.timeSinceStartup - SessionState.GetFloat(Prefix + "CaptureStart", 0) < 15, "Screenshot timed out.");
            if (!File.Exists(path)) return false;
            byte[] bytes; try { bytes = File.ReadAllBytes(path); } catch (IOException) { return false; }
            if (bytes.Length < 32 || bytes[bytes.Length - 8] != 73 || bytes[bytes.Length - 7] != 69 || bytes[bytes.Length - 6] != 78 || bytes[bytes.Length - 5] != 68) return false;
            var png = new Texture2D(2, 2);
            try
            {
                Check(ImageConversion.LoadImage(png, bytes) && png.width == Screen.width && png.height == Screen.height, "Screenshot dimensions differ.");
                Color32[] pixels = png.GetPixels32(); int min = 765, max = 0;
                for (int i = 0; i < pixels.Length; i += Math.Max(1, pixels.Length / 5000)) { int sum = pixels[i].r + pixels[i].g + pixels[i].b; min = Math.Min(min, sum); max = Math.Max(max, sum); }
                Check(max - min > 60, "NPC screenshot is blank.");
            }
            finally { UnityEngine.Object.DestroyImmediate(png); }
            SessionState.SetBool(Prefix + "CaptureDone", true); Set("Captures", Int("Captures") + 1); return true;
        }
        private static void CaptureLog(string text,string stack,LogType type)
        {
            if(!Active)return;
            if(type==LogType.Error&&SessionState.GetBool(Prefix+"ExpectSaveError",false)&&text.StartsWith("[UDT3] Disk Save",StringComparison.Ordinal))
            {Set("ExpectedErrors",Int("ExpectedErrors")+1);return;}
            if((type==LogType.Error||type==LogType.Exception||type==LogType.Assert)&&Get("Error")=="")Put("Error",text);
        }
        private static void Fail(string error){if(Get("Error")=="")Put("Error",error);SetStage(99);if(EditorApplication.isPlayingOrWillChangePlaymode)EditorApplication.isPlaying=false;}
        private static void Finish(bool success)
        {
            string error=Get("Error");SessionState.SetBool(Prefix+"Active",false);
            EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;Application.logMessageReceived-=CaptureLog;
            try
            {
                for(int f=0;f<7;f++)for(int p=0;p<3;p++)Restore(f,p);
                string scene=Get("OriginalStartScene");EditorSceneManager.playModeStartScene=scene==""?null:AssetDatabase.LoadAssetAtPath<SceneAsset>(scene);
                for(int f=0;f<7;f++)Check(RoutineDialogueAudit.Fingerprint(ProtectedPath(f))==Get("Original"+f),"Save not restored exactly.");
                Check(!success||(Int("Calendars")==13&&Int("Regulars")==13&&Int("Micros")==13&&Int("Restarts")==3&&Int("ExpectedErrors")==3&&Int("Captures")==78&&Int("LifecycleResets")==2&&Int("LifecyclePhase")==2),"Required evidence missing.");
            }
            catch(Exception e){success=false;error+=" | Cleanup: "+e.Message;}
            if(success)Debug.Log("[UDT3] NPC AUTOMATIC PLAY AUDIT PASS | NPCs:13 | UniqueScenes:26 | RegularOccurrences:13 | MicroOccurrences:13 | PlayEntries:"+Int("Entries")+" | Restarts:3 | Screenshots:78 | RenderedLines:"+Int("RenderedLines")+" | SaveFailureRetries:3 | FinalCalendars:13 | ThirdVisitGreetings:12 | GaiusFallback:1 | FocusPauseCallbacks:2 | StaleResumeRelease:NO_ADVANCE | Saves:RESTORED | SaveVersion:17");
            else Debug.LogError("[UDT3] NPC AUTOMATIC PLAY AUDIT FAIL | "+error);
            EditorApplication.Exit(success?0:1);
        }
        private static string BackupPath(int file, int part) => ProtectedPath(file) + (part == 0 ? "" : part == 1 ? ".tmp" : ".bak");
        private static void Backup(int file, int part)
        {
            string path = BackupPath(file, part), key = file + "." + part; Check(!Directory.Exists(path), "Unexpected directory at audit save path."); bool exists = File.Exists(path);
            SessionState.SetBool(Prefix + "Exists" + key, exists); Put("Bytes" + key, exists ? Convert.ToBase64String(File.ReadAllBytes(path)) : "");
            Put("Time" + key, exists ? File.GetLastWriteTimeUtc(path).Ticks.ToString() : "0");
        }
        private static void Restore(int file, int part)
        {
            string path = BackupPath(file, part), key = file + "." + part;
            if (!SessionState.GetBool(Prefix + "Exists" + key, false)) { if (File.Exists(path)) File.Delete(path); return; }
            Directory.CreateDirectory(Path.GetDirectoryName(path)); File.WriteAllBytes(path, Convert.FromBase64String(Get("Bytes" + key)));
            File.SetLastWriteTimeUtc(path, new DateTime(long.Parse(Get("Time" + key)), DateTimeKind.Utc));
        }
        private static void SetStage(int stage) { Set("Stage", stage); SessionState.SetFloat(Prefix + "StageStart", (float)EditorApplication.timeSinceStartup); }
        private static int Int(string key) => SessionState.GetInt(Prefix + key, 0);
        private static void Set(string key, int value) => SessionState.SetInt(Prefix + key, value);
        private static string Get(string key) => SessionState.GetString(Prefix + key, "");
        private static void Put(string key, string value) => SessionState.SetString(Prefix + key, value);
        private static string Argument(string name) { string[] args = Environment.GetCommandLineArgs(); for (int i = 0; i + 1 < args.Length; i++) if (args[i] == name) return args[i + 1]; return ""; }
        private static void Check(bool condition, string text) => RoutineDialogueAudit.Check(condition, text);

    }
}
#endif
