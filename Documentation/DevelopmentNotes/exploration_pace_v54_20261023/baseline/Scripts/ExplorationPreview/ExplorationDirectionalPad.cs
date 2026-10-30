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

        public Vector2Int Direction { get; private set; }
        public double LastPressedAt { get; private set; } = double.NegativeInfinity;
        public Vector2Int PendingDirection { get; private set; }
        public double PendingPressedAt { get; private set; } = double.NegativeInfinity;

        public static ExplorationDirectionalPad Build(Transform parent, GameTypography typography)
        {
            return Build(parent, typography, new Vector2(165, 150));
        }

        public static ExplorationDirectionalPad Build(Transform parent, GameTypography typography, Vector2 anchoredPosition)
        {
            var root = new GameObject("이동 방향키 · 한 칸씩", typeof(RectTransform));
            root.transform.SetParent(parent, false);
            var rect = root.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = Vector2.zero;
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = new Vector2(224, 180);
            var pad = root.AddComponent<ExplorationDirectionalPad>();
            pad.BuildKey("위", "W", Vector2Int.up, new Vector2(0, 77), typography);
            pad.BuildKey("왼쪽", "A", Vector2Int.left, new Vector2(-77, 0), typography);
            pad.BuildKey("아래", "S", Vector2Int.down, Vector2.zero, typography);
            pad.BuildKey("오른쪽", "D", Vector2Int.right, new Vector2(77, 0), typography);
            pad.Label(root.transform, "한 칸 이동 · WASD / 방향키", 14, new Vector2(0, -57), new Vector2(270, 24), typography,
                new Color(.97f, .94f, .84f));
            return pad;
        }

        private void BuildKey(string name, string hint, Vector2Int direction, Vector2 position, GameTypography typography)
        {
            var root = new GameObject(name + " · 방향키", typeof(RectTransform));
            root.transform.SetParent(transform, false);
            var rect = root.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(.5f, .5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(70, 70);
            var border = root.AddComponent<Image>();
            border.color = new Color(.24f, .21f, .16f, .96f);

            var faceObject = new GameObject("키캡", typeof(RectTransform));
            faceObject.transform.SetParent(root.transform, false);
            var face = faceObject.AddComponent<Image>();
            face.raycastTarget = false;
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
            Label(faceObject.transform, hint, 12, new Vector2(20, -18), new Vector2(20, 20), typography, new Color(.43f, .44f, .34f));
        }

        private void BuildArrow(Transform parent, Vector2Int direction)
        {
            var root = new GameObject("방향 화살표", typeof(RectTransform)).GetComponent<RectTransform>();
            root.SetParent(parent, false);
            root.anchoredPosition = new Vector2(0, 4);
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

        private void OnDisable() { ResetInput(); }
        private void OnApplicationFocus(bool focused) { if (!focused) ResetInput(); }
    }
}
