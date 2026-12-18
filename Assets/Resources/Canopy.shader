Shader "Pinebay/Canopy"{
 Properties{_BaseMap("Leaves",2D)="white"{}}
 SubShader{
 Tags{"RenderPipeline"="UniversalPipeline" "RenderType"="TransparentCutout" "Queue"="AlphaTest"}
 Cull Off
 HLSLINCLUDE
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
 TEXTURE2D(_BaseMap);SAMPLER(sampler_BaseMap);
 float _CityDay;
 struct V{float4 p:POSITION;float2 uv:TEXCOORD0;float3 n:NORMAL;};
 struct F{float4 p:SV_POSITION;float2 uv:TEXCOORD0;float3 world:TEXCOORD1;float3 n:TEXCOORD2;};
 F vert(V a){
    F o;o.world=TransformObjectToWorld(a.p.xyz);
    o.world.x+=sin(_Time.y*1.6+o.world.x*.63+o.world.z*.41)*saturate(a.p.y*.23)*.043;
    o.p=TransformWorldToHClip(o.world);o.uv=a.uv;o.n=TransformObjectToWorldNormal(a.n);
    return o;
 }
 half4 frag(F i):SV_Target{
    half4 leaf=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv);
    clip(leaf.a-.4);
    Light l=GetMainLight();
    float diffuse=abs(dot(i.n,l.direction));
    half3 tint=leaf.rgb*(.18+_CityDay*.46+l.color*diffuse*.66);
    float fog=saturate((length(_WorldSpaceCameraPos-i.world)-22)/330);
    return half4(lerp(tint,unity_FogColor.rgb,fog*(.73+.27*fog)),1);
 }
 ENDHLSL
 Pass {
 Tags{"LightMode"="UniversalForward"}
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 ENDHLSL
 }
 Pass {
 Tags{"LightMode"="ShadowCaster"}
 ColorMask 0
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 ENDHLSL
 }
 }
}
