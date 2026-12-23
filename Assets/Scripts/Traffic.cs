using System.Collections.Generic;
using UnityEngine;
using static Scenery;
using static UnityEngine.Mathf;

// CARS owner. A small pool of cars that lives around the players. They come out of side streets, follow
// each other, brake late, honk, squeeze past whatever is parked in their way and get shoved about.
// The host drives them, guests see the same poses. How a body leans is worked out on every machine.
public partial class Scenery{
    public sealed class Motor{
        public CarMesh.Kind kind;public Transform root,body,front,rear,rider;public BoxCollider hull;
        public float half,wide;
        // Host only.
        public Streets.Track way,then;public float s,side,sideGoal,passed,stuck,honkAt,dazed,spin,spinV,back,mood,room,brave;public int why,by;        // what it waits for: 0 crossing, 1 car, 2 truck or litter, 3 person
       
        public Vector3 push,pushV;public bool live,inside,held;public float waited;
        // Everybody.
        public Vector3 at,dir=Vector3.forward,wasAt,wasV,want,wantDir;public float turn;
        public float pitch,pitchV,roll,rollV,hop,hopV,bump,flash;public Transform[] beacon;
    }
    static readonly CarMesh.Kind[] cruisers={CarMesh.Kind.Taxi,CarMesh.Kind.Sedan,CarMesh.Kind.Van,CarMesh.Kind.Hatch,CarMesh.Kind.Suv,CarMesh.Kind.Wagon,CarMesh.Kind.Box,CarMesh.Kind.Sedan,CarMesh.Kind.Coupe,CarMesh.Kind.Hatch,CarMesh.Kind.Taxi,CarMesh.Kind.Van,CarMesh.Kind.Gt,CarMesh.Kind.Wagon};
    readonly Dictionary<string,Mesh> garage=new();
    public Mesh CarBody(CarMesh.Kind kind,int paint,bool wheels,bool lit){
        string col=kind==CarMesh.Kind.Taxi?"d9a531":kind==CarMesh.Kind.Cruiser?"2e3440":CarMesh.Paints[(paint%CarMesh.Paints.Length+CarMesh.Paints.Length)%CarMesh.Paints.Length];
        string key=kind+col+wheels+lit;
        if(!garage.TryGetValue(key,out var mesh)){garage[key]=mesh=CarMesh.Make(kind,col,wheels,lit);mesh.UploadMeshData(true);}
        return mesh;
    }
    Transform Piece(string name,Mesh mesh,Material mat,Transform parent){
        var t=Group(name,Vector3.zero,0,parent);
        t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=mat;
        return t;
    }
    // Ten people do all the driving in Pinebay. Each is posed once and frozen into a mesh.
    readonly Dictionary<int,Mesh> chauffeurs=new();
    Mesh Chauffeur(int who,CarMesh.Kind kind){
        int key=who*20+(int)kind;
        if(chauffeurs.TryGetValue(key,out var mesh))return mesh;
        int keep=serial;
        var r=kind==CarMesh.Kind.Cruiser?Officer(Vector3.zero,0,who%2):Cast(Vector3.zero,0,Look.Street(who*37+11));serial=keep;
        var seat=CarMesh.Seat(kind);float roof=CarMesh.Ceiling(kind)-seat.y,over=Max(0,r.Tall*.97f-roof);
        // Heads stay under the roof. Tall people hunch over the wheel, very tall ones send a smaller cousin.
        float lean=Clamp(who%3==0?9+over*22:3+over*16,2,17);
        if(over>.1f)r.transform.localScale*=Max(.8f,1-(over-.1f)*.75f);
        r.Lean(Clamp(4+over*42,4,22));
        var hub=V(seat.x,seat.y+.44f,seat.z+.43f);
        mesh=new Mesh{name="Driver "+who};
        // Hair and hats count too: whoever still touches the roof after the first sitting gets a lower seat.
        float sink=0;
        for(int go=0;go<2;go++){
        for(int i=0;i<30;i++){
            r.Legs(V(0,-.25f,1),1);
            r.SitAt(seat+V(-Min(.12f,over*.3f),.04f-sink,0),Quaternion.identity,lean);
            if(who%3==0)r.Hold(0,V(-CarMesh.Plans[kind].width*.5f-.03f,seat.y+.56f,seat.z+.22f));else r.Hold(0,hub+V(-.16f,.03f,0));
            r.Hold(1,hub+V(.16f,.05f,0));
            r.Sample(.04f);
        }
        r.Freeze(mesh,seat);
        sink=Min(.2f,mesh.bounds.max.y-roof+.03f);if(sink<=0)break;
        }
        Object.DestroyImmediate(r.gameObject);
        return chauffeurs[key]=mesh;
    }
    public Motor MakeMotor(int id){
        // Three patrol cars among thirty. Usually one of them is somewhere near.
        var kind=id is 4 or 14 or 25?CarMesh.Kind.Cruiser:cruisers[id%cruisers.Length];var plan=CarMesh.Plans[kind];
        var c=new Motor{kind=kind,half=plan.length*.5f+.12f,wide=plan.width*.5f,root=Group(kind+" / traffic",Vector3.zero),mood=Repeat(id*.6180339f,1)};
        c.body=Piece("Body",CarBody(kind,id*5+2,false,true),townMat,c.root);
        var axle=Axle(kind);
        c.front=Piece("Front wheels",axle,townMat,c.root);c.front.localPosition=V(0,plan.wheel,plan.front);
        c.rear=Piece("Rear wheels",axle,townMat,c.root);c.rear.localPosition=V(0,plan.wheel,plan.rear);
        var mesh=Chauffeur(id%10,kind);
        c.rider=Piece("Driver",mesh,skinMat,c.body);c.rider.localPosition=CarMesh.Seat(kind);
        c.hull=c.root.gameObject.AddComponent<BoxCollider>();
        float tall=kind==CarMesh.Kind.Box?2.95f:plan.height;
        c.hull.center=V(0,tall*.5f+.08f,0);c.hull.size=V(plan.width,tall-.16f,plan.length+.16f);
        if(kind==CarMesh.Kind.Cruiser)c.beacon=Beacon(c);
        c.root.gameObject.SetActive(false);
        return c;
    }
    readonly Dictionary<CarMesh.Kind,Mesh> axles=new();
    Mesh Axle(CarMesh.Kind kind){if(!axles.TryGetValue(kind,out var m))axles[kind]=m=CarMesh.Axle(kind);return m;}

    // Weight you can see. The body hangs on springs and answers to what the car really does.
    public void Sway(Motor c,float dt,float pace){
        if(dt<=0)return;
        var v=(c.root.position-c.wasAt)/dt;c.wasAt=c.root.position;
        if(v.sqrMagnitude>900)v=c.wasV;
        v=Vector3.Lerp(c.wasV,v,1-Exp(-dt*22));
        var a=Vector3.ClampMagnitude((v-c.wasV)/dt,38);c.wasV=v;
        var local=Quaternion.Inverse(c.root.rotation)*a;
        if(a.magnitude>20)c.hopV+=a.magnitude*.0011f;
        float roll=Abs(pace);
        c.bump-=roll*dt;
        if(c.bump<0){c.bump=5+Repeat(c.root.position.x*3.7f+c.root.position.z*1.9f,14);c.hopV+=.1f+roll*.018f;c.rollV+=(Repeat(c.bump*7,2)-1)*roll*2.2f;}
        float h=Min(dt,.033f);
        c.pitchV+=((-local.z*.62f-c.pitch)*70-c.pitchV*6.2f)*h;c.pitch=Clamp(c.pitch+c.pitchV*h,-8,8);
        c.rollV+=((local.x*.95f-c.roll)*52-c.rollV*4.6f)*h;c.roll=Clamp(c.roll+c.rollV*h,-13,13);
        c.hopV+=(-c.hop*130-c.hopV*7)*h;c.hop=Clamp(c.hop+c.hopV*h,-.09f,.3f);
        float idle=roll<.3f?Sin(Time.time*31+c.mood*9)*.0035f:0;
        // The body turns about the axles, not about the road.
        c.body.localRotation=Quaternion.Euler(c.pitch,0,c.roll);
        c.body.localPosition=V(0,c.hop+idle,0)+(V(0,.42f,0)-c.body.localRotation*V(0,.42f,0));
        // Heads are heavier than cars.
        c.rider.localRotation=Quaternion.Euler(c.pitch*1.7f,0,c.roll*1.2f+Sin(Time.time*2.3f+c.mood*20)*2);
        float r=CarMesh.Plans[c.kind].wheel;c.turn=Repeat(c.turn+Vector3.Dot(v,c.root.forward)*dt/r*Rad2Deg,360);
        var spin=Quaternion.Euler(c.turn,0,0);c.rear.localRotation=spin;
        c.front.localRotation=Quaternion.Euler(0,Clamp(local.x*2.4f,-26,26)*(roll>.5f?1:0),0)*spin;
    }
}
public sealed partial class Resident{
    public void PassThrough(Collider car,bool on){
        if(limbs==null||!car||!car.enabled||!car.gameObject.activeInHierarchy)return;
        foreach(var l in limbs)if(l.hull.enabled&&l.hull.gameObject.activeInHierarchy){Physics.IgnoreCollision(l.hull,car,on);l.mass.maxDepenetrationVelocity=3;}
    }
    // Skinned pose to plain mesh, relative to a point in the world.
    public void Freeze(Mesh into,Vector3 origin){
        body.BakeMesh(into,true);
        var v=into.vertices;var n=into.normals;var m=transform.localToWorldMatrix;
        for(int i=0;i<v.Length;i++){v[i]=m.MultiplyPoint3x4(v[i])-origin;n[i]=m.MultiplyVector(n[i]).normalized;}
        into.vertices=v;into.normals=n;into.RecalculateBounds();
    }
}

public partial class Harbor{
    const int Cars=30;
    readonly Motor[] motors=new Motor[Cars];
    readonly Transform[] drivers=new Transform[Cars];       // same cars, for whoever only needs the shape
    readonly float[] pace=new float[Cars];
    readonly float[] trafficOut=new float[Cars*2];
    float[] trafficTarget;
    bool calm;                                              // checks that need an empty road
    float callAt,lookAt;
    readonly List<(int code,Vector3 at)> crowd=new();
    readonly List<(Vector3 at,float r)> litter=new();
    readonly List<Vector3> watchers=new();
    readonly Dictionary<int,float> bumped=new();
    Vector3 CarVelocity(int i)=>motors[i]==null||!motors[i].live?drivers[i].forward*pace[i]:motors[i].dir*pace[i]+motors[i].pushV;

    void BeginTraffic(){
        trafficTarget=null;Streets.Build();
        for(int i=0;i<Cars;i++){
            if(motors[i]==null){motors[i]=city.MakeMotor(i);drivers[i]=motors[i].root;}
            Garage(i);
        }
        callAt=lookAt=0;
        if(!client&&!calm){Watch();for(int i=0;i<200&&Live()<Quota();i++)Dispatch(true);}
        Physics.SyncTransforms();
    }
    void Garage(int i){
        var c=motors[i];c.live=c.inside=false;c.way=c.then=null;pace[i]=0;c.pushV=c.push=Vector3.zero;c.spin=c.spinV=c.side=c.sideGoal=c.stuck=c.dazed=c.back=0;
        if(drivers[i].gameObject.activeSelf)drivers[i].gameObject.SetActive(false);
    }
    int Live(){int n=0;foreach(var c in motors)if(c.live)n++;return n;}
    // Busy by day, thin at night. Friends who split up get some of their own.
    int Quota(){
        if(calm)return 0;
        float h=state.hour,day=Clamp01((h-5.5f)*.7f)*Clamp01((22.5f-h)*.4f);
        int groups=1;
        for(int i=1;i<watchers.Count;i++){bool own=true;for(int j=0;j<i;j++)own&=(watchers[i]-watchers[j]).sqrMagnitude>110*110;if(own)groups++;}
        return Min(Cars,RoundToInt(Mathf.Lerp(8,22,day)+(groups-1)*Mathf.Lerp(3,7,day)));
    }
    void Watch(){
        watchers.Clear();watchers.Add(Driving?state.truck:pos);
        foreach(var p in peers)if(p.ready)watchers.Add(Seated(p.id)?state.truck:p.player);
    }
    float FromPlayers(Vector3 p){
        float d=1e9f;foreach(var w in watchers)d=Min(d,V(w.x-p.x,0,w.z-p.z).sqrMagnitude);
        return Sqrt(d);
    }
    // Would anyone notice a car appear or vanish here?
    bool Noticed(Vector3 p){
        bool Sees(Vector3 eye,Vector3 aim){
            var to=p+Vector3.up*1.1f-eye;float d=to.magnitude;
            if(d>165)return false;
            if(d<26)return true;
            aim.y=0;to.y*=.2f;
            if(Vector3.Angle(aim,to)>78)return false;
            return !Physics.Raycast(eye,(p+Vector3.up*1.6f-eye).normalized,d-4,Solid,QueryTriggerInteraction.Ignore);
        }
        if(Sees(cam.transform.position,cam.transform.forward))return true;
        foreach(var q in peers)if(q.ready&&Sees((Seated(q.id)?state.truck:q.player)+Vector3.up*2.4f,q.aim==Vector3.zero?Vector3.forward:q.aim))return true;
        return false;
    }
    // One look along a lane. Something the size of a car has to fit all the way.
    bool Open(Streets.Edge e){
        if(Time.time-e.checkedAt<(e.shut?45:400))return !e.shut;
        e.checkedAt=Time.time;e.shut=false;
        for(float s=1;s<e.lane.length&&!e.shut;s+=3.6f){
            var p=e.lane.At(s,out var dir);p.y=Region.Ground(p.x,p.z);
            int n=Physics.OverlapBoxNonAlloc(p+Vector3.up*1.15f,V(.98f,.55f,1.7f),nearTruck,Quaternion.LookRotation(dir),Solid,QueryTriggerInteraction.Ignore);
            for(int i=0;i<n;i++)if(Fixed(nearTruck[i])){e.shut=true;break;}
        }
        return !e.shut;
    }
    bool Fixed(Collider c){
        if(c==body||city.Land(c)||Ramp(c)||c.transform.IsChildOf(city.pickup)||c.GetComponentInParent<Resident>())return false;
        return MotorOf(c)<0;
    }
    int MotorOf(Collider c){for(int i=0;i<Cars;i++)if(motors[i]!=null&&motors[i].hull==c)return i;return -1;}
    Streets.Edge Next(Streets.Edge e,Vector3 near){
        float best=0;Streets.Edge pick=null;
        foreach(var x in e.b.exits){
            if(x==e.back||!Open(x))continue;
            float w=.6f+Random.value;
            float bend=Abs(Streets.Turn(e,x).bend);if(bend<30)w*=2.1f;else if(bend>120)w*=.1f;
            // The city wants an audience: far away cars drift toward whoever is watching.
            float now=(e.b.at-near).magnitude,later=(x.b.at-near).magnitude;
            if(now>50)w*=later<now?2.6f:.45f;
            if(w>best){best=w;pick=x;}
        }
        return pick;
    }
    Vector3 Closest(Vector3 p){var b=watchers[0];foreach(var w in watchers)if((w-p).sqrMagnitude<(b-p).sqrMagnitude)b=w;return b;}
    // Puts one more car on a lane somebody will look at soon, but is not looking at now.
    bool Dispatch(bool open=false){
        int id=-1;int skip=Random.Range(0,Cars);
        for(int i=0;i<Cars;i++)if(!motors[(i+skip)%Cars].live){id=(i+skip)%Cars;break;}
        if(id<0||watchers.Count==0)return false;
        var who=watchers[Random.Range(0,watchers.Count)];
        // Serve the player with the fewest cars first.
        float least=1e9f;
        foreach(var w in watchers){int n=0;foreach(var c in motors)if(c.live&&(c.at-w).sqrMagnitude<120*120)n++;if(n<least){least=n;who=w;}}
        for(int tries=0;tries<14;tries++){
            var e=Streets.edges[Random.Range(0,Streets.edges.Count)];
            if((e.a.at-who).magnitude>175&&(e.b.at-who).magnitude>175)continue;
            float s=Random.Range(.5f,Max(.6f,e.lane.length-14));
            var p=e.lane.At(s,out var dir);
            float d=(p-V(who.x,0,who.z)).magnitude;
            if(d>140||d<(open?16:58)||FromPlayers(p)<(open?13:50))continue;
            // Prefer traffic that is on its way here.
            if(Vector3.Dot(dir,who-p)<0&&Random.value<.6f)continue;
            p.y=Region.Ground(p.x,p.z);
            bool room=!TruckNear(p,9);
            foreach(var c in motors)if(c.live&&(c.at-p).sqrMagnitude<13*13)room=false;
            if(!room||!Open(e)||!open&&Noticed(p))continue;
            Send(id,e,s);pace[id]=6;return true;
        }
        return false;
    }
    bool TruckNear(Vector3 p,float r)=>(state.truck-p).sqrMagnitude<r*r;
    void Send(int id,Streets.Edge e,float s){
        Garage(id);var c=motors[id];
        c.live=true;c.way=e.lane;c.s=s;c.then=null;c.honkAt=Time.time+2;
        Place(c,true);c.wasAt=c.root.position;c.wasV=c.dir*pace[id];
        c.root.gameObject.SetActive(true);
    }
    // Lane position plus everything that ever pushed it off the lane.
    void Place(Motor c,bool snap){
        var p=c.way.At(c.s,out var dir);
        var right=V(dir.z,0,-dir.x);
        var at=p+right*c.side+c.push;
        float slew=c.sideGoal-c.side;
        c.dir=Quaternion.Euler(0,c.spin,0)*dir;
        var face=Quaternion.Euler(0,Clamp(slew*9,-24,24),0)*c.dir;
        at.y=Region.Ground(at.x,at.z);
        float up=(Region.Ground(at.x+face.x*1.4f,at.z+face.z*1.4f)-Region.Ground(at.x-face.x*1.4f,at.z-face.z*1.4f))/2.8f;
        c.at=at;c.wantDir=face;
        var q=Quaternion.LookRotation(V(face.x,Clamp(up,-.4f,.4f),face.z));
        c.root.SetPositionAndRotation(at,snap?q:Quaternion.Slerp(c.root.rotation,q,.35f));
    }

    void Avenues(float dt){
        if(motors[0]==null)return;
        dt=Min(dt,.075f);
        if(client)FollowTraffic(dt);else DriveAll(dt);
        BounceOff();SpareTick();SignalTick();ShoveTick(dt);
    }
    float dingAt;
    // Me running into somebody's door. Every machine checks its own player.
    void BounceOff(){
        if(Driving||selfDown||!body.enabled)return;
        var v=walkVelocity+shove;v.y=0;
        for(int i=0;i<Cars;i++){
            var c=motors[i];if(!c.live||(c.at-pos).sqrMagnitude>25||Abs(pos.y-c.at.y)>1.3f)continue;
            var q=Quaternion.Inverse(c.root.rotation)*(pos-c.root.position);
            float ox=c.wide+.37f-Abs(q.x),oz=c.half+.27f-Abs(q.z);
            if(ox<=0||oz<=0)continue;
            var way=c.root.rotation*(ox<oz?V(Sign(q.x),0,0):V(0,0,Sign(q.z)));way.y=0;way.Normalize();
            var car=c.dir*pace[i];if(car.magnitude>2.6f)continue;      // that one is the car's fault
            Step(way*Min(.25f,Min(ox,oz)-.03f));
            float closing=-Vector3.Dot(v-car,way);
            if(closing<2.4f||Time.time<dingAt)continue;
            dingAt=wallAt=Time.time+.55f;
            c.rollV+=closing*7*Vector3.Dot(way,-(c.root.rotation*Vector3.right));c.hopV+=closing*.03f;
            PlayAt("thud",pos+Vector3.up,.5f+closing*.07f,1.2f);tip_.v+=closing*18;shake=Max(shake,closing*.08f);
            // Jogging gets you a bruise and two steps back. Sprinting gets you a look at the sky.
            if(closing>6.2f)Topple(ownId,way*2.8f+Vector3.up*2.6f,1.6f);
            else{shove+=way*(1.2f+closing*.55f);walkVelocity*=.1f;PlayAt("grunt",pos+Vector3.up*1.5f,.4f);}
            if(!client&&Time.time>c.honkAt){c.honkAt=Time.time+2.5f;Beep(i);}
        }
    }
    void DriveAll(float dt){
        Watch();
        if(Time.time>=lookAt){
            lookAt=Time.time+.09f;crowd.Clear();
            foreach(var w in watchers)foreach(var b in Bodies(w,95))if(!Seated(b.code)&&!crowd.Exists(q=>q.code==b.code))crowd.Add(b);
            // The town never lists the player at this machine among the bodies.
            if(!Seated(ownId))crowd.Add((ownId,Me));
            litter.Clear();
            foreach(var h in state.heavy)if(!h.cargo)litter.Add((h.pos,.8f));
            foreach(var w in state.wrecks)if(w.state!=2)litter.Add((w.pos,w.state==3?1.2f:2.1f));
            foreach(var p in city.displaced)litter.Add((p.t.position,1.9f));
        }
        if(Time.time>=callAt){
            callAt=Time.time+.22f;
            int live=Live(),quota=Quota(),near=0;
            for(int i=0;i<Cars&&!calm;i++){
                var c=motors[i];if(!c.live)continue;
                float d=FromPlayers(c.at);if(d<150)near++;
                if(d>240||(d>150||live>quota&&d>45||c.stuck>26&&d>32)&&!Noticed(c.at)){Garage(i);live--;}
            }
            // After a tow or a bus ride the streets start full, nobody saw them empty.
            if(live<quota){bool fresh=near==0;for(int i=0;i<(fresh?60:3)&&live<quota;i++)if(Dispatch(fresh))live++;}
        }
        for(int i=0;i<Cars;i++)if(motors[i].live)Drive(i,dt);
        for(int i=0;i<Cars;i++)if(motors[i].live){
            if(motors[i].pushV!=Vector3.zero||motors[i].spinV!=0)Skid(i,dt);
            Place(motors[i],false);city.Sway(motors[i],dt,pace[i]);
        }
        Physics.SyncTransforms();
        for(int i=0;i<Cars;i++){
            var c=motors[i];
            if(!c.live){trafficOut[i*2]=trafficOut[i*2+1]=-1;continue;}
            var p=c.at;
            float face=Atan2(c.wantDir.x,c.wantDir.z)*Rad2Deg;
            trafficOut[i*2]=Mathf.Round((p.x+450)*20)*256+RoundToInt(Repeat(face,360)/360*256)%256;
            trafficOut[i*2+1]=Mathf.Round((p.z+650)*20)*64+Min(63,RoundToInt(Max(0,pace[i])*4));
        }
    }
    void FollowTraffic(float dt){
        if(trafficTarget==null||trafficTarget.Length!=Cars*2)return;
        float k=1-Exp(-dt*13);
        for(int i=0;i<Cars;i++){
            var c=motors[i];
            if(trafficTarget[i*2]<0){if(c.live)Garage(i);continue;}
            int a=(int)trafficTarget[i*2],b=(int)trafficTarget[i*2+1];
            var p=V((a>>8)*.05f-450,0,(b>>6)*.05f-650);float face=(a&255)/256f*360;
            pace[i]=(b&63)*.25f;
            var fwd=Quaternion.Euler(0,face,0)*Vector3.forward;
            bool fresh=!c.live||(p-c.at).sqrMagnitude>100;
            // Drive on between packets, then ease onto the latest word from the host.
            c.at=fresh?p:Vector3.Lerp(c.at+c.dir*pace[i]*dt,p+fwd*pace[i]*.05f,k);
            c.dir=fresh?fwd:Vector3.Slerp(c.dir,fwd,k).normalized;c.live=true;
            var at=c.at;at.y=Region.Ground(at.x,at.z);
            float up=(Region.Ground(at.x+c.dir.x*1.4f,at.z+c.dir.z*1.4f)-Region.Ground(at.x-c.dir.x*1.4f,at.z-c.dir.z*1.4f))/2.8f;
            c.root.SetPositionAndRotation(at,Quaternion.LookRotation(V(c.dir.x,Clamp(up,-.4f,.4f),c.dir.z)));
            if(fresh){c.wasAt=at;c.wasV=c.dir*pace[i];c.root.gameObject.SetActive(true);}
            city.Sway(c,dt,pace[i]);
        }
        Physics.SyncTransforms();
    }

    // The next 27 metres of road, bend included, one spot every three metres.
    readonly Vector3[] path=new Vector3[10],bearing=new Vector3[10];
    int LookAhead(Motor c){
        for(int k=0;k<path.Length;k++){
            float s=c.s+k*3;var t=c.way;
            if(s>t.length&&(t.edge==null||c.then!=null)){
                s-=t.length;t=t.edge==null?t.to.lane:c.then;
                if(s>t.length&&t.edge==null){s-=t.length;t=t.to.lane;}
            }
            if(s>t.length)return k;
            path[k]=t.At(s,out var d)+V(d.z,0,-d.x)*c.side+c.push;bearing[k]=d;
        }
        return path.Length;
    }
    // What a driver sees: speed limit, bend, the car in front, a truck where no truck should be, you.
    void Drive(int i,float dt){
        var c=motors[i];c.way.At(c.s,out var dir);var right=V(dir.z,0,-dir.x);
        float cruise=(c.way.edge!=null&&c.way.length>110?11.5f:8.6f)+c.mood*2.4f,limit=cruise;
        const float Brake=5.6f;
        float gapAhead=99;int what=0;bool held=false;           // 1 car, 2 truck or litter, 3 person
        void Stop(float gap,int kind,int by=-1){
            if(gap>=gapAhead)return;
            gapAhead=gap;c.by=by;what=kind;held=false;limit=Min(limit,Sqrt(2*Brake*Max(0,gap)));
        }
        // Where the car will be, once it finishes moving over.
        var lane=c.at+right*(c.sideGoal-c.side);
        for(int j=0;j<Cars;j++){
            var o=motors[j];if(j==i||!o.live)continue;
            var to=o.at-lane;float f=Vector3.Dot(to,dir);
            if(f<0||f>26)continue;
            float l=Vector3.Dot(to,right),same=Vector3.Dot(o.dir,dir);
            if(same<-.3f&&Abs(l)>1.5f)continue;
            if(c.stuck>11&&same<.5f&&pace[j]<.4f)continue;     // two cars waiting for each other: somebody has to squeeze past
            float cross=Sqrt(Max(0,1-same*same));
            if(Abs(l)>1.05f+o.wide*Abs(same)+o.half*.62f*cross)continue;
            float gap=f-c.half-(o.half*Abs(same)+o.wide*cross)-1.6f;
            // A moving car in front takes its stopping distance along.
            if(same>.3f)gap+=pace[j]*pace[j]/(2*Brake)*.8f+pace[j]*.1f;
            // Somebody queueing for a crossing is not an obstacle, so nobody overtakes the queue into oncoming cars.
            Stop(gap,o.dazed>0||o.stuck>5&&o.why>=2?2:1,j);
            if(gapAhead==gap&&same>.6f)held=o.held;             // the whole queue is waiting for the light, not for each other
        }
        float squeeze=0;
        {
            var to=state.truck-c.at;var tf=Heading*Vector3.back;var tr=Heading*Vector3.right;
            float f=Vector3.Dot(to,dir),l=Vector3.Dot(to,right)-(c.sideGoal-c.side);
            float ef=2.45f*Abs(Vector3.Dot(tf,dir))+1.2f*Abs(Vector3.Dot(tr,dir)),el=2.45f*Abs(Vector3.Dot(tf,right))+1.2f*Abs(Vector3.Dot(tr,right));
            float need=el+c.wide+.35f;
            if(f>-c.half&&f<28&&Abs(l)<need&&Abs(to.y)<3){
                float along=Vector3.Dot(TruckVelocity,dir);
                float gap=f-c.half-ef-1.9f+(along>1?along*along/(2*Brake)*.8f:0);
                Stop(gap,2,100);
                if(Abs(speed)<1.2f)squeeze=l>0?need-l:0;       // how far left would clear it
                if(gap+1.9f<.12f&&f>0&&pace[i]>1.5f&&Abs(l)<need-.4f)HitTruck(i,dir);
            }
        }
        // A couch behind a crossing must not close the whole town. Wait, swear, then squeeze past it.
        if(c.why==2&&c.stuck>4+c.mood*3)c.brave=Time.time+5;
        if(Time.time>c.brave)foreach(var x in litter){
            var to=x.at-lane;float f=Vector3.Dot(to,dir);
            if(f>0&&f<24&&Abs(Vector3.Dot(to,right))<x.r+c.wide+.2f)Stop(f-c.half-x.r-1.4f,2,200);
        }
        int seen=-1;float scare=99;
        foreach(var b in crowd){
            if((b.at-c.at).sqrMagnitude>29*29||Abs(b.at.y-c.at.y)>2.6f)continue;
            if(seen<0)seen=LookAhead(c);
            for(int k=0;k<seen;k++){
                var to=b.at-path[k];float f=Vector3.Dot(to,bearing[k]);
                if(f<(k==0?0:-1.55f)||f>1.55f)continue;
                float l=Abs(to.x*bearing[k].z-to.z*bearing[k].x),gap=k*3+f-c.half-1.5f;
                // In the way: stop. On the tarmac next to me: crawl and honk. Waiting at the kerb: ease off.
                if(l<c.wide+.75f){Stop(gap,3);scare=Min(scare,gap);}
                else if(l<c.wide+2.3f){limit=Min(limit,Sqrt(4.2f*4.2f+2*Brake*Max(0,gap)));scare=Min(scare,gap);}
                else if(l<c.wide+3.7f)limit=Min(limit,Sqrt(7*7+2*Brake*Max(0,gap)));
                break;
            }
        }
        if(scare<10&&pace[i]>2.6f&&Time.time>c.honkAt&&FromPlayers(c.at)<70){c.honkAt=Time.time+2.6f+c.mood*2;Beep(i);}
        // Crossings: first come, first served. Slow for a bend, wait if the exit is full.
        float left=c.way.length-c.s;
        if(c.then==null){
            if(c.way.edge!=null){var e=Next(c.way.edge,Closest(c.at));if(e!=null)c.then=Streets.Turn(c.way.edge,e);}
            else c.then=c.way.to.lane;
        }
        if(c.then==null)limit=Min(limit,Sqrt(2*Brake*Max(0,left-.5f)));
        else if(c.way.edge!=null){
            float bend=Abs(c.then.bend),through=bend>30?c.then.bend>0?4.4f:5.6f:7.8f;
            limit=Min(limit,Sqrt(through*through+2*4.2f*Max(0,left)));
            bool red=left<30&&RedFor(c,left);
            if(red||left<18&&!Free(i)){
                float wait=Sqrt(2*Brake*Max(0,left-.6f));
                if(wait<limit){limit=wait;if(gapAhead>left){gapAhead=left;held=red;}}
            }
        }else{
            float bend=Abs(c.way.bend);limit=Min(limit,bend>30?c.way.bend>0?4.6f:5.9f:8.4f);
        }
        if(c.dazed>0){c.dazed-=dt;limit=0;if(c.dazed<=0&&FromPlayers(c.at)<60)Beep(i);}
        if(c.back>0){
            // Beep beep. Backing up to get a run at it.
            c.back-=dt;bool behind=false;
            for(int j=0;j<Cars;j++)if(j!=i&&motors[j].live){var to=motors[j].at-c.at;float f=Vector3.Dot(to,dir);if(f<0&&f>-c.half-motors[j].half-1.3f&&Abs(Vector3.Dot(to,right))<2)behind=true;}
            foreach(var b in crowd){var to=b.at-c.at;float f=Vector3.Dot(to,dir);if(f<0&&f>-c.half-1.6f&&Abs(Vector3.Dot(to,right))<1.6f)behind=true;}
            if(behind||c.s<1.5f||gapAhead>5.4f)c.back=0;
            limit=c.back>0?-1.7f:0;
        }
        // Real brakes: strong, not magic. Step out right in front of one and it will not make it.
        float old=pace[i];
        pace[i]=limit<old?MoveTowards(old,limit,(limit<=.1f&&old>4?10.5f:7.5f)*dt):MoveTowards(old,limit,(3.4f+c.mood)*dt);
        if(old>6.5f&&old-pace[i]>8.5f*dt&&Time.time>c.honkAt-1.6f&&what>=2&&FromPlayers(c.at)<55){c.honkAt=Time.time+2.4f;Share(new Packet{op="truck",text="skid",rot=i,point=c.at,angle=old});}
        c.s=Max(0,c.s+pace[i]*dt);
        c.why=what;c.room=gapAhead;c.held=held;c.waited=held&&Abs(pace[i])<.35f?c.waited+dt:0;
        // Patience runs out: horn, then around.
        if(Abs(pace[i])<.35f&&gapAhead<4&&c.dazed<=0)c.stuck=held?Min(c.stuck,.9f):c.stuck+dt;else if(pace[i]>1.5f)c.stuck=0;
        if(what>=2&&c.stuck>1.1f&&Time.time>c.honkAt&&FromPlayers(c.at)<70){c.honkAt=Time.time+2.2f+c.mood*2.6f+(c.stuck>9?2.5f:0);Beep(i);}
        bool room=c.way.edge!=null&&c.way.edge.width>=9.5f;
        if(c.sideGoal==0&&room&&what==2){
            float shift=squeeze>0&&squeeze<1.9f?squeeze:4.5f;
            if((squeeze>0&&squeeze<1.9f&&gapAhead<16||c.stuck>2.6f+c.mood*1.6f)&&left>gapAhead+13&&Oncoming(i,shift)){
                if(shift>2&&gapAhead<2.4f&&c.back<=0&&c.s>7&&c.stuck<7)c.back=4;
                else{c.sideGoal=-shift;c.passed=0;}
            }
        }
        // Nose to nose on the wrong side of the line. Somebody has to back out, and it is the one who does not belong there.
        if(c.side<-2&&c.stuck>5&&c.back<=0){c.back=5;c.stuck=2;}
        if(c.sideGoal!=0){
            c.passed+=Max(0,pace[i])*dt;
            // Back into the lane when nothing is beside or right ahead on the right.
            bool clear=c.passed>5;
            var home=c.at-right*c.side;
            bool In(Vector3 p,float r){var to=p-home;float f=Vector3.Dot(to,dir),l=Vector3.Dot(to,right);return f>-c.half-r-1.2f&&f<c.half+r+6.5f&&Abs(l)<c.wide+Min(r,1.5f)+.3f;}
            if(In(state.truck,2.45f))clear=false;
            foreach(var x in litter)if(In(x.at,x.r))clear=false;
            for(int j=0;j<Cars&&clear;j++)if(j!=i&&motors[j].live&&In(motors[j].at,motors[j].half))clear=false;
            if(clear||left<4||c.stuck>8)c.sideGoal=0;
        }
        c.side=MoveTowards(c.side,c.sideGoal,Abs(pace[i])*.78f*dt);
        // Shoved cars steer themselves back while they drive.
        float heal=Exp(-Max(0,pace[i])*dt*.3f);
        if(c.pushV==Vector3.zero){c.push*=heal;c.spin*=heal*heal;if(c.push.sqrMagnitude<.0004f)c.push=Vector3.zero;}
        if(c.s>=c.way.length&&c.then!=null){
            c.s-=c.way.length;c.way=c.then;c.then=null;c.inside=c.way.edge==null;
            // The lip of a crossing. Two tonnes notice it.
            c.hopV+=.22f+pace[i]*.035f;c.pitchV-=pace[i]*2.2f;c.rollV+=(c.mood-.5f)*pace[i]*5;
        }
        if(pace[i]>.6f||c.pushV.sqrMagnitude>2)RunOver(c.at,c.wantDir==Vector3.zero?dir:c.wantDir,c.half,c.wide,c.dir*pace[i]+c.pushV,i);
    }
    // May this car enter the crossing in front of it?
    bool Free(int i){
        var c=motors[i];
        if(c.stuck>9&&Time.time%3<.4f)return true;
        for(int j=0;j<Cars;j++){
            var o=motors[j];if(j==i||!o.live)continue;
            bool facesRed=o.held&&!o.inside;                    // stands at a red light, so it is nobody's rival
            if(o.inside&&o.way.node==c.then.node&&Streets.Cross(o.way,c.then))return false;
            // Someone is standing in the exit, or is about to.
            if(o.way==c.then.to.lane&&o.s<o.half+c.half*2+(pace[j]<1.2f?.6f:-1)&&pace[j]<2.6f)return false;
            if(o.inside&&o.way.to==c.then.to&&pace[j]<1.2f)return false;
            // Whoever has stood at the line the longest goes next, however busy the other street is.
            if(!facesRed&&o.then!=null&&!o.inside&&o.then.node==c.then.node&&o.stuck>4&&o.stuck>c.stuck+.5f&&o.dazed<=0&&o.way.length-o.s<2&&c.way.length-c.s>.4f+pace[i]*pace[i]/14&&Streets.Cross(o.then,c.then)&&Room(o,i))return false;
            // Two cars at the line: the closer one goes, ties go to the lower number.
            if(!facesRed&&o.then!=null&&o.way.edge!=null&&o.then.node==c.then.node&&o.dazed<=0&&o.stuck<5&&!RedFor(o,o.way.length-o.s)){
                float mine=c.way.length-c.s,theirs=o.way.length-o.s;
                if(theirs<14&&(theirs<mine-.3f||Abs(theirs-mine)<=.3f&&j<i)&&Streets.Cross(o.then,c.then))return false;
            }
        }
        return true;
    }
    // Is the street behind the crossing empty enough for this car.
    bool Room(Motor c,int but){
        for(int j=0;j<Cars;j++){var o=motors[j];if(o.live&&o!=c&&j!=but&&(o.way==c.then.to.lane&&o.s<o.half+c.half*2||o.inside&&o.way.to==c.then.to)&&pace[j]<1.2f)return false;}
        return true;
    }
    bool Oncoming(int i,float shift){
        var c=motors[i];var right=V(c.dir.z,0,-c.dir.x);var lane=c.at-right*shift;
        for(int j=0;j<Cars;j++){
            var o=motors[j];if(j==i||!o.live)continue;
            var to=o.at-lane;float f=Vector3.Dot(to,c.dir);
            if(f>-8&&f<34&&Abs(Vector3.Dot(to,right))<2.2f&&!(f>0&&o.dazed>0&&f<4))return false;
        }
        foreach(var b in crowd){var to=b.at-lane;float f=Vector3.Dot(to,c.dir);if(f>0&&f<13&&Abs(Vector3.Dot(to,right))<1.8f)return false;}
        return true;
    }
    void Beep(int i)=>Share(new Packet{op="truck",text="beep",rot=i,point=motors[i].at});

    // ---------- contact ----------
    // Anyone in front of or inside this box gets hit. Slow bodies only push people over their own feet.
    void RunOver(Vector3 at,Vector3 dir,float half,float wide,Vector3 velocity,int car){
        if(client)return;
        dir.y=0;dir.Normalize();var right=V(dir.z,0,-dir.x);
        float v=velocity.magnitude;if(v<.5f)return;
        var heading=velocity/v;
        close.Clear();
        if(car<0){
            foreach(var b in Bodies(at,5))if(!Seated(b.code))close.Add(b);
            if(!Seated(ownId)&&(pos-at).sqrMagnitude<30)close.Add((ownId,Me));
        }else foreach(var b in crowd)if((b.at-at).sqrMagnitude<30)close.Add(b);
        foreach(var b in close){
            var to=b.at-at;float f=Vector3.Dot(to,dir),l=Vector3.Dot(to,right);
            if(Abs(f)>half+.4f||Abs(l)>wide+.32f||to.y<-.8f||to.y>2.6f)continue;
            if(Vector3.Dot(to,heading)<-.4f)continue;             // already behind us
            Bump(b.code,b.at,velocity,(l>0?right:-right),car);
        }
    }
    readonly List<(int code,Vector3 at)> close=new();
    Vector3 Me=>selfDown&&self?self.Pelvis:pos+Vector3.up*1.05f;
    // One person meets one car. Velocity is the car's, aside points away from its middle line, car -1 is our truck.
    void Bump(int code,Vector3 at,Vector3 velocity,Vector3 aside,int car){
        if(client||bumped.TryGetValue(code,out float last)&&Time.time-last<(velocity.magnitude>2.6f?1.5f:.35f))return;
        bumped[code]=Time.time;
        float v=velocity.magnitude;
        if(v<2.6f){
            var r=Body(code);
            if(r&&!r.Down&&code!=ownId)r.Shove(velocity*.9f+aside*1.2f);
            else if(code==ownId)shove+=velocity*.9f+aside*1.4f;
            return;
        }
        var fly=Fling(velocity,aside);
        Strike(code,fly,Min(4.2f,1.5f+v*.14f),1);
        if(car<0&&code>=1000)Raise(8);
        Share(new Packet{op="truck",text="thud",point=at,angle=v,actor=velocity/v,rot=car,tool=code});
    }
    // Up and over, never out of town: a little faster than the car, 12 m/s along the road and 4 m/s up at most.
    static Vector3 Fling(Vector3 velocity,Vector3 aside){
        float v=velocity.magnitude;velocity.y=0;
        var flat=Vector3.ClampMagnitude(velocity*Mathf.Lerp(.72f,.9f,Clamp01(v/14))+aside*(.8f+v*.08f),Min(12,v+3));
        return flat+Vector3.up*Min(4,2+v*.2f);
    }
    // Whoever has just been hit passes through that car for a moment, on every machine, so the bodywork
    // cannot squeeze them out like a bar of soap. They touch again once they are clear of it.
    readonly List<(Resident who,int car,float until)> spared=new();
    Collider[] truckHulls;
    void Spare(int code,int car){
        var who=code==ownId?self:Body(code);
        if(!who||!who.Down||car>=Cars)return;
        Touch(who,car,false);spared.Add((who,car,Time.time+.6f));
    }
    void Touch(Resident who,int car,bool solid){
        if(car>=0){if(motors[car]!=null)who.PassThrough(motors[car].hull,!solid);return;}
        truckHulls??=city.pickup.GetComponentsInChildren<Collider>(true);
        foreach(var h in truckHulls)who.PassThrough(h,!solid);
    }
    void SpareTick(){
        for(int i=spared.Count-1;i>=0;i--){
            var (who,car,until)=spared[i];
            if(who&&who.Down){
                if(Time.time<until)continue;
                var t=car<0?city.pickup:motors[car].root;
                var q=t.InverseTransformPoint(who.Pelvis);
                float wide=car<0?1.2f:motors[car].wide,half=car<0?2.5f:motors[car].half;
                if(Abs(q.x)<wide+.55f&&Abs(q.z)<half+.55f&&q.y<2.6f&&Time.time<until+4)continue;
                Touch(who,car,true);
            }
            spared.RemoveAt(i);
        }
    }
    // The truck drives into a car. Both keep moving, heavier one keeps more. Returns the truck's loss, m/s.
    float Ram(int i,Vector3 point,Vector3 normal,float closing){
        var c=motors[i];
        float mine=1.35f+TruckLoad()*.5f,theirs=c.kind==CarMesh.Kind.Box?1.7f:c.kind==CarMesh.Kind.Van?1.1f:.8f;
        float rel=closing+Vector3.Dot(CarVelocity(i),normal);
        if(rel<=.05f)return 0;
        float j=1.25f*rel/(1/mine+1/theirs);
        c.pushV+=c.dir*pace[i]-normal*(j/theirs);pace[i]=0;
        var arm=point-c.at;arm.y=0;
        c.spinV=Clamp(c.spinV+Vector3.Cross(arm,-normal).y*j/theirs*26,-260,260);
        c.dazed=Max(c.dazed,Min(4.5f,1+rel*.24f));c.sideGoal=c.side;c.back=0;
        if(c.beacon!=null&&rel>1.8f&&Time.time>c.flash){Raise(22);Chirp(i);Announce("You hit a patrol car   /   They write that one down twice");}
        c.hopV+=Min(1.6f,rel*.13f);c.rollV+=Vector3.Dot(V(c.dir.z,0,-c.dir.x),-normal)*rel*15;
        return j/mine;
    }
    // A car that could not stop in time meets the truck.
    void HitTruck(int i,Vector3 dir){
        float v=pace[i]-Vector3.Dot(TruckVelocity,dir);
        if(v<1.2f)return;
        var c=motors[i];var kick=dir*(v*.42f);
        speed+=Vector3.Dot(kick,Heading*Vector3.back);slide+=Vector3.Dot(kick,Heading*Vector3.right);
        var arm=c.at+dir*c.half-state.truck;yawKick=Clamp(yawKick+Vector3.Cross(arm,dir).y*v*2.6f,-60,60);
        rideV+=Min(1.5f,v*.12f);quiet=0;
        c.pushV-=dir*v*.12f;pace[i]=0;c.dazed=2.2f;c.hopV+=v*.08f;
        Crash(v,0);Impact(v*.7f,dir);
    }
    // Free sliding with locked wheels. Buildings stop it, other cars join in.
    void Skid(int i,float dt){
        var c=motors[i];
        var step=c.pushV*dt;var q=Quaternion.LookRotation(c.dir);
        bool wall=false;
        int n=Physics.OverlapBoxNonAlloc(c.at+step+Vector3.up*1.15f,V(c.wide-.05f,.5f,c.half-.15f),nearTruck,q,Solid,QueryTriggerInteraction.Ignore);
        for(int k=0;k<n;k++)if(Fixed(nearTruck[k]))wall=true;
        if(wall){
            for(int k=0;k<n;k++){int still=city.ParkedOf(nearTruck[k]);if(still>=0)Nudge(still,c.pushV*.55f,c.at);}
            if(c.pushV.magnitude>3)Share(new Packet{op="truck",text="crash",angle=c.pushV.magnitude,point=c.at+Vector3.up*.7f,actor=-c.pushV.normalized});
            c.hopV+=c.pushV.magnitude*.07f;c.pushV*=-.22f;c.spinV*=.3f;
        }else c.push+=step;
        c.spin+=c.spinV*dt;
        for(int j=0;j<Cars;j++){
            var o=motors[j];if(j==i||!o.live)continue;
            var to=o.at-c.at;to.y=0;float d=to.magnitude;
            if(d>c.half+o.half||d<.1f)continue;
            bool touch=false;
            for(int a=-1;a<=1;a+=2)for(int b=-1;b<=1;b+=2)touch|=(c.at+c.dir*(a*(c.half-c.wide))-o.at-o.dir*(b*(o.half-o.wide))).sqrMagnitude<Pow(c.wide+o.wide,2);
            float into=Vector3.Dot(c.pushV-o.pushV,to/d);
            if(!touch||into<.8f)continue;
            o.pushV+=to/d*into*.62f;c.pushV-=to/d*into*.62f;pace[j]=0;o.dazed=Max(o.dazed,2);o.spinV+=Vector3.Cross(-to*.5f,to/d*into).y*9+into*(j%2==0?9:-9);o.hopV+=into*.08f;
            Share(new Packet{op="truck",text="crash",angle=into,point=(c.at+o.at)*.5f+Vector3.up*.7f,actor=-to/d});
        }
        c.pushV=Vector3.MoveTowards(c.pushV,Vector3.zero,8.4f*dt);c.spinV=MoveTowards(c.spinV,0,170*dt);
        if(c.pushV==Vector3.zero)c.spinV=0;
        c.spin=DeltaAngle(0,c.spin);
    }
}
