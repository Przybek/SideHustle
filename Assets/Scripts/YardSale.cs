using System;
using UnityEngine;
using static Scenery;
using static UnityEngine.Mathf;

// Sale stock deliberately lives outside the find list. A marked-down lot
// isn't free loot, an order lead or an asset until the seller takes payment.
[Serializable] public sealed class YardOffer {
    public int ticket,kind,wear,ask,grade;
    public bool sold;
    public float rivalAt;
    public int Site=>(ticket%10)/3;
    public int Slot=>ticket%10%3;
    public string Name=>Goods.list[kind].name;
    public int Price(float hour)=>hour>=TownState.YardClose(Site)-1?Max(5,RoundToInt(ask*.7f)):ask;
    public bool Available(float hour)=>!sold&&hour>=TownState.YardOpen(Site)&&hour<TownState.YardClose(Site)&&hour<rivalAt;
    public string Clue{
        get{
            if(kind==8)return grade>500?"Box and matching papers. Check at "+Names.Pawn+".":"Box only. The stamp looks shallow.";
            bool rough=wear<48,good=wear>=75;
            return Goods.list[kind].type switch {
                "amp" or "radio"=>rough?"Hum and a loose jack":good?"Clean signal. No hum.":"Scratchy volume knob",
                "guitar"=>rough?"Split heel, buzzing strings":good?"Straight neck. Stays in tune.":"Fret wear by the nut",
                "camera"=>rough?"Shutter sticks":good?"Clean glass. Shutter fires.":"Light scratches on lens",
                "drill"=>rough?"Chuck wobbles":good?"Full torque. Spare bit.":"Worn brushes",
                "tv"=>rough?"Screen rolls":good?"Crisp picture":"Faded colours",
                _=>rough?"Water stains on the base":good?"Original seals intact":"Scuffs along the edges"
            };
        }
    }
}

public partial class TownState {
    public static readonly string[] YardNames={"Rosa's Yard Sale","Cal's Garage Sale",Names.NightMarket};
    public static readonly Vector3[] YardSites={V(41,.11f,-35.4f),V(299,.11f,-30.45f),V(760,.11f,-32)};
    public static Quaternion YardFacing(int site)=>Quaternion.Euler(0,site==0?90:0,0);
    public static Vector3 YardSpot(int site,Vector3 local)=>YardSites[site]+YardFacing(site)*local;
    public static Vector3 YardProduct(int site,int slot)=>YardSpot(site,V((slot-1)*1.17f,1.095f,-.05f));
    public static int YardOpen(int site)=>site==0?8:site==1?12:15;
    public static int YardClose(int site)=>YardOpen(site)+7;
    public static string YardHours(int site)=>site==0?"8 AM - 3 PM":site==1?"Noon - 7 PM":"3 PM - 10 PM";
    public int yardSeed,yardDay;
    public YardOffer[] yardOffers;
    public void EnsureYardSales(){
        if(yardDay==day&&yardOffers?.Length==YardSites.Length*3&&Array.TrueForAll(yardOffers,o=>o!=null))return;
        if(yardSeed==0)yardSeed=UnityEngine.Random.Range(1,1000000000);
        // Keep one persistent daily roll. Reloading, sleeping and LAN joins
        // must never roll a different price or duplicate a purchased lot.
        var rng=new System.Random(unchecked(yardSeed+day*10831));
        var offers=new YardOffer[YardSites.Length*3];
        int[][] stock={new[]{0,12,9,1},new[]{7,10,3},new[]{2,14,16,5},
                        new[]{12,9,0,1},new[]{3,7,10,13},new[]{2,4,11,14,15},
                        new[]{12,10,7},new[]{3,4,13,16},new[]{2,5,11,15}};
        int watched=rng.Next(100)<17?(rng.Next(YardSites.Length)*3+2):-1;
        for(int i=0;i<offers.Length;i++){
            int kind=i==watched?8:stock[i][rng.Next(stock[i].Length)];
            if(day==1&&i==0)kind=0;
            int wear=rng.Next(24,97);
            if(day==1&&i==0)wear=rng.Next(59,89);
            // Music shops pay 2x. Some lots make a loss at Pine Street Pawn and
            // turn a profit only if the player knows a better destination.
            int percent=i%3==1?rng.Next(46,114):rng.Next(26,82);
            int ask=kind==8?rng.Next(155,341):Max(10,RoundToInt(Goods.list[kind].price*percent/500f)*5);
            if(i%3==0)ask=day==1&&i==0?35:Min(ask,65);
            offers[i]=new YardOffer{ticket=day*10+i,kind=kind,wear=wear,ask=ask,
                grade=kind==8?(rng.Next(100)<12?rng.Next(24,49)*100:35):0,rivalAt=24};
        }
        // One other buyer can beat you at each event. The remaining goods
        // are 30% off during the last hour, even when the owner is away.
        for(int site=0;site<YardSites.Length;site++){
            int choice=site*3+rng.Next(1,3);
            offers[choice].rivalAt=YardOpen(site)+rng.Next(7,12)*.5f;
        }
        yardOffers=offers;yardDay=day;
    }
    public YardOffer YardTicket(int ticket){
        if(yardDay!=day||yardOffers==null||ticket<0)return null;
        int i=ticket%10;
        if(i>=yardOffers.Length)return null;
        var offer=yardOffers[i];
        return offer!=null&&offer.ticket==ticket?offer:null;
    }
    public string PayYardSale(int ticket){
        var offer=YardTicket(ticket);
        if(offer==null||!offer.Available(hour))return "That deal is over";
        int price=offer.Price(hour);
        if(BagCount>=Capacity)return "Make room in your bag";
        if(!Pay(price,YardNames[offer.Site]))return "Need "+Goods.Cash(price)+" in cash";
        offer.sold=true;
        var item=new Find{id=++seq,kind=offer.kind,wear=offer.wear,grade=offer.grade,bag=true};
        finds.Add(item);
        string hint=offer.Slot==1?Names.Records+" buys music gear":"Packed   /   "+item.Name;
        return hint+"   /   -"+Goods.Cash(price);
    }
}
