Shader "Final/Slime Wrapped Toon"
{
 Properties {
  _Opacity("Gel Opacity",Range(.15,1))=1
  [Enum(None,0,Dots,1,Leopard,2,Stripes,3,Hearts,4,Stars,5,Alien,6)] _Pattern("Markings",Float)=0
  _PatternScale("Marking Scale",Float)=5
  _PatternSeed("Marking Offset",Float)=0
  _PatternColor("Marking Ink",Color)=(.1,.03,.25,.7)
  [HideInInspector] _SrcBlend("Src",Float)=1
  [HideInInspector] _DstBlend("Dst",Float)=0
  [HideInInspector] _ZWrite("Depth",Float)=1

  _BaseColor("Base Color (색상)",Color)=(.65,.65,.65,1)
  _ShadowColor("Shadow Color",Color)=(.12,.12,.12,1)
  [HDR] _RimColor("Rim Color",Color)=(.8,.8,.8,1)
  _Bands("Lighting Bands",Range(2,8))=4
  _BandSoftness("Soft Gel Shading",Range(0,1))=.92
  _Wrap("Light Wrap",Range(0,1))=.45
  _Gloss("Wet Gloss",Range(16,160))=96
  [HDR] _EmissionColor("Emission Color",Color)=(0,0,0,1)
  _EmissionStrength("Emission Strength",Range(0,4))=0
 }
 SubShader {
 Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
 Blend [_SrcBlend] [_DstBlend]
 ZWrite [_ZWrite]
 Pass {
 Tags {"LightMode"="UniversalForward"}
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile _ _ADDITIONAL_LIGHTS
 #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
 #include "Final_SlimePatterns.hlsl"
 CBUFFER_START(UnityPerMaterial)
 float _Opacity,_Pattern,_PatternScale,_PatternSeed;float4 _PatternColor;
 float4 _BaseColor,_ShadowColor,_RimColor,_EmissionColor;float _Bands,_Wrap,_Gloss,_EmissionStrength,_BandSoftness;
 CBUFFER_END
 struct A{float4 p:POSITION;float3 n:NORMAL;};
 struct V{float4 p:SV_POSITION;float3 world:TEXCOORD0;float3 n:TEXCOORD1;float3 local:TEXCOORD2;};
 V vert(A i){V o;o.local=i.p.xyz;o.world=TransformObjectToWorld(i.p.xyz);o.p=TransformWorldToHClip(o.world);o.n=TransformObjectToWorldNormal(i.n);return o;}
 float3 SlimeLight(Light l,float3 n,float3 view,float3 gel)
 {
  float diffuse=saturate((dot(n,l.direction)+_Wrap)/(1+_Wrap));
  float bands=floor(diffuse*(_Bands-1)+.5)/max(1,_Bands-1);
  float shade=lerp(bands,smoothstep(0,1,diffuse),_BandSoftness);
  float3 toon=lerp(_ShadowColor.rgb,gel,shade);
  float ndh=saturate(dot(n,SafeNormalize(l.direction+view)));
  float gloss=pow(ndh,_Gloss*1.8)*.65+pow(ndh,18)*.13;
  return (toon+gloss)*l.color*l.distanceAttenuation*l.shadowAttenuation;
 }
 half4 frag(V i):SV_Target{
  float3 gel=SlimeMarkings(_BaseColor.rgb,i.local,_Pattern,_PatternScale,_PatternSeed,_PatternColor);
  float3 n=normalize(i.n),v=normalize(GetWorldSpaceViewDir(i.world));
  float3 col=SampleSH(n)*gel*.4+SlimeLight(GetMainLight(),n,v,gel);
  #if defined(_ADDITIONAL_LIGHTS) || USE_CLUSTER_LIGHT_LOOP
  InputData inputData=(InputData)0;inputData.positionWS=i.world;inputData.normalizedScreenSpaceUV=GetNormalizedScreenSpaceUV(i.p);
  uint count=GetAdditionalLightsCount();LIGHT_LOOP_BEGIN(count) col+=SlimeLight(GetAdditionalLight(lightIndex,i.world),n,v,gel);LIGHT_LOOP_END
  #endif
  float fresnel=pow(1-saturate(dot(n,v)),3);
  float3 clearcoat=GlossyEnvironmentReflection(reflect(-v,n),.18,1)*(.035+.2*fresnel);
  // 내부 산란처럼 빛 반대쪽 가장자리도 밝히는 얇은 젤 테두리.
  float transmission=pow(saturate(dot(-GetMainLight().direction,v)),3)*fresnel;
  return half4(col+clearcoat+_RimColor.rgb*(fresnel*.16+transmission*.2)+_EmissionColor.rgb*_EmissionStrength*(.8+.2*sin(_Time.y*2+i.world.y*3)),_Opacity);
 }
 ENDHLSL
 }
 }
}
