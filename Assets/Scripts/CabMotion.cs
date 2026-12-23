using System.Collections;
using UnityEngine;
using static Scenery;
using static UnityEngine.Mathf;

// The hinges are part of the display model. The swept chassis and control
// authority stay identical for the host, passenger and observers.
public partial class Scenery {
    const float CabFront=-.874f,CabRear=.205f,CabRoof=2.21f;
    public Transform[] cabDoors {get;private set;}

    void CabInterior(Transform t,string color){
        const string vinyl="283746",canvas="bf7552",shade="854c3b",inset="17232d";
        Box(t,0,.607f,-.36f,2.01f,.127f,1.66f,vinyl);
        Box(t,0,.914f,.305f,1.95f,.61f,.189f,vinyl);
        Box(t,0,1.02f,-1.126f,1.95f,.39f,.50f,vinyl);
        Box(t,0,1.167f,-.854f,1.91f,.115f,.16f,inset);
        Box(t,0,1.168f,-.766f,.284f,.095f,.022f,"8aa1ab");
        Box(t,0,.74f,-.302f,.22f,.19f,.81f,inset);
        for(int s=-1;s<=1;s+=2){
            float x=.516f*s;
            Box(t,1.014f*s,.551f,-.329f,.116f,.156f,1.14f,color);
            // Low seats and no headrests: shoulders sit at the sill, so the whole face fills the window.
            Box(t,x,.70f,-.16f,.661f,.11f,.62f,canvas);
            Box(t,x,1.0f,.16f,.654f,.62f,.13f,shade).localEulerAngles=V(8,0,0);
            Box(t,x,1.01f,.10f,.494f,.5f,.06f,canvas).localEulerAngles=V(8,0,0);
            Box(t,x,1.166f,-.766f,.32f,.068f,.022f,"576776");
            Box(t,x*.32f,.85f,-.16f,.043f,.058f,.082f,"ce5039");
        }
        // Steering column, faceted wheel, hub and two spokes.
        var wheel=Group("Steering wheel",V(.514f,1.23f,-.56f),0,t);
        wheel.localEulerAngles=V(26,0,0);
        Beam(wheel,Vector3.zero,V(0,0,-.377f),.055f,vinyl);
        wheel=Group("Rim",Vector3.zero,0,wheel);
        Beam(wheel,V(-.179f,0,0),V(.179f,0,0),.033f,vinyl);
        Box(wheel,0,0,0,.121f,.083f,.054f,inset);
        for(int j=0;j<12;j++){
            float a=j*PI/6,b=(j+1)*PI/6;
            Beam(wheel,V(Cos(a),Sin(a),0)*.179f,V(Cos(b),Sin(b),0)*.179f,.031f,inset);
        }
    }

    void CabDoor(Transform t,string color,int s){
        const string rubber="1a1b27",seal="2c3849",cream="fff1c8",alloy="b6bec2";
        float length=CabRear-CabFront,mid=length*.5f;
        var door=Group(s==1?"Driver door":"Passenger door",V(s*1.03f,0,CabFront),0,t);
        // Keep the side stripes continuous only when the door is shut.
        foreach(float z in new[]{(-2.215f+CabFront)*.5f,(2.195f+CabRear)*.5f}){
            float span=z<0?CabFront+2.215f:2.195f-CabRear;
            Box(t,s*1.084f,.808f,z,.021f,.112f,span,cream);
            Box(t,s*1.084f,.708f,z,.02f,.04f,span,gold);
        }
        Box(door,0,.908f,mid,.092f,.623f,length-.012f,color);
        Box(door,.055f*s,.808f,mid,.02f,.112f,length-.015f,cream);
        Box(door,.055f*s,.708f,mid,.02f,.04f,length-.015f,gold);
        Box(door,.047f*s,1.164f,mid,.032f,.037f,length-.015f,alloy);
        Box(door,.057f*s,1.093f,length-.194f,.04f,.082f,.251f,seal);
        Box(door,.081f*s,1.101f,length-.194f,.047f,.043f,.189f,alloy);
        var glass=Group("Window frame",V(-.031f*s,1.199f,0),0,door);
        glass.localEulerAngles=V(0,0,5.4f*s);
        // Rolled all the way down, with a sliver of glass left in the slot.
        Box(glass,0,.028f,mid,.069f,.049f,length-.019f,rubber);
        Box(glass,0,.062f,mid,.014f,.03f,length-.09f,"a9cdd2");
        Box(glass,0,CabRoof-1.21f,mid,.05f,.036f,length-.021f,seal);
        foreach(float z in new[]{.024f,length-.024f})
            Box(glass,0,(CabRoof-1.21f)*.5f,z,.05f,CabRoof-1.22f,.04f,seal);
        Box(door,-.059f*s,.901f,mid,.057f,.54f,length-.075f,seal);
        Box(door,-.094f*s,1.003f,mid,.123f,.077f,.557f,"bf7552");
        Box(door,-.094f*s,1.127f,.27f,.048f,.047f,.144f,alloy);
        Box(door,-.097f*s,.768f,mid,.072f,.156f,.782f,rubber);
    }
}

public partial class Harbor {
    const float CabDuration=.68f;
    readonly float[] doorClock={1f,1f};
    readonly Collider[] cabOverlaps=new Collider[20];
    UnityEngine.Pose cabOrigin;
    Vector3 lastCabEye;
    float cabClock=1;
    bool cabBusy;

    void BeginCabMotion(bool driverChanged,bool passengerChanged,bool localChange,UnityEngine.Pose origin){
        if(driverChanged)doorClock[0]=0;
        if(passengerChanged)doorClock[1]=0;
        cabBusy=true;
        if(!localChange)return;
        cabClock=sway>0?0:1;
        cabOrigin=origin;
        lastCabEye=origin.position;
    }

    void ResetCab(){
        if(!cabBusy)return;
        cabBusy=false;
        doorClock[0]=doorClock[1]=cabClock=1;
        if(city?.cabDoors!=null)foreach(var door in city.cabDoors)
            if(door)door.localRotation=Quaternion.identity;
    }

    // Sample a swept door volume from its hinge. Adjacent tests overlap even
    // at the far edge. A wall, lamp post or an exiting player limits the arc.
    float SafeCabAngle(int i,float desired){
        float sign=i==0?1:-1;
        var hinge=city.cabDoors[i];
        var truck=city.pickup;
        float reached=0;
        while(reached<desired){
            float next=Min(desired,reached+6);
            var orient=truck.rotation*Quaternion.Euler(0,sign*next,0);
            var center=hinge.position+orient*V(-.034f*sign,1.29f,.54f);
            int n=Physics.OverlapBoxNonAlloc(center,V(.198f,.733f,.562f),cabOverlaps,orient,Solid,QueryTriggerInteraction.Ignore);
            if(n>=cabOverlaps.Length)break;
            for(int j=0;j<n;j++)
                if(!cabOverlaps[j].transform.IsChildOf(truck))return reached;
            reached=next;
        }
        return reached;
    }

    void StepCab(float dt){
        if(!cabBusy)return;
        for(int i=0;i<2;i++){
            if(doorClock[i]>=1)continue;
            float u=doorClock[i]=Clamp01(doorClock[i]+dt/CabDuration);
            float open=SmoothStep(0,1,u/.34f)*SmoothStep(1,0,(u-.48f)/.52f);
            float angle=SafeCabAngle(i,63*open*Clamp01(1-Abs(speed)/3.1f));
            city.cabDoors[i].localRotation=Quaternion.Euler(0,i==0?angle:-angle,0);
        }
        if(cabClock<1){
            cabClock=page==""&&sway>0?Clamp01(cabClock+dt/CabDuration):1;
            if(cabClock<1)BlendCabView(SmoothStep(0,1,cabClock));
        }
        if(cabClock>=1&&doorClock[0]>=1&&doorClock[1]>=1)ResetCab();
    }

    // Blend only the view in LateUpdate. Driving, exit clearance, player
    // position and replication never wait for the cosmetic transition.
    void BlendCabView(float t){
        var target=cam.transform;
        var truck=city.pickup;
        var foot=truck.InverseTransformPoint(Driving?cabOrigin.position:target.position);
        float weight=Sin(PI*t);
        Vector3 p=Vector3.Lerp(cabOrigin.position,target.position,t);
        // Arc around the side where the player stood. Lift above the hood
        // when starting in front. Keep the rear approach almost straight.
        float side=Abs(foot.x)<.24f?(Riding?-1:1):Sign(foot.x);
        float lateral=foot.z>2.42f?.5f:foot.z< -1.6f?2.36f:1.75f;
        p+=weight*(truck.right*(side*lateral)+Vector3.up*(foot.z< -1.6f?1.19f:.36f));
        Vector3 step=p-lastCabEye;
        float len=step.magnitude;
        // An obstructed orbit is abandoned for the regular clearance-tested
        // chase or foot view instead of passing through a wall.
        if(len>.0001f){
            int count=Physics.SphereCastNonAlloc(lastCabEye,.125f,step/len,sweepHits,len,Solid,QueryTriggerInteraction.Ignore);
            for(int j=0;j<count;j++)if(sweepHits[j].collider!=body){
                cabClock=1;return;
            }
        }
        var look=Quaternion.Slerp(cabOrigin.rotation,target.rotation,t);
        var focus=truck.TransformPoint(V(side*.54f,1.18f,-.21f))-p;
        if(focus.sqrMagnitude>.04f)
            look=Quaternion.Slerp(look,Quaternion.LookRotation(focus),weight*.94f);
        target.SetPositionAndRotation(p,look);
        lastCabEye=p;
    }

    IEnumerator CabChecks(){
        var saved=(pos,yaw,pitch,sway,camYaw,camBoom,orbit,shake,cam.fieldOfView);
        void Stand(int side){
            Teleport(state.truck+Heading*V(side*2.62f,0,.81f));
            Look();cam.transform.LookAt(city.pickup.TransformPoint(V(0,1.14f,-.25f)));
            prompt=aimLabel=null;notice="";
        }
        void Advance(int frames){
            for(int i=0;i<frames;i++){
                if(Driving)Chase();else Look();
                StepCab(1f/60);
            }
        }
        float Angle(int i)=>Quaternion.Angle(Quaternion.identity,city.cabDoors[i].localRotation);
        sway=.68f;
        Stand(1);
        Vector3 eye=cam.transform.position;
        Driver(ownId);
        Vector3 follow=cam.transform.position;
        Advance(16);
        Must(Driving&&!body.enabled&&Angle(0)>58&&Angle(1)<.01f,"cab / driver hinge opens independently");
        Must(cabClock>0&&cabClock<1&&(cam.transform.position-eye).magnitude>.4f&&
            (cam.transform.position-follow).magnitude>.4f,"cab / intermediate approach camera");
        yield return Shot("cab-driver");
        Driver(ownId);Advance(30);
        Must(!cabBusy&&Angle(0)<.01f&&Vector3.Distance(follow,cam.transform.position)<.03f,
            "cab / repeat seat snapshot does not replay animation");
        Driver(-1);Advance(16);
        Must(!Driving&&body.enabled&&Angle(0)>0&&cabClock<1,"cab / driver exits while camera blends");
        Advance(30);
        Must(!cabBusy&&Angle(0)<.01f&&Vector3.Distance(cam.transform.position,pos+Vector3.up*1.59f)<.035f,
            "cab / driver returns to first person");
        Stand(-1);
        Driver(7);Advance(46);
        Driver(7,ownId);Advance(16);
        Must(Riding&&Angle(1)>58&&Angle(0)<.01f,"cab / passenger has a separate door");
        yield return Shot("cab-passenger");
        Advance(30);Driver(7);Advance(46);
        Must(!Riding&&driver==7&&body.enabled&&Angle(1)<.01f,"cab / passenger exit keeps the driver");
        Driver(-1);Advance(46);
        Stand(1);sway=0;
        var wall=new GameObject("Cab swing test").AddComponent<BoxCollider>();
        wall.transform.SetPositionAndRotation(city.pickup.TransformPoint(V(1.48f,1.15f,-.41f)),city.pickup.rotation);
        wall.size=V(.10f,2.3f,2.4f);
        Physics.SyncTransforms();
        Driver(ownId);Advance(16);
        Must(Angle(0)<=12.1f&&Driving,"cab / narrow clearance limits door arc");
        Must(cabClock==1&&Vector3.Distance(cam.transform.position,follow)<.03f,"cab / no camera arc at zero head bob");
        wall.enabled=false;Destroy(wall.gameObject);
        Advance(30);Driver(-1);Advance(46);
        Teleport(saved.pos-Vector3.up*.12f);
        yaw=saved.yaw;pitch=saved.pitch;sway=saved.sway;
        camYaw=saved.camYaw;camBoom=saved.camBoom;orbit=saved.orbit;shake=saved.shake;
        cam.fieldOfView=saved.fieldOfView;Look();Aim();
    }
}
