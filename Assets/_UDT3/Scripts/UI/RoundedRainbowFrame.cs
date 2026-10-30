using UnityEngine;
using UnityEngine.UI;

namespace UDT3.UI
{
    /// <summary>A transparent rounded outline with a smoothly travelling rainbow.</summary>
    [AddComponentMenu("")]
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class RoundedRainbowFrame : MaskableGraphic
    {
        private float radius=12,thickness=6,logicalScale=1;
        private const int Samples=256, Rings=4;
        public static Color SampleColor(float progress,float phase) =>
            Color.HSVToRGB(Mathf.Repeat(progress+phase,1),.66f,1);

        public void Configure(float cornerRadius,float lineWidth,float scale,Color tint,Image sourceImage=null)
        {
            radius=cornerRadius*scale;thickness=lineWidth*scale;logicalScale=scale;
            if(sourceImage!=null)
            {
                // Sliced Images keep their source-pixel corners in Canvas units;
                // multiplying that radius by the logical layout scale makes the
                // outline rounder than its card. Follow the image's actual rect so
                // authored offsets, resizing and the button's press scale all match.
                radius=cornerRadius/Mathf.Max(.01f,sourceImage.pixelsPerUnit*sourceImage.pixelsPerUnitMultiplier);
                if(rectTransform.parent!=sourceImage.rectTransform)rectTransform.SetParent(sourceImage.rectTransform,false);
                rectTransform.localScale=Vector3.one;rectTransform.localRotation=Quaternion.identity;
                rectTransform.anchorMin=Vector2.zero;rectTransform.anchorMax=Vector2.one;
                // Grow the total width and height by two logical units, centered
                // on the card, while retaining its native radius and line width.
                rectTransform.offsetMin=-Vector2.one*scale;
                rectTransform.offsetMax=Vector2.one*scale;
            }
            color=tint;raycastTarget=false;SetVerticesDirty();
        }
        private void Update() {SetVerticesDirty();}
        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            Rect rect=GetPixelAdjustedRect();
            if(rect.width<=0||rect.height<=0)return;
            float round=Mathf.Min(radius,Mathf.Min(rect.width,rect.height)*.5f);
            float width=Mathf.Min(thickness,Mathf.Min(rect.width,rect.height)*.5f);
            if(width<=0)return;
            float horizontal=Mathf.Max(0,rect.width-2*round),vertical=Mathf.Max(0,rect.height-2*round);
            float arc=round*Mathf.PI*.5f,perimeter=2*(horizontal+vertical)+4*arc;
            float feather=Mathf.Min(.7f*logicalScale,width*.25f);
            float phase=(float)(Time.realtimeSinceStartupAsDouble*.12);
            for(int i=0;i<Samples;i++)
            {
                float progress=i/(float)Samples;
                Color tint=SampleColor(progress,phase)*color;
                for(int ring=0;ring<Rings;ring++)
                {
                    float inset=ring==0?0:ring==1?feather:ring==2?width-feather:width;
                    Vector2 position=PointAt(rect,round,horizontal,vertical,arc,perimeter*progress,inset);
                    Color vertexColor=tint;vertexColor.a*=ring==0||ring==3?0:1;
                    mesh.AddVert(position,vertexColor,Vector2.zero);
                }
            }
            for(int i=0;i<Samples;i++)for(int ring=0;ring<Rings-1;ring++)
            {
                int a=i*Rings+ring,b=((i+1)%Samples)*Rings+ring;
                mesh.AddTriangle(a,b,a+1);mesh.AddTriangle(a+1,b,b+1);
            }
        }
        private static Vector2 PointAt(Rect rect,float radius,float horizontal,float vertical,float arc,float distance,float inset)
        {
            float innerRadius=Mathf.Max(0,radius-inset),cornerInset=inset+innerRadius;
            float innerHorizontal=Mathf.Max(0,rect.width-2*cornerInset),innerVertical=Mathf.Max(0,rect.height-2*cornerInset);
            if(distance<horizontal)return new Vector2(rect.xMin+cornerInset+distance/horizontal*innerHorizontal,rect.yMax-inset);
            distance-=horizontal;
            if(distance<arc)return Corner(new Vector2(rect.xMax-cornerInset,rect.yMax-cornerInset),innerRadius,90-distance/arc*90);
            distance-=arc;
            if(distance<vertical)return new Vector2(rect.xMax-inset,rect.yMax-cornerInset-distance/vertical*innerVertical);
            distance-=vertical;
            if(distance<arc)return Corner(new Vector2(rect.xMax-cornerInset,rect.yMin+cornerInset),innerRadius,-distance/arc*90);
            distance-=arc;
            if(distance<horizontal)return new Vector2(rect.xMax-cornerInset-distance/horizontal*innerHorizontal,rect.yMin+inset);
            distance-=horizontal;
            if(distance<arc)return Corner(new Vector2(rect.xMin+cornerInset,rect.yMin+cornerInset),innerRadius,-90-distance/arc*90);
            distance-=arc;
            if(distance<vertical)return new Vector2(rect.xMin+inset,rect.yMin+cornerInset+distance/vertical*innerVertical);
            distance-=vertical;
            return Corner(new Vector2(rect.xMin+cornerInset,rect.yMax-cornerInset),innerRadius,180-distance/arc*90);
        }
        private static Vector2 Corner(Vector2 center,float radius,float degrees)
        {float angle=degrees*Mathf.Deg2Rad;return center+new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*radius;}
    }
}
