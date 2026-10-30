using UnityEngine;
namespace UDT3.UI
{
    public sealed class FlowSession : MonoBehaviour
    {
        public string playerName = "";
        public int month = 1, day = 1;
        public bool profileConfirmed, startFresh;
        [System.NonSerialized] public UDT3.Runtime.MemoryCaptureRequest completedPrologueMemory;
        [System.NonSerialized] public bool seamlessSceneEntryPending;
        [System.NonSerialized] public Sprite entranceBackground;
        [System.NonSerialized] public AudioClip entranceMusic;
        [System.NonSerialized] public float entranceMusicVolume;
        [System.NonSerialized] public Color entranceShade;
        public string feedback = "";
        [Range(0,1)] public float masterVolume = 1;
        [Range(0,1)] public float effectsVolume=1;
[SerializeField] private AudioSource effectsSource;
public void SetMusicVolume(float value) { float previous=masterVolume;masterVolume=Mathf.Clamp01(value);float ratio=previous>0 ? masterVolume/previous : 0;startFirst*=ratio;startSecond*=ratio;PlayerPrefs.SetFloat("UDT3.MusicVolume",masterVolume);PlayerPrefs.Save(); }
public void SetEffectsVolume(float value) { effectsVolume=Mathf.Clamp01(value);if(effectsSource!=null)effectsSource.volume=effectsVolume;PlayerPrefs.SetFloat("UDT3.EffectsVolume",effectsVolume);PlayerPrefs.Save(); }
public void PlayEffect(AudioClip clip,float volume=1) { if(clip!=null)effectsSource.PlayOneShot(clip,Mathf.Clamp01(volume)); }
[Min(0)] public float fadeSeconds = 1;
        [SerializeField] private AudioSource first, second;
        [SerializeField] private AudioClip targetClip;
        [SerializeField] private float targetVolume, startFirst, startSecond, fadeStarted;
        [SerializeField] private bool useFirst = true, fading;
        [SerializeField] private bool sceneHandoff, sceneFadingOut, musicDelayed;
        private float sceneFadeSeconds, musicResumeAt, sceneFadeInSeconds;
        public AudioClip CurrentClip => targetClip;
        public float CurrentMusicVolume => targetVolume;
        public bool IsSceneMusicDelayed => musicDelayed;
        public bool IsSceneMusicFadingOut => sceneHandoff && sceneFadingOut;
        private bool narrativeMusicOverride;
        private bool coreMusicSuppressed;
        public const float MusicRoomFadeSeconds = .6f;
        private bool musicRoomOpen, musicRoomEntryFading;
        private float musicRoomEntryStarted, musicRoomEntryFirst, musicRoomEntrySecond;
        public bool IsMusicRoomEntryFading => musicRoomOpen && musicRoomEntryFading;
        public void BeginMusicRoom()
        {
            if(musicRoomOpen)return;
            musicRoomOpen=true; musicRoomEntryFading=true;
            musicRoomEntryStarted=Time.unscaledTime;
            // Keep a normalized gain so the ordinary music-volume setting also affects the tail.
            musicRoomEntryFirst=masterVolume>.001f ? first.volume/masterVolume : 0;
            musicRoomEntrySecond=masterVolume>.001f ? second.volume/masterVolume : 0;
            if(masterVolume<=.001f)first.volume=second.volume=0;
        }
        private void UpdateMusicRoomEntryFade()
        {
            if(!musicRoomEntryFading)return;
            float t=Mathf.Clamp01((Time.unscaledTime-musicRoomEntryStarted)/MusicRoomFadeSeconds);
            first.volume=musicRoomEntryFirst*masterVolume*(1-t);
            second.volume=musicRoomEntrySecond*masterVolume*(1-t);
            if(t<1)return;
            first.Pause();second.Pause();first.volume=second.volume=0;
            musicRoomEntryFading=false;
        }
        public void EndMusicRoom()
        {
            if(!musicRoomOpen)return;
            musicRoomOpen=musicRoomEntryFading=false;
            // A quick close can reverse the still-audible entry tail without a zero-volume jump.
            float cap=Mathf.Clamp01(targetVolume)*masterVolume;
            first.volume=Mathf.Min(first.volume,cap);second.volume=Mathf.Min(second.volume,cap);
            if(!coreMusicSuppressed)StartMusic(targetClip,targetVolume,MusicRoomFadeSeconds);
        }
        public bool IsCoreMusicSuppressed => coreMusicSuppressed;
        public void SetCoreMusicSuppressed(bool value) {
            if(coreMusicSuppressed==value)return;
            coreMusicSuppressed=value;
            // Cancel pending music ownership so the next ordinary scene can select its track.
            narrativeMusicOverride=false;
            if(!value)return;
            musicRoomEntryFading=false;
            sceneHandoff=sceneFadingOut=musicDelayed=fading=false;
            targetClip=null;targetVolume=startFirst=startSecond=0;
            first.Stop();second.Stop();first.volume=second.volume=0;
        }
        public void PlayNarrativeMusic(AudioClip clip, float volume, float seconds, bool loop) {
            if(musicRoomOpen || coreMusicSuppressed || FindAnyObjectByType<FlowSceneController>()?.ActiveLife?.CoreHost?.IsCoreActive==true)return;
            narrativeMusicOverride = true;
            sceneHandoff = sceneFadingOut = musicDelayed = false;
            StartMusic(clip, Mathf.Clamp01(volume), Mathf.Max(0,seconds));
            (useFirst ? first : second).loop = loop;
        }
        public void ReleaseNarrativeMusic() { narrativeMusicOverride = false; }
        public float AudibleVolume => (first != null ? first.volume : 0) + (second != null ? second.volume : 0);
        public static FlowSession Get()
        {
            var session = FindAnyObjectByType<FlowSession>();
            if(session != null) return session;
            var root = new GameObject("Flow Session · 이름·생일·BGM 유지");
            session = root.AddComponent<FlowSession>(); DontDestroyOnLoad(root);
            session.first = root.AddComponent<AudioSource>(); session.second = root.AddComponent<AudioSource>();
            foreach(var source in new[]{session.first,session.second}) { source.playOnAwake=false; source.loop=true; source.spatialBlend=0; source.volume=0; }
            session.masterVolume=Mathf.Clamp01(PlayerPrefs.GetFloat("UDT3.MusicVolume",1));session.effectsVolume=Mathf.Clamp01(PlayerPrefs.GetFloat("UDT3.EffectsVolume",1));
session.effectsSource=root.AddComponent<AudioSource>();session.effectsSource.playOnAwake=false;session.effectsSource.spatialBlend=0;session.effectsSource.volume=session.effectsVolume;
return session;
        }
        public void PlayMusic(AudioClip clip,float volume)
        {
            if (musicRoomOpen || coreMusicSuppressed || narrativeMusicOverride) return;
            first.loop = second.loop = true;
            volume = Mathf.Clamp01(volume);
            if (sceneHandoff) { targetClip = clip; targetVolume = volume; return; }
            if(clip == targetClip) { targetVolume = volume; return; }
            StartMusic(clip, volume, fadeSeconds);
        }
        private void StartMusic(AudioClip clip, float volume, float seconds)
        {
            targetClip = clip; targetVolume = volume;
            if(WebProgressiveMedia.ShouldDeferAudio)return;
            // Resume the same paused title track across title/character scenes instead of restarting it.
            if(clip != null && first.clip == clip) { useFirst = true; first.UnPause(); if (!first.isPlaying) first.Play(); }
            else if(clip != null && second.clip == clip) { useFirst = false; second.UnPause(); if (!second.isPlaying) second.Play(); }
            else
            {
                useFirst = first.volume <= second.volume;
                var next = useFirst ? first : second; next.Stop(); next.clip=clip; next.volume=0;
                if(clip != null) next.Play();
            }
            startFirst=first.volume; startSecond=second.volume; fadeStarted=Time.unscaledTime; activeFadeSeconds=seconds; fading=true;
        }
        private float activeFadeSeconds = 1;
        public void ResumePreparedWebMusic()
        {
            if(musicRoomOpen || coreMusicSuppressed || narrativeMusicOverride)return;
            sceneHandoff=sceneFadingOut=musicDelayed=false;
            StartMusic(targetClip,targetVolume,Mathf.Max(.1f,sceneFadeInSeconds));
        }
        public void BeginSceneTransition(float seconds)
        {
            sceneHandoff = true; sceneFadingOut = true; musicDelayed = false; fading = false;
            sceneFadeSeconds = Mathf.Max(0, seconds); fadeStarted = Time.unscaledTime;
            startFirst = first.volume; startSecond = second.volume;
        }
        public void PrepareSceneMusic(float delay, float fadeInSeconds)
        {
            sceneHandoff = true; sceneFadingOut = false; musicDelayed = true; fading = false;
            first.volume = second.volume = 0;
            first.Pause(); second.Pause();
            musicResumeAt = Time.unscaledTime + Mathf.Max(0, delay);
            sceneFadeInSeconds = Mathf.Max(0, fadeInSeconds);
        }
        private void Update()
        {
            if(coreMusicSuppressed)return;
            if(musicRoomOpen){UpdateMusicRoomEntryFade();return;}
            if (sceneHandoff)
            {
                if (sceneFadingOut)
                {
                    float outT = sceneFadeSeconds <= 0 ? 1 : Mathf.Clamp01((Time.unscaledTime-fadeStarted)/sceneFadeSeconds);
                    first.volume = Mathf.Lerp(startFirst, 0, outT); second.volume = Mathf.Lerp(startSecond, 0, outT);
                    if (outT >= 1) { first.Pause(); second.Pause(); sceneFadingOut = false; }
                }
                else if (musicDelayed && Time.unscaledTime >= musicResumeAt)
                {
                    sceneHandoff = musicDelayed = false;
                    StartMusic(targetClip, targetVolume, sceneFadeInSeconds);
                }
                else return;
                if (sceneHandoff) return;
            }
            float firstGoal=targetClip!=null && useFirst ? targetVolume*masterVolume : 0;
            float secondGoal=targetClip!=null && !useFirst ? targetVolume*masterVolume : 0;
            float t=fading ? Mathf.Clamp01((Time.unscaledTime-fadeStarted)/Mathf.Max(.01f,activeFadeSeconds)) : 1;
            first.volume=Mathf.Lerp(startFirst,firstGoal,t); second.volume=Mathf.Lerp(startSecond,secondGoal,t);
            if(t < 1) return;
            fading=false;
            if(targetClip==null || !useFirst) first.Stop(); if(targetClip==null || useFirst) second.Stop();
        }
        private void LateUpdate()
        {
            if(musicRoomOpen || coreMusicSuppressed || WebProgressiveMedia.ShouldDeferAudio)return;
            MusicRoomCatalog.RecordAudible(first);
            MusicRoomCatalog.RecordAudible(second);
        }
    }
}


