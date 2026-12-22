using UnityEngine;
using static Scenery;
using static TownState;
using static Goods;

public partial class Harbor {
    int viewingOffer=-1;
    float inspectUntil;
    void UpdateSales(bool snap=false){
        if(viewingOffer>=0&&(Time.time>inspectUntil||page!=""||Driving||
            state.YardTicket(viewingOffer)?.Available(state.hour)!=true))
            viewingOffer=-1;
        city.RefreshSales(state,pos,viewingOffer,snap);
    }
    bool NearSale(int site,Vector3 actor){
        Vector3 p=Quaternion.Inverse(YardFacing(site))*(actor-YardSites[site]);
        return Mathf.Abs(p.x)<2.64f&&p.z>=-3.18f&&p.z<-.4f&&Mathf.Abs(p.y)<1.86f;
    }
    bool SaleVisible(YardOffer f,Vector3 from){
        var to=YardProduct(f.Site,f.Slot);
        return (to-from).sqrMagnitude<12.5f&&
            !Physics.Linecast(from,to,Solid,QueryTriggerInteraction.Ignore);
    }
    string BuyYardItem(int ticket,Vector3 actor,int who){
        var offer=state.YardTicket(ticket);
        if(offer==null||!offer.Available(state.hour))return "That deal is over";
        if(Seated(who)||!NearSale(offer.Site,actor)||!SaleVisible(offer,actor+Vector3.up*1.59f))
            return "Step up to the sale table";
        return state.PayYardSale(ticket);
    }
    bool AimForSale(){
        Vector3 eye=cam.transform.position,look=cam.transform.forward;
        for(int site=0;site<YardSites.Length;site++){
            var sign=Flyers[site]+Vector3.up*1.08f;
            if((pos-Flyers[site]).sqrMagnitude<8.5f&&Vector3.Dot(look,(sign-eye).normalized)>.78f){
                target=site;action="sale-pin";prompt="Track "+YardNames[site];
                aimLabel=(site==0?"Old Town":site==1?"Oak Heights":Names.East)+"    "+YardHours(site)+"    /    Last hour 30% off";return true;
            }
            if(!NearSale(site,pos))continue;
            var here=YardSpot(site,Vector3.up*1.14f);
            if(Vector3.Dot(look,(here-eye).normalized)<.33f)continue;
            if(state.hour<YardOpen(site)||state.hour>=YardClose(site)){
                action="sale-other";target=(site+1)%YardSites.Length;prompt="Closed   /   Track "+YardNames[target];
                aimLabel="Open daily   "+YardHours(site);return true;
            }
            float best=-1;
            YardOffer f=null;
            for(int i=0;i<3;i++){
                var lot=state.yardOffers[site*3+i];
                var delta=YardProduct(site,i)-eye;
                float alignment=Vector3.Dot(look,delta.normalized);
                if(alignment<best)continue;
                best=alignment;f=lot;
            }
            if(f==null||best<.81f||!SaleVisible(f,eye))continue;
            if(!f.Available(state.hour)){
                action="sale-other";target=(site+1)%YardSites.Length;prompt="Sold   /   Track "+YardNames[target];
                aimLabel=f.sold?"Your crew bought this one":"Someone got here first";return true;
            }
            int cost=f.Price(state.hour);
            bool buying=viewingOffer==f.ticket&&Time.time<inspectUntil;
            action="sale-item";target=f.ticket;
            prompt=(buying?"Buy   ":"Check   ")+f.Name+"   "+Cash(cost);
            aimLabel=buying?f.Clue+"    /    T  Bargain":cost<f.ask?"Last call   /   Was "+Cash(f.ask):
                (f.rivalAt-state.hour)*TownState.HourLength<20?"Someone else is interested":YardNames[site]+"    /    Inspect for free";
            return true;
        }
        if(viewingOffer>=0)viewingOffer=-1;
        return false;
    }
    bool InteractSale(){
        if(action=="sale-pin"||action=="sale-other"){
            Track(YardNames[target],YardSpot(target,Vector3.back*1.75f));
            Toast(YardNames[target]+"   /   "+YardHours(target));
            return true;
        }
        if(action!="sale-item")return false;
        if(viewingOffer==target&&Time.time<inspectUntil){
            viewingOffer=-1;
            Request("yardsale",target);
        }else{
            viewingOffer=target;
            inspectUntil=Time.time+7;
            PlayUi("paper",.6f);
        }
        Aim();return true;
    }
}
