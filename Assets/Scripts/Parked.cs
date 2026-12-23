using System.Collections.Generic;
using UnityEngine;
using static Scenery;
using static UnityEngine.Mathf;

// Parked cars are heavy, not nailed down. Hit one and it slides on locked wheels, bumps the next one and
// shouts about it. The host works out the slide, guests are told where the car is. Overnight everything
// is back at the kerb, so nobody has to save nine hundred bumpers.
public partial class Scenery{
    public sealed class Still{
        public Transform t;public BoxCollider hull;public CarMesh.Kind kind;public Vector3 home,vel,goal;public Quaternion homeTurn;
        public float half,wide,spin,yaw,goalYaw,alarm,roll,rollV,hop,hopV,told;public bool moved,touchy;public GameObject blink;
    }
    public readonly List<Still> still=new();
    public readonly List<Still> displaced=new();
    readonly Dictionary<Collider,int> stillOf=new();
    public int ParkedOf(Collider c)=>c&&stillOf.TryGetValue(c,out int i)?i:-1;
    void Register(Transform t,CarMesh.Kind kind,Vector3 size){
        var hull=t.gameObject.AddComponent<BoxCollider>();hull.center=V(0,size.y*.5f,0);hull.size=V(size.x*.978f,size.y,size.z);
        var c=new Still{t=t,hull=hull,kind=kind,home=t.position,homeTurn=t.rotation,yaw=t.eulerAngles.y,half=size.z*.5f,wide=size.x*.489f,touchy=Rnd(t.position.x,t.position.z,77)<.5f};
        stillOf[hull]=still.Count;still.Add(c);
    }
    public void Rock(Still c,float dt){
        float h=Min(dt,.033f);
        c.rollV+=(-c.roll*60-c.rollV*5)*h;c.roll=Clamp(c.roll+c.rollV*h,-9,9);
        c.hopV+=(-c.hop*130-c.hopV*7)*h;c.hop=Clamp(c.hop+c.hopV*h,0,.25f);
    }
    public void Seat(Still c,Vector3 at){
        at.y=Region.Ground(at.x,at.z);if(Region.Core(at.x,at.z))at.y=c.home.y<.05f?.004f:Max(at.y,.004f);
        c.t.SetPositionAndRotation(at+Vector3.up*c.hop,Quaternion.Euler(0,c.yaw,c.roll));
    }
    public void Displace(Still c){if(!c.moved){c.moved=true;displaced.Add(c);}}
    // Tow trucks work nights.
    public void Repark(){
        foreach(var c in displaced){c.t.SetPositionAndRotation(c.home,c.homeTurn);c.yaw=c.homeTurn.eulerAngles.y;c.vel=Vector3.zero;c.spin=c.roll=c.rollV=c.hop=c.hopV=0;c.alarm=0;c.moved=false;if(c.blink)c.blink.SetActive(false);}
        displaced.Clear();
    }
    public void Blink(Still c,bool on){
        if(!c.blink){
            var p=CarMesh.Plans[c.kind];var g=Group("Hazards",Vector3.zero,0,c.t);var paint=new StreetMesh();paint.Begin(g,townMat);
            for(int a=-1;a<=1;a+=2)for(int b=-1;b<=1;b+=2)paint.Block(a*(p.width*.5f-.16f),p.nose*.78f,b*(p.length*.5f-.02f),.2f,.13f,.12f,"ffb02e",18);
            paint.Finish();c.blink=g.gameObject;
        }
        if(c.blink.activeSelf!=on)c.blink.SetActive(on);
    }
}
public partial class Harbor{
    readonly List<int> sliding=new();
    static float Heft(CarMesh.Kind k)=>k is CarMesh.Kind.Van?1.25f:k is CarMesh.Kind.Suv or CarMesh.Kind.Wagon?1.15f:k is CarMesh.Kind.Hatch?.85f:1;
    // The truck meets a parked car. Returns what the truck loses, m/s.
    float Shunt(int i,Vector3 point,Vector3 normal,float closing){
        var c=city.still[i];
        float mine=1.35f+TruckLoad()*.5f,theirs=Heft(c.kind),j=1.15f*closing/(1/mine+1/theirs);
        // Part of the blow goes into the handbrake.
        var arm=point-c.t.position;arm.y=0;
        Push(i,-normal*Max(0,j/theirs-.8f),Vector3.Cross(arm,-normal).y*j/theirs*24);
        if(closing>3.4f)Share(new Packet{op="truck",text="crash",angle=closing,point=point,actor=normal});
        if(closing>5&&c.alarm<Time.time&&!Wild(c.t.position))Raise(3);
        if(closing>2.4f)TripAlarm(i);
        return j/mine;
    }
    void Push(int i,Vector3 v,float spin){
        var c=city.still[i];v.y=0;
        c.vel=Vector3.ClampMagnitude(c.vel+v,15);c.spin=Clamp(c.spin+spin,-240,240);
        c.rollV+=Vector3.Dot(c.t.right,v)*-14;c.hopV+=Min(1.4f,v.magnitude*.12f);
        city.Displace(c);if(!sliding.Contains(i))sliding.Add(i);
    }
    // Anything else that leans on a parked car: traffic, other parked cars.
    void Nudge(int i,Vector3 v,Vector3 from){
        if(v.magnitude<1.2f)return;
        var c=city.still[i];var arm=from-c.t.position;arm.y=0;
        Push(i,v,Vector3.Cross(arm.normalized,v).y*16);if(v.magnitude>2)TripAlarm(i);
    }
    void TripAlarm(int i){if(city.still[i].touchy&&Time.time>city.still[i].alarm)Share(new Packet{op="truck",text="alarm",rot=i,point=city.still[i].t.position});}
    void SetAlarm(int i){
        if(i<0||i>=city.still.Count)return;
        var c=city.still[i];bool fresh=Time.time>c.alarm;c.alarm=Time.time+9+i%5;city.Displace(c);
        if(fresh)CrowdReact("horn",c.t.position);
    }
    void Parked(int i,Vector3 at,float face){
        if(!client||i<0||i>=city.still.Count)return;
        var c=city.still[i];c.goal=at;c.goalYaw=face;c.told=Time.time;city.Displace(c);if(!sliding.Contains(i))sliding.Add(i);
    }
    // A friend who joins late gets the street as it is now.
    void TellParked(Link l){for(int i=0;i<city.still.Count;i++)if(city.still[i].moved)l.Send(new Packet{kind="ev",op="truck",text="park",rot=i,point=city.still[i].t.position,angle=city.still[i].yaw});}
    static int i4(Still c)=>Abs(RoundToInt(c.home.x+c.home.z))%5;
    readonly Collider[] nearStill=new Collider[24];
    void ShoveTick(float dt){
        for(int n=city.displaced.Count-1;n>=0;n--){
            var c=city.displaced[n];bool loud=Time.time<c.alarm;
            if(!loud){if(c.blink&&c.blink.activeSelf)city.Blink(c,false);continue;}
            bool on=Repeat(c.alarm-Time.time,.72f)>.36f;
            if(on&&(!c.blink||!c.blink.activeSelf)&&(c.t.position-pos).sqrMagnitude<90*90)PlayAt("horn",c.t.position,.42f,1.18f+i4(c)*.1f);
            city.Blink(c,on);
        }
        if(sliding.Count==0)return;
        for(int n=sliding.Count-1;n>=0;n--){
            int i=sliding[n];var c=city.still[i];var at=c.t.position;
            if(client){
                float k=1-Exp(-dt*14);c.yaw=LerpAngle(c.yaw,c.goalYaw,k);city.Rock(c,dt);city.Seat(c,Vector3.Lerp(at,c.goal,k));
                if(Time.time-c.told>1&&(at-c.goal).sqrMagnitude<.01f)sliding.RemoveAt(n);
                continue;
            }
            Slide(i,dt);
            bool rest=c.vel==Vector3.zero&&Abs(c.spin)<1&&Abs(c.roll)+c.hop*20<.1f&&Abs(c.rollV)<.5f;
            if(rest||Time.time-c.told>.09f){c.told=Time.time;if(Online)Emit(new Packet{op="truck",text="park",rot=i,point=c.t.position,angle=c.yaw});}
            if(rest){c.spin=0;sliding.RemoveAt(n);}
        }
        Physics.SyncTransforms();
    }
    void Slide(int i,float dt){
        var c=city.still[i];var step=c.vel*dt;var at=c.t.position;at.y-=c.hop;
        float turn=c.spin*dt;bool wall=false;
        int hits=Physics.OverlapBoxNonAlloc(at+step+Vector3.up*.8f,V(c.wide-.06f,.45f,c.half-.1f),nearStill,Quaternion.Euler(0,c.yaw+turn,0),Solid,QueryTriggerInteraction.Ignore);
        for(int k=0;k<hits;k++){
            var h=nearStill[k];if(h==c.hull||h==body||city.Land(h)||Ramp(h)||h.GetComponentInParent<Resident>())continue;
            var way=h.bounds.center-at;way.y=0;way.Normalize();
            if(h.transform.IsChildOf(city.pickup)){if(Vector3.Dot(way,step)>0)wall=true;continue;}
            if(Vector3.Dot(way,step)<=0&&Abs(turn)<.02f)continue;
            int other=city.ParkedOf(h),car=MotorOf(h);
            if(other>=0){
                float into=Vector3.Dot(c.vel,way);if(into>1){Nudge(other,way*into*.62f,at);if(into>2.5f)Share(new Packet{op="truck",text="crash",angle=into,point=(at+h.bounds.center)*.5f+Vector3.up*.6f,actor=-way});c.vel-=way*into*.7f;}
                wall=true;
            }else if(car>=0){var o=motors[car];float into=Vector3.Dot(c.vel,way);if(into>1){o.pushV+=way*into*.6f;pace[car]=0;o.dazed=Max(o.dazed,2);c.vel-=way*into*.6f;}wall=true;}
            else wall=true;
        }
        if(!Region.Inside(at+step,4)||Region.Void((at+step).x,(at+step).z))wall=true;
        if(wall){c.hopV+=c.vel.magnitude*.05f;c.vel*=-.18f;c.spin*=-.2f;if(c.vel.magnitude<.5f)c.vel=Vector3.zero;}
        else{at+=step;c.yaw+=turn;}
        float v=c.vel.magnitude;
        if(v>1.6f){
            RunOver(at,c.t.forward,c.half,c.wide,c.vel,Cars);
            if(Random.value<dt*26)Fx.Dust(at+c.t.right*(Random.value<.5f?-.7f:.7f)-c.t.forward*1.3f+Vector3.up*.1f,c.vel*.3f,.6f,!Region.RoadAt(at.x,at.z));
        }
        c.vel=Vector3.MoveTowards(c.vel,Vector3.zero,7.2f*dt);c.spin=MoveTowards(c.spin,0,(c.vel==Vector3.zero?420:120)*dt);
        city.Rock(c,dt);city.Seat(c,at);
    }
}
