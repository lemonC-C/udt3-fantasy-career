#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;

namespace UDT3.EditorTools
{
    /// <summary>Final activity purchases and the existing life/Core resource boundary.</summary>
    public static class VisitPurchaseBoundaryAudit
    {
        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated();
            string root = Path.Combine(Application.temporaryCachePath, "UDT3_PurchaseBoundaryAudit", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
            RunState state = VisitPurchaseAudit.NewFixture(100,
                new[] { "ACT_REST_HOME", "ACT_REST_HOME", "ACT_REST_HOME", "ACT_VISIT_MERCHANT" }, false);
            Check(TryRestore(state, false, out var life), "Final purchase fixture restore failed.");
            for (int slot = 0; slot < 4; slot++)
            {
                Check(life.TryApplySlot(life.Plan, slot, out _, out _), "Final visit activity failed.");
                state.SetLifeProgress(life.CaptureState(), 0, false);
                if (slot < 3)
                    Check(!LifeResourceCheckpoint.AllowsCoreResourceChanges(state, state.LifeProgress, true),
                        "An incomplete plan accepted Core resource changes.");
            }
            Check(VisitPurchaseService.TryPurchase(VisitPurchaseAudit.Definition, state, life.Calendar,
                VisitPurchaseAudit.Cards, life.Settlement, "ACT_VISIT_MERCHANT", 3, VisitPurchaseAudit.Knowledge, out _),
                "Book purchase at fourth visit failed.");
            state.SetLifeProgress(life.CaptureState(), 0, false);
            Check(state.PlayerState.Gold == 68 && state.LifeProgress.Settlement.Purchases.Count == 1 &&
                !LifeResourceCheckpoint.AllowsCoreResourceChanges(state, state.LifeProgress),
                "Final receipt count alone granted a Core handoff.");
            state = RoundTrip(state, Path.Combine(root, "fourth-purchase.json"));
            Check(TryRestore(state, false, out life), "Normal fourth purchase could not resume.");
            string unchanged = JsonUtility.ToJson(state.PlayerState);
            Check(!VisitPurchaseService.TryPurchase(VisitPurchaseAudit.Definition, state, life.Calendar,
                VisitPurchaseAudit.Cards, life.Settlement, "ACT_VISIT_MERCHANT", 3, VisitPurchaseAudit.Knowledge, out _) &&
                unchanged == JsonUtility.ToJson(state.PlayerState), "Resumed fourth visit charged a duplicate purchase.");

            RunState bad = JsonUtility.FromJson<RunState>(JsonUtility.ToJson(state));
            JsonUtility.FromJsonOverwrite("{\"gold\":69}", bad.PlayerState);
            Check(!TryRestore(bad, false, out _), "Final purchase accepted a mismatched current balance.");

            // Advance a detached copy; keep the actual final plan for a real existing C01 regression.
            RunState next = JsonUtility.FromJson<RunState>(JsonUtility.ToJson(state));
            Check(TryRestore(next, false, out var nextLife) && nextLife.TryStartNextPlan(nextLife.Plan, out _),
                "Fourth purchase blocked the next calendar plan.");
            next.SetLifeProgress(nextLife.CaptureState(), nextLife.HalfMonthOffset, false);
            next = RoundTrip(next, Path.Combine(root, "next-calendar.json"));
            Check(TryRestore(next, false, out _) && next.PlayerState.Gold == 68 &&
                next.PlayerState.OwnsItem(VisitPurchaseAudit.Knowledge), "Calendar advance lost fourth-visit payment.");

            AuditCoreHandoff(state, life, root);
            Debug.Log("[UDT3] VISIT PURCHASE BOUNDARY AUDIT PASS | FinalVisitPurchase:PASS | Duplicate:REJECTED" +
                " | FinalBalanceMismatch:REJECTED | CalendarResume:PASS | ActiveCore:PASS | ReturnedCore:PASS" +
                " | OldCompletionDate:REJECTED | SaveFields:UNCHANGED");
        }

        private static void AuditCoreHandoff(RunState state, HalfMonthXpProgression life, string root)
        {
            var definition = AssetDatabase.LoadAssetAtPath<CoreEventDefinition>("Assets/_UDT3/Data/CoreEvents/C01_Test.asset");
            var owner = new GameObject("Purchase boundary existing C01 audit") { hideFlags = HideFlags.HideAndDontSave };
            owner.SetActive(false);
            try
            {
                var runner = owner.AddComponent<CoreEventRunner>();
                var visit = new LifeCoreVisit(life, definition, runner, state, (current, reason) =>
                {
                    current.SetLifeProgress(life.CaptureState(), life.HalfMonthOffset, true);
                    return LifeResourceCheckpoint.AllowsCoreResourceChanges(current, current.LifeProgress) &&
                        TryRestore(current, true, out _);
                });
                Check(visit.TryEnter(life.Plan, out _), "Purchased plan failed existing C01 entry.");
                state.SetLifeProgress(life.CaptureState(), life.HalfMonthOffset, true);
                // Technical fixture for a later authorized Core resource effect; no production reward is authored.
                JsonUtility.FromJsonOverwrite("{\"gold\":" + (state.PlayerState.Gold + 7) + "}", state.PlayerState);
                Check(!TryRestore(state, false, out _), "Bare progression restore bypassed purchased-plan balance check.");
                RunState active = RoundTrip(state, Path.Combine(root, "active-core.json"));
                Check(LifeResourceCheckpoint.AllowsCoreResourceChanges(active, active.LifeProgress) &&
                    TryRestore(active, true, out _) && CoreEventResumeValidator.TryValidate(definition, active, out _, out _),
                    "Actual Core handoff failed resource/context restore.");
                for (int step = 0; step < 32; step++)
                {
                    CoreNode node = definition.FindNode(state.CurrentNodeId.Value);
                    Check(node != null, "Existing C01 node is missing.");
                    if (node.NodeType.Value == CoreNodeTypeIds.Complete) break;
                    if (node.NodeType.Value == CoreNodeTypeIds.ResponsibilityChoice)
                        Check(runner.SelectResponsibilityBranch("C"), "Existing C01 regression branch failed.");
                    else if (node.NodeType.Value == CoreNodeTypeIds.StyleChoice)
                        Check(runner.SelectStyleOption(true), "Existing C01 regression style failed.");
                    else if (CoreNodeTypeIds.RequiresStatResolution(node.NodeType.Value))
                        Check(runner.ContinueCurrentStatGate(), "Existing C01 regression gate failed.");
                    else Check(runner.AdvanceToNextNode(), "Existing C01 regression advance failed.");
                }
                Check(visit.TryReturn(out _), "Existing C01 did not complete and return with purchased plan.");
                state.SetLifeProgress(life.CaptureState(), life.HalfMonthOffset, false);
                RunState returned = RoundTrip(state, Path.Combine(root, "returned-core.json"));
                Check(LifeResourceCheckpoint.AllowsCoreResourceChanges(returned, returned.LifeProgress) &&
                    TryRestore(returned, true, out _) && CoreEventResumeValidator.TryValidate(definition, returned, out _, out _),
                    "Returned Core reward was rejected by purchase validation.");
                string later = JsonUtility.ToJson(returned).Replace("\"completedAtHalfMonthIndex\":0", "\"completedAtHalfMonthIndex\":1");
                RunState wrongDate = JsonUtility.FromJson<RunState>(later);
                JsonUtility.FromJsonOverwrite("{\"gold\":69}", wrongDate.PlayerState);
                Check(!LifeResourceCheckpoint.AllowsCoreResourceChanges(wrongDate, wrongDate.LifeProgress) &&
                    !TryRestore(wrongDate, false, out _), "An unrelated Core completion waived final purchase validation.");
            }
            finally { UnityEngine.Object.DestroyImmediate(owner); }
        }

        private static bool TryRestore(RunState state, bool useCoreContext, out HalfMonthXpProgression life)
        {
            var cards = VisitPurchaseAudit.Cards;
            var resources = AssetDatabase.LoadAssetAtPath<LifeResourceDefinition>("Assets/_UDT3/Data/System/LifeResources_Prototype.asset");
            return HalfMonthXpProgression.TryRestore(VisitPurchaseAudit.Calendar, state.PlayerState, cards.IsKnownActivity,
                id => { var card = cards.FindCard(id); return new ActivityGrowthInput(id, card.PrimaryStatId.Value, card.PrimaryXp); },
                StatXpOverflowPolicy.RequireDecision, state.LifeProgress, resources.CreatePolicy(), id => resources.Resolve(cards, id),
                out life, out _, useCoreContext && LifeResourceCheckpoint.AllowsCoreResourceChanges(state, state.LifeProgress));
        }

        private static RunState RoundTrip(RunState state, string path)
        {
            string before = JsonUtility.ToJson(state);
            Check(RunStateFileStore.TrySave(state, path, out _), "Boundary checkpoint write failed.");
            Check(RunStateFileStore.TryLoad(path, out var restored, out _), "Boundary checkpoint load failed.");
            Check(before == JsonUtility.ToJson(restored), "Boundary checkpoint changed saved facts.");
            return restored;
        }

        private static void Check(bool okay, string reason) => RoutineDialogueAudit.Check(okay, reason);
    }
}
#endif
