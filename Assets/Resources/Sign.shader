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
  struct Pixel { float4 clip:SV_POSITION; float2 uv:TEXCOORD0; half4 color:COLOR; };
  TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
  Pixel vert(App v) { Pixel o; o.clip=TransformObjectToHClip(v.position.xyz); o.uv=v.uv;o.color=v.color;return o; }
  half4 frag(Pixel i):SV_Target {return half4(i.color.rgb,i.color.a*SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv).a);}
  ENDHLSL
 }
 }
}
