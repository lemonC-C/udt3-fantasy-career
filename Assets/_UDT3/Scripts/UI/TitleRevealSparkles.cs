using UnityEngine;
using UnityEngine.UI;

namespace UDT3.UI
{
    /// <summary>Small pooled mesh stars following the title's reveal edge. No particles or textures are allocated per frame.</summary>
    public sealed class TitleRevealSparkles : MaskableGraphic
    {
        const int StarCount=14;
        float progress=1;
        internal float DrawHeadX=>rectTransform.rect.xMin+rectTransform.rect.width*progress;
        static readonly Vector2[] Rays={new Vector2(0,1),new Vector2(.2f,.2f),new Vector2(1,0),new Vector2(.2f,-.2f),new Vector2(0,-1),new Vector2(-.2f,-.2f),new Vector2(-1,0),new Vector2(-.2f,.2f)};

        internal void SetProgress(float value)
        {
            progress=Mathf.Clamp01(value);
            enabled=progress>0 && progress<1;
            SetVerticesDirty();
        }

        internal void Clear(){progress=1;enabled=false;SetVerticesDirty();}

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            if(progress<=0 || progress>=1)return;
            Rect bounds=rectTransform.rect;
            float fade=Mathf.Clamp01(progress/.07f)*Mathf.Clamp01((1-progress)/.10f);
            for(int index=0;index<StarCount;index++)
            {
                float seed=Mathf.Repeat(index*.618034f+.17f,1);
                float radius=2.5f+Mathf.Repeat(index*.371f,1)*3;
                float glowRadius=radius*2;
                float lag=index==0?0:4+Mathf.Repeat(index*.427f,1)*40;
                float x=Mathf.Clamp(DrawHeadX-lag,bounds.xMin+glowRadius,bounds.xMax-glowRadius);
                float y=Mathf.Lerp(bounds.yMin+glowRadius,bounds.yMax-glowRadius,.14f+seed*.72f)+Mathf.Sin(progress*24+index*1.7f)*3;
                y=Mathf.Clamp(y,bounds.yMin+glowRadius,bounds.yMax-glowRadius);
                float pulse=.35f+.65f*Mathf.Pow(Mathf.Sin(progress*25+index*2.13f),2);
                var tint=index%3==0?new Color(.75f,.90f,1):index%3==1?new Color(1,.965f,.90f):Color.white;
                tint.a=fade*pulse;
                AddGlow(mesh,new Vector2(x,y),glowRadius,tint);
                AddStar(mesh,new Vector2(x,y),radius,tint);
            }
        }

        static void AddGlow(VertexHelper mesh,Vector2 center,float radius,Color tint)
        {
            int first=mesh.currentVertCount;
            Color core=tint;core.a*=.20f;mesh.AddVert(center,core,Vector2.zero);
            Color edge=tint;edge.a=0;
            for(int i=0;i<8;i++)
            {
                float angle=i*Mathf.PI*.25f;
                mesh.AddVert(center+new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*radius,edge,Vector2.zero);
            }
            for(int i=0;i<8;i++)mesh.AddTriangle(first,first+i+1,first+(i+1)%8+1);
        }

        static void AddStar(VertexHelper mesh,Vector2 center,float radius,Color tint)
        {
            int first=mesh.currentVertCount;
            mesh.AddVert(center,tint,Vector2.zero);
            for(int i=0;i<Rays.Length;i++)mesh.AddVert(center+Rays[i]*radius,tint,Vector2.zero);
            for(int i=0;i<8;i++)mesh.AddTriangle(first,first+i+1,first+(i+1)%8+1);
        }
    }
}
