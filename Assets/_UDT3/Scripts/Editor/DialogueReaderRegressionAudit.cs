#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using UDT3.UI;
using UDT3.Core;

namespace UDT3.EditorTools
{
    // Runs only in the owned clone. Fixtures never call FlowSession.Get, save APIs, or PlayerPrefs.
    public static class DialogueReaderRegressionAudit
    {
        const string Clone = "D:/Temp/UDT3TrustQuestAudit_20261020";
        const string Output = "D:/unity/project/UDT3/Review/dialogue_reader_regression_20261030";
        const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
        const BindingFlags StaticPrivate = BindingFlags.Static | BindingFlags.NonPublic;
        [Serializable] sealed class Receipt
        {
            public string status, failure;
            public int checks, actualPlayerPages, chiefPlayerPages, revealed, advanced, choiceSelections;
            public bool readPlayerOrSaveState;
            public List<string> assertions = new List<string>();
        }

        public static void Execute()
        {
            string project = Path.GetFullPath(Path.Combine(Application.dataPath, "..")).Replace('\\', '/').TrimEnd('/');
            if (!Application.isBatchMode || !Application.isEditor || Application.isPlaying ||
                EditorApplication.isPlayingOrWillChangePlaymode || !string.Equals(project, Clone, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Run this audit only in the owned EditMode audit clone.");
            if (DialogueReaderUI.Existing != null) throw new InvalidOperationException("An existing reader must not be mutated by this fixture.");
            Directory.CreateDirectory(Output);
            var receipt = new Receipt { status = "RUNNING", readPlayerOrSaveState = false };
            GameObject root = null, host = null, pageObject = null;
            DialogueReaderUI ui = null;
            try
            {
                Check(receipt, DialogueReaderUI.IsPlayerSpeaker("PLAYER", "나", "미나"), "PLAYER identity wins over legacy first-person label");
                Check(receipt, DialogueReaderUI.IsPlayerSpeaker("PLAYER", "미나", "미나"), "PLAYER identity survives configured-name resolution");
                Check(receipt, DialogueReaderUI.IsPlayerSpeaker(null, "나", "미나") && DialogueReaderUI.IsPlayerSpeaker(null, "PLAYER", "미나") &&
                    DialogueReaderUI.IsPlayerSpeaker(null, "[PLAYER_NAME]", "미나") && DialogueReaderUI.IsPlayerSpeaker(null, "미나", "미나"),
                    "Legacy first-person, explicit marker, token and configured name are recognized when identity is absent");
                Check(receipt, !DialogueReaderUI.IsPlayerSpeaker("NPC_CHIEF", "미나", "미나") &&
                    !DialogueReaderUI.IsPlayerSpeaker("NPC_CHIEF", "나", "나"), "Explicit NPC identity preserves NPC role despite a colliding player name");

                host = new GameObject("Owned stable dialogue host") { hideFlags = HideFlags.HideAndDontSave };
                var flowSession = host.AddComponent<FlowSession>();
                flowSession.playerName = "이드로";
                pageObject = new GameObject("Owned authored-page snapshot") { hideFlags = HideFlags.HideAndDontSave };
                var snapshot = pageObject.AddComponent<PrologueScreenView>();
                Set(snapshot, "session", flowSession);
                foreach (var asset in Resources.LoadAll<DialogueSequenceManuscript>("DialogueSequences"))
                {
                    if (asset.omitted) continue;
                    foreach (var page in asset.pages)
                    {
                        if (!page.dialogue || page.npcId != "PLAYER") continue;
                        receipt.actualPlayerPages++;
                        if (asset.targetKey.StartsWith("chief:", StringComparison.Ordinal)) receipt.chiefPlayerPages++;
                        Check(receipt, DialogueReaderUI.IsPlayerSpeaker(page.npcId, page.speaker, flowSession.playerName),
                            "Actual authored player role recognized: " + asset.targetKey);
                    }
                    if (!asset.targetKey.StartsWith("chief:", StringComparison.Ordinal)) continue;
                    Invoke(snapshot, "InitializeContent", asset);
                    var copy = Get<PrologueScreenView.Manuscript>(snapshot, "manuscript");
                    for (int index = 0; index < copy.pages.Length; index++)
                    {
                        Set(snapshot, "cursor", index);
                        if (asset.pages[index].npcId == "PLAYER")
                            Check(receipt, snapshot.PresentedPlayer && snapshot.PresentedPortrait == null,
                                "Actual chief snapshot binds first-person page as portrait-free player: " + asset.targetKey);
                        else if (asset.pages[index].dialogue && asset.pages[index].npcId == "NPC_CHIEF")
                            Check(receipt, !snapshot.PresentedPlayer, "Actual chief remains NPC when player is also named Idro: " + asset.targetKey);
                    }
                }
                Check(receipt, receipt.actualPlayerPages > 0 && receipt.chiefPlayerPages > 0, "Actual production player-page fixtures were exercised");

                root = new GameObject("Owned shared-reader fixture", typeof(RectTransform)) { hideFlags = HideFlags.HideAndDontSave };
                ui = root.AddComponent<DialogueReaderUI>();
                Invoke(ui, "Build");
                typeof(DialogueReaderUI).GetField("instance", StaticPrivate).SetValue(null, ui);
                var size = new Vector2(1920, 1080);
                var panel = DialogueVisuals.Panel(size, false);
                Action advance = () => { receipt.advanced++; DialogueReaderUI.PauseAtChoice(); };
                Action reveal = () => {
                    receipt.revealed++;
                    DialogueReaderUI.Bind(host, "owned-visit-next", "나", "fixture", true, true, null, advance, panel, size, false, "PLAYER");
                };
                DialogueReaderUI.Bind(host, "owned-chief-first", "나", "fixture", false, true, reveal, advance, panel, size, false, "PLAYER");
                Set(ui, "choiceFrame", -10);
                Get<Button>(ui, "skipButton").onClick.Invoke();
                var confirmation = Get<GameObject>(ui, "confirm");
                Check(receipt, confirmation.activeSelf && !ui.Skipping && receipt.revealed == 0 && receipt.advanced == 0,
                    "Actual skip button requests confirmation without advancing or selecting anything");
                confirmation.GetComponentsInChildren<Button>(true)[0].onClick.Invoke();
                Check(receipt, ui.Skipping && !confirmation.activeSelf && !ui.AutoOn, "Actual confirmation starts skip and disables auto");
                Set(ui, "suppressedFrame", Time.frameCount - 1);
                Set(ui, "nextSkip", -1f);
                Invoke(ui, "TickAutomaticPlayback", false);
                Check(receipt, receipt.revealed == 0 && receipt.advanced == 0, "Unfocused reader cannot reveal or advance");

                snapshot.SequenceReaderOwner = host;
                Check(receipt, GetProperty<UnityEngine.Object>(snapshot, "ReaderOwner") == host, "Authored sequence exposes its stable host owner");
                DialogueReaderUI.Hold(host);
                UnityEngine.Object.DestroyImmediate(pageObject); pageObject = null;
                Invoke(ui, "LateUpdate");
                Check(receipt, ui.Skipping, "Skip survives destruction of an authored page while stable host binding is held");
                Invoke(ui, "TickAutomaticPlayback", true);
                Check(receipt, receipt.revealed == 0 && receipt.advanced == 0, "Completion handoff is held without stale advancement");
                DialogueReaderUI.Bind(host, "owned-visit-next", "나", "fixture", false, true, reveal, advance, panel, size, false, "PLAYER");
                Set(ui, "nextSkip", -1f);
                Invoke(ui, "TickAutomaticPlayback", true);
                Check(receipt, receipt.revealed == 1 && receipt.advanced == 0, "Resumed skip reveals its next actual line first");
                var recorded = ui.History[ui.History.Count - 1];
                Check(receipt, recorded.isPlayer && string.IsNullOrEmpty(recorded.npcId) && recorded.portrait == null,
                    "Actual binding records PLAYER/first-person lines without NPC portrait metadata");
                Set(ui, "nextSkip", -1f);
                Invoke(ui, "TickAutomaticPlayback", true);
                Check(receipt, receipt.advanced == 1 && !ui.Skipping && receipt.choiceSelections == 0,
                    "Skip reaches and stops at actual choice boundary without selecting a choice");
                Set(ui, "nextSkip", -1f);
                Invoke(ui, "TickAutomaticPlayback", true);
                Check(receipt, receipt.advanced == 1 && receipt.choiceSelections == 0, "Stopped choice cannot repeat completion or rewards callbacks");

                // Exercise the actual Core binding method across its automatic silent
                // node families. Holding cannot call a runner or commit gameplay.
                var core = host.AddComponent<CorePresentationView>();
                var corePlayback = host.AddComponent<CommonDialoguePlayback>();
                Set(core, "authoredDialogue", corePlayback);
                foreach (string type in new[] { CoreNodeTypeIds.Scene, CoreNodeTypeIds.Result, CoreNodeTypeIds.Reconverge,
                    CoreNodeTypeIds.StatActionBasic, CoreNodeTypeIds.StatActionDeep, CoreNodeTypeIds.FinalePayoff })
                {
                    var coreNode = new CoreNode();
                    Set(coreNode, "nodeType", new StableId(type));
                    Set(core, "node", coreNode);
                    foreach (UnityEngine.Object bindingOwner in new UnityEngine.Object[] { core, corePlayback })
                    {
                        Set(ui, "owner", bindingOwner);
                        Set(ui, "<Skipping>k__BackingField", true);
                        Set(ui, "boundFrame", Time.frameCount - 3);
                        Set(ui, "ready", true);
                        Invoke(core, "BindCoreReader");
                        Check(receipt, Get<int>(ui, "boundFrame") == Time.frameCount && !Get<bool>(ui, "ready") && ui.Skipping,
                            "Actual Core binding holds silent " + type + " for " + bindingOwner.GetType().Name);
                    }
                }
                Set(core, "choicePopupOpen", true);
                Invoke(core, "BindCoreReader");
                Check(receipt, !ui.Skipping && receipt.advanced == 1 && receipt.choiceSelections == 0,
                    "Actual Core choice binding stops skip without invoking gameplay");

                // An unbound host must not leave skip armed for a later unrelated dialogue.
                Set(ui, "<Skipping>k__BackingField", true);
                Set(ui, "boundFrame", Time.frameCount - 3);
                Invoke(ui, "LateUpdate");
                Check(receipt, !ui.Skipping, "Skip clears after dialogue binding ends instead of crossing an unrelated gameplay step");
                receipt.status = "PASS";
            }
            catch (Exception exception) { receipt.status = "FAIL"; receipt.failure = exception.ToString(); throw; }
            finally
            {
                Cleanup(ui, root);
                if (pageObject != null) UnityEngine.Object.DestroyImmediate(pageObject);
                if (host != null) UnityEngine.Object.DestroyImmediate(host);
                File.WriteAllText(Path.Combine(Output, "dialogue-reader-regression.json"), JsonUtility.ToJson(receipt, true));
            }
            DialogueLogV122Audit.Execute(); // Real uGUI layout, NPC portraits and player name suppression.
        }

        static void Cleanup(DialogueReaderUI ui, GameObject root)
        {
            var owned = new List<UnityEngine.Object>();
            if (ui != null)
            {
                foreach (string name in new[] { "ownedSprites", "ownedTextures" })
                {
                    var list = Get<IList>(ui, name);
                    foreach (UnityEngine.Object item in list) owned.Add(item);
                    list.Clear();
                }
                foreach (string name in new[] { "panelSprite", "panelTexture" })
                {
                    var item = Get<UnityEngine.Object>(ui, name);
                    if (item != null) owned.Add(item);
                    Set(ui, name, null);
                }
            }
            if (root != null) UnityEngine.Object.DestroyImmediate(root);
            foreach (var item in owned) if (item != null) UnityEngine.Object.DestroyImmediate(item);
        }
        static T Get<T>(object target, string name) => (T)target.GetType().GetField(name, Private).GetValue(target);
        static T GetProperty<T>(object target, string name) => (T)target.GetType().GetProperty(name, Private).GetValue(target);
        static void Set(object target, string name, object value) => target.GetType().GetField(name, Private).SetValue(target, value);
        static void Invoke(object target, string name, params object[] args) => target.GetType().GetMethod(name, Private).Invoke(target, args);
        static void Check(Receipt receipt, bool condition, string message)
        {
            receipt.checks++; if (!condition) throw new InvalidOperationException(message); receipt.assertions.Add(message);
        }
    }
}
#endif
