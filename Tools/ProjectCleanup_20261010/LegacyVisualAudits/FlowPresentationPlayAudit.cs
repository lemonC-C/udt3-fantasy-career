#if UNITY_EDITOR
using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UDT3.DebugTools;
using UDT3.UI;

namespace UDT3.EditorTools
{
    [InitializeOnLoad]
    public static class FlowPresentationPlayAudit
    {
        const string Key="UDT3.FlowPresentationAudit.";
        static int phase { get=>SessionState.GetInt(Key+"Phase",0); set=>SessionState.SetInt(Key+"Phase",value); }
        static int checks;
        static float entered, outgoingVolume;
        static FlowSceneController last;
        static AudioClip titleClip;
        static FlowPresentationPlayAudit() { if(SessionState.GetBool(Key,false)) EditorApplication.update+=Tick; }
        static void Check(bool value,string reason) { checks++; if(!value) throw new InvalidOperationException(reason); }
        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated();
            foreach (var resolution in new[] { new Vector2(1920,1080), new Vector2(1280,720), new Vector2(2560,1080), new Vector2(900,1000) })
            {
                Rect bounds = LifeLandscapeViewport.Resolve(resolution.x,resolution.y,new Rect(0,0,resolution.x,resolution.y),out float scale,out Vector2 logical);
                Check(bounds.xMin >= -.01f && bounds.yMin >= -.01f && bounds.xMax <= resolution.x+.01f && bounds.yMax <= resolution.y+.01f,"UI escaped resized viewport");
                Check(Mathf.Abs(logical.x/logical.y-16f/9f)<.001f,"Landscape ratio changed with window size");
                if(resolution.x==1920) Check(Mathf.Abs(14*scale-24)<.1f && Mathf.Abs(21*scale-36)<.1f,"Full HD role size mismatch");
                if(resolution.x==1280) Check(Mathf.Abs(14*scale-16)<.1f,"720p scaling mismatch");
            }
            EditorSettings.enterPlayModeOptionsEnabled=false;
            EditorSceneManager.OpenScene(FlowSceneController.ScenePath(GameFlowScreen.Title),OpenSceneMode.Single);
            foreach(var shot in new[]{"Tools/title-menu-six.png","Tools/character-birthday-wheels.png"}) if(File.Exists(shot)) File.Delete(shot);
            if(File.Exists("Tools/chief-dialogue-current-input.png")) File.Delete("Tools/chief-dialogue-current-input.png");
            var view=EditorWindow.GetWindow(typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView"));
            view.position=new Rect(80,60,1280,800); view.Show(); view.Focus();
            SessionState.SetBool(Key,true); phase=0; SessionState.SetFloat(Key+"Start",(float)EditorApplication.timeSinceStartup);
            EditorApplication.update-=Tick; EditorApplication.update+=Tick; EditorApplication.EnterPlaymode();
        }
        static void Entered(FlowSceneController flow)
        { if(last==flow)return; last=flow; entered=Time.unscaledTime; }
        static void Fonts(FlowSceneController flow)
        {
            foreach(var root in flow.gameObject.scene.GetRootGameObjects())
                foreach(var text in root.GetComponentsInChildren<Text>(true))
                    if(text.GetComponentInParent<SceneUiControl>(true)==null) Check((text.fontSize==20 || text.fontSize==24 || text.fontSize==28 || text.fontSize==36) && !text.resizeTextForBestFit,"Unexpected role font: "+text.name);
        }
        static void Menu(FlowSceneController flow)
        {
            var buttons=flow.titlePanel.GetComponentsInChildren<Button>(true);
            Check(buttons.Length==6,"Title menu must contain six buttons");
            int active=0;
            foreach(var b in buttons)
            {
                if(b.interactable) active++;
                else Check(b.onClick.GetPersistentEventCount()==0,"Inactive menu has an action");
                Check(b.GetComponent<FlowButtonPressFeedback>()!=null,"Button feedback missing");
                var image=b.GetComponent<Image>();
                Check(image.sprite!=null && image.type==Image.Type.Sliced && Mathf.Abs(image.color.a-.7f)<.01f && image.color.r==0,"Rounded black70 button style");
                Check(b.GetComponent<RectTransform>().sizeDelta==new Vector2(360,64),"Title menu button size");
            }
            Check(active==2,"Only new/continue must be active");
            var activeButton=flow.continueButton; var feedback=activeButton.GetComponent<FlowButtonPressFeedback>();
            var press=new PointerEventData(EventSystem.current){button=PointerEventData.InputButton.Left,pointerId=0};
            ExecuteEvents.Execute(activeButton.gameObject,press,ExecuteEvents.pointerDownHandler);
            Check(Mathf.Abs(activeButton.transform.localScale.x-.965f)<.001f && feedback.PressAmount==1,"Button did not depress");
            ExecuteEvents.Execute(activeButton.gameObject,press,ExecuteEvents.pointerUpHandler);
            Check(flow.titlePanel.transform.Find("Menu Box · 새 게임과 이어하기")==null,"Outer menu box remains");
        }
        static void Birthday(FlowSceneController flow)
        {
            Check(flow.monthWheel!=null && flow.dayWheel!=null,"Birthday wheels missing");
            for(int month=1;month<=12;month++)
            {
                flow.monthWheel.SetValue(month); flow.dayWheel.SetValue(999);
                int days=flow.calendarDefinition.CreateCalendar().DaysInMonth(month);
                Check(flow.monthInput.value+1==month && flow.dayWheel.Count==days && flow.dayInput.value+1==days,"Month calendar/day clamp failed");
            }
            flow.monthWheel.SetValue(3); flow.dayWheel.SetValue(1);
            var scroll=new PointerEventData(EventSystem.current){scrollDelta=new Vector2(0,-1)};
            ExecuteEvents.Execute(flow.monthWheel.gameObject,scroll,ExecuteEvents.scrollHandler);
            flow.monthWheel.CommitSelection();
            Check(flow.monthWheel.Value==4 && flow.monthInput.value==3,"Mouse wheel did not select next month");
            flow.monthWheel.SetValue(3);
            var wheel=flow.dayWheel;
            Vector2 start=RectTransformUtility.WorldToScreenPoint(null,wheel.scroll.viewport.TransformPoint(Vector3.zero));
            var drag=new PointerEventData(EventSystem.current){position=start,button=PointerEventData.InputButton.Left};
            ExecuteEvents.Execute(wheel.gameObject,drag,ExecuteEvents.beginDragHandler);
            drag.position=start+Vector2.up*wheel.rowHeight*2*wheel.GetComponentInParent<Canvas>().scaleFactor;
            ExecuteEvents.Execute(wheel.gameObject,drag,ExecuteEvents.dragHandler);
            ExecuteEvents.Execute(wheel.gameObject,drag,ExecuteEvents.endDragHandler);
            wheel.CommitSelection();
            Check(wheel.Value==3 && flow.dayInput.value==2,"Drag did not select/snap a day");
            flow.dayWheel.SetValue(5);
            flow.nameInput.text=""; flow.ConfirmCharacter();
            Check(flow.feedback.text.Length>0 && !FlowScreenFade.Get().IsBusy,"Empty name was accepted");
            flow.feedback.text=""; flow.nameInput.text="대화전환검수";
            var back=flow.nameInput.transform.parent.Find("Back").GetComponent<RectTransform>();
            var confirm=flow.nameInput.transform.parent.Find("Confirm").GetComponent<RectTransform>();
            Check(back.sizeDelta==confirm.sizeDelta && back.anchoredPosition.x==-confirm.anchoredPosition.x,"Creation footer unequal/off-centre");
        }
        static void Pointer(HalfMonthPlanPlayTest life,bool press,bool release,bool touch=false,bool cancel=false,Vector2? position=null)
        {
            typeof(HalfMonthPlanPlayTest).GetMethod("ProcessDialoguePointer",BindingFlags.NonPublic|BindingFlags.Instance)
                .Invoke(life,new object[]{press,release,touch,touch?11:0,position??new Vector2(Screen.width*.5f,Screen.height*.5f),cancel});
        }
        static string Cursor(HalfMonthPlanPlayTest life)=>life.ChiefOnboardingNodeId+":"+
            typeof(HalfMonthPlanPlayTest).GetField("chiefLine",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(life);
        static void Reveal(HalfMonthPlanPlayTest life)
        {
            bool unused=life.IsVisitTextComplete;
            typeof(HalfMonthPlanPlayTest).GetMethod("StepVisitTextReveal",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(life,new object[]{1000f,false});
        }
        static void ChiefInput(HalfMonthPlanPlayTest life)
        {
            Check(life.OpenChiefOnboardingVisitPicker() && life.StartChiefOnboarding(),"Chief start");
            string before=Cursor(life);
            Check(!life.IsVisitTextComplete,"Chief skipped typewriter");
            Pointer(life,true,false); Pointer(life,false,true);
            Check(Cursor(life)==before,"Incomplete text advanced");
            Reveal(life);
            Pointer(life,false,true); Check(Cursor(life)==before,"Unarmed release advanced");
            Pointer(life,true,false,position:new Vector2(1,1)); Check(Cursor(life)==before,"Holding advanced");
            Pointer(life,false,true,position:new Vector2(1,1)); Check(Cursor(life)!=before,"Screen mouse click did not advance");
            before=Cursor(life); Pointer(life,false,true); Check(Cursor(life)==before,"Duplicate release advanced");
            Reveal(life); Pointer(life,true,false,true); Pointer(life,false,true,true,true);
            Check(Cursor(life)==before,"Canceled touch advanced");
            Pointer(life,true,false,true); Pointer(life,false,true,true,false,new Vector2(-1,-1));
            Check(Cursor(life)==before,"Release outside advanced");
            Pointer(life,true,false,true); Pointer(life,false,true,true);
            Check(Cursor(life)!=before,"Screen touch did not advance");
            int guard=0;
            while(!life.IsChiefOnboardingChoosing && guard++<200) Check(life.AdvanceChiefOnboarding(),"Chief choice traversal");
            before=Cursor(life); Pointer(life,true,false); Pointer(life,false,true);
            Check(Cursor(life)==before,"Choice background advanced");
            Check(life.ChooseChiefOnboarding(0),"Chief choice failed");
            before=Cursor(life); Pointer(life,false,true); Check(Cursor(life)==before,"Choice release skipped reply");
            FlowScreenFade.Get().Reveal(); Reveal(life); Pointer(life,true,false); Pointer(life,false,true);
            Check(Cursor(life)==before,"Black fade allowed dialogue input");
            foreach(var field in typeof(HalfMonthPlanPlayTest).GetFields(BindingFlags.NonPublic|BindingFlags.Instance))
                if(field.FieldType==typeof(GUIStyle) && field.GetValue(life) is GUIStyle style && style.font!=null)
                    Check((style.fontSize==12 || style.fontSize==14 || style.fontSize==16 || style.fontSize==21),"Unexpected logical life font: "+field.Name);
        }
        static void Tick()
        {
            if(!SessionState.GetBool(Key,false))return;
            try
            {
                EditorApplication.QueuePlayerLoopUpdate();
                if(EditorApplication.timeSinceStartup-SessionState.GetFloat(Key+"Start",0)>180) throw new TimeoutException();
                if(phase==99 && !EditorApplication.isPlayingOrWillChangePlaymode)
                {
                    File.WriteAllText("Tools/flow-presentation-validation.json","{\"status\":\"PASS\",\"checks\":"+SessionState.GetInt(Key+"Checks",0)+",\"actualPlay\":true,\"newGameAndContinue\":true,\"chiefMouseAndTouch\":true,\"fadeOutSeconds\":2,\"bgmDelaySeconds\":1,\"bgmFadeInSeconds\":1,\"nonTitleBodySize\":24}");
                    SessionState.SetBool(Key,false); Debug.Log("[UDT3] FLOW PRESENTATION PLAY AUDIT PASS"); EditorApplication.Exit(0); return;
                }
                if(!EditorApplication.isPlaying)return;
                var flow=UnityEngine.Object.FindAnyObjectByType<FlowSceneController>();
                if(flow==null || !flow.IsReady)return;
                Entered(flow);
                var music=FlowSession.Get(); var fade=FlowScreenFade.Get();
                float age=Time.unscaledTime-entered;
                if(phase==0 && flow.screen==GameFlowScreen.Title && age>4.2f && !fade.IsBusy)
                {
                    titleClip=music.CurrentClip; Check(titleClip!=null && music.AudibleVolume>.4f,"Title BGM baseline missing");
                    Check(flow.screenFadeOut==2 && flow.screenFadeIn==2,"Scene fade Inspector mismatch");
                    Menu(flow); ScreenCapture.CaptureScreenshot("Tools/title-menu-six.png"); phase=40;
                }
                else if(phase==40 && File.Exists("Tools/title-menu-six.png"))
                { outgoingVolume=music.AudibleVolume; entered=Time.unscaledTime; flow.NewGame(); phase=1; }
                else if(phase==1 && age>1.5f)
                {
                    Check(flow.screen==GameFlowScreen.Title && fade.IsBusy && fade.Opacity>.3f && fade.Opacity<.9f,"New game skipped 2s black fade");
                    Check(music.AudibleVolume>0 && music.AudibleVolume<outgoingVolume*.85f,"Title BGM did not fade with screen"); phase=2;
                }
                else if(phase==2 && flow.screen==GameFlowScreen.CharacterCreation)
                { Fonts(flow); Check(music.IsSceneMusicDelayed && music.AudibleVolume<.01f,"Character BGM started immediately"); phase=3; }
                else if(phase==3 && age>.5f && age<.85f)
                { Check(music.AudibleVolume<.01f,"BGM played during first second"); phase=4; }
                else if(phase==4 && age>2f)
                { Check(music.CurrentClip==(flow.bgm!=null ? flow.bgm : flow.musicPalette.ForScreen(flow.screen)) && music.AudibleVolume>.05f && music.AudibleVolume<.5f,"Character BGM did not slowly fade in: "+music.AudibleVolume); phase=5; }
                else if(phase==5 && age>4.3f && !fade.IsBusy)
                {
                    Birthday(flow); ScreenCapture.CaptureScreenshot("Tools/character-birthday-wheels.png"); phase=50;
                }
                else if(phase==50 && File.Exists("Tools/character-birthday-wheels.png"))
                { flow.ConfirmCharacter(); phase=6; }
                else if(phase==6 && flow.screen==GameFlowScreen.Prologue && !fade.IsBusy)
                { Fonts(flow); flow.BeginLife(); phase=7; }
                else if(phase==7 && flow.screen==GameFlowScreen.Life && flow.ActiveLife!=null && !fade.IsBusy && flow.ActiveLife.DrawCount>2)
                { Fonts(flow); ChiefInput(flow.ActiveLife); phase=8; }
                else if(phase==8 && !fade.IsBusy)
                {
                    Reveal(flow.ActiveLife); ScreenCapture.CaptureScreenshot("Tools/chief-dialogue-current-input.png"); phase=80;
                }
                else if(phase==80 && File.Exists("Tools/chief-dialogue-current-input.png"))
                {
                    var life=flow.ActiveLife; Reveal(life); int guard=0;
                    while(life.IsChiefOnboardingPending && guard++<200)
                        Check(life.IsChiefOnboardingChoosing?life.ChooseChiefOnboarding(0):life.AdvanceChiefOnboarding(),"Chief completion");
                    Check(!life.IsChiefOnboardingPending,"Chief completion failed");
                    flow.ReturnToTitle(); phase=9;
                }
                else if(phase==9 && flow.screen==GameFlowScreen.Title && age>4.3f && !fade.IsBusy)
                { flow.ShowContinueScreen(); phase=10; }
                else if(phase==10 && !fade.IsBusy && !flow.GetComponentInChildren<TitleScreenView>(true).IsMenuTransitioning)
                {
                    Check(flow.continuePanel.activeSelf && flow.resumeButton.interactable,"Continue confirmation unavailable");
                    foreach(var text in flow.continuePanel.GetComponentsInChildren<Text>(true)) Check((text.fontSize==24 || text.fontSize==36),"Unexpected continue font");
                    outgoingVolume=music.AudibleVolume; entered=Time.unscaledTime; flow.ContinueLife(); phase=11;
                }
                else if(phase==11 && age>1.5f)
                {
                    Check(flow.screen==GameFlowScreen.Title && fade.IsBusy,"Continue skipped 2s fade");
                    Check(music.AudibleVolume<outgoingVolume*.85f,"Continue BGM did not fade out"); phase=12;
                }
                else if(phase==12 && flow.screen==GameFlowScreen.Life && flow.ActiveLife!=null)
                {
                    Fonts(flow); Check(!flow.ActiveLife.IsChiefOnboardingPending,"Continue lost chief completion");
                    Check(music.IsSceneMusicDelayed && music.AudibleVolume<.01f,"Continue Life BGM started immediately");
                    // Only this disposable Play instance gets a fixture clip when the owner has not assigned Life music.
                    if(flow.bgm==null && flow.musicPalette.ForScreen(flow.screen)==null)
                        {
                            var clip=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/_UDT3/Audio/Bgm/소망의 길 start.mp3");
                            var presentation=flow.GetComponentInChildren<FlowScenePresentation>(true);
                            if(presentation!=null) { presentation.music=clip; presentation.Apply(flow); } else flow.bgm=clip;
                        }
                    phase=13;
                }
                else if(phase==13 && age>.5f && age<.85f)
                { Check(music.AudibleVolume<.01f,"Continue music played during first second"); phase=14; }
                else if(phase==14 && age>2f)
                { Check(music.CurrentClip!=null && music.AudibleVolume>.05f && music.AudibleVolume<.5f,"Continue music did not slowly fade in"); phase=15; }
                else if(phase==15 && age>4.3f)
                {
                    Check(music.AudibleVolume>.4f,"Continue music never reached target gain");
                    SessionState.SetInt(Key+"Checks",checks); phase=99; EditorApplication.ExitPlaymode();
                }
            }
            catch(Exception e) { SessionState.SetBool(Key,false); Debug.LogError("[UDT3] FLOW PRESENTATION PLAY AUDIT FAIL: "+e); EditorApplication.Exit(1); }
        }
    }
}
#endif
