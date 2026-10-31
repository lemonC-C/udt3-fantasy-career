#if UNITY_EDITOR
using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UDT3.Core;
using UDT3.DebugTools;
using UDT3.Runtime;
using UDT3.State;
using UDT3.UI;

namespace UDT3.EditorTools
{
    // Copy this audit tool into the isolated clone's runtime assembly only.
    // It reads the explicit generated fixture, never a gameplay save slot.
    [InitializeOnLoad]
    public static class CoreXpRewardUiFixture
    {
        internal const string Prefix = "UDT3.CoreXpRewardUiFixture.";
        private static EditorWindow gameView;
        private static double nextProgressWrite;
        static CoreXpRewardUiFixture()
        { EditorApplication.update += Tick; EditorApplication.playModeStateChanged += OnPlayModeChanged; }
        public static void Execute()
        {
            Need(Application.isBatchMode && !EditorApplication.isPlayingOrWillChangePlaymode &&
                Application.companyName == "UDT3_AutomatedAudit", "Requires an idle isolated audit batch project.");
            Need(SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null, "A graphics device is required.");
            string input = Argument("-coreXpUiFixture"), output = Argument("-coreXpUiEvidenceDirectory");
            Need(Path.IsPathRooted(input) && File.Exists(input) && Path.IsPathRooted(output), "Absolute fixture and evidence paths are required.");
            Directory.CreateDirectory(output);
            Need(Directory.GetFileSystemEntries(output).Length == 0, "Evidence directory must be fresh.");
            SessionState.SetString(Prefix + "Input", input);
            SessionState.SetString(Prefix + "Output", output);
            SessionState.SetBool(Prefix + "Active", true);
            SessionState.SetBool(Prefix + "Entered", false);
            SessionState.SetBool(Prefix + "PlayReady", false);
            SessionState.SetBool(Prefix + "Finished", false);
            SessionState.SetString(Prefix + "Progress", JsonUtility.ToJson(new Progress { stage = "request-play" }));
            SessionState.SetFloat(Prefix + "Deadline", (float)EditorApplication.timeSinceStartup + 120);
            EditorSceneManager.playModeStartScene = null;
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EnsureGameView();
            Application.runInBackground = true;
            EditorSettings.enterPlayModeOptionsEnabled = true;
            EditorSettings.enterPlayModeOptions = EnterPlayModeOptions.DisableDomainReload;
            WriteProgress();
            EditorApplication.EnterPlaymode();
        }
        private static void EnsureGameView()
        {
            if (gameView == null)
            {
                gameView = EditorWindow.GetWindow(typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView"));
                gameView.position = new Rect(20, 20, 1280, 780);
                gameView.Show(); gameView.Focus();
            }
            gameView.Repaint();
        }
        private static void OnPlayModeChanged(PlayModeStateChange state)
        {
            if (!SessionState.GetBool(Prefix + "Active", false)) return;
            var progress = ReadProgress(); progress.editorState = state.ToString();
            SessionState.SetString(Prefix + "Progress", JsonUtility.ToJson(progress));
            if (state == PlayModeStateChange.EnteredPlayMode) SessionState.SetBool(Prefix + "PlayReady", true);
            WriteProgress();
        }
        private static void Tick()
        {
            if (!SessionState.GetBool(Prefix + "Active", false)) return;
            EditorApplication.QueuePlayerLoopUpdate();
            EnsureGameView();
            var progress = ReadProgress(); progress.editorTicks++;
            progress.isPlaying = EditorApplication.isPlaying; progress.isPlayingOrChanging = EditorApplication.isPlayingOrWillChangePlaymode;
            SessionState.SetString(Prefix + "Progress", JsonUtility.ToJson(progress));
            if (EditorApplication.timeSinceStartup >= nextProgressWrite)
            { WriteProgress(); nextProgressWrite = EditorApplication.timeSinceStartup + 1; }
            if (SessionState.GetBool(Prefix + "Finished", false) && !EditorApplication.isPlayingOrWillChangePlaymode)
            {
                SessionState.SetBool(Prefix + "Active", false);
                EditorApplication.Exit(SessionState.GetBool(Prefix + "Passed", false) ? 0 : 1);
                return;
            }
            if (EditorApplication.timeSinceStartup > SessionState.GetFloat(Prefix + "Deadline", 0))
            { Finish(false, "Graphical fixture timed out."); return; }
            if (!EditorApplication.isPlaying || !SessionState.GetBool(Prefix + "PlayReady", false) || SessionState.GetBool(Prefix + "Entered", false)) return;
            SessionState.SetBool(Prefix + "Entered", true);
            try
            {
                var host = new GameObject("CoreXpRewardUiFixtureHost").AddComponent<CoreXpRewardUiFixtureHost>();
                Need(host != null && host.isActiveAndEnabled, "Graphical fixture host could not start.");
                progress = ReadProgress(); progress.stage = "host-created";
                SessionState.SetString(Prefix + "Progress", JsonUtility.ToJson(progress)); WriteProgress();
            }
            catch (Exception e) { Finish(false, "Host creation failed: " + e); }
        }
        internal static void Finish(bool passed, string reason, string detail = "")
        {
            string output = SessionState.GetString(Prefix + "Output", "");
            var report = new Report { status = passed ? "PASS" : "FAIL", reason = reason, detail = detail, progress = ReadProgress() };
            if (output != "") File.WriteAllText(Path.Combine(output, "ui-report.json"), JsonUtility.ToJson(report, true));
            SessionState.SetBool(Prefix + "Passed", passed);
            SessionState.SetBool(Prefix + "Finished", true);
            EditorApplication.isPlaying = false;
        }
        [Serializable] private sealed class Report
        {
            public string status, reason, detail;
            public Progress progress;
            public string scope = "Actual IMGUI render from supplied completed receipt; nine stat endpoints, delayed footer, return boundary, ACK/reload and injected blocked-save presentation. No complete combat/calendar handoff or real failed filesystem write is claimed.";
        }
        [Serializable] internal sealed class Progress
        {
            public string stage = "", editorState = "", lastGuiEvent = "";
            public string expectedRunId = "", boundRunId = "", firstLostRunAt = "";
            public bool isPlaying, isPlayingOrChanging, pendingResult, resultReady, screenshotExists;
            public bool runReferenceMatches, viewActiveSelf, viewActiveInHierarchy, viewEnabled, boundReceiptAcknowledged;
            public int editorTicks, hostUpdates, guiCalls, repaintCalls, frame, assertions, resultDraws, screenWidth, screenHeight;
            public int boundReceiptCount;
            public float footerWidth;
        }
        internal static Progress ReadProgress() => JsonUtility.FromJson<Progress>(SessionState.GetString(Prefix + "Progress", "{}"));
        internal static void Publish(Progress progress)
        { SessionState.SetString(Prefix + "Progress", JsonUtility.ToJson(progress)); }
        private static void WriteProgress()
        {
            string output = SessionState.GetString(Prefix + "Output", "");
            if (output != "") File.WriteAllText(Path.Combine(output, "ui-progress.json"), JsonUtility.ToJson(ReadProgress(), true));
        }
        private static string Argument(string name)
        {
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i + 1 < args.Length; i++) if (args[i] == name) return args[i + 1];
            return "";
        }
        internal static void Need(bool okay, string reason) { if (!okay) throw new InvalidOperationException(reason); }
    }

    public sealed class CoreXpRewardUiFixtureHost : MonoBehaviour
    {
        private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic;
        private HalfMonthPlanPlayTest view;
        private RunState run;
        private string fixture, playerBefore, eventId, output;
        private int stage, assertions;
        private double started;
        private int initialDraws;
        private Sprite background;
        private int hostUpdates, guiCalls, repaintCalls;
        private HalfMonthXpProgression expectedProgression;

        private void Start()
        {
            try
            {
                Publish("host-start");
                output = SessionState.GetString(CoreXpRewardUiFixture.Prefix + "Output", "");
                fixture = File.ReadAllText(SessionState.GetString(CoreXpRewardUiFixture.Prefix + "Input", ""));
                BindFresh();
                eventId = run.CoreXpRewards.PendingPresentation.EventId;
                background = EncounterBackgroundCatalog.Load()?.ForCore(eventId);
                playerBefore = JsonUtility.ToJson(run.PlayerState);
                JsonUtility.FromJsonOverwrite("{\"lifeCoreVisitActive\":true}", run);
                Check(view.HasPendingCoreXpReward && !view.IsCoreXpRewardPresentationReady, "Final Core narration was hidden by growth UI.");
                JsonUtility.FromJsonOverwrite("{\"lifeCoreVisitActive\":false}", run);
                Check(view.IsCoreXpRewardPresentationReady && !view.ContinueCoreXpReward(), "Continue accepted before growth presentation.");
                started = Time.realtimeSinceStartupAsDouble;
                stage = 1;
                Publish("wait-first-render");
            }
            catch (Exception e) { Fail(e); }
        }

        private void BindFresh()
        {
            Check(RunStateJsonSerializer.TryDeserialize(fixture, out run), "Generated fixture did not deserialize.");
            Check(run.CoreXpRewards.PendingPresentation != null && CoreXpRewardService.Validate(run, out _), "Generated fixture has no valid pending receipt.");
            // Only simulate the presentation boundary; the actual owned-return transaction
            // is exercised by the integration audit, not this isolated view fixture.
            JsonUtility.FromJsonOverwrite("{\"lifeCoreVisitActive\":false}", run);
            if (view != null) Destroy(view.gameObject);
            var owner = new GameObject("InactiveLifeUiFixture"); owner.SetActive(false);
            view = owner.AddComponent<HalfMonthPlanPlayTest>();
            var catalog = AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
            var calendar = AssetDatabase.LoadAssetAtPath<LifeCalendarDefinition>("Assets/_UDT3/Data/System/LifeCalendar.asset");
            var typography = AssetDatabase.LoadAssetAtPath<GameTypography>("Assets/_UDT3/UI/GameTypography.asset");
            Check(catalog != null && calendar != null && typography != null, "UI assets missing.");
            var life = new HalfMonthXpProgression(calendar.CreateCalendar(), run.PlayerState, catalog.IsKnownActivity,
                id => { var card = catalog.FindCard(id); return new ActivityGrowthInput(id, card.PrimaryStatId.Value, card.PrimaryXp); },
                StatXpOverflowPolicy.Discard);
            expectedProgression = life;
            Set("catalog", catalog); Set("typography", typography); Set("calendarDefinition", calendar);
            Set("persistLifeProgress", false);
            // Finish the real MonoBehaviour lifecycle before injecting the supplied run.
            // An inactive AddComponent may defer Awake; a later initialization would
            // otherwise replace the injected memory-only progression without an error.
            view.enabled = true;
            owner.SetActive(true);
            Check(view.Progression != null && !view.IsSaveBlocked, "Disposable view lifecycle initialization failed.");
            view.enabled = false;
            owner.SetActive(false);
            Set("progression", life); Set("lifeRunState", run); Set("currentScreen", PlanScreen.Results);
            Set("localPresentationBusy", false); Set("menuEntering", false);
            Set("homePresentationStart", -1d); Set("activityPresentationStart", -1d);
            Set("visitResultFadeStart", -1d); Set("visitReturnStart", -1d);
            Set("viewWidth", 1280f); Set("viewHeight", 720f);
            Set("viewScale", Mathf.Min(Screen.width / 1280f, Screen.height / 720f));
            Set("viewOrigin", new Vector2((Screen.width - 1280 * Mathf.Min(Screen.width / 1280f, Screen.height / 720f)) * .5f,
                (Screen.height - 720 * Mathf.Min(Screen.width / 1280f, Screen.height / 720f)) * .5f));
            Call("TickCoreXpRewardPresentation");
        }

        private void Update()
        {
            hostUpdates++;
            Publish("stage-" + stage);
            if (stage == 0 || view == null) return;
            try
            {
                RequireBindings("Update");
                if (stage == 1)
                {
                    if (view.CoreXpRewardDrawCount < 2) return;
                    Check(view.PresentedCoreXpRewardContinueRect == Rect.zero, "Continue footer appeared during growth.");
                    Check(view.CompleteCoreXpRewardPresentation(), "Could not finish presentation without awarding XP.");
                    initialDraws = view.CoreXpRewardDrawCount; stage = 2; return;
                }
                if (stage == 2)
                {
                    if (view.CoreXpRewardDrawCount <= initialDraws) return;
                    var receipt = run.CoreXpRewards.PendingPresentation;
                    Check(view.PresentedCoreXpRewardTotalXp == receipt.TotalXp, "Displayed total differs from receipt.");
                    Check(view.PresentedCoreXpRewardContinueRect.width > 0, "Continue footer did not appear.");
                    foreach (var change in receipt.StatChanges)
                    {
                        Check(view.TryGetPresentedCoreXpProgress(change.StatId, out float shown), "Stat absent from UI: " + change.StatId);
                        float expected = change.AfterValue + (change.AfterValue == 100 ? 0 :
                            (float)change.AfterXp / StatGrowthCalculator.NextXp(change.AfterValue, run.PlayerState.GrowthProfile));
                        Check(Mathf.Abs(shown - expected) < .0001f, "Displayed endpoint differs: " + change.StatId);
                    }
                    Check(JsonUtility.ToJson(run.PlayerState) == playerBefore, "Rendering replayed XP.");
                    ScreenCapture.CaptureScreenshot(Path.Combine(output, "core-growth-result.png"));
                    stage = 20; started = Time.realtimeSinceStartupAsDouble; return;
                }
                if (stage == 20)
                {
                    if (Time.realtimeSinceStartupAsDouble - started < .3 || !File.Exists(Path.Combine(output, "core-growth-result.png"))) return;
                    Check(view.ContinueCoreXpReward() && !view.HasPendingCoreXpReward && !view.ContinueCoreXpReward(), "ACK or duplicate Continue boundary failed.");
                    Check(JsonUtility.ToJson(run.PlayerState) == playerBefore, "ACK replayed XP.");
                    Check(RunStateJsonSerializer.TrySerialize(run, out string saved) && RunStateJsonSerializer.TryDeserialize(saved, out var loaded) &&
                        loaded.CoreXpRewards.PendingPresentation == null, "Acknowledged receipt returned after reload.");
                    BindFresh();
                    Check(view.HasPendingCoreXpReward && JsonUtility.ToJson(run.PlayerState) == playerBefore, "Unacknowledged reload lost its result or replayed XP.");
                    Check(CoreXpRewardService.TryAcknowledge(run, eventId, out _), "Blocked-checkpoint fixture ACK failed.");
                    Set("coreXpPresentationRun", run);
                    Set("coreXpAcknowledgementAwaitingSave", run.CoreXpRewards.Find(eventId));
                    Set("saveBlocked", true); Call("TickCoreXpRewardPresentation");
                    Check(view.HasPendingCoreXpReward && !view.ContinueCoreXpReward(), "Failed-save presentation released its pending handoff.");
                    Set("saveBlocked", false); Call("TickCoreXpRewardPresentation");
                    Check(!view.HasPendingCoreXpReward && !view.ContinueCoreXpReward(), "Successful save retry failed to release exactly once.");
                    Check(JsonUtility.ToJson(run.PlayerState) == playerBefore, "Retry replayed XP.");
                    stage = 3; started = Time.realtimeSinceStartupAsDouble; return;
                }
                if (stage == 3 && Time.realtimeSinceStartupAsDouble - started > .6)
                {
                    Check(File.Exists(Path.Combine(output, "core-growth-result.png")), "Screenshot did not finish.");
                    CoreXpRewardUiFixture.Finish(true, "", assertions + " presentation checks; no owner save access.");
                    stage = 0;
                }
            }
            catch (Exception e) { Fail(e); }
        }

        private void OnGUI()
        {
            guiCalls++;
            if (Event.current.type == EventType.Repaint) repaintCalls++;
            Publish("stage-" + stage, Event.current.type.ToString());
            try
            {
                RequireBindings("OnGUI-before-draw");
                if (stage == 0 || view == null || !view.HasPendingCoreXpReward) return;
                GUI.color = Color.white;
                if (background != null) SceneUiDrawing.DrawSprite(new Rect(0, 0, Screen.width, Screen.height), background, ScaleMode.ScaleAndCrop);
                else GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.grayTexture);
                Call("EnsureStyles");
                Publish("stage-" + stage + "-after-styles", Event.current.type.ToString());
                RequireBindings("OnGUI-after-styles");
                Call("TryDrawCoreXpRewardPresentation");
                Publish("stage-" + stage + "-after-draw", Event.current.type.ToString());
                RequireBindings("OnGUI-after-draw");
            }
            catch (Exception e) { Fail(e); }
        }
        private void Set(string field, object value) => typeof(HalfMonthPlanPlayTest).GetField(field, Flags).SetValue(view, value);
        private void Call(string method) => typeof(HalfMonthPlanPlayTest).GetMethod(method, Flags).Invoke(view, null);
        private void Check(bool condition, string reason) { assertions++; CoreXpRewardUiFixture.Need(condition, reason); }
        [Serializable] private sealed class LostBindings
        {
            public string boundary, expectedRunId, actualRunId, expectedPlayerJson, actualPlayerJson;
            public string expectedProgressionJson, actualProgressionJson, actualRunJson, stack;
            public int frame, viewInstanceId;
            public bool actualRunNull, sameRun, sameProgression, samePlayer, viewActive, viewEnabled;
        }
        private void RequireBindings(string boundary)
        {
            if (stage != 1 && stage != 2 && stage != 20) return;
            bool same = view != null && ReferenceEquals(view.LifeRunState, run) && ReferenceEquals(view.Progression, expectedProgression);
            if (same && view.HasPendingCoreXpReward) return;
            Publish("lost-bindings-" + boundary);
            var actual = view != null ? view.LifeRunState : null;
            var detail = new LostBindings
            {
                boundary = boundary, frame = Time.frameCount, viewInstanceId = view != null ? System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(view) : 0,
                expectedRunId = run?.RunId ?? "", actualRunId = actual?.RunId ?? "", actualRunNull = actual == null,
                sameRun = ReferenceEquals(actual, run), sameProgression = view != null && ReferenceEquals(view.Progression, expectedProgression),
                samePlayer = view != null && ReferenceEquals(view.Player, run?.PlayerState),
                viewActive = view != null && view.gameObject.activeInHierarchy, viewEnabled = view != null && view.enabled,
                expectedPlayerJson = run != null ? JsonUtility.ToJson(run.PlayerState) : "null",
                actualPlayerJson = view?.Player != null ? JsonUtility.ToJson(view.Player) : "null",
                expectedProgressionJson = expectedProgression != null ? JsonUtility.ToJson(expectedProgression.CaptureState()) : "null",
                actualProgressionJson = view?.Progression != null ? JsonUtility.ToJson(view.Progression.CaptureState()) : "null",
                actualRunJson = actual != null ? JsonUtility.ToJson(actual) : "null", stack = Environment.StackTrace
            };
            File.WriteAllText(Path.Combine(output, "ui-lost-bindings.json"), JsonUtility.ToJson(detail, true));
            throw new InvalidOperationException("Fixture binding lost at " + boundary + " frame " + Time.frameCount +
                ": sameRun=" + detail.sameRun + ", sameProgression=" + detail.sameProgression + ", actualRunNull=" + detail.actualRunNull);
        }
        private void Publish(string label, string guiEvent = "")
        {
            var progress = CoreXpRewardUiFixture.ReadProgress();
            progress.stage = label; progress.hostUpdates = hostUpdates; progress.guiCalls = guiCalls;
            progress.repaintCalls = repaintCalls; progress.frame = Time.frameCount; progress.assertions = assertions;
            progress.resultDraws = view != null ? view.CoreXpRewardDrawCount : 0;
            progress.pendingResult = view != null && view.HasPendingCoreXpReward;
            progress.resultReady = view != null && view.IsCoreXpRewardPresentationReady;
            progress.footerWidth = view != null ? view.PresentedCoreXpRewardContinueRect.width : 0;
            var actual = view != null ? view.LifeRunState : null;
            progress.expectedRunId = run?.RunId ?? ""; progress.boundRunId = actual?.RunId ?? "";
            progress.runReferenceMatches = ReferenceEquals(actual, run);
            progress.viewActiveSelf = view != null && view.gameObject.activeSelf;
            progress.viewActiveInHierarchy = view != null && view.gameObject.activeInHierarchy;
            progress.viewEnabled = view != null && view.enabled;
            progress.boundReceiptCount = actual?.CoreXpRewards?.Receipts?.Count ?? 0;
            progress.boundReceiptAcknowledged = eventId != null && actual?.CoreXpRewards?.Find(eventId)?.FeedbackAcknowledged == true;
            if (run != null && view != null && !progress.runReferenceMatches && progress.firstLostRunAt == "")
                progress.firstLostRunAt = label + " frame=" + Time.frameCount;
            progress.screenWidth = Screen.width; progress.screenHeight = Screen.height;
            if (guiEvent != "") progress.lastGuiEvent = guiEvent;
            progress.screenshotExists = output != null && File.Exists(Path.Combine(output, "core-growth-result.png"));
            CoreXpRewardUiFixture.Publish(progress);
        }
        private void Fail(Exception e)
        {
            stage = 0;
            CoreXpRewardUiFixture.Finish(false, (e.InnerException ?? e).ToString(), assertions + " checks before failure.");
        }
    }
}
#endif
