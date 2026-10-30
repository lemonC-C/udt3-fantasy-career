using UnityEngine;
namespace UDT3.UI
{
    public static class GameFooterLayout
    {
        public const float Width=360,Height=64,Gap=20,Bottom=100;
        public static Rect LogicalRect(float width,float height,int index,int count)
        {
            const float scale=1920f/1120f;
            float w=Width/scale,h=Height/scale,gap=Gap/scale;
            if(count*w+(count-1)*gap>width-40)w=(width-40-(count-1)*gap)/count;
            return new Rect((width-count*w-(count-1)*gap)*.5f+index*(w+gap),height-(Bottom+Height)/scale,w,h);
        }
        public static void Place(RectTransform rect,Transform canvas,int index,int count)
        {
            rect.SetParent(canvas,true);
            rect.anchorMin=rect.anchorMax=new Vector2(.5f,0);rect.pivot=new Vector2(.5f,0);
            rect.sizeDelta=new Vector2(Width,Height);
            rect.anchoredPosition=new Vector2((index-(count-1)*.5f)*(Width+Gap),Bottom);
        }
    }
}
