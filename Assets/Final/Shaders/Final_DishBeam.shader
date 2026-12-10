Shader "Final/Dish Ion Beam"
{
 Properties{[HDR] _Color("Ion Cyan",Color)=(.08,1.8,2.8,1) _Intensity("Intensity",Range(0,1))=0}
 SubShader
 {
 Tags{"RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent+30"}
 Blend SrcAlpha One Cull Off ZWrite Off
 Pass
 {
 Tags{"LightMode"="UniversalForward"}
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 CBUFFER_START(UnityPerMaterial)
 float4 _Color;float _Intensity;
 CBUFFER_END
 struct A{float4 p:POSITION;float2 uv:TEXCOORD0;};struct V{float4 p:SV_POSITION;float2 uv:TEXCOORD0;};
 V vert(A i){V o;o.p=TransformObjectToHClip(i.p.xyz);o.uv=i.uv;return o;}
 half4 frag(V i):SV_Target
 {
     float across=i.uv.x*2-1,core=exp(-across*across*95),halo=exp(-across*across*8)*.28;
     float ends=smoothstep(0,.015,i.uv.y)*(1-smoothstep(.68,1,i.uv.y));
     float flow=.9+.1*sin(i.uv.y*25-_Time.y*8);
     return half4(lerp(_Color.rgb,float3(1.5,3,3.5),core*.45),(core+halo)*ends*flow*_Intensity);
 }
 ENDHLSL
 }
 }
}
