using System;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;

namespace UDT3.UI
{
    /// <summary>
    /// U3-01 temporary minimal UI.
    ///
    /// Uses IMGUI deliberately so the first clickable vertical slice does not
    /// depend on Canvas/EventSystem/InputSystem setup. This is a temporary
    /// production-validation UI, not the final visual implementation.
    /// </summary>
    public class CoreEventMinimalUiController : MonoBehaviour
    {
        [SerializeField, HideInInspector] private CoreEventRunner runner;
        [SerializeField, HideInInspector] private bool explicitlyBound;
        [SerializeField] private GameTypography typography;
        private GUISkin typographySkin;
        private GUISkin typographySourceSkin;
        private Action onCompleted;
        private bool completionCallbackQueued;
        private CorePresentationView currentPresentation;

        public int DrawCount { get; private set; }
        public GameTypography Typography => typography;

        private static bool SoundButton(string caption,params GUILayoutOption[] options) =>
            DialogueAdvanceAudio.Click(GUILayout.Button(caption,options));
        private static bool SoundButton(string caption,GUIStyle style,params GUILayoutOption[] options) =>
            DialogueAdvanceAudio.Click(GUILayout.Button(caption,style,options));

        public void BindTypography(GameTypography value)
        {
            if (value == null) throw new ArgumentNullException(nameof(value));
            value.Validate();
            if (typography == value) return;
            ReleaseTypographySkin();
            typography = value;
            if (currentPresentation != null && runner != null)
                currentPresentation.BindRunner(runner, typography, onCompleted);
        }

        public void BindRunner(CoreEventRunner source, Action onCompleted = null)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));
            runner = source;
            explicitlyBound = true;
            this.onCompleted = onCompleted;
            completionCallbackQueued = false;
            ClearDebugDialoguePreview();
            if (currentPresentation != null && typography != null)
                currentPresentation.BindRunner(runner, typography, onCompleted);
        }

        private const float MaxPanelWidth =
            720f;

        private const float MaxPanelHeight =
            620f;

        private const float ScreenMargin =
            12f;

        private Vector2 scrollPosition;

        private string dialogueCursorNodeId = "";
        private string dialogueCursorVariantId = "";
        private int dialogueLineIndex;

        private string debugPreviewDialogueBlockId = "";
        private string debugPreviewTitle = "";

        private void Update()
        {
            if (completionCallbackQueued)
            {
                completionCallbackQueued = false;
                if (HasCompletedCurrentEvent()) onCompleted?.Invoke();
            }
            if (!isActiveAndEnabled) return;
            EnsureRunner();
            if (runner != null && runner.CoreEvent != null &&
                runner.CoreEvent.ContentSchemaVersion == CoreEventContentSchema.CurrentVersion && typography != null &&
                string.IsNullOrEmpty(debugPreviewDialogueBlockId))
            {
                if (currentPresentation == null)
                {
                    currentPresentation = gameObject.AddComponent<CorePresentationView>();
                    currentPresentation.BindRunner(runner, typography, onCompleted);
                }
                currentPresentation.enabled = true;
            }
            else if (currentPresentation != null) currentPresentation.enabled = false;
        }

        private void OnDisable()
        {
            completionCallbackQueued = false;
            if (currentPresentation != null) currentPresentation.enabled = false;
            ReleaseTypographySkin();
        }

        private void OnDestroy() => ReleaseTypographySkin();

        private void ReleaseTypographySkin()
        {
            if (typographySkin != null)
            {
                if (Application.isPlaying) Destroy(typographySkin);
                else DestroyImmediate(typographySkin);
            }
            typographySkin = null;
            typographySourceSkin = null;
        }

        private void EnsureTypographySkin(GUISkin source)
        {
            if (typographySkin != null && typographySourceSkin == source) return;
            ReleaseTypographySkin();
            typography.Validate();
            typographySkin = Instantiate(source);
            typographySkin.hideFlags = HideFlags.HideAndDontSave;
            typographySourceSkin = source;
            typographySkin.font = typography.InterfaceFont;
            typographySkin.label.font = typography.InterfaceFont;
            typographySkin.button.font = typography.InterfaceFont;
            typographySkin.box.font = typography.InterfaceFont;
            typographySkin.window.font = typography.InterfaceFont;
            typographySkin.label.fontStyle = FontStyle.Normal;
            typographySkin.button.fontStyle = FontStyle.Normal;
            typographySkin.box.fontStyle = FontStyle.Normal;
            typographySkin.window.fontStyle = FontStyle.Normal;
        }

        private GUIStyle StoryChoiceStyle()
        {
            GUIStyle style = typography == null ? new GUIStyle(GUI.skin.button)
                : typography.CreateStyle(GUI.skin.button, GameTextRole.Choice);
            style.fontSize = 14;
            style.wordWrap = true;
            return style;
        }

        public bool SetDebugDialoguePreview(
            string dialogueBlockId,
            string title = "")
        {
            if (!EnsureRunner() ||
                runner.CoreEvent == null ||
                string.IsNullOrWhiteSpace(
                    dialogueBlockId) ||
                runner.CoreEvent.FindDialoguePresentationBlock(
                    dialogueBlockId) == null)
            {
                return false;
            }

            debugPreviewDialogueBlockId =
                dialogueBlockId;

            debugPreviewTitle =
                string.IsNullOrWhiteSpace(
                    title)
                    ? "Dialogue Preview"
                    : title;

            dialogueCursorNodeId = "";
            dialogueCursorVariantId = "";
            dialogueLineIndex = 0;
            scrollPosition = Vector2.zero;

            return true;
        }

        public void ClearDebugDialoguePreview()
        {
            debugPreviewDialogueBlockId = "";
            debugPreviewTitle = "";
            dialogueCursorNodeId = "";
            dialogueCursorVariantId = "";
            dialogueLineIndex = 0;
            scrollPosition = Vector2.zero;
        }

        public bool TryAdvanceDialogueLine()
        {
            if (!EnsureRunner() || runner.RunState == null || runner.CoreEvent == null) return false;
            DialoguePresentationVariant variant;
            if (!string.IsNullOrWhiteSpace(debugPreviewDialogueBlockId))
            {
                if (!DialoguePresentationResolver.TryResolveBlock(runner.CoreEvent, runner.RunState,
                    debugPreviewDialogueBlockId, out DialoguePresentationBlock block, out variant)) return false;
                if (variant == null || variant.Lines == null || variant.Lines.Count == 0) return false;
                SyncDebugPreviewCursor(block.DialogueBlockId.Value, variant);
            }
            else
            {
                CoreNode node = runner.CoreEvent.FindNode(runner.RunState.CurrentNodeId.Value);
                if (node == null || !TryResolveDialogue(node, out _, out variant)) return false;
                if (variant == null || variant.Lines == null || variant.Lines.Count == 0) return false;
                SyncDialogueCursor(node, variant);
            }
            if (variant == null || variant.Lines == null || variant.Lines.Count == 0 ||
                dialogueLineIndex >= variant.Lines.Count - 1) return false;
            dialogueLineIndex++;
            scrollPosition = Vector2.zero;
            return true;
        }

        public bool TryGetDebugDialoguePreviewState(
            out string dialogueBlockId,
            out string variantId,
            out int currentLineIndex,
            out int lineCount,
            out string speaker,
            out string text)
        {
            dialogueBlockId = "";
            variantId = "";
            currentLineIndex = 0;
            lineCount = 0;
            speaker = "";
            text = "";

            if (!EnsureRunner() ||
                runner.RunState == null ||
                runner.CoreEvent == null ||
                string.IsNullOrWhiteSpace(
                    debugPreviewDialogueBlockId) ||
                !DialoguePresentationResolver.TryResolveBlock(
                    runner.CoreEvent,
                    runner.RunState,
                    debugPreviewDialogueBlockId,
                    out DialoguePresentationBlock block,
                    out DialoguePresentationVariant variant))
            {
                return false;
            }

            SyncDebugPreviewCursor(
                block.DialogueBlockId.Value,
                variant);

            if (variant.Lines.Count == 0)
            {
                return false;
            }

            DialoguePresentationLine line =
                variant.Lines[
                    dialogueLineIndex];

            dialogueBlockId =
                block.DialogueBlockId.Value;

            variantId =
                variant.VariantId.Value;

            currentLineIndex =
                dialogueLineIndex;

            lineCount =
                variant.Lines.Count;

            speaker =
                string.IsNullOrWhiteSpace(
                    line.SpeakerLabel)
                    ? line.SpeakerId.Value
                    : line.SpeakerLabel;

            text =
                DialogueTextTokenResolver.Resolve(
                    line.Text,
                    runner.RunState);

            return true;
        }

        public bool TryGetCurrentUiState(
            out string nodeId,
            out string nodeType,
            out int actionCount)
        {
            nodeId = "";
            nodeType = "";
            actionCount = 0;

            if (!EnsureRunner() ||
                runner.RunState == null ||
                runner.CoreEvent == null)
            {
                return false;
            }

            CoreNode node =
                runner.CoreEvent.FindNode(
                    runner.RunState.CurrentNodeId.Value);

            if (node == null)
            {
                return false;
            }

            nodeId =
                node.NodeId.Value;

            nodeType =
                node.NodeType.Value;

            if (TryResolveDialogue(
                node,
                out _,
                out DialoguePresentationVariant dialogueVariant) &&
                dialogueVariant.Lines.Count > 0)
            {
                SyncDialogueCursor(
                    node,
                    dialogueVariant);

                actionCount =
                    dialogueLineIndex <
                    dialogueVariant.Lines.Count - 1
                        ? 1
                        : CountActions(
                            node);
            }
            else
            {
                actionCount =
                    CountActions(
                        node);
            }

            return true;
        }

        public bool TryGetCurrentDialogueState(
            out string dialogueBlockId,
            out string variantId,
            out int currentLineIndex,
            out int lineCount,
            out string speaker,
            out string text)
        {
            dialogueBlockId = "";
            variantId = "";
            currentLineIndex = 0;
            lineCount = 0;
            speaker = "";
            text = "";

            if (!EnsureRunner() ||
                runner.RunState == null ||
                runner.CoreEvent == null)
            {
                return false;
            }

            CoreNode node =
                runner.CoreEvent.FindNode(
                    runner.RunState.CurrentNodeId.Value);

            if (node == null ||
                !TryResolveDialogue(
                    node,
                    out DialoguePresentationBlock block,
                    out DialoguePresentationVariant variant))
            {
                return false;
            }

            SyncDialogueCursor(
                node,
                variant);

            if (variant.Lines.Count == 0)
            {
                return false;
            }

            DialoguePresentationLine line =
                variant.Lines[
                    dialogueLineIndex];

            dialogueBlockId =
                !string.IsNullOrWhiteSpace(
                    block.DialogueBlockId.Value)
                    ? block.DialogueBlockId.Value
                    : block.SourceNodeId.Value;

            variantId =
                variant.VariantId.Value;

            currentLineIndex =
                dialogueLineIndex;

            lineCount =
                variant.Lines.Count;

            speaker =
                line.SpeakerLabel;

            text =
                DialogueTextTokenResolver.Resolve(
                    line.Text,
                    runner.RunState);

            return true;
        }

        private void OnGUI()
        {
            if (currentPresentation != null && currentPresentation.enabled) return;
            GUISkin previousSkin = GUI.skin;
            try
            {
                if (typography != null)
                {
                    EnsureTypographySkin(previousSkin);
                    GUI.skin = typographySkin;
                }
                DrawCurrentGui();
            }
            finally { GUI.skin = previousSkin; }
        }

        private void DrawCurrentGui()
        {
            if (Event.current.type == EventType.Repaint) DrawCount++;
            if (!EnsureRunner() ||
                runner.RunState == null ||
                runner.CoreEvent == null)
            {
                DrawWaitingPanel();
                return;
            }

            if (!string.IsNullOrWhiteSpace(
                    debugPreviewDialogueBlockId))
            {
                DrawDebugDialoguePreviewPanel();
                return;
            }

            CoreNode node =
                runner.CoreEvent.FindNode(
                    runner.RunState.CurrentNodeId.Value);

            if (node == null)
            {
                DrawErrorPanel(
                    $"현재 Node를 찾지 못했습니다: {runner.RunState.CurrentNodeId}");

                return;
            }

            float availableWidth =
                Mathf.Max(
                    240f,
                    Screen.width - (ScreenMargin * 2f));

            float availableHeight =
                Mathf.Max(
                    180f,
                    Screen.height - (ScreenMargin * 2f));

            float panelWidth =
                Mathf.Min(
                    MaxPanelWidth,
                    availableWidth);

            float panelHeight =
                Mathf.Min(
                    MaxPanelHeight,
                    availableHeight);

            float x =
                Mathf.Max(
                    ScreenMargin,
                    (Screen.width - panelWidth) * 0.5f);

            float y =
                Mathf.Max(
                    ScreenMargin,
                    Screen.height - panelHeight - ScreenMargin);

            GUILayout.BeginArea(
                new Rect(
                    x,
                    y,
                    panelWidth,
                    panelHeight),
                GUI.skin.window);

            DrawHeader(
                node);

            GUILayout.Space(6f);

            scrollPosition =
                GUILayout.BeginScrollView(
                    scrollPosition,
                    false,
                    true);

            TryResolveDialogue(
                node,
                out DialoguePresentationBlock dialogueBlock,
                out DialoguePresentationVariant dialogueVariant);

            SyncDialogueCursor(
                node,
                dialogueVariant);

            DrawDialoguePresentation(
                node,
                dialogueBlock,
                dialogueVariant);

            GUILayout.Space(8f);

            DrawActions(
                node,
                dialogueVariant);

            GUILayout.Space(8f);

            DrawDebugFooter(
                node);

            GUILayout.EndScrollView();

            GUILayout.EndArea();
        }

        private void DrawDebugDialoguePreviewPanel()
        {
            float availableWidth =
                Mathf.Max(
                    240f,
                    Screen.width - (ScreenMargin * 2f));

            float availableHeight =
                Mathf.Max(
                    180f,
                    Screen.height - (ScreenMargin * 2f));

            float panelWidth =
                Mathf.Min(
                    MaxPanelWidth,
                    availableWidth);

            float panelHeight =
                Mathf.Min(
                    MaxPanelHeight,
                    availableHeight);

            float x =
                Mathf.Max(
                    ScreenMargin,
                    (Screen.width - panelWidth) * 0.5f);

            float y =
                Mathf.Max(
                    ScreenMargin,
                    Screen.height - panelHeight - ScreenMargin);

            GUILayout.BeginArea(
                new Rect(
                    x,
                    y,
                    panelWidth,
                    panelHeight),
                GUI.skin.window);

            GUIStyle title =
                new GUIStyle(
                    GUI.skin.label)
                {
                    fontSize = 14,
                    font = typography != null ? typography.TitleFont : GUI.skin.font,
                    fontStyle = FontStyle.Normal,
                    wordWrap = true
                };

            GUIStyle speakerStyle =
                new GUIStyle(
                    GUI.skin.label)
                {
                    fontSize = 14,
                    font = typography != null ? typography.StoryFont : GUI.skin.font,
                    fontStyle = FontStyle.Normal
                };

            GUIStyle bodyStyle =
                new GUIStyle(
                    GUI.skin.box)
                {
                    fontSize = 14,
                    font = typography != null ? typography.StoryFont : GUI.skin.font,
                    alignment = TextAnchor.UpperLeft,
                    wordWrap = true,
                    padding = new RectOffset(
                        12,
                        12,
                        12,
                        12)
                };

            GUIStyle metaStyle =
                new GUIStyle(
                    GUI.skin.label)
                {
                    fontSize = 14,
                    wordWrap = true
                };

            GUILayout.Label(
                debugPreviewTitle,
                title);

            GUILayout.Label(
                "U5 Memory Callback Preview",
                metaStyle);

            GUILayout.Space(8f);

            scrollPosition =
                GUILayout.BeginScrollView(
                    scrollPosition,
                    false,
                    true);

            if (DialoguePresentationResolver.TryResolveBlock(
                    runner.CoreEvent,
                    runner.RunState,
                    debugPreviewDialogueBlockId,
                    out DialoguePresentationBlock block,
                    out DialoguePresentationVariant variant))
            {
                SyncDebugPreviewCursor(
                    block.DialogueBlockId.Value,
                    variant);

                DialoguePresentationLine line =
                    variant.Lines[
                        dialogueLineIndex];

                string speaker =
                    string.IsNullOrWhiteSpace(
                        line.SpeakerLabel)
                        ? line.SpeakerId.Value
                        : line.SpeakerLabel;

                string text =
                    DialogueTextTokenResolver.Resolve(
                        line.Text,
                        runner.RunState);

                GUILayout.Label(
                    speaker,
                    speakerStyle);

                GUILayout.Box(
                    text,
                    bodyStyle,
                    GUILayout.MinHeight(
                        Mathf.Clamp(
                            Screen.height * 0.18f,
                            72f,
                            110f)));

                GUILayout.Label(
                    $"Dialogue: {block.DialogueBlockId} | Variant: {variant.VariantId} | {dialogueLineIndex + 1}/{variant.Lines.Count}",
                    metaStyle);

                if (dialogueLineIndex <
                    variant.Lines.Count - 1)
                {
                    if (SoundButton(
                        "다음 대사",
                        GUILayout.Height(
                            Screen.height < 600
                                ? 36f
                                : 46f)))
                    {
                        TryAdvanceDialogueLine();
                    }
                }
            }
            else
            {
                GUILayout.Box(
                    $"Preview Dialogue를 Resolve하지 못했습니다: {debugPreviewDialogueBlockId}",
                    bodyStyle);
            }

            GUILayout.Space(8f);

            int gaiusStage =
                runner.RunState.RelationStates == null
                    ? 0
                    : runner.RunState.RelationStates.GetStageOrDefault(
                        "NPC_COACHMAN");

            int gaiusMemoryCount =
                runner.RunState.RelationStates == null
                    ? 0
                    : runner.RunState.RelationStates.GetNpcMemoryTagCount(
                        "NPC_COACHMAN");

            GUILayout.Label(
                $"[임시 Debug Preview] GaiusStage={gaiusStage} / GaiusMemoryTags={gaiusMemoryCount} / Block={debugPreviewDialogueBlockId}",
                metaStyle);

            GUILayout.EndScrollView();
            GUILayout.EndArea();
        }

        private void SyncDebugPreviewCursor(
            string dialogueBlockId,
            DialoguePresentationVariant variant)
        {
            string cursorSource =
                $"DEBUG_PREVIEW:{dialogueBlockId}";

            string variantId =
                variant == null
                    ? ""
                    : variant.VariantId.Value;

            if (dialogueCursorNodeId ==
                    cursorSource &&
                dialogueCursorVariantId ==
                    variantId)
            {
                if (variant != null &&
                    variant.Lines.Count > 0)
                {
                    dialogueLineIndex =
                        Mathf.Clamp(
                            dialogueLineIndex,
                            0,
                            variant.Lines.Count - 1);
                }

                return;
            }

            dialogueCursorNodeId =
                cursorSource;

            dialogueCursorVariantId =
                variantId;

            dialogueLineIndex =
                0;

            scrollPosition =
                Vector2.zero;
        }

        private void DrawHeader(
            CoreNode node)
        {
            GUIStyle title =
                new GUIStyle(
                    GUI.skin.label)
                {
                    fontSize = 14,
                    font = typography != null ? typography.TitleFont : GUI.skin.font,
                    fontStyle = FontStyle.Normal,
                    wordWrap = true
                };

            GUIStyle small =
                new GUIStyle(
                    GUI.skin.label)
                {
                    fontSize = 14,
                    wordWrap = true
                };

            GUILayout.Label(
                runner.CoreEvent.DisplayName,
                title);

            GUILayout.Label(
                $"U3 Minimal UI  |  Boot: {runner.LastBootMode}",
                small);

            GUILayout.Label(
                $"Node: {node.NodeId}  |  Type: {node.NodeType}",
                small);
        }

        private void DrawDialoguePresentation(
            CoreNode node,
            DialoguePresentationBlock block,
            DialoguePresentationVariant variant)
        {
            GUIStyle speakerStyle =
                new GUIStyle(
                    GUI.skin.label)
                {
                    fontSize = 14,
                    font = typography != null ? typography.StoryFont : GUI.skin.font,
                    fontStyle = FontStyle.Normal
                };

            GUIStyle bodyStyle =
                new GUIStyle(
                    GUI.skin.box)
                {
                    fontSize = 14,
                    font = typography != null ? typography.StoryFont : GUI.skin.font,
                    alignment = TextAnchor.UpperLeft,
                    wordWrap = true,
                    padding = new RectOffset(
                        12,
                        12,
                        12,
                        12)
                };

            GUIStyle metaStyle =
                new GUIStyle(
                    GUI.skin.label)
                {
                    fontSize = 14,
                    wordWrap = true
                };

            if (variant != null &&
                variant.Lines != null &&
                variant.Lines.Count > 0)
            {
                DialoguePresentationLine line =
                    variant.Lines[
                        dialogueLineIndex];

                string speaker =
                    string.IsNullOrWhiteSpace(
                        line.SpeakerLabel)
                        ? line.SpeakerId.Value
                        : line.SpeakerLabel;

                GUILayout.Label(
                    speaker,
                    speakerStyle);

                string resolvedText =
                    DialogueTextTokenResolver.Resolve(
                        line.Text,
                        runner.RunState);

                GUILayout.Box(
                    resolvedText,
                    bodyStyle,
                    GUILayout.MinHeight(
                        Mathf.Clamp(
                            Screen.height * 0.18f,
                            72f,
                            110f)));

                string variantText =
                    string.IsNullOrWhiteSpace(
                        variant.VariantId.Value)
                        ? "DEFAULT"
                        : variant.VariantId.Value;

                string sourceText =
                    !string.IsNullOrWhiteSpace(
                        block.DialogueBlockId.Value)
                        ? $"Dialogue: {block.DialogueBlockId}"
                        : $"Node Presentation: {block.SourceNodeId}";

                GUILayout.Label(
                    $"{sourceText} | Variant: {variantText} | {dialogueLineIndex + 1}/{variant.Lines.Count}",
                    metaStyle);

                return;
            }

            GUILayout.Label(
                "화자: [Dialogue Presentation 없음]",
                speakerStyle);

            string dialogueId =
                node.DialogueBlockId.Value;

            string bodyText =
                string.IsNullOrWhiteSpace(
                    dialogueId)
                    ? GetNodePlaceholderText(
                        node)
                    : $"대사 블록 ID: {dialogueId}\n\n이 Dialogue Block의 실제 Presentation Data는 아직 연결되지 않았습니다.";

            GUILayout.Box(
                bodyText,
                bodyStyle,
                GUILayout.MinHeight(
                    Mathf.Clamp(
                        Screen.height * 0.18f,
                        72f,
                        110f)));
        }

        private void DrawActions(
            CoreNode node,
            DialoguePresentationVariant dialogueVariant)
        {
            if (dialogueVariant != null &&
                dialogueVariant.Lines != null &&
                dialogueVariant.Lines.Count > 0 &&
                dialogueLineIndex <
                    dialogueVariant.Lines.Count - 1)
            {
                if (SoundButton(
                    "다음 대사",
                    GUILayout.Height(
                        Screen.height < 600
                            ? 36f
                            : 46f)))
                {
                    TryAdvanceDialogueLine();
                }

                return;
            }

            string nodeType =
                node.NodeType.Value;

            if (nodeType ==
                CoreNodeTypeIds.ResponsibilityChoice)
            {
                DrawResponsibilityChoices(
                    node);

                return;
            }

            if (nodeType ==
                CoreNodeTypeIds.StyleChoice)
            {
                DrawStyleChoices(
                    node);

                return;
            }

            if (CoreNodeTypeIds.RequiresStatResolution(
                nodeType))
            {
                DrawStatGate(
                    node);

                return;
            }

            if (nodeType ==
                CoreNodeTypeIds.Complete)
            {
                GUIStyle complete =
                    new GUIStyle(
                        GUI.skin.box)
                    {
                        fontSize = 14,
                        fontStyle = FontStyle.Normal,
                        wordWrap = true,
                        alignment = TextAnchor.MiddleCenter
                    };

                bool completed =
                    runner.RunState.EventStates != null &&
                    runner.RunState.EventStates.IsCompleted(
                        runner.RunState.CurrentEventId.Value);

                bool hasWaterwayMemory =
                    runner.RunState.MemoryState.ContainsGlobalTag(
                        "MEM_C01_WATERWAY_RESPONSIBILITY");

                bool hasNameMemory =
                    runner.RunState.MemoryState.ContainsGlobalTag(
                        "MEM_C01_NAME_RECOGNIZED_LOCAL");

                string completeText =
                    completed
                        ? runner.IsMemoryOnly && !runner.HasOwnedPersistence
                            ? $"사건 완료를 메모리에 기록했습니다. 디스크에는 저장하지 않습니다.\nEventMemory: {runner.RunState.MemoryState.EventMemoryRecords.Count} | CompletedEvents: {runner.RunState.EventStates.CompletedEventIds.Count} | GlobalMemory: {runner.RunState.MemoryState.GlobalTags.Count}\n물길에서 맡은 책임: {(hasWaterwayMemory ? "기록됨" : "없음")} | 이름 기억: {(hasNameMemory ? "기록됨" : "없음")}"
                            : $"사건 완료가 저장되었습니다.\nEventMemory: {runner.RunState.MemoryState.EventMemoryRecords.Count} | CompletedEvents: {runner.RunState.EventStates.CompletedEventIds.Count} | GlobalMemory: {runner.RunState.MemoryState.GlobalTags.Count}\n물길에서 맡은 책임: {(hasWaterwayMemory ? "저장됨" : "없음")} | 이름 기억: {(hasNameMemory ? "저장됨" : "없음")}"
                        : "COMPLETE Node에 도달했지만, 현재 Result의 LOCKED Completion Payload가 아직 없어 완료 저장을 보류했습니다.";

                GUILayout.Box(
                    completeText,
                    complete,
                    GUILayout.MinHeight(70f));

                if (onCompleted != null && HasCompletedCurrentEvent() &&
                    SoundButton("생활로 돌아가기", GUILayout.Height(46f)))
                    completionCallbackQueued = true;

                return;
            }

            if (!string.IsNullOrWhiteSpace(
                node.NextNodeId.Value))
            {
                if (SoundButton(
                    "다음",
                    GUILayout.Height(Screen.height < 600 ? 36f : 46f)))
                {
                    runner.AdvanceToNextNode();
                }
            }
        }

        private void DrawResponsibilityChoices(
            CoreNode node)
        {
            ResponsibilityChoiceSet set =
                runner.CoreEvent.FindResponsibilityChoiceSet(
                    node.ChoiceSetId.Value);

            if (set == null)
            {
                GUILayout.Box(
                    $"Responsibility Choice Set 없음: {node.ChoiceSetId}");

                return;
            }

            GUILayout.Label(
                "책임 선택 — 직업명은 화면에 표시하지 않습니다.");

            for (int i = 0;
                 i < set.Options.Count;
                 i++)
            {
                ResponsibilityChoiceOption option =
                    set.Options[i];

                if (option == null)
                {
                    continue;
                }

                string label =
                    PresentationTextResolver.Resolve(
                        runner.CoreEvent,
                        option.ChoiceId.Value,
                        string.IsNullOrWhiteSpace(
                            option.DisplayTextKey.Value)
                            ? $"선택 {i + 1}"
                            : option.DisplayTextKey.Value);

                if (SoundButton(
                    label,
                    StoryChoiceStyle(),
                    GUILayout.Height(
                        Screen.height < 600
                            ? 34f
                            : 42f)))
                {
                    runner.SelectResponsibilityBranch(
                        option.BranchId);
                }
            }
        }

        private void DrawStyleChoices(
            CoreNode node)
        {
            StyleChoiceSet set =
                runner.CoreEvent.FindStyleChoiceSet(
                    node.ChoiceSetId.Value);

            if (set == null)
            {
                GUILayout.Box(
                    $"Style Choice Set 없음: {node.ChoiceSetId}");

                return;
            }

            GUILayout.Label(
                "같은 책임을 어떤 방식으로 할지 선택");

            GUILayout.BeginHorizontal();

            DrawStyleButton(
                set.OptionLeft,
                true);

            DrawStyleButton(
                set.OptionRight,
                false);

            GUILayout.EndHorizontal();
        }

        private void DrawStyleButton(
            StyleChoiceOption option,
            bool useLeftOption)
        {
            if (option == null)
            {
                GUILayout.Box(
                    "선택지 없음",
                    GUILayout.Height(58f));

                return;
            }

            string label =
                PresentationTextResolver.Resolve(
                    runner.CoreEvent,
                    option.ChoiceId.Value,
                    string.IsNullOrWhiteSpace(
                        option.DisplayTextKey.Value)
                        ? "선택"
                        : option.DisplayTextKey.Value);

            if (SoundButton(
                label,
                StoryChoiceStyle(),
                GUILayout.Height(Screen.height < 600 ? 42f : 58f)))
            {
                runner.SelectStyleOption(
                    useLeftOption);
            }
        }

        private void DrawStatGate(
            CoreNode node)
        {
            if (node.ConditionRoutes == null ||
                node.ConditionRoutes.Count == 0)
            {
                GUILayout.Box(
                    "Stat Gate 연결 정보가 없습니다.");

                return;
            }

            StatGateData gate =
                runner.CoreEvent.FindStatGate(
                    node.ConditionRoutes[0].Value);

            if (gate == null)
            {
                GUILayout.Box(
                    $"StatGateData 없음: {node.ConditionRoutes[0]}");

                return;
            }

            if (!runner.RunState.PlayerState.TryGetStatValue(
                gate.StatId.Value,
                out int current))
            {
                GUILayout.Box(
                    $"PlayerState Stat 없음: {gate.StatId}");

                return;
            }

            bool enabled =
                current >=
                gate.RequiredValue;

            string gateText =
                PresentationTextResolver.Resolve(
                    runner.CoreEvent,
                    gate.GateId.Value,
                    $"추가 행동 조건: {gate.StatId} {gate.RequiredValue}");

            GUILayout.Label(
                gateText,
                typography == null ? GUI.skin.label : typography.CreateStyle(GUI.skin.label, GameTextRole.Story));

            GUILayout.Label(
                $"현재 {current} / 필요 {gate.RequiredValue}");

            bool previousEnabled =
                GUI.enabled;

            GUI.enabled =
                previousEnabled &&
                enabled;

            if (SoundButton(
                enabled
                    ? "이 행동을 한다"
                    : "현재 능력치로는 선택할 수 없음",
                StoryChoiceStyle(),
                GUILayout.Height(Screen.height < 600 ? 36f : 46f)))
            {
                runner.TakeCurrentStatGateOption();
            }

            GUI.enabled =
                previousEnabled;

            if (SoundButton(
                PresentationTextResolver.Resolve(
                    runner.CoreEvent,
                    gate.LockedNextNodeId.Value,
                    "현재 상태로 계속"),
                StoryChoiceStyle(),
                GUILayout.Height(Screen.height < 600 ? 34f : 42f)))
            {
                runner.ContinueCurrentStatGate();
            }
        }

        private void DrawDebugFooter(
            CoreNode node)
        {
            GUIStyle debug =
                new GUIStyle(
                    GUI.skin.label)
                {
                    fontSize = 14,
                    wordWrap = true
                };

            GUILayout.Space(8f);

            int gaiusStage =
                runner.RunState.RelationStates == null
                    ? 0
                    : runner.RunState.RelationStates.GetStageOrDefault(
                        "NPC_COACHMAN");

            int gaiusMemoryCount =
                runner.RunState.RelationStates == null
                    ? 0
                    : runner.RunState.RelationStates.GetNpcMemoryTagCount(
                        "NPC_COACHMAN");

            GUILayout.Label(
                $"[임시 Debug 표시] PlayerName={runner.RunState.PlayerState.PlayerName} / GaiusStage={gaiusStage} / GaiusMemoryTags={gaiusMemoryCount} / Event={runner.RunState.CurrentEventId} / Node={node.NodeId} / Dialogue={node.DialogueBlockId}",
                debug);
        }

        private bool TryResolveDialogue(
            CoreNode node,
            out DialoguePresentationBlock block,
            out DialoguePresentationVariant variant)
        {
            block = null;
            variant = null;

            if (runner == null ||
                runner.CoreEvent == null ||
                runner.RunState == null)
            {
                return false;
            }

            return DialoguePresentationResolver.TryResolve(
                runner.CoreEvent,
                runner.RunState,
                node,
                out block,
                out variant);
        }

        private void SyncDialogueCursor(
            CoreNode node,
            DialoguePresentationVariant variant)
        {
            string nodeId =
                node == null
                    ? ""
                    : node.NodeId.Value;

            string variantId =
                variant == null
                    ? ""
                    : variant.VariantId.Value;

            if (dialogueCursorNodeId ==
                    nodeId &&
                dialogueCursorVariantId ==
                    variantId)
            {
                if (variant != null &&
                    variant.Lines.Count > 0)
                {
                    dialogueLineIndex =
                        Mathf.Clamp(
                            dialogueLineIndex,
                            0,
                            variant.Lines.Count - 1);
                }

                return;
            }

            dialogueCursorNodeId =
                nodeId;

            dialogueCursorVariantId =
                variantId;

            dialogueLineIndex =
                0;

            scrollPosition =
                Vector2.zero;
        }

        private int CountActions(
            CoreNode node)
        {
            string nodeType =
                node.NodeType.Value;

            if (nodeType ==
                CoreNodeTypeIds.ResponsibilityChoice)
            {
                ResponsibilityChoiceSet set =
                    runner.CoreEvent.FindResponsibilityChoiceSet(
                        node.ChoiceSetId.Value);

                return set == null
                    ? 0
                    : set.Options.Count;
            }

            if (nodeType ==
                CoreNodeTypeIds.StyleChoice)
            {
                StyleChoiceSet set =
                    runner.CoreEvent.FindStyleChoiceSet(
                        node.ChoiceSetId.Value);

                if (set == null)
                {
                    return 0;
                }

                int count = 0;

                if (set.OptionLeft != null)
                {
                    count++;
                }

                if (set.OptionRight != null)
                {
                    count++;
                }

                return count;
            }

            if (CoreNodeTypeIds.RequiresStatResolution(
                nodeType))
            {
                return 2;
            }

            if (nodeType ==
                CoreNodeTypeIds.Complete)
            {
                return onCompleted != null && HasCompletedCurrentEvent() ? 1 : 0;
            }

            return string.IsNullOrWhiteSpace(
                node.NextNodeId.Value)
                    ? 0
                    : 1;
        }

        private string GetNodePlaceholderText(
            CoreNode node)
        {
            string type =
                node.NodeType.Value;

            if (type ==
                CoreNodeTypeIds.Result)
            {
                return "Branch 결과 장면입니다.\n실제 결과 문장은 후속 Dialogue/Result Presentation 단계에서 연결합니다.";
            }

            if (type ==
                CoreNodeTypeIds.Reconverge)
            {
                return "서로 다른 Branch가 다시 공통 이야기로 합류하는 장면입니다.";
            }

            if (type ==
                    CoreNodeTypeIds.StatActionBasic ||
                type ==
                    CoreNodeTypeIds.StatActionDeep)
            {
                return "선택한 능력치 추가 행동이 실행되는 장면입니다.";
            }

            return "현재 장면에는 아직 표시용 대사 데이터가 연결되어 있지 않습니다.";
        }

        private bool EnsureRunner()
        {
            if (runner != null)
            {
                return true;
            }

            // A hosted test must never attach itself to a different scene's runner.
            if (explicitlyBound) return false;

            runner =
                UnityEngine.Object.FindAnyObjectByType<CoreEventRunner>();

            return runner != null;
        }

        private bool HasCompletedCurrentEvent()
        {
            if (!EnsureRunner() || runner.RunState == null || runner.CoreEvent == null) return false;
            var state = runner.RunState;
            string eventId = runner.CoreEvent.EventId.Value;
            CoreNode node = runner.CoreEvent.FindNode(state.CurrentNodeId.Value);
            return state.CurrentEventId.Value == eventId && node != null &&
                node.NodeType.Value == CoreNodeTypeIds.Complete && state.EventStates != null &&
                state.EventStates.IsCompleted(eventId) && state.MemoryState != null &&
                state.MemoryState.FindEventMemoryRecord(eventId) != null;
        }

        private void DrawWaitingPanel()
        {
            GUILayout.BeginArea(
                new Rect(
                    20f,
                    20f,
                    520f,
                    140f),
                GUI.skin.window);

            GUILayout.Label(
                "UDT3 Minimal UI — CoreEventRunner를 기다리는 중...");

            GUILayout.EndArea();
        }

        private void DrawErrorPanel(
            string message)
        {
            GUILayout.BeginArea(
                new Rect(
                    20f,
                    20f,
                    620f,
                    160f),
                GUI.skin.window);

            GUILayout.Label(
                "UDT3 Minimal UI ERROR");

            GUILayout.Label(
                message);

            GUILayout.EndArea();
        }
    }

    public static class CoreEventMinimalUiBootstrap
    {
        [RuntimeInitializeOnLoadMethod(
            RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void CreateMinimalUi()
        {
            // Non-Core test scenes have their own UI and no event runner.
            if (UnityEngine.Object.FindAnyObjectByType<CoreEventRunner>() == null)
            {
                return;
            }

            CoreEventMinimalUiController existing =
                UnityEngine.Object.FindAnyObjectByType<CoreEventMinimalUiController>();

            if (existing != null)
            {
                return;
            }

            GameObject uiObject =
                new GameObject(
                    "UDT3_U3_MinimalUI");

            uiObject.AddComponent<CoreEventMinimalUiController>();
        }
    }
}
