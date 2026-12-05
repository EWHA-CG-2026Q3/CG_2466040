Shader "Final/Cryptic Menu Display"
{
 Properties {
 _BaseMap("Inscription",2D)="black"{}
 _NextMap("Next Inscription",2D)="black"{}
 _PanelRect("World Z/Y bounds",Vector)=(0,0,1,1)
 _PageBlend("Page Blend",Range(0,1))=0
 _Brightness("Brightness",Range(0,1.2))=.8
 }
 SubShader {
 Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
 Pass {
 Tags {"LightMode"="UniversalForward"}
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 TEXTURE2D(_BaseMap);SAMPLER(sampler_BaseMap);TEXTURE2D(_NextMap);SAMPLER(sampler_NextMap);
 CBUFFER_START(UnityPerMaterial)
 float4 _PanelRect;float _PageBlend,_Brightness;
 CBUFFER_END
 struct A{float4 p:POSITION;float3 n:NORMAL;};struct V{float4 p:SV_POSITION;float3 w:TEXCOORD0;float3 n:TEXCOORD1;};
 V vert(A i){V o;o.w=TransformObjectToWorld(i.p.xyz);o.p=TransformWorldToHClip(o.w);o.n=TransformObjectToWorldNormal(i.n);return o;}
 half4 frag(V i):SV_Target{
 float2 uv=float2(1-(i.w.z-_PanelRect.x)*_PanelRect.z,(i.w.y-_PanelRect.y)*_PanelRect.w);
 float3 glyph=lerp(SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,uv).rgb,SAMPLE_TEXTURE2D(_NextMap,sampler_NextMap,uv).rgb,_PageBlend);
 float screen=step(.45,-normalize(i.n).x);
 float brightness=_Brightness*(.9+.1*sin(_Time.y*.7+floor(uv.x*4)*1.1));
 float scan=.96+.04*sin(uv.y*800);
 return half4(float3(.004,.008,.009)+glyph*brightness*scan*screen,1);
 }
 ENDHLSL
 }
 }
}
