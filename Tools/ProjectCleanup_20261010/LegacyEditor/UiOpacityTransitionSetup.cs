#if UNITY_EDITOR
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UDT3.UI;
namespace UDT3.EditorTools{public static class UiOpacityTransitionSetup{
public static void Execute(){RoutineDialogueAudit.RequireIsolated();int deleted=0;foreach(var screen in new[]{GameFlowScreen.Boot,GameFlowScreen.Title,GameFlowScreen.CharacterCreation,GameFlowScreen.Prologue,GameFlowScreen.Life}){
var scene=EditorSceneManager.OpenScene(FlowSceneController.ScenePath(screen));var roots=scene.GetRootGameObjects();
foreach(var node in roots.SelectMany(x=>x.GetComponentsInChildren<SceneUiControl>(true)).Where(x=>x.key.EndsWith("/PageBody/Label/1")).ToArray()){Object.DestroyImmediate(node.gameObject);deleted++;}
foreach(var c in roots.SelectMany(x=>x.GetComponentsInChildren<SceneUiControl>(true)).Where(x=>x.overrideImageColor && (x.kind=="Panel" || x.kind=="Button"))){var color=c.imageColor;if(color.a>=.5f && color.a<1){color.a=.9f;c.imageColor=color;if(c.image!=null)c.image.color=color;}}
foreach(var image in roots.SelectMany(x=>x.GetComponentsInChildren<Image>(true))){var col=image.color;var c=image.GetComponentInParent<SceneUiControl>();bool white=col.r>.95f && col.g>.95f && col.b>.95f;bool card=c!=null && c.image==image && (c.kind=="Panel" || c.kind=="Button");if(col.a>=.5f && col.a<1 && (white || card)){col.a=.9f;image.color=col;if(c!=null && c.overrideImageColor){c.imageColor=col;}}}
var flow=roots.SelectMany(x=>x.GetComponentsInChildren<FlowSceneController>(true)).First();flow.screenFadeOut=2;flow.screenFadeIn=2;flow.bgmFadeIn=1;
if(screen==GameFlowScreen.Life){var menu=flow.GetComponentInChildren<LifeMenuView>(true);menu.popupOpacity=.9f;var colors=menu.menuButton.colors;colors.disabledColor=colors.normalColor;menu.menuButton.colors=colors;PrefabUtility.SaveAsPrefabAsset(menu.gameObject,"Assets/_UDT3/Prefabs/SceneUI/Life/Life Menu · 저장과 설정.prefab");}
EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
}Debug.Log("[UDT3] UI OPACITY AND TRANSITION SETUP PASS | White90 | MenuDisabledColorStable | RemovedPageHeadings="+deleted+" | LocationBlack2 | UI1");}
}}
#endif