Shader "Final/Crystal HalfLambert Rim"
{
 Properties {
  _BaseColor("Base Color (색상)",Color)=(.65,.65,.65,1)
  _BaseMap("Base Map",2D)="white"{}
  [Normal] _BumpMap("Normal Map",2D)="bump"{}
  _OcclusionMap("Occlusion Map",2D)="white"{}
  _BumpScale("Normal Strength",Range(0,2))=.65
  [HDR] _EmissionColor("Emission Color",Color)=(.7,.7,.7,1)
  _GlowStrength("Glow Strength",Range(0,4))=.6
  _Shininess("Shininess",Range(8,128))=64
  _RimPower("Rim Power",Range(1,8))=3
 }
 SubShader {
  Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
  Pass {
   Tags {"LightMode"="UniversalForward"}
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile _ _ADDITIONAL_LIGHTS
   #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
   TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
   TEXTURE2D(_BumpMap); SAMPLER(sampler_BumpMap);
   TEXTURE2D(_OcclusionMap); SAMPLER(sampler_OcclusionMap);
   CBUFFER_START(UnityPerMaterial)
    float4 _BaseColor,_BaseMap_ST,_EmissionColor; float _BumpScale,_GlowStrength,_Shininess,_RimPower;
   CBUFFER_END
   struct A {float4 p:POSITION;float3 n:NORMAL;float4 t:TANGENT;float2 uv:TEXCOORD0;};
   struct V {float4 p:SV_POSITION;float3 world:TEXCOORD0;float3 n:TEXCOORD1;float4 t:TEXCOORD2;float2 uv:TEXCOORD3;};
   V vert(A i) {V o;o.world=TransformObjectToWorld(i.p.xyz);o.p=TransformWorldToHClip(o.world);o.n=TransformObjectToWorldNormal(i.n);o.t=float4(TransformObjectToWorldDir(i.t.xyz),i.t.w*GetOddNegativeScale());o.uv=TRANSFORM_TEX(i.uv,_BaseMap);return o;}
   float3 CalculateLight(Light light,float3 n,float3 view,float3 base)
   {
    float diffuse=pow(saturate(dot(n,light.direction)*.5+.5),2);
    float spec=pow(saturate(dot(n,normalize(light.direction+view))),_Shininess);
    return (base*diffuse+spec*.65)*light.color*light.distanceAttenuation*light.shadowAttenuation;
   }
   half4 frag(V i):SV_Target {
    float3 n=normalize(i.n),t=normalize(i.t.xyz);float3 b=cross(n,t)*i.t.w;
    float3 normalTS=UnpackNormalScale(SAMPLE_TEXTURE2D(_BumpMap,sampler_BumpMap,i.uv),_BumpScale);
    n=normalize(t*normalTS.x+b*normalTS.y+n*normalTS.z);
    float3 view=normalize(GetWorldSpaceViewDir(i.world));
    float3 base=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv).rgb*_BaseColor.rgb;
    float ao=SAMPLE_TEXTURE2D(_OcclusionMap,sampler_OcclusionMap,i.uv).g;
    float3 col=SampleSH(n)*base*ao+CalculateLight(GetMainLight(),n,view,base);
    #if defined(_ADDITIONAL_LIGHTS) || USE_CLUSTER_LIGHT_LOOP
    InputData inputData=(InputData)0;inputData.positionWS=i.world;inputData.normalizedScreenSpaceUV=GetNormalizedScreenSpaceUV(i.p);
    uint count=GetAdditionalLightsCount();LIGHT_LOOP_BEGIN(count) col+=CalculateLight(GetAdditionalLight(lightIndex,i.world),n,view,base);LIGHT_LOOP_END
    #endif
    float rim=pow(1-saturate(dot(n,view)),_RimPower);
    float pulse=.85+.15*sin(_Time.y*1.4+i.world.y*5);
    return half4(col+_EmissionColor.rgb*_GlowStrength*(.2+rim)*pulse,1);
   }
   ENDHLSL
  }
 }
}
