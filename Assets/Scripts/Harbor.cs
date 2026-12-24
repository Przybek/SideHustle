using UnityEngine;
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Collections;
using static TownState;
using static Scenery;
using static Goods;
using Random=UnityEngine.Random;

public partial class Harbor:MonoBehaviour {
    public Shader surface,lettering;
    TownState state;
    Scenery city;
    Camera cam;
    Material sky;
    CharacterController body;
    float pitch=7,yaw,vertical,saveAt,toastUntil,stepTime,spinUntil,hitAt;
    string page="menu",notice="",prompt,action,aimLabel;
    Vector3 pos=>body.transform.position;
    int target,blueprint,rotation,stake=10,selected;
    Vector3 placement,marker;
    string markerName="";
    bool inGame,testing;
    string SavePath=>Path.Combine(Application.persistentDataPath,"pinebay-v3.json");
    string LoadPath{
        get{
            if(File.Exists(SavePath))return SavePath;
            string v2=Path.Combine(Application.persistentDataPath,"pinebay-v2.json");
            return File.Exists(v2)?v2:Path.Combine(Application.persistentDataPath,"pinebay-v1.json");
        }
    }
    Dictionary<int,Transform> props=new Dictionary<int,Transform>();
    Transform ghost;
    string[] args;
    void Start(){
        System.Globalization.CultureInfo.CurrentCulture=System.Globalization.CultureInfo.InvariantCulture;   // English text, so 48.8 kg on every computer
        args=Environment.GetCommandLineArgs();
        testing=args.Contains("--playtest");if(testing)AudioListener.volume=0;
        Application.targetFrameRate=90;
        QualitySettings.vSyncCount=0;
        LoadUI();
        var go=new GameObject("First person");
        cam=go.AddComponent<Camera>();cam.clearFlags=CameraClearFlags.Skybox;
        sky=new Material(Resources.Load<Shader>("Coast"));RenderSettings.skybox=sky;
        cam.nearClipPlane=.055f;cam.farClipPlane=435;ReadControls();
        go.AddComponent<AudioListener>();
        StartAudio();ScreenPage("menu");
        if(testing)StartCoroutine(Check());
    }
    void Toast(string msg){
        ToastSound(msg);
        if(string.IsNullOrEmpty(msg))return;
        if(msg.StartsWith("Loaded ")&&(markerName==""||markerName=="Pickup")){markerName=Names.Pawn;marker=Pawn;}
        notice=msg;toastUntil=Time.unscaledTime+2.55f;Heard(msg);
    }
    void ScreenPage(string name){
        if(page=="controls"&&name!="controls")SaveControls();
        if((name=="phone"||IsApp(name))&&!(page=="phone"||IsApp(page)))phoneAt=Time.unscaledTime;
        if(name!=page){pick=0;winding=-1;}
        if(inGame&&MenuPage(name)&&!MenuPage(page)){blurReady=false;StartCoroutine(GrabBackdrop());}
        if(name!=page){PhoneGesture(page,name);PageSound(page,name);}
        page=name;openedAt=Time.unscaledTime;openedFrame=Time.frameCount;pauseIndex=0;
        if(name!=""){walkVelocity=Vector3.zero;jumpUntil=-1;}
        bool locked=name==""||name=="build";
        Cursor.visible=!locked;
        Cursor.lockState=locked?CursorLockMode.Locked:CursorLockMode.None;
        if(page!="build"&&ghost){Destroy(ghost.gameObject);ghost=null;}
    }
    void StartGame(TownState incoming=null){
        if(city==null){
            city=new Scenery(surface);city.Create();city.ShareRepeats(ShareLeast);
            body=new GameObject("Player").AddComponent<CharacterController>();
            body.height=1.75f;body.radius=.29f;body.center=V(0,.91f,0);body.stepOffset=.32f;body.skinWidth=.032f;
        }
        city.root.gameObject.SetActive(true);
        if(drivers[0])foreach(var vehicle in drivers)vehicle.gameObject.SetActive(false);
        state=incoming;
        Vector3 spawn=Spawn; yaw=17;pitch=-6;
        if(state==null && !testing && File.Exists(LoadPath)){
            try{
                var slot=JsonUtility.FromJson<SaveSlot>(File.ReadAllText(LoadPath));
                if(slot.town==null||slot.town.version>3)throw new IOException();
                state=slot.town;if(state.version==3){spawn=slot.position;yaw=slot.yaw;}
            }catch(Exception){Toast("Cannot load this save. File kept on disk.");ScreenPage("menu");return;}
        }
        ForgetGuide();letterDue=state==null&&!testing;
        if(state==null)state=Fresh();
        body.enabled=false;
        if(incoming==null)state.Loaded();else{state.Upgrade();state.EnsureYardSales();}viewingOffer=-1;
        if(!Region.Inside(spawn,0)||Region.Void(spawn.x,spawn.z))spawn=Spawn;
        spawn=Region.OnLand(spawn);
        state.truck=Region.OnLand(state.truck);
        foreach(var f in state.finds)if(!f.bag&&!f.cargo&&!f.airborne&&f.source==0){
            float ground=Region.Ground(f.pos.x,f.pos.z);
            if(f.pos.y<ground)f.pos.y=ground+.03f;
        }
        city.pickup.SetPositionAndRotation(state.truck,Heading);
        Physics.SyncTransforms();
        if(incoming==null)RecoverOldParking();
        if((spawn-state.truck).sqrMagnitude<7||Physics.CheckCapsule(spawn+Vector3.up*.54f,spawn+Vector3.up*1.48f,.27f))spawn=ExitPoint();
        Teleport(spawn);
        BeginTraffic();
        gearHintShown=false;inGame=true;markerName="";vertical=0;saveAt=Time.time+8;
        RefreshHeavy();SyncProps(false);ScreenPage("");Look();LightWorld();city.Crowd(pos,StreetClock,page=="chat"?focusedLocal:-1);
        Toast(spawn==Spawn?"E   Search the van     /     U   Another idea":"Welcome back   /   M opens the street map");
        Introduce();
    }
    void Teleport(Vector3 v){walkVelocity=shove=Vector3.zero;bobWeight=vertical=0;jumpUntil=groundUntil=-1;body.enabled=false;body.transform.position=v+Vector3.up*.12f;body.enabled=true;}
    [Serializable] class SaveSlot {public TownState town;public Vector3 position;public float yaw;}
    void Save(){
        if(!inGame||testing||client)return;
        try{
            var data=JsonUtility.ToJson(new SaveSlot{town=state,position=Driving?ExitPoint():Region.OnLand(pos),yaw=yaw});
            File.WriteAllText(SavePath+".tmp",data);
            if(File.Exists(SavePath))File.Replace(SavePath+".tmp",SavePath,SavePath+".backup");
            else File.Move(SavePath+".tmp",SavePath);
            
        }catch(Exception ex){Debug.LogWarning(ex.Message);Toast("Save failed. Check disk access.");}
    }
    void ExitTown(){
        Save();Driver(-1);StopNet();HushAll();speed=0;if(hands)Destroy(hands.gameObject);held=-1;inGame=false;notice="";
        if(city!=null)city.root.gameObject.SetActive(false);
        foreach(var m in props.Values)if(m)Destroy(m.gameObject);
        props.Clear();ClearStreet();ScreenPage("menu");
    }
    void OnApplicationQuit(){if(page=="controls")SaveControls();Save();StopNet();}
    void OnApplicationFocus(bool focus){
        if(!focus&&inGame&&!testing&&(page==""||page=="build"))ScreenPage("pause");
    }
    void SyncProps(bool animateLoad=true){
        Freight();city.NeighborCargo(state);
        state.EnsureYardSales();UpdateSales(!animateLoad);
        var keep=new HashSet<int>();int slot=0;
        foreach(var o in state.finds){
            if(o.bag||o.source>0)continue;
            keep.Add(o.id);
            bool fresh=!props.TryGetValue(o.id,out var model);
            if(fresh)props[o.id]=model=city.ObjectModel(o);
            if(o.cargo){
                bool toss=animateLoad&&fresh&&state.loose&&driver<0;
                model.SetParent(city.pickup,false);
                PackModel(o,model,slot);
                if(toss&&Distance(state.Tail)<4)StartCoroutine(Toss(model,model.localPosition,slot));
                slot++;
            }else{
                model.SetParent(city.root,false);model.localScale=Vector3.one;
                if(o.positioned)model.SetPositionAndRotation(o.pos,Quaternion.Euler(0,o.facing,0));
                else model.position=o.pos+Vector3.up*.127f;
            }
        }
        foreach(var s in state.builds){
            keep.Add(s.id);
            if(!props.ContainsKey(s.id))props.Add(s.id,city.Build(s));
            props[s.id].position=s.pos+Vector3.up*.11f;
        }
        foreach(int k in props.Keys.Where(i=>!keep.Contains(i)).ToArray()){Destroy(props[k].gameObject);props.Remove(k);}
        city.lotSign.gameObject.SetActive(!state.owned);
        RefreshHeavy();
    }
    // Seconds on the pavement. Has to run as fast as real time, or feet and ground disagree.
    float StreetClock=>(state.hour+state.day%50*24)*TownState.HourLength;
    void CoreTick(float dt){
        CrewTick(dt);ContactTick(dt);StreetTick(dt);HeavyTick(dt);BeastTick(dt);CopTick(dt);NightTick(dt);
        if(server!=null)WriteMob();
        if(state.Toastline!=null){Announce(state.Toastline);state.Toastline=null;}
    }
    void Request(string op,int id=0,Vector3 at=default){
        Ask(op,id);
        if(client){SendRequest(op,id,at);return;}
        var msg=ApplyAction(op,id,pos,at,rotation,ownId);
        Toast(msg);
        Changed();
    }
    void Changed(){
        
        SyncProps();
        if(server!=null)BroadcastTown();
        if(!testing)Save();
    }
    void LightWorld()=>Lighting.Apply(city,cam,sky,state.hour,state.Happening);
    void Look(){
        // Weight goes over to the leg that carries, so a walk rocks from side to side. A sprint pounds straight up and down.
        float over=Mathf.Sin(stepTime*.5f+Mathf.PI*.25f)*bobWeight*sway,rush=Mathf.InverseLerp(3.6f,6,walkVelocity.magnitude);
        cam.transform.SetPositionAndRotation(pos+Vector3.up*(1.59f+sway*(Mathf.Lerp(.026f,.05f,rush)*bobWeight*Mathf.Sin(stepTime)+dip_.x))+Quaternion.Euler(0,yaw,0)*V(over*Mathf.Lerp(.036f,.012f,rush),0,0),
            Quaternion.Euler(pitch+LensPitch+sway*tip_.x,yaw,LensRoll+sway*roll_.x-over*Mathf.Lerp(.75f,.35f,rush)));
    }
    // Tired heads droop and sway, high ones drift.
    float LensRoll=>state==null?0:sway*((WearyStage>=2?2.6f*Mathf.Sin(Time.time*.8f):0)+(Time.time<highUntil?4*Mathf.Sin(Time.time*.55f):0));
    float LensPitch=>Time.time<nodUntil?9*lids:0;
    public const float WalkPace=2.7f,SprintPace=7.1f,HaulWalk=3.7f;   // hauling loses a good part of it to Stride()
    void MovePlayer(){
        float dt=Time.deltaTime;
        if(!Inspecting){
            yaw+=Input.GetAxisRaw("Mouse X")*2.15f*sensitivity;
            pitch=Mathf.Clamp(pitch-Input.GetAxisRaw("Mouse Y")*2.15f*sensitivity*(invertY?-1:1),-83,86);
        }
        var move=Quaternion.Euler(0,yaw,0)*Vector3.ClampMagnitude(V(Input.GetAxisRaw("Horizontal"),0,Input.GetAxisRaw("Vertical")),1);
        bool run=Input.GetKey(KeyCode.LeftShift);
        move*=(Hauling!=null?HaulWalk:run?SprintPace:WalkPace)*Stride();
        walkVelocity=Approach(walkVelocity,move,body.isGrounded,dt);
        shove*=Mathf.Exp(-dt*(body.isGrounded?3.4f:.6f));if(shove.sqrMagnitude<.04f)shove=Vector3.zero;
        move=Leash(walkVelocity)+shove;
        if(Input.GetKeyDown(KeyCode.Space))jumpUntil=Time.time+.11f;
        if(body.isGrounded&&vertical<=0){vertical=-2;groundUntil=Time.time+.085f;}
        if(Time.time<=jumpUntil&&Time.time<=groundUntil){vertical=6.5f;groundUntil=jumpUntil=-1;PlayAt("jump",pos,.5f);}
        bobWeight=Mathf.MoveTowards(bobWeight,body.isGrounded?Mathf.Clamp01(body.velocity.magnitude/2.6f):0,dt*10);
        vertical-=19*dt;
        if(body.isGrounded)Footfall(move.magnitude*dt,run);
        var next=pos+move*dt;
        if(next.x<Region.West-5&&move.x<0||next.x>Region.East-1&&move.x>0)move.x=0;
        if(next.z<Region.South+1&&move.z<0||next.z>Region.North-1&&move.z>0)move.z=0;
        body.Move((move+Vector3.up*vertical)*dt);
        WallBump(move,walkVelocity);HeadTick(dt);
        if(pos.y<-6)Teleport(Spawn);
        Landing();
        Look();
    }
    float Distance(Vector3 v)=>Vector2.Distance(new Vector2(pos.x,pos.z),new Vector2(v.x,v.z));
    int focusedLocal=-1;
    void Aim(){
        prompt=null;action="";target=-1;aimLabel=null;
        if(AimHeld())return;
        float best=3.45f;
        foreach(var o in state.finds){
            if(o.bag||o.cargo||o.source>0||o.airborne)continue;
            float d=Distance(o.pos);
            if(d>3.44f)continue;
            Vector3 diff=ItemCenter(o)-cam.transform.position;
            float dot=Vector3.Dot(diff.normalized,cam.transform.forward);
            if(dot<.58f && d>1.55f)continue;
            if(Physics.Linecast(cam.transform.position,ItemCenter(o)))continue;
            float rank=d*.45f+2.1f*(1-dot);
            if(rank<best){best=rank;prompt="Pick up   "+o.Name;aimLabel=o.Info+"    /    "+Cash(o.Price);target=o.id;action="take";}
        }
        if(target>=0||AimForSale()||AimRadio()||AimStreet())return;
        if(driver<0&&Distance(state.Tail)<2.78f){
            prompt="Truck bed   "+state.BedUse+"/"+state.CargoMax;action="bed";aimLabel=(state.BedUse==0?"G  Load bag    F  "+(SeatOffer()=="Climb on the bed"?"Climb on":"Drive"):state.loose?"G  Load    R  Secure cargo":"Secured    R  Unstrap")+(state.HeavyCargo>0?"    T  Unload":"");return;
        }
        if(Distance(state.truck)<3.6f&&SeatOffer() is string offer){prompt=offer;aimLabel=DeadEngine?"Out of gas  ·  Shift + W to push":null;action="drive";return;}
        for(int i=0;i<Bins.Length;i++){
            if(Distance(Bins[i])>3.32f)continue;
            if(Distance(Bins[i])>1.7f&&Vector3.Dot((Bins[i]-pos).normalized,cam.transform.forward)<-.15f)continue;
            if(Physics.Linecast(cam.transform.position,Bins[i]+Vector3.up*1.14f))continue;
            prompt="Search   "+BinNames[i];target=i;action="search";return;
        }
        for(int i=0;i<Desks.Length;i++)if(Distance(Desks[i])<3.12f){
            prompt=StoreNames[i];target=i;action="store";return;
        }
        if(Distance(Pawn)<3.6f&&pos.z>Pawn.z+.08f){prompt="Trade at "+Names.Pawn;action="pawn";}
        if(Distance(Table)<4.87f&&pos.z>Table.z-4.4f){
            bool slots=Mathf.Abs(pos.x-Table.x)>2.32f;
            prompt=slots?"Play the slots":"Play blackjack";action=slots?"slots":"blackjack";
        }
        if(!state.owned&&Distance(Lot)<3.8f){prompt="Inspect "+Names.Lot+"    $800";action="lot";}
        if(state.owned&&Distance(Center)<13){
            prompt="Build on "+Names.Lot;action="build";
            if(state.builds.Any(s=>s.kind==3&&Distance(s.pos)<2.4f)){prompt="Repair gear";action="bench";}
        }
        if(action==""){
            float nearest=3.23f;
            for(int i=0;i<NeighborSites.Length;i++){
                var spot=NeighborSites[i];
                float d=Distance(spot);
                Vector3 face=spot+Vector3.up*1.52f-cam.transform.position;
                if(d>nearest||Vector3.Dot(face.normalized,cam.transform.forward)<.34f)continue;
                if(Physics.Linecast(cam.transform.position,spot+Vector3.up*1.53f,out var obstruction)&&obstruction.transform!=city.neighbors[i].transform)continue;
                nearest=d;target=i;action="neighbor";prompt="Talk to "+NeighborNames[i];
                if(state.NextNeighbor==i)aimLabel="Delivery   /   "+Runs[state.RunIndex].title;
            }
        }
        if(action=="")for(int i=0;i<city.people.Count;i++){
            if(!city.people[i].gameObject.activeSelf||Distance(city.people[i].position)>2.42f)continue;
            if(Vector3.Dot(cam.transform.forward,(city.people[i].position-pos).normalized)<.45f)continue;
            focusedLocal=i;action="chat";target=1000+i;prompt="Talk to "+PersonName(target);break;
        }
    }
    void Interact(){
        if(InteractSale()||UseStreet())return;
        if(action=="drive"){ToggleSeat();return;}
        if(action=="radio"){UseRadio();return;}
        if(action=="take"){Request("take",target);Aim();}
        else if(action=="build")BuildMode();
        else if(action=="pawn"&&(MessageFor("abe")||state.CanGive(People.Of("abe"),pos)))TalkTo(HaggleCodeOf(0));
        else if(action!=""){selected=target;ScreenPage(action);}
    }
    void BuildMode(){
        if(!state.owned){Toast("Buy "+Names.Lot+" first. Follow the orange sign.");Track(Names.Lot,Lot);return;}
        ScreenPage("build");pitch=24;
    }
    void Construction(){
        for(int i=0;i<8;i++)if(Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1+i))){blueprint=i;RefreshGhost();}
        float scroll=Input.mouseScrollDelta.y;
        if(scroll!=0){blueprint=(blueprint+(scroll<0?1:7))%8;RefreshGhost();}
        if(Input.GetKeyDown(KeyCode.R)){rotation=(rotation+1)%4;RefreshGhost();}
        placement=Snap(pos+Quaternion.Euler(0,yaw,0)*Vector3.forward*Mathf.Clamp(1.64f/Mathf.Tan(Mathf.Max(6,pitch)*Mathf.Deg2Rad),1.35f,8));
        if(!ghost)RefreshGhost();
        ghost.position=placement+Vector3.up*.11f;
        if(Input.GetMouseButtonDown(0))Request("build",blueprint,placement);
        if(Input.GetMouseButtonDown(1)){
            var b=state.builds.OrderBy(s=>Vector3.Distance(s.pos,placement)).FirstOrDefault();
            if(b!=null && Vector3.Distance(b.pos,placement)<Radius(b.kind)+.71f)Request("remove",b.id);
        }
    }
    void RefreshGhost(){
        if(ghost)Destroy(ghost.gameObject);
        ghost=city.Build(new Structure{kind=blueprint,rotation=rotation});
        foreach(var c in ghost.GetComponentsInChildren<Collider>())c.enabled=false;
        foreach(var r in ghost.GetComponentsInChildren<Renderer>())r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
    }
    void Track(string name,Vector3 point){marker=point;markerName=name;ScreenPage("");}
    void Update(){
        if(Input.GetKeyDown(KeyCode.F8))ToggleSound();
        UpdateNet();SoundTick();
        if(testing)return;
        if(!inGame){
            if((page=="credits"||page=="controls")&&Input.GetKeyDown(KeyCode.Escape))ScreenPage("menu");
            return;
        }
        if((page=="controls"||page=="keys") && Input.GetKeyDown(KeyCode.Escape)){ScreenPage("pause");return;}
        if(Input.GetKeyDown(KeyCode.F11))Screen.fullScreen=!Screen.fullScreen;
        if(Input.GetKeyDown(KeyCode.Escape)){
            if(CreatorOpen){CloseCreator(false);return;}
            if(page=="haggle"){LeaveHaggle();return;}
            bool phoneApp=IsApp(page)&&page!="map"&&page!="jobs"&&page!="goals";
            ScreenPage(page==""?"pause":phoneApp?"phone":"");return;
        }
        // Hub tabs: the same key opens its tab from anywhere and closes it again.
        if(page!="pause"&&page!="build"&&!CreatorOpen){
            string tab=Input.GetKeyDown(KeyCode.Tab)?"phone":Input.GetKeyDown(KeyCode.I)?"bag":Input.GetKeyDown(KeyCode.M)?"map":Input.GetKeyDown(KeyCode.J)?"jobs":Input.GetKeyDown(KeyCode.L)?"goals":null;
            if(tab!=null){
                bool here=page==tab||tab=="phone"&&(page=="phone"||IsApp(page))&&page!="map"&&page!="jobs"&&page!="goals";
                ScreenPage(here?"":tab);return;
            }
        }
        if(!Driving&&!CreatorOpen&&Input.GetKeyDown(KeyCode.B)){if(page=="")BuildMode();else ScreenPage("");return;}
        if((page=="pause"||page=="controls"||page=="keys")&&!Online)return;
        Avenues(Time.deltaTime);
        Vehicle();
        TickItems(Time.deltaTime);
        if(!client){
            int d=state.day,old=state.tick;
            state.Advance(Time.deltaTime);
            if(d!=state.day){SyncProps();Toast("New day! Fresh finds at the yard.");}
            if(old!=state.tick){if(server!=null)BroadcastTown();}
            if(Time.time>=saveAt){Save();saveAt=Time.time+12;}
        }
        UpdateSales();LightWorld();
        city.Crowd(pos,StreetClock,page=="chat"?focusedLocal:-1);PeopleTick();
        if(!Driving&&(page==""||page=="build")){
            if(!selfDown&&!Dreaming)MovePlayer();
            if(page=="build")Construction();
            else if(!selfDown&&!Dreaming)HandleGear();
        }
        CoreTick(Time.deltaTime);TalkCamera(Time.deltaTime);ShiftTick(Time.deltaTime);GuideTick();
    }
}
