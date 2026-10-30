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
        private readonly Dictionary<string,Texture2D> homeFacePortraits = new Dictionary<string,Texture2D>();
        private bool IsHomePanel => currentScreen==PlanScreen.Home || currentScreen==PlanScreen.Stats || currentScreen==PlanScreen.Items || currentScreen==PlanScreen.Relations || currentScreen==PlanScreen.MemoryCards;
        private bool PresentChiefOnboarding => (IsChiefOnboardingPending || chiefExitPending) && currentScreen==PlanScreen.ActivityKinds;
        public bool OpenHomePanel(PlanScreen screen)
        {
            if(IsMemoryGuidePending && (IsMemoryGuidePopupOpen || screen!=PlanScreen.MemoryCards || currentScreen!=PlanScreen.Home))return false;
            if(IsChiefScheduleGuideBlocking)return false;
            if(IsChiefOnboardingPending || IsCoreInputLocked() || activityPopupOpen || !IsHomePanel || (screen!=PlanScreen.Stats && screen!=PlanScreen.Items && screen!=PlanScreen.Relations && screen!=PlanScreen.MemoryCards))return false;
            if(screen==PlanScreen.MemoryCards)OpenMemoryCardsView();
            homePage=0;ShowScreen(screen);return true;
        }
        public bool ReturnHome()
        {
            if (IsExplorationUnsettled || IsTrustHandoverOpen) return false;
            if(IsMemoryGuidePending)return false;
            if(IsChiefScheduleGuideBlocking)return false;
            if(IsCoreInputLocked() || activityPopupOpen)return false;
            homePage=0;ShowScreen(PlanScreen.Home);return true;
        }
        private void EnsureHomeStyles()
        {
            if(homeStyles!=null && homeStyles.Length==5 && Array.TrueForAll(homeStyles,s=>s!=null && s.normal.background!=null))return;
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
                if(Button(visit,"",homeStyles[3])) { QueueView(()=>OpenChiefOnboardingVisitPicker()); }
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
                if (i == 0 && ChiefGuideStartsFromHome && !IsChiefFirstGuidePopupOpen) RegisterChiefGuideTarget(rect);
                if(i==4 && IsMemoryGuidePending && !IsMemoryGuidePopupOpen)RegisterChiefGuideTarget(rect);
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
                    if(i==4 && lifeRunState?.MemoryCards.HasUnread==true)DrawMemoryMenuBadge(rect);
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
        [NonSerialized] private GUIStyle homeValueFill,homeXpFill,homeXpTrack;
        [NonSerialized] private CombatStatConversionDefinition homeStatRules;
        private void DrawHomeStats(Rect inner)
        {
            if(homeValueFill==null){
                homeValueFill=new GUIStyle(gaugeFill);homeValueFill.normal.background=MakePresentationTexture(GameUiPalette.Blue,false);
                homeXpFill=new GUIStyle(gaugeFill);homeXpFill.normal.background=MakePresentationTexture(GameUiPalette.Navy,false);
                homeXpTrack=new GUIStyle(gaugeTrack);homeXpTrack.normal.background=MakePresentationTexture(Color.Lerp(GameUiPalette.Navy,Color.white,.25f),false);
            }
            if(homeStatRules==null)homeStatRules=CombatStatConversionDefinition.FromJson(Resources.Load<TextAsset>("Combat/OwnerStatConversionV1").text);
            if(!CombatStatConverter.TryCapture(player,homeStatRules,out var snapshot,out _))return;
            var headingStyle=new GUIStyle(centeredSection){name="UDT3.StatHeading",fontSize=20};
            var xpStyle=new GUIStyle(centeredSmall){name="UDT3.StatXp",fontSize=10,alignment=TextAnchor.MiddleCenter,padding=new RectOffset()};
            var statNameStyle=new GUIStyle(body){name="UDT3.StatDetail",fontSize=20,fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleRight,wordWrap=false,padding=new RectOffset()};
            var statValueStyle=new GUIStyle(statNameStyle){fontSize=23,alignment=TextAnchor.MiddleCenter};
            GameGuiTheme.SetTextColors(headingStyle,GameUiPalette.Navy);
            GameGuiTheme.SetTextColors(xpStyle,Color.white);
            GameGuiTheme.SetTextColors(statNameStyle,GameUiPalette.Navy);
            GameGuiTheme.SetTextColors(statValueStyle,GameUiPalette.Blue);
            var axisHeadingStyle=new GUIStyle(headingStyle){fontStyle=FontStyle.Bold};
            float valueWidth=statValueStyle.CalcSize(new GUIContent("100")).x;
            foreach(var stat in player.Stats)valueWidth=Mathf.Max(valueWidth,statValueStyle.CalcSize(new GUIContent(stat.Value.ToString())).x);
            const float detailGap=10;
            string[] names={"실행","통찰","연결"};
            const float gap=24,rowHeight=50;
            float columnWidth=(inner.width-gap*2)/3;
            float barWidth=Mathf.Min(80,columnWidth*.35f);
            for(int column=0;column<3;column++){
                var axis=(CombatAxis)column;
                float x=inner.x+column*(columnWidth+gap);
                float nameWidth=0;
                foreach(var mapping in homeStatRules.Axes)
                    if(mapping.Axis==axis)
                        foreach(string id in mapping.StatIds)
                            nameWidth=Mathf.Max(nameWidth,statNameStyle.CalcSize(new GUIContent(HomeStatLabel(id))).x);
                float groupWidth=nameWidth+detailGap+valueWidth+detailGap+barWidth;
                float groupX=x+(columnWidth-groupWidth)*.5f;
                Label(new Rect(x,inner.y,columnWidth,32),names[column]+" "+snapshot.BaseValues.Get(axis),axisHeadingStyle,"HomeStatAxis_"+axis);
                foreach(var mapping in homeStatRules.Axes){
                    if(mapping.Axis!=axis)continue;
                    for(int row=0;row<mapping.StatIds.Count;row++){
                        string id=mapping.StatIds[row];player.TryGetStatProgress(id,out int value,out int xp);
                        float y=inner.y+44+row*rowHeight;
                        string statName=HomeStatLabel(id);
                        Label(new Rect(groupX,y,nameWidth,38),statName,statNameStyle,"HomeStatName_"+id);
                        Label(new Rect(groupX+nameWidth+detailGap,y,valueWidth,38),value.ToString(),statValueStyle,"HomeStatValue_"+id);
                        var valueBar=new Rect(groupX+nameWidth+detailGap+valueWidth+detailGap,y+3,barWidth,17);
                        Box(valueBar,gaugeTrack);Box(new Rect(valueBar.x,valueBar.y,valueBar.width*Mathf.Clamp01((float)value/StatGrowthCalculator.MaximumValue),valueBar.height),homeValueFill);
                        bool capped=value>=StatGrowthCalculator.MaximumValue;
                        int cost=!capped && value>=StatGrowthCalculator.StartingValue?StatGrowthCalculator.NextXp(value,player.GrowthProfile):0;
                        float progress=capped?1:cost>0?Mathf.Clamp01((float)xp/cost):0;
                        var xpBar=new Rect(valueBar.x,valueBar.yMax+1,valueBar.width,12);
                        Box(xpBar,homeXpTrack);Box(new Rect(xpBar.x,xpBar.y,xpBar.width*progress,xpBar.height),homeXpFill);
                        Label(xpBar,xp+"/"+cost,xpStyle,"HomeStatXp_"+id);
                    }
                }
            }
            Color previous=GUI.color;GUI.color=previous*GameUiPalette.Alpha(GameUiPalette.Navy,.22f);
            for(int column=1;column<3;column++)
                SceneUiDrawing.DrawTexture(new Rect(inner.x+column*(columnWidth+gap)-gap*.5f,inner.y+4,1,inner.height-52),Texture2D.whiteTexture,ScaleMode.StretchToFill,"HomeStatColumnDivider_"+column);
            SceneUiDrawing.DrawTexture(new Rect(inner.x,inner.yMax-48,inner.width,1),Texture2D.whiteTexture,ScaleMode.StretchToFill,"HomeStatMarginDivider");
            GUI.color=previous;
            Label(new Rect(inner.x,inner.yMax-34,inner.width,34),"여유 "+snapshot.InitialComposure,headingStyle,"HomeStatComposure");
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
        private Texture2D HomeFacePortrait(NpcMediaEntry npc, Sprite sprite, bool met)
        {
            Rect crop=npc.relationshipFaceCrop;
            if(crop.width<=0 || crop.height<=0)crop=new Rect(.25f,.035f,.5f,.25f);
            string key=met && sprite!=null ? sprite.GetEntityId()+":"+crop : "unknown";
            if(homeFacePortraits.TryGetValue(key,out var cached))return cached;
            const int size=128;var pixels=new Color[size*size];
            if(met && sprite!=null)
            {
                Rect region=sprite.textureRect;var source=sprite.texture;
                Vector2 scale=new Vector2(region.width*crop.width/source.width,region.height*crop.height/source.height);
                Vector2 offset=new Vector2((region.x+region.width*crop.x)/source.width,(region.y+region.height*(1-crop.y-crop.height))/source.height);
                var old=RenderTexture.active;var rt=RenderTexture.GetTemporary(size,size,0,RenderTextureFormat.ARGB32);
                try {
                    Graphics.Blit(source,rt,scale,offset);RenderTexture.active=rt;
                    var read=new Texture2D(size,size,TextureFormat.RGBA32,false);
                    read.ReadPixels(new Rect(0,0,size,size),0,0);read.Apply();pixels=read.GetPixels();Destroy(read);
                } finally { RenderTexture.active=old;RenderTexture.ReleaseTemporary(rt); }
            }
            for(int y=0;y<size;y++)for(int x=0;x<size;x++)
            {
                int index=y*size+x;float distance=Vector2.Distance(new Vector2(x+.5f,y+.5f),new Vector2(size*.5f,size*.5f));
                Color bg=met ? new Color(.97f,.95f,.91f) : new Color(.79f,.80f,.80f);
                Color face=pixels[index];Color color=Color.Lerp(bg,face,face.a);color.a=1;
                if(distance>size*.5f-2)color=new Color(.65f,.69f,.67f);
                color.a=Mathf.Clamp01(size*.5f-distance);pixels[index]=color;
            }
            var texture=new Texture2D(size,size,TextureFormat.RGBA32,false){name="Relationship Face "+key,filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};
            texture.SetPixels(pixels);texture.Apply();presentationTextures.Add(texture);homeFacePortraits.Add(key,texture);return texture;
        }
        private Texture2D homeFamiliarityFill;
        private Texture2D HomeFamiliarityFill()
        {
            if(homeFamiliarityFill==null)homeFamiliarityFill=MakePresentationTexture(new Color(.95f,.48f,.66f),true,4,16,16);
            return homeFamiliarityFill;
        }
        private void DrawHomeRelationsFourColumns(Rect inner)
        {
            var entries=GetComponentInParent<FlowSceneController>()?.npcMedia?.entries;
            if(entries==null || entries.Count==0) { Label(new Rect(inner.x,inner.center.y-24,inner.width,48),"등록된 마을 사람이 없습니다.",centeredBody);return; }
            const int columns=4;
            int rows=(entries.Count+columns-1)/columns;
            float gap=10,rowGap=8,w=(inner.width-gap*(columns-1))/columns,h=(inner.height-rowGap*(rows-1))/rows;
            homePage=0;
            string[] stages={"처음 만난 사이","낯익은 사이","믿고 맡기는 사이","가까운 사이"};
            var nameStyle=new GUIStyle(body){fontSize=15,alignment=TextAnchor.MiddleLeft,padding=new RectOffset(),wordWrap=false};
            var detailStyle=new GUIStyle(small){fontSize=12,alignment=TextAnchor.MiddleLeft,padding=new RectOffset(),wordWrap=false};
            var pink=new GUIStyle(gaugeFill);pink.normal.background=HomeFamiliarityFill();
            int index=0;
            for(int column=0;column<columns;column++)
            for(int row=0;row<entries.Count/columns+(column<entries.Count%columns ? 1 : 0);row++)
            {
                var npc=entries[index++];var relation=lifeRunState?.RelationStates?.Find(npc.npcId);
                int trust=lifeRunState?.TrustQuests.GetTrustStars(npc.npcId) ?? 0, familiarity=relation?.Familiarity ?? 0;
                int stage=Mathf.Clamp(relation?.Stage ?? 0,0,3);
                bool visited=(lifeRunState?.RoutineDialogue?.HasCompletedForNpc(npc.npcId) ?? false) || npc.npcId=="NPC_CHIEF" && !IsChiefOnboardingPending;
                bool met=visited || familiarity>0 || stage>0 || trust>0;
                Rect rect=new Rect(inner.x+column*(w+gap),inner.y+row*(h+rowGap),w,h);
                Color previous=GUI.color;GUI.color=Color.white;Box(rect,card);
                float diameter=Mathf.Min(44,h-12),textX=rect.x+diameter+20;
                Rect portrait=new Rect(rect.x+10,rect.center.y-diameter/2,diameter,diameter);
                var actor=FlowNpcActor.Find(npc.npcId);
                var face=actor!=null && actor.portrait!=null ? actor.portrait : npc.portraitSprite;
                SceneUiDrawing.DrawTexture(portrait,HomeFacePortrait(npc,face,met));
                if(!met)Label(portrait,"?",new GUIStyle(centeredBody){fontSize=28});
                float available=rect.xMax-textX-12;
                float top=rect.center.y-35;
                Label(new Rect(textX,top,available,19),met ? (string.IsNullOrEmpty(npc.characterName) ? npc.displayName : npc.characterName) : "???",nameStyle);
                Label(new Rect(textX,top+19,available,16),met ? stages[stage] : "아직 만나지 않은 사이",detailStyle);
                // Keep a visible gap after each label; the shorter gauge fits the narrow cards.
                const float labelWidth=40,labelGap=14,numberWidth=32,numberGap=6;
                float valueX=textX+labelWidth+labelGap;
                float barWidth=Mathf.Max(16,available-labelWidth-labelGap-numberWidth-numberGap);
                Label(new Rect(textX,top+36,labelWidth,16),"친밀도",detailStyle);
                Rect track=new Rect(valueX,top+40,barWidth,8);Box(track,gaugeTrack);
                float fill=Mathf.Clamp01(familiarity/100f);
                if(fill>0)Box(new Rect(track.x,track.y,track.width*fill,track.height),pink);
                Label(new Rect(track.xMax+numberGap,top+36,numberWidth,16),familiarity.ToString(),detailStyle);
                Label(new Rect(textX,top+54,labelWidth,16),"신뢰도",detailStyle);
                // The display has three stars; stored evidence is never removed or capped here.
                for(int star=0;star<3;star++)
                {
                    GUI.color=star<trust ? new Color(1f,.77f,.17f) : new Color(.70f,.72f,.71f);
                    SceneUiDrawing.DrawTexture(new Rect(valueX+star*23,top+53,18,18),HomeTrustStar());
                }
                GUI.color=previous;
            }
        }
        private List<string> HomeItemRows()
        {
            var rows=new List<string>();
            var asset=Resources.Load<TextAsset>("VisitPurchases/Books");
            var items=asset!=null ? VisitPurchaseDefinition.FromJson(asset.text) : null;
            foreach(var id in player.InventoryIds)rows.Add(items?.FindItem(id.Value)?.Title ?? "보유 물건");
            if(lifeRunState?.TrustQuests!=null)foreach(var material in lifeRunState.TrustQuests.Materials)
                if(material.Quantity>0)rows.Add(TrustMaterialLabel(material));
            return rows;
        }
        private void DrawHomeDetailScreen()
        {
            if(currentScreen==PlanScreen.MemoryCards){DrawMemoryCardsScreen();return;}
            string heading=currentScreen==PlanScreen.Stats ? "능력치" : currentScreen==PlanScreen.Items ? "아이템" : currentScreen==PlanScreen.Relations ? "관계도" : "기억카드";
            Rect area=PageBody(heading);Rect content=new Rect(area.center.x-Mathf.Min(860,area.width-64)/2,area.y+20,Mathf.Min(860,area.width-64),area.height-104);
            if(currentScreen==PlanScreen.Stats) {
                content.width=Mathf.Min(740,area.width-64);content.height=300;
                content.x=area.center.x-content.width*.5f;content.y=area.center.y-content.height*.5f;
            }
            if(currentScreen==PlanScreen.Relations) { content.width=Mathf.Min(960,area.width-48);content.x=area.center.x-content.width/2;content.y=area.y;content.height=GameFooterLayout.LogicalRect(viewWidth,viewHeight,0,1).y-20-content.y; }
            Box(content,glassCard);Rect inner=Inset(content,currentScreen==PlanScreen.Relations ? 14 : 24);
            var rows=new List<string>();
            if(currentScreen==PlanScreen.Stats) DrawHomeStats(inner);
            else if(currentScreen==PlanScreen.Relations) DrawHomeRelationsFourColumns(inner);
            else if(currentScreen==PlanScreen.Items)
            {
                rows.AddRange(HomeItemRows());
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

