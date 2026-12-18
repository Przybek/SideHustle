using UnityEngine;
using System.Linq;
using System.Collections.Generic;
using static Scenery;
using static Goods;
using static TownState;

// Phone tab, after the owner's mockup: the phone with its app grid on the left, the open app
// on a big cream card in the middle, the current gig and today's opportunities on the right.
public partial class Harbor {
    static readonly string[] AppNames={"Flippr","Texts","Gigs","Map","Bank-ish","Stonks","Brickly","Hot Tips"};
    static readonly string[] AppPages={"flippr","texts","jobs","map","bank","market","land","guide"};
    static readonly string[] AppFills={"ff8a3d","3fbf5c","fc785e","5cc3fc","89fcd0","fed84a","c99efc","c7fa98"};
    static readonly int[] AppArtIndex={-1,-2,3,2,0,1,4,5};
    static readonly string[] StickyNotes={"Call mom back\n(she found out)","Rent due Friday.\nProbably.","Do NOT play\nthe slots","Pawn guy owes\nme $5","Buy strings for\nthe Foxtail","Fix the tailgate.\nSomeday."};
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
        else Glyph(art==-1?"cart":"chat",x+s*.22f,y+s*.22f+lift,s*.56f,cLine,AppFills[i]);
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
            float ix=x+42+i%3*80,iy=y+70+i/3*104;
            var r=new Rect(ix-10,iy-6,80,98);
            bool over=Over(r),on=AppPages[i]==app;
            float lift=over?-3:0;
            if(on)Round(ix-8,iy-8+lift,76,76,cSun,22);
            AppIcon(ix,iy,60,i,lift);
            DOut(ix-24,iy+66,108,22,AppNames[i],14,"ffffff",1,1.5f);
            if(i==1&&state.history.Count>0){Dot(ix+58,iy+2,22,cBerry,2.5f);DOut(ix+47,iy-9,22,22,Mathf.Min(9,state.history.Count).ToString(),12,"ffffff",1,1.2f);}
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
                if(i==1)Toast("Camera lens is cracked. Classic Pinebay.");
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
        if(art>=0)AppArt(x+28,y+26,50,art);else Glyph(art==-1?"cart":"chat",x+38,y+36,30,cLine,AppFills[i]);
        string[] titles={"Flippr Marketplace","Texts","Gigs","Map","Bank-ish","Stonks","Brickly","Hot Tips"};
        string[] subs={"One person's junk is your rent money.",state.history.Count+" new. Mom is typing...","Odd jobs around Pinebay. Cash, no questions.","","Vault Bank. 1% a night, no hidden fees. Probably.","Buy low, sell high. Or the other way.","Real estate for people with a pickup.","What the locals won't tell tourists."};
        D(x+98,y+18,w-120,42,titles[i],32);
        B(x+100,y+56,w-120,24,subs[i],15,cMuted);
        float cy=y+100;
        switch(app){
            case "flippr":Flippr(x,cy,w,h-100);break;
            case "texts":Texts(x,cy,w);break;
            case "jobs":GigsApp(x,cy,w);break;
            case "bank":BankApp(x,cy,w);break;
            case "market":Stonks(x,cy,w);break;
            case "land":Brickly(x,cy,w);break;
            case "guide":HotTips(x,cy,w);break;
        }
    }
    // ---------- Flippr ----------
    void Flippr(float x,float y,float w,float h){
        float sx=x+24,sw=w-48;
        Round(sx-3,y-3,sw+6,56,cLine,28);Round(sx,y,sw,50,cCream2,25);
        string[] tabs={"Browse","My Junk","Wishlist"};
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
            info="Free stuff near you  ·  "+rows.Count+" listings";
        }else if(flipprTab==1){
            rows=state.finds.Where(o=>o.bag||o.cargo).OrderByDescending(o=>o.Price).ToList();
            info="Your junk  ·  worth "+Cash(rows.Sum(o=>o.Price));
        }else{
            rows=state.finds.Where(o=>o.kind==state.job&&!o.bag&&!o.cargo).OrderBy(o=>Distance(o.pos)).ToList();
            info="Pine Pawn wants a "+Title(new Find{kind=state.job});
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
            B(sx+124,ly+62,260,44,"Any condition. Bring it to the Pine Pawn counter.",13,cMuted);
            var sm=Tilt(-4,sx+sw-70,ly+58);Slab(sx+sw-128,ly+34,108,48,cLeaf,12,3,4);DOut(sx+sw-128,ly+32,108,48,Cash(state.Reward),22);GUI.matrix=sm;
            if(ToonBtn(sx+sw-250,ly+70,110,34,"Track",cCream,15))Track("Pine Pawn",Pawn);
            ly+=134;
        }
        int visible=flipprTab==2?2:4;
        var list=new Rect(sx,ly,sw,visible*96);
        var ev=Event.current;
        if(ev.type==EventType.ScrollWheel&&list.Contains(ev.mousePosition)){listScroll+=ev.delta.y>0?1:-1;ev.Use();}
        if(Press(KeyCode.S)||Press(KeyCode.DownArrow))listScroll++;
        if(Press(KeyCode.W)||Press(KeyCode.UpArrow))listScroll--;
        listScroll=Mathf.Clamp(listScroll,0,Mathf.Max(0,rows.Count-visible));
        if(rows.Count==0)Note(sx+10,ly+20,sw-20,flipprTab==0?"all picked clean. new stuff at midnight":flipprTab==1?"nothing to flip yet. go dig":"no leads today",18,cMuted,-2);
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
                Txt(sx+sw-252,ry+8,108,26,"SUS SELLER",14,cBerry,titleFont,1,false);
                GUI.matrix=stm;
            }
            if(GUI.Button(r,"",GUIStyle.none)){
                Sound();
                if(o.source>0)Track(BinNames[o.source-1],o.pos);
                else if(o.bag||o.cargo)Track("Pine Pawn",Pawn);
                else Track("Dropped gear",o.pos);
            }
        }
        if(rows.Count>visible)B(sx,ly+visible*96-6,sw,22,(listScroll+1)+"–"+Mathf.Min(rows.Count,listScroll+visible)+" of "+rows.Count+"  ·  scroll for more",13,cMuted,1);
    }
    // ---------- Texts ----------
    void Texts(float x,float y,float w){
        string[] mom={"Are you eating? Real food, not gas station food.","Your cousin bought a house. Just saying.","Call me back. I found the receipts.","Proud of you. Also where is my lawnmower."};
        var threads=new List<(string who,string fill,string msg,string when)>{
            ("Mom",cPink,mom[(state.day-1)%mom.Length],"9:02 AM"),
            ("Vault Bank",AppFills[4],state.history.Count>0?state.history[0].Replace("    "," "):"Your balance is "+Cash(state.bank)+". Earn 1% tonight.","Today"),
            ("Pinebay Daily",cSky,state.news,"Today"),
            ("Pine Pawn",cSun,"Still looking for a "+Title(new Find{kind=state.job})+". Paying "+Cash(state.Reward)+", any condition.","Day "+state.day)};
        if(state.activeRun>0)threads.Insert(0,(NeighborNames[state.NextNeighbor],cTeal,"You on your way? "+Runs[state.RunIndex].title+" won't deliver itself.","Now"));
        float sx=x+24,sw=w-48;
        for(int i=0;i<Mathf.Min(5,threads.Count);i++){
            var t=threads[i];
            float ry=y+i*102;
            Slab(sx,ry,sw,90,cPaper,16,3,3);
            Dot(sx+40,ry+45,50,t.fill,3);
            DOut(sx+15,ry+20,50,50,t.who.Substring(0,1),24);
            D(sx+78,ry+6,sw-180,28,t.who,19);
            B(sx+sw-104,ry+6,92,26,t.when,13,cMuted,2);
            Txt(sx+78,ry+34,sw-96,50,t.msg,14,"4a4050",roundFont,3,true);
        }
    }
    // ---------- Bank-ish ----------
    void BankApp(float x,float y,float w){
        float sx=x+24,sw=w-48;
        Slab(sx,y,sw,132,cPaper,18,3,3);
        B(sx+22,y+12,200,22,"Savings",15,cMuted);
        D(sx+20,y+30,sw-40,64,Cash(state.bank),54,cLeafDk);
        B(sx+22,y+94,sw-40,26,"1% every midnight  ·  Cash on hand "+Cash(state.wallet),15,cMuted);
        Note(sx+sw-210,y+14,190,"interest, baby",15,cBerry,-4,2);
        float bw=(sw-18)/2;
        if(ToonBtn(sx,y+150,bw,52,"Deposit $100",cLeaf,18))Request("deposit");
        if(ToonBtn(sx+bw+18,y+150,bw,52,"Withdraw $100",cCream,18))Request("withdraw");
        if(ToonBtn(sx,y+218,bw,46,"Deposit all",cCream,16))Request("deposit",1);
        if(ToonBtn(sx+bw+18,y+218,bw,46,"Withdraw all",cCream,16))Request("withdraw",1);
        D(sx,y+282,200,28,"Recent",19);
        if(state.history.Count==0)B(sx,y+314,sw,26,"No money moves yet.",15,cMuted);
        for(int i=0;i<Mathf.Min(6,state.history.Count);i++){
            float ry=y+314+i*34;
            if(i%2==0)Round(sx,ry,sw,32,cCream2,8,.7f);
            string line=state.history[i];bool minus=line.Contains("-$");
            int cut=line.LastIndexOf(' ');
            Txt(sx+14,ry,sw-150,32,line.Substring(0,Mathf.Max(0,cut)).Replace("    ","  ·  ").Trim(),14,cLine,roundFont,0,false);
            D(sx+sw-140,ry,126,32,line.Substring(cut+1),15,minus?cBerry:cLeafDk,2);
        }
    }
    // ---------- Stonks ----------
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
    // ---------- Brickly ----------
    void Brickly(float x,float y,float w){
        float sx=x+24,sw=w-48;
        Slab(sx,y,sw,212,cPaper,18,3,3);
        Slab(sx+16,y+16,180,180,AppFills[6],18,3,3);
        AppArt(sx+20,y+20,172,4);
        D(sx+214,y+12,sw-230,40,"Lot 07",30);
        float cx=sx+214;
        Chip(ref cx,y+54,state.owned?"Owned":Cash(LotPrice),false,15,state.owned?cLeaf:cSun,false,false);
        Chip(ref cx,y+54,Borough.Area(Lot),false,15,cCream2,false,false);
        Txt(sx+214,y+96,sw-232,100,state.owned?"Your lot. Press B nearby to build. A workbench repairs gear, a shed doubles your bag.":"A 19 × 19 m lot with a harbor breeze. Cash only. Build a cabin, a workbench and a shed.",14,"4a4050",roundFont,3,true);
        if(ToonBtn(sx,y+232,sw/2-9,50,"Track lot",cSun,18))Track("Lot 07",Lot);
        D(sx+sw/2+9,y+232,sw/2-9,50,state.builds.Count+" structures",18,cMuted,1);
        D(sx,y+304,300,28,"Build list",19);
        float bx=sx,by=y+340;
        for(int i=0;i<builds.Length;i++){
            string label=builds[i]+"  "+Cash(prices[i]);
            if(bx+Wd(label,14)+28>sx+sw){bx=sx;by+=44;}
            Chip(ref bx,by,label,false,14,cCream,false,false);
        }
    }
    // ---------- Hot Tips ----------
    void HotTips(float x,float y,float w){
        float sx=x+24,sw=w-48;
        Slab(sx,y,sw,96,cSun,18,3,4);
        AppArt(sx+12,y+10,76,5);
        D(sx+100,y+6,sw-116,32,"The Auremont thing",21);
        Txt(sx+100,y+36,sw-116,56,"Originals fetch $2,400–4,800. Most are $35 fakes. Pine Pawn pays $120 blind or checks it for $150.",13,cLine,roundFont,3,true);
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
        TabCard(x,y,w,h,"CURRENT GIG",cSky);
        bool running=state.activeRun>0;
        int idx=running?state.RunIndex:System.Array.FindIndex(Runs,r=>!state.RunPaid(System.Array.IndexOf(Runs,r)));
        Round(x+18,y+24,w-36,112,cLine,14);
        Round(x+21,y+27,w-42,106,"2b4a6e",11);
        Round(x+21,y+90,w-42,43,"23405f",11);
        for(int i=0;i<5;i++)Round(x+40+i*80,y+104,46,6,"f3d56b",3,.7f);
        string title,route,note,fee;Vector3 target;string targetName;int icon;
        if(idx>=0){
            var job=Runs[idx];
            int stop=running?state.NextNeighbor:job.start;
            title=job.title;fee=Cash(job.fee);
            route=job.Route.Replace("   /   "," → ")+"  ·  3 stops";
            note=running?(state.TipLeft>0?"tip +"+Cash(job.tip)+" if you hurry":"next stop: "+NeighborNames[stop]):"talk to "+NeighborNames[stop]+" to start";
            target=NeighborSites[stop];targetName="Meet "+NeighborNames[stop];icon=-1;
        }else{
            title="Special order";fee=Cash(state.Reward);
            route="Pine Pawn wants a "+Title(new Find{kind=state.job});
            note="runs are done. back tomorrow";
            target=Pawn;targetName="Pine Pawn";icon=state.job;
        }
        Icon(x+w/2-52,y+28,104,icon);
        D(x+22,y+142,w-150,40,title,26);
        D(x+w-140,y+142,118,40,fee,28,cLeafDk,2);
        B(x+22,y+180,w-44,22,route,14,cMuted);
        Note(x+22,y+204,w-44,note,15,cBerry,-2);
        float bw=(w-60)/2;
        if(ToonBtn(x+22,y+240,bw,52,"View on Map",cPaper,17)){marker=target;markerName=targetName;ScreenPage("map");}
        if(ToonBtn(x+38+bw,y+240,bw,52,"Let's go!",cSun,19))Track(targetName,target);
    }
    void Opportunities(float x,float y,float w,float h){
        Slab(x,y,w,h,cCream,22,4,7);
        D(x+22,y+12,w,36,"Today's Opportunities",22);
        Note(x+w-170,y+18,150,"act fast, think later",12,cMuted,-2,2);
        var ops=new List<(string title,string desc,int art,string fill,bool hot,Vector3 at,string name)>();
        bool lead=state.finds.Exists(o=>o.kind==state.job&&!o.bag&&!o.cargo);
        ops.Add(("Special Order · Pine Pawn","Wants a "+Title(new Find{kind=state.job})+". Pays "+Cash(state.Reward)+".",3,AppFills[2],lead,Pawn,"Pine Pawn"));
        var watch=state.finds.FirstOrDefault(o=>o.Watch&&o.source>0);
        if(watch!=null)ops.Add(("Rare Find · "+BinNames[watch.source-1],"Someone dumped an Auremont. Real? Maybe.",5,AppFills[7],true,watch.pos,BinNames[watch.source-1]));
        int best=-1,count=0;
        for(int b=0;b<Bins.Length;b++){int c=state.finds.Count(o=>o.source==b+1);if(c>count){count=c;best=b;}}
        if(best>=0)ops.Add(("Free Pile · "+BinNames[best],count+" things up for grabs. Worth "+Cash(state.finds.Where(o=>o.source==best+1).Sum(o=>o.Price))+".",2,AppFills[3],count>=3,Bins[best],BinNames[best]));
        if(!state.owned)ops.Add(("Real Estate · Harbor View","Lot 07 for $800. Empires start small.",4,AppFills[6],false,Lot,"Lot 07"));
        ops.Add(("Lucky Gull · Downtown","Feeling lucky? (Don't.)",1,AppFills[5],false,Table,"Lucky Gull"));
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
