Shader "UDT3/Exploration/WhiteMannequin"
{
 Properties { _Color("흰색 인형 색",Color)=(.96,.955,.93,1) }
 SubShader
 {
  Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
  Pass
  {
   Tags { "LightMode"="Universal2D" }
   Blend SrcAlpha OneMinusSrcAlpha
   ZWrite Off
   Cull Back
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   struct Attributes { float4 positionOS:POSITION;float3 normalOS:NORMAL; };
   struct Varyings { float4 positionCS:SV_POSITION;float3 normalWS:TEXCOORD0; };
   CBUFFER_START(UnityPerMaterial)
    half4 _Color;
   CBUFFER_END
   Varyings vert(Attributes v){Varyings o;o.positionCS=TransformObjectToHClip(v.positionOS.xyz);o.normalWS=TransformObjectToWorldNormal(v.normalOS);return o;}
   half4 frag(Varyings i):SV_Target
   {
    float diffuse=saturate(dot(normalize(i.normalWS),normalize(float3(-.5,.75,-1))));
    return half4(_Color.rgb*(.64+.36*diffuse),_Color.a);
   }
   ENDHLSL
  }
 }
}
