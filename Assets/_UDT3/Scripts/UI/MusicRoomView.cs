using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace UDT3.UI
{
    /// <summary>A title-only, 16:9 soundtrack library. No gameplay state is changed here.</summary>
    public sealed class MusicRoomView : MonoBehaviour
    {
        sealed class TrackRow
        {
            public MusicRoomCatalog.Track track;
            public Button play, check;
            public Image paper;
            public Text title, category, state;
            public MusicRoomIcon mark;
        }

        readonly List<TrackRow> rows = new List<TrackRow>();
        readonly HashSet<string> selected = new HashSet<string>();
        CanvasGroup group;
        MusicRoomCatalog catalog;
        MusicRoomPlayback playback;
        Font font;
        Texture2D roundedTexture;
        Sprite roundedSprite;
        Action close;
        Text currentTitle, currentCategory, status, time, duration, unlockedCount, selectedCount, repeatLabel, listModeLabel;
        Button playButton, stopButton, previousButton, nextButton, singleModeButton, listModeButton, repeatButton, allButton, clearButton;
        MusicRoomIcon playIcon;
        Slider progress, volume;
        RectTransform disc;
        Coroutine fade;
        bool built;

        public bool IsOpen { get; private set; }
        public bool IsClosing { get; private set; }
        public MusicRoomPlayback Playback => playback;
        public int SelectedCount => selected.Count;

        public void Build(Font interfaceFont, Action closeAction)
        {
            if (built) return;
            built = true;
            close = closeAction;
            font = interfaceFont;
            if (font == null) font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            catalog = MusicRoomCatalog.Load();
            playback = gameObject.AddComponent<MusicRoomPlayback>();
            playback.Changed += Refresh;
            MusicRoomCatalog.HeardChanged += Refresh;

            var canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 350;
            var scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = .5f;
            gameObject.AddComponent<GraphicRaycaster>();
            group = gameObject.AddComponent<CanvasGroup>();
            roundedTexture = GameGuiTheme.CreateTexture(Color.white, true, 12);
            roundedSprite = Sprite.Create(roundedTexture, new Rect(0, 0, 64, 64), Vector2.one * .5f, 100, 0,
                SpriteMeshType.FullRect, new Vector4(12, 12, 12, 12));

            var shade = Stretch("뮤직룸 배경 Dim", transform).gameObject.AddComponent<Image>();
            shade.color = new Color(0, 0, 0, .48f);
            Label("뮤직룸 제목", "뮤직룸", transform, 172, 922, 500, 62, 42, GameUiPalette.White, TextAnchor.MiddleLeft, true);
            Label("뮤직룸 소개", "여정에서 만난 선율을 다시 들어보세요.", transform, 174, 890, 1200, 32, 23,
                GameUiPalette.Alpha(Color.white, .9f));

            var left = Panel("뮤직룸 · 플레이어", transform, 172, 182, 610, 690);
            var right = Panel("뮤직룸 · 음악 목록", transform, 806, 182, 942, 690);
            BuildPlayer(left);
            BuildLibrary(right);
            var back = CaptionButton("뮤직룸 뒤로가기", "뒤로가기", transform, 780, 78, 360, 64,
                () => close?.Invoke(), 26);
            GameAspectRatio.ConstrainCanvas(canvas);
            group.alpha = 0;
            group.interactable = group.blocksRaycasts = false;
            Refresh();
            gameObject.SetActive(false);
        }

        void BuildPlayer(RectTransform root)
        {
            Label("지금 재생", "지금 재생", root, 36, 636, 538, 25, 20, Muted);
            currentTitle = Label("현재 곡 제목", "음악을 선택해 주세요", root, 30, 566, 550, 62, 31,
                GameUiPalette.Navy, TextAnchor.MiddleCenter, true);
            currentCategory = Label("현재 곡 분류", "열린 곡을 목록에서 선택할 수 있습니다.", root, 30, 534, 550, 28, 20, Muted, TextAnchor.MiddleCenter);
            disc = Fixed("레코드", root, 230, 353, 150, 150);
            disc.pivot = Vector2.one * .5f;
            disc.anchoredPosition += new Vector2(75, 75);
            disc.gameObject.AddComponent<CanvasRenderer>();
            disc.gameObject.AddComponent<MusicRoomRecordGraphic>().raycastTarget = false;
            status = Label("플레이어 상태", "재생 대기", root, 30, 316, 550, 30, 21, Muted, TextAnchor.MiddleCenter);
            progress = SliderControl("음악 진행", root, 42, 293, 526, 16, GameUiPalette.Blue, 0);
            progress.onValueChanged.AddListener(value => { if (playback.DurationSeconds > 0) playback.Seek(value * playback.DurationSeconds); });
            time = Label("재생 시간", "0:00", root, 42, 259, 240, 26, 20, GameUiPalette.Navy);
            duration = Label("곡 길이", "0:00", root, 328, 259, 240, 26, 20, Muted, TextAnchor.MiddleRight);

            previousButton = IconButton("이전 곡", MusicRoomIcon.Kind.Previous, root, 135, 185, 58, () => playback.Previous());
            playButton = IconButton("재생 · 일시정지", MusicRoomIcon.Kind.Play, root, 220, 176, 76, TogglePlay, true);
            playIcon = playButton.GetComponentInChildren<MusicRoomIcon>();
            stopButton = IconButton("재생 정지", MusicRoomIcon.Kind.Stop, root, 323, 185, 58, () => playback.Stop());
            nextButton = IconButton("다음 곡", MusicRoomIcon.Kind.Next, root, 417, 185, 58, () => playback.Next());
            singleModeButton = CaptionButton("한 곡 재생", "한 곡", root, 40, 115, 258, 46,
                () => SetMode(MusicRoomPlayback.PlayMode.Single), 22);
            listModeButton = CaptionButton("선택 목록 재생", "선택 목록 (0)", root, 312, 115, 258, 46,
                () => SetMode(MusicRoomPlayback.PlayMode.Selection), 22);
            listModeLabel = listModeButton.GetComponentInChildren<Text>();

            repeatButton = CaptionButton("반복 모드", "반복 끔", root, 40, 55, 244, 43, CycleRepeat, 21);
            repeatLabel = repeatButton.GetComponentInChildren<Text>();
            Icon("음량 아이콘", MusicRoomIcon.Kind.Volume, root, 320, 65, 25, GameUiPalette.Navy);
            volume = SliderControl("뮤직룸 음량", root, 360, 69, 208, 13, GameUiPalette.Navy, playback.Volume);
            volume.onValueChanged.AddListener(value => playback.Volume = value);
            Label("플레이어 안내", "곡을 누르면 바로 재생 · 체크하면 선택 목록에 추가", root, 25, 15, 560, 26,
                17, Muted, TextAnchor.MiddleCenter);
        }

        void BuildLibrary(RectTransform root)
        {
            Label("음악 목록 제목", "음악 목록", root, 34, 634, 360, 36, 29, GameUiPalette.Navy, TextAnchor.MiddleLeft, true);
            unlockedCount = Label("발견한 음악 수", "", root, 550, 638, 356, 28, 22, Muted, TextAnchor.MiddleRight);
            Label("음악 해금 안내", "게임에서 한 번이라도 들은 곡이 열립니다.", root, 34, 594, 874, 30, 21, Muted);
            Line("음악 목록 구분선", root, 34, 580, 874, 1);

            var viewport = Fixed("음악 목록 · 스크롤 영역", root, 30, 98, 882, 470);
            var viewportImage = viewport.gameObject.AddComponent<Image>();
            viewportImage.color = Color.clear;
            viewport.gameObject.AddComponent<RectMask2D>();
            var content = new GameObject("음악 목록 · 내용", typeof(RectTransform)).GetComponent<RectTransform>();
            content.SetParent(viewport, false);
            content.anchorMin = new Vector2(0, 1); content.anchorMax = Vector2.one; content.pivot = new Vector2(.5f, 1);
            content.anchoredPosition = Vector2.zero;
            var tracks = catalog != null && catalog.tracks != null ? catalog.tracks : Array.Empty<MusicRoomCatalog.Track>();
            content.sizeDelta = new Vector2(-12, tracks.Length * 82);
            for (int i = 0; i < tracks.Length; i++) BuildRow(content, tracks[i], i);
            var scroll = viewport.gameObject.AddComponent<ScrollRect>();
            scroll.content = content; scroll.viewport = viewport;
            scroll.horizontal = false; scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 45; scroll.decelerationRate = .08f;
            BuildScrollbar(root, scroll);
            Line("목록 하단 구분선", root, 34, 85, 874, 1);
            allButton = CaptionButton("열린 곡 모두 선택", "열린 곡 모두 선택", root, 34, 26, 254, 42, SelectAll, 21);
            clearButton = CaptionButton("선택 해제", "선택 해제", root, 304, 26, 180, 42, ClearSelection, 21);
            selectedCount = Label("선택한 곡 수", "0곡 선택", root, 520, 30, 386, 30, 21, Muted, TextAnchor.MiddleRight);
        }

        void BuildRow(RectTransform content, MusicRoomCatalog.Track track, int index)
        {
            var rowRoot = Fixed("목록 · " + track.id, content, 0, 0, 870, 74);
            rowRoot.anchorMin = rowRoot.anchorMax = new Vector2(0, 1);
            rowRoot.pivot = new Vector2(0, 1);
            rowRoot.anchoredPosition = new Vector2(0, -index * 82);
            var row = new TrackRow { track = track };
            row.play = CaptionButton("바로 재생 · " + track.id, "", rowRoot, 0, 0, 870, 74, () => PlayDirect(track.id));
            row.paper = row.play.GetComponent<Image>();
            row.title = Label("곡 제목", track.title, row.play.transform, 74, 33, 590, 34, 24, GameUiPalette.Navy, TextAnchor.MiddleLeft, true);
            row.category = Label("곡 분류", track.category, row.play.transform, 75, 10, 590, 26, 18, Muted);
            row.state = Label("곡 상태", "", row.play.transform, 670, 21, 174, 30, 19, GameUiPalette.Blue, TextAnchor.MiddleRight);
            row.check = IconButton("곡 선택 · " + track.id, MusicRoomIcon.Kind.Checkbox, rowRoot, 14, 14, 46,
                () => ToggleSelection(track.id));
            row.mark = row.check.GetComponentInChildren<MusicRoomIcon>();
            rows.Add(row);
        }

        void BuildScrollbar(RectTransform root, ScrollRect scroll)
        {
            var barRect = Fixed("음악 목록 · 스크롤바", root, 914, 98, 6, 470);
            var track = barRect.gameObject.AddComponent<Image>(); track.color = GameUiPalette.Alpha(GameUiPalette.Navy, .07f);
            var bar = barRect.gameObject.AddComponent<Scrollbar>();
            var sliding = Stretch("스크롤 이동 영역", barRect);
            var handle = Stretch("스크롤 손잡이", sliding).gameObject.AddComponent<Image>();
            handle.sprite = roundedSprite; handle.type = Image.Type.Sliced;
            handle.color = GameUiPalette.Alpha(GameUiPalette.Navy, .32f);
            bar.direction = Scrollbar.Direction.BottomToTop;
            bar.handleRect = handle.rectTransform; bar.targetGraphic = handle;
            bar.transition = Selectable.Transition.None;
            scroll.verticalScrollbar = bar;
            scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;
        }

        public void Show()
        {
            if (!built || IsOpen) return;
            gameObject.SetActive(true); IsOpen = true; IsClosing = false;
            playback.Open();
            Refresh();
            group.interactable = group.blocksRaycasts = true;
            if (fade != null) StopCoroutine(fade);
            fade = StartCoroutine(FadeIn());
        }

        IEnumerator FadeIn()
        {
            float started = Time.unscaledTime;
            while (Time.unscaledTime - started < .22f)
            {
                group.alpha = Mathf.Clamp01((Time.unscaledTime - started) / .22f);
                yield return null;
            }
            group.alpha = 1; fade = null;
        }

        public void Hide()
        {
            if (!built || !IsOpen) return;
            IsOpen = false; IsClosing = false;
            if (fade != null) { StopCoroutine(fade); fade = null; }
            playback.Close();
            group.alpha = 0; group.interactable = group.blocksRaycasts = false;
            gameObject.SetActive(false);
        }

        public IEnumerator HideWithFade()
        {
            if (!built || !IsOpen || IsClosing) yield break;
            IsClosing = true;
            group.interactable = group.blocksRaycasts = false;
            if (fade != null) StopCoroutine(fade);
            fade = StartCoroutine(FadeOut());
            yield return playback.CloseWithFade();
            if (!IsOpen) yield break;
            IsOpen = false; IsClosing = false;
            if (fade != null) { StopCoroutine(fade); fade = null; }
            group.alpha = 0;
            gameObject.SetActive(false);
        }

        IEnumerator FadeOut()
        {
            float started = Time.unscaledTime, initial = group.alpha;
            while (Time.unscaledTime - started < .22f)
            {
                group.alpha = Mathf.Lerp(initial, 0, Mathf.Clamp01((Time.unscaledTime - started) / .22f));
                yield return null;
            }
            group.alpha = 0; fade = null;
        }

        public void PlayDirect(string id)
        {
            var track = catalog.Find(id);
            if (track == null || !track.IsUnlocked) return;
            playback.Mode = MusicRoomPlayback.PlayMode.Single;
            playback.Play(id);
            Refresh();
        }

        public void ToggleSelection(string id)
        {
            var track = catalog.Find(id);
            if (track == null || !track.IsUnlocked) return;
            if (!selected.Add(id)) selected.Remove(id);
            UpdateSelection();
        }

        public void SelectAll()
        {
            foreach (var track in catalog.tracks) if (track.IsUnlocked) selected.Add(track.id);
            UpdateSelection();
        }

        public void ClearSelection() { selected.Clear(); UpdateSelection(); }

        void UpdateSelection()
        {
            playback.SetSelection(catalog.tracks.Where(track => selected.Contains(track.id)).Select(track => track.id));
            if (playback.Mode == MusicRoomPlayback.PlayMode.Selection && selected.Count == 0) playback.Stop();
            Refresh();
        }

        void TogglePlay()
        {
            playback.TogglePause();
        }

        void SetMode(MusicRoomPlayback.PlayMode mode)
        {
            if (playback.Mode != mode && mode == MusicRoomPlayback.PlayMode.Selection &&
                playback.CurrentTrack != null && !selected.Contains(playback.CurrentTrack.id)) playback.Stop();
            playback.Mode = mode;
            Refresh();
        }

        void CycleRepeat()
        {
            playback.Repeat = playback.Repeat == MusicRoomPlayback.RepeatMode.Off ? MusicRoomPlayback.RepeatMode.All :
                playback.Repeat == MusicRoomPlayback.RepeatMode.All ? MusicRoomPlayback.RepeatMode.One : MusicRoomPlayback.RepeatMode.Off;
            Refresh();
        }

        void Refresh()
        {
            if (!built || currentTitle == null || playback == null) return;
            var track = playback.CurrentTrack;
            currentTitle.text = track != null ? track.title : "음악을 선택해 주세요";
            currentCategory.text = track != null ? track.category : "열린 곡을 목록에서 선택할 수 있습니다.";
            status.text = playback.Status;
            int available = catalog != null && catalog.tracks != null ? catalog.tracks.Count(item => item.IsUnlocked) : 0;
            unlockedCount.text = available + " / " + rows.Count + "곡 발견";
            selectedCount.text = selected.Count + "곡 선택";
            listModeLabel.text = "선택 목록 (" + selected.Count + ")";
            listModeButton.interactable = selected.Count > 0;
            StyleSelected(singleModeButton, playback.Mode == MusicRoomPlayback.PlayMode.Single);
            StyleSelected(listModeButton, playback.Mode == MusicRoomPlayback.PlayMode.Selection);
            repeatLabel.text = playback.Repeat == MusicRoomPlayback.RepeatMode.Off ? "반복 끔" :
                playback.Repeat == MusicRoomPlayback.RepeatMode.One ? "한 곡 반복" : "전체 반복";
            StyleSelected(repeatButton, playback.Repeat != MusicRoomPlayback.RepeatMode.Off);
            bool playable = playback.Mode == MusicRoomPlayback.PlayMode.Selection ? selected.Count > 0 : available > 0;
            playButton.interactable = playable && !playback.IsLoading;
            stopButton.interactable = playback.IsLoading || playback.IsPlaying || playback.IsPaused || playback.PositionSeconds > 0;
            previousButton.interactable = nextButton.interactable = playable && !playback.IsLoading;
            allButton.interactable = available > 0;
            clearButton.interactable = selected.Count > 0;
            volume.SetValueWithoutNotify(playback.Volume);
            foreach (var row in rows)
            {
                bool unlocked = row.track.IsUnlocked;
                bool current = track != null && track.id == row.track.id;
                row.play.interactable = row.check.interactable = unlocked;
                row.paper.color = Color.white;
                var rowColors = row.play.colors;
                rowColors.normalColor = rowColors.selectedColor = current ? Color.Lerp(Color.white, GameUiPalette.Blue, .12f) :
                    GameUiPalette.Alpha(Color.white, .68f);
                rowColors.highlightedColor = rowColors.pressedColor = GameUiPalette.Blue;
                rowColors.disabledColor = new Color(.87f, .89f, .92f, .48f);
                row.play.colors = rowColors;
                row.title.color = unlocked ? GameUiPalette.Navy : GameUiPalette.Alpha(GameUiPalette.Navy, .48f);
                row.category.color = unlocked ? Muted : GameUiPalette.Alpha(GameUiPalette.Navy, .36f);
                row.state.text = !unlocked ? "미발견" : current ? (playback.IsLoading ? "불러오는 중" :
                    playback.IsPlaying ? "재생 중" : playback.IsPaused ? "일시정지" : "선택됨") : "";
                row.state.color = unlocked ? GameUiPalette.Blue : Muted;
                row.mark.Shape = !unlocked ? MusicRoomIcon.Kind.Lock : selected.Contains(row.track.id) ?
                    MusicRoomIcon.Kind.Checked : MusicRoomIcon.Kind.Checkbox;
                row.mark.color = unlocked ? selected.Contains(row.track.id) ? GameUiPalette.Blue :
                    GameUiPalette.Navy : GameUiPalette.Alpha(GameUiPalette.Navy, .36f);
            }
            UpdateProgress();
        }

        void Update()
        {
            if (!IsOpen || IsClosing) return;
            UpdateProgress();
            if (disc != null && playback.IsPlaying) disc.Rotate(0, 0, -18 * Time.unscaledDeltaTime);
#if ENABLE_INPUT_SYSTEM
            var keyboard = UnityEngine.InputSystem.Keyboard.current;
            if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame) close?.Invoke();
#elif ENABLE_LEGACY_INPUT_MANAGER
            if (Input.GetKeyDown(KeyCode.Escape)) close?.Invoke();
#endif
        }

        void UpdateProgress()
        {
            if (playback == null || progress == null) return;
            progress.interactable = !playback.IsLoading && playback.DurationSeconds > 0;
            progress.SetValueWithoutNotify(playback.DurationSeconds > 0 ? playback.PositionSeconds / playback.DurationSeconds : 0);
            time.text = Clock(playback.PositionSeconds); duration.text = Clock(playback.DurationSeconds);
            playIcon.Shape = playback.IsPlaying ? MusicRoomIcon.Kind.Pause : MusicRoomIcon.Kind.Play;
        }

        static string Clock(float seconds)
        {
            int value = Mathf.Max(0, Mathf.FloorToInt(seconds));
            return (value / 60) + ":" + (value % 60).ToString("00");
        }

        void StyleSelected(Button button, bool active)
        {
            button.GetComponent<Image>().color = Color.white;
            var colors = button.colors;
            colors.normalColor = colors.selectedColor = active ? GameUiPalette.Navy : Color.white;
            colors.highlightedColor = colors.pressedColor = GameUiPalette.Blue;
            button.colors = colors;
            button.GetComponentInChildren<Text>().color = active && button.interactable ? Color.white : GameUiPalette.Navy;
        }

        void OnDestroy()
        {
            MusicRoomCatalog.HeardChanged -= Refresh;
            if (playback != null) { playback.Changed -= Refresh; playback.Close(); }
            if (roundedSprite != null) Destroy(roundedSprite);
            if (roundedTexture != null) Destroy(roundedTexture);
        }

        static Color Muted => GameUiPalette.Alpha(GameUiPalette.Navy, .66f);

        RectTransform Fixed(string name, Transform parent, float x, float y, float width, float height)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false); rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.zero;
            rect.anchoredPosition = new Vector2(x, y); rect.sizeDelta = new Vector2(width, height);
            return rect;
        }

        RectTransform Stretch(string name, Transform parent)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false); rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero; return rect;
        }

        RectTransform Panel(string name, Transform parent, float x, float y, float width, float height)
        {
            var rect = Fixed(name, parent, x, y, width, height);
            var image = rect.gameObject.AddComponent<Image>(); image.sprite = roundedSprite; image.type = Image.Type.Sliced;
            image.color = new Color(1, 1, 1, .94f); return rect;
        }

        Text Label(string name, string value, Transform parent, float x, float y, float width, float height,
            int size, Color color, TextAnchor anchor = TextAnchor.MiddleLeft, bool bold = false)
        {
            var text = Fixed(name, parent, x, y, width, height).gameObject.AddComponent<Text>();
            text.font = font; text.text = value; text.fontSize = size; text.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            text.color = color; text.alignment = anchor; text.raycastTarget = false;
            text.horizontalOverflow = HorizontalWrapMode.Wrap; text.verticalOverflow = VerticalWrapMode.Truncate;
            return text;
        }

        Button CaptionButton(string name, string value, Transform parent, float x, float y, float width, float height,
            UnityAction action, int size = 23)
        {
            var rect = Fixed(name, parent, x, y, width, height);
            var image = rect.gameObject.AddComponent<Image>(); image.sprite = roundedSprite; image.type = Image.Type.Sliced;
            image.color = Color.white;
            var button = rect.gameObject.AddComponent<Button>(); button.targetGraphic = image;
            var colors = button.colors; colors.normalColor = colors.selectedColor = Color.white;
            colors.highlightedColor = colors.pressedColor = GameUiPalette.Blue;
            colors.disabledColor = new Color(1, 1, 1, .55f); colors.fadeDuration = .12f; button.colors = colors;
            var navigation = button.navigation; navigation.mode = Navigation.Mode.None; button.navigation = navigation;
            button.onClick.AddListener(action);
            Label("버튼 글씨", value, rect, 8, 0, width - 16, height, size, GameUiPalette.Navy, TextAnchor.MiddleCenter);
            rect.gameObject.AddComponent<FlowButtonPressFeedback>();
            return button;
        }

        Button IconButton(string name, MusicRoomIcon.Kind shape, Transform parent, float x, float y, float side,
            UnityAction action, bool primary = false)
        {
            var button = CaptionButton(name, "", parent, x, y, side, side, action);
            if (primary)
            {
                var colors = button.colors;
                colors.normalColor = colors.selectedColor = GameUiPalette.Blue;
                colors.highlightedColor = colors.pressedColor = GameUiPalette.Navy;
                colors.disabledColor = GameUiPalette.Alpha(GameUiPalette.Navy, .25f);
                button.colors = colors;
            }
            Icon("아이콘 · " + name, shape, button.transform, side * .25f, side * .25f, side * .5f,
                primary ? Color.white : GameUiPalette.Navy);
            return button;
        }

        void Icon(string name, MusicRoomIcon.Kind shape, Transform parent, float x, float y, float side, Color color)
        {
            var root = Fixed(name, parent, x, y, side, side).gameObject;
            root.AddComponent<CanvasRenderer>();
            var icon = root.AddComponent<MusicRoomIcon>();
            icon.Shape = shape; icon.color = color; icon.raycastTarget = false;
        }

        void Line(string name, Transform parent, float x, float y, float width, float height)
        {
            var image = Fixed(name, parent, x, y, width, height).gameObject.AddComponent<Image>();
            image.color = GameUiPalette.Alpha(GameUiPalette.Navy, .14f); image.raycastTarget = false;
        }

        Slider SliderControl(string name, Transform parent, float x, float y, float width, float height, Color fillColor, float value)
        {
            var rect = Fixed(name, parent, x, y, width, height);
            var hit = rect.gameObject.AddComponent<Image>(); hit.color = Color.clear;
            var background = Stretch("게이지 배경", rect).gameObject.AddComponent<Image>();
            background.sprite = roundedSprite; background.type = Image.Type.Sliced;
            background.color = GameUiPalette.Alpha(GameUiPalette.Navy, .12f);
            var fill = Stretch("게이지", rect).gameObject.AddComponent<Image>(); fill.sprite = roundedSprite;
            fill.type = Image.Type.Sliced; fill.color = fillColor;
            var handleArea = Stretch("손잡이 이동 영역", rect);
            // Slider.UpdateVisuals stretches the non-travel axis. A zero-height container
            // at the track's center keeps the thumb centered and its authored height intact.
            handleArea.anchorMin = new Vector2(0, .5f); handleArea.anchorMax = new Vector2(1, .5f);
            handleArea.sizeDelta = Vector2.zero; handleArea.anchoredPosition = Vector2.zero;
            var handle = Fixed("손잡이", handleArea, 0, 0, height + 10, height + 10).gameObject.AddComponent<Image>();
            handle.rectTransform.pivot = Vector2.one * .5f;
            handle.rectTransform.anchorMin = handle.rectTransform.anchorMax = Vector2.one * .5f;
            handle.rectTransform.anchoredPosition = Vector2.zero;
            handle.sprite = roundedSprite; handle.type = Image.Type.Sliced; handle.color = fillColor;
            var slider = rect.gameObject.AddComponent<Slider>(); slider.fillRect = fill.rectTransform;
            slider.handleRect = handle.rectTransform; slider.targetGraphic = handle;
            slider.direction = Slider.Direction.LeftToRight; slider.transition = Selectable.Transition.None;
            slider.SetValueWithoutNotify(value); return slider;
        }
    }
}
