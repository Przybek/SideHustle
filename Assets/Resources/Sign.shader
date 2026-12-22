Shader "Pinebay/ShopLetters" {
 Properties { _MainTex ("Font", 2D) = "white" {} }
 SubShader {
 Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
 Pass {
  Blend SrcAlpha OneMinusSrcAlpha
  ZWrite Off ZTest LEqual Cull Back
  HLSLPROGRAM
  #pragma vertex vert
  #pragma fragment frag
  #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
  struct App { float4 position:POSITION; float2 uv:TEXCOORD0; half4 color:COLOR; };
  struct Pixel { float4 clip:SV_POSITION; float2 uv:TEXCOORD0; half4 color:COLOR; float3 world:TEXCOORD1; };
  TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
  float _CityDay,_Power;float4 _Haze;float _HazeStart;
  Pixel vert(App v) { Pixel o; o.world=TransformObjectToWorld(v.position.xyz);o.clip=TransformWorldToHClip(o.world); o.uv=v.uv;o.color=v.color;return o; }
  half4 frag(Pixel i):SV_Target {
    float dist=length(_WorldSpaceCameraPos-i.world);
    float fog=_Haze.w>0?max(1-exp(-pow(max(dist-_HazeStart,0)/_Haze.w,1.35)),smoothstep(330,425,dist)):0;
    // Painted in daylight, lit from the inside after dark, unreadable in a blackout.
    float3 c=i.color.rgb*lerp(lerp(.09,.92,_Power),.86,_CityDay);
    return half4(lerp(c,_Haze.rgb,fog),i.color.a*SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv).a);
  }
  ENDHLSL
 }
 }
}
