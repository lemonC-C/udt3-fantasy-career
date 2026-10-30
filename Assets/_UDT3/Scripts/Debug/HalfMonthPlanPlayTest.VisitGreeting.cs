using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;

namespace UDT3.DebugTools
{
    public sealed partial class HalfMonthPlanPlayTest
    {
        private VisitGreetingDefinition visitGreeting;
        private bool visitGreetingReviewed;
        private List<VisitGreetingDefinition> visitGreetings;
        public VisitGreetingDefinition VisitGreeting => visitGreeting;

        private void BindVisitGreeting(PlanActivityCard activity)
        {
            visitGreetingReviewed = false;
            if (routineDialogue != null || IsAwaitingRoutineSituation || CurrentVisitFacts == null ||
                !CurrentVisitFacts.CanMeetUnderCurrentPolicy || CurrentVisitFacts.DialogueVisitOrdinal < 3) return;
            try
            {
                if (visitGreetings == null)
                {
                    visitGreetings = new List<VisitGreetingDefinition>();
                    var owners = new HashSet<string>(); var ids = new HashSet<string>();
                    foreach (var asset in Resources.LoadAll<TextAsset>("VisitGreetings"))
                    {
                        var definition = VisitGreetingDefinition.FromJson(asset.text);
                        if (definition == null || !owners.Add(definition.NpcId) || !ids.Add(definition.GreetingId))
                            throw new InvalidOperationException("Duplicate greeting owner or ID.");
                        visitGreetings.Add(definition);
                    }
                }
                visitGreeting = visitGreetings.Find(d => d.NpcId == activity.OwnerNpcId.Value && d.ActivityId == activity.ActivityId.Value);
                if (visitGreeting == null) return;
                var lines = new List<string>();
                foreach (var line in visitGreeting.Lines) lines.Add(line.Text);
                // Presentation only: replay the greeting after reload; never grant conversation effects.
                visitPreview = new VisitDialoguePreview(lines);
                IsRoutineDialogueUnavailable = false;
            }
            catch (Exception e) { BlockLifeRestore("반복 방문 인사 연결 실패: " + e.Message); }
        }

        private void DrawVisitGreeting()
        {
            var line = visitGreeting.Lines[VisitDialogueLineIndex];
            bool narration = line.SpeakerKind != "Dialogue";
            Rect panel = VisitTextPanel(narration); Box(panel, UDT3.UI.DialogueVisuals.Surface);
            if(!narration)UDT3.UI.DialogueVisuals.Header(panel,line.SpeakerLabel,section);
            float y = panel.y + (narration ? 22 : 44);
            var style = new GUIStyle(UDT3.UI.DialogueVisuals.TextStyle(body)) { font = typography.StoryFont, fontSize = 13, wordWrap = true };
            if (narration) style.alignment = TextAnchor.MiddleLeft;
            ResultLabel(new Rect(panel.x + 20, y, panel.width - 78, panel.yMax - y - 14), RevealVisitText(line.Text), style);
            DrawVisitNextHint(new Rect(panel.xMax - 130, panel.yMax - 52, 110, 36));
            if (Event.current.type == EventType.Repaint) PresentedActivityResultText = RevealVisitText(line.Text);
        }
    }
}
