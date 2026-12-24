using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Scenery;
using static TownState;
using static UnityEngine.Mathf;

// Things people do for no reason: the antics wheel on K, how the street takes it, the big high five and the pigeons.
// Each antic is one event. Every machine works out the same faces from it, only money goes through the host.
public partial class TownState {
    public const int AnticTipCap=8;                 // dollars a day for the whole crew
    public int anticTips;                           // earned with the kazoo since midnight
    public static readonly Vector3[] PigeonPlazas={new Vector3(40,.141f,84),new Vector3(-120,.141f,-20),new Vector3(120,.141f,-148),new Vector3(-200,.141f,212)};
    // Called by the host once the solo and the audience have been checked.
    public int AnticTip(int heard){
        int n=Mathf.Min(AnticTipCap-anticTips,2+Mathf.Clamp((heard-3)/2,0,2));
        if(heard<3||n<=0)return 0;
        anticTips+=n;Earn(n,"Kazoo tips");return n;
    }
    partial void AnticEnsure(){anticTips=Mathf.Clamp(anticTips,0,AnticTipCap);}
    partial void AnticMidnight(){anticTips=0;}
}
public sealed partial class Resident {
    // The crowd picks a motion for everybody each frame. This lays another one over it, at its own age in seconds.
    public void Mime(Motion m,float age){if(Down||rig==null)return;action=m;rate=1;phase=age;blend=Clamp01(age*4.75f);}
    public Vector3 Mouth=>transform.TransformPoint(V(0,0,.21f))+Vector3.up*(rig[6].position.y-transform.position.y+.075f);
    public Vector3 HeadTop=>rig[6].position+Vector3.up*.4f*transform.lossyScale.y;
}
public sealed class PigeonFlock {
    public Vector3 home,from;
    public Transform root;public Transform[] birds,left,right;
    public Vector3[] at,leave;
    public float upAt=-99,gone;
    public bool Up=>Time.time<upAt+gone;
}
public partial class Scenery {
    public readonly List<PigeonFlock> flocks=new();
    partial void AnticSites(){
        flocks.Clear();
        Mesh Take(string name,System.Action shape){
            var t=Group(name,Vector3.zero);m.Begin(t,townMat);shape();m.Reset();m.Finish();
            var mesh=t.GetComponent<MeshFilter>().sharedMesh;t.gameObject.SetActive(false);Object.Destroy(t.gameObject);return mesh;
        }
        void Bird(string coat,string bar,string neck){
            m.Place(0,.125f,0,0,72);
            m.Ring(V(0,-.1f,0),.09f,.028f,.064f,coat,7);m.Ring(V(0,-.01f,0),.07f,.064f,.056f,coat,7);m.Ring(V(0,.06f,0),.055f,.056f,.02f,neck,7);
            m.Place(0,.215f,.085f);
            m.Ring(V(0,-.045f,0),.045f,.026f,.036f,neck,7);m.Ring(Vector3.zero,.034f,.036f,.008f,coat,7);
            m.Block(0,.002f,.046f,.013f,.013f,.034f,"3a3540");
            for(int s=-1;s<=1;s+=2)m.Block(s*.032f,.008f,.012f,.008f,.012f,.012f,"e8762b");
            m.Place(0,.095f,-.155f,0,-10);m.Block(0,0,0,.055f,.012f,.13f,bar);
            for(int s=-1;s<=1;s+=2){
                m.Place(s*.056f,.14f,-.025f,s*-4,-16);m.Block(0,0,0,.014f,.066f,.15f,coat);m.Block(s*.002f,-.004f,-.03f,.015f,.06f,.022f,bar);
                m.Reset();m.Rod(V(s*.022f,0,.012f),V(s*.022f,.08f,0),.005f,"d9685c");m.Block(s*.022f,.004f,.022f,.024f,.007f,.036f,"d9685c");
            }
        }
        Mesh grey=Take("Pigeon",()=>Bird("8f99a3","4b525c","4c6f6c")),pale=Take("Pale pigeon",()=>Bird("d6d2c8","8a7f76","b7ab9c"));
        var wing=new Mesh[2];
        for(int i=0;i<2;i++){int s=i*2-1;wing[i]=Take("Pigeon wing",()=>{m.Block(s*.1f,0,-.01f,.2f,.011f,.12f,"a4adb5");m.Block(s*.13f,.001f,-.045f,.16f,.011f,.022f,"4b525c");m.Block(s*.245f,0,-.018f,.1f,.009f,.085f,"6b747d");});}
        Transform Part(Transform p,string name,Mesh mesh,Vector3 at,bool shade){
            var t=Group(name,at,0,p);t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            var r=t.gameObject.AddComponent<MeshRenderer>();r.sharedMaterial=townMat;if(!shade)r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;return t;
        }
        for(int f=0;f<PigeonPlazas.Length;f++){
            int n=6+f%2;
            var q=new PigeonFlock{home=PigeonPlazas[f],root=Group("Pigeons",Vector3.zero),birds=new Transform[n],left=new Transform[n],right=new Transform[n],at=new Vector3[n],leave=new Vector3[n]};
            for(int b=0;b<n;b++){
                var t=q.birds[b]=Part(q.root,"Pigeon",(b+f)%4==2?pale:grey,q.home,true);t.localScale=Vector3.one*(1.2f+.05f*(b%3));q.at[b]=q.home;
                q.left[b]=Part(t,"Wing",wing[0],V(-.05f,.155f,0),false);q.right[b]=Part(t,"Wing",wing[1],V(.05f,.155f,0),false);
                q.left[b].gameObject.SetActive(false);q.right[b].gameObject.SetActive(false);
            }
            q.root.gameObject.SetActive(false);flocks.Add(q);
        }
    }
    // Held between the teeth. The mouthpiece is the origin, forward is away from the face.
    public Transform AnticProp(int kind){
        var t=Group(kind==0?"Kazoo":"Party horn",Vector3.zero);
        if(kind==0){
            Limb(t,V(0,0,-.02f),V(0,0,.115f),.021f,"d8573a",.8f);Limb(t,V(0,.006f,.05f),V(0,.036f,.05f),.013f,"e8c04a",1);
        }else{
            Limb(t,V(0,0,-.02f),V(0,0,.05f),.012f,"f2efe4",1.35f);
            var paper=Group("Paper",V(0,0,.05f),0,t);
            for(int i=0;i<6;i++)Box(paper,0,0,.035f+i*.07f,.034f,.026f,.07f,i%2==0?"d8443c":"f0c04a");
            Limb(paper,V(-.03f,0,.44f),V(.03f,0,.44f),.026f,"4a8fc0",1);
        }
        return t;
    }
    public Transform Splat(){
        var t=Group("Splat",Vector3.zero);
        Oval(t,Vector3.zero,V(.075f,.022f,.07f),"f3f1ea");Oval(t,V(.045f,-.012f,.05f),V(.03f,.014f,.045f),"f3f1ea");Oval(t,V(-.02f,.014f,-.01f),V(.022f,.013f,.022f),"5c5a55");return t;
    }
}

public partial class Harbor {
    // sound, volume, seconds it takes, rest afterwards, how far people care, how far pigeons care, when the best part is
    static readonly (string name,string clip,float volume,float length,float rest,float radius,float scare,float peak)[] AnticList={
        ("Kazoo solo","kazoo",.9f,3.2f,4,11,8,3.2f),("Burp","burp",.95f,1,1.5f,5.5f,5,.6f),("Raspberry","raspberry",.95f,1.1f,1.5f,5.5f,6,.7f),("Finger snap","finger_snap",.9f,.8f,.6f,4,0,.45f),
        ("Party horn","party_horn",1,1.5f,2.5f,11,12,.9f),("Fake sneeze","sneeze",1,1.6f,2,7,8,1.2f),("Slow clap","",1,2.7f,2.5f,8,4,2.4f),("Dramatic faint","inhale",.9f,1,5,10,4,1.9f)};
    const float SoloLength=3.2f;

    // ---------- the wheel ----------
    bool wheelOpen;float wheelSince,wheelYaw,wheelPitch;int wheelPick=-1,wheelFrame,lastAntic;Vector2 wheelAim;
    float anticBusy;readonly float[] anticReady=new float[8];
    void OpenWheel(){wheelOpen=true;wheelSince=Time.time;wheelYaw=yaw;wheelPitch=pitch;wheelPick=-1;wheelAim=Vector2.zero;wheelFrame=Time.frameCount;}
    partial void AnticKeys(ref bool taken){
        if(Input.GetKeyDown(KeyCode.K))OpenWheel();
        if(!wheelOpen)return;
        taken=true;prompt=aimLabel=null;
        int number=-1;for(int i=0;i<8;i++)if(Input.GetKeyDown(KeyCode.Alpha1+i))number=i;
        WheelTick(new Vector2(Input.GetAxisRaw("Mouse X"),Input.GetAxisRaw("Mouse Y")),number,Input.GetKey(KeyCode.K));
    }
    // The player has already turned with the mouse this frame. Put the view back, the mouse belongs to the wheel now.
    void WheelTick(Vector2 mouse,int number,bool holding){
        wheelFrame=Time.frameCount;
        yaw=wheelYaw;pitch=wheelPitch;Look();
        wheelAim=Vector2.ClampMagnitude(wheelAim+mouse,5);
        if(mouse.sqrMagnitude>.0025f&&wheelAim.magnitude>1.6f)Point(RoundToInt(Repeat(Atan2(wheelAim.x,wheelAim.y)*Rad2Deg,360)/45)%8);
        if(number>=0)Point(number);
        if(holding)return;
        wheelOpen=false;
        // A tap repeats the last one. Holding without choosing means having thought better of it.
        int k=wheelPick>=0?wheelPick:Time.time-wheelSince<.25f?lastAntic:-1;
        if(k>=0)DoAntic(k);
        void Point(int i){if(i==wheelPick)return;wheelPick=i;PlayUi("click",.35f);}
    }
    bool DoAntic(int k){
        if(k<0||k>=AnticList.Length||selfDown||Driving||!inGame)return false;
        if((Hauling!=null||carrying>=0)&&k!=1&&k!=2&&k!=5){Toast("Not with your hands full");return false;}
        if(Time.time<anticBusy||Time.time<anticReady[k])return false;
        lastAntic=k;act=0;anticBusy=Time.time+AnticList[k].length+.15f;anticReady[k]=anticBusy+AnticList[k].rest;
        Share(new Packet{op="antic-do",tool=k,point=pos});
        if(k==0){soloEnds=Time.time+SoloLength;soloAt=pos;}
        if(k==7)faintAt=Time.time+.95f;
        return true;
    }

    // ---------- what everybody sees ----------
    sealed class Turn{public int who,kind,beat;public float from;public Transform prop;public bool burst;}
    readonly List<Turn> antics=new();
    readonly Dictionary<int,float> anticFrom=new();
    readonly Dictionary<int,(float at,Vector3 place)> solos=new();   // host: who has started playing, and where
    float soloEnds,faintAt;Vector3 soloAt;int anticSerial;
    Vector3 AnticPos(int id){
        if(id!=ownId&&dolls.TryGetValue(id,out var d)&&d)return d.transform.position;
        return CrewPos(id);
    }
    partial void AnticEvent(Packet e){
        switch(e.op){
            case "antic-do":StartAntic(e);break;
            case "antic-five":if(e.id==0)BigFive(e);break;                 // only ever announced by the host
            case "antic-coo":if(e.rot>=0&&e.rot<city.flocks.Count)Scatter(e.rot,e.point);break;
            case "antic-splat":Splatter(e.id);break;
            case "antic-tip":
                if(e.id!=0)break;
                PlayAt("coin_drop",AnticPos(e.rot),.8f);Later(.18f,"coin",AnticPos(e.rot),.5f);break;
        }
    }
    void StartAntic(Packet e){
        int k=e.tool;
        if(k<0||k>=AnticList.Length||Seated(e.id))return;
        // Whoever sends faster than hands can move is not heard.
        if(e.id!=ownId&&anticFrom.TryGetValue(e.id,out float last)&&Time.time-last<.7f)return;
        anticFrom[e.id]=Time.time;
        var at=AnticPos(e.id);if(at.x>9000)return;
        for(int i=antics.Count-1;i>=0;i--)if(antics[i].who==e.id)StopAntic(i);
        var a=new Turn{who=e.id,kind=k,from=Time.time};
        if(k==0||k==4){a.prop=city.AnticProp(k);a.prop.gameObject.SetActive(false);}
        antics.Add(a);
        if(!client){if(k==0)solos[e.id]=(Time.time,at);else solos.Remove(e.id);}
        var mouth=at+Vector3.up*1.55f;var item=AnticList[k];
        if(item.clip!="")PlayAt(item.clip,mouth,item.volume);
        if(k==0)Later(1.45f,"kazoo",mouth,item.volume);               // two remarks, the longest lasts 1.45 s
        if(k==6)for(int i=0;i<4;i++)Later(.35f+.65f*i,"clap",at+Vector3.up*1.2f,.9f);
        anticSerial++;
        React(k,at,e.id);
        if(item.scare>0)for(int f=0;f<city.flocks.Count;f++)if((city.flocks[f].home-at).sqrMagnitude<item.scare*item.scare)Scatter(f,at);
    }
    void StopAntic(int i){
        var a=antics[i];antics.RemoveAt(i);
        if(a.prop)Destroy(a.prop.gameObject);
        var r=a.who==ownId?self:Avatar(a.who);
        if(r&&!r.Down&&!Seated(a.who)){r.LetGoAll();r.Lean(0);r.Raise(Vector3.zero,0);}
    }
    void PerformTick(){
        for(int i=antics.Count-1;i>=0;i--){
            var a=antics[i];float t=Time.time-a.from;
            bool mine=a.who==ownId;var r=mine?self:Avatar(a.who);
            bool visible=r&&r.gameObject.activeInHierarchy&&!r.Down&&!Seated(a.who);
            if(t>AnticList[a.kind].length||Seated(a.who)||(mine?selfDown:!r||r.Down)){StopAntic(i);continue;}
            var mouth=visible?r.Mouth:mine?cam.transform.position+cam.transform.forward*.3f-cam.transform.up*.085f:AnticPos(a.who)+Vector3.up*1.6f;
            var ahead=visible?r.transform.forward:mine?cam.transform.forward:Vector3.forward;
            if(visible)AnticPose(r,a.kind,t);
            if(a.prop){
                a.prop.gameObject.SetActive(visible||mine&&!third);
                a.prop.SetPositionAndRotation(mouth,Quaternion.LookRotation(ahead)*Quaternion.Euler(a.kind==0?16+4*Sin(t*21):4,0,0));
                a.prop.localScale=Vector3.one*(visible?1.25f:.75f);
                if(a.kind==4){float roll=SmoothStep(0,1,t/.16f)*(1-SmoothStep(0,1,(t-1)/.35f));a.prop.GetChild(1).localScale=V(1,1,Max(.03f,roll));}
            }
            // Loose bits, once per beat of the antic.
            if(a.kind==0&&t>a.beat*.4f+.2f){a.beat++;Fx.Chips(mouth+ahead*.15f,Vector3.up,a.beat%2==0?"ffd84a":"7cc4ef",1);}
            if(!a.burst&&t>AnticList[a.kind].peak-.35f){
                a.burst=true;
                if(a.kind==4)foreach(string c in new[]{"ffd84a","e8577a","4fa4f6"})Fx.Chips(mouth+ahead*.5f,Vector3.up,c,4);
                if(a.kind==5){Fx.Splash(mouth+ahead*.15f,5);Spray(AnticPos(a.who),ahead,a.who);if(mine){tip_.v+=170;shake=Max(shake,.4f);}}
                if(a.kind==1&&mine)tip_.v-=70;
            }
        }
        if(faintAt>0&&Time.time>=faintAt){
            faintAt=0;
            if(!selfDown&&!Driving)Topple(ownId,Quaternion.Euler(0,yaw,0)*V(.3f,.7f,-1.5f),2.3f);
        }
    }
    void AnticPose(Resident r,int kind,float t){
        var q=r.transform;float s=q.lossyScale.y;
        Vector3 f=q.forward,x=q.right,u=Vector3.up,head=r.Crown+u*.2f*s,chest=r.Joint(4).position;
        switch(kind){
            case 0:r.Hold(1,r.Mouth+f*.12f*s);r.Hold(0,r.Mouth+f*.2f*s-u*.04f*s);r.Lean(9*Sin(t*7.5f));break;
            case 1:r.Hold(0,chest+f*.24f*s-u*.22f*s);r.Hold(1,chest+f*.26f*s+u*.03f*Sin(t*24)*s);r.Lean(t<.3f?-40*t:Lerp(20,0,(t-.3f)/.6f));break;
            case 2:for(int i=0;i<2;i++)r.Hold(i,head+x*((i*2-1)*(.27f+.03f*Sin(t*31))*s)+u*(.05f*Sin(t*27+i*2))*s+f*.06f*s);r.Lean(20+5*Sin(t*22));break;
            case 3:r.Hold(1,chest+f*(.42f+.08f*Clamp01((t-.12f)*12))*s+x*.2f*s+u*(.25f-.1f*Clamp01((t-.12f)*12))*s);break;
            case 4:r.Hold(1,r.Mouth+f*.1f*s);r.Lean(t<1?-13:0);break;
            case 5:r.Hold(1,r.Mouth+f*.13f*s);r.Lean(t<.82f?-13*Repeat(t,.41f)/.41f-(t>.41f?8:0):Lerp(38,0,(t-.92f)/.6f));break;
            case 6:{float beat=Repeat(t-.35f,.65f)/.65f,gap=t<.35f?.3f:.03f+.3f*Sin(PI*beat);for(int i=0;i<2;i++)r.Hold(i,chest+f*.36f*s+x*((i*2-1)*gap*s));r.Lean(3);break;}
            default:r.Hold(1,head+f*.17f*s+u*.07f*s);r.Hold(0,chest-x*.45f*s+u*.1f*s);r.Lean(-14*SmoothStep(0,1,t/.8f)+4*Sin(t*9));break;
        }
    }
    // Standing in front of a sneeze is a choice people regret.
    void Spray(Vector3 at,Vector3 ahead,int from){
        for(int i=0;i<city.people.Count;i++){
            var t=city.people[i];var d=t.position-at;d.y=0;
            if(!t.gameObject.activeSelf||d.sqrMagnitude>5||Vector3.Dot(d.normalized,ahead)<.4f)continue;
            var a=t.GetComponent<Resident>();if(!a.Down)a.Nudge(d.sqrMagnitude>.01f?d:ahead,.9f);
        }
    }

    // ---------- the street ----------
    enum Mood{Stare,Laugh,Applaud,Leave,No,Dance}
    sealed class Reply{public int code,who;public Resident a;public Mood mood;public float from,peak,until,face;public string line;public bool seated,began;}
    readonly List<Reply> replies=new();
    readonly Dictionary<int,(int n,float at)> fedUp=new();           // how often somebody has watched lately
    static readonly HashSet<string> fans=new(){"drunk","stoner","busker","dog","tourist","romantic","gym","gambler","gossip"},sour=new(){"boss","excop","night","bored","granny","nut"};
    static readonly string[][] nice={
        new[]{"Play the sad one.","I know this one. I think.","Second verse. Go on.","That's my ringtone."},
        new[]{"That had a beginning and an end.","Eight out of ten.","From the stomach. Respect."},
        new[]{"Right back at you.","Haven't had one of those since school.","Good tone. Wet, but good."},
        new[]{"Yes? What?","Keep that going.","I like where this is headed."},
        new[]{"Whose birthday is it?","Happy whatever it is.","Is there cake?"},
        new[]{"Bless you.","Bless you. Twice, to be safe.","Bless you. Mind the shoes."},
        new[]{"I don't know why, but yes.","What are we clapping for?","About time somebody did."},
        new[]{"Do the falling part again.","Nine for the landing.","I'd cast you."},
        new[]{"That's good luck, they say.","You've got something. There.","They always pick one."}};
    static readonly string[][] cold={
        new[]{"Is there a volume on that?","My dog does that one better.","You practiced that?"},
        new[]{"Excuse you.","I know what you had for lunch.","In front of people."},
        new[]{"How old are you?","I felt that.","Your mother would be proud."},
        new[]{"I'm not a waiter.","Don't snap at me.","That works on dogs."},
        new[]{"Some of us work nights.","There had better be cake.","Nobody told me there was a party."},
        new[]{"I'm going to stand over here now.","That was fake. I'd know.","Sleeve. Use a sleeve."},
        new[]{"Was that about me?","Very funny.","I'll remember that."},
        new[]{"They get up again. Watch.","Step around, please.","Third one this week."},
        new[]{"Don't touch your hair.","I'd wear a hat.","Glad I'm over here."}};
    static readonly string[] enough={"All right. Once was funny.","I'm going the other way.","I've seen the show.","And that's enough of that."};
    static bool Sees(Vector3 eye,Resident a){
        return !Physics.Linecast(eye,a.transform.position+Vector3.up*1.4f,out var hit,Solid,QueryTriggerInteraction.Ignore)||hit.collider is CharacterController||hit.collider.GetComponentInParent<Resident>();
    }
    // Every machine gets the same answer: no dice, only who they are, what it was and how often they have seen it.
    void React(int kind,Vector3 at,int who){
        float radius=kind==8?7:AnticList[kind].radius,peak=kind==8?1.2f:AnticList[kind].peak;
        var near=new List<(float d,int code,Resident a)>();
        void Add(Resident a,int code){
            if(!a||!a.gameObject.activeInHierarchy||!a.enabled||a.Down||a==city.speaking)return;
            float d=(a.transform.position-at).magnitude;
            if(d>radius||fedUp.TryGetValue(code,out var f)&&Time.time<f.at+9||replies.Exists(r=>r.a==a)||!Sees(at+Vector3.up*1.6f,a))return;
            near.Add((d,code,a));
        }
        for(int i=0;i<city.people.Count;i++)Add(city.people[i].GetComponent<Resident>(),1000+i);
        for(int i=0;i<city.StaffCount;i++)Add(city.Staff(i),600+i);
        near.Sort((p,q)=>p.d.CompareTo(q.d));
        int said=0,claps=0;
        for(int i=0;i<near.Count&&i<(kind==3?2:4);i++){
            var (_,code,a)=near[i];
            fedUp.TryGetValue(code,out var seen);
            int n=Time.time-seen.at>240?1:seen.n+1;
            string trait=PersonaOf(code).trait;int roll=People.Mix(code,kind*31+n,60);
            bool like=fans.Contains(trait)||!sour.Contains(trait)&&roll%2==0,seated=a.action==Motion.Sit||a.action==Motion.SitTalk,walker=code>=1000;
            bool groove=trait=="busker"||trait=="drunk"||trait=="stoner";
            var mood=n>3?walker?Mood.Leave:Mood.No:!like?walker&&roll%3==0?Mood.Leave:roll%3==1?Mood.Stare:Mood.No:
                kind==0?groove?Mood.Dance:Mood.Applaud:kind==3?groove?Mood.Dance:Mood.Stare:kind==4?roll%4<2?Mood.Applaud:Mood.Laugh:kind==6||kind==7?Mood.Applaud:Mood.Laugh;
            // The first one always has the manners.
            string line=n>3?enough[roll%enough.Length]:kind==5&&said==0?nice[5][roll%3]:like?nice[kind][roll%nice[kind].Length]:cold[kind][roll%cold[kind].Length];
            fedUp[code]=(n,Time.time+(n>3?90:0));
            if(mood==Mood.Applaud)claps++;
            float late=.25f+i*.22f,stay=peak+late+(mood==Mood.Leave?.9f:2.4f+roll%5*.15f);
            replies.Add(new Reply{code=code,who=who,a=a,mood=mood,from=Time.time+late,peak=Time.time+peak+late,until=Time.time+stay,face=a.transform.eulerAngles.y,seated=seated,line=said<2?line:null});
            if(walker)city.Hail(code-1000,stay);
            said++;
        }
        if(claps>1)Later(peak+.35f,"applause",near[0].a.transform.position+Vector3.up*1.3f,.7f);
    }
    void ReplyTick(float dt){
        for(int i=replies.Count-1;i>=0;i--){
            var r=replies[i];var a=r.a;
            bool gone=!a||!a.gameObject.activeInHierarchy||a.Down||a==city.speaking;
            if(gone||Time.time>r.until){
                if(a&&!a.Down){a.LetGoAll();a.Lean(0);}
                if(!gone&&r.mood==Mood.Leave)city.Panic(a.transform.position,.25f);      // just this one, and quickly
                replies.RemoveAt(i);continue;
            }
            float t=Time.time-r.from,late=Time.time-r.peak;
            if(t<0)continue;
            var to=AnticPos(r.who)-a.transform.position;to.y=0;
            if(!r.seated&&to.sqrMagnitude>.04f&&to.sqrMagnitude<900){
                r.face=MoveTowardsAngle(r.face,Atan2(to.x,to.z)*Rad2Deg,dt*250);
                a.transform.rotation=Quaternion.Euler(0,r.face,0);
            }
            if(late<0){if(!r.seated)a.Mime(Motion.Idle,t);continue;}
            if(!r.began){
                r.began=true;var at=a.transform.position+Vector3.up*1.6f;
                if(r.line!=null)Bark(r.code,r.line,2.6f,true);
                if(r.mood==Mood.Laugh)PlayAt("giggle",at,.7f,.88f+r.code%7*.05f);
                if(r.mood==Mood.Applaud)for(int k=0;k<3;k++)Later(.1f+.3f*k,"clap",at,.35f);
            }
            float s=a.transform.lossyScale.y;Vector3 f=a.transform.forward,x=a.transform.right,chest=a.Joint(4).position;
            switch(r.mood){
                case Mood.Laugh:
                    if(!r.seated)a.Mime(Motion.Talk,late);
                    for(int k=0;k<2;k++)a.Hold(k,chest+f*.22f*s-Vector3.up*.24f*s+x*((k*2-1)*.07f*s));a.Lean(15+9*Sin(late*17));break;
                case Mood.Applaud:
                    if(!r.seated)a.Mime(Motion.Idle,t);
                    for(int k=0;k<2;k++)a.Hold(k,chest+f*.34f*s+x*((k*2-1)*(.03f+.13f*Abs(Sin(late*10.5f+r.code)))*s));break;
                case Mood.No:if(!r.seated)a.Mime(Motion.No,late);break;
                case Mood.Dance:if(!r.seated)a.Mime(Motion.Dance,late);break;
                default:if(!r.seated)a.Mime(Motion.Idle,t);break;
            }
        }
    }

    // ---------- tips ----------
    // The host sees walkers near itself only. Behind the horizon it counts the posted people and believes
    // a guest about three passers-by at most. The day's cap is the real limit.
    int Audience(Vector3 at,int claimed){
        int n=0;var eye=at+Vector3.up*1.6f;const float ear=11;
        for(int i=0;i<city.StaffCount;i++){var a=city.Staff(i);if(a&&!a.Down&&(a.transform.position-at).sqrMagnitude<ear*ear&&Sees(eye,a))n++;}
        if((at-pos).sqrMagnitude>70*70)return n+Clamp(claimed,0,3);
        for(int i=0;i<city.people.Count;i++){
            var t=city.people[i];if(!t.gameObject.activeSelf||(t.position-at).sqrMagnitude>ear*ear)continue;
            var a=t.GetComponent<Resident>();if(!a.Down&&Sees(eye,a))n++;
        }
        return n;
    }
    partial void AnticAsk(string op,int id,Vector3 actor,Vector3 at,int who,ref string msg){
        if(op!="antic-tip")return;
        msg="";
        if(!solos.TryGetValue(who,out var solo)||Time.time-solo.at<SoloLength-.5f)return;
        solos.Remove(who);
        if(Time.time-solo.at>SoloLength+4||(actor-solo.place).sqrMagnitude>25)return;
        int n=state.AnticTip(Audience(actor,id));
        if(n<=0)return;
        Share(new Packet{op="antic-tip",rot=who,tool=n});
        msg="Tips   /   +"+Goods.Cash(n);
    }
    void SoloTick(){
        if(soloEnds<=0)return;
        if(selfDown||Driving||(pos-soloAt).sqrMagnitude>9){soloEnds=0;return;}      // half a solo is no solo
        if(Time.time<soloEnds)return;
        soloEnds=0;
        int heard=Audience(pos,0);
        if(heard>=3&&state.anticTips<AnticTipCap)Request("antic-tip",heard,pos);
    }

    // ---------- the big high five ----------
    sealed class Palm{public Vector3 at;public float speed,ranAt=-9,upAt=-9;public int act;public bool known;}
    readonly Dictionary<int,Palm> palms=new();
    readonly List<int> crewIds=new();
    float fiveReady;int bigFives;
    // The host is the only one who sees every hand, so it alone calls it.
    void PalmTick(float dt){
        if(client||dt<=0)return;
        crewIds.Clear();crewIds.Add(ownId);
        foreach(var p in peers)if(p.ready)crewIds.Add(p.id);
        if(testing)foreach(int id in dolls.Keys)crewIds.Add(id);
        if(crewIds.Count<2){if(palms.Count>0)palms.Clear();return;}
        foreach(int id in crewIds){
            if(!palms.TryGetValue(id,out var h))palms[id]=h=new Palm();
            // Avatars glide between packets, the raw positions jump and would pass for running.
            var body_=id==ownId?null:Avatar(id);var at=body_?body_.transform.position:AnticPos(id);var step=at-h.at;step.y=0;
            float v=id==ownId?new Vector2(walkVelocity.x,walkVelocity.z).magnitude:h.known&&step.sqrMagnitude<9?step.magnitude/dt:0;
            h.speed=id==ownId?v:Lerp(h.speed,v,1-Exp(-dt*8));h.at=at;h.known=true;
            if(h.speed>5.3f)h.ranAt=Time.time;
            int now=id!=ownId&&dolls.ContainsKey(id)?guestActs.TryGetValue(id,out int g)?g:0:Doing(id);
            if(now==5&&h.act!=5)h.upAt=Time.time;
            h.act=now;
        }
        if(Time.time<fiveReady)return;
        for(int i=0;i<crewIds.Count;i++)for(int j=i+1;j<crewIds.Count;j++){
            var a=palms[crewIds[i]];var b=palms[crewIds[j]];
            if(a.act!=5||b.act!=5||Time.time-Min(a.upAt,b.upAt)>3.4f||(a.at-b.at).sqrMagnitude>2.7f*2.7f||Fallen(crewIds[i])||Fallen(crewIds[j]))continue;
            bool ran=Time.time-Max(a.ranAt,b.ranAt)<.6f;
            fiveReady=Time.time+1.2f;a.upAt=b.upAt=-9;
            Share(new Packet{op="antic-five",rot=crewIds[i],tool=crewIds[j],act=ran?1:0,point=(a.at+b.at)*.5f+Vector3.up*1.6f});
            if(ran){
                var d=b.at-a.at;d.y=0;d=d.sqrMagnitude>.01f?d.normalized:Quaternion.Euler(0,yaw,0)*Vector3.forward;
                Topple(crewIds[i],d*-3.6f+Vector3.up*2.3f,1.8f);Topple(crewIds[j],d*3.6f+Vector3.up*2.3f,1.8f);
            }
            return;
        }
    }
    bool Fallen(int id){if(id==ownId)return selfDown||Driving;var a=Avatar(id);return !a||a.Down||Seated(id);}
    void BigFive(Packet e){
        bigFives++;
        PlayAt("clap_big",e.point,1);Fx.Stars(e.point);Fx.Stars(e.point);Fx.Sparks(e.point,Vector3.up,18);
        foreach(int id in new[]{e.rot,e.tool})if(id!=ownId&&Avatar(id) is {} pal&&!pal.Down)pal.Nudge(Vector3.up,.8f);
        if(e.rot!=ownId&&e.tool!=ownId)return;
        act=0;actUntil=0;shake=Max(shake,.6f);tip_.v+=60;Boost(12);PlayUi("success",.5f);
        Toast(e.act==0?"High five   /   You both walk faster for a while":"High five at full speed   /   Worth it");
    }

    // ---------- pigeons ----------
    float hornSeen,shotSeen,splatAt,splatReady;bool splatSure;
    // Where a bird wants to stand. Same clock, same place on every machine.
    static Vector3 BirdSpot(PigeonFlock q,int f,int b,float clock){
        int seed=f*20+b;float beat=5.5f+People.Mix(seed,1,400)*.01f;int k=FloorToInt(clock/beat+People.Mix(seed,2,100)*.01f);
        float a=(b+People.Mix(seed,k,100)*.01f)*2*PI/q.birds.Length,r=.35f+1.5f*People.Mix(seed+500,k,100)*.01f;
        return q.home+V(Cos(a)*r,0,Sin(a)*r);
    }
    bool Scatter(int f,Vector3 from){
        var q=city.flocks[f];if(q.Up)return false;
        q.upAt=Time.time;q.gone=17+People.Mix(f,anticSerial,60)*.1f;q.from=from;
        float clock=state.Now*HourLength;
        for(int b=0;b<q.birds.Length;b++)q.leave[b]=q.root.gameObject.activeSelf?q.at[b]:BirdSpot(q,f,b,clock);
        PlayAt("pigeon_wings",q.home+Vector3.up,.9f);Later(.35f,"pigeon_wings",q.home+Vector3.up*3,.5f);Later(q.gone,"pigeon_coo",q.home,.6f);
        if(!Driving&&!selfDown&&Distance(q.home)<9&&Time.time>splatReady&&(splatSure||!testing&&Random.value<.12f)){splatAt=Time.time+1.5f;splatReady=Time.time+420;}
        return true;
    }
    bool JustNow(string kind,ref float seen){
        if(!lastReact.TryGetValue(kind,out float t)||t<=seen)return false;
        bool fresh=Time.time-t<1;seen=t;return fresh;
    }
    void FlockTick(float dt){
        float clock=state.Now*HourLength;
        bool horn=JustNow("horn",ref hornSeen),shot=JustNow("shot",ref shotSeen);
        float mine=new Vector2(walkVelocity.x,walkVelocity.z).magnitude;
        for(int f=0;f<city.flocks.Count;f++){
            var q=city.flocks[f];
            if(!q.Up){
                float d=Distance(q.home);
                // Everybody answers for their own feet, and the driver for the truck. Horns and shots reach every machine anyway.
                if(!Driving&&d<3.1f&&(mine>4.6f||selfDown||d<1.3f&&mine>1)||driver==ownId&&Abs(speed)>2&&(state.truck-q.home).sqrMagnitude<30)
                    Share(new Packet{op="antic-coo",rot=f,point=Driving?state.truck:pos-walkVelocity*.4f});
                else if(horn&&(state.truck-q.home).sqrMagnitude<26*26)Scatter(f,state.truck);
                else if(shot&&d<40)Scatter(f,pos);
            }
            bool up=q.Up;float far=up?85:62;
            bool show=(cam.transform.position-q.home).sqrMagnitude<far*far;
            if(q.root.gameObject.activeSelf!=show){
                q.root.gameObject.SetActive(show);
                if(show)for(int b=0;b<q.birds.Length;b++)q.at[b]=BirdSpot(q,f,b,clock);
            }
            if(!show)continue;
            for(int b=0;b<q.birds.Length;b++)BirdTick(q,f,b,clock,up,dt);
        }
        if(splatAt>0&&Time.time>=splatAt){splatAt=0;if(!Driving&&!selfDown)Share(new Packet{op="antic-splat"});}
    }
    void BirdTick(PigeonFlock q,int f,int b,float clock,bool up,float dt){
        var t=q.birds[b];var goal=BirdSpot(q,f,b,clock);
        if(q.left[b].gameObject.activeSelf!=up){q.left[b].gameObject.SetActive(up);q.right[b].gameObject.SetActive(up);}
        if(!up){
            var go=goal-q.at[b];go.y=0;
            if(go.sqrMagnitude>.0016f){
                q.at[b]=Vector3.MoveTowards(q.at[b],goal,dt*.42f);
                // They walk in little jerks, as if remembering something with every step.
                t.SetPositionAndRotation(q.at[b]+go.normalized*(.022f*Sin(Time.time*19+b)),Quaternion.RotateTowards(Quaternion.Euler(0,t.eulerAngles.y,0),Quaternion.LookRotation(go),dt*420));
            }else{
                float peck=Repeat(Time.time*.9f+b*.73f,3.1f);
                t.SetPositionAndRotation(q.at[b],Quaternion.Euler(peck<1.2f?46*Abs(Sin(peck*PI*2.5f)):0,t.eulerAngles.y,0));
            }
            return;
        }
        float age=Max(0,Time.time-q.upAt-b*.045f),end=q.gone-.35f-(q.birds.Length-b)*.12f;
        float lift=Clamp01(age/1.9f);lift=1-(1-lift)*(1-lift);
        float land=SmoothStep(0,1,(age-end+3)/3),air=lift*(1-land);
        if(age<end-3)q.at[b]=goal;
        var away=q.home-q.from;float a=Atan2(away.z,away.x)+(b-q.birds.Length*.5f)*.24f+(f%2==0?.52f:-.52f)*age;
        var orbit=q.home+V(Cos(a)*(7.5f+b*.55f),9.5f+b%3*.8f+1.1f*Sin(age*.8f+b),Sin(a)*(7.5f+b*.55f));
        var ground=age<q.gone*.5f?q.leave[b]:q.at[b];
        var p=Vector3.Lerp(ground,orbit,air);p.y=Lerp(ground.y,orbit.y,Pow(air,.7f));
        var move=p-t.position;
        if(dt>0&&move.sqrMagnitude>1e-5f)t.rotation=Quaternion.Slerp(t.rotation,Quaternion.LookRotation(V(move.x,move.y*.45f,move.z)),1-Exp(-dt*10));
        t.position=p;
        float flap=(age<3||land>0?62:38)*Sin(Time.time*(age<3||land>0?42:27)+b*1.7f)+8;
        q.left[b].localRotation=Quaternion.Euler(0,0,-flap);q.right[b].localRotation=Quaternion.Euler(0,0,flap);
    }

    // ---------- from above ----------
    sealed class Mess{public int who;public float at;public Transform blob;public bool wiped;}
    readonly List<Mess> messes=new();
    const float SplatRest=4.2f,SplatWipe=1.3f;
    void Splatter(int who){
        if(messes.Exists(x=>x.who==who))return;
        var at=AnticPos(who);if(at.x>9000)return;
        messes.Add(new Mess{who=who,at=Time.time});
        PlayAt("splash",at+Vector3.up*1.8f,.35f,1.5f);Fx.Chips(at+Vector3.up*1.95f,Vector3.up,"f3f1ea",6);
        if(who==ownId){shake=Max(shake,.25f);tip_.v+=60;Toast("A pigeon got you. Right on the head");}
        React(8,at,who);
    }
    void SplatTick(){
        for(int i=messes.Count-1;i>=0;i--){
            var x=messes[i];float t=Time.time-x.at;
            var r=x.who==ownId?self:Avatar(x.who);
            bool seen=r&&r.gameObject.activeInHierarchy;
            if(seen&&!x.blob){x.blob=city.Splat();x.blob.SetPositionAndRotation(r.HeadTop,r.transform.rotation);x.blob.localScale=Vector3.one*1.5f;x.blob.SetParent(r.Joint(6),true);}
            bool wiping=t>SplatRest;
            if(wiping&&!x.wiped){x.wiped=true;PlayAt("paper",AnticPos(x.who)+Vector3.up*1.7f,.5f);}
            // Rubs it in thoroughly before any of it comes off.
            if(wiping&&seen&&!r.Down&&!Seated(x.who)){
                r.Hold(1,r.HeadTop+r.transform.right*(.13f*Sin(t*17))+r.transform.forward*(.08f*Cos(t*17)));r.Lean(7*Sin(t*9));
                if(x.blob)x.blob.localScale=Vector3.one*(1.5f*(1-.6f*(t-SplatRest)/SplatWipe));
            }
            if(t<SplatRest+SplatWipe)continue;
            if(x.blob)Destroy(x.blob.gameObject);
            if(r&&!r.Down&&!Seated(x.who)){r.LetGoAll();r.Lean(0);}
            messes.RemoveAt(i);if(x.who==ownId)Toast("Mostly gone");
        }
    }

    // ---------- per frame, screen, leaving ----------
    partial void AnticTick(float dt){
        if(!inGame||state==null)return;
        if(wheelOpen&&(page!=""||Driving||selfDown||Time.frameCount>wheelFrame+3))wheelOpen=false;
        PerformTick();ReplyTick(dt);SoloTick();PalmTick(dt);FlockTick(dt);SplatTick();
    }
    partial void AnticHud(){
        var mess=messes.Count>0?messes.Find(x=>x.who==ownId):null;
        if(mess!=null&&!third&&!Driving&&!selfDown){
            float t=Time.time-mess.at,rub=Clamp01((t-SplatRest)/SplatWipe),x=rub>0?90*Sin(rub*19)+rub*760:0,run=Min(t,SplatRest)*15;
            const string white="f3f1ea";
            Round(540+x,-60,330,96,white,46,.96f);Round(570+x,0,44,58+run,white,22,.96f);Round(668+x,0,58,34+run*.6f,white,26,.96f);Round(790+x,0,34,74+run*1.3f,white,17,.96f);Round(690+x,2,30,14,"5c5a55",7,.8f);
            if(rub>0){Round(600+x,-50,210,120,"d59b78",52);for(int i=0;i<4;i++)Round(612+x+i*48,30,42,76,"d59b78",21);}
        }
        if(!wheelOpen||Time.time-wheelSince<.16f)return;
        float open=SmoothStep(0,1,(Time.time-wheelSince-.16f)*8);
        Round(720-250,405-196,500,392,cNight,196,.32f*open);
        for(int i=0;i<8;i++){
            float a=i*PI/4,cx=720+Sin(a)*262*open,cy=405-Cos(a)*172*open,w=Wd(AnticList[i].name,17)+58,h=42;
            bool on=i==wheelPick,rest=Time.time<Max(anticBusy,anticReady[i]);
            if(on){w+=12;h+=6;}
            Slab(cx-w/2,cy-h/2,w,h,on?cSun:rest?"d8ccb6":cCream,h/2,3.5f,on?7:4,open);
            KeyTag(cx-w/2+9,cy-13,(i+1).ToString(),24,on?cCream:cSun);
            D(cx-w/2+42,cy-h/2-2,w-46,h,AnticList[i].name,17,rest?cMuted:cLine);
        }
        string mid=wheelPick<0?"Pick one":AnticList[wheelPick].name,low=wheelPick<0?"let go to forget it":Time.time<Max(anticBusy,anticReady[wheelPick])?"catch your breath":"let go to do it";
        DOut(560,366,320,44,mid,26,"ffffff");DOut(560,404,320,26,low,14,cSun,1,1.6f);
    }
    partial void AnticClear(){
        wheelOpen=false;wheelPick=-1;faintAt=soloEnds=splatAt=anticBusy=fiveReady=0;splatSure=false;
        System.Array.Clear(anticReady,0,8);
        for(int i=antics.Count-1;i>=0;i--)StopAntic(i);
        foreach(var r in replies)if(r.a&&!r.a.Down){r.a.LetGoAll();r.a.Lean(0);}
        foreach(var x in messes)if(x.blob)Destroy(x.blob.gameObject);
        if(self&&!self.Down){self.LetGoAll();self.Lean(0);}
        replies.Clear();messes.Clear();solos.Clear();palms.Clear();fedUp.Clear();anticFrom.Clear();
        if(city!=null)foreach(var q in city.flocks){q.upAt=-99;if(q.root)q.root.gameObject.SetActive(false);}
    }
    partial void AnticPart(ref IEnumerator run)=>run=AnticChecks();
}
