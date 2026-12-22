using UnityEngine;
using static Scenery;
using static UnityEngine.Mathf;

// Everyday junk drawn into the current merged mesh. Call m.Place first: every prop stands on y=0 and faces -Z.
public partial class Scenery {
    const string rust="6b4030",galv="8d9391",timber="8c6d4c",greyWood="7d7465",tarp="3f5a72",rubber="26262b",bagBlack="24262c",kraft="9c7a52";
    // Rubbish and small variation never touch the shared generator, the authored layout depends on its sequence.
    static float Rnd(float x,float z,int salt=0){
        float s=Sin(x*12.9898f+z*78.233f+salt*37.719f)*43758.547f;return Clamp(s-Floor(s),0,.9999f);
    }
    void Tilted(float x,float y,float z,float w,float h,float d,string col,int kind,float yaw,float pitch=0,float roll=0){
        // A rotated slab relative to the current frame. Corners are turned by hand so frames can nest.
        var q=Quaternion.Euler(pitch,yaw,roll);var c=V(x,y,z);
        Vector3 a=q*V(w*.5f,0,0),b=q*V(0,h*.5f,0),f=q*V(0,0,d*.5f);
        m.Quad(c+a,b,f,col,kind);m.Quad(c-a,f,b,col,kind);m.Quad(c+b,f,a,col,kind);m.Quad(c-b,a,f,col,kind);m.Quad(c+f,a,b,col,kind);m.Quad(c-f,b,a,col,kind);
    }
    void Can(float x,float y,float z,float r,float h,string col,string lid=null,int sides=8){
        m.Ring(V(x,y,z),h,r,r,col,sides);m.Ring(V(x,y+h,z),.012f,r,.001f,lid??col,sides);
    }
    void Barrel(float x,float z,string col){
        m.Ring(V(x,0,z),.88f,.29f,.29f,col,10);m.Ring(V(x,.88f,z),.01f,.29f,.001f,"4a4742",10);
        for(int i=0;i<3;i++)m.Ring(V(x,.02f+i*.41f,z),.05f,.305f,.305f,col,10);
        m.Solid(V(x,.44f,z),V(.52f,.88f,.52f));
    }
    void Tyre(float x,float y,float z,float r=.34f){
        m.Ring(V(x,y,z),.2f,r,r,rubber,12);m.Ring(V(x,y+.2f,z),-.04f,r,r*.58f,"303036",12);m.Ring(V(x,y+.16f,z),-.12f,r*.58f,r*.58f,"17171b",12);
    }
    void PalletAt(float x,float y,float z,float yaw=0){
        var q=Quaternion.Euler(0,yaw,0);
        for(int i=-2;i<=2;i++){var p=q*V(0,0,i*.24f);Tilted(x+p.x,y+.135f,z+p.z,1.16f,.025f,.17f,greyWood,16,yaw);}
        for(int i=-1;i<=1;i++){var p=q*V(i*.52f,0,0);Tilted(x+p.x,y+.07f,z+p.z,.1f,.1f,1.1f,"6e6252",16,yaw);}
    }
    void SlatCrate(float x,float y,float z,float w,float h,float d,string col=timber,bool open=true){
        for(int s=-1;s<=1;s+=2){
            for(int i=0;i<3;i++){
                float a=y+h*(.17f+i*.33f);
                m.Block(x,a,z+s*d*.5f,w,h*.26f,.03f,col,16);m.Block(x+s*w*.5f,a,z,.03f,h*.26f,d,col,16);
            }
            for(int k=-1;k<=1;k+=2)m.Block(x+s*(w*.5f-.03f),y+h*.5f,z+k*(d*.5f-.03f),.06f,h,.06f,"6d5236",16);
        }
        m.Block(x,y+(open?.03f:h),z,w,.03f,d,"6d5236",16);
    }
    void TrashBag(float x,float y,float z,float s=1,string col=bagBlack){
        float t=Rnd(x,z)*.12f;
        m.Ring(V(x,y,z),.2f*s,.22f*s,.31f*s,col,7);m.Ring(V(x+t,y+.2f*s,z),.2f*s,.31f*s,.13f*s,col,7);m.Ring(V(x+t,y+.4f*s,z),.09f*s,.05f*s,.1f*s,col,5);
    }
    void Mattress(float x,float y,float z,float yaw,float pitch,string col="b8b0a0"){
        Tilted(x,y,z,1.36f,.2f,1.92f,col,0,yaw,pitch);
        Tilted(x,y,z,1.38f,.03f,1.94f,"8d8474",0,yaw,pitch);
    }
    void SofaAt(string col,string dark){
        m.Block(0,.24f,.02f,1.9f,.3f,.82f,dark);
        for(int i=-1;i<=1;i+=2){m.Block(i*.42f,.46f,-.05f,.82f,.17f,.7f,col);Tilted(i*.42f,.72f,.3f,.82f,.52f,.2f,col,0,0,-10);m.Block(i*.94f,.42f,0,.2f,.56f,.86f,dark);}
        m.Block(0,.52f,.43f,1.9f,.74f,.14f,dark);
        for(int i=-1;i<=1;i+=2)for(int k=-1;k<=1;k+=2)m.Block(i*.85f,.05f,k*.34f,.07f,.1f,.07f,"3a2c22");
    }
    void Trolley(string frameCol="9aa0a3"){
        // Shopping trolley, wire basket on a low chassis.
        for(int s=-1;s<=1;s+=2){
            m.Rod(V(s*.24f,.12f,-.42f),V(s*.27f,.16f,.46f),.018f,frameCol);
            m.Rod(V(s*.27f,.16f,.46f),V(s*.27f,1f,.56f),.018f,frameCol);
            m.Rod(V(s*.2f,.42f,-.46f),V(s*.27f,.5f,.4f),.012f,frameCol);m.Rod(V(s*.24f,.88f,-.5f),V(s*.28f,.94f,.5f),.014f,frameCol);
            m.Rod(V(s*.22f,.65f,-.48f),V(s*.275f,.71f,.45f),.008f,frameCol);
            for(int i=0;i<6;i++){float u=i/5f;m.Rod(V(s*Lerp(.2f,.27f,u),Lerp(.42f,.5f,u),Lerp(-.46f,.4f,u)),V(s*Lerp(.24f,.28f,u),Lerp(.88f,.94f,u),Lerp(-.5f,.5f,u)),.007f,frameCol);}
            for(int k=-1;k<=1;k+=2)m.Ring(V(s*.25f,0,k*.4f),.11f,.05f,.05f,rubber,6);
        }
        for(int i=0;i<5;i++){float u=i/4f;m.Rod(V(-.22f,Lerp(.43f,.88f,u),Lerp(-.46f,-.5f,u)),V(.22f,Lerp(.43f,.88f,u),Lerp(-.46f,-.5f,u)),.008f,frameCol);}
        for(int i=0;i<6;i++)m.Rod(V(-.23f,.43f+i*.014f,-.44f+i*.165f),V(.23f,.43f+i*.014f,-.44f+i*.165f),.007f,frameCol);
        m.Rod(V(-.28f,1,.56f),V(.28f,1,.56f),.026f,"a8392f");
        m.Solid(V(0,.5f,0),V(.56f,.98f,1.06f));
    }
    // Shell of a steel bin with sloping front. The lid is made separately so it can swing.
    void DumpsterShell(string col,float w=1.9f){
        float h=w*.5f;
        void Side(int s){
            Vector3 a=V(s*h,.16f,-.5f),b=V(s*h,.16f,.52f),c=V(s*h,1.22f,.56f),d=V(s*h,.98f,-.62f);
            if(s>0)m.Face(a,d,c,b,col,15);else m.Face(a,b,c,d,col,15);
            Vector3 i=V(-s*.04f,0,0);
            if(s>0)m.Face(a+i,b+i,c+i,d+i,"2b2a28",0);else m.Face(a+i,d+i,c+i,b+i,"2b2a28",0);
        }
        Side(-1);Side(1);
        m.Face(V(-h,.16f,-.5f),V(-h,.98f,-.62f),V(h,.98f,-.62f),V(h,.16f,-.5f),col,15);
        m.Face(V(h,.16f,.52f),V(h,1.22f,.56f),V(-h,1.22f,.56f),V(-h,.16f,.52f),col,15);
        m.Face(V(h,.16f,-.46f),V(h,.98f,-.58f),V(-h,.98f,-.58f),V(-h,.16f,-.46f),"2b2a28",0);
        m.Block(0,.3f,0,w-.1f,.05f,1f,"2b2a28");
        m.Block(0,.98f,-.63f,w+.08f,.08f,.07f,col);m.Block(0,.6f,-.585f,w,.06f,.05f,col);
        for(int s=-1;s<=1;s+=2){
            m.Block(s*(h+.05f),.72f,-.05f,.1f,.16f,.62f,"3a3a38");
            for(int k=-1;k<=1;k+=2)m.Ring(V(s*(h-.16f),0,k*.4f),.15f,.07f,.07f,rubber,7);
        }
        m.Solid(V(0,.55f,0),V(w+.1f,1.02f,1.1f));
    }
    void WheelieBin(string col,float gape=0){
        m.Ring(V(0,.06f,0),.84f,.26f,.33f,col,4);
        Tilted(0,.93f+gape*.2f,.02f-gape*.1f,.62f,.05f,.64f,col,0,45,0,0);
        m.Block(0,.88f,.3f,.44f,.05f,.06f,"2b2b2e");
        for(int s=-1;s<=1;s+=2)m.Ring(V(s*.2f,0,.2f),.15f,.07f,.07f,rubber,7);
        m.Solid(V(0,.48f,0),V(.56f,.94f,.56f));
    }
    void Chain(float x0,float z0,float x1,float z1,float h=1.9f,string post="767c7c"){
        // Chain-link stretch: posts, top rail and a coarse diagonal weave that reads as mesh from a few metres away.
        var a=V(x0,0,z0);var b=V(x1,0,z1);float len=(b-a).magnitude;int n=Max(1,RoundToInt(len/2.6f));
        for(int i=0;i<=n;i++){var p=Vector3.Lerp(a,b,i/(float)n);p.y=Drop(p.x,p.z);m.Rod(p,p+Vector3.up*h,.032f,post);}
        for(int i=0;i<n;i++){
            var p=Vector3.Lerp(a,b,i/(float)n);var q=Vector3.Lerp(a,b,(i+1)/(float)n);p.y=Drop(p.x,p.z);q.y=Drop(q.x,q.z);
            m.Rod(p+Vector3.up*(h-.04f),q+Vector3.up*(h-.04f),.02f,post);
            for(int k=0;k<7;k++){
                float u=k/7f,v=(k+1)/7f;
                for(int j=0;j<4;j++){
                    m.Rod(Vector3.Lerp(p,q,u)+Vector3.up*(h*j*.25f),Vector3.Lerp(p,q,v)+Vector3.up*(h*(j+1)*.25f-.03f),.006f,post);
                    m.Rod(Vector3.Lerp(p,q,v)+Vector3.up*(h*j*.25f),Vector3.Lerp(p,q,u)+Vector3.up*(h*(j+1)*.25f-.03f),.006f,post);
                }
            }
        }
        var mid=(a+b)*.5f;var size=V(Abs(x1-x0)+.1f,h,Abs(z1-z0)+.1f);
        if(Abs(x1-x0)<.3f||Abs(z1-z0)<.3f)m.Solid(mid+Vector3.up*(h*.5f+Drop(mid.x,mid.z)),size);
    }
    // Height of whatever is underfoot in town. Pavement, yards and lawns stand 11 cm above the road datum.
    static float Drop(float x,float z)=>Region.Ground(x,z)+(Region.Core(x,z)&&!Region.RoadAt(x,z)?.11f:0);
}
