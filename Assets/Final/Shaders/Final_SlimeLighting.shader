Shader "Final/Slime Wrapped Toon"
{
 Properties {
  _BaseColor("Base Color (색상)",Color)=(.65,.65,.65,1)
  _ShadowColor("Shadow Color",Color)=(.12,.12,.12,1)
  [HDR] _RimColor("Rim Color",Color)=(.8,.8,.8,1)
  _Bands("Lighting Bands",Range(2,8))=4
  _Wrap("Light Wrap",Range(0,1))=.45
  _Gloss("Wet Gloss",Range(16,160))=96
  [HDR] _EmissionColor("Emission Color",Color)=(0,0,0,1)
  _EmissionStrength("Emission Strength",Range(0,4))=0
 }
 SubShader {
 Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
 Pass {
 Tags {"LightMode"="UniversalForward"}
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile _ _ADDITIONAL_LIGHTS
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
 CBUFFER_START(UnityPerMaterial)
 float4 _BaseColor,_ShadowColor,_RimColor,_EmissionColor;float _Bands,_Wrap,_Gloss,_EmissionStrength;
 CBUFFER_END
 struct A{float4 p:POSITION;float3 n:NORMAL;};
 struct V{float4 p:SV_POSITION;float3 world:TEXCOORD0;float3 n:TEXCOORD1;};
 V vert(A i){V o;o.world=TransformObjectToWorld(i.p.xyz);o.p=TransformWorldToHClip(o.world);o.n=TransformObjectToWorldNormal(i.n);return o;}
 float3 SlimeLight(Light l,float3 n,float3 view)
 {
  float diffuse=saturate((dot(n,l.direction)+_Wrap)/(1+_Wrap));
  float bands=floor(diffuse*(_Bands-1)+.5)/max(1,_Bands-1);
  float3 toon=lerp(_ShadowColor.rgb,_BaseColor.rgb,bands);
  float gloss=pow(saturate(dot(n,normalize(l.direction+view))),_Gloss);
  return (toon+gloss*.9)*l.color*l.distanceAttenuation*l.shadowAttenuation;
 }
 half4 frag(V i):SV_Target{
  float3 n=normalize(i.n),v=normalize(GetWorldSpaceViewDir(i.world));
  float3 col=SampleSH(n)*_BaseColor.rgb*.4+SlimeLight(GetMainLight(),n,v);
  #ifdef _ADDITIONAL_LIGHTS
  uint count=GetAdditionalLightsCount();for(uint a=0;a<count;a++) col+=SlimeLight(GetAdditionalLight(a,i.world),n,v);
  #endif
  float fresnel=pow(1-saturate(dot(n,v)),3);
  // 내부 산란처럼 빛 반대쪽 가장자리도 밝히는 얇은 젤 테두리.
  float transmission=pow(saturate(dot(-GetMainLight().direction,v)),3)*fresnel;
  return half4(col+_RimColor.rgb*(fresnel*.35+transmission*.25)+_EmissionColor.rgb*_EmissionStrength*(.8+.2*sin(_Time.y*2+i.world.y*3)),1);
 }
 ENDHLSL
 }
 }
}
