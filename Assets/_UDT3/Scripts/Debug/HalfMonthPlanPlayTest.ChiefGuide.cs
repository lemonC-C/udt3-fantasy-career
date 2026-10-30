using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.Core;
using UDT3.UI;

namespace UDT3.DebugTools
{
    public sealed partial class HalfMonthPlanPlayTest
    {
        public const string ChiefVisitGuideAcknowledgedTag = "TAG_UI_CHIEF_ONBOARDING_VISIT_GUIDE_ACKNOWLEDGED";
        public const string ChiefOnboardingV2CompleteTag = "TAG_FLOW_CHIEF_ONBOARDING_V2_COMPLETED";
        public const string ChiefSelfPreparationTag = "TAG_FLOW_CHIEF_ONBOARDING_SELF_PREPARATION";
        public const string ChiefFirstGuideAcknowledgedTag = "TAG_UI_CHIEF_FIRST_GUIDE_ACKNOWLEDGED";
        public const string ChiefFirstGuideCompleteTag = "TAG_UI_CHIEF_FIRST_GUIDE_COMPLETED";
        public const string ChiefScheduleGuideStartedTag = "TAG_UI_CHIEF_SCHEDULE_GUIDE_V3_STARTED";
        public const string ChiefSecondGuideAcknowledgedTag = "TAG_UI_CHIEF_SECOND_GUIDE_ACKNOWLEDGED";
        public const string ChiefSecondGuideCompleteTag = "TAG_UI_CHIEF_SECOND_GUIDE_COMPLETED";
        public const string ChiefFreeGuideAcknowledgedTag = "TAG_UI_CHIEF_FREE_SLOTS_ACKNOWLEDGED";

        private GUIStyle chiefGuideOutlineStyle;
        private Texture2D chiefGuideOutlineTexture;
        private double chiefGuidePopupStarted = -1;
        private readonly List<Rect> chiefGuideButtons = new List<Rect>();
        private readonly List<Rect> chiefGuideWindows = new List<Rect>();
        private readonly List<Rect> chiefGuidePulses = new List<Rect>();
        public IReadOnlyList<Rect> ChiefGuideHighlightRects => chiefGuideWindows;
        public double ChiefGuidePopupStarted => chiefGuidePopupStarted;

        // Existing completed V2 guides retain their established free planning flow.
        public bool IsChiefFirstGuidePending => !IsChiefOnboardingPending &&
            ChiefGuideHasTag(ChiefOnboardingCompleteTag) && ChiefGuideHasTag(ChiefOnboardingV2CompleteTag) &&
            !ChiefGuideHasTag(ChiefFirstGuideCompleteTag);
        public bool IsChiefSecondGuidePending => !IsChiefOnboardingPending &&
            ChiefGuideHasTag(ChiefScheduleGuideStartedTag) && ChiefGuideHasTag(ChiefFirstGuideCompleteTag) &&
            !ChiefGuideHasTag(ChiefSecondGuideCompleteTag);
        public bool IsChiefGuidedSelectionPending => IsChiefFirstGuidePending || IsChiefSecondGuidePending || IsWorkGuidePending || IsLearnGuidePending;
        public bool IsChiefFreeGuidePopupOpen => !chiefExitPending && !IsChiefOnboardingPending &&
            ((ChiefGuideHasTag(ChiefScheduleGuideStartedTag) && ChiefGuideHasTag(ChiefSecondGuideCompleteTag) &&
            !ChiefGuideHasTag(ChiefFreeGuideAcknowledgedTag)) || IsEconomyFreePopupOpen);
        public bool IsChiefVisitGuidePopupOpen => IsChiefOnboardingPending && chiefNodeId==null && !chiefVisitPicker &&
            !ChiefGuideHasTag(ChiefVisitGuideAcknowledgedTag);
        public bool IsChiefFirstGuidePopupOpen => IsChiefVisitGuidePopupOpen || (IsChiefGuidedSelectionPending && !chiefExitPending &&
            (!ChiefGuideHasTag(ActiveChiefGuideAcknowledgement) || IsLessonGrantPopupOpen));
        public bool IsChiefScheduleGuideBlocking => IsChiefGuidedSelectionPending || IsChiefFreeGuidePopupOpen;
        public bool IsChiefGuideInputLocked => IsChiefOnboardingPending || IsChiefScheduleGuideBlocking || IsMemoryGuidePending;
        public int ChiefGuideSlotIndex => ChiefGuideStartsFromHome ? 0 : 1;
        public string ChiefFirstGuideModeId => ChiefGuideHasTag(ChiefSelfPreparationTag) ? "TRAIN_SELF" : "VISIT";
        public string ChiefActiveGuideModeId => IsWorkGuidePending ? EconomyGuide.workModeId :
            IsLearnGuidePending ? EconomyGuide.learnModeId : IsChiefSecondGuidePending
            ? (ChiefFirstGuideModeId == "VISIT" ? "TRAIN_SELF" : "VISIT") : ChiefFirstGuideModeId;

        [Serializable] private sealed class ChiefGuideContent
        {
            public ChiefGuideLine[] firstActivityGuides;
            public string freeActivityGuide, chiefVisitGuide;
        }
        [Serializable] private sealed class ChiefGuideLine { public string modeId, text; }
        [NonSerialized] private ChiefGuideContent chiefGuideContent;
        public string ChiefFirstGuideText
        {
            get
            {
                if(IsLessonGrantPopupOpen) return EconomyGuide.lessonGoldText;
                if(IsEconomyFreePopupOpen) return EconomyGuide.freeActivityGuide;
                if(IsWorkGuidePending) return EconomyGuide.workGuideText;
                if(IsLearnGuidePending) return EconomyGuide.learnGuideText;
                if (chiefGuideContent == null)
                {
                    var source = Resources.Load<TextAsset>("FlowOnboarding/ChiefOnboarding");
                    if (source == null) throw new InvalidOperationException("첫 활동 안내 원고가 없습니다.");
                    chiefGuideContent = JsonUtility.FromJson<ChiefGuideContent>(source.text);
                }
                if(IsChiefVisitGuidePopupOpen)
                {
                    if(string.IsNullOrWhiteSpace(chiefGuideContent.chiefVisitGuide))throw new InvalidOperationException("촌장 첫 방문 안내 원고가 없습니다.");
                    return chiefGuideContent.chiefVisitGuide;
                }
                if (IsChiefFreeGuidePopupOpen)
                {
                    if (string.IsNullOrWhiteSpace(chiefGuideContent.freeActivityGuide))
                        throw new InvalidOperationException("자유 활동 안내 원고가 없습니다.");
                    return chiefGuideContent.freeActivityGuide;
                }
                var line = chiefGuideContent?.firstActivityGuides == null ? null :
                    Array.Find(chiefGuideContent.firstActivityGuides, x => x.modeId == ChiefActiveGuideModeId);
                if (line == null || string.IsNullOrWhiteSpace(line.text))
                    throw new InvalidOperationException("첫 활동 안내 문구를 확인해 주세요.");
                return line.text;
            }
        }

        private bool ChiefGuideHasTag(string tag) => lifeRunState?.MemoryState?.ContainsGlobalTag(tag) ?? false;
        public bool IsChiefGuidedSlotLocked(int index) =>
            (HalfMonthOffset == 0 && ChiefGuideHasTag(ChiefScheduleGuideStartedTag) &&
            ((index == 0 && ChiefGuideHasTag(ChiefFirstGuideCompleteTag)) ||
             (index == 1 && ChiefGuideHasTag(ChiefSecondGuideCompleteTag)))) ||
            (ChiefGuideHasTag(EconomyPlanTagPrefix + HalfMonthOffset) &&
             ((index == 0 && ChiefGuideHasTag(WorkGuideCompletedTag)) ||
              (index == 1 && ChiefGuideHasTag(LearnGuideCompletedTag))));

        public bool AcknowledgeChiefFirstGuide()
        {
            if ((!IsChiefFirstGuidePopupOpen && !IsChiefFreeGuidePopupOpen) || IsSaveBlocked ||
                IsCoreInputLocked() || plan == null || plan.IsConfirmed || settlement != null) return false;
            string tag = IsChiefVisitGuidePopupOpen ? ChiefVisitGuideAcknowledgedTag :
                IsLessonGrantPopupOpen ? LessonGrantAcknowledgedTag :
                IsEconomyFreePopupOpen ? EconomyFreeAcknowledgedTag :
                IsChiefFreeGuidePopupOpen ? ChiefFreeGuideAcknowledgedTag : ActiveChiefGuideAcknowledgement;
            lifeRunState.MemoryState.SetGlobalTag(new StableId(tag), true, out _);
            chiefGuidePopupStarted = -1;
            return SaveLifeProgress("CHIEF_GUIDE_POPUP_DISMISSED");
        }

        // Called after TrySetSlot, before its single disk write: receipt and draft commit together.
        private bool CompleteChiefFirstGuide()
        {
            if (!IsChiefGuidedSelectionPending) return true;
            if (IsSaveBlocked || IsCoreInputLocked() || IsChiefFirstGuidePopupOpen ||
                currentScreen != PlanScreen.ActivityKinds || !activityPopupOpen ||
                selectedSlot != ChiefGuideSlotIndex || selectedModeId != ChiefActiveGuideModeId) return false;
            string tag = ActiveChiefGuideCompletion;
            if(IsWorkGuidePending) lifeRunState.MemoryState.SetGlobalTag(new StableId(EconomyPlanTagPrefix + HalfMonthOffset),true,out _);
            lifeRunState.MemoryState.SetGlobalTag(new StableId(tag), true, out _);
            chiefGuidePopupStarted = -1;
            return true;
        }

        private void RestoreChiefFirstGuidePresentation()
        {
            // Enrol unfinished V3 starts at the first two half-months, without relocking later or confirmed second-half saves.
            if(!IsSaveBlocked && !IsCoreInputLocked() && ChiefGuideHasTag(ChiefScheduleGuideStartedTag) &&
                HalfMonthOffset <= 1 && (HalfMonthOffset == 0 || (plan != null && !plan.IsConfirmed && settlement == null)))
                lifeRunState.MemoryState.SetGlobalTag(new StableId(EconomyGuideEligibleTag),true,out _);
            if (!IsChiefScheduleGuideBlocking || IsSaveBlocked || IsCoreInputLocked() || chiefExitPending ||
                plan == null || plan.IsConfirmed || settlement != null) return;
            // Unfinished older guides can use the new navigation; completed guides are never relocked.
            if (!ChiefGuideHasTag(ChiefScheduleGuideStartedTag) && IsChiefFirstGuidePending)
                lifeRunState.MemoryState.SetGlobalTag(new StableId(ChiefScheduleGuideStartedTag), true, out _);
            if(HalfMonthOffset == 0 && IsChiefFirstGuidePending)
                lifeRunState.MemoryState.SetGlobalTag(new StableId(EconomyGuideEligibleTag),true,out _);
            bool restoreGrant = IsLessonGrantPopupOpen;
            activityPopupOpen = false;
            selectedSlot = ChiefGuideSlotIndex;
            selectedModeId = ChiefActiveGuideModeId;
            popupPage = 0;
            chiefGuidePopupStarted = -1;
            feedback = "";
            ShowScreen(restoreGrant ? PlanScreen.ActivityKinds : ChiefGuideStartsFromHome ? PlanScreen.Home : PlanScreen.Calendar);
            if(restoreGrant) { activityPopupOpen=true; selectedModeId=EconomyGuide.learnModeId; }
        }

        private void TickChiefGuidePopup()
        {
            // A notice owns the foreground; do not expire an unseen guide behind it.
            if (ShouldPresentTrustNotice) { chiefGuidePopupStarted = -1; return; }
            TickMemoryGuidePopup();
            if ((!IsChiefFirstGuidePopupOpen && !IsChiefFreeGuidePopupOpen) || chiefGuidePopupStarted < 0 ||
                IsSaveBlocked || IsCoreInputLocked() || IsScreenTransitioning) return;
            if (Time.realtimeSinceStartupAsDouble - chiefGuidePopupStarted >= 5)
                AcknowledgeChiefFirstGuide();
        }

        private void BeginChiefGuideFrame()
        {
            chiefGuideButtons.Clear(); chiefGuideWindows.Clear(); chiefGuidePulses.Clear();
            chiefMapSilhouettes.Clear();
        }

        private void RegisterChiefGuideTarget(Rect area, bool pulse = true, bool window = true)
        {
            if (!IsChiefGuideInputLocked) return;
            chiefGuideButtons.Add(area);
            if (window) chiefGuideWindows.Add(area);
            if (pulse) chiefGuidePulses.Add(area);
        }

        private bool ChiefGuideAllowsButton(Rect area, string caller)
        {
            // The active notice replaces guide input until its acknowledgement is saved.
            if (ShouldPresentTrustNotice) return caller == nameof(DrawTrustNotices);
            if(!string.IsNullOrEmpty(demoVisitConfirmation))return caller==nameof(DrawDemoFeedbackOverlays);
            if(IsMemoryGuidePending){
                if(IsMemoryGuidePopupOpen)return caller==nameof(DrawMemoryGuidePopup);
                return chiefGuideButtons.Exists(x=>x==area);
            }
            if (IsChiefDialogueScene || chiefExitPending) return true;
            if (!IsChiefGuideInputLocked) return true;
            if (IsChiefFirstGuidePopupOpen || IsChiefFreeGuidePopupOpen)
                return caller == nameof(DrawChiefFirstGuidePopup);
            return chiefGuideButtons.Exists(x => x == area);
        }

        private void DrawChiefFirstGuidePopup()
        {
            if ((!IsChiefFirstGuidePopupOpen && !IsChiefFreeGuidePopupOpen) || IsSaveBlocked) return;
            if (!CanPresentGuide) return;
            Color previous = GUI.color;
            bool previousEnabled = GUI.enabled;
            GUI.enabled = previousEnabled && !IsScreenTransitioning && IsGuidePopupReady;
            GUI.color = new Color(1, 1, 1, 0);
            float scale = Mathf.Max(.01f, viewScale);
            var screen = new Rect(-viewOrigin.x / scale, -viewOrigin.y / scale,
                Screen.width / scale, Screen.height / scale);
            if (Button(screen, "", GUIStyle.none, nameof(DrawChiefFirstGuidePopup)))
                QueueView(() => AcknowledgeChiefFirstGuide(), false);
            GUI.color = Color.white;
            float width = Mathf.Min(620, viewWidth - 48);
            Rect panel = new Rect((viewWidth - width) * .5f, (viewHeight - 60) * .5f, width, 60);
            var textStyle = new GUIStyle(DialogueVisuals.TextStyle(centeredBody)) { fontSize = 20, wordWrap = false };
            if (SceneUiRenderer.Current != null)
            {
                using (SceneUiRenderer.Current.PanelScope(panel, DialogueVisuals.Surface, "ChiefGuideToast"))
                    Label(Inset(panel, 12), ChiefFirstGuideText, textStyle, "ChiefGuideToastText");
            }
            else
            {
                Box(panel, DialogueVisuals.Surface, "ChiefGuideToast");
                Label(Inset(panel, 12), ChiefFirstGuideText, textStyle, "ChiefGuideToastText");
            }
            GUI.enabled = previousEnabled;
            GUI.color = previous;
        }

        private void DrawChiefGuidePresentation()
        {
            if (!CanPresentGuide || !IsChiefGuideInputLocked || IsSaveBlocked || IsChiefDialogueScene || chiefExitPending) return;
            if(IsMemoryGuidePopupOpen){DrawMemoryGuidePopup();return;}
            // The card canvas is above the legacy renderer; its own overlay covers both cards and footer.
            if(IsMemoryGuidePending && currentScreen==PlanScreen.MemoryCards)return;
            if (IsChiefFirstGuidePopupOpen || IsChiefFreeGuidePopupOpen)
            {
                DrawChiefFirstGuidePopup();
                return;
            }
            // Subtract all permitted areas from one screen dim, without intercepting their input.
            float scale = Mathf.Max(.01f, viewScale);
            var screen = new Rect(-viewOrigin.x / scale, -viewOrigin.y / scale,
                Screen.width / scale, Screen.height / scale);
            var shadows = new List<Rect> { screen };
            var windows=chiefMapSilhouettes.Count > 0 ? new List<Rect>() : new List<Rect>(chiefGuideWindows);
            foreach (Rect window in windows)
            {
                Rect hole = new Rect(window.x - 3, window.y - 3, window.width + 6, window.height + 6);
                var next = new List<Rect>();
                foreach (Rect shadow in shadows)
                {
                    float left = Mathf.Max(shadow.xMin, hole.xMin), right = Mathf.Min(shadow.xMax, hole.xMax);
                    float top = Mathf.Max(shadow.yMin, hole.yMin), bottom = Mathf.Min(shadow.yMax, hole.yMax);
                    if (left >= right || top >= bottom) { next.Add(shadow); continue; }
                    if (top > shadow.yMin) next.Add(new Rect(shadow.x, shadow.y, shadow.width, top - shadow.y));
                    if (bottom < shadow.yMax) next.Add(new Rect(shadow.x, bottom, shadow.width, shadow.yMax - bottom));
                    if (left > shadow.xMin) next.Add(new Rect(shadow.x, top, left - shadow.x, bottom - top));
                    if (right < shadow.xMax) next.Add(new Rect(right, top, shadow.xMax - right, bottom - top));
                }
                shadows = next;
            }
            Color previous = GUI.color;
            GUI.color = new Color(0, 0, 0, .70f);
            foreach (Rect shadow in shadows)
                SceneUiDrawing.DrawTexture(shadow, Texture2D.whiteTexture, ScaleMode.StretchToFill, "ChiefGuideSpotlightDim");
            GUI.color = previous;
            DrawChiefMapSilhouettes();
            EnsureChiefGuideOutline();
            float pulse = .5f + .5f * Mathf.Sin((float)Time.realtimeSinceStartupAsDouble * 3.2f);
            foreach (Rect area in chiefGuidePulses)
            {
                float margin = 4 + pulse * 3;
                GUI.color = new Color(1, 1, 1, .65f + pulse * .35f);
                Box(new Rect(area.x - margin, area.y - margin, area.width + margin * 2, area.height + margin * 2),
                    chiefGuideOutlineStyle, "ChiefGuideNeonPulse");
            }
            GUI.color = previous;
        }

        private void DrawChiefGuideHighlight(Rect area, string modeId)
        {
            if (IsChiefGuidedSelectionPending && !IsChiefFirstGuidePopupOpen && modeId == ChiefActiveGuideModeId)
                RegisterChiefGuideTarget(area);
        }

        private void EnsureChiefGuideOutline()
        {
            if (chiefGuideOutlineTexture != null && chiefGuideOutlineStyle != null) return;
            const int size = 64;
            var pixels = new Color[size * size];
            Color ink = new Color(1, .88f, .14f, 1);
            for (int y = 0; y < size; y++) for (int x = 0; x < size; x++)
            {
                float px = x + .5f, py = y + .5f;
                float dx = Mathf.Max(16 - px, Mathf.Max(px - 48, 0));
                float dy = Mathf.Max(16 - py, Mathf.Max(py - 48, 0));
                bool outer = dx * dx + dy * dy <= 16 * 16;
                bool inner = px >= 3 && px <= 61 && py >= 3 && py <= 61 && dx * dx + dy * dy < 13 * 13;
                pixels[y * size + x] = outer && !inner ? ink : Color.clear;
            }
            chiefGuideOutlineTexture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            { name = "Chief Guide Yellow Neon", filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            chiefGuideOutlineTexture.SetPixels(pixels);
            chiefGuideOutlineTexture.Apply();
            presentationTextures.Add(chiefGuideOutlineTexture);
            chiefGuideOutlineStyle = new GUIStyle { border = new RectOffset(16, 16, 16, 16) };
            chiefGuideOutlineStyle.normal.background = chiefGuideOutlineTexture;
        }
    }
}
