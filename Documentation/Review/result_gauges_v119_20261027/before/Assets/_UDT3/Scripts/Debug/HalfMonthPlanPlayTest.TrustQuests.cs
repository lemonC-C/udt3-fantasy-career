using System;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;
using UDT3.UI;

namespace UDT3.DebugTools
{
    public sealed partial class HalfMonthPlanPlayTest
    {
        private PlanScreen questReturnScreen = PlanScreen.Home;
        private bool choosingQuestSlot, settlingExploration, explorationPaused, visitPausedForAffinity;
        private Action afterTrustNotices;
        private double deferredQuestGuideOpenedAt=-1;
        private double nextExplorationTick, pickupNoticeUntil;
        private string affinityToastReceiptId;
        private double affinityToastRevealStarted = -1, affinityToastPresentedAt = -1;
        private bool affinityToastDismissQueued;
        private string pickupNotice, handoverSessionId, handoverNode = "before_handoff";
        private int handoverLine, handoverInventoryRevision;
        private bool handoverPresented;
        private TrustQuestDialogueDefinition trustDialogue;
        private string selectedTrustQuestId = TrustQuestState.GaiusQuestId;
        private bool questDetailOpen;
        private bool assigningQuestExploration;
        private TrustQuestDefinition ActiveTrustQuest => TrustQuestDefinitions.Find(selectedTrustQuestId);
        private TrustQuestCompletionReceipt ActiveTrustCompletion => lifeRunState?.TrustQuests.FindCompletion(selectedTrustQuestId);
        public string SelectedTrustQuestId => selectedTrustQuestId;
        public bool IsTrustQuestDetailOpen => currentScreen == PlanScreen.Quests && questDetailOpen;
        private enum HandoverPresentationPhase { Dialogue, AwaitAffinity, CompletionSummary, LessonIntro }
        private HandoverPresentationPhase handoverPhase;
        private bool handoverChoicesOpen, handoverCompletionSummaryPresented;
        private double handoverEntryStart, handoverChoicesOpenedAt;
        private DialogueSceneFrame TrustHandoverFrame => DialogueScenePresentation.Entry(
            Time.realtimeSinceStartupAsDouble - handoverEntryStart, TransitionSettings.dialogue);
        private bool HasTrustDialogueContent => IsTrustHandoverOpen &&
            handoverPhase != HandoverPresentationPhase.CompletionSummary;
        private bool IsTrustDialogueLineActive => HasTrustDialogueContent &&
            handoverPhase != HandoverPresentationPhase.AwaitAffinity && !handoverChoicesOpen;
        private bool IsTrustDialogueInteractionReady => IsTrustHandoverOpen && TrustHandoverFrame.CanInteract &&
            !IsCoreInputLocked() && !IsScreenTransitioning && FindAnyObjectByType<LifeMenuView>()?.IsOpen != true;
        private TrustQuestDialogueLine CurrentTrustDialogueLine
        {
            get
            {
                EnsureTrustDialogue();
                var lines = trustDialogue.FindNode(handoverNode).Lines;
                return lines[Mathf.Clamp(handoverLine, 0, lines.Count - 1)];
            }
        }
        public bool IsExplorationUnsettled => lifeRunState?.ExplorationProgress != null &&
            lifeRunState.ExplorationProgress.HasPayload &&
            (!lifeRunState.ExplorationProgress.IsSettled || lifeRunState.ExplorationProgress.IsRecoveryPending);
        public bool IsTrustHandoverOpen => currentScreen == PlanScreen.TrustHandover;
        private bool TrustNoticeBoundary => !IsCoreInputLocked() && !IsExplorationUnsettled &&
            currentScreen != PlanScreen.Quests &&
            (!IsTrustHandoverOpen || handoverPhase == HandoverPresentationPhase.AwaitAffinity) &&
            !IsVisitPresentation && (!IsActivityDayPresentation || !IsGrowthAnimationPlaying) && !IsChiefOnboardingPending &&
            !IsChiefDialogueScene && !chiefExitPending && !IsMemoryGuidePending && !IsLocalPresentationBusy;
        public bool IsDeferredTrustQuestGuidePending {
            get {if(lifeRunState?.TrustQuests.Arrivals==null)return false;foreach(var arrival in lifeRunState.TrustQuests.Arrivals)if(!arrival.ArrivalAcknowledged&&arrival.HalfMonthOffset<HalfMonthOffset&&lifeRunState.TrustQuests.IsAvailable(arrival.QuestId))return true;return false;}
        }
        private bool CanPresentDeferredTrustQuestGuide => IsDeferredTrustQuestGuidePending && (currentScreen==PlanScreen.Calendar||currentScreen==PlanScreen.ActivityKinds) && !IsChiefScheduleGuideBlocking && !IsDemoModalOpen;
        private bool ShouldPresentTrustNotice => (TrustNoticeBoundary || CanPresentCombatRecoveryAffinity || CanPresentExplorationRecoveryAffinity) &&
            (lifeRunState?.TrustQuests.NextPendingAffinityGain != null ||
             (!IsExplorationRecoveryPending && !IsTrustHandoverOpen && CanPresentDeferredTrustQuestGuide));

        private void RestoreTrustQuestPresentation()
        {
            if (IsExplorationUnsettled) { currentScreen = PlanScreen.Exploration; explorationPaused = false; }
            else if (lifeRunState?.TrustQuests.NextPendingCompletion != null)
            {
                selectedTrustQuestId = lifeRunState.TrustQuests.NextPendingCompletion.QuestId;
                trustDialogue = null;
                handoverSessionId = Guid.NewGuid().ToString("N");
                handoverCompletionSummaryPresented = false;
                handoverEntryStart = Time.realtimeSinceStartupAsDouble;
                currentScreen = PlanScreen.TrustHandover;
                SetTrustHandoverNode("completed");
            }
        }

        public bool OpenTrustQuestMenu()
        {
            if (IsCoreInputLocked() || IsExplorationUnsettled || IsTrustHandoverOpen || IsChiefScheduleGuideBlocking ||
                IsChiefOnboardingPending || IsMemoryGuidePending || (HasPendingRoutineDialogue && !visitPausedForAffinity)) return false;
            if (currentScreen != PlanScreen.Quests) questReturnScreen = currentScreen;
            choosingQuestSlot = false;
            questDetailOpen = false;
            activityPopupOpen = false;
            currentScreen = PlanScreen.Quests;
            return SaveLifeProgress("TRUST_QUEST_MENU_OPENED");
        }

        public bool SelectTrustQuest(string questId)
        {
            if (currentScreen != PlanScreen.Quests || IsCoreInputLocked() ||
                TrustQuestDefinitions.Find(questId) == null || lifeRunState?.TrustQuests.FindArrival(questId) == null) return false;
            if (!TrustQuestService.TryMarkRead(lifeRunState, questId, out _) ||
                !TrustQuestService.TryAcknowledgeArrival(lifeRunState, questId, out _)) return false;
            selectedTrustQuestId = questId;
            questDetailOpen = true;
            choosingQuestSlot = false;
            trustDialogue = null;
            return SaveLifeProgress("TRUST_QUEST_DETAIL_OPENED");
        }

        private bool OpenTrustQuestFromNotice(string questId)
            => OpenTrustQuestMenu() && SelectTrustQuest(questId);

        public bool CloseTrustQuestMenu()
        {
            if (currentScreen != PlanScreen.Quests || IsCoreInputLocked()) return false;
            choosingQuestSlot = false;
            ShowScreen(questReturnScreen == PlanScreen.Quests ? PlanScreen.Home : questReturnScreen);
            ResumeAfterTrustNotices();
            return true;
        }

        public bool PutGaiusExplorationInSlot(int slot)
            => PutQuestExplorationInSlot(TrustQuestState.GaiusQuestId, slot);

        private bool PrepareQuestExplorationSlot(string questId,int slot)
        {
            if(TrustQuestDefinitions.Find(questId)==null || currentScreen!=PlanScreen.Quests || !CanEdit() ||
                !lifeRunState.TrustQuests.IsAvailable(questId) || !SelectSlot(slot) || !SelectMode("EXPLORE"))return false;
            var activity=catalog.FindCard(ExplorationXpOutcomeState.ActivityId);
            if(!IsActivityEnergyAffordable(activity,out int energy))return RejectActivityEnergy(activity,energy);
            if(!IsActivityGoldAffordable(activity,out int gold))return RejectActivityGold(activity,gold);
            return true;
        }
        private void QueueQuestExplorationSlot(string questId,int slot)
        {
            if(!PrepareQuestExplorationSlot(questId,slot))return;
            QueueView(()=>PutQuestExplorationInSlot(questId,slot));
        }
        public bool PutQuestExplorationInSlot(string questId, int slot)
        {
            if(!PrepareQuestExplorationSlot(questId,slot))return false;
            var quest = TrustQuestDefinitions.Find(questId);
            if (progression != null) lifeRunState.SetLifeProgress(progression.CaptureState(), HalfMonthOffset, false);
            if (!TrustQuestService.TrySetExplorationTarget(lifeRunState, slot, quest.RegionId, out string reason))
            { feedback = reason; return false; }
            int tracked = 0;
            foreach (var arrival in lifeRunState.TrustQuests.Arrivals) if (lifeRunState.TrustQuests.IsTracked(arrival.QuestId)) tracked++;
            if (tracked < 3 && !lifeRunState.TrustQuests.IsTracked(questId) &&
                !TrustQuestService.TrySetTracked(lifeRunState, questId, true, out reason)) return false;
            bool chosen;
            assigningQuestExploration = true;
            try { chosen = ChooseActivity(ExplorationXpOutcomeState.ActivityId); }
            finally { assigningQuestExploration = false; }
            if (!chosen) return false;
            choosingQuestSlot = false;
            ShowScreen(PlanScreen.Calendar);
            feedback = quest.RegionName + " 탐방을 넣었습니다. 나머지 활동을 고른 뒤 전체 계획을 확정해 주세요.";
            return true;
        }

        private void DrawTrustQuestScreen() => DrawMultiTrustQuestScreen();

        // Use the same bounded content column and shared footer clearance as the home menus.
        private Rect TrustContentFrame(Rect area, float height)
        {
            float bottom=GameFooterLayout.LogicalRect(viewWidth,viewHeight,0,1).y-12;
            float available=Mathf.Max(0,bottom-area.y);
            float width=Mathf.Min(676,area.width);
            height=Mathf.Min(height,available);
            return new Rect(area.center.x-width/2,area.y+(available-height)/2,width,height);
        }
        private IDisposable TrustPanel(Rect rect, GUIStyle style, string caller)
        {
            if(SceneUiRenderer.Current!=null)return SceneUiRenderer.Current.PanelScope(rect,style,caller);
            Box(rect,style,caller);return null;
        }

        private bool CanOpenTrustRequestDialogue() => currentScreen == PlanScreen.Quests &&
            !IsCoreInputLocked() && !IsSaveBlocked && !IsExplorationUnsettled && !IsExplorationRecoveryPending &&
            !HasPendingRoutineDialogue && !visitPausedForAffinity && CoreHost?.IsCoreActive != true &&
            (lifeRunState?.CombatProgress == null || lifeRunState.CombatProgress.Phase == CombatFlowPhase.Completed);

        // Read-only menu eligibility. The actual receiver still creates and validates its own handover context.
        public bool CanOpenTrustHandoverFromMenu(string questId, out string reason)
        {
            reason = "마을에서 진행 중인 활동을 마친 뒤 인계할 수 있습니다.";
            if (currentScreen != PlanScreen.Quests || IsCoreInputLocked() || IsSaveBlocked ||
                IsExplorationUnsettled || IsExplorationRecoveryPending || HasPendingRoutineDialogue || visitPausedForAffinity ||
                CoreHost?.IsCoreActive == true ||
                (lifeRunState?.CombatProgress != null && lifeRunState.CombatProgress.Phase != CombatFlowPhase.Completed)) return false;
            if (questReturnScreen == PlanScreen.Results && !visitGreetingReviewed && plan != null &&
                resultActivitySlot >= 0 && resultActivitySlot < plan.SlotCount &&
                catalog.FindCard(plan.GetSlot(resultActivitySlot))?.ModeId.Value == "VISIT") return false;
            var quest = TrustQuestDefinitions.Find(questId);
            if (quest == null || lifeRunState?.TrustQuests?.IsAvailable(questId) != true)
            { reason = "인계할 수 있는 의뢰가 아닙니다."; return false; }
            int quantity = lifeRunState.TrustQuests.GetQuantity(quest.ResourceId);
            if (quantity < quest.Quantity)
            { reason = "부족: " + (quest.Quantity - quantity) + quest.Unit + " · 현재 " + quantity + " / " + quest.Quantity + quest.Unit; return false; }
            if (PreparedQuestCollection.IsPrepared(questId) && !PreparedQuestCollection.HasRequiredReceipts(lifeRunState, questId))
            { reason = "지정 인수처에서 물품을 확인하고 받아야 합니다."; return false; }
            reason = "활동칸 소모 없이 짧은 인계 대화로 이어집니다.";
            return true;
        }
        public bool OpenTrustHandoverFromMenu(string questId)
        {
            if (!CanOpenTrustHandoverFromMenu(questId, out string reason)) { feedback = reason; return false; }
            return OpenTrustHandover(questId);
        }

        public bool OpenGaiusHandover()
            => OpenTrustHandover(TrustQuestState.GaiusQuestId);

        public bool OpenTrustHandover(string questId)
        {
            if (IsCoreInputLocked() || IsExplorationUnsettled || currentScreen != PlanScreen.Quests ||
                !lifeRunState.TrustQuests.IsAvailable(questId) || TrustQuestDefinitions.Find(questId) == null) return false;
            selectedTrustQuestId = questId;
            questDetailOpen = true;
            trustDialogue = null;
            if (!TrustQuestService.TryMarkRead(lifeRunState, questId, out _) ||
                !TrustQuestService.TryAcknowledgeArrival(lifeRunState, questId, out _)) return false;
            handoverSessionId = Guid.NewGuid().ToString("N");
            handoverInventoryRevision = lifeRunState.TrustQuests.InventoryRevision;
            currentScreen = PlanScreen.TrustHandover;
            handoverEntryStart = Time.realtimeSinceStartupAsDouble;
            handoverCompletionSummaryPresented = false;
            SetTrustHandoverNode(lifeRunState.TrustQuests.GetQuantity(ActiveTrustQuest.ResourceId)>=ActiveTrustQuest.Quantity ? "stock_ready" : "request_received");
            return SaveLifeProgress("TRUST_QUEST_RECEIVER_OPENED");
        }

        private TrustQuestHandoverContext GaiusHandoverContext() => new TrustQuestHandoverContext(lifeRunState.RunId,
            ActiveTrustQuest.NpcId, ActiveTrustQuest.HandoverSceneId, handoverSessionId,
            !IsCoreInputLocked() && currentScreen == PlanScreen.TrustHandover, handoverPresented,
            IsExplorationUnsettled, CoreHost?.IsCoreActive == true, false, false, IsSaveBlocked);

        public bool ConfirmGaiusHandover()
            => selectedTrustQuestId == TrustQuestState.GaiusQuestId && ConfirmTrustHandover();

        public bool ConfirmTrustHandover()
        {
            if (currentScreen != PlanScreen.TrustHandover || !handoverPresented || handoverNode != "before_handoff" ||
                IsCoreInputLocked()) return false;
            EnsureTrustDialogue();
            if (handoverLine < trustDialogue.FindNode(handoverNode).Lines.Count-1) return false;
            if (!TrustQuestService.TryComplete(lifeRunState,selectedTrustQuestId,GaiusHandoverContext(),handoverInventoryRevision,
                out _,out string reason))
            { feedback=reason; handoverInventoryRevision=lifeRunState.TrustQuests.InventoryRevision; return false; }
            if (!SaveLifeProgress("TRUST_QUEST_HANDOVER_COMMITTED")) return false;
            SetTrustHandoverNode("completed");
            return true;
        }

        private void EnsureTrustDialogue()
        {
            if (trustDialogue != null && trustDialogue.QuestId == selectedTrustQuestId) return;
            var quest = ActiveTrustQuest;
            if (quest == null) throw new InvalidOperationException("등록되지 않은 의뢰입니다.");
            if (string.IsNullOrEmpty(quest.DialogueResourcePath))
                trustDialogue = TrustQuestDialogueDefinition.CreateSystem(quest);
            else
            {
                var resource=Resources.Load<TextAsset>(quest.DialogueResourcePath);
                if (resource==null) throw new InvalidOperationException("의뢰 인계 원고가 없습니다.");
                trustDialogue=TrustQuestDialogueDefinition.FromJson(resource.text);
            }
        }
        private bool CloseGaiusHandover() => selectedTrustQuestId == TrustQuestState.GaiusQuestId && CloseTrustHandover();
        private bool CloseTrustHandover()
        {
            if (IsCoreInputLocked()) return false;
            if (ActiveTrustCompletion != null)
            {
                // Completion acknowledgement means the saved reward summary was actually reviewed.
                // Affinity acknowledgement is a different receipt and never stands in for this one.
                if (!handoverCompletionSummaryPresented ||
                    (handoverPhase != HandoverPresentationPhase.CompletionSummary && handoverPhase != HandoverPresentationPhase.LessonIntro)) return false;
                if (!TrustQuestService.TryAcknowledgeCompletion(lifeRunState,selectedTrustQuestId,out _)) return false;
                if(!SaveLifeProgress("TRUST_QUEST_COMPLETION_REVIEWED"))return false;
            }
            handoverPresented=false;currentScreen=PlanScreen.Quests;
            RestoreTrustQuestPresentation();
            return true;
        }
        private void SetTrustHandoverNode(string node)
        {
            handoverNode = node;
            handoverLine = 0;
            handoverPresented = handoverChoicesOpen = false;
            handoverPhase = node == "lesson_intro" ? HandoverPresentationPhase.LessonIntro : HandoverPresentationPhase.Dialogue;
            feedback = "";
            dialoguePointerSnapshot = null;
        }
        private bool AdvanceTrustHandoverDialogue()
        {
            if (!IsTrustDialogueLineActive || !IsTrustDialogueInteractionReady || !IsVisitTextComplete) return false;
            var lines = trustDialogue.FindNode(handoverNode).Lines;
            if (handoverLine < lines.Count - 1) handoverLine++;
            else if (handoverNode == "completed")
            {
                // Keep the receiver scene/music and any paused itinerary callback intact.
                // The shared affinity popup is allowed here only after all completion lines.
                handoverPhase = HandoverPresentationPhase.AwaitAffinity;
                ResumeAfterTrustNotices();
            }
            else
            {
                handoverChoicesOpen = true;
                handoverChoicesOpenedAt = Time.realtimeSinceStartupAsDouble;
            }
            return true;
        }
        private void ShowTrustCompletionSummary()
        {
            handoverPhase = HandoverPresentationPhase.CompletionSummary;
            handoverChoicesOpen = true;
            handoverChoicesOpenedAt = Time.realtimeSinceStartupAsDouble;
            dialoguePointerSnapshot = null;
        }
        private void QueueTrustHandoverChoice(Action action)
        {
            string expectedNode = handoverNode;
            int expectedLine = handoverLine;
            var expectedPhase = handoverPhase;
            double expectedOpenedAt = handoverChoicesOpenedAt;
            Queue(() =>
            {
                if (!IsTrustDialogueInteractionReady || !handoverChoicesOpen ||
                    handoverNode != expectedNode || handoverLine != expectedLine || handoverPhase != expectedPhase ||
                    handoverChoicesOpenedAt != expectedOpenedAt) return;
                action();
            });
        }
        private void DrawTrustHandoverScreen()
        {
            EnsureTrustDialogue();
            if(ActiveTrustCompletion != null && handoverNode=="before_handoff") SetTrustHandoverNode("completed");
            var frame = TrustHandoverFrame;
            ObserveDialogueScene(frame);
            Matrix4x4 oldMatrix = GUI.matrix; Color oldColor = GUI.color; bool oldEnabled = GUI.enabled;
            bool summary = handoverPhase == HandoverPresentationPhase.CompletionSummary;
            var line = CurrentTrustDialogueLine;
            bool narration = summary || line.IsNarration;
            GUI.matrix = Matrix4x4.identity; GUI.color = Color.white;
            // Narration is a standalone text frame: no location art or character behind it.
            // The reward summary keeps the existing receiver-scene presentation.
            BlackOverlay(!summary && line.IsNarration ? 1f : frame.DimAlpha);
            GUI.matrix = BaseViewMatrix(); GUI.color = new Color(1,1,1,frame.ContentAlpha);
            GUI.enabled = oldEnabled && frame.CanInteract && !IsCoreInputLocked();
            if (!summary && !narration && line.Speaker == ActiveTrustQuest.NpcName)
            {
                Sprite portrait = FlowNpcActor.Find(ActiveTrustQuest.NpcId)?.portrait;
                if (portrait == null) portrait = GetComponentInParent<FlowSceneController>()?.npcMedia?.Find(ActiveTrustQuest.NpcId)?.portraitSprite;
                if (portrait != null) SceneUiDrawing.DrawSprite(DialogueScenePresentation.PortraitRect(new Vector2(viewWidth,viewHeight)),portrait,ScaleMode.ScaleToFit);
            }
            Rect text = VisitTextPanel(narration); Box(text,UDT3.UI.DialogueVisuals.Surface);
            var story = new GUIStyle(UDT3.UI.DialogueVisuals.TextStyle(body)){font=typography.StoryFont,fontSize=13,wordWrap=true,alignment=TextAnchor.MiddleLeft};
            string shown;
            if (summary)
            {
                shown = TrustCompletionSummary(ActiveTrustQuest);
                Label(Inset(text,22),shown,story);
                if (Event.current.type == EventType.Repaint && frame.CanInteract) handoverCompletionSummaryPresented = true;
            }
            else
            {
                if(!narration)DialogueVisuals.Header(text,line.Speaker,section);
                float textY = text.y+(narration ? 22 : 44);
                shown = RevealVisitText(line.Text);
                Label(new Rect(text.x+20,textY,text.width-78,text.yMax-textY-14),shown,story);
                if (IsTrustDialogueLineActive) DrawVisitNextHint(new Rect(text.xMax-130,text.yMax-52,110,36));
                if (Event.current.type == EventType.Repaint && handoverNode=="before_handoff" &&
                    handoverLine==trustDialogue.FindNode(handoverNode).Lines.Count-1 && IsVisitTextComplete && frame.CanInteract) handoverPresented=true;
            }
            if (Event.current.type == EventType.Repaint) PresentedActivityResultText = shown;
            if (handoverChoicesOpen && handoverPhase != HandoverPresentationPhase.AwaitAffinity) DrawTrustHandoverChoices(text);
            if(!string.IsNullOrEmpty(feedback)) Label(new Rect(32,handoverNode=="before_handoff" && handoverChoicesOpen ? 54 : 16,viewWidth-64,40),feedback,small);
            GUI.matrix = Matrix4x4.identity; GUI.color = Color.white; BlackOverlay(frame.BlackAlpha);
            GUI.matrix = oldMatrix; GUI.color = oldColor; GUI.enabled = oldEnabled;
        }
        private void DrawTrustHandoverChoices(Rect retained)
        {
            var options = new System.Collections.Generic.List<ChoicePopupOption>();
            var actions = new System.Collections.Generic.List<Action>();
            Action<string,Action> add = (text,action) => { options.Add(new ChoicePopupOption(text)); actions.Add(action); };
            if (handoverPhase == HandoverPresentationPhase.CompletionSummary)
            {
                if (!string.IsNullOrEmpty(ActiveTrustQuest.LessonDescription)) add("수업 안내",()=>SetTrustHandoverNode("lesson_intro"));
                add("확인",()=>CloseTrustHandover());
            }
            else if (handoverNode=="stock_ready") add("인계할 물품 확인",()=>SetTrustHandoverNode("before_handoff"));
            else if (handoverNode=="request_received" || handoverNode=="request_reminder")
            {
                add("가져온 물품 확인",()=>SetTrustHandoverNode(lifeRunState.TrustQuests.GetQuantity(ActiveTrustQuest.ResourceId)>=ActiveTrustQuest.Quantity ? "stock_ready" : "insufficient"));
                add("알겠어요",()=>SetTrustHandoverNode("leave_without_change"));
            }
            else if (handoverNode=="insufficient") add("알겠어요",()=>SetTrustHandoverNode("leave_without_change"));
            else if (handoverNode=="leave_without_change") add("돌아가기",()=>CloseTrustHandover());
            else if (handoverNode=="before_handoff")
            {
                int stock=lifeRunState.TrustQuests.GetQuantity(ActiveTrustQuest.ResourceId);
                Label(new Rect(32,16,viewWidth-64,32),ActiveTrustQuest.ResourceName+" "+ActiveTrustQuest.Quantity+ActiveTrustQuest.Unit+
                    " 인계 · 남는 수량 "+Math.Max(0,stock-ActiveTrustQuest.Quantity)+" · 신뢰 ★"+ActiveTrustQuest.Stage,small);
                add("인계한다",()=>ConfirmTrustHandover());
                add("나중에",()=>CloseTrustHandover());
            }
            else add("확인",()=>CloseTrustHandover());
            bool ready = IsTrustDialogueInteractionReady &&
                Time.realtimeSinceStartupAsDouble-handoverChoicesOpenedAt >= ChoicePopupPresentation.RevealDuration;
            int clicked=ChoicePopupPresentation.Draw(new Vector2(viewWidth,viewHeight),retained,options,
                typography,handoverChoicesOpenedAt,ready,out Rect popup,out bool fits,
                handoverNode=="before_handoff" && !string.IsNullOrEmpty(feedback) ? 106 : 64);
            if(Event.current.type==EventType.Repaint)
            {PresentedChoicePopupRect=popup;PresentedChoiceRetainedPanelRect=retained;ChoicePopupTextsFit=fits;}
            if(clicked>=0) QueueTrustHandoverChoice(actions[clicked]);
        }

        private bool BeginExplorationActivity(HalfMonthPlan expectedPlan,int slot)
        {
            if(IsExplorationUnsettled || !ReferenceEquals(expectedPlan,plan) || !plan.IsConfirmed ||
                settlement==null || settlement.NextSlotIndex!=slot || IsCoreInputLocked())return false;
            lifeRunState.SetLifeProgress(progression.CaptureState(),HalfMonthOffset,false);
            string reason;
            bool started=enableManualTilemapExploration ? ManualExplorationSession.Begin(lifeRunState,slot,ActivitySlotDurationHours(slot),out reason) :
                ExplorationSlotSession.Begin(lifeRunState,slot,ActivitySlotDurationHours(slot),out reason);
            if(!started)
            {feedback=reason;return false;}
            explorationPaused=false;nextExplorationTick=0;
            currentScreen=PlanScreen.Exploration;
            return SaveLifeProgress("EXPLORATION_STARTED");
        }
        public int ActivitySlotDurationHours(int slot)
        {
            if(calendar==null || slot<0 || plan==null || slot>=plan.SlotCount)throw new ArgumentOutOfRangeException(nameof(slot));
            int days=calendar.DaysInMonth(CurrentDate.Month),start=CurrentDate.Half==1 ? 1 : 16,end=CurrentDate.Half==1 ? 15 : days;
            int duration=0;
            for(int day=start;day<=end;day++)if(CalendarSlotForDay(day,days)==slot)duration++;
            if(duration!=3 && duration!=4)throw new InvalidOperationException("탐방 활동칸의 날짜 수를 확인해 주세요.");
            return duration*24;
        }
        private void TickExplorationActivity()
        {
            TickExplorationCombatPresentation();
            TickExplorationRecovery();
            TickAffinityToast();
            if(afterTrustNotices!=null || (IsTrustHandoverOpen && handoverPhase==HandoverPresentationPhase.AwaitAffinity))ResumeAfterTrustNotices();
            SyncManualExplorationView();
            if(lifeRunState?.ExplorationProgress?.UsesManualMap==true)return;
            if(currentScreen!=PlanScreen.Exploration || IsCoreInputLocked() || explorationPaused || !Application.isFocused ||
                FindAnyObjectByType<LifeMenuView>()?.IsOpen==true || lifeRunState?.ExplorationProgress==null)return;
            var state=lifeRunState.ExplorationProgress;
            if(state.Phase!=ExplorationPhase.Moving || Time.realtimeSinceStartupAsDouble<nextExplorationTick)return;
            nextExplorationTick=Time.realtimeSinceStartupAsDouble+.15;
            for(int step=0;step<4 && state.Phase==ExplorationPhase.Moving;step++)
            {
                int before=state.CollectedQuantity;
                if(!AdvanceExplorationStep(false))return;
                if(state.CollectedQuantity>before)break;
            }
            SaveLifeProgress("EXPLORATION_PROGRESS");
        }

        public bool AdvanceExplorationActivity() => AdvanceExplorationStep(true);
        private bool AdvanceExplorationStep(bool persist)
        {
            var state=lifeRunState?.ExplorationProgress;
            if(IsCoreInputLocked() || currentScreen!=PlanScreen.Exploration || explorationPaused ||
                state==null || state.UsesManualMap || state.Phase!=ExplorationPhase.Moving) return false;
            int before=state.CollectedQuantity;
            if(!ExplorationSlotSession.Advance(lifeRunState,out string reason)){BlockLifeRestore(reason);return false;}
            int found=state.CollectedQuantity-before;
            if(found>0)
            {
                string occurrence="explore:"+lifeRunState.RunId+":"+state.HalfMonthOffset+":"+state.SlotIndex+":"+state.MovedTiles;
                if(!TrustQuestService.TryAcquireMaterial(lifeRunState,state.ResourceId,found,occurrence,
                    state.RegionId,out _,out reason)){BlockLifeRestore(reason);return false;}
                pickupNotice=state.ResourceName+" "+found+state.Unit+"을 획득했습니다.";
                pickupNoticeUntil=Time.realtimeSinceStartupAsDouble+2.5;
            }
            return !persist || SaveLifeProgress("EXPLORATION_PROGRESS");
        }
        public bool FinishExplorationActivity()
        {
            var state=lifeRunState?.ExplorationProgress;
            if(IsCoreInputLocked() || state==null || !state.IsFinished || state.IsSettled || settlement==null ||
                state.HalfMonthOffset!=HalfMonthOffset || state.SlotIndex!=settlement.NextSlotIndex)return false;
            if(state.LastOutcome==CombatOutcome.Faint && !EnsureExplorationRecoveryContent())return false;
            if(!settlement.TryResolveExplorationSlot(state.SlotIndex,state.AwardedXp,out var failure))return RejectSettlement(failure);
            settlingExploration=true;
            bool applied;
            try{applied=ApplySlotXp(plan,state.SlotIndex);}finally{settlingExploration=false;}
            if(!applied)return false;
            lifeRunState.SetLifeProgress(progression.CaptureState(),HalfMonthOffset,false);
            if(!ExplorationSlotSession.MarkSettled(lifeRunState,out string reason)){BlockLifeRestore(reason);return false;}
            if(state.LastOutcome==CombatOutcome.Faint)
            {
                if(!ExplorationSlotSession.BeginRecovery(lifeRunState,out reason)){BlockLifeRestore(reason);return false;}
                currentScreen=PlanScreen.Exploration;
                SyncExplorationRecoveryPresentation();
                return SaveLifeProgress("EXPLORATION_RECOVERY_STARTED");
            }
            else ShowScreen(PlanScreen.Results);
            return SaveLifeProgress("EXPLORATION_SETTLED");
        }
        public bool ChooseExplorationEncounter(bool fight)
        {
            if(IsCoreInputLocked() || currentScreen!=PlanScreen.Exploration || lifeRunState?.ExplorationProgress.EncounterPending!=true)return false;
            bool result=fight ? ExplorationSlotSession.BeginCombat(lifeRunState,out _,out _) : ExplorationSlotSession.TryEscape(lifeRunState,out _,out _);
            if(result && lifeRunState.ExplorationProgress.IsFinished &&
                lifeRunState.ExplorationProgress.LastOutcome==CombatOutcome.Faint)
                return FinishExplorationActivity();
            
            return result && SaveLifeProgress(fight ? "EXPLORATION_FIGHT" : "EXPLORATION_ESCAPE");
        }
        public bool DecideExplorationCombat(CombatAxis axis,int cardIndex)
        {
            if(IsCoreInputLocked() || currentScreen!=PlanScreen.Exploration || !ExplorationSlotSession.RestoreCombat(lifeRunState,out var battle,out _))return false;
            if(!ExplorationSlotSession.DecideCombat(lifeRunState,battle.TurnIndex,axis,cardIndex,out _,out string reason)){feedback=reason;return false;}
            return SaveLifeProgress("EXPLORATION_COMBAT_DECISION");
        }
        private void DrawExplorationScreen()
        {
            if(lifeRunState.ExplorationProgress.UsesManualMap){DrawManualExplorationScreen();return;}
            var state=lifeRunState.ExplorationProgress;Rect area=PageBody(state.RegionName);
            if(state.InCombat)return; // The common battle presenter owns this screen until its result is reviewed.
            Rect panel=TrustContentFrame(area,336);
            Box(panel,card);
            {
            Rect inner=Inset(panel,22);
            Label(new Rect(inner.x,inner.y,inner.width*.65f,28),state.RegionName+" · 위협 "+state.EnemyThreat,new GUIStyle(section){fontSize=18});
            Label(new Rect(inner.x+inner.width*.65f,inner.y,inner.width*.35f,28),"이동 "+state.MovedTiles+"타일",rightSmall);
            Label(new Rect(inner.x,inner.y+42,inner.width,26),"여유  "+state.CurrentMargin.ToString("0.0")+" / "+state.MaximumMargin,body);
            Rect track=new Rect(inner.x,inner.y+74,inner.width,10);Box(track,gaugeTrack);
            float fraction=state.MaximumMargin>0 ? Mathf.Clamp01((float)(state.CurrentMargin/state.MaximumMargin)) : 0;
            if(fraction>0)Box(new Rect(track.x,track.y,track.width*fraction,track.height),gaugeFill);
            Rect metrics=new Rect(inner.x,inner.y+100,inner.width,44);
            using(TrustPanel(metrics,glassCard,nameof(DrawExplorationScreen)))
            {
                Label(new Rect(metrics.x+14,metrics.y+8,metrics.width*.58f-14,28),"탐방 "+state.ElapsedHours.ToString("0.0")+" / "+state.TotalHours+"시간",body);
                Label(new Rect(metrics.x+metrics.width*.58f,metrics.y+8,metrics.width*.42f-14,28),
                    "확보 "+state.CollectedQuantity+state.Unit+" · 휴식 "+state.CampCount+"회",rightSmall);
            }
            Label(new Rect(inner.x,inner.y+156,inner.width,44),state.LastEventText,new GUIStyle(UDT3.UI.DialogueVisuals.TextStyle(body)){wordWrap=true});
            if(Time.realtimeSinceStartupAsDouble<pickupNoticeUntil && !state.IsFinished)
                Label(new Rect(inner.x,inner.y+202,inner.width,30),pickupNotice,section);
            if(state.EncounterPending)
            {
                Label(new Rect(inner.x,inner.y+240,inner.width,48),"초장의 새싹과 마주쳤습니다. 어떻게 할까요?",centeredBody);
            }
            else if(state.IsFinished)
            {
                Label(new Rect(inner.x,inner.y+212,inner.width,76),"획득 물품은 보관됩니다. 탐방 경험치 "+state.AwardedXp+"\n"+
                    (state.LastOutcome==CombatOutcome.Faint ? "여관에서 회복한 뒤 이번 반달의 남은 활동을 이어갑니다." :
                     state.LastOutcome==CombatOutcome.Retreat ? "남은 탐방 시간이 끝나 마을로 돌아왔습니다." : "탐방 시간이 끝나 마을로 돌아왔습니다."),body);
            }
            else
            {
                Label(new Rect(inner.x,inner.y+240,inner.width,48),explorationPaused ? "잠시 쉬어 가는 중" :
                    state.MovedTiles < state.TargetEntryDistance ? "목표 지역으로 이동 중" : state.RegionName+"을 둘러보는 중",centeredBody);
            }
            }
            if(state.EncounterPending)
            {
                if(BottomButton(default,"싸운다",primaryButton))QueueView(()=>ChooseExplorationEncounter(true));
                if(BottomButton(default,"도망친다",button))QueueView(()=>ChooseExplorationEncounter(false));
            }
            else if(state.IsFinished)
            {
                if(BottomButton(default,state.LastOutcome==CombatOutcome.Faint ? "마을에서 정신 차리기" : "귀환 결과 확인",primaryButton))QueueView(()=>FinishExplorationActivity());
            }
            else
            {
                if(BottomButton(default,"6시간 쉬기",button))QueueView(()=>{if(ExplorationSlotSession.Camp(lifeRunState,out _))SaveLifeProgress("EXPLORATION_CAMPED");});
                if(BottomButton(default,explorationPaused ? "계속 걷기" : "잠시 멈추기",button))QueueView(()=>explorationPaused=!explorationPaused);
            }
        }
        private void DeferAfterTrustNotices(Action action)
        {
            if(lifeRunState?.TrustQuests.NextPendingAffinityGain!=null)
            {visitPausedForAffinity=true;afterTrustNotices=action;currentScreen=PlanScreen.Results;}
            else action();
        }
        private void ResumeAfterTrustNotices()
        {
            if(IsCoreInputLocked() || lifeRunState?.TrustQuests.NextPendingAffinityGain!=null)return;
            if(IsTrustHandoverOpen && handoverPhase==HandoverPresentationPhase.AwaitAffinity)
            {ShowTrustCompletionSummary();return;}
            if(CanPresentDeferredTrustQuestGuide)return;
            // A visit may already be waiting to advance when its arrival popup opens the quest menu.
            // Do not overwrite or consume that callback while the receiving scene is being reviewed.
            if(currentScreen==PlanScreen.Quests || IsTrustHandoverOpen)return;
            var action=afterTrustNotices;afterTrustNotices=null;visitPausedForAffinity=false;action?.Invoke();
        }
        private void DrawTrustNotices()
        {
            if(!ShouldPresentTrustNotice)return;
            bool before=GUI.enabled;Color beforeColor=GUI.color;GUI.enabled=true;GUI.color=Color.white;
            var gain=lifeRunState.TrustQuests.NextPendingAffinityGain;
            if(gain!=null)
            {
                DrawAffinityToast(gain);
                GUI.enabled=before;GUI.color=beforeColor;
                return;
            }
            Rect overlay=new Rect(0,0,viewWidth,viewHeight);
            SceneUiDrawing.DrawTexture(overlay,overlayTexture,ScaleMode.StretchToFill);
            Rect panel=new Rect(viewWidth/2-310,viewHeight/2-62,620,124);
            if(deferredQuestGuideOpenedAt<0&&Event.current.type==EventType.Repaint)deferredQuestGuideOpenedAt=Time.realtimeSinceStartupAsDouble;
            GUI.enabled=deferredQuestGuideOpenedAt>=0&&Time.realtimeSinceStartupAsDouble-deferredQuestGuideOpenedAt>=.2;
            bool clicked=Button(overlay,"",GUIStyle.none,nameof(DrawTrustNotices));
            using(SceneUiRenderer.Current?.PanelScope(panel,card,"DeferredQuestGuide")){
                if(SceneUiRenderer.Current==null)Box(panel,card);
                Label(new Rect(panel.x+20,panel.y+16,panel.width-40,64),"친밀도가 올라 새로운 의뢰가 도착했습니다.\n활동계획의 의뢰·공동작업 메뉴에서 확인해보세요.",centeredBody,"DeferredQuestGuideText");
                Label(new Rect(panel.x+20,panel.yMax-30,panel.width-40,20),"화면을 눌러 다음",centeredSmall,"DeferredQuestGuideNext");
            }
            if(clicked)Queue(()=>AcknowledgeDeferredQuestGuide());
            GUI.enabled=before;GUI.color=beforeColor;
        }
        public bool AcknowledgeDeferredQuestGuide(){
            if(!CanPresentDeferredTrustQuestGuide)return false;
            foreach(var arrival in lifeRunState.TrustQuests.Arrivals)
                if(!arrival.ArrivalAcknowledged&&arrival.HalfMonthOffset<HalfMonthOffset)
                    if(!TrustQuestService.TryAcknowledgeArrival(lifeRunState,arrival.QuestId,out _))return false;
            deferredQuestGuideOpenedAt=-1;return SaveLifeProgress("DEFERRED_QUEST_GUIDE_ACKNOWLEDGED");
        }

        private bool CanPresentAffinityToast =>
            ((ShouldPresentTrustNotice && CanPresentGuide && !IsScreenTransitioning) || CanPresentCombatRecoveryAffinity) &&
            FindAnyObjectByType<LifeMenuView>()?.IsOpen != true;

        private void ResetAffinityToast()
        {
            affinityToastReceiptId = null;
            affinityToastRevealStarted = affinityToastPresentedAt = -1;
            affinityToastDismissQueued = false;
        }

        private void TickAffinityToast()
        {
            var gain = lifeRunState?.TrustQuests.NextPendingAffinityGain;
            if (gain == null || !CanPresentAffinityToast)
            {
                ResetAffinityToast();
                return;
            }
            // A hidden notice never consumes its display time. Each receipt gets
            // its own five seconds after the toast has actually finished appearing.
            if (gain.ReceiptId == affinityToastReceiptId && affinityToastPresentedAt >= 0 &&
                Time.realtimeSinceStartupAsDouble - affinityToastPresentedAt >= 5)
                QueueAffinityToastDismiss(gain.ReceiptId);
        }

        private void QueueAffinityToastDismiss(string receiptId)
        {
            if (affinityToastDismissQueued || pendingUiAction != null || !CanPresentAffinityToast ||
                affinityToastPresentedAt < 0 || lifeRunState.TrustQuests.NextPendingAffinityGain?.ReceiptId != receiptId) return;
            affinityToastDismissQueued = true;
            Queue(() => {
                affinityToastDismissQueued = false;
                if (!CanPresentAffinityToast || lifeRunState.TrustQuests.NextPendingAffinityGain?.ReceiptId != receiptId) return;
                bool combatRecovery=CanPresentCombatRecoveryAffinity;
                if (TrustQuestService.TryAcknowledgeAffinity(lifeRunState, receiptId, out _) &&
                    SaveLifeProgress("AFFINITY_NOTICE_ACKNOWLEDGED"))
                {
                    ResetAffinityToast();
                    if(!combatRecovery)ResumeAfterTrustNotices();
                }
            });
        }

        private void DrawAffinityToast(AffinityGainReceipt gain)
        {
            if (!CanPresentAffinityToast) return;
            if (affinityToastReceiptId != gain.ReceiptId)
            {
                ResetAffinityToast();
                affinityToastReceiptId = gain.ReceiptId;
            }
            double now = Time.realtimeSinceStartupAsDouble;
            if (Event.current.type == EventType.Repaint && affinityToastRevealStarted < 0)
                affinityToastRevealStarted = now;
            float alpha = affinityToastRevealStarted < 0 ? 0 :
                TransitionEase(now - affinityToastRevealStarted, TransitionSeconds(TransitionSettings.guidePopupFadeIn));
            if (Event.current.type == EventType.Repaint && alpha >= .999f && affinityToastPresentedAt < 0)
                affinityToastPresentedAt = now;

            // Keep the existing notice input whitelist and submit the transparent
            // screen shield before the toast, so text stays on top of its surface.
            GUI.enabled = affinityToastPresentedAt >= 0 && !affinityToastDismissQueued;
            GUI.color = Color.clear;
            float scale = Mathf.Max(.01f, viewScale);
            Rect screen = new Rect(-viewOrigin.x / scale, -viewOrigin.y / scale,
                Screen.width / scale, Screen.height / scale);
            if (Button(screen, "", GUIStyle.none, nameof(DrawTrustNotices)))
                QueueAffinityToastDismiss(gain.ReceiptId);
            GUI.color = new Color(1, 1, 1, alpha);
            float width = Mathf.Min(570, viewWidth - 48);
            Rect panel = new Rect((viewWidth - width) * .5f, (viewHeight - 60) * .5f, width, 60);
            string npcName = TrustNpcName(gain.NpcId);
            char last = npcName.Length == 0 ? ' ' : npcName[npcName.Length - 1];
            string particle = last >= 0xAC00 && last <= 0xD7A3 && (last - 0xAC00) % 28 != 0 ? "과" : "와";
            using (SceneUiRenderer.Current?.PanelScope(panel,DialogueVisuals.AffinitySurface, "TrustAffinityToast"))
            {
                if (SceneUiRenderer.Current == null) Box(panel,DialogueVisuals.AffinitySurface,"TrustAffinityToast");
                Label(Inset(panel, 12), npcName + particle + " 친밀도가 올랐습니다.",
                    new GUIStyle(centeredBody) { fontSize = 20, wordWrap = false,normal={textColor=Color.white} }, "TrustAffinityToastText");
            }
        }
        private string TrustNpcName(string npcId)
        {
            var entries=GetComponentInParent<FlowSceneController>()?.npcMedia?.entries;
            if(entries!=null)foreach(var npc in entries)if(npc.npcId==npcId)
                return string.IsNullOrEmpty(npc.characterName) ? npc.displayName : npc.characterName;
            foreach (var quest in TrustQuestDefinitions.All) if (quest.NpcId==npcId) return quest.NpcName;
            return "마을 사람";
        }
    }
}
