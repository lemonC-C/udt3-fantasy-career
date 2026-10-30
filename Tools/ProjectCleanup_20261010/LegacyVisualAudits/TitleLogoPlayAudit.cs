#if UNITY_EDITOR
using System;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UDT3.UI;
namespace UDT3.EditorTools
{
    [InitializeOnLoad] public static class TitleLogoPlayAudit
    {
        const string Key="UDT3.TitleLogoAudit";static int phase;static TitleLogoEntrance logo;static TitleScreenView view;static double since;static Vector3 origin,finalScale,localOrigin;static Vector2 finalPosition,pivot;static Quaternion finalRotation;
        static TitleLogoPlayAudit() { if(SessionState.GetBool(Key,false))EditorApplication.update+=Tick; }
        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated();EditorSettings.enterPlayModeOptionsEnabled=false;EditorSceneManager.playModeStartScene=null;
            EditorSceneManager.OpenScene(FlowSceneController.ScenePath(GameFlowScreen.Title));SessionState.SetBool(Key,true);EditorApplication.update+=Tick;EditorApplication.EnterPlaymode();
        }
        static void Check(bool value,string message) { if(!value)throw new InvalidOperationException(message); }
        static void Tick()
        {
            try
            {
                EditorApplication.QueuePlayerLoopUpdate();
                if(phase==99 && !EditorApplication.isPlayingOrWillChangePlaymode) { SessionState.SetBool(Key,false);Debug.Log("[UDT3] TITLE LOGO PLAY PASS | SmallFirst | MainSecond | ClockwiseQuestionBounce | FinalPose | ContinueKeepsLogo");EditorApplication.Exit(0);return; }
                if(!EditorApplication.isPlaying)return;
                if(phase==0)
                {
                    typeof(SceneUiSceneBuilder).GetMethod("FixedGameView",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,null);
                    logo=UnityEngine.Object.FindAnyObjectByType<TitleLogoEntrance>();view=UnityEngine.Object.FindAnyObjectByType<TitleScreenView>();Check(logo!=null && view!=null,"Title logo objects missing");localOrigin=(Vector3)typeof(TitleLogoEntrance).GetField("questionLocalOrigin",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(logo);origin=(Vector3)logo.questionMark.rectTransform.anchoredPosition+logo.questionMark.rectTransform.localRotation*Vector3.Scale(logo.questionMark.rectTransform.localScale,localOrigin);finalScale=logo.questionMark.rectTransform.localScale;finalPosition=logo.questionMark.rectTransform.anchoredPosition;finalRotation=logo.questionMark.rectTransform.localRotation;pivot=logo.questionMark.rectTransform.pivot;since=EditorApplication.timeSinceStartup;phase=1;
                }
                if(EditorApplication.timeSinceStartup-since>30)throw new TimeoutException("Title logo audit timed out");
                Check(Vector3.Distance((Vector3)logo.questionMark.rectTransform.anchoredPosition+logo.questionMark.rectTransform.localRotation*Vector3.Scale(logo.questionMark.rectTransform.localScale,localOrigin),origin)<.1f,"Question dot must remain fixed during scale and rotation");
                if(phase==1 && logo.Elapsed>=.04f)
                {
                    Check(logo.expeditionLogo.GetComponent<CanvasGroup>().alpha==1 && logo.gameNameLogo.GetComponent<CanvasGroup>().alpha==0 && logo.questionMark.GetComponent<CanvasGroup>().alpha==0,"Expedition must appear first");phase=2;
                }
                else if(phase==2 && logo.Elapsed>=logo.betweenLogoDelay+.08f)
                {
                    Check(logo.gameNameLogo.GetComponent<CanvasGroup>().alpha==1 && logo.questionMark.GetComponent<CanvasGroup>().alpha==0,"Main title must appear second");phase=3;
                }
                else if(phase==3 && logo.Elapsed>=logo.betweenLogoDelay+logo.beforeQuestionDelay+.15f)
                {
                    Check(logo.questionMark.GetComponent<CanvasGroup>().alpha==1 && Quaternion.Angle(logo.questionMark.rectTransform.localRotation,finalRotation)>1,"Question must rotate during entrance");phase=4;
                }
                else if(phase==4 && logo.IsFinished)
                {
                    Check(logo.expeditionLogo.rectTransform.sizeDelta.x<logo.gameNameLogo.rectTransform.sizeDelta.x && Vector3.Distance(logo.questionMark.rectTransform.localScale,finalScale)<.001f && Vector2.Distance(logo.questionMark.rectTransform.anchoredPosition,finalPosition)<.1f && Vector2.Distance(logo.questionMark.rectTransform.pivot,pivot)<.001f && Mathf.Abs(Quaternion.Dot(logo.questionMark.rectTransform.localRotation,finalRotation))>.99999f,"Final logo pose invalid | sizes="+logo.expeditionLogo.rectTransform.sizeDelta+"/"+logo.gameNameLogo.rectTransform.sizeDelta+" scale="+logo.questionMark.rectTransform.localScale+"/"+finalScale+" pos="+logo.questionMark.rectTransform.anchoredPosition+"/"+finalPosition+" pivot="+logo.questionMark.rectTransform.pivot+"/"+pivot+" angle="+Quaternion.Angle(logo.questionMark.rectTransform.localRotation,finalRotation));phase=5;since=EditorApplication.timeSinceStartup;
                }
                else if(phase==5 && EditorApplication.timeSinceStartup-since>.3 && !view.IsMenuTransitioning)
                {
                    ScreenCapture.CaptureScreenshot("Tools/SceneUiObjects_20261008/title-logo-final.png");view.ShowContinueScreen();phase=6;
                }
                else if(phase==6 && !view.IsMenuTransitioning)
                {
                    Check(logo.IsFinished && logo.gameObject.activeInHierarchy && logo.questionMark.GetComponent<CanvasGroup>().alpha==1,"Continue must preserve title logo");phase=99;EditorApplication.ExitPlaymode();
                }
            }
            catch(Exception error) { SessionState.SetBool(Key,false);Debug.LogException(error);EditorApplication.Exit(1); }
        }
    }
}
#endif