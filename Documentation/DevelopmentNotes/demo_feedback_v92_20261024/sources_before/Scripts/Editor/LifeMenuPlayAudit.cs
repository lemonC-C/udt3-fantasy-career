#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UDT3.UI;
namespace UDT3.EditorTools
{
    [InitializeOnLoad] public static class LifeMenuPlayAudit
    {
        const string Key="UDT3.LifeMenuAudit";static int phase;static double next,started;static LifeMenuView menu;static string[] slotBytes;static string expectedName;static AudioClip tone;
        static LifeMenuPlayAudit(){if(SessionState.GetBool(Key,false))EditorApplication.update+=Tick;}
        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated();EditorSettings.enterPlayModeOptionsEnabled=false;EditorSceneManager.playModeStartScene=null;
            EditorSceneManager.OpenScene(FlowSceneController.ScenePath(GameFlowScreen.Life));
            typeof(SceneUiSceneBuilder).GetMethod("FixedGameView",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,null);
            SessionState.SetBool(Key,true);EditorApplication.update+=Tick;EditorApplication.EnterPlaymode();
        }
        static void Capture(string path){var texture=ScreenCapture.CaptureScreenshotAsTexture();File.WriteAllBytes(path,texture.EncodeToPNG());UnityEngine.Object.Destroy(texture);}
        static void Check(bool value,string message){if(!value)throw new InvalidOperationException(message);}
        static void Tick()
        {
            if(!SessionState.GetBool(Key,false))return;
            try
            {
                EditorApplication.QueuePlayerLoopUpdate();
                if(phase==99 && !EditorApplication.isPlayingOrWillChangePlaymode){SessionState.SetBool(Key,false);Debug.Log("[UDT3] LIFE MENU AND SAVE SLOTS PASS | FourMenuButtonsInOrder | QuitCancelAndConfirm | CompactSavePanel | BackButtonClearance | WhitePopups90Percent | FiveIndependentSlots | OverwriteConfirmation | NativeSettingsSliders | MusicEffectsIndependent | SettingsPersisted | OutsideDismiss | ContinueSlotLoadsLife | ManualSlotsUnaffectedByAutosave");EditorApplication.Exit(0);return;}
                if(!EditorApplication.isPlaying)return;
                if(started==0)started=EditorApplication.timeSinceStartup;
                Check(EditorApplication.timeSinceStartup-started<100,"Life menu timeout");if(EditorApplication.timeSinceStartup<next)return;
                var flow=UnityEngine.Object.FindAnyObjectByType<FlowSceneController>();if(flow==null || !flow.IsReady || FlowScreenFade.Get().IsBusy)return;
                if(phase==0)
                {
                    menu=UnityEngine.Object.FindAnyObjectByType<LifeMenuView>();Check(menu!=null && menu.life.ActiveLife!=null,"Native life menu missing");
                    if(!menu.menuButton.interactable)return;Check(!menu.IsOpen,"Menu must start closed");var image=menu.menuButton.GetComponent<Image>();Check(image.color==new Color(1,1,1,.9f),"Menu must be white 90%");
                    expectedName=menu.life.ActiveLife.Player.PlayerName;
                    var controls=SceneUiRenderer.Find("Life").GetComponentsInChildren<SceneUiControl>(true);
                    var dates=controls.Where(x=>x.key.Contains("/PageBody/Panel/0")).ToArray();
                    var names=controls.Where(x=>x.key.Contains("/PageBody/Panel/1")).ToArray();
                    Check(dates.Length>0 && dates.Length==names.Length,"Date/name boxes missing");Check(!controls.Any(x=>x.key.Contains("/DrawPresentationLayout/Image/")),"Old presentation images recreated");foreach(var date in controls.Where(x=>x.gameObject.activeInHierarchy && x.key.EndsWith("/PageBody/Label/0"))){Check(date.label.fontSize==45,"Date must use 45 font");Check(date.label.preferredWidth<=date.label.rectTransform.rect.width+1,"Date text clipped: "+date.label.preferredWidth+" / "+date.label.rectTransform.rect.width);}
                    foreach(var n in names){Check(Mathf.Abs(n.generatedSize.x-((372f-16)/3)*.8f*1920/1120)<.1f,"Name width incorrect");Check(Mathf.Abs(n.generatedSize.y-54*1920f/1120)<.1f,"Header height incorrect");Check(Mathf.Abs(n.image.color.a-.9f)<.001f,"Header opacity incorrect");}
                    Capture("Tools/SceneUiObjects_20261008/life-header-readable.png");
                    var state=menu.life.ActiveLife.LifeRunState;string before=JsonUtility.ToJson(state);
                    for(int i=1;i<=5;i++){Check(menu.Save(i),"Slot save failed "+i);Check(FlowSaveSlots.Read(i,out var saved),"Slot read failed");Check(JsonUtility.ToJson(saved)==JsonUtility.ToJson(state),"Slot state mismatch");}
                    Check(before==JsonUtility.ToJson(state),"Saving changed game state");
                    Check(menu.slotPanel.feedback.rectTransform.rect.height==32,"Status height must be compact");
                    var panel=(RectTransform)menu.savePanel.transform;var back=menu.slotPanel.back.GetComponent<RectTransform>();
                    var panelBottom=panel.TransformPoint(panel.rect.min).y;var backTop=back.TransformPoint(back.rect.max).y;
                    Check(panelBottom>backTop,"Save panel overlaps back button");
                    foreach(var popup in new[]{menu.savePanel,menu.settingsPanel,menu.confirmationPanel})foreach(var background in popup.GetComponentsInChildren<Image>(true))if(background.color.r>.98f && background.color.g>.98f && background.color.b>.98f && background.color.a>0)Check(Mathf.Abs(background.color.a-.9f)<.001f,"White popup must stay 90%");
                    slotBytes=Enumerable.Range(1,5).Select(i=>File.ReadAllText(FlowSaveSlots.PathFor(i))).ToArray();
                    menu.menuButton.onClick.Invoke();phase=1;next=EditorApplication.timeSinceStartup+1.3;
                }
                else if(phase==1)
                {
                    if(!menu.overlayGroup.interactable)return;Check(menu.IsOpen && menu.menuPanel.activeSelf,"Gear must open menu");Check(menu.saveButton.GetComponent<Image>().sprite.border.x>0,"Rounded sprite border missing");Capture("Tools/SceneUiObjects_20261008/life-menu-open.png");menu.ShowSave();menu.slotPanel.feedback.text="슬롯 1에 저장했습니다.";phase=10;next=EditorApplication.timeSinceStartup+.3;return;
                }
                else if(phase==10)
                {
                    Capture("Tools/SceneUiObjects_20261008/save-popup-compact.png");menu.ShowMenu();
                    menu.saveButton.onClick.Invoke();menu.slotPanel.slots[0].onClick.Invoke();Check(menu.confirmationPanel.activeSelf,"Occupied save needs confirmation");menu.cancelOverwrite.onClick.Invoke();Check(menu.savePanel.activeSelf,"Cancel should return slots");
                    Check(File.ReadAllText(FlowSaveSlots.PathFor(1))==slotBytes[0],"Cancel overwrote save");menu.slotPanel.back.onClick.Invoke();menu.settingsButton.onClick.Invoke();
                    Check(menu.settingsPanel.activeSelf,"Settings popup missing");var session=FlowSession.Get();session.SetMusicVolume(1);session.SetEffectsVolume(1);menu.musicSlider.SetValueWithoutNotify(1);menu.effectsSlider.SetValueWithoutNotify(1);
                    tone=AudioClip.Create("Audit tone",44100*2,1,44100,false);var samples=new float[44100*2];for(int i=0;i<samples.Length;i++)samples[i]=Mathf.Sin(i*2*Mathf.PI*440/44100)*.1f;tone.SetData(samples,0);flow.bgm=tone;flow.bgmVolume=.6f;session.PlayMusic(tone,.6f);phase=2;next=EditorApplication.timeSinceStartup+1.3;
                }
                else if(phase==2)
                {
                    var session=FlowSession.Get();Check(Mathf.Abs(session.AudibleVolume-.6f)<.02f,"Music fixture not audible");menu.musicSlider.value=.25f;menu.effectsSlider.value=.75f;phase=3;next=EditorApplication.timeSinceStartup+.2;
                }
                else if(phase==3)
                {
                    var session=FlowSession.Get();Check(Mathf.Abs(session.AudibleVolume-.15f)<.02f,"Music slider did not update music");
                    var effect=(AudioSource)typeof(FlowSession).GetField("effectsSource",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(session);Check(Mathf.Abs(effect.volume-.75f)<.001f,"Effects slider did not update effects");session.PlayEffect(tone);Check(effect.isPlaying,"Effect source cannot play");
                    Check(PlayerPrefs.GetFloat("UDT3.MusicVolume")==.25f && PlayerPrefs.GetFloat("UDT3.EffectsVolume")==.75f,"Settings not persisted");Capture("Tools/SceneUiObjects_20261008/life-menu-settings.png");
                    menu.settingsBack.onClick.Invoke();Check(menu.menuPanel.activeSelf,"Settings back failed");menu.outsideButton.onClick.Invoke();phase=4;next=EditorApplication.timeSinceStartup+1.3;
                }
                else if(phase==4)
                {
                    if(menu.IsOpen)return;Check(!menu.IsOpen,"Outside click did not dismiss");Check(menu.life.ActiveLife.SaveLifeProgress("AUDIT_AUTOSAVE"),"Autosave failed");for(int i=1;i<=5;i++)Check(File.ReadAllText(FlowSaveSlots.PathFor(i))==slotBytes[i-1],"Autosave changed manual slot");
                    menu.menuButton.onClick.Invoke();phase=5;next=EditorApplication.timeSinceStartup+1.2;
                }
                else if(phase==5){menu.resumeButton.onClick.Invoke();phase=6;next=EditorApplication.timeSinceStartup+1.2;}
                else if(phase==6){if(menu.IsOpen)return;Check(!menu.IsOpen,"Continue failed to dismiss");flow.ShowTitle();phase=7;}
                else if(phase==7)
                {
                    if(flow.screen!=GameFlowScreen.Title)return;var title=flow.GetComponentInChildren<TitleScreenView>(true);if(title.IsMenuTransitioning)return;
                    title.ShowContinueScreen();phase=8;next=EditorApplication.timeSinceStartup+2.3;
                }
                else if(phase==8)
                {
                    var title=flow.GetComponentInChildren<TitleScreenView>(true);Check(title.continuePanel.activeSelf,"Continue slot screen missing");Check(title.slotPanel.slots.Length==6 && title.slotPanel.slots.All(x=>x.interactable),"Six stored choices missing");
                    Capture("Tools/SceneUiObjects_20261008/continue-slots.png");title.slotPanel.slots[3].onClick.Invoke();phase=9;
                }
                else if(phase==9)
                {
                    if(flow.screen!=GameFlowScreen.Life)return;var life=flow.GetComponentInChildren<LifeSceneView>(true).ActiveLife;Check(life!=null && !life.IsSaveBlocked && life.Player.PlayerName==expectedName,"Selected slot did not restore life");
                    for(int i=1;i<=5;i++)Check(File.ReadAllText(FlowSaveSlots.PathFor(i))==slotBytes[i-1],"Loading mutated manual slot");Capture("Tools/SceneUiObjects_20261008/life-menu-header.png");menu=UnityEngine.Object.FindAnyObjectByType<LifeMenuView>();menu.Open();phase=12;next=EditorApplication.timeSinceStartup+1.3;
                }
                else if(phase==12)
                {
                    if(!menu.overlayGroup.interactable)return;
                    var buttons=new[]{menu.resumeButton,menu.saveButton,menu.settingsButton,menu.quitButton};
                    Check(buttons.All(x=>x!=null),"Four menu buttons missing");for(int i=1;i<buttons.Length;i++)Check(buttons[i-1].GetComponent<RectTransform>().anchoredPosition.y>buttons[i].GetComponent<RectTransform>().anchoredPosition.y,"Menu order incorrect");
                    Capture("Tools/SceneUiObjects_20261008/menu-four-buttons.png");menu.quitButton.onClick.Invoke();Check(menu.confirmationPanel.activeSelf && menu.confirmationText.text=="타이틀로 이동할까요?","Quit confirmation missing");
                    menu.cancelOverwrite.onClick.Invoke();Check(menu.menuPanel.activeSelf && flow.screen==GameFlowScreen.Life,"Quit cancel must keep life");menu.ShowSave();menu.slotPanel.slots[0].onClick.Invoke();Check(menu.overwriteButton.GetComponentInChildren<Text>().text=="덮어쓰기","Quit label leaked into overwrite");menu.cancelOverwrite.onClick.Invoke();Check(menu.savePanel.activeSelf,"Overwrite cancel routing changed after quit");menu.ShowMenu();menu.quitButton.onClick.Invoke();phase=14;next=EditorApplication.timeSinceStartup+.3;
                }
                else if(phase==14){Capture("Tools/SceneUiObjects_20261008/menu-quit-confirm.png");menu.overwriteButton.onClick.Invoke();phase=13;}
                else if(phase==13){if(flow.screen!=GameFlowScreen.Title)return;for(int i=1;i<=5;i++)Check(File.ReadAllText(FlowSaveSlots.PathFor(i))==slotBytes[i-1],"Quit changed manual saves");phase=99;EditorApplication.ExitPlaymode();}
            }
            catch(Exception e){SessionState.SetBool(Key,false);Debug.LogException(e);EditorApplication.Exit(1);}
        }
    }
}
#endif





