#if UNITY_EDITOR
using System;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UDT3.Core;
using UDT3.DebugTools;
using UDT3.Runtime;
using UDT3.State;
using UDT3.UI;

namespace UDT3.EditorTools
{
    /// <summary>Saved completion gates gameplay; only standalone rehearsals may use explicit scene prerequisites.</summary>
    public static class ScenePrerequisiteAudit
    {
        private const string Prologue = "FLAG_PROLOGUE_COMPLETE";

        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated();
            Require(!Application.isPlaying, "Prerequisite audit requires Edit mode.");
            var definition = AssetDatabase.LoadAssetAtPath<CoreEventCatalog>("Assets/_UDT3/Data/System/CoreEventCatalog.asset")?.FindDefaultEvent();
            if (definition == null)
                definition = AssetDatabase.FindAssets("t:CoreEventDefinition")
                    .Select(id => AssetDatabase.LoadAssetAtPath<CoreEventDefinition>(AssetDatabase.GUIDToAssetPath(id)))
                    .FirstOrDefault(x => x != null && x.EventId.Value == "EV_CORE_C01");
            Require(definition != null, "Existing C01 definition missing.");

            var owner = new GameObject("Saved prerequisite audit") { hideFlags = HideFlags.HideAndDontSave };
            owner.SetActive(false);
            try
            {
                var plan = owner.AddComponent<HalfMonthPlanPlayTest>();
                var host = owner.AddComponent<LifeCorePlayTest>();
                var state = RunState.CreateDebugInitialState(definition.EventId.Value, definition.OpeningNodeId.Value);
                typeof(HalfMonthPlanPlayTest).GetField("lifeRunState", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(plan, state);
                var hostProperties = new SerializedObject(host);
                hostProperties.FindProperty("planUi").objectReferenceValue = plan;
                hostProperties.ApplyModifiedPropertiesWithoutUndo();
                var check = typeof(LifeCorePlayTest).GetMethod("HasSchedulePrerequisite", BindingFlags.Instance | BindingFlags.NonPublic);
                Require(check != null, "Saved prerequisite resolver missing.");
                Func<string, bool> satisfied = id => (bool)check.Invoke(host, new object[] { id });

                SetContext(plan, true);
                SetTestFlags(host, false);
                state.MemoryState.SetGlobalTag(new StableId(Prologue), true, out _);
                CheckWithoutWrites(state, () => Require(satisfied(Prologue), "Real saved prologue flag must work without test flags."));

                state.MemoryState.SetGlobalTag(new StableId(Prologue), false, out _);
                SetTestFlags(host, true);
                CheckWithoutWrites(state, () => Require(!satisfied(Prologue), "Real flow must reject a missing saved flag despite the test list."));

                SetContext(plan, false);
                CheckWithoutWrites(state, () => Require(satisfied(Prologue), "Standalone rehearsal must retain its explicit fallback."));
                Require(!state.MemoryState.ContainsGlobalTag(Prologue), "Rehearsal fallback wrote a fake prologue completion.");

                SetTestFlags(host, false);
                CheckWithoutWrites(state, () => Require(!satisfied(Prologue), "A missing saved flag and missing test flag must fail."));

                // Real C01/C02 data retain their two distinct gates: saved global completion and prior event completion.
                var calendarData = AssetDatabase.LoadAssetAtPath<LifeCalendarDefinition>("Assets/_UDT3/Data/System/LifeCalendar.asset");
                var schedule = AssetDatabase.LoadAssetAtPath<LifeCoreScheduleDefinition>("Assets/_UDT3/Data/System/LifeCoreSchedule_Phase7Seed.asset");
                Require(calendarData != null && schedule != null, "Existing C01/C02 schedule missing.");
                var calendar = calendarData.CreateCalendar();
                schedule.Validate(calendar);
                var c01 = schedule.Entries.FirstOrDefault(x => x.CoreEvent.EventId.Value == "EV_CORE_C01");
                var c02 = schedule.Entries.FirstOrDefault(x => x.CoreEvent.EventId.Value == "EV_CORE_C02");
                Require(c01 != null && c02 != null && c01.RequiredFlagIds.Any(x => x.Value == Prologue) &&
                    c02.RequiredEventIds.Any(x => x.Value == "EV_CORE_C01"), "C01/C02 approved prerequisites changed.");
                Require(state.PlayerState.TrySetBirthday(calendar, 3, 5), "Valid calendar birthday rejected.");
                state.CaptureCalendarPlacements(SeededCoreCalendarResolver.Create(schedule, calendar, state));
                int first = state.CalendarPlacements.Find(c01.CoreEvent.EventId.Value).HalfMonthOffset;
                int second = state.CalendarPlacements.Find(c02.CoreEvent.EventId.Value).HalfMonthOffset;
                SetContext(plan, true);
                Require(LifeCoreScheduleResolver.Evaluate(schedule, calendar, first, true, _ => false, satisfied, state).Status == LifeCoreScheduleStatus.MissingPrerequisite,
                    "C01 missing real prologue completion must remain blocked.");
                state.MemoryState.SetGlobalTag(new StableId(Prologue), true, out _);
                Require(LifeCoreScheduleResolver.Evaluate(schedule, calendar, first, true, _ => false, satisfied, state).Status == LifeCoreScheduleStatus.Due,
                    "C01 saved prologue completion did not satisfy its real schedule.");
                // C02 opens only after C01 completion; missing C01 remains blocked.
                Require(LifeCoreScheduleResolver.Evaluate(schedule, calendar, second, true, id => id == "EV_CORE_C01", satisfied, state).Status == LifeCoreScheduleStatus.Due,
                    "C02 must require completed C01 and become due when it is present.");
                Require(LifeCoreScheduleResolver.Evaluate(schedule, calendar, second, true, _ => false, satisfied, state).Status == LifeCoreScheduleStatus.Overdue,
                    "C02 accepted a missing C01 completion.");
                Debug.Log("[UDT3] SCENE PREREQUISITE AUDIT PASS | SavedFlagFirst | GameplayRejectsTestFallback | RehearsalPreserved | NoTagWrites | C01C02Gates");
            }
            finally { UnityEngine.Object.DestroyImmediate(owner); }
        }

        public static void AuthorCurrentScene()
        {
            RoutineDialogueAudit.RequireIsolated();
            Execute();
            var scene = EditorSceneManager.OpenScene(FlowSceneController.ScenePath(GameFlowScreen.Life));
            int removed = RemoveCurrentSceneTemporaryFlags();
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[UDT3] CURRENT SCENE PREREQUISITE CLEANUP PASS | RemovedTemporaryPrologueFlags:" + removed);
        }

        /// <summary>Operate only on loaded current gameplay scene; do not touch standalone rehearsal fixtures.</summary>
        public static int RemoveCurrentSceneTemporaryFlags()
        {
            RoutineDialogueAudit.RequireIsolated();
            Require(!Application.isPlaying, "Cannot author prerequisites during Play.");
            var scene = SceneManager.GetActiveScene();
            Require(scene.path == FlowSceneController.ScenePath(GameFlowScreen.Life), "Only current 04_InGame can be cleaned.");
            var hosts = scene.GetRootGameObjects().SelectMany(x => x.GetComponentsInChildren<LifeCorePlayTest>(true)).ToArray();
            Require(hosts.Length > 0, "Current gameplay life host missing.");
            foreach (var host in hosts)
            {
                var properties = new SerializedObject(host);
                var plan = properties.FindProperty("planUi").objectReferenceValue as HalfMonthPlanPlayTest;
                Require(plan != null && plan.RequiresChiefOnboarding, "Production host must use real flow onboarding before removing temporary flags.");
            }
            int removed = 0;
            foreach (var host in hosts)
            {
                var properties = new SerializedObject(host);
                var flags = properties.FindProperty("testSatisfiedPrerequisites");
                for (int index = flags.arraySize - 1; index >= 0; index--)
                    if (flags.GetArrayElementAtIndex(index).FindPropertyRelative("value").stringValue == Prologue)
                    { flags.DeleteArrayElementAtIndex(index); removed++; }
                properties.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(host);
                PrefabUtility.RecordPrefabInstancePropertyModifications(host);
            }
            if (removed > 0) EditorSceneManager.MarkSceneDirty(scene);
            return removed;
        }

        private static void SetContext(HalfMonthPlanPlayTest plan, bool gameplay)
        {
            var properties = new SerializedObject(plan);
            properties.FindProperty("requireChiefOnboarding").boolValue = gameplay;
            properties.ApplyModifiedPropertiesWithoutUndo();
            Require(plan.RequiresChiefOnboarding == gameplay, "Flow context field did not apply.");
        }

        private static void SetTestFlags(LifeCorePlayTest host, bool included)
        {
            var properties = new SerializedObject(host);
            var flags = properties.FindProperty("testSatisfiedPrerequisites");
            flags.arraySize = included ? 1 : 0;
            if (included) flags.GetArrayElementAtIndex(0).FindPropertyRelative("value").stringValue = Prologue;
            properties.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void CheckWithoutWrites(RunState state, Action assertion)
        {
            string before = JsonUtility.ToJson(state);
            assertion();
            Require(JsonUtility.ToJson(state) == before, "Prerequisite check changed saved state.");
        }

        private static void Require(bool condition, string message)
        { if (!condition) throw new InvalidOperationException(message); }
    }
}
#endif
