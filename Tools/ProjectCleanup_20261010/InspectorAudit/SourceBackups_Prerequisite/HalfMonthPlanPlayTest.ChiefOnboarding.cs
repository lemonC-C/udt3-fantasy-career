using System;
using UnityEngine;
using UDT3.Core;

namespace UDT3.DebugTools
{
    public sealed partial class HalfMonthPlanPlayTest
    {
        // Additive technical IDs: no general conversation receipt, relationship or rewards.
        public const string ChiefOnboardingCompleteTag = "TAG_FLOW_CHIEF_ONBOARDING_COMPLETED";
        public const string ChiefOnboardingRequiredTag = "TAG_FLOW_CHIEF_ONBOARDING_REQUIRED";
        [SerializeField] private bool requireChiefOnboarding;
        [NonSerialized] private ChiefOnboardingData chiefOnboarding;
        private string chiefNodeId;
        private int chiefLine;
        private int chiefFirstChoice = -1, chiefSecondChoice = -1;
        private bool chiefVisitPicker;
        public bool IsChiefOnboardingPending => requireChiefOnboarding &&
            (lifeRunState?.MemoryState?.ContainsGlobalTag(ChiefOnboardingRequiredTag) ?? false) &&
            !(lifeRunState?.MemoryState?.ContainsGlobalTag(ChiefOnboardingCompleteTag) ?? false);
        public string ChiefOnboardingNodeId => chiefNodeId;
        public bool IsChiefOnboardingChoosing => ChiefNode != null && chiefLine >= ChiefNode.lines.Length && ChiefNode.options.Length > 0;
        public bool CanFinishChiefOnboarding => ChiefNode != null && chiefLine >= ChiefNode.lines.Length && ChiefNode.next == "" && ChiefNode.options.Length == 0;
        public string ChiefOnboardingLine => ChiefNode != null && chiefLine < ChiefNode.lines.Length ? ChiefNode.lines[chiefLine] : "";
        private ChiefOnboardingNode ChiefNode => chiefOnboarding == null ? null : Array.Find(chiefOnboarding.nodes, n => n.id == chiefNodeId);
        private bool IsChiefDialogueLineActive => IsChiefOnboardingPending && ChiefNode != null && !IsChiefOnboardingChoosing;

        private void ResetChiefOnboardingCursor()
        {
            chiefOnboarding = null; chiefNodeId = null; chiefLine = 0;
            chiefFirstChoice = chiefSecondChoice = -1; chiefVisitPicker = false;
        }

        public void ConfigureFlowOnboarding()
        {
            if (gameObject.activeInHierarchy) throw new InvalidOperationException("생활 활성화 전에 첫 촌장 대화를 설정해야 합니다.");
            requireChiefOnboarding = true;
            useHomeHub = true;
            startingGold = 0;
        }

        public bool OpenChiefOnboardingVisitPicker()
        {
            if (!IsChiefOnboardingPending || IsCoreInputLocked() || chiefNodeId != null) return false;
            if(!AcknowledgeActivityMenu("VISIT"))return false;
            if(useHomeHub && IsHomePanel)ShowScreen(PlanScreen.ActivityKinds);
            chiefVisitPicker = true; selectedModeId = "VISIT";
            return true;
        }

        public bool StartChiefOnboarding()
        {
            if (!IsChiefOnboardingPending || IsCoreInputLocked() || !chiefVisitPicker || chiefNodeId != null) return false;
            var source = Resources.Load<TextAsset>("FlowOnboarding/ChiefOnboarding");
            if (source == null) { BlockLifeRestore("촌장 첫 대화 승인 자료가 연결되지 않았습니다."); return false; }
            chiefOnboarding = JsonUtility.FromJson<ChiefOnboardingData>(source.text);
            if (chiefOnboarding == null || chiefOnboarding.nodes == null || chiefOnboarding.nodes.Length == 0)
            { BlockLifeRestore("촌장 첫 대화 자료를 확인해 주세요."); return false; }
            chiefNodeId = "OPEN"; chiefLine = 0;
            return true;
        }

        public bool ChooseChiefOnboarding(int index)
        {
            if (!IsChiefOnboardingPending || IsCoreInputLocked() || !IsChiefOnboardingChoosing || index < 0 || index >= ChiefNode.options.Length) return false;
            if (chiefNodeId == "FIRST") chiefFirstChoice = index;
            else chiefSecondChoice = index;
            chiefNodeId = ChiefNode.targets[index]; chiefLine = 0;
            return true;
        }

        public bool AdvanceChiefOnboarding()
        {
            if (!IsChiefOnboardingPending || IsCoreInputLocked() || ChiefNode == null || IsChiefOnboardingChoosing) return false;
            if (chiefLine < ChiefNode.lines.Length)
            {
                chiefLine++;
                if (chiefLine < ChiefNode.lines.Length || ChiefNode.options.Length > 0) return true;
            }
            if (!string.IsNullOrEmpty(ChiefNode.next)) { chiefNodeId = ChiefNode.next; chiefLine = 0; return true; }
            if (chiefFirstChoice < 0 || chiefSecondChoice < 0) return false;
            var memory = lifeRunState.MemoryState;
            memory.SetGlobalTag(new StableId(ChiefOnboardingCompleteTag), true, out _);
            memory.SetGlobalTag(new StableId("TAG_FLOW_CHIEF_ONBOARDING_FIRST_" + (chiefFirstChoice + 1)), true, out _);
            memory.SetGlobalTag(new StableId("TAG_FLOW_CHIEF_ONBOARDING_SECOND_" + (chiefSecondChoice + 1)), true, out _);
            // Keep the draft/date/resources/relations intact. Failed saves block all input until retry.
            if (!SaveLifeProgress("CHIEF_ONBOARDING_COMPLETED")) return false;
            ResetChiefOnboardingCursor();
            ShowScreen(useHomeHub ? PlanScreen.Home : PlanScreen.Calendar);
            feedback = "마을 사람들을 만나보자.";
            return true;
        }

        public bool IsActivityModeOpen(string modeId)
        {
            if (IsChiefOnboardingPending) return modeId == "VISIT";
            foreach (var activity in catalog.Cards)
                if (activity.ModeId.Value == modeId && IsActivityAvailable(activity.ActivityId.Value)) return true;
            return false;
        }

        private void DrawChiefOnboarding()
        {
            if (chiefNodeId == null)
            {
                if (chiefVisitPicker) DrawTrainingScreen();
                else DrawActivityKindsScreen();
                return;
            }
            PageBody("촌장 이드로");
            if (IsChiefOnboardingChoosing)
            {
                float width = Mathf.Min(740, viewWidth - 64);
                var choiceStyle = new GUIStyle(button) { font = typography.ChoiceFont, wordWrap = true, fontSize = 14, alignment = TextAnchor.MiddleLeft, padding = new RectOffset(18,18,8,8) };
                float rowHeight = 42;
                foreach (string option in ChiefNode.options)
                    rowHeight = Mathf.Max(rowHeight, choiceStyle.CalcHeight(new GUIContent(option), width - 32));
                float height = 32 + ChiefNode.options.Length * (rowHeight + 8);
                Rect panel = new Rect((viewWidth - width) * .5f, viewHeight - height - 24, width, height);
                Box(panel, card);
                for (int i = 0; i < ChiefNode.options.Length; i++)
                    if (Button(new Rect(panel.x + 16, panel.y + 16 + i * (rowHeight + 8), width - 32, rowHeight), ChiefNode.options[i], choiceStyle))
                    { ChooseChiefOnboarding(i); break; }
                return;
            }
            string line = ChiefOnboardingLine;
            int separator = line.IndexOf(" | ", StringComparison.Ordinal);
            bool narration = line.StartsWith("연출") || line.StartsWith("안내") || separator < 0;
            Rect textPanel = VisitTextPanel(narration);
            Box(textPanel, card);
            string speaker = separator < 0 || narration ? "" : line.Substring(0, separator);
            string text = separator < 0 ? line : line.Substring(separator + 3);
            if (speaker != "") Label(new Rect(textPanel.x + 20, textPanel.y + 12, textPanel.width - 40, 26), speaker, section);
            float textY = textPanel.y + (speaker == "" ? 22 : 44);
            var dialogueStyle = new GUIStyle(body) { font = typography.StoryFont, fontSize = 16, wordWrap = true, alignment = TextAnchor.MiddleLeft };
            ResultLabel(new Rect(textPanel.x + 20, textY, textPanel.width - 170, textPanel.yMax - textY - 14), RevealVisitText(text), dialogueStyle);
            DrawVisitNextHint(new Rect(textPanel.xMax - 130, textPanel.yMax - 52, 110, 36));
        }

        [Serializable] private sealed class ChiefOnboardingData { public ChiefOnboardingNode[] nodes; }
        [Serializable] private sealed class ChiefOnboardingNode
        {
            public string id, next;
            public string[] lines, options, targets;
        }
    }
}
