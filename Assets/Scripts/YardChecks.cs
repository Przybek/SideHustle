using System.Collections;
using System.Linq;
using UnityEngine;
using static Scenery;
using static TownState;

public partial class Harbor {
    IEnumerator YardChecks(){
        var old=state;
        var back=pos;var pose=(yaw,pitch,holstered,held,markerName,marker);
        state=Fresh();state.yardSeed=7289;state.yardDay=0;
        state.EnsureYardSales();
        SyncProps(false);notice="";
        void Face(Vector3 from,Vector3 to){
            Teleport(from-Vector3.up*.12f);
            var view=Quaternion.LookRotation(to-(pos+Vector3.up*1.59f)).eulerAngles;
            yaw=view.y;pitch=Mathf.DeltaAngle(0,view.x);
            Look();Physics.SyncTransforms();Aim();
        }
        Must(state.yardOffers.Length==9&&state.yardOffers[0].Available(9)&&!state.yardOffers[3].Available(9),"yard / restore a v3 town without offers");
        var f=state.yardOffers[0];
        Face(Spawn,Flyers[0]+Vector3.up);Request("yardsale",f.ticket);
        Must(!f.sold&&state.wallet==200,"yard / no remote purchase");
        Face(Flyers[0]+V(-1.3f,0,-1.3f),Flyers[0]+Vector3.up);
        Must(action=="sale-pin","yard / sign reachable from moving van");
        Interact();Must(markerName==YardNames[0],"yard / flyer tracks stall");
        markerName="";notice="";
        for(int site=0;site<YardSites.Length;site++){
            state.hour=YardOpen(site)+1;UpdateSales(true);
            Face(YardSpot(site,V(-.87f,0,-5.45f)),YardSpot(site,V(0,1.56f,.2f)));
            prompt=null;yield return new WaitForSecondsRealtime(.32f);yield return Shot("yard"+site);
            for(int i=0;i<3;i++){
                var from=YardSpot(site,V((i-1)*1.17f,0,-3.1f));
                Face(from,YardProduct(site,i));
                for(int j=0;j<14;j++)body.Move(YardFacing(site)*V(0,-.045f,.095f));
                Look();Aim();
                Must(action=="sale-item"&&target==state.yardOffers[site*3+i].ticket&&
                    Vector3.Distance(from,pos)>1.1f,"yard / walk up and target "+site+"-"+i);
            }
        }
        state.hour=9;UpdateSales(true);
        var origin=YardSpot(0,V(-1.17f,0,-1.66f));
        Face(origin,YardProduct(0,0));Interact();UpdateSales();
        Must(viewingOffer==f.ticket&&state.wallet==200&&!f.sold,"yard / free inspection before spending");
        yield return Shot("deal");
        Interact();
        Must(f.sold&&state.wallet==165&&state.BagCount==1&&state.finds.Last().wear==f.wear,"yard / pay once for inspected radio");
        Request("yardsale",f.ticket);
        Must(state.wallet==165&&state.BagCount==1,"yard / reject duplicate");
        var copy=JsonUtility.FromJson<TownState>(JsonUtility.ToJson(state));copy.EnsureYardSales();
        Must(copy.yardOffers[0].sold&&copy.yardOffers[1].ask==state.yardOffers[1].ask,"yard / save preserves prices and receipt");
        var rival=state.yardOffers.First(o=>o.Site==0&&o.rivalAt<24);
        state.hour=rival.rivalAt;state.PayYardSale(rival.ticket);
        Must(!rival.Available(state.hour)&&state.wallet==165,"yard / rival beats late buyer");
        var last=state.yardOffers.First(o=>o.Site==0&&o.Available(14));
        state.hour=14;state.wallet=0;
        state.PayYardSale(last.ticket);
        Must(last.Price(14)<last.ask&&!last.sold&&state.BagCount==1,"yard / markdown but insufficient funds");
        state.wallet=500;
        state.hour=15;state.PayYardSale(last.ticket);
        Must(!last.sold&&state.wallet==500,"yard / shutters close on time");
        state.hour=14;state.PayYardSale(last.ticket);
        Must(last.sold&&state.wallet==500-last.Price(14),"yard / pay last hour discount");
        state.hour=23.99f;state.Advance(1);
        Must(state.day==2&&state.YardTicket(f.ticket)==null&&state.yardOffers.All(o=>!o.sold)&&state.BagCount==2,"yard / restock without stale tickets or lost purchases");
        state=old;viewingOffer=-1;notice="";
        (yaw,pitch,holstered,_,markerName,marker)=pose;
        Teleport(back-Vector3.up*.12f);SyncProps(false);HoldItem(pose.held);Look();Aim();
        yield return null;
    }
}
