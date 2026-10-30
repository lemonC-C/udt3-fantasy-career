#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;
using UDT3.UI;

namespace UDT3.EditorTools
{
    // Real uGUI layout in the owned audit clone. No player/session/save/PlayerPrefs APIs.
    public static class DialogueLogV122Audit
    {
        const string Clone = "D:/Temp/UDT3TrustQuestAudit_20261020";
        const string Output = "D:/unity/project/UDT3/Review/dialogue_log_portraits_v122_20261027";
        const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;

        [Serializable] sealed class Receipt
        {
            public string status, failure, screenshot, screenshotStatus;
            public int checks, renderedMessages, npcPortraits, missingPortraits, playerMessages, narrationMessages;
            public float panelWidth, panelHeight, viewportWidth, viewportHeight, contentHeight;
            public bool readPlayerOrSaveState;
            public List<string> assertions = new List<string>();
        }

        public static void Execute()
        {
            var project = Path.GetFullPath(Path.Combine(Application.dataPath, "..")).Replace('\\', '/').TrimEnd('/');
            if (!Application.isBatchMode || !Application.isEditor || Application.isPlaying ||
                EditorApplication.isPlayingOrWillChangePlaymode || !string.Equals(project, Clone, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Run this EditMode audit only in the owned Windows audit clone.");

            Directory.CreateDirectory(Output);
            var result = new Receipt { status = "RUNNING", readPlayerOrSaveState = false };
            GameObject root = null;
            DialogueReaderUI ui = null;
            try
            {
                var typography = AssetDatabase.LoadAssetAtPath<GameTypography>("Assets/_UDT3/UI/GameTypography.asset");
                Check(result, typography != null && typography.InterfaceFont != null, "Actual interface typography available");
                var catalog = AssetDatabase.LoadAssetAtPath<NpcMediaCatalog>("Assets/_UDT3/Data/System/NpcPresentationMedia.asset");
                var blacksmith = catalog != null ? catalog.Find("NPC_BLACKSMITH") : null;
                var chief = catalog != null ? catalog.Find("NPC_CHIEF") : null;
                Check(result, blacksmith != null && blacksmith.portraitSprite != null && chief != null && chief.portraitSprite != null,
                    "Actual blacksmith and chief portrait assets available without reading player data");
                Check(result, blacksmith.portraitSprite != chief.portraitSprite, "Actual NPC fixtures use distinct source portraits");
                root = new GameObject("Owned dialogue log audit", typeof(RectTransform));
                root.hideFlags = HideFlags.HideAndDontSave;
                ui = root.AddComponent<DialogueReaderUI>();
                Invoke(ui, "Build"); // Avoid the runtime singleton's DontDestroyOnLoad path.
                var canvas = root.GetComponent<Canvas>();
                canvas.renderMode = RenderMode.WorldSpace;
                root.GetComponent<CanvasScaler>().enabled = false;
                var canvasRect = (RectTransform)root.transform;
                canvasRect.pivot = new Vector2(.5f, .5f);
                canvasRect.sizeDelta = new Vector2(1920, 1080);
                canvasRect.position = Vector3.zero;
                canvasRect.localScale = Vector3.one;

                VerifyRecordedSnapshots(ui, blacksmith, chief, result);

                // Duplicate display names deliberately separate authored identity, role, and the recorded image.
                var fixtures = new[] {
                    Npc(blacksmith, "후람", "손잡이가 반질반질하지?"),
                    new DialogueReaderUI.Entry { speaker = "후람", text = "자주 쓴 도구인가 봐요.", isPlayer = true,
                        npcId = chief.npcId, portrait = chief.portraitSprite, faceCrop = chief.relationshipFaceCrop },
                    new DialogueReaderUI.Entry { speaker = "", text = "후람이 오래 쓰던 망치를 조심스럽게 내려놓는다." },
                    Npc(blacksmith, "후람", "이 표시는 <b>강조 태그</b>가 아니라 기록에 남은 원문이다.\n" + Repeat("긴 대화도 말풍선의 폭을 넘지 않고 다음 줄로 이어져야 한다. ", 16)),
                    new DialogueReaderUI.Entry { speaker = "플레이어", text = "그럼 천천히 해볼게요.", isPlayer = true },
                    Npc(chief, "후람", "표시 이름이 같아도 기록된 인물의 사진을 사용한다."),
                    new DialogueReaderUI.Entry { speaker = "이름 없는 손님", npcId = "NPC_MISSING", text = "등록되지 않은 인물의 사진은 임의로 대체하지 않는다." },
                    new DialogueReaderUI.Entry { speaker = "나", text = "하나씩 살펴보니 조금은 알 것 같아요.", isPlayer = true },
                    Npc(blacksmith, "후람", "서두르지 말고 손에 잡히는 감각부터 익혀 봐라."),
                    new DialogueReaderUI.Entry { speaker = "나레이션", text = "광장에 부드러운 저녁 햇살이 내려앉는다.",
                        npcId = chief.npcId, portrait = chief.portraitSprite, faceCrop = chief.relationshipFaceCrop },
                    Npc(chief, "이드로", "돌아온 것을 환영하네. 준비는 천천히 해도 좋지."),
                    new DialogueReaderUI.Entry { speaker = "나", text = "네, 마을을 조금 더 알아보고 싶어요.", isPlayer = true }
                };
                ui.History.AddRange(fixtures);
                ui.OpenLog();
                var scroll = Get<ScrollRect>(ui, "logScroll");
                var content = Get<RectTransform>(ui, "content");
                var panel = (RectTransform)scroll.viewport.parent;
                LayoutRebuilder.ForceRebuildLayoutImmediate(canvasRect);
                LayoutRebuilder.ForceRebuildLayoutImmediate(content);
                Canvas.ForceUpdateCanvases();

                result.panelWidth = panel.rect.width;
                result.panelHeight = panel.rect.height;
                result.viewportWidth = scroll.viewport.rect.width;
                result.viewportHeight = scroll.viewport.rect.height;
                result.contentHeight = content.rect.height;
                result.renderedMessages = content.childCount;
                Check(result, Mathf.Abs(result.panelWidth - 633.6f) < 1, "Log panel is half its previous actual width");
                Check(result, Mathf.Abs(result.panelHeight - 799.2f) < 1, "Existing log height retained");
                Check(result, ui.LogOpen && content.childCount == ui.History.Count, "One actual row per history entry");
                Check(result, !scroll.horizontal && scroll.movementType == ScrollRect.MovementType.Clamped, "Only bounded vertical scrolling enabled");
                Check(result, content.rect.height > scroll.viewport.rect.height && scroll.verticalNormalizedPosition < .001f, "Long history scrolls to newest message");

                Rect previous = default;
                for (int i = 0; i < content.childCount; i++)
                {
                    var row = (RectTransform)content.GetChild(i);
                    var entry = ui.History[i];
                    bool narration = !entry.isPlayer && (string.IsNullOrWhiteSpace(entry.speaker) || entry.speaker == "나레이션");
                    var heading = Named<Text>(row, "발화자");
                    var bubble = Named<Image>(row, narration ? "나레이션 말풍선" : entry.isPlayer ? "내 말풍선" : "말풍선");
                    var body = Named<Text>(row, "대사 본문");
                    var profile = Named<Image>(row, "NPC 프로필");
                    Check(result, bubble != null && body != null, "Role-specific actual bubble and body exist in row " + i);
                    var rowInContent = RelativeRect(row, content);
                    var bubbleInRow = RelativeRect(bubble.rectTransform, row);
                    var bodyInBubble = RelativeRect(body.rectTransform, bubble.rectTransform);
                    Check(result, !body.supportRichText && body.text == ui.History[i].text, "Literal original text retained in row " + i);
                    Check(result, body.font == typography.InterfaceFont && body.fontSize == (narration ? 21 : 22),
                        "Actual typography uses dialogue 22pt or narration 21pt in row " + i);
                    Check(result, body.horizontalOverflow == HorizontalWrapMode.Wrap && body.preferredHeight <= body.rectTransform.rect.height + 1,
                        "Wrapped text fits actual bubble height in row " + i);
                    Check(result, Contains(bubble.rectTransform.rect, bodyInBubble), "Body padding is inside bubble in row " + i);
                    Check(result, Contains(row.rect, bubbleInRow), "Bubble is inside actual row in row " + i);
                    if (i > 0) Check(result, rowInContent.yMax <= previous.yMin + .5f, "Rows do not overlap at row " + i);
                    if (entry.isPlayer)
                    {
                        result.playerMessages++;
                        Check(result, heading != null && Mathf.Abs(bubbleInRow.xMax - row.rect.xMax) < .5f && heading.alignment == TextAnchor.UpperRight,
                            "Player is right aligned by explicit role in row " + i);
                        Check(result, Close(bubble.color, GameUiPalette.Blue) && Close(body.color, Color.white), "Player bubble uses blue/white in row " + i);
                        Check(result, profile == null && row.GetComponentsInChildren<RawImage>(true).Length == 0,
                            "Player has no profile even when named after an NPC or carrying stale portrait fields in row " + i);
                    }
                    else if (narration)
                    {
                        result.narrationMessages++;
                        Check(result, heading == null && profile == null && row.GetComponentsInChildren<RawImage>(true).Length == 0,
                            "Narration has no speaker label or portrait in row " + i);
                        Check(result, Mathf.Abs(bubbleInRow.center.x - row.rect.center.x) < .5f && body.alignment == TextAnchor.MiddleCenter,
                            "Narration bubble and text are centered in row " + i);
                        Check(result, Close(body.color, GameUiPalette.Navy), "Narration uses navy text in row " + i);
                    }
                    else
                    {
                        Check(result, heading != null && heading.alignment == TextAnchor.UpperLeft && heading.text == entry.speaker,
                            "NPC heading preserves its recorded display name in row " + i);
                        Check(result, Close(body.color, GameUiPalette.Navy) && Close(heading.color, GameUiPalette.Navy),
                            "NPC body and heading use navy in row " + i);
                        Check(result, profile != null && profile.GetComponent<Mask>() != null && profile.GetComponent<Mask>().showMaskGraphic,
                            "NPC profile uses an actual uGUI Image and Mask in row " + i);
                        var profileInRow = RelativeRect(profile.rectTransform, row);
                        Check(result, Contains(row.rect, profileInRow) && Mathf.Abs(profileInRow.width - profileInRow.height) < .1f &&
                            Mathf.Abs(profileInRow.xMin - row.rect.xMin) < .5f && bubbleInRow.xMin > profileInRow.xMax,
                            "Square profile sits safely left of NPC message with a gap in row " + i);
                        Check(result, profile.sprite != null && profile.sprite.texture.GetPixel(0, 0).a < .01f &&
                            profile.sprite.texture.GetPixel(profile.sprite.texture.width / 2, profile.sprite.texture.height / 2).a > .99f,
                            "Native profile mask has transparent corners and an opaque circular center in row " + i);
                        var face = Named<RawImage>(row, "얼굴 사진");
                        if (entry.portrait != null)
                        {
                            result.npcPortraits++;
                            Check(result, face != null && face.texture == entry.portrait.texture && !face.raycastTarget,
                                "NPC uses recorded source portrait texture without intercepting input in row " + i);
                            Check(result, Near(face.uvRect, ExpectedFaceUv(entry)), "Top-left relationship face crop maps to actual source sprite UV in row " + i);
                            Check(result, Contains(profile.rectTransform.rect, RelativeRect(face.rectTransform, profile.rectTransform)),
                                "Actual face image fits inside the circular mask in row " + i);
                        }
                        else
                        {
                            result.missingPortraits++;
                            Check(result, face == null && Named<RectTransform>(row, "미등록 인물") != null &&
                                Named<Image>(row, "머리") != null && Named<Image>(row, "어깨") != null,
                                "Missing NPC image shows a neutral silhouette and no unrelated portrait in row " + i);
                        }
                    }
                    if (i == 3) Check(result, bubble.rectTransform.rect.height > 300, "Long Korean message has expanded beyond a one-line bubble");
                    previous = rowInContent;
                }

                var footer = panel.Find("닫기").GetComponent<Button>();
                var label = footer.GetComponentInChildren<Text>();
                var image = footer.GetComponent<Image>();
                Check(result, image.color.r > .99f && image.color.g > .99f && image.color.b > .99f && Close(label.color, GameUiPalette.Navy),
                    "Close uses bright panel footer with dark text");
                Check(result, footer.colors.highlightedColor.r > .8f && footer.colors.highlightedColor.b - footer.colors.highlightedColor.r < .1f,
                    "Close hover remains neutral, not a blue primary fill");
                Check(result, footer.GetComponent<FlowButtonPressFeedback>() != null && image.raycastTarget &&
                    footer.GetComponent<RectTransform>().rect.width > 300 && footer.GetComponent<RectTransform>().rect.height > 50,
                    "Footer keeps native button feedback and usable hit area");

                // Actual camera rendering includes the newest centered narration, catalog NPC portrait and player bubble.
                Capture(root, canvas, result);
                Invoke(ui, "CloseModal");
                Check(result, !ui.LogOpen, "Actual modal close preserves history and hides log");
                Check(result, ui.History.Count == fixtures.Length, "Closing log does not mutate dialogue history");

                // Clear only owned fixture rows immediately: production Destroy is deferred and illegal in this EditMode harness.
                for (int i = content.childCount - 1; i >= 0; i--) UnityEngine.Object.DestroyImmediate(content.GetChild(i).gameObject);
                ui.History.Clear();
                ui.OpenLog();
                LayoutRebuilder.ForceRebuildLayoutImmediate(content);
                Canvas.ForceUpdateCanvases();
                var emptyRow = (RectTransform)content.GetChild(0);
                var emptyBubble = Named<Image>(emptyRow, "나레이션 말풍선");
                var emptyBody = Named<Text>(emptyRow, "대사 본문");
                Check(result, content.childCount == 1 && emptyBody != null && emptyBody.text == "아직 읽은 대화가 없습니다." && emptyBody.fontSize == 21,
                    "Empty history remains readable and uses narration typography");
                Check(result, Named<Text>(emptyRow, "발화자") == null && Named<Image>(emptyRow, "NPC 프로필") == null &&
                    emptyBody.alignment == TextAnchor.MiddleCenter && Mathf.Abs(RelativeRect(emptyBubble.rectTransform, emptyRow).center.x - emptyRow.rect.center.x) < .5f,
                    "Empty history is centered without a fabricated speaker or portrait");
                result.status = "PASS";
            }
            catch (Exception exception)
            {
                result.status = "FAIL";
                result.failure = exception.ToString();
                throw;
            }
            finally
            {
                Cleanup(ui, root);
                File.WriteAllText(Path.Combine(Output, "dialogue-log-layout-audit.json"), JsonUtility.ToJson(result, true));
            }
        }

        static DialogueReaderUI.Entry Npc(NpcMediaEntry npc, string speaker, string text) => new DialogueReaderUI.Entry {
            speaker = speaker, text = text, npcId = npc.npcId, portrait = npc.portraitSprite, faceCrop = npc.relationshipFaceCrop
        };

        static void VerifyRecordedSnapshots(DialogueReaderUI ui, NpcMediaEntry blacksmith, NpcMediaEntry chief, Receipt result)
        {
            Set(ui, "identity", "audit-first-npc");
            Set(ui, "speaker", "후람");
            Set(ui, "full", "원래 대화 기록");
            Set(ui, "isPlayer", false);
            Set(ui, "npcId", blacksmith.npcId);
            Set(ui, "portrait", blacksmith.portraitSprite);
            Set(ui, "faceCrop", blacksmith.relationshipFaceCrop);
            Invoke(ui, "Record");
            var recorded = ui.History[0];
            Check(result, recorded.npcId == blacksmith.npcId && recorded.portrait == blacksmith.portraitSprite &&
                Near(recorded.faceCrop, blacksmith.relationshipFaceCrop), "Actual Record snapshots authored NPC identity, sprite and face crop");
            Check(result, Get<IList>(ui, "retainedPortraits").Contains(blacksmith.portraitSprite),
                "Recorded source sprite has an explicit Unity lifetime reference");

            Set(ui, "npcId", chief.npcId);
            Set(ui, "portrait", chief.portraitSprite);
            Set(ui, "faceCrop", chief.relationshipFaceCrop);
            Set(ui, "full", "이후 인물의 대화");
            Invoke(ui, "Record");
            Check(result, ui.History.Count == 1 && recorded.text == "원래 대화 기록" && recorded.portrait == blacksmith.portraitSprite &&
                recorded.npcId == blacksmith.npcId && Near(recorded.faceCrop, blacksmith.relationshipFaceCrop),
                "Rebinding a later NPC neither duplicates a line nor changes its recorded portrait snapshot");

            Set(ui, "identity", "audit-player");
            Set(ui, "isPlayer", true);
            Invoke(ui, "Record");
            var player = ui.History[ui.History.Count - 1];
            Check(result, player.isPlayer && player.portrait == null && string.IsNullOrEmpty(player.npcId),
                "Actual Record strips stale NPC image and identity from same-named player dialogue");
            Set(ui, "isPlayer", false);
            Set(ui, "speaker", "");
            Set(ui, "identity", "audit-empty-narration");
            Invoke(ui, "Record");
            var narration = ui.History[ui.History.Count - 1];
            Check(result, narration.portrait == null && string.IsNullOrEmpty(narration.npcId),
                "Actual Record strips NPC image from empty-speaker narration");
            Set(ui, "speaker", "나레이션");
            Set(ui, "identity", "audit-legacy-narration");
            Invoke(ui, "Record");
            var legacy = ui.History[ui.History.Count - 1];
            Check(result, legacy.portrait == null && string.IsNullOrEmpty(legacy.npcId) &&
                Get<IList>(ui, "retainedPortraits").Count == 1,
                "Legacy narration is also image-free and does not retain an unused sprite");
            Set(ui, "identity", "audit-empty-text");
            Set(ui, "full", "");
            Invoke(ui, "Record");
            Check(result, ui.History.Count == 4, "Empty dialogue is not recorded");

            Set(ui, "speaker", "이드로");
            Set(ui, "full", "최근 기록");
            for (int i = 0; i <= 400; i++)
            {
                Set(ui, "identity", "audit-trim-" + i);
                Invoke(ui, "Record");
            }
            Check(result, ui.History.Count == 400 && ui.History[0].identity == "audit-trim-1" &&
                ui.History[399].identity == "audit-trim-400", "Actual history retains only its latest 400 messages");
            Check(result, Get<IList>(ui, "retainedPortraits").Count == 1 && Get<IList>(ui, "retainedPortraits").Contains(chief.portraitSprite),
                "Trimming history releases obsolete portrait retention and keeps currently recorded images");

            // Reset only this local, owned fixture state; no runtime singleton, story or persistence APIs are used.
            ui.History.Clear();
            Get<IList>(ui, "retainedPortraits").Clear();
            Set(ui, "lastIdentity", null);
        }

        static Rect ExpectedFaceUv(DialogueReaderUI.Entry entry)
        {
            var region = entry.portrait.textureRect;
            var texture = entry.portrait.texture;
            var crop = entry.faceCrop;
            return new Rect((region.x + region.width * crop.x) / texture.width,
                (region.y + region.height * (1 - crop.y - crop.height)) / texture.height,
                region.width * crop.width / texture.width, region.height * crop.height / texture.height);
        }

        static void Capture(GameObject root, Canvas canvas, Receipt result)
        {
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null)
            { result.screenshotStatus = "SKIPPED_NO_GRAPHICS_DEVICE"; return; }
            GameObject cameraRoot = null;
            RenderTexture target = null;
            Texture2D pixels = null;
            var prior = RenderTexture.active;
            try
            {
                foreach (var child in root.GetComponentsInChildren<Transform>(true)) child.gameObject.layer = 30;
                cameraRoot = new GameObject("Owned dialogue log capture camera", typeof(Camera));
                cameraRoot.hideFlags = HideFlags.HideAndDontSave;
                var camera = cameraRoot.GetComponent<Camera>();
                camera.enabled = false;
                camera.orthographic = true;
                camera.orthographicSize = 540;
                camera.aspect = 16f / 9;
                camera.transform.position = new Vector3(0, 0, -10);
                camera.nearClipPlane = .1f;
                camera.farClipPlane = 100;
                camera.cullingMask = 1 << 30;
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = new Color(.23f, .29f, .36f, 1);
                target = new RenderTexture(1280, 720, 24);
                camera.targetTexture = target;
                canvas.worldCamera = camera;
                Canvas.ForceUpdateCanvases();
                camera.Render();
                RenderTexture.active = target;
                pixels = new Texture2D(1280, 720, TextureFormat.RGBA32, false);
                pixels.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
                pixels.Apply();
                result.screenshot = Path.Combine(Output, "dialogue-log-preview.png");
                File.WriteAllBytes(result.screenshot, pixels.EncodeToPNG());
                result.screenshotStatus = "CAPTURED_REAL_UGUI";
            }
            catch (Exception exception)
            { result.screenshotStatus = "CAPTURE_UNAVAILABLE: " + exception.GetType().Name; }
            finally
            {
                RenderTexture.active = prior;
                if (pixels != null) UnityEngine.Object.DestroyImmediate(pixels);
                if (cameraRoot != null) UnityEngine.Object.DestroyImmediate(cameraRoot);
                if (target != null) { target.Release(); UnityEngine.Object.DestroyImmediate(target); }
            }
        }

        static void Cleanup(DialogueReaderUI ui, GameObject root)
        {
            var owned = new List<UnityEngine.Object>();
            if (ui != null)
            {
                foreach (var name in new[] { "ownedSprites", "ownedTextures" })
                {
                    var list = Get<IList>(ui, name);
                    foreach (UnityEngine.Object item in list) owned.Add(item);
                    list.Clear();
                }
                foreach (var name in new[] { "panelSprite", "panelTexture" })
                {
                    var field = typeof(DialogueReaderUI).GetField(name, Private);
                    if (field.GetValue(ui) is UnityEngine.Object item) owned.Add(item);
                    field.SetValue(ui, null);
                }
            }
            if (root != null) UnityEngine.Object.DestroyImmediate(root);
            foreach (var item in owned) if (item != null) UnityEngine.Object.DestroyImmediate(item);
        }

        static T Get<T>(DialogueReaderUI target, string field) => (T)typeof(DialogueReaderUI).GetField(field, Private).GetValue(target);
        static void Set(DialogueReaderUI target, string field, object value) => typeof(DialogueReaderUI).GetField(field, Private).SetValue(target, value);
        static void Invoke(DialogueReaderUI target, string method) => typeof(DialogueReaderUI).GetMethod(method, Private).Invoke(target, null);
        static T Named<T>(Transform parent, string name) where T : Component
        {
            foreach (var component in parent.GetComponentsInChildren<T>(true)) if (component.gameObject.name == name) return component;
            return null;
        }
        static string Repeat(string text, int count) { var result = new System.Text.StringBuilder(); for (int i = 0; i < count; i++) result.Append(text); return result.ToString(); }
        static bool Close(Color a, Color b) => Mathf.Abs(a.r-b.r) < .01f && Mathf.Abs(a.g-b.g) < .01f && Mathf.Abs(a.b-b.b) < .01f;
        static bool Near(Rect a, Rect b) => Mathf.Abs(a.x-b.x) < .0001f && Mathf.Abs(a.y-b.y) < .0001f && Mathf.Abs(a.width-b.width) < .0001f && Mathf.Abs(a.height-b.height) < .0001f;
        static bool Contains(Rect outer, Rect inner) => inner.xMin >= outer.xMin-.5f && inner.xMax <= outer.xMax+.5f && inner.yMin >= outer.yMin-.5f && inner.yMax <= outer.yMax+.5f;
        static Rect RelativeRect(RectTransform child, RectTransform parent)
        {
            var corners = new Vector3[4]; child.GetWorldCorners(corners);
            var min = parent.InverseTransformPoint(corners[0]); var max = parent.InverseTransformPoint(corners[2]);
            return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
        }
        static void Check(Receipt result, bool condition, string text)
        { if (!condition) throw new InvalidOperationException(text); result.checks++; result.assertions.Add(text); }
    }
}
#endif
