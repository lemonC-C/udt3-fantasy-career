using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UDT3.UI;

namespace UDT3.ExplorationPreview
{
    /// <summary>Four independent keycaps. The owner commits and repeats one grid step.</summary>
    public sealed class ExplorationDirectionalPad : MonoBehaviour
    {
        private struct HeldKey
        {
            public ExplorationDirectionKey Key;
            public long Sequence;
            public double PressedAt;
        }

        private readonly Dictionary<int, HeldKey> heldPointers = new Dictionary<int, HeldKey>();
        private readonly List<ExplorationDirectionKey> keys = new List<ExplorationDirectionKey>();
        private long sequence;
        public const float LogicalButtonSize=76;
        private const float CanvasRatio=1920f/1120f;
        private Texture2D keycapTexture;
        private Sprite keycapSprite;
        public event System.Action NewPress;

        public Vector2Int Direction { get; private set; }
        public double LastPressedAt { get; private set; } = double.NegativeInfinity;
        public Vector2Int PendingDirection { get; private set; }
        public double PendingPressedAt { get; private set; } = double.NegativeInfinity;

        public static ExplorationDirectionalPad Build(Transform parent, GameTypography typography)
        {
            return Build(parent, typography, new Vector2((24+LogicalButtonSize*1.5f+12)*CanvasRatio,(26+LogicalButtonSize*.5f)*CanvasRatio));
        }

        public static ExplorationDirectionalPad Build(Transform parent, GameTypography typography, Vector2 anchoredPosition)
        {
            var root = new GameObject("이동 방향키 · 한 칸씩", typeof(RectTransform));
            root.transform.SetParent(parent, false);
            var rect = root.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = Vector2.zero;
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = new Vector2((LogicalButtonSize*3+24)*CanvasRatio,(LogicalButtonSize*2+12)*CanvasRatio);
            var pad = root.AddComponent<ExplorationDirectionalPad>();
            float spacing=(LogicalButtonSize+12)*CanvasRatio;
            pad.BuildKey("위", "", Vector2Int.up, new Vector2(0, spacing), typography);
            pad.BuildKey("왼쪽", "", Vector2Int.left, new Vector2(-spacing, 0), typography);
            pad.BuildKey("아래", "", Vector2Int.down, Vector2.zero, typography);
            pad.BuildKey("오른쪽", "", Vector2Int.right, new Vector2(spacing, 0), typography);
            return pad;
        }

        private void BuildKey(string name, string hint, Vector2Int direction, Vector2 position, GameTypography typography)
        {
            var root = new GameObject(name + " · 방향키", typeof(RectTransform));
            root.transform.SetParent(transform, false);
            var rect = root.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(.5f, .5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = Vector2.one*(LogicalButtonSize*CanvasRatio);
            var border = root.AddComponent<Image>();
            border.color = Color.clear;

            var faceObject = new GameObject("키캡", typeof(RectTransform));
            faceObject.transform.SetParent(root.transform, false);
            var face = faceObject.AddComponent<Image>();
            face.raycastTarget = false;
            if(keycapSprite==null)
            {
                keycapTexture=GameGuiTheme.CreateTexture(Color.white,true,12);
                keycapSprite=Sprite.Create(keycapTexture,new Rect(0,0,keycapTexture.width,keycapTexture.height),new Vector2(.5f,.5f),100f/CanvasRatio,0,SpriteMeshType.FullRect,new Vector4(12,12,12,12));
            }
            face.sprite=keycapSprite;face.type=Image.Type.Sliced;
            face.rectTransform.anchorMin = Vector2.zero;
            face.rectTransform.anchorMax = Vector2.one;
            face.rectTransform.offsetMin = new Vector2(3, 7);
            face.rectTransform.offsetMax = new Vector2(-3, -3);

            var button = root.AddComponent<Button>();
            button.targetGraphic = face;
            button.transition = Selectable.Transition.None;
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            var key = root.AddComponent<ExplorationDirectionKey>();
            key.Initialize(this, direction, face);
            keys.Add(key);

            BuildArrow(faceObject.transform, direction);
        }

        private void BuildArrow(Transform parent, Vector2Int direction)
        {
            var root = new GameObject("방향 화살표", typeof(RectTransform)).GetComponent<RectTransform>();
            root.SetParent(parent, false);
            root.anchoredPosition = Vector2.zero;
            root.localScale=Vector3.one*CanvasRatio;
            root.sizeDelta = new Vector2(32, 36);
            root.localRotation = Quaternion.Euler(0, 0, direction.x < 0 ? 90 : direction.x > 0 ? -90 : direction.y < 0 ? 180 : 0);
            ArrowStroke(root, "줄기", new Vector2(0, -1), new Vector2(6, 28), 0);
            ArrowStroke(root, "왼쪽 촉", new Vector2(-6, 7), new Vector2(6, 20), -45);
            ArrowStroke(root, "오른쪽 촉", new Vector2(6, 7), new Vector2(6, 20), 45);
        }

        private void ArrowStroke(Transform parent, string name, Vector2 position, Vector2 size, float rotation)
        {
            var stroke = new GameObject(name, typeof(RectTransform)).AddComponent<Image>();
            stroke.transform.SetParent(parent, false);
            stroke.color = new Color(.25f, .29f, .22f);
            stroke.raycastTarget = false;
            stroke.rectTransform.anchoredPosition = position;
            stroke.rectTransform.sizeDelta = size;
            stroke.rectTransform.localRotation = Quaternion.Euler(0, 0, rotation);
        }

        private Text Label(Transform parent, string text, int size, Vector2 position, Vector2 dimensions, GameTypography typography, Color color)
        {
            var root = new GameObject(text, typeof(RectTransform));
            root.transform.SetParent(parent, false);
            var label = root.AddComponent<Text>();
            label.font = typography != null ? typography.InterfaceFont : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            label.text = text;
            label.fontSize = size;
            label.alignment = TextAnchor.MiddleCenter;
            label.color = color;
            label.raycastTarget = false;
            label.rectTransform.anchorMin = label.rectTransform.anchorMax = new Vector2(.5f, .5f);
            label.rectTransform.anchoredPosition = position;
            label.rectTransform.sizeDelta = dimensions;
            return label;
        }

        internal void Press(ExplorationDirectionKey key, int pointerId)
        {
            double pressedAt = Time.realtimeSinceStartupAsDouble;
            heldPointers[pointerId] = new HeldKey { Key = key, Sequence = ++sequence, PressedAt = pressedAt };
            PendingDirection = key.Direction;
            PendingPressedAt = pressedAt;
            RefreshDirection();
            // This control acts on a new press; holding it repeats movement, not clicks.
            DialogueAdvanceAudio.Play();
            NewPress?.Invoke();
        }

        internal void Release(ExplorationDirectionKey key, int pointerId)
        {
            if (heldPointers.TryGetValue(pointerId, out var held) && held.Key == key)
            {
                heldPointers.Remove(pointerId);
                RefreshDirection();
            }
        }

        internal void Release(ExplorationDirectionKey key)
        {
            var released = new List<int>();
            foreach (var held in heldPointers) if (held.Value.Key == key) released.Add(held.Key);
            foreach (var pointerId in released) heldPointers.Remove(pointerId);
            RefreshDirection();
        }

        private void RefreshDirection()
        {
            ExplorationDirectionKey selected = null;
            long latest = 0;
            LastPressedAt = double.NegativeInfinity;
            foreach (var held in heldPointers.Values)
            {
                if (held.Sequence <= latest || held.Key == null) continue;
                latest = held.Sequence;
                selected = held.Key;
                LastPressedAt = held.PressedAt;
            }
            Direction = selected != null ? selected.Direction : Vector2Int.zero;
            foreach (var key in keys) if (key != null) key.SetPressed(key == selected);
        }

        public void ResetInput()
        {
            heldPointers.Clear();
            ConsumePress();
            RefreshDirection();
        }

        public void ConsumePress()
        {
            PendingDirection = Vector2Int.zero;
            PendingPressedAt = double.NegativeInfinity;
        }

        private void OnDestroy()
        {
            if(keycapSprite!=null){if(Application.isPlaying)Destroy(keycapSprite);else DestroyImmediate(keycapSprite);}
            if(keycapTexture!=null){if(Application.isPlaying)Destroy(keycapTexture);else DestroyImmediate(keycapTexture);}
        }
        private void OnDisable() { ResetInput(); }
        private void OnApplicationFocus(bool focused) { if (!focused) ResetInput(); }
    }
}
