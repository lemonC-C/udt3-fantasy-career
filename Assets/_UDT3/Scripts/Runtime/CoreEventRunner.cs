using System.Collections.Generic;
using UnityEngine;
using UDT3.Core;
using UDT3.State;

namespace UDT3.Runtime
{
    public class CoreEventRunner : MonoBehaviour
    {
        public const string BootModeUninitialized =
            "UNINITIALIZED";

        public const string BootModeNewRun =
            "NEW_RUN";

        public const string BootModeResume =
            "RESUME";

        public const string BootModeBlocked =
            "BLOCKED";

        public const string BootModeMemoryOnly =
            "MEMORY_ONLY";

        [SerializeField] private CoreEventDefinition coreEvent;

        [Header("Core Event Catalog - C02 Runtime Handoff")]
        [SerializeField] private CoreEventCatalog eventCatalog;

        // Component configuration, not RunState save data. Keep this through script reloads
        // so loss of a memory session can never fall back to the production disk slot.
        [SerializeField, HideInInspector] private bool memoryOnly;

        private RunState runState;
        private System.Func<RunState, string, bool> ownedCheckpointWriter;
        private string lastBootMode =
            BootModeUninitialized;

        public RunState RunState => runState;
        public CoreEventDefinition CoreEvent => coreEvent;
        public CoreEventCatalog EventCatalog => eventCatalog;
        public string LastBootMode => lastBootMode;
        public bool IsMemoryOnly => memoryOnly;
        public bool HasOwnedPersistence => ownedCheckpointWriter != null;
        public bool UsesDeferredPerformance => C01SequentialContent.IsSequential(coreEvent);
        public string CurrentPerformanceActionId => UsesDeferredPerformance && runState != null ?
            C01SequentialContent.PerformanceAction(coreEvent.FindNode(runState.CurrentNodeId.Value)) : "";
        public bool IsCurrentPerformanceConfirmed => !UsesDeferredPerformance || runState != null &&
            C01SequentialContent.IsConfirmed(runState, coreEvent.FindNode(runState.CurrentNodeId.Value));

        public bool ConfirmCurrentNodePerformance(string expectedNodeId)
        {
            if (!UsesDeferredPerformance || runState == null || expectedNodeId != runState.CurrentNodeId.Value ||
                !C01SequentialContent.Confirm(coreEvent, runState, coreEvent.FindNode(expectedNodeId), this)) return false;
            return TrySaveConfirmedCheckpoint("CORE_PRESENTATION_PERFORMED_V3");
        }

        // Save shape upgrade and meaning reconciliation are separate steps.
        // The caller supplies current content; no event-specific rule lives here.
        private bool TryReconcileSavedContent(CoreEventDefinition definition, RunState state, out string reason)
        {
            var definitions = eventCatalog != null ? eventCatalog.CoreEvents
                : (System.Collections.Generic.IReadOnlyList<CoreEventDefinition>)new[] { definition };
            var retired = new System.Collections.Generic.List<string>();
            if (eventCatalog?.RetiredJobIds != null)
                foreach (StableId id in eventCatalog.RetiredJobIds) retired.Add(id.Value);
            definitions = C01ContentVersionResolver.ForSavedCatalog(definitions, state);
            return CoreHistoryMigration.TryReconcile(state, definitions, retired, out reason);
        }

        // Presentation lookup only. A missing place does not advance, checkpoint,
        // reapply operations or change the legacy Runtime flow.
        public bool TryGetCurrentSceneLocation(out StableId locationId,
            out string source, out string reason)
        {
            locationId = default;
            source = "None";
            reason = "";
            if (runState == null || coreEvent == null)
            {
                reason = "Core Runtime context is not initialized.";
                return false;
            }
            if (runState.CurrentEventId.Value != coreEvent.EventId.Value)
            {
                reason = "Current Event does not match the bound Core definition.";
                return false;
            }
            return CoreSceneLocationResolver.TryResolve(coreEvent,
                runState.CurrentNodeId.Value, out locationId, out source, out reason);
        }

        // A life session owns its complete RunState and save destination. A restored
        // node is validated and bound without re-running any of its operations.
        public bool TryInitializeOwnedSession(CoreEventDefinition definition, RunState state,
            bool resume, System.Func<RunState, string, bool> checkpointWriter, out string reason)
        {
            memoryOnly = true;
            lastBootMode = BootModeMemoryOnly;
            reason = "";
            if (checkpointWriter == null || gameObject.activeInHierarchy || runState != null)
            { reason = "An inactive uninitialized runner and owner checkpoint writer are required."; return false; }
            if (!resume)
            {
                if (!TryInitializeMemorySession(definition, state, out reason)) return false;
                // Only an explicitly enabled owner run freezes rewards. Memory rehearsals and
                // historical entries stay outside this contract and never opt in implicitly.
                if (!CoreXpRewardService.TryFreezeForEntry(state, definition, out reason))
                {
                    runState = null;
                    lastBootMode = BootModeBlocked;
                    return false;
                }
            }
            else
            {
                if (!TryReconcileSavedContent(definition, state, out reason)) return false;
                if (!CoreEventResumeValidator.TryValidate(definition, state, out _, out reason)) return false;
                if (!CoreXpRewardService.Validate(state, out reason)) return false;
                coreEvent = definition;
                runState = state;
            }
            ownedCheckpointWriter = checkpointWriter;
            return true;
        }

        /// <summary>
        /// Starts one fresh Core event on a caller-owned state. Configure an inactive,
        /// uninitialized GameObject before activation. Failed attempts remain memory-only.
        /// This is a new opening entry, not a restore or a disk-save operation.
        /// </summary>
        public bool TryInitializeMemorySession(
            CoreEventDefinition definition,
            RunState initialState,
            out string reason)
        {
            // Set this before every validation: invalid input must never enable disk fallback.
            memoryOnly = true;
            lastBootMode = BootModeMemoryOnly;
            reason = "";

            if (gameObject.activeInHierarchy)
            {
                reason = "Memory session requires an inactive GameObject";
                return false;
            }
            if (runState != null)
            {
                reason = "Runner state already initialized";
                return false;
            }
            if (!CoreEventResumeValidator.TryValidate(
                definition, initialState, out CoreNode openingNode, out reason))
                return false;
            if (string.IsNullOrWhiteSpace(definition.OpeningNodeId.Value) ||
                initialState.CurrentNodeId.Value != definition.OpeningNodeId.Value ||
                initialState.EventStates.IsCompleted(definition.EventId.Value))
            {
                reason = "Memory session requires an uncompleted opening state";
                return false;
            }

            ActiveCoreEventState progress = initialState.ActiveCoreEventState;
            if (!string.IsNullOrEmpty(progress.ChosenResponsibilityId.Value) ||
                !string.IsNullOrEmpty(progress.PrimaryJobId.Value) ||
                !string.IsNullOrEmpty(progress.ChosenStyleChoiceId.Value) ||
                !string.IsNullOrEmpty(progress.StyleAxis.Value) ||
                !string.IsNullOrEmpty(progress.StyleSide.Value) ||
                progress.StatDepthReached.Value != "NONE" ||
                !string.IsNullOrEmpty(progress.StatIdUsed.Value) ||
                !string.IsNullOrEmpty(progress.ResultNodeId.Value))
            {
                reason = "Memory session requires clean active Core progress";
                return false;
            }

            if (!initialState.TryRegisterFreshCoreContent(definition, out reason)) return false;

            coreEvent = definition;
            runState = initialState;
            if (UsesDeferredPerformance) C01SequentialContent.CaptureEntry(runState);
            ApplyCurrentNodeOperations();
            Debug.Log(
                $"[UDT3] Memory Core Session Started | Event: {runState.CurrentEventId} | Node: {runState.CurrentNodeId} | DiskAccess: False",
                this);
            LogCurrentNodeStatus(openingNode);
            return true;
        }

        private void Start()
        {
            TryAutoBoot();
        }

        public bool TryAutoBoot()
        {
            if (memoryOnly)
            {
                lastBootMode = BootModeMemoryOnly;
                return runState != null;
            }

            string savePath =
                RunStateFileStore.GetDebugSavePath();

            if (!RunStateFileStore.DebugSaveExists())
            {
                InitializeRunner();

                if (runState == null)
                {
                    lastBootMode =
                        BootModeBlocked;

                    Debug.LogError(
                        "[UDT3] Auto Boot BLOCKED | Mode: NEW_RUN | Reason: INITIALIZE_FAILED",
                        this);

                    return false;
                }

                lastBootMode =
                    BootModeNewRun;

                Debug.Log(
                    $"[UDT3] Auto Boot New Run PASS | SaveExists: False | Event: {runState.CurrentEventId} | Node: {runState.CurrentNodeId} | SaveVersion: {runState.SaveVersion}",
                    this);

                return true;
            }

            if (!RunStateFileStore.TryLoad(
                savePath,
                out RunState loadedState,
                out long bytesRead))
            {
                runState = null;
                lastBootMode =
                    BootModeBlocked;

                Debug.LogError(
                    $"[UDT3] Auto Boot BLOCKED | Mode: RESUME | SaveExists: True | Reason: LOAD_FAILED | Path: {savePath}",
                    this);

                return false;
            }

            if (!TryActivateEventDefinition(
                    loadedState.CurrentEventId.Value,
                    out string activationReason))
            {
                runState = null;
                lastBootMode =
                    BootModeBlocked;

                Debug.LogError(
                    $"[UDT3] Auto Boot BLOCKED | Mode: RESUME | SaveExists: True | Reason: EVENT_DEFINITION_NOT_FOUND | Event: {loadedState.CurrentEventId} | Detail: {activationReason}",
                    this);

                return false;
            }

            if (!TryRestoreRunState(
                loadedState))
            {
                runState = null;
                lastBootMode =
                    BootModeBlocked;

                Debug.LogError(
                    $"[UDT3] Auto Boot BLOCKED | Mode: RESUME | SaveExists: True | Reason: RESUME_VALIDATION_FAILED | Path: {savePath}",
                    this);

                return false;
            }

            lastBootMode =
                BootModeResume;

            Debug.Log(
                $"[UDT3] Auto Boot Resume PASS | SaveExists: True | Event: {runState.CurrentEventId} | Node: {runState.CurrentNodeId} | SaveVersion: {runState.SaveVersion} | Bytes: {bytesRead} | NodeOperationsReapplied: False",
                this);

            return true;
        }

        private bool TrySaveConfirmedCheckpoint(
            string reason)
        {
            if (ownedCheckpointWriter != null) return ownedCheckpointWriter(runState, reason);
            if (memoryOnly)
            {
                if (runState == null || string.IsNullOrWhiteSpace(reason))
                    return false;
                Debug.Log(
                    $"[UDT3] Memory Checkpoint Ready | Reason: {reason} | Event: {runState.CurrentEventId} | Node: {runState.CurrentNodeId} | DiskWrite: False",
                    this);
                return true;
            }

            return RunStateCheckpointSaveCoordinator.TrySaveCheckpoint(
                runState,
                reason,
                this,
                out _);
        }

        private void InitializeRunner()
        {
            if (eventCatalog != null)
            {
                coreEvent =
                    eventCatalog.FindDefaultEvent();
            }

            if (coreEvent == null)
            {
                Debug.LogError(
                    "[UDT3] CoreEventRunner에 CoreEventDefinition이 연결되어 있지 않습니다.",
                    this);

                return;
            }

            string eventId =
                coreEvent.EventId.Value;

            string openingNodeId =
                coreEvent.OpeningNodeId.Value;

            CoreNode openingNode =
                coreEvent.FindNode(
                    openingNodeId);

            if (string.IsNullOrWhiteSpace(eventId) ||
                string.IsNullOrWhiteSpace(openingNodeId) ||
                openingNode == null)
            {
                Debug.LogError(
                    "[UDT3] CoreEventRunner 초기화 데이터가 올바르지 않습니다.",
                    this);

                return;
            }

            runState =
                RunState.CreateDebugInitialState(
                    eventId,
                    openingNodeId);

            if (!runState.TryRegisterFreshCoreContent(coreEvent, out string contentReason))
            {
                runState = null;
                Debug.LogError("[UDT3] Core content initialization rejected | " + contentReason, this);
                return;
            }

            if (UsesDeferredPerformance) C01SequentialContent.CaptureEntry(runState);

            Debug.Log(
                $"[UDT3] CoreEventRunner Started | Event: {runState.CurrentEventId} | Node: {runState.CurrentNodeId} | Type: {openingNode.NodeType}",
                this);

            ApplyCurrentNodeOperations();
            LogCurrentNodeStatus(
                openingNode);
        }

        public bool TryRestoreRunState(
            RunState loadedState)
        {
            if (memoryOnly)
            {
                Debug.LogWarning("[UDT3] Memory Core Session cannot replace its caller-owned state.", this);
                return false;
            }

            string contentReason = "RunState missing";
            if (loadedState == null ||
                !TryActivateEventDefinition(loadedState.CurrentEventId.Value, out contentReason))
            {
                Debug.LogError("[UDT3] Core saved-content reconciliation rejected | " + contentReason, this);
                return false;
            }

            coreEvent = C01ContentVersionResolver.ForSavedState(coreEvent, loadedState);
            if (coreEvent == null || !TryReconcileSavedContent(coreEvent, loadedState, out contentReason))
            {
                Debug.LogError("[UDT3] Saved Core content version is unavailable or invalid | " + contentReason, this);
                return false;
            }

            if (!CoreEventResumeValidator.TryValidate(
                coreEvent,
                loadedState,
                out CoreNode resumeNode,
                out string reason))
            {
                Debug.LogError(
                    $"[UDT3] CoreEventRunner Resume 거부 | {reason}",
                    this);

                return false;
            }

            runState =
                loadedState;

            bool completed =
                runState.EventStates.IsCompleted(
                    runState.CurrentEventId.Value);

            Debug.Log(
                $"[UDT3] CoreEventRunner State Restored | Event: {runState.CurrentEventId} | Node: {runState.CurrentNodeId} | Type: {resumeNode.NodeType} | SaveVersion: {runState.SaveVersion} | Completed: {completed} | NodeOperationsReapplied: False",
                this);

            if (completed &&
                resumeNode.NodeType.Value ==
                    CoreNodeTypeIds.Complete)
            {
                Debug.Log(
                    $"[UDT3] Resume Completed Core Ready | Event: {runState.CurrentEventId} | Node: {runState.CurrentNodeId} | EventMemoryRecords: {runState.MemoryState.EventMemoryRecords.Count} | CompletedEvents: {runState.EventStates.CompletedEventIds.Count}",
                    this);

                return true;
            }

            LogCurrentNodeStatus(
                resumeNode);

            return true;
        }

        public bool TryActivateEventDefinition(
            string eventId,
            out string reason)
        {
            reason =
                "";

            if (string.IsNullOrWhiteSpace(
                    eventId))
            {
                reason =
                    "EventId empty";

                return false;
            }

            if (eventCatalog != null && !memoryOnly)
            {
                CoreEventDefinition authoritative = eventCatalog.FindEvent(eventId);
                if (authoritative == null)
                { reason = "Event not found in catalog | Event: " + eventId; return false; }
                coreEvent = authoritative;
                return true;
            }

            if (coreEvent != null &&
                coreEvent.EventId.Value ==
                    eventId)
            {
                return true;
            }

            if (memoryOnly)
            {
                reason = "Memory session cannot activate another event definition";
                return false;
            }

            if (eventCatalog == null)
            {
                reason =
                    "CoreEventCatalog null";

                return false;
            }

            CoreEventDefinition resolved =
                eventCatalog.FindEvent(
                    eventId);

            if (resolved == null)
            {
                reason =
                    $"Event not found in catalog | Event: {eventId}";

                return false;
            }

            coreEvent =
                resolved;

            Debug.Log(
                $"[UDT3] Core Event Definition Activated | Event: {coreEvent.EventId} | Name: {coreEvent.DisplayName}",
                this);

            return true;
        }

        public bool TryBeginCoreEvent(
            string eventId,
            out string reason)
        {
            reason =
                "";

            if (memoryOnly)
            {
                reason = "Memory session cannot restart or hand off its Core event";
                return false;
            }

            if (runState == null)
            {
                reason =
                    "RunState null";

                return false;
            }

            string previousEventId =
                runState.CurrentEventId.Value;

            if (previousEventId == eventId && runState.ActiveCoreEventState != null &&
                !string.IsNullOrEmpty(runState.ActiveCoreEventState.ChosenResponsibilityId.Value))
            {
                reason = "Target event already has active confirmed progress";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(
                    previousEventId) &&
                previousEventId !=
                    eventId &&
                !runState.EventStates.IsCompleted(
                    previousEventId))
            {
                reason =
                    $"Current event is not completed | Event: {previousEventId}";

                return false;
            }

            if (runState.EventStates.IsCompleted(
                eventId))
            {
                reason =
                    $"Target event already completed | Event: {eventId}";

                return false;
            }

            if (!TryActivateEventDefinition(
                    eventId,
                    out reason))
            {
                return false;
            }

            string openingNodeId =
                coreEvent.OpeningNodeId.Value;

            CoreNode openingNode =
                coreEvent.FindNode(
                    openingNodeId);

            if (string.IsNullOrWhiteSpace(
                    openingNodeId) ||
                openingNode == null)
            {
                reason =
                    $"Opening node invalid | Event: {eventId} | Node: {openingNodeId}";

                return false;
            }

            runState.BeginCoreEvent(
                eventId,
                openingNodeId);

            if (!runState.TryRegisterFreshCoreContent(coreEvent, out reason)) return false;

            Debug.Log(
                $"[UDT3] Core Event Handoff Started | From: {previousEventId} | To: {eventId} | Opening: {openingNodeId} | PreservedCompletedEvents: {runState.EventStates.CompletedEventIds.Count} | PreservedEventMemory: {runState.MemoryState.EventMemoryRecords.Count}",
                this);

            ApplyCurrentNodeOperations();
            LogCurrentNodeStatus(
                openingNode);

            if (!TrySaveConfirmedCheckpoint(
                    RunStateCheckpointSaveCoordinator.ReasonEventHandoff))
            {
                reason =
                    "EVENT_HANDOFF checkpoint save failed";

                return false;
            }

            Debug.Log(
                $"[UDT3] Core Event Handoff PASS | From: {previousEventId} | To: {runState.CurrentEventId} | Node: {runState.CurrentNodeId} | ActiveProgressReset: {runState.ActiveCoreEventState.EventId}",
                this);

            return true;
        }

        [ContextMenu("DEBUG - Reset Runtime Session For Resume Test")]
        public void DebugResetRuntimeSessionForResumeTest()
        {
            if (memoryOnly)
            {
                Debug.LogWarning("[UDT3] Memory Core Session reset ignored; caller-owned state is preserved.", this);
                return;
            }

            InitializeRunner();

            if (runState != null)
            {
                lastBootMode =
                    BootModeNewRun;

                Debug.Log(
                    $"[UDT3] DEBUG Runtime Session Reset | Event: {runState.CurrentEventId} | Node: {runState.CurrentNodeId} | EventMemoryRecords: {runState.MemoryState.EventMemoryRecords.Count} | CompletedEvents: {runState.EventStates.CompletedEventIds.Count}",
                    this);
            }
        }

        [ContextMenu("DEBUG - Advance To Next Node")]
        public void DebugAdvanceToNextNode()
        {
            AdvanceToNextNode();
        }

        [ContextMenu("DEBUG - Select Responsibility A")]
        public void DebugSelectResponsibilityA()
        {
            SelectResponsibilityBranch("A");
        }

        [ContextMenu("DEBUG - Select Responsibility B")]
        public void DebugSelectResponsibilityB()
        {
            SelectResponsibilityBranch("B");
        }

        [ContextMenu("DEBUG - Select Responsibility C")]
        public void DebugSelectResponsibilityC()
        {
            SelectResponsibilityBranch("C");
        }

        [ContextMenu("DEBUG - Select Responsibility D")]
        public void DebugSelectResponsibilityD()
        {
            SelectResponsibilityBranch("D");
        }

        [ContextMenu("DEBUG - Select Style Left")]
        public void DebugSelectStyleLeft()
        {
            SelectStyleOption(
                true);
        }

        [ContextMenu("DEBUG - Select Style Right")]
        public void DebugSelectStyleRight()
        {
            SelectStyleOption(
                false);
        }

        [ContextMenu("DEBUG - Take Current Stat Gate Option")]
        public void DebugTakeCurrentStatGateOption()
        {
            TakeCurrentStatGateOption();
        }

        [ContextMenu("DEBUG - Continue Current Stat Gate")]
        public void DebugContinueCurrentStatGate()
        {
            ContinueCurrentStatGate();
        }

        [ContextMenu("DEBUG - Set Current Gate Stat To Required")]
        public void DebugSetCurrentGateStatToRequired()
        {
            if (!TryGetCurrentStatGate(
                out CoreNode node,
                out StatGateData gate,
                out int currentValue))
            {
                return;
            }

            bool set =
                runState.PlayerState.SetStatValueForDebug(
                    gate.StatId.Value,
                    gate.RequiredValue);

            if (!set)
            {
                Debug.LogError(
                    $"[UDT3] Debug Stat 값을 변경하지 못했습니다. | Stat: {gate.StatId}",
                    this);

                return;
            }

            Debug.Log(
                $"[UDT3] Debug Stat Set | Node: {node.NodeId} | Stat: {gate.StatId} | From: {currentValue} | To: {gate.RequiredValue}",
                this);

            LogStatGateStatus(
                node);
        }

        [ContextMenu("DEBUG - Reapply Current Node Operations")]
        public void DebugReapplyCurrentNodeOperations()
        {
            ApplyCurrentNodeOperations();
        }

        private void TryAutoCommitCurrentCompletion()
        {
            if (runState == null ||
                coreEvent == null ||
                runState.EventStates == null)
            {
                Debug.LogError(
                    "[UDT3] Auto Completion에 필요한 Runtime 상태가 없습니다.",
                    this);

                return;
            }

            string eventId =
                coreEvent.EventId.Value;

            if (runState.EventStates.IsCompleted(
                eventId))
            {
                Debug.Log(
                    $"[UDT3] Auto Completion Already Ready | Event: {coreEvent.EventId} | EventMemoryRecords: {runState.MemoryState.EventMemoryRecords.Count} | CompletedEvents: {runState.EventStates.CompletedEventIds.Count}",
                    this);

                return;
            }

            bool resolved =
                CoreCompletionPayloadResolver.TryResolve(
                    coreEvent,
                    runState,
                    out StableId resultStateId,
                    out StableId statVariantId,
                    out List<StableId> notableMemoryTags,
                    out List<StableId> storyRevealIds,
                    out StableId npcMemoryOperationId,
                    out StableId npcMemoryNpcId,
                    out StableId npcMemoryTagId,
                    out string failureReason);

            if (!resolved)
            {
                Debug.Log(
                    $"[UDT3] Auto Completion Deferred | Event: {coreEvent.EventId} | ResultNode: {runState.ActiveCoreEventState.ResultNodeId} | Reason: {failureReason}",
                    this);

                return;
            }

            bool newlyCommitted =
                TryCommitCurrentEventCompletion(
                    resultStateId,
                    statVariantId,
                    notableMemoryTags,
                    storyRevealIds,
                    npcMemoryOperationId,
                    npcMemoryNpcId,
                    npcMemoryTagId,
                    out EventMemoryRecord committedRecord);

            bool completionReady =
                runState.EventStates.IsCompleted(
                    eventId) &&
                runState.MemoryState.FindEventMemoryRecord(
                    eventId) != null;

            if (!completionReady ||
                committedRecord == null)
            {
                Debug.LogError(
                    $"[UDT3] Auto Completion 실패 | Event: {coreEvent.EventId} | ResultNode: {runState.ActiveCoreEventState.ResultNodeId} | ResultState: {resultStateId} | StatVariant: {statVariantId}",
                    this);

                return;
            }

            Debug.Log(
                $"[UDT3] Auto Completion PASS | Event: {coreEvent.EventId} | ResultNode: {runState.ActiveCoreEventState.ResultNodeId} | ResultState: {committedRecord.ResultStateId} | StatVariant: {committedRecord.StatVariantId} | NPCMemory: {(string.IsNullOrWhiteSpace(npcMemoryTagId.Value) ? "NONE" : npcMemoryTagId.Value)} | NewlyCommitted: {newlyCommitted} | EventMemoryRecords: {runState.MemoryState.EventMemoryRecords.Count} | CompletedEvents: {runState.EventStates.CompletedEventIds.Count}",
                this);
        }

        public bool TryCommitCurrentEventCompletion(
            StableId resultStateId,
            StableId statVariantId,
            IEnumerable<StableId> notableMemoryTags,
            IEnumerable<StableId> storyRevealIds,
            out EventMemoryRecord committedRecord)
        {
            return TryCommitCurrentEventCompletion(
                resultStateId,
                statVariantId,
                notableMemoryTags,
                storyRevealIds,
                new StableId(""),
                new StableId(""),
                new StableId(""),
                out committedRecord);
        }

        public bool TryCommitCurrentEventCompletion(
            StableId resultStateId,
            StableId statVariantId,
            IEnumerable<StableId> notableMemoryTags,
            IEnumerable<StableId> storyRevealIds,
            StableId npcMemoryOperationId,
            StableId npcMemoryNpcId,
            StableId npcMemoryTagId,
            out EventMemoryRecord committedRecord)
        {
            committedRecord = null;

            if (!TryGetCurrentNode(
                out CoreNode currentNode))
            {
                return false;
            }

            if (currentNode.NodeType.Value !=
                CoreNodeTypeIds.Complete)
            {
                Debug.LogWarning(
                    $"[UDT3] Core Completion Commit은 COMPLETE Node에서만 가능합니다. | Node: {currentNode.NodeId} | Type: {currentNode.NodeType}",
                    this);

                return false;
            }

            bool committed =
                CoreCompletionCommitter.TryCommit(
                    coreEvent,
                    runState,
                    resultStateId,
                    statVariantId,
                    notableMemoryTags,
                    storyRevealIds,
                    npcMemoryOperationId,
                    npcMemoryNpcId,
                    npcMemoryTagId,
                    this,
                    out committedRecord);

            bool completionStateReady =
                committed ||
                (committedRecord != null &&
                 runState.EventStates.IsCompleted(
                     runState.CurrentEventId.Value));

            if (!completionStateReady)
            {
                return false;
            }

            if (!TrySaveConfirmedCheckpoint(
                RunStateCheckpointSaveCoordinator.ReasonEventCompleted))
            {
                return false;
            }

            return committed;
        }

        public bool TryCommitCurrentEventMemory(
            StableId resultStateId,
            StableId statVariantId,
            IEnumerable<StableId> notableMemoryTags,
            IEnumerable<StableId> storyRevealIds,
            out EventMemoryRecord committedRecord)
        {
            committedRecord = null;

            if (!TryGetCurrentNode(
                out CoreNode currentNode))
            {
                return false;
            }

            if (currentNode.NodeType.Value !=
                CoreNodeTypeIds.Complete)
            {
                Debug.LogWarning(
                    $"[UDT3] EventMemory Commit은 COMPLETE Node에서만 가능합니다. | Node: {currentNode.NodeId} | Type: {currentNode.NodeType}",
                    this);

                return false;
            }

            return EventMemoryCommitter.TryCommit(
                coreEvent,
                runState,
                resultStateId,
                statVariantId,
                notableMemoryTags,
                storyRevealIds,
                this,
                out committedRecord);
        }

        public bool AdvanceToNextNode()
        {
            if (!TryGetCurrentNode(
                out CoreNode currentNode))
            {
                return false;
            }

            if (UsesDeferredPerformance && !IsCurrentPerformanceConfirmed) return false;

            string nodeType =
                currentNode.NodeType.Value;

            if (CoreNodeTypeIds.RequiresPlayerChoice(
                nodeType))
            {
                Debug.LogWarning(
                    $"[UDT3] Choice Required | Node: {currentNode.NodeId} | Type: {currentNode.NodeType} | ChoiceSet: {currentNode.ChoiceSetId}",
                    this);

                return false;
            }

            if (CoreNodeTypeIds.RequiresStatResolution(
                nodeType))
            {
                Debug.LogWarning(
                    $"[UDT3] Stat Gate Resolution Required | Node: {currentNode.NodeId} | Type: {currentNode.NodeType}",
                    this);

                return false;
            }

            string nextNodeId = UsesDeferredPerformance ? C01SequentialContent.ResolveNext(runState, currentNode) :
                currentNode.NextNodeId.Value;

            if (string.IsNullOrWhiteSpace(
                nextNodeId))
            {
                Debug.LogWarning(
                    $"[UDT3] 현재 Node에 Next Node가 없습니다. | ID: {currentNode.NodeId} | Type: {currentNode.NodeType}",
                    this);

                return false;
            }

            CoreNode nextNode =
                coreEvent.FindNode(
                    nextNodeId);

            if (nextNode == null)
            {
                Debug.LogError(
                    $"[UDT3] 다음 Node를 찾지 못했습니다. | From: {currentNode.NodeId} | Next: {nextNodeId}",
                    this);

                return false;
            }

            EnterNode(
                nextNode,
                $"[UDT3] Node Advanced | From: {currentNode.NodeId} | To: {nextNode.NodeId} | Type: {nextNode.NodeType} | Dialogue: {nextNode.DialogueBlockId}");

            if (UsesDeferredPerformance && !TrySaveConfirmedCheckpoint("CORE_NODE_ADVANCED_V3")) return false;

            return true;
        }

        public bool SelectResponsibilityBranch(
            string branchId)
        {
            if (UsesDeferredPerformance && !IsCurrentPerformanceConfirmed) return false;
            if (!TryGetCurrentNode(
                out CoreNode currentNode))
            {
                return false;
            }

            if (currentNode.NodeType.Value !=
                CoreNodeTypeIds.ResponsibilityChoice)
            {
                Debug.LogWarning(
                    $"[UDT3] Responsibility 선택을 할 수 없는 Node입니다. | Node: {currentNode.NodeId} | Type: {currentNode.NodeType}",
                    this);

                return false;
            }

            ResponsibilityChoiceSet choiceSet =
                coreEvent.FindResponsibilityChoiceSet(
                    currentNode.ChoiceSetId.Value);

            if (choiceSet == null)
            {
                Debug.LogError(
                    $"[UDT3] Responsibility Choice Set을 찾지 못했습니다. | ID: {currentNode.ChoiceSetId}",
                    this);

                return false;
            }

            ResponsibilityChoiceOption option =
                choiceSet.FindOptionByBranchId(
                    branchId);

            if (option == null)
            {
                Debug.LogError(
                    $"[UDT3] Responsibility Branch를 찾지 못했습니다. | Branch: {branchId}",
                    this);

                return false;
            }

            CoreNode branchEntryNode =
                coreEvent.FindNode(
                    option.NextNodeId.Value);

            if (branchEntryNode == null)
            {
                Debug.LogError(
                    $"[UDT3] Branch 진입 Node를 찾지 못했습니다. | Next: {option.NextNodeId}",
                    this);

                return false;
            }

            runState.ActiveCoreEventState.RecordResponsibility(
                option.ChoiceId);

            Debug.Log(
                $"[UDT3] Responsibility Progress Saved | Event: {runState.CurrentEventId} | Choice: {option.ChoiceId}",
                this);

            Debug.Log(
                $"[UDT3] Responsibility Selected | Branch: {option.BranchId} | Choice: {option.ChoiceId} | JobPreview: {option.JobId} | Next: {option.NextNodeId}",
                this);

            EnterNode(
                branchEntryNode,
                $"[UDT3] Branch Entered | Branch: {option.BranchId} | Node: {branchEntryNode.NodeId} | Type: {branchEntryNode.NodeType} | Operations: {branchEntryNode.ResultOperationIds.Count}");

            if (!TrySaveConfirmedCheckpoint(
                RunStateCheckpointSaveCoordinator.ReasonResponsibilityConfirmed))
            {
                return false;
            }

            return true;
        }

        public bool SelectStyleOption(
            bool useLeftOption)
        {
            if (UsesDeferredPerformance && !IsCurrentPerformanceConfirmed) return false;
            if (!TryGetCurrentNode(
                out CoreNode currentNode))
            {
                return false;
            }

            if (currentNode.NodeType.Value !=
                CoreNodeTypeIds.StyleChoice)
            {
                Debug.LogWarning(
                    $"[UDT3] Style 선택을 할 수 없는 Node입니다. | Node: {currentNode.NodeId} | Type: {currentNode.NodeType}",
                    this);

                return false;
            }

            StyleChoiceSet choiceSet =
                coreEvent.FindStyleChoiceSet(
                    currentNode.ChoiceSetId.Value);

            if (choiceSet == null)
            {
                Debug.LogError(
                    $"[UDT3] Style Choice Set을 찾지 못했습니다. | ID: {currentNode.ChoiceSetId}",
                    this);

                return false;
            }

            StyleChoiceOption option =
                useLeftOption
                    ? choiceSet.OptionLeft
                    : choiceSet.OptionRight;

            ResultOperationData operation =
                option == null
                    ? null
                    : coreEvent.FindResultOperationBySourceChoice(
                        option.ChoiceId.Value,
                        ResultOperationTypeIds.AddStyleObservation);

            if (option == null ||
                operation == null)
            {
                Debug.LogError(
                    "[UDT3] Style Option 또는 Style Operation 데이터가 없습니다.",
                    this);

                return false;
            }

            Debug.Log(
                $"[UDT3] Style Selected | Branch: {choiceSet.BranchId} | Choice: {option.ChoiceId} | Axis: {choiceSet.Axis} | Side: {option.StyleSide}",
                this);

            bool applied = UsesDeferredPerformance ||
                ResultOperationResolver.ApplySingleOperation(
                    operation,
                    runState,
                    this);

            if (!applied)
            {
                return false;
            }

            runState.ActiveCoreEventState.RecordStyle(
                option.ChoiceId,
                choiceSet.Axis,
                option.StyleSide);

            Debug.Log(
                $"[UDT3] Style Progress Saved | Event: {runState.CurrentEventId} | Choice: {option.ChoiceId} | Axis: {choiceSet.Axis} | Side: {option.StyleSide}",
                this);

            Debug.Log(
                $"[UDT3] Style Selection Confirmed | Event: {runState.CurrentEventId} | Choice: {option.ChoiceId} | TotalObservations: {runState.StyleState.Observations.Count}",
                this);

            string nextNodeId =
                option.NextNodeId.Value;

            if (string.IsNullOrWhiteSpace(
                nextNodeId))
            {
                Debug.LogWarning(
                    $"[UDT3] Style Option의 Next Node가 비어 있습니다. | Choice: {option.ChoiceId}",
                    this);

                return true;
            }

            CoreNode nextNode =
                coreEvent.FindNode(
                    nextNodeId);

            if (nextNode == null)
            {
                Debug.LogError(
                    $"[UDT3] Style 후속 Node를 찾지 못했습니다. | Choice: {option.ChoiceId} | Next: {nextNodeId}",
                    this);

                return false;
            }

            EnterNode(
                nextNode,
                $"[UDT3] Post-Style Node Entered | Branch: {choiceSet.BranchId} | FromChoice: {option.ChoiceId} | To: {nextNode.NodeId} | Type: {nextNode.NodeType}");

            if (!TrySaveConfirmedCheckpoint(
                RunStateCheckpointSaveCoordinator.ReasonStyleConfirmed))
            {
                return false;
            }

            return true;
        }

        public bool TakeCurrentStatGateOption()
        {
            if (!TryGetCurrentStatGate(
                out CoreNode currentNode,
                out StatGateData gate,
                out int currentValue))
            {
                return false;
            }

            bool enabled =
                currentValue >=
                gate.RequiredValue;

            if (!enabled)
            {
                Debug.LogWarning(
                    $"[UDT3] Stat Gate Option Locked | Node: {currentNode.NodeId} | Gate: {gate.GateId} | Stat: {gate.StatId} | Current: {currentValue} | Required: {gate.RequiredValue} | DisplayWhenLocked: {gate.DisplayWhenLocked} | No Movement",
                    this);

                return false;
            }

            CoreNode nextNode =
                coreEvent.FindNode(
                    gate.EnabledNextNodeId.Value);

            if (nextNode == null)
            {
                Debug.LogError(
                    $"[UDT3] Stat Gate enabledNextNode을 찾지 못했습니다. | Gate: {gate.GateId} | Next: {gate.EnabledNextNodeId}",
                    this);

                return false;
            }

            if (UsesDeferredPerformance && !C01SequentialContent.CanTakeGate(runState, currentNode, gate)) return false;
            if (UsesDeferredPerformance) C01SequentialContent.RecordGateDecision(runState, gate, true);
            else runState.ActiveCoreEventState.RecordStatDepth(gate.Stage, gate.StatId);

            Debug.Log(
                $"[UDT3] Stat Progress Saved | Event: {runState.CurrentEventId} | Depth: {runState.ActiveCoreEventState.StatDepthReached} | Stat: {runState.ActiveCoreEventState.StatIdUsed}",
                this);

            Debug.Log(
                $"[UDT3] Stat Gate Option Taken | Gate: {gate.GateId} | Stat: {gate.StatId} | Current: {currentValue} | Required: {gate.RequiredValue} | Next: {gate.EnabledNextNodeId}",
                this);

            EnterNode(
                nextNode,
                $"[UDT3] Stat Gate Enabled Route Entered | From: {currentNode.NodeId} | To: {nextNode.NodeId} | Type: {nextNode.NodeType}");

            string checkpointReason =
                gate.Stage.Value == "DEEP"
                    ? RunStateCheckpointSaveCoordinator.ReasonStatDeepConfirmed
                    : RunStateCheckpointSaveCoordinator.ReasonStatBasicConfirmed;

            if (!TrySaveConfirmedCheckpoint(
                checkpointReason))
            {
                return false;
            }

            return true;
        }

        public bool ContinueCurrentStatGate()
        {
            if (!TryGetCurrentStatGate(
                out CoreNode currentNode,
                out StatGateData gate,
                out int currentValue))
            {
                return false;
            }

            if (UsesDeferredPerformance && !IsCurrentPerformanceConfirmed) return false;

            CoreNode nextNode =
                coreEvent.FindNode(
                    gate.LockedNextNodeId.Value);

            if (nextNode == null)
            {
                Debug.LogError(
                    $"[UDT3] Stat Gate lockedNextNode을 찾지 못했습니다. | Gate: {gate.GateId} | Next: {gate.LockedNextNodeId}",
                    this);

                return false;
            }

            Debug.Log(
                $"[UDT3] Stat Gate Continue Chosen | Gate: {gate.GateId} | Stat: {gate.StatId} | Current: {currentValue} | Required: {gate.RequiredValue} | Next: {gate.LockedNextNodeId}",
                this);

            if (UsesDeferredPerformance) C01SequentialContent.RecordGateDecision(runState, gate, false);
            EnterNode(
                nextNode,
                $"[UDT3] Stat Gate Continue Route Entered | From: {currentNode.NodeId} | To: {nextNode.NodeId} | Type: {nextNode.NodeType}");

            if (!TrySaveConfirmedCheckpoint(
                RunStateCheckpointSaveCoordinator.ReasonStatContinueConfirmed))
            {
                return false;
            }

            return true;
        }

        private bool TryGetCurrentStatGate(
            out CoreNode currentNode,
            out StatGateData gate,
            out int currentValue)
        {
            gate = null;
            currentValue = 0;

            if (!TryGetCurrentNode(
                out currentNode))
            {
                return false;
            }

            if (!CoreNodeTypeIds.RequiresStatResolution(
                currentNode.NodeType.Value))
            {
                Debug.LogWarning(
                    $"[UDT3] 현재 Node는 Stat Gate가 아닙니다. | Node: {currentNode.NodeId} | Type: {currentNode.NodeType}",
                    this);

                return false;
            }

            if (currentNode.ConditionRoutes == null ||
                currentNode.ConditionRoutes.Count == 0)
            {
                Debug.LogError(
                    $"[UDT3] Stat Gate Node에 Gate condition route가 없습니다. | Node: {currentNode.NodeId}",
                    this);

                return false;
            }

            string gateId =
                currentNode.ConditionRoutes[0].Value;

            gate =
                coreEvent.FindStatGate(
                    gateId);

            if (gate == null)
            {
                Debug.LogError(
                    $"[UDT3] StatGateData를 찾지 못했습니다. | Node: {currentNode.NodeId} | Gate: {gateId}",
                    this);

                return false;
            }

            bool found =
                runState.PlayerState.TryGetStatValue(
                    gate.StatId.Value,
                    out currentValue);

            if (!found)
            {
                Debug.LogError(
                    $"[UDT3] PlayerState에서 Stat을 찾지 못했습니다. | Stat: {gate.StatId}",
                    this);

                return false;
            }

            return true;
        }

        private void EnterNode(
            CoreNode node,
            string entryLog)
        {
            runState.SetCurrentNodeId(
                node.NodeId.Value);

            if (node.NodeType.Value ==
                CoreNodeTypeIds.Result)
            {
                runState.ActiveCoreEventState.RecordResultNode(
                    node.NodeId);
            }

            Debug.Log(
                entryLog,
                this);

            ApplyCurrentNodeOperations();

            if (node.NodeType.Value ==
                CoreNodeTypeIds.Complete)
            {
                TryAutoCommitCurrentCompletion();
            }

            LogCurrentNodeStatus(
                node);
        }

        private void ApplyCurrentNodeOperations()
        {
            if (UsesDeferredPerformance) return;
            if (!TryGetCurrentNode(
                out CoreNode currentNode))
            {
                return;
            }

            ResultOperationResolver.ApplyNodeOperations(
                currentNode,
                coreEvent,
                runState,
                this);
        }

        private bool TryGetCurrentNode(
            out CoreNode currentNode)
        {
            currentNode = null;

            if (runState == null)
            {
                Debug.LogError(
                    "[UDT3] RunState가 아직 준비되지 않았습니다.",
                    this);

                return false;
            }

            currentNode =
                coreEvent.FindNode(
                    runState.CurrentNodeId.Value);

            if (currentNode == null)
            {
                Debug.LogError(
                    $"[UDT3] 현재 Node를 찾지 못했습니다. | ID: {runState.CurrentNodeId}",
                    this);

                return false;
            }

            return true;
        }

        private void LogCurrentNodeStatus(
            CoreNode node)
        {
            if (node == null)
            {
                return;
            }

            string nodeType =
                node.NodeType.Value;

            if (CoreNodeTypeIds.RequiresPlayerChoice(
                nodeType))
            {
                Debug.Log(
                    $"[UDT3] Waiting For Player Choice | Node: {node.NodeId} | Type: {node.NodeType} | ChoiceSet: {node.ChoiceSetId}",
                    this);

                if (nodeType ==
                    CoreNodeTypeIds.StyleChoice)
                {
                    LogStyleChoiceSet(
                        node.ChoiceSetId.Value);
                }

                return;
            }

            if (CoreNodeTypeIds.RequiresStatResolution(
                nodeType))
            {
                Debug.Log(
                    $"[UDT3] Waiting For Stat Gate Resolution | Node: {node.NodeId} | Type: {node.NodeType}",
                    this);

                LogStatGateStatus(
                    node);

                return;
            }

            if (nodeType ==
                CoreNodeTypeIds.Result)
            {
                Debug.Log(
                    $"[UDT3] Branch Result Reached | Node: {node.NodeId} | Next: {node.NextNodeId}",
                    this);

                return;
            }

            if (nodeType ==
                CoreNodeTypeIds.Reconverge)
            {
                Debug.Log(
                    $"[UDT3] Common Recovery Reached | Node: {node.NodeId} | Next: {node.NextNodeId}",
                    this);

                return;
            }

            if (nodeType ==
                CoreNodeTypeIds.Complete)
            {
                ActiveCoreEventState progress =
                    runState.ActiveCoreEventState;

                bool completed =
                    runState.EventStates != null &&
                    runState.EventStates.IsCompleted(
                        runState.CurrentEventId.Value);

                Debug.Log(
                    $"[UDT3] Core Complete Node Reached | Node: {node.NodeId} | ActiveProgress: Resp={progress.ChosenResponsibilityId}, Job={progress.PrimaryJobId}, StyleChoice={progress.ChosenStyleChoiceId}, Axis={progress.StyleAxis}, Side={progress.StyleSide}, Depth={progress.StatDepthReached}, Stat={progress.StatIdUsed}, ResultNode={progress.ResultNodeId} | Completion Transaction: {(completed ? "COMMITTED" : "DEFERRED")}",
                    this);
            }
        }

        private void LogStatGateStatus(
            CoreNode node)
        {
            if (!TryGetCurrentStatGate(
                out CoreNode currentNode,
                out StatGateData gate,
                out int currentValue))
            {
                return;
            }

            bool enabled =
                currentValue >=
                gate.RequiredValue;

            Debug.Log(
                $"[UDT3] Stat Gate Ready | Node: {currentNode.NodeId} | Gate: {gate.GateId} | Stage: {gate.Stage} | Stat: {gate.StatId} | Current: {currentValue} | Required: {gate.RequiredValue} | DisplayWhenLocked: {gate.DisplayWhenLocked} | Enabled: {enabled} | EnabledNext: {gate.EnabledNextNodeId} | ContinueNext: {gate.LockedNextNodeId}",
                this);
        }

        private void LogStyleChoiceSet(
            string choiceSetId)
        {
            StyleChoiceSet choiceSet =
                coreEvent.FindStyleChoiceSet(
                    choiceSetId);

            if (choiceSet == null)
            {
                return;
            }

            Debug.Log(
                $"[UDT3] Style Choice Set Ready | ID: {choiceSet.ChoiceSetId} | Branch: {choiceSet.BranchId} | Axis: {choiceSet.Axis} | Fitness: {choiceSet.Fitness}",
                this);

            Debug.Log(
                $"[UDT3] Style Option | Choice: {choiceSet.OptionLeft.ChoiceId} | Side: {choiceSet.OptionLeft.StyleSide} | Next: {choiceSet.OptionLeft.NextNodeId}",
                this);

            Debug.Log(
                $"[UDT3] Style Option | Choice: {choiceSet.OptionRight.ChoiceId} | Side: {choiceSet.OptionRight.StyleSide} | Next: {choiceSet.OptionRight.NextNodeId}",
                this);
        }
    }
}
