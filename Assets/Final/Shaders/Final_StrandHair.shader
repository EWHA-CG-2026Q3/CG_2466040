Shader "Final/GPU Strand Hair"
{
 Properties{_RootColor("Roots",Color)=(.04,.01,.1,1) _TipColor("Tips",Color)=(.5,.12,.9,1) _Width("Fiber Width",Float)=.003}
 SubShader
 {
 Tags{"RenderPipeline"="UniversalPipeline" "Queue"="AlphaTest" "RenderType"="TransparentCutout"}
 Cull Off ZWrite On
 Pass
 {
 Tags{"LightMode"="UniversalForward"}
 HLSLPROGRAM
 #pragma target 4.5
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile _ _ADDITIONAL_LIGHTS
 #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
 StructuredBuffer<float4> _Positions;
 int _Nodes;float _Width;float4 _RootColor,_TipColor;
 struct V{float4 p:SV_POSITION;float3 world:TEXCOORD0;float3 tangent:TEXCOORD1;float2 uv:TEXCOORD2;float noise:TEXCOORD3;};
 V vert(uint vertex:SV_VertexID,uint strand:SV_InstanceID)
 {
     uint segment=vertex/6,corner=vertex%6;
     uint advance=(corner==2||corner==4||corner==5)?1:0;
     float side=(corner==1||corner==3||corner==4)?1:-1;
     uint node=segment+advance,baseIndex=strand*_Nodes;
     float3 p=_Positions[baseIndex+node].xyz;
     float3 tangent=SafeNormalize(_Positions[baseIndex+min(node+1,(uint)_Nodes-1)].xyz-_Positions[baseIndex+(node>0?node-1:0)].xyz);
     float3 view=SafeNormalize(_WorldSpaceCameraPos-p),across=SafeNormalize(cross(tangent,view));
     float t=(float)node/(_Nodes-1),width=_Width*pow(saturate(1-t),.65);
     V o;o.world=p+across*side*width;o.p=TransformWorldToHClip(o.world);o.tangent=tangent;o.uv=float2(side,t);o.noise=frac(sin(strand*12.9898)*43758.5453);return o;
 }
 float3 HairLight(Light light,float3 t,float3 v,float3 color)
 {
     float diffuse=sqrt(saturate(1-pow(dot(t,light.direction),2)));
     float th=dot(t,SafeNormalize(v+light.direction));float spec=pow(sqrt(saturate(1-th*th)),64);
     return (color*(.2+.65*diffuse)+spec*.45)*light.color*light.distanceAttenuation;
 }
 half4 frag(V i):SV_Target
 {
     float3 color=lerp(_RootColor.rgb,_TipColor.rgb,smoothstep(.15,1,i.uv.y))*(.82+.3*i.noise);
     float3 t=normalize(i.tangent),v=SafeNormalize(_WorldSpaceCameraPos-i.world);
     float edge=1-abs(i.uv.x);clip(edge-.08);
     float3 lit=SampleSH(float3(0,1,0))*color*.5+HairLight(GetMainLight(),t,v,color);
     #if defined(_ADDITIONAL_LIGHTS) || USE_CLUSTER_LIGHT_LOOP
     InputData inputData=(InputData)0;inputData.positionWS=i.world;inputData.normalizedScreenSpaceUV=GetNormalizedScreenSpaceUV(i.p);
     uint count=GetAdditionalLightsCount();LIGHT_LOOP_BEGIN(count) lit+=HairLight(GetAdditionalLight(lightIndex,i.world),t,v,color);LIGHT_LOOP_END
     #endif
     return half4(lit,1);
 }
 ENDHLSL
 }
 }
}
