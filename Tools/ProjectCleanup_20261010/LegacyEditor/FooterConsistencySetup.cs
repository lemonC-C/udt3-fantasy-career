#if UNITY_EDITOR
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UDT3.UI;
namespace UDT3.EditorTools { public static class FooterConsistencySetup {
public static void Execute(){RoutineDialogueAudit.RequireIsolated();DateHeaderCleanupSetup.Execute();var sprite=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_UDT3/UI/Menu/White Rounded.png");int count=0;
foreach(var screen in new[]{GameFlowScreen.Title,GameFlowScreen.CharacterCreation,GameFlowScreen.Prologue,GameFlowScreen.Life}){
var scene=EditorSceneManager.OpenScene(FlowSceneController.ScenePath(screen));
foreach(var node in scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<SceneUiControl>(true)).Where(x=>x.label!=null && x.label.text=="직전 일정 복사").ToArray())Object.DestroyImmediate(node.gameObject);
foreach(var button in scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<Button>(true)).Where(x=>x.GetComponentInParent<FlowFooterRow>()!=null || x.GetComponent<SceneUiControl>()?.key.Contains("BottomButton")==true)){
var image=button.targetGraphic as Image;if(image==null)continue;image.sprite=sprite;image.type=Image.Type.Sliced;image.color=new Color(1,1,1,.9f);var control=button.GetComponent<SceneUiControl>();if(control!=null){control.spriteOverride=sprite;control.overrideImageColor=true;control.imageColor=image.color;control.overrideTextColor=true;control.textColor=GameGuiTheme.Ink;}
foreach(var text in button.GetComponentsInChildren<Text>(true)){text.color=GameGuiTheme.Ink;text.fontSize=28;text.resizeTextForBestFit=false;text.alignment=TextAnchor.MiddleCenter;if(control!=null)control.fontSizeOverride=28;}
if(button.GetComponent<FlowButtonPressFeedback>()==null)button.gameObject.AddComponent<FlowButtonPressFeedback>();count++;
}
if(screen==GameFlowScreen.Life){var menu=Object.FindAnyObjectByType<LifeMenuView>();PrefabUtility.SaveAsPrefabAsset(menu.gameObject,"Assets/_UDT3/Prefabs/SceneUI/Life/Life Menu · 저장과 설정.prefab");}
EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
}
Debug.Log("[UDT3] FOOTER CONSISTENCY SETUP PASS | RoundedWhite65 | Date45Centered | PreviousScheduleCopyRemoved | Buttons="+count);
}
}}
#endif