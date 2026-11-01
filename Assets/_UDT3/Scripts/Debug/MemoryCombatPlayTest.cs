using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.UI;

namespace UDT3.DebugTools
{
    /// <summary>Independent, unsaved ordinary-combat play test. No life/Core state is accessed.</summary>
    public sealed partial class MemoryCombatPlayTest : MonoBehaviour
    {
        [SerializeField] private GameTypography typography;
        [SerializeField] private string playerDisplayName = "테스트";
        private CombatActionDefinition PresentedEnemyAction => explorationPresentation ?
            ExplorationCombatActionText.ForDisplay(session.CurrentAction) : session.CurrentAction;
        public string PlayerDisplayName => string.IsNullOrWhiteSpace(playerDisplayName) ? "테스트" : playerDisplayName;
        public void SetPlayerDisplayName(string name)
        {
            if(string.IsNullOrWhiteSpace(name))throw new ArgumentException("Player display name is required.",nameof(name));
            playerDisplayName=name.Trim();
        }
        [NonSerialized] private MemoryCombatPrototype prototype;
        [NonSerialized] private MemoryCombatSession session;
        [NonSerialized] private IReadOnlyList<CombatCardDefinition> presentationCards;
        private int selected = -1, selectedTurn = -1, seed;
        private int hoveredCard = -1;
        private Vector2 lastHandPointer = new Vector2(-9999,-9999);
        public int HoveredCardIndex => hoveredCard;
        private bool showingOutcome, showingIntro, historyOpen;
        private bool runMode;
        [NonSerialized] private bool rebindingOwner;
        private Action runCheckpoint, runCompleted;
        public void ConfigureForRun(UDT3.State.RunCombatState saved, GameTypography fonts, SceneUiRenderer renderer,
            Action checkpoint, Action completed)
        {
            if(saved==null || !saved.TryReplay(out var restored))throw new ArgumentException("Invalid saved combat.");
            runMode=true; typography=fonts; sceneUi=renderer; typography.Validate();
            prototype=MemoryCombatPrototype.Load();enemyImage=Resources.Load<Texture2D>("CombatTests/SproutV05");
            if(enemyImage==null)throw new InvalidOperationException("Combat portrait missing.");
            ConfigureForAudit(saved.Definition);session=restored;presentationCards=session.Cards;
            SetPlayerDisplayName(saved.PlayerName);showingOutcome=saved.OutcomeShown;
            displayedComposure=session.Composure;displayedVigor=session.EnemyVigor;
            runCheckpoint=checkpoint;runCompleted=completed;
            failure=null;
            foreach(var receipt in session.Receipts)history.Add((receipt.TurnIndex+1)+"턴 · "+
                (receipt.ComposureLost>0?"여유 -"+receipt.ComposureLost:receipt.EnemyVigorLost>0?"기세 -"+receipt.EnemyVigorLost:"변화 없음"));
            if(!showingOutcome)BeginCombatEntrance();
        }
        [NonSerialized] private Texture2D enemyImage;
        private readonly List<string> history = new List<string>();
        public bool ShowingIntro => showingIntro;
        public bool HistoryOpen => historyOpen;
        public IReadOnlyList<string> HistoryEntries => history.AsReadOnly();
        public Rect StartButtonRect { get; private set; }
        public Rect HistoryButtonRect { get; private set; }
        public Rect CloseHistoryButtonRect { get; private set; }
        public bool HasEnemyImage => enemyImage != null;
        public bool PresentationTextFits { get; private set; } = true;
        public int EnemyReaction => reactionElapsed>=0 && reactionElapsed<impactSeconds ? Math.Sign(reactionDifference) : 0;
        [NonSerialized] private string failure;
        private float displayedComposure, displayedVigor;
        [NonSerialized] private GUIStyle title, section, body, story, small, center, button, cardButton, selectedButton, usedButton;
        [NonSerialized] private Texture2D panel, green, gold, lilac, threatBadge;
        private readonly List<Texture2D> textures = new List<Texture2D>();
        private readonly List<string> labels = new List<string>();
        private readonly List<Rect> essential = new List<Rect>(), cardRects = new List<Rect>();
        private Rect pressedRect, area;
        private bool pointerHeld;
        private float scale;
        private Vector2 size;

        public MemoryCombatSession Session => session;
        public int DrawCount { get; private set; }
        public int RenderedCardCount { get; private set; }
        public bool CardTextFits { get; private set; } = true;
        public int SelectedCardIndex => selected;
        public bool ResultPending => session != null && session.AwaitingAdvance && !showingOutcome && !showingIntro;
        public bool ShowingOutcome => showingOutcome;
        public IReadOnlyList<string> LastPageLabels => labels.AsReadOnly();
        public IReadOnlyList<Rect> LastEssentialUiRects => essential.AsReadOnly();
        public IReadOnlyList<Rect> LastCardRects => cardRects.AsReadOnly();
        public Rect ConfirmButtonRect { get; private set; }
        public Rect AdvanceButtonRect { get; private set; }
        public Rect ResetButtonRect { get; private set; }
        public Vector2 LastPointerDownPosition { get; private set; }
        public Vector2 LastPointerUpPosition { get; private set; }
        public int LastPointerDownControl { get; private set; }

        private void Awake() => InitializeSafely();
        private void OnEnable()
        {
            // Editor script reloads restore this component without Awake and discard its unsaved session.
            if(session!=null)return;
            if(runMode)TryRebindOwnerSession();
            else if(string.IsNullOrEmpty(failure))InitializeSafely();
        }
        private bool TryRebindOwnerSession()
        {
            if(session!=null)return true;
            if(!runMode || rebindingOwner)return false;
            // Exploration's life host rebuilds its own adapter and supplies the authoritative ledger.
            // Never attach that view to the first-demo combat flow just because both are present.
            if(explorationPresentation || GetComponentInParent<HalfMonthPlanPlayTest>()!=null)return false;
            var owner=GetComponentInParent<DemoCombatFlow>();
            if(owner==null)return false;
            rebindingOwner=true;
            try{return owner.TryRebindBattle(this);}
            finally{rebindingOwner=false;}
        }
        private void InitializeSafely()
        {
            if(runMode)return;
            try
            {
                if (Camera.allCamerasCount == 0)
                {
                    var camera = new GameObject("Combat Test Camera").AddComponent<Camera>();
                    camera.clearFlags = CameraClearFlags.SolidColor;
                    camera.backgroundColor = new Color32(245,243,234,255);
                    camera.transform.position = new Vector3(0,0,-10); camera.orthographic = true;
                }
                if (typography == null) throw new InvalidOperationException("Combat typography is not assigned.");
                typography.Validate(); prototype = MemoryCombatPrototype.Load();
                enemyImage = Resources.Load<Texture2D>("CombatTests/SproutV05");
                if (enemyImage == null) throw new InvalidOperationException("Approved sprout image is missing.");
                seed = Environment.TickCount;
                ResetEncounter();
            }
            catch (Exception error) { failure = "전투 테스트 데이터를 확인할 수 없습니다."; Debug.LogError("[UDT3] COMBAT TEST INIT FAIL | " + error, this); }
        }

        public void ConfigureForAudit(CombatEncounterDefinition definition)
        {
            if (!MemoryCombatSession.TryCreate(definition, out var created, out string reason))
                throw new ArgumentException(reason);
            ResetExplorationPresentationBinding();
            unchecked { encounterEpoch++; }
            statSnapshot = null;
            session = created; presentationCards = session.Cards; selected = selectedTurn = -1; showingOutcome = showingIntro = historyOpen = false; history.Clear();
            displayedComposure = session.Composure; displayedVigor = session.EnemyVigor;
            ResetReviewSelection(); ResetPointer(); ResetCombatMotion(); ResetCombatGuide();
        }
        public bool ResetEncounter()
        {
            if(runMode)return false;
            if (prototype == null) return false;
            unchecked { seed++; }
            var resolved = prototype.CreateEncounter(seed);
            if (reviewFourMenus)
            {
                if(reviewPlayerSource==null)reviewPlayerSource=UDT3.State.PlayerState.CreateDebugInitialState();
                ConfigureForPlayerReview(resolved,ReviewCardCount,reviewPlayerSource);
            }
            else ConfigureForAudit(resolved);
            showingIntro = true; return true;
        }
        public bool SelectCard(int index)
        {
            if (IsCombatInputBlocked || session == null || showingOutcome || showingIntro || historyOpen || !CanChoosePresentedCard(index)) return false;
            selected = selected==index ? -1 : index; selectedTurn = selected<0 ? -1 : session.TurnIndex; return true;
        }
        public bool ConfirmSelectedCard()
        {
            if (session != null && session.UsesAxisSelection) return ConfirmMemoryBoost(session, selectedTurn);
            if (session == null || showingOutcome || showingIntro || historyOpen || selected < 0) return false;
            string actionTitle = PresentedEnemyAction.Title;
            if (!session.TryPlayCard(selectedTurn, selected, out var receipt, out _)) return false;
            string delta = receipt.EnemyVigorLost > 0 ? "기세 -" + receipt.EnemyVigorLost : receipt.ComposureLost > 0 ? "여유 -" + receipt.ComposureLost : "변화 없음";
            history.Add((receipt.TurnIndex + 1) + "턴 · " + actionTitle + "\n" + presentationCards[receipt.CardIndex].Title + " → " + delta);
            StartTurnReaction(); selected = selectedTurn = -1; return true;
        }
        public bool AdvanceTurn() => !IsCombatInputBlocked && AdvanceTurnCore();
        private bool AdvanceTurnCore()
        {
            if (!ResultPending || historyOpen) return false;
            if (explorationPresentation) return AdvanceExplorationTurn();
            if (session.IsFinished && autoEndDemoAfterSeven && session.CompletedTurnCount==7) { ResetPointer();runCheckpoint?.Invoke();runCompleted?.Invoke();return true; }
            if (session.IsFinished) { showingOutcome = true; ResetPointer(); runCheckpoint?.Invoke(); return true; }
            if (!session.TryAdvanceTurn(out _)) return false;
            selected = selectedTurn = -1; ResetReviewSelection(); ResetPointer(); runCheckpoint?.Invoke(); return true;
        }
        public bool StartEncounter()
        {
            if (!showingIntro || session == null) return false;
            showingIntro = false; BeginCombatEntrance(); ResetPointer(); return true;
        }
        public bool OpenHistory()
        {
            if (IsCombatInputBlocked || showingIntro || session == null || historyOpen) return false;
            historyOpen = true; ResetPointer(); return true;
        }
        public bool CloseHistory()
        {
            if (!historyOpen) return false;
            historyOpen = false; ResetPointer(); return true;
        }
        private void ResetPointer()
        { hoveredCard=-1; pointerHeld = false; pressedRect = default; GUIUtility.hotControl = 0; }
        private void OnApplicationPause(bool paused) { if (paused) ResetPointer(); }
        private void OnApplicationFocus(bool focused) { if (!focused) ResetPointer(); }
        private void Update()
        {
            if(session==null && !TryRebindOwnerSession())return;
            if (!ExplorationPresentationVisible) return;
            if(FindAnyObjectByType<LifeMenuView>()?.IsOpen==true)return;
            StepCombatMotion(Time.unscaledDeltaTime);
        }

        private Rect ScreenRect(Rect rect) => new Rect(area.x + rect.x*scale, area.y + rect.y*scale, rect.width*scale, rect.height*scale);
        private void Track(Rect rect) { if (Event.current.type == EventType.Repaint) essential.Add(ScreenRect(rect)); }
        public SceneUiRenderer sceneUi;
        private void OnGUI()
        {
            if (!ExplorationPresentationVisible) return;
            // Owner recovery must happen before PresentationGroup reads the replayed session.
            if(session==null && runMode)TryRebindOwnerSession();
            var demoOwner=runMode&&!explorationPresentation?GetComponentInParent<DemoCombatFlow>():null;
            if(demoOwner!=null && !demoOwner.CanPresentBattle(this))return;
            if(sceneUi==null) { DrawPresentationLayout(); return; }
            using(sceneUi.Begin(this,PresentationGroup()))DrawPresentationLayout();
        }
        private void DrawPresentationLayout()
        {
            if (!string.IsNullOrEmpty(failure)) { SceneUiDrawing.Label(new Rect(20,20,Screen.width-40,80), failure); return; }
            if(session==null){
                SceneUiDrawing.Label(new Rect(20,20,Screen.width-40,80),runMode?
                    "저장된 전투 상태를 다시 연결하고 있습니다.":"전투 데이터를 준비하고 있습니다.");
                return;
            }
            EnsureStyles();
            bool repaint = Event.current.type == EventType.Repaint;
            bool pointerDown = Event.current.rawType == EventType.MouseDown;
            bool release = Event.current.rawType == EventType.MouseUp || Event.current.rawType == EventType.Ignore;
            if (pointerDown) LastPointerDownPosition = Event.current.mousePosition;
            if (Event.current.rawType == EventType.MouseUp) LastPointerUpPosition = Event.current.mousePosition;
            if (repaint) { DrawCount++; labels.Clear(); essential.Clear(); cardRects.Clear(); RenderedCardCount = 0; CardTextFits = PresentationTextFits = true; }
            var frameMatrix=GUI.matrix;
            Vector2 shake=ScreenShake();
            var gameFrame=GameAspectRatio.Fit(Screen.width,Screen.height);
            GUI.matrix=Matrix4x4.Translate(new Vector3(shake.x*gameFrame.width/1120,shake.y*gameFrame.width/1120,0));
            SceneUiDrawing.DrawTexture(new Rect(0,0,Screen.width,Screen.height), Texture2D.whiteTexture, ScaleMode.StretchToFill, true,0,new Color32(246,243,235,255),0,0);
            area = LifeLandscapeViewport.Resolve(Screen.width,Screen.height,Screen.safeArea,out scale,out size);
            if(battleBackground!=null)SceneUiDrawing.DrawSprite(area,battleBackground,ScaleMode.ScaleAndCrop);
            var oldMatrix = frameMatrix; var oldColor = GUI.color; bool oldEnabled=GUI.enabled;
            var menu=FindAnyObjectByType<LifeMenuView>();
            if(IsCombatInputBlocked || menu!=null && menu.IsOpen)GUI.enabled=false;
            GUI.matrix = Matrix4x4.TRS(new Vector3(area.x+shake.x*scale,area.y+shake.y*scale,0),Quaternion.identity,new Vector3(scale,scale,1));
            try
            {
                DrawDecoration(new Rect(-65,size.y-120,220,220),cornerWash,.55f);
                DrawDecoration(new Rect(size.x-80,-80,180,180),cornerWash,.55f);
                using(Visual(StatusAlpha))DrawHeader();
                if(!showingIntro)DrawTurnTracker();
                if (historyOpen) DrawHistory(); else if (showingIntro) DrawIntro(); else if (showingOutcome) DrawOutcome(); else DrawBattle();
            }
            finally
            {
                if (pointerDown) LastPointerDownControl = GUIUtility.hotControl;
                GUI.matrix = oldMatrix; GUI.color = oldColor; GUI.enabled=oldEnabled;
                DrawDamageVignette(); DrawEntranceCurtain(); DrawDemoExitCurtain();
                if (release) { pointerHeld = false; pressedRect = default; }
            }
        }

        private void DrawHeader()
        {
            if(!runMode)Label(new Rect(25,41,size.x-370,18), session.UsesAxisSelection ? "4메뉴 REVIEW · 기억 " + presentationCards.Count + "장" : "전투 규칙 테스트 · 예시 기억 8장", small);
            var menuRect=UiAccentPalette.HeaderMenuRect(size);var historyRect=new Rect(menuRect.x-12-128,menuRect.y,128,menuRect.height);
            HistoryButtonRect = ScreenRect(historyRect);
            if (!showingIntro && !historyOpen && Button(historyRect, "전투 기록 " + history.Count, button)) OpenHistory();
            ResetButtonRect = ScreenRect(new Rect(size.x-176,16,152,34));
            if (!runMode && Button(new Rect(size.x-176,16,152,34), "테스트 다시 시작", button)) ResetEncounter();
        }

        public Rect PresentedPlayerStatusRect {get;private set;}
        private void DrawBattle()
        {
            float left=28,right=size.x-28,enemySide=Mathf.Clamp(size.y*.35f,164,240);
            Rect enemy=BattleEnemyArt;
            using(Visual(EnemyAlpha)) {
                DrawWorldOpposition(enemy);
                Rect badge=BattleThreatBadge;
                Track(badge);SceneUiDrawing.DrawTexture(badge,threatBadge);
                Label(new Rect(enemy.xMax-44,enemy.y+24,44,36),session.EnemyThreatTotal.ToString(),new GUIStyle(section){fontSize=30,fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleCenter});
            }
            float statusWidth=Mathf.Min(310,size.x*.35f)*.92f;
            Rect stage=BattleEnemyStatus,player=BattlePlayerStatus;
            PresentedPlayerStatusRect=ScreenRect(player);
            using(Visual(StatusAlpha,true)) {
                Panel(stage);
                Label(new Rect(stage.x+14,stage.y+10,stage.width-28,25),worldTeamInfo?.EnemyTeamLabel??prototype.enemyTitle,new GUIStyle(section){fontSize=18});
                Meter(new Rect(stage.x+14,stage.y+48,stage.width-28,21),"기세",displayedVigor,Mathf.RoundToInt(displayedVigor),session.InitialVigor,gold);
                Panel(player);
                Label(new Rect(player.x+14,player.y+10,player.width-28,25),PlayerDisplayName,new GUIStyle(section){fontSize=18,wordWrap=false,clipping=TextClipping.Clip});
                Meter(new Rect(player.x+14,player.y+48,player.width-28,21),"여유",displayedComposure,Mathf.RoundToInt(displayedComposure),session.InitialComposure,green);
            }
            using(Visual(StatusAlpha,true))DrawWorldTeam();
            if(!ExplorationEncounterChoiceOpen && ActionAlpha>0) using(Visual(ActionAlpha,true)) {
                float actionLeft=stage.xMax+24,actionWidth=Mathf.Min(statusWidth+40,enemy.x-actionLeft-16);
                if(battleBackground!=null)Panel(new Rect(actionLeft-12,stage.y,actionWidth+24,80));
                var shownAction = PresentedEnemyAction;
                Label(new Rect(actionLeft,stage.y+10,actionWidth,24),shownAction.Title,new GUIStyle(section){fontSize=18});
                FitLabel(new Rect(actionLeft,stage.y+38,actionWidth,42),shownAction.Description,new GUIStyle(story){fontSize=14,alignment=TextAnchor.UpperLeft});
                float handWidth=Mathf.Min(690,size.x-Mathf.Min(310,size.x*.35f)*.8f-78);
                if(session.UsesAxisSelection)DrawReviewActions(left,handWidth);else DrawHand(left,handWidth);
                float actionTop=size.y-52-(size.x<900?152:180);
                float stackGap=8,stackHeight=(player.y-actionTop-stackGap*2)/2;
                Rect escape=new Rect(player.x,actionTop,statusWidth,stackHeight);
                Rect action=new Rect(player.x,actionTop+stackHeight+stackGap,statusWidth,stackHeight);CombatShadow(action);
                if(explorationPresentation && !memoryMenu)
                {
                    bool can=GUI.enabled;GUI.enabled=can&&CanEditReview&&explorationEscapeAllowed;
                    ExplorationEscapeButtonRect=ScreenRect(escape);
                    if(Button(escape,"도망치기",button))EscapeExplorationTurn();
                    GUI.enabled=can;
                }
                ConfirmButtonRect=AdvanceButtonRect=default;
                if(!ResultPending){
                    ConfirmButtonRect=ScreenRect(action);bool enabled=GUI.enabled;
                    GUI.enabled=enabled&&(session.UsesAxisSelection?CanConfirmReview:selected>=0);
                    if(Button(action,session.UsesAxisSelection?ReviewPrimaryLabel:"이 기억으로 대응",primaryCombatButton)){
                        if(session.UsesAxisSelection)ConfirmReviewPrimary();else ConfirmSelectedCard();
                    }GUI.enabled=enabled;
                }else if(!IsCombatAnimating){
                    AdvanceButtonRect=ScreenRect(action);
                    if(Button(action,session.IsFinished?"결과 확인":"다음 턴",primaryCombatButton))AdvanceTurn();
                }
            }
            DrawReactionNotice();
            DrawBoostPresentation();
            DrawCombatGuide();
            DrawExplorationEncounterChoice();
            if(!runMode)Label(new Rect(24,size.y-19,size.x-48,16),"독립 테스트 · 생활 보상과 저장에 반영되지 않습니다.",small);
        }

        private void DrawHand(float left,float handWidth)
        {
            float width=size.x<900?132:148,height=width*1.5f;
            int count=presentationCards.Count;
            if(count==0)return;
            float step=count==1?0:Mathf.Min(width*.85f,(handWidth-width)/(count-1));
            var cards=new Rect[count];
            for(int i=0;i<count;i++)
            {
                float curve=count==1?0:(i-(count-1)*.5f)/((count-1)*.5f);
                cards[i]=new Rect(left+i*step,size.y-52-height+curve*curve*18,width,height);
            }
            var e=Event.current;
            Vector2 point=e.mousePosition;
            if(e.type==EventType.Repaint && UnityEngine.InputSystem.Mouse.current!=null)
            {
                var mouse=UnityEngine.InputSystem.Mouse.current.position.ReadValue();
                point=new Vector2((mouse.x-area.x)/scale,(Screen.height-mouse.y-area.y)/scale);
            }
            // Fixed exposed strips choose the card; raised artwork never steals a neighbouring strip.
            int target=-1;
            for(int i=count-1;i>=0;i--)if(!MemoryCardUnavailable(i) && cards[i].Contains(point)){target=i;break;}
            if(target<0 && hoveredCard>=0 && hoveredCard<count && !MemoryCardUnavailable(hoveredCard))
            {
                var raised=cards[hoveredCard];raised.y-=42;
                if(raised.Contains(point))target=hoveredCard;
            }
            if(e.type==EventType.MouseMove || e.type==EventType.MouseDown || e.type==EventType.MouseDrag)hoveredCard=target;
            // Player builds can report movement only during repaint, unlike editor MouseMove events.
            if(e.type==EventType.Repaint && (point-lastHandPointer).sqrMagnitude>.01f)
            { hoveredCard=target;lastHandPointer=point; }
            int front=hoveredCard>=0?hoveredCard:selected;
            if(front>=0 && MemoryCardUnavailable(front))front=-1;
            for(int i=0;i<count;i++)
            {
                Rect hit=cards[i];hit.width=i==count-1?width:step;
                if(Event.current.type==EventType.Repaint)cardRects.Add(ScreenRect(hit));
                if(i==front && target==i){hit=cards[i];hit.y-=42;hit.height+=42;}
                bool enabled=GUI.enabled;GUI.enabled=enabled&&CanChoosePresentedCard(i);
                if(Button(hit,"",GUIStyle.none))SelectCard(i);
                GUI.enabled=enabled;
            }
            for(int i=0;i<count;i++)if(i!=front)DrawCard(cards[i],i,false);
            if(front>=0){var raised=cards[front];raised.y-=42;DrawCard(raised,front,false);}
        }

        private string ReceiptText()
        {
            var receipt=session.LastReceipt;
            string template = receipt.Difference > 0 ? prototype.positiveResult : receipt.Difference < 0 ? prototype.negativeResult : prototype.equalResult;
            int amount = receipt.Difference > 0 ? receipt.EnemyVigorLost : receipt.ComposureLost;
            return template.Replace("{card}",receipt.HasCard ? presentationCards[receipt.CardIndex].Title : AxisName(receipt.PlayerAxis)).Replace("{amount}",amount.ToString());
        }

        private bool MemoryCardUnavailable(int index)=>session.IsCardUsed(index) || pendingBoost==index;
        private void DrawCard(Rect rect,int index,bool interactive=true)
        {
            var card=presentationCards[index]; bool used=MemoryCardUnavailable(index);
            using var usedOpacity=Visual(used?.45f:1);
            if(selected==index && !used)DrawCardNeon(rect);
            var surface=MemorySurface(card,used,selected==index);
            bool can=CanChoosePresentedCard(index),wasEnabled=GUI.enabled;
            GUI.enabled=wasEnabled&&can;
            if(interactive) { if(Button(rect,"",surface))SelectCard(index); }
            IDisposable visualScope=null;
            if(!interactive && SceneUiRenderer.Current!=null)
                visualScope=SceneUiRenderer.Current.PanelScope(rect,surface);
            else if(!interactive) SceneUiDrawing.Box(rect,GUIContent.none,surface);
            GUI.enabled=wasEnabled;
            DrawMemoryCardFace(rect,card,used);
            if(Event.current.type==EventType.Repaint)RenderedCardCount++;
            visualScope?.Dispose();
        }

        private void DrawOutcome()
        {
            if (explorationPresentation) { DrawExplorationOutcome(); return; }
            ConfirmButtonRect=AdvanceButtonRect=default;
            float width=Mathf.Min(600,size.x-120),height=Mathf.Min(390,size.y-105);
            Rect rect=new Rect((size.x-width)/2,76+(size.y-90-height)/2,width,height);
            Panel(rect);
            var outcome=prototype.OutcomeText(session.Outcome);
            Label(new Rect(rect.x+24,rect.y+18,width-48,40),outcome.title,new GUIStyle(title){alignment=TextAnchor.MiddleCenter});
            if(!runMode)Label(new Rect(rect.x+35,rect.y+66,width-70,73),outcome.description,new GUIStyle(story){alignment=TextAnchor.MiddleLeft});
            Label(new Rect(rect.x+24,rect.y+145,width-48,26),"내 여유  "+session.Composure+"     ·     상대 기세  "+session.EnemyVigor,center);
            Label(new Rect(rect.x+24,rect.y+176,width-48,22),session.UsesAxisSelection ? "진행  " + session.CompletedTurnCount + "턴 · 사용한 기억  " + UsedMemoryCount + "장 / " + presentationCards.Count + "장" : "사용한 기억  "+session.CompletedTurnCount+"장  /  8장",small);
            if(!runMode && session.TryRevealEnemyValues(out var values))
                Label(new Rect(rect.x+24,rect.y+204,width-48,25),"상대의 분배  실행 "+values.Execution+" · 통찰 "+values.Insight+" · 연결 "+values.Connection,small);
            if(!runMode)Label(new Rect(rect.x+24,rect.y+235,width-48,18),"이번 행동 순서",small);
            if(!runMode && session.TryRevealActions(out var actions))
                for(int i=0;i<actions.Count;i++)
                {
                    float cellWidth=(width-48)/7;
                    Label(new Rect(rect.x+24+i*cellWidth,rect.y+257,cellWidth,36),(i+1)+"턴\n"+AxisName(actions[i].Axis),new GUIStyle(center){fontSize = 14});
                }
            if(!runMode)Label(new Rect(rect.x+24,rect.y+296,width-48,18),"독립 테스트 · 생활 보상과 저장에 반영되지 않습니다.",small);
            if(Button(new Rect(rect.center.x-110,rect.yMax-59,220,39),runMode?"계속":"새 대결 시작",button))
            { if(runMode)runCompleted?.Invoke();else ResetEncounter(); }
        }

        private static string AxisName(CombatAxis axis) => axis == CombatAxis.Execution ? "실행" : axis == CombatAxis.Insight ? "통찰" : "연결";
        private void FitLabel(Rect rect,string text,GUIStyle style)
        {
            if(Event.current.type==EventType.Repaint && style.CalcHeight(new GUIContent(text),rect.width)>rect.height+.5f)PresentationTextFits=false;
            Label(rect,text,style);
        }
        private void DrawSprout(Rect rect,bool compact,bool showName=true)
        {
            Track(rect);
            var color=GUI.color;
            Rect platform=new Rect(rect.x+4,rect.center.y+rect.width*.28f,rect.width-8,rect.width*.19f);
            if(!compact){var center=platform.center;platform.size*=1.2f;platform.center=center;}
            SceneUiDrawing.DrawTexture(new Rect(platform.x-8,platform.y+8,platform.width+16,platform.height),groundShadow);
            SceneUiDrawing.DrawTexture(platform,groundSurface);
            GUI.color=color;
            float side=Mathf.Min(rect.width-8,rect.height-(compact?25:50));
            if(!compact)side*=1.2f;
            Rect art=new Rect(rect.center.x-side/2,rect.center.y-side/2+8,side,side);
            art=JellyArt(art);
            SceneUiDrawing.DrawTexture(art,enemyImage,ScaleMode.ScaleToFit,true);
            if(showName)Label(new Rect(rect.x+4,rect.y+3,rect.width-8,22),prototype.enemyTitle,new GUIStyle(section){fontSize = 14,alignment=TextAnchor.MiddleCenter});
        }
        private void DrawIntro()
        {
            ConfirmButtonRect=AdvanceButtonRect=default;
            float width=Mathf.Min(700,size.x-100),height=Mathf.Min(490,size.y-98);
            Rect rect=new Rect((size.x-width)/2,76,width,height); Panel(rect);
            float artWidth=size.x<900?145:200;
            DrawSprout(new Rect(rect.x+16,rect.y+18,artWidth,rect.height-91),false);
            float x=rect.x+artWidth+34,w=rect.width-artWidth-54;
            FitLabel(new Rect(x,rect.y+16,w,22),prototype.sceneLabel,small);
            FitLabel(new Rect(x,rect.y+44,w,65),prototype.introTitle,new GUIStyle(title){fontSize = 14});
            FitLabel(new Rect(x,rect.y+111,w,rect.height-188),prototype.introStory,new GUIStyle(story){fontSize = 14,alignment=TextAnchor.UpperLeft});
            Rect start=new Rect(rect.center.x-105,rect.yMax-57,210,38);StartButtonRect=ScreenRect(start);
            if(Button(start,prototype.startLabel,button))StartEncounter();
        }
        private void DrawHistory()
        {
            ConfirmButtonRect=AdvanceButtonRect=default;
            float width=Mathf.Min(640,size.x-100),height=Mathf.Min(550,size.y-98);
            Rect rect=new Rect((size.x-width)/2,76,width,height);Panel(rect);
            Label(new Rect(rect.x+20,rect.y+10,width-40,28),"전투 기록",section);
            float rowHeight=Mathf.Min(62,(height-96)/7);
            for(int i=0;i<history.Count;i++)
            {
                Rect row=new Rect(rect.x+20,rect.y+45+i*rowHeight,width-40,rowHeight-2);
                FitLabel(row,history[i],new GUIStyle(body){fontSize = 14,alignment=TextAnchor.UpperLeft});
            }
            if(history.Count==0)Label(new Rect(rect.x+20,rect.y+50,width-40,35),session.UsesAxisSelection ? "아직 결정한 행동이 없어요." : "아직 사용한 기억이 없어요.",body);
            Rect close=new Rect(rect.center.x-85,rect.yMax-43,170,32);CloseHistoryButtonRect=ScreenRect(close);
            if(Button(close,"돌아가기",button))CloseHistory();
        }

        private void Meter(Rect rect,string label,float displayed,int actual,int max,Texture2D fill)
        {
            Label(new Rect(rect.x,rect.y-1,40,rect.height+2),label,new GUIStyle(small){fontSize=16});
            string valueText=actual+" / "+max;
            var valueStyle=new GUIStyle(small){fontSize=16,wordWrap=false};
            // Reserve enough room for long resource values inside the enlarged status panel.
            float valueWidth=Mathf.Clamp(valueStyle.CalcSize(new GUIContent(valueText)).x+6,54,94);
            while(valueStyle.fontSize>12 && valueStyle.CalcSize(new GUIContent(valueText)).x>valueWidth-4)valueStyle.fontSize--;
            Rect bar=new Rect(rect.x+43,rect.y+5,Mathf.Max(1,rect.width-46-valueWidth),11);
            SceneUiDrawing.DrawTexture(bar,meterTrack);
            SceneUiDrawing.DrawTexture(new Rect(bar.x,bar.y,bar.width*Mathf.Clamp01(displayed/max),bar.height),fill);
            float fillWidth=bar.width*Mathf.Clamp01(displayed/max);
            if(fillWidth>2)SceneUiDrawing.DrawTexture(new Rect(bar.x+1,bar.y+1,Mathf.Max(0,fillWidth-2),2),meterShine);
            Label(new Rect(rect.xMax-valueWidth,rect.y-2,valueWidth,rect.height+4),valueText,valueStyle);
            Track(rect);
        }
        private void Panel(Rect rect) {Track(rect);CombatShadow(rect);SceneUiDrawing.Box(rect,GUIContent.none,panelSurface);}
        private void DrawDecoration(Rect rect,Texture2D texture,float alpha)
        {var color=GUI.color;GUI.color=new Color(1,1,1,alpha);SceneUiDrawing.DrawTexture(rect,texture);GUI.color=color;}
        private void Label(Rect rect,string text,GUIStyle style)
        {Track(rect);if(Event.current.type==EventType.Repaint)labels.Add(text);SceneUiDrawing.Label(rect,text,style);}
        private bool Button(Rect rect,string text,GUIStyle style)
        {
            Track(rect);
            if(SceneUiRenderer.Current!=null)
            {
                var native=new GUIStyle(style) { font=style.font!=null?style.font:center.font,fontSize=style.fontSize>0?style.fontSize:center.fontSize,alignment=TextAnchor.MiddleCenter,wordWrap=center.wordWrap };
                if(GUI.enabled && PresentationHovered(rect))native.normal.background=style.hover.background;
                native.normal.textColor=GUI.enabled?style.normal.textColor:combatMuted;
                return SceneUiRenderer.Current.Button(rect,text,native);
            }
            var e=Event.current;
            // GUI.Button retains press ownership until release; scaled art never changes its hit rectangle.
            if(GUI.enabled&&e.type==EventType.MouseDown&&e.button==0&&rect.Contains(e.mousePosition))
            {pressedRect=rect;pointerHeld=true;}
            bool result=GUI.Button(rect,GUIContent.none,style);
            float amount=pointerHeld&&pressedRect==rect&&GUIUtility.hotControl!=0?1:0;
            var prior=GUI.matrix;
            if(amount>0)
                GUI.matrix=prior*Matrix4x4.Translate(new Vector3(rect.center.x,rect.center.y+2,0))*
                    Matrix4x4.Scale(new Vector3(.97f,.97f,1))*Matrix4x4.Translate(-new Vector3(rect.center.x,rect.center.y,0));
            if(text!="")Label(rect,text,new GUIStyle(center){fontSize=style.fontSize>0?style.fontSize:center.fontSize,normal={textColor=GUI.enabled?style.normal.textColor:combatMuted}});
            GUI.matrix=prior;return DialogueAdvanceAudio.Click(result);
        }

        private void EnsureStyles()
        {
            if(title!=null)return;
            Color ink=new Color32(51,65,55,255),muted=new Color32(104,116,100,255);
            panel=Texture(new Color32(255,253,248,238),12);
            threatBadge=CreateThreatBadge();
            green=Texture(new Color32(152,186,139,255),10);gold=Texture(new Color32(222,186,109,255),10);
            lilac=Texture(new Color32(222,214,237,255),10);
            body=new GUIStyle(GUI.skin.label){font=typography.InterfaceFont,fontSize = 14,wordWrap=true,alignment=TextAnchor.MiddleLeft,padding=new RectOffset()};
            body.normal.textColor=ink;
            small=new GUIStyle(body){fontSize = 14};small.normal.textColor=muted;
            story=new GUIStyle(body){font=typography.StoryFont,fontSize = 16};
            title=new GUIStyle(body){font=typography.TitleFont,fontSize = 18};
            section=new GUIStyle(title){fontSize = 16};
            center=new GUIStyle(body){fontSize = 14,alignment=TextAnchor.MiddleCenter};
            button=ButtonStyle(green,Texture(new Color32(204,225,198,255),12),Texture(new Color32(167,194,165,255),12));
            cardButton=ButtonStyle(Texture(new Color32(255,253,248,255),12),Texture(new Color32(233,240,224,255),12),green);
            selectedButton=ButtonStyle(Texture(new Color32(211,229,203,255),12),green,green);
            usedButton=ButtonStyle(Texture(new Color32(224,225,219,255),12),panel,panel);
            InitializeCombatPresentation(ink,muted);
            button=PresentationButton(new Color32(245,248,239,255),new Color32(232,240,222,255),new Color32(218,231,207,255),new Color32(205,218,193,255));
            cardButton=PresentationButton(new Color32(255,253,247,255),new Color32(242,246,232,255),new Color32(225,237,214,255),new Color32(208,219,195,255));
            selectedButton=PresentationButton(new Color32(235,244,223,255),new Color32(228,239,212,255),new Color32(214,232,193,255),new Color32(148,181,130,255),1.8f);
            usedButton=PresentationButton(new Color32(237,237,228,255),new Color32(237,237,228,255),new Color32(237,237,228,255),new Color32(214,218,207,255));
        }
        private GUIStyle ButtonStyle(Texture2D normal,Texture2D hover,Texture2D active)
        {
            var s=new GUIStyle(GUI.skin.button){border=new RectOffset(12,12,12,12),padding=new RectOffset(),margin=new RectOffset()};
            s.normal.background=normal;s.hover.background=hover;s.active.background=active;s.focused.background=normal;
            s.onNormal.background=normal;s.onHover.background=hover;s.onActive.background=active;return s;
        }
        private Texture2D CreateThreatBadge()
        {
            var texture=new Texture2D(64,64,TextureFormat.RGBA32,false){hideFlags=HideFlags.HideAndDontSave,filterMode=FilterMode.Bilinear};
            var pixels=new Color[4096];
            Color rim=new Color32(95,117,93,220),fill=new Color(1,1,1,.72f);
            for(int y=0;y<64;y++)for(int x=0;x<64;x++)
            {
                float distance=Vector2.Distance(new Vector2(x+.5f,y+.5f),new Vector2(32,32));
                Color color=Color.Lerp(fill,rim,Mathf.Clamp01(distance-28.5f));
                color.a*=Mathf.Clamp01(32-distance);pixels[y*64+x]=color;
            }
            texture.SetPixels(pixels);texture.Apply();textures.Add(texture);return texture;
        }
        private Texture2D Texture(Color color,float radius)
        {
            var texture=new Texture2D(64,64,TextureFormat.RGBA32,false){hideFlags=HideFlags.HideAndDontSave,filterMode=FilterMode.Bilinear};
            var pixels=new Color[4096];
            for(int y=0;y<64;y++)for(int x=0;x<64;x++)
            {
                float dx=Mathf.Max(radius-x-.5f,0,x+.5f-(64-radius));
                float dy=Mathf.Max(radius-y-.5f,0,y+.5f-(64-radius));
                float a=Mathf.Clamp01(radius-Mathf.Sqrt(dx*dx+dy*dy)+.5f);
                pixels[y*64+x]=new Color(color.r,color.g,color.b,color.a*a);
            }
            texture.SetPixels(pixels);texture.Apply();textures.Add(texture);return texture;
        }
        private void OnDisable() { ResetPointer(); ReleaseVisualResources(); }
        private void OnDestroy() => ReleaseVisualResources();
        private void ReleaseVisualResources()
        {
            foreach (var texture in textures)
                if (texture != null) { if (Application.isPlaying) Destroy(texture); else DestroyImmediate(texture); }
            textures.Clear();
            title = section = body = story = small = center = button = cardButton = selectedButton = usedButton = null;
            panel = green = gold = lilac = threatBadge = null;
            ReleaseCombatPresentation();
        }
    }
}
