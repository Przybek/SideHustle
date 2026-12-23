using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static Goods;
using Random=UnityEngine.Random;

// Rules for the street business, wrecks, smokes, weapons and shared sleep. No scene access here:
// the host runs these on its save and every client receives the result in the next town snapshot.
// All fields have safe zero defaults, so towns saved before 0.8 load without a version bump.
[Serializable] public class Pot{public int strain=-1;public float growth,water,care;}
[Serializable] public class Order{public int id,who,strain,qty,pay,spot;public float until;public bool accepted;}
[Serializable] public class Wreck{
    public int id,model,engine,tires,body,paint,state;      // state: 0 for sale, 1 owned, 2 on the hitch, 3 somebody else's breakdown
    public Vector3 pos;public float facing;
    public int this[int part]{
        get=>part==0?engine:part==1?tires:part==2?body:paint;
        set{if(part==0)engine=value;else if(part==1)tires=value;else if(part==2)body=value;else paint=value;}
    }
}
public partial class TownState {
    // ---------- catalogue ----------
    public static readonly (string name,int price,float hours,int yield,int rep,string leaf)[] Strains={
        ("Harbor Haze",34,10,5,0,"6fae45"),("Timber Gold",52,14,5,8,"b5a13c"),("Northern Fog",78,19,6,24,"7f9fb8")};
    public static readonly (int desk,string name,string size,int cost,string key,string blurb)[] Stock={
        (7,"Pinewood cigarettes","pack of 20",9,"smokes","Steadies your hands. Recoil and sway drop while the effect lasts."),
        (7,"Castellan cigars","box of 3",48,"cigars","Look like money. Street customers pay 15% more for a while."),
        (7,"Rolling papers","book of 10",4,"papers","Three papers and one bag make three joints at the camper table."),
        (8,"Ash bat","one, crew-owned",60,"bat","Knocks people flat. Quiet. Nobody writes a report about a bat."),
        (8,"Revolver","six shots",420,"revolver","Accurate and loud. Needs rounds."),
        (8,"Pump shotgun","five shells",880,"shotgun","Clears a doorway and throws you back a step."),
        (8,"Revolver rounds","box of 12",24,"rounds","Shared by the whole crew."),
        (8,"Shotgun shells","box of 8",32,"shells","Shared by the whole crew."),
        (8,"Fishing rod","one, crew-owned",85,"rod","Hold to cast, click on the strike, let go when it runs. Big fish pull back."),
        (8,"Metal detector","one, crew-owned",240,"detector","Beeps faster over buried metal. Parks change overnight, dens pay double."),
        (9,"Harbor Haze seed","single",12,"seed0","Easy grower. Ready in about ten hours."),
        (9,"Timber Gold seed","single",26,"seed1","Slower, pays better. Needs 8 street reputation."),
        (9,"Northern Fog seed","single",48,"seed2","For known growers only. Needs 24 street reputation."),
        (9,"Zip bags","pack of 10",10,"baggies","One bag per portion."),
        (9,"Grow pot","camper or house",90,"pot","Four fit in the camper, eight more in a house of your own."),
        (1,"Repair parts","crate of 2",90,"parts","Used on wrecks. Bigger cars eat more parts."),
        (9,"Drip bottles","set for every pot",55,"drip","Soil stays wet twice as long, so you can stay away for a day."),
        (11,"Repair parts","crate of 2",90,"parts","Used on wrecks. Bigger cars eat more parts.")};
    public static readonly (string key,string name,int full,int tier)[] Cars={
        ("NormalCar1","Corvid sedan",950,0),("NormalCar2","Corvid compact",1100,0),("SUV","Brant Trail",1700,1),
        ("SportsCar","Vesper coupe",2700,2),("SportsCar2","Vesper GT",3600,3)};
    public static readonly string[] PartNames={"Engine","Tires","Bodywork","Paint"};
    public static readonly string[] Regulars={"Dominic","Priya","Kit","Marlon","Bea","Tomasz","Nadia","Cole"};
    public static readonly (string name,Vector3 at,float yaw)[] Meets={
        ("Pine Street, west corner",new Vector3(-58,.11f,9.3f),180),("Harlow Street steps",new Vector3(98,.11f,9.3f),180),
        ("Halloran Records corner",new Vector3(-22,.11f,-73.3f),0),("Downtown arcade",new Vector3(142,.11f,73.3f),180),
        ("Bayview Market corner",new Vector3(-62,.11f,73.3f),180),("Cedar Street wall",new Vector3(-98,.11f,-54.7f),180),
        ("Freight Street stairs",new Vector3(62,.11f,-118.7f),180),("Dock road fence",new Vector3(-222,.11f,-9.3f),0)};

    // ---------- the camper: bed, table, stash and four pots ----------
    public static readonly Vector3 Home=new Vector3(30,0,-36);
    public static readonly Vector3 Bed=Home+new Vector3(-3.1f,0,-.35f),PackTable=Home+new Vector3(-.95f,0,-.55f);
    public static Vector3 PotSpot(int i)=>i<4?Home+new Vector3(.75f+i*.92f,0,-.62f):HousePot(i-4);
    public const int MaxPots=12;
    public int PotRoom=>Owns(0)?MaxPots:4;                 // four in the camper, eight more in the bungalow

    public List<Pot> pots=new List<Pot>();
    public int[] seeds=new int[3],buds=new int[3],bags=new int[3],grade=new int[3];
    public int baggies,papers,smokes,cigars,joints,ammo,shells,arsenal,parts;
    public int rep,streetSales,nights,income,spent,lastIncome,lastSpent,busts,flips;
    public float heat;
    public List<Order> orders=new List<Order>();
    public List<int> served=new List<int>();
    public List<Wreck> wrecks=new List<Wreck>();
    public int wreckDay;
    public bool drip;                                // drip bottles from the garden shop
    public int BagTotal=>bags[0]+bags[1]+bags[2];
    public bool Has(int tool)=>tool==0||(arsenal&(1<<tool))!=0;
    public int StreetPrice(int s)=>Mathf.RoundToInt(Strains[s].price*Mathf.Lerp(.72f,1.22f,(grade[s]==0?55:grade[s])/100f));

    static bool Near(Vector3 a,Vector3 b,float r){a.y=b.y=0;return (a-b).sqrMagnitude<=r*r;}
    static int[] Three(int[] a)=>a!=null&&a.Length==3?a:new int[3];
    public void EnsureStreet(){
        pots??=new List<Pot>();orders??=new List<Order>();served??=new List<int>();wrecks??=new List<Wreck>();
        seeds=Three(seeds);buds=Three(buds);bags=Three(bags);grade=Three(grade);
        if(pots.Count==0)pots.Add(new Pot());
        while(pots.Count>PotRoom)pots.RemoveAt(pots.Count-1);
        if(wreckDay==0||day-wreckDay>=2)StockWrecks();
        EnsureLife();
    }
    public static readonly Vector3[] WreckBays={Yard+new Vector3(-8.2f,0,9.5f),Yard+new Vector3(-4.4f,0,9.5f),Yard+new Vector3(-.6f,0,9.5f)};
    void StockWrecks(){
        wreckDay=day;
        wrecks.RemoveAll(w=>w.state==0);
        for(int i=0;i<WreckBays.Length;i++){
            // A cheap starter is always in the first bay. Sports cars turn up less often.
            int m=i==0?Random.Range(0,2):Random.value<.55f?2:Random.value<.6f?3:4;
            if(wrecks.Exists(w=>Near(w.pos,WreckBays[i],3)))continue;
            wrecks.Add(new Wreck{id=++seq,model=m,pos=WreckBays[i],facing=Random.Range(-9f,9f),
                engine=Random.Range(4,46),tires=Random.Range(0,62),body=Random.Range(8,55),paint=Random.Range(5,40)});
        }
    }
    public static int Value(Wreck w)=>Mathf.RoundToInt(Cars[w.model].full*(.12f+.0034f*w.engine+.0016f*w.tires+.0024f*w.body+.0014f*w.paint)/10)*10;
    public static int Asking(Wreck w)=>Value(w)+30;
    public static int PartsFor(Wreck w,int part){
        int tier=Cars[w.model].tier;
        return part==0?3+tier:part==1?2+tier/2:part==2?2+tier:1;
    }

    // ---------- time ----------
    void StreetTime(float hours){
        foreach(var p in pots){
            if(p.strain<0||p.growth>=1)continue;
            // Growth stalls in dry soil. Water lasts about seven hours.
            float lasts=drip?14:7,wet=Mathf.Min(hours,p.water*lasts);
            p.water=Mathf.Max(0,p.water-hours/lasts);
            p.growth=Mathf.Min(1,p.growth+wet/Strains[p.strain].hours);
            p.care+=wet-(hours-wet)*.6f;
        }
        heat=Mathf.Max(0,heat-hours*4);
    }
    void StreetTick(){
        float now=day*24f+hour;
        orders.RemoveAll(o=>now>o.until);
        // Regulars only have your number after the first harvest.
        if(streetSales+BagTotal==0||hour<8&&hour>2||orders.Count>=3||Random.value>.34f)return;
        int strain=0;
        for(int i=2;i>0;i--)if(rep>=Strains[i].rep&&Random.value<.5f){strain=i;break;}
        int who=Random.Range(0,Regulars.Length),spot=Random.Range(0,Meets.Length);
        if(orders.Exists(o=>o.who==who||o.spot==spot))return;
        int qty=Random.Range(2,4+Mathf.Min(3,rep/10));
        orders.Add(new Order{id=++seq,who=who,strain=strain,qty=qty,spot=spot,until=now+Random.Range(7,13),
            pay=Mathf.RoundToInt(qty*Strains[strain].price*Random.Range(1.14f,1.42f)/5)*5});
    }
    void StreetMidnight(){
        served.Clear();lastIncome=income;lastSpent=spent;income=spent=0;
        EnsureStreet();
    }
    // Skip to 7 AM. Plants, interest, stock and restocks all pass through the normal clock.
    public string Rest(){
        float skip=hour<6.5f?7-hour:31-hour;
        while(skip>0){float h=Mathf.Min(1,skip);Advance(h*HourLength);skip-=h;}
        hour=7;nights++;awake=0;
        return "Good morning   /   Day "+day;
    }
    public bool Night=>hour>=18||hour<6;

    // ---------- requests ----------
    // Returns null for anything that is not street business, so older rules keep handling it.
    string Street(string op,int id,Vector3 a,Vector3 at){
        switch(op){
            case "stock":{
                if(id<0||id>=Stock.Length||!Near(a,Desks[Stock[id].desk],3.6f))return "Visit the counter";
                var g=Stock[id];
                if(g.key=="seed1"&&rep<Strains[1].rep||g.key=="seed2"&&rep<Strains[2].rep)return "They don't know you well enough yet";
                if(g.key=="pot"&&pots.Count>=PotRoom)return Owns(0)?"There is no floor left for another pot":"The camper only fits four pots. A house would fit eight more.";
                int tool=g.key=="bat"?1:g.key=="revolver"?2:g.key=="shotgun"?3:g.key=="rod"?6:g.key=="detector"?7:0;
                if(tool>0&&Has(tool))return "Already in the crew's locker";
                if(g.key=="drip"&&drip)return "Every pot already has one";
                int cost=ShelfPrice(id);
                if(!Pay(cost,g.name))return "Need "+Cash(cost);
                switch(g.key){
                    case "smokes":smokes+=20;break;case "cigars":cigars+=3;break;case "papers":papers+=10;break;
                    case "rounds":ammo+=12;break;case "shells":shells+=8;break;
                    case "revolver":arsenal|=1<<2;ammo+=6;break;case "shotgun":arsenal|=1<<3;shells+=5;break;case "bat":arsenal|=1<<1;break;case "rod":arsenal|=1<<6;break;case "detector":arsenal|=1<<7;break;
                    case "seed0":seeds[0]++;break;case "seed1":seeds[1]++;break;case "seed2":seeds[2]++;break;
                    case "baggies":baggies+=10;break;case "pot":pots.Add(new Pot());break;case "parts":parts+=2;break;case "drip":drip=true;break;
                }
                return "Bought   /   "+g.name;
            }
            case "wear":
                if(!Near(a,Desks[10],3.6f))return "Visit the counter";
                return Pay(35,"New outfit")?"Looking sharp":"Need $35";
            case "plant":{
                int i=id/10,s=id%10;
                if(i<0||i>=pots.Count||s<0||s>2||!Near(a,PotSpot(i),3))return "Step up to the pots";
                if(pots[i].strain>=0)return "Something is already growing here";
                if(seeds[s]<=0)return "No "+Strains[s].name+" seeds";
                seeds[s]--;pots[i]=new Pot{strain=s,water=.35f};
                return "Planted "+Strains[s].name+"   /   Keep it watered";
            }
            case "water":
                if(id<0||id>=pots.Count||!Near(a,PotSpot(id),3))return "Step up to the pots";
                if(pots[id].strain<0)return "Nothing planted";
                // How far the can was tipped. Above the rim the soil turns to soup.
                float level=at.x<=0?1:at.x;
                pots[id].water=Mathf.Clamp01(level);
                if(level>1.02f){pots[id].care=Mathf.Max(0,pots[id].care-1);return "Overwatered   /   Quality takes a hit";}
                if(level>.8f){pots[id].care=Mathf.Min(pots[id].care+.3f,Strains[pots[id].strain].hours);return "Watered   /   Just right";}
                return "Watered";
            case "harvest":{
                if(id<0||id>=pots.Count||!Near(a,PotSpot(id),3))return "Step up to the pots";
                var p=pots[id];
                if(p.strain<0||p.growth<1)return "Not ready yet";
                var s=Strains[p.strain];
                int q=Mathf.Clamp(Mathf.RoundToInt(92*p.care/s.hours)+Mathf.Clamp(Mathf.RoundToInt(at.x),-3,3)*3,15,100);
                int have=buds[p.strain]+bags[p.strain];
                grade[p.strain]=(grade[p.strain]*have+q*s.yield)/(have+s.yield);
                buds[p.strain]+=s.yield;pots[id]=new Pot();
                return "Harvested "+s.yield+" "+s.name+"   /   Quality "+q+"%";
            }
            case "pack":{
                if(!Near(a,PackTable,2.8f))return "Use the camper table";
                if(id<0||id>2||buds[id]==0)return "Nothing to pack";
                // Weighed by hand one at a time, or all at once by eye for a lower grade.
                bool neat=at.x>0;
                int n=neat?1:Mathf.Min(buds[id],baggies);
                if(baggies==0)return "Out of zip bags. Cedar Garden Supply sells them.";
                buds[id]-=n;baggies-=n;bags[id]+=n;
                int all=buds[id]+bags[id];
                grade[id]=Mathf.Clamp(neat?grade[id]+Mathf.CeilToInt(8f/all):grade[id]-Mathf.CeilToInt(9f*n/all),15,100);
                return neat?"Weighed to the gram   /   Quality "+grade[id]+"%":"Packed "+n+" by eye   /   Quality "+grade[id]+"%";
            }
            case "roll":{
                if(!Near(a,PackTable,2.8f))return "Use the camper table";
                int s=Array.FindIndex(bags,b=>b>0);
                if(s<0)return "Pack a bag first";
                if(papers<3)return "Need three rolling papers";
                papers-=3;bags[s]--;joints+=3;return "Rolled three joints";
            }
            case "smoke":
                if(id==0){if(smokes<=0)return "Out of cigarettes";smokes--;return "";}
                if(id==1){if(cigars<=0)return "Out of cigars";cigars--;return "";}
                if(joints<=0)return "Out of joints";
                joints--;heat=Mathf.Max(0,heat-6);return "";
            case "accept":{
                var o=orders.Find(q=>q.id==id);
                if(o==null)return "That order is gone";
                o.accepted=!o.accepted;return o.accepted?Regulars[o.who]+" is waiting at "+Meets[o.spot].name:"Order dropped";
            }
            case "deliver":{
                var o=orders.Find(q=>q.id==id);
                if(o==null||!Near(a,Meets[o.spot].at,3.6f))return "Meet the customer first";
                if(bags[o.strain]<o.qty)return "Need "+o.qty+" bags of "+Strains[o.strain].name;
                bags[o.strain]-=o.qty;orders.Remove(o);
                int pay=Mathf.RoundToInt(o.pay*Mathf.Lerp(.85f,1.15f,grade[o.strain]/100f));
                Earn(pay,"Order for "+Regulars[o.who]);Feel(People.Of(People.Regulars[o.who]).id,1);rep+=3;heat=Mathf.Min(100,heat+3);
                return "Sold   /   +"+Cash(pay);
            }
            case "wreck-buy":{
                var w=wrecks.Find(q=>q.id==id);
                if(w==null||w.state!=0||!Near(a,w.pos,4.6f)&&!Near(a,Desks[11],3.6f))return "Walk up to the car";
                if(wrecks.Count(q=>q.state>0&&!OnCall(q))>=3)return "Sell one of your three project cars first";
                if(!Pay(Asking(w),Cars[w.model].name))return "Need "+Cash(Asking(w));
                w.state=1;return "It's yours   /   Back the pickup up and hitch it";
            }
            case "hitch":{
                var w=wrecks.Find(q=>q.id==id);
                if(w==null||w.state!=1&&w.state!=3||!Near(a,w.pos,4.6f))return "Walk up to the car";
                if(wrecks.Exists(q=>q.state==2))return "Something is already on the hitch";
                if(!Near(truck,w.pos,8.5f))return "Bring the pickup closer";
                w.state=2;return "Hitched   /   Take corners wide";
            }
            case "unhitch":{
                var w=wrecks.Find(q=>q.id==id);
                if(w==null||w.state!=2||!Near(a,w.pos,5))return "Nothing on the hitch";
                if(OnCall(w)){if(Near(w.pos,Desks[11],34))return HandOver(w);w.state=3;callUntil=Mathf.Max(callUntil,Now+2);return "Unhitched   /   They are not happy";}
                w.state=1;return "Unhitched";
            }
            case "mend":{
                var w=wrecks.Find(q=>q.id==id/10);int part=id%10;
                if(w==null||part<0||part>3||w.state==0||OnCall(w)||!Near(a,w.pos,4.6f))return "Walk up to your car";
                if(w.state==2)return "Unhitch it before you work on it";
                if(w[part]>=100)return PartNames[part]+" already done";
                int n=PartsFor(w,part);
                if(parts<n)return "Need "+n+" parts. Keller Auto Parts sells them.";
                parts-=n;w[part]=100;return PartNames[part]+" done   /   Worth "+Cash(Value(w));
            }
            case "wreck-sell":{
                var w=wrecks.Find(q=>q.id==id);
                if(w==null||w.state==0||OnCall(w)||!Near(a,w.pos,5)&&!Near(a,Desks[11],3.6f))return "Walk up to your car";
                if(!Near(w.pos,Desks[11],30))return "Tow it to Keller Motors";
                int pay=Mathf.RoundToInt(Value(w)*(Happening==Trouble.CarMeet?1.33f:1));wrecks.Remove(w);flips++;Earn(pay,Cars[w.model].name);
                return "Sold   /   +"+Cash(pay);
            }
        }
        return null;
    }
    public void Earn(int n,string why){wallet+=n;earnings+=n;sold++;Log(why,n);}

    // The host has already checked where the passer-by is. Each one decides once a day, and the
    // answer depends on the day and the person, so asking twice or on another machine changes nothing.
    public string Offer(int person,int strain,bool flash,out bool sale,out bool snitch){
        sale=snitch=false;
        if(strain<0||strain>2||bags[strain]<=0)return "No bags on you";
        if(served.Contains(person))return "Already asked today";
        served.Add(person);
        int roll=(person*7919+day*104729+person*day*31&0x7fffffff)%100;
        int keen=52+Mathf.Min(24,rep);
        if(roll>=94){snitch=true;heat=Mathf.Min(100,heat+22);return "\"I'm calling this in.\"";}
        if(roll>=keen)return "\"Not today.\"";
        int n=roll<18&&bags[strain]>1?2:1,pay=Mathf.RoundToInt(n*StreetPrice(strain)*(flash?1.15f:1));
        bags[strain]-=n;sale=true;rep++;streetSales+=n;heat=Mathf.Min(100,heat+2);
        Earn(pay,Strains[strain].name+" x"+n);
        return "Sold   /   +"+Cash(pay);
    }
    public void Fee(int n,string why){n=Mathf.Min(n,wallet);wallet-=n;if(n>0)Log(why,-n);}
    // A search on the spot costs less than being chased down.
    public string Search(float strict){
        int lost=BagTotal;heat=Mathf.Max(0,heat-25);
        if(lost==0)return "Nothing on you   /   \"Move along.\"";
        int fine=Mathf.Min(wallet,Mathf.RoundToInt((30+lost*9)*strict));
        for(int i=0;i<3;i++)bags[i]=0;
        Fee(fine,"Police fine");return lost+(lost==1?" bag":" bags")+" taken   /   "+Cash(fine)+" fine";
    }
    public string Bust(){
        int fine=Mathf.Min(wallet,60+Mathf.RoundToInt(heat*3)),lost=BagTotal;
        wallet-=fine;busts++;heat=0;
        for(int i=0;i<3;i++)bags[i]=0;
        if(fine>0)Log("Police fine",-fine);
        return "Busted   /   "+Cash(fine)+" fine"+(lost>0?", "+lost+" bags taken":"");
    }
}
