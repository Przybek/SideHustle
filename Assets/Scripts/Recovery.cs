using UnityEngine;
using static Scenery;
using static UnityEngine.Mathf;

public partial class Harbor {
    // The guest sends only a held key. The host owns the clock, the check
    // that the truck is actually stuck, and the choice of a landing spot.
    bool RecoveryKey=>driver==ownId&&page==""&&Input.GetKey(KeyCode.Backspace);
    bool remoteTow,towLatched;
    float towTime,towReady,straining;
    int lastTowFrame;
    Vector3 towOrigin;

    void ResetRecovery(){
        remoteTow=towLatched=false;
        straining=towTime=0;
    }

    void RecoveryTick(){
        if(client||driver<0)return;
        // A paused game or a trip through the menus interrupts the hold.
        if(lastTowFrame+1!=Time.frameCount)towTime=straining=0;
        lastTowFrame=Time.frameCount;
        bool pressed=driver==ownId?RecoveryKey:remoteTow&&Time.time-remoteAt<.25f;
        if(AdvanceTow(pressed,Time.deltaTime,out string message)){
            // Snap the pickup on peers before the next interpolated car pose.
            if(server!=null)BroadcastTown();
            Save();
        }
        if(message==null)return;
        if(Driving)Toast(message);
        foreach(var p in peers)if(p.ready&&(p.id==driver||p.id==passenger))
            p.Send(new Packet{kind="note",text=message});
    }

    string TowBlocker(){
        if(Time.time<towReady)return "Tow truck is busy. Try again shortly.";
        if(Abs(speed)+Abs(slide)>.35f)return "Stop the pickup first";
        var origin=state.truck;
        var pose=city.WheelPose(ref origin,Heading,out _);
        Vector3 step=pose*Vector3.back*.48f;
        bool forward=ClearTruck(origin+step,pose),reverse=ClearTruck(origin-step,pose);
        if(forward&&reverse)return "Pickup is clear to drive";
        if(reverse)return "There's room to reverse. Press S.";
        if(forward)return "There's room ahead. Press W.";
        return null;
    }

    bool AdvanceTow(bool pressed,float dt,out string message){
        message=null;
        if(!pressed){
            if(towTime>0&&!towLatched)message="Tow cancelled";
            towTime=0;towLatched=false;
            if(Abs(controls.z)<.5f||controls.y>.1f||Abs(speed)+Abs(slide)>.35f)straining=0;
            else if((straining+=dt)>1.5f){
                if(TowBlocker()==null)message="Stuck? Hold Backspace for a tow";
                straining=-8;
            }
            return false;
        }
        if(towLatched)return false;
        if(towTime==0){
            message=TowBlocker();
            if(message!=null){towLatched=true;return false;}
            towOrigin=state.truck;
            message="Hold Backspace for 2 seconds to call a tow";
        }
        if((state.truck-towOrigin).sqrMagnitude>.04f||Abs(speed)+Abs(slide)>.35f){
            towLatched=true;message="Truck moved. Tow cancelled.";return false;
        }
        towTime+=Min(dt,.1f);
        if(towTime<2)return false;
        towLatched=true;
        // Traffic and other players may have moved during the hold.
        Physics.SyncTransforms();
        message=TowBlocker();
        if(message!=null)return false;
        if(!FindTowSpot(out var point,out float angle)){
            message="No clear space nearby. Try again shortly.";return false;
        }
        state.truck=point;state.heading=angle;
        controls=Vector3.up;
        speed=slide=yawKick=recoil=steer=observedSpeed=bodyPitch=bodyLean=0;
        camYaw=angle;shake=orbit=0;camBoom=8;
        city.PlacePickup(point,Heading,load:TruckLoad());
        Physics.SyncTransforms();
        towReady=Time.time+8;
        message="Back on the road";
        return true;
    }

    // Previously flat outskirts may now contain a house or a tree. Never
    // change a valid pose, guest state, cargo or money on loading a town.
    void RecoverOldParking(){
        if(Region.Core(state.truck.x,state.truck.z))return;
        if(ClearTruck(state.truck,city.WheelPose(ref state.truck,Heading,out _)))return;
        if(FindTowSpot(out var point,out float angle)){
            state.truck=point;state.heading=angle;
        }else{
            state.truck=V(24,0,-12);state.heading=270;
        }
        city.PlacePickup(state.truck,Heading,load:TruckLoad());
        Physics.SyncTransforms();
    }

    bool FindTowSpot(out Vector3 point,out float heading){
        // Borough's 80 x 64 m road grid. Try both traffic directions, skip
        // junctions and crosswalks, and keep the closest clear stretch.
        var from=state.truck;
        float avenue=Mathf.Round(from.z/64)*64,street=Mathf.Round(from.x/80)*80;
        float best=44*44,angle=0;
        Vector3 destination=default;
        bool found=false;
        void TrySpot(Vector3 at,float yaw){
            float distance=(at-from).sqrMagnitude;
            if(Region.Core(from.x,from.z)&&!Region.Core(at.x,at.z))return;
            if(distance>=best||!TowClear(ref at,Quaternion.Euler(0,yaw,0)))return;
            best=distance;destination=at;angle=yaw;found=true;
        }
        if(!Region.Core(from.x,from.z)){
            best=180*180;
            foreach(var road in Region.Data.roads)for(int j=1;j<road.points.Length;j++){
                var a=road.points[j-1].At;
                var b=road.points[j].At;
                float length=Vector3.Distance(a,b);
                if(length<.1f)continue;
                float angleToRoad=Quaternion.LookRotation(a-b).eulerAngles.y;
                for(float s=0;s<length;s+=5){
                    var spot=Region.OnLand(Vector3.Lerp(a,b,s/length));
                    if(!Region.Inside(spot,6)||Region.Void(spot.x,spot.z)||!Region.RoadAt(spot.x,spot.z))continue;
                    TrySpot(spot,angleToRoad);
                }
            }
        }else for(int i=0;i<=10;i++){
            float offset=((i+1)/2)*(i%2==0?4:-4);
            float x=Clamp(from.x,-388,388)+offset,z=Clamp(from.z,-308,308)+offset;
            for(int dir=-1;dir<=1;dir+=2){
                if(Abs(x)<=388&&Abs(x-80*Mathf.Round(x/80))>=11)
                    TrySpot(V(x,from.y,avenue-dir*2.34f),dir>0?270:90);
                if(Abs(z)<=308&&Abs(z-64*Mathf.Round(z/64))>=11)
                    TrySpot(V(street+dir*2.34f,from.y,z),dir>0?180:0);
            }
        }
        point=destination;heading=angle;
        return found;
    }

    bool TowClear(ref Vector3 at,Quaternion facing){
        bool core=Region.Core(at.x,at.z);
        bool Surface(Vector3 p,out float height){
            bool hit=Physics.Raycast(p+Vector3.up*.65f,Vector3.down,out var ground,1.3f,~0,QueryTriggerInteraction.Ignore);
            height=ground.point.y;
            return hit&&ground.normal.y>(core?.995f:.96f)&&!ground.rigidbody&&!(ground.collider is CharacterController);
        }
        if(!Surface(at,out float y))return false;
        at.y=y;
        // Clearance for mirrors, open doors, tailgate, and a short run out.
        foreach(var c in Physics.OverlapBox(at+Vector3.up*1.35f,V(2.35f,1.32f,4.25f),facing,~0,QueryTriggerInteraction.Ignore))
            if(!city.Land(c))return false;
        for(int i=0;i<4;i++){
            var wheel=at+facing*V(i<2?-.997f:.997f,0,i%2==0?-1.461f:1.461f);
            if(!Surface(wheel,out float h)||Abs(h-y)>(core?.025f:.54f))return false;
        }
        // Crew, walkers and loose items can be visual-only objects.
        foreach(var p in peers)if(p.ready&&p.id!=driver&&p.id!=passenger&&(p.player-at).sqrMagnitude<25)return false;
        foreach(var npc in city.people)if(npc.gameObject.activeInHierarchy&&(npc.position-at).sqrMagnitude<25)return false;
        foreach(var item in state.finds)if(!item.bag&&!item.cargo&&item.source==0&&(item.pos-at).sqrMagnitude<12)return false;
        return true;
    }

    void RecoveryChecks(){
        var saved=state;
        var motion=(controls,speed,slide,yawKick,recoil,steer,observedSpeed,bodyPitch,bodyLean,camYaw,shake,orbit,camBoom,towReady,crashReady);
        var course=new GameObject("Tow test");
        var start=V(40,160,-15);
        BoxCollider Block(Vector3 center,Vector3 size){
            var b=course.AddComponent<BoxCollider>();b.center=start+center;b.size=size;return b;
        }
        bool Hold(int frames){
            bool towed=false;
            for(int i=0;i<frames;i++)towed|=AdvanceTow(true,1f/60,out _);
            AdvanceTow(false,1f/60,out _);
            return towed;
        }
        try{
            state=new TownState{truck=start,heading=180};
            state.finds.Add(new Find{id=1,kind=4,cargo=true});
            crashReady=float.PositiveInfinity;
            ResetRecovery();towReady=speed=slide=steer=yawKick=recoil=bodyPitch=bodyLean=0;
            controls=Vector3.zero;
            var floor=Block(V(0,-.5f,0),V(110,1,110));
            Block(V(0,1,2.7f),V(4,2,.2f));
            city.PlacePickup(start,Heading);Physics.SyncTransforms();
            Must(!Hold(125)&&state.truck==start,"recovery / ordinary wall allows reverse and refuses tow");
            var rear=Block(V(0,1,-2.7f),V(4,2,.2f));
            for(int s=-1;s<=1;s+=2)Block(V(1.55f*s,1,0),V(.2f,2,6));
            Physics.SyncTransforms();
            for(int i=0;i<60;i++)Simulate(1f/60,Vector3.forward);
            for(int i=0;i<60;i++)Simulate(1f/60,Vector3.back);
            Must((state.truck-start).sqrMagnitude<.04f&&Abs(speed)<.35f,"recovery / real throttle in both directions is blocked");
            start=state.truck;
            Must(TowBlocker()==null&&!Hold(95)&&state.truck==start,"recovery / boxed in and early release");
            speed=3;
            Must(!Hold(125)&&state.truck==start,"recovery / moving truck refused");
            speed=0;
            for(int i=0;i<80;i++)AdvanceTow(true,1f/60,out _);
            rear.enabled=false;
            Must(!Hold(48)&&state.truck==start,"recovery / obstruction cleared during hold");
            rear.enabled=true;floor.enabled=false;Physics.SyncTransforms();
            Must(!Hold(125)&&state.truck==start,"recovery / no ground leaves truck untouched");
            floor.enabled=true;
            var parked=Block(V(0,1,-start.z-2.34f),V(4.5f,2,2));
            Physics.SyncTransforms();
            Must(Hold(125)&&state.truck!=start&&ClearTruck(state.truck,Heading)&&
                (state.truck-parked.center).sqrMagnitude>16&&Abs(state.truck.y-start.y)<.01f,
                "recovery / held tow avoids occupied lane and lands on level road");
            var restored=JsonUtility.FromJson<TownState>(JsonUtility.ToJson(state));
            Must(restored.truck==state.truck&&restored.heading==state.heading&&restored.CargoCount==1&&
                restored.finds[0].id==1&&speed==0&&slide==0,"recovery / saved pose and cargo after tow");
            var at=state.truck;
            for(int i=0;i<36;i++)Simulate(1f/60,V(.45f,0,1));
            Must(Vector3.Distance(state.truck,at)>1&&speed>2&&Abs(DeltaAngle(restored.heading,state.heading))>1,
                "recovery / steering and throttle unlocked");
        }finally{
            course.SetActive(false);Destroy(course);
            ResetRecovery();state=saved;
            (controls,speed,slide,yawKick,recoil,steer,observedSpeed,bodyPitch,bodyLean,camYaw,shake,orbit,camBoom,towReady,crashReady)=motion;
            city.PlacePickup(state.truck,Heading,bodyPitch,bodyLean,TruckLoad());
            Physics.SyncTransforms();
        }
    }
}
