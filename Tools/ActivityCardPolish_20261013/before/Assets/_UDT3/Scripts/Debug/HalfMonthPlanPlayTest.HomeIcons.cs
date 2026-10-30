using UnityEngine;
using UDT3.Core;
using UDT3.UI;
namespace UDT3.DebugTools
{
    public sealed partial class HalfMonthPlanPlayTest
    {
        private Texture2D homeIconCircle;
        private Texture2D[] homeMenuIconTextures;
        private void DrawHomeMenuIcon(Rect cardRect,int index,float diameter=80,float top=26)
        {
            if(homeIconCircle==null)homeIconCircle=MakePresentationTexture(Color.white,true,48,96,96);
            if(homeMenuIconTextures==null)homeMenuIconTextures=new Texture2D[6];
            if(homeMenuIconTextures[index]==null)homeMenuIconTextures[index]=CreateHomeMenuIcon(index);
            Rect circle=new Rect(cardRect.center.x-diameter/2,cardRect.y+top,diameter,diameter);
            SceneUiDrawing.DrawTexture(circle,homeIconCircle);
            float inset=diameter*.175f;
            SceneUiDrawing.DrawTexture(new Rect(circle.x+inset,circle.y+inset,diameter-inset*2,diameter-inset*2),homeMenuIconTextures[index]);
        }
        private Texture2D CreateHomeMenuIcon(int index)
        {
            const int size=128;var texture=new Texture2D(size,size,TextureFormat.RGBA32,false){name=new[]{"Schedule Calendar","Ability Growth","Item Bag","People Relations","Memory Cards","Visit House"}[index],filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};
            var pixels=new Color[size*size];Color ink=new Color(.24f,.43f,.39f);
            for(int y=0;y<size;y++)for(int x=0;x<size;x++)
            {
                int coverage=0;
                for(int sy=0;sy<2;sy++)for(int sx=0;sx<2;sx++)
                    if(HomeIconPixel(index,(x+(sx+.5f)/2)*96/size,(y+(sy+.5f)/2)*96/size))coverage++;
                var color=ink;color.a=coverage*.25f;pixels[y*size+x]=color;
            }
            texture.SetPixels(pixels);texture.Apply();presentationTextures.Add(texture);return texture;
        }
        private static bool IconRect(float x,float y,float left,float bottom,float right,float top)=>x>=left && x<=right && y>=bottom && y<=top;
        private static bool IconFrame(float x,float y,float left,float bottom,float right,float top,float stroke=3)=>IconRect(x,y,left,bottom,right,top) && !IconRect(x,y,left+stroke,bottom+stroke,right-stroke,top-stroke);
        private static bool IconCircle(float x,float y,float cx,float cy,float radius)=>Mathf.Pow(x-cx,2)+Mathf.Pow(y-cy,2)<=radius*radius;
        private static bool HomeIconPixel(int index,float x,float y)
        {
            switch(index)
            {
                case 0:
                    if(IconFrame(x,y,20,20,76,74) || IconRect(x,y,20,59,76,63) || IconRect(x,y,31,68,35,82) || IconRect(x,y,61,68,65,82))return true;
                    for(int row=0;row<2;row++)for(int col=0;col<3;col++)if(IconRect(x,y,29+col*16,31+row*15,35+col*16,37+row*15))return true;
                    return false;
                case 1:return IconRect(x,y,20,20,77,24) || IconRect(x,y,25,24,34,45) || IconRect(x,y,44,24,53,60) || IconRect(x,y,63,24,72,77);
                case 2:return IconFrame(x,y,24,20,72,63) || IconFrame(x,y,40,32,56,46,2.5f) || y>=61 && Mathf.Abs(Mathf.Sqrt((x-48)*(x-48)+(y-62)*(y-62))-14)<2.5f;
                case 3:return IconCircle(x,y,34,66,10) || IconCircle(x,y,63,62,9) || y<=43 && Mathf.Pow((x-34)/19,2)+Mathf.Pow((y-31)/16,2)<=1 || y<=39 && Mathf.Pow((x-63)/16,2)+Mathf.Pow((y-27)/14,2)<=1;
                case 4:return IconFrame(x,y,22,26,64,78) || !IconRect(x,y,22,26,64,78) && IconFrame(x,y,34,18,76,69) || Mathf.Abs(x-43)+Mathf.Abs(y-53)<12;
                default:return x>=18 && x<=78 && Mathf.Abs(y-(79-Mathf.Abs(x-48)))<2.5f || IconFrame(x,y,27,22,69,51) || IconFrame(x,y,43,22,54,42,2.5f);
            }
        }
        private Texture2D[] trainingIconTextures;
        private void DrawSelfTrainingCards()
        {
            PageBody(catalog.FindMode("TRAIN_SELF")?.DisplayName ?? "개인 수련");
            var activities=new System.Collections.Generic.List<PlanActivityCard>();
            foreach(var activity in catalog.Cards)if(activity.ModeId.Value=="TRAIN_SELF")activities.Add(activity);
            if(Event.current.type==EventType.Repaint)ActivityCardTextFits=true;
            float gap=12,width=Mathf.Min(1060,viewWidth-64),w=(width-gap*Mathf.Max(0,activities.Count-1))/Mathf.Max(1,activities.Count);
            // Keep the existing seven-column menu; three XP rows need room before the lock and costs.
            float h=368,y=(78+viewHeight-60-h)*.5f;
            var titleStyle=new GUIStyle(centeredBody){fontSize=16,wordWrap=true};
            var detailStyle=new GUIStyle(centeredSmall){fontSize=14,wordWrap=true};
            var costStyle=new GUIStyle(centeredSmall){fontSize=14,wordWrap=true};
            for(int i=0;i<activities.Count;i++)
            {
                var activity=activities[i];bool available=IsActivityAvailable(activity.ActivityId.Value);
                Rect rect=new Rect((viewWidth-width)*.5f+i*(w+gap),y,w,h);
                bool enabled=GUI.enabled;Color color=GUI.color;
                GUI.enabled=enabled && available;
                if(!available)GUI.color=new Color(color.r,color.g,color.b,color.a*.4f);
                if(Button(rect,"",ModeStyle("TRAIN_SELF"))) { string id=activity.ActivityId.Value;QueueView(()=>PickActivityAndReturn(id)); }
                GUI.enabled=enabled;
                DrawSelfTrainingIcon(rect,i);
                Rect title=new Rect(rect.x+8,rect.y+112,w-16,44);
                Rect xpRect=new Rect(rect.x+8,rect.y+162,w-16,60);
                // Native Text wraps the full book title into three lines on these narrow cards.
                Rect reason=new Rect(rect.x+8,rect.y+250,w-16,64);

                Rect costRect=new Rect(rect.x+8,rect.yMax-44,w-16,40);
                Label(title,activity.DisplayName,titleStyle);
                string xpText=ActivityXpSummary(activity,"\n");
                Label(xpRect,xpText,detailStyle);
                Color lockColor=GUI.color;GUI.color=available ? new Color(color.r,color.g,color.b,0) : color;
                DrawActivityLock(new Rect(rect.center.x-5,rect.y+230,10,12),1f);GUI.color=color;
                string lockText=available ? "" : activity.LockReason.Replace("책 필요 · ","책 필요\n").Replace("실제 대화 경험 1회 이상 필요","대화 경험 필요\n1회 이상");

                Label(reason,lockText,detailStyle);GUI.color=lockColor;
                var resources=ResolveResources(activity.ActivityId.Value);
                string costs="기력 -"+resources.EnergyCost+"\n피로 "+Signed(resources.FatigueDelta);
                Label(costRect,costs,costStyle);
                GUI.color=color;
                if(Event.current.type==EventType.Repaint)
                {
                    RenderedPopupActivityCount++;
                    if(titleStyle.CalcHeight(new GUIContent(activity.DisplayName),title.width)>title.height ||
                        detailStyle.CalcHeight(new GUIContent(xpText),xpRect.width)>xpRect.height ||
                        detailStyle.CalcHeight(new GUIContent(lockText),reason.width)>reason.height ||
                        costStyle.CalcHeight(new GUIContent(costs),costRect.width)>costRect.height)ActivityCardTextFits=false;
                }
            }
            if(BottomButton(new Rect((viewWidth-width)*.5f,viewHeight-48,150,36),"뒤로가기",quietButton))QueueView(()=>CloseActivityPopup());
        }
        private void DrawSelfTrainingIcon(Rect card,int index)
        {
            if(homeIconCircle==null)homeIconCircle=MakePresentationTexture(Color.white,true,48,96,96);
            if(trainingIconTextures==null)trainingIconTextures=new Texture2D[7];
            if(trainingIconTextures[index]==null)
            {
                const int size=128;var texture=new Texture2D(size,size,TextureFormat.RGBA32,false){name="Self Training Icon "+index,filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};
                Color[] pixels=new Color[size*size];
                for(int y=0;y<size;y++)for(int x=0;x<size;x++) { int coverage=0;for(int sy=0;sy<2;sy++)for(int sx=0;sx<2;sx++)if(TrainingIconPixel(index,(x+(sx+.5f)/2)*96/size,(y+(sy+.5f)/2)*96/size))coverage++;pixels[y*size+x]=new Color(.24f,.43f,.39f,coverage*.25f); }
                texture.SetPixels(pixels);texture.Apply();presentationTextures.Add(texture);trainingIconTextures[index]=texture;
            }
            Rect circle=new Rect(card.center.x-40,card.y+26,80,80);
            SceneUiDrawing.DrawTexture(circle,homeIconCircle);SceneUiDrawing.DrawTexture(new Rect(circle.x+14,circle.y+14,52,52),trainingIconTextures[index]);
        }
        private static bool TrainingIconPixel(int index,float x,float y)
        {
            switch(index)
            {
                case 0:return IconCircle(x,y,48,73,9) || IconRect(x,y,44,36,52,61) || y>=47 && y<=60 && Mathf.Abs(Mathf.Abs(x-48)-(61-y)*1.5f)<3 || y>=17 && y<=37 && Mathf.Abs(Mathf.Abs(x-48)-(37-y)*.6f)<3;
                case 1:return IconFrame(x,y,18,23,48,73) || IconFrame(x,y,48,23,78,73) || IconRect(x,y,25,55,41,58) || IconRect(x,y,55,55,71,58) || IconRect(x,y,25,44,41,47) || IconRect(x,y,55,44,71,47);
                case 2:return Mathf.Pow((x-34)/10,2)+Mathf.Pow((y-39)/19,2)<=1 || IconCircle(x,y,35,67,7) || Mathf.Pow((x-63)/10,2)+Mathf.Pow((y-30)/17,2)<=1 || IconCircle(x,y,64,56,7);
                case 3:return Mathf.Abs(Mathf.Sqrt((x-37)*(x-37)+(y-49)*(y-49))-17)<3 || Mathf.Abs(Mathf.Sqrt((x-59)*(x-59)+(y-49)*(y-49))-17)<3 || IconRect(x,y,17,45,26,51) || IconRect(x,y,70,45,80,51);
                case 4:return Mathf.Abs(Mathf.Pow((x-48)/31,2)+Mathf.Pow((y-48)/17,2)-1)<.18f || IconCircle(x,y,48,48,9);
                case 5:return y>=20 && y<=53 && Mathf.Abs(x-48)<(y-20)*.85f || IconCircle(x,y,35,57,15) || IconCircle(x,y,61,57,15);
                default:return x>=25 && x<=70 && Mathf.Abs(y-x-4)<5 || x>=20 && x<=28 && y>=20 && y<=34 || IconRect(x,y,20,16,76,20);
            }
        }
        private Texture2D[] activityKindIconTextures;
        private void DrawActivityKindIcon(Rect card,int index)
        {
            if(homeIconCircle==null)homeIconCircle=MakePresentationTexture(Color.white,true,48,96,96);
            if(activityKindIconTextures==null)activityKindIconTextures=new Texture2D[8];
            if(activityKindIconTextures[index]==null)
            {
                const int size=128;var texture=new Texture2D(size,size,TextureFormat.RGBA32,false){name="Activity Kind Icon "+index,filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};var pixels=new Color[size*size];
                for(int y=0;y<size;y++)for(int x=0;x<size;x++) { int coverage=0;for(int sy=0;sy<2;sy++)for(int sx=0;sx<2;sx++)if(ActivityKindIconPixel(index,(x+(sx+.5f)/2)*96/size,(y+(sy+.5f)/2)*96/size))coverage++;pixels[y*size+x]=new Color(.24f,.43f,.39f,coverage*.25f); }
                texture.SetPixels(pixels);texture.Apply();presentationTextures.Add(texture);activityKindIconTextures[index]=texture;
            }
            Rect circle=new Rect(card.center.x-40,card.y+26,80,80);
            SceneUiDrawing.DrawTexture(circle,homeIconCircle);SceneUiDrawing.DrawTexture(new Rect(circle.x+14,circle.y+14,52,52),activityKindIconTextures[index]);
        }
        private static bool ActivityKindIconPixel(int index,float x,float y)
        {
            switch(index)
            {
                case 0:return TrainingIconPixel(0,x,y);
                case 1:return HomeIconPixel(2,x,y);
                case 2:return TrainingIconPixel(1,x,y);
                case 3:return HomeIconPixel(5,x,y);
                case 4:return IconCircle(x,y,46,47,27) && !IconCircle(x,y,59,59,25);
                case 5:return HomeIconPixel(3,x,y);
                case 6:return Mathf.Abs(Mathf.Sqrt((x-48)*(x-48)+(y-48)*(y-48))-29)<3 || y>=27 && y<=69 && Mathf.Abs(x-48)<(21-Mathf.Abs(y-48))*.55f;
                default:return HomeIconPixel(4,x,y);
            }
        }
    }
}
