using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static Goods;
using static Scenery;
using static TownState;
using static UnityEngine.Mathf;

// PEOPLE owner. The phone apps added in 0.8: contacts, moving work, property, business, goals and news.
// Every row ends in something to do: a mark on the map or a request to the host.
public partial class Harbor {
    int workTab,landTab;
    // Pill with segments, shared by every app that has more than one list.
    bool Segments(float x,float y,float w,string[] tabs,ref int on){
        int was=on;
        Round(x-3,y-3,w+6,50,cLine,25);Round(x,y,w,44,cCream2,22);
        float sw=(w-12)/tabs.Length;
        for(int i=0;i<tabs.Length;i++){
            float tx=x+6+i*sw;var r=new Rect(tx,y+5,sw,34);
            if(on==i){Round(tx-2.5f,y+2.5f,sw+5,39,cLine,20);Round(tx,y+5,sw,34,Tone(cSun,.85f),17);Round(tx,y+5,sw,31,cSun,17);}
            D(tx,y+3,sw,36,tabs[i],tabs.Length>4?14:17,on==i?cLine:cMuted,1);
            if(GUI.Button(r,"",GUIStyle.none)&&on!=i){Sound();on=i;listScroll=0;}
        }
        return was!=on;
    }
    int Scrolled(Rect area,int rows,int visible){
        var ev=Event.current;
        if(ev.type==EventType.ScrollWheel&&area.Contains(ev.mousePosition)){listScroll+=ev.delta.y>0?1:-1;ev.Use();}
        if(Press(KeyCode.S)||Press(KeyCode.DownArrow))listScroll++;
        if(Press(KeyCode.W)||Press(KeyCode.UpArrow))listScroll--;
        return listScroll=Clamp(listScroll,0,Max(0,rows-visible));
    }
    string Metres(Vector3 at)=>RoundToInt(Distance(at))+" m";
    // Longest prefix that fits, so a long name can never leave its box.
    string Fit(string s,int size,float w,bool body=false){
        float W(string q)=>body?Wd(q,size,roundFont):Wd(q,size);
        if(W(s)<=w)return s;
        while(s.Length>1&&W(s+"...")>w)s=s.Substring(0,s.Length-1);
        return s.TrimEnd()+"...";
    }

    // ---------- contacts ----------
    static readonly (string word,string fill)[] Feelings={("Holding a grudge","ff6b5e"),("Annoyed","ff9068"),("Wary","fcc08a"),("Neutral","e9dfc9"),("Friendly","cdf0a8"),("Likes you","8fe07c"),("Good friend","3fbf5c")};
    (string place,Vector3 at,bool known) WhereIs(int memory){
        var p=memory<100?People.All.FirstOrDefault(q=>q.id==memory):null;
        if(p==null){var a=Someone(memory);return a?(Borough.Area(a.transform.position),a.transform.position,true):("Out of town",pos,false);}
        int i=Array.IndexOf(People.Clerks,p.key);
        if(i>=0)return (StoreNames[i],Desks[i],true);
        i=Array.IndexOf(People.Neighbors,p.key);
        if(i>=0)return (Borough.Area(NeighborSites[i]),NeighborSites[i],true);
        i=Array.IndexOf(People.Regulars,p.key);
        if(i>=0){var o=state.orders.Find(q=>q.who==i&&q.accepted);return o!=null?("Waiting at "+Meets[o.spot].name,Meets[o.spot].at,true):("Texts when they need something",pos,false);}
        i=Array.IndexOf(People.Sellers,p.key);
        if(i>=0&&i<YardSites.Length)return (YardNames[i]+"  ·  "+YardHours(i),YardSites[i],true);
        return p.key switch{"abe"=>(Names.Pawn,Pawn,true),"silas"=>("Camp  ·  "+Borough.Area(Poacher),Poacher,true),"marge"=>("Fish stall by the pier",FishStall,true),"ranger"=>(BinNames[7],city.ranger?city.ranger.home:Bins[7],true),_=>("On patrol",pos,false)};
    }
    // Everybody the crew has met, best friends first. Whoever waits for the current delivery
    // comes before them, met or not, because that is who the player is looking for.
    List<Regard> ContactRows(){
        var rows=state.regards.OrderBy(r=>r.who>=100).ThenByDescending(r=>r.mood).ThenBy(r=>r.who).ToList();
        if(state.NextNeighbor>=0){
            int id=People.Of(People.Neighbors[state.NextNeighbor]).id;
            var next=rows.Find(r=>r.who==id)??new Regard{who=id};
            rows.Remove(next);rows.Insert(0,next);
        }
        return rows;
    }
    void ContactsApp(float x,float y,float w){
        float sx=x+24,sw=w-48;
        var known=ContactRows();
        int named=People.All.Count(p=>p.id<100),met=state.regards.Count(r=>r.who<100),strangers=state.regards.Count-met;
        D(sx,y-6,sw,28,met+" of "+named+" locals met",18);
        B(sx,y-6,sw,28,strangers>0?strangers+(strangers==1?" stranger":" strangers"):"",14,cMuted,2);
        const int show=5;
        int from=Scrolled(new Rect(sx,y+32,sw,show*92),known.Count,show);
        if(known.Count==0)Note(sx+10,y+50,sw-20,"nobody yet. walk up to someone and press E",18,cMuted,-2);
        for(int k=from;k<Min(known.Count,from+show);k++){
            var r=known[k];float ry=y+32+(k-from)*92;
            var p=r.who<100?People.All.FirstOrDefault(q=>q.id==r.who):null;
            if(r.who<100&&p==null)continue;
            var look=p?.look??global::Look.Street(Seed(r.who));
            var (place,at,here)=WhereIs(r.who);
            int site=p==null?-1:Array.IndexOf(People.Neighbors,p.key);
            var (gig,run)=state.LeadFor(site);
            bool waiting=gig==Lead.Waiting,offer=gig==Lead.Offer;
            Slab(sx,ry,sw,80,waiting?"ffffff":cPaper,16,3,waiting?5:3);
            Round(sx+9,ry+8,64,64,cLine,14);Round(sx+12,ry+11,58,58,"f3e6c8",11);
            var face=city.Portrait(look.Code);
            if(face)GUI.DrawTexture(new Rect(sx+12,ry+11,58,58),face,ScaleMode.ScaleAndCrop,false,0,Color.white,0,11);
            string name=p?.name??People.Name(Seed(r.who));
            D(sx+86,ry+3,220,28,name,20);
            var f=Feelings[Clamp(r.mood,-3,3)+3];
            float cx=sx+86+Wd(name,20)+14;
            Chip(ref cx,ry+5,f.word,false,12,f.fill,false,false);
            int desk=p==null?-1:Array.IndexOf(People.Clerks,p.key);
            string perk=desk>=0&&r.mood>=2?"  ·  10% off":desk>=0&&r.mood<=-2?"  ·  charges you extra":"";
            if(waiting||offer)B(sx+86,ry+36,sw-206,20,Fit(waiting?"Waiting for you  ·  "+Runs[run].title:"Has a run  ·  "+Runs[run].title+"  ·  "+Cash(Runs[run].fee),14,sw-206,true),14,waiting?cBerry:cLeafDk);
            else B(sx+86,ry+36,sw-206,20,Fit((p?.role??People.All.FirstOrDefault(q=>q.key==People.TraitName(Seed(r.who))).role)+perk,14,sw-206,true),14,"4a4050");
            B(sx+86,ry+56,sw-206,20,Fit(place+(here?"  ·  "+Metres(at):""),13,sw-206,true),13,cMuted);
            // "Meet" pins move on with the run, plain pins stay where the player put them.
            if(here&&ToonBtn(sx+sw-104,ry+20,90,38,waiting?"Meet":"Mark",waiting?cLeaf:cSun,15)){
                if(waiting||offer)TrackNeighbor(site);else Track(name,at);
            }
        }
        if(known.Count>show)B(sx,y+32+show*92-6,sw,22,(from+1)+" to "+Min(known.Count,from+show)+" of "+known.Count,13,cMuted,1);
    }

    // ---------- work: moving furniture ----------
    static string Left(float hours)=>hours<=0?"late":hours<1?RoundToInt(hours*60)+" min left":FloorToInt(hours)+" h "+FloorToInt(hours%1*60)+" min left";
    void WorkApp(float x,float y,float w){
        float sx=x+24,sw=w-48;
        Segments(sx,y-6,sw,new[]{"Moving","Deliveries","Odd jobs","Photos","Roadside"},ref workTab);
        if(workTab==2){SideApp(x,y+56,w);return;}
        if(workTab==1){GigsApp(x,y+56,w);return;}
        if(workTab==3){PhotoDesk(x,y+60,w);return;}
        if(workTab==4){RoadsideApp(x,y+60,w);return;}
        y+=60;
        bool on=state.move>0;
        if(state.movePay==0){
            Note(sx+10,y+16,sw-20,"nobody is moving today. check again later",18,cMuted,-2);
            return;
        }
        var a=Addresses[state.moveFrom];var b=Addresses[state.moveTo];
        var load=state.heavy.Where(h=>h.job==1).ToList();
        int inBed=load.Count(h=>h.cargo);
        Slab(sx,y,sw,300,on?"ffffff":cPaper,18,3,on?5:3);
        Round(sx+12,y+16,7,60,on?cLeaf:cSun,4);
        D(sx+32,y+10,sw-190,36,on?"Moving job":"Someone is moving house",23);
        B(sx+32,y+46,sw-60,24,on?load.Count+(load.Count==1?" piece left":" pieces left")+(inBed>0?"  ·  "+inBed+" in the truck":""):"Two or three heavy pieces. Pays for each one.",15,cMuted);
        D(sx+sw-160,y+10,144,36,Cash(state.movePay),26,cLeafDk,2);B(sx+sw-160,y+46,144,22,"a piece",13,cMuted,2);
        for(int i=0;on&&i<load.Count&&i<4;i++)JobPicture(sx+178+i*50,y+8,44,"heavy"+load[i].kind);
        // the route
        for(int i=0;i<2;i++){
            float ry=y+92+i*70;var place=i==0?a:b;
            Round(sx+14,ry,sw-28,58,cLine,14);Round(sx+17,ry+3,sw-34,52,i==0?"fff4d6":"e4f4e0",12);
            Glyph(i==0?"box":"house",sx+30,ry+15,28,cLine,i==0?"fff4d6":"e4f4e0");
            B(sx+72,ry+6,200,20,i==0?"Pick up":"Drop off at the door",13,cMuted);
            D(sx+72,ry+22,sw-240,30,Fit(place.name,19,sw-240),19);
            if(ToonBtn(sx+sw-138,ry+10,110,36,"Mark  "+Metres(place.at),cCream,14))Track(place.name,place.at);
        }
        if(on){
            float t=state.moveUntil-state.Now;
            Meter(sx+16,y+244,sw-32,14,Clamp01(t/9),t<2?cBerry:cSun);
            B(sx+16,y+262,sw-32,24,Left(t)+"  ·  Scratches lower the pay",14,t<2?cBerry:cMuted);
        }else{
            if(ToonBtn(sx+16,y+238,sw-32,48,"Take the job",cLeaf,20)){Request("move-take");Aimed(a.name,a.at);}
        }
        float hy=y+318;
        string[] how=on?new[]{"Grab a piece with E. A friend can take the other end.","Back at the tailgate, press G to load it. R straps it down.","Slow in the bends. Whatever slides out still counts, dented."}
            :new[]{"The pickup bed holds three heavy pieces.","Alone you drag them. With two of you it goes much faster.","Finish everything and you get half a piece extra as a tip."};
        for(int i=0;i<3;i++){Dot(sx+16,hy+16+i*32,20,cSun,2.5f);D(sx+6,hy+5+i*32,20,20,(i+1).ToString(),12,cLine,1);B(sx+36,hy+i*32,sw-40,30,how[i],14,"4a4050");}
        B(sx,hy+104,sw,24,state.moves+(state.moves==1?" job":" jobs")+" finished so far",14,cMuted,1);
    }
    void Aimed(string name,Vector3 at){marker=at;markerName=name;}

    // ---------- property and business ----------
    void LandApp(float x,float y,float w){
        float sx=x+24,sw=w-48;
        Segments(sx,y-6,sw,new[]{"Property","Business"},ref landTab);
        y+=58;
        if(landTab==1){Businesses(sx,y,sw);return;}
        var rows=new (string name,int price,bool mine,string text,Vector3 at,string next,string fill)[]{
            (Names.Lot,LotPrice,state.owned,"Build on it. A workbench repairs, a shed doubles your bag.",Lot,state.owned?state.builds.Count+(state.builds.Count==1?" thing":" things")+" built  ·  B to build":"Buy it at the gate","c99efc"),
            (Deeds[0].name,Deeds[0].price,state.Owns(0),Deeds[0].blurb,House,state.Owns(0)?state.pots.Count+" grow pots in use":"Buy it at the door","fcc08a"),
            (Deeds[1].name,Deeds[1].price,state.Owns(1),Deeds[1].blurb,Warehouse,state.Owns(1)?state.finds.Count(o=>o.source==Shelf)+" of "+ShelfSpace+" shelves full":"Buy it at the door","9ec9f5")};
        for(int i=0;i<3;i++){
            var r=rows[i];float ry=y+i*121;
            Slab(sx,ry,sw,110,cPaper,18,3,3);
            Slab(sx+14,ry+13,84,84,r.fill,16,3,3);
            if(i==0)AppArt(sx+18,ry+17,76,4);else Glyph(i==1?"house":"box",sx+34,ry+33,44,cLine,r.fill);
            D(sx+116,ry+5,sw-240,32,r.name,21);
            float cw=Wd(r.mine?"Yours":Cash(r.price),15)+28,cx=sx+sw-cw-14;
            Chip(ref cx,ry+8,r.mine?"Yours":Cash(r.price),false,15,r.mine?cLeaf:state.wallet>=r.price?cSun:cCream2,false,false);
            Txt(sx+116,ry+42,sw-132,24,Fit(r.text,13,sw-134,true),13,"4a4050",roundFont,0,false);
            B(sx+116,ry+73,sw-240,24,r.next,14,r.mine?cLeafDk:cMuted);
            if(ToonBtn(sx+sw-112,ry+68,98,34,"Mark",cCream,14))Track(r.name,r.at);
        }
        D(sx,y+364,sw,26,"What you can build",16,cMuted);
        float bx=sx,by=y+392;
        for(int i=0;i<builds.Length;i++){
            string label=builds[i]+"  "+Cash(prices[i]);
            if(bx+Wd(label,11)+28>sx+sw){bx=sx;by+=33;}
            Chip(ref bx,by,label,false,11,state.owned&&state.wallet>=prices[i]?cCream:"ece2cf",false,false);
        }
    }
    void Businesses(float sx,float y,float sw){
        int running=Enumerable.Range(0,Ventures.Length).Count(i=>state.Venture(i).level>0);
        for(int i=0;i<Ventures.Length;i++){
            var v=Ventures[i];var s=state.Venture(i);float ry=y+i*112;bool mine=s.level>0;
            Slab(sx,ry,sw,102,mine?"ffffff":cPaper,16,3,mine?5:3);
            D(sx+18,ry+5,sw-200,30,v.name,20);
            if(mine)for(int k=0;k<3;k++)Dot(sx+30+Wd(v.name,20)+k*18,ry+21,13,k<s.level?cSun:cCream2,2.5f);
            if(mine){
                bool dry=s.supply<=0;
                B(sx+18,ry+36,120,20,"Stock",13,cMuted);Meter(sx+68,ry+41,130,12,s.supply/100,dry?cBerry:s.supply<25?cOrange:cLeaf);
                B(sx+216,ry+36,60,20,"Till",13,cMuted);Meter(sx+250,ry+41,110,12,s.till/state.TillCap(i),cSun);D(sx+368,ry+32,70,28,Cash(FloorToInt(s.till)),16,cLeafDk);
                string next=dry?"Out of "+v.supply+". Bring a supply pallet":s.till>=state.TillCap(i)*.6f?"The till is filling up. Go and empty it":s.supply<25?"Running low on "+v.supply:s.level<3?"Upgrade for "+Cash(state.VenturePrice(i))+" to earn more":"Running well";
                B(sx+18,ry+66,sw-140,24,Fit(next,14,sw-140,true),14,dry?cBerry:"4a4050");
            }else{
                B(sx+18,ry+36,sw-40,20,"Earns about "+Cash(RoundToInt(v.hourly*17))+" a day. Needs "+v.supply+".",14,"4a4050");
                B(sx+18,ry+66,sw-140,24,state.wallet>=state.VenturePrice(i)?"You can afford it. Go there to buy":Cash(state.VenturePrice(i)-state.wallet)+" short",14,state.wallet>=state.VenturePrice(i)?cLeafDk:cMuted);
                D(sx+sw-140,ry+5,124,30,Cash(state.VenturePrice(i)),20,cLeafDk,2);
            }
            if(ToonBtn(sx+sw-112,ry+60,98,32,"Mark",cCream,14))Track(v.name,v.at);
        }
        B(sx,y+4*112+2,sw,24,running==0?"The food cart is the cheapest way to start.":running+" of 4 running  ·  Supply pallets come from the freight yard",14,cMuted,1);
    }

    // ---------- goals ----------
    // Where the next goal is worked on, so the button can point somewhere real.
    (string how,string name,Vector3 at) Hint(string goal)=>goal switch{
        "Sell your first find"=>("Search a crate, carry something to "+Names.Pawn+", sell it.",Names.Pawn,Pawn),
        "Buy a field bag at Bayview Market"=>("$135 at the counter. Three more slots.",StoreNames[0],Desks[0]),
        "Harvest and sell one bag"=>("Seeds and pots are at Cedar Garden Supply. The camper has light.",StoreNames[9],Desks[9]),
        "Finish a moving job"=>("Take one in the Work app and bring the pickup.",Addresses[state.moveFrom].name,Addresses[state.moveFrom].at),
        "Sleep a full night"=>("Your bed is in the camper.","Camper",Bed),
        "Have $1,000 in hand"=>("The special order at "+Names.Pawn+" pays best early on.",Names.Pawn,Pawn),
        "Buy the lot on Summit Lane"=>(Cash(LotPrice)+" at the gate.",Names.Lot,Lot),
        "Restore and sell a project car"=>("Keller Motors has the list. Tow it home and work on it.",StoreNames[11],Desks[11]),
        "Open your first business"=>("The Pier Food Cart is the cheapest.",Ventures[3].name,Ventures[3].at),
        "Reach 24 street reputation"=>("Fill orders, help people, keep promises.",StoreNames[9],Desks[9]),
        "Buy the Dock Road warehouse"=>(Cash(Deeds[1].price)+" at the door.",Deeds[1].name,Warehouse),
        "Buy the Millbrook bungalow"=>(Cash(Deeds[0].price)+" at the door.",Deeds[0].name,House),
        "Flip five cars"=>(state.flips+" sold so far.",StoreNames[11],Desks[11]),
        _=>("Check the Property app for what is left to buy.",Names.Pawn,Pawn)};
    void GoalsApp(float x,float y,float w){
        float sx=x+24,sw=w-48;
        var next=state.NextGoal;var hint=Hint(next.text);bool all=state.GoalsDone==Goals.Length;
        Slab(sx,y-6,sw,132,cSun,18,3,5);
        B(sx+20,y+2,200,22,"Next step",14,"6b4a10");
        D(sx+20,y+20,sw-40,36,Fit(next.text,24,sw-40),24);
        Txt(sx+20,y+56,sw-40,24,hint.how,14,cLine,roundFont,0,false);
        if(!all&&ToonBtn(sx+20,y+84,150,34,"Mark on map",cCream,15))Track(hint.name,hint.at);
        B(sx+190,y+88,sw-210,26,state.GoalsDone+" of "+Goals.Length+" done",14,"6b4a10",2);
        // Four stages as a road, then the list for the stage you are in.
        int stage=next.stage;float cw=(sw-30)/4;
        for(int i=0;i<4;i++){
            float cx=sx+i*(cw+10);int total=Goals.Count(g=>g.stage==i),done=Goals.Count(g=>g.stage==i&&g.done(state));
            string fill=done==total?cLeaf:i==stage?"ffffff":cCream2;
            Slab(cx,y+142,cw,58,fill,13,3,i==stage?5:3);
            D(cx,y+144,cw,28,Stages[i],14,i>stage?cMuted:cLine,1);
            B(cx,y+170,cw,22,done+" / "+total,13,i>stage?cMuted:cLine,1);
        }
        int k=0;
        foreach(var g in Goals.Where(g=>g.stage==stage)){
            bool done=g.done(state);float ry=y+216+k++*48;
            Slab(sx,ry,sw,40,done?"e4f4e0":cPaper,12,2.5f,2);
            Dot(sx+24,ry+20,24,done?cLeaf:cCream2,2.5f);if(done)Glyph("check",sx+15,ry+11,18,cLine,cLeaf);
            D(sx+48,ry,sw-60,38,g.text,16,done?cMuted:cLine);
        }
    }

    // ---------- news ----------
    void NewsApp(float x,float y,float w){
        float sx=x+24,sw=w-48;var t=state.Happening;
        string[] kind={"Quiet day","Power cut","Storm warning","Lost freight","Collector in town","Bear in the park","Car meet"};
        string[] tones={cCream2,cSun,cSky,cOrange,cPink,cBerry,cTeal};
        string f=tones[(int)t];
        Slab(sx,y-6,sw,158,f,18,3,5);
        B(sx+20,y+2,sw-40,22,"Pinebay Courier  ·  Day "+state.day,14,Dark(f)?cCream:"4a4050");
        D(sx+20,y+22,sw-40,38,kind[(int)t],27,Dark(f)?cCream:cLine);
        Txt(sx+20,y+62,sw-40,44,t==Trouble.None?"Nothing on fire. People are out, shops are open, and prices are normal.":state.headline,15,Dark(f)?cCream:cLine,roundFont,3,true);
        if(t!=Trouble.None){
            float left=state.troubleUntil-state.Now;
            B(sx+20,y+112,200,26,Left(left),14,Dark(f)?cCream:"4a4050");
            var at=t==Trouble.LostFreight||t==Trouble.Bear?state.troubleAt:t==Trouble.CarMeet?Desks[11]:Pawn;
            if(t is Trouble.LostFreight or Trouble.Bear or Trouble.CarMeet or Trouble.Collector&&ToonBtn(sx+sw-170,y+108,150,34,"Mark on map",cCream,14))Track(t==Trouble.LostFreight?"Lost crate":t==Trouble.Bear?GreenNames[0]:t==Trouble.CarMeet?StoreNames[11]:Names.Pawn,at);
        }
        var items=new List<(string glyph,string fill,string title,string text,string name,Vector3 at)>{
            ("tag",cSun,Names.Pawn+" is looking","A "+Title(new Find{kind=state.job})+", any condition. "+Cash(state.Reward)+".",Names.Pawn,Pawn),
            ("chart",cTeal,"Markets",state.news,"",pos)};
        if(state.frontPage!="")items.Insert(0,("camera",cBerry,"Front page",state.frontPage+". Your picture, "+Cash(state.frontPay)+".","",pos));
        if(state.CallCar is {state:3} stuck)items.Insert(0,("wrench",cOrange,StrandedOf(state).name+" broke down",Addresses[state.callAt].name+". A tow pays "+Cash(state.callPay)+".",Addresses[state.callAt].name,stuck.pos));
        for(int i=0;i<YardSites.Length;i++)items.Add(("house",cPink,YardNames[i],(state.hour<YardOpen(i)?"Opens later. ":state.hour<YardClose(i)?"Open now. ":"Over for today. ")+YardHours(i),YardNames[i],YardSites[i]));
        var car=state.wrecks.Where(q=>q.state==0).OrderBy(Asking).FirstOrDefault();
        if(car!=null)items.Add(("truck",cSky,"Project car for sale",TownState.Cars[car.model].name+", "+Cash(Asking(car))+". Needs work.","Wreck yard",car.pos));
        int show=Min(5,items.Count),from=Scrolled(new Rect(sx,y+168,sw,360),items.Count,5);
        for(int i=from;i<Min(items.Count,from+show);i++){
            var n=items[i];float ry=y+168+(i-from)*70;
            Slab(sx,ry,sw,60,cPaper,14,3,3);
            Slab(sx+12,ry+11,38,38,n.fill,10,2.5f,0);Glyph(n.glyph,sx+20,ry+19,22,cLine,n.fill);
            D(sx+64,ry+2,sw-160,28,n.title,17);
            Txt(sx+64,ry+27,sw-(n.name==""?76:170),28,Fit(n.text,13,sw-(n.name==""?80:174),true),13,"4a4050",roundFont,0,false);
            if(n.name!=""&&ToonBtn(sx+sw-96,ry+12,82,34,"Mark",cCream,14))Track(n.name,n.at);
        }
    }
}
