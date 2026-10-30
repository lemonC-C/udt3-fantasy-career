using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.UI;
namespace UDT3.DebugTools
{
    public sealed partial class HalfMonthPlanPlayTest
    {
        private int homePage;
        private GUIStyle[] homeStyles;
        private Texture2D homeTrustStar;
        private Texture2D homeUnknownPortrait,homeKnownPortrait;
        private bool IsHomePanel => currentScreen==PlanScreen.Home || currentScreen==PlanScreen.Stats || currentScreen==PlanScreen.Items || currentScreen==PlanScreen.Relations || currentScreen==PlanScreen.MemoryCards;
        private bool PresentChiefOnboarding => (IsChiefOnboardingPending || chiefExitPending) && currentScreen==PlanScreen.ActivityKinds;
        public bool OpenHomePanel(PlanScreen screen)
        {
            if(IsChiefScheduleGuideBlocking)return false;
            if(IsChiefOnboardingPending || IsCoreInputLocked() || activityPopupOpen || !IsHomePanel || (screen!=PlanScreen.Stats && screen!=PlanScreen.Items && screen!=PlanScreen.Relations && screen!=PlanScreen.MemoryCards))return false;
            homePage=0;ShowScreen(screen);return true;
        }
        public bool ReturnHome()
        {
            if(IsChiefScheduleGuideBlocking)return false;
            if(IsCoreInputLocked() || activityPopupOpen)return false;
            homePage=0;ShowScreen(PlanScreen.Home);return true;
        }
        private void EnsureHomeStyles()
        {
            if(homeStyles!=null)return;
            Color[] colors={new Color(.67f,.87f,.83f),new Color(.73f,.83f,.95f),new Color(.97f,.84f,.71f),new Color(.95f,.76f,.82f),new Color(.84f,.80f,.94f)};
            homeStyles=new GUIStyle[colors.Length];for(int i=0;i<colors.Length;i++){
                var style=new GUIStyle(button){border=new RectOffset(24,24,24,24)};
                Color color=colors[i];color.a=.9f;Color hover=Color.Lerp(color,Color.white,.18f);hover.a=color.a;
                SetButtonColors(style,MakePresentationTexture(color,true,24,64,64),MakePresentationTexture(hover,true,24,64,64),new Color(.16f,.25f,.24f));homeStyles[i]=style;
            }
        }
        private void DrawHomeScreen()
        {
            Rect area=PageBody("");EnsureHomeStyles();
            if(IsChiefOnboardingPending)
            {
                float visitWidth=Mathf.Min(160,area.width-64);Rect visit=new Rect(area.center.x-visitWidth/2,area.center.y-104,visitWidth,208);
                RegisterChiefGuideTarget(visit);
                if(Button(visit,"",homeStyles[3]))QueueView(()=>OpenChiefOnboardingVisitPicker());
                DrawHomeMenuIcon(visit,5);
                Label(new Rect(visit.x,visit.y+136,visit.width,30),"방문",centeredBody);
                DrawActivityMenuBadge(new Rect(visit.center.x-12,visit.yMax-32,24,24),"VISIT");
                return;
            }
            string[] names={"스케줄","능력치","아이템","관계도","기억카드"};
            PlanScreen[] screens={PlanScreen.Calendar,PlanScreen.Stats,PlanScreen.Items,PlanScreen.Relations,PlanScreen.MemoryCards};
            float width=Mathf.Min(640,area.width-64),gap=12,w=(width-gap*3)/4;
            float smallHeight=112,scheduleHeight=smallHeight*1.5f,rowGap=14;
            float x=area.center.x-width/2,y=area.center.y-(scheduleHeight+rowGap+smallHeight)/2;
            for(int i=0;i<names.Length;i++)
            {
                Rect rect=i==0 ? new Rect(x,y,width,scheduleHeight) :
                    new Rect(x+(i-1)*(w+gap),y+scheduleHeight+rowGap,w,smallHeight);
                if (i == 0 && IsChiefFirstGuidePending && !IsChiefFirstGuidePopupOpen) RegisterChiefGuideTarget(rect);
                if(Button(rect,"",homeStyles[i])) { var target=screens[i];QueueView(()=> { if(target==PlanScreen.Calendar)OpenSchedule();else OpenHomePanel(target); }); }
                if(i==0)
                {
                    DrawHomeMenuIcon(new Rect(rect.center.x-110,rect.center.y-28,68,56),i,56,0);
                    Label(new Rect(rect.center.x-34,rect.y,150,rect.height),names[i],
                        new GUIStyle(centeredBody){fontSize=26});
                }
                else
                {
                    DrawHomeMenuIcon(rect,i,48,12);
                    Label(new Rect(rect.x+8,rect.y+72,rect.width-16,28),names[i],centeredBody);
                }
            }
        }
        private string HomeStatLabel(string id)
        {
            switch(id)
            {
                case "STAT_LEADERSHIP":return "리더십";
                case "STAT_INTUITION":return "예측";
                default:return StatLabel(id);
            }
        }
        private void DrawHomeStats(Rect inner, float barWidth)
        {
            // Read the same residual-XP cost used by actual growth. Never award XP here.
            float rowHeight=Mathf.Min(38,(inner.height-30)/Mathf.Max(1,player.Stats.Count));
            float top=inner.center.y-rowHeight*player.Stats.Count/2;

            float left=inner.center.x-(barWidth+326)*.5f;
            int index=0;
            foreach(var stat in player.Stats)
            {
                float y=top+index++*rowHeight;
                Label(new Rect(left+12,y,118,rowHeight),HomeStatLabel(stat.StatId.Value),body);
                Label(new Rect(left+132,y,46,rowHeight),stat.Value.ToString(),centeredBody);
                Rect track=new Rect(left+194,y+(rowHeight-12)/2,barWidth,12);
                bool capped=stat.Value>=StatGrowthCalculator.MaximumValue;
                int cost=!capped && stat.Value>=StatGrowthCalculator.StartingValue ? StatGrowthCalculator.NextXp(stat.Value) : 0;
                float progress=capped ? 1 : cost>0 ? Mathf.Clamp01((float)stat.Xp/cost) : 0;
                Box(track,gaugeTrack);
                Box(new Rect(track.x,track.y,track.width*progress,track.height),gaugeFill);
                Label(new Rect(track.xMax+12,y,108,rowHeight),capped ? "MAX" : cost>0 ? stat.Xp+" / "+cost+" XP" : "경험치 "+stat.Xp,centeredSmall);
            }
        }
        private Texture2D HomeTrustStar()
        {
            if(homeTrustStar!=null)return homeTrustStar;
            const int size=48;var vertices=new Vector2[10];
            for(int i=0;i<10;i++) { float angle=(90+i*36)*Mathf.Deg2Rad;float radius=i%2==0 ? 22 : 10;vertices[i]=new Vector2(24+Mathf.Cos(angle)*radius,24+Mathf.Sin(angle)*radius); }
            homeTrustStar=new Texture2D(size,size,TextureFormat.RGBA32,false){name="Trust Evidence Star",filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};
            var pixels=new Color[size*size];
            for(int y=0;y<size;y++)for(int x=0;x<size;x++)
            {
                bool inside=false;float px=x+.5f,py=y+.5f;
                for(int i=0,j=9;i<10;j=i++) { var a=vertices[i];var b=vertices[j];if((a.y>py)!=(b.y>py) && px<(b.x-a.x)*(py-a.y)/(b.y-a.y)+a.x)inside=!inside; }
                pixels[y*size+x]=inside ? Color.white : Color.clear;
            }
            presentationTextures.Add(homeTrustStar);homeTrustStar.SetPixels(pixels);homeTrustStar.Apply();return homeTrustStar;
        }
        private Texture2D HomePortraitPlaceholder(bool known)
        {
            var existing=known ? homeKnownPortrait : homeUnknownPortrait;if(existing!=null)return existing;
            const int width=64,height=72;
            var texture=new Texture2D(width,height,TextureFormat.RGBA32,false){name=known ? "Portrait Awaiting Sprite" : "Unknown NPC Silhouette",filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};
            var pixels=new Color[width*height];
            for(int y=0;y<height;y++)for(int x=0;x<width;x++)
            {
                float dx=(x-31.5f)/(known ? 12 : 18),dy=(y-(known ? 46 : 36))/(known ? 15f : 26f);
                bool silhouette=dx*dx+dy*dy<=1;
                if(known) { float shoulderX=(x-31.5f)/25,shoulderY=(y-12)/20f;silhouette|=shoulderX*shoulderX+shoulderY*shoulderY<=1; }
                pixels[y*width+x]=silhouette ? known ? new Color(.47f,.66f,.60f) : new Color(.57f,.60f,.58f) : Color.clear;
            }
            texture.SetPixels(pixels);texture.Apply();presentationTextures.Add(texture);
            if(known)homeKnownPortrait=texture;else homeUnknownPortrait=texture;return texture;
        }
        private void DrawHomeRelations(Rect inner)
        {
            var entries=GetComponentInParent<FlowSceneController>()?.npcMedia?.entries;
            if(entries==null || entries.Count==0) { Label(new Rect(inner.x,inner.center.y-24,inner.width,48),"등록된 마을 사람이 없습니다.",centeredBody);return; }
            const int perPage=8;int pages=Mathf.Max(1,(entries.Count+perPage-1)/perPage);homePage=Mathf.Clamp(homePage,0,pages-1);
            float gap=14,w=(inner.width-gap)/2,h=(inner.height-36-gap*3)/4;
            string[] stages={"처음 만난 사이","낯익은 사이","믿고 맡기는 사이","가까운 사이"};
            int count=Mathf.Min(perPage,entries.Count-homePage*perPage);
            for(int i=0;i<count;i++)
            {
                var npc=entries[homePage*perPage+i];var relation=lifeRunState?.RelationStates?.Find(npc.npcId);
                int trust=relation?.TrustEvidenceIds?.Count ?? 0;int stage=Mathf.Clamp(relation?.Stage ?? 0,0,3);
                bool visited=(lifeRunState?.RoutineDialogue?.HasCompletedForNpc(npc.npcId) ?? false) || npc.npcId=="NPC_CHIEF" && !IsChiefOnboardingPending;
                bool met=visited || (relation?.Familiarity ?? 0)>0 || stage>0 || trust>0;
                Rect rect=new Rect(inner.x+i%2*(w+gap),inner.y+i/2*(h+gap),w,h);
                Color previous=GUI.color;Color faded=previous;if(!visited || trust==0)faded.a*=.48f;GUI.color=faded;
                Box(rect,card);
                float textX=rect.x+14;
                Rect portrait=new Rect(textX,rect.center.y-26,48,52);
                Box(new Rect(portrait.x-4,portrait.y-2,portrait.width+8,portrait.height+4),resourcePanel);
                var actor=FlowNpcActor.Find(npc.npcId);
                var face=actor!=null && actor.portrait!=null ? actor.portrait : npc.portraitSprite;
                if(visited && face!=null)SceneUiDrawing.DrawSprite(portrait,face);
                else SceneUiDrawing.DrawTexture(portrait,HomePortraitPlaceholder(visited),ScaleMode.ScaleToFit);
                Label(portrait,visited ? "" : "?",centeredBody);
                textX+=64;
                Label(new Rect(textX,rect.y+5,rect.xMax-textX-12,24),npc.displayName.Replace(" 방문",""),body);
                Label(new Rect(textX,rect.y+28,rect.xMax-textX-12,22),met ? stages[stage] : "아직 방문하지 않음",small);
                Label(new Rect(textX,rect.yMax-25,34,20),"신뢰",small);
                // Presentation only: one stored evidence per lit star. Five visible slots are not a trust cap.
                for(int star=0;star<5;star++)
                {
                    Color tint=star<trust ? new Color(.88f,.65f,.20f,faded.a) : new Color(.65f,.68f,.66f,faded.a*.55f);GUI.color=tint;
                    SceneUiDrawing.DrawTexture(new Rect(textX+38+star*21,rect.yMax-25,18,18),HomeTrustStar());
                }
                GUI.color=faded;
                Label(new Rect(textX+148,rect.yMax-25,64,20),trust>5 ? "+"+(trust-5) : "",small);
                GUI.color=previous;
            }
            if(pages>1)
            {
                bool previous=GUI.enabled;GUI.enabled=previous&&homePage>0;if(Button(new Rect(inner.x,inner.yMax-26,90,26),"이전",quietButton))QueueView(()=>homePage--);GUI.enabled=previous&&homePage+1<pages;if(Button(new Rect(inner.xMax-90,inner.yMax-26,90,26),"다음",quietButton))QueueView(()=>homePage++);GUI.enabled=previous;
                Label(new Rect(inner.center.x-60,inner.yMax-26,120,26),(homePage+1)+" / "+pages,centeredSmall);
            }
        }
        private void DrawHomeDetailScreen()
        {
            string heading=currentScreen==PlanScreen.Stats ? "능력치" : currentScreen==PlanScreen.Items ? "아이템" : currentScreen==PlanScreen.Relations ? "관계도" : "기억카드";
            Rect area=PageBody(heading);Rect content=new Rect(area.center.x-Mathf.Min(860,area.width-64)/2,area.y+20,Mathf.Min(860,area.width-64),area.height-104);
            float statsBarWidth=Mathf.Max(80,(content.width-48-326)*.5f);
            if(currentScreen==PlanScreen.Stats) { content.width=statsBarWidth+326+48;content.x=area.center.x-content.width*.5f; }
            Box(content,glassCard);Rect inner=Inset(content,24);
            var rows=new List<string>();
            if(currentScreen==PlanScreen.Stats) DrawHomeStats(inner,statsBarWidth);
            else if(currentScreen==PlanScreen.Relations) DrawHomeRelations(inner);
            else if(currentScreen==PlanScreen.Items)
            {
                var asset=Resources.Load<TextAsset>("VisitPurchases/Books");var items=asset!=null ? VisitPurchaseDefinition.FromJson(asset.text) : null;
                foreach(var id in player.InventoryIds)rows.Add(items?.FindItem(id.Value)?.Title ?? "보유 물건");
            }
            // Standalone combat test cards do not belong to this life save. No test cards are granted here.
            const int perPage=8;int pages=Mathf.Max(1,(rows.Count+perPage-1)/perPage);if(currentScreen!=PlanScreen.Stats && currentScreen!=PlanScreen.Relations)homePage=Mathf.Clamp(homePage,0,pages-1);
            if(currentScreen==PlanScreen.Stats || currentScreen==PlanScreen.Relations) { }
            else if(rows.Count==0)
            {
                string empty=currentScreen==PlanScreen.Items ? "아직 가지고 있는 아이템이 없습니다." : currentScreen==PlanScreen.Relations ? "아직 만난 사람이 없습니다." : "아직 획득한 기억카드가 없습니다.";
                Label(new Rect(inner.x,inner.center.y-24,inner.width,48),empty,centeredBody);
            }
            else
            {
                int count=Mathf.Min(perPage,rows.Count-homePage*perPage);float gap=16,w=(inner.width-gap)/2,h=(inner.height-32-gap*3)/4;
                var text=new GUIStyle(body){wordWrap=true,alignment=TextAnchor.MiddleLeft,padding=new RectOffset(16,16,6,6)};
                for(int i=0;i<count;i++) { var rect=new Rect(inner.x+i%2*(w+gap),inner.y+i/2*(h+gap),w,h);Box(rect,card);Label(rect,rows[homePage*perPage+i],text); }
            }
            if(pages>1)
            {
                bool previous=GUI.enabled;GUI.enabled=previous&&homePage>0;if(Button(new Rect(inner.x,inner.yMax-26,90,26),"이전",quietButton))QueueView(()=>homePage--);GUI.enabled=previous&&homePage+1<pages;if(Button(new Rect(inner.xMax-90,inner.yMax-26,90,26),"다음",quietButton))QueueView(()=>homePage++);GUI.enabled=previous;
                Label(new Rect(inner.center.x-60,inner.yMax-26,120,26),(homePage+1)+" / "+pages,centeredSmall);
            }
            if(BottomButton(new Rect(area.center.x-105,area.yMax-48,210,40),"홈으로",primaryButton))QueueView(()=>ReturnHome());
        }
    }
}

