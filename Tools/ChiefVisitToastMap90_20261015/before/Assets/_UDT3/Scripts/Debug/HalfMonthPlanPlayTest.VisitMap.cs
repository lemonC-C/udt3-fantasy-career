using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UDT3.Core;
using UDT3.UI;

namespace UDT3.DebugTools
{
    public sealed partial class HalfMonthPlanPlayTest
    {
        [Serializable] private sealed class VisitMapPixelRect
        {
            public float x, y, width, height;
            public Rect Value => new Rect(x, y, width, height);
        }
        [Serializable] private sealed class VisitMapLocation
        {
            public string activityId, imageResource;
            public VisitMapPixelRect rect, hitRect, imageRect;
            [NonSerialized] public Sprite detail;
        }
        [Serializable] private sealed class VisitMapDecoration
        {
            public string imageResource;
            public VisitMapPixelRect rect, imageRect;
            [NonSerialized] public Sprite detail;
        }
        [Serializable] private sealed class VisitMapContent
        {
            public string baseResource, foregroundResource;
            public string wideBaseResource;
            public float wideBaseOffsetX;
            public float sourceWidth, sourceHeight;
            public VisitMapLocation[] locations;
            public VisitMapDecoration[] decorations;
        }

        private VisitMapContent visitMapContent;
        private Sprite visitMapBase;
        private Sprite visitMapWideBase;
        private readonly List<Sprite> visitMapOwnedSprites = new List<Sprite>();
        private readonly Dictionary<string, Rect> visitMapLocationImageRects = new Dictionary<string, Rect>(StringComparer.Ordinal);
        private readonly List<Rect> visitMapDecorationImageRects = new List<Rect>();
        private readonly Dictionary<string, Rect> visitMapHotspotRects = new Dictionary<string, Rect>(StringComparer.Ordinal);
        private readonly Dictionary<string, Rect> visitMapLogicalHotspots = new Dictionary<string, Rect>(StringComparer.Ordinal);
        private readonly Dictionary<string, VisitMapPointerFeedback> visitMapPointerControls = new Dictionary<string, VisitMapPointerFeedback>(StringComparer.Ordinal);
        private string visitMapError, visitMapHoveredId = "", visitMapFocusedId = "", visitMapArmedId = "", visitMapZoomId = "";
        private string visitMapPressedControlId = "", visitMapPressedTargetId = "", visitMapReleasedControlId = "", visitMapReleasedTargetId = "";
        private float visitMapZoomAmount;
        private int visitMapAnimationFrame = -1;
        private bool visitMapLoadAttempted, visitMapWasVisible;
        private GUIStyle visitMapInvisibleButton;
        private Texture2D visitMapPaper;
        private Rect visitMapLogicalBounds;

        public bool IsVisitMapLoaded => visitMapContent != null && visitMapBase != null &&
            Array.TrueForAll(visitMapContent.locations, location => location != null && location.detail != null) &&
            Array.TrueForAll(visitMapContent.decorations, decoration => decoration != null && decoration.detail != null);
        public string VisitMapFocusedActivityId => visitMapFocusedId;
        public string VisitMapArmedActivityId => visitMapArmedId;
        public Rect VisitMapBounds { get; private set; }
        public Rect VisitMapViewportBounds { get; private set; }
        public Rect VisitMapFocusedRect { get; private set; }
        public IReadOnlyDictionary<string, Rect> VisitMapHotspotRects => visitMapHotspotRects;
        public IReadOnlyDictionary<string, Rect> VisitMapLocationImageRects => visitMapLocationImageRects;
        public IReadOnlyList<Rect> VisitMapDecorationImageRects => visitMapDecorationImageRects;
        public int VisitMapSelectionCount { get; private set; }

        private void ResetVisitMapFocus()
        {
            visitMapHoveredId = visitMapFocusedId = visitMapArmedId = visitMapZoomId = "";
            visitMapPressedControlId = visitMapPressedTargetId = visitMapReleasedControlId = visitMapReleasedTargetId = "";
            visitMapZoomAmount = 0;
            visitMapWasVisible = false;
            visitMapAnimationFrame = -1;
            visitMapPointerControls.Clear();
            visitMapHotspotRects.Clear();
            visitMapLocationImageRects.Clear();
            visitMapDecorationImageRects.Clear();
            visitMapLogicalHotspots.Clear();
            VisitMapBounds = VisitMapViewportBounds = VisitMapFocusedRect = default;
        }

        private bool EnsureVisitMap()
        {
            if (visitMapLoadAttempted) return IsVisitMapLoaded;
            visitMapLoadAttempted = true;
            try
            {
                var asset = Resources.Load<TextAsset>("VisitMap/Locations");
                if (asset == null) throw new InvalidOperationException("방문 지도 위치 자료가 없습니다.");
                var content = JsonUtility.FromJson<VisitMapContent>(asset.text);
                if (content == null || content.sourceWidth <= 0 || content.sourceHeight <= 0 ||
                    float.IsNaN(content.sourceWidth) || float.IsNaN(content.sourceHeight) ||
                    float.IsInfinity(content.sourceWidth) || float.IsInfinity(content.sourceHeight) || content.locations == null)
                    throw new InvalidOperationException("방문 지도 위치 자료를 확인해 주세요.");
                var ids = new HashSet<string>(StringComparer.Ordinal);
                foreach (var location in content.locations)
                {
                    var activity = location == null ? null : catalog.FindCard(location.activityId);
                    if (activity == null || activity.ModeId.Value != "VISIT" || !ids.Add(location.activityId) ||
                        string.IsNullOrWhiteSpace(location.imageResource) ||
                        !IsValidVisitMapRect(location.rect, content) || !IsValidVisitMapRect(location.hitRect, content) ||
                        (location.imageRect != null && !IsValidVisitMapRect(location.imageRect, content)))
                        throw new InvalidOperationException("방문 지도와 기존 장소 연결을 확인해 주세요.");
                }
                foreach (var activity in catalog.Cards)
                    if (activity.ModeId.Value == "VISIT" && !ids.Contains(activity.ActivityId.Value))
                        throw new InvalidOperationException("방문 지도에서 기존 장소가 빠졌습니다.");
                content.decorations = content.decorations ?? Array.Empty<VisitMapDecoration>();
                foreach (var decoration in content.decorations)
                    if (decoration == null || string.IsNullOrWhiteSpace(decoration.imageResource) ||
                        !IsValidVisitMapRect(decoration.rect, content) ||
                        (decoration.imageRect != null && !IsValidVisitMapRect(decoration.imageRect, content)))
                        throw new InvalidOperationException("방문 지도 장식의 이미지 위치를 확인해 주세요.");
                visitMapBase = LoadVisitMapSprite(content.baseResource, null, content);
                if (visitMapBase == null) throw new InvalidOperationException("방문 지도 배경 이미지가 없습니다.");
                if (!string.IsNullOrEmpty(content.wideBaseResource))
                {
                    visitMapWideBase = LoadVisitMapSprite(content.wideBaseResource, null, content);
                    if (visitMapWideBase == null) throw new InvalidOperationException("방문 지도 와이드 배경 이미지가 없습니다.");
                }
                foreach (var location in content.locations)
                {
                    location.detail = LoadVisitMapSprite(location.imageResource, location.imageRect, content);
                    if (location.detail == null)
                        throw new InvalidOperationException("방문 장소 이미지가 없습니다: " + location.activityId);
                }
                foreach (var decoration in content.decorations)
                {
                    decoration.detail = LoadVisitMapSprite(decoration.imageResource, decoration.imageRect, content);
                    if (decoration.detail == null) throw new InvalidOperationException("방문 지도 장식 이미지가 없습니다.");
                }
                // Publish the content only after every existing visit and its individual image is ready.
                visitMapContent = content;
                return true;
            }
            catch (Exception exception)
            {
                visitMapError = exception.Message;
                ReleaseVisitMapSprites();
                visitMapBase = null;
                visitMapContent = null;
                Debug.LogError("[UDT3] Visit Map: " + exception.Message, this);
                return false;
            }
        }

        private static bool IsValidVisitMapRect(VisitMapPixelRect rect, VisitMapContent content) => rect != null &&
            !float.IsNaN(rect.x) && !float.IsNaN(rect.y) && !float.IsNaN(rect.width) && !float.IsNaN(rect.height) &&
            !float.IsInfinity(rect.x) && !float.IsInfinity(rect.y) && !float.IsInfinity(rect.width) && !float.IsInfinity(rect.height) &&
            rect.x >= 0 && rect.y >= 0 && rect.width > 0 && rect.height > 0 &&
            rect.x + rect.width <= content.sourceWidth && rect.y + rect.height <= content.sourceHeight;

        private Sprite LoadVisitMapSprite(string resource, VisitMapPixelRect imageRect, VisitMapContent content)
        {
            if (string.IsNullOrWhiteSpace(resource)) return null;
            var texture = Resources.Load<Texture2D>(resource);
            if (texture == null) texture = Resources.Load<Sprite>(resource)?.texture;
            if (texture == null) return null;
            Rect textureRegion = new Rect(0, 0, texture.width, texture.height);
            if (imageRect != null)
            {
                // Owner exports keep the original full canvas. Crop only the runtime Sprite, never the PNG.
                Rect region = imageRect.Value;
                float sx = texture.width / content.sourceWidth, sy = texture.height / content.sourceHeight;
                textureRegion = Rect.MinMaxRect(
                    Mathf.Clamp(region.xMin*sx, 0, texture.width),
                    Mathf.Clamp(texture.height-region.yMax*sy, 0, texture.height),
                    Mathf.Clamp(region.xMax*sx, 0, texture.width),
                    Mathf.Clamp(texture.height-region.yMin*sy, 0, texture.height));
            }
            var sprite = Sprite.Create(texture, textureRegion,
                new Vector2(.5f, .5f), 100, 0, SpriteMeshType.FullRect);
            sprite.hideFlags = HideFlags.DontSave;
            visitMapOwnedSprites.Add(sprite);
            return sprite;
        }

        private Rect VisitMapRect(Rect source) => new Rect(
            visitMapLogicalBounds.x + source.x / visitMapContent.sourceWidth * visitMapLogicalBounds.width,
            visitMapLogicalBounds.y + source.y / visitMapContent.sourceHeight * visitMapLogicalBounds.height,
            source.width / visitMapContent.sourceWidth * visitMapLogicalBounds.width,
            source.height / visitMapContent.sourceHeight * visitMapLogicalBounds.height);

        private bool CanChooseVisitMapLocation(string activityId)
        {
            if (IsChiefFirstGuidePopupOpen || IsChiefFreeGuidePopupOpen) return false;
            var activity = catalog == null ? null : catalog.FindCard(activityId);
            return activity != null && activity.ModeId.Value == "VISIT" && !IsCoreInputLocked() &&
                (IsChiefOnboardingPending ? activity.OwnerNpcId.Value == "NPC_CHIEF" : IsActivityAvailable(activityId) && IsAllowedFirstGuideVisit(activityId));
        }

        private void DrawVisitMap()
        {
            if (!visitMapWasVisible) { ResetVisitMapFocus(); visitMapWasVisible = true; }
            float screenScale = Mathf.Max(.01f, viewScale);
            Rect viewport = new Rect(-viewOrigin.x / screenScale, -viewOrigin.y / screenScale,
                Screen.width / screenScale, Screen.height / screenScale);
            if (visitMapPaper == null) visitMapPaper = MakePresentationTexture(new Color32(244, 221, 189, 255), false);
            SceneUiDrawing.DrawTexture(viewport, visitMapPaper, ScaleMode.StretchToFill, "VisitMapFullScreenPaper");
            if (Event.current.type == EventType.Repaint) VisitMapViewportBounds = ScreenRect(viewport);
            Rect footer = GameFooterLayout.LogicalRect(viewWidth, viewHeight, 0, 1);
            footer.x = viewport.xMin + 24;
            footer.width = Mathf.Min(210, viewport.width - 48);
            if (!EnsureVisitMap())
            {
                PageBody("");
                Label(new Rect(24, 120, viewWidth - 48, 60), visitMapError, centeredBody);
                DrawVisitMapBackButton(footer);
                return;
            }
            if (visitMapInvisibleButton == null)
            {
                visitMapInvisibleButton = new GUIStyle(GUIStyle.none);
            }
            float scale = Mathf.Min(viewport.width / visitMapContent.sourceWidth, viewport.height / visitMapContent.sourceHeight);
            var mapSize = new Vector2(visitMapContent.sourceWidth * scale, visitMapContent.sourceHeight * scale);
            visitMapLogicalBounds = new Rect(viewport.center - mapSize * .5f, mapSize);
            if (Event.current.type == EventType.Repaint)
            {
                VisitMapBounds = ScreenRect(visitMapLogicalBounds);
                visitMapHotspotRects.Clear();
                visitMapLocationImageRects.Clear();
                visitMapDecorationImageRects.Clear();
                visitMapLogicalHotspots.Clear();
            }
            foreach (var location in visitMapContent.locations)
            {
                if (!CanChooseVisitMapLocation(location.activityId)) continue;
                Rect hit = VisitMapRect(location.hitRect.Value);
                float minimumTarget = Mathf.Max(44, 44 / Mathf.Max(.01f, viewScale));
                hit.width = Mathf.Min(visitMapLogicalBounds.width, Mathf.Max(minimumTarget, hit.width));
                hit.height = Mathf.Min(visitMapLogicalBounds.height, Mathf.Max(minimumTarget, hit.height));
                Vector2 center = VisitMapRect(location.hitRect.Value).center;
                hit.position = center - hit.size * .5f;
                hit.x = Mathf.Clamp(hit.x, visitMapLogicalBounds.xMin, visitMapLogicalBounds.xMax - hit.width);
                hit.y = Mathf.Clamp(hit.y, visitMapLogicalBounds.yMin, visitMapLogicalBounds.yMax - hit.height);
                visitMapLogicalHotspots[location.activityId] = hit;
                if (Event.current.type == EventType.Repaint) visitMapHotspotRects[location.activityId] = ScreenRect(hit);
            }
            if (SceneUiRenderer.Current == null)
                visitMapHoveredId = GUI.enabled ? NearestVisitMapLocation(Event.current.mousePosition, visitMapLogicalHotspots) : "";
            visitMapFocusedId = !string.IsNullOrEmpty(visitMapHoveredId) ? visitMapHoveredId : visitMapArmedId;
            if (IsChiefOnboardingPending && string.IsNullOrEmpty(visitMapFocusedId))
                foreach (var location in visitMapLogicalHotspots) { visitMapFocusedId = location.Key; break; }
            if (!CanChooseVisitMapLocation(visitMapFocusedId)) visitMapFocusedId = "";
            if (visitMapAnimationFrame != Time.frameCount && Event.current.type == EventType.Repaint)
            {
                visitMapAnimationFrame = Time.frameCount;
                if (!string.IsNullOrEmpty(visitMapFocusedId) && visitMapZoomId != visitMapFocusedId)
                { visitMapZoomId = visitMapFocusedId; visitMapZoomAmount = 0; }
                visitMapZoomAmount = Mathf.MoveTowards(visitMapZoomAmount,
                    string.IsNullOrEmpty(visitMapFocusedId) ? 0 : 1, Time.unscaledDeltaTime / .15f);
                if (visitMapZoomAmount <= 0) visitMapZoomId = "";
            }
            Rect background = visitMapLogicalBounds;
            if (visitMapWideBase != null)
            {
                background.x -= visitMapContent.wideBaseOffsetX * scale;
                background.width = visitMapWideBase.rect.width * scale;
            }
            SceneUiDrawing.DrawSprite(background, visitMapWideBase != null ? visitMapWideBase : visitMapBase,
                ScaleMode.StretchToFill, "VisitMapBase");
            for (int i = 0; i < visitMapContent.decorations.Length; i++)
            {
                var decoration = visitMapContent.decorations[i];
                Rect rect = VisitMapRect(decoration.rect.Value);
                SceneUiDrawing.DrawSprite(rect, decoration.detail, ScaleMode.StretchToFill, "VisitMapDecorationImage_" + i);
                if (Event.current.type == EventType.Repaint) visitMapDecorationImageRects.Add(ScreenRect(rect));
            }
            var zoomLocation = Array.Find(visitMapContent.locations, x => x.activityId == visitMapZoomId);
            foreach (var location in visitMapContent.locations)
            {
                // Every place remains visible during onboarding; only the selectable hotspots are restricted.
                if (location == zoomLocation && visitMapZoomAmount > 0) continue;
                DrawVisitMapLocationImage(location, VisitMapRect(location.rect.Value));
            }
            if (zoomLocation != null && visitMapZoomAmount > 0)
            {
                Rect enlarged = VisitMapRect(zoomLocation.rect.Value);
                float amount = Mathf.SmoothStep(0, 1, visitMapZoomAmount);
                Vector2 enlargedSize = enlarged.size * (1 + .12f * amount);
                enlarged = new Rect(enlarged.center - enlargedSize * .5f, enlargedSize);
                enlarged.x = Mathf.Clamp(enlarged.x, visitMapLogicalBounds.xMin, visitMapLogicalBounds.xMax-enlarged.width);
                enlarged.y = Mathf.Clamp(enlarged.y, visitMapLogicalBounds.yMin, visitMapLogicalBounds.yMax-enlarged.height);
                // Draw the focused PNG once, after all other place PNGs, without a combined-layer crop.
                DrawVisitMapLocationImage(zoomLocation, enlarged);
                if (Event.current.type == EventType.Repaint) VisitMapFocusedRect = ScreenRect(enlarged);
            }
            else
            {
                if (Event.current.type == EventType.Repaint) VisitMapFocusedRect = default;
            }
            foreach (var location in visitMapContent.locations)
            {
                if (!visitMapLogicalHotspots.TryGetValue(location.activityId, out Rect hit)) continue;
                Rect spotlight = VisitMapRect(location.rect.Value);
                if (location == zoomLocation && visitMapZoomAmount > 0)
                {
                    Vector2 size = spotlight.size * (1 + .12f * Mathf.SmoothStep(0, 1, visitMapZoomAmount));
                    spotlight = new Rect(spotlight.center - size * .5f, size);
                    spotlight.x = Mathf.Clamp(spotlight.x, visitMapLogicalBounds.xMin, visitMapLogicalBounds.xMax - spotlight.width);
                    spotlight.y = Mathf.Clamp(spotlight.y, visitMapLogicalBounds.yMin, visitMapLogicalBounds.yMax - spotlight.height);
                }
                RegisterChiefGuideTarget(spotlight, false);
                RegisterChiefGuideTarget(hit, false, false);
                Color previous = GUI.color; GUI.color = new Color(previous.r, previous.g, previous.b, 0);
                bool clicked = Button(hit, "", visitMapInvisibleButton, "VisitMapHotspot_" + location.activityId);
                GUI.color = previous;
                if (clicked)
                {
                    string chosen = SceneUiRenderer.Current == null
                        ? NearestVisitMapLocation(Event.current.mousePosition, visitMapLogicalHotspots)
                        : ResolveVisitMapNativeClick(location.activityId);
                    ActivateVisitMapLocation(chosen);
                }
                if (Event.current.type == EventType.Repaint) RenderedPopupActivityCount++;
            }
            if (Event.current.type == EventType.Repaint) BindVisitMapPointerControls();
            // The fullscreen map owns the scenery. Existing date/name/resource UI sits above it.
            PageBody("");
            DrawVisitMapBackButton(footer);
        }

        private void DrawVisitMapLocationImage(VisitMapLocation location, Rect rect)
        {
            if (IsChiefGuideInputLocked && CanChooseVisitMapLocation(location.activityId))
                chiefMapSilhouettes.Add(new ChiefMapSilhouette { sprite = location.detail, area = rect, pulse = IsChiefOnboardingPending || location.activityId == visitMapFocusedId });
            else SceneUiDrawing.DrawSprite(rect, location.detail, ScaleMode.StretchToFill,
                "VisitMapLocationImage_" + location.activityId);
            if (Event.current.type == EventType.Repaint) visitMapLocationImageRects[location.activityId] = ScreenRect(rect);
        }

        private void DrawVisitMapBackButton(Rect footer)
        {
            if (IsChiefOnboardingPending)
            {
                float width = Mathf.Min(260, viewWidth - footer.xMax - 20);
                var hint = new Rect(footer.xMax + 12, footer.y, width, footer.height);
                if (SceneUiRenderer.Current != null)
                {
                    using (SceneUiRenderer.Current.PanelScope(hint, resourcePanel, "VisitMapChiefHintBackground"))
                        Label(hint, "먼저 촌장과 대화해 보세요.", centeredSmall, "VisitMapChiefHint");
                }
                else
                {
                    Box(hint, resourcePanel, "VisitMapChiefHintBackground");
                    Label(hint, "먼저 촌장과 대화해 보세요.", centeredSmall, "VisitMapChiefHint");
                }
            }
            if (Event.current.type == EventType.Repaint) bottomActionRects.Add(ScreenRect(footer));
            var footerStyle = new GUIStyle(button);
            SetButtonColors(footerStyle, resourcePanel.normal.background, resourcePanel.normal.background, GameGuiTheme.Ink);
            // BottomButton recenters its argument; this map footer deliberately stays at the left edge.
            if (Button(footer, "뒤로가기", footerStyle, "DrawVisitMapBackButton"))
                QueueView(() => {
                    ResetVisitMapFocus();
                    if (IsChiefOnboardingPending) { chiefVisitPicker = false; ShowScreen(PlanScreen.Home); }
                    else CloseActivityPopup();
                });
        }

        private void ActivateVisitMapLocation(string activityId)
        {
            if (!GUI.enabled || string.IsNullOrEmpty(activityId) || !CanChooseVisitMapLocation(activityId) ||
                IsScreenTransitioning || pendingUiAction != null) return;
            if (visitMapArmedId != activityId)
            {
                visitMapArmedId = visitMapFocusedId = activityId;
                return;
            }
            QueueView(() => {
                if (!CanChooseVisitMapLocation(activityId)) return;
                bool selected = IsChiefOnboardingPending ? StartChiefOnboarding() : PickActivityAndReturn(activityId);
                if (selected) { VisitMapSelectionCount++; ResetVisitMapFocus(); }
            });
        }

        private static string NearestVisitMapLocation(Vector2 point, Dictionary<string, Rect> areas)
        {
            string nearest = ""; float distance = float.PositiveInfinity;
            foreach (var area in areas)
            {
                if (!area.Value.Contains(point)) continue;
                float candidate = (area.Value.center-point).sqrMagnitude;
                if (candidate < distance) { nearest = area.Key; distance = candidate; }
            }
            return nearest;
        }

        internal string VisitMapPointerTarget(Vector2 screenPosition) => NearestVisitMapLocation(
            new Vector2(screenPosition.x, Screen.height-screenPosition.y), visitMapHotspotRects);
        internal void VisitMapPointerHover(string id) { if (visitMapWasVisible) visitMapHoveredId = id; }
        internal void VisitMapPointerLeave(string id) { if (visitMapHoveredId == id) visitMapHoveredId = ""; }
        internal void VisitMapPointerDown(string controlId, string targetId)
        {
            visitMapPressedControlId = controlId; visitMapPressedTargetId = targetId;
            visitMapReleasedControlId = visitMapReleasedTargetId = "";
        }
        internal void VisitMapPointerUp(string controlId, string targetId)
        {
            visitMapReleasedControlId = controlId;
            visitMapReleasedTargetId = controlId == visitMapPressedControlId && targetId == visitMapPressedTargetId ? targetId : "";
            visitMapPressedControlId = visitMapPressedTargetId = "";
        }
        private string ResolveVisitMapNativeClick(string id)
        {
            if (visitMapReleasedControlId != id) return id; // Keyboard submit has no pointer release.
            string target = visitMapReleasedTargetId;
            visitMapReleasedControlId = visitMapReleasedTargetId = "";
            return target;
        }

        private void BindVisitMapPointerControls()
        {
            var renderer = SceneUiRenderer.Current;
            if (renderer == null || visitMapPointerControls.Count == visitMapHotspotRects.Count) return;
            foreach (var control in renderer.GetComponentsInChildren<SceneUiControl>(true))
            {
                if (control.button == null || !control.gameObject.activeInHierarchy) continue;
                const string prefix = "VisitMapHotspot_";
                int start = control.key.IndexOf(prefix, StringComparison.Ordinal);
                if (start < 0) continue;
                string id = control.key.Substring(start + prefix.Length).Split('/')[0];
                if (!visitMapHotspotRects.ContainsKey(id)) continue;
                var pointer = control.GetComponent<VisitMapPointerFeedback>();
                if (pointer == null) pointer = control.gameObject.AddComponent<VisitMapPointerFeedback>();
                pointer.Bind(this, id);
                visitMapPointerControls[id] = pointer;
            }
        }

        private void ReleaseVisitMapSprites()
        {
            foreach (var sprite in visitMapOwnedSprites) if (sprite != null) Destroy(sprite);
            visitMapOwnedSprites.Clear();
            chiefMapOutlines.Clear();
        }
    }

    /// <summary>Native pointer feedback only. The existing Button owns click/release and scene navigation.</summary>
    public sealed class VisitMapPointerFeedback : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler,
        IPointerMoveHandler, IPointerDownHandler, IPointerUpHandler
    {
        private HalfMonthPlanPlayTest owner;
        private string activityId, hovering = "";
        public void Bind(HalfMonthPlanPlayTest value, string id) { owner = value; activityId = id; }
        private string Target(PointerEventData e) => owner != null ? owner.VisitMapPointerTarget(e.position) : "";
        public void OnPointerEnter(PointerEventData e) { hovering = Target(e); owner?.VisitMapPointerHover(hovering); }
        public void OnPointerMove(PointerEventData e) { hovering = Target(e); owner?.VisitMapPointerHover(hovering); }
        public void OnPointerExit(PointerEventData e) { owner?.VisitMapPointerLeave(hovering); hovering = ""; }
        public void OnPointerDown(PointerEventData e)
        {
            if (e.button != PointerEventData.InputButton.Left) return;
            owner?.VisitMapPointerDown(activityId, Target(e));
        }
        public void OnPointerUp(PointerEventData e)
        {
            if (e.button != PointerEventData.InputButton.Left) return;
            owner?.VisitMapPointerUp(activityId, Target(e));
        }
        private void OnDisable() { owner?.VisitMapPointerLeave(hovering); hovering = ""; }
    }
}
