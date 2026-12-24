using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static Goods;
using Random=UnityEngine.Random;

// Rules for living in Pinebay: sleep, fuel, heavy things, property, side businesses and the day's trouble.
// Same contract as Hustle.cs: no scene access, safe zero defaults, the host decides.
[Serializable] public class Heavy{
    public int id,kind,a=-1,b=-1,job,hp=100;public float grade;        // a and b are the players holding it, job 1 belongs to a moving contract
    public Vector3 pos,tilt;public float facing;public bool cargo;
}
[Serializable] public class Venture{public int level,best;public float supply,till,rest;}
public partial class TownState {
    public const float HourLength=60;               // real seconds in one game hour, a day lasts 24 minutes
    // ---------- sleep ----------
    public float awake;                             // hours since the crew last slept
    public int coffees,cans,collapses;
    public const float Tired=16,Wrecked=24,Dangerous=36,Limit=48;
    public static readonly string[] Drinks={"Black coffee","Volt energy drink"};
    public static readonly int[] DrinkCost={3,5};
    public bool NearBed(Vector3 a)=>Near(a,Bed,3.4f)||Owns(0)&&Near(a,HouseBed,3.4f);
    public string Sleep(int hours){
        hours=Mathf.Clamp(hours,1,12);
        // Eight hours clear a full day. Short naps help less than they promise.
        float left=Mathf.Max(0,awake-hours*3f);
        for(int i=0;i<hours*2;i++)Advance(HourLength*.5f);
        awake=left;nights++;
        return left<1?"Slept "+hours+" h   /   Fully rested":"Slept "+hours+" h   /   Still a little tired";
    }
    // Host only, when the whole crew has been up for two days straight.
    public string Collapse(){
        int bill=Mathf.Min(wallet,Mathf.Max(40,Mathf.RoundToInt(wallet*.2f)));
        int dropped=finds.RemoveAll(o=>o.bag)+BagTotal;
        for(int i=0;i<3;i++)bags[i]=0;
        wallet-=bill;if(bill>0)Log("Clinic bill",-bill);
        for(int i=0;i<20;i++)Advance(HourLength*.5f);
        awake=0;nights++;collapses++;
        return "Blacked out   /   Clinic bill "+Cash(bill)+(dropped>0?", everything you carried is gone":"");
    }

    // ---------- pickup upkeep ----------
    public float burned;                            // fuel used, 0 full, 100 empty
    public int flat;                                // bit per wheel, same order as Scenery.WheelPose
    public float Fuel=>Mathf.Clamp(100-burned,0,100);

    // ---------- heavy things ----------
    public static readonly (string name,Vector3 size,int kg,int value,bool two)[] Heavies={
        ("Refrigerator",new Vector3(.78f,1.72f,.74f),88,160,true),("Three-seat couch",new Vector3(1.95f,.86f,.86f),62,120,true),
        ("Office safe",new Vector3(.72f,.92f,.68f),190,420,true),("Upright piano",new Vector3(1.5f,1.24f,.66f),205,380,true),
        ("Engine block",new Vector3(.72f,.62f,.62f),140,260,true),("Supply pallet",new Vector3(1.02f,.82f,.92f),74,60,true),
        ("Rabbit",new Vector3(.24f,.26f,.46f),2,18,false),("Deer",new Vector3(.52f,1.2f,1.5f),70,190,true),
        ("Wild boar",new Vector3(.56f,.78f,1.24f),95,230,true),("Black bear",new Vector3(.95f,1.05f,1.9f),180,640,true),
        ("Lost freight crate",new Vector3(1.1f,.9f,1.1f),110,0,true),
        ("Striped perch",new Vector3(.2f,.22f,.5f),2,11,false),("Long pike",new Vector3(.22f,.24f,1.05f),6,34,false),
        ("River catfish",new Vector3(.6f,.5f,1.8f),46,165,true),("Shopping cart",new Vector3(.62f,1.0f,1.0f),24,35,true),
        ("Moonjaw",new Vector3(.74f,.78f,1.35f),58,390,true)};
    public const int Pallet=5,Rabbit=6,Deer=7,Boar=8,Bear=9,LostCrate=10;
    public List<Heavy> heavy=new List<Heavy>();
    public int HeavyCargo=>heavy.Count(h=>h.cargo);
    public int BedUse=>CargoCount+heavy.Where(h=>h.cargo).Sum(h=>BedOf(h.kind));
    public Heavy SpawnHeavy(int kind,Vector3 at,float yaw,int job=0){
        var h=new Heavy{id=++seq,kind=kind,pos=at,facing=yaw,job=job};heavy.Add(h);return h;
    }
    public Heavy HeldBy(int who)=>heavy.Find(h=>h.a==who||h.b==who);
    public string Grip(int id,int who,Vector3 actor){
        var h=heavy.Find(q=>q.id==id);
        if(h==null||h.cargo)return "Nothing to lift";
        if(HeldBy(who)!=null)return "Your hands are full";
        if(!Near(actor,h.pos,3.2f))return "Get closer";
        if(h.a<0)h.a=who;else if(h.b<0&&Heavies[h.kind].two)h.b=who;else return "No room to grab it";
        return Heavies[h.kind].two&&h.b<0?"Dragging it alone   /   A second pair of hands would help":"";
    }
    public string LetGo(int who,Vector3 at,float yaw){
        var h=HeldBy(who);
        if(h==null)return "";
        if(h.a==who){h.a=h.b;h.b=-1;}else h.b=-1;
        if(h.a>=0)return "";
        h.pos=at;h.facing=yaw;
        return Arrived(h)??"";
    }
    public string Heave(int who,Vector3 actor){
        var h=HeldBy(who);
        if(h==null)return "Nothing in your hands";
        if(!Near(actor,Tail,4.2f))return "Bring it to the tailgate";
        if(BedUse+BedOf(h.kind)>CargoMax)return "The truck bed is full";
        h.a=h.b=-1;h.cargo=true;loose=true;
        return "Loaded   /   "+Heavies[h.kind].name+"   /   R straps it down";
    }
    public string Unheave(int id,int who,Vector3 actor){
        var h=id>0?heavy.Find(q=>q.id==id):heavy.FindLast(q=>q.cargo);
        if(h==null||!h.cargo||!Near(actor,Tail,4.2f))return "Nothing heavy in the bed";
        if(HeldBy(who)!=null)return "Your hands are full";
        h.cargo=false;h.a=who;h.pos=actor;return "";
    }
    // A thing set down where somebody is waiting for it.
    public string Arrived(Heavy h){
        if(h.job==1&&move>0&&Near(h.pos,Addresses[moveTo].at,6.5f)){
            int pay=Mathf.RoundToInt(movePay*Mathf.Lerp(.35f,1,h.hp/100f)/5f)*5;
            heavy.Remove(h);Earn(pay,Heavies[h.kind].name+" delivered");
            if(heavy.Exists(q=>q.job==1))return "Sold   /   +"+Cash(pay)+"   /   "+heavy.Count(q=>q.job==1)+" more to go";
            move=0;moves++;rep++;
            Earn(movePay/2,"Moving job done");
            return "Sold   /   +"+Cash(pay+movePay/2)+"   /   Job done, tip included";
        }
        if(h.kind==Pallet)for(int i=0;i<Ventures.Length;i++)if(Venture(i).level>0&&Near(h.pos,Ventures[i].at,6)){
            heavy.Remove(h);Venture(i).supply=Mathf.Min(100,Venture(i).supply+60);
            return "Restocked   /   "+Ventures[i].name;
        }
        return null;
    }

    // ---------- moving jobs ----------
    public int move,moveFrom,moveTo,movePay,moves;public float moveUntil;
    public float Now=>day*24f+hour;
    void OfferMove(){
        if(move>0)return;
        moveFrom=Random.Range(0,Addresses.Length);
        do moveTo=Random.Range(0,Addresses.Length);while(moveTo==moveFrom);
        movePay=Mathf.RoundToInt((55+Vector3.Distance(Addresses[moveFrom].at,Addresses[moveTo].at)*.12f)/5)*5;
    }
    string TakeMove(){
        if(move>0)return "Finish the job you already have";
        if(movePay==0)OfferMove();
        move=1;moveUntil=Now+9;
        var at=Addresses[moveFrom].at;int n=Random.Range(2,4);
        for(int i=0;i<n;i++)SpawnHeavy(Random.Range(0,4),at+new Vector3((i-(n-1)*.5f)*2.3f,0,0),Random.Range(-12f,12f),1);
        return "Job taken   /   Pick up at "+Addresses[moveFrom].name;
    }

    // ---------- property ----------
    public int deeds;                               // bit 0 house, bit 1 warehouse
    public static readonly (string name,int price,string blurb)[] Deeds={
        ("Millbrook bungalow",6500,"A real bed, a kitchen table and room for eight more grow pots."),
        ("Dock Road warehouse",4000,"Forty shelves for stock. Midnight clean-outs never touch it.")};
    public bool Owns(int deed)=>(deeds&(1<<deed))!=0;
    public const int Shelf=50,ShelfSpace=40;        // Find.source value for things kept in the warehouse
    public List<Venture> ventures=new List<Venture>();
    public Venture Venture(int i)=>ventures[i];
    public int VenturePrice(int i)=>Mathf.RoundToInt(Ventures[i].price*(Venture(i).level==0?1:.6f*Venture(i).level));
    public float TillCap(int i)=>Ventures[i].hourly*Mathf.Max(1,Venture(i).level)*30;

    // ---------- the day's trouble ----------
    public enum Trouble{None,PowerCut,Storm,LostFreight,Collector,Bear,CarMeet}
    public int trouble,troubleTag;public float troubleUntil;public Vector3 troubleAt;public string headline="";
    public Trouble Happening=>Now<troubleUntil?(Trouble)trouble:Trouble.None;
    public static readonly string[] Types={"radio","case","camera","guitar","tv","fan","phone","amp","drill"};
    public int Bid(Find o)=>o.Price*(Happening==Trouble.Collector&&!o.Watch&&Goods.list[o.kind].type==Types[troubleTag]?2:1);
    public void Start(Trouble t){
        trouble=(int)t;troubleUntil=Now+(t==Trouble.PowerCut?2.5f:t==Trouble.Storm?4:7);troubleTag=0;
        switch(t){
            case Trouble.PowerCut:headline="Power cut. Streetlights are out and every patrol is at the substation.";break;
            case Trouble.Storm:headline="Storm over the bay. Roads are slick, patrols stay in the car.";break;
            case Trouble.LostFreight:
                var a=Addresses[Random.Range(0,Addresses.Length)];troubleAt=a.at+new Vector3(Random.Range(-14f,14f),0,0);
                troubleTag=SpawnHeavy(LostCrate,troubleAt,Random.Range(0,360f)).id;
                headline="A crate fell off a freight truck near "+a.name+". Finders, keepers, maybe.";break;
            case Trouble.Collector:troubleTag=Random.Range(0,Types.Length);headline="A collector is in town. The pawn shop pays double for any "+(Types[troubleTag]=="tv"?"television":Types[troubleTag]=="case"?"case or toolbox":Types[troubleTag])+" today.";break;
            case Trouble.Bear:troubleAt=new Vector3(40,.11f,96);headline="There is a bear in "+GreenNames[0]+". The ranger pays $400 to whoever deals with it.";break;
            case Trouble.CarMeet:headline="Car meet tonight. Keller Motors pays a third more for project cars.";break;
        }
    }

    // ---------- radio ----------
    public bool radioReady,radioOn;public int radioHold;public Vector3 radioPos;public float radioYaw;  // hold 0 standing somewhere, 1 in the truck, 2+n carried by player n

    // ---------- goals ----------
    public static readonly string[] Stages={"Broke","First business","Company","Comfortable"};
    public static readonly (int stage,string text,Func<TownState,bool> done)[] Goals={
        (0,"Sell your first find",s=>s.sold>0),(0,"Buy a field bag at Bayview Market",s=>s.satchel),(0,"Harvest and sell one bag",s=>s.streetSales>0||s.orders.Count>0&&s.sold>3),
        (0,"Finish a moving job",s=>s.moves>0),(0,"Sleep a full night",s=>s.nights>0),(0,"Have $1,000 in hand",s=>s.wallet>=1000||s.earnings>=2500||s.owned),
        (1,"Buy the lot on Summit Lane",s=>s.owned),(1,"Restore and sell a project car",s=>s.flips>0),(1,"Open your first business",s=>s.ventures.Exists(v=>v.level>0)),
        (1,"Reach 24 street reputation",s=>s.rep>=24),(1,"Earn $10,000 in total",s=>s.earnings>=10000),
        (2,"Buy the Dock Road warehouse",s=>s.Owns(1)),(2,"Buy the Millbrook bungalow",s=>s.Owns(0)),(2,"Run three businesses",s=>s.ventures.Count(v=>v.level>0)>=3),
        (2,"Flip five cars",s=>s.flips>=5),(3,"Own all four businesses",s=>s.ventures.Count(v=>v.level>0)>=4),(3,"Be worth $50,000",s=>s.Worth>=50000)};
    public (int stage,string text) NextGoal{get{foreach(var g in Goals)if(!g.done(this))return (g.stage,g.text);return (3,"Everything you wanted. Now spend it");}}
    public int GoalsDone=>Goals.Count(g=>g.done(this));

    // ---------- clock hooks ----------
    void EnsureLife(){
        heavy??=new List<Heavy>();ventures??=new List<Venture>();headline??="";
        while(ventures.Count<Ventures.Length)ventures.Add(new Venture());
        foreach(var h in heavy)if(h.cargo)h.a=h.b=-1;
        if(!radioReady){radioReady=true;radioHold=0;radioPos=PackTable+new Vector3(.5f,1.01f,-.2f);radioYaw=180;}
        if(movePay==0)OfferMove();
        FunEnsure();
    }
    void LifeTime(float hours){
        awake+=hours;
        for(int i=0;i<ventures.Count;i++){
            var v=ventures[i];
            if(v.level==0||v.supply<=0)continue;
            v.supply=Mathf.Max(0,v.supply-hours*2.2f);
            v.till=Mathf.Min(TillCap(i),v.till+hours*Ventures[i].hourly*v.level*(hour>=7&&hour<23?1:.3f));
        }
    }
    void LifeTick(){
        if(move>0&&Now>moveUntil){move=0;heavy.RemoveAll(h=>h.job==1);movePay=0;OfferMove();Toastline="The movers gave up on you. The furniture is gone";}
        if(trouble!=0&&Now>=troubleUntil){
            if(trouble==(int)Trouble.LostFreight)heavy.RemoveAll(h=>h.id==troubleTag&&h.a<0&&!h.cargo);
            trouble=0;headline="";
        }
        if(trouble==0&&day+hour/24>1.55f&&hour>8&&hour<21&&Random.value<.085f)Start((Trouble)Random.Range(1,7));
    }
    [NonSerialized] public string Toastline;        // one line the host still has to announce
    void LifeMidnight(){if(move==0){movePay=0;OfferMove();}FunMidnight();}

    // ---------- requests ----------
    string LifeAct(string op,int id,Vector3 a,Vector3 at){
        switch(op){
            case "vend":
                if(id<0||id>=Vendors.Length||!Near(a,Vendors[id].at,3))return "Step up to the machine";
                int k=Vendors[id].kind;
                if(!Pay(DrinkCost[k],Drinks[k]))return "Need "+Cash(DrinkCost[k]);
                if(k==0)coffees++;else cans++;
                return "Bought   /   "+Drinks[k]+"   /   5 to drink it";
            case "drink":
                if(id==0){if(coffees<=0)return "Out of coffee";coffees--;return "";}
                if(cans<=0)return "Out of energy drinks";cans--;return "";
            case "fuel":{
                if(!Pumps.Any(p=>Near(a,p,6)&&Near(truck,p,8.5f)))return "Park next to the pump";
                int cost=Mathf.CeilToInt(burned*.7f);
                if(burned<2)return "The tank is full";
                if(!Pay(cost,"Fuel"))return "Need "+Cash(cost);
                burned=0;return "Tank full   /   -"+Cash(cost);
            }
            case "tire":
                if(flat==0)return "All four tires hold air";
                if(!Near(a,truck,4.6f))return "Get to the pickup";
                if(parts<1)return "Need one repair part. Keller Auto Parts sells them.";
                parts--;flat&=flat-1;return flat==0?"Wheel changed   /   Good as new":"Wheel changed   /   One more to go";
            case "move-take":return TakeMove();
            case "deed":
                if(id<0||id>=Deeds.Length||Owns(id))return "Already yours";
                if(!Pay(Deeds[id].price,Deeds[id].name))return "Need "+Cash(Deeds[id].price);
                deeds|=1<<id;return Deeds[id].name+" is yours   /   Keys are in the door";
            case "venture":
                if(id<0||id>=Ventures.Length||Venture(id).level>=3)return "Nothing left to upgrade";
                if(!Near(a,Ventures[id].at,7))return "Go and see the place first";
                int price=VenturePrice(id);
                if(!Pay(price,Ventures[id].name))return "Need "+Cash(price);
                if(++Venture(id).level==1){Venture(id).supply=40;return Ventures[id].name+" is yours   /   It came with some stock";}
                return Ventures[id].name+" upgraded to level "+Venture(id).level;
            case "collect":{
                if(id<0||id>=Ventures.Length||!Near(a,Ventures[id].at,7))return "The till is at the business";
                int cash=Mathf.FloorToInt(Venture(id).till);
                if(cash<=0)return Venture(id).supply<=0?"Empty till. It ran out of "+Ventures[id].supply:"The till is empty";
                Venture(id).till-=cash;Earn(cash,Ventures[id].name);return "Sold   /   +"+Cash(cash)+" from the till";
            }
            case "shift":return ShiftAct(id,a,at);
            case "pallet":
                if(!Near(a,Desks[6],4))return "Dockside Freight sells pallets";
                if(!Pay(120,"Supply pallet"))return "Need $120";
                SpawnHeavy(Pallet,Desks[6]+new Vector3(Random.Range(-1.6f,1.6f),.11f,-9.2f),0);
                return "Bought   /   The pallet is on the pavement outside";
            case "soaked":if(smokes>0)smokes=Mathf.Max(0,smokes-10);return "";
            case "fishsell":return SellFish(a);
            case "poach":{
                if(!Near(a,Poacher,5))return "Find somebody who buys game";
                var game=heavy.FindAll(h=>h.kind>=Rabbit&&h.kind<=Bear&&(h.cargo&&Near(truck,Poacher,16)||!h.cargo&&Near(h.pos,Poacher,9)));
                if(game.Count==0)return "Nothing to show him";
                int sum=game.Sum(GameValue);
                foreach(var h in game)heavy.Remove(h);
                hunts+=game.Count;Earn(sum,"Game sold");heat=Mathf.Min(100,heat+2);
                return "Sold   /   +"+Cash(sum);
            }
            case "crate":{
                var c=heavy.Find(h=>h.id==id&&h.kind==LostCrate);
                if(c==null||!Near(a,c.pos,3.6f)&&!(c.cargo&&Near(a,Tail,4)))return "Get closer to the crate";
                heavy.Remove(c);
                int worth=Random.value<.15f?Random.Range(9,16)*100:Random.Range(4,17)*20;
                Earn(worth,"Lost freight");return "Sold   /   +"+Cash(worth)+(worth>=900?"   /   Jackpot":"   /   Not bad");
            }
            case "store":case "unstore":{
                if(!Owns(1)||!Near(a,WarehouseShelf,4.5f))return "Use the warehouse shelves";
                var f=finds.Find(q=>q.id==id);
                if(f==null)return "It is gone";
                if(op=="store"){
                    if(!f.bag)return "Put it in your bag first";
                    if(finds.Count(q=>q.source==Shelf)>=ShelfSpace)return "The shelves are full";
                    f.bag=false;f.source=Shelf;f.pos=WarehouseShelf;return "Stored   /   "+f.Name;
                }
                if(f.source!=Shelf)return "It is not on the shelves";
                if(BagCount>=Capacity)return "Bag full";
                f.source=0;f.bag=true;return "Packed   /   "+f.Name;
            }
            case "radio":
                if(id==0){radioOn=!radioOn;return "";}
                if(id==1){radioMode=(radioMode+1)%3;radioOn=true;return "";}
                if(id>=100){radioHold=id-98;return "";}             // picked up by player id-100
                if(id==2){radioHold=1;return "Radio strapped to the dashboard";}
                radioHold=0;radioPos=at;radioYaw=id*15;return "";       // id 3 to 26 also says which way it faces
        }
        return null;
    }
    public int hunts;
    public void Reward400(){Earn(400,"Ranger's reward");rep+=2;hunts++;troubleUntil=Now;}
    public int GameValue(Heavy h)=>Mathf.RoundToInt(Heavies[h.kind].value*Mathf.Lerp(.5f,1.25f,h.hp/100f));
}
