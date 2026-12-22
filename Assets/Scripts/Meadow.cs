using UnityEngine;
using System.Collections.Generic;
using static Scenery;
using static UnityEngine.Mathf;

// Real blades on every meadow and lawn. A pool of 8 m chunks follows the one camera of this machine. A chunk is a plain mesh:
// one triangle per blade, ground height and growth read once from the colliders when the chunk is placed.
// No geometry stage, no instancing, no shadow casting. The shader fades the blades into the ground at the rim.
public sealed class Meadow {
    public static bool enabled=true;
    public const float Cell=8,Reach=44;
    const int Blades=4000,Shapes=5,Nodes=9,Ring=6;
    static readonly int Solid=Scenery.Solid;
    sealed class Chunk{public GameObject o;public Mesh mesh;public MeshRenderer r;public Vector2Int key;public bool used;public int level,filled;public bool waiting;}
    readonly Dictionary<Vector2Int,Chunk> live=new Dictionary<Vector2Int,Chunk>();
    readonly Stack<Chunk> spare=new Stack<Chunk>();
    readonly Transform root;readonly Material mat;
    readonly System.Func<float,float,Color> tint;
    readonly System.Func<float,float,RaycastHit,Vector2> growth; // x how much of the ground is covered, y how tall it stands
    // One blade: where it stands in the chunk, which way it leans, how tall and wide it is, and its place in the density order.
    struct Blade{public float x,z,dx,dz,sx,sz,tall,wide,rank;}
    readonly Blade[][] shapes=new Blade[Shapes][];
    static readonly Vector3[] v=new Vector3[Blades*3],n=new Vector3[Blades*3];
    static readonly Color32[] c=new Color32[Blades*3];
    static readonly Vector2[] uv=new Vector2[Blades*3];
    readonly float[] high=new float[Nodes*Nodes],grown=new float[Nodes*Nodes],height=new float[Nodes*Nodes];
    readonly Color[] tone=new Color[Nodes*Nodes];
    readonly int[] index=new int[Blades*3];
    Vector2Int centre=new Vector2Int(int.MinValue,0);
    readonly List<Vector2Int> queue=new List<Vector2Int>();
    readonly List<Vector2Int> gone=new List<Vector2Int>();
    public int Count=>live.Count;
    public Meadow(Transform parent,System.Func<float,float,Color> tint,System.Func<float,float,RaycastHit,Vector2> growth){
        this.tint=tint;this.growth=growth;
        root=new GameObject("Meadow").transform;root.SetParent(parent,false);
        mat=new Material(Resources.Load<Shader>("Meadow")){name="Meadow"};
        for(int i=0;i<index.Length;i++)index[i]=i;
        var rng=new System.Random(77);float R()=>(float)rng.NextDouble();
        for(int s=0;s<Shapes;s++){
            var set=shapes[s]=new Blade[Blades];
            // Blades stand in tufts of five. The order is mixed so that a shorter draw thins the whole chunk evenly.
            for(int i=0;i<Blades;i+=5){
                float x=R()*Cell,z=R()*Cell,big=.7f+.6f*R();
                for(int j=0;j<5;j++){
                    float a=(j+R())*1.2566f,b=a+(R()-.5f)*1.6f,r=.02f+.075f*R();
                    set[i+j]=new Blade{x=x+Cos(a)*r,z=z+Sin(a)*r,dx=Cos(a)*(.15f+.45f*R()),dz=Sin(a)*(.15f+.45f*R()),sx=-Sin(b),sz=Cos(b),tall=big*(.7f+.55f*R()),wide=.8f+.5f*R(),rank=R()};
                }
            }
        }
    }
    // Call once a frame with the position of the camera. now builds every missing chunk at once, for stills and after a jump.
    public void Follow(Vector3 eye,bool now=false){
        var at=new Vector2Int(FloorToInt(eye.x/Cell),FloorToInt(eye.z/Cell));
        if(at!=centre){
            centre=at;gone.Clear();queue.Clear();
            foreach(var q in live.Values)q.waiting=false;
            foreach(var k in live.Keys)if((k-at).sqrMagnitude>(Ring+1)*(Ring+1))gone.Add(k);
            foreach(var k in gone){var q=live[k];live.Remove(k);q.o.SetActive(false);spare.Push(q);}
            for(int j=-Ring;j<=Ring;j++)for(int i=-Ring;i<=Ring;i++){
                var k=new Vector2Int(at.x+i,at.y+j);
                if(i*i+j*j<=Ring*Ring&&!live.ContainsKey(k))queue.Add(k);
            }
            // Nearest last, because the list is worked off from its end.
            queue.Sort((a,b)=>(b-at).sqrMagnitude.CompareTo((a-at).sqrMagnitude));
        }
        // Chunks that came closer need more blades than they were filled with. waiting keeps each of them in the queue once.
        foreach(var q in live.Values){
            if(!q.used)continue;
            int level=Level(q.key,eye);
            if(Share(level)>q.filled){if(!q.waiting){q.waiting=true;queue.Add(q.key);}continue;}
            if(level==q.level)continue;
            q.level=level;q.mesh.SetIndices(index,0,Share(level)*3,MeshTopology.Triangles,0,false);
        }
        int work=now?999:queue.Count>30?4:2;
        while(work-->0&&queue.Count>0){var k=queue[queue.Count-1];queue.RemoveAt(queue.Count-1);Plant(k,eye);}
    }
    static int Level(Vector2Int key,Vector3 eye){
        float a=(key.x+.5f)*Cell-eye.x,b=(key.y+.5f)*Cell-eye.z,d=a*a+b*b;return d<14*14?0:d<27*27?1:2;
    }
    static float Hash(float x,float y){
        float a=x*.1031f,b=y*.103f,c=x*.0973f;a-=Floor(a);b-=Floor(b);c-=Floor(c);
        float d=a*(b+33.33f)+b*(c+33.33f)+c*(a+33.33f);a+=d;b+=d;c+=d;float r=(a+b)*c;return r-Floor(r);
    }
    static float Soft(float x,float y){
        float i=Floor(x),j=Floor(y),u=x-i,w=y-j;u=u*u*(3-2*u);w=w*w*(3-2*w);
        return Lerp(Lerp(Hash(i,j),Hash(i+1,j),u),Lerp(Hash(i,j+1),Hash(i+1,j+1),u),w);
    }
    // What the ground shader paints under the blade, in the same squared colour space.
    static Color Soil(float x,float z,Color t,out float bare){
        float s=.6f+.46f*(Soft(x*.9f,z*.9f)*.6f+.2f);float r=t.r*t.r*s,g=t.g*t.g*s,b=t.b*t.b*s;
        float dry=SmoothStep(0,1,InverseLerp(.58f,.9f,Soft(x*.11f+3,z*.11f+3)))*.5f;
        r=Lerp(r,.15f,dry);g=Lerp(g,.135f,dry);b=Lerp(b,.062f,dry);
        float damp=SmoothStep(0,1,InverseLerp(.5f,.74f,Soft(x*.17f+61,z*.17f+61)*.7f+Soft(x*.83f+29,z*.83f+29)*.3f))*.85f;
        r*=Lerp(1,.55f,damp);g*=Lerp(1,.74f,damp);b*=Lerp(1,.55f,damp);
        bare=SmoothStep(0,1,InverseLerp(.69f,.8f,Soft(x*.23f+17,z*.23f+17)*.75f+Soft(x*1.3f+5,z*1.3f+5)*.3f));
        return new Color(Sqrt(r),Sqrt(g),Sqrt(b),1);
    }
    // Blades drawn per chunk at each distance. The feet widen in the shader to make up for it.
    static int Share(int level)=>level==0?Blades:level==1?Blades*9/20:Blades/5;
    public void Clear(){foreach(var q in live.Values){q.o.SetActive(false);spare.Push(q);}live.Clear();centre=new Vector2Int(int.MinValue,0);}
    void Plant(Vector2Int key,Vector3 eye){
        int level=Level(key,eye),count=Share(level);
        float x0=key.x*Cell,z0=key.y*Cell,top=-999,low=999;bool any=false;
        for(int j=0;j<Nodes;j++)for(int i=0;i<Nodes;i++){
            int k=i+j*Nodes;float x=x0+i,z=z0+j,y=Region.Ground(x,z);
            high[k]=y;grown[k]=0;height[k]=1;tone[k]=Soil(x,z,tint(x,z),out float bare);
            // Whatever a ray from head height meets first decides: soil grows grass, a floor, a wall, a car or a trunk does not.
            if(Physics.Raycast(new Vector3(x,y+2.4f,z),Vector3.down,out var hit,3.2f,Solid,QueryTriggerInteraction.Ignore)&&hit.normal.y>.72f){
                var a=growth(x,z,hit);if(a.x<=0)continue;
                high[k]=hit.point.y;grown[k]=a.x*(1-bare);height[k]=a.y;any|=grown[k]>.05f;
            }
        }
        if(!live.TryGetValue(key,out var q)){
            if(spare.Count>0)q=spare.Pop();
            else{
                q=new Chunk{o=new GameObject("Grass"),mesh=new Mesh{name="Grass"}};q.mesh.MarkDynamic();
                q.o.layer=2;q.o.transform.SetParent(root,false);q.o.AddComponent<MeshFilter>().sharedMesh=q.mesh;
                q.r=q.o.AddComponent<MeshRenderer>();q.r.sharedMaterial=mat;q.r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
                q.r.lightProbeUsage=UnityEngine.Rendering.LightProbeUsage.Off;q.r.reflectionProbeUsage=UnityEngine.Rendering.ReflectionProbeUsage.Off;
            }
            live[key]=q;
        }
        q.key=key;q.used=any;q.level=-1;q.filled=0;q.waiting=false;q.o.SetActive(any);
        if(!any)return;
        int pick=Abs(key.x*7+key.y*13),turn=Abs(key.x*3+key.y*5)&3;var set=shapes[pick%Shapes];
        for(int i=0;i<count;i++){
            var b=set[i];float x=b.x,z=b.z,dx=b.dx,dz=b.dz,sx=b.sx,sz=b.sz;
            if((turn&1)!=0){float t=x;x=Cell-z;z=t;t=dx;dx=-dz;dz=t;t=sx;sx=-sz;sz=t;}
            if((turn&2)!=0){x=Cell-x;z=Cell-z;dx=-dx;dz=-dz;sx=-sx;sz=-sz;}
            x=Clamp(x,0,Cell-.001f);z=Clamp(z,0,Cell-.001f);
            int a=(int)x,e=(int)z,k=a+e*Nodes;float fx=x-a,fz=z-e;
            // The same diagonal the ground sheets are cut along, so blades neither float nor drown.
            float y=fx+fz<=1?high[k]*(1-fx-fz)+high[k+1]*fx+high[k+Nodes]*fz:high[k+Nodes+1]*(fx+fz-1)+high[k+Nodes]*(1-fx)+high[k+1]*(1-fz);
            float g=(grown[k]*(1-fx)+grown[k+1]*fx)*(1-fz)+(grown[k+Nodes]*(1-fx)+grown[k+Nodes+1]*fx)*fz;
            var foot=new Vector3(x0+x,y-.012f,z0+z);
            float size=g<=b.rank*.85f+.04f?0:height[k]*Lerp(.6f,1,g);
            float tall=.235f*b.tall*size,wide=size>0?.034f*b.wide:0;
            Color32 col=Color.Lerp(Color.Lerp(tone[k],tone[k+1],fx),Color.Lerp(tone[k+Nodes],tone[k+Nodes+1],fx),fz);int o=i*3;
            v[o]=v[o+1]=v[o+2]=foot;
            n[o]=new Vector3(-sx*wide,0,-sz*wide);n[o+1]=new Vector3(sx*wide,0,sz*wide);n[o+2]=new Vector3(dx*tall,tall,dz*tall);
            c[o]=c[o+1]=c[o+2]=col;
            uv[o]=uv[o+1]=new Vector2(0,b.rank);uv[o+2]=new Vector2(1,b.rank);
            if(y>top)top=y;if(y<low)low=y;
        }
        q.mesh.Clear(false);
        int m=count*3;q.mesh.SetVertices(v,0,m);q.mesh.SetNormals(n,0,m);q.mesh.SetColors(c,0,m);q.mesh.SetUVs(0,uv,0,m);
        q.mesh.SetIndices(index,0,m,MeshTopology.Triangles,0,false);q.level=level;q.filled=count;
        q.mesh.bounds=new Bounds(new Vector3(x0+Cell*.5f,(top+low)*.5f+.3f,z0+Cell*.5f),new Vector3(Cell+1.5f,top-low+1.6f,Cell+1.5f));
    }
}
