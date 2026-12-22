using UnityEngine;
using static Scenery;
using static UnityEngine.Mathf;

public partial class Harbor {
    // Seats, springs, falling out, empty tank, flat tire and pushing. One synchronous call on a course
    // above the city, with crew members 7 to 9 who exist only as seat numbers.
    void CarChecks(){
        var saved=state;var at=pos;var view=(yaw,pitch);
        var motion=(speed,slide,steer,yawKick,recoil,bodyPitch,bodyLean,crashReady);
        const float floor=160;
        var dice=Random.state;Random.InitState(3);
        var course=new GameObject("Suspension course");
        BoxCollider Shape(Vector3 p,Vector3 size,float tilt=0){
            var b=new GameObject("Piece").AddComponent<BoxCollider>();
            b.transform.SetParent(course.transform);b.transform.SetPositionAndRotation(p+Vector3.up*floor,Quaternion.Euler(tilt,0,0));b.size=size;return b;
        }
        void Set(float forward,float z=-30,float rise=0){
            state.truck=V(0,floor+rise,z);state.heading=180;speed=forward;
            slide=steer=yawKick=recoil=bodyPitch=bodyLean=push=unrest=airTurn=0;cargoCooldown=0;lastFall=0;airborne=false;
            Physics.SyncTransforms();SettleTruck();
            if(rise>0)rideY=state.truck.y=lastTruck.y=floor+rise;
            for(int i=0;i<4;i++)hang[i]=0;
        }
        void Run(int frames,Vector3 input){for(int i=0;i<frames;i++)Simulate(1f/60,input);}
        void Crew(int a,int b,int c,int d)=>Board(new[]{a,b,c,d});
        void Load(int n,bool loose){
            state.finds.Clear();state.loose=loose;
            for(int i=0;i<n;i++)state.finds.Add(new Find{id=i+1,cargo=true,kind=5});
        }
        try{
            crashReady=float.PositiveInfinity;
            state=new TownState();state.finds.Clear();
            Shape(V(0,-.5f,0),V(120,1,120));
            Set(0,0);

            // ---------- seats ----------
            Crew(-1,-1,-1,-1);
            var side=state.truck+Heading*V(1.7f,0,-.3f);
            var tail=state.Tail+Heading*V(0,0,1.4f);
            Seat(7,tail);Must(driver==7,"cars / first one in drives, even from the tailgate");
            Seat(8,tail);Must(aboard[2]==8,"cars / tailgate leads to the bed");
            Seat(9,side);Must(passenger==9,"cars / cab door leads to the passenger seat");
            Seat(ownId,side);Must(InBed&&aboard[3]==ownId&&!body.enabled,"cars / full cab leads to the bed");
            Must(Seat(6,side).StartsWith("No room"),"cars / fifth person is refused");
            SeatCrew(.016f);self.Sample(.02f);SeatCrew(.016f);
            var hips=city.pickup.InverseTransformPoint(self.Pelvis);
            Must(self.gameObject.activeSelf&&hips.y>1&&hips.y<2&&hips.z>.3f&&hips.z<1.6f&&Abs(hips.x)<1.05f,"cars / own body is visible on the bed "+hips);
            LeaveSeatFor(7);Must(driver<0&&passenger==9&&aboard[2]==8&&InBed,"cars / others stay seated when the driver leaves");
            Seat(9,side,true);Must(driver==9&&passenger<0,"cars / passenger slides over to the empty wheel");
            Crew(ownId,7,8,9);SeatCrew(.016f);self.Sample(.02f);SeatCrew(.016f);
            hips=city.pickup.InverseTransformPoint(self.Pelvis);
            Must(hips.x>.3f&&hips.x<.9f&&hips.y<1.05f&&hips.z<.3f,"cars / own body sits behind the wheel "+hips);
            Crew(-1,-1,-1,-1);Must(!Driving&&body.enabled&&!self.gameObject.activeSelf,"cars / empty truck");

            // ---------- a normal road stays boring ----------
            bool calm=true;
            Set(0,-50);
            string hop="";for(int i=0;i<230;i++){Simulate(1f/60,V(.3f*Sin(i*.05f),0,1));bool ok=!airborne&&Abs(state.truck.y-floor)<.02f&&lastFall==0;if(!ok&&calm)hop=" at "+state.truck.ToString("F2")+" floor "+floor.ToString("F2")+" air "+airborne;calm&=ok;}
            Must(calm&&speed>15,"cars / flat road never hops by itself"+hop+", "+speed.ToString("F1")+" m/s");

            // ---------- a ramp does not ----------
            var ramp=Shape(Vector3.zero,V(12,.4f,8),-9);
            ramp.transform.position=Vector3.up*floor+ramp.transform.rotation*V(0,-.2f,4)+Vector3.back*8;
            Crew(7,8,-1,-1);Load(3,false);
            Set(16);
            float longest=0,flight=0,peak=0,turned=0,before=0;
            for(int i=0;i<150;i++){
                Simulate(1f/60,V(airborne?1:0,0,1));
                peak=Max(peak,state.truck.y-floor);
                if(airborne){if(flight==0)before=state.heading;flight+=1f/60;longest=Max(longest,flight);turned=Max(turned,Abs(DeltaAngle(before,state.heading)));}else flight=0;
            }
            Must(longest>.5f&&peak>1.5f,$"cars / ramp at 16 m/s gives air, {longest:F2} s, {peak:F2} m");
            Must(turned<2,"cars / no steering in the air");
            Must(state.CargoCount==3,"cars / strapped cargo stays through a jump");
            Run(80,Vector3.up);Must(Abs(state.truck.y-floor)<.02f&&!airborne,$"cars / settles after landing, {state.truck.y-floor:F3} m, flat {state.flat}, z {state.truck.z:F0}");
            ramp.enabled=false;

            // ---------- falling out ----------
            lastFall=0;Crew(7,8,9,6);Set(6,-30,.25f);Run(60,Vector3.zero);
            Must(lastFall>1&&aboard[2]==9&&aboard[3]==6,$"cars / small hop keeps the bed crew, {lastFall:F1} m/s");
            Set(6,-30,1.7f);Run(70,Vector3.zero);
            Must(aboard[2]<0&&aboard[3]<0&&driver==7&&passenger==8,$"cars / hard landing empties the bed, {lastFall:F1} m/s");
            Load(4,true);Set(6,-30,1.7f);Run(90,Vector3.zero);
            Must(state.CargoCount<4,"cars / hard landing spills loose cargo");
            state.flat=0;Load(0,false);
            var wall=Shape(V(0,1.5f,-10),V(30,3,.4f));
            Crew(7,8,9,-1);Set(6,-20);Run(90,Vector3.forward*.2f);
            Must(driver==7&&passenger==8&&aboard[2]==9,"cars / slow bump keeps everyone in");
            Set(17,-30);Run(80,Vector3.forward);
            Must(driver<0&&passenger<0&&aboard[2]<0,"cars / hard crash throws everyone out");
            wall.enabled=false;

            // ---------- fuel, pushing, flat tire ----------
            Crew(7,-1,-1,-1);state.burned=99.98f;Set(12);Run(60,Vector3.forward);
            Must(state.burned>=100&&DeadEngine,"cars / tank runs dry");
            Run(500,Vector3.forward);Must(Abs(speed)<.05f,"cars / dead engine rolls to a stop");
            float Shove(int people){Set(0,-30);push=people;for(int i=0;i<180;i++){push=people;Simulate(1f/60,Vector3.zero);}return speed;}
            float one=Shove(1),three=Shove(3);
            Must(one>.6f&&three>one*2,$"cars / more people push faster, {one:F1} and {three:F1} m/s");
            Crew(-1,-1,-1,-1);Set(0,-30);
            Teleport(state.truck+Vector3.back*2.9f);yaw=0;act=9;PushTick();
            Must(push>.9f,"cars / pushing at the tailgate counts");act=0;PushTick();Must(push==0,"cars / letting go stops the push");
            state.burned=0;Set(0,-50);Run(200,Vector3.forward);float healthy=speed;
            Puncture(0);Must(state.flat==1,"cars / flat tire is recorded");
            Set(0,-50);Run(200,Vector3.forward);
            Must(speed<healthy-3&&DeltaAngle(180,state.heading)>4,$"cars / flat drags and pulls, {speed:F1} m/s, {DeltaAngle(180,state.heading):F0} degrees");
        }finally{
            course.SetActive(false);Destroy(course);Random.state=dice;
            Board(new[]{-1,-1,-1,-1});
            state=saved;act=0;push=unrest=0;
            (speed,slide,steer,yawKick,recoil,bodyPitch,bodyLean,crashReady)=motion;
            city.flats=state.flat;SettleTruck();PoseTruck();
            if(self&&selfDown){self.Wake();selfDown=false;}
            Teleport(at-Vector3.up*.12f);(yaw,pitch)=view;
            SyncProps();Physics.SyncTransforms();
        }
    }
}
