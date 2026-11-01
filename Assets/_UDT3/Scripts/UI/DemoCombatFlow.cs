using System;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;
using UDT3.DebugTools;

namespace UDT3.UI
{
    [Serializable] public sealed class DemoCombatContent
    {
        public string triggerEventId, blueprintResource, statRulesResource;
        public string BlueprintResourceForRelease(bool fullAlpha)=>fullAlpha?"Combat/FullAlphaFirstEncounter":blueprintResource;
        public string retreatNotice, faintNotice, recoveryNpcId;
        public string[] recoveryLines;
        public string endingNarration, endingThanks;
        public string entryNarration, entryNarrationCompletedTag;
        public float entryBattleFadeSeconds=1;
        public float battleExitFadeSeconds=2,endingThanksHoldSeconds=5,endingThanksFadeSeconds=1;
        public bool resultRewardPolicyConfirmed;
    }
    /// <summary>Demo scene orchestration. Combat calculations and life ledgers stay generic.</summary>
    public sealed class DemoCombatFlow : MonoBehaviour
    {
        private HalfMonthPlanPlayTest life;
        private FlowSceneController flow;
        private MemoryCombatPlayTest battle;
        private DemoCombatContent content;
        private CombatFlowPhase lastPhase;
        private int lastPage=-1;
        private bool presenting, startedPhase, quitRequested;
        private double phaseStarted, noticeReady;
        private float revealTime;
        private string failure;
        private Texture2D rounded;
        private bool entryNarrationPending;
        private bool endingMusicFadeStarted;
        private DemoCombatAudio demoAudio;
        public bool QuitRequested=>false;
        public bool ReturnToTitleRequested=>quitRequested;
        public bool EntryNarrationPending => entryNarrationPending;
        private RunCombatState State => life?.LifeRunState?.CombatProgress;
        public bool Presenting => presenting;
        public MemoryCombatPlayTest Battle => battle;
        public bool CanPresentBattle(MemoryCombatPlayTest view) => view!=null && battle==view &&
            State?.Phase==CombatFlowPhase.Battle && !entryNarrationPending && life!=null &&
            !life.IsSaveBlocked && string.IsNullOrEmpty(failure);
        public bool IsBattleMenuReady => presenting && State?.Phase==CombatFlowPhase.Battle &&
            !entryNarrationPending && battle!=null && battle.enabled && !battle.IsCombatInputBlocked &&
            life!=null && !life.IsSaveBlocked;
        public void Initialize(FlowSceneController owner,HalfMonthPlanPlayTest active)
        {
            flow=owner;life=active;
            var asset=Resources.Load<TextAsset>("Combat/DemoFlow");
            if(asset==null)throw new InvalidOperationException("데모 전투 흐름 데이터가 없습니다.");
            content=JsonUtility.FromJson<DemoCombatContent>(asset.text);
            demoAudio=Resources.Load<DemoCombatAudio>("Combat/DemoCombatAudio");
        }
        private void Update()
        {
            if(life==null || !string.IsNullOrEmpty(failure))return;
            if(life.LifeRunState==null && !TryRestoreLifeOwner())return;
            if(content==null){
                try{Initialize(flow,life);}catch(Exception e){Fail("전투 화면 복원 실패: "+e.Message);return;}
            }
            if(life.IsBirthdayPresentation)
            {
                presenting=false;if(battle!=null)battle.enabled=false;
                if(!life.enabled)life.ResumeFromCore();
                return;
            }
            if(State==null)
            {
                if(life.HasPendingCoreXpReward)return;
                if(life.IsSaveBlocked || life.LifeRunState.LifeCoreVisitActive || life.CoreHost?.IsCoreActive==true ||
                    life.LifeRunState.CurrentEventId.Value!=content.triggerEventId ||
                    !life.LifeRunState.EventStates.IsCompleted(content.triggerEventId) ||
                    life.LifeRunState.MemoryState.FindEventMemoryRecord(content.triggerEventId)?.CompletedAtHalfMonthIndex!=life.HalfMonthOffset ||
                    life.Settlement?.IsComplete!=true)return;
                TryBegin();
            }
            if(State==null)return;
            if(!DemoExperiencePolicy.Enabled && State.Phase==CombatFlowPhase.Completed)
            {
                if(life.IsSaveBlocked)return;
                // A restored terminal checkpoint may have lost this transient presentation flag.
                // Only reclaim the introduction's immediate return, never a later Core's owner.
                bool immediateReturn=life.HalfMonthOffset==State.SourceHalfMonth+1 &&
                    life.LifeRunState.CurrentEventId.Value==content.triggerEventId &&
                    !life.LifeRunState.LifeCoreVisitActive && life.CoreHost?.IsCoreActive!=true;
                if(!presenting){if(immediateReturn && !life.enabled)life.ResumeFromCore();return;}
                presenting=false;
                if(battle!=null){Destroy(battle.gameObject);battle=null;}
                if(!life.LifeRunState.LifeCoreVisitActive && life.CoreHost?.IsCoreActive!=true)life.ResumeFromCore();
                return;
            }
            if(State.Phase==CombatFlowPhase.AdvanceCalendar && life.TryOpenBirthdayAfterCombat())
            {
                presenting=false;if(battle!=null)battle.enabled=false;
                if(!life.enabled)life.ResumeFromCore();
                return;
            }
            presenting=true;life.enabled=false;
            if(life.IsSaveBlocked){if(battle!=null)battle.enabled=false;return;}
            if(State.Phase==CombatFlowPhase.AdvanceCalendar)
            {
                if(life.HasPendingCombatRecoveryAffinity)
                {
                    life.TickCombatRecoveryAffinityToast();
                    return;
                }
                if(!life.AdvanceAfterCombat(DemoExperiencePolicy.Enabled))Fail("전투 후 다음 반달로 이동하지 못했습니다.");
                return;
            }
            if(!startedPhase || lastPhase!=State.Phase || lastPage!=State.RecoveryPage)
            {
                bool phaseChanged=!startedPhase || lastPhase!=State.Phase;
                startedPhase=true;lastPhase=State.Phase;lastPage=State.RecoveryPage;
                if(phaseChanged){phaseStarted=Time.realtimeSinceStartupAsDouble;endingMusicFadeStarted=false;}
                noticeReady=Time.realtimeSinceStartupAsDouble+.3;revealTime=0;
                if(phaseChanged)entryNarrationPending=ShouldPresentEntryNarration();
                if(battle!=null)battle.enabled=State.Phase==CombatFlowPhase.Battle;
                if(State.Phase==CombatFlowPhase.Battle && !entryNarrationPending && battle==null) {
                    try {CreateBattle();}catch(Exception e){Fail("전투 화면 복원 실패: "+e.Message);}
                }
            }
            if(State.Phase==CombatFlowPhase.Battle && !entryNarrationPending){
                // The Unity object survives a domain reload while its plain C# session and callbacks do not.
                if(battle!=null && battle.Session==null){if(!TryRebindBattle(battle))return;}
                else if(battle==null){
                    try{CreateBattle();}catch(Exception e){Fail("전투 화면 복원 실패: "+e.Message);}
                }
                if(battle!=null)return;
            }
            bool held=(UnityEngine.InputSystem.Mouse.current?.leftButton.isPressed??false) ||
                (UnityEngine.InputSystem.Touchscreen.current?.primaryTouch.press.isPressed??false);
            revealTime+=Time.unscaledDeltaTime*(held?4:1);
            bool released=(UnityEngine.InputSystem.Mouse.current?.leftButton.wasReleasedThisFrame??false) ||
                (UnityEngine.InputSystem.Touchscreen.current?.primaryTouch.press.wasReleasedThisFrame??false);
            if(released)ContinuePresentation();
            if((State.Phase==CombatFlowPhase.RetreatNotice || State.Phase==CombatFlowPhase.FaintNotice) &&
                Time.realtimeSinceStartupAsDouble-phaseStarted>=5)ContinuePresentation();
            // Input can advance the phase after its clock was synchronized above. Enter the
            // new phase next frame so narration dwell time cannot expire the thanks screen.
            if(!startedPhase || lastPhase!=State.Phase || lastPage!=State.RecoveryPage)return;
            if(State.Phase==CombatFlowPhase.EndingThanks){
                float elapsed=(float)(Time.realtimeSinceStartupAsDouble-phaseStarted);
                if(elapsed>=content.endingThanksHoldSeconds && !endingMusicFadeStarted){
                    endingMusicFadeStarted=true;FlowSession.Get().BeginSceneTransition(content.endingThanksFadeSeconds);
                }
                if(elapsed>=content.endingThanksHoldSeconds+content.endingThanksFadeSeconds && State.AdvanceEnding())
                    life.SaveLifeProgress("DEMO_ENDING_COMPLETED");
            }
            if(State.Phase==CombatFlowPhase.Completed && !life.IsSaveBlocked && !quitRequested){quitRequested=true;StartCoroutine(ReturnDemoToTitle());}
        }
        private bool ShouldPresentEntryNarration()
        {
            if(State.Phase!=CombatFlowPhase.Battle || string.IsNullOrWhiteSpace(content.entryNarration) ||
                string.IsNullOrWhiteSpace(content.entryNarrationCompletedTag) ||
                life.LifeRunState.MemoryState.ContainsGlobalTag(content.entryNarrationCompletedTag))return false;
            // Old saves with decisions resume the battle directly; do not replay an introduction mid-fight.
            return State.TryReplay(out var restored)&&restored.Receipts.Count==0;
        }
        private void TryBegin()
        {
            try {
                var blueprint=OrdinaryCombatBlueprint.FromJson(Resources.Load<TextAsset>(content.BlueprintResourceForRelease(GameReleaseProfile.IsFullAlpha)).text);
                var rules=CombatStatConversionDefinition.FromJson(Resources.Load<TextAsset>(content.statRulesResource).text);
                // Stable 32-bit mixing; resolve once, then save the complete definition (never reroll on resume).
                uint value=unchecked((uint)life.LifeRunState.RunSeed ^ (uint)life.HalfMonthOffset*0x9e3779b9u);
                foreach(char c in blueprint.Id)value=unchecked((value^c)*16777619u);
                value^=value>>16;value=unchecked(value*0x7feb352du);value^=value>>15;
                int bonus=blueprint.MinimumVigorBonus+(int)(value%(uint)((long)blueprint.MaximumVigorBonus-blueprint.MinimumVigorBonus+1));
                if(!CombatRunSnapshotBuilder.TryCapture(life.LifeRunState,rules,blueprint,bonus,MemoryCardLibrary.Find,out var input,out string reason))
                    throw new InvalidOperationException(reason);
                if(!life.LifeRunState.TryBeginCombat(RunCombatState.Create(input,life.HalfMonthOffset)))throw new InvalidOperationException("전투 상태 생성 실패");
                life.SaveLifeProgress("COMBAT_ENTERED");
            } catch(Exception e){Fail("전투 진입을 확인해 주세요. "+e.Message);}
        }
        private void CreateBattle()
        {
            var root=new GameObject("Demo Memory Combat");root.SetActive(false);root.transform.SetParent(transform,false);
            battle=root.AddComponent<MemoryCombatPlayTest>();
            ConfigureBattleView(battle);
            root.SetActive(true);
            if(battle.ShowingOutcome && battle.Session.IsFinished)FinishBattle();
            // The combat view owns its background-only entrance and staged UI timeline.
        }
        private bool TryRestoreLifeOwner()
        {
            if(life==null)return false;
            if(life.LifeRunState!=null)return true;
            if(life.IsSaveBlocked || life.enabled)return false;
            // The life component is disabled during demo combat, so Unity does not call its OnEnable
            // on reload. Re-enable that same owner and let its existing save validation restore it.
            // A missing save must never fall through to ResetPlan and silently create a new run.
            if(!life.PersistenceEnabled || !System.IO.File.Exists(life.LifeSavePath)){
                Fail("저장된 생활 상태를 찾지 못해 전투를 복원하지 못했습니다. 기존 회차는 새로 시작하지 않습니다.");
                return false;
            }
            life.enabled=true;
            return life.LifeRunState!=null && !life.IsSaveBlocked;
        }
        private void ConfigureBattleView(MemoryCombatPlayTest view)
        {
            view.ConfigureForRun(State,life.Typography,life.sceneUi,CheckpointBattle,()=>FinishBattle());
            view.AutoEndDemoAfterSeven=DemoExperiencePolicy.Enabled;
            view.ConfigureCombatGuide(State.CombatGuideStep,next=>{
                return State.TryAdvanceCombatGuide(next-1,()=>life.SaveLifeProgress("COMBAT_GUIDE_STEP"));
            });
        }
        /// <summary>Rebind only this flow's existing view to its persisted encounter; never roll another battle.</summary>
        public bool TryRebindBattle(MemoryCombatPlayTest view)
        {
            if(view==null || view.IsExplorationPresentation || view.transform.parent!=transform ||
                (battle!=null && battle!=view) || !string.IsNullOrEmpty(failure))return false;
            // A newly added component has no owner yet; Initialize will supply it before the next frame.
            if(life==null || !TryRestoreLifeOwner() || life.IsSaveBlocked ||
                State?.Phase!=CombatFlowPhase.Battle || entryNarrationPending)return false;
            try{
                if(content==null)Initialize(flow,life);
                battle=view;
                if(view.Session==null)ConfigureBattleView(view);
                presenting=true;life.enabled=false;view.enabled=true;
                if(view.ShowingOutcome && view.Session.IsFinished)FinishBattle();
                return true;
            }catch(Exception e){Fail("전투 화면 복원 실패: "+e.Message);return false;}
        }
        private void CheckpointBattle()
        {
            State.Capture(battle.Session,battle.ShowingOutcome);
            if(!life.SaveLifeProgress("COMBAT_TURN"))battle.enabled=false;
        }
        public bool FinishBattle()
        {
            if(!content.resultRewardPolicyConfirmed){Fail("데모 첫 전투의 추가 보상·차감 정책 확정이 필요합니다.");return false;}
            if(State==null || State.Phase!=CombatFlowPhase.Battle)return false;
            if(DemoExperiencePolicy.Enabled && battle!=null && battle.Session.CompletedTurnCount==7){
                return battle.BeginDemoExit(content.battleExitFadeSeconds,()=>{
                    if(!State.BeginDirectDemoEnding()){Fail("데모 종료 상태를 저장하지 못했습니다.");return;}
                    battle.enabled=false;startedPhase=false;life.SaveLifeProgress("DEMO_SEVEN_TURNS_ENDED");
                });
            }
            if(!State.BeginAftermath())return false;
            if(battle!=null)battle.enabled=false;
            return life.SaveLifeProgress("COMBAT_OUTCOME");
        }
        private string CurrentText()
        {
            if(entryNarrationPending)return content.entryNarration;
            switch(State.Phase) {
                case CombatFlowPhase.RetreatNotice:return content.retreatNotice;
                case CombatFlowPhase.FaintNotice:return content.faintNotice;
                case CombatFlowPhase.RecoveryDialogue:
                    return content.recoveryLines!=null && State.RecoveryPage<content.recoveryLines.Length?content.recoveryLines[State.RecoveryPage]:"";
                case CombatFlowPhase.EndingNarration:return content.endingNarration;
                case CombatFlowPhase.EndingThanks:return DemoExperiencePolicy.Enabled?DemoLifeTendency.EndingPreview(life.LifeRunState)+"\n\n"+content.endingThanks:content.endingThanks;
                default:return "";
            }
        }
        public bool ContinuePresentation()
        {
            if(State==null || life.IsSaveBlocked || !startedPhase || lastPhase!=State.Phase || lastPage!=State.RecoveryPage || Time.realtimeSinceStartupAsDouble<noticeReady)return false;
            bool changed=false;
            if(entryNarrationPending){
                if(revealTime*24<CurrentText().Length)return false;
                var memory=life.LifeRunState.MemoryState;
                memory.SetGlobalTag(new StableId(content.entryNarrationCompletedTag),true,out _);
                if(!life.SaveLifeProgress("COMBAT_ENTRY_NARRATION_COMPLETED")){
                    memory.SetGlobalTag(new StableId(content.entryNarrationCompletedTag),false,out _);return false;
                }
                DialogueAdvanceAudio.Play();
                entryNarrationPending=false;startedPhase=false;return true;
            }
            if(State.Phase==CombatFlowPhase.RetreatNotice || State.Phase==CombatFlowPhase.FaintNotice)changed=State.DismissNotice();
            else if(State.Phase==CombatFlowPhase.RecoveryDialogue) {
                if(content.recoveryLines==null || content.recoveryLines.Length==0){Fail("기절 후 마르다 대화 원고의 확정이 필요합니다.");return false;}
                if(revealTime*24<CurrentText().Length)return false;
                changed=State.AdvanceRecoveryPage(content.recoveryLines.Length);
                if(State.RecoveryPage==content.recoveryLines.Length)
                    changed=State.CompleteRecovery(life.LifeRunState,content.recoveryLines.Length,content.recoveryNpcId);
            }
            else if(State.Phase==CombatFlowPhase.EndingNarration) {
                if(State.Phase==CombatFlowPhase.EndingNarration && revealTime*24<CurrentText().Length)return false; changed=State.AdvanceEnding();
            }
            bool saved=changed && life.SaveLifeProgress("COMBAT_AFTERMATH");
            if(saved)DialogueAdvanceAudio.Play();return saved;
        }
        private void OnGUI()
        {
            if(!presenting && string.IsNullOrEmpty(failure))return;
            // A failed life restore owns its own failure/retry UI; do not cover it with a waiting screen.
            if(life!=null && State==null && life.IsSaveBlocked)return;
            if(life==null || State==null){
                // While the authoritative life owner is restoring, do not draw stale phase UI.
                GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.blackTexture);
                GUI.Label(new Rect(24,Screen.height*.5f-30,Screen.width-48,60),
                    failure??"저장된 전투 상태를 다시 연결하고 있습니다.");
                return;
            }
            if(State?.Phase==CombatFlowPhase.Battle && !entryNarrationPending && !life.IsSaveBlocked && string.IsNullOrEmpty(failure))return;
            if(life.sceneUi!=null) { using(life.sceneUi.Begin(this,entryNarrationPending?"Demo Ending · EntryNarration":"Demo Ending · "+State?.Phase+" · "+State?.RecoveryPage))Draw(); }
            else Draw();
        }
        private void Draw()
        {
            var area=LifeLandscapeViewport.Resolve(Screen.width,Screen.height,Screen.safeArea,out float scale,out Vector2 size);
            var old=GUI.matrix;GUI.matrix=Matrix4x4.TRS(new Vector3(area.x,area.y,0),Quaternion.identity,new Vector3(scale,scale,1));
            try {
                var full=new Rect(0,0,size.x,size.y);
                if(entryNarrationPending)SceneUiDrawing.DrawTexture(new Rect(-area.x/scale,-area.y/scale,Screen.width/scale,Screen.height/scale),Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,Color.black,0,0);
                else SceneUiDrawing.DrawTexture(full,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,Color.black,0,0,"DemoEndingBlackBackground");
                if(!string.IsNullOrEmpty(failure)||life.IsSaveBlocked) {
                    SceneUiDrawing.Label(new Rect(50,size.y/2-70,size.x-100,90),failure??"저장하지 못했습니다. 다시 시도해 주세요.",Style(18,Color.white));
                    if(life.IsSaveBlocked && SceneUiDrawing.Button(new Rect(size.x/2-90,size.y/2+40,180,40),"저장 다시 시도"))
                    { if(life.SaveLifeProgress("COMBAT_RETRY") && battle!=null && State.Phase==CombatFlowPhase.Battle)battle.enabled=true; }
                    return;
                }
                bool recoveryAffinity=State.Phase==CombatFlowPhase.AdvanceCalendar && life.HasPendingCombatRecoveryAffinity;
                bool recovery=State.Phase==CombatFlowPhase.FaintNotice || State.Phase==CombatFlowPhase.RecoveryDialogue || recoveryAffinity;
                bool home=State.Phase==CombatFlowPhase.RetreatNotice;
                var npc=flow.npcMedia?.Find(content.recoveryNpcId);
                var actor=FlowNpcActor.Find(content.recoveryNpcId);
                if(recovery || home) {
                    var scene=flow.GetComponentInChildren<FlowScenePresentation>(true);
                    var bg=recovery ? (actor?.background!=null?actor.background:npc?.backgroundSprite) :
                        scene?.seasons?.ForMonth(life.CurrentDate.Month)??scene?.background;
                    if(bg!=null)SceneUiDrawing.DrawSprite(full,bg,ScaleMode.ScaleAndCrop);
                    else if(recovery && npc?.background!=null)SceneUiDrawing.DrawTexture(full,npc.background,ScaleMode.ScaleAndCrop);
                    else if(flow.background!=null)SceneUiDrawing.DrawTexture(full,flow.background,ScaleMode.ScaleAndCrop);
                    if(!recoveryAffinity)
                        SceneUiDrawing.DrawTexture(full,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,new Color(0,0,0,.7f),0,0);
                }
                if(recoveryAffinity)
                {
                    // Keep the common toast in this active renderer's scope; its life owner is disabled.
                    if(life.sceneUi!=null)life.sceneUi.ContentOpacity=1;
                    life.DrawCombatRecoveryAffinityToast();
                    return;
                }
                string text=CurrentText();bool typing=entryNarrationPending || State.Phase==CombatFlowPhase.RecoveryDialogue || State.Phase==CombatFlowPhase.EndingNarration;
                int chars=typing?Mathf.Min(text.Length,Mathf.FloorToInt(revealTime*24)):text.Length;
                var portrait=actor?.portrait!=null?actor.portrait:npc?.portraitSprite;
                if(State.Phase==CombatFlowPhase.RecoveryDialogue && portrait!=null)
                    SceneUiDrawing.DrawSprite(DialogueScenePresentation.PortraitRect(size),portrait,ScaleMode.ScaleToFit);
                if(entryNarrationPending || State.Phase==CombatFlowPhase.EndingNarration) {
                    var textStyle=Style(entryNarrationPending?Mathf.RoundToInt(DialogueVisuals.PrologueNarrationLogicalPoints):21,Color.white,TextAnchor.MiddleLeft);
                    if(entryNarrationPending)textStyle.name="UDT3.PrologueNarration";
                    float width=Mathf.Min(size.x-100,textStyle.CalcSize(new GUIContent(text)).x+4);
                    float height=Mathf.Max(90,textStyle.CalcHeight(new GUIContent(text),width));
                    SceneUiDrawing.Label(new Rect((size.x-width)/2,(size.y-height)/2,width,height),text.Substring(0,chars),textStyle);
                }
                else if(State.Phase!=CombatFlowPhase.Completed) {
                    if(rounded==null)rounded=GameGuiTheme.CreateTexture(new Color(.98f,.97f,.94f,.98f),true,16);
                    bool dialogue=State.Phase==CombatFlowPhase.RecoveryDialogue;
                    float height=dialogue?150:State.Phase==CombatFlowPhase.EndingThanks?210:64;
                    var rect=new Rect(size.x*.12f,dialogue?size.y-height-32:(size.y-height)/2,size.x*.76f,height);
                    var surface=new GUIStyle{normal={background=rounded},border=new RectOffset(16,16,16,16)};
                    IDisposable popupScope=null;
                    if(SceneUiRenderer.Current!=null)popupScope=SceneUiRenderer.Current.PanelScope(rect,surface,"DemoEndingPopup");
                    else SceneUiDrawing.Box(rect,GUIContent.none,surface);
                    if(dialogue)SceneUiDrawing.Label(new Rect(rect.x+24,rect.y+12,rect.width-48,22),npc?.characterName??"마르다",Style(14,new Color(.2f,.27f,.22f),TextAnchor.MiddleLeft));
                    SceneUiDrawing.Label(new Rect(rect.x+24,rect.y+(dialogue?42:10),rect.width-48,rect.height-(dialogue?55:20)),text.Substring(0,chars),Style(dialogue?13:18,new Color(.2f,.27f,.22f),dialogue?TextAnchor.UpperLeft:TextAnchor.MiddleCenter));
                    popupScope?.Dispose();
                }
                if(typing&&chars==text.Length)SceneUiDrawing.Label(new Rect(size.x-150,size.y-38,110,25),"다음",Style(14,Color.white));
                float elapsed=(float)(Time.realtimeSinceStartupAsDouble-phaseStarted);
                float fade=State.Phase==CombatFlowPhase.EndingThanks?Mathf.Clamp01((elapsed-content.endingThanksHoldSeconds)/Mathf.Max(.01f,content.endingThanksFadeSeconds)):
                    State.Phase==CombatFlowPhase.EndingNarration?0:Mathf.Clamp01(1-elapsed/.45f);
                if(fade>0)SceneUiDrawing.DrawTexture(full,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,new Color(0,0,0,fade),0,0,"DemoEndingFinalFade");
            } finally {GUI.matrix=old;}
        }
        private GUIStyle Style(int points,Color color,TextAnchor align=TextAnchor.MiddleCenter)
            => new GUIStyle(GUI.skin.label){font=life.Typography.InterfaceFont,fontSize=points,wordWrap=true,alignment=align,normal={textColor=color}};
        public bool TryGetMusicOverride(out AudioClip clip,out float volume){
            clip=null;volume=demoAudio!=null?demoAudio.volume:.6f;
            if(!presenting || State==null || demoAudio==null)return false;
            if(State.Phase>=CombatFlowPhase.EndingNarration){clip=demoAudio.ending;return true;}
            if(State.Phase==CombatFlowPhase.Battle && !entryNarrationPending && battle!=null){var palette=Resources.Load<ExplorationMusicPalette>("ExplorationMusic");clip=palette!=null?palette.pastureBattle:demoAudio.battle;return true;}
            return false;
        }
        private void Fail(string text){failure=text;presenting=true;if(life!=null)life.enabled=false;if(battle!=null)battle.enabled=false;Debug.LogError("[UDT3] Demo combat: "+text,this);}
        private void OnApplicationPause(bool paused){if(paused&&presenting&&life!=null&&!life.IsSaveBlocked)life.SaveLifeProgress("COMBAT_PAUSED");}
        private void OnDestroy(){if(rounded!=null)Destroy(rounded);}
        private System.Collections.IEnumerator ReturnDemoToTitle(){
            while(flow!=null&&(flow.IsUiTransitioning||FlowScreenFade.Get().IsBusy))yield return null;
            if(flow==null)yield break;
            var session=FlowSession.Get();session.ReleaseNarrativeMusic();session.SetCoreMusicSuppressed(false);
            flow.Navigate(GameFlowScreen.Title);
        }
    }
}
