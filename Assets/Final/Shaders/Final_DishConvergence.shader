Shader "Final/Dish Convergence Ring"
{
 Properties { [HDR] _Color("Ion Cyan",Color)=(.04,2.2,3,1) _Progress("Charge Progress",Range(0,1))=0 _Radius("Ring Radius",Float)=1.27 _Lift("Receiver Lift",Float)=0 _Visibility("Visibility",Range(0,1))=0 }
 SubShader
 {
 Tags{"RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent+20"}
 Blend SrcAlpha One ZWrite Off Cull Off Offset -1,-1
 Pass
 {
 Tags{"LightMode"="UniversalForward"}
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 CBUFFER_START(UnityPerMaterial)
 float4 _Color;float _Progress,_Radius,_Lift,_Visibility;
 CBUFFER_END
 struct A{float4 p:POSITION;};struct V{float4 p:SV_POSITION;float2 radial:TEXCOORD0;};
 V vert(A i){V o;float3 p=i.p.xyz;p.y+=_Lift;o.p=TransformObjectToHClip(p);o.radial=i.p.xz;return o;}
 half4 frag(V i):SV_Target
 {
     float r=length(i.radial),d=abs(r-_Radius),width=lerp(.028,.014,_Progress);
     float aa=max(fwidth(d),.0015);
     float core=1-smoothstep(width-aa,width+aa,d);
     float halo=exp(-d*d/max(width*width*9,.00001))*.24;
     float echoD=abs(r-(_Radius+.095));
     float echo=(1-smoothstep(.009,.017,echoD))*.24*saturate((1.27-r)*12)*(1-_Progress);
     float alpha=saturate(core+halo+echo)*_Visibility;
     return half4(_Color.rgb,alpha);
 }
 ENDHLSL
 }
 }
}
