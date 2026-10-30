#if UNITY_WEBGL && !UNITY_EDITOR
using System;
using System.Runtime.InteropServices;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Scripting;
using UnityEngine.UI;
using UDT3.UI;

namespace UDT3.Runtime
{
    // Web-only adapter. Name validation, birthday and save ownership stay in CharacterCreationView.
    [Preserve]
    public sealed class WebNameInputBridge : MonoBehaviour
    {
        private const string ReceiverName = "UDT3WebNameInput";
        private static WebNameInputBridge instance;

        [DllImport("__Internal")] private static extern int UDT3NameInput_Show(string json);
        [DllImport("__Internal")] private static extern int UDT3NameInput_Update(string json);
        [DllImport("__Internal")] private static extern int UDT3NameInput_Hide(string json);

        [Serializable] private sealed class InputRect { public float x, y, width, height; }
        [Serializable] private sealed class InputConfig
        {
            public string target = ReceiverName, requestId, value, placeholder, color;
            public int maxLength;
            public float fontSize;
            public InputRect rect;
        }
        [Serializable] private sealed class Request { public string requestId; }
        [Serializable] private sealed class NameChange { public string requestId, value; }
        [Serializable] private sealed class FocusChange { public string requestId; public bool focused; }

        private CharacterCreationView view;
        private FlowSceneController owner;
        private InputField field;
        private Text text;
        private Graphic placeholder;
        private InputPlaceholderOnFocus placeholderHelper;
        private bool originalPlaceholderHelperEnabled;
        private bool originalReadOnly, originalTextEnabled, originalPlaceholderEnabled;
        private bool ownsKeyboardCapture, originalKeyboardCapture, clientShown;
        private string requestId, lastConfig;
        private readonly Vector3[] corners = new Vector3[4];

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Bootstrap()
        {
            if (instance != null) return;
            var root = new GameObject(ReceiverName);
            instance = root.AddComponent<WebNameInputBridge>();
            DontDestroyOnLoad(root);
        }

        private void LateUpdate()
        {
            // A destroyed Unity object compares equal to null while its old DOM request still exists.
            if (!string.IsNullOrEmpty(requestId) && !CanDisplay()) Detach();
            if (field == null)
            {
                if (SceneManager.GetActiveScene().name != "02_CharacterCreation") return;
                // The view becomes ready only after Initialize has restored the existing session name.
                var candidate = FindAnyObjectByType<CharacterCreationView>();
                var flow = FindAnyObjectByType<FlowSceneController>();
                if (candidate == null || !candidate.isActiveAndEnabled || candidate.nameInput == null ||
                    flow == null || !flow.IsReady || flow.IsUiTransitioning ||
                    flow.screen != GameFlowScreen.CharacterCreation) return;
                Attach(candidate, flow);
            }
            if (!CanDisplay()) return;

            // The existing placeholder helper may refresh its enabled state later in the frame.
            // Suppress the Unity glyphs every frame so only the browser paints editable text.
            if (clientShown) SuppressUnityText();
            var config = BuildConfig();
            if (config == null) return;
            string json = JsonUtility.ToJson(config);
            try
            {
                if (!clientShown)
                {
                    clientShown = UDT3NameInput_Show(json) == 1;
                    if (clientShown)
                    {
                        field.readOnly = true;
                        SuppressUnityText();
                        lastConfig = json;
                    }
                }
                else if (!string.Equals(lastConfig, json, StringComparison.Ordinal))
                {
                    clientShown = UDT3NameInput_Update(json) == 1;
                    if (clientShown) lastConfig = json;
                }
            }
            catch (Exception) { clientShown = false; }
            if (!clientShown)
            {
                // A failed/missing host script must leave the original name field usable.
                RestoreKeyboardCapture();
                field.readOnly = originalReadOnly;
                if (text != null) text.enabled = originalTextEnabled;
                if (placeholder != null) placeholder.enabled = originalPlaceholderEnabled;
                if (placeholderHelper != null) placeholderHelper.enabled = originalPlaceholderHelperEnabled;
            }
        }

        private bool CanDisplay()
        {
            return view != null && view.isActiveAndEnabled && owner != null && owner.IsReady &&
                owner.screen == GameFlowScreen.CharacterCreation && !owner.IsUiTransitioning &&
                field != null && field.gameObject.activeInHierarchy && field.interactable;
        }

        private void Attach(CharacterCreationView candidate, FlowSceneController flow)
        {
            view = candidate;
            owner = flow;
            field = candidate.nameInput;
            text = field.textComponent;
            placeholder = field.placeholder;
            placeholderHelper = field.GetComponent<InputPlaceholderOnFocus>();
            originalPlaceholderHelperEnabled = placeholderHelper != null && placeholderHelper.enabled;
            originalReadOnly = field.readOnly;
            originalTextEnabled = text != null && text.enabled;
            originalPlaceholderEnabled = placeholder != null && placeholder.enabled;
            requestId = Guid.NewGuid().ToString("N");
            lastConfig = null;
            clientShown = false;
        }

        private void SuppressUnityText()
        {
            // The original helper also writes placeholder.enabled in LateUpdate.
            // Disable it only while the native field owns rendering, avoiding an order race.
            if (placeholderHelper != null) placeholderHelper.enabled = false;
            if (text != null) text.enabled = false;
            if (placeholder != null) placeholder.enabled = false;
        }

        private InputConfig BuildConfig()
        {
            if (Screen.width <= 0 || Screen.height <= 0) return null;
            var rectTransform = field.GetComponent<RectTransform>();
            if (rectTransform == null) return null;
            var canvas = field.GetComponentInParent<Canvas>();
            Camera camera = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay
                ? canvas.worldCamera : null;
            rectTransform.GetWorldCorners(corners);
            float left = float.PositiveInfinity, bottom = float.PositiveInfinity;
            float right = float.NegativeInfinity, top = float.NegativeInfinity;
            foreach (Vector3 corner in corners)
            {
                Vector2 screen = RectTransformUtility.WorldToScreenPoint(camera, corner);
                left = Mathf.Min(left, screen.x); right = Mathf.Max(right, screen.x);
                bottom = Mathf.Min(bottom, screen.y); top = Mathf.Max(top, screen.y);
            }
            if (right <= left || top <= bottom) return null;
            float fontPixels = 24;
            if (text != null)
            {
                Vector2 origin = RectTransformUtility.WorldToScreenPoint(camera, text.transform.position);
                Vector2 ascent = RectTransformUtility.WorldToScreenPoint(camera,
                    text.rectTransform.TransformPoint(Vector3.up * text.fontSize));
                fontPixels = Vector2.Distance(origin, ascent);
            }
            var hint = placeholder as Text;
            return new InputConfig {
                requestId = requestId,
                value = field.text ?? string.Empty,
                placeholder = hint != null ? hint.text : "이름을 입력하세요",
                maxLength = field.characterLimit > 0 ? field.characterLimit : 20,
                fontSize = fontPixels / Screen.height,
                color = "#" + ColorUtility.ToHtmlStringRGB(text != null ? text.color : Color.black),
                rect = new InputRect {
                    x = left / Screen.width, y = (Screen.height - top) / Screen.height,
                    width = (right - left) / Screen.width, height = (top - bottom) / Screen.height
                }
            };
        }

        [Preserve]
        public void ApplyName(string json)
        {
            if (!CanDisplay() || string.IsNullOrEmpty(json) || json.Length > 4096) return;
            try
            {
                var change = JsonUtility.FromJson<NameChange>(json);
                if (change == null || !string.Equals(change.requestId, requestId, StringComparison.Ordinal) ||
                    change.value == null) return;
                string value = change.value.Normalize(NormalizationForm.FormC);
                var filtered = new StringBuilder(value.Length);
                foreach (char character in value) if (!char.IsControl(character)) filtered.Append(character);
                value = filtered.ToString();
                int limit = field.characterLimit > 0 ? field.characterLimit : 20;
                if (value.Length > limit)
                {
                    value = value.Substring(0, limit);
                    if (value.Length > 0 && char.IsHighSurrogate(value[value.Length - 1]))
                        value = value.Substring(0, value.Length - 1);
                }
                // Legacy InputField still owns notifications and the existing confirmation reads this value.
                field.text = value;
                SuppressUnityText();
            }
            catch (Exception) { /* A malformed browser message must never expose a name in logs. */ }
        }

        [Preserve]
        public void SetFocus(string json)
        {
            if (!CanDisplay() || string.IsNullOrEmpty(json) || json.Length > 1024) return;
            try
            {
                var change = JsonUtility.FromJson<FocusChange>(json);
                if (change == null || !string.Equals(change.requestId, requestId, StringComparison.Ordinal)) return;
                if (change.focused)
                {
                    if (!ownsKeyboardCapture)
                    {
                        originalKeyboardCapture = WebGLInput.captureAllKeyboardInput;
                        ownsKeyboardCapture = true;
                    }
                    WebGLInput.captureAllKeyboardInput = false;
                }
                else RestoreKeyboardCapture();
            }
            catch (Exception) { RestoreKeyboardCapture(); }
        }

        private void RestoreKeyboardCapture()
        {
            if (!ownsKeyboardCapture) return;
            WebGLInput.captureAllKeyboardInput = originalKeyboardCapture;
            ownsKeyboardCapture = false;
        }

        private void Detach()
        {
            string oldRequestId = requestId;
            requestId = null; // Reject callbacks from a hidden or previous input before invoking JavaScript.
            RestoreKeyboardCapture();
            if (!string.IsNullOrEmpty(oldRequestId))
            {
                try { UDT3NameInput_Hide(JsonUtility.ToJson(new Request { requestId = oldRequestId })); }
                catch (Exception) { }
            }
            if (field != null) field.readOnly = originalReadOnly;
            if (text != null) text.enabled = originalTextEnabled;
            if (placeholder != null) placeholder.enabled = originalPlaceholderEnabled;
            if (placeholderHelper != null) placeholderHelper.enabled = originalPlaceholderHelperEnabled;
            view = null; owner = null; field = null; text = null; placeholder = null;
            placeholderHelper = null;
            clientShown = false; lastConfig = null;
        }

        private void OnDisable() { Detach(); }
        private void OnDestroy()
        {
            Detach();
            if (instance == this) instance = null;
        }
    }
}
#endif
