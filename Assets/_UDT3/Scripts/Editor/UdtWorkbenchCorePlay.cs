#if UNITY_EDITOR
using System;
using System.IO;
using System.Security.Cryptography;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;
using UDT3.UI;

namespace UDT3.EditorTools
{
    [InitializeOnLoad]
    public static class UdtWorkbenchCorePlay
    {
        public const string ScenePath = "Assets/_UDT3/Scenes/CoreWorkbenchPlayTest.unity";
        private const string Key = "UDT3.Workbench.Core.";
        static UdtWorkbenchCorePlay()
        {
            EditorApplication.playModeStateChanged += Changed;
            EditorApplication.update += RestoreCancelled;
        }
        public static string SavePath(string eventId)
        {
            if (string.IsNullOrWhiteSpace(eventId) || eventId.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || eventId.Contains("/") || eventId.Contains("\\") || eventId.Contains(".."))
                throw new ArgumentException("잘못된 테스트 Event ID");
            return Path.Combine(Application.persistentDataPath, "Technical", "TestWorkbench", "cores", eventId + ".json");
        }
        public static void Start(CoreEventDefinition definition, bool resume, int stat)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling) return;
            try
            {
                string validation = UdtTestWorkbench.ValidateTarget(definition);
                if (!validation.StartsWith("PASS", StringComparison.Ordinal)) throw new InvalidOperationException(validation);
                AssetDatabase.SaveAssetIfDirty(definition);
                if (!PrepareScene()) return;
                string source = AssetDatabase.GetAssetPath(definition), path = SavePath(definition.EventId.Value);
                if (resume && !File.Exists(path)) throw new InvalidOperationException("선택한 Core의 작업실 저장이 없습니다. 새 테스트를 먼저 실행하세요.");
                SessionState.SetString(Key + "Asset", source);
                SessionState.SetInt(Key + "Stat", Mathf.Clamp(stat, 10, 100));
                SessionState.SetBool(Key + "Resume", resume);
                SessionState.SetString(Key + "PreviousStart", AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene));
                SessionState.SetBool(Key + "Pending", true);
                EditorSceneManager.playModeStartScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath);
                EditorApplication.EnterPlaymode();
            }
            catch (Exception e) { Debug.LogError("[UDT3 작업실] " + e.Message); }
        }
        public static bool PrepareScene()
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null) return true;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return false;
            var setup = EditorSceneManager.GetSceneManagerSetup();
            try
            {
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                if (!EditorSceneManager.SaveScene(scene, ScenePath)) throw new IOException("작업실 테스트 씬 저장 실패");
            }
            finally
            {
                if (setup.Length > 0 && Array.Exists(setup, s => s.isLoaded && s.isActive) && Array.TrueForAll(setup, s => !string.IsNullOrEmpty(s.path))) EditorSceneManager.RestoreSceneManagerSetup(setup);
                else EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            }
            return true;
        }
        private static void Changed(PlayModeStateChange change)
        {
            if (change == PlayModeStateChange.EnteredEditMode) { RestoreStart(); return; }
            if (change != PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool(Key + "Pending", false)) return;
            SessionState.SetBool(Key + "Pending", false);
            GameObject host = null;
            CoreEventDefinition clone = null;
            try
            {
                string source = SessionState.GetString(Key + "Asset", "");
                var asset = AssetDatabase.LoadAssetAtPath<CoreEventDefinition>(source);
                if (asset == null) throw new InvalidOperationException("편집 자산을 찾을 수 없습니다.");
                clone = UnityEngine.Object.Instantiate(asset); clone.hideFlags = HideFlags.DontSave;
                bool resume = SessionState.GetBool(Key + "Resume", false);
                string path = SavePath(clone.EventId.Value), fingerprint = Fingerprint(source);
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                RunState state;
                if (resume)
                {
                    if (!File.Exists(path + ".source") || File.ReadAllText(path + ".source") != fingerprint)
                        throw new InvalidOperationException("저장 이후 Core 자산이 변경됐습니다. 현재 편집 결과는 새 테스트로 확인하세요. 이전 기록은 보존됩니다.");
                    if (!RunStateFileStore.TryLoad(path, out state, out _)) throw new IOException("전용 Core 저장을 읽지 못했습니다. Console 로그를 확인하세요.");
                }
                else
                {
                    string stamp = DateTime.UtcNow.Ticks.ToString();
                    foreach (string suffix in new[] { "", ".bak", ".tmp", ".source" })
                        if (File.Exists(path + suffix)) File.Copy(path + suffix, path + "." + stamp + suffix + ".previous", false);
                    state = RunState.CreateDebugInitialState(clone.EventId.Value, clone.OpeningNodeId.Value);
                    foreach (string statId in new[] { "STAT_STAMINA", "STAT_KNOWLEDGE", "STAT_AGILITY", "STAT_CRAFT", "STAT_OBSERVATION", "STAT_EMPATHY", "STAT_LEADERSHIP", "STAT_CREATIVITY", "STAT_INTUITION" })
                        if (!state.PlayerState.SetStatValueForDebug(statId, SessionState.GetInt(Key + "Stat", 10))) throw new InvalidOperationException("검수 능력 초기화 실패: " + statId);
                }
                host = new GameObject("UDT3 Workbench Core"); host.SetActive(false);
                var cameraObject = new GameObject("Workbench Camera"); cameraObject.transform.SetParent(host.transform);
                var camera = cameraObject.AddComponent<Camera>(); camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = GameGuiTheme.SceneColor; camera.cullingMask = 0;
                var controller = host.AddComponent<UdtWorkbenchCoreHost>(); controller.Definition = clone;
                var runner = host.AddComponent<CoreEventRunner>(); var view = host.AddComponent<CorePresentationView>();
                bool Writer(RunState value, string reason) => RunStateFileStore.TrySave(value, path, out _);
                if (!runner.TryInitializeOwnedSession(clone, state, resume, Writer, out string bootReason)) throw new InvalidOperationException(bootReason);
                view.BindRunner(runner, AssetDatabase.LoadAssetAtPath<GameTypography>("Assets/_UDT3/UI/GameTypography.asset"), () => { view.enabled = false; controller.Completed = true; });
                if (!resume)
                {
                    if (!Writer(state, "WORKBENCH_START")) throw new IOException("전용 테스트 저장 실패");
                    File.WriteAllText(path + ".source", fingerprint);
                }
                host.SetActive(true);
                Debug.Log("[UDT3 작업실] 선택 자산 테스트 | " + source + " | 저장: " + path + " | Resume:" + resume);
            }
            catch (Exception e)
            {
                if (host != null) UnityEngine.Object.DestroyImmediate(host);
                else if (clone != null) UnityEngine.Object.DestroyImmediate(clone);
                Debug.LogError("[UDT3 작업실] Core 테스트 실패: " + e.Message);
                EditorApplication.ExitPlaymode();
            }
        }
        public static string Fingerprint(string source)
        {
            using (var hash = SHA256.Create()) return BitConverter.ToString(hash.ComputeHash(File.ReadAllBytes(source))).Replace("-", "").ToLowerInvariant();
        }
        private static void RestoreCancelled()
        {
            if (SessionState.GetBool(Key + "Pending", false) && !EditorApplication.isPlayingOrWillChangePlaymode && !EditorApplication.isCompiling && !EditorApplication.isUpdating)
            { SessionState.SetBool(Key + "Pending", false); RestoreStart(); }
        }
        private static void RestoreStart()
        {
            if (!SessionState.GetBool(Key + "Restore", false) && !SessionState.GetBool(Key + "Pending", false) && SessionState.GetString(Key + "Asset", "") == "") return;
            string path = SessionState.GetString(Key + "PreviousStart", "");
            EditorSceneManager.playModeStartScene = path == "" ? null : AssetDatabase.LoadAssetAtPath<SceneAsset>(path);
            SessionState.EraseString(Key + "Asset"); SessionState.EraseString(Key + "PreviousStart");
            SessionState.EraseBool(Key + "Pending"); SessionState.EraseBool(Key + "Restore");
        }
    }
    public sealed class UdtWorkbenchCoreHost : MonoBehaviour
    {
        public CoreEventDefinition Definition;
        public bool Completed;
        private void OnGUI()
        {
            if (!Completed) return;
            GUI.Box(new Rect(Screen.width * .25f, Screen.height * .35f, Screen.width * .5f, 120), "선택 Core 테스트 완료 · Stop 후 데이터 수정 / 메모");
            if (GUI.Button(new Rect(Screen.width * .35f, Screen.height * .35f + 55, Screen.width * .3f, 40), "작업실로 돌아가기")) EditorApplication.ExitPlaymode();
        }
        private void OnDestroy() { if (Definition != null) DestroyImmediate(Definition); }
    }
}
#endif
