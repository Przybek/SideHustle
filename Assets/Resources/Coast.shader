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
  float _Sun,_Wet;
  float4 _Haze,_Zenith,_SunGlow,_SunDir;
  struct Pixel {float4 clip:SV_POSITION;float3 dir:TEXCOORD0;};
  Pixel vert(float4 p:POSITION){Pixel o;o.clip=TransformObjectToHClip(p.xyz);o.dir=p.xyz;return o;}
  float hash21(float2 p){float3 s=frac(p.xyx*float3(.1031,.103,.0973));s+=dot(s,s.yzx+33.33);return frac((s.x+s.y)*s.z);}
  float soft(float2 p){
    float2 i=floor(p),f=frac(p);f=f*f*(3-2*f);
    return lerp(lerp(hash21(i),hash21(i+float2(1,0)),f.x),lerp(hash21(i+float2(0,1)),hash21(i+1),f.x),f.y);
  }
  float4 frag(Pixel i):SV_Target {
   float3 d=normalize(i.dir);
   float h=saturate(d.y);
   float3 col=lerp(_Haze.rgb,_Zenith.rgb,1-exp(-h*3.1));
   // Broad glow round the sun and a small disc that never burns out to white.
   float s=saturate(dot(d,_SunDir.xyz));
   col+=_SunGlow.rgb*(pow(s,7)*.3+pow(s,60)*.35)*(1-_Wet*.9)*_Sun;
   col=lerp(col,_SunGlow.rgb*1.6+.45,smoothstep(.9994,.9997,s)*saturate(_Sun*2)*(1-_Wet));
   float2 p=d.xz/(d.y+.16);
   float drift=_Time.y*.006;
   float cloud=soft(p*1.1+drift)*.55+soft(p*2.6-drift)*.3+soft(p*6.1+4)*.15;
   float cover=smoothstep(.56-.42*_Wet,.78-.3*_Wet,cloud)*smoothstep(.01,.2,d.y);
   float3 body=lerp(_Zenith.rgb,_Haze.rgb*1.12,.72+.4*(cloud-.5));
   col=lerp(col,lerp(body,_Haze.rgb*(.55+.75*cloud),_Wet),cover*(.62+.3*_Wet));
   // One round star per lucky cell on a shell, so they never smear into dashes near the horizon.
   float3 k=d*80,c=floor(k)+.5;float n=frac(sin(dot(c,float3(12.99,78.23,37.72)))*43758.5);
   float stars=step(.984,n)*step(abs(length(c)-80),.38)*smoothstep(.2,.05,length(k-c*80/length(c)))*(.5+2*frac(n*917));
   col+=stars*.4*pow(h,.64)*(1-_Sun)*(1-cover)*(1-_Wet);
   return float4(col,1);
  }
  ENDHLSL
 }
 }
}
