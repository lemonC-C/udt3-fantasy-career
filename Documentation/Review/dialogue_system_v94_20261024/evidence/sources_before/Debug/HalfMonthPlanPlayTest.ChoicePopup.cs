using System.Collections.Generic;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.UI;

namespace UDT3.DebugTools
{
    public sealed partial class HalfMonthPlanPlayTest
    {
        // A visual context only. It is derived from approved source and is never written into RunState.
        private string lifeChoiceKey;
        private double lifeChoiceOpenedAt;
        private string lifeChoiceText = "", lifeChoiceSpeaker = "";
        private bool lifeChoiceNarration;
        public Rect PresentedChoicePopupRect { get; private set; }
        public Rect PresentedChoiceRetainedPanelRect { get; private set; }
        public bool ChoicePopupTextsFit { get; private set; } = true;
        public string RetainedChoiceText { get { SyncLifeChoicePopup(); return lifeChoiceText; } }
        public bool IsChoicePopupOpen { get { SyncLifeChoicePopup(); return !string.IsNullOrEmpty(lifeChoiceKey); } }
        public bool IsChoicePopupReady => IsChoicePopupOpen && IsLifeChoiceInputReady &&
            (IsChiefOnboardingChoosing ? IsChiefSceneReady : IsVisitInteractionReady);

        private string CurrentLifeChoiceKey()
        {
            if (IsChiefOnboardingPending && IsChiefOnboardingChoosing)
                return "chief:" + chiefNodeId + ":choice";
            if (IsVisitPresentation && !HasPendingVisitPrelude && visitGreeting == null &&
                routineDialogue != null && !routineDialogue.IsComplete && routineDialogue.CurrentNode.Kind == "Choice")
                return HalfMonthOffset + ":" + resultActivitySlot + ":" + routineDialogue.Definition.SceneId + ":" +
                    routineDialogue.Progress.NodeId + ":" + visitEntryStart;
            return null;
        }

        private void SyncLifeChoicePopup()
        {
            string next = CurrentLifeChoiceKey();
            if (lifeChoiceKey == next) return;
            lifeChoiceKey = next; lifeChoiceOpenedAt = Time.realtimeSinceStartupAsDouble;
            lifeChoiceText = lifeChoiceSpeaker = ""; lifeChoiceNarration = false;
            dialoguePointerSnapshot = null;
            if (next == null) return;
            if (IsChiefOnboardingChoosing)
            {
                var source = ChiefNode;
                var seen = new HashSet<string>();
                while (source != null && source.lines.Length == 0 && seen.Add(source.id))
                {
                    ChiefOnboardingNode prior = null;
                    foreach (var candidate in chiefOnboarding.nodes)
                    {
                        bool connected = candidate.next == source.id ||
                            candidate.targets != null && System.Array.IndexOf(candidate.targets, source.id) >= 0;
                        if (!connected) continue;
                        if (prior != null) { prior = null; break; }
                        prior = candidate;
                    }
                    source = prior;
                }
                if (source != null && source.lines.Length > 0)
                {
                    ParseChiefPresentationLine(source.lines[source.lines.Length - 1],
                        out lifeChoiceSpeaker, out lifeChoiceText, out lifeChoiceNarration);
                    ApplyAuthoredChoiceContext("chief:"+source.id+":"+(source.lines.Length-1),source.lines[source.lines.Length-1]);
                }
                return;
            }
            // Resume a pending choice without replaying its predecessor or inventing any line.
            RoutineDialogueNode predecessor = null;
            foreach (var candidate in routineDialogue.Definition.Nodes)
                if (candidate.NextNodeId == routineDialogue.Progress.NodeId)
                {
                    if (predecessor != null) return; // Ambiguous provenance: no fabricated retained text.
                    predecessor = candidate;
                }
            if (predecessor == null) return;
            var lines = predecessor.NodeId == routineDialogue.Definition.OpeningNodeId && routineDialogue.Progress.UsesConditionalOpening
                ? predecessor.ConditionalOpening.Lines : predecessor.Lines;
            if (lines.Count == 0) return;
            var line = lines[lines.Count - 1];
            lifeChoiceNarration = line.SpeakerKind != "Dialogue";
            lifeChoiceSpeaker = lifeChoiceNarration ? "" : line.SpeakerLabel;
            lifeChoiceText = CleanLifeQuote(DialogueTextTokenResolver.Resolve(line.Text, lifeRunState));
            ApplyAuthoredChoiceContext("routine:"+routineDialogue.Definition.SceneId+":"+predecessor.NodeId+":"+
                (predecessor.NodeId==routineDialogue.Definition.OpeningNodeId&&routineDialogue.Progress.UsesConditionalOpening?"opening:":"lines:")+(lines.Count-1),line.Text);
        }

        private void ApplyAuthoredChoiceContext(string key,string original) {
            var asset=DialogueSequenceManuscript.Find(key,original);if(asset==null||asset.pages.Length==0)return;
            if(asset.omitted){lifeChoiceText=lifeChoiceSpeaker="";lifeChoiceNarration=false;return;}
            var page=asset.pages[asset.pages.Length-1];
            lifeChoiceText=CleanLifeQuote(DialogueTextTokenResolver.Resolve(page.TextThroughReading(page.ReadingCount-1),lifeRunState));
            lifeChoiceSpeaker=DialogueTextTokenResolver.Resolve(page.speaker,lifeRunState);lifeChoiceNarration=!page.dialogue;
        }

        private static string CleanLifeQuote(string value){value=(value??"").Trim();if(value.Length>=2 && ((value[0]=='“'&&value[value.Length-1]=='”')||(value[0]=='"'&&value[value.Length-1]=='"')))return value.Substring(1,value.Length-2);return value;}

        private bool IsLifeChoiceInputReady
        {
            get
            {
                SyncLifeChoicePopup();
                return lifeChoiceKey != null && !IsSaveBlocked && !IsCoreInputLocked() &&
                    DialogueSceneFrame.CanInteract &&
                    Time.realtimeSinceStartupAsDouble - lifeChoiceOpenedAt >= ChoicePopupPresentation.RevealDuration;
            }
        }

        private void DrawLifeChoicePopup(IReadOnlyList<ChoicePopupOption> options, System.Action<int> choose)
        {
            SyncLifeChoicePopup();
            Rect retained = string.IsNullOrEmpty(lifeChoiceText) ? Rect.zero : VisitTextPanel(lifeChoiceNarration);
            if (retained.width > 0)
            {
                Box(retained, card, "ChoiceRetainedDialogue");
                if (lifeChoiceSpeaker.Length > 0)
                    Label(new Rect(retained.x + 20, retained.y + 12, retained.width - 40, 26), lifeChoiceSpeaker, section, "ChoiceRetainedSpeaker");
                float y = retained.y + (lifeChoiceSpeaker.Length > 0 ? 44 : 22);
                var style = new GUIStyle(body) { font = typography.StoryFont, fontSize = 16, wordWrap = true, alignment = TextAnchor.MiddleLeft };
                Label(new Rect(retained.x + 20, y, retained.width - 170, retained.yMax - y - 14), lifeChoiceText, style, "ChoiceRetainedText");
            }
            int clicked = ChoicePopupPresentation.Draw(new Vector2(viewWidth, viewHeight), retained, options,
                typography, lifeChoiceOpenedAt, IsChoicePopupReady, out Rect popup, out bool fits);
            if (Event.current.type == EventType.Repaint)
            {
                PresentedChoicePopupRect = popup;
                PresentedChoiceRetainedPanelRect = retained;
                ChoicePopupTextsFit = fits;
                PresentedActivityResultText = lifeChoiceText;
            }
            if (clicked >= 0) choose(clicked);
        }
    }
}
