using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
namespace UDT3.UI
{
    [RequireComponent(typeof(Text))] public sealed class SoftWhiteTextGlow : BaseMeshEffect
    {
        [Range(0,8)] public float radius=3;
        [Range(0,.3f)] public float intensity=.12f;
        public override void ModifyMesh(VertexHelper helper)
        {
            if(!IsActive() || radius<=0 || intensity<=0)return;
            var source=new List<UIVertex>();helper.GetUIVertexStream(source);var output=new List<UIVertex>(source.Count*25);
            for(int ring=3;ring>=1;ring--)for(int ray=0;ray<8;ray++)
            {
                float angle=ray*Mathf.PI*.25f;Vector3 offset=new Vector3(Mathf.Cos(angle),Mathf.Sin(angle),0)*radius*ring/3;
                foreach(var original in source) { var vertex=original;vertex.position+=offset;vertex.color=new Color32(255,255,255,(byte)(original.color.a*intensity*(4-ring)/3));output.Add(vertex); }
            }
            output.AddRange(source);helper.Clear();helper.AddUIVertexTriangleStream(output);
        }
    }
}