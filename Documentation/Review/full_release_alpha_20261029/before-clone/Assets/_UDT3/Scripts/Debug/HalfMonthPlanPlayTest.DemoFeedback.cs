using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.UI;
namespace UDT3.DebugTools {
 public sealed partial class HalfMonthPlanPlayTest {
  private string demoVisitConfirmation="",demoToast="";
  private double demoVisitOpenedAt,demoToastStarted=-1;
  private bool demoFatigueGuide;
  private GUIStyle visitConfirmationSurface,visitConfirmationButton;
  private void EnsureVisitConfirmationStyle(){
   if(visitConfirmationSurface!=null)return;
   visitConfirmationSurface=new GUIStyle{border=new RectOffset(12,12,12,12)};
   visitConfirmationSurface.normal.background=MakePresentationTexture(new Color(1,1,1,.9f),true,12,64,64);
   visitConfirmationButton=new GUIStyle(quietButton){fontSize=16,border=new RectOffset(12,12,12,12)};
   visitConfirmationButton.normal.background=MakePresentationTexture(new Color(1,1,1,.9f),true,12,64,64);
   visitConfirmationButton.hover.background=MakePresentationTexture(new Color(.92f,.92f,.92f,.9f),true,12,64,64);
   visitConfirmationButton.active.background=MakePresentationTexture(new Color(.78f,.78f,.78f,.9f),true,12,64,64);
   GameGuiTheme.SetTextColors(visitConfirmationButton,new Color(.32f,.35f,.33f));
  }
  private Rect demoEnergyHeader,demoFatigueHeader;
  private const string DemoFatigueAck="TAG_UI_DEMO_FATIGUE_GUIDE_V1_ACK";
  private const string DemoFutureSeen="TAG_UI_DEMO_JUNE_HINT_V1_SEEN";
  public bool IsDemoModalOpen=>!string.IsNullOrEmpty(demoVisitConfirmation) || DemoExperiencePolicy.Enabled && (demoFatigueGuide || !string.IsNullOrEmpty(demoToast));
  public bool IsDemoDimActive=>!string.IsNullOrEmpty(demoVisitConfirmation) || DemoExperiencePolicy.Enabled && demoFatigueGuide;
  private bool DemoGuideBackLocked=>DemoExperiencePolicy.Enabled && (IsChiefGuidedSelectionPending || (HalfMonthOffset<2 && ChiefGuideHasTag(ChiefScheduleGuideStartedTag) && currentScreen==PlanScreen.Calendar));
  private bool DemoFeedbackAllowsButton(Rect rect,string caller,string text){
   if(!DemoExperiencePolicy.Enabled)return true;
   if(IsDemoModalOpen)return caller==nameof(DrawDemoFeedbackOverlays);
   if(text=="뒤로가기" && DemoGuideBackLocked)return false;
   return true;
  }
  private void ShowExplorationComingSoon(){demoToast="탐방은 아직 준비중인 컨텐츠입니다.";demoToastStarted=-1;}
  private void TryStartDemoFatigueGuide(){
   if(!DemoExperiencePolicy.Enabled || ChiefGuideHasTag(DemoFatigueAck) || IsChiefGuideInputLocked || currentScreen!=PlanScreen.Calendar || configuredResources==null || player==null)return;
   if(configuredResources.GetEnergyBudget(player.Fatigue)<configuredResources.BaseEnergyBudget)demoFatigueGuide=true;
  }
  private void ShowDemoFutureNotice(){
   if(currentScreen!=PlanScreen.Home || !ChiefGuideHasTag(MemoryGuideCompleteTag) || HalfMonthOffset<2 || ChiefGuideHasTag(DemoFutureSeen))return;
   demoToast="6월에 있을 사건에 대비하세요.";demoToastStarted=-1;
   lifeRunState.MemoryState.SetGlobalTag(new StableId(DemoFutureSeen),true,out _);SaveLifeProgress("DEMO_JUNE_HINT");
  }
  private void DrawDemoVisitNeon(Sprite sprite,Rect r){
   if(!DemoExperiencePolicy.Enabled)return;
   var source=sprite.rect;float px=ChiefMapOutlinePadding*r.width/source.width,py=ChiefMapOutlinePadding*r.height/source.height;
   var old=GUI.color;GUI.color=new Color(1,1,1,.8f+.2f*Mathf.Sin(Time.unscaledTime*3.2f));
   SceneUiDrawing.DrawTexture(new Rect(r.x-px,r.y-py,r.width+px*2,r.height+py*2),ChiefMapOutline(sprite),ScaleMode.StretchToFill,"VisitSelectedNeon");GUI.color=old;
  }
  private void DrawDemoDimExcept(params Rect[] holes){
   var shadows=new List<Rect>{new Rect(0,0,viewWidth,viewHeight)};
   foreach(var h in holes){var next=new List<Rect>();foreach(var s in shadows){float l=Mathf.Max(s.xMin,h.xMin),r=Mathf.Min(s.xMax,h.xMax),t=Mathf.Max(s.yMin,h.yMin),b=Mathf.Min(s.yMax,h.yMax);if(l>=r||t>=b){next.Add(s);continue;}if(t>s.yMin)next.Add(new Rect(s.x,s.y,s.width,t-s.y));if(b<s.yMax)next.Add(new Rect(s.x,b,s.width,s.yMax-b));if(l>s.xMin)next.Add(new Rect(s.x,t,l-s.xMin,b-t));if(r<s.xMax)next.Add(new Rect(r,t,s.xMax-r,b-t));}shadows=next;}
   Color old=GUI.color;GUI.color=new Color(0,0,0,.7f);foreach(var r in shadows)SceneUiDrawing.DrawTexture(r,Texture2D.whiteTexture,ScaleMode.StretchToFill,"DemoFeedbackDim");GUI.color=old;
  }
  private void DrawDemoFeedbackOverlays(){
   if((!DemoExperiencePolicy.Enabled && string.IsNullOrEmpty(demoVisitConfirmation)) || IsScreenTransitioning || ShouldPresentTrustNotice)return;
   if(currentScreen==PlanScreen.Home)ShowDemoFutureNotice();
   if(!IsDemoModalOpen)return;
   bool enabled=GUI.enabled;GUI.enabled=true;
   if(!string.IsNullOrEmpty(demoVisitConfirmation)){
    DrawDemoDimExcept();
    EnsureVisitConfirmationStyle();
    var question=new Rect((viewWidth-408)/2,(viewHeight-175)/2,408,175);
    using(var surface=SceneUiRenderer.Current?.PanelScope(question,visitConfirmationSurface,"VisitConfirmationPanel")){
     if(SceneUiRenderer.Current==null)Box(question,visitConfirmationSurface,"VisitConfirmationPanel");
     Label(new Rect(question.x+24,question.y+26,question.width-48,52),"선택하겠습니까?",new GUIStyle(centeredBody){fontSize=16},"VisitConfirmationText");
    }
    bool ready=Time.realtimeSinceStartupAsDouble-demoVisitOpenedAt>=ChoicePopupPresentation.RevealDuration;
    GUI.enabled=ready;
    if(Button(new Rect(question.x+31,question.yMax-68,164,38),"예",visitConfirmationButton,nameof(DrawDemoFeedbackOverlays))){string id=demoVisitConfirmation;Queue(()=>ConfirmDemoVisit(id));}
    if(Button(new Rect(question.xMax-195,question.yMax-68,164,38),"아니오",visitConfirmationButton,nameof(DrawDemoFeedbackOverlays)))Queue(()=>{demoVisitConfirmation="";visitMapArmedId="";});
   } else {
    if(demoFatigueGuide){DrawDemoDimExcept(demoEnergyHeader,demoFatigueHeader);EnsureChiefGuideOutline();Box(demoEnergyHeader,chiefGuideOutlineStyle,"FatigueGuideEnergy");Box(demoFatigueHeader,chiefGuideOutlineStyle,"FatigueGuideFatigue");}
    if(demoToastStarted<0 && Event.current.type==EventType.Repaint)demoToastStarted=Time.realtimeSinceStartupAsDouble;
    bool clicked=Button(new Rect(0,0,viewWidth,viewHeight),"",GUIStyle.none,nameof(DrawDemoFeedbackOverlays));
    float width=Mathf.Min(780,viewWidth-48),height=demoFatigueGuide?112:60;
    var panel=new Rect((viewWidth-width)/2,(viewHeight-height)/2,width,height);
    using(var surface=SceneUiRenderer.Current?.PanelScope(panel,DialogueVisuals.Surface,"DemoFeedbackToast")){
     if(SceneUiRenderer.Current==null)Box(panel,card);
     Label(Inset(panel,16),demoFatigueGuide?"피로도가 올라 기력이 줄어들었습니다.\n스케줄에 혼자 쉬기를 등록해서 피로를 줄여주세요.":demoToast,new GUIStyle(DialogueVisuals.TextStyle(centeredBody)){fontSize=20,wordWrap=true},"DemoFeedbackToastText");
    }
    bool timeout=!demoFatigueGuide && demoToastStarted>=0 && Time.realtimeSinceStartupAsDouble-demoToastStarted>=5;
    if(clicked||timeout)Queue(()=>{if(demoFatigueGuide){lifeRunState.MemoryState.SetGlobalTag(new StableId(DemoFatigueAck),true,out _);SaveLifeProgress("DEMO_FATIGUE_GUIDE_ACK");}demoFatigueGuide=false;demoToast="";demoToastStarted=-1;});
   }
   GUI.enabled=enabled;
  }
  private void ConfirmDemoVisit(string id){
   if(demoVisitConfirmation!=id || !CanChooseVisitMapLocation(id) || IsSaveBlocked)return;
   if(IsChiefOnboardingPending){
    // Preserve the selected square until the outgoing map has actually changed scenes.
    demoVisitConfirmation="";
    QueueView(()=>{if(CanChooseVisitMapLocation(id)&&StartChiefOnboarding())VisitMapSelectionCount++;});return;
   }
   var a=catalog.FindCard(id);
   if(!IsActivityEnergyAffordable(a,out _)||!IsActivityGoldAffordable(a,out _)){demoVisitConfirmation="";ChooseActivity(id);return;}
   demoVisitConfirmation="";QueueView(()=>{if(CanChooseVisitMapLocation(id)&&PickActivityAndReturn(id)){VisitMapSelectionCount++;ResetVisitMapFocus();}});
  }
  private string DemoCardSubtitle(PlanActivityCard activity){
   if(!DemoExperiencePolicy.Enabled)return "";
   string owner=activity.OwnerNpcId.Value;
   var media=GetComponentInParent<FlowSceneController>()?.npcMedia?.Find(owner);
   if(activity.ModeId.Value=="LEARN")return media?.characterName??"";
   if(activity.ModeId.Value!="WORK")return "";
   switch(owner){case "NPC_CHIEF":return "마을 광장";case "NPC_COACHMAN":return "마구간";case "NPC_HERBALIST":return "약방";case "NPC_BLACKSMITH":return "대장간";case "NPC_TAILOR":return "가죽 공방";case "NPC_STOREKEEPER":return "공동창고";case "NPC_MERCHANT":return "시장";case "NPC_INNKEEPER":return "여관";case "NPC_SCRIBE":return "도서관";case "NPC_GUARD":return "경비초소";case "NPC_INSTRUCTOR":return "훈련장";case "NPC_HUNTER":return "오두막";case "NPC_MUSICIAN":return "광장 무대";default:return media?.displayName??"";}
  }
 }
}
