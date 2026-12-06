Shader "Final/Alien Soft Particles"
{
 Properties {
 [HDR] _BaseColor("Tint",Color)=(1,1,1,1)
 _Intensity("Intensity",Float)=1
 _Softness("Softness",Range(.5,5))=2
 [Enum(Dust,0,Flame,1,Bubble,2)] _EffectType("Shape",Float)=0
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
 float4 _BaseColor;float _Intensity,_Softness,_EffectType;
 struct A{float4 p:POSITION;float4 color:COLOR;float2 uv:TEXCOORD0;};
 struct V{float4 p:SV_POSITION;float4 color:COLOR;float2 uv:TEXCOORD0;};
 V vert(A i){V o;o.p=TransformObjectToHClip(i.p.xyz);o.color=i.color*_BaseColor;o.uv=i.uv;return o;}
 half4 frag(V i):SV_Target{
 float2 p=i.uv*2-1;float r=length(p);
 float fuzz=.8+.2*sin(p.x*11+sin(p.y*7))*sin(p.y*13);
 float alpha=pow(saturate(1-r),_Softness)*fuzz*i.color.a;
 float3 color=i.color.rgb*_Intensity;
 if(_EffectType>.5 && _EffectType<1.5)
 {
     float tip=saturate(i.uv.y);
     float bend=sin(tip*5+_Time.y*3)*.13*tip;
     float width=lerp(.72,.03,tip);
     float shape=saturate(1-abs(p.x+bend)/width);
     alpha=shape*shape*smoothstep(0,.12,tip)*pow(1-tip,.7)*i.color.a;
     color=lerp(float3(1,.82,.3)*_Intensity,color,tip);
 }
 else if(_EffectType>1.5)
 {
     float rim=exp(-pow((r-.77)*15,2));
     float glint=exp(-dot(p-float2(-.28,.34),p-float2(-.28,.34))*100);
     alpha=saturate(rim*.7+glint*.9+pow(saturate(1-r),2)*.08)*i.color.a;
     color=lerp(color,float3(1,1,1)*_Intensity,glint);
 }
 return half4(color,alpha);
 }
 ENDHLSL
 }
 }
}
