using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static Goods;
using static TownState;
using static UnityEngine.Mathf;

// PEOPLE owner. Bargaining as a short game of nerve. The host keeps the hidden limit and the patience, so every
// player in town argues over the same deal. The other side always has a standing price on the table: it creeps
// towards you as you push, and you may shake on it at any moment. Pushing too far loses half of what you won.
[Serializable] public class Deal{
    public int kind,item,day,who;                   // kind 0 sell to Pine Street Pawn, 1 yard sale, 2 buy a wreck, 3 sell a car. who is the seller's memory id
    public int ask,limit,stand,offer,patience,full,round,by,bluffs,state;   // state 0 open, 1 agreed, 2 closed for today
    public string said="";                          // topic of the last reaction, every client picks its own line
    public bool Selling=>kind is 0 or 3;
}
public partial class TownState {
    public List<Deal> deals=new List<Deal>();
    // How far each trader bends, how long they listen, and which tone works on them.
    static readonly Dictionary<string,(float bend,int patience,float kind,float firm,float bluff)> Traders=new(){
        ["abe"]=(.2f,4,-.06f,.08f,-.06f),["rosa"]=(.32f,5,.12f,-.04f,.06f),["cal"]=(.36f,5,.08f,-.02f,.16f),["juno"]=(.28f,4,-.02f,.1f,-.2f),["lou"]=(.14f,5,.05f,.02f,.04f)};
    // Nothing negotiated can ever leave these bounds. PeopleChecks holds the rules to them.
    public static float Bound(int kind)=>kind switch{0=>1.25f,1=>.6f,2=>.82f,_=>1.15f};
    public Deal DealOn(int kind,int item)=>deals.Find(q=>q.kind==kind&&q.item==item&&q.day==day);
    int Sticker(int kind,int item){
        if(kind==0){var o=finds.Find(q=>q.id==item);return o==null?0:Bid(o);}
        if(kind==1){var o=YardTicket(item);return o==null||!o.Available(hour)?0:o.Price(hour);}
        var w=wrecks.Find(q=>q.id==item);
        return w==null||(w.state==0)!=(kind==2)?0:kind==2?Asking(w):RoundToInt(Value(w)*(Happening==Trouble.CarMeet?1.33f:1));
    }
    string TraderKey(int kind,int item)=>kind==0?"abe":kind==1?People.Sellers[Clamp(YardTicket(item)?.Site??0,0,2)]:"lou";
    // tone -1 opens, 0 friendly, 1 firm, 2 bluff, 3 shake on the standing price, 4 walk away
    string Bargain(string op,int tone,Vector3 a,Vector3 at){
        if(op!="haggle")return null;
        int kind=RoundToInt(at.y),item=RoundToInt(at.z),offer=RoundToInt(at.x),by=0;
        if(offer>=1000000){by=offer/1000000;offer%=1000000;}        // the speaker's seat travels in front of the offer
        if(kind is <0 or >3)return "Nothing to bargain over";
        if(kind==0&&!Near(a,Pawn,4.6f))return "Bring the item to the pawn counter";
        if(kind is 2 or 3&&!Near(a,Desks[11],4.6f))return "Talk to Big Lou at the desk";
        int price=Sticker(kind,item);
        if(price<=0)return "That deal is over";
        deals.RemoveAll(q=>q.day!=day);
        string key=TraderKey(kind,item);var t=Traders[key];int who=People.Of(key).id;
        var d=DealOn(kind,item);
        float Luck(int salt)=>People.Mix(item*31+day*7+kind,salt,1000)/1000f;
        if(d==null){
            // Every earlier argument today makes the next one shorter.
            int tired=deals.Count(q=>q.kind==kind)/2,mood=Mood(who);
            float bend=Clamp(t.bend*Lerp(.55f,1.15f,Luck(3))+mood*.012f,.04f,Abs(Bound(kind)-1));
            d=new Deal{kind=kind,item=item,day=day,who=who,ask=price,stand=price,offer=price,patience=Clamp(t.patience+(mood>=2?1:mood<=-2?-1:0)-tired,2,6),said="h.open"};
            d.full=d.patience;d.limit=Toward(d,price,bend);
            deals.Add(d);
        }
        if(d.ask!=price){
            // The sticker moved while they were talking. Never let the talk make it worse.
            d.stand=d.Selling?Max(d.stand,price):Min(d.stand,price);d.ask=price;
            d.limit=d.Selling?Max(d.limit,d.stand):Min(d.limit,d.stand);
        }
        if(tone<0)return "";
        if(tone==3)return Shake(d,a);
        if(d.state!=0)return "";
        d.round++;
        if(tone==4){
            // Leaving is a move too. It works once, while they still have the energy to call after you.
            if(d.patience*2>=d.full&&Luck(40+d.round)<.62f+Mood(who)*.05f){d.stand=Creep(d,d.limit,.55f);d.patience=1;d.said="h.bluffwin";}
            else{d.state=2;d.said="h.walk";}
            return "";
        }
        offer=d.Selling?Clamp(offer,d.stand,RoundToInt(d.ask*1.6f)):Clamp(offer,Max(1,RoundToInt(d.ask*.3f)),d.stand);
        d.offer=offer;
        float want=d.limit==d.ask?9:(offer-d.ask)/(float)(d.limit-d.ask);   // 0 is the sticker, 1 is the secret limit
        // Two people working the same trader are harder to read.
        float duo=d.by!=0&&by!=0&&d.by!=by?.12f:0;d.by=by;
        float ease=tone==0?.5f+t.kind+Mood(who)*.05f:tone==1?.78f+t.firm:1;
        if(tone==2){
            float nerve=Clamp(.66f+t.bluff+duo+Mood(who)*.03f-.22f*d.bluffs-.5f*Max(0,want-.8f),.08f,.88f);d.bluffs++;
            if(Luck(70+d.round*3)>=nerve){d.patience-=2;d.stand=Creep(d,d.ask,.3f);d.said="h.bluffloss";return Worn(d,who);}
            if(want<=1)return Agree(d,offer,a);
            d.stand=Creep(d,d.limit,.75f);d.patience--;d.said="h.bluffwin";return Worn(d,who);
        }
        if(want<=ease+duo)return Agree(d,offer,a);
        d.patience-=tone==0||want<=1?1:2;
        bool insult=want>1.7f;
        d.stand=Creep(d,want<1?offer:d.limit,insult?.08f:tone==0?.28f:.42f);
        d.said=insult?(d.Selling?"h.high":"h.low"):want<=ease+.35f?"h.close":tone==0?"h.friendly":"h.firm";
        return Worn(d,who);
    }
    static int Toward(Deal d,int price,float bend)=>d.Selling?Max(price+1,FloorToInt(price*(1+bend))):Min(price-1,CeilToInt(price*(1-bend)));
    static int Creep(Deal d,int goal,float part){int n=RoundToInt(Mathf.Lerp(d.stand,goal,part));return d.Selling?Clamp(n,d.ask,Max(d.ask,d.limit)):Clamp(n,Min(d.ask,d.limit),d.ask);}
    string Worn(Deal d,int who){
        if(d.patience>0)return "";
        d.patience=0;d.state=2;d.stand=Creep(d,d.ask,.5f);
        if(d.said!="h.bluffloss")d.said="h.angry";
        if(d.bluffs>1)Feel(who,-1);
        return "";
    }
    string Agree(Deal d,int price,Vector3 a){d.stand=price;return Shake(d,a);}
    // The money still moves through the ordinary sale, with the difference added on top.
    string Shake(Deal d,Vector3 a){
        int gap=d.Selling?d.stand-d.ask:d.ask-d.stand;
        if(!d.Selling&&wallet<d.stand)return "Need "+Cash(d.stand);
        if(!d.Selling)wallet+=gap;
        string r=d.kind==0?Act("sell",d.item,a,Vector3.zero):d.kind==1?PayYardSale(d.item):Act(d.kind==2?"wreck-buy":"wreck-sell",d.item,a,Vector3.zero);
        bool done=d.kind==0?!finds.Exists(q=>q.id==d.item):d.kind==1?YardTicket(d.item)?.sold==true:d.kind==2?wrecks.Exists(q=>q.id==d.item&&q.state!=0):!wrecks.Exists(q=>q.id==d.item);
        if(!done){if(!d.Selling)wallet-=gap;return r;}
        d.state=1;d.said="h.deal";
        if(gap>0){
            if(d.Selling){wallet+=gap;earnings+=gap;}
            Log("Bargained",gap);
            if(d.round>0&&d.patience>0)Feel(d.who,1);
        }
        return d.Selling?"Sold   /   +"+Cash(d.stand)+(gap>0?"   /   "+Cash(gap)+" over the first offer":""):"Bought   /   -"+Cash(d.stand)+(gap>0?"   /   "+Cash(gap)+" saved":"");
    }
}
public partial class Harbor {
    int hagKind,hagItem,hagOffer,hagRound=-2,hagStand;string hagBack="",hagSaid="";float hagShake=-9,hagWin=-9;
    void OpenHaggle(int kind,int id){
        hagKind=kind;hagItem=id;hagRound=-2;hagSaid="";hagOffer=0;hagBack=page;
        ScreenPage("haggle");Say(-1);
    }
    void Say(int tone)=>Request("haggle",tone,new Vector3((ownId+1)*1000000+hagOffer,hagKind,hagItem));
    // Yard sellers stand at their own table, so the host checks the walk there before the rules run.
    bool AtTable(int ticket,Vector3 actor,int who){var o=state.YardTicket(ticket);return o!=null&&!Seated(who)&&NearSale(o.Site,actor);}
    int HaggleCodeOf(int kind)=>kind==0?600+city.StaffIndex(city.pawnClerk):DeskCode(11);
    int HaggleCode()=>hagKind==0?600+city.StaffIndex(city.pawnClerk):hagKind==1?0:DeskCode(11);
    void HaggleHeard(string msg){
        if(page!="haggle")return;
        if(msg.StartsWith("That deal is over")||msg.StartsWith("Bring the item")||msg.StartsWith("Step up"))LeaveHaggle();
    }
    void LeaveHaggle(){
        string back=hagBack;hagBack="";
        if(back=="store"){keepTalk=true;selected=11;}
        ScreenPage(back=="store"||back=="pawn"?back:"");
    }
    static readonly string[] HaggleTitles={"Sell to "+Names.Pawn,"Make an offer","Buy a project car","Sell your car"};
    // Page: the trader and what they said on the left, the deal on the right, four answers below it.
    void HagglePage(){
        var d=state.DealOn(hagKind,hagItem);
        string key=hagKind==0?"abe":hagKind==1?People.Sellers[Clamp(state.YardTicket(hagItem)?.Site??0,0,2)]:"lou";
        if(who==null||who.key!=key||talkFrame!=openedFrame){
            talkFrame=openedFrame;whoCode=hagKind==1?600:HaggleCode();who=People.Of(key);talker=hagKind==1?city.sales[Clamp(state.YardTicket(hagItem)?.Site??0,0,2)]?.owner:Someone(whoCode);
            int id=who.id;if(!state.Met(id))Request("meet",id);
        }
        if(d!=null&&(d.round!=hagRound||d.said!=hagSaid)){
            bool first=hagRound==-2;
            if(first||hagStand==0)hagStand=d.stand;
            if(!first){bool better=d.Selling?d.stand>hagStand:d.stand<hagStand;if(better)hagWin=Time.unscaledTime;else if(d.said!="h.deal")hagShake=Time.unscaledTime;}
            hagRound=d.round;hagSaid=d.said;hagStand=d.stand;
            if(first)hagOffer=RoundToInt(d.ask*(d.Selling?1.12f:.8f));
            Speak(Next(d.said));
        }
        Dialogue(who.name,who.role,quote);
        float jolt=1-Ease(hagShake,3),glow=1-Ease(hagWin,3);
        float x=884+Sin(Time.unscaledTime*60)*6*jolt,y=196,w=476,h=350;
        TabCard(x,y,w,h,HaggleTitles[hagKind].ToUpperInvariant(),cGrape);
        CashCorner();
        if(d==null){B(x+24,y+30,w-48,30,"Waiting for the host...",16,cMuted);if(Choice("Never mind"))LeaveHaggle();return;}
        string name;
        if(hagKind==0){var o=state.finds.Find(q=>q.id==hagItem);name=o==null?"Sold":Title(o);if(o!=null){Round(x+20,y+24,92,92,cLine,15);Round(x+23,y+27,86,86,cTile,12);Icon(x+26,y+30,80,o.kind);}}
        else if(hagKind==1){var o=state.YardTicket(hagItem);name=o==null?"Sold":o.Name;if(o!=null){Round(x+20,y+24,92,92,cLine,15);Round(x+23,y+27,86,86,cTile,12);Icon(x+26,y+30,80,o.kind);}}
        else{var o=state.wrecks.Find(q=>q.id==hagItem);name=o==null?"Sold":TownState.Cars[o.model].name;Round(x+20,y+24,92,92,cLine,15);Round(x+23,y+27,86,86,"f3e6c8",12);var pic=o==null?null:city.Thumb("car"+o.model);if(pic)GUI.DrawTexture(new Rect(x+26,y+30,80,80),pic,ScaleMode.ScaleToFit);else Glyph("truck",x+42,y+46,48,cLine,"f3e6c8");}
        D(x+128,y+20,w-150,32,Fit(name,21,w-150),21);
        B(x+128,y+52,w-150,22,(d.Selling?"First offer ":"Sticker price ")+Cash(d.ask),14,cMuted);
        D(x+128,y+70,140,30,d.Selling?"They offer":"They want",16,"4a4050");
        string stand=Cash(d.stand);float sw=Wd(stand,30)+30;
        var m=Tilt(-2-3*glow,x+w-24-sw/2,y+90);
        Slab(x+w-24-sw,y+66,sw,48,glow>0?Lift(cLeaf,.2f*glow):cLeaf,13,3,4);DOut(x+w-24-sw,y+63,sw,48,stand,30);GUI.matrix=m;
        // patience: one face less for every push
        B(x+24,y+126,90,24,"Patience",14,cMuted);
        for(int i=0;i<d.full;i++)Dot(x+112+i*28,y+138,19,i<d.patience?(d.patience==1?cBerry:cSun):cCream2,3);
        B(x+200,y+126,w-224,24,d.state==2?"done talking":d.patience==1?"one more push":Online&&d.by>0&&d.by!=ownId+1&&d.round>0?"take turns, it confuses them":"",13,d.patience<=1?cBerry:cMuted,2);
        Dashed(x+22,y+160,w-44,2,"cbb898",10,7);
        if(d.state==0){
            // your number
            int lo=d.Selling?d.stand:Max(1,RoundToInt(d.ask*.35f)),hi=d.Selling?RoundToInt(d.ask*1.5f):d.stand;
            int step=d.ask>=600?10:d.ask>=150?5:d.ask>=50?2:1;
            if(d.Selling&&hagOffer<=lo)hagOffer=lo+step;if(!d.Selling&&hagOffer>=hi)hagOffer=hi-step;
            hagOffer=Clamp(hagOffer,lo,hi);
            D(x+24,y+168,200,30,d.Selling?"You ask for":"You offer",17);
            D(x+w-174,y+164,150,38,Cash(hagOffer),28,cLine,2);
            if(ToonBtn(x+24,y+206,48,44,"-",cCream,24,KeyCode.A))hagOffer=Clamp(hagOffer-step,lo,hi);
            if(ToonBtn(x+w-72,y+206,48,44,"+",cCream,24,KeyCode.D))hagOffer=Clamp(hagOffer+step,lo,hi);
            var bar=new Rect(x+88,y+214,w-176,28);
            float at=hi==lo?0:(hagOffer-lo)/(float)(hi-lo);
            Meter(bar.x,bar.y+4,bar.width,20,at,cGrape);
            Dot(bar.x+bar.width*at,bar.y+14,30,cSun,3.5f);
            var ev=Event.current;
            if((ev.type==EventType.MouseDown||ev.type==EventType.MouseDrag)&&new Rect(bar.x-12,bar.y-8,bar.width+24,46).Contains(ev.mousePosition)){
                hagOffer=lo+RoundToInt(Clamp01((ev.mousePosition.x-bar.x)/bar.width)*(hi-lo)/step)*step;hagOffer=Clamp(hagOffer,lo,hi);ev.Use();}
            string feel=Abs(hagOffer-d.ask)<=d.ask*.08f?"modest":Abs(hagOffer-d.ask)<=d.ask*.18f?"bold":Abs(hagOffer-d.ask)<=d.ask*.32f?"very bold":"an insult";
            Note(x+88,y+250,w-176,feel,15,feel=="an insult"?cBerry:cMuted,-2,1);
            if(ToonBtn(x+24,y+284,w-48,46,"Walk away",cPaper,17,KeyCode.Q,"Q")){Say(4);return;}
        }else{
            Txt(x+24,y+172,w-48,60,d.state==1?(d.Selling?"You got "+Cash(d.stand)+". ":"You paid "+Cash(d.stand)+". ")+(d.stand==d.ask?"The first price, and no hard feelings.":Cash(Abs(d.stand-d.ask))+" better than the first price."):"No more bargaining over this one today. The last price still stands.",16,"4a4050",roundFont,3,true);
        }
        if(d.state==1){if(Choice("Good doing business","",true,KeyCode.E))LeaveHaggle();return;}
        bool money=d.Selling||state.wallet>=d.stand;
        if(d.state==0){
            if(Choice("Ask nicely",Cash(hagOffer)))Say(0);
            if(Choice("Stand firm",Cash(hagOffer)))Say(1);
            if(Choice(d.Selling?"Bluff: someone else wants it":"Bluff: I saw it cheaper",Cash(hagOffer)))Say(2);
        }
        if(Choice(d.Selling?"Take the money":money?"Pay the price":"Not enough cash",Cash(d.stand),money,KeyCode.E))Say(3);
        if(d.state==2&&Choice("Leave it"))LeaveHaggle();
    }
}
