// Grass blades. A vertex holds the foot of its blade, the normal holds the way from the foot to that corner, so the blade can
// shrink, widen and lean here without any geometry stage. UV.x is 1 at the tip, UV.y a random number per blade. The colour of
// the soil comes baked in the mesh. Light, one shadow sample and haze are worked out per vertex: a pixel only copies a colour.
Shader "Pinebay/Meadow" {
 SubShader {
 Tags{"RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry+20"}
 Pass {
 Tags{"LightMode"="UniversalForward"}
 Cull Off
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
 float _CityDay,_Wet,_HazeStart,_LampCount;
 float4 _Haze,_SkyLight,_GroundLight,_Lamps[16];
 struct App{float4 p:POSITION;float3 off:NORMAL;float4 c:COLOR;float2 uv:TEXCOORD0;};
 struct Pixel{float4 p:SV_POSITION;half3 c:TEXCOORD0;};
 float3 Grade(float3 c){
    c=1-exp(-c*1.5);
    float3 s=sqrt(c);s=lerp(s,s*s*(3-2*s),.58);c=s*s;
    return max(0,lerp(dot(c,float3(.3,.59,.11)).xxx,c,.96));
 }
 Pixel vert(App a){
    Pixel o;
    float3 foot=a.p.xyz,eye=_WorldSpaceCameraPos;
    float far=distance(foot.xz,eye.xz),tip=a.uv.x;
    float keep=saturate((43-far)*.12-a.uv.y*.35+.1);
    float3 off=a.off;
    off.xz*=lerp(1+far*.075,1,tip);                        // the feet spread with distance, so thin blades never shimmer
    off*=keep;
    float gust=sin(_Time.y*1.4+foot.x*.23+foot.z*.17)+.5*sin(_Time.y*3.3+foot.x*.9-foot.z*.6+a.uv.y*5);
    off.xz+=float2(.8,.55)*gust*tip*off.y*.16;
    float3 w=foot+off;
    o.p=TransformWorldToHClip(w);
    float3 soil=a.c.rgb*a.c.rgb;
    float dry=smoothstep(.55,.95,a.uv.y);
    float3 c=lerp(soil*.6,soil*lerp(float3(1.42,1.62,1.1),float3(1.85,1.7,1.25),dry),tip)*(.82+.36*frac(a.uv.y*7.13));
    Light l=GetMainLight(TransformWorldToShadowCoord(foot+float3(0,.06,0)));
    float3 view=normalize(eye-w);
    // Lit like the soil it stands on, plus sunlight that comes through the blade when the sun is ahead.
    float through=pow(saturate(dot(-view,l.direction)),3)*tip;
    float3 sun=l.color*l.shadowAttenuation*(saturate(l.direction.y)*(.82+.3*tip)+through*.55*float3(1.1,1.15,.45));
    float3 sky=lerp(_GroundLight.rgb,_SkyLight.rgb,.55+.45*tip)*float3(.86,1.06,.86);
    float3 lamp=0;
    for(int j=0;j<(int)_LampCount;j++){
        if(_Lamps[j].w<=0)continue;
        float3 d=_Lamps[j].xyz-foot;float reach=dot(d,d);
        if(reach<260){float len=sqrt(reach);float fall=1-reach/260;lamp+=float3(1,.63,.31)*_Lamps[j].w*fall*fall*smoothstep(.12,.72,d.y/len)*(.25+.75*d.y/len);}
    }
    float3 col=Grade(c*(1-.35*_Wet)*(sun+sky+lamp));
    float dist=distance(eye,w);
    float fog=_Haze.w>0?1-exp(-pow(max(dist-_HazeStart,0)/_Haze.w,1.35)):0;
    o.c=lerp(col,_Haze.rgb,fog);
    return o;
 }
 half4 frag(Pixel i):SV_Target{return half4(i.c,1);}
 ENDHLSL
 }
 }
}
