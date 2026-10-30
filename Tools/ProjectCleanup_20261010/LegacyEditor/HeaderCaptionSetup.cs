#if UNITY_EDITOR
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UDT3.UI;
namespace UDT3.EditorTools { public static class HeaderCaptionSetup {
public static void Execute(){RoutineDialogueAudit.RequireIsolated();var scene=EditorSceneManager.OpenScene(FlowSceneController.ScenePath(GameFlowScreen.Life));var menu=Object.FindAnyObjectByType<LifeMenuView>();var caption=menu.menuButton.GetComponentInChildren<Text>(true);caption.text="메뉴";caption.fontSize=24;caption.resizeTextForBestFit=false;caption.horizontalOverflow=HorizontalWrapMode.Overflow;caption.verticalOverflow=VerticalWrapMode.Overflow;caption.color=Color.black;caption.rectTransform.sizeDelta=new Vector2(92,32);
int removed=0;
foreach(var renderer in scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<SceneUiRenderer>(true)).Where(x=>x.channel=="Life"))foreach(var node in renderer.GetComponentsInChildren<SceneUiControl>(true)){
if(node.key.EndsWith("/PageBody/Label/2")){node.key=node.group+"/PlayerNameHeader/Label/0";}
else if(node.key.EndsWith("/PageBody/Label/1") && (node.group.StartsWith("Chief") || node.label!=null && node.label.text=="촌장 이드로")){Object.DestroyImmediate(node.gameObject);removed++;continue;}
if(node.label!=null && node.key.Contains("/DrawResourceHeader/Label/") && int.TryParse(node.key.Substring(node.key.LastIndexOf('/')+1),out int i) && i%2==0){node.generatedFontSize=node.fontSizeOverride=24;node.label.fontSize=24;node.label.resizeTextForBestFit=false;}
}
PrefabUtility.SaveAsPrefabAsset(menu.gameObject,"Assets/_UDT3/Prefabs/SceneUI/Life/Life Menu · 저장과 설정.prefab");EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);Debug.Log("[UDT3] HEADER CAPTION SETUP PASS | Menu24 | ResourceTitles24 | ChiefHeadingRemoved="+removed);
}
}}
#endif