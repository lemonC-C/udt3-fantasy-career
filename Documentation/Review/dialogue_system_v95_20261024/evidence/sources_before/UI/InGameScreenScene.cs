using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace UDT3.UI
{
    // Presentation destinations only. These names never enter RunState or save files.
    public enum InGameScreenKind
    {
        Home, Visit, Results, CoreEvents, Combat, Exploration, Quests, SeasonEvents, ReturnEvents
    }

    /// <summary>A scene supplies editable visuals, without owning a second game session.</summary>
    public sealed class InGameScreenScene : MonoBehaviour
    {
        public const string Folder = "Assets/_UDT3/Scenes/InGame/";
        public InGameScreenKind kind;
        private static bool loadingSession;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetSessionLoader() => loadingSession = false;

        public static string ScenePath(InGameScreenKind value) => Folder + new[] {
            "10_Home", "11_Visit", "12_Results", "13_CoreEvents", "14_Combat",
            "15_Exploration", "16_Quests", "17_SeasonEvents", "18_ReturnEvents"
        }[(int)value] + ".unity";

        public static string DisplayName(InGameScreenKind value) => new[] {
            "홈 · 달력 · 활동 메뉴", "방문 · 월드맵 · NPC 대화", "활동 결과",
            "코어이벤트", "전투 · 데모 종료", "탐방", "의뢰 · 공동작업", "계절이벤트", "귀환이벤트"
        }[(int)value];

        public static InGameScreenKind Resolve(string channel, string group)
        {
            group = group ?? "";
            if (channel == "Core")
                return group.StartsWith("Season", StringComparison.Ordinal) ? InGameScreenKind.SeasonEvents :
                    group.StartsWith("Return", StringComparison.Ordinal) ? InGameScreenKind.ReturnEvents : InGameScreenKind.CoreEvents;
            if (group.StartsWith("Memory Combat", StringComparison.Ordinal) || group.StartsWith("Combat", StringComparison.Ordinal))
                return InGameScreenKind.Combat;
            if (group.StartsWith("Demo Ending", StringComparison.Ordinal))
                return group.Contains("FaintNotice") || group.Contains("RecoveryDialogue") ? InGameScreenKind.Visit : InGameScreenKind.Combat;
            if (group == "Chief Choices" || group == "Chief Dialogue" || group.StartsWith("Visit ", StringComparison.Ordinal) || group == "Activity Cards · VISIT")
                return InGameScreenKind.Visit;
            if (group == "Life · Results") return InGameScreenKind.Results;
            if (group == "Life · Quests") return InGameScreenKind.Quests;
            if (group == "Life · Exploration") return InGameScreenKind.Exploration;
            if (group == "Activity Cards · EXPLORE") return InGameScreenKind.Exploration;
            if (group == "Activity Cards · QUEST") return InGameScreenKind.Quests;
            return InGameScreenKind.Home;
        }

        private IEnumerator Start()
        {
            // Direct Play from a presentation scene still enters the existing saved session.
            // The presentation scene must never create its own RunState, camera or EventSystem.
            if (FindAnyObjectByType<InGameSceneHost>() != null || loadingSession) yield break;
            loadingSession = true;
            SceneFlowCurtain.Get().Set(1);
            var scene = SceneManager.GetSceneByPath(FlowSceneController.ScenePath(GameFlowScreen.Life));
            if (!scene.isLoaded)
            {
                var load = Load(FlowSceneController.ScenePath(GameFlowScreen.Life));
                if (load != null) yield return load;
            }
            loadingSession = false;
        }

        internal static AsyncOperation Load(string path)
        {
#if UNITY_EDITOR
            return UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(path, new LoadSceneParameters(LoadSceneMode.Additive));
#else
            int index = SceneUtility.GetBuildIndexByScenePath(path);
            if (index < 0) throw new InvalidOperationException("빌드에 포함된 화면을 찾을 수 없습니다: " + path);
            return SceneManager.LoadSceneAsync(index, LoadSceneMode.Additive);
#endif
        }
    }
}
