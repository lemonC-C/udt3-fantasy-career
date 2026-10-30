using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.Runtime;
using UDT3.State;
using UDT3.UI;

namespace UDT3.DebugTools
{
    public sealed partial class HalfMonthPlanPlayTest
    {
        private PrologueScreenView birthdayReader;
        private DialogueSequenceManuscript birthdayPage;
        private string birthdayReaderKey, birthdayRewardNotice;
        private HalfMonthXpProgression birthdayBoundProgression;
        public bool IsBirthdayPresentation => !birthdayCalendarHandoff && (lifeRunState?.Birthdays?.IsActive == true ||
            PendingBirthdayResult!=null || HasBirthdayActivityResults || birthdayVisualPhase!=BirthdayVisualPhase.None);
        public int BirthdayLineIndex => lifeRunState?.Birthdays?.Active?.LineIndex ?? -1;
        public string BirthdayPresentedText => birthdayReader?.PresentedText ?? "";

        private void TickBirthdayPresentation()
        {
            BindBirthdayRewardDecorators();
            if (DemoExperiencePolicy.Enabled || lifeRunState == null || progression == null) return;
            if(IsBirthdayPresentation)
            {
                if(birthdayVisualPhase==BirthdayVisualPhase.None)BeginBirthdayEntrance();
                TickBirthdayVisualTransition();TickBirthdayResultPresentation();
            }
            if (lifeRunState.Birthdays?.IsActive == true)
            {
                if (IsSaveBlocked || FindAnyObjectByType<LifeMenuView>()?.IsOpen == true)
                { ReleaseBirthdayReader(); return; }
                if (!IsSaveBlocked && birthdayVisualPhase==BirthdayVisualPhase.Dialogue && birthdayReader == null) BuildBirthdayReader();
                return;
            }
            // The final plan has no StartNextPlan call; it still owns its birthday.
            bool finalBirthdayDue=IsCalendarComplete && lifeRunState.Birthdays?.FindAt(HalfMonthOffset)==null &&
                BirthdayService.TryParseBirthday(player.Birthday,out int month,out int day) &&
                CurrentDate.Month==month && CurrentDate.Half==(day<=15?1:2);
            if (finalBirthdayDue && string.IsNullOrEmpty(birthdayRewardNotice) && IsResultReviewComplete &&
                CanContinueActivityDay(!IsGrowthAnimationPlaying) && !IsCoreInputLocked() &&
                (CoreHost == null || CoreHost.CanAdvanceCalendar) &&
                FindAnyObjectByType<LifeMenuView>()?.IsOpen != true)
                TryOpenBirthdayBeforeNextPlan();
        }

        private bool TryOpenBirthdayBeforeNextPlan()
        {
            if (DemoExperiencePolicy.Enabled || !PersistenceEnabled || lifeRunState == null ||
                settlement?.IsComplete != true || IsExplorationRecoveryPending || HasPendingRoutineDialogue) return false;
            lifeRunState.SetLifeProgress(progression.CaptureState(), HalfMonthOffset, false);
            if (!BirthdayService.TryBegin(lifeRunState, calendar, out _, out string reason))
            {
                if (!string.IsNullOrEmpty(reason)) BlockLifeRestore(reason);
                return false;
            }
            BeginBirthdayEntrance();
            SaveLifeProgress("BIRTHDAY_STARTED");
            return true;
        }

        public bool TryOpenBirthdayAfterCombat()
        {
            var combat=lifeRunState?.CombatProgress;
            if(DemoExperiencePolicy.Enabled || IsSaveBlocked || combat?.Phase!=CombatFlowPhase.AdvanceCalendar ||
                combat.SourceHalfMonth!=HalfMonthOffset || HasPendingCombatRecoveryAffinity) return false;
            if(IsBirthdayPresentation)return true;
            return TryOpenBirthdayBeforeNextPlan();
        }

        private void BuildBirthdayReader()
        {
            var active = lifeRunState?.Birthdays?.Active;
            if (active == null || birthdayVisualPhase!=BirthdayVisualPhase.Dialogue) return;
            if (!BirthdayService.TryGetDialogue(active, out var sequence, out string reason))
            { BlockLifeRestore(reason); return; }
            if (!BirthdayService.ValidateCalendarBinding(lifeRunState, calendar, out reason))
            { BlockLifeRestore(reason); return; }
            var line = sequence.Lines[active.LineIndex];
            birthdayReaderKey = active.OccurrenceId + ":" + active.LineIndex;
            birthdayPage = ScriptableObject.CreateInstance<DialogueSequenceManuscript>();
            birthdayPage.pages = new[] { new PrologueScreenView.Page {
                section=1, background=0, text=line.Text, dialogue=!line.IsNarration,
                speaker=line.IsPlayer ? "PLAYER" : line.SpeakerLabel, npcId=line.IsNarration ? "" : line.SpeakerId
            }};
            birthdayPage.font = typography?.StoryFont;
            birthdayPage.letterboxHeight = 0;
            var holder = new GameObject("생일 축하 대화");
            holder.transform.SetParent(transform, false);
            FlowSession.Get().playerName=lifeRunState.PlayerState.PlayerName;
            birthdayReader = holder.AddComponent<PrologueScreenView>();
            birthdayReader.SequenceReaderOwner=this;
            birthdayReader.SequenceReaderIdentity=birthdayReaderKey;
            birthdayReader.InitializeSequence(birthdayPage, EventBackgroundCatalog.BirthdayOr(sceneBackgroundSprite),
                GetComponentInParent<FlowSceneController>()?.npcMedia, CompleteBirthdayLine,
                text => DialogueTextTokenResolver.Resolve(text, lifeRunState), true);
        }

        public void RevealBirthdayLine() => birthdayReader?.RevealNow();
        public void AdvanceBirthdayLine() => birthdayReader?.Advance();
        private void CompleteBirthdayLine()
        {
            if (birthdayVisualPhase!=BirthdayVisualPhase.Dialogue || IsSaveBlocked || FindAnyObjectByType<LifeMenuView>()?.IsOpen == true)
            { ReleaseBirthdayReader(); return; }
            var active = lifeRunState?.Birthdays?.Active;
            if (active == null || birthdayReaderKey != active.OccurrenceId + ":" + active.LineIndex) return;
            string reason;
            if (active.LineIndex + 1 < active.LineCount)
            {
                if (!BirthdayService.TryAdvance(lifeRunState, active.OccurrenceId, active.LineIndex, out reason))
                { BlockLifeRestore(reason); return; }
                ReleaseBirthdayReader();
                if (SaveLifeProgress("BIRTHDAY_LINE_ADVANCED")) BuildBirthdayReader();
                return;
            }
            var eligible = new List<UDT3.Core.PlanActivityCard>();
            foreach (var entry in catalog.Cards)
                if (IsActivityAvailable(entry.ActivityId.Value)) eligible.Add(entry);
            int before = active.FatigueBefore;
            if (!BirthdayService.TryComplete(lifeRunState, calendar, active.OccurrenceId, eligible, out reason))
            { BlockLifeRestore(reason); return; }
            ReleaseBirthdayReader();
            DialogueReaderUI.PauseAtChoice();
            bool hasBonus=false;
            foreach(var token in lifeRunState.Birthdays.BonusTokens)
                if(token.OccurrenceId==active.OccurrenceId && token.ValidHalfMonthOffset==HalfMonthOffset+1)hasBonus=true;
            birthdayRewardNotice = "피로 " + before + " → 0\n참석자와의 친밀도가 올랐습니다." +
                (hasBonus
                ? "\n다음 반달에 참석 NPC별로 일하기 임금·배우기 경험치가 각각 1회 25% 늘어납니다."
                : "");
            BeginBirthdayResults(active);
            SaveLifeProgress("BIRTHDAY_COMPLETED");
        }

        public bool DismissBirthdayRewards()
        {
            if (birthdayVisualPhase!=BirthdayVisualPhase.Results || !CanContinueBirthdayResults) return false;
            if(birthdayResultOccurrence?.Attendees!=null)
                foreach(var attendee in birthdayResultOccurrence.Attendees)
                {
                    if(attendee.IsFriend)continue;
                    var gain=lifeRunState.TrustQuests.FindAffinityGain(attendee.ParticipantId,birthdayResultOccurrence.OccurrenceId);
                    if(gain!=null && !TrustQuestService.TryAcknowledgeAffinity(lifeRunState,gain.ReceiptId,out string reason))
                    {BlockLifeRestore(reason);return false;}
                }
            lifeRunState.MemoryState.SetGlobalTag(new UDT3.Core.StableId("TAG_UI_BIRTHDAY_RESULTS_ACK_V1_"+birthdayResultOccurrence.HalfMonthOffset),true,out _);
            if(!SaveLifeProgress("BIRTHDAY_RESULTS_ACKNOWLEDGED"))return false;
            DialogueReaderUI.PauseAtChoice();
            birthdayVisualPhase=BirthdayVisualPhase.Exiting;birthdayVisualElapsed=0;
            birthdayVisualLastTick=Time.realtimeSinceStartupAsDouble;birthdayExitBlackPresented=false;
            return true;
        }

        private void ReleaseBirthdayReader()
        {
            if (birthdayReader != null) { birthdayReader.gameObject.SetActive(false); Destroy(birthdayReader.gameObject); }
            if (birthdayPage != null) Destroy(birthdayPage);
            birthdayReader=null; birthdayPage=null; birthdayReaderKey=null;
        }

        private void DrawBirthdayPresentation()
        {
            if (sceneUi != null) sceneUi.ContentOpacity=1;
            GUI.matrix=Matrix4x4.identity;GUI.color=Color.white;
            if(birthdayVisualPhase==BirthdayVisualPhase.Entering && !BirthdayBackgroundActive)
            {
                if(birthdayOutgoingBackground!=null)SceneUiDrawing.DrawSprite(new Rect(0,0,Screen.width,Screen.height),birthdayOutgoingBackground,ScaleMode.ScaleAndCrop,"BirthdayOutgoingBackground");
                else if(birthdayOutgoingTexture!=null)SceneUiDrawing.DrawTexture(new Rect(0,0,Screen.width,Screen.height),birthdayOutgoingTexture,ScaleMode.ScaleAndCrop,"BirthdayOutgoingBackground");
            }
            BlackOverlay(PresentedBirthdayDimAlpha);
            GUI.matrix = BaseViewMatrix(); GUI.color=Color.white;
            if (IsSaveBlocked)
            {
                var rect = new Rect(viewWidth*.25f, viewHeight*.35f, viewWidth*.5f, 170);
                Box(rect, card); Label(Inset(rect,18), "생일 진행을 저장하지 못했습니다.\n"+persistenceError, centeredBody);
                if (Button(new Rect(rect.center.x-90,rect.yMax-42,180,32), "다시 저장", quietButton))
                    Queue(() => { if (SaveLifeProgress("BIRTHDAY_SAVE_RETRY")) { ReleaseBirthdayReader(); BuildBirthdayReader(); } });
                return;
            }
            if (HasBirthdayActivityResults)
            {
                float alpha=birthdayVisualPhase==BirthdayVisualPhase.Exiting ? 1 : TransitionEase(birthdayVisualElapsed,.25f);
                GUI.color=new Color(1,1,1,alpha);DrawBirthdayActivityResults();DrawBirthdayBlack();
                return;
            }
            if (birthdayReader == null){DrawBirthdayBlack();return;}
            var p = birthdayReader;
            if (p.PresentedPortrait != null) SceneUiDrawing.DrawSprite(DialogueScenePresentation.PortraitRect(new Vector2(viewWidth,viewHeight)),p.PresentedPortrait,ScaleMode.ScaleToFit);
            Rect panel = DialogueVisuals.Panel(new Vector2(viewWidth,viewHeight),!p.PresentedDialogue,p.PresentedText);
            SceneUiDrawing.Box(panel,GUIContent.none,DialogueVisuals.Surface);
            if(p.PresentedDialogue) DialogueVisuals.Header(panel,p.PresentedSpeaker,section);
            float y=panel.y+(p.PresentedDialogue?44:22);
            Label(new Rect(panel.x+20,y,panel.width-78,panel.yMax-y-14),p.RevealedText,
                new GUIStyle(DialogueVisuals.TextStyle(body)){font=typography?.StoryFont,fontSize=13,wordWrap=true},"BirthdayDialogue");
            DialogueVisuals.Next(panel,p.TextComplete);
            DrawBirthdayBlack();
        }

        private void BindBirthdayRewardDecorators()
        {
            if (progression == null || ReferenceEquals(birthdayBoundProgression, progression)) return;
            birthdayBoundProgression=progression;
            progression.SetSlotRewardDecorators(DecorateBirthdayXp,DecorateBirthdayResources);
        }
        // Draft reservations are derived from the current plan. They never consume a
        // saved token; clearing/replacing/reordering a slot immediately releases it.
        public int BirthdayBonusReservationSlot(string activityId)
        {
            var token=FindBirthdayActivityBonus(activityId);
            if(token==null||plan==null)return -1;
            for(int i=0;i<plan.SlotCount;i++)if(token.ContainsActivity(plan.GetSlot(i)))return i;
            return -1;
        }
        private BirthdayBonusTokenState FindBirthdayActivityBonus(string activityId) =>
            DemoExperiencePolicy.Enabled || lifeRunState==null || catalog==null ? null :
            BirthdayService.FindAvailableBonus(lifeRunState,catalog.FindCard(activityId),HalfMonthOffset);
        private BirthdayBonusTokenState PreviewBirthdayActivityBonus(string activityId)
        {
            var token=FindBirthdayActivityBonus(activityId);
            if(token==null||!IsActivityAvailable(activityId))return null;
            int reserved=BirthdayBonusReservationSlot(activityId);
            // The candidate replaces this slot. An earlier candidate takes priority
            // over a later reservation, exactly as settlement does; later candidates
            // must stop advertising an already planned gift.
            bool editingSlot=currentScreen==PlanScreen.ActivityKinds || activityPopupOpen;
            return reserved<0 || editingSlot&&reserved>=selectedSlot ? token : null;
        }
        public string BirthdayActivityBonusPreviewText(string activityId) =>
            BirthdayBonusPreviewText(PreviewBirthdayActivityBonus(activityId));
        public string BirthdayPlanBonusPreviewText(int slot)
        {
            if(plan==null||slot<0||slot>=plan.SlotCount)return "";
            return BirthdayBonusPreviewText(ReservedBirthdayBonus(slot,plan.GetSlot(slot)));
        }
        private static string BirthdayBonusPreviewText(BirthdayBonusTokenState token) => token==null ? "" :
            token.ModeId=="WORK" ? "돈 +25%" : "생일 XP +25%";
        private BirthdayBonusTokenState ReservedBirthdayBonus(int slot,string activityId)
        {
            if (DemoExperiencePolicy.Enabled || lifeRunState == null || plan == null || slot<0 || slot>=plan.SlotCount) return null;
            var token=FindBirthdayActivityBonus(activityId);
            if(token==null)return null;
            for(int i=0;i<slot;i++) if(token.ContainsActivity(plan.GetSlot(i)))return null;
            return token;
        }
        private ActivityGrowthInput DecorateBirthdayXp(int slot,ActivityGrowthInput input)
        {
            return AddBirthdayXp(input,ReservedBirthdayBonus(slot,input.ActivityId));
        }
        private static ActivityGrowthInput AddBirthdayXp(ActivityGrowthInput input,BirthdayBonusTokenState token)
        {
            if(token?.ModeId!="LEARN")return input;
            var grants=new List<ActivityStatXpGrant>();
            foreach(var grant in input.XpGrants)grants.Add(new ActivityStatXpGrant(grant.StatId,checked(grant.Xp+BirthdayService.ExtraAmount(grant.Xp))));
            return new ActivityGrowthInput(input.ActivityId,grants);
        }
        private ActivityResourceInput DecorateBirthdayResources(int slot,ActivityResourceInput input)
        {
            if(ReservedBirthdayBonus(slot,input.ActivityId)?.ModeId!="WORK")return input;
            return new ActivityResourceInput(input.ActivityId,input.GoldDeltaBase,input.EnergyCost,input.FatigueDelta,input.IsWage,input.EfficiencyStatId,BirthdayService.BonusPercent);
        }
        private bool CommitBirthdayActivityBonus(UDT3.Core.PlanActivityCard activity,PlanXpReceipt receipt)
        {
            if(lifeRunState==null||BirthdayService.FindAvailableBonus(lifeRunState,activity,HalfMonthOffset)==null)return true;
            var frozen=settlement.Entries[receipt.SlotIndex];var grants=new List<ActivityStatXpGrant>();
            foreach(var grant in frozen.XpGrants)
            {
                int baseXp=activity.ModeId.Value=="LEARN" ? grant.Xp-grant.Xp/5 : grant.Xp;
                if(activity.ModeId.Value=="LEARN" && baseXp+BirthdayService.ExtraAmount(baseXp)!=grant.Xp)
                {BlockLifeRestore("BIRTHDAY_FROZEN_XP_INVALID");return false;}
                grants.Add(new ActivityStatXpGrant(grant.StatId,baseXp));
            }
            lifeRunState.SetLifeProgress(progression.CaptureState(),HalfMonthOffset,false);
            if(!BirthdayService.TryQuoteBonus(lifeRunState,activity,receipt.SlotIndex,receipt.HasResources?receipt.ResourceChange.BaseGoldDelta:0,
                new ActivityGrowthInput(receipt.ActivityId,grants),out var quote,out string reason) ||
                (quote!=null&&!BirthdayService.TryConsumeBonus(lifeRunState,quote,out reason)))
            {BlockLifeRestore(reason);return false;}
            return true;
        }
        private int BirthdayExtraXpAt(int slot)
        {
            int total=0;if(lifeRunState?.Birthdays?.BonusTokens==null)return 0;
            foreach(var token in lifeRunState.Birthdays.BonusTokens)
                if(token.Consumed&&token.ValidHalfMonthOffset==HalfMonthOffset&&token.ConsumedSlotIndex==slot)
                    foreach(var grant in token.XpBonuses)total+=grant.ExtraXp;
            return total;
        }
        public bool HasBirthdayActivityBonus(string activityId) => PreviewBirthdayActivityBonus(activityId)!=null;
        private readonly Dictionary<Vector2Int,Texture2D> birthdayBonusFrames=new Dictionary<Vector2Int,Texture2D>();
        private const float BirthdayBonusFrameRadius=12, BirthdayBonusFrameWidth=6;
        private void DrawBirthdayActivityBonusFrame(Rect rect,string activityId)
        {
            if(!HasBirthdayActivityBonus(activityId))return;
            if(SceneUiRenderer.Current!=null)
            {
                SceneUiRenderer.Current.RainbowFrame(rect,BirthdayBonusFrameRadius,BirthdayBonusFrameWidth,"BirthdayActivityBonusFrame");
                return;
            }
            var size=new Vector2Int(Mathf.CeilToInt(rect.width*2),Mathf.CeilToInt(rect.height*2));
            if(!birthdayBonusFrames.TryGetValue(size,out var texture)||texture==null)
            {
                texture=CreateBirthdayActivityBonusFrameTexture(size.x,size.y);
                birthdayBonusFrames[size]=texture;presentationTextures.Add(texture);
            }
            Color old=GUI.color;
            Matrix4x4 matrix=GUI.matrix;
            for(int i=buttonVisuals.Count-1;i>=0;i--)
                if(buttonVisuals[i].Area==rect)
                {ApplyButtonPress(rect,buttonVisuals[i].Amount);break;}
            GUI.color=old*new Color(1,1,1,.92f+.08f*Mathf.Sin((float)Time.realtimeSinceStartupAsDouble*2));
            SceneUiDrawing.DrawTexture(rect,texture,ScaleMode.StretchToFill,"BirthdayActivityBonusFrame");
            GUI.color=old;GUI.matrix=matrix;
        }
        private static Texture2D CreateBirthdayActivityBonusFrameTexture(int width,int height)
        {
            var texture=new Texture2D(width,height,TextureFormat.RGBA32,false) {
                name="Birthday rounded rainbow bonus",hideFlags=HideFlags.HideAndDontSave,
                filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp
            };
            var pixels=new Color[width*height];
            const float scale=2;
            float halfWidth=width/scale*.5f,halfHeight=height/scale*.5f;
            for(int y=0;y<height;y++)for(int x=0;x<width;x++)
            {
                float px=(x+.5f)/scale-halfWidth,py=(y+.5f)/scale-halfHeight;
                float qx=Mathf.Abs(px)-halfWidth+BirthdayBonusFrameRadius;
                float qy=Mathf.Abs(py)-halfHeight+BirthdayBonusFrameRadius;
                float distance=Mathf.Sqrt(Mathf.Max(qx,0)*Mathf.Max(qx,0)+Mathf.Max(qy,0)*Mathf.Max(qy,0))+
                    Mathf.Min(Mathf.Max(qx,qy),0)-BirthdayBonusFrameRadius;
                float coverage=Mathf.Clamp01(.5f-distance*scale)*Mathf.Clamp01((distance+BirthdayBonusFrameWidth)*scale+.5f);
                if(coverage<=0)continue;
                float hue=Mathf.Repeat(Mathf.Atan2(py/halfHeight,px/halfWidth)/(Mathf.PI*2)+.5f,1);
                Color color=Color.HSVToRGB(hue,.66f,1);color.a=coverage;
                pixels[y*width+x]=color;
            }
            texture.SetPixels(pixels);texture.Apply();return texture;
        }
    }
}
