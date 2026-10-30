using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.Core;

namespace UDT3.State
{
    /// <summary>Dialogue occurrences with Save13 opening provenance. An activity receipt is never dialogue evidence.</summary>
    [Serializable]
    public sealed class RoutineDialogueState
    {
        // JsonUtility can materialize a missing inline class as a default empty instance.
        // An explicit schema marker distinguishes a real Save9 payload from that missing field.
        [SerializeField] private int schemaVersion;
        [SerializeField] private bool historyKnown;
        [SerializeField] private bool hasActive;
        [SerializeField] private RoutineDialogueProgress active;
        [SerializeField] private List<RoutineDialogueCompletion> completed = new List<RoutineDialogueCompletion>();
        public bool HistoryKnown => historyKnown;
        public bool HasActive => hasActive;
        public RoutineDialogueProgress Active => hasActive ? active : null;
        public IReadOnlyList<RoutineDialogueCompletion> Completed => completed.AsReadOnly();
        internal bool HasPayload => schemaVersion != 0 || historyKnown || hasActive || (active != null && active.HasPayload) || (completed != null && completed.Count > 0);
        public static RoutineDialogueState Create(bool knownHistory) => new RoutineDialogueState { schemaVersion = 2, historyKnown = knownHistory };

        internal bool TryUpgradeSave9(LifeProgressState life, bool coreActive, MemoryState memory)
        {
            if (schemaVersion != 1 || completed == null || (active != null && active.HasRepeatPayload)) return false;
            foreach (var item in completed) if (item == null || item.HasRepeatPayload) return false;
            if (!ValidateEnvelope(life, coreActive, memory, 1)) return false;
            schemaVersion = 2;
            return true;
        }

        internal void ClearLegacyOpeningProvenance()
        {
            if(completed!=null)foreach(var item in completed)item?.ClearOpeningProvenance();
        }

        public RoutineDialogueCompletion FindOccurrence(RoutineDialogueProgress progress)
        {
            if (completed != null) foreach(var item in completed)
                if(item!=null && item.Matches(progress))return item;
            return null;
        }

        public bool HasCompletedOwner(int offset, int slot, string activity)
        {
            if(completed!=null)foreach(var item in completed)
                if(item!=null && item.HalfMonthOffset==offset && item.SlotIndex==slot && item.ActivityId==activity)return true;
            return false;
        }

        public RoutineDialogueCompletion FindCompleted(string sceneId)
        {
            if (completed != null) foreach (var item in completed)
                if (item != null && item.SceneId == sceneId) return item;
            return null;
        }

        public bool HasCompletedForNpc(string npcId)
        {
            if (completed != null) foreach (var item in completed)
                if (item != null && item.NpcId == npcId) return true;
            return false;
        }

        public bool ClearCompletedActive()
        {
            if (!hasActive || active == null || !active.CompletionCommitted) return false;
            hasActive = false;
            active = null;
            return true;
        }

        internal void Begin(RoutineDialogueProgress progress)
        {
            active = progress ?? throw new ArgumentNullException(nameof(progress));
            hasActive = true;
        }

        internal void Commit(RoutineDialogueProgress progress, string completionGlobalTagId)
        {
            completed.Add(new RoutineDialogueCompletion(progress, completionGlobalTagId));
            progress.MarkCompleted();
        }

        internal bool ValidateEnvelope(LifeProgressState life, bool coreActive, MemoryState memory, int expectedSchema = 2)
        {
            if (schemaVersion != expectedSchema || completed == null || (!hasActive && active != null && active.HasPayload)) return false;
            if ((hasActive || completed.Count > 0) && (life == null || memory == null)) return false;
            if (life != null && life.ActivityIds == null) return false;
            var scenes = new HashSet<string>(StringComparer.Ordinal);
            var owners = new HashSet<string>(StringComparer.Ordinal);
            foreach (var item in completed)
            {
                if (item == null || !item.IsValid || (!item.Repeatable && !scenes.Add(item.SceneId)) ||
                    !owners.Add(item.HalfMonthOffset+":"+item.SlotIndex) ||
                    item.HalfMonthOffset > life.HalfMonthOffset || item.SlotIndex >= life.ActivityIds.Count ||
                    (!string.IsNullOrEmpty(item.CompletionGlobalTagId) && !memory.ContainsGlobalTag(item.CompletionGlobalTagId))) return false;
                if (item.HalfMonthOffset == life.HalfMonthOffset && !ReceiptMatches(life, item.HalfMonthOffset, item.SlotIndex, item.ActivityId)) return false;
            }
            if (!hasActive) return true;
            if (active == null || !active.IsValid || active.HalfMonthOffset > life.HalfMonthOffset ||
                active.SlotIndex >= life.ActivityIds.Count) return false;
            var completion = FindOccurrence(active);
            if (active.CompletionCommitted)
                return completion != null && completion.Matches(active);
            return completion == null && !HasCompletedOwner(active.HalfMonthOffset,active.SlotIndex,active.ActivityId) &&
                (active.Repeatable || FindCompleted(active.SceneId)==null) && !coreActive && active.HalfMonthOffset == life.HalfMonthOffset &&
                life.Settlement != null && active.SlotIndex == life.Settlement.NextSlotIndex - 1 &&
                ReceiptMatches(life, active.HalfMonthOffset, active.SlotIndex, active.ActivityId);
        }

        public static bool ReceiptMatches(LifeProgressState life, int offset, int slot, string activityId)
        {
            if (life == null || offset != life.HalfMonthOffset || life.Settlement?.Receipts == null ||
                slot < 0 || slot >= life.Settlement.Receipts.Count) return false;
            var receipt = life.Settlement.Receipts[slot];
            return receipt != null && receipt.SlotIndex == slot && receipt.ActivityId == activityId;
        }
    }

    [Serializable]
    public sealed class RoutineDialogueProgress
    {
        [SerializeField] private string sceneId;
        [SerializeField] private int contentVersion;
        [SerializeField] private int halfMonthOffset;
        [SerializeField] private int slotIndex;
        [SerializeField] private string activityId;
        [SerializeField] private string npcId;
        [SerializeField] private string nodeId;
        [SerializeField] private int lineIndex;
        [SerializeField] private string choiceId;
        [SerializeField] private bool usesConditionalOpening;
        [SerializeField] private bool completionCommitted;
        [SerializeField] private bool repeatable;
        [SerializeField] private bool ordinaryRevisit;
        public bool OrdinaryRevisit => ordinaryRevisit;
        [SerializeField] private RoutineDialogueSituation situation;
        public bool Repeatable => repeatable;
        public RoutineDialogueSituation Situation => situation;
        internal bool HasRepeatPayload => repeatable || ordinaryRevisit || (situation!=null && situation.HasPayload);
        public string SceneId => sceneId;
        public int ContentVersion => contentVersion;
        public int HalfMonthOffset => halfMonthOffset;
        public int SlotIndex => slotIndex;
        public string ActivityId => activityId;
        public string NpcId => npcId;
        public string NodeId => nodeId;
        public int LineIndex => lineIndex;
        public string ChoiceId => choiceId;
        public bool UsesConditionalOpening => usesConditionalOpening;
        public bool CompletionCommitted => completionCommitted;
        internal bool HasPayload => !string.IsNullOrEmpty(sceneId) || contentVersion != 0 || halfMonthOffset != 0 ||
            slotIndex != 0 || !string.IsNullOrEmpty(activityId) || !string.IsNullOrEmpty(npcId) || !string.IsNullOrEmpty(nodeId) ||
            lineIndex != 0 || !string.IsNullOrEmpty(choiceId) || usesConditionalOpening || completionCommitted || HasRepeatPayload;
        internal bool IsValid => !string.IsNullOrWhiteSpace(sceneId) && contentVersion > 0 && halfMonthOffset >= 0 &&
            slotIndex >= 0 && !string.IsNullOrWhiteSpace(activityId) && !string.IsNullOrWhiteSpace(npcId) &&
            !string.IsNullOrWhiteSpace(nodeId) && lineIndex >= 0 && (!completionCommitted || repeatable || !string.IsNullOrWhiteSpace(choiceId)) &&
            (ordinaryRevisit ? repeatable && (situation == null || !situation.HasPayload) && string.IsNullOrEmpty(choiceId) :
             repeatable ? situation!=null && situation.IsValidFor(sceneId,contentVersion) :
                situation==null || !situation.HasPayload || situation.IsValidFor(sceneId,contentVersion));
        public bool MatchesOwner(int offset, int slot, string activity) => halfMonthOffset == offset && slotIndex == slot && activityId == activity;

        internal RoutineDialogueProgress(string scene, int version, int offset, int slot, string activity, string npc,
            string openingNode, bool conditional, bool canRepeat = false, RoutineDialogueSituation context = null,
            bool isOrdinaryRevisit = false)
        {
            sceneId = scene; contentVersion = version; halfMonthOffset = offset; slotIndex = slot;
            activityId = activity; npcId = npc; nodeId = openingNode; lineIndex = 0;
            choiceId = ""; usesConditionalOpening = conditional;
            repeatable=canRepeat;ordinaryRevisit=isOrdinaryRevisit;situation=context?.Copy();
        }
        internal void Move(string node, int line) { nodeId = node; lineIndex = line; }
        internal void Choose(string choice, string node) { choiceId = choice; Move(node, 0); }
        internal void MarkCompleted() => completionCommitted = true;
    }

    [Serializable]
    public sealed class RoutineDialogueCompletion
    {
        [SerializeField] private string openingMode;
        public string OpeningMode => openingMode ?? "";
        internal void ClearOpeningProvenance() => openingMode = "";
        [SerializeField] private string sceneId;
        [SerializeField] private int contentVersion;
        [SerializeField] private int halfMonthOffset;
        [SerializeField] private int slotIndex;
        [SerializeField] private string activityId;
        [SerializeField] private string npcId;
        [SerializeField] private string choiceId;
        [SerializeField] private string completionGlobalTagId;
        [SerializeField] private bool repeatable;
        [SerializeField] private bool ordinaryRevisit;
        public bool OrdinaryRevisit => ordinaryRevisit;
        [SerializeField] private RoutineDialogueSituation situation;
        public bool Repeatable => repeatable;
        public RoutineDialogueSituation Situation => situation;
        internal bool HasRepeatPayload => repeatable || ordinaryRevisit || (situation!=null && situation.HasPayload);
        public string SceneId => sceneId;
        public int ContentVersion => contentVersion;
        public int HalfMonthOffset => halfMonthOffset;
        public int SlotIndex => slotIndex;
        public string ActivityId => activityId;
        public string NpcId => npcId;
        public string ChoiceId => choiceId;
        public string CompletionGlobalTagId => completionGlobalTagId;
        internal bool IsValid => (OpeningMode=="" || OpeningMode=="BASE" || OpeningMode=="CONDITIONAL") && !string.IsNullOrWhiteSpace(sceneId) && contentVersion > 0 && halfMonthOffset >= 0 && slotIndex >= 0 &&
            !string.IsNullOrWhiteSpace(activityId) && !string.IsNullOrWhiteSpace(npcId) && (repeatable || !string.IsNullOrWhiteSpace(choiceId)) &&
            (ordinaryRevisit ? repeatable && (situation == null || !situation.HasPayload) && string.IsNullOrEmpty(choiceId) && string.IsNullOrEmpty(completionGlobalTagId) :
             repeatable ? situation!=null && situation.IsValidFor(sceneId,contentVersion) && string.IsNullOrEmpty(completionGlobalTagId) :
                situation==null || !situation.HasPayload || (situation.IsValidFor(sceneId,contentVersion) && string.IsNullOrEmpty(completionGlobalTagId)));
        internal bool Matches(RoutineDialogueProgress progress) => sceneId == progress.SceneId && contentVersion == progress.ContentVersion &&
            halfMonthOffset == progress.HalfMonthOffset && slotIndex == progress.SlotIndex && activityId == progress.ActivityId &&
            npcId == progress.NpcId && choiceId == progress.ChoiceId && repeatable==progress.Repeatable && ordinaryRevisit==progress.OrdinaryRevisit &&
            (OpeningMode=="" || OpeningMode==(progress.UsesConditionalOpening?"CONDITIONAL":"BASE")) &&
            ((situation!=null && situation.HasPayload) ? situation.SameAs(progress.Situation) :
                progress.Situation==null || !progress.Situation.HasPayload);
        internal RoutineDialogueCompletion(RoutineDialogueProgress progress, string tag)
        {
            openingMode = progress.UsesConditionalOpening ? "CONDITIONAL" : "BASE";
            sceneId = progress.SceneId; contentVersion = progress.ContentVersion; halfMonthOffset = progress.HalfMonthOffset;
            slotIndex = progress.SlotIndex; activityId = progress.ActivityId; npcId = progress.NpcId;
            choiceId = progress.ChoiceId; completionGlobalTagId = tag ?? "";
            repeatable=progress.Repeatable;ordinaryRevisit=progress.OrdinaryRevisit;situation=progress.Situation?.Copy();
        }
    }

    /// <summary>Authored situation selection; never evidence of simulated attendance, weather or urgency.</summary>
    [Serializable]
    public sealed class RoutineDialogueSituation
    {
        [SerializeField] private string sceneId;
        [SerializeField] private int contentVersion;
        [SerializeField] private string confirmedText;
        [SerializeField] private bool explicitlySelectedForTest;
        // Missing in older Save23 records: 0 preserves their explicit-test provenance.
        // 1 retains the v23 Baruch-only contract; 2 is the explicit v24 catalog. Unknown values fail closed.
        [SerializeField] private int selectionSource;
        public string ConfirmedText => confirmedText;
        internal bool IsProductionRevisit => (selectionSource == 1 || selectionSource == 2) && !explicitlySelectedForTest;
        internal bool HasPayload => !string.IsNullOrEmpty(sceneId) || contentVersion!=0 || !string.IsNullOrEmpty(confirmedText) || explicitlySelectedForTest || selectionSource != 0;
        public RoutineDialogueSituation(string scene, int version, string text)
        {sceneId=scene;contentVersion=version;confirmedText=text;explicitlySelectedForTest=true;}

        internal static RoutineDialogueSituation ForApprovedProductionRevisit(string scene, int version, string text)
        {
            if (!RoutineDialogueProductionCatalog.ContainsScene(scene, version) || string.IsNullOrWhiteSpace(text))
                throw new ArgumentException("Unapproved production revisit situation.");
            return new RoutineDialogueSituation(scene, version, text)
                { explicitlySelectedForTest = false, selectionSource = scene == RoutineDialogueProductionCatalog.LegacyScene ? 1 : 2 };
        }

        internal bool IsValidFor(string scene,int version) => sceneId==scene && contentVersion==version && !string.IsNullOrWhiteSpace(confirmedText) &&
            ((selectionSource == 0 && explicitlySelectedForTest) ||
             (IsProductionRevisit && selectionSource == 1 && sceneId == RoutineDialogueProductionCatalog.LegacyScene && contentVersion == 1) ||
             (IsProductionRevisit && selectionSource == 2 && sceneId != RoutineDialogueProductionCatalog.LegacyScene &&
              RoutineDialogueProductionCatalog.ContainsScene(sceneId, contentVersion)));
        internal bool SameAs(RoutineDialogueSituation other) => other!=null && sceneId==other.sceneId && contentVersion==other.contentVersion &&
            confirmedText==other.confirmedText && explicitlySelectedForTest==other.explicitlySelectedForTest && selectionSource==other.selectionSource;
        internal RoutineDialogueSituation Copy() => new RoutineDialogueSituation(sceneId,contentVersion,confirmedText)
            { explicitlySelectedForTest = explicitlySelectedForTest, selectionSource = selectionSource };
    }
}
