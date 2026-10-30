using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace UDT3.ExplorationPreview
{
    /// <summary>The most recently pressed held key owns one cardinal direction.</summary>
    public sealed class ExplorationCardinalKeyboard
    {
        private static readonly Vector2Int[] Directions =
        {
            Vector2Int.up, Vector2Int.up, Vector2Int.left, Vector2Int.left,
            Vector2Int.down, Vector2Int.down, Vector2Int.right, Vector2Int.right
        };
        private readonly bool[] held = new bool[8];
        private readonly long[] pressedOrder = new long[8];
        private readonly double[] pressedAt = new double[8];
        private readonly int[] capturedPressFrame = { -1, -1, -1, -1, -1, -1, -1, -1 };
        private long sequence;
        private Keyboard device;
        private bool waitForRelease;

        public double LastPressedAt { get; private set; } = double.NegativeInfinity;
        public Vector2Int PendingDirection { get; private set; }
        public double PendingPressedAt { get; private set; } = double.NegativeInfinity;

        private static KeyControl KeyAt(Keyboard keyboard, int index)
        {
            switch (index)
            {
                case 0: return keyboard.wKey;
                case 1: return keyboard.upArrowKey;
                case 2: return keyboard.aKey;
                case 3: return keyboard.leftArrowKey;
                case 4: return keyboard.sKey;
                case 5: return keyboard.downArrowKey;
                case 6: return keyboard.dKey;
                default: return keyboard.rightArrowKey;
            }
        }

        public Vector2Int ReadDirection()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null) { ResetInput(); return Vector2Int.zero; }
            if (device != null && device != keyboard) ResetInput();
            device = keyboard;
            if (waitForRelease)
            {
                bool anyHeld = false;
                for (int i = 0; i < held.Length; i++) anyHeld |= KeyAt(keyboard, i).isPressed;
                if (!anyHeld) { waitForRelease = false; for (int i = 0; i < held.Length; i++) held[i] = false; }
                return Vector2Int.zero;
            }
            long latest = 0;
            int selected = -1;
            for (int i = 0; i < held.Length; i++)
            {
                var key = KeyAt(keyboard, i);
                bool down = key.isPressed;
                if (down && !held[i] || key.wasPressedThisFrame && capturedPressFrame[i] != Time.frameCount)
                {
                    capturedPressFrame[i] = Time.frameCount;
                    pressedOrder[i] = ++sequence;
                    pressedAt[i] = Time.realtimeSinceStartupAsDouble;
                    PendingDirection = Directions[i];
                    PendingPressedAt = pressedAt[i];
                }
                if (!down) pressedOrder[i] = 0;
                held[i] = down;
                if (down && pressedOrder[i] > latest) { latest = pressedOrder[i]; selected = i; }
            }
            LastPressedAt = selected >= 0 ? pressedAt[selected] : double.NegativeInfinity;
            return selected >= 0 ? Directions[selected] : Vector2Int.zero;
        }

        public Vector2Int ReadDirection(ExplorationDirectionalPad pad)
        {
            var direction = ReadDirection();
            double latest = LastPressedAt;
            if (PendingDirection != Vector2Int.zero && PendingPressedAt >= latest)
            {
                direction = PendingDirection;
                latest = PendingPressedAt;
            }
            if (pad != null && pad.Direction != Vector2Int.zero && pad.LastPressedAt > latest)
            {
                direction = pad.Direction;
                latest = pad.LastPressedAt;
            }
            if (pad != null && pad.PendingDirection != Vector2Int.zero && pad.PendingPressedAt > latest)
                direction = pad.PendingDirection;
            return direction;
        }

        public void ConsumePress(ExplorationDirectionalPad pad)
        {
            PendingDirection = Vector2Int.zero;
            PendingPressedAt = double.NegativeInfinity;
            pad?.ConsumePress();
        }

        public void ResetInput()
        {
            device = Keyboard.current;
            waitForRelease = false;
            for (int i = 0; i < held.Length; i++)
            {
                held[i] = device != null && KeyAt(device, i).isPressed;
                waitForRelease |= held[i];
                pressedOrder[i] = 0;
                pressedAt[i] = double.NegativeInfinity;
                capturedPressFrame[i] = Time.frameCount;
            }
            LastPressedAt = double.NegativeInfinity;
            ConsumePress(null);
        }
    }
}
