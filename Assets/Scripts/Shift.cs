using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static TownState;
using static Scenery;
using static Goods;
using static UnityEngine.Mathf;

// A minute behind your own counter. People walk up, say what they want in pictures, and lose patience.
// The same rush in four businesses with their own goods. The host pays, a guest only reports what was served.
public partial class TownState {
    public const float ShiftRest=6;
    public bool ShiftReady(int i)=>Venture(i).level>0&&Now>=Venture(i).rest&&Venture(i).supply>=12;
    public int ShiftBase(int i)=>Mathf.RoundToInt(3+Ventures[i].hourly*.32f*(1+.35f*(Venture(i).level-1)));
    public int ShiftPay(int i,int served,int items,int tips)=>served*ShiftBase(i)+items+tips;
    string ShiftAct(int i,Vector3 a,Vector3 b){
        if(i<0||i>=Ventures.Length||!Near(a,Ventures[i].at,9)||!ShiftReady(i))return "Nobody is queueing right now";
        int served=Mathf.Clamp(Mathf.RoundToInt(b.x),0,30),items=Mathf.Clamp(Mathf.RoundToInt(b.y),0,served*6),tips=Mathf.Clamp(Mathf.RoundToInt(b.z),0,served*ShiftBase(i));
        var v=Venture(i);v.rest=Now+ShiftRest;v.supply=Mathf.Max(0,v.supply-served*1.2f);v.best=Mathf.Max(v.best,served);
        if(served==0)return "Shift over   /   Nobody got anything";
        int pay=ShiftPay(i,served,items,tips);Earn(pay,Ventures[i].name+", shift");shifts++;
        return "Sold   /   +"+Cash(pay)+" for the shift";
    }
    public int shifts;
}
public partial class Harbor {
    sealed class Punter{public Resident actor;public int[] order;public int got,mode,slot;public float patience,full,walk;public Vector3 from,to;public string line="";public bool fickle;public float lineUntil,hit;}
    sealed class Counter4{public Vector3 stand;public float yaw,far;public string[] goods,fill;public string good,open;}
    static readonly Counter4[] counters={
        new(){stand=new Vector3(0,0,.8f),yaw=180,far=2.7f,goods=new[]{"Cola","Water","Chips","Candy"},fill=new[]{"d8483a","4aa3d8","f2b632","8a5a3c"},good="put_metal",open="Machines are down. They want it from you."},
        new(){stand=new Vector3(0,0,.7f),yaw=180,far=2.6f,goods=new[]{"Hot wash","Cold wash","Dryer","Fold"},fill=new[]{"e0614a","4aa3d8","f2b632","e9dfc9"},good="put_soft",open="Laundry day. For the whole street."},
        new(){stand=new Vector3(0,0,-1),yaw=0,far=2.7f,goods=new[]{"Foam","Scrub","Rinse","Wax"},fill=new[]{"f3f0e6","8f6fd0","4aa3d8","f2b632"},good="water",open="It rained mud. Everybody noticed at once."},
        new(){stand=new Vector3(-3.25f,0,0),yaw=90,far=3.35f,goods=new[]{"Sausage","Mustard","Ketchup","Soda"},fill=new[]{"b85c38","f2b632","d8483a","4aa3d8"},good="put_soft",open="Lunch. All of it. Right now."}};
    const float ShiftLength=60;
    int rushAt=-1,shiftServed,shiftItems,shiftTips,shiftStreak,shiftBest,shiftAngry,shiftPick,shiftDue;
    float shiftClock,shiftNext;bool shiftOver;string shiftEnd="";
    readonly List<Punter> punters=new();
    readonly List<(string text,Vector3 at,float since,string col)> pops=new();
    float ShiftLeft=>Max(0,ShiftLength-shiftClock);
    static readonly string[] sayHi={"Quick, my bus is a rumor.","Same as last time. You weren't here.","My doctor said not to. So, hurry.","I've been in this line since spring.","It's for a friend. The friend is me.","Make it nice. I'm having a day.","I smelled it from the bridge.","Don't look at my shoes.","I'll have what they wanted.","Surprise me. With exactly this."};
    static readonly string[] sayYes={"Beautiful. I'm going to tell nobody.","That's my whole evening sorted.","You're wasted here.","I could cry. I won't. Here.","Keep it. The change, not the dream.","Ten out of ten. Nine. Ten."};
    static readonly string[] sayNo={"I'm older than when I got here.","I'll write about this. In pen.","My mother warned me about you.","Unbelievable. I believe it, but still."};
    static readonly string[] sayWrong={"That is not that.","Close. Not close.","Do I look like that?","Who is that for?"};

    void ShiftBegin(int i){
        if(!state.ShiftReady(i)||Driving||Hauling!=null)return;
        rushAt=i;shiftServed=shiftItems=shiftTips=shiftStreak=shiftBest=shiftAngry=shiftPick=0;shiftOver=false;shiftClock=0;shiftNext=.5f;pops.Clear();
        var c=counters[i];Teleport(Ventures[i].at+c.stand);yaw=c.yaw;pitch=3;walkVelocity=Vector3.zero;
        if(self)self.gameObject.SetActive(false);SetTable();ScreenPage("shift");PlayUi("bell");
    }
    // Three of the four have no counter of their own: a folding table with what is on offer.
    GameObject shiftTable;
    void SetTable(){
        if(shiftTable)Destroy(shiftTable);shiftTable=null;
        if(rushAt<0||rushAt==3)return;
        var c=counters[rushAt];var t=city.Group("Shift table",Ventures[rushAt].at+c.stand+Quaternion.Euler(0,c.yaw,0)*new Vector3(0,0,1.05f),c.yaw);shiftTable=t.gameObject;
        city.Box(t,0,.92f,0,2.3f,.06f,.62f,"8a6f4e");city.Box(t,0,.88f,.29f,2.3f,.05f,.03f,"5e4a35");
        for(int s=-1;s<=1;s+=2)for(int k=-1;k<=1;k+=2)city.Box(t,s*1.02f,.44f,k*.24f,.05f,.88f,.05f,"4b5157");
        for(int k=0;k<4;k++){
            float x=-.84f+k*.56f;city.Box(t,x,.985f,.02f,.46f,.07f,.44f,"d9cfb8");
            for(int n=0;n<6;n++)city.Box(t,x-.13f+n%3*.13f,rushAt==1?1.05f:1.09f,-.08f+n/3*.18f,rushAt==1?.12f:.085f,rushAt==1?.07f:.16f,rushAt==1?.16f:.085f,c.fill[k]);
        }
    }
    Vector3 ShiftSpot(int slot){var c=counters[rushAt];var q=Quaternion.Euler(0,c.yaw,0);var p=Ventures[rushAt].at+c.stand+q*new Vector3((slot-1)*1.25f,0,c.far-Abs(slot-1)*.25f);p.y=Region.Ground(p.x,p.z);return p;}
    void ShiftTick(float dt){
        if(rushAt<0)return;
        if(page!="shift"||selfDown){ShiftClose();return;}
        shiftClock+=dt;
        cam.transform.SetPositionAndRotation(pos+Vector3.up*1.62f,Quaternion.Euler(pitch,yaw,0));
        var c=counters[rushAt];var q=Quaternion.Euler(0,c.yaw,0);
        for(int i=punters.Count-1;i>=0;i--){
            var p=punters[i];p.hit=Max(0,p.hit-dt*3);
            if(p.mode==0){
                p.walk+=dt*2.6f/Max(1,(p.to-p.from).magnitude);p.actor.transform.position=Vector3.Lerp(p.from,p.to,p.walk);
                p.actor.transform.rotation=Quaternion.LookRotation(p.to-p.from);
                if(p.walk>=1){p.mode=1;p.actor.Play(Motion.Talk);Say4(p,sayHi);}
            }else if(p.mode==1){
                p.actor.transform.rotation=Quaternion.RotateTowards(p.actor.transform.rotation,q*Quaternion.Euler(0,180,0),dt*360);
                if(!shiftOver)p.patience-=dt;
                if(p.patience<p.full*.35f&&p.actor.action!=Motion.No)p.actor.Play(Motion.No,1.4f);
                if(p.patience<=0||shiftOver){if(!shiftOver){shiftAngry++;shiftStreak=0;Say4(p,sayNo);PlayUi("error",.8f);}Leave4(p,3);if(shiftAngry>=4&&!shiftOver){ShiftFinish("Four people walked out. The last one had something to say about it.");Slap4(p);Toast("Four people walked out. "+(shiftDue>0?"Shift over, +"+Cash(shiftDue):"Nobody got anything"));return;}}
            }else{
                p.walk+=dt*2.8f/Max(1,(p.to-p.from).magnitude);p.actor.transform.position=Vector3.Lerp(p.from,p.to,p.walk);
                p.actor.transform.rotation=Quaternion.RotateTowards(p.actor.transform.rotation,Quaternion.LookRotation(p.to-p.from),dt*420);
                if(p.walk>=1){Destroy(p.actor.gameObject);punters.RemoveAt(i);}
            }
        }
        pops.RemoveAll(x=>shiftClock-x.since>1.2f);
        if(shiftOver)return;
        if(ShiftLeft<=0){ShiftFinish(shiftServed==0?"You stood there for a minute. So did they.":shiftAngry==0?"Not one of them left angry. That never happens.":"The line is gone and you still have both hands.");return;}
        if(shiftClock>=shiftNext&&ShiftLeft>6&&punters.Count(p=>p.mode<2)<3)Arrive4();
        var now=Current4();if(now!=null)shiftPick=now.slot;
    }
    // The one the player chose, otherwise whoever is closest to leaving.
    Punter Current4()=>punters.Find(p=>p.mode==1&&p.slot==shiftPick)??punters.Where(p=>p.mode==1).OrderBy(p=>p.patience).FirstOrDefault();
    void Arrive4(){
        int slot=Enumerable.Range(0,3).Where(k=>!punters.Any(p=>p.mode<2&&p.slot==k)).OrderBy(k=>(k*7+shiftServed*5)%3).First();
        float gone=ShiftLength-ShiftLeft;int n=1+Random.Range(0,Min(4,2+FloorToInt(gone/14)));
        var order=new int[n];bool same=Random.value<.14f&&gone>12;if(same)order=new int[Random.Range(3,6)];
        for(int k=0;k<order.Length;k++)order[k]=same&&k>0?order[0]:Random.Range(0,4);
        var spot=ShiftSpot(slot);var side=Quaternion.Euler(0,counters[rushAt].yaw,0)*Vector3.right*(slot==0?-6.5f:slot==2?6.5f:Random.value<.5f?-7.5f:7.5f);
        var actor=city.Cast(spot+side,0,global::Look.Street(Random.Range(0,99999)));actor.Play(Motion.Walk,1,true);
        float full=Lerp(15,9.5f,gone/ShiftLength)+order.Length*1.5f;
        punters.Add(new Punter{actor=actor,order=order,slot=slot,from=spot+side,to=spot,patience=full,full=full,fickle=order.Length>=3&&!same&&Random.value<.3f});
        shiftNext=shiftClock+Lerp(3.4f,1.7f,gone/ShiftLength);
    }
    void Say4(Punter p,string[] lines){p.line=lines[Random.Range(0,lines.Length)];p.lineUntil=shiftClock+2.2f;}
    void Leave4(Punter p,int mode){
        p.mode=mode;p.walk=0;p.from=p.actor.transform.position;p.to=p.from+Quaternion.Euler(0,counters[rushAt].yaw,0)*new Vector3(p.slot==0?-7:p.slot==2?7:Random.value<.5f?-8:8,0,.6f);
        p.actor.Play(Motion.Walk);
    }
    void ShiftServe(int k){
        var p=Current4();if(p==null||shiftOver)return;
        var at=p.actor.transform.position+Vector3.up*1.2f;var toMe=(pos-p.actor.transform.position).normalized;
        if(p.order[p.got]!=k){
            p.patience-=p.full*.2f;p.hit=1;shiftStreak=0;Say4(p,sayWrong);p.actor.Play(Motion.No,1.4f);PlayUi("error",.8f);shake=Max(shake,.25f);return;
        }
        p.got++;PlayAt(counters[rushAt].good,at,.7f,1+p.got*.07f);Fx.Chips(at+toMe*.25f,Vector3.up,counters[rushAt].fill[k],4);
        if(p.fickle&&p.got==p.order.Length-1){p.fickle=false;p.order[p.got]=(p.order[p.got]+Random.Range(1,4))%4;p.line="Wait. No. The other one.";p.lineUntil=shiftClock+2.2f;p.hit=1;PlayUi("paper",.7f);return;}
        if(p.got<p.order.Length)return;
        shiftServed++;shiftItems+=p.order.Length;shiftStreak++;shiftBest=Max(shiftBest,shiftStreak);
        int tip=RoundToInt(state.ShiftBase(rushAt)*Clamp01(p.patience/p.full)*Min(1,.4f+shiftStreak*.08f));shiftTips+=tip;
        pops.Add(("+"+Cash(state.ShiftBase(rushAt)+p.order.Length+tip),at+Vector3.up*.5f,shiftClock,"a8e06a"));PlayUi("coin",.8f,1+Min(8,shiftStreak)*.05f);
        Say4(p,sayYes);Leave4(p,2);if(shiftStreak%5==0){PlayUi("success",.7f);pops.Add((shiftStreak+" in a row!",at+Vector3.up*.95f,shiftClock,cSun));}
    }
    void Slap4(Punter p){var from=p.actor.transform.position;PlayAt("slap",pos+Vector3.up*1.5f);var away=pos-from;away.y=0;Topple(ownId,away.normalized*3+Vector3.up*2,1.6f);}
    void ShiftFinish(string how){
        if(shiftOver)return;
        shiftOver=true;shiftEnd=how;openedAt=Time.unscaledTime;openedFrame=Time.frameCount;
        shiftDue=state.ShiftPay(rushAt,shiftServed,shiftItems,shiftTips);
        Request("shift",rushAt,new Vector3(shiftServed,shiftItems,shiftTips));
        if(shiftServed>0)PlayUi("cash");
    }
    // Walking away pays for what was served so far.
    void ShiftClose(){
        if(!shiftOver)ShiftFinish("");
        foreach(var p in punters)if(p.actor)Destroy(p.actor.gameObject);
        punters.Clear();pops.Clear();rushAt=-1;SetTable();if(self&&!selfDown)self.gameObject.SetActive(third);
        if(page=="shift")ScreenPage("");
    }

    // ---------- on screen ----------
    void GoodIcon(int shop,int k,float x,float y,float s,float a=1){
        var c=counters[shop];string f=c.fill[k];
        void R(float u,float v,float w,float h,string col,float r)=>Round(x+u*s,y+v*s,w*s,h*s,col,r*s,a);
        void Drop(string col){var m=Tilt(45,x+s*.5f,y+s*.56f);R(.26f,.32f,.48f,.48f,col,.1f);GUI.matrix=m;R(.2f,.4f,.6f,.52f,col,.26f);R(.32f,.56f,.12f,.2f,"ffffff",.06f);}
        switch(shop*4+k){
            case 0:case 1:case 15:R(.26f,.06f,.48f,.88f,cLine,.1f);R(.3f,.1f,.4f,.8f,f,.08f);R(.3f,.1f,.4f,.08f,"dfe3e6",.04f);R(.3f,.42f,.4f,.2f,"ffffff",.02f);break;
            case 2:R(.16f,.08f,.68f,.84f,cLine,.1f);R(.2f,.12f,.6f,.76f,f,.07f);R(.3f,.32f,.4f,.36f,"d8483a",.18f);break;
            case 3:R(.04f,.3f,.92f,.4f,cLine,.08f);R(.08f,.34f,.84f,.32f,f,.06f);R(.3f,.34f,.4f,.32f,"f2d9a8",.02f);break;
            case 4:case 5:case 10:Drop(cLine);var o=(x,y,s);x+=s*.06f;y+=s*.07f;s*=.88f;Drop(f);(x,y,s)=o;break;
            case 6:Glyph("sun",x+s*.06f,y+s*.06f,s*.88f,f,cLine);break;
            case 7:R(.14f,.12f,.72f,.76f,cLine,.1f);R(.19f,.17f,.62f,.66f,f,.06f);R(.36f,.17f,.28f,.12f,cLine,.05f);R(.19f,.56f,.62f,.04f,cMuted,.02f);break;
            case 8:R(.08f,.36f,.52f,.52f,cLine,.26f);R(.12f,.4f,.44f,.44f,f,.22f);R(.46f,.44f,.46f,.46f,cLine,.23f);R(.5f,.48f,.38f,.38f,f,.19f);R(.34f,.1f,.42f,.42f,cLine,.21f);R(.38f,.14f,.34f,.34f,"d3ecf2",.17f);break;
            case 9:R(.1f,.16f,.8f,.36f,cLine,.1f);R(.14f,.2f,.72f,.28f,f,.08f);for(int i=0;i<5;i++)R(.17f+i*.14f,.5f,.09f,.34f,cLine,.03f);break;
            case 11:Glyph("star",x+s*.02f,y+s*.02f,s*.96f,cLine,cLine);Glyph("star",x+s*.12f,y+s*.12f,s*.76f,f,f);break;
            case 12:R(.02f,.24f,.96f,.54f,cLine,.26f);R(.06f,.28f,.88f,.46f,"e6b36a",.22f);R(.0f,.4f,1,.2f,cLine,.1f);R(.03f,.43f,.94f,.14f,f,.07f);break;
            default:R(.3f,.24f,.4f,.7f,cLine,.1f);R(.34f,.28f,.32f,.62f,f,.07f);R(.42f,.04f,.16f,.24f,cLine,.05f);R(.45f,.08f,.1f,.2f,f,.03f);R(.38f,.46f,.24f,.2f,"ffffff",.04f);break;
        }
    }
    void ShiftPage(){
        if(rushAt<0){ScreenPage("");return;}
        var c=counters[rushAt];
        if(shiftOver){ShiftResult();return;}
        var cur=Current4();
        foreach(var p in punters){
            var v=cam.WorldToViewportPoint(p.actor.Crown+Vector3.up*.6f);if(v.z<.5f)continue;
            float x=v.x*1440,y=Max(196,(1-v.y)*810);
            if(p.line!=""&&shiftClock<p.lineUntil){float lw=Wd(p.line,15,roundFont)+24,ly=y-(p.mode==1?106:46);Round(x-lw/2-2.5f,ly-2.5f,lw+5,33,cLine,14);Round(x-lw/2,ly,lw,28,"ffffff",12);Txt(x-lw/2,ly+3,lw,24,p.line,15,cLine,roundFont,1,false);}
            if(p.mode!=1)continue;
            bool on=p==cur;float cell=on?46:38,w=p.order.Length*cell+20,h=cell+26,bx=x-w/2+(p.hit>0?Sin(Time.time*60)*5*p.hit:0),by=y-h;
            Slab(bx,by,w,h,on?"fff3c4":cCream,14,on?4:3,5);
            for(int k=0;k<p.order.Length;k++){
                float ix=bx+10+k*cell,iy=by+6;
                if(on&&k==p.got)Round(ix-1,iy-1,cell-1,cell-1,cSun,10);
                GoodIcon(rushAt,p.order[k],ix+3,iy+3,cell-9,k<p.got?.25f:1);
                if(k<p.got)Glyph("check",ix+cell*.2f,iy+cell*.2f,cell*.5f,cLeafDk,cCream);
            }
            float left=Clamp01(p.patience/p.full);Meter(bx+10,by+h-15,w-20,9,left,left>.55f?cLeaf:left>.3f?cSun:cBerry);
        }
        foreach(var x in pops){var v=cam.WorldToViewportPoint(x.at+Vector3.up*(shiftClock-x.since)*.5f);if(v.z>.3f)DOut(v.x*1440-150,(1-v.y)*810-20,300,40,x.text,30,x.col,1,2.5f);}
        // Clock, money, streak.
        float t=ShiftLeft/ShiftLength;
        Slab(490,18,460,74,cCream,20,3.5f,6);D(512,22,260,34,Ventures[rushAt].name,20);
        D(768,22,160,34,Cash(state.ShiftPay(rushAt,shiftServed,shiftItems,shiftTips)),24,cLeafDk,2);Meter(512,62,416,14,t,t>.3f?cTeal:cBerry);
        if(shiftStreak>=2){float w=Wd("x"+shiftStreak,26)+30;var m=Tilt(6,968+w/2,54);Slab(968,32,w,46,cSun,14,3.5f,4);D(968,31,w,46,"x"+shiftStreak,26,cLine,1);GUI.matrix=m;}
        for(int k=0;k<4;k++)Round(496+k*22,98,16,16,k<shiftAngry?cBerry:"ffffff",8,k<shiftAngry?1:.5f);
        // What can be handed over.
        for(int k=0;k<4;k++){
            float x=324+k*202,y=668;var r=new Rect(x,y,190,108);bool over=Over(r);bool hot=cur!=null&&cur.order[cur.got]==k&&shiftServed==0;
            Slab(x,y-(over?3:0),190,108,hot?cSun:over?"ffffff":cCream,20,4,7);
            GoodIcon(rushAt,k,x+62,y+8-(over?3:0),66);D(x,y+72-(over?3:0),190,30,c.goods[k],17,cLine,1);KeyTag(x+10,y+10-(over?3:0),(k+1).ToString(),28,cSun);
            if(GUI.Button(r,"",GUIStyle.none)||Press(KeyCode.Alpha1+k)||Press(KeyCode.Keypad1+k))ShiftServe(k);
        }
        int turn=(Press(KeyCode.D)||Press(KeyCode.RightArrow)?1:0)-(Press(KeyCode.A)||Press(KeyCode.LeftArrow)?1:0);
        if(turn!=0){
            var line=punters.Where(p=>p.mode==1).OrderBy(p=>p.slot).ToList();
            if(line.Count>1){shiftPick=line[(line.IndexOf(cur)+turn+line.Count)%line.Count].slot;Sound();}
        }
        if(shiftClock<4.5f){float w=Wd(c.open,22)+48;Slab(720-w/2,560,w,48,cSun,16,3.5f,5);D(720-w/2,559,w,48,c.open,22,cLine,1);}
        Note(1140,700,280,"A D  switch customer",16,"ffffff",-3);
    }
    void ShiftResult(){
        Backdrop(.45f);
        float y=170+24*(1-EaseIn);
        Slab(430,y,580,410,cCream,26,4,8);TabCardTitle(430,y,"SHIFT OVER");
        B(470,y+44,500,56,shiftEnd,19,cLine,1);
        void Line(int i,string name,string value,string col=null){float ly=y+116+i*40;D(480,ly,300,34,name,19,cMuted);D(720,ly,240,34,value,22,col??cLine,2);Dashed(480,ly+36,480,2,Lift(cMuted,.4f),7,6,2);}
        Line(0,"Served",shiftServed+(state.Venture(rushAt).best==shiftServed&&shiftServed>0?"   new best":""));Line(1,"Walked out",shiftAngry.ToString(),shiftAngry>0?cBerry:cLine);Line(2,"Best streak",shiftBest.ToString());Line(3,"Tips",Cash(shiftTips));
        DOut(430,y+282,580,64,"+"+Cash(shiftDue),52,"a8e06a",1,3);
        if(ToonBtn(590,y+350,260,52,"Back to it",cSun,22,KeyCode.E,"E"))ShiftClose();
    }
    void TabCardTitle(float x,float y,string text){float w=Wd(text,22)+44;var m=Tilt(-3,x+30+w/2,y);Slab(x+30,y-24,w,46,cSun,14,3.5f,5);D(x+30,y-25,w,46,text,22,cLine,1);GUI.matrix=m;}
}
