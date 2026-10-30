#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;
using UDT3.UI;

namespace UDT3.EditorTools
{
    /// <summary>Actual disposable GameView/OnGUI traversal. No owner scene or save is opened.</summary>
    [InitializeOnLoad]
    public static class C01SequentialDemoPlayAudit
    {
        const string Key = "UDT3.C01Sequential.PlayAudit.";
        const BindingFlags Instance = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        static bool Active => SessionState.GetBool(Key + "active", false);
        static Report report;
        static string folder, displayKey = "", fullFrameKey = "", mode = "start", capture = "";
        static CoreEventDefinition definition;
        static GameTypography typography;
        static CoreEventRunner runner;
        static CorePresentationView view;
        static EditorWindow window;
        static List<C01SequentialDemoAudit.Fixture> fixtures;
        static C01SequentialDemoAudit.Fixture fixture;
        static C01SequentialDemoAudit.RouteReceipt row;
        static readonly HashSet<string> SeenGroups = new HashSet<string>();
        static readonly HashSet<string> LaidOut = new HashSet<string>();
        static int index = -1, profile, waitDraw, waitFrame, clickStep, clickOption, clickCount, callbackCount;
        static Vector2 pointer;
        static string clickBefore, clickNode, playerBefore, cardsBefore, relationBefore;
        static bool clickBlocked, readingSample;
        static double clickDeadline, clickAt, resizeDeadline, completeAt;
        static float speed;
        static bool ownerCases, ownerOnly;
        static DialogueSequenceManuscript[] cacheBeforeOverride;
        static DialogueSequenceManuscript temporaryOverride;
        static DialogueSequenceManuscript temporaryDefaultEquivalent;
        static readonly HashSet<string> OwnerReadChecks = new HashSet<string>();
        static readonly HashSet<string> OwnerAdvanceChecks = new HashSet<string>();
        static readonly HashSet<string> IsolationChecks = new HashSet<string>();
        static string previousIsolationNode = "", previousIsolationSpeaker = "";
        static bool previousIsolationDialogue;
        static int previousIsolationEnd = -1;
        static UnityEngine.Object routeBackground;

        [Serializable] sealed class Report
        {
            public string status = "RUNNING", failure = "", startedUtc, finishedUtc;
            public string scope = "Eight representative v3 C01 routes through actual CorePresentationView Update/OnGUI, two fixed GameViews, queued GameView IMGUI choice events. Public text-reveal guards; no hardware input, normal-growth, owner-save or full end-to-end combat rendering claim.";
            public int assertions, routes, displayedGroups, layouts, lockedPublicRejects, lockedPointerRejects, queuedChoices, nameGroups, exitCallbacks, sourcePerformanceFrames;
            public int activeAudioListeners, ownerOverrideCases, ownerReadingGuards, ownerIntermediateAdvances, omittedTailCases, defaultEquivalentScreens;
            public int actualActorPortraits, npcPortraitChecks, hiddenPortraitChecks, unnamedSpeakerPortraitChecks;
            public string presentationPolicy = "Narration-only screens retain the background and show no character portrait/dialogue panel. Each dialogue screen contains exactly one source line from one speaker. Consecutive narration may share a screen. Source node performance is confirmed only after its final visible source segment.";
            public int isolationChecks, narrationOnlyChecks, singleDialogueChecks, groupedNarrationChecks, popupIsolationChecks;
            public int narrationToDialogueTransitions, dialogueToNarrationTransitions, consecutiveSpeakerTransitions, intermediatePerformanceGuards, backgroundChecks;
            public bool ownerOverrideOnly;
            public bool partialTextAdvanceRejected, holdCompletionDidNotAdvance;
            public float auditSpeedMultiplier;
            public int[] widths = { 1280, 1920 }, heights = { 720, 1080 };
            public List<C01SequentialDemoAudit.RouteReceipt> routeResults = new List<C01SequentialDemoAudit.RouteReceipt>();
            public List<Shot> screenshots = new List<Shot>();
            public List<InputReceipt> inputs = new List<InputReceipt>();
            public List<ActorBinding> actorPortraitSources = new List<ActorBinding>();
            public List<IsolationReceipt> isolationScreens = new List<IsolationReceipt>();
        }
        [Serializable] sealed class Shot
        { public string file, route, node, speaker; public int width, height, drawCount, firstLine, lastLine; }
        [Serializable] sealed class IsolationReceipt
        { public string route, node, speaker, displayRole; public int firstLine, lastLine, narrationLines, dialogueLines; public bool popup, finalSegment, performanceConfirmed; }
        [Serializable] sealed class InputReceipt
        { public string route, node, type; public int option; public bool blocked; public float x, y; public Rect popup; }
        [Serializable] sealed class ActorBinding { public string npcId, spritePath; public bool sceneActor; }
        [Serializable] sealed class ActorBindings { public List<ActorBinding> values = new List<ActorBinding>(); }

        static C01SequentialDemoPlayAudit() { if (Active) Attach(); }
        public static void Execute()
        {
            C01SequentialDemoAudit.RequireIsolated();
            C01SequentialDemoAudit.Require(SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null, "Graphical audit requires a real graphics device.");
            C01SequentialDemoAudit.Require(!EditorApplication.isPlayingOrWillChangePlaymode && !Active, "Isolated Editor must be idle.");
            folder = C01SequentialDemoAudit.EvidenceDirectory();
            SessionState.SetString(Key + "folder", folder);
            SessionState.SetString(Key + "error", "");
            SessionState.SetFloat(Key + "deadline", (float)EditorApplication.timeSinceStartup + 1800);
            SessionState.SetBool(Key + "active", true);
            SessionState.SetString(Key + "startScene", AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene));
            try
            {
                SessionState.SetString(Key + "actors", JsonUtility.ToJson(ReadActorBindings()));
                EditorSceneManager.playModeStartScene = null;
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                Attach(); EditorApplication.EnterPlaymode();
            }
            catch (Exception error) { Fail(error); }
        }
        static void Attach()
        { EditorApplication.update -= Tick; EditorApplication.update += Tick; Application.logMessageReceived -= Log; Application.logMessageReceived += Log; }
        static void Log(string text, string stack, LogType type)
        { if (Active && (type == LogType.Error || type == LogType.Exception || type == LogType.Assert)) SessionState.SetString(Key + "error", text); }
        static void Tick()
        {
            if (!Active) return;
            try
            {
                folder = folder ?? SessionState.GetString(Key + "folder", "");
                Check(EditorApplication.timeSinceStartup < SessionState.GetFloat(Key + "deadline", 0), "Graphical audit deadline exceeded.");
                Check(SessionState.GetString(Key + "error", "") == "", "Unity error: " + SessionState.GetString(Key + "error", ""));
                if (!EditorApplication.isPlaying) return;
                if (report == null) Initialize();
                window?.Repaint(); EditorApplication.QueuePlayerLoopUpdate();
                if (mode == "start") { StartRoute(); return; }
                if (mode == "click") { ClickTick(); return; }
                if (!Fresh()) return;
                if (capture != "" && !FinishCapture()) return;
                Drive();
            }
            catch (Exception error) { Fail(error); }
        }
        static void Initialize()
        {
            report = new Report { startedUtc = DateTime.UtcNow.ToString("o") };
            string value = C01SequentialDemoAudit.Argument("-c01SequentialAuditSpeed", "1");
            Check(float.TryParse(value, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out speed) && speed >= 1 && speed <= 20, "Explicit audit speed must be1..20.");
            report.auditSpeedMultiplier = speed;
            definition = C01SequentialDemoAudit.LoadDefinition();
            typography = AssetDatabase.LoadAssetAtPath<GameTypography>("Assets/_UDT3/UI/GameTypography.asset");
            Check(typography != null, "Project typography asset missing."); typography.Validate();
            var listeners = UnityEngine.Object.FindObjectsByType<AudioListener>(FindObjectsSortMode.None).Where(l => l.enabled && l.gameObject.activeInHierarchy).ToArray();
            if (listeners.Length == 0) new GameObject("C01 sequential audit audio listener").AddComponent<AudioListener>();
            report.activeAudioListeners = UnityEngine.Object.FindObjectsByType<AudioListener>(FindObjectsSortMode.None).Count(l => l.enabled && l.gameObject.activeInHierarchy);
            Check(report.activeAudioListeners == 1, "Audit fixture must contain exactly one active AudioListener.");
            foreach (var binding in JsonUtility.FromJson<ActorBindings>(SessionState.GetString(Key + "actors", "")).values)
            {
                report.actorPortraitSources.Add(binding);
                if (!binding.sceneActor) continue; // Preserve and test the product's real friend-catalog fallback.
                Check(FlowNpcActor.Find(binding.npcId) == null, "Duplicate actor in the disposable portrait fixture: " + binding.npcId);
                var actor = new GameObject("C01 audit actor " + binding.npcId).AddComponent<FlowNpcActor>();
                actor.npcId = binding.npcId; actor.portrait = AssetDatabase.LoadAssetAtPath<Sprite>(binding.spritePath);
                Check(actor.portrait != null, "Real actor portrait failed to load: " + binding.npcId);
                report.actualActorPortraits++;
            }
            var all = C01SequentialDemoAudit.Fixtures();
            string[] wanted = { "A10_J_BASE_KNOWN", "A16_P_BASIC_ASK", "A28_J_DEEP_ASK", "A28_P_BASIC_KNOWN", "B10_P_BASE_ASK", "B16_J_BASIC_KNOWN", "C10_J_BASE_ASK", "D10_P_BASE_KNOWN" };
            fixtures = wanted.Select(id => all.Single(f => f.id == id)).ToList();
            ownerOnly = Environment.GetCommandLineArgs().Contains("-c01SequentialOwnerOverrideOnly");
            ownerCases = ownerOnly || Environment.GetCommandLineArgs().Contains("-c01SequentialOwnerOverrideCases");
            report.ownerOverrideOnly = ownerOnly;
            if (ownerOnly) fixtures.Clear();
            if (ownerOnly) report.scope = "Two optional owner-override fixtures through actual common dialogue playback/CorePresentationView; prior eight-route GUI evidence is separate. In-memory presentation assets only; no owner scene/save or hardware input claim.";
            if (ownerCases)
            {
                foreach (string suffix in new[] { "_OWNER_FIRST_CUSTOM", "_OWNER_LAST_OMITTED" })
                {
                    var extra = JsonUtility.FromJson<C01SequentialDemoAudit.Fixture>(JsonUtility.ToJson(all.Single(f => f.id == "A28_J_DEEP_ASK")));
                    extra.id += suffix; fixtures.Add(extra);
                }
                report.scope += " Optional owner cases inject only in-memory presentation assets: multi-page/continuation first fragment, explicitly omitted last fragment, and an unchanged one-page default-equivalent narration binding. Source Assets/cache are restored; owner defaults are not rewritten.";
            }
            Resize(0); Write();
        }
        static void StartRoute()
        {
            if (Screen.width != 1280 || Screen.height != 720)
            { if (profile != 0) Resize(0); Check(EditorApplication.timeSinceStartup < resizeDeadline, "Initial fixed GameView resize failed."); return; }
            if (++index == fixtures.Count) { Finish(); return; }
            fixture = fixtures[index]; row = new C01SequentialDemoAudit.RouteReceipt { id = fixture.id, knownAtEntry = fixture.known };
            RestoreOwnerOverride();
            if (IsOwnerFixture) InstallOwnerOverride();
            runner = C01SequentialDemoAudit.NewRunner(definition, C01SequentialDemoAudit.NewState(definition, fixture), false);
            playerBefore = JsonUtility.ToJson(runner.RunState.PlayerState); cardsBefore = JsonUtility.ToJson(runner.RunState.MemoryCards);
            relationBefore = C01SequentialDemoAudit.RelationshipResources(runner.RunState);
            view = runner.gameObject.AddComponent<CorePresentationView>();
            callbackCount = 0; view.BindRunner(runner, typography, () => callbackCount++);
            routeBackground = (UnityEngine.Object)typeof(CorePresentationView).GetField("backgroundSprite", Instance).GetValue(view) ??
                (UnityEngine.Object)typeof(CorePresentationView).GetField("presentationBackground", Instance).GetValue(view);
            Check(routeBackground != null, "The actual C01 fixture has no persistent background asset.");
            if (index != 0 || readingSample) SetSpeed();
            runner.gameObject.SetActive(true);
            SeenGroups.Clear(); LaidOut.Clear(); displayKey = fullFrameKey = ""; completeAt = 0;
            previousIsolationNode = previousIsolationSpeaker = ""; previousIsolationEnd = -1;
            mode = "drive"; Mark();
        }
        static void Drive()
        {
            var node = C01SequentialDemoAudit.Current(runner);
            Check(node != null, "Current visible node is missing.");
            if (node.NodeType.Value == CoreNodeTypeIds.Complete)
            {
                if (completeAt == 0) completeAt = EditorApplication.timeSinceStartup;
                Check(EditorApplication.timeSinceStartup - completeAt < 15, "Final black frame/completion callback did not finish.");
                if (callbackCount == 0) return;
                Check(callbackCount == 1, "UI completion callback repeated.");
                C01SequentialDemoAudit.AssertCompleted(runner, fixture, row);
                Check(JsonUtility.ToJson(runner.RunState.PlayerState) == playerBefore && JsonUtility.ToJson(runner.RunState.MemoryCards) == cardsBefore &&
                    C01SequentialDemoAudit.RelationshipResources(runner.RunState) == relationBefore, "Visible C01 changed resources/cards/Trust/familiarity.");
                row.originalPlayerPreserved = true;
                report.routeResults.Add(row); report.routes++; report.exitCallbacks += callbackCount; Write();
                if (IsOwnerFixture)
                {
                    Check(OwnerAdvanceChecks.Contains(fixture.id), "Owner override never advanced past its first source fragment.");
                    if (fixture.id.EndsWith("_OWNER_LAST_OMITTED", StringComparison.Ordinal)) report.omittedTailCases++;
                    report.ownerOverrideCases++;
                }
                runner.gameObject.SetActive(false); UnityEngine.Object.Destroy(runner.gameObject); runner = null; view = null;
                RestoreOwnerOverride();
                mode = "start"; Resize(0); return;
            }
            if (!view.IsSceneInteractionReady || view.IsEntryTransitionActive) return;
            if (IsOwnerFixture)
            {
                var playback = view.GetComponent<CommonDialoguePlayback>();
                if (playback != null && playback.Active) { DriveAuthored(playback); return; }
                if (node.NodeId.Value == C01SequentialContent.NodePrefix + "A_RESULT_DEEP" && view.CurrentLineIndex > 0 && OwnerAdvanceChecks.Add(fixture.id))
                    report.ownerIntermediateAdvances++;
            }
            if (!readingSample && index == 0 && view.CurrentText.Length >= 15)
            {
                string before = C01SequentialDemoAudit.Json(runner.RunState);
                Check(!view.IsTextComplete && !view.TryAdvancePresentation() && C01SequentialDemoAudit.Json(runner.RunState) == before, "Partial opening could be skipped.");
                view.StepTextReveal(.1f, false); view.StepTextReveal(.3f, true); view.StepTextReveal(100, true);
                Check(view.IsTextComplete && C01SequentialDemoAudit.Json(runner.RunState) == before, "Finishing held text advanced or confirmed before its complete visible frame.");
                readingSample = true; report.partialTextAdvanceRejected = true; report.holdCompletionDidNotAdvance = true; SetSpeed(); Mark(); return;
            }
            string key = node.NodeId.Value + ":" + view.CurrentLineIndex + ":" + view.IsChoicePopupOpen;
            if (displayKey != key) { displayKey = key; fullFrameKey = ""; profile = 0; Resize(0); return; }
            if (!view.IsTextComplete)
            { if (speed > 1) { view.StepTextReveal(100, false); Mark(); } return; }
            if (view.IsChoicePopupOpen && !view.IsChoicePopupReady) return;
            // Complete source text must have a real Repaint before any confirmation or choice.
            if (fullFrameKey != key) { fullFrameKey = key; Mark(); return; }
            string layoutKey = key + ":" + profile;
            if (!LaidOut.Contains(layoutKey))
            {
                Layout(); LaidOut.Add(layoutKey);
                if (profile == 0 && ShouldCapture(node) && !CapturedCurrentGroup())
                { BeginCapture(); return; }
                if (profile == 0) { Resize(1); return; }
            }
            if (profile == 0) { Resize(1); return; }
            C01SequentialDemoAudit.CollectNameText(runner, row);
            if (view.CurrentText.Contains("[PLAYER_NAME]")) throw new InvalidOperationException("Actual displayed text contains an unresolved name token.");
            if (view.CurrentText.Contains("순차검수")) report.nameGroups++;
            if (view.CurrentText != "" && SeenGroups.Add(node.NodeId.Value + ":" + view.CurrentLineIndex)) report.displayedGroups++;
            if (view.IsChoicePopupOpen)
            {
                if (node.NodeType.Value == CoreNodeTypeIds.ResponsibilityChoice) BeginClick("role", fixture.role[0] - 'A', 4, false);
                else if (node.NodeType.Value == CoreNodeTypeIds.StyleChoice) BeginClick("method", fixture.side == "J" ? 0 : 1, 2, false);
                else
                {
                    var gate = C01SequentialDemoAudit.CurrentGate(runner); Check(gate != null && gate.DisplayWhenLocked, "Ability option hidden.");
                    Check(runner.RunState.PlayerState.TryGetStatValue(gate.StatId.Value, out int stat), "Actual player stat missing.");
                    if (stat < gate.RequiredValue)
                    {
                        string before = C01SequentialDemoAudit.Json(runner.RunState);
                        Check(!view.TryResolveStatGate(true) && C01SequentialDemoAudit.Json(runner.RunState) == before, "Visible locked option accepted through its public UI API.");
                        report.lockedPublicRejects++; BeginClick("locked", 0, 2, true);
                    }
                    else BeginClick("ability", (gate.Stage.Value == "DEEP" ? fixture.deep : fixture.basic) ? 0 : 1, 2, false);
                }
                return;
            }
            if (ShouldCapture(node) && !CapturedCurrentGroup())
            { BeginCapture(); return; }
            string action = C01SequentialDemoAudit.PerformanceAction(runner);
            if (IsOwnerFixture && node.NodeId.Value == C01SequentialContent.NodePrefix + "A_RESULT_DEEP" && view.CurrentLineIndex == 0)
            {
                Check(runner.RunState.ActiveCoreEventState.StatDepthReached.Value == "BASIC" &&
                    !runner.RunState.MemoryState.ContainsGlobalTag(C01SequentialContent.ActionPrefix + "TEST_ONE_GATE_OPEN_CLOSE"),
                    "First source fragment confirmed DEEP before the remaining fragment.");
                // The omitted-tail callback can move out of the node before the next audit tick.
                if (fixture.id.EndsWith("_OWNER_LAST_OMITTED", StringComparison.Ordinal) && OwnerAdvanceChecks.Add(fixture.id)) report.ownerIntermediateAdvances++;
            }
            if (action != "" && C01SequentialDemoAudit.PerformanceConfirmed(runner) && !row.confirmedActions.Contains(action))
            { row.confirmedActions.Add(action); row.confirmations++; report.sourcePerformanceFrames++; }
            Check(view.TryAdvancePresentation(), "Full displayed group did not advance/open its actual popup: " + node.NodeId.Value);
            Mark();
        }
        static bool IsOwnerFixture => fixture != null && fixture.id.Contains("_OWNER_");
        static void InstallOwnerOverride()
        {
            var target = definition.FindNode(C01SequentialContent.NodePrefix + "A_RESULT_DEEP");
            var state = C01SequentialDemoAudit.NewState(definition, fixture);
            Check(DialoguePresentationResolver.TryResolve(definition, state, target, out var block, out var variant) && variant.Lines.Count == 2,
                "Owner fixture requires the actual two-fragment DEEP source group.");
            bool omitted = fixture.id.EndsWith("_OWNER_LAST_OMITTED", StringComparison.Ordinal);
            int lineIndex = omitted ? 1 : 0; var line = variant.Lines[lineIndex];
            string key = DialogueSequenceIdentity.ForCore(definition, block, variant, lineIndex);
            DialogueSequenceManuscript.Find(key, line.Text); // Initialize the existing Resources cache and detect duplicate bindings.
            var cache = typeof(DialogueSequenceManuscript).GetField("cached", BindingFlags.Static | BindingFlags.NonPublic);
            Check(cache != null, "Presentation cache API unavailable for isolated in-memory override fixture.");
            cacheBeforeOverride = (DialogueSequenceManuscript[])cache.GetValue(null);
            temporaryOverride = ScriptableObject.CreateInstance<DialogueSequenceManuscript>();
            temporaryOverride.hideFlags = HideFlags.HideAndDontSave; temporaryOverride.targetKey = key; temporaryOverride.sourceText = line.Text;
            temporaryOverride.omitted = omitted; temporaryOverride.letterboxHeight = 0;
            var defaults = Resources.Load<PrologueManuscript>("Prologue/ReturnDayContent");
            temporaryOverride.font = defaults?.font; temporaryOverride.portraits = defaults?.portraits;
            if (!omitted)
            {
                int part = Math.Max(1, line.Text.Length / 3);
                temporaryOverride.pages = new[] {
                    new PrologueScreenView.Page { section = 1, text = line.Text.Substring(0, part), continuations = new[] { line.Text.Substring(part, part) },
                        dialogue = false, speaker = "", npcId = "" },
                    new PrologueScreenView.Page { section = 1, text = line.Text.Substring(part * 2), dialogue = false, speaker = "", npcId = "" }
                };
                Check(temporaryOverride.ValidationError() == null, "Temporary owner fixture is not a valid common-editor manuscript.");
            }
            var opening = definition.FindNode(C01SequentialContent.NodePrefix + "OPEN_WATER");
            Check(DialoguePresentationResolver.TryResolve(definition, state, opening, out var openingBlock, out var openingVariant),
                "Default-equivalent fixture could not resolve the original opening.");
            var openingLine = openingVariant.Lines[0];
            string defaultKey = DialogueSequenceIdentity.ForCore(definition, openingBlock, openingVariant, 0);
            temporaryDefaultEquivalent = ScriptableObject.CreateInstance<DialogueSequenceManuscript>();
            temporaryDefaultEquivalent.hideFlags = HideFlags.HideAndDontSave;
            temporaryDefaultEquivalent.targetKey = defaultKey; temporaryDefaultEquivalent.sourceText = openingLine.Text;
            temporaryDefaultEquivalent.letterboxHeight = 0; temporaryDefaultEquivalent.font = defaults?.font; temporaryDefaultEquivalent.portraits = defaults?.portraits;
            temporaryDefaultEquivalent.pages = new[] { new PrologueScreenView.Page { section = 1, text = openingLine.Text,
                dialogue = Spoken(openingLine), npcId = openingLine.SpeakerId.Value, speaker = Spoken(openingLine) ? openingLine.SpeakerLabel : "" } };
            Check(temporaryDefaultEquivalent.ValidationError() == null, "The unchanged one-page default-equivalent fixture is invalid.");
            cache.SetValue(null, (cacheBeforeOverride ?? Array.Empty<DialogueSequenceManuscript>())
                .Where(a => a.targetKey != key && a.targetKey != defaultKey).Concat(new[] { temporaryOverride, temporaryDefaultEquivalent }).ToArray());
        }
        static void RestoreOwnerOverride()
        {
            if (temporaryOverride == null) return;
            typeof(DialogueSequenceManuscript).GetField("cached", BindingFlags.Static | BindingFlags.NonPublic).SetValue(null, cacheBeforeOverride);
            UnityEngine.Object.DestroyImmediate(temporaryOverride); temporaryOverride = null; cacheBeforeOverride = null;
            if (temporaryDefaultEquivalent != null) UnityEngine.Object.DestroyImmediate(temporaryDefaultEquivalent);
            temporaryDefaultEquivalent = null;
        }
        static void DriveAuthored(CommonDialoguePlayback playback)
        {
            var page = playback.Presentation;
            if (page.IsPageTransitioning || !page.TextComplete) return;
            if (!page.PresentedDialogue) Check(page.PresentedPortrait == null, "Authored narration displayed an NPC portrait.");
            string sourceNode = runner.RunState.CurrentNodeId.Value;
            string step = fixture.id + ":" + sourceNode + ":" + view.CurrentLineIndex + ":" + page.PageIndex + ":" + page.ReadingIndex;
            if (sourceNode == C01SequentialContent.NodePrefix + "A_RESULT_DEEP" && view.CurrentLineIndex == 0)
            {
                Check(runner.RunState.ActiveCoreEventState.StatDepthReached.Value == "BASIC" &&
                    !runner.RunState.MemoryState.ContainsGlobalTag(C01SequentialContent.ActionPrefix + "TEST_ONE_GATE_OPEN_CLOSE"),
                    "An owner page/continuation completed DEEP before its following source fragment.");
                if (OwnerReadChecks.Add(step)) report.ownerReadingGuards++;
            }
            // Wait for this exact completed page/reading to have an actual host Repaint.
            if (fullFrameKey != step) { fullFrameKey = step; Mark(); return; }
            CheckRenderedIsolation(page.PresentedDialogue ? 0 : 1, page.PresentedDialogue ? 1 : 0,
                page.PresentedDialogue ? page.PresentedSpeaker : "");
            if (page.PresentedDialogue && page.PresentedPortrait != null && sourceNode == C01SequentialContent.NodePrefix + "A_RESULT_DEEP" &&
                !CapturedCurrentGroup()) { BeginCapture(); return; }
            if (view.CurrentLineIndex > 0 && sourceNode == C01SequentialContent.NodePrefix + "A_RESULT_DEEP" && OwnerAdvanceChecks.Add(fixture.id))
                report.ownerIntermediateAdvances++;
            page.Advance(); Mark();
        }
        static void Layout()
        {
            Check(view.DrawCount > 0 && view.PresentedNodeId == runner.RunState.CurrentNodeId.Value && view.PresentedLineIndex == view.CurrentLineIndex,
                "OnGUI has not rendered the current source cursor.");
            Check(view.IsPresentedLayoutInsideSafeArea && view.ArePresentedTextsFitting && view.LayoutElementCount > 0,
                "Source text/name/control clipped: " + view.PresentedLayoutFailure);
            Check(view.PresentedScale > 0 && view.PresentedViewport.xMin >= -.1f && view.PresentedViewport.yMin >= -.1f &&
                view.PresentedViewport.xMax <= Screen.width + .1f && view.PresentedViewport.yMax <= Screen.height + .1f, "Landscape viewport exceeds actual GameView.");
            if (view.IsChoicePopupOpen)
            {
                Check(view.AreChoicePopupTextsFitting && view.ChoicePopupRect.width > 0 && view.IsChoicePopupReady, "Choice popup does not fit or is not ready.");
                Check(view.PresentedRetainedPanelRect.width <= 0 || !view.ChoicePopupRect.Overlaps(view.PresentedRetainedPanelRect), "Popup overlaps retained reading panel.");
                var style = typeof(ChoicePopupPresentation).GetField("optionStyle", BindingFlags.Static | BindingFlags.NonPublic)?.GetValue(null) as GUIStyle;
                Check(style != null && style.fontSize == 14, "Shared popup did not retain its14pt choice font.");
            }
            CheckPortraitPresentation();
            CheckPresentationIsolation();
            Check(UnityEngine.Object.FindObjectsByType<AudioListener>(FindObjectsSortMode.None).Count(l => l.enabled && l.gameObject.activeInHierarchy) == 1,
                "The graphical fixture acquired a duplicate or missing AudioListener.");
            report.layouts++;
        }
        static ActorBindings ReadActorBindings()
        {
            var values = new ActorBindings();
            string yaml = File.ReadAllText(Path.Combine(Application.dataPath, "_UDT3/Scenes/GameFlow/04_InGame.unity"));
            foreach (Match match in Regex.Matches(yaml, @"(?m)^  npcId: ([^\r\n]+)\r?\n  portrait: \{fileID: \d+, guid: ([a-f0-9]{32}), type: \d+\}"))
            {
                string path = AssetDatabase.GUIDToAssetPath(match.Groups[2].Value);
                C01SequentialDemoAudit.Require(AssetDatabase.LoadAssetAtPath<Sprite>(path) != null, "Actual scene portrait GUID is unresolved: " + match.Groups[1].Value);
                values.values.Add(new ActorBinding { npcId = match.Groups[1].Value.Trim(), spritePath = path, sceneActor = true });
            }
            var portraits = Resources.Load<NpcMediaCatalog>("Prologue/ReturnDayPortraits");
            foreach (string id in new[] { "FRIEND_URIYA", "FRIEND_DEBORAH", "FRIEND_TIMOTHY" })
            {
                var sprite = portraits?.Find(id)?.portraitSprite;
                C01SequentialDemoAudit.Require(sprite != null, "Existing friend portrait missing: " + id);
                if (!values.values.Any(v => v.npcId == id)) values.values.Add(new ActorBinding { npcId = id, spritePath = AssetDatabase.GetAssetPath(sprite), sceneActor = false });
            }
            C01SequentialDemoAudit.Require(values.values.Any(v => v.npcId == "NPC_COACHMAN") && values.values.Select(v => v.npcId).Distinct().Count() == values.values.Count,
                "Actual Gaio portrait binding is absent or scene actor IDs are duplicated.");
            return values;
        }
        static void CheckPortraitPresentation()
        {
            // The source deliberately has unillustrated townspeople with a spoken label and no NPC id.
            if (view.IsPortraitVisible && string.IsNullOrEmpty(view.CurrentNpcSpeakerId))
            {
                Check(typeof(CorePresentationView).GetProperty("SequentialPortrait", Instance)?.GetValue(view) == null,
                    "An unillustrated speaker retained the previous NPC's portrait asset.");
                report.unnamedSpeakerPortraitChecks++; return;
            }
            if (view.IsPortraitVisible)
            {
                var sprite = typeof(CorePresentationView).GetProperty("SequentialPortrait", Instance)?.GetValue(view) as Sprite ?? FlowNpcActor.Find(view.CurrentNpcSpeakerId)?.portrait;
                Rect rect = view.PresentedPortraitRect;
                Rect virtualViewport = new Rect(0, 0, view.PresentedViewport.width / view.PresentedScale, view.PresentedViewport.height / view.PresentedScale);
                Check(sprite != null && rect.width > 0 && rect.height > 0 && rect.Overlaps(virtualViewport),
                    "Visible NPC turn has no actual source Sprite/visible portrait rectangle: " + view.CurrentNpcSpeakerId);
                Check(!view.IsChoicePopupOpen && view.CurrentNpcSpeakerId != "PLAYER", "Popup/player text displayed an NPC portrait.");
                report.npcPortraitChecks++;
            }
            else
            {
                Check(view.CurrentNpcSpeakerId == "", "Narration/player/popup retained an active NPC portrait ID.");
                Check(view.PresentedPortraitRect.width <= 0 && view.PresentedPortraitRect.height <= 0,
                    "Narration/player/popup retained a drawn character portrait rectangle.");
                report.hiddenPortraitChecks++;
            }
        }
        static bool Spoken(DialoguePresentationLine line) => line.DisplayRole == "NPC_DIALOGUE" || line.DisplayRole == "PLAYER_DIALOGUE" ||
            line.DisplayRole == "SPOKEN_DIALOGUE" || string.IsNullOrEmpty(line.DisplayRole) && !string.IsNullOrEmpty(line.SpeakerId.Value);
        static void CheckPresentationIsolation()
        {
            var node = C01SequentialDemoAudit.Current(runner);
            Check(DialoguePresentationResolver.TryResolve(definition, runner.RunState, node, out _, out var resolved) && resolved?.Lines != null,
                "The actual source variant cannot be resolved for presentation isolation.");
            int first = view.CurrentLineIndex, last = view.CurrentGroupEndIndex;
            Check(first >= 0 && last >= first && last < resolved.Lines.Count, "Displayed source segment is outside the current node.");
            bool spoken = Spoken(resolved.Lines[first]);
            int narration = 0, dialogue = 0;
            var expected = new List<string>();
            for (int i = first; i <= last; i++)
            {
                if (Spoken(resolved.Lines[i])) dialogue++; else narration++;
                expected.Add(DialogueTextTokenResolver.Resolve(resolved.Lines[i].Text, runner.RunState));
            }
            Check(view.CurrentText == string.Join("\n", expected), "Displayed text contains a different source segment or a previous speaker's line.");
            Check(spoken ? dialogue == 1 && narration == 0 && first == last : narration > 0 && dialogue == 0,
                "A screen mixes narration/dialogue or contains more than one spoken source line.");
            string speaker = spoken ? DialogueTextTokenResolver.Resolve(resolved.Lines[first].SpeakerLabel, runner.RunState) : "";
            Check(spoken ? view.CurrentSpeaker == speaker : string.IsNullOrEmpty(view.CurrentSpeaker),
                "The screen retains an unrelated speaker label.");
            CheckRenderedIsolation(narration, dialogue, speaker);
            if (!spoken || view.IsChoicePopupOpen)
                Check(!view.IsPortraitVisible && view.PresentedPortraitRect.width <= 0 && view.CurrentNpcSpeakerId == "",
                    "Narration or a popup retained a character image.");
            var background = (UnityEngine.Object)typeof(CorePresentationView).GetField("backgroundSprite", Instance).GetValue(view) ??
                (UnityEngine.Object)typeof(CorePresentationView).GetField("presentationBackground", Instance).GetValue(view);
            Check(background == routeBackground, "Changing a source segment removed/replaced the shared background.");
            report.backgroundChecks++;
            bool final = last + 1 == resolved.Lines.Count;
            if (!final)
            {
                Check(!C01SequentialDemoAudit.PerformanceConfirmed(runner), "An intermediate display segment confirmed the entire source node.");
                if (node.NodeId.Value.EndsWith("A_RESULT_DEEP", StringComparison.Ordinal))
                    Check(runner.RunState.ActiveCoreEventState.StatDepthReached.Value == "BASIC" &&
                        !runner.RunState.MemoryState.ContainsGlobalTag(C01SequentialContent.ActionPrefix + "ALIGN_EXISTING_GATE_PIN_GUIDE") &&
                        !runner.RunState.MemoryState.ContainsGlobalTag(C01SequentialContent.ActionPrefix + "TEST_ONE_GATE_OPEN_CLOSE"),
                        "DEEP action receipts appeared before the final spoken result segment.");
                if (node.NodeId.Value.EndsWith("B_RESULT_BASIC", StringComparison.Ordinal))
                    Check(!runner.RunState.MemoryState.ContainsGlobalTag(C01SequentialContent.ActionPrefix + "MOVE_LARGE_SUPPORT_STONE_TO_LOCAL_BASE"),
                        "BASIC action receipt appeared before the final spoken result segment.");
                report.intermediatePerformanceGuards++;
            }
            string key = fixture.id + ":" + node.NodeId.Value + ":" + first + ":" + view.IsChoicePopupOpen;
            if (!IsolationChecks.Add(key)) return;
            report.isolationChecks++;
            if (IsOwnerFixture && node.NodeId.Value == C01SequentialContent.NodePrefix + "OPEN_WATER" && first == 0 && !view.IsChoicePopupOpen)
            {
                Check((bool)typeof(CorePresentationView).GetProperty("UsesSequentialGroup", Instance).GetValue(view),
                    "An unchanged default-equivalent editor binding unexpectedly bypassed the source segment renderer.");
                report.defaultEquivalentScreens++;
            }
            if (view.IsChoicePopupOpen) report.popupIsolationChecks++;
            else
            {
                if (spoken) report.singleDialogueChecks++; else report.narrationOnlyChecks++;
                if (narration > 1) report.groupedNarrationChecks++;
                if (previousIsolationNode == node.NodeId.Value && previousIsolationEnd + 1 == first)
                {
                    if (!previousIsolationDialogue && spoken) report.narrationToDialogueTransitions++;
                    if (previousIsolationDialogue && !spoken) report.dialogueToNarrationTransitions++;
                    if (previousIsolationDialogue && spoken && previousIsolationSpeaker != speaker) report.consecutiveSpeakerTransitions++;
                }
                previousIsolationNode = node.NodeId.Value; previousIsolationEnd = last;
                previousIsolationDialogue = spoken; previousIsolationSpeaker = speaker;
            }
            report.isolationScreens.Add(new IsolationReceipt { route = fixture.id, node = node.NodeId.Value, speaker = speaker,
                displayRole = resolved.Lines[first].DisplayRole, firstLine = first, lastLine = last, narrationLines = narration,
                dialogueLines = dialogue, popup = view.IsChoicePopupOpen, finalSegment = final,
                performanceConfirmed = C01SequentialDemoAudit.PerformanceConfirmed(runner) });
        }
        static void CheckRenderedIsolation(int narration, int dialogue, string speaker)
        {
            // These values are written by the real draw path on Repaint, independently of the source-range checks above.
            int drawnNarration = (int)RequiredViewProperty("PresentedNarrationLineCount");
            int drawnDialogue = (int)RequiredViewProperty("PresentedDialogueLineCount");
            var narrationRect = (Rect)RequiredViewProperty("PresentedNarrationPanelRect");
            var dialogueRect = (Rect)RequiredViewProperty("PresentedDialoguePanelRect");
            string drawnSpeaker = (string)RequiredViewProperty("PresentedDialogueSpeaker");
            Check(drawnNarration == narration && drawnDialogue == dialogue,
                "The actual Repaint retained text from outside its narration/dialogue segment.");
            Check(narration > 0 ? narrationRect.width > 0 && dialogueRect.width <= 0 : dialogueRect.width > 0 && narrationRect.width <= 0,
                "The actual screen draws both narration and dialogue panels, or the required panel is absent.");
            Check(drawnSpeaker == (dialogue > 0 ? speaker : ""), "The actual Repaint retained another speaker's name.");
        }
        static object RequiredViewProperty(string name)
        { var property = typeof(CorePresentationView).GetProperty(name, Instance); Check(property != null, "Required Repaint isolation observation is missing: " + name); return property.GetValue(view); }
        static void BeginClick(string type, int option, int count, bool blocked)
        {
            Check(view.IsChoicePopupReady && option >= 0 && option < count, "Popup input cursor is invalid.");
            var popup = view.ChoicePopupRect;
            // All eight current fixtures have one-line35px rows. Fail rather than guessing after an authored reflow.
            Check(Mathf.Abs(popup.height - (24 + count * 35 + (count - 1) * 6)) < 1, "Choice row layout changed; audit needs actual row geometry.");
            Vector2 virtualPoint = new Vector2(popup.center.x, popup.y + 12 + option * 41 + 17.5f);
            pointer = view.PresentedViewport.position + virtualPoint * view.PresentedScale;
            clickOption = option; clickCount = count; clickBlocked = blocked; clickStep = 0; clickAt = EditorApplication.timeSinceStartup;
            clickDeadline = clickAt + 12; clickBefore = C01SequentialDemoAudit.Json(runner.RunState); clickNode = runner.RunState.CurrentNodeId.Value;
            report.inputs.Add(new InputReceipt { route = fixture.id, node = clickNode, type = type, option = option, blocked = blocked, x = pointer.x, y = pointer.y, popup = popup });
            mode = "click"; Mark();
        }
        static void ClickTick()
        {
            Check(EditorApplication.timeSinceStartup < clickDeadline, "Queued popup input did not reach the GUI: " + clickNode);
            if (!Fresh()) return;
            if (clickStep == 0) { QueuePointer(EventType.MouseDown); clickStep = 1; Mark(); return; }
            if (clickStep == 1) { QueuePointer(EventType.MouseUp); clickStep = 2; clickAt = EditorApplication.timeSinceStartup; Mark(); return; }
            if (clickBlocked)
            {
                if (EditorApplication.timeSinceStartup - clickAt < .15) return;
                Check(runner.RunState.CurrentNodeId.Value == clickNode && C01SequentialDemoAudit.Json(runner.RunState) == clickBefore && view.IsChoicePopupOpen,
                    "Disabled ability button accepted queued pointer input.");
                report.lockedPointerRejects++; mode = "drive"; BeginClick("locked-finish", 1, clickCount, false); return;
            }
            if (runner.RunState.CurrentNodeId.Value == clickNode) return;
            var previous = definition.FindNode(clickNode);
            if (CoreNodeTypeIds.RequiresStatResolution(previous.NodeType.Value)) row.menus++;
            report.queuedChoices++; mode = "drive"; displayKey = fullFrameKey = ""; Write(); Mark();
        }
        static void QueuePointer(EventType type)
        { EditorGUIUtility.QueueGameViewInputEvent(new Event { type = type, button = 0, mousePosition = pointer, clickCount = 1 }); window.Repaint(); EditorApplication.QueuePlayerLoopUpdate(); }
        static bool ShouldCapture(CoreNode node) =>
            IsOwnerFixture && (node.NodeId.Value.EndsWith("NAME_INTRODUCTION", StringComparison.Ordinal) ||
                node.NodeId.Value.EndsWith("A_RESULT_DEEP", StringComparison.Ordinal) && view.IsPortraitVisible) ||
            index == 0 && node.NodeId.Value.EndsWith("A_RESULT_BASE", StringComparison.Ordinal) ||
            index == 1 && node.NodeId.Value.EndsWith("A_RESULT_BASIC", StringComparison.Ordinal) ||
            index == 2 && (node.NodeId.Value.EndsWith("A_RESULT_DEEP", StringComparison.Ordinal) ||
                node.NodeId.Value.EndsWith("OPEN_WATER", StringComparison.Ordinal) ||
                node.NodeId.Value.EndsWith("OPEN_FRIEND_JOKE", StringComparison.Ordinal) ||
                node.NodeId.Value.EndsWith("NAME_INTRODUCTION", StringComparison.Ordinal)) ||
            index == 3 && node.NodeId.Value.EndsWith("NAME_KNOWN", StringComparison.Ordinal) ||
            index == 5 && node.NodeId.Value.EndsWith("B_RESULT_BASIC", StringComparison.Ordinal) ||
            index == 7 && node.NodeId.Value.EndsWith("D_P_NEW_ARRIVAL", StringComparison.Ordinal);
        static bool CapturedCurrentGroup() => report.screenshots.Any(s => s.route == fixture.id &&
            s.node == runner.RunState.CurrentNodeId.Value && s.firstLine == view.CurrentLineIndex);
        static void BeginCapture()
        {
            capture = Path.Combine(folder, fixture.id + "_" + runner.RunState.CurrentNodeId.Value + "_line" + view.CurrentLineIndex + "_" + Screen.width + "x" + Screen.height + ".png");
            ScreenCapture.CaptureScreenshot(capture); Mark();
        }
        static bool FinishCapture()
        {
            if (!File.Exists(capture) || new FileInfo(capture).Length < 100) return false;
            var image = new Texture2D(2, 2);
            try
            {
                if (!ImageConversion.LoadImage(image, File.ReadAllBytes(capture))) return false;
                Check(image.width == Screen.width && image.height == Screen.height, "PNG dimensions differ from rendered GameView.");
                var pixels = image.GetPixels32(); Check(pixels.Any(p => p.r != pixels[0].r || p.g != pixels[0].g || p.b != pixels[0].b), "Captured PNG is blank.");
            }
            finally { UnityEngine.Object.DestroyImmediate(image); }
            report.screenshots.Add(new Shot { file = capture, route = fixture.id, node = runner.RunState.CurrentNodeId.Value,
                firstLine = view.CurrentLineIndex, lastLine = view.CurrentGroupEndIndex, speaker = view.CurrentSpeaker,
                width = Screen.width, height = Screen.height, drawCount = view.DrawCount });
            capture = ""; Write(); return true;
        }
        static void SetSpeed() => typeof(CorePresentationView).GetField("charactersPerSecond", Instance).SetValue(view, 28 * speed);
        static void Mark() { waitDraw = view?.DrawCount ?? 0; waitFrame = Time.frameCount; window?.Repaint(); EditorApplication.QueuePlayerLoopUpdate(); }
        static bool Fresh()
        {
            if (Screen.width != report.widths[profile] || Screen.height != report.heights[profile])
            { Check(EditorApplication.timeSinceStartup < resizeDeadline, "Fixed GameView resolution did not settle."); return false; }
            return view != null && view.DrawCount > waitDraw && Time.frameCount > waitFrame;
        }
        static void Resize(int selected)
        {
            profile = selected; int width = report.widths[selected], height = report.heights[selected];
            var assembly = typeof(EditorWindow).Assembly;
            var gameView = assembly.GetType("UnityEditor.GameView"); var sizesType = assembly.GetType("UnityEditor.GameViewSizes");
            var groupType = assembly.GetType("UnityEditor.GameViewSizeGroupType"); var sizeType = assembly.GetType("UnityEditor.GameViewSize"); var kindType = assembly.GetType("UnityEditor.GameViewSizeType");
            Check(gameView != null && sizesType != null && groupType != null && sizeType != null && kindType != null, "Fixed GameView APIs missing.");
            var singleton = typeof(ScriptableSingleton<>).MakeGenericType(sizesType);
            var sizes = singleton.GetProperty("instance", BindingFlags.Public | BindingFlags.Static).GetValue(null);
            var group = sizesType.GetMethod("GetGroup", Instance).Invoke(sizes, new[] { Enum.Parse(groupType, "Standalone") });
            var constructor = sizeType.GetConstructor(Instance, null, new[] { kindType, typeof(int), typeof(int), typeof(string) }, null);
            var item = constructor.Invoke(new[] { Enum.Parse(kindType, "FixedResolution"), (object)width, height, "C01 sequential " + width + "x" + height });
            group.GetType().GetMethod("AddCustomSize", Instance).Invoke(group, new[] { item });
            int count = (int)group.GetType().GetMethod("GetTotalCount", Instance).Invoke(group, null);
            window = EditorWindow.GetWindow(gameView, true); window.position = new Rect(70, 55, 1100, 700);
            gameView.GetProperty("selectedSizeIndex", Instance).SetValue(window, count - 1);
            window.Show(); window.Focus(); window.Repaint(); resizeDeadline = EditorApplication.timeSinceStartup + 20; Mark();
        }
        static void Finish()
        {
            Check(report.routes == fixtures.Count && report.exitCallbacks == fixtures.Count &&
                (ownerOnly || report.lockedPointerRejects >= 3 && report.lockedPublicRejects >= 3) && report.nameGroups > 0,
                "Representative route/locked/name/final-exit coverage incomplete.");
            Check(report.actualActorPortraits >= 4 && report.npcPortraitChecks > 0 && report.hiddenPortraitChecks > 0 && report.activeAudioListeners == 1,
                "Actual actor-art/portrait visibility/single-listener coverage incomplete.");
            Check(report.narrationOnlyChecks > 0 && report.singleDialogueChecks > 0 && report.popupIsolationChecks > 0 &&
                report.narrationToDialogueTransitions > 0 && report.consecutiveSpeakerTransitions > 0 &&
                report.intermediatePerformanceGuards > 0 && report.backgroundChecks > 0 &&
                (ownerOnly || report.dialogueToNarrationTransitions > 0 && report.groupedNarrationChecks > 0),
                "Narration/dialogue/speaker transition, shared-background or final-segment performance coverage incomplete.");
            if (ownerCases) Check(report.ownerOverrideCases == 2 && report.ownerReadingGuards >= 3 && report.ownerIntermediateAdvances == 2 && report.omittedTailCases == 1 && report.defaultEquivalentScreens == 2,
                "Owner multi-page/continuation/intermediate/omitted-tail coverage incomplete.");
            report.status = "PASS"; report.finishedUtc = DateTime.UtcNow.ToString("o"); Write(); Stop();
            Debug.Log("[UDT3 SEQUENTIAL] GUI PASS |" + report.routes + " routes |actual queued popup input | " + folder); EditorApplication.Exit(0);
        }
        static void Fail(Exception error)
        {
            if (folder == null) folder = SessionState.GetString(Key + "folder", "");
            if (report == null) report = new Report(); report.status = "FAIL"; report.failure = error.ToString(); report.finishedUtc = DateTime.UtcNow.ToString("o");
            try { Write(); Stop(); } catch (Exception cleanup) { Debug.LogError(cleanup); }
            Debug.LogError("[UDT3 SEQUENTIAL] GUI FAIL | " + error.Message); EditorApplication.Exit(1);
        }
        static void Stop()
        {
            SessionState.SetBool(Key + "active", false); EditorApplication.update -= Tick; Application.logMessageReceived -= Log;
            RestoreOwnerOverride();
            string scene = SessionState.GetString(Key + "startScene", "");
            EditorSceneManager.playModeStartScene = scene == "" ? null : AssetDatabase.LoadAssetAtPath<SceneAsset>(scene);
        }
        static void Write() { if (!string.IsNullOrEmpty(folder)) File.WriteAllText(Path.Combine(folder, "play-audit.json"), JsonUtility.ToJson(report, true)); }
        static void Check(bool okay, string reason) { if (report != null) report.assertions++; C01SequentialDemoAudit.Require(okay, reason); }
    }
}
#endif
