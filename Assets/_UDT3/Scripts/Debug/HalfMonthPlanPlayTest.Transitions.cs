using System;
using System.Collections;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.UI;

namespace UDT3.DebugTools
{
    public sealed partial class HalfMonthPlanPlayTest
    {
        private bool lifePresentationStarted, localPresentationBusy, menuEntering;
        private bool postPrologueReveal;
        public void ConfigurePostPrologueReveal(){postPrologueReveal=true;}
        // Called by the acquisition notice's OnGUI, while its black canvas covers loading.
        public void PreparePostProloguePresentation(){EnsureStyles();EnsureVisitMap();}

        private double homePresentationStart = -1, activityPresentationStart = -1, visitResultFadeStart = -1;
        private float menuPresentationAlpha = 1, localBlackAlpha = 1;
        private string guidePopupIdentity;
        private double guidePopupRevealStart = -1;
        public bool IsLocalPresentationBusy => localPresentationBusy || homePresentationStart >= 0 || activityPresentationStart >= 0 || visitResultFadeStart >= 0;
        public float PresentedHomeHudAlpha { get; private set; }
        public float PresentedHomeBackgroundAlpha { get; private set; }
        public float PresentedLocalBlackAlpha => IsBirthdayPresentation ? Mathf.Max(localBlackAlpha,PresentedBirthdayBlackAlpha) : (IsChiefDialogueScene || IsVisitPresentation) ? Mathf.Max(localBlackAlpha, DialogueSceneFrame.BlackAlpha) : activityPresentationStart >= 0 ? Mathf.Max(localBlackAlpha,
            DialogueScenePresentation.Entry(Time.realtimeSinceStartupAsDouble - activityPresentationStart, TransitionSettings.dialogue).BlackAlpha) : localBlackAlpha;
        public float PresentedMenuAlpha => menuPresentationAlpha;
        public bool IsGuideDimActive => CanPresentGuide && IsChiefGuideInputLocked && !IsChiefFirstGuidePopupOpen && !IsChiefFreeGuidePopupOpen && !IsMemoryGuidePopupOpen && !IsChiefDialogueScene && !chiefExitPending;
        public float PresentedUpperUiAlpha => IsBirthdayPresentation ? BirthdayUpperUiAlpha : !lifePresentationStarted || IsAuthoredPageTransitioning ? 0 : (IsChiefDialogueScene || IsVisitPresentation) ? DialogueSceneFrame.ContentAlpha : homePresentationStart >= 0 ? PresentedHomeHudAlpha :
            activityPresentationStart >= 0 ? DialogueScenePresentation.Entry(Time.realtimeSinceStartupAsDouble - activityPresentationStart, TransitionSettings.dialogue).ContentAlpha : 1;
        private bool CanPresentGuide => homePresentationStart < 0 && activityPresentationStart < 0 && visitResultFadeStart < 0 && (!localPresentationBusy || menuEntering);
        public float PresentedVisitResultAlpha => visitResultFadeStart < 0 ? 1 :
            TransitionEase(Time.realtimeSinceStartupAsDouble - visitResultFadeStart, TransitionSeconds(TransitionSettings.menuFade));
        private static float TransitionSeconds(float value) => float.IsNaN(value) || float.IsInfinity(value) ? 0 : Mathf.Max(0, value);
        private static float TransitionEase(double elapsed, float duration) => duration <= 0 ? (elapsed >= 0 ? 1 : 0) : Mathf.SmoothStep(0, 1, Mathf.Clamp01((float)elapsed / duration));

        private void TickLifeTransitions()
        {
            if (!lifePresentationStarted)
            {
                var flow = GetComponentInParent<FlowSceneController>();
                if (flow != null && flow.enabled && (!flow.IsReady || (flow.TransitionPlan != null && !flow.TransitionPlan.EntranceFinished))) return;
                // Styles release their initial temporary textures; warm the map only afterwards.
                if(IsChiefOnboardingPending && title==null)return;
                if(IsChiefOnboardingPending && !EnsureVisitMap())return;
                lifePresentationStarted = true;
                if (currentScreen == PlanScreen.Home) BeginHomePresentation();
                else { PresentedHomeHudAlpha = PresentedHomeBackgroundAlpha = 1; localBlackAlpha = 0; }
            }
            if (homePresentationStart >= 0)
            {
                double elapsed = Time.realtimeSinceStartupAsDouble - homePresentationStart;
                float reveal = postPrologueReveal ? 1 : TransitionSeconds(TransitionSettings.homeBackgroundFadeIn);
                float hold = postPrologueReveal ? 0 : TransitionSeconds(TransitionSettings.homeBackgroundHold);
                float hud = postPrologueReveal ? 0 : TransitionSeconds(TransitionSettings.homeHudFadeIn);
                PresentedHomeBackgroundAlpha = TransitionEase(elapsed, reveal);
                PresentedHomeHudAlpha = TransitionEase(elapsed - reveal - hold, hud);
                localBlackAlpha = 1 - PresentedHomeBackgroundAlpha;
                if (elapsed >= reveal + hold + hud)
                {
                    homePresentationStart = -1; localBlackAlpha = 0; postPrologueReveal=false;
                    // The initial home now leads directly to the visit spotlight after the HUD.
                    if (IsChiefVisitGuidePopupOpen)
                    {
                        lifeRunState.MemoryState.SetGlobalTag(new StableId(ChiefVisitGuideAcknowledgedTag), true, out _);
                        SaveLifeProgress("CHIEF_VISIT_HIGHLIGHT_READY");
                    }
                }
            }
            if (activityPresentationStart >= 0 && Time.realtimeSinceStartupAsDouble - activityPresentationStart >= TransitionSettings.dialogue.EntryDuration)
            {
                activityPresentationStart = -1;
                growthAnimationStart = Time.realtimeSinceStartupAsDouble;
            }
            if (visitResultFadeStart >= 0 && PresentedVisitResultAlpha >= .999f) visitResultFadeStart = -1;
            UpdateGuidePopupReveal();
        }

        private void BeginHomePresentation()
        {
            homePresentationStart = Time.realtimeSinceStartupAsDouble;
            activityPresentationStart = -1;
            PresentedHomeBackgroundAlpha = PresentedHomeHudAlpha = 0;
            localBlackAlpha = 1;
            guidePopupIdentity = null; guidePopupRevealStart = -1;
            chiefGuidePopupStarted = memoryGuidePopupStarted = -1;
        }

        private void UpdateGuidePopupReveal()
        {
            string identity = IsMemoryGuidePopupOpen ? "memory" : IsChiefFirstGuidePopupOpen || IsChiefFreeGuidePopupOpen ? ChiefFirstGuideText : null;
            if (identity != guidePopupIdentity) { guidePopupIdentity = identity; guidePopupRevealStart = -1; }
            if (identity == null || !CanPresentGuide || IsSaveBlocked || IsCoreInputLocked()) return;
            if (guidePopupRevealStart < 0) guidePopupRevealStart = Time.realtimeSinceStartupAsDouble;
            if (Time.realtimeSinceStartupAsDouble - guidePopupRevealStart < TransitionSeconds(TransitionSettings.guidePopupFadeIn)) return;
            if (IsMemoryGuidePopupOpen && memoryGuidePopupStarted < 0) memoryGuidePopupStarted = Time.realtimeSinceStartupAsDouble;
            if (!IsMemoryGuidePopupOpen && chiefGuidePopupStarted < 0) chiefGuidePopupStarted = Time.realtimeSinceStartupAsDouble;
        }
        private float GuidePopupAlpha => guidePopupRevealStart < 0 ? 0 : TransitionEase(Time.realtimeSinceStartupAsDouble - guidePopupRevealStart, TransitionSeconds(TransitionSettings.guidePopupFadeIn));
        private bool IsGuidePopupReady => CanPresentGuide && GuidePopupAlpha >= .999f;

        private void ConfigureLifePresentationLayers()
        {
            float hud = !lifePresentationStarted ? 0 : homePresentationStart >= 0 ? PresentedHomeHudAlpha : 1;
            float content = homePresentationStart >= 0 ? hud : menuPresentationAlpha;
            if (activityPresentationStart >= 0)
            {
                var entry = DialogueScenePresentation.Entry(Time.realtimeSinceStartupAsDouble - activityPresentationStart, TransitionSettings.dialogue);
                hud = content = entry.ContentAlpha;
            }
            if (IsVisitResultPresentation) content = PresentedVisitResultAlpha;
            if(IsOwnedLifeStory)hud=content=1;
            if (sceneUi == null) return;
            sceneUi.BackgroundOpacity = 1;
            sceneUi.HudOpacity = hud; sceneUi.ContentOpacity = content;
            sceneUi.GuideOpacity = CanPresentGuide ? 1 : 0;
            sceneUi.PopupOpacity = CanPresentGuide ? GuidePopupAlpha : 0;
        }

        private void DrawLocalPresentationDim()
        {
            // The activity result is a menu. Its content fades in without a dialogue dim.
        }
        private void DrawLocalPresentationBlack()
        {
            float black = localBlackAlpha;
            if (activityPresentationStart >= 0) black = Mathf.Max(black, DialogueScenePresentation.Entry(Time.realtimeSinceStartupAsDouble - activityPresentationStart, TransitionSettings.dialogue).BlackAlpha);
            if (black > 0) BlackOverlay(black);
        }

        private void StartMenuTransition(Action action, bool crossfade = false)
        { if (!localPresentationBusy) StartCoroutine(MenuTransition(action, crossfade)); }
        private IEnumerator MenuTransition(Action action, bool crossfade)
        {
            localPresentationBusy = true;
            float duration = TransitionSeconds(TransitionSettings.menuFade);
            if (crossfade)
            {
                // Loading the first map must not consume the visible crossfade.
                EnsureVisitMap();
                yield return null;
                sceneUi?.BeginCrossfade(duration);
                action();
                double start = Time.realtimeSinceStartupAsDouble;
                while (Time.realtimeSinceStartupAsDouble - start < duration) yield return null;
            }
            else
            {
                yield return FadeMenu(1, 0, duration);
                action();
                menuEntering = true;
                yield return FadeMenu(0, 1, duration);
            }
            menuPresentationAlpha = 1; menuEntering = false; localPresentationBusy = false;
        }
        private IEnumerator FadeMenu(float from, float to, float seconds)
        {
            double start = Time.realtimeSinceStartupAsDouble;
            menuPresentationAlpha = from;
            while (Time.realtimeSinceStartupAsDouble - start < seconds)
            { menuPresentationAlpha = Mathf.Lerp(from, to, TransitionEase(Time.realtimeSinceStartupAsDouble - start, seconds)); yield return null; }
            menuPresentationAlpha = to;
        }
        private IEnumerator FadeToBlack(float seconds)
        {
            double start = Time.realtimeSinceStartupAsDouble; localBlackAlpha = 0;
            while (Time.realtimeSinceStartupAsDouble - start < seconds)
            { localBlackAlpha = TransitionEase(Time.realtimeSinceStartupAsDouble - start, seconds); yield return null; }
            localBlackAlpha = 1;
            // Submit the fully black outgoing frame before changing content.
            yield return null;
        }
        private void StartActivityTransition(Action action)
        { if (!localPresentationBusy) StartCoroutine(BackgroundTransition(action, TransitionSettings.planFadeOut, false)); }
        private IEnumerator BackgroundTransition(Action action, float fadeOut, bool chief)
        {
            localPresentationBusy = true;
            yield return FadeToBlack(TransitionSeconds(fadeOut));
            action();
            // Media selection runs in the scene's presentation update before its reveal.
            yield return null;
            if(IsBirthdayPresentation)
            {
                localBlackAlpha=0;localPresentationBusy=false;
                activityPresentationStart=homePresentationStart=visitResultFadeStart=-1;
                yield break;
            }
            if(chief) chiefEntryStart = Time.realtimeSinceStartupAsDouble;
            else if(IsVisitPresentation) visitEntryStart = Time.realtimeSinceStartupAsDouble;
            localBlackAlpha = 0; localPresentationBusy = false;
            if(currentScreen == PlanScreen.Home) BeginHomePresentation();
            else if (!chief && !IsVisitPresentation && currentScreen == PlanScreen.Results)
                activityPresentationStart = Time.realtimeSinceStartupAsDouble;
        }
        private void AfterDialogueSceneExit(bool wasChief)
        {
            visitReturnStart = -1;
            if (currentScreen == PlanScreen.Home) BeginHomePresentation();
            else if (!IsVisitPresentation && currentScreen == PlanScreen.Results) activityPresentationStart = Time.realtimeSinceStartupAsDouble;
        }

        private bool NextActivityChangesBackground()
        {
            if (settlement == null || settlement.IsComplete) return false;
            var oldCard = catalog.FindCard(ResultActivityId(resultActivitySlot));
            var next = catalog.FindCard(plan.GetSlot(settlement.NextSlotIndex));
            var flow = GetComponentInParent<FlowSceneController>();
            Sprite Resolve(PlanActivityCard activity, int slotIndex)
            {
                if (activity == null) return null;
                var actor = FlowNpcActor.Find(activity.OwnerNpcId.Value);
                var npc = flow?.npcMedia?.Find(activity.OwnerNpcId.Value);
                var media = Resources.Load<ActivityMediaCatalog>("ActivityPresentationMedia")?.ForMode(PresentationModeForActivity(activity, slotIndex), CurrentDate.Month);
                return media != null ? media : actor?.background != null ? actor.background : actor?.seasons?.ForMonth(CurrentDate.Month) != null ? actor.seasons.ForMonth(CurrentDate.Month) : npc?.seasons?.ForMonth(CurrentDate.Month) != null ? npc.seasons.ForMonth(CurrentDate.Month) : npc?.backgroundSprite != null ? npc.backgroundSprite : flow?.GetComponentInChildren<FlowScenePresentation>(true)?.seasons?.ForMonth(CurrentDate.Month) != null ? flow.GetComponentInChildren<FlowScenePresentation>(true).seasons.ForMonth(CurrentDate.Month) : flow?.GetComponentInChildren<FlowScenePresentation>(true)?.background;
            }
            return Resolve(oldCard, resultActivitySlot) != Resolve(next, settlement.NextSlotIndex);
        }
    }
}
