using UnityEngine;
using System.Collections.Generic;
using static Scenery;
using static UnityEngine.Mathf;

// Trees and undergrowth, modelled in code once at start and shared by every copy in the world.
// Each shape has a full mesh for the near distance and a light one that is merged per 80 m cell for the far distance.
public sealed class Flora {
    public enum Kind{Oak,Maple,Birch,Pine,Spruce,Fir,Dead}
    public sealed class Shape{
        public Mesh mesh;public int tris;
        public Vector3[] v,n;public Color32[] c;public Vector2[] uv;public int[] ix; // the light version
    }
    readonly Dictionary<Kind,Shape[]> trees=new Dictionary<Kind,Shape[]>();
    public readonly Shape[] bushes=new Shape[4],ferns=new Shape[2],grass=new Shape[5],rocks=new Shape[4],logs=new Shape[2];
    // ---- mesh builder ----
    readonly List<Vector3> v=new List<Vector3>(),n=new List<Vector3>();
    readonly List<Color32> c=new List<Color32>();readonly List<Vector2> uv=new List<Vector2>();readonly List<int> ix=new List<int>();
    System.Random rng;
    float R(float a,float b)=>a+(b-a)*(float)rng.NextDouble();
    static Color32 Shade(Color k,float f)=>new Color(Clamp01(k.r*f),Clamp01(k.g*f),Clamp01(k.b*f),1);
    void Tri(Vector3 a,Vector3 b,Vector3 d,Color32 k,float kind,float sway,Vector3 bulge=default,float round=0){
        var f=Vector3.Cross(b-a,d-a);if(f.sqrMagnitude<1e-9f)return;f.Normalize();
        int i=v.Count;
        foreach(var p in new[]{a,b,d}){
            v.Add(p);n.Add(round>0?Vector3.Slerp(f,(p-bulge).normalized,round).normalized:f);c.Add(k);uv.Add(new Vector2(kind,sway*Clamp01(p.y*.16f)));
        }
        ix.Add(i);ix.Add(i+1);ix.Add(i+2);
    }
    void Limb(Vector3 a,Vector3 b,float r0,float r1,Color bark,int sides){
        var dir=(b-a).normalized;var u=Vector3.Cross(dir,Abs(dir.y)>.9f?Vector3.right:Vector3.up).normalized;var w=Vector3.Cross(dir,u);
        for(int i=0;i<sides;i++){
            float p=2*PI*i/sides,q=2*PI*(i+1)/sides;
            Vector3 x=u*Cos(p)+w*Sin(p),y=u*Cos(q)+w*Sin(q);
            var k=Shade(bark,.82f+.3f*(float)rng.NextDouble());
            Tri(a+x*r0,b+x*r1,b+y*r1,k,0,0);Tri(a+x*r0,b+y*r1,a+y*r0,k,0,0);
        }
    }
    // A bent stem in three pieces with a flare at the root. Returns points along it for branches to start from.
    Vector3[] Stem(float h,float r,float lean,float top,Color bark,int sides){
        float a=R(0,6.28f);var side=V(Cos(a),0,Sin(a))*lean;
        var p=new[]{V(0,-.35f,0),V(0,.32f,0),side*.25f+Vector3.up*h*.42f,side*.8f+V(Sin(a*3)*.12f,h*.74f,0),side+Vector3.up*h};
        float[] k={r*1.75f,r*1.08f,r*.88f,Lerp(r,top,.55f),top};
        for(int i=0;i<4;i++)Limb(p[i]-(p[i+1]-p[i]).normalized*(i>0?.06f:0),p[i+1],k[i]*(i>0?1.03f:1),k[i+1],bark,sides);
        return p;
    }
    static readonly Vector3[] ico=Ico();
    static readonly int[] icoTri={0,11,5,0,5,1,0,1,7,0,7,10,0,10,11,1,5,9,5,11,4,11,10,2,10,7,6,7,1,8,3,9,4,3,4,2,3,2,6,3,6,8,3,8,9,4,9,5,2,4,11,6,2,10,8,6,7,9,8,1};
    static Vector3[] Ico(){
        float t=(1+Sqrt(5))/2;var p=new[]{V(-1,t,0),V(1,t,0),V(-1,-t,0),V(1,-t,0),V(0,-1,t),V(0,1,t),V(0,-1,-t),V(0,1,-t),V(t,0,-1),V(t,0,1),V(-t,0,-1),V(-t,0,1)};
        for(int i=0;i<12;i++)p[i].Normalize();return p;
    }
    static float Lump(Vector3 d,float seed)=>.8f+.2f*Sin(d.x*3.1f+seed)*Cos(d.z*2.7f-seed*1.7f)+.13f*Sin(d.y*5.3f+d.x*4.1f+seed*2.3f)+.09f*Sin(d.z*8.7f+d.y*3.3f+seed);
    // A clump of leaves: a dented ball, paler on top, nearly black underneath where it shades itself.
    void Clump(Vector3 at,Vector3 size,Color leaf,float sway,bool rough=true){
        float seed=R(0,40);
        Vector3 P(Vector3 d){d.Normalize();return at+Vector3.Scale(d,size)*Lump(d,seed);}
        for(int i=0;i<icoTri.Length;i+=3){
            Vector3 a=ico[icoTri[i]],b=ico[icoTri[i+1]],d=ico[icoTri[i+2]];
            void Leaf(Vector3 x,Vector3 y,Vector3 z){
                var q=(x+y+z).normalized;
                float light=.66f+.36f*(q.y*.5f+.5f)+R(-.07f,.09f);
                Tri(P(x),P(y),P(z),Shade(leaf,light),8,sway,at,.42f);
            }
            if(!rough){Leaf(a,b,d);continue;}
            Vector3 ab=a+b,bd=b+d,da=d+a;
            Leaf(a,ab,da);Leaf(ab,b,bd);Leaf(da,bd,d);Leaf(ab,bd,da);
        }
        if(!rough)return;
        // Loose sprays break the outline
        for(int i=0;i<9;i++){
            var d=V(R(-1,1),R(-.5f,1),R(-1,1)).normalized;var p=P(d);var s=Vector3.Cross(d,V(R(-1,1),R(-1,1),R(-1,1))).normalized*size.x*.17f;
            var tip=p+d*size.x*R(.16f,.3f)+Vector3.down*.05f;var k=Shade(leaf,R(.8f,1.12f));
            Tri(p-s-d*.1f,tip,p+s-d*.1f,k,8,sway,at,.4f);Tri(p+s-d*.1f,tip,p-s-d*.1f,k,8,sway,at,.4f);
        }
    }
    void Card(Vector3 a,Vector3 b,Vector3 d,Color ka,Color kb,Color kd,float sway,Vector3 axis){
        var f=Vector3.Cross(b-a,d-a);if(f.sqrMagnitude<1e-9f)return;f.Normalize();
        int i=v.Count;var p=new[]{a,b,d};var k=new[]{ka,kb,kd};
        for(int j=0;j<3;j++){
            var away=p[j]-axis;away.y=Abs(away.x)+Abs(away.z);
            v.Add(p[j]);n.Add(f.y>0?Vector3.Slerp(f,away.normalized,.45f).normalized:f);c.Add(k[j]);uv.Add(new Vector2(8,sway*Clamp01(p[j].y*.16f)));
        }
        ix.Add(i);ix.Add(i+1);ix.Add(i+2);
    }
    // One bough of a conifer: a spine that sags outwards with ragged sprays on both sides, nearly black at the trunk and pale at the tips.
    void Bough(Vector3 at,float a,float len,float rise,float droop,float broad,Color leaf,float sway,int teeth){
        var d=V(Cos(a),0,Sin(a));var s=V(-d.z,0,d.x);
        Vector3 Spine(float t)=>at+d*len*t+Vector3.up*(rise*Sin(t*2.2f)-droop*t*t);
        Color Hue(float f,float tip)=>(Color)Shade(Color.Lerp(leaf,C("8a9658"),tip*.42f),f);
        var under=Spine(.5f)+Vector3.down*(.05f+droop*.12f);
        for(int side=-1;side<=1;side+=2){
            Vector3 last=Spine(.04f);
            for(int i=0;i<teeth;i++){
                float t0=.06f+.86f*i/teeth,t1=.06f+.86f*(i+1)/teeth,w=len*broad*(.35f+1.1f*t0)*(1.12f-t0)*R(.72f,1.28f);
                var p=Spine(t0);var q=Spine(t1);var apex=Spine(Min(1,t1+R(.02f,.14f)))+s*side*w*.86f+Vector3.down*w*R(.5f,.95f);
                Color kp=Hue(Lerp(.34f,.78f,t0),0),kq=Hue(Lerp(.34f,.86f,t1),t1*.4f),ka=Hue(Lerp(.86f,1.3f,t1)*R(.9f,1.1f),.35f+t1*.65f);
                if(side>0)Card(p,apex,q,kp,ka,kq,sway,at);else Card(p,q,apex,kp,kq,ka,sway,at);
                if(i==teeth-2||i==0&&teeth>3){var k=Hue(.3f,0);if(side>0)Card(under,apex,last,k,k,k,sway,at);else Card(under,last,apex,k,k,k,sway,at);last=apex;}
            }
        }
        var e=Spine(.92f);var end=Spine(1.06f)+Vector3.down*droop*.1f;var g=s*len*.075f;var bright=Hue(1.34f,1);var mid=Hue(.9f,.5f);
        Card(e+g,end,e-g,mid,bright,mid,sway,at);Card(e-g,end,e+g,Hue(.4f,0),Hue(.5f,0),Hue(.4f,0),sway,at);
    }
    // A bare dead branch low on the trunk.
    void Snag(Vector3 at,float a,float len,Color bark){
        var e=at+V(Cos(a)*len,-len*R(.05f,.3f),Sin(a)*len);Limb(at,e,.03f,.008f,bark,3);
        var m=Vector3.Lerp(at,e,.55f);Limb(m,m+V(Cos(a+.8f),-.2f,Sin(a+.8f))*len*.35f,.014f,.004f,bark,3);
    }
    static Vector3 On(Vector3[] p,float y){
        for(int i=1;i<p.Length;i++)if(y<=p[i].y)return Vector3.Lerp(p[i-1],p[i],InverseLerp(p[i-1].y,p[i].y,y));
        return p[p.Length-1];
    }
    Shape Conifer(Kind kind,int variant,Color leaf){
        bool pine=kind==Kind.Pine,fir=kind==Kind.Fir;
        var bark=C(pine?"4d3a2d":"3b3029");
        float h=pine?R(7.2f,8.8f):fir?R(7.4f,8.8f):R(6.8f,9.6f),wide=pine?R(1.7f,2.1f):fir?R(1.3f,1.55f):R(1.7f,2.2f);
        var p=Stem(h*.98f,pine?.17f:.145f,variant%3==1?R(.45f,.8f):R(.03f,.2f),.025f,bark,7);
        int tiers=pine?7:fir?10:8+variant%3;
        float from=h*(pine?R(.3f,.42f):fir?.13f:R(.15f,.26f)),thin=R(0,6.28f);bool lop=variant%2==1;
        // Dead branches under the living crown
        if(!fir)for(int i=0;i<(pine?6:variant%2==0?7:3);i++){float y=Lerp(h*.1f,from*1.02f,(i+R(.1f,.9f))/7);Snag(On(p,y),R(0,6.28f),R(.4f,.95f),C("5b5147"));}
        for(int i=0;i<tiers;i++){
            float u=i/(float)(tiers-1),y=Lerp(from,h*.955f,Pow(u,.94f)),r=wide*(pine?Pow(1-u*.86f,.72f)*Lerp(.72f,1,Min(1,u*4)):Pow(1-u*.86f,.8f)*Lerp(.84f,1,Min(1,u*5)))*R(.86f,1.12f);
            int boughs=Max(pine?6:8,(pine?9:fir?17:19)-(int)(u*(pine?4.2f:9)));float turn=R(0,6.28f);var hub=On(p,y);
            // Dead needles and twigs close to the trunk: the dark heart of the tree
            {
                float q=r*(pine?.3f:.42f),drop=h/tiers*(pine?.42f:.74f);var dark=Shade(leaf,.3f);int o=v.Count;
                v.Add(hub+Vector3.up*drop*.55f);n.Add(Vector3.up);c.Add(dark);uv.Add(new Vector2(8,0));
                for(int j=0;j<8;j++){float a=turn+j*.785f;var d=V(Cos(a),0,Sin(a));v.Add(hub+d*q*(j%2==0?1.15f:.6f)+Vector3.down*drop*(j%2==0?.62f:.2f));n.Add((d+Vector3.up*.4f).normalized);c.Add(Shade(leaf,j%2==0?.46f:.34f));uv.Add(new Vector2(8,.1f));}
                for(int j=0;j<8;j++){ix.Add(o);ix.Add(o+1+(j+1)%8);ix.Add(o+1+j);}
            }
            for(int j=0;j<boughs;j++){
                if(R(0,1)<(pine?.13f:.06f)&&u<.85f)continue;
                float a=turn+2*PI*j/boughs+R(-.22f,.22f),len=r*R(.74f,1.16f);
                if(lop)len*=1-.42f*Clamp01(Cos(a-thin))*(1-u*.5f);
                float sag=pine?len*R(.05f,.25f):len*R(.42f,.72f)*(1-u*.4f),lift=pine?len*R(.16f,.3f):len*.1f;
                Bough(hub+Vector3.up*R(-.12f,.12f),a,len,lift,sag,pine?.74f:.6f,Color.Lerp(leaf,C("5a6a3c"),u*.25f),.8f,u<.55f?4:3);
            }
        }
        // The leader
        Limb(On(p,h*.95f),p[4]+Vector3.up*.42f,.035f,.006f,leaf,4);
        for(int j=0;j<4;j++)Bough(p[4]+Vector3.up*.02f,j*1.57f+R(-.3f,.3f),wide*.17f,.12f,.02f,.4f,leaf,.8f,2);
        Footing(pine?.95f:1.25f);var s=Bake(kind+" "+variant);
        Pole(h*.6f,.2f,bark);
        int skirts=pine?4:5;
        for(int i=0;i<skirts;i++){
            float u=i/(float)skirts,y=Lerp(from*.92f,h*.84f,u);var at=On(p,y);
            Skirt(at,wide*(pine?Pow(1-u*.8f,.72f):Pow(1-u*.88f,.88f))*.9f,h*(pine?.13f:.2f),leaf,8,i*.7f);
        }
        Light(s);return s;
    }
    void Clear(){v.Clear();n.Clear();c.Clear();uv.Clear();ix.Clear();}
    // Bare trodden earth and needles around the foot, dished so that it disappears into sloping ground.
    void Footing(float r){
        int o=v.Count;v.Add(V(0,.13f,0));n.Add(Vector3.up);c.Add(C("4c3c2b"));uv.Add(new Vector2(11,0));
        for(int i=0;i<11;i++){float a=i*2*PI/11,q=r*R(.78f,1.22f);v.Add(V(Cos(a)*q,-.1f,Sin(a)*q));n.Add(Vector3.up);c.Add(C("57452f"));uv.Add(new Vector2(11,0));}
        for(int i=0;i<11;i++){ix.Add(o);ix.Add(o+1+(i+1)%11);ix.Add(o+1+i);}
    }
    Shape Bake(string name){
        var m=new Mesh{name=name};m.SetVertices(v);m.SetNormals(n);m.SetColors(c);m.SetUVs(0,uv);m.SetTriangles(ix,0);m.RecalculateBounds();
        var s=new Shape{mesh=m,tris=ix.Count/3};Clear();return s;
    }
    void Light(Shape s){s.v=v.ToArray();s.n=n.ToArray();s.c=c.ToArray();s.uv=uv.ToArray();s.ix=ix.ToArray();Clear();}
    // Far version: welded, smooth, a few dozen triangles.
    void Ball(Vector3 at,Vector3 size,Color leaf){
        int o=v.Count;
        for(int i=0;i<12;i++){v.Add(at+Vector3.Scale(ico[i],size)*.86f*Lump(ico[i],at.x*3+at.y));n.Add(ico[i]);c.Add(Shade(leaf,.72f+.3f*(ico[i].y*.5f+.5f)));uv.Add(new Vector2(8,0));}
        foreach(int i in icoTri)ix.Add(o+i);
    }
    void Skirt(Vector3 at,float r,float h,Color leaf,int sides,float turn){
        int o=v.Count;
        v.Add(at+Vector3.up*h);n.Add(Vector3.up);c.Add(Shade(leaf,.6f));uv.Add(new Vector2(8,0));
        for(int i=0;i<sides;i++){
            float a=turn+2*PI*i/sides,q=r*(i%2==0?1.05f:.62f);var d=V(Cos(a),0,Sin(a));
            v.Add(at+d*q+Vector3.down*(i%2==0?h*.12f:0));n.Add((d+Vector3.up*.6f).normalized);c.Add(Shade(leaf,i%2==0?1.08f:.72f));uv.Add(new Vector2(8,0));
        }
        for(int i=0;i<sides;i++){ix.Add(o);ix.Add(o+1+(i+1)%sides);ix.Add(o+1+i);}
    }
    void Pole(float h,float r,Color bark){
        int o=v.Count;
        for(int i=0;i<3;i++)for(int k=0;k<2;k++){float a=2.09f*i;var d=V(Cos(a),0,Sin(a));v.Add(d*r*(k==0?1.3f:.5f)+Vector3.up*(k==0?-.3f:h));n.Add(d);c.Add(Shade(bark,1));uv.Add(Vector2.zero);}
        for(int i=0;i<3;i++){int a=o+i*2,b=o+(i+1)%3*2;ix.AddRange(new[]{a,a+1,b+1,a,b+1,b});}
    }
    static readonly Dictionary<Kind,string[]> tints=new Dictionary<Kind,string[]>{
        [Kind.Oak]=new[]{"4d6332","55692f","465a35","5f6b34"},[Kind.Maple]=new[]{"5b7038","6b7236","77703a","64753c"},
        [Kind.Birch]=new[]{"77854a","849050","6f8046"},[Kind.Pine]=new[]{"3f5a3e","46603d","3b5442"},
        [Kind.Spruce]=new[]{"2f4a37","35503a","2b4538","3a5538"},[Kind.Fir]=new[]{"3a5a48","41604a","345244"},[Kind.Dead]=new[]{"7a7062","857a6b","6d6458"}};
    Shape Grow(Kind kind,int variant){
        rng=new System.Random((int)kind*97+variant*13+5);
        var leaf=C(tints[kind][variant%tints[kind].Length]);
        Shape s;
        switch(kind){
            case Kind.Oak:case Kind.Maple:{
                bool oak=kind==Kind.Oak;var bark=C(oak?"5d4c3c":"655446");
                float h=oak?R(2.5f,3.1f):R(3,3.7f),spread=oak?R(1.75f,2.2f):R(1.25f,1.6f);
                var p=Stem(h,oak?.3f:.22f,R(.1f,.45f),oak?.19f:.13f,bark,7);
                var centres=new List<(Vector3 at,Vector3 size)>();
                int arms=oak?4:3;float turn=R(0,6);
                for(int i=0;i<arms;i++){
                    float a=turn+2*PI*i/arms+R(-.35f,.35f),reach=spread*R(.7f,1.05f);
                    var end=p[4]+V(Cos(a)*reach,R(.55f,1.5f)*(oak?1:1.5f),Sin(a)*reach);
                    var elbow=Vector3.Lerp(p[3],end,.5f)+Vector3.down*R(.05f,.25f);
                    Limb(Vector3.Lerp(p[3],p[4],R(0,.8f)),elbow,.12f,.085f,bark,5);Limb(elbow,end,.085f,.035f,bark,4);
                    float q=R(1.05f,1.4f)*(oak?1.08f:.95f);centres.Add((end+Vector3.up*.2f,V(q*1.12f,q*.82f,q)));
                    if(i%2==0){var twig=elbow+V(Cos(a+.9f)*.7f,.55f,Sin(a+.9f)*.7f);Limb(elbow,twig,.05f,.02f,bark,3);}
                }
                centres.Add((p[4]+Vector3.up*(oak?1.75f:2.5f),V(1.45f,oak?1.05f:1.3f,1.4f)));
                centres.Add((p[4]+V(R(-.5f,.5f),oak?1f:1.4f,R(-.5f,.5f)),V(1.5f,1f,1.45f)));
                Limb(p[4],p[4]+V(.1f,1.6f,0),.13f,.05f,bark,5);
                foreach(var k in centres)Clump(k.at,k.size,Color.Lerp(leaf,C("7d7a3a"),R(0,.22f)),1);
                Footing(oak?1.15f:.95f);s=Bake(kind+" "+variant);
                Pole(p[4].y+1,oak?.3f:.22f,bark);foreach(var k in centres)Ball(k.at,k.size,leaf);
                Light(s);return s;}
            case Kind.Birch:{
                var bark=C("c9c4b6");float h=R(5.2f,6.4f);
                var p=Stem(h,.13f,R(.3f,.9f),.035f,bark,6);
                // Black scars around the white bark
                for(int i=0;i<9;i++){float y=R(.4f,h*.75f),a=R(0,6.28f);var o=Vector3.Lerp(p[1],p[3],InverseLerp(p[1].y,p[3].y,y));o.y=y;Tilt(o+V(Cos(a),0,Sin(a))*.118f,a,.09f,R(.03f,.09f));}
                var centres=new List<(Vector3 at,Vector3 size)>();
                for(int i=0;i<6;i++){
                    float u=.42f+i*.11f,a=i*2.4f+R(-.4f,.4f);var b=Vector3.Lerp(p[1],p[4],u);
                    float reach=Lerp(1.15f,.35f,i/5f);var end=b+V(Cos(a)*reach,R(.3f,.8f),Sin(a)*reach);
                    Limb(b,end,.04f,.015f,C("a49c8d"),3);
                    float q=Lerp(.85f,.55f,i/5f);centres.Add((end+Vector3.down*.12f,V(q,q*1.18f,q)));
                }
                centres.Add((p[4]+Vector3.up*.1f,V(.55f,.85f,.55f)));
                foreach(var k in centres)Clump(k.at,k.size,Color.Lerp(leaf,C("a39a4c"),R(0,.3f)),1.35f);
                Footing(.75f);s=Bake("Birch "+variant);
                Pole(h,.13f,bark);foreach(var k in centres)Ball(k.at,k.size,leaf);
                Light(s);return s;}
            case Kind.Pine:return Conifer(kind,variant,leaf);
            case Kind.Dead:{
                var bark=C(tints[kind][variant%3]);float h=R(3.6f,5.6f);
                var p=Stem(h,.22f,R(.2f,.8f),variant%2==0?.05f:.12f,bark,6);
                for(int i=0;i<7;i++){
                    float u=R(.38f,.96f),a=R(0,6.28f),reach=R(.6f,1.7f);var b=Vector3.Lerp(p[1],p[4],u);
                    var e=b+V(Cos(a)*reach*.55f,reach*.35f,Sin(a)*reach*.55f);var t=e+V(Cos(a+.5f)*reach*.45f,reach*R(.2f,.7f),Sin(a+.5f)*reach*.45f);
                    Limb(b,e,.07f,.045f,bark,4);Limb(e,t,.045f,.01f,bark,3);if(i%2==0)Limb(e,e+V(Cos(a-.8f)*.5f,.35f,Sin(a-.8f)*.5f),.03f,.008f,bark,3);
                }
                s=Bake("Dead tree "+variant);
                Pole(h,.2f,bark);Light(s);return s;}
            default:return Conifer(kind,variant,leaf);
        }
    }
    void Tilt(Vector3 at,float a,float w,float h){
        var side=V(-Sin(a),0,Cos(a))*w;var up=Vector3.up*h*.5f;var k=(Color32)C("3a3631");
        Tri(at-side-up,at-side+up,at+side+up,k,0,0);Tri(at-side-up,at+side+up,at+side-up,k,0,0);
        Tri(at+side+up,at-side+up,at-side-up,k,0,0);Tri(at+side-up,at+side+up,at-side-up,k,0,0);
    }
    Shape Small(System.Action draw,string name,int seed){rng=new System.Random(seed);draw();var s=Bake(name);return s;}
    // Undergrowth goes straight into merged meshes, so it keeps its arrays.
    Shape Loose(System.Action draw,string name,int seed){
        rng=new System.Random(seed);draw();
        var s=new Shape{tris=ix.Count/3};
        var m=new Mesh{name=name};m.SetVertices(v);m.SetNormals(n);m.SetColors(c);m.SetUVs(0,uv);m.SetTriangles(ix,0);m.RecalculateBounds();s.mesh=m;
        Light(s);return s;
    }
    void Blade(float x,float z,float a,float w,float h,float bend,Color k){
        var d=V(Cos(a),0,Sin(a));var s=V(-d.z,0,d.x)*w;var b=V(x,-.04f,z);var tip=b+Vector3.up*h+d*bend;
        var q=Shade(k,R(.8f,1.15f));Tri(b-s,tip,b+s,q,8,h*2.4f);Tri(b+s,tip,b-s,Shade(k,.8f),8,h*2.4f);
    }
    public Flora(){
        int[] shapes={5,4,4,4,4,3,3};
        foreach(Kind k in System.Enum.GetValues(typeof(Kind))){var set=new Shape[shapes[(int)k]];for(int i=0;i<set.Length;i++)set[i]=Grow(k,i);trees[k]=set;}
        for(int i=0;i<4;i++){
            int q=i;
            bushes[i]=Loose(()=>{
                var leaf=C(new[]{"4f6336","5d6b38","465c3a","6b6a3c"}[q]);
                for(int j=0;j<2+q%2;j++)Clump(V(R(-.45f,.45f),R(.3f,.5f),R(-.4f,.4f)),V(R(.5f,.72f),R(.42f,.6f),R(.5f,.7f)),leaf,.5f,j==0);
            },"Bush",210+i);
            rocks[i]=Loose(()=>{
                var stone=C(new[]{"76726a","69665f","807868","5f625f"}[q]);float seed=R(0,30);var size=V(R(.6f,.95f),R(.42f,.7f),R(.55f,.85f));
                for(int j=0;j<icoTri.Length;j+=3){
                    Vector3 P(Vector3 d)=>Vector3.Scale(d,size)*(.78f+.24f*Sin(d.x*4+seed)*Cos(d.z*3+seed)+.12f*Sin(d.y*7+seed))+Vector3.up*size.y*.42f;
                    Vector3 a=ico[icoTri[j]],b=ico[icoTri[j+1]],d=ico[icoTri[j+2]];
                    float up=(a+b+d).normalized.y;Tri(P(a),P(b),P(d),up>.55f&&q%2==0?Shade(C("66683f"),R(.8f,1)):Shade(stone,R(.78f,1.08f)),0,0);
                }
            },"Rock",410+i);
        }
        // A patch is a handful of tufts of unequal height, so a single object covers a few square metres.
        for(int i=0;i<5;i++){
            int q=i;
            grass[i]=Loose(()=>{
                var leaf=C(new[]{"6a7440","857d4a","5a6c3c","948858","67703f"}[q]);
                for(int k=0;k<8+q%3;k++){
                    float a=R(0,6.28f),far=Sqrt(R(0,1))*1.75f,x=Cos(a)*far,z=Sin(a)*far,h=R(.55f,1.15f);
                    for(int j=0;j<6;j++)Blade(x+R(-.13f,.13f),z+R(-.13f,.13f),R(0,6.28f),R(.026f,.05f),R(.28f,.62f)*h,R(.04f,.24f),leaf);
                }
            },"Tall grass",310+i);
        }
        for(int i=0;i<2;i++){
            int q=i;
            ferns[i]=Loose(()=>{
                var leaf=C(q==0?"55703a":"64743a");int k=7;
                for(int j=0;j<k;j++){
                    float a=j*6.28f/k+R(-.2f,.2f),l=R(.5f,.85f);var d=V(Cos(a),0,Sin(a));var s=V(-d.z,0,d.x);
                    Vector3 b=Vector3.zero,mid=d*l*.55f+Vector3.up*l*.62f,tip=d*l*1.15f+Vector3.up*l*.3f;var shade=Shade(leaf,R(.8f,1.12f));var dark=Shade(leaf,.6f);
                    Tri(b,mid-s*.13f,mid+s*.13f,shade,8,1);Tri(mid-s*.13f,tip,mid+s*.13f,shade,8,1.4f);Tri(b,mid+s*.13f,mid-s*.13f,dark,8,1);Tri(mid+s*.13f,tip,mid-s*.13f,dark,8,1.4f);
                }
            },"Fern",510+i);
            logs[i]=Loose(()=>{
                var bark=C(q==0?"5f5040":"74685a");float l=R(1.6f,2.3f);
                Limb(V(-l,.2f,0),V(l,.3f,R(-.2f,.2f)),.25f,.19f,bark,7);Limb(V(l*.3f,.36f,.05f),V(l*.45f,.95f,.3f),.07f,.03f,bark,4);
                Limb(V(-l-.01f,.2f,0),V(-l,.2f,0),.001f,.25f,C("a48c68"),7);
                for(int j=0;j<4;j++)Clump(V(R(-l,l),.42f,0),V(.3f,.08f,.2f),C("5c6a38"),0,false);
            },"Fallen log",610+i);
        }
    }
    public Shape Tree(Kind k,int variant)=>trees[k][variant%trees[k].Length];
    // Which tree belongs here. Conifers fill the high woods, broadleaf trees keep to streets, gardens and the edges.
    public static Kind Pick(float roll,bool woods,bool conifer){
        if(conifer)return roll<.42f?Kind.Spruce:roll<.66f?Kind.Fir:roll<.93f?Kind.Pine:Kind.Dead;
        if(woods)return roll<.34f?Kind.Birch:roll<.62f?Kind.Oak:roll<.9f?Kind.Maple:Kind.Dead;
        return roll<.42f?Kind.Maple:roll<.78f?Kind.Oak:Kind.Birch;
    }
    public string Report(){
        string s="";foreach(var p in trees){int a=0,b=0;foreach(var q in p.Value){a+=q.tris;b+=q.ix.Length/3;}s+=p.Key+" "+a/p.Value.Length+"/"+b/p.Value.Length+"  ";}
        return s+"bush "+bushes[0].tris+" fern "+ferns[0].tris+" grass "+grass[0].tris+" rock "+rocks[0].tris+" log "+logs[0].tris;
    }
}
