Shader "Pinebay/Puff" {
 Properties { _Glow ("Glow", Float) = 0 }
 SubShader {
 Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
 Pass {
  Blend SrcAlpha OneMinusSrcAlpha
  ZWrite Off Cull Off
  HLSLPROGRAM
  #pragma vertex vert
  #pragma fragment frag
  #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
  struct App { float4 position:POSITION; float2 uv:TEXCOORD0; half4 color:COLOR; };
  struct Pixel { float4 clip:SV_POSITION; float2 uv:TEXCOORD0; half4 color:COLOR; };
  float _Glow,_CityDay;
  Pixel vert(App v) { Pixel o; o.clip=TransformObjectToHClip(v.position.xyz); o.uv=v.uv;o.color=v.color;return o; }
  // Flat, chunky octagons match the faceted props.
  half4 frag(Pixel i):SV_Target {
    float2 p=abs(i.uv-.5)*2;
    float edge=max(max(p.x,p.y),(p.x+p.y)*.7071);
    clip(.92-edge);
    half3 c=i.color.rgb*i.color.rgb;
    c*=lerp(lerp(.42,1,_CityDay),1.8,_Glow);
    return half4(c,i.color.a);
  }
  ENDHLSL
 }
 }
}
