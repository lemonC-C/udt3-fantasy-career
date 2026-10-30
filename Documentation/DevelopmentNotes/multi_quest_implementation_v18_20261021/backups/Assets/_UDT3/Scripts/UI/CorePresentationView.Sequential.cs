using System;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;

namespace UDT3.UI
{
    public sealed partial class CorePresentationView
    {
        private string sequentialFinalFrameNode = "";
        // Friends live in the shared portrait catalogue rather than the visit-scene actors.
        private Sprite SequentialPortrait
        {
            get
            {
                if (!IsPortraitVisible) return null;
                var actor = FlowNpcActor.Find(CurrentNpcSpeakerId);
                return actor?.portrait ?? Resources.Load<NpcMediaCatalog>("Prologue/ReturnDayPortraits")?.Find(CurrentNpcSpeakerId)?.portraitSprite;
            }
        }

        // An authored sequence keeps all common-editor page/audio/transition features.
        // Only unmodified v3 source uses adjacent narration groups; speech is always one line.
        private bool UsesSequentialGroup
        {
            get
            {
                if (runner == null || !runner.UsesDeferredPerformance || variant?.Lines == null || variant.Lines.Count == 0)
                    return false;
                for (int i = 0; i < variant.Lines.Count; i++)
                    if (HasSequentialPresentationOverride(i)) return false;
                return true;
            }
        }

        private bool HasSequentialPresentationOverride(int index)
        {
            var line = variant.Lines[index];
            var asset = DialogueSequenceManuscript.Find(SequenceKey(index), line.Text);
            if (asset == null) return false;
            if (asset.omitted || asset.pages == null || asset.pages.Length != 1 || asset.letterboxHeight != 0) return true;
            var page = asset.pages[0];
            if (page == null || page.text != line.Text || page.dialogue != IsDialogue(line) ||
                page.npcId != line.SpeakerId.Value || page.speaker != (IsDialogue(line) ? line.SpeakerLabel : "") ||
                page.ReadingCount != 1 || page.portraitOverride != null || page.overrideTransition || page.forceBackgroundTransition ||
                page.background != 0 || page.section != 1 || (page.sounds?.Length ?? 0) != 0 || (page.music?.Length ?? 0) != 0) return true;
            if (asset.backgrounds != null)
                foreach (var image in asset.backgrounds) if (image != null) return true;
            var defaults = Resources.Load<PrologueManuscript>("Prologue/ReturnDayContent");
            return asset.font != defaults?.font || asset.portraits != defaults?.portraits;
        }

        private DialoguePresentationLine SequentialActiveLine => CurrentLine;

        private string VisibleSequentialText()
        {
            int count = Mathf.FloorToInt(shownElements);
            return choicePopupOpen || count >= textElements.Length ? resolvedText :
                resolvedText.Substring(0, textElements[Mathf.Max(0, count)]);
        }

        private bool ConfirmPresentedSequentialPerformance()
        {
            if (runner == null || !runner.UsesDeferredPerformance || runner.IsCurrentPerformanceConfirmed) return true;
            if (node == null || !IsTextComplete || groupEndIndex + 1 < (variant?.Lines?.Count ?? 0) ||
                sequentialFinalFrameNode != node.NodeId.Value) return false;
            return runner.ConfirmCurrentNodePerformance(node.NodeId.Value);
        }

        private bool BeginSequentialExit()
        {
            if (callbackQueued || completionCallbackInvoked || !IsSceneInteractionReady ||
                !runner.RunState.EventStates.IsCompleted(runner.CoreEvent.EventId.Value)) return false;
            callbackQueued = true;
            exitStarted = Time.realtimeSinceStartupAsDouble;
            exitBlackFramePresented = false;
            downIdentity = null; downWasComplete = false; heldSeconds = 0;
            return true;
        }

        private Rect SequentialTalkPanel()
        {
            float width = viewSize.x - 104;
            float height = Mathf.Max(110, 59 + Style(20, GameTextRole.Story).CalcHeight(new GUIContent(resolvedText), width));
            return new Rect(32, viewSize.y - height - 24, viewSize.x - 64, height);
        }

        private Rect SequentialNarrationPanel()
        {
            float width = Mathf.Min(850, viewSize.x - 64);
            float height = Mathf.Max(105, Style(20, GameTextRole.Story).CalcHeight(new GUIContent(resolvedText), width - 44) + 44);
            float y = (viewSize.y - height) * .5f;
            return new Rect((viewSize.x - width) * .5f, Mathf.Max(84, y), width, height);
        }

        private Rect SequentialRetainedPanel() => IsDialogue(CurrentLine) ? SequentialTalkPanel() : SequentialNarrationPanel();

        private void RecordPresentedTextPanel(Rect panel, bool spoken, int lineCount, string speaker)
        {
            if (spoken)
            {
                PresentedDialoguePanelRect = panel;
                PresentedDialogueLineCount = lineCount;
                PresentedDialogueSpeaker = speaker ?? "";
            }
            else
            {
                PresentedNarrationPanelRect = panel;
                PresentedNarrationLineCount = lineCount;
            }
        }

        private void DrawSequentialGroup(bool repaint, DialogueSceneFrame sceneFrame)
        {
            string visible = VisibleSequentialText();
            bool spoken = IsDialogue(CurrentLine);
            Rect panel = SequentialRetainedPanel();

            if (IsPortraitVisible)
            {
                Rect portrait = DialogueScenePresentation.PortraitRect(viewSize);
                if (repaint) PresentedPortraitRect = portrait;
                var image = SequentialPortrait;
                if (image != null) SceneUiDrawing.DrawSprite(portrait, image, ScaleMode.ScaleToFit);
            }

            DrawPanel(panel, theme.Panel);
            if (repaint) RecordPresentedTextPanel(panel, spoken, groupEndIndex - lineIndex + 1, CurrentSpeaker);
            if (spoken)
            {
                DrawLabel(new Rect(panel.x + 20, panel.y + 13, panel.width - 40, 24), CurrentSpeaker, Style(17, GameTextRole.Title));
                DrawLabel(new Rect(panel.x + 20, panel.y + 38, panel.width - 40, panel.height - 51), visible, Style(20, GameTextRole.Story), resolvedText);
            }
            else DrawLabel(new Rect(panel.x + 22, panel.y + 22, panel.width - 44, panel.height - 44), visible, Style(20, GameTextRole.Story), resolvedText);
            if (repaint && IsChoiceNode(node)) PresentedRetainedPanelRect = SequentialRetainedPanel();
            if (IsTextComplete && !choicePopupOpen)
            {
                var hint = Style(14, GameTextRole.Interface, TextAnchor.MiddleRight);
                GameGuiTheme.SetTextColors(hint, Color.white);
                DrawLabel(new Rect(viewSize.x - 146, viewSize.y - 28, 110, 24), "다음", hint);
            }
            if (repaint && IsTextComplete && !choicePopupOpen && groupEndIndex + 1 == variant.Lines.Count &&
                sceneFrame.CanInteract && sceneFrame.ContentAlpha >= .999f)
                sequentialFinalFrameNode = node.NodeId.Value;
        }
    }
}
