using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using static Scenery;
using static UnityEngine.Mathf;

// Sound is computed on two quiet background threads at startup. The main thread only copies finished waves into
// clips, a small slice per frame, so nothing here can cause a hitch.
public static class SoundBank {
    static readonly ConcurrentQueue<(string name,int v,Wave wave)> done=new();
    static readonly Dictionary<string,AudioClip[]> clips=new();
    static readonly Dictionary<string,int> last=new();
    static readonly System.Random dice=new();
    static AudioClip filling;static Wave source;static string fillName;static int fillAt,fillVariant;
    static bool begun;
    static int pending;
    public static long Milliseconds;public static string Fault="";
    // Everything finished and copied.
    public static bool Complete=>begun&&pending==0&&!filling;
    public static int Left=>pending;
    static readonly string[] first={"click","open","close","tab","error","step_stone","step_grass","jump","land","pick","engine_start","cardoor","step_wood","step_gravel"};
    public static void Begin(){
        if(begun)return;begun=true;
        // Touch the recipes here, so both threads see a finished table.
        var names=new List<string>(first);
        foreach(var n in SynthBank.All.Keys)if(Array.IndexOf(first,n)<0)names.Add(n);
        foreach(var r in SynthBank.All.Values)pending+=r.count;
        pending+=SynthLoops.All.Count+Songs;
        void Work(Action job){new Thread(()=>{var clock=System.Diagnostics.Stopwatch.StartNew();try{job();}catch(Exception e){Fault=e.ToString();}Interlocked.Add(ref Milliseconds,clock.ElapsedMilliseconds);}){IsBackground=true,Priority=System.Threading.ThreadPriority.BelowNormal,Name="Sound workshop"}.Start();}
        Work(()=>{foreach(var n in names)for(int v=0;v<SynthBank.All[n].count;v++)done.Enqueue((n,v,SynthBank.Make(n,v)));});
        Work(()=>{
            foreach(var l in SynthLoops.All)done.Enqueue((l.Key,0,l.Value()));
            for(int i=0;i<Songs;i++)done.Enqueue(("song",i,SynthSongs.Make(i)));
        });
    }
    public const int Songs=3;
    static int Count(string name)=>name=="song"?Songs:SynthBank.All.TryGetValue(name,out var r)?r.count:1;
    // Copies at most a few milliseconds of work per call.
    public static void Pump(){
        const int slice=48000;int budget=slice;
        while(budget>0){
            if(!filling){
                if(!done.TryDequeue(out var next))return;
                (fillName,fillVariant,source)=next;fillAt=0;
                filling=AudioClip.Create(fillName+" "+fillVariant,source.d.Length,1,source.sr,false);
            }
            int n=Min(budget,source.d.Length-fillAt);
            if(fillAt==0&&n==source.d.Length)filling.SetData(source.d,0);
            else{var part=new float[n];Array.Copy(source.d,fillAt,part,0,n);filling.SetData(part,fillAt);}
            fillAt+=n;budget-=Max(n,6000);
            if(fillAt<source.d.Length)return;
            if(!clips.TryGetValue(fillName,out var set))clips[fillName]=set=new AudioClip[Count(fillName)];
            set[fillVariant]=filling;filling=null;source=null;pending--;
        }
    }
    public static AudioClip Get(string name,int v=0)=>clips.TryGetValue(name,out var set)&&v<set.Length?set[v]:null;
    // A random variant, never the same one twice running.
    public static AudioClip Any(string name){
        if(!clips.TryGetValue(name,out var set))return null;
        last.TryGetValue(name,out int old);
        int v=set.Length<2?0:(old+1+dice.Next(set.Length-1))%set.Length;
        last[name]=v;return set[v]?set[v]:set[0];
    }
    public static float Jitter(float amount)=>1+amount*((float)dice.NextDouble()*2-1);
}

public partial class Harbor {
    // Mix levels. The settings page can edit these and call SaveSound.
    public float effectsLevel=1,ambienceLevel=.7f,radioLevel=.8f,voiceLevel=1;
    public bool openMic;
    bool mute;
    Transform speakers;
    AudioSource ui;
    sealed class Speaker{public AudioSource source;public AudioLowPassFilter dull;public float until,weight,reach=20;}
    readonly List<Speaker> pool=new();
    readonly Dictionary<string,float> heardAt=new();
    static readonly Dictionary<int,AnimationCurve> falloffs=new();
    // Flat for the first step or two, then roughly halving with every doubling of distance, silent at the edge.
    static AnimationCurve Falloff(float reach){
        float near=Max(.05f,Min(.3f,1.7f/reach));int key=RoundToInt(near*200);
        if(falloffs.TryGetValue(key,out var c))return c;
        c=new AnimationCurve();c.AddKey(new Keyframe(0,1,0,0));
        for(float x=near;x<.93f;x*=1.35f){
            float V1(float q)=>near/q*Pow((1-q)/(1-near),.8f);
            float slope=x<=near?0:(V1(x*1.01f)-V1(x*.99f))/(x*.02f);
            c.AddKey(new Keyframe(x,V1(x),slope,x<=near?(V1(x*1.02f)-1)/(x*.02f):slope));
        }
        c.AddKey(new Keyframe(1,0,-.1f,0));
        return falloffs[key]=c;
    }

    void StartAudio(){
        SoundBank.Begin();
        speakers=new GameObject("Sound").transform;
        ui=Emitter("Interface",0);
        for(int i=0;i<22;i++){
            var s=Emitter("Effect "+i,1);var dull=s.gameObject.AddComponent<AudioLowPassFilter>();dull.enabled=false;
            pool.Add(new Speaker{source=s,dull=dull});
        }
        ReadSound();StartLoops();
    }
    AudioSource Emitter(string name,float space,float reach=20){
        var s=new GameObject(name).AddComponent<AudioSource>();
        s.transform.SetParent(speakers,false);
        s.playOnAwake=false;s.spatialBlend=space;s.dopplerLevel=0;s.spread=30;
        s.rolloffMode=AudioRolloffMode.Custom;s.maxDistance=reach;s.SetCustomCurve(AudioSourceCurveType.CustomRolloff,Falloff(reach));
        return s;
    }
    void ReadSound(){
        if(testing)return;
        effectsLevel=Clamp01(PlayerPrefs.GetFloat(Pref+"effects",1));ambienceLevel=Clamp01(PlayerPrefs.GetFloat(Pref+"ambience",.7f));
        radioLevel=Clamp01(PlayerPrefs.GetFloat(Pref+"radio",.8f));voiceLevel=Clamp01(PlayerPrefs.GetFloat(Pref+"voice",1));
        openMic=PlayerPrefs.GetInt(Pref+"openmic",0)==1;
    }
    void SaveSound(){
        if(testing)return;
        PlayerPrefs.SetFloat(Pref+"effects",effectsLevel);PlayerPrefs.SetFloat(Pref+"ambience",ambienceLevel);
        PlayerPrefs.SetFloat(Pref+"radio",radioLevel);PlayerPrefs.SetFloat(Pref+"voice",voiceLevel);
        PlayerPrefs.SetInt(Pref+"openmic",openMic?1:0);PlayerPrefs.Save();
    }
    float Loudness=>testing||mute?0:master;                  // playtests are always silent
    void ToggleSound(){mute=!mute;AudioListener.volume=Loudness;Toast(mute?"Audio off":"Audio on");}

    // ---------- playing by name ----------
    static string Proper(string clip)=>clip=="hitch"?"tow":clip=="tick"?"tab":clip;
    void PlayAt(string clip,Vector3 at,float volume=1,float pitch=1){
        clip=Proper(clip);
        if(!inGame||clip==null||!SynthBank.All.TryGetValue(clip,out var recipe)||volume<=0)return;
        if(recipe.reach<=0){PlayUi(clip,volume,pitch);return;}
        float away=Vector3.Distance(cam.transform.position,at);
        if(away>recipe.reach)return;
        // Ten boxes landing in one frame should not add up to one very loud box.
        if(heardAt.TryGetValue(clip,out float before)&&Time.unscaledTime-before<.028f)return;
        var wave=SoundBank.Any(clip);
        if(!wave)return;
        heardAt[clip]=Time.unscaledTime;
        Speaker best=null;float now=Time.unscaledTime;
        foreach(var p in pool){if(now>=p.until){best=p;break;}if(best==null||p.weight<best.weight)best=p;}
        float loud=recipe.gain*volume*effectsLevel*SoundBank.Jitter(.08f);
        float weight=loud*(1-away/recipe.reach);
        if(now<best.until&&best.weight>weight)return;
        var s=best.source;s.Stop();
        s.transform.position=at;s.clip=wave;s.volume=Clamp01(loud);s.pitch=pitch*SoundBank.Jitter(.035f);
        if(best.reach!=recipe.reach){best.reach=recipe.reach;s.maxDistance=recipe.reach;s.SetCustomCurve(AudioSourceCurveType.CustomRolloff,Falloff(recipe.reach));}
        s.spread=Lerp(100,15,away/12);
        // Far reports lose their edge on the way and arrive late.
        best.dull.enabled=away>40;if(best.dull.enabled)best.dull.cutoffFrequency=Lerp(7000,900,(away-40)/220);
        float wait=away>40?away/343f:0;
        if(wait>0)s.PlayDelayed(wait);else s.Play();
        best.until=now+wait+wave.length/Max(.2f,s.pitch);best.weight=weight;
    }
    void PlayUi(string clip,float volume=1,float pitch=1){
        clip=Proper(clip);
        if(!ui||clip==null||!SynthBank.All.TryGetValue(clip,out var recipe))return;
        var wave=SoundBank.Any(clip);
        if(!wave)return;
        heardAt[clip]=Time.unscaledTime;
        ui.pitch=pitch*SoundBank.Jitter(.015f);ui.PlayOneShot(wave,Clamp01(recipe.gain*volume*effectsLevel));
    }
    // Same sound for everybody standing close enough.
    void Loud(string clip,Vector3 at,float volume=1)=>Share(new Packet{op="sound",text=clip,point=at,angle=volume});
    void Sound(float speed=1)=>PlayUi("click",1,speed);
    readonly List<(float at,string clip,Vector3 where,float volume)> queued=new();
    void Later(float seconds,string clip,Vector3 where,float volume=1)=>queued.Add((Time.time+seconds,clip,where,volume));

    // ---------- what things are made of ----------
    static (string clip,float pitch) Material(Find f){
        string type=Goods.list[f.kind].type;
        float pitch=Clamp(1.24f-.13f*Log(1+Mass(f)),.76f,1.24f);
        return (type switch{"guitar" or "amp"=>"put_wood","drill" or "watch"=>"put_metal","case"=>f.kind==1?"put_metal":"put_plastic","camera"=>"put_glass",_=>"put_plastic"},pitch);
    }
    void PickSound(Find f,float volume=1){
        PlayAt("pick",cam.transform.position+cam.transform.forward*.6f,volume);
        if(f==null)return;
        var (clip,pitch)=Material(f);PlayAt(clip,cam.transform.position+cam.transform.forward*.6f,.35f*volume,pitch*1.12f);
    }
    void DropSound(Find f,float closing){
        // The host runs the physics, so the host tells everyone where something landed.
        if(client)return;
        var (clip,_)=Material(f);float force=Clamp01(.25f+closing*.09f+Mass(f)*.012f);
        Loud(clip,f.pos,force);
        if(closing>5&&Mass(f)>10)Loud("thud",f.pos,force*.5f);
    }
    void CrashSound(float force,float scrape){
        var at=state.truck+Vector3.up*.6f;
        if(force>8)PlayAt("crash_hard",at,Clamp01(.45f+(force-8)*.05f),Lerp(1.06f,.92f,(force-8)/12));
        else if(force>2)PlayAt("crash_soft",at,Clamp01(.35f+force*.08f),Lerp(1.12f,.95f,force/8));
        else if(scrape>3)PlayAt("scrape",at,Clamp01(.3f+scrape*.035f),Lerp(.9f,1.12f,scrape/18));
        else PlayAt("bump",at,.5f);
    }

    // ---------- results of actions ----------
    string asked="";float askedAt;int askedId;Find askedItem;
    void Ask(string op,int id){
        asked=op;askedAt=Time.unscaledTime;askedId=id;askedItem=state.finds.Find(f=>f.id==id);
        // These answer with silence when they work, so they speak up right away.
        if(op=="throw")Loud("throw",pos+Vector3.up,.9f);
    }
    static readonly string[] refusals={"Need ","Not ","No ","Out of","Nothing","Visit","Walk up","Step ","Get ","Move ","Bag full","Already","Use the","Bring","Aim at","Find ","Keep clear","Insufficient","Unavailable",
        "Invalid","Unknown","Something is","The truck bed is full","Brake before","Wait for","Both seats","Your hands are full","Finish the","Go and see","Empty ","Build a","Appraisal costs","Parts cost","Park ","Put it in",
        "They don't","The camper only","Sell one","Unhitch it","Tow it","Meet the","Pack a","Cannot","Save failed","That deal","That order","Make room","Look for","Item no longer","The movers","Buy Lot","It is not","It is gone","The shelves are","Close the","Step inside"};
    static bool Refused(string msg){foreach(var r in refusals)if(msg.StartsWith(r,StringComparison.Ordinal))return true;return false;}
    void ToastSound(string msg){
        string op=asked!=""&&Time.unscaledTime-askedAt<1.6f?asked:"";asked="";
        msg??="";
        if(op==""){
            if(msg.StartsWith("Sold")||msg.Contains("returned"))PlayUi("cash");
            else if(msg.StartsWith("Cannot")||msg.StartsWith("Save failed"))PlayUi("error");
            return;
        }
        if(!inGame)return;
        if(msg!=""&&Refused(msg)){PlayUi("error");return;}
        string already=op switch{"fix" or "tire" or "mend"=>"wrench","plant"=>"seed","harvest"=>"snip","water" or "fuel"=>"water","smoke"=>"lighter","drink"=>"gulp","hitch"=>"tow","heave"=>"heave",_=>""};
        if(already!=""&&heardAt.TryGetValue(already,out float heard)&&Time.unscaledTime-heard<1.5f){if(op=="harvest")PlayAt("leaves",pos+Vector3.up,.8f);return;}
        var at=pos+Vector3.up*.9f+Quaternion.Euler(0,yaw,0)*Vector3.forward*.6f;
        switch(op){
            case "take":case "unload":case "unstore":PickSound(askedItem);break;
            case "yardsale":PlayUi("coin");Later(.22f,"paper",at);break;
            case "place":if(askedItem!=null){var (clip,_)=Material(askedItem);Loud(clip,client?at:askedItem.pos,.7f);}break;
            case "drop":PlayAt("whoosh",at,.35f);break;
            case "throw":break;
            case "load":case "loadall":Loud("put_wood",state.Tail+Vector3.up,.8f);if(op=="loadall"){Later(.14f,"put_plastic",state.Tail+Vector3.up,.7f);Later(.31f,"put_metal",state.Tail+Vector3.up,.55f);}break;
            case "store":Loud("put_wood",at,.7f);break;
            case "straps":Loud("strap",state.Tail+Vector3.up);break;
            case "sell":case "job":case "sellbed":case "deliver":case "poach":case "crate":case "collect":case "wreck-sell":PlayUi("cash");break;
            case "verify":PlayUi("paper");break;
            case "fix":case "mend":case "tire":Loud("wrench",at);Later(.7f,"wrench",at,.8f);break;
            case "lot":case "deed":case "venture":PlayUi("cash",.8f);Later(.45f,"success",at);break;
            case "build":Loud("saw",at);break;
            case "remove":Loud("put_wood",at);break;
            case "deposit":case "withdraw":PlayUi("coin");break;
            case "buy":case "trade":PlayUi("paper");break;
            case "stock":case "shop":case "shop-second":case "pallet":PlayUi("coin");Later(.25f,"paper",at,.8f);break;
            case "wear":PlayUi("zip");break;
            case "plant":Loud("seed",at);break;
            case "water":Loud("water",at);break;
            case "harvest":Loud("snip",at);Later(.24f,"snip",at,.8f);Later(.42f,"leaves",at,.8f);break;
            case "pack":Loud("zip",at,.8f);break;
            case "roll":PlayAt("paper",at);Later(.3f,"paper",at,.8f);break;
            case "smoke":Loud("lighter",at);Later(.72f,"inhale",at);break;
            case "accept":case "move-take":case "errand":PlayUi("notify");break;
            case "wreck-buy":PlayUi("cash",.8f);break;
            case "hitch":case "unhitch":Loud("tow",at);break;
            case "vend":{int kind=askedId>=0&&askedId<TownState.Vendors.Length?TownState.Vendors[askedId].kind:0;Loud(kind==0?"coffee":"vend",at);if(kind==0)PlayUi("coin",.6f);break;}
            case "drink":if(askedId==1)Loud("can",at,.8f);Later(askedId==1?.75f:.1f,"gulp",at);Later(askedId==1?1.35f:.7f,"gulp",at,.8f);break;
            case "fuel":Loud("water",at);Later(1,"put_metal",at,.4f);break;
            case "radio":break;                                  // RadioTick answers for everybody at once
            case "spin":PlayUi("reel");break;
            case "deal":PlayUi("card");Later(.11f,"card",at);Later(.22f,"card",at);Later(.34f,"card",at);if(msg.Contains("returned"))Later(.7f,"win",at);break;
            case "hit":case "stand":PlayUi("card");if(msg.Contains("returned"))Later(.4f,"win",at);break;
            case "grip":case "unheave":Loud("drag",at,.8f);break;
            case "letgo":case "release":Loud("put_wood",at);PlayAt("thud",at,.4f);break;
            case "heave":Loud("heave",state.Tail+Vector3.up*.8f);break;
            case "sleep":PlayUi("sleep");break;
            default:if(op.StartsWith("shop"))PlayUi("coin");else if(msg!="")PlayUi("tab",.7f);break;
        }
    }
    void PageSound(string from,string to){
        if(!inGame)return;
        bool wasPhone=from=="phone"||IsApp(from),isPhone=to=="phone"||IsApp(to);
        if(from=="chat"||from=="neighbor"||from=="store"||from=="haggle")HushBabble();
        if(to==""){
            if(from=="bed")PlayAt("tailgate",state.Tail+Vector3.up,.5f,1.05f);
            else if(from=="map"||from=="guide")PlayUi("paper",.7f);
            else if(from=="search")PlayAt("door",pos,.35f,1.15f);
            else if(from!="chat"&&from!="neighbor"&&from!="menu"&&from!="build"&&from!="lan")PlayUi("close",.75f);
        }
        else if(to=="map"||to=="guide"||to=="goals"||to=="news"||to=="lot")PlayUi("paper",.9f);
        else if(isPhone&&wasPhone||to=="jobs"&&wasPhone)PlayUi("tab");
        else if(to=="bag")PlayUi("zip",.8f);
        else if(to=="bed")PlayAt("tailgate",state.Tail+Vector3.up,.8f);
        else if(to=="search")PlayAt("door",pos+cam.transform.forward,.6f,1.05f);
        else if(to=="store"||to=="pawn")PlayUi("bell");
        else if(to=="slots")PlayUi("coin",.8f);
        else if(to=="blackjack")PlayUi("card");
        else if(to=="build")PlayUi("paper",.7f);
        else if(to!="chat"&&to!="neighbor")PlayUi("open",.8f);
    }

    // ---------- footsteps ----------
    readonly RaycastHit[] soles=new RaycastHit[8];
    string Surface(Vector3 feet){
        int n=Physics.RaycastNonAlloc(feet+Vector3.up*.5f,Vector3.down,soles,1.3f,Solid,QueryTriggerInteraction.Ignore);
        int best=-1;
        for(int i=0;i<n;i++)if(!(soles[i].collider is CharacterController)&&(best<0||soles[i].distance<soles[best].distance))best=i;
        if(best<0)return "step_stone";
        var c=soles[best].collider;var at=soles[best].point;
        if(c.transform.IsChildOf(city.pickup))return "step_metal";
        if(city.Land(c)){
            if(Region.RoadAt(at.x,at.z))return "step_stone";
            if(Abs(at.x-Region.Channel(at.z))<41)return "step_gravel";
            // Paved districts beyond the old centre use the same mesh as the fields.
            if(at.x>550&&at.x<889&&at.z>-265&&at.z<425||at.x>-328&&at.x<409&&at.z>=340&&at.z<551)return "step_stone";
            return "step_grass";
        }
        if(c is BoxCollider box){
            if(Abs(box.size.x-68)<.01f&&Abs(box.size.z-52)<.01f){
                var middle=c.transform.TransformPoint(box.center);float x=at.x-middle.x,z=at.z-middle.z;
                if(Abs(x)>31||Abs(z)>23)return "step_stone";
                int bx=RoundToInt(middle.x),bz=RoundToInt(middle.z);
                if(bx==-280&&bz==-32)return "step_gravel";
                bool park=bx==40&&bz==96||bx==-120&&bz==-32||bx==-200&&bz==224||bx==120&&bz==-160;
                return bx>240||park&&(Abs(x)>4&&Abs(z)>4)?"step_grass":"step_stone";
            }
            // Pier deck.
            if(at.x<-408&&Abs(at.z-96)<7.2f)return "step_wood";
        }
        // Everything built from painted boxes carries its colour as the material name.
        if(c.TryGetComponent<MeshRenderer>(out var r)&&r.sharedMaterial&&ColorUtility.TryParseHtmlString("#"+r.sharedMaterial.name.Split(' ')[0],out var tint)){
            Color.RGBToHSV(tint,out float hue,out float sat,out float val);
            if(hue>.03f&&hue<.13f&&sat>.3f&&val<.82f)return "step_wood";
            if(hue>.19f&&hue<.45f&&sat>.25f)return "step_grass";
            if(hue>.5f&&hue<.68f&&sat>.12f&&val<.62f)return "step_metal";
        }
        return "step_stone";
    }
    int stepCount;
    // One bob of the camera is one step, and the foot lands at the bottom of the bob.
    void Footfall(float metres,bool run){
        stepTime+=metres*2*PI/(run?2.1f:.74f);      // the same steps other people see
        int k=FloorToInt((stepTime+PI*.5f)/(2*PI));
        if(k==stepCount)return;
        stepCount=k;
        PlayAt(Surface(pos),pos+Quaternion.Euler(0,yaw,0)*V(k%2==0?.13f:-.13f,0,.1f),run?1.05f:.72f,run?1.05f:1);
    }
    sealed class Walker{public Vector3 at;public float gone;public int side;public float seen;}
    readonly Dictionary<Transform,Walker> walkers=new();
    readonly List<Transform> strangers=new();
    void TheirSteps(Transform t,float volume,float reach){
        var p=t.position;
        if(!walkers.TryGetValue(t,out var w))walkers[t]=w=new Walker{at=p};
        if(Time.time-w.seen>.5f)w.at=p;                          // hidden or far for a while, start over
        w.seen=Time.time;
        var move=p-w.at;w.at=p;move.y=0;
        float d=move.magnitude;
        if(d>1.5f||d<.0001f)return;
        w.gone+=d;
        float v=d/Max(.001f,Time.deltaTime);
        if(w.gone<(v>5.4f?1.15f:v>2.6f?.95f:.72f))return;
        w.gone=0;w.side++;
        if((p-cam.transform.position).sqrMagnitude<reach*reach)PlayAt(Surface(p),p,volume*(v>5?1.3f:1),1.02f+.04f*(w.side%2));
    }
    float airTime,fallBest;
    void SoundTick(){
        if(!speakers)return;
        SoundBank.Pump();
        float dt=Time.deltaTime;
        bool live=inGame&&city!=null&&state!=null;
        LoopTick(dt,live);
        if(!live)return;
        for(int i=queued.Count-1;i>=0;i--)if(Time.time>=queued[i].at){var q=queued[i];queued.RemoveAt(i);PlayAt(q.clip,q.where,q.volume);}
        if(body&&body.enabled&&!Driving&&!selfDown){
            if(!body.isGrounded){airTime+=dt;fallBest=Min(fallBest,vertical);}
            else{
                if(airTime>.15f&&fallBest<-3.2f){PlayAt("land",pos,Clamp01(.2f+(-fallBest-3)*.07f));PlayAt(Surface(pos),pos,.8f,.94f);}
                airTime=fallBest=0;
            }
        }else airTime=fallBest=0;
        foreach(int id in Crewmates()){var a=Avatar(id);if(a&&a.gameObject.activeInHierarchy&&!a.Down&&!Seated(id))TheirSteps(a.transform,.42f,15);}
        for(int i=0;i<city.people.Count;i++){var t=city.people[i];if(t&&t.gameObject.activeInHierarchy&&(t.position-cam.transform.position).sqrMagnitude<64)TheirSteps(t,.16f,8);}
        if(walkers.Count>90)walkers.Clear();
        RadioTick(dt);VoiceTick(dt);BabbleTick(dt);
    }
    void HushAll(){
        foreach(var p in pool)if(p.source)p.source.Stop();
        queued.Clear();walkers.Clear();HushBabble();HushLoops();HushRadio();HushVoice();
    }
}
