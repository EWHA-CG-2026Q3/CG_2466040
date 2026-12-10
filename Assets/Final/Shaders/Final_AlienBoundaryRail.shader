Shader "Final/Alien Perimeter Rail"
{
 Properties{[HDR] _Color("Energy",Color)=(.08,1.1,.85,1)}
 SubShader
 {
 Tags{"RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent"}
 Blend SrcAlpha One ZWrite Off Cull Off
 Pass
 {
 Tags{"LightMode"="UniversalForward"}
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 float4 _Color;
 struct A{float4 p:POSITION;float2 uv:TEXCOORD0;};struct V{float4 p:SV_POSITION;float2 uv:TEXCOORD0;};
 V vert(A i){V o;o.p=TransformObjectToHClip(i.p.xyz);o.uv=i.uv;return o;}
 half4 frag(V i):SV_Target
 {
     float edge=pow(saturate(1-abs(i.uv.y*2-1)),2);
     float flow=pow(.5+.5*sin(i.uv.x*6.283185*24-_Time.y*.55),10);
     return half4(lerp(_Color.rgb,float3(.75,.15,1.2),.5+.5*sin(i.uv.x*25.1327)),edge*(.45+.55*flow));
 }
 ENDHLSL
 }
 }
}
