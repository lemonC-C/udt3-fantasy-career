#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UDT3.Runtime;

namespace UDT3.EditorTools
{
    [InitializeOnLoad]
    public static class VisitPurchasePlayTestMenu
    {
        public const string ScenePath = "Assets/_UDT3/Scenes/VisitPurchasePlayTest.unity";
        public const string SaveFileName = "visit_purchase_slot0.json";
        private const string Pending = "UDT3.VisitPurchaseMenu.Pending", Previous = "UDT3.VisitPurchaseMenu.Previous";
        static VisitPurchasePlayTestMenu()
        {
            EditorApplication.playModeStateChanged += s => { if (s == PlayModeStateChange.EnteredEditMode) Restore(); };
        }
        [MenuItem("UDT3/Play Tests/방문 책 구입·수련 해금 테스트 (별도 저장·240G)")]
        public static void StartTest()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling) return;
            string path = Path.Combine(Application.persistentDataPath, RunStateFileStore.DebugFolderName, SaveFileName);
            if (!File.Exists(path) && !File.Exists(path + ".bak") && !File.Exists(path + ".tmp"))
                if (!RunStateFileStore.TrySave(VisitPurchaseAudit.NewFixture(240, applyFirst: false), path, out _))
                    throw new InvalidOperationException("Purchase fixture save failed.");
            var scene = AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath);
            if (scene == null) throw new InvalidOperationException("Purchase test scene missing.");
            SessionState.SetString(Previous, AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene));
            SessionState.SetBool(Pending, true); EditorSceneManager.playModeStartScene = scene;
            EditorApplication.EnterPlaymode();
        }
        private static void Restore()
        {
            if (!SessionState.GetBool(Pending, false)) return;
            string prior = SessionState.GetString(Previous, "");
            EditorSceneManager.playModeStartScene = prior == "" ? null : AssetDatabase.LoadAssetAtPath<SceneAsset>(prior);
            SessionState.EraseBool(Pending); SessionState.EraseString(Previous);
        }
    }
}
#endif
