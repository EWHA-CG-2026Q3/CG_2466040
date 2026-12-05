Shader "Final/Abduction Beam"
{
 Properties {
  [HDR] _BaseColor("Beam Color",Color)=(.2,.9,.7,1)
  _Intensity("Intensity",Range(0,3))=.65
  _Speed("Flow Speed",Range(0,3))=.6
 }
 SubShader {
  Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent"}
  Blend SrcAlpha One
  ZWrite Off Cull Off
  Pass {
   Tags {"LightMode"="UniversalForward"}
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   CBUFFER_START(UnityPerMaterial)
   float4 _BaseColor;float _Intensity,_Speed;
   CBUFFER_END
   struct A{float4 p:POSITION;float3 n:NORMAL;float2 uv:TEXCOORD0;};
   struct V{float4 p:SV_POSITION;float3 world:TEXCOORD0;float3 n:TEXCOORD1;float2 uv:TEXCOORD2;};
   V vert(A i){V o;o.world=TransformObjectToWorld(i.p.xyz);o.p=TransformWorldToHClip(o.world);o.n=TransformObjectToWorldNormal(i.n);o.uv=i.uv;return o;}
   half4 frag(V i):SV_Target {
    float3 view=normalize(GetWorldSpaceViewDir(i.world));
    float soft=pow(saturate(abs(dot(normalize(i.n),view))),.65);
    float streams=pow(saturate(sin(i.uv.x*94.2478+i.uv.y*4-_Time.y*_Speed)),14);
    float rings=pow(saturate(sin(i.uv.y*55-_Time.y*_Speed*4)),24);
    float endFade=smoothstep(0,.07,i.uv.y)*(1-smoothstep(.96,1,i.uv.y));
    float alpha=soft*endFade*(.1+streams*.09+rings*.045)*_Intensity;
    return half4(_BaseColor.rgb,alpha);
   }
   ENDHLSL
  }
 }
}
