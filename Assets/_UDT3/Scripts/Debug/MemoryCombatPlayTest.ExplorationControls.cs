using System;
using UnityEngine;
using UDT3.UI;
namespace UDT3.DebugTools
{
    public sealed partial class MemoryCombatPlayTest
    {
        private Func<bool> explorationEncounterPending;
        private Func<bool,bool> explorationEncounterChoose;
        private Func<int,bool> explorationEscapeTurn;
        private bool explorationEscapeAllowed=true;
        public bool ExplorationEncounterChoiceOpen=>explorationPresentation && explorationEncounterPending?.Invoke()==true;
        public Rect ExplorationEscapeButtonRect {get;private set;}
        public Rect ExplorationFightChoiceRect {get;private set;}
        public Rect ExplorationFleeChoiceRect {get;private set;}
        public void ConfigureExplorationControls(Func<bool> pending,Func<bool,bool> choose,Func<int,bool> escape,bool canEscape=true)
        {explorationEncounterPending=pending;explorationEncounterChoose=choose;explorationEscapeTurn=escape;explorationEscapeAllowed=canEscape;}
        public bool ChooseExplorationBattleEntry(bool fight)
        {
            if(!ExplorationEncounterChoiceOpen || IsCombatAnimating || ExplorationPresentationInputBlocked)return false;
            if(!explorationEncounterChoose(fight))return false;
            if(ExplorationPresentationVisible && !ExplorationEncounterChoiceOpen)
            {
                if(!RefreshExplorationSession())return false;
                displayedComposure=session.Composure;displayedVigor=session.EnemyVigor;
                ResetReviewSelection();ResetPointer();
            }
            return true;
        }
        public bool EscapeExplorationTurn()
        {
            if(!explorationPresentation || !explorationEscapeAllowed || !CanEditReview || memoryMenu || explorationEscapeTurn==null)return false;
            if(!explorationEscapeTurn(session.TurnIndex))return false;
            ResetReviewSelection();ResetPointer();
            if(!ExplorationPresentationVisible)return true;
            if(!RefreshExplorationSession())return false;
            if(session.AwaitingAdvance)StartTurnReaction();
            else if(session.IsFinished){showingOutcome=true;ResetCombatMotion();}
            return true;
        }
        private void DrawExplorationEncounterChoice()
        {
            if(!ExplorationEncounterChoiceOpen || entranceElapsed>=0 && entranceElapsed<EnemyStart+enemyEntranceSeconds)return;
            Rect panel=new Rect((size.x-480)/2,size.y*.5f-83,480,166);Panel(panel);
            FitLabel(new Rect(panel.x+20,panel.y+18,panel.width-40,38),"어떻게 하시겠습니까?",new GUIStyle(title){alignment=TextAnchor.MiddleCenter});
            Rect fight=new Rect(panel.center.x-194,panel.y+88,184,42),flee=new Rect(panel.center.x+10,panel.y+88,184,42);
            ExplorationFightChoiceRect=ScreenRect(fight);ExplorationFleeChoiceRect=ScreenRect(flee);
            bool previous=GUI.enabled;GUI.enabled=!IsCombatAnimating&&!ExplorationPresentationInputBlocked;
            if(Button(fight,"싸운다",primaryCombatButton))ChooseExplorationBattleEntry(true);
            if(Button(flee,"도망친다",button))ChooseExplorationBattleEntry(false);
            GUI.enabled=previous;
        }
    }
}
