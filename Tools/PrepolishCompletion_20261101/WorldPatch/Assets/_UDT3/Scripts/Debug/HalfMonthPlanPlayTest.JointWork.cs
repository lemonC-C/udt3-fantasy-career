using UnityEngine;
using UDT3.Runtime;
using UDT3.UI;
namespace UDT3.DebugTools
{
    public sealed partial class HalfMonthPlanPlayTest
    {
        private bool requestWorkHub;
        public bool IsRequestWorkHubOpen=>activityPopupOpen&&selectedModeId==JointWorkPresentation.ModeId&&requestWorkHub;
        public bool OpenRequestWorkHub()
        {
            if(activityPopupOpen||currentScreen!=PlanScreen.ActivityKinds||!SelectMode(JointWorkPresentation.ModeId))return false;
            activityUnlockHint="";popupPage=0;activityPopupOpen=true;requestWorkHub=true;
            pendingUiAction=null;BeginViewReveal();return true;
        }
        public bool OpenJointWorkChoices()
        {
            if(!IsRequestWorkHubOpen||IsCoreInputLocked()||!AcknowledgeActivityMenu(JointWorkPresentation.ModeId))return false;
            requestWorkHub=false;popupPage=0;BeginViewReveal();return true;
        }
        public bool OpenRequestsFromWorkHub()
        {
            if(!IsRequestWorkHubOpen)return false;requestWorkHub=false;return OpenTrustQuestMenu();
        }
        private void DrawRequestWorkActivityScreen()
        {
            PageBody(requestWorkHub?"의뢰·공동작업":"공동작업");
            if(requestWorkHub)
            {
                float width=Mathf.Min(540,viewWidth-64),gap=18,w=(width-gap)*.5f;
                float h=Mathf.Min(260,viewHeight-180),top=(viewHeight-h)*.5f;
                for(int n=0;n<2;n++)
                {
                    var r=new Rect((viewWidth-width)*.5f+n*(w+gap),top,w,h);
                    if(Button(r,"",ModeStyle(JointWorkPresentation.ModeId)))
                    {if(n==0)QueueView(()=>OpenRequestsFromWorkHub());else QueueView(()=>OpenJointWorkChoices());}
                    DrawHomeMenuIcon(r,n==0?4:3,72,28);
                    Label(new Rect(r.x+12,r.y+120,r.width-24,32),n==0?"의뢰":"공동작업",GrowthActivityTextStyle(centeredBody,19));
                    Label(new Rect(r.x+16,r.y+165,r.width-32,52),n==0?"부탁을 확인하고\n준비한 물품을 인계합니다.":"신뢰를 쌓은 사람과\n함께 맡은 일을 해냅니다.",GrowthActivityTextStyle(centeredSmall,14));
                }
            }
            else
            {
                for(int n=0;n<JointWorkPresentation.ActivityIds.Length;n++)
                {
                    var activity=catalog.FindCard(JointWorkPresentation.ActivityIds[n]);if(activity==null)continue;
                    bool available=IsActivityAvailable(activity.ActivityId.Value);
                    bool affordable=IsActivityGoldAffordable(activity,out _),energy=IsActivityEnergyAffordable(activity,out _);
                    var r=GrowthActivityCardRect(viewWidth,viewHeight,3,n);r.x+=GetActivityRejectionOffset(activity.ActivityId.Value);
                    bool enabled=GUI.enabled;Color color=GUI.color,content=GUI.contentColor;
                    GUI.enabled=enabled&&available;if(!available)GUI.color=color*new Color(1,1,1,.44f);
                    if(Button(r,"",available?ModeStyle(JointWorkPresentation.ModeId):quietButton))
                    {string id=activity.ActivityId.Value;if(affordable&&energy)QueueView(()=>PickActivityAndReturn(id));else ChooseActivity(id);}
                    GUI.enabled=enabled;DrawGrowthCardContent(r,activity,available,affordable);DrawActivityNewDot(r,activity.ActivityId.Value);
                    GUI.color=color;GUI.contentColor=content;if(Event.current.type==EventType.Repaint)RenderedPopupActivityCount++;
                }
            }
            if(BottomButton(GameFooterLayout.LogicalRect(viewWidth,viewHeight,0,1),"뒤로가기",quietButton))QueueView(()=>{
                if(requestWorkHub){requestWorkHub=false;CloseActivityPopup();}
                else{requestWorkHub=true;BeginViewReveal();}
            });
        }
    }
}
