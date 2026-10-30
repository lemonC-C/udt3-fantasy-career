#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UDT3.DebugTools;
using UDT3.Runtime;
using UDT3.UI;

namespace UDT3.EditorTools
{
    /// <summary>Real native UI, three simultaneous gauges and actual Play restart in a detached audit-only scene/slot.</summary>
    [InitializeOnLoad]
    public static class TrainingMultiStatPlayAudit
    {
        private const string Key = "UDT3.Training422Play.";
        private const string Folder = "Tools/Training422Implementation_20261013/evidence";
        private const string InstanceName = "Training 4-2-2 · isolated native UI";
        private static readonly string[] Selected = {
            "ACT_TRAIN_SELF_STAMINA_BASIC", "ACT_TRAIN_SELF_AGILITY_BASIC",
            "ACT_TRAIN_SELF_CRAFT_BASIC", "ACT_TRAIN_SELF_CREATIVITY_BASIC"
        };
        private static HalfMonthPlanPlayTest life;
        private static double next;
        private static int Phase { get => SessionState.GetInt(Key + "Phase", 0); set => SessionState.SetInt(Key + "Phase", value); }
        private static bool Active => SessionState.GetBool(Key + "Active", false);
        private static string Saved(string name) => SessionState.GetString(Key + name, "");
        static TrainingMultiStatPlayAudit() { if (Active) Attach(); }

        // Prepare in a separate, isolated non-graphics launch so startup indexing cannot race the GameView.
        public static void PrepareEditor()
        {
            RoutineDialogueAudit.RequireIsolated();
            Directory.CreateDirectory(Folder);
            var property = SearchStartupProperty(out Type type);
            if (property == null) throw new InvalidOperationException("Editor Search startup setting unavailable.");
            string path = Folder + "/search-setting-before.txt";
            if (!File.Exists(path)) File.WriteAllText(path, property.GetValue(null).ToString());
            property.SetValue(null, false);
            type.GetMethod("Save", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic,
                null, Type.EmptyTypes, null)?.Invoke(null, null);
            Debug.Log("[UDT3] TRAINING PLAY EDITOR PREPARED | IsolatedSearchStartup:FALSE");
        }

        private static PropertyInfo SearchStartupProperty(out Type type)
        {
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                type = assembly.GetType("UnityEditor.Search.SearchSettings");
                var property = type?.GetProperty("indexOnEditorStartup", BindingFlags.Static |
                    BindingFlags.Public | BindingFlags.NonPublic);
                if (property != null && property.CanWrite) return property;
            }
            type = null; return null;
        }

        private static void RestoreEditor()
        {
            EditorSettings.enterPlayModeOptionsEnabled = SessionState.GetBool(Key + "PlayOptions", false);
            EditorSceneManager.playModeStartScene = string.IsNullOrEmpty(Saved("StartScene")) ? null :
                AssetDatabase.LoadAssetAtPath<SceneAsset>(Saved("StartScene"));
            string path = Folder + "/search-setting-before.txt";
            if (!File.Exists(path)) return;
            var property = SearchStartupProperty(out Type type);
            if (property == null) throw new InvalidOperationException("Editor Search restore setting unavailable.");
            property.SetValue(null, bool.Parse(File.ReadAllText(path)));
            type.GetMethod("Save", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic,
                null, Type.EmptyTypes, null)?.Invoke(null, null);
        }

        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated();
            Check(!EditorApplication.isPlayingOrWillChangePlaymode && !Active,
                "Training UI audit must begin outside Play.");
            Check(SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null,
                "Training UI audit requires graphics.");
            Check(!Environment.GetCommandLineArgs().Contains("-udtLifeMemoryAudit"), "Actual disk persistence required.");
            Directory.CreateDirectory(Folder);
            SessionState.SetString(Key + "SourceSceneHash", Fingerprint(FlowSceneController.ScenePath(GameFlowScreen.Life)));
            SessionState.SetString(Key + "DefaultSaveHash", RoutineDialogueAudit.Fingerprint(RunStateFileStore.GetDebugSavePath()));
            SessionState.SetString(Key + "FlowSaveHash", RoutineDialogueAudit.Fingerprint(FlowSceneController.SavePath));
            SessionState.SetString(Key + "OwnerSaveHash", RoutineDialogueAudit.Fingerprint(Path.Combine(
                Application.persistentDataPath, RunStateFileStore.DebugFolderName, "life_phase7_full18_owner.json")));
            SessionState.SetString(Key + "StartScene", AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene));
            SessionState.SetBool(Key + "PlayOptions", EditorSettings.enterPlayModeOptionsEnabled);
            EditorSettings.enterPlayModeOptionsEnabled = false;
            var scene = EditorSceneManager.OpenScene(FlowSceneController.ScenePath(GameFlowScreen.Life), OpenSceneMode.Single);
            var flow = UnityEngine.Object.FindAnyObjectByType<FlowSceneController>();
            Check(flow != null && flow.lifeTemplate != null && flow.lifeTemplate.sceneUi != null,
                "Existing native life scene/template is required.");
            // Detach the test from automatic flow save/session startup. Preserve all authored Canvas controls.
            flow.enabled = false;
            foreach (var view in flow.GetComponentsInChildren<LifeSceneView>(true)) view.enabled = false;
            // Production Present hides its sorting-order20 entrance background in Life, whose own
            // native Canvas is sorting-order10. Disabling Flow for this isolated fixture must still
            // reproduce that visibility setup; otherwise the opaque entrance image covers every card.
            var scenePresentation = flow.GetComponentInChildren<FlowScenePresentation>(true);
            Check(scenePresentation != null && scenePresentation.backgroundImage != null,
                "The existing life background presentation must be available.");
            scenePresentation.backgroundImage.transform.parent.gameObject.SetActive(false);
            if (flow.backgroundView != null) flow.backgroundView.gameObject.SetActive(false);
            var clone = UnityEngine.Object.Instantiate(flow.lifeTemplate, flow.lifeTemplate.transform.parent);
            clone.name = InstanceName;
            Check(!clone.gameObject.activeInHierarchy, "The source template must be inactive before configuration.");
            string slot = "training422_native_" + Guid.NewGuid().ToString("N") + ".json";
            var config = new SerializedObject(clone);
            config.FindProperty("lifeSaveFileName").stringValue = slot;
            config.FindProperty("persistLifeProgress").boolValue = true;
            config.FindProperty("dialogueCharactersPerSecond").floatValue = 100000;
            config.ApplyModifiedPropertiesWithoutUndo();
            clone.ConfigureFlowOnboarding();
            Check(clone.ConfigureInitialIdentity("수련 검수", 3, 5), "Audit identity setup failed.");
            clone.gameObject.SetActive(true);
            var detachedOwner = new SerializedObject(flow);
            detachedOwner.FindProperty("activeLife").objectReferenceValue = clone;
            detachedOwner.ApplyModifiedPropertiesWithoutUndo();
            string scenePath = "Assets/_UDT3/Scenes/Training422NativeAudit_" + Guid.NewGuid().ToString("N") + ".unity";
            Check(EditorSceneManager.SaveScene(scene, scenePath), "Detached scene save failed.");
            SessionState.SetString(Key + "Scene", scenePath);
            SessionState.SetString(Key + "Slot", slot);
            EditorSceneManager.playModeStartScene = null;
            SessionState.SetBool(Key + "Active", true);
            SessionState.SetBool(Key + "ConcurrentObserved", false);
            SessionState.SetInt(Key + "Checks", 0);
            SessionState.SetInt(Key + "Fill", 0);
            SessionState.SetInt(Key + "ExpectedReceipts", 1);
            SessionState.SetFloat(Key + "Deadline", (float)EditorApplication.timeSinceStartup + 240);
            Phase = 10; Attach(); ShowGameView(911, 512); EditorApplication.EnterPlaymode();
        }

        private static void Attach() { EditorApplication.update -= Tick; EditorApplication.update += Tick; }
        private static void Check(bool condition, string message)
        {
            SessionState.SetInt(Key + "Checks", SessionState.GetInt(Key + "Checks", 0) + 1);
            if (!condition) throw new InvalidOperationException(message);
        }
        private static SceneUiControl[] Nodes() => life.sceneUi.GetComponentsInChildren<SceneUiControl>(false);
        private static bool ButtonReady(string caption) => Nodes().Any(x => x.button != null && x.button.IsInteractable() &&
            x.GetComponentsInChildren<UnityEngine.UI.Text>().Any(t => t.text == caption));
        private static void Click(string caption)
        {
            var node = Nodes().FirstOrDefault(x => x.button != null && x.button.IsInteractable() &&
                x.GetComponentsInChildren<UnityEngine.UI.Text>().Any(t => t.text == caption));
            Check(node != null, "Actual native button missing: " + caption);
            var pointer = new PointerEventData(EventSystem.current) { button = PointerEventData.InputButton.Left };
            ExecuteEvents.Execute(node.gameObject, pointer, ExecuteEvents.pointerDownHandler);
            ExecuteEvents.Execute(node.gameObject, pointer, ExecuteEvents.pointerUpHandler);
            node.button.onClick.Invoke();
        }
        private static void Capture(string name) => ScreenCapture.CaptureScreenshot(Folder + "/" + name + ".png");
        private static Rect ScreenRect(RectTransform rect)
        {
            var corners = new Vector3[4]; rect.GetWorldCorners(corners);
            Vector2 lower = RectTransformUtility.WorldToScreenPoint(null, corners[0]);
            Vector2 upper = RectTransformUtility.WorldToScreenPoint(null, corners[2]);
            return Rect.MinMaxRect(lower.x, lower.y, upper.x, upper.y);
        }
        private static void VerifyTrainingCards()
        {
            Check(life.CurrentScreen == PlanScreen.ActivityKinds && life.IsActivityPopupOpen,
                "Training picker not presented.");
            var cards = Nodes().Where(x => x.button != null && x.key.Contains("DrawGrowthActivityCards/Button/")).ToArray();
            var definitions = life.Catalog.Cards.Where(x => x.ModeId.Value == "TRAIN_SELF").ToArray();
            Check(cards.Length == 7 && definitions.Length == 7 && life.RenderedPopupActivityCount == 7,
                "All seven cards must appear without scrolling.");
            Check(life.ActivityCardTextFits, "Training XP/title/lock/cost text overflow.");
            VerifyNativeVisibility();
            for (int i = 0; i < cards.Length; i++)
            {
                Rect r = ScreenRect(cards[i].GetComponent<RectTransform>());
                Check(r.xMin >= -1 && r.yMin >= -1 && r.xMax <= Screen.width + 1 && r.yMax <= Screen.height + 1,
                    "Training button outside GameView: " + definitions[i].ActivityId.Value);
                for (int j = i + 1; j < cards.Length; j++)
                    Check(!r.Overlaps(ScreenRect(cards[j].GetComponent<RectTransform>())), "Training card buttons overlap.");
                var labels = cards[i].GetComponentsInChildren<UnityEngine.UI.Text>();
                Check(labels.Any(x => x.text == definitions[i].PrimaryStatLabel + " +4 XP") &&
                    definitions[i].SecondaryXpRewards.All(reward => labels.Any(x => x.text == reward.StatLabel + " +2 XP")),
                    "Three XP grants missing: " + definitions[i].ActivityId.Value);
                foreach (var text in labels.Where(x => !string.IsNullOrEmpty(x.text)))
                    Check(text.preferredHeight <= text.rectTransform.rect.height + 2,
                        "Actual native text does not fit: " + text.text + " | Preferred:" + text.preferredHeight +
                        " | Actual:" + text.rectTransform.rect.height + " | Width:" + text.rectTransform.rect.width +
                        " | Font:" + text.fontSize);
                bool available = life.IsActivityAvailable(definitions[i].ActivityId.Value);
                Check(cards[i].button.interactable == available, "Training lock interactability differs from eligibility.");
                if (!available)
                {
                    string reason = definitions[i].LockReason.Replace("책 필요 · ", "책 필요\n");
                    string shown = string.Join(" ", cards[i].GetComponentsInChildren<SceneUiControl>()
                        .Where(x => x.label != null && (x.key.Contains("DrawGrowthCardLockHeader/") || x.key.Contains("DrawGrowthCardLockDetails/")))
                        .Select(x => x.label.text)).Replace('\n', ' ');
                    Check(shown == reason.Replace('\n', ' '), "Locked condition no longer visible.");
                }
            }
            Check(life.Player.InventoryIds.Count == 0 &&
                !life.LifeRunState.MemoryState.ContainsGlobalTag("TAG_LIFE_ROUTINE_CONVERSATION_COMPLETED"),
                "UI audit must not invent books or ordinary conversations.");
        }
        private static void VerifyReceipts(int count)
        {
            Check(life.Settlement != null && life.Settlement.NextSlotIndex == count && life.Settlement.Receipts.Count == count,
                "Activity should commit exactly one receipt per click.");
            foreach (var stat in life.Player.Stats)
            {
                int granted = life.Settlement.Entries.Take(count).SelectMany(x => x.XpGrants)
                    .Where(x => x.StatId == stat.StatId.Value).Sum(x => x.Xp);
                Check(StatGrowthCalculator.CumulativeXpForValue(stat.Value) + stat.Xp == granted,
                    "Actual settled XP differs from frozen grants: " + stat.StatId.Value);
            }
            Check(life.Player.Gold == 0 && life.Player.EnergyBudgetCurrent == 100 - count * 18 && life.Player.Fatigue == count * 4,
                "Resource cost must occur once per activity.");
            foreach (var receipt in life.Settlement.Receipts)
                Check(receipt.StatChanges.Count == 3 && receipt.TotalAwardedXp == 8,
                    "Three-stat receipt missing or total XP changed.");
        }
        private static void VerifyNativeVisibility()
        {
            var owner = life.GetComponentInParent<FlowSceneController>();
            var presentation = owner.GetComponentInChildren<FlowScenePresentation>(true);
            Check(!presentation.backgroundImage.transform.parent.gameObject.activeInHierarchy,
                "The higher-order entrance background must not cover the native life Canvas.");
            Check(life.sceneUi.canvas.enabled && life.sceneUi.canvas.gameObject.activeInHierarchy,
                "Native life Canvas is not visible.");
            foreach (var text in Nodes().Where(x => x.label != null && x.label.text.Contains("XP")).Select(x => x.label))
            {
                Check(text.isActiveAndEnabled && text.color.a > 0 && !text.canvasRenderer.cull &&
                    text.canvasRenderer.GetInheritedAlpha() > 0, "Native XP graphic is culled or transparent: " + text.text);
                Check(text.GetComponentsInParent<CanvasGroup>(true).All(x => x.alpha > 0),
                    "Native XP text hidden by a CanvasGroup: " + text.text);
            }
        }
        private static void VerifyConcurrentGauges(bool partial)
        {
            VerifyNativeVisibility();
            var receipt = life.Settlement.Receipts[0];
            var progress = new float[3];
            for (int i = 0; i < receipt.StatChanges.Count; i++)
            {
                var change = receipt.StatChanges[i];
                Check(life.TryGetPresentedStatProgress(change.StatId, out progress[i]), "Relevant gauge missing: " + change.StatId);
                string label = change.StatId == "STAT_STAMINA" ? "체력" : change.StatId == "STAT_AGILITY" ? "기민" : "예측";
                Check(Nodes().Any(x => x.label != null && x.key.Contains("DrawStatGauges/Label/") && x.label.text.StartsWith(label + "  ")),
                    "Relevant stat name missing from record: " + label);
            }
            if (partial)
            {
                Check(progress[0] > 10 && progress[0] < 10.5f && progress[1] > 10 && progress[1] < 10.25f &&
                    progress[2] > 10 && progress[2] < 10.25f, "Three gauges must rise concurrently before completion.");
                Check(Mathf.Abs((progress[0] - 10) - 2 * (progress[1] - 10)) < .003f &&
                    Mathf.Abs(progress[1] - progress[2]) < .003f, "Gauge progress must reflect exact 4/2/2 proportions.");
            }
            else Check(Mathf.Abs(progress[0] - 10.5f) < .003f && Mathf.Abs(progress[1] - 10.25f) < .003f &&
                Mathf.Abs(progress[2] - 10.25f) < .003f, "Settled record gauge endpoints differ from 4/2/2.");
        }

        private static void Tick()
        {
            if (!Active) return;
            try
            {
                EditorApplication.QueuePlayerLoopUpdate();
                SceneUiRenderer.CaptureHierarchy = false;
                if (EditorApplication.timeSinceStartup > SessionState.GetFloat(Key + "Deadline", 0))
                    throw new TimeoutException("Training native UI audit timed out at phase " + Phase);
                if (Phase == 99 && !EditorApplication.isPlayingOrWillChangePlaymode) { Finish(); return; }
                if (Phase == 40 && !EditorApplication.isPlayingOrWillChangePlaymode)
                {
                    EditorSceneManager.OpenScene(Saved("Scene"), OpenSceneMode.Single);
                    life = null; next = 0; Phase = 41;
                    ShowGameView(911, 512); EditorApplication.EnterPlaymode(); return;
                }
                if (!EditorApplication.isPlaying) return;
                if (life == null)
                {
                    life = UnityEngine.Object.FindObjectsByType<HalfMonthPlanPlayTest>(FindObjectsInactive.Exclude)
                        .FirstOrDefault(x => x.name == InstanceName);
                    if (life == null || life.Plan == null || life.DrawCount == 0) return;
                    var presentation = life.GetComponentInParent<FlowSceneController>().GetComponentInChildren<FlowScenePresentation>(true);
                    Sprite background = presentation.seasons?.ForMonth(life.CurrentDate.Month) ?? presentation.background;
                    Check(background != null, "The authored seasonal life background is required.");
                    life.SetPresentationBackground(background.texture);
                    life.SetPresentationBackgroundSprite(background);
                    ShowGameView(911, 512); next = EditorApplication.timeSinceStartup + .4;
                }
                Check(!life.IsSaveBlocked, "Actual life restore blocked: " + life.Feedback);
                if (EditorApplication.timeSinceStartup < next) return;
                switch (Phase)
                {
                    case 10:
                        Check(life.IsChiefOnboardingPending && life.OpenChiefOnboardingVisitPicker() && life.StartChiefOnboarding(),
                            "Begin real chief onboarding before ordinary planning.");
                        int guard = 0;
                        while (life.IsChiefOnboardingPending && guard++ < 200)
                            Check(life.IsChiefOnboardingChoosing ? life.ChooseChiefOnboarding(0) : life.AdvanceChiefOnboarding(),
                                "Complete actual onboarding through existing runner.");
                        Check(!life.IsChiefOnboardingPending && life.Player.Gold == 0, "Ordinary planning context not ready.");
                        Phase = 11; break;
                    case 11: Click("스케줄"); Phase = 12; break;
                    case 12:
                        Check(life.CurrentScreen == PlanScreen.Calendar && life.OpenSlotPicker(0), "Open first slot.");
                        Phase = 13; break;
                    case 13: Click("개인수련"); Phase = 14; break;
                    case 14:
                        Check(Screen.width == 911 && Screen.height == 512, "911x512 render profile not applied.");
                        VerifyTrainingCards(); Capture("training-seven-911x512");
                        Phase = 145; break;
                    case 145:
                        if (!File.Exists(Folder + "/training-seven-911x512.png")) return;
                        VerifyPngSize("training-seven-911x512", 911, 512);
                        ShowGameView(800, 450); Phase = 15; break;
                    case 15:
                        Check(Screen.width == 800 && Screen.height == 450, "800x450 render profile not applied.");
                        VerifyTrainingCards(); Capture("training-seven-800x450");
                        Phase = 155; break;
                    case 155:
                        if (!File.Exists(Folder + "/training-seven-800x450.png")) return;
                        VerifyPngSize("training-seven-800x450", 800, 450);
                        ShowGameView(911, 512); Phase = 16; break;
                    case 16: Click(life.Catalog.FindCard(Selected[0]).DisplayName); Phase = 20; break;
                    case 20:
                        int index = SessionState.GetInt(Key + "Fill", 0);
                        Check(life.CurrentScreen == PlanScreen.Calendar && life.Plan.GetSlot(index) == Selected[index],
                            "Training button did not return selected activity to calendar.");
                        if (index == 3)
                        {
                            Check(life.CanExecutePlan, "Four unlocked training activities must be executable.");
                            Click("계획 실행"); Phase = 30;
                        }
                        else
                        {
                            SessionState.SetInt(Key + "Fill", index + 1);
                            Check(life.OpenSlotPicker(index + 1), "Open next activity slot."); Phase = 21;
                        }
                        break;
                    case 21: Click("개인수련"); Phase = 22; break;
                    case 22:
                        Click(life.Catalog.FindCard(Selected[SessionState.GetInt(Key + "Fill", 0)]).DisplayName);
                        Phase = 20; break;
                    case 30:
                        if (life.Settlement == null || life.Settlement.NextSlotIndex == 0) return;
                        VerifyReceipts(1);
                        float p = life.PresentedResultAnimationProgress;
                        if (p > .08f && p < .92f)
                        {
                            VerifyConcurrentGauges(true);
                            if (!SessionState.GetBool(Key + "ConcurrentObserved", false)) Capture("record-three-concurrent");
                            SessionState.SetBool(Key + "ConcurrentObserved", true);
                        }
                        if (life.IsGrowthAnimationPlaying || p < 1) return;
                        Check(SessionState.GetBool(Key + "ConcurrentObserved", false), "Concurrent intermediate animation was not observed.");
                        VerifyConcurrentGauges(false);
                        Check(life.LastActivityResultLabels.Any(x => x == "+8 XP"), "Record reward must show total 8 XP.");
                        SessionState.SetString(Key + "Player", JsonUtility.ToJson(life.Player));
                        SessionState.SetString(Key + "Progress", JsonUtility.ToJson(life.Progression.CaptureState()));
                        Capture("record-first-settled"); Phase = 40; EditorApplication.ExitPlaymode(); return;
                    case 41: Phase = 42; break;
                    case 42:
                        Check(life.CurrentScreen == PlanScreen.Results && life.Settlement.NextSlotIndex == 1 && life.ResultActivitySlot == 0,
                            "Actual Play restart must resume first completed receipt, not the opening draft.");
                        Check(JsonUtility.ToJson(life.Player) == Saved("Player") &&
                            JsonUtility.ToJson(life.Progression.CaptureState()) == Saved("Progress"), "Actual disk resume changed settled state.");
                        VerifyReceipts(1);
                        Check(!life.ApplySlotXp(0) && JsonUtility.ToJson(life.Player) == Saved("Player"), "Resumed first activity was paid twice.");
                        foreach (var entry in life.Settlement.Entries)
                            Check(entry.XpGrants.Count == 3 && entry.TotalXp == 8, "Frozen three-stat input missing after restart.");
                        if (life.IsGrowthAnimationPlaying) return;
                        if (!ButtonReady("다음")) return;
                        VerifyConcurrentGauges(false); Capture("record-real-play-resume");
                        SessionState.SetInt(Key + "ExpectedReceipts", 2); Click("다음"); Phase = 43; break;
                    case 43:
                        int expected = SessionState.GetInt(Key + "ExpectedReceipts", 2);
                        if (life.Settlement.NextSlotIndex < expected) return;
                        VerifyReceipts(expected);
                        if (life.IsGrowthAnimationPlaying || life.PresentedResultAnimationProgress < 1) return;
                        if (expected < 4)
                        {
                            if (!ButtonReady("다음")) return;
                            SessionState.SetInt(Key + "ExpectedReceipts", expected + 1); Click("다음");
                        }
                        else
                        {
                            Check(life.Settlement.IsComplete && life.IsResultReviewComplete && !life.CanAdvanceActivity,
                                "Four receipts must finish once.");
                            Capture("record-four-mixed-training"); Phase = 99; EditorApplication.ExitPlaymode(); return;
                        }
                        break;
                }
                next = EditorApplication.timeSinceStartup + (Phase == 30 || Phase == 43 ? .02 : .45);
            }
            catch (Exception error)
            {
                SessionState.SetBool(Key + "Active", false); EditorApplication.update -= Tick;
                Debug.LogError("[UDT3] TRAINING 4-2-2 PLAY AUDIT FAIL | Phase:" + Phase + " | " + error);
                RestoreEditor();
                EditorApplication.Exit(1);
            }
        }

        private static void Finish()
        {
            Check(Fingerprint(FlowSceneController.ScenePath(GameFlowScreen.Life)) == Saved("SourceSceneHash"),
                "Audit changed the production native scene.");
            Check(RoutineDialogueAudit.Fingerprint(RunStateFileStore.GetDebugSavePath()) == Saved("DefaultSaveHash") &&
                RoutineDialogueAudit.Fingerprint(FlowSceneController.SavePath) == Saved("FlowSaveHash") &&
                RoutineDialogueAudit.Fingerprint(Path.Combine(Application.persistentDataPath,
                    RunStateFileStore.DebugFolderName, "life_phase7_full18_owner.json")) == Saved("OwnerSaveHash"),
                "Audit touched a default/flow/owner save slot.");
            foreach (var screenshot in new[] { "training-seven-911x512", "training-seven-800x450", "record-three-concurrent",
                "record-first-settled", "record-real-play-resume", "record-four-mixed-training" })
                Check(File.Exists(Folder + "/" + screenshot + ".png"), "Screenshot was not captured: " + screenshot);
            RestoreEditor();
            int checks = SessionState.GetInt(Key + "Checks", 0);
            File.WriteAllText(Folder + "/native-play-report.json", "{\"status\":\"PASS\",\"checks\":" + checks +
                ",\"trainingCards\":7,\"renderProfiles\":[\"911x512\",\"800x450\"],\"threeXpRows\":true," +
                "\"locksRetained\":true,\"concurrentGauges422\":true,\"actualPlayRestartAtReceipt1\":true," +
                "\"fourMixedActivitiesExactlyOnce\":true,\"productionSceneAndOwnerSavesUnchanged\":true}");
            SessionState.SetBool(Key + "Active", false); EditorApplication.update -= Tick;
            Debug.Log("[UDT3] TRAINING 4-2-2 PLAY AUDIT PASS | NativeCards:7/7 | Profiles:911x512/800x450" +
                " | XPAndLocks:VISIBLE | Gauges:CONCURRENT_4_2_2 | ActualPlayRestart:RECEIPT1" +
                " | MixedSlots:4_EXACTLY_ONCE | OwnerSceneAndSaves:UNCHANGED | Checks:" + checks);
            EditorApplication.Exit(0);
        }
        private static string Fingerprint(string path)
        {
            using (var sha = SHA256.Create()) return File.Exists(path) ? Convert.ToBase64String(sha.ComputeHash(File.ReadAllBytes(path))) : "ABSENT";
        }
        private static void VerifyPngSize(string name, int width, int height)
        {
            byte[] png = File.ReadAllBytes(Folder + "/" + name + ".png");
            Check(png.Length > 24, "Incomplete screenshot: " + name);
            int actualWidth = png[16] << 24 | png[17] << 16 | png[18] << 8 | png[19];
            int actualHeight = png[20] << 24 | png[21] << 16 | png[22] << 8 | png[23];
            Check(actualWidth == width && actualHeight == height,
                "Screenshot dimensions changed before capture: " + name + " | " + actualWidth + "x" + actualHeight);
        }
        private static void ShowGameView(int width, int height)
        {
            var assembly = typeof(Editor).Assembly;
            Type sizesType = assembly.GetType("UnityEditor.GameViewSizes");
            object sizes = typeof(ScriptableSingleton<>).MakeGenericType(sizesType).GetProperty("instance").GetValue(null);
            object group = sizesType.GetMethod("GetGroup").Invoke(sizes, new object[] { 0 });
            int count = (int)group.GetType().GetMethod("GetTotalCount").Invoke(group, null), index = -1;
            for (int i = 0; i < count; i++)
            {
                object size = group.GetType().GetMethod("GetGameViewSize").Invoke(group, new object[] { i });
                if ((int)size.GetType().GetProperty("width").GetValue(size) == width &&
                    (int)size.GetType().GetProperty("height").GetValue(size) == height) { index = i; break; }
            }
            if (index < 0)
            {
                object size = Activator.CreateInstance(assembly.GetType("UnityEditor.GameViewSize"), new object[] {
                    Enum.ToObject(assembly.GetType("UnityEditor.GameViewSizeType"), 1), width, height, "UDT3 Training " + width + "x" + height });
                group.GetType().GetMethod("AddCustomSize").Invoke(group, new[] { size }); index = count;
            }
            var view = EditorWindow.GetWindow(assembly.GetType("UnityEditor.GameView"));
            view.GetType().GetProperty("selectedSizeIndex", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance).SetValue(view, index);
            view.position = new Rect(80, 60, width + 24, height + 64); view.Show(); view.Focus(); view.Repaint();
        }
    }
}
#endif
