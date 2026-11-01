using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.ExplorationPreview;

namespace UDT3.State
{
    // Append only: existing save files retain the numeric values of the first six phases.
    public enum ExplorationPhase { None, Moving, Encounter, Combat, Finished, Settled, RecoveryNotice, RecoveryDialogue, RecoveryAffinity }

    /// <summary>One frozen target-region activity. Resource grants and life settlement belong to the shared run owner.</summary>
    [Serializable]
    public sealed class ExplorationProgressState
    {
        [SerializeField] internal int schemaVersion, halfMonthOffset, slotIndex, totalHours, movedTiles;
        [SerializeField] internal int xpPolicyVersion;
        [SerializeField] internal string xpPolicyId, xpPolicyHash;
        [SerializeField] internal int maximumMargin, marginTenths, collectedGrassTotal, campCount, rngState, encounters;
        // collectedGrassTotal is read only for a genuine pre-v18 schema1 checkpoint, then cleared on explicit upgrade.
        [SerializeField] internal int collectedQuantity;
        [SerializeField] internal string regionId, resourceId, resourceName, unit;
        [SerializeField] internal string runId, lastEventText, definitionJson;
        [SerializeField] internal double elapsedHours, execution, insight, connection;
        [SerializeField] internal CombatVector combatBases;
        [SerializeField] internal ExplorationPhase phase;
        [SerializeField] internal CombatOutcome lastOutcome;
        [SerializeField] internal List<SavedCombatDecision> combatDecisions = new List<SavedCombatDecision>();
        [SerializeField] internal bool combatAwaitingAdvance, combatEscaped;
        [SerializeField] internal ExplorationMapState manualMap;
        public bool HasPayload => schemaVersion != 0 || xpPolicyVersion != 0 || !string.IsNullOrEmpty(xpPolicyId) ||
            !string.IsNullOrEmpty(xpPolicyHash) || !string.IsNullOrEmpty(runId) || movedTiles != 0 ||
            elapsedHours != 0 || !string.IsNullOrEmpty(definitionJson) || (combatDecisions?.Count ?? 0) != 0 || phase != ExplorationPhase.None ||
            collectedQuantity != 0 || !string.IsNullOrEmpty(regionId) || !string.IsNullOrEmpty(resourceId) ||
            !string.IsNullOrEmpty(resourceName) || !string.IsNullOrEmpty(unit) || (manualMap != null && !manualMap.IsEmpty);
        public bool IsActive => phase == ExplorationPhase.Moving || phase == ExplorationPhase.Encounter || phase == ExplorationPhase.Combat;
        public bool IsRecoveryPending => phase == ExplorationPhase.RecoveryNotice ||
            phase == ExplorationPhase.RecoveryDialogue || phase == ExplorationPhase.RecoveryAffinity;
        // Settlement refers to XP/material accounting; recovery may still own the activity afterwards.
        public bool IsFinished => phase == ExplorationPhase.Finished || IsSettled;
        public bool IsSettled => phase == ExplorationPhase.Settled || IsRecoveryPending;
        public string RecoveryOccurrenceId => "EXPLORATION_RECOVERY:"+runId+":"+halfMonthOffset+":"+slotIndex;
        public bool EncounterPending => phase == ExplorationPhase.Encounter;
        public bool InCombat => phase == ExplorationPhase.Combat;
        public ExplorationPhase Phase => phase;
        public double ElapsedHours => elapsedHours;
        public int TotalHours => totalHours;
        public int MovedTiles => movedTiles;
        public int XpPolicyVersion => xpPolicyVersion;
        public string XpPolicyId => xpPolicyId ?? "";
        public string XpPolicyHash => xpPolicyHash ?? "";
        public double FrozenExecution => execution;
        public int MaximumMargin => maximumMargin;
        public double CurrentMargin => marginTenths / 10.0;
        public string RegionId => schemaVersion == 1 ? ExplorationSlotSession.RegionId : regionId;
        public string ResourceId => schemaVersion == 1 ? TrustQuestDefinitions.SoftDryGrassId : resourceId;
        public string ResourceName => schemaVersion == 1 ? "부드러운 마른풀" : resourceName;
        public string Unit => schemaVersion == 1 ? "묶음" : unit;
        public int CollectedQuantity => schemaVersion == 1 ? collectedGrassTotal : collectedQuantity;
        public int CollectedGrassTotal => CollectedQuantity;
        public string RegionName => ExplorationSlotSession.TryGetRegion(RegionId, out var region) ? region.Name : "";
        public int TargetEntryDistance => ExplorationSlotSession.TryGetRegion(RegionId, out var region) ? region.EntryDistance : 0;
        public int TargetMovedTiles => Math.Max(0, movedTiles - TargetEntryDistance);
        public int CampCount => campCount;
        public int HalfMonthOffset => halfMonthOffset;
        public int SlotIndex => slotIndex;
        public int EncounterCount => encounters;
        public bool UsesManualMap => schemaVersion == 4;
        public ExplorationMapState MapState => UsesManualMap ? manualMap : null;
        public int CurrentFieldId => manualMap?.FieldId ?? 0;
        public bool UsesRepeatedEncounters => schemaVersion == 3 || schemaVersion == 4;
        public string LastEventText => lastEventText ?? "";
        public CombatOutcome LastOutcome => lastOutcome;
        public int AwardedXp => xpPolicyVersion == ExplorationXpPolicy.ManualWholeStep
            ? (ExplorationXpPolicy.TryCalculateManual(execution, totalHours, movedTiles, out int actual) ? actual : 0)
            : totalHours <= 0 ? 0 : Math.Min(24, (int)Math.Floor(24 * elapsedHours / totalHours + 1e-9));
        public double TilesPerDay => UsesManualMap ? 60 + .9 * (execution - 10) : 100 + 1.5 * (execution - 10);
        public double DiscoveryProbability => .25 + .006 * (insight - 10);
        public double EscapeProbability => .40 + .006 * (connection - 10);
        public int EnemyThreat => !InCombat || string.IsNullOrEmpty(definitionJson)
            ? (UsesManualMap ? manualMap?.EncounterThreat ?? 0 :
                UsesRepeatedEncounters ? ExplorationSlotSession.EncounterThreatAt(RegionId,MovedTiles,runId,HalfMonthOffset,SlotIndex,EncounterCount) : 4)
            : CombatEncounterDefinition.FromJson(definitionJson).EnemyThreatTotal;

        internal void Begin(string owner, int half, int slot, int hours, int seed, double e, double i, double c,
            int maximum, CombatVector bases, ExplorationRegionDefinition region)
        {
            schemaVersion = 3; xpPolicyVersion = ExplorationXpPolicy.LegacyTime; xpPolicyId = xpPolicyHash = "";
            runId = owner; halfMonthOffset = half; slotIndex = slot; totalHours = hours;
            regionId = region.Id; resourceId = region.ResourceId; resourceName = region.ResourceName; unit = region.Unit;
            execution = e; insight = i; connection = c; maximumMargin = maximum; marginTenths = maximum * 10;
            combatBases = bases; rngState = seed == 0 ? 161803398 : seed;
            elapsedHours = 0; movedTiles = collectedGrassTotal = collectedQuantity = campCount = encounters = 0;
            phase = ExplorationPhase.Moving; lastOutcome = CombatOutcome.Pending; lastEventText = region.Name + " 탐방을 시작했습니다.";
            definitionJson = ""; combatDecisions = new List<SavedCombatDecision>(); combatAwaitingAdvance = combatEscaped = false;
            manualMap = null;
        }

        internal void InitializeManual(PreviewMapId field, int x, int y)
        {
            if (!ExplorationPreviewMap.IsWalkable(field, x, y))
                throw new ArgumentOutOfRangeException(nameof(field), "탐방 시작 위치를 확인해 주세요.");
            schemaVersion = 4; xpPolicyVersion = ExplorationXpPolicy.ManualWholeStep;
            xpPolicyId = ExplorationXpPolicy.ManualPolicyId; xpPolicyHash = ExplorationXpPolicy.ManualPolicyHash;
            manualMap = new ExplorationMapState
            {
                layoutVersion = 3, fieldId = (int)field, tileX = x, tileY = y,
                surveyedCells = new List<string> { ExplorationMapState.CellKey((int)field, x, y) }
            };
        }

        internal double Draw()
        {
            uint bits = unchecked((uint)rngState);
            bits ^= bits << 13; bits ^= bits >> 17; bits ^= bits << 5;
            rngState = unchecked((int)bits);
            return bits / 4294967296.0;
        }
        internal void Spend(double hours) { elapsedHours = Math.Min(totalHours, elapsedHours + hours); }
        internal void Finish(string text) { phase = ExplorationPhase.Finished; lastEventText = text; }

        public bool TryReplayCombat(out MemoryCombatSession session)
        {
            session = null;
            if (string.IsNullOrEmpty(definitionJson) || combatDecisions == null || combatDecisions.Count > 7) return false;
            try
            {
                if (!MemoryCombatSession.TryCreate(CombatEncounterDefinition.FromJson(definitionJson), out var created, out _) ||
                    !created.UsesAxisSelection) return false;
                for (int n = 0; n < combatDecisions.Count; n++)
                {
                    var command = combatDecisions[n];
                    if (command == null || (n > 0 && !created.TryAdvanceTurn(out _)) ||
                        !created.TryDecide(n, (CombatAxis)command.axis, command.cardIndex, out _, out _)) return false;
                }
                if (created.AwaitingAdvance && !combatAwaitingAdvance && !created.TryAdvanceTurn(out _)) return false;
                if (combatEscaped && !created.TryRetreat(created.TurnIndex, out _)) return false;
                if (created.AwaitingAdvance != combatAwaitingAdvance) return false;
                session = created; return true;
            }
            catch (ArgumentException) { return false; }
            catch (OverflowException) { return false; }
        }

        internal void CaptureCombat(MemoryCombatSession session)
        {
            var commands = new List<SavedCombatDecision>();
            foreach (var receipt in session.Receipts) commands.Add(new SavedCombatDecision((int)receipt.PlayerAxis, receipt.CardIndex));
            combatDecisions = commands; combatAwaitingAdvance = session.AwaitingAdvance;
        }

        public static bool Validate(RunState run) => Validate(run, run?.SaveVersion ?? 0);

        // Raw JSON presence/version checks happen before this trusted migration hook is called.
        internal static bool TryUpgradeLegacy(RunState run, int originalVersion)
        {
            if (run == null || originalVersion < 3 || originalVersion > 22 || !Validate(run, originalVersion)) return false;
            var s = run.ExplorationProgress;
            if (!s.HasPayload) return true;
            if (s.schemaVersion != 1 || !ExplorationSlotSession.TryGetRegion(ExplorationSlotSession.RegionId, out var region)) return false;
            s.regionId = region.Id; s.resourceId = region.ResourceId; s.resourceName = region.ResourceName; s.unit = region.Unit;
            s.collectedQuantity = s.collectedGrassTotal; s.collectedGrassTotal = 0; s.schemaVersion = 2;
            return true;
        }

        private static bool Validate(RunState run, int envelopeVersion)
        {
            var s = run?.ExplorationProgress;
            if (s == null || !ExplorationXpPolicy.ValidateProgress(s, envelopeVersion)) return false;
            if (!s.HasPayload)
                return s.schemaVersion == 0 && s.phase == ExplorationPhase.None && s.totalHours == 0 && s.maximumMargin == 0 &&
                    s.marginTenths == 0 && s.collectedGrassTotal == 0 && s.collectedQuantity == 0 &&
                    string.IsNullOrEmpty(s.regionId) && string.IsNullOrEmpty(s.resourceId) &&
                    string.IsNullOrEmpty(s.resourceName) && string.IsNullOrEmpty(s.unit) &&
                    s.campCount == 0 && s.encounters == 0 && s.rngState == 0 &&
                    s.execution == 0 && s.insight == 0 && s.connection == 0 && s.halfMonthOffset == 0 && s.slotIndex == 0 &&
                    s.combatBases.Execution == 0 && s.combatBases.Insight == 0 && s.combatBases.Connection == 0 &&
                    s.lastOutcome == CombatOutcome.Pending && string.IsNullOrEmpty(s.lastEventText) &&
                    !s.combatAwaitingAdvance && s.combatDecisions != null && s.combatDecisions.Count == 0 &&
                    (s.manualMap == null || s.manualMap.IsEmpty);
            if (s.UsesManualMap ? s.manualMap == null : s.manualMap != null && !s.manualMap.IsEmpty) return false;
            ExplorationRegionDefinition region;
            if (envelopeVersion <= 22)
            {
                if (s.schemaVersion != 1 || s.collectedQuantity != 0 || !string.IsNullOrEmpty(s.regionId) ||
                    !string.IsNullOrEmpty(s.resourceId) || !string.IsNullOrEmpty(s.resourceName) || !string.IsNullOrEmpty(s.unit) ||
                    !ExplorationSlotSession.TryGetRegion(ExplorationSlotSession.RegionId, out region)) return false;
            }
            else if ((s.schemaVersion != 2 && s.schemaVersion != 3 && s.schemaVersion != 4) || s.collectedGrassTotal != 0 ||
                !ExplorationSlotSession.TryGetRegion(s.regionId, out region) || s.resourceId != region.ResourceId ||
                s.resourceName != region.ResourceName || s.unit != region.Unit || run.TrustQuests == null ||
                run.TrustQuests.GetExplorationRegion(s.halfMonthOffset, s.slotIndex) != s.regionId) return false;
            int collected = s.CollectedQuantity;
            int drop=s.UsesRepeatedEncounters ? region.DropQuantity : region.LegacyDropQuantity;
            bool validEncounterCount=s.UsesRepeatedEncounters
                ? s.encounters>=0 && s.encounters<=s.totalHours*4+1 && s.encounters<=Math.Floor(s.elapsedHours*4+1e-9)+1
                : s.encounters>=0 && s.encounters<=1;
            if (s.runId != run.RunId || s.halfMonthOffset < 0 || s.slotIndex < 0 || s.slotIndex > 3 ||
                (s.totalHours != 72 && s.totalHours != 96) || !Enum.IsDefined(typeof(ExplorationPhase), s.phase) ||
                s.phase == ExplorationPhase.None || !Finite(s.elapsedHours) || s.elapsedHours < 0 || s.elapsedHours > s.totalHours ||
                !StatMean(s.execution) || !StatMean(s.insight) || !StatMean(s.connection) || s.maximumMargin !=
                (int)Math.Floor((s.execution + s.insight + s.connection) / 3 + 1e-9) || s.maximumMargin < 10 || s.maximumMargin > 100 ||
                s.marginTenths < 0 || s.marginTenths > 10 * s.maximumMargin || s.movedTiles < 0 || s.movedTiles > 10000 ||
                collected < 0 || (s.UsesManualMap ? collected > s.movedTiles :
                    collected % drop != 0 || collected > Math.Max(0, s.movedTiles - region.EntryDistance) * drop) ||
                s.campCount < 0 || s.campCount > 16 || !validEncounterCount || s.rngState == 0 ||
                s.combatDecisions == null || s.combatDecisions.Count > 7 || !s.combatBases.IsNonNegative ||
                s.combatBases.Execution > 10 || s.combatBases.Insight > 10 || s.combatBases.Connection > 10 ||
                !Enum.IsDefined(typeof(CombatOutcome), s.lastOutcome) ||
                (s.IsSettled ? run.HalfMonthIndex < s.halfMonthOffset : run.HalfMonthIndex != s.halfMonthOffset)) return false;
            if (s.UsesManualMap && !s.manualMap.Validate(run, s)) return false;
            if (s.EncounterPending && (s.encounters < 1 || !string.IsNullOrEmpty(s.definitionJson) || s.marginTenths < 1)) return false;
            if (!s.IsSettled)
            {
                var life = run.LifeProgress;
                if (run.LifeCoreVisitActive || life == null || !life.IsConfirmed || life.HalfMonthOffset != s.halfMonthOffset ||
                    life.ActivityIds == null || life.ActivityIds.Count != 4 || life.ActivityIds[s.slotIndex] != ExplorationSlotSession.ActivityId)
                    return false;
                int cursor = life.Settlement?.NextSlotIndex ?? 0;
                if (s.IsActive ? cursor != s.slotIndex : cursor < s.slotIndex || cursor > s.slotIndex + 1) return false;
            }
            else if (run.HalfMonthIndex == s.halfMonthOffset)
            {
                var life = run.LifeProgress;
                if (life == null || !life.IsConfirmed || life.Settlement == null || life.ActivityIds == null ||
                    life.ActivityIds.Count != 4 || life.ActivityIds[s.slotIndex] != ExplorationSlotSession.ActivityId ||
                    life.Settlement.NextSlotIndex <= s.slotIndex || life.Settlement.Receipts == null ||
                    life.Settlement.Receipts.Count <= s.slotIndex || life.Settlement.Receipts[s.slotIndex]?.ActivityId != ExplorationSlotSession.ActivityId)
                    return false;
            }
            if(s.IsRecoveryPending)
            {
                if(envelopeVersion<=22 || s.lastOutcome!=CombatOutcome.Faint || s.marginTenths!=0 ||
                    run.HalfMonthIndex!=s.halfMonthOffset || run.LifeProgress.Settlement.NextSlotIndex!=s.slotIndex+1)
                    return false;
                var gain=run.TrustQuests.FindAffinityGain(ExplorationSlotSession.RecoveryNpcId,s.RecoveryOccurrenceId);
                if(s.phase==ExplorationPhase.RecoveryAffinity)
                {
                    if(gain==null || gain.RequestedAmount!=1 || gain.InteractionIndex!=-1 ||
                        gain.HalfMonthOffset!=s.halfMonthOffset)return false;
                }
                else if(gain!=null)return false;
            }
            if (s.InCombat && (!s.TryReplayCombat(out _) || s.encounters < 1)) return false;
            if (string.IsNullOrEmpty(s.definitionJson))
            {
                if (s.combatDecisions.Count != 0 || s.combatAwaitingAdvance || s.combatEscaped) return false;
                // A half-up entry of zero resolves directly to Faint, without a seven-turn definition.
                if (s.lastOutcome != CombatOutcome.Pending && !(s.IsFinished && s.lastOutcome == CombatOutcome.Faint &&
                    s.encounters >= 1 && s.marginTenths == 0 && s.elapsedHours >= 1)) return false;
            }
            else
            {
                if (s.encounters < 1 || !s.TryReplayCombat(out var replay) ||
                    (!s.InCombat && (!replay.IsFinished || s.lastOutcome != replay.Outcome))) return false;
            }
            return true;
        }
        private static bool Finite(double value) => !double.IsNaN(value) && !double.IsInfinity(value);
        private static bool StatMean(double value) => Finite(value) && value >= 10 && value <= 100;
    }
}
