#if UNITY_EDITOR
using System;
using System.Reflection;
using UnityEngine;
using UDT3.UI;
namespace UDT3.EditorTools {public static class InstantNavigationRegressionAudit{
public static void Execute(){RoutineDialogueAudit.RequireIsolated();LifeCoreScheduleAudit.Execute();var root=new GameObject("Destroyed owner regression");var renderer=root.AddComponent<SceneUiRenderer>();renderer.channel="Core";var view=root.AddComponent<CorePresentationView>();typeof(SceneUiRenderer).GetField("owner",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(renderer,view);UnityEngine.Object.DestroyImmediate(view);typeof(SceneUiRenderer).GetMethod("LateUpdate",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(renderer,null);UnityEngine.Object.DestroyImmediate(root);var uiRoot=new GameObject("Immediate UI regression");var group=uiRoot.AddComponent<CanvasGroup>();var ui=uiRoot.AddComponent<FlowUiTransition>();ui.content=group;group.alpha=0;if(ui.FadeTo(1).MoveNext() || group.alpha!=1 || ui.IsBusy)throw new Exception("UI transition must be immediate");UnityEngine.Object.DestroyImmediate(uiRoot);Debug.Log("[UDT3] INSTANT NAVIGATION REGRESSION PASS | DestroyedCoreOwnerSafe | UIImmediate | C01ScheduleAndReturn");}
}}
#endif