using System.Linq;
using UnityEngine;
using static Scenery;
using static TownState;
using static UnityEngine.Mathf;

// CORE owner. Two officers, simulated by the host. They react to what they can see: a gun or a bag in hand,
// a friend slung over a shoulder, a witness on the phone. They warn first, then ask, then run.
public partial class Harbor {
    sealed class Officer{
        public Resident actor;public int mood,suspect=-1;   // 0 patrol, 1 walking over, 2 asking, 3 chase, 4 heading off, 5 staring at a dancer
        public Vector3 at,goal,wasAt;public float yaw,pace,until,lost,grace,bored,detour,detourTill,stuck;public bool fell;
    }
    readonly Officer[] officers={new Officer(),new Officer()};
    static readonly string[] Badge={"Officer Brandt","Officer Ruiz"};
    float shiftAt;
    int ActOf(int id)=>id==ownId?act:peers.Find(p=>p.id==id)?.act??0;
    int ToolOf(int id)=>id==ownId?ShownTool:peers.Find(p=>p.id==id)?.tool??0;
    bool DownOf(int id)=>id==ownId?selfDown:peers.Find(p=>p.id==id)?.down??false;
    Vector3 SpotOf(int id)=>Seated(id)?state.truck:CrewFeet(id);
    bool Hunted=>officers.Any(o=>o.actor&&o.mood==3);

    int Shift(){
        if(Players().All(p=>Wild(p.at)))return 0;
        if(state.heat>=60)return 2;
        if(state.Happening==Trouble.PowerCut||state.Happening==Trouble.Storm)return 0;
        if(state.heat>=15||state.Night&&state.BagTotal>0)return 1;
        return ((int)(state.hour/3)+state.day*5)%3==0?1:0;
    }
    void Clock(){
        if(Time.time<shiftAt)return;
        shiftAt=Time.time+3;
        int want=Shift(),on=officers.Count(o=>o.actor);
        if(on<want){
            int i=officers[0].actor?1:0;
            var near=Players().ElementAt(Random.Range(0,Players().Count()));
            for(int k=0;k<18;k++){
                var at=Region.OnLand(near.at+Quaternion.Euler(0,Random.Range(0,360f),0)*Vector3.forward*Random.Range(40,62f));
                if(!Region.Inside(at,4)||Region.Void(at.x,at.z)||Region.RoadAt(at.x,at.z)||Physics.CheckCapsule(at+Vector3.up*.6f,at+Vector3.up*1.5f,.32f,Solid,QueryTriggerInteraction.Ignore))continue;
                if(Players().Any(p=>(p.at-at).sqrMagnitude<34*34||!Physics.Linecast(p.at+Vector3.up*1.6f,at+Vector3.up*1.6f,Solid,QueryTriggerInteraction.Ignore)))continue;
                var o=officers[i];o.at=o.wasAt=at;o.goal=near.at;o.mood=0;o.suspect=-1;o.fell=false;o.until=Time.time+70;o.bored=0;o.yaw=Quaternion.LookRotation(near.at-at).eulerAngles.y;
                o.actor=city.Officer(at,o.yaw,i);break;
            }
        }else if(on>want)foreach(var o in officers)if(o.actor&&o.mood==0){o.mood=4;o.until=Time.time+20;break;}
    }
    bool Sees(Officer o,Vector3 feet,float range){
        var eye=o.at+Vector3.up*1.65f;var to=feet+Vector3.up*1.2f-eye;
        if(to.magnitude>range)return false;
        if(to.magnitude>4&&Vector3.Dot(to.normalized,Quaternion.Euler(0,o.yaw,0)*Vector3.forward)<.15f)return false;
        return !Physics.Linecast(eye,feet+Vector3.up*1.2f,out var h,Solid,QueryTriggerInteraction.Ignore)||h.transform.IsChildOf(city.pickup)||h.distance>to.magnitude-.6f;
    }
    // What looks wrong from the pavement. Returned text is the first thing the officer says.
    string Odd(int id){
        int t=ToolOf(id);
        if(t==2||t==3)return "That's a firearm. On a public street. Walk me through it.";
        if(t==1&&state.heat>=10)return "Little late in the season for baseball.";
        if(t==5)return "What's in the bag? And don't say oregano, everybody says oregano.";
        if(t==7)return "That is not tobacco. I have a nose.";
        if(piggyback.ContainsValue(id))return "Is that person all right? Why are you carrying them like a rug?";
        if(state.heat>=25)return "You fit a description. It's a vague description, but you fit it.";
        return null;
    }
    void Chase(Officer o,int who,float grace=0){
        if(!o.actor)return;
        bool fresh=o.mood!=3;
        o.mood=3;o.suspect=who;o.lost=0;o.grace=Time.time+grace;
        if(fresh)Share(new Packet{op="sound",text="whistle",point=o.at+Vector3.up*1.6f,angle=1});
    }
    void Leave(Officer o){o.mood=4;o.suspect=-1;o.until=Time.time+24;o.bored=Time.time+40;}
    void CopTick(float dt){
        if(client){
            foreach(var o in officers)if(o.actor&&!o.actor.Down){
                var t=o.actor.transform;float v=(o.at-t.position).magnitude/Max(dt,.001f);
                o.pace=Lerp(o.pace,Min(9,v),1-Exp(-dt*5));
                t.position=Vector3.Lerp(t.position,o.at,1-Exp(-dt*13));t.rotation=Quaternion.Slerp(t.rotation,Quaternion.Euler(0,o.yaw,0),1-Exp(-dt*10));
                Walk(o);
            }
            return;
        }
        Clock();
        for(int i=0;i<officers.Length;i++){
            var o=officers[i];
            if(!o.actor)continue;
            if(o.actor.Down){o.fell=true;continue;}
            if(o.fell){o.fell=false;o.at=o.actor.transform.position;if(o.mood!=4&&o.suspect>=0)Chase(o,o.suspect);else if(state.heat>=30)Chase(o,Nearest(o.at));}
            var hit=o.actor.TakePush();if(hit.sqrMagnitude>1e-6f)o.at+=Scenery.Free(o.at,hit);
            if(Time.time-o.actor.touchedAt<.55f)o.pace=0;
            Beat(o,i,dt);
            if(o.mood==3&&state.heat>=60)Siren(o.at+Vector3.up*1.6f);
            if(!o.actor)continue;
            o.actor.transform.SetPositionAndRotation(o.at,Quaternion.Slerp(o.actor.transform.rotation,Quaternion.Euler(0,o.yaw,0),1-Exp(-dt*9)));
            Walk(o);
        }
    }
    void Walk(Officer o)=>o.actor.Play(o.pace>4.4f?Motion.Run:o.pace>.35f?Motion.Walk:o.mood==2?Motion.Talk:Motion.Idle,o.pace>4.4f?1.05f:1);
    int Nearest(Vector3 at)=>Players().OrderBy(p=>(p.at-at).sqrMagnitude).First().id;
    void Beat(Officer o,int index,float dt){
        float want=0;Vector3 to=o.goal;
        // Dancing in front of a police officer is a crime against attention. A friend can buy you a few seconds.
        if((o.mood==1||o.mood==2||o.mood==3)&&Time.time>o.bored){
            foreach(var p in Players())if(p.id!=o.suspect&&ActOf(p.id)==1&&(p.at-o.at).sqrMagnitude<81&&Sees(o,p.at,9)){
                o.mood=5;o.until=Time.time+3.6f;o.bored=Time.time+24;o.goal=p.at;
                Announce(Badge[index]+" stopped to watch the dancing");
                Share(new Packet{op="sound",text="grunt",point=o.at+Vector3.up*1.6f,angle=.6f});return;
            }
        }
        switch(o.mood){
            case 0:
                if((o.goal-o.at).sqrMagnitude<9||Time.time>o.until-60&&o.stuck>1.5f){
                    var near=Players().OrderBy(p=>(p.at-o.at).sqrMagnitude).First().at;
                    o.goal=Region.OnLand(near+Quaternion.Euler(0,Random.Range(0,360f),0)*Vector3.forward*Random.Range(8,26f));o.stuck=0;
                }
                want=1.35f;
                if(Time.time<o.bored)break;
                foreach(var p in Players()){
                    if(DownOf(p.id)||Seated(p.id)&&state.heat<60||!Sees(o,SpotOf(p.id),state.Night?13:17))continue;
                    if(state.heat>=60){Chase(o,p.id,.6f);Announce(Badge[index]+" recognised you   /   Run");break;}
                    if(Odd(p.id)==null)continue;
                    o.mood=1;o.suspect=p.id;o.until=Time.time+15;o.lost=0;
                    Share(new Packet{op="sound",text="whistle",point=o.at+Vector3.up*1.6f,angle=.5f});
                    Announce(Badge[index]+" is walking over to "+(Online?CrewName(p.id):"you"));break;
                }
                break;
            case 1:{
                to=SpotOf(o.suspect);want=2.7f;
                float gap=Vector3.Distance(to,o.at);
                o.lost=Sees(o,to,30)?0:o.lost+dt;
                if(gap<2.5f){
                    o.mood=2;o.until=Time.time+16;
                    Share(new Packet{op="halt",rot=o.suspect,tool=index,text=Odd(o.suspect)??"Evening. Mind if I take a look?"});
                }else if(gap>19||Seated(o.suspect)&&Abs(speed)>2){Chase(o,o.suspect);Raise(6);Announce("You walked away from the police   /   Now they are running");}
                else if(o.lost>5||Time.time>o.until)Leave(o);
                break;}
            case 2:{
                to=SpotOf(o.suspect);
                float gap=Vector3.Distance(to,o.at);
                o.yaw=Quaternion.LookRotation(Vector3.ProjectOnPlane(to-o.at,Vector3.up)+Vector3.forward*.001f).eulerAngles.y;
                if(gap>5.5f){Chase(o,o.suspect);Raise(10);}
                else if(Time.time>o.until)Announce(Question(0,o.suspect));
                break;}
            case 3:{
                to=SpotOf(o.suspect);
                float gap=Vector3.Distance(to,o.at);
                bool rolling=Seated(o.suspect)&&Abs(speed)>2.4f;
                o.lost=Sees(o,to,60)?0:o.lost+dt;
                want=Time.time<o.grace?0:state.Happening==Trouble.Storm?5.2f:6.25f;
                if(gap>64||o.lost>8){
                    state.heat*=.55f;Leave(o);
                    if(!Hunted){Announce("You lost them   /   Stay out of sight for a while");Changed();}
                }else if(!rolling&&gap<(Seated(o.suspect)?2.9f:1.4f)&&Time.time>o.grace){
                    var push=Vector3.ProjectOnPlane(to-o.at,Vector3.up).normalized;
                    Strike(o.suspect,push*6.4f+Vector3.up*2.6f,3.4f,1);
                    string said=state.Bust();
                    foreach(var q in officers)if(q.actor)Leave(q);
                    Announce(said);Changed();
                }
                break;}
            case 4:{
                var near=Players().OrderBy(p=>(p.at-o.at).sqrMagnitude).First().at;
                want=2;to=o.at+(o.at-near);
                bool hidden=Physics.Linecast(o.at+Vector3.up*1.6f,near+Vector3.up*1.6f,Solid,QueryTriggerInteraction.Ignore);
                if((near-o.at).sqrMagnitude>75*75||Time.time>o.until-12&&hidden&&(near-o.at).sqrMagnitude>28*28){Destroy(o.actor.gameObject);o.actor=null;o.pace=0;return;}
                if(Time.time>o.until){o.mood=0;o.until=Time.time+70;}
                break;}
            case 5:
                o.yaw=Quaternion.LookRotation(Vector3.ProjectOnPlane(o.goal-o.at,Vector3.up)+Vector3.forward*.001f).eulerAngles.y;
                if(Time.time>o.until){if(o.suspect>=0)Chase(o,o.suspect);else o.mood=0;}
                break;
        }
        o.pace=MoveTowards(o.pace,want,dt*(want>o.pace?7:14));
        if(o.pace<.05f)return;
        var way=Vector3.ProjectOnPlane(to-o.at,Vector3.up);
        if(way.sqrMagnitude<.04f)return;
        // Keep a detour for a moment, otherwise a corner turns into a nervous wiggle.
        if(Time.time<o.detourTill)way=Quaternion.Euler(0,o.detour,0)*way;
        var dir=Steer(o.at,way,o.pace>4?1.9f:1.3f);
        float turned=Vector3.SignedAngle(way,dir,Vector3.up);
        if(Abs(turned)>20&&Time.time>o.detourTill){o.detour=turned;o.detourTill=Time.time+.7f;}
        o.yaw=Quaternion.LookRotation(dir).eulerAngles.y;
        var next=o.at+dir*o.pace*dt;next.y=Walkable(next);o.at=next;
        o.stuck=(o.at-o.wasAt).sqrMagnitude<.02f?o.stuck+dt:0;if(o.stuck==0)o.wasAt=o.at;
    }
    // Pavement, steps and grass, but never up onto a car roof.
    float Walkable(Vector3 at){
        float land=Region.Ground(at.x,at.z);
        return Physics.Raycast(new Vector3(at.x,Max(at.y,land)+.7f,at.z),Vector3.down,out var h,2.4f,Solid,QueryTriggerInteraction.Ignore)&&h.point.y<Max(at.y,land)+.45f?h.point.y:land;
    }
    void Raise(float n)=>state.heat=Clamp(state.heat+n,0,100);

    // ---------- requests from any player ----------
    string Question(int answer,int who){
        var o=officers.FirstOrDefault(q=>q.actor&&q.mood==2&&q.suspect==who);
        if(o==null)return "";
        switch(answer){
            case 1:{
                int cost=BribeCost;
                if(state.wallet<cost)return "You don't have "+Goods.Cash(cost)+" on you";
                if(Random.value>.86f-state.heat/220){Raise(15);Chase(o,who,1.2f);return "\"Did you just try to bribe me?\"   /   Run";}
                state.Fee(cost,"Lost envelope");state.heat=Max(0,state.heat-22);Leave(o);return "The envelope is gone and so is the officer";
            }
            case 2:Raise(12);Chase(o,who,1.5f);return "";
            case 3:state.heat=Max(0,state.heat-12);Leave(o);return "\"Fine. Have a good one.\"";
            case 4:{Leave(o);return "\"You're sweating.\"   /   "+state.Search(1.5f);}
        }
        Leave(o);return state.Search(1);
    }
    int BribeCost=>40+RoundToInt(state.heat*1.6f/5)*5;
    string Shots(int packed,int who,Vector3 actor){
        int k=packed/10,worst=packed%10;
        if(k==2)state.ammo=Max(0,state.ammo-1);
        if(k==3)state.shells=Max(0,state.shells-1);
        bool town=!Wild(actor);
        if(town)Raise((k>=2?6:0)+(worst==2?20:worst==1?k>=2?14:7:0));
        if(town||worst==2)foreach(var o in officers)
            if(o.actor&&o.mood!=3&&(o.at-actor).sqrMagnitude<(k>=2?52*52:22*22))Chase(o,who,.4f);
        return "";
    }
    string Pitch(int packed,Vector3 actor){
        int person=packed/100;
        if(person<0||person>=city.people.Count||!city.people[person].gameObject.activeSelf||(city.people[person].position-actor).sqrMagnitude>36)return "They walked off";
        string said=state.Offer(person,packed/10%10,packed%10==1,out bool sale,out bool snitch);
        if(said!="Already asked today")Share(new Packet{op="deal",rot=1000+person,tool=sale?1:snitch?3:2});
        if(snitch)shiftAt=0;
        return said;
    }
    // Everything that needs the scene or the player's id, before the plain rules get a look.
    string CoreAction(string op,int id,Vector3 actor,Vector3 point,int who){
        switch(op){
            case "fire":return Shots(id,who,actor);
            case "offer":return Pitch(id,actor);
            case "wound":return Wound(id,point);
            case "cop":return Question(id,who);
            case "catch":return Land(id,who,actor,point);
            case "dig":return Dig(id,actor,RoundToInt(point.x));
            case "sleep":return SleepRequest(id,who,actor);
            case "rest":return SleepRequest(100+RoundToInt(state.hour<6.5f?7-state.hour:31-state.hour),who,actor);
        }
        return HeavyAction(op,id,actor,point,who);
    }

    // ---------- the talk, on the suspect's own screen ----------
    int haltBy;string haltLine="";float haltEnds;
    void Halted(Packet e){
        if(e.rot!=ownId)return;
        haltBy=Clamp(e.tool,0,1);haltLine=e.text;haltEnds=Time.time+15;skillDone=null;
        if(Driving||selfDown){return;}
        ScreenPage("halt");PlayUi("notify");
    }
    void HaltPage(){
        if(Time.time>haltEnds){ScreenPage("");return;}
        Dialogue(Badge[haltBy],"Pinebay Police",haltLine);
        InfoCard("YOUR SITUATION",cBerry);
        float ox=884,oy=InfoTop();
        D(ox+26,oy+18,420,34,state.BagTotal>0?state.BagTotal+(state.BagTotal==1?" bag":" bags")+" in your jacket":"Nothing illegal on you",24,state.BagTotal>0?cBerry:cLeafDk);
        B(ox+26,oy+56,420,26,"Heat "+RoundToInt(state.heat)+"%",15,cMuted);
        Meter(ox+26,oy+88,424,16,state.heat/100,cBerry);
        B(ox+26,oy+118,424,60,Online?"A friend dancing nearby buys you a few seconds.":"The bar gets smaller when you are tired or shaky.",15,cMuted);
        if(Choice(state.BagTotal>0?"Let him search you":"Turn out your pockets","",true,KeyCode.E)){Request("cop",0);ScreenPage("");}
        if(Choice("Act natural")){
            float width=.15f-.05f*state.heat/100;
            Skill("Keep a straight face",3,.8f,width,"tick","grunt",lost=>Request("cop",lost<=1?3:4));
        }
        if(Choice("Offer an envelope",Goods.Cash(BribeCost),state.wallet>=BribeCost)){Request("cop",1);ScreenPage("");}
        if(Choice("Run")){Request("cop",2);ScreenPage("");Boost(3);}
    }
}
