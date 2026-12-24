using UnityEngine;
using static Scenery;
using static TownState;
using static UnityEngine.Mathf;

// Buildings and props for the addresses in Places.cs. Runs after the seeded town is finished and draws no Random numbers.
public partial class Scenery {
    void BuildSites(){
        for(int i=0;i<Vendors.Length;i++)VendingMachine(Vendors[i].kind,Vendors[i].at,Vendors[i].yaw);
        foreach(var p in Pumps)PetrolStation(p);
        Bungalow(TownState.House);StorageWarehouse(TownState.Warehouse);
        RouteDepot(Ventures[0].at);CoinLaundry(Ventures[1].at);CarWash(Ventures[2].at);FoodCart(Ventures[3].at);
        foreach(var a in Addresses)Doorstep(a.name,a.at);
        PoacherCamp(Poacher);FishStallAt(FishStall);
        for(int i=0;i<Dens.Length;i++)Den(Dens[i],i);
        FunSites();
    }
    Transform Site(string name,Vector3 at,float yaw=0){
        var t=Group(name,at,yaw);m.Begin(t,townMat);return t;
    }
    // Lettering that faces +Z of its parent. TextMesh itself reads from the other side.
    void Letters(Transform t,string words,float x,float y,float z,float size,string col)=>Sign(t,words,x,y,z,size,col,180);
    // A straight wall with openings. Walk around the building so that the outside is on the right hand.
    // Openings come in fours: distance along the wall, width, sill height, head height.
    void Wall(float x0,float z0,float x1,float z1,float y0,float h,string outside,string inside,int kind,params float[] holes){
        const float t=.22f;
        bool alongX=Abs(x1-x0)>Abs(z1-z0);float len=alongX?Abs(x1-x0):Abs(z1-z0),dir=Mathf.Sign(alongX?x1-x0:z1-z0);
        // Right-hand side of the walking direction
        float side=alongX?-dir:dir;
        void Piece(float a,float b,float lo,float hi){
            if(b-a<.02f||hi-lo<.02f)return;
            float mid=(a+b)*.5f*dir,cy=y0+(lo+hi)*.5f,wide=b-a,tall=hi-lo;
            for(int k=-1;k<=1;k+=2){
                string c=k>0?outside:inside;int q=k>0?kind:0;
                if(alongX)m.Block(x0+mid,cy,z0+side*k*t*.25f,wide,tall,t*.5f,c,q);else m.Block(x0+side*k*t*.25f,cy,z0+mid,t*.5f,tall,wide,c,q);
            }
            m.Solid(alongX?V(x0+mid,cy,z0):V(x0,cy,z0+mid),alongX?V(wide,tall,t):V(t,tall,wide));
        }
        float at=0;
        for(int i=0;i+3<holes.Length;i+=4){
            float a=holes[i]-holes[i+1]*.5f,b=holes[i]+holes[i+1]*.5f;
            Piece(at,a,0,h);Piece(a,b,0,holes[i+2]);Piece(a,b,holes[i+3],h);at=b;
            // Trim around the opening, and glass where there is a sill
            float lo=y0+holes[i+2],hi=y0+holes[i+3],c=holes[i]*dir,w=holes[i+1];const float f=.09f;
            void Trim(float along,float y,float ww,float hh){
                if(alongX)m.Block(x0+along,y,z0,ww,hh,t+.09f,ivory);else m.Block(x0,y,z0+along,t+.09f,hh,ww,ivory);
            }
            Trim(c,hi+f*.5f,w+f*2,f);Trim(c-w*.5f-f*.5f,(lo+hi)*.5f,f,hi-lo);Trim(c+w*.5f+f*.5f,(lo+hi)*.5f,f,hi-lo);
            if(holes[i+2]>.3f){
                Trim(c,lo-f*.5f,w+f*2,f);Trim(c,(lo+hi)*.5f,.05f,hi-lo);
                var p=alongX?V(x0+c,(lo+hi)*.5f,z0):V(x0,(lo+hi)*.5f,z0+c);var u=alongX?Vector3.right*w*.5f:Vector3.forward*w*.5f;var v=Vector3.up*(hi-lo)*.5f;
                m.Quad(p,u,v,"4d6470",2);m.Quad(p,-u,v,"4d6470",2);
                m.Solid(p,alongX?V(w,hi-lo,.08f):V(.08f,hi-lo,w));
            }
        }
        Piece(at,len,0,h);
    }

    void VendingMachine(int kind,Vector3 at,float yaw){
        var t=Site(kind==0?"Coffee machine":"Drinks machine",at,yaw);
        string body=kind==0?"5a4334":"2e4a5c",trim=kind==0?"c9b08a":"93b5a0";
        m.Block(0,.97f,0,.98f,1.86f,.78f,body);m.Block(0,.05f,0,.9f,.1f,.7f,"2b2b2e");
        m.Block(0,1.83f,.4f,.9f,.2f,.03f,trim,5);
        if(kind==0){
            // Cup bay, brewing panel and a worn price card
            m.Block(-.1f,.86f,.385f,.4f,.46f,.03f,"1c1a19");m.Block(-.1f,.66f,.41f,.42f,.04f,.08f,galv);
            m.Ring(V(-.1f,.68f,.42f),.13f,.045f,.058f,"d9d2c2",8);m.Rod(V(-.1f,1.02f,.4f),V(-.1f,1.09f,.4f),.018f,galv);
            m.Block(-.1f,1.38f,.4f,.66f,.5f,.02f,"3a2b22");
            for(int i=0;i<6;i++)m.Block(-.28f+i%3*.18f,1.48f-i/3*.2f,.415f,.13f,.13f,.015f,i==4?"c98b4a":"a7774c");
        }else{
            m.Block(-.13f,1.14f,.395f,.64f,1.1f,.015f,"1f2a30",12);
            for(int r=0;r<4;r++){m.Block(-.13f,.74f+r*.26f,.41f,.6f,.02f,.02f,galv);for(int c=0;c<5;c++)m.Ring(V(-.37f+c*.12f,.75f+r*.26f,.42f),.16f,.036f,.036f,new[]{"a8392f","3f6a8a","b58a35","5d7b41"}[(r+c/2)%4],6);}
            m.Block(-.13f,.36f,.4f,.6f,.2f,.02f,"17191b");
        }
        m.Block(.36f,1.3f,.4f,.18f,.34f,.02f,"24262a");
        for(int i=0;i<9;i++)m.Block(.31f+i%3*.05f,1.37f-i/3*.06f,.415f,.034f,.04f,.01f,"b9b6ad");
        m.Block(.36f,1.02f,.405f,.1f,.14f,.02f,galv);m.Block(.36f,1.03f,.418f,.012f,.07f,.01f,"17191b");
        m.Solid(V(0,.96f,0),V(.98f,1.9f,.8f));
        lampSpots.Add(t.TransformPoint(V(0,2.1f,1.1f)));
        m.Finish();Letters(t,kind==0?"HOT COFFEE":"COLD DRINKS",0,1.83f,.42f,.12f,"26221f");
    }

    void PetrolStation(Vector3 at){
        var t=Site("Petrol station",at);
        const string post="b9b6ad",red2="8e3a30";
        m.Block(0,.012f,.4f,15,.03f,12.6f,"8a8780",13);                       // stained concrete apron, flush enough to drive on
        for(int i=0;i<4;i++)m.Block(-5.6f+i*3.7f,.03f,.4f,.04f,.006f,12.4f,"6a6862");
        m.Block(0,.09f,0,5.6f,.16f,1.15f,"a5a196",13,true);                   // island
        for(int s=-1;s<=1;s+=2){
            float x=s*1.25f;
            m.Block(x,.99f,0,.86f,1.64f,.56f,post,0,true);m.Block(x,1.86f,0,.92f,.14f,.62f,red2);
            for(int f=-1;f<=1;f+=2){
                m.Block(x,1.45f,f*.285f,.62f,.34f,.02f,"1f2a30",12);m.Block(x,1.5f,f*.3f,.44f,.1f,.01f,"b7c7a0",5);m.Block(x,.72f,f*.285f,.7f,.6f,.015f,red2);
                m.Block(x+.52f*s,1.18f,f*.12f,.09f,.3f,.1f,"26282b");
                for(int k=0;k<5;k++){float a=k/5f,b=(k+1)/5f;m.Rod(V(x+.56f*s,1.2f-.9f*Sin(a*PI)*.6f,f*(.12f+a*.16f)),V(x+.56f*s,1.2f-.9f*Sin(b*PI)*.6f,f*(.12f+b*.16f)),.018f,"26282b");}
            }
            m.Block(s*2.45f,2.2f,0,.2f,4.1f,.2f,post,0,true);
            m.Ring(V(s*2.2f,.17f,.35f),.62f,.18f,.2f,"5a6a4a",8);
        }
        // Canopy with a dirty underside and two tubes of light
        m.Block(0,4.42f,0,9.4f,.42f,6.6f,"c9c4b6",0,true);m.Block(0,4.42f,3.31f,9.44f,.3f,.05f,red2);m.Block(0,4.42f,-3.31f,9.44f,.3f,.05f,red2);
        for(int s=-1;s<=1;s+=2){m.Block(s*4.71f,4.42f,0,.05f,.3f,6.6f,red2);m.Block(s*2,4.19f,0,.24f,.05f,4.6f,"f2ead2",5);lampSpots.Add(at+V(s*2.2f,4,1.2f));}
        // Kiosk
        float z=-7.6f;
        m.Block(0,1.45f,z,8,2.9f,3.4f,"a79c88",13,true);m.Block(0,2.98f,z,8.4f,.2f,3.9f,"4d4f50");m.Block(0,.3f,z,8.06f,.5f,3.46f,"6d675c",13);
        m.Block(-1.9f,1.6f,z+1.71f,3.3f,1.3f,.05f,ivory);m.Block(-1.9f,1.6f,z+1.735f,3.1f,1.12f,.03f,"4d6470",2);
        m.Block(1.4f,1.15f,z+1.72f,1.1f,2.2f,.06f,ivory);m.Block(1.4f,1.15f,z+1.75f,.92f,2.02f,.03f,"3d5a52");m.Block(1.4f,1.5f,z+1.77f,.62f,.8f,.02f,"4d6470",2);
        m.Block(0,2.62f,z+1.76f,5.2f,.42f,.08f,red2);
        // Ice chest, gas bottles, tyres, a bin that nobody empties
        m.Block(3.1f,.62f,z+2.15f,1.3f,1.1f,.7f,"9fb0b4",0,true);m.Block(3.1f,1.2f,z+2.15f,1.34f,.07f,.74f,"5f7278");
        for(int i=0;i<3;i++)Can(-3.6f+i*.36f,0,z+2,.15f,.6f,i==1?"8e3a30":"b9b6ad");
        Tyre(5,0,z+.6f);Tyre(5.05f,.2f,z+.56f);Tyre(5,.4f,z+.63f);m.Solid(V(5,.3f,z+.6f),V(.7f,.6f,.7f));
        // Price board by the road
        m.Block(6.9f,1.7f,2.4f,.14f,3.4f,.14f,"5d5f60",0,true);m.Block(6.9f,3.1f,2.4f,1.5f,1.5f,.12f,"e0d9c6");m.Block(6.9f,3.62f,2.4f,1.54f,.46f,.14f,red2);
        m.Finish();
        Letters(t,"PINEBAY FUEL",0,2.62f,z+1.82f,.3f,ivory);Letters(t,"FUEL",6.9f,3.62f,2.49f,.3f,ivory);Letters(t,"REGULAR  3.29",6.9f,3.16f,2.49f,.15f,"2b2b2e");Letters(t,"DIESEL   3.74",6.9f,2.8f,2.49f,.15f,"2b2b2e");
        Sign(t,"FUEL",6.9f,3.62f,2.31f,.3f,ivory);Sign(t,"REGULAR  3.29",6.9f,3.16f,2.32f,.15f,"2b2b2e");Sign(t,"DIESEL   3.74",6.9f,2.8f,2.32f,.15f,"2b2b2e");
        Letters(t,"PAY INSIDE",1.4f,1.72f,z+1.79f,.09f,"2b2b2e");
    }

    // 11.4 by 8.6 m inside, with a 2 m front door so two people get a couch through it.
    void Bungalow(Vector3 at){
        float y=Region.Core(at.x,at.z)?.11f:Region.Ground(at.x,at.z);
        var t=Site("Millbrook bungalow",at+Vector3.up*y);
        const string clad="93a08c",inner="c9bfa8",roof="4a4643";
        const float X=5.8f,Z=4.4f,H=2.72f,F=.13f;
        m.Block(0,F*.5f-.2f,0,X*2+.3f,F+.4f,Z*2+.3f,"7d776b",13,true);            // slab, 13 cm high
        m.Block(0,F+.006f,0,X*2-.2f,.012f,Z*2-.2f,"8a6a4c",16);                    // boards
        Wall(X,Z,-X,Z,F,H,clad,inner,16,2.6f,1.7f,.95f,2.15f,6.2f,2f,0,2.3f,9.5f,1.7f,.95f,2.15f);
        Wall(-X,Z,-X,-Z,F,H,clad,inner,16,3f,1.4f,1,2.1f);
        Wall(-X,-Z,X,-Z,F,H,clad,inner,16,4.6f,1.1f,1.5f,2.2f,9.8f,1.2f,1.4f,2.2f);
        Wall(X,-Z,X,Z,F,H,clad,inner,16,6.2f,1.3f,1.1f,2.1f);
        m.Block(0,F+H+.05f,0,X*2+.2f,.1f,Z*2+.2f,"dcd5c4",0,true);
        // Gable roof and its ends
        for(int s=-1;s<=1;s+=2){
            var a=V(-X-.45f,F+H-.05f,s*(Z+.6f));var b=V(X+.45f,F+H-.05f,s*(Z+.6f));var c=V(X+.45f,F+H+1.75f,0);var d=V(-X-.45f,F+H+1.75f,0);
            if(s>0){m.Face(b,c,d,a,roof,0);m.Face(a+Vector3.down*.1f,d+Vector3.down*.1f,c+Vector3.down*.1f,b+Vector3.down*.1f,"6d6252",0);}
            else{m.Face(a,d,c,b,roof,0);m.Face(b+Vector3.down*.1f,c+Vector3.down*.1f,d+Vector3.down*.1f,a+Vector3.down*.1f,"6d6252",0);}
            m.Block(0,F+H-.09f,s*(Z+.6f),X*2+.9f,.15f,.07f,ivory);
            float g=s*(X+.1f);
            if(s>0)m.Face(V(g,F+H,-Z),V(g,F+H+1.62f,0),V(g,F+H,Z),V(g,F+H,Z),clad,16);else m.Face(V(g,F+H,Z),V(g,F+H+1.62f,0),V(g,F+H,-Z),V(g,F+H,-Z),clad,16);
        }
        m.Block(3.9f,F+H+1.4f,-1.6f,.7f,1.9f,.7f,"85503f",1);
        // Porch: one deep step, posts and a roof
        m.Block(-.4f,.03f,Z+.95f,3.4f,.18f,1.7f,"8a7a62",16,true);m.Block(-.4f,F+2.55f,Z+.95f,3.8f,.1f,2f,roof);
        for(int s=-1;s<=1;s+=2)m.Block(-.4f+s*1.6f,F+1.25f,Z+1.7f,.13f,2.5f,.13f,ivory,0,true);
        // The door stands open against the wall
        m.Block(1.05f,F+1.12f,Z+.72f,.06f,2.2f,.98f,"6d4a38",16);m.Block(1.0f,F+1.05f,Z+1.1f,.05f,.06f,.06f,gold);
        // Bed corner behind a half partition
        m.Block(-1.35f,F+1.2f,-3,.12f,2.4f,2.6f,inner,0,true);
        float bx=HouseBed.x-at.x,bz=HouseBed.z-at.z;
        m.Block(bx,F+.2f,bz,1.72f,.28f,2.1f,"6d4a30",16,true);m.Block(bx,F+.42f,bz,1.62f,.22f,2,"d1c8b6");m.Block(bx,F+.55f,bz+.35f,1.66f,.07f,1.34f,"5b6f7d");
        for(int s=-1;s<=1;s+=2)m.Block(bx+s*.4f,F+.6f,bz-.72f,.62f,.14f,.4f,"e2dccd");m.Block(bx,F+.62f,bz-1.08f,1.76f,.9f,.08f,"6d4a30",16);
        m.Block(bx-1.3f,F+.28f,bz-.8f,.46f,.5f,.42f,"8a6a4c",16,true);Can(bx-1.3f,F+.53f,bz-.8f,.06f,.2f,"b58a5c");m.Ring(V(bx-1.3f,F+.72f,bz-.8f),.2f,.15f,.09f,"dcd0b0",8);
        // Kitchen along the east wall
        m.Block(5.25f,F+.45f,2.05f,.72f,.9f,3.6f,"7f8a80",0,true);m.Block(5.23f,F+.93f,2.05f,.78f,.06f,3.66f,"5c5348",16);
        for(int i=0;i<4;i++){m.Block(4.88f,F+.46f,.7f+i*.9f,.02f,.76f,.8f,"93a08f");m.Block(4.86f,F+.72f,1f+i*.9f,.02f,.05f,.16f,galv);}
        m.Block(5.25f,F+.97f,1.5f,.44f,.03f,.62f,"8d9391");m.Rod(V(5.5f,F+.97f,1.5f),V(5.5f,F+1.25f,1.5f),.02f,galv);m.Rod(V(5.5f,F+1.25f,1.5f),V(5.28f,F+1.25f,1.5f),.018f,galv);
        m.Block(5.24f,F+.98f,2.9f,.6f,.04f,.62f,"26282b");for(int i=0;i<4;i++)m.Ring(V(5.1f+i%2*.27f,F+1,2.76f+i/2*.28f),.012f,.1f,.1f,"4b4a48",8);
        m.Block(5.4f,F+1.95f,2.05f,.36f,.7f,3.4f,"93a08f");m.Block(5.2f,F+.95f,-.35f,.78f,1.9f,.74f,"cfcabc",0,true);m.Block(4.8f,F+1.25f,-.1f,.03f,.4f,.04f,galv);
        // Table and two chairs, clear of the door
        m.Block(2.9f,F+.74f,2.7f,1.3f,.05f,.85f,"8a6a4c",16,true);for(int a=-1;a<=1;a+=2)for(int b=-1;b<=1;b+=2)m.Block(2.9f+a*.56f,F+.37f,2.7f+b*.35f,.06f,.74f,.06f,"6d4a30");
        for(int s=-1;s<=1;s+=2){float cz=2.7f+s*.72f;m.Block(2.9f,F+.44f,cz,.42f,.05f,.42f,"7a5a40",16);m.Block(2.9f,F+.76f,cz+s*.2f,.42f,.56f,.04f,"7a5a40",16);for(int a=-1;a<=1;a+=2)for(int b=-1;b<=1;b+=2)m.Block(2.9f+a*.18f,F+.22f,cz+b*.18f,.04f,.44f,.04f,"6d4a30");}
        // Living corner
        m.Place(-4.75f,F,1.9f,-90);SofaAt("7a5548","5f4238");m.Solid(V(0,.42f,.05f),V(1.95f,.82f,.92f));m.Reset();
        m.Block(-3.1f,F+.012f,1.9f,2.2f,.014f,2.5f,"6d5a4c");m.Block(-3.2f,F+.36f,1.9f,.6f,.05f,1.1f,"8a6a4c",16,true);m.Block(-3.2f,F+.18f,1.9f,.44f,.32f,.9f,"6d4a30");
        // Grow corner: shallow trays mark the eight pots, tubes hang above
        for(int i=0;i<8;i++){var p=HousePot(i)-at;m.Ring(V(p.x,F+.01f,p.z),.035f,.34f,.36f,"3a3d3a",10);}
        for(int r=0;r<2;r++){m.Block(2.2f,F+2.35f,-3.45f+r*1.3f,4.6f,.09f,.16f,"3c4044");m.Block(2.2f,F+2.295f,-3.45f+r*1.3f,4.4f,.03f,.09f,"d9c6d8",5);for(int s=-1;s<=1;s+=2)m.Rod(V(2.2f+s*2,F+2.38f,-3.45f+r*1.3f),V(2.2f+s*2,F+H,-3.45f+r*1.3f),.012f,"2b2b2e");}
        m.Block(0,F+H-.03f,1.6f,.4f,.06f,.4f,"f2ead2",5);
        indoorSpots.Add(t.TransformPoint(V(-.6f,2.5f,1.6f)));indoorSpots.Add(t.TransformPoint(V(2.2f,2.35f,-2.8f)));indoorSpots.Add(t.TransformPoint(V(-3.6f,2.4f,-2)));lampSpots.Add(t.TransformPoint(V(-.4f,2.4f,Z+1.6f)));
        // Yard: worn path to the road, letter box, bins at the side
        m.Block(-.4f,.012f,Z+5.6f,1.7f,.03f,7.8f,"9a9184",11);
        m.Block(2.2f,.55f,Z+8.4f,.1f,1.1f,.1f,"6d5a44",16);m.Block(2.2f,1.18f,Z+8.4f,.24f,.24f,.46f,"5b6f7d",0,true);
        m.Place(X+.7f,0,1.2f,-90);WheelieBin("3d5a45");m.Reset();m.Place(X+.75f,0,.3f,-86);WheelieBin("4b4f52");m.Reset();
        m.Finish();
        var shut=gates[0]=Group("Bungalow door",at+Vector3.up*y);m.Begin(shut,townMat);
        m.Block(-.4f,F+1.14f,Z,1.98f,2.28f,.09f,"6d4a38",16,true);m.Block(-.4f,F+1.14f,Z+.05f,.03f,2.2f,.02f,"4a3226");
        for(int s=-1;s<=1;s+=2){m.Block(-.4f+s*.5f,F+1.62f,Z+.055f,.6f,.8f,.02f,"7f5a45",16);m.Block(-.4f+s*.12f,F+1.02f,Z+.08f,.05f,.16f,.06f,gold);}
        // The board stands in the front yard, where a passer-by reads it.
        for(int s=-1;s<=1;s+=2)m.Block(-3.1f+s*.7f,.7f,Z+3.4f,.08f,1.5f,.08f,ivory,0,true);
        ForSale(-3.1f,1.2f,Z+3.42f);
        m.Finish();SaleWords(shut,-3.1f,1.2f,Z+3.47f,0);
        for(int i=0;i<7;i++){float x=at.x-5+i*1.7f;if(Abs(x-at.x+.4f)<1.8f)continue;Bush(x,at.z+Z+.75f,.5f+.2f*Rnd(x,i),at.y+y-.05f);}
        Letters(t,"12",1.35f,F+1.75f,Z+.14f,.2f,"2b2b2e");
    }

    // What stands in the way of a building nobody bought yet. Index as in TownState.Deeds.
    public readonly Transform[] gates=new Transform[2];
    void ForSale(float x,float y,float z){m.Block(x,y,z,1.62f,.98f,.05f,"b23a2e",0,true);m.Block(x,y,z+.026f,1.5f,.86f,.01f,ivory);m.Block(x,y+.27f,z+.032f,1.5f,.32f,.01f,"b23a2e");}
    void SaleWords(Transform t,float x,float y,float z,int deed){
        Letters(t,"FOR SALE",x,y+.27f,z,.24f,ivory);
        Letters(t,Goods.Cash(Deeds[deed].price),x,y-.05f,z,.26f,"2b2b2e");Letters(t,"KEYS HAND OVER AT THE DOOR",x,y-.31f,z,.075f,"5a554c");
    }

    // 15 by 11 m inside, 4.4 m clear height, roller door wide enough for the pickup.
    void StorageWarehouse(Vector3 at){
        var t=Site("Dock Road warehouse",at+Vector3.up*.11f);
        const string steelwork="7d8580",inner="8f918b";
        const float X=7.6f,Z=5.5f,H=4.5f;
        m.Block(0,.012f,0,X*2,.03f,Z*2,"8a8780",13);
        Wall(X,Z,-X,Z,0,H,steelwork,inner,15,2.2f,1.3f,0,2.2f,8.4f,4.6f,0,3.5f);
        Wall(-X,Z,-X,-Z,0,H,steelwork,inner,15);
        Wall(-X,-Z,X,-Z,0,H,steelwork,inner,15,3.2f,2f,3.1f,3.9f,12f,2f,3.1f,3.9f);
        Wall(X,-Z,X,Z,0,H,steelwork,inner,15);
        // Shallow pitched roof on trusses
        for(int s=-1;s<=1;s+=2){
            var a=V(-X-.3f,H,s*(Z+.35f));var b=V(X+.3f,H,s*(Z+.35f));var c=V(X+.3f,H+.95f,0);var d=V(-X-.3f,H+.95f,0);
            if(s>0){m.Face(b,c,d,a,"5d6663",15);m.Face(a+Vector3.down*.08f,d+Vector3.down*.08f,c+Vector3.down*.08f,b+Vector3.down*.08f,"6d726e",0);}
            else{m.Face(a,d,c,b,"5d6663",15);m.Face(b+Vector3.down*.08f,c+Vector3.down*.08f,d+Vector3.down*.08f,a+Vector3.down*.08f,"6d726e",0);}
            float g=s*(X+.05f);
            for(int k=-1;k<=1;k+=2){float q=g+.02f*k;string col=k*s>0?steelwork:inner;m.Face(V(q,H-.05f,-Z*k),V(q,H+.95f,0),V(q,H-.05f,Z*k),V(q,H-.05f,Z*k),col,k*s>0?15:0);}
        }
        m.Solid(V(0,H+.5f,0),V(X*2+.6f,.9f,Z*2+.7f));
        for(int i=-1;i<=1;i++){m.Block(i*4.6f,H-.12f,0,.14f,.2f,Z*2,"4d5552");m.Rod(V(i*4.6f,H-.1f,-Z),V(i*4.6f,H+.8f,0),.05f,"4d5552");m.Rod(V(i*4.6f,H-.1f,Z),V(i*4.6f,H+.8f,0),.05f,"4d5552");}
        // Rolled-up loading door with its guide rails and a yellow bump line
        m.Ring(V(0,0,0),.001f,.001f,.001f,steelwork,3);
        float dx=X-8.4f;
        for(int i=0;i<5;i++)m.Block(dx,3.62f+i*.06f,Z-.2f-.03f*(i%2),4.7f,.05f,.34f-.03f*i,"6a736f",15);
        for(int s=-1;s<=1;s+=2){m.Block(dx+s*2.38f,1.75f,Z-.16f,.1f,3.5f,.12f,"4d5552");for(int k=0;k<4;k++)m.Block(dx+s*2.38f,.2f+k*.4f,Z+.14f,.18f,.2f,.03f,k%2==0?"c79a35":"2b2b2e");m.Ring(V(dx+s*2.75f,0,Z+.6f),.95f,.11f,.11f,"c79a35",8);m.Solid(V(dx+s*2.75f,.45f,Z+.6f),V(.24f,.9f,.24f));}
        m.Block(X-2.2f+.62f,1.1f,Z+.55f,.05f,2.1f,1.1f,"5b6f7d");
        // Racks on the back wall around WarehouseShelf, eight bays
        float rz=WarehouseShelf.z-at.z-1.35f;
        for(int i=0;i<=4;i++){float x=-6.4f+i*3.2f;for(int k=-1;k<=1;k+=2)m.Block(x,1.75f,rz+k*.42f,.09f,3.5f,.09f,"3f6a8a");m.Rod(V(x,.3f,rz-.42f),V(x,1.4f,rz+.42f),.025f,"3f6a8a");m.Rod(V(x,1.4f,rz+.42f),V(x,2.6f,rz-.42f),.025f,"3f6a8a");}
        for(int k=0;k<4;k++){float y=.32f+k*.96f;m.Block(0,y,rz,12.8f,.04f,.88f,"a08a66",16);for(int s=-1;s<=1;s+=2)m.Block(0,y-.05f,rz+s*.43f,12.8f,.11f,.05f,"b5662f");}
        m.Solid(V(0,1.75f,rz),V(12.9f,3.5f,.95f));
        for(int i=0;i<17;i++){
            float a=Rnd(i,3),b=Rnd(i,7),x=-5.9f+i%8*1.62f+a*.3f,y=.34f+(i/8+(i>=8?1:0))*.96f;if(a<.22f)continue;
            m.Place(x,y,rz,b*24-12);
            if(b<.35f)SlatCrate(0,0,0,.8f,.5f,.6f,timber,false);else if(b<.6f){m.Block(0,.22f,0,.7f,.44f,.55f,"4a5a6e");m.Block(0,.46f,0,.74f,.05f,.59f,"3a4857");}else if(b<.8f)Can(0,0,0,.24f,.5f,"8d9391","5d5f60");else m.Block(0,.2f,0,.75f,.4f,.5f,kraft);
            m.Reset();
        }
        // Pallets, a hand truck and strip lights
        PalletAt(-6.2f,.03f,2.6f,4);PalletAt(-6.15f,.18f,2.62f,-3);PalletAt(-6.2f,.33f,2.58f,7);m.Solid(V(-6.2f,.27f,2.6f),V(1.25f,.52f,1.25f));
        m.Rod(V(6.6f,.12f,3.2f),V(6.9f,1.35f,3.2f),.025f,"a8392f");m.Rod(V(6.6f,.12f,3.62f),V(6.9f,1.35f,3.62f),.025f,"a8392f");m.Rod(V(6.9f,1.35f,3.2f),V(6.9f,1.35f,3.62f),.03f,"26282b");m.Block(6.45f,.04f,3.41f,.34f,.03f,.5f,galv);
        for(int s=-1;s<=1;s+=2){m.Block(s*3.4f,H-.32f,-.6f,.18f,.06f,3.4f,"f2ead2",5);indoorSpots.Add(t.TransformPoint(V(s*3.6f,H-.6f,-1.6f)));indoorSpots.Add(t.TransformPoint(V(s*3.6f,H-.6f,2.4f)));}
        lampSpots.Add(t.TransformPoint(V(dx,4,Z+1.6f)));m.Block(dx,4.02f,Z+.26f,.5f,.16f,.3f,"4b5157");
        m.Finish();
        Letters(t,"DOCK ROAD STORAGE",dx,4.22f,Z+.17f,.36f,"dcd6c6");
        // Shut tight until somebody pays for it.
        var shut=gates[1]=Group("Warehouse doors",at+Vector3.up*.11f);m.Begin(shut,townMat);
        m.Block(dx,1.76f,Z-.05f,4.64f,3.52f,.1f,"6a736f",15,true);
        for(int i=0;i<11;i++)m.Block(dx,.18f+i*.32f,Z+.02f,4.62f,.045f,.06f,"535c58");
        m.Block(dx,.09f,Z+.04f,4.64f,.16f,.1f,"3f4643");m.Block(dx,.36f,Z+.09f,.34f,.1f,.07f,"26282b");
        m.Block(X-2.2f,1.1f,Z-.02f,1.32f,2.2f,.09f,"5b6f7d",0,true);m.Block(X-2.64f,1.06f,Z+.06f,.06f,.2f,.09f,galv);
        ForSale(dx,1.86f,Z+.08f);
        m.Finish();SaleWords(shut,dx,1.86f,Z+.13f,1);
    }

    // One unit of the brick warehouse, let to whoever fills the vending machines.
    void RouteDepot(Vector3 at){
        float back=15-at.z;
        var t=Site("Vending route depot",at);
        m.Block(-1.4f,1.6f,back-.08f,3.6f,3.1f,.16f,"55605c",15);for(int i=0;i<9;i++)m.Block(-1.4f,.25f+i*.33f,back-.17f,3.5f,.03f,.03f,"3f4845");
        m.Block(1.7f,1.15f,back-.08f,1.1f,2.24f,.14f,ivory);m.Block(1.7f,1.13f,back-.16f,.92f,2.1f,.04f,"4a5a48");m.Block(1.7f,1.55f,back-.185f,.5f,.6f,.02f,"4d6470",2);
        m.Block(0,3.55f,back-.14f,6.6f,.62f,.12f,"3d4a52");m.Block(0,3.92f,back-.5f,6.8f,.07f,1f,"4b5157",15);
        // Two retired machines, crates of cans and a hand cart
        m.Block(3.35f,.96f,back-.5f,.96f,1.86f,.76f,"6b4a3e",0,true);m.Block(3.25f,1.2f,back-.89f,.6f,1,.02f,"26302f",12);
        m.Place(4.5f,.09f,back-.62f,12,0,0);m.Block(0,.95f,0,.96f,1.86f,.76f,"41586b");m.Block(-.1f,1.2f,-.39f,.6f,1,.02f,"1c2224",0);m.Solid(V(0,.95f,0),V(.96f,1.9f,.76f));m.Reset();
        for(int i=0;i<4;i++)m.Block(-3.9f,.16f+i*.3f,back-.55f,.62f,.28f,.44f,i%2==0?"8e3a30":"3f6a8a");m.Solid(V(-3.9f,.6f,back-.55f),V(.64f,1.2f,.46f));
        lampSpots.Add(at+V(0,3.2f,back-1.4f));
        m.Finish();Sign(t,"PINEBAY VENDING",0,3.55f,back-.22f,.42f,ivory);Sign(t,"DELIVERIES  7 TO 4",1.7f,2.4f,back-.17f,.1f,"d9d2c2");
    }

    // Shopfront on the ground floor of the terrace, wide windows and a row of machines behind them.
    void CoinLaundry(Vector3 at){
        float face=12.15f-at.z;
        var t=Site("Coin laundry",at);
        const string tile="7f9a98";
        float z=face-.75f;
        m.Block(0,.2f,z,7.8f,.4f,1.5f,"5e6d6c",13,true);m.Block(0,3.1f,z,8,.5f,1.6f,"35575a",0,true);m.Block(0,3.38f,z-.1f,8.2f,.09f,1.9f,"2b3b3d");
        for(int s=-1;s<=1;s+=2)m.Block(s*3.8f,1.6f,z,.22f,2.6f,1.5f,tile,0,true);
        m.Block(0,1.6f,face-.12f,7.6f,2.6f,.1f,"b5b9ae");
        for(int i=0;i<4;i++){
            float x=-3.05f+i*1.02f;m.Block(x,.9f,face-.52f,.86f,1,.7f,"cfcabc");m.Block(x,1.46f,face-.52f,.86f,.12f,.7f,"8d9391");
            m.Place(x,.9f,face-.88f,0,-90);m.Ring(Vector3.zero,.03f,.27f,.25f,"6a7378",12);m.Ring(V(0,.03f,0),.005f,.21f,.001f,"26343a",12);m.Reset();
        }
        m.Quad(V(-1.5f,1.72f,z-.74f),V(2.05f,0,0),V(0,1.02f,0),"5b7078",12);m.Block(-1.5f,.62f,z-.74f,4.2f,.12f,.1f,ivory);m.Block(.6f,1.6f,z-.74f,.1f,2.5f,.1f,ivory);m.Block(-1.5f,1.72f,z-.75f,.07f,2.1f,.08f,ivory);
        m.Solid(V(-1.5f,1.6f,z-.72f),V(4.2f,2.6f,.1f));
        m.Block(1.45f,1.4f,z-.6f,1.4f,2.2f,.08f,"35575a",0,true);m.Block(1.45f,1.55f,z-.66f,1.1f,1.5f,.03f,"4d6470",2);m.Block(1.95f,1.3f,z-.7f,.05f,.4f,.05f,galv);
        m.Block(2.95f,1.6f,z-.6f,1.45f,2.6f,.1f,tile,0,true);m.Block(2.95f,1.55f,z-.68f,.7f,.9f,.06f,"cfcabc");m.Block(2.95f,1.7f,z-.715f,.4f,.18f,.02f,"b7c7a0",5);
        // A basket and a folding chair outside
        m.Block(-3.3f,.3f,z-1.25f,.6f,.36f,.42f,"c4b89a",0,true);m.Block(-3.3f,.49f,z-1.25f,.5f,.08f,.32f,"6d7f8c");
        lampSpots.Add(at+V(-1.5f,2.6f,z-1.4f));
        m.Finish();Sign(t,"HARLOW COIN LAUNDRY",0,3.1f,z-.83f,.44f,"e8e0cc");Sign(t,"CHANGE",2.95f,2.12f,z-.72f,.1f,"2b2b2e");
    }

    // Drive-through tunnel along the kerb: in from the west, out to the east.
    void CarWash(Vector3 at){
        var t=Site("Car wash",at);
        const string wall="6f8a92",band="b58a35";
        float z=-4.9f;
        m.Block(0,.012f,z,17,.03f,6.4f,"77756f",13);
        for(int s=-1;s<=1;s+=2){
            m.Block(0,.65f,z+s*2.75f,11,1.3f,.3f,wall,13,true);m.Block(0,3.35f,z+s*2.75f,11,.9f,.3f,wall,13,true);
            for(int i=-2;i<=2;i++)m.Block(i*2.7f,2.1f,z+s*2.75f,.28f,1.7f,.34f,"5b7078",0,true);
            m.Block(0,3.35f,z+s*2.92f,11.04f,.2f,.03f,band);
            // Guide kerbs and brushes standing against the wall
            m.Block(0,.1f,z+s*1.95f,10.6f,.16f,.14f,"c79a35");
            for(int i=-1;i<=1;i++){float x=i*3.1f;m.Ring(V(x,.25f,z+s*2.3f),2.2f,.3f,.3f,i==0?"a8392f":"3f6a8a",9);m.Ring(V(x,.1f,z+s*2.3f),2.8f,.05f,.05f,galv,6);}
        }
        m.Block(0,3.95f,z,11.4f,.24f,6.2f,"55605c",15,true);
        for(int i=-1;i<=1;i++){m.Rod(V(i*3.4f,3.3f,z-2.6f),V(i*3.4f,3.3f,z+2.6f),.05f,galv);for(int k=-3;k<=3;k++)m.Rod(V(i*3.4f,3.3f,z+k*.6f),V(i*3.4f,3.12f,z+k*.6f),.025f,"26282b");}
        // Hanging strips over the entrance, tied back so the pickup clears them
        for(int k=0;k<11;k++)m.Block(-5.45f,3.62f-.25f*(k%2),z-2.4f+k*.48f,.03f,.7f+.2f*(k%3),.3f,k%2==0?"4a6270":"5b7078");
        // Pay post and sign by the pavement
        m.Block(-1.7f,.6f,-1.3f,.44f,1.2f,.34f,"4d5552",0,true);m.Block(-1.7f,1.06f,-1.12f,.32f,.2f,.02f,"b7c7a0",5);m.Block(-1.7f,1.24f,-1.3f,.52f,.07f,.42f,band);
        m.Block(6.6f,1.6f,-1.4f,.14f,3.2f,.14f,"5d5f60",0,true);m.Block(6.6f,3,-1.4f,2.5f,1,.12f,"35575a");
        // Bucket, hose reel, wet drain
        Can(3.4f,0,-1.5f,.17f,.32f,"a8392f","5b7078");for(int i=0;i<4;i++)m.Ring(V(4.2f,.02f+i*.06f,-1.45f),.06f,.3f,.3f,"3d5a45",10);
        m.Block(0,.035f,z,10.5f,.006f,.3f,"26282b");
        lampSpots.Add(at+V(-2,3.4f,z));lampSpots.Add(at+V(3,3.4f,-.8f));
        m.Finish();
        Letters(t,"CAR WASH",6.6f,3.1f,-1.32f,.42f,ivory);Letters(t,"DRIVE IN  $6",6.6f,2.7f,-1.32f,.17f,"d9d2c2");Letters(t,"FREIGHT STREET CAR WASH",0,3.36f,z+2.95f,.42f,ivory);
    }

    void FoodCart(Vector3 at){
        // The serving side looks east, towards the promenade and the road.
        var t=Site("Pier food cart",at+V(-1.9f,0,0),90);
        m.Block(0,.78f,0,2.5f,.86f,1.2f,"a8453a",0,true);m.Block(0,1.23f,.04f,2.7f,.06f,1.4f,"b9b6ad");m.Block(0,.78f,.61f,2.3f,.5f,.02f,"d9cfb8");
        for(int s=-1;s<=1;s+=2){m.Place(s*.85f,.32f,.66f,0,90);m.Ring(Vector3.zero,.09f,.32f,.32f,rubber,12);m.Ring(V(0,.09f,0),.01f,.2f,.02f,galv,10);m.Reset();for(int k=-1;k<=1;k+=2)m.Rod(V(s*1.2f,1.25f,k*.5f),V(s*1.2f,2.35f,k*.5f),.025f,galv);}
        for(int i=0;i<6;i++)m.Block(-1.25f+i*.5f,2.4f,0,.5f,.05f,1.9f,i%2==0?"d9cfb8":"a8453a");for(int i=0;i<6;i++)m.Block(-1.25f+i*.5f,2.28f,.95f,.5f,.2f,.03f,i%2==0?"d9cfb8":"a8453a");
        m.Block(-.6f,1.31f,-.1f,.9f,.1f,.7f,"4b4a48");for(int i=0;i<5;i++)m.Rod(V(-.9f+i*.15f,1.4f,-.32f),V(-.9f+i*.15f,1.4f,.1f),.035f,"9a5536");
        m.Block(.55f,1.28f,-.15f,.74f,.05f,.54f,"6b5a45");for(int i=0;i<12;i++)m.Block(.3f+i%4*.17f,1.35f+(i%3==0?.012f:0),-.32f+i/4*.17f,.14f,.1f,.145f,i%5==0?"b98447":"d3a25e");Can(1,1.26f,.35f,.045f,.2f,"a8392f");Can(1.12f,1.26f,.33f,.045f,.2f,"c79a35");
        Can(1.75f,0,-.1f,.24f,.72f,"5d6b4a","3f4a34");m.Solid(V(1.75f,.36f,-.1f),V(.48f,.72f,.48f));
        m.Block(-1.9f,.45f,.5f,.5f,.86f,.05f,"26282b");lampSpots.Add(t.TransformPoint(V(0,2.2f,.9f)));
        m.Finish();Letters(t,"PIER FOOD CART",0,.8f,.63f,.2f,"5a2a22");Letters(t,"SAUSAGES  $4",-1.9f,.6f,.535f,.07f,ivory);
    }

    // Number plate, lamp, mat and letter box at a door that already exists. The wall is found by looking for it.
    void Doorstep(string name,Vector3 at){
        Physics.SyncTransforms();
        Vector3 toWall=Vector3.zero;float near=9;
        foreach(var d in new[]{Vector3.forward,Vector3.back}){
            if(Physics.Raycast(at+Vector3.up*1.2f,d,out var hit,8,Solid)&&hit.distance<near&&!hit.collider.name.Contains("Tree")){near=hit.distance;toWall=d;}
        }
        bool home=!Region.Core(at.x,at.z);
        string number=name.Substring(0,name.IndexOf(' '));
        if(toWall==Vector3.zero){toWall=at.z>0?Vector3.back:Vector3.back;near=4.5f;}
        var t=Site("Address "+name,at,Quaternion.LookRotation(-toWall).eulerAngles.y);
        if(home){
            // A house stands well back, so the number goes on a post at the end of its walk
            m.Block(1.7f,.6f,-.6f,.12f,1.2f,.12f,"6d5a44",16,true);m.Block(1.7f,1.26f,-.6f,.62f,.42f,.06f,"3d4a42");
            m.Finish();Letters(t,number,1.7f,1.26f,-.56f,.24f,ivory);return;
        }
        float w=-near;
        m.Block(0,.012f,w+.95f,1.3f,.02f,.7f,"5b4a3c");                                    // door mat
        m.Block(1.32f,1.75f,w+.03f,.56f,.36f,.05f,"26343a");                              // number plate
        m.Block(1.32f,2.25f,w+.12f,.16f,.24f,.2f,"2b2b2e");m.Block(1.32f,2.2f,w+.13f,.1f,.16f,.23f,"f2d9a8",5);
        m.Block(1.32f,1.2f,w+.09f,.36f,.3f,.14f,"4a4f52");m.Block(1.32f,1.28f,w+.165f,.24f,.03f,.01f,"17191b");
        m.Ring(V(-1.45f,0,w+.4f),.34f,.17f,.22f,"9a5a3c",8);for(int i=0;i<5;i++)m.Rod(V(-1.45f,.3f,w+.4f),V(-1.45f+.2f*Cos(i*1.26f),.62f+.05f*(i%2),w+.4f+.2f*Sin(i*1.26f)),.02f,"56683f");
        lampSpots.Add(t.TransformPoint(V(1.32f,2.2f,w+.8f)));
        m.Finish();Letters(t,number,1.32f,1.75f,w+.065f,.26f,"e2dccd");
    }

    // Trapper's shack: cabin behind, work yard in front, smoke fire to one side.
    void PoacherCamp(Vector3 at){
        float g=Region.Ground(at.x,at.z);
        var t=Site("Trapper's cabin",at);
        float H(float x,float z)=>Region.Ground(at.x+x,at.z+z);
        float cz=5.4f,b=Max(Max(H(-2.6f,cz-2),H(2.6f,cz-2)),Max(H(-2.6f,cz+2),H(2.6f,cz+2)))+.08f;
        const string log="6b5138",dark="4a3828";
        m.Block(0,b-.35f,cz,5.4f,.8f,4.4f,"6d675c",13,true);
        // Log walls, courses overlap at the corners
        for(int i=0;i<8;i++){
            float y=b+.18f+i*.28f;
            for(int s=-1;s<=1;s+=2){
                m.Block(s*2.5f,y,cz,.24f,.26f,4.5f,i%2==0?log:"5f4832",16);
                if(s>0||y>b+2.05f)m.Block(0,y,cz+s*2,5.5f,.26f,.24f,i%2==0?log:"5f4832",16);
                else{m.Block(-1.85f,y,cz-2,1.8f,.26f,.24f,i%2==0?log:"5f4832",16);m.Block(1.75f,y,cz-2,2f,.26f,.24f,i%2==0?log:"5f4832",16);}
            }
        }
        m.Solid(V(0,b+1.1f,cz),V(5.3f,2.3f,4.3f));
        m.Block(-.12f,b+1f,cz-1.95f,1.55f,2f,.1f,dark,16);for(int i=-1;i<=1;i++)m.Block(-.12f+i*.48f,b+1,cz-2.01f,.03f,1.96f,.02f,"2f241b");m.Block(.42f,b+1,cz-2.05f,.05f,.16f,.06f,galv);
        m.Block(1.7f,b+1.35f,cz-2.13f,.8f,.6f,.05f,dark,16);m.Block(1.7f,b+1.35f,cz-2.16f,.64f,.46f,.02f,"3a4a48",2);
        for(int s=-1;s<=1;s+=2){
            var a=V(-3.1f,b+2.2f,cz+s*2.7f);var c=V(3.1f,b+2.2f,cz+s*2.7f);var d=V(3.1f,b+3.5f,cz);var e=V(-3.1f,b+3.5f,cz);
            if(s>0){m.Face(c,d,e,a,"5d5a4a",15);m.Face(a+Vector3.down*.07f,e+Vector3.down*.07f,d+Vector3.down*.07f,c+Vector3.down*.07f,dark,16);}
            else{m.Face(a,e,d,c,"5d5a4a",15);m.Face(c+Vector3.down*.07f,d+Vector3.down*.07f,e+Vector3.down*.07f,a+Vector3.down*.07f,dark,16);}
            float q=s*2.45f;
            if(s>0)m.Face(V(q,b+2.3f,cz-2),V(q,b+3.35f,cz),V(q,b+2.3f,cz+2),V(q,b+2.3f,cz+2),log,16);else m.Face(V(q,b+2.3f,cz+2),V(q,b+3.35f,cz),V(q,b+2.3f,cz-2),V(q,b+2.3f,cz-2),log,16);
        }
        m.Rod(V(1.7f,b+2.7f,cz+.9f),V(1.7f,b+4.3f,cz+.9f),.11f,"3f4345");m.Ring(V(1.7f,b+4.3f,cz+.9f),.2f,.2f,.03f,"3f4345",8);
        // Hanging frame with empty hooks and a stretched hide
        float fx=-3.6f,fz=1.2f,fy=H(fx,fz);
        for(int s=-1;s<=1;s+=2){float zz=fz+s*1.5f,yy=H(fx,zz);m.Rod(V(fx-.5f,yy-.1f,zz),V(fx+.05f,yy+2.5f,zz),.06f,log);m.Rod(V(fx+.5f,yy-.1f,zz),V(fx-.05f,yy+2.5f,zz),.06f,log);}
        m.Rod(V(fx,fy+2.36f,fz-1.9f),V(fx,fy+2.36f,fz+1.9f),.06f,"7a6146");m.Solid(V(fx,fy+1.2f,fz-1.5f),V(.7f,2.4f,.2f));m.Solid(V(fx,fy+1.2f,fz+1.5f),V(.7f,2.4f,.2f));
        for(int i=-1;i<=1;i++){m.Rod(V(fx,fy+2.3f,fz+i*.8f),V(fx,fy+1.85f,fz+i*.8f),.012f,"a8946a");m.Rod(V(fx,fy+1.85f,fz+i*.8f),V(fx+.08f,fy+1.75f,fz+i*.8f),.014f,galv);}
        float hx=3.7f,hy=H(hx,.9f);
        for(int s=-1;s<=1;s+=2)m.Rod(V(hx,hy-.1f,.9f+s*.75f),V(hx+.35f,hy+1.75f,.9f+s*.75f),.045f,log);m.Rod(V(hx+.35f,hy+1.7f,0),V(hx+.35f,hy+1.7f,1.8f),.04f,log);m.Rod(V(hx+.06f,hy+.3f,0),V(hx+.06f,hy+.3f,1.8f),.04f,log);
        m.Quad(V(hx+.16f,hy+1f,.9f),V(0,0,-.55f),V(.13f,.56f,0),"a5835c");m.Quad(V(hx+.18f,hy+1f,.9f),V(0,0,.55f),V(.13f,.56f,0),"8a6b49");
        // Smoke fire under a tripod
        float rx=1.7f,rz=-1.6f,ry=H(rx,rz);
        for(int i=0;i<8;i++){float a=i*.785f;m.Place(rx+.5f*Cos(a),H(rx+.5f*Cos(a),rz+.5f*Sin(a))-.03f,rz+.5f*Sin(a),i*50);m.Ring(Vector3.zero,.17f,.14f,.09f,i%2==0?"76726a":"5f5c56",6);m.Reset();}
        m.Ring(V(rx,ry,rz),.05f,.36f,.3f,"2b2724",8);for(int i=0;i<3;i++){float a=i*2.09f;m.Rod(V(rx+.32f*Cos(a),ry+.05f,rz+.32f*Sin(a)),V(rx-.1f*Cos(a),ry+.18f,rz-.1f*Sin(a)),.05f,"3a2c22");m.Rod(V(rx+.62f*Cos(a+1),H(rx,rz)-.05f,rz+.62f*Sin(a+1)),V(rx,ry+1.5f,rz),.028f,log);}
        m.Ring(V(rx,ry+.05f,rz),.1f,.13f,.02f,"d9702e",5);m.Ring(V(rx,ry+.62f,rz),.24f,.17f,.19f,"3a3d3f",9);m.Rod(V(rx,ry+.86f,rz),V(rx,ry+1.46f,rz),.01f,galv);m.Solid(V(rx,ry+.4f,rz),V(1.1f,.8f,1.1f));
        smokeSpots.Add(at+V(rx,ry+.9f,rz));smokeSpots.Add(at+V(1.7f,b+4.6f,cz+.9f));lampSpots.Add(at+V(rx,ry+1.1f,rz));lampSpots.Add(at+V(-.1f,b+2.1f,cz-2.6f));
        // Wood pile, chopping block, bench
        for(int r=0;r<3;r++)for(int i=0;i<6-r;i++){float y=H(-1.8f,cz-2.7f)+.12f+r*.21f;m.Place(-2.9f+i*.24f+r*.12f,y,cz-2.62f,0,90);m.Ring(V(0,-.02f,0),.62f,.11f,.11f,i%2==0?"7a5f43":log,7);m.Ring(V(0,-.02f,0),-.004f,.11f,.001f,"b5966a",7);m.Reset();}
        m.Ring(V(-.9f,H(-.9f,-2)-.05f,-2),.5f,.28f,.26f,"7a5f43",9);m.Ring(V(-.9f,H(-.9f,-2)+.45f,-2),.005f,.26f,.001f,"b5966a",9);m.Solid(V(-.9f,H(-.9f,-2)+.2f,-2),V(.5f,.5f,.5f));
        m.Finish();
        for(int i=0;i<10;i++){float a=i*.63f,x=at.x+6*Cos(a),z=at.z+3+5.5f*Sin(a);if(z>at.z-2)Undergrowth(x,z,1.1f+.5f*Rnd(x,z));}
    }
    public readonly System.Collections.Generic.List<Vector3> smokeSpots=new System.Collections.Generic.List<Vector3>();

    // Somewhere an animal would sleep: a rock shelf over a dark hollow, or a thicket around a flattened bed.
    void Den(Vector3 at,int index){
        float g=Region.Ground(at.x,at.z);
        var t=Site("Den "+(index+1),at);
        float H(float x,float z)=>Region.Ground(at.x+x,at.z+z);
        m.Ring(V(0,g+.02f,0),.02f,1.5f,.2f,"4a3b2c",9);
        if(index%2==0){
            var rock=new[]{"6a665e","5f5b54","75706a","66625a"};
            void Boulder(float x,float z,float w,float h,float d,float yaw,int c,float lift=0,float tilt=0){
                float y=H(x,z)+lift;m.Place(x,y-.25f,z,yaw,tilt);
                Vector3[] p=new Vector3[8];for(int i=0;i<8;i++){float sx=(i&1)==0?-1:1,sy=(i&2)==0?0:1,sz=(i&4)==0?-1:1,k=1-.24f*Rnd(i+x,z+w)-(sy>0?.18f:0);p[i]=V(sx*w*.5f*k,sy*h*(.82f+.3f*Rnd(z,i+h)),sz*d*.5f*k);}
                m.Face(p[0],p[2],p[3],p[1],rock[c],13);m.Face(p[5],p[7],p[6],p[4],rock[(c+1)%4],13);m.Face(p[4],p[6],p[2],p[0],rock[(c+2)%4],13);m.Face(p[1],p[3],p[7],p[5],rock[c],13);m.Face(p[2],p[6],p[7],p[3],"66683f",10);m.Face(p[0],p[1],p[5],p[4],"3a352e",0);
                m.Solid(V(0,h*.48f,0),V(w*.8f,h*.92f,d*.8f));m.Reset();
            }
            Boulder(-1.9f,-.9f,1.7f,1.9f,2.6f,14,0);Boulder(1.9f,-1f,1.6f,1.7f,2.4f,-18,1);Boulder(0,-2.2f,3.4f,2.1f,1.5f,3,2);
            Boulder(.1f,-1f,4.6f,.75f,3.1f,-5,3,1.75f,-6);Boulder(3.2f,.5f,1,.8f,1.1f,40,2);Boulder(-3.1f,.7f,.8f,.6f,.9f,70,1);
        }
        m.Finish();
        int n=index%2==0?5:9;
        for(int i=0;i<n;i++){
            float a=(index%2==0?200:35)+i*(index%2==0?35:32),r=index%2==0?3.3f:2.3f+.5f*Rnd(i,index),x=at.x+r*Sin(a*Deg2Rad),z=at.z+r*Cos(a*Deg2Rad);
            Bush(x,z,1+.55f*Rnd(x,z));if(i%2==0)Undergrowth(x+.8f,z+.6f,1.3f,1);
        }
        if(index%2==1){float x=at.x-1.2f,z=at.z-2.6f;Grow(flora.logs[index%2],V(x,Region.Ground(x,z)-.05f,z),50,Vector3.one*1.25f);}
    }
}
