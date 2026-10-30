using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;
using UDT3.UI;

namespace UDT3.DebugTools
{
    /// <summary>
    /// Explicit built-player audit only. Observes the real Boot/Title, then opens a
    /// separate, memory-only C01 fixture. It does not navigate the ordinary game,
    /// restore/write player saves, drive native input, or prove normal stat growth.
    /// </summary>
    public sealed class C01SequentialPlayerSmoke : MonoBehaviour
    {
        const string Flag = "-c01SequentialPlayerSmoke";
        const string Prefix = C01SequentialContent.NodePrefix;
        const string AuditCompany = "UDT3_AutomatedAudit", AuditProduct = "WF03C01";
        const string BootPath = "Assets/_UDT3/Scenes/GameFlow/00_Boot.unity";
        const string TitlePath = "Assets/_UDT3/Scenes/GameFlow/01_Title.unity";
        const string FixtureScene = "C01SequentialPlayerSmoke_MemoryFixture";

        // Assigned only on an inactive Boot-scene copy by the guarded build helper.
        // With no CLI opt-in this component stays inactive and performs no work.
        public GameTypography auditTypography;

        [Serializable] sealed class Shot
        {
            public string label, path, node, sha256, speaker, speakerId, displayRole;
            public int width, height, bytes, drawCount, firstLine = -1, lastLine = -1, narrationLines, dialogueLines;
            public bool popup;
        }
        [Serializable] sealed class PresentationScreen
        {
            public string node, speaker, speakerId, displayRole;
            public int firstLine, lastLine, narrationLines, dialogueLines, drawCount;
            public bool popup, finalSegment, performanceConfirmed;
        }
        [Serializable] sealed class SavedFile
        { public string path, sha256; }
        [Serializable] sealed class Input
        { public string node, kind, value; public int drawCount; public bool accepted; }
        [Serializable] sealed class ActorSource
        { public string npcId, resourcePath, spriteName; }
        [Serializable] sealed class Receipt
        {
            public string version = "C01_SEQUENTIAL_BUILT_PLAYER_SMOKE_ISOLATION_V2";
            public string status = "RUNNING", failure = "", startedUtc, finishedUtc;
            public string scope = "Actual Windows player: observe the original Boot-to-Title, then replace the visible scene with a separate in-memory A/J/DEEP/name-unknown C01 fixture using the real CorePresentationView public UI APIs and Repaint guards. Not ordinary Boot-to-C01 navigation, native device input, all routes, normal-growth reachability, combat coverage or a fun verdict.";
            public string company, product, unityVersion, persistentDataPath, definitionResource, graphJsonSha256;
            public string fixture = "A28_J_DEEP_ASK", fixturePlayerName = "순차검수", result, depth, axis, side;
            public int fixtureCraft = 28, fixtureStamina = 10, contentVersion, contentSchemaVersion, graphNodeCount;
            public int assertions, displayedGroups, readingAdvances, choiceInputs, abilityMenus, exitCallbacks;
            public int width, height, runtimeErrors, npcPortraitFrames, hiddenPortraitFrames;
            public int activeCameras, activeAudioListeners, drawCount, lastFrameCount, fixtureStartedFrameCount;
            public int isolationChecks, narrationOnlyScreens, singleDialogueScreens, groupedNarrationScreens, popupIsolationScreens;
            public int narrationToDialogueTransitions, consecutiveSpeakerTransitions, intermediatePerformanceGuards;
            public string presentationPolicy = "Consecutive narration may share one screen; narration has no dialogue panel/speaker/character portrait. Each spoken screen contains exactly one source line and one speaker. Actual node performance is confirmed only after its final displayed segment. This is a fresh memory-only representative fixture.";
            public int firstFrameCount = -1;
            public string firstFrameCountMeaning = "First Update frame observing an actual CorePresentationView Repaint (DrawCount > 0); -1 means none observed.";
            public string diagnosticMode, presentedNode, fixtureCameraClearFlags;
            public int fixtureCameraTargetDisplay;
            public bool bootObserved, titleObserved, titleMenuReady, bootScreenshotCaptured;
            public bool memoryOnly, hasOwnedPersistence, fixtureKnownAtEntry = false;
            public bool askedNameSeen, nameIntroductionSeen, resolvedPlayerNameSeen;
            public bool originalPlayerPreserved, numericRelationshipsPreserved, diskSaveFilesUnchanged, flowSessionProfileUnchanged;
            public bool partialTextAdvanceRejected, revealDidNotConfirmPerformance, fullDemoNavigationVerified = false;
            public bool nativeDeviceInputVerified = false, normalStatGrowthVerified = false;
            public string[] visitedNodes, confirmedActions, performanceActionsObservedAfterRepaint;
            public string saveBeforeSha256, saveAfterSha256, profileBeforeJson, profileAfterJson;
            public List<Shot> screenshots = new List<Shot>();
            public List<Input> inputs = new List<Input>();
            public List<ActorSource> actorPortraitSources = new List<ActorSource>();
            public List<PresentationScreen> presentationScreens = new List<PresentationScreen>();
            public List<SavedFile> saveFilesBefore = new List<SavedFile>();
            public List<SavedFile> saveFilesAfter = new List<SavedFile>();
            public List<string> errors = new List<string>();
        }
        [Serializable] sealed class Profile
        {
            public string playerName, feedback, completedPrologueMemoryJson;
            public int month, day;
            public bool profileConfirmed, startFresh, seamlessSceneEntryPending;
            public float masterVolume, effectsVolume, entranceMusicVolume;
            public Sprite entranceBackground;
            public AudioClip entranceMusic;
            public Color entranceShade;
        }

        Receipt receipt;
        GameTypography typography;
        CoreEventDefinition definition;
        CoreEventRunner runner;
        CorePresentationView view;
        FlowSession originalSession;
        GameObject fixtureRoot;
        Camera fixtureCamera;
        string folder, mode = "startup", pendingPath = "", pendingLabel = "", pendingNode = "";
        string fullFrameKey = "", playerBefore, cardsBefore, relationshipsBefore;
        int waitDraw, waitFrame, exitCallbacks;
        double deadline;
        double nextDiagnosticWrite;
        bool finishing, checkedReadingGuard;
        readonly HashSet<string> shots = new HashSet<string>();
        readonly HashSet<string> groups = new HashSet<string>();
        readonly List<string> visited = new List<string>();
        readonly HashSet<string> observedPerformance = new HashSet<string>();
        readonly HashSet<string> isolationScreens = new HashSet<string>();
        string previousScreenNode = "", previousScreenSpeaker = "";
        int previousScreenEnd = -1;
        bool previousScreenDialogue;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void OptIn()
        {
            if (Application.isEditor) return;
            string[] args = Environment.GetCommandLineArgs();
            if (!args.Contains(Flag)) return;
            try
            {
                Require(Application.platform == RuntimePlatform.WindowsPlayer &&
                    Application.companyName == AuditCompany && Application.productName == AuditProduct,
                    "Sequential player smoke requires the dedicated Windows UDT3_AutomatedAudit/WF03C01 build.");
                Require(SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null, "A real graphics device is required; do not use -nographics.");
                Require(args.Count(arg => arg == Flag) == 1, "Exactly one player-smoke flag is required.");
                int index = Array.IndexOf(args, Flag);
                Require(index + 1 < args.Length && !args[index + 1].StartsWith("-", StringComparison.Ordinal), "An explicit new evidence directory is required.");
                string destination = EvidenceDirectory(args[index + 1]);
                // These checks precede directory creation, runInBackground, or any fixture object.
                Require(SceneManager.GetActiveScene().path == BootPath && SceneManager.GetActiveScene().buildIndex == 0,
                    "The smoke must start in the original main-list Boot scene.");
                var anchors = FindObjectsByType<C01SequentialPlayerSmoke>(FindObjectsInactive.Include)
                    .Where(item => item.auditTypography != null).ToArray();
                Require(anchors.Length == 1 && !anchors[0].gameObject.activeInHierarchy,
                    "The guarded build must contain one inactive Boot typography anchor.");
                var fonts = anchors[0].auditTypography;
                fonts.Validate();
                Directory.CreateDirectory(destination);
                var owner = new GameObject("C01 sequential explicit player smoke");
                DontDestroyOnLoad(owner);
                var driver = owner.AddComponent<C01SequentialPlayerSmoke>();
                driver.folder = destination;
                driver.typography = fonts; // Keep the reference after the original Boot unloads.
                driver.receipt = new Receipt
                {
                    startedUtc = DateTime.UtcNow.ToString("o"), company = Application.companyName,
                    product = Application.productName, unityVersion = Application.unityVersion,
                    persistentDataPath = Application.persistentDataPath, bootObserved = true
                };
                driver.receipt.saveFilesBefore = driver.SaveSnapshot();
                driver.receipt.saveBeforeSha256 = SnapshotHash(driver.receipt.saveFilesBefore);
                driver.deadline = Time.realtimeSinceStartupAsDouble + 240;
                Application.logMessageReceived += driver.Log;
                Application.runInBackground = true;
                Screen.SetResolution(1280, 720, FullScreenMode.Windowed);
                driver.Write();
            }
            catch (Exception error)
            {
                // Invalid identity/path never creates evidence in an arbitrary location.
                Debug.LogError("[UDT3 Sequential Player] OPT-IN REJECTED | " + error);
                Application.Quit(1);
            }
        }

        void Log(string message, string stack, LogType type)
        {
            if (receipt != null && !finishing && (type == LogType.Error || type == LogType.Exception || type == LogType.Assert))
                receipt.errors.Add(message + "\n" + stack);
        }
        void OnDestroy() { Application.logMessageReceived -= Log; }

        void Update()
        {
            if (receipt == null || finishing) return;
            try
            {
                if (mode == "drive")
                {
                    bool firstDrawObserved = SampleFixtureDiagnostics();
                    if (firstDrawObserved || Time.realtimeSinceStartupAsDouble >= nextDiagnosticWrite)
                    {
                        Write();
                        nextDiagnosticWrite = Time.realtimeSinceStartupAsDouble + 1;
                    }
                }
                Check(Time.realtimeSinceStartupAsDouble < deadline, "Built-player smoke exceeded 240 seconds.");
                Check(receipt.errors.Count == 0, "Unity runtime error: " + receipt.errors.FirstOrDefault());
                if (pendingPath != "") { if (!FinishShot()) return; }
                if (mode == "startup") { ObserveBootTitle(); return; }
                if (mode == "fixture") { BeginFixture(); return; }
                if (view == null || view.DrawCount <= waitDraw || Time.frameCount <= waitFrame) return;
                Drive();
            }
            catch (Exception error) { Finish(error); }
        }

        void ObserveBootTitle()
        {
            Scene scene = SceneManager.GetActiveScene();
            Check(scene.path == BootPath || scene.path == TitlePath, "Unexpected ordinary scene before the fixture: " + scene.path);
            var flow = FindAnyObjectByType<FlowSceneController>();
            if (scene.path == BootPath)
            {
                if (Screen.width == 1280 && Screen.height == 720 && !shots.Contains("01-boot") &&
                    flow != null && flow.IsReady && flow.bootLogo != null && flow.bootLogo.alpha >= .85f)
                    Capture("01-boot", "");
                return;
            }
            receipt.titleObserved = true;
            var title = FindAnyObjectByType<TitleScreenView>();
            if (flow == null || !flow.IsReady || flow.screen != GameFlowScreen.Title || flow.IsUiTransitioning ||
                title == null || title.IsMenuTransitioning || title.titlePanel == null || !title.titlePanel.activeInHierarchy) return;
            var button = title.titlePanel.GetComponentsInChildren<UnityEngine.UI.Button>().FirstOrDefault(item => item.interactable);
            if (button == null || !button.IsActive() || Screen.width != 1280 || Screen.height != 720) return;
            receipt.titleMenuReady = true;
            if (!shots.Contains("02-title")) { Capture("02-title", ""); return; }
            originalSession = FindAnyObjectByType<FlowSession>();
            Check(originalSession != null, "Normal Boot/Title did not create its original FlowSession.");
            receipt.profileBeforeJson = ProfileJson(originalSession);
            mode = "fixture";
            Write();
        }

        void BeginFixture()
        {
            definition = C01SequentialContent.Load();
            Check(C01SequentialContent.IsSequential(definition), "The built Resources graph is not the expected sequential C01 v3.");
            receipt.definitionResource = C01SequentialContent.ResourcePath;
            receipt.contentVersion = definition.ContentVersion;
            receipt.contentSchemaVersion = definition.ContentSchemaVersion;
            receipt.graphNodeCount = definition.Nodes.Count;
            receipt.graphJsonSha256 = Hash(Encoding.UTF8.GetBytes(JsonUtility.ToJson(definition, false)));
            var state = RunState.CreateDebugInitialState(definition.EventId.Value, definition.OpeningNodeId.Value);
            Check(state.PlayerState.SetPlayerName(receipt.fixturePlayerName) &&
                state.PlayerState.SetStatValueForDebug("STAT_CRAFT", receipt.fixtureCraft) &&
                state.PlayerState.SetStatValueForDebug("STAT_STAMINA", receipt.fixtureStamina), "Detached fixture creation failed.");
            Check(!state.MemoryState.ContainsGlobalTag(C01SequentialContent.NameTag), "Name-unknown fixture already knows the name.");

            // Runtime-created scene only. No stored GameFlow/04 scene is opened or initialized.
            Scene scene = SceneManager.CreateScene(FixtureScene);
            SceneManager.SetActiveScene(scene);
            fixtureRoot = new GameObject("Memory-only sequential C01 representative fixture");
            SceneManager.MoveGameObjectToScene(fixtureRoot, scene);
            fixtureRoot.SetActive(false);
            BindPortraits();
            runner = fixtureRoot.AddComponent<CoreEventRunner>();
            Check(runner.TryInitializeMemorySession(definition, state, out string reason), "Memory-only runner initialize failed: " + reason);
            Check(runner.IsMemoryOnly && !runner.HasOwnedPersistence && runner.UsesDeferredPerformance,
                "Fixture runner must have no disk fallback or owned checkpoint writer.");
            receipt.memoryOnly = runner.IsMemoryOnly;
            receipt.hasOwnedPersistence = runner.HasOwnedPersistence;
            playerBefore = JsonUtility.ToJson(state.PlayerState);
            cardsBefore = JsonUtility.ToJson(state.MemoryCards);
            relationshipsBefore = RelationshipResources(state);
            view = fixtureRoot.AddComponent<CorePresentationView>();
            view.BindRunner(runner, typography, () => exitCallbacks++);

            // Remove the original Title from the display without invoking navigation or Life.
            // The naturally-created persistent FlowSession stays alive and is only observed.
            Scene title = SceneManager.GetSceneByPath(TitlePath);
            Check(title.IsValid() && title.isLoaded, "Original Title disappeared before the fixture handoff.");
            foreach (var root in title.GetRootGameObjects()) root.SetActive(false);

            // The original Title camera is now inactive. The standalone fixture
            // needs its own real game camera for the player render/Repaint loop.
            var cameraObject = new GameObject("C01 audit camera");
            cameraObject.transform.SetParent(fixtureRoot.transform, false);
            cameraObject.transform.localPosition = new Vector3(0, 0, -10);
            cameraObject.tag = "MainCamera";
            fixtureCamera = cameraObject.AddComponent<Camera>();
            fixtureCamera.enabled = true;
            fixtureCamera.clearFlags = CameraClearFlags.SolidColor;
            fixtureCamera.backgroundColor = Color.black;
            fixtureCamera.cullingMask = 0; // This fixture renders the actual screen-space Core UI only.
            fixtureCamera.targetDisplay = 0;
            fixtureCamera.targetTexture = null;
            fixtureCamera.rect = new Rect(0, 0, 1, 1);
            fixtureCamera.orthographic = true;
            var listeners = FindObjectsByType<AudioListener>()
                .Count(listener => listener.enabled && listener.gameObject.activeInHierarchy);
            if (listeners == 0) cameraObject.AddComponent<AudioListener>();
            fixtureRoot.SetActive(true);
            receipt.fixtureStartedFrameCount = Time.frameCount;
            SampleFixtureDiagnostics();
            Check(receipt.activeCameras == 1 && fixtureCamera.isActiveAndEnabled,
                "The representative fixture requires exactly one active game camera.");
            Check(receipt.activeAudioListeners == 1,
                "The representative fixture requires exactly one active AudioListener.");
            Check(view.MayPresentInActiveScene, "The standalone fixture is not permitted to display the real Core UI.");
            mode = "drive";
            Mark();
            Write();
        }

        bool SampleFixtureDiagnostics()
        {
            receipt.diagnosticMode = mode;
            receipt.lastFrameCount = Time.frameCount;
            receipt.activeCameras = FindObjectsByType<Camera>().Count(camera => camera.enabled && camera.gameObject.activeInHierarchy);
            receipt.activeAudioListeners = FindObjectsByType<AudioListener>().Count(listener => listener.enabled && listener.gameObject.activeInHierarchy);
            receipt.drawCount = view != null ? view.DrawCount : 0;
            receipt.presentedNode = view != null ? view.PresentedNodeId : "";
            receipt.fixtureCameraClearFlags = fixtureCamera != null ? fixtureCamera.clearFlags.ToString() : "MISSING";
            receipt.fixtureCameraTargetDisplay = fixtureCamera != null ? fixtureCamera.targetDisplay : -1;
            if (receipt.firstFrameCount >= 0 || receipt.drawCount == 0) return false;
            receipt.firstFrameCount = Time.frameCount;
            return true;
        }

        void BindPortraits()
        {
            const string resource = "Prologue/ReturnDayPortraits";
            var media = Resources.Load<NpcMediaCatalog>(resource);
            Check(media != null, "The shipped NPC portrait catalog is missing.");
            foreach (string id in new[] { "NPC_COACHMAN", "FRIEND_URIYA", "FRIEND_DEBORAH", "FRIEND_TIMOTHY" })
            {
                Sprite sprite = media.Find(id)?.portraitSprite;
                Check(sprite != null, "The shipped portrait is missing: " + id);
                Check(FlowNpcActor.Find(id) == null, "An unexpected duplicate actor exists before the standalone fixture: " + id);
                var actorObject = new GameObject("C01 memory actor " + id);
                actorObject.transform.SetParent(fixtureRoot.transform, false);
                var actor = actorObject.AddComponent<FlowNpcActor>();
                actor.npcId = id; actor.portrait = sprite;
                receipt.actorPortraitSources.Add(new ActorSource { npcId = id, resourcePath = resource, spriteName = sprite.name });
            }
        }

        void Drive()
        {
            Check(runner.IsMemoryOnly && !runner.HasOwnedPersistence, "Runner gained a persistence owner.");
            var node = definition.FindNode(runner.RunState.CurrentNodeId.Value);
            Check(node != null, "Current fixture node is missing.");
            if (!visited.Contains(node.NodeId.Value)) visited.Add(node.NodeId.Value);
            Check(C01SequentialContent.TryValidate(definition, runner.RunState, out string reason), "Runtime v3 provenance failed: " + reason);
            if (node.NodeType.Value == CoreNodeTypeIds.Complete)
            {
                if (exitCallbacks == 0) return;
                Check(exitCallbacks == 1, "The final black-frame completion callback repeated.");
                VerifyCompleted();
                Finish(null);
                return;
            }
            if (!view.IsSceneInteractionReady || view.IsEntryTransitionActive) return;
            if (!checkedReadingGuard && node.NodeId.Value == definition.OpeningNodeId.Value)
            {
                Check(!view.IsTextComplete, "The initial reading guard could not observe partial text.");
                string before = StateJson(runner.RunState);
                Check(!view.TryAdvancePresentation() && StateJson(runner.RunState) == before, "Partial source text advanced or changed state.");
                receipt.partialTextAdvanceRejected = true;
                view.StepTextReveal(100, true);
                Check(view.IsTextComplete && StateJson(runner.RunState) == before && !runner.IsCurrentPerformanceConfirmed,
                    "The reveal API confirmed work without a final visible frame.");
                receipt.revealDidNotConfirmPerformance = true;
                checkedReadingGuard = true;
                Mark(); return;
            }
            string key = node.NodeId.Value + ":" + view.CurrentLineIndex + ":" + view.IsChoicePopupOpen;
            if (!view.IsTextComplete) { view.StepTextReveal(100, true); fullFrameKey = ""; Mark(); return; }
            if (view.IsChoicePopupOpen && !view.IsChoicePopupReady) return;
            if (fullFrameKey != key) { fullFrameKey = key; Mark(); return; }
            Check(view.PresentedNodeId == node.NodeId.Value && view.PresentedLineIndex == view.CurrentLineIndex,
                "The public action ran before this node was rendered.");
            Check(view.IsPresentedLayoutInsideSafeArea && view.ArePresentedTextsFitting && view.AreChoicePopupTextsFitting,
                "Actual player layout overflow: " + view.PresentedLayoutFailure);
            Check(Screen.width == 1280 && Screen.height == 720, "Built viewport did not become 1280x720.");
            Check(!view.CurrentText.Contains("[PLAYER_NAME]"), "A player-name token remained on screen.");
            CheckPresentationIsolation(node);
            if (view.IsPortraitVisible)
            {
                Check(view.PresentedPortraitRect.width > 0 && view.PresentedPortraitRect.height > 0 &&
                    FlowNpcActor.Find(view.CurrentNpcSpeakerId)?.portrait != null, "An actual NPC portrait was not drawn.");
                receipt.npcPortraitFrames++;
            }
            else
            {
                Check(view.PresentedPortraitRect.width == 0, "A narration/choice frame retained a portrait.");
                receipt.hiddenPortraitFrames++;
            }
            if (!view.IsChoicePopupOpen)
            {
                if (groups.Add(node.NodeId.Value + ":" + view.CurrentLineIndex)) receipt.displayedGroups++;
                if (view.CurrentText.Contains("이름이 뭐였지?")) receipt.askedNameSeen = true;
                if (view.CurrentText.Contains(receipt.fixturePlayerName + "요.")) receipt.nameIntroductionSeen = true;
                if (view.CurrentText.Contains(receipt.fixturePlayerName)) receipt.resolvedPlayerNameSeen = true;
                if (runner.IsCurrentPerformanceConfirmed && runner.CurrentPerformanceActionId != "")
                    observedPerformance.Add(runner.CurrentPerformanceActionId);
            }
            string shot = ScreenshotLabel(node);
            if (shot != "" && !shots.Contains(shot)) { Capture(shot, node.NodeId.Value); return; }
            if (view.IsChoicePopupOpen) Select(node);
            else
            {
                Check(view.TryAdvancePresentation(), "The real UI Next/open-choice action was rejected: " + node.NodeId.Value);
                receipt.readingAdvances++;
            }
            fullFrameKey = "";
            Mark();
        }

        string ScreenshotLabel(CoreNode node)
        {
            string id = node.NodeId.Value;
            string suffix = ScreenSuffix(node);
            if (!view.IsChoicePopupOpen && id == Prefix + "OPEN_WATER") return "03a-opening" + suffix;
            if (!view.IsChoicePopupOpen && id == Prefix + "OPEN_DEBORAH") return "03-friend-portrait" + suffix;
            if (!view.IsChoicePopupOpen && id == Prefix + "OPEN_FRIEND_JOKE") return "03b-friend-exchange" + suffix;
            if (view.IsChoicePopupOpen && node.NodeType.Value == CoreNodeTypeIds.ResponsibilityChoice) return "04-responsibility-choice";
            if (view.IsChoicePopupOpen && id == Prefix + "A_J_ACTION") return "05-craft16-choice";
            if (!view.IsChoicePopupOpen && id == Prefix + "A_FIRST_RESULT_AND_DISCOVERY") return "06-first-action-and-existing-obstruction" + suffix;
            if (view.IsChoicePopupOpen && id == Prefix + "A_FIRST_RESULT_AND_DISCOVERY") return "07-craft28-choice";
            if (!view.IsChoicePopupOpen && id == Prefix + "A_RESULT_DEEP") return "08-deep-result" + suffix;
            if (!view.IsChoicePopupOpen && id == Prefix + "NAME_INTRODUCTION") return "09-name-introduction" + suffix;
            return "";
        }

        static bool Spoken(DialoguePresentationLine line) => line.DisplayRole == "NPC_DIALOGUE" || line.DisplayRole == "PLAYER_DIALOGUE" ||
            line.DisplayRole == "SPOKEN_DIALOGUE" || string.IsNullOrEmpty(line.DisplayRole) && !string.IsNullOrEmpty(line.SpeakerId.Value);
        DialoguePresentationVariant SourceVariant(CoreNode node)
        {
            Check(DialoguePresentationResolver.TryResolve(definition, runner.RunState, node, out _, out var variant) && variant?.Lines != null,
                "The source variant is unavailable for the actual player screen.");
            return variant;
        }
        string ScreenSuffix(CoreNode node)
        {
            var line = SourceVariant(node).Lines[view.CurrentLineIndex];
            string identity = Spoken(line) ? line.SpeakerId.Value : "NONE";
            if (string.IsNullOrEmpty(identity)) identity = "UNILLUSTRATED";
            return "-line" + view.CurrentLineIndex + "-" + (Spoken(line) ? "dialogue-" : "narration-") + identity;
        }
        void CheckPresentationIsolation(CoreNode node)
        {
            var source = SourceVariant(node);
            int first = view.CurrentLineIndex, last = view.CurrentGroupEndIndex;
            Check(first >= 0 && last >= first && last < source.Lines.Count, "The actual player source segment is invalid.");
            bool spoken = Spoken(source.Lines[first]);
            int narration = 0, dialogue = 0;
            var text = new List<string>();
            for (int i = first; i <= last; i++)
            {
                if (Spoken(source.Lines[i])) dialogue++; else narration++;
                text.Add(DialogueTextTokenResolver.Resolve(source.Lines[i].Text, runner.RunState));
            }
            string speaker = spoken ? DialogueTextTokenResolver.Resolve(source.Lines[first].SpeakerLabel, runner.RunState) : "";
            Check(view.CurrentText == string.Join("\n", text), "The player screen retained another source fragment's text.");
            Check(spoken ? dialogue == 1 && narration == 0 && first == last : narration > 0 && dialogue == 0,
                "The player screen mixes narration with speech or contains multiple spoken lines.");
            Check(view.PresentedNarrationLineCount == narration && view.PresentedDialogueLineCount == dialogue &&
                view.PresentedDialogueSpeaker == speaker, "Actual Repaint text/speaker differs from the isolated source segment.");
            Check(spoken ? view.PresentedDialoguePanelRect.width > 0 && view.PresentedNarrationPanelRect.width <= 0 :
                view.PresentedNarrationPanelRect.width > 0 && view.PresentedDialoguePanelRect.width <= 0,
                "The real player draws both dialogue and narration panels or lacks the required panel.");
            Check(view.CurrentSpeaker == speaker, "The real player retained a different speaker label.");
            if (!spoken || view.IsChoicePopupOpen)
                Check(!view.IsPortraitVisible && view.CurrentNpcSpeakerId == "" && view.PresentedPortraitRect.width <= 0,
                    "Narration or a choice popup retained a character portrait.");
            bool final = last + 1 == source.Lines.Count;
            if (!final)
            {
                Check(!runner.IsCurrentPerformanceConfirmed, "An intermediate display segment confirmed the whole node.");
                if (node.NodeId.Value == Prefix + "A_RESULT_DEEP")
                    Check(runner.RunState.ActiveCoreEventState.StatDepthReached.Value == "BASIC" &&
                        !runner.RunState.MemoryState.ContainsGlobalTag(C01SequentialContent.ActionPrefix + "ALIGN_EXISTING_GATE_PIN_GUIDE") &&
                        !runner.RunState.MemoryState.ContainsGlobalTag(C01SequentialContent.ActionPrefix + "TEST_ONE_GATE_OPEN_CLOSE"),
                        "The first DEEP narration screen prematurely recorded the following action/result.");
                receipt.intermediatePerformanceGuards++;
            }
            string key = node.NodeId.Value + ":" + first + ":" + view.IsChoicePopupOpen;
            if (!isolationScreens.Add(key)) return;
            receipt.isolationChecks++;
            if (view.IsChoicePopupOpen) receipt.popupIsolationScreens++;
            else
            {
                if (spoken) receipt.singleDialogueScreens++; else receipt.narrationOnlyScreens++;
                if (narration > 1) receipt.groupedNarrationScreens++;
                if (previousScreenNode == node.NodeId.Value && previousScreenEnd + 1 == first)
                {
                    if (!previousScreenDialogue && spoken) receipt.narrationToDialogueTransitions++;
                    if (previousScreenDialogue && spoken && previousScreenSpeaker != speaker) receipt.consecutiveSpeakerTransitions++;
                }
                previousScreenNode = node.NodeId.Value; previousScreenEnd = last;
                previousScreenSpeaker = speaker; previousScreenDialogue = spoken;
            }
            receipt.presentationScreens.Add(new PresentationScreen { node = node.NodeId.Value, speaker = speaker,
                speakerId = source.Lines[first].SpeakerId.Value, displayRole = source.Lines[first].DisplayRole,
                firstLine = first, lastLine = last, narrationLines = narration, dialogueLines = dialogue,
                drawCount = view.DrawCount, popup = view.IsChoicePopupOpen, finalSegment = final,
                performanceConfirmed = runner.IsCurrentPerformanceConfirmed });
        }

        void Select(CoreNode node)
        {
            var input = new Input { node = node.NodeId.Value, drawCount = view.DrawCount };
            if (node.NodeType.Value == CoreNodeTypeIds.ResponsibilityChoice)
            { input.kind = "RESPONSIBILITY"; input.value = "A"; input.accepted = view.TrySelectResponsibility("A"); }
            else if (node.NodeType.Value == CoreNodeTypeIds.StyleChoice)
            { input.kind = "METHOD"; input.value = "J"; input.accepted = view.TrySelectStyle(true); }
            else
            {
                Check(CoreNodeTypeIds.RequiresStatResolution(node.NodeType.Value) && node.ConditionRoutes.Count == 1, "Unexpected fixture choice node.");
                var gate = definition.FindStatGate(node.ConditionRoutes[0].Value);
                Check(gate != null && gate.DisplayWhenLocked && gate.StatId.Value == "STAT_CRAFT" &&
                    runner.RunState.PlayerState.TryGetStatValue(gate.StatId.Value, out int value) && value >= gate.RequiredValue,
                    "Expected craft16/28 ability option is not available.");
                string depth = runner.RunState.ActiveCoreEventState.StatDepthReached.Value;
                input.kind = "ABILITY"; input.value = gate.Stage.Value + "_USE";
                input.accepted = view.TryResolveStatGate(true);
                Check(runner.RunState.ActiveCoreEventState.StatDepthReached.Value == depth, "Selecting USE prematurely granted actual mastery.");
                receipt.abilityMenus++;
            }
            receipt.inputs.Add(input);
            Check(input.accepted, "The public UI choice failed: " + input.kind + "/" + input.value);
            receipt.choiceInputs++;
        }

        void VerifyCompleted()
        {
            var state = runner.RunState;
            var record = state.MemoryState.FindEventMemoryRecord(C01SequentialContent.EventId);
            Check(state.EventStates.IsCompleted(C01SequentialContent.EventId) && record != null, "The real C01 completion transaction is missing.");
            receipt.result = record.ResultStateId.Value; receipt.depth = record.StatDepthReached.Value;
            receipt.axis = record.StyleAxis.Value; receipt.side = record.StyleSide.Value;
            Check(receipt.result == "RES_C01_V3_A_DEEP" && receipt.depth == "DEEP" && receipt.axis == "AXIS_JP" && receipt.side == "STYLE_J",
                "Actual route result/mastery/method differs from A/J/DEEP.");
            Check(receipt.choiceInputs == 4 && receipt.abilityMenus == 2, "The representative route did not execute responsibility1/method1/ability2 choices.");
            Check(state.JobEvidenceState.PrimarySelections.Count(item => item.EventId.Value == C01SequentialContent.EventId) == 1 &&
                state.StyleState.Observations.Count(item => item.EventId.Value == C01SequentialContent.EventId) == 1,
                "C01 did not record exactly responsibility1/method1 evidence.");
            receipt.confirmedActions = state.MemoryState.GlobalTags.Select(tag => tag.Value)
                .Where(tag => tag.StartsWith(C01SequentialContent.ActionPrefix, StringComparison.Ordinal))
                .Select(tag => tag.Substring(C01SequentialContent.ActionPrefix.Length))
                .Where(action => !action.StartsWith("METHOD_", StringComparison.Ordinal)).OrderBy(action => action).ToArray();
            string[] expected = { "ALIGN_EXISTING_GATE_PIN_GUIDE", "REMOVE_HEAVY_BRANCH_WITH_LEVER_SUPPORT", "TEST_ONE_GATE_OPEN_CLOSE" };
            Check(receipt.confirmedActions.SequenceEqual(expected), "Actual ability-action receipts differ from the two completed performances.");
            receipt.performanceActionsObservedAfterRepaint = observedPerformance.OrderBy(action => action).ToArray();
            Check(observedPerformance.Contains("REMOVE_HEAVY_BRANCH_WITH_LEVER_SUPPORT") && observedPerformance.Contains("ALIGN_AND_TEST_EXISTING_SLUICE"),
                "Ability receipts were not observed after the actual source groups rendered.");
            Check(receipt.askedNameSeen && receipt.nameIntroductionSeen && receipt.resolvedPlayerNameSeen &&
                visited.Contains(Prefix + "NAME_ASK") && visited.Contains(Prefix + "NAME_INTRODUCTION") && !visited.Contains(Prefix + "NAME_KNOWN"),
                "The unknown-name source branch was not shown and resolved.");
            receipt.originalPlayerPreserved = JsonUtility.ToJson(state.PlayerState) == playerBefore && JsonUtility.ToJson(state.MemoryCards) == cardsBefore;
            receipt.numericRelationshipsPreserved = RelationshipResources(state) == relationshipsBefore;
            Check(receipt.originalPlayerPreserved && receipt.numericRelationshipsPreserved, "C01 changed fixture resources/cards/Trust/familiarity.");
            Check(shots.Contains("02-title") && HasSourceShot("OPEN_DEBORAH", 0, true, "FRIEND_DEBORAH") && shots.Contains("04-responsibility-choice") &&
                shots.Contains("05-craft16-choice") && HasSourceShot("A_FIRST_RESULT_AND_DISCOVERY", 0, false, "") &&
                shots.Contains("07-craft28-choice") && HasSourceShot("A_RESULT_DEEP", 0, false, "") &&
                HasSourceShot("A_RESULT_DEEP", 1, true, "NPC_COACHMAN") &&
                HasSourceShot("NAME_INTRODUCTION", 0, true, "PLAYER") && HasSourceShot("NAME_INTRODUCTION", 1, true, "NPC_COACHMAN") &&
                HasSourceShot("OPEN_WATER", 0, false, "") && HasSourceShot("OPEN_WATER", 1, true, "FRIEND_TIMOTHY") &&
                HasSourceShot("OPEN_FRIEND_JOKE", 0, true, "FRIEND_URIYA") && HasSourceShot("OPEN_FRIEND_JOKE", 1, true, "FRIEND_TIMOTHY"),
                "Required actual player screenshots are incomplete.");
            Check(receipt.partialTextAdvanceRejected && receipt.revealDidNotConfirmPerformance && receipt.npcPortraitFrames > 0 && receipt.hiddenPortraitFrames > 0,
                "The real UI reading/portrait guards were not exercised.");
            Check(receipt.activeCameras == 1 && receipt.activeAudioListeners == 1 && receipt.firstFrameCount >= receipt.fixtureStartedFrameCount && receipt.drawCount > 0,
                "The independent fixture camera/listener or real Repaint diagnostics are incomplete.");
            Check(receipt.narrationOnlyScreens > 0 && receipt.singleDialogueScreens > 0 && receipt.groupedNarrationScreens > 0 &&
                receipt.popupIsolationScreens > 0 && receipt.narrationToDialogueTransitions > 0 && receipt.consecutiveSpeakerTransitions > 0 &&
                receipt.intermediatePerformanceGuards > 0,
                "Representative player narration/single-speaker/transition/final-segment coverage is incomplete.");
        }

        bool HasSourceShot(string suffix, int firstLine, bool spoken, string speakerId) => receipt.screenshots.Any(shot =>
            shot.node == Prefix + suffix && shot.firstLine == firstLine && !shot.popup &&
            (spoken ? shot.dialogueLines == 1 && shot.narrationLines == 0 && shot.speakerId == speakerId :
                shot.narrationLines > 0 && shot.dialogueLines == 0 && shot.speaker == ""));

        void Capture(string label, string node)
        {
            pendingLabel = label; pendingNode = node;
            pendingPath = Path.Combine(folder, label + ".png");
            ScreenCapture.CaptureScreenshot(pendingPath);
            Mark();
        }
        bool FinishShot()
        {
            if (!File.Exists(pendingPath)) return false;
            byte[] bytes;
            try { bytes = File.ReadAllBytes(pendingPath); } catch (IOException) { return false; }
            if (bytes.Length < 32) return false;
            if (bytes[bytes.Length - 8] != 73 || bytes[bytes.Length - 7] != 69 || bytes[bytes.Length - 6] != 78 || bytes[bytes.Length - 5] != 68) return false;
            Check(bytes[0] == 137 && bytes[1] == 80 && bytes[2] == 78 && bytes[3] == 71, "ScreenCapture did not produce a PNG.");
            int width = (bytes[16] << 24) | (bytes[17] << 16) | (bytes[18] << 8) | bytes[19];
            int height = (bytes[20] << 24) | (bytes[21] << 16) | (bytes[22] << 8) | bytes[23];
            Check(width == 1280 && height == 720, "The actual screenshot is not 1280x720.");
            var shot = new Shot { label = pendingLabel, path = pendingPath, node = pendingNode,
                width = width, height = height, bytes = bytes.Length, sha256 = Hash(bytes), drawCount = view != null ? view.DrawCount : 0 };
            if (view != null && pendingNode != "")
            {
                var line = SourceVariant(definition.FindNode(pendingNode)).Lines[view.CurrentLineIndex];
                shot.firstLine = view.CurrentLineIndex; shot.lastLine = view.CurrentGroupEndIndex;
                shot.narrationLines = view.PresentedNarrationLineCount; shot.dialogueLines = view.PresentedDialogueLineCount;
                shot.speaker = view.PresentedDialogueSpeaker; shot.speakerId = line.SpeakerId.Value;
                shot.displayRole = line.DisplayRole; shot.popup = view.IsChoicePopupOpen;
            }
            receipt.screenshots.Add(shot);
            shots.Add(pendingLabel);
            if (pendingLabel == "01-boot") receipt.bootScreenshotCaptured = true;
            pendingPath = pendingLabel = pendingNode = "";
            Write(); return true;
        }
        void Mark() { waitDraw = view != null ? view.DrawCount : 0; waitFrame = Time.frameCount; }

        List<SavedFile> SaveSnapshot()
        {
            string root = Path.Combine(Application.persistentDataPath, RunStateFileStore.DebugFolderName);
            if (!Directory.Exists(root)) return new List<SavedFile>();
            RequireNoReparse(root);
            return Directory.GetFiles(root, "*", SearchOption.AllDirectories).OrderBy(file => file, StringComparer.Ordinal)
                .Select(file => { RequireNoReparse(file); return new SavedFile { path = file, sha256 = Hash(File.ReadAllBytes(file)) }; }).ToList();
        }
        static string SnapshotHash(List<SavedFile> files) => Hash(Encoding.UTF8.GetBytes(string.Join("\n", files.Select(file => file.path + "|" + file.sha256))));
        static string ProfileJson(FlowSession session)
        {
            if (session == null) return "MISSING";
            return JsonUtility.ToJson(new Profile { playerName = session.playerName, month = session.month, day = session.day,
                profileConfirmed = session.profileConfirmed, startFresh = session.startFresh, feedback = session.feedback,
                seamlessSceneEntryPending = session.seamlessSceneEntryPending, entranceBackground = session.entranceBackground,
                entranceMusic = session.entranceMusic, entranceMusicVolume = session.entranceMusicVolume, entranceShade = session.entranceShade,
                masterVolume = session.masterVolume, effectsVolume = session.effectsVolume,
                completedPrologueMemoryJson = session.completedPrologueMemory == null ? "null" : JsonUtility.ToJson(session.completedPrologueMemory) });
        }
        static string RelationshipResources(RunState state)
        {
            var detached = JsonUtility.FromJson<RelationStateStore>(JsonUtility.ToJson(state.RelationStates));
            return string.Join("|", new[] { "NPC_COACHMAN", "NPC_INNKEEPER", "NPC_MARTHA" }.Select(id =>
            { var relation = detached.GetOrCreate(id); return id + ":" + relation.Familiarity + ":" + string.Join(",", relation.TrustEvidenceIds.Select(value => value.Value)); }));
        }
        static string StateJson(RunState state)
        { Require(RunStateJsonSerializer.TrySerialize(state, out string json), "Fixture serialization failed."); return json; }

        void Finish(Exception error)
        {
            if (finishing) return;
            finishing = true;
            try
            {
                receipt.saveFilesAfter = SaveSnapshot();
                receipt.saveAfterSha256 = SnapshotHash(receipt.saveFilesAfter);
                receipt.diskSaveFilesUnchanged = receipt.saveBeforeSha256 == receipt.saveAfterSha256;
                receipt.profileAfterJson = ProfileJson(originalSession);
                receipt.flowSessionProfileUnchanged = originalSession != null && receipt.profileBeforeJson == receipt.profileAfterJson;
                if (error == null)
                {
                    Check(receipt.diskSaveFilesUnchanged, "The debug/player save directory changed during the smoke.");
                    Check(receipt.flowSessionProfileUnchanged, "The naturally-created FlowSession profile changed during the fixture.");
                }
                receipt.status = error == null ? "PASS_REPRESENTATIVE_MEMORY_UI_AFTER_BOOT_TITLE" : "FAIL";
                receipt.failure = error?.ToString() ?? "";
            }
            catch (Exception finishError)
            { receipt.status = "FAIL"; receipt.failure = (error?.ToString() ?? "") + "\nFinal verification: " + finishError; }
            receipt.finishedUtc = DateTime.UtcNow.ToString("o");
            receipt.width = Screen.width; receipt.height = Screen.height;
            receipt.runtimeErrors = receipt.errors.Count; receipt.exitCallbacks = exitCallbacks;
            receipt.visitedNodes = visited.ToArray();
            if (fixtureRoot != null) SampleFixtureDiagnostics();
            try { Write(); }
            catch (Exception writeError) { receipt.status = "FAIL"; Debug.LogError("[UDT3 Sequential Player] Receipt write failed: " + writeError); }
            bool success = receipt.status == "PASS_REPRESENTATIVE_MEMORY_UI_AFTER_BOOT_TITLE";
            if (success) Debug.Log("[UDT3 Sequential Player] PASS | Real Boot/Title + memory-only A/J/DEEP/ASK UI; not full demo navigation | " + folder);
            else Debug.LogError("[UDT3 Sequential Player] FAIL | " + receipt.failure);
            Application.Quit(success ? 0 : 1);
        }
        void Write() => File.WriteAllText(Path.Combine(folder, "c01-sequential-player-smoke.json"), JsonUtility.ToJson(receipt, true), new UTF8Encoding(false));
        void Check(bool condition, string message) { receipt.assertions++; Require(condition, message); }
        static void Require(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); }
        static string Hash(byte[] bytes)
        { using (var sha = SHA256.Create()) return BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-", "").ToLowerInvariant(); }
        static string Normalized(string value) => Path.GetFullPath(value).Replace('\\', '/').TrimEnd('/');
        static bool Within(string value, string root)
        { value = Normalized(value); root = Normalized(root); return value.Equals(root, StringComparison.OrdinalIgnoreCase) || value.StartsWith(root + "/", StringComparison.OrdinalIgnoreCase); }
        static string EvidenceDirectory(string value)
        {
            Require(!string.IsNullOrWhiteSpace(value) && value.IndexOfAny(new[] { '\r', '\n', '\0' }) < 0, "Unsafe evidence path.");
            string slash = value.Replace('\\', '/');
            Require(slash.Length > 3 && "DdNn".Contains(slash[0]) && slash[1] == ':' && slash[2] == '/' && slash.IndexOf(':', 2) < 0 &&
                !slash.Split('/').Any(part => part == "." || part == ".."), "Evidence must be a safe, fully qualified D:/ or N:/ directory.");
            string result = Path.GetFullPath(value);
            Require(Normalized(result).Length > 3, "A dedicated evidence directory is required.");
            foreach (string protectedRoot in new[] { Application.persistentDataPath, Application.dataPath,
                "D:/unity/project/UDT3", "D:/CodexData/temp/UDT3-WF03-C01-20261017/Project" })
                Require(!Within(result, protectedRoot) && !Within(protectedRoot, result), "Evidence must be outside source, player-data and save trees.");
            RequireNoReparse(result);
            Require(!File.Exists(result) && (!Directory.Exists(result) || Directory.GetFileSystemEntries(result).Length == 0),
                "Evidence must be a new or empty directory; preserve earlier runs and keep the player log outside it.");
            return result;
        }
        static void RequireNoReparse(string value)
        {
            if (File.Exists(value)) Require((File.GetAttributes(value) & FileAttributes.ReparsePoint) == 0, "Reparse-point files are not allowed.");
            for (var directory = new DirectoryInfo(File.Exists(value) ? Path.GetDirectoryName(value) : Path.GetFullPath(value)); directory != null; directory = directory.Parent)
                if (directory.Exists) Require((directory.Attributes & FileAttributes.ReparsePoint) == 0, "Reparse-point paths are not allowed: " + directory.FullName);
        }
    }
}
