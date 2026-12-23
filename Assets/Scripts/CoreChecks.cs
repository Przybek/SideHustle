using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using static Scenery;
using static TownState;
using static UnityEngine.Mathf;

// Playtest for the core systems: falls, weapons, heavy things, police, animals, sleep and the new pages.
public partial class Harbor {
    static bool Finite(Vector3 v)=>!(float.IsNaN(v.x+v.y+v.z)||float.IsInfinity(v.x+v.y+v.z));
    IEnumerator Beats(float seconds,Action each=null){
        float end=Time.time+seconds;
        while(Time.time<end){each?.Invoke();if(!selfDown&&!Driving)Look();CoreTick(Time.deltaTime);city.Crowd(pos,StreetClock,-1);yield return null;}
    }
    IEnumerator Until(Func<bool> done,float limit,Action each=null){
        float end=Time.time+limit;
        while(!done()&&Time.time<end){each?.Invoke();if(!selfDown&&!Driving)Look();CoreTick(Time.deltaTime);yield return null;}
    }
    void Face(Vector3 at){
        Vector3 a=Quaternion.LookRotation(at-(pos+Vector3.up*1.59f)).eulerAngles;yaw=a.y;pitch=a.x>180?a.x-360:a.x;Look();
    }
    void CoreRules(){
        var s=Fresh();s.wallet=20000;
        float woke=s.awake;s.Advance(HourLength*5);Must(Abs(s.awake-woke-5)<.01f,"rules / five hours awake");
        s.awake=30;string said=s.Sleep(8);Must(s.awake<7&&s.awake>5.9f&&s.nights==1,"rules / eight hours of sleep clear 24 hours of debt");
        s.bags[0]=3;s.wallet=1000;s.Collapse();Must(s.wallet==800&&s.BagTotal==0&&s.awake==0&&s.collapses==1,"rules / collapse costs a fifth and the pockets");
        s.wallet=20000;s.bags[1]=2;s.heat=70;s.Bust();Must(s.BagTotal==0&&s.heat==0&&s.busts==1,"rules / bust empties the bags");
        s.Act("move-take",0,Vector3.zero,Vector3.zero);
        int load=s.heavy.Count;Must(load>=2&&s.move>0,"rules / moving job puts furniture on the pavement");
        while(s.heavy.Exists(h=>h.job==1)){var h=s.heavy.First(q=>q.job==1);h.hp=60;s.Grip(h.id,0,h.pos);s.Heave(0,s.Tail);h.a=-1;h.cargo=false;h.pos=Addresses[s.moveTo].at;s.Arrived(h);}
        Must(s.move==0&&s.moves==1,"rules / furniture delivered pays out and closes the job");
        s.Act("deed",1,Warehouse,Vector3.zero);Must(s.Owns(1)&&!s.Owns(0),"rules / warehouse bought");
        var f=s.finds.First(o=>o.source>0);f.source=0;f.bag=true;s.Act("store",f.id,WarehouseShelf,Vector3.zero);Must(f.source==Shelf&&!f.bag,"rules / stored on the shelves");
        s.hour=23.99f;s.Advance(HourLength*.1f);Must(s.finds.Contains(f)&&f.source==Shelf,"rules / shelves survive midnight");
        s.Act("unstore",f.id,WarehouseShelf,Vector3.zero);Must(f.bag,"rules / back in the bag");
        s.Act("venture",0,Ventures[0].at,Vector3.zero);s.hour=10;s.Advance(HourLength*3);Must(s.Venture(0).till>15&&s.Venture(0).supply<40,"rules / business earns and uses stock");
        int cash=s.wallet;s.Act("collect",0,Ventures[0].at,Vector3.zero);Must(s.wallet>cash,"rules / till emptied");
        var p=s.SpawnHeavy(Pallet,Ventures[0].at,0);float stock=s.Venture(0).supply;s.Arrived(p);Must(s.Venture(0).supply>stock+20,"rules / pallet restocks");
        var deer=s.SpawnHeavy(Deer,Poacher,0);cash=s.wallet;s.Act("poach",0,Poacher,Vector3.zero);Must(s.wallet==cash+RoundToInt(190*1.25f)&&s.hunts==1,"rules / undamaged deer pays the premium");
        s.pots[0]=new Pot{strain=0,growth=1,care=10};s.Act("harvest",0,PotSpot(0),V(3,0,0));int fine=s.grade[0];
        s.pots[0]=new Pot{strain=0,growth=1,care=10};s.buds[0]=s.bags[0]=0;s.grade[0]=0;s.Act("harvest",0,PotSpot(0),V(-3,0,0));Must(fine>s.grade[0]+10,"rules / clean cuts beat a hack job");
        s.pots[0]=new Pot{strain=0};s.Act("water",0,PotSpot(0),V(1.15f,0,0));Must(s.pots[0].water==1,"rules / overwatered pot is full");
        for(int t=1;t<7;t++){s.Start((Trouble)t);Must(s.Happening==(Trouble)t&&s.headline!="","rules / event "+(Trouble)t);}
        s.Start(Trouble.Collector);var wanted=new Find{kind=Enumerable.Range(0,18).First(k=>Goods.list[k].type==TownState.Types[s.troubleTag]),wear=100};Must(s.Bid(wanted)==wanted.Price*2,"rules / collector pays double");
        var old=JsonUtility.FromJson<TownState>("{\"version\":3,\"wallet\":321,\"day\":4,\"hour\":9}");old.Upgrade();old.EnsureStreet();
        Must(old.wallet==321&&old.pots.Count>0&&old.ventures.Count==Ventures.Length&&old.heavy.Count==0,"rules / town saved before 0.8 loads");
        var copy=JsonUtility.FromJson<TownState>(JsonUtility.ToJson(s));Must(copy.ventures.Count==s.ventures.Count&&copy.deeds==s.deeds&&copy.heavy.Count==s.heavy.Count,"rules / new state survives a save");
    }
    IEnumerator CoreChecks(){CoreRules();yield return CoreBody();yield return CoreHeavy();yield return CoreLaw();yield return CorePages();yield return HobbyChecks();Debug.Log("DONE CORE");}
    void CoreStage(){
        // Somebody still lying under a couch from the last check would wake up over there, not here.
        if(selfDown){self.Rise();selfDown=false;self.gameObject.SetActive(third);}
        state.hour=11;LightWorld();notice="";markerName="";ScreenPage("");
        for(int i=0;i<8;i++)shiftAt=Time.time+999;                    // officers only when a check asks for them
        beastAt=Time.time+999;
        state.arsenal=14;state.ammo=12;state.shells=8;chamber[2]=6;chamber[3]=5;state.heat=0;
    }
    IEnumerator CoreBody(){
        CoreStage();
        // ---------- falling over ----------
        Teleport(V(62,.11f,9.2f));yaw=90;pitch=4;yield return Beats(.3f);
        Topple(ownId,V(4,3,0),1.4f);Must(selfDown,"body / player goes down");
        Vector3 low=pos;float over=1;yield return Beats(.32f,()=>over=Min(over,Vector3.Dot((self.Crown-self.Pelvis).normalized,Vector3.up)));yield return Shot("core_fall");
        yield return Beats(.6f,()=>over=Min(over,Vector3.Dot((self.Crown-self.Pelvis).normalized,Vector3.up)));yield return Shot("core_fall2");
        Must(over<.35f,"body / the fall turns the body over, tilt "+over.ToString("F2"));
        yield return Until(()=>!selfDown,7);
        Must(!selfDown&&Finite(pos)&&(pos-low).magnitude<9&&Abs(pos.y-Region.Ground(pos.x,pos.z))<1.2f,"body / player gets back up on the pavement "+pos);
        third=true;Gesture(1);yield return Beats(1.2f);yield return Shot("core_dance");Gesture(1);third=false;yield return Beats(.2f);
        // ---------- weapons ----------
        int person=city.people.FindIndex(t=>t.gameObject.activeSelf);
        Must(person>=0,"street / somebody is out walking");
        var walker=city.people[person].GetComponent<Resident>();
        Teleport(Region.OnLand(walker.transform.position-walker.transform.forward*4.5f));Face(walker.transform.position+Vector3.up*1.2f);
        PickTool(2);yield return Beats(.6f,()=>Face(walker.transform.position+Vector3.up*1.2f));Must(gripKind==2,"weapon / revolver in hand");
        notice="";yield return Shot("core_revolver");
        Face(walker.transform.position+Vector3.up*1.2f);Fire();
        yield return Beats(.12f);
        Must(state.ammo==11&&state.heat>5,"weapon / shot uses a round and draws heat");
        Must(walker.Down,"weapon / walker drops");yield return Beats(.35f);yield return Shot("core_shot");
        yield return Until(()=>!walker.Down,9);Must(!walker.Down&&Finite(walker.transform.position),"weapon / walker gets up again");
        readyAt=0;Teleport(Region.OnLand(V(40,0,84)));PickTool(3);yield return Beats(.5f);var stood=pos;Face(pos+V(0,1.4f,20));Fire();yield return Beats(.2f);yield return Beats(.5f);float slid=(pos-stood).magnitude;Must(state.shells==7&&slid>.6f&&slid<4,"weapon / shotgun slides the shooter from "+stood+" to "+pos+" heat "+state.heat+" down "+selfDown+" ["+notice+"] back "+slid.ToString("F2")+" m");
        shove=Vector3.zero;yield return Until(()=>!selfDown,8);
        PickTool(1);var post=city.neighbors[0];Teleport(post.transform.position+post.transform.forward*1.5f);Face(post.transform.position+Vector3.up*1.2f);yield return Beats(.4f);
        Swing();yield return Beats(.22f);yield return Shot("core_bat");yield return Beats(.2f);Must(post.Down,"weapon / bat connects, "+(post.transform.position-pos).ToString("F2")+" landed "+swingLanded);
        yield return Until(()=>!post.Down&&!post.fallen,14,()=>city.Crowd(pos,StreetClock,-1));Must(!post.Down&&(post.transform.position-post.home).magnitude<.3f,"weapon / neighbour walks back to their spot");
        // ---------- smoke and drinks ----------
        state.smokes=3;state.joints=2;state.coffees=1;tool=0;pocket=4;PickTool(4);Must(pocket==0,"pocket / cigarettes first");
        yield return Beats(.4f);Consume(true,true);yield return Beats(1.1f,()=>Consume(true,false));yield return Shot("core_smoke");Consume(false,false);yield return Beats(.25f);yield return Shot("core_exhale");
        Must(state.smokes==2&&calmUntil>Time.time,"pocket / one cigarette steadies the hands");puffs=0;
        state.awake=20;pocket=3;tool=4;Consume(false,true);yield return Beats(1.4f);Must(state.coffees==0&&Weary<17,"pocket / coffee buys hours");tool=0;
    }
    IEnumerator CoreHeavy(){
        CoreStage();
        state.heavy.Clear();state.loose=false;state.truck=V(24,0,-12);state.heading=270;city.PlacePickup(state.truck,Heading);Physics.SyncTransforms();
        var couch=state.SpawnHeavy(1,V(52,.11f,9.4f),0);var pig=state.SpawnHeavy(3,V(56,.11f,9.4f),0);RefreshHeavy();
        Teleport(V(52,.11f,7.6f));Face(V(52,.5f,9.4f));yield return Beats(.3f);Aim();
        Must(action=="heavy"&&target==couch.id,"heavy / couch can be grabbed ("+action+")");
        notice="";yield return Shot("core_couch");
        Interact();Must(couch.a==ownId&&Stride()<.5f,"heavy / one person only drags it");
        yield return Beats(1.3f,()=>{walkVelocity=V(1.6f,0,0);yaw=90;body.Move(V(1.6f,-1,0)*Time.deltaTime);});walkVelocity=Vector3.zero;yield return Shot("core_drag");
        Must(loads[couch.id].t.position.x>pos.x+.4f,"heavy / couch follows the hands");
        Request("letgo",0,pos);yield return Until(()=>!loads[couch.id].free,5);Must(couch.a<0&&couch.pos.y<.9f&&Finite(couch.pos),"heavy / set down and settled "+couch.pos);
        couch.b=-1;couch.a=ownId;Request("hurl",0,V(5,3,0));yield return Until(()=>!loads[couch.id].free,7);Must(couch.a<0&&couch.hp<100&&couch.hp>=5,"heavy / a throw damages the couch "+couch.hp+"%");
        couch.a=ownId;Teleport(state.Tail+V(1.2f,.1f,.6f));Request("heave",0,pos);Must(couch.cargo&&state.BedUse>=4,"heavy / loaded onto the bed");
        yield return Beats(.7f);Face(city.pickup.position+Vector3.up);yield return Shot("core_loaded");
        SpillHeavy(8,Vector3.right);Must(!couch.cargo&&loads[couch.id].free,"heavy / a hard bump throws it off");
        yield return Beats(.35f);yield return Shot("core_spill");yield return Until(()=>!loads[couch.id].free,8);Must(!couch.cargo||state.HeavyCargo==1,"heavy / spilled couch comes to rest");
        state.heavy.Clear();RefreshHeavy();
    }
    IEnumerator CoreLaw(){
        CoreStage();
        Teleport(V(70,.11f,9.4f));yaw=270;state.heat=30;state.bags[0]=2;state.wallet=600;
        var o=officers[0];o.at=o.wasAt=V(58,.11f,9.4f);o.yaw=90;o.goal=pos;o.mood=0;o.suspect=-1;o.bored=0;o.until=Time.time+70;o.actor=city.Officer(o.at,90,0);
        yield return Until(()=>page=="halt",14,()=>shiftAt=Time.time+99);Must(page=="halt","police / officer walks up and asks"+(page=="halt"?"":", mood "+o.mood+" at "+o.at+" stuck "+o.stuck.ToString("F1")+" lost "+o.lost.ToString("F1")+" sees "+Sees(o,pos,17)+" down "+selfDown+" page ["+page+"] heat "+state.heat+" me "+pos+(Physics.Linecast(o.at+Vector3.up*1.65f,pos+Vector3.up*1.2f,out var wall,Solid,QueryTriggerInteraction.Ignore)?" behind "+wall.transform.name+" "+wall.point:"")));
        notice="";yield return new WaitForSecondsRealtime(1.2f);yield return Shot("core_halt");
        ScreenPage("");Request("cop",0);Must(state.BagTotal==0&&state.heat<30&&state.wallet<600,"police / search takes the bags for a smaller fine");
        o.mood=0;o.bored=0;state.heat=80;state.wallet=1000;
        yield return Until(()=>selfDown,14,()=>shiftAt=Time.time+99);Must(selfDown&&state.busts==1&&state.wallet<1000,"police / chase ends in a tackle and a fine");
        yield return Shot("core_bust");yield return Until(()=>!selfDown,8);
        o.mood=3;o.suspect=ownId;state.heat=80;KnockLocal(500,V(3,3,0),1.5f);yield return Beats(.3f);Must(o.actor.Down,"police / officers fall like everyone else");
        Destroy(o.actor.gameObject);o.actor=null;state.heat=0;
        // ---------- animals ----------
        Teleport(Region.OnLand(Dens[0]+V(0,0,16)));yaw=180;yield return Beats(.2f);
        var bear=Hatch(Bear,Dens[0]);bear.at=Region.OnLand(Dens[0]+V(0,0,5));bear.yaw=20;var stag=Hatch(Deer,Dens[0]);stag.at=Region.OnLand(Dens[0]+V(-4,0,3));
        bear.mood=1;bear.until=Time.time+1.2f;Face(bear.at+Vector3.up*.6f);yield return Beats(.4f);notice="";yield return Shot("core_bear");
        yield return Until(()=>selfDown,9);Must(selfDown,"animals / the bear charges after a warning");Must(stag.mood==2||stag.pace>1,"animals / the deer bolts");
        yield return Until(()=>!selfDown,8);
        for(int i=0;i<9&&beasts.Contains(bear);i++)Wound((900+bear.id%100)*100+1,Vector3.right*4);
        Must(!beasts.Contains(bear)&&state.heavy.Exists(h=>h.kind==Bear&&h.hp==100),"animals / a bear becomes something to haul");
        yield return Beats(1.2f);foreach(var b in beasts)if(b.rig.t)Destroy(b.rig.t.gameObject);beasts.Clear();
        var game=state.heavy.Find(h=>h.kind==Bear);Teleport(Region.OnLand(game.pos+V(0,0,2.1f)));Face(game.pos+Vector3.up*.4f);yield return Beats(.2f);notice="";Aim();Must(action=="heavy","animals / bear can be dragged ("+action+", "+Distance(game.pos).ToString("F1")+" m, down "+selfDown+")");yield return Shot("core_carcass");
        state.heavy.Clear();RefreshHeavy();
    }
    IEnumerator CorePages(){
        CoreStage();
        yield return Beats(.2f);
        state.buds[0]=5;state.bags[0]=3;state.grade[0]=78;state.baggies=12;state.papers=6;state.wallet=3400;state.parts=6;
        IEnumerator Page(string name,Vector3 at,Vector3 look,int id=0){
            Teleport(Region.OnLand(at));Face(look);yield return Beats(.15f);notice="";selected=id;ScreenPage(name);yield return new WaitForSecondsRealtime(1.7f);yield return Shot("page_"+name);
        }
        yield return Page("table",PackTable+V(0,0,1.7f),PackTable+Vector3.up);
        state.awake=26;yield return Page("sleep",Bed+V(0,0,1.9f),Bed+Vector3.up*.7f);
        yield return Page("wreck",WreckBays[0]+V(0,0,4.2f),WreckBays[0]+Vector3.up*.7f,state.wrecks[0].id);
        yield return Page("venture",Ventures[1].at+V(0,0,-2.4f),Ventures[1].at+Vector3.up*1.3f,1);
        yield return Page("deed",House+V(0,0,5.5f),House+Vector3.up*1.5f);
        state.deeds=3;yield return Page("shelf",WarehouseShelf+V(0,0,2.4f),WarehouseShelf+Vector3.up);ScreenPage("");
        Teleport(PotSpot(0)+V(.5f,.2f,1.7f));state.pots[0]=new Pot{strain=0,growth=.62f,water=.1f,care=5};state.pots.Add(new Pot{strain=1,growth=1,care=12});Face(PotSpot(0)+Vector3.up*.9f);yield return Beats(.2f);Aim();notice="";
        Must(action=="pot","camper / pot in reach");state.heat=34;tool=5;yield return Beats(.4f);Aim();yield return Shot("core_pots");
        Skill("Trim the plant",3,.95f,.13f,"snip","scrape",_=>{});yield return Beats(.3f);yield return Shot("core_skill");skillDone=null;tool=0;
        // ---------- sleep ----------
        Teleport(Bed+V(0,.2f,1.8f));state.awake=22;pep=0;int night=state.nights;Request("sleep",8);
        Must(state.nights==night+1&&state.awake<1,"sleep / host sends the crew to bed");yield return new WaitForSecondsRealtime(1.4f);yield return Shot("core_morning");yield return new WaitForSecondsRealtime(3.4f);
        state.awake=49;pep=0;yield return Beats(.2f);Must(state.collapses==1&&state.awake<1,"sleep / 48 hours end at the clinic");yield return new WaitForSecondsRealtime(4.6f);
        state.awake=0;
    }
}
