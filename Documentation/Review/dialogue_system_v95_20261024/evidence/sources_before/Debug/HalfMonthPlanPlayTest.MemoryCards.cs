using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UDT3.Runtime;
using UDT3.UI;
using UDT3.Core;
namespace UDT3.DebugTools {
    public sealed partial class HalfMonthPlanPlayTest {
        public const string MemoryGuideStartedTag="TAG_UI_APRIL_MEMORY_GUIDE_STARTED";
        public const string MemoryGuideAcknowledgedTag="TAG_UI_APRIL_MEMORY_GUIDE_ACKNOWLEDGED";
        public const string MemoryGuideOpenedTag="TAG_UI_APRIL_MEMORY_GUIDE_MENU_OPENED";
        public const string MemoryGuideSelectedTag="TAG_UI_APRIL_MEMORY_GUIDE_CARD_SELECTED";
        public const string MemoryGuideCompleteTag="TAG_UI_APRIL_MEMORY_GUIDE_COMPLETED";
        private double memoryGuidePopupStarted=-1;
        private bool preparingMemoryGuideHome;
        public bool IsMemoryGuidePending=>ChiefGuideHasTag(MemoryGuideStartedTag)&&!ChiefGuideHasTag(MemoryGuideCompleteTag);
        public bool IsMemoryGuidePopupOpen=>IsMemoryGuidePending&&!ChiefGuideHasTag(MemoryGuideAcknowledgedTag);
        public bool IsMemoryGuideAwaitingSave=>IsMemoryGuidePending&&ChiefGuideHasTag(MemoryGuideSelectedTag);
        public Rect MemoryGuideSaveScreenRect {get;private set;}
        public bool MemoryGuideCanSelect(string id)=>!IsMemoryGuidePending || (!IsMemoryGuidePopupOpen&&!IsMemoryGuideAwaitingSave&&currentScreen==PlanScreen.MemoryCards&&lifeRunState.MemoryCards.Find(id)!=null);
        private void TryStartMemoryGuideOnHome(){
            if(preparingMemoryGuideHome || currentScreen!=PlanScreen.Home || !useHomeHub || IsSaveBlocked || IsCoreInputLocked() || plan==null)return;
            if(!IsMemoryGuidePending && !ChiefGuideHasTag(MemoryGuideCompleteTag) &&
                ChiefGuideHasTag(ChiefScheduleGuideStartedTag) && (!DemoExperiencePolicy.Enabled || (HalfMonthOffset>=2 && ChiefGuideHasTag(LearnGuideCompletedTag))) && !IsChiefScheduleGuideBlocking && lifeRunState.MemoryCards.Entries.Count>0){
                lifeRunState.MemoryState.SetGlobalTag(new StableId(MemoryGuideStartedTag),true,out _);
                memoryGuidePopupStarted=-1;
                SaveLifeProgress("MEMORY_GUIDE_STARTED");
            }
        }
        private void RestoreMemoryGuidePresentation(){
            if(!useHomeHub || IsSaveBlocked || IsCoreInputLocked() || plan==null)return;
            if(!IsMemoryGuidePending)return;
            memoryGuidePopupStarted=-1;activityPopupOpen=false;
            // Resume card selection/save after acknowledgement; never replay completed guides.
            if(ChiefGuideHasTag(MemoryGuideOpenedTag)){OpenMemoryCardsView();ShowScreen(PlanScreen.MemoryCards);}
            else ShowScreen(PlanScreen.Home);
        }
        public bool AcknowledgeMemoryGuide(){
            if(!IsMemoryGuidePopupOpen || IsCoreInputLocked() || IsScreenTransitioning)return false;
            lifeRunState.MemoryState.SetGlobalTag(new StableId(MemoryGuideAcknowledgedTag),true,out _);
            if(SaveLifeProgress("MEMORY_GUIDE_ACKNOWLEDGED")){memoryGuidePopupStarted=-1;return true;}
            lifeRunState.MemoryState.SetGlobalTag(new StableId(MemoryGuideAcknowledgedTag),false,out _);return false;
        }
        private void TickMemoryGuidePopup(){
            if(IsMemoryGuidePopupOpen && memoryGuidePopupStarted>=0 && !IsCoreInputLocked() && !IsScreenTransitioning &&
                Time.realtimeSinceStartupAsDouble-memoryGuidePopupStarted>=5)AcknowledgeMemoryGuide();
        }
        private void DrawMemoryGuidePopup(){
            if(!CanPresentGuide)return;
            bool priorEnabled=GUI.enabled;GUI.enabled=priorEnabled&&IsGuidePopupReady;
            Color previous=GUI.color;GUI.color=Color.clear;
            float scale=Mathf.Max(.01f,viewScale);
            if(Button(new Rect(-viewOrigin.x/scale,-viewOrigin.y/scale,Screen.width/scale,Screen.height/scale),"",GUIStyle.none,nameof(DrawMemoryGuidePopup)))QueueView(()=>AcknowledgeMemoryGuide(),false);
            GUI.color=Color.white;float width=Mathf.Min(620,viewWidth-48);
            Rect panel=new Rect((viewWidth-width)/2,(viewHeight-60)/2,width,60);
            // Keep text above the toast surface, rather than under the full-screen input shield.
            using(var surface=SceneUiRenderer.Current?.PanelScope(panel,card,"MemoryGuideToast")){
                if(SceneUiRenderer.Current==null)Box(panel,card,"MemoryGuideToast");
                Label(Inset(panel,12),"기억카드를 확인해보세요.",new GUIStyle(centeredBody){fontSize=20,wordWrap=false},"MemoryGuideToastText");
            }
            GUI.color=previous;GUI.enabled=priorEnabled;
        }
        private MemoryCaptureRequest completedPrologueMemory;
        public bool DidCapturePrologueMemory {get;private set;}
        public void ConfigureCompletedPrologueMemory(MemoryCaptureRequest request){if(gameObject.activeInHierarchy)throw new InvalidOperationException("Configure before activating life.");completedPrologueMemory=request;}
        private MemoryDeckView memoryDeckView;
        private HashSet<string> memoryNewAtOpen=new HashSet<string>(StringComparer.Ordinal);
        public int MemoryUnreadRevision {get;private set;}
        public bool IsMemoryCardNewInView(string id)=>memoryNewAtOpen.Contains(id);
        private void OpenMemoryCardsView(){
            if(IsMemoryGuidePending)lifeRunState.MemoryState.SetGlobalTag(new StableId(MemoryGuideOpenedTag),true,out _);
            memoryNewAtOpen=new HashSet<string>(lifeRunState.MemoryCards.Entries.Where(c=>lifeRunState.MemoryCards.IsUnread(c.CardId)).Select(c=>c.CardId),StringComparer.Ordinal);
            lifeRunState.MemoryCards.MarkAllSeen();MemoryUnreadRevision++;SaveLifeProgress("MEMORY_CARDS_VIEWED");
        }
        public bool ToggleMemoryCard(string id){
            if(currentScreen!=PlanScreen.MemoryCards || IsCoreInputLocked() || IsScreenTransitioning || IsSaveBlocked)return false;
            if(!MemoryGuideCanSelect(id))return false;
            bool guide=IsMemoryGuidePending;
            if((!guide || !lifeRunState.MemoryCards.IsEquipped(id)) && !lifeRunState.MemoryCards.TryToggle(id)){feedback="장착 슬롯이 모두 찼어요.";return false;}
            if(guide)lifeRunState.MemoryState.SetGlobalTag(new StableId(MemoryGuideSelectedTag),true,out _);
            bool saved=SaveLifeProgress("MEMORY_DECK_CHANGED");feedback=saved?string.Empty:persistenceError;return saved;
        }
        public bool SaveMemoryDeck(){
            if(currentScreen!=PlanScreen.MemoryCards || loadBlocked || suspendedForCore || (CoreHost!=null&&CoreHost.IsCoreActive) || (lifeRunState?.LifeCoreVisitActive??false) || IsScreenTransitioning || (IsMemoryGuidePending&&!IsMemoryGuideAwaitingSave))return false;
            bool guide=IsMemoryGuidePending;
            if(guide)lifeRunState.MemoryState.SetGlobalTag(new StableId(MemoryGuideCompleteTag),true,out _);
            bool saved=SaveLifeProgress("MEMORY_DECK_SAVED");
            if(!saved && guide)lifeRunState.MemoryState.SetGlobalTag(new StableId(MemoryGuideCompleteTag),false,out _);
            if(saved){memoryNewAtOpen.Clear();MemoryUnreadRevision++;feedback=string.Empty;if(guide && DemoExperiencePolicy.Enabled && HalfMonthOffset>=2)ShowDemoFutureNotice();else memoryDeckView?.ShowSavedNotice();}return saved;
        }
        private void DrawMemoryMenuBadge(Rect rect){
            EnsureActivityNoticeTextures();Rect badge=new Rect(rect.xMax-26,rect.y+8,18,18);
            SceneUiDrawing.DrawTexture(badge,activityNoticeCircle,ScaleMode.StretchToFill,"MemoryMenuUnreadCircle");
            SceneUiDrawing.DrawTexture(badge,activityNoticeExclamation,ScaleMode.StretchToFill,"MemoryMenuUnreadExclamation");
        }
        private void DrawMemoryCardsScreen(){
            Rect area=PageBody("기억카드");Rect footer=GameFooterLayout.LogicalRect(viewWidth,viewHeight,0,2);
            float width=Mathf.Min(1180,area.width-48);Rect frame=new Rect(area.center.x-width/2,area.y+8,width,footer.y-area.y-34);
            Rect save=GameFooterLayout.LogicalRect(viewWidth,viewHeight,1,2);
            MemoryGuideSaveScreenRect=ScreenRect(save);
            if(IsMemoryGuideAwaitingSave)RegisterChiefGuideTarget(save);
            if(Event.current.type==EventType.Repaint){if(memoryDeckView==null)memoryDeckView=GetComponent<MemoryDeckView>()??gameObject.AddComponent<MemoryDeckView>();memoryDeckView.Present(this,ScreenRect(frame),body.font,viewScale);}
            if(BottomButton(footer,"뒤로가기",quietButton))QueueView(()=>ReturnHome());
            if(BottomButton(save,"저장",primaryButton))SaveMemoryDeck();
        }
    }
}
