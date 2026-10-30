using System;
using System.Collections.Generic;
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
        // Only the unmodified v3 manuscript uses its approved composite reading groups.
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

        private DialoguePresentationLine SequentialActiveLine
        {
            get
            {
                if (variant?.Lines == null || variant.Lines.Count == 0) return null;
                if (IsTextComplete || choicePopupOpen) return variant.Lines[variant.Lines.Count - 1];
                int visible = VisibleSequentialText().Length, offset = 0;
                DialoguePresentationLine active = null;
                foreach (var line in variant.Lines)
                {
                    if (visible <= offset) break;
                    active = line;
                    offset += DialogueTextTokenResolver.Resolve(line.Text, runner.RunState).Length + 1;
                }
                return active;
            }
        }

        private string VisibleSequentialText()
        {
            int count = Mathf.FloorToInt(shownElements);
            return choicePopupOpen || count >= textElements.Length ? resolvedText :
                resolvedText.Substring(0, textElements[Mathf.Max(0, count)]);
        }

        private bool ConfirmPresentedSequentialPerformance()
        {
            if (runner == null || !runner.UsesDeferredPerformance || runner.IsCurrentPerformanceConfirmed) return true;
            if (node == null || !IsTextComplete || sequentialFinalFrameNode != node.NodeId.Value) return false;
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
            float height = 26;
            foreach (var line in variant.Lines)
            {
                if (!IsDialogue(line)) continue;
                string full = DialogueTextTokenResolver.Resolve(line.Text, runner.RunState);
                height += 25 + Style(20, GameTextRole.Story).CalcHeight(new GUIContent(full), width) + 8;
            }
            height = Mathf.Max(110, height);
            return new Rect(32, viewSize.y - height - 24, viewSize.x - 64, height);
        }

        private Rect SequentialNarrationPanel(bool hasDialogue)
        {
            float width = Mathf.Min(850, viewSize.x - 64);
            var texts = new List<string>();
            foreach (var line in variant.Lines)
                if (!IsDialogue(line)) texts.Add(DialogueTextTokenResolver.Resolve(line.Text, runner.RunState));
            float height = Mathf.Max(105, Style(20, GameTextRole.Story).CalcHeight(new GUIContent(string.Join("\n", texts)), width - 44) + 44);
            float y = hasDialogue ? Mathf.Min(viewSize.y * .38f, SequentialTalkPanel().y - height - 22) : (viewSize.y - height) * .5f;
            return new Rect((viewSize.x - width) * .5f, Mathf.Max(84, y), width, height);
        }

        private Rect SequentialRetainedPanel()
        {
            foreach (var line in variant.Lines)
                if (IsDialogue(line)) return SequentialTalkPanel();
            return SequentialNarrationPanel(false);
        }

        private void DrawSequentialGroup(bool repaint, DialogueSceneFrame sceneFrame)
        {
            string visible = VisibleSequentialText();
            int offset = 0;
            bool hasDialogue = false, hasNarration = false;
            var textByLine = new Dictionary<DialoguePresentationLine, string>();
            foreach (var line in variant.Lines)
            {
                string full = DialogueTextTokenResolver.Resolve(line.Text, runner.RunState);
                int length = Mathf.Clamp(visible.Length - offset, 0, full.Length);
                textByLine[line] = full.Substring(0, length);
                offset += full.Length + 1;
                if (IsDialogue(line)) hasDialogue = true; else hasNarration = true;
            }

            if (IsPortraitVisible)
            {
                Rect portrait = DialogueScenePresentation.PortraitRect(viewSize);
                if (repaint) PresentedPortraitRect = portrait;
                var image = SequentialPortrait;
                if (image != null) SceneUiDrawing.DrawSprite(portrait, image, ScaleMode.ScaleToFit);
            }

            if (hasNarration)
            {
                Rect panel = SequentialNarrationPanel(hasDialogue);
                DrawPanel(panel, theme.Panel);
                var all = new List<string>(); var revealed = new List<string>();
                foreach (var line in variant.Lines)
                    if (!IsDialogue(line))
                    {
                        all.Add(DialogueTextTokenResolver.Resolve(line.Text, runner.RunState));
                        revealed.Add(textByLine[line]);
                    }
                DrawLabel(new Rect(panel.x + 22, panel.y + 22, panel.width - 44, panel.height - 44),
                    string.Join("\n", revealed), Style(20, GameTextRole.Story), string.Join("\n", all));
            }
            if (hasDialogue)
            {
                Rect panel = SequentialTalkPanel();
                DrawPanel(panel, theme.Panel);
                float y = panel.y + 13;
                foreach (var line in variant.Lines)
                {
                    if (!IsDialogue(line)) continue;
                    string full = DialogueTextTokenResolver.Resolve(line.Text, runner.RunState);
                    string speaker = DialogueTextTokenResolver.Resolve(line.SpeakerLabel, runner.RunState);
                    DrawLabel(new Rect(panel.x + 20, y, panel.width - 40, 24),
                        textByLine[line].Length > 0 ? speaker : "", Style(17, GameTextRole.Title), speaker);
                    y += 25;
                    float height = Style(20, GameTextRole.Story).CalcHeight(new GUIContent(full), panel.width - 40) + 7;
                    DrawLabel(new Rect(panel.x + 20, y, panel.width - 40, height), textByLine[line], Style(20, GameTextRole.Story), full);
                    y += height + 8;
                }
            }
            if (repaint && IsChoiceNode(node)) PresentedRetainedPanelRect = SequentialRetainedPanel();
            if (IsTextComplete && !choicePopupOpen)
            {
                var hint = Style(14, GameTextRole.Interface, TextAnchor.MiddleRight);
                GameGuiTheme.SetTextColors(hint, Color.white);
                DrawLabel(new Rect(viewSize.x - 146, viewSize.y - 28, 110, 24), "다음", hint);
            }
            if (repaint && IsTextComplete && !choicePopupOpen && sceneFrame.CanInteract && sceneFrame.ContentAlpha >= .999f)
                sequentialFinalFrameNode = node.NodeId.Value;
        }
    }
}
