using UnityEngine;
using System.Collections;
using System.Linq;
using static Scenery;
using static TownState;
using static UnityEngine.Mathf;

public partial class Harbor {
    IEnumerator RegionChecks(){
        var original=state;
        var saved=(yaw,pitch,holstered,held,markerName,marker);
        var motion=(speed,slide,steer,yawKick,recoil,bodyLean,bodyPitch,crashReady);
        var old=pos;
        Must(Region.Data.homes.Length==83&&Region.Data.homes.Select(h=>RoundToInt(h.yaw)).Distinct().Count()>40,"region / detached homes follow the bends");
        Must(Region.Data.plots.Length==67&&Region.Data.plots.Any(b=>b.kind==0&&b.h>80),"region / new tower blocks in both districts");
        Must(Region.Ground(1124,66)>45&&Region.Ground(132,-538)>38&&Region.Ground(720,64)<.1f,"region / two ridges and level city");
        Must(Region.RoadAt(600,0)&&Region.RoadAt(720,380)&&!Region.RoadAt(760,372),"region / texture coordinates agree with street centres");
        foreach(var district in new[]{V(720,0,0),V(0,0,416),V(720,0,360)}){
            int paths=0,blocked=0;
            for(int t=0;t<45;t+=3){
                city.Crowd(district,504+t);
                Physics.SyncTransforms();
                foreach(var person in city.people){
                    if(!person.gameObject.activeInHierarchy||(person.position-district).sqrMagnitude>10000||Abs(person.position.y-.115f)>.001f)continue;
                    paths++;
                    if(Physics.CheckCapsule(person.position+Vector3.up*.39f,person.position+Vector3.up*1.44f,.24f,Solid,QueryTriggerInteraction.Ignore))blocked++;
                }
            }
            Must(paths>20&&blocked==0,"region / "+paths+" pedestrian samples at "+district+" overlaps "+blocked);
        }
        var route=RegionNavigation.Path(Spawn,YardSites[2]);
        Must(route!=null&&route.Count>1&&route[0].x<60&&route.Last().x>=716&&
            route.All(p=>!Region.Void(p.x,p.z)),"region / Old Town to night market via bridge");
        foreach(var p in new[]{V(1124,0,66),V(132,0,-538),V(1010,0,0),V(285,0,106),V(-214,0,-421)}){
            var surface=Region.OnLand(p);
            Must(Physics.RaycastAll(surface+Vector3.up*1.1f,Vector3.down,2).Any(r=>city.Land(r.collider)&&Abs(r.point.y-surface.y)<.01f),"region / physics matches hillside "+p);
        }
        state=Fresh();
        var legacy=Region.Data.homes.First(h=>h.x<404&&h.z>0);
        state.truck=Region.OnLand(V(legacy.x,0,legacy.z));
        city.PlacePickup(state.truck,Heading);Physics.SyncTransforms();
        RecoverOldParking();
        Must(Region.RoadAt(state.truck.x,state.truck.z)&&ClearTruck(state.truck,Heading)&&
            Vector3.Distance(state.truck,V(legacy.x,0,legacy.z))<100,"region / old parking inside a new home moves to a nearby street");
        int samples=0,problems=0;
        var colliders=new Collider[20];
        foreach(var rd in Region.Data.roads)for(int j=1;j<rd.points.Length;j++){
            var a=rd.points[j-1].At;
            var b=rd.points[j].At;
            float length=Vector3.Distance(a,b);
            for(float q=0;q<length;q+=3){
                var p=Region.OnLand(Vector3.Lerp(a,b,q/length));
                int n=Physics.OverlapBoxNonAlloc(p+Vector3.up*1.25f,V(1.16f,.61f,1.16f),colliders,Quaternion.identity,Solid,QueryTriggerInteraction.Ignore);
                samples++;
                for(int i=0;i<n;i++){
                    var hit=colliders[i];
                    if(!Obstacle(hit)||TrafficSurface(hit.transform))continue;
                    if(problems++<12)Debug.Log("ROAD OBSTRUCTION "+p+" "+hit.name);
                }
            }
        }
        Must(problems==0,"region / centre clearance at "+samples+" road samples, conflicts "+problems);
        state.hour=15.15f;LightWorld();UpdateSales(true);
        crashReady=float.PositiveInfinity;
        foreach(int z in Region.Crossings){
            speed=slide=steer=yawKick=recoil=0;
            state.truck=V(399,Region.Ground(399,z),z);state.heading=270;
            city.PlacePickup(state.truck,Heading);Physics.SyncTransforms();
            for(int i=0;i<580;i++)Simulate(1f/60,Vector3.forward);
            Must(state.truck.x>560&&Abs(state.truck.z-z)<.7f&&Abs(state.truck.y-Region.Ground(state.truck.x,state.truck.z))<.35f,
                "region / pickup crosses "+z+" reaches "+state.truck);
        }
        var high=Region.OnLand(V(1110,0,66));
        state.truck=high;state.heading=0;
        city.PlacePickup(high,Heading);Physics.SyncTransforms();
        var exit=ExitPoint();
        Must(exit.x>1090&&Abs(exit.y-Region.Ground(exit.x,exit.z))<.01f,"region / exit at ridge height");
        Must(FindTowSpot(out var tow,out _)&&tow.x>1000&&Region.RoadAt(tow.x,tow.z)&&tow.y>26,"region / recover on a hillside road");
        var restored=JsonUtility.FromJson<TownState>(JsonUtility.ToJson(state));
        Must(restored.truck==high,"region / save above 40 m");
        speed=slide=steer=yawKick=recoil=0;
        for(int i=0;i<95;i++)Simulate(1f/60,Vector3.forward);
        Must(state.truck.z<high.z-5&&Abs(state.truck.y-Region.Ground(state.truck.x,state.truck.z))<.25f,"region / driving on a grade");
        notice="";prompt=null;markerName="";holstered=true;
        void View(Vector3 at,Vector3 focus){
            Teleport(at);
            var view=Quaternion.LookRotation(focus-pos-Vector3.up*1.59f).eulerAngles;
            yaw=view.y;pitch=DeltaAngle(0,view.x);
            city.Crowd(pos,501);Look();Physics.SyncTransforms();
        }
        View(V(401,65,21),V(300,0,113));yield return Shot("oak-bend");
        View(Region.OnLand(V(320,0,43)),V(319,4,100));yield return Shot("oak-road");
        View(Region.OnLand(V(132,0,-543)),V(230,33,-562));yield return Shot("pass-road");
        View(V(418,3,-2),V(600,9,0));yield return Shot("bridge");
        View(V(1010,81,158),V(1110,38,38));yield return Shot("ridge");
        View(V(20,88,-428),V(145,32,-535));yield return Shot("timber");
        View(V(715,.11f,6),V(733,13,115));yield return Shot("glass");
        View(V(-13,62,342),V(92,27,474));yield return Shot("northbank");
        View(Region.OnLand(V(1129,0,51)),V(970,-4,120));yield return Shot("lookout");
        Track(YardNames[2],YardSites[2]);ScreenPage("map");yield return Shot("route-east");ScreenPage("");
        state=original;(yaw,pitch,holstered,held,markerName,marker)=saved;
        (speed,slide,steer,yawKick,recoil,bodyLean,bodyPitch,crashReady)=motion;
        city.PlacePickup(state.truck,Heading);
        Teleport(old-Vector3.up*.12f);Look();LightWorld();UpdateSales(true);
    }
}
