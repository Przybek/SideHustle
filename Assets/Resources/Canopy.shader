Shader "Pinebay/Canopy"{
 Properties{_BaseMap("Leaves",2D)="white"{}}
 SubShader{
 Tags{"RenderPipeline"="UniversalPipeline" "RenderType"="TransparentCutout" "Queue"="AlphaTest"}
 Cull Off
 HLSLINCLUDE
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
 TEXTURE2D(_BaseMap);SAMPLER(sampler_BaseMap);
 float4 _Haze,_SkyLight,_GroundLight;float _HazeStart;
 struct V{float4 p:POSITION;float2 uv:TEXCOORD0;float3 n:NORMAL;UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct F{float4 p:SV_POSITION;float2 uv:TEXCOORD0;float3 world:TEXCOORD1;float3 n:TEXCOORD2;nointerpolation float hue:TEXCOORD3;};
 F vert(V a){
    UNITY_SETUP_INSTANCE_ID(a);
    F o;o.world=TransformObjectToWorld(a.p.xyz);
    o.world.x+=sin(_Time.y*1.6+o.world.x*.63+o.world.z*.41)*saturate(a.p.y*.23)*.043;
    o.p=TransformWorldToHClip(o.world);o.uv=a.uv;o.n=TransformObjectToWorldNormal(a.n);
    float3 at=TransformObjectToWorld(float3(0,0,0));
    o.hue=frac(sin(dot(at.xz,float2(12.99,78.23)))*4375.5);
    return o;
 }
 half4 frag(F i):SV_Target{
    half4 leaf=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv);
    clip(leaf.a-.4);
    Light l=GetMainLight();
    float diffuse=abs(dot(i.n,l.direction));
    // The source textures are lime green. Pull them towards the olive of the rest of the undergrowth.
    float3 c=lerp(dot(leaf.rgb,float3(.3,.59,.11)).xxx,leaf.rgb,.62)*lerp(float3(.52,.6,.42),float3(.78,.68,.46),i.hue);
    float3 col=c*((_Haze.w>0?lerp(_GroundLight.rgb,_SkyLight.rgb,.7):.26)+l.color*diffuse*.62);
    col=1-exp(-col*1.5);
    float dist=length(_WorldSpaceCameraPos-i.world);
    float fog=_Haze.w>0?max(1-exp(-pow(max(dist-_HazeStart,0)/_Haze.w,1.35)),smoothstep(330,425,dist)):0;
    return half4(lerp(col,_Haze.rgb,fog),1);
 }
 ENDHLSL
 Pass {
 Tags{"LightMode"="UniversalForward"}
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DOTS.hlsl"
 ENDHLSL
 }
 Pass {
 Tags{"LightMode"="ShadowCaster"}
 ColorMask 0
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DOTS.hlsl"
 ENDHLSL
 }
 }
}
