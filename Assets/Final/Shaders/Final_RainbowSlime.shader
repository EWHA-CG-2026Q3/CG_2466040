Shader "Final/Rainbow Slime"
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

  _BaseColor("Tint",Color)=(1,1,1,1)
  _Speed("Rainbow Flow Speed",Range(0,1))=.13
  _Scale("Rainbow Bands",Range(.1,4))=.8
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
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
 #include "Final_SlimePatterns.hlsl"
 CBUFFER_START(UnityPerMaterial)
 float _Opacity,_Pattern,_PatternScale,_PatternSeed;float4 _PatternColor;
 float4 _BaseColor;float _Speed,_Scale;
 CBUFFER_END
 struct A{float4 p:POSITION;float3 n:NORMAL;};struct V{float4 p:SV_POSITION;float3 w:TEXCOORD0;float3 n:TEXCOORD1;float3 local:TEXCOORD2;};
 V vert(A i){V o;o.w=TransformObjectToWorld(i.p.xyz);o.p=TransformWorldToHClip(o.w);o.n=TransformObjectToWorldNormal(i.n);o.local=i.p.xyz;return o;}
 float3 Hue(float h){return saturate(abs(frac(h+float3(0,2.0/3,1.0/3))*6-3)-1);}
 half4 frag(V i):SV_Target{
  float3 n=normalize(i.n),view=normalize(GetWorldSpaceViewDir(i.w));Light l=GetMainLight();
  float hue=frac(_Time.y*_Speed+i.local.y*_Scale+sin(i.local.x*3)*.09);
  float3 base=lerp(float3(1,1,1),Hue(hue),.8)*_BaseColor.rgb;
  base=SlimeMarkings(base,i.local,_Pattern,_PatternScale,_PatternSeed,_PatternColor);
  float lambert=saturate(dot(n,l.direction)*.5+.5);
  float ndh=saturate(dot(n,SafeNormalize(view+l.direction)));
  float glossy=pow(ndh,172)*.7+pow(ndh,18)*.14;
  float rim=pow(1-saturate(dot(n,view)),3);
  float3 clearcoat=GlossyEnvironmentReflection(reflect(-view,n),.2,1)*(.035+.2*rim);
  return half4(clearcoat+base*(.25+lambert*.75)*l.color+SampleSH(n)*base*.4+glossy*l.color+rim*base*.16,_Opacity);
 }
 ENDHLSL
 }
 }
}
