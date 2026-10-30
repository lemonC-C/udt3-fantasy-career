#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;
using UDT3.UI;
using UDT3.DebugTools;
namespace UDT3.EditorTools
{
    [InitializeOnLoad] public static class SceneUiCoreCaptureAudit
    {
        const string Key="UDT3.SceneUiCoreCapture";
        static int phase { get=>SessionState.GetInt(Key+"Phase",0); set=>SessionState.SetInt(Key+"Phase",value); }
        static int index,steps,visited; static double deadline,next;
        static CoreEventDefinition[] definitions; static CorePresentationView view; static CoreEventRunner runner; static GameObject root;
        static MemoryCombatPlayTest combat;
        static SceneUiCoreCaptureAudit() { if(SessionState.GetBool(Key,false))EditorApplication.update+=Tick; }
        public static void Execute() { SessionState.SetBool(Key+"OnlyCombat",false);StartRun(); }
        public static void ExecuteCombatOnly() { SessionState.SetBool(Key+"OnlyCombat",true);StartRun(); }
        static void StartRun()
        {
            RoutineDialogueAudit.RequireIsolated();EditorSettings.enterPlayModeOptionsEnabled=false;
            EditorSceneManager.OpenScene(FlowSceneController.ScenePath(GameFlowScreen.Life),OpenSceneMode.Single);
            SessionState.SetBool(Key,true);phase=0;SessionState.SetFloat(Key+"Start",(float)EditorApplication.timeSinceStartup);
            EditorApplication.update-=Tick;EditorApplication.update+=Tick;EditorApplication.EnterPlaymode();
        }
        static void Check(bool condition,string message) { if(!condition)throw new InvalidOperationException(message); }
        static void StartCore()
        {
            if(root!=null)UnityEngine.Object.Destroy(root);
            var definition=definitions[index];root=new GameObject("Native Core capture · "+definition.EventId.Value);root.SetActive(false);
            runner=root.AddComponent<CoreEventRunner>();var state=RunState.CreateDebugInitialState(definition.EventId.Value,definition.OpeningNodeId.Value,PlayerState.CreateLifeInitialState(0));
            Check(runner.TryInitializeMemorySession(definition,state,out string reason),"Core memory fixture failed: "+reason);
            view=root.AddComponent<CorePresentationView>();view.BindRunner(runner,AssetDatabase.LoadAssetAtPath<GameTypography>("Assets/_UDT3/UI/GameTypography.asset"));
            root.SetActive(true);next=EditorApplication.timeSinceStartup+.3;steps=0;
        }
        static void Tick()
        {
            if(!SessionState.GetBool(Key,false))return;
            try
            {
                EditorApplication.QueuePlayerLoopUpdate();
                if(EditorApplication.timeSinceStartup-SessionState.GetFloat(Key+"Start",0)>600)throw new TimeoutException("Scene UI capture timeout");
                if(phase==99 && !EditorApplication.isPlayingOrWillChangePlaymode)
                { SessionState.SetBool(Key,false);Debug.Log("[UDT3] NATIVE "+(SessionState.GetBool(Key+"OnlyCombat",false) ? "COMBAT" : "CORE18 COMBAT")+" UI CAPTURE PASS | CombatIntroBattleHistoryOutcome");EditorApplication.Exit(0);return; }
                if(!EditorApplication.isPlaying)return;
                if(phase==0)
                {
                    var flow=UnityEngine.Object.FindAnyObjectByType<FlowSceneController>();if(flow==null || !flow.IsReady || FlowScreenFade.Get().IsBusy)return;
                    if(flow.ActiveLife!=null)flow.ActiveLife.gameObject.SetActive(false);
                    if(SessionState.GetBool(Key+"OnlyCombat",false)) { visited=18;phase=2;next=EditorApplication.timeSinceStartup+.2;return; }
                    definitions=Enumerable.Range(1,18).Select(i=>AssetDatabase.LoadAssetAtPath<CoreEventDefinition>("Assets/_UDT3/Data/CoreEvents/C"+i.ToString("00")+"_Phase7.asset")).ToArray();Check(definitions.All(x=>x!=null),"18 Core assets missing");index=0;StartCore();phase=1;return;
                }
                if(EditorApplication.timeSinceStartup<next)return;
                if(phase==1)
                {
                    Check(view.DrawCount>0,"Core Canvas did not draw");
                    if(!view.IsSceneInteractionReady) { next=EditorApplication.timeSinceStartup+.04;return; }
                    view.StepTextReveal(1000,false);
                    var node=runner.CoreEvent.FindNode(runner.RunState.CurrentNodeId.Value);
                    if(node.NodeType.Value==CoreNodeTypeIds.Complete)
                    { visited++; if(++index<18){StartCore();return;} UnityEngine.Object.Destroy(root); phase=2;next=EditorApplication.timeSinceStartup+.2;return; }
                    bool choice=node.NodeType.Value==CoreNodeTypeIds.ResponsibilityChoice ||
                        node.NodeType.Value==CoreNodeTypeIds.StyleChoice || CoreNodeTypeIds.RequiresStatResolution(node.NodeType.Value);
                    if(choice && (view.CurrentLineCount==0 || view.CurrentGroupEndIndex+1==view.CurrentLineCount))
                    {
                        if(!view.IsChoicePopupOpen)
                        {
                            string before=JsonUtility.ToJson(runner.RunState);
                            Check(view.TryAdvancePresentation() && view.IsChoicePopupOpen,"A completed Core choice line did not open its popup");
                            Check(before==JsonUtility.ToJson(runner.RunState),"Opening a Core popup changed saved effects");
                            next=EditorApplication.timeSinceStartup+.04;return;
                        }
                        if(!view.IsChoicePopupReady) { next=EditorApplication.timeSinceStartup+.04;return; }
                        Check(++steps<500,"Core did not reach completion");
                        bool advanced=false;
                        if(node.NodeType.Value==CoreNodeTypeIds.ResponsibilityChoice)
                            advanced=view.TrySelectResponsibility(runner.CoreEvent.FindResponsibilityChoiceSet(node.ChoiceSetId.Value).Options[0].BranchId);
                        else if(node.NodeType.Value==CoreNodeTypeIds.StyleChoice)advanced=view.TrySelectStyle(true);
                        else if(CoreNodeTypeIds.RequiresStatResolution(node.NodeType.Value))advanced=view.TryResolveStatGate(false);
                        Check(advanced,"A ready Core popup option failed to apply through its presentation API");
                    }
                    else { Check(++steps<500,"Core did not reach completion");view.TryAdvancePresentation(); }
                    next=EditorApplication.timeSinceStartup+.04;return;
                }
                if(phase==2)
                {
                    Check(visited==18,"Core events missing");
                    var canvas=SceneUiRenderer.Find("Core");canvas.transform.root.gameObject.SetActive(false);
                    var scene=EditorSceneManager.LoadSceneInPlayMode("Assets/_UDT3/Scenes/MemoryCombatPlayTest.unity",new UnityEngine.SceneManagement.LoadSceneParameters(UnityEngine.SceneManagement.LoadSceneMode.Additive));
                    phase=20;next=EditorApplication.timeSinceStartup+.6;return;
                }
                if(phase==20) { var loaded=UnityEngine.SceneManagement.SceneManager.GetSceneByPath("Assets/_UDT3/Scenes/MemoryCombatPlayTest.unity"); if(!loaded.isLoaded)return; combat=loaded.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<MemoryCombatPlayTest>(true)).FirstOrDefault(); if(combat==null)return; next=EditorApplication.timeSinceStartup+.6;phase=3;return; }
                if(phase==3) { Check(combat.ShowingIntro,"Combat intro missing");ScreenCapture.CaptureScreenshot("Tools/SceneUiObjects_20261008/combat-intro.png");Check(combat.StartEncounter(),"Combat start failed");next=EditorApplication.timeSinceStartup+.5;phase=4;return; }
                if(phase==4) { Check(combat.RenderedCardCount==8,"Combat cards missing");Check(combat.OpenHistory(),"Combat history failed");next=EditorApplication.timeSinceStartup+.3;phase=5;return; }
                if(phase==5) { Check(combat.CloseHistory(),"Combat close history failed");next=EditorApplication.timeSinceStartup+.3;phase=6;return; }
                if(phase==6)
                {
                    if(combat.ShowingOutcome)
                    { ScreenCapture.CaptureScreenshot("Tools/SceneUiObjects_20261008/combat-outcome.png");phase=7;next=EditorApplication.timeSinceStartup+.2;return; }
                    if(combat.ResultPending)Check(combat.AdvanceTurn(),"Combat advance failed");
                    else { int card=Enumerable.Range(0,8).FirstOrDefault(i=>combat.Session.CanPlayCard(i));Check(combat.SelectCard(card)&&combat.ConfirmSelectedCard(),"Combat card resolution failed"); }
                    next=EditorApplication.timeSinceStartup+.2;return;
                }
                if(phase==7) { phase=99;EditorApplication.ExitPlaymode(); }
            }
            catch(Exception error) {SceneUiSceneBuilder.FlushCapture();SessionState.SetBool(Key,false);Debug.LogError("[UDT3] NATIVE UI CAPTURE FAIL: "+error);EditorApplication.Exit(1);}
        }
    }
}
#endif
