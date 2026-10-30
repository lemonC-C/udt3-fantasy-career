using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.UI;
using UDT3.State;

namespace UDT3.DebugTools
{
    public sealed partial class HalfMonthPlanPlayTest
    {
        private RoutineDialogueSession routineDialogue;
        [NonSerialized] private List<RoutineDialogueDefinition> routineDefinitions;
        [SerializeField] private bool enableRoutineSituationTest;
        [SerializeField] private bool enableStage1RoutineTest;
        [SerializeField] private bool enableStage1EntryTest;
        [SerializeField] private bool enableStage1MemoryTest;
        [SerializeField] private bool enableNpc13SituationTest;
        [SerializeField] private bool enableRoutineAutomaticTest;
        [SerializeField] private bool enableVisitAbsenceTest;
        public bool VisitAbsenceTestEnabled => enableVisitAbsenceTest;
        public bool IsCurrentVisitAbsent => CurrentVisitFacts?.NpcPresent == false;
        private bool automaticSelectionNeedsCheckpoint;
        public bool AutomaticTestEnabled => enableRoutineAutomaticTest;
        private readonly List<RoutineDialogueDefinition> situationCandidates = new List<RoutineDialogueDefinition>();
        public IReadOnlyList<RoutineDialogueDefinition> SituationCandidates => situationCandidates.AsReadOnly();
        public bool IsAwaitingRoutineSituation => enableRoutineSituationTest && !enableRoutineAutomaticTest && routineDialogue==null && situationCandidates.Count>0;
        public RoutineDialogueSession RoutineDialogue => routineDialogue;
        public bool IsRoutineDialogueUnavailable { get; private set; }
        public RoutineVisitFacts CurrentVisitFacts { get; private set; }
        public string RoutineUnavailableNotice => IsCurrentVisitAbsent ? "지금은 만날 수 없어요." : CurrentVisitFacts!=null && CurrentVisitFacts.DialogueVisitOrdinal>=3 &&
            CurrentVisitFacts.CompletedConversationsThisHalfMonth>=2
            ? "이번 반달의 대화를 모두 나눴어요." : "지금은 나눌 수 있는 대화가 없어요.";
        public bool HasPendingRoutineDialogue => visitPurchaseOpen || (visitGreeting != null && !visitGreetingReviewed) || IsAwaitingRoutineSituation || (lifeRunState?.RoutineDialogue?.HasActive == true &&
            !lifeRunState.RoutineDialogue.Active.CompletionCommitted);

        // This existing U8 host explicitly represents the post-prologue life test.
        // It does not write or invent a production onboarding completion flag.
        private bool IsGeneralConversationTestContext => PersistenceEnabled && CoreHost != null && !IsChiefOnboardingPending;

        private bool HasApprovedRoutineContent(PlanActivityCard activity) => IsGeneralConversationTestContext &&
            routineDefinitions != null && routineDefinitions.Exists(d => d.ActivityId == activity.ActivityId.Value && d.NpcId == activity.OwnerNpcId.Value);

        private void LoadRoutineDefinitions()
        {
            if (routineDefinitions != null) return;
            var loaded = new List<RoutineDialogueDefinition>();
            var scenes = new HashSet<string>(StringComparer.Ordinal);
            var sourceAssets = new HashSet<TextAsset>();
            var sources=new List<TextAsset>(Resources.LoadAll<TextAsset>("RoutineDialogues"));
            foreach (var entry in RoutineDialogueProductionCatalog.Entries)
            {
                TextAsset productionRevisit = Resources.Load<TextAsset>(entry.Resource);
                if (productionRevisit == null || !RoutineDialogueAutoSelector.IsApprovedProductionRevisit(
                    RoutineDialogueDefinition.FromJson(productionRevisit.text)))
                    throw new InvalidOperationException("승인된 재방문 대화 정의를 확인하지 못했습니다: " + entry.SceneId);
                sources.Add(productionRevisit);
            }
            if(enableRoutineSituationTest)sources.AddRange(Resources.LoadAll<TextAsset>("RoutineSituationTests"));
            if(enableRoutineSituationTest && enableStage1RoutineTest)sources.AddRange(Resources.LoadAll<TextAsset>("Stage1RoutineTests"));
            if(enableRoutineSituationTest && enableStage1MemoryTest)sources.AddRange(Resources.LoadAll<TextAsset>("Stage1MemoryTests"));
            if(enableRoutineSituationTest && enableStage1MicroTest)sources.AddRange(Resources.LoadAll<TextAsset>("Stage1MicroTests"));
            if(enableRoutineSituationTest && enableStage1EntryTest)sources.AddRange(Resources.LoadAll<TextAsset>("Stage1EntryTests"));
            if(enableRoutineSituationTest && enableNpc13SituationTest)sources.AddRange(Resources.LoadAll<TextAsset>("Npc13SituationTests"));
            foreach (TextAsset source in sources)
            {
                // Loading the same asset through the optional test directory is harmless.
                // A different asset with the same scene ID must still fail below.
                if (!sourceAssets.Add(source)) continue;
                RoutineDialogueDefinition definition = RoutineDialogueDefinition.FromJson(source.text);
                definition.Validate();
                if (!scenes.Add(definition.SceneId))
                    throw new InvalidOperationException("일반 대화 장면 ID가 중복되어 있습니다.");
                loaded.Add(definition);
            }
            routineDefinitions = loaded;
        }

        private void BindRoutineDialogue(PlanActivityCard activity, int slot)
        {
            situationCandidates.Clear();
            CurrentVisitFacts=null;
            if (lifeRunState == null || !PersistenceEnabled || lifeRunState.LifeCoreVisitActive) return;
            try
            {
                LoadRoutineDefinitions();
                // The activity receipt was just applied; validate dialogue ownership against that snapshot.
                lifeRunState.SetLifeProgress(progression.CaptureState(), HalfMonthOffset, false);
                if(!RoutineVisitFacts.TryCapture(lifeRunState,calendar,catalog,activity.ActivityId.Value,slot,
                    out var visitFacts,out string factsReason))
                {BlockLifeRestore("방문 상태를 확인하지 못했습니다: "+factsReason);return;}
                CurrentVisitFacts=visitFacts;
                if(!visitFacts.CanMeetUnderCurrentPolicy)return;
                var active = lifeRunState.RoutineDialogue.Active;
                if (lifeRunState.RoutineDialogue.HasActive && active.MatchesOwner(HalfMonthOffset, slot, activity.ActivityId.Value))
                {
                    RoutineDialogueDefinition savedDefinition = routineDefinitions.Find(d => d.SceneId == active.SceneId);
                    if (savedDefinition == null || savedDefinition.NpcId != activity.OwnerNpcId.Value ||
                        !RoutineDialogueSession.TryRestore(savedDefinition, lifeRunState,
                        HalfMonthOffset, slot, activity.ActivityId.Value, IsGeneralConversationTestContext,
                        out routineDialogue, out string restoreReason))
                    {
                        BlockLifeRestore("저장된 일반 대화를 복원하지 못했습니다. 콘텐츠와 저장을 확인해 주세요.");
                        return;
                    }
                    return;
                }
                if (lifeRunState.RoutineDialogue.HasActive)
                {
                    if (!active.CompletionCommitted)
                    {
                        BlockLifeRestore("마치지 않은 대화와 현재 활동 위치가 다릅니다. 저장을 유지합니다.");
                        return;
                    }
                    lifeRunState.RoutineDialogue.ClearCompletedActive();
                }
                if (RoutineDialogueAutoSelector.TrySelectOrdinaryRevisit(routineDefinitions, lifeRunState, HalfMonthOffset, slot,
                    activity.OwnerNpcId.Value, activity.ActivityId.Value, visitFacts.CanMeetUnderCurrentPolicy,
                    visitFacts.CanMeetUnderCurrentPolicy, IsGeneralConversationTestContext, out var ordinary, out _))
                {
                    if (!RoutineDialogueSession.TryBegin(ordinary, lifeRunState, HalfMonthOffset, slot, activity.ActivityId.Value,
                        visitFacts.CanMeetUnderCurrentPolicy, visitFacts.CanMeetUnderCurrentPolicy, IsGeneralConversationTestContext,
                        out routineDialogue, out string ordinaryReason)) throw new InvalidOperationException(ordinaryReason);
                    automaticSelectionNeedsCheckpoint = true;
                    return;
                }
                // Preserve the separate explicit/automatic test selectors and their source0 provenance.
                if (!enableRoutineSituationTest && !enableRoutineAutomaticTest &&
                    RoutineDialogueAutoSelector.TrySelectProductionRevisit(routineDefinitions, lifeRunState,
                    HalfMonthOffset, slot, visitFacts, IsGeneralConversationTestContext,
                    out var production, out var productionSituation, out _))
                {
                    if (!RoutineDialogueSession.TryBeginWithSituation(production, lifeRunState, HalfMonthOffset, slot,
                        activity.ActivityId.Value, visitFacts.CanMeetUnderCurrentPolicy, visitFacts.CanMeetUnderCurrentPolicy,
                        IsGeneralConversationTestContext, productionSituation, out routineDialogue, out string productionReason))
                        throw new InvalidOperationException(productionReason);
                    automaticSelectionNeedsCheckpoint = true;
                    return;
                }
                foreach (RoutineDialogueDefinition definition in routineDefinitions)
                {
                    if (definition.OrdinaryRevisit) continue;
                    if (definition.ActivityId != activity.ActivityId.Value || definition.NpcId != activity.OwnerNpcId.Value) continue;
                    if(definition.RequiresExplicitSituation)
                    {
                        if(enableRoutineSituationTest && lifeRunState.RoutineDialogue.FindCompleted(definition.RequiredCompletedSceneId)!=null &&
                            visitFacts.MatchesStoredPrerequisites(definition,out _) &&
                            RoutineDialogueSession.CanBeginWithSituation(definition,lifeRunState,HalfMonthOffset,slot,activity.ActivityId.Value,
                                visitFacts.CanMeetUnderCurrentPolicy,visitFacts.CanMeetUnderCurrentPolicy,IsGeneralConversationTestContext,
                                new RoutineDialogueSituation(definition.SceneId,definition.ContentVersion,definition.SituationText),out _))
                            situationCandidates.Add(definition);
                        continue;
                    }
                    // Presence/availability are explicit prototype inputs. No random absence or story facts are generated.
                    if (RoutineDialogueSession.TryBegin(definition, lifeRunState, HalfMonthOffset, slot,
                        activity.ActivityId.Value, visitFacts.CanMeetUnderCurrentPolicy, visitFacts.CanMeetUnderCurrentPolicy, IsGeneralConversationTestContext,
                        out routineDialogue, out string reason)) return;
                    if (reason != "FIRST_VISIT_NOT_KNOWN" && reason != "SCENE_ALREADY_COMPLETED" &&
                        reason != "STAGE_NOT_SUPPORTED" && reason != "PLAYER_NAME_REQUIRED" &&
                        reason != "NPC_UNAVAILABLE" && reason != "GENERAL_CONTEXT_REQUIRED" && reason != "ACTIVITY_DIALOGUE_ALREADY_COMPLETED")
                    {
                        BlockLifeRestore("일반 대화 시작 상태를 확인하지 못했습니다: " + reason);
                        return;
                    }
                }
                if(enableRoutineAutomaticTest)
                {
                    var profile=RoutineAutomaticTestProfile.Load();
                    var confirmed=profile.Confirm(routineDefinitions,activity.OwnerNpcId.Value,HalfMonthOffset);
                    var eligibleDefinitions=routineDefinitions.FindAll(d=>!d.Repeatable || visitFacts.MatchesStoredPrerequisites(d,out _));
                    if(RoutineDialogueAutoSelector.TrySelect(eligibleDefinitions,lifeRunState,HalfMonthOffset,slot,
                        activity.OwnerNpcId.Value,activity.ActivityId.Value,visitFacts.CanMeetUnderCurrentPolicy,visitFacts.CanMeetUnderCurrentPolicy,IsGeneralConversationTestContext,
                        confirmed,out var selected,out var situation,out _))
                    {
                        if(!RoutineDialogueSession.TryBeginWithSituation(selected,lifeRunState,HalfMonthOffset,slot,
                            activity.ActivityId.Value,visitFacts.CanMeetUnderCurrentPolicy,visitFacts.CanMeetUnderCurrentPolicy,IsGeneralConversationTestContext,situation,out routineDialogue,out string failure))
                            throw new InvalidOperationException("Automatic eligibility changed: "+failure);
                        automaticSelectionNeedsCheckpoint=true;
                    }
                    situationCandidates.Clear();
                }
            }
            catch (Exception exception)
            {
                BlockLifeRestore("일반 대화 연결 실패: " + exception.Message);
            }
        }

        public bool ChooseRoutineSituation(string sceneId)
        {
            if(!IsAwaitingRoutineSituation || !IsVisitReady || IsCoreInputLocked())return false;
            var definition=situationCandidates.Find(d=>d.SceneId==sceneId);
            if(definition==null)return false;
            var situation=new RoutineDialogueSituation(definition.SceneId,definition.ContentVersion,definition.SituationText);
            if(!RoutineDialogueSession.TryBeginWithSituation(definition,lifeRunState,HalfMonthOffset,ResultActivitySlot,
                definition.ActivityId,true,true,IsGeneralConversationTestContext,situation,out routineDialogue,out string reason))
            {feedback=reason;return false;}
            situationCandidates.Clear();IsRoutineDialogueUnavailable=false;
            return SaveLifeProgress("ROUTINE_SITUATION_SELECTED");
        }

        private void DrawRoutineSituationPicker()
        {
            float width=Mathf.Min(740,viewWidth-64), height=300;
            var panel=new Rect((viewWidth-width)*.5f,viewHeight-height-24,width,height);
            Box(panel,card);
            Label(new Rect(panel.x+16,panel.y+12,width-32,30),"재방문 테스트 · 상황 선택",section);
            Label(new Rect(panel.x+16,panel.y+44,width-32,30),"실제 날씨·일정을 생성하지 않는 별도 검증입니다.",small);
            for(int i=0;i<situationCandidates.Count;i++)
            {
                var definition=situationCandidates[i];
                int columns = situationCandidates.Count > 4 ? 3 : 2;
                float columnWidth = (width - 32 - (columns - 1) * 8) / columns;
                var rect=new Rect(panel.x+16+(i%columns)*(columnWidth+8),panel.y+82+(i/columns)*100,columnWidth,90);
                var style=new GUIStyle(button){fontSize = 14,wordWrap=true};
                bool before=GUI.enabled;GUI.enabled=before && IsVisitReady && !IsCoreInputLocked();
                if(Button(rect,definition.SituationTitle,style))
                {ChooseRoutineSituation(definition.SceneId);GUI.enabled=before;break;}
                GUI.enabled=before;
                if(Event.current.type==EventType.Repaint)activityResultLabels.Add(definition.SituationTitle);
            }
        }

        public bool ChooseRoutineDialogueOption(string choiceId)
        {
            RoutineDialogueSession expected = routineDialogue;
            return ChooseRoutineDialogueOption(expected, expected?.Progress.NodeId, choiceId);
        }

        private bool ChooseRoutineDialogueOption(RoutineDialogueSession expected, string expectedNodeId, string choiceId)
        {
            if(HasPendingVisitPrelude)return false;
            if (!IsVisitReady || !IsLifeChoiceInputReady || IsCoreInputLocked() || expected == null ||
                !ReferenceEquals(expected, routineDialogue) || expected.IsComplete) return false;
            // Capture the displayed alternatives before TryChoose moves to the reply node.
            var availableChoices = new string[expected.Choices.Count];
            for (int i = 0; i < availableChoices.Length; i++) availableChoices[i] = expected.Choices[i].ChoiceId;
            var observationContext = new DemoLifeTendency.ObservationContext {
                halfMonthOffset = expected.Progress.HalfMonthOffset,
                slotIndex = expected.Progress.SlotIndex,
                contentVersion = expected.Definition.ContentVersion,
                sceneId = expected.Definition.SceneId,
                nodeId = expected.Progress.NodeId,
                activityId = expected.Progress.ActivityId,
                forced = availableChoices.Length < 2,
                availabilityKnown = true,
                availableChoiceIds = availableChoices
            };
            if (!expected.TryChoose(expectedNodeId, choiceId, out string reason))
            { feedback = reason; return false; }
            DemoLifeTendency.Record(lifeRunState, choiceId, observationContext);
            return SaveLifeProgress("ROUTINE_DIALOGUE_CHOICE");
        }

        public bool AdvanceRoutineDialogue()
        {
            if(HasPendingVisitPrelude)return AdvanceVisitPrelude();
            RoutineDialogueSession expected = routineDialogue;
            if (!IsVisitReady || IsCoreInputLocked() || expected == null) return false;
            if (expected.IsComplete) return QueueRoutineDialogueExit(expected);
            string node = expected.Progress.NodeId;
            int line = expected.Progress.LineIndex;
            if (expected.CanComplete)
            {
                int before=lifeRunState.RelationStates.GetFamiliarityOrDefault(expected.Definition.NpcId);
                if (!expected.TryComplete(node, line, IsGeneralConversationTestContext, out bool completed, out string reason))
                { feedback = reason; return false; }
                if(completed)Debug.Log($"[UDT3] NPC Familiarity | Source:VISIT_DIALOGUE | NPC:{expected.Definition.NpcId} | HalfMonth:{HalfMonthOffset} | Slot:{expected.Progress.SlotIndex} | Before:{before} | After:{lifeRunState.RelationStates.GetFamiliarityOrDefault(expected.Definition.NpcId)}",this);
                if (!SaveLifeProgress("ROUTINE_DIALOGUE_COMPLETED")) return false;
                return QueueRoutineDialogueExit(expected);
            }
            if (!expected.TryAdvance(node, line, out string advanceReason))
            { feedback = advanceReason; return false; }
            return SaveLifeProgress("ROUTINE_DIALOGUE_LINE");
        }

        private bool QueueRoutineDialogueExit(RoutineDialogueSession expectedDialogue)
        {
            if (!ReferenceEquals(expectedDialogue, routineDialogue) || !expectedDialogue.IsComplete ||
                IsCoreInputLocked() || visitExitAction != null) return false;
            if (TryOpenVisitPurchaseMenu()) return true;
            return BeginVisitResultPresentation();
        }

        private void DrawRoutineDialoguePanel()
        {
            if(HasPendingVisitPrelude){DrawVisitPrelude();return;}
            RoutineDialogueSession expected = routineDialogue;
            bool choosing = !expected.IsComplete && expected.CurrentNode.Kind == "Choice";
            var dialogueStyle = new GUIStyle(UDT3.UI.DialogueVisuals.TextStyle(body))
            { font = typography.StoryFont, fontSize = 13, wordWrap = true };
            if (choosing)
            {
                string expectedNode = expected.Progress.NodeId;
                var options = new ChoicePopupOption[expected.Choices.Count];
                for (int i = 0; i < expected.Choices.Count; i++)
                {
                    options[i] = new ChoicePopupOption(CleanLifeQuote(expected.Choices[i].Text));
                    if (Event.current.type == EventType.Repaint) activityResultLabels.Add(expected.Choices[i].Text);
                }
                DrawLifeChoicePopup(options, index => ChooseRoutineDialogueOption(expected, expectedNode, expected.Choices[index].ChoiceId));
                return;
            }
            var current = expected.CurrentLine;
            bool narration = current == null || current.SpeakerKind != "Dialogue";
            Rect textPanel = VisitTextPanel(narration);
            Box(textPanel, UDT3.UI.DialogueVisuals.Surface);
            string text = RevealVisitText(CleanLifeQuote(DialogueTextTokenResolver.Resolve(current?.Text ?? "", lifeRunState)));
            string speaker = current == null || current.SpeakerKind == "Narration" ? "" : current.SpeakerLabel;
            if (!string.IsNullOrEmpty(speaker))
                DialogueVisuals.Header(textPanel,speaker,section);
            float textY = textPanel.y + (string.IsNullOrEmpty(speaker) ? 22 : 44);
            if(narration)dialogueStyle.alignment=TextAnchor.MiddleLeft;
            ResultLabel(new Rect(textPanel.x + 20, textY, textPanel.width - 78, textPanel.yMax - textY - 14), text, dialogueStyle);
            if (!string.IsNullOrEmpty(visitExitFailure))
                Label(new Rect(textPanel.x + 20, textPanel.yMax - 24, textPanel.width - 78, 20), visitExitFailure, small);
            bool enabled = GUI.enabled;
            GUI.enabled = enabled && IsVisitReady && !IsCoreInputLocked();
            DrawVisitNextHint(new Rect(textPanel.xMax - 130, textPanel.yMax - 52, 110, 36));
            GUI.enabled = enabled;
            if (Event.current.type == EventType.Repaint) PresentedActivityResultText = text;
        }
    }
}
