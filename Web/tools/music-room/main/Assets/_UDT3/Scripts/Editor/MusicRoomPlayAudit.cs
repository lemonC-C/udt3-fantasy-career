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
    /// <summary>Real title/room UI in a disposable player identity. Short fixture clips exercise song endings.</summary>
    [InitializeOnLoad]
    public static class MusicRoomPlayAudit
    {
        const string Key="UDT3.MusicRoomPlayAudit.";
        const string Review="D:/unity/project/UDT3/Review/music_room_20261029";
        const string HeardPrefix="UDT3.MusicRoom.Heard.v1.";
        const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
        static FlowSession session;
        static TitleScreenView title;
        static MusicRoomView room;
        static MusicRoomPlayback player;
        static MusicRoomCatalog catalog;
        static MusicRoomCatalog.Track titleTrack,secondTrack,lockedTrack;
        static AudioSource gameFirst,gameSecond,fixtureSource;
        static readonly List<AudioClip> fixtures=new List<AudioClip>();
        static readonly Dictionary<MusicRoomCatalog.Track,AudioClip> originalClips=new Dictionary<MusicRoomCatalog.Track,AudioClip>();
        static readonly List<string> uiErrors=new List<string>();
        static float gamePosition;
        static double next;
        static int checks;
        static bool finished;
        [Serializable] sealed class Receipt
        {
            public string status,failure,stage,startedUtc,finishedUtc;
            public int assertions,catalogueTracks,heardTracks;
            public bool actualPlay=true,actualTitleAudible,fixtureAudioForCompletion=true,isolatedPlayerPrefs=true,defaultSaveUnchanged,mainProjectUnmodified=true;
            public string[] screenshots={"music-room-locked.png","music-room-two-heard.png"};
            public string fixtureScope="Two 0.8-second generated AudioClips use catalogue clip names only in the isolated audit; gameplay title uses its real imported song.";
            public string[] musicUiErrors;
        }
        static Receipt receipt;
        static MusicRoomPlayAudit(){if(SessionState.GetBool(Key+"Active",false))EditorApplication.update+=Tick;}
        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated();
            Require(Path.GetFullPath(Path.Combine(Application.dataPath,"..")).Replace('\\','/').TrimEnd('/')=="D:/Temp/UDT3TrustQuestAudit_20261020","Only the isolated audit checkout may run this test.");
            Require(SystemInfo.graphicsDeviceType!=UnityEngine.Rendering.GraphicsDeviceType.Null,"A real graphics device is required for UI screenshots.");
            Directory.CreateDirectory(Review);
            var data=MusicRoomCatalog.Load();Require(data!=null && data.tracks.Length>2,"Catalogue fixture is missing.");
            // Delete only this feature's known keys under the isolated company/product identity.
            foreach(var track in data.tracks)PlayerPrefs.DeleteKey(HeardPrefix+track.id);
            PlayerPrefs.SetFloat("UDT3.MusicVolume",1);PlayerPrefs.Save();
            SessionState.SetString(Key+"SaveFingerprint",RoutineDialogueAudit.Fingerprint(FlowSceneController.SavePath));
            SessionState.SetString(Key+"StartedUtc",DateTime.UtcNow.ToString("o"));
            SessionState.SetBool(Key+"Active",true);SessionState.SetInt(Key+"Stage",0);SessionState.SetFloat(Key+"Start",(float)EditorApplication.timeSinceStartup);
            EditorSettings.enterPlayModeOptionsEnabled=false;
            EditorSceneManager.OpenScene(FlowSceneController.ScenePath(GameFlowScreen.Title),OpenSceneMode.Single);
            EditorSceneManager.playModeStartScene=AssetDatabase.LoadAssetAtPath<SceneAsset>(FlowSceneController.ScenePath(GameFlowScreen.Title));
            var view=EditorWindow.GetWindow(typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView"));view.position=new Rect(40,40,1280,780);view.Show();view.Focus();
            EditorApplication.update-=Tick;EditorApplication.update+=Tick;EditorApplication.EnterPlaymode();
        }
        static void Require(bool condition,string message){checks++;if(!condition)throw new InvalidOperationException(message);}
        static void Tick()
        {
            if(!SessionState.GetBool(Key+"Active",false))return;
            try
            {
                EditorApplication.QueuePlayerLoopUpdate();
                int stage=SessionState.GetInt(Key+"Stage",0);
                if(stage==99 && !EditorApplication.isPlayingOrWillChangePlaymode){Complete();return;}
                if(EditorApplication.timeSinceStartup-SessionState.GetFloat(Key+"Start",0)>=180)throw new TimeoutException("Music audit timed out at stage "+stage);
                if(!EditorApplication.isPlaying || EditorApplication.timeSinceStartup<next)return;
                if(receipt==null)receipt=new Receipt{startedUtc=SessionState.GetString(Key+"StartedUtc","")};
                receipt.stage=stage.ToString();
                var flow=UnityEngine.Object.FindAnyObjectByType<FlowSceneController>();
                if(flow==null || !flow.IsReady || flow.screen!=GameFlowScreen.Title || FlowScreenFade.Get().IsBusy)return;
                title=flow.GetComponentInChildren<TitleScreenView>(true);if(title==null || title.IsMenuTransitioning)return;
                if(stage==0)
                {
                    catalog=MusicRoomCatalog.Load();session=FlowSession.Get();
                    gameFirst=(AudioSource)typeof(FlowSession).GetField("first",Private).GetValue(session);
                    gameSecond=(AudioSource)typeof(FlowSession).GetField("second",Private).GetValue(session);
                    titleTrack=catalog.tracks.First(t=>t.clip==session.CurrentClip);
                    if(!titleTrack.IsUnlocked || !gameFirst.isPlaying && !gameSecond.isPlaying)return;
                    receipt.actualTitleAudible=true;receipt.catalogueTracks=catalog.tracks.Length;
                    Require(catalog.tracks.Count(t=>t.IsUnlocked)==1,"Preloading the native catalogue unlocked unplayed music.");
                    secondTrack=catalog.tracks.First(t=>!t.IsUnlocked && t.clip!=null);
                    lockedTrack=catalog.tracks.First(t=>!t.IsUnlocked && t.id!=secondTrack.id && t.clip!=null);
                    var button=title.titlePanel.GetComponentsInChildren<Button>(true).Single(b=>b.name=="Music");
                    Require(button.interactable && button.GetComponentInChildren<Text>(true).text=="뮤직룸","Title Music button was not renamed or enabled.");
                    Application.logMessageReceived+=ObserveUiErrors;
                    gamePosition=ActiveGameSource().time;button.onClick.Invoke();room=title.MusicRoom;player=room.Playback;
                    foreach(var icon in room.GetComponentsInChildren<MusicRoomIcon>(true))
                        Require(icon.GetComponent<CanvasRenderer>()!=null,"Custom music icon has no CanvasRenderer.");
                    Require(room.GetComponentInChildren<MusicRoomRecordGraphic>(true).GetComponent<CanvasRenderer>()!=null,"Record graphic has no CanvasRenderer.");
                    Require(title.IsMusicRoomOpen && room.IsOpen,"Actual title Music button failed to open the room.");
                    Require(!gameFirst.isPlaying && !gameSecond.isPlaying,"Gameplay music did not pause while the room opened.");
                    // First construction can take time while the real title keeps playing.
                    // Compare against its actual paused position, not the pre-construction click time.
                    gamePosition=ActiveGameSource().time;
                    Require(!Button("바로 재생 · "+lockedTrack.id).interactable && !Button("곡 선택 · "+lockedTrack.id).interactable,"Unheard row was clickable.");
                    Require(Button("바로 재생 · "+titleTrack.id).interactable,"Heard title row stayed locked.");
                    Advance(1,.4);
                }
                else if(stage==1)
                {
                    ScreenCapture.CaptureScreenshot(Path.Combine(Review,"music-room-locked.png"));
                    TestRecordGuards();Advance(2,.25);
                }
                else if(stage==2)
                {
                    Require(File.Exists(Path.Combine(Review,"music-room-locked.png")),"Locked library screenshot was not written.");
                    fixtureSource.mute=false;AudioListener.pause=false;fixtureSource.volume=1;fixtureSource.Play();MusicRoomCatalog.RecordAudible(fixtureSource);
                    Require(secondTrack.IsUnlocked && !lockedTrack.IsUnlocked,"Audible fixture did not record only its song.");
                    fixtureSource.Stop();FixtureClip(titleTrack);FixtureClip(secondTrack);
                    Require(Button("바로 재생 · "+secondTrack.id).interactable,"Live listening update did not enable its row.");
                    Click("열린 곡 모두 선택");Require(room.SelectedCount==2 && player.SelectionCount==2,"Select all included locked songs.");
                    player.SetSelection(new[]{titleTrack.id,secondTrack.id,lockedTrack.id});Require(player.SelectionCount==2,"Playback selection accepted a locked song.");
                    Click("선택 해제");Require(room.SelectedCount==0 && player.SelectionCount==0,"Clear selection failed.");
                    Click("곡 선택 · "+titleTrack.id);Click("곡 선택 · "+secondTrack.id);
                    Require(room.SelectedCount==2 && player.SelectionCount==2,"Actual row check buttons failed.");
                    ScreenCapture.CaptureScreenshot(Path.Combine(Review,"music-room-two-heard.png"));
                    Click("바로 재생 · "+secondTrack.id);Advance(3,.12);
                }
                else if(stage==3)
                {
                    Require(player.CurrentTrack==secondTrack && player.IsPlaying,"Direct row click did not play one song.");
                    Require(player.Mode==MusicRoomPlayback.PlayMode.Single,"Direct row click did not select single-song mode.");
                    Click("재생 · 일시정지");Require(player.IsPaused && !player.IsPlaying,"Pause button failed.");
                    float before=player.PositionSeconds;Advance(4,.12);SessionState.SetFloat(Key+"PausedPosition",before);
                }
                else if(stage==4)
                {
                    Require(Mathf.Abs(player.PositionSeconds-SessionState.GetFloat(Key+"PausedPosition",0))<.03f,"Paused song continued advancing.");
                    Click("재생 · 일시정지");Require(player.IsPlaying && !player.IsPaused,"Resume button failed.");
                    player.Seek(.25f);Require(Mathf.Abs(player.PositionSeconds-.25f)<.08f,"Seek failed.");
                    Click("이전 곡");Require(player.CurrentTrack==titleTrack,"Previous button did not move through unlocked songs.");
                    Click("다음 곡");Require(player.CurrentTrack==secondTrack,"Next button did not move through unlocked songs.");
                    var volume=room.GetComponentsInChildren<Slider>(true).Single(s=>s.name=="뮤직룸 음량");volume.value=.4f;
                    Require(Mathf.Abs(player.Volume-.4f)<.01f,"Volume slider did not persist its value.");volume.value=1;
                    SetRepeat(MusicRoomPlayback.RepeatMode.One);player.Seek(player.DurationSeconds-.1f);Advance(5,.35);
                }
                else if(stage==5)
                {
                    Require(player.IsPlaying && player.CurrentTrack==secondTrack && player.PositionSeconds<.6f,"Repeat-one did not restart on a natural ending.");
                    SetRepeat(MusicRoomPlayback.RepeatMode.Off);player.Seek(player.DurationSeconds-.1f);Advance(6,.35);
                }
                else if(stage==6)
                {
                    Require(!player.IsPlaying && !player.IsPaused && player.Status=="재생을 마쳤습니다.","Single song with repeat off did not finish.");
                    Click("선택 목록 재생");Require(player.Mode==MusicRoomPlayback.PlayMode.Selection,"Playlist mode button failed.");
                    player.Play(titleTrack.id);Advance(7,.08);
                }
                else if(stage==7)
                {
                    Require(player.IsPlaying,"Playlist did not start.");
                    Click("선택 해제");
                    Require(player.SelectionCount==0 && !player.IsPlaying && !player.IsLoading,"Clearing the playing playlist left audio running behind a disabled control.");
                    Click("곡 선택 · "+titleTrack.id);Click("곡 선택 · "+secondTrack.id);
                    player.Play(titleTrack.id);player.Seek(player.DurationSeconds-.1f);Advance(8,.35);
                }
                else if(stage==8)
                {
                    Require(player.CurrentTrack==secondTrack && player.IsPlaying,"Selected playlist did not advance after natural completion.");
                    player.Seek(player.DurationSeconds-.1f);Advance(9,.35);
                }
                else if(stage==9)
                {
                    Require(player.CurrentTrack==secondTrack && !player.IsPlaying,"Repeat-off playlist did not stop after its last song.");
                    SetRepeat(MusicRoomPlayback.RepeatMode.All);player.Play(secondTrack.id);Advance(10,.08);
                }
                else if(stage==10){player.Seek(player.DurationSeconds-.1f);Advance(11,.35);}
                else if(stage==11)
                {
                    Require(player.CurrentTrack==titleTrack && player.IsPlaying,"Repeat-all did not wrap the selected playlist.");
                    player.Stop();var roomSource=(AudioSource)typeof(MusicRoomPlayback).GetField("source",Private).GetValue(player);
                    roomSource.clip=FixtureClip(lockedTrack);roomSource.volume=1;roomSource.Play();Advance(12,.12);
                }
                else if(stage==12)
                {
                    Require(!lockedTrack.IsUnlocked,"Room playback incorrectly recorded new listening history.");
                    Require(catalog.tracks.Count(t=>t.IsUnlocked)==2,"Room operations unlocked an unplayed song.");
                    player.Stop();Click("뮤직룸 뒤로가기");
                    Require(!title.IsMusicRoomOpen && !room.IsOpen,"Actual back button did not return to title.");
                    Require(ActiveGameSource().isPlaying,"Gameplay title song did not resume after closing the room.");
                    Require(Mathf.Abs(ActiveGameSource().time-gamePosition)<.2f,"Closing the room restarted or advanced paused gameplay music.");
                    RestoreFixtures();Advance(13,.3);
                }
                else if(stage==13)
                {
                    Require(File.Exists(Path.Combine(Review,"music-room-two-heard.png")),"Two-heard library screenshot was not written.");
                    receipt.heardTracks=catalog.tracks.Count(t=>t.IsUnlocked);
                    receipt.defaultSaveUnchanged=RoutineDialogueAudit.Fingerprint(FlowSceneController.SavePath)==SessionState.GetString(Key+"SaveFingerprint","");
                    Require(receipt.defaultSaveUnchanged,"Music room modified the life save.");
                    Require(uiErrors.Count==0,"Music-room runtime errors: "+string.Join(" | ",uiErrors));
                    receipt.assertions=checks;receipt.status="PASS";WriteReceipt();SessionState.SetInt(Key+"Stage",99);EditorApplication.ExitPlaymode();
                }
            }
            catch(Exception error)
            {
                if(receipt==null)receipt=new Receipt();receipt.status="FAIL";receipt.failure=error.ToString();receipt.assertions=checks;
                RestoreFixtures();WriteReceipt();SessionState.SetBool(Key+"Active",false);Debug.LogException(error);EditorApplication.Exit(1);
            }
        }
        static void TestRecordGuards()
        {
            Require(!secondTrack.IsUnlocked,"Second song was already heard before its fixture.");
            var go=new GameObject("Music audit · isolated guard fixture");fixtureSource=go.AddComponent<AudioSource>();
            fixtureSource.playOnAwake=false;fixtureSource.spatialBlend=0;fixtureSource.clip=FixtureClip(secondTrack);
            MusicRoomCatalog.RecordAudible(fixtureSource);Require(!secondTrack.IsUnlocked,"Stopped/preloaded clip unlocked music.");
            fixtureSource.mute=true;fixtureSource.volume=1;fixtureSource.Play();MusicRoomCatalog.RecordAudible(fixtureSource);Require(!secondTrack.IsUnlocked,"Muted source unlocked music.");
            fixtureSource.mute=false;AudioListener.pause=true;MusicRoomCatalog.RecordAudible(fixtureSource);Require(!secondTrack.IsUnlocked,"Paused listener unlocked music.");
            AudioListener.pause=false;fixtureSource.volume=0;MusicRoomCatalog.RecordAudible(fixtureSource);Require(!secondTrack.IsUnlocked,"Zero-volume source unlocked music.");
            fixtureSource.Stop();fixtureSource.volume=1;
        }
        static AudioClip FixtureClip(MusicRoomCatalog.Track track)
        {
            if(originalClips.ContainsKey(track))return track.clip;
            originalClips.Add(track,track.clip);var clip=AudioClip.Create(track.clipName,35280,1,44100,false);
            var samples=new float[35280];for(int i=0;i<samples.Length;i++)samples[i]=.01f*Mathf.Sin(i*2*Mathf.PI*220/44100);
            clip.SetData(samples,0);track.clip=clip;fixtures.Add(clip);return clip;
        }
        static void RestoreFixtures(){foreach(var entry in originalClips)if(entry.Key!=null)entry.Key.clip=entry.Value;originalClips.Clear();if(fixtureSource!=null)UnityEngine.Object.Destroy(fixtureSource.gameObject);foreach(var clip in fixtures)if(clip!=null)UnityEngine.Object.Destroy(clip);fixtures.Clear();AudioListener.pause=false;}
        static AudioSource ActiveGameSource()=>gameFirst.clip==session.CurrentClip?gameFirst:gameSecond;
        static Button Button(string name)=>room.GetComponentsInChildren<Button>(true).Single(b=>b.name==name);
        static void Click(string name){var button=Button(name);Require(button.interactable,"Button is disabled: "+name);button.onClick.Invoke();}
        static void SetRepeat(MusicRoomPlayback.RepeatMode wanted){for(int i=0;i<3 && player.Repeat!=wanted;i++)Click("반복 모드");Require(player.Repeat==wanted,"Repeat button failed: "+wanted);}
        static void Advance(int stage,double delay){SessionState.SetInt(Key+"Stage",stage);next=EditorApplication.timeSinceStartup+delay;}
        static void ObserveUiErrors(string condition,string stack,LogType type){if((type==LogType.Error||type==LogType.Exception) && (condition.Contains("MusicRoom")||stack.Contains("MusicRoom")) && !uiErrors.Contains(condition))uiErrors.Add(condition);}
        static void WriteReceipt(){receipt.musicUiErrors=uiErrors.ToArray();receipt.finishedUtc=DateTime.UtcNow.ToString("o");File.WriteAllText(Path.Combine(Review,"music-room-play-audit.json"),JsonUtility.ToJson(receipt,true));}
        static void Complete(){if(finished)return;finished=true;SessionState.SetBool(Key+"Active",false);Debug.Log("[UDT3] MUSIC ROOM PLAY AUDIT PASS");EditorApplication.Exit(0);}
    }
}
#endif
