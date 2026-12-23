using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;

// Things you can see from far away and steer by: the bass over uncle Walt's old bait shop, painted advertisements on
// the ends of the brick rows and murals on yard walls. Built after the seeded town, draws no Random numbers.
public partial class Scenery {
    struct Gable{public Vector3 at;public float w,h;public int side;}
    readonly List<Gable> gables=new List<Gable>(),screens=new List<Gable>();
    public readonly List<Vector3> stallSpots=new List<Vector3>();
    public int paintedWalls;
    public IEnumerable<(Vector3 at,int side)> PaintedEnds{get{foreach(var g in gables)yield return (g.at,g.side);foreach(var g in screens)yield return (g.at,g.side);}}
    public static readonly Vector3 Bass=new Vector3(34,0,-9.5f);
    // The end of a row looks onto the avenue. Some of those walls are painted from the first floor to the roof.
    bool Billboard(float x,float w,int side,int floors,float baseY){
        float block=Round((x-40)/80)*80+40;
        return floors>=3&&baseY<1&&Abs(x)<240&&(x-block)*side>0&&Abs(x-block)+w*.5f>28.6f;
    }
    void Landmarks(){
        m.Begin(Group("Painted walls",Vector3.zero),townMat);
        int n=0;
        foreach(var g in gables)Painted(g,n++%8);
        n=0;
        foreach(var g in screens)Painted(g,8+n++%4);
        m.Finish();
        m.Begin(Group("Walt's bait shop",Vector3.zero),townMat);
        BaitShop();
        m.Finish();
    }
    void Painted(Gable g,int kind){
        paintedWalls++;
        float w=g.w,h=g.h,layer=.03f;int yaw=g.side>0?90:-90;
        m.Place(g.at.x,g.at.y,g.at.z,yaw);
        void Up()=>layer+=.018f;
        void Rect(float x,float y,float a,float b,string col)=>m.Panel(x,y,layer,a,b,1,col,17);
        void Poly(string col,params float[] q){
            var c=V(q[0],q[1],layer);
            for(int i=2;i+3<q.Length;i+=2){var a=V(q[i],q[i+1],layer);var b=V(q[i+2],q[i+3],layer);if(Vector3.Cross(a-c,b-c).z>0)m.Face(c,a,b,b,col,17);else m.Face(c,b,a,a,col,17);}
        }
        void Disc(float x,float y,float r,string col,float from=0,float to=360){
            var c=V(x,y,layer);int k=Max(5,CeilToInt((to-from)/20));
            for(int i=0;i<k;i++){float a=Lerp(from,to,i/(float)k)*Deg2Rad,b=Lerp(from,to,(i+1)/(float)k)*Deg2Rad;m.Face(c,c+V(Cos(a),Sin(a),0)*r,c+V(Cos(b),Sin(b),0)*r,c+V(Cos(b),Sin(b),0)*r,col,17);}
        }
        void Words(string s,float x,float y,float wide,float tall,string col){
            float size=Min(wide/(.5f*s.Length),tall/.74f);var p=m.At(V(x,y,layer+.03f));
            Sign(m.Root,s,p.x,p.y,p.z,size,col,yaw+180);
        }
        void Rays(float x,float y,float r,int count,string col){
            for(int i=0;i<count;i++){float a=PI*(i+.25f)/count,b=PI*(i+.75f)/count;Poly(col,x,y,Clamp(x+Cos(a)*r,-w*.5f,w*.5f),Min(y+Sin(a)*r,h*.5f),Clamp(x+Cos(b)*r,-w*.5f,w*.5f),Min(y+Sin(b)*r,h*.5f));}
        }
        void Hills(float level,float swell,float beat,float salt,string col){
            int k=14;
            for(int i=0;i<k;i++){
                float a=-w*.5f+w*i/k,b=-w*.5f+w*(i+1)/k;
                float p=Clamp(level+swell*Sin(a*beat+salt)+swell*.4f*Sin(a*beat*2.3f+salt*2),-h*.5f+.05f,h*.5f),q=Clamp(level+swell*Sin(b*beat+salt)+swell*.4f*Sin(b*beat*2.3f+salt*2),-h*.5f+.05f,h*.5f);
                m.Face(V(a,-h*.5f,layer),V(b,-h*.5f,layer),V(b,q,layer),V(a,p,layer),col,17);
            }
        }
        void Fishy(float x,float y,float r,int way,string col,string fin){
            for(int i=0;i<12;i++){float a=i*PI/6,b=(i+1)*PI/6;Poly(col,x,y,x+Cos(a)*r*1.7f,y+Sin(a)*r*.72f,x+Cos(b)*r*1.7f,y+Sin(b)*r*.72f);}
            Poly(fin,x-way*r*1.45f,y,x-way*r*2.35f,y+r*.72f,x-way*r*2.05f,y,x-way*r*2.35f,y-r*.72f);
            Poly(fin,x-way*r*.1f,y+r*.62f,x+way*r*.55f,y+r*.62f,x-way*r*.5f,y+r*1.12f);
            Up();Disc(x+way*r*1.08f,y+r*.16f,r*.17f,"f3ead2");Up();Disc(x+way*r*1.12f,y+r*.16f,r*.08f,"20242c");
        }
        void Frame(string paint,string line,float edge=.32f){Rect(0,0,w,h,line);Up();Rect(0,0,w-edge,h-edge,paint);Up();}
        switch(kind){
            case 0:
                Frame("a8322b","efe2c4");Disc(0,h*.1f,Min(w,h)*.33f,"efe2c4");Up();
                Poly("5a2b1c",0,h*.1f,-.42f,h*.1f-1.3f,.42f,h*.1f-1.3f,.46f,h*.1f+.1f,.17f,h*.1f+.85f,.17f,h*.1f+1.45f,-.17f,h*.1f+1.45f,-.17f,h*.1f+.85f,-.46f,h*.1f+.1f,-.42f,h*.1f-1.3f);
                Up();Rect(0,h*.1f-.42f,.86f,.5f,"efe2c4");Up();
                Words("HARLOW COLA",0,-h*.5f+1.05f,w-1.2f,1.3f,"efe2c4");Words("5 CENTS",0,h*.5f-.75f,w*.5f,.6f,"efe2c4");break;
            case 1:
                Frame("1f4a4c","d9c48e");Words("DRUMMOND",0,h*.24f,w-1.4f,1.5f,"efdfb4");Words("HARDWARE & PAINT",0,h*.24f-1.35f,w-1.6f,.8f,"efdfb4");
                Rect(0,-h*.1f,w-2,.09f,"d9c48e");Up();
                Rect(-1.5f,-h*.27f,.42f,2.1f,"c9833a");Rect(-1.5f,-h*.27f+1.1f,1.7f,.62f,"b9bec0");Rect(1.6f,-h*.27f,1.5f,1.5f,"c9483a");Up();Rect(1.6f,-h*.27f+.5f,1.5f,.3f,"efdfb4");
                Words("SINCE 1948",0,-h*.5f+.62f,w*.5f,.5f,"d9c48e");break;
            case 2:
                Frame("e0b45a","27405e");Fishy(0,h*.08f,Min(w*.24f,h*.24f),1,"3f6f8e","27405e");Up();
                Words("PINEBAY SARDINES",0,h*.5f-1.05f,w-1.3f,1.1f,"27405e");Words("PACKED AT THE DOCKS",0,-h*.5f+.85f,w-1.6f,.7f,"27405e");break;
            case 3:
                Rect(0,0,w,h,"e8a24a");Up();Rays(0,-h*.18f,w,11,"f2cd7a");Up();Disc(0,-h*.18f,Min(w,h)*.24f,"c94b32",0,180);Up();
                Rect(0,-h*.34f,w,h*.32f,"2d3d58");Up();Words("98.1 WPBY",0,-h*.29f,w-1.4f,1.3f,"f2cd7a");Words("THE SOUND OF THE BAY",0,-h*.5f+.6f,w-1.6f,.62f,"f0e4c6");break;
            case 4:
                Rect(0,0,w,h,"31596b");Up();Disc(w*.18f,h*.24f,Min(w,h)*.17f,"f0d9a0");Up();
                Hills(h*.02f,.7f,.8f,1,"476f63");Up();Hills(-h*.12f,.55f,1.1f,4,"6f8d56");Up();Hills(-h*.27f,.34f,1.7f,2,"d2a350");Up();
                for(int i=0;i<4;i++){float x=-w*.36f+i*w*.23f,y=-h*.14f+(i%2)*.5f;Rect(x,y-.3f,.16f,1.2f,"3a2c22");Poly("24483c",x,y+2.2f,x-.75f,y+.1f,x+.75f,y+.1f);Poly("24483c",x,y+2.9f,x-.55f,y+1.1f,x+.55f,y+1.1f);}break;
            case 5:
                Frame("efe4c8","8a3f2e");Words("MOVING?",0,h*.3f,w-1.6f,1.7f,"8a3f2e");
                Rect(-.7f,-h*.06f,3.6f,1.9f,"c25a34");Rect(1.85f,-h*.06f-.3f,1.4f,1.3f,"c25a34");Up();Rect(2.05f,-h*.06f,.7f,.55f,"3d4f5c");Disc(-1.5f,-h*.06f-1,.46f,"2b2a2c");Disc(1.6f,-h*.06f-1,.46f,"2b2a2c");Up();Disc(-1.5f,-h*.06f-1,.2f,"b9b2a2");Disc(1.6f,-h*.06f-1,.2f,"b9b2a2");
                Words("HALE BROTHERS",0,-h*.5f+1.35f,w-1.4f,.95f,"8a3f2e");Words("WE LIFT. YOU POINT.",0,-h*.5f+.6f,w-1.8f,.5f,"8a3f2e");break;
            case 6:
                Rect(0,0,w,h,"223447");Up();
                for(int i=0;i<3;i++)Fishy((i%2==0?-1:1)*w*.12f,h*(.3f-.29f*i),Min(w*.17f,h*.13f),i%2==0?1:-1,new[]{"d9643c","e6b04c","7fb2a4"}[i],new[]{"e6b04c","d9643c","efe2c4"}[i]);
                Up();for(int i=0;i<14;i++)Disc((Rnd(g.at.x+i,g.at.z,201)-.5f)*(w-1),(Rnd(g.at.x,g.at.z+i,202)-.5f)*(h-1),.1f+.13f*Rnd(g.at.x+i,g.at.z,203),"9fc6c4");break;
            case 7:
                Frame("2c2f3d","d8543a");Words("LUCKY GULL",0,h*.26f,w-1.4f,1.6f,"f0c95a");Words("SLOTS  CARDS  REGRET",0,h*.26f-1.3f,w-1.6f,.6f,"efe2c4");
                for(int i=-1;i<=1;i++){Rect(i*1.9f,-h*.17f,1.6f,2.1f,"efe2c4");Up();Disc(i*1.9f,-h*.17f,.55f,i==0?"d8543a":"3f8a6b");}break;
            case 8:
                Rect(0,0,w,h,"d9854a");Up();Disc(w*.2f,-.1f,h*.36f,"f3d27c");Up();Hills(-h*.02f,.26f,.9f,3,"5b5a7a");Up();Hills(-h*.2f,.16f,1.6f,1,"2f5a68");Up();Hills(-h*.34f,.1f,2.6f,5,"8fc0b4");break;
            case 9:
                Rect(0,0,w,h,"2f6f74");Up();Fishy(-w*.2f,.1f,h*.3f,1,"e2763f","f0c95a");Fishy(w*.22f,-.2f,h*.25f,-1,"f0dfae","d9543a");Up();Hills(-h*.38f,.12f,2.2f,2,"183f4a");break;
            case 10:
                Rect(0,0,w,h,"e7d9b8");Up();
                for(int i=0;i<9;i++){float x=-w*.44f+i*w*.11f;Poly(new[]{"c9483a","2f6f74","e0a83c"}[i%3],x-.6f,-h*.4f,x+.6f,-h*.4f,x+.6f+.5f,h*.4f,x-.6f+.5f,h*.4f,x-.6f,-h*.4f);}break;
            default:
                Rect(0,0,w,h,"3a3650");Up();
                for(int i=0;i<5;i++){float x=-w*.4f+i*w*.2f;Rect(x,-h*.3f,.08f,h*.36f,"6f8d56");Up();for(int k=0;k<6;k++){float a=k*PI/3;Disc(x+Cos(a)*.38f,-.02f+Sin(a)*.38f,.26f,new[]{"e2763f","e7d9b8","d8547a"}[i%3]);}Up();Disc(x,-.02f,.22f,"f0c95a");}break;
        }
        m.Reset();
    }
    // A solid of ellipses along X. span gives the angle covered, 360 closes it.
    void Hull(int n,System.Func<float,(float x,float y,float tall,float wide)> shape,System.Func<float,float,string> paint,int sides,float from=0,float span=360){
        Vector3 P(int i,int j){var q=shape(i/(float)n);float a=(from+span*j/sides)*Deg2Rad;return V(q.x,q.y+Cos(a)*q.tall,Sin(a)*q.wide);}
        for(int i=0;i<n;i++)for(int j=0;j<sides;j++)m.Face(P(i,j),P(i,j+1),P(i+1,j+1),P(i+1,j),paint((i+.5f)/n,from+span*(j+.5f)/sides),0);
    }
    void Orb(Vector3 at,float r,string col,int k=0){
        for(int i=0;i<5;i++)for(int j=0;j<8;j++){
            Vector3 P(int a,int b){float u=PI*a/5,w=PI*b/4;return at+V(Sin(u)*Cos(w),Cos(u),Sin(u)*Sin(w))*r;}
            m.Face(P(i,j),P(i,j+1),P(i+1,j+1),P(i+1,j),col,k);
        }
    }
    void Fin(string col,Vector3 a,Vector3 b,Vector3 c,Vector3 d){
        var side=Vector3.Cross(b-a,c-a).normalized*.045f;
        m.Face(a+side,b+side,c+side,d+side,col,0);m.Face(d-side,c-side,b-side,a-side,col,0);
        m.Face(a-side,b-side,b+side,a+side,col,0);m.Face(b-side,c-side,c+side,b+side,col,0);m.Face(c-side,d-side,d+side,c+side,col,0);
    }
    void BaitShop(){
        // Six metres of fibreglass on a pole. The first thing you see, and visible from four blocks away.
        float x=Bass.x,z=Bass.z;
        m.Ring(V(x,.1f,z),.42f,.92f,.84f,"8f8a80",12);m.Solid(V(x,.35f,z),V(1.5f,.6f,1.5f));
        m.Ring(V(x,.5f,z),5.6f,.2f,.17f,"6d3a2e",10);m.Solid(V(x,3.3f,z),V(.4f,6.2f,.4f));
        for(int i=0;i<4;i++)m.Ring(V(x,.62f+i*1.35f,z),.12f,.235f,.235f,"d9c48e",10);
        m.Place(x,7.35f,z,-24,0,9,1.08f);
        float Belly(float u)=>Sin(PI*Pow(Clamp01(u*.93f+.05f),.8f));
        Hull(15,u=>(Lerp(-2.45f,2.6f,u),.62f*Sin(u*PI)-.3f+.55f*u*u,.16f+.86f*Belly(u)*(u>.9f?.94f:1),.1f+.56f*Belly(u)),
            (u,a)=>{float back=Cos(a*Deg2Rad);return back<-.45f?"efe3bd":back<-.1f?"b9c07a":back<.2f&&Sin(u*46)>-.2f?"2c4a34":back<.62f?"6f9449":"466b3a";},14);
        // The mouth never closes. That is how you know it is a bass.
        m.Ring(V(0,0,0),.001f,.001f,.001f,"3a1c1a",3);
        for(int i=0;i<12;i++){
            float a=i*PI/6,b=(i+1)*PI/6;var c=V(2.5f,.24f,0);Vector3 L(float q,float r,float o)=>V(2.6f+o,.25f+Cos(q)*r,Sin(q)*r*.72f);
            m.Face(c,L(b,.5f,0),L(a,.5f,0),L(a,.5f,0),"5a1f1c",0);
            m.Face(L(a,.42f,.12f),L(b,.42f,.12f),L(b,.62f,-.02f),L(a,.62f,-.02f),"d8a94f",0);m.Face(L(a,.42f,.12f),L(a,.5f,-.05f),L(b,.5f,-.05f),L(b,.42f,.12f),"b9803a",0);
        }
        for(int s=-1;s<=1;s+=2){
            Orb(V(1.72f,.86f,s*.4f),.3f,"f6f0de");Orb(V(1.86f,.9f,s*.6f),.15f,"191b22");
            Fin("c9733a",V(.95f,.05f,s*.5f),V(.35f,-.05f,s*.55f),V(-.25f,-.62f,s*1.02f),V(.5f,-.55f,s*.98f));
        }
        Fin("c9733a",V(1.1f,1.1f,0),V(.7f,1.95f,0),V(-.5f,1.85f,0),V(-.75f,1.05f,0));Fin("b0602f",V(-.8f,1,0),V(-1.05f,1.5f,0),V(-1.7f,1.15f,0),V(-1.6f,.55f,0));
        Fin("c9733a",V(-2.35f,-.28f,0),V(-3.45f,.95f,0),V(-3.25f,.1f,0),V(-2.4f,-.36f,0));Fin("b0602f",V(-2.35f,-.28f,0),V(-3.25f,.1f,0),V(-3.55f,-1.15f,0),V(-2.4f,-.4f,0));
        m.Reset();
        // The board below still has the prices from the last good summer.
        m.Place(x,4.6f,z,-24);
        m.Block(0,0,0,4.3f,1.7f,.24f,"efe2c4");m.Block(0,0,0,4.5f,.12f,.3f,"8a3f2e");m.Block(0,.86f,0,4.5f,.12f,.32f,"8a3f2e");m.Block(0,-.86f,0,4.5f,.12f,.32f,"8a3f2e");
        for(int s=-1;s<=1;s+=2)for(int i=0;i<9;i++)m.Block(-2+i*.5f,.96f,s*.1f,.09f,.09f,.09f,i%4==2?"5a5348":"ffe0a0",i%4==2?0:5);
        void Words(string t,float y,float size,string col){for(int s=-1;s<=1;s+=2){var p=m.At(V(0,y,s*.15f));Sign(m.Root,t,p.x,p.y,p.z,size,col,-24+(s>0?180:0));}}
        Words("WALT'S BAIT & TACKLE",.44f,.43f,"8a3f2e");Words("WORMS  ICE  ADVICE",-.36f,.38f,"27405e");
        m.Reset();
        lampSpots.Add(V(x,5.6f,z-2.4f));
        void Put(float px,float pz,float yaw,Vector3 half,System.Action build){
            if(!Empty(V(px,.11f,pz),half,yaw)){Debug.Log($"Bait shop / no room at {px:F1},{pz:F1}");return;}m.Place(px,.11f,pz,yaw);build();m.Reset();streetThings++;Reserve(V(px,0,pz),Max(half.x,half.z));
        }
        // What is left of the business: a boat that needs a bottom, an ice chest nobody dares to open, a sign that fell down.
        Put(38.9f,-11.4f,-90,V(.8f,.9f,.45f),()=>{
            m.Block(0,.96f,0,1.5f,1.8f,.8f,"dfe3df",0,true);m.Block(0,.1f,0,1.4f,.2f,.7f,iron);m.Block(0,1.02f,-.42f,1.3f,1.2f,.05f,"b9c6c8");m.Block(.52f,1.05f,-.46f,.06f,.5f,.06f,iron);m.Block(0,1.76f,-.41f,1.4f,.3f,.05f,"2f6f9a");
            var p=m.At(V(0,1.76f,-.45f));Sign(m.Root,"ICE",p.x,p.y,p.z,.3f,"f4f7f6",-90);
        });
        Put(31.6f,-18.6f,28,V(2.1f,.5f,.8f),()=>{
            for(int k=-1;k<=1;k+=2){m.Block(k*1.1f,.62f,0,.1f,.1f,1.3f,timber,16);for(int s=-1;s<=1;s+=2){m.Rod(V(k*1.1f-.25f,0,s*.5f),V(k*1.1f,.62f,s*.42f),.035f,timber);m.Rod(V(k*1.1f+.25f,0,s*.5f),V(k*1.1f,.62f,s*.42f),.035f,timber);}}
            Hull(8,u=>(Lerp(-2,2.1f,u),.67f,.56f*(1-.45f*u*u*u),u>.99f?.02f:.74f*Sqrt(1-u*u*.93f)),(u,a)=>Abs(a)>66?"efe2c4":Sin(u*37+a*.05f)>.72f?"8d6a48":"3b7d8c",9,-90,180);
            m.Block(-2,.86f,0,.05f,.42f,1.2f,"8d6a48",16);m.Solid(V(0,.6f,0),V(4,1.15f,1.4f));
        });
        Put(35.9f,-18.2f,35,V(1,.5f,.5f),()=>{for(int i=0;i<3;i++)m.Ring(V(-.7f+i*.62f,0,i%2*.2f),.42f,.24f,.27f,i==1?"c9833a":"d8d3c4",9);m.Solid(V(-.1f,.3f,.1f),V(1.9f,.55f,.7f));});
    }
}
