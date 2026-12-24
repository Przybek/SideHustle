using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static Scenery;
using static TownState;
using static UnityEngine.Mathf;
using Random=UnityEngine.Random;

// Things on the street that take a dollar and give very little back: the high striker, prank calls from the
// payphones, a coin pony, capsule machines and four loose cans. The host takes the money and rolls the dice,
// one event tells everybody what happened, and each machine plays it from there.
public partial class TownState {
    public static readonly Vector3 Striker=new Vector3(-414.6f,.064f,72.2f),Pony=new Vector3(-36.6f,.17f,75.3f);
    public const float StrikerYaw=90,PonyYaw=90;
    public static readonly Vector3[] Gumballs={new Vector3(-43.7f,.17f,75.48f),new Vector3(43.7f,.17f,11.48f)};
    // The hoods that StreetLife.cs puts on the kerb. All of them open towards +Z.
    public static readonly Vector3[] Payphones={new Vector3(46,.11f,-7.22f),new Vector3(107,.11f,7.18f),new Vector3(-133,.11f,-56.82f),new Vector3(-133,.11f,71.18f),
        new Vector3(107,.11f,-120.82f),new Vector3(-133,.11f,199.18f),new Vector3(-373,.11f,7.18f)};
    public static readonly Vector3[] CanHomes={new Vector3(36.2f,.11f,-7.5f),new Vector3(-27.5f,.11f,7.5f),new Vector3(-409.6f,.064f,84),new Vector3(125.5f,.11f,71.5f)};
    public const float CanTall=.62f,CanRadius=.21f;
    public const int SwingCost=2,BellPrize=5,CapsuleCost=1,PonyCost=1,CallCost=1,FoundCoins=5;
    public const int BellAt=93,WildAt=16;                       // of 100: rings the bell, takes you with it
    // Capsules
    public const int Sugar=0,Fizz=1,Squeakers=2,Horn=3,Refund=4,Gum=5,Fifty=6;
    static readonly float[] CapsuleOdds={.22f,.17f,.27f,.17f,.1f,.065f,.005f};

    public int toyBells,toyFifties,toyCoins;                    // since midnight: bells rung, bills found, coin returns emptied
    public Vector3[] toyCans;                                   // where the loose cans ended up. Below ground means the sea has it
    partial void ToyEnsure(){
        toyBells=Mathf.Max(0,toyBells);
        if(toyCans==null||toyCans.Length!=CanHomes.Length||toyCans.Any(c=>float.IsNaN(c.x+c.y+c.z)||c==Vector3.zero))toyCans=(Vector3[])CanHomes.Clone();
    }
    partial void ToyMidnight(){toyBells=toyFifties=toyCoins=0;toyCans=(Vector3[])CanHomes.Clone();}
    // Null when the dollar went in, otherwise the reason it did not.
    string Insert(Vector3 actor,Vector3 at,float reach,int cost,string what,string tooFar)=>!Near(actor,at,reach)?tooFar:!Pay(cost,what)?"Need "+Goods.Cash(cost):null;
    // A dollar that comes back is not a sale.
    void HandBack(int n,string why){wallet+=n;Log(why,n);}
    public string ToySwing(int power,Vector3 actor,out bool prize){
        prize=false;
        var no=Insert(actor,Striker,3.6f,SwingCost,"High striker","Step up to the tower");
        if(no!=null)return no;
        if(power<BellAt)return null;
        prize=toyBells++==0;if(prize)HandBack(BellPrize,"Striker prize");
        return null;
    }
    public string ToyCapsule(int machine,Vector3 actor,float roll,out int inside){
        inside=-1;
        if(machine<0||machine>=Gumballs.Length)return "Step up to the machine";
        var no=Insert(actor,Gumballs[machine],2.8f,CapsuleCost,"Capsule","Step up to the machine");
        if(no!=null)return no;
        for(inside=0;inside<Fifty&&roll>=CapsuleOdds[inside];inside++)roll-=CapsuleOdds[inside];
        if(inside==Fifty&&toyFifties++>0)inside=Gum;
        if(inside==Refund)HandBack(CapsuleCost,"Capsule refund");
        if(inside==Fifty)HandBack(50,"Capsule machine");
        return null;
    }
    public string ToyPony(Vector3 actor)=>Insert(actor,Pony,3.4f,PonyCost,"Coin ride","Step up to the pony");
    public string ToyCall(int booth,Vector3 actor)=>booth<0||booth>=Payphones.Length?"Step up to a payphone":Insert(actor,Payphones[booth],3,CallCost,"Payphone","Step up to the phone");
    public bool ToyCoinReturn(){if(toyCoins>0)return false;toyCoins++;HandBack(FoundCoins,"Coin return");return true;}
    public bool CanGone(int i)=>toyCans[i].y<-5;
    // Shops remember a prank, but nobody holds a real grudge over it.
    public void Annoy(int who){if(Mood(who)>-1)Feel(who,-1);}
}

// One loose can on its way. Everything follows from where it started, so all machines agree on where it stops.
public struct CanRoll {
    public Vector3 from,dir;public float far,wall,since;public bool clanked,wet;public float nextNoise;
    public const float Drag=5,Edge=-419.7f;                     // the boardwalk ends here
    public float Speed=>Mathf.Sqrt(2*Drag*far);
    public float Lasts=>Speed/Drag;
    public float Gone(float t){t=Mathf.Min(t,Lasts);return Speed*t-Drag*t*t*.5f;}
    public float When(float s)=>(Speed-Mathf.Sqrt(Mathf.Max(0,2*Drag*(far-Mathf.Min(s,far)))))/Drag;
    public float Along(float s)=>s<=wall?s:Mathf.Max(0,wall-(s-wall)*.3f);
    public Vector3 At(float t)=>from+dir*Along(Gone(t));
    public Vector3 End=>At(Lasts);
}

public partial class Harbor {
    // ---------- shared odds and ends ----------
    readonly List<(float at,System.Action run)> toyLater=new();
    void Soon(float seconds,System.Action run)=>toyLater.Add((Time.time+seconds,run));
    Vector3 ToyPos(int id){
        if(id==ownId)return selfDown&&self?self.Pelvis:pos;
        return dolls.TryGetValue(id,out var d)&&d?d.transform.position:CrewPos(id);
    }
    bool ToyDown(int id)=>id==ownId?selfDown:Avatar(id) is var a&&a&&a.Down;
    static float Flat(Vector3 a,Vector3 b){a.y=b.y=0;return Vector3.Distance(a,b);}
    bool ToyCrewNear(Vector3 at,float r)=>(ownId>=0&&Flat(pos,at)<r)||Crewmates().Any(id=>Flat(CrewPos(id),at)<r);
    int Onlooker(Vector3 at,float r){
        int best=-1;
        for(int i=0;i<city.people.Count;i++){
            var t=city.people[i];
            if(!t.gameObject.activeSelf)continue;
            float d=(t.position-at).sqrMagnitude;
            if(d<r*r&&!Body(1000+i).Down){r=Sqrt(d);best=i;}
        }
        return best;
    }
    float toyReactAt;
    bool ToyReact(Vector3 at,float r,string[] lines,string sound=null){
        if(Time.time<toyReactAt)return false;
        int i=Onlooker(at,r);if(i<0)return false;
        toyReactAt=Time.time+2.2f;
        Bark(1000+i,lines[Random.Range(0,lines.Length)]);
        if(sound!=null)PlayAt(sound,city.people[i].position+Vector3.up*1.6f,.8f);
        return true;
    }
    static readonly string[] StrikerLow={"The bell is up there, in case that helps.","My aunt rang it. She was holding a sandwich.","It's all in the hips. Yours are elsewhere."},
        StrikerWild={"The hammer won that one.","I'd ask for the two dollars back.","Stand clear, it says. You're the reason."},
        StrikerBell={"Oh, look at that. Do it again, I blinked.","Somebody had a good breakfast."},
        PonyLines={"There's a weight limit on that. It's in pounds, not feelings.","My daughter was next. She's four. She'll wait.","That horse has seen a lot, but not this.","How much for him to leave with you?"},
        PonyThrown={"He does that to grown-ups.","Told you. Heels down.","Horse one, you nothing."},
        CanLines={"What did the can do?","Somebody has to pick that up. Not me. But somebody.","Third one this week. Different foot.","I just swept there."},
        SqueakLines={"Is that you or is there a duck?","You're squeaking. Did you know you're squeaking?","Take them off. Please. I live here.","My dog is going to follow you home."},
        BurpLines={"Bless you, I think.","I felt that one in the bench."},
        HornLines={"Whose birthday is it?","It's a Tuesday, pal."},
        CallLines={"I heard all of that.","You do know they write these down.","Ask them if they deliver.","My mother used to do voices too."};

    // ---------- the host answers ----------
    float strikerReady,callReady;
    readonly float[] capsuleReady=new float[8],canReady=new float[8];
    partial void ToyAsk(string op,int id,Vector3 actor,Vector3 at,int who,ref string msg){
        if(!op.StartsWith("toy-",System.StringComparison.Ordinal))return;
        if(Seated(who)){msg="Step out of the pickup first";return;}
        bool hanging=piggyback.ContainsKey(who);
        switch(op){
            case "toy-hit":{
                if(Time.time<strikerReady){msg="Wait for the puck to come down";return;}
                int power=Clamp(id,0,100);
                msg=state.ToySwing(power,actor,out bool prize);
                if(msg!=null)return;
                msg="";strikerReady=Time.time+2.8f;
                Share(new Packet{op="toy-hit",rot=who,tool=power,angle=prize?1:0});
                if(power<WildAt)Soon(.34f,()=>Topple(who,Quaternion.Euler(0,StrikerYaw,0)*V(1.6f,3.1f,2.4f),2.3f));
                return;}
            case "toy-capsule":{
                if(id>=0&&id<Gumballs.Length&&Time.time<capsuleReady[id]){msg="Wait for the last one to drop";return;}
                msg=state.ToyCapsule(id,actor,Random.value,out int inside);
                if(msg!=null)return;
                msg="";capsuleReady[id]=Time.time+2.6f;
                Share(new Packet{op="toy-capsule",rot=who,tool=inside,seat=id});return;}
            case "toy-ride":{
                if(hanging){msg="Not from up there";return;}
                if(ponyRider>=0&&ponyLevel>=3){msg="No faster than this. It is trying";return;}
                if(ponyRider<0&&Time.time<ponyReady){msg="Wait for it to settle down";return;}
                // Riders sit still, so their distance is the saddle's. Everybody else has to walk up.
                msg=state.ToyPony(actor);
                if(msg!=null)return;
                msg="";
                if(ponyRider<0)Share(new Packet{op="toy-ride",rot=who,angle=14});
                else Share(new Packet{op="toy-feed",rot=who,tool=ponyLevel+1,angle=Max(6,ponyUntil-Time.time)});
                return;}
            case "toy-off":msg="";if(ponyRider==who)EndRide(false);return;
            case "toy-kick":msg=KickCan(id,actor,at,who);return;
            case "toy-call":{
                int booth=id/10,place=id%10;
                if(id<0||booth>=Payphones.Length||place>=PrankPlaces.Length){msg="Step up to a payphone";return;}
                if(toyCalls[booth]!=null){msg="Wait for them to finish";return;}
                if(ringing[booth].until>Time.time){msg="Not while it is ringing";return;}
                if(Time.time<callReady){msg="Wait for the dial tone";return;}
                msg=state.ToyCall(booth,actor);
                if(msg!=null)return;
                msg="";callReady=Time.time+1;
                float roll=Random.value;
                PlaceCall(booth,who,0,place,Random.Range(0,PrankPlaces[place].calls.Length),roll<.5f?1:roll<.75f?2:0,0);
                return;}
            case "toy-pick":msg=PickUp(id,actor,who);return;
            case "toy-hang":
                msg="";if(id>=0&&id<toyCalls.Length&&toyCalls[id]!=null&&toyCalls[id].who==who)Share(new Packet{op="toy-hang",tool=id});return;
        }
        msg="Nothing happens";
    }

    // ---------- what everybody sees ----------
    partial void ToyEvent(Packet e){
        if(e.id!=0||e.op==null||city==null||state==null)return;            // only ever announced by the host
        switch(e.op){
            case "toy-hit":Struck(e);break;
            case "toy-capsule":if(e.seat>=0&&e.seat<Gumballs.Length)Dispense(e);break;
            case "toy-ride":
                ponyRider=e.rot;ponyLevel=1;ponyFrom=Time.time;ponyUntil=Time.time+e.angle;jingleAt=0;ponyThrow=0;ponyAsked=false;
                PlayAt("coin_drop",Pony+Vector3.up,.9f);
                if(Mounted){yaw=PonyYaw;pitch=8;swingSince=-1;boothOpen=-1;carryStop();}
                Soon(3,()=>{if(ponyRider>=0)ToyReact(Pony,9,PonyLines,Random.value<.5f?"giggle":null);});
                break;
            case "toy-feed":
                if(ponyRider<0)break;
                ponyLevel=Clamp(e.tool,1,3);ponyUntil=Time.time+e.angle;jingleAt=0;ponyThrow=ponyLevel>=3?Time.time+2.6f:0;
                PlayAt("coin_drop",Pony+Vector3.up,.9f);PlayAt(ponyLevel==3?"boing":"squeak",Pony+Vector3.up,.8f,.7f);
                if(Mounted)Toast(e.rot==ownId?ponyLevel==3?"That was one dollar too many":"It picks up the pace":CrewName(e.rot)+" fed the pony another dollar");
                break;
            case "toy-end":RideOver(e.tool==1);break;
            case "toy-can":StartCan(e);break;
            case "toy-ring":if(e.tool>=0&&e.tool<ringing.Length){ringing[e.tool]=(Time.time+e.angle,0);}break;
            case "toy-call":StartCall(e);break;
            case "toy-hang":if(e.tool>=0&&e.tool<toyCalls.Length&&toyCalls[e.tool]!=null)HangUp(e.tool);break;
            case "toy-after":CallAftermath(e);break;
        }
        void carryStop(){act=2;actUntil=0;}
    }

    // ---------- high striker ----------
    float swingSince=-1,strikeAt=-99,strikeUp;bool strikeWild,malletOut;
    bool Swinging=>swingSince>=0;
    const float MalletFalls=.3f,PuckWeight=11;
    // Lingers at the top and at the bottom, and every bell of the day makes it a little less patient.
    float SwingMark=>.5f-.5f*Cos((Time.time-swingSince)*5.2f*(1+.09f*Min(state.toyBells,6)));
    void LetSwing(float mark){
        swingSince=-1;
        Request("toy-hit",RoundToInt(100*Clamp01(mark-Tremble*.12f*Random.value)));
    }
    static float PuckRise(float up)=>Sqrt(2*(PuckHigh-PuckLow)*up/PuckWeight);
    static float PuckAt(float t,float up){
        float half=PuckRise(up);if(t<=0||t>=half*2)return 0;
        float u=t-half;return up-.5f*PuckWeight*u*u/(PuckHigh-PuckLow);
    }
    void Struck(Packet e){
        int power=Clamp(e.tool,0,100),who=e.rot;bool bell=power>=BellAt,prize=e.angle>.5f,mine=who==ownId;
        strikeAt=Time.time;strikeWild=power<WildAt;strikeUp=strikeWild?0:bell?1:power/100f*.97f;
        var pad=city.toyRoots[0].TransformPoint(V(0,.4f,.34f));var top=city.toyRoots[0].TransformPoint(V(0,4.35f,.1f));
        PlayAt("whoosh",pad+Vector3.up,.9f,.8f);PlayAt("coin_drop",pad,.5f);
        if(strikeWild){
            Soon(MalletFalls+.1f,()=>{PlayAt("put_wood",pad,.8f);if(mine)Toast("The hammer kept going   /   So did you");});
            Soon(1.5f,()=>ToyReact(pad,16,StrikerWild));return;
        }
        float half=PuckRise(strikeUp);
        Later(MalletFalls,"bat",pad);Later(MalletFalls+.02f,"put_metal",pad,.7f);Later(MalletFalls+half*2,"put_wood",pad,.5f);
        Soon(MalletFalls,()=>{Fx.Dust(pad,Vector3.zero,.7f,true);if(Distance(Striker)<6)shake=Max(shake,.12f+.3f*power/100f);});
        Soon(MalletFalls+half,()=>{
            if(mine)Toast(!bell?power+" out of 100":prize?"Rang the bell   /   $5 from the prize box":"Rang the bell   /   The prize box is empty until tomorrow");
            if(!bell){Soon(.7f,()=>{if(power<60)ToyReact(pad,16,StrikerLow);});return;}
            PlayAt("ding",top,1,.8f);PlayAt("bell",top,1);Fx.Sparks(top,Vector3.right,10);
            foreach(string c in new[]{"ffd84a","e8577a","4fa4f6"})Fx.Chips(top,Vector3.right,c,6);
            if(prize)Later(.5f,"applause",pad,.6f);
            Soon(.9f,()=>ToyReact(pad,16,StrikerBell));
        });
    }
    void StrikerTick(){
        if(Swinging&&(selfDown||Driving||page!=""||Distance(Striker)>3.4f||Time.time-swingSince>9)){swingSince=-1;if(!selfDown)Toast("You put the hammer back");}
        float t=Time.time-strikeAt;
        if(!Swinging&&t>4){if(malletOut){malletOut=false;city.MalletRest();city.toyPuck.localPosition=V(0,PuckLow,-.075f);}return;}
        malletOut=true;
        var h=city.toyMallet;
        // Through your own eyes the raised hammer waits beside your head, not in front of it.
        var lift=V(third?0:.62f,.55f,.1f);
        Vector3 hands=V(0,.72f,1.2f);var up=Quaternion.Euler(-125,180,0);var down=Quaternion.Euler(20,180,0);
        if(Swinging){h.SetLocalPositionAndRotation(hands+lift,up*Quaternion.Euler(-14*SwingMark,0,0));city.toyPuck.localPosition=V(0,PuckLow,-.075f);return;}
        if(t<MalletFalls){float k=t/MalletFalls;k*=k;h.SetLocalPositionAndRotation(Vector3.Lerp(hands+lift,hands,k),Quaternion.Euler(Lerp(-125,strikeWild?95:20,k),180,0));}
        else if(strikeWild)h.SetLocalPositionAndRotation(hands+V(0,-.4f*Clamp01((t-MalletFalls)*3),.3f),Quaternion.Euler(Lerp(95,2,Clamp01((t-MalletFalls)*3)),180+70*Clamp01((t-MalletFalls)*3),0));
        else h.SetLocalPositionAndRotation(hands,down*Quaternion.Euler(-7*Max(0,Sin((t-MalletFalls)*18))*Exp(-(t-MalletFalls)*7),0,0));
        city.toyPuck.localPosition=V(0,Lerp(PuckLow,PuckHigh,PuckAt(t-MalletFalls,strikeUp)),-.075f);
    }

    // ---------- coin pony ----------
    int ponyRider=-1,ponyLevel;float ponyFrom,ponyUntil,ponyThrow,ponyReady,ponyPhase,ponySway,jingleAt;bool ponyAsked;
    bool Mounted=>ponyRider>=0&&ponyRider==ownId;
    static readonly float[] PonyPace={0,4.2f,7.6f,13};
    Vector3 PonySeat(float face)=>city.toyPony.TransformPoint(Saddle)+Quaternion.Euler(0,face,0)*V(0,0,.3f)-Vector3.up*.47f;
    void EndRide(bool thrown){
        int who=ponyRider;if(who<0)return;
        Share(new Packet{op="toy-end",tool=thrown?1:0});
        if(thrown)Topple(who,V(Random.Range(.6f,2.2f),4.9f,-4.2f),2.5f);
    }
    void RideOver(bool thrown){
        bool mine=Mounted;ponyRider=-1;ponyReady=Time.time+1.5f;ponyThrow=0;
        // Nobody gets launched out of the inside of a solid box.
        city.toyPonyHull.enabled=!thrown;if(thrown)Soon(1.4f,()=>{if(!Mounted)city.toyPonyHull.enabled=true;});
        if(thrown){PlayAt("boing",Pony+Vector3.up,1);Later(.15f,"whoosh",Pony+Vector3.up);Soon(1.6f,()=>ToyReact(Pony,14,PonyThrown,"giggle"));}
        else PlayAt("click",Pony+Vector3.up,.8f,.7f);
        if(!mine)return;
        act=0;
        if(thrown||selfDown||Driving||carriedBy>=0)return;
        Teleport(Pony+V(0,0,-1.35f));Toast("Ride over   /   Your knees need a minute");
    }
    void PonyTick(float dt){
        bool on=ponyRider>=0;
        ponySway=MoveTowards(ponySway,on?.55f+.2f*ponyLevel:0,dt*1.2f);
        if(ponySway>0){
            ponyPhase+=dt*(on?PonyPace[ponyLevel]:PonyPace[1]);
            city.toyPony.localPosition=PonyPivot+Vector3.up*(.07f*ponySway*Sin(ponyPhase));
            city.toyPony.localRotation=Quaternion.Euler(9.5f*ponySway*Cos(ponyPhase),0,ponyLevel==3?3*Sin(ponyPhase*1.7f)*ponySway:0);
        }
        if(!on)return;
        if(Time.time>=jingleAt){float pace=ponyLevel==1?1:ponyLevel==2?1.3f:1.75f;jingleAt=Time.time+4/pace;PlayAt("ride_jingle",Pony+Vector3.up*.8f,.9f,pace);}
        if(ponyLevel==3&&Random.value<dt*9)Fx.Sparks(Pony+Vector3.up*.35f,Vector3.up,2);
        if(!client){
            float away=Time.time-ponyFrom>1.2f?Flat(ToyPos(ponyRider),Pony):0;
            if(ponyThrow>0&&Time.time>=ponyThrow){EndRide(true);return;}
            if(Time.time>=ponyUntil||away>3.6f||ToyDown(ponyRider)||Seated(ponyRider)){EndRide(false);return;}
        }
        if(!Mounted){city.toyPonyHull.enabled=true;return;}
        if(selfDown||Driving||carriedBy>=0){if(!ponyAsked){ponyAsked=true;Request("toy-off");}return;}
        // The rider goes where the saddle goes. Walking, jumping and gravity are off the table until it stops.
        city.toyPonyHull.enabled=false;act=2;actUntil=0;
        walkVelocity=shove=Vector3.zero;vertical=0;fallSpeed=0;jumpUntil=-1;
        body.enabled=false;body.transform.position=PonySeat(yaw);body.enabled=true;
        if(!third)Look();
    }

    // ---------- capsules ----------
    sealed class Squeaky{public int who,steps;public float until,walked;public Vector3 at;}
    readonly List<Squeaky> squeaky=new();
    float capsuleAt=-9;int capsuleBy=-1,capsuleFrom;
    static readonly string[] CapsuleSays={"A sugar tablet the size of a coat button","Fizzy powder. It wants out","Stick-on squeakers. They are already on your shoes","A party horn, lightly used",
        "Your own dollar, folded very small","One gumball. It has been in there since spring","A fifty dollar bill. Put it away quickly"};
    void Dispense(Packet e){
        int who=e.rot,kind=Clamp(e.tool,0,CapsuleSays.Length-1);
        var at=Gumballs[e.seat];bool mine=who==ownId;
        capsuleAt=Time.time+1.5f;capsuleBy=who;capsuleFrom=e.seat;
        PlayAt("coin_drop",at+Vector3.up*.8f,.9f);Later(.35f,"gumball",at+Vector3.up*.8f);
        Soon(2.1f,()=>{
            var mouth=ToyPos(who)+Vector3.up*1.5f;if(mouth.x>9000)return;
            Fx.Chips(mouth-Vector3.up*.3f,Vector3.up,"d8443c",4);PlayAt("click",mouth,.7f);
            if(mine)Toast("Capsule   /   "+CapsuleSays[kind]);
            switch(kind){
                case Sugar:PlayAt("gulp",mouth,.8f);if(mine){Boost(25);dip_.v+=1;}break;
                case Fizz:PlayAt("gulp",mouth,.7f);Soon(.9f,()=>{var m=ToyPos(who)+Vector3.up*1.5f;PlayAt("burp",m,1);if(mine)shake=Max(shake,.35f);ToyReact(m,7,BurpLines);});break;
                case Squeakers:
                    squeaky.RemoveAll(s=>s.who==who);squeaky.Add(new Squeaky{who=who,until=Time.time+60,at=ToyPos(who)});PlayAt("squeak",mouth-Vector3.up*1.4f,1);break;
                case Horn:PlayAt("party_horn",mouth,1);foreach(string c in new[]{"ffd84a","e8577a","4fa4f6"})Fx.Chips(mouth+Vector3.up*.2f,Vector3.up,c,5);Soon(1.2f,()=>ToyReact(mouth,9,HornLines));break;
                case Refund:PlayAt("coin",mouth,.8f);break;
                case Fifty:PlayAt("win",mouth,.8f);PlayAt("paper",mouth,.8f);break;
                default:PlayAt("gulp",mouth,.6f);break;
            }
        });
    }
    void SqueakTick(){
        for(int i=squeaky.Count-1;i>=0;i--){
            var s=squeaky[i];
            if(Time.time>s.until){squeaky.RemoveAt(i);if(s.who==ownId)Toast("The squeakers gave out   /   The street is grateful");continue;}
            var p=ToyPos(s.who);float d=Flat(p,s.at);s.at=p;
            if(d>3||Seated(s.who)||ToyDown(s.who)||piggyback.ContainsKey(s.who)||s.who==ponyRider)continue;
            s.walked+=d;
            if(s.walked<.8f)continue;
            s.walked=0;s.steps++;
            PlayAt("squeak",p,.85f,s.steps%2==0?1.06f:.92f);
            if(s.steps%14==5)ToyReact(p,7,SqueakLines);
        }
    }
    void CapsuleTick(){
        var c=city.toyCapsule;float t=Time.time-capsuleAt;
        bool show=capsuleBy>=0&&t>0&&t<.6f;
        if(c.gameObject.activeSelf!=show)c.gameObject.SetActive(show);
        if(!show)return;
        var from=Gumballs[capsuleFrom]+V(0,.6f,-.25f);var to=ToyPos(capsuleBy)+Vector3.up*1.15f;
        c.position=Vector3.Lerp(from,to,SmoothStep(0,1,t/.6f))+Vector3.up*(.25f*Sin(t/.6f*PI));c.rotation=Quaternion.Euler(t*500,40,0);
    }

    // ---------- loose cans ----------
    readonly CanRoll?[] rolls=new CanRoll?[CanHomes.Length];
    readonly Vector3[] canShown=new Vector3[CanHomes.Length];
    readonly RaycastHit[] canHits=new RaycastHit[12];
    static float CanFloor(Vector3 at)=>at.x<-406?.064f:.11f+Region.Ground(at.x,at.z);
    // How far a kicked can would like to go, and what it meets on the way.
    CanRoll AimCan(Vector3 from,Vector3 dir,float far){
        float wall=far;
        int n=Physics.SphereCastNonAlloc(from+Vector3.up*(CanRadius+.12f),CanRadius,dir,canHits,far,Solid,QueryTriggerInteraction.Ignore);
        for(int i=0;i<n;i++)if(canHits[i].distance>0&&!(canHits[i].collider is CharacterController)&&canHits[i].normal.y<.7f)wall=Min(wall,canHits[i].distance);
        // Kerbs keep them out of the traffic.
        for(float s=.25f;s<wall;s+=.25f){var p=from+dir*s;if(Region.RoadAt(p.x,p.z)){wall=Max(.1f,s-.3f);break;}}
        return new CanRoll{from=from,dir=dir,far=far,wall=wall,since=Time.time};
    }
    string KickCan(int i,Vector3 actor,Vector3 dir,int who){
        if(i<0||i>=CanHomes.Length||state.CanGone(i))return "Nothing there to kick";
        var at=state.toyCans[i];
        if(!Near(actor,at,2.6f))return "Get closer to the can";
        if(rolls[i]!=null||Time.time<canReady[i])return "Wait for it to stop";
        if(!Finite(dir))dir=at-actor;dir.y=0;if(dir.sqrMagnitude<.01f)dir=at-actor;dir.y=0;
        dir=(dir.normalized+.35f*Vector3.ProjectOnPlane(at-actor,Vector3.up).normalized+V(Random.Range(-.12f,.12f),0,Random.Range(-.12f,.12f))).normalized;
        if(dir.sqrMagnitude<.5f)return "Nothing there to kick";
        canReady[i]=Time.time+1.6f;
        // Every now and then somebody has filled one with sand.
        if(Random.value<.11f){
            Share(new Packet{op="toy-can",tool=i,rot=who,angle=-1,actor=at,point=dir});
            Topple(who,dir*1.6f+Vector3.up*2.1f,1.7f);return "That one was full";
        }
        SendCan(i,at,dir,Random.Range(6f,9.5f),who);return "";
    }
    void SendCan(int i,Vector3 at,Vector3 dir,float far,int who){
        var roll=AimCan(at,dir,far);
        Share(new Packet{op="toy-can",tool=i,rot=who,actor=at,point=dir*far,angle=roll.wall});
        // Whoever stands in the way finds out.
        int down=0;
        foreach(var b in Bodies(at,far+1).ToArray()){
            if(b.code==who||b.code>=500&&b.code<600||b.code>=900&&b.code<1000||down>=2)continue;
            TripOver(b.code,b.at);
        }
        if(who!=ownId)TripOver(ownId,pos);
        void TripOver(int code,Vector3 body){
            var to=body-at;to.y=0;float along=Vector3.Dot(to,dir);
            if(along<.7f||along>roll.wall+.6f||(to-dir*along).sqrMagnitude>.3f)return;
            down++;
            Soon(roll.When(along),()=>{
                var a=code==ownId?null:Body(code);
                var now=code==ownId?pos:a?a.transform.position:Vector3.one*9999;
                if(ToyDown(code)||a&&a.Down||Flat(now,at+dir*along)>1)return;
                if(code<490)Topple(code,dir*2+Vector3.up*2.4f,1.7f);
                else{Share(new Packet{op="knock",rot=code,point=dir*1.8f+Vector3.up*2.2f,angle=2.4f});if(who>=0)state.Annoy(MemoryOf(PersonaOf(code),code));}
            });
        }
    }
    void StartCan(Packet e){
        int i=e.tool;if(i<0||i>=rolls.Length||!Finite(e.point)||!Finite(e.actor)||e.point.sqrMagnitude<.01f)return;
        var at=e.actor+Vector3.up*.4f;
        if(e.angle<0){PlayAt("thud",at,1,.8f);PlayAt("put_metal",at,.6f,.7f);return;}
        PlayAt("crash_soft",at,.8f,1.3f);PlayAt("put_metal",at,1,.8f);Fx.Dust(e.actor,e.point.normalized,.6f,true);
        if(e.rot==ownId)shake=Max(shake,.2f);
        var roll=new CanRoll{from=e.actor,dir=e.point.normalized,far=e.point.magnitude,wall=e.angle,since=Time.time};
        rolls[i]=roll;
        var end=roll.End;bool sea=Drowns(roll);
        if(state.toyCans!=null&&i<state.toyCans.Length)state.toyCans[i]=sea?V(0,-50,0):V(end.x,CanFloor(end),end.z);
        Soon(1.1f,()=>ToyReact(e.actor,12,CanLines));
    }
    static bool Drowns(CanRoll r)=>r.from.x<-400&&r.End.x<CanRoll.Edge;
    static Quaternion Lying(Vector3 dir,float spin)=>Quaternion.LookRotation(dir)*Quaternion.Euler(spin,0,0)*Quaternion.Euler(0,0,90);
    void CanTick(){
        if(state.toyCans==null||state.toyCans.Length!=rolls.Length)return;
        for(int i=0;i<rolls.Length;i++){
            var t=city.toyCans[i];
            if(rolls[i] is CanRoll r){
                float age=Time.time-r.since,s=r.Gone(age);var p=r.At(age);
                float left=1-Clamp01(age/r.Lasts),hop=Abs(Sin(age*9))*.3f*left*left;
                bool over=r.from.x<-400&&p.x<CanRoll.Edge;
                if(over){float fall=age-r.When((CanRoll.Edge-r.from.x)/Min(-.01f,r.dir.x));hop=-4.9f*fall*fall;}
                t.GetComponent<Collider>().enabled=false;
                if(!t.gameObject.activeSelf)t.gameObject.SetActive(true);
                t.SetPositionAndRotation(V(p.x,CanFloor(r.from)+CanRadius+hop,p.z),Lying(r.dir,s/CanRadius*Rad2Deg));
                if(!r.clanked&&s>=r.wall&&r.wall<r.far){r.clanked=true;PlayAt("crash_soft",p+Vector3.up*.3f,.35f+.5f*left,1.35f);if(left>.4f)Fx.Sparks(p+Vector3.up*.3f,-r.dir,4);}
                if(age>r.nextNoise&&!over){r.nextNoise=age+.17f+.1f*(1-left);PlayAt("put_metal",p,.12f+.38f*left,1.25f);}
                if(over&&hop<-1.3f&&!r.wet){r.wet=true;Fx.Splash(p-Vector3.up*1.2f,26);PlayAt("splash",p,.8f,1.2f);}
                rolls[i]=r;
                if(r.wet||age>=r.Lasts&&!over){rolls[i]=null;canShown[i]=Vector3.one*-1;}
                continue;
            }
            var rest=state.toyCans[i];
            if(canShown[i]==rest)continue;
            canShown[i]=rest;bool here=rest.y>-5;
            t.gameObject.SetActive(here);t.GetComponent<Collider>().enabled=here;
            if(!here)continue;
            bool upright=(rest-CanHomes[i]).sqrMagnitude<.01f;
            if(upright)t.SetPositionAndRotation(rest+Vector3.up*CanTall*.5f,Quaternion.Euler(0,i*70,0));
            else t.SetPositionAndRotation(rest+Vector3.up*CanRadius,Lying(Quaternion.Euler(0,rest.x*97+rest.z*53,0)*Vector3.forward,rest.x*211));
        }
        if(client||driver<0||Abs(speed)<2.5f)return;
        // The pickup does not aim either.
        var truck=city.pickup;var ahead=truck.forward*Sign(speed);ahead.y=0;ahead.Normalize();
        for(int i=0;i<rolls.Length;i++){
            if(rolls[i]!=null||state.CanGone(i)||Time.time<canReady[i])continue;
            var to=state.toyCans[i]-truck.position;to.y=0;float along=Vector3.Dot(to,ahead);
            if(along<.4f||along>3.1f||(to-ahead*along).sqrMagnitude>1.5f)continue;
            canReady[i]=Time.time+1.2f;SendCan(i,state.toyCans[i],(ahead+.5f*(to-ahead*along)).normalized,Clamp(Abs(speed)*1.1f,5,15),-1);
        }
    }

    // ---------- payphones ----------
    // The first mark of a line says who is talking: > is the caller, < the other end.
    static readonly (int shop,(string a,string b,string c,string d)[] calls)[] PrankPlaces={
        (0,new[]{(">Do you have eggs?","<Yes.",">Then why did the chicken just ask me for a ride?","<She does that. Don't stop for her."),
            (">I'd like to return a potato.","<What's wrong with it?",">It's looking at me.","<They all do. Keep the receipt."),
            (">This is aisle four. Come quick.","<We only have three aisles.",">Exactly.","<I'm on my break.")}),
        (1,new[]{(">My car makes a noise.","<What kind of noise?",">It says please.","<That's the seat belt. Fasten it."),
            (">How much for a tire that's barely round?","<How barely?",">More of a suggestion.","<Forty, and stay off the hills."),
            (">Is your good wrench missing?","<Since March.",">I have it here. It wants to stay.","<Let me talk to it.")}),
        (2,new[]{(">I'd like to withdraw a complaint.","<You'd have to deposit one first.",">Your pens are on chains.","<Thank you. It clears on Thursday."),
            (">Can my dog open an account?","<Does he have income?",">He finds things.","<So do most of our clients. Bring him in."),
            (">How much money is in there right now?","<Who is asking?",">I'm writing a very small song about it.","<Then it ends early. Goodbye.")}),
        (3,new[]{(">Room nine is humming.","<We don't have a room nine.",">Then who am I sharing it with?","<I'll send up another towel."),
            (">Wake me at seven, please.","<You're not a guest here.",">I still have to get up.","<Fine. Which bench?"),
            (">Is the pool heated?","<There is no pool.",">Then what am I standing in?","<Step out slowly. That's the fountain.")}),
        (4,new[]{(">Do you have anything quiet?","<How quiet?",">My landlord thinks I moved out.","<Jazz. Second shelf."),
            (">What's this song? It goes like one long note.","<That's the dial tone.",">Do you have it on vinyl?","<Let me look."),
            (">Do you buy used silence?","<What condition?",">One scratch, near the end.","<Bring it by. Not loudly.")}),
        (9,new[]{(">My plant died and I'd like a second opinion.","<Is it brown?",">It's plastic.","<Then water it less."),
            (">How deep do I plant a door?","<What are you trying to grow?",">A hallway.","<Full sun. And patience."),
            (">A gnome just moved in my yard.","<Moved, or moved in?",">He has a suitcase.","<Then ask him for rent.")})};
    // What the phone wants when it rings by itself. Index is the kind of call.
    static readonly string[][] Strangers={
        new[]{"<Good, you picked up. Nine people just looked at it.|>Who is this?|<Check the coin return. I've owed that phone five dollars for years.",
            "<Is my sandwich still on top of the phone?|>There is no sandwich.|<Then somebody had a nice day. Keep the change in the slot."},
        new[]{"<You didn't hear this from me.|>I don't know who you are.|<Perfect. {0}. There's decent stuff left. Go before it rains.",
            "<Red hat, blue coat, right?|>No.|<Shame. Well, you'll do. {0}. Nobody has gone through it properly."},
        new[]{"<Is this the weather service?|>It's a payphone.|<So what's it doing out there?",
            "<I'm practicing how to hang up. Ready?|>For what?",
            "<Mom?|>No.|<You sound tired, Mom. Drink some water.",
            "<Congratulations. You are caller number one.|>You called me.|<Then we have both won. Goodbye."},
        new[]{"<It's {1}. We have a button that calls back.|>I didn't know that.|<Now you do. This is what I think of it.",
            "<{1} here. I put you on speaker earlier. The whole shop voted.|>How did I do?|<Like this."}};
    static readonly string[] CallerTag={"Somebody","Somebody","Wrong number"};
    sealed class PhoneCall{public int booth,who,kind,place,ending,extra,said;public float from,end;public string tag;public string[] lines;public float[] at;}
    readonly PhoneCall[] toyCalls=new PhoneCall[Payphones.Length];
    readonly (float until,float next)[] ringing=new (float,float)[Payphones.Length];
    readonly (int kind,int place)[] ringFor=new (int,int)[Payphones.Length];      // host only
    float ringNext;int boothOpen=-1;
    // kind 0 outgoing, 1 money, 2 tip, 3 chatter, 4 the shop calling back
    void PlaceCall(int booth,int who,int kind,int place,int variant,int ending,int extra)=>
        Share(new Packet{op="toy-call",tool=booth,rot=who,seat=kind,rider=place,act=variant,angle=ending,velocity=extra});
    void StartCall(Packet e){
        int b=e.tool,kind=Clamp(e.seat,0,4),place=Clamp(e.rider,0,PrankPlaces.Length-1);
        if(b<0||b>=Payphones.Length)return;
        var shop=PrankPlaces[place];string clerk=People.Clerk(shop.shop).name;
        var c=new PhoneCall{booth=b,who=e.rot,kind=kind,place=place,ending=RoundToInt(e.angle),extra=Clamp(RoundToInt(e.velocity),0,Bins.Length-1),from=Time.time};
        if(kind==0){var q=shop.calls[Clamp(e.act,0,shop.calls.Length-1)];c.lines=new[]{q.a,q.b,q.c,q.d};c.tag=clerk+", "+StoreNames[shop.shop];}
        else{
            var set=Strangers[kind-1];c.lines=set[Clamp(e.act,0,set.Length-1)].Replace("{0}",BinNames[c.extra]).Replace("{1}",clerk).Split('|');
            c.tag=kind==4?clerk+", "+StoreNames[shop.shop]:CallerTag[kind-1];
        }
        ringing[b]=(0,0);toyCalls[b]=c;
        var at=Payphones[b]+Vector3.up*1.35f;float t=.7f;
        PlayAt("phone_hangup",at,.5f,1.2f);
        if(kind==0){
            PlayAt("coin_drop",at,.8f);Later(.5f,"dial_tone",at);for(int i=0;i<3;i++)Later(1.75f+i*.16f,"beep",at,.35f);
            Later(2.5f,"phone_ring",at,.22f);Later(4.2f,"click",at,.7f);t=4.6f;
        }
        c.at=new float[c.lines.Length];
        for(int i=0;i<c.lines.Length;i++){c.at[i]=t;t+=1.1f+.045f*c.lines[i].Length;}
        c.end=t+.3f;
        if(e.rot==ownId)boothOpen=-1;
    }
    void HangUp(int b){
        toyCalls[b]=null;PlayAt("phone_hangup",Payphones[b]+Vector3.up*1.35f,1);
    }
    void PhoneTick(){
        if(boothOpen>=0&&(selfDown||Driving||page!=""||Distance(Payphones[boothOpen])>2.8f||toyCalls[boothOpen]!=null||ringing[boothOpen].until>Time.time))boothOpen=-1;
        for(int b=0;b<Payphones.Length;b++){
            var at=Payphones[b]+Vector3.up*1.35f;
            if(ringing[b].until>Time.time&&Time.time>=ringing[b].next){ringing[b].next=Time.time+3.1f;PlayAt("phone_ring",at,1);}
            var c=toyCalls[b];if(c==null)continue;
            float t=Time.time-c.from;
            while(c.said<c.lines.Length&&t>=c.at[c.said]){
                string l=c.lines[c.said];bool caller=l[0]=='>';
                if(Distance(at)<10)Babble(caller?ToyPos(c.who)+Vector3.up*1.6f:at,caller?c.who*131+7:c.kind is 0 or 4?People.Clerk(PrankPlaces[c.place].shop).id*31:900+c.kind,l.Substring(1),caller||c.kind is not (0 or 4)?"normal":People.Clerk(PrankPlaces[c.place].shop).trait);
                c.said++;
            }
            if(!client&&t>.6f&&(Flat(ToyPos(c.who),at)>3.4f||ToyDown(c.who)||Seated(c.who))){Share(new Packet{op="toy-hang",tool=b});continue;}
            if(t<c.end)continue;
            HangUp(b);
            if(!client)AfterCall(c);
        }
        if(client||testing)return;
        if(ringNext<=0)ringNext=Time.time+Random.Range(80,180f);
        if(Time.time<ringNext)return;
        ringNext=Time.time+Random.Range(210,390f);
        for(int k=0,first=Random.Range(0,Payphones.Length);k<Payphones.Length;k++){
            int b=(first+k)%Payphones.Length;
            if(toyCalls[b]!=null||ringing[b].until>Time.time||!ToyCrewNear(Payphones[b],32))continue;
            float roll=Random.value;Ring(b,roll<.3f&&state.toyCoins==0?1:roll<.7f?2:3,0);break;
        }
    }
    void Ring(int booth,int kind,int place){
        ringFor[booth]=(kind,place);Share(new Packet{op="toy-ring",tool=booth,angle=16});
    }
    int FreePile(){
        var open=Enumerable.Range(0,Bins.Length).Where(i=>state.finds.Exists(f=>f.source==i+1)).ToArray();
        return open.Length==0?-1:open[Random.Range(0,open.Length)];
    }
    string PickUp(int b,Vector3 actor,int who){
        if(b<0||b>=Payphones.Length||!Near(actor,Payphones[b],3))return "Step up to the phone";
        if(toyCalls[b]!=null||ringing[b].until<=Time.time)return "Nobody there any more";
        var (kind,place)=ringFor[b];int pile=0;
        if(kind==1&&state.toyCoins>0)kind=3;
        if(kind==2&&(pile=FreePile())<0){pile=0;kind=3;}
        kind=Clamp(kind,1,4);
        PlaceCall(b,who,kind,place,Random.Range(0,Strangers[kind-1].Length),0,pile);return "";
    }
    // Host. Staying on the line until the end is what counts.
    void AfterCall(PhoneCall c){
        int what=0;
        if(c.kind==0){
            what=c.ending;
            if(what==2){
                state.Annoy(People.Clerk(PrankPlaces[c.place].shop).id);
                Soon(3.5f,()=>{if(toyCalls[c.booth]==null)Ring(c.booth,4,c.place);});
            }
        }else if(c.kind==1){if(state.ToyCoinReturn())what=3;}
        else if(c.kind==2)what=4;
        else if(c.kind==4)what=5;
        if(what>0)Share(new Packet{op="toy-after",tool=c.booth,rot=c.who,seat=what,rider=c.extra});
        Changed();
    }
    // 1 somebody overheard, 2 they know the number, 3 coins, 4 a tip, 5 a noise from the other end
    void CallAftermath(Packet e){
        if(e.tool<0||e.tool>=Payphones.Length)return;
        var at=Payphones[e.tool]+Vector3.up*1.35f;bool mine=e.rot==ownId;
        switch(e.seat){
            case 1:ToyReact(at,13,CallLines,"giggle");break;
            case 2:if(mine)Toast("They wrote the number down");break;
            case 3:PlayAt("coin_drop",at,1);if(mine)Toast("Coin return   /   $5, mostly in quarters");break;
            case 4:
                if(!mine)break;
                int bin=Clamp(e.rider,0,Bins.Length-1);markerName=BinNames[bin];marker=Bins[bin];Toast(BinNames[bin]+"   /   Marked on your map");break;
            case 5:
                PlayAt("raspberry",at,1);Later(1,"phone_hangup",at);
                if(mine){shake=Max(shake,.8f);shove-=cam.transform.forward*2.5f;tip_.v-=60;Toast("The whole street heard that");}
                Soon(1.1f,()=>ToyReact(at,14,CallLines,"giggle"));break;
        }
    }

    // ---------- looking and pressing ----------
    bool ToyBusy=>Swinging||boothOpen>=0||Mounted;
    partial void ToyAim(ref bool hit){
        if(ToyBusy){prompt=aimLabel=null;action="toy-busy";hit=true;return;}
        if(Distance(Striker)<3.1f&&InFront(Striker,3.1f,1.5f)){hit=Offer("toy-swing","High striker   "+Goods.Cash(SwingCost),state.toyBells==0?"Ring the bell for $5":"The prize box is empty until tomorrow");return;}
        if(InFront(Pony,2.5f,.85f)){
            hit=ponyRider<0?Offer("toy-ride","Ride the pony   "+Goods.Cash(PonyCost),"Made for ages two to six"):
                Offer("toy-ride","Put in another dollar",ponyLevel>=3?"It is already going as fast as it can":"Goes faster. "+CrewName(ponyRider)+(ponyRider==ownId?" are":" is")+" still on it");
            return;
        }
        for(int i=0;i<Gumballs.Length;i++)if(InFront(Gumballs[i],2,1)){hit=Offer("toy-capsule","Capsule machine   "+Goods.Cash(CapsuleCost),"You get what drops",i);return;}
        for(int i=0;i<Payphones.Length;i++){
            if(!InFront(Payphones[i],2.2f,1.3f))continue;
            if(toyCalls[i]!=null){if(toyCalls[i].who==ownId)hit=Offer("toy-hang","Hang up",null,i);return;}
            hit=ringing[i].until>Time.time?Offer("toy-pick","Answer the phone","It is not for you, but nobody else is coming",i):Offer("toy-phone","Payphone   "+Goods.Cash(CallCost),"They can't see who is calling",i);return;
        }
        if(state.toyCans!=null)for(int i=0;i<state.toyCans.Length;i++)if(rolls[i]==null&&!state.CanGone(i)&&InFront(state.toyCans[i],1.7f,.35f)){hit=Offer("toy-kick","Kick the can",null,i);return;}
    }
    partial void ToyUse(ref bool done){
        if(action==null||!action.StartsWith("toy-",System.StringComparison.Ordinal))return;
        done=true;
        switch(action){
            case "toy-swing":
                if(state.wallet<SwingCost)Toast("Need "+Goods.Cash(SwingCost));
                else if(Time.time-strikeAt<2.8f)Toast("Wait for the puck to come down");
                else{swingSince=Time.time;PlayAt("heave",pos+Vector3.up,.5f);}break;
            case "toy-ride":Request("toy-ride");break;
            case "toy-capsule":Request("toy-capsule",target);break;
            case "toy-phone":boothOpen=target;PlayAt("click",Payphones[target]+Vector3.up*1.35f,.7f);break;
            case "toy-pick":Request("toy-pick",target);break;
            case "toy-hang":Request("toy-hang",target);break;
            case "toy-kick":Request("toy-kick",target,Vector3.ProjectOnPlane(cam.transform.forward,Vector3.up).normalized);break;
        }
    }
    partial void ToyKeys(ref bool taken){
        if(!ToyBusy)return;
        taken=true;
        bool press=Input.GetKeyDown(KeyCode.E)||Input.GetMouseButtonDown(0);
        if(Swinging){if(press&&Time.time-swingSince>.3f)LetSwing(SwingMark);return;}
        if(Mounted){
            if(Input.GetKeyDown(KeyCode.E))Request("toy-ride");
            else if(Input.GetKeyDown(KeyCode.Space)&&Time.time-ponyFrom>.4f)Request("toy-off");
            return;
        }
        if(Input.GetKeyDown(KeyCode.E)){PlayAt("phone_hangup",Payphones[boothOpen]+Vector3.up*1.35f,.7f);boothOpen=-1;return;}
        for(int i=0;i<PrankPlaces.Length;i++)if(Input.GetKeyDown(KeyCode.Alpha1+i)){Dial(i);return;}
    }
    void Dial(int place){int b=boothOpen;boothOpen=-1;Request("toy-call",b*10+place);}
    partial void ToyTick(float dt){
        if(!inGame||city.toyRoots.Count==0)return;
        for(int i=0;i<toyLater.Count;i++)if(Time.time>=toyLater[i].at){var run=toyLater[i].run;toyLater.RemoveAt(i--);run();}
        StrikerTick();PonyTick(dt);CapsuleTick();SqueakTick();CanTick();PhoneTick();
    }
    partial void ToyClear(){
        toyLater.Clear();squeaky.Clear();swingSince=boothOpen=-1;strikeAt=capsuleAt=-99;malletOut=false;capsuleBy=ponyRider=-1;ponySway=ponyPhase=0;ponyLevel=0;ringNext=0;
        strikerReady=callReady=ponyReady=ponyThrow=toyReactAt=0;
        for(int i=0;i<toyCalls.Length;i++){toyCalls[i]=null;ringing[i]=(0,0);ringFor[i]=(0,0);}
        for(int i=0;i<rolls.Length;i++){rolls[i]=null;canShown[i]=Vector3.one*-1;canReady[i]=0;}
        for(int i=0;i<capsuleReady.Length;i++)capsuleReady[i]=0;
        if(city==null||city.toyRoots.Count==0)return;
        city.MalletRest();city.toyPuck.localPosition=V(0,PuckLow,-.075f);
        city.toyPony.localPosition=PonyPivot;city.toyPony.localRotation=Quaternion.identity;city.toyPonyHull.enabled=true;city.toyCapsule.gameObject.SetActive(false);
        for(int i=0;i<city.toyCans.Length;i++){var t=city.toyCans[i];t.gameObject.SetActive(true);t.GetComponent<Collider>().enabled=true;t.SetPositionAndRotation(CanHomes[i]+Vector3.up*CanTall*.5f,Quaternion.identity);}
    }

    // ---------- screen ----------
    partial void ToyHud(){
        if(Swinging){
            float h=318,w=56,x=934,y=228,m=SwingMark;
            Slab(x-22,y-48,172,h+104,cCream,24,3.5f,6);D(x-22,y-44,172,34,"High striker",20,cLine,1);
            Round(x-3,y-3,w+6,h+6,cLine,12);Round(x,y,w,h,"e3d6bb",10);
            Round(x,y,w,h*(1-BellAt/100f),cLeaf,8);Round(x,y+h*(1-WildAt/100f),w,h*WildAt/100f,cBerry,8);
            for(int i=1;i<5;i++)Round(x+w*.3f,y+h*(1-i*.2f),w*.4f,2.5f,cLine,1,.35f);
            Round(x-9,y+h*(1-m)-6,w+18,12,cLine,6);Round(x-6,y+h*(1-m)-3,w+12,6,cSun,3);
            D(x+w+14,y-4,70,26,"Bell",16,cLeafDk);D(x+w+14,y+h-32,70,26,"Trouble",16,cBerry);
            KeyTag(x,y+h+14,"E",26,cSun);D(x+38,y+h+12,100,30,"Swing",18);return;
        }
        if(boothOpen>=0){
            float w=600,x=720-w/2,y=498;
            Slab(x,y,w,206,cCream,24,3.5f,6);D(x+26,y+10,360,38,"Who are you bothering?",24);D(x+w-150,y+12,126,34,Goods.Cash(CallCost)+" a call",18,cMuted,2);
            for(int i=0;i<PrankPlaces.Length;i++){
                float bx=x+26+i%2*284,by=y+58+i/2*36;KeyTag(bx,by,(i+1).ToString(),26,cSun);D(bx+38,by-2,240,30,StoreNames[PrankPlaces[i].shop],18);
            }
            KeyTag(x+26,y+168,"E",26,cCream2);D(x+64,y+166,200,30,"Hang up",18,cMuted);return;
        }
        if(Mounted){
            string[] keys={"E",ponyLevel>=3?"Too late now":"One more dollar","Space","Get off"};
            KeyBar(720-KeyBarWidth(keys)/2,676,keys);return;
        }
        // Whoever stands close enough can follow both ends of the call.
        for(int b=0;b<toyCalls.Length;b++){
            var c=toyCalls[b];if(c==null||Distance(Payphones[b])>8)continue;
            float w=620,x=720-w/2,y=572;bool caller=c.said>0&&c.lines[c.said-1][0]=='>';
            string who=c.said==0?"Payphone":caller?CrewName(c.who):c.tag,line=c.said==0?c.kind==0?"Ringing at "+StoreNames[PrankPlaces[c.place].shop]:"A crackle, then somebody breathing in":c.lines[c.said-1].Substring(1);
            Slab(x,y,w,84,caller?cPaper:cCream,20,3.5f,5);float tw=Wd(who,16)+30;
            Slab(x+22,y-16,tw,30,caller?cSun:cTeal,14,3,3);D(x+22,y-18,tw,30,who,16,cLine,1);
            B(x+26,y+18,w-52,56,line,18,c.said==0?cMuted:cLine);return;
        }
    }
}
