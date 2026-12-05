Shader "Final/Alien Soft Particles"
{
 Properties {
 [HDR] _BaseColor("Tint",Color)=(1,1,1,1)
 _Intensity("Intensity",Float)=1
 _Softness("Softness",Range(.5,5))=2
 [Enum(UnityEngine.Rendering.BlendMode)] _DstBlend("Destination Blend",Float)=10
 }
 SubShader {
 Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent"}
 Blend SrcAlpha [_DstBlend] Cull Off ZWrite Off
 Pass {
 Tags {"LightMode"="UniversalForward"}
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 float4 _BaseColor;float _Intensity,_Softness;
 struct A{float4 p:POSITION;float4 color:COLOR;float2 uv:TEXCOORD0;};
 struct V{float4 p:SV_POSITION;float4 color:COLOR;float2 uv:TEXCOORD0;};
 V vert(A i){V o;o.p=TransformObjectToHClip(i.p.xyz);o.color=i.color*_BaseColor;o.uv=i.uv;return o;}
 half4 frag(V i):SV_Target{
 float2 p=i.uv*2-1;float r=length(p);
 float fuzz=.8+.2*sin(p.x*11+sin(p.y*7))*sin(p.y*13);
 float alpha=pow(saturate(1-r),_Softness)*fuzz*i.color.a;
 return half4(i.color.rgb*_Intensity,alpha);
 }
 ENDHLSL
 }
 }
}
