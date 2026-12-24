using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

// Odd jobs: the push mowers, the flower beds, the hens and their coop. Built at the first tick in town, never during the seeded build.
public sealed class OddMowerRig{public Transform t,front,back;public float spin,chugAt,cutAt,chipAt;public Vector3 last;}
public sealed class OddHenRig{public Transform t,head,left,right;}
public sealed class OddField{
    public int[] mask,drawn;                        // one bit per square metre that can be mown, and what the sheet shows
    public float[] high;                            // ground at the corners of the squares
    public Transform[] clumps;public Mesh sheet;public int bloom=-1,squares;
}
public partial class Scenery {
    static readonly RaycastHit[] oddHits=new RaycastHit[16];
    // Soil under a place. Cars, people and dropped furniture on top of it do not count.
    public float OddSoil(float x,float z,out bool grass){
        grass=false;float y=Region.Ground(x,z),best=y;
        int n=Physics.RaycastNonAlloc(new Vector3(x,y+2.4f,z),Vector3.down,oddHits,4,Solid,QueryTriggerInteraction.Ignore);
        for(int i=0;i<n;i++){
            var h=oddHits[i];bool lawn=greens.ContainsKey(h.collider);
            if(!lawn&&!landscapes.Contains(h.collider)&&h.point.y>.18f)continue;
            if(h.point.y>=best||lawn)best=Max(best,h.point.y);
            if(h.normal.y>.72f&&Growth(x,z,h).x>.1f)grass=true;
        }
        return best;
    }
    Transform OddPart(string name,Vector3 at,Transform parent,System.Action<StreetMesh> shape,bool shade=true){
        var t=Group(name,at,0,parent);var g=new StreetMesh();g.Begin(t,townMat);shape(g);g.Reset();g.Finish();
        var r=t.GetComponent<MeshRenderer>();if(r&&!shade)r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        return t;
    }
    public bool OddLawnFloor(Collider c)=>greens.ContainsKey(c);
    public Transform OddRoot()=>Group("Odd jobs",Vector3.zero);
    // Origin on the ground under the deck, front along Z. The bar sits where the pushing pose puts the hands.
    public OddMowerRig OddMower(Transform parent){
        var rig=new OddMowerRig{t=Group("Mower",Vector3.zero,0,parent)};
        OddPart("Deck",Vector3.zero,rig.t,g=>{
            g.Block(0,.17f,.02f,.54f,.1f,.6f,"b8392c");g.Block(0,.12f,.02f,.58f,.05f,.64f,"8f2c22");
            g.Block(0,.265f,.05f,.26f,.1f,.27f,"33353b");g.Ring(V(0,.31f,.05f),.075f,.115f,.1f,"44484f",10);g.Ring(V(0,.385f,.05f),.02f,.1f,.0f,"5a5f67",10);
            g.Block(.15f,.29f,.13f,.09f,.08f,.12f,"d9a441");g.Ring(V(.15f,.33f,.13f),.025f,.022f,.018f,"26242b",6);
            g.Rod(V(-.14f,.27f,.14f),V(-.24f,.25f,.2f),.022f,"8d929b");
            g.Block(0,.31f,-.4f,.4f,.27f,.3f,"5d6a48");g.Block(0,.455f,-.4f,.42f,.03f,.32f,"26242b");
            for(int s=-1;s<=1;s+=2){g.Rod(V(s*.22f,.2f,-.22f),V(s*.25f,.72f,-.56f),.013f,"9aa0a8");g.Rod(V(s*.25f,.72f,-.56f),V(s*.27f,1.09f,-.78f),.013f,"9aa0a8");}
            g.Rod(V(-.28f,1.09f,-.78f),V(.28f,1.09f,-.78f),.019f,"26242b");g.Rod(V(-.25f,.76f,-.585f),V(.25f,.76f,-.585f),.01f,"9aa0a8");
            g.Block(.12f,.8f,-.6f,.07f,.025f,.03f,"26242b");
        });
        Transform Axle(float z)=>OddPart("Axle",V(0,.1f,z),rig.t,g=>{
            for(int s=-1;s<=1;s+=2){
                g.Place(s*.31f,0,0,0,0,-90*s);
                g.Ring(V(0,-.03f,0),.06f,.1f,.1f,"26242b",12);g.Ring(V(0,.03f,0),.004f,.1f,.062f,"26242b",12);g.Ring(V(0,.028f,0),.012f,.062f,0,"d8d2c4",6);
                g.Block(.04f,.036f,0,.06f,.008f,.018f,"b8392c");
            }
        });
        rig.front=Axle(.24f);rig.back=Axle(-.22f);
        return rig;
    }
    // A fuel can marks the place where the mower belongs.
    public void OddStand(Transform parent,Vector3 at,float yaw){
        var t=OddPart("Fuel can",at,parent,g=>{
            g.Place(0,0,0,yaw);
            g.Block(0,.14f,0,.2f,.27f,.13f,"b8392c");g.Block(0,.3f,-.01f,.12f,.03f,.03f,"8f2c22");g.Rod(V(.06f,.27f,0),V(.13f,.37f,0),.016f,"26242b");
        });
    }
    // Two or three clumps in a ring of stones. Each time the mower goes over, one more clump stays flat.
    public Transform[] OddBed(Transform parent,Vector4 bed,int salt){
        float y=OddSoil(bed.x,bed.y,out _);var clumps=new Transform[3];
        OddPart("Flower bed",V(bed.x,y,bed.y),parent,g=>{
            for(int i=0;i<14;i++){float a=PI*i/7,k=.92f+.16f*Rnd(i,salt,3);g.Place(Cos(a)*bed.z*k,.03f,Sin(a)*bed.w*k,i*41,0,0);g.Block(0,0,0,.2f,.12f+.05f*Rnd(i,salt,4),.15f,i%3==0?"9a948a":"857f77");}
            g.Reset();g.Block(0,.012f,0,bed.z*1.35f,.05f,bed.w*1.35f,"4b382b");g.Block(0,.01f,0,bed.z*1.7f,.045f,bed.w*.8f,"4b382b");
        });
        string[] heads={"f0c04a","d8576b","efe9dc","8e62b8"};
        for(int c=0;c<3;c++){
            int n=c;
            clumps[c]=OddPart("Flowers",V(bed.x+(c-1)*bed.z*.5f,y+.03f,bed.y),parent,g=>{
                for(int i=0;i<7;i++){
                    float x=(Rnd(i,n,salt+5)-.5f)*bed.z*.55f,z=(Rnd(i,n,salt+6)-.5f)*bed.w*1.2f,h=.26f+.2f*Rnd(i,n,salt+7);
                    g.Rod(V(x,0,z),V(x+.02f,h,z),.009f,"4f7a3a");g.Place(x,h*.45f,z,i*70,0,32);g.Block(.05f,0,0,.1f,.008f,.035f,"5b8a43");
                    g.Place(x+.02f,h,z,i*50,18);g.Block(0,0,0,.13f,.022f,.05f,heads[(i+n)%4]);g.Block(0,0,0,.05f,.022f,.13f,heads[(i+n)%4]);g.Block(0,.018f,0,.045f,.025f,.045f,(i+n)%4==0?"8a5a2a":"f2d24b");g.Reset();
                }
            },false);
        }
        return clumps;
    }
    public Mesh OddSheet(Transform parent){
        var t=Group("Mown grass",Vector3.zero,0,parent);var mesh=new Mesh{name="Mown grass"};mesh.MarkDynamic();
        t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;var r=t.gameObject.AddComponent<MeshRenderer>();
        r.sharedMaterial=townMat;r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;return mesh;
    }
    static readonly string[] oddCoats={"efe6d3","b5713d","8a4a2c","d8c7a0"};
    public OddHenRig OddHen(Transform parent,int kind){
        string coat=oddCoats[kind%4],dark=kind%4==0?"cfc3aa":kind%4==3?"b39f74":"5e3420";
        var rig=new OddHenRig{t=Group("Hen",Vector3.zero,0,parent)};
        OddPart("Body",Vector3.zero,rig.t,g=>{
            g.Place(0,.27f,0,0,70);
            g.Ring(V(0,-.19f,0),.09f,.035f,.105f,coat,9);g.Ring(V(0,-.1f,0),.13f,.105f,.13f,coat,9);g.Ring(V(0,.03f,0),.12f,.13f,.075f,coat,9);g.Ring(V(0,.15f,0),.03f,.075f,.0f,coat,9);
            g.Place(0,.38f,-.18f,0,-28);g.Block(0,0,0,.035f,.19f,.1f,dark);g.Place(0,.35f,-.2f,0,-52);g.Block(0,0,0,.06f,.16f,.07f,coat);
            g.Reset();
            for(int s=-1;s<=1;s+=2){g.Rod(V(s*.055f,0,.01f),V(s*.055f,.17f,0),.011f,"e09a3a");g.Block(s*.055f,.008f,.035f,.055f,.014f,.09f,"e09a3a");}
        });
        rig.head=OddPart("Head",V(0,.34f,.12f),rig.t,g=>{
            g.Place(0,0,0,0,14);g.Ring(V(0,-.05f,0),.15f,.075f,.045f,coat,8);g.Reset();
            g.Ring(V(0,.09f,.025f),.05f,.042f,.052f,coat,8);g.Ring(V(0,.14f,.025f),.04f,.052f,.018f,coat,8);
            g.Block(0,.195f,.025f,.016f,.055f,.085f,"c9372c");g.Block(0,.215f,.045f,.016f,.045f,.025f,"c9372c");
            g.Block(0,.13f,.09f,.022f,.022f,.05f,"e8a03c");g.Block(0,.095f,.075f,.02f,.045f,.02f,"c9372c");
            for(int s=-1;s<=1;s+=2)g.Block(s*.045f,.145f,.045f,.014f,.018f,.018f,"17151c");
        });
        Transform Wing(int s)=>OddPart("Wing",V(s*.115f,.35f,.03f),rig.t,g=>{
            g.Block(s*.01f,-.055f,-.03f,.022f,.12f,.19f,dark);g.Block(s*.012f,-.12f,-.075f,.018f,.05f,.15f,coat);
        });
        rig.left=Wing(-1);rig.right=Wing(1);
        return rig;
    }
    // Origin on the ground under the middle, wire front along Z.
    public Transform OddCoop(Transform parent,Vector3 at,float yaw){
        var t=Group("Hen coop",at,yaw,parent);
        OddPart("Coop",Vector3.zero,t,g=>{
            for(int x=-1;x<=1;x+=2)for(int z=-1;z<=1;z+=2)g.Block(x*.84f,.2f,z*.42f,.09f,.4f,.09f,"7a5236");
            g.Block(0,.4f,0,1.84f,.06f,1,"8a5d3c");g.Block(0,.76f,-.47f,1.84f,.7f,.05f,"8f6847");
            for(int s=-1;s<=1;s+=2)g.Block(s*.9f,.76f,0,.05f,.7f,.96f,"9c7350");
            for(int i=0;i<4;i++)g.Block(0,.52f+i*.17f,-.499f,1.82f,.012f,.01f,"6d4a31");
            g.Block(0,1.1f,.46f,1.84f,.06f,.05f,"7a5236");g.Block(0,.46f,.46f,1.84f,.06f,.05f,"7a5236");g.Block(.36f,.78f,.46f,.05f,.62f,.05f,"7a5236");
            for(int i=0;i<13;i++)if(i!=9)g.Rod(V(-.84f+i*.14f,.48f,.465f),V(-.84f+i*.14f,1.08f,.465f),.006f,"9aa0a8");
            for(int i=0;i<3;i++)g.Rod(V(-.88f,.62f+i*.15f,.47f),V(.88f,.62f+i*.15f,.47f),.005f,"9aa0a8");
            g.Rod(V(.44f,.78f,.5f),V(.56f,.78f,.5f),.013f,"3a3c42");
            g.Place(0,1.3f,-.3f,0,-27);g.Block(0,0,0,2.06f,.05f,.76f,"5c4a42");g.Place(0,1.3f,.3f,0,27);g.Block(0,0,0,2.06f,.05f,.76f,"6a564c");
            g.Reset();g.Block(0,1.24f,0,1.8f,.24f,.5f,"8f6847");g.Block(0,.45f,0,1.76f,.04f,.88f,"c9a659");
            g.Place(.62f,.2f,.78f,0,33);g.Block(0,0,0,.34f,.03f,.74f,"8a5d3c");for(int i=-2;i<=2;i++)g.Block(0,.025f,i*.14f,.32f,.02f,.03f,"6d4a31");
        });
        var box=t.gameObject.AddComponent<BoxCollider>();box.center=V(0,.72f,0);box.size=V(1.9f,1.44f,1.02f);
        return t;
    }
}
