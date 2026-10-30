#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UDT3.UI;
using UDT3.DebugTools;
namespace UDT3.EditorTools
{
    [InitializeOnLoad] public static class SceneUiLifeCaptureAudit
    {
        const string Key="UDT3.NativeLifeCapture";
        static SceneUiControl edited;
        static int phase,index;static double next,start;static HalfMonthPlanPlayTest life;static string[] modes;
        static SceneUiLifeCaptureAudit() { if(SessionState.GetBool(Key,false))EditorApplication.update+=Tick; }
        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated(); EditorSettings.enterPlayModeOptionsEnabled=false;
            EditorSceneManager.OpenScene(FlowSceneController.ScenePath(GameFlowScreen.Life),OpenSceneMode.Single);
            EditorSceneManager.playModeStartScene=null;
            typeof(SceneUiSceneBuilder).GetMethod("FixedGameView",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Static).Invoke(null,null);
            SessionState.SetBool(Key,true);EditorApplication.update+=Tick;EditorApplication.EnterPlaymode();
        }
        static void Check(bool value,string message) { if(!value)throw new InvalidOperationException(message); }
        static void Click(string caption)
        {
            var renderer=SceneUiRenderer.Find("Life");
            var node=renderer.GetComponentsInChildren<SceneUiControl>(false).FirstOrDefault(x=>x.button!=null && x.button.IsInteractable() && x.GetComponentsInChildren<UnityEngine.UI.Text>().Any(t=>t.text.Contains(caption)));
            Check(node!=null,"Native button missing: "+caption+" | "+string.Join(" / ",renderer.GetComponentsInChildren<SceneUiControl>(false).Where(x=>x.button!=null).Select(x=>x.gameObject.name+":"+x.button.interactable)));
            var pointer=new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current) { button=UnityEngine.EventSystems.PointerEventData.InputButton.Left };
            UnityEngine.EventSystems.ExecuteEvents.Execute(node.gameObject,pointer,UnityEngine.EventSystems.ExecuteEvents.pointerDownHandler);
            Check(Mathf.Abs(node.transform.localScale.x-.965f)<.001f,"Native button press scale missing");
            UnityEngine.EventSystems.ExecuteEvents.Execute(node.gameObject,pointer,UnityEngine.EventSystems.ExecuteEvents.pointerUpHandler);
            node.button.onClick.Invoke();
        }
        static void Tick()
        {
            if(!SessionState.GetBool(Key,false))return;
            try
            {
                EditorApplication.QueuePlayerLoopUpdate();
                if(phase==99&&!EditorApplication.isPlayingOrWillChangePlaymode) { SessionState.SetBool(Key,false);Debug.Log("[UDT3] NATIVE LIFE UI CAPTURE PASS | NativeButtonClick | PressFeedback | InspectorOverride | SerializedPanels");EditorApplication.Exit(0);return; }
                if(!EditorApplication.isPlaying)return;
                if(phase==0)
                {
                    var flow=UnityEngine.Object.FindAnyObjectByType<FlowSceneController>();if(flow==null||!flow.IsReady||FlowScreenFade.Get().IsBusy)return;
                    flow.ActiveLife.gameObject.SetActive(false);life=UnityEngine.Object.Instantiate(flow.lifeTemplate,flow.lifeTemplate.transform.parent);
                    var so=new SerializedObject(life);so.FindProperty("lifeSaveFileName").stringValue="native-life-capture-"+Guid.NewGuid().ToString("N")+".json";so.FindProperty("dialogueCharactersPerSecond").floatValue=100000;so.ApplyModifiedPropertiesWithoutUndo();
                    life.ConfigureFlowOnboarding();life.ConfigureInitialIdentity("UI 검수",3,5);life.gameObject.SetActive(true);next=EditorApplication.timeSinceStartup+.5;start=next;phase=1;return;
                }
                if(EditorApplication.timeSinceStartup-start>180)throw new TimeoutException("Life capture timed out");
                if(EditorApplication.timeSinceStartup<next||life.IsScreenTransitioning||life.IsGrowthAnimationPlaying)return;
                if(phase!=3 && !SceneUiRenderer.Find("Life").GetComponentsInChildren<SceneUiControl>(false).Any(x=>x.button!=null && x.button.IsInteractable()))return;
                foreach(var footer in SceneUiRenderer.Find("Life").GetComponentsInChildren<SceneUiControl>(false).Where(x=>x.button!=null && x.key.Contains("BottomButton"))){Check(Mathf.Abs(footer.generatedSize.x-360)<1 && Mathf.Abs(footer.generatedSize.y-64)<1,"Footer size mismatch "+footer.key+" "+footer.generatedSize);Check(Mathf.Abs(footer.generatedPosition.y+916)<1,"Footer height mismatch "+footer.key+" "+footer.generatedPosition);Check(footer.image.sprite!=null && footer.image.sprite.border.x>0 && footer.image.type==UnityEngine.UI.Image.Type.Sliced,"Footer rounded sprite missing");Check(Mathf.Abs(footer.imageColor.a-.9f)<.001f,"Footer opacity inconsistent");Check(footer.label.fontSize==28 && footer.label.alignment==TextAnchor.MiddleCenter,"Footer text inconsistent");}
                if(phase==1) { var menuState=UnityEngine.Object.FindAnyObjectByType<LifeMenuView>();Check(menuState.menuButton.colors.disabledColor==menuState.menuButton.colors.normalColor,"Menu changes color when blocked");Check(!SceneUiRenderer.Find("Life").GetComponentsInChildren<SceneUiControl>(true).Any(x=>x.key.EndsWith("/PageBody/Label/1")),"Page heading exists");var date=SceneUiRenderer.Find("Life").GetComponentsInChildren<SceneUiControl>(false).First(x=>x.key.EndsWith("/PageBody/Label/0"));Check(date.label.fontSize==45 && date.label.alignment==TextAnchor.MiddleCenter,"Date size or centering incorrect");edited=SceneUiRenderer.Find("Life").GetComponentsInChildren<SceneUiControl>(false).First(x=>x.label!=null&&!string.IsNullOrEmpty(x.label.text));edited.fontSizeOverride=31;edited.positionOffset=new Vector2(9,0);
                    Check(life.IsChiefOnboardingPending,"First home must be onboarding");Check(SceneUiRenderer.Find("Life").GetComponentsInChildren<SceneUiControl>(false).Count(x=>x.button!=null)==1,"Onboarding home must have only Visit");var badge=SceneUiRenderer.Find("Life").GetComponentsInChildren<SceneUiControl>(false).First(x=>x.label!=null && x.label.text=="!");Check(badge.label.color.r>.8f && badge.label.color.g<.25f,"Unread badge must be red");var circle=SceneUiRenderer.Find("Life").GetComponentsInChildren<SceneUiControl>(false).First(x=>x.kind=="Image" && x.key.Contains("DrawActivityMenuBadge"));Check(circle.transform.parent==badge.transform.parent && circle.transform.GetSiblingIndex()<badge.transform.GetSiblingIndex(),"Badge circle must render below its text");ScreenCapture.CaptureScreenshot("Tools/SceneUiObjects_20261008/onboarding-home-unread.png");Click("방문");phase=14; }
                else if(phase==14) { Check(life.CurrentScreen==PlanScreen.ActivityKinds && life.IsChiefOnboardingPending,"Home Visit must open the chief visit picker");Click("뒤로가기");phase=15; }
                else if(phase==15) { Check(life.CurrentScreen==PlanScreen.Home && !life.HasUnreadActivityMenu("VISIT"),"Read Visit must return to onboarding home");Check(SceneUiRenderer.Find("Life").GetComponentsInChildren<SceneUiControl>(false).Any(x=>x.label!=null && x.label.text=="1"),"Read badge must show one event");ScreenCapture.CaptureScreenshot("Tools/SceneUiObjects_20261008/onboarding-home-read.png");Click("방문");phase=2; }
                else if(phase==2) { Check(edited.label.fontSize==31,"Inspector font override lost after repaint");edited.fontSizeOverride=0;edited.positionOffset=Vector2.zero;Click("마을 광장");phase=3; }
                else if(phase==3)
                {
                    if(life.IsDialogueSceneTransitioning) { next=EditorApplication.timeSinceStartup+.03;return; }
                    var nodes=SceneUiRenderer.Find("Life").GetComponentsInChildren<SceneUiControl>(false);Check(!nodes.Any(x=>x.key.EndsWith("/PageBody/Label/1") && x.label!=null && x.label.text=="촌장 이드로"),"Chief heading reappeared");var menu=UnityEngine.Object.FindAnyObjectByType<LifeMenuView>();var caption=menu.menuButton.GetComponentInChildren<UnityEngine.UI.Text>();Check(caption.text=="메뉴" && caption.fontSize==24 && caption.preferredHeight<=caption.rectTransform.rect.height,"Menu caption does not fit");foreach(var n in nodes.Where(x=>x.label!=null && new[]{"기력","피로","소지 금액"}.Contains(x.label.text)))Check(n.label.fontSize==24,"Resource title size differs");if(life.IsChiefOnboardingPending)ScreenCapture.CaptureScreenshot("Tools/SceneUiObjects_20261008/chief-header-caption.png");
                    if(!life.IsChiefOnboardingPending) { phase=4; }
                    else if(string.IsNullOrEmpty(life.ChiefOnboardingNodeId))throw new InvalidOperationException("Native Chief card did not dispatch");
                    else if(life.IsChiefOnboardingChoosing)
                    {
                        Check(life.IsChoicePopupOpen,"Chief choice did not open its separate popup");
                        if(!life.IsChoicePopupReady) { next=EditorApplication.timeSinceStartup+.03;return; }
                        Check(!string.IsNullOrEmpty(life.RetainedChoiceText),"Chief popup lost the approved preceding dialogue");
                        Check(life.ChooseChiefOnboarding(0),"Chief choice failed after its popup became ready");
                    }
                    else if(life.IsVisitTextComplete)Check(life.AdvanceChiefOnboarding(),"Chief advance failed after its source text completed");
                }
                else if(phase==4) { life.enabled=false;life.enabled=true;Check(life.CurrentScreen==PlanScreen.Home,"Chief must return Home");var homeNodes=SceneUiRenderer.Find("Life").GetComponentsInChildren<SceneUiControl>(false);var homeButtons=homeNodes.Where(x=>x.button!=null).ToArray();Check(homeButtons.Length==5 && homeButtons.All(x=>x.generatedSize.y>x.generatedSize.x),"Home must have five tall cards");Check(homeButtons.Max(x=>x.generatedPosition.y)-homeButtons.Min(x=>x.generatedPosition.y)<1,"Home cards must occupy one row");Check(homeNodes.Count(x=>x.kind=="Image" && x.key.Contains("DrawHomeMenuIcon"))==10,"Five white circles and five icons");ScreenCapture.CaptureScreenshot("Tools/SceneUiObjects_20261008/home.png");index=0;phase=11; }
                else if(phase==11) { foreach(var card in SceneUiRenderer.Find("Life").GetComponentsInChildren<SceneUiControl>(false).Where(x=>x.key.Contains("DrawHomeScreen/Button/"))){var color=card.image.sprite.texture.GetPixel(32,32);Check(color.r<.99f || color.g<.99f || color.b<.99f,"Home colors lost after disable/enable");}Check(!life.IsScreenTransitioning,"UI transition should be removed");if(index==4) { phase=5; } else { Click(new[]{"능력치", "아이템", "관계도", "기억카드"}[index]);phase=12; } }
                else if(phase==12) { Check(life.CurrentScreen==new[]{PlanScreen.Stats,PlanScreen.Items,PlanScreen.Relations,PlanScreen.MemoryCards}[index],"Home menu dispatch failed");if(index==0) { var nodes=SceneUiRenderer.Find("Life").GetComponentsInChildren<SceneUiControl>(false);Check(!nodes.Any(x=>x.label!=null && x.label.text=="다음 능력치까지의 경험치"),"Stats helper headline must be removed");var track=nodes.First(x=>x.kind=="Panel" && x.key.Contains("DrawHomeStats/Panel/0"));Check(track.generatedSize.x>390 && track.generatedSize.x<440,"XP track must be half its previous width"); }ScreenCapture.CaptureScreenshot("Tools/SceneUiObjects_20261008/home-detail-"+index+".png");phase=13; }
                else if(phase==13) { Click("홈으로");index++;phase=11; }
                else if(phase==5) { Check(life.OpenSchedule(),"Calendar failed");phase=6; }
                else if(phase==6) { Check(!SceneUiRenderer.Find("Life").GetComponentsInChildren<SceneUiControl>(false).Any(x=>x.label!=null && x.label.text=="직전 일정 복사"),"Copy schedule button remains");Check(life.OpenSlotPicker(0),"Activity kinds failed");phase=20; }
                else if(phase==20) { var nodes=SceneUiRenderer.Find("Life").GetComponentsInChildren<SceneUiControl>(false);var cards=nodes.Where(x=>x.button!=null && x.key.Contains("DrawActivityKindsScreen/Button/")).ToArray();Check(cards.All(x=>x.generatedSize.x<200),"Activity cards must be narrower");foreach(var c in cards.Where(x=>!x.button.interactable)){var center=c.image.sprite.texture.GetPixel(32,32);Check(center.r>.99f && center.g>.99f && center.b>.99f && Mathf.Abs(c.image.color.a-.9f)<.001f,"Disabled card must be white90");}Check(cards.Length==8 && cards.All(x=>x.generatedSize.y>x.generatedSize.x),"Eight activity menus must be tall cards");Check(cards.Max(x=>x.generatedPosition.y)-cards.Min(x=>x.generatedPosition.y)<1,"Eight activity menus must occupy one row");Check(nodes.Count(x=>x.kind=="Image" && x.key.Contains("DrawActivityKindIcon"))==16,"Activity menus need eight circles and icons");ScreenCapture.CaptureScreenshot("Tools/SceneUiObjects_20261008/activity-kind-cards.png");Debug.Log("[UDT3] ACTIVITY KIND CARDS PASS | EightTallCards | OneRow | IconsAndBadges");Click("뒤로가기");phase=21; }
                else if(phase==21) { Check(life.CurrentScreen==PlanScreen.Calendar,"Empty slot Back must return Calendar after Chief");Check(life.OpenSlotPicker(0) && life.SelectMode("REST_HOME") && life.ChooseActivity("ACT_REST_HOME"),"Seed editable rest slot failed");phase=22; }
                else if(phase==22) { Click("뒤로가기");phase=23; }
                else if(phase==23) { Check(life.CurrentScreen==PlanScreen.Calendar && life.Plan.GetSlot(0)=="ACT_REST_HOME","Back must preserve selected plan slot");Check(life.OpenSlotPicker(0),"Reopen filled slot failed");phase=24; }
                else if(phase==24) { Click("이 자리 비우기");phase=25; }
                else if(phase==25) { Check(life.CurrentScreen==PlanScreen.Calendar && string.IsNullOrEmpty(life.Plan.GetSlot(0)),"Clear must empty selected slot and return Calendar");Check(life.ChiefOnboardingNodeId==null,"Completed Chief cursor must be cleared");Debug.Log("[UDT3] CALENDAR NATIVE NAVIGATION PASS | EmptyBack | FilledBackPreservesDraft | ClearReturnsCalendar");Check(life.OpenSlotPicker(0),"Activity kinds failed");modes=life.Catalog.Cards.Select(x=>x.ModeId.Value).Distinct().ToArray();index=0;phase=7; }
                else if(phase==7) { if(index==modes.Length){Check(life.BackToCalendar(),"Return Calendar before results");for(int slot=0;slot<4;slot++){Check(life.OpenSlotPicker(slot)&&life.SelectMode("TRAIN_SELF")&&life.ChooseActivity("ACT_TRAIN_SELF_STAMINA_BASIC"),"Fill result plan");Check(life.BackToCalendar(),"Return calendar");}Check(life.ExecuteSelectedPlan(),"Execute result plan");phase=30;return;} if(life.OpenActivityPopup(modes[index]))phase=8;else index++; }
                else if(phase==30)
                {
                    Check(life.CurrentScreen==PlanScreen.Results,"Result screen missing");
                    var panels=life.LastResultPanelRects;Check(panels.Count==2,"Two result panels required");
                    float scale=1920f/1120;Check(Mathf.Abs(panels[0].height-366*scale)<2,"Result height must be 1.5 times original");
                    Check(Mathf.Abs(panels[0].width-(676-12)*.44f*scale)<2,"Result panel width changed");
                    Rect media=life.LastActivityMediaRect;Check(Mathf.Abs(media.width/media.height-16f/9)<.001f,"Result image must be 16:9");
                    Check(Mathf.Abs(media.width-(panels[1].width-32*scale))<2,"Result image must fill padded panel width");
                    var nodes=SceneUiRenderer.Find("Life").GetComponentsInChildren<SceneUiControl>(false);
                    var schedule=nodes.First(x=>x.key.Contains("DrawResultSchedule/Label/0"));var stats=nodes.First(x=>x.key.Contains("DrawStatGauges/Label/0"));
                    Check(schedule.label.text=="일정"&&stats.label.text=="능력"&&schedule.generatedPosition.y>stats.generatedPosition.y,"Schedule must be above ability");
                    foreach(var label in nodes.Where(x=>x.key.Contains("DrawActivityScene/Label/")))Check(-label.generatedPosition.y+label.generatedSize.y<=panels[1].yMax+1,"Result explanation or reward outside panel");
                    ScreenCapture.CaptureScreenshot("Tools/SceneUiObjects_20261008/result-layout.png");
                    SceneUiSceneBuilder.FlushCapture();Debug.Log("[UDT3] RESULT LAYOUT PASS | Height1.5 | SameWidth | ScheduleAboveAbility | Image16x9 | PaddedFullWidth | RewardsInsidePanel");
                    phase=99;EditorApplication.ExitPlaymode();return;
                }
                else if(phase==8)
                {
                    if(modes[index]=="TRAIN_SELF")
                    {
                        var nodes=SceneUiRenderer.Find("Life").GetComponentsInChildren<SceneUiControl>(false);
                        var cards=nodes.Where(x=>x.button!=null && x.key.Contains("DrawGrowthActivityCards/Button/")).ToArray();
                        Check(cards.Length==7 && cards.Max(x=>x.generatedPosition.y)-cards.Min(x=>x.generatedPosition.y)<1,"Seven training cards must be in one row");
                        Check(nodes.Count(x=>x.kind=="Image" && x.key.Contains("DrawActivityAbilityIcon"))==14,"Each training needs a white circle and icon");
                        Check(!nodes.Any(x=>x.label!=null && life.Catalog.Cards.Where(c=>c.ModeId.Value=="TRAIN_SELF").Any(c=>x.label.text==c.Description)),"Training must omit descriptions");
                        Check(cards.All(x=>x.GetComponentsInChildren<UnityEngine.UI.Text>().Count(t=>t.text.EndsWith(" XP",StringComparison.Ordinal))==3 && x.GetComponentsInChildren<UnityEngine.UI.Text>().Count(t=>t.text.EndsWith(" +4 XP",StringComparison.Ordinal))==1 && x.GetComponentsInChildren<UnityEngine.UI.Text>().Count(t=>t.text.EndsWith(" +2 XP",StringComparison.Ordinal))==2),"Each training card must show its approved three XP rows");
                        Check(life.ActivityCardTextFits,"Training text overflow");
                        Check(cards.All(x=>x.generatedSize.y<520),"Training cards must have compact height");
                        foreach(var card in life.Catalog.Cards.Where(c=>c.ModeId.Value=="TRAIN_SELF" && !life.IsActivityAvailable(c.ActivityId.Value)))
                        {
                            Check(!nodes.Any(x=>x.label!=null && x.label.text==card.UnlockHint),"Unlock explanation must be removed");
                            string reason=card.LockReason.Replace("책 필요 · ","책 필요\n");
                            var button=cards.Single(x=>x.GetComponentsInChildren<UnityEngine.UI.Text>().Any(t=>t.text==card.DisplayName));
                            string shown=string.Join(" ",button.GetComponentsInChildren<SceneUiControl>()
                                .Where(x=>x.label!=null && (x.key.Contains("DrawGrowthCardLockHeader/") || x.key.Contains("DrawGrowthCardLockDetails/")))
                                .Select(x=>x.label.text)).Replace('\n',' ');
                            Check(shown==reason.Replace('\n',' '),"Required book or condition must remain visible");
                        }
                        ScreenCapture.CaptureScreenshot("Tools/SceneUiObjects_20261008/self-training-cards.png");Click("맨몸 기초 단련");phase=26;
                    }
                    else
                    {
                        if(modes[index]=="LEARN")
                        {
                            var nodes=SceneUiRenderer.Find("Life").GetComponentsInChildren<SceneUiControl>(false);
                            var labels=nodes.Where(x=>x.label!=null).ToArray();
                            var lessons=life.Catalog.Cards.Where(c=>c.ModeId.Value=="LEARN").ToArray();
                            var eligible=lessons.Where(c=>life.IsActivityAvailable(c.ActivityId.Value)).ToArray();
                            Check(lessons.Length==12,"Approved lesson catalog must retain twelve lessons");
                            Check(eligible.Length>0 && life.RenderedPopupActivityCount==eligible.Length,"Learning rendered count must match actual unlocked lessons");
                            var cards=nodes.Where(x=>x.button!=null && x.key.Contains("DrawGrowthActivityCards/Button/")).ToArray();
                            Check(cards.Length==eligible.Length,"Learning button count must match actual unlocked lessons");
                            foreach(var lesson in eligible)
                            {
                                Check(labels.Any(x=>x.label.text==lesson.DisplayName),"Learning title must remain visible: "+lesson.ActivityId.Value);
                                Check(labels.Any(x=>x.label.text=="돈 -60G"),"Learning money cost must remain visible");
                                Check(labels.Any(x=>x.label.text=="기력 -24"),"Learning energy cost must remain visible");
                                Check(labels.Any(x=>x.label.text=="피로 +6"),"Learning fatigue must remain visible");
                            }
                            Check(cards.All(x=>x.GetComponentsInChildren<UnityEngine.UI.Text>().Any(t=>t.text.EndsWith(" XP",StringComparison.Ordinal))),"Learning expected XP must remain visible");
                            foreach(var locked in lessons.Where(c=>!life.IsActivityAvailable(c.ActivityId.Value)))
                            {
                                Check(!labels.Any(x=>x.label.text==locked.DisplayName),"Locked learning title must be absent: "+locked.ActivityId.Value);
                                Check(string.IsNullOrEmpty(locked.LockReason)||!labels.Any(x=>x.label.text==locked.LockReason),"Locked learning condition must be absent: "+locked.ActivityId.Value);
                            }
                            Check(!nodes.Any(x=>x.label!=null && lessons.Any(c=>x.label.text==c.Description)),"Learning descriptions remain");
                            Check(life.ActivityCardTextFits,"Learning card text overflow");
                            ScreenCapture.CaptureScreenshot("Tools/SceneUiObjects_20261008/learn-cards.png");
                            Debug.Log("[UDT3] LEARN CARDS PASS | SharedCardLayout | SeparateCostsAndResults | NoDescription | UnlockedOnly | NoLockedLabels");
                        }
                        Check(life.CloseActivityPopup(),"Close activity failed");index++;phase=7;
                    }
                }
                else if(phase==26) { Check(life.CurrentScreen==PlanScreen.Calendar && life.Plan.GetSlot(0)=="ACT_TRAIN_SELF_STAMINA_BASIC","Training native click must plan activity and return Calendar");var labels=SceneUiRenderer.Find("Life").GetComponentsInChildren<SceneUiControl>(false).Where(x=>x.label!=null && x.key.Contains("DrawCalendarScreen/Label/")).Select(x=>x.label.text).ToArray();Check(!labels.Any(x=>x.Contains("첫") && x.Contains("활동")),"Filled first slot still has ordinal heading");Check(life.PlanningEnergyRemaining<life.Player.EnergyBudgetCurrent,"Planned activity must reserve energy immediately");Check(life.OpenSlotPicker(0),"Reopen training slot failed");index++;phase=7;Debug.Log("[UDT3] SELF TRAINING CARDS PASS | SevenInOneRow | Icons | LocksAndUnlockHints | NoDescription | ThreeXpRows422 | NativeSelection"); }
                next=EditorApplication.timeSinceStartup+(phase==3 ? .03 : 1);
            }
            catch(Exception error) { SceneUiSceneBuilder.FlushCapture();SessionState.SetBool(Key,false);Debug.LogException(error);EditorApplication.Exit(1); }
        }
    }
}
#endif
