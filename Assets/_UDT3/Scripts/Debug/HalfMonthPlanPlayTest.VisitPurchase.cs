using System;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.UI;

namespace UDT3.DebugTools
{
    public sealed partial class HalfMonthPlanPlayTest
    {
        // Content caches must be rebuilt from Resources after a Play/domain reload. Unity's
        // inline serialization can otherwise replace a null serializable cache with an empty object.
        [NonSerialized] private VisitPurchaseDefinition visitPurchaseDefinition;
        [NonSerialized] private VisitPurchaseSeller visitPurchaseSeller;
        private bool visitPurchaseOpen, visitPurchaseReviewed, visitPurchaseOpening;
        private string visitPurchaseNotice;
        public bool IsVisitPurchaseOpen => visitPurchaseOpen;

        private void ResetVisitPurchasePresentation()
        {
            visitPurchaseOpen = false; visitPurchaseReviewed = false; visitPurchaseOpening = false;
            visitPurchaseSeller = null; visitPurchaseNotice = null;
        }

        // Called at the visit's exit boundary. It never marks the visit/dialogue completed itself.
        private bool TryOpenVisitPurchaseMenu()
        {
            if (visitPurchaseReviewed || visitPurchaseOpen || visitPurchaseOpening || IsSaveBlocked || !IsVisitPresentation ||
                IsCoreInputLocked() || HasPendingVisitPrelude)
                return visitPurchaseOpen || visitPurchaseOpening;
            if (visitPurchaseDefinition == null)
            {
                var asset = Resources.Load<TextAsset>("VisitPurchases/Books");
                if (asset == null) throw new InvalidOperationException("Visit purchase content missing.");
                visitPurchaseDefinition = VisitPurchaseDefinition.FromJson(asset.text);
                Debug.Log("[UDT3] Visit Purchase Content Loaded | Sellers:" + visitPurchaseDefinition.Sellers.Count +
                    " | Items:" + visitPurchaseDefinition.Items.Count, this);
            }
            if (!VisitPurchaseService.TryGetSeller(visitPurchaseDefinition, lifeRunState, calendar, catalog,
                settlement, ResultActivityId(resultActivitySlot), resultActivitySlot, out visitPurchaseSeller, out string sellerReason))
            {
                string npc = catalog.FindCard(ResultActivityId(resultActivitySlot))?.OwnerNpcId.Value;
                if (visitPurchaseDefinition.FindSeller(npc) != null)
                    Debug.Log("[UDT3] Visit Purchase Unavailable | NPC:" + npc + " | Reason:" + sellerReason, this);
                return false;
            }
            bool any = false;
            foreach (var item in visitPurchaseDefinition.Items) if (!player.OwnsItem(item.ItemId)) any = true;
            if (!any) return false;
            visitPurchaseOpening = true; dialoguePointerSnapshot = null;
            StartMenuTransition(() => { visitPurchaseOpen = true; visitPurchaseOpening = false; });
            return true;
        }

        public bool PurchaseVisitItem(string itemId)
        {
            if (!visitPurchaseOpen || IsSaveBlocked || IsCoreInputLocked() || IsScreenTransitioning) return false;
            if (!VisitPurchaseService.TryPurchase(visitPurchaseDefinition, lifeRunState, calendar, catalog,
                settlement, ResultActivityId(resultActivitySlot), resultActivitySlot, itemId, out string reason))
            { visitPurchaseNotice = PurchaseFailureText(reason); return false; }
            visitPurchaseNotice = visitPurchaseSeller.SuccessText + "\n이제 해당 개인수련이 활성화된다.";
            return SaveLifeProgress("VISIT_ITEM_PURCHASED");
        }

        public bool CloseVisitPurchaseMenu()
        {
            if (!visitPurchaseOpen || IsSaveBlocked || IsCoreInputLocked() || IsScreenTransitioning) return false;
            StartCoroutine(ClosePurchasePresentation());
            return true;
        }
        private System.Collections.IEnumerator ClosePurchasePresentation()
        {
            localPresentationBusy = true;
            yield return FadeMenu(1, 0, TransitionSeconds(TransitionSettings.menuFade));
            visitPurchaseReviewed = true; visitPurchaseOpen = false; dialoguePointerSnapshot = null;
            localPresentationBusy = false; menuPresentationAlpha = 1;
            if (routineDialogue != null && routineDialogue.IsComplete) QueueRoutineDialogueExit(routineDialogue);
            else FinishVisitPresentation();
        }

        private static string PurchaseFailureText(string reason)
        {
            switch (reason)
            {
                case "ITEM_ALREADY_OWNED": return "이미 가지고 있는 책입니다.";
                case "INSUFFICIENT_GOLD": return "소지 금액이 부족합니다.";
                case "REMAINING_PLAN_GOLD_REQUIRED": return "남은 일정에 필요한 금액을 남겨 두어야 합니다.";
                case "SELLER_STAGE_REQUIRED": return "낯익은 사이가 되면 구입할 수 있습니다.";
                default: return "지금은 구입할 수 없습니다.";
            }
        }

        private void DrawVisitPurchasePanel()
        {
            float width = Mathf.Min(640, viewWidth - 64);
            Rect panel = new Rect((viewWidth - width) * .5f, (viewHeight - 332) * .5f, width, 332);
            Box(panel, card);
            Label(new Rect(panel.x + 20, panel.y + 16, width - 40, 30), "책 구입", section);
            Label(new Rect(panel.x + 20, panel.y + 51, width - 40, 48), visitPurchaseSeller.Introduction, body);
            Label(new Rect(panel.x + 20, panel.y + 99, width - 40, 24), "소지 금액  " + player.Gold + " G", small);
            var purchaseChoice = new GUIStyle(button);
            SetButtonColors(purchaseChoice, button.hover.background, button.normal.background, GameGuiTheme.Ink);
            for (int i = 0; i < visitPurchaseDefinition.Items.Count; i++)
            {
                var item = visitPurchaseDefinition.Items[i];
                bool owned = player.OwnsItem(item.ItemId);
                bool eligible = VisitPurchaseService.CanPurchase(visitPurchaseDefinition, lifeRunState, calendar, catalog,
                    settlement, ResultActivityId(resultActivitySlot), resultActivitySlot, item.ItemId, out string reason);
                bool before = GUI.enabled; GUI.enabled = before && !IsSaveBlocked && eligible;
                string label = item.Title + (owned ? " · 보유 중" : " · " + visitPurchaseSeller.Price + " G");
                if (Button(new Rect(panel.x + 20, panel.y + 130 + i * 48, width - 40, 40), label, purchaseChoice)) PurchaseVisitItem(item.ItemId);
                GUI.enabled = before;
                if (!owned && !eligible && string.IsNullOrEmpty(visitPurchaseNotice)) visitPurchaseNotice = PurchaseFailureText(reason);
            }
            Label(new Rect(panel.x + 20, panel.y + 227, width - 40, 52), visitPurchaseNotice ?? "", small);
            bool enabledBefore = GUI.enabled; GUI.enabled = enabledBefore && !IsSaveBlocked;
            if (Button(new Rect(panel.x + 20, panel.yMax - 47, width - 40, 32), "대화 마치기", quietButton)) CloseVisitPurchaseMenu();
            GUI.enabled = enabledBefore;
            if (Event.current.type == EventType.Repaint) PresentedActivityResultText = visitPurchaseNotice ?? visitPurchaseSeller.Introduction;
        }
    }
}
