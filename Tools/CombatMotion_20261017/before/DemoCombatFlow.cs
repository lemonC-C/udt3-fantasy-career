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
        public string retreatNotice, faintNotice, recoveryNpcId;
        public string[] recoveryLines;
        public string endingNarration, endingThanks;
        public string entryNarration, entryNarrationCompletedTag;
        public float entryBattleFadeSeconds=1;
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
        private double battleEntryStarted=-1;
        private SceneFlowCurtain entryCurtain;
        public bool EntryNarrationPending => entryNarrationPending;
        private RunCombatState State => life?.LifeRunState?.CombatProgress;
        public bool Presenting => presenting;
        public MemoryCombatPlayTest Battle => battle;
        public bool IsBattleMenuReady => presenting && State?.Phase==CombatFlowPhase.Battle &&
            !entryNarrationPending && battle!=null && battle.enabled && battleEntryStarted<0 &&
            life!=null && !life.IsSaveBlocked;
        public void Initialize(FlowSceneController owner,HalfMonthPlanPlayTest active)
        {
            flow=owner;life=active;
            var asset=Resources.Load<TextAsset>("Combat/DemoFlow");
            if(asset==null)throw new InvalidOperationException("데모 전투 흐름 데이터가 없습니다.");
            content=JsonUtility.FromJson<DemoCombatContent>(asset.text);
        }
        private void Update()
        {
            if(life==null || life.LifeRunState==null || !string.IsNullOrEmpty(failure))return;
            if(State==null)
            {
                if(life.IsSaveBlocked || life.LifeRunState.LifeCoreVisitActive || life.CoreHost?.IsCoreActive==true ||
                    life.LifeRunState.CurrentEventId.Value!=content.triggerEventId ||
                    !life.LifeRunState.EventStates.IsCompleted(content.triggerEventId) ||
                    life.LifeRunState.MemoryState.FindEventMemoryRecord(content.triggerEventId)?.CompletedAtHalfMonthIndex!=life.HalfMonthOffset ||
                    life.Settlement?.IsComplete!=true)return;
                TryBegin();
            }
            if(State==null)return;
            presenting=true;life.enabled=false;
            if(life.IsSaveBlocked){if(battle!=null)battle.enabled=false;return;}
            if(State.Phase==CombatFlowPhase.AdvanceCalendar)
            { if(!life.AdvanceAfterCombat())Fail("전투 후 다음 반달로 이동하지 못했습니다.");return; }
            if(!startedPhase || lastPhase!=State.Phase || lastPage!=State.RecoveryPage)
            {
                bool phaseChanged=!startedPhase || lastPhase!=State.Phase;
                startedPhase=true;lastPhase=State.Phase;lastPage=State.RecoveryPage;
                if(phaseChanged)phaseStarted=Time.realtimeSinceStartupAsDouble;
                noticeReady=Time.realtimeSinceStartupAsDouble+.3;revealTime=0;
                if(phaseChanged)entryNarrationPending=ShouldPresentEntryNarration();
                if(battle!=null)battle.enabled=State.Phase==CombatFlowPhase.Battle;
                if(State.Phase==CombatFlowPhase.Battle && !entryNarrationPending && battle==null) {
                    try {CreateBattle();}catch(Exception e){Fail("전투 화면 복원 실패: "+e.Message);}
                }
            }
            if(battleEntryStarted>=0){
                float elapsed=(float)(Time.realtimeSinceStartupAsDouble-battleEntryStarted);
                float duration=Mathf.Max(0,content.entryBattleFadeSeconds);
                entryCurtain.Set(duration<=0?0:1-Mathf.Clamp01(elapsed/duration));
                if(elapsed>=duration)battleEntryStarted=-1;
                return;
            }
            bool held=(UnityEngine.InputSystem.Mouse.current?.leftButton.isPressed??false) ||
                (UnityEngine.InputSystem.Touchscreen.current?.primaryTouch.press.isPressed??false);
            revealTime+=Time.unscaledDeltaTime*(held?4:1);
            bool released=(UnityEngine.InputSystem.Mouse.current?.leftButton.wasReleasedThisFrame??false) ||
                (UnityEngine.InputSystem.Touchscreen.current?.primaryTouch.press.wasReleasedThisFrame??false);
            if(released)ContinuePresentation();
            if((State.Phase==CombatFlowPhase.RetreatNotice || State.Phase==CombatFlowPhase.FaintNotice) &&
                Time.realtimeSinceStartupAsDouble-phaseStarted>=5)ContinuePresentation();
            if(State.Phase==CombatFlowPhase.Completed && !quitRequested){quitRequested=true;QuitDemo();}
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
                var blueprint=OrdinaryCombatBlueprint.FromJson(Resources.Load<TextAsset>(content.blueprintResource).text);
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
            battle.ConfigureForRun(State,life.Typography,life.sceneUi,CheckpointBattle,()=>FinishBattle());
            root.SetActive(true);
            if(content.entryBattleFadeSeconds>0){entryCurtain=SceneFlowCurtain.Get();entryCurtain.Set(1);battleEntryStarted=Time.realtimeSinceStartupAsDouble;}
        }
        private void CheckpointBattle()
        {
            State.Capture(battle.Session,battle.ShowingOutcome);
            if(!life.SaveLifeProgress("COMBAT_TURN"))battle.enabled=false;
        }
        public bool FinishBattle()
        {
            if(!content.resultRewardPolicyConfirmed){Fail("데모 첫 전투의 추가 보상·차감 정책 확정이 필요합니다.");return false;}
            if(State==null || State.Phase!=CombatFlowPhase.Battle || !State.BeginAftermath())return false;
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
                case CombatFlowPhase.EndingThanks:return content.endingThanks;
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
                    changed=State.CompleteRecovery(life.LifeRunState.RelationStates.GetOrCreate(content.recoveryNpcId),content.recoveryLines.Length);
            }
            else if(State.Phase==CombatFlowPhase.EndingNarration || State.Phase==CombatFlowPhase.EndingThanks) {
                if(State.Phase==CombatFlowPhase.EndingNarration && revealTime*24<CurrentText().Length)return false; changed=State.AdvanceEnding();
            }
            bool saved=changed && life.SaveLifeProgress("COMBAT_AFTERMATH");
            if(saved)DialogueAdvanceAudio.Play();return saved;
        }
        private void OnGUI()
        {
            if(!presenting && string.IsNullOrEmpty(failure))return;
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
                else SceneUiDrawing.DrawTexture(full,Texture2D.blackTexture);
                if(!string.IsNullOrEmpty(failure)||life.IsSaveBlocked) {
                    SceneUiDrawing.Label(new Rect(50,size.y/2-70,size.x-100,90),failure??"저장하지 못했습니다. 다시 시도해 주세요.",Style(18,Color.white));
                    if(life.IsSaveBlocked && SceneUiDrawing.Button(new Rect(size.x/2-90,size.y/2+40,180,40),"저장 다시 시도"))
                    { if(life.SaveLifeProgress("COMBAT_RETRY") && battle!=null && State.Phase==CombatFlowPhase.Battle)battle.enabled=true; }
                    return;
                }
                bool recovery=State.Phase==CombatFlowPhase.FaintNotice || State.Phase==CombatFlowPhase.RecoveryDialogue;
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
                    SceneUiDrawing.DrawTexture(full,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,new Color(0,0,0,.7f),0,0);
                }
                string text=CurrentText();bool typing=entryNarrationPending || State.Phase==CombatFlowPhase.RecoveryDialogue || State.Phase==CombatFlowPhase.EndingNarration;
                int chars=typing?Mathf.Min(text.Length,Mathf.FloorToInt(revealTime*24)):text.Length;
                var portrait=actor?.portrait!=null?actor.portrait:npc?.portraitSprite;
                if(State.Phase==CombatFlowPhase.RecoveryDialogue && portrait!=null)
                    SceneUiDrawing.DrawSprite(DialogueScenePresentation.PortraitRect(size),portrait,ScaleMode.ScaleToFit);
                if(entryNarrationPending || State.Phase==CombatFlowPhase.EndingNarration) {
                    var textStyle=Style(24,Color.white,TextAnchor.MiddleLeft);
                    float width=Mathf.Min(size.x-100,textStyle.CalcSize(new GUIContent(text)).x+4);
                    float height=Mathf.Max(90,textStyle.CalcHeight(new GUIContent(text),width));
                    SceneUiDrawing.Label(new Rect((size.x-width)/2,(size.y-height)/2,width,height),text.Substring(0,chars),textStyle);
                }
                else if(State.Phase!=CombatFlowPhase.Completed) {
                    if(rounded==null)rounded=GameGuiTheme.CreateTexture(new Color(.98f,.97f,.94f,.98f),true,16);
                    bool dialogue=State.Phase==CombatFlowPhase.RecoveryDialogue;
                    float height=dialogue?150:State.Phase==CombatFlowPhase.EndingThanks?160:64;
                    var rect=new Rect(size.x*.12f,dialogue?size.y-height-32:(size.y-height)/2,size.x*.76f,height);
                    SceneUiDrawing.Box(rect,GUIContent.none,new GUIStyle{normal={background=rounded},border=new RectOffset(16,16,16,16)});
                    if(dialogue)SceneUiDrawing.Label(new Rect(rect.x+24,rect.y+12,rect.width-48,22),npc?.characterName??"마르다",Style(14,new Color(.2f,.27f,.22f),TextAnchor.MiddleLeft));
                    SceneUiDrawing.Label(new Rect(rect.x+24,rect.y+(dialogue?42:10),rect.width-48,rect.height-(dialogue?55:20)),text.Substring(0,chars),Style(dialogue?16:18,new Color(.2f,.27f,.22f),dialogue?TextAnchor.UpperLeft:TextAnchor.MiddleCenter));
                }
                if(typing&&chars==text.Length)SceneUiDrawing.Label(new Rect(size.x-150,size.y-38,110,25),"다음",Style(14,Color.white));
                float fade=Mathf.Clamp01(1-(float)(Time.realtimeSinceStartupAsDouble-phaseStarted)/.45f);
                if(fade>0)SceneUiDrawing.DrawTexture(full,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,new Color(0,0,0,fade),0,0);
            } finally {GUI.matrix=old;}
        }
        private GUIStyle Style(int points,Color color,TextAnchor align=TextAnchor.MiddleCenter)
            => new GUIStyle(GUI.skin.label){font=life.Typography.InterfaceFont,fontSize=points,wordWrap=true,alignment=align,normal={textColor=color}};
        private void Fail(string text){failure=text;presenting=true;if(life!=null)life.enabled=false;if(battle!=null)battle.enabled=false;Debug.LogError("[UDT3] Demo combat: "+text,this);}
        private void OnApplicationPause(bool paused){if(paused&&presenting&&life!=null&&!life.IsSaveBlocked)life.SaveLifeProgress("COMBAT_PAUSED");}
        private void OnDestroy(){if(rounded!=null)Destroy(rounded);if(battleEntryStarted>=0&&entryCurtain!=null)entryCurtain.Set(0);}
        private static void QuitDemo()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying=false;
#else
            Application.Quit();
#endif
        }
    }
}
