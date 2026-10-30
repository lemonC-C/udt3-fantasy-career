using UnityEngine;
using UnityEngine.InputSystem;
using UDT3.Runtime;
using UDT3.ExplorationPreview;
using UDT3.State;
using UDT3.UI;

namespace UDT3.DebugTools
{
    public sealed partial class HalfMonthPlanPlayTest
    {
        [Header("탐방 · 새로 시작하는 활동에 수동 타일맵 사용")]
        public bool enableManualTilemapExploration=true;
        private ManualExplorationMapView manualExplorationView;
        private ExplorationProgressState manualViewOwner;
        private bool manualWorldMapOpen;
        private ExplorationProgressState manualReturnOwner;
        private bool manualReturnFromBoundary;
        private int manualReturnDx,manualReturnDy,manualReturnTileX,manualReturnTileY;
        private PreviewMapId manualReturnField;
        private double manualReturnOpenedAt;
        private const string ManualReturnPrompt="탐방을 끝내고 마을로 돌아가시겠습니까?";
        public bool IsManualExplorationReturnConfirmationOpen=>manualReturnOwner!=null;
        public bool IsManualExplorationMapVisible=>currentScreen==PlanScreen.Exploration&&
            lifeRunState?.ExplorationProgress?.UsesManualMap==true&&!IsExplorationRecoveryPending&&!lifeRunState.ExplorationProgress.InCombat&&!lifeRunState.ExplorationProgress.EncounterPending;
        public bool CanMoveManualExploration=>isActiveAndEnabled&&IsManualExplorationMapVisible&&lifeRunState.ExplorationProgress.Phase==ExplorationPhase.Moving&&
            !localPresentationBusy&&!IsCoreInputLocked()&&!explorationPaused&&!IsScreenTransitioning&&!ShouldPresentTrustNotice&&!manualWorldMapOpen&&manualHudPopup==0&&!IsManualPickupPopupOpen&&!IsManualExplorationReturnConfirmationOpen&&
            Application.isFocused&&FindAnyObjectByType<LifeMenuView>()?.IsOpen!=true;
        private void SyncManualExplorationView()
        {
            var state=lifeRunState?.ExplorationProgress;
            if(state?.UsesManualMap!=true||state.IsSettled&&!state.IsRecoveryPending){ReleaseManualExplorationView();return;}
            if(manualExplorationView!=null&&!ReferenceEquals(manualViewOwner,state))ReleaseManualExplorationView();
            if(manualExplorationView==null&&IsManualExplorationMapVisible)
            {
                var go=new GameObject("탐방 타일맵 · 실제 활동 표시");manualExplorationView=go.AddComponent<ManualExplorationMapView>();
                manualViewOwner=state;manualExplorationView.Configure(typography,MoveManualExploration,()=>DismissManualPickupPopup());
            }
            if(manualExplorationView!=null)
            {
                manualExplorationView.gameObject.SetActive(IsManualExplorationMapVisible);
                if(IsManualExplorationMapVisible)manualExplorationView.Present(state.MapState,CanMoveManualExploration,IsManualPickupPopupOpen);
            }
            var pickupKeyboard=Keyboard.current;
            if(IsManualPickupPopupOpen && Time.frameCount>manualPickupOpenedFrame && pickupKeyboard!=null &&
                (pickupKeyboard.wKey.wasPressedThisFrame || pickupKeyboard.aKey.wasPressedThisFrame || pickupKeyboard.sKey.wasPressedThisFrame || pickupKeyboard.dKey.wasPressedThisFrame ||
                 pickupKeyboard.upArrowKey.wasPressedThisFrame || pickupKeyboard.leftArrowKey.wasPressedThisFrame || pickupKeyboard.downArrowKey.wasPressedThisFrame || pickupKeyboard.rightArrowKey.wasPressedThisFrame))
                DismissManualPickupPopup();
            if(IsManualExplorationMapVisible&&manualHudPopup==0&&!IsManualPickupPopupOpen&&!IsManualExplorationReturnConfirmationOpen&&!IsCoreInputLocked()&&
                !IsScreenTransitioning&&!ShouldPresentTrustNotice&&FindAnyObjectByType<LifeMenuView>()?.IsOpen!=true&&
                Keyboard.current?.mKey.wasPressedThisFrame==true)manualWorldMapOpen=!manualWorldMapOpen;
        }
        private void ReleaseManualExplorationView()
        {
            if(manualExplorationView!=null)
            {
                var root=manualExplorationView.gameObject;root.SetActive(false);
                if(Application.isPlaying)Destroy(root);else DestroyImmediate(root);
            }
            manualExplorationView=null;manualViewOwner=null;manualWorldMapOpen=false;manualReturnOwner=null;manualHudPopup=0;manualPickupPending=false;
        }
        public bool MoveManualExploration(int dx,int dy)
        {
            if(!CanMoveManualExploration)return false;
            if(ManualExplorationSession.IsVillageReturnStep(lifeRunState,dx,dy))
            {RequestManualExplorationReturn(dx,dy,true);return false;}
            int beforePickup=lifeRunState.ExplorationProgress.CollectedQuantity;
            if(!ManualExplorationSession.Move(lifeRunState,dx,dy,out string reason)){if(!string.IsNullOrEmpty(reason))feedback=reason;return false;}
            manualExplorationView?.Present(lifeRunState.ExplorationProgress.MapState,CanMoveManualExploration);
            bool saved=SaveLifeProgress("EXPLORATION_MANUAL_STEP");
            if(saved && lifeRunState.ExplorationProgress.CollectedQuantity>beforePickup)
            {
                manualPickupText=lifeRunState.ExplorationProgress.LastEventText;
                manualPickupPending=true;manualPickupOpenedFrame=Time.frameCount;
                manualExplorationView?.Present(lifeRunState.ExplorationProgress.MapState,false,true);
            }
            return saved;
        }

        public bool RequestManualExplorationReturn()=>RequestManualExplorationReturn(0,0,false);
        private bool RequestManualExplorationReturn(int dx,int dy,bool fromBoundary)
        {
            if(!CanMoveManualExploration)return false;
            var state=lifeRunState.ExplorationProgress;
            if(fromBoundary ? !ManualExplorationSession.IsVillageReturnStep(lifeRunState,dx,dy) : state.MapState.Field!=PreviewMapId.Village)return false;
            manualReturnOwner=state;manualReturnFromBoundary=fromBoundary;manualReturnDx=dx;manualReturnDy=dy;
            manualReturnField=state.MapState.Field;manualReturnTileX=state.MapState.TileX;manualReturnTileY=state.MapState.TileY;
            manualReturnOpenedAt=Time.realtimeSinceStartupAsDouble;
            manualWorldMapOpen=false;pendingUiAction=null;
            manualExplorationView?.Present(state.MapState,false);
            return true;
        }

        public bool ChooseManualExplorationReturn(bool returnToVillage)
        {
            if(!IsManualExplorationReturnConfirmationOpen)return false;
            if(!returnToVillage)
            {
                ResetManualExplorationReturnPrompt();
                return true;
            }
            if(IsSaveBlocked||IsCoreInputLocked()||IsScreenTransitioning||ShouldPresentTrustNotice||explorationPaused||!Application.isFocused||
                currentScreen!=PlanScreen.Exploration||FindAnyObjectByType<LifeMenuView>()?.IsOpen==true)return false;
            var state=lifeRunState?.ExplorationProgress;
            if(!ReferenceEquals(state,manualReturnOwner)||state.MapState==null||state.MapState.Field!=manualReturnField||
                state.MapState.TileX!=manualReturnTileX||state.MapState.TileY!=manualReturnTileY)
            {ResetManualExplorationReturnPrompt();return false;}
            string reason;
            bool returned=manualReturnFromBoundary
                ? ManualExplorationSession.ReturnThroughVillageExit(lifeRunState,manualReturnDx,manualReturnDy,out reason)
                : ManualExplorationSession.Return(lifeRunState,out reason);
            if(!returned){feedback=reason;ResetManualExplorationReturnPrompt();return false;}
            ResetManualExplorationReturnPrompt();
            // A failed checkpoint leaves a finished outing for save retry, without applying its XP twice.
            if(!SaveLifeProgress("EXPLORATION_MANUAL_RETURN"))return false;
            return FinishExplorationActivity();
        }

        private void ResetManualExplorationReturnPrompt()
        {
            manualReturnOwner=null;
            var state=lifeRunState?.ExplorationProgress;
            if(state?.UsesManualMap==true)manualExplorationView?.Present(state.MapState,false);
        }

        private void DrawManualExplorationReturnPrompt()
        {
            BlackOverlay(.65f);
            Rect question=new Rect((viewWidth-640)/2,viewHeight*.5f-122,640,100);
            Box(question,card,"ManualExplorationReturnPrompt");
            Label(Inset(question,18),ManualReturnPrompt,new GUIStyle(centeredBody){wordWrap=true},"ManualExplorationReturnPromptText");
            bool ready=!IsSaveBlocked&&!IsCoreInputLocked()&&!IsScreenTransitioning&&Application.isFocused&&
                FindAnyObjectByType<LifeMenuView>()?.IsOpen!=true&&
                Time.realtimeSinceStartupAsDouble-manualReturnOpenedAt>=ChoicePopupPresentation.RevealDuration;
            var choices=new[]{new ChoicePopupOption("예"),new ChoicePopupOption("아니오")};
            int clicked=ChoicePopupPresentation.Draw(new Vector2(viewWidth,viewHeight),question,choices,typography,
                manualReturnOpenedAt,ready,out Rect popup,out bool fits,question.yMax+12);
            if(Event.current.type==EventType.Repaint)
            {PresentedChoicePopupRect=popup;PresentedChoiceRetainedPanelRect=question;ChoicePopupTextsFit=fits;}
            if(clicked>=0)Queue(()=>ChooseManualExplorationReturn(clicked==0));
        }
        private void DrawManualExplorationScreen()
        {
            var state=lifeRunState.ExplorationProgress;if(state.InCombat || state.EncounterPending)return;
            PageBody("탐방");
            DrawManualExplorationHud();
            if(IsManualExplorationReturnConfirmationOpen){DrawManualExplorationReturnPrompt();return;}
            if(manualWorldMapOpen){DrawManualWorldMap();return;}
            if(manualHudPopup!=0){DrawManualHudPopup();return;}
            if(state.IsFinished)
            {if(BottomButton(default,"귀환 결과 확인",primaryButton))QueueView(()=>FinishExplorationActivity());}
            else {DrawPreparedQuestStations();DrawManualHudButtons();}
            if(IsManualPickupPopupOpen)DrawManualPickupPopup();
        }
        private void DrawManualWorldMap()
        {
            BlackOverlay(.65f);Rect panel=new Rect((viewWidth-840)/2,76,840,viewHeight-106);Box(panel,card);
            Label(new Rect(panel.x+15,panel.y+8,panel.width-30,26),"탐방 지도 · 현재 위치는 노란색",centeredBody);
            float sx=111,sy=(panel.height-104)/9;
            foreach(var map in ExplorationPreviewMap.Definitions)
            {
                Rect cell=new Rect(panel.center.x+map.Coordinate.x*sx-52,panel.y+50+(4-map.Coordinate.y)*sy,104,sy-4);
                var style=new GUIStyle(resourcePanel);Color old=GUI.color;
                if(map.Id==lifeRunState.ExplorationProgress.MapState.Field)GUI.color=new Color(1,.86f,.4f);
                Box(cell,style);GUI.color=old;
                Label(Inset(cell,2),map.Name+(string.IsNullOrEmpty(map.Difficulty)?"":" · "+map.Difficulty),new GUIStyle(centeredSmall){fontSize=11,wordWrap=true});
            }
            if(Button(new Rect(panel.center.x-70,panel.yMax-43,140,30),"닫기 · M",button))QueueView(()=>manualWorldMapOpen=false);
        }
    }
}
