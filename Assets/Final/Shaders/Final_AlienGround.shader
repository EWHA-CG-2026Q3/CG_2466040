Shader "Final/Alien Ground"
{
 Properties {
 _BaseColor("Soil Color",Color)=(.12,.04,.2,1)
 [HDR] _VeinColor("Vein Color",Color)=(.1,.8,.5,1)
 _Scale("Vein Scale",Float)=.65
 }
 SubShader {
 Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
 Pass {
 Tags {"LightMode"="UniversalForward"}
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
 CBUFFER_START(UnityPerMaterial)
 float4 _BaseColor,_VeinColor;float _Scale;
 CBUFFER_END
 struct A{float4 p:POSITION;float3 n:NORMAL;};struct V{float4 p:SV_POSITION;float3 w:TEXCOORD0;float3 n:TEXCOORD1;};
 V vert(A i){V o;o.w=TransformObjectToWorld(i.p.xyz);o.p=TransformWorldToHClip(o.w);o.n=TransformObjectToWorldNormal(i.n);return o;}
 half4 frag(V i):SV_Target{
 float2 p=i.w.xz*_Scale;p+=float2(sin(p.y*.7),cos(p.x*.65))*.55;
 float f=abs(sin(p.x*2.5+sin(p.y*1.8))*cos(p.y*2.2+cos(p.x)));
 float vein=1-smoothstep(.014,.048,f);
 float grain=.75+.25*sin(p.x*13)*cos(p.y*17);
 float light=.35+.65*saturate(dot(normalize(i.n),GetMainLight().direction));
 return half4(_BaseColor.rgb*grain*light+_VeinColor.rgb*vein*.45,1);
 }
 ENDHLSL
 }
 }
}
