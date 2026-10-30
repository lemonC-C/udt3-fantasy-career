using System;
using System.Collections.Generic;
using UDT3.Core;
using UDT3.State;

namespace UDT3.Runtime
{
    /// <summary>
    /// Executes an authored life dialogue without touching Core cursors or settling activities.
    /// Mutations belong to the shared RunState. The caller must save each successful command,
    /// block input on a save failure and retry persistence, never replay the command's effects.
    /// </summary>
    public sealed class RoutineDialogueSession
    {
        private readonly RunState runState;
        public RoutineDialogueDefinition Definition { get; }
        public RoutineDialogueProgress Progress { get; }
        public RoutineDialogueNode CurrentNode => Definition.FindNode(Progress.NodeId);
        public bool IsComplete => Progress.CompletionCommitted;
        public IReadOnlyList<RoutineDialogueChoice> Choices => CurrentNode.Choices;
        public IReadOnlyList<RoutineDialogueLine> CurrentLines => LinesFor(CurrentNode);
        public RoutineDialogueLine CurrentLine => CurrentNode.Kind == "Choice" ? null : CurrentLines[Progress.LineIndex];
        public string CurrentText => DialogueTextTokenResolver.Resolve(CurrentLine?.Text ?? "", runState);
        public bool CanComplete => !IsComplete && CurrentNode.Kind == "End" && Progress.LineIndex == CurrentLines.Count - 1;

        private RoutineDialogueSession(RoutineDialogueDefinition definition, RunState state, RoutineDialogueProgress progress)
        { Definition = definition; runState = state; Progress = progress; }

        public static bool TryBegin(RoutineDialogueDefinition definition, RunState state,
            int halfMonthOffset, int slotIndex, string activityId, bool npcPresent, bool npcNotUrgent,
            bool eligibleGeneralContext, out RoutineDialogueSession session, out string reason)
            => TryBeginWithSituation(definition,state,halfMonthOffset,slotIndex,activityId,npcPresent,npcNotUrgent,
                eligibleGeneralContext,null,out session,out reason);

        public static bool TryBeginWithSituation(RoutineDialogueDefinition definition, RunState state,
            int halfMonthOffset, int slotIndex, string activityId, bool npcPresent, bool npcNotUrgent,
            bool eligibleGeneralContext, RoutineDialogueSituation situation, out RoutineDialogueSession session, out string reason)
        {
            session = null;
            if (!CanBeginWithSituation(definition,state,halfMonthOffset,slotIndex,activityId,npcPresent,npcNotUrgent,
                eligibleGeneralContext,situation,out reason)) return false;
            if (!ResolveOpening(definition,state,out bool conditional,out reason)) return false;
            var progress = new RoutineDialogueProgress(definition.SceneId, definition.ContentVersion, halfMonthOffset,
                slotIndex, activityId, definition.NpcId, definition.OpeningNodeId, conditional,definition.Repeatable,situation,definition.OrdinaryRevisit);
            state.RoutineDialogue.Begin(progress);
            session = new RoutineDialogueSession(definition, state, progress);
            reason = "";
            return true;
        }

        /// <summary>Pure eligibility check shared by explicit and automatic selection.</summary>
        public static bool CanBeginWithSituation(RoutineDialogueDefinition definition, RunState state,
            int halfMonthOffset, int slotIndex, string activityId, bool npcPresent, bool npcNotUrgent,
            bool eligibleGeneralContext, RoutineDialogueSituation situation, out string reason)
        {
            if (!ValidateDefinition(definition, out reason) ||
                !CheckContext(definition, state, halfMonthOffset, slotIndex, activityId, eligibleGeneralContext, out reason)) return false;
            if (!npcPresent || !npcNotUrgent) return Fail("NPC_UNAVAILABLE", out reason);
            RoutineDialogueState dialogues = state.RoutineDialogue;
            if (dialogues.HasActive && (!dialogues.Active.CompletionCommitted ||
                dialogues.Active.MatchesOwner(halfMonthOffset, slotIndex, activityId))) return Fail("DIALOGUE_ALREADY_ACTIVE", out reason);
            if (dialogues.HasCompletedOwner(halfMonthOffset,slotIndex,activityId)) return Fail("ACTIVITY_DIALOGUE_ALREADY_COMPLETED",out reason);
            if (!definition.Repeatable && dialogues.FindCompleted(definition.SceneId) != null) return Fail("SCENE_ALREADY_COMPLETED", out reason);
            if (!CheckSituation(definition,state,slotIndex,situation,out reason))return false;
            if (definition.RequiresKnownFirstGeneralConversation &&
                (!dialogues.HistoryKnown || dialogues.HasCompletedForNpc(definition.NpcId))) return Fail("FIRST_VISIT_NOT_KNOWN", out reason);
            if (!definition.SupportsStage(state.RelationStates.GetStageOrDefault(definition.NpcId))) return Fail("STAGE_NOT_SUPPORTED", out reason);
            return ResolveOpening(definition,state,out _,out reason);
        }

        public static bool TryRestore(RoutineDialogueDefinition definition, RunState state,
            int halfMonthOffset, int slotIndex, string activityId, bool eligibleGeneralContext,
            out RoutineDialogueSession session, out string reason)
        {
            session = null;
            if (!ValidateDefinition(definition, out reason) ||
                !CheckContext(definition, state, halfMonthOffset, slotIndex, activityId, eligibleGeneralContext, out reason)) return false;
            RoutineDialogueProgress progress = state.RoutineDialogue.Active;
            if (progress == null || !progress.MatchesOwner(halfMonthOffset, slotIndex, activityId) ||
                progress.SceneId != definition.SceneId || progress.NpcId != definition.NpcId) return Fail("DIALOGUE_OWNER_MISMATCH", out reason);
            if (progress.ContentVersion != definition.ContentVersion) return Fail("DIALOGUE_CONTENT_VERSION_MISMATCH", out reason);
            if(progress.Repeatable!=definition.Repeatable || progress.OrdinaryRevisit!=definition.OrdinaryRevisit ||
                !CheckSituation(definition,state,slotIndex,progress.Situation,out reason,progress.CompletionCommitted))
                return Fail("DIALOGUE_SITUATION_MISMATCH",out reason);
            if (!progress.IsValid || !state.RoutineDialogue.ValidateEnvelope(state.LifeProgress, state.LifeCoreVisitActive, state.MemoryState))
                return Fail("DIALOGUE_STATE_INVALID", out reason);
            if (!progress.CompletionCommitted && !definition.SupportsStage(state.RelationStates.GetStageOrDefault(definition.NpcId)))
                return Fail("STAGE_NOT_SUPPORTED", out reason);
            var savedAlternate = definition.FindNode(definition.OpeningNodeId).ConditionalOpening;
            if (progress.UsesConditionalOpening && (savedAlternate == null || !savedAlternate.HasPayload))
                return Fail("DIALOGUE_OPENING_MISMATCH", out reason);
            // A finished last activity may be restored after the scheduled Core changed event facts.
            // Its opening remains the one actually played; completion is never reinterpreted as a new visit.
            if (!progress.CompletionCommitted)
            {
                if (!ResolveOpening(definition, state, out bool conditional, out reason)) return false;
                if (conditional != progress.UsesConditionalOpening) return Fail("DIALOGUE_OPENING_MISMATCH", out reason);
            }
            var restored = new RoutineDialogueSession(definition, state, progress);
            if (!restored.IsCursorReachable()) return Fail("DIALOGUE_CURSOR_INVALID", out reason);
            if (progress.CompletionCommitted && (restored.CurrentNode.Kind != "End" ||
                progress.LineIndex != restored.CurrentLines.Count - 1)) return Fail("DIALOGUE_COMPLETION_CURSOR_INVALID", out reason);
            if (progress.CompletionCommitted && state.RoutineDialogue.FindOccurrence(progress).CompletionGlobalTagId !=
                (definition.CompletionGlobalTagId ?? "")) return Fail("DIALOGUE_COMPLETION_EFFECT_MISMATCH", out reason);
            session = restored;
            reason = "";
            return true;
        }

        public bool TryAdvance(string expectedNodeId, int expectedLineIndex, out string reason)
        {
            if (!CheckCommand(expectedNodeId, expectedLineIndex, out reason)) return false;
            if (IsComplete) return Fail("DIALOGUE_COMPLETED", out reason);
            if (CurrentNode.Kind == "Choice") return Fail("CHOICE_REQUIRED", out reason);
            if (Progress.LineIndex + 1 < CurrentLines.Count)
                Progress.Move(Progress.NodeId, Progress.LineIndex + 1);
            else if (CurrentNode.Kind == "End") return Fail("COMPLETION_REQUIRED", out reason);
            else Progress.Move(CurrentNode.NextNodeId, 0);
            reason = "";
            return true;
        }

        public bool TryChoose(string expectedNodeId, string choiceId, out string reason)
        {
            if (!CheckCommand(expectedNodeId, 0, out reason)) return false;
            if (IsComplete || CurrentNode.Kind != "Choice" || !string.IsNullOrEmpty(Progress.ChoiceId))
                return Fail("CHOICE_NOT_AVAILABLE", out reason);
            foreach (var choice in Choices)
                if (choice.ChoiceId == choiceId)
                {
                    Progress.Choose(choiceId, choice.NextNodeId);
                    reason = "";
                    return true;
                }
            return Fail("CHOICE_NOT_FOUND", out reason);
        }

        public bool TryComplete(string expectedNodeId, int expectedLineIndex, bool eligibleGeneralContext,
            out bool newlyCompleted, out string reason)
        {
            newlyCompleted = false;
            if (!CheckCommand(expectedNodeId, expectedLineIndex, out reason)) return false;
            if (!eligibleGeneralContext) return Fail("GENERAL_CONTEXT_REQUIRED", out reason);
            if (IsComplete)
            {
                var prior = runState.RoutineDialogue.FindOccurrence(Progress);
                if (prior == null || !prior.Matches(Progress)) return Fail("DIALOGUE_COMPLETION_MISMATCH", out reason);
                reason = "";
                return true;
            }
            if (!CanComplete || (!Definition.ChoiceFree && string.IsNullOrEmpty(Progress.ChoiceId))) return Fail("DIALOGUE_NOT_AT_END", out reason);
            if (runState.RoutineDialogue.HasCompletedOwner(Progress.HalfMonthOffset,Progress.SlotIndex,Progress.ActivityId))
                return Fail("ACTIVITY_DIALOGUE_ALREADY_COMPLETED", out reason);
            if (!Definition.Repeatable && runState.RoutineDialogue.FindCompleted(Definition.SceneId) != null) return Fail("SCENE_ALREADY_COMPLETED", out reason);
            int slotCount=runState.LifeProgress?.ActivityIds?.Count ?? 0;
            if(slotCount<=0 || Progress.HalfMonthOffset > (int.MaxValue-Progress.SlotIndex)/slotCount)
                return Fail("DIALOGUE_INTERACTION_INDEX_INVALID",out reason);
            int interactionIndex=Progress.HalfMonthOffset*slotCount+Progress.SlotIndex;
            string affinitySource="VISIT:"+Progress.HalfMonthOffset+":"+Progress.SlotIndex+":"+Progress.ActivityId+":"+Definition.SceneId;
            if(!TrustQuestService.CanRecordScheduledAffinity(runState,Definition.NpcId,4,interactionIndex,affinitySource,out reason))return false;
            // All rejection happens before publishing either the completion or its authored effect.
            // One completed interaction adds familiarity, never Trust/Stage/Job/Style.
            if (!string.IsNullOrWhiteSpace(Definition.CompletionGlobalTagId))
            {
                bool added = runState.MemoryState.SetGlobalTag(new StableId(Definition.CompletionGlobalTagId), true, out string tagResult);
                if (!added && tagResult != MemoryState.SetResultAlreadySet)
                    return Fail("DIALOGUE_COMPLETION_EFFECT_FAILED", out reason);
            }
            if(!TrustQuestService.TryRecordScheduledAffinity(runState,Definition.NpcId,4,interactionIndex,affinitySource,out _,out reason))return false;
            runState.RoutineDialogue.Commit(Progress, Definition.CompletionGlobalTagId);
            newlyCompleted = true;
            reason = "";
            return true;
        }

        private bool CheckCommand(string nodeId, int lineIndex, out string reason)
        {
            if(runState.VisitPrelude!=null && !runState.VisitPrelude.Completed)return Fail("PRELUDE_PENDING",out reason);
            if (!ReferenceEquals(runState.RoutineDialogue.Active, Progress) || Progress.NodeId != nodeId ||
                Progress.LineIndex != lineIndex) return Fail("STALE_DIALOGUE_COMMAND", out reason);
            if (!CheckContext(Definition, runState, Progress.HalfMonthOffset, Progress.SlotIndex,
                Progress.ActivityId, true, out reason)) return false;
            reason = "";
            return true;
        }

        private IReadOnlyList<RoutineDialogueLine> LinesFor(RoutineDialogueNode node) =>
            node.NodeId == Definition.OpeningNodeId && Progress.UsesConditionalOpening
                ? node.ConditionalOpening.Lines : node.Lines;

        private bool IsCursorReachable()
        {
            RoutineDialogueNode node = Definition.FindNode(Definition.OpeningNodeId);
            bool chose = false;
            for (int i = 0; i < Definition.Nodes.Count; i++)
            {
                if (node.NodeId == Progress.NodeId)
                    return chose == !string.IsNullOrEmpty(Progress.ChoiceId) &&
                        (node.Kind == "Choice" ? Progress.LineIndex == 0 : Progress.LineIndex < LinesFor(node).Count);
                if (node.Kind == "End") return false;
                if (node.Kind == "Choice")
                {
                    RoutineDialogueChoice selected = null;
                    foreach (var choice in node.Choices) if (choice.ChoiceId == Progress.ChoiceId) selected = choice;
                    if (selected == null) return false;
                    chose = true;
                    node = Definition.FindNode(selected.NextNodeId);
                }
                else node = Definition.FindNode(node.NextNodeId);
            }
            return false;
        }

        private static bool ResolveOpening(RoutineDialogueDefinition definition, RunState state, out bool conditional, out string reason)
        {
            var alternate = definition.FindNode(definition.OpeningNodeId).ConditionalOpening;
            conditional = alternate != null && alternate.HasPayload && state.EventStates.IsCompleted(alternate.RequiredCompletedEventId);
            if ((definition.RequiresActualPlayerName || (conditional && alternate.RequiresActualPlayerName)) && string.IsNullOrWhiteSpace(state.PlayerState.PlayerName))
                return Fail("PLAYER_NAME_REQUIRED", out reason);
            reason = "";
            return true;
        }

        private static bool CheckSituation(RoutineDialogueDefinition definition,RunState state,int slot,
            RoutineDialogueSituation situation,out string reason,bool completedOccurrence = false)
        {
            if (definition.OrdinaryRevisit)
            {
                if (situation != null && situation.HasPayload) return Fail("UNEXPECTED_DIALOGUE_SITUATION", out reason);
                var firstConversation = state.RoutineDialogue.FindCompleted(definition.RequiredCompletedSceneId);
                if (!state.RoutineDialogue.HistoryKnown || firstConversation == null || firstConversation.Repeatable ||
                    firstConversation.NpcId != definition.NpcId) return Fail("PRIOR_DIALOGUE_REQUIRED", out reason);
                int trustStars = state.TrustQuests?.GetTrustStars(definition.NpcId) ?? -1;
                if (!completedOccurrence && (definition.AfterFirstTrust ? trustStars < 1 : trustStars != 0))
                    return Fail("ORDINARY_REVISIT_TRUST_CHANGED", out reason);
                if (IsImmediateRepeatBlocked(definition, state, state.HalfMonthIndex, slot))
                    return Fail("IMMEDIATE_REPEAT_BLOCKED", out reason);
                reason = "";
                return true;
            }
            if(!definition.RequiresExplicitSituation)
            {
                if(situation!=null && situation.HasPayload)return Fail("UNEXPECTED_DIALOGUE_SITUATION",out reason);
                reason="";return true;
            }
            if(situation==null || !situation.IsValidFor(definition.SceneId,definition.ContentVersion) ||
                situation.ConfirmedText!=definition.SituationText)return Fail("EXPLICIT_SITUATION_REQUIRED",out reason);
            if (situation.IsProductionRevisit && (!RoutineDialogueAutoSelector.IsApprovedProductionRevisit(definition) ||
                !state.RoutineDialogue.HistoryKnown)) return Fail("PRODUCTION_REVISIT_CONTRACT_REQUIRED", out reason);
            var first=state.RoutineDialogue.FindCompleted(definition.RequiredCompletedSceneId);
            if(first==null || first.Repeatable || first.NpcId!=definition.NpcId)return Fail("PRIOR_DIALOGUE_REQUIRED",out reason);
            if(!string.IsNullOrEmpty(definition.RequiredPriorChoiceId) &&
                (first.ChoiceId!=definition.RequiredPriorChoiceId || first.OpeningMode!=definition.RequiredPriorOpeningMode))
                return Fail("PRIOR_CHOICE_PROVENANCE_REQUIRED",out reason);
            int ordinal=RoutineVisitFacts.CountDialogueVisits(state,definition.ActivityId,slot);
            if(ordinal!=definition.RequiredVisitOrdinal)return Fail("VISIT_ORDINAL_NOT_SUPPORTED",out reason);
            if(IsImmediateRepeatBlocked(definition,state,state.HalfMonthIndex,slot))return Fail("IMMEDIATE_REPEAT_BLOCKED",out reason);
            reason="";return true;
        }

        public static bool IsImmediateRepeatBlocked(RoutineDialogueDefinition definition, RunState state, int offset, int slot)
        {
            if (!definition.AvoidImmediateRepeat) return false;
            var history = state.RoutineDialogue.Completed;
            for (int i = history.Count - 1; i >= 0; i--)
            {
                var prior = history[i];
                if (prior.NpcId != definition.NpcId || (prior.HalfMonthOffset == offset && prior.SlotIndex == slot)) continue;
                return prior.SceneId == definition.SceneId;
            }
            return false;
        }

        private static bool CheckContext(RoutineDialogueDefinition definition, RunState state,
            int offset, int slot, string activityId, bool eligibleGeneralContext, out string reason)
        {
            if (!eligibleGeneralContext) return Fail("GENERAL_CONTEXT_REQUIRED", out reason);
            if(state?.FindVisitAbsence(offset,slot,activityId)!=null)return Fail("NPC_UNAVAILABLE",out reason);
            if (state?.RoutineDialogue == null || state.PlayerState == null || state.MemoryState == null ||
                state.RelationStates == null || state.EventStates == null) return Fail("DIALOGUE_STATE_MISSING", out reason);
            if (!state.RoutineDialogue.ValidateEnvelope(state.LifeProgress, state.LifeCoreVisitActive, state.MemoryState))
                return Fail("DIALOGUE_STATE_INVALID", out reason);
            if (state.LifeCoreVisitActive || state.HalfMonthIndex != offset || activityId != definition.ActivityId ||
                state.LifeProgress?.Settlement == null || slot != state.LifeProgress.Settlement.NextSlotIndex - 1 ||
                !RoutineDialogueState.ReceiptMatches(state.LifeProgress, offset, slot, activityId))
                return Fail("DIALOGUE_ACTIVITY_RECEIPT_MISMATCH", out reason);
            reason = "";
            return true;
        }

        private static bool ValidateDefinition(RoutineDialogueDefinition definition, out string reason)
        {
            if (definition == null) return Fail("DIALOGUE_DEFINITION_MISSING", out reason);
            try { definition.Validate(); reason = ""; return true; }
            catch (ArgumentException exception) { return Fail(exception.Message, out reason); }
        }

        private static bool Fail(string failure, out string reason) { reason = failure; return false; }
    }
}
