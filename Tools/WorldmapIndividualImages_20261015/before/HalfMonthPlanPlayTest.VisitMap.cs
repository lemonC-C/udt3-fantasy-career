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
            public string activityId;
            public VisitMapPixelRect rect, hitRect;
            public bool baseDetail;
            [NonSerialized] public Sprite detail;
            [NonSerialized] public Sprite[] surrounding;
        }
        [Serializable] private sealed class VisitMapContent
        {
            public string baseResource, foregroundResource;
            public float sourceWidth, sourceHeight;
            public VisitMapLocation[] locations;
        }

        private VisitMapContent visitMapContent;
        private Sprite visitMapBase, visitMapForeground;
        private readonly List<Sprite> visitMapOwnedSprites = new List<Sprite>();
        private readonly Dictionary<string, Rect> visitMapHotspotRects = new Dictionary<string, Rect>(StringComparer.Ordinal);
        private readonly Dictionary<string, Rect> visitMapLogicalHotspots = new Dictionary<string, Rect>(StringComparer.Ordinal);
        private readonly Dictionary<string, VisitMapPointerFeedback> visitMapPointerControls = new Dictionary<string, VisitMapPointerFeedback>(StringComparer.Ordinal);
        private string visitMapError, visitMapHoveredId = "", visitMapFocusedId = "", visitMapArmedId = "", visitMapZoomId = "";
        private string visitMapPressedControlId = "", visitMapPressedTargetId = "", visitMapReleasedControlId = "", visitMapReleasedTargetId = "";
        private float visitMapZoomAmount;
        private int visitMapAnimationFrame = -1;
        private bool visitMapLoadAttempted, visitMapWasVisible;
        private GUIStyle visitMapInvisibleButton, visitMapNameStyle;
        private Texture2D visitMapHalo, visitMapPaper;
        private Rect visitMapLogicalBounds;

        public bool IsVisitMapLoaded => visitMapContent != null && visitMapBase != null && visitMapForeground != null;
        public string VisitMapFocusedActivityId => visitMapFocusedId;
        public string VisitMapArmedActivityId => visitMapArmedId;
        public Rect VisitMapBounds { get; private set; }
        public Rect VisitMapViewportBounds { get; private set; }
        public Rect VisitMapFocusedRect { get; private set; }
        public IReadOnlyDictionary<string, Rect> VisitMapHotspotRects => visitMapHotspotRects;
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
                var baseTexture = Resources.Load<Texture2D>(content.baseResource);
                var foregroundTexture = Resources.Load<Texture2D>(content.foregroundResource);
                if (baseTexture == null || foregroundTexture == null)
                    throw new InvalidOperationException("방문 지도 이미지가 없습니다.");
                var ids = new HashSet<string>(StringComparer.Ordinal);
                foreach (var location in content.locations)
                {
                    var activity = location == null ? null : catalog.FindCard(location.activityId);
                    if (activity == null || activity.ModeId.Value != "VISIT" || !ids.Add(location.activityId) ||
                        !IsValidVisitMapRect(location.rect, content) || !IsValidVisitMapRect(location.hitRect, content))
                        throw new InvalidOperationException("방문 지도와 기존 장소 연결을 확인해 주세요.");
                }
                foreach (var activity in catalog.Cards)
                    if (activity.ModeId.Value == "VISIT" && !ids.Contains(activity.ActivityId.Value))
                        throw new InvalidOperationException("방문 지도에서 기존 장소가 빠졌습니다.");
                visitMapContent = content;
                visitMapBase = CreateVisitMapSprite(baseTexture, new Rect(0, 0, content.sourceWidth, content.sourceHeight));
                visitMapForeground = CreateVisitMapSprite(foregroundTexture, new Rect(0, 0, content.sourceWidth, content.sourceHeight));
                foreach (var location in content.locations)
                {
                    Rect r = location.rect.Value;
                    location.detail = CreateVisitMapSprite(foregroundTexture, r);
                    location.surrounding = new[] {
                        CreateVisitMapSprite(foregroundTexture, new Rect(0, 0, content.sourceWidth, r.yMin)),
                        CreateVisitMapSprite(foregroundTexture, new Rect(0, r.yMax, content.sourceWidth, content.sourceHeight-r.yMax)),
                        CreateVisitMapSprite(foregroundTexture, new Rect(0, r.yMin, r.xMin, r.height)),
                        CreateVisitMapSprite(foregroundTexture, new Rect(r.xMax, r.yMin, content.sourceWidth-r.xMax, r.height))
                    };
                }
                return true;
            }
            catch (Exception exception)
            {
                visitMapError = exception.Message;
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

        private Sprite CreateVisitMapSprite(Texture2D texture, Rect source)
        {
            if (source.width <= 0 || source.height <= 0) return null;
            float sx = texture.width / visitMapContent.sourceWidth, sy = texture.height / visitMapContent.sourceHeight;
            var rect = new Rect(source.x * sx, texture.height - source.yMax * sy, source.width * sx, source.height * sy);
            var sprite = Sprite.Create(texture, rect, new Vector2(.5f, .5f), 100, 0, SpriteMeshType.FullRect);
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
            var activity = catalog == null ? null : catalog.FindCard(activityId);
            return activity != null && activity.ModeId.Value == "VISIT" && !IsCoreInputLocked() &&
                (IsChiefOnboardingPending ? activity.OwnerNpcId.Value == "NPC_CHIEF" : IsActivityAvailable(activityId));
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
                visitMapNameStyle = new GUIStyle(centeredBody) { fontSize = 18, wordWrap = false, alignment = TextAnchor.MiddleCenter };
                visitMapHalo = new Texture2D(64, 64, TextureFormat.RGBA32, false) { hideFlags = HideFlags.DontSave };
                var pixels = new Color[64 * 64];
                for (int y = 0; y < 64; y++) for (int x = 0; x < 64; x++)
                {
                    float radius = (new Vector2(x+.5f, y+.5f)-new Vector2(32,32)).magnitude/32;
                    pixels[y*64+x] = new Color(.42f, .58f, .38f,
                        Mathf.Clamp01((radius-.84f)/.08f)*Mathf.Clamp01((1-radius)/.07f)*.5f);
                }
                visitMapHalo.SetPixels(pixels); visitMapHalo.Apply(false, true);
                presentationTextures.Add(visitMapHalo);
            }
            float scale = Mathf.Min(viewport.width / visitMapContent.sourceWidth, viewport.height / visitMapContent.sourceHeight);
            var mapSize = new Vector2(visitMapContent.sourceWidth * scale, visitMapContent.sourceHeight * scale);
            visitMapLogicalBounds = new Rect(viewport.center - mapSize * .5f, mapSize);
            if (Event.current.type == EventType.Repaint)
            {
                VisitMapBounds = ScreenRect(visitMapLogicalBounds);
                visitMapHotspotRects.Clear();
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
            SceneUiDrawing.DrawSprite(visitMapLogicalBounds, visitMapBase, ScaleMode.StretchToFill, "VisitMapBase");
            var zoomLocation = Array.Find(visitMapContent.locations, x => x.activityId == visitMapZoomId);
            if (zoomLocation != null && visitMapZoomAmount > 0)
            {
                Rect source = zoomLocation.rect.Value;
                Rect[] strips = {
                    new Rect(0, 0, visitMapContent.sourceWidth, source.yMin),
                    new Rect(0, source.yMax, visitMapContent.sourceWidth, visitMapContent.sourceHeight-source.yMax),
                    new Rect(0, source.yMin, source.xMin, source.height),
                    new Rect(source.xMax, source.yMin, visitMapContent.sourceWidth-source.xMax, source.height)
                };
                for (int i = 0; i < strips.Length; i++)
                    if (zoomLocation.surrounding[i] != null)
                        SceneUiDrawing.DrawSprite(VisitMapRect(strips[i]), zoomLocation.surrounding[i], ScaleMode.StretchToFill, "VisitMapForegroundStrip" + i);
                Rect enlarged = VisitMapRect(source);
                float amount = Mathf.SmoothStep(0, 1, visitMapZoomAmount);
                Vector2 enlargedSize = enlarged.size * (1 + .12f * amount);
                enlarged = new Rect(enlarged.center - enlargedSize * .5f, enlargedSize);
                enlarged.x = Mathf.Clamp(enlarged.x, visitMapLogicalBounds.xMin, visitMapLogicalBounds.xMax-enlarged.width);
                enlarged.y = Mathf.Clamp(enlarged.y, visitMapLogicalBounds.yMin, visitMapLogicalBounds.yMax-enlarged.height);
                // Ground-only landmarks keep their map terrain intact; the name and foreground still enlarge.
                SceneUiDrawing.DrawSprite(enlarged, zoomLocation.detail, ScaleMode.StretchToFill, "VisitMapFocusedDetail");
                if (zoomLocation.baseDetail)
                {
                    Rect halo = VisitMapRect(zoomLocation.hitRect.Value);
                    Vector2 haloSize = halo.size * (1 + .12f * amount);
                    halo = new Rect(halo.center-haloSize*.5f, haloSize);
                    Color previous = GUI.color; GUI.color = previous * new Color(1,1,1,amount);
                    SceneUiDrawing.DrawTexture(halo, visitMapHalo, ScaleMode.StretchToFill, "VisitMapGroundFocus");
                    GUI.color = previous;
                }
                if (Event.current.type == EventType.Repaint) VisitMapFocusedRect = ScreenRect(enlarged);
            }
            else
            {
                SceneUiDrawing.DrawSprite(visitMapLogicalBounds, visitMapForeground, ScaleMode.StretchToFill, "VisitMapForeground");
                if (Event.current.type == EventType.Repaint) VisitMapFocusedRect = default;
            }
            foreach (var location in visitMapContent.locations)
            {
                if (!visitMapLogicalHotspots.TryGetValue(location.activityId, out Rect hit)) continue;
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
            if (!string.IsNullOrEmpty(visitMapFocusedId) && zoomLocation != null)
                DrawVisitMapPlaceName(zoomLocation, footer);
            DrawVisitMapBackButton(footer);
        }

        private void DrawVisitMapPlaceName(VisitMapLocation location, Rect footer)
        {
            var activity = catalog.FindCard(location.activityId);
            Rect objectRect = VisitMapRect(location.rect.Value);
            float width = Mathf.Max(110, visitMapNameStyle.CalcSize(new GUIContent(activity.Description)).x + 28);
            var label = new Rect(objectRect.center.x - width * .5f, objectRect.yMin - 37, width, 32);
            label.x = Mathf.Clamp(label.x, visitMapLogicalBounds.xMin, visitMapLogicalBounds.xMax - width);
            if (label.y < Mathf.Max(visitMapLogicalBounds.yMin, 78)) label.y = Mathf.Min(objectRect.yMax + 5, footer.y - 36);
            // Keep the caption above its own panel, rather than parenting it to an invisible map hotspot.
            if (SceneUiRenderer.Current != null)
            {
                using (SceneUiRenderer.Current.PanelScope(label, resourcePanel, "VisitMapFocusedNameBackground"))
                    Label(label, activity.Description, visitMapNameStyle, "VisitMapFocusedName");
            }
            else
            {
                Box(label, resourcePanel, "VisitMapFocusedNameBackground");
                Label(label, activity.Description, visitMapNameStyle, "VisitMapFocusedName");
            }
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
