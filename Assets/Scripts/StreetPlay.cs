using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static Scenery;
using static TownState;
using static UnityEngine.Mathf;
using Random=UnityEngine.Random;

// CORE owner. What the hands do outside of trading: the hotbar, swings, shots, smokes, drinks,
// street sales, plants and wrecks. Every hit goes through one event, so all machines see the same fall.
public partial class Harbor {
    // ---------- hotbar ----------
    Packet mobPacket;
    int tool;                                       // 0 hands, 1 bat, 2 revolver, 3 shotgun, 4 pocket, 5 bags
    int pocket,strainPick,seedPick;
    static readonly int[] PocketModel={4,6,7,8,9};
    static readonly string[] PocketName={"Cigarette","Cigar","Joint","Coffee","Energy drink"};
    static readonly string[] ToolNames={"Hands","Bat","Revolver","Shotgun","Pocket","Bags","Fishing rod","Detector"};
    int PocketCount(int i)=>i==0?state.smokes:i==1?state.cigars:i==2?state.joints:i==3?state.coffees:state.cans;
    bool SlotReady(int s)=>s==0||(s<=3||s>=6)&&state.Has(s)||s==4&&(puffs>0||Enumerable.Range(0,5).Any(i=>PocketCount(i)>0))||s==5&&state.BagTotal>0;
    int ShownTool=>state==null||Driving||selfDown||Hauling!=null?0:photoUp?12:tool==4?PocketModel[pocket]:tool>=6?Rod+tool-6:tool;
    void PickTool(int s){
        if(!SlotReady(s)){Toast(s==4?"Nothing in your pockets":s==5?"No packed bags on you":"No "+ToolNames[s].ToLowerInvariant()+". Ridgeline Arms sells one.");return;}
        if(s==4){
            int from=tool==4?pocket+1:pocket;
            for(int i=0;i<5;i++)if(PocketCount((from+i)%5)>0||puffs>0&&(from+i)%5==puffKind){pocket=(from+i)%5;break;}
        }
        if(s==5){int from=tool==5?strainPick+1:strainPick;for(int i=0;i<3;i++)if(state.bags[(from+i)%3]>0){strainPick=(from+i)%3;break;}}
        if(tool!=s)PlayUi("click",.6f);
        tool=s;reloadUntil=0;dragging=0;drinkAt=-1;
    }

    // ---------- the thing in hand, first person ----------
    Transform grip;int gripKind;
    Vector3 shove;                                   // slides that fade slower than footwork: recoil, bumps, slaps
    float gripLift,kick,swingAt=-9,readyAt,reloadUntil;
    bool swingLanded;
    readonly int[] chamber={0,0,6,5};
    static readonly int[] Rounds={0,0,6,5};
    void ToolTick(float dt){
        int want=page==""&&!third&&!photoUp?ShownTool:0;
        if(gripKind!=want){
            gripLift=MoveTowards(gripLift,0,dt*7);
            if(gripLift<=0||!grip){
                if(grip)Destroy(grip.gameObject);
                gripKind=want;grip=want>0?city.Grip(want,cam.transform,global::Look.Cloths[myLook[Part.TopColor]%global::Look.Cloths.Length]):null;
            }
        }else gripLift=MoveTowards(gripLift,want>0?1:0,dt*5);
        kick=MoveTowards(kick,0,dt*(3.2f+kick*5));
        if(!grip)return;
        const float reach=.285f;
        float down=1-SmoothStep(0,1,gripLift),bob=sway*(.008f*Sin(stepTime)+.004f*Sin(2.3f*Time.time));
        float shaky=Tremble;
        var jitter=new Vector3(Sin(Time.time*31),Cos(Time.time*27),0)*.006f*shaky;
        Vector3 at=V(.2f,-.21f,.52f);Vector3 turn=V(0,-2,0);
        if(gripKind==1){
            at=V(.2f,-.24f,.4f);turn=V(-58,14,-8);
            float t=Time.time-swingAt;
            if(t<.62f){
                float wind=Clamp01(t/.1f),hit=Clamp01((t-.1f)/.09f),back=SmoothStep(0,1,(t-.24f)/.38f);
                turn=Vector3.Lerp(Vector3.Lerp(Vector3.Lerp(turn,V(-96,52,-30),wind),V(18,-62,24),hit),turn,back);
                at=Vector3.Lerp(Vector3.Lerp(Vector3.Lerp(at,V(.33f,-.13f,.34f),wind),V(-.06f,-.18f,.55f),hit),at,back);
            }
        }else if(gripKind==Rod)RodPose(ref at,ref turn);
        else if(gripKind==Detector){at=V(.2f,-.3f,.34f);turn=V(9,-6+15*Sin(Time.time*1.9f),4*Sin(Time.time*1.9f));}
        else if(gripKind<=3){
            if(gripKind==3)at=V(.17f,-.19f,.42f);
            turn+=V(-kick*(gripKind==3?26:34),kick*3*Sin(readyAt*9),0);at+=V(0,kick*.05f,-kick*.12f);
            float r=reloadUntil-Time.time;
            if(r>0){float k=Sin(PI*Clamp01(r/ReloadTime));turn+=V(-38*k,24*k,-42*k);at+=V(-.05f*k,-.06f*k,0);}
        }else{
            // Cigarettes, cups and cans travel to the mouth and back.
            float mouth=gripKind==5?0:SmoothStep(0,1,drinkAt>0?1-Abs(1-(Time.time-drinkAt)/.55f):Clamp01(dragging*3.4f));
            at=Vector3.Lerp(V(.21f,-.23f,.5f),V(.045f,gripKind>=8?-.1f:-.055f,.31f),mouth);
            turn=Vector3.Lerp(gripKind>=8?V(0,0,0):V(-24,-34,0),gripKind>=8?V(-52,0,0):V(8,-6,0),mouth);
        }
        grip.localScale=Vector3.one*reach;
        grip.localPosition=(at+V(0,bob-.5f*down,0)+jitter)*reach;
        grip.localRotation=Quaternion.Euler(turn)*Quaternion.Euler(-30*down,0,0);
    }
    float ReloadTime=>tool==3?2.1f:1.5f;
    // Unsteady hands: tired, wired, high or just shot at. Smoking steadies them for a while.
    float Tremble=>Clamp01((Weary-Tired)/24)+Clamp01(jitters)*.8f+(Time.time<highUntil?.35f:0)-(Time.time<calmUntil?.6f:0) is var t&&t>0?t:0;

    void UseTool(){
        if(Input.GetKeyDown(KeyCode.R)&&(tool==2||tool==3)){Reload();return;}
        if(tool==1&&Input.GetMouseButtonDown(0))Swing();
        else if(tool==2&&Input.GetMouseButtonDown(0)||tool==3&&Input.GetMouseButtonDown(0))Fire();
        else if(tool==4)Consume(Input.GetMouseButton(0),Input.GetMouseButtonDown(0));
        else if(tool==5&&Input.GetMouseButtonDown(0))OfferBag();
        else if(tool==6)RodInput();
    }
    void Swing(){
        if(Time.time-swingAt<.62f)return;
        swingAt=Time.time;swingLanded=false;
        Share(new Packet{op="swing",point=cam.transform.forward});
        PlayAt("whoosh",pos+Vector3.up,.7f,.9f);
    }
    // Contact happens a beat after the click, when the bat is actually in front of the face.
    // Somebody behind a counter still has a head, and a lamp post hides nobody.
    static bool Hidden(Vector3 eye,Vector3 chest){
        var side=Vector3.Cross(Vector3.up,chest-eye).normalized*.3f;
        bool Shut(Vector3 to)=>Physics.Linecast(eye,to,Solid,QueryTriggerInteraction.Ignore);
        return Shut(chest)&&Shut(chest+Vector3.up*.42f)&&Shut(chest+side)&&Shut(chest-side);
    }
    void SwingTick(){
        if(swingLanded||Time.time-swingAt<.15f||Time.time-swingAt>.4f)return;
        swingLanded=true;
        var eye=cam.transform.position;var ahead=cam.transform.forward;
        int hits=0,worst=0;
        foreach(var b in Bodies(eye,2.7f)){
            var to=b.at-eye;to.y*=.5f;
            if(to.magnitude>2.45f||Vector3.Dot(to.normalized,ahead)<.55f||b.code<900&&Hidden(eye,b.at))continue;
            Strike(b.code,ahead*7.5f+Vector3.up*3.6f,b.code<4?2.6f:4.2f,1);
            worst=Max(worst,Crime(b.code));hits++;
        }
        var crate=NearestHeavy(2.6f,LostCrate);
        if(crate!=null){hits++;PryCrate(crate,.4f);}
        if(hits==0&&Physics.Raycast(eye,ahead,out var wall,2,Solid,QueryTriggerInteraction.Ignore)){
            int still=city.ParkedOf(wall.collider);
            if(still>=0){PlayAt("crash_soft",wall.point,.7f,1.3f);Fx.Sparks(wall.point,wall.normal,8);TripAlarm(still);}
            else{Fx.Chips(wall.point,wall.normal,"cbb79a",5);PlayAt("put_wood",wall.point,.8f);}
            shake=Max(shake,.35f);
        }
        if(hits>0){PlayAt("bat",eye+ahead,1);shake=Max(shake,.55f);if(worst>0)Request("fire",10+worst);}
    }
    void Reload(){
        int pool=tool==2?state.ammo:state.shells;
        if(reloadUntil>Time.time||chamber[tool]>=Min(Rounds[tool],pool))return;
        reloadUntil=Time.time+ReloadTime;PlayAt("reload",pos+Vector3.up,.8f);
    }
    void Fire(){
        if(Time.time<readyAt||reloadUntil>Time.time)return;
        int k=tool,pool=k==2?state.ammo:state.shells;
        chamber[k]=Min(chamber[k],pool);
        if(chamber[k]<=0){
            PlayAt("dryfire",pos+Vector3.up,.8f);readyAt=Time.time+.3f;
            if(pool>0)Reload();else Toast("Out of "+(k==2?"rounds":"shells")+". Ridgeline Arms sells more.");
            return;
        }
        chamber[k]--;readyAt=Time.time+(k==2?.32f:.82f);
        var eye=cam.transform.position;var ahead=cam.transform.forward;
        float spread=(k==3?.075f:.008f)+Tremble*.05f+(new Vector2(body.velocity.x,body.velocity.z).magnitude>1?.012f:0);
        int worst=0;Vector3 end=eye+ahead*90;
        var struck=new Dictionary<int,int>();
        for(int i=0;i<(k==3?8:1);i++){
            var dir=(ahead+cam.transform.TransformDirection(Random.insideUnitCircle*spread)).normalized;
            float far=k==3?46:120;
            bool wall=Physics.Raycast(eye,dir,out var h,far,Solid,QueryTriggerInteraction.Ignore);
            if(wall)far=h.distance;
            int code=FirstBody(eye,dir,far,out var at);
            if(code>=0){struck[code]=struck.TryGetValue(code,out int n)?n+1:1;end=at;}
            else if(wall){end=h.point;Fx.Sparks(h.point,h.normal,k==3?3:7);if(i==0)PlayAt("ricochet",h.point,.5f);if(i==0&&city.ParkedOf(h.collider)>=0)TripAlarm(city.ParkedOf(h.collider));}
        }
        foreach(var s in struck){
            Strike(s.Key,ahead*(k==3?5+s.Value*1.1f:6)+Vector3.up*(k==3?3.2f:2),s.Key<4?3:5,k==3?s.Value:2);
            worst=Max(worst,Crime(s.Key));
        }
        Share(new Packet{op="shot",tool=k,point=eye+ahead*.7f+cam.transform.right*.16f-Vector3.up*.12f,actor=end});
        Request("fire",k*10+worst);
        kick=1;pitch-=k==3?5.5f:2.6f;yaw+=Random.Range(-1f,1f)*(k==3?2:1);shake=Max(shake,k==3?.8f:.45f);
        // A shotgun is a bad idea on tired legs or in mid-air.
        if(k==3){
            shove-=Vector3.ProjectOnPlane(ahead,Vector3.up).normalized*6.5f;
            if(!body.isGrounded||Weary>Wrecked)Topple(ownId,-ahead*6+Vector3.up*3,2);
        }
    }
    void ShowShot(Packet e){
        var dir=(e.actor-e.point).normalized;
        Fx.Muzzle(e.point,dir,e.tool==3?1.6f:1);
        Fx.Tracer(e.point,e.actor);
        if(e.tool==3)for(int i=0;i<4;i++)Fx.Tracer(e.point,e.point+(dir+Random.insideUnitSphere*.07f)*Vector3.Distance(e.point,e.actor));
        PlayAt(e.tool==3?"shotgun":"revolver",e.point,1);
        var a=e.id==ownId?null:Avatar(e.id);
        if(a)a.Nudge(-dir,e.tool==3?1.6f:.8f);
        city.Panic(e.point,38);
        if(!client)Startle(e.point,85);
        Witness("shot",e.point);
    }

    // ---------- who can be hit ----------
    Resident Body(int code){
        if(code<0)return null;
        if(code<4)return Avatar(code);
        if(code>=1000)return code-1000<city.people.Count?city.people[code-1000].GetComponent<Resident>():null;
        if(code>=900)return null;
        if(code>=800)return city.Customer(code-800);
        if(code>=700)return code-700<city.neighbors.Length?city.neighbors[code-700]:null;
        if(code>=600)return city.Worker(code-600);
        return code>=500&&code-500<officers.Length?officers[code-500].actor:null;
    }
    static int Crime(int code)=>code<4||code>=900&&code<1000?0:code>=500&&code<600?2:1;
    // Everyone near a point with a chest height to aim at. Beasts are smaller or larger, so they bring their own.
    IEnumerable<(int code,Vector3 at)> Bodies(Vector3 near,float range){
        float r=range*range;
        bool Close(Resident a)=>a&&a.gameObject.activeInHierarchy&&(a.transform.position-near).sqrMagnitude<r+9;
        Vector3 Chest(Resident a)=>a.Down?a.Pelvis:a.transform.position+Vector3.up*1.15f*a.transform.localScale.y;
        foreach(int id in Crewmates().ToArray()){var a=Avatar(id);if(Close(a))yield return (id,Chest(a));}
        for(int i=0;i<officers.Length;i++)if(Close(officers[i].actor))yield return (500+i,Chest(officers[i].actor));
        for(int i=0;i<city.Workers;i++){var a=city.Worker(i);if(Close(a)&&Array.IndexOf(city.neighbors,a)<0)yield return (600+i,Chest(a));}
        for(int i=0;i<city.neighbors.Length;i++)if(Close(city.neighbors[i]))yield return (700+i,Chest(city.neighbors[i]));
        foreach(var c in city.Customers)if(Close(c.Value))yield return (800+c.Key,Chest(c.Value));
        foreach(var b in beasts)if((b.at-near).sqrMagnitude<r+9)yield return (900+b.id%100,b.at+Vector3.up*BeastHeight[b.kind-Rabbit]);
        for(int i=0;i<city.people.Count;i++){
            var t=city.people[i];
            if(t.gameObject.activeSelf&&(t.position-near).sqrMagnitude<r+9)yield return (1000+i,Chest(t.GetComponent<Resident>()));
        }
    }
    int FirstBody(Vector3 from,Vector3 dir,float range,out Vector3 at){
        int best=-1;float nearest=range;at=from;
        foreach(var b in Bodies(from,range))for(int k=-1;k<=1;k++){
            bool beast=b.code>=900&&b.code<1000;
            var p=b.at+Vector3.up*(beast?0:k*.42f);
            float along=Vector3.Dot(p-from,dir);
            if(along<.3f||along>nearest||(from+dir*along-p).sqrMagnitude>(beast?.3f:.115f))continue;
            nearest=along;best=b.code;at=from+dir*along;
        }
        return best;
    }
    void Strike(int code,Vector3 velocity,float seconds,int damage){
        if(code>=900&&code<1000){Request("wound",code*100+Min(damage,9),velocity);return;}
        if(code>=500)Remember(code,-1);
        Share(new Packet{op="knock",rot=code,point=velocity,angle=seconds});
    }
    void KnockLocal(int code,Vector3 velocity,float seconds){
        if(code==ownId){KnockSelf(velocity,seconds);return;}
        var a=Body(code);
        if(!a||!a.gameObject.activeInHierarchy)return;
        a.Flop(velocity,seconds);
        PlayAt("hit",a.Pelvis,.9f);PlayAt("grunt",a.Pelvis,.8f,.85f+code%7*.06f);Fx.Stars(a.Crown);
        if(code>=500)Witness("hurt",a.Pelvis);
    }
    // Somebody saw something. The people layer decides what they shout.
    void Witness(string kind,Vector3 at)=>CrowdReact(kind=="hurt"?"shot":kind is "barge" or "bump"?"bump":kind,at);

    // ---------- smokes and drinks ----------
    float dragging,drinkAt=-1,calmUntil,flashUntil,highUntil,boostUntil,jitters,pep;
    int puffs,puffKind,coughs,drinksToday,nightSeen=-1;
    void Boost(float seconds)=>boostUntil=Max(boostUntil,Time.time+seconds);
    // Hold to inhale, let go to breathe out. The greedy pay for it.
    void Consume(bool holding,bool pressed){
        if(pocket>=3){
            if(pressed&&drinkAt<0&&PocketCount(pocket)>0){
                drinkAt=Time.time;PlayAt("gulp",pos+Vector3.up*1.4f,.8f);
            }
            return;
        }
        if(pressed&&dragging<=0){
            if(puffs<=0||puffKind!=pocket){
                if(PocketCount(pocket)<=0){Toast("Out of those");return;}
                Request("smoke",pocket);puffs=pocket==1?6:4;puffKind=pocket;PlayAt("lighter",pos+Vector3.up*1.4f,.7f);
                Share(new Packet{op="light",tool=PocketModel[pocket]});
            }
            dragging=.01f;PlayAt("inhale",pos+Vector3.up*1.5f,.6f);
        }
        if(dragging<=0)return;
        if(holding){dragging+=Time.deltaTime;if(dragging<3)return;}
        float drag=dragging;dragging=0;
        if(drag<.25f)return;
        puffs--;
        Share(new Packet{op="puff",tool=pocket,point=cam.transform.position+cam.transform.forward*.35f-Vector3.up*.09f,actor=cam.transform.forward*Lerp(.7f,1.5f,drag/3)});
        PlayAt("exhale",pos+Vector3.up*1.5f,.6f);
        float good=Clamp01(drag/1.6f);
        if(pocket==0)calmUntil=Max(calmUntil,Time.time+25*good+15);
        if(pocket==1){flashUntil=Max(flashUntil,Time.time+60*good);calmUntil=Max(calmUntil,Time.time+12);}
        if(pocket==2)highUntil=Max(highUntil,Time.time)+18*good;
        if(drag>2.4f){
            coughs++;PlayAt("cough",pos+Vector3.up*1.5f,1);shake=Max(shake,.7f);
            if(coughs%3==0){Topple(ownId,cam.transform.forward*2+Vector3.up,1.8f);Toast("Too much. Way too much");}
        }
        if(puffs<=0){Share(new Packet{op="light",tool=0});if(PocketCount(pocket)<=0&&!SlotReady(4))tool=0;}
    }
    void DrinkTick(){
        if(drinkAt<0||Time.time-drinkAt<1.1f)return;
        drinkAt=-1;
        bool can=pocket==4;
        Request("drink",can?1:0);
        // The first cup helps most. By the fourth it is mostly shaking.
        pep+=(can?7:4)*Pow(.72f,drinksToday++);
        if(can)Boost(20);
        if(drinksToday>=4)jitters=Min(1.4f,jitters+.45f);
        PlayAt("can",pos+Vector3.up,.5f);
        Toast((can?"Wired":"Awake")+"   /   "+(drinksToday>=4?"Your hands won't stop shaking":RoundToInt(Max(0,Limit-Weary))+" h before you drop"));
        if(!SlotReady(4))tool=0;
    }

    // ---------- street sales ----------
    int Passerby(float range){
        int best=-1;float near=range;
        for(int i=0;i<city.people.Count;i++){
            var t=city.people[i];
            if(!t.gameObject.activeSelf)continue;
            float d=Distance(t.position);
            if(d<near&&Vector3.Dot(cam.transform.forward,(t.position+Vector3.up*1.3f-cam.transform.position).normalized)>.75f&&!Body(1000+i).Down){near=d;best=i;}
        }
        return best;
    }
    void OfferBag(){
        int who=Passerby(3);
        if(who<0){Toast("Walk up to somebody first");return;}
        Request("offer",who*100+strainPick*10+(Time.time<flashUntil?1:0),pos);
        if(state.BagTotal<=0)tool=0;
    }
    // Everyone sees how the deal went: 1 sold, 2 no thanks, 3 calling it in.
    void ShowDeal(Packet e){
        var a=Body(e.rot);
        if(!a||!a.gameObject.activeInHierarchy)return;
        city.Hail(e.rot-1000,e.tool==3?1.2f:2);
        a.Play(e.tool==1?Motion.Nod:Motion.No,1,true);
        if(e.tool==1)PlayAt("cash",a.transform.position+Vector3.up,.8f);
        if(e.tool==3){city.Panic(a.transform.position,4);PlayAt("whistle",a.transform.position+Vector3.up*1.5f,1);}
    }

    // ---------- a bar, a moving marker and one key: snipping, wrenching, prying ----------
    Action<int> skillDone;
    string skillName,skillHit,skillMiss;
    int skillNeed,skillGot,skillLost;
    float skillPace,skillWidth,skillZone,skillStart;
    Vector3 skillSpot;
    bool Busy=>skillDone!=null;
    float SkillMark=>PingPong((Time.time-skillStart)*skillPace,1);
    void Skill(string name,int need,float pace,float width,string hit,string miss,Action<int> done){
        skillName=name;skillNeed=need;skillGot=skillLost=0;skillPace=pace;skillWidth=width;skillHit=hit;skillMiss=miss;skillDone=done;
        skillStart=Time.time;skillZone=Random.Range(.25f,.8f);skillSpot=pos;ScreenPage("");
    }
    void SkillTick(bool press){
        if(!Busy)return;
        if(Distance(skillSpot)>2.2f||selfDown||Driving){skillDone=null;return;}
        if(!press)return;
        if(Abs(SkillMark-skillZone)<skillWidth*(1-.3f*Clamp01(Tremble))){
            skillGot++;PlayAt(skillHit,pos+cam.transform.forward,.9f,1+skillGot*.05f);skillZone=Random.Range(.15f,.85f);skillPace*=1.09f;
        }else{
            skillLost++;PlayAt(skillMiss,pos+cam.transform.forward,.8f);shake=Max(shake,.4f);
            Fx.Sparks(cam.transform.position+cam.transform.forward*.8f-Vector3.up*.2f,-cam.transform.forward,6);
        }
        if(skillGot>=skillNeed){var done=skillDone;skillDone=null;done(skillLost);}
        else if(skillLost>=4){
            skillDone=null;Topple(ownId,-cam.transform.forward*4+Vector3.up*3,2.2f);Toast("That got away from you");
        }
    }

    // ---------- looking at things that are not loot ----------
    float pour=-1;int pourPot=-1;
    bool InFront(Vector3 at,float range,float height=.9f){
        if(Distance(at)>range)return false;
        var to=new Vector3(at.x,Region.Ground(at.x,at.z)+height,at.z)-cam.transform.position;
        return Vector3.Dot(to.normalized,cam.transform.forward)>.72f;
    }
    bool Offer(string what,string label,string note=null,int id=-1){action=what;prompt=label;aimLabel=note;target=id;return true;}
    bool AimHeld(){
        if(Busy){prompt=null;action="skill";return true;}
        if(Hauling!=null)return AimHaul();
        if(carrying>=0)return Offer("friend","Throw "+CrewName(carrying),"G  Set down gently");
        return AimCrew();
    }
    // Two rows in the house: the pot closest to the middle of the view wins.
    bool Occupied(int i){
        float Off(int k){var p=PotSpot(k);p.y=Region.Ground(p.x,p.z)+(k<4?.95f:.5f);return Vector3.Angle(p-cam.transform.position,cam.transform.forward);}
        float mine=Off(i);
        for(int k=0;k<state.pots.Count;k++)if(k!=i&&InFront(PotSpot(k),2.2f,k<4?.95f:.5f)&&Off(k)<mine)return true;
        return false;
    }
    bool AimStreet(){
        if(AimHeavy())return true;
        if(tool==7){int spot=SpotNear(1.6f);if(spot>=0)return Offer("dig","Dig here",spot>=12?"Something sleeps close to this one":"The detector is certain",spot);}
        if(Distance(FishStall)<3.4f){
            var lot=state.FishNear(pos);
            return Offer("fish",lot.Count==0?"Talk to Marge":"Sell "+lot.Count+" fish   "+Goods.Cash(lot.Sum(state.FishValue)),lot.Count==0?"Marge buys whatever still smells of water":state.FishDemand<1?"She has plenty today, so she pays less":null);
        }
        if(tool==5){
            int who=Passerby(3);
            if(who>=0)return Offer("offer","Offer a bag of "+Strains[strainPick].name,"About "+Goods.Cash(state.StreetPrice(strainPick))+(Time.time<flashUntil?"  ·  the cigar helps":""),who);
        }
        for(int i=0;i<state.pots.Count;i++){
            if(!InFront(PotSpot(i),2.2f,i<4?.95f:.5f)||Occupied(i))continue;
            var p=state.pots[i];
            if(p.strain<0){
                if(state.seeds.Sum()==0)return Offer("pot","Empty pot","Cedar Garden Supply sells seeds",i);
                while(state.seeds[seedPick]==0)seedPick=(seedPick+1)%3;
                return Offer("pot","Plant "+Strains[seedPick].name,state.seeds.Count(n=>n>0)>1?"T  Another seed":null,i);
            }
            if(p.growth>=1)return Offer("pot","Harvest "+Strains[p.strain].name,"Clean cuts mean better bags",i);
            float left=(1-p.growth)*Strains[p.strain].hours;
            return Offer("pot","Hold to water",RoundToInt(p.growth*100)+"% grown  ·  "+(p.water<=0?"dry, not growing":CeilToInt(left)+" h left"),i);
        }
        if(InFront(PackTable,1.9f,.95f))return Offer("table","Packing table",state.buds.Sum()+" loose  ·  "+state.BagTotal+" bagged");
        if(state.NearBed(pos)&&(InFront(Bed,2.6f,.7f)||state.Owns(0)&&InFront(HouseBed,2.6f,.7f)))return Offer("sleep","Go to bed",state.awake<8?"Not tired yet":"Up for "+FloorToInt(state.awake)+" h");
        foreach(var w in state.wrecks){
            if(Distance(w.pos)>3.6f||Vector3.Dot((w.pos+Vector3.up*.8f-cam.transform.position).normalized,cam.transform.forward)<.6f)continue;
            if(state.OnCall(w))return Offer("wreck","Talk to "+StrandedOf(state).name,w.state==2?"On the hitch  ·  "+Goods.Cash(state.CallDue):"Broken down  ·  "+Goods.Cash(state.callPay),w.id);
            return Offer("wreck",TownState.Cars[w.model].name,w.state==0?"For sale  ·  "+Goods.Cash(Asking(w)):w.state==2?"On the hitch":"Worth "+Goods.Cash(Value(w)),w.id);
        }
        for(int i=0;i<Vendors.Length;i++)if(InFront(Vendors[i].at,2.2f,1.2f)){
            int k=Vendors[i].kind;
            return Offer("vend",Drinks[k]+"   "+Goods.Cash(DrinkCost[k]),k==0?"Keeps you up about 4 h":"Keeps you up about 7 h",i);
        }
        foreach(var p in Pumps)if(Distance(p)<3.4f&&driver<0){
            return Offer("pump",state.burned<2?"Tank is full":"Fill the tank   "+Goods.Cash(CeilToInt(state.burned*.7f)),"The pickup has to stand next to the pump");
        }
        if(state.flat!=0&&Distance(state.truck)<3.3f&&driver<0)return Offer("tire","Change the flat","Takes one repair part  ·  "+state.parts+" left");
        for(int i=0;i<Ventures.Length;i++)if(Distance(Ventures[i].at)<3.4f){
            var v=state.Venture(i);
            return Offer("venture",Ventures[i].name,v.level==0?"For sale  ·  "+Goods.Cash(state.VenturePrice(i)):"Till "+Goods.Cash(FloorToInt(v.till))+"  ·  stock "+RoundToInt(v.supply)+"%",i);
        }
        if(!state.Owns(1)&&Abs(pos.x-Warehouse.x)<9&&pos.z>Warehouse.z+5&&pos.z<Warehouse.z+10)return Offer("deed",Deeds[1].name,"For sale  ·  "+Goods.Cash(Deeds[1].price),1);
        if(state.Owns(1)&&InFront(WarehouseShelf,3.2f,1.1f))return Offer("shelf",state.Owns(1)?"Warehouse shelves":"Warehouse for sale",state.Owns(1)?state.finds.Count(o=>o.source==Shelf)+" / "+ShelfSpace+" stored":Goods.Cash(Deeds[1].price));
        if(!state.Owns(0)&&Distance(House)<10.5f&&pos.z>House.z)return Offer("deed","Millbrook bungalow","For sale  ·  "+Goods.Cash(Deeds[0].price),0);
        if(Distance(Poacher)<3.6f){
            int n=state.heavy.Count(h=>h.kind>=Rabbit&&h.kind<=Bear&&(h.cargo&&(state.truck-Poacher).sqrMagnitude<256||!h.cargo&&(h.pos-Poacher).sqrMagnitude<81));
            if(MessageFor("silas")||state.CanGive(People.Of("silas"),pos))return Offer("poach","Talk to Silas",null);
            return Offer("poach",n==0?"Talk to Silas":"Sell "+n+(n==1?" animal":" animals"),n==0?"He buys what you drag out of the woods":null);
        }
        return AimFun();
    }
    bool UseStreet(){
        switch(action){
            case "skill":return true;
            case "friend":if(carrying>=0)ThrowFriend(false);else FriendAction(false);return true;
            case "heavy":Request("grip",target,pos);return true;
            case "haul":HaulKey();return true;
            case "offer":OfferBag();return true;
            case "pot":UsePot();return true;
            case "vend":Request("vend",target);return true;
            case "pump":if(state.burned>=2){PlayAt("water",pos+Vector3.up*.5f,.8f);Request("fuel");}return true;
            case "tire":if(state.parts<1)Request("tire");else Skill("Lug nuts",4,1.1f,.12f,"wrench","scrape",_=>Request("tire"));return true;
            case "fish":TalkTo(492);return true;
            case "dig":{int spot=target;Skill("Digging",4,1.05f,.13f,"seed","scrape",lost=>Request("dig",spot,V(lost,0,0)));return true;}
            case "poach":if(prompt=="Talk to Silas")TalkTo(490);else Request("poach");return true;
            case "crate":return true;
            case "table":case "sleep":case "wreck":case "venture":case "shelf":case "deed":
                selected=target;sleepHours=8;ScreenPage(action);return true;
        }
        return UseFun();
    }
    void UsePot(){
        var p=state.pots[target];
        if(p.strain<0){if(state.seeds[seedPick]>0){PlayAt("seed",PotSpot(target)+Vector3.up,.8f);Request("plant",target*10+seedPick);}else Request("plant",target*10+seedPick);return;}
        if(p.growth>=1){int pot=target;Skill("Trim the plant",3,.95f,.13f,"snip","scrape",lost=>Request("harvest",pot,V(3-lost,0,0)));return;}
        pour=p.water;pourPot=target;PlayAt("water",PotSpot(target)+Vector3.up,.8f);
    }
    // The can keeps running while E is held. Stop in the green, not after it.
    void PourTick(float dt){
        if(pour<0)return;
        pour+=dt*.42f;
        bool stop=!Input.GetKey(KeyCode.E)||pour>1.2f||action!="pot"||selfDown;
        if(Random.value<dt*18)Fx.Splash(PotSpot(pourPot)+Vector3.up*(pourPot<4?.86f:.42f),1);
        if(!stop)return;
        Request("water",pourPot,V(pour,0,0));pour=-1;
    }

    // ---------- per frame ----------
    void StreetTick(float dt){
        if(nightSeen!=state.nights){nightSeen=state.nights;pep=0;drinksToday=0;}
        jitters=MoveTowards(jitters,0,dt/70);
        if(!SlotReady(tool))tool=0;
        if(reloadUntil>0&&Time.time>reloadUntil){reloadUntil=0;if(tool==2||tool==3)chamber[tool]=Min(Rounds[tool],tool==2?state.ammo:state.shells);}
        SwingTick();DrinkTick();PourTick(dt);ToolTick(dt);RodTick(dt);GeyserTick(dt);FunTick(dt);
        city.RefreshHome(state);city.RefreshWrecks(state);city.RefreshCustomers(state);city.Steam(state,pos);
        var towed=state.wrecks.Find(w=>w.state==2);
        if(towed!=null){city.Tow(towed,city.pickup.position,city.pickup.rotation,!towing);towing=true;}else towing=false;
        CallTick(dt);AuctionTick();
    }
    bool towing;
    // Leaving town puts away everything the host was moving.
    void ClearStreet(){
        ClearLures();FunClear();
        foreach(var l in loads.Values)if(l.t)Destroy(l.t.gameObject);loads.Clear();
        foreach(var b in beasts)if(b.rig.t)Destroy(b.rig.t.gameObject);beasts.Clear();
        foreach(var o in officers){if(o.actor)Destroy(o.actor.gameObject);o.actor=null;}
        if(grip)Destroy(grip.gameObject);gripKind=0;tool=0;puffs=0;skillDone=null;third=false;askWho=-1;pep=0;mobPacket=null;
        piggyback.Clear();carrying=carriedBy=-1;selfDown=false;act=0;
    }
    // Keys that work on foot with no page open. Returns true when it swallowed the click.
    bool StreetKeys(){
        if(Busy){SkillTick(Input.GetKeyDown(KeyCode.E)||Input.GetMouseButtonDown(0));return true;}
        if(FunKeys())return true;
        for(int i=0;i<8;i++)if(Input.GetKeyDown(KeyCode.Alpha1+i))PickTool(i);
        if(Input.GetKeyDown(KeyCode.Z)){Topple(ownId,walkVelocity*1.25f+Vector3.up*2.4f,1.6f);return true;}
        if(Input.GetKeyDown(KeyCode.V)){third=!third;lookBoom=1;}
        if(Input.GetKeyDown(KeyCode.C))Gesture(1);
        if(Input.GetKeyDown(KeyCode.T)&&action!="pot"&&action!="bed")Gesture(3);
        if(Input.GetKeyDown(KeyCode.LeftControl))Gesture(2);
        if(act==2&&(Input.GetAxisRaw("Horizontal")!=0||Input.GetAxisRaw("Vertical")!=0))act=0;
        if(Input.GetKeyDown(KeyCode.G)){
            if(carrying>=0){ThrowFriend(true);return true;}
            if(action=="friend"){FriendAction(true);return true;}
        }
        if(carrying>=0&&Input.GetMouseButtonDown(0)){ThrowFriend(false);return true;}
        if(action=="pot"&&Input.GetKeyDown(KeyCode.T)&&state.seeds.Sum()>0){do seedPick=(seedPick+1)%3;while(state.seeds[seedPick]==0);}
        if(Hauling!=null){HaulInput();return Input.GetMouseButton(0)||Input.GetMouseButtonUp(0);}
        if(tool>0&&!Input.GetKeyDown(KeyCode.E)){UseTool();return Input.GetMouseButton(0)||Input.GetMouseButtonUp(0)||Input.GetKeyDown(KeyCode.R);}
        return false;
    }
    // Walking pace after everything the player did to themselves.
    float Stride(){
        float k=HaulPace;
        if(carrying>=0)k*=.7f;
        k*=1-.13f*Clamp01((Weary-Tired)/24);
        if(Time.time<boostUntil)k*=1.12f;
        if(jitters>.2f)k*=1.06f;
        return act==2?0:k;
    }
}
