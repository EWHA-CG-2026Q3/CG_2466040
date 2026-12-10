Shader "Final/Alien Perimeter Veil"
{
 Properties {
 [HDR] _Mint("Mint",Color)=(.04,.8,.48,1)
 [HDR] _Violet("Violet",Color)=(.42,.07,.85,1)
 [HDR] _Cyan("Cyan",Color)=(.05,.5,.9,1)
 _Perimeter("Perimeter Metres",Float)=380
 _Opacity("Veil Opacity",Range(0,1))=.24
 _Height("Veil Height",Float)=12
 }
 SubShader {
 Tags{"RenderPipeline"="UniversalPipeline" "Queue"="Transparent-20" "RenderType"="Transparent"}
 Cull Off ZWrite Off Blend SrcAlpha One
 Pass {
 Tags{"LightMode"="UniversalForward"}
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 CBUFFER_START(UnityPerMaterial)
 float4 _Mint,_Violet,_Cyan;float _Perimeter,_Opacity,_Height;
 CBUFFER_END
 struct A{float4 p:POSITION;float2 uv:TEXCOORD0;};struct V{float4 p:SV_POSITION;float2 uv:TEXCOORD0;};
 V vert(A i)
 {
     V o;float3 p=i.p.xyz;
     p.y+=i.uv.y*i.uv.y*(sin(i.uv.x*25.13274+_Time.y*.13)*.55+sin(i.uv.x*56.54867-_Time.y*.09)*.3);
     o.p=TransformObjectToHClip(p);o.uv=i.uv;return o;
 }
 half4 frag(V i):SV_Target
 {
     float u=i.uv.x,y=i.uv.y,time=_Time.y;
     float low=exp(-y*9),top=1-smoothstep(.55,1,y);
     float vertical=pow(.5+.5*sin(u*_Perimeter*1.4+sin(y*7+time*.19)),10)*.17;
     float ribbonY=.36+.055*sin(u*31.4159+time*.1)+.025*sin(u*69.115-time*.08);
     float ribbon=exp(-pow((y-ribbonY)/.075,2))*.32;
     float crownY=.66+.06*sin(u*25.1327+time*.13);
     float crown=exp(-pow((y-crownY)/.006,2))*.085;
     float alpha=(low*.7+(vertical+ribbon)*top+crown)*_Opacity;
     float tint=.5+.5*sin(u*18.84956+time*.045);
     float3 base=lerp(_Mint.rgb,_Cyan.rgb,tint);
     float3 color=lerp(base,_Violet.rgb,smoothstep(.12,.8,y));
     return half4(color,alpha);
 }
 ENDHLSL
 }
 }
}
