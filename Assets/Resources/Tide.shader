// The harbour and the river: a coarse sheet that really moves, shaded facet by facet, with foam along the banks.
Shader "Pinebay/Tide" {
 SubShader {
 Tags{"RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry+20"}
 Pass {
 Tags {"LightMode"="UniversalForward"}
 HLSLPROGRAM
 #pragma target 3.5
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
 #pragma multi_compile_fragment _ _SHADOWS_SOFT
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
 float _CityDay,_Wet,_HazeStart,_LampCount;
 float4 _Haze,_Zenith,_SkyLight,_GroundLight,_Lamps[16];
 struct Pixel {float4 p:SV_POSITION;float3 w:TEXCOORD0;float crest:TEXCOORD1;};
 float hash21(float2 p){float3 s=frac(p.xyx*float3(.1031,.103,.0973));s+=dot(s,s.yzx+33.33);return frac((s.x+s.y)*s.z);}
 float soft(float2 p){
    float2 i=floor(p),f=frac(p);f=f*f*(3-2*f);
    return lerp(lerp(hash21(i),hash21(i+float2(1,0)),f.x),lerp(hash21(i+float2(0,1)),hash21(i+1),f.x),f.y);
 }
 float swell(float2 p){
    float t=_Time.y;
    return sin(p.x*.21+p.y*.13+t*.9)*.4+sin(p.x*-.17+p.y*.29+t*1.17)*.32+(soft(p*.47+float2(t*.35,-t*.22))-.5)*1.5;
 }
 Pixel vert(float4 a:POSITION){
    Pixel o;float3 w=TransformObjectToWorld(a.xyz);
    float calm=saturate(1-length(w.xz-_WorldSpaceCameraPos.xz)/240);
    o.crest=swell(w.xz)*(1+.5*_Wet);
    w.y+=o.crest*.17*calm;
    o.w=w;o.p=TransformWorldToHClip(w);return o;
 }
 // Metres to the nearest quay wall or river bank. Region.cs holds the same formula.
 float bank(float2 p){
    float river=35-abs(p.x-(480+10*sin(p.y/100)+5*sin(p.y/53)));
    float quay=-419.2-p.x;
    return p.x<0?quay:river;
 }
 float3 Grade(float3 c){
    c=1-exp(-c*1.5);
    float3 s=sqrt(c);s=lerp(s,s*s*(3-2*s),.58);c=s*s;
    return max(0,lerp(dot(c,float3(.3,.59,.11)).xxx,c,.96));
 }
 half4 frag(Pixel i):SV_Target {
    float3 e=_WorldSpaceCameraPos-i.w;float dist=length(e);float3 view=e/dist;
    float3 n=normalize(cross(ddy(i.w),ddx(i.w)));if(n.y<0)n=-n;
    // Facets flatten out far away, otherwise the horizon crawls.
    float far=saturate(dist/210);n=normalize(lerp(n*float3(2.6,1,2.6),float3(0,1,0),far*.86));
    // Slow bands of wind keep the distance from turning into one flat sheet.
    float band=soft(i.w.xz*float2(.035,.09)+_Time.y*float2(.03,.05))*.6+soft(i.w.xz*float2(.11,.31)-_Time.y*.07)*.4;
    Light l=GetMainLight(TransformWorldToShadowCoord(i.w));
    float shore=bank(i.w.xz);
    float3 deep=float3(.022,.085,.105),shallow=float3(.07,.235,.225);
    float3 body=lerp(shallow,deep,saturate(shore/13+.12)*saturate(.55+.45*view.y*1.6));
    body*=1+.42*i.crest*(1-far);
    float3 sky=lerp(_GroundLight.rgb,_SkyLight.rgb,.85);
    float3 col=body*(sky*1.5+l.color*saturate(dot(n,l.direction))*l.shadowAttenuation*.95);
    float rim=.02+.98*pow(1-saturate(dot(n,view)),5);
    float3 r=reflect(-view,n);
    float3 mirror=lerp(_Haze.rgb,_Zenith.rgb,saturate(.22+r.y*1.7))*float3(.5,.66,.74);
    col=lerp(col,mirror,saturate(rim)*lerp(.3,.62,smoothstep(.34,.66,band)));
    float glint=pow(saturate(dot(n,normalize(l.direction+view))),210);
    col+=l.color*glint*l.shadowAttenuation*1.4;
    // Lamps on the quay leave long smears of light on the water.
    for(int j=0;j<(int)_LampCount;j++){
        if(_Lamps[j].w<0)continue;
        float3 d=_Lamps[j].xyz-i.w;float reach=dot(d,d);if(reach>900)continue;
        float3 h=normalize(d/sqrt(reach)+view);
        col+=float3(1,.6,.28)*_Lamps[j].w*pow(saturate(dot(n,h)),46)*(1-reach/900)*.9;
    }
    // Foam: a ragged line that breathes against the wall, plus a few torn caps further out.
    float t=_Time.y;
    float torn=soft(i.w.xz*.9+float2(t*.16,t*.11)),fine=soft(i.w.xz*3.1-t*.24);
    float lap=shore-.5-.45*sin(t*.8+torn*7);
    float foam=step(lap,.55+1.1*torn*fine)*.85;
    foam=max(foam,step(.985,.5*sin(shore*1.05+t*.75+torn*6)+.5)*step(shore,7.5)*step(.42,fine)*.5);
    foam=max(foam,smoothstep(.62,.8,i.crest*.62+fine*.35)*step(.5,fine)*(1-far)*.55);
    col=lerp(col,float3(.62,.68,.66)*(sky+l.color*l.shadowAttenuation*.55),foam*(1-far*.6));
    col=Grade(col);
    float fog=max(1-exp(-pow(max(dist-_HazeStart,0)/_Haze.w,1.35)),smoothstep(330,425,dist));
    return half4(lerp(col,_Haze.rgb,fog),1);
 }
 ENDHLSL
 }
 }
}
