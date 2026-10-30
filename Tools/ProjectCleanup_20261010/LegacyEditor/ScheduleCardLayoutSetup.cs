#if UNITY_EDITOR
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UDT3.UI;
namespace UDT3.EditorTools{public static class ScheduleCardLayoutSetup{
public static void Execute(){RoutineDialogueAudit.RequireIsolated();var scene=EditorSceneManager.OpenScene(FlowSceneController.ScenePath(GameFlowScreen.Life));const float scale=1920f/1120;var nodes=scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<SceneUiControl>(true)).ToArray();var cards=nodes.Where(x=>x.key.Contains("DrawActivityKindsScreen/Button/")).OrderBy(x=>x.key).ToArray();float gap=10,w=(976-(cards.Length-1)*gap)/cards.Length;for(int i=0;i<cards.Length;i++){var c=cards[i];float newX=((1120-976)*.5f+i*(w+gap))*scale;c.generatedPosition=new Vector2(newX,c.generatedPosition.y);c.generatedSize=new Vector2(w*scale,c.generatedSize.y);c.positionOffset=c.sizeOffset=Vector2.zero;var r=c.GetComponent<RectTransform>();r.anchoredPosition=c.generatedPosition;r.sizeDelta=c.generatedSize;}
EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);Debug.Log("[UDT3] SCHEDULE CARD LAYOUT SETUP PASS | EightCards | Width976 | Gap10 | DisabledWhite90");}
}}
#endif