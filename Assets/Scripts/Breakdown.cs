using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static Goods;
using static TownState;
using static Scenery;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;
using Random=UnityEngine.Random;

// Breakdowns. Somebody is stuck at the kerb. Fix it on the spot for half the money, or tow it to Keller Motors
// with the owner sitting on the roof, commenting on every pothole, until one of them throws the owner off.
public partial class TownState {
    public int call,callAt,callPay,callFault,callWho,callDents,callsDone;   // call is the id of the wreck, 0 when nobody is stuck
    public float callUntil;public bool callRides,callBotched;
    public const int CallHours=9;
    public bool OnCall(Wreck w)=>w!=null&&call!=0&&w.id==call;
    public Wreck CallCar=>call==0?null:wrecks.Find(w=>w.id==call);
    // Everybody complains for free, but the owner decides what the ride was worth.
    public int CallDue=>RoundToInt(callPay*Max(.4f,1-.08f*callDents)*(callRides?1:.5f)/5)*5;
    public int FixDue=>RoundToInt(callPay*.55f/5)*5;
    // The kerb in front of an address. Cars keep right, so the side of the street decides which way it faces.
    public static (Vector3 at,float yaw,Vector3 owner) Kerb(int address){
        var a=Addresses[address].at;float street=Round(a.z/64)*64,s=Sign(a.z-street);
        // Two addresses have a parked car or a tree right in front of the door.
        float car=address==1?1.8f:0,owner=address==4?2.6f:address==1?3.1f:1.1f;
        return (new Vector3(a.x+car,0,street+s*4.84f),s>0?270:90,new Vector3(a.x+owner,.11f,street+s*7.3f));
    }
    static readonly int[] CallSpots={1,2,3,4,5,6};            // the addresses on the flat old streets
    public string Breakdown(int spot=-1){
        if(call!=0)return "Somebody is already stuck";
        var free=CallSpots.Where(i=>!(move>0&&(i==moveFrom||i==moveTo))&&!Near(Kerb(i).at,truck,9)&&!wrecks.Exists(w=>Near(w.pos,Kerb(i).at,9))).ToArray();
        if(free.Length==0)return "";
        callAt=spot<0?free[Random.Range(0,free.Length)]:spot;
        var k=Kerb(callAt);
        callFault=Random.Range(0,3);callWho=Random.Range(0,Stranded.Length);callDents=0;callRides=true;callBotched=false;
        callUntil=Now+CallHours;
        callPay=RoundToInt((70+Vector3.Distance(k.at,Desks[11])*.28f)/5)*5;
        var car=new Wreck{id=++seq,model=Random.Range(0,4),state=3,pos=k.at,facing=k.yaw,
            engine=callFault==0?18:callFault==2?46:Random.Range(60,85),tires=callFault==1?58:Random.Range(74,95),body=Random.Range(62,92),paint=Random.Range(55,95)};
        wrecks.Add(car);call=car.id;
        return Toastline="Breakdown at "+Addresses[callAt].name+"   /   A tow pays "+Cash(callPay);
    }
    void TradeTick(){
        if(call!=0){
            var w=CallCar;
            if(w==null)call=0;
            else if(Now>callUntil&&w.state!=2){wrecks.Remove(w);call=0;Toastline="The breakdown at "+Addresses[callAt].name+" started again on its own";}
        }else if((day>1||sold>2)&&hour>7&&hour<19&&Random.value<.24f)Breakdown();
    }
    string FixCall(int id,int lost){
        var w=CallCar;
        if(w==null||w.id!=id||w.state!=3)return "Nobody is waiting here";
        if(callBotched)return "It needs a tow now";
        if(parts<1)return "Need 1 repair part. Keller Auto Parts sells them.";
        parts--;
        if(lost>=3){callBotched=true;w.engine=6;return "Something fell off   /   Now it needs a tow";}
        int pay=RoundToInt(FixDue*(1-.12f*lost)/5)*5;
        wrecks.Remove(w);call=0;callsDone++;rep++;Earn(pay,"Roadside repair");
        return "Sold   /   +"+Cash(pay)+"   /   It runs. Mostly";
    }
    string HandOver(Wreck w){
        int pay=CallDue;wrecks.Remove(w);call=0;callsDone++;rep++;
        Earn(pay,"Tow to Keller Motors");
        return "Sold   /   +"+Cash(pay)+(callRides?callDents==0?"   /   Not a scratch":"":"   /   Half. The owner is still walking");
    }
    public static readonly (string name,string hello,string[] bumps,string off,string done,string tale)[] Stranded={
        ("Gordon","It made a noise. Then it made the other noise.",new[]{"That was a curb!","That was also a curb!","Are you aiming for them?"},"MY HIP!","I felt every meter of that. Here.","I have a meeting in four minutes. It has been four minutes for an hour."),
        ("Yolanda","Don't open the hood. It's personal.",new[]{"Easy! That's my retirement!","I heard something crack. Was it me?","My grandmother drives better. She's dead."},"I KNEW IT!","You drive like you owe somebody money.","I bought it from a man who cried when I drove off. Now I know why."),
        ("Pete","The dashboard lit up like a birthday.",new[]{"Wheee! No. No wheee.","Is it meant to swing like that?","I dropped my sandwich."},"SANDWICH!","Best ride I've had all week. Worst week.","The light has been on since March. I thought it was a feature."),
        ("Dr. Hume","I'm a doctor. Not that kind.",new[]{"That's two ribs.","Three.","I will be billing you."},"FASCINATING!","I've made a list of what you broke. It's mostly me.","I have diagnosed it. It is dead. I'd like a second opinion."),
        ("Lorna","If my ex drives past, I'm not here.",new[]{"Slow down, people are looking!","Speed up, people are looking!","Was that him? Was that HIM?"},"TELL NOBODY!","You never saw me. Neither did the pavement.","He said it would outlast the marriage. It did. By a day."),
        ("Big Walt","I pushed it here. From the coast.",new[]{"Good suspension. On me, I mean.","Hit another one, I'm waking up.","Ha! Do it again."},"HA!","Good towing. Bad driving. Fair price.","I could carry it. My back says one more and we're done talking."),
        ("Ines","It stopped, so I stopped.",new[]{"I am holding on with my teeth.","That pothole had a name.","Next time I call a horse."},"GRAVITY!","I kissed the ground. The ground was wet.","Somebody told me to turn it off and on. It did the first half."),
        ("Mr. Abbot","I'd like to speak to whoever built this.",new[]{"One star!","Half a star!","I am writing this down!"},"ZERO STARS!","I'll be leaving a review. A long one.","I've been on hold with the maker since breakfast. The music is quite good.")};
    public static readonly string[] Faults={"The radiator is a kettle now","One tire has given up","The battery is as flat as the bay"};
}

public partial class Scenery {
    public const int StrandedSpot=50;                          // key in the customers table, body code 850
    int callSeen;bool callTowed;Vector3 callOwner;
    readonly List<(Transform t,Vector3 from,Vector3 way,float since,bool drives,Material paint)> leaving=new();
    public Resident RefreshOwner(TownState s){
        var w=s.CallCar;
        if(w==null||callSeen!=w.id){
            if(callSeen!=0&&customers.TryGetValue(StrandedSpot,out var gone)){
                customers.Remove(StrandedSpot);
                // Delivered owners dance. The others got back in and drove off.
                if(callTowed&&!gone.Down){gone.transform.SetPositionAndRotation(Region.OnLand(gone.transform.position),Quaternion.Euler(0,gone.transform.eulerAngles.y,0));gone.Stand();gone.Play(Motion.Dance,1);}
                Object.Destroy(gone.gameObject,callTowed?7:.05f);
            }
            callSeen=0;
        }
        if(w==null)return null;
        callTowed=w.state==2;
        if(customers.TryGetValue(StrandedSpot,out var a))return a;
        callSeen=w.id;callOwner=TownState.Kerb(s.callAt).owner;
        a=Cast(callOwner,w.facing-90,global::Look.Street(4000+s.callWho*37));a.name=TownState.Stranded[s.callWho].name;a.home=callOwner;a.homeYaw=w.facing-90;
        a.Play(Motion.Phone,1,true);Handset(a);customers[StrandedSpot]=a;
        return a;
    }
    // A car that left the books does not vanish in front of whoever sold it.
    void LetGo(int id,Transform t,Material paint){
        foreach(var c in t.GetComponentsInChildren<Collider>())c.enabled=false;
        leaving.Add((t,t.position,t.forward,Time.time,id==callSeen&&!callTowed,paint));
    }
    public void Leaving(Vector3 viewer){
        for(int i=leaving.Count-1;i>=0;i--){
            var l=leaving[i];float age=Time.time-l.since;
            if(l.drives&&l.t){
                // Pulls out into the lane and shakes its way to the next corner.
                float go=age<.8f?0:Min(60,1.9f*(age-.8f)*(age-.8f)),side=SmoothStep(0,2.5f,(age-1)/1.8f);
                var at=l.from+l.way*go-new Vector3(l.way.z,0,-l.way.x)*side;at.y=Region.Ground(at.x,at.z)+.02f*Abs(Sin(age*23));
                l.t.position=at;
                if(Random.value<.3f)Fx.Exhaust(at-l.way*2+Vector3.up*.35f,-l.way,.9f);
            }
            if(l.t&&age<(l.drives?6.5f:50)&&(l.drives||(l.t.position-viewer).sqrMagnitude<45*45))continue;
            if(l.t)Object.Destroy(l.t.gameObject);if(l.paint)Object.Destroy(l.paint);leaving.RemoveAt(i);
        }
    }
}

public partial class Harbor {
    const int Owner=850;
    static (string name,string hello,string[] bumps,string off,string done,string tale) StrandedOf(TownState s)=>TownState.Stranded[Clamp(s.callWho,0,TownState.Stranded.Length-1)];
    float moanAt,ownerLean,ownerSway,upSince;int moans;
    // Everybody runs this on their own copy. Only the host decides who fell off and who got back on.
    void CallTick(float dt){
        city.Leaving(pos);
        var a=city.RefreshOwner(state);var w=state.CallCar;
        if(w==null||!a){moans=0;return;}
        if(a.Down){upSince=0;return;}
        upSince+=dt;
        var car=city.WreckView(w.id);
        if(w.state==2&&state.callRides&&car){
            // On the roof, one leg each side of a decision.
            if(a.Held)a.Equip(null,-1);
            float turn=DeltaAngle(ownerSway,car.eulerAngles.y);ownerSway=car.eulerAngles.y;
            ownerLean=Lerp(ownerLean,Clamp(turn/Max(dt,.005f)*.5f,-38,38),1-Exp(-dt*4));
            var top=car.GetChild(0).GetComponent<MeshRenderer>().bounds;
            a.SitAt(V(car.position.x,top.max.y+.09f,car.position.z)-car.forward*.25f,car.rotation,ownerLean);
            if(moans==0){moans=1;Bark(Owner,"I'm fine up here. Drive.");}
            return;
        }
        a.Stand();
        if(w.state!=2){
            // Waits by the car, turns to whoever walks up.
            var home=TownState.Kerb(state.callAt).owner;
            if((a.transform.position-home).sqrMagnitude>30*30||(w.pos-home).sqrMagnitude>14*14)home=w.pos+Quaternion.Euler(0,w.facing,0)*V(2.1f,0,0);
            if(!Pace(a,home,1.9f,dt)){
                var to=pos-a.transform.position;to.y=0;bool me=to.sqrMagnitude<30&&page!="";
                a.transform.rotation=Quaternion.RotateTowards(a.transform.rotation,Quaternion.LookRotation(to.sqrMagnitude<64?to:Quaternion.Euler(0,w.facing-90,0)*Vector3.forward),dt*200);
                var play=me?Motion.Talk:Motion.Phone;if(a.action!=play)a.Play(play,1,true);
            }
            moans=0;return;
        }
        // Thrown off. Picks up the hat, runs after the truck.
        var goal=w.pos;float gap=Vector3.ProjectOnPlane(goal-a.transform.position,Vector3.up).magnitude;
        if(gap>2.6f&&gap<140)Pace(a,goal,4.9f,dt);else if(a.action!=Motion.No)a.Play(Motion.No,1,true);
        if(!client&&gap<4.2f&&Abs(speed)<1.6f&&upSince>.7f){state.callRides=true;Share(new Packet{op="truck",text="aboard",point=a.transform.position});Changed();}
    }
    bool Pace(Resident a,Vector3 goal,float pace,float dt){
        var t=a.transform;var way=goal-t.position;way.y=0;
        if(way.sqrMagnitude<.06f)return false;
        var next=t.position+Vector3.ClampMagnitude(way,pace*dt);next.y=FloorAt(next+Vector3.up*.2f);
        t.position=next;t.rotation=Quaternion.RotateTowards(t.rotation,Quaternion.LookRotation(way),dt*420);
        var play=pace>3?Motion.Run:Motion.Walk;if(a.action!=play)a.Play(play,1,true);
        return true;
    }
    // Called with every landing and every crash, on all machines.
    void Jostle(string kind,float force,Vector3 way){
        var w=state.CallCar;var a=city.Customer(Scenery.StrandedSpot);
        if(w==null||w.state!=2||!a||a.Down||!state.callRides)return;
        bool crash=kind=="crash",off=crash?force>6.5f:force>4.4f,dent=off||(crash?force>2.8f:force>2.7f);
        if(!dent)return;
        a.Jolt(Min(3,force*.4f));
        var who=StrandedOf(state);
        if(off)Bark(Owner,who.off);
        else if(Time.time>moanAt){moanAt=Time.time+2.6f;Bark(Owner,who.bumps[moans%who.bumps.Length]);moans++;}
        if(client)return;
        state.callDents++;
        if(off){
            state.callRides=false;
            var fling=TruckVelocity*(crash?1.1f:.8f)+Vector3.up*4.2f+(crash?-way*2:Heading*Vector3.right*Random.Range(-2f,2f));
            Share(new Packet{op="knock",rot=Owner,point=Vector3.ClampMagnitude(fling,13),angle=2.1f});
            Announce(who.name+" fell off   /   Stop and wait, or get paid half");
        }
        Changed();
    }
    static readonly (string verb,int need,float pace,string good,string bad)[] Roadside={
        ("Bleed the radiator",4,1.1f,"wrench","scrape"),("Lug nuts",4,1.25f,"wrench","scrape"),("Clean the terminals",3,1.4f,"wrench","scrape")};
    void CallPage(Wreck w){
        var who=StrandedOf(state);bool towed=w.state==2,keller=(w.pos-Desks[11]).magnitude<34;
        Dialogue(who.name,towed?"On your hook":"Broken down",
            towed?keller?"Is this it? This is it. Get me down from here.":state.callRides?who.tale:"Halfway up the street, waving both arms.":
            state.callBotched?"You had one job. Now you have a different one. Tow it.":who.hello+" "+Faults[state.callFault]+".");
        InfoCard(towed?"PAYS "+Cash(state.CallDue):"UP TO "+Cash(state.callPay),towed&&state.callDents>2?cBerry:cSun);
        float ox=884,oy=InfoTop();
        void Line(int i,string name,string value,string col){D(ox+26,oy+16+i*36,250,28,name,16,cMuted);D(ox+240,oy+14+i*36,216,30,value,18,col,2);}
        Line(0,"Tow to Keller Motors",Cash(state.callPay),cLeafDk);
        Line(1,"Fix it right here",state.callBotched?"Too late":Cash(state.FixDue),state.callBotched?cBerry:cLeafDk);
        Line(2,"Bumps so far",state.callDents==0?"None":state.callDents+"  (-"+Min(60,state.callDents*8)+"%)",state.callDents==0?cLine:cBerry);
        Line(3,"Patience",Left(state.callUntil-state.Now),state.callUntil-state.Now<2?cBerry:cLine);
        B(ox+26,oy+164,424,24,"You have "+state.parts+(state.parts==1?" part":" parts")+". A repair here takes one.",14,cMuted);
        if(towed){
            if(Choice(keller?"Hand it over":"Unhitch it here",keller?Cash(state.CallDue):"",true,KeyCode.E)){
                if(keller)Bark(Owner,who.done);
                Request("unhitch",w.id);PlayAt("hitch",w.pos,.9f);ScreenPage("");
            }
        }else{
            var job=Roadside[state.callFault];int id=w.id;
            if(Choice("Hitch it to the pickup",Cash(state.callPay),true,KeyCode.E)){Request("hitch",w.id);PlayAt("hitch",w.pos,.9f);ScreenPage("");}
            if(!state.callBotched&&Choice(job.verb,"1 part",state.parts>0))Skill(job.verb,job.need,job.pace,.12f,job.good,job.bad,lost=>Request("call-fix",id,V(lost,0,0)));
        }
        if(Choice(towed?"Keep going":"Not my problem"))ScreenPage("");
    }
    // Work app, tab Roadside
    void RoadsideApp(float x,float y,float w){
        float sx=x+24,sw=w-48;var car=state.CallCar;
        if(car==null){
            Slab(sx,y,sw,150,cPaper,18,3,3);
            D(sx+24,y+14,sw-48,34,"Everybody's car works",23);
            Txt(sx+24,y+52,sw-48,84,"It won't last. Cars break down on the old streets between breakfast and dinner, and the first pickup there gets the job.",16,"4a4050",roundFont,3,true);
        }else{
            var who=StrandedOf(state);var at=Addresses[state.callAt];bool towed=car.state==2;
            Slab(sx,y,sw,214,"ffffff",18,3,5);Round(sx+12,y+16,7,60,cOrange,4);
            D(sx+32,y+10,sw-190,36,who.name+(towed?" is on your roof":" is stuck"),23);
            B(sx+32,y+46,sw-60,24,Faults[state.callFault]+".",15,cMuted);
            D(sx+sw-160,y+10,144,36,Cash(towed?state.CallDue:state.callPay),26,cLeafDk,2);
            Round(sx+14,y+90,sw-28,58,cLine,14);Round(sx+17,y+93,sw-34,52,"fff4d6",12);Glyph(towed?"wrench":"truck",sx+30,y+105,28,cLine,"fff4d6");
            B(sx+72,y+96,200,20,towed?"Take them to":"Waiting at",13,cMuted);D(sx+72,y+112,sw-240,30,towed?StoreNames[11]:at.name,19);
            var goal=towed?Desks[11]:car.pos;
            if(ToonBtn(sx+sw-138,y+101,110,36,"Mark  "+Metres(goal),cCream,14))Track(towed?StoreNames[11]:at.name,goal);
            float t=state.callUntil-state.Now;Meter(sx+16,y+164,sw-32,14,Clamp01(t/TownState.CallHours),t<2?cBerry:cSun);B(sx+16,y+182,sw-32,24,towed?state.callDents+" bumps so far":Left(t),14,cMuted);
        }
        float hy=y+(car==null?174:236);
        string[] how={"Back the pickup up to the car and hitch it. The owner rides on the roof.","Every hard bump costs 8%. A big one throws the owner off.","Stop, and they climb back on. Drive away, and they pay half.","A spare part fixes it on the spot, for about half the money."};
        for(int i=0;i<how.Length;i++){Dot(sx+16,hy+16+i*42,20,cSun,2.5f);D(sx+6,hy+5+i*42,20,20,(i+1).ToString(),12,cLine,1);Txt(sx+38,hy+i*42-4,sw-44,42,how[i],14,"4a4050",roundFont,3,true);}
        B(sx,hy+178,sw,24,state.callsDone+(state.callsDone==1?" driver":" drivers")+" rescued so far",14,cMuted,1);
    }
}
