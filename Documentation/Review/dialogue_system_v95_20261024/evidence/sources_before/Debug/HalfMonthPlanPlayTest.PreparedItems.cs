using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.UI;
namespace UDT3.DebugTools
{
    public sealed partial class HalfMonthPlanPlayTest
    {
        private string manualPreparedQuestId;
        private void DrawPreparedQuestStations()
        {
            if(manualExplorationView==null||!CanMoveManualExploration)return;
            var map=lifeRunState.ExplorationProgress.MapState;
            foreach(var station in PreparedQuestCollection.All){
                if(station.Field!=map.Field||!lifeRunState.TrustQuests.IsAvailable(station.QuestId)||lifeRunState.TrustQuests.FindArrival(station.QuestId)?.Read!=true)continue;
                var q=TrustQuestDefinitions.Find(station.QuestId);int n=PreparedQuestCollection.Collected(lifeRunState,station.QuestId);if(n>=q.Quantity)continue;
                var tile=PreparedQuestCollection.Tile(station,map.LayoutVersion);var point=manualExplorationView.ViewportPoint(new Vector3(tile.x+.5f,tile.y+.5f,0));
                if(point.z<=0||point.x<0||point.x>1||point.y<0||point.y>1)continue;
                Rect marker=new Rect(point.x*viewWidth-100,(1-point.y)*viewHeight-40,200,38);
                bool before=GUI.enabled;GUI.enabled=before&&PreparedQuestCollection.CanCollect(lifeRunState,station.QuestId,out _);
                if(Button(marker,station.Label+" "+n+"/"+q.Quantity,new GUIStyle(primaryButton){fontSize=16})){string id=station.QuestId;Queue(()=>OpenPreparedQuestCollection(id));}
                GUI.enabled=before;
            }
        }
        public bool OpenPreparedQuestCollection(string id)
        {
            if(!CanMoveManualExploration||!PreparedQuestCollection.CanCollect(lifeRunState,id,out _))return false;
            manualPreparedQuestId=id;manualHudPopup=3;manualExplorationView?.Present(lifeRunState.ExplorationProgress.MapState,false);return true;
        }
        public bool ConfirmPreparedQuestCollection(bool accept)
        {
            if(manualHudPopup!=3||IsSaveBlocked||IsCoreInputLocked()||IsScreenTransitioning)return false;
            string id=manualPreparedQuestId;manualHudPopup=0;manualPreparedQuestId=null;
            if(!accept)return true;
            if(!PreparedQuestCollection.TryCollect(lifeRunState,id,out string text,out string reason)){feedback=reason;return false;}
            if(!SaveLifeProgress("PREPARED_ITEM_COLLECTED"))return false;
            manualPickupText=text;manualPickupPending=true;manualPickupOpenedFrame=Time.frameCount;return true;
        }
        private void DrawPreparedQuestConfirmation()
        {
            var q=TrustQuestDefinitions.Find(manualPreparedQuestId);if(q==null)return;
            Rect panel=new Rect((viewWidth-620)/2,viewHeight/2-105,620,210);Box(panel,card);
            char last=q.Unit[q.Unit.Length-1];bool closed=last>='\uAC00'&&last<='\uD7A3'&&(last-'\uAC00')%28!=0;
            Label(new Rect(panel.x+20,panel.y+20,panel.width-40,80),q.ResourceName+" 1"+q.Unit+(closed?"을":"를")+" 인수하시겠습니까?",centeredBody);
            Label(new Rect(panel.x+20,panel.y+105,panel.width-40,28),"인수 "+PreparedQuestCollection.Collected(lifeRunState,q.QuestId)+" / "+q.Quantity+q.Unit,centeredSmall);
            if(Button(new Rect(panel.center.x-166,panel.y+150,156,38),"예",primaryButton))Queue(()=>ConfirmPreparedQuestCollection(true));
            if(Button(new Rect(panel.center.x+10,panel.y+150,156,38),"아니오",button))Queue(()=>ConfirmPreparedQuestCollection(false));
        }
    }
}
