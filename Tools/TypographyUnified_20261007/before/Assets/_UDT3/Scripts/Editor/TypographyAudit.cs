#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UDT3.DebugTools;
using UDT3.Runtime;
using UDT3.UI;

namespace UDT3.EditorTools
{
    /// <summary>Read-only font packaging and scene wiring audit. Does not enter Play or access saves.</summary>
    public static class TypographyAudit
    {
        private const string AssetPath = "Assets/_UDT3/UI/GameTypography.asset";
        private const string BootstrapPath = "Assets/Scenes/Bootstrap.unity";
        private const string LifeScenePath = "Assets/_UDT3/Scenes/HalfMonthPlanPlayTest.unity";
        private static readonly string[] FontPaths =
        {
            "Assets/_UDT3/UI/Fonts/케리스 케듀체/KERISKEDU_B.ttf",
            "Assets/_UDT3/UI/Fonts/케리스 케듀체/KERISKEDU_Line.ttf",
            "Assets/_UDT3/UI/Fonts/케리스 케듀체/KERISKEDU_R.ttf",
            "Assets/_UDT3/UI/Fonts/학교안심 알림장/Hakgyoansim Allimjang TTF R.ttf"
        };

        [MenuItem("UDT3/Debug/UI/Run Typography Audit")]
        public static void Execute()
        {
            Require(!Application.isPlaying, "Typography foundation audit requires Edit mode.");
            GameTypography typography = AssetDatabase.LoadAssetAtPath<GameTypography>(AssetPath);
            Require(typography != null, "Shared typography asset is missing.");
            typography.Validate();
            Font[] fonts = { typography.TitleFont, typography.OutlineTitleFont, typography.InterfaceFont, typography.StoryFont };
            GameTextRole[] roles = { GameTextRole.Title, GameTextRole.OutlineTitle, GameTextRole.Interface, GameTextRole.Story };
            for (int i = 0; i < FontPaths.Length; i++)
            {
                Require(fonts[i] != null && AssetDatabase.GetAssetPath(fonts[i]) == FontPaths[i], "Unexpected font asset for " + roles[i]);
                TrueTypeFontImporter importer = AssetImporter.GetAtPath(FontPaths[i]) as TrueTypeFontImporter;
                Require(importer != null, "Font importer is missing: " + FontPaths[i]);
                Require(importer.includeFontData, "Font data must be embedded for builds: " + FontPaths[i]);
                GUIStyle styled = typography.CreateStyle(new GUIStyle { fontSize = 17, wordWrap = true }, roles[i]);
                Require(styled.font == fonts[i] && styled.fontStyle == FontStyle.Normal && styled.fontSize == 17 && styled.wordWrap,
                    "Typography changed text layout settings or synthesized a weight.");
            }

            AuditScene(BootstrapPath, typography, true);
            AuditScene(LifeScenePath, typography, false);
            Debug.Log("[UDT3] TYPOGRAPHY AUDIT PASS | Fonts:4 | EmbeddedFontData:PASS | Title:KERISKEDU_B" +
                " | Interface:KERISKEDU_R | Story:Allimjang_R | Outline:AVAILABLE | BootstrapUi:1" +
                " | SceneDependencies:PASS | GameplayAndSave:UNCHANGED");
        }

        private static void AuditScene(string path, GameTypography typography, bool bootstrap)
        {
            var dependencies = new HashSet<string>(AssetDatabase.GetDependencies(path, true), StringComparer.Ordinal);
            Require(dependencies.Contains(AssetPath), "Scene does not retain the typography asset for builds: " + path);
            foreach (string font in FontPaths) Require(dependencies.Contains(font), "Scene build dependency is missing: " + font);

            Scene scene = SceneManager.GetSceneByPath(path);
            bool opened = !scene.IsValid() || !scene.isLoaded;
            Scene previousActive = SceneManager.GetActiveScene();
            try
            {
                if (opened) scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
                int count = 0;
                foreach (GameObject root in scene.GetRootGameObjects())
                {
                    if (bootstrap)
                    {
                        foreach (CoreEventMinimalUiController ui in root.GetComponentsInChildren<CoreEventMinimalUiController>(true))
                        {
                            count++;
                            Require(ui.Typography == typography, "Bootstrap Core UI has a different font set.");
                            SerializedObject data = new SerializedObject(ui);
                            Require(data.FindProperty("runner").objectReferenceValue is CoreEventRunner &&
                                data.FindProperty("explicitlyBound").boolValue, "Bootstrap UI must bind its existing runner.");
                        }
                    }
                    else
                    {
                        foreach (HalfMonthPlanPlayTest plan in root.GetComponentsInChildren<HalfMonthPlanPlayTest>(true))
                        {
                            count++;
                            SerializedProperty reference = new SerializedObject(plan).FindProperty("typography");
                            Require(reference != null && reference.objectReferenceValue == typography,
                                "Life UI must use the same project font set.");
                        }
                    }
                }
                Require(count == 1, "Scene requires exactly one bound presentation controller: " + path);
            }
            finally
            {
                if (opened && scene.IsValid()) EditorSceneManager.CloseScene(scene, true);
                if (previousActive.IsValid() && previousActive.isLoaded) SceneManager.SetActiveScene(previousActive);
            }
        }

        private static void Require(bool condition, string reason)
        { if (!condition) throw new InvalidOperationException("Typography audit: " + reason); }
    }
}
#endif
