using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.Core;

namespace UDT3.State
{
    [Serializable]
    public class RunState
    {
        public const int CurrentSaveVersion = 26;
        [SerializeField] private BirthdayProgressState birthdayProgress;
        public BirthdayProgressState Birthdays => birthdayProgress;
        [SerializeField] private CoreXpRewardState coreXpRewards;
        public CoreXpRewardState CoreXpRewards => coreXpRewards;
        [SerializeField] private EndingProgressState endingProgress;
        public EndingProgressState EndingProgress => endingProgress;
        [SerializeField] private RunCallbackProgressState callbackProgress;
        public RunCallbackProgressState CallbackProgress => callbackProgress;
        [SerializeField] private WorldProgressState worldProgress;
        public WorldProgressState WorldProgress => worldProgress;
        [NonSerialized] private bool ownedFullAlphaCoreXpAuthorized;
        internal bool HasOwnedFullAlphaCoreXpAuthorization => ownedFullAlphaCoreXpAuthorized;
        internal void AuthorizeOwnedFullAlphaCoreXp() => ownedFullAlphaCoreXpAuthorized = true;
        // Save22 pins the rules of this run; SaveVersion alone never selects a growth curve.
        [SerializeField] private string progressionProfileId;
        [SerializeField] private string progressionDefinitionHash;
        [NonSerialized] private bool progressionInitializationClosed;
        [NonSerialized] private bool legacyProgressionEnvelopeValidated;
        public string ProgressionProfileId => progressionProfileId;
        public string ProgressionDefinitionHash => progressionDefinitionHash;
        public UDT3.Runtime.ProgressionProfile ProgressionProfile =>
            UDT3.Runtime.ProgressionProfiles.TryGet(progressionProfileId, progressionDefinitionHash, out var profile) ? profile : null;

        public bool ValidateProgressionProfile()
        {
            var profile = ProgressionProfile;
            return profile != null && playerState != null && ReferenceEquals(playerState.GrowthProfile, profile);
        }

        // Only a genuinely fresh, not-yet-persisted run may choose its rule bundle.
        public bool TryInitializeProgressionProfile(UDT3.Runtime.ProgressionProfile profile)
        {
            if (profile == null || progressionInitializationClosed || saveVersion != CurrentSaveVersion ||
                !UDT3.Runtime.ProgressionProfiles.TryGet(profile.Id, profile.DefinitionHash, out var registered) ||
                !ReferenceEquals(profile, registered) || playerState == null || halfMonthIndex != 0 ||
                hasLifeProgress || lifeProgress != null || lifeCoreVisitActive || hasCalendarPlacements || hasCombatProgress ||
                coreXpRewards == null || !coreXpRewards.IsFreshDisabled ||
                callbackProgress == null || callbackProgress.HasPayload ||
                VisitPrelude != null || (visitAbsences?.Count ?? -1) != 0 ||
                (coreMigrationReceipts?.Count ?? -1) != 0 || !IsCleanCoreProgress(activeCoreEventState) ||
                (jobEvidenceState?.PrimarySelections?.Count ?? -1) != 0 ||
                (jobEvidenceState?.HistoricalSelections?.Count ?? -1) != 0 ||
                (styleState?.Observations?.Count ?? -1) != 0 ||
                (styleState?.HistoricalObservations?.Count ?? -1) != 0 || !HasFreshStyleCounts() ||
                (eventStates?.CompletedEventIds?.Count ?? -1) != 0 ||
                (memoryState?.GlobalTags?.Count ?? -1) != 0 || (memoryState?.EventMemoryRecords?.Count ?? -1) != 0 ||
                (memoryState?.NpcMemoryTagsByNpc?.Count ?? -1) != 0 || (memoryState?.FriendMemoryTagsByFriend?.Count ?? -1) != 0 ||
                (memoryState?.CallbackConsumedIds?.Count ?? -1) != 0 ||
                (relationStates?.NpcRelations?.Count ?? -1) != 0 ||
                routineDialogue == null || routineDialogue.HasActive || routineDialogue.Completed.Count != 0 ||
                demoChoiceHistory?.HasPayload == true ||
                trustQuests == null || trustQuests.HasPayload || explorationProgress == null || explorationProgress.HasPayload ||
                (memoryCards?.Entries?.Count ?? -1) != 0 ||
                (playerState.InventoryIds?.Count ?? -1) != 0 || (playerState.AccessIds?.Count ?? -1) != 0 ||
                (playerState.TechniqueIds?.Count ?? -1) != 0 || (playerState.KnowledgeIds?.Count ?? -1) != 0 ||
                playerState.Stats == null || playerState.Stats.Count != 9)
                return false;
            foreach (var stat in playerState.Stats)
                if (stat == null || stat.Value != 10 || stat.Xp != 0) return false;
            if (!playerState.BindGrowthProfile(profile)) return false;
            progressionProfileId = profile.Id; progressionDefinitionHash = profile.DefinitionHash;
            progressionInitializationClosed = true;
            return true;
        }

        private bool HasFreshStyleCounts()
        {
            if (styleState?.Counts == null) return false;
            var expected = UDT3.State.StyleState.CreateEmpty().Counts;
            if (styleState.Counts.Count != expected.Count) return false;
            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (var count in styleState.Counts)
            {
                if (count == null || count.Count != 0 || !seen.Add(count.StyleSide.Value)) return false;
                bool known = false;
                foreach (var canonical in expected)
                    if (canonical.StyleSide.Value == count.StyleSide.Value) { known = true; break; }
                if (!known) return false;
            }
            return true;
        }

        internal bool TryBindSavedProgressionProfile()
        {
            var profile = ProgressionProfile;
            if (profile == null || playerState == null || !playerState.BindGrowthProfile(profile)) return false;
            progressionInitializationClosed = true;
            return true;
        }

        // Called only after raw JSON has proved that a pre-profile file declares neither new field.
        internal bool TryBindLegacyProgressionProfile()
        {
            if (saveVersion < 3 || saveVersion >= 22 || playerState == null ||
                !string.IsNullOrEmpty(progressionProfileId) || !string.IsNullOrEmpty(progressionDefinitionHash) ||
                !playerState.BindGrowthProfile(UDT3.Runtime.ProgressionProfiles.Legacy)) return false;
            progressionProfileId = UDT3.Runtime.ProgressionProfiles.Legacy.Id;
            progressionDefinitionHash = UDT3.Runtime.ProgressionProfiles.Legacy.DefinitionHash;
            legacyProgressionEnvelopeValidated = progressionInitializationClosed = true;
            return true;
        }
        internal void MarkProgressionProfilePersisted() => progressionInitializationClosed = true;
        [SerializeField] private TrustQuestState trustQuests = new TrustQuestState();
        [SerializeField] private ExplorationProgressState explorationProgress = new ExplorationProgressState();
        public TrustQuestState TrustQuests => trustQuests;
        public ExplorationProgressState ExplorationProgress => explorationProgress;
        public bool ValidateTrustQuestEnvelope() => trustQuests != null && trustQuests.ValidateEnvelope(this);
        [SerializeField] private bool hasCombatProgress;
        [SerializeField] private RunCombatState combatProgress = new RunCombatState();
        public RunCombatState CombatProgress => hasCombatProgress ? combatProgress : null;
        public bool ValidateCombatProgress() => hasCombatProgress
            ? combatProgress != null && combatProgress.ValidateAt(halfMonthIndex)
            : combatProgress == null || !combatProgress.HasPayload;
        public bool TryBeginCombat(RunCombatState state)
        {
            if(hasCombatProgress || state==null || !state.ValidateAt(halfMonthIndex))return false;
            combatProgress=state;hasCombatProgress=true;return true;
        }
        [SerializeField] private UDT3.Runtime.RunMemoryCollection memoryCards;
        public UDT3.Runtime.RunMemoryCollection MemoryCards => memoryCards;
        internal bool ValidateMemoryCardEnvelope() => memoryCards != null && memoryCards.ValidateEnvelope();
        [SerializeField] private bool hasCalendarPlacements;
        [SerializeField] private CalendarPlacementState calendarPlacements = new CalendarPlacementState();
        public CalendarPlacementState CalendarPlacements => hasCalendarPlacements ? calendarPlacements : null;
        public void CaptureCalendarPlacements(CalendarPlacementState placements)
        {
            if (hasCalendarPlacements || placements == null || !placements.IsValid(runSeed, playerState?.Birthday))
                throw new InvalidOperationException("Calendar placements must be valid and captured exactly once.");
            calendarPlacements = placements;
            hasCalendarPlacements = true;
        }
        [SerializeField] private VisitPreludeProgress visitPrelude;
        public VisitPreludeProgress VisitPrelude => visitPrelude!=null && visitPrelude.HasPayload ? visitPrelude : null;
        internal void SetVisitPrelude(VisitPreludeProgress progress) => visitPrelude=progress;
        [SerializeField] private List<VisitOutcomeState> visitAbsences = new List<VisitOutcomeState>();
        public IReadOnlyList<VisitOutcomeState> VisitAbsences => visitAbsences?.AsReadOnly();
        public VisitOutcomeState FindVisitAbsence(int offset, int slot, string activity) =>
            visitAbsences?.Find(x => x != null && x.Matches(offset,slot,activity));
        internal void AddVisitAbsence(VisitOutcomeState outcome) => visitAbsences.Add(outcome);
        private bool ValidateVisitAbsences()
        {
            if(visitAbsences==null)return false;
            var keys=new HashSet<string>();
            foreach(var entry in visitAbsences)
            {
                if(entry==null || !entry.IsValid || entry.HalfMonthOffset>halfMonthIndex ||
                    (saveVersion >= 17 && entry.Receipt.AdditionalStatReceipts == null) ||
                    !keys.Add(entry.HalfMonthOffset+":"+entry.Receipt.SlotIndex))return false;
                if(routineDialogue!=null && (routineDialogue.HasCompletedOwner(entry.HalfMonthOffset,entry.Receipt.SlotIndex,entry.Receipt.ActivityId) ||
                    (routineDialogue.HasActive && routineDialogue.Active.MatchesOwner(entry.HalfMonthOffset,entry.Receipt.SlotIndex,entry.Receipt.ActivityId))))return false;
                if(entry.HalfMonthOffset==halfMonthIndex)
                {
                    if(!RoutineDialogueState.ReceiptMatches(LifeProgress,halfMonthIndex,entry.Receipt.SlotIndex,entry.Receipt.ActivityId) ||
                        JsonUtility.ToJson(entry.Receipt)!=JsonUtility.ToJson(LifeProgress.Settlement.Receipts[entry.Receipt.SlotIndex]))return false;
                    if(LifeProgress.Settlement.Purchases!=null)
                        foreach(var purchase in LifeProgress.Settlement.Purchases)
                            if(purchase!=null && purchase.BoundarySlotCount==entry.Receipt.SlotIndex+1)return false;
                }
            }
            return true;
        }

        [Header("Technical")]
        [SerializeField] private int saveVersion;
        [SerializeField] private string runId;
        [SerializeField] private int runSeed;

        [Header("Calendar")]
        [SerializeField] private int halfMonthIndex;

        [Header("Life Progress")]
        [SerializeField] private bool hasLifeProgress;
        [SerializeField] private LifeProgressState lifeProgress;
        [SerializeField] private bool lifeCoreVisitActive;

        [Header("General Life Dialogue - Save9")]
        [SerializeField] private RoutineDialogueState routineDialogue;

        // Optional observation ledger added in v120; absent in existing Save23 files.
        [SerializeField] private DemoChoiceHistory demoChoiceHistory;

        [Header("Current Core Position")]
        [SerializeField] private StableId currentEventId;
        [SerializeField] private StableId currentNodeId;

        [Header("Active Core Progress - U2 Staging")]
        [SerializeField] private ActiveCoreEventState activeCoreEventState;

        [Header("Core Content History - Save15")]
        [SerializeField] private List<CoreContentMigrationReceipt> coreMigrationReceipts =
            new List<CoreContentMigrationReceipt>();
        public IReadOnlyList<CoreContentMigrationReceipt> CoreMigrationReceipts => coreMigrationReceipts;
        public CoreContentMigrationReceipt FindCoreMigrationReceipt(string eventId, int targetContentVersion) =>
            coreMigrationReceipts?.Find(item => item != null && item.EventId.Value == eventId &&
                item.TargetContentVersion == targetContentVersion);

        internal void AddCoreMigrationReceipt(CoreContentMigrationReceipt receipt) => coreMigrationReceipts.Add(receipt);

        internal void ReplaceCorePosition(string nodeId, ActiveCoreEventState active)
        {
            if (active == null || active.EventId.Value != currentEventId.Value)
                throw new ArgumentException("The active Core snapshot must belong to the current event.", nameof(active));
            currentNodeId = new StableId(nodeId);
            activeCoreEventState = active;
        }

        internal bool ValidateCoreHistoryEnvelope()
        {
            if (coreMigrationReceipts == null || jobEvidenceState == null || styleState == null ||
                !jobEvidenceState.ValidateHistoryEnvelope() || !styleState.ValidateHistoryEnvelope()) return false;
            var keys = new HashSet<string>(StringComparer.Ordinal);
            foreach (var receipt in coreMigrationReceipts)
                if (receipt == null || !receipt.IsValid ||
                    !keys.Add(receipt.EventId.Value + ":" + receipt.TargetContentVersion)) return false;
            return true;
        }

        // Called when a current definition is bound to a genuinely fresh event, never to bless an old saved position.
        public bool TryRegisterFreshCoreContent(CoreEventDefinition definition, out string reason)
        {
            reason = "";
            if (definition == null || !CoreEventContentSchema.IsSupported(definition.ContentSchemaVersion))
            { reason = "Fresh current-content registration requires a supported definition."; return false; }
            if (definition.ContentSchemaVersion == CoreEventContentSchema.LegacyVersion) return true;
            if (definition.ContentVersion <= 0 || saveVersion != CurrentSaveVersion || !ValidateCoreHistoryEnvelope() ||
                definition.EventId.Value != currentEventId.Value || currentNodeId.Value != definition.OpeningNodeId.Value ||
                activeCoreEventState == null || activeCoreEventState.EventId.Value != currentEventId.Value ||
                eventStates == null || memoryState == null || eventStates.IsCompleted(currentEventId.Value) ||
                memoryState.FindEventMemoryRecord(currentEventId.Value) != null ||
                !IsCleanCoreProgress(activeCoreEventState))
            { reason = "Fresh current-content registration requires a clean opening for the same uncompleted event."; return false; }
            foreach (var record in jobEvidenceState.PrimarySelections)
                if (record.EventId.Value == currentEventId.Value)
                { reason = "A fresh opening already has current job evidence."; return false; }
            foreach (var record in styleState.Observations)
                if (record.EventId.Value == currentEventId.Value)
                { reason = "A fresh opening already has current style evidence."; return false; }
            if (FindCoreMigrationReceipt(currentEventId.Value, definition.ContentVersion) == null)
                AddCoreMigrationReceipt(new CoreContentMigrationReceipt(currentEventId.Value, definition.ContentVersion,
                    currentNodeId.Value, activeCoreEventState, CoreContentMigrationStrategy.CurrentFreshOpening));
            return true;
        }

        internal static bool IsCleanCoreProgress(ActiveCoreEventState active) => active != null &&
            string.IsNullOrEmpty(active.ChosenResponsibilityId.Value) && string.IsNullOrEmpty(active.PrimaryJobId.Value) &&
            string.IsNullOrEmpty(active.ChosenStyleChoiceId.Value) && string.IsNullOrEmpty(active.StyleAxis.Value) &&
            string.IsNullOrEmpty(active.StyleSide.Value) && active.StatDepthReached.Value == "NONE" &&
            string.IsNullOrEmpty(active.StatIdUsed.Value) && string.IsNullOrEmpty(active.ResultNodeId.Value);

        [Header("Events")]
        [SerializeField] private EventStateStore eventStates;

        [Header("Player / Memory")]
        [SerializeField] private PlayerState playerState;
        [SerializeField] private MemoryState memoryState;

        [Header("NPC Relations - U5")]
        [SerializeField] private RelationStateStore relationStates;

        [Header("Evidence")]
        [SerializeField] private JobEvidenceState jobEvidenceState;
        [SerializeField] private StyleState styleState;

        public int SaveVersion => saveVersion;
        public string RunId => runId;
        public int RunSeed => runSeed;
        public int HalfMonthIndex => halfMonthIndex;
        public LifeProgressState LifeProgress => hasLifeProgress ? lifeProgress : null;
        public bool LifeCoreVisitActive => lifeCoreVisitActive;
        public RoutineDialogueState RoutineDialogue => routineDialogue;
        public DemoChoiceHistory DemoChoiceHistory => demoChoiceHistory;
        internal DemoChoiceHistory GetOrCreateDemoChoiceHistory()
        {
            if (demoChoiceHistory == null || !demoChoiceHistory.HasPayload)
                demoChoiceHistory = UDT3.State.DemoChoiceHistory.Create();
            return demoChoiceHistory;
        }

        public void SetLifeProgress(LifeProgressState progress, int offset, bool coreActive)
        {
            if (progress == null) throw new ArgumentNullException(nameof(progress));
            if (offset < 0 || progress.HalfMonthOffset != offset) throw new ArgumentOutOfRangeException(nameof(offset));
            lifeProgress = progress;
            hasLifeProgress = true;
            halfMonthIndex = offset;
            lifeCoreVisitActive = coreActive;
        }

        // Version 3 had no life cursor. Version 4 had XP-only life plans. Version 5 used uniform fatigue steps.
        // Versions through 6 had no previous-plan activity ledger. Preserve all old effects and mark earlier history unknown.
        public bool TryUpgradeLegacyVersion()
        {
            int originalVersion = saveVersion;
            if (originalVersion < 26 && endingProgress?.HasPayload == true) return false;
            if (originalVersion < 26 && callbackProgress?.HasPayload == true) return false;
            if (originalVersion < 26 && worldProgress?.HasPayload == true) return false;
            if (originalVersion < 25 && coreXpRewards?.HasPayload == true) return false;
            if (originalVersion < 24 && birthdayProgress?.HasPayload == true) return false;
            if (originalVersion == 25) UDT3.Runtime.CoreXpRewardService.PreserveUnsupportedLegacyActive(this);
            if (!TryUpgradeLegacyVersionCore()) return false;
            if (originalVersion < 23)
            {
                if (trustQuests == null || !trustQuests.TryUpgradeLegacySchema(this) ||
                    !ExplorationProgressState.TryUpgradeLegacy(this, originalVersion)) return false;
            }
            if (originalVersion < 24)
                birthdayProgress = BirthdayProgressState.Create(halfMonthIndex + 1);
            if (originalVersion < 25)
                coreXpRewards = UDT3.Runtime.CoreXpRewardService.UpgradeLegacy(this);
            if (originalVersion < 26) endingProgress = EndingProgressState.CreateEmpty();
            if (originalVersion < 26) callbackProgress = RunCallbackProgressState.CreateEmpty();
            if (originalVersion < 26) worldProgress = WorldProgressState.CreateEmpty(halfMonthIndex + 1);
            return trustQuests != null && trustQuests.SchemaVersion == 2 && ValidateTrustQuestEnvelope() &&
                ExplorationProgressState.Validate(this) && ValidateProgressionProfile() &&
                birthdayProgress != null && birthdayProgress.Validate(this, out _) &&
                UDT3.Runtime.CoreXpRewardService.Validate(this, out _) &&
                UDT3.Runtime.EndingSaveEnvelope.ValidateState(this, out _) &&
                UDT3.Runtime.CallbackService.ValidateState(this, out _) &&
                UDT3.Runtime.FullGameMemorySupply.ValidateState(this, out _) &&
                UDT3.Runtime.WorldEventService.Validate(this, new UDT3.Runtime.LifeCalendar(3,5,4), out _);
        }

        private bool TryUpgradeLegacyVersionCore()
        {
            if (saveVersion < 3 || saveVersion > CurrentSaveVersion) return false;
            if (trustQuests != null && trustQuests.SchemaVersion != (saveVersion < 23 ? 1 : 2)) return false;
            if (saveVersion < 22)
            {
                if (!legacyProgressionEnvelopeValidated && !TryBindLegacyProgressionProfile()) return false;
                if (!ValidateProgressionProfile() || !ReferenceEquals(ProgressionProfile, UDT3.Runtime.ProgressionProfiles.Legacy)) return false;
            }
            else if (!TryBindSavedProgressionProfile() || !ValidateProgressionProfile()) return false;
            if (!UDT3.Runtime.TerminalInterruptionSaveEnvelope.ValidateState(this)) return false;
            if (!UDT3.Runtime.ExplorationXpOutcomeSaveEnvelope.ValidateState(this)) return false;
            // Old versions cannot assert new inventory, quest effects or field progress. Never infer past quest completion.
            if (saveVersion < 21)
            {
                if ((trustQuests != null && trustQuests.HasPayload) ||
                    (explorationProgress != null && (explorationProgress.HasPayload || !ExplorationProgressState.Validate(this)))) return false;
                trustQuests = new TrustQuestState();
                explorationProgress = new ExplorationProgressState();
            }
            else if (!ValidateTrustQuestEnvelope() || !ExplorationProgressState.Validate(this)) return false;
            if(saveVersion<20 && (hasCombatProgress || (combatProgress!=null && combatProgress.HasPayload) ||
                (lifeProgress?.ActivityHistory?.SkippedSlots??0)!=0))return false;
            if(saveVersion>=20 && !ValidateCombatProgress())return false;
            // A pre-card save cannot assert historical ownership, even if it contains an injected new field.
            if (saveVersion < 18 && memoryCards != null &&
                (!memoryCards.ValidateEnvelope() || memoryCards.Entries.Count != 0)) return false;
            if (saveVersion >= 18 && !ValidateMemoryCardEnvelope()) return false;
            // Save17 stores every grant in a frozen activity. Never infer old secondary XP.
            if (lifeProgress?.Settlement != null &&
                (saveVersion < 17 ? lifeProgress.Settlement.HasXpGrantPayload :
                    !lifeProgress.Settlement.HasValidXpGrantEnvelope)) return false;
            // A file declaring an older format cannot smuggle Save15 archives or migration receipts.
            if (saveVersion < 16 && (hasCalendarPlacements || calendarPlacements != null && calendarPlacements.HasPayload)) return false;
            if (hasCalendarPlacements ? calendarPlacements == null || !calendarPlacements.IsValid(runSeed, playerState?.Birthday)
                : calendarPlacements != null && calendarPlacements.HasPayload) return false;
            if (!hasCalendarPlacements) calendarPlacements = new CalendarPlacementState();
            if (saveVersion >= 3 && saveVersion < 15 &&
                ((coreMigrationReceipts != null && coreMigrationReceipts.Count != 0) ||
                 (jobEvidenceState != null && jobEvidenceState.HasHistoricalPayload) ||
                 (styleState != null && styleState.HasHistoricalPayload))) return false;
            // Save14 persists purchases between frozen activity receipts. Never invent old purchases.
            if (saveVersion >= 3 && saveVersion <= 13 && lifeProgress?.Settlement != null &&
                lifeProgress.Settlement.HasPurchasePayload) return false;
            if ((saveVersion >= 14 && saveVersion <= CurrentSaveVersion) && lifeProgress?.Settlement != null &&
                (lifeProgress.Settlement.PurchaseSchemaVersion != 1 || lifeProgress.Settlement.Purchases == null)) return false;
            // Old completions did not retain their opening variant; never infer past event order.
            if(saveVersion<13)routineDialogue?.ClearLegacyOpeningProvenance();
            if(saveVersion<12 && visitPrelude!=null && visitPrelude.HasPayload)return false;
            if(saveVersion<11)
            {
                if(visitAbsences!=null && visitAbsences.Count>0)return false;
                visitAbsences=new List<VisitOutcomeState>(); // No historical presence is inferred.
            }
            if(saveVersion==18){if(!memoryCards.ValidateLegacyEnvelope())return false;saveVersion=CurrentSaveVersion;}
            if(saveVersion==19)saveVersion=CurrentSaveVersion;
            if(saveVersion==20)saveVersion=CurrentSaveVersion;
            if(saveVersion==21)saveVersion=CurrentSaveVersion;
            if(saveVersion==22)saveVersion=CurrentSaveVersion;
            if(saveVersion==23)saveVersion=CurrentSaveVersion;
            if(saveVersion==24)saveVersion=CurrentSaveVersion;
            if(saveVersion==25)saveVersion=CurrentSaveVersion;
            if (saveVersion == CurrentSaveVersion)
                return ValidateCoreHistoryEnvelope() && (VisitPrelude==null || VisitPrelude.Validate(this)) && ValidateVisitAbsences() && ValidateLifePolicyEnvelope(false) && (!hasLifeProgress ||
                    (lifeProgress.IsActivityHistoryValid() && lifeProgress.IsPreviousPlanValid())) &&
                    routineDialogue != null && routineDialogue.ValidateEnvelope(LifeProgress, lifeCoreVisitActive, memoryState);
            if (saveVersion == 17)
            {
                // Save17 already owns its full multi-stat receipts. Do not run the old scalar-XP upgrade again.
                if (!ValidateCoreHistoryEnvelope() || (VisitPrelude != null && !VisitPrelude.Validate(this)) ||
                    !ValidateVisitAbsences() || !ValidateLifePolicyEnvelope(false) || (hasLifeProgress &&
                    (!lifeProgress.IsActivityHistoryValid() || !lifeProgress.IsPreviousPlanValid())) ||
                    routineDialogue == null || !routineDialogue.ValidateEnvelope(LifeProgress, lifeCoreVisitActive, memoryState)) return false;
                memoryCards = new UDT3.Runtime.RunMemoryCollection();
                saveVersion = CurrentSaveVersion;
                return true;
            }
            if (saveVersion == 15 || saveVersion == 16)
            {
                if (!ValidateCoreHistoryEnvelope() || (VisitPrelude != null && !VisitPrelude.Validate(this)) ||
                    !ValidateVisitAbsences() || !ValidateLifePolicyEnvelope(false) || (hasLifeProgress &&
                    (!lifeProgress.IsActivityHistoryValid() || !lifeProgress.IsPreviousPlanValid())) ||
                    routineDialogue == null || !routineDialogue.ValidateEnvelope(LifeProgress, lifeCoreVisitActive, memoryState)) return false;
                // Save15 history is already authoritative: preserve its receipts and archived evidence.
                return FinishXpGrantUpgrade();
            }
            if(saveVersion==10 || saveVersion==11 || saveVersion==12 || saveVersion==13 || saveVersion==14)
            {
                if((VisitPrelude!=null && !VisitPrelude.Validate(this)) || !ValidateVisitAbsences() || !ValidateLifePolicyEnvelope(false) || (hasLifeProgress &&
                    (!lifeProgress.IsActivityHistoryValid() || !lifeProgress.IsPreviousPlanValid())) ||
                    routineDialogue==null || !routineDialogue.ValidateEnvelope(LifeProgress,lifeCoreVisitActive,memoryState))return false;
                UpgradeValidatedLegacyPurchases();
                return FinishXpGrantUpgrade();
            }
            if (saveVersion == 9)
            {
                if (!ValidateLifePolicyEnvelope(false) || (hasLifeProgress &&
                    (!lifeProgress.IsActivityHistoryValid() || !lifeProgress.IsPreviousPlanValid())) ||
                    routineDialogue == null || !routineDialogue.TryUpgradeSave9(LifeProgress, lifeCoreVisitActive, memoryState)) return false;
                UpgradeValidatedLegacyPurchases();
                return FinishXpGrantUpgrade();
            }
            // Legacy previews never established dialogue completion or a player's actual choice.
            if (saveVersion >= 3 && saveVersion <= 8 && routineDialogue != null && routineDialogue.HasPayload) return false;
            if (saveVersion == 8)
            {
                if (!ValidateLifePolicyEnvelope(false) || (hasLifeProgress &&
                    (!lifeProgress.IsActivityHistoryValid() || !lifeProgress.IsPreviousPlanValid()))) return false;
                return CompleteLegacyUpgrade();
            }
            if (saveVersion == 7)
            {
                if (!ValidateLifePolicyEnvelope(false) || (hasLifeProgress && !lifeProgress.IsActivityHistoryValid())) return false;
                if (hasLifeProgress)
                {
                    if (lifeProgress.PreviousPlanActivityIds != null && lifeProgress.PreviousPlanActivityIds.Count != 0) return false;
                    lifeProgress.MarkLegacyCalendar();
                }
                return CompleteLegacyUpgrade();
            }
            if (saveVersion >= 4 && saveVersion <= 6 && hasLifeProgress &&
                (lifeProgress == null || !lifeProgress.CanMarkLegacyActivityHistory)) return false;
            if (saveVersion == 6)
            {
                if (!ValidateLifePolicyEnvelope(false)) return false;
                if (hasLifeProgress) lifeProgress.MarkLegacyActivityHistory();
                return CompleteLegacyUpgrade();
            }
            if (saveVersion == 5)
            {
                if (!ValidateLifePolicyEnvelope(true)) return false;
                if (hasLifeProgress) lifeProgress.MarkLegacyActivityHistory();
                return CompleteLegacyUpgrade();
            }
            if (saveVersion == 4)
            {
                if (hasLifeProgress && (lifeProgress == null || !lifeProgress.TryMarkLegacyResources())) return false;
                if (!hasLifeProgress && lifeCoreVisitActive) return false;
                if (hasLifeProgress) lifeProgress.MarkLegacyActivityHistory();
                return CompleteLegacyUpgrade();
            }
            if (saveVersion != 3 || hasLifeProgress || lifeCoreVisitActive) return false;
            lifeProgress = null;
            return CompleteLegacyUpgrade();
        }

        private bool CompleteLegacyUpgrade()
        {
            routineDialogue = RoutineDialogueState.Create(false);
            UpgradeValidatedLegacyPurchases();
            return FinishXpGrantUpgrade();
        }

        private bool FinishXpGrantUpgrade()
        {
            // Absence owns another serialized receipt instance after a JSON round trip.
            // Validate all copies before upgrading either side of their equality contract.
            if (visitAbsences == null) return false;
            foreach (var absence in visitAbsences)
                if (absence?.Receipt == null || absence.Receipt.HasAdditionalXpPayload) return false;
            if (lifeProgress?.Settlement != null && !lifeProgress.Settlement.UpgradeLegacyXpGrants()) return false;
            foreach (var absence in visitAbsences) absence.Receipt.MarkLegacySingleStat();
            memoryCards = new UDT3.Runtime.RunMemoryCollection();
            saveVersion = CurrentSaveVersion;
            return true;
        }

        private void UpgradeValidatedLegacyPurchases()
        {
            // Called only after the old envelope passed all checks; a failed load keeps its schema untouched.
            if (lifeProgress?.Settlement != null) lifeProgress.Settlement.UpgradeLegacyPurchases();
            // Meaning reconciliation needs the current Catalog and is performed separately before Core binding.
            coreMigrationReceipts = new List<CoreContentMigrationReceipt>();
            jobEvidenceState?.InitializeLegacyHistory();
            styleState?.InitializeLegacyHistory();
        }

        private bool ValidateLifePolicyEnvelope(bool upgradeLegacyPolicy)
        {
            if (!hasLifeProgress) return !lifeCoreVisitActive;
            if (lifeProgress == null || lifeProgress.HasUndeclaredResourceData) return false;
            if (lifeProgress.ResourceMode == LifeResourceMode.LegacyXpOnly)
                return lifeProgress.Settlement == null || !lifeProgress.Settlement.HasResourcePayload;
            if (lifeProgress.ResourceMode != LifeResourceMode.Resources || lifeProgress.Resources == null) return false;
            return upgradeLegacyPolicy ? lifeProgress.Resources.TryUpgradeLegacyPolicy() : lifeProgress.Resources.IsCurrentPolicyValid();
        }

        public StableId CurrentEventId => currentEventId;
        public StableId CurrentNodeId => currentNodeId;
        public ActiveCoreEventState ActiveCoreEventState => activeCoreEventState;
        public EventStateStore EventStates => eventStates;

        public PlayerState PlayerState => playerState;
        public MemoryState MemoryState => memoryState;
        public RelationStateStore RelationStates => relationStates;
        public JobEvidenceState JobEvidenceState => jobEvidenceState;
        public StyleState StyleState => styleState;

        public static RunState CreateDebugInitialState(
            string eventId,
            string nodeId)
        {
            return CreateDebugInitialState(
                eventId,
                nodeId,
                PlayerState.CreateDebugInitialState());
        }

        // A caller-owned Player can be shared with an isolated in-memory life session.
        // This changes no serialized field or save representation.
        public static RunState CreateDebugInitialState(
            string eventId,
            string nodeId,
            PlayerState sharedPlayer)
        {
            if (sharedPlayer == null)
                throw new ArgumentNullException(nameof(sharedPlayer));
            var growthProfile = sharedPlayer.GrowthProfile;
            if (!UDT3.Runtime.ProgressionProfiles.TryGet(growthProfile.Id, growthProfile.DefinitionHash, out var registeredProfile) ||
                !ReferenceEquals(growthProfile, registeredProfile))
                throw new ArgumentException("The shared player must use a registered growth profile.", nameof(sharedPlayer));

            return new RunState
            {
                saveVersion = CurrentSaveVersion,
                birthdayProgress = BirthdayProgressState.Create(0),
                coreXpRewards = CoreXpRewardState.Create(),
                endingProgress = EndingProgressState.CreateEmpty(),
                callbackProgress = RunCallbackProgressState.CreateEmpty(),
                worldProgress = WorldProgressState.CreateEmpty(0),
                progressionProfileId = growthProfile.Id,
                progressionDefinitionHash = growthProfile.DefinitionHash,
                runId = "DEBUG_U2",
                runSeed = 0,

                // Technical debug placeholder until calendar runtime is wired.
                // The field itself is canonical RunState v2.
                halfMonthIndex = 0,
                routineDialogue = RoutineDialogueState.Create(true),

                currentEventId = new StableId(eventId),
                currentNodeId = new StableId(nodeId),
                activeCoreEventState =
                    ActiveCoreEventState.Create(eventId),
                eventStates =
                    EventStateStore.CreateEmpty(),

                playerState = sharedPlayer,
                trustQuests = TrustQuestState.CreateCurrent(),
                memoryState = MemoryState.CreateEmpty(),
                memoryCards = new UDT3.Runtime.RunMemoryCollection(),
                relationStates = RelationStateStore.CreateEmpty(),
                jobEvidenceState = JobEvidenceState.CreateEmpty(),
                styleState = StyleState.CreateEmpty()
            };
        }

        public void BeginCoreEvent(
            string eventId,
            string openingNodeId)
        {
            currentEventId =
                new StableId(
                    eventId);

            currentNodeId =
                new StableId(
                    openingNodeId);

            activeCoreEventState =
                ActiveCoreEventState.Create(
                    eventId);
        }

        public static RunState CreateSeededLifeInitialState(string eventId, string nodeId, PlayerState player)
        {
            RunState state = CreateDebugInitialState(eventId, nodeId, player);
            byte[] seedBytes = Guid.NewGuid().ToByteArray();
            state.runId = Guid.NewGuid().ToString("N");
            state.runSeed = BitConverter.ToInt32(seedBytes, 0);
            return state;
        }

        public void SetCurrentNodeId(
            string nodeId)
        {
            currentNodeId =
                new StableId(nodeId);
        }
    }
}
