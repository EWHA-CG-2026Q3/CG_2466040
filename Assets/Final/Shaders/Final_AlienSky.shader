Shader "Final/Alien Violet Sky"
{
 Properties {
  _Horizon("Horizon Color",Color)=(.23,.10,.32,1)
  _Zenith("Zenith Color",Color)=(.025,.008,.085,1)
  _Nebula("Nebula Color",Color)=(.25,.08,.32,1)
 }
 SubShader {
 Tags {"Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox"}
 Cull Off ZWrite Off
 Pass {
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 float4 _Horizon,_Zenith,_Nebula;
 struct A{float4 p:POSITION;};struct V{float4 p:SV_POSITION;float3 d:TEXCOORD0;};
 V vert(A i){V o;o.p=TransformObjectToHClip(i.p.xyz);o.d=i.p.xyz;return o;}
 half4 frag(V i):SV_Target {
  float3 d=normalize(i.d);float t=saturate(d.y*.8+.15);
  float3 sky=lerp(_Horizon.rgb,_Zenith.rgb,sqrt(t));
  float w=sin(d.x*6+d.z*4+sin(d.y*10))*sin(d.z*9-d.x*5);
  sky+=_Nebula.rgb*pow(saturate(w),3)*saturate(d.y+.2)*.4;
  // 방향 공간의 격자마다 별 하나를 고정하고 시간에 따라 밝기만 바꾼다.
  float3 cell=floor(d*180),f=frac(d*180)-.5;
  float hash=frac(sin(dot(cell,float3(127.1,311.7,74.7)))*43758.5453);
  float star=pow(saturate(1-length(f.xy)*13),4)*step(.965,hash);
  float twinkle=.65+.35*sin(_Time.y*(.7+hash)+hash*100);
  sky+=float3(.72,.86,1)*star*twinkle*step(0,d.y)*2;
  return half4(sky,1);
 }
 ENDHLSL
 }
 }
}
