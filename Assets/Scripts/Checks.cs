using UnityEngine;
using System.IO;
using System.Collections;
using System.Linq;
using static TownState;
using static Scenery;

public partial class Harbor{
    int failures;bool partial;                         // a single part reports every failure before it leaves
    void Must(bool ok,string desc){
        if(!ok){Debug.LogError("FAIL "+desc);failures++;}
        else Debug.Log("PASS "+desc);
    }
    // Names whatever stands right in front of the player.
    string InTheWay(Vector3 dir){
        string s="";foreach(var c in Physics.OverlapCapsule(pos+dir*.45f+Vector3.up*.4f,pos+dir*.45f+Vector3.up*1.5f,.4f,~0,QueryTriggerInteraction.Ignore))if(c!=body)s+=" / "+c.transform.parent?.name+" "+c.name+" "+c.bounds.min.ToString("F1")+c.bounds.max.ToString("F1");
        return s;
    }
    IEnumerator Shot(string name){
        for(int i=0;i<4;i++)yield return null;
        yield return new WaitForEndOfFrame();
        var tex=ScreenCapture.CaptureScreenshotAsTexture();
        var dir=Path.GetFullPath(Path.Combine(Application.dataPath,"../../Playtest11"));
        Directory.CreateDirectory(dir);
        File.WriteAllBytes(Path.Combine(dir,name+".png"),tex.EncodeToPNG());
        Destroy(tex);
    }
    IEnumerator Check(){
        if(args.Contains("--local-server")||args.Contains("--local-guest")){
            bool master=args.Contains("--local-server");
            if(master)HostGame(true);else{code="123456";address="127.0.0.1";JoinGame();}
            // Generous, because loading the town twice on a busy PC takes a while. The guest knocks again if the host is not up yet.
            float deadline=Time.unscaledTime+150,knock=Time.unscaledTime+3;
            while((!inGame||(master&&peers.All(q=>!q.ready)))&&Time.unscaledTime<deadline){
                if(!master&&!inGame&&host==null&&Time.unscaledTime>knock){knock=Time.unscaledTime+3;JoinGame();}
                yield return null;
            }
            Must(inGame&&Online,"Connected");
            if(!inGame)yield break;
            int first=master?peers.First(q=>q.ready).id:ownId;     // a guest who had to knock twice is not number 1
            Request("take",1);
            while(Time.unscaledTime<deadline&&state.BagCount<1)yield return null;
            yield return new WaitForSecondsRealtime(1.3f);
            Must(state.BagCount==1&&state.finds.Count(o=>o.id==1)==1,"one shared pickup");
            if(!master)Request("throw",1,V(0,-.8f,.6f)*1.32f);
            while(Time.unscaledTime<deadline&&state.BagCount!=0)yield return null;
            while(Time.unscaledTime<deadline&&state.finds[0].airborne){
                TickItems(Time.deltaTime);
                yield return null;
            }
            Must(state.BagCount==0&&state.finds[0].positioned&&!state.finds[0].airborne,"guest throw settled by host");
            yield return new WaitForSecondsRealtime(.32f);
            Request("take",1);
            while(Time.unscaledTime<deadline&&state.BagCount!=1)yield return null;
            Must(state.BagCount==1&&state.finds.Count(o=>o.id==1)==1,"one shared pickup after throw");
            if(!master){
                Teleport(state.Tail-Vector3.right*1.6f);yield return new WaitForSecondsRealtime(.32f);
                Request("loadall");yield return new WaitForSecondsRealtime(.41f);Request("straps");yield return new WaitForSecondsRealtime(.21f);ToggleSeat();
            }
            while(Time.unscaledTime<deadline&&driver<0)yield return null;
            Must(driver==first&&state.CargoCount==1,"shared truck and guest driver");
            Must(!state.loose&&state.finds[0].cargo,"guest secured load replicated");
            if(master){
                Teleport(state.truck+Vector3.forward*2);ToggleSeat();
                Must(Riding,"host riding shotgun");yield return new WaitForSecondsRealtime(.4f);
                while(controls.z<.5f&&Time.unscaledTime<deadline&&driver==first)yield return null;
                Must(controls.z>.5f,"received guest throttle");
                Simulate(.08f,controls);Simulate(.08f,controls);
                for(float end=Time.unscaledTime+1.7f;Time.unscaledTime<end;){Avenues(Time.deltaTime);yield return null;}
            }else{
                while(Time.unscaledTime<deadline&&passenger!=0)yield return null;
                controls=Vector3.forward;
                for(float end=Time.unscaledTime+1.1f;Time.unscaledTime<end;){Avenues(Time.deltaTime);yield return null;}Must(passenger==0,"passenger visible to driver");
            }
            Must(state.truck.x>24.04f,"replicated motion");
            if(!master)Must(trafficTarget!=null&&trafficTarget.Length==Cars*2&&Live()>3,"replicated traffic");
            if(master){
                while(Time.unscaledTime<deadline&&peers.All(p=>!p.ready||p.id<=first))yield return null;
                Must(peers.Count(p=>p.ready)==1&&driver==-1&&passenger==-1,"departed driver's seats released");
            }else{
                yield return new WaitForSecondsRealtime(1.7f);
                ExitTown();ScreenPage("lan");yield return new WaitForSecondsRealtime(.42f);
                code="123456";address="127.0.0.1";JoinGame();
                while(Time.unscaledTime<deadline&&!inGame)yield return null;
                Must(inGame&&client&&ownId>first,"guest rejoins existing town");
            }
            Must(state.CargoCount==1&&state.BagCount==0&&!state.loose&&state.finds.Count(o=>o.id==1&&o.cargo)==1,
                "one secured radio after reconnect");
            Teleport(YardSpot(0,V(-1.17f,0,-1.66f)));
            yield return new WaitForSecondsRealtime(.55f);
            Request("yardsale",state.yardOffers[0].ticket);
            yield return new WaitForSecondsRealtime(.8f);
            Must(state.yardOffers[0].sold&&state.BagCount==1&&state.wallet==165,"LAN / competing buyers pay once after reconnect");
            // Work and favours belong to the crew: the guest does both, the host counts.
            var ray=People.Of("ray");
            if(master){yield return new WaitForSecondsRealtime(.6f);state.Venture(3).level=1;state.Venture(3).supply=80;state.sold=1;Changed();}
            while(Time.unscaledTime<deadline&&state.Venture(3).level<1)yield return null;
            int purse=state.wallet,wage=state.ShiftPay(3,5,9,6);
            if(!master){
                Teleport(TownState.Ventures[3].at);yield return new WaitForSecondsRealtime(.6f);Request("shift",3,new Vector3(5,9,6));yield return new WaitForSecondsRealtime(.4f);
                Request("shift",3,new Vector3(5,9,6));Teleport(WhereIs(ray.id).at+Vector3.forward);yield return new WaitForSecondsRealtime(.6f);Request("favour-yes",ray.id);
            }
            while(Time.unscaledTime<deadline&&!state.Agreed(ray))yield return null;
            Must(state.wallet==purse+wage&&state.Venture(3).best==5,"LAN / the guest's shift is paid once, +"+(state.wallet-purse)+" of "+wage);
            Must(state.Agreed(ray),"LAN / a favor the guest accepted is everybody's");yield return new WaitForSecondsRealtime(.5f);
            int purseNow=state.wallet;
            // The small stuff, used by the guest and seen by both.
            deadline=Time.unscaledTime+90;
            IEnumerator Both(System.Func<bool> ok,string what){while(!ok()&&Time.unscaledTime<deadline)yield return null;Must(ok(),"LAN / "+what);}
            if(!master){Teleport(Gumballs[0]+V(.1f,0,-1.15f));yield return new WaitForSecondsRealtime(.5f);Request("toy-capsule",0);}
            yield return Both(()=>capsuleBy>0&&(master||capsuleBy==ownId),"guest's capsule drops on both screens");
            Must(state.wallet<=purseNow||state.toyFifties==1,"LAN / capsule paid from the shared wallet");
            if(!master){Teleport(NeighborSites[1]+V(0,0,1.6f));yield return new WaitForSecondsRealtime(.5f);Request("errand",9);}
            yield return Both(()=>state.RunIndex==3&&state.activeRun==0&&state.NextNeighbor==5,"guest starts one of the new deliveries for the crew");
            if(!master){Teleport(OddPlots[0].stand+V(0,.1f,.9f));yield return new WaitForSecondsRealtime(.5f);Request("odd-mow",0);}
            yield return Both(()=>state.oddLawns[0].by>1&&(master||state.oddLawns[0].by==ownId+1),"guest holds the mower on both screens");
            if(master)yield return new WaitForSecondsRealtime(1.35f);
            Application.Quit(failures>0?3:0);yield break;
        }
        calm=true;                                      // checks drive on empty streets, traffic has its own part
        // --only=name runs one self-contained part, so slow parts can run side by side.
        string only=args.FirstOrDefault(a=>a.StartsWith("--only="))?.Substring(7);
        if(only!=null){
            StreetMesh.keep=only=="solid";partial=true;Application.logMessageReceived+=(text,stack,type)=>{if(type==LogType.Exception)Application.Quit(4);};
            StartGame();yield return null;
            switch(only){
                case "core":yield return CoreChecks();break;
                case "cars":DriveChecks();CarChecks();TrafficChecks();yield return CarFilms();yield return LiveStreet();break;
                case "live":yield return LiveStreet();break;
                case "rules":CoreRules();break;
                case "walk":yield return WalkChecks();break;
                case "bump":yield return BumpChecks();break;
                case "body":yield return CoreBody();break;
                case "heavy":yield return CoreHeavy();break;
                case "law":yield return CoreLaw();break;
                case "pages":yield return CorePages();break;
                case "hobby":yield return HobbyChecks();break;
                case "people":yield return PeopleChecks();break;
                case "streets":yield return StreetChecks();break;
                case "solid":yield return SolidChecks();break;
                case "guide":yield return GuideChecks();break;
                case "favours":yield return FavourChecks();break;
                case "shift":yield return ShiftChecks();break;
                case "trade":yield return TradeChecks();break;
                case "draws":yield return DrawChecks();break;
                case "audio":yield return AudioChecks();break;
                case "odd":case "photo":case "toys":case "antics":yield return FunChecks(only);break;
                default:Must(false,"unknown part "+only);break;
            }
            Debug.Log("DONE PINEBAY");Application.Quit(failures>0?3:0);yield break;
        }
        yield return Shot("title");
        ScreenPage("controls");yield return Shot("controls");ScreenPage("keys");yield return Shot("keys");
        fov=84;ApplyControls();Must(cam.fieldOfView==84,"camera FOV applied");fov=70;
        ScreenPage("credits");yield return Shot("credits");ScreenPage("menu");
        Vector3 velocity=Approach(Vector3.zero,Vector3.right*4,true,1f/60);
        Must(velocity.x>0&&velocity.x<4&&Approach(velocity,Vector3.zero,true,1f/60)==Vector3.zero,"progressive walking and braking");
        StartGame();
        var design=Resources.Load<PinebayLayout>("PinebayLayout");
        var built=city.root.Find("Pinebay • Authored");
        Must(design && built && built.childCount==design.items.Count && design.items.Count>0,"world uses authored Pinebay layout");
        if(design&&built)Must(design.items.Select((p,i)=>built.GetChild(i).gameObject.activeSelf==Region.Keep(p)&&
            ((Region.Keep(p)?Region.LayoutPoint(p):p.position)-built.GetChild(i).position).sqrMagnitude<.0001f).All(v=>v),"authored coordinates preserved and legacy foliage follows relief");
        Aim();Must(action=="search","aim on spawn");
        Must(state.finds.All(o=>o.source>0),"no street spawns");
        notice="";
        yield return Shot("town");
        ScreenPage("pause");yield return new WaitForSecondsRealtime(.18f);yield return Shot("pause");ScreenPage("");
        Interact();yield return Shot("search");ScreenPage("");Request("take",1);Must(state.BagCount==1,"take");
        notice="";yield return new WaitForSecondsRealtime(.44f);yield return Shot("hands");
        yield return HandMotionChecks();
        yield return HandlingChecks();
        yield return YardChecks();
        var fan=new Find{id=++state.seq,kind=5,wear=80,bag=true};state.finds.Add(fan);HoldItem(fan.id);yield return new WaitForSecondsRealtime(.46f);yield return Shot("fan");state.finds.Remove(fan);HoldItem(1);ScreenPage("bag");yield return Shot("bag");
        ScreenPage("phone");yield return Shot("phone");
        ScreenPage("map");yield return Shot("map");ScreenPage("jobs");yield return Shot("jobs");
        ScreenPage("market");yield return Shot("stocks");
        Request("buy",1);Request("trade",1);Request("deposit");Request("withdraw");
        Must(state.wallet==200&&state.Equity==0,"bank and market");
        ScreenPage("");
        Request("take",2);Request("take",3);
        Teleport(state.Tail-Vector3.right*1.41f);yaw=-90;Look();Aim();Must(action=="bed","tailgate");
        Request("loadall");Must(state.CargoCount==3&&state.BagCount==0,"load truck");
        Must(!state.InPawnZone,"start outside unloading zone");
        state.Act("sellbed",0,Pawn,Vector3.zero);Must(state.CargoCount==3,"reject remote sale");
        yield return new WaitForSecondsRealtime(.6f);
        ScreenPage("bed");yield return Shot("bed");ScreenPage("");
        Request("straps");Must(!state.loose,"straps hold the load");
        yield return CabChecks();
        ToggleSeat();Must(Driving,"enter truck");notice="";
        Track(Names.Pawn,Pawn);
        for(int i=0;i<104;i++)Simulate(.016f,V(state.heading>218?-1:0,0,1));
        Chase();yield return Shot("drive");
        for(int i=0;i<60;i++)Simulate(.016f,Vector3.up);
        Debug.Log("Parked "+state.truck+" heading "+state.heading);
        Must(state.truck.x>30&&speed==0,"drive and brake");
        ToggleSeat();Must(!Driving&&body.enabled,"exit truck");
        Must(state.InPawnZone,"drive into unloading zone");
        Physics.SyncTransforms();yaw=0;
        for(int i=0;i<200&&pos.z<5;i++)body.Move(V(0,-.045f,.095f));
        for(int i=0;i<210&&Mathf.Abs(pos.x-Pawn.x)>.08f;i++)body.Move(V(Mathf.Sign(Pawn.x-pos.x)*.09f,-.04f,0));
        Must(Mathf.Abs(pos.x-Pawn.x)<.2f,"walk clear of parked truck");
        for(int i=0;i<140;i++){
            body.Move(V(0,-.045f,.105f));
            if(i%15==0)yield return null;
            if(pos.z>=Pawn.z+.35f)break;
        }
        Must(pos.z>12 && pos.y>-.6f,"walk to shop, "+pos+InTheWay(Vector3.forward));
        pitch=1;Look();Aim();
        Must(action=="pawn","pawn counter");
        notice="";yield return Shot("counter");ScreenPage("pawn");yield return Shot("pawn");
        int had=state.wallet,due=state.Reward;Request("job",1);Must(state.wallet==had+due&&state.sold==1,"order, "+had+" + "+due+" = "+state.wallet+", sold "+state.sold+" ["+notice+"]");
        Request("sellbed");Must(state.CargoCount==0&&state.sold==3,"truckload sale, "+state.CargoCount+" left, sold "+state.sold+" ["+notice+"]");
        ScreenPage("");
        for(int i=0;i<Desks.Length;i++){
            int side=1;
            Teleport(Desks[i]-Vector3.forward*side*5.6f);yaw=side==1?0:180;
            for(int j=0;j<39;j++)body.Move(V(0,-.038f,.1f*side));
            Look();Aim();Must(action=="store"&&target==i,"walk inside "+StoreNames[i]);
            if(i==0){notice="";yield return Shot("mart");Interact();yield return new WaitForSecondsRealtime(1.6f);yield return Shot("shop");ScreenPage("");}
        }
        for(int i=0;i<Bins.Length;i++){
            int side=i==7||i==4||i==5||i==0?1:i==6?-1:0;
            Vector3 offset=side==0?Vector3.forward*(i==1||i==3?1.52f:-1.52f):Vector3.right*side*1.52f;
            Teleport(Bins[i]+offset);yaw=Quaternion.LookRotation(-offset).eulerAngles.y;Look();Aim();
            Must(action=="search"&&target==i,"reachable "+BinNames[i]);
        }
        var legacy=Fresh();legacy.Act("take",1,Spawn,Vector3.zero);legacy.version=1;legacy.wallet=1999;
        legacy.Upgrade();Must(legacy.version==3&&legacy.BagCount==1&&legacy.wallet==1999&&legacy.finds.All(o=>o.bag||o.source>0),"old town upgrade");
        var migrated=Fresh();
        migrated.version=2;migrated.owned=true;migrated.truck=Vector3.zero;
        migrated.builds.Add(new Structure{kind=4,pos=V(22,0,-16)});
        migrated.finds[0].cargo=true;migrated.finds[0].source=0;
        migrated.finds[1].source=0;migrated.finds[1].pos=Vector3.zero;
        migrated.Upgrade();migrated.Upgrade();
        Must(migrated.owned&&migrated.builds[0].pos==Center&&migrated.truck.x==24&&migrated.CargoCount==1&&migrated.finds[1].pos==Bins[0],"0.2 relocation and cargo");
        var tempState=Fresh();tempState.wallet=1500;
        tempState.Act("shop",0,Desks[0],Vector3.zero);tempState.Act("shop",0,Desks[1],Vector3.zero);
        Must(tempState.Capacity==9&&tempState.CargoMax==12&&tempState.wallet==1085,"shop upgrades");
        tempState.Act("shop",0,Desks[3],Vector3.zero);
        Must(tempState.day==2&&tempState.hour==8,"motel");
        tempState.Act("shop",0,Desks[2],Vector3.zero);Must(tempState.bank==1035&&tempState.wallet==0,"bank desk");
        tempState.Act("shop",1,Desks[2],Vector3.zero);
        var audioGear=tempState.finds.First(o=>o.kind==10||o.kind==7||o.kind==3||o.kind==13);
        tempState.Act("take",audioGear.id,audioGear.pos,Vector3.zero);
        tempState.Act("shop",0,Desks[5],Vector3.zero);Must(audioGear.wear==100,"repair shop");
        int before=tempState.wallet;tempState.Act("shop",1,Desks[4],Vector3.zero);
        Must(tempState.wallet==before+audioGear.Price*2,"audio sale");
        foreach(var f in tempState.finds.Take(3))tempState.Act("take",f.id,f.pos,Vector3.zero);
        tempState.Act("loadall",0,tempState.Tail,Vector3.zero);tempState.truck=Desks[6]+Vector3.back*8;
        before=tempState.wallet+tempState.CargoValue+110;tempState.Act("shop",0,Desks[6],Vector3.zero);
        Must(tempState.wallet==before&&tempState.CargoCount==0,"dock delivery");
        markerName="";notice="";
        state.truck=V(24,0,-12);state.heading=270;city.PlacePickup(state.truck,Heading);
        calm=false;BeginTraffic();                      // the pictures and the frame rate need the busy streets
        Teleport(Region.OnLand(V(298,0,65)));yaw=-22;pitch=-5;Look();Aim();yield return Shot("suburb");
        Teleport(Bins[7]+Vector3.right*10);yaw=-86;pitch=2;Look();Aim();yield return Shot("woods");
        Teleport(V(-413,0,77));yaw=-55;pitch=-15;Look();Aim();yield return Shot("river");
        Teleport(V(-3,0,-4));yaw=77;pitch=-9;Look();Aim();city.Crowd(pos,Time.time);yield return Shot("street");
        Track(Names.Casino,Table);ScreenPage("map");yield return Shot("gps");ScreenPage("");markerName="";
        Teleport(V(81,0,86));yaw=18;pitch=-23;Look();Aim();yield return Shot("downtown");
        Teleport(V(112,0,124));yaw=19;pitch=-18;Look();Aim();notice="";
        yield return Shot("lucky");
        Teleport(V(83,0,127));yaw=63;pitch=-28;Look();Aim();yield return Shot("hotel");
        Teleport(V(4,0,-4));yaw=67;pitch=-8;state.hour=16.78f;LightWorld();Look();Aim();
        yield return Shot("avenue");
        float start=Time.realtimeSinceStartup;
        var times=new float[240];
        var sample=new FrameTiming[1];
        double cpu=0,gpu=0;int samples=0;
        for(int frame=0;frame<times.Length;frame++){
            FrameTimingManager.CaptureFrameTimings();
            yield return null;
            times[frame]=1000*Time.unscaledDeltaTime;
            if(FrameTimingManager.GetLatestTimings(1,sample)>0){
                cpu+=sample[0].cpuFrameTime;gpu+=sample[0].gpuFrameTime;samples++;
            }
        }
        var seconds=Time.realtimeSinceStartup-start;
        System.Array.Sort(times);
        Debug.Log($"PROFILE Avenue {Screen.width}x{Screen.height} {times.Length/seconds:F1} fps p50 {times[120]:F2} p95 {times[227]:F2} p99 {times[237]:F2} ms CPU {cpu/Mathf.Max(1,samples):F2} GPU {gpu/Mathf.Max(1,samples):F2} ms n={samples} alloc {UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong()/1048576} MiB active {FindObjectsByType<Transform>(FindObjectsSortMode.None).Length}");
        calm=true;BeginTraffic();
        state.hour=9;LightWorld();
        Teleport(Table+Vector3.back*2.7f);yaw=0;pitch=2;Look();Aim();Must(action=="blackjack","table");
        yield return Shot("interior");
        Request("deal",10);ScreenPage("blackjack");yield return Shot("cards");
        if(state.wager!=0)Request("stand");Must(state.wager==0,"settle");
        Request("spin",10);Must(state.spinId==1,"spin");ScreenPage("slots");yield return Shot("slots");
        Teleport(Lot);Request("lot");Must(!state.owned,"unaffordable");
        state.wallet=2500;Request("lot");Must(state.owned&&state.wallet==1700,"lot");
        Teleport(Center+Vector3.forward*7);yaw=180;Look();
        Request("build",4,Center);Request("build",3,Center+Vector3.right*5);
        Must(state.builds.Count==2,"construction");
        ScreenPage("");Aim();yield return Shot("built");
        var copy=JsonUtility.FromJson<TownState>(JsonUtility.ToJson(state));
        Must(copy.wallet==state.wallet&&copy.owned&&copy.builds.Count==2,"save roundtrip");
        var watch=state.finds.Find(o=>o.Watch);
        if(watch==null){watch=new Find{id=++state.seq,source=8,kind=8,pos=Bins[7],wear=80,grade=TownState.WatchGrade()};state.finds.Add(watch);}
        Must(new Find{kind=8}.Price==120,"unverified watch pays $120");
        state.Act("take",watch.id,watch.pos,Vector3.zero);
        state.Act("verify",watch.id,Pawn,Vector3.zero);
        Must(watch.checkedOut&&watch.Price==watch.grade,"appraisal");
        int cash=state.wallet;
        state.Act("sell",watch.id,Pawn,Vector3.zero);
        state.Act("sell",watch.id,Pawn,Vector3.zero);
        Must(state.wallet==cash+watch.grade,"single sale");
        state.hour=23.999f;state.Advance(1);
        Must(state.day==2&&state.finds.Count(o=>o.source>0)>=20,"midnight restock");
        var temp=Path.Combine(Application.temporaryCachePath,"pinebay-check-"+System.Guid.NewGuid().ToString()+".json");
        try{
            File.WriteAllText(temp,"{}");File.WriteAllText(temp+".next",JsonUtility.ToJson(new SaveSlot{town=state,position=pos,yaw=yaw}));
            File.Replace(temp+".next",temp,temp+".old");
            var slot=JsonUtility.FromJson<SaveSlot>(File.ReadAllText(temp));
            Must(slot.town.day==2&&slot.town.wallet==state.wallet&&slot.town.builds.Count==2,"disk save");
        }finally{File.Delete(temp);File.Delete(temp+".old");}
        state.truck=V(40,0,0);state.heading=180;steer=0;
        bool bounce=false;
        for(int i=0;i<160;i++){
            Simulate(.016f,Vector3.forward);
            if(speed<-.5f){bounce=true;break;}
        }
        Must(bounce&&state.truck.z<10&&shake>0,"truck rebounds and impact feedback");
        float z=state.truck.z;
        for(int i=0;i<50;i++)Simulate(.016f,Vector3.back);
        Must(speed<0&&state.truck.z<z-1,"reverse out of collision");
        state.truck=V(0,0,0);state.heading=180;speed=slide=steer=yawKick=recoil=0;
        var post=new GameObject("Test bollard").AddComponent<BoxCollider>();post.size=V(.15f,2,.15f);post.transform.position=V(1.23f,1,9);
        Physics.SyncTransforms();bounce=false;
        for(int i=0;i<160;i++){Simulate(.016f,Vector3.forward);if(speed<-.5f){bounce=true;break;}}
        Must(bounce&&state.truck.z<6.56f,"front corner catches 15cm pole");
        post.enabled=false;Destroy(post.gameObject);
        state.truck=V(0,0,0);state.heading=90;speed=slide=steer=yawKick=recoil=0;
        for(int i=0;i<35;i++)Simulate(.016f,V(1,0,1));
        Must(state.heading>94&&state.truck.z>0,"steer through turn");
        DriveChecks();
        RecoveryChecks();
        ItemPhysicsChecks();
        yield return RegionChecks();
        TrafficChecks();calm=false;BeginTraffic();
        NeighborChecks();
        state.hour=10;LightWorld();state.truck=V(24,0,-12);state.heading=270;
        city.PlacePickup(state.truck,Heading);
        ScreenPage("");notice="";markerName="";
        void View(Vector3 at,Vector3 target){
            Teleport(at);
            Vector3 angles=Quaternion.LookRotation(target-(pos+Vector3.up*1.59f)).eulerAngles;
            yaw=angles.y;pitch=angles.x;city.Crowd(pos,432);Physics.SyncTransforms();Look();Aim();
        }
        for(int i=0;i<NeighborSites.Length;i++){
            Vector3 site=NeighborSites[i];
            float side=i==0||i==1||i==5?1:-1;
            View(V(site.x,0,site.z+side*2.39f),site+Vector3.up*1.31f);
            Must(action=="neighbor"&&target==i,"meet "+NeighborNames[i]);
            yield return new WaitForSecondsRealtime(.32f);
            yield return Shot("meet"+i);
            if(i==0){Interact();yield return new WaitForSecondsRealtime(1.8f);yield return Shot("ray");ScreenPage("");Request("errand",0);notice="";}
            if(i==1)Request("errand",1);
            if(i==3)Request("errand",2);
        }
        Must(state.runsDelivered==1,"lunch via world positions");
        notice="";View(V(10.24f,0,-4),V(13,1.08f,-7.72f));yield return Shot("cart");
        View(V(35,.04f,-32.5f),V(57,2.38f,-32.5f));yield return Shot("courtyard");
        View(V(23,.04f,95.7f),V(26,1.18f,99.7f));yield return Shot("cafe");
        View(V(54,0,95),V(58,1.28f,92));yield return Shot("marketday");
        View(V(23,0,-22.3f),V(26,1.4f,-23));yield return Shot("phonecall");
        View(V(124,0,133),V(126,1.25f,137));yield return Shot("dancers");
        View(V(-413,0,81),V(-422,1,77));yield return Shot("boats");
        var actor=city.neighbors[4];
        bool finite=true;
        foreach(Motion m in System.Enum.GetValues(typeof(Motion))){
            actor.Play(m,1,true);
            for(int j=0;j<90;j++){
                actor.Sample(1f/30);
                var tip=actor.Joint(6).position;
                finite&=Vector3.Distance(tip,actor.transform.position)<2.4f;
                finite&=Mathf.Abs(Vector3.Distance(actor.Joint(8).position,actor.Joint(9).position)-.2744f)<.015f;
            }
        }
        Must(finite,"sample 18 imported skeletal tracks");
        actor.Play(Motion.Dance,1,true);
        var hand=actor.Joint(10).position;actor.Sample(.43f);
        Must(Vector3.Distance(hand,actor.Joint(10).position)>.08f,"dancer hand motion");
        Debug.Log("DONE PINEBAY");Application.Quit(failures>0?3:0);
    }
}
