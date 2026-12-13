Shader "Final/Alien Violet Sky"
{
 Properties {
  _Horizon("Horizon Color",Color)=(.055,.025,.105,1)
  _Zenith("Zenith Color",Color)=(.012,.008,.045,1)
  _Nebula("Nebula Color",Color)=(.18,.055,.25,1)
  [HDR] _AuroraMint("Aurora Lower Edge",Color)=(.08,.85,.45,1)
  [HDR] _AuroraCyan("Aurora Cyan",Color)=(.08,.55,.95,1)
  [HDR] _AuroraViolet("Aurora Upper Veil",Color)=(.5,.08,.8,1)
  _AuroraStrength("Aurora Strength",Range(0,2))=1
  _AuroraSpeed("Aurora Drift",Range(0,.3))=.035
  _AuroraTimeOffset("Aurora Phase Offset",Float)=0
 }
 SubShader {
 Tags {"Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox"}
 Cull Off ZWrite Off
 Pass {
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 float4 _Horizon,_Zenith,_Nebula,_AuroraMint,_AuroraCyan,_AuroraViolet;
 float _AuroraStrength,_AuroraSpeed,_AuroraTimeOffset;
 float _FinalIndoorStarStillness;
 struct A{float4 p:POSITION;};struct V{float4 p:SV_POSITION;float3 d:TEXCOORD0;};
 V vert(A i){V o;o.p=TransformObjectToHClip(i.p.xyz);o.d=i.p.xyz;return o;}
 float NoiseHash(float2 p){return frac(sin(dot(p,float2(127.1,311.7)))*43758.5453);}
 float Noise(float2 p)
 {
     float2 cell=floor(p),f=frac(p);f=f*f*(3-2*f);
     return lerp(lerp(NoiseHash(cell),NoiseHash(cell+float2(1,0)),f.x),lerp(NoiseHash(cell+float2(0,1)),NoiseHash(cell+1),f.x),f.y);
 }
 half4 frag(V i):SV_Target {
  float3 d=normalize(i.d);float t=saturate(d.y*.8+.15);
  float3 sky=lerp(_Horizon.rgb,_Zenith.rgb,sqrt(t));
  float w=sin(d.x*6+d.z*4+sin(d.y*10))*sin(d.z*9-d.x*5);
  sky+=_Nebula.rgb*pow(saturate(w),3)*saturate(d.y+.2)*.2;
  float azimuth=atan2(d.z,d.x),elevation=asin(clamp(d.y,-1,1)),time=(_Time.y+_AuroraTimeOffset)*_AuroraSpeed;
  if(d.y>0)
  {
      // Three curved curtains in direction space: bright lower folds and fine vertical rays.
      // Integer azimuth frequencies keep both sides of the skybox seam continuous.
      for(int band=0;band<3;band++)
      {
          float phase=band*2.1;
          float base=.115+band*.115+.075*sin(azimuth*2+phase+time)+.035*sin(azimuth*5-phase-time*.6);
          float height=elevation-base;
          float span=.20+.065*(.5+.5*sin(azimuth*3+phase));
          float vertical=smoothstep(-.012,.024,height)*exp(-max(0,height)/span*2.8);
          float shift=azimuth+height*.11+sin(height*6+time)*.015;
          float2 curtainCoord=float2(sin(shift*29+phase),cos(shift*29+phase))*3.5+time*.6;
          float fine=Noise(curtainCoord)+.35*Noise(curtainCoord*2.3+phase);
          float rays=.18+.82*pow(saturate(fine*.8),2.2);
          float fold=.55+.45*(.5+.5*sin(azimuth*7+phase+sin(azimuth*3-time)));
          float edge=exp(-pow(height/.014,2))*.24;
          float arc=.4+.6*smoothstep(-.4,.5,sin(azimuth+phase));
          float3 lower=lerp(_AuroraMint.rgb,_AuroraCyan.rgb,.5+.5*sin(azimuth*2+phase));
          float3 color=lerp(lower,_AuroraViolet.rgb,smoothstep(.02,.25,max(height,0)));
          sky+=color*(vertical*rays*fold+edge)*arc*_AuroraStrength;
      }
  }
  float3 cell=floor(d*180),f=frac(d*180)-.5;
  float hash=frac(sin(dot(cell,float3(127.1,311.7,74.7)))*43758.5453);
  float star=pow(saturate(1-length(f.xy)*13),4)*step(.965,hash);
  float twinkle=.75+.25*sin(_Time.y*(.4+hash*.4)+hash*100);
  twinkle=lerp(twinkle,.85,saturate(_FinalIndoorStarStillness));
  sky+=float3(.72,.86,1)*star*twinkle*step(0,d.y)*1.5;
  return half4(sky,1);
 }
 ENDHLSL
 }
 }
}
