using System.Collections;
using System.Linq;
using UnityEngine;
using static Scenery;
using static TownState;
using static UnityEngine.Mathf;

// Playtest for the things on the street that take a dollar.
public partial class Harbor {
    partial void ToyPart(ref IEnumerator run)=>run=ToyChecks();
    void ToyRules(){
        var s=Fresh();Must(s.toyCans.Length==CanHomes.Length&&s.toyBells==0,"toys / a new town has every can in place");
        // ---------- what it costs and what comes back ----------
        s.wallet=100;var no=s.ToySwing(100,Striker+V(1.6f,0,0),out bool prize);
        Must(no==null&&prize&&s.wallet==100-SwingCost+BellPrize,"toys / the first bell of the day pays $5");
        no=s.ToySwing(100,Striker+V(1.6f,0,0),out prize);Must(no==null&&!prize&&s.wallet==100-2*SwingCost+BellPrize,"toys / the second one is for the applause");
        for(int i=0;i<9;i++)s.ToySwing(100,Striker+V(1.6f,0,0),out _);Must(s.wallet<100&&s.sold==0,"toys / an evening at the striker costs money, "+s.wallet+" left of 100");
        int cash=s.wallet;
        Must(s.ToySwing(100,Vector3.zero,out _)!=null&&s.ToyCapsule(0,Vector3.zero,.5f,out _)!=null&&s.ToyPony(Vector3.zero)!=null&&s.ToyCall(0,Vector3.zero)!=null&&s.wallet==cash,"toys / nothing works from across town");
        Must(s.ToyCapsule(-1,Gumballs[0],.5f,out _)!=null&&s.ToyCapsule(99,Gumballs[0],.5f,out _)!=null&&s.ToyCall(-1,Payphones[0])!=null&&s.ToyCall(99,Payphones[0])!=null&&s.wallet==cash,"toys / made-up numbers are refused");
        s.wallet=0;Must(s.ToySwing(100,Striker,out _).StartsWith("Need $")&&s.ToyCapsule(0,Gumballs[0],.5f,out _).StartsWith("Need $")&&s.ToyPony(Pony).StartsWith("Need $")&&s.ToyCall(0,Payphones[0]).StartsWith("Need $")&&s.wallet==0,"toys / no money, no fun");
        // A machine emptied fifty at a time, every day of the week
        var dice=new System.Random(5);var seen=new int[7];const int draws=6000;s.wallet=cash=100000;
        for(int i=0;i<draws;i++){if(i%50==0)s.toyFifties=0;s.ToyCapsule(i%2,Gumballs[i%2],(float)dice.NextDouble(),out int inside);seen[inside]++;}
        float back=1+(s.wallet-cash)/(float)draws;
        Must(back<.6f&&back>.05f&&seen.All(n=>n>0),"toys / a capsule returns "+back.ToString("0.00")+" of every dollar, kinds "+string.Join(" ",seen));
        s.toyFifties=0;s.ToyCapsule(0,Gumballs[0],.9999f,out int first);s.ToyCapsule(0,Gumballs[0],.9999f,out int second);Must(first==Fifty&&second==Gum,"toys / one big bill a day");
        s.toyCoins=0;cash=s.wallet;Must(s.ToyCoinReturn()&&!s.ToyCoinReturn()&&s.wallet==cash+FoundCoins,"toys / the coin return pays once a day");
        s.Annoy(77);s.Annoy(77);s.Annoy(77);Must(s.Mood(77)==-1,"toys / nobody holds a real grudge over a prank");
        // ---------- the calendar and old files ----------
        s.toyBells=3;s.toyFifties=1;s.toyCoins=1;s.toyCans[0]=V(1,0,1);s.toyCans[2]=V(0,-50,0);
        var copy=JsonUtility.FromJson<TownState>(JsonUtility.ToJson(s));Must(copy.toyBells==3&&copy.toyCans[0]==V(1,0,1)&&copy.CanGone(2),"toys / the day survives a save");
        s.hour=23.99f;s.Advance(HourLength*.1f);Must(s.toyBells+s.toyFifties+s.toyCoins==0&&s.toyCans.SequenceEqual(CanHomes)&&s.toyCans!=CanHomes,"toys / everything is back in place in the morning");
        var old=JsonUtility.FromJson<TownState>("{\"version\":3,\"wallet\":321,\"day\":4,\"hour\":9}");old.toyCans=null;old.Upgrade();old.EnsureStreet();
        Must(old.wallet==321&&old.toyCans!=null&&old.toyCans.SequenceEqual(CanHomes),"toys / a town from before the cans gets them");
        old.toyCans=new Vector3[2];old.EnsureStreet();Must(old.toyCans.SequenceEqual(CanHomes),"toys / a damaged list is replaced");
        // ---------- what is said on the phone ----------
        var said=PrankPlaces.SelectMany(p=>p.calls.SelectMany(c=>new[]{c.a,c.b,c.c,c.d})).Concat(Strangers.SelectMany(k=>k).SelectMany(l=>l.Split('|'))).ToList();
        string bad=said.FirstOrDefault(l=>l.Length<4||l[0]!='<'&&l[0]!='>'||l.Length>84||l.IndexOf('!')>=0||l.IndexOf('\u2014')>=0||l.IndexOf('\u2013')>=0||l.Replace("{0}","").Replace("{1}","").Any(char.IsDigit)||RealBrands.Any(b=>l.ToLowerInvariant().Split(' ','.',',','?').Contains(b)));
        Must(bad==null&&PrankPlaces.All(p=>p.shop<Desks.Length&&p.calls.Length>=3),"toys / phone lines are short, plain and free of numbers and brands "+bad);
        // ---------- meter and can ----------
        Must(Abs(PuckAt(PuckRise(1),1)-1)<.001f&&PuckAt(0,1)==0&&Abs(PuckAt(PuckRise(.5f),.5f)-.5f)<.001f&&PuckAt(9,.5f)==0,"toys / the puck reaches what was hit");
        var r=new CanRoll{from=Vector3.zero,dir=Vector3.right,far=8,wall=5};
        Must(Abs(r.Gone(r.Lasts)-8)<.01f&&Abs(r.Gone(r.When(4))-4)<.01f&&Abs(r.End.x-4.1f)<.01f,"toys / a can stops, or comes back off the wall");
    }
    // Everything a player has to get at: free floor in front, off the road, nothing in between, nothing inside the prop.
    void ToyPlaces(){
        Physics.SyncTransforms();
        var addresses=Addresses.Select(a=>a.at).Concat(Vendors.Select(v=>v.at)).Concat(Desks).Concat(Meets.Select(q=>q.at)).Concat(Ventures.Select(v=>v.at)).Concat(NeighborSites).Concat(Bins).Concat(Pumps).Append(Pawn).Append(FishStall).Append(Spawn).ToArray();
        string Clash(Transform root){
            foreach(var own in root.GetComponentsInChildren<BoxCollider>()){
                var half=Vector3.Scale(own.size,own.transform.lossyScale)*.5f;var c=own.transform.TransformPoint(own.center);
                float low=c.y-half.y,floor=root.position.y+.06f;                            // the pavement itself does not count
                if(low<floor){float cut=floor-low;half.y-=cut*.5f;c.y+=cut*.5f;}
                foreach(var hit in Physics.OverlapBox(c,half,own.transform.rotation,Solid,QueryTriggerInteraction.Ignore))
                    if(!hit.transform.IsChildOf(root)&&!(hit is CharacterController)&&!hit.GetComponentInParent<Resident>())return hit.name+" at "+hit.bounds.center;
            }
            return null;
        }
        void Spot(string name,Vector3 at,Vector3 stand,float eyeline,Transform root){
            string clash=root?Clash(root):null;Must(clash==null,"toys / "+name+" stands on its own"+(clash==null?"":", hits "+clash));
            Must(!Region.RoadAt(at.x,at.z)&&!Region.RoadAt(stand.x,stand.z)&&Region.Inside(stand)&&!Region.Void(at.x,at.z),"toys / "+name+" is off the road");
            var near=addresses.OrderBy(a=>Flat(a,at)).First();Must(Flat(near,at)>2,"toys / "+name+" leaves other places alone, "+Flat(near,at).ToString("F1")+" m to "+near);
            var feet=stand+Vector3.up*.12f;var block=Physics.OverlapCapsule(feet+Vector3.up*.36f,feet+Vector3.up*1.5f,.28f,Solid,QueryTriggerInteraction.Ignore).FirstOrDefault(c=>!(c is CharacterController)&&!c.GetComponentInParent<Resident>());
            Must(!block,"toys / there is room to stand at "+name+(block?", "+block.name+" in the way":""));
            Must(Physics.Raycast(feet+Vector3.up*.5f,Vector3.down,out var ground,1.2f,Solid,QueryTriggerInteraction.Ignore)&&Abs(ground.point.y-at.y)<.25f,"toys / firm ground at "+name);
            var eye=stand+Vector3.up*1.6f;var goal=at+Vector3.up*eyeline;
            Must(!Physics.Linecast(eye,goal,out var wall,Solid,QueryTriggerInteraction.Ignore)||root&&wall.transform.IsChildOf(root)||Vector3.Distance(wall.point,goal)<.75f,"toys / "+name+" can be reached");
        }
        Spot("the striker",Striker,Striker+V(1.75f,0,0),1.2f,city.toyRoots[0]);
        Spot("the pony",Pony,Pony+V(0,0,-1.4f),.8f,city.toyRoots[1]);
        for(int i=0;i<Gumballs.Length;i++)Spot("capsule machine "+i,Gumballs[i],Gumballs[i]+V(0,0,-1.1f),1.1f,city.toyRoots[2+i]);
        for(int i=0;i<Payphones.Length;i++){
            Must(Physics.OverlapBox(Payphones[i]+Vector3.up,V(.2f,.6f,.2f),Quaternion.identity,Solid,QueryTriggerInteraction.Ignore).Any(c=>!(c is CharacterController)),"toys / there is a payphone at "+Payphones[i]);
            Spot("payphone "+i,Payphones[i],Payphones[i]+V(0,0,1),1.35f,null);
        }
        for(int i=0;i<CanHomes.Length;i++){
            var hits=Physics.OverlapBox(CanHomes[i]+Vector3.up*(CanTall*.5f+.05f),V(CanRadius,CanTall*.5f-.02f,CanRadius),Quaternion.identity,Solid,QueryTriggerInteraction.Ignore).Where(c=>!(c is CharacterController)).ToArray();
            Must(hits.Length==0,"toys / can "+i+" has its own spot"+(hits.Length==0?"":", hits "+hits[0].name));
            Spot("can "+i,CanHomes[i],CanHomes[i]+V(0,0,i==2?-1.2f:CanHomes[i].z>0?1.2f:-1.2f),.35f,null);
            // Whichever way it is kicked, it never ends up in the traffic or in a wall.
            string lost=null;
            for(int k=0;k<24&&lost==null;k++){
                var roll=AimCan(CanHomes[i],Quaternion.Euler(0,k*15,0)*Vector3.forward,9.5f);var end=roll.End;
                if(Region.RoadAt(end.x,end.z)||!Region.Inside(end,0)&&!Drowns(roll)||!Finite(end))lost=k*15+" degrees ends at "+end;
            }
            Must(lost==null,"toys / can "+i+" stays off the road "+lost);
        }
    }
    IEnumerator ToyChecks(){
        ToyRules();
        var oldState=state;var back=(pos,yaw,pitch,third,markerName,marker,tool);
        CoreStage();state=Fresh();state.wallet=500;state.hour=14;SyncProps(false);LightWorld();tool=0;third=false;ToyClear();yield return Beats(.2f);
        int errors=0;string first="";
        void Watch(string text,string trace,LogType type){if(type==LogType.Exception||type==LogType.Error&&!text.StartsWith("FAIL")){errors++;if(first=="")first=text+" "+trace;}}
        Application.logMessageReceived+=Watch;
        ToyPlaces();
        void Stand(Vector3 at,Vector3 look){Teleport(at);Face(look);Physics.SyncTransforms();}
        string Ask(string op,int id,Vector3 from,int who=0,Vector3 at=default)=>ApplyAction(op,id,from,at,0,who);
        IEnumerator Upright(){yield return Until(()=>!selfDown,8);}
        // ---------- high striker ----------
        var floor=Striker+V(1.9f,0,0);
        Stand(floor,Striker+Vector3.up*1.5f);Aim();Must(action=="toy-swing","striker / can be picked up ("+action+")");
        int cash=state.wallet;Must(Ask("toy-hit",100,Vector3.zero)!=""&&state.wallet==cash,"striker / not from across town");
        UseStreet();Must(Swinging&&state.wallet==cash,"striker / the swing starts before the money goes in");
        Aim();Must(prompt==null&&action=="toy-busy","striker / nothing else can be pressed meanwhile");
        yield return Beats(.35f);yield return Shot("toy-swing");
        LetSwing(1);Must(!Swinging&&state.toyBells==1&&state.wallet==cash-SwingCost+BellPrize,"striker / bell, $2 in and $5 out, "+state.wallet);
        Must(Ask("toy-hit",100,floor).StartsWith("Wait")&&state.toyBells==1,"striker / one puck at a time");
        float highest=0;pitch=-22;Look();yield return Beats(MalletFalls+PuckRise(1)*.93f,()=>highest=Max(highest,city.toyPuck.localPosition.y));yield return Shot("toy-striker");
        yield return Beats(.6f,()=>highest=Max(highest,city.toyPuck.localPosition.y));Must(highest>PuckHigh-.12f,"striker / the puck reaches the bell, "+highest.ToString("F2"));
        yield return Until(()=>Time.time>=strikerReady,3);cash=state.wallet;Request("toy-hit",50);highest=0;
        yield return Beats(1.6f,()=>highest=Max(highest,city.toyPuck.localPosition.y));Must(Abs(highest-Lerp(PuckLow,PuckHigh,.485f))<.15f&&state.wallet==cash-SwingCost,"striker / half the strength, half the way, "+highest.ToString("F2"));
        yield return Until(()=>Time.time>=strikerReady,3);Stand(floor,Striker+Vector3.up*1.5f);Request("toy-hit",4);
        yield return Until(()=>selfDown,1.5f);Must(selfDown,"striker / a bad miss takes you along");yield return Beats(.35f);yield return Shot("toy-wild");yield return Upright();
        Stand(floor,Striker+Vector3.up*1.5f);swingSince=Time.time;Teleport(floor+V(4,0,0));yield return Beats(.1f);Must(!Swinging,"striker / walking off puts the hammer back");
        // ---------- payphone ----------
        toyLater.Clear();var booth=Payphones[1];var talk=booth+V(0,0,1.15f);
        Stand(talk,booth+Vector3.up*1.35f);Aim();Must(action=="toy-phone"&&target==1,"phone / can be used ("+action+")");
        UseStreet();Must(boothOpen==1,"phone / off the hook");yield return Beats(.2f);Aim();yield return Shot("toy-phone");
        cash=state.wallet;Dial(0);Must(toyCalls[1]!=null&&state.wallet==cash-CallCost&&boothOpen<0,"phone / a dollar and somebody's number");
        Must(Ask("toy-call",10,talk,7).StartsWith("Wait")&&Ask("toy-call",10,Vector3.zero)!=""&&Ask("toy-call",19,talk)!=""&&Ask("toy-call",-5,talk)!=""&&state.wallet==cash-CallCost,"phone / one caller at a time, nobody from far away");
        toyCalls[1].from-=toyCalls[1].at[1];yield return Beats(.4f);Must(toyCalls[1]?.said==2,"phone / they answer");Aim();yield return Shot("toy-phone-call");
        Must(state.toyCoins==0,"phone / pranks do not pay");toyCalls[1].ending=2;int keeper=People.Clerk(PrankPlaces[0].shop).id;
        toyCalls[1].from=Time.time-toyCalls[1].end;yield return Beats(.1f);Must(toyCalls[1]==null&&state.Mood(keeper)==-1,"phone / the shop knows who it was");
        yield return Until(()=>ringing[1].until>Time.time,4.5f);Aim();Must(action=="toy-pick","phone / it rings back ("+action+")");UseStreet();Must(toyCalls[1]?.kind==4,"phone / the shop is on the line");
        toyCalls[1].from=Time.time-toyCalls[1].end;yield return Beats(.2f);Must(toyCalls[1]==null&&shake>.2f,"phone / and gets even");
        callReady=0;Request("toy-call",11);Must(toyCalls[1]!=null,"phone / another call");Teleport(talk+V(7,0,1));yield return Beats(.9f);Must(toyCalls[1]==null,"phone / walking off ends the call");
        Stand(talk,booth+Vector3.up*1.35f);Must(Ask("toy-pick",1,talk)!=""&&toyCalls[1]==null,"phone / nobody there unless it rings");
        cash=state.wallet;Ring(1,1,0);Request("toy-pick",1);toyCalls[1].from=Time.time-toyCalls[1].end;yield return Beats(.1f);Must(state.wallet==cash+FoundCoins&&state.toyCoins==1,"phone / a stranger pays his debt");
        Ring(1,1,0);Request("toy-pick",1);Must(toyCalls[1]?.kind==3,"phone / but only once a day");Request("toy-hang",1);Must(toyCalls[1]==null&&state.wallet==cash+FoundCoins,"phone / hung up");
        markerName="";Ring(1,2,0);Request("toy-pick",1);Must(toyCalls[1]?.kind==2&&state.finds.Exists(f=>f.source==toyCalls[1].extra+1),"phone / a tip about something that is there");
        toyCalls[1].from=Time.time-toyCalls[1].end;yield return Beats(.1f);Must(BinNames.Contains(markerName)&&state.wallet==cash+FoundCoins,"phone / marked on the map: "+markerName);markerName="";
        // ---------- pony ----------
        toyLater.Clear();var side=Pony+V(.2f,0,-1.5f);var mate=city.Cast(Pony+V(1,0,-1.5f),0,global::Look.Crew(1));dolls[7]=mate;
        Stand(side,Pony+Vector3.up*.85f);Aim();Must(action=="toy-ride","pony / can be mounted ("+action+")");
        cash=state.wallet;Must(Ask("toy-ride",0,Vector3.zero)!=""&&ponyRider<0,"pony / not from across town");
        UseStreet();Must(Mounted&&state.wallet==cash-PonyCost,"pony / a dollar and up");
        third=true;yaw=40;pitch=6;yield return Beats(.7f);
        float lo=9,hi=0;yield return Beats(1.6f,()=>{lo=Min(lo,pos.y);hi=Max(hi,pos.y);});
        Must(Flat(pos,Pony)<.8f&&lo>.25f&&hi-lo>.05f&&act==2,"pony / the rider goes up and down, "+(hi-lo).ToString("F2")+" m");Aim();Must(prompt==null,"pony / no invitation while riding");yield return Shot("toy-ride");
        Must(Ask("toy-ride",0,mate.transform.position,7)==""&&ponyLevel==2&&state.wallet==cash-2*PonyCost,"pony / a friend puts in another dollar");
        Ask("toy-ride",0,mate.transform.position,7);Must(ponyLevel==3&&Ask("toy-ride",0,mate.transform.position,7)!=""&&state.wallet==cash-3*PonyCost,"pony / three speeds, the last one is a mistake");
        yield return Beats(1.2f);Aim();yield return Shot("toy-ride-fast");yield return Until(()=>selfDown,3);Must(selfDown&&ponyRider<0,"pony / it throws the rider");
        yield return Beats(.35f);yield return Shot("toy-thrown");third=false;yield return Upright();yield return Until(()=>city.toyPonyHull.enabled,2);
        Must(city.toyPonyHull.enabled&&act==0&&Finite(pos)&&Flat(pos,Pony)<12,"pony / rider back on the street at "+pos);
        yield return Until(()=>Time.time>ponyReady,3);Stand(side,Pony+Vector3.up*.85f);Request("toy-ride");yield return Beats(.3f);Request("toy-off");
        Must(!Mounted&&act==0&&!selfDown&&Flat(pos,Pony)>1,"pony / getting off in time");
        yield return Until(()=>Time.time>ponyReady,3);Ask("toy-ride",0,mate.transform.position,7);Must(ponyRider==7&&city.toyPonyHull.enabled,"pony / friends ride too");
        Aim();Stand(side,Pony+Vector3.up*.85f);Aim();Must(action=="toy-ride"&&prompt.StartsWith("Put in"),"pony / and can be overfed");
        ponyUntil=Time.time;yield return Beats(.1f);Must(ponyRider<0&&!selfDown,"pony / the ride ends by itself");
        // ---------- capsules ----------
        toyLater.Clear();Stand(Gumballs[0]+V(.1f,0,-1.15f),Gumballs[0]+Vector3.up);Aim();Must(action=="toy-capsule"&&target==0,"capsules / the machine can be used ("+action+")");
        cash=state.wallet;Must(Ask("toy-capsule",0,Vector3.zero)!=""&&state.wallet==cash,"capsules / not from across town");
        UseStreet();Must(state.wallet<=cash&&state.wallet>=cash-CapsuleCost||state.toyFifties==1,"capsules / one dollar at most");
        int after=state.wallet;Must(Ask("toy-capsule",0,pos).StartsWith("Wait")&&state.wallet==after,"capsules / one at a time");
        yield return Beats(1.75f);Must(city.toyCapsule.gameObject.activeSelf,"capsules / something drops");yield return Shot("toy-gumball");
        yield return Beats(.8f);toyLater.Clear();squeaky.Clear();boostUntil=0;
        void Give(int kind)=>Share(new Packet{op="toy-capsule",rot=ownId,tool=kind,seat=0});
        foreach(int kind in new[]{Sugar,Fizz,Horn,Refund,Gum,Fifty})Give(kind);
        yield return Until(()=>boostUntil>0&&toyLater.Count==0,5);Must(boostUntil>Time.time+15,"capsules / sugar makes quick legs");yield return Beats(1);
        Give(Squeakers);yield return Until(()=>squeaky.Count>0,5);Must(squeaky.Count==1&&squeaky[0].who==ownId,"capsules / squeakers on");
        yield return Beats(1.6f,()=>body.Move(V(-2.6f,-1,0)*Time.deltaTime));Must(squeaky.Count==1&&squeaky[0].steps>=3,"capsules / every step squeaks, "+(squeaky.Count>0?squeaky[0].steps:0));
        squeaky[0].until=Time.time-1;yield return Beats(.1f);Must(squeaky.Count==0,"capsules / and then they give out");
        // ---------- cans ----------
        toyLater.Clear();var can=CanHomes[1];Stand(can+V(-1.2f,0,.3f),can+Vector3.up*.3f);Aim();Must(action=="toy-kick"&&target==1,"can / within reach of a foot ("+action+")");
        Must(Ask("toy-kick",1,Vector3.zero,0,Vector3.right)!=""&&Ask("toy-kick",99,pos,0,Vector3.right)!=""&&state.toyCans[1]==can,"can / not from across town");
        var trip=can+V(2.6f,0,0);Teleport(trip);Physics.SyncTransforms();SendCan(1,can,Vector3.right,8,7);Must(rolls[1]!=null&&(state.toyCans[1]-can).magnitude>.5f,"can / it rolls");
        Must(Ask("toy-kick",1,state.toyCans[1],0,Vector3.right).StartsWith("Wait"),"can / one kick at a time");
        yield return Until(()=>selfDown,1.6f);Must(selfDown,"can / whoever stands in the way goes over");yield return Beats(.25f);yield return Shot("toy-can");
        yield return Until(()=>rolls[1]==null,3);yield return Beats(.1f);Must(Flat(city.toyCans[1].position,state.toyCans[1])<.05f&&city.toyCans[1].GetComponent<Collider>().enabled,"can / comes to rest where the host says");yield return Upright();
        var edge=V(-416.5f,.064f,84);state.toyCans[2]=edge;yield return Beats(.1f);SendCan(2,edge,Vector3.left,8,-1);Must(state.CanGone(2)||!Wet(state.toyCans[2]),"can / the railing holds it, or the river has it, "+state.toyCans[2]);
        yield return Until(()=>rolls[2]==null,4);state.toyCans[2]=V(0,-50,0);yield return Beats(.1f);Must(!city.toyCans[2].gameObject.activeSelf&&KickCan(2,edge,Vector3.left,0)!="","can / nothing left to kick");
        // ---------- going home ----------
        Stand(side,Pony+Vector3.up);yield return Until(()=>Time.time>ponyReady,2);Request("toy-ride");callReady=0;PlaceCall(1,7,0,0,0,0,0);Ring(2,1,0);Give(Squeakers);SendCan(1,can,Vector3.right,6,7);yield return Beats(.1f);
        ToyClear();act=0;
        Must(ponyRider<0&&toyCalls.All(c=>c==null)&&ringing.All(q=>q.until==0)&&rolls.All(q=>q==null)&&toyLater.Count==0&&squeaky.Count==0&&!Swinging&&boothOpen<0,"toys / leaving town ends everything");
        Must(city.toyPony.localPosition==PonyPivot&&city.toyPonyHull.enabled&&!city.toyCapsule.gameObject.activeSelf&&city.toyCans.All(c=>c.gameObject.activeSelf)&&city.toyPuck.localPosition.y==PuckLow,"toys / and puts everything back");
        Must(errors==0,"toys / no exceptions "+first);
        Application.logMessageReceived-=Watch;
        dolls.Remove(7);Destroy(mate.gameObject);bubbles.Clear();
        state=oldState;Vector3 home;(home,yaw,pitch,third,markerName,marker,tool)=back;boostUntil=0;shake=0;notice="";ScreenPage("");Teleport(home);SyncProps(false);LightWorld();
        yield return Beats(.2f);Debug.Log("DONE TOYS");
    }
}
