using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.InputSystem;
using UDT3.Core;
using UDT3.Runtime;

namespace UDT3.UI
{
    /// <summary>Generic Core presentation. Decisions and all saved effects remain in the runner.</summary>
    public sealed partial class CorePresentationView : MonoBehaviour
    {
        [SerializeField] private GameTypography typography;
        [SerializeField, Min(1)] private float charactersPerSecond = 28;
        [SerializeField, Min(1)] private float heldSpeedMultiplier = 4;
        private CoreEventRunner runner;
        private Action completed;
        private string cursorIdentity = "", textIdentity = "", resolvedText = "";
        private int lineIndex, groupEndIndex;
        private DialoguePresentationBlock presentationBlock;
        private int[] textElements = Array.Empty<int>();
        private float shownElements, heldSeconds;
        private double silentSince;
        private bool wasHeld, downWasComplete, diagnostics, callbackQueued;
        private string downIdentity;
        private DialoguePresentationVariant variant;
        private CoreNode node;
        private GameGuiTheme theme;
        private Vector2 viewSize;
        private static readonly DialogueSceneTiming FallbackSceneTiming = DialogueSceneTiming.Default();
        private DialogueSceneTiming SceneTiming => GetComponentInParent<FlowSceneController>()?.GetComponentInChildren<LifeSceneView>(true)?.ActiveLife?.TransitionSettings.dialogue ?? FallbackSceneTiming;
        private double entryStarted;
        private double exitStarted = -1;
        private bool exitBlackFramePresented, completionCallbackInvoked;
        private bool choicePopupOpen;
        private double choicePopupOpenedAt = -1;
        private const float ChoicePopupInputDelay = ChoicePopupPresentation.RevealDuration;
        private string lastReadText = "", lastReadSpeaker = "", lastReadEventId = "";
        private bool lastReadSpoken;
        private string retainedChoiceText = "", retainedChoiceSpeaker = "";
        private bool retainedChoiceSpoken;
        private Texture2D presentationBackground;
        public void SetPresentationBackground(Texture2D image) => presentationBackground = image;
        private Sprite backgroundSprite;
        private CommonDialoguePlayback authoredDialogue;
        private string SequenceKey(int index) => DialogueSequenceIdentity.ForCore(runner.CoreEvent,presentationBlock,variant,index);
        public void SetPresentationBackgroundSprite(Sprite image)=>backgroundSprite=image;
        public string CurrentNpcSpeakerId => IsPortraitVisible ?
            (UsesSequentialGroup ? SequentialActiveLine.SpeakerId.Value : CurrentLine.SpeakerId.Value) : "";

        public CoreEventRunner Runner => runner;
        public int CurrentLineIndex => lineIndex;
        public int CurrentGroupEndIndex => groupEndIndex;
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
        public string PresentedNodeId { get; private set; } = "";
        public int PresentedLineIndex { get; private set; }
        public bool IsEntryTransitionActive => exitStarted < 0 &&
            Time.realtimeSinceStartupAsDouble - entryStarted < SceneTiming.EntryDuration;
        public bool IsExitTransitionActive => exitStarted >= 0 && !completionCallbackInvoked;
        public bool IsSceneInteractionReady => runner != null && !callbackQueued && !completionCallbackInvoked && CurrentSceneFrame.CanInteract &&
            !(authoredDialogue!=null && authoredDialogue.Active && authoredDialogue.Presentation.IsPageTransitioning);
        public float PresentedSceneDimAlpha { get; private set; }
        public float PresentedSceneContentAlpha { get; private set; }
        public float PresentedSceneBlackAlpha { get; private set; }
        public Rect PresentedPortraitRect { get; private set; }
        public Rect PresentedNarrationPanelRect { get; private set; }
        public Rect PresentedDialoguePanelRect { get; private set; }
        public int PresentedNarrationLineCount { get; private set; }
        public int PresentedDialogueLineCount { get; private set; }
        public string PresentedDialogueSpeaker { get; private set; } = "";
        public bool IsChoicePopupOpen => choicePopupOpen;
        public bool IsChoicePopupReady => IsSceneInteractionReady && choicePopupOpen &&
            Time.realtimeSinceStartupAsDouble - choicePopupOpenedAt >= ChoicePopupInputDelay;
        public Rect ChoicePopupRect { get; private set; }
        public Rect PresentedRetainedPanelRect { get; private set; }
        public bool AreChoicePopupTextsFitting { get; private set; } = true;
        public string RetainedChoiceText => retainedChoiceText;
        private DialogueSceneFrame CurrentSceneFrame => exitStarted >= 0
            ? DialogueScenePresentation.Exit(Time.realtimeSinceStartupAsDouble - exitStarted, SceneTiming)
            : DialogueScenePresentation.Entry(Time.realtimeSinceStartupAsDouble - entryStarted, SceneTiming);
        public bool IsPortraitVisible => !choicePopupOpen &&
            (UsesSequentialGroup ? SequentialActiveLine != null && IsDialogue(SequentialActiveLine) && SequentialActiveLine.SpeakerId.Value != "PLAYER" :
            CurrentLine != null && IsDialogue(CurrentLine) && CurrentLine.SpeakerId.Value != "PLAYER");
        public string CurrentSpeaker => (UsesSequentialGroup ? SequentialActiveLine : CurrentLine) == null ? "" :
            DialogueTextTokenResolver.Resolve((UsesSequentialGroup ? SequentialActiveLine : CurrentLine).SpeakerLabel, runner.RunState);
        private DialoguePresentationLine CurrentLine => variant?.Lines != null &&
            lineIndex >= 0 && lineIndex < variant.Lines.Count ? variant.Lines[lineIndex] : null;

        public void BindRunner(CoreEventRunner source, GameTypography fonts, Action onCompleted = null)
        {
            runner = source != null ? source : throw new ArgumentNullException(nameof(source));
            typography = fonts != null ? fonts : throw new ArgumentNullException(nameof(fonts));
            typography.Validate();
            var eventBackground=EncounterBackgroundCatalog.Load()?.ForCore(runner.CoreEvent?.EventId.Value);
            if(eventBackground!=null){backgroundSprite=eventBackground;presentationBackground=eventBackground.texture;}
            completed = onCompleted;
            cursorIdentity = textIdentity = "";
            lineIndex = 0;
            callbackQueued = wasHeld = false;
            exitStarted = -1;
            exitBlackFramePresented = completionCallbackInvoked = false;
            ResetChoicePopup();
            lastReadText = lastReadSpeaker = lastReadEventId = "";
            lastReadSpoken = false;
            entryStarted = Time.realtimeSinceStartupAsDouble;
            Sync();
            authoredDialogue?.ResetContext();
        }

        private void Update()
        {
            if (callbackQueued)
            {
                // Let the final opaque black frame render before handing the screen back.
                if (exitBlackFramePresented &&
                    Time.realtimeSinceStartupAsDouble - exitStarted >= SceneTiming.ExitDuration)
                {
                    callbackQueued = false;
                    completionCallbackInvoked = true;
                    completed?.Invoke();
                }
                return;
            }
            if (completionCallbackInvoked) return;
            if (!Sync()) return;
            ConfirmPresentedSequentialPerformance();
            if (runner.UsesDeferredPerformance && node.NodeType.Value == CoreNodeTypeIds.Complete &&
                CurrentLine == null && runner.RunState.EventStates.IsCompleted(runner.CoreEvent.EventId.Value))
            {
                if (IsSceneInteractionReady) BeginSequentialExit();
                return;
            }
            if(authoredDialogue!=null && authoredDialogue.Active)return;
            if(IsSceneInteractionReady && CurrentLine!=null && !choicePopupOpen && !UsesSequentialGroup){
                if(authoredDialogue==null)authoredDialogue=gameObject.AddComponent<CommonDialoguePlayback>();
                authoredDialogue.PresentInHost=true;
                if(authoredDialogue.Present(SequenceKey(lineIndex),CurrentLine.Text,textIdentity,backgroundSprite,
                    GetComponentInParent<FlowSceneController>()?.npcMedia,()=>{
                        shownElements=textElements.Length;
                        // An explicit author omission is a completed presentation step, not a player's
                        // ability selection. Preserve the editor's existing skip semantics as well.
                        if(runner.UsesDeferredPerformance && groupEndIndex + 1 == variant.Lines.Count &&
                            DialogueSequenceManuscript.Find(SequenceKey(lineIndex),CurrentLine.Text)?.omitted==true)
                            sequentialFinalFrameNode=node.NodeId.Value;
                        AdvancePresentation(false);
                    },value=>DialogueTextTokenResolver.Resolve(value,runner.RunState),SceneTiming))return;
            }
            var touch = Touchscreen.current?.primaryTouch;
            bool touched = touch != null && touch.press.isPressed;
            bool physicalHeld = touched || Mouse.current != null && Mouse.current.leftButton.isPressed;
            Vector2 pointer = touched ? touch.position.ReadValue() : Mouse.current == null ?
                new Vector2(-1, -1) : Mouse.current.position.ReadValue();
            bool validPointer = Application.isFocused && pointer.x >= 0 && pointer.y >= 0 &&
                pointer.x < Screen.width && pointer.y < Screen.height;
            if (!IsSceneInteractionReady)
            {
                downIdentity = null; downWasComplete = false; heldSeconds = 0;
                wasHeld = physicalHeld;
                // Silent nodes also wait until the background entrance has finished.
                silentSince = Time.realtimeSinceStartupAsDouble;
                return;
            }
            // A silent decision follows a line already confirmed by the player.
            // Resume may restore only a unique authored predecessor; no new prompt is fabricated.
            if (IsChoiceNode(node) && CurrentLine == null && !choicePopupOpen) OpenChoicePopup();
            if (!validPointer) { downIdentity = null; downWasComplete = false; }
            if (physicalHeld && !wasHeld)
            { downIdentity = validPointer && !choicePopupOpen ? textIdentity : null; downWasComplete = validPointer && !choicePopupOpen && IsTextComplete; }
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
            if (!Sync() || !IsSceneInteractionReady || deltaSeconds < 0 || float.IsNaN(deltaSeconds) || float.IsInfinity(deltaSeconds)) return;
            heldSeconds = held ? heldSeconds + deltaSeconds : 0;
            float speed = Mathf.Max(1, charactersPerSecond) *
                (held && heldSeconds >= .25f ? Mathf.Max(1, heldSpeedMultiplier) : 1);
            shownElements = Mathf.Min(textElements.Length, shownElements + deltaSeconds * speed);
        }

        // Shared by pointer input and the graphical audit. A partial line cannot be skipped.
        public bool TryAdvancePresentation() => AdvancePresentation(true);
        private bool AdvancePresentation(bool playSound)
        {
            if(authoredDialogue!=null && authoredDialogue.Active)return false;
            if (!Sync() || !IsSceneInteractionReady || choicePopupOpen || !IsTextComplete) return false;
            if (runner.UsesDeferredPerformance && (variant?.Lines == null || groupEndIndex + 1 >= variant.Lines.Count) &&
                !ConfirmPresentedSequentialPerformance()) return false;
            if (CurrentLine == null) return IsChoiceNode(node) && OpenChoicePopup();
            RememberReadLine();
            if (groupEndIndex + 1 < variant.Lines.Count)
            {
                if(playSound)DialogueAdvanceAudio.Play();
                lineIndex = groupEndIndex + 1;
                textIdentity = "";
                Sync();
                return true;
            }
            if (IsChoiceNode(node)) {bool opened=OpenChoicePopup();if(opened && playSound)DialogueAdvanceAudio.Play();return opened;}
            if (node.NodeType.Value == CoreNodeTypeIds.Complete)
                return runner.UsesDeferredPerformance && BeginSequentialExit();
            bool advanced=runner.AdvanceToNextNode();if(advanced && playSound)DialogueAdvanceAudio.Play();return advanced;
        }

        public bool TrySelectResponsibility(string branch)
        { return ActionsReady() && node.NodeType.Value == CoreNodeTypeIds.ResponsibilityChoice && CompleteChoiceSelection(runner.SelectResponsibilityBranch(branch)); }
        public bool TrySelectStyle(bool left)
        { return ActionsReady() && node.NodeType.Value == CoreNodeTypeIds.StyleChoice && CompleteChoiceSelection(runner.SelectStyleOption(left)); }
        public bool TryResolveStatGate(bool take)
        { return ActionsReady() && CoreNodeTypeIds.RequiresStatResolution(node.NodeType.Value) &&
            CompleteChoiceSelection(take ? runner.TakeCurrentStatGateOption() : runner.ContinueCurrentStatGate()); }
        private bool CompleteChoiceSelection(bool selected)
        { if (selected) Sync(); return selected; }
        private bool ActionsReady() => (authoredDialogue==null || !authoredDialogue.Active) && ActionsVisible() && IsChoicePopupReady;
        private bool ActionsVisible() => Sync() && IsTextComplete &&
            (CurrentLine == null || groupEndIndex + 1 == variant.Lines.Count);

        private bool Sync()
        {
            if (runner == null || runner.RunState == null || runner.CoreEvent == null) return false;
            node = runner.CoreEvent.FindNode(runner.RunState.CurrentNodeId.Value);
            if (node == null) return false;
            DialoguePresentationResolver.TryResolve(runner.CoreEvent, runner.RunState, node, out presentationBlock, out variant);
            string nextCursor = runner.CoreEvent.EventId.Value + ":" + node.NodeId.Value + ":" +
                (variant?.VariantId.Value ?? "") + ":" + (variant?.ConditionKey.Value ?? "") + ":" + (variant?.ConditionValue ?? "");
            if (cursorIdentity != nextCursor)
            {
                cursorIdentity = nextCursor;
                lineIndex = 0;
                textIdentity = "";
                silentSince = Time.realtimeSinceStartupAsDouble;
                downIdentity = null;
                ResetChoicePopup();
                sequentialFinalFrameNode = "";
            }
            int count = variant?.Lines?.Count ?? 0;
            lineIndex = count == 0 ? 0 : Mathf.Clamp(lineIndex, 0, count - 1);
            string nextText = cursorIdentity + ":" + lineIndex;
            if (textIdentity != nextText)
            {
                textIdentity = nextText;
                resolvedText = CurrentLine == null ? "" : DialogueTextTokenResolver.Resolve(CurrentLine.Text, runner.RunState);
                groupEndIndex = lineIndex;
                if (UsesSequentialGroup)
                {
                    // Narration may share a screen only with adjacent narration.
                    // Every spoken source line owns its own screen, including the same speaker twice.
                    if (!IsDialogue(CurrentLine))
                        while (groupEndIndex + 1 < count && !IsDialogue(variant.Lines[groupEndIndex + 1]))
                            groupEndIndex++;
                    var texts = new List<string>();
                    for (int index = lineIndex; index <= groupEndIndex; index++)
                        texts.Add(DialogueTextTokenResolver.Resolve(variant.Lines[index].Text, runner.RunState));
                    resolvedText = string.Join("\n", texts);
                }
                else if (presentationBlock != null && presentationBlock.AllowNarrationGrouping && CurrentLine != null &&
                    !IsDialogue(CurrentLine) && !IsChoiceNode(node) && node.SceneCueIds.Count == 0 && DialogueSequenceManuscript.Find(SequenceKey(lineIndex),CurrentLine.Text)==null)
                {
                    while (groupEndIndex + 1 < count && groupEndIndex - lineIndex < 2)
                    {
                        var next = variant.Lines[groupEndIndex + 1];
                        if(DialogueSequenceManuscript.Find(SequenceKey(groupEndIndex+1),next.Text)!=null)break;
                        if (IsDialogue(next) || next.DisplayRole != CurrentLine.DisplayRole) break;
                        string addition = DialogueTextTokenResolver.Resolve(next.Text, runner.RunState);
                        if (resolvedText.Length + addition.Length + 1 > 160) break;
                        resolvedText += "\n" + addition;
                        groupEndIndex++;
                    }
                }
                textElements = StringInfo.ParseCombiningCharacters(resolvedText);
                shownElements = heldSeconds = 0;
                sequentialFinalFrameNode = "";
                if (CurrentLine == null && IsChoiceNode(node)) RestoreChoiceContext();
            }
            return true;
        }

        private void ResetChoicePopup()
        {
            choicePopupOpen = false; choicePopupOpenedAt = -1;
            retainedChoiceText = retainedChoiceSpeaker = ""; retainedChoiceSpoken = false;
            ChoicePopupRect = Rect.zero; AreChoicePopupTextsFitting = true;
        }

        private void RememberReadLine()
        {
            if (CurrentLine == null || !IsTextComplete || string.IsNullOrEmpty(resolvedText)) return;
            lastReadText = resolvedText; lastReadSpeaker = CurrentSpeaker;
            lastReadSpoken = IsDialogue(CurrentLine); lastReadEventId = runner.CoreEvent.EventId.Value;
            if(authoredDialogue!=null && authoredDialogue.Completed(textIdentity)){
                lastReadText=authoredDialogue.LastText;lastReadSpeaker=authoredDialogue.LastSpeaker;lastReadSpoken=authoredDialogue.LastDialogue;
            }
        }

        private bool OpenChoicePopup()
        {
            if (!Sync() || !IsChoiceNode(node) || !IsSceneInteractionReady || choicePopupOpen || !ActionsVisible()) return false;
            if (CurrentLine != null)
            {
                RememberReadLine();
                retainedChoiceText = lastReadText; retainedChoiceSpeaker = lastReadSpeaker;
                retainedChoiceSpoken = lastReadSpoken;
            }
            choicePopupOpen = true; choicePopupOpenedAt = Time.realtimeSinceStartupAsDouble;
            downIdentity = null; downWasComplete = false; heldSeconds = 0;
            return true;
        }

        private void RestoreChoiceContext()
        {
            if (lastReadEventId == runner.CoreEvent.EventId.Value && !string.IsNullOrEmpty(lastReadText))
            {
                retainedChoiceText = lastReadText; retainedChoiceSpeaker = lastReadSpeaker;
                retainedChoiceSpoken = lastReadSpoken;
                return;
            }
            // Read only a unique incoming chain, never select an arbitrary branch or fire its operations.
            var seen = new HashSet<string>(StringComparer.Ordinal) { node.NodeId.Value };
            string target = node.NodeId.Value;
            while (seen.Count <= runner.CoreEvent.Nodes.Count)
            {
                CoreNode predecessor = null;
                foreach (CoreNode candidate in runner.CoreEvent.Nodes)
                {
                    if (candidate == null || !HasPresentationEdge(candidate, target)) continue;
                    if (predecessor != null) return;
                    predecessor = candidate;
                }
                if (predecessor == null || !seen.Add(predecessor.NodeId.Value)) return;
                if (DialoguePresentationResolver.TryResolve(runner.CoreEvent, runner.RunState, predecessor,
                    out var previousBlock, out DialoguePresentationVariant previous) && previous.Lines.Count > 0)
                {
                    DialoguePresentationLine line = previous.Lines[previous.Lines.Count - 1];
                    if (line == null) return;
                    retainedChoiceText = DialogueTextTokenResolver.Resolve(line.Text, runner.RunState);
                    retainedChoiceSpeaker = DialogueTextTokenResolver.Resolve(line.SpeakerLabel, runner.RunState);
                    retainedChoiceSpoken = IsDialogue(line);
                    var authored=DialogueSequenceManuscript.Find("core:"+runner.CoreEvent.EventId.Value+":"+previousBlock.SourceNodeId.Value+":"+previous.VariantId.Value+":"+(previous.Lines.Count-1),line.Text);
                    if(authored!=null && authored.omitted){retainedChoiceText=retainedChoiceSpeaker="";retainedChoiceSpoken=false;return;}
                    if(authored!=null && authored.pages.Length>0){var page=authored.pages[authored.pages.Length-1];
                        retainedChoiceText=DialogueTextTokenResolver.Resolve(page.TextThroughReading(page.ReadingCount-1),runner.RunState);
                        retainedChoiceSpeaker=DialogueTextTokenResolver.Resolve(page.speaker,runner.RunState);retainedChoiceSpoken=page.dialogue;
                    }
                    return;
                }
                target = predecessor.NodeId.Value;
            }
        }

        private bool HasPresentationEdge(CoreNode candidate, string target)
        {
            if (candidate.NextNodeId.Value == target) return true;
            if (candidate.NodeType.Value == CoreNodeTypeIds.ResponsibilityChoice)
            {
                var choices = runner.CoreEvent.FindResponsibilityChoiceSet(candidate.ChoiceSetId.Value);
                if (choices?.Options != null)
                    foreach (var option in choices.Options) if (option?.NextNodeId.Value == target) return true;
            }
            if (candidate.NodeType.Value == CoreNodeTypeIds.StyleChoice)
            {
                var choices = runner.CoreEvent.FindStyleChoiceSet(candidate.ChoiceSetId.Value);
                if (choices?.OptionLeft?.NextNodeId.Value == target || choices?.OptionRight?.NextNodeId.Value == target) return true;
            }
            if (CoreNodeTypeIds.RequiresStatResolution(candidate.NodeType.Value))
                foreach (StableId gateId in candidate.ConditionRoutes)
                {
                    var gate = runner.CoreEvent.FindStatGate(gateId.Value);
                    if (gate != null && (gate.EnabledNextNodeId.Value == target || gate.LockedNextNodeId.Value == target)) return true;
                }
            return false;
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
            return new Rect(32, Mathf.Max(72, top), viewSize.x - 64, height);
        }

        private Rect RetainedPanelForChoices()
        {
            if (UsesSequentialGroup) return SequentialRetainedPanel();
            if (CurrentLine != null) return TextPanel(IsDialogue(CurrentLine), false);
            return string.IsNullOrEmpty(retainedChoiceText) ? Rect.zero : TextPanel(retainedChoiceSpoken, false);
        }

        public bool MayPresentInActiveScene
        {
            get
            {
                var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
                if(!scene.path.StartsWith(FlowSceneController.Folder))return true;
                if(scene.path!=FlowSceneController.ScenePath(GameFlowScreen.Life))return false;
                var host=GetComponentInParent<UDT3.DebugTools.LifeCorePlayTest>();
                return host!=null && host.IsCoreActive;
            }
        }
        private SceneUiRenderer sceneUi;
        private void OnGUI()
        {
            // Gameplay Core UI never owns the startup/menu scenes, including retained test hosts.
            if(!MayPresentInActiveScene)return;
            if(sceneUi==null) sceneUi=SceneUiRenderer.Find("Core");
            if(sceneUi==null) { DrawPresentationLayout(); return; }
            using(sceneUi.Begin(this,"Core · "+(node?.NodeType.Value ?? "Story"))) DrawPresentationLayout();
        }
        private void DrawPresentationLayout()
        {
            if (!Sync()) return;
            if (theme == null) theme = new GameGuiTheme(typography);
            bool repaint = Event.current.type == EventType.Repaint;
            if (repaint)
            {
                DrawCount++; LayoutElementCount = 0;
                PresentedNodeId = node.NodeId.Value; PresentedLineIndex = lineIndex;
                PresentedLayoutFailure = "";
                IsPresentedLayoutInsideSafeArea = ArePresentedTextsFitting = true;
            }
            Matrix4x4 previousMatrix = GUI.matrix; Color previousColor = GUI.color;
            bool previousEnabled = GUI.enabled;
            try
            {
                DialogueSceneFrame sceneFrame = CurrentSceneFrame;
                if (repaint)
                {
                    PresentedSceneDimAlpha = sceneFrame.DimAlpha;
                    PresentedSceneContentAlpha = sceneFrame.ContentAlpha;
                    PresentedSceneBlackAlpha = sceneFrame.BlackAlpha;
                    PresentedPortraitRect = Rect.zero;
                    PresentedRetainedPanelRect = Rect.zero;
                    PresentedNarrationPanelRect = PresentedDialoguePanelRect = Rect.zero;
                    PresentedNarrationLineCount = PresentedDialogueLineCount = 0;
                    PresentedDialogueSpeaker = "";
                }
                GUI.matrix = Matrix4x4.identity; GUI.color = Color.white;
                Rect backgroundArea=GameAspectRatio.Fit(Screen.width,Screen.height);
                Fill(new Rect(0, 0, Screen.width, Screen.height), GameGuiTheme.SceneColor);
                if(backgroundSprite!=null)SceneUiDrawing.DrawSprite(backgroundArea,backgroundSprite,ScaleMode.ScaleAndCrop);
                else if (presentationBackground != null) SceneUiDrawing.DrawTexture(backgroundArea, presentationBackground, ScaleMode.ScaleAndCrop);
                if (sceneFrame.DimAlpha > 0)
                    Fill(new Rect(0, 0, Screen.width, Screen.height), new Color(0, 0, 0, sceneFrame.DimAlpha));
                Rect viewport = LifeLandscapeViewport.Resolve(Screen.width, Screen.height, Screen.safeArea,
                    out float scale, out viewSize);
                if (repaint) { PresentedViewport = viewport; PresentedScale = scale; }
                GUI.matrix = Matrix4x4.TRS(viewport.position, Quaternion.identity, new Vector3(scale, scale, 1));
                GUI.color = new Color(1, 1, 1, sceneFrame.ContentAlpha);
                GUI.enabled = previousEnabled && sceneFrame.CanInteract && !callbackQueued && !completionCallbackInvoked;
                if(authoredDialogue!=null && authoredDialogue.Active){
                    var page=authoredDialogue.Presentation;
                    GUI.matrix=Matrix4x4.identity;GUI.color=Color.white;
                    // Redraw an opaque background before the page's own dim, so undimming a
                    // custom page cannot leave the host scene's earlier dim underneath it.
                    Fill(new Rect(0,0,Screen.width,Screen.height),GameGuiTheme.SceneColor);
                    if(page.PresentedBackground!=null)SceneUiDrawing.DrawSprite(backgroundArea,page.PresentedBackground,ScaleMode.ScaleAndCrop);
                    else if(backgroundSprite!=null)SceneUiDrawing.DrawSprite(backgroundArea,backgroundSprite,ScaleMode.ScaleAndCrop);
                    else if(presentationBackground!=null)SceneUiDrawing.DrawTexture(backgroundArea,presentationBackground,ScaleMode.ScaleAndCrop);
                    float pageDim=exitStarted>=0 ? sceneFrame.DimAlpha : page.UsesHostPageTransitions ? page.PresentedHostDimAlpha : sceneFrame.DimAlpha;
                    if(pageDim>0)Fill(new Rect(0,0,Screen.width,Screen.height),new Color(0,0,0,pageDim));
                    GUI.matrix=Matrix4x4.TRS(viewport.position,Quaternion.identity,new Vector3(scale,scale,1));GUI.color=new Color(1,1,1,sceneFrame.ContentAlpha);
                    authoredDialogue.DrawContent(viewSize,TextPanel(page.PresentedDialogue,false),theme.Panel,Style(20,GameTextRole.Story),Style(21,GameTextRole.Title),Style(18,GameTextRole.Interface,TextAnchor.MiddleCenter));
                    if (repaint && !page.IsPageTransitioning)
                    {
                        RecordPresentedTextPanel(TextPanel(page.PresentedDialogue, false), page.PresentedDialogue, 1, page.PresentedSpeaker);
                        if (page.PresentedPortrait != null) PresentedPortraitRect = DialogueScenePresentation.PortraitRect(viewSize);
                    }
                    if (repaint && runner.UsesDeferredPerformance && page.TextComplete &&
                        page.PageIndex + 1 == page.PageCount && page.ReadingIndex + 1 == page.ReadingCount &&
                        groupEndIndex + 1 == variant.Lines.Count && sceneFrame.CanInteract && sceneFrame.ContentAlpha >= .999f)
                        sequentialFinalFrameNode = node.NodeId.Value;
                    float pageBlack=exitStarted>=0 ? sceneFrame.BlackAlpha : Mathf.Max(sceneFrame.BlackAlpha,page.PresentedHostBlackAlpha);
                    GUI.matrix=Matrix4x4.identity;GUI.color=Color.white;
                    if(pageBlack>0)Fill(new Rect(0,0,Screen.width,Screen.height),new Color(0,0,0,pageBlack));
                    if(repaint){PresentedSceneDimAlpha=pageDim;PresentedSceneBlackAlpha=pageBlack;PresentedSceneContentAlpha=page.IsPageTransitioning ? 0 : sceneFrame.ContentAlpha;
                        if(callbackQueued && pageBlack>=.999f && Time.realtimeSinceStartupAsDouble-exitStarted>=SceneTiming.ExitDuration)exitBlackFramePresented=true;}
                    return;
                }
                DrawLabel(new Rect(32, 20, viewSize.x - 64, 44), runner.CoreEvent.DisplayName,
                    Style(29, GameTextRole.Title, TextAnchor.MiddleCenter));
                var line = CurrentLine;
                if(!UsesSequentialGroup && line!=null && !choicePopupOpen && DialogueSequenceManuscript.Find(SequenceKey(lineIndex),line.Text)!=null && (authoredDialogue==null || !authoredDialogue.Completed(textIdentity)))line=null;
                if(choicePopupOpen && authoredDialogue!=null && authoredDialogue.Completed(textIdentity))line=null;
                bool showingRetained = line == null && IsChoiceNode(node) && !string.IsNullOrEmpty(retainedChoiceText);
                if (UsesSequentialGroup && line != null)
                {
                    DrawSequentialGroup(repaint, sceneFrame);
                }
                else if (line != null || showingRetained)
                {
                    bool spoken = showingRetained ? retainedChoiceSpoken : IsDialogue(line);
                    Rect panel = TextPanel(spoken, false);
                    if (repaint && IsChoiceNode(node)) PresentedRetainedPanelRect = panel;
                    if (IsPortraitVisible)
                    {
                        Rect portrait = DialogueScenePresentation.PortraitRect(viewSize);
                        if (repaint) PresentedPortraitRect = portrait;
                        var actor=FlowNpcActor.Find(CurrentNpcSpeakerId);
                        if(actor?.portrait!=null)SceneUiDrawing.DrawSprite(portrait,actor.portrait,ScaleMode.ScaleToFit);
                        // Art intentionally continues behind the dialogue/choices and beyond the lower viewport.
                        // The safe-area diagnostics still measure interactive controls and text, not this art frame.
                        else { SceneUiDrawing.Box(portrait, GUIContent.none, theme.GlassPanel); SceneUiDrawing.Label(portrait, CurrentSpeaker, Style(17, GameTextRole.Interface, TextAnchor.MiddleCenter)); }
                    }
                    DrawPanel(panel, theme.Panel);
                    if (repaint) RecordPresentedTextPanel(panel, spoken, spoken ? 1 : groupEndIndex - lineIndex + 1,
                        showingRetained ? retainedChoiceSpeaker : CurrentSpeaker);
                    if (spoken) DrawLabel(new Rect(panel.x + 20, panel.y + 12, panel.width - 40, 32),
                        showingRetained ? retainedChoiceSpeaker : CurrentSpeaker, Style(21, GameTextRole.Title));
                    int visibleCount = Mathf.FloorToInt(shownElements);
                    string fullText = showingRetained ? retainedChoiceText : resolvedText;
                    string visible = showingRetained || visibleCount >= textElements.Length ? fullText :
                        fullText.Substring(0, textElements[visibleCount]);
                    bool mayShowNext = !choicePopupOpen && !showingRetained &&
                        (groupEndIndex + 1 < variant.Lines.Count || IsChoiceNode(node) || node.NodeType.Value != CoreNodeTypeIds.Complete);
                    float textY = panel.y + (spoken ? 44 : 22);
                    // Opening the popup removes the hint, not its reserved width, so the retained line does not rewrap.
                    bool reserveHintSpace = showingRetained || mayShowNext || choicePopupOpen;
                    Rect body = new Rect(panel.x + 20, textY, panel.width - (reserveHintSpace ? 170 : 40),
                        panel.yMax - textY - 14);
                    // Fit the entire line and reserve the next hint while typing, keeping wrapping stable.
                    var story = FitStyle(body, fullText, Style(20, GameTextRole.Story), 17);
                    DrawLabel(body, visible, story, fullText);
                    if (IsTextComplete && mayShowNext) DrawLabel(new Rect(panel.xMax - 130, panel.yMax - 52, 110, 36),
                        "다음", Style(18, GameTextRole.Interface, TextAnchor.MiddleCenter));
                    if (repaint && runner.UsesDeferredPerformance && IsTextComplete &&
                        groupEndIndex + 1 == variant.Lines.Count && sceneFrame.CanInteract && sceneFrame.ContentAlpha >= .999f)
                        sequentialFinalFrameNode = node.NodeId.Value;
                }
                else if (node.SceneCueIds.Count > 0)
                {
                    // A silent visual seed never creates narration or saved effects.
                    float alpha = (.18f + .2f * Mathf.Sin((float)(Time.realtimeSinceStartupAsDouble - silentSince) * 3)) * sceneFrame.ContentAlpha;
                    Fill(new Rect(viewSize.x * .5f - 57, viewSize.y * .5f - 12, 115, 10), new Color(.35f, .34f, .3f, alpha));
                    Fill(new Rect(viewSize.x * .5f - 31, viewSize.y * .5f + 3, 63, 6), new Color(.45f, .44f, .4f, alpha));
                }
                if (ActionsVisible()) DrawActions();
                if (diagnostics) DrawLabel(new Rect(32, 66, viewSize.x - 64, 58),
                    runner.CoreEvent.EventId.Value + " / " + node.NodeId.Value + " / " + node.NodeType.Value +
                    " / " + CurrentDisplayRole + " / " + (lineIndex + 1) + "/" + CurrentLineCount +
                    " / Save " + runner.RunState.SaveVersion, Style(13, GameTextRole.Interface));
                // Entry/exit only; changing a line or choosing a branch never restarts a page fade.
                if (sceneFrame.BlackAlpha > 0)
                {
                    GUI.matrix = Matrix4x4.identity;
                    Fill(new Rect(0, 0, Screen.width, Screen.height),
                        new Color(0, 0, 0, sceneFrame.BlackAlpha));
                    if (repaint && callbackQueued && sceneFrame.BlackAlpha >= .999f &&
                        Time.realtimeSinceStartupAsDouble - exitStarted >= SceneTiming.ExitDuration)
                        exitBlackFramePresented = true;
                }
            }
            finally { GUI.matrix = previousMatrix; GUI.color = previousColor; GUI.enabled = previousEnabled; }
        }

        private void DrawActions()
        {
            string type = node.NodeType.Value;
            if (IsChoiceNode(node))
            {
                if (!choicePopupOpen) return;
                var options = new List<ChoicePopupOption>();
                if (type == CoreNodeTypeIds.ResponsibilityChoice)
                {
                    var choices = runner.CoreEvent.FindResponsibilityChoiceSet(node.ChoiceSetId.Value);
                    if (choices == null) return;
                    foreach (var option in choices.Options)
                        options.Add(new ChoicePopupOption(PresentationTextResolver.Resolve(runner.CoreEvent, option.ChoiceId.Value)));
                }
                else if (type == CoreNodeTypeIds.StyleChoice)
                {
                    var styles = runner.CoreEvent.FindStyleChoiceSet(node.ChoiceSetId.Value);
                    if (styles == null) return;
                    options.Add(new ChoicePopupOption(PresentationTextResolver.Resolve(runner.CoreEvent, styles.OptionLeft.ChoiceId.Value)));
                    options.Add(new ChoicePopupOption(PresentationTextResolver.Resolve(runner.CoreEvent, styles.OptionRight.ChoiceId.Value)));
                }
                else
                {
                    var gate = node.ConditionRoutes.Count == 1 ? runner.CoreEvent.FindStatGate(node.ConditionRoutes[0].Value) : null;
                    if (gate == null || !runner.RunState.PlayerState.TryGetStatValue(gate.StatId.Value, out int current)) return;
                    options.Add(new ChoicePopupOption(PresentationTextResolver.Resolve(runner.CoreEvent, gate.GateId.Value), current >= gate.RequiredValue));
                    options.Add(new ChoicePopupOption(PresentationTextResolver.Resolve(runner.CoreEvent, gate.LockedNextNodeId.Value, "계속")));
                }
                int selected = ChoicePopupPresentation.Draw(viewSize, RetainedPanelForChoices(), options,
                    typography, choicePopupOpenedAt, GUI.enabled && IsChoicePopupReady,
                    out Rect popupRect, out bool textsFit, minimumTop: 84);
                if (Event.current.type == EventType.Repaint)
                {
                    ChoicePopupRect = popupRect;
                    AreChoicePopupTextsFitting = textsFit;
                    ArePresentedTextsFitting &= textsFit;
                    Observe(popupRect, "", null);
                    if (!textsFit) PresentedLayoutFailure = "Choice popup text does not fit: " + node.NodeId.Value;
                }
                if (selected < 0 || selected >= options.Count || !ActionsReady()) return;
                if (type == CoreNodeTypeIds.ResponsibilityChoice)
                {
                    var choices = runner.CoreEvent.FindResponsibilityChoiceSet(node.ChoiceSetId.Value);
                    if (selected < choices.Options.Count) TrySelectResponsibility(choices.Options[selected].BranchId);
                }
                else if (type == CoreNodeTypeIds.StyleChoice) TrySelectStyle(selected == 0);
                else TryResolveStatGate(selected == 0);
            }
            else if (type == CoreNodeTypeIds.Complete && runner.RunState.EventStates.IsCompleted(runner.CoreEvent.EventId.Value))
            {
                if (runner.UsesDeferredPerformance) return;
                if (DrawButton(new Rect(viewSize.x * .5f - 140, viewSize.y - 90, 280, 52),
                    "계속", theme.PrimaryButtonStyle) && completed != null && IsSceneInteractionReady)
                {
                    callbackQueued = true;
                    exitStarted = Time.realtimeSinceStartupAsDouble;
                    exitBlackFramePresented = false;
                    downIdentity = null; downWasComplete = false; heldSeconds = 0;
                }
            }
        }

        private GUIStyle FitStyle(Rect rect, string text, GUIStyle basis, int minimum)
        {
            var style = new GUIStyle(basis);
            // Preserve the role size; never shrink narrative text to fit.
            return style;
        }

        private void DrawLabel(Rect rect, string visible, GUIStyle style, string fullText = null)
        {
            Observe(rect, fullText ?? visible, style);
            SceneUiDrawing.Label(rect, visible, style);
        }

        private bool DrawButton(Rect rect, string text, GUIStyle basis)
        {
            var style = FitStyle(rect, text, basis, 17);
            Observe(rect, text, style);
            if (!IsSceneInteractionReady)
            {
                // Presentation-only shapes keep fading without an active or opaque disabled button.
                SceneUiDrawing.Box(rect, GUIContent.none, style);
                SceneUiDrawing.Label(rect, text, style);
                return false;
            }
            return theme.Button(rect, text, style);
        }

        private void DrawPanel(Rect rect, GUIStyle style)
        {
            Observe(rect, "", null);
            SceneUiDrawing.Box(rect, GUIContent.none, style);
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

        private void OnDisable() { authoredDialogue?.ResetContext();theme?.Dispose(); theme = null; }
        private void OnDestroy() { theme?.Dispose(); theme = null; }

        private static void Fill(Rect rect, Color color)
        {
            Color before = GUI.color; GUI.color = color;
            SceneUiDrawing.DrawTexture(rect, Texture2D.whiteTexture); GUI.color = before;
        }
    }
}
