using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.Core;
using UDT3.State;

namespace UDT3.Runtime
{
    /// <summary>Immutable representative route subset; not the full v6 fourteen-region resource/chest map.</summary>
    public sealed class ExplorationRegionDefinition
    {
        public string Id { get; }
        public string Name { get; }
        public string ResourceId { get; }
        public string ResourceName { get; }
        public string Unit { get; }
        public int DropQuantity => 1;
        public int LegacyDropQuantity { get; }
        public int Threat { get; }
        public int TransitThreat { get; }
        public string Difficulty { get; }
        public int EntryDistance { get; }
        public double TransitEncounterProbability { get; }
        public double TargetEncounterProbability { get; }
        internal ExplorationRegionDefinition(string id, string name, string resource, string resourceName,
            string unit, int drop, int entry, double transitHazardPer100, double targetHazardPer100,
            int threat, int transitThreat, string difficulty)
        {
            Id = id; Name = name; ResourceId = resource; ResourceName = resourceName; Unit = unit;
            LegacyDropQuantity = drop; EntryDistance = entry;
            Threat = threat; TransitThreat = transitThreat; Difficulty = difficulty;
            TransitEncounterProbability = 1 - Math.Pow(1 - transitHazardPer100, .01);
            TargetEncounterProbability = 1 - Math.Pow(1 - targetHazardPer100, .01);
        }
    }

    /// <summary>One call moves one tile or rests six hours. Resource grants and settlement remain with the run owner.</summary>
    public static class ExplorationSlotSession
    {
        // Historical identifiers remain valid: selecting another target must not change the frozen activity/profile key.
        public const string RegionId = "W1";
        public const string ActivityId = "ACT_EXPLORE_WEST_PASTURE";
        public const string RecoveryNpcId = "NPC_INNKEEPER";
        public const double CampHours = 6;
        // Reference policy: 6h camping per 24h walking, 1h per encounter.
        // Expected encounters per 24h total = 24/(1.25*18.4+1) = 1.
        // Escapes and different rest/movement policies change actual counts.
        // Escapes, early returns and different growth/camping policies change observed rates.
        public const double MeanMovingHoursBetweenEncounters = 18.4;
        public static double EncounterProbabilityForStep(double tileHours)
        {
            if(double.IsNaN(tileHours) || double.IsInfinity(tileHours) || tileHours<=0)
                throw new ArgumentOutOfRangeException(nameof(tileHours));
            // Encounter is checked before moving: geometric expected failed steps = (1-p)/p.
            return tileHours/(MeanMovingHoursBetweenEncounters+tileHours);
        }
        public static int ThreatAt(string regionId,int movedTiles)
        {
            if(!TryGetRegion(regionId,out var region))throw new ArgumentException("탐방 지역을 확인해 주세요.",nameof(regionId));
            return movedTiles<region.EntryDistance ? region.TransitThreat : region.Threat;
        }
        // A separate stable draw keeps escape/discovery RNG and saved combat definitions intact.
        // Only the eastern pasture (the first 70 tiles toward E2) uses the 60:40 mix.
        public static int EncounterThreatAt(string regionId, int movedTiles, string runId,
            int halfMonth, int slot, int encounterNumber)
        {
            int regionalThreat = ThreatAt(regionId, movedTiles);
            bool pasture = regionId == "E2" &&
                TryGetRegion(regionId, out var region) && movedTiles < region.EntryDistance;
            if (!pasture) return regionalThreat;
            unchecked
            {
                uint hash = 2166136261u;
                foreach (char c in runId ?? "") hash = (hash ^ c) * 16777619u;
                hash = (hash ^ (uint)halfMonth) * 16777619u;
                hash = (hash ^ (uint)slot) * 16777619u;
                hash = (hash ^ (uint)encounterNumber) * 16777619u;
                hash ^= hash >> 16; hash *= 0x7feb352du;
                hash ^= hash >> 15; hash *= 0x846ca68bu;
                hash ^= hash >> 16;
                return hash / 4294967296.0 < .6 ? 3 : 4;
            }
        }
        // v6 map_plan.json: E1=70 tiles before E2, S1=80 before S2. Only each representative quest material is supplied.
        // Background and enemy content currently reuse the existing pasture/sprout presentation for all four routes.
        private static readonly IReadOnlyList<ExplorationRegionDefinition> Regions = Array.AsReadOnly(new[]
        {
            new ExplorationRegionDefinition("W3", "남쪽 성벽", "", "", "", 1, 140, .05, .08, 7, 4, "중간"),
            new ExplorationRegionDefinition("W4", "남쪽 성 광장", "", "", "", 1, 210, .05, .08, 8, 4, "중간"),
            new ExplorationRegionDefinition("S3", "서쪽 갈라진 바다", TrustQuestDefinitions.CoarseSaltCrystalsId, "거래 견본용 굵은 소금 결정", "덩이", 1, 160, .05, .08, 7, 4, "중간"),
            new ExplorationRegionDefinition("E3", "동쪽 호수", TrustQuestDefinitions.CattailFluffId, "부들 꽃솜", "묶음", 1, 140, .04, .05, 5, 3, "쉬움"),
            new ExplorationRegionDefinition("W2", "서쪽 숲길", TrustQuestDefinitions.StraightBranchesId, "곧은 나뭇가지", "개", 1, 70, .04, .05, 5, 4, "중간"),
            new ExplorationRegionDefinition("E1", "동쪽 초장", TrustQuestDefinitions.WildMintLeafId, "들박하 잎", "장", 1, 0, .04, .04, 3, 3, "쉬움"),
            new ExplorationRegionDefinition("N2", "골고다", "", "", "", 1, 70, .08, .08, 9, 7, "어려움"),
            new ExplorationRegionDefinition("N3", "죽음길", "", "", "", 1, 140, .08, .08, 11, 7, "어려움"),
            new ExplorationRegionDefinition("N4", "빛의 하늘길", "", "", "", 1, 210, .08, .08, 13, 7, "어려움"),
            new ExplorationRegionDefinition("N1", "저녁 별길", TrustQuestDefinitions.TransparentMicaId, "얇고 투명한 운모 조각", "개", 1, 0, .08, .08, 7, 7, "어려움"),
            new ExplorationRegionDefinition("W1", "서쪽 초장", TrustQuestDefinitions.SoftDryGrassId, "부드러운 마른풀", "묶음", 3, 0, .04, .04, 4, 4, "중간"),
            new ExplorationRegionDefinition("S1", "남쪽 초장", TrustQuestDefinitions.ToughGrassStalksId, "질긴 풀줄기", "묶음", 3, 0, .05, .05, 4, 4, "중간"),
            new ExplorationRegionDefinition("S2", "서쪽 광야", TrustQuestDefinitions.ThickFiberStalksId, "두꺼운 섬유줄기", "묶음", 2, 80, .05, .08, 5, 4, "중간"),
            new ExplorationRegionDefinition("E2", "동쪽 숲길", TrustQuestDefinitions.ResinLumpsId, "송진 덩이", "개", 2, 70, .04, .05, 4, 3, "쉬움")
        });
        public static IReadOnlyList<ExplorationRegionDefinition> AvailableRegions => Regions;
        public static bool TryGetRegion(string regionId, out ExplorationRegionDefinition definition)
        {
            foreach (var region in Regions)
                if (string.Equals(region.Id, regionId, StringComparison.Ordinal)) { definition = region; return true; }
            definition = null; return false;
        }
        private static readonly string[][] Groups = {
            new[] {"STAT_STAMINA","STAT_AGILITY","STAT_CRAFT"},
            new[] {"STAT_KNOWLEDGE","STAT_OBSERVATION","STAT_INTUITION"},
            new[] {"STAT_EMPATHY","STAT_LEADERSHIP","STAT_CREATIVITY"}};
        [Serializable] private sealed class ActionCatalog { public CombatActionDefinition[] actions; }

        public static bool Begin(RunState run, int slotIndex, int totalHours, out string reason)
        {
            reason = "탐방을 시작할 수 없습니다.";
            if (run?.ExplorationProgress == null || run.PlayerState == null || run.SaveVersion != RunState.CurrentSaveVersion ||
                !ExplorationProgressState.Validate(run) || slotIndex < 0 || slotIndex > 3 || (totalHours != 72 && totalHours != 96) ||
                run.LifeCoreVisitActive || (run.CombatProgress != null && run.CombatProgress.Phase != CombatFlowPhase.Completed) ||
                run.LifeProgress == null || !run.LifeProgress.IsConfirmed || run.LifeProgress.HalfMonthOffset != run.HalfMonthIndex ||
                run.LifeProgress.ActivityIds == null || run.LifeProgress.ActivityIds.Count != 4 ||
                run.LifeProgress.ActivityIds[slotIndex] != ActivityId || (run.LifeProgress.Settlement?.NextSlotIndex ?? 0) != slotIndex ||
                (run.ExplorationProgress.HasPayload && (!run.ExplorationProgress.IsSettled || run.ExplorationProgress.IsRecoveryPending ||
                    (run.ExplorationProgress.HalfMonthOffset == run.HalfMonthIndex && run.ExplorationProgress.SlotIndex >= slotIndex)))) return false;
            if (!TryGetRegion(run.TrustQuests?.GetExplorationRegion(run.HalfMonthIndex, slotIndex), out var region))
            { reason = "선택한 탐방 지역을 확인할 수 없습니다."; return false; }
            var means = new double[3];
            for (int g = 0; g < 3; g++)
            {
                int sum = 0;
                foreach (var id in Groups[g])
                { if (!run.PlayerState.TryGetStatProgress(id, out int value, out _) || value < 10 || value > 100) return false; sum += value; }
                means[g] = sum / 3.0;
            }
            var rulesAsset = Resources.Load<TextAsset>("Combat/OwnerStatConversionV1");
            if (rulesAsset == null || !CombatStatConverter.TryCapture(run.PlayerState,
                CombatStatConversionDefinition.FromJson(rulesAsset.text), out var projected, out reason)) return false;
            int seed = unchecked(run.RunSeed * 397 ^ run.HalfMonthIndex * 31 ^ slotIndex * 7919 ^ 0x13579BDF);
            run.ExplorationProgress.Begin(run.RunId, run.HalfMonthIndex, slotIndex, totalHours, seed,
                means[0], means[1], means[2], (int)Math.Floor((means[0] + means[1] + means[2]) / 3 + 1e-9), projected.BaseValues, region);
            reason = ""; return true;
        }

        public static bool Advance(RunState run, out string reason)
        {
            if (!Moving(run, out var s, out reason)) return false;
            if(s.UsesManualMap){reason="이동 방향을 선택해 탐방을 진행해 주세요.";return false;}
            if (!TryGetRegion(s.RegionId, out var region)) return false;
            if (s.marginTenths == 0) return Camp(run, out reason);
            double hours = 24 / s.TilesPerDay;
            if (s.totalHours - s.elapsedHours + 1e-9 < hours)
            { s.elapsedHours = s.totalHours; s.Finish("탐방 시간이 끝나 마을로 돌아왔습니다."); return true; }
            // Preserve a saved schema2 outing's old rates/one-encounter contract. New
            // schema3 outings use elapsed movement time, independent of player speed.
            double hazard=s.UsesRepeatedEncounters ? EncounterProbabilityForStep(hours) :
                s.movedTiles<region.EntryDistance ? region.TransitEncounterProbability : region.TargetEncounterProbability;
            if((s.UsesRepeatedEncounters || s.encounters==0) && s.totalHours-s.elapsedHours>=1.25 && s.Draw()<hazard)
            {
                // A new encounter owns a new definition/card-use ledger. Never clear an
                // active fight on resume; this runs only from a valid Moving state.
                s.definitionJson="";s.combatDecisions=new List<SavedCombatDecision>();
                s.combatAwaitingAdvance=s.combatEscaped=false;s.lastOutcome=CombatOutcome.Pending;
                s.encounters++;s.phase=ExplorationPhase.Encounter;
                s.lastEventText="초장의 새싹과 마주쳤습니다.";return true;
            }
            s.Spend(hours); s.marginTenths--; s.movedTiles++;
            s.lastEventText = region.Id == RegionId ? "초장을 걸었습니다." :
                s.movedTiles <= region.EntryDistance ? region.Name + "으로 이동하고 있습니다." : region.Name + "을 탐방했습니다.";
            if (!string.IsNullOrEmpty(region.ResourceId) && s.movedTiles > region.EntryDistance && s.Draw() < .05 && s.Draw() < s.DiscoveryProbability)
            { int quantity=s.UsesRepeatedEncounters ? region.DropQuantity : region.LegacyDropQuantity;
                s.collectedQuantity += quantity;
                s.lastEventText = region.ResourceName + " " + quantity + region.Unit +
                    (region.Unit == "개" ? "를" : "을") + " 발견했습니다."; }
            if (s.elapsedHours >= s.totalHours - 1e-9) { s.elapsedHours = s.totalHours; s.Finish("탐방 시간이 끝나 마을로 돌아왔습니다."); }
            reason = ""; return true;
        }

        public static bool Camp(RunState run, out string reason)
        {
            if (!Moving(run, out var s, out reason)) return false;
            if (s.totalHours - s.elapsedHours < CampHours)
            { s.elapsedHours = s.totalHours; s.Finish("탐방 시간이 끝나 마을로 돌아왔습니다."); return true; }
            s.Spend(CampHours); s.marginTenths = s.maximumMargin * 10; s.campCount++;
            s.lastEventText = "6시간 쉬어 여유를 모두 회복했습니다.";
            if (s.elapsedHours >= s.totalHours - 1e-9) s.Finish("탐방 시간이 끝나 마을로 돌아왔습니다.");
            reason = ""; return true;
        }

        public static bool TryEscape(RunState run, out bool escaped, out string reason)
        {
            escaped = false; reason = "도주를 선택할 수 없습니다.";
            if (!Valid(run) || !run.ExplorationProgress.EncounterPending) return false;
            var s = run.ExplorationProgress;
            int beforeRng = s.rngState;
            escaped = s.Draw() < s.EscapeProbability;
            if (escaped) { s.phase = ExplorationPhase.Moving; s.lastEventText = "무사히 도망쳤습니다. 탐방을 계속합니다."; }
            else if (!BeginCombat(run, out _, out reason))
            { s.rngState = beforeRng; return false; }
            s.Spend(.25);
            reason = ""; return true;
        }

        public static bool BeginCombat(RunState run, out MemoryCombatSession session, out string reason)
        {
            session = null; reason = "전투를 시작할 수 없습니다.";
            if (!Valid(run) || !run.ExplorationProgress.EncounterPending) return false;
            var s = run.ExplorationProgress;
            int entry = (s.marginTenths + 5) / 10;
            if (entry == 0)
            {
                // The encounter uses exact half-up rounding. Zero composure is already Faint under the existing rules;
                // the positive-entry seven-turn engine is not instantiated or silently raised to one.
                s.Spend(1); s.marginTenths = 0; s.lastOutcome = CombatOutcome.Faint;
                s.Finish("전투에 들어갈 여유가 남지 않아 기절했습니다. 확보한 물품은 보관됩니다.");
                reason = ""; return true;
            }
            // Enemy actions use production combat text, independently of quest material and the locked test fixture.
            var asset = Resources.Load<TextAsset>("Combat/ExplorationSproutActions");
            if (asset == null) { reason = "기존 새싹 행동 원고가 없습니다."; return false; }
            var source = JsonUtility.FromJson<ActionCatalog>(asset.text)?.actions;
            if (source == null || source.Length != 12) { reason = "새싹 행동 원고를 확인할 수 없습니다."; return false; }
            var cards = new List<CombatCardDefinition>();
            if (run.MemoryCards == null || !run.MemoryCards.ValidateEnvelope()) return false;
            foreach (string id in run.MemoryCards.EquippedCardIds)
            {
                if (string.IsNullOrEmpty(id)) continue;
                var owned = run.MemoryCards.Find(id); var content = MemoryCardLibrary.Find(id);
                if (owned == null || content == null) { reason = "장착한 기억 카드 원고를 확인할 수 없습니다."; return false; }
                cards.Add(new CombatCardDefinition(id, content.Title, content.Description, owned.Imprint));
            }
            // All content checks precede RNG/resource mutation. Freeze the actual resolved definition before the first input.
            foreach (var action in source)
                if (action == null || action.Axis < CombatAxis.Execution || action.Axis > CombatAxis.Connection ||
                    string.IsNullOrWhiteSpace(action.Title) || string.IsNullOrWhiteSpace(action.Description))
                { reason = "새싹 행동 원고를 확인할 수 없습니다."; return false; }
            int rngBefore = s.rngState;
            CombatEncounterDefinition definition;
            try
            {
                double axisRoll = s.Draw();
                int dominant=axisRoll<.5 ? 0 : axisRoll<.75 ? 1 : 2;
                CombatVector enemy;
                if(!s.UsesRepeatedEncounters)
                    enemy=dominant==0 ? new CombatVector(2,1,1) : dominant==1 ? new CombatVector(1,2,1) : new CombatVector(1,1,2);
                else
                {
                    int threat=s.UsesManualMap ? s.MapState.EncounterThreat : EncounterThreatAt(s.RegionId,s.MovedTiles,s.runId,s.HalfMonthOffset,s.SlotIndex,s.EncounterCount),level=threat/3,remainder=threat%3;
                    var values=new[]{level,level,level};
                    for(int n=0;n<remainder;n++)values[(dominant+n)%3]++;
                    enemy=new CombatVector(values[0],values[1],values[2]);
                }
                int bonus = s.Draw() < .5 ? 0 : 1;
                int start = (int)(s.Draw() * 3);
                var actions = new CombatActionDefinition[7];
                for (int n = 0; n < actions.Length; n++)
                { int axis = (start + n) % 3; actions[n] = source[axis * 4 + (int)(s.Draw() * 4)]; }
                definition = CombatEncounterDefinition.CreateAxisSelection(cards.ToArray(), actions, enemy, entry,
                    s.maximumMargin + bonus, s.combatBases, CombatAxisComparison.EnemyActingAxis);
                if (!MemoryCombatSession.TryCreate(definition, out session, out reason)) { s.rngState = rngBefore; return false; }
            }
            catch (Exception exception) when (exception is ArgumentException || exception is OverflowException)
            { s.rngState = rngBefore; reason = "현재 전투 입력을 확인할 수 없습니다."; return false; }
            s.definitionJson = JsonUtility.ToJson(definition); s.combatDecisions = new List<SavedCombatDecision>();
            s.combatAwaitingAdvance = s.combatEscaped = false; s.phase = ExplorationPhase.Combat; s.Spend(1);
            s.lastEventText = "초장의 새싹과 겨룹니다."; reason = ""; return true;
        }

        /// <summary>One escape attempt consumes this turn on failure; success keeps remaining composure.</summary>
        public static bool TryEscapeCombat(RunState run, int expectedTurn, out bool escaped, out string reason)
        {
            escaped=false;
            if (!RestoreCombat(run,out var session,out reason) || session.IsFinished || session.AwaitingAdvance || session.TurnIndex!=expectedTurn) return false;
            var s=run.ExplorationProgress;
            escaped=s.Draw()<s.EscapeProbability;
            s.Spend(.25);
            if (escaped)
            {
                if (!session.TryRetreat(expectedTurn,out reason)) return false;
                s.CaptureCombat(session);s.combatEscaped=true;
                return CompleteCombat(run,out reason);
            }
            // No defense was chosen while attempting escape: receive the acting enemy axis in full.
            var wrong=(CombatAxis)(((int)session.CurrentAction.Axis+1)%3);
            if (!session.TryDecide(expectedTurn,wrong,-1,out _,out reason)) return false;
            s.CaptureCombat(session);s.lastEventText="도망치지 못했습니다.";
            return true;
        }
        public static bool RestoreCombat(RunState run, out MemoryCombatSession session, out string reason)
        {
            session = null; reason = "저장된 탐방 전투를 확인할 수 없습니다.";
            if (!Valid(run) || !run.ExplorationProgress.InCombat || !run.ExplorationProgress.TryReplayCombat(out session)) return false;
            reason = ""; return true;
        }
        public static bool DecideCombat(RunState run, int expectedTurn, CombatAxis axis, int boostCardIndex,
            out CombatTurnReceipt receipt, out string reason)
        {
            receipt = null;
            if (!RestoreCombat(run, out var session, out reason) || !session.TryDecide(expectedTurn, axis, boostCardIndex, out receipt, out reason)) return false;
            run.ExplorationProgress.CaptureCombat(session); return true;
        }
        public static bool AdvanceCombatTurn(RunState run, out string reason)
        {
            if (!RestoreCombat(run, out var session, out reason) || !session.TryAdvanceTurn(out reason)) return false;
            run.ExplorationProgress.CaptureCombat(session); return true;
        }
        public static bool CompleteCombat(RunState run, out string reason)
        {
            if (!RestoreCombat(run, out var session, out reason) || !session.IsFinished)
            { reason = "아직 전투가 끝나지 않았습니다."; return false; }
            var s = run.ExplorationProgress;
            s.lastOutcome = session.Outcome;
            s.marginTenths = session.Outcome == CombatOutcome.Faint ? 0 : Math.Max(0,
                Math.Min(s.maximumMargin * 10, s.marginTenths + 10 * (session.Composure - session.InitialComposure)));
            if (session.Outcome == CombatOutcome.Faint) s.Finish("기절하여 마을로 돌아왔습니다. 확보한 물품은 보관됩니다.");
            else if (session.Outcome == CombatOutcome.Retreat)
            { s.phase = ExplorationPhase.Moving; s.lastEventText = "상대에게서 물러났습니다. 남은 여유로 탐방을 계속합니다."; }
            else { s.phase = ExplorationPhase.Moving; s.lastEventText = "전투에서 줄어든 여유로 탐방을 계속합니다."; }
            reason = ""; return true;
        }
        public static bool MarkSettled(RunState run, out string reason)
        {
            reason = "아직 탐방 정산을 확정할 수 없습니다.";
            if (!Valid(run) || !run.ExplorationProgress.IsFinished || run.ExplorationProgress.IsRecoveryPending) return false;
            int slot = run.ExplorationProgress.SlotIndex;
            var settled = run.LifeProgress?.Settlement;
            if (settled == null || settled.NextSlotIndex <= slot || settled.Receipts == null ||
                settled.Receipts.Count <= slot || settled.Receipts[slot]?.ActivityId != ActivityId) return false;
            run.ExplorationProgress.phase = ExplorationPhase.Settled; reason = ""; return true;
        }
        public static bool BeginRecovery(RunState run,out string reason)
        {
            reason="기절 후 여관 회복을 시작할 수 없습니다.";
            var s=run?.ExplorationProgress;
            if(!Valid(run) || s.Phase!=ExplorationPhase.Settled || s.LastOutcome!=CombatOutcome.Faint ||
                run.HalfMonthIndex!=s.HalfMonthOffset || run.LifeProgress?.Settlement?.NextSlotIndex!=s.SlotIndex+1 ||
                run.TrustQuests.FindAffinityGain(RecoveryNpcId,s.RecoveryOccurrenceId)!=null)return false;
            s.phase=ExplorationPhase.RecoveryNotice;reason="";return true;
        }
        public static bool AdvanceRecoveryNotice(RunState run,out string reason)
        {
            reason="구조 안내를 마친 후 회복 대화로 넘어갈 수 있습니다.";
            if(!Valid(run) || run.ExplorationProgress.Phase!=ExplorationPhase.RecoveryNotice)return false;
            run.ExplorationProgress.phase=ExplorationPhase.RecoveryDialogue;reason="";return true;
        }
        public static bool CompleteRecoveryDialogue(RunState run,out string reason)
        {
            reason="마르다와의 회복 대화를 마친 뒤 진행할 수 있습니다.";
            var s=run?.ExplorationProgress;
            if(!Valid(run) || s.Phase!=ExplorationPhase.RecoveryDialogue)return false;
            if(!TrustQuestService.TryRecordUnscheduledAffinity(run,RecoveryNpcId,1,s.RecoveryOccurrenceId,out _,out reason))return false;
            s.phase=ExplorationPhase.RecoveryAffinity;return true;
        }
        public static bool CanFinishRecovery(RunState run)
        {
            var s=run?.ExplorationProgress;
            if(!Valid(run) || s.Phase!=ExplorationPhase.RecoveryAffinity)return false;
            var gain=run.TrustQuests.FindAffinityGain(RecoveryNpcId,s.RecoveryOccurrenceId);
            return gain!=null && (gain.ActualDelta==0 || gain.FeedbackAcknowledged);
        }
        public static bool FinishRecovery(RunState run,out string reason)
        {
            reason="친밀도 안내를 확인한 뒤 회복을 마칠 수 있습니다.";
            if(!CanFinishRecovery(run))return false;
            run.ExplorationProgress.phase=ExplorationPhase.Settled;reason="";return true;
        }
        private static bool Valid(RunState run) => run != null && run.SaveVersion == RunState.CurrentSaveVersion && ExplorationProgressState.Validate(run);
        private static bool Moving(RunState run, out ExplorationProgressState state, out string reason)
        {
            state = run?.ExplorationProgress; reason = "현재 이동을 진행할 수 없습니다.";
            if (!Valid(run) || state.Phase != ExplorationPhase.Moving) return false;
            reason = ""; return true;
        }
    }
}
