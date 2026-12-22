using UnityEngine;
using static Scenery;
using static TownState;
using static UnityEngine.Mathf;

// Where finds come from. Each spot in Bins is dressed as the thing people really throw out there, and one part of it
// (a lid, a door, a flap) hangs on lids[index]: Pickup.cs turns that part about its local X axis while someone searches.
public partial class Scenery {
    // Hangs a lid by its back edge, or a door by one side when upright is not zero.
    Transform Flap(Transform t,float x,float y,float z,int upright=0){
        var hinge=Group("Hinge",V(x,y,z),0,t);hinge.localEulerAngles=V(0,0,90*upright);
        return Group("Lid",Vector3.zero,0,hinge);
    }
    // A door on a side hinge. It is w wide towards dir and opens to the front.
    void Leaf(Transform lid,int dir,float w,float h,string col,int trimEvery=0,string trim=steel){
        // Inside the hinge X points up, so width runs along Y.
        float y=-w*.5f;
        Box(lid,0,y,0,h,w,.035f,col);
        for(int i=1;i<=trimEvery;i++)Box(lid,h*(.5f-i/(trimEvery+1f)),y,-.02f,.03f,w*.86f,.02f,trim);
        Box(lid,0,-w*.88f,-.04f,.12f,.03f,.04f,trim);
    }
    void Crate(int index){
        float lift=index==4?.23f:.115f,yaw=index==1||index==3?180:index==0||index==7||index==4||index==5?-90:index==6?90:0;
        var at=Bins[index];if(!Region.Core(at.x,at.z))lift+=Region.Ground(at.x,at.z);
        var t=Group(BinNames[index],at+Vector3.up*lift,yaw);
        m.Begin(Group("Junk",Vector3.zero,0,t),townMat);
        switch(index){
            case 0:MovingVan(t);break;
            case 1:lids[index]=SalvageSkip(t);break;
            case 2:lids[index]=PartsCabinet(t);break;
            case 3:lids[index]=HouseClearance(t);break;
            case 4:lids[index]=WashedUp(t);break;
            case 5:lids[index]=KerbPile(t);break;
            case 6:lids[index]=StorageUnit(t);break;
            default:lids[index]=Footlocker(t,index==7);break;
        }
        m.Finish();
    }
    // Tail of the van: what the last customer never came back for, stacked on the lowered lift.
    void MovingVan(Transform t){
        m.Block(0,.1f,.2f,1.7f,.08f,1.5f,"70757a",15);
        for(int s=-1;s<=1;s+=2)m.Block(s*.8f,.62f,.86f,.07f,1.1f,.07f,"4b5157");
        // Steel travel trunk with worn corners
        m.Block(0,.43f,.02f,1.18f,.52f,.62f,"4c5b52",0);
        for(int s=-1;s<=1;s+=2){m.Block(s*.55f,.43f,-.3f,.07f,.54f,.03f,"8f8466");m.Block(s*.3f,.6f,-.31f,.08f,.12f,.03f,"a99a6e");}
        m.Block(0,.43f,.02f,.92f,.5f,.5f,"221f1e");
        m.Solid(V(0,.38f,.1f),V(1.3f,.6f,.8f));
        var lid=lids[0]=Flap(t,0,.7f,.33f);
        Box(lid,0,.03f,-.32f,1.2f,.07f,.65f,"56675d");Box(lid,0,.07f,-.32f,1.1f,.02f,.06f,"8f8466");Box(lid,0,.02f,-.65f,.12f,.08f,.03f,"a99a6e");
        // Rolled rug, lamp and moving blankets beside it
        m.Rod(V(-.95f,.18f,-.35f),V(-.78f,1.55f,.5f),.12f,"7d4a3b");m.Rod(V(-.93f,.36f,-.24f),V(-.92f,.44f,-.19f),.13f,"c9b48c");
        for(int i=0;i<4;i++)Tilted(.92f,.17f+i*.07f,.35f,.56f,.065f,.7f,new[]{"4d5a72","66635b","4d5a72","705348"}[i],0,i*5-8);
        m.Rod(V(.9f,.42f,.3f),V(.93f,1.02f,.34f),.018f,"8f8466");m.Ring(V(.93f,.98f,.34f),.24f,.19f,.11f,"c8b58f",8);
    }
    // Roll-off skip full of scrap with a drop flap at the front.
    Transform SalvageSkip(Transform t){
        const string c="7a5a34";
        float w=1.35f;
        for(int s=-1;s<=1;s+=2){
            Vector3 a=V(s*w*.8f,.08f,-.42f),b=V(s*w*.8f,.08f,.62f),d=V(s*w,1.0f,-.5f),e=V(s*w,1.0f,.95f);
            if(s>0){m.Face(a,d,e,b,c,15);m.Face(a,b,e,d,"2b2622",0);}else{m.Face(a,b,e,d,c,15);m.Face(a,d,e,b,"2b2622",0);}
            m.Block(s*w,1.0f,.22f,.09f,.08f,1.5f,"5d4529");m.Rod(V(s*(w+.03f),.7f,.1f),V(s*(w+.03f),.7f,.42f),.06f,"46382a");
            // Fixed front cheeks either side of the flap
            m.Face(V(s*.66f,.08f,-.42f),V(s*.66f,1,-.5f),V(s*w,1,-.5f),V(s*w*.8f,.08f,-.42f),c,15);
            m.Face(V(s*w*.8f,.08f,-.42f),V(s*w,1,-.5f),V(s*.66f,1,-.5f),V(s*.66f,.08f,-.42f),c,15);
        }
        m.Face(V(w*.8f,.08f,.62f),V(w,1,.95f),V(-w,1,.95f),V(-w*.8f,.08f,.62f),c,15);m.Face(V(-w*.8f,.08f,.62f),V(-w,1,.95f),V(w,1,.95f),V(w*.8f,.08f,.62f),"2b2622",0);
        m.Block(0,.52f,.18f,2.2f,.24f,1.05f,"4a4038");
        // Scrap: pipes, a door panel, a drum, a radiator
        m.Rod(V(-1,.6f,.5f),V(.4f,1.32f,.2f),.045f,galv);m.Rod(V(-.2f,.55f,.7f),V(1.2f,1.25f,.45f),.035f,"8a5a3a");
        Tilted(.55f,.86f,.55f,.95f,.05f,.7f,"8f3b32",15,20,-34,12);Tilted(-.55f,.76f,.4f,.7f,.08f,.5f,"6d7a74",15,-12,25,-8);
        m.Place(-.75f,.62f,.62f,0,70,30);m.Ring(Vector3.zero,.7f,.24f,.24f,"3f5a72",9);m.Reset();
        for(int i=0;i<5;i++)Tilted(.1f+i*.09f,.82f,.12f,.04f,.5f,.5f,galv,0,8,0,18);
        m.Solid(V(0,.5f,.3f),V(2.5f,.98f,1.3f));
        var lid=Flap(t,0,.99f,-.49f);
        // The flap hangs down when shut, so its own drawing is turned a quarter.
        var panel=Group("Panel",Vector3.zero,0,lid);panel.localEulerAngles=V(-90,0,0);
        Box(panel,0,0,-.45f,1.3f,.04f,.88f,"866339");
        for(int i=-1;i<=1;i++)Box(panel,i*.45f,.03f,-.45f,.07f,.03f,.86f,"5d4529");
        Box(panel,0,.05f,-.78f,.5f,.03f,.05f,galv);
        return lid;
    }
    // Workshop cabinet with parts bins on top. Used gearboxes and alternators end up here.
    Transform PartsCabinet(Transform t){
        const string c="4a6270";
        m.Block(0,.5f,.3f,1.5f,.94f,.05f,c,15);
        for(int s=-1;s<=1;s+=2){m.Block(s*.75f,.5f,.05f,.05f,.94f,.56f,c,15);m.Block(s*.7f,.05f,.02f,.08f,.1f,.5f,"33424b");}
        m.Block(0,.98f,.05f,1.58f,.05f,.62f,"5b7584");m.Block(0,.06f,.05f,1.5f,.04f,.54f,c);m.Block(0,.52f,.06f,1.46f,.03f,.5f,"33424b");
        m.Block(.37f,.5f,-.23f,.72f,.9f,.03f,c,15);m.Block(.08f,.55f,-.26f,.03f,.14f,.03f,galv);
        for(int i=0;i<4;i++){Tilted(-.55f+i*.33f,.66f,.05f,.24f,.2f,.3f,i%2==0?"8a5a3a":galv,0,i*13);if(i<3)Can(-.5f+i*.36f,.08f,.06f,.12f,.24f,i==1?"8f3b32":"55584f");}
        // Open-fronted bins on the counter
        for(int i=0;i<4;i++){string b=new[]{"a8392f","3f6a8a","b58a35","3f6a8a"}[i];m.Block(-.54f+i*.36f,1.05f,.18f,.32f,.1f,.24f,b);m.Block(-.54f+i*.36f,1.14f,.29f,.32f,.12f,.03f,b);m.Block(-.54f+i*.36f,1.1f,.17f,.26f,.05f,.18f,"55504a");}
        Tyre(1.12f,0,.05f);Tyre(1.14f,.2f,.03f);Tyre(1.1f,.4f,.07f);m.Rod(V(1.5f,0,.3f),V(1.46f,1.25f,.42f),.05f,rust);
        m.Solid(V(0,.5f,.06f),V(1.58f,1f,.62f));m.Solid(V(1.12f,.3f,.05f),V(.68f,.6f,.68f));
        var lid=Flap(t,-.75f,.5f,-.23f,1);
        Leaf(lid,1,.74f,.9f,c,2,"33424b");return lid;
    }
    // A cleared house: wardrobe, mattress, chair and a standard lamp under a tarpaulin.
    Transform HouseClearance(Transform t){
        const string c="7a5236";
        for(int s=-1;s<=1;s+=2){m.Rod(V(s*1.75f,0,.95f),V(s*1.75f,2.55f,.95f),.045f,galv);m.Rod(V(s*1.75f,0,-.75f),V(s*1.75f,2.2f,-.75f),.045f,galv);}
        for(int i=0;i<4;i++){
            float a=-1.8f+i*.9f,b=a+.9f;
            float Sag(float x)=>-.13f*(1-Pow(x/1.8f,2));
            m.Face(V(a,2.2f+Sag(a),-.95f),V(a,2.58f+Sag(a),1.05f),V(b,2.58f+Sag(b),1.05f),V(b,2.2f+Sag(b),-.95f),tarp,0);
            m.Face(V(b,2.19f+Sag(b),-.95f),V(b,2.57f+Sag(b),1.05f),V(a,2.57f+Sag(a),1.05f),V(a,2.19f+Sag(a),-.95f),"33495d",0);
        }
        // Low sideboard in front, everything tall stands behind the line of sight
        m.Block(0,.46f,.32f,1.3f,.8f,.04f,c,16);for(int s=-1;s<=1;s+=2)m.Block(s*.64f,.46f,.06f,.04f,.8f,.52f,c,16);
        m.Block(0,.87f,.06f,1.38f,.05f,.6f,"8d6243",16);m.Block(0,.08f,.06f,1.3f,.04f,.52f,c,16);m.Block(0,.46f,.08f,1.24f,.03f,.44f,"5b3d28",16);
        m.Block(.33f,.46f,-.2f,.62f,.76f,.03f,c,16);m.Block(.1f,.5f,-.23f,.04f,.04f,.04f,gold);
        for(int i=0;i<5;i++)Tilted(-.5f+i*.09f,.6f,.1f,.07f,.24f,.2f,new[]{"8f3b32","3f5a72","b5a06a","5d6b4a","6a4a5a"}[i],0,0,0,i==4?14:0);
        m.Block(-.35f,.2f,.08f,.4f,.18f,.3f,"6f6a5e");
        Can(.42f,.9f,.1f,.1f,.26f,"a9b3ad");m.Block(-.3f,1f,.16f,.44f,.2f,.2f,"514a42");
        m.Block(1.25f,.98f,.5f,.86f,1.9f,.56f,"6d4a30",16,true);m.Block(1.25f,.98f,.21f,.03f,1.8f,.02f,"3d2a1b");
        Mattress(-1.24f,.72f,.78f,0,-74);m.Solid(V(-1.24f,.7f,.72f),V(1.38f,1.4f,.5f));
        m.Place(-1.3f,0,-.12f,24);m.Block(0,.44f,0,.42f,.05f,.42f,"8d6243",16);m.Block(0,.75f,.2f,.42f,.56f,.04f,"8d6243",16);
        for(int a=-1;a<=1;a+=2)for(int b=-1;b<=1;b+=2)m.Block(a*.18f,.21f,b*.18f,.04f,.43f,.04f,"6d4a30");m.Reset();
        m.Solid(V(0,.45f,.08f),V(1.36f,.88f,.6f));
        var lid=Flap(t,-.64f,.46f,-.2f,1);
        Leaf(lid,1,.63f,.76f,c,1,"5b3d28");return lid;
    }
    // Broken freight crate, net and driftwood that the tide left against the pier.
    Transform WashedUp(Transform t){
        SlatCrate(0,.02f,.05f,1.24f,.68f,.8f,"7f7460");
        m.Block(0,.2f,.05f,1.12f,.3f,.68f,"57534a");
        for(int i=0;i<4;i++)Tilted(-.36f+i*.25f,.42f,.05f,.2f,.18f,.3f,new[]{"3f5a72","8a5a3a","6d6a60","a08a55"}[i],0,i*19);
        // Seaweed and a snapped plank
        for(int i=0;i<7;i++)m.Ring(V(-.7f+i*.24f,.02f,-.42f+.1f*Sin(i*2f)),.05f,.13f,.03f,i%2==0?"4a5a33":"5d6235",5);
        Tilted(.86f,.1f,-.1f,.16f,.04f,1.15f,"7f7460",16,24,-6);
        // Coil of rope, floats and a slumped net
        for(int i=0;i<4;i++)m.Ring(V(-.95f,.01f+i*.055f,.3f),.055f,.24f-.015f*i,.24f-.015f*i,"a8946a",9);
        for(int i=0;i<3;i++){float a=.98f+i*.2f;m.Ring(V(a,.05f,.52f-i*.06f),.12f,.05f,.12f,i==1?"c4b89a":"b5562f",7);m.Ring(V(a,.17f,.52f-i*.06f),.1f,.12f,.03f,i==1?"c4b89a":"b5562f",7);}
        for(int i=0;i<7;i++)m.Rod(V(.7f+i*.1f,.04f,.62f),V(.82f+i*.07f,.42f-.03f*i,.42f),.012f,"4d6a66");
        m.Rod(V(-1.25f,.08f,-.2f),V(-.72f,.13f,.62f),.07f,"8d8270");
        m.Solid(V(0,.35f,.05f),V(1.26f,.7f,.84f));
        var lid=Flap(t,0,.72f,.44f);
        for(int i=0;i<4;i++)Box(lid,.01f*(i%2),.02f,-.12f-i*.2f,i==2?.96f:1.26f,.035f,.17f,i%2==0?"8d816b":"776c59");
        for(int s=-1;s<=1;s+=2)Box(lid,s*.5f,.045f,-.42f,.09f,.03f,.76f,"6b604f");
        return lid;
    }
    // Bulky-waste day: a tired sofa, a chest of drawers and the lamp nobody wanted, stacked square to the kerb.
    Transform KerbPile(Transform t){
        const string c="a0835c";
        m.Place(-1.5f,0,.28f,8);SofaAt("6b7a5a","56634a");m.Solid(V(0,.42f,.05f),V(2,.82f,.9f));m.Reset();
        m.Block(0,.42f,.3f,.96f,.8f,.04f,c,16);for(int s=-1;s<=1;s+=2)m.Block(s*.47f,.42f,.04f,.04f,.8f,.54f,c,16);
        m.Block(0,.84f,.04f,1.04f,.05f,.6f,"b3946a",16);m.Block(0,.04f,.04f,.96f,.05f,.54f,c,16);m.Block(0,.66f,-.22f,.9f,.2f,.03f,"b3946a",16);
        m.Block(0,.66f,-.25f,.14f,.03f,.03f,"4a4640");m.Block(0,.26f,.08f,.86f,.3f,.4f,"4a4038");
        m.Block(.05f,1.02f,.16f,.62f,.32f,.3f,"3a3d42");m.Block(.05f,1.02f,.005f,.5f,.25f,.01f,"55656b");
        // Rolled carpet, dead plant, two tied bags
        m.Place(.98f,0,.22f);m.Rod(V(0,.02f,.16f),V(-.12f,1.42f,.3f),.13f,"7a4c46");m.Ring(V(.42f,0,-.05f),.26f,.13f,.17f,"9a5a3c",8);
        for(int i=0;i<5;i++)m.Rod(V(.42f,.24f,-.05f),V(.42f+.24f*Cos(i*1.3f),.6f+.05f*i,-.05f+.22f*Sin(i*1.3f)),.012f,"8a7a45");m.Reset();
        TrashBag(1.72f,0,.2f);TrashBag(2.1f,0,.34f,.84f,"5d6a72");Mattress(-.4f,.74f,.86f,2,-80,"b5ab98");
        m.Solid(V(0,.44f,.06f),V(1.04f,.86f,.62f));m.Solid(V(-.3f,.6f,.8f),V(1.7f,1.2f,.3f));m.Solid(V(1.7f,.3f,.24f),V(1.1f,.6f,.5f));
        var lid=Flap(t,-.45f,.3f,-.24f,1);
        Leaf(lid,1,.88f,.44f,"b3946a",0,"4a4640");return lid;
    }
    // One steel storage unit with its door off the latch.
    Transform StorageUnit(Transform t){
        const string c="6f7f74";
        float w=1.25f;
        m.Block(0,.04f,.5f,2.6f,.08f,1.7f,"6b6a66",13);
        for(int s=-1;s<=1;s+=2)m.Block(s*w,1.2f,.62f,.06f,2.3f,1.45f,c,15,true);
        m.Block(0,1.2f,1.33f,2.5f,2.3f,.06f,c,15,true);m.Block(0,2.38f,.6f,2.66f,.09f,1.6f,"55625a",15,true);
        for(int s=-1;s<=1;s+=2)m.Block(s*.98f,1.2f,-.12f,.52f,2.3f,.06f,c,15,true);
        m.Block(0,2.2f,-.12f,1.5f,.3f,.06f,"55625a",15);
        // Shelves with paint, a bicycle frame and a rolled hose behind the opening
        for(int i=0;i<2;i++)m.Block(0,.5f+i*.52f,1.04f,2.3f,.04f,.42f,greyWood,16);
        for(int i=0;i<6;i++)Can(-.95f+i*.36f,.52f,1.02f,.12f,.25f,new[]{"b9b2a2","8f3b32","3f5a72","b9b2a2","b58a35","5d6b4a"}[i],"8d9391");
        for(int i=0;i<4;i++)m.Block(-.85f+i*.55f,1.2f,1.02f,.4f,.28f,.32f,i%2==0?"4c5b52":"7a5236",i%2==0?0:16);
        Tyre(-.7f,.08f,.62f,.3f);m.Block(.55f,.3f,.62f,.62f,.42f,.42f,"4a5a6e");m.Block(.55f,.53f,.62f,.66f,.06f,.46f,"3a4857");
        TrashBag(1.75f,-.02f,.4f);m.Rod(V(1.55f,0,1),V(1.45f,1.6f,1.1f),.04f,timber);
        // Opening faces the player: a tall leaf that swings aside
        var lid=Flap(t,-.72f,1.06f,-.13f,1);
        Leaf(lid,1,1.44f,1.96f,"7d8f83",3,"55625a");return lid;
    }
    // Wooden footlocker in the cabin, steel one in the camp shed.
    Transform Footlocker(Transform t,bool cabin){
        string c=cabin?"6f5134":"5a6a4a",band=cabin?"4a4640":"3f4a34";int k=cabin?16:0;
        m.Block(0,.24f,.05f,1.2f,.4f,.6f,c,k);m.Block(0,.26f,.05f,1.08f,.38f,.48f,"2a2521");
        for(int s=-1;s<=1;s+=2){m.Block(s*.42f,.24f,-.26f,.08f,.4f,.02f,band);m.Block(s*.62f,.28f,.05f,.04f,.08f,.2f,band);}
        for(int i=0;i<3;i++)Tilted(-.34f+i*.34f,.36f,.05f,.28f,.16f,.38f,new[]{"7a4c46","4d5a72","8a7a55"}[i],0,i*9-8);
        // Boots, a lantern and a coil of rope around it
        for(int s=0;s<2;s++){m.Block(.78f+s*.14f,.12f,.12f,.11f,.24f,.12f,"4a3527");m.Block(.78f+s*.14f,.04f,.05f,.11f,.08f,.26f,"3a2a1f");}
        if(cabin){Can(-.82f,0,.14f,.1f,.04f,band);Can(-.82f,.04f,.14f,.07f,.16f,"b5a06a",band);Can(-.82f,.2f,.14f,.09f,.04f,band);}
        else for(int i=0;i<3;i++)m.Ring(V(-.82f,i*.05f,.12f),.05f,.2f,.2f,"a8946a",9);
        m.Solid(V(0,.24f,.05f),V(1.22f,.48f,.62f));
        var lid=Flap(t,0,.45f,.34f);
        Box(lid,0,.035f,-.3f,1.24f,.08f,.63f,cabin?"7d5c3c":"67785a");for(int s=-1;s<=1;s+=2)Box(lid,s*.42f,.08f,-.3f,.08f,.012f,.62f,band);
        Box(lid,0,.02f,-.63f,.12f,.1f,.03f,gold);
        return lid;
    }
}
