#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UDT3.UI;
namespace UDT3.EditorTools {
public static class DateHeaderCleanupSetup {
public static void Execute(){
RoutineDialogueAudit.RequireIsolated();
var scene=EditorSceneManager.OpenScene(FlowSceneController.ScenePath(GameFlowScreen.Life));
int removed=0, dates=0;
foreach(var renderer in scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<SceneUiRenderer>(true)).Where(x=>x.channel=="Life")){
renderer.BindAuthoredControls();
var nodes=renderer.GetComponentsInChildren<SceneUiControl>(true);
foreach(var node in nodes.Where(x=>x.key.Contains("/DrawPresentationLayout/Image/"))){Object.DestroyImmediate(node.gameObject);removed++;}
foreach(var label in nodes.Where(x=>x!=null && x.key.EndsWith("/PageBody/Label/0"))){
var panel=nodes.First(x=>x!=null && x.key==label.group+"/PageBody/Panel/0");
var style=new GUIStyle{font=label.label.font,fontSize=32};
var settings=label.label.GetGenerationSettings(Vector2.zero);settings.fontSize=45;settings.horizontalOverflow=HorizontalWrapMode.Overflow;label.label.fontSize=45;label.label.horizontalOverflow=HorizontalWrapMode.Overflow;float width=Mathf.Ceil(new GUIStyle{font=label.label.font,fontSize=45,wordWrap=false}.CalcSize(new GUIContent(label.label.text)).x)+20;
var rect=panel.GetComponent<RectTransform>();panel.generatedSize=new Vector2(width,54*1920f/1120);panel.positionOffset=panel.sizeOffset=Vector2.zero;rect.sizeDelta=panel.generatedSize;
label.generatedPosition=new Vector2(4*1920f/1120,0);label.generatedSize=new Vector2(width-8*1920f/1120,panel.generatedSize.y);label.generatedFontSize=label.fontSizeOverride=45;label.positionOffset=label.sizeOffset=Vector2.zero;label.label.fontSize=45;label.label.resizeTextForBestFit=false;label.label.alignment=TextAnchor.MiddleCenter;label.label.horizontalOverflow=HorizontalWrapMode.Overflow;
var lr=label.GetComponent<RectTransform>();lr.anchoredPosition=label.generatedPosition;lr.sizeDelta=label.generatedSize;dates++;
}
}
EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
Debug.Log("[UDT3] DATE HEADER CLEANUP PASS | Removed="+removed+" | Dates="+dates+" | DateFont45 | HorizontalPadding7px");
}
}}
#endif