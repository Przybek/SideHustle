using UnityEngine;
using System.Collections.Generic;
using static Scenery;
using static UnityEngine.Mathf;

// Planting. Everything is collected per 40 m cell while the world is built, then turned into shared-mesh objects with
// one light merged mesh per cell for the distance. Undergrowth only draws close to the camera.
public partial class Scenery {
    public Flora flora;
    public int treeCount,plantCount;
    sealed class Grove{public readonly List<Sprout> trees=new List<Sprout>(),low=new List<Sprout>();}
    struct Sprout{public Flora.Shape shape;public Vector3 at,scale;public Quaternion turn;}
    readonly Dictionary<Vector2Int,Grove> groves=new Dictionary<Vector2Int,Grove>();
    const float groveCell=40,nearTrees=85,nearPlants=46;
    void Grow(Flora.Shape shape,Vector3 at,float yaw,Vector3 scale,bool low=false,float lean=0){
        var key=new Vector2Int(FloorToInt(at.x/groveCell),FloorToInt(at.z/groveCell));
        if(!groves.TryGetValue(key,out var g))groves[key]=g=new Grove();
        (low?g.low:g.trees).Add(new Sprout{shape=shape,at=at,scale=scale,turn=Quaternion.Euler(lean,yaw,0)});
        if(low)plantCount++;else treeCount++;
    }
    static bool Parkland(float x,float z)=>InPark(x,z,40,96)||InPark(x,z,-120,-32)||InPark(x,z,120,-160)||InPark(x,z,-200,224);
    static bool InPark(float x,float z,float a,float b)=>Abs(x-a)<34&&Abs(z-b)<26;
    // A tree of the given height. In a street its crown is kept narrow enough to clear the houses.
    void PlantTree(float x,float y,float z,float height,bool conifer,bool woods,float widest=9){
        float roll=Rnd(x,z,1);
        var kind=Flora.Pick(roll,woods,conifer);if(!woods&&!conifer&&widest<4&&kind==Flora.Kind.Oak)kind=Flora.Kind.Maple;
        var shape=flora.Tree(kind,FloorToInt(Rnd(x,z,2)*60));
        if(kind==Flora.Kind.Birch)height*=.86f;if(kind==Flora.Kind.Dead)height*=.72f;
        float s=height/shape.mesh.bounds.max.y,w=Min(s*(.92f+.2f*Rnd(x,z,3)),widest/Max(shape.mesh.bounds.extents.x,shape.mesh.bounds.extents.z));
        Grow(shape,V(x,y,z),Rnd(x,z,4)*360,V(w,s,w));
    }
    // The authored trees keep their place, turn, size and trunk collider. Only the model changes.
    void DressAuthored(PinebayLayout.Placement item,GameObject spawned){
        if(DressCar(item,spawned))return;
        string key=item.prefab.name;
        bool pine=key.StartsWith("Pine_"),leafy=key.StartsWith("CommonTree_");
        if(!pine&&!leafy)return;
        foreach(var r in spawned.GetComponentsInChildren<MeshRenderer>())r.enabled=false;
        var p=spawned.transform.position;bool woods=p.z< -190,park=Parkland(p.x,p.z);
        PlantTree(p.x,p.y-.05f,p.z,item.scale*(pine?key=="Pine_2"?7.1f:9.2f:7.2f),pine,woods,woods||park?9:2.85f);
    }
    void Bush(float x,float z,float size,float y=float.NaN)=>Grow(flora.bushes[FloorToInt(Rnd(x,z,5)*4)],V(x,float.IsNaN(y)?Region.Ground(x,z)-.06f:y,z),Rnd(x,z,6)*360,Vector3.one*size,true);
    void Undergrowth(float x,float z,float size,int kind=-1,float y=float.NaN){
        float roll=Rnd(x,z,7);
        var set=kind==0||kind<0&&roll<.62f?flora.grass:kind==1||kind<0&&roll<.84f?flora.ferns:kind==2||kind<0&&roll<.95f?flora.bushes:flora.logs;
        if(float.IsNaN(y))y=Region.Ground(x,z)-.03f;
        Grow(set[FloorToInt(Rnd(x,z,8)*set.Length)],V(x,y,z),Rnd(x,z,9)*360,Vector3.one*size*(set==flora.bushes?.8f:1),true);
    }
    // Ground cover for one 80 m square of open country. Thick under trees, thin on pasture.
    void Undergrow(int x,int z){
        for(int j=0;j<46;j++){
            float a=x+80*Rnd(x+j*3.1f,z,11),b=z+80*Rnd(x,z+j*2.7f,12);
            if(Region.Core(a,b))continue;
            bool woods=b< -190||a>940||b>561;
            if(!woods&&j%3!=0)continue;
            if(!Region.OpenGround(a,b,1.4f))continue;
            Undergrowth(a,b,.8f+.7f*Rnd(a,b,13),woods||j%2==0?-1:0);
        }
    }
    void FinishGroves(){
        var home=Group("Groves",Vector3.zero);
        float bias=QualitySettings.lodBias;
        var v=new List<Vector3>();var n=new List<Vector3>();var c=new List<Color32>();var uv=new List<Vector2>();var ix=new List<int>();
        foreach(var pair in groves){
            var centre=V((pair.Key.x+.5f)*groveCell,0,(pair.Key.y+.5f)*groveCell);
            var g=pair.Value;if(g.trees.Count>0)centre.y=g.trees[0].at.y+3;else centre.y=g.low[0].at.y;
            var t=Group("Grove "+pair.Key.x+" / "+pair.Key.y,centre,0,home);
            Renderer Put(Sprout s){
                var o=new GameObject(s.shape.mesh.name);var q=o.transform;q.SetParent(t,false);
                q.localPosition=s.at-centre;q.localRotation=s.turn;q.localScale=s.scale;
                o.AddComponent<MeshFilter>().sharedMesh=s.shape.mesh;
                var r=o.AddComponent<MeshRenderer>();r.sharedMaterial=townMat;return r;
            }
            var tall=new List<Renderer>();foreach(var s in g.trees)tall.Add(Put(s));
            var all=new List<Renderer>(tall);
            foreach(var s in g.low){var r=Put(s);r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;all.Add(r);}
            var far=new Renderer[0];
            if(g.trees.Count>0){
                v.Clear();n.Clear();c.Clear();uv.Clear();ix.Clear();
                foreach(var s in g.trees){
                    int o=v.Count;var f=Matrix4x4.TRS(s.at-centre,s.turn,s.scale);
                    for(int i=0;i<s.shape.v.Length;i++){v.Add(f.MultiplyPoint3x4(s.shape.v[i]));n.Add(s.turn*s.shape.n[i]);}
                    c.AddRange(s.shape.c);uv.AddRange(s.shape.uv);
                    foreach(int i in s.shape.ix)ix.Add(o+i);
                }
                var mesh=new Mesh{name="Far trees"};mesh.SetVertices(v);mesh.SetNormals(n);mesh.SetColors(c);mesh.SetUVs(0,uv);mesh.SetTriangles(ix,0);mesh.UploadMeshData(true);
                var o2=Group("Far trees",Vector3.zero,0,t).gameObject;o2.AddComponent<MeshFilter>().sharedMesh=mesh;
                var r=o2.AddComponent<MeshRenderer>();r.sharedMaterial=townMat;r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;far=new Renderer[]{r};
            }
            var lod=t.gameObject.AddComponent<LODGroup>();
            const float size=20;float At(float d)=>Min(.98f,size*bias/(1.4f*d));
            lod.SetLODs(new[]{new LOD(At(nearPlants),all.ToArray()),new LOD(At(nearTrees),tall.ToArray()),new LOD(.0002f,far)});
            lod.localReferencePoint=Vector3.zero;lod.size=size;
        }
        groves.Clear();
    }
}
