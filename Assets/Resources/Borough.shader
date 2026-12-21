Shader "Pinebay/Street" {
 SubShader {
 Tags{"RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry"}
 Pass {
 Tags {"LightMode"="UniversalForward"}
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
 #pragma multi_compile_fragment _ _SHADOWS_SOFT
 #pragma multi_compile_fog
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
 struct InData{float4 p:POSITION;float3 n:NORMAL;float4 c:COLOR;float2 uv:TEXCOORD0;};
 struct OutData{float4 p:SV_POSITION;float3 w:TEXCOORD0;half3 n:TEXCOORD1;half4 c:COLOR;float3 data:TEXCOORD2;};
 float _CityDay;
 TEXTURE2D(_PinebayRoad);
 SAMPLER(sampler_PinebayRoad);
 OutData vert(InData a){
    OutData o;
    o.w=TransformObjectToWorld(a.p.xyz);
    o.p=TransformWorldToHClip(o.w);
    o.n=TransformObjectToWorldNormal(a.n);
    o.c=a.c;
    o.data=float3(a.uv,ComputeFogFactor(o.p.z));
    return o;
 }
 float hash21(float2 p){float3 s=frac(p.xyx*float3(.1031,.103,.0973));s+=dot(s,s.yzx+33.33);return frac((s.x+s.y)*s.z);}
 half4 frag(OutData i):SV_Target {
    float3 n=normalize(i.n);
    float3 view=normalize(_WorldSpaceCameraPos-i.w);
    float2 wall=float2(abs(n.z)>.5?i.w.x:i.w.z,i.w.y);
    float dist=length(_WorldSpaceCameraPos-i.w);
    float kind=round(i.data.x);
    float3 albedo=i.c.rgb*i.c.rgb;
    float3 emit=0;
    float grain=hash21(floor(i.w.xz*21)+floor(i.w.y*21));
    if(kind==1 && abs(n.y)<.1){
        float2 t=wall*float2(2.95,7.3);
        t.x+=.5*floor(t.y);
        float2 u=abs(frac(t)-.5);
        float mortar=smoothstep(.435,.49,max(u.x*.96,u.y));
        float w=saturate(1-dist/54);
        albedo*=1+w*(hash21(floor(t))-.5)*.24;
        albedo=lerp(albedo,half3(.56,.46,.39),mortar*w*.21);
    }else if(kind==2){
        float v=saturate(.25-view.y*.83);
        float glint=frac((wall.x+wall.y*.56)*.163);
        v+=.16*smoothstep(.55,.65,glint)*(1-smoothstep(.69,.75,glint));
        float r=hash21(floor(wall*float2(.42,.31)));
        albedo=lerp(albedo,float3(.34,.58,.68),v*.51);
        emit=lerp(float3(.018,.035,.057),float3(.95,.50,.16),step(.64,r)*(1-_CityDay));
    }else if(kind==3){
        float2 samplePt=i.w.xz*.84;
        float2 edge=abs(frac(samplePt)-.5);
        float seam=smoothstep(.486,.499,max(edge.x,edge.y));
        albedo*=1+(hash21(floor(samplePt))-.5)*.11-seam*.29*saturate(1-dist/65);
    }else if(kind==4){
        albedo*=.93+(.15*grain+.07*hash21(floor(i.w.xz*2.7))-.11)*saturate(1-dist/65);
    }else if(kind==7){
        float2 uv=(i.w.xz+float2(420,620))/float2(1600,1280);
        half3 mask=SAMPLE_TEXTURE2D(_PinebayRoad,sampler_PinebayRoad,uv).rgb;
        float3 pave=float3(.094,.091,.125)*(.95+grain*.14);
        float fade=saturate((dist-12)/100);
        float lane=smoothstep(.918-.42*fade,.967-.28*fade,mask.g);
        float verge=smoothstep(.07,.44,mask.r)*(1-smoothstep(.44,.55,mask.r));
        albedo*=1+(.085*(grain-.5)+.07*(hash21(floor(i.w.xz*1.6))-.5))*saturate(1-dist/85);
        albedo=lerp(albedo,half3(.34,.28,.18),verge*.6);
        pave=lerp(pave,float3(.92,.62,.22),lane);
        albedo=lerp(albedo,half3(.57,.48,.37),mask.b);
        albedo=lerp(albedo,pave,smoothstep(.44,.56,mask.r));
    }else if(kind==5){
        emit=albedo*(1.9-_CityDay*1.56);
    }else if(kind==6){
        float2 f=abs(frac(wall/float2(2.45,3.2))-.5);
        float lit=step(.73,hash21(floor(wall/float2(2.45,3.2))));
        if(f.x<.34&&f.y<.31){
          albedo=float3(.065,.14,.21)+saturate(-view.y)*float3(.12,.19,.24);
          emit=(1-_CityDay)*lit*float3(1,.64,.32);
        }
    }
    Light l=GetMainLight(TransformWorldToShadowCoord(i.w));
    float nd=saturate(dot(n,l.direction));
    half3 ambient=lerp(half3(.12,.14,.17),half3(.39,.46,.57),_CityDay)*(.83+.25*n.y);
    float ao=lerp(.72,1,saturate(i.w.y*.68+.2+abs(n.y)*.8));
    half3 col=albedo*(ambient*ao+l.color*nd*l.shadowAttenuation*.81)+emit;
    float fog=saturate((dist-22)/330);
    return half4(lerp(col,unity_FogColor.rgb,fog*(.73+.27*fog)),1);
 }
 ENDHLSL
 }
 UsePass "Universal Render Pipeline/Lit/ShadowCaster"
 UsePass "Universal Render Pipeline/Lit/DepthOnly"
 }
}
