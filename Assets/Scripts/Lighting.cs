using UnityEngine;
using UnityEngine.Rendering;
using System.Collections.Generic;
using static Scenery;
using static UnityEngine.Mathf;

// WORLD owner. Everything that decides the mood of the picture: sun, sky, haze, ambient light, weather and streetlamps.
// The shaders read global values set here, so the whole town changes together.
public static class Lighting {
    // hour, sun colour, sun strength, light from the sky, light from the ground, haze on the horizon, sky overhead, daylight
    static readonly (float h,string sun,float power,string sky,string ground,string haze,string zenith,float day)[] keys={
        (0,"7f9bd6",.42f,"4a5f8c","2a2f45","18233c","070d1c",0),
        (4.9f,"7f9bd6",.4f,"4d6390","2c3049","232f4b","0c1428",0),
        (6.3f,"ff8f48",1.15f,"55648a","38343c","a87a62","34507a",.45f),
        (8,"ffc382",2.5f,"617699","463e38","a79f92","34639a",.95f),
        (13,"ffe3b4",2.75f,"647c9c","4c443b","9fb0b4","2b62a0",1),
        (16.5f,"ffcd8c",2.65f,"607597","4a3f36","aba38c","305f9a",1),
        (18.4f,"ff9547",2.15f,"545f82","3f342f","b98662","3b568a",.8f),
        (19.7f,"e8683c",.8f,"47537a","2f2d37","786266","26345c",.3f),
        (20.9f,"7f9bd6",.42f,"4a5f8c","2a2f45","26304c","0b132a",0),
        (24,"7f9bd6",.42f,"4a5f8c","2a2f45","18233c","070d1c",0)};
    // 0 to 1, a storm's lightning. Strikes counts up on every bolt and StrikeDistance is how far it hit, in metres:
    // play the thunder StrikeDistance/340 seconds after Strikes changes.
    public static float Flash;
    public static int Strikes;
    public static float StrikeDistance;
    public static float Wet,Power=1;          // 0 dry to 1 soaked, 0 blackout to 1 normal
    public static TownState.Trouble? preview; // editor renders only
    static Scenery town;
    static GameObject rain;
    static int bolt=-1;
    static float hourSeen,movedAt=-9;
    static Vector3 lastTruck;
    static readonly Vector4[] near=new Vector4[16];
    static Vector3 lampEye;static float lampAt=-1;static bool lampLit;
    static float Hash(int n){n=(n<<13)^n;return Abs((n*(n*n*15731+789221)+1376312589&0x7fffffff)/2147483648f);}
    static Color Mix(string a,string b,float t)=>Color.Lerp(C(a),C(b),t);

    public static void Apply(Scenery city,Camera cam,Material sky,float hour,TownState.Trouble trouble=TownState.Trouble.None){
        if(preview.HasValue)trouble=preview.Value;
        hour=Repeat(hour,24);
        int k=0;while(k<keys.Length-2&&hour>=keys[k+1].h)k++;
        var a=keys[k];var b=keys[k+1];
        float t=InverseLerp(a.h,b.h,hour);
        float day=Lerp(a.day,b.day,t),strength=Lerp(a.power,b.power,t);
        Color sun=Mix(a.sun,b.sun,t),skyLight=Mix(a.sky,b.sky,t),ground=Mix(a.ground,b.ground,t),haze=Mix(a.haze,b.haze,t),zenith=Mix(a.zenith,b.zenith,t);
        bool storm=trouble==TownState.Trouble.Storm,first=town!=city;
        Wet=first||!Application.isPlaying?(storm?1:0):MoveTowards(Wet,storm?1:0,Time.deltaTime/9);
        Power=trouble==TownState.Trouble.PowerCut?0:1;
        float reach=Lerp(170,262,day),clear=Lerp(40,95,day);
        if(Wet>0){
            var grey=Color.Lerp(C("1b2232"),C("6d767c"),day);
            haze=Color.Lerp(haze,grey,Wet*.88f);zenith=Color.Lerp(zenith,Color.Lerp(C("0a0e18"),C("3a434b"),day),Wet*.9f);
            sun=Color.Lerp(sun,C("a9b6c4"),Wet*.8f);strength*=1-.74f*Wet;
            skyLight=Color.Lerp(skyLight,skyLight*.82f,Wet);reach=Lerp(reach,125,Wet);clear=Lerp(clear,18,Wet);
        }
        Lightning(hour,storm);
        if(Flash>0){skyLight+=C("9fb4e8")*(Flash*1.5f);haze+=C("8fa3cc")*(Flash*.4f);zenith+=C("7c90c0")*(Flash*.5f);}
        // The sun rises in the east, stays low and swings through the south. The moon takes over the same lamp.
        // The lamp turns in tiny steps. Turning it every frame makes every shadow edge crawl and flicker.
        float dial=Floor(hour*80)/80,arc=(dial-5.4f)/14.2f;
        bool night=arc<0||arc>1;
        float height=night?47:9+31*Sin(arc*PI);
        city.sun.transform.rotation=Quaternion.Euler(height,night?-38:Lerp(-62,66,arc),0);
        city.sun.color=sun;city.sun.intensity=strength;city.sun.shadowStrength=Lerp(.92f,.4f,Wet);
        sky.SetFloat("_Sun",day);
        cam.backgroundColor=zenith;
        RenderSettings.fogColor=haze;RenderSettings.fogStartDistance=12;RenderSettings.fogEndDistance=reach*1.7f;
        RenderSettings.ambientSkyColor=skyLight;
        RenderSettings.ambientEquatorColor=Color.Lerp(skyLight,ground,.5f);
        RenderSettings.ambientGroundColor=ground;
        Shader.SetGlobalFloat("_CityDay",day);
        Shader.SetGlobalFloat("_Power",Power);
        Shader.SetGlobalFloat("_Wet",Wet);
        var far=(Vector4)haze.linear;far.w=reach;Shader.SetGlobalVector("_Haze",far);Shader.SetGlobalFloat("_HazeStart",clear);
        Shader.SetGlobalVector("_Zenith",zenith.linear);
        Shader.SetGlobalVector("_SkyLight",skyLight.linear);
        Shader.SetGlobalVector("_GroundLight",ground.linear);
        Shader.SetGlobalVector("_SunGlow",sun.linear);
        Shader.SetGlobalVector("_SunDir",-city.sun.transform.forward);
        lampLit=day<.6f&&Power>0;
        Headlights(city,day);
        Rain(city);
        if(first){
            town=city;lampAt=-1;
            RenderPipelineManager.beginCameraRendering-=PerCamera;
            RenderPipelineManager.beginCameraRendering+=PerCamera;
            // The pools are drawn by the shader. The old light components only cost time.
            foreach(var l in city.lamps)if(l)l.enabled=false;
        }
        lampLevel=lampLit?Lerp(3.7f,0,InverseLerp(.05f,.6f,day)):0;
        if(Application.isPlaying)city.Graze(cam.transform.position);
    }
    static float lampLevel;
    // Neutral light for photographing single models. The next Apply puts the weather back.
    public static void Studio(){
        Shader.SetGlobalFloat("_CityDay",1);Shader.SetGlobalFloat("_Wet",0);Shader.SetGlobalFloat("_Power",1);
        Shader.SetGlobalVector("_Haze",new Vector4(.5f,.55f,.6f,99999));
        Shader.SetGlobalVector("_SkyLight",C("98a6b8").linear);Shader.SetGlobalVector("_GroundLight",C("8a7f72").linear);
    }
    // The sixteen streetlamps closest to whichever camera is about to draw.
    static void PerCamera(ScriptableRenderContext _,Camera cam){
        if(town==null||!town.root){RenderPipelineManager.beginCameraRendering-=PerCamera;town=null;return;}
        var eye=cam.transform.position;
        if(!Application.isPlaying)town.Graze(eye,true); // stills taken in the editor
        if(lampAt>=0&&(eye-lampEye).sqrMagnitude<9&&Time.unscaledTime-lampAt<1)return;
        lampEye=eye;lampAt=Time.unscaledTime;
        var aim=eye+cam.transform.forward*17;
        int n=0;
        void Add(Vector3 p,float d,float power){
            if(n==16&&d>=near[15].w)return;
            int j=n<16?n++:15;
            while(j>0&&near[j-1].w>d){near[j]=near[j-1];strong[j]=strong[j-1];j--;}
            near[j]=new Vector4(p.x,p.y,p.z,d);strong[j]=power;
        }
        // Rooms are lit all day unless the power is out. A negative strength tells the shader to keep the light short.
        if(Power>0)foreach(var p in town.indoorSpots){float d=(p-eye).sqrMagnitude;if(d<1600)Add(p,d*.5f,-1.5f*Power);}
        if(Power>0)foreach(var p in town.stallSpots){float d=(p-eye).sqrMagnitude;if(d<1600)Add(p,d*.4f,-2.1f*Power);}
        if(lampLit)foreach(var p in town.lampSpots){float d=(p-aim).sqrMagnitude;if(d<4900)Add(p,d,lampLevel);}
        for(int i=0;i<16;i++)lit[i]=i<n?new Vector4(near[i].x,near[i].y,near[i].z,strong[i]*(1-SmoothStep(0,1,InverseLerp(3000,4900,near[i].w)))):Vector4.zero;
        Shader.SetGlobalVectorArray("_Lamps",lit);
        Shader.SetGlobalFloat("_LampCount",n);
    }
    static readonly Vector4[] lit=new Vector4[16];static readonly float[] strong=new float[16];
    // The pickup's lights come on after dark whenever it has been moving.
    static void Headlights(Scenery city,float day){
        if(!city.pickup)return;
        var p=city.pickup.position;
        if((p-lastTruck).sqrMagnitude>.0004f){lastTruck=p;movedAt=Time.time;}
        float on=day<.6f&&Time.time-movedAt<4&&Application.isPlaying?3.4f*(1-day):0;
        var ahead=-city.pickup.forward;
        Shader.SetGlobalVector("_Beam",new Vector4(p.x,p.y+.95f,p.z,on)+(Vector4)(ahead*2.35f));
        Shader.SetGlobalVector("_BeamDir",(ahead+Vector3.down*.075f).normalized);
    }
    // Every machine in a session reads the same clock, so everybody sees the same bolts.
    static void Lightning(float hour,bool storm){
        Flash=0;
        if(!storm)return;
        float time=hour*60;
        int cell=FloorToInt(time/8.5f);
        if(Hash(cell*7+3)<.38f)return;
        float since=time-cell*8.5f-Hash(cell*13+5)*7;
        if(since<0||since>.75f)return;
        if(bolt!=cell){bolt=cell;Strikes++;StrikeDistance=250+1600*Hash(cell*31+1);}
        Flash=Clamp01(Exp(-since*13)+.7f*Exp(-Abs(since-.24f)*22))*Lerp(1,.45f,StrikeDistance/1850);
    }
    static void Rain(Scenery city){
        if(!rain){
            if(Wet<=0||!city.root)return;
            const int n=1500;
            var v=new Vector3[n*4];var uv=new Vector2[n*4];var ix=new int[n*6];
            var rng=new System.Random(41);
            for(int i=0;i<n;i++){
                var seed=V((float)rng.NextDouble(),(float)rng.NextDouble(),(float)rng.NextDouble());
                for(int c=0;c<4;c++){v[i*4+c]=seed;uv[i*4+c]=new Vector2(c&1,c>>1);}
                ix[i*6]=i*4;ix[i*6+1]=i*4+2;ix[i*6+2]=i*4+1;ix[i*6+3]=i*4+1;ix[i*6+4]=i*4+2;ix[i*6+5]=i*4+3;
            }
            var mesh=new Mesh{name="Rain",vertices=v,uv=uv,triangles=ix,bounds=new Bounds(Vector3.zero,Vector3.one*9000)};
            rain=new GameObject("Rain"){layer=2};rain.transform.SetParent(city.root,false);
            rain.AddComponent<MeshFilter>().sharedMesh=mesh;
            var r=rain.AddComponent<MeshRenderer>();r.sharedMaterial=new Material(Resources.Load<Shader>("Rain"));
            r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=false;
        }
        if(rain.activeSelf!=Wet>.02f)rain.SetActive(Wet>.02f);
    }
}
