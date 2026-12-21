using UnityEngine;
using System.Linq;
using static Scenery;
using static TownState;
using static UnityEngine.Mathf;

public partial class Scenery {
    Material enamel;
    Transform[] tires;
    Transform brakes;
    // Octagonal cross sections keep the corners chamfered and the windshield raked.
    void PanelShell(Transform parent,string paint,float y,float top,float a,float b,float w,float a2,float b2,float w2,float bevel,bool openings=false){
        Vector3[] Ring(float lo,float hi,float h,float r){
            float d=bevel;
            return new[]{V(-r+d,h,lo),V(r-d,h,lo),V(r,h,lo+d),V(r,h,hi-d),V(r-d,h,hi),V(-r+d,h,hi),V(-r,h,hi-d),V(-r,h,lo+d)};
        }
        var lower=Ring(a,b,y,w);
        var upper=Ring(a2,b2,top,w2);
        var v=new System.Collections.Generic.List<Vector3>();
        for(int i=0;i<8;i++){
            int j=(i+1)%8;
            if(openings&&(i==2||i==6)){
                float start=i==2?CabFront:CabRear,end=i==2?CabRear:CabFront;
                var ls=V(lower[i].x,y,start);var us=V(upper[i].x,top,start);
                var le=V(lower[j].x,y,end);var ue=V(upper[j].x,top,end);
                v.AddRange(new[]{lower[i],upper[i],ls,ls,upper[i],us,le,ue,lower[j],lower[j],ue,upper[j]});
            }else v.AddRange(new[]{lower[i],upper[i],lower[j],lower[j],upper[i],upper[j]});
            if(i>0&&i<7){
                if(!openings)v.AddRange(new[]{upper[0],upper[j],upper[i]});
                if(!openings||y<.49f)v.AddRange(new[]{lower[0],lower[i],lower[j]});
            }
        }
        // Leave the cab hollow between the hood and the bed.
        if(openings&&top<1.23f){
            var cap=top<1.1f?
                new[]{V(-w2,top,CabRear),V(w2,top,CabRear),upper[3],upper[4],upper[5],upper[6]}:
                new[]{upper[0],upper[1],upper[2],V(w2,top,CabFront),V(-w2,top,CabFront),upper[7]};
            for(int j=2;j<cap.Length;j++)v.AddRange(new[]{cap[0],cap[j],cap[j-1]});
        }
        var mesh=new Mesh{name="Pressed panel"};
        mesh.vertices=v.ToArray();mesh.triangles=Enumerable.Range(0,v.Count).ToArray();mesh.RecalculateNormals();
        var t=Group("Panel",Vector3.zero,0,parent);
        t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
        t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=Paint(paint);
    }
    Transform PickupModel(Vector3 pos,float yaw,string color){
        const string chrome="b6bec2",rubber="1a1b27",seal="2c3849",cream="fff1c8";
        var t=Group("Breakwater pickup",pos,yaw);
        var hull=t.gameObject.AddComponent<BoxCollider>();hull.center=V(0,.84f,0);hull.size=V(2.26f,1.22f,4.76f);
        var cab=t.gameObject.AddComponent<BoxCollider>();cab.center=V(0,1.74f,-.41f);cab.size=V(1.95f,.68f,1.71f);
        Box(t,0,.45f,0,1.84f,.38f,4.34f,rubber);
        PanelShell(t,color,.48f,1.01f,-2.31f,2.29f,1.01f,-2.32f,2.29f,1.078f,.105f,true);
        PanelShell(t,color,1.01f,1.22f,-2.32f,.48f,1.078f,-2.26f,.48f,1.025f,.14f,true);
        PanelShell(t,"254058",1.219f,1.99f,-1.47f,.44f,1,-1.12f,.375f,.927f,.105f,true);
        PanelShell(t,cream,1.97f,2.095f,-1.2f,.456f,.992f,-1.16f,.405f,.93f,.12f);
        CabInterior(t,color);
        Box(t,0,1.211f,-1.82f,1.99f,.032f,.87f,color);
        Box(t,0,1.283f,.443f,1.92f,.12f,.082f,color);
        Box(t,0,1.184f,.45f,1.8f,.17f,.075f,color);
        Box(t,0,1.19f,2.207f,2,.61f,.16f,color);
        Box(t,0,1.508f,2.206f,2.01f,.042f,.17f,seal);
        Box(t,0,1.021f,1.32f,1.84f,.075f,1.67f,"53404a");
        for(int i=-5;i<=5;i++)Box(t,i*.156f,1.086f,1.32f,.14f,.056f,1.62f,i%2==0?"946247":"84543b");
        for(int s=-1;s<=1;s+=2){
            float x=1.084f*s;
            Box(t,0,.515f,2.31f*s,2.23f,.186f,.18f,chrome);
            Box(t,0,.466f,2.394f*s,2.07f,.061f,.037f,seal);
            CabDoor(t,color,s);
            Beam(t,V(.934f*s,1.208f,-1.419f),V(.873f*s,1.972f,-1.094f),.102f,color);
            Beam(t,V(.94f*s,1.208f,.39f),V(.879f*s,1.972f,.32f),.152f,color);
            Beam(t,V(1.058f*s,1.102f,-1.2f),V(1.181f*s,1.47f,-1.08f),.047f,chrome);
            Box(t,s*1.173f,1.447f,-1.06f,.204f,.236f,.109f,rubber);
            Box(t,s*1.173f,1.447f,-.998f,.166f,.189f,.02f,chrome);
            Box(t,s*1.14f,.407f,0,.179f,.073f,1.72f,seal);
            Box(t,s*.982f,1.24f,1.325f,.192f,.53f,1.794f,color);
            Box(t,s*.987f,1.51f,1.3f,.21f,.06f,1.878f,seal);
            Box(t,.92f*s,.998f,2.284f,.251f,.64f,.075f,rubber);
            Box(t,.92f*s,1.076f,2.328f,.18f,.388f,.025f,"d13e3c");
            Box(t,.92f*s,.791f,2.328f,.18f,.107f,.025f,ivory);
            Box(t,.796f*s,.894f,-2.313f,.372f,.32f,.066f,seal);
            Box(t,.796f*s,.923f,-2.351f,.31f,.189f,.031f,ivory);
            Box(t,.796f*s,.757f,-2.351f,.31f,.078f,.031f,gold);
            for(int j=-1;j<=1;j+=2){
                float z=j*1.461f;
                Box(t,x,.942f,z,.095f,.14f,.624f,color);
                for(int d=-1;d<=1;d+=2)
                    Beam(t,V(x,.94f,z+.26f*d),V(x,.64f,z+.51f*d),.127f,color);
                var wheel=Group("Axle",V(.997f*s,.45f,z),0,t);
                var spin=Group("Wheel",Vector3.zero,0,wheel);
                void Disc(float ext,float r,float width,string material){
                    Cone(spin,V(ext*s,0,0),r,width,material,16,1).localEulerAngles=V(0,0,-90*s);
                }
                Disc(-.185f,.452f,.31f,rubber);
                Disc(.124f,.406f,.039f,"2d2932");
                Disc(.162f,.318f,.014f,cream);
                Disc(.175f,.284f,.015f,seal);
                Disc(.188f,.22f,.021f,chrome);
                Disc(.207f,.109f,.03f,steel);
                for(int k=0;k<6;k++){
                    float a=PI*k/3;
                    Box(spin,.218f*s,.166f*Sin(a),.166f*Cos(a),.015f,.039f,.039f,seal);
                }
            }
        }
        Box(t,0,.857f,-2.316f,1.19f,.496f,.082f,rubber);
        for(int i=0;i<4;i++)Box(t,0,.68f+i*.108f,-2.36f,1.11f,.038f,.04f,chrome);
        Box(t,0,.863f,-2.39f,.21f,.138f,.043f,gold);
        Box(t,0,1.38f,2.317f,.394f,.083f,.076f,seal);
        Box(t,0,.595f,2.401f,.656f,.212f,.022f,cream);
        Sign(t,"PB   082",0,.598f,2.416f,.175f,navy,180);
        Sign(t,"B R E A K W A T E R",0,1.087f,2.294f,.16f,ivory,180);
        return t;
    }
    void Customize(){
        tires=pickup.Cast<Transform>().Where(q=>q.name=="Axle").ToArray();
        cabDoors=new[]{pickup.Find("Driver door"),pickup.Find("Passenger door")};
        enamel=new Material(Paint(aqua));
        foreach(var r in pickup.GetComponentsInChildren<MeshRenderer>())if(r.sharedMaterial==Paint(aqua))r.sharedMaterial=enamel;
        rack=Group("Cargo rails",Vector3.zero,0,pickup);
        brakes=Group("Brakes",Vector3.zero,0,pickup);
        for(int s=-1;s<=1;s+=2){
            for(int i=0;i<3;i++)Box(rack,s*.96f,1.73f,.57f+i*.81f,.08f,.62f,.08f,navy);
            Box(rack,s*.96f,2.01f,1.37f,.09f,.11f,1.79f,wood);
            Box(brakes,s*.92f,1.076f,2.35f,.174f,.373f,.025f,"ff944d");
        }
    }
    public void Bodywork(TownState s){
        enamel.SetColor("_BaseColor",C(new[]{aqua,"e45537","ffb13b","8668be","23629e"}[s.paint]));
        rack.gameObject.SetActive(s.rack);
    }
    // Wheel order is left-front, left-rear, right-front, right-rear.
    // The host and passenger both derive suspension travel from road geometry.
    readonly float[] contactY=new float[4];
    readonly RaycastHit[] roadHits=new RaycastHit[12];
    float RoadHeight(Vector3 point,out bool loose){
        int n=Physics.RaycastNonAlloc(point+Vector3.up*.63f,Vector3.down,roadHits,1.37f,~0,QueryTriggerInteraction.Ignore);
        float height=float.NegativeInfinity;
        loose=false;
        for(int i=0;i<n;i++){
            var hit=roadHits[i];
            if(hit.normal.y<.89f||hit.point.y<=height||hit.transform.IsChildOf(pickup)||hit.collider is CharacterController)continue;
            // A vertical step higher than the curb must remain an obstacle.
            if(hit.point.y-point.y>.18f&&hit.normal.y>.9999f)continue;
            height=hit.point.y;
            // Borough creates the raised grassy lots on 68 x 52 m slabs.
            loose=Land(hit.collider)&&!Region.RoadAt(point.x,point.z);
            if(hit.collider is BoxCollider slab&&Abs(slab.size.x-68)<.01f&&Abs(slab.size.z-52)<.01f){
                // Use the struck slab's local bounds. The outer 3 m in Oak
                // Heights are a paved sidewalk even on a grass lot.
                Vector3 local=slab.transform.InverseTransformPoint(hit.point)-slab.center;
                loose=hit.point.z< -192||hit.point.x>240&&Abs(local.x)<31&&Abs(local.z)<23;
            }
        }
        return float.IsNegativeInfinity(height)?point.y:height;
    }
    public Quaternion WheelPose(ref Vector3 at,Quaternion heading,out float loose){
        float lift=0;loose=0;
        for(int i=0;i<tires.Length;i++){
            var axle=tires[i].localPosition;axle.y=0;
            contactY[i]=RoadHeight(at+heading*axle,out bool soft);
            if(soft)loose+=.25f;
            lift+=contactY[i]*.25f;
        }
        at.y=lift;
        float side=(contactY[0]+contactY[1]-contactY[2]-contactY[3])/(4*.997f);
        float grade=(contactY[0]+contactY[2]-contactY[1]-contactY[3])/(4*1.461f);
        return heading*Quaternion.FromToRotation(Vector3.up,V(side,1,grade));
    }
    public float PlacePickup(Vector3 at,Quaternion rotation,float nose=0,float lean=0,float load=0){
        var heading=Quaternion.Euler(0,rotation.eulerAngles.y,0);
        var pose=WheelPose(ref at,heading,out _)*Quaternion.Euler(nose,0,lean);
        var center=at-Vector3.up*(load*.042f);
        pickup.SetPositionAndRotation(center,pose);
        for(int i=0;i<tires.Length;i++){
            var p=tires[i].localPosition;
            p.y=0;
            p.y=Clamp((.45f+contactY[i]-center.y-(pose*p).y)/(pose*Vector3.up).y,.27f,.66f);
            tires[i].localPosition=p;
        }
        return at.y;
    }
    public void Roll(float speed,bool brake,float angle=0){
        foreach(var wheel in tires){
            if(wheel.localPosition.z<0)wheel.localRotation=Quaternion.Euler(0,angle*14,0);
            wheel.GetChild(0).Rotate(-speed*Time.deltaTime*126,0,0);
        }
        brakes.gameObject.SetActive(brake);
    }
}
public partial class Harbor {
    int driver=-1,passenger=-1;
    float speed,steer,orbit,remoteAt;
    bool Riding=>passenger>=0&&passenger==ownId;
    bool Driving=>driver==ownId||Riding;
    Vector3 controls;
    Transform hands;
    int held=-1;
    AudioSource engine;
    void Engine(){
        engine=gameObject.AddComponent<AudioSource>();
        var wave=new float[22050];
        for(int i=0;i<wave.Length;i++){
            float a=2*PI*i/wave.Length;
            wave[i]=.33f*Sin(54*a)+.17f*Sin(108*a+Sin(27*a))+.16f*Sin(81*a)+.056f*Sin(219*a);
        }
        engine.clip=AudioClip.Create("V6",wave.Length,1,22050,false);engine.clip.SetData(wave,0);
        engine.loop=true;engine.volume=0;engine.Play();
        impact=gameObject.AddComponent<AudioSource>();
        var random=new System.Random(789);
        float[] hard=new float[13400],soft=new float[7110];
        float low=0;
        for(int i=0;i<hard.Length;i++){
            float t=i/22050f;
            float n=(float)random.NextDouble()*2-1;
            low=Lerp(low,n,.19f);
            float thud=Sin(341*t+3.1f*Sin(68*t))*Exp(-16*t);
            float metal=Sin(1704*t)+.59f*Sin(3810*t);
            float crunches=Exp(-30*Abs(t-.072f))+Exp(-42*Abs(t-.18f));
            hard[i]=.53f*thud+(.24f*metal+low)*Exp(-18*t)+n*(.27f*Exp(-23*t)+.13f*crunches);
            if(i<soft.Length)soft[i]=(.2f*n+.46f*low+.13f*metal)*Exp(-8*t)*(.7f+.27f*Cos(71*t));
        }
        crunch=AudioClip.Create("Fender crumple",hard.Length,1,22050,false);crunch.SetData(hard,0);
        scrub=AudioClip.Create("Scuffed paint",soft.Length,1,22050,false);scrub.SetData(soft,0);
    }
    Quaternion Heading=>Quaternion.Euler(0,state.heading,0);
    Vector3 ExitPoint(bool passengerSide=false){
        var rotation=Heading;
        float side=passengerSide?-1:1;
        bool Clear(Vector3 point){
            if(!Region.Inside(point)||Region.Void(point.x,point.z))return false;
            point=Region.OnLand(point);
            // The curb rises 11 cm, and Teleport adds a 12 cm spawn lift.
            return !Physics.CheckCapsule(point+Vector3.up*.52f,point+Vector3.up*1.62f,.34f,~0,QueryTriggerInteraction.Ignore);
        }
        foreach(float z in new[]{0f,-.79f,.79f,-1.58f,1.58f,-2.36f,2.36f}){
            var a=state.truck+rotation*V(1.89f*side,0,z);
            if(Clear(a))return Region.OnLand(a);
            var b=state.truck+rotation*V(-1.89f*side,0,z);
            if(Clear(b))return Region.OnLand(b);
        }
        foreach(float x in new[]{0f,-.79f,.79f,-1.58f,1.58f}){
            var a=state.truck+rotation*V(x,0,3.22f);
            if(Clear(a))return Region.OnLand(a);
            var b=state.truck+rotation*V(x,0,-3.22f);
            if(Clear(b))return Region.OnLand(b);
        }
        // A fully boxed-in truck can still have space a few feet away.
        for(int i=0;i<4;i++)for(int j=0;j<32;j++){
            float theta=2*PI*j/32;
            var p=state.truck+V(Cos(theta),0,Sin(theta))*(3.46f+.58f*i);
            if(Clear(p)&&!Physics.Linecast(state.truck+Vector3.up*2.35f,p+Vector3.up*1.67f,~0,QueryTriggerInteraction.Ignore))return Region.OnLand(p);
        }
        return Spawn;
    }
    void Driver(int id,int rider=-1){
        if(id==driver&&passenger==rider)return;
        var oldView=new UnityEngine.Pose(cam.transform.position,cam.transform.rotation);
        bool driverChanged=driver!=id,passengerChanged=passenger!=rider;
        bool before=Driving,wasPassenger=Riding;
        if(driver!=id){winding=-1;ResetRecovery();controls=Vector3.zero;slide=yawKick=recoil=steer=observedSpeed=bodyPitch=bodyLean=0;}
        driver=id;passenger=rider;orbit=0;
        if(Driving&&!before){
            walkVelocity=Vector3.zero;
            body.enabled=false;body.transform.position=state.truck;prompt=null;camYaw=state.heading;camBoom=8;shake=0;
            ScreenPage("");Chase();Sound(.63f);
        }else if(before&&!Driving){
            city.PlacePickup(state.truck,Heading,load:TruckLoad());
            Physics.SyncTransforms();
            cam.fieldOfView=fov;Teleport(ExitPoint(wasPassenger));pitch=13; yaw=Quaternion.LookRotation(state.truck-pos).eulerAngles.y;Look();Aim();
        }
        foreach(var p in peers)if(p.ready)p.model.gameObject.SetActive(p.id!=driver&&p.id!=passenger);
        foreach(var g in guests)g.Value.gameObject.SetActive(g.Key!=driver&&g.Key!=passenger);
        BeginCabMotion(driverChanged,passengerChanged,before!=Driving,oldView);
    }
    string Seat(int id,Vector3 player){
        if(driver==id){
            if(Abs(speed)+Abs(slide)>1)return "Brake before getting out";
            speed=0;Driver(-1);return "Parked";
        }
        if(Abs(speed)+Abs(slide)>1)return "Wait for the truck to stop";
        if(passenger==id){Driver(driver);return "Stepped out";}
        player.y=state.truck.y;
        if((player-state.truck).magnitude>3.95f)return "Get closer to the cab";
        if(driver!=-1){
            if(passenger!=-1)return "Both seats are taken";
            Driver(driver,id);return "Riding shotgun    /    F to exit when parked";
        }
        Driver(id);return "WASD   Drive     Space   Brake     F   Exit";
    }
    void ToggleSeat(){
        if(client)host.Send(new Packet{kind="seat"});
        else Toast(Seat(ownId,pos));
    }
    // Each substep checks angular clearance, sweeps translation, then carries
    // tangential momentum along the obstacle and resolves the inward impulse.
    readonly Collider[] nearTruck=new Collider[32];
    readonly RaycastHit[] sweepHits=new RaycastHit[32];
    static readonly Vector3 truckSize=V(1.34f,.98f,2.45f);
    static readonly Vector3 truckHeight=Vector3.up*1.18f;
    float slide,yawKick,recoil,camYaw,camBoom,shake,crashReady,observedSpeed;
    float bodyPitch,bodyLean;

    AudioClip crunch,scrub;
    AudioSource impact;
    bool Obstacle(Collider c)=>c!=body&&!city.Land(c)&&!c.transform.IsChildOf(city.pickup);
    bool ClearTruck(Vector3 at,Quaternion q){
        if(!Region.Inside(at,3)||Region.Void(at.x,at.z))return false;
        int n=Physics.OverlapBoxNonAlloc(at+q*truckHeight,truckSize,nearTruck,q,~0,QueryTriggerInteraction.Ignore);
        for(int i=0;i<n;i++)if(Obstacle(nearTruck[i]))return false;
        return n<nearTruck.Length;
    }
    void Crash(float force,float scrape){
        if(force<.8f&&scrape<3||Time.unscaledTime<crashReady)return;
        crashReady=Time.unscaledTime+.21f;
        float gain=Clamp01(force*.074f+scrape*.026f);
        shake=Max(shake,gain);
        impact.pitch=.93f+.13f*Sin(Time.time*11);
        float attenuation=Clamp01(1-Distance(state.truck)/32);
        impact.PlayOneShot(force>2?crunch:scrub,(.28f+.68f*gain)*attenuation);
    }
    // Estimated payload, in kg. A load of CRTs should drive differently from
    // a bed of phones even when both occupy the same number of slots.
    float TruckLoad(){
        float kg=0;
        foreach(var item in state.finds)if(item.cargo)kg+=Mass(item);
        return Clamp01(kg/265);
    }

    // Only needed if a new obstacle appears around a parked vehicle (e.g.
    // construction or old saves). Limit separation speed and keep checking
    // the contact rather than resetting to spawn on a regular impact.
    BoxCollider depenetrationBox;
    bool SeparateTruck(float dt,Quaternion pose){
        int n=Physics.OverlapBoxNonAlloc(state.truck+pose*truckHeight,truckSize,nearTruck,pose,~0,QueryTriggerInteraction.Ignore);
        float deepest=0;
        Vector3 direction=Vector3.zero;
        for(int i=0;i<n;i++){
            Collider c=nearTruck[i];
            if(!Obstacle(c))continue;
            if(!depenetrationBox){
                depenetrationBox=city.pickup.gameObject.AddComponent<BoxCollider>();
                depenetrationBox.isTrigger=true;
                depenetrationBox.center=truckHeight;
                depenetrationBox.size=truckSize*2;
            }
            // PhysX needs a live shape for ComputePenetration. Keep the
            // temporary trigger out of normal gameplay queries.
            depenetrationBox.enabled=true;
            bool penetrating=Physics.ComputePenetration(depenetrationBox,state.truck,pose,c,c.transform.position,c.transform.rotation,out var normal,out float depth);
            depenetrationBox.enabled=false;
            if(!penetrating){
                // Numerical contact or a missing PhysX separation vector.
                // The overlap query already established actual contact.
                var center=state.truck+pose*truckHeight;
                normal=(center-c.ClosestPoint(center)).normalized;
                depth=.012f;
            }
            normal.y=0;
            if(depth<=deepest||normal.sqrMagnitude<.3f)continue;
            deepest=depth;
            direction=normal.normalized;
        }
        if(deepest==0)return false;
        state.truck+=direction*Min(deepest+.017f,dt*1.6f);
        speed=slide=yawKick=recoil=0;
        return true;
    }

    void Simulate(float dt,Vector3 input){
        if(dt<=0)return;
        dt=Min(dt,.1f);
        float load=TruckLoad();
        float throttle=Clamp(input.z,-1,1);
        int steps=Max(1,CeilToInt(dt*120));
        float h=dt/steps;
        for(int i=0;i<steps;i++){
            var oldHeading=Heading;
            var road=city.WheelPose(ref state.truck,oldHeading,out float loose);
            if(i==0 && SeparateTruck(dt,road))break;
            float startSpeed=speed;
            recoil=Max(0,recoil-h);
            bool brakes=input.y>.1f||speed*throttle<-.12f&&recoil<=0;
            float target=brakes||recoil>0?0:throttle*(throttle<0?8:22-4*load-5*loose);
            float accel=brakes?16.8f-3.1f*load-4*loose:target==0?2.36f+1.4f*loose:7.6f-.17f*Abs(speed)-1.75f*load-1.6f*loose;
            if(!brakes&&Abs(speed)>.05f)speed-=9.81f*(road*Vector3.back).y*h;
            speed=MoveTowards(speed,target,h*accel);
            slide*=Exp(-h*(input.y>.1f?3.7f:7.6f)*(1-.48f*loose-.13f*load));
            yawKick*=Exp(-h*5.6f);
            steer=MoveTowards(steer,Clamp(input.x,-1,1),h*4);
            float turn=steer*speed*Min(12,(86-14*load-16*loose)/Max(1,Abs(speed)))+yawKick;
            float angle=Repeat(state.heading+turn*h,360);
            Quaternion q=Quaternion.Euler(0,angle,0);
            var pose=road*Quaternion.Inverse(oldHeading)*q;
            if(Abs(turn)>.001f&&!ClearTruck(state.truck,pose)){
                // Center rotation swings the trailing bumper into a wall,
                // even while steering away. Rotate around that bumper if clear.
                Vector3 pivot=Vector3.forward*(truckSize.z*Sign(speed));
                Vector3 shifted=state.truck+(oldHeading*pivot-q*pivot);
                if(Abs(speed)>.05f && Abs(steer)>.01f && ClearTruck(shifted,pose)){
                    state.truck=shifted;
                    state.heading=angle;
                }else{
                    q=oldHeading;pose=road;
                    yawKick=turn=0;
                    speed*=Exp(-h*.33f);
                    Crash(0,Abs(speed));
                }
            }else state.heading=angle;
            float lateral=turn*Deg2Rad*speed;
            slide+=lateral*h*InverseLerp(6,16,Abs(speed))*(.55f+loose*.33f+load*.1f);
            bodyLean=Lerp(bodyLean,Clamp(-lateral*.12f,-2.35f,2.35f),1-Exp(-h*7));
            bodyPitch=Lerp(bodyPitch,Clamp((speed-startSpeed)*.105f/h,-1.7f,1.3f),1-Exp(-h*9));
            Vector3 f=q*Vector3.back,r=q*Vector3.right;
            Vector3 velocity=speed*f+slide*r;
            float dist=velocity.magnitude*h;
            if(dist<.000001f)continue;
            Vector3 dir=Vector3.ProjectOnPlane(velocity,pose*Vector3.up).normalized;
            int n=Physics.BoxCastNonAlloc(state.truck+pose*truckHeight,truckSize,dir,sweepHits,pose,dist+.014f,~0,QueryTriggerInteraction.Ignore);
            float allowed=dist;
            Vector3 normal=Vector3.zero;
            for(int j=0;j<n;j++){
                var hit=sweepHits[j];
                if(!Obstacle(hit.collider)||hit.distance>=allowed+.014f)continue;
                // At a flush side contact PhysX may return a zero-distance
                // cast with -dir as its synthetic normal. That would turn
                // parallel travel into a head-on impact. Accept this short
                // substep only if both its midpoint and endpoint are clear.
                if(hit.distance<.002f&&ClearTruck(state.truck+dir*(dist*.5f),pose)
                    &&ClearTruck(state.truck+dir*dist,pose))continue;
                var nh=hit.normal;nh.y=0;nh.Normalize();
                if(Vector3.Dot(nh,dir)>=-.001f)continue;
                allowed=Max(0,hit.distance-.014f);normal=nh;
            }
            Vector3 next=state.truck+dir*allowed;
            if(ClearTruck(next,pose))state.truck=next;
            else normal=next.x<Region.West+3||next.x>Region.East-3?-Sign(next.x)*Vector3.right:next.z<Region.South+3||next.z>Region.North-3?-Sign(next.z)*Vector3.forward:-dir;
            if(normal==Vector3.zero)continue;
            float closing=Max(0,-Vector3.Dot(velocity,normal));
            var tangent=velocity+normal*closing;
            if(closing>1.3f){
                recoil=Min(.28f,.09f+closing*.014f);
                yawKick=Clamp(-Vector3.Dot(r,normal)*Sign(speed)*closing*4,-36,36);
                bodyPitch=Clamp(bodyPitch+Vector3.Dot(f,normal)*closing*.17f,-2.1f,2.1f);
                bodyLean=Clamp(bodyLean+Vector3.Dot(r,normal)*closing*.19f,-2.35f,2.35f);
            }
            CargoImpact(closing,normal);
            Crash(closing,tangent.magnitude);
            float bounciness=closing>1.3f?.22f-.06f*load:0;
            velocity=tangent*Clamp(1-.017f*closing,.69f,.992f)+normal*(closing*bounciness);
            speed=Vector3.Dot(velocity,f);
            slide=Vector3.Dot(velocity,r);
            // Recover distance along a wall instead of permanently losing throttle at the first contact.
            Vector3 glide=state.truck+velocity*(h*(1-allowed/dist));
            if(ClearTruck(glide,pose))state.truck=glide;
        }
        state.truck.y=city.PlacePickup(state.truck,Heading,bodyPitch,bodyLean,load);
    }
    void Chase(){
        body.transform.position=state.truck;
        camYaw=LerpAngle(camYaw,state.heading,1-Exp(-Time.deltaTime*9.5f));
        yaw=camYaw+180+orbit;
        var forward=Quaternion.Euler(0,yaw,0)*Vector3.forward;
        float fast=Clamp01(Abs(speed)*.05f);
        var focus=city.pickup.position+Vector3.up*1.71f;
        var arm=-forward*(6.55f+fast*.95f)+Vector3.up*2.88f;
        float radius=arm.magnitude;
        int count=Physics.SphereCastNonAlloc(focus,.235f,arm.normalized,sweepHits,radius,~0,QueryTriggerInteraction.Ignore);
        for(int i=0;i<count;i++)if(Obstacle(sweepHits[i].collider)||city.Land(sweepHits[i].collider))radius=Min(radius,Max(.5f,sweepHits[i].distance-.09f));
        camBoom=Min(radius,camBoom+Time.deltaTime*8);
        float kick=shake*shake*impactMotion;
        Vector3 jolt=V(Sin(Time.time*75),Cos(Time.time*56),Sin(Time.time*47))*.115f*kick;
        cam.transform.position=focus+arm.normalized*camBoom+jolt;
        cam.transform.LookAt(focus+forward*1.63f);
        cam.transform.Rotate(0,0,kick*2.3f*Sin(Time.time*42)-steer*fast*1.18f*sway);
        cam.fieldOfView=Lerp(cam.fieldOfView,fov-3+fast*6,1-Exp(-Time.deltaTime*4));
    }
    void Vehicle(){
        if(page==""&&Input.GetKeyDown(KeyCode.F)&&(Driving||Distance(state.truck)<3.95f)){ToggleSeat();return;}
        if(Driving){
            if(!Riding)controls=page==""?V(Input.GetAxisRaw("Horizontal"),Input.GetKey(KeyCode.Space)?1:0,Input.GetAxisRaw("Vertical")):Vector3.up;
            orbit=page==""&&Input.GetMouseButton(1)?orbit+Input.GetAxisRaw("Mouse X")*4*sensitivity:MoveTowardsAngle(orbit,page==""&&Input.GetKey(KeyCode.C)?180:0,Time.deltaTime*430);
        }
        RecoveryTick();
        if(driver>=0&&!client)Simulate(Time.deltaTime,driver!=0&&Time.time-remoteAt>.4f?Vector3.up:controls);
        if(client)city.PlacePickup(Vector3.Lerp(city.pickup.position,state.truck,Time.deltaTime*18),Quaternion.Slerp(city.pickup.rotation,Heading,Time.deltaTime*18),load:TruckLoad());
        if(client&&driver>=0&&Abs(observedSpeed)-Abs(speed)>3)Crash(Abs(observedSpeed-speed),0);
        observedSpeed=speed;
        if(Driving)Chase();
        shake=MoveTowards(shake,0,Time.deltaTime*2.35f);
        float rpm=Abs(speed);
        if(rpm>=15)rpm-=8;else if(rpm>=8)rpm-=4;
        engine.volume=driver<0?0:(.15f+.13f*Abs(controls.z))*Clamp01(1-Distance(state.truck)/25);
        engine.pitch=Lerp(engine.pitch,.72f+rpm*.095f+Abs(controls.z)*.18f,1-Exp(-Time.deltaTime*9));
        CargoSway(Time.deltaTime);
        city.Roll(speed,controls.y>.1f||controls.z*speed<-.5f,steer);
    }
    void Freight(){
        city.PlacePickup(state.truck,Heading,bodyPitch,bodyLean,TruckLoad());city.Bodywork(state);city.Straps(state);
        music.pitch=state.radioMode==1?.88f:state.radioMode==2?1.12f:1;
        HoldItem();
    }
    void LateUpdate(){
        if(!inGame){ResetCab();return;}
        if(!testing)StepCab(Time.deltaTime);
        city.Tide(Time.time);
        AnimateHold();
        for(int i=0;i<city.lids.Length;i++){
            var lid=city.lids[i];
            bool open=page=="search"&&selected==i||!state.finds.Exists(o=>o.source==i+1);
            lid.localRotation=Quaternion.RotateTowards(lid.localRotation,Quaternion.Euler(open?108:0,0,0),Time.deltaTime*340);
        }
    }
    System.Collections.IEnumerator Toss(Transform t,Vector3 destination,int slot){
        Vector3 start=city.pickup.InverseTransformPoint(pos+Vector3.up*1.36f);
        // Stagger a batch so the whole bag doesn't travel through one point.
        float delay=slot*.042f;
        t.localPosition=start;
        if(delay>0){
            t.gameObject.SetActive(false);
            yield return new WaitForSeconds(delay);
            if(!t)yield break;
            t.gameObject.SetActive(true);
        }
        for(float u=0;u<1&&driver<0&&state.loose;u+=Time.deltaTime*3.5f){
            if(!t||t.parent!=city.pickup)yield break;
            t.localPosition=Vector3.Lerp(start,destination,u)+Vector3.up*Sin(PI*u)*.94f;
            yield return null;
        }
        if(t&&t.parent==city.pickup)t.localPosition=destination;
    }
}
