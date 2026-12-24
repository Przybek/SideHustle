// One lit surface for the whole town. UV.x of a mesh says what the face is made of:
// 0 plain, 1 brick, 2 window, 3 paving, 4 asphalt, 5 lit sign, 6 tower wall, 7 open country with roads from the surface map,
// 8 leaves (UV.y sways), 9 road paint, 10 lawn, 11 dirt and gravel, 12 car glass, 13 render or concrete, 14 still water,
// 15 corrugated sheet, 16 timber. Loose props set _Plain and use _BaseColor alone.
Shader "Pinebay/Street" {
 Properties{
  _BaseColor("Colour",Color)=(1,1,1,1)
  _Rust("Rust",Range(0,1))=0
  _Grime("Grime",Range(0,1))=1
  _Plain("Ignore the surface code",Float)=0
  _Smoothness("Shine",Range(0,1))=0
 }
 SubShader {
 Tags{"RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry"}
 HLSLINCLUDE
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
 CBUFFER_START(UnityPerMaterial)
 float4 _BaseColor;
 float _Rust,_Grime,_Plain,_Smoothness;
 CBUFFER_END
 // Leaves and tall grass lean with the wind. Everything else has UV.x below 8 or above 9.
 float3 Sway(float3 w,float2 uv){
    if(abs(uv.x-8)>.4)return w;
    float gust=sin(_Time.y*1.3+w.x*.11+w.z*.07)+.45*sin(_Time.y*3.1+w.x*.6+w.y*.8);
    w.xz+=float2(.07,.045)*gust*uv.y;
    return w;
 }
 ENDHLSL
 Pass {
 Tags {"LightMode"="UniversalForward"}
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
 #pragma multi_compile_fragment _ _SHADOWS_SOFT
 #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
 #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
 // Lets the graphics card draw every copy of a model from one shared original.
 #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DOTS.hlsl"
 struct InData{float4 p:POSITION;float3 n:NORMAL;float4 c:COLOR;float2 uv:TEXCOORD0;UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct OutData{float4 p:SV_POSITION;float3 w:TEXCOORD0;half3 n:TEXCOORD1;half4 c:COLOR;nointerpolation float kind:TEXCOORD2;float3 local:TEXCOORD3;float3 pivot:TEXCOORD4;};
 float _CityDay,_Power,_Wet;
 float4 _Haze,_SkyLight,_GroundLight,_Lamps[16],_Beam,_BeamDir;float _HazeStart;
 float _LampCount;
 TEXTURE2D(_PinebayRoad);
 SAMPLER(sampler_PinebayRoad);
 OutData vert(InData a){
    UNITY_SETUP_INSTANCE_ID(a);
    OutData o;
    o.w=Sway(TransformObjectToWorld(a.p.xyz),_Plain>0?float2(0,0):a.uv);
    o.p=TransformWorldToHClip(o.w);
    o.n=TransformObjectToWorldNormal(a.n);
    o.pivot=TransformObjectToWorld(float3(0,0,0));
    o.c=a.c;o.local=o.w-o.pivot;
    o.local=mul((float3x3)UNITY_MATRIX_I_M,o.local)*length(UNITY_MATRIX_M._m00_m10_m20);
    o.kind=_Plain>0?0:a.uv.x;
    return o;
 }
 float hash21(float2 p){float3 s=frac(p.xyx*float3(.1031,.103,.0973));s+=dot(s,s.yzx+33.33);return frac((s.x+s.y)*s.z);}
 float soft(float2 p){
    float2 i=floor(p),f=frac(p);f=f*f*(3-2*f);
    return lerp(lerp(hash21(i),hash21(i+float2(1,0)),f.x),lerp(hash21(i+float2(0,1)),hash21(i+1),f.x),f.y);
 }
 // Thin wandering lines where two layers of noise cross their middle value.
 float crack(float2 p){
    p+=(float2(soft(p*5.3),soft(p*5.3+19))-.5)*.34+(float2(hash21(floor(p*17)),hash21(floor(p*17)+5))-.5)*.035;
    float a=abs(soft(p)-.5),b=abs(soft(p*2.3+7.7)-.5);
    return (1-smoothstep(.0,.011,a))*smoothstep(.5,.62,soft(p*.31+3))+.7*(1-smoothstep(0,.016,b))*smoothstep(.55,.7,soft(p*.23+11));
 }
 float3 Asphalt(float2 p,float near,float3 paint){
    float broad=soft(p*.085),mid=soft(p*.47+4);
    float3 tone=lerp(float3(.036,.036,.041),float3(.066,.063,.061),broad*.7+mid*.3);
    // Utility cuts filled at different times: darker or paler rectangles.
    float2 cell=p*float2(.105,.19);float2 id=floor(cell),q=frac(cell);
    float r=hash21(id+17);
    float2 lo=float2(.12+.3*hash21(id+3),.1+.25*hash21(id+5)),hi=lo+float2(.28+.3*hash21(id+7),.22+.35*hash21(id+9));
    float inside=step(lo.x,q.x)*step(q.x,hi.x)*step(lo.y,q.y)*step(q.y,hi.y);
    float seam=inside*(1-step(lo.x+.012,q.x)*step(q.x,hi.x-.012)*step(lo.y+.02,q.y)*step(q.y,hi.y-.02));
    tone=lerp(tone,r>.86?float3(.02,.02,.023):float3(.076,.072,.067),inside*step(.7,r)*.75);
    tone*=1-.55*seam*step(.7,r)*near;
    tone*=1-.6*saturate(crack(p*.42))*near;
    tone*=1-.5*smoothstep(.72,.83,soft(p*.36+21))*smoothstep(.45,.7,soft(p*1.7));  // oil and old leaks
    tone=lerp(tone,float3(.092,.079,.058),smoothstep(.66,.9,soft(p*.21+40))*.35);      // dust
    return tone*paint*(1+((hash21(floor(p*31))-.5)*.3+(soft(p*9)-.5)*.3)*near);
 }
 float3 Lawn(float2 p,float3 tint,float near){
    float dry=soft(p*.11+3),tuft=soft(p*.9)*.6+soft(p*3.7)*.4,fine=soft(float2(p.x*19+p.y*7,p.y*23-p.x*5));
    float3 c=tint*(.6+.46*tuft);
    c=lerp(c,float3(.15,.135,.062),smoothstep(.58,.9,dry)*.5);                       // straw
    float damp=soft(p*.17+61)*.7+soft(p*.83+29)*.3;
    c=lerp(c,c*float3(.55,.74,.55),smoothstep(.5,.74,damp)*.85);                     // moss and clover
    float bare=smoothstep(.69,.8,soft(p*.23+17)*.75+soft(p*1.3+5)*.3);
    c=lerp(c,float3(.13,.095,.06),bare*.85);
    return c*(1+(fine-.5)*.55*near);
 }
 float3 Dirt(float2 p,float3 tint,float near){
    float3 c=tint*(.68+.55*soft(p*.31)+.2*(soft(p*1.9)-.5));
    c=lerp(c,float3(.105,.125,.05),smoothstep(.62,.78,soft(p*.55+9))*.65);           // weeds coming through
    float2 cell=floor(p*4.1);float2 off=frac(p*4.1)-.5-(float2(hash21(cell+3),hash21(cell+8))-.5)*.5;
    float stone=step(.72,hash21(cell))*smoothstep(.2,.13,length(off))*near;
    c=lerp(c,c*1.55+.02,stone*.6);
    return c*(1+(soft(p*13)-.5)*.5*near);
 }
 // Grass that gives way to trodden earth. wear runs from 0 to 1, the noise breaks up the edge.
 float3 Worn(float2 p,float3 tint,float near,float wear){
    float edge=wear+((soft(p*1.1+33)-.5)*.42+(soft(p*4.3+12)-.5)*.26)*saturate(wear*2.6);
    float3 thin=lerp(Lawn(p,tint,near),float3(.1,.1,.05),smoothstep(.28,.55,edge)*.55);
    return lerp(thin,Dirt(p,float3(.15,.115,.076),near),smoothstep(.42,.72,edge));
 }
 float3 Grade(float3 c){
    c=1-exp(-c*1.5);
    float3 s=sqrt(c);s=lerp(s,s*s*(3-2*s),.58);c=s*s;
    return max(0,lerp(dot(c,float3(.3,.59,.11)).xxx,c,.96));
 }
 half4 frag(OutData i):SV_Target {
    float3 n=normalize(i.n);
    float3 toEye=_WorldSpaceCameraPos-i.w;
    float dist=length(toEye);
    float3 view=toEye/dist;
    float2 wall=float2(abs(n.z)>.5?i.w.x:i.w.z,i.w.y);
    float2 g=i.w.xz;
    int kind=(int)round(i.kind);
    float3 albedo=_Plain>0?_BaseColor.rgb:i.c.rgb*i.c.rgb;
    float3 emit=0;
    float near=saturate(1-dist/85),rough=1,shine=0;
    float up=saturate(n.y),side=1-abs(n.y);
    // Height above the ground this mesh stands on. Merged blocks are built around y=0.
    float foot=_Plain>0?i.w.y:i.local.y;
    float dirt=_Grime*(1-_Plain);
    if(kind==1){
        if(side>.9){
            float2 t=wall*float2(2.95,7.3);
            t.x+=.5*floor(t.y);
            float2 u=abs(frac(t)-.5);
            float mortar=smoothstep(.435,.49,max(u.x*.96,u.y));
            float w=saturate(1-dist/54);
            albedo*=1+w*(hash21(floor(t))-.5)*.3;
            albedo=lerp(albedo,half3(.36,.31,.26),mortar*w*.24);
            // Bricks that were replaced, soot and rain streaks.
            albedo*=1-.17*smoothstep(.5,.75,soft(wall*float2(.23,.31)+9));
        }
    }else if(kind==17){
        // Sign painting on brick, decades old: the pattern shows through and whole bricks have shed their paint.
        float2 t=wall*float2(2.95,7.3);t.x+=.5*floor(t.y);
        float2 u=abs(frac(t)-.5);float w=saturate(1-dist/70),brick=hash21(floor(t));
        float flake=soft(wall*1.1+3)*.5+soft(wall*3.9)*.3+brick*.24;
        albedo=lerp(albedo,dot(albedo,float3(.3,.59,.11)).xxx,.12)*(.74+.2*soft(wall*float2(.7,.16)));
        albedo=lerp(albedo,float3(.2,.078,.05)*(.8+.4*brick),smoothstep(.6,.68,flake)*.8);
        albedo*=1-smoothstep(.435,.49,max(u.x*.96,u.y))*w*.3;
    }else if(kind==2||kind==12){
        float v=saturate(.25-view.y*.83);
        float glint=frac((wall.x+wall.y*.56)*.163);
        v+=.16*smoothstep(.55,.65,glint)*(1-smoothstep(.69,.75,glint));
        float r=hash21(floor(wall*float2(.42,.31))+floor(i.pivot.xz));
        albedo=lerp(albedo*.8,_Haze.rgb*.8,v*.4);
        shine=.5;
        if(kind==2)emit=float3(.95,.47,.15)*step(.62,r)*(1-_CityDay)*_Power*(.55+.6*frac(r*37));
    }else if(kind==3){
        float2 s=g*.84;
        float2 edge=abs(frac(s)-.5);
        float seam=smoothstep(.482,.499,max(edge.x,edge.y));
        float slab=hash21(floor(s));
        albedo=lerp(albedo,dot(albedo,float3(.3,.59,.11)).xxx,.55)*(.3+.24*soft(g*.16)+(slab-.5)*.12);
        albedo*=1-.4*smoothstep(.55,.85,soft(g*.5+13))*smoothstep(.3,.8,soft(g*2.1));   // stains
        albedo*=1-.6*step(.8,slab)*saturate(crack(g*.7))*near;
        float3 moss=float3(.07,.085,.035);
        albedo=lerp(albedo,lerp(albedo*.45,moss,smoothstep(.55,.8,soft(g*.37+31))),seam*saturate(1-dist/65)*.8);
        float2 spot=frac(g*3.1)-.5;
        albedo*=1-.5*step(.9,hash21(floor(g*3.1)+9))*smoothstep(.17,.1,length(spot))*near;  // gum and drips
    }else if(kind==4){
        albedo=Asphalt(g,near,saturate(albedo/float3(.09,.095,.12)*.5+.5));
    }else if(kind==9){
        float worn=soft(g*2.9)*.5+soft(g*.7+3)*.58+soft(g*9.3+7)*.16+soft(g*27+3)*.1;
        albedo=lerp(albedo*.72,Asphalt(g,near,1),smoothstep(.64,.77,worn));
    }else if(kind==7){
        float2 uv=(g+float2(420,620))/float2(1600,1280);
        half3 mask=SAMPLE_TEXTURE2D(_PinebayRoad,sampler_PinebayRoad,uv).rgb;
        float3 land=i.c.a>.5?Lawn(g,albedo,near):Dirt(g,albedo,near);
        // Bare earth where the bank is too steep for grass to hold.
        land=lerp(land,Dirt(g,float3(.2,.145,.092),near),smoothstep(.985,.93,n.y+(soft(g*.6)-.5)*.05));
        float wobble=(soft(g*.55)-.5)*.17+(soft(g*2.2)-.5)*.07;
        // The map is one texel per metre. Averaging around the point gives the shoulder a width and the asphalt a broken edge.
        float wide=mask.r;
        [branch] if(dist<150){
            wide=0;
            for(int e=0;e<8;e++){float a=e*.7854;wide+=.125*SAMPLE_TEXTURE2D_LOD(_PinebayRoad,sampler_PinebayRoad,uv+float2(cos(a),sin(a))*(e%2==0?2.1:1.2)/float2(1600,1280),0).r;}
            wide=lerp(wide,mask.r,saturate(dist/75-1));
        }
        float edgy=lerp(mask.r,wide,.8)+wobble*lerp(.35,.8,near);
        float verge=smoothstep(.03,.26,wide+wobble*1.1)*(1-smoothstep(.46,.56,edgy));
        float2 bit=floor(g*7.3+soft(g*3.1)*1.7);float2 loose=(float2(hash21(bit+4),hash21(bit+9))-.5)*.62;float chip=hash21(bit)*smoothstep(.12+.3*hash21(bit+2),.06,length(frac(g*7.3+soft(g*3.1)*1.7)-.5-loose));
        albedo=lerp(land,Dirt(g,float3(.175,.155,.125),near)*(1+(chip-.22)*1.5*near),verge*.95);
        float fade=saturate((dist-12)/100);
        float lane=smoothstep(.918-.42*fade,.967-.28*fade,mask.g);
        float worn=soft(g*2.9)*.55+soft(g*.7+3)*.6;
        float3 pave=lerp(Asphalt(g,near,1),float3(.55,.36,.12),lane*smoothstep(.9,.62,worn));
        albedo=lerp(albedo,Dirt(g,half3(.36,.3,.22),near),mask.b);
        // Sand and grit that tyres drag back onto the road.
        pave=lerp(pave,Dirt(g,float3(.15,.13,.1),near),smoothstep(.95,.6,wide)*smoothstep(.35,.75,soft(g*1.9)*.6+soft(g*7)*.4)*.7*near);
        albedo=lerp(albedo,pave,smoothstep(.46,.54,edgy));
    }else if(kind==5){
        emit=albedo*lerp(.12,lerp(1.9,.34,_CityDay),_Power);
    }else if(kind==18){
        emit=albedo*lerp(2.6,1.7,_CityDay);
    }else if(kind==6){
        float2 cell=wall/float2(2.45,3.2);
        float2 f=abs(frac(cell)-.5);
        float lit=step(.73,hash21(floor(cell)));
        albedo*=.86+.2*soft(wall*float2(.35,.05));
        if(side>.5&&f.x<.34&&f.y<.31){
          albedo=float3(.045,.085,.12)+saturate(-view.y)*_Haze.rgb*.3;
          emit=(1-_CityDay)*lit*_Power*float3(.9,.55,.26);
          shine=.3;
        }
    }else if(kind==8){
        // Light passes through leaves, so the far side never goes black.
        float tint=saturate(soft(g*.19+5)*1.5-.25);
        albedo*=lerp(float3(.82,.9,.75),float3(1.2,1.05,.95),tint);
        rough=.62;
    }else if(kind==10){
        albedo=Worn(g,albedo,near,1-i.c.a);
    }else if(kind==11){
        albedo=Dirt(g,albedo,near);
    }else if(kind==13){
        albedo*=.8+.3*soft(wall*float2(.35,.35)+g*.2);
        albedo*=1-.35*side*smoothstep(.55,.85,soft(float2(wall.x*2.4,wall.y*.19)));      // run-off streaks
        albedo*=1-.45*saturate(crack(wall*.6+g*.3))*near;
    }else if(kind==14){
        float ripple=soft(g*1.3+_Time.y*.35)+soft(g*2.7-_Time.y*.5);
        float rim=pow(1-saturate(view.y),2.4);
        albedo=lerp(albedo*(.75+.25*ripple),_Haze.rgb,rim*.62);shine=.8;
        n=normalize(n+float3(ripple-1,0,ripple-1)*.05);
    }else if(kind==15){
        float rib=abs(frac((side>.5?wall.x:g.x)*3.1)-.5)*2;
        albedo*=.66+.45*rib;
        float eaten=smoothstep(.56,.8,soft(wall*float2(1.1,.5)+g*.3)+.34*saturate(1-foot*.6));
        albedo=lerp(albedo,lerp(float3(.2,.075,.03),float3(.11,.05,.028),hash21(floor(wall*14))),eaten*.85*_Grime);
        shine=.12;
    }else if(kind==16){
        float2 b=side>.5?float2(wall.y,wall.x):g.yx;
        float board=floor(b.x*5.2);
        albedo*=.7+.42*hash21(float2(board,3))+.22*(soft(float2(b.x*42,b.y*1.6+board*7))-.5);
        albedo*=1-.45*smoothstep(.43,.5,abs(frac(b.x*5.2)-.5))*near;
    }
    // Splashed mud and damp climb the first metre of anything standing outside.
    if(dirt>0&&kind!=7&&kind!=8&&kind!=2&&kind!=14&&kind!=18){
        float climb=saturate(1-foot/(.55+1.1*soft(wall*float2(.8,.1)+3)))*side*step(-.4,foot);
        albedo=lerp(albedo,float3(.075,.062,.046),climb*.62*dirt);
        if(kind==1||kind==6||kind==0||kind==13){
            float streak=smoothstep(.6,.86,soft(float2(wall.x*1.9,wall.y*.13+7)));
            albedo*=1-.26*streak*side*dirt;
        }
    }
    if(_Rust>0){
        // Faded paint with rust patches that grow from the sills upwards. Object space, so it travels with the car.
        float3 q=i.local;
        float2 cell=float2(q.x+q.z,q.y*1.3-q.z*.4);
        float patch=hash21(floor(cell*3.1))*.55+hash21(floor(cell*8.3+3.7))*.3+hash21(floor(cell*21))*.15;
        float dull=dot(albedo,float3(.3,.59,.11));
        albedo=lerp(albedo,lerp(dull.xxx,float3(.42,.39,.34),.45),_Rust*.55);
        float eaten=smoothstep(.02,.1,_Rust*.92-patch+(.55-saturate(q.y))*.16);
        albedo=lerp(albedo,lerp(float3(.30,.115,.04),float3(.17,.075,.04),hash21(floor(cell*14))),eaten*.9);
    }
    shine=max(shine,_Smoothness*.6);
    float wet=_Wet*up*step(.5,abs(kind-8)+.0);
    if(up>.8&&(kind==3||kind==4||kind==7||kind==9)){
        // A damp patch survives in the shade even on a dry day.
        float puddle=smoothstep(.74-.3*_Wet,.8-.24*_Wet,soft(g*.19+51)*.8+soft(g*.9)*.2);
        wet=max(wet*.75,puddle*(.35+.65*_Wet));
    }
    albedo*=1-.42*wet;shine=max(shine,wet*.75);
    // Previews outside the town never set the weather, so fall back to a plain bright day.
    bool weather=_Haze.w>0;
    float3 sky=weather?_SkyLight.rgb:float3(.24,.29,.38),ground=weather?_GroundLight.rgb:float3(.15,.12,.1);
    Light l=GetMainLight(TransformWorldToShadowCoord(i.w));
    float raw=dot(n,l.direction);
    float nd=lerp(saturate(raw*.62+.38)*.8,saturate(raw),rough);
    float ao=lerp(.62,1,saturate(foot*.75+.25+abs(n.y)*.8));
    float3 lightIn=lerp(ground,sky,n.y*.5+.5)*ao+l.color*nd*l.shadowAttenuation;
    #if defined(_ADDITIONAL_LIGHTS)||USE_CLUSTER_LIGHT_LOOP
    InputData inputData=(InputData)0;               // the loop macro looks for these two by name
    inputData.positionWS=i.w;inputData.normalizedScreenSpaceUV=GetNormalizedScreenSpaceUV(i.p);
    LIGHT_LOOP_BEGIN(GetAdditionalLightsCount())
        Light q=GetAdditionalLight(lightIndex,i.w);
        lightIn+=q.color*min(q.distanceAttenuation,1.1)*saturate(dot(n,q.direction)*.8+.2);
    LIGHT_LOOP_END
    #endif
    {
        // Streetlamps are pools on the ground, computed here so that one merged block can stand under many of them.
        for(int j=0;j<(int)_LampCount;j++){
            float3 d=_Lamps[j].xyz-i.w;
            float reach=dot(d,d);
            bool room=_Lamps[j].w<0;float span=room?62:260;
            if(reach>span)continue;
            float len=sqrt(reach);d/=max(len,.01);
            float cone=room?1:smoothstep(.12,.72,d.y);
            float fall=1-reach/span;
            lightIn+=(room?float3(1,.84,.62):float3(1,.63,.31))*abs(_Lamps[j].w)*fall*fall*cone*(.25+.75*saturate(dot(n,d)));
        }
        if(_Beam.w>0){
            float3 d=i.w-_Beam.xyz;
            float len=length(d);d/=max(len,.01);
            float cone=smoothstep(.86,.985,dot(d,_BeamDir.xyz));
            lightIn+=float3(1,.86,.62)*_Beam.w*cone*saturate(1-len/46)*(.35+.65*saturate(dot(n,-d)+.25))*smoothstep(.4,1.6,len);
        }
    }
    float3 col=albedo*lightIn;
    if(shine>.01){
        float3 h=normalize(l.direction+view);
        float rim=pow(1-saturate(dot(n,view)),4);
        col+=shine*(l.color*l.shadowAttenuation*pow(saturate(dot(n,h)),lerp(12,90,shine))*.55+_Haze.rgb*(rim*.55+.05*wet));
    }
    col=Grade(col)+emit;
    float fog=weather?max(1-exp(-pow(max(dist-_HazeStart,0)/_Haze.w,1.35)),smoothstep(330,425,dist)):0;
    return half4(lerp(col,_Haze.rgb,fog),1);
 }
 ENDHLSL
 }
 Pass {
 Tags{"LightMode"="ShadowCaster"}
 ZWrite On ZTest LEqual ColorMask 0
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DOTS.hlsl"
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
 float3 _LightDirection;
 struct Caster{float4 p:POSITION;float3 n:NORMAL;float2 uv:TEXCOORD0;UNITY_VERTEX_INPUT_INSTANCE_ID};
 float4 vert(Caster a):SV_POSITION{
    UNITY_SETUP_INSTANCE_ID(a);
    float3 w=Sway(TransformObjectToWorld(a.p.xyz),_Plain>0?float2(0,0):a.uv);
    float4 c=TransformWorldToHClip(ApplyShadowBias(w,TransformObjectToWorldNormal(a.n),_LightDirection));
    return ApplyShadowClamping(c);
 }
 half4 frag():SV_Target{return 0;}
 ENDHLSL
 }
 Pass {
 Tags{"LightMode"="DepthOnly"}
 ZWrite On ColorMask R
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DOTS.hlsl"
 struct Early{float4 p:POSITION;float2 uv:TEXCOORD0;UNITY_VERTEX_INPUT_INSTANCE_ID};
 float4 vert(Early a):SV_POSITION{UNITY_SETUP_INSTANCE_ID(a);return TransformWorldToHClip(Sway(TransformObjectToWorld(a.p.xyz),_Plain>0?float2(0,0):a.uv));}
 half4 frag():SV_Target{return 0;}
 ENDHLSL
 }
 }
}
