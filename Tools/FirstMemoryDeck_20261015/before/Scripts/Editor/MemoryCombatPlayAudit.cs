#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.DebugTools;
using UDT3.Runtime;
using UDT3.State;

namespace UDT3.EditorTools
{
    [InitializeOnLoad]
    public static class MemoryCombatPlayAudit
    {
        private const string Key = "UDT3.CombatT01Play.";
        private static bool Active => SessionState.GetBool(Key + "Active", false);
        private static int Phase
        {
            get => Int("Phase");
            set
            {
                if (Int("Phase") != value) Debug.Log("[UDT3] COMBAT PLAY PHASE | Profile:" + Profile + " | Fixture:" + Fixture + " | Phase:" + value);
                Set("Phase", value);
            }
        }
        private static int Profile { get => Int("Profile"); set => Set("Profile", value); }
        private static int Fixture { get => Int("Fixture"); set => Set("Fixture", value); }
        private static readonly CombatOutcome[] Outcomes = {
            CombatOutcome.PerfectResolve, CombatOutcome.Resolve, CombatOutcome.Endure, CombatOutcome.Retreat, CombatOutcome.Faint
        };
        static MemoryCombatPlayAudit() { if (Active) Attach(); }

        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated();
            Check(!Active && !EditorApplication.isPlayingOrWillChangePlaymode, "Combat audit requires idle Edit Mode.");
            Check(RunState.CurrentSaveVersion == 18, "Combat T01 must preserve the current SaveVersion18 schema.");
            string[] args = Environment.GetCommandLineArgs(); string folder = "";
            for (int i = 0; i + 1 < args.Length; i++) if (args[i] == "-combatScreenshots") folder = args[i + 1];
            Check(Path.IsPathRooted(folder), "Absolute fresh combat screenshot directory required.");
            folder = Path.GetFullPath(folder);
            Check(!Directory.Exists(folder) || Directory.GetFileSystemEntries(folder).Length == 0, "Combat evidence directory is not fresh.");
            Directory.CreateDirectory(folder);
            Put("Screens", folder); Put("Error", ""); Put("Saves", SaveFingerprint());
            foreach (string counter in new[] { "Profile", "Fixture", "Phase", "Captures", "Outcomes", "Holds", "Resets", "Turns" }) Set(counter, 0);
            SessionState.SetBool(Key + "Active", true);
            SessionState.SetFloat(Key + "Deadline", (float)EditorApplication.timeSinceStartup + 600);
            SessionState.SetFloat(Key + "HostDeadline", (float)EditorApplication.timeSinceStartup + 30);
            Attach(); EditorApplication.delayCall += Enter;
        }
        private static void Attach()
        {
            EditorApplication.update -= Tick; EditorApplication.update += Tick;
            EditorApplication.playModeStateChanged -= OnPlay; EditorApplication.playModeStateChanged += OnPlay;
            Application.logMessageReceived -= Log; Application.logMessageReceived += Log;
        }
        private static void Enter()
        {
            if (!Active) return;
            try
            {
                SessionState.SetFloat(Key + "HostDeadline", (float)EditorApplication.timeSinceStartup + 30);
                ShowGameView(); MemoryCombatPlayTestMenu.StartTest();
                Debug.Log("[UDT3] COMBAT PLAY START REQUESTED | Profile:" + Profile);
            }
            catch (Exception exception) { Finish(false, exception.ToString()); }
        }
        private static void OnPlay(PlayModeStateChange state)
        {
            if (!Active || state != PlayModeStateChange.EnteredPlayMode) return;
            Application.runInBackground = true;
            SessionState.SetFloat(Key + "HostDeadline", (float)EditorApplication.timeSinceStartup + 15);
            ShowGameView();
            Debug.Log("[UDT3] COMBAT PLAY ENTERED | Profile:" + Profile);
        }
        private static void Tick()
        {
            if (!Active) return;
            try
            {
                Check(EditorApplication.timeSinceStartup < SessionState.GetFloat(Key + "Deadline", 0), "Combat Play timed out.");
                Check(Get("Error") == "", Get("Error"));
                if (Phase == 90)
                {
                    if (EditorApplication.isPlayingOrWillChangePlaymode) return;
                    Check(Get("Saves") == SaveFingerprint(), "Combat Play changed an isolated save.");
                    Profile++;
                    if (Profile == 2) { Finish(true, ""); return; }
                    Fixture = 0; Phase = 0; Set("WaitDraw", 0); Set("WaitFrame", 0);
                    SessionState.SetFloat(Key + "HostDeadline", (float)EditorApplication.timeSinceStartup + 30);
                    EditorApplication.delayCall += Enter; return;
                }
                if (!EditorApplication.isPlaying)
                {
                    Check(EditorApplication.timeSinceStartup < SessionState.GetFloat(Key + "HostDeadline", 0), "Combat scene did not enter Play Mode.");
                    return;
                }
                Application.runInBackground = true;
                var ui = UnityEngine.Object.FindAnyObjectByType<MemoryCombatPlayTest>();
                if (ui?.Session == null)
                {
                    Check(EditorApplication.timeSinceStartup < SessionState.GetFloat(Key + "HostDeadline", 0),
                        "Combat host did not initialize or lost its session after an assembly reload. Host:" + (ui != null) + " | Draws:" + (ui == null ? -1 : ui.DrawCount) + " | Frame:" + Time.frameCount);
                    return;
                }
                if (!Fresh(ui)) return;
                ValidateBounds(ui);
                var session = ui.Session;
                if (Phase == -1)
                {
                    Check(!ui.ShowingIntro && !ui.StartEncounter(), "Start did not close intro exactly once.");
                    Mark(ui); Phase = 0; return;
                }
                if (Phase == 0)
                {
                    if(ui.ShowingIntro)
                    {
                        var source=MemoryCombatPrototype.Load();
                        Check(ui.HasEnemyImage && ui.LastPageLabels.Contains(source.introTitle) && ui.LastPageLabels.Contains(source.introStory),"Approved intro/image not shown.");
                        Check(!ui.SelectCard(0) && !ui.ConfirmSelectedCard() && !ui.AdvanceTurn() && !ui.OpenHistory(),"Intro accepted battle input.");
                        if(!Capture("intro"))return;
                        Pointer(EventType.MouseDown,ui.StartButtonRect.center); Pointer(EventType.MouseUp,ui.StartButtonRect.center);
                        Mark(ui);Phase=-1;return;
                    }
                    ui.SetPlayerDisplayName("테스트");
                    ValidateEightCards(ui); VerifyHiddenAxes(ui);
                    Check(ui.LastPageLabels.Contains(ui.PlayerDisplayName) && !ui.LastPageLabels.Contains("나의 여유"),"Player name header missing.");
                    Check(session.CompletedTurnCount == 0 && ui.SelectedCardIndex == -1 && !ui.ResultPending, "Fresh combat is not empty.");
                    Check(!ui.ConfirmSelectedCard() && !ui.AdvanceTurn(), "An empty turn accepted confirm or advance.");
                    if (!Capture("cards")) return;
                    Set("HoverCard",0);
                    Pointer(EventType.MouseMove,ui.LastCardRects[0].center);
                    Mark(ui);Phase=100;return;
                }
                if(Phase==100)
                {
                    int card=Int("HoverCard");
                    Check(ui.HoveredCardIndex==card && ui.SelectedCardIndex==-1 && session.CompletedTurnCount==0,"Hover picked the wrong card or changed combat state. Expected:"+card+" Actual:"+ui.HoveredCardIndex);
                    ValidateEightCards(ui);
                    if((card==0 || card==7) && !Capture("hover-"+card))return;
                    if(card<7){Set("HoverCard",card+1);Pointer(EventType.MouseMove,ui.LastCardRects[card+1].center);Mark(ui);return;}
                    Pointer(EventType.MouseMove,new Vector2(Screen.width/2,60));Mark(ui);Phase=101;return;
                }
                if(Phase==101)
                {
                    Check(ui.HoveredCardIndex==-1,"Hover did not clear outside the hand.");
                    Pointer(EventType.MouseDown, ui.LastCardRects[0].center);
                    Pointer(EventType.MouseUp, ui.LastCardRects[0].center);
                    Mark(ui); Phase = 1; return;
                }
                if (Phase == 1)
                {
                    ValidateEightCards(ui); VerifyHiddenAxes(ui);
                    VerifyPointerDown(ui, ui.LastCardRects[0], "Card0"); VerifyPointerUp(ui);
                    Check(ui.SelectedCardIndex == 0 && session.CompletedTurnCount == 0, "Card click failed or committed a turn before confirmation.");
                    if (!Capture("selected")) return;
                    Pointer(EventType.MouseDown, ui.ConfirmButtonRect.center);
                    Check(session.CompletedTurnCount == 0, "Pointer-down confirmed a card before release.");
                    Mark(ui); Phase = 2; return;
                }
                if (Phase == 2)
                {
                    VerifyPointerDown(ui, ui.ConfirmButtonRect, "Confirm");
                    Check(session.CompletedTurnCount == 0 && !ui.ResultPending && ui.SelectedCardIndex == 0, "Holding Confirm repeated or prematurely committed input.");
                    Pointer(EventType.MouseUp, ui.ConfirmButtonRect.center);
                    Set("Holds", Int("Holds") + 1); Mark(ui); Phase = 3; return;
                }
                if (Phase == 3)
                {
                    VerifyPointerUp(ui);
                    Check(session.CompletedTurnCount == 1 && ui.ResultPending && !ui.ShowingOutcome, "Confirm release did not commit exactly one receipt.");
                    Check(!ui.ConfirmSelectedCard() && !ui.SelectCard(1), "Pending result accepted another card.");
                    VerifyHiddenAxes(ui);
                    if (!Capture("receipt")) return;

                    Check(ui.HistoryEntries.Count==1 && ui.OpenHistory(),"Receipt history missing.");
                    Mark(ui); Phase=30; return;
                }
                if(Phase==30)
                {
                    Check(ui.HistoryOpen && ui.LastPageLabels.Contains(ui.HistoryEntries[0]),"History entry not rendered.");
                    Check(!ui.SelectCard(1) && !ui.ConfirmSelectedCard() && !ui.AdvanceTurn(),"History overlay accepted combat input.");
                    VerifyHiddenAxes(ui);
                    if(!Capture("history-first"))return;
                    Check(ui.CloseHistory(),"History could not close.");Mark(ui);Phase=31;return;
                }
                if(Phase==31)
                {
                    Pointer(EventType.MouseDown, ui.AdvanceButtonRect.center);
                    Mark(ui); Phase = 4; return;
                }
                if (Phase == 4)
                {
                    VerifyPointerDown(ui, ui.AdvanceButtonRect, "Pending result before reset");
                    Check(ui.ResultPending && session.CompletedTurnCount == 1, "Holding the result button advanced before release.");
                    Vector2 oldAdvance = ui.AdvanceButtonRect.center;
                    Check(ui.ResetEncounter(), "Reset while holding result button failed.");
                    Pointer(EventType.MouseUp, oldAdvance);
                    Set("Resets", Int("Resets") + 1); Mark(ui); Phase = 5; return;
                }
                if (Phase == 5)
                {
                    VerifyPointerUp(ui);
                    Check(ui.SelectedCardIndex == -1 && session.CompletedTurnCount == 0 && session.TurnIndex == 0 && !ui.ResultPending && !ui.ShowingOutcome,
                        "Old pointer release leaked into reset combat.");
                    Check(!ui.ConfirmSelectedCard() && !ui.AdvanceTurn(), "Reset retained a stale selection or receipt.");
                    Check(ui.ShowingIntro && ui.HistoryEntries.Count==0 && ui.StartEncounter(),"Reset did not clear history and return to intro.");
                    Check(ui.SelectCard(0), "Reset card could not be selected.");
                    Mark(ui); Phase = 6; return;
                }
                if (Phase == 6)
                {
                    Check(ui.SelectedCardIndex == 0 && session.CompletedTurnCount == 0, "Reset selection was not rendered.");
                    Pointer(EventType.MouseDown, ui.ConfirmButtonRect.center);
                    Mark(ui); Phase = 7; return;
                }
                if (Phase == 7)
                {
                    VerifyPointerDown(ui, ui.ConfirmButtonRect, "Confirm before reset");
                    Check(session.CompletedTurnCount == 0 && !ui.ResultPending, "Holding Confirm committed before reset.");
                    Vector2 oldConfirm = ui.ConfirmButtonRect.center;
                    Check(ui.ResetEncounter(), "Reset while holding Confirm failed.");
                    Pointer(EventType.MouseUp, oldConfirm);
                    Set("Resets", Int("Resets") + 1); Mark(ui); Phase = 8; return;
                }
                if (Phase == 8)
                {
                    VerifyPointerUp(ui);
                    Check(ui.SelectedCardIndex == -1 && session.CompletedTurnCount == 0 && !ui.ResultPending, "Held confirmation survived a reset.");
                    Fixture = 0; ui.ConfigureForAudit(CreateFixture(Fixture)); Mark(ui); Phase = 10; return;
                }
                if (Phase == 10)
                {
                    ValidateEightCards(ui); VerifyHiddenAxes(ui);
                    int turn = session.TurnIndex, count = session.CompletedTurnCount;
                    int composure = session.Composure, vigor = session.EnemyVigor;
                    Check(!ui.AdvanceTurn(), "An unplayed turn advanced.");
                    Check(ui.SelectCard(count), "Unused technical fixture card could not be selected.");
                    Check(count == session.CompletedTurnCount && composure == session.Composure && vigor == session.EnemyVigor, "Selection settled combat resources.");
                    Check(ui.ConfirmSelectedCard(), "Selected technical fixture card could not be confirmed.");
                    Check(session.CompletedTurnCount == count + 1 && session.TurnIndex == turn && session.IsCardUsed(count) && ui.ResultPending && !ui.ShowingOutcome,
                        "Confirm skipped pending receipt or duplicated a turn.");
                    Check(ui.EnemyReaction==Math.Sign(session.LastReceipt.Difference),"Enemy hit/attack/zero reaction mismatched.");
                    int afterComposure = session.Composure, afterVigor = session.EnemyVigor;
                    Check(!ui.ConfirmSelectedCard() && !ui.SelectCard((count + 1) % 8), "Pending result accepted a duplicate confirmation.");
                    Check(session.Composure == afterComposure && session.EnemyVigor == afterVigor && session.CompletedTurnCount == count + 1, "Rejected input changed resources.");
                    Set("Turns", Int("Turns") + 1); Mark(ui); Phase = session.IsFinished ? 11 : 12; return;
                }
                if (Phase == 12)
                {
                    VerifyHiddenAxes(ui);
                    int turn = session.TurnIndex, used = session.CompletedTurnCount - 1;
                    Check(ui.ResultPending && ui.AdvanceTurn(), "Pending nonfinal receipt could not advance.");
                    Check(session.TurnIndex == turn + 1 && !ui.ResultPending && ui.SelectedCardIndex == -1 && !ui.ShowingOutcome, "Next did not begin exactly one turn.");
                    Check(!ui.AdvanceTurn() && !ui.SelectCard(used), "Repeated Next or a used card was accepted.");
                    Mark(ui); Phase = 10; return;
                }
                if (Phase == 11)
                {
                    Check(session.IsFinished && session.Outcome == Outcomes[Fixture] && ui.ResultPending && !ui.ShowingOutcome, "Unexpected fixture termination or immediate outcome UI.");
                    Check(session.CompletedTurnCount == (Fixture == 0 || Fixture == 4 ? 1 : 7), "Fixture stopped on the wrong turn.");
                    VerifyHiddenAxes(ui);
                    Check(!ui.LastPageLabels.Any(t=>t.Contains("이번 상황에 더 잘 맞았다") || t.Contains("만으로는 조금 부족했다") || t.Contains("서로 상쇄되어 수치 변화는 없다")),"Removed receipt caption is still visible.");
                    if (!Capture("fixture" + Fixture + "-final-receipt")) return;
                    Check(ui.AdvanceTurn() && ui.ShowingOutcome && !ui.ResultPending, "Final receipt did not reveal the outcome after confirmation.");
                    Check(!ui.AdvanceTurn() && !ui.ConfirmSelectedCard() && !ui.SelectCard(7), "Finished combat accepted further play.");
                    Mark(ui); Phase = 13; return;
                }
                if (Phase == 13)
                {
                    Check(ui.ShowingOutcome && session.Outcome == Outcomes[Fixture], "Outcome did not persist for its rendered frame.");
                    Check(ui.LastPageLabels.Contains("상대의 분배  실행 3 · 통찰 2 · 연결 2"), "Final diagnostic enemy distribution missing.");
                    if (!Capture("fixture" + Fixture + "-outcome")) return;
                    Check(session.TryRevealActions(out var reveal) && reveal.Count==7,"Final action sequence not available.");
                    for(int i=0;i<7;i++)Check(ui.LastPageLabels.Contains((i+1)+"턴\n실행"),"Final seven-turn sequence missing.");
                    Check(ui.OpenHistory(),"Outcome history could not open.");Mark(ui);Phase=14;return;
                }
                if(Phase==14)
                {
                    Check(ui.HistoryEntries.Count==session.CompletedTurnCount,"History duplicated or omitted turns.");
                    foreach(string entry in ui.HistoryEntries)Check(ui.LastPageLabels.Contains(entry),"History not wholly visible.");
                    if(!Capture("fixture"+Fixture+"-history"))return;
                    Check(ui.CloseHistory() && ui.ShowingOutcome,"Closing history lost final result.");
                    Set("Outcomes", Int("Outcomes") + 1); Fixture++;
                    if (Fixture == Outcomes.Length) { Phase = 90; EditorApplication.isPlaying = false; return; }
                    ui.ConfigureForAudit(CreateFixture(Fixture)); Mark(ui); Phase = 10;
                }
            }
            catch (Exception exception) { Finish(false, exception.ToString()); }
        }
        private static CombatEncounterDefinition CreateFixture(int kind)
        {
            // Ephemeral calculation fixtures; these keys are neither Canon nor saved Stable IDs.
            var cards = new CombatCardDefinition[8];
            for (int i = 0; i < cards.Length; i++)
            {
                int execution = i == 0 ? (kind == 0 ? 5 : 2) : 3;
                cards[i] = new CombatCardDefinition("audit-card-" + i, "검증 카드 " + (i + 1),
                    "검증용 기억", new CombatVector(execution, 5 - execution, 0));
            }
            var actions = new CombatActionDefinition[7];
            for (int i = 0; i < actions.Length; i++) actions[i] = new CombatActionDefinition(CombatAxis.Execution, "검증 행동", "자동 검증 전용 행동입니다.");
            int composure = kind == 1 ? 12 : kind == 2 ? 11 : kind == 4 ? 1 : 10;
            return new CombatEncounterDefinition(cards, actions, new CombatVector(3, 2, 2), composure, kind == 0 ? 1 : 10);
        }
        private static void ValidateEightCards(MemoryCombatPlayTest ui)
        {
            Check(ui.RenderedCardCount == 8 && ui.LastCardRects.Count == 8 && ui.CardTextFits, "Eight cards are missing or their text is clipped.");
            for (int i = 0; i < ui.Session.Cards.Count; i++)
            {
                var card = ui.Session.Cards[i];
                string source = ui.Session.IsCardUsed(i) ? "사용한 기억" : card.Description;
                Check(ui.LastPageLabels.Contains(card.Title) && ui.LastPageLabels.Contains(source), "Card title or source missing: " + card.Key);
            }
        }
        private static void VerifyHiddenAxes(MemoryCombatPlayTest ui)
        {
            Check(!ui.ShowingOutcome && !ui.LastPageLabels.Any(text => text != null && text.Contains("상대의 분배")),
                "Enemy distribution was disclosed before outcome confirmation.");
        }
        private static void ValidateBounds(MemoryCombatPlayTest ui)
        {
            Check(ui.PresentationTextFits,"Presentation text clipped.");
            foreach (Rect rect in ui.LastEssentialUiRects)
                Check(rect.xMin >= -1 && rect.yMin >= -1 && rect.xMax <= Screen.width + 1 && rect.yMax <= Screen.height + 1,
                    "Combat text or controls lie outside the landscape viewport.");
        }
        private static EditorWindow GameView()
        {
            Type type = typeof(UnityEditor.Editor).Assembly.GetType("UnityEditor.GameView");
            Check(type != null, "GameView type missing."); return EditorWindow.GetWindow(type);
        }
        private static void ShowGameView()
        {
            var view = GameView(); view.position = Profile == 0 ? new Rect(80, 60, 1100, 820) : new Rect(80, 60, 800, 501);
            view.Show(); view.Focus(); view.Repaint();
            SessionState.SetFloat(Key + "ViewportDeadline", (float)EditorApplication.timeSinceStartup + 20);
        }
        private static void Pointer(EventType type, Vector2 screenPoint)
        {
            var view = GameView();
            if(type==EventType.MouseMove)
            {
                var mouse=UnityEngine.InputSystem.Mouse.current ?? UnityEngine.InputSystem.InputSystem.AddDevice<UnityEngine.InputSystem.Mouse>();
                UnityEngine.InputSystem.InputSystem.QueueStateEvent(mouse,new UnityEngine.InputSystem.LowLevel.MouseState { position=new Vector2(screenPoint.x,Screen.height-screenPoint.y) });
                UnityEngine.InputSystem.InputSystem.Update();
                view.Repaint();EditorApplication.QueuePlayerLoopUpdate();return;
            }
            // GameView itself uses this public queue after converting editor coordinates into
            // render coordinates. The recorded UI rectangles are already in render coordinates;
            // feeding them to the same player-loop queue avoids toolbar/DPI/zoom assumptions.
            EditorGUIUtility.QueueGameViewInputEvent(new Event { type = type, button = 0, mousePosition = screenPoint, clickCount = 1 });
            string prefix = type == EventType.MouseDown ? "PointerDown" : "PointerUp";
            SessionState.SetFloat(Key + prefix + "X", screenPoint.x); SessionState.SetFloat(Key + prefix + "Y", screenPoint.y);
            view.Repaint(); EditorApplication.QueuePlayerLoopUpdate();
        }
        private static void VerifyPointerDown(MemoryCombatPlayTest ui, Rect expected, string label)
        {
            Vector2 queued = new Vector2(SessionState.GetFloat(Key + "PointerDownX", -1), SessionState.GetFloat(Key + "PointerDownY", -1));
            Check(expected.Contains(ui.LastPointerDownPosition) && Vector2.Distance(queued, ui.LastPointerDownPosition) < 1 && ui.LastPointerDownControl != 0,
                "Pointer down did not reach " + label + ". Queued:" + queued + " | Received:" + ui.LastPointerDownPosition + " | Rect:" + expected + " | Control:" + ui.LastPointerDownControl);
            Debug.Log("[UDT3] COMBAT POINTER DOWN VERIFIED | " + label + " | Position:" + ui.LastPointerDownPosition + " | Control:" + ui.LastPointerDownControl);
        }
        private static void VerifyPointerUp(MemoryCombatPlayTest ui)
        {
            Vector2 queued = new Vector2(SessionState.GetFloat(Key + "PointerUpX", -1), SessionState.GetFloat(Key + "PointerUpY", -1));
            Check(Vector2.Distance(queued, ui.LastPointerUpPosition) < 1,
                "Pointer up did not reach the UI. Queued:" + queued + " | Received:" + ui.LastPointerUpPosition);
        }
        private static void Mark(MemoryCombatPlayTest ui)
        { Set("WaitDraw", ui.DrawCount); Set("WaitFrame", Time.frameCount); EditorApplication.QueuePlayerLoopUpdate(); }
        private static bool Fresh(MemoryCombatPlayTest ui)
        {
            int width = Profile == 0 ? 1100 : 800, height = Profile == 0 ? 799 : 480;
            if (Math.Abs(Screen.width - width) > 1 || Math.Abs(Screen.height - height) > 1)
            {
                Check(EditorApplication.timeSinceStartup < SessionState.GetFloat(Key + "ViewportDeadline", 0), "Combat GameView resize did not reach requested dimensions.");
                return false;
            }
            return ui.DrawCount >= Int("WaitDraw") + 2 && Time.frameCount >= Int("WaitFrame") + 2;
        }
        private static bool Capture(string label)
        {
            string name = "profile" + Profile + "-" + label;
            string path = Path.Combine(Get("Screens"), name + ".png");
            if (Get("Capture") != name)
            { Check(!File.Exists(path), "Fresh combat screenshot evidence required."); Put("Capture", name); ScreenCapture.CaptureScreenshot(path); return false; }
            if (!File.Exists(path)) return false;
            byte[] bytes; try { bytes = File.ReadAllBytes(path); } catch (IOException) { return false; }
            if (bytes.Length < 100 || bytes[bytes.Length - 8] != 73 || bytes[bytes.Length - 7] != 69 || bytes[bytes.Length - 6] != 78 || bytes[bytes.Length - 5] != 68) return false;
            Set("Captures", Int("Captures") + 1); return true;
        }
        private static string SaveFingerprint()
        {
            string root = Application.persistentDataPath;
            if (!Directory.Exists(root)) return "ABSENT";
            var text = new StringBuilder();
            foreach (string path in Directory.GetFiles(root, "*", SearchOption.AllDirectories).Where(p => p.EndsWith(".json", StringComparison.OrdinalIgnoreCase) || p.EndsWith(".json.tmp", StringComparison.OrdinalIgnoreCase) || p.EndsWith(".json.bak", StringComparison.OrdinalIgnoreCase)).OrderBy(p => p, StringComparer.Ordinal))
            {
                using (var sha = SHA256.Create()) text.Append(path.Substring(root.Length)).Append('|').Append(File.GetLastWriteTimeUtc(path).Ticks)
                    .Append('|').Append(Convert.ToBase64String(sha.ComputeHash(File.ReadAllBytes(path)))).Append('\n');
            }
            using (var sha = SHA256.Create()) return Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(text.ToString())));
        }
        private static void Log(string text, string stack, LogType type)
        { if (Active && (type == LogType.Error || type == LogType.Exception || type == LogType.Assert)) Put("Error", text); }
        private static void Finish(bool okay, string error)
        {
            SessionState.SetBool(Key + "Active", false); EditorApplication.update -= Tick;
            EditorApplication.playModeStateChanged -= OnPlay; EditorApplication.delayCall -= Enter; Application.logMessageReceived -= Log;
            if (okay && (Int("Captures") != 44 || Int("Outcomes") != 10 || Int("Holds") != 2 || Int("Resets") != 4 || Int("Turns") != 46))
            { okay = false; error = "Combat Play evidence counters incomplete."; }
            if (Get("Saves") != SaveFingerprint()) { okay = false; error += " Isolated save fingerprints changed."; }
            if (okay) Debug.Log("[UDT3] MEMORY COMBAT PLAY AUDIT PASS | LandscapeLayouts:2 | Screenshots:44 | HoverCards:8x2 | IntroAndImage:PASS | History:ALL_TURNS | ActionOrder:END_ONLY | Outcomes:5x2 | TechnicalTurns:46 | CardReadability:8 | HiddenEnemyAxes:PASS | ConfirmHoldAndDuplicate:PASS | ResetWhileHeld:4 | FreshRepaints:2 | SaveVersion:18 | Saves:UNCHANGED");
            else Debug.LogError("[UDT3] MEMORY COMBAT PLAY AUDIT FAIL | Phase:" + Phase + " | Profile:" + Profile + " | Fixture:" + Fixture + " | " + error);
            EditorApplication.Exit(okay ? 0 : 1);
        }
        private static int Int(string key) => SessionState.GetInt(Key + key, 0);
        private static void Set(string key, int value) => SessionState.SetInt(Key + key, value);
        private static string Get(string key) => SessionState.GetString(Key + key, "");
        private static void Put(string key, string value) => SessionState.SetString(Key + key, value);
        private static void Check(bool okay, string reason) => RoutineDialogueAudit.Check(okay, reason);
    }
}
#endif
