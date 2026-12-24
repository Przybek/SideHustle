using System.Collections;
using System.Linq;
using UnityEngine;
using static TownState;
using static Scenery;
using static UnityEngine.Mathf;

// --only=trade. The jobs added in 0.10: pictures for the paper and breakdowns at the kerb.
public partial class Harbor {
    IEnumerator TradeChecks(){
        CoreStage();calm=true;yield return null;
        yield return SceneChecks();
        yield return CallChecks();
        yield return AuctionChecks();
    }
    // The subjects from Gazette.cs. Everything about the camera itself is in PhotoChecks.cs.
    IEnumerator SceneChecks(){
        var old=(state.day,state.hour,state.wallet);string worst="";
        IEnumerator Try(int job,Vector3 from,System.Func<Vector3> look,string shot=null){
            state.day=PhotoDayFor(job);state.photoDay=0;
            Teleport(from);Face(look());yield return null;Face(look());PhotoRaise();Physics.SyncTransforms();
            var v=PhotoCheck(job);
            if(v.stars<1||!PhotoScenePlausible(job,v.at))worst+=" "+PhotoList[job].title+"="+v.stars+"/"+v.why;
            if(shot!=null){photoLive=v;yield return Shot(shot);}
            PhotoLower();
        }
        state.hour=12;LightWorld();
        yield return Try(12,V(34,.11f,-26),()=>V(Bass.x,8.4f,Bass.z),"photo_bass");
        Teleport(V(Pawn.x,.11f,-8));Face(V(Pawn.x,2.9f,10.4f));Physics.SyncTransforms();var noon=PhotoCheck(15);Must(noon.stars==0&&noon.why==PhotoMiss.Hour,"photo / the pawn shop at noon is not after closing time ("+noon.why+")");
        state.hour=22;LightWorld();yield return Try(15,V(Pawn.x,.11f,-8),()=>V(Pawn.x,2.9f,10.4f),"photo_pawn");
        state.hour=12;LightWorld();
        var alarm=city.still.Where(c=>c.touchy&&Region.Core(c.home.x,c.home.z)).OrderBy(c=>c.home.sqrMagnitude).First();alarm.alarm=Time.time+60;
        yield return Try(16,alarm.home-alarm.t.right*5,()=>alarm.home+Vector3.up*.7f);alarm.alarm=0;
        var bear=Hatch(Bear,V(40,0,96));bear.pace=0;
        Vector3 near=V(44,.11f,90);
        for(int k=0;k<36;k++){var spot=Region.OnLand(near+Quaternion.Euler(0,k*10,0)*V(0,0,7.5f));if(!Physics.SphereCast(near+Vector3.up*1.5f,.4f,(spot+Vector3.up*.9f-near-Vector3.up*1.5f).normalized,out _,7.6f,Solid,QueryTriggerInteraction.Ignore)){bear.at=bear.goal=spot;break;}}
        bear.yaw=Quaternion.LookRotation(near-bear.at).eulerAngles.y;bear.rig.t.SetPositionAndRotation(bear.at,Quaternion.Euler(0,bear.yaw,0));
        yield return Try(21,near,()=>bear.at+Vector3.up*.8f,"photo_bear");
        Must(worst=="","photo / staged subjects are recognised"+(worst==""?"":", not"+worst));
        // Taking it, the front page, and a friend standing next to the bear for the money.
        state.wallet=0;state.photoDay=0;state.frontPay=0;state.frontPage="";int slot=PhotoSlot(state.day,21);Face(bear.at+Vector3.up*.8f);PhotoRaise();yield return Beats(.4f);
        Face(bear.at+Vector3.up*.8f);PhotoSnap();yield return Beats(1.7f);yield return Shot("photo_print");
        int stars=state.PhotoBest(slot),paid=state.wallet;
        Must(photoPrint&&stars>0&&paid==PhotoPay(21,stars)&&state.frontPage==Headlines[21]&&album.Count>0,"photo / the bear pays $"+paid+" and makes the front page");
        PhotoSnap();Must(state.wallet-paid==PhotoPay(21,state.PhotoBest(slot))-paid,"photo / only a better one pays again");PhotoLower();
        state.photoDay=0;state.wallet=0;ApplyAction("photo-shot",PhotoShotId(state.day,21,2),near,bear.at,0,3);int alone=state.wallet;
        var pal=city.Cast(bear.at+V(1.2f,0,0),0,global::Look.Crew(1));dolls[7]=pal;state.photoDay=0;state.wallet=0;
        ApplyAction("photo-shot",PhotoShotId(state.day,21,2),near,bear.at,0,3);int both=state.wallet;dolls.Remove(7);Destroy(pal.gameObject);
        Must(alone==PhotoPay(21,2)&&both>alone*1.2f&&both<alone*1.3f,"photo / a friend next to the bear is worth extra, $"+alone+" or $"+both);
        Destroy(bear.rig.t.gameObject);beasts.Remove(bear);
        workTab=3;ScreenPage("jobs");yield return new WaitForSecondsRealtime(.9f);notice="";yield return Shot("photo_app");ScreenPage("");workTab=0;
        Must(cam.fieldOfView==fov,"photo / the view goes back to normal");
        state.day=old.day;state.hour=old.hour;state.wallet=old.wallet;LightWorld();
    }
    IEnumerator CallChecks(){
        CoreStage();state.wallet=0;state.parts=3;
        string bad="";
        foreach(int spot in new[]{1,2,3,4,5,6}){
            var k=Kerb(spot);string cars="",people="";
            for(float d=-4;d<=4;d+=.5f){
                if(Empty(k.at+V(d,0,0),V(1,.6f,2.5f),k.yaw))cars+=" "+d;
                var o=k.owner+V(d,0,0);if(!Physics.CheckCapsule(o+Vector3.up*.45f,o+Vector3.up*1.5f,.34f,Solid,QueryTriggerInteraction.Ignore))people+=" "+d;
            }
            Debug.Log("KERB "+spot+" car"+cars+" | owner"+people);
            if(!Empty(k.at,V(1,.6f,2.5f),k.yaw))bad+=" "+Addresses[spot].name+" kerb";
            if(Physics.CheckCapsule(k.owner+Vector3.up*.45f,k.owner+Vector3.up*1.5f,.22f,Solid,QueryTriggerInteraction.Ignore))bad+=" "+Addresses[spot].name+" pavement";
        }
        Must(bad=="","call / room for a breakdown at six addresses"+bad);
        // Fixed on the spot
        state.Breakdown(1);var w=state.CallCar;Must(w!=null&&w.state==3&&state.callPay>=70,"call / "+Stranded[state.callWho].name+" is stuck, a tow pays $"+state.callPay);
        Teleport(w.pos+V(0,.11f,5.4f));yield return Beats(.4f);Must(city.Customer(StrandedSpot)!=null,"call / the owner waits on the pavement");
        Teleport(w.pos+V(-2.2f,.11f,-3.8f));Face(w.pos+V(1.4f,.9f,0));yield return Beats(.3f);yield return Shot("call_stuck");
        selected=w.id;ScreenPage("wreck");yield return Beats(.3f);yield return Shot("call_page");ScreenPage("");
        Request("wreck-sell",w.id);Request("mend",w.id*10);Must(state.wallet==0&&state.wrecks.Contains(w)&&state.parts==3,"call / somebody else's car cannot be sold");
        int due=state.FixDue;Request("call-fix",w.id,V(0,0,0));Must(state.wallet==due&&state.call==0&&state.parts==2,"call / fixed on the spot for $"+due);
        yield return Beats(1.7f);yield return Shot("call_leaves");yield return Beats(6);
        Must(city.Customer(StrandedSpot)==null&&city.WreckView(w.id)==null,"call / they drove off");
        // Botched, then towed, with one bump too many
        state.Breakdown(4);w=state.CallCar;state.wallet=0;Teleport(w.pos+V(-1.2f,.11f,3));Request("call-fix",w.id,V(3,0,0));
        Must(state.wallet==0&&state.callBotched&&state.call==w.id,"call / three misses and it needs a tow");
        var ahead=Quaternion.Euler(0,w.facing,0)*Vector3.forward;
        state.truck=w.pos+ahead*5.8f;state.heading=w.facing+180;SettleTruck();PoseTruck();speed=slide=0;yield return Beats(.2f);
        Request("hitch",w.id);Must(w.state==2,"call / hitched");yield return Beats(1.2f);
        Vector3 q=city.pickup.position;Teleport(q+Heading*V(3.6f,.11f,4));Face(w.pos+Vector3.up*1.2f);yield return Beats(.4f);yield return Shot("call_roof");
        var owner=city.Customer(StrandedSpot);
        Must(owner&&owner.Pelvis.y>w.pos.y+1.2f&&(owner.Pelvis-w.pos).magnitude<3,$"call / the owner sits on the roof, {owner.Pelvis.y-w.pos.y:F1} m up");
        Share(new Packet{op="truck",text="land",angle=3,point=state.truck});Must(state.callDents==1&&state.callRides,"call / a hard landing costs 8%");
        Share(new Packet{op="truck",text="crash",angle=8,point=state.truck,actor=Heading*Vector3.forward});Must(!state.callRides&&owner.Down&&state.callDents==2,"call / a crash throws the owner off");
        yield return Beats(.35f);yield return Shot("call_off");
        int half=state.CallDue;Must(half<state.callPay*.5f,"call / half pay without the owner, $"+half);
        yield return Until(()=>state.callRides,9);Must(state.callRides,"call / the owner climbs back on");
        // Delivered
        w.pos=Desks[11]+V(6,0,-15.2f);state.truck=w.pos+V(-5.9f,0,0);state.heading=90;SettleTruck();PoseTruck();yield return Beats(.4f);
        Teleport(w.pos+V(0,.11f,2.6f));Face(w.pos+Vector3.up);due=state.CallDue;selected=w.id;ScreenPage("wreck");yield return Beats(.2f);yield return Shot("call_deliver");ScreenPage("");
        Request("unhitch",w.id);Must(state.wallet==due&&state.call==0&&state.callsDone==2,"call / delivered for $"+due);yield return Beats(1.2f);yield return Shot("call_done");
        // Nobody comes: it sorts itself out. And it survives a save.
        state.Breakdown(2);var copy=JsonUtility.FromJson<TownState>(JsonUtility.ToJson(state));copy.EnsureStreet();Must(copy.CallCar!=null&&copy.callPay==state.callPay,"call / a breakdown survives a save");
        workTab=4;ScreenPage("jobs");yield return new WaitForSecondsRealtime(.4f);yield return Shot("call_app");ScreenPage("");
        for(int i=0;i<CallHours+2&&state.call!=0;i++)state.Advance(HourLength);
        Must(state.wrecks.Count(x=>x.state==3)<=1,"call / forgotten breakdowns clear themselves");
    }
    IEnumerator AuctionChecks(){
        CoreStage();state.wallet=5000;state.hour=11;LightWorld();
        // A thousand units: bidding until everybody else drops out has to be a coin toss, not a business.
        var lots=Enumerable.Range(1,400).SelectMany(d=>Enumerable.Range(0,3).Select(i=>(v:UnitOf(d,i).value,top:Enumerable.Range(0,3).Max(r=>RivalLimit(d,i,r)),harvey:RivalLimit(d,i,2)))).ToArray();
        float blind=(float)lots.Average(l=>l.v-l.top-10),wise=(float)lots.Average(l=>l.harvey+10>=l.top?l.v-l.top-10:0);
        Must(lots.Min(l=>l.v)>=40&&lots.Max(l=>l.v)<=2400&&blind<60&&wise>10,$"auction / units worth ${lots.Min(l=>l.v)} to ${lots.Max(l=>l.v)}, average ${lots.Average(l=>l.v):F0}; winning everything earns ${blind:F0} a unit, watching Harvey earns ${wise:F0}, {lots.Count(l=>l.top>l.v)*100/lots.Length}% are traps");
        string bad="";for(int i=0;i<8;i++)if(!Empty(LotSpot(i),V(i<6?.4f:.85f,.4f,.4f)))bad+=" "+i;
        Must(bad=="","auction / room on the pavement for eight things"+bad);
        state.day=Enumerable.Range(2,300).First(d=>UnitOf(d,1).heavies.Length>0&&UnitOf(d,1).kinds.Length>=4);
        Teleport(Desks[6]+V(0,.11f,-1.9f));ScreenPage("auction");yield return Beats(.6f);yield return Shot("auction_lots");
        LotOpen(1);lotSeenAt=Time.time;Vector2 at=new Vector2(500,380);
        torch=at;yield return Beats(.5f);torch=new Vector2(620,420);yield return Shot("auction_peek");
        StartBids();yield return Beats(2.2f);yield return Shot("auction_bids");
        float began=Time.time;int bids=0;bool shot=false;
        yield return Until(()=>{
            if(lotPhase!=2)return true;
            if(lotLeader!=3&&lotLeader>=0&&Time.time-lotCallAt>.9f){MyBid(bids==1?BidStep*2:0);bids++;}
            return false;
        },70,()=>{if(!shot&&lotPhase==2&&rivals.Any(r=>!r.gone&&Nerves(r)>.8f)){shot=true;}});
        yield return Beats(.4f);yield return Shot("auction_won");
        var u=UnitOf(state.day,1);
        Must(lotLeader==3&&state.LotGone(1)&&state.wallet==5000-lotPrice,$"auction / won after {bids} bids in {Time.time-began:F0} s for ${lotPrice}, worth ${u.value}");
        Must(state.finds.Count(f=>Enumerable.Range(0,6).Any(i=>(f.pos-LotSpot(i)).sqrMagnitude<.3f))>=u.kinds.Length&&state.heavy.Count(h=>(h.pos-Desks[6]).sqrMagnitude<200)>=u.heavies.Length,"auction / the unit is on the pavement");
        lotPhase=0;ScreenPage("");Teleport(Desks[6]+V(-1.5f,.11f,-15));Face(Desks[6]+V(0,.6f,-9));yield return Beats(.6f);yield return Shot("auction_loot");
        int cash=state.wallet;Request("lot-take",1,V(4000,0,0));Must(state.wallet==cash,"auction / the same unit sells once");
        Teleport(Desks[6]+V(0,.11f,-1.9f));Request("lot-take",0,V(1,0,0));Must(state.wallet==cash&&!state.LotGone(0),"auction / no buying for a dollar");
        // Watching without a bid
        ScreenPage("auction");LotOpen(0);StartBids();began=Time.time;yield return Until(()=>lotPhase!=2,60);yield return Beats(.4f);yield return Shot("auction_lost");
        Must(lotPhase==3&&lotLeader!=3&&state.LotGone(0)&&state.wallet==cash,$"auction / somebody else takes it after {Time.time-began:F0} s, ${lotPrice}");lotPhase=0;ScreenPage("");
        // Big things sell off the truck
        var safe=state.SpawnHeavy(2,state.Tail,0);safe.cargo=true;state.truck=Pawn+V(0,0,-8);state.heading=90;SettleTruck();PoseTruck();Teleport(Pawn+V(0,.11f,-2));
        cash=state.wallet;int bulk=BulkValue(safe);state.Act("sellbed",0,Pawn,Vector3.zero);Must(state.wallet==cash+bulk&&!state.heavy.Contains(safe),"auction / the pawn shop takes a safe off the truck for $"+bulk);
    }
}
