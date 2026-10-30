using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UDT3.UI
{
    /// <summary>Owns room playback only. Gameplay music is paused and resumed at its prior position.</summary>
    public sealed class MusicRoomPlayback : MonoBehaviour
    {
        public const float FadeDuration = .6f;
        public enum PlayMode { Single, Selection }
        public enum RepeatMode { Off, All, One }
        public event Action Changed;
        public MusicRoomCatalog.Track CurrentTrack { get; private set; }
        public PlayMode Mode { get; set; }
        public RepeatMode Repeat { get; set; }
        public bool IsPlaying => opened && source != null && source.isPlaying;
        public bool IsPaused { get; private set; }
        public bool IsLoading { get; private set; }
        public bool IsClosing { get; private set; }
        public float PositionSeconds => source != null && source.clip != null ? source.time : 0;
        public float DurationSeconds => source != null && source.clip != null ? source.clip.length : 0;
        public string Status { get; private set; } = "곡을 선택해 주세요.";
        public int SelectionCount => selection.Count;
        public float Volume
        {
            get
            {
                var current = ExistingSession();
                return current != null ? current.masterVolume : Mathf.Clamp01(PlayerPrefs.GetFloat("UDT3.MusicVolume", 1));
            }
            set
            {
                var current = ExistingSession();
                if (current != null) current.SetMusicVolume(value);
                else { PlayerPrefs.SetFloat("UDT3.MusicVolume", Mathf.Clamp01(value)); PlayerPrefs.Save(); }
                ApplyVolume(); Changed?.Invoke();
            }
        }

        private readonly List<string> selection = new List<string>();
        private AudioSource source;
        private FlowSession session;
        private bool opened, watchCompletion;
        private Coroutine loading;
        private Coroutine gainFade;
        private float gain;
        private int requestVersion;
        private int closeVersion;

        public void Open()
        {
            if (opened && !IsClosing) return;
            bool interruptedClose = opened && IsClosing;
            ++closeVersion; IsClosing = false;
            opened = true;
            if (source == null)
            {
                source = gameObject.AddComponent<AudioSource>();
                source.playOnAwake = false; source.loop = false; source.spatialBlend = 0;
            }
            session = FlowSession.Get();
            session.BeginMusicRoom();
            if (interruptedClose && source.isPlaying)
            {
                watchCompletion = true; IsPaused = false;
                BeginGainFade(1);
                Status = "재생 중";
            }
            else Status = CurrentTrack != null ? "재생할 곡을 골라 주세요." : "곡을 선택해 주세요.";
            ApplyVolume();
            Changed?.Invoke();
        }

        public IEnumerator CloseWithFade()
        {
            if (!opened) yield break;
            if (IsClosing)
            {
                while (opened && IsClosing) yield return null;
                yield break;
            }
            IsClosing = true;
            int version = ++closeVersion;
            CancelLoading(); CancelGainFade(); watchCompletion = false;
            Status = "음악을 마무리하고 있어요."; Changed?.Invoke();
            if (source != null && source.isPlaying && !IsPaused)
            {
                float from = gain, started = Time.unscaledTime;
                while (opened && IsClosing && version == closeVersion && Time.unscaledTime - started < FadeDuration)
                {
                    if (!source.isPlaying || IsPaused) break;
                    gain = Mathf.Lerp(from, 0, Mathf.Clamp01((Time.unscaledTime - started) / FadeDuration));
                    ApplyVolume(); yield return null;
                }
            }
            if (!opened || !IsClosing || version != closeVersion) yield break;
            gain = 0; ApplyVolume();
            Close();
        }

        public void Close()
        {
            if (!opened) return;
            ++closeVersion; IsClosing = false;
            Stop(); opened = false;
            if (session != null) session.EndMusicRoom();
        }
        private void OnDisable() => Close();
        private void OnDestroy() => Close();

        public void SetSelection(IEnumerable<string> ids)
        {
            var wanted = new HashSet<string>(ids ?? Array.Empty<string>(), StringComparer.Ordinal);
            selection.Clear(); var catalog = MusicRoomCatalog.Load();
            if (catalog != null) foreach (var track in catalog.tracks)
                if (track != null && track.IsUnlocked && wanted.Contains(track.id)) selection.Add(track.id);
            Changed?.Invoke();
        }

        public void Play(string id)
        {
            if (!opened || IsClosing) return;
            var track = MusicRoomCatalog.Load()?.Find(id);
            if (track == null || !track.IsUnlocked) { Status = "게임에서 들은 음악을 선택해 주세요."; Changed?.Invoke(); return; }
            if (Mode == PlayMode.Selection && !selection.Contains(id))
            { Status = "목록에서 재생할 곡을 체크해 주세요."; Changed?.Invoke(); return; }
            CancelLoading(); CancelGainFade(); gain = 0;
            source.Stop(); source.clip = null; watchCompletion = false; IsPaused = false;
            CurrentTrack = track; IsLoading = true; Status = "음악을 준비하고 있어요."; Changed?.Invoke();
            int version = ++requestVersion;
            loading = StartCoroutine(PrepareAndPlay(track, version));
        }

        private IEnumerator PrepareAndPlay(MusicRoomCatalog.Track track, int version)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            if (track.Clip == null) yield return WebProgressiveMedia.PrepareMusicTrack(track.MediaKey);
#endif
            if (!opened || IsClosing || version != requestVersion) yield break;
            var clip = track.Clip;
            if (clip != null && clip.loadState == AudioDataLoadState.Unloaded) clip.LoadAudioData();
            float deadline = Time.realtimeSinceStartup + 45;
            while (clip != null && (clip.loadState == AudioDataLoadState.Unloaded || clip.loadState == AudioDataLoadState.Loading) && Time.realtimeSinceStartup < deadline)
            { if (!opened || IsClosing || version != requestVersion) yield break; yield return null; }
            if (!opened || IsClosing || version != requestVersion) yield break;
            IsLoading = false; loading = null;
            if (clip == null || clip.loadState != AudioDataLoadState.Loaded || clip.length <= 0)
            { Status = "음악을 불러오지 못했습니다. 곡을 다시 눌러 주세요."; Changed?.Invoke(); yield break; }
            source.clip = clip; source.time = 0; ApplyVolume(); source.Play();
            BeginGainFade(1);
            watchCompletion = true; IsPaused = false; Status = "재생 중"; Changed?.Invoke();
        }

        public void TogglePause()
        {
            if (!opened || IsLoading || IsClosing) return;
            if (source.isPlaying) { CancelGainFade(); source.Pause(); IsPaused = true; Status = "일시정지"; }
            else if (IsPaused && source.clip != null) { source.UnPause(); BeginGainFade(1); IsPaused = false; Status = "재생 중"; }
            else
            {
                string id = CurrentTrack?.id;
                if (Mode == PlayMode.Selection && (id == null || !selection.Contains(id))) id = selection.Count > 0 ? selection[0] : null;
                if (id == null) { var queue = Queue(); if (queue.Count > 0) id = queue[0]; }
                if (id != null) Play(id); else { Status = "재생할 곡을 선택해 주세요."; Changed?.Invoke(); }
                return;
            }
            Changed?.Invoke();
        }
        public void Previous() => Step(-1);
        public void Next() => Step(1);
        private void Step(int direction)
        {
            if (!opened || IsClosing) return;
            var queue = Queue();
            if (queue.Count == 0) { Status = "재생할 곡을 선택해 주세요."; Changed?.Invoke(); return; }
            int current = CurrentTrack != null ? queue.IndexOf(CurrentTrack.id) : -1;
            int next = current < 0 ? (direction < 0 ? queue.Count - 1 : 0) : (current + direction + queue.Count) % queue.Count;
            Play(queue[next]);
        }
        private List<string> Queue()
        {
            if (Mode == PlayMode.Selection) return new List<string>(selection);
            var result = new List<string>(); var catalog = MusicRoomCatalog.Load();
            if (catalog != null) foreach (var track in catalog.tracks) if (track != null && track.IsUnlocked) result.Add(track.id);
            return result;
        }
        public void Seek(float seconds)
        {
            if (source == null || source.clip == null || IsLoading || IsClosing) return;
            source.time = Mathf.Clamp(seconds, 0, Mathf.Max(0, source.clip.length - .05f));
            Changed?.Invoke();
        }
        public void Stop()
        {
            CancelLoading(); CancelGainFade(); gain = 0;
            if (source != null) { source.Stop(); if (source.clip != null) source.time = 0; ApplyVolume(); }
            watchCompletion = false; IsPaused = false; IsLoading = false; Status = "재생을 멈췄습니다."; Changed?.Invoke();
        }
        private void CancelLoading()
        {
            ++requestVersion;
            if (loading != null) { StopCoroutine(loading); loading = null; }
            IsLoading = false;
        }
        private void BeginGainFade(float target)
        {
            CancelGainFade();
            if (Mathf.Approximately(gain, target)) { gain = target; ApplyVolume(); return; }
            gainFade = StartCoroutine(FadeGain(target));
        }
        private IEnumerator FadeGain(float target)
        {
            float from = gain, started = Time.unscaledTime;
            while (Time.unscaledTime - started < FadeDuration)
            {
                gain = Mathf.Lerp(from, target, Mathf.Clamp01((Time.unscaledTime - started) / FadeDuration));
                ApplyVolume(); yield return null;
            }
            gain = target; ApplyVolume(); gainFade = null;
        }
        private void CancelGainFade()
        {
            if (gainFade != null) { StopCoroutine(gainFade); gainFade = null; }
        }
        private FlowSession ExistingSession()
        {
            if (session == null) session = FindAnyObjectByType<FlowSession>();
            return session;
        }
        private void ApplyVolume() { if (source != null) source.volume = .6f * (session != null ? session.masterVolume : 0) * Mathf.Clamp01(gain); }
        private void Update()
        {
            if (!opened || source == null) return;
            ApplyVolume();
            if (IsClosing) return;
            if (!watchCompletion || IsPaused || IsLoading || source.isPlaying || AudioListener.pause || !Application.isFocused) return;
            watchCompletion = false;
            if (Repeat == RepeatMode.One || (Mode == PlayMode.Single && Repeat == RepeatMode.All)) { Play(CurrentTrack.id); return; }
            if (Mode == PlayMode.Selection)
            {
                int index = selection.IndexOf(CurrentTrack.id);
                if (selection.Count > 0 && index < selection.Count - 1) { Play(selection[index + 1]); return; }
                if (selection.Count > 0 && Repeat == RepeatMode.All) { Play(selection[0]); return; }
            }
            Status = "재생을 마쳤습니다."; Changed?.Invoke();
        }
    }
}
