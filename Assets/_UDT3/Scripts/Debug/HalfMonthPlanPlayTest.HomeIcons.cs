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
            if(homeMenuIconTextures==null || homeMenuIconTextures.Length!=6)homeMenuIconTextures=new Texture2D[6];
            if(homeMenuIconTextures[index]==null)homeMenuIconTextures[index]=CreateHomeMenuIcon(index);
            Rect circle=new Rect(cardRect.center.x-diameter/2,cardRect.y+top,diameter,diameter);
            SceneUiDrawing.DrawTexture(circle,homeIconCircle);
            float inset=diameter*.175f;
            SceneUiDrawing.DrawTexture(new Rect(circle.x+inset,circle.y+inset,diameter-inset*2,diameter-inset*2),homeMenuIconTextures[index]);
        }
        private Texture2D CreateHomeMenuIcon(int index)
        {
            const int size=128;var texture=new Texture2D(size,size,TextureFormat.RGBA32,false){name=new[]{"Schedule Calendar","Ability Growth","Item Bag","People Relations","Memory Cards","Visit House"}[index],filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};
            var pixels=new Color[size*size];Color ink=GameUiPalette.Navy;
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
        private void DrawActivityAbilityIcon(Rect circle, PlanActivityCard activity)
        {
            int index;
            switch (activity.PrimaryStatId.Value)
            {
                case "STAT_STAMINA": index=0; break;
                case "STAT_KNOWLEDGE": index=1; break;
                case "STAT_AGILITY": index=2; break;
                case "STAT_CRAFT": index=3; break;
                case "STAT_OBSERVATION": index=4; break;
                case "STAT_EMPATHY": index=5; break;
                case "STAT_CREATIVITY": index=6; break;
                case "STAT_INTUITION": index=7; break;
                case "STAT_LEADERSHIP": index=8; break;
                default: index=activity.ModeId.Value=="LEARN" ? 1 : 3; break;
            }
            if(homeIconCircle==null)homeIconCircle=MakePresentationTexture(Color.white,true,48,96,96);
            if(trainingIconTextures==null || trainingIconTextures.Length!=9)trainingIconTextures=new Texture2D[9];
            if(trainingIconTextures[index]==null)
            {
                const int size=128;var texture=new Texture2D(size,size,TextureFormat.RGBA32,false){name="Self Training Icon "+index,filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};
                Color[] pixels=new Color[size*size];
                for(int y=0;y<size;y++)for(int x=0;x<size;x++) { int coverage=0;for(int sy=0;sy<2;sy++)for(int sx=0;sx<2;sx++)if(TrainingIconPixel(index,(x+(sx+.5f)/2)*96/size,(y+(sy+.5f)/2)*96/size))coverage++;pixels[y*size+x]=GameUiPalette.Alpha(GameUiPalette.Navy,coverage*.25f); }
                texture.SetPixels(pixels);texture.Apply();presentationTextures.Add(texture);trainingIconTextures[index]=texture;
            }
            SceneUiDrawing.DrawTexture(circle,homeIconCircle);
            float inset=circle.width*.175f;
            SceneUiDrawing.DrawTexture(new Rect(circle.x+inset,circle.y+inset,circle.width-inset*2,circle.height-inset*2),trainingIconTextures[index]);
            if(activity.ModeId.Value=="LEARN")
            {
                Rect badge=new Rect(circle.xMax-circle.width*.28f,circle.yMax-circle.width*.28f,circle.width*.38f,circle.width*.38f);
                SceneUiDrawing.DrawTexture(badge,homeIconCircle);
                SceneUiDrawing.DrawTexture(new Rect(badge.x+3,badge.y+3,badge.width-6,badge.height-6),GetActivityResourceIcon(ActivityCardGlyph.Book));
            }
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
                case 6:return x>=25 && x<=70 && Mathf.Abs(y-x-4)<5 || x>=20 && x<=28 && y>=20 && y<=34 || IconRect(x,y,20,16,76,20);
                case 7:return IconFrame(x,y,22,22,73,64) || IconRect(x,y,22,49,73,53) || IconRect(x,y,32,60,36,76) || IconRect(x,y,59,60,63,76) || y>=29 && y<=44 && Mathf.Abs(x-47-(y-29)*.5f)<2.5f;
                default:return IconRect(x,y,25,17,30,79) || IconRect(x,y,20,17,36,21) || x>=30 && x<=75 && y>=49 && y<=76 && (x<63 || y>61);
            }
        }
        private Texture2D[] activityKindIconTextures;
        private void DrawActivityKindIcon(Rect card,int index)
        {
            if(homeIconCircle==null)homeIconCircle=MakePresentationTexture(Color.white,true,48,96,96);
            if(activityKindIconTextures==null || activityKindIconTextures.Length!=8)activityKindIconTextures=new Texture2D[8];
            if(activityKindIconTextures[index]==null)
            {
                const int size=128;var texture=new Texture2D(size,size,TextureFormat.RGBA32,false){name="Activity Kind Icon "+index,filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};var pixels=new Color[size*size];
                for(int y=0;y<size;y++)for(int x=0;x<size;x++) { int coverage=0;for(int sy=0;sy<2;sy++)for(int sx=0;sx<2;sx++)if(ActivityKindIconPixel(index,(x+(sx+.5f)/2)*96/size,(y+(sy+.5f)/2)*96/size))coverage++;pixels[y*size+x]=GameUiPalette.Alpha(GameUiPalette.Navy,coverage*.25f); }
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
