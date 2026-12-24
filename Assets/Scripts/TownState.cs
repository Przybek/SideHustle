using System;
using UnityEngine;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

[Serializable] public class Find {
    public int id,kind,wear,grade,source;
    public Vector3 pos,motion;
    public bool airborne,positioned;
    public float facing;
    public bool bag, cargo, checkedOut, repaired;
    public string Name => Goods.list[kind].name;
    public bool Watch => kind==8;
    public int Price => Watch ? (checkedOut ? grade : 120) : Mathf.RoundToInt(Goods.list[kind].price * wear/100f);
    public string Info => Watch ? (checkedOut ? (grade<500?"Replica":"Certified original"):"Unverified serial") : wear+"% condition";
}
public static class Goods {
    public static readonly (string name,int price,string type)[] list={
        ("Trellis 80  /  radio",98,"radio"),("Redline  /  toolbox",145,"case"),("Volta  /  camera",285,"camera"),
        ("Foxtail  /  guitar",245,"guitar"),("Arcade Club  /  CRT",198,"tv"),("Sundial  /  desk fan",76,"fan"),
        ("Nimbo S  /  phone",390,"phone"),("Highline  /  amp",260,"amp"),("Auremont  /  Mariner",40000,"watch"),
        ("Forge  /  drill",125,"drill"),("Crate Audio  /  speaker",170,"amp"),("Velour  /  suitcase",110,"case"),
        ("Trellis  /  FM Junior",68,"radio"),("Juniper  /  acoustic",440,"guitar"),("Flashfox  /  instant",240,"camera"),
        ("Cove  /  air cooler",120,"fan"),("Calico  /  TV 12",140,"tv"),("Nimbo Mini  /  phone",249,"phone")};
    public static readonly string[] stocks={"NIMB","FRTX","PIER","AURM"};
    public static readonly string[] firms={"Nimbo Mobile","Fortrex Homes","Pinebay Freight","Auremont"};
    public static readonly string[] builds={"Deck","Fence","Pine tree","Workbench","Cabin","Porch lamp","Storage shed","Bench"};
    public static readonly int[] prices={40,25,30,165,950,65,480,45};
    public static string Cash(int n)=>n.ToString("$#,0",CultureInfo.InvariantCulture);
}
[Serializable] public class Structure {public int id,kind,rotation;public Vector3 pos;}
[Serializable] public partial class TownState {
    public int version=3,wallet=200,bank=0,sold,earnings,day=1,seq=0,job=0,requests=0;
    public int[] prices={86,42,110,192},last={86,42,110,192},shares={0,0,0,0},basis={0,0,0,0};
    public float hour=9.0f;
    public int tick=0;
    public string news="Opening bell in Pinebay. First quotes are live.";
    public bool owned;
    public List<Find> finds=new List<Find>();
    public List<Structure> builds=new List<Structure>();
    public List<string> history=new List<string>();
    public static readonly Vector3 Pawn=new Vector3(40,0,11.9f), Lot=new Vector3(280,0,-22), Center=new Vector3(280,0,-32), Yard=new Vector3(-280,0,-32), Pier=new Vector3(-415,0,96), Spawn=new Vector3(22,0,-23);
    public const int LotPrice=800;
    public int Capacity=>(builds.Exists(s=>s.kind==6)?12:6)+(satchel?3:0);
    public int BagCount=>finds.Count(o=>o.bag);
    public int Equity=>Enumerable.Range(0,4).Sum(i=>shares[i]*prices[i]);
    public int Worth=>wallet+bank+Equity+(owned?LotPrice:0)+builds.Sum(s=>Goods.prices[s.kind]/2)+finds.Where(o=>o.bag||o.cargo).Sum(o=>o.Price);
    public int Reward=>Mathf.RoundToInt(Goods.list[job].price*1.35f);
    public string Clock=>((int)hour).ToString("00")+":"+Mathf.FloorToInt(hour%1*60).ToString("00");
    public TownState(){}
    public static TownState Fresh(){
        var s=new TownState();
        s.StockYard();s.EnsureYardSales();s.EnsureStreet();
        s.Log("Welcome to Pinebay",200);
        return s;
    }
    void Log(string reason,int amount){
        if(amount>0)income+=amount;else spent-=amount;
        history.Insert(0,"D"+day+"    "+reason+"     "+(amount<0?"-":"+")+Goods.Cash(Math.Abs(amount)));
        if(history.Count>9)history.RemoveAt(9);
    }
    public static readonly Vector3[] Bins={new Vector3(19.8f,0,-21.5f),Yard+new Vector3(0,0,3),Yard+new Vector3(-6,0,-2),Yard+new Vector3(6,0,-6),Pier,new Vector3(280,0,96),new Vector3(360,0,-160),new Vector3(-120,0,-288),new Vector3(200,0,-224)};
    public static readonly string[] BinNames={"Moving van","Recycling intake","Parts bin","Estate boxes","Lost freight","Oak Street curb","Garage clearout","Ranger cabin","Camp lockers"};
    // 12% originals at $2,400-4,800, the rest $35 replicas. Unverified sale pays $120, appraisal costs $150.
    public static int WatchGrade()=>UnityEngine.Random.value<.12f?UnityEngine.Random.Range(24,49)*100:35;
    public void StockYard(){
        finds.RemoveAll(o=>o.source>0&&o.source!=Shelf);
        int[][] pools={new[]{0,1,12},new[]{4,5,7,10},new[]{9,15,1},new[]{2,11,16},new[]{6,15,17,14},new[]{3,12,4,10},new[]{9,5,7},new[]{13,11,8},new[]{2,3,14,6}};
        for(int i=0;i<Bins.Length;i++)for(int j=0;j<pools[i].Length;j++){
            int k=pools[i][j];
            if(k!=8&&i>0&&UnityEngine.Random.value<.32f)k=pools[i][UnityEngine.Random.Range(0,i==7?2:pools[i].Length)];
            if(k==8&&UnityEngine.Random.value>.4f)k=11; // SH-077: the Mariner turns up on some days, not every day
            finds.Add(new Find{id=++seq,source=i+1,kind=k,pos=Bins[i],wear=UnityEngine.Random.Range(37,99),grade=k==8?WatchGrade():0});
        }
    }
    public void Advance(float dt){
        hour+=dt/HourLength;
        StreetTime(dt/HourLength);LifeTime(dt/HourLength);
        if(hour>=24){
            hour-=24; day++;cratesToday=0;StreetMidnight();LifeMidnight();
            StockYard();EnsureYardSales();
            if(bank>=100){int interest=bank/100;bank+=interest;Log("Savings interest",interest);}
        }
        int period=day*48+Mathf.FloorToInt(hour*2);
        if(tick==period)return;
        tick=period;StreetTick();LifeTick();TradeTick();
        int mover=UnityEngine.Random.Range(0,4);
        bool boom=UnityEngine.Random.value>.48f;
        news=new[]{"Phone launch","Housing permits","Port traffic","Watch exports"}[mover]+(boom?" beat forecasts.":" below expectations.");
        for(int i=0;i<4;i++){
            last[i]=prices[i];
            int change=UnityEngine.Random.Range(-3,4)+(i==mover?(boom?6:-6):0);
            prices[i]=Mathf.Clamp(prices[i]+change,9,1800);
        }
    }
    public static Vector3 Snap(Vector3 p)=>new Vector3(Mathf.Round(p.x),0,Mathf.Round(p.z));
    public static float Radius(int k)=>new[]{1.35f,1.05f,.65f,1f,3.43f,.41f,2.1f,1.1f}[k];
    public bool Buildable(Vector3 p,int k,Vector3 player){
        float r=Radius(k);
        return owned && Mathf.Abs(p.x-Center.x)+r<9.5f && Mathf.Abs(p.z-Center.z)+r<9.5f &&
            Vector3.Distance(p,player)>r+.65f && Vector3.Distance(p,player)<9 &&
            !builds.Any(s=>(p-s.pos).magnitude<Radius(s.kind)+r-.1f);
    }
    public string Act(string op,int id,Vector3 actor,Vector3 pos,int rot=0){
        if(op!="take"&&op!="load"&&op!="unload"&&op!="loadall"&&op!="straps")actor.y=0;
        var point=pos;pos.y=0;
        if(op=="errand")return Errand(id,actor);
        var street=Street(op,id,actor,point);
        street??=LifeAct(op,id,actor,point);
        street??=TradeAct(op,id,actor,point);
        street??=PeopleAct(op,id,actor,point);
        street??=FunAct(op,id,actor,point);
        if(street!=null)return street;
        var o=finds.Find(q=>q.id==id);
        bool pawn=(actor-Pawn).magnitude<4.2f;
        int cost;
        if(op.StartsWith("shop")||op=="load"||op=="unload"||op=="loadall"||op=="sellbed"||op=="straps")return Business(op,id,actor);
        if(op=="spin"||op=="deal"||op=="hit"||op=="stand")return Casino(op,id,actor);
        switch(op){
            case "take":
                if(o==null||o.bag||o.cargo||o.airborne||(actor-o.pos).magnitude>3.7f)return "Move closer to the item";
                if(BagCount>=Capacity)return "Bag full. Load the truck at the tailgate";
                o.source=0;o.bag=true;return "Packed   /   "+o.Name;
            case "sell":case "job":
                if(!pawn||o==null||!(o.bag||(o.cargo&&InPawnZone)))return "Bring the item to the pawn counter";
                if(op=="job" && o.kind!=job)return "No matching order";
                cost=op=="job"?Reward:Bid(o);
                if(op=="job"){requests++;job=(job+1)%Goods.list.Length;if(job==8)job=9;
                    for(int i=0;i<Goods.list.Length&&!finds.Exists(x=>x.kind==job&&x!=o);i++){job=(job+1)%Goods.list.Length;if(job==8)job=9;}}
                wallet+=cost;earnings+=cost;sold++;finds.Remove(o);Log(op=="job"?"Special order":"Pawn sale",cost);
                return "Sold   /   +"+Goods.Cash(cost);
            case "verify":
                if(!pawn||o==null||!(o.bag||(o.cargo&&InPawnZone))||!o.Watch||o.checkedOut)return "Visit "+Names.Pawn+" with a watch";
                if(wallet<150)return "Appraisal costs $150";
                wallet-=150;Log("Appraisal",-150);o.checkedOut=true;return o.Info+"   /   "+Goods.Cash(o.Price);
            case "fix":
                if(o==null||!o.bag||o.Watch||o.wear>=100)return "Nothing to repair";
                if(!builds.Any(s=>s.kind==3&&(actor-s.pos).magnitude<4))return "Build a workbench at your lot";
                if(wallet<15)return "Parts cost $15";
                wallet-=15;o.wear=100;o.repaired=true;Log("Repair parts",-15);return "Repaired to 100%";
            case "lot":
                if(owned||(actor-Lot).magnitude>4)return "Visit the FOR SALE sign";
                if(wallet<LotPrice)return "Need $800 in cash";
                owned=true;wallet-=LotPrice;Log(Names.Lot,-LotPrice);return Names.Lot+" is yours! Press B to build";
            case "build":
                if(id<0||id>=Goods.builds.Length)return "Invalid plan";
                pos=Snap(pos);
                if((truck-pos).magnitude<Radius(id)+2.6f || !Buildable(pos,id,actor))return "Keep clear of buildings and lot edges";
                cost=Goods.prices[id];
                if(wallet<cost)return "Not enough cash";
                builds.Add(new Structure{id=++seq,kind=id,pos=pos,rotation=rot%4});
                wallet-=cost;Log(Goods.builds[id],-cost);
                return "Built "+Goods.builds[id];
            case "remove":
                var b=builds.Find(s=>s.id==id);
                if(b==null || (b.pos-actor).magnitude>9)return "Get closer";
                if(b.kind==6 && BagCount>(satchel?9:6) && builds.Count(s=>s.kind==6)==1)return "Empty your extra slots first";
                cost=Goods.prices[b.kind]/2;
                builds.Remove(b);wallet+=cost;Log("Salvaged",cost);return "Salvaged +"+Goods.Cash(cost);
            case "deposit":case "withdraw":
                bool deposit=op=="deposit";
                int available=deposit?wallet:bank;
                cost=id==1?available:Math.Min(available,100);
                if(cost<=0)return "No funds available";
                if(!deposit)cost=-cost;
                wallet-=cost;bank+=cost;Log(deposit?"Deposit":"Withdrawal",cost);
                return "Bank balance   /   "+Goods.Cash(bank);
            case "buy":case "trade":
                if(id<0||id>=prices.Length)return "Unknown ticker";
                cost=prices[id];
                if(op=="buy"){
                    if(cost>wallet)return "Insufficient cash";
                    wallet-=cost;shares[id]++;basis[id]+=cost;Log("Buy "+Goods.stocks[id],-cost);
                    return "Bought 1 "+Goods.stocks[id];
                }
                if(shares[id]==0)return "No shares to sell";
                basis[id]-=basis[id]/shares[id];shares[id]--;wallet+=cost;Log("Sell "+Goods.stocks[id],cost);
                return "Sold 1 "+Goods.stocks[id];
        }
        return "Unavailable";
    }
}
