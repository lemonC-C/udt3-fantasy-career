#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UDT3.Core;
using UDT3.DebugTools;
using UDT3.Runtime;
using UDT3.State;
using UDT3.UI;

namespace UDT3.EditorTools
{
    [InitializeOnLoad]
    public static class EnergyBalanceAppliedSeedPlayAudit
    {
        const string Review = "D:/unity/project/UDT3/Review/energy_balance_apply_20261031";
        const string Key = "UDT3.EnergyBalanceApplied.SeedPlayAudit.";
        const string OverrideKey = "UDT3.Audit.SaveFileOverride";
        const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
        static HalfMonthPlanPlayTest life;
        static Receipt result;
        static string error = "";
        static int phase { get => SessionState.GetInt(Key + "phase", 0); set => SessionState.SetInt(Key + "phase", value); }
        static double start { get => SessionState.GetFloat(Key + "start", 0); set => SessionState.SetFloat(Key + "start", (float)value); }
        static double lastProgress { get => SessionState.GetFloat(Key + "progress", 0); set => SessionState.SetFloat(Key + "progress", (float)value); }
        static string cursor = "", birthdayCursor = "";
        static double birthdayReadyAt;
        static int birthdayDrawAt;
        static readonly HashSet<string> renderedBirthdayLines = new HashSet<string>();
        static readonly HashSet<string> cores = new HashSet<string>();
        [Serializable] sealed class Grant { public string stat; public int xp; }
        [Serializable] sealed class BonusSlot { public string activity, mode; public int baseGold, extraGold; public List<Grant> grants = new List<Grant>(); }

        [Serializable] sealed class Receipt
        {
            public string status = "RUNNING", failure = "", startedUtc, finishedUtc, stage, saveFile, runId;
            public string dialogueScreenshot, rewardScreenshot, homeScreenshot;
            public int assertions, activityReceipts, coreCompletions, diskResumes, nativeBirthdayLines, attendeeCount; public string repeatMenuScreenshot, frameDiagnostic; public int friendPortraitMask; public bool npcOnlyRowsVerified,newResultArtVerified; public bool entryFadeObserved,revealObserved,holdObserved,dimObserved,exitHoldObserved,resultRestartVerified; public double exitBlackAt; public int nativeSkipConfirmations, chiefSkipConfirmations, visitSkipConfirmations, gameplayChoiceStops;
            public int birthdayOffset = -1, nextOffset = -1, fatigueBefore, fatigueAfter = -1;
            public bool actualEditorPlay = true, c01Completed, firstCombatCompleted, birthdayCompleted, birthdayRewardPanelRendered;
            public bool birthdayBackgroundVisible, nativeHomeRendered, saveCursorPreserved, noDuplicateBirthday;
            public bool naturalBirthdayPathVerified, bonusPlanConfirmed, bonusMenuRendered, bonusRedDotRendered, bonusRainbowRendered;
            public bool bonusResumeVerified, workResultBonusRendered, learningResultBonusRendered, naturalLearningUiCovered;
            public string bonusWorkId = "", bonusLearnId = "", bonusNpcId = "", bonusStage = "", bonusMenuScreenshot;
            public int bonusSlotsCheckedMask, workBonusApplications, learningBonusApplications, learningDecoratorFixtureAssertions;
            public string learningCoverage = "Pending natural token eligibility inspection";
            public string learningDecoratorFixtureScope = "";
            public List<BonusSlot> bonusSlots = new List<BonusSlot>();
            public string limits = "Uses a fresh GUID audit save under the isolated audit company. Starts at Life with approved prologue memory fixture; drives public activity/Core/combat APIs and rendered native controls. Focus is C01 + mandatory combat + May31 birthday + mid-dialogue real PlayMode restart + next half-month home, then natural birthday WORK card border/dot, first/repeated paid result and another real restart preserving frozen remaining slots. LEARN natural UI is claimed only when same-NPC lesson was already eligible at the birthday; otherwise its actual root decorator/commit is checked in a separately labelled synthetic eligibility fixture, without changing the natural play state. Does not claim a full year, all Core branches, natural lesson unlocking, real pointer input, mobile or final balance approval.";
        }

        static EnergyBalanceAppliedSeedPlayAudit()
        {
            if (SessionState.GetBool(Key + "active", false))
            { EditorApplication.update += Tick; Application.logMessageReceived += Log; }
        }
        static void Check(bool condition, string reason)
        { if (result != null) result.assertions++; if (!condition) throw new InvalidOperationException(reason); }

        public static void Execute()
        {
            SessionState.SetBool(Key + "active", false); EditorApplication.update -= Tick;
            result = new Receipt { startedUtc = DateTime.UtcNow.ToString("o") };
            try
            {
                Check(Application.isBatchMode && Path.GetFullPath(Application.dataPath).Replace('\\', '/') ==
                    "D:/Temp/UDT3TrustQuestAudit_20261020/Assets", "Owned isolated clone required");
                Check(Application.companyName == "UDT3_AutomatedAudit", "Audit persistent-data company required");
                result.saveFile = "birthday_integration_audit_" + Guid.NewGuid().ToString("N") + ".json";
                SessionState.SetString(OverrideKey, result.saveFile);
                SessionState.SetBool(GameReleaseProfile.EditorSelectionKey, true);
                Check(GameReleaseProfile.SaveFileName == result.saveFile && !DemoExperiencePolicy.Enabled, "Audit save override or alpha selection unavailable");
                Check(Path.GetFileName(FlowSceneController.SavePath) == result.saveFile && !File.Exists(FlowSceneController.SavePath), "Audit must use a fresh unique slot");
                Directory.CreateDirectory(Review);
                string old = Review + "/play-audit.json";
                if (File.Exists(old)) File.Copy(old, old + "." + DateTime.UtcNow.Ticks + ".previous");
                EditorSceneManager.OpenScene(FlowSceneController.ScenePath(GameFlowScreen.Life), OpenSceneMode.Single);
                var template = UnityEngine.Object.FindObjectsByType<HalfMonthPlanPlayTest>(FindObjectsInactive.Include, FindObjectsSortMode.None).First();
                Check(template.ConfigureInitialIdentity("기력검수", 5, 31), "May31 identity fixture failed");
                var settings = new SerializedObject(template);
                settings.FindProperty("dialogueCharactersPerSecond").floatValue = 100000;
                var timing = settings.FindProperty("transitionSettings"); var end = timing.GetEndProperty(); var item = timing.Copy();
                while (item.NextVisible(true) && !SerializedProperty.EqualContents(item, end))
                    if (item.propertyType == SerializedPropertyType.Float) item.floatValue = 0;
                settings.ApplyModifiedPropertiesWithoutUndo();
                var view = EditorWindow.GetWindow(typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView"));
                view.position = new Rect(20, 20, 1280, 780); view.Show(); view.Focus();
                start = lastProgress = EditorApplication.timeSinceStartup; phase = 0;
                life = null; cursor = birthdayCursor = ""; error = ""; cores.Clear(); renderedBirthdayLines.Clear();
                SessionState.SetBool(Key + "active", true); Write();
                EditorApplication.update += Tick; Application.logMessageReceived += Log;
                EditorSettings.enterPlayModeOptionsEnabled = true;
                EditorSettings.enterPlayModeOptions = EnterPlayModeOptions.DisableDomainReload;
                EditorApplication.EnterPlaymode();
            }
            catch (Exception exception) { Finish(false, exception.ToString()); }
        }

        static void Log(string message, string trace, LogType type)
        { if (SessionState.GetBool(Key + "active", false) && (type == LogType.Error || type == LogType.Exception || type == LogType.Assert) && error == "") error = message; }
        static void Tick()
        {
            if (!SessionState.GetBool(Key + "active", false)) return;
            if (result == null) result = JsonUtility.FromJson<Receipt>(SessionState.GetString(Key + "receipt", "{}"));
            try
            {
                EditorApplication.QueuePlayerLoopUpdate();
                if (phase == 9 && !EditorApplication.isPlayingOrWillChangePlaymode)
                { SessionState.SetBool(Key + "active", false); SessionState.EraseString(OverrideKey); EditorApplication.Exit(result.status == "PASS" ? 0 : 1); return; }
                if (!string.IsNullOrEmpty(error)) throw new Exception(error);
                if (EditorApplication.timeSinceStartup - start > 720) throw new TimeoutException("Birthday play deadline: " + result.stage);
                if (!EditorApplication.isPlaying)
                { if (phase == 1) { phase = 2; EditorApplication.EnterPlaymode(); } return; }
                var flow = UnityEngine.Object.FindAnyObjectByType<FlowSceneController>();
                if (flow == null || !flow.IsReady || flow.ActiveLife == null) return;
                life = flow.ActiveLife; var run = life.LifeRunState; if (run == null) return;
                if (life.HalfMonthOffset == 2 && life.CurrentScreen == PlanScreen.Home && !life.IsScreenTransitioning &&
                    !life.IsChiefGuideInputLocked && !life.IsBirthdayPresentation && !life.IsMemoryGuidePending)
                {
                    Check(life.SaveLifeProgress("FIRST_YEAR_BALANCE_SEED"), "Seed checkpoint save");
                    Check(RunStateJsonSerializer.TrySerialize(run,out var seed), "Seed serialize");
                    File.WriteAllText(Review+"/actual-tutorial-seed.json",seed);
                    File.WriteAllText(Review+"/actual-tutorial-player.json",JsonUtility.ToJson(life.Player,true));
                    Finish(true, "");return;
                }

                Check(Path.GetFileName(life.LifeSavePath) == result.saveFile && Path.GetFileName(FlowSceneController.SavePath) == result.saveFile, "Storage escaped unique audit slot");
                Check(!life.IsSaveBlocked, "Save/restore blocked: " + life.Feedback);
                Check(run.PlayerState.Birthday == "05-31" && run.PlayerState.PlayerName == "기력검수", "Birthday/name fixture not bound before calendar placement");
                result.runId = run.RunId;
                string next = life.HalfMonthOffset + ":" + life.CurrentScreen + ":" + run.CurrentEventId.Value + ":" + run.CurrentNodeId.Value + ":" + life.Settlement?.NextSlotIndex + ":" + run.CombatProgress?.Phase + ":birthday=" + life.BirthdayLineIndex + ":" + life.IsBirthdayPresentation;
                if (next != cursor) { cursor = next; lastProgress = EditorApplication.timeSinceStartup; result.stage = next; Write(); }
                if (EditorApplication.timeSinceStartup - lastProgress > 50) throw new TimeoutException("Birthday play stalled: " + cursor + " | " + life.Feedback);
                if (phase == 2)
                {
                    Check(run.RunId == SessionState.GetString(Key + "run", "") && life.HalfMonthOffset == SessionState.GetInt(Key + "half", -1), "Restart lost run/date");
                    Check(JsonUtility.ToJson(run.Birthdays) == SessionState.GetString(Key + "birthday", "") && JsonUtility.ToJson(run.PlayerState) == SessionState.GetString(Key + "player", ""), "Restart changed birthday cursor/rewards/player");
                    bool bonusRestart = SessionState.GetString(Key + "restartKind", "birthday") == "bonus";
                    if (bonusRestart)
                    {
                        Check(!life.IsBirthdayPresentation && life.Settlement?.NextSlotIndex == 1 &&
                            JsonUtility.ToJson(run.LifeProgress) == SessionState.GetString(Key + "life", ""), "Bonus restart lost the frozen remaining plan");
                        result.bonusResumeVerified = true;
                    }
                    else if(SessionState.GetString(Key+"restartKind","")=="birthday-result")
                    {Check(life.IsBirthdayPresentation&&run.Birthdays.FindAt(5)?.RewardsCommitted==true,"Unacknowledged birthday result must restore without repeating rewards");result.resultRestartVerified=true;}
                    else Check(life.IsBirthdayPresentation && life.BirthdayLineIndex == SessionState.GetInt(Key + "line", -1), "Birthday presentation cursor not restored");
                    result.diskResumes++; result.saveCursorPreserved = true; phase = 0; birthdayCursor = ""; Write();
                }
                if (run.MemoryCards.Entries.Count == 0)
                {
                    var memory = Resources.Load<PrologueManuscript>("Prologue/ReturnDayContent").completionMemory;
                    Check(memory != null && memory.Complete, "Approved prologue fixture missing");
                    Check(run.MemoryCards.TryCapture(MemoryCardLibrary.Find(memory.cardId), memory.routeId, memory.sceneOccurrenceId, memory.completionEvidenceId, out _) == MemoryCaptureResult.Captured, "Prologue fixture capture");
                    Check(life.SaveLifeProgress("BIRTHDAY_AUDIT_PROLOGUE_FIXTURE"), "Prologue fixture save"); return;
                }
                var combat = flow.GetComponentInChildren<DemoCombatFlow>(true);
                if (life.IsBirthdayPresentation)
                {
                    Check(life.CoreHost?.IsCoreActive != true && combat?.Presenting != true, "Birthday overlapped active Core/combat UI");
                    DriveBirthday(flow); return;
                }
                foreach (var common in UnityEngine.Object.FindObjectsByType<CommonDialoguePlayback>(FindObjectsSortMode.None))
                    if (common.Active) { DriveSharedSkip(common); return; }
                if (combat != null && combat.Presenting) { DriveCombat(combat); return; }
                if (life.CoreHost?.IsCoreActive == true) { DriveCore(); return; }
                if (life.HalfMonthOffset >= 6)
                {
                    Check(life.HalfMonthOffset == 6 && result.birthdayCompleted && result.birthdayRewardPanelRendered && result.diskResumes >= 2, "Birthday was skipped before next plan");
                    Check(run.Birthdays.Occurrences.Count == 1 && run.Birthdays.Occurrences[0].RewardsCommitted, "Birthday completion duplicated or missing");
                    Check(run.EventStates.IsCompleted("EV_CORE_C01") && run.CombatProgress?.Phase == CombatFlowPhase.Completed, "C01/combat did not finish before birthday return");
                    Check(result.nativeBirthdayLines >= 3 && result.saveCursorPreserved, "Birthday UI/resume observations incomplete");
                    if (!result.naturalBirthdayPathVerified)
                    {
                        if (life.IsScreenTransitioning || life.CurrentScreen != PlanScreen.Home || life.PresentedHomeHudAlpha < .99f) return;
                        if (!VisibleControls().Any(x => x.label != null && x.label.text == "스케줄" &&
                            x.label.GetComponentInParent<UnityEngine.UI.Button>()?.IsInteractable() == true)) return;
                        result.noDuplicateBirthday = result.nativeHomeRendered = result.c01Completed = result.firstCombatCompleted = true;
                        result.nextOffset = life.HalfMonthOffset;
                        result.homeScreenshot = Review + "/birthday-next-home-" + run.RunId + ".png";
                        if (!CaptureReady(result.homeScreenshot)) return;
                        result.naturalBirthdayPathVerified = true; Write();
                    }
                    DriveBonusPlan(); return;
                }
                if (life.IsScreenTransitioning) return;
                if (life.IsChiefFirstGuidePopupOpen || life.IsChiefFreeGuidePopupOpen) { life.AcknowledgeChiefFirstGuide(); return; }
                if (life.IsChiefOnboardingPending)
                {
                    if (life.ChiefOnboardingNodeId == null) { if (life.OpenChiefOnboardingVisitPicker()) life.StartChiefOnboarding(); }
                    else if (life.IsChiefOnboardingChoosing) { Check(DialogueReaderUI.Existing==null||!DialogueReaderUI.Existing.Skipping,"Chief choice must stop skip before input"); result.gameplayChoiceStops++; life.ChooseChiefOnboarding(0); } else life.AdvanceChiefOnboarding(); return;
                }
                if (life.IsMemoryGuidePending)
                {
                    if (life.IsMemoryGuidePopupOpen) life.AcknowledgeMemoryGuide();
                    else if (life.CurrentScreen != PlanScreen.MemoryCards) life.OpenHomePanel(PlanScreen.MemoryCards);
                    else if (!life.IsMemoryGuideAwaitingSave) life.ToggleMemoryCard(run.MemoryCards.Entries[0].CardId);
                    else if (life.SaveMemoryDeck()) life.ReturnHome(); return;
                }
                if (life.IsDemoModalOpen)
                {
                    Set(life, "demoToastStarted", Time.realtimeSinceStartupAsDouble - 6);
                    if ((bool)Get(life, "demoFatigueGuide"))
                    { run.MemoryState.SetGlobalTag(new StableId("TAG_UI_DEMO_FATIGUE_GUIDE_V1_ACK"), true, out _); Set(life, "demoFatigueGuide", false); life.SaveLifeProgress("BIRTHDAY_AUDIT_FATIGUE_ACK"); }
                    return;
                }
                if (life.IsDeferredTrustQuestGuidePending)
                { if (life.CurrentScreen == PlanScreen.Home) life.OpenSchedule(); else life.AcknowledgeDeferredQuestGuide(); return; }
                if (life.IsVisitPresentation)
                {
                    var dialogue = life.RoutineDialogue;
                    if (dialogue != null && !dialogue.IsComplete && dialogue.CurrentNode.Kind == "Choice") { Check(DialogueReaderUI.Existing==null||!DialogueReaderUI.Existing.Skipping,"Visit choice must stop skip before input"); result.gameplayChoiceStops++; life.ChooseRoutineDialogueOption(dialogue.Choices[0].ChoiceId); }
                    else life.FinishVisitPresentation(); return;
                }
                if (life.Settlement == null) { Plan(); return; }
                if (life.IsActivityDayPresentation) life.CompleteActivityDayPresentation();
                if (life.IsGrowthAnimationPlaying) return;
                if (!life.Settlement.IsComplete) { if (life.CanAdvanceActivity) life.AdvanceActivity(); return; }
                if (!life.IsResultReviewComplete) return;
                result.activityReceipts = Math.Max(result.activityReceipts, life.HalfMonthOffset * 4 + life.Settlement.Receipts.Count);
                ClickNative("계속하기");
            }
            catch (Exception exception) { Finish(false, exception.ToString()); }
        }

        static void DriveSharedSkip(CommonDialoguePlayback common)
        {
            var ui=DialogueReaderUI.Existing;
            if(ui==null||!ReferenceEquals(Get(ui,"owner"),common)||!(bool)Get(ui,"ready"))return;
            if(!ui.Skipping)
            {
                if(Time.frameCount-(int)Get(ui,"choiceFrame")<=1)return;
                var button=(UnityEngine.UI.Button)Get(ui,"skipButton");
                if(!button.IsInteractable())return;
                button.onClick.Invoke();
                var confirm=(GameObject)Get(ui,"confirm");
                Check(confirm.activeSelf,"Actual shared skip button must open confirmation");
                confirm.GetComponentsInChildren<UnityEngine.UI.Button>(true)[0].onClick.Invoke();
                Check(ui.Skipping,"Actual shared confirmation must enable skip");
                result.nativeSkipConfirmations++;
                if(life.IsChiefOnboardingPending)result.chiefSkipConfirmations++;
                if(life.IsVisitPresentation)result.visitSkipConfirmations++;
                Write();
            }
            // Drive the same native playback dispatcher with explicit focus in batch mode.
            // Suppression/ready/choice guards and actual gameplay completion callbacks remain active.
            Set(ui,"nextSkip",-1f);
            ui.GetType().GetMethod("TickAutomaticPlayback",Private).Invoke(ui,new object[]{true});
        }
        static void DriveBirthday(FlowSceneController flow)
        {
            var run = life.LifeRunState;
            Check(life.HalfMonthOffset == 5, "Expected May31 C01-overlap birthday");
            result.birthdayOffset = life.HalfMonthOffset;
            if(life.IsBirthdayTransitioning)
            {
                double t=life.BirthdayTransitionElapsed;
                if(life.BirthdayVisualStage=="Entering")
                {
                    Check(Get(life,"birthdayReader")==null,"Birthday reader must not exist before intro completes");
                    if(t<1){result.entryFadeObserved=true;Check(!life.BirthdayBackgroundActive,"Outgoing art switched before black");}
                    else if(t<2)result.revealObserved=true;
                    else if(t<3){result.holdObserved=true;Check(life.PresentedBirthdayDimAlpha==0,"Birthday background hold must remain undimmed");}
                    else result.dimObserved=true;
                }
                else if(life.BirthdayVisualStage=="Exiting"&&t>=1)
                {
                    result.exitHoldObserved=true;
                    if(result.exitBlackAt<=0)result.exitBlackAt=EditorApplication.timeSinceStartup;
                    Check(life.PresentedBirthdayBlackAlpha>=.999f&&life.HalfMonthOffset==5,"Exit must hold full black before advancing calendar");
                }
                Write();return;
            }
            // Life backgrounds are rendered by SceneUiRenderer; the title's
            // legacy RawImage is deliberately inactive on the life screen.
            if(!VisibleControls().Any(x=>x.key!=null && x.key.Contains("DrawLifeBackground") &&
                x.group!=null && x.group.Contains("Birthday") && x.image!=null &&
                x.image.sprite==EventBackgroundCatalog.BirthdayOr(null) && x.image.enabled &&
                x.image.color.a>.01f && x.image.canvasRenderer.GetInheritedAlpha()>.01f)) return;
            result.birthdayBackgroundVisible = true;
            if (life.BirthdayLineIndex < 0)
            {
                var occurrence = run.Birthdays.Occurrences.Single();
                Check(occurrence.RewardsCommitted && run.PlayerState.Fatigue == 0, "Birthday recovery not committed exactly once");
                if (!VisibleControls().Any(x => x.group != null && x.group.Contains("Birthday") && x.label != null &&
                    x.key != null && x.key.Contains("BirthdayResultHeading") && x.label.text=="생일 축하 결과")) return;
                var shownResult=VisibleControls();
                var artwork=EventBackgroundCatalog.Load()?.birthdayResult;
                Check(artwork!=null&&artwork!=EventBackgroundCatalog.BirthdayOr(null),"Result must use separate anonymous gift illustration");
                if(!shownResult.Any(x=>x.key!=null&&x.key.Contains("BirthdayResultIllustration")&&x.image!=null&&x.image.sprite==artwork&&x.image.canvasRenderer.GetInheritedAlpha()>.01f))return;
                var names=shownResult.Where(x=>x.label!=null&&x.key!=null&&System.Text.RegularExpressions.Regex.IsMatch(x.key,@"BirthdayResultAffinity\d+Name")).OrderBy(x=>x.key,StringComparer.Ordinal).Select(x=>x.label.text).ToArray();
                var expectedNames=occurrence.Attendees.Where(x=>x!=null&&!x.IsFriend).Select(x=>(string)life.GetType().GetMethod("BirthdayResultParticipantName",Private).Invoke(life,new object[]{x.ParticipantId})).ToArray();
                Check(names.SequenceEqual(expectedNames),"Only attended general NPC familiarity rows may be shown");
                Check(!names.Any(x=>x=="우리야"||x=="드보라"||x=="디모데"),"Fixed friends must not appear in result familiarity rows");
                Check(shownResult.Any(x=>x.label!=null&&x.label.text=="참석 NPC 친밀도")== (expectedNames.Length>0),"NPC familiarity heading must match actual general guests");
                result.npcOnlyRowsVerified=result.newResultArtVerified=true;
                if(life.IsBirthdayResultAnimationPlaying)return;
                if(!VisibleControls().Any(x=>x.button!=null&&x.button.IsInteractable()&&x.label!=null&&x.label.text=="계속하기"))return;
                if(!result.resultRestartVerified)
                {
                    Check(life.SaveLifeProgress("BIRTHDAY_RESULT_RESTART_AUDIT"),"Save completed result before continuing");
                    SessionState.SetString(Key+"run",run.RunId);SessionState.SetInt(Key+"half",life.HalfMonthOffset);
                    SessionState.SetString(Key+"restartKind","birthday-result");SessionState.SetString(Key+"birthday",JsonUtility.ToJson(run.Birthdays));
                    SessionState.SetString(Key+"player",JsonUtility.ToJson(run.PlayerState));
                    Write();phase=1;life=null;EditorApplication.ExitPlaymode();return;
                }
                result.birthdayRewardPanelRendered = result.birthdayCompleted = true; result.fatigueAfter = run.PlayerState.Fatigue;
                foreach (var attendee in occurrence.Attendees)
                    Check(run.RelationStates.GetFamiliarityOrDefault(attendee.ParticipantId) == attendee.AffinityBefore + attendee.AffinityDelta, "Birthday affinity differs from committed amount");
                result.rewardScreenshot = Review + "/birthday-rewards-" + run.RunId + ".png";
                if (!CaptureReady(result.rewardScreenshot)) return;
                Check(life.DismissBirthdayRewards(), "Reward panel could not continue to next half-month"); Write(); return;
            }
            var active = run.Birthdays.Active;
            Check(active != null && active.HalfMonthOffset == 5 && !active.RewardsCommitted, "Birthday active cursor invalid");
            result.fatigueBefore = active.FatigueBefore; result.attendeeCount = active.Attendees.Count;
            string lineKey = active.OccurrenceId + ":" + active.LineIndex;
            if (birthdayCursor != lineKey)
            { birthdayCursor = lineKey; birthdayReadyAt = EditorApplication.timeSinceStartup + .1; birthdayDrawAt = life.DrawCount; life.RevealBirthdayLine(); return; }
            var reader = Get(life, "birthdayReader") as PrologueScreenView;
            if (reader == null || !reader.TextComplete) { life.RevealBirthdayLine(); return; }
            if (EditorApplication.timeSinceStartup < birthdayReadyAt || life.DrawCount <= birthdayDrawAt) return;
            if (!VisibleControls().Any(x => x.group != null && x.group.Contains("Birthday") && x.label != null &&
                x.key != null && x.key.Contains("BirthdayDialogue") && x.label.text == life.BirthdayPresentedText)) return;
            Check(BirthdayService.TryGetDialogue(active,out var birthdaySequence,out _),"Birthday dialogue catalog required for friend identity check");
            var spokenLine=birthdaySequence.Lines[active.LineIndex];
            int friendBit=spokenLine.SpeakerId=="FRIEND_URIYA"?1:spokenLine.SpeakerId=="FRIEND_DEBORAH"?2:spokenLine.SpeakerId=="FRIEND_TIMOTHY"?4:0;
            if(spokenLine.IsNarration||spokenLine.IsPlayer)Check(reader.PresentedPortrait==null,"Player and narration must have no portrait");
            if(friendBit!=0)
            {
                var expected=DialogueReaderUI.FindPortraitMedia(spokenLine.SpeakerId,flow.npcMedia)?.portraitSprite;
                Check(expected!=null&&reader.PresentedPortrait==expected,"Birthday friend must resolve its real authored portrait: "+spokenLine.SpeakerId);
                if(!VisibleControls().Any(x=>x.image!=null&&x.image.enabled&&x.image.sprite==expected&&x.image.canvasRenderer.GetInheritedAlpha()>.01f))return;
                var log=DialogueReaderUI.Existing?.History.LastOrDefault(x=>x.npcId==spokenLine.SpeakerId&&x.text==reader.PresentedText);
                if(log==null)return;
                Check(log.portrait==expected&&!log.isPlayer,"Friend log must retain matching portrait and NPC identity");
                if(!CaptureReady(Review+"/birthday-"+spokenLine.SpeakerId+"-"+run.RunId+".png"))return;
                result.friendPortraitMask|=friendBit;
            }
            if (renderedBirthdayLines.Add(lineKey)) { result.nativeBirthdayLines++; Write(); }
            if (string.IsNullOrEmpty(result.dialogueScreenshot)) result.dialogueScreenshot = Review + "/birthday-dialogue-" + run.RunId + ".png";
            if (!CaptureReady(result.dialogueScreenshot)) return;
            if (active.LineIndex >= 2 && result.diskResumes == 0)
            {
                Check(life.SaveLifeProgress("BIRTHDAY_AUDIT_REAL_RESTART"), "Birthday cursor checkpoint failed");
                SessionState.SetString(Key + "run", run.RunId); SessionState.SetInt(Key + "half", life.HalfMonthOffset);
                SessionState.SetString(Key + "restartKind", "birthday");
                SessionState.SetInt(Key + "line", active.LineIndex); SessionState.SetString(Key + "birthday", JsonUtility.ToJson(run.Birthdays));
                SessionState.SetString(Key + "player", JsonUtility.ToJson(run.PlayerState));
                Write(); phase = 1; life = null; EditorApplication.ExitPlaymode(); return;
            }
            life.AdvanceBirthdayLine();
        }

        static void DriveBonusPlan()
        {
            var run = life.LifeRunState;
            if (life.IsScreenTransitioning) return;
            if (life.IsDeferredTrustQuestGuidePending)
            { if (life.CurrentScreen == PlanScreen.Home) life.OpenSchedule(); else life.AcknowledgeDeferredQuestGuide(); return; }
            if (life.IsDemoModalOpen)
            {
                Set(life, "demoToastStarted", Time.realtimeSinceStartupAsDouble - 6);
                if ((bool)Get(life, "demoFatigueGuide"))
                { run.MemoryState.SetGlobalTag(new StableId("TAG_UI_DEMO_FATIGUE_GUIDE_V1_ACK"), true, out _); Set(life, "demoFatigueGuide", false); life.SaveLifeProgress("BIRTHDAY_BONUS_AUDIT_GUIDE_ACK"); }
                return;
            }
            if (string.IsNullOrEmpty(result.bonusWorkId))
            {
                foreach (var work in run.Birthdays.BonusTokens.Where(t => t.ModeId == "WORK" && !t.Consumed && t.ValidHalfMonthOffset == 6))
                {
                    var card = work.EligibleActivityIds.Select(id => life.Catalog.FindCard(id)).FirstOrDefault(c => c != null && life.IsActivityAvailable(c.ActivityId.Value));
                    if (card == null) continue;
                    var learn = run.Birthdays.BonusTokens.FirstOrDefault(t => t.ModeId == "LEARN" && t.NpcId == work.NpcId && !t.Consumed && t.ValidHalfMonthOffset == 6);
                    var lesson = learn?.EligibleActivityIds.Select(id => life.Catalog.FindCard(id)).FirstOrDefault(c => c != null && life.IsActivityAvailable(c.ActivityId.Value));
                    result.bonusWorkId = card.ActivityId.Value; result.bonusNpcId = work.NpcId;
                    if (lesson != null) { result.bonusLearnId = lesson.ActivityId.Value; break; }
                }
                Check(!string.IsNullOrEmpty(result.bonusWorkId), "No naturally available birthday work token after the actual first birthday");
                result.naturalLearningUiCovered = !string.IsNullOrEmpty(result.bonusLearnId);
                result.learningCoverage = result.naturalLearningUiCovered
                    ? "Natural same-NPC WORK+LEARN tokens, two repeated activities each"
                    : "No naturally unlocked same-NPC lesson at this first-birthday boundary. Natural WORK UI is tested; LEARN is a separate explicitly synthetic root-decorator/commit fixture, not an unlock/UI-playthrough claim.";
                result.bonusStage = "open-work"; Write();
            }
            if (!result.bonusPlanConfirmed)
            {
                if (result.bonusStage == "open-work")
                {
                    if (life.CurrentScreen == PlanScreen.Home) { Check(life.OpenSchedule(), "Open birthday bonus schedule"); return; }
                    Check(life.OpenSlotPicker(0) && life.ChooseActivityKind("WORK"), "Open birthday work menu");
                    result.bonusStage = "observe-work"; Write(); return;
                }
                if (result.bonusStage == "observe-work")
                {
                    var shown = VisibleControls();
                    string title = life.Catalog.FindCard(result.bonusWorkId).DisplayName;
                    if (!shown.Any(x => x.label != null && x.label.text == title)) return;
                    if (!shown.Any(x => x.key != null && x.key.Contains("ActivityNewDot_" + result.bonusWorkId))) return;
                    var frame=shown.Select(x=>x.GetComponent<RoundedRainbowFrame>()).FirstOrDefault(x=>x!=null&&x.isActiveAndEnabled);
                    if(frame==null)return;
                    Canvas.ForceUpdateCanvases();
                    var mesh=frame.canvasRenderer.GetMesh();
                    if(mesh==null)return;
                    int colored=mesh.colors32.Count(x=>x.a>0);
                    var cardImage=frame.transform.parent.GetComponent<UnityEngine.UI.Image>();
                    Check(cardImage!=null,"Rainbow must attach directly to its visible card Image");
                    var frameCorners=new Vector3[4];var cardCorners=new Vector3[4];
                    frame.rectTransform.GetWorldCorners(frameCorners);cardImage.rectTransform.GetWorldCorners(cardCorners);
                    for(int corner=0;corner<4;corner++)Check(Vector3.Distance(frameCorners[corner],cardCorners[corner]+cardImage.transform.TransformVector(new Vector3(corner<2?-1:1,corner==0||corner==3?-1:1)*(float)Get(frame,"logicalScale")))<.1f,"Rainbow must expand each card edge by one logical unit");
                    var baseRun=shown.FirstOrDefault(x=>x.key!=null&&x.key.Contains("BirthdayActivityWageBase")&&x.label!=null);
                    var finalRun=shown.FirstOrDefault(x=>x.key!=null&&x.key.Contains("BirthdayActivityWageFinal")&&x.label!=null);
                    Check(baseRun!=null&&finalRun!=null,"Native birthday wage must show base and final amount runs");
                    Check(baseRun.label.fontStyle==FontStyle.Normal&&finalRun.label.fontStyle==FontStyle.Bold,"Only increased wage amount is bold");
                    Check(baseRun.label.text.StartsWith("돈 +")&&baseRun.label.text.TrimEnd().EndsWith("→")&&finalRun.label.text.EndsWith("G"),"Native wage arrow format incorrect");
                    Check(!shown.Any(x=>x.label!=null&&x.label.text.Contains("생일 임금")),"Removed birthday wage explanation must not render");
                    Check(baseRun.label.preferredWidth<=baseRun.label.rectTransform.rect.width+1&&finalRun.label.preferredWidth<=finalRun.label.rectTransform.rect.width+1,"Native wage runs must fit");
                    result.frameDiagnostic="vertices="+mesh.vertexCount+" colored="+colored+" rect="+frame.rectTransform.rect+" graphic="+frame.color+" renderer="+frame.canvasRenderer.GetColor()+" inherited="+frame.canvasRenderer.GetInheritedAlpha()+" cull="+frame.canvasRenderer.cull+" depth="+frame.depth+" materials="+frame.canvasRenderer.materialCount+" bounds="+mesh.bounds;
                    Write();
                    Check(colored>0&&frame.canvasRenderer.GetInheritedAlpha()>.01f&&!frame.canvasRenderer.cull,"Rainbow must have a nontransparent visible native mesh: "+result.frameDiagnostic);
                    Check(life.HasBirthdayActivityBonus(result.bonusWorkId), "Visible birthday card lost available entitlement");
                    result.bonusMenuRendered = result.bonusRedDotRendered = result.bonusRainbowRendered = true;
                    result.bonusMenuScreenshot = Review + "/birthday-work-menu-" + run.RunId + ".png";
                    if (!CaptureReady(result.bonusMenuScreenshot)) return;
                    Check(life.PickActivityAndReturn(result.bonusWorkId), "Select first birthday work");
                    result.bonusStage = "open-repeat"; Write(); return;
                }
                if(result.bonusStage=="open-repeat")
                {
                    Check(life.OpenSlotPicker(1)&&life.ChooseActivityKind("WORK"),"Open later picker after birthday reservation");
                    result.bonusStage="observe-repeat";Write();return;
                }
                if(result.bonusStage=="observe-repeat")
                {
                    var card=life.Catalog.FindCard(result.bonusWorkId);
                    if(!VisibleControls().Any(x=>x.label!=null&&x.label.text==card.DisplayName))return;
                    Check(!life.HasBirthdayActivityBonus(result.bonusWorkId),"Reserved birthday border must disappear in later picker");
                    Check(life.BirthdayActivityBonusPreviewText(result.bonusWorkId)=="","Reserved birthday preview must disappear in later picker");
                    Check(life.BirthdayPlanBonusPreviewText(0)=="돈 +25%","First chosen plan slot must show its birthday wage bonus");
                    Check(!VisibleControls().Any(x=>x.key!=null&&x.key.Contains("ActivityNewDot_"+result.bonusWorkId)),"Reserved birthday dot must disappear in later picker");
                    result.repeatMenuScreenshot=Review+"/birthday-reserved-menu-"+run.RunId+".png";
                    if(!CaptureReady(result.repeatMenuScreenshot))return;
                    Check(life.PickActivityAndReturn(result.bonusWorkId),"Pick repeated activity from its already open menu");
                    result.bonusStage="fill-rest";Write();return;
                }
                if (result.bonusStage == "fill-rest")
                {
                    Check(life.Plan.GetSlot(1)==result.bonusWorkId,"Repeated activity must remain in the second draft slot");
                    string filler = life.Catalog.Cards.First(c => c.ModeId.Value == "TRAIN_SELF" && life.IsActivityAvailable(c.ActivityId.Value)).ActivityId.Value;
                    string rest = life.Catalog.Cards.First(c => c.ModeId.Value == "REST_HOME").ActivityId.Value;
                    PickBonusSlot(2, result.naturalLearningUiCovered ? result.bonusLearnId : filler);
                    PickBonusSlot(3, result.naturalLearningUiCovered ? result.bonusLearnId : rest);
                    string before = JsonUtility.ToJson(run.Birthdays);
                    result.bonusSlots.Clear();
                    for (int slot = 0; slot < 4; slot++)
                    {
                        var card = life.Catalog.FindCard(life.Plan.GetSlot(slot));
                        var baseline = new BonusSlot { activity = card.ActivityId.Value, mode = card.ModeId.Value };
                        foreach (var grant in life.GetActivityGrowthInput(card.ActivityId.Value).XpGrants)
                            baseline.grants.Add(new Grant { stat = grant.StatId, xp = grant.Xp });
                        result.bonusSlots.Add(baseline);
                    }
                    Check(life.ConfirmPlan(), "Confirm actual birthday bonus plan: " + life.Feedback);
                    Check(before == JsonUtility.ToJson(run.Birthdays) && run.Birthdays.BonusTokens.All(t => !t.Consumed), "Plan confirmation consumed a birthday token");
                    for (int slot = 0; slot < 4; slot++)
                    {
                        var baseline = result.bonusSlots[slot]; var change = life.Settlement.ResourceChanges[slot];
                        baseline.baseGold = change.BaseGoldDelta; baseline.extraGold = slot == 0 ? change.BaseGoldDelta / 4 : 0;
                        Check(change.BonusGoldDelta == baseline.extraGold && (slot != 0 || baseline.extraGold > 0), "The actual root work reservation did not freeze only the first +25% wage");
                        var frozen = life.Settlement.Entries[slot];
                        Check(frozen.XpGrants.Count == baseline.grants.Count, "Frozen grant identities changed");
                        for (int grant = 0; grant < baseline.grants.Count; grant++)
                            Check(frozen.XpGrants[grant].StatId == baseline.grants[grant].stat && frozen.XpGrants[grant].Xp ==
                                baseline.grants[grant].xp + (result.naturalLearningUiCovered && slot == 2 ? baseline.grants[grant].xp / 4 : 0),
                                "Actual root XP decorator did not reserve the first lesson only");
                    }
                    result.bonusPlanConfirmed = true; result.bonusStage = "execute"; Write(); return;
                }
            }
            if (life.Settlement.NextSlotIndex == 0)
            { Check(life.ApplySlotXp(life.Plan, 0), "Execute first actual root birthday activity: " + life.Feedback); return; }
            if (life.IsActivityDayPresentation) life.CompleteActivityDayPresentation();
            if (life.IsGrowthAnimationPlaying) return;
            int last = life.Settlement.NextSlotIndex - 1;
            if (life.ResultActivitySlot != last || life.LastActivityMediaRect.width <= 0) return;
            var expected = result.bonusSlots[last]; var receipt = life.Settlement.Receipts[last];
            int xpExtra = result.naturalLearningUiCovered && last == 2 ? expected.grants.Sum(g => g.xp / 4) : 0;
            bool extraLabel = VisibleControls().Any(c => c.label != null && c.label.text.StartsWith("생일 추가 +", StringComparison.Ordinal));
            if ((expected.extraGold > 0 || xpExtra > 0) && !extraLabel) return;
            if ((result.bonusSlotsCheckedMask & (1 << last)) == 0)
            {
                Check(receipt.ResourceChange.BaseGoldDelta == expected.baseGold && receipt.ResourceChange.BonusGoldDelta == expected.extraGold,
                    "Paid birthday wage differs from the confirmed first-slot reservation");
                Check(receipt.StatChanges.Count == expected.grants.Count, "Paid XP stat count changed");
                for (int i = 0; i < expected.grants.Count; i++)
                    Check(receipt.StatChanges[i].StatId == expected.grants[i].stat && receipt.StatChanges[i].AwardedXp ==
                        expected.grants[i].xp + (result.naturalLearningUiCovered && last == 2 ? expected.grants[i].xp / 4 : 0), "Paid birthday XP differs from the first lesson's reservation");
                Check(expected.extraGold > 0 || xpExtra > 0 || !extraLabel, "Repeated activity retained a stale birthday-extra result label");
                if (expected.extraGold > 0) { result.workResultBonusRendered = true; result.workBonusApplications++; }
                if (xpExtra > 0) { result.learningResultBonusRendered = true; result.learningBonusApplications++; }
                result.bonusSlotsCheckedMask |= 1 << last; Write();
            }
            if (last == 0 && !result.bonusResumeVerified)
            {
                Check(life.SaveLifeProgress("BIRTHDAY_BONUS_AUDIT_RESTART"), "Save first paid bonus");
                SessionState.SetString(Key + "restartKind", "bonus"); SessionState.SetString(Key + "run", run.RunId);
                SessionState.SetInt(Key + "half", life.HalfMonthOffset); SessionState.SetString(Key + "birthday", JsonUtility.ToJson(run.Birthdays));
                SessionState.SetString(Key + "player", JsonUtility.ToJson(run.PlayerState)); SessionState.SetString(Key + "life", JsonUtility.ToJson(run.LifeProgress));
                Write(); phase = 1; life = null; EditorApplication.ExitPlaymode(); return;
            }
            if (!life.Settlement.IsComplete)
            { if (life.CanAdvanceActivity) ClickNative("다음"); return; }
            if (!life.IsResultReviewComplete) return;
            Check(result.bonusSlotsCheckedMask == 15 && result.workBonusApplications == 1 && result.bonusResumeVerified && result.diskResumes == 3,
                "Natural birthday work UI/duplicate/frozen-restart verification incomplete");
            if (result.naturalLearningUiCovered)
                Check(result.learningBonusApplications == 1 && result.learningResultBonusRendered, "Natural lesson bonus UI incomplete");
            else
            {
                var audit = typeof(EnergyBalanceAppliedSeedPlayAudit).Assembly.GetType("UDT3.EditorTools.BirthdayLearningDecoratorAudit", true);
                var method = audit.GetMethod("Run", BindingFlags.Static | BindingFlags.Public);
                string beforeFixture = JsonUtility.ToJson(run);
                result.learningDecoratorFixtureAssertions = (int)method.Invoke(null, new object[] { life.Catalog, Get(life, "resourceDefinition") });
                Check(result.learningDecoratorFixtureAssertions > 0, "Separate root learning decorator fixture did not run");
                Check(beforeFixture == JsonUtility.ToJson(run), "Synthetic learning fixture changed the natural play state");
                result.learningDecoratorFixtureScope = (string)audit.GetField("Scope", BindingFlags.Static | BindingFlags.Public).GetValue(null);
            }
            Check(result.npcOnlyRowsVerified&&result.newResultArtVerified,"Result presentation coverage incomplete"); Check(result.entryFadeObserved&&result.revealObserved&&result.holdObserved&&result.dimObserved&&result.exitHoldObserved&&result.resultRestartVerified,"Birthday entry/result-restore/exit timing coverage incomplete"); Check(EditorApplication.timeSinceStartup-result.exitBlackAt>=.9,"Black hold must last one second before next home"); Check(result.friendPortraitMask==7,"All three birthday friends must render and record actual portraits"); Check(result.chiefSkipConfirmations>0&&result.visitSkipConfirmations>0&&result.gameplayChoiceStops>0,"Actual onboarding and visit skip/choice coverage missing"); Finish(true, "");
        }
        static void PickBonusSlot(int slot, string id)
        {
            Check(life.OpenSlotPicker(slot), "Open bonus activity slot " + slot);
            Check(life.ChooseActivityKind(life.Catalog.FindCard(id).ModeId.Value), "Open bonus activity category");
            if (life.Plan.GetSlot(slot) != id || life.IsActivityPopupOpen)
                Check(life.PickActivityAndReturn(id), "Choose actual bonus activity: " + id + " / " + life.Feedback);
        }

        static SceneUiControl[] VisibleControls() => UnityEngine.Object.FindObjectsByType<SceneUiControl>(FindObjectsInactive.Exclude, FindObjectsSortMode.None)
            .Where(x => x.gameObject.activeInHierarchy && (x.label == null || (x.label.enabled && x.label.canvasRenderer.GetInheritedAlpha() > .01f))).ToArray();
        static bool CaptureReady(string path)
        { if (File.Exists(path)) return new FileInfo(path).Length > 0; ScreenCapture.CaptureScreenshot(path); return false; }

        static void Plan()
        {
            if (life.IsChiefGuidedSelectionPending)
            {
                string mode = life.ChiefActiveGuideModeId;
                if (life.CurrentScreen == PlanScreen.Home) { life.OpenSchedule(); return; }
                if (life.CurrentScreen == PlanScreen.Calendar) { life.OpenSlotPicker(life.ChiefGuideSlotIndex); return; }
                if (!life.IsActivityPopupOpen) { life.ChooseActivityKind(mode); return; }
                foreach (var card in life.Catalog.Cards.Where(x => x.ModeId.Value == mode).OrderBy(x => x.ActivityId.Value == "ACT_VISIT_BLACKSMITH" ? 0 : 1))
                    if (life.PickActivityAndReturn(card.ActivityId.Value)) return;
                return;
            }
            if (life.CurrentScreen != PlanScreen.Calendar && !life.IsActivityPopupOpen)
            { if (life.CurrentScreen == PlanScreen.ActivityKinds) life.BackToCalendar(); else life.OpenSchedule(); return; }
            string[] modes = life.HalfMonthOffset == 5 ? new[] { "WORK", "TRAIN_SELF", "TRAIN_SELF", "TRAIN_SELF" }
                : new[] { "WORK", "TRAIN_SELF", "VISIT", "REST_HOME" };
            for (int slot = 0; slot < 4; slot++)
            {
                if (life.IsChiefGuidedSlotLocked(slot)) continue;
                Check(life.OpenSlotPicker(slot), "Open activity slot: " + life.Feedback);
                bool chosen = false;
                foreach (string mode in new[] { modes[slot], "TRAIN_SELF", "REST_HOME" })
                {
                    if (!life.ChooseActivityKind(mode)) continue;
                    if (life.CurrentScreen == PlanScreen.Calendar) { chosen = true; break; }
                    foreach (var card in life.Catalog.Cards.Where(x => x.ModeId.Value == mode).OrderBy(x => x.ActivityId.Value))
                        if (life.PickActivityAndReturn(card.ActivityId.Value)) { chosen = true; break; }
                    if (chosen) break;
                    if (life.IsActivityPopupOpen) Check(life.CloseActivityPopup(), "Close unaffordable list");
                }
                Check(chosen, "No affordable activity: " + life.Feedback);
            }
            Check(life.ExecuteSelectedPlan(), "Execute plan: " + life.Feedback);
        }
        static bool ClickNative(string text)
        { var button = VisibleControls().FirstOrDefault(x => x.button != null && x.label != null && x.label.text == text && x.button.IsInteractable()); if (button == null) return false; button.button.onClick.Invoke(); return true; }
        static void DriveCore()
        {
            var host = life.CoreHost; var view = host.ProductionCoreUi;
            if (view == null || view.DrawCount == 0) return;
            var node = host.CoreRunner.CoreEvent.FindNode(life.LifeRunState.CurrentNodeId.Value);
            view.StepTextReveal(100, true);
            if (node.NodeType.Value == CoreNodeTypeIds.Complete)
            {
                if (cores.Add(host.CoreRunner.CoreEvent.EventId.Value)) { result.coreCompletions++; Write(); }
                if (host.CoreRunner.UsesDeferredPerformance) view.TryAdvancePresentation(); else ClickNative("계속"); return;
            }
            if (!view.IsChoicePopupReady) { view.TryAdvancePresentation(); return; }
            if (node.NodeType.Value == CoreNodeTypeIds.ResponsibilityChoice)
            { var choices = host.CoreRunner.CoreEvent.FindResponsibilityChoiceSet(node.ChoiceSetId.Value); view.TrySelectResponsibility(choices.Options[0].BranchId); }
            else if (node.NodeType.Value == CoreNodeTypeIds.StyleChoice) view.TrySelectStyle(true);
            else if (CoreNodeTypeIds.RequiresStatResolution(node.NodeType.Value)) view.TryResolveStatGate(false);
        }
        static void DriveCombat(DemoCombatFlow flow)
        {
            var state = life.LifeRunState.CombatProgress;
            if (flow.EntryNarrationPending) { Set(flow, "revealTime", 1000f); flow.ContinuePresentation(); return; }
            if (state.Phase != CombatFlowPhase.Battle) { Set(flow, "revealTime", 1000f); flow.ContinuePresentation(); return; }
            var battle = flow.Battle; if (battle == null) return;
            if (battle.IsCombatGuideActive) { battle.ContinueCombatGuide(); return; }
            if (battle.ShowingIntro) { battle.StartEncounter(); return; }
            if (battle.IsCombatInputBlocked) return;
            if (battle.ShowingOutcome) { ClickNative("계속"); return; }
            if (battle.ResultPending) { battle.AdvanceTurn(); return; }
            if (battle.ChooseAxis(CombatAxis.Execution)) battle.ConfirmReviewPrimary();
        }
        static object Get(object target, string name) => target.GetType().GetField(name, Private).GetValue(target);
        static void Set(object target, string name, object value) => target.GetType().GetField(name, Private).SetValue(target, value);
        static void Write()
        { if (result == null) return; string json = JsonUtility.ToJson(result, true); SessionState.SetString(Key + "receipt", json); File.WriteAllText(Review + "/play-audit.json", json); }
        static void Finish(bool pass, string failure)
        {
            if (phase == 9) return;
            if (result == null) result = new Receipt { startedUtc = DateTime.UtcNow.ToString("o") };
            result.status = pass ? "PASS" : "FAIL"; result.failure = failure; result.finishedUtc = DateTime.UtcNow.ToString("o");
            Directory.CreateDirectory(Review); Write(); Application.logMessageReceived -= Log; phase = 9;
            if (!pass) Debug.LogError("[UDT3 Birthday Play] " + failure); else Debug.Log("[UDT3 Birthday Play] C01/combat/birthday/resume/next-home PASS");
            if (EditorApplication.isPlayingOrWillChangePlaymode) EditorApplication.ExitPlaymode();
            else { SessionState.SetBool(Key + "active", false); SessionState.EraseString(OverrideKey); EditorApplication.Exit(pass ? 0 : 1); }
        }
    }
}
#endif
