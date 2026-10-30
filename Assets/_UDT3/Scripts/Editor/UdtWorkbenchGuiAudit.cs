#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;

namespace UDT3.EditorTools
{
    // Opt-in graphical regression in a disposable project, persists state through real Play reloads.
    [InitializeOnLoad]
    public static class UdtWorkbenchGuiAudit
    {
        const string Key = "UDT3.Workbench.GuiAudit.";
        static UdtWorkbenchGuiAudit()
        {
            if (SessionState.GetBool(Key + "Active", false)) Attach();
        }
        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated();
            SessionState.SetBool(Key + "Active", true);
            SessionState.SetInt(Key + "Stage", 0);
            SessionState.SetFloat(Key + "Start", (float)EditorApplication.timeSinceStartup);
            SessionState.SetString(Key + "ResumeNode", "");
            SessionState.SetString(Key + "Error", "");
            SessionState.SetInt(Key + "Repaints", 0);
            Attach();
            UdtTestWorkbench.Open();
            var window = EditorWindow.GetWindow<UdtTestWorkbench>();
            window.position = new Rect(50, 50, 1100, 760);
            window.PrepareAuditView(0);
        }
        static void Attach()
        {
            EditorApplication.update -= Tick; EditorApplication.update += Tick;
            Application.logMessageReceived -= Log; Application.logMessageReceived += Log;
        }
        static void Log(string condition, string stack, LogType type)
        {
            if (type == LogType.Exception || type == LogType.Error) SessionState.SetString(Key + "Error", condition);
        }
        static void Tick()
        {
            if (!SessionState.GetBool(Key + "Active", false)) return;
            try
            {
                string error = SessionState.GetString(Key + "Error", "");
                if (error != "") throw new InvalidOperationException(error);
                if (EditorApplication.timeSinceStartup - SessionState.GetFloat(Key + "Start", 0) > 180) throw new TimeoutException("Workbench GUI/Play timeout");
                int stage = SessionState.GetInt(Key + "Stage", 0);
                if (stage < 4)
                {
                    var window = EditorWindow.GetWindow<UdtTestWorkbench>(); window.Repaint();
                    if (window.RepaintCount < SessionState.GetInt(Key + "Repaints", 0) + 2) return;
                    Debug.Log("[UDT3] WORKBENCH GUI TAB PASS | Tab:" + stage);
                    if (++stage < 4)
                    {
                        SessionState.SetInt(Key + "Stage", stage); SessionState.SetInt(Key + "Repaints", window.RepaintCount); window.PrepareAuditView(stage);
                    }
                    else
                    {
                        SessionState.SetInt(Key + "Stage", 4);
                        UdtWorkbenchCorePlay.Start(AssetDatabase.LoadAssetAtPath<CoreEventDefinition>("Assets/_UDT3/Data/CoreEvents/C01_Phase7.asset"), false, 30);
                    }
                    return;
                }
                if (stage == 4)
                {
                    if (!EditorApplication.isPlaying) return;
                    var runner = UnityEngine.Object.FindAnyObjectByType<CoreEventRunner>();
                    if (runner == null || runner.RunState == null) return;
                    // Check a persisted decision boundary, not only a freshly constructed session.
                    for (int i = 0; i < 100; i++)
                    {
                        var node = runner.CoreEvent.FindNode(runner.RunState.CurrentNodeId.Value);
                        if (node.NodeType.Value == CoreNodeTypeIds.ResponsibilityChoice)
                        {
                            var choice = runner.CoreEvent.FindResponsibilityChoiceSet(node.ChoiceSetId.Value).Options[0];
                            if (!runner.SelectResponsibilityBranch(choice.BranchId)) throw new InvalidOperationException("Responsibility commit");
                            SessionState.SetString(Key + "ResumeNode", runner.RunState.CurrentNodeId.Value);
                            SessionState.SetInt(Key + "Stage", 5); EditorApplication.ExitPlaymode(); return;
                        }
                        if (!runner.AdvanceToNextNode()) throw new InvalidOperationException("Opening progress");
                    }
                    throw new InvalidOperationException("Responsibility not reached");
                }
                if (stage == 5)
                {
                    if (EditorApplication.isPlayingOrWillChangePlaymode) return;
                    SessionState.SetInt(Key + "Stage", 6);
                    UdtWorkbenchCorePlay.Start(AssetDatabase.LoadAssetAtPath<CoreEventDefinition>("Assets/_UDT3/Data/CoreEvents/C01_Phase7.asset"), true, 10); return;
                }
                if (stage == 6)
                {
                    if (!EditorApplication.isPlaying) return;
                    var runner = UnityEngine.Object.FindAnyObjectByType<CoreEventRunner>();
                    if (runner == null || runner.RunState == null) return;
                    if (runner.RunState.CurrentNodeId.Value != SessionState.GetString(Key + "ResumeNode", "")) throw new InvalidOperationException("Resume boundary changed");
                    if (!runner.RunState.PlayerState.TryGetStatValue("STAT_STAMINA", out int stamina) || stamina != 30) throw new InvalidOperationException("Resume overwrote saved stat");
                    SessionState.SetInt(Key + "Stage", 7); EditorApplication.ExitPlaymode(); return;
                }
                if (stage == 7 && !EditorApplication.isPlayingOrWillChangePlaymode)
                {
                    File.WriteAllText(UdtTestWorkbench.Folder + "/validation-gui.json", "{\"status\":\"PASS\",\"editorTabs\":4,\"actualPlayStarts\":2,\"resumeAfterResponsibility\":true,\"savedStatsPreserved\":true}");
                    Debug.Log("[UDT3] TEST WORKBENCH GUI PLAY AUDIT PASS | Tabs4 | ActualPlay2 | CheckpointResume | SavedStatsPreserved");
                    SessionState.SetBool(Key + "Active", false); EditorApplication.Exit(0);
                }
            }
            catch (Exception e)
            {
                SessionState.SetBool(Key + "Active", false); Debug.LogError("WORKBENCH GUI AUDIT FAIL: " + e); EditorApplication.Exit(1);
            }
        }
    }
}
#endif
