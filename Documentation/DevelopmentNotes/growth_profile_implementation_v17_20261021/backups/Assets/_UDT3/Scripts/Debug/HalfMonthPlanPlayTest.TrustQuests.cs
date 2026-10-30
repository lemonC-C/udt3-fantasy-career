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
        private double nextExplorationTick, pickupNoticeUntil;
        private string pickupNotice, handoverSessionId, handoverNode = "before_handoff";
        private int handoverLine, handoverInventoryRevision;
        private bool handoverPresented;
        private TrustQuestDialogueDefinition trustDialogue;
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
            lifeRunState.ExplorationProgress.HasPayload && !lifeRunState.ExplorationProgress.IsSettled;
        public bool IsTrustHandoverOpen => currentScreen == PlanScreen.TrustHandover;
        private bool TrustNoticeBoundary => !IsCoreInputLocked() && !IsExplorationUnsettled &&
            (!IsTrustHandoverOpen || handoverPhase == HandoverPresentationPhase.AwaitAffinity) &&
            !IsVisitPresentation && !IsChiefOnboardingPending &&
            !IsChiefDialogueScene && !chiefExitPending && !IsMemoryGuidePending && !IsLocalPresentationBusy;
        private bool ShouldPresentTrustNotice => TrustNoticeBoundary &&
            (lifeRunState?.TrustQuests.NextPendingAffinityGain != null || lifeRunState?.TrustQuests.HasPendingArrivalNotice == true);

        private void RestoreTrustQuestPresentation()
        {
            if (IsExplorationUnsettled) { currentScreen = PlanScreen.Exploration; explorationPaused = false; }
            else if (lifeRunState?.TrustQuests.GaiusCompletion != null && !lifeRunState.TrustQuests.GaiusCompletion.FeedbackAcknowledged)
            {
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
            if (lifeRunState?.TrustQuests.GaiusArrival != null)
            {
                if (!TrustQuestService.TryMarkGaiusRead(lifeRunState, out _) ||
                    !TrustQuestService.TryAcknowledgeArrival(lifeRunState, out _)) return false;
            }
            activityPopupOpen = false;
            currentScreen = PlanScreen.Quests;
            return SaveLifeProgress("TRUST_QUEST_MENU_OPENED");
        }

        public bool CloseTrustQuestMenu()
        {
            if (currentScreen != PlanScreen.Quests || IsCoreInputLocked()) return false;
            choosingQuestSlot = false;
            ShowScreen(questReturnScreen == PlanScreen.Quests ? PlanScreen.Home : questReturnScreen);
            ResumeAfterTrustNotices();
            return true;
        }

        public bool PutGaiusExplorationInSlot(int slot)
        {
            if (currentScreen != PlanScreen.Quests || !CanEdit() || !lifeRunState.TrustQuests.IsGaiusAvailable ||
                !SelectSlot(slot) || !SelectMode("EXPLORE")) return false;
            if (!TrustQuestService.TrySetGaiusTracked(lifeRunState, true, out _) ||
                !ChooseActivity(ExplorationXpOutcomeState.ActivityId)) return false;
            choosingQuestSlot = false;
            ShowScreen(PlanScreen.Calendar);
            feedback = "서쪽 초장 탐방을 넣었습니다. 나머지 활동을 고른 뒤 전체 계획을 확정해 주세요.";
            return true;
        }

        private void DrawTrustQuestScreen()
        {
            Rect area = PageBody("의뢰");
            var state = lifeRunState?.TrustQuests;
            Rect panel = TrustContentFrame(area, state?.GaiusArrival == null ? 200 :
                state.IsGaiusCompleted ? 214 : choosingQuestSlot && CanEdit() ? 420 : 320);
            Box(panel,card);
            {
            Rect inside = Inset(panel, 22);
            if (state?.GaiusArrival == null)
                Label(inside, "아직 도착한 의뢰가 없습니다.\n마을 사람과 교류하다 보면 부탁이 도착합니다.", centeredBody);
            else
            {
                Label(new Rect(inside.x,inside.y,inside.width,28), "말이 쉴 자리 · 가이오", new GUIStyle(section){fontSize=18});
                int quantity = state.GetQuantity(TrustQuestService.SoftDryGrassId);
                if (state.IsGaiusCompleted)
                    Label(new Rect(inside.x,inside.y+46,inside.width,106),
                        "인계 완료 · 신뢰 ★1\n가이오의 기본수업을 새 계획에 넣을 수 있습니다.", new GUIStyle(body){wordWrap=true});
                else
                {
                    Label(new Rect(inside.x,inside.y+36,inside.width,48),
                        "말이 쉴 자리의 깔짚을 갈아야 해. 서쪽 초장에서 부드러운 마른풀 세 묶음을 챙겨줄래?", new GUIStyle(body){wordWrap=true});
                    Rect supplies = new Rect(inside.x,inside.y+96,inside.width,60);
                    using (TrustPanel(supplies, glassCard, nameof(DrawTrustQuestScreen)))
                    {
                        Label(new Rect(supplies.x+14,supplies.y+6,supplies.width-28,24),
                            "부드러운 마른풀 " + quantity + " / 3묶음 · 서쪽 초장", section);
                        Label(new Rect(supplies.x+14,supplies.y+32,supplies.width-28,22),
                            "확보한 물품은 다음 탐방까지 보관됩니다. 인계하면 신뢰 ★1을 얻습니다.", small);
                    }
                }
                if (!state.IsGaiusCompleted)
                {
                    float y = inside.y+168;
                    if (Button(new Rect(inside.x,y,238,38), quantity >= 3 ? "가이오에게 인계하러 가기" : "가이오의 부탁 듣기", primaryButton)) QueueView(() => OpenGaiusHandover());
                    if (Button(new Rect(inside.x+250,y,142,38), state.IsGaiusTracked ? "추적 해제" : "추적하기", button))
                        QueueView(() => { TrustQuestService.TrySetGaiusTracked(lifeRunState,!state.IsGaiusTracked,out _); SaveLifeProgress("QUEST_TRACKING_CHANGED"); });
                    y += 50;
                    if (CanEdit())
                    {
                        if (Button(new Rect(inside.x,y,238,38), "계획에 넣기", button)) QueueView(() => choosingQuestSlot = !choosingQuestSlot);
                        if (choosingQuestSlot)
                        {
                            Label(new Rect(inside.x,y+46,inside.width,28), "탐방을 넣을 칸을 고르세요. 기존 활동이 있으면 그 칸을 교체합니다.", small);
                            for (int slot=0;slot<plan.SlotCount;slot++)
                            {
                                int chosen=slot;
                                string old=catalog.FindCard(plan.GetSlot(slot))?.DisplayName ?? "빈칸";
                                float width=(inside.width-30)/4;
                                if (Button(new Rect(inside.x+slot*(width+10),y+80,width,50), (slot+1)+"번 · "+old,new GUIStyle(button){wordWrap=true}))
                                    QueueView(() => PutGaiusExplorationInSlot(chosen));
                            }
                        }
                    }
                    else if (settlement != null && settlement.NextSlotIndex == 0)
                    {
                        if (Button(new Rect(inside.x,y,238,38), "실행 전 계획을 편집하기", button)) QueueView(() => { BeginEdit(); OpenTrustQuestMenu(); });
                    }
                    else Label(new Rect(inside.x,y,inside.width,60), "실행 중인 계획을 마친 뒤 탐방을 새로 편성할 수 있습니다.\n이미 재료를 갖고 있다면 추가 탐방 없이 인계할 수 있습니다.",small);
                }
            }
            }
            if (BottomButton(default, "돌아가기",button)) QueueView(() => CloseTrustQuestMenu());
        }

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

        public bool OpenGaiusHandover()
        {
            if (IsCoreInputLocked() || IsExplorationUnsettled || currentScreen != PlanScreen.Quests ||
                !lifeRunState.TrustQuests.IsGaiusAvailable) return false;
            handoverSessionId = Guid.NewGuid().ToString("N");
            handoverInventoryRevision = lifeRunState.TrustQuests.InventoryRevision;
            currentScreen = PlanScreen.TrustHandover;
            handoverEntryStart = Time.realtimeSinceStartupAsDouble;
            handoverCompletionSummaryPresented = false;
            SetTrustHandoverNode(lifeRunState.TrustQuests.GetQuantity(TrustQuestService.SoftDryGrassId)>=3 ? "stock_ready" : "request_received");
            return true;
        }

        private TrustQuestHandoverContext GaiusHandoverContext() => new TrustQuestHandoverContext(lifeRunState.RunId,
            TrustQuestService.GaiusNpcId, TrustQuestService.GaiusHandoverSceneId, handoverSessionId,
            !IsCoreInputLocked() && currentScreen == PlanScreen.TrustHandover, handoverPresented,
            IsExplorationUnsettled, CoreHost?.IsCoreActive == true, false, false, IsSaveBlocked);

        public bool ConfirmGaiusHandover()
        {
            if (currentScreen != PlanScreen.TrustHandover || !handoverPresented || handoverNode != "before_handoff" ||
                IsCoreInputLocked()) return false;
            EnsureTrustDialogue();
            if (handoverLine < trustDialogue.FindNode(handoverNode).Lines.Count-1) return false;
            if (!TrustQuestService.TryCompleteGaius(lifeRunState,GaiusHandoverContext(),handoverInventoryRevision,
                out _,out string reason))
            { feedback=reason; handoverInventoryRevision=lifeRunState.TrustQuests.InventoryRevision; return false; }
            if (!SaveLifeProgress("TRUST_QUEST_HANDOVER_COMMITTED")) return false;
            SetTrustHandoverNode("completed");
            return true;
        }

        private void EnsureTrustDialogue()
        {
            if (trustDialogue != null) return;
            var resource=Resources.Load<TextAsset>("TrustQuests/GaiusFirstTrust");
            if (resource==null) throw new InvalidOperationException("가이오 인계 원고가 없습니다.");
            trustDialogue=TrustQuestDialogueDefinition.FromJson(resource.text);
        }
        private bool CloseGaiusHandover()
        {
            if (IsCoreInputLocked()) return false;
            if (lifeRunState.TrustQuests.IsGaiusCompleted)
            {
                // Completion acknowledgement means the saved reward summary was actually reviewed.
                // Affinity acknowledgement is a different receipt and never stands in for this one.
                if (!handoverCompletionSummaryPresented ||
                    (handoverPhase != HandoverPresentationPhase.CompletionSummary && handoverPhase != HandoverPresentationPhase.LessonIntro)) return false;
                if (!TrustQuestService.TryAcknowledgeCompletion(lifeRunState,out _)) return false;
                if(!SaveLifeProgress("TRUST_QUEST_COMPLETION_REVIEWED"))return false;
            }
            handoverPresented=false;currentScreen=PlanScreen.Quests;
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
            if(lifeRunState.TrustQuests.IsGaiusCompleted && handoverNode=="before_handoff") SetTrustHandoverNode("completed");
            var frame = TrustHandoverFrame;
            ObserveDialogueScene(frame);
            Matrix4x4 oldMatrix = GUI.matrix; Color oldColor = GUI.color; bool oldEnabled = GUI.enabled;
            GUI.matrix = Matrix4x4.identity; GUI.color = Color.white; BlackOverlay(frame.DimAlpha);
            GUI.matrix = BaseViewMatrix(); GUI.color = new Color(1,1,1,frame.ContentAlpha);
            GUI.enabled = oldEnabled && frame.CanInteract && !IsCoreInputLocked();
            bool summary = handoverPhase == HandoverPresentationPhase.CompletionSummary;
            var line = CurrentTrustDialogueLine;
            bool narration = summary || line.IsNarration;
            if (!summary && !narration && line.Speaker == "가이오")
            {
                Sprite portrait = FlowNpcActor.Find(TrustQuestService.GaiusNpcId)?.portrait;
                if (portrait == null) portrait = GetComponentInParent<FlowSceneController>()?.npcMedia?.Find(TrustQuestService.GaiusNpcId)?.portraitSprite;
                if (portrait != null) SceneUiDrawing.DrawSprite(DialogueScenePresentation.PortraitRect(new Vector2(viewWidth,viewHeight)),portrait,ScaleMode.ScaleToFit);
            }
            Rect text = VisitTextPanel(narration); Box(text,card);
            var story = new GUIStyle(body){font=typography.StoryFont,fontSize=16,wordWrap=true,alignment=TextAnchor.MiddleLeft};
            string shown;
            if (summary)
            {
                shown = "인계 완료 · 신뢰 ★1\n가이오의 기본수업을 새 계획에 넣을 수 있습니다.";
                Label(Inset(text,22),shown,story);
                if (Event.current.type == EventType.Repaint && frame.CanInteract) handoverCompletionSummaryPresented = true;
            }
            else
            {
                if (!narration) Label(new Rect(text.x+20,text.y+12,text.width-40,26),line.Speaker,section);
                float textY = text.y+(narration ? 22 : 44);
                shown = RevealVisitText(line.Text);
                Label(new Rect(text.x+20,textY,text.width-170,text.yMax-textY-14),shown,story);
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
                add("수업 안내",()=>SetTrustHandoverNode("lesson_intro"));
                add("확인",()=>CloseGaiusHandover());
            }
            else if (handoverNode=="stock_ready") add("인계할 물품 확인",()=>SetTrustHandoverNode("before_handoff"));
            else if (handoverNode=="request_received" || handoverNode=="request_reminder")
            {
                add("가져온 물품 확인",()=>SetTrustHandoverNode(lifeRunState.TrustQuests.GetQuantity(TrustQuestService.SoftDryGrassId)>=3 ? "stock_ready" : "insufficient"));
                add("알겠어요",()=>SetTrustHandoverNode("leave_without_change"));
            }
            else if (handoverNode=="insufficient") add("알겠어요",()=>SetTrustHandoverNode("leave_without_change"));
            else if (handoverNode=="leave_without_change") add("돌아가기",()=>CloseGaiusHandover());
            else if (handoverNode=="before_handoff")
            {
                int stock=lifeRunState.TrustQuests.GetQuantity(TrustQuestService.SoftDryGrassId);
                Label(new Rect(32,16,viewWidth-64,32),"마른풀 3묶음 인계 · 남는 수량 "+Math.Max(0,stock-3)+" · 신뢰 ★1",small);
                add("인계한다",()=>ConfirmGaiusHandover());
                add("나중에",()=>CloseGaiusHandover());
            }
            else add("확인",()=>CloseGaiusHandover());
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
            if(!ExplorationSlotSession.Begin(lifeRunState,slot,ActivitySlotDurationHours(slot),out string reason))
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
            if(afterTrustNotices!=null || (IsTrustHandoverOpen && handoverPhase==HandoverPresentationPhase.AwaitAffinity))ResumeAfterTrustNotices();
            if(currentScreen!=PlanScreen.Exploration || IsCoreInputLocked() || explorationPaused || !Application.isFocused ||
                FindAnyObjectByType<LifeMenuView>()?.IsOpen==true || lifeRunState?.ExplorationProgress==null)return;
            var state=lifeRunState.ExplorationProgress;
            if(state.Phase!=ExplorationPhase.Moving || Time.realtimeSinceStartupAsDouble<nextExplorationTick)return;
            nextExplorationTick=Time.realtimeSinceStartupAsDouble+.15;
            for(int step=0;step<4 && state.Phase==ExplorationPhase.Moving;step++)
            {
                int before=state.CollectedGrassTotal;
                if(!ExplorationSlotSession.Advance(lifeRunState,out string reason)){BlockLifeRestore(reason);return;}
                int found=state.CollectedGrassTotal-before;
                if(found>0)
                {
                    string occurrence="explore:"+lifeRunState.RunId+":"+state.HalfMonthOffset+":"+state.SlotIndex+":"+state.MovedTiles;
                    if(!TrustQuestService.TryAcquireMaterial(lifeRunState,TrustQuestService.SoftDryGrassId,found,occurrence,
                        "W1",out _,out reason)){BlockLifeRestore(reason);return;}
                    pickupNotice="부드러운 마른풀 "+found+"묶음을 획득했습니다.";pickupNoticeUntil=Time.realtimeSinceStartupAsDouble+2.5;
                    break;
                }
            }
            SaveLifeProgress("EXPLORATION_PROGRESS");
        }
        public bool FinishExplorationActivity()
        {
            var state=lifeRunState?.ExplorationProgress;
            if(IsCoreInputLocked() || state==null || !state.IsFinished || state.IsSettled || settlement==null ||
                state.HalfMonthOffset!=HalfMonthOffset || state.SlotIndex!=settlement.NextSlotIndex)return false;
            if(!settlement.TryResolveExplorationSlot(state.SlotIndex,state.AwardedXp,out var failure))return RejectSettlement(failure);
            settlingExploration=true;
            bool applied;
            try{applied=ApplySlotXp(plan,state.SlotIndex);}finally{settlingExploration=false;}
            if(!applied)return false;
            lifeRunState.SetLifeProgress(progression.CaptureState(),HalfMonthOffset,false);
            if(!ExplorationSlotSession.MarkSettled(lifeRunState,out string reason)){BlockLifeRestore(reason);return false;}
            if(state.LastOutcome==CombatOutcome.Faint)
            {
                if(!progression.TryInterruptAndStartNextPlan(plan,out _)){BlockLifeRestore("기절 후 남은 계획을 정리하지 못했습니다.");return false;}
                if(CoreHost?.Visit!=null && !CoreHost.ResetCoreVisit()){BlockLifeRestore("사건 경계를 정리하지 못했습니다.");return false;}
                ResetEditingUi();ShowScreen(PlanScreen.Home);
                feedback=IsCalendarComplete ? "마을에서 정신을 차렸습니다. 확보한 물품을 보관하고 5년의 생활을 마쳤습니다." :
                    "마을에서 정신을 차렸습니다. 확보한 물품을 보관하고 다음 반달을 시작합니다.";
            }
            else ShowScreen(PlanScreen.Results);
            return SaveLifeProgress("EXPLORATION_SETTLED");
        }
        public bool ChooseExplorationEncounter(bool fight)
        {
            if(IsCoreInputLocked() || currentScreen!=PlanScreen.Exploration || lifeRunState?.ExplorationProgress.EncounterPending!=true)return false;
            bool result=fight ? ExplorationSlotSession.BeginCombat(lifeRunState,out _,out _) : ExplorationSlotSession.TryEscape(lifeRunState,out _,out _);
            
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
            Rect area=PageBody("서쪽 초장");var state=lifeRunState.ExplorationProgress;
            if(state.InCombat)return; // The common battle presenter owns this screen until its result is reviewed.
            Rect panel=TrustContentFrame(area,336);
            Box(panel,card);
            {
            Rect inner=Inset(panel,22);
            Label(new Rect(inner.x,inner.y,inner.width*.65f,28),"서쪽 초장",new GUIStyle(section){fontSize=18});
            Label(new Rect(inner.x+inner.width*.65f,inner.y,inner.width*.35f,28),"이동 "+state.MovedTiles+"타일",rightSmall);
            Label(new Rect(inner.x,inner.y+42,inner.width,26),"여유  "+state.CurrentMargin.ToString("0.0")+" / "+state.MaximumMargin,body);
            Rect track=new Rect(inner.x,inner.y+74,inner.width,10);Box(track,gaugeTrack);
            float fraction=state.MaximumMargin>0 ? Mathf.Clamp01((float)(state.CurrentMargin/state.MaximumMargin)) : 0;
            if(fraction>0)Box(new Rect(track.x,track.y,track.width*fraction,track.height),gaugeFill);
            Rect metrics=new Rect(inner.x,inner.y+100,inner.width,44);
            using(TrustPanel(metrics,glassCard,nameof(DrawExplorationScreen)))
            {
                Label(new Rect(metrics.x+14,metrics.y+8,metrics.width*.58f-14,28),"탐방 "+state.ElapsedHours.ToString("0.0")+" / "+state.TotalHours+"시간",body);
                Label(new Rect(metrics.x+metrics.width*.58f,metrics.y+8,metrics.width*.42f-14,28),"마른풀 "+state.CollectedGrassTotal+"묶음 · 휴식 "+state.CampCount+"회",rightSmall);
            }
            Label(new Rect(inner.x,inner.y+156,inner.width,44),state.LastEventText,new GUIStyle(body){wordWrap=true});
            if(Time.realtimeSinceStartupAsDouble<pickupNoticeUntil && !state.IsFinished)
                Label(new Rect(inner.x,inner.y+202,inner.width,30),pickupNotice,section);
            if(state.EncounterPending)
            {
                Label(new Rect(inner.x,inner.y+240,inner.width,48),"초장의 새싹과 마주쳤습니다. 어떻게 할까요?",centeredBody);
            }
            else if(state.IsFinished)
            {
                Label(new Rect(inner.x,inner.y+212,inner.width,76),"획득 물품은 보관됩니다. 탐방 경험치 "+state.AwardedXp+"\n"+
                    (state.LastOutcome==CombatOutcome.Faint ? "기절로 이번 반달의 남은 활동을 건너뜁니다." :
                     state.LastOutcome==CombatOutcome.Retreat ? "마을로 후퇴했습니다. 다음 활동으로 이어집니다." : "탐방 시간이 끝나 마을로 돌아왔습니다."),body);
            }
            else
            {
                Label(new Rect(inner.x,inner.y+240,inner.width,48),explorationPaused ? "잠시 쉬어 가는 중" : "초장을 걷는 중",centeredBody);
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
            if(lifeRunState?.TrustQuests.NextPendingAffinityGain!=null || lifeRunState?.TrustQuests.HasPendingArrivalNotice==true)
            {visitPausedForAffinity=true;afterTrustNotices=action;currentScreen=PlanScreen.Results;}
            else action();
        }
        private void ResumeAfterTrustNotices()
        {
            if(IsCoreInputLocked() || lifeRunState?.TrustQuests.NextPendingAffinityGain!=null ||
                lifeRunState?.TrustQuests.HasPendingArrivalNotice==true)return;
            if(IsTrustHandoverOpen && handoverPhase==HandoverPresentationPhase.AwaitAffinity)
            {ShowTrustCompletionSummary();return;}
            // A visit may already be waiting to advance when its arrival popup opens the quest menu.
            // Do not overwrite or consume that callback while the receiving scene is being reviewed.
            if(currentScreen==PlanScreen.Quests || IsTrustHandoverOpen)return;
            var action=afterTrustNotices;afterTrustNotices=null;visitPausedForAffinity=false;action?.Invoke();
        }
        private void DrawTrustNotices()
        {
            if(!ShouldPresentTrustNotice)return;
            bool before=GUI.enabled;Color beforeColor=GUI.color;GUI.enabled=true;GUI.color=Color.white;
            Rect overlay=new Rect(0,0,viewWidth,viewHeight);
            SceneUiDrawing.DrawTexture(overlay,overlayTexture,ScaleMode.StretchToFill);
            Rect panel=new Rect(viewWidth/2-260,viewHeight/2-92,520,184);
            // Own the notice text instead of inheriting a covered Home button as its parent.
            using(SceneUiRenderer.Current?.PanelScope(panel,card,nameof(DrawTrustNotices)))
            {
                if(SceneUiRenderer.Current==null)Box(panel,card);
                var gain=lifeRunState.TrustQuests.NextPendingAffinityGain;
                if(gain!=null)
                {
                    string npcName=TrustNpcName(gain.NpcId);char last=npcName.Length==0 ? ' ' : npcName[npcName.Length-1];
                    string particle=last>=0xAC00 && last<=0xD7A3 && (last-0xAC00)%28!=0 ? "과" : "와";
                    Label(new Rect(panel.x+20,panel.y+24,panel.width-40,54),npcName+particle+" 친밀도가 올랐습니다.",centeredBody);
                    if(Button(new Rect(panel.center.x-85,panel.yMax-58,170,40),"확인",primaryButton))Queue(()=>{
                        if(TrustQuestService.TryAcknowledgeAffinity(lifeRunState,gain.ReceiptId,out _) && SaveLifeProgress("AFFINITY_NOTICE_ACKNOWLEDGED"))ResumeAfterTrustNotices();
                    });
                }
                else
                {
                    Label(new Rect(panel.x+20,panel.y+20,panel.width-40,76),"가이오의 의뢰가 도착했습니다.\n의뢰 메뉴에서 부탁을 확인하고 탐방을 계획에 넣어 보세요.",centeredBody);
                    if(Button(new Rect(panel.center.x-190,panel.yMax-58,180,40),"의뢰 확인",primaryButton))Queue(()=>OpenTrustQuestMenu());
                    if(Button(new Rect(panel.center.x+10,panel.yMax-58,180,40),"나중에",button))Queue(()=>{
                        if(TrustQuestService.TryAcknowledgeArrival(lifeRunState,out _) && SaveLifeProgress("QUEST_ARRIVAL_NOTICE_ACKNOWLEDGED"))ResumeAfterTrustNotices();
                    });
                }
            }
            GUI.enabled=before;GUI.color=beforeColor;
        }
        private string TrustNpcName(string npcId)
        {
            var entries=GetComponentInParent<FlowSceneController>()?.npcMedia?.entries;
            if(entries!=null)foreach(var npc in entries)if(npc.npcId==npcId)
                return string.IsNullOrEmpty(npc.characterName) ? npc.displayName : npc.characterName;
            return npcId==TrustQuestService.GaiusNpcId ? "가이오" : "마을 사람";
        }
    }
}
