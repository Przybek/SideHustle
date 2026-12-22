using UnityEngine;
using System.Linq;
using System.Collections.Generic;
using static Scenery;
using static Goods;
using static TownState;

// Phone tab, after the owner's mockup: the phone with its app grid on the left, the open app
// on a big cream card in the middle, the current gig and today's opportunities on the right.
public partial class Harbor {
    static readonly string[] AppNames={"Listings","Messages","Work","Map","Bank","Stocks","Property","Contacts","Goals","News","Tips"};
    static readonly string[] AppPages={"flippr","texts","jobs","map","bank","market","land","contacts","goals","news","guide"};
    static readonly string[] AppFills={"ff8a3d","3fbf5c","fc785e","5cc3fc","89fcd0","fed84a","c99efc","ff9ec7","ffc83d","9ec9f5","c7fa98"};
    static readonly int[] AppArtIndex={-1,-2,3,2,0,1,4,-3,-4,-5,5};
    static readonly string[] AppGlyphs={"cart","chat","people","star","paper"};
    static readonly string[] StickyNotes={"Call mom back","Rent is due\non Friday","Water the\nplants","Fill up before\nthe forest road","New strings for\nthe guitar","Fix the tailgate"};
    int flipprTab,listScroll;bool byValue;
    void PhoneHub(){
        Backdrop();
        Header(true);
        string app=page=="phone"?"flippr":page;
        PhoneBody(34,118,app);
        AppCard(372,126,560,628,app);
        GigCard(962,140,450,316);
        Opportunities(962,484,450,270);
        int k=KeyBar(372,764,"Esc",app=="flippr"?"Close":"Home","W S","Scroll","Tab","Close");
        if(k==0)ScreenPage(app=="flippr"?"":"phone");
        if(k==2)ScreenPage("");
    }
    void AppIcon(float x,float y,float s,int i,float lift){
        Round(x-3,y-3+5,s+6,s+6,cShadow,s*.28f+3,.6f);
        Round(x-3,y-3+lift,s+6,s+6,cLine,s*.28f+3);
        Round(x,y+lift,s,s,AppFills[i],s*.28f);
        int art=AppArtIndex[i];
        if(art>=0)AppArt(x+s*.07f,y+s*.07f+lift,s*.86f,art);
        else Glyph(AppGlyphs[-1-art],x+s*.22f,y+s*.22f+lift,s*.56f,cLine,AppFills[i]);
    }
    void PhoneBody(float x,float y,string app){
        float slide=1-Ease(phoneAt,5);
        y+=460*slide*slide;
        const float w=300,h=636;
        var m=Tilt(-2.5f+5*slide,x+w/2,y+h/2);
        Round(x-8,y-8+9,w+16,h+16,cShadow,58,.85f);
        Round(x-8,y-8,w+16,h+16,cLine,58);
        Round(x-4,y-4,w+8,h+8,cBerry,54);
        Round(x+6,y+6,w-12,h-12,cLine,46);
        Round(x+11,y+11,w-22,h-22,"4b36a8",41);
        Round(x+11,y+300,w-22,h-311,"5840bd",41);
        Round(x+11,y+430,w-22,h-441,"6249c9",41);
        D(x+38,y+20,90,26,state.Clock,16,"ffffff");
        Round(x+w/2-42,y+20,84,24,"21183f",12);
        for(int i=0;i<4;i++)Round(x+w-88+i*7,y+36-i*4,4,6+i*4,"ffffff",1);
        Round(x+w-54,y+26,26,14,"ffffff",4,.9f);Round(x+w-51,y+29,14,8,cBerry,2);
        for(int i=0;i<AppNames.Length;i++){
            float ix=x+46+i%3*78,iy=y+58+i/3*84;
            var r=new Rect(ix-11,iy-4,74,82);
            bool over=Over(r),on=AppPages[i]==app;
            float lift=over?-3:0;
            if(on)Round(ix-7,iy-7+lift,66,66,cSun,20);
            AppIcon(ix,iy,52,i,lift);
            DOut(ix-26,iy+56,104,20,AppNames[i],13,"ffffff",1,1.5f);
            int unread=state.orders.Count(q=>!q.accepted);if(i==1&&unread>0){Dot(ix+50,iy+2,20,cBerry,2.5f);DOut(ix+39,iy-9,22,22,unread.ToString(),12,"ffffff",1,1.2f);}
            if(GUI.Button(r,"",GUIStyle.none)){Sound();listScroll=0;ScreenPage(AppPages[i]);}
        }
        var nm=Tilt(4,x+w/2,y+420);
        Round(x+58,y+394+5,190,64,cShadow,4,.45f);
        Round(x+56,y+392,194,68,cLine,5);
        Round(x+58,y+394,190,64,"fff07a",3);
        Txt(x+64,y+394,178,64,StickyNotes[(state.day-1)%StickyNotes.Length].ToUpperInvariant(),15,cLine,titleFont,1,true);
        GUI.matrix=nm;
        Round(x+28,y+h-112,w-56,82,cLine,26,.5f);
        Round(x+31,y+h-109,w-62,76,"ffffff",23,.16f);
        string[] dockFill={cLeaf,cCream,"b9a7e8"};string[] dockGlyph={"chat","camera","gear"};
        for(int i=0;i<3;i++){
            float dx=x+62+i*68,dy=y+h-96;
            var r=new Rect(dx,dy,50,50);
            float lift=Over(r)?-3:0;
            Round(dx-3,dy-3+4,56,56,cShadow,16,.55f);Round(dx-3,dy-3+lift,56,56,cLine,16);Round(dx,dy+lift,50,50,dockFill[i],14);
            Glyph(dockGlyph[i],dx+12,dy+12+lift,26,cLine,dockFill[i]);
            if(GUI.Button(r,"",GUIStyle.none)){
                Sound();
                if(i==0)ScreenPage("texts");
                if(i==1)Toast("The camera lens is cracked.");
                if(i==2)ScreenPage("controls");
            }
        }
        Round(x+w/2-52,y+h-24,104,5,"ffffff",3,.65f);
        GUI.matrix=m;
    }
    void AppCard(float x,float y,float w,float h,string app){
        int i=System.Array.IndexOf(AppPages,app);
        y+=14*(1-EaseIn);
        Slab(x,y,w,h,cCream,26,4,8);
        Slab(x+24,y+22,58,58,AppFills[i],15,3,3);
        int art=AppArtIndex[i];
        if(art>=0)AppArt(x+28,y+26,50,art);else Glyph(AppGlyphs[-1-art],x+38,y+36,30,cLine,AppFills[i]);
        string[] titles={"Listings","Messages","Work","Map","Pinebay Savings","Stocks","Property","Contacts","Goals","News","Tips"};
        string[] subs={"Free finds around town and everything you carry.","Family, the bank and people who want something.","Moving jobs and deliveries. Paid in cash.","","Your savings earn 1% every midnight.","Four local companies. Prices change every day.","Places you own, places you could own.","Everyone you have talked to, and how it went.","What to aim for next.","What is going on in Pinebay today.","Things worth knowing."};
        D(x+98,y+18,w-120,42,titles[i],32);
        B(x+100,y+56,w-120,24,subs[i],15,cMuted);
        float cy=y+100;
        switch(app){
            case "flippr":Flippr(x,cy,w,h-100);break;
            case "texts":Texts(x,cy,w);break;
            case "jobs":WorkApp(x,cy,w);break;
            case "bank":BankApp(x,cy,w);break;
            case "market":Stonks(x,cy,w);break;
            case "land":LandApp(x,cy,w);break;
            case "contacts":ContactsApp(x,cy,w);break;
            case "goals":GoalsApp(x,cy,w);break;
            case "news":NewsApp(x,cy,w);break;
            case "guide":TipsApp(x,cy,w);break;
        }
    }
    // ---------- Flippr ----------
    void Flippr(float x,float y,float w,float h){
        float sx=x+24,sw=w-48;
        Round(sx-3,y-3,sw+6,56,cLine,28);Round(sx,y,sw,50,cCream2,25);
        string[] tabs={"Browse","My stuff","Wishlist"};
        float segW=(sw-12)/3;
        for(int i=0;i<3;i++){
            float tx=sx+6+i*segW;
            var r=new Rect(tx,y+5,segW,40);
            if(flipprTab==i){Round(tx-2.5f,y+2.5f,segW+5,45,cLine,22);Round(tx,y+5,segW,40,Tone(cSun,.85f),20);Round(tx,y+5,segW,37,cSun,20);}
            D(tx,y+3,segW,42,tabs[i],18,flipprTab==i?cLine:cMuted,1);
            if(GUI.Button(r,"",GUIStyle.none)&&flipprTab!=i){Sound();flipprTab=i;listScroll=0;}
        }
        List<Find> rows;string info;
        if(flipprTab==0){
            rows=state.finds.Where(o=>o.source>0).OrderBy(o=>byValue?-o.Price:Distance(o.pos)).ToList();
            info="Free finds near you  ·  "+rows.Count+" listings";
        }else if(flipprTab==1){
            rows=state.finds.Where(o=>o.bag||o.cargo).OrderByDescending(o=>o.Price).ToList();
            info="What you carry  ·  worth "+Cash(rows.Sum(o=>o.Price));
        }else{
            rows=state.finds.Where(o=>o.kind==state.job&&!o.bag&&!o.cargo).OrderBy(o=>Distance(o.pos)).ToList();
            info=Names.Pawn+" wants a "+Title(new Find{kind=state.job});
        }
        float iy=y+64;
        Round(sx-2.5f,iy-2.5f,sw+5,49,cLine,14);Round(sx,iy,sw,44,"ffffff",12);
        Glyph("search",sx+14,iy+11,22,cMuted,"ffffff");
        B(sx+46,iy,sw-200,44,info,15,cMuted);
        if(flipprTab==0){float cx=sx+sw-130;if(Chip(ref cx,iy+7,byValue?"Top value":"Nearest",true,14,cCream2))byValue=!byValue;}
        float ly=y+124;
        if(flipprTab==2){
            Slab(sx,ly,sw,118,cPaper,16,3,3);
            Round(sx+12,ly+12,94,94,cLine,14);Round(sx+15,ly+15,88,88,cTile,11);Icon(sx+18,ly+18,82,state.job);
            B(sx+124,ly+10,240,22,"Special order",14,cMuted);
            D(sx+124,ly+30,260,32,Title(new Find{kind=state.job}),23);
            B(sx+124,ly+62,260,44,"Any condition. Bring it to the "+Names.Pawn+" counter.",13,cMuted);
            var sm=Tilt(-4,sx+sw-70,ly+58);Slab(sx+sw-128,ly+34,108,48,cLeaf,12,3,4);DOut(sx+sw-128,ly+32,108,48,Cash(state.Reward),22);GUI.matrix=sm;
            if(ToonBtn(sx+sw-250,ly+70,110,34,"Track",cCream,15))Track(Names.Pawn,Pawn);
            ly+=134;
        }
        int visible=flipprTab==2?2:4;
        var list=new Rect(sx,ly,sw,visible*96);
        var ev=Event.current;
        if(ev.type==EventType.ScrollWheel&&list.Contains(ev.mousePosition)){listScroll+=ev.delta.y>0?1:-1;ev.Use();}
        if(Press(KeyCode.S)||Press(KeyCode.DownArrow))listScroll++;
        if(Press(KeyCode.W)||Press(KeyCode.UpArrow))listScroll--;
        listScroll=Mathf.Clamp(listScroll,0,Mathf.Max(0,rows.Count-visible));
        if(rows.Count==0)Note(sx+10,ly+20,sw-20,flipprTab==0?"picked clean. new finds at midnight":flipprTab==1?"you carry nothing yet":"nobody has seen one today",18,cMuted,-2);
        for(int i=listScroll;i<Mathf.Min(rows.Count,listScroll+visible);i++){
            var o=rows[i];
            float ry=ly+(i-listScroll)*96;
            var r=new Rect(sx,ry,sw,84);
            bool over=Over(r);
            Slab(sx,ry,sw,84,over?"ffffff":cPaper,16,3,over?5:3);
            Round(sx+10,ry+8,96,68,cLine,11);Round(sx+13,ry+11,90,62,cTile,9);Icon(sx+28,ry+11,62,o.kind);
            D(sx+120,ry+4,sw-260,30,Title(o),19);
            string flavor=Flavor(o);int dot=flavor.IndexOf('.');
            B(sx+120,ry+30,sw-262,24,dot>0?flavor.Substring(0,dot+1):flavor,13,"4a4050");
            string where=o.source>0?BinNames[o.source-1]+"  ·  "+Mathf.RoundToInt(Distance(o.pos))+" m away":o.cargo?"In the truck bed":o.bag?"In your bag":"On the ground  ·  "+Mathf.RoundToInt(Distance(o.pos))+" m";
            B(sx+120,ry+54,sw-262,22,where,12,cMuted);
            var pm=Tilt(-4,sx+sw-66,ry+42);
            Slab(sx+sw-118,ry+20,96,44,cLeaf,12,3,4);
            DOut(sx+sw-118,ry+18,96,44,Cash(o.Price),20);
            GUI.matrix=pm;
            if(o.Watch&&!o.checkedOut){
                var stm=Tilt(-8,sx+sw-200,ry+20);
                Round(sx+sw-252,ry+8,108,26,cBerry,5);Round(sx+sw-250,ry+10,104,22,cPaper,4);
                Txt(sx+sw-252,ry+8,108,26,"UNVERIFIED",14,cBerry,titleFont,1,false);
                GUI.matrix=stm;
            }
            if(GUI.Button(r,"",GUIStyle.none)){
                Sound();
                if(o.source>0)Track(BinNames[o.source-1],o.pos);
                else if(o.bag||o.cargo)Track(Names.Pawn,Pawn);
                else Track("Dropped gear",o.pos);
            }
        }
        if(rows.Count>visible)B(sx,ly+visible*96-6,sw,22,(listScroll+1)+" to "+Mathf.Min(rows.Count,listScroll+visible)+" of "+rows.Count+"  ·  scroll for more",13,cMuted,1);
    }
    // ---------- Messages ----------
    // Two ways each regular asks. {0} bags, {1} strain, {2} place.
    static readonly string[] OrderTexts={
        "{0} of {1}. {2}. I have a slot between two calls, so be the slot.","Need {0} {1} at {2}. This is a calendar invite. Accept the calendar invite.",
        "{0} of the {1}. {2}. Come alone. Come as somebody else if you can.","Use the word 'parsnip' at {2}. Then {0} {1}. If I say 'turnip', run.",
        "heyyy. {0} {1}? at {2}. or whichever corner i'm at. i think it's {2}","ok so {0} {1}, and i'll be at {2}, i'm already here, i left early by a day",
        "BRO. {0} {1}. {2}. It's for recovery. I've got a lot to recover.","{0} {1} at {2}, king. I'll be the one doing lunges.",
        "Hello dear, {0} of the {1} please, at {2}. For my knees. Both knees.","It's Bea. {0} {1} for the choir. {2}. Bring a cardigan, it's windy.",
        "Good day. {0} {1}. {2}. I pay what we said. I come on time. Goodbye.","{0} {1} at {2}. Last time was correct. Please be correct again.",
        "are you awake? {0} {1}, {2}. i know it's late. it's early? it's one of them","{0} {1}. {2}. don't ring, my roommates can hear a phone think",
        "{0} of the... the good one. {1}! That's it. {2}. I'm standing by a pole.","It's Cole. This is my phone. {0} {1} at {2}? If I'm not there, wait, I'll fall past."};
    string OrderText(Order o)=>string.Format(OrderTexts[o.who*2+o.id%2],o.qty,Strains[o.strain].name,Meets[o.spot].name);
    static readonly string[] MomTexts={"Are you eating? Real food, not gas station food.","Your cousin bought a house. I'm just telling you. It's got a second toilet.","Call me back. I found the receipts.","Proud of you. Also, where's my lawnmower?","I told the neighbors you're 'in logistics'.","A man on TV looked like you. He was in trouble. Call me.","I made soup. There's a chair here with your name on it. I wrote it on."};
    void Texts(float x,float y,float w){
        float sx=x+24,sw=w-48;
        var threads=new List<(string who,string fill,string msg,string when,Order order,Look face)>();
        foreach(var o in state.orders)threads.Add((Regulars[o.who],cLeaf,OrderText(o),o.accepted?Left(o.until-state.Now):"New",o,People.Of(People.Regulars[o.who]).look));
        if(state.activeRun>0)threads.Add((NeighborNames[state.NextNeighbor],cTeal,"You on your way? "+Runs[state.RunIndex].title+" is still in your hands.","Now",null,People.Of(People.Neighbors[state.NextNeighbor]).look));
        threads.Add(("Mom",cPink,MomTexts[(state.day-1)%MomTexts.Length],"9:02 AM",null,null));
        threads.Add(("Abe, "+Names.Pawn,cSun,"Still looking for a "+Title(new Find{kind=state.job})+". "+Cash(state.Reward)+", any condition. Don't make me beg, I've got a cough.","Day "+state.day,null,People.Of("abe").look));
        threads.Add(("Pinebay Savings",AppFills[4],state.history.Count>0?state.history[0].Trim().Replace("    ","  "):"Your balance is "+Cash(state.bank)+". Earn 1% tonight.","Today",null,null));
        const int show=5;int from=Scrolled(new Rect(sx,y-6,sw,show*104),threads.Count,show);
        for(int i=from;i<Mathf.Min(from+show,threads.Count);i++){
            var t=threads[i];
            float ry=y-6+(i-from)*104;bool on=t.order!=null&&t.order.accepted;
            Slab(sx,ry,sw,94,t.order!=null?"ffffff":cPaper,16,3,t.order!=null?5:3);
            var face=t.face==null?null:city.Portrait(t.face.Code);
            Dot(sx+40,ry+40,54,t.fill,3);
            if(face)GUI.DrawTexture(new Rect(sx+15,ry+15,50,50),face,ScaleMode.ScaleAndCrop,false,0,Color.white,0,25);
            else DOut(sx+15,ry+15,50,50,t.who.Substring(0,1),24);
            D(sx+78,ry+4,sw-200,28,t.who,19);
            B(sx+sw-134,ry+4,122,26,t.when,13,t.when=="New"?cBerry:cMuted,2);
            float tw=t.order!=null?sw-218:sw-96;
            Txt(sx+78,ry+31,tw,56,t.msg,14,"4a4050",roundFont,3,true);
            if(t.order==null)continue;
            var o=t.order;bool ready=state.bags[o.strain]>=o.qty;
            D(sx+sw-132,ry+26,120,26,Cash(o.pay),18,cLeafDk,2);
            if(ToonBtn(sx+sw-132,ry+53,118,32,on?"Mark":ready?"I'm coming":"Accept",on?cSun:cLeaf,14)){
                if(on)Track(t.who,Meets[o.spot].at);
                else{Request("accept",o.id);Aimed(t.who,Meets[o.spot].at);}
            }
        }
        if(threads.Count>show)B(sx,y+show*104-10,sw,22,(from+1)+" to "+Mathf.Min(from+show,threads.Count)+" of "+threads.Count,13,cMuted,1);
    }
    // ---------- Bank ----------
    void BankApp(float x,float y,float w){
        float sx=x+24,sw=w-48;
        Slab(sx,y,sw,132,cPaper,18,3,3);
        B(sx+22,y+12,200,22,"Savings",15,cMuted);
        D(sx+20,y+30,sw-40,64,Cash(state.bank),54,cLeafDk);
        B(sx+22,y+94,sw-40,26,"1% every midnight  ·  Cash on hand "+Cash(state.wallet),15,cMuted);
        Note(sx+sw-210,y+14,190,"+"+Cash(Mathf.RoundToInt(state.bank*.01f))+" tonight",15,cBerry,-4,2);
        float bw=(sw-18)/2;
        if(ToonBtn(sx,y+150,bw,52,"Deposit $100",cLeaf,18))Request("deposit");
        if(ToonBtn(sx+bw+18,y+150,bw,52,"Withdraw $100",cCream,18))Request("withdraw");
        if(ToonBtn(sx,y+218,bw,46,"Deposit all",cCream,16))Request("deposit",1);
        if(ToonBtn(sx+bw+18,y+218,bw,46,"Withdraw all",cCream,16))Request("withdraw",1);
        D(sx,y+282,200,28,"Recent",19);
        if(state.history.Count==0)B(sx,y+314,sw,26,"No payments yet.",15,cMuted);
        for(int i=0;i<Mathf.Min(6,state.history.Count);i++){
            float ry=y+314+i*34;
            if(i%2==0)Round(sx,ry,sw,32,cCream2,8,.7f);
            string line=state.history[i];bool minus=line.Contains("-$");
            int cut=line.LastIndexOf(' ');
            Txt(sx+14,ry,sw-150,32,line.Substring(0,Mathf.Max(0,cut)).Trim().Replace("    ","  ·  "),14,cLine,roundFont,0,false);
            D(sx+sw-140,ry,126,32,line.Substring(cut+1),15,minus?cBerry:cLeafDk,2);
        }
    }
    // ---------- Stocks ----------
    void Stonks(float x,float y,float w){
        float sx=x+24,sw=w-48;
        B(sx,y,sw,40,state.news,14,cMuted);
        D(sx,y+40,sw,26,"Cash "+Cash(state.wallet)+"   ·   Portfolio "+Cash(state.Equity),16,cLine);
        for(int i=0;i<4;i++){
            float ry=y+76+i*104;
            Slab(sx,ry,sw,92,cPaper,16,3,3);
            int diff=state.prices[i]-state.last[i];
            D(sx+18,ry+6,90,34,stocks[i],24);
            D(sx+104,ry+6,120,34,Cash(state.prices[i]),22,cLine);
            float cx=sx+210;
            Chip(ref cx,ry+10,diff.ToString("+0;-0;0"),false,14,diff>=0?cLeaf:cBerry,false,false);
            B(sx+18,ry+44,250,22,firms[i],14,cMuted);
            int pl=state.prices[i]*state.shares[i]-state.basis[i];
            B(sx+18,ry+64,250,22,state.shares[i]+" owned  ·  P/L "+pl.ToString("+$#,0;-$#,0;$0"),13,pl>=0?cLeafDk:cBerry);
            if(ToonBtn(sx+sw-196,ry+26,84,42,"Buy",cLeaf,17))Request("buy",i);
            if(ToonBtn(sx+sw-98,ry+26,84,42,"Sell",cSun,17))Request("trade",i);
        }
    }
    // ---------- Tips ----------
    void TipsApp(float x,float y,float w){
        float sx=x+24,sw=w-48;
        Slab(sx,y,sw,96,cSun,18,3,4);
        AppArt(sx+12,y+10,76,5);
        D(sx+100,y+6,sw-116,32,"Auremont watches",21);
        Txt(sx+100,y+36,sw-116,56,"A real one brings $2,400 to $4,800. Most are $35 copies. "+Names.Pawn+" pays $120 unchecked or checks it for $150.",13,cLine,roundFont,3,true);
        for(int i=0;i<5;i++){
            float ry=y+112+i*66;
            Slab(sx,ry,sw,56,cPaper,14,3,3);
            Dot(sx+30,ry+28,34,cSun,2.5f);
            Glyph("bulb",sx+19,ry+17,22,cLine,cSun);
            Txt(sx+58,ry,sw-70,56,tips[(i+state.day)%tips.Length],14,cLine,roundFont,0,true);
        }
        D(sx,y+448,sw,30,"Crew net worth   "+Cash(state.Worth),19,cLeafDk);
    }
    // ---------- right column ----------
    void GigCard(float x,float y,float w,float h){
        TabCard(x,y,w,h,"CURRENT JOB",cSky);
        bool running=state.activeRun>0;
        int idx=running?state.RunIndex:System.Array.FindIndex(Runs,r=>!state.RunPaid(System.Array.IndexOf(Runs,r)));
        Round(x+18,y+24,w-36,112,cLine,14);
        Round(x+21,y+27,w-42,106,"2b4a6e",11);
        Round(x+21,y+90,w-42,43,"23405f",11);
        for(int i=0;i<5;i++)Round(x+40+i*80,y+104,46,6,"f3d56b",3,.7f);
        string title,route,note,fee;Vector3 target;string targetName;int icon=-1;var load=new List<string>();
        if(state.move>0){
            int inBed=state.heavy.Count(q=>q.job==1&&q.cargo),left=state.heavy.Count(q=>q.job==1);
            var to=Addresses[inBed>0?state.moveTo:state.moveFrom];
            title="Moving job";fee=Cash(state.movePay);route=Addresses[state.moveFrom].name+" → "+Addresses[state.moveTo].name;
            note=inBed+" of "+left+" in the truck, "+Left(state.moveUntil-state.Now);target=to.at;targetName=to.name;
            foreach(var q in state.heavy)if(q.job==1&&load.Count<3)load.Add("heavy"+q.kind);
        }else if(idx>=0){
            var job=Runs[idx];
            int stop=running?state.NextNeighbor:job.start;
            title=job.title;fee=Cash(job.fee);
            route=job.Route.Replace("   /   "," → ")+"  ·  3 stops";
            note=running?(state.TipLeft>0?"tip +"+Cash(job.tip)+" if you hurry":"next stop: "+NeighborNames[stop]):"talk to "+NeighborNames[stop]+" to start";
            target=NeighborSites[stop];targetName="Meet "+NeighborNames[stop];load.Add(JobKey(idx,running?state.runLeg:0));
        }else{
            title="Special order";fee=Cash(state.Reward);
            route=Names.Pawn+" wants a "+Title(new Find{kind=state.job});
            note="deliveries are done for today";
            target=Pawn;targetName=Names.Pawn;icon=state.job;
        }
        if(icon>=0)Icon(x+w/2-52,y+28,104,icon);
        for(int i=0;i<load.Count;i++)JobPicture(x+w/2-load.Count*56+i*112+3,y+27,106,load[i],false);
        D(x+22,y+142,w-150,40,title,26);
        D(x+w-140,y+142,118,40,fee,28,cLeafDk,2);
        B(x+22,y+180,w-44,22,route,14,cMuted);
        Note(x+22,y+204,w-44,note,15,cBerry,-2);
        float bw=(w-60)/2;
        if(ToonBtn(x+22,y+240,bw,52,"View on Map",cPaper,17)){marker=target;markerName=targetName;ScreenPage("map");}
        if(ToonBtn(x+38+bw,y+240,bw,52,"Mark it",cSun,19))Track(targetName,target);
    }
    void Opportunities(float x,float y,float w,float h){
        Slab(x,y,w,h,cCream,22,4,7);
        D(x+22,y+12,w,36,"Today's Opportunities",22);
        Note(x+w-170,y+18,150,"new every morning",12,cMuted,-2,2);
        var ops=new List<(string title,string desc,int art,string fill,bool hot,Vector3 at,string name)>();
        bool lead=state.finds.Exists(o=>o.kind==state.job&&!o.bag&&!o.cargo);
        if(state.Happening is Trouble.LostFreight or Trouble.Bear)ops.Add(state.Happening==Trouble.Bear?("Bear · "+GreenNames[0],"The ranger pays $400 to whoever moves it.",3,AppFills[2],true,state.troubleAt,GreenNames[0]):("Lost freight","A crate fell off a truck. Nobody has claimed it.",3,AppFills[2],true,state.troubleAt,"Lost crate"));
        if(state.move==0&&state.movePay>0)ops.Add(("Moving job · "+Addresses[state.moveFrom].name,Cash(state.movePay)+" for every piece you deliver.",3,AppFills[2],false,Addresses[state.moveFrom].at,Addresses[state.moveFrom].name));
        ops.Add(("Order · "+Names.Pawn,"Wants a "+Title(new Find{kind=state.job})+". Pays "+Cash(state.Reward)+".",3,AppFills[2],lead,Pawn,Names.Pawn));
        var watch=state.finds.FirstOrDefault(o=>o.Watch&&o.source>0);
        if(watch!=null)ops.Add(("Rare Find · "+BinNames[watch.source-1],"A gold watch among the boxes. Could be fake.",5,AppFills[7],true,watch.pos,BinNames[watch.source-1]));
        int best=-1,count=0;
        for(int b=0;b<Bins.Length;b++){int c=state.finds.Count(o=>o.source==b+1);if(c>count){count=c;best=b;}}
        if(best>=0)ops.Add(("Free Pile · "+BinNames[best],count+" free finds. Worth "+Cash(state.finds.Where(o=>o.source==best+1).Sum(o=>o.Price))+".",2,AppFills[3],count>=3,Bins[best],BinNames[best]));
        if(!state.owned)ops.Add(("Real Estate · "+Borough.Area(Lot),Names.Lot+" for $800. Room to build.",4,AppFills[6],false,Lot,Names.Lot));
        ops.Add((Names.Casino+" · "+Borough.Area(Table),"Slots and blackjack for game cash.",1,AppFills[5],false,Table,Names.Casino));
        for(int i=0;i<3&&i<ops.Count;i++){
            var o=ops[i];
            float ry=y+56+i*68;
            var r=new Rect(x+18,ry,w-36,58);
            bool over=Over(r);
            Slab(x+18,ry,w-36,58,over?"ffffff":cPaper,14,3,over?5:3);
            Slab(x+28,ry+8,42,42,o.fill,11,2.5f,0);
            AppArt(x+31,ry+11,36,o.art);
            D(x+82,ry+2,w-200,28,o.title,16);
            B(x+82,ry+28,w-190,24,o.desc,12,cMuted);
            if(o.hot){var hm=Tilt(4,x+w-58,ry+28);Slab(x+w-84,ry+16,50,24,cBerry,8,2.5f,2);DOut(x+w-84,ry+14,50,24,"HOT",13,"ffffff",1,1.3f);GUI.matrix=hm;}
            else D(x+w-60,ry,30,58,">",22,cMuted,1);
            if(GUI.Button(r,"",GUIStyle.none)){Sound();Track(o.name,o.at);}
        }
    }
}
