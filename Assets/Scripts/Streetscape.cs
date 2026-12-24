using System.Collections.Generic;
using UnityEngine;
using static Scenery;
using static UnityEngine.Mathf;

// What makes a street a street: cars at the kerb, shopfronts, rubbish, meters, works, cables overhead and yards
// behind the houses. Runs once over the finished town and only fills ground that is free. It never draws from the
// shared random sequence, so host and guest and every older save see the same street.
public partial class Scenery{
    struct Front{public float x,f,w;public int s,bays,door,floors;public bool cafe;}
    readonly List<Front> fronts=new();
    readonly List<(Vector3 at,float r)> spare=new();        // people need to get at this, or it is taken already
    readonly List<(Vector3 at,float yaw,Motion job)> loiter=new();
    public int parkedCars,storefronts,streetThings;
    static readonly string[] shopNames={"CORNER DELI","PINE ST. BARBERS","BAYVIEW PHARMACY","CEDAR BAKERY","NAILS & SPA","PHONE REPAIR","SECOND HAND BOOKS","TONY'S PIZZA","DRY CLEANERS","KEYS & LOCKS",
        "FLOWERS","THRIFT STORE","NOODLE HOUSE","SHOE REPAIR","TAX & INSURANCE","LIQUOR","TAILOR","BAGELS","PET SUPPLY","PRINT & COPY","TATTOO","OPTICIAN","DONUTS","LAMPS & LIGHTING","TRAVEL AGENCY","BIKE SHOP",
        "FISH & CHIPS","DENTIST","VACUUM REPAIR","CARPETS","TOYS & MODELS","COFFEE"};
    static readonly string[] awnings={"a8433a","2f6a58","2d4f74","b98a35","6b4a63","51683c","8f5233","3d5560"};
    bool Clear(float x,float z,float r){foreach(var (at,d) in spare){float dx=at.x-x,dz=at.z-z;if(dx*dx+dz*dz<(d+r)*(d+r))return false;}return true;}
    public static bool Empty(Vector3 at,Vector3 half,float yaw=0)=>!Physics.CheckBox(at+Vector3.up*(half.y+.22f),half,Quaternion.Euler(0,yaw,0),Solid,QueryTriggerInteraction.Ignore);
    void Reserve(Vector3 p,float r)=>spare.Add((p,r));
    void Streetscape(){
        Physics.SyncTransforms();
        foreach(var d in TownState.Desks){Reserve(V(d.x,0,d.z-10.1f),4.6f);Reserve(V(d.x,0,d.z-5),5.4f);}
        foreach(var v in TownState.Vendors)Reserve(v.at,1.9f);
        foreach(var p in TownState.Pumps)Reserve(p,15);
        foreach(var v in TownState.Ventures)Reserve(v.at,8.5f);
        foreach(var a in TownState.Addresses){Reserve(a.at,3.4f);Reserve(V(a.at.x,0,Round(a.at.z/64)*64+Mathf.Sign(a.at.z-Round(a.at.z/64)*64)*4.84f),3.2f);}
        foreach(var b in TownState.Bins)Reserve(b,5);
        foreach(var n in TownState.NeighborSites)Reserve(n,3);
        foreach(var y in TownState.YardSites)Reserve(y,9);
        foreach(var f in Flyers)Reserve(f,2.4f);
        foreach(var p in TownState.Payphones)Reserve(p+V(0,0,1.3f),1.2f);          // room for whoever is on the phone
        foreach(var c in TownState.CanHomes)Reserve(c,1);
        Reserve(TownState.House,17);Reserve(TownState.Warehouse,17);Reserve(TownState.FishStall,7);Reserve(TownState.Yard,17);
        Reserve(V(24,0,-9),7.5f);Reserve(V(24,0,-4.8f),6.5f);Reserve(V(31,0,-4.8f),7.5f);Reserve(V(36,0,5),6);Reserve(V(44,0,5),6);Reserve(V(40,0,10.6f),4);Reserve(V(13,0,-7.3f),2.6f);Reserve(V(120,0,137),13);
        for(int x=-360;x<=200;x+=80)for(int z=-160;z<=288;z+=64){
            m.Begin(Group("Street life "+x+" / "+z,Vector3.zero),townMat);
            Kerbs(x,z);
            if(x>=-240)for(int s=-1;s<=1;s+=2)SideYard(x,z,s);
            m.Finish();
        }
        m.Begin(Group("Shopfronts",Vector3.zero),townMat);
        foreach(var f in fronts)Frontage(f);
        m.Finish();
        m.Begin(Group("Overhead cables",Vector3.zero),townMat);
        for(int x=-200;x<=200;x+=80)for(int z=-160;z<=224;z+=64)Overhead(x,z);
        m.Finish();
        m.Begin(Group("Dock walls",Vector3.zero),townMat);
        for(int i=0;i<depots.Count;i++){var d=depots[i];DockWall(d.x,d.z-17,180,52,i*3);DockWall(d.x+26,d.z-5,90,24,i*3+1);DockWall(d.x-26,d.z-5,-90,24,i*3+2);}
        m.Finish();
        Depotlife();Landmarks();Bulbs();
        // Talk codes give posted people a hundred numbers.
        while(workers.Count+loiter.Count>98)loiter.RemoveAt((loiter.Count*7)%(loiter.Count-2));
        foreach(var (at,yaw,job) in loiter)Post(at,yaw,Abs(RoundToInt(at.x*3+at.z))%12,job);
        Debug.Log($"Streetscape {parkedCars} parked cars, {storefronts} shopfronts, {streetThings} things on the pavement, {loiter.Count} people hanging about");
    }
    // ---------------------------------------------------------------- kerb
    void Kerbs(int x,int z){
        bool docks=x< -240,garden=x==40&&z==96||x==-120&&z==-32||x==-200&&z==224||x==120&&z==-160;
        float busy=docks?.3f:garden?.38f:.6f;
        for(int s=-1;s<=1;s+=2){
            // Cars along both kinds of street, nose to tail with a gap here and there.
            for(int i=-4;i<=4;i++){
                float cx=x+i*6.1f+(Rnd(x+i,z*s,41)-.5f)*.7f,cz=z+s*26.94f;
                if(Rnd(cx,cz,42)<busy)Curbside(V(cx,.004f,cz),s*90,docks);
                else if(i%2==0&&Rnd(cx,cz,43)<.14f)Works(cx,cz,0);
            }
            for(int i=-3;i<=3;i++){
                float cz=z+i*6.1f+(Rnd(x*s,z+i,44)-.5f)*.7f,cx=x+s*34.94f;
                if(Rnd(cx,cz,45)<busy*.92f)Curbside(V(cx,.004f,cz),s>0?0:180,docks);
                else if(i==1&&Rnd(cx,cz,46)<.16f)Works(cx,cz,90);
            }
            // Pavement edge. A step is 2.9 m, whatever already stands there keeps its place.
            for(int i=-9;i<=9;i++){float px=x+i*2.9f+(Rnd(x+i,z+s,47)-.5f)*.8f;Edge(px,z+s*24.95f,s>0?180:0,docks,garden);}
            for(int i=-6;i<=6;i++){float pz=z+i*3f+(Rnd(x+s,z+i,48)-.5f)*.8f;Edge(x+s*32.95f,pz,s>0?-90:90,docks,garden);}
            for(int i=-8;i<=8;i++)if(garden)Hedge(x+i*3.1f,z+s*21.9f,i);else if(!docks)Wallside(x+i*3.3f+(Rnd(x+i,z+s,54)-.5f)*1.2f,z+s*20.72f,s);
            // Grates and covers in the road.
            m.Block(x+s*21,.009f,z+s*26.34f,.92f,.012f,.4f,"27272b");m.Block(x+s*34.34f,.009f,z-s*17,.4f,.012f,.92f,"27272b");
            float hx=x+(Rnd(x,z,49+s)-.5f)*46;m.Ring(V(hx,.004f,z+s*30.4f),.008f,.42f,.4f,"3b3b40",12);m.Ring(V(hx,.012f,z+s*30.4f),.002f,.31f,.001f,"2f2f33",12);
        }
    }
    void Curbside(Vector3 p,float yaw,bool docks){
        if(!Clear(p.x,p.z,2.7f)||!Empty(p,V(1.05f,.6f,2.75f),yaw))return;
        float r=Rnd(p.x,p.z,50);
        var key=r<.36f?"NormalCar1":r<.7f?"NormalCar2":r<.84f?"SUV":r<.9f?"SportsCar":r<.95f?"SportsCar2":"Taxi";
        var at=p+V((Rnd(p.x,p.z,51)-.5f)*.16f,0,(Rnd(p.x,p.z,52)-.5f)*.16f);float turn=yaw+(Rnd(p.x,p.z,53)-.5f)*3;
        ParkCar(key,at,turn);
        Reserve(p,2.5f);parkedCars++;
    }
    static readonly string[] boxPaint={"a33a30","2d5b8c","c79a2c","3e6b4c","d7d2c4"};
    void Edge(float x,float z,float yaw,bool docks,bool garden){
        float r=Rnd(x,z,60);
        if(r>(docks?.42f:garden?.5f:.78f)||!Clear(x,z,.6f)||!Empty(V(x,.11f,z),V(.62f,.7f,.42f),yaw))return;
        r=Rnd(x,z,61);streetThings++;Reserve(V(x,0,z),.4f);
        m.Place(x,.11f,z,yaw);
        if(docks){
            if(r<.3f){PalletAt(0,0,0,Rnd(x,z,62)*20);PalletAt(.02f,.15f,0,6);PalletAt(0,.3f,0,-4);}
            else if(r<.5f){Barrel(-.3f,0,"3b5f78");Barrel(.33f,.05f,"8c4432");}
            else if(r<.7f){SlatCrate(0,0,0,.9f,.62f,.7f);SlatCrate(.05f,.64f,0,.7f,.5f,.6f);}
            else if(r<.85f)Reel();else BinBags(x,z);
        }
        else if(r<.24f)Meter();
        else if(r<.33f)for(int i=0;i<3;i++)NewsBox((i-1)*.5f,boxPaint[(Abs(RoundToInt(x))+i)%5]);
        else if(r<.39f)Mailbox();
        else if(r<.5f)BinBags(x,z);
        else if(r<.59f)Planter(x,z);
        else if(r<.66f)PowerBox(x,z);
        else if(r<.73f){WheelieBin(r<.7f?"39463e":"2f4a63",r<.68f?.6f:0);}
        else if(r<.79f)StreetSign(r);
        else if(r<.85f)BulkWaste(x,z);
        else if(r<.91f)Bicycle(x,z);
        else if(r<.96f)for(int i=-1;i<=1;i++){m.Ring(V(i*.62f,0,0),.82f,.075f,.07f,iron,8);m.Ring(V(i*.62f,.82f,0),.07f,.07f,.01f,iron,8);}
        else Trolley();
        m.Reset();
    }
    // The other half of the pavement: whatever people lean against their own house.
    void Wallside(float x,float z,int s){
        float r=Rnd(x,z,55);
        if(r>.66f)return;
        if(!Clear(x,z,.7f)||!Empty(V(x,.11f,z),V(.82f,.7f,.4f))){z+=s*.72f;if(!Clear(x,z,.7f)||!Empty(V(x,.11f,z),V(.82f,.7f,.4f)))return;}
        r=Rnd(x,z,56);streetThings++;Reserve(V(x,0,z),.6f);
        m.Place(x,.11f,z,s>0?180:0);
        if(r<.2f)for(int i=0;i<2;i++){m.Place(x+i*.76f-.38f,.11f,z,(s>0?180:0)+(Rnd(x+i,z,60)-.5f)*22);WheelieBin(i==0?"39463e":"2f4a63",r<.08f&&i==0?.7f:0);}
        else if(r<.34f)Planter(x,z);
        else if(r<.46f)Bicycle(x,z);
        else if(r<.58f)BinBags(x,z);
        else if(r<.7f){
            // A bench made of things that were not a bench.
            m.Block(0,.42f,.02f,1.6f,.07f,.4f,"7a5638",16);SlatCrate(-.55f,0,.02f,.42f,.38f,.36f,timber);SlatCrate(.55f,0,.02f,.42f,.38f,.36f,timber);m.Solid(V(0,.24f,.02f),V(1.6f,.48f,.42f));
            if(r<.62f)loiter.Add((V(x,.115f,z+s*.75f),s>0?0:180,Motion.Phone));
        }
        else if(r<.8f){for(int i=0;i<4;i++)Tilted((i%2-.5f)*.62f,.2f+i/2*.4f,0,.56f,.4f,.46f,i==2?"b18a5e":kraft,0,(Rnd(x+i,z,57)-.5f)*26);m.Solid(V(0,.4f,0),V(1.24f,.8f,.5f));}
        else if(r<.9f){
            for(int k=-1;k<=1;k+=2)Tilted(k*.19f,1.15f,.1f,.05f,2.3f,.07f,timber,16,0,11);for(int i=0;i<7;i++)m.Block(0,.3f+i*.31f,-.1f+i*.06f,.38f,.045f,.05f,timber,16);
            for(int i=0;i<3;i++)m.Ring(V(.55f+i%2*.3f,0,-.05f+i*.14f),.3f,.13f,.14f,i==1?"a8433a":"d9d6cb",8);m.Solid(V(.2f,.6f,.05f),V(1.3f,1.2f,.44f));
        }
        else BulkWaste(x,z);
        m.Reset();
    }
    // Parks end in a hedge, not in the middle of nowhere. Gaps every few metres so nobody has to walk around.
    void Hedge(float x,float z,int i){
        if((i+8)%4==0||!Clear(x,z,1.3f)||!Empty(V(x,.11f,z),V(1.4f,.5f,.4f)))return;
        streetThings++;m.Place(x,.05f,z,0);
        m.Block(0,.1f,0,3.02f,.2f,.72f,"6d655a",3);
        for(int k=0;k<5;k++){float a=(k-2)*.6f,h=.62f+Rnd(x+k,z,58)*.2f;string g=k%2==0?"4a6b38":"56793f";m.Ring(V(a,.16f,0),h*.62f,.4f,.44f,g,7);m.Ring(V(a,.16f+h*.62f,0),h*.38f,.44f,.22f,g,7);}
        m.Solid(V(0,.42f,0),V(3.02f,.84f,.76f));m.Reset();
    }
    void Meter(){
        m.Ring(V(0,0,0),.05f,.12f,.09f,iron,8);m.Ring(V(0,.05f,0),1.02f,.035f,.035f,"6f7678",6);
        m.Block(0,1.2f,0,.2f,.3f,.14f,"4a5358");m.Ring(V(0,1.35f,0),.08f,.1f,.03f,"4a5358",8);
        m.Panel(0,1.25f,-.073f,.13f,.1f,-1,"b7c9b4");m.Block(0,1.11f,-.08f,.05f,.03f,.02f,"c9b36a");m.Solid(V(0,.7f,0),V(.2f,1.4f,.2f));
    }
    void NewsBox(float x,string col){
        m.Block(x,.5f,0,.42f,.72f,.4f,col);m.Block(x,.07f,0,.34f,.14f,.3f,iron);m.Block(x,.9f,.02f,.43f,.09f,.36f,col);
        m.Panel(x,.62f,-.203f,.33f,.34f,-1,"dcd8ca");m.Panel(x,.66f,-.206f,.28f,.09f,-1,"3a3a3e");m.Panel(x,.3f,-.203f,.33f,.16f,-1,ivory);
        m.Solid(V(x,.48f,0),V(.42f,.96f,.4f));
    }
    void Mailbox(){
        for(int i=-1;i<=1;i+=2)for(int k=-1;k<=1;k+=2)m.Block(i*.22f,.08f,k*.2f,.07f,.17f,.07f,"22416b");
        m.Block(0,.66f,0,.58f,1.02f,.54f,"2a5288");
        for(int i=0;i<5;i++){float a=(i+.5f)*PI/5;Tilted(0,1.17f+Sin(a)*.24f,-Cos(a)*.24f,.58f,.17f,.05f,"2a5288",0,0,-(90-(i+.5f)*36));}
        m.Panel(0,1.04f,-.276f,.42f,.05f,-1,"16263c");m.Panel(0,.72f,-.275f,.4f,.22f,-1,ivory);m.Panel(0,.72f,-.279f,.36f,.05f,-1,"a33a30");
        m.Solid(V(0,.7f,0),V(.6f,1.4f,.56f));
    }
    void BinBags(float x,float z){
        int n=2+(int)(Rnd(x,z,63)*4);
        for(int i=0;i<n;i++)TrashBag((i-n*.5f+.5f)*.42f,0,(Rnd(x+i,z,64)-.5f)*.36f,.8f+Rnd(x,z+i,65)*.45f,i%4==3?"d9d6cb":bagBlack);
        if(n>3)TrashBag(.1f,.42f,0,.85f);
        if(Rnd(x,z,66)<.6f){Tilted(-.62f,.2f,.12f,.5f,.38f,.4f,kraft,0,18);Tilted(.66f,.03f,-.2f,.6f,.03f,.44f,kraft,0,-24);}
        m.Solid(V(0,.26f,0),V(n*.42f,.52f,.6f));
    }
    void Planter(float x,float z){
        m.Block(0,.24f,0,1.24f,.48f,.6f,"8b8579",3);m.Block(0,.5f,0,1.12f,.05f,.48f,"3f2f27");
        for(int i=0;i<4;i++){float a=(i-1.5f)*.28f;m.Ring(V(a,.5f,(i%2-.5f)*.12f),.2f,.13f,.24f,i%2==0?"4d6f3b":"5f8446",6);m.Ring(V(a,.7f,(i%2-.5f)*.12f),.17f,.24f,.03f,i%2==0?"587d43":"6f9450",6);
            if(Rnd(x+i,z,67)<.6f)m.Ring(V(a+.07f,.83f,(i%2-.5f)*.12f-.1f),.07f,.07f,.01f,i%2==0?"d8b13e":"c65a50",5);}
        m.Solid(V(0,.4f,0),V(1.24f,.8f,.6f));
    }
    void PowerBox(float x,float z){
        m.Block(0,.62f,0,.92f,1.16f,.46f,"5e7068");m.Block(0,1.22f,0,.98f,.06f,.52f,"4c5a54");m.Block(0,.03f,0,1f,.07f,.54f,"8b8579");
        m.Panel(0,.62f,-.232f,.02f,1.06f,-1,"3d4844");m.Panel(.1f,.7f,-.234f,.03f,.14f,-1,"2b3230");
        // Somebody was here.
        string ink=awnings[(int)(Rnd(x,z,68)*8)];
        for(int i=0;i<5;i++)Tilted(-.28f+i*.13f,.66f+(i%2)*.09f,-.236f,.05f,.34f,.006f,ink,0,0,0,(i%2==0?28:-24)+Rnd(x+i,z,69)*20);
        Tilted(0,.4f,-.236f,.62f,.035f,.006f,ink,0,0,0,4);m.Solid(V(0,.62f,0),V(.94f,1.24f,.5f));
    }
    void StreetSign(float r){
        m.Ring(V(0,0,0),2.5f,.032f,.032f,"8a8f91",6);bool one=r<.76f;
        m.Block(0,2.2f,-.04f,.42f,.6f,.02f,one?"d9d6cb":"2f6a4e");m.Panel(0,2.3f,-.053f,.3f,.22f,-1,one?"a33a30":ivory);m.Panel(0,2.06f,-.053f,.3f,.05f,-1,one?"3a3a3e":ivory);
        m.Solid(V(0,1.2f,0),V(.12f,2.4f,.12f));
    }
    void BulkWaste(float x,float z){
        // The night before collection. This town lives off it.
        int k=(int)(Rnd(x,z,70)*4);
        if(k==0){SofaAt(awnings[(int)(Rnd(x,z,71)*8)],"4a4038");Tilted(.5f,.62f,-.1f,.42f,.3f,.36f,kraft,0,14);m.Solid(V(0,.4f,0),V(1.95f,.8f,.86f));}
        else if(k==1){Mattress(0,.72f,.06f,0,82);m.Block(.95f,.36f,-.05f,.42f,.72f,.4f,"d9d6cb");m.Solid(V(0,.6f,.06f),V(1.4f,1.2f,.34f));}
        else if(k==2){m.Block(-.3f,.44f,0,.62f,.88f,.6f,"dedbd0");m.Panel(-.3f,.5f,-.302f,.4f,.4f,-1,"3a4046");m.Block(.42f,.3f,0,.6f,.6f,.46f,"4b4e52");m.Panel(.42f,.32f,-.232f,.48f,.38f,-1,"7a8c90");m.Solid(V(0,.44f,0),V(1.35f,.88f,.6f));}
        else{for(int i=0;i<4;i++)Tilted((i%2-.5f)*.62f,.2f+i/2*.4f,0,.56f,.4f,.46f,i==2?"b18a5e":kraft,0,(Rnd(x+i,z,72)-.5f)*26);Tilted(.95f,.62f,.1f,.05f,1.24f,.5f,timber,16,0,0,-12);m.Solid(V(0,.4f,0),V(1.25f,.8f,.56f));}
    }
    void Bicycle(float x,float z){
        string col=awnings[(int)(Rnd(x,z,73)*8)];
        for(int s=-1;s<=1;s+=2){
            var c=V(s*.52f,.34f,0);
            for(int i=0;i<12;i++){float a=i*PI/6,b=(i+1)*PI/6;m.Rod(c+V(Cos(a),Sin(a),0)*.32f,c+V(Cos(b),Sin(b),0)*.32f,.018f,rubber);if(i%3==0)m.Rod(c,c+V(Cos(a),Sin(a),0)*.31f,.005f,galv);}
        }
        m.Rod(V(-.52f,.34f,0),V(-.2f,.78f,0),.017f,col);m.Rod(V(-.52f,.34f,0),V(-.03f,.32f,0),.017f,col);m.Rod(V(-.03f,.32f,0),V(-.22f,.86f,0),.019f,col);
        m.Rod(V(-.2f,.76f,0),V(.36f,.82f,0),.02f,col);m.Rod(V(-.03f,.32f,0),V(.37f,.74f,0),.02f,col);m.Rod(V(.52f,.34f,0),V(.35f,.95f,0),.019f,col);
        m.Block(-.24f,.9f,0,.26f,.05f,.12f,"26262b");m.Rod(V(.34f,.97f,-.24f),V(.34f,.97f,.24f),.016f,iron);
        m.Rod(V(-.35f,0,.12f),V(-.35f,.8f,.12f),.028f,"6f7678");m.Rod(V(.35f,0,.12f),V(.35f,.8f,.12f),.028f,"6f7678");m.Rod(V(-.35f,.8f,.12f),V(.35f,.8f,.12f),.028f,"6f7678");
        m.Solid(V(0,.5f,.03f),V(1.6f,1,.24f));
    }
    void Reel(){
        for(int s=-1;s<=1;s+=2){for(int i=0;i<12;i++){float a=i*PI/6,b=(i+1)*PI/6;var c=V(0,.56f,s*.3f);var p=c+V(Cos(a),Sin(a),0)*.55f;var q=c+V(Cos(b),Sin(b),0)*.55f;m.Face(c,p,q,c,timber,16);m.Face(c,q,p,c,timber,16);var d=Vector3.forward*(s*.06f);m.Face(p,p+d,q+d,q,"6d5236",16);m.Face(q,q+d,p+d,p,"6d5236",16);m.Face(c+d,p+d,q+d,c+d,timber,16);m.Face(c+d,q+d,p+d,c+d,timber,16);}}
        m.Rod(V(0,.56f,-.3f),V(0,.56f,.3f),.3f,"2e3136");m.Solid(V(0,.56f,0),V(1.1f,1.12f,.72f));
    }
    void Works(float x,float z,float yaw){
        if(!Clear(x,z,3)||!Empty(V(x,.01f,z),yaw==0?V(2.7f,.6f,1):V(1,.6f,2.7f)))return;
        Reserve(V(x,0,z),3);streetThings++;
        m.Place(x,.004f,z,yaw);
        m.Block(0,.01f,0,3.4f,.012f,1.3f,"2f2622");
        for(int s=-1;s<=1;s+=2){
            for(int k=-1;k<=1;k+=2)m.Block(s*2.1f+k*.0f,.45f,k*.66f,.06f,.9f,.06f,galv);
            for(int i=0;i<6;i++){Tilted(s*2.1f,.82f,-.63f+i*.25f,.05f,.2f,.25f,i%2==0?"c4452f":ivory,0,0);Tilted(s*2.1f,.42f,-.63f+i*.25f,.05f,.14f,.25f,i%2==1?"c4452f":ivory,0,0);}
            m.Solid(V(s*2.1f,.5f,0),V(.12f,1,1.5f));Cone3(s*1.45f,-.86f);Cone3(s*.2f,-.88f);
        }
        m.Ring(V(.6f,0,.1f),.42f,.72f,.1f,"a98c62",9);m.Solid(V(.6f,.2f,.1f),V(1,.4f,1));
        m.Rod(V(-.9f,.02f,.3f),V(-.5f,1.1f,.62f),.022f,timber);m.Block(-.92f,.06f,.28f,.26f,.03f,.3f,galv);
        PowerCart();
        var hand=m.At(V(-1.15f,0,-.1f));loiter.Add((V(hand.x,.02f,hand.z),yaw+90,Motion.Fix));
        m.Reset();
    }
    void PowerCart(){m.Block(1.55f,.5f,.1f,.7f,.5f,.8f,"d0962c");m.Block(1.55f,.78f,.1f,.74f,.06f,.84f,"3a3a3e");for(int k=-1;k<=1;k+=2)m.Ring(V(1.55f+k*.24f,0,.1f),.26f,.13f,.13f,rubber,8);m.Solid(V(1.55f,.42f,.1f),V(.74f,.84f,.84f));}
    void Cone3(float x,float z){
        m.Block(x,.02f,z,.36f,.04f,.36f,"2b2b2e");m.Ring(V(x,.04f,z),.2f,.13f,.095f,"e0662c",8);m.Ring(V(x,.24f,z),.12f,.095f,.07f,ivory,8);m.Ring(V(x,.36f,z),.2f,.07f,.025f,"e0662c",8);
    }
    // ---------------------------------------------------------------- shopfronts
    void Frontage(Front q){
        if(!Region.Core(q.x,q.f)||q.x>240||Region.Retired(q.x,q.f))return;
        int s=q.s;float f=q.f,step=q.w/q.bays,ad=q.x+(q.door-(q.bays-1)*.5f)*step,left=q.x-q.w*.5f+.22f,right=q.x+q.w*.5f-.22f;
        // Upstairs: air conditioners, window boxes, a dish.
        for(int i=1;i<Min(q.floors,5);i++)for(int j=0;j<q.bays;j++){
            float a=q.x+(j-(q.bays-1)*.5f)*step,y=.1f+1.79f+3.37f*i,r=Rnd(a,f+i,80);
            if(r<.13f){m.Block(a,y-.62f,f+s*.3f,.74f,.46f,.5f,"b4b5ae");for(int k=0;k<3;k++)m.Panel(a,y-.75f+k*.13f,f+s*.554f,.62f,.05f,s,"6c706d");}
            else if(r<.24f){m.Block(a,y-.92f,f+s*.24f,1.2f,.2f,.28f,"7a4a36");for(int k=-2;k<=2;k++)m.Ring(V(a+k*.24f,y-.84f,f+s*.24f),.22f,.1f,.03f,k%2==0?"5d8244":"b9564c",5);}
        }
        if(q.cafe)return;
        float r0=Rnd(q.x,f,81);
        if(r0>.74f)return;
        bool shut=r0>.6f;int id=storefronts++;
        string col=shopTrim[(id*5+3)%shopTrim.Length],cloth=awnings[(id*3+1)%awnings.Length],name=shopNames[(id*7)%shopNames.Length];
        float a0=left,b0=ad-1.24f,a1=ad+1.24f,b1=right;
        bool named=false;
        for(int k=0;k<2;k++){
            float lo=k==0?a0:a1,hi=k==0?b0:b1,wide=hi-lo;if(wide<1.9f)continue;
            float c=(lo+hi)*.5f;bool main=!named&&(k==1||b1-a1<=wide);
            m.Block(c,.42f,f+s*.22f,wide,.66f,.44f,col);m.Block(c,1.82f,f+s*.15f,wide-.08f,2.2f,.3f,"23262b");
            for(int e=-1;e<=1;e+=2)m.Block(c+e*(wide*.5f-.09f),1.8f,f+s*.23f,.18f,2.2f,.46f,col);
            if(shut){
                m.Panel(c,1.84f,f+s*.31f,wide-.36f,2.12f,s,"7f8687");
                for(int i=0;i<9;i++)m.Block(c,.86f+i*.235f,f+s*.315f,wide-.36f,.03f,.03f,"686e70");
                string ink=awnings[(id*5)%8],ink2=awnings[(id*5+3)%8];
                for(int i=0;i<7;i++)Tilted(c+(i-3)*Min(.3f,wide*.1f),1.55f+(i%2)*.16f,f+s*.342f,.09f,.74f,.008f,i%3==0?ink2:ink,0,0,0,(i%2==0?24:-30)+Rnd(q.x+i,f,82)*22);
            }else{
                m.Panel(c,1.84f,f+s*.306f,wide-.36f,2.12f,s,glass,2);
                int bars=Max(1,RoundToInt(wide/1.5f));
                for(int i=1;i<bars;i++)m.Block(lo+wide*i/bars,1.84f,f+s*.32f,.06f,2.12f,.06f,col);
                // Things taped to the glass.
                for(int i=0;i<bars;i++)if(Rnd(q.x+i*3,f,83+k)<.6f){float px=lo+wide*(i+.3f+.4f*Rnd(q.x+i,f,85))/bars;m.Panel(px,1.2f+Rnd(q.x+i,f,86)*.5f,f+s*.33f,.34f,.46f,s,i%2==0?ivory:cloth);m.Panel(px,1.3f+Rnd(q.x+i,f,86)*.5f,f+s*.333f,.26f,.08f,s,i%2==0?"a33a30":ivory);}
            }
            m.Block(c,3.22f,f+s*.2f,wide+.06f,.62f,.4f,col);m.Block(c,3.55f,f+s*.24f,wide+.14f,.07f,.5f,limestone);
            m.Solid(V(c,1.76f,f+s*.21f),V(wide,3.5f,.42f));
            if(main){
                named=true;
                Sign(m.Root,name,c,3.22f,f+s*.415f,Min(.44f,(wide-.3f)/(name.Length*.58f)),ivory,s>0?180:0);
                if(!shut&&Rnd(q.x,f,87)<.45f){
                    float bx=k==0?lo+.3f:hi-.3f;
                    m.Rod(V(bx,4.06f,f),V(bx,4.06f,f+s*1.25f),.03f,iron);m.Block(bx,3.68f,f+s*.78f,.07f,.62f,.86f,cloth);m.Block(bx,3.68f,f+s*.78f,.05f,.7f,.94f,ivory);
                }
            }
            if(!shut&&Rnd(q.x+k,f,88)<.72f)Awning(lo+.02f,hi-.02f,f,s,cloth);
            if(!shut&&Rnd(q.x+k,f,89)<.5f)Outside(c,f+s*.98f,s,wide,id+k);
        }
    }
    void Awning(float lo,float hi,float f,int s,string cloth){
        int n=Max(4,RoundToInt((hi-lo)/.36f));float d=(hi-lo)/n;
        void Both(Vector3 a,Vector3 b,Vector3 c,Vector3 e,string col){m.Face(a,b,c,e,col,0);m.Face(a,e,c,b,col,0);}
        for(int i=0;i<n;i++){
            float x=lo+i*d;string col=i%2==0?cloth:"e9e2cf";
            Vector3 a=V(x,2.9f,f+s*.42f),b=V(x+d,2.9f,f+s*.42f),c=V(x+d,2.52f,f+s*1.4f),e=V(x,2.52f,f+s*1.4f);
            Both(a,b,c,e,col);Both(e,c,c+Vector3.down*.17f,e+Vector3.down*.17f,col);
        }
        for(int k=0;k<2;k++){float x=k==0?lo:hi;m.Rod(V(x,2.88f,f+s*.4f),V(x,2.5f,f+s*1.4f),.018f,iron);m.Rod(V(x,2.42f,f+s*.44f),V(x,2.5f,f+s*1.4f),.016f,iron);}
    }
    // What a shopkeeper puts in front of the door, and who is standing around it.
    void Outside(float x,float z,int s,float wide,int id){
        if(!Clear(x,z,.9f)||!Empty(V(x,.11f,z),V(.95f,.6f,.36f)))return;
        Reserve(V(x,0,z),.9f);streetThings++;
        m.Place(x,.11f,z,s>0?180:0);
        switch(id%5){
            case 0:for(int k=-1;k<=1;k+=2)for(int j=0;j<2;j++){SlatCrate(k*.42f,j*.34f,j*.14f,.74f,.32f,.46f,timber);for(int i=0;i<8;i++)m.Ring(V(k*.42f+(i%4-1.5f)*.16f,j*.34f+.2f,j*.14f+(i/4-.5f)*.2f),.14f,.085f,.03f,new[]{"c65a3a","7f9f3f","d8a13a","9b3f3a"}[(j*2+(k+1)/2+id)%4],6);}m.Solid(V(0,.35f,.05f),V(1.6f,.7f,.6f));break;
            case 1:Tilted(0,.46f,-.12f,.62f,.94f,.03f,"2b2b2e",0,0,12);Tilted(0,.46f,.1f,.62f,.94f,.03f,"2b2b2e",0,0,-12);for(int i=0;i<3;i++)Tilted(0,.68f-i*.2f,-.16f-(.68f-i*.2f-.46f)*-.21f,.4f-.08f*i,.06f,.01f,i==0?"d8b13e":ivory,0,0,-12);m.Solid(V(0,.46f,0),V(.62f,.92f,.4f));break;
            case 2:for(int k=-1;k<=1;k+=2){m.Ring(V(k*.62f,0,0),.72f,.03f,.03f,iron,6);m.Ring(V(k*.62f,.72f,0),.03f,.34f,.34f,ivory,12);m.Ring(V(k*.62f,.75f,0),.004f,.34f,.001f,ivory,12);m.Block(k*.62f+.36f*k,.42f,.02f,.34f,.04f,.34f,"8f5233");m.Block(k*.62f+.52f*k,.66f,.02f,.03f,.46f,.34f,"8f5233");for(int q=0;q<4;q++)m.Block(k*.62f+.36f*k+(q%2-.5f)*.28f,.21f,.02f+(q/2-.5f)*.28f,.03f,.42f,.03f,iron);}m.Solid(V(0,.4f,0),V(2.1f,.8f,.6f));break;
            case 3:for(int i=0;i<3;i++){float a=(i-1)*.52f;m.Ring(V(a,0,0),.3f,.13f,.18f,"9c5a3f",8);m.Ring(V(a,.3f,0),.34f,.2f,.26f,i%2==0?"4d6f3b":"6f9450",6);m.Ring(V(a,.64f,0),.3f,.26f,.03f,i%2==0?"587d43":"7ba055",6);}m.Solid(V(0,.4f,0),V(1.5f,.8f,.4f));break;
            default:m.Block(0,.43f,.12f,1.7f,.07f,.42f,"7a5638",16);m.Block(0,.72f,.32f,1.7f,.3f,.06f,"7a5638",16);for(int k=-1;k<=1;k+=2)m.Block(k*.7f,.22f,.14f,.08f,.44f,.4f,iron);m.Solid(V(0,.4f,.16f),V(1.7f,.8f,.46f));break;
        }
        m.Reset();
        if(id%3==0){
            // Two people with nothing better to do.
            float px=x+wide*.5f+.2f;if(Clear(px,z,.5f)&&Empty(V(px,.11f,z),V(.34f,.6f,.34f))&&Clear(px+.95f,z,.4f)&&Empty(V(px+.95f,.11f,z),V(.3f,.6f,.3f))){
                loiter.Add((V(px,.115f,z),90,Motion.Talk));if(id%2==0)loiter.Add((V(px+.95f,.115f,z),-90,Motion.Fold));Reserve(V(px+.45f,0,z),1);
            }
        }else if(id%4==1){float px=x-wide*.5f-.1f;if(Clear(px,z,.4f)&&Empty(V(px,.11f,z),V(.3f,.6f,.3f))){loiter.Add((V(px,.115f,z),s>0?0:180,id%8==1?Motion.Phone:Motion.Idle));Reserve(V(px,0,z),.6f);}}
    }
    // ---------------------------------------------------------------- behind the houses
    void SideYard(int x,int z,int s){
        float edge=x+s*29.6f;
        if(!Clear(x+s*24,z,5)||!Empty(V(x+s*24.5f,.11f,z),V(5.4f,.8f,5.4f)))return;
        int kind=(int)(Rnd(x+s,z,90)*4);
        // Something has to stop the eye at the far end.
        float back=x+s*16.6f;
        if(Empty(V(back,.11f,z),V(.2f,.8f,4))){m.Block(back,1.6f,z,.3f,3.1f,13.6f,"84503f",1,true);screens.Add(new Gable{at=V(back+s*.15f,1.68f,z),w=12.9f,h=2.7f,side=s});}
        if(kind==0||kind==3&&!Empty(V(x+s*22,.11f,z),V(4,.8f,6))){
            m.Block(x+s*23.3f,.116f,z,12.8f,.02f,13.2f,"4b4b50",4);
            for(int i=0;i<5;i++)m.Block(x+s*(18.4f+i*2.75f),.13f,z,.1f,.012f,5.2f,"d9d2bd",9);
            for(int i=0;i<4;i++)if(Rnd(x+i*s,z,91)<.78f)Curbside(V(x+s*(19.8f+i*2.75f),.128f,z+(Rnd(x+i,z,92)-.5f)*.5f),Rnd(x+i,z,93)<.5f?0:180,false);
            m.Block(edge-s*.1f,2.5f,z+5.7f,.14f,2,2.3f,"2d5b8c");m.Rod(V(edge-s*.1f,0,z+5.7f),V(edge-s*.1f,1.6f,z+5.7f),.06f,iron);
            Sign(m.Root,"P",edge+s*.0f,2.72f,z+5.7f,1.1f,ivory,s>0?-90:90);Sign(m.Root,"$4 ALL DAY",edge+s*.0f,1.86f,z+5.7f,.3f,ivory,s>0?-90:90);
        }else if(kind==1){
            // Back alley.
            m.Block(x+s*23.3f,.116f,z,12.8f,.02f,13.2f,"6a655e",3);
            for(int i=0;i<2;i++){m.Place(x+s*(19+i*3.1f),.12f,z+5.6f,0);Dumpster(i==0?"39584a":"41536b",Rnd(x+i,z,94)>.5f);m.Reset();}
            for(int i=0;i<4;i++){m.Place(x+s*(18.6f+i*1.05f),.12f,z-5.9f,180);WheelieBin(i%2==0?"39463e":"5a4a36",i==1?.6f:0);m.Reset();}
            m.Place(x+s*25.4f,.12f,z-5.7f,180);BulkWaste(x+s*25.4f,z);m.Reset();m.Place(x+s*27.8f,.12f,z+5.9f,0);BinBags(x+s,z);m.Reset();
            for(int i=0;i<3;i++)Washing(x+s*(19.5f+i*3.6f),z,5.2f+i*1.1f);
            loiter.Add((V(x+s*22.6f,.13f,z-1.1f),0,Motion.Idle));loiter.Add((V(x+s*22.9f,.13f,z+.1f),185,Motion.Talk));
        }else if(kind==2){
            // Hoop, line and a fence that has seen a few balls.
            m.Block(x+s*23.1f,.116f,z,12.6f,.02f,13.2f,"3f5f63",4);
            m.Block(x+s*23.1f,.13f,z,.08f,.012f,12.4f,"d9d2bd",9);
            for(int k=-1;k<=1;k+=2){m.Block(x+s*23.1f,.13f,z+k*6.2f,12,.012f,.08f,"d9d2bd",9);m.Block(x+s*23.1f+k*6,.13f,z,.08f,.012f,12.4f,"d9d2bd",9);}
            float hx=x+s*17.6f;m.Rod(V(hx,0,z),V(hx,3.4f,z),.07f,iron);m.Block(hx+s*.5f,3.3f,z,.06f,1.05f,1.7f,ivory);m.Block(hx+s*.54f,3.12f,z,.03f,.5f,.62f,"a33a30");m.Rod(V(hx,3,z),V(hx+s*.5f,3.2f,z),.05f,iron);
            for(int i=0;i<10;i++){float a=i*PI/5,b=(i+1)*PI/5;var c=V(hx+s*.8f,2.95f,z);m.Rod(c+V(Cos(a),0,Sin(a))*.24f,c+V(Cos(b),0,Sin(b))*.24f,.018f,"d2602c");}
            m.Solid(V(hx,1.7f,z),V(.16f,3.4f,.16f));
            Chain(edge,z-6.6f,edge,z-1.5f,2.6f);Chain(edge,z+1.5f,edge,z+6.6f,2.6f);
            loiter.Add((V(x+s*21.4f,.13f,z+.8f),s>0?-90:90,Motion.Dance));loiter.Add((V(x+s*24.6f,.13f,z-2),s>0?-60:60,Motion.Fold));
        }else{
            // Somebody's garden.
            m.Block(x+s*23.1f,.114f,z,12.6f,.02f,13.2f,"5f7a44",3);
            for(int i=0;i<23;i++){float fz=z-6.6f+i*.6f;if(Abs(fz-z)<1)continue;m.Block(edge,.62f,fz,.06f,1.04f,.42f,i%5==2?"b5ab98":"cfc5b0",16);}
            m.Block(edge-s*.05f,.4f,z-3.9f,.05f,.09f,5.6f,"a59b88",16);m.Block(edge-s*.05f,.4f,z+3.9f,.05f,.09f,5.6f,"a59b88",16);
            m.Solid(V(edge,.6f,z-3.9f),V(.12f,1.1f,5.6f));m.Solid(V(edge,.6f,z+3.9f),V(.12f,1.1f,5.6f));
            PlantTree(x+s*20,.11f,z+3.4f,5.8f,false,false,3);m.Solid(V(x+s*20,1.4f,z+3.4f),V(.4f,2.6f,.4f));
            for(int i=0;i<3;i++){m.Place(x+s*(19.4f+i*2.6f),.12f,z-5,0);Planter(x+i,z);m.Reset();}
            m.Block(x+s*24,.72f,z+2.4f,1.9f,.07f,.8f,"8c6d4c",16);for(int k=-1;k<=1;k+=2){m.Block(x+s*24,.42f,z+2.4f+k*.75f,1.9f,.06f,.32f,"8c6d4c",16);m.Block(x+s*24+k*.7f,.4f,z+2.4f,.08f,.74f,1.5f,"6d5236",16);}
            m.Solid(V(x+s*24,.4f,z+2.4f),V(1.9f,.8f,1.8f));Washing(x+s*21.6f,z,2.4f,true);
        }
        Reserve(V(x+s*23,0,z),7);
    }
    void Dumpster(string col,bool open){
        m.Block(0,.66f,0,2.1f,1.08f,1.16f,col);m.Block(0,1.2f,0,2.2f,.08f,1.24f,"2b2f2c");
        for(int i=-2;i<=2;i++)m.Block(i*.48f,.66f,-.6f,.06f,1.02f,.05f,"2f3f37");
        if(open)Tilted(.5f,1.52f,.42f,1.04f,.05f,1.1f,"33383a",0,0,-62);for(int k=-1;k<=1;k+=2){m.Ring(V(k*.85f,0,.36f),.13f,.07f,.07f,rubber,7);m.Block(k*1.12f,.9f,0,.08f,.14f,.5f,iron);}
        TrashBag(-.5f,1.2f,0,.8f);TrashBag(.1f,1.22f,.1f,.7f,"d9d6cb");m.Solid(V(0,.65f,0),V(2.2f,1.3f,1.2f));
    }
    void Washing(float x,float z,float h,bool posts=false){
        float half=posts?2.6f:6.9f;Vector3 a=V(x,h,z-half),b=V(x,h,z+half);
        if(posts){m.Rod(V(x,0,z-half),a,.04f,timber);m.Rod(V(x,0,z+half),b,.04f,timber);}
        for(int i=0;i<8;i++)m.Rod(Sag(a,b,i/8f,.3f),Sag(a,b,(i+1)/8f,.3f),.008f,"d0ccc0");
        for(int i=1;i<(posts?6:11);i++){
            float u=i/(posts?6.5f:11.5f);if(Rnd(x+i,z,95)<.24f)continue;var p=Sag(a,b,u,.3f);float w=.22f+.22f*Rnd(x+i,z,96),l=.4f+.5f*Rnd(x+i,z,97);
            var q0=p+V(0,0,-w);var q1=p+V(0,0,w);var d=V(.04f*(i%3-1),-l,0);string col=new[]{"e4dfd2","5b7f9c","b5524a","d8c17a","6f8f6a","3f4a5c"}[(i+Abs(RoundToInt(x)))%6];
            m.Face(q0,q1,q1+d,q0+d,col,0);m.Face(q0,q0+d,q1+d,q1,col,0);
        }
    }
    static Vector3 Sag(Vector3 a,Vector3 b,float u,float deep)=>Vector3.Lerp(a,b,u)+Vector3.down*(4*u*(1-u)*deep);
    // ---------------------------------------------------------------- overhead
    void Overhead(int x,int z){
        for(int i=-1;i<=1;i++){
            float r=Rnd(x+i,z,100);if(r>.62f)continue;
            float ax=x+i*18+(Rnd(x+i,z,101)-.5f)*8,bx=ax+(Rnd(x+i,z,102)-.5f)*7,h=6.5f;
            Vector3 a=V(ax,h,z+20.1f),b=V(bx,h+(Rnd(x,z+i,103)-.3f)*.7f,z+43.9f);
            if(!Physics.CheckSphere(a-Vector3.forward*.8f,.25f,Solid)||!Physics.CheckSphere(b+Vector3.forward*.8f,.25f,Solid))continue;
            int n=14;float deep=r<.3f?1f:.7f;
            for(int k=0;k<n;k++){
                var p=Sag(a,b,k/(float)n,deep);var q=Sag(a,b,(k+1f)/n,deep);m.Rod(p,q,.016f,"232326");
                if(r<.3f){var c=(p+q)*.5f;m.Rod(c,c+Vector3.down*.09f,.02f,"232326");m.Ring(c+Vector3.down*.22f,.13f,.045f,.06f,"ffdf9a",6);m.Block(c.x,c.y-.17f,c.z,.09f,.1f,.09f,"ffdf9a",5);}
                else if(r<.42f&&k>0){var d=q-p;var tip=(p+q)*.5f+Vector3.down*.34f;string col=awnings[(k+x/80+8)%8];m.Face(p,q,tip,p,col,0);m.Face(q,p,tip,q,col,0);}
            }
            // The other half of town runs on extension leads.
            if(r>.42f){for(int e=1;e<3;e++){var o=V(.16f*e,-.12f*e,0);for(int k=0;k<8;k++)m.Rod(Sag(a+o,b+o,k/8f,deep+.16f*e),Sag(a+o,b+o,(k+1)/8f,deep+.16f*e),.013f,"2b2b30");}}
        }
    }
    // ---------------------------------------------------------------- dock warehouses, the three sides nobody had painted
    static readonly string[] freight={"PIER 9 IMPORTS","HALVORSEN FREIGHT","COLD STORAGE 4","KESTREL ROPE CO.","TIDEWATER GRAIN","BAY LINE CARGO","NORDAHL MARINE","SALT & SONS"};
    static readonly string[] freightInk={"2f5a6b","8a3b2c","3d5a45","37405e","8a6a2c"};
    // Local +z points away from the wall, x runs along it.
    void DockWall(float cx,float cz,float yaw,float wide,int id){
        var q=Quaternion.Euler(0,yaw,0);string ink=freightInk[id%5],pale="e6d9bd",steel="6f7a80",dark="35363c";
        Vector3 World(float x,float y,float z)=>V(cx,y,cz)+q*V(x,0,z);
        m.Place(cx,.11f,cz,yaw);
        m.Block(0,.5f,.05f,wide,1,.12f,"57504c",3);m.Block(0,9.35f,.12f,wide,.34f,.26f,dark);
        int bays=Mathf.RoundToInt(wide/6.5f);float step=wide/bays;
        for(int i=0;i<=bays;i++){float p=Mathf.Clamp(-wide*.5f+i*step,-wide*.5f+.3f,wide*.5f-.3f);m.Block(p,4.7f,.12f,.56f,9.3f,.26f,"7d3b2b",1);}
        // Company name on a painted band, across the middle.
        float board=Mathf.Min(wide-7,30);
        m.Block(0,7.15f,.2f,board,1.9f,.22f,ink);m.Block(0,8.12f,.29f,board+.2f,.09f,.1f,pale);m.Block(0,6.18f,.29f,board+.2f,.09f,.1f,pale);
        m.Reset();
        var at=World(0,7.26f,.345f);Sign(root,freight[(id*3+id/8)%freight.Length],at.x,at.y,at.z,Mathf.Min(1.5f,board*.075f),pale,yaw+180);
        for(int i=0;i<bays;i++){
            float x=-wide*.5f+(i+.5f)*step,r=Rnd(cx+i*7,cz,72);var ground=World(x,0,1.4f);
            bool free=Clear(ground.x,ground.z,2)&&Empty(V(ground.x,.11f,ground.z),V(2.1f,.7f,.9f),yaw);
            m.Place(cx,.11f,cz,yaw);
            if(r<.42f){
                // Roll-up door over a loading step with rubber bumpers.
                bool open=r<.1f;float low=free?.95f:.05f;
                m.Panel(x,low+1.8f,.1f,3.9f,3.7f,1,dark);
                m.Panel(x,open?low+3f:low+1.75f,.13f,3.6f,open?1.2f:3.5f,1,r<.25f?steel:ink);
                for(int k=0;k<(open?3:8);k++)m.Panel(x,low+3.45f-k*.42f,.15f,3.6f,.05f,1,dark);
                m.Block(x,low+3.95f,.5f,4.5f,.1f,1,ink);m.Rod(V(x-2.1f,low+4.5f,.12f),V(x-2.1f,low+3.98f,.95f),.03f,dark);m.Rod(V(x+2.1f,low+4.5f,.12f),V(x+2.1f,low+3.98f,.95f),.03f,dark);
                if(free){
                    m.Block(x,.46f,.75f,4.4f,.92f,1.5f,"9a948c",3,true);for(int k=-1;k<=1;k+=2){m.Block(x+k*1.6f,.55f,1.56f,.3f,.5f,.14f,dark);m.Block(x+k*2.1f,.93f,.75f,.12f,.04f,1.5f,"e0b03a");}
                    if(r>.2f){PalletAt(x+2.95f,0,1,4);PalletAt(x+2.95f,.15f,1,-5);m.Solid(V(x+2.95f,.2f,1),V(1.2f,.4f,1.1f));}
                    Reserve(V(ground.x,0,ground.z),2.6f);streetThings++;
                }
            }else if(r<.72f){
                // Factory window: small panes, one or two of them lit or boarded.
                m.Block(x,1.62f,.16f,4.6f,.18f,.3f,pale);m.Panel(x,3.4f,.1f,4.3f,3.3f,1,dark);
                for(int a=0;a<4;a++)for(int b=0;b<3;b++)m.Panel(x-1.59f+a*1.06f,2.35f+b*1.05f,.14f,.96f,.95f,1,Rnd(cx+i*4+a,cz+b,73)<.16f?"8a7a5e":"4f7480",Rnd(cx+i*4+a,cz+b,73)<.16f?0:2);
                if(free){SlatCrate(x-1.1f,0,.75f,1,.7f,.8f);SlatCrate(x-1.05f,.72f,.75f,.8f,.55f,.65f);Barrel(x+.3f,.7f,"3b5f78");if(r<.6f)Barrel(x+1,.62f,"8c4432");m.Solid(V(x-1.1f,.62f,.75f),V(1,1.24f,.8f));m.Solid(V(x+.62f,.45f,.68f),V(1.3f,.9f,.62f));Reserve(V(ground.x,0,ground.z),1.8f);streetThings++;}
            }else if(r<.88f){
                // Staff door with a lamp, a downpipe and a bench where they smoke.
                m.Panel(x,1.3f,.1f,1.5f,2.6f,1,pale);m.Panel(x,1.24f,.13f,1.2f,2.4f,1,ink);m.Block(x+.42f,1.2f,.17f,.08f,.16f,.06f,"d8b04a");
                m.Block(x,2.95f,.3f,.3f,.2f,.36f,"ffd98a",5);m.Rod(V(x-1.8f,9,.18f),V(x-1.8f,.1f,.18f),.07f,steel);
                m.Panel(x+1.75f,1.75f,.12f,.8f,1.1f,1,"efe4c8");m.Panel(x+1.75f,2,.14f,.62f,.26f,1,"b8442f");for(int k=0;k<3;k++)m.Panel(x+1.75f,1.7f-k*.16f,.14f,.56f,.05f,1,dark);
                if(free){m.Block(x-1,.44f,.5f,1.4f,.07f,.4f,timber);for(int k=-1;k<=1;k+=2)m.Block(x-1+k*.5f,.2f,.5f,.2f,.4f,.3f,"8d8a84");m.Solid(V(x-1,.24f,.5f),V(1.4f,.48f,.42f));streetThings++;}
            }else{
                // Climbing ladder, a fan and pipes.
                for(int k=-1;k<=1;k+=2)m.Rod(V(x-1.2f+k*.26f,.4f,.3f),V(x-1.2f+k*.26f,9.4f,.3f),.03f,steel);for(int k=0;k<22;k++)m.Rod(V(x-1.46f,.6f+k*.4f,.3f),V(x-.94f,.6f+k*.4f,.3f),.018f,steel);
                m.Block(x+1.1f,3.4f,.3f,1.5f,1.5f,.5f,steel);m.Panel(x+1.1f,3.4f,.57f,1.2f,1.2f,1,dark);m.Panel(x+1.1f,3.4f,.59f,1.1f,.12f,1,steel);m.Panel(x+1.1f,3.4f,.59f,.12f,1.1f,1,steel);
                m.Rod(V(x+1.1f,2.6f,.2f),V(x+1.1f,.1f,.2f),.09f,steel);
            }
            m.Reset();
        }
    }
    // A flat patch with an uneven edge.
    void Blob(float x,float z,float rx,float rz,float y,string col,int kind,int salt){
        const int n=14;Vector3 P(int i){i%=n;float a=i*2*PI/n,r=.74f+.4f*Rnd(salt,i,62);return V(x+Cos(a)*rx*r,y,z+Sin(a)*rz*r);}
        var c=V(x,y,z);for(int i=0;i<n;i+=2)m.Face(c,P(i+2),P(i+1),P(i),col,kind);
    }
    void Weeds(float x,float z,int salt){
        for(int k=0;k<7;k++){
            float a=Rnd(salt,k,63)*2*PI,h=.12f+.2f*Rnd(salt,k,64),px=x+(Rnd(salt,k,65)-.5f)*.34f,pz=z+(Rnd(salt,k,66)-.5f)*.34f;
            var side=V(Cos(a)*.03f,0,Sin(a)*.03f);var foot=V(px,.11f,pz);var tip=foot+V(-Sin(a)*h*.4f,h,Cos(a)*h*.4f);string col=k%3==0?"8a9a4a":k%3==1?"6f8a3e":"a59a55";
            m.Face(foot-side,foot+side,tip,tip,col,0);m.Face(foot+side,foot-side,tip,tip,col,0);
        }
    }
    // ---------------------------------------------------------------- the lot where every game starts
    void Depotlife(){
        m.Begin(Group("Start lot life",Vector3.zero),townMat);
        void Put(float x,float z,float yaw,Vector3 half,System.Action build){
            if(!Empty(V(x,.11f,z),half,yaw))return;m.Place(x,.11f,z,yaw);build();m.Reset();streetThings++;Reserve(V(x,0,z),Max(half.x,half.z));
        }
        Put(61.5f,-17,90,V(1.2f,.6f,.8f),()=>Dumpster("39584a",true));Put(61.8f,-21,90,V(1,.6f,.5f),()=>{for(int i=0;i<4;i++)Tyre(0,i*.21f,0);Tyre(.72f,0,.1f);m.Solid(V(0,.42f,0),V(.68f,.84f,.68f));});
        Put(36.5f,-22.5f,0,V(.7f,.6f,.7f),()=>{Barrel(0,0,"4a3a34");m.Ring(V(0,.9f,0),.3f,.17f,.02f,"ff9a3a",6);m.Block(0,.95f,0,.12f,.2f,.12f,"ffc65a",5);});
        Put(38.6f,-22.2f,90,V(.7f,.5f,.6f),()=>{PalletAt(0,0,0);PalletAt(0,.15f,0,4);m.Solid(V(0,.15f,0),V(1.16f,.3f,1.1f));});
        Put(36.6f,-24.6f,0,V(.5f,.5f,.4f),()=>SlatCrate(0,0,0,.8f,.44f,.6f,timber,false));
        Put(56,-13.8f,180,V(1.3f,.6f,.5f),()=>BulkWaste(56,-13));Put(50.8f,-13.7f,180,V(.9f,.6f,.5f),()=>BinBags(3,1));
        Put(47,-14.2f,180,V(.6f,.6f,.5f),()=>Bicycle(2,9));Put(63,-29,-90,V(1.2f,.6f,.5f),()=>BulkWaste(7,2));Put(17.5f,-28.4f,90,V(1,.6f,.7f),()=>{PalletAt(0,0,0);SlatCrate(0,.16f,0,.9f,.6f,.8f);});
        // The ground itself: patches of old asphalt, puddles, an oil stain, chalk, weeds in the joints, rubbish that blew in.
        Blob(29.5f,-26.4f,4.6f,2.7f,.126f,"5b5a58",4,1);Blob(46.5f,-19.6f,3.6f,2.1f,.126f,"63605c",4,2);Blob(18.6f,-17.4f,2.6f,1.7f,.126f,"57565a",4,3);Blob(55,-26.5f,3.1f,2.2f,.126f,"5e5b57",4,4);
        Blob(27.2f,-20.4f,1.5f,.75f,.134f,"4a5a66",14,5);Blob(31.4f,-27.2f,1.9f,.95f,.134f,"4a5a66",14,6);Blob(48.4f,-19.2f,1.2f,.6f,.134f,"4a5a66",14,7);Blob(20.4f,-28.6f,1,.62f,.134f,"4a5a66",14,8);
        Blob(41.5f,-24.6f,.8f,.55f,.13f,"2e2b2a",0,9);Blob(42.2f,-23.9f,.28f,.2f,.131f,"2e2b2a",0,10);Blob(52.6f,-22.4f,.6f,.44f,.13f,"33302e",0,11);
        for(int i=0;i<7;i++){                                          // hopscotch
            float x=24.2f+(i==2||i==5?-.34f:0),z=-16.6f+i*.68f-(i>2?.68f:0)-(i>5?.68f:0);if(i==3||i==6)x+=.34f;
            for(int k=0;k<4;k++)m.Block(x+(k==0?-.32f:k==1?.32f:0),.128f,z+(k==2?-.32f:k==3?.32f:0),k<2?.05f:.69f,.004f,k<2?.69f:.05f,"d8cfe0",9);
        }
        for(int i=0;i<46;i++){
            float x=15+48*Rnd(i,1,61),z=-33+19*Rnd(i,2,61);if(i%2==0)x=Mathf.Round(x/2.4f)*2.4f;else z=Mathf.Round(z/2.4f)*2.4f;
            if(!Empty(V(x,.11f,z),V(.2f,.3f,.2f),0))continue;
            if(i%5<3)Weeds(x,z,i);
            else if(i%5==3)m.Quad(V(x,.133f,z),Quaternion.Euler(0,i*47,0)*V(.15f,0,0),Quaternion.Euler(0,i*47,0)*V(0,0,.11f),i%2==0?"e9e4d6":"c9b48a");
            else{m.Place(x,.12f,z,i*61);m.Block(0,.012f,0,.7f+.3f*Rnd(i,3,61),.02f,.5f,"a98457",16);m.Reset();}
        }
        // Lights strung over the yard, so the place looks lived in after dark.
        Vector3[] poles={V(13.4f,4.6f,-14.2f),V(33.4f,4.9f,-27.6f),V(52,4.7f,-15),V(63.6f,4.6f,-34)};
        foreach(var p in poles)if(Empty(V(p.x,.11f,p.z),V(.12f,1,.12f))){m.Rod(V(p.x,.1f,p.z),p,.06f,timber);m.Solid(V(p.x,p.y*.5f,p.z),V(.14f,p.y,.14f));}
        for(int i=0;i+1<poles.Length;i++)for(int k=0;k<16;k++){
            var p=Sag(poles[i],poles[i+1],k/16f,.8f);var q=Sag(poles[i],poles[i+1],(k+1)/16f,.8f);m.Rod(p,q,.014f,"232326");var c=(p+q)*.5f;m.Block(c.x,c.y-.1f,c.z,.1f,.13f,.1f,"ffdf9a",5);
        }
        m.Finish();
        loiter.Add((V(35.4f,.115f,-22.4f),90,Motion.Talk));loiter.Add((V(37.5f,.115f,-23.7f),-40,Motion.Fold));
    }
}
