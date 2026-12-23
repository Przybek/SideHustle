using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

// If you can see it and bump into it, it is solid. Builders only mark the big shapes, this pass runs once over the
// finished town, looks at everything else that stands in a person's way and gives it a box, unless a neighbour
// already covers it. Things you step over and things above your head stay out of it.
sealed partial class StreetMesh {
    public struct Loose{public Transform t;public Vector3 at,size;public Quaternion turn;}
    public static readonly List<Loose> loose=new List<Loose>();
    public static bool keep;                                 // playtest: leave the meshes readable, SolidChecks looks at them
    void Note(Vector3 p,Vector3 size,Quaternion q){
        float big=Max(size.x,Max(size.y,size.z));if(big<.2f)return;
        if(framed){p=frame.MultiplyPoint3x4(p);q=turn*q;size*=frame.lossyScale.x;}
        var w=t.TransformPoint(p);
        if(w.y-big*.5f>Region.Ground(w.x,w.z)+4.6f)return;    // upstairs
        loose.Add(new Loose{t=t,at=p,size=size,turn=q});
    }
}
public partial class Scenery {
    public int hardened;
    readonly Dictionary<Collider,bool> scrap=new Dictionary<Collider,bool>();
    // How high the floor under a thing is. A crate on a table stands on the table.
    static float FloorUnder(Vector3 p,float bottom){
        float g=Region.Ground(p.x,p.z);
        return Physics.Raycast(V(p.x,bottom+.03f,p.z),Vector3.down,out var hit,3.2f,Solid,QueryTriggerInteraction.Ignore)?Max(hit.point.y,Min(g,bottom)):g;
    }
    static bool InTheWay(Vector3 at,Quaternion q,Vector3 size){
        float a=Min(size.x,Min(size.y,size.z)),c=Max(size.x,Max(size.y,size.z)),b=size.x+size.y+size.z-a-c;
        if(c<.24f)return false;
        Vector3 x=q*V(size.x*.5f,0,0),y=q*V(0,size.y*.5f,0),z=q*V(0,0,size.z*.5f);
        float tall=Abs(x.y)+Abs(y.y)+Abs(z.y),bottom=at.y-tall,top=at.y+tall;
        if(b<.05f&&!(tall>.24f&&b>.024f))return false;       // wires, chains, handles
        float floor=FloorUnder(at,bottom);
        if(top-floor<.31f||bottom-floor>1.84f)return false;
        // Five points on the thing, all at body height. Most of them already inside something solid: nothing to add.
        float reach=a<.14f?.11f:.02f;int hidden=0;
        Vector3 u=x,v=z;
        if(size.y>=b){v=y;u=size.x>size.z?x:z;}
        for(int i=0;i<5;i++){
            var p=at+(i==0?Vector3.zero:i<3?u*(i==1?.72f:-.72f):v*(i==3?.72f:-.72f));
            p.y=Clamp(p.y,Max(bottom,floor+.28f),Min(top,floor+1.86f));
            if(Physics.CheckSphere(p,reach,Solid,QueryTriggerInteraction.Ignore))hidden++;
        }
        return hidden<4;
    }
    void Harden(){
        Physics.SyncTransforms();
        var add=new List<System.Action>();
        foreach(var l in StreetMesh.loose){
            if(!l.t||!l.t.gameObject.activeInHierarchy)continue;
            var k=l;var q=l.t.rotation*l.turn;
            if(!InTheWay(l.t.TransformPoint(l.at),q,l.size*l.t.lossyScale.y))continue;
            add.Add(()=>{
                if(k.turn==Quaternion.identity){var b=k.t.gameObject.AddComponent<BoxCollider>();b.center=k.at;b.size=Abs3(k.size);return;}
                var h=new GameObject("Hull").transform;h.SetParent(k.t,false);h.localPosition=k.at;h.localRotation=k.turn;h.gameObject.AddComponent<BoxCollider>().size=Abs3(k.size);
            });
        }
        StreetMesh.loose.Clear();
        // Loose pieces and imported models.
        foreach(var f in root.GetComponentsInChildren<MeshFilter>(true)){
            var mesh=f.sharedMesh;
            if(mesh&&porches.TryGetValue(mesh.name,out var porch)&&!f.GetComponent<MeshCollider>()){f.gameObject.AddComponent<MeshCollider>().sharedMesh=porch;continue;}
            if(!mesh||f.GetComponent<Collider>()||!f.TryGetComponent<MeshRenderer>(out var r)||!r.enabled)continue;
            bool piece=mesh.name=="Facets"||mesh.name=="Cube"||mesh.name=="Sphere"||mesh.name=="Cylinder"||mesh.name=="Capsule"||mesh.name.StartsWith("Cube ")||mesh.name.StartsWith("Sphere ")||mesh.name.StartsWith("Cylinder ");
            if(!piece&&!streetModels.ContainsKey(mesh.name))continue;
            if(Moves(f.transform))continue;
            if(!piece)Verge(f.transform,mesh.name);
            var t=f.transform;var bounds=mesh.bounds;var size=Vector3.Scale(bounds.size,Abs3(t.lossyScale));
            if(!piece&&Max(size.x,Max(size.y,size.z))>5.5f)continue;             // houses and piers bring their own
            if(mesh.name=="Facets"){size.x*=.84f;size.z*=.84f;}
            bool on=f.gameObject.activeInHierarchy;
            if(on?!InTheWay(t.TransformPoint(bounds.center),t.rotation,size):Max(size.x,Max(size.y,size.z))<.4f||Min(size.x,Min(size.y,size.z))<.05f)continue;
            add.Add(()=>{var b=f.gameObject.AddComponent<BoxCollider>();b.center=bounds.center;b.size=mesh.name=="Facets"?Vector3.Scale(bounds.size,V(.84f,1,.84f)):bounds.size;});
        }
        foreach(var a in add)a();
        hardened=add.Count;Physics.SyncTransforms();
        Debug.Log("Town hardened, "+hardened+" more things you cannot walk through");
    }
    // Bushes and rocks that ended up on a country road wait on the verge instead. The saved layout is not touched.
    static void Verge(Transform t,string name){
        if(!name.StartsWith("Bush")&&!name.StartsWith("Rock")&&!name.StartsWith("Fern")&&!name.StartsWith("Plant"))return;
        var p=t.position;if(Region.Core(p.x,p.z)||!Region.Inside(p,8))return;
        bool Tarmac(float x,float z){for(int i=0;i<8;i++)if(Region.RoadAt(x+Cos(i*PI/4)*1.1f,z+Sin(i*PI/4)*1.1f))return true;return Region.RoadAt(x,z);}
        if(!Tarmac(p.x,p.z))return;
        for(float r=1;r<9;r+=.5f)for(int i=0;i<12;i++){
            float x=p.x+Cos(i*PI/6)*r,z=p.z+Sin(i*PI/6)*r;if(Tarmac(x,z))continue;
            t.position=V(x,p.y+Region.Ground(x,z)-Region.Ground(p.x,p.z),z);return;
        }
    }
    static Vector3 Abs3(Vector3 v)=>V(Abs(v.x),Abs(v.y),Abs(v.z));
    // Whatever drives, breathes or floats looks after itself.
    bool Moves(Transform t){
        for(;t&&t!=root;t=t.parent)if(t==pickup||t==sea||t.GetComponent<Resident>()||t.GetComponent<Rigidbody>()||t.name=="Moving box")return t.name!="Moving box";
        return false;
    }
}
