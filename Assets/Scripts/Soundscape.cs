using System.Collections.Generic;
using UnityEngine;
using static Scenery;
using static UnityEngine.Mathf;

// Everything that lasts: engine, tyres, sirens and the air of the town. Beds are quiet and slow, and single
// birds, dogs or gulls are thrown in at random places, so there is no loop to get tired of.
public partial class Harbor {
    sealed class Hum{public AudioSource source;public string clip;public float want,pitch=1,rate=2.2f;}
    readonly Dictionary<string,Hum> hums=new();
    Hum MakeHum(string name,string clip,float space=0,float reach=60,float rate=2.2f){
        var s=Emitter("Loop "+name,space,reach);s.loop=true;s.volume=0;s.priority=40;
        return hums[name]=new Hum{source=s,clip=clip,rate=rate};
    }
    readonly AudioSource[] passing=new AudioSource[2];
    readonly int[] passingCar={-1,-1};
    AudioLowPassFilter shelter;
    void StartLoops(){
        MakeHum("idle","engine_idle",1,75,9);MakeHum("cruise","engine_cruise",1,75,9);MakeHum("pull","engine_pull",1,85,9);
        MakeHum("skid","skid",1,95,14);MakeHum("road","road",1,40,5);MakeHum("loose","loose",1,45,6);
        MakeHum("siren","siren",1,260,5);
        MakeHum("wind","wind");MakeHum("traffic","traffic");MakeHum("crickets","crickets");MakeHum("sea","sea");MakeHum("rain","rain");
        for(int i=0;i<2;i++){passing[i]=MakeHum("passing"+i,"engine_cruise",1,34,3).source;passing[i].dopplerLevel=.6f;}
    }
    void Want(string name,float volume,float pitch=1){var b=hums[name];b.want=volume;b.pitch=pitch;}
    void HushLoops(){foreach(var b in hums.Values){b.want=0;b.source.volume=0;b.source.Stop();}wasDriver=-1;wasRider=-1;revs=0;}

    // ---------- the pickup ----------
    float revs,gas,catching,lastRoll;
    int ratio,wasDriver=-1,wasRider=-1,wasFlat;
    static readonly float[] shiftUp={6.2f,11.6f,17.6f,999},perMetre={430,225,150,116};
    void EngineTick(float dt){
        var at=city.pickup.position+city.pickup.rotation*V(0,.8f,-1.5f);
        foreach(var n in new[]{"idle","cruise","pull","skid","road","loose"})hums[n].source.transform.position=at;
        if(driver!=wasDriver||passenger!=wasRider){
            var door=state.truck+Vector3.up;
            if(driver>=0&&wasDriver<0){PlayAt("cardoor",door);Later(.42f,"engine_start",at);catching=Time.time+1.45f;revs=760;ratio=0;}
            else if(driver<0&&wasDriver>=0){PlayAt("engine_off",at);Later(.35f,"cardoor",door);}
            else PlayAt("cardoor",door,.9f);
            wasDriver=driver;wasRider=passenger;
        }
        if(state.flat!=wasFlat){if((state.flat&~wasFlat)!=0)PlayAt("flat",state.truck+Vector3.up*.4f);wasFlat=state.flat;}
        if(driver==ownId&&page==""&&!testing&&Input.GetKeyDown(KeyCode.H))Share(new Packet{op="horn"});
        float roll=Abs(speed);
        bool on=driver>=0&&Time.time>catching&&!DeadEngine&&!Coughing;
        // Guests only see speed, so they judge the pedal from how fast it grows.
        float pedal=driver==ownId||!client?Abs(controls.z):Clamp01((roll-lastRoll)/Max(dt,.001f)*.2f);lastRoll=roll;
        gas=Lerp(gas,pedal,1-Exp(-dt*(pedal>gas?9:5)));
        if(roll>shiftUp[ratio])ratio++;
        else if(ratio>0&&roll<shiftUp[ratio-1]-1.5f)ratio--;
        float goal=Max(760+Mathf.Lerp(1150,300,roll/6)*gas,680+roll*perMetre[ratio])+(airborne?1300*gas:0);
        revs=Lerp(revs,goal,1-Exp(-dt*(goal>revs?5.5f:4)));
        float idle=1-SmoothStep(900,1500,revs),run=Sqrt(1-idle);idle=Sqrt(idle);
        float loud=on?.5f+.2f*gas:0;
        Want("idle",on?idle*.55f:0,Clamp(revs/760,.8f,2));
        Want("cruise",loud*run*Sqrt(1-gas*.85f)*.8f,Clamp(revs/2100,.4f,2.1f));
        Want("pull",loud*run*Sqrt(gas),Clamp(revs/2100,.4f,2.1f));
        bool dirt=!Region.RoadAt(state.truck.x,state.truck.z)&&!Region.Core(state.truck.x,state.truck.z);
        bool braking=driver>=0&&controls.y>.1f&&roll>5;
        float slip=Clamp01((Abs(slide)-1)/3.4f)+(braking?.45f*Clamp01(roll/14):0);
        if(roll<1.2f||airborne)slip=0;
        Want("skid",dirt?0:Clamp01(slip)*.62f,.86f+.22f*Clamp01(roll/20)+.05f*Sin(Time.time*7));
        Want("road",airborne?0:Clamp01(roll/20)*(dirt?.18f:.42f),.75f+roll*.028f);
        Want("loose",dirt?Clamp01(roll/13)*.5f+slip*.35f:0,.8f+roll*.02f);
        // Two nearest cars in town get an engine of their own.
        for(int k=0;k<2;k++){
            int car=passingCar[k];
            if(car>=0&&(!drivers[car]||!drivers[car].gameObject.activeInHierarchy||(drivers[car].position-cam.transform.position).sqrMagnitude>1500))passingCar[k]=car=-1;
            if(car<0&&passing[k].volume<.01f){
                float near=30*30;
                for(int i=0;i<Cars;i++)if(i!=passingCar[1-k]&&drivers[i]&&drivers[i].gameObject.activeInHierarchy){
                    float d=(drivers[i].position-cam.transform.position).sqrMagnitude;
                    if(d<near){near=d;passingCar[k]=car=i;}
                }
            }
            if(car>=0)passing[k].transform.position=drivers[car].position+Vector3.up*.6f;
            Want("passing"+k,car>=0?.34f+.03f*pace[car]:0,.62f+.05f*(car%5)+.045f*(car>=0?pace[car]:0));
        }
    }
    // Call every frame while a patrol car has its siren on. It stops by itself when the calls stop.
    float sirenAt;
    void Siren(Vector3 at){sirenAt=Time.time;hums["siren"].source.transform.position=at;}

    // ---------- air ----------
    float nextCall,nextFar,nextThunder,roofCheck;bool roof,stormy;
    float roofed;
    void AirTick(float dt){
        var at=cam.transform.position;float hour=state.hour;
        if(Time.time>roofCheck){roofCheck=Time.time+.4f;roof=Physics.Raycast(at,Vector3.up,14,Solid,QueryTriggerInteraction.Ignore);}
        roofed=MoveTowards(roofed,roof?1:0,dt*1.6f);
        float day=Clamp01(Sin((hour-6)*PI/12)*2.1f+.18f),night=1-day;
        bool town=Region.Core(at.x,at.z)&&at.z>-190||at.x>550&&at.x<889&&at.z>-265&&at.z<425;
        bool storm=state.Happening==TownState.Trouble.Storm,power=state.Happening==TownState.Trouble.PowerCut;
        float shore=Min(Abs(at.x+410),Abs(at.x-Region.Channel(at.z))*1.6f+14),water=Clamp01(1-shore/120);
        float height=Clamp01((at.y-12)/45),open=1-.72f*roofed,level=ambienceLevel;
        Want("wind",level*open*((town?.13f:.24f)+.22f*height+(storm?.5f:0)));
        Want("traffic",level*open*(town?Lerp(.12f,.34f,day)*(power?.4f:1):.07f)*(1-.5f*water));
        Want("crickets",storm?0:level*open*night*(town?.1f:.27f));
        Want("sea",level*open*water*water*.55f);
        Want("rain",storm?level*(.62f-.3f*roofed):0,1-.06f*roofed);
        if(storm&&!stormy){nextThunder=Time.time+1.5f;}stormy=storm;
        if(storm&&Time.time>nextThunder){nextThunder=Time.time+Random.Range(11f,29f);PlayUi("thunder",level*Random.Range(.55f,1.1f),Random.Range(.85f,1.05f));}
        if(Time.time>nextCall){
            // Somebody living nearby makes itself heard, from a tree, a roof or the next street.
            nextCall=Time.time+(day>.5f?Random.Range(town?5f:2.5f,town?15f:9f):Random.Range(14f,40f));
            float turn=Random.Range(0,2*PI),far=Random.Range(11f,32f);
            var from=at+V(Cos(turn)*far,Random.Range(3f,8f),Sin(turn)*far);
            if(storm||power&&town){}
            else if(day>.35f){
                if(water>.35f&&Random.value<.65f)PlayAt("gull",from+Vector3.up*9,level);
                else if(!town&&Random.value<.16f)PlayAt("crow",from+Vector3.up*3,level);
                else PlayAt("bird",from,level*Random.Range(.6f,1),Random.Range(.9f,1.12f));
                if(!town&&Random.value<.3f)PlayAt("leaves",at+V(Cos(turn)*5,2,Sin(turn)*5),level);
            }
            else if(town)PlayAt("dog",at+V(Cos(turn),.1f,Sin(turn))*Random.Range(45f,95f),level*1.2f,Random.Range(.85f,1.15f));
            else PlayAt("owl",at+V(Cos(turn),.15f,Sin(turn))*Random.Range(30f,70f),level,Random.Range(.92f,1.06f));
        }
        if(Time.time>nextFar){
            if(nextFar>0)PlayUi("farhorn",level,Random.Range(.92f,1.05f));
            nextFar=Time.time+Random.Range(140f,330f);
        }
    }
    void LoopTick(float dt,bool live){
        if(live){EngineTick(dt);AirTick(dt);Want("siren",Time.time-sirenAt<.3f&&sirenAt>0?.55f:0);}
        else foreach(var b in hums.Values)b.want=0;
        // World sounds step back while a solo game is paused.
        float duck=live&&(page=="pause"||page=="controls")&&!Online?.25f:1;
        foreach(var b in hums.Values){
            var s=b.source;
            float goal=b.want*duck*(b.clip=="wind"||b.clip=="traffic"||b.clip=="crickets"||b.clip=="sea"||b.clip=="rain"?1:effectsLevel);
            if(goal<=0&&!s.isPlaying)continue;
            if(!s.clip){s.clip=SoundBank.Get(b.clip);if(!s.clip)continue;}
            if(!s.isPlaying){s.time=Random.Range(0,s.clip.length*.9f);s.Play();}
            s.volume=Lerp(s.volume,goal,1-Exp(-dt*b.rate));
            s.pitch=Lerp(s.pitch,b.pitch,1-Exp(-dt*12));
            if(goal<=0&&s.volume<.002f){s.volume=0;s.Stop();}
        }
    }
}
