#if UNITY_EDITOR
using System;
using System.Collections.Generic;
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
    /// <summary>Actual imported title audio and uGUI, restricted to the disposable audit identity.</summary>
    [InitializeOnLoad]
    public static class MusicRoomPolishPlayAudit
    {
        const string Key="UDT3.MusicRoomPolishPlayAudit.";
        const string Review="D:/unity/project/UDT3/Review/music_room_polish_20261029";
        const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
        static TitleScreenView title;
        static MusicRoomView room;
        static MusicRoomPlayback player;
        static MusicRoomCatalog catalog;
        static MusicRoomCatalog.Track track;
        static FlowSession session;
        static AudioSource game,roomAudio;
        static float gameGain,pausedGamePosition,pausedRoomPosition;
        static double next;
        static int checks;
        static Receipt receipt;
        static readonly List<string> errors=new List<string>();
        [Serializable] sealed class GainSample {public string phase;public float elapsed,gain,position;public bool playing;}
        [Serializable] sealed class SliderSample {public string slider;public float value,barY,thumbY,thumbHeight,expectedHeight;public bool withinPanel;}
        [Serializable] sealed class Receipt
        {
            public string status="RUNNING",failure,stage,startedUtc,finishedUtc;
            public int assertions;
            public bool actualPlay=true,actualImportedTitleAudio=true,syntheticAudioUsed=false,isolatedPlayerPrefs=true,defaultSaveUnchanged;
            public bool entryFadeOut,roomFadeIn,roomFadeOut,titleFadeIn,stopResetsPosition,stopCancelsFade,stopPreventsRepeat,pausePreservesPosition,emptyCloseReopen,rapidCloseDuringEntry,guardedDoubleClose;
            public bool webPendingNetworkLoadExercised=false;
            public string limit="Native audit has no asynchronous Web media request; pending-network cancellation is not claimed. Source gains are sampled; physical speaker output is not measured.";
            public List<GainSample> gains=new List<GainSample>();
            public List<SliderSample> sliders=new List<SliderSample>();
            public string[] musicUiErrors;
        }
        static MusicRoomPolishPlayAudit(){if(SessionState.GetBool(Key+"Active",false))EditorApplication.update+=Tick;}
        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated();
            Require(Path.GetFullPath(Path.Combine(Application.dataPath,"..")).Replace('\\','/').TrimEnd('/')=="D:/Temp/UDT3TrustQuestAudit_20261020","Only the owned isolated audit checkout may run this test.");
            Require(SystemInfo.graphicsDeviceType!=UnityEngine.Rendering.GraphicsDeviceType.Null,"Real graphics are required for layout verification.");
            Directory.CreateDirectory(Review);
            var data=MusicRoomCatalog.Load();Require(data!=null && data.tracks.Length==33,"Expected unchanged soundtrack catalogue.");
            foreach(var item in data.tracks)PlayerPrefs.DeleteKey("UDT3.MusicRoom.Heard.v1."+item.id);
            PlayerPrefs.SetFloat("UDT3.MusicVolume",1);PlayerPrefs.Save();
            SessionState.SetString(Key+"Save",RoutineDialogueAudit.Fingerprint(FlowSceneController.SavePath));
            SessionState.SetString(Key+"StartedUtc",DateTime.UtcNow.ToString("o"));
            SessionState.SetBool(Key+"Active",true);SessionState.SetInt(Key+"Stage",0);SessionState.SetFloat(Key+"Start",(float)EditorApplication.timeSinceStartup);
            EditorSettings.enterPlayModeOptionsEnabled=false;
            EditorSceneManager.OpenScene(FlowSceneController.ScenePath(GameFlowScreen.Title),OpenSceneMode.Single);
            EditorSceneManager.playModeStartScene=AssetDatabase.LoadAssetAtPath<SceneAsset>(FlowSceneController.ScenePath(GameFlowScreen.Title));
            var view=EditorWindow.GetWindow(typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView"));view.position=new Rect(40,40,1280,780);view.Show();view.Focus();
            EditorApplication.update-=Tick;EditorApplication.update+=Tick;EditorApplication.EnterPlaymode();
        }
        static void Require(bool ok,string message){checks++;if(!ok)throw new InvalidOperationException(message);}
        static void Tick()
        {
            if(!SessionState.GetBool(Key+"Active",false))return;
            try
            {
                EditorApplication.QueuePlayerLoopUpdate();
                int stage=SessionState.GetInt(Key+"Stage",0);
                if(stage==99 && !EditorApplication.isPlayingOrWillChangePlaymode){SessionState.SetBool(Key+"Active",false);EditorApplication.Exit(0);return;}
                if(EditorApplication.timeSinceStartup-SessionState.GetFloat(Key+"Start",0)>180)throw new TimeoutException("Polish audit timed out at stage "+stage);
                if(!EditorApplication.isPlaying || EditorApplication.timeSinceStartup<next)return;
                if(receipt==null)receipt=new Receipt{startedUtc=SessionState.GetString(Key+"StartedUtc","")};
                receipt.stage=stage.ToString();
                var flow=UnityEngine.Object.FindAnyObjectByType<FlowSceneController>();
                if(flow==null || !flow.IsReady || flow.screen!=GameFlowScreen.Title || FlowScreenFade.Get().IsBusy)return;
                title=flow.GetComponentInChildren<TitleScreenView>(true);if(title==null || stage==0 && title.IsMenuTransitioning)return;
                if(stage==0)
                {
                    session=FlowSession.Get();catalog=MusicRoomCatalog.Load();
                    var first=(AudioSource)typeof(FlowSession).GetField("first",Private).GetValue(session);
                    var second=(AudioSource)typeof(FlowSession).GetField("second",Private).GetValue(session);
                    game=first.clip==session.CurrentClip?first:second;
                    track=catalog.tracks.Single(t=>t.clip==session.CurrentClip);
                    if(!track.IsUnlocked || !game.isPlaying || game.volume<.55f)return;
                    Require(catalog.tracks.Count(t=>t.IsUnlocked)==1,"Preloading unlocked unheard songs.");
                    gameGain=game.volume;Application.logMessageReceived+=Observe;
                    MusicButton().onClick.Invoke();room=title.MusicRoom;player=room.Playback;roomAudio=(AudioSource)typeof(MusicRoomPlayback).GetField("source",Private).GetValue(player);
                    Require(room.IsOpen && session.IsMusicRoomEntryFading,"Opening did not start the entry fade.");
                    Require(game.isPlaying && game.volume>.1f,"Entry paused or cut gameplay audio immediately.");
                    Sample("entry-start",game);Advance(1,.2);
                }
                else if(stage==1)
                {
                    Sample("entry-mid",game);
                    Require(game.isPlaying && game.volume>.005f && game.volume<gameGain*.95f,"Gameplay audio did not pass through an audible intermediate entry gain.");
                    Advance(2,.55);
                }
                else if(stage==2)
                {
                    Sample("entry-end",game);
                    Require(!game.isPlaying && game.volume<.001f && !session.IsMusicRoomEntryFading,"Gameplay audio did not reach silence before pausing.");
                    receipt.entryFadeOut=true;pausedGamePosition=game.time;
                    VerifySliders();
                    Click("바로 재생 · "+track.id);
                    Require(player.IsPlaying && roomAudio.volume<.01f,"A selected song did not start at zero gain.");
                    Sample("room-start",roomAudio);Advance(3,.2);
                }
                else if(stage==3)
                {
                    Sample("room-mid",roomAudio);
                    Require(player.IsPlaying && roomAudio.volume>.005f && roomAudio.volume<.57f,"Room playback did not fade through an intermediate gain.");Advance(4,.55);
                }
                else if(stage==4)
                {
                    Sample("room-full",roomAudio);Require(player.IsPlaying && Mathf.Abs(roomAudio.volume-.6f)<.02f,"Room fade-in did not reach the configured music volume.");
                    receipt.roomFadeIn=true;
                    Click("반복 모드");Click("반복 모드");Require(player.Repeat==MusicRoomPlayback.RepeatMode.One,"Repeat-one button setup failed.");
                    player.Seek(5);Click("재생 정지");
                    Require(!player.IsPlaying && !player.IsPaused && !player.IsLoading && player.PositionSeconds<.02f && roomAudio.volume<.001f,"Stop did not stop and reset the song.");
                    receipt.stopResetsPosition=true;Advance(5,.3);
                }
                else if(stage==5)
                {
                    Require(!player.IsPlaying && player.PositionSeconds<.02f,"Stop caused a repeat-one auto restart.");receipt.stopPreventsRepeat=true;
                    ScreenCapture.CaptureScreenshot(Path.Combine(Review,"music-room-polish-stopped.png"));
                    Advance(51,.2);
                }
                else if(stage==51)
                {
                    Require(File.Exists(Path.Combine(Review,"music-room-polish-stopped.png")),"Stopped layout screenshot was not written.");
                    Click("재생 · 일시정지");Require(player.IsPlaying && !player.IsPaused,"Play after Stop did not restart the selected song.");Advance(6,.2);
                }
                else if(stage==6)
                {
                    Require(player.IsPlaying && roomAudio.volume>.005f && roomAudio.volume<.57f,"Restart did not use the fade-in envelope.");
                    player.Seek(5);Click("재생 · 일시정지");pausedRoomPosition=player.PositionSeconds;
                    Require(player.IsPaused && !player.IsPlaying && pausedRoomPosition>4.8f,"Pause reset playback instead of keeping its position.");Advance(7,.2);
                }
                else if(stage==7)
                {
                    Require(player.IsPaused && Mathf.Abs(player.PositionSeconds-pausedRoomPosition)<.06f,"Paused position advanced.");receipt.pausePreservesPosition=true;
                    Click("재생 · 일시정지");Advance(8,.75);
                }
                else if(stage==8)
                {
                    Require(player.IsPlaying && Mathf.Abs(roomAudio.volume-.6f)<.02f,"Resume did not restore playback volume.");
                    var seek=room.GetComponentsInChildren<Slider>(true).Single(s=>s.name=="음악 진행");seek.value=.5f;
                    Require(Mathf.Abs(player.PositionSeconds-player.DurationSeconds*.5f)<.1f,"The real progress slider did not seek the song.");
                    ScreenCapture.CaptureScreenshot(Path.Combine(Review,"music-room-polish-playing.png"));
                    Advance(9,.25);
                }
                else if(stage==9)
                {
                    Require(File.Exists(Path.Combine(Review,"music-room-polish-playing.png")),"Playing layout screenshot was not written.");
                    Click("뮤직룸 뒤로가기");Require(room.IsClosing && room.IsOpen && player.IsClosing,"Back did not begin an asynchronous audio exit.");
                    Require(!MusicButton().IsInteractable(),"Title input resumed before audio exit completed.");
                    Sample("exit-start",roomAudio);Advance(10,.2);
                }
                else if(stage==10)
                {
                    Sample("exit-mid",roomAudio);
                    Require(room.IsOpen && room.IsClosing && player.IsPlaying && roomAudio.volume>.005f && roomAudio.volume<.57f,"Room audio did not fade through an audible exit gain.");
                    Require(!game.isPlaying,"Gameplay audio resumed before room fade-out finished.");Advance(11,.02);
                }
                else if(stage==11)
                {
                    if(room.IsOpen)return;
                    Sample("title-resume-start",game);
                    Require(!player.IsPlaying && !player.IsClosing && game.isPlaying,"Closing did not stop room audio and resume gameplay music.");
                    Require(game.volume<gameGain*.5f,"Title audio resumed at full gain without a fade-in.");
                    Require(Mathf.Abs(game.time-pausedGamePosition)<.25f,"Title music did not resume its paused position.");
                    receipt.roomFadeOut=true;Advance(12,.2);
                }
                else if(stage==12)
                {
                    Sample("title-resume-mid",game);Require(game.isPlaying && game.volume>.005f && game.volume<gameGain*.98f,"Resumed title audio did not pass through an intermediate gain.");Advance(13,.55);
                }
                else if(stage==13)
                {
                    Sample("title-resume-full",game);Require(game.isPlaying && Mathf.Abs(game.volume-gameGain)<.02f && MusicButton().IsInteractable(),"Title fade-in or menu restore did not finish.");receipt.titleFadeIn=true;
                    MusicButton().onClick.Invoke();Click("재생 · 일시정지");Click("재생 정지");
                    Require(!player.IsPlaying && player.PositionSeconds<.02f,"Immediate Stop during start fade failed.");Advance(14,.8);
                }
                else if(stage==14)
                {
                    Require(!player.IsPlaying && !player.IsLoading && roomAudio.volume<.001f,"A stopped gain/loading request restarted later.");receipt.stopCancelsFade=true;
                    Click("뮤직룸 뒤로가기");Advance(15,.8);
                }
                else if(stage==15)
                {
                    Require(!room.IsOpen && MusicButton().IsInteractable() && game.isPlaying,"Empty room close did not complete.");
                    MusicButton().onClick.Invoke();Click("뮤직룸 뒤로가기");
                    title.BackFromMusicRoom();title.ShowMusicRoom();Advance(16,.8);
                }
                else if(stage==16)
                {
                    Require(!room.IsOpen && MusicButton().IsInteractable() && game.isPlaying,"Empty close/reopen/close left the title or return guard stuck.");
                    Require(UnityEngine.Object.FindObjectsByType<MusicRoomView>(FindObjectsInactive.Include).Length==1,"Rapid close/reopen created duplicate room objects.");
                    receipt.emptyCloseReopen=receipt.guardedDoubleClose=receipt.rapidCloseDuringEntry=true;
                    MusicButton().onClick.Invoke();Advance(17,.8);
                }
                else if(stage==17)
                {
                    Click("재생 · 일시정지");Advance(18,.2);
                }
                else if(stage==18)
                {
                    player.Volume=0;Require(roomAudio.volume<.001f,"Music mute did not silence the active gain ramp.");player.Volume=1;Click("재생 정지");Advance(19,.3);
                }
                else if(stage==19)
                {
                    Require(!player.IsPlaying && roomAudio.volume<.001f,"Unmuting resurrected a stopped song.");
                    Click("뮤직룸 뒤로가기");Advance(20,.8);
                }
                else if(stage==20)
                {
                    Require(!room.IsOpen && game.isPlaying && Mathf.Abs(game.volume-gameGain)<.02f,"Final close left gameplay music paused or at the wrong volume.");
                    MusicButton().onClick.Invoke();Advance(21,.8);
                }
                else if(stage==21)
                {
                    Click("재생 · 일시정지");Advance(22,.2);
                }
                else if(stage==22)
                {
                    Click("재생 · 일시정지");Require(player.IsPaused,"Paused-close setup did not pause the song.");
                    Click("뮤직룸 뒤로가기");Advance(23,.8);
                }
                else if(stage==23)
                {
                    Require(!room.IsOpen && MusicButton().IsInteractable() && game.isPlaying,"Paused close left the return guard stuck.");
                    MusicButton().onClick.Invoke();Click("뮤직룸 뒤로가기");Advance(24,.8);
                }
                else if(stage==24)
                {
                    Require(!room.IsOpen && MusicButton().IsInteractable() && game.isPlaying,"Reopening after paused close could not close again.");
                    Require(catalog.tracks.Count(t=>t.IsUnlocked)==1,"Room previews unlocked unheard songs.");
                    receipt.defaultSaveUnchanged=RoutineDialogueAudit.Fingerprint(FlowSceneController.SavePath)==SessionState.GetString(Key+"Save","");
                    Require(receipt.defaultSaveUnchanged,"Music polish altered the gameplay save.");Require(errors.Count==0,"Music UI runtime errors: "+string.Join(" | ",errors));
                    Require(File.Exists(Path.Combine(Review,"music-room-polish-stopped.png")),"Stopped screenshot was not written.");
                    receipt.status="PASS";Write();Application.logMessageReceived-=Observe;SessionState.SetInt(Key+"Stage",99);EditorApplication.ExitPlaymode();
                }
            }
            catch(Exception error)
            {
                if(receipt==null)receipt=new Receipt();receipt.status="FAIL";receipt.failure=error.ToString();Write();Application.logMessageReceived-=Observe;
                SessionState.SetBool(Key+"Active",false);Debug.LogException(error);EditorApplication.Exit(1);
            }
        }
        static void VerifySliders()
        {
            var panel=room.GetComponentsInChildren<RectTransform>(true).Single(r=>r.name=="뮤직룸 · 플레이어");
            var panelCorners=new Vector3[4];panel.GetWorldCorners(panelCorners);
            foreach(var slider in room.GetComponentsInChildren<Slider>(true))
            {
                float restore=slider.value;var bar=slider.transform.Find("게이지 배경").GetComponent<RectTransform>();
                foreach(float value in new[]{0f,.5f,1f})
                {
                    slider.SetValueWithoutNotify(value);Canvas.ForceUpdateCanvases();
                    var center=slider.handleRect.TransformPoint(slider.handleRect.rect.center);var barCenter=bar.TransformPoint(bar.rect.center);
                    var thumbCorners=new Vector3[4];slider.handleRect.GetWorldCorners(thumbCorners);
                    bool within=thumbCorners.All(p=>p.x>=panelCorners[0].x-.5f&&p.x<=panelCorners[2].x+.5f&&p.y>=panelCorners[0].y-.5f&&p.y<=panelCorners[2].y+.5f);
                    var sample=new SliderSample{slider=slider.name,value=value,barY=barCenter.y,thumbY=center.y,thumbHeight=slider.handleRect.rect.height,expectedHeight=bar.rect.height+10,withinPanel=within};receipt.sliders.Add(sample);
                    Require(Mathf.Abs(sample.barY-sample.thumbY)<.5f,slider.name+" thumb is vertically offset at "+value);
                    Require(Mathf.Abs(sample.thumbHeight-sample.expectedHeight)<.1f,slider.name+" thumb was stretched by its parent at "+value);
                    Require(within,slider.name+" thumb overflowed its player panel at "+value);
                }
                slider.SetValueWithoutNotify(restore);
            }
            Require(receipt.sliders.Count==6,"Expected both sliders at zero, midpoint and endpoint.");
        }
        static Button MusicButton()=>title.titlePanel.GetComponentsInChildren<Button>(true).Single(b=>b.name=="Music");
        static Button Button(string name)=>room.GetComponentsInChildren<Button>(true).Single(b=>b.name==name);
        static void Click(string name){var b=Button(name);Require(b.IsInteractable(),"Button is not interactable: "+name);b.onClick.Invoke();}
        static void Sample(string phase,AudioSource source){receipt.gains.Add(new GainSample{phase=phase,elapsed=Time.unscaledTime,gain=source.volume,position=source.time,playing=source.isPlaying});}
        static void Advance(int stage,double seconds){SessionState.SetInt(Key+"Stage",stage);next=EditorApplication.timeSinceStartup+seconds;}
        static void Observe(string condition,string stack,LogType type){if((type==LogType.Error||type==LogType.Exception)&&(condition.Contains("MusicRoom")||stack.Contains("MusicRoom"))&&!errors.Contains(condition))errors.Add(condition);}
        static void Write(){receipt.assertions=checks;receipt.musicUiErrors=errors.ToArray();receipt.finishedUtc=DateTime.UtcNow.ToString("o");File.WriteAllText(Path.Combine(Review,"music-room-polish-play-audit.json"),JsonUtility.ToJson(receipt,true));}
    }
}
#endif
