using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using static Scenery;
using static TownState;
using static UnityEngine.Mathf;
using Random=UnityEngine.Random;

public static class Borough {
    public static string Area(Vector3 p){
        if(p.x>890)return "Crown Hill";
        if(p.x>530)return p.z< -260?"Cedar Run":Names.East;
        if(p.x>426)return "Channel";
        if(p.z>340)return "Northbank";
        if(p.z< -340)return "Timber Pass";
        if(p.z < -192)return "Pine Woods";
        if(p.x < -240)return "West Docks";
        if(p.x > 240)return "Oak Heights";
        if(p.z>=64)return "Downtown";
        if(p.z< -64)return "South End";
        return "Old Town";
    }
}

// One mesh per city block, plus simple colliders only on solid objects.
sealed partial class StreetMesh {
    readonly List<Vector3> v=new List<Vector3>(), n=new List<Vector3>();
    readonly List<Vector2> uv=new List<Vector2>();
    readonly List<Color32> c=new List<Color32>();
    readonly List<int> ix=new List<int>();
    static Dictionary<string,Color32> swatch=new Dictionary<string,Color32>();
    Transform t;Material mat;
    // A movable origin, so a prop written once can be placed at any angle inside a merged block.
    Matrix4x4 frame=Matrix4x4.identity;bool framed;Quaternion turn=Quaternion.identity;
    public void Place(float x,float y,float z,float yaw=0,float pitch=0,float roll=0,float scale=1){
        turn=Quaternion.Euler(pitch,yaw,roll);frame=Matrix4x4.TRS(V(x,y,z),turn,Vector3.one*scale);framed=true;
    }
    public void Reset(){framed=false;frame=Matrix4x4.identity;turn=Quaternion.identity;}
    public bool Open=>t;public Transform Root=>t;
    public void Begin(Transform parent,Material material){t=parent;mat=material;Reset();}
    public void Finish(){
        if(v.Count==0)return;
        var mesh=new Mesh{name=t.name};
        if(v.Count>65534)mesh.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
        mesh.SetVertices(v);mesh.SetNormals(n);mesh.SetUVs(0,uv);mesh.SetColors(c);mesh.SetTriangles(ix,0);mesh.UploadMeshData(!keep);
        t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
        t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=mat;
        v.Clear();n.Clear();uv.Clear();c.Clear();ix.Clear();
    }
    public void Face(Vector3 a,Vector3 b,Vector3 d,Vector3 e,string color,int kind){
        if(!swatch.TryGetValue(color,out var tint))swatch[color]=tint=C(color);
        if(framed){a=frame.MultiplyPoint3x4(a);b=frame.MultiplyPoint3x4(b);d=frame.MultiplyPoint3x4(d);e=frame.MultiplyPoint3x4(e);}
        int i=v.Count;
        var normal=Vector3.Cross(b-a,d-a).normalized;
        v.Add(a);v.Add(b);v.Add(d);v.Add(e);
        for(int j=0;j<4;j++){c.Add(tint);n.Add(normal);uv.Add(new Vector2(kind,0));}
        ix.Add(i);ix.Add(i+1);ix.Add(i+2);ix.Add(i);ix.Add(i+2);ix.Add(i+3);
    }
    // Copies a finished light shape into this mesh.
    public void Stamp(Flora.Shape s,Vector3 p,float yaw,Vector3 size){
        int o=v.Count;var q=Quaternion.Euler(0,yaw,0);
        for(int i=0;i<s.v.Length;i++){v.Add(p+q*Vector3.Scale(s.v[i],size));n.Add(q*s.n[i]);}
        c.AddRange(s.c);uv.AddRange(s.uv);foreach(int i in s.ix)ix.Add(o+i);
    }
    public void Quad(Vector3 p,Vector3 u,Vector3 w,string col,int k=0){
        Face(p-u-w,p+u-w,p+u+w,p-u+w,col,k);
    }
    public void Panel(float x,float y,float z,float w,float h,int side,string col,int kind=0){
        Quad(V(x,y,z),Vector3.right*(side*w*.5f),Vector3.up*(h*.5f),col,kind);
    }
    public Vector3 At(Vector3 local)=>t.TransformPoint(framed?frame.MultiplyPoint3x4(local):local);
    public void Solid(Vector3 p,Vector3 size){
        if(framed&&turn!=Quaternion.identity){
            var g=new GameObject("Hull").transform;g.SetParent(t,false);
            g.localPosition=frame.MultiplyPoint3x4(p);g.localRotation=turn;
            g.gameObject.AddComponent<BoxCollider>().size=size*frame.lossyScale.x;return;
        }
        if(framed){p=frame.MultiplyPoint3x4(p);size*=frame.lossyScale.x;}
        var box=t.gameObject.AddComponent<BoxCollider>();box.center=p;box.size=size;
    }
    public void Block(float x,float y,float z,float w,float h,float d,string col,int k=0,bool hit=false){
        var p=V(x,y,z);var a=V(.5f*w,0,0);var b=V(0,.5f*h,0);var f=V(0,0,.5f*d);
        Quad(p+a,b,f,col,k);Quad(p-a,f,b,col,k);
        Quad(p+b,f,a,col,k);Quad(p-b,a,f,col,k);
        Quad(p+f,a,b,col,k);Quad(p-f,b,a,col,k);
        if(hit)Solid(p,V(w,h,d));else Note(p,V(w,h,d),Quaternion.identity);
    }
    public void Rod(Vector3 start,Vector3 end,float r,string col){
        var m=(start+end)*.5f;var b=(end-start)*.5f;
        var u=Vector3.Cross(b,Abs(b.normalized.y)>.98f?Vector3.right:Vector3.up).normalized*r;
        var w=Vector3.Cross(b,u).normalized*r;
        Quad(m+u,w,b,col);Quad(m-u,b,w,col);Quad(m+w,b,u,col);Quad(m-w,u,b,col);
        Quad(m+b,u,w,col);Quad(m-b,w,u,col);
        if(b.sqrMagnitude>1e-6f)Note(m,V(r*2,r*2,b.magnitude*2),Quaternion.LookRotation(b,u));
    }
    public void Wheel(float x,float y,float z,float r,int side){
        Vector3 p=V(x,y,z),forward=Vector3.forward*side;Note(p-forward*.12f,V(r*1.7f,r*1.9f,.24f),Quaternion.identity);
        Vector3 prev=Vector3.right;
        for(int i=1;i<=14;i++){
            float a=PI*i*side/7f;
            Vector3 next=V(Cos(a),Sin(a),0);
            
            Face(p+next*r,p+next*(.61f*r),p+prev*(.61f*r),p+prev*r,"252332",0);
            Face(p+prev*r-forward*.24f,p+next*r-forward*.24f,p+next*r,p+prev*r,"201e26",0);
            Vector3 rim=p+forward*.006f;
            Face(rim+next*(r*.64f),rim+next*(r*.27f),rim+prev*(r*.27f),rim+prev*(r*.64f),i%2==0?"a5aaad":"d4d0c6",0);
            Face(rim,rim+prev*(r*.29f),rim+next*(r*.29f),rim,"55545d",0);
            prev=next;
        }
    }
    public void Ring(Vector3 start,float height,float r,float end,string col,int sides=8){
        float fat=Max(r,end)*1.76f;Note(start+Vector3.up*height*.5f,V(fat,height,fat),Quaternion.identity);
        Vector3 top=start+Vector3.up*height;
        Vector3 a=Vector3.right;
        for(int j=1;j<=sides;j++){
            float theta=2*PI*j/sides;var b=V(Cos(theta),0,Sin(theta));
            Face(start+a*r,top+a*end,top+b*end,start+b*r,col,0);
            a=b;
        }
    }
}

public partial class Scenery {
    readonly StreetMesh m=new StreetMesh();
    Material townMat;
    const string iron="2b3340",limestone="e2c6a2",curb="c9b9a2";
    static string Choose(params string[] shades)=>shades[Random.Range(0,shades.Length)];
    static string Brick()=>Choose("955142","ba6643","7e4842","ae563c","b77d54","c09071","855342","894837","bc734e","6c5250");
    static string Pane()=>Choose("33526a","2e4053","476476","234257","385c69");
    void CreateBorough(){
        Region.Load();
        townMat=new Material(Resources.Load<Shader>("Borough"));flora=new Flora();
        LoadStreetModels();LoadStreetModels("StreetLife");
        sea=Group("East River",Vector3.zero);
        Water();
        m.Begin(Group("Street grid",Vector3.zero),townMat);
        m.Block(-88,-.55f,72,664,1.1f,536,"555461",4,true);
        for(int x=-400;x<=400;x+=80){
            for(int z=-320;z<=320;z+=64){
                if(x<240&&z>=-192)Strip(x+40,z,true,z< -192);
                if(x<=240&&z>=-192&&z<320)Strip(x,z+32,false,z< -192);
            }
        }
        m.Finish();
        for(int x=-360;x<=360;x+=80)for(int z=-288;z<=288;z+=64){
            int first=root.childCount;
            m.Begin(Group("Block "+x+" / "+z,Vector3.zero),townMat);
            bool woodland=z< -192;
            bool garden=x>240||woodland;
            if(!woodland)m.Block(x,-.11f,z,68,.44f,52,"b6ada3",3,true);
            if(!woodland){
                for(int s=-1;s<=1;s+=2){
                    m.Block(x,.081f,z+s*25.87f,68,.092f,.26f,curb);
                    m.Block(x+s*33.87f,.081f,z,.26f,.092f,51.48f,curb);
                    if(garden){
                        m.Block(x,.095f,z+s*24.4f,67.48f,.05f,2.95f,curb,3);
                        m.Block(x+s*32.4f,.095f,z,2.95f,.05f,46,curb,3);
                    }
                }
                Furniture(x,z);
            }
            if(woodland)Forest(x,z);
            else if(x==-280&&z==-32)Scrapyard(x,z);
            else if(x==280&&z==-32){Lot();House(x+19,z+10,1);House(x-19,z-10,-1);}
            else if(x==40&&z==-32)Depot(x,z);
            else if(x==120&&z==160)GullTower();
            else if(x< -240&&!Service(x,z))Warehouse(x,z);
            else if(garden&&!Service(x,z))Suburb(x,z);
            else if((x==40&&z==96)||(x==-120&&z==-32)||(x==-200&&z==224)||(x==120&&z==-160))Park(x,z);
            else BlockRow(x,z);
            m.Finish();
            // The authored layer and its random sequence stay reproducible in
            // old projects. Do not retain obsolete straight suburb colliders.
            if(!woodland&&Region.Retired(x,z))
                for(int n=first;n<root.childCount;n++)root.GetChild(n).gameObject.SetActive(false);
        }
        Waterfront();StreetLife();
        ExpandBorough();
        for(int j=0;j<Bins.Length;j++)Crate(j);
        pickup=Truck(V(24,0,-12),270,aqua);Customize();
        Residents();Homestead();
    }
    bool Service(int x,int z)=>x==40&&z==32||Desks.Any(d=>x==d.x&&z-17==d.z);
    void Strip(int x,int z,bool east,bool trail){
        float len=east?68:52;
        if(trail){
            m.Block(x,.004f,z,east?len:11,.007f,east?11:len,"ad8c68",4);
            return;
        }
        for(int s=-1;s<=1;s+=2){
            float d=s*.13f;
            m.Block(x+(east?0:d),.008f,z+(east?d:0),east?len-7:.09f,.012f,east?.09f:len-7,"dcaa58",9);
            for(int j=-4;j<=4;j++)m.Block(x+(east?.5f*s*(len-3.1f):j),.007f,z+(east?j:.5f*s*(len-3.1f)),east?2.33f:.53f,.012f,east?.53f:2.33f,"ede8d5",9);
            for(int i=-2;i<=2;i++){
                m.Block(x+(east?i*9:3.85f*s),.007f,z+(east?3.85f*s:i*9),east?3.98f:.09f,.011f,east?.09f:3.98f,"d5cec2",9);
            }
        }
    }
    void Furniture(int x,int z){
        for(int s=-1;s<=1;s+=2){
            float f=z+24.93f*s;
            Lamp(x-31*s,f,s);
            if(x<240&&x>=-240)Signal(x+32*s,z+24*s,s);
            if(!(x==40&&z==-32&&s==1)){
                for(int j=-1;j<=1;j+=2){
                    float px=x+j*18;
                    if(x< -240)continue;
                    m.Block(px,.13f,f,2.04f,.026f,1.55f,"604239");
                    Leafy(px,f,Random.Range(.76f,1.23f));
                }
                if(Random.value<.71f)Sedan(x+s*11,z+s*27.16f,s);
                else if(x==40&&z==32&&s<0)Sedan(20,4.84f,-1,"Taxi");
            }
            if(!Authored("Trashcan_Cylindric",V(x-28*s,.11f,f),0,.91f)){
                Model("Trashcan_Cylindric",V(x-28*s,.11f,f),0,.91f);
                m.Solid(V(x-28*s,.58f,f),V(.63f,1,.63f));
            }
            float hydrant=x+25*s;
            m.Ring(V(hydrant,.1f,f),.76f,.179f,.155f,"ac3531");
            m.Ring(V(hydrant,.86f,f),.19f,.22f,.01f,"cc4735");
            m.Block(hydrant,.67f,f,.56f,.16f,.19f,"c24734");
            m.Solid(V(hydrant,.53f,f),V(.42f,1,.4f));
        }
    }
    void Signal(float x,float z,int s){
        m.Block(x,2.91f,z,.17f,5.82f,.17f,iron,0,true);
        m.Block(x+1.91f*s,5.71f,z,.11f+4,.13f,.13f,iron);
        m.Rod(V(x,4.7f,z),V(x+1.66f*s,5.7f,z),.052f,iron);
        float px=x+3.7f*s;
        m.Block(px,5.06f,z,.57f,1.32f,.42f,"e8a32e");
        for(int face=-1;face<=1;face+=2){
            m.Panel(px,5.06f,z+.22f*face,.43f,1.22f,face,iron);
            for(int j=-1;j<=1;j++){
                m.Panel(px,5.06f+j*.38f,z+.23f*face,.215f,.234f,face,j==-1?"24523a":j==1?"4c2321":"54421f");
                m.Block(px,5.21f+j*.38f,z+.31f*face,.28f,.047f,.19f,iron);
            }
        }
        m.Block(x+.47f*s,3.98f,z,1.28f,.33f,.08f,"29655b");
        Heads(x,z,s);
    }
    void Lamp(float x,float z,int s){
        m.Ring(V(x,.11f,z),.68f,.237f,.17f,iron);
        m.Block(x,3.06f,z,.154f,6.12f,.154f,iron,0,true);
        m.Solid(V(x,.39f,z),V(.46f,.78f,.46f));
        m.Rod(V(x,5.94f,z),V(x,6.61f,z+s*1.1f),.063f,iron);
        m.Block(x,6.59f,z+s*1.52f,.39f,.17f,1.06f,iron);
        m.Block(x,6.48f,z+s*1.52f,.29f,.08f,.77f,"ffe4aa",5);
        lampSpots.Add(m.At(V(x,6.31f,z+s*1.5f)));
        if(Abs(x)<130&&Abs(z)<210){
            var l=Group("Streetlight",V(x,6.31f,z+s*1.5f)).gameObject.AddComponent<Light>();
            l.type=LightType.Point;l.range=13;l.color=C("ffbe7b");lamps.Add(l);
        }
    }
    void Leafy(float x,float z,float s){
        var key=(FloorToInt(x+z)&1)==0?"CommonTree_1":"CommonTree_2";
        if(Authored(key,V(x,.11f,z),Repeat(x*29+z*13,360),s*.92f))return;
        PlantTree(x,.06f,z,7.2f*s*.92f,false,z< -190,Parkland(x,z)?9:2.85f);
        m.Solid(V(x,1.66f,z),V(.66f*s,3.2f,.66f*s));
    }
    void Sedan(float x,float z,int s,string model=null){
        var key=model??parked[Random.Range(0,parked.Length)];
        const float scale=1;
        float y=Abs(z)<6||Abs(z-64*Round(z/64))<6?0:.11f;
        if(Authored(key,V(x,y,z),s*90,scale))return;
        ParkCar(key,V(x,y,z),s*90);
    }
    static readonly string[] shopTrim={"236a59","254558","30424f","8e463d","543743","324939","244965","5b3a2c","39423a","3d5a34","6a3a4c","2f3f5c"};
    void ServiceRow(int x,int z,int k){
        Shop(x,z-17,0,k<0?Names.Pawn.ToUpper():StoreNames[k].ToUpper(),k<0?"b97557":k<FirstDesks?"c79a7f":new[]{"8c5a44","6d6a60","a4895f","8f6f78","7f8a92"}[k-FirstDesks],k<0?"235549":shopTrim[k],k<0);
        if(k<0){pawnClerk=Post(V(x-.3f,.18f,z-17.35f),180,10,Motion.Pick,"246560");pawnClerk.Wear(People.Of("abe").look);}
        Facade(x,z-20,-1,11,Random.Range(2,5),5.12f,12);
        m.Block(x,2.52f,z-10.16f,10.6f,5.04f,7.88f,Brick(),1,true);
        for(int j=-1;j<=1;j+=2){
            Facade(x+j*11.4f,z-20,-1,11.74f,Random.Range(3,6));
            if(j<0)Townhouse(x-23.85f,z-20,-1,"4Story_Center_Mat",12.5f);
            else Facade(x+23.85f,z-20,-1,13.1f,Random.Range(3,6));
        }
    }
    void RowSide(int x,int z,int side){
        if(Random.value<.39f){
            Townhouse(x-17.8f,z+20*side,side,Choose("4Story_Wide_2Doors_Mat","4Story_Wide_2Doors_Roof_Mat"),23.1f);
            for(int j=0;j<4;j++)Townhouse(x-1.6f+8.8f*j,z+20*side,side,Choose("2Story_Balcony_Mat","2Story_Center_Mat","3Story_Balcony_Mat","6Story_Stack_Mat","2Story_Columns_Mat"),8.65f);
            for(int j=-1;j<=1;j+=2){
                Model("Trashcan_Green",V(x-4.9f+j*.52f,.11f,z+21.53f*side),side<0?0:180,.62f);
                m.Solid(V(x-4.9f+j*.52f,.65f,z+21.53f*side),V(.72f,1.1f,.77f));
            }
            return;
        }
        int count=Random.Range(4,6);
        float width=59f/count;
        for(int j=0;j<count;j++){
            float a=x-29.5f+width*(j+.5f);
            Facade(a,z+20*side,side,width-.11f,Random.Range(2,6));
        }
    }
    // Shops opened after the map was authored replace the south row of their block. The authored
    // layer was matched against the original random sequence, so that row is still generated, into
    // a scratch group that is thrown away, and everything after it comes out as before.
    void LateShop(int x,int z,int k,bool downtown){
        var saved=Random.state;
        ServiceRow(x,z,k);
        m.Finish();
        Random.state=saved;
        void Discard(System.Action build){
            int kids=root.childCount,lit=lamps.Count,shown=fronts.Count;
            m.Begin(Group("Scratch",Vector3.zero),townMat);
            build();
            m.Finish();
            for(int i=root.childCount-1;i>=kids;i--){
                var g=root.GetChild(i).gameObject;g.SetActive(false);
                if(Application.isPlaying)Object.Destroy(g);else Object.DestroyImmediate(g);
            }
            fronts.RemoveRange(shown,fronts.Count-shown);
            if(lamps.Count>lit)lamps.RemoveRange(lit,lamps.Count-lit);
        }
        void Keep(){m.Begin(Group("Block "+x+" / "+z+" north",Vector3.zero),townMat);}
        if(downtown){
            bool _=Random.value<.5f;
            float wide=Random.Range(20,29);
            Keep();
            for(int i=-1;i<=1;i+=2)Highrise(x+15*i,z+11,wide,19,Random.Range(34,106));
            m.Finish();
            Discard(()=>{for(int j=0;j<4;j++)Facade(x+(j-1.5f)*14.7f,z-20,-1,14.55f,Random.Range(4,8));});
            Keep();
        }else{
            Discard(()=>RowSide(x,z,-1));
            Keep();RowSide(x,z,1);
        }
    }
    void BlockRow(int x,int z){
        bool downtown=z>64&&x> -240&&x<240;
        bool service=Service(x,z);
        if(service){
            int k=System.Array.FindIndex(Desks,d=>d.x==x&&d.z==z-17);
            if(k>=FirstDesks){LateShop(x,z,k,downtown);return;}
            ServiceRow(x,z,k);
        }
        if(downtown){
            int side=service?1:Random.value<.5f?-1:1;
            float wide=Random.Range(20,29);
            for(int i=-1;i<=1;i+=2){
                float a=x+15*i;
                Highrise(a,z+side*11,wide,19,Random.Range(34,106));
            }
            if(service)return;
            for(int j=0;j<4;j++)Facade(x+(j-1.5f)*14.7f,z-side*20,-side,14.55f,Random.Range(4,8));
            return;
        }
        for(int side=service?1:-1;side<=1;side+=2)RowSide(x,z,side);
    }
    void Window(float x,float y,float z,float w,float h,int side,string casing){
        float f=z+side*.045f;
        m.Panel(x,y,f,w+.17f,h+.19f,side,casing);
        m.Panel(x,y,f+side*.024f,w,h,side,Pane(),2);
        m.Panel(x,y+.22f,f+side*.037f,w,.06f,side,casing);
        m.Panel(x,y,f+side*.041f,.062f,h,side,casing);
        m.Block(x,y-h*.5f-.12f,f,w+.39f,.17f,.33f,limestone);
        m.Panel(x,y+h*.5f+.18f,f,w+.31f,.19f,side,limestone);
    }
    void Facade(float x,float f,int s,float w,int floors,float baseY=.1f,float depth=13){
        float h=3.37f*floors+.5f,roof=h+baseY,z=f-s*depth*.5f;
        string col=Brick();
        string trim=Choose("f4dabc","dec6a2","2f3e43","e3d3bf");
        m.Block(x,baseY+h*.5f,z,w,h,depth,col,1,true);
        m.Block(x,roof-.09f,z,w+.14f,.26f,depth+.44f,iron);
        m.Block(x,roof-.53f,f,w,.21f,.33f,limestone);
        for(int j=0;j<9;j++)m.Panel(x+(j-4)*w*.11f,roof-.38f,f+s*.19f,.19f,.17f,s,iron);
        int bays=w<12?4:5;
        float step=w/bays;
        int door=Random.Range(0,bays);
        bool cafe=baseY<1&&Random.value<.26f;
        float landing=baseY+(cafe?0:.65f);
        if(baseY<1&&depth==13)fronts.Add(new Front{x=x,f=f,w=w,s=s,bays=bays,door=door,floors=floors,cafe=cafe});
        for(int i=0;i<floors;i++){
            float y=baseY+1.79f+3.37f*i;
            for(int j=0;j<bays;j++){
                float a=x+(j-(bays-1)*.5f)*step;
                if(i==0&&baseY<1&&j==door){
                    m.Block(a,landing+1.29f,f+s*.06f,1.81f,2.58f,.25f,limestone);
                    m.Panel(a,landing+1.22f,f+s*.2f,1.47f,2.44f,s,Choose("373834","632d29","2e524a","172c3a"));
                    m.Panel(a,landing+1.69f,f+s*.21f,1.09f,1.04f,s,glass,2);
                    m.Block(a+.48f,landing+.9f,f+s*.24f,.08f,.28f,.13f,gold);
                    m.Block(a,landing+2.68f,f+s*.12f,2.1f,.2f,.61f,limestone);
                    if(!cafe){
                        for(int q=0;q<4;q++){
                            float height=.64f-.16f*q;
                            m.Block(a,.1f+height*.5f,f+s*(.44f+q*.35f),1.96f,height,.36f,"a38c7b",0,true);
                        }
                        for(int k=-1;k<=1;k+=2){
                            float ax=a+.92f*k;
                            m.Block(ax,.52f,f+s*1.6f,.086f,.93f,.086f,iron);
                            m.Rod(V(ax,.97f,f+s*1.6f),V(ax,1.57f,f+s*.17f),.044f,iron);
                        }
                    }
                }else if(cafe&&i==0){
                    Window(a,1.6f,f,step-.38f,2.18f,s,iron);
                }else Window(a,y,f,Min(1.48f,step*.56f),1.76f,s,trim);
                m.Panel(a,y,f-depth*s-.025f*s,1.29f,1.69f,-s,Pane(),2);
            }
            for(int k=-1;k<=1;k+=2)for(int j=-1;j<=1;j++){
                float a=x+k*(w*.5f+.012f);
                float wz=z+j*3.1f;
                void Side(float dy,float halfW,float halfH,float offset,string paint,int kind=0)=>
                    m.Quad(V(a+k*offset,y+dy,wz),Vector3.up*halfH,Vector3.forward*halfW*k,paint,kind);
                string glassy=Pane();if(i>0&&Billboard(x,w,k,floors,baseY)&&Rnd(x,f,200)<.62f)continue;
                Side(0,.78f,.98f,0,trim);
                Side(0,.68f,.89f,.017f,glassy,2);
                Side(.11f,.7f,.038f,.031f,trim);
                Side(0,.027f,.91f,.036f,trim);
                Side(-1.04f,.93f,.096f,.041f,limestone);
            }
        }
        for(int k=-1;k<=1;k+=2)if(Billboard(x,w,k,floors,baseY)&&Rnd(x,f,200)<.62f){
            float low=baseY+3.75f,high=Min(roof-.85f,low+9.6f);gables.Add(new Gable{at=V(x+k*w*.5f,(low+high)*.5f,z),w=depth-2.2f,h=high-low,side=k});
        }
        if(cafe){
            string awning=Choose("23554b","a83e34","364353");
            m.Block(x,3.04f,f+.52f*s,w,.25f,1.35f,awning);
            for(int i=0;i<17;i++)m.Panel(x+(i-8)*w/17,2.94f,f+1.21f*s,w/17,.36f,s,i%2==0?awning:limestone);
        }
        if(floors>=3&&Random.value<.71f){
            float a=x+w*.11f;
            for(int j=1;j<floors;j++){
                float y=baseY+j*3.37f+.39f;
                m.Block(a,y,f+s*.74f,4.27f,.12f,1.56f,iron);
                m.Block(a,y+.93f,f+s*1.46f,4.27f,.064f,.07f,iron);
                for(int k=-7;k<=7;k++)m.Block(a+k*.29f,y+.46f,f+s*1.46f,.038f,.91f,.038f,iron);
                for(int k=-1;k<=1;k+=2){
                    m.Block(a+k*2.08f,y+.93f,f+s*.72f,.06f,.06f,1.51f,iron);
                    if(j<floors-1)m.Rod(V(a-1.4f,y,f+s*(.8f+.38f*k)),V(a+1.38f,y+3.37f,f+s*(.8f+.38f*k)),.06f,iron);
                }
                if(j<floors-1)for(int r=1;r<=11;r++)m.Block(a-1.4f+r*.232f,y+r*.28f,f+s*.8f,.25f,.055f,.8f,iron);
            }
        }
        m.Block(x-2,roof+.66f,z,2.4f,1.36f,2.1f,steel);
        m.Block(x+w*.33f,roof+1,z-3,.98f,2.16f,.99f,col,1);
        if(Random.value<.225f)WaterTank(x+1.7f,roof,z+.8f);
    }
    void WaterTank(float x,float y,float z){
        for(int a=-1;a<=1;a+=2)for(int b=-1;b<=1;b+=2){
            m.Block(x+a*1.21f,y+1.28f,z+b*1.21f,.16f,2.56f,.16f,iron);
            m.Rod(V(x+a*1.21f,y,z+b*1.21f),V(x-a*1.21f,y+2.47f,z+b*1.21f),.066f,iron);
        }
        m.Ring(V(x,y+2.5f,z),3.7f,2.17f,2.17f,"995c3c",14);
        for(int i=0;i<5;i++)m.Ring(V(x,y+2.63f+i*.84f,z),.107f,2.21f,2.21f,iron,14);
        m.Ring(V(x,y+6.2f,z),1.58f,2.43f,.01f,iron,14);
    }
    void Highrise(float x,float z,float w,float d,float h){
        var main=Choose("665a59","bc9f82","81929c","825143","536776");
        m.Block(x,h*.5f,z,w,h,d,main,6,true);
        for(int i=-1;i<=1;i+=2){
            for(int j=-3;j<=3;j++)m.Block(x+j*(w-.74f)/6,h*.5f,z+i*d*.5f,.39f,h+.33f,.49f,main);
            m.Block(x+i*w*.5f,h*.5f,z,.48f,h+.18f,.98f,main);
            m.Block(x,2,z+i*d*.5f,w,4,.28f,iron);
            m.Panel(x,1.62f,z+i*(d*.5f+.171f),3.18f,3.17f,i,glass,2);
            m.Block(x,3.4f,z+i*(d*.5f+.7f),5.74f,.25f,1.85f,limestone);
            for(int j=-2;j<=2;j++)if(j!=0)m.Panel(x+j*w*.19f,1.94f,z+i*(d*.5f+.165f),w*.15f,2.94f,i,Pane(),2);
        }
        m.Block(x,4.3f,z,w+.51f,.53f,d+.56f,limestone);
        m.Block(x,h,z,w+.62f,.72f,d+.61f,iron);
        m.Block(x,h+3.7f,z,w*.82f,7.4f,d*.78f,main,6);
        m.Block(x,h+9,z,w*.6f,4.4f,d*.54f,main);
        m.Block(x,h+14,z,.27f,11,.27f,iron);
        m.Block(x,h+19.5f,z,.43f,.43f,.43f,red,5);
    }
    void GullTower(){
        Casino();
        float x=Table.x,z=Table.z;
        // The lobby is the only accessible section of the hotel.
        string stone="cfa56e",hotel="334350";
        for(int s=-1;s<=1;s+=2){
            m.Block(x+12*s,4.7f,z+5.6f,12,9.4f,20.2f,hotel,0,true);
            for(int i=0;i<5;i++){
                float a=x+(7.35f+2.31f*i)*s;
                m.Block(a,4.47f,z-4.58f,1.92f,8.5f,.3f,stone);
                m.Panel(a,4.6f,z-4.75f,1.63f,7.66f,-1,hotel);
                m.Panel(a,4.6f,z-4.79f,.25f,7.66f,-1,"e6b770",5);
                m.Panel(a,2.4f,z-4.82f,1.56f,3.5f,-1,glass,2);
            }
            Highrise(x+s*24.4f,z+28,11,16,34);
        }
        m.Block(x,4.7f,z+10.13f,12,9.4f,11.42f,hotel,0,true);
        m.Block(x,7.47f,z,12,4.45f,9,hotel);
        m.Block(x,9.71f,z+5,37,.58f,20,stone);
        m.Block(x,43,z+6.6f,33,66,19,hotel,6);
        m.Block(x,83,z+6.6f,24,14,16,hotel,6);
        m.Block(x,93,z+6.6f,17,6,12,hotel,6);
        m.Block(x,99,z+6.6f,10,7,9,stone);
        for(int i=-4;i<=4;i++){
            float h=93-Abs(i)*5;
            m.Block(x+i*3.86f,h*.5f+5,z-3.1f,.71f,h-10,.81f,stone);
        }
        for(int s=-1;s<=1;s+=2){
            m.Block(x+s*3.88f,7.66f,z-4.63f,.25f,3.8f,.27f,stone);
            m.Block(x+s*5.2f,7.22f,z-4.63f,.25f,4.15f,.27f,stone);
        }
        for(int i=-2;i<=2;i++){
            float u=i*.52f,h=2.57f-.55f*Abs(i);
            m.Block(x+u,6.12f+h*.5f,z-4.58f,.39f,h,.25f,stone,5);
        }
        m.Block(x,3.39f,z-6.02f,11.95f,.25f,3.18f,hotel);
        m.Block(x,3.51f,z-7.64f,12,.21f,.14f,stone,5);
        for(int i=-10;i<=10;i++)m.Block(x+i*.55f,3.23f,z-7.52f,.154f,.145f,.15f,"fff1ac",5);
        m.Block(x,109,z+6.6f,.44f,18,.44f,stone);
        m.Block(x,117.6f,z+6.6f,.88f,.8f,.89f,red,5);
        for(int i=-1;i<=1;i++)Sedan(120+7*i,173,-1);
    }
}
