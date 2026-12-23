using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static Scenery;
using static TownState;
using static UnityEngine.Mathf;

// Can anybody walk through something they can see? Every visible triangle at body height in the built town is
// compared with the colliders, then a person is pushed at walls, shelves and furniture and measured.
public partial class Harbor {
    IEnumerator SolidChecks(){
        CoreStage();ScreenPage("");state.deeds=3;city.RefreshHome(state);hush=true;yield return null;Physics.SyncTransforms();
        Must(city.hardened>200,"solid / the pass found "+city.hardened+" things to harden");
        // ----- visible, but not solid -----
        var spots=new Dictionary<(int,int),(int n,int bad,string who,Vector3 at)>();long all=0,open=0;float began=Time.realtimeSinceStartup;
        foreach(var f in city.root.GetComponentsInChildren<MeshFilter>()){
            var mesh=f.sharedMesh;var r=f.GetComponent<MeshRenderer>();
            if(!mesh||!r||!r.enabled||!mesh.isReadable||city.Moving(f.transform)||r.bounds.size.y<.25f)continue;
            string label=mesh.name+"@"+(f.transform.parent?f.transform.parent.name:"")+"/"+f.name;
            if(Passable(label))continue;
            var v=mesh.vertices;var tr=mesh.triangles;var m=f.transform.localToWorldMatrix;
            for(int i=0;i<v.Length;i++)v[i]=m.MultiplyPoint3x4(v[i]);
            int stride=Max(1,tr.Length/3/60000);
            for(int i=0;i+2<tr.Length;i+=3*stride){
                Vector3 a=v[tr[i]],b=v[tr[i+1]],c=v[tr[i+2]],p=(a+b+c)/3;
                float g=Region.Ground(p.x,p.z);if(p.y-g>2.1f||p.y-g<.4f)continue;
                var n=Vector3.Cross(b-a,c-a);if(n.magnitude<.03f||Abs(n.y)>n.magnitude*.6f)continue;
                all++;
                if(Physics.CheckSphere(p,.12f,Scenery.Solid,QueryTriggerInteraction.Ignore))continue;
                float floor=FloorBelow(p);if(p.y-floor<.36f||p.y-floor>1.8f)continue;
                open++;var key=(FloorToInt(p.x/3),FloorToInt(p.z/3));spots.TryGetValue(key,out var s);
                spots[key]=(s.n+1,s.bad+1,label,p);
            }
            if(Time.realtimeSinceStartup-began>.4f){began=Time.realtimeSinceStartup;yield return null;}
        }
        foreach(var g in spots.Values.GroupBy(s=>s.who).OrderByDescending(g=>g.Sum(s=>s.bad)).Take(45))
            Debug.Log("OPEN "+g.Sum(s=>s.bad)+" in "+g.Count()+" places  "+g.Key+"  "+string.Join(" ",g.OrderByDescending(s=>s.bad).Take(4).Select(s=>s.at.ToString("F1"))));
        Must(all>0&&open<all*.02f,"solid / "+open+" of "+all+" upright faces at body height have nothing behind them, "+(100f*open/Max(1,all)).ToString("F1")+"%");
        // ----- the places people use stay reachable -----
        foreach(var (name,at) in Reach()){
            bool free=false;
            for(int i=0;i<24&&!free;i++){
                var p=at+Quaternion.Euler(0,i*45,0)*Vector3.forward*(i==0?0:.8f+i/8*.55f);p.y=Region.Ground(p.x,p.z);
                float y=FloorBelow(p+Vector3.up*1.2f);p.y=y-p.y<.6f?y:p.y;
                free=!Physics.CheckCapsule(p+Vector3.up*.45f,p+Vector3.up*1.45f,.3f,Scenery.Solid,QueryTriggerInteraction.Ignore);
            }
            Must(free,"solid / room to stand at "+name);
        }
        // ----- nobody sticks into a wall -----
        third=true;
        foreach(var (name,start,dir) in new[]{
            ("shelves",WarehouseShelf+V(1.5f,.2f,1.6f),Vector3.back),("warehouse wall",Warehouse+V(5.6f,.2f,-1),Vector3.right),("warehouse corner",Warehouse+V(5.4f,.2f,3.2f),V(.7f,0,.7f)),
            ("house wall",House+V(-1.8f,Region.Ground(House.x,House.z)+.2f,2.2f),V(.3f,0,1)),("kitchen",House+V(3.4f,Region.Ground(House.x,House.z)+.2f,1),Vector3.right),("pawn shop wall",Pawn+V(-3.6f,.2f,-1.6f),Vector3.forward)}){
            Teleport(start);yaw=Atan2(dir.x,dir.z)*Rad2Deg;pitch=0;walkVelocity=Vector3.zero;float deepest=0;string part="";
            float t=0;
            while(t<1.7f){
                float dt=Time.deltaTime;t+=dt;
                var want=t<1.1f?dir.normalized*(t<.6f?WalkPace:SprintPace):Vector3.zero;walkVelocity=Approach(walkVelocity,want,body.isGrounded,dt);
                body.Move((walkVelocity+Vector3.down*3)*dt);CoreTick(dt);Look();
                var c=pos-dir.normalized*2.1f+Vector3.Cross(Vector3.up,dir).normalized*1.5f+Vector3.up*1.7f;cam.transform.SetPositionAndRotation(c,Quaternion.LookRotation(pos+Vector3.up*1.1f-c));
                yield return new WaitForEndOfFrame();
                if(!self||selfDown||t<.3f)continue;
                foreach(var (j,rad,what) in new[]{(6,.16f,"head"),(4,.14f,"chest"),(1,.12f,"hips"),(10,.03f,"left hand"),(14,.03f,"right hand")}){
                    float d=self.Sunk(j,rad);if(d>deepest){deepest=d;part=what;}
                }
                if(t>1f&&t-dt<=1f){notice="";yield return Shot("solid_"+name.Replace(" ","_"));}
            }
            Must(deepest<.05f,"solid / "+name+": deepest part "+(deepest*100).ToString("F0")+" cm inside "+part);
            yield return Until(()=>!selfDown,6);
        }
        third=false;state.deeds=0;city.RefreshHome(state);hush=false;
        Must(Physics.CheckCapsule(Warehouse+V(-.8f,.6f,5.5f),Warehouse+V(-.8f,1.5f,5.5f),.3f,Scenery.Solid)&&Physics.CheckCapsule(House+V(-.4f,Region.Ground(House.x,House.z)+.7f,4.4f),House+V(-.4f,Region.Ground(House.x,House.z)+1.5f,4.4f),.3f,Scenery.Solid),"solid / unsold buildings are shut");
        Debug.Log("DONE SOLID");
    }
    static float FloorBelow(Vector3 p)=>Physics.Raycast(p,Vector3.down,out var hit,3,Scenery.Solid,QueryTriggerInteraction.Ignore)?hit.point.y:Region.Ground(p.x,p.z);
    // Leaves, grass, cloth, water and lights are meant to be walked through.
    static bool Passable(string s){
        s=s.ToLowerInvariant();
        foreach(var w in new[]{"fern","bush","grass","flower","leaf","leaves","foliage","lawn","meadow","reed","water","river","sea","sky","cloud","glow","smoke","shadow","boat","canoa","barco","boia","garca","plant","clover","mushroom","hedge","petal","grove"})if(s.Contains(w))return true;
        return false;
    }
    IEnumerable<(string,Vector3)> Reach(){
        yield return ("spawn",Spawn);yield return ("the pawn shop",Pawn);yield return ("the house bed",HouseBed);yield return ("the shelves",WarehouseShelf+V(0,0,1.4f));yield return ("the poacher",Poacher+V(0,0,1.5f));yield return ("the bed",Bed);yield return ("the packing table",PackTable);
        for(int i=0;i<Vendors.Length;i++)yield return ("vending machine "+i,Vendors[i].at+Quaternion.Euler(0,Vendors[i].yaw,0)*V(0,0,1));
        for(int i=0;i<Pumps.Length;i++)yield return ("pump "+i,Pumps[i]);
        for(int i=0;i<Ventures.Length;i++)yield return (Ventures[i].name,Ventures[i].at);
        for(int i=0;i<Addresses.Length;i++)yield return (Addresses[i].name,Addresses[i].at);
        for(int i=0;i<Bins.Length;i++)yield return (BinNames[i],Bins[i]);
        for(int i=0;i<Desks.Length;i++)yield return (StoreNames[i],Desks[i]);
        for(int i=0;i<NeighborSites.Length;i++)yield return ("neighbour "+i,NeighborSites[i]);
    }
}
public partial class Scenery {
    public bool Moving(Transform t)=>Moves(t);
}
public sealed partial class Resident {
    // How far a joint is inside something solid, for the playtest.
    public float Sunk(int joint,float r){
        var p=rig[joint].position+(joint==6?rig[6].up*.12f*transform.lossyScale.y:Vector3.zero);var q=p;ClearWorld(ref q,r*transform.lossyScale.y);return (q-p).magnitude;
    }
}
