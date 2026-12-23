using System.Collections.Generic;
using UnityEngine;
using static Scenery;
using static UnityEngine.Mathf;

// CARS owner. Who sits where, how they look while doing it, and what each seat is good for.
public sealed partial class Resident {
    Vector3 gripL,gripR,shin;
    float holdL,holdR,goalL,goalR,stretch,pelvisUp=-1;
    // Hands on something: 0 left, 1 right. Weight 0 lets go.
    public void Hold(int side,Vector3 at,float weight=1){
        if(side==0){if(weight>0)gripL=at;goalL=weight;}else{if(weight>0)gripR=at;goalR=weight;}
    }
    // Floor seating: shins follow this direction instead of dropping through the boards.
    public void Legs(Vector3 along,float weight){shin=along;stretch=weight;}
    float stoop;
    public void Lean(float degrees){stoop=degrees;}
    public void LetGoAll(){goalL=goalR=stretch=0;}
    // Seated height from the pelvis to the top of the hair or hat.
    public float Tall{get{
        if(pelvisUp<0)pelvisUp=inverse[1].inverse.MultiplyPoint3x4(Vector3.zero).y;
        return (body.sharedMesh.bounds.max.y-pelvisUp)*transform.localScale.y;
    }}
    public void Jolt(float up){nodX.v+=up*95;nodZ.v+=up*34*(beat%2>1?1:-1);pitch.v+=up*40;armL.v-=up*70;armR.v-=up*70;}
    void Reach(int root,Vector3 at,float w,float outward){
        Vector3 a=rig[root].position,b=rig[root+1].position,c=rig[root+2].position;
        float la=Vector3.Distance(a,b),lb=Vector3.Distance(b,c);
        Vector3 to=at-a;
        float d=Clamp(to.magnitude,Abs(la-lb)+.02f,la+lb-.004f);
        to=to.normalized;
        var pole=Vector3.ProjectOnPlane(transform.right*outward-transform.up*.8f-transform.forward*.25f,to).normalized;
        float x=(la*la-lb*lb+d*d)/(2*d);
        var elbow=a+to*x+pole*Sqrt(Max(0,la*la-x*x));
        rig[root].rotation=Quaternion.Slerp(Quaternion.identity,Quaternion.FromToRotation(b-a,elbow-a),w)*rig[root].rotation;
        b=rig[root+1].position;c=rig[root+2].position;
        rig[root+1].rotation=Quaternion.Slerp(Quaternion.identity,Quaternion.FromToRotation(c-b,a+to*d-b),w)*rig[root+1].rotation;
    }
    void SeatLimbs(float dt){
        holdL=MoveTowards(holdL,goalL,dt*6);holdR=MoveTowards(holdR,goalR,dt*6);
        if(stoop!=0){Turn(1,transform.right,stoop*.5f);Turn(3,transform.right,stoop*.5f);Turn(6,transform.right,-stoop*.6f);}
        if(stretch>0)foreach(int leg in new[]{15,19}){
            var thigh=Vector3.Slerp(rig[leg+1].position-rig[leg].position,shin+transform.right*(leg==15?-.13f:.13f),stretch*.7f);
            rig[leg].rotation=Quaternion.FromToRotation(rig[leg+1].position-rig[leg].position,thigh)*rig[leg].rotation;
            var bone=rig[leg+2].position-rig[leg+1].position;
            rig[leg+1].rotation=Quaternion.Slerp(Quaternion.identity,Quaternion.FromToRotation(bone,shin+transform.right*(leg==15?-.1f:.1f)),stretch)*rig[leg+1].rotation;
        }
        if(holdL>.001f)Reach(8,gripL,holdL,-1);
        if(holdR>.001f)Reach(12,gripR,holdR,1);
    }
}

public partial class Scenery {
    // One seat pose for the game and for previews. Shove is what the ride does to loose bodies:
    // x sideways, y up out of the seat, z toward the tail, all in truck space and metres.
    // Perch puts bed riders up on the side rails, because the floor is full of cargo.
    public void Sit(Resident r,int slot,float turn,Vector3 shove,bool perch,int doing,float time){
        var truck=pickup;var q=truck.rotation;
        float side=slot%2==0?1:-1,wave=Sin(time*2.1f+slot*1.7f);
        if(slot<2){
            // Tall people hunch under the roof. Corners throw everybody against the door, heads may poke out then.
            float room=CabRoof-.05f-.72f,excess=Max(0,r.Tall-room);
            float lean=Clamp(5+excess*14+wave*1.6f-shove.x*side*60,-9,34);
            r.Lean(Clamp(5+excess*70,5,30));
            float drop=r.Tall*(1-Cos(lean*.8f*Deg2Rad))+excess*.45f;
            float y=Min(.86f,CabRoof-.05f-r.Tall+drop);
            var at=V((.56f+Min(.1f,excess*.3f))*side+shove.x*.5f,Max(.6f,y)+Min(shove.y,.08f),-.12f+shove.z*.4f);
            r.Legs(q*V(0,-.12f,-1),1);
            r.SitAt(truck.TransformPoint(at),q*Quaternion.Euler(0,180,0),lean*side);
            if(slot==0){
                var hub=truck.TransformPoint(V(.514f,1.23f,-.56f));var tilt=q*Quaternion.Euler(26,0,-turn*70);
                r.Hold(0,hub+tilt*V(.17f,.05f,.03f));r.Hold(1,hub+tilt*V(-.17f,.05f,.03f));
            }else{
                // One arm over the door, the other on the dash when it gets rough.
                r.Hold(1,truck.TransformPoint(V(-1.09f,1.17f+.02f*wave,-.42f)));
                r.Hold(0,truck.TransformPoint(V(-.36f,1.25f,-.72f)),shove.sqrMagnitude>.004f?1:0);
            }
            return;
        }
        int outer=side>0?1:0;
        if(perch){
            var spot=V(.90f*side+shove.x*.5f,1.62f+shove.y,1.02f+shove.z*.7f);
            r.Legs(q*V(-.35f*side,-1,.12f),1);
            r.SitAt(truck.TransformPoint(spot),q*Quaternion.Euler(0,-side*62,0),-shove.x*70+wave*4);
            r.Hold(outer,truck.TransformPoint(V(1.0f*side,1.56f,.68f)));
            r.Hold(1-outer,truck.TransformPoint(doing==7?V(.34f*side,1.5f,1.2f):V(.99f*side,1.57f,1.45f)),doing==7||doing==8?1:0);
        }else{
            var spot=V(.55f*side+shove.x*.6f,1.17f+shove.y,.74f+shove.z);
            r.Legs(q*V(.05f*side,-.1f,1),1);
            r.SitAt(truck.TransformPoint(spot),q*Quaternion.Euler(0,-side*9,0),-shove.x*60+wave*3);
            r.Hold(outer,truck.TransformPoint(V(.97f*side,1.56f,1.0f+shove.z)));
            r.Hold(1-outer,truck.TransformPoint(V(.2f*side,1.36f,1.22f)),doing==7||doing==8?1:0);
        }
    }
}

public partial class Harbor {
    // Slot 0 driver, 1 passenger, 2 and 3 on the bed. The host decides, everyone else copies.
    int[] aboard={-1,-1,-1,-1};
    int driver=>aboard[0];
    int passenger=>aboard[1];
    readonly float[] hang=new float[4];             // 0 comfortable, 1 airborne. Bed seats only.
    bool ejecting;
    Vector3 lurch,lurchV;
    float seatSpeed,seatHeading,floaty,bedPitch=16;
    int SlotOf(int id){
        if(id>=0)for(int i=0;i<4;i++)if(aboard[i]==id)return i;
        return -1;
    }
    bool Seated(int id)=>SlotOf(id)>=0;
    bool Riding=>SlotOf(ownId)>0;
    bool InBed=>SlotOf(ownId)>1;
    bool Driving=>SlotOf(ownId)>=0;
    void LeaveSeatFor(int id){
        int s=SlotOf(id);if(s<0)return;
        var a=(int[])aboard.Clone();a[s]=-1;Board(a);
    }
    void Driver(int id,int rider=-1){
        if(id<0&&rider<0){Board(new[]{-1,-1,-1,-1});return;}
        var a=new[]{id,rider,aboard[2],aboard[3]};
        for(int i=2;i<4;i++)if(a[i]==id||a[i]==rider)a[i]=-1;
        Board(a);
    }
    void Board(int[] next){
        if(next==null||next.Length!=4)return;
        // A stale car packet must not pull someone back into the seat they just fell out of.
        if(client&&selfDown)for(int i=0;i<4;i++)if(next[i]==ownId)next[i]=-1;
        bool same=true;
        for(int i=0;i<4;i++)same&=next[i]==aboard[i];
        if(same)return;
        var oldView=new UnityEngine.Pose(cam.transform.position,cam.transform.rotation);
        var old=aboard;
        bool before=Driving;int was=SlotOf(ownId);
        bool driverChanged=old[0]!=next[0],passengerChanged=old[1]!=next[1];
        if(driverChanged){winding=-1;ResetRecovery();controls=Vector3.zero;slide=yawKick=recoil=steer=observedSpeed=bodyPitch=bodyLean=0;}
        aboard=next;
        for(int i=0;i<4;i++){
            if(old[i]!=next[i])hang[i]=0;
            if(old[i]<0||old[i]==ownId||Seated(old[i]))continue;
            var r=Avatar(old[i]);if(r&&!r.Down){r.Stand();r.LetGoAll();}
        }
        if(was!=SlotOf(ownId))orbit=0;
        if(Driving&&!before){
            walkVelocity=Vector3.zero;act=0;
            body.enabled=false;body.transform.position=state.truck;prompt=null;camYaw=state.heading;camBoom=8;shake=0;
            yaw=state.heading+180;pitch=bedPitch;
            ScreenPage("");Chase();
        }else if(before&&!Driving){
            if(act>=7)act=0;
            PoseTruck();
            Physics.SyncTransforms();
            cam.fieldOfView=fov;
            if(self){self.Stand();self.LetGoAll();if(!third)self.gameObject.SetActive(false);}
            if(ejecting)Teleport(Launchpad(was));
            else{
                Teleport(ExitPoint(was==1,was>1));pitch=13;yaw=Quaternion.LookRotation(state.truck-pos).eulerAngles.y;Look();Aim();
            }
        }
        BeginCabMotion(driverChanged&&!ejecting,passengerChanged&&!ejecting,before!=Driving&&!ejecting,oldView);
    }
    // Where a flying person starts: over the hood, or standing on the bed.
    Vector3 Launchpad(int slot)=>city.pickup.TransformPoint(slot<2?V(slot==0?.5f:-.5f,1.42f,-1.7f):V(slot==2?.5f:-.5f,1.2f,1.05f));
    // Runs on every machine just before the body goes limp.
    void Unseat(int id){
        int s=SlotOf(id);if(s<0)return;
        var at=Launchpad(s);
        ejecting=true;LeaveSeatFor(id);ejecting=false;
        if(id==ownId)return;
        var r=Avatar(id);if(!r)return;
        r.transform.SetPositionAndRotation(at,Quaternion.Euler(0,state.heading+(s<2?180:0),0));
    }
    // Only the host throws people. Topple tells the others.
    void ThrowOut(int slot,Vector3 velocity,float seconds){
        int id=aboard[slot];
        if(id<0||client)return;
        hang[slot]=0;
        Topple(id,velocity,seconds);
        if(SlotOf(id)>=0)LeaveSeatFor(id);
    }
    // Which seat F gives you from here.
    int SeatNear(Vector3 player,out string no){
        float moving=Abs(speed)+Abs(slide);
        no="Wait for the truck to slow down";
        if(moving>4.5f)return -1;
        var tail=state.Tail;player.y=tail.y=state.truck.y;
        no="Get closer to the pickup";
        if((player-state.truck).magnitude>3.95f)return -1;
        // The first one in drives, whichever side they come from. After that the tailgate means the bed.
        bool atTail=(player-tail).magnitude<2.3f,empty=driver<0&&passenger<0&&aboard[2]<0&&aboard[3]<0;
        int cab=moving>1?-1:driver<0?0:passenger<0?1:-1,bed=aboard[2]<0?2:aboard[3]<0?3:-1;
        no="No room left. Four is the legal limit, and a generous one";
        return cab>=0&&(!atTail||empty||bed<0)?cab:bed;
    }
    string SeatOffer(){
        int s=SeatNear(pos,out _);
        return s<0?null:s==0?"Drive pickup":s==1?"Ride shotgun":"Climb on the bed";
    }
    string Seat(int id,Vector3 player,bool wheel=false){
        int s=SlotOf(id);
        float moving=Abs(speed)+Abs(slide);
        if(s==0){
            if(moving>1)return "Brake before getting out";
            speed=0;LeaveSeatFor(id);return "Parked";
        }
        if(s>0){
            // An empty driver's seat is up for grabs, even at speed.
            if(wheel){
                if(driver>=0)return "Somebody is already driving";
                var a=(int[])aboard.Clone();a[s]=-1;a[0]=id;Board(a);return "You have the wheel";
            }
            if(moving<=2.2f){LeaveSeatFor(id);return s==1?"Stepped out":"Hopped down";}
            float side=s%2==0?1:-1;
            ThrowOut(s,TruckVelocity*.85f+Heading*V(side*2.6f,2.4f,0),1.7f);
            return "Bailed out at "+RoundToInt(moving*2.237f)+" mph";
        }
        int seat=SeatNear(player,out string no);
        if(seat<0)return no;
        var next=(int[])aboard.Clone();next[seat]=id;Board(next);
        return seat==0?"WASD   Drive     Space   Brake     F   Exit":
            seat==1?"Riding shotgun    /    F to exit when parked":
            "On the bed    /    LMB steady the load    /    Space hold on tight";
    }
    void ToggleSeat(bool wheel=false){
        if(client)host.Send(new Packet{kind="seat",op=wheel?"wheel":null});
        else Toast(Seat(ownId,pos,wheel));
    }
    Vector3 TruckVelocity=>Heading*V(slide,0,-speed)+Vector3.up*rideV;
    // What a crew member is doing with their hands: 9 pushing, 7 steadying cargo, 8 holding on.
    int Doing(int id)=>id==ownId?act:client?(guestActs.TryGetValue(id,out int a)?a:0):peers.Find(p=>p.ready&&p.id==id)?.act??0;
    readonly Dictionary<int,int> guestActs=new();
    int Steadying{get{int n=0;for(int s=2;s<4;s++)if(aboard[s]>=0&&Doing(aboard[s])==7)n++;return n;}}
    // Passengers look around with the mouse and always have something to hold.
    void RiderInput(){
        if(InBed){
            yaw+=Input.GetAxisRaw("Mouse X")*2.15f*sensitivity;
            pitch=Clamp(pitch-Input.GetAxisRaw("Mouse Y")*2.15f*sensitivity*(invertY?-1:1),-25,65);
            act=Input.GetKey(KeyCode.Space)?8:Input.GetMouseButton(0)&&state.BedUse>0?7:act>=7?0:act;
        }
        if(driver<0&&Input.GetKeyDown(KeyCode.W))ToggleSeat(true);
    }
    // The view turns with the truck, so a corner does not leave a bed rider staring at a hedge.
    void BedView(){
        yaw+=DeltaAngle(camYaw,state.heading);camYaw=state.heading;
        float kick=shake*shake*impactMotion;
        Orbit(city.pickup.TransformPoint(V(0,2.5f,.7f)),4.3f,Time.deltaTime);
        cam.transform.position+=V(Sin(Time.time*75),Cos(Time.time*56),Sin(Time.time*47))*.1f*kick;
        cam.fieldOfView=Lerp(cam.fieldOfView,fov+Clamp01(Abs(speed)*.05f)*5,1-Exp(-Time.deltaTime*4));
    }
    // Loose bodies lag behind the truck. Each machine works this out from the motion it can see.
    void RideFeel(float dt){
        if(dt<=0)return;
        dt=Min(dt,.05f);
        float along=Clamp((speed-seatSpeed)/dt,-30,30),turn=DeltaAngle(seatHeading,state.heading)/dt*Deg2Rad;
        seatSpeed=speed;seatHeading=state.heading;
        // The hood points down -Z, so speeding up pushes people toward the tail.
        var goal=V(Clamp(-turn*speed*.007f,-.13f,.13f),0,Clamp(along*.008f,-.14f,.12f));
        lurchV+=((goal-lurch)*70-lurchV*7)*dt;lurch+=lurchV*dt;
        floaty=airborne?Min(.24f,floaty+dt*1.1f):Max(0,floaty-dt*2.6f);
    }
    void SeatCrew(float dt){
        RideFeel(dt);
        bool perch=state.BedUse>0;
        float rough=Clamp01(Abs(speed)*.05f)*.012f;
        for(int s=0;s<4;s++){
            int id=aboard[s];
            if(id<0||id==ownId&&selfDown)continue;
            var r=Avatar(id);
            if(!r||r.Down)continue;
            if(!r.gameObject.activeSelf)r.gameObject.SetActive(true);
            r.remoteUntil=0;
            float t=Time.time+s*.37f,slip=s>1?hang[s]:0;
            var feel=lurch*(s>1?1.5f:1)+Vector3.up*(floaty*(s>1?1:.3f)+rough*Abs(Sin(t*13)))
                +V(Sin(t*9)*.05f,0,.16f)*slip;
            city.Sit(r,s,steer,feel,perch,Doing(id),t);
            ShowTool(r,0);
        }
    }
}
