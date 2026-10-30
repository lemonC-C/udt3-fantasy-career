using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace UDT3.Rework
{
    // Built-player automation only. With no explicit absolute output argument this
    // initializer creates no object, writes no file and changes no application state.
    public sealed class C01ReworkPlayerSmoke : MonoBehaviour
    {
        const string Flag = "-c01PlayerSmokePath";
        const string ApprovedSha = "3027aabb5553a7b6219b74105df4d9ec68a0a763f88bbc3ba394b6dd99dfd09d";
        [Serializable] sealed class Shot { public string label, path; public int width, height, bytes; }
        [Serializable] sealed class Receipt
        {
            public string status = "RUNNING", scope = "Built-player smoke: one approved A/J/DEEP/ASK fixture; not all player routes or a fun verdict.", failure = "";
            public string startedUtc, finishedUtc, routeId, contentVersion, sourceSha256, runFolder;
            public int choices, mainBeats, callbackBeats, saveResumes, assertions, runtimeExceptions, width, height;
            public bool directSessionPerform = false, normalGrowthValidated = false, reviewSaveRestored;
            public float sceneAnimationSeconds = .55f;
            public List<Shot> screenshots = new List<Shot>();
        }
        C01ReworkPlayTest ui;
        C01ReworkGoldenRoute route;
        C01ReworkBeat[] callback;
        Receipt receipt;
        string output, folder, mode = "startup", observedCursor = "", fingerprint = "", savePath = "";
        string pendingShot = "", pendingLabel = "", afterCapture = "";
        int waitDraw, captureFrame, stableLength = -1, stableFrames;
        float deadline, captureDeadline;
        bool resumed, finishing, saveCaptured, saveExisted;
        byte[] previousSave;
        readonly HashSet<string> captured = new HashSet<string>();
        readonly List<string> runtimeErrors = new List<string>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void OptIn()
        {
            if (Application.isEditor) return;
            string[] args = Environment.GetCommandLineArgs();
            int index = Array.IndexOf(args, Flag);
            if (index < 0 || index + 1 >= args.Length) return;
            string destination;
            try
            {
                destination = Path.GetFullPath(args[index + 1]);
                if (!Path.IsPathRooted(args[index + 1]) || Path.GetPathRoot(args[index + 1]) != Path.GetPathRoot(destination)) return;
            }
            catch { return; }
            var driver = new GameObject("C01 built player smoke").AddComponent<C01ReworkPlayerSmoke>();
            driver.output = destination;
            driver.receipt = new Receipt { startedUtc = DateTime.UtcNow.ToString("o") };
            driver.deadline = Time.realtimeSinceStartup + 180;
            Application.runInBackground = true;
            Application.logMessageReceived += driver.OnLog;
        }

        void OnDestroy() { Application.logMessageReceived -= OnLog; }
        void OnLog(string message, string stack, LogType type)
        {
            if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert)
                runtimeErrors.Add(message.Length > 1200 ? message.Substring(0, 1200) : message);
        }

        void Update()
        {
            if (finishing || receipt == null) return;
            try
            {
                Require(Time.realtimeSinceStartup < deadline, "Player smoke exceeded 180 seconds.");
                Require(runtimeErrors.Count == 0, "Runtime error: " + runtimeErrors.FirstOrDefault());
                if (mode == "startup") { Startup(); return; }
                if (mode == "capture") { CompleteCapture(); return; }
                Require(ui != null && ui.Content != null, "Review view disappeared.");
                Require(ui.Content.sourceSha256 == ApprovedSha && C01ReworkSession.Fingerprint(ui.Content) == fingerprint, "Review content changed during smoke.");
                Require(ui.SaveFailure == "", "Review save failed: " + ui.SaveFailure);
                if (mode == "begin")
                {
                    ui.SetReviewConditions("검토자", 28, 16, false);
                    ui.SetReviewSafety(true, true);
                    ui.BeginReview();
                    Require(ui.Session != null && !ui.IsSetup && ui.Session.State.abilitySource == "fixture", "Fixture did not start.");
                    mode = "main"; observedCursor = ""; return;
                }
                if (!Fresh()) return;
                Require(ui.TextFits, "Rendered text overflow: " + ui.OverflowDetail);
                if (mode == "main") DriveMain();
                else if (mode == "callback") DriveCallback();
            }
            catch (Exception error) { Finish(false, error.Message); }
        }

        void Startup()
        {
            Require(Application.companyName == "UDT3_Review" && Application.productName == "C01_G2", "Smoke requires the isolated UDT3_Review/C01_G2 player namespace.");
            Require(SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null, "Smoke requires player graphics.");
            if (ui == null) ui = UnityEngine.Object.FindAnyObjectByType<C01ReworkPlayTest>();
            if (ui == null || ui.Content == null || ui.DrawCount < 2) return;
            Require(ui.IsSetup && ui.TextFits, "Setup was not actually drawn or did not fit.");
            Require(Screen.width == 1280 && Screen.height == 720, "Smoke requires a 1280x720 player viewport.");
            Require(ui.Content.sourceSha256 == ApprovedSha, "Unexpected approved source hash.");
            route = ui.Content.goldenRoutes.Single(r => r.roleId == "A" && r.side == "J" && r.depth == "DEEP" && !r.nameKnown);
            Require(route.beats.Length == 21, "Approved route must have 21 reading beats.");
            fingerprint = C01ReworkSession.Fingerprint(ui.Content);
            receipt.routeId = route.id; receipt.contentVersion = ui.Content.version; receipt.sourceSha256 = ui.Content.sourceSha256;
            receipt.width = Screen.width; receipt.height = Screen.height;
            Directory.CreateDirectory(output);
            folder = Path.Combine(output, "run-" + DateTime.UtcNow.ToString("yyyyMMdd_HHmmss_fff") + "-" + Guid.NewGuid().ToString("N").Substring(0, 8));
            Directory.CreateDirectory(folder); receipt.runFolder = folder;
            savePath = Path.GetFullPath(ui.SavePath);
            Require(savePath == Path.GetFullPath(C01ReworkSaveStore.DefaultPath), "Unexpected review save destination.");
            saveExisted = File.Exists(savePath);
            previousSave = saveExisted ? File.ReadAllBytes(savePath) : null;
            saveCaptured = true;
            Capture("setup", "begin");
        }

        bool Fresh()
        {
            if (observedCursor != ui.Session.CursorKey)
            { observedCursor = ui.Session.CursorKey; waitDraw = ui.DrawCount + 1; return false; }
            return ui.DrawCount >= waitDraw;
        }

        void DriveMain()
        {
            string phase = ui.Session.Phase;
            if (phase == "RoleChoice")
            {
                Require(ui.ChoiceRects.Length == 4 && ui.Session.State.jobEvidenceCount == 0, "Role decision was not rendered as intent.");
                Require(ui.ChooseRole("A"), "UI role choice failed."); receipt.choices++; return;
            }
            if (phase == "MethodChoice")
            {
                Require(ui.ChoiceRects.Length == 2 && ui.Session.State.styleEvidenceCount == 0, "Method decision was not rendered as intent.");
                Require(ui.ChooseMethod("J"), "UI method choice failed."); receipt.choices++; return;
            }
            if (phase == "LifeReady")
            {
                Require(receipt.mainBeats == 21 && receipt.choices == 2, "Main route count mismatch.");
                ValidateResult();
                var chosen = ui.Content.FindCallback(ui.Session.SelectedOutcome.callbackId);
                callback = ui.Content.namePrefix.Concat(chosen.confirmed).ToArray();
                Require(ui.VisitGaius(true), "Actual UI life visit failed.");
                Require(!ui.Session.State.callbackConsumed && ui.Session.State.callbackWorldConfirmed, "Life return consumed before reading.");
                mode = "callback"; return;
            }
            if (!ui.CanContinue) return; // The UI's real .55s animation performs this beat.
            var beat = ui.Session.CurrentBeat;
            Require(beat != null && receipt.mainBeats < route.beats.Length, "Unexpected main beat.");
            Require(JsonUtility.ToJson(beat) == JsonUtility.ToJson(route.beats[receipt.mainBeats]), "Approved main beat differs.");
            CheckRendered(beat);
            string label = beat.id == "A_J02" ? "method" : beat.id == "A_DEEP01" ? "outcome" : beat.id == "END03" ? "end" : "";
            if (label != "" && !captured.Contains(label)) { Capture(label, "main"); return; }
            if (beat.id == "A_J02" && !resumed)
            {
                string state = JsonUtility.ToJson(ui.Session.State), cursor = ui.Session.CursorKey;
                var original = ui.Session; var visual = new HashSet<string>(ui.VisualState);
                Require(ui.SaveReview() && ui.ResumeReview(), "UI save/resume failed.");
                Require(!ReferenceEquals(original, ui.Session) && JsonUtility.ToJson(ui.Session.State) == state && ui.Session.CursorKey == cursor && visual.SetEquals(ui.VisualState), "UI resume changed actual staged state or visuals.");
                resumed = true; receipt.saveResumes++; observedCursor = ""; return;
            }
            Require(ui.Next(), "UI main advance failed."); receipt.mainBeats++;
        }

        void DriveCallback()
        {
            if (ui.Session.Phase == "Complete")
            {
                Require(receipt.callbackBeats == callback.Length && ui.Session.State.callbackConsumed && ui.Session.State.callbackReceiptIds.Count == 1, "Callback not read/consumed exactly once.");
                ValidateResult();
                string state = JsonUtility.ToJson(ui.Session.State);
                Require(!ui.VisitGaius(false) && JsonUtility.ToJson(ui.Session.State) == state, "Callback repeated with another world condition.");
                Require(receipt.saveResumes == 1 && receipt.screenshots.Count == 5, "Smoke evidence is incomplete.");
                Require(ui.SaveReview(), "Final review save failed.");
                Finish(true, ""); return;
            }
            Require(ui.Session.Phase == "Callback", "Unexpected life return phase.");
            if (!ui.CanContinue) return;
            var beat = ui.Session.CurrentBeat;
            Require(receipt.callbackBeats < callback.Length && JsonUtility.ToJson(beat) == JsonUtility.ToJson(callback[receipt.callbackBeats]), "Confirmed callback beat differs.");
            Require(!ui.Session.State.callbackConsumed, "Callback consumed early."); CheckRendered(beat);
            if (receipt.callbackBeats == callback.Length - 1 && !captured.Contains("callback")) { Capture("callback", "callback"); return; }
            Require(ui.Next(), "UI callback advance failed."); receipt.callbackBeats++;
        }

        void ValidateResult()
        {
            var state = ui.Session.State;
            Require(ui.Session.Validate(out string reason), "Invalid actual state: " + reason);
            Require(state.jobEvidenceCount == 1 && state.styleEvidenceCount == 1 && state.jobId == ui.Session.CurrentRole.jobId && state.styleAxis == "JP" && state.styleSide == "J", "Actual job/JP evidence mismatch.");
            Require(state.actualDepth == "DEEP" && state.actualActions.SequenceEqual(ui.Session.SelectedOutcome.actualActions) && state.npcNameKnown && !state.initialNameKnown && state.eventCompleted && state.completionReceiptIds.Count == 1, "Actual result/name/completion mismatch.");
        }

        void CheckRendered(C01ReworkBeat beat)
        {
            Require(ui.PresentedText == beat.text.Replace("[PLAYER_NAME]", ui.Session.State.playerName), "Actual OnGUI text differs.");
            Require(ui.PresentedSpeaker == (beat.speaker == "PLAYER" ? ui.Session.State.playerName : beat.speaker ?? ""), "Actual OnGUI speaker differs.");
        }
        void Capture(string label, string nextMode)
        {
            pendingLabel = label; pendingShot = Path.Combine(folder, label + ".png"); afterCapture = nextMode;
            captureFrame = Time.frameCount; captureDeadline = Time.realtimeSinceStartup + 15; stableLength = -1; stableFrames = 0;
            captured.Add(label); ScreenCapture.CaptureScreenshot(pendingShot); mode = "capture";
        }
        void CompleteCapture()
        {
            Require(Time.realtimeSinceStartup < captureDeadline, "ScreenCapture did not finish: " + pendingLabel);
            if (Time.frameCount <= captureFrame + 1 || !File.Exists(pendingShot)) return;
            int length = checked((int)new FileInfo(pendingShot).Length);
            if (length != stableLength || length < 512) { stableLength = length; stableFrames = 0; return; }
            if (++stableFrames < 2) return;
            var image = new Texture2D(2, 2);
            try
            {
                Require(image.LoadImage(File.ReadAllBytes(pendingShot)) && image.width == 1280 && image.height == 720, "ScreenCapture PNG is incomplete or has the wrong dimensions.");
                receipt.screenshots.Add(new Shot { label = pendingLabel, path = pendingShot, width = image.width, height = image.height, bytes = length });
            }
            finally { Destroy(image); }
            mode = afterCapture;
        }

        void Finish(bool pass, string failure)
        {
            if (finishing) return; finishing = true;
            try
            {
                if (folder == null) { Directory.CreateDirectory(output); folder = Path.Combine(output, "failed-" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(folder); receipt.runFolder = folder; }
                if (ui?.Session != null) File.WriteAllText(Path.Combine(folder, "final-state.json"), JsonUtility.ToJson(ui.Session.State, true));
                if (saveCaptured && File.Exists(savePath)) File.WriteAllBytes(Path.Combine(folder, "final-review-save.json"), File.ReadAllBytes(savePath));
            }
            catch (Exception error) { pass = false; failure += " | Evidence write: " + error.Message; }
            if (saveCaptured)
            {
                try
                {
                    if (saveExisted) File.WriteAllBytes(savePath, previousSave);
                    else if (File.Exists(savePath)) File.Delete(savePath); // Exact isolated review file only.
                    Require(saveExisted ? File.ReadAllBytes(savePath).SequenceEqual(previousSave) : !File.Exists(savePath), "Review save restoration did not preserve the previous bytes.");
                    receipt.reviewSaveRestored = true;
                }
                catch (Exception error)
                {
                    pass = false; failure += " | Review save restore: " + error.Message;
                    try { if (saveExisted && folder != null) File.WriteAllBytes(Path.Combine(folder, "recovery-original-review-save.bin"), previousSave); } catch { }
                }
            }
            receipt.runtimeExceptions = runtimeErrors.Count;
            if (runtimeErrors.Count != 0) { pass = false; failure += " | Runtime: " + runtimeErrors[0]; }
            receipt.status = pass ? "PASS" : "FAIL"; receipt.failure = failure; receipt.finishedUtc = DateTime.UtcNow.ToString("o");
            try { File.WriteAllText(Path.Combine(output, "player-smoke.json"), JsonUtility.ToJson(receipt, true)); }
            catch (Exception error) { pass = false; Debug.LogError("C01 player smoke receipt write failed: " + error.Message); }
            Application.logMessageReceived -= OnLog;
            Application.Quit(pass ? 0 : 1);
        }
        void Require(bool condition, string message) { receipt.assertions++; if (!condition) throw new InvalidOperationException(message); }
    }
}
