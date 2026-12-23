using UnityEngine;
using System.Linq;
using static Goods;
using static Scenery;

public partial class TownState {
    public Vector3 truck=new Vector3(24,0,-12);
    public float heading=270;
    public int paint, crates, cratesToday,radioMode,freight,records;
    public bool rack,satchel,loose;
    public int CargoMax=>rack?12:8;
    public int CargoCount=>finds.Count(o=>o.cargo);
    public int CargoValue=>finds.Where(o=>o.cargo).Sum(o=>o.Price);
    public Vector3 Tail=>truck+Quaternion.Euler(0,heading,0)*Vector3.forward*1.65f;
    public bool InPawnZone=>Mathf.Abs(truck.x-Pawn.x)<10.3f&&truck.z>-6&&truck.z<10.25f;
    public static readonly string[] StoreNames={"Bayview Market","Keller Auto Parts","Pinebay Savings","Harbor Motel","Halloran Records","Coastal Hardware","Dockside Freight",
        "Harlow Tobacco","Ridgeline Arms","Cedar Garden Supply","Second Street Clothing","Keller Motors"};
    public static readonly Vector3[] Desks={V(-40,0,79),V(-200,0,15),V(200,0,207),V(280,0,-113),V(-40,0,-49),V(-120,0,-177),V(-360,0,-113),
        V(-40,0,15),V(40,0,-113),V(120,0,-113),V(120,0,79),V(-40,0,-177)};
    public const int FirstDesks=7;
    public void Upgrade(){
        if(version>=3)return;
        truck=V(24,0,-12); heading=270;
        foreach(var b in builds)b.pos+=Center-V(22,0,-16);
        if(version==1){
            finds.RemoveAll(q=>!q.bag);
            StockYard();
        }else foreach(var o in finds){
            if(o.source>0)o.pos=Bins[o.source-1];
            else if(!o.bag&&!o.cargo){o.source=1;o.pos=Bins[0];}
        }
        version=3;
    }
    public string Business(string op,int id,Vector3 a){
        var f=finds.Find(t=>t.id==id);
        if(op=="loadall"||op=="load"||op=="unload"||op=="straps"){
            if((a-Tail).magnitude>3.9f)return "Stand by the tailgate";
            if(op=="straps"){
                if(BedUse==0)return "Load something first";
                loose=!loose;
                return loose?"Straps off   /   Hard crashes can spill cargo":"Straps on   /   Cargo secured";
            }
            if(op=="unload"){
                if(f==null||!f.cargo)return "Item unavailable";
                if(BagCount>=Capacity)return "Your bag is full";
                f.cargo=false;f.bag=true;return "Unloaded "+f.Name;
            }
            if(BedUse>=CargoMax)return "Truck bed full";
            var batch=finds.Where(t=>t.bag&&(op=="loadall"||t.id==id)).Take(CargoMax-BedUse).ToArray();
            if(batch.Length==0)return "No items to load";
            loose=true;
            foreach(var q in batch){q.bag=false;q.cargo=true;}
            return "Loaded "+batch.Length+"   /   "+BedUse+" of "+CargoMax+"   /   R to secure";
        }
        if(op=="sellbed"){
            if((a-Pawn).magnitude>4.2f||!InPawnZone)return "Park outside "+Names.Pawn;
            if(CargoCount==0&&!Bulk.Any())return "Truck bed empty";
            int payout=BedValue;
            sold+=CargoCount+Bulk.Count();heavy.RemoveAll(h=>h.cargo&&h.job==0&&h.kind<Pallet);earnings+=payout;wallet+=payout;freight++;
            finds.RemoveAll(q=>q.cargo);Log("Truck sale",payout);
            return "Sold truckload   +"+Cash(payout);
        }
        int index=System.Array.FindIndex(Desks,d=>(d-a).magnitude<=3.35f);
        if(index<0)return "Visit the counter";
        switch(index){
            case 0:
                if(id==0){
                    if(satchel)return "Already equipped";
                    if(!Pay(135,"Field bag"))return "Need $135";
                    satchel=true;return "Bag upgraded   +3 slots";
                }
                if(cratesToday>=3)return "Restocking tomorrow";
                if(BagCount>=Capacity)return "Make room in your bag";
                if(!Pay(65,"Surplus box"))return "Need $65";
                cratesToday++;crates++;
                return Purchase(new[]{0,1,2,7,9,10,12,16}[Random.Range(0,8)],Random.Range(36,86));
            case 1:
                if(id==0){
                    if(rack)return "Rack installed";
                    if(!Pay(280,"Cargo rack"))return "Need $280";
                    rack=true;return "New bed rack   +4 slots";
                }
                if(!Pay(45,"Truck paint"))return "Need $45";
                paint=(paint+1)%5;return "Fresh coat of paint";
            case 2:
                return Act(id==0?"deposit":"withdraw",1,a,Vector3.zero);
            case 3:
                if(!Pay(50,"Motel stay"))return "Need $50";
                Rest();hour=8;return "Good morning   /   Day "+day;
            case 4:
                if(id==0){
                    if(!Pay(22,"Record"))return "Need $22";
                    records++;radioMode=(radioMode+1)%3;return "Now playing   /   "+Tracks[radioMode];
                }
                var equipment=finds.FirstOrDefault(q=>q.bag&&(q.kind==3||q.kind==7||q.kind==10||q.kind==13));
                if(equipment==null)return "Bring an amp, speaker or guitar";
                int price=equipment.Price*2;
                wallet+=price;earnings+=price;sold++;finds.Remove(equipment);Log("Audio trade",price);return "Sold "+equipment.Name+"   +"+Cash(price);
            case 5:
                var tool=finds.FirstOrDefault(q=>q.bag&&!q.Watch&&q.wear<100);
                if(tool==null)return "Bring worn gear in your bag";
                if(!Pay(32,"Repairs"))return "Need $32";
                tool.wear=100;return tool.Name+" restored";
            case 6:
                var lot=finds.Where(q=>q.cargo).Take(3).ToArray();
                if((truck-Desks[6]).magnitude>18||lot.Length<3)return "Park within 18 m with at least 3 items";
                int total=lot.Sum(q=>q.Price)+110;
                foreach(var q in lot)finds.Remove(q);
                wallet+=total;earnings+=total;sold+=3;freight++;Log("Dock sale",total);return "Sold freight    +"+Cash(total);
        }
        return "Unavailable";
    }
    public static readonly string[] Tracks={"Night Desk 88.1","Shoreline 96.7","Cedar County 104.5"};
    bool Pay(int fee,string title){
        if(wallet<fee)return false;
        wallet-=fee;Log(title,-fee);return true;
    }
    string Purchase(int type,int condition){
        var item=new Find{id=++seq,kind=type,bag=true,wear=condition};
        finds.Add(item);return "Unboxed   /   "+item.Name;
    }
}