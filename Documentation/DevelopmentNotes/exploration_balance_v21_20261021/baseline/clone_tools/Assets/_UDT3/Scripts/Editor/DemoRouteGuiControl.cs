#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UDT3.Core;
using UDT3.DebugTools;
using UDT3.Runtime;
using UDT3.State;
using UDT3.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
#endif

namespace UDT3.EditorTools
{
    /// <summary>Owned-clone-only IPC. Gameplay advances through pointer events, never host commands.</summary>
    [InitializeOnLoad]
    public static class DemoRouteGuiControl
    {
        const string Clone = "D:/Temp/UDT3TrustQuestAudit_20261020";
        static string Folder => "D:/CodexData/temp/UDT3-DemoRouteGui-20261021-" + Argument("-routeGuide", "visit");
        const string Company = "UDT3_AutomatedAudit"; static string Product => "DemoRouteV20_" + Argument("-routeGuide", "visit") + "_normal";
        static string Prefix => "UDT3." + Product + ".";
        const string Boot = "Assets/_UDT3/Scenes/GameFlow/00_Boot.unity";
        const string InGame = "Assets/_UDT3/Scenes/GameFlow/04_InGame.unity";
        const BindingFlags Instance = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        static EditorWindow gameView;
        static Command pending;
        static PointerEventData pointer;
        static GameObject pressed;
        static double nextStatus, phaseSince;
        static int phaseFrame;
        static string phase = "", pointerMode = "", pointerTarget = "";
        static Vector2 pointerPosition;
        static readonly List<string> errors = new List<string>();
#if ENABLE_INPUT_SYSTEM
        static Mouse virtualMouse;
#endif
        static bool Active => SessionState.GetBool(Prefix + "Active", false);
        static int Width => SessionState.GetInt(Prefix + "Width", 1280);
        static int Height => SessionState.GetInt(Prefix + "Height", 720);
        static string OwnSave => SessionState.GetString(Prefix + "OwnSave", "");

        [Serializable] public sealed class Command
        {
            public string cmdid, action, target, file;
            public float x, y, holdSeconds; public string text;
            public int width, height;
        }
        [Serializable] sealed class Result
        {
            public string cmdid, action, state, message, inputMethod, target, screenshot, utc;
            public int frame, width, height;
            public bool success;
        }
        [Serializable] sealed class Area
        {
            public float x, y, width, height;
            public Area(Rect rect) { x = rect.x; y = rect.y; width = rect.width; height = rect.height; }
        }
        [Serializable] sealed class UiItem
        {
            public string name, path, kind, text;
            public bool interactable, raycastTarget, visible;
            public float alpha, canvasScaleFactor;
            public Area rectTransformRect;
            public Area screenRect, worldRect, parentScreenRect, textGeometryRect;
            public string parentPath, fontName, fontStyle, alignment, horizontalOverflow, verticalOverflow, color, sprite;
            public int fontSize, geometryVertices;
            public float preferredWidth, preferredHeight, lineSpacing;
            public bool hasRectMask, preferredHeightFits, textGeometryFits;
        }
        [Serializable] sealed class StateView
        {
            public bool available, valid, completed, arrival, pendingArrival, tracked, lessonUnlocked;
            public List<string> questSummary=new List<string>(),materialSummary=new List<string>();
            public string profileId, profileHash;
            public string source, path, sha256, error, runId, explorationPhase, lastExplorationEvent, completionId;
            public int saveVersion, runSeed, halfMonth, gold, fatigue, familiarity, stars, grass, inventoryRevision;
            public int arrivals, completions, pickups, affinityReceipts, pendingAffinityDelta, firstVisitHistory, nextSlot;
            public int totalHours, movedTiles, camps, collectedGrass, awardedXp;
            public double elapsedHours, margin;
        }
        [Serializable] sealed class CombatView
        {
            public bool available, isExplorationPresentation, inputBlocked, showingOutcome, autoEndDemoAfterSeven, guideActive;
            public bool showingIntro, historyOpen, animating, resultPending, textFits, cardTextFits;
            public int drawCount, renderedCardCount, selectedCardIndex, hoveredCardIndex, guideStep;
            public float entryElapsed, reactionElapsed, displayedComposure, displayedEnemyVigor;
            public string presentedBackground, error;
            public List<string> labels = new List<string>();
            public List<Area> essentialRects = new List<Area>(), cardRects = new List<Area>();
            public Area confirmRect, advanceRect;
            public CombatStateView session;
        }
        [Serializable] sealed class CombatStateView
        {
            public bool available, awaitingAdvance, finished, usesAxisSelection;
            public int turn, completedTurns, composure, enemyVigor, initialComposure, initialVigor, threat;
            public int baseExecution, baseInsight, baseConnection;
            public string outcome, actionAxis, actionTitle, actionDescription;
            public List<bool> cardUsed = new List<bool>();
            public int lastPlayerAxis, lastEnemyAxis, lastDifference, lastComposureLost, lastEnemyVigorLost;
            public bool lastMatchingAxis;
        }
        [Serializable] sealed class Status
        {
            public string utc, stage, project, company, product, persistentDataPath, entryRoute, fixture;
            public string activeScene, focusedWindow, hostScreen, hostFeedback, pendingCommand, lastCommand, pointerMethod;
            public bool activityCardTextFits,questDetailOpen;public string selectedQuestId;
            public bool playing, compiling, applicationFocused, gameViewFocused, viewportMatches, saveBlocked;
            public int ownedPid,foregroundPid;public bool ownsForeground,dialogueComplete;public string flowScreen,chiefNode,dialogueSnapshot,guideMode;public int chiefLine,guideSlot,prologuePage,prologueReading;public bool prologueComplete,prologueTransitioning,slot0Locked,slot1Locked;
            public bool rawMouseAvailable, hostVisitReady, hostVisitPresentation, hostTransitioning;
            public int width, height, requestedWidth, requestedHeight, frame, drawCount;
            public List<UiItem> buttons = new List<UiItem>(), texts = new List<UiItem>(), images = new List<UiItem>();
            public bool dialogueTextComplete, dialogueInteractionReady, shouldPresentTrustNotice, chiefOnboardingPending, chiefFirstGuidePending;
            public string fullDialogueText;
            public CombatView explorationCombat;
            public List<string> hostPageLabels = new List<string>(), hostResultLabels = new List<string>(), errors = new List<string>();
            public List<Area> hostEssentialRects = new List<Area>();
            public StateView memory, disk;
        }
        [Serializable] sealed class FixtureReceipt
        {
            public string scope = "Explicit initial QA input; not natural progression or a visual playthrough.";
            public string company, product, savePath, route, variant, createdUtc, sha256;
            public string firstVisit = "No state is supplied. Normal game UI creates all progress.";
            public string runtimePolicy = "No elapsed-time, inventory, reward, quest, dialogue or host-progress injection after Play starts.";
            public int gold, familiarity, grass, halfMonth, nextSlot, saveVersion, runSeed;
            public string initialSaveSnapshot;
            public string rngScope = "RunSeed is created by the normal game. No RNG field is modified by this test.";
            public List<string> completedGuideTags = new List<string>();
        }

        static DemoRouteGuiControl() { if (Active) Attach(); }

        /// <summary>Invoke with -batchmode, graphics enabled, -executeMethod; omit -quit and -nographics.</summary>
        public static void Execute()
        {
            RequireClone();
            Need(!Application.isBatchMode && !EditorApplication.isPlayingOrWillChangePlaymode && !Active, "A fresh owned GUI Editor is required.");
            Need(SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null, "Graphics are required; omit -nographics.");
            int width = ParseInt(Argument("-trustVisualWidth", "1280"));
            int height = ParseInt(Argument("-trustVisualHeight", width == 1920 ? "1080" : "720"));
            RequireSize(width, height);
            string route = Argument("-trustVisualRoute", "boot");
            Need(route == "boot" || route == "ingame", "Route must be boot or ingame.");
            string variant = Argument("-routeGuide", "visit");
            Need(variant == "visit" || variant == "train", "Supported normal UI routes: visit or train.");
            PlayerSettings.companyName = Company;
            PlayerSettings.productName = Product;
            Need(Application.companyName == Company && Application.productName == Product, "Isolated company/product did not apply.");
            Need(Normal(Application.persistentDataPath).EndsWith("/" + Company + "/" + Product, StringComparison.OrdinalIgnoreCase), "Unexpected persistentDataPath; no save was accessed.");
            Directory.CreateDirectory(Folder);
            Need(!File.Exists(Path.Combine(Folder, "fixture_receipt.json")), "Existing visual fixture evidence must be preserved. Use Resume for the same run.");
            SessionState.SetInt(Prefix + "Width", width); SessionState.SetInt(Prefix + "Height", height);
            SessionState.SetString(Prefix + "Route", route); SessionState.SetString(Prefix + "Fixture", variant);
            SessionState.SetString(Prefix + "PreviousStart", AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene));
            SessionState.SetString(Prefix + "Seen", ""); SessionState.SetString(Prefix + "Last", "");
            SessionState.SetString(Prefix + "Pending", ""); SessionState.SetString(Prefix + "Stage", "preparing");
            EditorSettings.enterPlayModeOptionsEnabled = false;
            PrepareInitialFixture(route, variant);
            SessionState.SetBool(Prefix + "Active", true);
            Attach(); OpenEntry();
        }

        /// <summary>Fresh Editor restart of the same owned visual session; never reseeds or replaces a save.</summary>
        public static void Resume()
        {
            RequireClone();
            Need(!Application.isBatchMode && !EditorApplication.isPlayingOrWillChangePlaymode && SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null, "Owned GUI edit mode is required.");
            Need(Application.companyName == Company && Application.productName == Product, "Resume requires the dedicated visual identity.");
            var receipt = JsonUtility.FromJson<FixtureReceipt>(File.ReadAllText(Path.Combine(Folder, "fixture_receipt.json")));
            Need(receipt != null && Normal(receipt.savePath) == Normal(FlowSceneController.SavePath), "Fixture save belongs to another namespace.");
            SessionState.SetString(Prefix + "OwnSave", receipt.savePath);
            SessionState.SetString(Prefix + "Route", receipt.route); SessionState.SetString(Prefix + "Fixture", receipt.variant);
            SessionState.SetInt(Prefix + "Width", ParseInt(Argument("-trustVisualWidth", "1280")));
            SessionState.SetInt(Prefix + "Height", ParseInt(Argument("-trustVisualHeight", Width == 1920 ? "1080" : "720")));
            RequireSize(Width, Height);
            SessionState.SetString(Prefix + "Seen", ReadSeenLedger());
            SessionState.SetString(Prefix + "Pending", "");
            SessionState.SetBool(Prefix + "Active", true); Attach(); OpenEntry();
        }

        static void PrepareInitialFixture(string route,string variant)
        {
            Need(!EditorApplication.isPlayingOrWillChangePlaymode,"Fresh namespace check is edit-mode only.");
            string save=FlowSceneController.SavePath;RequireOwnSave(save);SessionState.SetString(Prefix+"OwnSave",save);
            foreach(string path in new[]{save,FlowSaveSlots.PathFor(1),FlowSaveSlots.PathFor(2),FlowSaveSlots.PathFor(3),FlowSaveSlots.PathFor(4),FlowSaveSlots.PathFor(5)})
                foreach(string suffix in new[]{"",".bak",".tmp"})Need(!File.Exists(path+suffix)&&!Directory.Exists(path+suffix),"Existing owned game must be preserved: "+Path.GetFileName(path+suffix));
            var receipt=new FixtureReceipt{scope="Empty isolated QA namespace. No RunState, guide tag, stat, gold, inventory, memory, RNG, time or progression fixture is created. Actual Boot/Title/NewGame/Character UI must create the run.",company=Company,product=Product,savePath=save,route=route,variant=variant,createdUtc=DateTime.UtcNow.ToString("o"),gold=0,saveVersion=0,runSeed=0,nextSlot=-1};
            Atomic(Path.Combine(Folder,"fixture_receipt.json"),JsonUtility.ToJson(receipt,true));
        }

        static void Attach()
        {
            EditorApplication.update -= Tick; EditorApplication.update += Tick;
            EditorApplication.playModeStateChanged -= OnPlay; EditorApplication.playModeStateChanged += OnPlay;
            Application.logMessageReceived -= OnLog; Application.logMessageReceived += OnLog;
        }
        static void OpenEntry()
        {
            RequireClone(); ShowGameView();
            string path = SessionState.GetString(Prefix + "Route", "boot") == "boot" ? Boot : InGame;
            EditorSceneManager.OpenScene(path,OpenSceneMode.Single);
            EditorSceneManager.playModeStartScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(path);
            Need(EditorSceneManager.playModeStartScene != null, "Entry scene is missing.");
            SessionState.SetString(Prefix + "Stage", "entering-play");
            EditorApplication.delayCall += () => { if (Active) EditorApplication.EnterPlaymode(); };
        }
        static void OnPlay(PlayModeStateChange change)
        {
            if (!Active) return;
            if (change == PlayModeStateChange.EnteredPlayMode) {
                Application.runInBackground = true; ShowGameView();
                SessionState.SetString(Prefix + "Stage", "playing");
                string json = SessionState.GetString(Prefix + "Pending", "");
                if (!string.IsNullOrEmpty(json)) { pending = JsonUtility.FromJson<Command>(json); BeginPhase("restart-ready"); }
            }
            if (change == PlayModeStateChange.EnteredEditMode) {
                RemoveMouse();
                if (SessionState.GetBool(Prefix + "Restart", false)) {
                    SessionState.SetBool(Prefix + "Restart", false); OpenEntry();
                } else if (SessionState.GetBool(Prefix + "Quit", false)) FinishQuit();
                else SessionState.SetString(Prefix + "Stage", "edit-mode");
            }
        }

        static void Tick()
        {
            if (!Active) return;
            try {
                RequireClone();
                if (EditorApplication.isPlaying) EditorApplication.QueuePlayerLoopUpdate();
                if (gameView != null) gameView.Repaint();
                if (EditorApplication.timeSinceStartup >= nextStatus) {
                    nextStatus = EditorApplication.timeSinceStartup + .3; WriteStatus();
                }
                if (pending != null) { AdvancePending(); return; }
                if (EditorApplication.isCompiling || EditorApplication.isPlayingOrWillChangePlaymode && !EditorApplication.isPlaying) return;
                string path = Path.Combine(Folder, "command.json");
                if (!File.Exists(path)) return;
                Command command;
                try { command = JsonUtility.FromJson<Command>(File.ReadAllText(path)); }
                catch (ArgumentException) { return; }
                catch (IOException) { return; }
                if (command == null || string.IsNullOrWhiteSpace(command.cmdid) || string.IsNullOrWhiteSpace(command.action)) return;
                Need(command.cmdid.Length <= 96 && command.cmdid.IndexOfAny(new[] { '\n', '\r', '\0' }) < 0, "Invalid cmdid.");
                var seen = new HashSet<string>(SessionState.GetString(Prefix + "Seen", "").Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries));
                if (!seen.Add(command.cmdid)) return;
                string ledger = string.Join("\n", seen);
                Atomic(Path.Combine(Folder, "executed-command-ids.txt"), ledger);
                SessionState.SetString(Prefix + "Seen", ledger);
                pending = command; SessionState.SetString(Prefix + "Pending", JsonUtility.ToJson(command));
                Dispatch();
            } catch (Exception exception) {
                if (pending != null) Complete(false, exception.Message);
                else { errors.Add(exception.Message); SessionState.SetString(Prefix + "Stage", "control-error"); }
            }
        }
        [System.Runtime.InteropServices.DllImport("user32.dll")]static extern IntPtr GetForegroundWindow();
        [System.Runtime.InteropServices.DllImport("user32.dll")]static extern uint GetWindowThreadProcessId(IntPtr h,out uint pid);
        [System.Runtime.InteropServices.DllImport("user32.dll")]static extern bool SetForegroundWindow(IntPtr h);
        [System.Runtime.InteropServices.DllImport("user32.dll")]static extern bool ShowWindow(IntPtr h,int command);
        delegate bool WindowVisitor(IntPtr h,IntPtr data);
        [System.Runtime.InteropServices.DllImport("user32.dll")]static extern bool EnumWindows(WindowVisitor callback,IntPtr data);
        [System.Runtime.InteropServices.DllImport("user32.dll",CharSet=System.Runtime.InteropServices.CharSet.Unicode)]static extern int GetWindowText(IntPtr h,StringBuilder text,int length);
        static int ForegroundPid(){GetWindowThreadProcessId(GetForegroundWindow(),out uint pid);return (int)pid;}
        static void FocusOwned()
        {
            RequireClone();ShowGameView();int own=System.Diagnostics.Process.GetCurrentProcess().Id;IntPtr window=System.Diagnostics.Process.GetCurrentProcess().MainWindowHandle;
            if(window==IntPtr.Zero)EnumWindows((h,_)=>{GetWindowThreadProcessId(h,out uint pid);if(pid!=(uint)own)return true;var title=new StringBuilder(256);GetWindowText(h,title,256);if(title.Length==0)return true;window=h;return false;},IntPtr.Zero);
            Need(window!=IntPtr.Zero,"Owned GUI window handle missing.");GetWindowThreadProcessId(window,out uint owner);Need(owner==(uint)own,"Refusing to focus a window from another process.");
            ShowWindow(window,5);SetForegroundWindow(window);gameView.Focus();gameView.Repaint();Need(ForegroundPid()==own,"Owned GUI could not acquire foreground; no input was sent.");
        }

        static void Dispatch()
        {
            WriteResult(false, "running", "Command accepted.");
            switch (pending.action) {
                case "status": Complete(true, "Status captured."); break;
                case "focus-owned": FocusOwned();BeginPhase("wait-frames");break;
                case "type-name":
                    FocusOwned();var field=UnityEngine.Object.FindAnyObjectByType<CharacterCreationView>()?.nameInput;Need(field!=null&&field.IsActive()&&field.IsInteractable(),"Actual character name field is unavailable.");
                    field.Select();field.ActivateInputField();field.text=pending.text??"";field.onValueChanged.Invoke(field.text);BeginPhase("wait-frames");pointerMode="Actual native InputField text entry; no player state mutation";break;
                case "click-contains":
                    var matches=UnityEngine.Object.FindObjectsByType<Button>(FindObjectsInactive.Exclude,FindObjectsSortMode.None).Where(b=>b.IsActive()&&b.IsInteractable()&&Visible(b.transform)&&ButtonText(b).Contains(pending.target??"\0")).ToArray();Need(matches.Length==1,"Substring must match one actual active Button: "+matches.Length);pending.target=Hierarchy(matches[0].transform);BeginPointer();break;

                case "focus": ShowGameView(); BeginPhase("wait-frames"); break;
                case "resize":
                    RequireSize(pending.width, pending.height);
                    SessionState.SetInt(Prefix + "Width", pending.width); SessionState.SetInt(Prefix + "Height", pending.height);
                    ShowGameView(); BeginPhase("resize"); break;
                case "screenshot":
                    Need(EditorApplication.isPlaying && Screen.width == Width && Screen.height == Height, "Wait for a rendered matching viewport before capture.");
                    string name = string.IsNullOrEmpty(pending.file) ? pending.cmdid + ".png" : pending.file;
                    Need(name == Path.GetFileName(name) && name.EndsWith(".png", StringComparison.OrdinalIgnoreCase) && name.IndexOfAny(Path.GetInvalidFileNameChars()) < 0, "Use a plain PNG filename.");
                    string output = Path.Combine(Folder, "screenshots", name);
                    Need(!File.Exists(output), "Screenshot already exists; use a new filename.");
                    Directory.CreateDirectory(Path.GetDirectoryName(output));
                    SessionState.SetString(Prefix + "Capture", output);
                    ScreenCapture.CaptureScreenshot(output); BeginPhase("screenshot"); break;
                case "click": BeginPointer(); break;
                case "imgui-click": BeginImgui(); break;
                case "mouse-click": BeginRawMouse(); break;
                case "restart":
                    Need(EditorApplication.isPlaying, "Restart requires Play mode.");
                    SessionState.SetBool(Prefix + "Restart", true); BeginPhase("restarting");
                    EditorApplication.ExitPlaymode(); break;
                case "quit":
                    SessionState.SetBool(Prefix + "Quit", true);
                    WriteResult(true, "completed", "Owned Editor is quitting; QA save is preserved."); WriteStatus();
                    if (EditorApplication.isPlayingOrWillChangePlaymode) EditorApplication.ExitPlaymode(); else FinishQuit(); break;
                default: throw new InvalidOperationException("Unknown action. No gameplay API commands are exposed.");
            }
        }
        static void BeginPointer()
        {
            Need(EditorApplication.isPlaying && EventSystem.current != null, "An active EventSystem is required for UGUI click.");
            FocusOwned();
            pointerPosition = new Vector2(pending.x, pending.y);
            if (!string.IsNullOrEmpty(pending.target)) {
                var candidates = UnityEngine.Object.FindObjectsByType<Button>(FindObjectsInactive.Exclude, FindObjectsSortMode.None)
                    .Where(button => button.IsActive() && button.IsInteractable() && Visible(button.transform) &&
                        (Hierarchy(button.transform) == pending.target || button.name == pending.target || ButtonText(button) == pending.target)).ToArray();
                Need(candidates.Length == 1, "Target must identify exactly one active, visible, interactable Button; matches=" + candidates.Length);
                Rect area = ScreenRect(candidates[0].GetComponent<RectTransform>()); pointerPosition = area.center;
            }
            RequirePoint(pointerPosition);
            pointer = new PointerEventData(EventSystem.current) {
                pointerId = -1, button = PointerEventData.InputButton.Left,
                position = new Vector2(pointerPosition.x, Screen.height - pointerPosition.y),
                pressPosition = new Vector2(pointerPosition.x, Screen.height - pointerPosition.y),
                clickCount = 1, clickTime = Time.unscaledTime, eligibleForClick = true
            };
            var hits = new List<RaycastResult>(); EventSystem.current.RaycastAll(pointer, hits);
            Need(hits.Count > 0, "No UGUI raycast hit. Use imgui-click for a verified IMGUI coordinate.");
            var hit = hits[0];
            var buttonHit = hit.gameObject.GetComponentInParent<Button>();
            Need(buttonHit != null && buttonHit.IsActive() && buttonHit.IsInteractable() && Visible(buttonHit.transform), "The foremost raycast hit is not an interactable visible Button.");
            if (!string.IsNullOrEmpty(pending.target)) Need(Hierarchy(buttonHit.transform) == pending.target || buttonHit.name == pending.target || ButtonText(buttonHit) == pending.target, "Raycast is obstructed by another control.");
            pointer.pointerCurrentRaycast = hit; pointer.pointerPressRaycast = hit; pointer.pointerEnter = hit.gameObject;
            ExecuteEvents.ExecuteHierarchy(hit.gameObject, pointer, ExecuteEvents.pointerEnterHandler);
            pressed = ExecuteEvents.ExecuteHierarchy(hit.gameObject, pointer, ExecuteEvents.pointerDownHandler);
            if (pressed == null) pressed = ExecuteEvents.GetEventHandler<IPointerClickHandler>(hit.gameObject);
            Need(pressed != null, "Pointer-down handler was not found.");
            pointer.pointerPress = pressed; pointer.rawPointerPress = hit.gameObject;
            pointerTarget = Hierarchy(buttonHit.transform); pointerMode = "EventSystem.RaycastAll + ExecuteEvents pointer-down/up/click";
            BeginPhase("pointer-up");
        }
        static void BeginImgui()
        {
            Need(EditorApplication.isPlaying, "IMGUI input requires Play mode.");
            Need(string.IsNullOrEmpty(pending.target), "IMGUI input uses screenshot coordinates, not labels or host APIs.");
            pointerPosition = new Vector2(pending.x, pending.y); RequirePoint(pointerPosition); ShowGameView();
            SendImgui(EventType.MouseMove); SendImgui(EventType.MouseDown);
            pointerMode = "GameView.SendEvent IMGUI mouse-down/up"; pointerTarget = "IMGUI screenshot coordinate";
            BeginPhase("imgui-up");
        }
        static void SendImgui(EventType type)
        {
            // Invert GameView's own editor->render mapping, including toolbar, zoom and DPI.
            var offsetProperty = gameView.GetType().GetProperty("gameMouseOffset", Instance);
            var scaleProperty = gameView.GetType().GetProperty("gameMouseScale", Instance);
            Need(offsetProperty != null && scaleProperty != null, "This GameView does not expose a verifiable IMGUI coordinate transform.");
            Vector2 offset = (Vector2)offsetProperty.GetValue(gameView);
            float scale = (float)scaleProperty.GetValue(gameView);
            Need(scale > 0, "GameView mouse scale is invalid.");
            Vector2 editorPoint = pointerPosition / scale - offset;
            gameView.SendEvent(new Event { type = type, button = 0, clickCount = 1, mousePosition = editorPoint });
            gameView.Repaint();
        }
        static void BeginRawMouse()
        {
#if ENABLE_INPUT_SYSTEM
            Need(EditorApplication.isPlaying && string.IsNullOrEmpty(pending.target), "Raw mouse uses render coordinates in Play mode.");
            pointerPosition = new Vector2(pending.x, pending.y); RequirePoint(pointerPosition); FocusOwned();
            Need(Application.isFocused,"Production foreground guard is not yet ready; retry after focus.");
            if (virtualMouse == null) virtualMouse = InputSystem.AddDevice<Mouse>("TrustQuestDesignMouse");
            InputSystem.QueueStateEvent(virtualMouse, new MouseState { position = new Vector2(pointerPosition.x, Screen.height - pointerPosition.y) }.WithButton(MouseButton.Left));
            pointerMode = "InputSystem.QueueStateEvent virtual Mouse"; pointerTarget = "raw pointer coordinate"; BeginPhase("mouse-up");
#else
            throw new NotSupportedException("ENABLE_INPUT_SYSTEM is not active. Use UGUI click or verified IMGUI events.");
#endif
        }
        static void AdvancePending()
        {
            if (phase == "restarting") return;
            double elapsed = EditorApplication.timeSinceStartup - phaseSince;
            Need(elapsed < 30, "Input or frame wait timed out.");
            if (phase == "screenshot") {
                Need(elapsed < 20, "Screenshot timed out without a completed PNG.");
                string path = SessionState.GetString(Prefix + "Capture", "");
                if (!File.Exists(path)) return;
                byte[] bytes; try { bytes = File.ReadAllBytes(path); } catch (IOException) { return; }
                if (bytes.Length < 32 || bytes[bytes.Length - 8] != 73 || bytes[bytes.Length - 7] != 69 || bytes[bytes.Length - 6] != 78 || bytes[bytes.Length - 5] != 68) return;
                var texture = new Texture2D(2, 2);
                try { Need(ImageConversion.LoadImage(texture, bytes) && texture.width == Width && texture.height == Height, "PNG dimensions differ from the requested viewport."); }
                finally { UnityEngine.Object.DestroyImmediate(texture); }
                Complete(true, "PNG exists, decodes and has the requested dimensions."); return;
            }
            if (phase == "resize" || phase == "restart-ready") {
                Need(elapsed < 30, "Viewport/Play entry timed out.");
                if (!EditorApplication.isPlaying || Screen.width != Width || Screen.height != Height || Time.frameCount < phaseFrame + 3) return;
                Complete(true, "Play and requested viewport are ready. No gameplay state was reseeded."); return;
            }
            if (Time.frameCount < phaseFrame + 2 || elapsed < .12) return;
            if (phase == "pointer-up") {
                Need(pressed != null && pointer != null && EventSystem.current != null, "Pointer target disappeared before release.");
                var hits = new List<RaycastResult>(); EventSystem.current.RaycastAll(pointer, hits);
                ExecuteEvents.Execute(pressed, pointer, ExecuteEvents.pointerUpHandler);
                Need(hits.Count > 0 && ExecuteEvents.GetEventHandler<IPointerClickHandler>(hits[0].gameObject) == pressed, "Pointer release is obstructed; no click dispatched.");
                ExecuteEvents.Execute(pressed, pointer, ExecuteEvents.pointerClickHandler);
                pointer.eligibleForClick = false; pointer.pointerPress = null; pressed = null; pointer = null;
                BeginPhase("wait-frames"); return;
            }
            if (phase == "imgui-up") { SendImgui(EventType.MouseUp); BeginPhase("wait-frames"); return; }
            if (phase == "mouse-up") {
                if(elapsed<Mathf.Clamp(pending.holdSeconds,.12f,5))return;
#if ENABLE_INPUT_SYSTEM
                Need(virtualMouse != null, "Virtual Mouse disappeared.");
                InputSystem.QueueStateEvent(virtualMouse, new MouseState { position = new Vector2(pointerPosition.x, Screen.height - pointerPosition.y) });
#endif
                BeginPhase("wait-frames"); return;
            }
            Complete(true, "Input was dispatched; inspect status/screenshot for the resulting behavior. This is not an assertion of gameplay success.");
        }
        static void BeginPhase(string value) { phase = value; phaseSince = EditorApplication.timeSinceStartup; phaseFrame = Time.frameCount; }
        static void Complete(bool success, string message)
        {
            if (pending == null) return;
            WriteResult(success, success ? "completed" : "failed", message);
            SessionState.SetString(Prefix + "Last", pending.cmdid); SessionState.SetString(Prefix + "Pending", "");
            pending = null; phase = ""; pressed = null; pointer = null; WriteStatus();
        }
        static void WriteResult(bool success, string state, string message)
        {
            var result = new Result { cmdid = pending?.cmdid, action = pending?.action, success = success, state = state,
                message = message, inputMethod = pointerMode, target = pointerTarget, utc = DateTime.UtcNow.ToString("o"),
                frame = Time.frameCount, width = Screen.width, height = Screen.height,
                screenshot = pending?.action == "screenshot" ? SessionState.GetString(Prefix + "Capture", "") : "" };
            Atomic(Path.Combine(Folder, "result.json"), JsonUtility.ToJson(result, true));
        }

        static void WriteStatus()
        {
            var ui = UnityEngine.Object.FindObjectsByType<HalfMonthPlanPlayTest>(FindObjectsInactive.Exclude, FindObjectsSortMode.None).FirstOrDefault(item => item.gameObject.activeInHierarchy && item.LifeRunState != null);
            var status = new Status {
                utc = DateTime.UtcNow.ToString("o"), stage = SessionState.GetString(Prefix + "Stage", ""), project = Normal(Path.GetDirectoryName(Application.dataPath)),
                company = Application.companyName, product = Application.productName, persistentDataPath = Application.persistentDataPath,
                entryRoute = SessionState.GetString(Prefix + "Route", ""), fixture = SessionState.GetString(Prefix + "Fixture", ""),
                activeScene = SceneManager.GetActiveScene().path, playing = EditorApplication.isPlaying, compiling = EditorApplication.isCompiling,
                applicationFocused = Application.isFocused, focusedWindow = EditorWindow.focusedWindow == null ? "" : EditorWindow.focusedWindow.GetType().FullName,
                gameViewFocused = EditorWindow.focusedWindow != null && EditorWindow.focusedWindow.GetType().Name == "GameView",
                width = Screen.width, height = Screen.height, requestedWidth = Width, requestedHeight = Height,
                viewportMatches = Screen.width == Width && Screen.height == Height, frame = Time.frameCount,
                pendingCommand = pending?.cmdid ?? SessionState.GetString(Prefix + "Pending", ""), lastCommand = SessionState.GetString(Prefix + "Last", ""),
                pointerMethod = pointerMode, errors = new List<string>(errors), hostScreen = ui == null ? "" : ui.CurrentScreen.ToString(),
                drawCount = ui?.DrawCount ?? 0, saveBlocked = ui?.IsSaveBlocked ?? false, hostFeedback = ui?.Feedback ?? "",
                hostVisitReady = ui?.IsVisitReady ?? false, hostVisitPresentation = ui?.IsVisitPresentation ?? false, hostTransitioning = ui?.IsScreenTransitioning ?? false,
                memory = Summarize(ui?.LifeRunState, "live host state")
            };
#if ENABLE_INPUT_SYSTEM
            status.rawMouseAvailable = true;
#endif
            foreach (var button in UnityEngine.Object.FindObjectsByType<Button>(FindObjectsInactive.Exclude, FindObjectsSortMode.None)) {
                if (!button.IsActive()) continue;
                status.buttons.Add(Item(button.transform, "Button", ButtonText(button), button.IsInteractable(), button.targetGraphic != null && button.targetGraphic.raycastTarget));
            }
            foreach (var text in UnityEngine.Object.FindObjectsByType<Text>(FindObjectsInactive.Exclude, FindObjectsSortMode.None)) {
                if (!text.isActiveAndEnabled || string.IsNullOrEmpty(text.text)) continue;
                status.texts.Add(Item(text.transform, "Text", text.text, false, text.raycastTarget));
            }
            status.ownedPid=System.Diagnostics.Process.GetCurrentProcess().Id;status.foregroundPid=ForegroundPid();status.ownsForeground=status.ownedPid==status.foregroundPid;
            status.flowScreen=UnityEngine.Object.FindAnyObjectByType<FlowSceneController>()?.screen.ToString()??"";
            var prologue=UnityEngine.Object.FindObjectsByType<PrologueScreenView>(FindObjectsInactive.Exclude,FindObjectsSortMode.None).FirstOrDefault(p=>p.PageCount>0);status.prologuePage=prologue?.PageIndex??-1;status.prologueReading=prologue?.ReadingIndex??-1;status.prologueComplete=prologue?.TextComplete??false;status.prologueTransitioning=prologue?.IsPageTransitioning??false;
            if (ui != null) {
                status.chiefNode=ReadPrivate<string>(ui,"chiefNodeId");status.chiefLine=ReadPrivate<int>(ui,"chiefLine");status.dialogueSnapshot=ReadPrivate<string>(ui,"CurrentDialoguePointerSnapshot");status.dialogueComplete=ReadPrivate<bool>(ui,"IsVisitTextComplete");status.guideMode=ui.ChiefActiveGuideModeId;status.guideSlot=ui.ChiefGuideSlotIndex;status.slot0Locked=ui.IsChiefGuidedSlotLocked(0);status.slot1Locked=ui.IsChiefGuidedSlotLocked(1);
                status.questDetailOpen=ui.IsTrustQuestDetailOpen;status.selectedQuestId=ui.SelectedTrustQuestId;status.activityCardTextFits=ui.ActivityCardTextFits;status.hostPageLabels.AddRange(ui.LastPageLabels); status.hostResultLabels.AddRange(ui.LastActivityResultLabels);
                foreach (var rect in ui.LastEssentialUiRects) status.hostEssentialRects.Add(new Area(rect));
            }
            foreach (var graphic in UnityEngine.Object.FindObjectsByType<Image>(FindObjectsInactive.Exclude, FindObjectsSortMode.None)) {
                if (!graphic.isActiveAndEnabled) continue;
                var item = Item(graphic.transform, "Image", "", false, graphic.raycastTarget);
                item.color = ColorUtility.ToHtmlStringRGBA(graphic.color);
                item.sprite = graphic.sprite == null ? "" : graphic.sprite.name;
                status.images.Add(item);
            }
            if (ui != null) {
                status.dialogueTextComplete = ui.IsVisitTextComplete;
                status.dialogueInteractionReady = ReadPrivate<bool>(ui, "IsDialogueInteractionReady");
                status.shouldPresentTrustNotice = ReadPrivate<bool>(ui, "ShouldPresentTrustNotice");
                status.fullDialogueText = ReadPrivate<string>(ui, "FullVisitText") ?? "";
                status.chiefOnboardingPending = ui.IsChiefOnboardingPending;
                status.chiefFirstGuidePending = ui.IsChiefFirstGuidePending;
            }
            status.explorationCombat = SummarizeCombatView(ui);
            status.disk = ReadOwnDisk();
            // Observation only: capture one actual rendered thank-you popup. No input/state/timer edits.
            if (status.playing && status.viewportMatches && status.texts.Any(t=>t.visible && t.text.Contains("데모를 플레이") && t.text.Contains("감사")) && !SessionState.GetBool(Prefix+"ThanksObserved",false)) {
                SessionState.SetBool(Prefix+"ThanksObserved",true);
                string capture=Path.Combine(Folder,"screenshots","900_actual_thanks_observed.png");Directory.CreateDirectory(Path.GetDirectoryName(capture));
                Need(!File.Exists(capture),"Preserve the previous observational PNG.");
                ScreenCapture.CaptureScreenshot(capture);
                Atomic(Path.Combine(Folder,"thanks_observation_request.json"),JsonUtility.ToJson(status,true));
            }
            Atomic(Path.Combine(Folder, "status.json"), JsonUtility.ToJson(status, true));
        }
        static StateView ReadOwnDisk()
        {
            var view = new StateView { source = "owned QA disk", path = OwnSave };
            if (string.IsNullOrEmpty(OwnSave)) return view;
            try {
                RequireOwnSave(OwnSave);
                if (!File.Exists(OwnSave)) return view;
                byte[] bytes = File.ReadAllBytes(OwnSave); view.sha256 = Hash(bytes); view.available = true;
                if (!RunStateJsonSerializer.TryDeserialize(Encoding.UTF8.GetString(bytes), out var run)) { view.error = "Own save did not deserialize."; return view; }
                view = Summarize(run, "owned QA disk"); view.path = OwnSave; view.sha256 = Hash(bytes);
            } catch (Exception exception) { view.error = exception.Message; }
            return view;
        }
        static StateView Summarize(RunState run, string source)
        {
            var view = new StateView { source = source };
            if (run == null) return view;
            view.available = true; view.valid = run.SaveVersion == RunState.CurrentSaveVersion && run.ValidateProgressionProfile(); view.saveVersion = run.SaveVersion;
            foreach(var d in TrustQuestDefinitions.All)view.questSummary.Add(d.QuestId+"|available="+run.TrustQuests.IsAvailable(d.QuestId)+"|complete="+(run.TrustQuests.FindCompletion(d.QuestId)!=null)+"|stars="+run.TrustQuests.GetTrustStars(d.NpcId));foreach(var m in run.TrustQuests.Materials)view.materialSummary.Add(m.ResourceId+"="+m.Quantity);view.profileId=run.ProgressionProfileId;view.profileHash=run.ProgressionDefinitionHash;view.runId = run.RunId; view.runSeed = run.RunSeed; view.halfMonth = run.HalfMonthIndex; view.gold = run.PlayerState.Gold; view.fatigue = run.PlayerState.Fatigue;
            view.familiarity = run.RelationStates.GetFamiliarityOrDefault(TrustQuestService.GaiusNpcId);
            var trust = run.TrustQuests;
            view.stars = trust.GetTrustStars(TrustQuestService.GaiusNpcId); view.grass = trust.GetQuantity(TrustQuestService.SoftDryGrassId);
            view.completed = trust.IsGaiusCompleted; view.arrival = trust.GaiusArrival != null; view.pendingArrival = trust.HasPendingArrivalNotice;
            view.tracked = trust.IsGaiusTracked; view.lessonUnlocked = trust.IsBasicLessonUnlocked(TrustQuestService.GaiusNpcId);
            view.inventoryRevision = trust.InventoryRevision; view.arrivals = trust.Arrivals.Count; view.completions = trust.Completions.Count;
            view.pickups = trust.Pickups.Count; view.affinityReceipts = trust.AffinityGains.Count;
            view.pendingAffinityDelta = trust.NextPendingAffinityGain?.ActualDelta ?? 0;
            view.completionId = trust.GaiusCompletion?.CompletionId ?? "";
            view.firstVisitHistory = run.RoutineDialogue.Completed.Count;
            view.nextSlot = run.LifeProgress?.Settlement?.NextSlotIndex ?? -1;
            var exploration = run.ExplorationProgress;
            if (exploration != null && exploration.HasPayload) {
                view.explorationPhase = exploration.Phase.ToString(); view.elapsedHours = exploration.ElapsedHours; view.totalHours = exploration.TotalHours;
                view.movedTiles = exploration.MovedTiles; view.margin = exploration.CurrentMargin; view.camps = exploration.CampCount;
                view.collectedGrass = exploration.CollectedGrassTotal; view.awardedXp = exploration.AwardedXp; view.lastExplorationEvent = exploration.LastEventText;
            }
            return view;
        }
        static UiItem Item(Transform transform, string kind, string text, bool interactable, bool raycast)
        {
            var rect = transform as RectTransform;
            var corners = new Vector3[4]; if (rect != null) rect.GetWorldCorners(corners);
            var parent = transform.parent as RectTransform;
            var item = new UiItem { name = transform.name, path = Hierarchy(transform), kind = kind, text = text,
                interactable = interactable, raycastTarget = raycast, visible = Visible(transform), alpha = Alpha(transform),
                rectTransformRect = new Area(rect == null ? default : rect.rect),
                canvasScaleFactor = transform.GetComponentInParent<Canvas>()?.scaleFactor ?? 1,
                screenRect = new Area(rect == null ? default : ScreenRect(rect)),
                parentPath = parent == null ? "" : Hierarchy(parent),
                parentScreenRect = new Area(parent == null ? default : ScreenRect(parent)),
                hasRectMask = transform.GetComponentInParent<RectMask2D>() != null,
                worldRect = new Area(new Rect(corners[0].x, corners[0].y, corners[2].x - corners[0].x, corners[2].y - corners[0].y)) };
            var label = transform.GetComponent<Text>();
            if (label != null) {
                item.fontName = label.font == null ? "" : label.font.name;
                item.fontSize = label.fontSize; item.fontStyle = label.fontStyle.ToString();
                item.alignment = label.alignment.ToString(); item.lineSpacing = label.lineSpacing;
                item.horizontalOverflow = label.horizontalOverflow.ToString(); item.verticalOverflow = label.verticalOverflow.ToString();
                item.color = ColorUtility.ToHtmlStringRGBA(label.color);
                item.preferredWidth = label.preferredWidth; item.preferredHeight = label.preferredHeight;
                item.preferredHeightFits = rect == null || label.preferredHeight <= rect.rect.height + 1;
                // cachedTextGenerator is the already-generated Text geometry, not a text-length estimate.
                var vertices = label.cachedTextGenerator.verts;
                item.geometryVertices = Math.Max(0, vertices.Count - 4);
                bool found = false; Vector2 min = default, max = default;
                float units = label.pixelsPerUnit;
                for (int n = 0; n < vertices.Count - 4; n++) {
                    Vector2 p = vertices[n].position / units;
                    if (!found) { min = max = p; found = true; }
                    else { min = Vector2.Min(min, p); max = Vector2.Max(max, p); }
                }
                Rect geometry = found ? new Rect(min, max - min) : default;
                item.textGeometryRect = new Area(geometry);
                Rect limits = rect == null ? default : rect.rect;
                item.textGeometryFits = !found || rect == null ||
                    geometry.xMin >= limits.xMin - 2 && geometry.xMax <= limits.xMax + 2 &&
                    geometry.yMin >= limits.yMin - 2 && geometry.yMax <= limits.yMax + 2;
            }
            return item;
        }
        static T ReadPrivate<T>(object owner, string name)
        {
            if (owner == null) return default;
            var type = owner.GetType();
            var property = type.GetProperty(name, Instance);
            if (property != null) return (T)property.GetValue(owner);
            var field = type.GetField(name, Instance);
            if (field != null) return (T)field.GetValue(owner);
            var method = type.GetMethod(name, Instance, null, Type.EmptyTypes, null);
            return method == null ? default : (T)method.Invoke(owner, null);
        }
        static CombatView SummarizeCombatView(HalfMonthPlanPlayTest host)
        {
            var result = new CombatView();
            try {
                // Read-only presentation snapshots. No decision/advance/restore/checkpoint callback is invoked.
                object view = ReadPrivate<object>(host, "ExplorationCombatView");
                if (view == null) return result;
                result.available = true;
                result.isExplorationPresentation = ReadPrivate<bool>(view, "IsExplorationPresentation");
                result.inputBlocked = ReadPrivate<bool>(view, "IsCombatInputBlocked");
                result.showingOutcome = ReadPrivate<bool>(view, "ShowingOutcome");
                result.autoEndDemoAfterSeven = ReadPrivate<bool>(view, "AutoEndDemoAfterSeven");
                result.guideActive = ReadPrivate<bool>(view, "IsCombatGuideActive");
                result.showingIntro = ReadPrivate<bool>(view, "ShowingIntro");
                result.historyOpen = ReadPrivate<bool>(view, "HistoryOpen");
                result.animating = ReadPrivate<bool>(view, "IsCombatAnimating");
                result.resultPending = ReadPrivate<bool>(view, "ResultPending");
                result.textFits = ReadPrivate<bool>(view, "PresentationTextFits");
                result.cardTextFits = ReadPrivate<bool>(view, "CardTextFits");
                result.drawCount = ReadPrivate<int>(view, "DrawCount");
                result.renderedCardCount = ReadPrivate<int>(view, "RenderedCardCount");
                result.selectedCardIndex = ReadPrivate<int>(view, "SelectedCardIndex");
                result.hoveredCardIndex = ReadPrivate<int>(view, "HoveredCardIndex");
                result.guideStep = ReadPrivate<int>(view, "CombatGuideStep");
                result.entryElapsed = ReadPrivate<float>(view, "CombatEntryElapsed");
                result.reactionElapsed = ReadPrivate<float>(view, "CombatReactionElapsed");
                result.displayedComposure = ReadPrivate<float>(view, "DisplayedComposure");
                result.displayedEnemyVigor = ReadPrivate<float>(view, "DisplayedEnemyVigor");
                result.confirmRect = new Area(ReadPrivate<Rect>(view, "ConfirmButtonRect"));
                result.advanceRect = new Area(ReadPrivate<Rect>(view, "AdvanceButtonRect"));
                var sprite = ReadPrivate<UnityEngine.Object>(view, "PresentedBattleBackground");
                result.presentedBackground = sprite == null ? "" : sprite.name;
                var labels = ReadPrivate<IEnumerable<string>>(view, "LastPageLabels");
                if (labels != null) result.labels.AddRange(labels);
                var essential = ReadPrivate<IEnumerable<Rect>>(view, "LastEssentialUiRects");
                if (essential != null) foreach (Rect rect in essential) result.essentialRects.Add(new Area(rect));
                var cards = ReadPrivate<IEnumerable<Rect>>(view, "LastCardRects");
                if (cards != null) foreach (Rect rect in cards) result.cardRects.Add(new Area(rect));
                var session = ReadPrivate<MemoryCombatSession>(view, "Session");
                if (session != null) {
                    var state = new CombatStateView {
                        available = true, awaitingAdvance = session.AwaitingAdvance, finished = session.IsFinished,
                        usesAxisSelection = session.UsesAxisSelection, turn = session.TurnIndex,
                        completedTurns = session.CompletedTurnCount, composure = session.Composure, enemyVigor = session.EnemyVigor,
                        initialComposure = session.InitialComposure, initialVigor = session.InitialVigor, threat = session.EnemyThreatTotal,
                        baseExecution = session.BaseValues.Execution, baseInsight = session.BaseValues.Insight, baseConnection = session.BaseValues.Connection,
                        outcome = session.Outcome.ToString(), actionAxis = session.CurrentAction.Axis.ToString(),
                        actionTitle = session.CurrentAction.Title, actionDescription = session.CurrentAction.Description
                    };
                    for (int n = 0; n < session.Cards.Count; n++) state.cardUsed.Add(session.IsCardUsed(n));
                    var receipt = session.LastReceipt;
                    if (receipt != null) {
                        state.lastPlayerAxis = (int)receipt.PlayerAxis; state.lastEnemyAxis = (int)receipt.Axis;
                        state.lastMatchingAxis = receipt.IsMatchingAxis; state.lastDifference = receipt.Difference;
                        state.lastComposureLost = receipt.ComposureLost; state.lastEnemyVigorLost = receipt.EnemyVigorLost;
                    }
                    result.session = state;
                }
            } catch (Exception exception) { result.error = exception.GetType().Name + ": " + exception.Message; }
            return result;
        }
        static Rect ScreenRect(RectTransform rect)
        {
            var canvas = rect.GetComponentInParent<Canvas>();
            Camera camera = canvas == null || canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
            var corners = new Vector3[4]; rect.GetWorldCorners(corners);
            Vector2 a = RectTransformUtility.WorldToScreenPoint(camera, corners[0]), b = RectTransformUtility.WorldToScreenPoint(camera, corners[2]);
            return new Rect(a.x, Screen.height - b.y, b.x - a.x, b.y - a.y);
        }
        static float Alpha(Transform transform)
        {
            float alpha = 1;
            foreach (var group in transform.GetComponentsInParent<CanvasGroup>()) alpha *= group.alpha;
            return alpha;
        }
        static bool Visible(Transform transform) => transform.gameObject.activeInHierarchy && Alpha(transform) > .001f;
        static string ButtonText(Button button) => string.Join("\n", button.GetComponentsInChildren<Text>(false).Select(text => text.text));
        static string Hierarchy(Transform transform)
        {
            var parts = new List<string>(); for (var node = transform; node != null; node = node.parent) parts.Add(node.name);
            parts.Reverse(); return transform.gameObject.scene.name + ":/" + string.Join("/", parts);
        }
        static void ShowGameView()
        {
            var assembly = typeof(Editor).Assembly;
            Type sizesType = assembly.GetType("UnityEditor.GameViewSizes");
            Need(sizesType != null, "GameViewSizes is unavailable.");
            object sizes = typeof(ScriptableSingleton<>).MakeGenericType(sizesType).GetProperty("instance").GetValue(null);
            object group = sizesType.GetMethod("GetGroup").Invoke(sizes, new object[] { 0 });
            int count = (int)group.GetType().GetMethod("GetTotalCount").Invoke(group, null), selected = -1;
            for (int i = 0; i < count; i++) {
                object size = group.GetType().GetMethod("GetGameViewSize").Invoke(group, new object[] { i });
                if (Convert.ToInt32(size.GetType().GetProperty("sizeType").GetValue(size)) == 1 && (int)size.GetType().GetProperty("width").GetValue(size) == Width && (int)size.GetType().GetProperty("height").GetValue(size) == Height) { selected = i; break; }
            }
            if (selected < 0) {
                object size = Activator.CreateInstance(assembly.GetType("UnityEditor.GameViewSize"), new object[] {
                    Enum.ToObject(assembly.GetType("UnityEditor.GameViewSizeType"), 1), Width, Height, "Trust Visual " + Width + "x" + Height });
                group.GetType().GetMethod("AddCustomSize").Invoke(group, new[] { size }); selected = count;
            }
            gameView = EditorWindow.GetWindow(assembly.GetType("UnityEditor.GameView"));
            gameView.GetType().GetProperty("selectedSizeIndex", Instance).SetValue(gameView, selected);
            gameView.Show(); gameView.Focus(); gameView.position = new Rect(60, 40, Width + 24, Height + 64);
            gameView.GetType().GetProperty("selectedSizeIndex", Instance).SetValue(gameView, selected); gameView.Repaint();
        }
        static void FinishQuit()
        {
            string previous = SessionState.GetString(Prefix + "PreviousStart", "");
            EditorSceneManager.playModeStartScene = string.IsNullOrEmpty(previous) ? null : AssetDatabase.LoadAssetAtPath<SceneAsset>(previous);
            RemoveMouse(); SessionState.SetBool(Prefix + "Active", false);
            SessionState.SetBool(Prefix + "Quit", false); SessionState.SetString(Prefix + "Stage", "quit");
            WriteStatus(); EditorApplication.Exit(0);
        }
        static void RemoveMouse()
        {
#if ENABLE_INPUT_SYSTEM
            if (virtualMouse != null) { InputSystem.RemoveDevice(virtualMouse); virtualMouse = null; }
#endif
        }
        static void OnLog(string message, string stack, LogType type)
        {
            if (!Active || type != LogType.Error && type != LogType.Exception && type != LogType.Assert) return;
            if (errors.Count == 20) errors.RemoveAt(0); errors.Add(message);
        }
        static void RequireClone() => Need(Normal(Path.GetDirectoryName(Application.dataPath)).Equals(Clone, StringComparison.OrdinalIgnoreCase), "Only the owned TrustQuest audit clone may run this harness.");
        static void RequireOwnSave(string path)
        {
            Need(Application.companyName == Company && Application.productName == Product, "Visual save identity changed.");
            string expected = Normal(Path.Combine(Application.persistentDataPath, RunStateFileStore.DebugFolderName, FlowSceneController.SaveFile));
            Need(Normal(path) == expected && Normal(Application.persistentDataPath).EndsWith("/" + Company + "/" + Product, StringComparison.OrdinalIgnoreCase), "Save escaped the owned visual namespace.");
        }
        static void RequireSize(int width, int height) => Need(width == 1280 && height == 720 || width == 1920 && height == 1080, "Supported viewports: 1280x720 or 1920x1080.");
        static void RequirePoint(Vector2 point) => Need(point.x >= 0 && point.y >= 0 && point.x < Screen.width && point.y < Screen.height, "Point is outside the rendered viewport.");
        static string Normal(string path) => Path.GetFullPath(path).Replace('\\', '/').TrimEnd('/');
        static string Argument(string name, string fallback) { var args = Environment.GetCommandLineArgs(); int index = Array.IndexOf(args, name); return index >= 0 && index + 1 < args.Length ? args[index + 1] : fallback; }
        static int ParseInt(string value) { Need(int.TryParse(value, out int parsed), "Invalid integer argument."); return parsed; }
        static void Need(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); }
        static string Hash(byte[] bytes) { using (var sha = SHA256.Create()) return BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-", "").ToLowerInvariant(); }
        static string ReadSeenLedger() { string path = Path.Combine(Folder, "executed-command-ids.txt"); return File.Exists(path) ? File.ReadAllText(path) : ""; }
        static void Atomic(string path, string content)
        {
            Need(Normal(path).StartsWith(Folder + "/", StringComparison.OrdinalIgnoreCase), "Control output escaped the owned folder.");
            Directory.CreateDirectory(Path.GetDirectoryName(path)); string temporary = path + ".tmp";
            using (var stream = new FileStream(temporary, FileMode.Create, FileAccess.Write, FileShare.None)) {
                byte[] bytes = new UTF8Encoding(false).GetBytes(content); stream.Write(bytes, 0, bytes.Length); stream.Flush(true);
            }
            if (File.Exists(path)) File.Replace(temporary, path, null); else File.Move(temporary, path);
        }
    }
}
#endif
