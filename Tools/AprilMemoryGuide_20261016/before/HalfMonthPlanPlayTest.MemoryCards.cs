using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UDT3.Runtime;
using UDT3.UI;
namespace UDT3.DebugTools {
    public sealed partial class HalfMonthPlanPlayTest {
        private MemoryCaptureRequest completedPrologueMemory;
        public bool DidCapturePrologueMemory {get;private set;}
        public void ConfigureCompletedPrologueMemory(MemoryCaptureRequest request){if(gameObject.activeInHierarchy)throw new InvalidOperationException("Configure before activating life.");completedPrologueMemory=request;}
        private MemoryDeckView memoryDeckView;
        private HashSet<string> memoryNewAtOpen=new HashSet<string>(StringComparer.Ordinal);
        public int MemoryUnreadRevision {get;private set;}
        public bool IsMemoryCardNewInView(string id)=>memoryNewAtOpen.Contains(id);
        private void OpenMemoryCardsView(){
            memoryNewAtOpen=new HashSet<string>(lifeRunState.MemoryCards.Entries.Where(c=>lifeRunState.MemoryCards.IsUnread(c.CardId)).Select(c=>c.CardId),StringComparer.Ordinal);
            lifeRunState.MemoryCards.MarkAllSeen();MemoryUnreadRevision++;SaveLifeProgress("MEMORY_CARDS_VIEWED");
        }
        public bool ToggleMemoryCard(string id){
            if(currentScreen!=PlanScreen.MemoryCards || IsCoreInputLocked() || IsScreenTransitioning || IsSaveBlocked)return false;
            if(!lifeRunState.MemoryCards.TryToggle(id)){feedback="장착 슬롯이 모두 찼어요.";return false;}
            bool saved=SaveLifeProgress("MEMORY_DECK_CHANGED");feedback=saved?string.Empty:persistenceError;return saved;
        }
        public bool SaveMemoryDeck(){if(currentScreen!=PlanScreen.MemoryCards || loadBlocked || suspendedForCore || (CoreHost!=null&&CoreHost.IsCoreActive) || (lifeRunState?.LifeCoreVisitActive??false))return false;bool saved=SaveLifeProgress("MEMORY_DECK_SAVED");if(saved){memoryNewAtOpen.Clear();MemoryUnreadRevision++;feedback=string.Empty;memoryDeckView?.ShowSavedNotice();}return saved;}
        private void DrawMemoryMenuBadge(Rect rect){
            EnsureActivityNoticeTextures();Rect badge=new Rect(rect.xMax-26,rect.y+8,18,18);
            SceneUiDrawing.DrawTexture(badge,activityNoticeCircle,ScaleMode.StretchToFill,"MemoryMenuUnreadCircle");
            SceneUiDrawing.DrawTexture(badge,activityNoticeExclamation,ScaleMode.StretchToFill,"MemoryMenuUnreadExclamation");
        }
        private void DrawMemoryCardsScreen(){
            Rect area=PageBody("기억카드");Rect footer=GameFooterLayout.LogicalRect(viewWidth,viewHeight,0,2);
            float width=Mathf.Min(1180,area.width-48);Rect frame=new Rect(area.center.x-width/2,area.y+8,width,footer.y-area.y-34);
            if(Event.current.type==EventType.Repaint){if(memoryDeckView==null)memoryDeckView=GetComponent<MemoryDeckView>()??gameObject.AddComponent<MemoryDeckView>();memoryDeckView.Present(this,ScreenRect(frame),body.font,viewScale);}
            if(BottomButton(footer,"뒤로가기",quietButton))QueueView(()=>ReturnHome());
            if(BottomButton(GameFooterLayout.LogicalRect(viewWidth,viewHeight,1,2),"저장",primaryButton))SaveMemoryDeck();
        }
    }
}
