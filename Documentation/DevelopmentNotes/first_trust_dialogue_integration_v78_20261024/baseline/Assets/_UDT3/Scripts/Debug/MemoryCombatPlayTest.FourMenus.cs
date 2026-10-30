using System;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.UI;
using UDT3.State;
namespace UDT3.DebugTools
{
    public sealed partial class MemoryCombatPlayTest
    {
        [SerializeField] private bool reviewFourMenus;
        private MemoryCombatReviewProfile reviewProfile;
        [NonSerialized] private PlayerState reviewPlayerSource;
        [NonSerialized] private CombatStatSnapshot statSnapshot;
        public CombatStatSnapshot StatSnapshot => statSnapshot;
        /// <summary>Explicit caller source. This test never finds a life host or loads the Owner save.</summary>
        public void ConfigureForPlayerReview(CombatEncounterDefinition baseline,int cardCount,PlayerState player)
        {
            var resolved=ReviewProfile().CreateForPlayer(baseline,cardCount,player,out var captured);
            ConfigureForAudit(resolved); statSnapshot=captured;reviewPlayerSource=player;
            if(!string.IsNullOrWhiteSpace(player.PlayerName))SetPlayerDisplayName(player.PlayerName);
        }
        private bool memoryMenu;
        private int selectedAxis=-1, pendingBoost=-1;
        private int encounterEpoch;
        public bool MemoryMenuOpen => memoryMenu;
        public int SelectedAxisIndex => selectedAxis;
        public int PendingBoostCardIndex => pendingBoost;
        public Rect MemoryMenuButtonRect { get; private set; }
        public Rect BackToActionsButtonRect { get; private set; }
        private readonly Rect[] axisButtonRects=new Rect[3];
        public System.Collections.Generic.IReadOnlyList<Rect> AxisButtonRects => Array.AsReadOnly(axisButtonRects);
        private MemoryCombatReviewProfile ReviewProfile() => reviewProfile ?? (reviewProfile=MemoryCombatReviewProfile.Load());
        private int ReviewCardCount
        {
            get
            {
#if UNITY_EDITOR
                int requested=UnityEditor.SessionState.GetInt("UDT3.CombatFourMenu.CardCount",-1);
                if(requested>=0 && requested<=8)return requested;
#endif
                return ReviewProfile().defaultCardCount;
            }
        }
        private string PresentationGroup()
        {
            if(session==null)return "Combat · Rebinding";
            string page=historyOpen ? "History" : showingIntro ? "Intro" : showingOutcome ? "Outcome" : "Battle";
            // Different turn/panel keys prevent a queued click from operating a new page or turn.
            if(session.UsesAxisSelection)return "Combat V06 · " + encounterEpoch + " · " + page + " · " + session.TurnIndex + " · " + memoryMenu + " · " + ResultPending + " · " + ExplorationEncounterChoiceOpen;
            return "Combat · " + page;
        }
        private bool CanEditReview => !IsCombatInputBlocked && session!=null && session.UsesAxisSelection && !session.IsFinished &&
            !session.AwaitingAdvance && !showingIntro && !showingOutcome && !historyOpen;
        private bool CanChoosePresentedCard(int index) => session!=null && session.CanPlayCard(index) &&
            (!session.UsesAxisSelection || (CanEditReview && memoryMenu && pendingBoost<0));
        private bool CanConfirmReview => CanEditReview && (memoryMenu ? selected>=0 && pendingBoost<0 : selectedAxis>=0);
        private string ReviewPrimaryLabel => memoryMenu ? "이 기억으로 강화" : "결정";
        private int UsedMemoryCount { get { int count=0; for(int i=0;i<presentationCards.Count;i++)if(session.IsCardUsed(i))count++; return count; } }
        private void ResetReviewSelection()
        { memoryMenu=false; selectedAxis=pendingBoost=-1; MemoryMenuButtonRect=BackToActionsButtonRect=default; }
        public int ReviewResponseValue(CombatAxis axis)
        {
            if(session==null || !session.UsesAxisSelection)throw new InvalidOperationException("Axis selection session required.");
            return checked(session.BaseValues.Get(axis)+(pendingBoost<0?0:presentationCards[pendingBoost].Values.Get(axis)));
        }
        public bool ChooseAxis(CombatAxis axis)
        {
            if(!CanEditReview || memoryMenu || axis<CombatAxis.Execution || axis>CombatAxis.Connection)return false;
            selectedAxis=(int)axis; selectedTurn=session.TurnIndex; return true;
        }
        public bool OpenMemoryMenu()
        {
            if(!CanEditReview || memoryMenu)return false;
            memoryMenu=true; selected=-1; ResetPointer(); return true;
        }
        public bool ReturnToActions()
        {
            if(!CanEditReview || !memoryMenu)return false;
            memoryMenu=false; selected=-1; ResetPointer(); return true;
        }
        public bool ConfirmMemoryBoost(MemoryCombatSession expectedSession,int expectedTurn)
        {
            if(!CanEditReview || !memoryMenu || pendingBoost>=0 || selected<0 ||
                !ReferenceEquals(session,expectedSession) || expectedTurn!=session.TurnIndex || !session.CanPlayCard(selected))return false;
            // Reservation only. Session owns the one successful consumption at decision time.
            pendingBoost=selected; StartBoostPresentation(selected); selected=-1; memoryMenu=false; ResetPointer(); return true;
        }
        public bool CommitDecision(MemoryCombatSession expectedSession,int expectedTurn)
        {
            if(!CanEditReview || memoryMenu || selectedAxis<0 || !ReferenceEquals(session,expectedSession) || expectedTurn!=session.TurnIndex)return false;
            string action=session.CurrentAction.Title;
            CombatTurnReceipt receipt;
            if(explorationPresentation)
            { if(!TryCommitExplorationDecision(expectedTurn,(CombatAxis)selectedAxis,pendingBoost,out receipt))return false; }
            else if(!session.TryDecide(expectedTurn,(CombatAxis)selectedAxis,pendingBoost,out receipt,out _))return false;
            string change=receipt.EnemyVigorLost>0 ? "기세 -"+receipt.EnemyVigorLost : receipt.ComposureLost>0 ? "여유 -"+receipt.ComposureLost : "변화 없음";
            string source=receipt.HasCard ? presentationCards[receipt.CardIndex].Title : "기억 미사용";
            history.Add((receipt.TurnIndex+1)+"턴 · "+action+"\n"+AxisName(receipt.PlayerAxis)+" "+receipt.ResponseValue+" · "+source+" → "+change);
            StartTurnReaction(); selected=selectedTurn=-1; ResetPointer(); runCheckpoint?.Invoke(); return true;
        }
        public bool ConfirmReviewPrimary() => session!=null && (memoryMenu ? ConfirmMemoryBoost(session,selectedTurn) : CommitDecision(session,session.TurnIndex));
        private void DrawReviewActions(float left,float width)
        {
            MemoryMenuButtonRect=BackToActionsButtonRect=default;
            float height=size.x<900?152:180, top=size.y-52-height;
            if(memoryMenu)
            {
                float cardTop=size.y-52-(size.x<900?132:148)*1.5f;
                Rect back=new Rect(left,Mathf.Min(top-45,cardTop-77),94,27); BackToActionsButtonRect=ScreenRect(back);
                bool prior=GUI.enabled;GUI.enabled=prior&&CanEditReview;
                if(Button(back,"뒤로",button))ReturnToActions(); GUI.enabled=prior;
                if(presentationCards.Count==0)FitLabel(new Rect(left,top,width,48),"보유한 기억카드가 없습니다.",center);
                else DrawHand(left,width);
                if(pendingBoost>=0)FitLabel(new Rect(left+106,top-45,width-106,27),"이번 턴의 기억 강화가 대기 중입니다.",small);
                return;
            }
            if(ResultPending && !IsCombatAnimating)
            {
                Panel(new Rect(left,top,width,height));
                string result=ReceiptText();
                FitLabel(new Rect(left+16,top+12,width-32,height-40),result,body);
                return;
            }
            float gap=8,w=(width-gap)/2*.85f,h=(height-gap)/2;
            string[] descriptions={"체력·기민·재주 능력치에 영향을 받습니다.","지식·관찰·예측 능력치에 영향을 받습니다.","공감·통솔·창의 능력치에 영향을 받습니다.","기억을 사용해 이번 턴의 능력을 강화합니다."};
            for(int i=0;i<4;i++)
            {
                Rect r=new Rect(left+(i%2)*(w+gap),top+(i/2)*(h+gap),w,h);
                if(i<3)axisButtonRects[i]=ScreenRect(r);else MemoryMenuButtonRect=ScreenRect(r);
                bool prior=GUI.enabled; GUI.enabled=prior&&CanEditReview;
                CombatShadow(r);
                if(Button(r,"",i==selectedAxis?chosenAxisSurfaces[i]:axisSurfaces[i]))
                { if(i<3)ChooseAxis((CombatAxis)i);else OpenMemoryMenu(); }
                GUI.enabled=prior;
                ActionAccent(r,i,i==selectedAxis);
                if(i==3)FitLabel(new Rect(r.x+14,r.y+7,r.width-28,23),"기억카드",new GUIStyle(section){fontSize=18});
                else DrawBoostAxisCaption(r,(CombatAxis)i);
                FitLabel(new Rect(r.x+14,r.y+34,r.width-28,r.height-39),descriptions[i],new GUIStyle(body){fontSize=14,normal={textColor=combatMuted}});
            }
        }
    }
}
