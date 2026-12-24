using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static TownState;
using static Goods;
using static UnityEngine.Mathf;

// "What now?" The town is open and nothing here is an order. The guide looks at what the crew has, what time it is and
// what they have never tried, then suggests one thing with a place to go. U swaps it for another idea.
public partial class Harbor {
    sealed class Idea {
        public string key,title,how,name,glyph,fill;public Vector3 at;public bool place;public float score;
    }
    readonly List<Idea> ideas=new List<Idea>();
    Idea idea;string chosenIdea="";
    float thinkAt,ideaSince,doneSince=-99;
    string doneText="",doneNote="";
    HashSet<string> goalsSeen;
    bool letterDue;

    float Carry(){float sum=0;foreach(var o in state.finds)if(o.bag||o.cargo)sum+=state.Bid(o);return sum;}
    bool Growing=>state.pots.Any(p=>p.strain>=0);
    void Think(){
        ideas.Clear();
        var s=state;bool first=s.sold==0;
        void Add(string key,float score,string glyph,string fill,string title,string how,string name=null,Vector3 at=default){
            bool place=name!=null;
            if(place&&score<80)score-=Min(14,Distance(at)/55);
            ideas.Add(new Idea{key=key,score=score,glyph=glyph,fill=fill,title=title,how=how,name=name??"",at=at,place=place});
        }
        // ---------- trouble first ----------
        if(s.heat>=60)Add("heat",130,"search",cBerry,"Lose the cops","Break their line of sight and stay out of it. The camper is a good place to be boring.","Camper",Home);
        if(Weary>=Wrecked)Add("sleep",124,"moon",cGrape,"Get some sleep",FloorToInt(Weary)+" hours awake. At "+(int)Limit+" you drop wherever you stand.",s.Owns(0)?"Your bed":"Camper",Bed);
        else if(Weary>=Tired)Add("sleep",s.hour>=21||s.hour<5?74:58,"moon",cGrape,"Call it a day","Sleep in the camper, or buy a coffee and pretend.","Camper",Bed);
        if(s.flat!=0)Add("flat",112,"wrench",cBerry,"Change the flat",s.parts>0?"You have a spare part. Walk up to the pickup.":"Keller Auto Parts sells repair parts.",s.parts>0?"Pickup":StoreNames[1],s.parts>0?s.truck:Desks[1]);
        if(s.burned>=82){
            var pump=Pumps.OrderBy(p=>Distance(p)).First();
            Add("fuel",s.burned>=96?116:92,"drop",cBerry,"Fill the tank","The needle is close to the peg. A full tank is about "+Cash(CeilToInt(s.burned*.7f))+".","Gas station",pump);
        }
        // ---------- promises already made ----------
        if(s.move>0){
            var from=Addresses[s.moveFrom];var to=Addresses[s.moveTo];int left=s.heavy.Count(h=>h.job==1),waiting=s.heavy.Count(h=>h.job==1&&!h.cargo&&(h.pos-from.at).sqrMagnitude<900);
            string time=Max(0,RoundToInt(s.moveUntil-s.Now))+" h left.";
            if(waiting>0)Add("move",96,"truck",cSky,"Load the furniture",waiting+" to load. Two people lift, one person drags. "+time,from.name,from.at);
            else Add("move",96,"truck",cSky,"Drop off the furniture",left+" to deliver. Mind the corners. "+time,to.name,to.at);
        }
        if(s.activeRun>0){int who=s.NextNeighbor;Add("run",95,"people",cSky,Runs[s.RunIndex].title+": meet "+NeighborNames[who],s.TipLeft>0?"There is a tip if you are quick. "+RemainingTime()+" left.":"The tip is gone. The pay is not.",NeighborNames[who],NeighborSites[who]);}
        foreach(var o in s.orders)if(o.accepted){
            bool ready=s.bags[o.strain]>=o.qty;
            if(ready)Add("order"+o.id,93,"chat",cLeaf,"Meet "+Regulars[o.who],o.qty+" bags, "+Cash(o.pay)+". They are already waiting.",Meets[o.spot].name,Meets[o.spot].at);
        }
        var towed=s.wrecks.Find(w=>w.state==2);
        // ---------- things worth money right now ----------
        float worth=Carry();int carried=s.finds.Count(o=>o.bag||o.cargo),van=s.finds.Count(o=>o.source==1);
        bool lead=s.finds.Exists(o=>o.kind==s.job&&(o.bag||o.cargo));
        if(first&&van>0&&s.BagCount<Min(3,s.Capacity))Add("bin0",90,"box",cSun,"Search the moving van","It is right here in the lot and nobody wants what is in it. Take everything.",BinNames[0],Bins[0]);
        if(carried>0){
            bool full=s.BagCount>=s.Capacity;
            Add("sell",first?89:lead?86:full?84:46+Min(26,worth/14),"cash",cLeaf,lead?"Fill the pawn order":full?"Bag full. Sell up":"Sell what you found",
                lead?Names.Pawn+" pays "+Cash(s.Reward)+" for the one they asked for.":"About "+Cash(RoundToInt(worth))+" on you. Say no to the first price.",Names.Pawn,Pawn);
        }
        if(s.pots.Any(p=>p.strain>=0&&p.growth>=1))Add("harvest",79,"drop",cLeaf,"Harvest the plants","They are done. Cut, bag, sell.",s.Owns(0)&&s.pots.FindIndex(p=>p.strain>=0&&p.growth>=1)>3?Deeds[0].name:"Camper",PotSpot(s.pots.FindIndex(p=>p.strain>=0&&p.growth>=1)));
        else if(s.pots.Any(p=>p.strain>=0&&p.water<=.05f))Add("water",60,"drop",cSky,"Water the plants","Dry soil, no growth. They will not say anything.","Camper",PotSpot(s.pots.FindIndex(p=>p.strain>=0&&p.water<=.05f)));
        if(s.seeds.Sum()>0&&s.pots.Any(p=>p.strain<0))Add("plant",s.streetSales==0?77:62,"drop",cLeaf,"Plant that seed","A pot by the camper window is empty.","Camper",PotSpot(s.pots.FindIndex(p=>p.strain<0)));
        if(s.buds.Sum()>0)Add("pack",s.baggies>0?71:55,"bag",cLeaf,s.baggies>0?"Bag the harvest":"Get zip bags",s.baggies>0?"At the camper table. Weighing it properly pays better.":"Ten for "+Cash(10)+". You cannot sell it out of a sock.",s.baggies>0?"Camper table":StoreNames[9],s.baggies>0?PackTable:Desks[9]);
        if(s.BagTotal>0&&!s.orders.Any(o=>o.accepted))Add("street",s.orders.Count>0?70:59,"chat",cLeaf,s.orders.Count>0?"Answer your texts":"Sell a bag on the street",s.orders.Count>0?s.orders.Count+" regulars want something. Tab, then Texts.":"Walk up to somebody, press E and offer. Not to anybody with a badge.");
        for(int i=0;i<Ventures.Length;i++){
            var v=s.Venture(i);if(v.level==0)continue;
            if(v.till>=80)Add("till"+i,56+Min(24,v.till/40),"cash",cLeaf,"Empty the till",Cash(FloorToInt(v.till))+" is sitting in it.",Ventures[i].name,Ventures[i].at);
            if(s.ShiftReady(i))Add("shift"+i,s.shifts==0?66:47,"people",cGrape,"Work the rush","There is a line at "+Ventures[i].name+". One minute, good tips.",Ventures[i].name,Ventures[i].at);
            if(v.supply<8)Add("stock"+i,64,"box",cBerry,"Restock "+Ventures[i].name,"Out of "+Ventures[i].supply+". Closed shops earn nothing.",Ventures[i].name,Ventures[i].at);
        }
        var stuck=s.CallCar;
        if(stuck!=null&&towed==stuck)Add("call",97,"truck",cOrange,"Tow "+StrandedOf(s).name+" to Keller Motors",s.callRides?"Gently. Every hard bump costs 8%, and there is a person on the roof.":StrandedOf(s).name+" fell off. Stop and let them catch up, or take half.",StoreNames[11],Desks[11]);
        else if(stuck!=null&&towed==null)Add("call",s.callsDone==0?75:63,"wrench",cOrange,StrandedOf(s).name+" broke down",Cash(s.callPay)+" for a tow to Keller Motors, "+Cash(s.FixDue)+" if you fix it on the spot.",Addresses[s.callAt].name,stuck.pos);
        if(towed!=null&&towed!=stuck)Add("wreck",68,"truck",cSun,"Get the wreck home","Unhitch it somewhere flat and fix it, or sell it as it stands.",StoreNames[11],Desks[11]);
        else{
            var mine=s.wrecks.Find(w=>w.state==1);
            if(mine!=null){
                int left=Enumerable.Range(0,4).Count(k=>mine[k]<100);
                Add("wreck",s.flips==0?72:61,"wrench",cSun,left==0?"Sell the "+TownState.Cars[mine.model].name:"Fix up the "+TownState.Cars[mine.model].name,left==0?"Four for four. Hitch it up and take it to Keller Motors.":left+" jobs left on it. "+s.parts+" repair parts in the box.",TownState.Cars[mine.model].name,mine.pos);
            }
        }
        // ---------- today's news ----------
        if(s.Happening==Trouble.LostFreight)Add("freight",67,"box",cPink,"Get to the lost crate","It fell off a truck. First one there keeps it, and it takes two to lift.","Lost crate",s.troubleAt);
        if(s.Happening==Trouble.Bear)Add("bear",s.Has(2)||s.Has(3)?69:50,"search",cPink,"Deal with the bear",s.Has(2)||s.Has(3)?"The ranger pays $400. Bring the pickup, bears are heavy.":"$400 from the ranger. A bat is a bad idea and also an idea.",GreenNames[0],s.troubleAt);
        if(s.Happening==Trouble.Collector&&s.finds.Exists(o=>(o.bag||o.cargo)&&!o.Watch&&list[o.kind].type==TownState.Types[s.troubleTag]))Add("collector",82,"tag",cPink,"The collector wants yours","Double price today, only for what you are carrying.",Names.Pawn,Pawn);
        for(int i=0;i<YardSites.Length;i++){
            if(s.yardOffers==null||s.hour<YardOpen(i)||s.hour>=YardClose(i))continue;
            var open=s.yardOffers.Where(o=>o!=null&&o.Site==i&&o.Available(s.hour)&&o.Price(s.hour)<=s.wallet).ToArray();if(open.Length==0)continue;
            bool tried=s.yardOffers.Any(o=>o!=null&&o.sold);
            Add("yard"+i,!first&&s.day==1&&!tried&&i==0?83:tried?42:53,"tag",cPink,YardNames[i],"Open until "+Hour(YardClose(i))+". Some of it sells for double at the pawn shop. Some of it is a fan.",YardNames[i],YardSites[i]);
        }
        // ---------- getting further ----------
        if(!s.satchel&&s.wallet>=135&&!first)Add("satchel",66,"bag",cSun,"Buy a field bag","$135 for three more slots. Fewer trips, more money.",StoreNames[0],Desks[0]);
        var next=s.NextGoal;var (have,price)=Saving(next.text);
        if(price>0&&have>=price&&next.text!="Have $1,000 in hand"&&next.text!="Buy a field bag at Bayview Market"){var h=Hint(next.text);Add("goal",74,"house",cSun,next.text,"You can afford it. "+h.how,h.name,h.at);}
        if(!first&&s.AuctionOpen&&s.wallet>=150&&Enumerable.Range(0,3).Any(i=>!s.LotGone(i)))Add("auction",s.lotsWon==0?57:46,"box",cOrange,"Bid on a storage unit","One look with a flashlight, then outbid three people. Bring the pickup.",StoreNames[6],Desks[6]);
        if(!first){
            if(!Growing&&s.seeds.Sum()==0&&s.BagTotal==0&&s.buds.Sum()==0&&s.wallet>=40)Add("seed",s.streetSales==0?57:44,"drop",cLeaf,"Start a plant","A seed and ten bags cost about $22. The camper has a pot and a lamp.",StoreNames[9],Desks[9]);
            if(s.move==0&&s.movePay>0&&s.hour>6&&s.hour<21)Add("movejob",s.moves==0?56:47,"truck",cSky,"Move somebody's furniture",Cash(s.movePay)+" a piece. Take the job in Work, press J.",Addresses[s.moveFrom].name,Addresses[s.moveFrom].at);
            if(s.activeRun==0)for(int i=0;i<Runs.Length;i++)if(!s.RunPaid(i)){int a=Runs[i].start;Add("start"+i,(s.runsDelivered==0?55:45)-i*2,"people",cSky,"Help "+NeighborNames[a]+" out",Runs[i].title+". "+Cash(Runs[i].fee)+", and a tip if you are quick.",NeighborNames[a],NeighborSites[a]);break;}
            var car=s.wrecks.Where(w=>w.state==0).OrderBy(Asking).FirstOrDefault();
            if(car!=null&&!s.wrecks.Any(w=>w.state>0)&&s.wallet>=Asking(car)+180)Add("buywreck",s.flips==0?58:49,"wrench",cSun,"Flip a wreck",TownState.Cars[car.model].name+" for "+Cash(Asking(car))+". Fixed up it sells for "+Cash(TownState.Cars[car.model].full)+".","Wrecks at "+Names.Recycling,car.pos);
            int snap=Enumerable.Range(0,3).Where(i=>s.PhotoBest(i)==0).DefaultIfEmpty(-1).First();
            if(snap>=0&&s.hour>7&&s.hour<22){var b=PhotoList[PhotoPick(s.day,snap)];Add("photo",s.photoSold==0?56:43,"camera",cPink,"Photo for the paper",b.title+". "+Cash(b.pay)+". Press P for the camera.");}
            if(s.Has(6))Add("fish",s.hour<9||s.hour>17?48:40,"drop",cSky,"Go fishing","Take out the rod with 7. The stall by the pier buys the catch.","Fish stall",FishStall);
            else if(s.wallet>=125)Add("rod",41,"drop",cSky,"Buy a fishing rod","$85 at "+StoreNames[8]+". The bay is free.",StoreNames[8],Desks[8]);
        }
        FavourIdeas(Add);
        int bin=-1;float best=0;
        for(int b=0;b<Bins.Length;b++){
            if(first&&b==0)continue;
            int n=s.finds.Count(o=>o.source==b+1);if(n==0)continue;
            float v=n*4-Distance(Bins[b])/28;if(bin<0||v>best){best=v;bin=b;}
        }
        if(bin>=0&&s.BagCount<s.Capacity)Add("bin"+bin,first?70:52,"box",cSun,"Go through the "+BinNames[bin].ToLowerInvariant(),s.finds.Count(o=>o.source==bin+1)+" things in there today. New stuff every morning.",BinNames[bin],Bins[bin]);
        if(ideas.Count==0)Add("look",1,"people",cSky,"Ask around","People know things. Press E near anybody and ask what is going on.");
        ideas.Sort((a,b)=>b.score.CompareTo(a.score));
        var asked=chosenIdea==""?null:ideas.Find(q=>q.key==chosenIdea);
        if(ideas.Count>6)ideas.RemoveRange(6,ideas.Count-6);
        if(asked!=null&&!ideas.Contains(asked))ideas[ideas.Count-1]=asked;

        // Stay with the current idea unless something clearly better or urgent turns up.
        var top=ideas[0];var now=asked??(idea==null?null:ideas.Find(q=>q.key==idea.key));
        bool mine2=now!=null&&now.key==chosenIdea;
        var pickd=now==null||top.score>=110&&top!=now&&now.score<110||!mine2&&top.score>now.score+9?top:now;
        if(idea==null||pickd.key!=idea.key){ideaSince=Time.unscaledTime;if(pickd.key!=chosenIdea)chosenIdea="";}
        idea=pickd;
    }
    static string Hour(int h)=>(h%12==0?12:h%12)+(h%24<12?" AM":" PM");
    // What the next goal costs, so there is always a number to look at.
    (int have,int price) Saving(string goal){
        int cheapest=Enumerable.Range(0,Ventures.Length).Where(i=>state.Venture(i).level==0).Select(i=>state.VenturePrice(i)).DefaultIfEmpty(0).Min();
        return goal switch{
            "Buy a field bag at Bayview Market"=>(state.wallet,135),"Have $1,000 in hand"=>(state.wallet,1000),"Buy the lot on Summit Lane"=>(state.wallet,LotPrice),
            "Open your first business" or "Run three businesses" or "Own all four businesses"=>(state.wallet,cheapest),
            "Earn $10,000 in total"=>(state.earnings,10000),"Buy the Dock Road warehouse"=>(state.wallet,Deeds[1].price),"Buy the Millbrook bungalow"=>(state.wallet,Deeds[0].price),
            "Be worth $50,000"=>(state.Worth,50000),_=>(0,0)};
    }
    void NextIdea(){
        if(ideas.Count<2)return;
        int i=ideas.FindIndex(q=>q.key==idea?.key);idea=ideas[(i+1)%ideas.Count];chosenIdea=idea.key;ideaSince=Time.unscaledTime;PlayUi("paper",.8f,1.15f);
    }
    void GuideTick(){
        if(letterDue&&page==""&&!CreatorOpen){letterDue=false;ScreenPage("letter");return;}
        if(page==""&&Input.GetKeyDown(KeyCode.U))NextIdea();
        if(Time.unscaledTime<thinkAt)return;
        thinkAt=Time.unscaledTime+.8f;Think();Celebrate();
    }
    void Celebrate(){
        if(goalsSeen==null){goalsSeen=new HashSet<string>();foreach(var g in Goals)if(g.done(state))goalsSeen.Add(g.text);return;}
        foreach(var g in Goals){
            if(goalsSeen.Contains(g.text)||!g.done(state))continue;
            goalsSeen.Add(g.text);doneText=g.text;doneSince=Time.unscaledTime;
            bool stage=Goals.Where(q=>q.stage==g.stage).All(q=>goalsSeen.Contains(q.text));
            doneNote=stage?g.stage<3?"That was \""+Stages[g.stage]+"\". Now: "+Stages[g.stage+1]:"You did all of it. Go bother a friend":"Next: "+state.NextGoal.text;
            PlayUi("success");return;
        }
    }
    void ForgetGuide(){ideas.Clear();idea=null;chosenIdea="";goalsSeen=null;thinkAt=0;doneSince=-99;}

    // ---------- on screen ----------
    // Returns where the next line on the left may start.
    float GuideCard(float x,float y){
        if(idea==null)return y;
        float w=344,pop=SmoothStep(0,1,(Time.unscaledTime-ideaSince)*5);
        var lines=Wrapped(idea.how,14,w-30);int n=Min(lines.Count,3);
        var (have,price)=Saving(state.NextGoal.text);
        float body=60+n*19,h=body+44;
        x-=(1-pop)*18;
        Slab(x,y,w,h,cCream,18,3.5f,6);
        Slab(x+12,y+11,40,40,idea.fill,12,2.5f,0);Glyph(idea.glyph,x+20,y+19,24,cLine,idea.fill);
        string far=idea.place?Metres(Distance(idea.at)):"";
        float fw=far==""?0:Wd(far,15)+8;
        B(x+62,y+7,150,18,"What now?",12,cMuted);
        D(x+62,y+20,w-76-fw,32,Fit(idea.title,19,w-80-fw),19);
        if(far!="")D(x+w-14-fw,y+20,fw,32,far,15,cLeafDk,2);
        for(int i=0;i<n;i++)Txt(x+15,y+57+i*19,w-26,20,lines[i],14,cLine,roundFont,0,false);
        float by=y+body+6;
        KeyTag(x+14,by+4,"U",24,cSun);B(x+46,by+4,150,24,"Another idea",14,cMuted);
        for(int i=0;i<ideas.Count;i++)Dot(x+w-20-(ideas.Count-1-i)*15,by+16,ideas[i].key==idea.key?9:6,ideas[i].key==idea.key?cBerry:cCream2,2);
        y+=h+14;
        // The bigger thing all this is for.
        string goal=state.NextGoal.text;float gw=w;
        Slab(x,y,gw,price>0?46:30,cPaper,14,2.5f,4);
        Txt(x+14,y+2,gw-(price>0?120:24),26,Fit(goal,14,gw-(price>0?126:28),true),14,cLine,roundFont,0,false);
        if(price>0){
            D(x+gw-134,y+1,120,26,Cash(Min(have,price))+" / "+Cash(price),13,cLeafDk,2);
            Meter(x+15,y+29,gw-30,8,Clamp01((float)have/price),have>=price?cLeaf:cSun);
        }
        return y+(price>0?46:30)+14;
    }
    static string Metres(float d)=>d<1000?RoundToInt(d/(d<60?1:5))*(d<60?1:5)+" m":(d/1000).ToString("0.0",System.Globalization.CultureInfo.InvariantCulture)+" km";
    // One pin in the world: the player's own if there is one, otherwise the guide's.
    void Beacon(){
        if(Event.current.type!=EventType.Repaint||page!=""||selfDown)return;
        bool own=markerName!="";
        if(!own&&(idea==null||!idea.place))return;
        var at=own?marker:idea.at;float d=Distance(at);
        float show=Clamp01((d-4.5f)/2.5f);if(show<=0)return;
        at.y=Max(at.y,Region.Ground(at.x,at.z))+Lerp(2.3f,5.5f,Clamp01((d-20)/130));
        var v=cam.WorldToViewportPoint(at);
        float x=v.x*1440,y=(1-v.y)*810;bool off=v.z<.3f||x<70||x>1370||y<70||y>720;
        if(off){
            // Behind the camera the projection is mirrored.
            var to=cam.transform.InverseTransformPoint(at);
            var dir=new Vector2(to.x,to.z<0?Max(.35f*Abs(to.x),Abs(to.z)*.5f):-to.y);
            if(dir.sqrMagnitude<1e-4f)dir=Vector2.up;
            dir.Normalize();
            x=720+dir.x*430;y=398+dir.y*262;
            var keep=GUI.matrix;GUI.matrix=keep*Matrix4x4.TRS(new Vector3(x,y,0),Quaternion.Euler(0,0,Atan2(dir.y,dir.x)*Rad2Deg+45),Vector3.one);
            Round(7,-23,16,16,cLine,3,show);Round(8,-20,11,11,own?cBerry:cSun,2,show);GUI.matrix=keep;
        }else{
            var keep=Tilt(45,x,y+17);Round(x-8,y+9,16,16,cLine,3,show);GUI.matrix=keep;
            keep=Tilt(45,x,y+15);Round(x-6,y+9,12,12,own?cBerry:idea.fill,2,show);GUI.matrix=keep;
        }
        string fill=own?cBerry:idea.fill;
        Round(x-20,y-20,40,40,cLine,20,show);Round(x-17,y-17,34,34,fill,17,show);
        if(show>.6f)Glyph(own?"pin":idea.glyph,x-10,y-10,20,cLine,fill);
        string far=Metres(d);float w=Wd(far,14)+16;
        Round(x-w/2-2,y+(off?24:28)-2,w+4,24,cLine,12,show);Round(x-w/2,y+(off?24:28),w,20,cCream,10,show);
        if(show>.6f)D(x-w/2,y+(off?24:28)-1,w,20,far,14,cLine,1);
    }
    void DoneCard(){
        float t=Time.unscaledTime-doneSince;if(t<0||t>5.2f)return;
        float e=SmoothStep(0,1,t*4)*SmoothStep(0,1,(5.2f-t)*3);
        float w=Max(360,Max(Wd(doneText,28)+196,Wd(doneNote,16,roundFont)+150)),x=720-w/2,y=-120+216*e;
        Slab(x,y,w,86,cSun,24,4,8);
        Dot(x+48,y+43,48,cLeaf,3.5f);Glyph("check",x+33,y+28,30,cLine,cLeaf);
        D(x+90,y+10,w-110,42,doneText,28);
        Txt(x+91,y+50,w-110,24,doneNote,16,"6b4a10",roundFont,0,false);
        var keep=Tilt(-9,x+w-30,y+4);Slab(x+w-78,y-14,92,30,cBerry,9,3,3);DOut(x+w-78,y-16,92,30,"DONE",17,"ffffff",1,1.6f);GUI.matrix=keep;
    }

    // ---------- the letter on the camper door ----------
    static readonly string[] Letter={
        "The camper is yours. So is the truck. They both leak, in different ways, and you'll learn which is which.",
        "There's $200 in the glovebox. That's the inheritance. Don't thank me.",
        "People in this town throw out good stuff and pay good money for it back. Start with the moving van in the lot: grab what looks like money, sell it at Pine Street Pawn, buy something bigger, do it again. Cars, fish, furniture, plants. I never got past fish.",
        "Sleep in the bed, not in the road. And talk to people. They're strange, but they know things."};
    void LetterPage(){
        Backdrop(.55f);
        float e=EaseIn,w=640,x=720-w/2,y=52+30*(1-e);
        var keep=Tilt(-1.4f*e,720,400);
        Slab(x,y,w,630,"f3e7c6",6,4,10);
        for(int i=0;i<19;i++)RectF(x+34,y+121+i*25,w-68,1.5f,"d8c79c");
        RectF(x+64,y+4,2,622,"e3a596");
        Round(x+w/2-62,y-16,124,34,"e8d07a",3,.92f);
        Note(x+84,y+36,400,"Hey kid,",36,cLine,-2);
        float ly=y+96;
        foreach(string p in Letter){foreach(string line in Wrapped(p,18,w-150)){Txt(x+84,ly,w-120,25,line,18,"33404f",roundFont,0,false);ly+=25;}ly+=25;}
        Note(x+w-250,y+540,200,"Uncle Walt",34,cBerry,-5,1);
        Note(x+84,y+566,300,"P.S. The bear is real",15,cMuted,-1);
        GUI.matrix=keep;
        if(ToonBtn(720-150,708,300,54,"Let's make some money",cSun,21)||Press(KeyCode.E)||Press(KeyCode.Return)){PlayUi("paper");ScreenPage("");}
    }
}
