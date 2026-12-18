using UnityEngine;
using static TownState;
using static Goods;

public partial class TownState {
    public sealed class Run {
        public readonly string title,offer,pickup,delivery,parcel;
        public readonly int start,via,end,fee,tip;
        public readonly float hours;
        public Run(string title,int start,int via,int end,int fee,int tip,float hours,
                   string offer,string pickup,string delivery,string parcel){
            this.title=title;this.start=start;this.via=via;this.end=end;
            this.fee=fee;this.tip=tip;this.hours=hours;
            this.offer=offer;this.pickup=pickup;this.delivery=delivery;this.parcel=parcel;
        }
        public int Stop(int leg)=>leg==0?start:leg==1?via:end;
        public string Route=>NeighborNames[start]+"   /   "+NeighborNames[via]+"   /   "+NeighborNames[end];
    }

    public static readonly Run[] Runs={
        new Run("Lunch rush",0,1,3,150,55,2.5f,
            "Val's crew is stuck on a transmission job. Take these hot dogs to June for the drinks, then get lunch over to the garage.",
            "Three iced teas, extra lemon. The garage crew has been working since dawn. Get these to Val while the ice holds up.",
            "You saved my lunch break. I'll make sure the crew gets fed.","Garage lunch"),
        new Run("Sound check",4,2,4,270,95,4.5f,
            "My amp is still with Mo at the docks. Take the pickup there and bring it back to me before the show. There's a tip if you're quick.",
            "Found it behind a pallet of sardines. I'll strap the amp to the cab. Bring it back to Leon in one piece.",
            "Plug it in. If the bass rattles the windows, we're ready.","Stage amp"),
        new Run("The surprise",5,1,0,105,40,2,
            "Ray's spent ten birthdays behind that grill. Pick up the cake I ordered from June and surprise him at his cart.",
            "Here's Ray's cake. Careful with the candles. I made the frosting look like mustard, just for him.",
            "You got me a hot dog cake? Tell Esme I owe her a whole summer of free lunches.","Birthday cake")
    };

    // Zero is the absent value for towns saved before these jobs existed.
    // Only the active run and today's receipts travel in the town snapshot.
    public int activeRun,runLeg,receiptDay,receiptMask,runsDelivered;
    public float tipUntil;
    public int RunIndex=>activeRun-1;
    public int NextNeighbor=>activeRun==0?-1:Runs[RunIndex].Stop(runLeg);
    public bool AmpOnRoof=>activeRun==2&&runLeg==2;
    public bool RunPaid(int index)=>receiptDay==day&&(receiptMask&(1<<index))!=0;
    public float TipLeft=>tipUntil-(day*24f+hour);
    public bool TruckAtStop=>NextNeighbor>=0&&Vector3.Distance(truck,NeighborSites[NextNeighbor])<25f;

    // Encode the expected leg as well as the run so simultaneous messages can
    // never turn a pickup into a delivery or pay twice for the same order.
    string Errand(int id, Vector3 actor){
        if(id<0||id>=Runs.Length*3)return "Unknown job";
        int index=id/3,leg=id%3;
        var r=Runs[index];
        if(RunPaid(index))return "Already paid today";
        if(leg==0?activeRun!=0:RunIndex!=index||runLeg!=leg)return "Check QuickJob for the current stop";
        if(!(Vector3.Distance(actor,NeighborSites[r.Stop(leg)])<3.6f))return "Move closer to "+NeighborNames[r.Stop(leg)];
        if(leg==0){
            activeRun=index+1;
            runLeg=1;
            tipUntil=day*24f+hour+r.hours;
            return r.title+"   /   Meet "+NeighborNames[r.via];
        }
        if(index==1&&!TruckAtStop)return "Bring the pickup within 25 m";
        if(leg==1){
            runLeg=2;
            return r.parcel+"   /   Deliver to "+NeighborNames[r.end];
        }
        bool onTime=TipLeft>0;
        int pay=r.fee+(onTime?r.tip:0);
        if(receiptDay!=day){receiptDay=day;receiptMask=0;}
        receiptMask|=1<<index;
        activeRun=runLeg=0;tipUntil=0;
        runsDelivered++;
        wallet+=pay;earnings+=pay;
        Log(r.title,pay);
        return r.title+"   +"+Cash(pay)+(onTime?"   /   Tip included":"");
    }
}

public partial class Scenery {
    Transform tourRig;
    public void NeighborCargo(TownState state){
        if(!tourRig&&state.AmpOnRoof){
            tourRig=Group("Stage amp",V(0,2.097f,-.41f),0,pickup);
            Box(tourRig,0,.042f,0,1.63f,.083f,.72f,navy);
            var amp=ObjectModel(new Find{kind=7});
            amp.SetParent(tourRig,false);
            amp.localPosition=V(0,.085f,0);
            amp.localRotation=Quaternion.Euler(0,180,0);
            amp.localScale=Vector3.one*1.41f;
            for(int s=-1;s<=1;s+=2){
                Box(tourRig,.83f*s,.015f,0,.08f,.11f,.72f,steel);
                Box(tourRig,.278f*s,.94f,0,.042f,.03f,.63f,gold);
                for(int j=-1;j<=1;j+=2)Box(tourRig,.278f*s,.503f,.302f*j,.042f,.864f,.028f,gold);
            }
        }
        if(tourRig)tourRig.gameObject.SetActive(state.AmpOnRoof);
    }
}

public partial class Harbor {
    bool pawnOrders;
    int pendingLeg=-1;
    float waitForCrew;
    string RemainingTime(){
        int seconds=Mathf.Max(0,Mathf.CeilToInt(state.TipLeft*32));
        return (seconds/60)+":"+(seconds%60).ToString("00");
    }
    string TipLabel(int index){
        var job=Runs[index];
        if(state.RunIndex!=index)return "+"+Cash(job.tip)+" tip within "+(int)(job.hours*32)+" sec";
        if(state.TipLeft<=0)return "Base pay guaranteed";
        return "+"+Cash(job.tip)+" tip   /   "+RemainingTime()+" left";
    }
    void TrackNeighbor(int site)=>Track("Meet "+NeighborNames[site],NeighborSites[site]);
    void NeighborWaypoint(){
        // A co-op partner can finish a leg while we are on the road.
        // Only move the pin when the player was following that job.
        if(!markerName.StartsWith("Meet "))return;
        if(client&&Time.unscaledTime<waitForCrew&&state.runLeg==pendingLeg)return;
        pendingLeg=-1;
        if(state.activeRun==0){
            if(markerName.Contains(" / "))markerName="";
            return;
        }
        int next=state.NextNeighbor;
        markerName="Meet "+NeighborNames[next]+" / "+(state.TipLeft>0?RemainingTime():"base");
        marker=NeighborSites[next];
    }
    bool NeighborBoard(){
        if(Btn(714,100,116,43,"Local runs",!pawnOrders,mint,16))pawnOrders=false;
        if(Btn(838,100,120,43,"Pine Pawn",pawnOrders,yellow,16))pawnOrders=true;
        if(pawnOrders)return false;
        T(482,161,475,42,"DAILY RUNS    /    "+state.runsDelivered+" DELIVERED",20,yellow,true);
        for(int i=0;i<Runs.Length;i++){
            float y=210+i*138;
            var job=Runs[i];
            bool active=state.RunIndex==i,paid=state.RunPaid(i);
            int site=active?state.NextNeighbor:job.start;
            Round(480,y,477,126,dark2,9);
            RectF(480,y+7,5,112,paid?sub:active?mint:yellow);
            T(497,y+6,311,35,job.title,26,foam,true);
            T(803,y+6,135,35,paid?"PAID":Cash(job.fee),24,paid?sub:mint,true,2);
            T(497,y+40,447,32,job.Route,18,sub);
            T(497,y+76,239,38,paid?"Back tomorrow":TipLabel(i),17,active?yellow:foam);
            if(!paid&&(active||state.activeRun==0)){
                string text=(active?"Next   /   ":"Find   /   ")+NeighborNames[site];
                if(Btn(742,y+74,197,39,text,true,active?mint:yellow,17))TrackNeighbor(site);
            }else if(!paid)T(730,y+76,209,38,"Finish current run",16,sub,false,2);
        }
        string hint=state.activeRun==2?"Park the pickup within 25 m at both stops.":"One shared job at a time. Talk with E.";
        T(478,630,480,59,hint,18,sub,false,1);
        return true;
    }
    void NeighborDialog(){
        int site=selected;
        bool running=state.activeRun>0;
        int index=running?state.RunIndex:System.Array.FindIndex(Runs,r=>r.start==site);
        if(index<0){
            index=0;
            while(index<Runs.Length-1&&state.RunPaid(index))index++;
        }
        var job=Runs[index];
        int leg=running?state.runLeg:0;
        int stop=job.Stop(leg);
        bool paid=state.RunPaid(index),right=site==stop;
        bool needsTruck=running&&index==1;
        bool park=needsTruck&&right&&!state.TruckAtStop;
        string quote=leg==0?job.offer:leg==1?job.pickup:job.delivery;
        if(!right){
            string smallTalk=site switch {
                1=>"Careful with those peaches. They bruise if you look at them funny.",
                2=>"The tide brought in half a delivery van this morning.",
                3=>"That sound? Loose belt. At least I hope it's a loose belt.",
                _=>"Hey, good to see you."
            };
            quote=smallTalk+" "+NeighborNames[stop]+(running?" is waiting for you. I'll mark the spot.":" could use a hand with a delivery. Want directions?");
        }
        if(paid)quote="That's a wrap for today. Come back tomorrow and we'll put you to work again.";
        Panel(NeighborNames[site].ToUpper(),Borough.Area(NeighborSites[site])+"    /    "+(running?"Crew delivery":"Neighborhood jobs"));
        T(285,246,860,111,quote,25,ink);
        RectF(285,374,870,155,"e6d9bb");
        RectF(285,374,6,155,teal);
        T(310,382,565,53,job.title.ToUpper(),34,ink,true);
        T(862,382,270,53,paid?"PAID":Cash(job.fee),33,teal,true,2);
        T(310,438,520,36,job.Route,21,ink);
        if(!paid)T(827,438,305,36,TipLabel(index),19,teal,false,2);
        string detail=running?"Next stop   /   "+NeighborNames[stop]:"The tip timer starts when you take the job.";
        if(index==1)detail="Park the pickup within 25 m of Mo and Leon. The amp rides on the roof.";
        if(paid)detail="Open QuickJob to check other orders.";
        T(310,477,818,40,detail,18,park?"a63b25":ink);
        if(!paid){
            string label=park?"Find pickup":!right?"Find "+NeighborNames[stop]:leg==0?"Take the job":leg==1?(needsTruck?"Load stage amp":"Collect "+job.parcel.ToLower()):"Deliver for "+Cash(job.fee+(state.TipLeft>0?job.tip:0));
            if(Btn(285,567,359,65,label,true,yellow,21)){
                if(park)Track("Pickup",state.truck);
                else if(!right)TrackNeighbor(stop);
                else {
                    Request("errand",index*3+leg);
                    pendingLeg=leg;waitForCrew=Time.unscaledTime+2;
                    if(leg<2)TrackNeighbor(job.Stop(leg+1));
                    else {if(markerName.StartsWith("Meet "))markerName="";ScreenPage("");}
                }
            }
        }
        if(Btn(paid?285:666,567,233,65,"QuickJob",false)){pawnOrders=false;ScreenPage("jobs");}
        if(Btn(920,567,235,65,"See you",false))ScreenPage("");
    }
    void NeighborChecks(){
        var s=TownState.Fresh();
        int initial=s.wallet;
        s.Act("errand",0,NeighborSites[0]+Vector3.right*10,Vector3.zero);
        Must(s.activeRun==0,"reject remote errand");
        void At(int id,int stop)=>s.Act("errand",id,NeighborSites[stop],Vector3.zero);
        At(0,0);At(2,3);At(3,4);
        Must(s.NextNeighbor==1&&s.wallet==initial,"shared errand has ordered stops");
        At(1,1);
        s=JsonUtility.FromJson<TownState>(JsonUtility.ToJson(s));
        Must(s.NextNeighbor==3&&s.TipLeft>0,"errand survives save");
        At(2,3);At(2,3);At(0,0);
        Must(s.activeRun==0&&s.runsDelivered==1&&s.wallet==initial+205,"one lunch payout with tip");
        At(3,4);s.truck=NeighborSites[2]+Vector3.right*40;At(4,2);
        Must(!s.AmpOnRoof&&s.NextNeighbor==2,"no remote loading");
        s.truck=NeighborSites[2];At(4,2);
        Must(s.AmpOnRoof&&s.NextNeighbor==4,"stage amp loaded");
        s.Advance(32*5);s.truck=NeighborSites[4];At(5,4);
        Must(!s.AmpOnRoof&&s.wallet==initial+475,"late delivery still pays base");
        At(6,5);At(7,1);At(8,0);
        Must(s.runsDelivered==3&&s.wallet==initial+620,"all three deliveries");
        s.Advance(32*11);At(0,0);
        Must(s.day==2&&s.NextNeighbor==1,"errands refresh at midnight");
    }
}
