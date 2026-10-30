Shader "UDT3/Exploration/Pasture Path Blend"
{
    Properties
    {
        [PerRendererData] _MainTex ("Dirt artwork", 2D) = "white" {}
        _Color ("Artwork tint", Color) = (1,1,1,1)
        _BlendWidth ("Soft grass edge width", Range(0.01,0.4)) = 0.16
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" "CanUseSpriteAtlas"="False" }
        Cull Off
        Lighting Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            fixed4 _Color;
            float _BlendWidth;
            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR;
            };
            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
                float2 worldXY : TEXCOORD1;
                fixed4 color : COLOR;
            };
            v2f vert(appdata input)
            {
                v2f output;
                output.vertex=UnityObjectToClipPos(input.vertex);
                output.worldXY=mul(unity_ObjectToWorld,input.vertex).xy;
                output.uv=input.uv;
                output.color=input.color;
                return output;
            }
            fixed4 frag(v2f input) : SV_Target
            {
                // Alpha carries the N1/E2/S4/W8 mask without RGB colour-space conversion.
                // Reserve zero so Tilemap never treats an encoded tile as invisible.
                float mask=clamp(floor(input.color.a*17.0+0.5)-1.0,0.0,15.0);
                float north=fmod(mask,2.0);
                float east=fmod(floor(mask/2.0),2.0);
                float south=fmod(floor(mask/4.0),2.0);
                float west=fmod(floor(mask/8.0),2.0);
                float2 cell=frac(input.worldXY);
                float width=max(_BlendWidth,0.001);
                float alpha=lerp(smoothstep(0,width,1-cell.y),1,north)
                    *lerp(smoothstep(0,width,1-cell.x),1,east)
                    *lerp(smoothstep(0,width,cell.y),1,south)
                    *lerp(smoothstep(0,width,cell.x),1,west);
                fixed4 artwork=tex2D(_MainTex,input.uv)*_Color;
                artwork.a*=alpha;
                return artwork;
            }
            ENDCG
        }
    }
}
