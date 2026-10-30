#if UNITY_EDITOR
using System;
using System.Reflection;
using UDT3.Runtime;
using UDT3.State;
using UnityEngine;

namespace UDT3.EditorTools
{
    // In-memory synthetic fixtures only. Copy into an isolated audit project's
    // Editor folder and call Run from its batch audit; no Owner saves are read.
    public static class BirthdayRewardPipelineAudit
    {
        private const string Learn = "AUDIT_BIRTHDAY_LEARN";
        private const string Work = "AUDIT_BIRTHDAY_WORK";
        private const string Rest = "AUDIT_BIRTHDAY_REST";
        private const string Stamina = "STAT_STAMINA";
        private const string Agility = "STAT_AGILITY";
        private static int checks;
        private static readonly LifeCalendar Calendar = new LifeCalendar(3, 5, 4);
        private static readonly LifeResourcePolicy Resources = new LifeResourcePolicy(
            100, 0, 100, 30, 20, 80, new[] { 100, 110, 120, 130, 140 },
            new[] { 11, 12 }, 10, new[] { 30, 60, 80 }, new[] { 20, 50, 80 });

        public static int Run()
        {
            checks = 0;
            AuditPreviewAndFrozenResume();
            AuditPurchaseRebaseAndResume();
            AuditInvalidInputsAndAtomicFailure();
            return checks;
        }

        // Called by the domain audit immediately after confirming its real
        // birthday-token fixture. It does not mutate the caller's state.
        public static int AuditReservedWorkEnvelope(RunState confirmedUnpaid)
        {
            int before = checks;
            Require(confirmedUnpaid?.LifeProgress?.Settlement?.NextSlotIndex == 0,
                "The envelope fixture must be a confirmed unpaid plan");
            Require(Envelope(confirmedUnpaid), "An unpaid first-slot birthday wage reservation cannot be saved");
            var empty = Clone(confirmedUnpaid);
            JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(BirthdayProgressState.Create(0)), empty.Birthdays);
            Require(!Envelope(empty), "Frozen wage bonus accepted without its birthday/token ledger");
            var state = confirmedUnpaid.LifeProgress;
            foreach (var token in confirmedUnpaid.Birthdays.BonusTokens)
            {
                if (token.ModeId != "WORK" || token.ValidHalfMonthOffset != confirmedUnpaid.HalfMonthIndex) continue;
                int first = -1, repeated = -1;
                for (int slot = 0; slot < state.ActivityIds.Count; slot++)
                    if (token.ContainsActivity(state.ActivityIds[slot]))
                    { if (first < 0) first = slot; else { repeated = slot; break; } }
                if (repeated < 0) continue;
                var duplicate = Clone(confirmedUnpaid);
                JsonUtility.FromJsonOverwrite("{\"wageBonusPercent\":25}", duplicate.LifeProgress.Settlement.ResourceInputs[repeated]);
                Require(!Envelope(duplicate), "A later repetition received another frozen wage bonus");
                break;
            }
            return checks - before;
        }

        // The actual caller's transaction is apply -> consume -> persist. The
        // transient interval is valid for service commands but never for disk.
        public static int AuditPaidUnconsumedWorkEnvelope(RunState paidUnconsumed)
        {
            int before = checks;
            Require(paidUnconsumed?.LifeProgress?.Settlement?.NextSlotIndex > 0,
                "The paid transient fixture has no activity receipt");
            Require(!Envelope(paidUnconsumed), "A paid additional wage was saved before consuming its token");
            return checks - before;
        }

        private static bool Envelope(RunState run)
        {
            var type = typeof(RunStateJsonSerializer).Assembly.GetType("UDT3.Runtime.BirthdaySaveEnvelope", true);
            var method = type.GetMethod("Validate", BindingFlags.Static | BindingFlags.NonPublic);
            return (bool)method.Invoke(null, new object[] { JsonUtility.ToJson(run), run });
        }

        private static void AuditPreviewAndFrozenResume()
        {
            var life = NewLife();
            Select(life, Learn, Work, Work, Rest);
            life.SetSlotRewardDecorators(DecorateGrowth, DecorateResources);
            string before = JsonUtility.ToJson(life.Player);
            Require(life.TryPreviewResourcePlan(out var first, out _), "First preview failed");
            Require(life.TryPreviewResourcePlan(out var second, out _), "Repeated preview failed");
            Require(before == JsonUtility.ToJson(life.Player) && life.Settlement == null && !life.Plan.IsConfirmed,
                "Preview committed player effects, a settlement or a plan");
            Require(first[1].BaseGoldDelta == 12 && first[1].BonusGoldDelta == 3 && first[1].GoldDelta == 15,
                "Bonus must use the rounded actual wage after decorated learning raised efficiency");
            Require(second[1].GoldDelta == first[1].GoldDelta && second[2].BonusGoldDelta == 0,
                "Repeated preview changed the one-slot reservation");
            Require(life.TryConfirmPlan(out _) && before == JsonUtility.ToJson(life.Player),
                "Confirmation changed player or failed");
            var learn = Apply(life, 0);
            Require(learn.StatChanges.Count == 2 && learn.StatChanges[0].AwardedXp == 8 &&
                learn.StatChanges[1].AwardedXp == 3 && learn.TotalAwardedXp == 11,
                "Each learning grant must floor its own additional quarter");
            var work = Apply(life, 1);
            Require(work.ResourceChange.GoldDelta == 15 && work.ResourceChange.BonusGoldDelta == 3,
                "Actual wage differs from preview");
            string once = JsonUtility.ToJson(life.Player);
            Require(!life.TryApplySlot(life.Plan, 1, out _, out _) && once == JsonUtility.ToJson(life.Player),
                "A duplicate command paid again");
            var saved = Clone(life.CaptureState());
            Require(saved.Settlement.ResourceInputs[1].WageBonusPercent == 25 &&
                saved.Settlement.ResourceInputs[2].WageBonusPercent == 0,
                "The exact slot resource bonus was not frozen");
            var player = Clone(life.Player);
            Require(HalfMonthXpProgression.TryRestore(Calendar, player, Known,
                id => new ActivityGrowthInput(id, (string)null, 0), StatXpOverflowPolicy.Discard,
                saved, Resources, id => new ActivityResourceInput(id, 0, 0, 0), out var restored, out string reason),
                "Frozen resume failed after current content changed: " + reason);
            Require(restored.Settlement.Receipts[1].ResourceChange.BonusGoldDelta == 3,
                "Resume lost the additional wage display");
            restored.SetSlotRewardDecorators((_, __) => throw new InvalidOperationException("Must use frozen XP"),
                (_, __) => throw new InvalidOperationException("Must use frozen resources"));
            var repeatedWork = Apply(restored, 2);
            Require(repeatedWork.ResourceChange.GoldDelta == 12 && repeatedWork.ResourceChange.BonusGoldDelta == 0,
                "Remaining work lost frozen wage or gained a second bonus");
            Apply(restored, 3);
            Require(restored.Settlement.IsComplete && player.Gold == 127,
                "Frozen continuation paid an incorrect total");
        }

        private static void AuditPurchaseRebaseAndResume()
        {
            var life = NewLife();
            Select(life, Learn, Work, Work, Rest);
            life.SetSlotRewardDecorators(DecorateGrowth, DecorateResources);
            Require(life.TryConfirmPlan(out _), "Purchase fixture confirmation failed");
            Apply(life, 0);
            var method = typeof(PlanXpSettlement).GetMethod("TryPurchaseUniqueItem", BindingFlags.Instance | BindingFlags.NonPublic);
            Require(method != null, "Expected existing inventory transaction");
            object[] args = { "ITEM_BIRTHDAY_PIPELINE_AUDIT", "NPC_MARKET", 3, null };
            Require((bool)method.Invoke(life.Settlement, args), "Synthetic boundary purchase failed: " + args[3]);
            Require(life.Player.Gold == 97 && life.Settlement.ResourceChanges[1].BonusGoldDelta == 3,
                "Purchase rebase changed bonus identity or omitted payment");
            var saved = Clone(life.CaptureState());
            var player = Clone(life.Player);
            Require(HalfMonthXpProgression.TryRestore(Calendar, player, Known, Growth, StatXpOverflowPolicy.Discard,
                saved, Resources, ResourceInput, out var restored, out string reason),
                "Purchase/bonus resume failed: " + reason);
            var receipt = Apply(restored, 1);
            Require(receipt.ResourceChange.BeforeGold == 97 && receipt.ResourceChange.AfterGold == 112 &&
                receipt.ResourceChange.BaseGoldDelta == 12 && receipt.ResourceChange.BonusGoldDelta == 3,
                "Rebased resource chain or additional wage display changed");
        }

        private static void AuditInvalidInputsAndAtomicFailure()
        {
            foreach (int percent in new[] { -25, 1, 24, 26, 50, int.MaxValue })
            {
                bool rejected = false;
                try { _ = new ActivityResourceInput(Work, 11, 0, 0, true, Stamina, percent); }
                catch (ArgumentException) { rejected = true; }
                Require(rejected, "Unsupported saved bonus percentage accepted: " + percent);
            }
            bool nonWageRejected = false;
            try { _ = new ActivityResourceInput(Rest, 0, 0, 0, false, null, 25); }
            catch (ArgumentException) { nonWageRejected = true; }
            Require(nonWageRejected, "Non-wage resource bonus accepted");
            var identity = NewLife(); Select(identity, Learn, Work, Work, Rest);
            identity.SetSlotRewardDecorators((_, input) => new ActivityGrowthInput("AUDIT_WRONG_ID", (string)null, 0), null);
            string before = JsonUtility.ToJson(identity.Player);
            Require(!identity.TryConfirmPlan(out var badIdentity) && badIdentity == PlanXpSettlementFailure.InvalidContent &&
                !identity.Plan.IsConfirmed && identity.Settlement == null && before == JsonUtility.ToJson(identity.Player),
                "An invalid decorator identity partially committed the plan");
            var overflow = NewLife(); Select(overflow, Work, Rest, Rest, Rest);
            overflow.SetSlotRewardDecorators(null, (slot, input) => slot == 0
                ? new ActivityResourceInput(Work, int.MaxValue - 100, 0, 0, true, Stamina, 25) : input);
            before = JsonUtility.ToJson(overflow.Player);
            Require(!overflow.TryConfirmPlan(out var overflowFailure) && overflowFailure == PlanXpSettlementFailure.ArithmeticOverflow &&
                !overflow.Plan.IsConfirmed && overflow.Settlement == null && before == JsonUtility.ToJson(overflow.Player),
                "Additional wage overflow partially committed resources");
        }

        private static HalfMonthXpProgression NewLife()
        {
            var player = PlayerState.CreateDebugInitialState();
            JsonUtility.FromJsonOverwrite("{\"gold\":100,\"fatigue\":0,\"energyBudgetCurrent\":100}", player);
            return new HalfMonthXpProgression(Calendar, player, Known, Growth, StatXpOverflowPolicy.Discard, Resources, ResourceInput);
        }
        private static bool Known(string id) => id == Learn || id == Work || id == Rest;
        private static ActivityGrowthInput Growth(string id) => id == Learn
            ? new ActivityGrowthInput(id, new[] { new ActivityStatXpGrant(Stamina, 7), new ActivityStatXpGrant(Agility, 3) })
            : new ActivityGrowthInput(id, (string)null, 0);
        private static ActivityResourceInput ResourceInput(string id) => id == Work
            ? new ActivityResourceInput(id, 11, 0, 0, true, Stamina)
            : new ActivityResourceInput(id, 0, 0, 0);
        private static ActivityGrowthInput DecorateGrowth(int slot, ActivityGrowthInput input)
        {
            if (slot != 0) return input;
            var grants = new ActivityStatXpGrant[input.XpGrants.Count];
            for (int i = 0; i < grants.Length; i++)
            { var grant = input.XpGrants[i]; grants[i] = new ActivityStatXpGrant(grant.StatId, checked(grant.Xp + grant.Xp / 4)); }
            return new ActivityGrowthInput(input.ActivityId, grants);
        }
        private static ActivityResourceInput DecorateResources(int slot, ActivityResourceInput input) => slot == 1
            ? new ActivityResourceInput(input.ActivityId, input.GoldDeltaBase, input.EnergyCost, input.FatigueDelta,
                input.IsWage, input.EfficiencyStatId, 25) : input;
        private static void Select(HalfMonthXpProgression life, params string[] ids)
        { for (int i = 0; i < ids.Length; i++) Require(life.Plan.TrySetSlot(i, ids[i], out _), "Fixture selection failed"); }
        private static PlanXpReceipt Apply(HalfMonthXpProgression life, int slot)
        { Require(life.TryApplySlot(life.Plan, slot, out var receipt, out var failure), "Apply failed: " + failure); return receipt; }
        private static T Clone<T>(T value) => JsonUtility.FromJson<T>(JsonUtility.ToJson(value));
        private static void Require(bool condition, string text)
        { checks++; if (!condition) throw new InvalidOperationException("Birthday reward pipeline: " + text); }
    }
}
#endif
