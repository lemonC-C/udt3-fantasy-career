using System;
using UnityEngine;
using UDT3.UI;
using UDT3.Runtime;
using UDT3.ExplorationPreview;
namespace UDT3.DebugTools
{
    public sealed partial class HalfMonthPlanPlayTest
    {
        private int manualHudPopup,manualItemPage;
        private bool zeroMarginGuideShown;
        private bool manualPickupPending;
        private int manualPickupOpenedFrame;
        public bool IsManualPickupPopupOpen=>manualPickupPending;
        private string manualPickupText;
        private Texture2D[] explorationHudIcons;
        public bool IsExplorationRestPromptOpen=>manualHudPopup==1;
        public bool IsExplorationItemsPopupOpen=>manualHudPopup==2;
        public Rect[] ExplorationHudButtonRects {get;}=new Rect[3];
        public bool OpenExplorationHudMenu(int index)
        {
            if(!CanMoveManualExploration)return false;
            manualItemPage=0;
            if(index==1)manualWorldMapOpen=true;
            else if(index==0||index==2)manualHudPopup=index==0?1:2;
            else return false;
            manualExplorationView?.Present(lifeRunState.ExplorationProgress.MapState,false);
            return true;
        }
        public bool ConfirmExplorationRest(bool rest)
        {
            if(manualHudPopup!=1 || IsSaveBlocked || IsCoreInputLocked() || currentScreen!=PlanScreen.Exploration)return false;
            manualHudPopup=0;
            if(!rest)return true;
            if(localPresentationBusy)return false;
            StartCoroutine(RestExplorationFade());
            return true;
        }
        private System.Collections.IEnumerator RestExplorationFade()
        {
            localPresentationBusy=true;
            manualExplorationView?.Present(lifeRunState.ExplorationProgress.MapState,false);
            try
            {
                yield return FadeToBlack(2f);
                if(ExplorationSlotSession.Camp(lifeRunState,out string reason)) SaveLifeProgress("EXPLORATION_MANUAL_CAMP");
                else feedback=reason;
                double start=Time.realtimeSinceStartupAsDouble;
                while(Time.realtimeSinceStartupAsDouble-start<1f)
                {localBlackAlpha=1f-(float)(Time.realtimeSinceStartupAsDouble-start);yield return null;}
            }
            finally {localBlackAlpha=0;localPresentationBusy=false;}
        }
        private void DrawManualExplorationHud()
        {
            var s=lifeRunState.ExplorationProgress;
            if(s.CurrentMargin>0)zeroMarginGuideShown=false;
            if(s.Phase==UDT3.State.ExplorationPhase.Moving && s.CurrentMargin==0 && !zeroMarginGuideShown && !manualPickupPending && manualHudPopup==0){manualPickupText="여유가 0이 되었습니다. 휴식버튼을 눌러 휴식을 취해주세요.";manualPickupPending=true;manualPickupOpenedFrame=Time.frameCount;zeroMarginGuideShown=true;}
            int day=(int)Math.Floor(s.ElapsedHours/24)+1;
            string time=day+"일차 · "+((int)Math.Floor(s.ElapsedHours%24)).ToString()+"시간";
            Rect timer=new Rect(24,78,252,32);Box(timer,resourcePanel);
            Label(Inset(timer,6),time,centeredBody,"ExplorationDayTime");
            Rect margin=new Rect(24,116,252,44);Box(margin,resourcePanel);
            Label(new Rect(margin.x+10,margin.y+4,margin.width-20,19),"여유  "+s.CurrentMargin.ToString("0.0")+" / "+s.MaximumMargin,small);
            Rect track=new Rect(margin.x+10,margin.y+28,margin.width-20,8);Box(track,gaugeTrack);
            float fill=s.MaximumMargin<=0?0:Mathf.Clamp01((float)(s.CurrentMargin/s.MaximumMargin));
            if(fill>0)Box(new Rect(track.x,track.y,track.width*fill,track.height),gaugeFill);
        }
        private void DrawManualHudButtons()
        {
            if(explorationHudIcons==null)explorationHudIcons=new Texture2D[3];
            const float side=ExplorationDirectionalPad.LogicalButtonSize,gap=12;float start=viewWidth-24-side*3-gap*2;
            string[] names={"휴식","지도","아이템"};
            for(int i=0;i<3;i++)
            {
                Rect rect=new Rect(start+i*(side+gap),viewHeight-26-side,side,side);
                ExplorationHudButtonRects[i]=ScreenRect(rect);
                EnsureVisitConfirmationStyle();
                if(Button(rect,"",visitConfirmationButton)){int chosen=i;Queue(()=>OpenExplorationHudMenu(chosen));}
                if(explorationHudIcons[i]==null)explorationHudIcons[i]=CreateExplorationHudIcon(i);
                SceneUiDrawing.DrawTexture(new Rect(rect.center.x-19,rect.y+10,38,38),explorationHudIcons[i]);
                Label(new Rect(rect.x,rect.y+52,rect.width,20),names[i],centeredSmall);
            }
        }
        private Texture2D CreateExplorationHudIcon(int index)
        {
            if(index==2)return CreateHomeMenuIcon(2);
            const int size=96;var pixels=new Color[size*size];
            for(int y=0;y<size;y++)for(int x=0;x<size;x++)
            {
                bool ink=index==0 ? IconRect(x,y,17,22,21,72)||IconRect(x,y,21,30,78,35)||IconRect(x,y,74,22,78,52)||IconFrame(x,y,21,35,78,52)||IconFrame(x,y,24,38,39,49,2)
                    : IconFrame(x,y,15,20,81,76)||IconRect(x,y,35,20,38,76)||IconRect(x,y,59,20,62,76)||IconCircle(x,y,48,51,6);
                pixels[y*size+x]=ink?new Color(.24f,.43f,.39f):Color.clear;
            }
            var texture=new Texture2D(size,size,TextureFormat.RGBA32,false){name="Exploration "+index,filterMode=FilterMode.Bilinear};
            texture.SetPixels(pixels);texture.Apply();presentationTextures.Add(texture);return texture;
        }
        public bool DismissManualPickupPopup()
        {
            if(!manualPickupPending || Time.frameCount<=manualPickupOpenedFrame)return false;
            manualPickupPending=false;
            // Consume the dismissing input; do not turn a popup touch into an unplanned movement.
            manualExplorationView?.Present(lifeRunState.ExplorationProgress.MapState,false);
            return true;
        }
        private void DrawManualPickupPopup()
        {
            bool enabled=GUI.enabled;Color color=GUI.color;
            GUI.color=Color.clear;float scale=Mathf.Max(.01f,viewScale);
            if(Button(new Rect(-viewOrigin.x/scale,-viewOrigin.y/scale,Screen.width/scale,Screen.height/scale),"",GUIStyle.none,"ExplorationPickupDismiss"))
                Queue(()=>DismissManualPickupPopup());
            GUI.color=Color.white;float width=Mathf.Min(620,viewWidth-48);
            Rect panel=new Rect((viewWidth-width)/2,(viewHeight-60)/2,width,60);
            using(var surface=SceneUiRenderer.Current?.PanelScope(panel,card,"ExplorationPickupToast"))
            {
                if(SceneUiRenderer.Current==null)Box(panel,card,"ExplorationPickupToast");
                Label(Inset(panel,12),manualPickupText,new GUIStyle(centeredBody){fontSize=20,wordWrap=false},"ExplorationPickupToastText");
            }
            GUI.color=color;GUI.enabled=enabled;
        }
        private void DrawManualHudPopup()
        {
            BlackOverlay(.6f);
            if(manualHudPopup==3){DrawPreparedQuestConfirmation();return;}
            if(manualHudPopup==1)
            {
                Rect panel=new Rect((viewWidth-520)/2,viewHeight/2-100,520,174);Box(panel,card);
                Label(new Rect(panel.x+16,panel.y+20,panel.width-32,40),"휴식하겠습니까?",centeredTitle);
                Label(new Rect(panel.x+16,panel.y+62,panel.width-32,25),"6시간 쉬며 여유를 회복합니다.",centeredSmall);
                if(Button(new Rect(panel.center.x-166,panel.y+112,156,38),"예",primaryButton))Queue(()=>ConfirmExplorationRest(true));
                if(Button(new Rect(panel.center.x+10,panel.y+112,156,38),"아니오",button))Queue(()=>ConfirmExplorationRest(false));
                return;
            }
            Rect itemsPanel=new Rect((viewWidth-720)/2,90,720,viewHeight-170);Box(itemsPanel,card);
            Label(new Rect(itemsPanel.x+20,itemsPanel.y+12,itemsPanel.width-40,28),"아이템",centeredTitle);
            var rows=HomeItemRows();const int countPerPage=8;int pages=Mathf.Max(1,(rows.Count+countPerPage-1)/countPerPage);
            manualItemPage=Mathf.Clamp(manualItemPage,0,pages-1);
            if(rows.Count==0)Label(new Rect(itemsPanel.x+20,itemsPanel.center.y-18,itemsPanel.width-40,36),"아직 가지고 있는 아이템이 없습니다.",centeredBody);
            for(int i=0;i<Mathf.Min(countPerPage,rows.Count-manualItemPage*countPerPage);i++)
            {
                Rect row=new Rect(itemsPanel.x+20+(i%2)*340,itemsPanel.y+56+(i/2)*58,330,48);Box(row,resourcePanel);
                Label(Inset(row,12),rows[manualItemPage*countPerPage+i],body);
            }
            if(pages>1)
            {
                bool enabled=GUI.enabled;GUI.enabled=enabled&&manualItemPage>0;
                if(Button(new Rect(itemsPanel.x+20,itemsPanel.yMax-88,100,30),"이전",button))Queue(()=>manualItemPage--);
                GUI.enabled=enabled&&manualItemPage<pages-1;
                if(Button(new Rect(itemsPanel.xMax-120,itemsPanel.yMax-88,100,30),"다음",button))Queue(()=>manualItemPage++);GUI.enabled=enabled;
                Label(new Rect(itemsPanel.center.x-70,itemsPanel.yMax-88,140,30),(manualItemPage+1)+" / "+pages,centeredSmall);
            }
            if(Button(new Rect(itemsPanel.center.x-80,itemsPanel.yMax-46,160,32),"닫기",button))Queue(()=>manualHudPopup=0);
        }
    }
}
