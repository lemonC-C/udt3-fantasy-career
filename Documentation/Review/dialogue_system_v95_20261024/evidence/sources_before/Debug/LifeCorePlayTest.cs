using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;
using UDT3.UI;

namespace UDT3.DebugTools
{
    /// <summary>
    /// Hosts an existing Core visit at its explicit life schedule reservation.
    /// The life UI owns persistence; this host can also run the original isolated memory test.
    /// The independent U8 test supplies prerequisites without creating saved story completion.
    /// It never selects a production Core save destination.
    /// </summary>
    public sealed class LifeCorePlayTest : MonoBehaviour
    {
        [SerializeField] private HalfMonthPlanPlayTest planUi;
        [SerializeField] private CoreEventDefinition coreDefinition;
        [SerializeField] private CoreEventCatalog eventCatalog;
        [SerializeField] private LifeCoreScheduleDefinition scheduleDefinition;
        [Tooltip("Independent U8 post-prologue test context only. Never written into RunState or Memory.")]
        [SerializeField] private List<StableId> testSatisfiedPrerequisites = new List<StableId>();

        [SerializeField, HideInInspector] private GameObject coreObject;
        [SerializeField, HideInInspector] private CoreEventRunner coreRunner;
        [SerializeField, HideInInspector] private CoreEventMinimalUiController coreUi;
        [SerializeField, HideInInspector] private CorePresentationView productionCoreUi;
        private LifeCoreVisit visit;
        [NonSerialized] private bool returnQueued;
        [NonSerialized] private bool restoreQueued;
        [NonSerialized] private bool pendingReturn;
        [NonSerialized] private bool persistenceInputBlocked;

        public bool IsCoreActive => visit != null && visit.IsActive;
        public bool IsScheduleEnabled => planUi != null && planUi.PersistenceEnabled &&
            Array.IndexOf(Environment.GetCommandLineArgs(), "-udtLifeManualCoreAudit") < 0;
        public LifeCoreScheduleResult PendingSchedule
        {
            get
            {
                if (!IsScheduleEnabled) return new LifeCoreScheduleResult(LifeCoreScheduleStatus.None, null, "");
                if (planUi.Progression == null || planUi.LifeRunState == null ||
                    planUi.LifeRunState.EventStates == null || coreDefinition == null || scheduleDefinition == null)
                    return LifeCoreScheduleResolver.Invalid("사건 일정 연결 정보가 없습니다. 진행을 멈추고 설정을 확인해 주세요.");
                if (scheduleDefinition.Entries == null || scheduleDefinition.Entries.Count == 0)
                    return LifeCoreScheduleResolver.Invalid("예정된 사건과 이 화면에 연결된 사건 정의가 일치하지 않습니다.");
                foreach (var entry in scheduleDefinition.Entries)
                    if (entry == null || entry.CoreEvent == null || ResolveDefinition(entry.CoreEvent.EventId.Value) != entry.CoreEvent)
                        return LifeCoreScheduleResolver.Invalid("사건 일정과 Catalog 정의가 일치하지 않습니다.");
                return LifeCoreScheduleResolver.Evaluate(scheduleDefinition, planUi.Calendar, planUi.HalfMonthOffset,
                    planUi.Settlement != null && planUi.Settlement.IsComplete,
                    planUi.LifeRunState.EventStates.IsCompleted, HasSchedulePrerequisite, planUi.LifeRunState);
            }
        }
        public bool CanAdvanceCalendar
        {
            get
            {
                if (planUi == null || persistenceInputBlocked || planUi.IsSaveBlocked || planUi.HasPendingRoutineDialogue || IsCoreActive ||
                    (planUi.PersistenceEnabled && planUi.LifeRunState != null && planUi.LifeRunState.LifeCoreVisitActive)) return false;
                return !IsScheduleEnabled || PendingSchedule.Status == LifeCoreScheduleStatus.None;
            }
        }
        public bool CanEnterCore
        {
            get
            {
                if (planUi == null || coreDefinition == null || visit != null || persistenceInputBlocked ||
                    planUi.IsSaveBlocked || planUi.HasPendingRoutineDialogue || planUi.Progression == null || planUi.Settlement == null ||
                    !planUi.Settlement.IsComplete || planUi.IsCalendarComplete) return false;
                if (!planUi.PersistenceEnabled) return true;
                RunState state = planUi.LifeRunState;
                bool available = state != null && ReferenceEquals(state.PlayerState, planUi.Player) &&
                    !state.LifeCoreVisitActive && state.EventStates != null &&
                    !state.EventStates.IsCompleted(IsScheduleEnabled && PendingSchedule.Entry != null
                        ? PendingSchedule.Entry.CoreEvent.EventId.Value : coreDefinition.EventId.Value);
                return available && (!IsScheduleEnabled ||
                    (PendingSchedule.Status == LifeCoreScheduleStatus.Due && planUi.IsResultReviewComplete));
            }
        }
        public bool CanReturnToLife => !persistenceInputBlocked && planUi != null &&
            !planUi.IsSaveBlocked && visit != null && visit.CanReturn;
        public CoreEventDefinition Definition => coreDefinition;
        public CoreEventCatalog EventCatalog => eventCatalog;
        public bool UsesSeedPlacement => scheduleDefinition != null && scheduleDefinition.UsesSeedPlacement;
        public void PrepareCalendar(RunState state, LifeCalendar calendar, bool fresh)
        {
            if (UsesSeedPlacement && fresh)
                state.CaptureCalendarPlacements(SeededCoreCalendarResolver.Create(scheduleDefinition, calendar, state));
            if (UsesSeedPlacement || state.CalendarPlacements != null)
                SeededCoreCalendarResolver.Validate(scheduleDefinition, calendar, state);
        }
        public CoreEventDefinition ResolveDefinition(string eventId) => eventCatalog != null
            ? eventCatalog.FindEvent(eventId)
            : coreDefinition != null && coreDefinition.EventId.Value == eventId ? coreDefinition : null;

        public CoreEventDefinition ResolveDefinitionForState(RunState state) => state == null ? null :
            C01ContentVersionResolver.ForSavedState(ResolveDefinition(state.CurrentEventId.Value), state);

        public CoreEventDefinition ResolveDefinitionForNewEntry(string eventId) =>
            C01ContentVersionResolver.ForNewEntry(ResolveDefinition(eventId));

        public bool TryPrepareSavedState(RunState state, out string reason)
        {
            var definitions = eventCatalog != null ? eventCatalog.CoreEvents
                : (IReadOnlyList<CoreEventDefinition>)new[] { coreDefinition };
            var retired = new List<string>();
            if (eventCatalog?.RetiredJobIds != null)
                foreach (StableId id in eventCatalog.RetiredJobIds) retired.Add(id.Value);
            definitions = C01ContentVersionResolver.ForSavedCatalog(definitions, state);
            if (!CoreHistoryMigration.TryReconcile(state, definitions, retired, out reason)) return false;
            return CoreEventResumeValidator.TryValidate(ResolveDefinitionForState(state), state, out _, out reason);
        }
        public RunState CoreRunState => visit?.RunState;
        public CoreEventRunner CoreRunner => coreRunner;
        public CoreEventMinimalUiController CoreUi => coreUi;
        public CorePresentationView ProductionCoreUi => productionCoreUi;
        public LifeCoreVisit Visit => visit;
        public string Feedback { get; private set; }

        private void OnEnable()
        {
            if (!Application.isPlaying || visit != null) return;
            // These guards belong to the lost session, not its saved checkpoint. Clear them
            // before orphan cleanup even when loading an older hot-reload serialization.
            returnQueued = restoreQueued = pendingReturn = persistenceInputBlocked = false;
            // Discard stale Unity objects after a domain reload. Their runners are permanently
            // isolated from the production Core save. Persistent life restore is deferred until
            // all components have had a chance to load the caller-owned life state.
            if (planUi != null && planUi.PersistenceEnabled)
            {
                // DontSave references can already be null after reload; the disabled life UI
                // must still be re-enabled so it can read and restore its saved session.
                ResetCoreVisit();
                planUi.enabled = true;
                restoreQueued = true;
                return;
            }
            if (coreObject == null && coreRunner == null && coreUi == null &&
                !HasOwnedCoreObjects()) return;
            ResetCoreVisit();
            if (planUi != null) planUi.ResumeFromCore();
            Feedback = "스크립트를 다시 불러와 메모리 테스트를 초기화했습니다. 계획부터 다시 시험해 주세요.";
            Debug.Log("[UDT3] " + Feedback, this);
        }

        public bool TryEnterCore(HalfMonthPlan expectedPlan)
        {
            if (!CanEnterCore || !ReferenceEquals(expectedPlan, planUi.Plan))
            {
                LifeCoreScheduleResult pending = PendingSchedule;
                Feedback = IsScheduleEnabled && !string.IsNullOrEmpty(pending.Reason)
                    ? pending.Status == LifeCoreScheduleStatus.Due
                        ? "마지막 활동 결과를 확인한 뒤 예정된 사건을 이어갑니다." : pending.Reason
                    : IsScheduleEnabled ? "현재는 예정된 사건의 진입 시점이 아닙니다."
                        : "현재 반달의 XP를 모두 반영한 뒤 사건 연결을 시험할 수 있어요.";
                return false;
            }
            return CreateVisit(expectedPlan, false);
        }

        public bool RestorePersistedVisit()
        {
            restoreQueued = false;
            if (planUi == null || !planUi.PersistenceEnabled || planUi.IsSaveBlocked ||
                coreDefinition == null || planUi.Progression == null ||
                planUi.LifeRunState == null || !planUi.LifeRunState.LifeCoreVisitActive)
            {
                Feedback = "복원할 생활 사건 상태를 확인할 수 없습니다.";
                return false;
            }
            if (visit != null)
                return visit.IsActive && ReferenceEquals(visit.RunState, planUi.LifeRunState);
            return CreateVisit(planUi.Plan, true);
        }

        private bool CreateVisit(HalfMonthPlan expectedPlan, bool restore)
        {
            // No runner exists before the entry request. Initialize while inactive so Start
            // cannot select a disk boot path before the memory-only session is configured.
            bool persistent = planUi.PersistenceEnabled;
            GameObject candidateObject = new GameObject(persistent ? "LifeCoreOwnedVisit" : "LifeCoreMemoryVisit");
            candidateObject.SetActive(false);
            candidateObject.hideFlags = HideFlags.DontSave;
            candidateObject.transform.SetParent(transform, false);
            try
            {
                CoreEventDefinition selectedDefinition = restore
                    ? ResolveDefinitionForState(planUi.LifeRunState)
                    : IsScheduleEnabled ? PendingSchedule.Entry?.CoreEvent : coreDefinition;
                if (persistent && !restore) selectedDefinition = C01ContentVersionResolver.ForNewEntry(selectedDefinition);
                if (selectedDefinition == null || restore && !TryPrepareSavedState(planUi.LifeRunState, out string preparationReason))
                    throw new InvalidOperationException("Saved event content is unavailable or incompatible.");
                if (persistent && !restore && (planUi.LifeRunState.CurrentEventId.Value != selectedDefinition.EventId.Value ||
                    planUi.LifeRunState.CurrentNodeId.Value != selectedDefinition.OpeningNodeId.Value))
                    planUi.LifeRunState.BeginCoreEvent(selectedDefinition.EventId.Value, selectedDefinition.OpeningNodeId.Value);
                CoreEventRunner candidateRunner = candidateObject.AddComponent<CoreEventRunner>();
                CoreEventMinimalUiController candidateUi =
                    candidateObject.AddComponent<CoreEventMinimalUiController>();
                candidateUi.BindTypography(planUi.Typography);
                var candidateVisit = persistent
                    ? new LifeCoreVisit(planUi.Progression, selectedDefinition, candidateRunner,
                        planUi.LifeRunState, WriteOwnedCheckpoint)
                    : new LifeCoreVisit(planUi.Progression, selectedDefinition, candidateRunner);
                string reason;
                bool initialized = restore
                    ? candidateVisit.TryRestoreActive(expectedPlan, out reason)
                    : candidateVisit.TryEnter(expectedPlan, out reason);
                if (!initialized)
                {
                    Feedback = reason;
                    DestroyCoreObject(candidateObject);
                    return false;
                }

                candidateUi.BindRunner(candidateRunner, QueueReturn);
                CorePresentationView currentPresentation = null;
                if (selectedDefinition.ContentSchemaVersion == CoreEventContentSchema.CurrentVersion)
                {
                    currentPresentation = candidateObject.AddComponent<CorePresentationView>();
                    currentPresentation.BindRunner(candidateRunner, planUi.Typography, QueueReturn);
                    candidateUi.enabled = false;
                }
                coreObject = candidateObject;
                coreRunner = candidateRunner;
                coreUi = candidateUi;
                productionCoreUi = currentPresentation;
                visit = candidateVisit;
                returnQueued = false;
                pendingReturn = false;
                persistenceInputBlocked = false;
                // IsCoreActive must be published before capture, so the saved return position
                // records this visit. A failed save keeps this exact session for retry.
                if (persistent && !restore && !planUi.SaveLifeProgress("CORE_ENTERED"))
                {
                    Feedback = "사건 진입을 저장하지 못했습니다. 저장을 다시 시도해 주세요.";
                    SetPersistenceInputBlocked(true);
                    return false;
                }
                Feedback = persistent
                    ? restore ? "저장한 사건 위치부터 이어갑니다." : "같은 생활 기록으로 사건을 이어갑니다."
                    : "기존 사건을 메모리에서 진행합니다. 디스크에는 저장하지 않습니다.";
                planUi.SuspendForCore();
                candidateObject.SetActive(true);
                return true;
            }
            catch (ArgumentException exception)
            {
                Feedback = exception.Message;
                DestroyCoreObject(candidateObject);
                return false;
            }
            catch (InvalidOperationException exception)
            {
                Feedback = exception.Message;
                DestroyCoreObject(candidateObject);
                return false;
            }
        }

        public bool TryReturnToLife()
        {
            if (visit == null || planUi == null || persistenceInputBlocked || planUi.IsSaveBlocked) return false;
            if (!visit.TryReturn(out string reason))
            {
                Feedback = reason;
                return false;
            }

            returnQueued = false;
            pendingReturn = true;
            if (planUi.PersistenceEnabled && !planUi.SaveLifeProgress("CORE_RETURNED"))
            {
                Feedback = "생활 복귀를 저장하지 못했습니다. 저장을 다시 시도해 주세요.";
                SetPersistenceInputBlocked(true);
                return false;
            }
            if (pendingReturn) FinishReturn();
            return true;
        }

        private void FinishReturn()
        {
            pendingReturn = false;
            returnQueued = false;
            if (coreObject != null) coreObject.SetActive(false);
            // Keep the exact plan, calendar, PlayerState, and Core completion records.
            planUi.ResumeFromCore();
            Feedback = "사건을 마치고 같은 반달로 돌아왔어요. 계획과 성장을 유지합니다.";
        }

        public void SetPersistenceInputBlocked(bool blocked)
        {
            persistenceInputBlocked = blocked;
            if (coreUi != null) coreUi.enabled = !blocked && productionCoreUi == null;
            if (productionCoreUi != null) productionCoreUi.enabled = !blocked;
            if (blocked)
            {
                returnQueued = false;
                if (planUi != null) planUi.enabled = true;
                return;
            }
            if (pendingReturn) FinishReturn();
            else if (IsCoreActive)
            {
                if (planUi != null) planUi.SuspendForCore();
                if (coreObject != null) coreObject.SetActive(true);
            }
        }

        private bool WriteOwnedCheckpoint(RunState state, string reason)
        {
            if (planUi == null || !planUi.PersistenceEnabled ||
                !ReferenceEquals(state, planUi.LifeRunState))
            {
                if (planUi != null)
                    planUi.BlockLifeRestore("사건과 생활의 저장 상태가 일치하지 않아 진행을 멈췄습니다. 기존 파일은 유지됩니다.");
                SetPersistenceInputBlocked(true);
                return false;
            }
            return planUi.SaveLifeProgress(reason);
        }

        private bool HasSchedulePrerequisite(string flagId)
        {
            // Gameplay reads durable completion. Explicit rehearsal prerequisites never create saved flags.
            if (planUi?.LifeRunState?.MemoryState?.ContainsGlobalTag(flagId) ?? false) return true;
            if (planUi == null || planUi.RequiresChiefOnboarding || testSatisfiedPrerequisites == null) return false;
            foreach (StableId flag in testSatisfiedPrerequisites)
                if (string.Equals(flag.Value, flagId, StringComparison.Ordinal)) return true;
            return false;
        }

        public bool ResetCoreVisit()
        {
            if (IsCoreActive || pendingReturn || persistenceInputBlocked) return false;
            returnQueued = false;
            restoreQueued = false;
            DestroyOwnedCoreObjects();
            coreObject = null;
            coreRunner = null;
            coreUi = null;
            productionCoreUi = null;
            visit = null;
            Feedback = "";
            return true;
        }

        private void QueueReturn()
        {
            if (CanReturnToLife) returnQueued = true;
        }

        private void Update()
        {
            if (restoreQueued)
            {
                restoreQueued = false;
                if (planUi != null && planUi.PersistenceEnabled && !planUi.IsSaveBlocked &&
                    planUi.LifeRunState != null && planUi.LifeRunState.LifeCoreVisitActive &&
                    !RestorePersistedVisit())
                    planUi.BlockLifeRestore("저장된 사건을 복원하지 못했습니다. 저장 파일은 유지됩니다. " + Feedback);
            }
            if (!returnQueued) return;
            returnQueued = false;
            restoreQueued = false;
            TryReturnToLife();
        }

        private void OnDisable()
        {
            // Never recover or auto-boot a runner when this test host is disabled/reloaded.
            returnQueued = false;
        }

        private void OnDestroy()
        {
            returnQueued = false;
            DestroyOwnedCoreObjects();
        }

        private bool HasOwnedCoreObjects()
        {
            for (int index = transform.childCount - 1; index >= 0; index--)
                if (IsOwnedCoreObject(transform.GetChild(index).gameObject)) return true;
            return false;
        }

        private void DestroyOwnedCoreObjects()
        {
            // A DontSave object can survive script reload after its serialized field reference
            // becomes null. Discover only this host's direct visit children; unrelated Core
            // runners elsewhere in the scene must never participate in this cleanup.
            for (int index = transform.childCount - 1; index >= 0; index--)
            {
                GameObject candidate = transform.GetChild(index).gameObject;
                if (IsOwnedCoreObject(candidate)) DestroyCoreObject(candidate);
            }
        }

        private bool IsOwnedCoreObject(GameObject candidate)
        {
            if (candidate == null || candidate.transform.parent != transform) return false;
            if (candidate == coreObject ||
                (coreRunner != null && candidate == coreRunner.gameObject) ||
                (coreUi != null && candidate == coreUi.gameObject)) return true;
            return (candidate.name == "LifeCoreOwnedVisit" || candidate.name == "LifeCoreMemoryVisit") &&
                (candidate.hideFlags & HideFlags.DontSave) == HideFlags.DontSave &&
                (candidate.GetComponent<CoreEventRunner>() != null ||
                 candidate.GetComponent<CoreEventMinimalUiController>() != null);
        }

        private static void DestroyCoreObject(GameObject target)
        {
            if (target == null) return;
            target.SetActive(false);
            if (Application.isPlaying) Destroy(target);
            else DestroyImmediate(target);
        }
    }
}
