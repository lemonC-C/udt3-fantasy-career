using System;
using UnityEngine;
using UnityEngine.UI;
using UDT3.ExplorationPreview;
using UDT3.State;

namespace UDT3.UI
{
    /// <summary>Input and map output only. The life owner commits every movement and save.</summary>
    public sealed class ManualExplorationMapView : MonoBehaviour
    {
        private ExplorationTilemapPreview rendererView;
        private ExplorationDirectionalPad directionalPad;
        private readonly ExplorationCardinalKeyboard keyboard = new ExplorationCardinalKeyboard();
        private Canvas inputCanvas;
        private Func<int, int, bool> command;
        private double nextStep;
        private bool inputAllowed;
        public Texture MapTexture => rendererView?.EmbeddedTexture;
        public Vector3 ViewportPoint(Vector3 world)=>rendererView.EmbeddedViewportPoint(world);

        public void Configure(GameTypography fonts, Func<int, int, bool> move, Action pausedDirectionPress=null)
        {
            command = move;
            rendererView = gameObject.AddComponent<ExplorationTilemapPreview>();
            rendererView.InitializeEmbedded(fonts);
            var canvasObject = new GameObject("수동 탐방 · 네 방향키", typeof(RectTransform));
            canvasObject.transform.SetParent(transform, false);
            inputCanvas = canvasObject.AddComponent<Canvas>();
            inputCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            inputCanvas.sortingOrder = 11;
            var scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = .5f;
            canvasObject.AddComponent<GraphicRaycaster>();
            directionalPad = ExplorationDirectionalPad.Build(canvasObject.transform, fonts);
            directionalPad.NewPress += ()=>{if(!inputAllowed)pausedDirectionPress?.Invoke();};
            GameAspectRatio.ConstrainCanvas(inputCanvas);
            ResetInput();
        }

        public void Present(ExplorationMapState state, bool allowInput, bool showControlsWhilePaused=false)
        {
            rendererView.SetEmbeddedPose(state.Field, state.TileX, state.TileY, state.LayoutVersion);
            inputAllowed = allowInput;
            inputCanvas.gameObject.SetActive(allowInput || showControlsWhilePaused);
            if (!allowInput) ResetInput();
        }

        private void Update()
        {
            if (!inputAllowed || !Application.isFocused) { ResetInput(); return; }
            var direction = keyboard.ReadDirection(directionalPad);
            if (direction == Vector2Int.zero) return;
            double now=Time.realtimeSinceStartupAsDouble;
            if (rendererView.IsVisualStepInFlight) return;
            double step=rendererView.TileStepSeconds;
            nextStep=nextStep>0 && now-nextStep<step ? nextStep+step : now+step;
            keyboard.ConsumePress(directionalPad);
            command?.Invoke(direction.x, direction.y);
        }

        private void ResetInput()
        {
            directionalPad?.ResetInput();
            keyboard.ResetInput();
            nextStep = 0;
        }

        private void OnApplicationFocus(bool focused) { if (!focused) ResetInput(); }
        private void OnDisable() { inputAllowed = false; ResetInput(); }
    }
}
