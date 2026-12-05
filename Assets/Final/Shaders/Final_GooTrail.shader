Shader "Final/Fading Goo Trail"
{
 Properties {_Glow("Glow",Float)=.15}
 SubShader {
 Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent-5" "RenderType"="Transparent"}
 Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off Offset -1,-1
 Pass {
 Tags {"LightMode"="UniversalForward"}
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
 float _Glow;
 struct A{float4 p:POSITION;float4 color:COLOR;float2 uv:TEXCOORD0;};
 struct V{float4 p:SV_POSITION;float3 world:TEXCOORD0;float4 color:COLOR;float2 uv:TEXCOORD1;};
 V vert(A i){V o;o.world=TransformObjectToWorld(i.p.xyz);o.p=TransformWorldToHClip(o.world);o.color=i.color;o.uv=i.uv;return o;}
 half4 frag(V i):SV_Target{
  float edge=pow(saturate(1-abs(i.uv.y*2-1)),.45);
  float ripples=.9+.1*sin(i.uv.x*7+sin(i.uv.y*12));
  float3 view=normalize(GetWorldSpaceViewDir(i.world));Light l=GetMainLight();
  float spec=pow(saturate(dot(float3(0,1,0),normalize(view+l.direction))),48)*.12;
  float3 color=i.color.rgb*(.65+.35*saturate(l.direction.y)+_Glow)+spec;
  return half4(color,i.color.a*edge*ripples*.72);
 }
 ENDHLSL
 }
 }
}
