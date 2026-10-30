#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UDT3.Runtime;
using UDT3.UI;
using UDT3.Core;
using UDT3.State;
namespace UDT3.EditorTools
{
    [InitializeOnLoad]
    public static class C05ReentryAudit
    {
        const string Prefix="UDT3.C05.ReentryAudit.";
        static bool active {get=>SessionState.GetBool(Prefix+"active",false);set=>SessionState.SetBool(Prefix+"active",value);}
        static int stage {get=>SessionState.GetInt(Prefix+"stage",0);set=>SessionState.SetInt(Prefix+"stage",value);}
        static double deadline {get=>SessionState.GetFloat(Prefix+"deadline",0);set=>SessionState.SetFloat(Prefix+"deadline",(float)value);}
        static double entered {get=>SessionState.GetFloat(Prefix+"entered",0);set=>SessionState.SetFloat(Prefix+"entered",(float)value);}
        static string failure {get=>SessionState.GetString(Prefix+"failure","");set=>SessionState.SetString(Prefix+"failure",value??"");}
        static CoreEventRunner runner;static CorePresentationView view;
        static string drawEvidence="";
        static double choiceSeen=-1;
        static readonly string Root="Tools/C05ReentryFix_20261007/evidence/";
        static bool Reproduce=>Array.IndexOf(Environment.GetCommandLineArgs(),"-reproduceMissingCamera")>=0;
        static C05ReentryAudit(){EditorApplication.update+=Tick;Application.logMessageReceived+=Capture;EditorApplication.playModeStateChanged+=FixtureMode;}
        static void FixtureMode(PlayModeStateChange change)
        {
            if(!active||change!=PlayModeStateChange.EnteredPlayMode||(stage!=6&&stage!=8))return;
            var name=stage==6?"C01":"C02";
            var definition=ScriptableObject.CreateInstance<CoreEventDefinition>();definition.hideFlags=HideFlags.DontSave;
            JsonUtility.FromJsonOverwrite(File.ReadAllText("Tools/Core"+name+"Phase7_20261006/"+name.ToLowerInvariant()+"-phase7-candidate.json"),definition);
            var host=new GameObject("Checked Core Rehearsal");host.SetActive(false);host.hideFlags=HideFlags.DontSave;
            var cameraObject=new GameObject("Regression Camera");cameraObject.transform.SetParent(host.transform,false);cameraObject.AddComponent<Camera>().cullingMask=0;
            var owner=host.AddComponent<CoreCandidateRehearsalStatus>();owner.Definition=definition;
            runner=host.AddComponent<CoreEventRunner>();view=host.AddComponent<CorePresentationView>();owner.View=view;
            var state=RunState.CreateDebugInitialState(definition.EventId.Value,definition.OpeningNodeId.Value);
            if(!runner.TryInitializeOwnedSession(definition,state,false,(s,r)=>RunStateFileStore.TrySave(s,Path.GetFullPath(Root+name+"-fixture.json"),out _),out string reason))throw new Exception(reason);
            view.BindRunner(runner,AssetDatabase.LoadAssetAtPath<GameTypography>("Assets/_UDT3/UI/GameTypography.asset"));
            host.SetActive(true);
        }
        public static void PrepareEditor()
        {
            Directory.CreateDirectory(Root);
            foreach(var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                var type=assembly.GetType("UnityEditor.Search.SearchSettings");if(type==null)continue;
                var flags=System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic;
                var property=type.GetProperty("indexOnEditorStartup",flags);if(property==null)continue;
                File.WriteAllText(Root+"search-setting-before.txt",property.GetValue(null).ToString());
                property.SetValue(null,false);type.GetMethod("Save",flags, null,Type.EmptyTypes,null)?.Invoke(null,null);
                break;
            }
        }
        static void Capture(string m,string t,LogType type){if(active&&(type==LogType.Error||type==LogType.Exception||type==LogType.Assert)&&failure=="")failure=m;}
        public static void Execute()
        {
            if(!Application.isBatchMode||Application.companyName!="UDT3_C05_Audit")throw new Exception("Isolated audit required");
            // Disable the disposable editor's background search indexing, not any game system.
            foreach(var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                var type=assembly.GetType("UnityEditor.Search.SearchSettings");if(type==null)continue;
                var flags=System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic;
                var property=type.GetProperty("indexOnEditorStartup",flags);
                if(property!=null&&property.CanWrite)
                {SessionState.SetBool(Prefix+"searchOriginal",File.Exists(Root+"search-setting-before.txt")?bool.Parse(File.ReadAllText(Root+"search-setting-before.txt")):(bool)property.GetValue(null));property.SetValue(null,false);type.GetMethod("Save",flags,null,Type.EmptyTypes,null)?.Invoke(null,null);Debug.Log("C05 isolated SearchSettings.indexOnEditorStartup=False");break;}
            }
            failure="";
            Directory.CreateDirectory(Root);active=true;stage=0;deadline=EditorApplication.timeSinceStartup+120;
            EditorSettings.enterPlayModeOptionsEnabled=true;EditorSettings.enterPlayModeOptions=EnterPlayModeOptions.DisableDomainReload;
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            new GameObject("FixtureCamera").AddComponent<Camera>();
            EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene(),"Assets/C05ReentryFixture.unity");
            Type gameView=typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView");var window=EditorWindow.GetWindow(gameView);window.Show();window.Focus();
            Launch("기본 4책임 새 검수");
        }
        static void Launch(string label){choiceSeen=-1;if(!EditorApplication.ExecuteMenuItem("UDT3/Play Tests/C05 정본/"+label))throw new Exception("Menu unavailable: "+label);entered=EditorApplication.timeSinceStartup;}
        static void Tick()
        {
            if(!active)return;
            try
            {
                if(failure!="")throw new Exception(failure);
                if(EditorApplication.timeSinceStartup>deadline)throw new Exception("Play cycle timeout at stage "+stage);
                if(stage==0||stage==2||stage==4||stage==6||stage==8)
                {
                    if(!EditorApplication.isPlaying)return;
                    var host=GameObject.Find("Checked Core Rehearsal");if(host==null)return;
                    runner=host.GetComponent<CoreEventRunner>();view=host.GetComponent<CorePresentationView>();
                    if(Reproduce)
                    {if(Camera.allCamerasCount!=0)throw new Exception("Original defect not reproduced");Finish(true,"ORIGINAL_MISSING_CAMERA_REPRODUCED");return;}
                    if(Camera.allCamerasCount<1)throw new Exception("No active preview camera in Play cycle "+stage);
                    if(view.DrawCount<1){if(EditorApplication.timeSinceStartup-entered>12)throw new Exception("Game view did not draw");return;}
                    int expected=stage==0||stage>=6?4:5;
                    if(runner.CoreEvent.ResponsibilityChoiceSets[0].Options.Count!=expected)throw new Exception("Wrong preview option count");
                    drawEvidence+="PlayStage "+stage+" Cameras="+Camera.allCamerasCount+" Draws="+view.DrawCount+" Options="+expected+"\n";
                    if(stage==4)
                    {if(runner.RunState.CurrentNodeId.Value!="N_C05_GUARDIAN_BONUS_EXECUTE_J")throw new Exception("Resume did not retain confirmed bonus style checkpoint");stage=5;}
                    else stage++;
                }
                if(stage==1||stage==3||stage==5||stage==7||stage==9)
                {
                    if(!EditorApplication.isPlaying)
                    {
                        var camera=GameObject.Find("FixtureCamera");if(camera==null||!camera.activeSelf)throw new Exception("Original Edit scene state not restored");
                        if(stage==1){stage=2;Launch("수호자 포함 5책임 새 검수");return;}
                        if(stage==3){stage=4;Launch("직전 검수 이어하기");return;}
                        if(stage==5||stage==7){stage=stage==5?6:8;choiceSeen=-1;entered=EditorApplication.timeSinceStartup;EditorApplication.EnterPlaymode();return;}
                        Finish(true,"DEFAULT_COMPLETE_BONUS_ENTRY_RESUME_COMPLETE_C01_C02_UI_PASS");return;
                    }
                    if(runner==null||view==null)
                    {var host=GameObject.Find("Checked Core Rehearsal");if(host==null)return;runner=host.GetComponent<CoreEventRunner>();view=host.GetComponent<CorePresentationView>();}
                    if(stage==3 && runner.RunState.CurrentNodeId.Value=="N_C05_GUARDIAN_BONUS_EXECUTE_J")
                    {EditorApplication.ExitPlaymode();return;}
                    var node=runner.CoreEvent.FindNode(runner.RunState.CurrentNodeId.Value);
                    if(node.NodeType.Value=="RESPONSIBILITY_CHOICE")
                    {
                        if(choiceSeen<0)choiceSeen=EditorApplication.timeSinceStartup;
                        if(EditorApplication.timeSinceStartup-choiceSeen<1)return;
                        if(runner.RunState.JobEvidenceState.PrimarySelections.Count!=0)throw new Exception("Responsibility was auto-selected");
                    }
                    if(node.NodeType.Value=="COMPLETE")
                    {if(!runner.RunState.EventStates.IsCompleted(runner.CoreEvent.EventId.Value)||runner.RunState.JobEvidenceState.PrimarySelections.Count!=1||runner.RunState.StyleState.Observations.Count!=1)throw new Exception("Missing or duplicated completion evidence");EditorApplication.ExitPlaymode();return;}
                    view.StepTextReveal(100,true);
                    if(view.CurrentLineCount>0 && view.CurrentLineIndex+1<view.CurrentLineCount){view.TryAdvancePresentation();return;}
                    if(node.NodeType.Value=="RESPONSIBILITY_CHOICE")view.TrySelectResponsibility(stage==1?"LEADER":stage>=7?"A":"GUARDIAN_BONUS");
                    else if(node.NodeType.Value=="STYLE_CHOICE")view.TrySelectStyle(true);
                    else if(node.NodeType.Value.StartsWith("STAT_GATE_"))view.TryResolveStatGate(false);
                    else if(view.CurrentLineCount>0)view.TryAdvancePresentation();
                    // Silent nodes are advanced by the real view Update; don't bypass lifecycle.
                }
            }
            catch(Exception exception){Finish(false,exception.Message);}
        }
        static void Finish(bool pass,string message)
        {
            active=false;
            foreach(var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {var type=assembly.GetType("UnityEditor.Search.SearchSettings");var flags=System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic;var p=type?.GetProperty("indexOnEditorStartup",flags);if(p!=null&&p.CanWrite){p.SetValue(null,SessionState.GetBool(Prefix+"searchOriginal",true));type.GetMethod("Save",flags,null,Type.EmptyTypes,null)?.Invoke(null,null);break;}}
            File.WriteAllText(Root+(Reproduce?"original-reproduction.txt":"fixed-play-cycle.txt"),(pass?"PASS ":"FAIL ")+message+"\nStage "+stage+"\n"+drawEvidence);
            if(pass)Debug.Log("[UDT3] C05 REENTRY PLAY AUDIT PASS | "+message);else Debug.LogError("[UDT3] C05 REENTRY PLAY AUDIT FAIL | "+message);
            EditorApplication.Exit(pass?0:1);
        }
    }
}
#endif
