using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static Scenery;
using static TownState;
using static UnityEngine.Mathf;

// CORE owner. Two hobbies with teeth.
// Fishing: cast, wait, strike, then fight something that would rather have you in the water. A big one drags the angler,
// a friend holding on makes it half as bad, and the catch flies out of the water and lands on whoever is standing there.
// Metal detecting: follow the beeps, dig, and hope it is not a water main.
public partial class TownState {
    public const int Perch=11,Pike=12,Catfish=13,Cart=14,Moonjaw=15;
    public static readonly Vector3 FishStall=new Vector3(-410.2f,.064f,111);
    public int landed,digs,dugDay,dugMask,fishDay,fishSold;
    public static bool IsFish(int k)=>k>=Perch&&k<=Catfish||k==Moonjaw;
    // Small things share the bed. Anything that needs two people takes the room of four bags.
    public static int BedOf(int k)=>k==Rabbit||k==Perch?1:k==Pike?2:4;
    // Marge buys for one kitchen. Every fish after the first few is worth a little less until tomorrow.
    public float FishDemand=>fishDay==day?Mathf.Max(.55f,1-.05f*Mathf.Max(0,fishSold-4)):1;
    public int FishValue(Heavy h)=>Mathf.Max(1,Mathf.RoundToInt(Heavies[h.kind].value*(h.grade>0?h.grade:1)*Mathf.Lerp(.5f,1,h.hp/100f)*FishDemand));
    public List<Heavy> FishNear(Vector3 who)=>heavy.FindAll(h=>IsFish(h.kind)&&(h.cargo&&Near(truck,FishStall,16)||!h.cargo&&Near(h.pos,FishStall,7)));
    string SellFish(Vector3 a){
        if(!Near(a,FishStall,4.5f))return "Bring it to the fish stall by the pier";
        var lot=FishNear(a);if(lot.Count==0)return "Nothing to weigh";
        if(fishDay!=day){fishDay=day;fishSold=0;}
        int sum=0;foreach(var h in lot){sum+=FishValue(h);fishSold++;heavy.Remove(h);}
        Earn(sum,"Fish sold");return "Sold   /   +"+Goods.Cash(sum)+(lot.Count>1?"   /   "+lot.Count+" fish":"");
    }

    // ---------- buried things ----------
    static readonly Vector3[] Greens={new Vector3(40,0,96),new Vector3(-120,0,-32),new Vector3(120,0,-160),new Vector3(-200,0,224)};
    public static readonly string[] GreenNames={"Harlow Green","Cedar Park","Freight Street Park","Northgate Park"};
    public const int Spots=16;
    // The same twelve places for everybody in town, new ones every morning. The last four lie next to dens.
    public static Vector3 DigSpot(int day,int i){
        var r=new System.Random(day*977+i*31+5);
        float A(float s)=>(float)(r.NextDouble()*2-1)*s;
        Vector3 at;
        if(i<12)at=Greens[(day+i/5)%4]+new Vector3(A(28),0,A(20));
        else{at=Dens[(day*3+i)%Dens.Length];float a=A(3.14f),d=7+(float)r.NextDouble()*7;at+=new Vector3(d*Mathf.Cos(a),0,d*Mathf.Sin(a));}
        at.y=Region.Ground(at.x,at.z);return at;
    }
    public bool Dug(int i)=>dugDay==day&&(dugMask&(1<<i))!=0;
}

public partial class Scenery {
    public const int Rod=10,Detector=11;
    // Bends when something heavy is on the other end. The joints are called "bend".
    void RodModel(Transform t){
        Limb(t,V(0,0,-.3f),V(0,0,.16f),.019f,"b98a55",.92f);Limb(t,V(0,0,.1f),V(0,0,.22f),.0145f,"2b2d35",.9f);
        var reel=Cone(t,V(-.026f,-.062f,.08f),.042f,.052f,"9aa3ab",12,1);reel.localEulerAngles=V(0,0,-90);
        Beam(t,V(0,-.01f,.08f),V(0,-.05f,.08f),.014f,"4b535e");Beam(t,V(.03f,-.062f,.08f),V(.03f,-.02f,.08f),.008f,"4b535e");Oval(t,V(.036f,-.018f,.08f),V(.013f,.013f,.013f),"b5463a");
        var at=t;float z=.22f,r=.0125f;
        for(int i=0;i<5;i++){
            var j=Group("bend",V(0,0,z),0,at);const float l=.36f;
            Limb(j,Vector3.zero,V(0,0,l),r,i%2==0?"39414b":"4a5560",.78f);
            var eye=Cone(j,V(0,-r-.008f,l-.03f),.011f,.006f,"c9d0d6",8,1);eye.localEulerAngles=V(90,0,0);
            at=j;z=l;r*=.76f;
        }
        Group("tip",V(0,0,.36f),0,at);
    }
    void DetectorModel(Transform t){
        Limb(t,V(0,0,-.32f),V(0,-.02f,.2f),.017f,"2b2d35",1);Limb(t,V(0,-.02f,.2f),V(0,-.08f,.98f),.018f,"c9d0d4",.95f);
        Box(t,0,.055f,.13f,.09f,.07f,.15f,"d9a63a");Box(t,0,.093f,.13f,.066f,.008f,.1f,"26302c");Oval(t,V(0,.097f,.165f),V(.013f,.008f,.013f),"6fe07a");
        Box(t,0,.03f,-.3f,.1f,.02f,.12f,"2b2d35");
        var coil=Cone(t,V(0,-.115f,1.02f),.17f,.032f,"e9e0cc",18,1);coil.localEulerAngles=V(-38,0,0);
        var inner=Cone(t,V(0,-.102f,1.015f),.08f,.036f,"d9543b",14,1);inner.localEulerAngles=V(-38,0,0);
    }
    public Transform FishModel(int kind){
        var t=Group("Fish",Vector3.zero);
        if(kind==Cart){
            for(int s=-1;s<=1;s+=2){
                Beam(t,V(s*.24f,.42f,-.42f),V(s*.29f,.44f,.4f),.022f,chrome);Beam(t,V(s*.27f,.94f,-.44f),V(s*.3f,.84f,.44f),.022f,chrome);
                for(int i=0;i<7;i++){float z=-.42f+i*.137f;Beam(t,V(s*(.24f+i*.008f),.43f,z),V(s*(.27f+i*.005f),.93f-i*.014f,z),.009f,chrome);}
                for(int k=0;k<3;k++)Beam(t,V(s*.255f,.55f+k*.11f,-.43f),V(s*.295f,.53f+k*.1f,.42f),.009f,chrome);
                Beam(t,V(s*.25f,.16f,-.38f),V(s*.25f,.42f,-.42f),.022f,chrome);Beam(t,V(s*.25f,.16f,-.38f),V(s*.27f,.16f,.36f),.02f,chrome);Beam(t,V(s*.27f,.16f,.36f),V(s*.28f,.43f,.36f),.02f,chrome);
                for(int k=-1;k<=1;k+=2){var wheel=Cone(t,V(s*.26f,.075f,k*.35f),.072f,.035f,"23242c",12,1);wheel.localEulerAngles=V(0,0,90);}
            }
            for(int i=0;i<6;i++)Beam(t,V(-.24f+i*.096f,.43f,-.42f),V(-.27f+i*.108f,.45f,.42f),.009f,chrome);
            for(int e=-1;e<=1;e+=2)for(int k=0;k<4;k++)Beam(t,V(-.27f,.47f+k*.12f,e*.43f),V(.27f,.47f+k*.12f,e*.43f),.009f,chrome);
            Limb(t,V(-.29f,.98f,-.5f),V(.29f,.98f,-.5f),.02f,"b5463a",1);
            // Months in the river
            for(int i=0;i<9;i++){var weed=Oval(t,V(-.26f+(i*37%53)*.01f,.5f+(i*23%41)*.01f,-.4f+(i*29%80)*.01f),V(.03f,.11f+.02f*(i%3),.02f),i%2==0?"4c6b3a":"5d7a3e");weed.localEulerAngles=V(i*9,i*40,i*17-60);}
            return t;
        }
        float len=Heavies[kind].size.z,h=Heavies[kind].size.y,w=Heavies[kind].size.x,y=h*.5f;
        string back=kind==Perch?"6d7d45":kind==Pike?"54693f":kind==Catfish?"4c4a48":"2f3550",side=kind==Perch?"c0b468":kind==Pike?"9fa861":kind==Catfish?"7a736a":"4a5480",belly=kind==Moonjaw?"8f8fb8":"e9dfc3",fin=kind==Perch?"d5703a":kind==Pike?"a5663c":kind==Catfish?"5a534c":"5f4d86";
        Oval(t,V(0,y,len*.06f),V(w*.46f,h*.46f,len*.36f),side);Oval(t,V(0,y+h*.13f,len*.04f),V(w*.4f,h*.38f,len*.33f),back);Oval(t,V(0,y-h*.15f,len*.09f),V(w*.38f,h*.34f,len*.3f),belly);
        // The rear half swings, see WagFish
        var tail=Group("tail",V(0,y,-len*.18f),0,t);
        Limb(tail,V(0,0,.04f*len),V(0,0,-len*.24f),h*.27f,side,.4f);
        for(int s=-1;s<=1;s+=2){var f=Oval(tail,V(0,s*h*.24f,-len*.29f),V(w*.06f,h*.3f,len*.07f),fin);f.localEulerAngles=V(s*34,0,0);}
        for(int s=-1;s<=1;s+=2){var p=Oval(t,V(s*w*.45f,y-h*.12f,len*.14f),V(w*.28f,h*.05f,len*.07f),fin);p.localEulerAngles=V(0,s*-32,s*-24);}
        var top=Oval(t,V(0,y+h*.46f,-len*.02f),V(w*.05f,h*.22f,len*(kind==Pike?.06f:.14f)),fin);top.localPosition+=kind==Pike?V(0,-h*.1f,-len*.14f):Vector3.zero;top.localEulerAngles=V(-14,0,0);
        float face=len*(kind==Pike?.36f:.33f);
        if(kind==Pike){Limb(t,V(0,y,len*.28f),V(0,y-h*.04f,len*.49f),h*.27f,side,.5f);Box(t,0,y-h*.1f,len*.43f,w*.34f,h*.03f,len*.12f,"6d2f2f");}
        else if(kind==Moonjaw){
            // Mostly mouth, with its own reading lamp.
            Oval(t,V(0,y-h*.1f,len*.34f),V(w*.44f,h*.36f,len*.13f),"261f33");Oval(t,V(0,y-h*.32f,len*.38f),V(w*.46f,h*.13f,len*.14f),side);
            for(int i=-3;i<=3;i++){var a=Cone(t,V(i*w*.12f,y-h*.24f,len*(.49f-.012f*i*i)),.022f,.12f,"efe9dc",5,.05f);if(i%2!=0){var b=Cone(t,V(i*w*.12f,y+h*.19f,len*(.47f-.012f*i*i)),.02f,.1f,"efe9dc",5,.05f);b.localEulerAngles=V(180,0,0);}}
            Limb(t,V(0,y+h*.42f,len*.2f),V(0,y+h*.78f,len*.38f),.014f,back,.8f);Limb(t,V(0,y+h*.78f,len*.38f),V(0,y+h*.6f,len*.52f),.011f,back,.8f);Oval(t,V(0,y+h*.57f,len*.53f),V(.055f,.055f,.055f),"ffe9a0");
        }else{Oval(t,V(0,y-h*.09f,len*.4f),V(w*.26f,h*.13f,len*.035f),kind==Catfish?"6a635b":"b99a5c");
            if(kind==Catfish)for(int s=-1;s<=1;s+=2)for(int k=0;k<2;k++)Limb(t,V(s*w*.22f,y-h*.12f+k*h*.12f,len*.38f),V(s*w*(.75f+k*.15f),y-h*(.3f-k*.2f),len*(.46f+k*.03f)),.013f,"3a3633",.4f);}
        for(int s=-1;s<=1;s+=2){float r=kind==Moonjaw?.075f:h*(kind==Catfish?.09f:.13f);Oval(t,V(s*w*.33f,y+h*.17f,face*.9f),V(r,r,r*.8f),"f6f1df");Oval(t,V(s*w*.38f,y+h*.18f,face*.9f+r*.4f),V(r*.5f,r*.55f,r*.5f),"17151c");}
        if(kind==Perch)for(int i=0;i<4;i++)Oval(t,V(0,y+h*.04f,len*(.24f-i*.11f)),V(w*.475f,h*.36f,len*.018f),"56652f");
        return t;
    }
    // Marge's stall: scale, ice, a tarp and a price board nobody has updated since spring.
    void FishStallAt(Vector3 at){
        var t=Group("Fish stall",at,90);
        m.Begin(t,townMat);
        m.Block(0,.46f,.1f,2.5f,.92f,.9f,"6f8a8c",16,true);m.Block(0,.94f,.1f,2.64f,.07f,1.02f,"8a6b49",16);
        for(int i=-2;i<=2;i++)m.Block(i*.5f,.46f,.565f,.04f,.84f,.02f,"56706f");
        for(int s=-1;s<=1;s+=2)for(int k=-1;k<=1;k+=2)m.Rod(V(s*1.32f,0,.1f+k*.85f),V(s*1.32f,k>0?2.25f:2.6f,.1f+k*.85f),.035f,"6d5236");
        for(int i=0;i<6;i++){float a=-1.44f+i*.48f,b=a+.48f;m.Face(V(a,2.24f,1.12f),V(a,2.63f,-.9f),V(b,2.63f,-.9f),V(b,2.24f,1.12f),i%2==0?"b5543f":"e3d9c2",15);m.Face(V(b,2.22f,1.12f),V(b,2.61f,-.9f),V(a,2.61f,-.9f),V(a,2.22f,1.12f),i%2==0?"8f4232":"b9b09c",15);m.Face(V(a,2.24f,1.12f),V(b,2.24f,1.12f),V(b,2.06f,1.13f),V(a,2.06f,1.13f),i%2==0?"b5543f":"e3d9c2",15);}
        m.Block(-.55f,1.02f,.15f,1.1f,.1f,.7f,"9fb4b8",16);m.Block(-.55f,1.075f,.15f,1f,.02f,.6f,"dfeef0");
        m.Rod(V(.75f,2.4f,.1f),V(.75f,1.72f,.1f),.012f,galv);m.Ring(V(.75f,1.55f,.1f),.17f,.12f,.12f,"e9e1cf",12);m.Ring(V(.75f,1.2f,.1f),.05f,.2f,.13f,galv,12);
        m.Block(1.75f,.3f,.35f,.62f,.6f,.5f,"4f6f8c",16,true);m.Block(1.75f,.62f,.35f,.56f,.04f,.44f,"dfeef0");
        m.Block(-1.75f,.22f,-.3f,.6f,.44f,.8f,"9a7347",16,true);
        m.Finish();
        var ice=FishModel(Perch);ice.SetParent(t,false);ice.localPosition=V(-.85f,1.07f,.12f);ice.localRotation=Quaternion.Euler(0,-20,84);
        var two=FishModel(Pike);two.SetParent(t,false);two.localPosition=V(-.3f,1.08f,.2f);two.localRotation=Quaternion.Euler(0,-104,86);
        Sign(t,"FISH BOUGHT",0,2.33f,1.17f,.17f,"2b2d35",180);
        foreach(var r in t.GetComponentsInChildren<Renderer>())if(r.transform.IsChildOf(ice)||r.transform.IsChildOf(two))r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
    }
    public Transform LureModel(){
        var t=Group("Lure",Vector3.zero);
        Oval(t,V(0,.03f,0),V(.085f,.05f,.085f),"f3efe4");Oval(t,V(0,.075f,0),V(.08f,.06f,.08f),"d0402f");Limb(t,V(0,.12f,0),V(0,.24f,0),.012f,"d0402f",.8f);
        return t;
    }
    public Transform LinePiece(){
        var b=Box(null,0,0,0,1,1,1,"f1ecdf");foreach(var r in b.GetComponentsInChildren<Renderer>()){r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;r.receiveShadows=false;}
        return b;
    }
    // A hole and its spoil heap, gone by morning.
    public Transform HoleModel(Vector3 at){
        var t=Group("Dug hole",at,at.x*37%360);
        Oval(t,V(0,.005f,0),V(.34f,.02f,.3f),"33261c");
        for(int i=0;i<7;i++){float a=i*.62f+.3f;Oval(t,V(.42f*Cos(a),.04f,.4f*Sin(a)),V(.13f+.03f*(i%3),.07f+.02f*(i%2),.12f),i%2==0?"6b4d34":"7c5b3e");}
        return t;
    }
}

public partial class Harbor {
    const float Tide=-1.29f;
    static bool Wet(Vector3 p)=>Region.Void(p.x,p.z)||p.x< -419.3f;

    // ---------- falling in ----------
    Vector3 dryLand;float wetAt=-9;
    void SwimTick(){
        if(Driving||!inGame)return;
        var at=selfDown&&self?self.Pelvis:pos;
        if(at.y>Tide+.45f||!Wet(at)){
            if(!selfDown&&body.isGrounded&&!Wet(pos)&&!Wet(pos+walkVelocity.normalized*1.2f))dryLand=pos;
            return;
        }
        if(Time.time-wetAt<1.5f||carriedBy>=0)return;
        wetAt=Time.time;
        Share(new Packet{op="splashdown",point=new Vector3(at.x,Tide,at.z),angle=1});
        ReelIn();LetGo();
        // The river does not want you either: back over the wall in one arc.
        var to=dryLand==Vector3.zero?Region.OnLand(pos):dryLand;var from=new Vector3(at.x,Max(.5f,to.y+.4f),at.z);
        const float t=1.15f;var v=(to-from)/t;v.y=(to.y-from.y)/t+9.81f*t*.5f+.6f;
        if(selfDown&&self)self.Wake();
        selfDown=false;Teleport(from);
        Topple(ownId,Vector3.ClampMagnitude(v,16),2.1f);
        shake=1;Toast(state.smokes>0?"Soaked. The cigarettes did not make it.":"The water spits you back out");
        Request("soaked");
    }

    // ---------- the rod ----------
    enum Rig{Idle,Charge,Fly,Float,Fight,Snag}
    Rig rig;float rigAt,castPower,biteAt,nibbleAt,tension,reach,tired,runUntil,nextRun,slackFor,strainFor,lureSent;int onHook,runSide,snagged;
    Vector3 lure,lureFly;bool nibbling;
    sealed class Lure{public Transform bob;public Transform[] line;public Vector3 at,goal;public int stage;public float bend;}
    readonly Dictionary<int,Lure> lures=new();
    // What is down there. Strength decides who is fishing whom.
    static readonly (string name,float pull,int kind,int day,int night)[] Bites={
        ("Striped perch",.3f,Perch,44,34),("Long pike",.68f,Pike,22,18),("River catfish",1.2f,Catfish,8,13),("Shopping cart",.95f,Cart,7,5),
        ("Old boot",.18f,-1,11,8),("Somebody's wallet",.15f,-2,8,7),("Moonjaw",1.5f,Moonjaw,0,15)};
    bool botReel;
    int PickBite(){
        bool night=state.hour>=21||state.hour<5;int sum=0;foreach(var b in Bites)sum+=night?b.night:b.day;
        int r=Random.Range(0,sum);
        for(int i=0;i<Bites.Length;i++){r-=night?Bites[i].night:Bites[i].day;if(r<0)return i;}
        return 0;
    }
    void SetRig(Rig r){rig=r;rigAt=Time.time;SendLure();}
    void SendLure(){lureSent=Time.time;Share(new Packet{op="lure",point=lure,tool=(int)rig,angle=rig==Rig.Fight?tension:0});}
    void ReelIn(){if(rig!=Rig.Idle)SetRig(Rig.Idle);}
    void RodInput(){
        bool down=Input.GetMouseButtonDown(0),up=Input.GetMouseButtonUp(0);
        if(rig==Rig.Idle&&down){SetRig(Rig.Charge);PlayAt("spool",pos+Vector3.up,.35f,1.3f);}
        else if(rig==Rig.Charge&&up)Cast(Clamp01((Time.time-rigAt)/1.1f));
        else if(rig==Rig.Float&&down)Hookset();
        else if(rig==Rig.Snag&&down)Yank();
        else if(rig==Rig.Fly&&down&&Time.time-rigAt>.4f)ReelIn();
    }
    void Cast(float power){
        castPower=power;var dir=cam.transform.forward;dir.y=0;dir.Normalize();
        lure=RodTip(ownId);lureFly=dir*Lerp(5,15.5f,power)+Vector3.up*Lerp(4.2f,6.4f,power);
        PlayAt("whoosh",pos+Vector3.up,.8f,1.25f);swingAt=-9;kick=Max(kick,.35f);
        SetRig(Rig.Fly);
    }
    void Hookset(){
        PlayAt("whoosh",pos+Vector3.up,.5f,1.5f);
        if(!nibbling&&biteAt>0&&Time.time>=biteAt){
            tension=.4f;tired=0;reach=Vector3.ProjectOnPlane(lure-pos,Vector3.up).magnitude;nextRun=Time.time+Random.Range(.8f,1.6f);runUntil=0;slackFor=strainFor=0;
            SetRig(Rig.Fight);PlayAt("splash",lure,.9f);Fx.Splash(lure,18);shake=Max(shake,.3f);
            Toast(Bites[onHook].pull>=.9f?"Something big. Let go of the reel when it runs":"Got one");
        }else{Toast(nibbling?"Too soon. That was only a nibble":"Nothing there yet");ReelIn();}
    }
    void Yank(){
        if(BodyAt(snagged,out var b)){
            var to=Vector3.ProjectOnPlane(pos-b,Vector3.up).normalized;
            Strike(snagged,to*6.4f+Vector3.up*3.6f,2.4f,0);PlayAt("whoosh",pos+Vector3.up,.9f,.8f);PlayAt("slap",b,.8f);Witness("bump",b);
        }
        ReelIn();
    }
    bool BodyAt(int code,out Vector3 at){foreach(var b in Bodies(lure,9))if(b.code==code){at=b.at;return true;}at=default;return false;}
    // Somebody close enough to grab the angler's belt.
    int Anchor(){foreach(int id in Crewmates()){var a=Avatar(id);if(a&&a.gameObject.activeSelf&&!a.Down&&(a.transform.position-pos).sqrMagnitude<3.6f)return id;}return -1;}
    void RodTick(float dt){
        SwimTick();LureTick(dt);DetectorTick();HoleTick();
        if(rig==Rig.Idle)return;
        if(tool!=6||selfDown||Driving||page!=""||Hauling!=null){ReelIn();return;}
        var flat=Vector3.ProjectOnPlane(lure-pos,Vector3.up);
        switch(rig){
            case Rig.Fly:
                lureFly+=Vector3.down*9.81f*dt;lure+=lureFly*dt;
                foreach(var b in Bodies(lure,1.1f))if(b.code!=ownId&&(b.at-lure).sqrMagnitude<.42f){
                    snagged=b.code;PlayAt("hit",b.at,.6f);Toast("Hooked "+(snagged<4?CrewName(snagged):"somebody")+"   /   LMB to yank");SetRig(Rig.Snag);return;}
                if(Wet(lure)&&lure.y<=Tide){
                    lure.y=Tide;Fx.Splash(lure,8);PlayAt("drip",lure,.9f);
                    onHook=PickBite();biteAt=Time.time+Random.Range(4f,10.5f);nibbleAt=biteAt-Random.Range(1.2f,2.6f);nibbling=false;SetRig(Rig.Float);
                }else if(!Wet(lure)&&lure.y<FloorAt(lure)+.02f){Toast("That is dry land");ReelIn();}
                else if(lure.y<-6)ReelIn();
                break;
            case Rig.Float:
                if(flat.magnitude>30){Toast("Too far. The line came loose");ReelIn();break;}
                if(!nibbling&&Time.time>nibbleAt&&Time.time<nibbleAt+.3f){nibbling=true;Fx.Splash(lure,3);PlayAt("drip",lure,.7f,1.2f);SendLure();}
                if(nibbling&&Time.time>nibbleAt+.35f)nibbling=false;
                if(Time.time>=biteAt&&Time.time-dt<biteAt){Fx.Splash(lure,12);PlayAt("splash",lure,.55f,1.4f);SendLure();}
                if(Time.time>biteAt+1.15f){
                    Toast("It took the bait and left");biteAt=Time.time+Random.Range(5f,10f);nibbleAt=biteAt-1.6f;onHook=PickBite();SendLure();
                }
                break;
            case Rig.Snag:
                if(BodyAt(snagged,out var at)&&(at-pos).sqrMagnitude<26*26)lure=at;else ReelIn();
                break;
            case Rig.Fight:Fight(dt,flat);break;
        }
        if(rig==Rig.Fight&&Time.time-lureSent>.2f)SendLure();
    }
    void Fight(float dt,Vector3 flat){
        var b=Bites[onHook];bool reel=Input.GetMouseButton(0)||testing&&botReel,running=Time.time<runUntil;
        float side=Input.GetAxisRaw("Horizontal");int held=Anchor();
        float strength=b.pull*(1-.55f*Clamp01(tired/(5+b.pull*13)));
        if(!running&&Time.time>nextRun&&b.kind!=Cart&&b.kind>0){
            runUntil=Time.time+Random.Range(.9f,1.5f)+b.pull*.5f;nextRun=runUntil+Random.Range(1f,2.2f);runSide=Random.value<.5f?-1:1;running=true;
            Fx.Splash(lure,20);PlayAt("splash",lure,.9f,1.15f-b.pull*.25f);
        }
        float pull=strength*(running?1:.36f),help=running?Clamp01(-side*runSide):0;
        float want=(reel?.5f+pull*.62f:pull*.34f)*(1-.32f*help)*(held>=0?.74f:1);
        tension=MoveTowards(tension,want,dt*(want>tension?.7f+pull*.6f:1.25f));
        if(reel){tired+=dt;reach-=dt*Max(.5f,2.7f-1.7f*pull);if(Random.value<dt*3.2f)PlayAt("spool",pos+Vector3.up,.5f,.85f+tension*.5f);}
        else if(running)reach+=dt*strength*3;
        // Along the bank with the run, towards the rod with the reel.
        var dir=flat.normalized;var cross=Vector3.Cross(Vector3.up,dir);
        lure=pos+dir*Max(1.6f,reach)+(running?cross*runSide*strength*2.6f*dt:Vector3.zero);lure.y=Tide;
        if(!Wet(lure)){lure=pos+dir*(reach+1);lure.y=Tide;}
        if(Random.value<dt*(running?16:4))Fx.Splash(lure+Random.insideUnitSphere*.2f,2);
        // It pulls back. With nobody holding on, a big one walks you straight into the river.
        if(strength>.55f){
            float drag=(running?1:.3f)*strength*(reel?8.6f:2.6f)*(held>=0?.28f:1);
            shove+=dir*drag*dt;shake=Max(shake,running?.12f*strength:0);
        }
        strainFor=tension>.96f?strainFor+dt:0;slackFor=tension<.07f?slackFor+dt:0;
        if(strainFor>.5f){
            PlayAt("linesnap",pos+Vector3.up,.9f);Toast("The line snapped");
            if(b.pull>.6f)Topple(ownId,-dir*3.6f+Vector3.up*2.6f,1.5f);else shake=Max(shake,.6f);
            ReelIn();return;
        }
        if(slackFor>2.2f||reach>27){Toast("It spat out the hook");ReelIn();return;}
        if(reach<2.6f){
            PlayAt("splash",lure,1);Fx.Splash(lure,26);var from=lure;int what=onHook;
            ReelIn();Request("catch",what,from);
        }
    }
    // Host. Whatever was on the line leaves the water at speed.
    string Land(int id,int who,Vector3 actor,Vector3 at){
        if(id<0||id>=Bites.Length||!state.Has(6)||(at-actor).sqrMagnitude>400)return "";
        var b=Bites[id];
        if(b.kind==-1)return "An old boot. Left foot, again.";
        if(b.kind==-2){int cash=Random.Range(3,13)*5;state.Earn(cash,"Found wallet");return "Sold   /   +"+Goods.Cash(cash)+"   /   Wet, but it spends";}
        if(state.heavy.Count>40)return "It got away";
        state.landed++;
        var h=state.SpawnHeavy(b.kind,at,Random.Range(0,360));h.grade=IsFish(b.kind)?Random.Range(.7f,1.6f):1;
        bool big=Heavies[b.kind].two;var aside=Vector3.Cross(Vector3.up,actor-at).normalized*(big?0:1.3f);
        var to=actor+aside+(actor-at).normalized*(big?.5f:1.4f)+Vector3.up*(big?.7f:.1f);
        var from=new Vector3(at.x,Max(at.y+.6f,Tide+.6f),at.z);
        // The lowest arc that clears the railing, crates and whatever else stands on the quay.
        float t=.95f;Vector3 Aim(float s){var u=(to-from)/s;u.y=(to.y-from.y)/s+9.81f*s*.5f;return u;}
        bool Open(float s){
            var u=Aim(s);var a=from;
            for(int i=1;i<=9;i++){
                float k=s*i/10;var b=from+u*k+Vector3.down*(4.905f*k*k);
                if(Physics.SphereCast(a,.34f,(b-a).normalized,out var hit,(b-a).magnitude,Solid,QueryTriggerInteraction.Ignore)&&hit.collider!=body)return false;
                a=b;
            }
            return true;
        }
        while(t<1.8f&&!Open(t))t+=.12f;
        var v=Aim(t);
        Free(h,from,Quaternion.LookRotation(v),v,Random.insideUnitSphere*3);
        return (big?"Duck!   /   ":"")+Heavies[b.kind].name+(IsFish(b.kind)?", "+(Heavies[b.kind].kg*h.grade).ToString("0.0")+" kg   /   Grab it before it flops back in":"");
    }

    // ---------- fish out of water ----------
    // Alive for a quarter of a minute: it flops, it slaps, and near an edge it leaves.
    bool Alive(Load l)=>IsFish(l.kind)&&Time.time-l.born<15;
    // Returns true when the piece is gone.
    bool FlopFish(Heavy h,Load l,float dt){
        if(Wet(l.t.position)&&l.t.position.y<Tide+.1f&&Time.time-l.born>.6f){
            Share(new Packet{op="splashdown",point=l.t.position,angle=.6f});
            if(IsFish(h.kind)){state.heavy.Remove(h);Announce(Heavies[h.kind].name+" went home");Changed();return true;}
            l.t.position=NearShore(l.t.position)+Vector3.up*.6f;l.body.linearVelocity=Vector3.zero;return false;
        }
        if(!Alive(l)||Time.time<l.flopAt||l.body.linearVelocity.sqrMagnitude>1.4f)return false;
        l.flopAt=Time.time+Random.Range(.35f,1f);
        float big=Heavies[h.kind].two?.75f:1;
        l.body.linearVelocity=new Vector3(Random.Range(-1.5f,1.5f),Random.Range(2,3.4f),Random.Range(-1.5f,1.5f))*big;l.body.angularVelocity=Random.insideUnitSphere*7*big;
        l.last=l.body.linearVelocity;
        Share(new Packet{op="sound",text="slap",point=l.t.position,angle=.35f});
        return false;
    }
    static Vector3 NearShore(Vector3 p){
        for(int r=1;r<40;r++)for(int s=-1;s<=1;s+=2){var q=p+Vector3.right*r*s;if(!Wet(q)&&Region.Inside(q,2))return Region.OnLand(q+Vector3.right*s*1.5f);}
        return Spawn;
    }
    static void WagFish(Transform t,float speed){
        var tail=t.Find("tail");if(tail)tail.localRotation=Quaternion.Euler(0,34*Sin(Time.time*speed),0);
    }

    // ---------- line and float, for everybody ----------
    Vector3 RodTip(int id){
        Transform held=id==ownId?(third?self?self.Held:null:grip):Avatar(id)?Avatar(id).Held:null;
        if(held)foreach(var j in held.GetComponentsInChildren<Transform>())if(j.name=="tip")return j.position;
        var at=CrewFeet(id);return at+Quaternion.Euler(0,CrewYaw(id),0)*V(.3f,2.1f,1.2f);
    }
    static void Bend(Transform rod,float amount){
        if(rod)foreach(var j in rod.GetComponentsInChildren<Transform>())if(j.name=="bend")j.localRotation=Quaternion.Slerp(j.localRotation,Quaternion.Euler(amount*17,0,0),.3f);
    }
    void SeeLure(Packet e){
        if(e.tool<=(int)Rig.Charge){if(lures.TryGetValue(e.id,out var old)){Drop(old);lures.Remove(e.id);}return;}
        if(!lures.TryGetValue(e.id,out var l)){
            l=lures[e.id]=new Lure{bob=city.LureModel(),line=new Transform[11],at=e.point};
            for(int i=0;i<l.line.Length;i++)l.line[i]=city.LinePiece();
        }
        l.stage=e.tool;l.goal=e.point;l.bend=e.angle;
    }
    static void Drop(Lure l){if(l.bob)Destroy(l.bob.gameObject);foreach(var p in l.line)if(p)Destroy(p.gameObject);}
    void ClearLures(){foreach(var l in lures.Values)Drop(l);lures.Clear();rig=Rig.Idle;foreach(var h in holes)if(h)Destroy(h.gameObject);holes.Clear();}
    void LureTick(float dt){
        foreach(var pair in lures.ToArray()){
            var l=pair.Value;bool mine=pair.Key==ownId;
            if(!mine&&!Avatar(pair.Key)){Drop(l);lures.Remove(pair.Key);continue;}
            l.at=mine?lure:Vector3.Lerp(l.at,l.goal,1-Exp(-dt*9));
            bool biting=mine&&rig==Rig.Float&&Time.time>=biteAt,floats=l.stage==(int)Rig.Float;
            float dip=l.stage==(int)Rig.Fight?-.16f:biting?-.14f-.05f*Sin(Time.time*21):mine&&nibbling?-.07f:floats?.018f*Sin(Time.time*2.3f):0;
            l.bob.position=l.at+Vector3.up*dip;l.bob.rotation=Quaternion.Euler(floats?6*Sin(Time.time*1.7f):0,0,floats?5*Sin(Time.time*2.1f):0);
            l.bob.gameObject.SetActive(l.stage!=(int)Rig.Snag);
            var held=mine?(third?self?self.Held:null:grip):Avatar(pair.Key).Held;Bend(held,l.stage==(int)Rig.Fight?(mine?tension:l.bend)*1.15f:0);
            var a=RodTip(pair.Key);var b=l.bob.position+Vector3.up*.2f;float span=(b-a).magnitude;
            // A slack line hangs, a loaded one is straight.
            float sag=l.stage==(int)Rig.Fight?Lerp(.5f,0,Clamp01(l.bend*2)):l.stage==(int)Rig.Fly?.12f*span*.3f:.09f*span;
            Vector3 P(float t)=>Vector3.Lerp(a,b,t)+Vector3.down*sag*4*t*(1-t)*.5f;
            for(int i=0;i<l.line.Length;i++){
                var p=P(i/(float)l.line.Length);var q=P((i+1)/(float)l.line.Length);var d=q-p;
                if(d.sqrMagnitude<1e-6f)continue;
                float thick=.0022f+.0011f*Vector3.Distance(p,cam.transform.position);
                l.line[i].SetPositionAndRotation((p+q)*.5f,Quaternion.LookRotation(d));l.line[i].localScale=new Vector3(thick,thick,d.magnitude);
            }
        }
    }
    void RodPose(ref Vector3 at,ref Vector3 turn){
        at=V(.17f,-.27f,.4f);turn=V(-30,-5,0);
        float t=Time.time-rigAt;
        if(rig==Rig.Charge){float c=SmoothStep(0,1,Clamp01(t/.35f));turn=Vector3.Lerp(turn,V(-104,8,-6),c);at=Vector3.Lerp(at,V(.24f,-.12f,.3f),c);turn+=V(2*Sin(Time.time*30)*Clamp01(t/1.1f),0,0);}
        else if(rig==Rig.Fly&&t<.5f){float c=Clamp01(t/.12f),r=SmoothStep(0,1,(t-.2f)/.3f);turn=Vector3.Lerp(Vector3.Lerp(V(-104,8,-6),V(6,-4,0),c),turn,r);at=Vector3.Lerp(Vector3.Lerp(V(.24f,-.12f,.3f),V(.14f,-.2f,.56f),c),at,r);}
        else if(rig==Rig.Fight){
            float lean=Input.GetAxisRaw("Horizontal");
            turn=V(-52-10*tension,-5+lean*24,-lean*18)+V(Sin(Time.time*37),Cos(Time.time*31),0)*2.4f*tension;at+=V(lean*.07f,.05f,-.07f*tension);
        }else if(rig==Rig.Float&&Time.time>=biteAt)turn+=V(5*Sin(Time.time*26),0,0);
    }
    void AnglerHud(){
        if(tool==7&&signal>0)Pull(signal>.93f?"Right here":"Signal",signal,signal>.93f?cLeaf:cSun,0,0);
        if(rig==Rig.Charge)Pull("Cast",Clamp01((Time.time-rigAt)/1.1f),cSun,0,0);
        if(rig==Rig.Float&&Time.time>=biteAt)Txt(520,540,400,44,"STRIKE!",34,cSun,roundFont,1,false);
        if(rig!=Rig.Fight)return;
        bool running=Time.time<runUntil;
        Pull(running?"It runs  ·  let go and lean "+(runSide>0?"left":"right"):"Hold LMB to reel   "+Max(0,CeilToInt(reach-2.6f))+" m",tension,tension>.86f?cBerry:tension<.12f?cSky:cLeaf,.12f,.86f);
        int held=Anchor();if(held>=0)Txt(520,632,400,24,CrewName(held)+" is holding your belt",16,cCream,roundFont,1,false);
    }

    // ---------- the detector ----------
    float signal,beepAt;readonly List<Transform> holes=new();int holesDay=-1,holesMask;
    int SpotNear(float range){
        for(int i=0;i<Spots;i++)if(!state.Dug(i)&&Distance(DigSpot(state.day,i))<range)return i;
        return -1;
    }
    void DetectorTick(){
        signal=0;
        if(tool!=7||selfDown||Driving||page!=""||Busy)return;
        float best=99;Vector3 to=default;
        for(int i=0;i<Spots;i++){if(state.Dug(i))continue;var s=DigSpot(state.day,i);float d=Distance(s);if(d<best){best=d;to=s-pos;}}
        if(best>17)return;
        // The coil only hears what it points at, so sweeping the view narrows it down.
        to.y=0;float facing=best<1.6f?1:Clamp01(.35f+.65f*Vector3.Dot(to.normalized,Quaternion.Euler(0,yaw,0)*Vector3.forward));
        signal=Clamp01((1-(best-1.1f)/16)*facing);
        if(Time.time<beepAt)return;
        beepAt=Time.time+Lerp(1.25f,.075f,Pow(signal,1.6f));PlayAt("beep",pos+cam.transform.forward,.32f+.2f*signal,.8f+signal*.75f);
    }
    void HoleTick(){
        int mask=state.dugDay==state.day?state.dugMask:0;
        if(holesDay==state.day&&holesMask==mask)return;
        holesDay=state.day;holesMask=mask;
        foreach(var h in holes)if(h)Destroy(h.gameObject);holes.Clear();
        for(int i=0;i<Spots;i++)if((mask&(1<<i))!=0)holes.Add(city.HoleModel(DigSpot(state.day,i)));
    }
    // Host. One roll, five endings.
    string Dig(int id,Vector3 actor,int lost){
        if(id<0||id>=Spots||!state.Has(7)||state.Dug(id))return "Nothing left here";
        var at=DigSpot(state.day,id);if((at-actor).sqrMagnitude>16)return "Get closer";
        if(state.dugDay!=state.day){state.dugDay=state.day;state.dugMask=0;}
        state.dugMask|=1<<id;state.digs++;
        bool wild=id>=12;float r=Random.value;
        if(!wild&&r<.13f){
            Share(new Packet{op="geyser",point=at});
            foreach(var b in Bodies(at,2.8f).Append((ownId,pos+Vector3.up)).ToArray())if((b.Item2-at).sqrMagnitude<11)Strike(b.Item1,Vector3.up*9.5f+Vector3.ProjectOnPlane(b.Item2-at,Vector3.up).normalized*2.6f,3.2f,0);
            return "That was the water main";
        }
        if(r<.33f)return new[]{"Eleven bottle caps","A very old sandwich tin. Empty, luckily.","Half a horseshoe","Somebody's house key"}[Random.Range(0,4)];
        if(r<(wild?.55f:.72f)){int cash=Random.Range(7,wild?41:25)*5;cash=Max(5,cash-lost*10);state.Earn(cash,"Dug up coins");return "Sold   /   +"+Goods.Cash(cash)+"   /   Old coins";}
        if(r<(wild?.7f:.89f)&&state.BagCount<state.Capacity){
            var f=new Find{id=++state.seq,kind=new[]{2,3,6,10,14}[Random.Range(0,5)],bag=true,wear=Max(12,Random.Range(30,75)-lost*8)};state.finds.Add(f);return "Dug up   /   "+f.Name;}
        int jar=Random.Range(wild?10:6,wild?22:15)*50;state.Earn(jar,"Buried cash jar");return "Sold   /   +"+Goods.Cash(jar)+"   /   A jar of cash. Do not ask.";
    }
    float geyserUntil;Vector3 geyserAt;
    void Geyser(Vector3 at){geyserAt=at;geyserUntil=Time.time+5;PlayAt("splash",at,1,.7f);PlayAt("crash_soft",at,.6f);shake=Max(shake,Distance(at)<12?.8f:0);}
    void GeyserTick(float dt){
        if(Time.time>geyserUntil)return;
        float k=Clamp01((geyserUntil-Time.time)/1.5f);
        Fx.Jet(geyserAt,Mathf.Sqrt(k),Mathf.CeilToInt(dt*150));
        if(Random.value<dt*3)PlayAt("water",geyserAt,.7f,.8f);
    }
}
