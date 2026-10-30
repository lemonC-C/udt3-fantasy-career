using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UDT3.UI
{
    /// <summary>Owns room playback only. Gameplay music is paused and resumed at its prior position.</summary>
    public sealed class MusicRoomPlayback : MonoBehaviour
    {
        public enum PlayMode { Single, Selection }
        public enum RepeatMode { Off, All, One }
        public event Action Changed;
        public MusicRoomCatalog.Track CurrentTrack { get; private set; }
        public PlayMode Mode { get; set; }
        public RepeatMode Repeat { get; set; }
        public bool IsPlaying => opened && source != null && source.isPlaying;
        public bool IsPaused { get; private set; }
        public bool IsLoading { get; private set; }
        public float PositionSeconds => source != null && source.clip != null ? source.time : 0;
        public float DurationSeconds => source != null && source.clip != null ? source.clip.length : 0;
        public string Status { get; private set; } = "곡을 선택해 주세요.";
        public int SelectionCount => selection.Count;
        public float Volume
        {
            get => FlowSession.Get().masterVolume;
            set { FlowSession.Get().SetMusicVolume(value); ApplyVolume(); Changed?.Invoke(); }
        }

        private readonly List<string> selection = new List<string>();
        private AudioSource source;
        private FlowSession session;
        private bool opened, watchCompletion;
        private Coroutine loading;
        private int requestVersion;

        public void Open()
        {
            if (opened) return;
            opened = true;
            if (source == null)
            {
                source = gameObject.AddComponent<AudioSource>();
                source.playOnAwake = false; source.loop = false; source.spatialBlend = 0;
            }
            session = FlowSession.Get();
            session.BeginMusicRoom();
            ApplyVolume();
            Status = CurrentTrack != null ? "재생할 곡을 골라 주세요." : "곡을 선택해 주세요.";
            Changed?.Invoke();
        }

        public void Close()
        {
            if (!opened) return;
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
            if (!opened) return;
            var track = MusicRoomCatalog.Load()?.Find(id);
            if (track == null || !track.IsUnlocked) { Status = "게임에서 들은 음악을 선택해 주세요."; Changed?.Invoke(); return; }
            if (Mode == PlayMode.Selection && !selection.Contains(id))
            { Status = "목록에서 재생할 곡을 체크해 주세요."; Changed?.Invoke(); return; }
            CancelLoading(); source.Stop(); source.clip = null; watchCompletion = false; IsPaused = false;
            CurrentTrack = track; IsLoading = true; Status = "음악을 준비하고 있어요."; Changed?.Invoke();
            int version = ++requestVersion;
            loading = StartCoroutine(PrepareAndPlay(track, version));
        }

        private IEnumerator PrepareAndPlay(MusicRoomCatalog.Track track, int version)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            if (track.Clip == null) yield return WebProgressiveMedia.PrepareMusicTrack(track.MediaKey);
#endif
            if (!opened || version != requestVersion) yield break;
            var clip = track.Clip;
            if (clip != null && clip.loadState == AudioDataLoadState.Unloaded) clip.LoadAudioData();
            float deadline = Time.realtimeSinceStartup + 45;
            while (clip != null && (clip.loadState == AudioDataLoadState.Unloaded || clip.loadState == AudioDataLoadState.Loading) && Time.realtimeSinceStartup < deadline)
            { if (!opened || version != requestVersion) yield break; yield return null; }
            if (!opened || version != requestVersion) yield break;
            IsLoading = false; loading = null;
            if (clip == null || clip.loadState != AudioDataLoadState.Loaded || clip.length <= 0)
            { Status = "음악을 불러오지 못했습니다. 곡을 다시 눌러 주세요."; Changed?.Invoke(); yield break; }
            source.clip = clip; source.time = 0; ApplyVolume(); source.Play();
            watchCompletion = true; IsPaused = false; Status = "재생 중"; Changed?.Invoke();
        }

        public void TogglePause()
        {
            if (!opened || IsLoading) return;
            if (source.isPlaying) { source.Pause(); IsPaused = true; Status = "일시정지"; }
            else if (IsPaused && source.clip != null) { source.UnPause(); IsPaused = false; Status = "재생 중"; }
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
            if (!opened) return;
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
            if (source == null || source.clip == null || IsLoading) return;
            source.time = Mathf.Clamp(seconds, 0, Mathf.Max(0, source.clip.length - .05f));
            Changed?.Invoke();
        }
        public void Stop()
        {
            CancelLoading(); if (source != null) source.Stop();
            watchCompletion = false; IsPaused = false; IsLoading = false; Status = "재생을 멈췄습니다."; Changed?.Invoke();
        }
        private void CancelLoading()
        {
            ++requestVersion;
            if (loading != null) { StopCoroutine(loading); loading = null; }
            IsLoading = false;
        }
        private void ApplyVolume() { if (source != null) source.volume = .6f * FlowSession.Get().masterVolume; }
        private void Update()
        {
            if (!opened || source == null) return;
            ApplyVolume();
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
