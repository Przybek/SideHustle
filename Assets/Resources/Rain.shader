// Streaks wrap around the camera in the vertex stage, so one still mesh covers the whole town.
Shader "Pinebay/Rain" {
 SubShader {
 Tags { "Queue"="Transparent+10" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
 Pass {
  Blend SrcAlpha OneMinusSrcAlpha
  ZWrite Off Cull Off
  HLSLPROGRAM
  #pragma vertex vert
  #pragma fragment frag
  #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
  float _Wet;float4 _Haze;
  struct App { float4 seed:POSITION; float2 uv:TEXCOORD0; };
  struct Pixel { float4 clip:SV_POSITION; float a:TEXCOORD0; };
  Pixel vert(App v) {
    const float3 box=float3(26,15,26);
    float3 fall=float3(2.6,-19,1.1);
    float3 p=v.seed.xyz*box+fall*(1+.25*frac(v.seed.x*91.7))*_Time.y;
    float3 eye=_WorldSpaceCameraPos;
    p=eye+(frac((p-eye)/box+.5)-.5)*box;
    float3 side=normalize(cross(fall,p-eye));
    p+=normalize(fall)*(v.uv.y-.5)*.62+side*(v.uv.x-.5)*.013;
    float d=length(p-eye);
    Pixel o;o.clip=TransformWorldToHClip(p);
    o.a=saturate(d*.6-.35)*saturate(1.25-d/13)*_Wet;return o;
  }
  half4 frag(Pixel i):SV_Target { return half4(_Haze.rgb*1.35+.1,i.a*.34); }
  ENDHLSL
 }
 }
}
