using System;
using UnityEngine;
using UDT3.Core;
using UDT3.UI;

namespace UDT3.DebugTools
{
    public sealed partial class HalfMonthPlanPlayTest
    {
        // Onboarding receipts are separate from general conversation and calendar activity receipts.
        public const string ChiefOnboardingCompleteTag = "TAG_FLOW_CHIEF_ONBOARDING_COMPLETED";
        public const string ChiefOnboardingFamiliarityTag = "TAG_FLOW_CHIEF_ONBOARDING_FAMILIARITY_RECORDED";
        public const string ChiefOnboardingRequiredTag = "TAG_FLOW_CHIEF_ONBOARDING_REQUIRED";
        [SerializeField] private bool requireChiefOnboarding;
        [NonSerialized] private ChiefOnboardingData chiefOnboarding;
        private string chiefNodeId;
        private int chiefLine;
        private int chiefFirstChoice = -1, chiefSecondChoice = -1;
        private bool chiefVisitPicker;
        public bool RequiresChiefOnboarding => requireChiefOnboarding;
        public bool IsChiefOnboardingPending => requireChiefOnboarding &&
            (lifeRunState?.MemoryState?.ContainsGlobalTag(ChiefOnboardingRequiredTag) ?? false) &&
            !(lifeRunState?.MemoryState?.ContainsGlobalTag(ChiefOnboardingCompleteTag) ?? false);
        public string ChiefOnboardingNodeId => chiefNodeId;
        public bool IsChiefOnboardingChoosing => ChiefNode != null && chiefLine >= ChiefNode.lines.Length && ChiefNode.options.Length > 0;
        public bool CanFinishChiefOnboarding => ChiefNode != null && chiefLine >= ChiefNode.lines.Length && ChiefNode.next == "" && ChiefNode.options.Length == 0;
        public string ChiefOnboardingLine => ChiefNode != null && chiefLine < ChiefNode.lines.Length ? ChiefNode.lines[chiefLine] : "";
        private ChiefOnboardingNode ChiefNode => chiefOnboarding == null ? null : Array.Find(chiefOnboarding.nodes, n => n.id == chiefNodeId);
        private bool IsChiefDialogueLineActive => IsChiefOnboardingPending && ChiefNode != null && !IsChiefOnboardingChoosing && !chiefExitPending;
        public bool IsChiefNpcSpeaking
        {
            get
            {
                if (!IsChiefDialogueLineActive) return false;
                ReadChiefPresentationLine(out string speaker, out _, out bool narration);
                return !narration && speaker == "이드로";
            }
        }

        private void ReadChiefPresentationLine(out string speaker, out string text, out bool narration)
        {
            ParseChiefPresentationLine(ChiefOnboardingLine, out speaker, out text, out narration);
        }

        private static void ParseChiefPresentationLine(string line, out string speaker, out string text, out bool narration)
        {
            speaker = ""; text = line;
            int separator = line.IndexOf(" | ", StringComparison.Ordinal);
            if (separator >= 0)
            {
                speaker = line.Substring(0, separator).Trim();
                text = line.Substring(separator + 3);
            }
            else
            {
                // Three approved branches use Speaker “text” rather than Speaker | text.
                int quote = line.IndexOf('“');
                if (quote > 0)
                {
                    string prefix = line.Substring(0, quote).Trim();
                    if (prefix == "이드로" || prefix == "나")
                    { speaker = prefix; text = line.Substring(quote); }
                }
            }
            narration = speaker.Length == 0 || speaker == "연출" || speaker == "안내";
            if (narration) speaker = "";
        }

        private void DrawChiefPortrait(string speaker)
        {
            Rect portrait = DialogueScenePresentation.PortraitRect(new Vector2(viewWidth, viewHeight));
            Sprite image = FlowNpcActor.Find("NPC_CHIEF")?.portrait;
            if (image == null) image = GetComponentInParent<FlowSceneController>()?.npcMedia?.Find("NPC_CHIEF")?.portraitSprite;
            if (image != null)
            { SceneUiDrawing.DrawSprite(portrait, image, ScaleMode.ScaleToFit); return; }
            if (activityVisuals != null)
                foreach (ActivityVisual visual in activityVisuals)
                    if (visual != null && visual.activityId == "ACT_VISIT_CHIEF" && visual.npcPortrait != null)
                    { SceneUiDrawing.DrawTexture(portrait, visual.npcPortrait, ScaleMode.ScaleToFit); return; }
            Box(portrait, glassCard);
            Label(portrait, speaker + "\n이미지 준비 중", centeredBody);
        }

        private void ResetChiefOnboardingCursor()
        {
            chiefGuideContent = null;
            economyGuideContent = null;
            authoredDialogue?.ResetContext();
            chiefOnboarding = null; chiefNodeId = null; chiefLine = 0;
            chiefFirstChoice = chiefSecondChoice = -1; chiefVisitPicker = false;
            chiefExitPending = false;
            chiefGuidePopupStarted = -1;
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
            if (IsChiefVisitGuidePopupOpen || !IsChiefOnboardingPending || IsCoreInputLocked() || chiefNodeId != null) return false;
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
            chiefEntryStart = Time.realtimeSinceStartupAsDouble;
            visitReturnStart = -1;
            return true;
        }

        public bool ChooseChiefOnboarding(int index)
        {
            if (!IsChiefOnboardingPending || !IsChiefSceneReady || !IsLifeChoiceInputReady || IsCoreInputLocked() || !IsChiefOnboardingChoosing || index < 0 || index >= ChiefNode.options.Length) return false;
            if (chiefNodeId == "FIRST") chiefFirstChoice = index;
            else chiefSecondChoice = index;
            chiefNodeId = ChiefNode.targets[index]; chiefLine = 0;
            return true;
        }

        public bool AdvanceChiefOnboarding()
        {
            if(authoredDialogue!=null && authoredDialogue.Active)return false;
            if (!IsChiefOnboardingPending || !IsChiefSceneReady || !IsVisitTextComplete || IsCoreInputLocked() || ChiefNode == null || IsChiefOnboardingChoosing) return false;
            if (chiefLine < ChiefNode.lines.Length)
            {
                chiefLine++;
                if (chiefLine < ChiefNode.lines.Length || ChiefNode.options.Length > 0) return true;
            }
            if (!string.IsNullOrEmpty(ChiefNode.next)) { chiefNodeId = ChiefNode.next; chiefLine = 0; return true; }
            if (chiefFirstChoice < 0 || chiefSecondChoice < 0) return false;
            if(!TryRecordChiefOnboardingFamiliarity())return false;
            UDT3.Runtime.DemoLifeTendency.Record(lifeRunState, "DEMO_CHIEF_FIRST_" + (chiefFirstChoice + 1),
                ChiefChoiceObservationContext(true));
            UDT3.Runtime.DemoLifeTendency.Record(lifeRunState, "DEMO_CHIEF_SECOND_" + (chiefSecondChoice + 1),
                ChiefChoiceObservationContext(false));
            var memory = lifeRunState.MemoryState;
            memory.SetGlobalTag(new StableId(ChiefOnboardingCompleteTag), true, out _);
            memory.SetGlobalTag(new StableId("TAG_FLOW_CHIEF_ONBOARDING_FIRST_" + (chiefFirstChoice + 1)), true, out _);
            if(chiefSecondChoice==0)memory.SetGlobalTag(new StableId("TAG_FLOW_CHIEF_ONBOARDING_SECOND_1"),true,out _);
            else memory.SetGlobalTag(new StableId(ChiefSelfPreparationTag),true,out _);
            memory.SetGlobalTag(new StableId(ChiefOnboardingV2CompleteTag),true,out _);
            memory.SetGlobalTag(new StableId(ChiefScheduleGuideStartedTag),true,out _);
            memory.SetGlobalTag(new StableId(EconomyGuideEligibleTag),true,out _);
            // Commit once as before. Retain only the presentation until its background exit completes.
            chiefExitPending = true;
            visitExitStart = Time.realtimeSinceStartupAsDouble;
            visitExitBlackPresented = false;
            visitExitAction = () =>
            {
                ResetChiefOnboardingCursor();
                RestoreChiefFirstGuidePresentation();
                feedback = "";
            };
            return SaveLifeProgress("CHIEF_ONBOARDING_COMPLETED");
        }

        private UDT3.Runtime.DemoLifeTendency.ObservationContext ChiefChoiceObservationContext(bool first)
        {
            string nodeId = first ? "FIRST" : "SECOND" + (chiefFirstChoice + 1);
            var node = Array.Find(chiefOnboarding.nodes, entry => entry.id == nodeId);
            int count = node?.options?.Length ?? 0;
            var choices = new string[count];
            for (int i = 0; i < count; i++)
                choices[i] = (first ? "DEMO_CHIEF_FIRST_" : "DEMO_CHIEF_SECOND_") + (i + 1);
            return new UDT3.Runtime.DemoLifeTendency.ObservationContext {
                halfMonthOffset = lifeRunState.HalfMonthIndex,
                slotIndex = -1,
                contentVersion = chiefOnboarding.contentVersion,
                sceneId = "IDRO_ONBOARDING",
                nodeId = nodeId,
                activityId = "",
                forced = count < 2,
                availabilityKnown = node?.options != null,
                availableChoiceIds = choices
            };
        }

        private bool TryRecordChiefOnboardingFamiliarity()
        {
            var memory=lifeRunState.MemoryState;
            if(memory.ContainsGlobalTag(ChiefOnboardingFamiliarityTag))return true;
            var relation=lifeRunState.RelationStates.GetOrCreate("NPC_CHIEF");
            int before=relation.Familiarity;
            if(!UDT3.Runtime.TrustQuestService.TryRecordUnscheduledAffinity(lifeRunState,"NPC_CHIEF",1,
                "CHIEF_ONBOARDING",out _,out _))
            { BlockLifeRestore("이드로 친밀도 기록 범위를 확인해 주세요.");return false; }
            memory.SetGlobalTag(new StableId(ChiefOnboardingFamiliarityTag),true,out _);
            Debug.Log($"[UDT3] NPC Familiarity | Source:CHIEF_ONBOARDING | NPC:NPC_CHIEF | Before:{before} | After:{relation.Familiarity}",this);
            return true;
        }

        private bool RestoreChiefOnboardingFamiliarity()
        {
            if(!requireChiefOnboarding || !lifeRunState.MemoryState.ContainsGlobalTag(ChiefOnboardingCompleteTag) ||
                lifeRunState.MemoryState.ContainsGlobalTag(ChiefOnboardingFamiliarityTag))return true;
            if(!TryRecordChiefOnboardingFamiliarity())return false;
            return SaveLifeProgress("CHIEF_ONBOARDING_FAMILIARITY_RESTORED");
        }

        public bool IsActivityModeOpen(string modeId)
        {
            if(modeId=="EXPLORE" && !UDT3.Runtime.DemoExperiencePolicy.ExplorationAvailable)return false;
            if (IsChiefOnboardingPending) return modeId == "VISIT";
            if(IsChiefScheduleGuideBlocking)return IsChiefGuidedSelectionPending && !chiefExitPending && !IsChiefFirstGuidePopupOpen && modeId==ChiefActiveGuideModeId;
            if (modeId == "REQUEST_WORK") return true;
            foreach (var activity in catalog.Cards)
                if (activity.ModeId.Value == modeId && IsActivityAvailable(activity.ActivityId.Value)) return true;
            return false;
        }

        private void DrawChiefOnboarding()
        {
            if(HasAuthoredChiefLine())return;
            if (chiefNodeId == null)
            {
                if (chiefVisitPicker) DrawTrainingScreen();
                else DrawActivityKindsScreen();
                return;
            }
            if (IsChiefOnboardingChoosing)
            {
                var options = new ChoicePopupOption[ChiefNode.options.Length];
                for (int i = 0; i < options.Length; i++) options[i] = new ChoicePopupOption(ChiefNode.options[i]);
                DrawLifeChoicePopup(options, index => ChooseChiefOnboarding(index));
                return;
            }
            ReadChiefPresentationLine(out string speaker, out string text, out bool narration);
            if (IsChiefNpcSpeaking) DrawChiefPortrait(speaker);
            Rect textPanel = VisitTextPanel(narration);
            Box(textPanel, UDT3.UI.DialogueVisuals.Surface);
            if(speaker!="")DialogueVisuals.Header(textPanel,speaker,section);
            float textY = textPanel.y + (speaker == "" ? 22 : 44);
            var dialogueStyle = new GUIStyle(UDT3.UI.DialogueVisuals.TextStyle(body)) { font = typography.StoryFont, fontSize = 13, wordWrap = true, alignment = TextAnchor.MiddleLeft };
            ResultLabel(new Rect(textPanel.x + 20, textY, textPanel.width - 78, textPanel.yMax - textY - 14), RevealVisitText(text), dialogueStyle);
            DrawVisitNextHint(new Rect(textPanel.xMax - 130, textPanel.yMax - 52, 110, 36));
        }

        [Serializable] private sealed class ChiefOnboardingData { public int contentVersion; public ChiefOnboardingNode[] nodes; }
        [Serializable] private sealed class ChiefOnboardingNode
        {
            public string id, next;
            public string[] lines, options, targets;
        }
    }
}
