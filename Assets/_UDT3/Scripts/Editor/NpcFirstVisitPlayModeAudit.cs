#if UNITY_EDITOR
using System;
using System.Collections.Generic;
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

namespace UDT3.EditorTools
{
    /// <summary>Actual first-visit rendering for all 13 NPCs. Runs only in the disposable audit project.</summary>
    [InitializeOnLoad]
    public static class NpcFirstVisitPlayModeAudit
    {
        private const string Prefix = "UDT3.NpcFirstVisitPlayAudit.";
        private static readonly int[] Widths = { 1100, 800 }, Heights = { 799, 480 };
        private static bool Active => SessionState.GetBool(Prefix + "Active", false);
        private static int Stage => Int("Stage");
        private static int Phase => Int("Phase");
        private static int Fixture => Int("Fixture");
        private static int Profile => Int("Profile");
        private static Oracle Expected => Oracles[Fixture];
        private static double Elapsed => EditorApplication.timeSinceStartup - SessionState.GetFloat(Prefix + "StageStart", 0);
        private static string LifePath => Path.Combine(Application.persistentDataPath, RunStateFileStore.DebugFolderName, NpcFirstVisitPlayTestMenu.SaveFileName);
        private static string ProtectedPath(int index) => index == 0 ? RunStateFileStore.GetDebugSavePath() :
            Path.Combine(Application.persistentDataPath, RunStateFileStore.DebugFolderName,
                index == 1 ? "life_slot0.json" : index == 2 ? "gaius_first_visit_slot0.json" : NpcFirstVisitPlayTestMenu.SaveFileName);
        static NpcFirstVisitPlayModeAudit() { if (Active) Attach(); }

        // Graphics required; no -quit. Requires -npcFirstVisitScreenshots <absolute fresh directory>.
        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated();
            Check(!EditorApplication.isPlayingOrWillChangePlaymode && !Active && SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null,
                "NPC first-visit Play audit requires edit mode and graphics.");
            Check(Array.IndexOf(Environment.GetCommandLineArgs(), "-udtLifeMemoryAudit") < 0, "Disk persistence must be enabled.");
            string folder = Argument("-npcFirstVisitScreenshots");
            Check(!string.IsNullOrEmpty(folder) && Path.IsPathRooted(folder), "Provide an absolute NPC first-visit screenshot directory.");
            Put("ScreenshotDirectory", Path.GetFullPath(folder));
            Put("OriginalStartScene", AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene));
            Put("Error", ""); Put("CaptureToken", "");
            foreach (string key in new[] { "Fixture", "Profile", "Phase", "Line", "Entries", "Captures", "RenderedLines", "Calendars" }) Set(key, 0);
            for (int file = 0; file < 4; file++)
            {
                Put("Original" + file, RoutineDialogueAudit.Fingerprint(ProtectedPath(file)));
                for (int part = 0; part < 3; part++) Backup(file, part);
            }
            SessionState.SetBool(Prefix + "Active", true);
            SessionState.SetFloat(Prefix + "Deadline", (float)EditorApplication.timeSinceStartup + 600);
            Attach();
            try { Prepare(); SetStage(10); EditorApplication.delayCall += Enter; }
            catch (Exception exception) { Fail(exception.Message); }
        }

        private static void Attach()
        {
            EditorApplication.update -= Tick; EditorApplication.update += Tick;
            EditorApplication.playModeStateChanged -= OnPlay; EditorApplication.playModeStateChanged += OnPlay;
            Application.logMessageReceived -= CaptureLog; Application.logMessageReceived += CaptureLog;
        }

        private static void Prepare()
        {
            var cards = AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
            var dates = AssetDatabase.LoadAssetAtPath<LifeCalendarDefinition>("Assets/_UDT3/Data/System/LifeCalendar.asset");
            var resources = AssetDatabase.LoadAssetAtPath<LifeResourceDefinition>("Assets/_UDT3/Data/System/LifeResources_Prototype.asset");
            Check(cards != null && dates != null && resources != null, "Fixture assets missing.");
            PlayerState player = PlayerState.CreateLifeInitialState(60); player.SetPlayerName("테스트");
            var life = new HalfMonthXpProgression(dates.CreateCalendar(), player, cards.IsKnownActivity,
                id => { var card = cards.FindCard(id); return card == null ? null : new ActivityGrowthInput(id, card.PrimaryStatId.Value, card.PrimaryXp); },
                StatXpOverflowPolicy.RequireDecision, resources.CreatePolicy(), id => resources.Resolve(cards, id));
            // Repeated visits must not replay the first conversation. The last visit must return to the calendar.
            string visit = "ACT_VISIT_" + Expected.Role;
            string[] plan = { visit, visit, "ACT_REST_HOME", visit };
            for (int i = 0; i < plan.Length; i++) Check(life.Plan.TrySetSlot(i, plan[i], out _), "Fixture slot failed.");
            Check(life.TryConfirmPlan(out _) && life.TryApplySlot(life.Plan, 0, out _, out _), "Fixture receipt failed.");
            RunState state = RunState.CreateDebugInitialState("EV_CORE_C01", "N_C01_OPEN_00", player);
            state.SetLifeProgress(life.CaptureState(), 0, false);
            Check(RunStateFileStore.TrySave(state, LifePath, out _), "Could not save independent NPC fixture.");
            Put("InitialPlayer", JsonUtility.ToJson(player)); Put("InitialRelations", JsonUtility.ToJson(state.RelationStates));
            Set("Phase", 0); Set("Profile", 0); Set("Line", 0);
        }

        private static void Enter()
        {
            if (!Active) return;
            try { ShowGameView(); NpcFirstVisitPlayTestMenu.StartTest(); }
            catch (Exception exception) { Fail(exception.Message); }
        }
        private static void OnPlay(PlayModeStateChange state)
        {
            if (!Active || state != PlayModeStateChange.EnteredPlayMode) return;
            Set("Entries", Int("Entries") + 1); SetStage(11); Set("WaitDraw", 0); Set("WaitFrame", 0); ShowGameView();
        }

        private static void Tick()
        {
            if (!Active) return;
            try
            {
                if (Stage == 99) { if (!EditorApplication.isPlayingOrWillChangePlaymode || Elapsed > 12) Finish(false); return; }
                Check(EditorApplication.timeSinceStartup < SessionState.GetFloat(Prefix + "Deadline", 0), "13 NPC Play audit timed out.");
                Check(Get("Error") == "", Get("Error"));
                if (Stage == 12)
                {
                    if (EditorApplication.isPlayingOrWillChangePlaymode || Elapsed < .5) return;
                    if (Fixture == Oracles.Length - 1) { Finish(true); return; }
                    Set("Fixture", Fixture + 1); Prepare(); SetStage(10); EditorApplication.delayCall += Enter; return;
                }
                if (Stage != 11 || !EditorApplication.isPlaying || Elapsed < .35) return;
                var ui = UnityEngine.Object.FindAnyObjectByType<HalfMonthPlanPlayTest>(FindObjectsInactive.Include);
                Check(ui != null && ui.Progression != null && ui.PersistenceEnabled && ui.LifeSavePath == LifePath, "Independent NPC life host is missing.");
                if (!RepaintReady(ui)) return;
                Check(!ui.IsSaveBlocked, "Dialogue checkpoint is blocked: " + ui.Feedback);
                if (ui.IsVisitPurchaseOpen) { Check(ui.CloseVisitPurchaseMenu(), "Leave optional book shop without purchase failed."); Mark(ui); return; }
                if (Phase == 4) { Tail(ui); return; }
                if (!ui.IsVisitReady || ui.IsScreenTransitioning) return;
                RoutineDialogueSession dialogue = ui.RoutineDialogue;
                Check(dialogue != null && dialogue.Definition.SceneId == "DLG_" + Expected.Role + "_FIRST_VISIT" &&
                    dialogue.Definition.NpcId == "NPC_" + Expected.Role, "Wrong NPC first conversation selected.");
                Check(ui.IsVisitPresentation && ui.LastResultPanelRects.Count == 0 && ui.LastResourceHeaderRects.Count == 0 &&
                    ui.LastActivityMediaRect.width == Screen.width && ui.LastActivityMediaRect.height == Screen.height,
                    "Visit must render as a separate fullscreen scene.");
                Bounds(ui);
                if (Phase == 0)
                {
                    NoCompletion(ui);
                    Check(!ui.AdvanceActivity() && !ui.StartNextPlan() && !ui.ContinueAfterResults(), "Pending conversation was bypassed.");
                    if (Int("Line") < Expected.Open.Length)
                    { RenderedLine(ui, Expected.Open[Int("Line")]); Set("Line", Int("Line") + 1); Check(ui.AdvanceRoutineDialogue(), "Opening advance failed."); Mark(ui); return; }
                    Check(dialogue.CurrentNode.Kind == "Choice", "Opening did not lead to the authored choice.");
                    Set("Phase", 1); Mark(ui); return;
                }
                if (Phase == 1)
                {
                    Check(dialogue.CurrentNode.Kind == "Choice" && dialogue.Choices.Count == 3, "Three approved choice buttons missing.");
                    for (int i = 0; i < 3; i++) Check(Contains(ui.LastActivityResultLabels, Expected.Choices[i]), "Approved choice text did not render: " + Expected.Choices[i]);
                    ChoiceLayout(ui);
                    if (!CaptureOnce("npc-" + Fixture.ToString("00") + "-" + Expected.Role + "-choices-" + Widths[Profile] + "x" + Heights[Profile])) return;
                    if (Profile == 0) { Set("Profile", 1); ShowGameView(); Mark(ui); return; }
                    Check(ui.ChooseRoutineDialogueOption(Expected.ChoiceId), "Selected branch checkpoint failed.");
                    Check(!ui.ChooseRoutineDialogueOption(Expected.ChoiceId), "Stale choice command was accepted twice.");
                    Set("Line", 0); Set("Phase", 2); Mark(ui); return;
                }
                if (Phase == 2)
                {
                    NoCompletion(ui);
                    string[] expected = Expected.ReplyAndClose;
                    RenderedLine(ui, expected[Int("Line")]);
                    if (Int("Line") == expected.Length - 1)
                    {
                        Check(dialogue.CanComplete, "Last source line did not reach completion boundary.");
                        if (!CaptureOnce("npc-" + Fixture.ToString("00") + "-" + Expected.Role + "-last-line-800x480")) return;
                        Set("Phase", 3); Mark(ui); return;
                    }
                    Check(!dialogue.CanComplete, "Conversation became complete before the last source line.");
                    Set("Line", Int("Line") + 1); Check(ui.AdvanceRoutineDialogue(), "Authored reply advance failed."); Mark(ui); return;
                }
                if (Phase == 3)
                {
                    NoCompletion(ui);
                    Check(ui.PresentedActivityResultText == Expected.ReplyAndClose[Expected.ReplyAndClose.Length - 1], "Final line was not visible until the user's next action.");
                    Check(ui.AdvanceRoutineDialogue() && !ui.AdvanceRoutineDialogue(), "Final completion accepted a duplicate exit.");
                    Check(ui.LifeRunState.RoutineDialogue.Completed.Count == 1 &&
                        ui.LifeRunState.RoutineDialogue.Completed[0].ChoiceId == Expected.ChoiceId &&
                        ui.LifeRunState.MemoryState.ContainsGlobalTag(RoutineDialogueAudit.Tag) && ui.IsActivityAvailable("ACT_TRAIN_SELF_EMPATHY_BASIC"),
                        "Actual conversation completion/choice/tag was not committed exactly once.");
                    Check(JsonUtility.ToJson(ui.Player) == Get("InitialPlayer") && JsonUtility.ToJson(ui.LifeRunState.RelationStates) == Get("InitialRelations"),
                        "Conversation granted extra resources or changed Trust/Stage.");
                    Put("Completed", JsonUtility.ToJson(ui.LifeRunState.RoutineDialogue.Completed[0])); Set("Phase", 4); Mark(ui); return;
                }
                throw new InvalidOperationException("Unknown NPC audit phase.");
            }
            catch (Exception exception) { Fail(Expected.Role + " / phase " + Phase + ": " + exception.Message); }
        }

        private static void Tail(HalfMonthPlanPlayTest ui)
        {
            Check(ui.LifeRunState.RoutineDialogue.Completed.Count == 1 && JsonUtility.ToJson(ui.LifeRunState.RoutineDialogue.Completed[0]) == Get("Completed"),
                "Repeated visit changed or duplicated the first conversation.");
            if (ui.IsScreenTransitioning || ui.IsGrowthAnimationPlaying) return;
            if (ui.CurrentScreen == PlanScreen.Calendar)
            {
                Check(ui.HalfMonthOffset == 1 && !ui.HasPendingRoutineDialogue, "Last visit did not return to the next calendar.");
                for (int i = 0; i < 3; i++) Check(RoutineDialogueAudit.Fingerprint(ProtectedPath(i)) == Get("Original" + i), "Audit touched an unrelated save.");
                Set("Calendars", Int("Calendars") + 1); Debug.Log("[UDT3] NPC FIRST VISIT UI PASS | NPC:" + Expected.Role + " | FinalActivityToCalendar:PASS");
                SetStage(12); EditorApplication.isPlaying = false; return;
            }
            if (ui.IsVisitPresentation)
            {
                if (!ui.IsVisitReady || ui.RoutineDialogue?.IsComplete == true) return;
                Check(ui.RoutineDialogue == null && (ui.ResultActivitySlot == 1 || ui.ResultActivitySlot == 3), "Repeated first visit was replayed.");
                Check(ui.IsRoutineDialogueUnavailable && ui.VisitDialogueLineCount==0 && ui.PresentedActivityResultText=="지금은 나눌 수 있는 대화가 없어요.",
                    "Unconnected revisit presented an older prototype NPC quotation.");
                Check(ui.FinishVisitPresentation() && !ui.FinishVisitPresentation(), "Preview visit exit was duplicated.");
            }
            else
            { Check(ui.ResultActivitySlot == 2 && ui.Settlement.Receipts.Count == 3, "Conversation lost its scheduled rest activity."); Check(ui.AdvanceActivity(), "Rest did not lead to the final visit."); }
            Mark(ui);
        }

        private static void NoCompletion(HalfMonthPlanPlayTest ui) => Check(ui.LifeRunState.RoutineDialogue.Completed.Count == 0 &&
            !ui.LifeRunState.MemoryState.ContainsGlobalTag(RoutineDialogueAudit.Tag) && !ui.IsActivityAvailable("ACT_TRAIN_SELF_EMPATHY_BASIC"),
            "Unfinished source text granted a dialogue completion.");
        private static void RenderedLine(HalfMonthPlanPlayTest ui, string expected)
        {
            Check(ui.PresentedActivityResultText == expected && Contains(ui.LastActivityResultLabels, expected), "Displayed line differs from the independent approved-source oracle: " + expected);
            var current = ui.RoutineDialogue.CurrentLine;
            if (current.SpeakerKind == "Dialogue") Check(Contains(ui.LastPageLabels, current.SpeakerLabel), "Dialogue speaker label was not drawn.");
            Check(ui.LastBottomActionRects.Count == 1, "Expected one next button.");
            var rects = ui.LastEssentialUiRects; Check(rects.Count >= 2, "Text layout evidence missing.");
            Rect textRect = rects[rects.Count - 2];
            GUIStyle body = Style(ui, "body");
            var rendered = new GUIStyle(body) { font = ui.Typography.StoryFont, fontSize = 20, wordWrap = true };
            while (rendered.fontSize > 11 && rendered.CalcHeight(new GUIContent(expected), textRect.width) > textRect.height) rendered.fontSize--;
            Check(rendered.CalcHeight(new GUIContent(expected), textRect.width) <= textRect.height + 1, "Authored dialogue text clips inside its actual drawn rectangle.");
            Set("RenderedLines", Int("RenderedLines") + 1);
        }
        private static void ChoiceLayout(HalfMonthPlanPlayTest ui)
        {
            var rects = ui.LastEssentialUiRects; Check(rects.Count >= 3, "Choice layout evidence missing.");
            var style = new GUIStyle(Style(ui, "button")) { font = ui.Typography.ChoiceFont, fontSize = 14, wordWrap = true,
                alignment = TextAnchor.MiddleLeft, padding = new RectOffset(18, 18, 8, 8) };
            for (int i = 0; i < 3; i++)
            {
                Rect rect = rects[rects.Count - 3 + i];
                Check(style.CalcHeight(new GUIContent(Expected.Choices[i]), rect.width) <= rect.height + 1, "Approved choice text clips at " + Screen.width + "x" + Screen.height);
                if (i > 0) Check(rect.yMin >= rects[rects.Count - 4 + i].yMax, "Choice buttons overlap.");
            }
        }
        private static GUIStyle Style(HalfMonthPlanPlayTest ui, string field)
        { var style = typeof(HalfMonthPlanPlayTest).GetField(field, BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(ui) as GUIStyle; Check(style != null, "Actual UI style missing: " + field); return style; }
        private static bool Contains(IReadOnlyList<string> list, string text) { foreach (string item in list) if (item == text) return true; return false; }
        private static void Bounds(HalfMonthPlanPlayTest ui)
        { foreach (Rect rect in ui.LastEssentialUiRects) Check(rect.xMin >= -1 && rect.yMin >= -1 && rect.xMax <= Screen.width + 1 && rect.yMax <= Screen.height + 1, "Dialogue control escaped the viewport: " + rect); }
        private static void Mark(HalfMonthPlanPlayTest ui) { Set("WaitDraw", ui.DrawCount); Set("WaitFrame", Time.frameCount); }
        private static bool RepaintReady(HalfMonthPlanPlayTest ui)
        {
            if (Math.Abs(Screen.width - Widths[Profile]) > 2 || Math.Abs(Screen.height - Heights[Profile]) > 2)
            { Check(EditorApplication.timeSinceStartup < SessionState.GetFloat(Prefix + "ViewportDeadline", 0), "Requested GameView resize timed out."); return false; }
            return ui.DrawCount > Int("WaitDraw") && Time.frameCount >= Int("WaitFrame") + 2;
        }
        private static void ShowGameView()
        {
            SessionState.SetFloat(Prefix + "ViewportDeadline", (float)EditorApplication.timeSinceStartup + 12);
            Type type = typeof(UnityEditor.Editor).Assembly.GetType("UnityEditor.GameView"); Check(type != null, "GameView type missing.");
            EditorWindow window = EditorWindow.GetWindow(type); window.position = new Rect(80, 60, Widths[Profile], Heights[Profile] + 21);
            window.Show(); window.Focus(); window.Repaint();
        }
        private static bool CaptureOnce(string name)
        {
            if (Get("CaptureToken") == name && SessionState.GetBool(Prefix + "CaptureDone", false)) return true;
            string path = Path.Combine(Get("ScreenshotDirectory"), name + ".png");
            if (Get("CaptureToken") != name)
            {
                Directory.CreateDirectory(Get("ScreenshotDirectory")); Check(!File.Exists(path), "Use a fresh screenshot directory: " + name);
                Put("CaptureToken", name); SessionState.SetBool(Prefix + "CaptureDone", false);
                SessionState.SetFloat(Prefix + "CaptureStart", (float)EditorApplication.timeSinceStartup); ScreenCapture.CaptureScreenshot(path); return false;
            }
            Check(EditorApplication.timeSinceStartup - SessionState.GetFloat(Prefix + "CaptureStart", 0) < 15, "Screenshot timed out.");
            if (!File.Exists(path)) return false;
            byte[] bytes; try { bytes = File.ReadAllBytes(path); } catch (IOException) { return false; }
            if (bytes.Length < 32 || bytes[bytes.Length - 8] != 73 || bytes[bytes.Length - 7] != 69 || bytes[bytes.Length - 6] != 78 || bytes[bytes.Length - 5] != 68) return false;
            var png = new Texture2D(2, 2);
            try
            {
                Check(ImageConversion.LoadImage(png, bytes) && png.width == Screen.width && png.height == Screen.height, "Screenshot dimensions differ.");
                Color32[] pixels = png.GetPixels32(); int min = 765, max = 0;
                for (int i = 0; i < pixels.Length; i += Math.Max(1, pixels.Length / 5000)) { int sum = pixels[i].r + pixels[i].g + pixels[i].b; min = Math.Min(min, sum); max = Math.Max(max, sum); }
                Check(max - min > 60, "NPC screenshot is blank.");
            }
            finally { UnityEngine.Object.DestroyImmediate(png); }
            SessionState.SetBool(Prefix + "CaptureDone", true); Set("Captures", Int("Captures") + 1); return true;
        }
        private static void CaptureLog(string text, string stack, LogType type)
        { if (Active && (type == LogType.Error || type == LogType.Exception || type == LogType.Assert) && Get("Error") == "") Put("Error", text); }
        private static void Fail(string error) { if (Get("Error") == "") Put("Error", error); SetStage(99); if (EditorApplication.isPlayingOrWillChangePlaymode) EditorApplication.isPlaying = false; }
        private static void Finish(bool success)
        {
            string error = Get("Error"); SessionState.SetBool(Prefix + "Active", false);
            EditorApplication.update -= Tick; EditorApplication.playModeStateChanged -= OnPlay; Application.logMessageReceived -= CaptureLog;
            try
            {
                for (int file = 0; file < 4; file++) for (int part = 0; part < 3; part++) Restore(file, part);
                string scene = Get("OriginalStartScene"); EditorSceneManager.playModeStartScene = scene == "" ? null : AssetDatabase.LoadAssetAtPath<SceneAsset>(scene);
                for (int file = 0; file < 4; file++) Check(RoutineDialogueAudit.Fingerprint(ProtectedPath(file)) == Get("Original" + file), "Save backup was not restored exactly.");
                Check(!success || (Int("Entries") == 13 && Int("Calendars") == 13 && Int("Captures") == 39), "Required NPCs/viewports/final calendars were not all visited.");
            }
            catch (Exception exception) { success = false; error += " | Cleanup: " + exception.Message; }
            if (success) Debug.Log("[UDT3] NPC FIRST VISIT PLAY AUDIT PASS | NPCs:13 | PlayEntries:13 | SelectedBranches:13 | Viewports:1100x799,800x480 | Screenshots:39 | RenderedSourceLines:" +
                Int("RenderedLines") + " | FinalCalendars:13 | Completion:ONCE | SaveVersion:17 | CoreLifeGaiusNpcSaves:RESTORED");
            else Debug.LogError("[UDT3] NPC FIRST VISIT PLAY AUDIT FAIL | " + error);
            EditorApplication.Exit(success ? 0 : 1);
        }
        private static string BackupPath(int file, int part) => ProtectedPath(file) + (part == 0 ? "" : part == 1 ? ".tmp" : ".bak");
        private static void Backup(int file, int part)
        {
            string path = BackupPath(file, part), key = file + "." + part; Check(!Directory.Exists(path), "Unexpected directory at audit save path."); bool exists = File.Exists(path);
            SessionState.SetBool(Prefix + "Exists" + key, exists); Put("Bytes" + key, exists ? Convert.ToBase64String(File.ReadAllBytes(path)) : "");
            Put("Time" + key, exists ? File.GetLastWriteTimeUtc(path).Ticks.ToString() : "0");
        }
        private static void Restore(int file, int part)
        {
            string path = BackupPath(file, part), key = file + "." + part;
            if (!SessionState.GetBool(Prefix + "Exists" + key, false)) { if (File.Exists(path)) File.Delete(path); return; }
            Directory.CreateDirectory(Path.GetDirectoryName(path)); File.WriteAllBytes(path, Convert.FromBase64String(Get("Bytes" + key)));
            File.SetLastWriteTimeUtc(path, new DateTime(long.Parse(Get("Time" + key)), DateTimeKind.Utc));
        }
        private static void SetStage(int stage) { Set("Stage", stage); SessionState.SetFloat(Prefix + "StageStart", (float)EditorApplication.timeSinceStartup); }
        private static int Int(string key) => SessionState.GetInt(Prefix + key, 0);
        private static void Set(string key, int value) => SessionState.SetInt(Prefix + key, value);
        private static string Get(string key) => SessionState.GetString(Prefix + key, "");
        private static void Put(string key, string value) => SessionState.SetString(Prefix + key, value);
        private static string Argument(string name) { string[] args = Environment.GetCommandLineArgs(); for (int i = 0; i + 1 < args.Length; i++) if (args[i] == name) return args[i + 1]; return ""; }
        private static void Check(bool condition, string text) => RoutineDialogueAudit.Check(condition, text);

        private sealed class Oracle
        {
            internal string Role, ChoiceId;
            internal string[] Open, Choices, ReplyAndClose;
            internal Oracle(string role, string choice, string[] open, string[] choices, string[] replyAndClose)
            { Role = role; ChoiceId = choice; Open = open; Choices = choices; ReplyAndClose = replyAndClose; }
        }
        // Independent approved-source literals: source edition and provenance, not Resources JSON at runtime.
        // Twelve NPCs: audited original rows in first-visit-connections.json (sha256 843439551ac5c546fbae376a7b2fbe4f773f0052252d8744adf32e8a328782fd).
        // Gaius: Gaius_FirstVisit_Stage0_Dialogue_v1_0_LOCKED.txt, source section01 (sha256 160dbed286d2c6b4c6f24bdcdd3ed8b01ff6f8c86326bc1c6ffc607bc62f047a).
        private static readonly Oracle[] Oracles = {
            new Oracle("CHIEF", "CH_CHIEF_FIRST_VISIT_VILLAGE_WORK",
                new[] { "마을회관에 들어서자 한 주민이 이드로와 이야기를 마치고 자리에서 일어난다.", "그럼 말씀하신 대로 먼저 저쪽이랑 맞춰볼게요.", "그래. 안 맞으면 다시 와. 억지로 맞추지는 말고.", "주민이 나가고, 이드로가 비어진 의자를 본다.", "마침 하나 비었네.", "당신 쪽으로 의자를 살짝 밀어놓는다.", "급한 일 아니면 앉게.", "요즘 마을 돌아가는 건 어때 보이나?" },
                new[] { "다들 자기 할 일이 있는 것 같아요.", "촌장님은 평소에 무슨 일을 하세요?", "아직 잘 모르겠어요. 그냥 여기저기 다녀보고 있어요." },
                new[] { "다들 자기 할 일이 있는 것 같아요.", "그렇게 보였나?", "그럼 잘 보고 있네.", "누가 하나부터 열까지 챙겨야 겨우 굴러가는 마을이면 좀 곤란하지.", "각자 자기 일 하고, 필요할 때 손 보태는 게 제일 좋아.", "조금 더 다녀봐.", "누가 뭘 하는지만 말고, 어떻게 하는지도 슬슬 보일 거야.", "궁금한 게 생기면 또 오고.", "뒤에서 다음 주민이 회관 쪽으로 걸어오는 모습이 보인다.", "내 한가한 시간이 오래 가진 않는 모양이네." }),
            new Oracle("HERBALIST", "CH_HERBALIST_FIRST_VISIT_FRESH_HERBS",
                new[] { "문 가까이에 갓 채집해온 풀 몇 다발이 놓여 있다. 뵈뵈가 뿌리에 묻은 마른 흙을 가볍게 털어\n낸다.", "어서 와. 발밑 조심해. 오늘 들어온 게 아직 자리를 못 잡았어.", "뵈뵈가 잎 하나를 들어 상태를 보고 넓은 채반에 펼친다.", "다친 데가 있어서 왔니, 아니면 그냥 들른 거니?" },
                new[] { "“오늘은 이야기하러 왔어요.”", "“이 풀들은 방금 가져오신 거예요?”", "“구경해도 돼요?”" },
                new[] { "이 풀들은 방금 가져오신 거예요?", "응. 아침에 들어왔어.", "흙부터 털고, 상한 잎 골라내고, 그다음에 말릴 걸 나누는 중이야.", "뵈뵈가 풀을 한쪽으로 옮겨 사람이 지날 길을 만든다.", "아픈 날이 아니어도 와도 돼." }),
            new Oracle("GUARD", "CH_GUARD_FIRST_VISIT_PASSING",
                new[] { "브나야가 통로에서 걷어낸 안내판을 초소 벽에 기대놓는다. 당신이 통로 밖에서 인사한다.", "안녕하세요.", "안녕. 이쪽 길은 다시 지나가도 된다.", "초소에 볼일이 있으면 여기서 말해줘." },
                new[] { "저 안내판은 언제 세우는 거예요?", "길에서 이상한 걸 보면 여기에 말씀드리면 되나요?", "지금은 지나가는 중이에요." },
                new[] { "지금은 지나가는 중이에요.", "알겠다. 저쪽까지 열려 있어.", "길 가운데 세워둔 짐만 돌아가면 된다.", "브나야가 안내판을 통로에서 완전히 물리고, 지나가는 사람들이 길을 고를 수 있게 옆으로 선다." }),
            new Oracle("SCRIBE", "CH_SCRIBE_FIRST_VISIT_RECORDS",
                new[] { "기록실 문가에서 당신이 인사한다. 바룩은 방금 쓴 공용 안내문에 누름판을 얹는다.", "안녕하세요.", "어서 와. 잉크가 아직 마르는 중이라 이쪽은 만지지 말아줘.", "찾는 글이 있으면 말해보렴." },
                new[] { "여기에는 어떤 기록이 있어요?", "기록을 찾으려면 무엇부터 말씀드리면 돼요?", "저 안내문을 가까이서 봐도 되나요?" },
                new[] { "여기에는 어떤 기록이 있어요?", "날짜, 약속, 오간 편지 같은 것들.", "누구나 볼 수 있는 것과 따로 허락을 받아야 하는 것은 나눠뒀어.", "바룩이 사적인 편지 묶음을 닫아두고, 공개 안내문만 읽을 수 있는 방향으로 놓는다." }),
            new Oracle("STOREKEEPER", "CH_STOREKEEPER_FIRST_VISIT_LOOK_AROUND",
                new[] { "창고 문 앞에서 당신이 인사한다. 요안나는 받던 상자의 수를 확인하고 고개를 든다.", "안녕하세요.", "어서 와. 이 선 밖은 오가는 길이니까 안쪽 표지 옆에 서면 돼.", "찾는 물건이 있어?" },
                new[] { "물건이 필요한데, 여기서 여쭤보면 되나요?", "안에 있는 걸 조금 구경해도 되나요?", "상자마다 붙은 표시는 무슨 뜻이에요?" },
                new[] { "안에 있는 걸 조금 구경해도 되나요?", "표시된 선까지는 괜찮아.", "묶음은 그대로 두고 궁금한 건 물어봐.", "요안나가 입고 중인 상자를 한쪽에 두고, 열람 가능한 표지가 보이도록 돌린다." }),
            new Oracle("MERCHANT", "CH_MERCHANT_FIRST_VISIT_REQUEST_ITEM",
                new[] { "가게 앞에는 천 몇 장이 펼쳐져 있다. 루디아가 물건을 고른 주민에게 거스름돈을 건넨다.", "그럼 또 올게요.", "네. 찾으시던 푸른 실도 들어오면 알려드릴게요.", "주민이 고개를 끄덕이고 떠난다. 당신이 가게 안으로 들어서며 인사한다.", "안녕하세요.", "루디아가 고개를 들고 밝게 인사를 받는다.", "어서 와. 천천히 둘러봐.", "찾는 게 있으면 말해주고." },
                new[] { "저 천은 마을에서 만든 건가요?", "살 건 아직 못 정했어요. 조금 둘러볼게요.", "지금 없는 물건도 부탁드릴 수 있어요?" },
                new[] { "지금 없는 물건도 부탁드릴 수 있어요?", "응. 어떤 걸 찾는지 말해주면 알아볼게.", "구할 수 있는지는 먼저 확인해봐야 하고.", "루디아는 더 말을 붙이지 않고, 당신이 가게를 둘러볼 시간을 준다." }),
            new Oracle("INNKEEPER", "CH_INNKEEPER_FIRST_VISIT_MEAL",
                new[] { "여관 문 안쪽으로 따뜻한 음식 냄새가 난다. 마르다가 빈 식탁의 그릇을 치우다 당신의 인사를 받는다.", "안녕하세요.", "어서 와. 문 안쪽에 비어 있는 자리 있어.", "필요한 게 있으면 말해주렴." },
                new[] { "묵지 않아도 식사할 수 있나요?", "잠깐 앉았다 가도 괜찮을까요?", "여행자들이 많이 머무는 곳인가요?" },
                new[] { "묵지 않아도 식사할 수 있나요?", "그럼. 식사만 하고 가는 주민도 많단다.", "오늘 준비한 건 저기에 적어뒀어.", "마르다는 비어 있는 공용 자리를 보여준 뒤 그릇을 내려놓는다. 플레이어 대신 의자를 골라 끌고 가지 않는다." }),
            new Oracle("BLACKSMITH", "CH_BLACKSMITH_FIRST_VISIT_REPAIR",
                new[] { "두드리는 소리가 멎은 뒤 당신이 대장간 문가에서 인사한다. 후람은 집게를 작업대에 내려놓고 고개를 든다.", "안녕하세요.", "어서 와. 손님 자리는 이쪽이다.", "맡길 물건이 있으면 뜨거운 쪽 말고 저 작업대에 놓아줘." },
                new[] { "저렇게 작은 부품도 만드세요?", "고장 난 물건은 먼저 보여드리면 되나요?", "일하시는 걸 구경해도 돼요?" },
                new[] { "고장 난 물건은 먼저 보여드리면 되나요?", "그래. 어디서 어떻게 썼는지도 알려주고.", "봐야 고칠 수 있는지, 다른 사람에게 맡길지 알지.", "후람이 손님 쪽 작업대에 식은 부품을 놓고, 뜨거운 도구는 안쪽에 둔다." }),
            new Oracle("TAILOR", "CH_TAILOR_FIRST_VISIT_ALTERATION",
                new[] { "공방 문가에서 당신이 인사하자 다비다가 재단대 위 가위를 닫아놓는다.", "안녕하세요.", "어서 와. 이쪽은 핀을 정리해뒀으니 들어와도 돼.", "수선할 게 있으면 보여주고, 구경하려면 여기서 보면 잘 보여." },
                new[] { "가방도 고치세요?", "만드시는 걸 구경해도 되나요?", "옷은 고칠 곳을 정해 와야 하나요?" },
                new[] { "옷은 고칠 곳을 정해 와야 하나요?", "불편한 데를 말해주면 같이 볼 수 있어.", "어디까지 바꿀지는 보고 나서 정하면 되고.", "다비다가 작업물을 공개 가능한 쪽으로 돌려놓는다. 플레이어의 옷이나 몸에 먼저 손대지 않는다." }),
            new Oracle("INSTRUCTOR", "CH_INSTRUCTOR_FIRST_VISIT_LESSONS",
                new[] { "훈련장 가장자리. 디도가 마지막 연습을 마친 사람에게 손을 내려 보인다.", "여기까지. 도구는 저쪽에 놓고 쉬어.", "도구가 제자리에 놓인 뒤, 당신이 훈련선 밖에서 인사한다.", "안녕하세요.", "어서 와. 연습하는 곳은 이 안쪽이야.", "구경하려면 선 밖에서 보면 된다." },
                new[] { "여기서는 어떤 걸 배우나요?", "잠깐 구경하고 가도 될까요?", "연습하려면 먼저 말씀드리면 되나요?" },
                new[] { "여기서는 어떤 걸 배우나요?", "움직이는 법, 도구 잡는 법. 여럿이 짐을 옮길 때 맞추는 순서도 배우고.", "처음 하는 건 작게 나눠서 시작한다.", "디도는 연습에 들어오라고 재촉하지 않고 도구를 정리한다." }),
            new Oracle("HUNTER", "CH_HUNTER_FIRST_VISIT_WORK",
                new[] { "에단이 장비를 내려놓고 신발의 흙을 턴다.", "안녕하세요.", "에단이 고개를 든다.", "안녕." },
                new[] { "바깥에 다녀오셨어요?", "여기서는 어떤 일을 하세요?", "손질하시는 걸 잠깐 봐도 될까요?" },
                new[] { "여기서는 어떤 일을 하세요?", "손질.", "손에 든 장비를 조금 들어 보인다.", "에단은 당신을 안쪽으로 이끌지 않고 손질을 이어간다." }),
            new Oracle("MUSICIAN", "CH_MUSICIAN_FIRST_VISIT_STRINGS",
                new[] { "광장 가장자리. 로다가 짧은 가락을 마치고 현에 손을 얹는다.", "안녕하세요.", "안녕. 지금은 연습하는 중이야.", "지나가는 길이면 잠깐 들어도 돼." },
                new[] { "방금 연주한 건 어떤 곡이에요?", "조금 더 듣고 가도 될까요?", "이 악기는 줄마다 소리가 달라요?" },
                new[] { "이 악기는 줄마다 소리가 달라요?", "응. 잠깐 들어봐.", "로다가 서로 다른 두 현을 한 번씩 울린다.", "이렇게 높이가 달라.", "로다는 따라 부르거나 평가해달라고 재촉하지 않고 악기를 다시 무릎에 고쳐 놓는다." }),
            new Oracle("COACHMAN", "CH_COACHMAN_FIRST_VISIT_TALK",
                new[] { "마구간 옆 수레장. 고임목을 받친 빈 수레 곁에서 가이오가 밧줄을 감고 있다.", "다가오는 당신을 보고 가이오가 고개를 든다.", "“어, 어디 가려고?”", "그는 감던 밧줄을 수레 안에 내려놓고 당신 쪽으로 몸을 돌린다." },
                new[] { "“오늘은 그냥 이야기하러 왔어요.”", "“수레가 서 있을 때는 무슨 일을 하세요?”", "“여기서 말 좀 구경해도 돼요?”" },
                new[] { "“오늘은 그냥 이야기하러 왔어요.”", "가이오가 빈 수레와 당신을 번갈아 보고 웃는다.", "“그럼 오늘은 수레보다 내가 바쁘겠네.”", "“마침 이 줄만 감으면 손이 비어.”", "“앉아. 짐 얘기 말고 다른 얘기도 좀 하자.”", "가이오가 남은 밧줄을 마저 감아 수레 안쪽에 걸어둔다.", "“한가하면 또 들러. 수레 안 탈 때도.”" }),
        };
    }
}
#endif
