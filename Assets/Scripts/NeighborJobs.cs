using UnityEngine;
using System.Linq;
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
            "You got me a hot dog cake? Tell Esme I owe her a whole summer of free lunches.","Birthday cake"),
        new Run("Peach emergency",1,5,2,140,45,3,
            "Esme promised the dock crew a peach cobbler and she's out of peaches. Run this crate up to her before she starts on the canned ones.",
            "Bless you. It went straight in the oven and it's still bubbling. Hold it level and get it down to Mo.",
            "She remembered the crust! Nobody on this dock is lifting another thing until it's gone.","Peach cobbler"),
        new Run("Fish out of water",2,0,5,120,40,2.5f,
            "This little fella came up in a crab pot and he's no crab. Esme has a tank. Ray keeps a clean pickle jar, so stop there first.",
            "A goldfish. In my pickle jar. Fine, I rinsed it twice. Get him to Esme before he starts smelling like dill.",
            "Oh, he's perfect. I'm naming him Gherkin. Don't tell Ray.","Goldfish in a jar"),
        new Run("Loose screw",3,4,1,135,45,2.5f,
            "Leon left his tuning fork in my toolbox and I've been checking brakes with it. Take it back, and ask him for June's blender.",
            "So that's where it went! And here's the blender. I fixed the hum. It's in B flat now.",
            "It hums? Well, it's prettier than the last one. Tell Leon the first smoothie is his.","June's blender")
    };
    // Runs past the first three are remembered here. Older builds skip a field they don't know,
    // but would trip over an activeRun beyond their own list.
    public int moreRun;
    public const int FirstRuns=3;
    public int RunNow=>activeRun>0?activeRun:Mathf.Clamp(moreRun,0,Runs.Length);

    // Zero is the absent value for towns saved before these jobs existed.
    // Only the active run and today's receipts travel in the town snapshot.
    public int activeRun,runLeg,receiptDay,receiptMask,runsDelivered;
    public float tipUntil;
    public int RunIndex=>RunNow-1;
    public int NextNeighbor=>RunNow==0?-1:Runs[RunIndex].Stop(runLeg);
    public bool AmpOnRoof=>activeRun==2&&runLeg==2;
    public bool RunPaid(int index)=>receiptDay==day&&(receiptMask&(1<<index))!=0;
    public float TipLeft=>tipUntil-(day*24f+hour);
    public bool TruckAtStop=>NextNeighbor>=0&&Vector3.Distance(truck,NeighborSites[NextNeighbor])<25f;

    // What a resident wants from the crew right now. Derived from the fields above,
    // so it adds nothing to saves or LAN snapshots.
    public enum Lead {Quiet,Waiting,Offer,Underway,Queued,Done}
    public (Lead kind,int run) LeadFor(int site){
        if(site<0)return (Lead.Quiet,-1);
        if(NextNeighbor==site)return (Lead.Waiting,RunIndex);
        int own=System.Array.FindIndex(Runs,r=>r.start==site);
        if(own<0)return (Lead.Quiet,-1);
        if(RunIndex==own)return (Lead.Underway,own);
        if(RunPaid(own))return (Lead.Done,own);
        return (RunNow>0?Lead.Queued:Lead.Offer,own);
    }

    // Encode the expected leg as well as the run so simultaneous messages can
    // never turn a pickup into a delivery or pay twice for the same order.
    string Errand(int id, Vector3 actor){
        if(id<0||id>=Runs.Length*3)return "Unknown job";
        int index=id/3,leg=id%3;
        var r=Runs[index];
        if(RunPaid(index))return "Already paid today";
        if(leg==0?RunNow!=0:RunIndex!=index||runLeg!=leg)return "Check the Work app for the current stop";
        if(!(Vector3.Distance(actor,NeighborSites[r.Stop(leg)])<3.6f))return "Move closer to "+NeighborNames[r.Stop(leg)];
        if(leg==0){
            if(index<FirstRuns)activeRun=index+1;else moreRun=index+1;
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
        activeRun=moreRun=runLeg=0;tipUntil=0;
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
            tourRig=Group("Stage amp",V(0,CabRoof+.12f,-.41f),0,pickup);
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
    int pendingLeg=-1;
    float waitForCrew;
    string RemainingTime(){
        int seconds=Mathf.Max(0,Mathf.CeilToInt(state.TipLeft*HourLength));
        return (seconds/60)+":"+(seconds%60).ToString("00");
    }
    string TipLabel(int index){
        var job=Runs[index];
        if(state.RunIndex!=index)return "+"+Cash(job.tip)+" tip within "+(int)(job.hours*HourLength)+" sec";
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
        if(state.RunNow==0){
            if(markerName.Contains(" / "))markerName="";
            return;
        }
        int next=state.NextNeighbor;
        markerName="Meet "+NeighborNames[next]+" / "+(state.TipLeft>0?RemainingTime():"base");
        marker=NeighborSites[next];
    }
    // Work app, second tab: the three daily runs plus the Pine Street Pawn special order.
    void GigsApp(float x,float y,float w){
        float sx=x+24,sw=w-48;
        D(sx,y-4,300,30,"Daily runs",20);
        float cx=sx+sw-150;
        Chip(ref cx,y-4,state.runsDelivered+" delivered",false,14,cCream2,false,false);
        for(int i=0;i<Runs.Length;i++){
            float ry=y+28+i*52;
            var job=Runs[i];
            bool active=state.RunIndex==i,paid=state.RunPaid(i);
            int site=active?state.NextNeighbor:job.start;
            Slab(sx,ry,sw,46,active?"ffffff":cPaper,16,3,active?5:3);
            Round(sx+10,ry+8,7,30,paid?"c9bfae":active?cLeaf:cSun,4);
            D(sx+28,ry-1,190,28,job.title,17,paid?cMuted:cLine);
            D(sx+sw-236,ry-1,72,28,paid?"Paid":Cash(job.fee),17,paid?cMuted:cLeafDk,2);
            B(sx+28,ry+23,sw-190,20,Fit(active?TipLabel(i).Replace("   /   ","  ·  "):job.Route.Replace("   /   "," → ")+(paid?"":"  ·  +"+Cash(job.tip)+" tip"),12,sw-190,true),12,active?cBerry:cMuted);
            if(!paid&&(active||state.RunNow==0)){
                if(ToonBtn(sx+sw-152,ry+6,140,30,(active?"Next: ":"Find ")+NeighborNames[site],active?cLeaf:cSun,14))TrackNeighbor(site);
            }else Note(sx+sw-152,ry+12,140,paid?"back tomorrow":"one at a time",12,cMuted,-2,2);
        }
        float oy=y+28+Runs.Length*52+2;
        Slab(sx,oy,sw,108,cPaper,16,3,3);
        Round(sx+12,oy+12,84,84,cLine,13);Round(sx+15,oy+15,78,78,cTile,10);Icon(sx+18,oy+18,72,state.job);
        B(sx+110,oy+8,sw-124,22,Names.Pawn+" special order  ·  "+state.requests+" filled",13,cMuted);
        D(sx+110,oy+28,sw-240,32,Title(new Find{kind=state.job}),21);
        D(sx+sw-140,oy+28,126,32,Cash(state.Reward),22,cLeafDk,2);
        var order=state.finds.Where(o=>o.kind==state.job).OrderByDescending(o=>o.bag||o.cargo).ThenBy(o=>Distance(o.pos)).FirstOrDefault();
        if(order==null)Note(sx+110,oy+66,260,"no leads today",14,cMuted,-2);
        else if(order.bag||order.cargo)Note(sx+110,oy+66,300,order.bag?"already in your bag!":"in the truck. park at pawn",14,cLeafDk,-2);
        else{
            string spot=order.source>0?BinNames[order.source-1]:"Dropped gear";
            if(ToonBtn(sx+110,oy+62,200,34,"Lead: "+spot,cSun,14))Track(spot,order.pos);
        }
        if(ToonBtn(sx+sw-140,oy+62,124,34,"Mark shop",cCream,14))Track(Names.Pawn,Pawn);
    }
    int jobSaid=-1;
    void NeighborDialog(){
        int site=selected;
        bool running=state.RunNow>0;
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
        // They greet you as themselves, then get to the job. The job line changes when a leg is finished.
        bool fresh=talkFrame!=openedFrame&&!keepTalk;
        Meet(700+site);
        int now=site*1000+index*100+leg*10+(paid?2:running?1:0);
        if(fresh||now!=jobSaid){
            jobSaid=now;
            string news=paid?"That's it for today. Come back tomorrow and there'll be more to carry."
                :!right?NeighborNames[stop]+(running?" is waiting for you. I'll mark the spot.":" could use a hand with a delivery. Want directions?")
                :leg==0?job.offer:leg==1?job.pickup:job.delivery;
            if(!fresh||!brought)Speak(fresh&&quote.Length+news.Length<250?quote+" "+news:news);
        }
        Dialogue(who.name,Borough.Area(NeighborSites[site])+"  ·  "+(running?"Crew delivery":who.role),quote);
        InfoCard(running?"CURRENT JOB":"JOB OFFER",cSky);
        float ox=884,oy=InfoTop();
        Round(ox+22,oy+24,92,92,cLine,15);JobPicture(ox+25,oy+27,86,JobKey(index,leg));
        D(ox+130,oy+20,220,36,job.title,26,paid?cMuted:cLine);
        D(ox+330,oy+20,124,36,paid?"Paid":Cash(job.fee),28,paid?cMuted:cLeafDk,2);
        B(ox+130,oy+56,320,22,job.Route.Replace("   /   "," → "),15,cMuted);
        string legText=paid?"Back tomorrow":running?"Stop "+(leg+1)+" of 3  ·  "+NeighborNames[stop]:"3 stops  ·  tip timer starts on accept";
        B(ox+130,oy+80,320,22,legText,14,"4a4050");
        if(!paid)Note(ox+24,oy+130,420,park?"park the pickup within 25 m":TipLabel(index).Replace("   /   ","  ·  "),16,park?cBerry:cLeafDk,-2);
        if(!paid&&running&&state.TipLeft>0)Meter(ox+24,oy+164,428,12,state.TipLeft/job.hours,cSun);
        if(chatMode==1){if(TalkChoices("About that job")){chatMode=0;jobSaid=-1;}return;}
        if(!paid){
            string label=park?"Find pickup":!right?"Find "+NeighborNames[stop]:leg==0?"Take the job":leg==1?(needsTruck?"Load stage amp":"Collect "+job.parcel.ToLower()):"Deliver";
            string pay=right&&!park&&leg==2?Cash(job.fee+(state.TipLeft>0?job.tip:0)):right&&!park&&leg==0?Cash(job.fee):"";
            if(Choice(label,pay,true,KeyCode.E)){
                if(park)Track("Pickup",state.truck);
                else if(!right)TrackNeighbor(stop);
                else {
                    Request("errand",index*3+leg);
                    pendingLeg=leg;waitForCrew=Time.unscaledTime+2;
                    if(leg<2)TrackNeighbor(job.Stop(leg+1));
                    else {if(markerName.StartsWith("Meet "))markerName="";Farewell();}
                }
            }
        }
        if(Choice("Talk to "+who.name,FavourTag())){chatMode=1;if(FavourTag()=="")Speak(Next("talk"));reacting=FavourTag()=="";}
        if(Choice("Open the Work app"))ScreenPage("jobs");
        if(Choice("See you"))Farewell();
    }
    void NeighborChecks(){
        var s=TownState.Fresh();
        int initial=s.wallet;
        Must(s.LeadFor(0)==(Lead.Offer,0)&&s.LeadFor(4)==(Lead.Offer,1)&&s.LeadFor(1)==(Lead.Offer,3)&&s.LeadFor(-1).kind==Lead.Quiet,"contacts know who has a run to offer");
        s.Act("errand",0,NeighborSites[0]+Vector3.right*10,Vector3.zero);
        Must(s.activeRun==0,"reject remote errand");
        void At(int id,int stop)=>s.Act("errand",id,NeighborSites[stop],Vector3.zero);
        At(0,0);At(2,3);At(3,4);
        Must(s.NextNeighbor==1&&s.wallet==initial,"shared errand has ordered stops");
        Must(s.LeadFor(1)==(Lead.Waiting,0)&&s.LeadFor(0).kind==Lead.Underway&&s.LeadFor(4).kind==Lead.Queued,"contacts follow the active run");
        At(1,1);
        s=JsonUtility.FromJson<TownState>(JsonUtility.ToJson(s));
        Must(s.NextNeighbor==3&&s.TipLeft>0,"errand survives save");
        At(2,3);At(2,3);At(0,0);
        Must(s.activeRun==0&&s.runsDelivered==1&&s.wallet==initial+205,"one lunch payout with tip");
        Must(s.LeadFor(0).kind==Lead.Done&&s.LeadFor(5).kind==Lead.Offer,"contacts drop paid runs");
        At(3,4);s.truck=NeighborSites[2]+Vector3.right*40;At(4,2);
        Must(!s.AmpOnRoof&&s.NextNeighbor==2,"no remote loading");
        s.truck=NeighborSites[2];At(4,2);
        Must(s.AmpOnRoof&&s.NextNeighbor==4,"stage amp loaded");
        s.Advance(HourLength*5);s.truck=NeighborSites[4];At(5,4);
        Must(!s.AmpOnRoof&&s.wallet==initial+475,"late delivery still pays base");
        At(6,5);At(7,1);At(8,0);
        Must(s.runsDelivered==3&&s.wallet==initial+620,"all three deliveries");
        s.Advance(HourLength*11);At(0,0);
        Must(s.day==2&&s.NextNeighbor==1,"errands refresh at midnight");
        s=TownState.Fresh();initial=s.wallet;
        for(int run=TownState.FirstRuns;run<Runs.Length;run++){
            At(run*3,Runs[run].start);
            Must(s.activeRun==0&&s.RunIndex==run&&s.NextNeighbor==Runs[run].via,"later runs stay out of the old save field / "+Runs[run].title);
            s=JsonUtility.FromJson<TownState>(JsonUtility.ToJson(s));
            At(run*3+1,Runs[run].via);At(run*3+2,Runs[run].end);At(run*3+2,Runs[run].end);
        }
        Must(s.RunNow==0&&s.runsDelivered==3&&s.wallet==initial+140+45+120+40+135+45,"three more deliveries pay once each");
    }
}