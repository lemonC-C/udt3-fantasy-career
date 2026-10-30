#if UNITY_EDITOR
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UDT3.UI;
namespace UDT3.EditorTools {public static class InstantNavigationSetup {
public static void Execute(){RoutineDialogueAudit.RequireIsolated();foreach(var screen in new[]{GameFlowScreen.Boot,GameFlowScreen.Title,GameFlowScreen.CharacterCreation,GameFlowScreen.Prologue,GameFlowScreen.Life}){var scene=EditorSceneManager.OpenScene(FlowSceneController.ScenePath(screen));foreach(var root in scene.GetRootGameObjects()){foreach(var settings in root.GetComponentsInChildren<FlowTransitionSettings>(true)){settings.fadeOut=settings.fadeIn=0;}foreach(var flow in root.GetComponentsInChildren<FlowSceneController>(true)){flow.screenFadeOut=flow.screenFadeIn=0;}foreach(var title in root.GetComponentsInChildren<TitleTextEntrance>(true)){title.backgroundWait=title.dimFadeSeconds=title.menuWait=title.menuFadeSeconds=0;}foreach(var boot in root.GetComponentsInChildren<BootLogoView>(true)){boot.appear=boot.disappear=0;}}EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);}Debug.Log("[UDT3] INSTANT NAVIGATION SETUP PASS | FiveScenes | ScreenFade0 | UI0 | AudioUnchanged");}
}}
#endif