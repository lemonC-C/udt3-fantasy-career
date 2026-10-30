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

        public CoreEventRunner Runner => runner;
        public int CurrentLineIndex => lineIndex;
        public int CurrentLineCount => variant?.Lines?.Count ?? 0;
        public string CurrentText => resolvedText;
        public string CurrentDisplayRole => CurrentLine?.DisplayRole ?? "";
        public bool IsTextComplete => shownElements >= textElements.Length;
        public int DrawCount { get; private set; }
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
            bool held = false;
            var touch = Touchscreen.current?.primaryTouch;
            bool touched = touch != null && touch.press.isPressed;
            if (Application.isFocused)
                held = touched || Mouse.current != null && Mouse.current.leftButton.isPressed;
            Vector2 pointer = touched ? touch.position.ReadValue() : Mouse.current == null ?
                new Vector2(-1, -1) : Mouse.current.position.ReadValue();
            held &= pointer.x >= 0 && pointer.y >= 0 && pointer.x < Screen.width && pointer.y < Screen.height;
            if (held && !wasHeld) { downIdentity = textIdentity; downWasComplete = IsTextComplete; }
            StepTextReveal(Mathf.Min(Time.unscaledDeltaTime, .1f), held);
            if (!held && wasHeld && downWasComplete && downIdentity == textIdentity)
                TryAdvancePresentation();
            wasHeld = held;
            if (Keyboard.current?.f2Key.wasPressedThisFrame == true) diagnostics = !diagnostics;
            if (node.NodeType.Value == CoreNodeTypeIds.Scene && CurrentLine == null &&
                Time.realtimeSinceStartupAsDouble - silentSince >= (node.SceneCueIds.Count > 0 ? .8 : .05))
                runner.AdvanceToNextNode();
        }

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

        private GUIStyle Style(int size, GameTextRole role, TextAnchor anchor = TextAnchor.UpperLeft)
        {
            var result = typography == null ? new GUIStyle(GUI.skin.label) : typography.CreateStyle(GUI.skin.label, role);
            result.fontSize = size;
            result.wordWrap = true;
            result.alignment = anchor;
            result.normal.textColor = new Color32(46, 57, 52, 255);
            return result;
        }

        private void OnGUI()
        {
            if (!Sync()) return;
            if (Event.current.type == EventType.Repaint) DrawCount++;
            Matrix4x4 previousMatrix = GUI.matrix;
            Color previousColor = GUI.color;
            float scale = Mathf.Min(Screen.width / 1280f, Screen.height / 720f);
            Vector2 origin = new Vector2((Screen.width - 1280 * scale) / 2, (Screen.height - 720 * scale) / 2);
            try
            {
                GUI.matrix = Matrix4x4.TRS(origin, Quaternion.identity, new Vector3(scale, scale, 1));
                Fill(new Rect(-origin.x / scale, -origin.y / scale, Screen.width / scale, Screen.height / scale), new Color32(224, 232, 218, 255));
                Fill(new Rect(0, 385, 1280, 335), new Color32(202, 217, 196, 255));
                GUI.Label(new Rect(44, 24, 1060, 38), runner.CoreEvent.DisplayName, Style(26, GameTextRole.Title));
                GUI.Label(new Rect(1120, 29, 115, 28), "F2", Style(13, GameTextRole.Interface, TextAnchor.MiddleRight));
                var line = CurrentLine;
                if (line != null)
                {
                    bool spoken = IsDialogue(line);
                    bool showingChoices = IsChoiceNode(node) && ActionsReady();
                    if (IsPortraitVisible)
                    {
                        Fill(showingChoices ? new Rect(515, 90, 250, 160) : new Rect(515, 235, 250, 255), new Color32(247, 248, 241, 160));
                        GUI.Label(new Rect(530, showingChoices ? 140 : 318, 220, 55), CurrentSpeaker, Style(24, GameTextRole.Story, TextAnchor.MiddleCenter));
                    }
                    Rect panel = spoken ? new Rect(80, 505, 1120, 157) : new Rect(140, 248, 1000, 202);
                    Fill(panel, new Color32(254, 252, 245, 212));
                    if (spoken) GUI.Label(new Rect(panel.x + 24, panel.y + 14, panel.width - 48, 32), CurrentSpeaker, Style(20, GameTextRole.Story));
                    int visibleCount = Mathf.FloorToInt(shownElements);
                    string visible = visibleCount >= textElements.Length ? resolvedText : resolvedText.Substring(0, textElements[visibleCount]);
                    Rect body = spoken ? new Rect(panel.x + 24, panel.y + 54, panel.width - 48, 80) : new Rect(panel.x + 30, panel.y + 28, panel.width - 60, panel.height - 60);
                    var storyStyle = Style(23, GameTextRole.Story);
                    // Size against the entire line so wrapping and text size do
                    // not change as characters appear.
                    while (storyStyle.fontSize > 17 && storyStyle.CalcHeight(new GUIContent(resolvedText), body.width) > body.height)
                        storyStyle.fontSize--;
                    GUI.Label(body, visible, storyStyle);
                    if (IsTextComplete && (lineIndex + 1 < variant.Lines.Count || !IsChoiceNode(node) && node.NodeType.Value != CoreNodeTypeIds.Complete))
                        GUI.Label(new Rect(1090, 672, 110, 30), "다음", Style(17, GameTextRole.Interface, TextAnchor.MiddleRight));
                }
                else if (node.SceneCueIds.Count > 0)
                {
                    // Silent, temporary visual cue. No narration, tag, discovery, or state mutation.
                    float alpha = .18f + .2f * Mathf.Sin((float)(Time.realtimeSinceStartupAsDouble - silentSince) * 3);
                    Fill(new Rect(585, 318, 115, 10), new Color(.35f, .34f, .3f, alpha));
                    Fill(new Rect(610, 333, 63, 6), new Color(.45f, .44f, .4f, alpha));
                }
                if (ActionsReady()) DrawActions();
                if (diagnostics) GUI.Label(new Rect(44, 66, 1170, 62),
                    runner.CoreEvent.EventId.Value + " / " + node.NodeId.Value + " / " + node.NodeType.Value +
                    " / " + CurrentDisplayRole + " / " + (lineIndex + 1) + "/" + CurrentLineCount +
                    " / Save " + runner.RunState.SaveVersion, Style(13, GameTextRole.Interface));
            }
            finally { GUI.matrix = previousMatrix; GUI.color = previousColor; }
        }

        private void DrawActions()
        {
            var buttonStyle = typography.CreateStyle(GUI.skin.button, GameTextRole.Story);
            buttonStyle.fontSize = 21;
            buttonStyle.wordWrap = true;
            buttonStyle.padding = new RectOffset(16, 16, 12, 12);
            string type = node.NodeType.Value;
            float top = CurrentLine == null ? 330 : IsDialogue(CurrentLine) ? 282 : 474;
            if (type == CoreNodeTypeIds.ResponsibilityChoice)
            {
                var choices = runner.CoreEvent.FindResponsibilityChoiceSet(node.ChoiceSetId.Value);
                if (choices == null) return;
                for (int i = 0; i < choices.Options.Count; i++)
                {
                    var option = choices.Options[i];
                    if (GUI.Button(new Rect(120 + i % 2 * 530, top + i / 2 * 104, 510, 94),
                        PresentationTextResolver.Resolve(runner.CoreEvent, option.ChoiceId.Value), buttonStyle)) TrySelectResponsibility(option.BranchId);
                }
            }
            else if (type == CoreNodeTypeIds.StyleChoice)
            {
                var styles = runner.CoreEvent.FindStyleChoiceSet(node.ChoiceSetId.Value);
                if (styles == null) return;
                if (GUI.Button(new Rect(120, top, 510, 128), PresentationTextResolver.Resolve(runner.CoreEvent, styles.OptionLeft.ChoiceId.Value), buttonStyle)) TrySelectStyle(true);
                if (GUI.Button(new Rect(650, top, 510, 128), PresentationTextResolver.Resolve(runner.CoreEvent, styles.OptionRight.ChoiceId.Value), buttonStyle)) TrySelectStyle(false);
            }
            else if (CoreNodeTypeIds.RequiresStatResolution(type))
            {
                var gate = node.ConditionRoutes.Count == 1 ? runner.CoreEvent.FindStatGate(node.ConditionRoutes[0].Value) : null;
                if (gate == null || !runner.RunState.PlayerState.TryGetStatValue(gate.StatId.Value, out int current)) return;
                string actionText = PresentationTextResolver.Resolve(runner.CoreEvent, gate.GateId.Value);
                bool before = GUI.enabled;
                GUI.enabled = before && current >= gate.RequiredValue;
                if (GUI.Button(new Rect(120, top, 510, 128), actionText, buttonStyle)) TryResolveStatGate(true);
                GUI.enabled = before;
                if (GUI.Button(new Rect(650, top, 510, 128), PresentationTextResolver.Resolve(runner.CoreEvent, gate.LockedNextNodeId.Value, "계속"), buttonStyle)) TryResolveStatGate(false);
            }
            else if (type == CoreNodeTypeIds.Complete && runner.RunState.EventStates.IsCompleted(runner.CoreEvent.EventId.Value))
            {
                if (GUI.Button(new Rect(460, 588, 360, 66), "계속", buttonStyle) && completed != null) callbackQueued = true;
            }
        }

        private static void Fill(Rect rect, Color color)
        {
            Color before = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = before;
        }
    }
}
