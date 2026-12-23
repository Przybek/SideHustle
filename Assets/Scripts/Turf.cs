using UnityEngine;
using System.Collections.Generic;
using static Scenery;
using static UnityEngine.Mathf;

// Lawns inside the level street grid. Each one is a sheet of one metre cells with worn trails, bald patches, low mounds,
// a ragged edge over the paving, tufts and fallen leaves. Runs after the seeded town is finished and draws no Random numbers.
public partial class Scenery {
    sealed class Green{
        public float x,z,w,d,top=.128f,roll,rough=.05f,mown=1;
        public readonly List<Vector4> trails=new List<Vector4>(),mounds=new List<Vector4>(),bald=new List<Vector4>(),level=new List<Vector4>(),paved=new List<Vector4>();
        public Vector4 pond;
        public readonly List<Vector3> trees=new List<Vector3>();
    }
    readonly Dictionary<Collider,Green> greens=new Dictionary<Collider,Green>();
    Meadow meadow;
    // Moves the grass along with the camera of this machine.
    public void Graze(Vector3 eye,bool now=false){
        if(!Meadow.enabled||!root)return;
        if(meadow==null)meadow=new Meadow(root,Sward,Growth);
        meadow.Follow(eye,now);
    }
    // How much of the ground is covered with grass at a place, and how tall it stands.
    Vector2 Growth(float x,float z,RaycastHit hit){
        if(!greens.TryGetValue(hit.collider,out var g)&&!landscapes.Contains(hit.collider)){
            // The slab under a lawn may lie a finger higher than the dips in the sheet. That is still lawn.
            if(hit.point.y>.18f)return Vector2.zero;
            foreach(var q in greens.Values)if(Abs(x-q.x)<q.w*.5f-.4f&&Abs(z-q.z)<q.d*.5f-.4f&&Abs(hit.point.y-q.top)<.05f)g=q;
            if(g==null)return Vector2.zero;
        }
        if(g!=null){
            float wear=Trodden(g,x,z);foreach(var r in g.paved)if(Beyond(r,x,z)<-.45f)return Vector2.zero;
            float rim=9;foreach(var r in g.paved)rim=Min(rim,Beyond(r,x,z));foreach(var b in g.bald)rim=Min(rim,Abs(Sqrt((x-b.x)*(x-b.x)+(z-b.y)*(z-b.y))-b.z));
            return new Vector2(Clamp01(1.75f-wear*1.7f),Lerp(1.35f,1,g.mown)*(.78f+.5f*Wave(x,z,.2f,8))*Lerp(2.15f,1,SmoothStep(0,1,InverseLerp(.1f,1.9f,rim))));
        }
        if(x>550&&x<889&&z> -265&&z<425||x> -328&&x<409&&z>=340&&z<551)return Vector2.zero;
        var map=Region.Surface.GetPixelBilinear((x-Region.West)/Region.Width,(z-Region.South)/Region.Depth);
        float road=0;for(int i=0;i<4;i++)road+=.25f*Region.Surface.GetPixelBilinear((x+(i%2==0?1.7f:-1.7f)-Region.West)/Region.Width,(z+(i<2?1.7f:-1.7f)-Region.South)/Region.Depth).r;
        float cover=(1-InverseLerp(.1f,.36f,Max(road,map.r)))*(1-InverseLerp(.05f,.2f,map.b));
        if(Abs(x-Region.Channel(z))<38)return Vector2.zero;
        return new Vector2(cover,.75f+.95f*Wave(x,z,.06f,10));
    }
    static float Wave(float x,float z,float f,float salt)=>Clamp01(PerlinNoise(x*f+517+salt*13.7f,z*f+811+salt*7.3f));
    // Colour of living grass at a place, shared by the parks, the yards and the open country.
    static Color Sward(float x,float z){
        var c=Color.Lerp(C("3f662a"),C("5d7936"),SmoothStep(0,1,Wave(x,z,.03f,1)));
        return Color.Lerp(c,C("716b44"),SmoothStep(.6f,.88f,Wave(x,z,.12f,2))*.45f);
    }
    static float Beyond(Vector4 r,float x,float z){
        float a=Abs(x-r.x)-r.z,b=Abs(z-r.y)-r.w;
        return a>0&&b>0?Sqrt(a*a+b*b):Max(a,b);
    }
    static float Along(Vector4 s,float x,float z){
        float ax=s.z-s.x,az=s.w-s.y,u=Clamp01(((x-s.x)*ax+(z-s.y)*az)/Max(.01f,ax*ax+az*az));
        float dx=x-s.x-ax*u,dz=z-s.y-az*u;return Sqrt(dx*dx+dz*dz);
    }
    // Rise of the lawn above its level parts. Trees, props and the collider all read it from here.
    float Lift(Green g,float x,float z){
        float edge=Min(g.w*.5f-Abs(x-g.x),g.d*.5f-Abs(z-g.z)),free=SmoothStep(0,1,InverseLerp(.8f,5,edge));
        foreach(var r in g.level)free*=SmoothStep(0,1,InverseLerp(.2f,3.2f,Beyond(r,x,z)));
        float y=g.roll*Wave(x,z,.085f,3)*free;
        foreach(var s in g.mounds){
            float q=((x-s.x)*(x-s.x)+(z-s.y)*(z-s.y))/(s.z*s.z);
            if(q<1)y+=s.w*(1-q)*(1-q)*Min(1,free*1.6f);
        }
        if(g.pond.z>0){
            float e=Sqrt((x-g.pond.x)*(x-g.pond.x)/(g.pond.z*g.pond.z)+(z-g.pond.y)*(z-g.pond.y)/(g.pond.w*g.pond.w))+(Wave(x,z,.3f,4)-.5f)*.16f;
            if(e<1.95f){
                float bank=e<1.2f?SmoothStep(0,.4f,InverseLerp(.76f,1.2f,e)):SmoothStep(.4f,0,InverseLerp(1.2f,1.95f,e));
                y=e<1.2f?bank:Max(bank,y);
            }
        }
        return y;
    }
    // 0 is full grass, 1 is bare trodden earth.
    float Trodden(Green g,float x,float z){
        float bend=(Wave(x,z,.16f,5)-.5f)*2.6f,wear=0;
        foreach(var s in g.trails)wear=Max(wear,1-InverseLerp(.3f,1.35f,Along(s,x+bend,z-bend)));
        foreach(var b in g.bald){float q=Sqrt((x-b.x)*(x-b.x)+(z-b.y)*(z-b.y))/b.z;if(q<1)wear=Max(wear,b.w*(1-q*q));}
        foreach(var t in g.trees){float q=((x-t.x)*(x-t.x)+(z-t.z)*(z-t.z))/2.4f;if(q<1)wear=Max(wear,.8f*(1-q));}
        float edge=Min(g.w*.5f-Abs(x-g.x),g.d*.5f-Abs(z-g.z));
        wear=Max(wear,.5f*(1-InverseLerp(0,1.3f,edge)));
        foreach(var r in g.paved)wear=Max(wear,.42f*(1-InverseLerp(0,.9f,Beyond(r,x,z))));
        return Max(wear,SmoothStep(.68f,.86f,Wave(x,z,.1f,6))*.6f);
    }
    void Lay(Green g,bool solid){
        var v=new List<Vector3>();var n=new List<Vector3>();var c=new List<Color32>();var uv=new List<Vector2>();var ix=new List<int>();
        int nx=CeilToInt(g.w),nz=CeilToInt(g.d);float sx=g.w/nx,sz=g.d/nz;
        float Height(float x,float z){
            float edge=Min(g.w*.5f-Abs(x-g.x),g.d*.5f-Abs(z-g.z)),grain=Wave(x,z,.83f,7);
            float y=g.top+Lift(g,x,z)+g.rough*(grain-.5f);
            y-=.09f*(1-InverseLerp(0,.35f+1.3f*grain,edge));
            foreach(var r in g.paved){
                float off=Beyond(r,x,z);
                if(off<1.6f)y=Lerp(g.top-.07f,y+.045f*(1-InverseLerp(.3f,1.6f,off)),InverseLerp(-.7f,-.42f+.62f*grain,off));
            }
            return y;
        }
        for(int j=0;j<=nz;j++)for(int i=0;i<=nx;i++){
            float x=g.x-g.w*.5f+i*sx,z=g.z-g.d*.5f+j*sz;
            v.Add(V(x,Height(x,z),z));
            n.Add(V(Height(x-.5f,z)-Height(x+.5f,z),1,Height(x,z-.5f)-Height(x,z+.5f)).normalized);
            var tint=Sward(x,z);tint.a=1-Trodden(g,x,z);c.Add(tint);uv.Add(new Vector2(10,0));
        }
        for(int j=0;j<nz;j++)for(int i=0;i<nx;i++){
            int k=i+j*(nx+1);
            ix.Add(k);ix.Add(k+nx+1);ix.Add(k+1);ix.Add(k+1);ix.Add(k+nx+1);ix.Add(k+nx+2);
        }
        var t=Group("Lawn "+g.x+" / "+g.z,Vector3.zero);
        if(solid){
            var hull=new Mesh{name="Lawn hull"};hull.SetVertices(v);hull.SetTriangles(ix,0);
            var floor=t.gameObject.AddComponent<MeshCollider>();floor.sharedMesh=hull;greens[floor]=g;
        }
        void Leaf(Vector3 a,Vector3 b,Vector3 tip,Color tint,float sway,int kind){
            for(int side=0;side<2;side++){
                int o=v.Count;v.Add(a);v.Add(b);v.Add(tip);
                for(int q=0;q<3;q++){n.Add(Vector3.up);c.Add(q<2&&kind==8?tint*.72f:tint);uv.Add(new Vector2(kind,q==2?sway:0));}
                ix.Add(o);ix.Add(o+1+side);ix.Add(o+2-side);
            }
        }
        int tufts=(int)(g.w*g.d*.1f);
        for(int j=0;j<tufts;j++){
            float x=g.x+(Rnd(g.x+j*1.7f,g.z,21)-.5f)*(g.w-.6f),z=g.z+(Rnd(g.x,g.z+j*2.3f,22)-.5f)*(g.d-.6f);
            bool hidden=false;float rim=9;
            foreach(var r in g.paved){float off=Beyond(r,x,z);hidden|=off<.1f;rim=Min(rim,off);}
            if(hidden)continue;
            float wear=Trodden(g,x,z);if(wear>.55f&&Rnd(x,z,23)<.85f)continue;
            // The mower misses what grows against trunks, kerbs and the edge.
            foreach(var p in g.trees)rim=Min(rim,Sqrt((x-p.x)*(x-p.x)+(z-p.z)*(z-p.z))-.45f);
            rim=Min(rim,Min(g.w*.5f-Abs(x-g.x),g.d*.5f-Abs(z-g.z)));
            float tall=Lerp(.36f,.12f+.05f*(1-g.mown),InverseLerp(.2f,1.5f,rim))*(.7f+.7f*Rnd(x,z,24))*(1.6f-.6f*g.mown);
            var foot=V(x,Height(x,z)-.02f,z);var tint=Color.Lerp(Sward(x,z),C("a29a62"),Rnd(x,z,25)*.45f);
            for(int b=0;b<5;b++){
                float a=Rnd(x,z,30+b)*6.283f,lean=.25f+.5f*Rnd(x,z,40+b),h=tall*(.6f+.5f*Rnd(x,z,50+b));
                var way=V(Cos(a),0,Sin(a));var wide=V(-way.z,0,way.x)*(.018f+h*.055f);var root=foot+way*.06f;
                Leaf(root-wide,root+wide,root+way*(h*lean)+Vector3.up*h,tint,h*.5f,8);
            }
            if(j%19==0&&wear<.3f){
                var head=foot+Vector3.up*(tall*.8f+.05f);var q=Rnd(x,z,60)<.6f?C("bfa03c"):C("c9c6b4");
                Leaf(head+V(-.035f,0,-.03f),head+V(0,.012f,.045f),head+V(.035f,0,-.03f),q,0,0);
            }
        }
        foreach(var p in g.trees)for(int j=0;j<16;j++){
            float a=Rnd(p.x+j,p.z,70)*6.283f,r=.6f+3.6f*Rnd(p.x,p.z+j,71),x=p.x+Cos(a)*r,z=p.z+Sin(a)*r,q=Rnd(x,z,72)*6.283f;
            if(Abs(x-g.x)>g.w*.5f-.5f||Abs(z-g.z)>g.d*.5f-.5f)continue;
            float roof=0;foreach(var s in g.paved)if(Beyond(s,x,z)<.4f)roof=.165f;
            var at=V(x,Max(roof,Height(x,z)+.018f),z);var way=V(Cos(q),0,Sin(q))*.07f;var wide=V(-way.z,0,way.x)*.62f;
            Leaf(at-way,at+wide+Vector3.up*.015f,at+way,C(j%3==0?"7d5c31":j%3==1?"6b4d2c":"8d7137"),0,0);
        }
        var mesh=new Mesh{name=t.name};if(v.Count>65534)mesh.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
        mesh.SetVertices(v);mesh.SetNormals(n);mesh.SetColors(c);mesh.SetUVs(0,uv);mesh.SetTriangles(ix,0);mesh.UploadMeshData(true);
        t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
        var r2=t.gameObject.AddComponent<MeshRenderer>();r2.sharedMaterial=townMat;r2.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
    }
    // Finds the trees that already stand on a lawn and sets them on the raised ground.
    void Rooted(Green g,bool settle){
        g.trees.Clear();
        foreach(var cell in groves.Values)for(int i=0;i<cell.trees.Count;i++){
            var s=cell.trees[i];
            if(Abs(s.at.x-g.x)>g.w*.5f||Abs(s.at.z-g.z)>g.d*.5f)continue;
            if(settle){s.at.y+=Lift(g,s.at.x,s.at.z);cell.trees[i]=s;}
            g.trees.Add(s.at);
        }
    }
    // The emptiest place on a lawn that is big enough, away from the paths and everything already standing.
    bool Room(Green g,float rx,float rz,List<Vector4> taken,out Vector2 best){
        best=default;float score=.35f;
        for(float x=g.x-g.w*.5f+rx+1.4f;x<=g.x+g.w*.5f-rx-1.4f;x+=.5f)for(float z=g.z-g.d*.5f+rz+1.2f;z<=g.z+g.d*.5f-rz-1.2f;z+=.5f){
            float room=9;
            foreach(var r in g.level)room=Min(room,Beyond(r,x,z)-Min(rx,rz)-Max(0,(Abs(x-r.x)-r.z>Abs(z-r.y)-r.w?rx:rz)-Min(rx,rz)));
            foreach(var t in g.trees){
                float dx=Max(0,Abs(x-t.x)-rx),dz=Max(0,Abs(z-t.z)-rz);room=Min(room,Sqrt(dx*dx+dz*dz)-.45f);
            }
            foreach(var t in taken){float dx=Max(0,Abs(x-t.x)-rx-t.z),dz=Max(0,Abs(z-t.y)-rz-t.w);room=Min(room,Sqrt(dx*dx+dz*dz));}
            if(room>score){score=room;best=new Vector2(x,z);}
        }
        return score>.35f;
    }
    void BuildLawns(){
        ParkGrounds(40,96,60,44,0,true);ParkGrounds(-120,-32,60,44,1,true);ParkGrounds(120,-160,60,44,2,true);ParkGrounds(-200,224,60,44,3,true);
        int k=0;
        foreach(var b in Region.Data.plots)if(b.kind==3)ParkGrounds(b.x,b.z,b.w-1.2f,b.d-5.2f,(k++*3+2)%4,false);
        foreach(int z in new[]{-32,-96}){
            var g=new Green{x=280,z=z,w=62.6f,d=46.6f,top=.13f,mown=.5f};
            if(z==-32){
                g.paved.Add(new Vector4(280,-32,9.2f,9.2f));
                g.trails.Add(new Vector4(299,-17,299,-8));g.trails.Add(new Vector4(261,-47,261,-56));
                g.trails.Add(new Vector4(280,-22,276,-8));g.trails.Add(new Vector4(290,-36,299,-28));
            }else{
                for(int j=-1;j<=1;j++)for(int s=-1;s<=1;s+=2)g.trails.Add(new Vector4(280+j*20,z+s*14,280+j*20,z+s*24));
                g.trails.Add(new Vector4(251,z-1,309,z+1));
            }
            Rooted(g,false);Lay(g,true);
        }
        // The plot that is for sale: rough ground that has been driven over, level enough to build on.
        var lot=new Green{x=280,z=-32,w=19,d=19,top=.14f,rough=.02f,mown=.2f};
        lot.trails.Add(new Vector4(276.5f,-22,277.5f,-36));lot.trails.Add(new Vector4(278.6f,-22,279.6f,-37));
        lot.bald.Add(new Vector4(284,-36,4.5f,1));lot.bald.Add(new Vector4(275,-39,2.6f,.8f));
        Lay(lot,true);
    }
    void ParkGrounds(float x,float z,float w,float d,int theme,bool market){
        var g=new Green{x=x,z=z,w=w+1,d=d+1,roll=.5f};
        float across=market?2:2.3f,along=market?2.5f:2.3f;
        g.paved.Add(new Vector4(x,z,w*.5f+3,across));g.paved.Add(new Vector4(x,z,along,d*.5f+3));
        g.level.Add(new Vector4(x,z,w*.5f+3,6.2f));g.level.Add(new Vector4(x,z,along+.6f,d*.5f+3));
        if(market){g.paved.Add(new Vector4(x,z,2.6f,2.6f));g.bald.Add(new Vector4(x+18,z-5.4f,4.2f,.9f));g.bald.Add(new Vector4(x-14.7f,z+4,4.6f,.85f));}
        float seat=market?8:7;
        for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2)g.bald.Add(new Vector4(x+seat*i,z+j*2.6f,2.1f,.9f));
        // Short cuts that people have walked into the grass.
        float hx=w*.5f,hz=d*.5f;
        g.trails.Add(new Vector4(x-hx,z+hz,x-3,z+3));g.trails.Add(new Vector4(x+hx,z-hz,x+3,z-3));
        if(theme%2==0)g.trails.Add(new Vector4(x+hx,z+hz*.55f,x+3,z+5));else g.trails.Add(new Vector4(x-hx,z-hz*.6f,x-3,z-6));
        Rooted(g,false);
        var taken=new List<Vector4>();Vector2 p;
        Vector2 main=default,table=default,second=default;
        float rx=theme==2?6.2f:theme==1?5.6f:theme==0?4.2f:6.4f,rz=theme==2?5.4f:theme==1?4.2f:theme==0?4.2f:6;
        bool centre=Room(g,rx,rz,taken,out main);
        if(!centre&&(centre=Room(g,rx*=.8f,rz*=.8f,taken,out main))==false)theme=-1;
        if(centre){
            taken.Add(new Vector4(main.x,main.y,rx,rz));
            if(theme==2)g.pond=new Vector4(main.x,main.y,rx*.72f,rz*.72f);
            else if(theme==3)g.mounds.Add(new Vector4(main.x,main.y,rx+1.4f,1.45f));
            else g.level.Add(new Vector4(main.x,main.y,rx-.6f,rz-.6f));
            if(theme!=3&&theme!=2)g.bald.Add(new Vector4(main.x,main.y,rx+1.5f,1));
            float gate=main.x>x?x+along:x-along;
            g.trails.Add(new Vector4(main.x+(gate-main.x)*.35f,main.y,gate,main.y+(z-main.y)*.25f));
        }
        bool eat=Room(g,2.6f,2.2f,taken,out table);
        if(eat){taken.Add(new Vector4(table.x,table.y,2.6f,2.2f));g.level.Add(new Vector4(table.x,table.y,1.6f,1.4f));g.bald.Add(new Vector4(table.x,table.y,2.9f,.95f));}
        if(Room(g,4,4,taken,out second)){taken.Add(new Vector4(second.x,second.y,4,4));g.mounds.Add(new Vector4(second.x,second.y,5.2f,.75f));}
        Rooted(g,true);Lay(g,true);
        m.Begin(Group("Park "+x+" / "+z,Vector3.zero),townMat);
        if(centre){
            if(theme==0)Bandstand(main.x,main.y);else if(theme==1)Playground(main.x,main.y);else if(theme==2)Pond(g);
            else for(int i=0;i<3;i++)Grow(flora.rocks[i],V(main.x+1.1f*i-1.2f,.1f+Lift(g,main.x+1.1f*i-1.2f,main.y+.4f*i)-.12f,main.y+.4f*i),i*77,Vector3.one*(.5f+.16f*i));
        }
        if(eat)PicnicTable(table.x,table.y,Rnd(table.x,table.y,3)*50-25);
        bool Free(float a,float b){foreach(var t in g.trees)if(Abs(t.x-a)<.9f&&Abs(t.z-b)<.9f)return false;foreach(var t in taken)if(Beyond(t,a,b)<.6f)return false;return true;}
        void Post(float a,float b,int s){if(Free(a,b))Lamp(a,b,s);}
        Post(x-11.4f,z-3.2f,1);Post(x+11.4f,z+3.2f,-1);Post(x-along-.7f,z+13,1);Post(x+along+.7f,z-13,-1);
        for(int s=-1;s<=1;s+=2)if(Free(x+10.3f*s,z+3.3f*s))ParkBin(x+10.3f*s,z+3.3f*s);
        // Shrubs in loose groups along the outer edge, never across a trail.
        for(int j=0;j<26;j++){
            float a=x+(Rnd(x+j*3,z,81)-.5f)*(w-3),b=z+(Rnd(x,z+j*5,82)-.5f)*(d-3);
            if(Wave(a,b,.14f,9)<.47f||Beyond(g.level[0],a,b)<1.4f||Beyond(g.level[1],a,b)<1.4f||Trodden(g,a,b)>.4f)continue;
            bool blocked=false;foreach(var t in taken)blocked|=Beyond(t,a,b)<.7f;
            if(!blocked)Undergrowth(a,b,.75f+.5f*Rnd(a,b,83),j%3==0?2:j%3==1?1:0,.09f+Lift(g,a,b));
        }
        m.Finish();
    }
    void ParkBin(float x,float z){
        m.Ring(V(x,.13f,z),.78f,.24f,.29f,"3d4a40",9);m.Ring(V(x,.91f,z),.05f,.31f,.31f,"2b332d",9);m.Ring(V(x,.93f,z),.02f,.22f,.01f,"15181a",9);
        m.Solid(V(x,.55f,z),V(.54f,.86f,.54f));
        for(int j=0;j<4;j++)Tilted(x+.42f*Cos(j*2.1f+x),.145f,z+.42f*Sin(j*2.1f+x),.11f,.02f,.08f,j%2==0?"b9b3a4":"8b5f3a",0,j*50);
    }
    void PicnicTable(float x,float z,float yaw){
        m.Place(x,.13f,z,yaw);
        for(int i=-2;i<=2;i++)m.Block(i*.16f,.76f,0,.145f,.045f,1.9f,i%2==0?"7b6248":"6d563f",16);
        for(int s=-1;s<=1;s+=2){
            m.Block(s*.72f,.46f,0,.27f,.045f,1.9f,"6f5841",16);
            m.Rod(V(-.62f,.02f,s*.66f),V(.2f,.74f,s*.66f),.04f,"5a4836");m.Rod(V(.62f,.02f,s*.66f),V(-.2f,.74f,s*.66f),.04f,"5a4836");
            m.Block(0,.41f,s*.66f,1.55f,.07f,.07f,"5a4836",16);m.Solid(V(s*.72f,.24f,0),V(.27f,.48f,1.9f));
        }
        m.Solid(V(0,.6f,0),V(.8f,.38f,1.9f));
        m.Block(.12f,.8f,.4f,.24f,.03f,.24f,"c9c1ab");Can(.2f,.785f,-.3f,.035f,.12f,"a33b30");
        m.Reset();
    }
    void Bandstand(float x,float z){
        const float R=3.4f;
        m.Ring(V(x,.1f,z),.5f,R+.12f,R,"7c756b",8);m.Ring(V(x,.6f,z),.012f,R,.01f,"8a7156",8);
        m.Ring(V(x,.1f,z),.26f,R+.62f,R+.58f,"8b8479",8);m.Ring(V(x,.36f,z),.01f,R+.58f,R,"8b8479",8);
        for(int i=0;i<2;i++){
            var o=Group("Bandstand floor",V(x,.35f,z),i*45,m.Root).gameObject;
            o.AddComponent<BoxCollider>().size=V(R*1.42f,.5f,R*1.42f);
            var low=o.AddComponent<BoxCollider>();low.center=V(0,-.12f,0);low.size=V((R+.58f)*1.42f,.26f,(R+.58f)*1.42f);
        }
        for(int i=0;i<8;i++){
            float a=PI*(i+.5f)/4,b=PI*(i+1.5f)/4;var p=V(x+Cos(a)*(R-.28f),0,z+Sin(a)*(R-.28f));var q=V(x+Cos(b)*(R-.28f),0,z+Sin(b)*(R-.28f));
            m.Rod(p+Vector3.up*.6f,p+Vector3.up*3.2f,.075f,"d8d2c2");m.Solid(p+Vector3.up*1.9f,V(.18f,2.6f,.18f));
            m.Rod(p+Vector3.up*3.16f,q+Vector3.up*3.16f,.09f,"d8d2c2");
            if(i==5||i==1)continue;
            m.Rod(p+Vector3.up*1.5f,q+Vector3.up*1.5f,.045f,"d8d2c2");m.Rod(p+Vector3.up*.82f,q+Vector3.up*.82f,.03f,"d8d2c2");
            for(int j=1;j<7;j++){var e=Vector3.Lerp(p,q,j/7f);m.Rod(e+Vector3.up*.8f,e+Vector3.up*1.5f,.018f,"c4bdac");}
            var rail=Group("Rail",(p+q)*.5f+Vector3.up*1.05f,-(a+b)*.5f*Rad2Deg+90,m.Root).gameObject;rail.AddComponent<BoxCollider>().size=V((q-p).magnitude,.9f,.1f);
        }
        m.Ring(V(x,3.2f,z),1.15f,R+.42f,.5f,"4f5e55",8);m.Ring(V(x,3.17f,z),.03f,R+.4f,R+.42f,"3d4842",8);m.Ring(V(x,3.19f,z),.01f,.01f,R+.4f,"9c8f78",8);
        m.Ring(V(x,4.35f,z),.42f,.5f,.42f,"d8d2c2",8);m.Ring(V(x,4.77f,z),.5f,.58f,.02f,"4f5e55",8);
        lampSpots.Add(V(x,3,z));
    }
    void Playground(float x,float z){
        // Bark chippings kept in by sleepers.
        m.Block(x,.14f,z,10.2f,.03f,7.6f,"76593d",11);
        for(int s=-1;s<=1;s+=2){m.Block(x,.19f,z+3.85f*s,10.5f,.17f,.17f,"6a5540",16);m.Block(x+5.18f*s,.19f,z,.17f,.17f,7.6f,"6a5540",16);}
        // Swings
        float a=x-2.5f,b=z+.5f;const string frame="3f6474",worn="a8553a";
        for(int s=-1;s<=1;s+=2){
            m.Rod(V(a+1.75f*s,.12f,b-.95f),V(a+1.55f*s,2.45f,b),.05f,frame);m.Rod(V(a+1.75f*s,.12f,b+.95f),V(a+1.55f*s,2.45f,b),.05f,frame);
            m.Solid(V(a+1.65f*s,1.2f,b),V(.16f,2.4f,1.1f));
            float push=s*.22f;
            for(int k=-1;k<=1;k+=2)m.Rod(V(a+.75f*s+.23f*k,2.43f,b),V(a+.75f*s+.23f*k,.62f,b+push),.012f,"8b8f90");
            m.Block(a+.75f*s,.6f,b+push,.5f,.045f,.2f,"2c2c2c");
        }
        m.Rod(V(a-1.6f,2.45f,b),V(a+1.6f,2.45f,b),.055f,frame);
        // Slide with a small tower
        float c=x+3.1f,e=z+1.6f;
        for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2)m.Rod(V(c+.55f*i,.12f,e+.55f*j),V(c+.55f*i,2.35f,e+.55f*j),.05f,worn);
        m.Block(c,1.35f,e,1.25f,.08f,1.25f,"7b6248",16);m.Solid(V(c,.75f,e),V(1.25f,1.28f,1.25f));
        m.Quad(V(c,1.33f-.58f,e-1.62f),V(0,.58f,1.02f),V(.3f,0,0),"8e989c");m.Quad(V(c,1.31f-.58f,e-1.62f),V(.3f,0,0),V(0,.58f,1.02f),"6d7679");
        for(int i=-1;i<=1;i+=2)m.Rod(V(c+.33f*i,.3f,e-2.64f),V(c+.33f*i,1.5f,e-.6f),.05f,"b2873a");
        Tilted(c,.72f,e-1.62f,.6f,.06f,2.36f,"8e989c",0,0,-29.6f);
        for(int i=0;i<5;i++)m.Rod(V(c-.45f,.3f+.23f*i,e+.72f),V(c+.45f,.3f+.23f*i,e+.72f),.025f,frame);
        for(int i=0;i<2;i++){var p=V(c+.62f,1.9f+.35f*i,e);m.Rod(p-Vector3.forward*.55f,p+Vector3.forward*.55f,.03f,frame);m.Rod(p-V(1.24f,0,.55f),p-V(1.24f,0,-.55f),.03f,frame);}
        // Seesaw and a spring rider
        m.Block(x-1.6f,.36f,z-2.4f,.16f,.5f,.3f,frame);Tilted(x-1.6f,.62f,z-2.4f,2.9f,.06f,.24f,worn,0,0,0,11);m.Solid(V(x-1.6f,.42f,z-2.4f),V(2.6f,.5f,.26f));
        m.Ring(V(x+1.2f,.13f,z-2.3f),.34f,.09f,.09f,"3a3d3f",7);m.Block(x+1.2f,.6f,z-2.3f,.62f,.28f,.2f,"4d7f58");m.Block(x+1.46f,.84f,z-2.3f,.2f,.26f,.18f,"4d7f58");m.Solid(V(x+1.2f,.5f,z-2.3f),V(.62f,.74f,.24f));
    }
    void Pond(Green g){
        const float level=.255f;var c=V(g.pond.x,level,g.pond.y);
        for(int i=0;i<22;i+=2){
            Vector3 At(int k){float a=-PI*k/11;return c+V(Cos(a)*g.pond.z*1.16f,0,Sin(a)*g.pond.w*1.16f);}
            m.Face(c,At(i),At(i+1),At(i+2),"47594c",14);
        }
        for(int i=0;i<34;i++){
            float a=Rnd(c.x+i,c.z,91)*6.283f,e=.93f+.2f*Rnd(c.x,c.z+i,92),x=c.x+Cos(a)*g.pond.z*e,z=c.z+Sin(a)*g.pond.w*e;
            if(Wave(x,z,.35f,11)<.42f&&i%5!=0)continue;
            if(i%5==0)Grow(flora.rocks[i%4],V(x,.05f+Lift(g,x,z),z),a*57,Vector3.one*(.28f+.3f*Rnd(x,z,93)));
            else Grow(flora.grass[i%5],V(x,.1f+Lift(g,x,z),z),a*57,V(.8f,1.35f,.8f)*(.8f+.4f*Rnd(x,z,94)),true);
        }
        // Lily pads
        for(int i=0;i<9;i++){
            float a=Rnd(c.x+i,c.z,95)*6.283f,e=.3f+.4f*Rnd(c.x,c.z+i,96);
            m.Ring(V(c.x+Cos(a)*g.pond.z*e,level+.006f,c.z+Sin(a)*g.pond.w*e),.008f,.17f+.1f*Rnd(c.x+i,c.z,97),.01f,i%2==0?"4e6338":"5d6d3d",7);
        }
    }
}
