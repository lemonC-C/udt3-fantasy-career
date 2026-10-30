#if UNITY_WEBGL && !UNITY_EDITOR
using System;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Scripting;

namespace UDT3.UI
{
    // Keep the player alive until its already-written save reaches IndexedDB.
    [Preserve]
    public sealed class WebDemoCompletionBridge : MonoBehaviour
    {
        private static WebDemoCompletionBridge instance;
        private bool waiting;
        private bool completed;
        private string bridgeFailure;

        [DllImport("__Internal")]
        private static extern void UDT3WebFlushDemo(string receiverName);

        public static void CompleteDemo()
        {
            if (instance == null)
            {
                var host = new GameObject("UDT3 Web Demo Completion");
                DontDestroyOnLoad(host);
                instance = host.AddComponent<WebDemoCompletionBridge>();
            }
            instance.RequestFlush();
        }

        private void RequestFlush()
        {
            if (waiting || completed) return;
            waiting = true;
            bridgeFailure = null;
            try
            {
                UDT3WebFlushDemo(gameObject.name);
            }
            catch (Exception error)
            {
                waiting = false;
                bridgeFailure = "브라우저 저장 확인을 시작하지 못했습니다. 창을 닫지 말고 다시 시도해 주세요.";
                Debug.LogError("[UDT3] Web demo persistence bridge: " + error, this);
            }
        }

        [Preserve]
        public void RetryPersistence(string unused)
        {
            RequestFlush();
        }

        [Preserve]
        public void OnPersistenceFailed(string message)
        {
            if (completed) return;
            waiting = false;
            Debug.LogError("[UDT3] Web demo save was not confirmed: " + message, this);
        }

        [Preserve]
        public void OnPersistenceSucceeded(string unused)
        {
            if (!waiting || completed) return;
            waiting = false;
            completed = true;
            Application.Quit();
        }

        private void OnGUI()
        {
            // Normal save errors use the browser panel. This covers an unavailable import.
            if (string.IsNullOrEmpty(bridgeFailure)) return;
            float width = Mathf.Min(520f, Screen.width - 32f);
            GUILayout.BeginArea(new Rect((Screen.width - width) / 2f, 24f, width, 140f), GUI.skin.box);
            GUILayout.Label(bridgeFailure);
            if (GUILayout.Button("저장 확인 다시 시도")) RequestFlush();
            GUILayout.EndArea();
        }

        private void OnDestroy()
        {
            if (instance == this) instance = null;
        }
    }
}
#endif
