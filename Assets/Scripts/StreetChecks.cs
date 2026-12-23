using System.Collections;
using System.Linq;
using UnityEngine;
using static TownState;
using static Scenery;
using static UnityEngine.Mathf;

// --only=streets. Is there something to look at, can people walk past it, and what does it cost.
public partial class Harbor{
    static readonly (string name,Vector3 at,float yaw,float pitch,float hour)[] StreetViews={
        ("start",new Vector3(22,.1f,-23.4f),17,2,9),("start_up",new Vector3(40,16,-4),180,38,9),("lot_top",new Vector3(40,52,-32),180,89,12),("pine",new Vector3(4,0,-4),77,2,10),("pine_west",new Vector3(-6,0,-7.6f),268,2,17),
        ("cross_north",new Vector3(-88.6f,.1f,-52),2,1,11),("harlow",new Vector3(-150,.1f,7.4f),80,3,15),("cedar",new Vector3(-196,0,-68),90,1,12),
        ("downtown",new Vector3(30,0,124),92,-4,11),("south",new Vector3(66,.1f,-120.6f),268,2,16.8f),("docks",new Vector3(-262,0,60),268,1,13),
        ("night",new Vector3(-20,0,-3),84,-2,21.5f),("night_shops",new Vector3(-106,.1f,-9),248,2,21.5f),("above",new Vector3(-40,46,-96),0,34,11),("yard",new Vector3(-74,.3f,-32),90,2,14),
        ("lights",new Vector3(18,0,-9),88,-6,11),("lights_night",new Vector3(22,0,-2.5f),88,-8,21.6f),("bass",new Vector3(30,0,1.5f),163,-8,10),("bass_night",new Vector3(26,.1f,-19),35,-8,21.8f),("ads",new Vector3(-4,.1f,-60),6,-9,10),("ads_west",new Vector3(-84,0,30),348,-7,16),("lawn",new Vector3(-110,.1f,-23),205,6,11),
        ("stall",new Vector3(35.6f,.1f,-37.6f),68,3,10),("camper",new Vector3(29.6f,.3f,-34.4f),160,8,10),("road",new Vector3(320,0,43),0,6,10),("pass",new Vector3(132,0,-543),100,5,11),("spruces",new Vector3(-40,0,-212),200,2,10),
        ("water_day",new Vector3(-409,.4f,84),285,4,12),("water_dusk",new Vector3(-409,.4f,84),285,4,19.2f),("water_night",new Vector3(-409,.4f,84),285,4,22.5f)};
    IEnumerator StreetChecks(){
        CoreStage();ScreenPage("");notice="";hush=true;
        foreach(var (name,at,yw,pt,hour) in StreetViews){
            state.hour=hour;LightWorld();Teleport(Region.Core(at.x,at.z)?at:Region.OnLand(at));yaw=yw;pitch=pt;Look();calm=false;city.Lights(hour,false);
            for(int i=0;i<3;i++){city.Crowd(pos,Time.time);yield return null;}
            cam.transform.SetPositionAndRotation((Region.Core(at.x,at.z)?at:Region.OnLand(at))+Vector3.up*1.6f,Quaternion.Euler(pt,yw,0));city.Graze(cam.transform.position,true);
            yield return Shot("st_"+name);
        }
        int shown=0;
        foreach(var g in city.PaintedEnds){
            if(shown>=8)break;
            var at=g.at+Vector3.right*g.side*13;at.y=2.2f;state.hour=g.side>0?15:9.5f;LightWorld();Teleport(V(at.x,.1f,at.z));
            cam.transform.SetPositionAndRotation(at,Quaternion.LookRotation(g.at-at));yield return Shot("wall_"+shown++);
        }
        Must(city.paintedWalls>=24,"streets / "+city.paintedWalls+" painted walls");
        hush=false;
        // Nobody on foot may have to wade through a planter.
        int spots=0,stuck=0;string where="";
        for(int x=-320;x<=200;x+=80)for(int z=-160;z<=288;z+=64)for(int s=-1;s<=1;s+=2){
            foreach(float lane in new[]{8.72f,9.66f})for(int i=-9;i<=9;i++){
                if(x<-240)continue;
                Test(V(x+40+i*3,.2f,z-32+s*lane),ref spots,ref stuck,ref where);
            }
            foreach(float lane in new[]{8.1f,9.1f})for(int i=-6;i<=6;i++)Test(V(x+s*lane,.2f,z+i*3),ref spots,ref stuck,ref where);
        }
        Must(stuck<=spots*.02f,$"streets / {stuck} of {spots} places on the walking lines are blocked{where}");
        Must(city.parkedCars>=250,"streets / "+city.parkedCars+" parked cars");
        Must(city.storefronts>=60,"streets / "+city.storefronts+" shopfronts");
        Must(city.streetThings>=400,"streets / "+city.streetThings+" things on the pavement");
        // The same corner as every earlier measurement, with everybody out.
        Teleport(V(4,0,-4));yaw=67;pitch=-8;state.hour=16.78f;LightWorld();Look();calm=false;BeginTraffic();
        for(float t=0;t<1.5f;t+=Time.deltaTime){city.Crowd(pos,Time.time);CoreTick(Time.deltaTime);yield return null;}
        var times=new float[150];var sample=new FrameTiming[1];double cpu=0,gpu=0;int n=0;
        for(int f=0;f<times.Length;f++){
            FrameTimingManager.CaptureFrameTimings();city.Crowd(pos,Time.time);CoreTick(Time.deltaTime);yield return null;times[f]=1000*Time.unscaledDeltaTime;
            if(FrameTimingManager.GetLatestTimings(1,sample)>0){cpu+=sample[0].cpuFrameTime;gpu+=sample[0].gpuFrameTime;n++;}
        }
        System.Array.Sort(times);
        int walking=city.people.Count(p=>p.gameObject.activeSelf);
        Debug.Log($"PROFILE Streets p50 {times[75]:F2} p95 {times[142]:F2} ms CPU {cpu/Max(1,n):F2} GPU {gpu/Max(1,n):F2} ms, {walking} people out");
        Must(walking>=24,"streets / "+walking+" people walking around the start");
        Must(times[142]<22,"streets / 95 frames of 100 under "+times[142].ToString("F1")+" ms");
        Debug.Log("DONE STREETS");
    }
    void Test(Vector3 p,ref int spots,ref int stuck,ref string where){
        spots++;
        var hits=Physics.OverlapCapsule(p+Vector3.up*.35f,p+Vector3.up*1.4f,.2f,Solid,QueryTriggerInteraction.Ignore).Where(h=>!h.GetComponentInParent<Resident>()).ToArray();
        if(hits.Length==0)return;
        stuck++;if(stuck<16)where+=$"\n  {p.x:F0},{p.z:F0} {hits[0].name}@{hits[0].transform.root.name}/{(hits[0].transform.parent?hits[0].transform.parent.name:"")}";
    }
}
