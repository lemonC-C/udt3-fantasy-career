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
        public bool IsBirthdayPresentation => lifeRunState?.Birthdays?.IsActive == true || !string.IsNullOrEmpty(birthdayRewardNotice);
        public int BirthdayLineIndex => lifeRunState?.Birthdays?.Active?.LineIndex ?? -1;
        public string BirthdayPresentedText => birthdayReader?.PresentedText ?? "";

        private void TickBirthdayPresentation()
        {
            BindBirthdayRewardDecorators();
            if (DemoExperiencePolicy.Enabled || lifeRunState == null || progression == null) return;
            if (lifeRunState.Birthdays?.IsActive == true)
            {
                if (IsSaveBlocked || FindAnyObjectByType<LifeMenuView>()?.IsOpen == true)
                { ReleaseBirthdayReader(); return; }
                if (!IsSaveBlocked && birthdayReader == null) BuildBirthdayReader();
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
            if (!SaveLifeProgress("BIRTHDAY_STARTED")) return true;
            BuildBirthdayReader();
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
            if (active == null) return;
            if (!BirthdayService.TryGetDialogue(active, out var sequence, out string reason))
            { BlockLifeRestore(reason); return; }
            if (!BirthdayService.ValidateCalendarBinding(lifeRunState, calendar, out reason))
            { BlockLifeRestore(reason); return; }
            var line = sequence.Lines[active.LineIndex];
            birthdayReaderKey = active.OccurrenceId + ":" + active.LineIndex;
            birthdayPage = ScriptableObject.CreateInstance<DialogueSequenceManuscript>();
            birthdayPage.pages = new[] { new PrologueScreenView.Page {
                section=1, background=0, text=line.Text, dialogue=!line.IsNarration,
                speaker=line.IsPlayer ? "PLAYER" : line.SpeakerLabel, npcId=line.IsPlayer ? "" : line.SpeakerId
            }};
            birthdayPage.font = typography?.StoryFont;
            birthdayPage.letterboxHeight = 0;
            var holder = new GameObject("생일 축하 대화");
            holder.transform.SetParent(transform, false);
            FlowSession.Get().playerName=lifeRunState.PlayerState.PlayerName;
            birthdayReader = holder.AddComponent<PrologueScreenView>();
            birthdayReader.SequenceReaderIdentity=birthdayReaderKey;
            birthdayReader.InitializeSequence(birthdayPage, sceneBackgroundSprite,
                GetComponentInParent<FlowSceneController>()?.npcMedia, CompleteBirthdayLine,
                text => DialogueTextTokenResolver.Resolve(text, lifeRunState), true);
        }

        public void RevealBirthdayLine() => birthdayReader?.RevealNow();
        public void AdvanceBirthdayLine() => birthdayReader?.Advance();
        private void CompleteBirthdayLine()
        {
            if (IsSaveBlocked || FindAnyObjectByType<LifeMenuView>()?.IsOpen == true)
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
            bool hasBonus=false;
            foreach(var token in lifeRunState.Birthdays.BonusTokens)
                if(token.OccurrenceId==active.OccurrenceId && token.ValidHalfMonthOffset==HalfMonthOffset+1)hasBonus=true;
            birthdayRewardNotice = "피로 " + before + " → 0\n참석자와의 친밀도가 올랐습니다." +
                (hasBonus
                ? "\n다음 반달에는 참석 NPC의 일하기·배우기 보상이 25% 늘어납니다."
                : "");
            SaveLifeProgress("BIRTHDAY_COMPLETED");
        }

        public bool DismissBirthdayRewards()
        {
            if (string.IsNullOrEmpty(birthdayRewardNotice) || IsSaveBlocked) return false;
            birthdayRewardNotice = null;
            if(lifeRunState?.CombatProgress?.Phase==CombatFlowPhase.AdvanceCalendar &&
                lifeRunState.CombatProgress.SourceHalfMonth==HalfMonthOffset) return AdvanceAfterCombat(false);
            return IsCalendarComplete ? CancelSchedule() : StartNextPlan(plan);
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
            GUI.matrix = BaseViewMatrix(); GUI.color=Color.white;
            if (IsSaveBlocked)
            {
                var rect = new Rect(viewWidth*.25f, viewHeight*.35f, viewWidth*.5f, 170);
                Box(rect, card); Label(Inset(rect,18), "생일 진행을 저장하지 못했습니다.\n"+persistenceError, centeredBody);
                if (Button(new Rect(rect.center.x-90,rect.yMax-42,180,32), "다시 저장", quietButton))
                    Queue(() => { if (SaveLifeProgress("BIRTHDAY_SAVE_RETRY")) { ReleaseBirthdayReader(); BuildBirthdayReader(); } });
                return;
            }
            if (!string.IsNullOrEmpty(birthdayRewardNotice))
            {
                var rect = new Rect(viewWidth*.24f, viewHeight*.34f, viewWidth*.52f, 170);
                Box(rect,card); Label(Inset(rect,18),birthdayRewardNotice,centeredBody,"BirthdayRewards");
                if (BottomButton(GameFooterLayout.LogicalRect(viewWidth,viewHeight,0,1),"계속하기",quietButton)) Queue(()=>DismissBirthdayRewards());
                return;
            }
            if (birthdayReader == null) return;
            var p = birthdayReader;
            if (p.PresentedPortrait != null) SceneUiDrawing.DrawSprite(DialogueScenePresentation.PortraitRect(new Vector2(viewWidth,viewHeight)),p.PresentedPortrait,ScaleMode.ScaleToFit);
            Rect panel = DialogueVisuals.Panel(new Vector2(viewWidth,viewHeight),!p.PresentedDialogue,p.PresentedText);
            SceneUiDrawing.Box(panel,GUIContent.none,DialogueVisuals.Surface);
            if(p.PresentedDialogue) DialogueVisuals.Header(panel,p.PresentedSpeaker,section);
            float y=panel.y+(p.PresentedDialogue?44:22);
            Label(new Rect(panel.x+20,y,panel.width-78,panel.yMax-y-14),p.RevealedText,
                new GUIStyle(DialogueVisuals.TextStyle(body)){font=typography?.StoryFont,fontSize=13,wordWrap=true},"BirthdayDialogue");
            DialogueVisuals.Next(panel,p.TextComplete);
        }

        private void BindBirthdayRewardDecorators()
        {
            if (progression == null || ReferenceEquals(birthdayBoundProgression, progression)) return;
            birthdayBoundProgression=progression;
            progression.SetSlotRewardDecorators(DecorateBirthdayXp,DecorateBirthdayResources);
        }
        private BirthdayBonusTokenState ReservedBirthdayBonus(int slot,string activityId)
        {
            if (DemoExperiencePolicy.Enabled || lifeRunState == null || plan == null || slot<0 || slot>=plan.SlotCount) return null;
            var token=BirthdayService.FindAvailableBonus(lifeRunState,catalog.FindCard(activityId),HalfMonthOffset);
            if(token==null)return null;
            for(int i=0;i<slot;i++) if(token.ContainsActivity(plan.GetSlot(i)))return null;
            return token;
        }
        private ActivityGrowthInput DecorateBirthdayXp(int slot,ActivityGrowthInput input)
        {
            var token=ReservedBirthdayBonus(slot,input.ActivityId);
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
        public bool HasBirthdayActivityBonus(string activityId) => !DemoExperiencePolicy.Enabled &&
            lifeRunState!=null && IsActivityAvailable(activityId) &&
            BirthdayService.FindAvailableBonus(lifeRunState,catalog.FindCard(activityId),HalfMonthOffset)!=null;
        private void DrawBirthdayActivityBonusFrame(Rect rect,string activityId)
        {
            if(!HasBirthdayActivityBonus(activityId))return;
            Color old=GUI.color;const int segments=24;
            float phase=(float)Time.realtimeSinceStartupAsDouble*.22f;
            for(int i=0;i<segments;i++)
            {
                GUI.color=Color.HSVToRGB(Mathf.Repeat((float)i/segments+phase,1),.55f,.98f);
                float wave=2.4f+Mathf.Sin(phase*7+i*.65f)*.7f;
                float x=rect.x+rect.width*i/segments,y=rect.y+rect.height*i/segments;
                SceneUiDrawing.DrawTexture(new Rect(x,rect.y,rect.width/segments+1,wave),Texture2D.whiteTexture);
                SceneUiDrawing.DrawTexture(new Rect(x,rect.yMax-wave,rect.width/segments+1,wave),Texture2D.whiteTexture);
                SceneUiDrawing.DrawTexture(new Rect(rect.x,y,wave,rect.height/segments+1),Texture2D.whiteTexture);
                SceneUiDrawing.DrawTexture(new Rect(rect.xMax-wave,y,wave,rect.height/segments+1),Texture2D.whiteTexture);
            }
            GUI.color=old;
        }
    }
}
