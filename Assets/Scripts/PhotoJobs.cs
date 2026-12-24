using System.Collections.Generic;
using UnityEngine;
using static Goods;
using static Scenery;
using static TownState;
using static UnityEngine.Mathf;

// Photo assignments for the Pinebay Courier. P raises the camera, the paper asks for three pictures a day.
// The machine that takes the picture judges it, because only that one knows what was in the frame.
// The host checks what it can (day, place, distance) and is the only one who pays.
public partial class TownState {
    public int photoDay,photoSold;                  // the day the stars below belong to, pictures sold in total
    public int[] photoStars;                        // best printed picture per assignment of that day, 0 to 3
    public const int PhotoSlots=3;
    public static readonly (string title,string brief,string subject,int pay,string place)[] PhotoList={
        ("Ray behind the cart","Lunch pages. His face, please, not his hat.","Ray",45,"Ray's cart"),
        ("On the line","Phone rates are going up. Somebody in the middle of a call.","phone call",40,"Phone call"),
        ("Bench report","How this town sits down. Anyone in a park chair will do.","person sitting down",45,"Harlow Green"),
        ("Dance floor","Somebody dancing as if nobody had a camera.","dancer",65,"Leon's corner"),
        ("Cars in motion","Our speeding story needs a car that is actually moving.","moving car",60,null),
        ("Fitness column","Somebody running. We don't ask what from.","runner",65,null),
        ("Mind the step","Pavement safety. One person, flat on the ground.","person on the ground",105,null),
        ("Pickup of the week","Your truck, parked by the pier with nobody at the wheel.","pickup",75,"The pier"),
        ("Wild side","Any animal from the forest. The end with the eyes, if possible.","animal",140,"Ranger cabin"),
        ("Catch of the day","The fish on Marge's ice, close enough to smell.","fish",60,"Fish stall"),
        ("Evening edition","Sunset over the water. Stand by the river, 5:30 to 8 PM.","sunset",90,"The pier"),
        ("The mechanic","Val at the garage. No posing.","Val",55,"Val's garage"),
        // Scenes from Gazette.cs: four to walk up to, four that somebody has to cause, four with teeth or fins.
        ("The big bass","The fiberglass one over Walt's old shop on Pine Street. Get all of it in.","bass",45,"The big bass"),
        ("A crowd","Five people in one frame. Noon works best.","crowd",60,null),
        ("Rush hour","Four moving cars in one frame.","traffic",60,null),
        ("After closing time","Pine Street Pawn after 9 PM, from across the street.","pawn shop",55,"Pine Street Pawn"),
        ("Turn that off","A car alarm. Parked cars complain when something bumps them.","alarm",95,null),
        ("Police running","They only run when there is somebody to run after.","officer",160,null),
        ("A terrible load","Your pickup with six slots or more in the bed. Then step back.","load",100,null),
        ("Car on a hook","Any project car on the hitch.","tow",110,null),
        ("A deer, unaware","The woods south of town. Walk slowly, crouching does nothing.","deer",150,"Ranger cabin"),
        ("A bear, up close","The closer, the better it pays. Bring somebody slower than you.","bear",300,"Ranger cabin"),
        ("Boar, front view","It will also want a look at you.","boar",200,"Ranger cabin"),
        ("A proper catch","A fish on dry land. Pike or bigger.","catch",130,null)};
    public static Vector3 PhotoPlace(int job)=>job switch{0=>NeighborSites[0],1=>new Vector3(26,.11f,-23),2=>new Vector3(27,.13f,99.7f),3=>NeighborSites[4],7=>Pier,8=>Bins[7],9=>FishStall,10=>Pier,11=>NeighborSites[3],12=>new Vector3(34,.11f,-24),15=>Pawn,20 or 21 or 22=>Bins[7],_=>Vector3.zero};
    // One portrait, one thing that has to happen, one trip. Every slot walks its own eight in its own rhythm,
    // so the mix keeps changing and nothing is asked for two days in a row.
    public static readonly int[][] PhotoPools={new[]{0,12,1,13,2,14,3,15},new[]{4,16,5,17,6,18,7,19},new[]{8,20,9,21,10,22,11,23}};
    public static int PhotoPick(int day,int slot){
        day=Mathf.Max(0,day);return PhotoPools[slot][(day+(day-1)/8*slot+slot)%8];
    }
    public static int PhotoSlot(int day,int job){for(int i=0;i<PhotoSlots;i++)if(PhotoPick(day,i)==job)return i;return -1;}
    public static int PhotoPay(int job,int stars)=>stars<=0?0:stars>=3?PhotoList[job].pay:Mathf.RoundToInt(PhotoList[job].pay*(stars==2?.7f:.4f)/5f)*5;
    public int PhotoBest(int slot)=>photoDay==day&&photoStars!=null&&slot>=0&&slot<photoStars.Length?Mathf.Clamp(photoStars[slot],0,3):0;
    partial void PhotoEnsure(){
        if(photoStars!=null&&photoStars.Length==PhotoSlots)return;
        photoStars=new int[PhotoSlots];photoDay=0;
    }
    // A better picture of the same thing earns the difference. No star is ever paid for twice.
    public string PhotoSell(int job,int stars,bool friend=false){
        PhotoEnsure();
        int slot=job>=0&&job<PhotoList.Length?PhotoSlot(day,job):-1;
        if(slot<0)return "Not one of today's pictures";
        stars=Mathf.Clamp(stars,0,3);
        if(stars==0)return "Nothing in it the paper can print";
        int had=PhotoBest(slot);
        if(had>=3)return "Already printed on page one";
        if(stars<=had)return "Already have one as good as that";
        if(photoDay!=day){photoDay=day;for(int i=0;i<PhotoSlots;i++)photoStars[i]=0;frontPay=0;}
        photoStars[slot]=stars;if(had==0){photoSold++;rep++;}
        int pay=PhotoPay(job,stars)-PhotoPay(job,had);if(friend)pay=Mathf.RoundToInt(pay*1.25f/5f)*5;
        PrintFront(job,PhotoPay(job,stars));
        Earn(pay,"Photo, "+PhotoList[job].title.ToLowerInvariant());
        return "Sold   /   +"+Goods.Cash(pay)+"   /   "+PhotoList[job].title+(had>0?", better take":"")+(friend?", friend included":"");
    }
}

public partial class Scenery {
    public Motion PhotoPost(int i)=>workers[i].job;
}

public partial class Harbor {
    // Why a picture fails, the most telling reason last.
    enum PhotoMiss{None,Behind,Out,Hidden,Far,Dark,Still,Place,Hour,Chatty,Fallen}
    struct PhotoVerdict{
        public int job,slot,stars;public PhotoMiss why;public bool back,close;public Vector3 at;public float off;
        public bool Beats(PhotoVerdict o)=>stars!=o.stars?stars>o.stars:why!=o.why?why>o.why:off<o.off;
    }
    // The finder on the 1440 x 810 canvas, and half of it in viewport units.
    const float PhotoX=200,PhotoY=56,PhotoW=1040,PhotoH=698,PhotoU=PhotoW/2880,PhotoV=PhotoH/1620;
    const float PhotoFlashReach=12;
    bool photoUp,photoAsked,photoStowed,photoOldHolster,photoOldThird;
    int photoOldTool;
    float photoZoom=1,photoWant=1,photoRaisedAt,photoNext,photoLookAt,photoFlashAt=-9,photoBlindAt=-9,photoYaw,photoPitch;
    PhotoVerdict photoLive;
    readonly Dictionary<int,(int n,float at)> photoBothered=new();

    // ---------- up and down ----------
    // Null when the hands are free for a camera.
    string PhotoBusy()=>Swinging||boothOpen>=0||OddReady&&OddBusy(ownId)||Hauling!=null||carrying>=0||pour>=0||dragging>0||drinkAt>=0||state.radioHold==ownId+2?"Your hands are full":rig!=Rig.Idle?"Your hands are full. Reel in first":null;
    void PhotoRaise(){
        if(photoUp||lensOn||selfDown||carriedBy>=0||Driving||Busy)return;
        if(PhotoBusy() is string no){Toast(no);return;}
        if(!photoStowed){photoStowed=true;photoOldTool=tool;photoOldHolster=holstered;photoOldThird=third;}
        photoUp=true;photoAsked=false;photoZoom=photoWant=1;photoYaw=yaw;photoPitch=pitch;photoLive=default;photoLookAt=0;
        photoRaisedAt=Time.unscaledTime;photoNext=Time.time+.28f;       // the hands need a moment to get out of the picture
        tool=0;holstered=true;third=false;act=10;actUntil=0;Share(new Packet{op="act",tool=10});
        PlayUi("click",.6f);
    }
    void PhotoLower(){
        if(!photoUp)return;
        photoUp=photoAsked=false;photoZoom=photoWant=1;cam.fieldOfView=fov;if(act==10)act=0;
        // The right button also inspects what is in the hand. Wait until it is let go.
        if(testing||!Input.GetMouseButton(1))PhotoUnstow();
    }
    void PhotoUnstow(){
        if(!photoStowed)return;
        photoStowed=false;holstered=photoOldHolster;third=photoOldThird;
        if(tool==0)tool=photoOldTool;
    }
    float PhotoFov=>photoZoom==1?fov:2*Atan(Tan(fov*.5f*Deg2Rad)/photoZoom)*Rad2Deg;
    partial void PhotoKeys(ref bool taken){
        if(!photoUp){
            if(Input.GetKeyDown(KeyCode.P)){PhotoRaise();taken=true;}
            return;
        }
        taken=true;prompt=aimLabel=null;action="";
        if(Input.GetKeyDown(KeyCode.P)||Input.GetMouseButtonDown(1)){PhotoLower();return;}
        float wheel=Input.mouseScrollDelta.y;
        if(wheel!=0)photoWant=Clamp(photoWant*Pow(1.2f,Clamp(wheel,-3,3)),1,5);
        if(Input.GetMouseButtonDown(0))photoAsked=true;                 // taken in the tick, once the view has settled
    }
    partial void PhotoTick(float dt){
        if(!photoUp){if(photoStowed&&!Input.GetMouseButton(1))PhotoUnstow();return;}
        if(page!=""||selfDown||Driving||Dreaming||Busy||PhotoBusy()!=null||carriedBy>=0){PhotoLower();return;}
        tool=0;holstered=true;third=false;
        if(!testing){                                                   // a long lens needs a slower hand
            yaw=photoYaw+(yaw-photoYaw)/photoZoom;pitch=photoPitch+(pitch-photoPitch)/photoZoom;
        }
        photoYaw=yaw;photoPitch=pitch;
        photoZoom=Abs(photoZoom-photoWant)<.004f?photoWant:Lerp(photoZoom,photoWant,1-Exp(-dt*12));
        cam.fieldOfView=PhotoFov;Look();
        if(photoAsked){photoAsked=false;PhotoSnap();}
        if(Time.unscaledTime>=photoLookAt){photoLookAt=Time.unscaledTime+.16f;photoLive=PhotoJudge();}
    }
    partial void PhotoClear(){
        PhotoLower();PhotoUnstow();photoBothered.Clear();photoFlashAt=photoBlindAt=photoPrintAt=-99;
        if(photoEye)Destroy(photoEye.gameObject);photoEye=null;
        PhotoShred();PhotoBurnAll();
    }

    // ---------- the picture ----------
    Camera photoEye;RenderTexture photoPrint;
    float photoPrintAt=-99;int photoPrintStars;string photoPrintLine="",photoPrintTitle="";
    void PhotoShred(){if(photoPrint){photoPrint.Release();Destroy(photoPrint);}photoPrint=null;}
    // One small extra render, kept in memory only. The next picture goes over the last one.
    void PhotoDevelop(bool lit){
        float aspect=cam.aspect*(PhotoW/1440)/(PhotoH/810);
        const int w=412;int h=Clamp(RoundToInt(w/aspect),120,412);
        if(photoPrint&&photoPrint.height!=h)PhotoShred();
        if(!photoPrint)photoPrint=new RenderTexture(w,h,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB){name="Last photo",antiAliasing=2};
        bool fresh=!photoEye;
        if(fresh)photoEye=new GameObject("Photo lens").AddComponent<Camera>();
        photoEye.CopyFrom(cam);photoEye.enabled=false;
        photoEye.transform.SetPositionAndRotation(cam.transform.position,cam.transform.rotation);
        photoEye.targetTexture=photoPrint;photoEye.aspect=aspect;
        photoEye.fieldOfView=2*Atan(Tan(cam.fieldOfView*.5f*Deg2Rad)*PhotoV*2)*Rad2Deg;
        var sky=Shader.GetGlobalVector("_SkyLight");var ground=Shader.GetGlobalVector("_GroundLight");
        if(lit){Shader.SetGlobalVector("_SkyLight",sky+new Vector4(.55f,.53f,.48f,0));Shader.SetGlobalVector("_GroundLight",ground+new Vector4(.4f,.38f,.34f,0));}
        try{photoEye.Render();if(fresh)photoEye.Render();}              // a new camera hands in one empty picture first
        finally{photoEye.targetTexture=null;Shader.SetGlobalVector("_SkyLight",sky);Shader.SetGlobalVector("_GroundLight",ground);}
    }
    static bool PhotoNight=>Shader.GetGlobalFloat("_CityDay")<.3f;
    void PhotoSnap(){
        if(!photoUp||Time.time<photoNext)return;
        photoNext=Time.time+.8f;
        var v=photoLive=PhotoJudge();photoLookAt=Time.unscaledTime+.3f;
        PhotoDevelop(PhotoNight&&v.stars>0);
        int have=state.PhotoBest(v.slot);
        photoPrintAt=photoFlashAt=Time.unscaledTime;photoPrintStars=v.stars;photoPrintTitle=v.stars>0?PhotoList[v.job].title:"Not printed";
        photoPrintLine=PhotoLine(v,have);PhotoKeep(v.stars>have);
        // First the picture, then the reactions to it. An animal that bolts from the flash was still in the frame.
        if(v.stars>have)Request("photo-shot",state.day%1000*1000+v.job*10+v.stars,v.at);
        Share(new Packet{op="photo-snap",point=cam.transform.position,actor=cam.transform.forward,rot=Random.Range(0,1000)});
    }

    // ---------- what is in the frame ----------
    // Today's assignments against the current view. An assignment that can still earn something always wins.
    PhotoVerdict PhotoJudge(){
        PhotoVerdict best=default;bool any=false;int top=0;
        for(int i=0;i<PhotoSlots;i++){
            var v=PhotoCheck(PhotoPick(state.day,i));v.slot=i;
            int have=state.PhotoBest(i),rank=v.stars>have?3:v.stars>0?2:have<3?1:0;
            if(any&&(rank<top||rank==top&&!v.Beats(best)))continue;
            best=v;top=rank;any=true;
        }
        return best;
    }
    // One possible subject: where it sits, how big it is, and what stands in between.
    // least and good are shares of the frame height. fromBehind caps the stars for the back of a head.
    PhotoVerdict PhotoFrame(int job,Vector3 at,Vector3 also,float size,float least,float good,float range,Transform own,Vector3 face=default,int fromBehind=3){
        var r=new PhotoVerdict{job=job,at=at,off=9};
        var eye=cam.transform.position;var v=cam.WorldToViewportPoint(at);
        if(v.z<.15f){r.why=PhotoMiss.Behind;return r;}
        float x=(v.x-.5f)/PhotoU,y=(v.y-.5f)/PhotoV;r.off=Sqrt(x*x+y*y);
        if(Abs(x)>.97f||Abs(y)>.97f){r.why=PhotoMiss.Out;return r;}
        if(PhotoBlocked(eye,at,own)&&PhotoBlocked(eye,also,own)){r.why=PhotoMiss.Hidden;return r;}
        float gap=Vector3.Distance(eye,at),fill=size/(2*gap*Tan(cam.fieldOfView*.5f*Deg2Rad)*PhotoV*2);
        if(gap>range||fill<least){r.why=PhotoMiss.Far;return r;}
        if(PhotoNight&&gap>PhotoFlashReach){r.why=PhotoMiss.Dark;return r;}
        r.stars=1+(r.off<.42f?1:0)+(fill>=good?1:0);
        r.close=fill>1.45f;if(r.close)r.stars=1;
        face.y=0;var here=eye-at;here.y=0;
        r.back=face.sqrMagnitude>.01f&&Vector3.Dot(face.normalized,here.normalized)<-.2f;
        if(r.back)r.stars=Min(r.stars,fromBehind);
        return r;
    }
    static bool PhotoBlocked(Vector3 eye,Vector3 at,Transform own)=>
        Physics.Linecast(eye,at,out var hit,Solid,QueryTriggerInteraction.Ignore)&&!(own&&hit.transform.IsChildOf(own))&&!(hit.collider is CharacterController);
    static void PhotoFail(ref PhotoVerdict v,PhotoMiss why){if(v.stars>0){v.stars=0;v.why=why;}}
    PhotoVerdict PhotoPerson(int job,Resident a,int fromBehind){
        bool low=a.Down||a.action==Motion.Sit||a.action==Motion.SitTalk;
        float tall=a.transform.localScale.y;
        return PhotoFrame(job,a.Down?a.Pelvis:(a.Pelvis+a.Crown)*.5f,a.Crown+Vector3.up*.1f*tall,(low?1.25f:1.75f)*tall,low?.11f:.13f,low?.24f:.3f,45,a.transform,a.Down?default:a.transform.forward,fromBehind);
    }
    PhotoVerdict PhotoCheck(int job){
        var best=new PhotoVerdict{job=job,off=9};var eye=cam.transform.position;
        void Try(PhotoVerdict v){if(v.Beats(best))best=v;}
        switch(job){
            case 0:case 11:{
                var a=city.neighbors[job==0?0:3];if(!a||!a.gameObject.activeInHierarchy)break;
                var v=PhotoPerson(job,a,1);if(a.Down)PhotoFail(ref v,PhotoMiss.Fallen);
                Try(v);break;
            }
            case 1:case 2:case 3:case 5:case 6:
                foreach(var b in Bodies(eye,45)){
                    if(b.code>=900&&b.code<1000||(b.at-eye).sqrMagnitude>45*45)continue;
                    var a=Body(b.code);if(!a||!PhotoDoes(job,a))continue;
                    Try(PhotoPerson(job,a,job==3||job==6?3:job==5?2:1));
                }
                // They put the phone down for company, and Leon stops for anybody.
                if(best.stars==0&&(job==1||job==3))for(int i=0;i<city.Workers;i++){
                    if(city.PhotoPost(i)!=(job==1?Motion.Phone:Motion.Dance))continue;
                    var a=city.Worker(i);if(a.Down||(a.transform.position-eye).sqrMagnitude>25||a.action==city.PhotoPost(i))continue;
                    var v=PhotoPerson(job,a,3);PhotoFail(ref v,PhotoMiss.Chatty);Try(v);
                }
                break;
            case 4:
                for(int i=0;i<Cars;i++){
                    var c=motors[i];if(c==null||!c.live||(c.at-eye).sqrMagnitude>60*60)continue;
                    var at=c.root.position+Vector3.up*.9f;
                    var v=PhotoFrame(job,at,at+Vector3.up*.45f,1.9f,.11f,.26f,60,c.root);
                    if(Abs(pace[i])<2.5f)PhotoFail(ref v,PhotoMiss.Still);
                    Try(v);
                }
                break;
            case 7:{
                var at=city.pickup.position+Vector3.up*1.05f;
                var v=PhotoFrame(job,at,at+Vector3.up*.6f,2,.11f,.26f,60,city.pickup);
                if(PhotoGap(state.truck,Pier)>28)PhotoFail(ref v,PhotoMiss.Place);else if(driver>=0||Abs(speed)>.5f)PhotoFail(ref v,PhotoMiss.Still);
                Try(v);break;
            }
            case 8:
                foreach(var b in beasts){
                    float h=BeastHeight[b.kind-Rabbit];
                    Try(PhotoFrame(job,b.at+Vector3.up*h,b.at+Vector3.up*h*1.5f,Max(.5f,h*2),.075f,.18f,70,b.rig.t,Quaternion.Euler(0,b.yaw,0)*Vector3.forward,2));
                }
                break;
            case 9:{
                var at=FishStall+V(.16f,1.14f,.55f);
                Try(PhotoFrame(job,at,at+Vector3.up*.14f,.7f,.13f,.3f,12,null));break;
            }
            case 10:Try(PhotoSunset(eye));break;
            default:Try(PhotoScene(job));break;
        }
        return best;
    }
    static bool PhotoDoes(int job,Resident a)=>job switch{
        1=>!a.Down&&a.action==Motion.Phone,2=>!a.Down&&(a.action==Motion.Sit||a.action==Motion.SitTalk),3=>!a.Down&&a.action==Motion.Dance,
        5=>!a.Down&&(a.action==Motion.Run||a.action==Motion.Jog),_=>a.Down};
    // Water in the lower half, the sun if they can find it, and a horizon that isn't falling over.
    PhotoVerdict PhotoSunset(Vector3 eye){
        var v=new PhotoVerdict{job=10,off=9,why=PhotoMiss.Out,at=eye};
        if(!PhotoShore(eye)){v.why=PhotoMiss.None;return v;}
        int wet=0;
        for(int i=0;i<9;i++){                           // the boardwalk fills the bottom of the picture, the river starts just under the middle
            var ray=cam.ViewportPointToRay(V(.5f+(i%3-1)*.2f,i<3?.24f:i<6?.36f:.45f,0));
            if(ray.direction.y>-.02f)continue;
            float far=(eye.y-Tide)/-ray.direction.y;if(far>160||far<0)continue;
            var p=ray.GetPoint(far);
            if(Wet(p)&&!Physics.Linecast(eye,p+Vector3.up*.35f,Solid,QueryTriggerInteraction.Ignore))wet++;
        }
        if(wet<2)return v;
        if(!PhotoSunHour(state.hour)){v.why=PhotoMiss.Hour;return v;}
        var sun=-city.sun.transform.forward;var s=cam.WorldToViewportPoint(eye+sun*300);
        float x=(s.x-.5f)/PhotoU,y=(s.y-.5f)/PhotoV;bool seen=s.z>0&&Abs(x)<.95f&&Abs(y)<.95f&&!Physics.Raycast(eye,sun,180,Solid,QueryTriggerInteraction.Ignore);
        v.off=seen?Sqrt(x*x+y*y):1;v.why=PhotoMiss.None;v.stars=1+(seen?1:0)+(Abs(cam.transform.forward.y)<.24f&&cam.fieldOfView>30?1:0);
        return v;
    }
    static bool PhotoSunHour(float h)=>h>=17.4f&&h<=20.1f;
    static bool PhotoShore(Vector3 p){
        for(int i=0;i<12;i++){var d=Quaternion.Euler(0,i*30,0)*Vector3.forward;if(Wet(p+d*8)||Wet(p+d*18))return true;}
        return false;
    }
    static float PhotoGap(Vector3 a,Vector3 b)=>new Vector2(a.x-b.x,a.z-b.z).magnitude;

    // ---------- the host ----------
    // id is the day, the assignment and the stars the guest claims, at is where the subject stood.
    partial void PhotoAsk(string op,int id,Vector3 actor,Vector3 at,int who,ref string msg){
        if(op!="photo-shot")return;
        int job=id/10%100,stars=Clamp(id%10,0,3);
        if(id<0||id/1000!=state.day%1000||job>=PhotoList.Length||PhotoSlot(state.day,job)<0){msg="Not one of today's pictures";return;}
        if(Seated(who)){msg="Step out of the pickup first";return;}
        msg=PhotoDoubt(job,actor,at);
        if(msg!=null)return;
        int purse=state.wallet;msg=state.PhotoSell(job,stars,PhotoCompany(at,actor,who));
        if(msg.StartsWith("Sold"))Share(new Packet{op="photo-sold",rot=who,tool=job,angle=state.wallet-purse});
    }
    // Null when the story holds up. Walkers only exist near whoever is watching, so far from the host their word counts.
    string PhotoDoubt(int job,Vector3 actor,Vector3 at){
        float range=job switch{4 or 7 or 13 or 14=>66,8 or 20 or 21 or 22=>78,12=>160,15=>95,9=>16,10=>40,_=>51};
        if(!(PhotoGap(actor,at)<=range))return "Get closer to the subject";
        bool Someone(float r){
            if((pos-at).sqrMagnitude>60*60||PhotoGap(pos,at)<r)return true;
            foreach(var b in Bodies(at,r))if(b.code<900||b.code>=1000)return true;
            return false;
        }
        bool ok=true;
        switch(job){
            case 0:case 11:{int i=job==0?0:3;var a=city.neighbors[i];ok=PhotoGap(at,a?a.transform.position:NeighborSites[i])<=4;break;}
            case 1:case 2:case 3:case 5:case 6:ok=Someone(9);break;
            case 4:ok=false;for(int i=0;i<Cars;i++)ok|=motors[i]!=null&&motors[i].live&&PhotoGap(motors[i].at,at)<30;break;
            case 7:ok=driver<0&&Abs(speed)<.6f&&PhotoGap(state.truck,Pier)<=30&&PhotoGap(state.truck,at)<=5;break;
            case 8:ok=beasts.Exists(b=>PhotoGap(b.at,at)<16);break;
            case 9:ok=PhotoGap(at,FishStall)<=4;break;
            case 10:ok=state.hour>=17.2f&&state.hour<=20.3f&&PhotoShore(actor);break;
            case 13:ok=Someone(12);break;
            default:ok=PhotoScenePlausible(job,at);break;
        }
        return ok?null:"Not what the paper asked for";
    }

    // ---------- what everybody sees ----------
    static readonly string[] PhotoOuch={"I blinked.","Was that lightning?","A little warning next time.","I can see my own skull.","Which one of you is real?","I had my good side ready. That wasn't it.","Now I'm seeing two of you, and I didn't need one."};
    static readonly string[] PhotoCops={"Delete that.","Put it down.","That better be for the paper."};
    static readonly string[] PhotoWarn={"Again? Really?","That's three. I'm counting.","One more and you're wearing it."};
    partial void PhotoEvent(Packet e){
        switch(e.op){
            case "photo-snap":
                PlayAt("shutter",e.point,1);PlayAt("flash_pop",e.point,.8f);Later(.45f,"film_wind",e.point,.7f);
                if(e.id!=ownId){
                    Fx.Muzzle(e.point+e.actor*.45f,e.actor,1.2f);
                    var me=pos+Vector3.up*1.5f-e.point;
                    if(!Driving&&!selfDown&&me.sqrMagnitude<30&&Vector3.Dot(me.normalized,e.actor)>.84f&&Vector3.Dot(cam.transform.forward,-me.normalized)>.4f)photoBlindAt=Time.unscaledTime;
                }
                PhotoDazzle(e);
                if(!client)Startle(e.point,9);
                break;
            case "photo-sold":if(e.id!=0)break;
                if(e.rot==ownId)Later(.5f,"cash",pos+Vector3.up,.8f);
                else if(e.tool>=0&&e.tool<PhotoList.Length)Toast(CrewName(e.rot)+" sold a photo   /   +"+Cash(RoundToInt(e.angle)));
                break;
        }
    }
    // Whoever got the flash straight in the face says so. Four times in a row and they do something about it.
    void PhotoDazzle(Packet e){
        int code=-1;float near=4.6f;Resident who=null;
        foreach(var b in Bodies(e.point,4.6f)){
            if(b.code<500||b.code>=900&&b.code<1000)continue;
            var a=Body(b.code);if(!a||a.Down)continue;
            var to=b.at-e.point;float d=to.magnitude;to.y=0;
            if(d>near||Vector3.Dot(to.normalized,e.actor)<.8f||Vector3.Dot(a.transform.forward,-to.normalized)<.15f)continue;
            near=d;code=b.code;who=a;
        }
        if(!who)return;
        if(code>=1000&&who.action is Motion.Walk or Motion.Formal or Motion.Idle)city.Hail(code-1000,1.8f);
        if(near<3)who.Nudge(e.actor,.4f);
        int n=1;
        if(e.id==ownId){
            if(photoBothered.Count>24)photoBothered.Clear();
            n=photoBothered.TryGetValue(code,out var was)&&Time.time-was.at<9?was.n+1:1;photoBothered[code]=(n,Time.time);
        }
        if(n>=4&&near<3.4f&&!selfDown){
            photoBothered.Remove(code);Bark(code,"I did say.",2.4f,true);
            PlayAt("slap",pos+Vector3.up*1.5f,1);Topple(ownId,-e.actor*4.5f+Vector3.up*2.6f,1.8f);return;
        }
        Bark(code,n<2&&code<600?PhotoCops[(e.rot&1023)%PhotoCops.Length]:n<2?PhotoOuch[(e.rot&1023)%PhotoOuch.Length]:PhotoWarn[Min(n-2,2)],2.4f,true);
    }

    // ---------- the editor ----------
    static readonly string[][] PhotoPraise={
        new[]{"It fits next to the tide table.","We can crop it. We can crop almost anything.","Page eleven. Somebody has to be on page eleven."},
        new[]{"Good. The horizon had a drink, but good.","Page four. It's a decent page.","My wife asked who took it. In a nice way."},
        new[]{"Page one. Don't let it go to your head.","I showed it to the printer. He nodded. He never nods.","Sharp, centred, and nobody is suing. Page one."}};
    static readonly string[] PhotoFine={
        "He looks proud of that cart. Page one.","You can almost hear what the call costs.","Nobody has ever sat down this well.","I felt that hip from here. Page one.",
        "The driver wrote in already. Page one.","Look at those knees go.","Are they all right? Never mind. Page one.","If it doesn't sell by Friday, I'll buy it.",
        "It looked straight at you. Are you still there?","I can smell it. That is a compliment.","People will cut this out and lose it in a drawer.","That is a face that knows what a gasket costs.",
        "Forty years up there and still not cooked. Page one.","That's half the town. The other half will want copies.","I got stuck in that. I'm in the third car. Page one.","Never thought I'd see it lonely. Page one.",
        "I can hear this one. Page one.","He'll want that on his fridge. Page one.","My insurance man fainted. Page one.","It still moves better than mine.",
        "It has no idea it's famous. Page one.","My sister just asked if you have family. Page one.","It has your address now. Page one.","I'd shake its hand if it had one."};
    string PhotoLine(PhotoVerdict v,int have){
        string s=PhotoList[v.job].subject;string Of(params string[] l)=>l[Random.Range(0,l.Length)];
        if(v.stars>0){
            if(v.back&&v.job!=8)return Of("That's the back of a head. Everyone in town has one.","Lovely collar. Does the front exist?");
            if(v.back)return "That end doesn't have a name in a family paper.";
            if(v.close)return v.job is 4 or 7?"All I see is paint. Two steps back.":v.job==8?"All I see is fur. How are you still holding the camera?":Of("I can count the pores. Two steps back.","Is this a person or a map? Step back.");
            if(have>=v.stars)return have>=3?"We ran that one already. Keep this for your mantelpiece.":"We have one like this. Bring me a better one.";
            return v.stars==3&&Random.value<.6f?PhotoFine[v.job]:Of(PhotoPraise[v.stars-1]);
        }
        bool done=true;for(int i=0;i<PhotoSlots;i++)done&=state.PhotoBest(i)>=3;
        if(done)return "We have all we need today. This one is between you and your album.";
        switch(v.why){
            case PhotoMiss.Behind:return "I'm told the "+s+" was right behind you.";
            case PhotoMiss.Out:return v.job==10?"That's the riverside. The river is the wet part.":"Nice pavement. The "+s+" is just outside of it.";
            case PhotoMiss.Hidden:return Of("A fine wall. I assume the "+s+" is behind it.","Something is standing in front of the "+s+". It's not news either.");
            case PhotoMiss.Far:return Of("Is that the "+s+" or a crumb on the lens?","Get closer. Our readers don't own telescopes.");
            case PhotoMiss.Dark:return Of("You photographed the inside of a hat.","Too dark. That flash gives up after twelve metres.");
            case PhotoMiss.Still:return v.job==4?"That car is parked. In motion means the other thing.":"Nobody at the wheel, I said. And standing still.";
            case PhotoMiss.Place:return "Right truck, wrong view. The pier, please.";
            case PhotoMiss.Hour:return v.job==15?"That is the pawn shop in broad daylight. After nine, I said.":"Good water, wrong hour. The sun goes down around seven.";
            case PhotoMiss.Chatty:return "They stopped to talk to you. Step back and let them get on with it.";
            case PhotoMiss.Fallen:return "We asked for "+s+" at work. This is "+s+" at rest.";
        }
        return Of("There's no "+s+" in this. I checked twice.","What am I looking at? My assistant says it's a street.","I turned it upside down. It didn't help.");
    }

    // ---------- on screen ----------
    void PhotoStarRow(float x,float y,float s,int stars,string bg){for(int i=0;i<3;i++)Glyph("star",x+i*(s+3),y,s,i<stars?cOrange:"d8cbb0",bg);}
    partial void PhotoHud(){
        if(photoUp)PhotoFinder();
        PhotoPrintCard();
        float blind=Time.unscaledTime-photoBlindAt;
        if(blind<1.5f)RectF(0,0,1440,810,"ffffff",Pow(1-Clamp01(blind/1.5f),1.6f));
    }
    void PhotoFinder(){
        const string body="0d0c12",line="fff8e4";
        float inset=60*Pow(1-Clamp01((Time.unscaledTime-photoRaisedAt)*6),2);
        float x=PhotoX+inset,y=PhotoY+inset*.6f,w=PhotoW-2*inset,h=PhotoH-1.2f*inset;
        RectF(0,0,1440,y,body);RectF(0,y+h,1440,810-y-h,body);RectF(0,y,x,h,body);RectF(x+w,y,1440-x-w,h,body);
        for(int i=1;i<3;i++){RectF(x+w*i/3,y,1.5f,h,line,.17f);RectF(x,y+h*i/3,w,1.5f,line,.17f);}
        var v=photoLive;bool hit=v.stars>0;string col=hit?cLeaf:line;
        void Corner(float cx,float cy,float dx,float dy,float len,float t,string c){RectF(dx>0?cx:cx-len,dy>0?cy:cy-t,len,t,c,.92f);RectF(dx>0?cx:cx-t,dy>0?cy:cy-len,t,len,c,.92f);}
        for(int i=0;i<4;i++){
            int dx=i%2==0?1:-1,dy=i<2?1:-1;
            Corner(dx>0?x+22:x+w-22,dy>0?y+22:y+h-22,dx,dy,46,3,line);
            Corner(720-dx*64,405-dy*48,dx,dy,20,3,col);
        }
        D(x+4,8,300,40,"Pinebay Courier",19,line);
        D(x+w-304,8,300,40,photoZoom.ToString("0.0",System.Globalization.CultureInfo.InvariantCulture)+"x",19,line,2);
        // The three wanted pictures stay in view, so nobody has to open the phone halfway.
        D(14,60,172,24,"Wanted today",16,line);
        for(int i=0;i<PhotoSlots;i++){
            int job=PhotoPick(state.day,i),best=state.PhotoBest(i);float ry=92+i*118;bool now=hit&&v.slot==i;
            Slab(12,ry,176,106,now?"ffffff":cPaper,12,3,3);
            D(22,ry+4,158,24,Fit(PhotoList[job].title,14,158),14,best>=3?cMuted:cLine);
            Txt(22,ry+28,158,48,PhotoList[job].brief,11,cMuted,roundFont,0,true);
            PhotoStarRow(22,ry+80,16,best,cPaper);
            D(100,ry+76,78,24,best>=3?"Printed":"+"+Cash(PhotoPay(job,3)-PhotoPay(job,best)),14,best>=3?cMuted:cLeafDk,2);
        }
        string say=hit?PhotoList[v.job].title+(v.back?"  ·  from behind":v.close?"  ·  too close":""):v.why switch{
            PhotoMiss.Hidden=>"Something is in the way",PhotoMiss.Far=>"Too far",PhotoMiss.Dark=>"Too dark from here",PhotoMiss.Still=>v.job==4?"That one is parked":"It has to be parked and empty",
            PhotoMiss.Place=>"Park it by the pier",PhotoMiss.Hour=>v.job==15?"Come back after 9 PM":"Not sunset yet",PhotoMiss.Chatty=>"Step back a little",PhotoMiss.Fallen=>PhotoList[v.job].subject+" has to be standing",_=>null};
        if(say!=null&&inset<1){
            float tw=Wd(say,17)+(hit?92:36);
            Slab(720-tw/2,y+h-62,tw,38,hit?cCream:cCream2,19,3,3);
            D(720-tw/2+18,y+h-64,tw,38,say,17);
            if(hit)PhotoStarRow(720+tw/2-70,y+h-51,16,v.stars,cCream);
        }
        string[] keys={"LMB","Take it","Wheel","Zoom","P","Put it away"};
        KeyBar(720-KeyBarWidth(keys)/2,760,keys);
        float flash=Time.unscaledTime-photoFlashAt;
        if(flash<.32f)RectF(x,y,w,h,"ffffff",.95f*Pow(1-flash/.32f,1.5f));
    }
    // Slides in at the corner with the verdict, and leaves on its own.
    void PhotoPrintCard(){
        float age=Time.unscaledTime-photoPrintAt;const float stay=6.8f;
        if(age>stay||age<0||!photoPrint)return;
        float k=SmoothStep(0,1,(age-.12f)*3.2f)*SmoothStep(0,1,(stay-age)*3.5f);if(k<=0)return;
        const float w=230,pw=206;float ph=pw*photoPrint.height/photoPrint.width,h=ph+112;
        float x=1440-(w+18)*k,y=748-h;
        var m=Tilt(2.2f,x+w/2,y+h/2);
        Round(x+4,y+6,w,h,cShadow,6,.5f);Round(x-2.5f,y-2.5f,w+5,h+5,cLine,8);Round(x,y,w,h,cPaper,6);
        Round(x+10,y+10,pw+4,ph+4,cLine,3);
        GUI.DrawTexture(new Rect(x+12,y+12,pw,ph),photoPrint,ScaleMode.StretchToFill,false);
        // It comes out white and finds its colours, like the real ones.
        float pale=1-SmoothStep(0,1,(age-.35f)/1.1f);if(pale>0)RectF(x+12,y+12,pw,ph,"efe8da",pale);
        D(x+12,y+ph+16,150,24,Fit(photoPrintTitle,14,138),14);
        PhotoStarRow(x+w-70,y+ph+20,16,photoPrintStars,cPaper);
        Txt(x+12,y+ph+40,pw,66,photoPrintLine,13,"4a4050",roundFont,0,true);
        GUI.matrix=m;
    }
    // Work app, fourth tab, above the album. The card ends 210 px below y, so the rows are tight.
    partial void PhotoCards(float x,float y,float w){
        float sx=x+24,sw=w-48;
        D(sx,y-4,220,26,"Photo desk",20);
        float kx=sx+sw-164;float kw=KeyTag(kx,y-4,"P",22,cSun);B(kx+kw+9,y-4,150,22,"raises the camera",14,cMuted);
        for(int i=0;i<PhotoSlots;i++){
            int job=PhotoPick(state.day,i),best=state.PhotoBest(i);var a=PhotoList[job];
            float ry=y+26+i*58;bool done=best>=3;
            Slab(sx,ry,sw,51,cPaper,16,3,3);
            Round(sx+10,ry+9,7,33,done?"c9bfae":best>0?cLeaf:cSun,4);
            D(sx+28,ry+1,200,28,Fit(a.title,17,200),17,done?cMuted:cLine);
            PhotoStarRow(sx+sw-272,ry+7,16,best,cPaper);
            D(sx+sw-212,ry+1,60,28,done?"Paid":Cash(a.pay),17,done?cMuted:cLeafDk,2);
            string note=best>0&&!done?"Printed for "+Cash(PhotoPay(job,best))+". A better one adds up to "+Cash(a.pay-PhotoPay(job,best))+".":a.brief;
            B(sx+28,ry+27,sw-180,20,Fit(note,12,sw-180,true),12,cMuted);
            if(done)Note(sx+sw-140,ry+15,128,"back tomorrow",12,cMuted,-2,2);
            else if(a.place==null)Note(sx+sw-140,ry+15,128,"anywhere",12,cMuted,-2,2);
            else if(ToonBtn(sx+sw-134,ry+8,122,32,"Mark",cSun,14))Track(a.place,PhotoPlace(job));
        }
    }
}
