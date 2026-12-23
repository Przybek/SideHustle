using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static Scenery;
using static TownState;
using static Goods;

// PEOPLE owner. The five counters added in 0.8: tobacco, arms, garden, clothing and cars.
// Rules and prices are in Hustle.cs and Wardrobe rules in Creator.cs, this file only shows and asks.
public partial class Harbor {
    sealed class Row{public string key,name,sub,price,note,fill;public bool on=true;public int id;public Wreck car;}
    int shopPick=-1,shopFrame=-1;
    static readonly string[] shopFill={"d69a63","9db36a","7fbf6a","f0a3b8","7fb4e0"};
    string Have(string key)=>key switch{
        "smokes"=>state.smokes+" left","cigars"=>state.cigars+" left","papers"=>state.papers+" left",
        "bat"=>state.Has(1)?"owned":"","revolver"=>state.Has(2)?"owned":"","shotgun"=>state.Has(3)?"owned":"","rod"=>state.Has(6)?"owned":"","detector"=>state.Has(7)?"owned":"",
        "rounds"=>state.ammo+" left","shells"=>state.shells+" left","seed0"=>state.seeds[0]+" left","seed1"=>state.seeds[1]+" left","seed2"=>state.seeds[2]+" left",
        "baggies"=>state.baggies+" left","pot"=>state.pots.Count+" of "+state.PotRoom,"drip"=>state.drip?"fitted":"","parts"=>state.parts+" left",_=>""};
    List<Row> Shelves(int k){
        var l=new List<Row>();
        if(k==10){
            foreach(var c in Closet)l.Add(new Row{key=c.key,name=c.name,sub=c.sub,price="from "+Cash(c.price),note=c.note,fill=c.fill});
            return l;
        }
        if(k==11){
            foreach(var w in state.wrecks.Where(w=>!state.OnCall(w)).OrderBy(w=>w.state==0?0:1).Take(6)){
                bool mine=w.state>0,here=mine&&w.state==1&&(Vector3.ProjectOnPlane(w.pos-Desks[11],Vector3.up)).magnitude<30;
                l.Add(new Row{key="car"+w.model,name=TownState.Cars[w.model].name,car=w,id=w.id,on=!mine||here,
                    sub=mine?here?"Yours, parked outside":w.state==2?"Yours, on the hitch":"Yours, tow it here to sell":"For sale at the yard",
                    price=mine?"Sell "+Cash(CarPay(w)):Cash(Asking(w)),fill=mine?"d9ecc9":cPaper});
            }
            return l;
        }
        for(int i=0;i<Stock.Length;i++){
            var g=Stock[i];if(g.desk!=k)continue;
            int need=g.key=="seed1"?Strains[1].rep:g.key=="seed2"?Strains[2].rep:0;
            bool full=(g.key=="bat"&&state.Has(1))||(g.key=="revolver"&&state.Has(2))||(g.key=="shotgun"&&state.Has(3))||(g.key=="rod"&&state.Has(6))||(g.key=="detector"&&state.Has(7))||g.key=="pot"&&state.pots.Count>=MaxPots||g.key=="drip"&&state.drip;
            bool shy=state.rep<need;
            l.Add(new Row{key=g.key,id=i,name=g.name,sub=g.size+(Have(g.key)==""||Have(g.key)=="0 left"?"":"  ·  "+Have(g.key)),price=full?"Owned":shy?need+" rep":Cash(state.ShelfPrice(i)),
                on=!full&&!shy,note=g.blurb,fill=cPaper});
        }
        return l;
    }
    int CarPay(Wreck w)=>Mathf.RoundToInt(Value(w)*(state.Happening==Trouble.CarMeet?1.33f:1));
    void ShopPage(int k){
        if(shopFrame!=openedFrame){shopFrame=openedFrame;shopPick=-1;}
        var rows=Shelves(k);
        Dialogue(who.name,StoreNames[k],quote);
        CashCorner();
        int n=rows.Count;
        float rh=n<=3?84:n==4?74:n==5?60:n==6?50:43,x=884,y=104,w=476,h=24+Mathf.Max(1,n)*(rh+7)+70;
        TabCard(x,y,w,h,k==10?"FITTING ROOM":k==11?"ON THE LOT":"ON THE SHELF",shopFill[k-FirstDesks]);
        int move=(Press(KeyCode.DownArrow)||Press(KeyCode.S)?1:0)-(Press(KeyCode.UpArrow)||Press(KeyCode.W)?1:0);
        int buy=-1;
        if(chatMode==0&&n>0){
            if(move!=0){Browse(rows,shopPick<0?0:(shopPick+move+n)%n);Sound();}
            if(Press(KeyCode.E)||Press(KeyCode.Return)){if(shopPick<0)Browse(rows,0);else buy=shopPick;}
        }
        if(n==0){
            D(x,y+40,w,40,"The lot is empty today",22,cMuted,1);
            B(x+40,y+84,w-80,30,"New wrecks come in every two days.",15,cMuted,1);
        }
        for(int i=0;i<n;i++){
            var r=rows[i];float ry=y+22+i*(rh+7);
            var box=new Rect(x+16,ry,w-32,rh);
            bool over=Over(box),sel=shopPick==i;
            if(sel){Round(x+10,ry-6,w-20,rh+12,cLine,18);Round(x+12,ry-4,w-24,rh+8,cSun,16);}
            Round(x+13,ry-3,w-26,rh+6,cLine,14);
            Round(x+16,ry,w-32,rh,sel?"ffe7a3":over?"ffffff":r.fill,11);
            float s=rh-10;
            Round(x+22,ry+5,s,s,"f3e6c8",9);
            ShopIcon(r,x+22,ry+5,s);
            float tx=x+34+s,pw=Mathf.Max(86,Wd(r.price,16)+26);
            D(tx,ry+rh/2-25,w-60-s-pw,28,r.name,rh>55?19:17,r.on?cLine:cMuted);
            Txt(tx,ry+rh/2+1,w-60-s-pw,20,r.sub,13,cMuted,roundFont,0,false);
            float px=x+w-30-pw;
            bool go=ToonBtn(px,ry+rh/2-16,pw,30,r.price,r.on?r.car!=null&&r.car.state>0?cSun:cLeaf:"ddd2bf",16,KeyCode.None,null,r.on);
            if(go){if(shopPick!=i)Browse(rows,i,false);buy=i;}
            else if(GUI.Button(box,"",GUIStyle.none)){if(sel)buy=i;else{Browse(rows,i);Sound();}}
        }
        // Footer: what the thing does, in plain numbers. Cars show their four sore spots.
        float fy=y+h-62;
        Dashed(x+22,fy-4,w-44,3,Lift(cMuted,.35f),10,7,2.5f);
        if(shopPick>=0&&shopPick<n&&rows[shopPick].car is Wreck c){
            for(int i=0;i<4;i++){
                float mx=x+24+i*110;
                Txt(mx,fy+4,100,20,PartNames[i],13,cMuted,roundFont,0,false);
                Meter(mx,fy+28,92,12,c[i]/100f,c[i]>=75?cLeaf:c[i]>=40?cSun:cBerry);
            }
        }else B(x+24,fy+2,w-48,52,shopPick>=0&&shopPick<n?rows[shopPick].note:k==11?"Buy a wreck here, then fetch it from the yard with the pickup.":"W and S to browse, E to buy.",14,"4a4050");
        if(buy>=0&&buy<n&&rows[buy].on)Buy(k,rows[buy]);

        if(chatMode==1){if(TalkChoices("Back to the shelves")){chatMode=0;Speak(Next("pitch"));}return;}
        if(k==11&&Choice("Repair parts, crate of 2",Cash(state.ShelfPrice(15)))){soldKey="parts";Request("stock",15);}
        if(Choice("Talk to "+who.name,FavourTag())){chatMode=1;if(FavourTag()=="")Speak(Next("talk"));reacting=FavourTag()=="";}
        if(k==11&&Choice("Show me where the yard is")){Track("Wreck yard",WreckBays[1]);return;}
        if(Choice("Leave"))Farewell();
    }
    void Browse(List<Row> rows,int i,bool say=true){
        shopPick=i;
        if(say&&who.On("pitch."+rows[i].key).Count>0)Speak(Next("pitch."+rows[i].key));
    }
    void Buy(int k,Row r){
        soldKey=r.key;
        if(k==10){OpenFitting(r.key);return;}
        if(r.car==null){Request("stock",r.id);return;}
        if(r.car.state==0){soldKey="wreck";OpenHaggle(2,r.id);}
        else{soldKey="car";OpenHaggle(3,r.id);}
    }
    void ShopIcon(Row r,float x,float y,float s){
        var t=city.Thumb(r.key)??city.Portrait(r.key);
        if(t)GUI.DrawTexture(new Rect(x+2,y+2,s-4,s-4),t,ScaleMode.ScaleToFit);
        else Glyph("tag",x+s*.25f,y+s*.25f,s*.5f,cMuted,"f3e6c8");
    }
}
