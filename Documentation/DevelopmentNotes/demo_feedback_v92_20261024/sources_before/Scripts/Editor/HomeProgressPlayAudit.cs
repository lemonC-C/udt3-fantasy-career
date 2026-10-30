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
using UDT3.Runtime;
using UDT3.UI;
using UDT3.DebugTools;
namespace UDT3.EditorTools
{
    [InitializeOnLoad] public static class HomeProgressPlayAudit
    {
        const string Key="UDT3.HomeProgressAudit";
        static int phase;static double start,next;static HalfMonthPlanPlayTest life;static string before;static Sprite portrait;
        static HomeProgressPlayAudit() { if(SessionState.GetBool(Key,false))EditorApplication.update+=Tick; }
        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated();EditorSettings.enterPlayModeOptionsEnabled=false;
            EditorSceneManager.OpenScene(FlowSceneController.ScenePath(GameFlowScreen.Life),OpenSceneMode.Single);EditorSceneManager.playModeStartScene=null;
            typeof(SceneUiSceneBuilder).GetMethod("FixedGameView",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,null);
            SessionState.SetBool(Key,true);EditorApplication.update+=Tick;EditorApplication.EnterPlaymode();
        }
        static SceneUiControl[] Nodes()=>SceneUiRenderer.Find("Life").GetComponentsInChildren<SceneUiControl>(false);
        static void Check(bool value,string message) { if(!value)throw new InvalidOperationException(message); }
        static int TextCount(string text)=>Nodes().Count(x=>x.label!=null && x.label.text==text);
        static void Click(string text)=>Nodes().First(x=>x.button!=null && x.button.IsInteractable() && x.GetComponentsInChildren<UnityEngine.UI.Text>().Any(t=>t.text==text)).button.onClick.Invoke();
        static void Tick()
        {
            if(!SessionState.GetBool(Key,false))return;
            try
            {
                EditorApplication.QueuePlayerLoopUpdate();
                if(phase==99 && !EditorApplication.isPlayingOrWillChangePlaymode) { SessionState.SetBool(Key,false);File.WriteAllText("Tools/SceneUiObjects_20261008/stats-relations-validation.json","{\"status\":\"PASS\",\"stats\":9,\"npcs\":13,\"checks\":[\"zero XP\",\"partial XP bar\",\"cap MAX\",\"unvisited dimming\",\"pagination\",\"trust evidence stars\",\"overflow beyond five\",\"viewing never changes save state\"]}");Debug.Log("[UDT3] HOME PROGRESS UI PASS");EditorApplication.Exit(0);return; }
                if(!EditorApplication.isPlaying)return;
                if(phase==0)
                {
                    var flow=UnityEngine.Object.FindAnyObjectByType<FlowSceneController>();if(flow==null || !flow.IsReady || FlowScreenFade.Get().IsBusy)return;
                    flow.ActiveLife.gameObject.SetActive(false);life=UnityEngine.Object.Instantiate(flow.lifeTemplate,flow.lifeTemplate.transform.parent);
                    var so=new SerializedObject(life);so.FindProperty("lifeSaveFileName").stringValue="home-progress-"+Guid.NewGuid().ToString("N")+".json";so.ApplyModifiedPropertiesWithoutUndo();
                    life.ConfigureFlowOnboarding();life.ConfigureInitialIdentity("UI 검수",3,5);life.gameObject.SetActive(true);start=EditorApplication.timeSinceStartup;phase=1;next=start+1;return;
                }
                if(EditorApplication.timeSinceStartup-start>90)throw new TimeoutException("Home progress audit timed out");
                if(EditorApplication.timeSinceStartup<next || life.IsScreenTransitioning)return;
                if(!Nodes().Any(x=>x.button!=null && x.button.IsInteractable()))return;
                if(phase==1 && life.IsChiefOnboardingPending)
                {
                    Check(life.OpenChiefOnboardingVisitPicker() && life.StartChiefOnboarding(),"Complete onboarding before testing regular home panels");
                    int guard=0;while(life.IsChiefOnboardingPending && guard++<200)Check(life.IsChiefOnboardingChoosing ? life.ChooseChiefOnboarding(0) : life.AdvanceChiefOnboarding(),"Chief progression");
                    Check(!life.IsChiefOnboardingPending,"Chief completion");next=EditorApplication.timeSinceStartup+1;return;
                }
                if(phase==1) { if(!Nodes().Any(x=>x.button!=null && x.button.IsInteractable()))return;Check(life.OpenHomePanel(PlanScreen.Stats),"Stats navigation");phase=2; }
                else if(phase==2)
                {
                    SceneUiRenderer.CaptureHierarchy=false;Check(TextCount("0 / 8 XP")==9,"All nine initial XP rows must be visible on one page");
                    Check(life.Player.TryApplyStatXp(life.Player.Stats[0].StatId.Value,4,StatXpOverflowPolicy.Preserve,out _,out _),"Partial progress fixture");life.Player.Stats[8].SetValueForDebug(100);before=JsonUtility.ToJson(life.LifeRunState);phase=3;
                }
                else if(phase==3)
                {
                    Check(TextCount("4 / 8 XP")==1 && TextCount("MAX")==1,"Partial and cap labels");
                    var bars=Nodes().Where(x=>x.kind=="Panel" && x.key.Contains("DrawHomeStats")).ToArray();
                    Check(bars.Length==18,"Nine stable tracks and fill objects");
                    Check(Mathf.Abs(bars[1].generatedSize.x/bars[0].generatedSize.x-.5f)<.002f,"XP fill must be 50 percent");
                    Check(JsonUtility.ToJson(life.LifeRunState)==before,"Viewing stats must not change state");ScreenCapture.CaptureScreenshot("Tools/SceneUiObjects_20261008/stats-progress-example.png");Check(life.ReturnHome(),"Stats Back");phase=4;
                }
                else if(phase==4) { SceneUiRenderer.CaptureHierarchy=File.Exists("Tools/SceneUiObjects_20261008/capture.request");portrait=Sprite.Create(Texture2D.whiteTexture,new Rect(0,0,Texture2D.whiteTexture.width,Texture2D.whiteTexture.height),new Vector2(.5f,.5f));life.GetComponentInParent<FlowSceneController>().npcMedia.entries[1].portraitSprite=portrait;Check(life.OpenHomePanel(PlanScreen.Relations),"Relations navigation");before=JsonUtility.ToJson(life.LifeRunState);phase=5; }
                else if(phase==5)
                {
                    Check(!Nodes().Any(x=>x.image!=null && x.image.sprite==portrait),"Assigned portrait must remain hidden before completed visit");var unknownTexture=Nodes().First(x=>x.kind=="Image" && x.key.Contains("DrawHomeRelations/Image/6")).image.sprite.texture;Check(unknownTexture.GetPixel(15,12).a==0 && unknownTexture.GetPixel(32,36).a>0,"Unknown portrait must be oval rather than rectangular");Check(TextCount("?")==7,"Unknown egg silhouettes for unvisited NPCs");Check(TextCount("아직 방문하지 않음")==7,"Unvisited NPCs must remain listed");Check(Nodes().Where(x=>x.label!=null && x.label.text=="아직 방문하지 않음").All(x=>x.label.color.a<.5f),"Unvisited rows must be dimmed");Check(JsonUtility.ToJson(life.LifeRunState)==before,"Relations must not create state");SceneUiRenderer.CaptureHierarchy=false;ScreenCapture.CaptureScreenshot("Tools/SceneUiObjects_20261008/relations-unknown.png");Click("다음");phase=6;
                }
                else if(phase==6) { Check(TextCount("아직 방문하지 않음")==5,"Second page must contain the remaining five NPCs");Check(JsonUtility.ToJson(life.LifeRunState)==before,"Pagination must not change state");ScreenCapture.CaptureScreenshot("Tools/SceneUiObjects_20261008/relations-page-two.png");Check(life.ReturnHome(),"Relations Back");phase=7; }
                else if(phase==7)
                {
                    var npc=life.GetComponentInParent<FlowSceneController>().npcMedia.entries[1];var relation=life.LifeRunState.RelationStates.GetOrCreate(npc.npcId);relation.SetStageForDebug(2);
                    typeof(UDT3.State.NPCRelationState).GetField("trustEvidenceIds",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(relation,Enumerable.Range(1,6).Select(i=>new StableId("AUDIT_TRUST_"+i)).ToList());
                    JsonUtility.FromJsonOverwrite("{\"completed\":[{\"npcId\":\""+npc.npcId+"\"}]}",life.LifeRunState.RoutineDialogue);
                    before=JsonUtility.ToJson(life.LifeRunState);Check(life.OpenHomePanel(PlanScreen.Relations),"Trusted fixture navigation");phase=8;
                }
                else if(phase==8)
                {
                    Check(Nodes().Count(x=>x.image!=null && x.image.sprite==portrait)==1 && TextCount("?")==6,"Only completed NPC visit reveals its assigned sprite portrait");Check(TextCount("믿고 맡기는 사이")==1 && TextCount("+1")==1,"Stored stage and six trust evidence display");Check(Nodes().Count(x=>x.kind=="Image" && x.image!=null && x.image.color.r>.8f && x.image.color.g>.6f && x.image.color.b<.3f && x.image.color.a>.9f)==5,"Five actual gold stars");Check(JsonUtility.ToJson(life.LifeRunState)==before,"Trust display must not grant or upgrade anything");ScreenCapture.CaptureScreenshot("Tools/SceneUiObjects_20261008/relations-trust-example.png");phase=99;EditorApplication.ExitPlaymode();return;
                }
                next=EditorApplication.timeSinceStartup+.5;
            }
            catch(Exception e) { SessionState.SetBool(Key,false);Debug.LogException(e);EditorApplication.Exit(1); }
        }
    }
}
#endif
