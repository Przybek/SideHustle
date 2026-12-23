using System.Collections.Generic;
using UnityEngine;
using static Scenery;
using static UnityEngine.Mathf;

// CARS owner. Every car in town is built here: lofted sheet metal with real wheel arches, open windows,
// seats and somebody goofy inside. No glass, because the heads are the best part of a car.
// The nose points to +Z. One mesh, one material, colour in the vertices, so rust and grime still work.
public sealed class CarMesh {
    public enum Kind{Sedan,Hatch,Wagon,Van,Suv,Coupe,Gt,Taxi,Cruiser,Box}
    public sealed class Plan{
        public float length,width,height,wheel,front,rear;      // wheel radius and axle positions
        public float nose,cowl,deck,tail;                       // shoulder height at the nose, windshield, rear glass, tail
        public float windshield,screenTop,roofEnd,backlight;    // z of glass base, roof front, roof rear, rear glass base
        public bool four,rear2=true;                            // four doors, back seat
    }
    public static readonly Dictionary<Kind,Plan> Plans=new(){
        {Kind.Sedan,new Plan{length=4.7f,width=1.96f,height=1.58f,wheel=.335f,front=1.42f,rear=-1.36f,nose=.80f,cowl=.96f,deck=.97f,tail=.93f,windshield=.92f,screenTop=.36f,roofEnd=-.95f,backlight=-1.46f,four=true}},
        {Kind.Hatch,new Plan{length=4.02f,width=1.86f,height=1.6f,wheel=.32f,front=1.24f,rear=-1.24f,nose=.80f,cowl=.96f,deck=.98f,tail=.98f,windshield=.88f,screenTop=.34f,roofEnd=-1.36f,backlight=-1.82f}},
        {Kind.Wagon,new Plan{length=4.86f,width=1.94f,height=1.62f,wheel=.335f,front=1.48f,rear=-1.4f,nose=.80f,cowl=.96f,deck=.98f,tail=.98f,windshield=.98f,screenTop=.42f,roofEnd=-1.95f,backlight=-2.26f,four=true}},
        {Kind.Van,new Plan{length=4.98f,width=2.06f,height=2.18f,wheel=.35f,front=1.62f,rear=-1.5f,nose=1.0f,cowl=1.16f,deck=1.14f,tail=1.14f,windshield=1.72f,screenTop=1.16f,roofEnd=-2.34f,backlight=-2.42f}},
        {Kind.Suv,new Plan{length=4.72f,width=2.04f,height=1.88f,wheel=.39f,front=1.42f,rear=-1.4f,nose=1.02f,cowl=1.13f,deck=1.14f,tail=1.14f,windshield=.92f,screenTop=.48f,roofEnd=-1.96f,backlight=-2.18f,four=true}},
        {Kind.Coupe,new Plan{length=4.5f,width=1.94f,height=1.42f,wheel=.34f,front=1.36f,rear=-1.3f,nose=.72f,cowl=.88f,deck=.93f,tail=.95f,windshield=.72f,screenTop=.08f,roofEnd=-.72f,backlight=-1.5f}},
        {Kind.Gt,new Plan{length=4.62f,width=2.02f,height=1.36f,wheel=.35f,front=1.42f,rear=-1.38f,nose=.66f,cowl=.86f,deck=.92f,tail=.97f,windshield=.62f,screenTop=-.06f,roofEnd=-.66f,backlight=-1.62f}},
        {Kind.Taxi,new Plan{length=4.84f,width=1.98f,height=1.64f,wheel=.34f,front=1.46f,rear=-1.4f,nose=.84f,cowl=.98f,deck=.99f,tail=.96f,windshield=.9f,screenTop=.4f,roofEnd=-.98f,backlight=-1.44f,four=true}},
        {Kind.Cruiser,new Plan{length=4.84f,width=1.98f,height=1.62f,wheel=.345f,front=1.46f,rear=-1.4f,nose=.82f,cowl=.97f,deck=.99f,tail=.96f,windshield=.92f,screenTop=.38f,roofEnd=-.96f,backlight=-1.46f,four=true}},
        {Kind.Box,new Plan{length=6.3f,width=2.2f,height=2.28f,wheel=.42f,front=2.2f,rear=-1.75f,nose=1.14f,cowl=1.3f,deck=1.24f,tail=1.24f,windshield=2.32f,screenTop=1.86f,roofEnd=.92f,backlight=.86f,rear2=false}},
    };
    // People here have heads like pumpkins. Real proportions would put every one of them through the roof, so
    // the cars are a size up and wear tall hats: chunky, toy-like, and everybody fits inside.
    static CarMesh(){
        foreach(var (kind,p) in Plans){
            bool tall=kind is Kind.Van or Kind.Box;float k=kind==Kind.Box?1:1.07f;
            p.width*=1.06f;p.length*=k;p.wheel*=k;p.front*=k;p.rear*=k;p.nose*=k;p.cowl*=k;p.deck*=k;p.tail*=k;
            p.windshield*=k;p.screenTop*=k;p.roofEnd*=k;p.backlight*=k;
            p.height=p.height*k+(tall?.1f:.21f);
        }
    }
    // Paint you would see on a wet street in an old port town.
    public static readonly string[] Paints={"8b98a3","b9b3a2","7d3a36","3f5f50","46586e","a88f63","5c5f66","b56d47","9fb0a4","6a4e5e","d6cdb8","3e4a57"};

    readonly List<Vector3> v=new(),n=new();
    readonly List<Vector2> uv=new();
    readonly List<Color32> c=new();
    readonly List<int> ix=new();
    const string Dark="262a33",Rubber="2b2a30",Trim="343943",Metal="a9b0b4",Cloth="7a6a58",Dust="8c7a62";
    Plan p;Kind kind;string paint;bool lit;
    float half;

    public static Mesh Make(Kind kind,string paint,bool wheels,bool lit){
        var b=new CarMesh{p=Plans[kind],kind=kind,paint=paint,lit=lit};
        b.Build();
        if(wheels)foreach(int s in new[]{-1,1}){b.Wheel(V(s*b.Track,b.p.wheel,b.p.front),s);b.Wheel(V(s*b.Track,b.p.wheel,b.p.rear),s);}
        return b.Done(kind+" "+paint);
    }
    // Both wheels of one axle, turning around X.
    public static Mesh Axle(Kind kind){
        var b=new CarMesh{p=Plans[kind],kind=kind};
        foreach(int s in new[]{-1,1})b.Wheel(V(s*b.Track,0,0),s);
        return b.Done(kind+" axle");
    }
    float Track=>p.width*.5f-.115f;
    Mesh Done(string name){
        var mesh=new Mesh{name=name};
        mesh.SetVertices(v);mesh.SetNormals(n);mesh.SetUVs(0,uv);mesh.SetColors(c);mesh.SetTriangles(ix,0);mesh.RecalculateBounds();
        return mesh;
    }

    // ---------- building blocks ----------
    void Tri4(Vector3 a,Vector3 b,Vector3 d,Vector3 e,string col,int k=0,bool dirt=false){
        int i=v.Count;
        var normal=Vector3.Cross(b-a,d-a);
        if(normal.sqrMagnitude<1e-9f)normal=Vector3.Cross(d-a,e-a);
        normal.Normalize();
        Color tint=C(col);
        foreach(var q in new[]{a,b,d,e}){
            v.Add(q);n.Add(normal);uv.Add(new Vector2(k,0));
            // Road dust climbs up from the sills.
            c.Add(dirt?Color.Lerp(tint,C(Dust),.62f*Clamp01(1-(q.y-.2f)/.42f)):tint);
        }
        ix.Add(i);ix.Add(i+1);ix.Add(i+2);ix.Add(i);ix.Add(i+2);ix.Add(i+3);
    }
    // Same patch on both sides of the car. Written for +X, facing away from the middle.
    void Pair(Vector3 a,Vector3 b,Vector3 d,Vector3 e,string col,int k=0,bool dirt=false){
        Tri4(a,b,d,e,col,k,dirt);
        Vector3 M(Vector3 q)=>V(-q.x,q.y,q.z);
        Tri4(M(e),M(d),M(b),M(a),col,k,dirt);
    }
    void Block(Vector3 at,Vector3 size,string col,int k=0,float pitch=0){
        var q=Quaternion.Euler(pitch,0,0);
        Vector3 a=q*V(size.x*.5f,0,0),b=q*V(0,size.y*.5f,0),f=q*V(0,0,size.z*.5f);
        void Side(Vector3 o,Vector3 u,Vector3 w)=>Tri4(at+o-u-w,at+o+u-w,at+o+u+w,at+o-u+w,col,k);
        Side(a,b,f);Side(-a,f,b);Side(b,f,a);Side(-b,a,f);Side(f,a,b);Side(-f,b,a);
    }
    void Blocks(Vector3 at,Vector3 size,string col,int k=0,float pitch=0){Block(at,size,col,k,pitch);Block(V(-at.x,at.y,at.z),size,col,k,pitch);}
    void Bar(Vector3 a,Vector3 b,float w,float d,string col){
        var along=(b-a).normalized;
        var side=Vector3.Cross(along,Vector3.forward).normalized;
        if(side.sqrMagnitude<.1f)side=Vector3.right;
        var up=Vector3.Cross(side,along).normalized;
        Vector3 u=side*w*.5f,t=up*d*.5f;
        void Face(Vector3 o,Vector3 e)=>Tri4(a+o-e,a+o+e,b+o+e,b+o-e,col);
        Face(u,Vector3.Cross(along,u).normalized*(d*.5f));Face(-u,Vector3.Cross(along,-u).normalized*(d*.5f));
        Face(t,Vector3.Cross(along,t).normalized*(w*.5f));Face(-t,Vector3.Cross(along,-t).normalized*(w*.5f));
    }
    void Bars(Vector3 a,Vector3 b,float w,float d,string col){Bar(a,b,w,d,col);Bar(V(-a.x,a.y,a.z),V(-b.x,b.y,b.z),w,d,col);}
    void Wheel(Vector3 at,int side){
        float r=p.wheel;const int N=14;const float w=.21f;
        Vector3 Rim(float a,float k)=>at+V(0,Sin(a)*r*k,Cos(a)*r*k);
        var outer=V(w*.5f*side,0,0);
        for(int i=0;i<N;i++){
            float a=2*PI*i/N,b=2*PI*(i+1)/N;
            void Ring(float k0,float k1,float x0,float x1,string col){
                Vector3 A=Rim(a,k0)+V(x0*side,0,0),B=Rim(b,k0)+V(x0*side,0,0),D=Rim(b,k1)+V(x1*side,0,0),E=Rim(a,k1)+V(x1*side,0,0);
                if(side>0)Tri4(B,A,E,D,col);else Tri4(A,B,D,E,col);
            }
            Vector3 p0=Rim(a,1)+outer,p1=Rim(b,1)+outer,p2=Rim(b,1)-outer,p3=Rim(a,1)-outer;
            if(side>0)Tri4(p0,p1,p2,p3,Rubber);else Tri4(p1,p0,p3,p2,Rubber);
            Ring(1,.66f,w*.5f,w*.5f,Rubber);
            Ring(.66f,.6f,w*.5f,w*.42f,Metal);
            // Every other wedge is dark, so you can see it turn.
            Ring(.6f,.2f,w*.42f,w*.46f,i%2==0?"858d92":"3b3f47");
            Ring(.2f,0,w*.5f,w*.5f,"c9cdca");
            Ring(0,.98f,-w*.5f,-w*.5f,Dark);
        }
    }

    // ---------- the car ----------
    float Shoulder(float z){
        float a=-p.length*.5f,b=p.length*.5f;
        if(z<=p.backlight)return Mathf.Lerp(p.tail,p.deck,InverseLerp(a,p.backlight,z));
        if(z<=p.windshield)return Mathf.Lerp(p.deck,p.cowl,InverseLerp(p.backlight,p.windshield,z));
        float u=InverseLerp(p.windshield,b,z);return Mathf.Lerp(p.cowl,p.nose,u*u*.55f+u*.45f);
    }
    float Flank(float z){
        float e=p.length*.5f-Abs(z);
        return half*(e<.5f?Mathf.Lerp(z>0?.86f:.9f,1,Sqrt(Clamp01(e/.5f))):1);
    }
    const float Sill=.235f;
    float Under(float z){
        float y=Sill;
        foreach(float w in new[]{p.front,p.rear}){
            float r=p.wheel+.085f,d=z-w;
            if(Abs(d)<r)y=Max(y,p.wheel+Sqrt(r*r-d*d)*.98f);
        }
        return y;
    }
    void Build(){
        half=p.width*.5f;
        float a=-p.length*.5f,b=p.length*.5f;
        bool box=kind==Kind.Box;
        // Cross-sections. Extra ones around each arch make it round enough.
        var cuts=new List<float>{a,a+.16f,a+.5f,p.backlight,p.windshield,b-.5f,b-.16f,b,0};
        foreach(float w in new[]{p.front,p.rear}){
            float r=p.wheel+.085f;
            foreach(float k in new[]{-1,-.94f,-.7f,-.36f,0,.36f,.7f,.94f,1})cuts.Add(w+r*k);
        }
        cuts.Sort();
        for(int i=cuts.Count-1;i>0;i--)if(cuts[i]-cuts[i-1]<.012f||cuts[i]>b)cuts.RemoveAt(cuts[i]>b?i:i-1==0?i:i-1);
        string body=paint,two=kind==Kind.Cruiser?"2e3440":paint;
        float crease=p.wheel*2+.13f;
        for(int i=0;i+1<cuts.Count;i++){
            float z0=cuts[i],z1=cuts[i+1],mid=(z0+z1)*.5f;
            float w0=Flank(z0),w1=Flank(z1),s0=Shoulder(z0),s1=Shoulder(z1);
            // The arch edge belongs to the section between two cuts, so sample just inside it.
            float u0=Under(z0+.002f),u1=Under(z1-.002f);
            float c0=Min(crease,s0-.1f),c1=Min(crease,s1-.1f);
            bool door=mid>p.backlight+.1f&&mid<p.windshield;
            string col=kind==Kind.Cruiser&&door?"d9d6cb":body;
            Vector3 lo0=V(w0*.955f,u0,z0),lo1=V(w1*.955f,u1,z1),cr0=V(w0,c0,z0),cr1=V(w1,c1,z1),sh0=V(w0*.94f,s0,z0),sh1=V(w1*.94f,s1,z1);
            Pair(lo0,cr0,cr1,lo1,col,0,true);
            Pair(cr0,sh0,sh1,cr1,col,0,true);
            // Rounded edge between flank and lid, then the lid itself outside the cabin.
            Vector3 in0=V(w0*.86f,s0+.035f,z0),in1=V(w1*.86f,s1+.035f,z1);
            Pair(sh0,in0,in1,sh1,col);
            if(mid>p.windshield||mid<p.backlight&&!box){
                Vector3 m0=V(0,s0+.062f,z0),m1=V(0,s1+.062f,z1);
                Pair(in0,m0,m1,in1,mid>p.windshield?two:body);
            }
            // Inside of the arches and the dark floor pan.
            if(u0>Sill+.01f||u1>Sill+.01f){
                float depth=half-.36f;
                Pair(V(depth,u0,z0),lo0,lo1,V(depth,u1,z1),Dark);
                Pair(V(depth,Sill,z0),V(depth,u0,z0),V(depth,u1,z1),V(depth,Sill,z1),Dark);
            }else Pair(V(0,Sill,z0),lo0,lo1,V(0,Sill,z1),Dark);
            // Inner door skin, seen through the windows.
            if(door&&!box)Pair(V(w1*.86f,s1+.035f,z1),V(w0*.86f,s0+.035f,z0),V(w0*.84f,.36f,z0),V(w1*.84f,.36f,z1),"6b6157");
        }
        Ends(a,b);
        if(box)Cargo();
        Cabin();Inside();Details(a,b);
    }
    void Ends(float a,float b){
        foreach(int s in new[]{1,-1}){
            float z=s>0?b:a,w=Flank(z),y=Shoulder(z);
            void Flat(float x0,float y0,float x1,float y1,string col,int k=0,float o=0,bool dirt=false){
                Vector3 A=V(x0,y0,z+o*s),B=V(x1,y0,z+o*s),D=V(x1,y1,z+o*s),E=V(x0,y1,z+o*s);
                if(s>0)Tri4(A,B,D,E,col,k,dirt);else Tri4(E,D,B,A,col,k,dirt);
            }
            Flat(-w*.955f,Sill,w*.955f,Min(p.wheel*2+.13f,y-.1f),paint,0,0,true);
            Flat(-w*.97f,Min(p.wheel*2+.13f,y-.1f),w*.97f,y,paint);
            Flat(-w*.86f,y,w*.86f,y+.035f,paint);
            // The lid is domed, so the end panel needs a gable.
            {Vector3 L=V(-w*.86f,y+.034f,z),R=V(w*.86f,y+.034f,z),T=V(0,y+.062f,z);if(s>0)Tri4(L,R,T,T,paint);else Tri4(R,L,T,T,paint);}
            float mid=y-.17f;
            if(s>0){
                Block(V(0,mid,z+.005f),V(w*1.06f,.15f,.05f),Dark);
                for(int i=0;i<3;i++)Block(V(0,mid-.045f+i*.045f,z+.034f),V(w*1.0f,.013f,.02f),Metal);
                Blocks(V(w*.75f,mid+.005f,z-.005f),V(w*.36f,.16f,.07f),Trim);
                Blocks(V(w*.72f,mid+.01f,z+.034f),V(w*.24f,.115f,.02f),lit?"fff4cf":"e6e4d6",lit?5:0);
                Blocks(V(w*.885f,mid+.01f,z+.03f),V(w*.07f,.1f,.02f),"d98a35");
            }else{
                Blocks(V(w*.74f,mid+.02f,z),V(w*.32f,.17f,.06f),Trim);
                Blocks(V(w*.72f,mid+.03f,z-.034f),V(w*.24f,.1f,.02f),lit?"ff4a36":"a8322b",lit?5:0);
                Blocks(V(w*.72f,mid-.045f,z-.034f),V(w*.24f,.032f,.02f),"d9d5c8");
                Block(V(0,mid+.01f,z-.012f),V(.42f,.14f,.02f),"e8dfc4");
                Block(V(0,mid+.01f,z-.024f),V(.3f,.05f,.012f),"3c5a78");
            }
            // Bumper with a scuff.
            string bump=kind is Kind.Coupe or Kind.Gt or Kind.Hatch?Trim:Metal;
            Block(V(0,.40f,z+.05f*s),V(w*1.92f,.14f,.14f),bump);
            Block(V(w*.5f,.42f,z+.123f*s),V(.22f,.05f,.012f),"6b655c");
            if(s>0){Block(V(0,.40f,z+.125f),V(.36f,.11f,.014f),"e8dfc4");Block(V(0,.27f,z-.02f),V(w*1.7f,.09f,.1f),Dark);}
        }
    }
    float RoofHalf=>half*(kind is Kind.Van or Kind.Box?.86f:kind==Kind.Suv?.80f:.74f);
    void Cabin(){
        float y=p.height-.1f,r=RoofHalf,belt=half*.86f;
        string col=paint;
        float bz=p.windshield-.02f,rz=p.backlight+.02f,by=Shoulder(bz)+.03f,ry=Shoulder(rz)+.03f;
        // A pillars, rear pillars.
        Bars(V(belt-.03f,by-.02f,bz),V(r-.03f,y,p.screenTop),.075f,.085f,col);
        float thick=kind is Kind.Sedan or Kind.Taxi or Kind.Cruiser?.12f:.1f;
        Bars(V(belt-.04f,ry-.02f,rz),V(r-.04f,y,p.roofEnd),.09f,thick,col);
        // Door posts. Blind panels on delivery bodies.
        float span=p.screenTop-p.roofEnd;
        if(kind==Kind.Van){
            float post=.18f;
            Pair(V(belt,Shoulder(rz)+.03f,rz),V(r,y,p.roofEnd),V(r,y,post),V(belt,Shoulder(post)+.03f,post),col);
            Pair(V(belt-.03f,Shoulder(post)+.03f,post),V(r-.03f,y,post),V(r-.03f,y,p.roofEnd),V(belt-.03f,Shoulder(rz)+.03f,rz),"5a5650");
            Tri4(V(-belt,ry,rz),V(belt,ry,rz),V(r,y,p.roofEnd),V(-r,y,p.roofEnd),col);
            Tri4(V(-r,y,p.roofEnd),V(r,y,p.roofEnd),V(belt,ry,rz),V(-belt,ry,rz),col);
            Bars(V(0.012f,ry+.02f,rz-.01f),V(.012f,y-.03f,p.roofEnd-.01f),.02f,.02f,Trim);
        }else if(p.four){
            float m=(p.screenTop+p.roofEnd)*.5f+.12f;
            Bars(V(belt-.02f,Shoulder(m)+.02f,m),V(r-.02f,y,m-.03f),.05f,.09f,Trim);
            if(kind is Kind.Wagon or Kind.Suv){float d=p.roofEnd+span*.24f;Bars(V(belt-.03f,Shoulder(d)+.02f,d),V(r-.03f,y,d),.06f,.09f,col);}
        }else if(kind==Kind.Hatch){float d=p.roofEnd+span*.36f;Bars(V(belt-.03f,Shoulder(d)+.02f,d),V(r-.03f,y,d),.07f,.16f,col);}
        // Roof: a shallow tray with rounded edges and a headliner underneath.
        float top=p.height,f0=p.screenTop+.05f,f1=p.screenTop-.12f,e0=p.roofEnd-.05f,e1=p.roofEnd+.12f,q=r-.13f;
        string lid=kind==Kind.Taxi?paint:kind==Kind.Cruiser?"d9d6cb":col;
        Pair(V(r,y-.01f,e0),V(q,top,e1),V(q,top,f1),V(r,y-.01f,f0),lid);
        Tri4(V(-r,y-.01f,f0),V(r,y-.01f,f0),V(q,top,f1),V(-q,top,f1),lid);
        Tri4(V(-q,top,e1),V(q,top,e1),V(r,y-.01f,e0),V(-r,y-.01f,e0),lid);
        Tri4(V(-q,top,f1),V(q,top,f1),V(q,top,e1),V(-q,top,e1),lid);
        Tri4(V(-r,y-.012f,e0),V(r,y-.012f,e0),V(r,y-.012f,f0),V(-r,y-.012f,f0),"a39a88");
        // Rubber round the openings makes the missing glass read as a window rolled down.
        Bar(V(-belt+.03f,by,bz),V(belt-.03f,by,bz),.05f,.05f,Dark);
        Bar(V(-r+.05f,y-.03f,p.screenTop+.01f),V(r-.05f,y-.03f,p.screenTop+.01f),.04f,.04f,Dark);
        if(kind!=Kind.Van)Bar(V(-belt+.03f,ry,rz),V(belt-.03f,ry,rz),.05f,.05f,Dark);
        Bars(V(belt-.005f,Shoulder(rz)+.04f,rz+.05f),V(belt-.005f,Shoulder(bz)+.04f,bz-.05f),.03f,.03f,Dark);
        // Bulkhead behind the seats of the box truck.
        if(kind==Kind.Box){Tri4(V(belt,ry,rz),V(-belt,ry,rz),V(-r,y,p.roofEnd),V(r,y,p.roofEnd),"5a5650");Tri4(V(r,y,p.roofEnd),V(-r,y,p.roofEnd),V(-belt,ry,rz),V(belt,ry,rz),col);}
    }
    // Where the driver sits. US cars, so the left side, which is -X when the nose points to +Z.
    public static Vector3 Seat(Kind k)=>V(-Plans[k].width*.225f,k is Kind.Van or Kind.Box?.86f:k==Kind.Suv?.7f:.52f,Plans[k].screenTop-(k is Kind.Van or Kind.Box?.36f:.34f));
    public static float Ceiling(Kind k)=>Plans[k].height-.12f;
    void Inside(){
        var s=Seat(kind);
        float floor=s.y-.2f,dash=p.windshield-.12f,dy=Shoulder(p.windshield)-.03f,w=half*.84f;
        float back=kind==Kind.Box?p.backlight:p.backlight-.02f;
        Tri4(V(-w,floor,back),V(-w,floor,p.windshield+.05f),V(w,floor,p.windshield+.05f),V(w,floor,back),"3f3b3a");
        Tri4(V(w,floor,p.windshield+.05f),V(-w,floor,p.windshield+.05f),V(-w,dy,p.windshield+.05f),V(w,dy,p.windshield+.05f),Dark);
        if(kind!=Kind.Van&&kind!=Kind.Box)Tri4(V(-w,floor,back),V(w,floor,back),V(w,dy,back),V(-w,dy,back),Dark);
        Block(V(0,dy-.09f,dash),V(w*1.96f,.2f,.3f),"4b4a50");
        Block(V(s.x,dy+.02f,dash-.04f),V(.36f,.07f,.16f),Dark);
        string cloth=kind==Kind.Cruiser?"3a3f4a":kind==Kind.Taxi?"3f3a38":Cloth;
        foreach(float x in new[]{s.x,-s.x}){
            Block(V(x,s.y-.06f,s.z+.06f),V(.5f,.13f,.52f),cloth);
            Block(V(x,s.y+.24f,s.z-.25f),V(.48f,.56f,.12f),cloth,0,-10);
        }
        // Steering wheel, eight short bars.
        var hub=V(s.x,dy+.03f,dash-.27f);var tilt=Quaternion.Euler(-24,0,0);
        for(int i=0;i<8;i++){
            float a=i*PI/4,b=a+PI/4;
            Bar(hub+tilt*V(Cos(a)*.17f,Sin(a)*.17f,0),hub+tilt*V(Cos(b)*.17f,Sin(b)*.17f,0),.03f,.03f,Dark);
        }
        Bar(hub+tilt*V(-.17f,0,0),hub+tilt*V(.17f,0,0),.03f,.025f,Dark);Bar(hub,hub+tilt*V(0,0,.24f),.04f,.04f,Dark);
        if(p.rear2&&kind!=Kind.Van){
            float z=Max(p.roofEnd+.05f,p.backlight+.32f);
            Block(V(0,s.y-.04f,z+.2f),V(w*1.7f,.14f,.5f),cloth);Block(V(0,s.y+.22f,z-.1f),V(w*1.7f,.52f,.12f),cloth,0,-12);
        }
        if(kind==Kind.Cruiser)for(int i=-3;i<=3;i++)Bar(V(i*.2f,s.y+.4f,s.z-.4f),V(i*.18f,p.height-.13f,s.z-.44f),.02f,.02f,Metal);
    }
    void Details(float a,float b){
        // Door cuts, handles, mirrors, a belt line and a rubbing strip.
        float seam=(p.screenTop+p.roofEnd)*.5f+.12f,fore=p.windshield-.12f;
        if(kind is Kind.Hatch or Kind.Coupe or Kind.Gt)seam=p.roofEnd+(p.screenTop-p.roofEnd)*.2f;
        if(kind==Kind.Van)seam=.18f;
        if(kind==Kind.Box)seam=p.backlight+.12f;
        foreach(float z in new[]{fore,seam}){
            if(Under(z)>Sill+.05f)continue;
            float w=Flank(z);Bars(V(w*.96f+.004f,Sill+.04f,z),V(w+.004f,p.wheel*2+.1f,z),.014f,.014f,Dark);Bars(V(w+.003f,p.wheel*2+.1f,z),V(w*.94f+.006f,Shoulder(z)-.01f,z),.014f,.014f,Dark);
        }
        Blocks(V(half*.975f,Shoulder(seam)-.09f,seam+.17f),V(.03f,.035f,.15f),Metal);
        if(p.four)Blocks(V(half*.975f,Shoulder(seam)-.09f,seam-.66f),V(.03f,.035f,.15f),Metal);
        float strip=p.wheel*2+.05f,len=(p.front-p.rear)-2*(p.wheel+.12f),centre=(p.front+p.rear)*.5f;
        if(kind is Kind.Sedan or Kind.Wagon or Kind.Taxi or Kind.Suv)Blocks(V(half+.002f,strip,centre),V(.028f,.05f,len),Trim);
        Blocks(V(half*.86f+.12f,Shoulder(fore)+.12f,fore-.02f),V(.2f,.14f,.1f),kind is Kind.Hatch or Kind.Van or Kind.Box?Trim:paint);
        Blocks(V(half*.86f+.12f,Shoulder(fore)+.12f,fore-.074f),V(.16f,.1f,.012f),"b8cdd2");
        // Exhaust and a hubcap's worth of dents.
        Block(V(half*.55f,.27f,a+.02f),V(.07f,.06f,.22f),Metal);
        if(kind==Kind.Taxi){
            Block(V(0,p.height+.07f,(p.screenTop+p.roofEnd)*.5f),V(.62f,.17f,.26f),"f4ead0",lit?5:0);
            Block(V(0,p.height+.07f,(p.screenTop+p.roofEnd)*.5f),V(.42f,.07f,.275f),"33343c");
            // Checker line along the doors.
            for(int i=0;i<14;i++){float z=p.rear+p.wheel+.2f+i*.125f;if(z<p.front-p.wheel-.2f)Blocks(V(half+.004f,strip+.1f+(i%2)*.05f,z),V(.012f,.05f,.125f),"2d2f38");}
        }
        if(kind==Kind.Cruiser){
            float z=(p.screenTop+p.roofEnd)*.5f+.1f;
            Block(V(0,p.height+.03f,z),V(1.12f,.05f,.2f),Dark);
            Block(V(-.31f,p.height+.1f,z),V(.46f,.1f,.18f),"4a78d8",lit?5:0);Block(V(.31f,p.height+.1f,z),V(.46f,.1f,.18f),"d6473c",lit?5:0);
            Block(V(0,p.height+.09f,z),V(.14f,.08f,.16f),"e8e4d8");
            Bars(V(.5f,.34f,b+.1f),V(.5f,.78f,b+.13f),.06f,.06f,Dark);Bar(V(-.6f,.72f,b+.13f),V(.6f,.72f,b+.13f),.05f,.05f,Dark);
        }
        if(kind is Kind.Wagon or Kind.Suv){
            Bars(V(RoofHalf-.16f,p.height+.05f,p.roofEnd+.2f),V(RoofHalf-.16f,p.height+.05f,p.screenTop-.2f),.035f,.035f,Trim);
            for(int i=0;i<2;i++)Bar(V(-RoofHalf+.16f,p.height+.05f,p.roofEnd+.35f+i*.9f),V(RoofHalf-.16f,p.height+.05f,p.roofEnd+.35f+i*.9f),.035f,.035f,Trim);
            if(kind==Kind.Wagon){Block(V(-.12f,p.height+.17f,p.roofEnd+.75f),V(.7f,.22f,.95f),"8a5f3f");Block(V(-.12f,p.height+.17f,p.roofEnd+.75f),V(.72f,.05f,.97f),"3a3230");}
        }
        if(kind==Kind.Gt){Block(V(0,p.tail+.24f,a+.22f),V(half*1.75f,.035f,.26f),paint,0,6);Blocks(V(half*.66f,p.tail+.13f,a+.24f),V(.04f,.2f,.12f),Trim);}
        if(kind==Kind.Van){
            for(int i=0;i<3;i++)Blocks(V(half*.86f+.0f,1.36f+i*.2f,-1.1f),V(.03f,.02f,1.9f),Trim);
            Bars(V(.55f,p.height+.09f,-2.0f),V(.55f,p.height+.09f,.7f),.05f,.05f,Metal);for(int i=0;i<6;i++)Bar(V(-.55f,p.height+.09f,-1.8f+i*.45f),V(.55f,p.height+.09f,-1.8f+i*.45f),.035f,.035f,Metal);
        }
    }
    void Cargo(){
        float z0=-3.1f,z1=.78f,w=half*1.03f,y0=.78f,y1=2.92f,mz=(z0+z1)*.5f;
        Block(V(0,(y0+y1)*.5f,mz),V(w*2,y1-y0,z1-z0),"cfc8b6");
        Block(V(0,y0-.03f,mz),V(w*2.02f,.09f,z1-z0+.04f),Trim);
        foreach(float y in new[]{y0+.09f,y1})Blocks(V(w,y,mz),V(.05f,.08f,z1-z0+.03f),Metal);
        foreach(float z in new[]{z0,z1})Blocks(V(w-.01f,(y0+y1)*.5f,z),V(.06f,y1-y0,.06f),Metal);
        Blocks(V(w+.006f,1.95f,mz),V(.012f,.62f,2.7f),paint);Blocks(V(w+.013f,1.95f,mz-.3f),V(.012f,.16f,1.6f),"efe8d6");Blocks(V(w+.013f,1.72f,mz-.62f),V(.012f,.07f,.95f),"efe8d6");
        Block(V(0,(y0+y1)*.5f,z0-.02f),V(w*1.86f,y1-y0-.14f,.03f),"b9b2a1");for(int i=1;i<6;i++)Block(V(0,y0+i*.34f,z0-.04f),V(w*1.86f,.02f,.012f),"8d8778");
    }
}
