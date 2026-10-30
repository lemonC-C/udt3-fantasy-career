using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;
using UDT3.UI;

namespace UDT3.DebugTools
{
    public sealed partial class HalfMonthPlanPlayTest
    {
        private int trustQuestListPage;

        private string TrustCompletionSummary(TrustQuestDefinition quest)
        {
            if (quest == null) return "의뢰를 확인할 수 없습니다.";
            return "인계 완료 · 신뢰 ★" + quest.Stage +
                (string.IsNullOrEmpty(quest.LessonDescription) ? "" : "\n" + quest.NpcName + "의 기본수업을 새 계획에 넣을 수 있습니다.");
        }

        private string ExplorationRegionForSlot(int slot)
            => lifeRunState?.TrustQuests.GetExplorationRegion(HalfMonthOffset, slot) ?? "W1";

        private string ExplorationRegionName(string regionId)
        {
            switch(regionId)
            {
                case "E1": case "E2": return "동쪽";
                case "W1": return "서쪽";
                case "S1": return "남쪽";
                case "N1": return "북쪽";
                case "S2": return "서쪽 광야";
                default: return ExplorationSlotSession.TryGetRegion(regionId,out var region)?region.Name:"탐방 지역";
            }
        }

        private string PlanActivityName(int slot)
        {
            string id = plan?.GetSlot(slot);
            return id == ExplorationXpOutcomeState.ActivityId
                ? ExplorationRegionName(ExplorationRegionForSlot(slot)) + " 탐방"
                : string.IsNullOrEmpty(id) ? "빈칸" : ActivityName(id);
        }

        private bool HasUnreadTrustQuest
        {
            get {
                if (lifeRunState?.TrustQuests.Arrivals == null) return false;
                foreach (var arrival in lifeRunState.TrustQuests.Arrivals) if (!arrival.Read) return true;
                return false;
            }
        }

        private string TrustMaterialLabel(MaterialBalance material)
        {
            var item = ExplorationMaterialDrops.Find(material.ResourceId);
            if (item != null) return item.Name + " · " + material.Quantity + item.Unit;
            foreach (var quest in TrustQuestDefinitions.All)
                if (quest.ResourceId == material.ResourceId)
                    return quest.ResourceName + " · " + material.Quantity + quest.Unit;
            return material.ResourceId + " · " + material.Quantity;
        }

        private void DrawMultiTrustQuestScreen()
        {
            Rect area = PageBody("의뢰");
            if (questDetailOpen && ActiveTrustQuest != null &&
                lifeRunState?.TrustQuests.FindArrival(selectedTrustQuestId) != null)
                DrawTrustQuestDetail(area, ActiveTrustQuest);
            else DrawTrustQuestList(area);
            if (BottomButton(default, questDetailOpen ? "의뢰 목록" : "돌아가기", button))
                QueueView(() => {
                    if (questDetailOpen) { questDetailOpen = false; choosingQuestSlot = false; }
                    else CloseTrustQuestMenu();
                });
        }

        private void DrawTrustQuestList(Rect area)
        {
            var state = lifeRunState?.TrustQuests;
            var quests = new List<TrustQuestDefinition>();
            foreach (var quest in TrustQuestDefinitions.All)
                if (state?.FindArrival(quest.QuestId) != null) quests.Add(quest);
            const int pageSize = 5;
            int pageCount = Math.Max(1, (quests.Count + pageSize - 1) / pageSize);
            trustQuestListPage = Mathf.Clamp(trustQuestListPage, 0, pageCount - 1);
            Rect panel = TrustContentFrame(area, quests.Count == 0 ? 200 : 394);
            // Native buttons own their labels. Keep the outer background at the
            // root so an empty row button cannot cover text parented behind it.
            Box(panel, card);
            {
                Rect inside = Inset(panel, 18);
                if (quests.Count == 0)
                    Label(inside, "아직 도착한 의뢰가 없습니다.\n마을 사람과 교류하다 보면 부탁이 도착합니다.", centeredBody);
                int start = trustQuestListPage * pageSize;
                for (int i = start; i < Math.Min(start + pageSize, quests.Count); i++)
                {
                    var quest = quests[i];
                    var arrival = state.FindArrival(quest.QuestId);
                    var complete = state.FindCompletion(quest.QuestId);
                    Rect row = new Rect(inside.x, inside.y + (i - start) * 62, inside.width, 54);
                    if (Button(row, "", complete == null ? button : quietButton))
                    { string id = quest.QuestId; QueueView(() => SelectTrustQuest(id)); }
                    Label(new Rect(row.x + 16, row.y + 5, row.width - 42, 24), quest.Title + " · " + quest.NpcName,
                        new GUIStyle(section) { fontSize = 16 });
                    string status = complete != null ? "완료 · 신뢰 ★" + quest.Stage
                        : quest.RegionName + " · " + quest.ResourceName + " " + state.GetQuantity(quest.ResourceId) + "/" + quest.Quantity + quest.Unit +
                          (arrival.Tracked ? " · 추적 중" : "");
                    Label(new Rect(row.x + 16, row.y + 28, row.width - 32, 21), status,
                        new GUIStyle(small) { wordWrap = false });
                    if (!arrival.Read)
                    {
                        EnsureActivityNoticeTextures();
                        SceneUiDrawing.DrawTexture(new Rect(row.xMax - 17, row.y + 7, 9, 9), activityNoticeCircle,
                            ScaleMode.StretchToFill, "TrustQuestUnread");
                    }
                }
                if (pageCount > 1)
                {
                    float y = panel.yMax - 44;
                    bool old = GUI.enabled;
                    GUI.enabled = old && trustQuestListPage > 0;
                    if (Button(new Rect(inside.x, y, 90, 28), "이전", button)) Queue(() => trustQuestListPage--);
                    GUI.enabled = old && trustQuestListPage + 1 < pageCount;
                    if (Button(new Rect(inside.xMax - 90, y, 90, 28), "다음", button)) Queue(() => trustQuestListPage++);
                    GUI.enabled = old;
                    Label(new Rect(inside.center.x - 60, y, 120, 28), (trustQuestListPage + 1) + " / " + pageCount, centeredSmall);
                }
            }
        }

        private void DrawTrustQuestDetail(Rect area, TrustQuestDefinition quest)
        {
            var state = lifeRunState.TrustQuests;
            bool completed = state.FindCompletion(quest.QuestId) != null;
            Rect panel = TrustContentFrame(area, completed ? 214 : choosingQuestSlot && CanEdit() ? 450 : 350);
            // Only the inset supplies card needs a visual parent. Nesting its
            // parent scope would subtract a relative position twice.
            Box(panel, card);
            {
                Rect inside = Inset(panel, 22);
                Label(new Rect(inside.x, inside.y, inside.width, 28), quest.Title + " · " + quest.NpcName,
                    new GUIStyle(section) { fontSize = 18 });
                if (completed)
                {
                    Label(new Rect(inside.x, inside.y + 46, inside.width, 106), TrustCompletionSummary(quest),
                        new GUIStyle(body) { wordWrap = true });
                    return;
                }
                int quantity = state.GetQuantity(quest.ResourceId);
                Label(new Rect(inside.x, inside.y + 36, inside.width, 48),
                    quest.RegionName + "에서 " + quest.ResourceName + " " + quest.Quantity + quest.Unit + " 확보 후 인계"+
                    (ExplorationSlotSession.TryGetRegion(quest.RegionId,out var region) ?
                        "\n난이도 "+region.Difficulty+" · 목표 지역 위협 "+region.Threat+" · "+(PreparedQuestCollection.IsPrepared(quest.QuestId)?"지정 지점에서 확인 후 1개씩 인수":"발견1회당1"+quest.Unit) : ""),
                    new GUIStyle(body) { wordWrap = true });
                Rect supplies = new Rect(inside.x, inside.y + 96, inside.width, 60);
                using (TrustPanel(supplies, glassCard, nameof(DrawTrustQuestDetail)))
                {
                    Label(new Rect(supplies.x + 14, supplies.y + 6, supplies.width - 28, 24),
                        quest.ResourceName + " " + quantity + " / " + quest.Quantity + quest.Unit +
                        (quantity < quest.Quantity ? " · 부족 " + (quest.Quantity-quantity) + quest.Unit : " · 준비 완료"), section);
                    Label(new Rect(supplies.x + 14, supplies.y + 32, supplies.width - 28, 22),
                        "인계는 활동칸을 쓰지 않습니다. 물품은 차감되며 의뢰 완료 친밀도만 적용됩니다.", small);
                }
                float y = inside.y + 168;
                string questId = quest.QuestId;
                bool canHandOver = CanOpenTrustHandoverFromMenu(questId, out string handoverHint);
                bool enabledBefore = GUI.enabled;
                GUI.enabled = enabledBefore && canHandOver;
                if (Button(new Rect(inside.x, y, 238, 38), "인계하기", canHandOver ? primaryButton : button))
                    QueueView(() => OpenTrustHandoverFromMenu(questId));
                GUI.enabled = enabledBefore;
                if (Button(new Rect(inside.x + 250, y, 142, 38), state.IsTracked(questId) ? "추적 해제" : "추적하기", button))
                    Queue(() => {
                        if (!TrustQuestService.TrySetTracked(lifeRunState, questId, !state.IsTracked(questId), out string reason)) feedback = reason;
                        else SaveLifeProgress("QUEST_TRACKING_CHANGED");
                    });
                if (!canHandOver && !string.IsNullOrEmpty(quest.DialogueResourcePath) && CanOpenTrustRequestDialogue())
                    if (Button(new Rect(inside.x + 250, y + 70, 238, 38), "부탁 내용 듣기", button))
                        QueueView(() => OpenTrustHandover(questId));
                int trackedCount=0;
                foreach(var arrival in state.Arrivals)if(state.IsTracked(arrival.QuestId))trackedCount++;
                string trackingHint="추적 "+trackedCount+" / 3";
                if(trackedCount>=3&&!state.IsTracked(questId))trackingHint+="\n다른 의뢰의 추적을 해제하세요.";
                Label(new Rect(inside.x+404,y,inside.width-404,38),trackingHint,new GUIStyle(small){wordWrap=true});
                Label(new Rect(inside.x, y + 40, inside.width, 22), handoverHint, small);
                y += 70;
                if (CanEdit())
                {
                    if (Button(new Rect(inside.x, y, 238, 38), "탐방 계획에 넣기", button)){if(DemoExperiencePolicy.Enabled&&!DemoExperiencePolicy.ExplorationAvailable)Queue(()=>ShowExplorationComingSoon());else QueueView(() => choosingQuestSlot = !choosingQuestSlot);}
                    if (choosingQuestSlot)
                    {
                        Label(new Rect(inside.x, y + 46, inside.width, 28), "탐방을 넣을 칸을 고르세요. 기존 활동이 있으면 그 칸을 교체합니다.", small);
                        for (int slot = 0; slot < plan.SlotCount; slot++)
                        {
                            int chosen = slot;
                            float width = (inside.width - 30) / 4;
                            float shake=selectedSlot==slot?GetActivityRejectionOffset(ExplorationXpOutcomeState.ActivityId):0;
                            if (Button(new Rect(inside.x + slot * (width + 10)+shake, y + 80, width, 50),
                                (slot + 1) + "번 · " + PlanActivityName(slot), new GUIStyle(button) { wordWrap = true }))
                                QueueQuestExplorationSlot(questId, chosen);
                        }
                    }
                }
                else if (settlement != null && settlement.NextSlotIndex == 0)
                {
                    if (Button(new Rect(inside.x, y, 238, 38), "실행 전 계획을 편집하기", button))
                        QueueView(() => { BeginEdit(); OpenTrustQuestMenu(); SelectTrustQuest(questId); });
                }
                else Label(new Rect(inside.x, y, inside.width, 60), "탐방 편성은 계획을 마친 뒤 가능합니다.\n준비한 물품은 이 메뉴에서 활동칸 소모 없이 인계할 수 있습니다.", small);
            }
        }
    }
}
