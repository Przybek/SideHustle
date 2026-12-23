using System.Collections;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using static Scenery;
using static UnityEngine.Mathf;

public partial class Harbor {
    // Clears the streets and puts one car on the lane closest to a point.
    Motor Solo(int id,Vector3 at,Vector3 toward,bool alone=true){
        if(alone)for(int i=0;i<Cars;i++)Garage(i);
        Streets.Edge pick=null;float best=1e9f,s=0;
        foreach(var e in Streets.edges){
            float u=e.lane.Nearest(at);var p=e.lane.At(u,out var dir);
            if(Vector3.Dot(dir,toward)<.7f)continue;
            float d=(p-at).sqrMagnitude;if(d<best){best=d;pick=e;s=u;}
        }
        Send(id,pick,s);return motors[id];
    }
    string InTheRoad(Vector3 at){
        string s="";foreach(var c in Physics.OverlapBox(at+Vector3.up*.9f,V(9,.7f,1.05f),Quaternion.identity,Solid,QueryTriggerInteraction.Ignore))if(Obstacle(c))s+=" "+c.transform.parent?.name+"/"+c.name+" z "+c.bounds.min.z.ToString("F1")+".."+c.bounds.max.z.ToString("F1");
        return s;
    }
    void Roads(int frames,float dt=.02f){for(int i=0;i<frames;i++){lookAt=callAt=0;Avenues(dt);}}
    // Main Street traffic: queue, go around, get shoved, find the lane again. Then a busy minute in town.
    void TrafficChecks(){
        var truck=(state.truck,state.heading,speed,slide);var at=pos;float hour=state.hour;bool was=calm;
        var dice=Random.state;Random.InitState(11);
        try{
            calm=true;Teleport(V(-40,0,-12));state.hour=3;            // flashing lights: nobody waits for a colour in these
            state.truck=V(124,0,-2.34f);state.heading=270;speed=slide=0;SettleTruck();PoseTruck();
            var taxi=Solo(0,V(89,0,-2.34f),Vector3.right);
            float start=taxi.at.x;Roads(320);
            Must(taxi.at.x>start+15&&taxi.at.x<state.truck.x-2.45f-taxi.half+.2f&&pace[0]<.3f,$"taxi yields behind pickup, {start:F0} to {taxi.at.x:F1}, {pace[0]:F2} m/s");
            state.truck=V(112,0,-16);SettleTruck();PoseTruck();float waiting=taxi.at.x;Roads(90);
            Must(taxi.at.x>waiting+1,"taxi pulls away");

            // A truck left in the lane is annoying, not the end of the world.
            state.truck=V(124,0,-2.34f);SettleTruck();PoseTruck();
            taxi=Solo(0,V(92,0,-2.34f),Vector3.right);bool clean=true;int frames=0;
            for(;frames<1500&&taxi.live&&taxi.at.x<state.truck.x+7;frames++){Roads(1);clean&=ClearTruck(state.truck,Heading);}
            Must(taxi.at.x>=state.truck.x+7&&clean,$"taxi drives around a parked truck in {frames*.02f:F0} s, x {taxi.at.x:F0}, clean {clean}");

            // From behind and a little off centre at 14 m/s. The car leaves, the truck keeps going, the driver finds the lane again.
            float gap=-999;foreach(float side in new[]{3.2f,2.95f,2.6f}){   // a stretch without parked cars along the kerb
                for(float x=56;x<150&&gap<-900;x+=1.5f)if(Enumerable.Range(-12,30).All(q=>ClearTruck(V(x+q,0,-side),Quaternion.Euler(0,270,0))))gap=x;
                if(gap>-900)break;
            }
            taxi=Solo(0,V(gap,0,-2.34f),Vector3.right);pace[0]=0;taxi.dazed=9;
            state.truck=V(taxi.at.x-11,0,-2.6f);state.heading=270;SettleTruck();speed=14;slide=0;
            for(int i=0;i<40;i++){Roads(1);Simulate(.02f,Vector3.zero);}
            float moved=taxi.push.magnitude;
            Must(moved>1.2f&&speed>1,$"rammed car is shoved {moved:F1} m, truck goes on at {speed:F1} m/s, x {gap:F0}"+InTheRoad(V(gap-11,0,-2.6f)));
            state.truck=V(60,0,-20);speed=slide=0;SettleTruck();taxi.dazed=Min(taxi.dazed,1);
            Roads(900);
            Must(!taxi.live||taxi.push.magnitude<.4f&&Abs(taxi.spin)<8,$"rammed car is back in its lane, {taxi.push.magnitude:F2} m off");

            // People. Whoever stands in the road is honked at, not run over. Whoever jumps out flies, but not far.
            state.truck=V(60,0,-20);speed=slide=0;SettleTruck();
            void Person(Vector3 p){
                if(selfDown){if(Application.isPlaying)self.Rise();selfDown=false;self.gameObject.SetActive(third);if(hands)hands.gameObject.SetActive(true);}
                Teleport(p);bumped.Clear();
            }
            taxi=Solo(0,V(90,0,-2.34f),Vector3.right);pace[0]=10;taxi.honkAt=-1;Person(V(118,0,-2.34f));
            Roads(300);
            Must(!bumped.ContainsKey(ownId)&&pace[0]<.2f&&taxi.at.x<118-taxi.half-.6f&&taxi.at.x>108&&taxi.honkAt>Time.time,$"taxi stops and honks for somebody in the road, {118-taxi.at.x-taxi.half:F1} m short");
            taxi=Solo(0,V(90,0,-2.34f),Vector3.right);pace[0]=10;Person(V(118,.11f,-6.6f));float slow=99;
            for(int i=0;i<330;i++){Roads(1);if(Abs(taxi.at.x-118)<3)slow=Min(slow,pace[0]);}
            Must(!bumped.ContainsKey(ownId)&&(!taxi.live||taxi.at.x>122)&&slow<8.2f,$"taxi eases past somebody at the kerb at {slow:F1} m/s");
            taxi=Solo(0,V(100,0,-2.34f),Vector3.right);pace[0]=10;Person(V(taxi.at.x+taxi.half+2.2f,0,-2.34f));
            Roads(40);
            Must(bumped.ContainsKey(ownId),"taxi hits somebody who jumps out");
            float along=0,up=0;bool capped=true;
            for(float v=2.6f;v<30;v+=.7f)for(int s=-1;s<=1;s+=2){
                var f=Fling(V(v,0,0),V(0,0,s));float flat=new Vector2(f.x,f.z).magnitude;
                along=Max(along,flat);up=Max(up,f.y);capped&=flat<=Min(12,v+3)+.01f&&f.y<=4.01f;
            }
            Must(capped,$"a hit never throws faster than {along:F1} m/s along and {up:F1} m/s up");
            Person(at);
            SignalChecks();ParkedChecks();
        }finally{
            calm=was;state.hour=hour;Random.state=dice;
            (state.truck,state.heading,speed,slide)=truck;SettleTruck();Teleport(at);
            for(int i=0;i<Cars;i++)Garage(i);
        }
    }
    void SignalChecks(){
        bool never=true;int greens=0;
        for(int i=0;i<2400;i++)for(int g=0;g<2;g++){
            float h=5+i*.0075f;int a=Light(h,g,true),b=Light(h,g,false);
            never&=!(a<2&&b<2);if(a==0||b==0)greens++;
        }
        Must(never&&greens>3000&&city.Crossings>40,$"lights never show green both ways, {city.Crossings} crossings, green {greens*100/4800}% of the time");
        // Drive up to a red light from the west, wait, go on green.
        var node=Streets.nodes.Where(n=>city.HasLights(n.at)&&Abs(n.at.z)<1&&n.at.x>30&&n.at.x<130).OrderBy(n=>n.at.x).First().at;
        float red=6;while(city.LightAt(node,Vector3.right,red)!=2)red+=.02f;while(city.LightAt(node,Vector3.right,red)==2)red+=.002f;red-=.09f;   // about 5 s of red left
        state.truck=V(-200,0,-16);speed=slide=0;SettleTruck();Teleport(node+V(-12,.11f,-11));
        state.hour=red;var car=Solo(1,node+V(-44,0,-2.34f),Vector3.right);pace[1]=9;float line=car.way.At(car.way.length,out _).x;
        float far=-999;for(int i=0;i<230;i++){Roads(1);far=Max(far,car.at.x);}
        float halted=pace[1];bool behind=car.way.edge!=null&&far<line+1;
        state.hour=red;float green=red;while(city.LightAt(node,Vector3.right,green)!=0)green+=.002f;state.hour=green+.001f;
        for(int i=0;i<200;i++)Roads(1);
        Must(behind&&halted<.3f&&(!car.live||car.at.x>line+4||car.way.edge==null),$"car stops at red {line-far:F1} m short at {halted:F1} m/s, stuck {car.stuck:F0}, and goes on green");
        // Somebody in a pickup does not. A patrol car on the corner takes it personally.
        state.hour=red;state.heat=0;Board(new[]{ownId,-1,-1,-1});var cop=Solo(4,node+V(26,0,2.34f),Vector3.left);pace[4]=0;cop.dazed=9;seenAt=ranAt=0;
        state.truck=V(node.x,0,-2.4f);state.heading=270;SettleTruck();speed=11;SignalTick();
        Must(cop.beacon!=null&&state.heat>=8&&cop.flash>Time.time,$"patrol car notices a red light run, heat {state.heat:F0}");
        Board(new[]{-1,-1,-1,-1});speed=0;state.heat=0;cop.flash=0;Garage(4);Garage(1);state.hour=3;
    }
    void ParkedChecks(){
        // Any parked car with room to be hit from behind.
        int pick=-1;var q=Quaternion.identity;Vector3 from=default;
        for(int i=0;i<city.still.Count&&pick<0;i++){
            var c=city.still[i];if(!Region.Core(c.home.x,c.home.z)||c.kind==CarMesh.Kind.Van)continue;
            var f=c.t.forward;var at=c.home-f*11;
            bool clear=true;for(float u=0;u<=5.5f;u+=.7f)clear&=ClearTruck(V(at.x,0,at.z)+f*u,Quaternion.LookRotation(-f));
            if(clear){pick=i;from=V(at.x,0,at.z);q=Quaternion.LookRotation(-f);}
        }
        Must(pick>=0&&city.still.Count>700,$"{city.still.Count} parked cars have their own hull");
        if(pick<0)return;
        var car=city.still[pick];car.touchy=true;var home=car.home;
        state.truck=from;state.heading=q.eulerAngles.y;SettleTruck();speed=13;slide=0;
        for(int i=0;i<60;i++){Roads(1);Simulate(.02f,Vector3.zero);}
        float slid=(car.t.position-home).magnitude;
        Must(slid>.8f&&slid<14&&car.alarm>Time.time&&car.moved,$"parked {car.kind} slides {slid:F1} m, alarm on, truck keeps {speed:F1} m/s");
        speed=slide=0;state.truck=V(-200,0,-16);SettleTruck();
        for(int i=0;i<400;i++)Roads(1);
        Must(!sliding.Contains(pick)&&Finite(car.t.position)&&Abs(car.t.position.y-home.y)<.25f,$"it comes to rest, {sliding.Count} still moving, {city.displaced.Count} displaced");
        city.Repark();sliding.Clear();Physics.SyncTransforms();
        Must((car.t.position-home).magnitude<.01f&&city.displaced.Count==0,"parked cars are back at the kerb in the morning");
    }
    // Update sleeps during checks, so a live scene has to be driven from here, in the same order as the game does it.
    void World(float dt){state.hour=Repeat(state.hour+dt/TownState.HourLength,24);Avenues(dt);Vehicle();city.Crowd(pos,StreetClock,-1);PeopleTick();}
    // Rush hour in real time: people cross, drivers are sent out and called home, nothing stands still for the measurement.
    IEnumerator LiveStreet(){
        var truck=(state.truck,state.heading);var at=pos;float hour=state.hour;bool was=calm;
        Board(new[]{-1,-1,-1,-1});for(int i=0;i<Cars;i++)Garage(i);
        calm=false;state.hour=12;LightWorld();Teleport(V(12,.11f,-9));state.truck=V(24,0,-12);speed=slide=0;SettleTruck();
        Time.timeScale=2;
        for(int round=0;round<2;round++){
            float sum=0,from=Time.time;int n=0,passed=0,jammed=0;float span=round==0?44:24;
            var here=new HashSet<int>();var hit=new HashSet<int>();
            while(Time.time-from<span){
                yield return null;World(Time.deltaTime);int count=0;jammed=0;
                for(int i=0;i<Cars;i++){
                    var c=motors[i];if(!c.live)continue;
                    float d=(c.at-pos).magnitude;if(d<90&&pace[i]>.5f)count++;if(c.stuck>12)jammed++;
                    if(d<24){if(here.Add(i))passed++;}else here.Remove(i);
                    for(int j=0;j<i;j++)if(motors[j].live&&(motors[j].at-c.at).sqrMagnitude<2.6f)hit.Add(i*100+j);
                }
                if(Time.time-from>8){sum+=count;n++;}
            }
            float seen=sum/Max(1,n);
            if(round==0)for(int i=0;i<Cars;i++){
                var c=motors[i];if(!c.live||c.stuck<4||jammed==0)continue;
                Debug.Log($"WAIT car {i} {c.kind} at {c.at.x:F1} {c.at.z:F1} dir {c.dir.x:F1} {c.dir.z:F1} side {c.side:F1} for {c.why} by {c.by} gap {c.room:F1} stuck {c.stuck:F0} inside {c.inside} bend {(c.way.edge==null?c.way.bend:c.then?.bend??0):F0} held {c.held} truck {state.truck.x:F0} {state.truck.z:F0}");
            }
            if(round==0)for(int i=0;i<Cars;i++)if(false&&motors[i].live&&motors[i].stuck>12){
                for(int j=0;j<Cars;j++){var o=motors[j];if(j!=i&&o.live&&(o.at-motors[i].at).sqrMagnitude<130)Debug.Log($"JAM   next to {i}: car {j} at {o.at.x:F1} {o.at.z:F1} dir {o.dir.x:F1} {o.dir.z:F1} pace {pace[j]:F2} why {o.why} gap {o.room:F1} stuck {o.stuck:F0} inside {o.inside} left {o.way.length-o.s:F1} then {o.then!=null} dazed {o.dazed:F1} back {o.back:F1} side {o.side:F1}/{o.sideGoal:F1}");}var c=motors[i];Debug.Log($"JAM car {i} at {c.at.x:F0} {c.at.z:F0} waits for {c.why} gap {c.room:F1} stuck {c.stuck:F0} left {c.way.length-c.s:F1} crossing {c.way.edge==null} then {c.then?.bend:F0} side {c.side:F1} litter {string.Join(" ",litter.Where(x=>(x.at-c.at).sqrMagnitude<90).Select(x=>x.at.ToString("F0")))}");}
            if(round==0){Must(seen>=5&&jammed<=2,$"live street by day, {seen:F1} moving cars within 90 m, {passed} passed in {span:F0} s, live {Live()} of {Quota()}, jammed {jammed}, overlaps {hit.Count}");state.hour=2;for(int i=0;i<Cars;i++)Garage(i);}
            else Must(seen>.5f,$"live street at night, {seen:F1} moving cars");
        }
        Time.timeScale=1;calm=was;state.hour=hour;(state.truck,state.heading)=truck;SettleTruck();Teleport(at);for(int i=0;i<Cars;i++)Garage(i);
    }

    // Strips for the eye: a bump, a hard corner, a hard stop, a crash and somebody who did not look both ways.
    readonly Dictionary<int,Resident> dolls=new();          // stand-ins for friends while filming
    IEnumerator CarFilms(){
        CoreStage();ScreenPage("");state.hour=11;LightWorld();notice="";hush=true;calm=true;
        for(int i=0;i<Cars;i++)Garage(i);
        for(int i=0;i<4;i++)dolls[6+i]=city.Cast(V(-60,.11f,9),0,global::Look.Crew(i));
        Teleport(V(-60,.11f,-9));
        void Put(Vector3 p,float yaw,float v){
            Board(new[]{6,7,8,9});for(int i=0;i<4;i++)hang[i]=0;
            state.truck=p;state.heading=yaw;speed=v;slide=steer=0;SettleTruck();
        }
        // Update drives. The film only holds the pedals and the camera.
        IEnumerator Take(string name,float seconds,Vector3 pedals,Vector3 offset)=>Film(name,seconds,.08f,480,270,dt=>{
            controls=pedals;remoteAt=Time.time;World(dt);var from=state.truck+offset;
            cam.transform.SetPositionAndRotation(from,Quaternion.LookRotation(state.truck+Vector3.up-from));Resident.Eye=from;});
        var road=V(-60,0,-2.34f);
        var bump=new GameObject("Bump").AddComponent<BoxCollider>();bump.size=V(.9f,.16f,8);bump.transform.position=V(-40,.06f,-2);Physics.SyncTransforms();
        Put(road,270,15);yield return Take("car_bump",2.4f,Vector3.forward,V(1,1.7f,-8));
        Destroy(bump.gameObject);yield return null;
        Put(road,270,15);yield return Take("car_corner",2.2f,V(1,0,1),V(-2,2.2f,8.5f));
        Put(road,270,17);yield return Take("car_stop",2.2f,Vector3.up,V(1,1.5f,-7.5f));
        var taxi=Solo(0,V(-38,0,-2.34f),Vector3.right);pace[0]=0;taxi.dazed=99;
        Put(V(-60,0,-2.9f),270,15);yield return Take("car_crash",2.8f,Vector3.forward,V(3,2.3f,-9));
        int poke=0;float most=-9;foreach(var c in motors){float high=c.rider.GetComponent<MeshFilter>().sharedMesh.bounds.max.y+CarMesh.Seat(c.kind).y-CarMesh.Ceiling(c.kind);most=Max(most,high);if(high>.02f)poke++;}
        Must(poke==0,"drivers / hair and hats stay under the roof, "+poke+" of "+motors.Length+" poke out, tightest "+most.ToString("F2")+" m");
        // Close enough to see who is driving, from the kerb and from the front.
        for(int k=0;k<7;k++){
            var c=Solo(k,V(-38,0,-2.34f),Vector3.right);pace[k]=0;c.dazed=99;state.truck=V(-60,0,-2.6f);state.heading=270;speed=slide=0;SettleTruck();
            var from=k==6?V(-61.4f,1.75f,1.5f):V(-38+(k%2==0?.4f:3.6f),1.62f,k%2==0?1.4f:-.4f);var see=k==6?V(-60.6f,1.5f,-2.6f):V(-37.8f,1.2f,-2.3f);
            yield return Film("car_face"+k,.5f,.25f,960,540,dt=>{World(dt);cam.transform.SetPositionAndRotation(from,Quaternion.LookRotation(see-from));Resident.Eye=from;});
        }
        for(int i=0;i<Cars;i++)Garage(i);
        // Straight in front of a taxi that is not slowing down in time.
        Board(new[]{-1,-1,-1,-1});foreach(var d in dolls.Values)Destroy(d.gameObject);dolls.Clear();
        state.truck=V(-100,0,-14);speed=slide=0;SettleTruck();
        Teleport(V(-49,0,-2.4f));bumped.Clear();taxi=Solo(0,V(-56.4f,0,-2.34f),Vector3.right);pace[0]=11;var stood=pos;
        yield return Film("car_person",3,.09f,480,270,dt=>{World(dt);if(selfDown)CrewTick(dt);var c=V(-48,1.8f,-11);cam.transform.SetPositionAndRotation(c,Quaternion.LookRotation(V(-48,1,-2)-c));Resident.Eye=c;});
        Must(bumped.ContainsKey(ownId),"car knocks a careless player over");
        Must((pos-stood).magnitude<16&&Finite(pos),$"the careless player lands {(pos-stood).magnitude:F1} m away");
        // A row of parked cars and somebody with no brakes.
        var row=city.still.Where(c=>c.home.z>-6.5f&&c.home.z<-3.5f&&c.home.x>-110&&c.home.x<230).OrderByDescending(c=>c.home.x).ToList();
        while(row.Count>2&&!(row[0].home.x-row[2].home.x<16&&ClearTruck(V(row[0].home.x+15,0,-2.9f),Quaternion.Euler(0,90,0))&&ClearTruck(V(row[0].home.x+9,0,-2.9f),Quaternion.Euler(0,90,0))))row.RemoveAt(0);
        if(row.Count>1){
            Teleport(V(row[0].home.x-9,.11f,-11));foreach(var c in row)c.touchy=true;
            for(int i=0;i<4;i++)dolls[6+i]=city.Cast(V(-60,.11f,9),0,global::Look.Crew(i));
            Put(V(row[0].home.x+15,0,-3.4f),90,16);yield return Take("car_parked",3.2f,V(-.16f,0,1),V(5,3,7));
            Must(city.displaced.Count>0,$"a careless truck moves {city.displaced.Count} parked cars");
            Board(new[]{-1,-1,-1,-1});foreach(var d in dolls.Values)Destroy(d.gameObject);dolls.Clear();
            city.Repark();sliding.Clear();speed=slide=0;controls=Vector3.zero;state.truck=V(-100,0,-14);SettleTruck();
        }
        calm=false;yield return Beats(2);
        Teleport(V(12,.11f,-9));BeginTraffic();
        yield return Film("car_street",8,.5f,640,360,dt=>{World(dt);var c=V(14,2.2f,-9.5f);cam.transform.SetPositionAndRotation(c,Quaternion.LookRotation(V(60,1,3)-c));Resident.Eye=c;});
        hush=false;
    }
}
