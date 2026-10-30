using System;
using System.Globalization;
using UnityEngine;
using UnityEngine.InputSystem;
using UDT3.Core;
using UDT3.Runtime;

namespace UDT3.UI
{
    /// <summary>Generic Core presentation. Decisions and all saved effects remain in the runner.</summary>
    public sealed class CorePresentationView : MonoBehaviour
    {
        [SerializeField] private GameTypography typography;
        [SerializeField, Min(1)] private float charactersPerSecond = 28;
        [SerializeField, Min(1)] private float heldSpeedMultiplier = 4;
        private CoreEventRunner runner;
        private Action completed;
        private string cursorIdentity = "", textIdentity = "", resolvedText = "";
        private int lineIndex;
        private int[] textElements = Array.Empty<int>();
        private float shownElements, heldSeconds;
        private double silentSince;
        private bool wasHeld, downWasComplete, diagnostics, callbackQueued;
        private string downIdentity;
        private DialoguePresentationVariant variant;
        private CoreNode node;
        private GameGuiTheme theme;
        private Vector2 viewSize;
        private double entryStarted;
        private const float EntryFadeDuration = .18f;

        public CoreEventRunner Runner => runner;
        public int CurrentLineIndex => lineIndex;
        public int CurrentLineCount => variant?.Lines?.Count ?? 0;
        public string CurrentText => resolvedText;
        public string CurrentDisplayRole => CurrentLine?.DisplayRole ?? "";
        public bool IsTextComplete => shownElements >= textElements.Length;
        public int DrawCount { get; private set; }
        public bool IsPresentedLayoutInsideSafeArea { get; private set; }
        public bool ArePresentedTextsFitting { get; private set; }
        public int LayoutElementCount { get; private set; }
        public string PresentedLayoutFailure { get; private set; } = "";
        public float PresentedScale { get; private set; }
        public Rect PresentedViewport { get; private set; }
        public bool IsEntryTransitionActive => Time.realtimeSinceStartupAsDouble - entryStarted < EntryFadeDuration;
        public bool IsPortraitVisible => CurrentLine != null && IsDialogue(CurrentLine) &&
            CurrentLine.SpeakerId.Value != "PLAYER";
        public string CurrentSpeaker => CurrentLine == null ? "" :
            DialogueTextTokenResolver.Resolve(CurrentLine.SpeakerLabel, runner.RunState);
        private DialoguePresentationLine CurrentLine => variant?.Lines != null &&
            lineIndex >= 0 && lineIndex < variant.Lines.Count ? variant.Lines[lineIndex] : null;

        public void BindRunner(CoreEventRunner source, GameTypography fonts, Action onCompleted = null)
        {
            runner = source != null ? source : throw new ArgumentNullException(nameof(source));
            typography = fonts != null ? fonts : throw new ArgumentNullException(nameof(fonts));
            typography.Validate();
            completed = onCompleted;
            cursorIdentity = textIdentity = "";
            lineIndex = 0;
            callbackQueued = wasHeld = false;
            entryStarted = Time.realtimeSinceStartupAsDouble;
            Sync();
        }

        private void Update()
        {
            if (callbackQueued)
            {
                callbackQueued = false;
                completed?.Invoke();
                return;
            }
            if (!Sync()) return;
            var touch = Touchscreen.current?.primaryTouch;
            bool touched = touch != null && touch.press.isPressed;
            bool physicalHeld = touched || Mouse.current != null && Mouse.current.leftButton.isPressed;
            Vector2 pointer = touched ? touch.position.ReadValue() : Mouse.current == null ?
                new Vector2(-1, -1) : Mouse.current.position.ReadValue();
            bool validPointer = Application.isFocused && pointer.x >= 0 && pointer.y >= 0 &&
                pointer.x < Screen.width && pointer.y < Screen.height;
            if (!validPointer) { downIdentity = null; downWasComplete = false; }
            if (physicalHeld && !wasHeld)
            { downIdentity = validPointer ? textIdentity : null; downWasComplete = validPointer && IsTextComplete; }
            StepTextReveal(Mathf.Min(Time.unscaledDeltaTime, .1f), physicalHeld && validPointer);
            // Leaving the Game view or losing focus cancels a press; neither is a release.
            if (!physicalHeld && wasHeld && validPointer && downWasComplete && downIdentity == textIdentity)
                TryAdvancePresentation();
            wasHeld = physicalHeld;
            if (Keyboard.current?.f2Key.wasPressedThisFrame == true) diagnostics = !diagnostics;
            if (CanAutoAdvanceSilentNode(node.NodeType.Value) && CurrentLine == null &&
                Time.realtimeSinceStartupAsDouble - silentSince >= (node.SceneCueIds.Count > 0 ? .8 : .05))
                runner.AdvanceToNextNode();
        }

        private static bool CanAutoAdvanceSilentNode(string type) =>
            type == CoreNodeTypeIds.Scene || type == CoreNodeTypeIds.Result ||
            type == CoreNodeTypeIds.Reconverge || type == CoreNodeTypeIds.StatActionBasic ||
            type == CoreNodeTypeIds.StatActionDeep || type == CoreNodeTypeIds.FinalePayoff;

        public void StepTextReveal(float deltaSeconds, bool held)
        {
            if (!Sync() || deltaSeconds < 0 || float.IsNaN(deltaSeconds) || float.IsInfinity(deltaSeconds)) return;
            heldSeconds = held ? heldSeconds + deltaSeconds : 0;
            float speed = Mathf.Max(1, charactersPerSecond) *
                (held && heldSeconds >= .25f ? Mathf.Max(1, heldSpeedMultiplier) : 1);
            shownElements = Mathf.Min(textElements.Length, shownElements + deltaSeconds * speed);
        }

        // Shared by pointer input and the graphical audit. A partial line cannot be skipped.
        public bool TryAdvancePresentation()
        {
            if (!Sync() || !IsTextComplete || CurrentLine == null) return false;
            if (lineIndex + 1 < variant.Lines.Count)
            {
                lineIndex++;
                textIdentity = "";
                Sync();
                return true;
            }
            if (IsChoiceNode(node)) return false;
            if (node.NodeType.Value == CoreNodeTypeIds.Complete) return false;
            return runner.AdvanceToNextNode();
        }

        public bool TrySelectResponsibility(string branch)
        { return ActionsReady() && node.NodeType.Value == CoreNodeTypeIds.ResponsibilityChoice && runner.SelectResponsibilityBranch(branch); }
        public bool TrySelectStyle(bool left)
        { return ActionsReady() && node.NodeType.Value == CoreNodeTypeIds.StyleChoice && runner.SelectStyleOption(left); }
        public bool TryResolveStatGate(bool take)
        { return ActionsReady() && CoreNodeTypeIds.RequiresStatResolution(node.NodeType.Value) &&
            (take ? runner.TakeCurrentStatGateOption() : runner.ContinueCurrentStatGate()); }
        private bool ActionsReady() => Sync() && IsTextComplete &&
            (CurrentLine == null || lineIndex + 1 == variant.Lines.Count);

        private bool Sync()
        {
            if (runner == null || runner.RunState == null || runner.CoreEvent == null) return false;
            node = runner.CoreEvent.FindNode(runner.RunState.CurrentNodeId.Value);
            if (node == null) return false;
            DialoguePresentationResolver.TryResolve(runner.CoreEvent, runner.RunState, node, out _, out variant);
            string nextCursor = runner.CoreEvent.EventId.Value + ":" + node.NodeId.Value + ":" +
                (variant?.VariantId.Value ?? "") + ":" + (variant?.ConditionKey.Value ?? "") + ":" + (variant?.ConditionValue ?? "");
            if (cursorIdentity != nextCursor)
            {
                cursorIdentity = nextCursor;
                lineIndex = 0;
                textIdentity = "";
                silentSince = Time.realtimeSinceStartupAsDouble;
                downIdentity = null;
            }
            int count = variant?.Lines?.Count ?? 0;
            lineIndex = count == 0 ? 0 : Mathf.Clamp(lineIndex, 0, count - 1);
            string nextText = cursorIdentity + ":" + lineIndex;
            if (textIdentity != nextText)
            {
                textIdentity = nextText;
                resolvedText = CurrentLine == null ? "" : DialogueTextTokenResolver.Resolve(CurrentLine.Text, runner.RunState);
                textElements = StringInfo.ParseCombiningCharacters(resolvedText);
                shownElements = heldSeconds = 0;
            }
            return true;
        }

        private static bool IsChoiceNode(CoreNode value) => value.NodeType.Value == CoreNodeTypeIds.ResponsibilityChoice ||
            value.NodeType.Value == CoreNodeTypeIds.StyleChoice || CoreNodeTypeIds.RequiresStatResolution(value.NodeType.Value);
        private static bool IsDialogue(DialoguePresentationLine line) => line.DisplayRole == "NPC_DIALOGUE" ||
            line.DisplayRole == "PLAYER_DIALOGUE" || line.DisplayRole == "SPOKEN_DIALOGUE" ||
            string.IsNullOrEmpty(line.DisplayRole) && !string.IsNullOrEmpty(line.SpeakerId.Value);

        private GUIStyle Style(int size, GameTextRole role, TextAnchor anchor = TextAnchor.MiddleLeft)
        {
            if (theme == null) theme = new GameGuiTheme(typography);
            return theme.Label(size, role, anchor);
        }

        private Rect TextPanel(bool spoken, bool choices)
        {
            float height = 150;
            float top = spoken ? viewSize.y - 174 : (viewSize.y - height) * .5f;
            if (!spoken && choices) top = Mathf.Min(top, ActionsFrame(false).y - height - 14);
            return new Rect(32, Mathf.Max(72, top), viewSize.x - 64, height);
        }

        private Rect ActionsFrame(bool spoken)
        {
            int rows = ResponsibilityRowCount();
            float rowHeight = node.NodeType.Value == CoreNodeTypeIds.ResponsibilityChoice ? 35 : 128;
            float gap = node.NodeType.Value == CoreNodeTypeIds.ResponsibilityChoice ? 6 : 10;
            float height = rows * rowHeight + (rows - 1) * gap + 24;
            float bottom = spoken ? viewSize.y - 188 : viewSize.y - 24;
            height = Mathf.Min(height, bottom - 84);
            return new Rect(48, bottom - height, viewSize.x - 96, height);
        }

        private int ResponsibilityRowCount()
        {
            if (node.NodeType.Value != CoreNodeTypeIds.ResponsibilityChoice) return 1;
            return Mathf.Max(1, runner.CoreEvent.FindResponsibilityChoiceSet(node.ChoiceSetId.Value)?.Options.Count ?? 1);
        }

        private void OnGUI()
        {
            if (!Sync()) return;
            if (theme == null) theme = new GameGuiTheme(typography);
            bool repaint = Event.current.type == EventType.Repaint;
            if (repaint)
            {
                DrawCount++; LayoutElementCount = 0;
                PresentedLayoutFailure = "";
                IsPresentedLayoutInsideSafeArea = ArePresentedTextsFitting = true;
            }
            Matrix4x4 previousMatrix = GUI.matrix; Color previousColor = GUI.color;
            try
            {
                GUI.matrix = Matrix4x4.identity; GUI.color = Color.white;
                Fill(new Rect(0, 0, Screen.width, Screen.height), Color.Lerp(GameGuiTheme.SceneColor, Color.black, .28f));
                Rect viewport = LifeLandscapeViewport.Resolve(Screen.width, Screen.height, Screen.safeArea,
                    out float scale, out viewSize);
                if (repaint) { PresentedViewport = viewport; PresentedScale = scale; }
                GUI.matrix = Matrix4x4.TRS(viewport.position, Quaternion.identity, new Vector3(scale, scale, 1));
                bool compactActor = IsPortraitVisible && IsChoiceNode(node) && ActionsReady() &&
                    ActionsFrame(true).y - 82 < 64;
                float titleInset = compactActor ? 154 : 32;
                DrawLabel(new Rect(titleInset, 20, viewSize.x - titleInset * 2, 44), runner.CoreEvent.DisplayName,
                    Style(29, GameTextRole.Title, TextAnchor.MiddleCenter));
                var line = CurrentLine;
                if (line != null)
                {
                    bool spoken = IsDialogue(line);
                    bool showingChoices = IsChoiceNode(node) && ActionsReady();
                    Rect panel = TextPanel(spoken, showingChoices);
                    if (IsPortraitVisible)
                    {
                        float ceiling = showingChoices ? ActionsFrame(true).y - 12 : panel.y - 16;
                        Rect portrait = new Rect(viewSize.x * .5f - 110, 70, 220,
                            Mathf.Clamp(ceiling - 70, 32, 400));
                        // Keep readable choices on short landscape windows; the speaker becomes a header badge.
                        if (ceiling - 70 < 64) portrait = new Rect(32, 22, 110, 38);
                        DrawPanel(portrait, theme.GlassPanel);
                        DrawLabel(portrait, CurrentSpeaker, Style(17, GameTextRole.Interface, TextAnchor.MiddleCenter));
                    }
                    DrawPanel(panel, theme.Panel);
                    if (spoken) DrawLabel(new Rect(panel.x + 20, panel.y + 12, panel.width - 40, 32),
                        CurrentSpeaker, Style(21, GameTextRole.Title));
                    int visibleCount = Mathf.FloorToInt(shownElements);
                    string visible = visibleCount >= textElements.Length ? resolvedText :
                        resolvedText.Substring(0, textElements[visibleCount]);
                    bool mayShowNext = lineIndex + 1 < variant.Lines.Count ||
                        !IsChoiceNode(node) && node.NodeType.Value != CoreNodeTypeIds.Complete;
                    float textY = panel.y + (spoken ? 44 : 22);
                    Rect body = new Rect(panel.x + 20, textY, panel.width - (mayShowNext ? 170 : 40),
                        panel.yMax - textY - 14);
                    // Fit the entire line and reserve the next hint while typing, keeping wrapping stable.
                    var story = FitStyle(body, resolvedText, Style(20, GameTextRole.Story), 17);
                    DrawLabel(body, visible, story, resolvedText);
                    if (IsTextComplete && mayShowNext) DrawLabel(new Rect(panel.xMax - 130, panel.yMax - 52, 110, 36),
                        "다음", Style(18, GameTextRole.Interface, TextAnchor.MiddleCenter));
                }
                else if (node.SceneCueIds.Count > 0)
                {
                    // A silent visual seed never creates narration or saved effects.
                    float alpha = .18f + .2f * Mathf.Sin((float)(Time.realtimeSinceStartupAsDouble - silentSince) * 3);
                    Fill(new Rect(viewSize.x * .5f - 57, viewSize.y * .5f - 12, 115, 10), new Color(.35f, .34f, .3f, alpha));
                    Fill(new Rect(viewSize.x * .5f - 31, viewSize.y * .5f + 3, 63, 6), new Color(.45f, .44f, .4f, alpha));
                }
                if (ActionsReady()) DrawActions();
                if (diagnostics) DrawLabel(new Rect(32, 66, viewSize.x - 64, 58),
                    runner.CoreEvent.EventId.Value + " / " + node.NodeId.Value + " / " + node.NodeType.Value +
                    " / " + CurrentDisplayRole + " / " + (lineIndex + 1) + "/" + CurrentLineCount +
                    " / Save " + runner.RunState.SaveVersion, Style(13, GameTextRole.Interface));
                // Entry only; lines, choices and activity results never restart a page fade.
                if (IsEntryTransitionActive)
                {
                    GUI.matrix = Matrix4x4.identity;
                    Fill(new Rect(0, 0, Screen.width, Screen.height),
                        new Color(0, 0, 0, 1 - Mathf.Clamp01((float)(Time.realtimeSinceStartupAsDouble - entryStarted) / EntryFadeDuration)));
                }
            }
            finally { GUI.matrix = previousMatrix; GUI.color = previousColor; }
        }

        private void DrawActions()
        {
            string type = node.NodeType.Value;
            if (IsChoiceNode(node))
            {
                bool spoken = CurrentLine != null && IsDialogue(CurrentLine);
                Rect frame = ActionsFrame(spoken);
                DrawPanel(frame, theme.Panel);
                bool responsibility = type == CoreNodeTypeIds.ResponsibilityChoice;
                int rows = ResponsibilityRowCount();
                float width = responsibility ? frame.width - 24 : (frame.width - 34) * .5f;
                float gap = responsibility ? 6 : 10;
                float height = (frame.height - 24 - (rows - 1) * gap) / rows;
                Rect OptionRect(int index) => new Rect(frame.x + 12 + (responsibility ? 0 : index % 2) * (width + 10),
                    frame.y + 12 + (responsibility ? index : index / 2) * (height + gap), width, height);
                if (type == CoreNodeTypeIds.ResponsibilityChoice)
                {
                    var choices = runner.CoreEvent.FindResponsibilityChoiceSet(node.ChoiceSetId.Value);
                    if (choices == null) return;
                    for (int i = 0; i < choices.Options.Count; i++)
                    {
                        var option = choices.Options[i];
                        if (DrawButton(OptionRect(i), PresentationTextResolver.Resolve(runner.CoreEvent, option.ChoiceId.Value), CompactResponsibilityStyle()))
                        { TrySelectResponsibility(option.BranchId); return; }
                    }
                }
                else if (type == CoreNodeTypeIds.StyleChoice)
                {
                    var styles = runner.CoreEvent.FindStyleChoiceSet(node.ChoiceSetId.Value);
                    if (styles == null) return;
                    if (DrawButton(OptionRect(0), PresentationTextResolver.Resolve(runner.CoreEvent, styles.OptionLeft.ChoiceId.Value), theme.Choice()))
                    { TrySelectStyle(true); return; }
                    if (DrawButton(OptionRect(1), PresentationTextResolver.Resolve(runner.CoreEvent, styles.OptionRight.ChoiceId.Value), theme.Choice()))
                        TrySelectStyle(false);
                }
                else
                {
                    var gate = node.ConditionRoutes.Count == 1 ? runner.CoreEvent.FindStatGate(node.ConditionRoutes[0].Value) : null;
                    if (gate == null || !runner.RunState.PlayerState.TryGetStatValue(gate.StatId.Value, out int current)) return;
                    bool before = GUI.enabled; GUI.enabled = before && current >= gate.RequiredValue;
                    bool take = DrawButton(OptionRect(0), PresentationTextResolver.Resolve(runner.CoreEvent, gate.GateId.Value), theme.Choice());
                    GUI.enabled = before;
                    if (take) { TryResolveStatGate(true); return; }
                    if (DrawButton(OptionRect(1), PresentationTextResolver.Resolve(runner.CoreEvent, gate.LockedNextNodeId.Value, "계속"), theme.Choice()))
                        TryResolveStatGate(false);
                }
            }
            else if (type == CoreNodeTypeIds.Complete && runner.RunState.EventStates.IsCompleted(runner.CoreEvent.EventId.Value))
            {
                if (DrawButton(new Rect(viewSize.x * .5f - 140, viewSize.y - 90, 280, 52),
                    "계속", theme.PrimaryButtonStyle) && completed != null) callbackQueued = true;
            }
        }

        private GUIStyle CompactResponsibilityStyle()
        {
            var style = theme.Choice(14);
            style.padding = new RectOffset(18, 18, 5, 5);
            return style;
        }

        private GUIStyle FitStyle(Rect rect, string text, GUIStyle basis, int minimum)
        {
            var style = new GUIStyle(basis);
            while (style.fontSize > minimum && style.CalcHeight(new GUIContent(text), rect.width) > rect.height)
                style.fontSize--;
            return style;
        }

        private void DrawLabel(Rect rect, string visible, GUIStyle style, string fullText = null)
        {
            Observe(rect, fullText ?? visible, style);
            GUI.Label(rect, visible, style);
        }

        private bool DrawButton(Rect rect, string text, GUIStyle basis)
        {
            var style = FitStyle(rect, text, basis, 17);
            Observe(rect, text, style);
            return theme.Button(rect, text, style);
        }

        private void DrawPanel(Rect rect, GUIStyle style)
        {
            Observe(rect, "", null);
            GUI.Box(rect, GUIContent.none, style);
        }

        private void Observe(Rect rect, string text, GUIStyle style)
        {
            if (Event.current.type != EventType.Repaint) return;
            LayoutElementCount++;
            Vector3 min = GUI.matrix.MultiplyPoint3x4(new Vector3(rect.xMin, rect.yMin));
            Vector3 max = GUI.matrix.MultiplyPoint3x4(new Vector3(rect.xMax, rect.yMax));
            Rect safe = Screen.safeArea;
            if (safe.width <= 0 || safe.height <= 0) safe = new Rect(0, 0, Screen.width, Screen.height);
            float safeTop = Screen.height - safe.yMax, safeBottom = Screen.height - safe.yMin;
            IsPresentedLayoutInsideSafeArea &= min.x >= safe.xMin - .5f && max.x <= safe.xMax + .5f &&
                min.y >= safeTop - .5f && max.y <= safeBottom + .5f;
            if (style != null && !string.IsNullOrEmpty(text))
            {
                float required = style.CalcHeight(new GUIContent(text), rect.width);
                bool fits = required <= rect.height + .5f;
                ArePresentedTextsFitting &= fits;
                if (!fits) PresentedLayoutFailure = "Rect:" + rect + " Font:" + style.fontSize +
                    " RequiredHeight:" + required + " Text:" + text;
            }
        }

        private void OnDisable() { theme?.Dispose(); theme = null; }
        private void OnDestroy() { theme?.Dispose(); theme = null; }

        private static void Fill(Rect rect, Color color)
        {
            Color before = GUI.color; GUI.color = color;
            GUI.DrawTexture(rect, Texture2D.whiteTexture); GUI.color = before;
        }
    }
}
