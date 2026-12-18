Shader "Pinebay/Sky" {
 Properties { _Sun ("Daylight", Float)=1 }
 SubShader {
 Tags {"Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" "RenderPipeline"="UniversalPipeline"}
 Pass {
  Cull Off ZWrite Off
  HLSLPROGRAM
  #pragma vertex vert
  #pragma fragment frag
  #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
  float _Sun;
  struct Pixel {float4 clip:SV_POSITION;float3 dir:TEXCOORD0;};
  Pixel vert(float4 p:POSITION){Pixel o;o.clip=TransformObjectToHClip(p.xyz);o.dir=p.xyz;return o;}
  float4 frag(Pixel i):SV_Target {
   float3 d=normalize(i.dir);
   float h=pow(saturate(d.y*1.72),.64);
   float3 day=lerp(float3(.91,.83,.62),float3(.042,.41,.83),h);
   float3 night=lerp(float3(.052,.098,.16),float3(.004,.012,.048),h);
   float stars=step(.998,frac(sin(dot(floor(d.xy*270+d.z*65),float2(88.15,65.11)))*49854.5));
   return float4(lerp(night+stars*.4*h,day,_Sun),1);
  }
  ENDHLSL
 }
 }
}
