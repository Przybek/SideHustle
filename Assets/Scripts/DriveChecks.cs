using UnityEngine;
using static Scenery;
using static UnityEngine.Mathf;

public partial class Harbor {
    // This course exists for one synchronous playtest call, above all city
    // colliders. Each run uses the production solver and real PhysX queries.
    void DriveChecks(){
        var saved=state;
        var motion=(speed,slide,steer,yawKick,recoil,bodyPitch,bodyLean,crashReady);
        var oldProbe=depenetrationBox;
        var course=new GameObject("Pickup proving ground");
        const float floor=160;
        BoxCollider Shape(string name,Vector3 position,Vector3 size){
            var box=new GameObject(name).AddComponent<BoxCollider>();
            box.transform.SetParent(course.transform);
            box.transform.position=position+Vector3.up*floor;
            box.size=size;
            return box;
        }
        Shape("Tarmac",V(0,-.5f,0),V(110,1,110));
        var wall=Shape("Barrier",Vector3.zero,Vector3.one);
        void Set(float heading,float forward,float sideways=0,float z=0,float rise=0,float x=0){
            state.truck=V(x,floor+rise,z);
            state.heading=heading;
            speed=forward;slide=sideways;steer=yawKick=recoil=bodyPitch=bodyLean=0;
            city.PlacePickup(state.truck,Heading);
            Physics.SyncTransforms();
        }
        void Run(int steps,Vector3 input){
            for(int i=0;i<steps;i++)Simulate(1f/60,input);
        }
        void Report(bool ok,string name){
            if(!ok)Debug.LogWarning($"Drive check {name} at {state.truck} angle {state.heading:F2}, speed {speed:F2}, slide {slide:F2}");
            Must(ok,"drive / "+name);
        }
        try{
            state=new TownState();
            // Repeated impacts in a single frame must not queue sounds.
            crashReady=float.PositiveInfinity;
            foreach(float initial in new[]{4f,22f,-8f}){
                float travel=Sign(initial);
                foreach(float offset in new[]{-1.28f,0f,1.28f,10f}){
                    bool broad=offset==10;
                    wall.size=broad?V(32,3,.25f):V(.09f,3,.09f);
                    wall.transform.position=V(broad?0:offset,floor+1.5f,6*travel);
                    Set(180,initial);
                    bool rebound=false;
                    float peak=0;
                    for(int i=0;i<100;i++){
                        // Include long frames to catch high-speed tunnelling.
                        Simulate(initial>20?.08f:1f/60,Vector3.forward*travel);
                        peak=Max(peak,state.truck.z*travel);
                        if(speed*travel<-.25f){rebound=true;break;}
                    }
                    float impactAt=state.truck.z*travel;
                    Run(55,Vector3.back*travel);
                    bool clear=state.truck.z*travel<impactAt-1&&speed*travel< -1;
                    Report(rebound&&peak<=6-truckSize.z-wall.size.z*.5f+.005f&&clear,
                        $"{initial} m/s into "+(broad?"wall":$"90 mm post at {offset}")+" and back out");
                }
            }
            wall.size=V(75,3,.2f);
            wall.transform.position=V(0,floor+1.5f,7);
            foreach(float angle in new[]{-62f,-35f,-15f,15f,35f,62f}){
                Set(180+angle,16);
                for(int i=0;i<80&&recoil==0;i++)Simulate(1f/60,Vector3.forward);
                bool struck=recoil>0&&state.truck.z<6.9f;
                bool glided=Abs(angle)<30||Abs(slide)>1;
                Run(85,Vector3.up);
                float stop=state.truck.z;
                Run(65,Vector3.back);
                Report(struck&&glided&&state.truck.z<stop-.6f&&speed< -1&&ClearTruck(state.truck,Heading),
                    $"wall approach {angle} degrees, brake and recover");
            }
            foreach(int side in new[]{-1,1}){
                foreach(bool post in new[]{false,true}){
                    wall.size=V(.16f,3,post?.16f:30f);
                    wall.transform.position=V(2*side,floor+1.5f,0);
                    Set(180,6,-side*10);
                    for(int i=0;i<25&&recoil==0;i++)Simulate(1f/60,Vector3.zero);
                    bool bounced=recoil>0&&slide*side>0&&speed>3&&Abs(state.truck.x)<.585f;
                    Run(24,Vector3.forward);
                    Report(bounced&&state.truck.z>1.5f&&ClearTruck(state.truck,Heading),
                        $"lateral slide {side} into "+(post?"post":"wall"));
                }
                wall.size=V(.25f,3,30);
                wall.transform.position=V((truckSize.x+.126f)*side,floor+1.5f,0);
                Set(180,3);
                Run(36,V(-side,0,1));
                Report(-side*state.truck.x>.35f&&Abs(DeltaAngle(180,state.heading))>8&&ClearTruck(state.truck,Heading),
                    $"steer away from flush wall {side}");
                wall.transform.position-=Vector3.right*(.09f*side);
                Set(180,0);
                bool inside=!ClearTruck(state.truck,Heading);
                Run(45,Vector3.back);
                Report(inside&&ClearTruck(state.truck,Heading)&&state.truck.z< -1&&Abs(state.truck.x)<.2f,
                    $"resolve parked overlap {side} without respawning");
            }
            wall.enabled=false;
            Set(180,0);Run(60,Vector3.forward);
            float light=speed;
            Set(180,14);Run(80,Vector3.up);
            float stopping=state.truck.z;
            state.rack=true;
            for(int i=0;i<12;i++)state.finds.Add(new Find{id=i+1,cargo=true,kind=4});
            Set(180,0);Run(60,Vector3.forward);
            Report(speed<light-.8f&&speed>3,"loaded truck accelerates more slowly");
            Set(180,14);Run(80,Vector3.up);
            Report(speed==0&&state.truck.z>stopping+.5f&&state.CargoCount==12,"loaded braking distance and retained cargo");
            state.finds.Clear();

            var ramp=Shape("Driveway",Vector3.zero,V(12,.4f,24));
            ramp.transform.rotation=Quaternion.Euler(-7,0,0);
            ramp.transform.position=Vector3.up*floor+ramp.transform.rotation*V(0,-.2f,12);
            Set(180,6,0,-5);
            Run(87,Vector3.forward);
            float height=state.truck.y-floor;
            Report(height>.7f&&Abs(height-state.truck.z*Tan(7*Deg2Rad))<.06f&&-city.pickup.forward.y>.08f,
                "climb and align with 7 degree driveway");
            Set(0,7,0,state.truck.z,height);
            Run(85,Vector3.forward);
            Report(state.truck.z< -2&&Abs(state.truck.y-floor)<.02f&&speed>6,"descend driveway to level ground");

            Shape("Oak Heights road",V(280,-.5f,32),V(90,1,90));
            Shape("Oak Heights lot",V(280,-.11f,32),V(68,.44f,52));
            Set(180,9,x:280);
            float GripAt(float z){
                var p=V(280,floor,z);
                city.WheelPose(ref p,Heading,out float loose);
                return loose;
            }
            Report(GripAt(3)==0&&GripAt(7.5f)==0&&GripAt(9)==.5f&&GripAt(12)==1,
                "road, paved sidewalk, split traction and grass");
            Run(65,Vector3.forward);
            Report(state.truck.z>11&&Abs(state.truck.y-floor-.11f)<.015f&&speed>9&&recoil==0,
                "drive over 11 cm curb without a false impact");
        }finally{
            course.SetActive(false);
            Destroy(course);
            if(!oldProbe&&depenetrationBox){Destroy(depenetrationBox);depenetrationBox=null;}
            state=saved;
            (speed,slide,steer,yawKick,recoil,bodyPitch,bodyLean,crashReady)=motion;
            city.PlacePickup(state.truck,Heading,bodyPitch,bodyLean,TruckLoad());
            Physics.SyncTransforms();
        }
    }
}
