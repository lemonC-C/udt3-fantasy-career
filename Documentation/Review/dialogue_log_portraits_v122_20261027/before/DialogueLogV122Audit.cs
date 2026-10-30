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
        const string Output = "D:/unity/project/UDT3/Review/dialogue_log_title_v122_20261027";
        const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;

        [Serializable] sealed class Receipt
        {
            public string status, failure, screenshot, screenshotStatus;
            public int checks, renderedMessages;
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

                // Identical NPC/player labels deliberately ensure alignment uses role, not the typed name.
                var fixtures = new[] {
                    new DialogueReaderUI.Entry { speaker = "후람", text = "손잡이가 반질반질하지?" },
                    new DialogueReaderUI.Entry { speaker = "후람", text = "자주 쓴 도구인가 봐요.", isPlayer = true },
                    new DialogueReaderUI.Entry { speaker = "", text = "후람이 오래 쓰던 망치를 조심스럽게 내려놓는다." },
                    new DialogueReaderUI.Entry { speaker = "후람", text = "이 표시는 <b>강조 태그</b>가 아니라 기록에 남은 원문이다.\n" + Repeat("긴 대화도 말풍선의 폭을 넘지 않고 다음 줄로 이어져야 한다. ", 16) },
                    new DialogueReaderUI.Entry { speaker = "플레이어", text = "그럼 천천히 해볼게요.", isPlayer = true }
                };
                ui.History.AddRange(fixtures);
                for (int i = 0; i < 7; i++) ui.History.Add(new DialogueReaderUI.Entry {
                    speaker = i % 2 == 0 ? "후람" : "플레이어", isPlayer = i % 2 != 0,
                    text = i % 2 == 0 ? "서두르지 말고 손에 잡히는 감각부터 익혀 봐라." : "하나씩 살펴보니 조금은 알 것 같아요."
                });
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
                    var heading = row.GetComponentInChildren<Text>();
                    var bubble = row.GetComponentInChildren<Image>();
                    var body = bubble.GetComponentInChildren<Text>();
                    var rowInContent = RelativeRect(row, content);
                    var bubbleInRow = RelativeRect(bubble.rectTransform, row);
                    var bodyInBubble = RelativeRect(body.rectTransform, bubble.rectTransform);
                    Check(result, !body.supportRichText && body.text == ui.History[i].text, "Literal original text retained in row " + i);
                    Check(result, body.horizontalOverflow == HorizontalWrapMode.Wrap && body.preferredHeight <= body.rectTransform.rect.height + 1,
                        "Wrapped text fits actual bubble height in row " + i);
                    Check(result, Contains(bubble.rectTransform.rect, bodyInBubble), "Body padding is inside bubble in row " + i);
                    Check(result, Contains(row.rect, bubbleInRow), "Bubble is inside actual row in row " + i);
                    if (i > 0) Check(result, rowInContent.yMax <= previous.yMin + .5f, "Rows do not overlap at row " + i);
                    if (ui.History[i].isPlayer)
                    {
                        Check(result, Mathf.Abs(bubbleInRow.xMax - row.rect.xMax) < .5f && heading.alignment == TextAnchor.UpperRight,
                            "Player is right aligned by explicit role in row " + i);
                        Check(result, Close(bubble.color, GameUiPalette.Blue) && Close(body.color, Color.white), "Player bubble uses blue/white in row " + i);
                    }
                    else
                    {
                        Check(result, Mathf.Abs(bubbleInRow.xMin - row.rect.xMin) < .5f && heading.alignment == TextAnchor.UpperLeft,
                            "NPC/narration is left aligned in row " + i);
                        Check(result, Close(body.color, GameUiPalette.Navy), "NPC/narration body uses navy in row " + i);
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

                // Capture while the newest messages are visible; no portraits or story assets are fabricated.
                Capture(root, canvas, result);
                Invoke(ui, "CloseModal");
                Check(result, !ui.LogOpen, "Actual modal close preserves history and hides log");
                Check(result, ui.History.Count == fixtures.Length + 7, "Closing log does not mutate dialogue history");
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
        static void Invoke(DialogueReaderUI target, string method) => typeof(DialogueReaderUI).GetMethod(method, Private).Invoke(target, null);
        static string Repeat(string text, int count) { var result = new System.Text.StringBuilder(); for (int i = 0; i < count; i++) result.Append(text); return result.ToString(); }
        static bool Close(Color a, Color b) => Mathf.Abs(a.r-b.r) < .01f && Mathf.Abs(a.g-b.g) < .01f && Mathf.Abs(a.b-b.b) < .01f;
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
