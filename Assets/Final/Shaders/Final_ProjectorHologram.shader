Shader "Final/Projector Hologram"
{
 Properties {
  [HDR] _Color("Hologram Color",Color)=(.12,1.7,1.9,1)
  _Opacity("Opacity",Range(0,1))=.32
  _Brightness("Light Brightness",Range(0,4))=1
  _ScanDensity("Scan Lines",Float)=40
  _Beam("Projection Cone",Range(0,1))=0
 }
 SubShader {
  Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent+20" "RenderType"="Transparent"}
  Blend SrcAlpha One
  ZWrite Off Cull Off
  Pass {
   Tags {"LightMode"="UniversalForward"}
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile _ _ADDITIONAL_LIGHTS
   #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
   CBUFFER_START(UnityPerMaterial)
    float4 _Color;float _Opacity,_Brightness,_ScanDensity,_Beam;
   CBUFFER_END
   struct A {float4 p:POSITION;float3 n:NORMAL;float2 uv:TEXCOORD0;};
   struct V {float4 p:SV_POSITION;float3 w:TEXCOORD0;float3 n:TEXCOORD1;float2 uv:TEXCOORD2;};
   V vert(A i){V o;o.w=TransformObjectToWorld(i.p.xyz);o.p=TransformWorldToHClip(o.w);o.n=TransformObjectToWorldNormal(i.n);o.uv=i.uv;return o;}
   float3 HologramLight(Light light,float3 n,float3 v)
   {
    // 어두운 면을 부드럽게 채우고 관람자 쪽 테두리에는 역광을 더한다.
    float softDiffuse=pow(saturate(dot(n,light.direction)*.5+.5),1.4);
    float edge=pow(1-saturate(abs(dot(n,v))),1.6);
    float backlight=saturate(dot(-light.direction,v))*edge;
    return light.color*(softDiffuse*.18+backlight*.16)*light.distanceAttenuation*light.shadowAttenuation;
   }
   half4 frag(V i):SV_Target {
    float facing=abs(dot(normalize(i.n),normalize(GetWorldSpaceViewDir(i.w))));
    float rim=pow(1-saturate(facing),1.6);
    float scan=smoothstep(.35,.8,.5+.5*sin(i.uv.y*_ScanDensity*6.2831853-_Time.y*2.2));
    float headAlpha=(.12+.6*rim+.28*scan)*_Opacity;
    float rays=pow(saturate(.5+.5*sin(i.uv.x*6.2831853*36-_Time.y*.4)),12);
    float ends=smoothstep(0,.025,i.uv.y)*(1-.35*smoothstep(.7,1,i.uv.y));
    float coneAlpha=(.22+rays*.4+scan*.12)*ends*_Opacity;
    float3 n=normalize(i.n),v=normalize(GetWorldSpaceViewDir(i.w));
    float3 illumination=.86+HologramLight(GetMainLight(),n,v);
    #if defined(_ADDITIONAL_LIGHTS) || USE_CLUSTER_LIGHT_LOOP
    InputData inputData=(InputData)0;inputData.positionWS=i.w;inputData.normalizedScreenSpaceUV=GetNormalizedScreenSpaceUV(i.p);
    uint count=GetAdditionalLightsCount();LIGHT_LOOP_BEGIN(count) illumination+=HologramLight(GetAdditionalLight(lightIndex,i.w),n,v);LIGHT_LOOP_END
    #endif
    // 발광을 유지하면서 빛의 방향·색과 테두리 역광을 투영면에 반영한다.
    float3 color=_Color.rgb*_Brightness*lerp(illumination,1,_Beam);
    return half4(color,lerp(headAlpha,coneAlpha,_Beam));
   }
   ENDHLSL
  }
 }
}
