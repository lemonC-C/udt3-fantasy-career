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
        public bool IsManualExplorationMapVisible=>currentScreen==PlanScreen.Exploration&&
            lifeRunState?.ExplorationProgress?.UsesManualMap==true&&!IsExplorationRecoveryPending&&!lifeRunState.ExplorationProgress.InCombat;
        public bool CanMoveManualExploration=>isActiveAndEnabled&&IsManualExplorationMapVisible&&lifeRunState.ExplorationProgress.Phase==ExplorationPhase.Moving&&
            !IsCoreInputLocked()&&!explorationPaused&&!IsScreenTransitioning&&!ShouldPresentTrustNotice&&!manualWorldMapOpen&&
            Application.isFocused&&FindAnyObjectByType<LifeMenuView>()?.IsOpen!=true;
        private void SyncManualExplorationView()
        {
            var state=lifeRunState?.ExplorationProgress;
            if(state?.UsesManualMap!=true||state.IsSettled&&!state.IsRecoveryPending){ReleaseManualExplorationView();return;}
            if(manualExplorationView!=null&&!ReferenceEquals(manualViewOwner,state))ReleaseManualExplorationView();
            if(manualExplorationView==null&&IsManualExplorationMapVisible)
            {
                var go=new GameObject("탐방 타일맵 · 실제 활동 표시");manualExplorationView=go.AddComponent<ManualExplorationMapView>();
                manualViewOwner=state;manualExplorationView.Configure(typography,MoveManualExploration);
            }
            if(manualExplorationView!=null)
            {
                manualExplorationView.gameObject.SetActive(IsManualExplorationMapVisible);
                if(IsManualExplorationMapVisible)manualExplorationView.Present(state.MapState,CanMoveManualExploration);
            }
            if(IsManualExplorationMapVisible&&Keyboard.current?.mKey.wasPressedThisFrame==true)manualWorldMapOpen=!manualWorldMapOpen;
        }
        private void ReleaseManualExplorationView()
        {
            if(manualExplorationView!=null)
            {
                var root=manualExplorationView.gameObject;root.SetActive(false);
                if(Application.isPlaying)Destroy(root);else DestroyImmediate(root);
            }
            manualExplorationView=null;manualViewOwner=null;manualWorldMapOpen=false;
        }
        public bool MoveManualExploration(int dx,int dy)
        {
            if(!CanMoveManualExploration)return false;
            if(!ManualExplorationSession.Move(lifeRunState,dx,dy,out string reason)){if(!string.IsNullOrEmpty(reason))feedback=reason;return false;}
            return SaveLifeProgress("EXPLORATION_MANUAL_STEP");
        }
        private void DrawManualExplorationScreen()
        {
            var state=lifeRunState.ExplorationProgress;if(state.InCombat)return;
            PageBody("탐방");
            if(manualWorldMapOpen){DrawManualWorldMap();return;}
            var current=ExplorationPreviewMap.Definition(state.MapState.Field);
            Rect info=new Rect(24,88,420,106);Box(info,resourcePanel);
            Label(new Rect(info.x+14,info.y+8,info.width-28,28),ExplorationPreviewMap.DisplayName(current.Id),section);
            Label(new Rect(info.x+14,info.y+40,info.width-28,25),"여유 "+state.CurrentMargin.ToString("0.0")+" / "+state.MaximumMargin+"     탐방 "+state.ElapsedHours.ToString("0.0")+" / "+state.TotalHours+"시간",body);
            Label(new Rect(info.x+14,info.y+70,info.width-28,24),"확보 "+state.CollectedQuantity+"개     목표: "+ManualExplorationSession.TargetName(state.RegionId),small);
            Rect notice=new Rect(240,viewHeight-164,viewWidth-480,38);
            if(!string.IsNullOrEmpty(state.LastEventText)){Box(notice,resourcePanel);Label(Inset(notice,8),state.LastEventText,centeredSmall);}
            if(state.EncounterPending)
            {
                Rect ask=new Rect((viewWidth-560)/2,(viewHeight-130)/2,560,130);Box(ask,card);
                Label(new Rect(ask.x+16,ask.y+18,ask.width-32,40),"새싹과 마주쳤습니다. · 위협 "+state.EnemyThreat,centeredTitle);
                Label(new Rect(ask.x+16,ask.y+68,ask.width-32,38),"도주 성공률 "+(state.EscapeProbability*100).ToString("0.#")+"%",centeredBody);
                if(BottomButton(default,"싸운다",primaryButton))QueueView(()=>ChooseExplorationEncounter(true));
                if(BottomButton(default,"도망친다",button))QueueView(()=>ChooseExplorationEncounter(false));
            }
            else if(state.IsFinished)
            {if(BottomButton(default,"귀환 결과 확인",primaryButton))QueueView(()=>FinishExplorationActivity());}
            else
            {
                if(BottomButton(default,"전체 지도 · M",button))QueueView(()=>manualWorldMapOpen=!manualWorldMapOpen);
                if(BottomButton(default,"6시간 쉬기",button))QueueView(()=>{if(ExplorationSlotSession.Camp(lifeRunState,out _))SaveLifeProgress("EXPLORATION_MANUAL_CAMP");});
                if(current.Id==PreviewMapId.Village&&BottomButton(default,"탐방 마치기",primaryButton))QueueView(()=>{if(ManualExplorationSession.Return(lifeRunState,out _))SaveLifeProgress("EXPLORATION_MANUAL_RETURN");});
            }
            if(manualWorldMapOpen)DrawManualWorldMap();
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
