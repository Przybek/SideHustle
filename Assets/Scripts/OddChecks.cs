using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Scenery;
using static TownState;
using static UnityEngine.Mathf;

// Playtest for the odd jobs: --only=odd
public partial class Harbor {
    void OddRules(){
        // ---------- mowing ----------
        var s=Fresh();s.wallet=100;int full=100;var p=OddPlots[0];var l=s.oddLawns[0];
        Must(s.OddTakeMower(0,0,p.stand+V(9,0,0)).StartsWith("Step up")&&l.by==0,"odd / no mower from across the lawn");
        Must(s.OddTakeMower(0,0,p.stand)!=""&&l.by==1&&s.OddTakeMower(0,2,p.stand).StartsWith("Not now")&&l.by==1,"odd / one pair of hands per mower");
        Must(s.OddLetMower(0,2,p.stand,full)==""&&l.by==1,"odd / nobody lets go for somebody else");
        l.rows[0]=1023;s.OddLetMower(0,0,p.stand,full);Must(s.wallet==100&&l.paid==0&&l.by==0,"odd / ten squares are not a job");
        for(int z=0;z<5;z++)l.rows[z]=1023;
        s.OddTakeMower(0,0,p.stand);s.OddLetMower(0,0,p.stand+V(0,0,-9),full);Must(s.wallet==100&&l.by==0,"odd / no pay without bringing the mower back");
        l.bloom=2;s.OddTakeMower(0,0,p.stand);int wage=s.OddWage(0,s.OddDone(0,full));string said=s.OddLetMower(0,0,p.stand,full);
        Must(said.StartsWith("Paid")&&s.wallet==100+wage&&wage>20&&wage<p.fee/2,"odd / half a lawn and two trips over the flowers pay $"+wage);
        Must(s.OddTakeMower(0,0,p.stand).StartsWith("Already")&&l.by==0&&s.OddLetMower(0,0,p.stand,full)==""&&s.wallet==100+wage,"odd / a lawn pays once a day");
        Must(s.OddTakeMower(1,0,OddPlots[1].stand)!=""&&s.oddLawns[1].by==1,"odd / the other lawn is still open");s.oddLawns[1].by=0;
        // ---------- hens ----------
        int cash=s.wallet;
        Must(s.OddTakeHens(V(0,0,0)).StartsWith("Step up")&&s.oddHenUntil==0,"odd / the hen job starts at the coop");
        s.OddTakeHens(OddCoopAt);Must(s.oddHenUntil>s.Now&&s.OddTakeHens(OddCoopAt).StartsWith("Already"),"odd / hen job runs once");
        Must(s.OddPutIn(0,OddCoopAt)==""&&s.wallet==cash,"odd / empty arms earn nothing");
        s.oddHenBy[0]=1;s.OddPutIn(0,OddCoopAt+V(-9,0,0));Must(s.wallet==cash&&s.oddHenBy[0]==1,"odd / a hen has to reach the coop");
        s.OddPutIn(0,OddCoopAt);s.OddPutIn(0,OddCoopAt);Must(s.wallet==cash+OddHenFee&&s.oddHenIn==1,"odd / one hen, one payment");
        for(int i=1;i<OddHens;i++){s.oddHenBy[i]=1;s.OddPutIn(0,OddCoopAt);}
        Must(s.wallet==cash+OddHenFee*4+OddHenBonus&&s.oddHenUntil==0&&s.OddTakeHens(OddCoopAt).StartsWith("No hens"),"odd / bonus for all four and nothing more today");
        // ---------- the save ----------
        s.oddLawns[1].rows[3]=77;s.oddLawns[1].by=2;s.oddLawns[1].at=OddPlots[1].Centre;
        var copy=JsonUtility.FromJson<TownState>(JsonUtility.ToJson(s));copy.EnsureStreet();
        Must(copy.oddLawns[0].paid==s.day&&copy.oddLawns[0].bloom==2&&copy.oddLawns[1].rows[3]==77&&copy.oddHenIn==15&&copy.oddHenDay==s.day,"odd / lawns and hens are saved");
        Must(copy.oddLawns[1].by==0&&(copy.oddLawns[1].at-OddPlots[1].Centre).sqrMagnitude<.01f,"odd / a loaded mower is free and where it was left");
        var old=JsonUtility.FromJson<TownState>("{\"version\":3,\"wallet\":321,\"day\":4,\"hour\":9}");old.Upgrade();
        old.oddLawns=null;old.oddHenBy=null;old.EnsureStreet();
        Must(old.oddLawns.Length==OddPlots.Length&&old.oddLawns[0].rows.Length==p.d&&old.oddHenBy.Length==OddHens&&Near(old.oddLawns[0].at,p.stand,.1f)&&old.OddTakeMower(0,0,p.stand)!=""&&old.oddLawns[0].by==1,"odd / older towns load without the new fields");
        s.hour=23.99f;s.Advance(HourLength*.02f);Must(OddBits(s.oddLawns[0].rows)==0&&s.oddLawns[0].bloom==0&&s.oddHenIn==0&&s.OddTakeMower(0,0,p.stand)!=""&&s.oddLawns[0].by==1,"odd / everything grows back overnight");
        s.oddLawns[0].rows[2]=5;s.oddHenBy[1]=2;s.hour=23.99f;s.Advance(HourLength*.02f);
        Must(s.oddLawns[0].by==1&&s.oddLawns[0].rows[2]==5&&s.oddHenBy[1]==2,"odd / midnight leaves a mower and a hen in the hands that hold them");
        old=JsonUtility.FromJson<TownState>("{\"version\":3,\"wallet\":321,\"day\":4,\"hour\":9}");old.oddLawns=null;old.oddHenBy=null;old.toyCans=null;old.photoStars=null;old.Loaded();
        Must(old.oddLawns!=null&&old.oddLawns.Length==OddPlots.Length&&old.oddHenBy.Length==OddHens&&old.toyCans.Length==CanHomes.Length,"odd / an older town has its jobs and cans from the first minute");
    }
    bool OddForeign(Collider c)=>c!=body&&!city.Land(c)&&!city.OddLawnFloor(c)&&!c.transform.IsChildOf(oddRoot)&&!c.GetComponentInParent<Resident>()&&!c.transform.IsChildOf(city.pickup);
    // Is there room for something this big, a hand above the ground?
    string OddRoom(Vector3 at,Vector3 half,float turn){
        at.y=city.OddSoil(at.x,at.z,out _)+half.y+.12f;
        foreach(var c in Physics.OverlapBox(at,half,Quaternion.Euler(0,turn,0),Solid,QueryTriggerInteraction.Ignore))if(OddForeign(c))return c.name;
        return "";
    }
    // Walks metre by metre from a place until it stands on a street.
    bool OddReachable(Vector3 from){
        var seen=new HashSet<Vector2Int>();var next=new Queue<Vector2Int>();var start=new Vector2Int(RoundToInt(from.x),RoundToInt(from.z));next.Enqueue(start);seen.Add(start);
        while(next.Count>0&&seen.Count<6000){
            var c=next.Dequeue();if(Region.RoadAt(c.x,c.y))return true;
            for(int k=0;k<4;k++){
                var n=c+new Vector2Int(k==0?1:k==1?-1:0,k==2?1:k==3?-1:0);if(!seen.Add(n)||Region.Void(n.x,n.y))continue;
                float y=city.OddSoil(n.x,n.y,out _);if(!Physics.CheckCapsule(V(n.x,y+.75f,n.y),V(n.x,y+1.5f,n.y),.3f,Solid,QueryTriggerInteraction.Ignore))next.Enqueue(n);
            }
        }
        return false;
    }
    IEnumerator OddChecks(){
        OddRules();
        var old=state;var back=(pos,yaw,pitch,page,third,tool,holstered,workTab);
        state=Fresh();CoreStage();state.wallet=500;state.truck=old.truck;state.heading=old.heading;SyncProps(false);notice="";tool=0;third=false;oddLuck=-1;
        OddClear();OddWorld();Physics.SyncTransforms();
        // ---------- places ----------
        for(int i=0;i<OddPlots.Length;i++){
            var p=OddPlots[i];var f=oddFields[i];string hit=OddRoom(p.stand,V(.4f,.4f,.8f),p.yaw);
            Must(hit=="","odd / room for the mower on "+p.area+" "+hit);Must(!Region.RoadAt(p.stand.x,p.stand.z)&&OddReachable(p.stand),"odd / the mower on "+p.area+" can be reached");
            int crowded=0;string name="";for(int z=0;z<p.d;z+=2)for(int x=0;x<p.w;x+=2){string c=OddRoom(V(p.x+x+.5f,0,p.z+z+.5f),V(.45f,.5f,.45f),0);if(c!=""){crowded++;name=c;}}
            Must(crowded==0,"odd / nothing stands on the lawn "+p.area+"  "+crowded+" "+name);
            Must(f.squares>p.w*p.d*.85f&&f.squares<p.w*p.d,"odd / "+p.area+" is grass, "+f.squares+" of "+p.w*p.d);
        }
        {
            string hit=OddRoom(OddCoopAt,V(.95f,.6f,.55f),OddCoopYaw);var front=OddCoopAt+Quaternion.Euler(0,OddCoopYaw,0)*V(0,0,1.7f);
            Must(hit==""&&!Region.RoadAt(OddCoopAt.x,OddCoopAt.z),"odd / room for the coop "+hit);Must(OddReachable(front),"odd / the coop can be reached");
            foreach(var h in OddHomes)Must(OddRoom(h,V(.3f,.4f,.3f),0)==""&&OddYard.Contains(new Vector2(h.x,h.z)),"odd / room for a hen at "+h);
            bool road=false;for(float x=OddYard.xMin;x<=OddYard.xMax;x+=1)for(float z=OddYard.yMin;z<=OddYard.yMax;z+=1)road|=Region.RoadAt(x,z);Must(!road,"odd / the yard keeps off the road");
        }
        // Steers with the feet, so the deck runs ahead like it does in play.
        void Step(Vector3 to,float pace){
            var way=to-pos;way.y=0;if(way.sqrMagnitude<.02f)return;yaw=MoveTowardsAngle(yaw,Quaternion.LookRotation(way).eulerAngles.y,Time.deltaTime*400);pitch=24;
            body.Move((way.normalized*pace+Vector3.down*4)*Time.deltaTime);
        }
        IEnumerator March(Vector3 to,float pace,float limit){yield return Until(()=>Near(pos,to,.35f)||selfDown,limit,()=>Step(to,pace));}
        // ---------- mowing ----------
        var plot=OddPlots[0];var lawn=state.oddLawns[0];
        Teleport(plot.stand+V(.2f,0,1.5f));Face(plot.stand+Vector3.up*.5f);yield return Beats(.35f);Aim();
        Must(action=="odd-mow"&&target==0,"odd / the mower can be taken ("+action+")");
        Must(ApplyAction("odd-mow",0,plot.stand,default,0,7)!=""&&lawn.by==0,"odd / somebody who is not in town gets no mower");
        Interact();Must(lawn.by==ownId+1,"odd / hands on the bar");yield return Beats(.1f);Must(act==9&&holstered&&tool==0,"odd / both hands are taken");
        Teleport(V(295.5f,.13f,-38.6f));yaw=180;pitch=24;yield return Beats(.3f);
        yield return March(V(295.5f,0,-49.5f),3.3f,5);int first=OddBits(lawn.rows);
        Must(first>=9&&!lawn.stall,"odd / one strip cuts "+first+" squares at a walk");
        Teleport(V(297.6f,.13f,-49));yaw=0;yield return Beats(.25f);yield return March(V(297.6f,0,-42),3.3f,3.5f);
        yaw=200;pitch=26;Look();city.Graze(cam.transform.position,true);yield return Beats(.7f);notice="";Aim();yield return Shot("odd-mower");
        Must(!Meadow.enabled||oddShorn.Count>0,"odd / blades are cut in "+oddShorn.Count+" patches of meadow");
        Must(OddBits(lawn.rows)>first&&OddBits(oddFields[0].drawn)==OddBits(lawn.rows),"odd / the cut squares show");
        // Over the flowers.
        int mood=state.Mood(People.Of("cal").id);Teleport(V(plot.bed.x,.13f,plot.bed.y+4.2f));yaw=180;yield return Beats(.3f);int bloom=lawn.bloom;
        yield return March(V(plot.bed.x,0,plot.bed.y+.4f),2.8f,3);Must(lawn.bloom==bloom+1&&state.Mood(People.Of("cal").id)<=mood,"odd / flowers go on the bill, "+lawn.bloom);
        // Running drowns it.
        Teleport(V(303.5f,.13f,-39));yaw=180;yield return Beats(.3f);bool up=false;
        yield return Until(()=>lawn.stall,7,()=>{if(pos.z<-50)up=true;if(pos.z>-41)up=false;Step(V(303.5f,0,up?-39:-52),6.4f);});
        Must(lawn.stall,"odd / running stalls it");int cut=OddBits(lawn.rows);
        yield return March(V(305.5f,0,-45),2.5f,2);Must(OddBits(lawn.rows)==cut,"odd / a dead engine cuts nothing");
        Aim();Must(action=="odd-cord","odd / the cord is on offer ("+action+")");oddLuck=.99f;
        Interact();Interact();Must(lawn.stall,"odd / two bad pulls");Interact();oddLuck=-1;Must(!lawn.stall,"odd / the third pull starts it");
        // A crewmate in the way.
        var mate=new Link(new System.Net.Sockets.TcpClient()){ready=true,id=2};
        Teleport(V(305.5f,.13f,-41));yaw=180;mate.player=V(305.5f,city.OddSoil(305.5f,-45,out _),-45);mate.model=city.Cast(mate.player,0,Look2(4)).transform;peers.Add(mate);yield return Beats(.3f);
        var doll=mate.model.GetComponent<Resident>();yield return Until(()=>doll.Down,3,()=>Step(V(305.5f,0,-50),3));
        Must(doll.Down&&lawn.by==ownId+1,"odd / the mower takes a crewmate off their feet");
        Must(ApplyAction("odd-mow",0,CrewFeet(ownId),default,0,2).StartsWith("Not now")&&lawn.by==ownId+1,"odd / a crewmate cannot take a mower in use");
        // Pay.
        for(int z=0;z<plot.d;z++)lawn.rows[z]=oddFields[0].mask[z];
        Teleport(plot.stand+V(0,0,1.2f));yield return Beats(.3f);Aim();Must(action=="odd-let"&&prompt!=null,"odd / the full lawn can be handed in");int cash=state.wallet;Interact();
        int paid=state.wallet-cash;Must(paid==plot.fee+OddSharp-lawn.bloom*OddTrample&&lawn.by==0,"odd / the full lawn pays $"+paid);
        yield return Beats(.1f);Must(act==0,"odd / hands are free again");cash=state.wallet;Request("odd-let");Request("odd-mow",0);Must(state.wallet==cash&&lawn.by==0,"odd / not twice a day");
        // ---------- letting go without wanting to ----------
        var park=OddPlots[1];var green=state.oddLawns[1];
        Teleport(park.stand+V(0,0,-1.4f));yaw=0;yield return Beats(.3f);Request("odd-mow",1);Must(green.by==ownId+1,"odd / park mower taken");
        Teleport(V(-180.5f,.13f,230));yaw=0;yield return Beats(.3f);Topple(ownId,V(0,2,2),1);yield return Beats(.2f);Must(green.by==0&&park.Away(green.at)<4,"odd / falling over drops the mower");
        yield return Until(()=>!selfDown,7);
        mate.player=park.stand;mate.model.position=park.stand;ApplyAction("odd-mow",1,park.stand,default,0,2);green.at=park.stand;
        ApplyAction("odd-mow",1,park.stand,default,0,2);Must(green.by==3,"odd / a crewmate takes it from here");
        yield return Beats(.2f);mate.player=park.stand+V(60,0,0);yield return Beats(.2f);Must(green.by==0&&Near(green.at,park.stand,.1f),"odd / a mower that walks off goes home");
        mate.player=park.stand;ApplyAction("odd-mow",1,park.stand,default,0,2);Must(green.by==3,"odd / and is there for the next one");
        yield return Beats(.1f);peers.Remove(mate);yield return Beats(.1f);Must(green.by==0,"odd / leaving town lets go of the mower");
        // ---------- hens ----------
        var face=Quaternion.Euler(0,OddCoopYaw,0)*Vector3.forward;var door=OddCoopAt+face*1.9f;
        Teleport(door);Face(OddCoopAt+Vector3.up*.8f);yield return Beats(.4f);Aim();Must(action=="odd-start","odd / the hen job is at the coop ("+action+")");
        Must(ApplyAction("odd-grab",0,OddHomes[0],default,0,ownId).StartsWith("Not")&&state.OddHenOf(ownId)<0,"odd / no hens before the job");
        Interact();Must(OddOut,"odd / hens are out");
        float worst=0,ran=0;bool wet=false;
        void Watch(){for(int i=0;i<OddHens;i++){var a=oddHens[i].at;worst=Max(worst,Max(Max(OddYard.xMin-a.x,a.x-OddYard.xMax),Max(OddYard.yMin-a.z,a.z-OddYard.yMax)));ran=Max(ran,oddHens[i].pace);wet|=Region.RoadAt(a.x,a.z)||Region.Void(a.x,a.z)||Abs(a.y-Region.Ground(a.x,a.z))>.6f;}}
        Teleport(V(259,.13f,-28.5f));Face(oddHens[1].at);yield return Beats(1.2f,Watch);
        int turn=0;yield return Beats(5.5f,()=>{Watch();var goal=oddHens[turn%4].at;if(Near(pos,goal,1))turn++;Step(goal,6.8f);});
        Must(ran>4,"odd / hens bolt from a runner, "+ran.ToString("F1")+" m/s");Must(worst<.01f&&!wet,"odd / hens stay in the yard and off the road");
        Teleport(V(259.7f,.13f,-35));Face(V(259.7f,.2f,-28));yield return Beats(.3f,Watch);
        for(int i=0;i<4;i++){var h=oddHens[i];h.at=h.show=V(258+i*1.2f,city.OddSoil(258+i*1.2f,-31+i%2,out _),-31+i%2);h.goal=h.at;h.mood=0;h.pace=0;h.until=Time.time+9;h.yaw=i*80;}
        oddHens[3].mood=2;oddHens[3].until=Time.time+9;pitch=17;Look();city.Graze(cam.transform.position,true);yield return Beats(.25f);notice="";Aim();yield return Shot("odd-hens");
        // Quiet feet.
        void Calm(int i,Vector3 at){var h=oddHens[i];h.at=h.show=V(at.x,city.OddSoil(at.x,at.z,out _),at.z);h.goal=h.at;h.mood=0;h.pace=h.tired=0;h.until=Time.time+20;h.callAt=Time.time+20;}
        Teleport(V(262,.13f,-30));for(int i=1;i<4;i++)Calm(i,V(251+i*.8f,0,-26));yield return Beats(.5f);Calm(0,V(260.7f,0,-30));Face(V(260.7f,.2f,-30));yield return Beats(.8f);
        Must(oddHens[0].mood==0,"odd / standing still does not scare a hen");Aim();Must(action=="odd-grab"&&target==0,"odd / she can be grabbed ("+action+")");
        Must(ApplyAction("odd-grab",0,V(240,0,-10),default,0,ownId).StartsWith("Not close")&&state.OddHenOf(ownId)<0&&!selfDown,"odd / no grabbing from far away");
        oddLuck=0;Interact();Must(state.OddHenOf(ownId)==0,"odd / got her");yield return Beats(.3f);Must(act==6&&holstered,"odd / she takes both arms");
        Request("odd-grab",1);Must(state.oddHenBy[1]==0,"odd / one hen at a time");
        cash=state.wallet;Request("odd-coop");Must(state.wallet==cash&&state.OddHenOf(ownId)==0,"odd / not from the middle of the yard");
        Teleport(door);Face(OddCoopAt+Vector3.up*.8f);yield return Beats(.2f);Aim();Must(action=="odd-coop","odd / the coop takes her ("+action+")");Interact();
        Must(state.wallet==cash+OddHenFee&&state.oddHenIn==1,"odd / first hen pays");Request("odd-coop");Request("odd-grab",0);Must(state.wallet==cash+OddHenFee&&state.OddHenOf(ownId)<0,"odd / the same hen pays once");
        // A miss.
        Teleport(V(262,.13f,-30));yield return Beats(.4f);Calm(1,V(260.4f,0,-30));Face(V(260.4f,.2f,-30));oddLuck=.999f;Request("odd-grab",1);
        Must(selfDown&&state.oddHenBy[1]==0&&oddHens[1].mood==1,"odd / a miss ends face first");yield return Until(()=>!selfDown,7);
        // Falls while carrying.
        oddLuck=0;Calm(1,pos+V(1,0,0));Request("odd-grab",1);Must(state.OddHenOf(ownId)==1,"odd / second try");yield return Beats(.2f);
        Topple(ownId,V(1,2,0),1);yield return Beats(.3f);Must(state.oddHenBy[1]==0&&OddYard.Contains(new Vector2(oddHens[1].at.x,oddHens[1].at.z)),"odd / a fall sets her free");yield return Until(()=>!selfDown,7);
        // The rest of them.
        for(int i=1;i<4;i++){Teleport(door);yield return Beats(.25f);Calm(i,door+face*1.2f);Request("odd-grab",i);Request("odd-coop");}
        Must(state.wallet==cash+OddHenFee*4+OddHenBonus&&!OddOut&&state.oddHenIn==15,"odd / all four pay $"+(state.wallet-cash));
        Request("odd-start");Must(!OddOut,"odd / hens stay in for today");yield return Beats(.2f);
        // Out of time, with a hen in the arms.
        state.oddHenDay=0;Request("odd-start");Must(OddOut&&state.oddHenIn==0,"odd / hens again tomorrow");Calm(2,door+face);Request("odd-grab",2);
        state.oddHenUntil=state.Now;yield return Beats(.15f);Must(!OddOut&&state.OddHenOf(ownId)<0,"odd / the clock ends it");oddLuck=-1;
        // ---------- phone ----------
        state.oddHenDay=0;state.oddHenIn=0;green.by=0;for(int z=0;z<4;z++)green.rows[z]=oddFields[1].mask[z];
        workTab=2;ScreenPage("jobs");yield return new WaitForSecondsRealtime(.9f);notice="";yield return Shot("odd-work");ScreenPage("");
        // ---------- as it was ----------
        if(mate.model)Destroy(mate.model.gameObject);
        OddClear();state=old;(_,yaw,pitch,_,third,tool,holstered,workTab)=back;act=0;markerName="";
        Teleport(back.pos-Vector3.up*.12f);SyncProps(false);notice="";Look();
    }
}
