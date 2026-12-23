using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static Scenery;
using static TownState;
using static UnityEngine.Mathf;

// CORE owner. Furniture, safes, engines and game too big for a bag. One person drags, two people carry,
// a thrown or spilled piece is a real rigid body on the host and everyone else watches the same tumble.
public partial class Scenery {
    public Transform HeavyModel(int kind){
        if(kind>=Rabbit&&kind<=Bear){
            // Laid out on its side, legs away from the carrier.
            var holder=Group("Heavy",Vector3.zero);var rig=BeastModel(kind);
            rig.t.SetParent(holder,false);
            float h=kind==Rabbit?.09f:kind==Deer?.2f:kind==Boar?.25f:.42f;
            rig.t.localRotation=Quaternion.Euler(0,0,88);rig.t.localPosition=V(kind==Rabbit?.12f:kind==Deer?.78f:kind==Boar?.5f:.58f,h,0);
            foreach(var leg in rig.legs)leg.localRotation=Quaternion.Euler((leg.localPosition.z>0?-14:12)+leg.localPosition.x*30,0,0);
            return holder;
        }
        if(kind>=Perch&&kind<=Moonjaw)return FishModel(kind);
        var t=Group("Heavy",Vector3.zero);
        switch(kind){
            case 0:
                Box(t,0,.86f,0,.76f,1.7f,.7f,"dcd6c6");Box(t,0,1.36f,.355f,.74f,.66f,.05f,"ebe5d5");Box(t,0,.52f,.355f,.74f,.98f,.05f,"ebe5d5");
                Box(t,-.3f,1.3f,.4f,.04f,.34f,.04f,chrome);Box(t,-.3f,.74f,.4f,.04f,.42f,.04f,chrome);
                Box(t,.18f,1.48f,.385f,.12f,.09f,.01f,"d9a63a");Box(t,.05f,1.2f,.385f,.09f,.12f,.01f,"b5543f");
                Box(t,.31f,.4f,.385f,.09f,.42f,.008f,"a98f6b");break;                       // rust streak
            case 1:
                Box(t,0,.24f,0,1.9f,.3f,.8f,"7d5a4b");Box(t,0,.6f,-.32f,1.9f,.56f,.2f,"8d6856");
                for(int s=-1;s<=1;s+=2)Box(t,s*.86f,.46f,.02f,.2f,.42f,.8f,"8d6856");
                for(int i=-1;i<=1;i++){Box(t,i*.51f,.45f,.08f,.49f,.15f,.6f,i==0?"a37b64":"9a735d");Box(t,i*.51f,.7f,-.2f,.47f,.36f,.12f,"9a735d").localEulerAngles=V(-8,0,0);}
                Box(t,.5f,.54f,.12f,.4f,.03f,.34f,"6b8a86").localEulerAngles=V(0,14,2);
                for(int s=-1;s<=1;s+=2)for(int k=-1;k<=1;k+=2)Box(t,s*.82f,.05f,k*.3f,.07f,.1f,.07f,"3a2b26");break;
            case 2:
                Box(t,0,.46f,0,.7f,.88f,.64f,"4a5560");Box(t,0,.48f,.33f,.6f,.76f,.05f,"5a6772");
                var dial=Cone(t,V(.1f,.56f,.355f),.085f,.05f,chrome,14,.9f);dial.localEulerAngles=V(90,0,0);
                Beam(t,V(-.18f,.44f,.4f),V(-.18f,.62f,.4f),.035f,chrome);
                for(int s=-1;s<=1;s+=2)for(int k=-1;k<=1;k+=2)Box(t,s*.27f,.02f,k*.24f,.1f,.06f,.1f,"23242c");break;
            case 3:
                Box(t,0,.62f,-.1f,1.46f,1.2f,.4f,"4a2f25");Box(t,0,.66f,.17f,1.46f,.12f,.32f,"573a2d");
                Box(t,0,.73f,.2f,1.3f,.02f,.17f,ivory);
                for(int i=0;i<13;i++)if(i%7!=2&&i%7!=6)Box(t,-.59f+i*.1f,.75f,.17f,.045f,.03f,.1f,"1d1a1f");
                for(int s=-1;s<=1;s+=2)Box(t,s*.66f,.3f,.2f,.08f,.6f,.08f,"3b241c");
                Box(t,0,1.02f,.115f,.8f,.24f,.02f,"3b241c");Box(t,0,.08f,.12f,.24f,.04f,.12f,"d9a63a");break;
            case 4:
                Box(t,0,.3f,0,.46f,.4f,.56f,"5b626b");
                for(int s=-1;s<=1;s+=2){var head=Box(t,s*.2f,.5f,0,.2f,.18f,.52f,"8a4a3a");head.localEulerAngles=V(0,0,-s*28);for(int i=0;i<3;i++)Limb(t,V(s*.26f,.36f,-.17f+i*.17f),V(s*.34f,.16f,-.17f+i*.17f),.03f,"9a7a5b",1);}
                var fan=Cone(t,V(0,.3f,.3f),.13f,.05f,iron,12,1);fan.localEulerAngles=V(90,0,0);Box(t,0,.6f,0,.18f,.08f,.3f,chrome);Box(t,0,.06f,0,.4f,.12f,.4f,"3a3f47");break;
            case Pallet:
                for(int i=-2;i<=2;i++)Box(t,i*.22f,.12f,0,.18f,.03f,.9f,"b88b55");for(int i=-1;i<=1;i++)Box(t,0,.05f,i*.4f,1f,.09f,.09f,"9b7142");
                for(int i=0;i<4;i++){Box(t,(i%2-.5f)*.48f,.3f+(i/2)*.0f,(i/2-.5f)*.42f,.46f,.34f,.4f,i%3==0?"c39a63":"b98d57");Box(t,(i%2-.5f)*.48f,.47f,(i/2-.5f)*.42f,.08f,.005f,.4f,"e9e1cf");}
                Box(t,.02f,.64f,.02f,.6f,.32f,.5f,"c39a63");Box(t,0,.4f,0,1.0f,.015f,.88f,"dfeef0");break;
            default:
                Box(t,0,.45f,0,1.06f,.86f,1.06f,"9a7347");
                for(int s=-1;s<=1;s+=2)for(int k=0;k<2;k++){
                    Box(t,s*.535f,.45f,(k-.5f)*.9f,.04f,.9f,.12f,"7d5a36");Box(t,(k-.5f)*.9f,.45f,s*.535f,.12f,.9f,.04f,"7d5a36");
                    Box(t,s*.535f,.1f+k*.7f,0,.045f,.1f,1.08f,"7d5a36");Box(t,0,.1f+k*.7f,s*.535f,1.08f,.1f,.045f,"7d5a36");
                }
                Sign(t,"FRAGILE",0,.46f,.57f,.16f,"b5463a",180);break;
        }
        return t;
    }
    // Two pieces stand in the bed, the third goes on top. Long ones lie across the rails.
    public static void HeavySlot(int slot,int kind,out Vector3 at,out Quaternion turn){
        var s=Heavies[kind].size;bool wide=Max(s.x,s.z)>1.45f;
        turn=Quaternion.Euler(0,wide&&s.z>s.x?90:s.x>1.45f?0:slot%2==0?4:-6,0);
        at=V(slot==0?.06f:-.05f,slot<2?1.1f:1.95f,slot==0?.72f:slot==1?1.72f:1.2f);
        if(wide&&slot<2)at.y=1.42f;
    }
}

public partial class Harbor {
    sealed class Load{
        public Transform t;public Rigidbody body;public BoxCollider box;public int kind;
        public bool free,streamed,held;public Vector3 goal,last;public Quaternion turn=Quaternion.identity;public float calm,knockAt,born=Time.time,flopAt;
    }
    readonly Dictionary<int,Load> loads=new();
    Heavy Hauling=>state?.HeldBy(ownId);
    Vector3 CrewFeet(int id)=>id==ownId?pos:CrewPos(id);
    float CrewYaw(int id)=>id==ownId?yaw:Avatar(id)?Avatar(id).transform.eulerAngles.y:0;
    float FloorAt(Vector3 at){
        return Physics.Raycast(at+Vector3.up*1.3f,Vector3.down,out var h,4,Solid,QueryTriggerInteraction.Ignore)?h.point.y:Region.Ground(at.x,at.z);
    }
    (Vector3 at,Quaternion turn) HeldPose(Heavy h){
        var s=Heavies[h.kind].size;bool side=s.x>s.z;float length=Max(s.x,s.z);
        var a=CrewFeet(h.a);var face=Quaternion.Euler(0,CrewYaw(h.a),0);
        if(!Heavies[h.kind].two)return (a+face*V(.3f,.92f,.42f),face*Quaternion.Euler(0,90,0));
        if(h.b<0){
            // Walked along on one edge, the near end tipped up.
            var at=a+face*V(0,0,.42f+length*.5f);at.y=FloorAt(at)+.03f;
            return (at,face*Quaternion.Euler(-9-2*Sin(stepTime*2),0,3*Sin(stepTime))*Quaternion.Euler(0,side?90:0,0));
        }
        var b=CrewFeet(h.b);var along=b-a;
        if(along.sqrMagnitude<.05f)along=face*Vector3.forward;
        var mid=(a+b)*.5f;mid.y+=.44f+.03f*Sin(Time.time*7);
        return (mid,Quaternion.LookRotation(along)*Quaternion.Euler(0,side?90:0,2.5f*Sin(Time.time*3.1f)));
    }
    void RefreshHeavy(){
        foreach(int id in loads.Keys.Where(k=>!state.heavy.Exists(h=>h.id==k)).ToArray()){Destroy(loads[id].t.gameObject);loads.Remove(id);}
        int slot=0;
        foreach(var h in state.heavy){
            if(!loads.TryGetValue(h.id,out var l)){
                l=loads[h.id]=new Load{kind=h.kind,t=city.HeavyModel(h.kind)};
                l.box=l.t.gameObject.AddComponent<BoxCollider>();var s=Heavies[h.kind].size;l.box.center=Vector3.up*s.y*.5f;l.box.size=s*.96f;
                l.body=l.t.gameObject.AddComponent<Rigidbody>();l.body.isKinematic=true;l.body.mass=Heavies[h.kind].kg*.5f;l.body.angularDamping=.6f;
                l.t.SetPositionAndRotation(h.pos,h.tilt==Vector3.zero?Quaternion.Euler(0,h.facing,0):Quaternion.Euler(h.tilt));
            }
            l.held=h.a>=0;
            if(h.cargo){
                Still(l);l.box.enabled=false;
                if(l.t.parent!=city.pickup)l.t.SetParent(city.pickup,true);
                HeavySlot(slot++,h.kind,out var at,out var turn);l.goal=at;l.turn=turn;
                continue;
            }
            if(l.t.parent)l.t.SetParent(null,true);
            l.box.enabled=!l.held;
            if(l.held)Still(l);
            else if(!l.free){l.goal=h.pos;l.turn=h.tilt==Vector3.zero?Quaternion.Euler(0,h.facing,0):Quaternion.Euler(h.tilt);}
        }
    }
    static void Still(Load l){l.free=l.streamed=false;if(!l.body.isKinematic){l.body.linearVelocity=l.body.angularVelocity=Vector3.zero;l.body.isKinematic=true;}}
    // Host only. Hands the piece to physics.
    void Free(Heavy h,Vector3 at,Quaternion turn,Vector3 velocity,Vector3 spin=default){
        RefreshHeavy();
        var l=loads[h.id];
        l.t.SetParent(null,true);l.t.SetPositionAndRotation(at,turn);
        l.free=true;l.held=false;l.calm=0;l.box.enabled=true;l.last=velocity;
        l.body.isKinematic=false;l.body.linearVelocity=velocity;l.body.angularVelocity=spin;
        l.body.collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic;
    }
    // Bounce or crash with loose straps. The bed empties itself, last piece first.
    void SpillHeavy(float force,Vector3 direction){
        if(client||!state.loose||force<4)return;
        bool any=false;
        foreach(var h in state.heavy.Where(q=>q.cargo).ToArray()){
            if(!loads.TryGetValue(h.id,out var l))continue;
            h.cargo=false;h.pos=l.t.position;any=true;
            var drift=city.pickup.rotation*Vector3.back*speed;
            Free(h,l.t.position+Vector3.up*.25f,l.t.rotation,drift*.85f+direction.normalized*force*.45f+Vector3.up*Clamp(force*.55f,2.2f,5.5f),Random.insideUnitSphere*2.4f);
            if(force<7)break;
        }
        if(any){Announce("Something fell off the truck");Changed();}
    }
    void Announce(string text){
        Toast(text);
        foreach(var p in peers)if(p.ready)p.Send(new Packet{kind="note",text=text});
    }
    float thudAt,dentAt;Vector3 haulClear;bool haulWasClear;
    readonly Collider[] around=new Collider[24];
    bool Snagged(Heavy h,Vector3 at,Quaternion turn){
        var s=Heavies[h.kind].size;
        int n=Physics.OverlapBoxNonAlloc(at+turn*Vector3.up*(s.y*.5f+.16f),s*.5f-V(.07f,.12f,.07f),around,turn,Solid,QueryTriggerInteraction.Ignore);
        for(int i=0;i<n;i++){var c=around[i];if(c!=body&&!city.Land(c)&&!c.transform.IsChildOf(city.pickup)&&!c.attachedRigidbody&&!c.GetComponentInParent<Resident>())return true;}
        return false;
    }
    void HeavyTick(float dt){
        foreach(var h in state.heavy){
            if(!loads.TryGetValue(h.id,out var l))continue;
            float k=1-Exp(-dt*20);
            if(h.cargo){
                float rattle=state.loose?Clamp01(Abs(speed)/14)*.02f*Sin(Time.time*31+h.id):0;
                l.t.localPosition=Vector3.Lerp(l.t.localPosition,l.goal+Vector3.up*rattle,1-Exp(-dt*9));l.t.localRotation=Quaternion.Slerp(l.t.localRotation,l.turn,1-Exp(-dt*9));continue;
            }
            if(h.a>=0){
                var p=HeldPose(h);
                if(IsFish(h.kind)){WagFish(l.t,Alive(l)?21:0);if(Alive(l))p.turn*=Quaternion.Euler(0,9*Sin(Time.time*19),7*Sin(Time.time*15));}
                l.t.SetPositionAndRotation(Vector3.Lerp(l.t.position,p.at,k),Quaternion.Slerp(l.t.rotation,p.turn,k));
                if(h.a==ownId)CarryTick(h,p.at,p.turn);
                if(Heavies[h.kind].two&&h.b<0&&(h.a==ownId?walkVelocity.sqrMagnitude>.4f:true)&&Time.time>thudAt&&(l.t.position-l.last).sqrMagnitude>.02f){thudAt=Time.time+.55f;PlayAt("drag",l.t.position,.5f);if(Random.value<.5f)Fx.Dust(l.t.position,Vector3.zero,.6f,false);}
                l.last=l.t.position;continue;
            }
            if(client){
                l.t.SetPositionAndRotation(Vector3.Lerp(l.t.position,l.goal,k),Quaternion.Slerp(l.t.rotation,l.turn,k));continue;
            }
            if(IsFish(h.kind))WagFish(l.t,Alive(l)?17:0);
            if(!l.free)continue;
            if(FlopFish(h,l,dt))break;
            var v=l.body.linearVelocity;float jolt=(v-l.last).magnitude;
            // Whoever was hit has already stopped the thing, so the speed from just before counts.
            var fast=l.last.sqrMagnitude>v.sqrMagnitude?l.last:v;l.last=v;
            if(jolt>2.6f&&jolt<60){
                int loss=h.kind==2||h.kind==LostCrate?0:RoundToInt((jolt-2.2f)*(h.kind==0||h.kind==3?4.2f:3));
                h.hp=Max(5,h.hp-loss);
                Share(new Packet{op="sound",text=h.kind==2||h.kind==4||h.kind==Cart?"put_metal":IsFish(h.kind)?"slap":"thud",point=l.t.position,angle=Clamp01(jolt/7)});
                Fx.Chips(l.t.position+Vector3.up*.3f,Vector3.up,h.kind>=Rabbit&&h.kind<=Bear?"8a6f55":IsFish(h.kind)?"bcd3d6":h.kind==Cart?"9aa3ab":"b39a78",Min(12,loss));
            }
            if(fast.magnitude>3.1f&&Time.time>l.knockAt)foreach(var b in Bodies(l.t.position,2.6f).Append((ownId,pos+Vector3.up)).ToArray()){
                var gap=b.Item2-l.box.bounds.center;gap.y=Max(0,Abs(gap.y)-.7f);          // shins count as much as the chest
                if(b.Item1>=900&&b.Item1<1000||gap.magnitude>Heavies[h.kind].size.magnitude*.42f+.42f)continue;
                l.knockAt=Time.time+.7f;
                if(Heavies[h.kind].kg<10)Share(new Packet{op="slap",rot=b.Item1<4?b.Item1:-9,point=fast.normalized});
                else Strike(b.Item1,fast*.75f+Vector3.up*2.4f,3.2f,1);
            }
            if(l.t.position.y<Region.Ground(l.t.position.x,l.t.position.z)-3){l.t.position=Region.OnLand(l.t.position)+Vector3.up*.5f;l.body.linearVelocity=Vector3.zero;}
            l.calm=v.sqrMagnitude<.05f&&l.body.angularVelocity.sqrMagnitude<.08f?l.calm+dt:0;
            if(l.calm<.45f||Alive(l))continue;
            Settle(h,l);break;                         // the list may have changed
        }
    }
    void Settle(Heavy h,Load l){
        Still(l);
        h.pos=l.t.position;h.tilt=l.t.eulerAngles;h.facing=l.t.eulerAngles.y;
        var bed=city.pickup.InverseTransformPoint(l.box.bounds.center);
        if(driver<0&&Abs(bed.x)<1.05f&&bed.z>.1f&&bed.z<2.7f&&bed.y>1&&state.BedUse+BedOf(h.kind)<=state.CargoMax){h.cargo=state.loose=true;Announce("Landed in the truck bed");}
        else{string said=state.Arrived(h);if(!string.IsNullOrEmpty(said))Announce(said);}
        Changed();
    }
    // Doorways are narrower than they look. Bumps cost the owner's goodwill.
    void CarryTick(Heavy h,Vector3 at,Quaternion turn){
        if(!Heavies[h.kind].two)return;
        bool snag=Snagged(h,at,turn);
        if(snag&&haulWasClear){
            body.enabled=false;body.transform.position=Vector3.Lerp(pos,haulClear,.9f);body.enabled=true;
            if(walkVelocity.magnitude>1.1f&&Time.time>dentAt){dentAt=Time.time+.8f;PlayAt("thud",at,.8f);shake=Max(shake,.3f);Request("dent",h.id);}
            walkVelocity*=.1f;
        }else{haulClear=pos;haulWasClear=!snag;}
        if(h.b>=0){
            var partner=CrewFeet(h.b);float gap=Vector3.Distance(partner,pos),reach=Max(Heavies[h.kind].size.x,Heavies[h.kind].size.z)+1.5f;
            if(gap>reach+1.6f){Toast("It slipped out of your hands");Request("letgo",0,pos);}
        }
    }
    // Pulls a pair back together before the piece tears loose.
    Vector3 Leash(Vector3 move){
        var h=Hauling;
        if(h==null||h.b<0)return move;
        var other=CrewFeet(h.a==ownId?h.b:h.a);var to=Vector3.ProjectOnPlane(other-pos,Vector3.up);
        float reach=Max(Heavies[h.kind].size.x,Heavies[h.kind].size.z)+1.1f;
        if(to.magnitude>reach){var n=to.normalized;float away=Vector3.Dot(move,n);if(away<0)move-=n*away;move+=n*Clamp((to.magnitude-reach)*3,0,3);}
        else if(to.magnitude<reach-.9f){var n=to.normalized;float closer=Vector3.Dot(move,n);if(closer>0)move-=n*closer;}
        return move;
    }
    float HaulPace{get{var h=Hauling;return h==null?1:!Heavies[h.kind].two?.94f:h.b<0?h.kind==2||h.kind==3||h.kind==Bear?.3f:.42f:.78f;}}
    void LetGo(){if(Hauling!=null)Request("letgo",0,pos);}

    Heavy NearestHeavy(float range,int kind=-1){
        Heavy best=null;float near=range;
        foreach(var h in state.heavy){
            if(h.cargo||kind>=0&&h.kind!=kind||!loads.TryGetValue(h.id,out var l))continue;
            var c=l.t.TransformPoint(l.box.center);float d=Vector3.Distance(cam.transform.position,l.box.enabled?l.box.ClosestPoint(cam.transform.position):c);
            if(d<near&&Vector3.Dot((c-cam.transform.position).normalized,cam.transform.forward)>.6f){near=d;best=h;}
        }
        return best;
    }
    bool AimHeavy(){
        var h=NearestHeavy(2.5f);
        if(h==null)return false;
        string name=Heavies[h.kind].name.ToLowerInvariant();
        if(h.a>=0)return Heavies[h.kind].two&&h.b<0&&h.a!=ownId&&Offer("heavy","Grab the other end",CrewName(h.a)+" could use a hand",h.id);
        string note=h.kind==LostCrate?"Hold T to pry it open  ·  a bat is quicker":h.job==1?"For "+Addresses[state.moveTo].name+"  ·  "+h.hp+"% intact":!Heavies[h.kind].two?"Light enough for one":Online?"Two people carry it twice as fast":Heavies[h.kind].kg+" kg";
        return Offer("heavy",(Heavies[h.kind].two?"Drag the ":"Pick up the ")+name,note,h.id);
    }
    bool AimHaul(){
        var h=Hauling;bool two=Heavies[h.kind].two,solo=two&&h.b<0;
        if(Distance(state.Tail)<3.3f&&driver<0)return Offer("haul",state.BedUse+BedOf(h.kind)>state.CargoMax?"The truck bed is full":"Lift it onto the truck","Bed "+state.BedUse+" / "+state.CargoMax);
        return Offer("haul","Set it down",solo?"Too heavy to throw alone":"Hold LMB and let go to throw");
    }
    void HaulKey(){
        if(Distance(state.Tail)<3.3f&&driver<0&&state.BedUse+BedOf(Hauling.kind)<=state.CargoMax){Request("heave",0,pos);PlayAt("heave",pos+Vector3.up,.9f);}
        else Request("letgo",0,pos);
    }
    float hurlAt=-1;
    float HurlCharge=>hurlAt<0?0:Clamp01((Time.time-hurlAt)/.8f);
    void HaulInput(){
        var h=Hauling;
        if(Heavies[h.kind].two&&h.b<0){if(Input.GetMouseButtonDown(0)){PlayAt("grunt",pos,.6f);shake=Max(shake,.2f);}hurlAt=-1;return;}
        if(Input.GetMouseButtonDown(0))hurlAt=Time.time;
        if(hurlAt>0&&Input.GetMouseButtonUp(0)){
            float c=Max(.3f,HurlCharge);hurlAt=-1;
            float light=Heavies[h.kind].two?1:1.7f;
            PlayAt("throw",pos+Vector3.up,.9f);
            Request("hurl",0,(cam.transform.forward+Vector3.up*.45f).normalized*c*5.6f*light);
        }
    }
    float pry;int pryId;
    void PryCrate(Heavy h,float amount){
        if(pryId!=h.id){pryId=h.id;pry=0;}
        pry+=amount;
        if(amount>.1f){PlayAt("put_wood",h.pos,1);Fx.Chips(h.pos+Vector3.up*.6f,Vector3.up,"b39a78",9);}
        if(pry>=1){pry=0;pryId=0;PlayAt("crash_soft",h.pos,.9f);Fx.Chips(h.pos+Vector3.up*.6f,Vector3.up,"b39a78",16);Request("crate",h.id);}
    }
    void PryTick(float dt){
        if(Hauling!=null||action!="heavy"||!Input.GetKey(KeyCode.T))return;
        var h=state.heavy.Find(q=>q.id==target);
        if(h==null||h.kind!=LostCrate)return;
        PryCrate(h,dt*.28f);if(Random.value<dt*2.5f)PlayAt("scrape",h.pos,.5f);
    }
    // Host side of everything above.
    string HeavyAction(string op,int id,Vector3 actor,Vector3 point,int who){
        switch(op){
            case "grip":
                if(who==driver||who==passenger||Seated(who))return "Get out of the truck first";
                string said=state.Grip(id,who,actor);
                return said;
            case "letgo":{
                var h=state.HeldBy(who);if(h==null)return "";
                var p=HeldPose(h);bool last=h.b<0||h.a<0;
                string r=state.LetGo(who,p.at,p.turn.eulerAngles.y);
                if(!state.heavy.Contains(h))return r;
                if(h.a<0)Free(h,p.at+Vector3.up*.04f,p.turn,Vector3.zero);
                return r;
            }
            case "hurl":{
                var h=state.HeldBy(who);if(h==null||point.sqrMagnitude>120)return "";
                var p=HeldPose(h);h.a=h.b=-1;h.pos=p.at;
                Free(h,p.at+Vector3.up*.2f,p.turn,point,Vector3.Cross(Vector3.up,point)*.25f);
                return "";
            }
            case "heave":return state.Heave(who,actor);
            case "unheave":return state.Unheave(id,who,actor);
            case "dent":{var h=state.heavy.Find(q=>q.id==id);if(h!=null&&h.kind!=2&&h.kind!=LostCrate)h.hp=Max(5,h.hp-Random.Range(2,6));return "";}
        }
        return null;
    }
}
