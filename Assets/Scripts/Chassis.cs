using System.Collections.Generic;
using UnityEngine;
using static Scenery;
using static UnityEngine.Mathf;

// CARS owner. The body rides on four springs instead of being glued to the road: it squats, hops
// over curbs, floats off crests and comes down with a thump. Then everything that follows from that:
// slipping, falling out, spilled cargo, empty tanks, flat tires and friends pushing.
public partial class Scenery {
    public int flats;                               // punctured wheels, same order as tires
    public readonly float[] touch=new float[4];     // ground under each wheel, however far down it is
    const float Soft=.075f;                         // a flat wheel sits this much lower
    // Ground under the truck. The fit is what the static pose would be: height, then side and grade slope.
    public Vector3 Feel(Vector3 at,Quaternion heading,bool flying,out float loose){
        loose=0;float lift=0;
        Vector4 near=default;
        for(int i=0;i<4;i++){
            var axle=tires[i].localPosition;axle.y=0;
            float y=RoadHeight(at+heading*axle,out bool soft,4.6f);
            if((flats>>i&1)==1)y-=Soft;
            touch[i]=y;
            if(soft)loose+=.25f;
            // A wheel over a ledge hangs. It must not drag the hull down into the ledge.
            near[i]=flying||y>at.y-.74f?y:at.y;
            lift+=near[i]*.25f;
        }
        return V(Clamp((near[0]+near[1]-near[2]-near[3])/(4*.997f),-.5f,.5f),lift,Clamp((near[0]+near[2]-near[1]-near[3])/(4*1.461f),-.5f,.5f));
    }
    public static Quaternion Slope(Quaternion heading,float side,float grade)=>heading*Quaternion.FromToRotation(Vector3.up,V(side,1,grade));
    // Shows the body where the springs put it and lets each wheel reach for the ground below.
    public void SetChassis(Vector3 at,Quaternion heading,float side,float grade,float nose,float lean,float load){
        var pose=Slope(heading,side,grade)*Quaternion.Euler(nose,0,lean);
        var center=at-Vector3.up*(load*.042f);
        pickup.SetPositionAndRotation(center,pose);
        for(int i=0;i<4;i++){
            var p=tires[i].localPosition;p.y=0;
            p.y=Clamp((.45f+touch[i]-center.y-(pose*p).y)/(pose*Vector3.up).y,.25f,.7f);
            tires[i].localPosition=p;
            tires[i].localScale=(flats>>i&1)==1?V(1.08f,.86f,1.02f):Vector3.one;
        }
    }
}

public partial class Harbor {
    const float Spring=88,Damp=4.4f,Droop=9.81f/Spring;
    const float RollArm=.55f,PitchArm=1.9f;         // squared radii of gyration, metres
    float hullY,rideY,rideV,rideS,rideG,rollV,pitchV;     // height, side slope, grade slope and their rates
    readonly float[] lastTouch=new float[4];
    readonly bool[] onGround=new bool[4];
    float loft,airTurn,lastFall,clock,quiet;
    bool airborne,settled;
    Vector3 lastTruck=Vector3.one*9999;
    float lastHeading;
    int wheelsDown=4;
    float unrest;                                   // how close loose cargo is to leaving
    float push;                                     // crew members pushing, signed along the nose
    float engineCough;
    bool DeadEngine=>state.burned>=100;

    // Anything that moves the truck by hand (saves, tows, tests) puts it back on its wheels first.
    void SettleTruck(){
        city.flats=state.flat;
        var fit=city.Feel(state.truck,Heading,false,out _);
        state.truck.y=rideY=hullY=fit.y;rideS=fit.x;rideG=fit.z;
        rideV=rollV=pitchV=loft=quiet=noseV=leanV=0;airborne=false;wheelsDown=4;
        for(int i=0;i<4;i++){lastTouch[i]=city.touch[i];onGround[i]=true;}
        lastTruck=state.truck;lastHeading=state.heading;
    }
    bool Disturbed=>(state.truck-lastTruck).sqrMagnitude>1e-6f||Abs(DeltaAngle(state.heading,lastHeading))>.01f;
    void PoseTruck(){
        if(client){city.SetChassis(shownTruck,shownHeading,rideS,rideG,bodyPitch,bodyLean,TruckLoad());return;}
        if(Disturbed){
            city.flats=state.flat;
            city.PlacePickup(state.truck,Heading,bodyPitch,bodyLean,TruckLoad());
        }else city.SetChassis(state.truck,Heading,rideS,rideG,bodyPitch,bodyLean,TruckLoad());
    }
    // One 120 Hz step of the body on its springs. Returns the ground pose for steering and collisions.
    Quaternion Bounce(float h,Quaternion heading,float load,out float loose){
        var at=state.truck;at.y=airborne?rideY:Max(rideY,hullY);
        var fit=city.Feel(at,heading,airborne,out loose);
        float lift=-9.81f,roll=0,pitch=0,hit=0;
        int down=0;
        float quick=Abs(speed)+Abs(slide);
        for(int i=0;i<4;i++){
            var p=city.tires[i].localPosition;
            float body=rideY-rideS*p.x-rideG*p.z,rate=rideV-rollV*p.x-pitchV*p.z;
            float rise=city.touch[i]-lastTouch[i];
            lastTouch[i]=city.touch[i];
            // A sudden edge is a kick. A slope is only a slope.
            if(onGround[i]&&rise>.04f+quick*h*.2f&&rise<.3f){
                float kick=Min(.52f*rise*quick,1.05f);
                rideV+=kick;rollV-=kick*p.x/RollArm*.35f;pitchV-=kick*p.z/PitchArm;
                rate+=kick;rise=0;
            }
            float ground=Clamp(rise/h,-.4f-quick*.4f,.4f+quick*.4f);
            float squash=city.touch[i]-body,closing=ground-rate;
            if(squash<=-Droop){onGround[i]=false;continue;}
            if(!onGround[i])hit=Max(hit,closing);
            onGround[i]=true;down++;
            float force=Spring*(squash+Droop)+Damp*closing;
            // Bump stops: past the travel the axle meets the frame and returns some of it.
            if(squash>.15f)force+=760*(squash-.15f)+Max(0,closing)*9;
            force=Clamp(force,0,170)*.25f;
            lift+=force;roll-=force*p.x/RollArm;pitch-=force*p.z/PitchArm;
        }
        rideV+=lift*h;rideY+=rideV*h;
        rollV=(rollV+roll*h)*(down==0?1-h*.4f:1);pitchV=(pitchV+pitch*h)*(down==0?1-h*.4f:1);
        rideS+=rollV*h;rideG+=pitchV*h;
        if(Abs(rideS-fit.x)>.3f&&down>0||Abs(rideS)>.55f){rideS=Clamp(rideS,Max(-.55f,fit.x-.3f),Min(.55f,fit.x+.3f));rollV*=.5f;}
        if(Abs(rideG-fit.z)>.3f&&down>0||Abs(rideG)>.55f){rideG=Clamp(rideG,Max(-.55f,fit.z-.3f),Min(.55f,fit.z+.3f));pitchV*=.5f;}
        // The belly rests on whatever is under it. It never sinks through.
        if(down>0&&rideY<fit.y-.24f){rideY=fit.y-.24f;rideV=Max(0,rideV);}
        wheelsDown=down;
        if(down==0){loft+=h;airborne=loft>.03f;}
        else{
            if(loft>.1f&&hit>.9f)Thump(hit,loft);
            loft=0;airborne=false;
        }
        hullY=fit.y;state.truck.y=airborne?rideY:Max(rideY,fit.y);
        bool calm=Abs(rideV)<.012f&&Abs(rollV)<.02f&&Abs(pitchV)<.02f&&Abs(rideY-fit.y)<.004f&&down==4&&Abs(noseV)<.3f&&Abs(leanV)<.3f&&Abs(bodyPitch)<.08f&&Abs(bodyLean)<.08f;
        quiet=calm?quiet+h:0;
        return Slope(heading,fit.x,fit.z);
    }
    // Landing. Small ones rattle, big ones empty the bed.
    void Thump(float hit,float air){
        if(client)return;
        lastFall=hit;
        if(hit>1.1f)Share(new Packet{op="truck",text="land",angle=hit,point=state.truck});
        if(state.loose){
            unrest+=Max(0,hit-1.5f)*.3f*Loosely;
            if(hit>3)SpillHeavy(Min(12,hit*1.6f),Heading*Vector3.forward);
        }
        Rattle(Max(0,hit-1.2f)*.36f,V(Sin(clock*31)*1.6f,Clamp(hit*1.15f,2.6f,6),1.2f));
        if(hit>6.4f)for(int s=0;s<2;s++)ThrowOut(s,TruckVelocity*.8f+Vector3.up*4.4f+Heading*V(s==0?1.4f:-1.4f,0,0),2.8f);
        if(hit>4.4f&&Random.value<(hit-3.9f)*.3f)Puncture(Random.Range(0,4));
    }
    float Loosely=>Pow(.45f,Steadying);
    // Bed riders slip a little with every hit. Holding on halves it, a hand on the cargo costs grip.
    void Rattle(float amount,Vector3 away){
        if(client)return;
        for(int s=2;s<4;s++){
            if(aboard[s]<0)continue;
            int doing=Doing(aboard[s]);
            hang[s]+=amount*(doing==8?.5f:doing==7?1.35f:1);
            if(hang[s]>=1)ThrowOut(s,TruckVelocity*.8f+Heading*V(away.x+(s==2?.9f:-.9f),away.y,away.z),2.3f);
        }
    }
    void Impact(float closing,Vector3 normal){
        if(client||closing<2.5f)return;
        var before=TruckVelocity;
        Rattle((closing-2.5f)*.2f,Vector3.up*3.6f+Vector3.back*closing*.12f);
        if(state.loose){
            unrest+=Max(0,closing-4)*.05f*Loosely;
            if(closing>8)SpillHeavy(Min(12,closing*.6f),-normal);
        }
        if(closing>12.5f)for(int s=0;s<2;s++)ThrowOut(s,Vector3.ClampMagnitude(before,14)*.85f+Vector3.up*4.6f+Heading*V(s==0?.7f:-.7f,0,0),3);
        if(closing>4)Share(new Packet{op="truck",text="crash",angle=closing,point=state.truck-normal*1.6f+Vector3.up*.8f,actor=normal});
    }

    // Slow part of the ride, once per frame on the host.
    void Wear(float dt){
        clock+=dt;
        float turning=Abs(DeltaAngle(seatHeading,state.heading)/Max(dt,.001f)*Deg2Rad*speed);
        if(turning>11&&!airborne){
            Rattle((Min(turning,30)-11)*.036f*dt,V(Sign(DeltaAngle(seatHeading,state.heading))*2.6f,2.4f,0));
            if(state.loose)unrest+=(Min(turning,30)-11)*.024f*dt*Loosely;
        }
        for(int s=2;s<4;s++)hang[s]=Max(0,hang[s]-dt*(Doing(aboard[s])==8?.55f:.28f));
        if(unrest>=1){unrest=.4f;ShakeLoose();}
        unrest=Max(0,unrest-dt*.13f);
        if(state.CargoCount==0||!state.loose)unrest=0;
    }
    // The least heavy loose piece goes over the tail. The rest gets another chance.
    void ShakeLoose(){
        Find pick=null;
        foreach(var item in state.finds)if(item.cargo&&(pick==null||Mass(item)<Mass(pick)))pick=item;
        if(pick==null)return;
        float side=Sin(clock*17)>0?1:-1;
        var b=city.Silhouette(pick);
        var q=Quaternion.Euler(0,state.heading+180,0);
        var start=state.truck+Heading*V(.42f*side,state.rack?2.2f:1.75f,1.5f);
        if(!ClearItem(start+q*b.center,b,q))return;
        Launch(pick,start,state.heading+180,TruckVelocity*.55f+Heading*V(side*2.4f,3.2f,1.4f));
        Tell("Lost cargo   /   "+pick.Name+"   /   It is behind you");
        Changed();
    }
    void Tell(string text){
        Toast(text);
        foreach(var p in peers)if(p.ready)p.Send(new Packet{kind="note",text=text});
    }

    // ---------- fuel and tires ----------
    void Burn(float metres,bool power){
        if(client)return;
        float before=state.burned;
        state.burned=Min(100,before+metres*(power?.004f:.0012f));
        if(before<82&&state.burned>=82)Tell("Fuel is low   /   Find a gas station before it finds you");
        if(before<96&&state.burned>=96)Tell("The engine is running on fumes");
        if(before<100&&state.burned>=100){
            Share(new Packet{op="truck",text="dry",point=state.truck});
            Tell("Out of gas   /   Somebody steers, everybody else pushes");
            Changed();
        }
    }
    // Between 96 and 100 percent the engine drops out in longer and longer gaps.
    bool Coughing=>!DeadEngine&&state.burned>96&&Sin(clock*6.1f)+.7f*Sin(clock*14.3f)>1.45f-(state.burned-96)*.45f;
    void Puncture(int wheel){
        if(client||(state.flat>>wheel&1)==1)return;
        state.flat|=1<<wheel;city.flats=state.flat;
        Share(new Packet{op="truck",text="flat",rot=wheel,point=city.tires[wheel].position});
        Tell("Flat tire   /   It still drives. Badly");
        Changed();
    }
    int Flats=>(state.flat&1)+(state.flat>>1&1)+(state.flat>>2&1)+(state.flat>>3&1);
    // Wheels 0 and 1 are on -X, the right side when you look over the hood.
    float FlatPull=>((state.flat&1)*1.4f+(state.flat>>1&1)*.6f-(state.flat>>2&1)*1.4f-(state.flat>>3&1)*.6f)*4.2f;

    // ---------- pushing ----------
    // Distance to the truck's outline, and the way in, for someone standing next to it.
    float ToTruck(Vector3 p,out Vector3 inward){
        var local=Quaternion.Inverse(Heading)*(p-state.truck);
        var edge=V(Clamp(local.x,-1.13f,1.13f),0,Clamp(local.z,-2.38f,2.38f));
        var gap=edge-V(local.x,0,local.z);
        inward=Heading*gap.normalized;
        return Abs(local.y)>1.4f?99:gap.magnitude;
    }
    bool PushStance(){
        if(Driving||selfDown||page!=""||!Input.GetKey(KeyCode.LeftShift)||!Input.GetKey(KeyCode.W))return false;
        return ToTruck(pos,out var inward)<.75f&&Vector3.Dot(Quaternion.Euler(0,yaw,0)*Vector3.forward,inward)>.55f;
    }
    void PushTick(){
        if(!testing){if(PushStance())act=9;else if(act==9)act=0;}
        if(client)return;
        push=0;
        void Add(int id,Vector3 p,float face){
            if(Doing(id)!=9||Seated(id)||ToTruck(p,out _)>1.15f)return;
            float along=Vector3.Dot(Quaternion.Euler(0,face,0)*Vector3.forward,Heading*Vector3.back);
            if(Abs(along)>.45f)push+=along;
        }
        Add(ownId,pos,yaw);
        foreach(var p in peers)if(p.ready)Add(p.id,p.player,p.yaw);
    }
    // Both hands on the tailgate, feet behind.
    void PushPose(Resident r){
        var t=r.transform;
        var chest=t.position+t.forward*.72f+Vector3.up*1.12f;
        r.Hold(0,chest-t.right*.27f);r.Hold(1,chest+t.right*.27f);
        r.Lean(24);
    }

    // ---------- what everyone sees and hears ----------
    void TruckEvent(Packet e){
        float near=Clamp01(1-Distance(e.point)/34);
        switch(e.text){
            case "aboard":Bark(Owner,moans%2==0?"Don't. Say. Anything.":"I left a shoe back there.");PlayAt("thud",e.point,.7f);break;
            case "land":
                Jostle("land",e.angle,Vector3.up);
                PlayAt("bump",e.point,Clamp01(.25f+e.angle*.17f),Lerp(1.15f,.8f,e.angle/6));
                shake=Max(shake,Clamp01(e.angle*.12f)*near);
                if(e.angle>1.6f)foreach(var w in city.tires)
                    for(int i=0;i<3;i++)Fx.Dust(w.position+Vector3.down*.4f,(w.position-city.pickup.position).normalized*(2+e.angle),.5f+e.angle*.16f,!Region.RoadAt(w.position.x,w.position.z));
                if(e.angle>3.6f)Fx.Sparks(e.point+Vector3.up*.2f,Vector3.up,12);
                for(int s=0;s<4;s++)if(aboard[s]>=0)Avatar(aboard[s])?.Jolt(e.angle*.7f);
                break;
            case "crash":
                if((e.point-state.truck).sqrMagnitude<30)Jostle("crash",e.angle,e.actor);
                Fx.Sparks(e.point,e.actor+Vector3.up*.4f,Min(26,6+RoundToInt(e.angle)));
                for(int i=0;i<4;i++)Fx.Dust(e.point+Vector3.down*.5f,e.actor*2,.8f,false);
                for(int s=0;s<4;s++)if(aboard[s]>=0)Avatar(aboard[s])?.Nudge(-e.actor,Min(1.6f,e.angle*.14f));
                break;
            case "skid":PlayAt("screech",e.point,Clamp01(.3f+e.angle*.05f),1.05f+e.rot%5*.05f);break;
            case "cop":if(e.rot>=0&&e.rot<Cars&&motors[e.rot]!=null)motors[e.rot].flash=Time.time+9;PlayAt("siren_chirp",e.point,1);break;
            case "park":Parked(e.rot,e.point,e.angle);break;
            case "alarm":SetAlarm(e.rot);break;
            case "beep":PlayAt("horn",e.point,.8f,.82f+e.rot%7*.09f);break;
            case "thud":
                Spare(e.tool,e.rot);
                PlayAt("crash_soft",e.point,Clamp01(.35f+e.angle*.05f),1.2f);
                for(int i=0;i<4;i++)Fx.Dust(e.point+Random.insideUnitSphere*.4f,e.actor*3+Vector3.up,.7f,false);
                break;
            case "dry":
                for(int i=0;i<5;i++)Fx.Exhaust(city.pickup.TransformPoint(V(-.62f,.42f,2.35f)),Heading*Vector3.forward,1.6f);
                PlayAt("shotgun",e.point,.4f,.7f);break;
            case "flat":
                Fx.Sparks(e.point,Vector3.up,8);
                for(int i=0;i<5;i++)Fx.Dust(e.point,Random.insideUnitSphere*2,.7f,false);
                shake=Max(shake,.4f*near);break;
        }
    }
    float dustAt,sparkAt,fumeAt,rattleAt;
    void TruckFx(){
        float t=Time.time,v=Abs(speed)+Abs(slide);
        if(v>3&&!airborne&&t>dustAt){
            dustAt=t+.055f;
            var w=city.tires[Random.value<.5f?1:3];
            var foot=w.position+Vector3.down*.38f;
            bool dirt=!Region.RoadAt(foot.x,foot.z);
            if(dirt||Abs(slide)>2.4f)Fx.Dust(foot,Heading*Vector3.forward*Sign(speed)*v*.35f,dirt?.45f+v*.045f:.5f,dirt);
        }
        if(state.flat!=0&&v>4&&!airborne&&t>sparkAt){
            sparkAt=t+.07f;
            for(int i=0;i<4;i++)if((state.flat>>i&1)==1)Fx.Sparks(city.tires[i].position+Vector3.down*.4f,Heading*Vector3.forward*Sign(speed)+Vector3.up*.3f,3);
        }
        if(driver>=0&&!DeadEngine&&t>fumeAt){
            bool cough=Coughing;
            fumeAt=t+(cough?.05f:v<1?.22f:.12f);
            Fx.Exhaust(city.pickup.TransformPoint(V(-.62f,.42f,2.4f)),Heading*Vector3.forward,cough?1.8f:Abs(controls.z)*.5f);
            if(cough&&t>engineCough){engineCough=t+.9f;PlayAt("shotgun",city.pickup.position,.22f,.8f);city.pickup.position+=Vector3.up*.02f;}
        }
        // Loose cargo clatters before it goes.
        if(unrest>.3f&&v>2&&t>rattleAt){rattleAt=t+Lerp(.5f,.16f,unrest);PlayAt("bump",city.pickup.TransformPoint(V(0,1.3f,1.3f)),.12f+unrest*.25f,1.7f);}
    }

    // ---------- network ----------
    Vector3 shownTruck=Vector3.one*9999;
    Quaternion shownHeading=Quaternion.identity;
    readonly float[] rideIn=new float[4];
    static float R(float v)=>Mathf.Round(v*1000)*.001f;
    float[] RideOut()=>new[]{R(rideS),R(rideG),airborne?1:0,R(state.burned),state.flat,R(unrest),R(hang[2]),R(hang[3]),R(bodyPitch),R(bodyLean),steer,controls.z};
    void RideIn(Packet m){
        if(m.crew!=null&&m.crew.Length==4)Board(m.crew);else Driver(m.seat,m.rider);
        var r=m.mob;
        if(r==null||r.Length<12)return;
        rideIn[0]=r[0];rideIn[1]=r[1];airborne=r[2]>.5f;state.burned=r[3];state.flat=(int)r[4];
        unrest=r[5];hang[2]=r[6];hang[3]=r[7];rideIn[2]=r[8];rideIn[3]=r[9];
        if(driver!=ownId){steer=r[10];controls.z=r[11];}
    }
    void FollowTruck(float dt){
        float k=1-Exp(-dt*18);
        city.flats=state.flat;
        if((shownTruck-state.truck).sqrMagnitude>49){shownTruck=state.truck;shownHeading=Heading;k=1;}
        shownTruck=Vector3.Lerp(shownTruck,state.truck,k);shownHeading=Quaternion.Slerp(shownHeading,Heading,k);
        rideS=Lerp(rideS,rideIn[0],k);rideG=Lerp(rideG,rideIn[1],k);bodyPitch=Lerp(bodyPitch,rideIn[2],k);bodyLean=Lerp(bodyLean,rideIn[3],k);
        clock+=dt;
        city.Feel(shownTruck,shownHeading,true,out _);
        PoseTruck();
    }
}
