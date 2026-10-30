using System;
using UnityEngine;
using UDT3.Core;
using UDT3.UI;

namespace UDT3.DebugTools
{
    public sealed partial class HalfMonthPlanPlayTest
    {
        public const string ChiefOnboardingV2CompleteTag = "TAG_FLOW_CHIEF_ONBOARDING_V2_COMPLETED";
        public const string ChiefSelfPreparationTag = "TAG_FLOW_CHIEF_ONBOARDING_SELF_PREPARATION";
        public const string ChiefFirstGuideAcknowledgedTag = "TAG_UI_CHIEF_FIRST_GUIDE_ACKNOWLEDGED";
        public const string ChiefFirstGuideCompleteTag = "TAG_UI_CHIEF_FIRST_GUIDE_COMPLETED";

        private GUIStyle chiefGuideOutlineStyle;
        private Texture2D chiefGuideOutlineTexture;

        // Older completed saves have no V2 receipt and keep their established free planning flow.
        public bool IsChiefFirstGuidePending => !IsChiefOnboardingPending &&
            ChiefGuideHasTag(ChiefOnboardingCompleteTag) && ChiefGuideHasTag(ChiefOnboardingV2CompleteTag) &&
            !ChiefGuideHasTag(ChiefFirstGuideCompleteTag);
        public bool IsChiefFirstGuidePopupOpen => IsChiefFirstGuidePending && !chiefExitPending &&
            !ChiefGuideHasTag(ChiefFirstGuideAcknowledgedTag);
        public string ChiefFirstGuideModeId => ChiefGuideHasTag(ChiefSelfPreparationTag) ? "TRAIN_SELF" : "VISIT";
        [Serializable] private sealed class ChiefGuideContent {public ChiefGuideLine[] firstActivityGuides;}
        [Serializable] private sealed class ChiefGuideLine {public string modeId,text;}
        private ChiefGuideContent chiefGuideContent;
        public string ChiefFirstGuideText {
            get {
                if(chiefGuideContent==null){var source=Resources.Load<TextAsset>("FlowOnboarding/ChiefOnboarding");
                    if(source==null)throw new InvalidOperationException("첫 활동 안내 원고가 없습니다.");
                    chiefGuideContent=JsonUtility.FromJson<ChiefGuideContent>(source.text);
                }
                var line=chiefGuideContent?.firstActivityGuides==null?null:Array.Find(chiefGuideContent.firstActivityGuides,x=>x.modeId==ChiefFirstGuideModeId);
                if(line==null||string.IsNullOrWhiteSpace(line.text))throw new InvalidOperationException("첫 활동 안내 문구를 확인해 주세요.");
                return line.text;
            }
        }

        private bool ChiefGuideHasTag(string tag) => lifeRunState?.MemoryState?.ContainsGlobalTag(tag) ?? false;

        public bool AcknowledgeChiefFirstGuide()
        {
            if (!IsChiefFirstGuidePopupOpen || IsSaveBlocked || IsCoreInputLocked() || plan == null ||
                plan.IsConfirmed || settlement != null) return false;
            lifeRunState.MemoryState.SetGlobalTag(new StableId(ChiefFirstGuideAcknowledgedTag), true, out _);
            OpenChiefFirstGuideKinds();
            // Keep the pending receipt in memory when disk saving fails. The existing save gate
            // blocks all inputs; its retry writes both the receipt and the unchanged plan snapshot.
            return SaveLifeProgress("CHIEF_FIRST_GUIDE_ACKNOWLEDGED");
        }

        private bool CompleteChiefFirstGuide()
        {
            if (IsSaveBlocked || IsCoreInputLocked()) return false;
            if (!IsChiefFirstGuidePending) return true;
            if (!ChiefGuideHasTag(ChiefFirstGuideAcknowledgedTag) || currentScreen != PlanScreen.ActivityKinds ||
                !activityPopupOpen || !string.Equals(selectedModeId, ChiefFirstGuideModeId, StringComparison.Ordinal))
                return false;
            lifeRunState.MemoryState.SetGlobalTag(new StableId(ChiefFirstGuideCompleteTag), true, out _);
            return SaveLifeProgress("CHIEF_FIRST_GUIDE_COMPLETED");
        }

        // Call once after restoring a life save. Acknowledgement is saved, navigation is rebuilt.
        private void RestoreChiefFirstGuidePresentation()
        {
            if (!IsChiefFirstGuidePending ||
                IsSaveBlocked || IsCoreInputLocked() || chiefExitPending || plan == null ||
                plan.IsConfirmed || settlement != null) return;
            OpenChiefFirstGuideKinds();
        }

        private void OpenChiefFirstGuideKinds()
        {
            activityPopupOpen = false;
            selectedSlot = 0;
            for (int i = 0; i < plan.SlotCount; i++)
                if (string.IsNullOrEmpty(plan.GetSlot(i))) { selectedSlot = i; break; }
            selectedModeId = ChiefFirstGuideModeId;
            popupPage = 0;
            feedback = "";
            ShowScreen(PlanScreen.ActivityKinds);
        }

        private void DrawChiefFirstGuidePopup()
        {
            if (!IsChiefFirstGuidePopupOpen || IsSaveBlocked) return;
            Color previous = GUI.color;
            bool previousEnabled = GUI.enabled;
            GUI.color = new Color(0, 0, 0, .28f);
            SceneUiDrawing.DrawTexture(new Rect(0, 0, viewWidth, viewHeight), Texture2D.whiteTexture,
                ScaleMode.StretchToFill, "DrawChiefGuideDim");
            GUI.color = Color.white;
            GUI.enabled = previousEnabled && !IsScreenTransitioning;
            float width = Mathf.Min(520, Mathf.Max(240, viewWidth - 48));
            float height = Mathf.Min(208, Mathf.Max(150, viewHeight - 48));
            Rect panel = new Rect((viewWidth - width) * .5f, (viewHeight - height) * .5f, width, height);
            Box(panel, card);
            var instruction = new GUIStyle(centeredBody) { fontSize = 20, wordWrap = true };
            Label(new Rect(panel.x + 24, panel.y + 24, panel.width - 48, panel.height - 94),
                ChiefFirstGuideText, instruction);
            float buttonWidth = Mathf.Min(168, panel.width - 48);
            if (Button(new Rect(panel.center.x - buttonWidth * .5f, panel.yMax - 58, buttonWidth, 40),
                "확인", primaryButton)) QueueView(() => AcknowledgeChiefFirstGuide(), false);
            GUI.enabled = previousEnabled;
            GUI.color = previous;
        }

        private void DrawChiefGuideHighlight(Rect area, string modeId)
        {
            if (!IsChiefFirstGuidePending || IsChiefFirstGuidePopupOpen || modeId != ChiefFirstGuideModeId) return;
            EnsureChiefGuideOutline();
            float pulse = .5f + .5f * Mathf.Sin((float)Time.realtimeSinceStartupAsDouble * 3.2f);
            float margin = 4 + pulse * 2;
            Color previous = GUI.color;
            GUI.color = new Color(1, 1, 1, .62f + pulse * .32f);
            Box(new Rect(area.x - margin, area.y - margin, area.width + margin * 2, area.height + margin * 2),
                chiefGuideOutlineStyle);
            GUI.color = previous;
        }

        private void EnsureChiefGuideOutline()
        {
            if (chiefGuideOutlineTexture != null && chiefGuideOutlineStyle != null) return;
            const int size = 64;
            var pixels = new Color[size * size];
            Color ink = new Color(.28f, .54f, .42f, 1);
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
            { name = "Chief First Guide Outline", filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            chiefGuideOutlineTexture.SetPixels(pixels);
            chiefGuideOutlineTexture.Apply();
            presentationTextures.Add(chiefGuideOutlineTexture);
            chiefGuideOutlineStyle = new GUIStyle { border = new RectOffset(16, 16, 16, 16) };
            chiefGuideOutlineStyle.normal.background = chiefGuideOutlineTexture;
        }
    }
}
