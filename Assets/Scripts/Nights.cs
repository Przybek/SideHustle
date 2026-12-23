using System.Linq;
using UnityEngine;
using static Scenery;
using static TownState;
using static UnityEngine.Mathf;

// CORE owner. Being awake too long, going to bed, and the morning after.
public partial class Harbor {
    int sleepHours=8,askWho=-1,askHours;float askUntil;
    float Weary=>state==null?0:Max(0,state.awake-pep);
    // 0 rested, 1 yawning, 2 stumbling, 3 microsleeps
    int WearyStage=>Weary<Tired?0:Weary<Wrecked?1:Weary<Dangerous?2:3;
    float lids,nodUntil,nextNod,sleepySteer;int saidStage;
    static readonly string[] WearyLines={"","Getting tired   /   A bed or a coffee would help","You can barely walk straight   /   Find a bed","You are falling asleep standing up   /   You collapse at 48 hours"};
    void NightTick(float dt){
        int stage=WearyStage;
        if(stage!=saidStage){if(stage>saidStage)Toast(WearyLines[stage]);saidStage=stage;nextNod=Time.time+Random.Range(20,40f);}
        bool nodding=Time.time<nodUntil;
        lids=MoveTowards(lids,nodding?1:stage>=2?.16f:0,dt*(nodding?1.6f:2.6f));
        sleepySteer=stage<2||!Driving?0:(stage==3?.34f:.16f)*Sin(Time.time*.7f)*Sin(Time.time*.31f+2)+(nodding?.3f:0);
        if(stage>0&&Time.time>nextNod&&!selfDown){
            nextNod=Time.time+(stage==1?Random.Range(45,80f):stage==2?Random.Range(28,50f):Random.Range(14,24f));
            PlayAt("yawn",pos+Vector3.up*1.5f,.8f);
            if(Online)Share(new Packet{op="sound",text="yawn",point=pos+Vector3.up*1.5f,angle=.5f});
            nodUntil=Time.time+(stage==1?.35f:stage==2?.8f:1.5f);
            // Running on empty legs ends on the floor. Standing still is safe until the last stage.
            float v=walkVelocity.magnitude;
            if(!Driving&&(stage==2&&v>5||stage==3&&v>1))Topple(ownId,walkVelocity*.9f+Vector3.up*1.2f,stage==3?3.4f:1.8f);
            else if(stage==3&&!Driving)Topple(ownId,cam.transform.forward*.8f,4.2f);
        }
        if(client)return;
        if(askWho>=0&&Time.time>askUntil)askWho=-1;
        if(askWho>=0&&page==""&&Input.GetKeyDown(KeyCode.Y)&&!testing){int h=askHours;askWho=-1;Toast(GoSleep(h,false));}
        if(Weary>=Limit&&!selfDown){
            string said=state.Collapse();
            foreach(var o in officers)if(o.actor){Destroy(o.actor.gameObject);o.actor=null;}
            Changed();Share(new Packet{op="dawn",rot=10,tool=1,text=said});
        }
    }
    // A guest can only ask. The host decides how long the whole crew sleeps.
    string SleepRequest(int hours,int who,Vector3 actor){
        bool motel=hours>=100;
        if(motel){
            hours-=100;
            if(!Near(actor,Desks[3],4))return "Visit the motel desk";
        }else if(!state.NearBed(actor))return "Get to a bed first";
        hours=Clamp(hours,1,motel?24:12);
        if(who!=ownId){
            askWho=who;askHours=motel?-hours:hours;askUntil=Time.time+30;
            Share(new Packet{op="snooze",rot=who,tool=hours});
            return "Asked the host to sleep "+hours+" h";
        }
        return GoSleep(motel?-hours:hours,true);
    }
    static bool Near(Vector3 a,Vector3 b,float r){a.y=b.y=0;return (a-b).sqrMagnitude<=r*r;}
    string GoSleep(int hours,bool own){
        bool motel=hours<0;hours=Abs(hours);
        if(Hunted)return "Not with the police right behind you";
        if(driver>=0)return "Somebody is still driving";
        if(beasts.Any(b=>b.mood==3))return "Not with that thing around";
        string said;
        if(motel){
            if(state.wallet<50)return "Need $50";
            state.Fee(50,"Motel room");state.Rest();said="Motel room   /   Fully rested";
        }else said=state.Sleep(hours);
        foreach(var o in officers)if(o.actor){Destroy(o.actor.gameObject);o.actor=null;}
        askWho=-1;Changed();
        Share(new Packet{op="dawn",rot=hours,text=said});
        return "";
    }
    void SleepAsk(Packet e){
        if(client)Toast(CrewName(e.rot)+" wants to sleep "+e.tool+" h   /   Waiting for the host");
        else Toast(CrewName(e.rot)+" wants to sleep "+e.tool+" h   /   Y to agree");
    }
    float dawnAt=-99;string dawnLine="",dawnNote="";int dawnHours;
    void Morning(Packet e){
        dawnAt=Time.unscaledTime;dawnHours=e.rot;dawnLine=e.text;pep=0;drinksToday=0;jitters=0;saidStage=0;lids=nodUntil=0;act=0;
        dawnNote=state.NextGoal.text;
        if(page!="")ScreenPage("");
        sliding.Clear();city.Repark();
        if(e.tool==1){if(Driving)LeaveSeatFor(ownId);LetGo();Teleport(Region.OnLand(Bed+V(.6f+ownId*.9f,0,2.6f)));yaw=180;}
        PlayUi("sleep");
    }
    bool Dreaming=>Time.unscaledTime-dawnAt<4.2f;
    void DreamView(){
        float t=Time.unscaledTime-dawnAt;
        if(t<4.6f){
            float a=t<.25f?1:Clamp01((4.6f-t)/.9f);
            RectF(0,0,1440,810,"0d0a18",a);
            if(a>.9f){
                float rise=12*(1-SmoothStep(0,1,(t-.2f)*2));
                DOut(320,270+rise,800,90,"Day "+state.day,64,cSun,1,4);
                D(320,362+rise,800,40,Clock12,30,cCream,1);
                B(320,412+rise,800,30,dawnLine.Replace("   /   ","  ·  "),18,"cbbfae",1);
                if(t>.9f){
                    B(320,470,800,26,"Yesterday  +"+Goods.Cash(state.lastIncome)+"   −"+Goods.Cash(state.lastSpent),16,"9f95a8",1);
                    B(320,500,800,26,"Next: "+dawnNote,16,"9f95a8",1);
                }
            }
        }
        if(lids>.01f&&t>4.4f&&inGame){
            float h=430*SmoothStep(0,1,lids);
            RectF(0,-20,1440,h,"0d0a18",.97f);RectF(0,830-h,1440,h,"0d0a18",.97f);
        }
    }
    void SleepPage(){
        if(Input.GetKeyDown(KeyCode.LeftArrow)||Input.GetKeyDown(KeyCode.A))sleepHours=Max(1,sleepHours-1);
        string quote=state.awake<6?"You just got up. Lying here won't make the money come in.":state.awake<Tired?"The mattress has opinions, but it will do.":
            state.awake<Wrecked?"Your eyes close by themselves when you look at the pillow.":"You could sleep on a pile of bricks right now. Luckily this is slightly better.";
        Dialogue("Bed","Awake for "+FloorToInt(state.awake)+" h",quote);
        InfoCard("HOW LONG",cGrape);
        float ox=884,oy=InfoTop();
        if(ToonBtn(ox+26,oy+26,54,54,"-",cCream,26,KeyCode.LeftArrow))sleepHours=Max(1,sleepHours-1);
        D(ox+90,oy+18,130,66,sleepHours+" h",46,cLine,1);
        if(ToonBtn(ox+230,oy+26,54,54,"+",cCream,26,KeyCode.RightArrow))sleepHours=Min(12,sleepHours+1);
        float wake=(state.hour+sleepHours)%24;
        D(ox+306,oy+20,150,30,"Up at",16,cMuted);D(ox+306,oy+42,160,40,(FloorToInt(wake+11)%12+1)+":"+FloorToInt(wake%1*60).ToString("00")+(wake<12?" AM":" PM"),24);
        float left=Max(0,state.awake-sleepHours*3f);
        Meter(ox+26,oy+104,424,16,1-left/Limit,left<Tired?cLeaf:cSun);
        B(ox+26,oy+130,424,50,left<1?"Fully rested when you wake up.":"Still "+FloorToInt(left)+" h of tiredness left. About three hours of debt per hour of sleep.",15,cMuted);
        if(Choice(client?"Ask the host for "+sleepHours+" h":Online?"Send the crew to bed":"Sleep",sleepHours+" h",true,KeyCode.E)){int h=sleepHours;ScreenPage("");Request("sleep",h);}
        if(Choice("Stay up"))ScreenPage("");
    }
}
