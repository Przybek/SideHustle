using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static Goods;
using static TownState;
using static Scenery;
using static UnityEngine.Mathf;
using Random=UnityEngine.Random;

// Storage auctions at Dockside Freight. Three units a day whose owners stopped paying. A few seconds with a flashlight,
// then a bidding war against people who all have a tell. What you win lands on the pavement, and it is yours to carry.
public partial class TownState {
    public int lotDay,lotMask,lotsWon,lotBest;
    public sealed class Unit{public int[] kinds,wear,heavies;public int sheet,value;}
    public bool LotGone(int slot)=>lotDay==day&&(lotMask&(1<<slot))!=0;
    public bool AuctionOpen=>hour>=8&&hour<20;
    // The same three units for everybody, all day.
    public static Unit UnitOf(int day,int slot){
        int seed=day*131+slot*17+7;float luck=People.Mix(seed,1,1000)/1000f;
        // One in three is mostly junk, one in six is somebody's whole hobby.
        int n=luck<.33f?3:luck<.84f?4:6;
        var u=new Unit{kinds=new int[n],wear=new int[n]};
        int[] cheap={0,5,9,11,12,15,16},fine={2,3,4,6,7,10,13,14,17};
        for(int i=0;i<n;i++){
            bool good=People.Mix(seed,20+i,100)<(luck<.33f?16:luck<.84f?48:78);
            var from=good?fine:cheap;u.kinds[i]=from[People.Mix(seed,40+i,from.Length)];u.wear[i]=28+People.Mix(seed,60+i,68);
        }
        int h=People.Mix(seed,3,100);
        u.heavies=h<38?new int[0]:h<84?new[]{People.Mix(seed,4,5)}:new[]{People.Mix(seed,4,5),People.Mix(seed,5,5)};
        u.sheet=People.Mix(seed,6,n);                         // one thing in there is under a sheet
        for(int i=0;i<n;i++)u.value+=RoundToInt(Goods.list[u.kinds[i]].price*u.wear[i]/100f);
        foreach(int k in u.heavies)u.value+=RoundToInt(Heavies[k].value*.72f);
        return u;
    }
    // What each of the three rivals will pay at most. Dolores and Gil guess, and sometimes pay too much for junk.
    // Harvey is never wrong: as long as he keeps bidding, there is money left in the unit.
    public static int RivalLimit(int day,int slot,int rival){
        var u=UnitOf(day,slot);float off=People.Mix(day*131+slot*17+7,80+rival,1000)/1000f;
        return RoundToInt(u.value*Lerp(rival==0?.3f:rival==1?.26f:.62f,rival==0?1.12f:rival==1?1.38f:.84f,off)/10)*10;
    }
    public static int LotFloor(int day,int slot)=>Max(20,Enumerable.Range(0,3).Max(r=>RivalLimit(day,slot,r))*6/10);
    string TakeLot(int slot,int price,Vector3 a){
        if(slot<0||slot>2||!Near(a,Desks[6],5))return "Visit Dockside Freight";
        if(lotDay!=day){lotDay=day;lotMask=0;}
        if(LotGone(slot))return "That unit is gone";
        if(price<=0){lotMask|=1<<slot;return "";}
        if(price<LotFloor(day,slot))return "Nobody sells it for that";
        if(!Pay(price,"Storage unit "+(slot+1)))return "Need "+Cash(price);
        lotMask|=1<<slot;lotsWon++;
        var u=UnitOf(day,slot);lotBest=Max(lotBest,u.value-price);
        for(int i=0;i<u.kinds.Length;i++)finds.Add(new Find{id=++seq,kind=u.kinds[i],wear=u.wear[i],pos=LotSpot(i),facing=People.Mix(slot,i,360),positioned=true});
        for(int i=0;i<u.heavies.Length;i++)SpawnHeavy(u.heavies[i],LotSpot(6+i),i*14-7).hp=70+People.Mix(day,90+i,28);
        return "It's yours   /   Everything is on the pavement outside";
    }
    // A row along the front of the building, big things at the ends.
    public static Vector3 LotSpot(int i)=>Desks[6]+(i<6?new Vector3(i%3==0?-3f:i%3==1?-1.75f:1.95f,.11f,-7.15f-i/3*1.05f):new Vector3(i==6?-4.6f:4.5f,.11f,-7.7f));
    // Fridges, couches, safes, pianos and engines without a job. The pawn shop takes them off the truck.
    public static int BulkValue(Heavy h)=>RoundToInt(Heavies[h.kind].value*.8f*Lerp(.4f,1,h.hp/100f));
    public IEnumerable<Heavy> Bulk=>heavy.Where(h=>h.cargo&&h.job==0&&h.kind<Pallet);
    public int BedValue=>CargoValue+Bulk.Sum(BulkValue)+(CargoCount>=4?75:0);
}
public partial class Harbor {
    sealed class Bidder{public string name;public string[] warm,cold,win;public string outLine,skin,hair,shirt;public int limit,style;public float nextAt,saidUntil,hop;public string say="";public bool gone;}
    static readonly Bidder[] bidderCards={
        new(){name="Dolores",style=0,skin="e7b48f",hair="d9d5cc",shirt="b0573f",warm=new[]{"Mine.","I had a couch like that.","Keep going, sweetheart."},cold=new[]{"Hm. Well. Hm.","My pension is watching.","One more. Maybe."},outLine="My husband would have bought it.",win=new[]{"Come to mama."}},
        new(){name="Gil",style=1,skin="c98f68",hair="3a2b26",shirt="4a7a8c",warm=new[]{"Pocket change.","I can do this all day.","Easy."},cold=new[]{"Is it hot in here?","I'm fine. I'm fine.","That's... a number."},outLine="I left my wallet in the other pants.",win=new[]{"Oh no. I won."}},
        new(){name="Harvey",style=2,skin="8f5f45",hair="1d1a1f",shirt="d9a63a",warm=new[]{"...","Bid.","Yes."},cold=new[]{".....","Hrm.","Bid?"},outLine="No.",win=new[]{"Good."}}};
    int lotSlot=-1,lotPhase,lotPrice,lotLeader,lotCall,lotStares;float lotAt,lotSeenAt,lotCallAt;string lotSay="";Unit unit;
    readonly Bidder[] rivals=new Bidder[3];
    Vector2 torch;Texture2D beam;
    static readonly string[] CallWords={"Do I hear more?","Going once...","Going twice..."};
    void AuctionPage(){
        if(Distance(Desks[6])>6){ScreenPage("");return;}
        if(lotPhase==1){PeekPage();return;}
        if(lotPhase==2){BidPage();return;}
        if(lotPhase==3){LotResult();return;}
        Dialogue("Unit auction","Dockside Freight",state.AuctionOpen?"Three units, three people who stopped answering the phone. You get one look with a flashlight. Then we argue about money.":"Doors open at eight. The dead don't mind waiting.");
        InfoCard("TODAY'S UNITS",cOrange);
        float ox=884,oy=InfoTop();
        for(int i=0;i<3;i++){
            float x=ox+24+i*146;bool gone=state.LotGone(i);
            Slab(x,oy+22,134,122,gone?"b9b2a2":new[]{"b5674a","5f7f92","8a8a55"}[i],10,3,4);
            for(int k=1;k<6;k++)RectF(x+4,oy+22+k*20,126,3,"000000",.18f);
            D(x,oy+28,134,60,(i+1).ToString(),44,"ffffff",1);
            Round(x+30,oy+112,74,22,cLine,8);D(x+30,oy+112,74,22,gone?"SOLD":"LOCKED",13,gone?"b9b2a2":cSun,1);
        }
        B(ox+26,oy+154,424,26,"Winners carry everything home themselves. Bring the pickup.",14,cMuted,1);
        for(int i=0;i<3;i++)if(Choice("Look into unit "+(i+1),state.LotGone(i)?"gone":"opens at "+Cash(OpeningBid(i)),state.AuctionOpen&&!state.LotGone(i)&&state.wallet>=OpeningBid(i),i==0?KeyCode.E:KeyCode.None))LotOpen(i);
        if(Choice("Leave"))ScreenPage("");
    }
    int OpeningBid(int slot)=>Min(LotFloor(state.day,slot)/10*10,20+10*People.Mix(state.day*3+slot,12,4));
    void LotOpen(int slot){
        lotSlot=slot;lotPhase=1;lotSeenAt=Time.time;unit=UnitOf(state.day,slot);PlayUi("cardoor",.8f);
        if(beam==null){
            const int n=128;beam=new Texture2D(n,n,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp,name="Flashlight"};
            for(int y=0;y<n;y++)for(int x=0;x<n;x++){float r=new Vector2(x-63.5f,y-63.5f).magnitude/58;beam.SetPixel(x,y,new Color(.012f,.01f,.02f,SmoothStep(.12f,.985f,(r-.42f)/.58f)));}
            beam.Apply();
        }
    }
    const float PeekTime=7;
    void PeekPage(){
        Backdrop(.75f);
        const float x=290,y=96,w=860,h=520;float left=PeekTime-(Time.time-lotSeenAt);
        Slab(x-14,y-14,w+28,h+28,"6f7f74",12,4,9);
        // The unit: back wall, floor, whatever was left in it
        RectF(x,y,w,h,"6d6459");RectF(x,y+350,w,h-350,"4d463e");for(int i=1;i<9;i++)RectF(x+i*96,y,3,350,"000000",.16f);
        int slot=lotSlot;
        for(int i=0;i<unit.heavies.Length;i++){
            float s=236,px=x+60+i*470+People.Mix(state.day,slot+i,60),py=y+150;JobPicture(px,py,s,"heavy"+unit.heavies[i],false);
        }
        for(int i=0;i<unit.kinds.Length;i++){
            float s=128,px=x+40+(i*137+People.Mix(state.day*3+slot,i,34))%(w-170),py=y+(i%2==0?330:372)-People.Mix(state.day+slot,i+9,24);
            if(i==unit.sheet){
                // Somebody threw a sheet over this one. Could be anything.
                Round(px+4,py+18,s-8,s-22,"b9b4a8",44);RectF(px+4,py+66,s-8,s-70,"b9b4a8");for(int k=0;k<4;k++)Round(px+14+k*28,py+58,5,s-66,"9a958a",2);
            }else Icon(px,py,s,unit.kinds[i]);
        }
        // Dust, then the dark, then the hole the flashlight makes in it
        var m=Event.current.mousePosition;
        if(!testing)torch=Vector2.Lerp(torch,m,1-Exp(-Time.unscaledDeltaTime*9));
        const float R=470;float cx=Clamp(torch.x,x,x+w)+Sin(Time.time*2.3f)*5,cy=Clamp(torch.y,y,y+h)+Cos(Time.time*1.9f)*5;
        GUI.BeginGroup(new Rect(x,y,w,h));
        GUI.DrawTexture(new Rect(cx-x-R/2,cy-y-R/2,R,R),beam);
        var dark=new Color(.012f,.01f,.02f,.985f);var keep=GUI.color;GUI.color=dark;
        float gx=cx-x-R/2,gy=cy-y-R/2;
        GUI.DrawTexture(new Rect(0,0,w,Max(0,gy)),Texture2D.whiteTexture);GUI.DrawTexture(new Rect(0,gy+R,w,Max(0,h-gy-R)),Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(0,gy,Max(0,gx),R),Texture2D.whiteTexture);GUI.DrawTexture(new Rect(gx+R,gy,Max(0,w-gx-R),R),Texture2D.whiteTexture);
        GUI.color=keep;
        // The door comes down for the last second.
        float shut=Clamp01(1-left/.7f)*h;if(shut>0){GUI.color=C("6f7f74");GUI.DrawTexture(new Rect(0,0,w,shut),Texture2D.whiteTexture);GUI.color=C("55625a");for(int k=0;k<12;k++)GUI.DrawTexture(new Rect(0,shut-14-k*44,w,4),Texture2D.whiteTexture);GUI.color=keep;}
        GUI.EndGroup();
        Slab(560,640,320,56,cCream,18,3.5f,5);D(560,638,320,30,"Unit "+(slot+1),20,cLine,1);Meter(584,668,272,14,Clamp01(left/PeekTime),left<2?cBerry:cSun);
        Note(906,652,300,"look, don't touch",20,"ffffff",-3);
        if(ToonBtn(610,714,220,48,"Seen enough",cSun,20,KeyCode.E,"E")||left<=0)StartBids();
    }
    void StartBids(){
        lotPhase=2;lotPrice=OpeningBid(lotSlot);lotLeader=-1;lotCall=0;lotStares=0;lotAt=lotCallAt=Time.time;lotSay="Unit "+(lotSlot+1)+". "+Cash(lotPrice)+" to open. Who's brave?";
        for(int i=0;i<3;i++){
            var c=bidderCards[i];rivals[i]=new Bidder{name=c.name,style=c.style,skin=c.skin,hair=c.hair,shirt=c.shirt,warm=c.warm,cold=c.cold,win=c.win,outLine=c.outLine,limit=RivalLimit(state.day,lotSlot,i),nextAt=Time.time+1.2f+i*.8f+Random.value};
        }
        PlayUi("bell");
    }
    int BidStep=>lotPrice<100?10:lotPrice<300?20:lotPrice<700?40:75;
    // 0 relaxed, 1 at the limit.
    float Nerves(Bidder b)=>b.gone?1:Clamp01(1-(b.limit-lotPrice)/Max(40f,b.limit*.5f));
    void RivalTick(){
        float now=Time.time;
        for(int i=0;i<3;i++){
            var b=rivals[i];if(b.gone||lotLeader==i)continue;
            if(lotPrice+BidStep>b.limit){
                if(now>b.nextAt){b.gone=true;BidderSays(b,b.outLine,3);PlayUi("click",.6f);}
                continue;
            }
            if(now<b.nextAt)continue;
            // Nobody bids against two others at once. The rest wait their turn.
            lotPrice+=BidStep;lotLeader=i;lotCall=0;lotCallAt=now;b.hop=now;
            BidderSays(b,(Nerves(b)>.6f?b.cold:b.warm)[Random.Range(0,3)],1.9f);PlayUi("tick",.9f,.9f+i*.08f);
            for(int k=0;k<3;k++)if(k!=i)rivals[k].nextAt=Max(rivals[k].nextAt,now+Hesitate(rivals[k]));
        }
        float wait=lotCall==0?2.7f:1.5f;
        if(now-lotCallAt>wait){
            lotCallAt=now;lotCall++;
            if(lotCall>=3){LotSold();return;}
            lotSay=CallWords[lotCall]+(lotLeader<0?"":" "+Cash(lotPrice)+" to "+(lotLeader==3?"you":rivals[lotLeader].name)+".");PlayUi("tick",.7f,.7f);
        }
    }
    // Close to the limit they need longer to say yes. That is the tell.
    float Hesitate(Bidder b)=>(b.style==2?.9f:b.style==1?.5f:.7f)+Random.value*.8f+Nerves(b)*Nerves(b)*2.6f;
    void BidderSays(Bidder b,string line,float seconds){b.say=line;b.saidUntil=Time.time+seconds;}
    void MyBid(int extra){
        int next=lotPrice+(lotLeader<0?0:BidStep)+extra;
        if(lotLeader==3||next>state.wallet)return;
        lotPrice=next;lotLeader=3;lotCall=0;lotCallAt=Time.time;PlayUi("coin",.9f);shake=Max(shake,.12f);
        foreach(var b in rivals){
            if(b.gone)continue;
            // A big jump makes people think about their rent. It works twice, then they are used to you.
            if(extra>0&&lotStares<2)b.limit=RoundToInt(b.limit*(b.style==2?1:b.style==1?.86f:.92f));
            b.nextAt=Time.time+Hesitate(b)+(extra>0?.7f:0);
        }
        if(extra>0)lotStares++;
        lotSay=extra>0?Cash(lotPrice)+"! The new face has a mortgage to burn.":Cash(lotPrice)+" from the pickup driver.";
    }
    void LotSold(){
        lotPhase=3;lotAt=Time.time;openedAt=Time.unscaledTime;openedFrame=Time.frameCount;PlayUi("stamp",1);
        Request("lot-take",lotSlot,V(lotLeader==3?lotPrice:0,0,0));
        if(lotLeader==3)PlayUi("success",.7f);else if(lotLeader>=0)BidderSays(rivals[lotLeader],rivals[lotLeader].win[0],9);
    }
    void BidPage(){
        Backdrop(.62f);RivalTick();if(lotPhase!=2)return;
        BidRoom();
        int step=lotLeader<0?0:BidStep,jump=BidStep*2;bool mine=lotLeader==3;
        if(ToonBtn(420,690,290,58,mine?"You're leading":"Bid "+Cash(lotPrice+step),mine?"ddd2bf":cLeaf,24,KeyCode.E,"E",!mine&&lotPrice+step<=state.wallet))MyBid(0);
        if(ToonBtn(730,690,290,58,"Jump to "+Cash(lotPrice+step+jump),mine?"ddd2bf":cOrange,22,KeyCode.R,"R",!mine&&lotPrice+step+jump<=state.wallet))MyBid(jump);
        Note(1050,704,320,lotStares>=2?"they got used to it":rivals[2].gone?"Harvey is out. hm.":"a jump scares people",18,"ffffff",-3);
        D(120,704,280,34,"You have "+Cash(state.wallet),18,"ffffff");
    }
    void BidRoom(){
        // Auctioneer
        float w=Max(420,Wd(lotSay,24)+80);Slab(720-w/2,42,w,60,cCream,20,3.5f,5);D(720-w/2,40,w,60,lotSay,24,lotCall>0?cBerry:cLine,1);
        float pop=1+.12f*Clamp01(1-(Time.time-lotCallAt)*4);
        DOut(420,112,600,110,Cash(lotPrice),RoundToInt(84*pop),lotLeader==3?"a8e06a":"ffffff",1,4);
        for(int i=0;i<3;i++){float t=lotCall>i?1:lotCall==i?Clamp01((Time.time-lotCallAt)/(lotCall==0?2.7f:1.5f)):0;Round(618+i*72,226,60,12,cLine,6);Round(620+i*72,228,56*t,8,cBerry,4);}
        for(int i=0;i<3;i++){
            var b=rivals[i];float cx=330+i*390,hop=lotLeader==i?Abs(Sin(Clamp01((Time.time-b.hop)*2.2f)*PI))*26:0,nerve=Nerves(b),y=430-hop;
            bool on=lotLeader==i;float a=b.gone?.45f:1,sh=nerve>.7f&&!b.gone?Sin(Time.time*38+i)*2.2f:0;
            BidFace(b,cx+sh,y,nerve,on,a);
            float nw=Wd(b.name,19)+34;Slab(cx-nw/2,y+172,nw,36,b.gone?"b9b2a2":on?cSun:cCream,12,3,3);D(cx-nw/2,y+171,nw,36,b.name,19,cLine,1);
            if(b.gone)Note(cx-60,y+212,120,"out",20,"ffffff",-4,1);
            if(Time.time<b.saidUntil){float bw=Wd(b.say,17,roundFont)+34;Slab(cx-bw/2,y-158,bw,40,"ffffff",14,3,4);Txt(cx-bw/2,y-158,bw,40,b.say,17,cLine,roundFont,1,true);}
        }
    }
    // A face made of circles. Sweat, eyebrows and eyes tell how close they are to walking.
    void BidFace(Bidder b,float x,float y,float nerve,bool on,float a){
        Round(x-29,y+62,58,56,cLine,14,a);Round(x-24,y+62,48,56,Lift(b.skin,-.14f),12,a);
        Round(x-88,y+92,176,86,cLine,34,a);Round(x-83,y+97,166,81,b.shirt,30,a);Round(x-26,y+92,52,20,cLine,10,a);Round(x-21,y+88,42,19,Lift(b.skin,-.14f),9,a);
        Round(x-68,y-78,136,158,cLine,64,a);Round(x-63,y-73,126,148,b.skin,59,a);
        if(b.style==0){Round(x-74,y-98,148,62,cLine,31,a);Round(x-69,y-93,138,52,b.hair,26,a);for(int s=-1;s<=1;s+=2){Round(x+s*66-22,y-64,44,54,cLine,22,a);Round(x+s*66-17,y-59,34,44,b.hair,17,a);}}
        else if(b.style==1){Round(x-66,y-96,132,44,cLine,20,a);Round(x-61,y-91,122,34,b.hair,16,a);Round(x+10,y-112,56,38,cLine,18,a);Round(x+15,y-107,46,28,b.hair,14,a);}
        else{Round(x-84,y-66,168,16,cLine,8,a);Round(x-80,y-63,160,10,"6b4f35",5,a);Round(x-52,y-112,104,54,cLine,18,a);Round(x-47,y-107,94,46,"7d5f42",14,a);}
        bool blink=Repeat(Time.time+b.style*1.7f,3.4f)<.12f||b.gone;float look=on?0:Sin(Time.time*(1+nerve*4)+b.style)*8*nerve;
        for(int s=-1;s<=1;s+=2){
            float ex=x+s*27,eh=blink?5:22+nerve*9;Round(ex-14,y-14-eh/2,28,eh,cLine,Min(12,eh/2),a);
            if(!blink){Round(ex-11,y-11-eh/2,22,eh-6,"ffffff",Min(10,eh/2-3),a);Round(ex-5+look*.6f,y-19,11,11,cLine,5,a);}
            var m=Tilt(s*(b.style==2?10:-16*nerve+6),ex,y-40);Round(ex-17,y-43-nerve*5,34,8,b.style==0?"8f8a80":b.hair,4,a);GUI.matrix=m;
        }
        Round(x-9,y-4,18,24,Lift(b.skin,-.12f),9,a);
        if(b.style==2){Round(x-36,y+18,72,18,b.hair,9,a);}
        float mw=on?46:30-nerve*8,mh=on?18:7+nerve*8;Round(x-mw/2,y+40,mw,mh,b.gone?"5c2f2a":"5c2f2a",mh/2,a);
        if(nerve>.45f&&!b.gone)for(int k=0;k<(nerve>.75f?3:1);k++){
            float t=Repeat(Time.time*.7f+k*.37f,1),dx=k==0?48:k==1?-54:38;
            Round(x+dx-6,y-58+t*74,12,17,cLine,6,1-t);Round(x+dx-4,y-55+t*74,8,12,"8fd3f0",4,1-t);
        }
    }
    void LotResult(){
        Backdrop(.62f);bool won=lotLeader==3;
        BidRoom();
        int worth=unit.value,diff=worth-lotPrice;
        Slab(480,300,480,300,won?cCream:cCream2,24,4,8);TabCardTitle(480,300,won?"SOLD TO YOU":lotLeader<0?"NO BIDS":"SOLD");
        B(510,340,420,56,won?diff>150?"The sheet came off. You are trying not to smile.":diff>0?"Not bad. Somebody has to carry it, though.":"Well. There's a story in there somewhere.":lotLeader<0?"Nobody wanted it. That should tell you something.":"You will never know what was under the sheet. Fine. It was a "+list[unit.kinds[unit.sheet]].name.Split('/')[1].Trim()+".",18,cLine,1);
        float n=unit.kinds.Length+unit.heavies.Length,s=Min(62,440/n);
        for(int i=0;i<n;i++){float px=720-n*s/2+i*s;Round(px+2,410,s-4,s-4,cLine,12);Round(px+4,412,s-8,s-8,"f3e6c8",10);if(i<unit.kinds.Length)Icon(px+6,414,s-12,unit.kinds[i]);else JobPicture(px+6,414,s-12,"heavy"+unit.heavies[i-unit.kinds.Length],false);}
        D(510,482,210,34,"Worth about",18,cMuted);D(720,482,210,34,Cash(worth/10*10),24,cLine,2);
        D(510,516,210,34,won?"You paid":"Went for",18,cMuted);D(720,516,210,34,Cash(lotPrice),24,won?diff>=0?cLeafDk:cBerry:cMuted,2);
        if(ToonBtn(590,560,260,54,won?"Start carrying":"Next time",cSun,22,KeyCode.E,"E")){lotPhase=0;if(won)ScreenPage("");else ScreenPage("auction");}
    }
    // Walking out in the middle of it counts as not bidding any more.
    void AuctionTick(){if(lotPhase!=0&&page!="auction"){if(lotPhase==2&&lotLeader==3)Request("lot-take",lotSlot,V(lotPrice,0,0));lotPhase=0;}}
}
