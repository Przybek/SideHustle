using System.Collections.Generic;
using UnityEngine;
using static Scenery;
using static TownState;
using static UnityEngine.Mathf;

// Odd jobs that come back every day: two lawns with a push mower each, and four hens that got out.
// The host decides who holds what, what is cut, where the hens run and what is paid. Everybody else draws it.
public sealed class OddPlot{
    public string name,area,owner,thanks,cross;public int x,z,w,d,fee;public Vector3 stand;public float yaw;public Vector4 bed;
    public Vector3 Centre=>new Vector3(x+w*.5f,.13f,z+d*.5f);
    public float Away(Vector3 p)=>new Vector2(p.x-Clamp(p.x,x,x+w),p.z-Clamp(p.z,z,z+d)).magnitude;
    public bool Bed(float px,float pz,float grow=1){float a=(px-bed.x)/(bed.z*grow),b=(pz-bed.y)/(bed.w*grow);return a*a+b*b<1;}
}
[System.Serializable] public class OddLawn{
    public int paid,by,bloom;                       // day of the last pay, player id + 1, times over the flowers
    public bool stall;public int[] rows;public Vector3 at;public float yaw;
}
public partial class TownState {
    public static readonly OddPlot[] OddPlots={
        new OddPlot{name="Mow Cal's lawn",area="Summit Lane",owner="cal",fee=85,x=293,z=-52,w=14,d=12,stand=new Vector3(292,.13f,-38.4f),yaw=165,bed=new Vector4(301.5f,-46.5f,1.5f,1),
            thanks="Cal says he can see his fence again",cross="Cal planted those himself"},
        new OddPlot{name="Mow the park",area="Northgate Park",owner="ranger",fee=62,x=-183,z=229,w=12,d=10,stand=new Vector3(-178.5f,.13f,227.8f),yaw=0,bed=new Vector4(-176.5f,234.5f,1.4f,1),
            thanks="The park office is happy with it",cross="The park office counts every tulip"}};
    public const int OddHens=4,OddHenFee=18,OddHenBonus=40,OddTrample=8,OddSharp=15;
    public const float OddHenHours=3.5f;            // about as many real minutes
    public static readonly Vector3 OddCoopAt=new Vector3(266.5f,.13f,-34.8f);public const float OddCoopYaw=-56;
    public static readonly Rect OddYard=new Rect(249.8f,-36.2f,19.8f,12);
    public static readonly Vector3[] OddHomes={new Vector3(253,.13f,-27.5f),new Vector3(258.5f,.13f,-33.2f),new Vector3(262.6f,.13f,-26.6f),new Vector3(267.4f,.13f,-29)};

    public OddLawn[] oddLawns;
    public int oddHenDay,oddHenIn;                  // day the hens were last taken on, one bit per hen in the coop
    public float oddHenUntil;                       // Now at which the job ends, 0 when nobody is on it
    public int[] oddHenBy;                          // who carries each hen, player id + 1
    // Nobody is holding anything right after loading. At midnight they may well be.
    [System.NonSerialized] bool oddAwake;
    partial void OddEnsure(){
        bool first=!oddAwake;oddAwake=true;
        int n=OddPlots.Length;
        if(oddLawns==null||oddLawns.Length!=n)System.Array.Resize(ref oddLawns,n);
        for(int i=0;i<n;i++){
            var p=OddPlots[i];var l=oddLawns[i]??=new OddLawn();
            if(first){l.by=0;l.stall=false;}l.bloom=Max(0,l.bloom);
            if(l.rows==null||l.rows.Length!=p.d)l.rows=new int[p.d];
            if(p.Away(l.at)>24){l.at=p.stand;l.yaw=p.yaw;}
        }
        if(first||oddHenBy==null||oddHenBy.Length!=OddHens)oddHenBy=new int[OddHens];
        oddHenIn&=(1<<OddHens)-1;
        if(!(oddHenUntil>0)||oddHenUntil-Now>OddHenHours+.1f)oddHenUntil=0;
    }
    // Grass grows overnight. Nobody asks how fast. A mower in use keeps its lawn.
    partial void OddMidnight(){
        if(oddLawns==null)return;
        for(int i=0;i<oddLawns.Length;i++){
            var l=oddLawns[i];if(l.by>0)continue;
            System.Array.Clear(l.rows,0,l.rows.Length);l.bloom=0;l.at=OddPlots[i].stand;l.yaw=OddPlots[i].yaw;
        }
        if(oddHenUntil<=0)oddHenIn=0;
    }
    public static int OddBits(int v){int n=0;while(v!=0){v&=v-1;n++;}return n;}
    public static int OddBits(int[] rows){int n=0;if(rows!=null)foreach(int r in rows)n+=OddBits(r);return n;}
    // A few missed blades along the edge are forgiven.
    public int OddDone(int i,int squares)=>squares<=0?0:Min(100,FloorToInt(OddBits(oddLawns[i].rows)*100f/(squares*.96f)));
    public int OddWage(int i,int percent)=>Max(0,RoundToInt(OddPlots[i].fee*percent/100f)+(percent>=100?OddSharp:0)-oddLawns[i].bloom*OddTrample);
    public string OddTakeMower(int i,int who,Vector3 actor){
        var l=oddLawns[i];
        if(l.by>0)return l.by==who+1?"":"Not now. Somebody else has the mower";
        if(l.paid==day)return "Already mowed today. Come back tomorrow";
        if(!Near(actor,l.at,2.7f))return "Step up to the mower";
        l.by=who+1;l.stall=false;return "Walk it over the tall grass. Keep off the flowers";
    }
    // Back at its place the mower is handed in and the lawn is paid. Anywhere else it just stays where it is.
    public string OddLetMower(int i,int who,Vector3 actor,int squares){
        var l=oddLawns[i];if(l.by!=who+1)return "";
        l.by=0;l.stall=false;var p=OddPlots[i];
        if(!Near(actor,p.stand,3.2f))return "Mower left where it stands";
        l.at=p.stand;l.yaw=p.yaw;
        int done=OddDone(i,squares);
        if(done<20)return "Mower returned. Too little grass cut for pay";
        if(l.paid==day)return "Already paid for that lawn today";
        l.paid=day;int cash=OddWage(i,done);
        if(cash<=0)return "The flowers cost more than the lawn paid";
        Earn(cash,"Mowing, "+p.area);return "Paid "+Goods.Cash(cash)+" for "+done+"%   /   "+(l.bloom>0?p.cross:p.thanks);
    }
    public string OddTakeHens(Vector3 actor){
        if(oddHenUntil>0)return "Already on it. The hens are in the yard";
        if(oddHenDay==day)return "No hens out any more today";
        if(!Near(actor,OddCoopAt,3.4f))return "Step up to the coop";
        oddHenDay=day;oddHenIn=0;oddHenUntil=Now+OddHenHours;System.Array.Clear(oddHenBy,0,OddHens);
        return "Four hens are out. Go slow or they bolt";
    }
    public int OddHenOf(int who){for(int i=0;i<OddHens;i++)if(oddHenBy[i]==who+1)return i;return -1;}
    public int OddLawnOf(int who){for(int i=0;i<oddLawns.Length;i++)if(oddLawns[i].by==who+1)return i;return -1;}
    public string OddPutIn(int who,Vector3 actor){
        int hen=OddHenOf(who);if(hen<0||oddHenUntil<=0||(oddHenIn>>hen&1)!=0)return "";
        if(!Near(actor,OddCoopAt,3))return "Step up to the coop";
        oddHenBy[hen]=0;oddHenIn|=1<<hen;int n=OddBits(oddHenIn);
        Earn(OddHenFee,"Hen returned");
        if(n<OddHens)return "Paid "+Goods.Cash(OddHenFee)+"   /   "+(OddHens-n)+" still out";
        oddHenUntil=0;Earn(OddHenBonus,"All hens home");
        return "Paid "+Goods.Cash(OddHenFee+OddHenBonus)+"   /   All four are home";
    }
}

public partial class Harbor {
    sealed class OddHen{
        public OddHenRig rig;public Vector3 at,goal,dir,show;public float yaw,pace,until,tired,think,callAt,heldAt,step,flap;
        public int mood;                            // 0 pecking about, 1 bolting, 2 cornered
    }
    sealed class OddStep{public Vector3 last;public float at=-9,speed;public Vector3 way;}
    sealed class OddShorn{public Bounds mark;public int[] rows;public bool tall;}
    const float OddReach=1.5f;                      // feet to the middle of the deck
    Transform oddRoot,oddMeadow;OddMowerRig[] oddRigs;OddField[] oddFields;OddHen[] oddHens;
    readonly Dictionary<int,OddStep> oddSteps=new();
    readonly Dictionary<Mesh,OddShorn> oddShorn=new();
    readonly List<Mesh> oddGrass=new();
    static readonly List<Vector3> oddV=new(),oddN=new();static readonly List<Color32> oddC=new();static readonly List<Vector2> oddU=new();static readonly List<int> oddX=new();
    // Host only, forgotten when the town closes.
    readonly Vector3[] oddDeck=new Vector3[2];readonly bool[] oddOver=new bool[2],oddFresh=new bool[2];readonly float[] oddHeat=new float[2],oddLimit=new float[2];readonly int[] oddPulls=new int[2];
    readonly Dictionary<int,float> oddBumped=new();
    float oddSendAt,oddFlockAt,oddPaintAt,oddLuck=-1;           // a check may set the luck
    bool oddGripped,oddOldHolster;int oddOldTool;
    bool OddReady=>state!=null&&state.oddLawns!=null&&state.oddLawns.Length==OddPlots.Length&&state.oddHenBy!=null&&state.oddHenBy.Length==OddHens;
    bool OddOut=>state.oddHenUntil>0;
    float OddRoll()=>oddLuck>=0?oddLuck:Random.value;
    static Vector3 OddYardMid=>new Vector3(OddYard.center.x,.13f,OddYard.center.y);

    // ---------- people ----------
    // Slot 0 is this player, the rest are crewmates. No allocations, unlike Players().
    bool OddMember(int slot,out int id,out Vector3 at,out bool down){
        if(slot==0){id=ownId;at=pos;down=selfDown;return true;}
        var p=peers[slot-1];id=p.id;at=p.player;down=p.down;return p.ready;
    }
    float OddYaw(int id){
        if(id==ownId)return yaw;
        if(!client)foreach(var p in peers)if(p.ready&&p.id==id)return p.yaw;
        return CrewYaw(id);
    }
    // Both hands free, both feet on the ground and still in town.
    bool OddFit(int id){
        if(Seated(id)||piggyback.ContainsKey(id)||piggyback.ContainsValue(id)||state.HeldBy(id)!=null)return false;
        if(id==ownId)return !selfDown&&!Dreaming;
        if(!client)foreach(var p in peers)if(p.id==id)return p.ready&&!p.down&&!Dreaming;
        return client;
    }
    bool OddBusy(int id)=>state.OddLawnOf(id)>=0||state.OddHenOf(id)>=0;
    OddStep OddPace(int id){if(!oddSteps.TryGetValue(id,out var s))oddSteps[id]=s=new OddStep();return s;}
    void OddPaces(){
        for(int k=0;k<=peers.Count;k++)if(OddMember(k,out int id,out var at,out _)){
            var s=OddPace(id);float gone=Time.time-s.at;if(gone<(id==ownId?.18f:.36f))continue;      // guests report in steps, a longer look evens them out
            var move=at-s.last;move.y=0;s.speed=gone<1?Min(12,move.magnitude/gone):0;s.way=move.normalized;s.last=at;s.at=Time.time;
        }
    }

    // ---------- requests, host ----------
    partial void OddAsk(string op,int id,Vector3 actor,Vector3 at,int who,ref string msg){
        if(!op.StartsWith("odd-",System.StringComparison.Ordinal))return;
        msg="";if(!OddReady)return;
        OddWorld();
        int lawn=state.OddLawnOf(who),hen=state.OddHenOf(who);
        switch(op){
            case "odd-mow":
                if(id<0||id>=OddPlots.Length){msg="No such mower";return;}
                if(!OddFit(who)||lawn>=0||hen>=0){msg=lawn==id?"":"Not with your hands full";return;}
                msg=state.OddTakeMower(id,who,actor);
                if(state.oddLawns[id].by==who+1){oddFresh[id]=true;oddHeat[id]=0;oddLimit[id]=Random.Range(.7f,2.4f);oddPulls[id]=0;OddFx(0,state.oddLawns[id].at,id);}
                return;
            case "odd-let":
                if(lawn>=0){
                    int before=state.wallet;OddRest(lawn,who);
                    msg=state.OddLetMower(lawn,who,actor,oddFields[lawn].squares);
                    if(state.wallet>before)OddFx(7,actor,0);
                }else if(hen>=0){OddLoose(hen,actor,false);msg="You let her go";}
                return;
            case "odd-cord":
                if(lawn<0||!state.oddLawns[lawn].stall)return;
                if(++oddPulls[lawn]<3&&OddRoll()>.45f){OddFx(2,oddDeck[lawn],lawn);msg="It coughs and stays off";return;}
                state.oddLawns[lawn].stall=false;oddHeat[lawn]=0;oddPulls[lawn]=0;oddLimit[lawn]=Random.Range(.7f,2.4f);OddFx(0,oddDeck[lawn],lawn);return;
            case "odd-start":
                if(!OddFit(who)){msg="Not right now";return;}
                bool was=OddOut;msg=state.OddTakeHens(actor);if(!was&&OddOut){OddScatter();OddFx(3,OddHomes[1],0);}
                return;
            case "odd-grab":msg=OddLunge(id,who,actor,lawn>=0||hen>=0);return;
            case "odd-coop":{
                int before=state.wallet;msg=state.OddPutIn(who,actor);
                if(state.wallet>before){OddFx(5,OddCoopAt,0);if(!OddOut)Announce("All four hens are home   /   "+Goods.Cash(OddHenBonus)+" extra");}
                return;
            }
        }
    }
    string OddLunge(int id,int who,Vector3 actor,bool full){
        if(!OddOut||id<0||id>=OddHens||(state.oddHenIn>>id&1)!=0||state.oddHenBy[id]>0)return "Not this one, she is taken care of";
        if(full||!OddFit(who))return "Not with your hands full";
        var h=oddHens[id];var to=h.at-actor;to.y=0;float gap=to.magnitude;
        if(gap>2.7f)return "Not close enough";
        float speed=OddPace(who).speed;
        float chance=h.mood==2?.93f:h.mood==1?(gap<1.3f?.42f:.16f):speed>5?.3f:speed>2.6f?.62f:.97f;
        if(OddRoll()<chance){
            state.oddHenBy[id]=who+1;h.heldAt=Time.time;h.pace=0;OddFx(3,h.at,id);return "Got her   /   Take her to the coop, no running";
        }
        OddBolt(h,actor,2.2f);OddFx(4,h.at,id);
        var way=gap>.1f?to/gap:Quaternion.Euler(0,OddYaw(who),0)*Vector3.forward;
        Topple(who,way*4.6f+Vector3.up*2.1f,1.5f);return "Missed";
    }
    // Things everybody sees and hears once. Only the host sends them.
    void OddFx(int kind,Vector3 at,int tag)=>Share(new Packet{op="odd-fx",rot=kind,point=at,tool=tag});
    partial void OddEvent(Packet e){
        if(!OddReady||e.id!=0&&(client||e.id!=ownId))return;
        switch(e.op){
            case "odd-cut":
                if(!client||e.mob==null||e.rot<0||e.rot>=OddPlots.Length)return;
                var rows=state.oddLawns[e.rot].rows;if(rows==null)return;
                for(int i=0;i<Min(rows.Length,e.mob.Length);i++)rows[i]=(int)e.mob[i];
                break;
            case "odd-flock":
                if(!client||e.mob==null||e.mob.Length<OddHens*5||oddHens==null)return;
                for(int i=0;i<OddHens;i++){var h=oddHens[i];h.at.x=e.mob[i*5];h.at.z=e.mob[i*5+1];h.at.y=city.OddSoil(h.at.x,h.at.z,out _);h.yaw=e.mob[i*5+2];h.pace=e.mob[i*5+3];h.mood=(int)e.mob[i*5+4];}
                break;
            case "odd-fx":OddShow(e.rot,e.point,e.tool);break;
        }
    }
    void OddShow(int kind,Vector3 at,int tag){
        switch(kind){
            case 0:PlayAt("mower_start",at,.8f);for(int i=0;i<3;i++)Fx.Exhaust(at+V(-.2f,.3f,.1f),Vector3.up*.4f,.4f);break;
            case 1:PlayAt("mower_stall",at,.9f);for(int i=0;i<4;i++)Fx.Smoke(at+Vector3.up*.4f,.22f,"6d6f75");break;
            case 2:PlayAt("mower_stall",at,.55f,1.2f);Fx.Exhaust(at+Vector3.up*.35f,Vector3.up*.3f,.2f);break;
            case 3:PlayAt("squawk",at,.9f);PlayAt("flap",at,.8f);Fx.Chips(at+Vector3.up*.3f,Vector3.up,"efe6d3",7);break;
            case 4:PlayAt("squawk",at,1);PlayAt("whoosh",at,.6f);PlayAt("flap",at,.8f);Fx.Chips(at+Vector3.up*.3f,Vector3.up,"efe6d3",12);Fx.Dust(at,Vector3.up,.6f,true);break;
            case 5:PlayAt("latch",at+Vector3.up*.8f,.9f);PlayAt("cash",at+Vector3.up,.6f);Later(.35f,"cluck",at+Vector3.up*.7f,.8f);break;
            case 6:PlayAt("mower_cut",at,1,.8f);Fx.Chips(at+Vector3.up*.2f,Vector3.up,"d8576b",9);Fx.Chips(at+Vector3.up*.2f,Vector3.up,"f0c04a",7);Fx.Chips(at+Vector3.up*.1f,Vector3.up,"4b382b",6);break;
            case 7:PlayAt("cash",at+Vector3.up,.7f);break;
            case 8:PlayAt("cluck",at,.7f);break;
        }
    }

    // ---------- the mower, host ----------
    void OddRest(int i,int who){
        var l=state.oddLawns[i];l.yaw=OddYaw(who);var d=oddFresh[i]?l.at:oddDeck[i];
        if(OddPlots[i].Away(d)>16){d=OddPlots[i].stand;l.yaw=OddPlots[i].yaw;}
        d.y=city.OddSoil(d.x,d.z,out _);l.at=d;
    }
    void OddMowHost(int i,float dt){
        var l=state.oddLawns[i];if(l.by<=0)return;
        int who=l.by-1;var plot=OddPlots[i];
        var feet=CrewFeet(who);
        if(!OddFit(who)||feet.x>9000||plot.Away(feet)>18){
            bool strayed=feet.x<9000&&plot.Away(feet)>18;OddRest(i,who);
            if(strayed){l.at=plot.stand;l.yaw=plot.yaw;Announce("The mower went back to "+plot.area);}
            l.by=0;l.stall=false;Changed();return;
        }
        float face=OddYaw(who);var ahead=Quaternion.Euler(0,face,0)*Vector3.forward;var deck=feet+ahead*OddReach;
        var step=OddPace(who);
        if(oddFresh[i]||(deck-oddDeck[i]).sqrMagnitude>16){oddFresh[i]=false;oddOver[i]=plot.Bed(deck.x,deck.z);oddDeck[i]=deck;}
        if(l.stall){oddDeck[i]=deck;return;}
        // Too fast and the engine drowns. How long it takes is never quite the same.
        oddHeat[i]=step.speed>4.5f?oddHeat[i]+dt:Max(0,oddHeat[i]-dt*.6f);
        if(oddHeat[i]>oddLimit[i]){l.stall=true;oddHeat[i]=0;oddPulls[i]=0;OddFx(1,deck,i);Changed();return;}
        var from=oddDeck[i];float length=(deck-from).magnitude;int parts=Max(1,CeilToInt(length/.35f));bool trampled=false;
        for(int s=1;s<=parts;s++){
            var at=Vector3.Lerp(from,deck,s/(float)parts);OddCut(i,at);
            bool over=plot.Bed(at.x,at.z);if(over&&!oddOver[i])trampled=true;oddOver[i]=over;
        }
        oddDeck[i]=deck;
        if(trampled){
            l.bloom++;OddFx(6,deck,i);state.Feel(People.Of(plot.owner).id,-1);
            Announce("Over the flowers   /   "+Goods.Cash(OddTrample)+" off the pay. "+plot.cross);Changed();
        }
        // Whoever stands in front gets a nudge below the knee.
        if(step.speed>1.2f&&length>.0001f)for(int k=0;k<=peers.Count;k++)if(OddMember(k,out int id,out var at,out bool down)&&id!=who&&!down&&!Seated(id)&&!piggyback.ContainsKey(id)){
            var gap=at-deck;gap.y=0;if(gap.sqrMagnitude>.72f||Abs(at.y-feet.y)>1||oddBumped.TryGetValue(id,out float last)&&Time.time-last<4.5f)continue;
            oddBumped[id]=Time.time;Share(new Packet{op="sound",text="thud",point=at,angle=.7f});
            Topple(id,ahead*2.6f+gap*1.2f+Vector3.up*2.3f,1.3f);
        }
    }
    void OddCut(int i,Vector3 at){
        var p=OddPlots[i];var rows=state.oddLawns[i].rows;var mask=oddFields[i].mask;
        int cx=FloorToInt(at.x)-p.x,cz=FloorToInt(at.z)-p.z;
        for(int z=Max(0,cz-1);z<=Min(p.d-1,cz+1);z++)for(int x=Max(0,cx-1);x<=Min(p.w-1,cx+1);x++){
            float dx=p.x+x+.5f-at.x,dz=p.z+z+.5f-at.z;
            if((mask[z]>>x&1)!=0&&dx*dx+dz*dz<.68f)rows[z]|=1<<x;
        }
    }
    readonly int[] oddSent=new int[2];
    void OddSendCut(){
        if(!Online||Time.time<oddSendAt)return;
        oddSendAt=Time.time+.27f;
        for(int i=0;i<OddPlots.Length;i++){
            var rows=state.oddLawns[i].rows;int n=OddBits(rows);
            if(n==oddSent[i]||state.oddLawns[i].by<=0)continue;
            oddSent[i]=n;var f=new float[rows.Length];for(int k=0;k<f.Length;k++)f[k]=rows[k];
            Share(new Packet{op="odd-cut",rot=i,mob=f});
        }
    }

    // ---------- the hens, host ----------
    void OddScatter(){
        for(int i=0;i<OddHens;i++){var h=oddHens[i];h.at=h.show=h.goal=OddHomes[i];h.at.y=city.OddSoil(h.at.x,h.at.z,out _);h.mood=0;h.pace=h.tired=0;h.until=Time.time+Random.Range(.5f,2);h.callAt=Time.time+Random.Range(2,8f);}
    }
    // Out of somebody's arms: a hop aside, then off.
    void OddLoose(int i,Vector3 from,bool wild){
        var h=oddHens[i];state.oddHenBy[i]=0;
        var at=from+Quaternion.Euler(0,Random.Range(0,360f),0)*Vector3.forward*.6f;
        bool strayed=!OddYard.Contains(new Vector2(from.x,from.z))&&!Near(from,OddYardMid,18);
        if(strayed)at=OddHomes[i];
        at.x=Clamp(at.x,OddYard.xMin,OddYard.xMax);at.z=Clamp(at.z,OddYard.yMin,OddYard.yMax);
        if(OddBlocked(at))at=OddHomes[i];
        at.y=city.OddSoil(at.x,at.z,out _);h.at=at;OddFx(wild?3:8,at,i);OddBolt(h,from,wild?2.4f:1.2f);
    }
    static readonly Collider[] oddAround=new Collider[8];
    bool OddBlocked(Vector3 at){
        int n=Physics.OverlapSphereNonAlloc(new Vector3(at.x,.75f+at.y,at.z),.22f,oddAround,Solid,QueryTriggerInteraction.Ignore);
        for(int i=0;i<n;i++)if(oddAround[i]!=body)return true;return false;
    }
    void OddBolt(OddHen h,Vector3 from,float seconds){h.mood=1;h.until=Time.time+seconds;h.think=0;h.goal=from;}
    void OddHensHost(float dt){
        if(!OddOut)return;
        if(state.Now>=state.oddHenUntil){
            state.oddHenUntil=0;for(int i=0;i<OddHens;i++)state.oddHenBy[i]=0;
            Announce("Time is up   /   "+OddBits(state.oddHenIn)+" of 4 hens caught. The rest went home on their own");Changed();return;
        }
        for(int i=0;i<OddHens;i++){
            if((state.oddHenIn>>i&1)!=0)continue;
            var h=oddHens[i];int by=state.oddHenBy[i];
            if(by==0){OddMind(h,i,dt);continue;}
            int who=by-1;var feet=CrewFeet(who);
            if(!OddFit(who)||feet.x>9000||!Near(feet,OddYardMid,30)){OddLoose(i,feet.x>9000?OddHomes[i]:feet,true);Changed();continue;}
            h.at=feet;h.yaw=OddYaw(who);h.pace=0;h.mood=0;
            float held=Time.time-h.heldAt,speed=OddPace(who).speed,odds=held<1.6f?0:speed>5?.3f:speed>2.4f?.06f:.03f;
            if(oddLuck<0&&Random.value<odds*dt){OddLoose(i,feet,true);if(who==ownId)Toast("She wriggled free");else foreach(var p in peers)if(p.id==who&&p.ready)p.Send(new Packet{kind="note",text="She wriggled free"});Changed();}
        }
        if(Online&&Time.time>=oddFlockAt){
            oddFlockAt=Time.time+.2f;var f=new float[OddHens*5];
            for(int i=0;i<OddHens;i++){var h=oddHens[i];f[i*5]=Mathf.Round(h.at.x*100)/100;f[i*5+1]=Mathf.Round(h.at.z*100)/100;f[i*5+2]=Mathf.Round(h.yaw);f[i*5+3]=Mathf.Round(h.pace*10)/10;f[i*5+4]=h.mood;}
            Share(new Packet{op="odd-flock",mob=f});
        }
    }
    // How far a hen notices somebody. Standing still or creeping gets you close.
    static float OddNotice(float speed)=>speed<.4f?1.05f:speed<2.6f?1.45f:speed<5?4.6f:7.5f;
    void OddMind(OddHen h,int i,float dt){
        float near=99;bool scared=false;Vector3 from=default;
        for(int k=0;k<=peers.Count;k++)if(OddMember(k,out int id,out var at,out bool down)&&!Seated(id)){
            var to=at-h.at;to.y=0;float gap=to.magnitude;
            if(gap<near){near=gap;from=at;}
            if(!down&&gap<OddNotice(OddPace(id).speed))scared=true;
        }
        float want=0;
        if(Time.time>h.callAt){h.callAt=Time.time+Random.Range(5,14f);if(near<30)OddFx(8,h.at+Vector3.up*.3f,i);}
        if(h.mood==0){
            h.tired=Max(0,h.tired-dt*.5f);
            if(scared){OddBolt(h,from,Random.Range(1.5f,2.4f));OddFx(3,h.at,i);return;}
            var left=h.goal-h.at;left.y=0;
            if(left.sqrMagnitude<.09f){
                if(Time.time>h.until){
                    h.goal=new Vector3(Random.Range(OddYard.xMin+.6f,OddYard.xMax-.6f),0,Random.Range(OddYard.yMin+.6f,OddYard.yMax-.6f));
                    h.goal=h.at+Vector3.ClampMagnitude(h.goal-h.at,Random.Range(1.2f,4.5f));h.until=Time.time+Random.Range(1.5f,5);
                }
            }else if(Time.time>h.until-3.5f){
                if(Time.time>h.think){h.think=Time.time+.3f;if(!OddClear(h.at,left.normalized,.8f)){h.goal=h.at;h.until=Time.time+1;}h.dir=left.normalized;}
                want=.75f;
            }
        }else if(h.mood==1){
            h.tired+=dt;want=h.tired>3?3.5f:5.7f;
            if(Time.time>h.until){if(scared||near<2.6f)h.until=Time.time+.8f;else{h.mood=0;h.goal=h.at;h.until=Time.time+Random.Range(1,3f);}}
            if(Time.time>h.think){
                h.think=Time.time+.2f;var away=h.at-from;away.y=0;away.Normalize();
                Vector3 best=Vector3.zero;float top=-9;
                for(int a=0;a<12;a++){
                    var d=Quaternion.Euler(0,a*30+9*i,0)*Vector3.forward;if(!OddClear(h.at,d,1.6f))continue;
                    float score=Vector3.Dot(d,away)+.45f*Vector3.Dot(d,h.dir);if(score>top){top=score;best=d;}
                }
                if(top<-.35f&&near<3.2f){h.mood=2;h.until=Time.time+Random.Range(1,1.6f);OddFx(3,h.at,i);}   // nowhere left to go
                else if(top>-9)h.dir=best;else{h.mood=2;h.until=Time.time+.6f;}
            }
        }else{
            // Flat against the fence, all noise. Then straight past you.
            if(Time.time>h.until){
                h.mood=1;h.until=Time.time+1.5f;h.think=Time.time+.35f;var past=OddYardMid-h.at;past.y=0;h.dir=past.normalized;
                if(!OddClear(h.at,h.dir,2))for(int a=0;a<12;a++){var d=Quaternion.Euler(0,a*30,0)*past.normalized;if(OddClear(h.at,d,2)){h.dir=d;break;}}
            }
        }
        h.pace=MoveTowards(h.pace,h.mood==2?0:want,dt*(want>h.pace?22:16));
        if(h.pace<.03f||h.mood==2)return;
        var next=h.at+h.dir*h.pace*dt;
        next.x=Clamp(next.x,OddYard.xMin,OddYard.xMax);next.z=Clamp(next.z,OddYard.yMin,OddYard.yMax);
        if(h.dir.sqrMagnitude>.01f)h.yaw=MoveTowardsAngle(h.yaw,Atan2(h.dir.x,h.dir.z)*Rad2Deg,dt*720);
        next.y=city.OddSoil(next.x,next.z,out _);h.at=next;
    }
    // Two rays, because a hen fits under a fence rail but not through a crate.
    bool OddClear(Vector3 at,Vector3 way,float reach){
        var end=at+way*reach;
        if(end.x<OddYard.xMin||end.x>OddYard.xMax||end.z<OddYard.yMin||end.z>OddYard.yMax)return false;
        return !Physics.Raycast(at+Vector3.up*.3f,way,reach+.2f,Solid,QueryTriggerInteraction.Ignore)&&!Physics.Raycast(at+Vector3.up*.75f,way,reach+.2f,Solid,QueryTriggerInteraction.Ignore);
    }

    // ---------- aim and keys ----------
    partial void OddAim(ref bool hit){
        if(!OddReady||oddRoot==null)return;
        if(OddBusy(ownId)){hit=true;OddHeldAim();return;}
        for(int i=0;i<OddPlots.Length;i++){
            var l=state.oddLawns[i];if(l.by>0||!InFront(l.at,2.4f,.55f))continue;
            var p=OddPlots[i];
            hit=l.paid==state.day?Offer("odd-no","Push mower","Done for today",i):Offer("odd-mow",OddBits(l.rows)>0?"Go on mowing":p.name,"Up to "+Goods.Cash(p.fee+OddSharp)+"  ·  bring it back here for the pay",i);return;
        }
        if(OddOut){
            int best=-1;float rank=9;
            for(int i=0;i<OddHens;i++){
                if((state.oddHenIn>>i&1)!=0||state.oddHenBy[i]>0)continue;
                float d=Distance(oddHens[i].show);if(d>2.3f)continue;
                float dot=Vector3.Dot((oddHens[i].show+Vector3.up*.25f-cam.transform.position).normalized,cam.transform.forward);
                if(dot<.6f&&d>.8f||d+2*(1-dot)>rank)continue;rank=d+2*(1-dot);best=i;
            }
            if(best>=0){hit=Offer("odd-grab","Grab the hen",oddHens[best].mood==2?"Cornered":oddHens[best].mood==1?"On the run, risky":"She has not noticed",best);return;}
        }
        if(InFront(OddCoopAt,2.6f,.8f))
            hit=OddOut?Offer("odd-no","Hen coop",OddBits(state.oddHenIn)+" of 4 inside  ·  "+Left(state.oddHenUntil-state.Now))
                :state.oddHenDay==state.day?Offer("odd-no","Hen coop","Shut for today")
                :Offer("odd-start","Round up four hens",Goods.Cash(OddHenFee)+" each, "+Goods.Cash(OddHenBonus)+" for all  ·  "+OddHenHours+" h");
    }
    // While the hands are full only this matters. A prompt shows up where E does something worth knowing.
    void OddHeldAim(){
        prompt=null;aimLabel=null;target=-1;int i=state.OddLawnOf(ownId);
        if(i>=0){
            if(state.oddLawns[i].stall)Offer("odd-cord","Pull the cord","It drowned. Walk, don't run",i);
            else if(Near(pos,OddPlots[i].stand,3.2f)&&OddDone(i)>=20)Offer("odd-let","Hand it in","About "+Goods.Cash(state.OddWage(i,OddDone(i)))+" for "+OddDone(i)+"%",i);
            else action="odd-let";
        }else if(Near(pos,OddCoopAt,2.9f))Offer("odd-coop","Put her in","Mind the beak");
        else action="odd-let";
    }
    int OddDone(int i)=>state.OddDone(i,oddFields[i].squares);
    partial void OddUse(ref bool done){
        if(!action.StartsWith("odd-",System.StringComparison.Ordinal))return;
        done=true;if(action!="odd-no")Request(action,target);
    }
    partial void OddKeys(ref bool taken){
        if(!OddReady||oddRoot==null)return;
        bool full=OddBusy(ownId);
        if(OddOut&&Input.GetKey(KeyCode.LeftAlt)&&Near(pos,OddYardMid,20))walkVelocity=Vector3.ClampMagnitude(walkVelocity,1.5f);
        if(!full)return;
        if(state.OddLawnOf(ownId)>=0)walkVelocity=Vector3.ClampMagnitude(walkVelocity,state.oddLawns[state.OddLawnOf(ownId)].stall?1.6f:Input.GetKey(KeyCode.LeftShift)?5.2f:3.3f);
        OddHeldAim();
        // Falling over on purpose and looking at yourself still work.
        if(Input.GetKeyDown(KeyCode.Z)||Input.GetKeyDown(KeyCode.V))return;
        taken=true;
        if(Input.GetKeyDown(KeyCode.G))Request("odd-let");
        else if(Input.GetKeyDown(KeyCode.E)&&action!="")Request(action,target);
    }
    void OddHands(){
        int lawn=state.OddLawnOf(ownId);bool full=lawn>=0||state.OddHenOf(ownId)>=0;
        if(full&&!oddGripped){oddGripped=true;oddOldTool=tool;oddOldHolster=holstered;}
        if(full){tool=0;holstered=true;if(!selfDown)act=lawn>=0?9:6;}
        else if(oddGripped){oddGripped=false;tool=oddOldTool;holstered=oddOldHolster;if(act==9||act==6)act=0;}
    }

    // ---------- every frame ----------
    void OddWorld(){
        if(oddRoot)return;
        oddRoot=city.OddRoot();oddGrass.Clear();oddMeadow=null;
        int n=OddPlots.Length;oddRigs=new OddMowerRig[n];oddFields=new OddField[n];
        for(int i=0;i<n;i++){
            var p=OddPlots[i];var f=oddFields[i]=new OddField{mask=new int[p.d],drawn=new int[p.d],high=new float[(p.w+1)*(p.d+1)]};
            for(int z=0;z<=p.d;z++)for(int x=0;x<=p.w;x++)f.high[x+z*(p.w+1)]=city.OddSoil(p.x+x,p.z+z,out _);
            for(int z=0;z<p.d;z++)for(int x=0;x<p.w;x++){
                float cx=p.x+x+.5f,cz=p.z+z+.5f;city.OddSoil(cx,cz,out bool grass);
                if(grass&&!p.Bed(cx,cz,1.2f)){f.mask[z]|=1<<x;f.squares++;}
            }
            f.clumps=city.OddBed(oddRoot,p.bed,i+1);f.sheet=city.OddSheet(oddRoot);
            var can=p.stand+Quaternion.Euler(0,p.yaw,0)*V(-.62f,0,-.1f);can.y=city.OddSoil(can.x,can.z,out _);city.OddStand(oddRoot,can,p.yaw+24);
            oddRigs[i]=city.OddMower(oddRoot);var at=state.oddLawns[i].at;at.y=city.OddSoil(at.x,at.z,out _);oddRigs[i].t.SetPositionAndRotation(at,Quaternion.Euler(0,state.oddLawns[i].yaw,0));
        }
        var coop=OddCoopAt;coop.y=city.OddSoil(coop.x,coop.z,out _);city.OddCoop(oddRoot,coop,OddCoopYaw);
        oddHens=new OddHen[OddHens];for(int i=0;i<OddHens;i++){oddHens[i]=new OddHen{rig=city.OddHen(oddRoot,i),yaw=i*97+20};oddHens[i].rig.t.localScale=Vector3.one*(1+.06f*(i%3));}
        OddScatter();
    }
    partial void OddTick(float dt){
        if(!inGame||!OddReady)return;
        OddWorld();
        if(!client){
            OddPaces();for(int i=0;i<OddPlots.Length;i++)OddMowHost(i,dt);
            OddHensHost(dt);OddSendCut();
        }
        OddHands();
        for(int i=0;i<OddPlots.Length;i++)OddMowerView(i,dt);
        OddHenView(dt);
        if(Time.time>=oddPaintAt){oddPaintAt=Time.time+.24f;for(int i=0;i<OddPlots.Length;i++)if(OddPlots[i].Away(cam.transform.position)<64)OddPaint(i);}
    }
    void OddMowerView(int i,float dt){
        var l=state.oddLawns[i];var r=oddRigs[i];Vector3 want;float face;bool own=l.by==ownId+1;
        if(l.by>0){
            var feet=CrewFeet(l.by-1);if(feet.x>9000)return;
            face=OddYaw(l.by-1);var ahead=Quaternion.Euler(0,face,0)*Vector3.forward;want=feet+ahead*OddReach;
        }else{want=l.at;face=l.yaw;}
        bool close=(want-cam.transform.position).sqrMagnitude<90*90;
        if(r.t.gameObject.activeSelf!=close)r.t.gameObject.SetActive(close);
        if(!close){r.last=want;return;}
        if(l.by>0||(r.t.position-want).sqrMagnitude>.0004f)want.y=city.OddSoil(want.x,want.z,out _);else want.y=r.t.position.y;
        bool running=l.by>0&&!l.stall;
        if((r.t.position-want).sqrMagnitude>25)r.t.position=want;
        float k=own?1:1-Exp(-dt*15);var at=Vector3.Lerp(r.t.position,want,k);
        // The slope under the wheels, read half a metre fore and aft.
        var turn=Quaternion.Euler(0,face,0);var fore=turn*Vector3.forward*.3f;
        float pitchUp=l.by>0?Atan2(city.OddSoil(at.x-fore.x,at.z-fore.z,out _)-city.OddSoil(at.x+fore.x,at.z+fore.z,out _),.6f)*Rad2Deg:r.t.eulerAngles.x;
        var q=turn*Quaternion.Euler(pitchUp+(running?.5f*Sin(Time.time*71):0),0,running?.7f*Sin(Time.time*83):0);
        r.t.SetPositionAndRotation(at,Quaternion.Slerp(r.t.rotation,q,own?.6f:k));
        float gone=Vector3.Dot(at-r.last,turn*Vector3.forward);r.last=at;
        if(Abs(gone)<1&&Abs(gone)>.00001f){r.spin=Repeat(r.spin+gone/.1f*Rad2Deg,360);r.front.localRotation=r.back.localRotation=Quaternion.Euler(r.spin,0,0);}
        if(!running)return;
        if(Time.time>=r.chugAt){r.chugAt=Time.time+.47f;PlayAt("mower_chug",at,.55f,own&&Input.GetKey(KeyCode.LeftShift)&&!testing?1.18f:1);}
        if(Time.time<r.cutAt&&Time.time>=r.chipAt){r.chipAt=Time.time+.09f;Fx.Chips(at+turn*V(.3f,.12f,-.1f),turn*V(.7f,.5f,-.2f),"6f9440",2);}
    }
    void OddHenView(float dt){
        bool watched=(OddYardMid-cam.transform.position).sqrMagnitude<80*80;bool fresh=state.oddHenDay!=state.day&&!OddOut;
        for(int i=0;i<OddHens;i++){
            var h=oddHens[i];var t=h.rig.t;int by=state.oddHenBy[i];bool home=!fresh&&(state.oddHenIn>>i&1)!=0;
            bool on=watched&&(OddOut||fresh||home);if(t.gameObject.activeSelf!=on)t.gameObject.SetActive(on);
            if(!on)continue;
            Vector3 at;Quaternion turn;bool wild=false;float pace=0;
            if(home&&by==0){
                var q=Quaternion.Euler(0,OddCoopYaw,0);at=OddCoopAt+q*V(-.63f+i*.42f,0,-.04f);at.y=oddCoopFloor;turn=q*Quaternion.Euler(0,i*70-100+14*Sin(Time.time*.4f+i),0);h.show=at;
            }else if(by>0&&OddOut){
                var feet=CrewFeet(by-1);if(feet.x>9000)continue;
                bool own=by==ownId+1;turn=Quaternion.Euler(0,own?yaw:OddYaw(by-1),0);
                at=own&&!third?cam.transform.position+cam.transform.rotation*V(.05f,-.62f,.66f):feet+turn*V(0,.92f,.4f);
                turn*=Quaternion.Euler(0,64,6*Sin(Time.time*7+i));wild=Repeat(Time.time+i*.7f,2.9f)<1.1f;h.show=feet;
                if(wild&&Time.time>h.flap){h.flap=Time.time+1.7f;PlayAt("flap",at,.4f);}
                if(own)at+=cam.transform.up*(wild?.03f*Sin(Time.time*31):0);
            }else{
                if(fresh){h.at=OddHomes[i];h.at.y=h.show.y;h.pace=0;h.mood=0;if((h.show-OddHomes[i]).sqrMagnitude>1){h.show=OddHomes[i];h.show.y=city.OddSoil(h.show.x,h.show.z,out _);}}
                if((h.show-h.at).sqrMagnitude>16)h.show=h.at;
                pace=h.pace;wild=h.mood>0;h.show=client?Vector3.Lerp(h.show,h.at,1-Exp(-dt*9)):h.at;
                at=h.show;turn=Quaternion.Slerp(t.rotation,Quaternion.Euler(0,h.yaw,0),1-Exp(-dt*14));
                h.step+=dt*(4+pace*5);
                at.y+=pace>2?.09f*Abs(Sin(h.step)):0;if(h.mood==2)at.y+=.05f*Abs(Sin(Time.time*19+i));
            }
            t.SetPositionAndRotation(at,turn);
            float beat=wild?62+52*Sin(Time.time*38+i):0;
            h.rig.left.localRotation=Quaternion.Euler(0,0,-beat);h.rig.right.localRotation=Quaternion.Euler(0,0,beat);
            // Pecking, the walking bob, and the stare of a carried hen.
            float peck=Repeat(Time.time*.31f+i*.37f,1);
            float nod=by>0||home?4*Sin(Time.time*3+i):pace>.2f?12*Sin(h.step*2):peck<.42f?58+16*Sin(Time.time*13):-4;
            h.rig.head.localRotation=Quaternion.Euler(nod,by>0||home||peck>.6f?34*Sin(Time.time*1.3f+i*2):0,0);
        }
    }
    float oddCoopFloor=.6f;

    // ---------- the lawn ----------
    void OddPaint(int i){
        var p=OddPlots[i];var f=oddFields[i];var l=state.oddLawns[i];if(l.rows==null||l.rows.Length!=p.d)return;
        if(f.bloom!=l.bloom){f.bloom=l.bloom;for(int c=0;c<3;c++){bool flat=c<l.bloom;f.clumps[(c*2+1)%3].localScale=flat?V(1.15f,.16f,1.15f):Vector3.one;}}
        bool differs=false;for(int z=0;z<p.d;z++)if(f.drawn[z]!=l.rows[z]){differs=true;if((l.rows[z]&~f.drawn[z])!=0&&l.by>0){oddRigs[i].cutAt=Time.time+.5f;}}
        if(differs){
            if(Time.time<oddRigs[i].cutAt&&Random.value<.5f)PlayAt("mower_cut",oddRigs[i].t.position,.45f);
            for(int z=0;z<p.d;z++)f.drawn[z]=l.rows[z];OddLay(p,f);
        }
        OddShear(p,f);
    }
    // Pale stripes over every cut square. This also shows when blades of grass are switched off.
    void OddLay(OddPlot p,OddField f){
        oddV.Clear();oddN.Clear();oddC.Clear();oddU.Clear();oddX.Clear();int w=p.w+1;
        Color32 light=C("7d9a4c"),dark=C("6a8842");
        for(int z=0;z<p.d;z++)for(int x=0;x<p.w;x++){
            if((f.drawn[z]>>x&1)==0)continue;
            int o=oddV.Count;var tint=(x>>1&1)==0?light:dark;
            for(int k=0;k<4;k++){int a=x+(k&1),b=z+(k>>1);oddV.Add(new Vector3(p.x+a,f.high[a+b*w]+.024f,p.z+b));oddN.Add(Vector3.up);oddC.Add(tint);oddU.Add(new Vector2(10,0));}
            oddX.Add(o);oddX.Add(o+2);oddX.Add(o+1);oddX.Add(o+1);oddX.Add(o+2);oddX.Add(o+3);
        }
        f.sheet.Clear();f.sheet.SetVertices(oddV);f.sheet.SetNormals(oddN);f.sheet.SetColors(oddC);f.sheet.SetUVs(0,oddU);f.sheet.SetTriangles(oddX,0);f.sheet.RecalculateBounds();
    }
    // The meadow keeps a blade's height in the normal of its tip. Uncut squares stand tall, cut ones are short.
    // A meadow chunk that was planted again has fresh bounds, so a small mark in the bounds tells which ones are done.
    const float OddTall=1.6f,OddShort=.34f;
    void OddShear(OddPlot p,OddField f){
        if(!Meadow.enabled)return;
        if(!oddMeadow){oddMeadow=city.root.Find("Meadow");oddGrass.Clear();if(!oddMeadow)return;}
        while(oddGrass.Count<oddMeadow.childCount){var grown=oddMeadow.GetChild(oddGrass.Count).GetComponent<MeshFilter>();oddGrass.Add(grown?grown.sharedMesh:null);}
        for(int c=0;c<oddGrass.Count;c++){
            var mesh=oddGrass[c];if(!mesh||!oddMeadow.GetChild(c).gameObject.activeSelf)continue;
            var b=mesh.bounds;
            // Chunks reach a little past their eight metres.
            int x0=RoundToInt(b.center.x-4)-p.x,z0=RoundToInt(b.center.z-4)-p.z;
            if(x0>=p.w||z0>=p.d||x0+8<=0||z0+8<=0)continue;
            bool fresh=!oddShorn.TryGetValue(mesh,out var s)||s.mark!=b;
            if(fresh)oddShorn[mesh]=s=new OddShorn{rows=new int[p.d]};
            int span=0;for(int x=Max(0,x0);x<Min(p.w,x0+8);x++)span|=1<<x;
            bool dirty=!s.tall;for(int z=Max(0,z0);z<Min(p.d,z0+8);z++)dirty|=((s.rows[z]^f.drawn[z])&span)!=0;
            if(!dirty)continue;
            mesh.GetVertices(oddV);mesh.GetNormals(oddN);int n=Min(oddV.Count,oddN.Count);
            for(int k=2;k<n;k+=3){
                int x=FloorToInt(oddV[k].x)-p.x,z=FloorToInt(oddV[k].z)-p.z;
                if(x<0||z<0||x>=p.w||z>=p.d||(f.mask[z]>>x&1)==0)continue;
                float was=!s.tall?1:(s.rows[z]>>x&1)!=0?OddShort:OddTall,now=(f.drawn[z]>>x&1)!=0?OddShort:OddTall;
                if(was!=now)oddN[k]=oddN[k]*(now/was);
            }
            mesh.SetNormals(oddN);s.tall=true;for(int z=0;z<p.d;z++)s.rows[z]=s.rows[z]&~span|f.drawn[z]&span;
            if(fresh){b.extents+=V(0,.0371f,0);mesh.bounds=b;}
            s.mark=mesh.bounds;
        }
    }

    // ---------- screen ----------
    static readonly string[] oddMowKeys={"E","Let go","Shift","Faster, may stall"},oddHenKeys={"E","Let her go","Shift","She hates running"},oddYardKeys={"Alt","Tiptoe","E","Grab"};
    partial void OddHud(){
        if(!OddReady||oddFields==null||Driving||selfDown)return;
        int i=state.OddLawnOf(ownId);
        if(i>=0){
            int done=OddDone(i);var l=state.oddLawns[i];
            Slab(570,86,300,66,cCream,18,3.5f,5);
            D(588,88,190,30,OddPlots[i].area,17);D(752,88,100,30,done+"%",20,done>=100?cLeafDk:cLine,2);
            Meter(588,122,l.bloom>0?168:264,14,done/100f,l.stall?cOrange:cLeaf);
            if(l.bloom>0)D(764,114,88,28,"-"+Goods.Cash(l.bloom*OddTrample),15,cBerry,2);
            if(l.stall)Note(588,154,264,"stalled",16,cBerry,-2,1);
            KeyBar(720-KeyBarWidth(oddMowKeys)/2,744,oddMowKeys);return;
        }
        if(!OddOut)return;
        bool holding=state.OddHenOf(ownId)>=0;
        if(!holding&&!Near(pos,OddYardMid,26))return;
        float left=state.oddHenUntil-state.Now;
        Slab(590,86,260,58,cCream,18,3.5f,5);
        for(int k=0;k<OddHens;k++)Dot(618+k*30,115,18,(state.oddHenIn>>k&1)!=0?cLeaf:state.oddHenBy[k]>0?cSun:"e3d6bb",2.5f);
        D(726,100,106,30,OddClock(left),19,left<.6f?cBerry:cLine,2);
        var keys=holding?oddHenKeys:oddYardKeys;KeyBar(720-KeyBarWidth(keys)/2,744,keys);
    }
    static string OddClock(float hours){int s=Max(0,CeilToInt(hours*HourLength));return s/60+":"+(s%60).ToString("00");}
    // Work app, third tab. Stays inside 250 px, photo jobs follow underneath.
    partial void OddCards(float x,float y,float w){
        if(!OddReady)return;
        float sx=x+24,sw=w-48;D(sx,y-4,300,30,"Around town",20);
        for(int i=0;i<=OddPlots.Length;i++){
            bool hens=i==OddPlots.Length;float ry=y+30+i*58;
            var l=hens?null:state.oddLawns[i];var p=hens?null:OddPlots[i];
            bool on=hens?OddOut:l.by>0,paid=hens?!OddOut&&state.oddHenDay==state.day:l.paid==state.day;
            int done=hens||oddFields==null?0:OddDone(i);
            string pay=hens?Goods.Cash(OddHenFee*OddHens+OddHenBonus):Goods.Cash(p.fee+OddSharp);
            string note=hens?(OddOut?OddBits(state.oddHenIn)+" of 4 in the coop  ·  "+Left(state.oddHenUntil-state.Now):paid?OddBits(state.oddHenIn)+" of 4 caught today":"Summit Lane  ·  "+Goods.Cash(OddHenFee)+" each, "+Goods.Cash(OddHenBonus)+" for all four")
                :paid?p.area+"  ·  "+done+"% done today":on?CrewName(l.by-1)+(l.by==ownId+1?" have":" has")+" the mower  ·  "+done+"% cut":done>0?done+"% cut  ·  return the mower for the pay":p.area+"  ·  paid by how much you cut";
            Slab(sx,ry,sw,51,on?"ffffff":cPaper,16,3,on?5:3);
            Round(sx+10,ry+9,7,33,paid?"c9bfae":on?cLeaf:cSun,4);
            D(sx+28,ry+1,210,28,hens?"Hens on the loose":p.name,17,paid?cMuted:cLine);
            D(sx+sw-236,ry+1,72,28,paid?"Done":pay,17,paid?cMuted:cLeafDk,2);
            B(sx+28,ry+27,sw-190,20,Fit(note,12,sw-190,true),12,on?cBerry:cMuted);
            if(paid){Note(sx+sw-152,ry+15,140,"back tomorrow",12,cMuted,-2,2);continue;}
            var at=hens?OddCoopAt:l.at;bool here=!on&&Distance(at)<(hens?3.2f:2.5f)&&!OddBusy(ownId);
            if(!ToonBtn(sx+sw-152,ry+8,140,32,here?"Take the job":"Mark",on?cLeaf:cSun,14))continue;
            if(here){ScreenPage("");Request(hens?"odd-start":"odd-mow",hens?0:i);}
            else Track(hens?"Hen coop":"Mower, "+p.area,at);
        }
    }
    partial void OddClear(){
        if(oddGripped){oddGripped=false;holstered=oddOldHolster;}
        // The grass outlives the visit and stays cut, so oddShorn has to remember it. The props do not.
        if(oddRoot){foreach(var f in oddRoot.GetComponentsInChildren<MeshFilter>(true))Destroy(f.sharedMesh);Destroy(oddRoot.gameObject);}
        oddRoot=oddMeadow=null;oddRigs=null;oddFields=null;oddHens=null;oddSteps.Clear();oddGrass.Clear();oddBumped.Clear();
        for(int i=0;i<2;i++){oddFresh[i]=false;oddHeat[i]=0;oddSent[i]=0;}
    }
    partial void OddPart(ref System.Collections.IEnumerator run)=>run=OddChecks();
}
