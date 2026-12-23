using System.Linq;
using UnityEngine;
using static Goods;
using static Scenery;
using static TownState;
using static UnityEngine.Mathf;

// CORE owner. Conversation-style pages for the camper, project cars, businesses, property and the shelves,
// plus the small pieces of HUD the new systems need.
public partial class Harbor {
    bool StreetPage(string p){
        switch(p){
            case "halt":HaltPage();return true;
            case "sleep":SleepPage();return true;
            case "table":TablePage();return true;
            case "wreck":WreckPage();return true;
            case "venture":VenturePage();return true;
            case "shift":ShiftPage();return true;
            case "auction":AuctionPage();return true;
            case "deed":DeedPage(selected==1?1:0);return true;
            case "shelf":if(state.Owns(1))ShelfPage();else DeedPage(1);return true;
        }
        return false;
    }
    int packPick;
    void TablePage(){
        if(state.buds[packPick]+state.bags[packPick]==0)for(int i=0;i<3;i++)if(state.buds[i]+state.bags[i]>0)packPick=i;
        int s=packPick;var strain=Strains[s];
        Dialogue("Packing table","Camper",state.buds.Sum()==0&&state.BagTotal==0?"Clean table, empty jars. Something has to grow first.":
            "Weighed bags are worth more. Doing it by eye is faster and everyone can tell.");
        InfoCard(strain.name.ToUpperInvariant(),cLeaf);
        float ox=884,oy=InfoTop();
        D(ox+26,oy+16,200,30,"Loose",16,cMuted);D(ox+26,oy+40,120,56,state.buds[s].ToString(),46);
        D(ox+166,oy+16,200,30,"Bagged",16,cMuted);D(ox+166,oy+40,120,56,state.bags[s].ToString(),46,cLeafDk);
        D(ox+306,oy+16,160,30,"Quality",16,cMuted);D(ox+306,oy+40,160,56,state.grade[s]==0?"–":state.grade[s]+"%",38);
        Meter(ox+26,oy+110,424,14,state.grade[s]/100f,cLeaf);
        B(ox+26,oy+134,424,40,"Street price "+Cash(state.StreetPrice(s))+"   ·   "+state.baggies+" zip bags   ·   "+state.papers+" papers",15,cMuted);
        bool any=state.buds[s]>0&&state.baggies>0;
        if(Choice("Weigh one out","+ quality",any,KeyCode.E))Skill("Hold the scale steady",1,1.25f,.11f,"seed","scrape",lost=>{Request("pack",s,lost==0?V(1,0,0):default);ScreenPage("table");});
        if(Choice("Bag everything by eye","- quality",any))Request("pack",s);
        if(Choice("Roll three joints","1 bag",state.papers>=3&&state.BagTotal>0)){Request("roll");PlayAt("seed",pos+Vector3.up,.6f);}
        if(Choice("Next strain","",Enumerable.Range(0,3).Count(i=>state.buds[i]+state.bags[i]>0)>1))do packPick=(packPick+1)%3;while(state.buds[packPick]+state.bags[packPick]==0);
    }
    static readonly (string verb,int need,float pace,string good,string bad)[] Labour={
        ("Torque the engine",4,1.05f,"wrench","scrape"),("Seat the tires",3,1.2f,"wrench","thud"),("Pull the dents",4,1.35f,"put_metal","scrape"),("Lay down the paint",3,.8f,"spray","scrape")};
    void WreckPage(){
        var w=state.wrecks.Find(q=>q.id==selected);
        if(w==null||Distance(w.pos)>6){ScreenPage("");return;}
        if(state.OnCall(w)){CallPage(w);return;}
        var car=TownState.Cars[w.model];bool keller=(w.pos-Desks[11]).magnitude<30;
        int worst=Enumerable.Range(0,4).OrderBy(i=>w[i]).First();
        Dialogue(car.name,w.state==0?"For sale":w.state==2?"On the hitch":"Yours",
            w.state==0?new[]{"The engine turns over, technically. So does a rolling pin.","One of the tires is older than you.","The doors close. Not all at once.","Three colors of paint. None of them on purpose."}[worst]:
            w.state==2?"The nose follows the hitch and the tail follows its own ideas. Take corners wide.":
            keller?"Keller Motors is right here. Sell it as it stands or keep working on it.":"Every finished job adds value. Bigger cars eat more parts.");
        InfoCard(w.state==0?"ASKING "+Cash(Asking(w)):"WORTH "+Cash(Value(w)),w.state==0?cSun:cLeaf);
        float ox=884,oy=InfoTop();
        for(int i=0;i<4;i++){
            float y=oy+18+i*36;
            D(ox+26,y-4,130,28,PartNames[i],17);Meter(ox+160,y+3,190,14,w[i]/100f,w[i]>=100?cLeaf:w[i]<30?cBerry:cSun);
            D(ox+362,y-4,96,28,w[i]>=100?"Done":PartsFor(w,i)+" parts",15,w[i]>=100?cLeafDk:cMuted,2);
        }
        B(ox+26,oy+162,424,24,"Finished it sells for about "+Cash(car.full)+"   ·   you have "+state.parts+" parts",14,cMuted);
        if(w.state==0){
            if(Choice("Buy it",Cash(Asking(w)),state.wallet>=Asking(w),KeyCode.E))Request("wreck-buy",w.id);
            if(Choice("Leave it"))ScreenPage("");
            return;
        }
        if(w.state==2){if(Choice("Unhitch","",true,KeyCode.E)){Request("unhitch",w.id);ScreenPage("");}return;}
        int todo=Enumerable.Range(0,4).Where(i=>w[i]<100).DefaultIfEmpty(-1).First();
        if(todo>=0){
            var job=Labour[todo];int id=w.id;
            if(Choice(job.verb,PartsFor(w,todo)+" parts",state.parts>=PartsFor(w,todo),KeyCode.E))
                Skill(job.verb,job.need,job.pace,.12f,job.good,job.bad,lost=>Request("mend",id*10+todo));
        }
        if(Choice("Hitch it to the pickup")){Request("hitch",w.id);PlayAt("hitch",w.pos,.9f);ScreenPage("");}
        if(Choice(keller?"Sell to Keller Motors":"Sell at Keller Motors",Cash(RoundToInt(Value(w)*(state.Happening==Trouble.CarMeet?1.33f:1))),keller)){Request("wreck-sell",w.id);ScreenPage("");}
        if(Choice("Leave it"))ScreenPage("");
    }
    void VenturePage(){
        int i=Clamp(selected,0,Ventures.Length-1);var b=Ventures[i];var v=state.Venture(i);
        if(Distance(b.at)>7){ScreenPage("");return;}
        Dialogue(b.name,v.level==0?"For sale":"Level "+v.level,v.level==0?"The owner wants out and leaves the stock behind. It earns while you sleep, as long as somebody keeps it supplied.":
            v.supply<=0?"Shut. It ran out of "+b.supply+" and nobody buys an empty shelf.":v.supply<25?"Running low on "+b.supply+". Bring a pallet from Dockside Freight.":"Ticking over nicely. The till fills up until you empty it.");
        InfoCard(v.level==0?Cash(state.VenturePrice(i)):"TILL "+Cash(FloorToInt(v.till)),v.level==0?cSun:cLeaf);
        float ox=884,oy=InfoTop();
        D(ox+26,oy+18,240,28,"Income per hour",16,cMuted);D(ox+300,oy+14,150,34,Cash(RoundToInt(b.hourly*Max(1,v.level))),24,cLeafDk,2);
        D(ox+26,oy+54,240,28,"Stock",16,cMuted);Meter(ox+160,oy+62,290,14,v.supply/100,v.supply<25?cBerry:cTeal);
        D(ox+26,oy+90,240,28,"Till",16,cMuted);Meter(ox+160,oy+98,290,14,v.till/state.TillCap(i),cSun);
        B(ox+26,oy+126,424,54,"One pallet adds 60% stock. Set it down by the door. It takes two people or a lot of dragging.",15,cMuted);
        if(v.level>0&&Choice("Empty the till",Cash(FloorToInt(v.till)),v.till>=1,KeyCode.E))Request("collect",i);
        if(v.level>0&&Choice(state.Now<v.rest?"Next rush at "+Hour(CeilToInt(v.rest)%24):v.supply<12?"Work the rush":"Work the rush",state.Now<v.rest?"":v.supply<12?"no stock":v.best>0?"best "+v.best:"1 minute",state.ShiftReady(i))){ShiftBegin(i);return;}
        if(Choice(v.level==0?"Buy the business":v.level>=3?"Fully upgraded":"Upgrade to level "+(v.level+1),v.level>=3?"":Cash(state.VenturePrice(i)),v.level<3&&state.wallet>=state.VenturePrice(i),v.level==0?KeyCode.E:KeyCode.None))Request("venture",i);
        if(Choice("Leave"))ScreenPage("");
    }
    void DeedPage(int d){
        var it=Deeds[d];
        if(state.Owns(d)){ScreenPage("");return;}
        Dialogue(it.name,"For sale",it.blurb);
        InfoCard("ASKING PRICE",cSun);
        float ox=884,oy=InfoTop();
        D(ox+26,oy+18,420,64,Cash(it.price),54,cLeafDk);
        B(ox+28,oy+86,420,50,d==0?"Quiet end of town. Nobody asks about the electricity bill.":"Loading door, dry floor, no questions.",16,cMuted);
        if(state.wallet<it.price)Note(ox+26,oy+146,400,"need "+Cash(it.price-state.wallet)+" more",16,cBerry,-2);
        if(Choice("Buy it",Cash(it.price),state.wallet>=it.price,KeyCode.E)){Request("deed",d);ScreenPage("");}
        if(Choice("Not today"))ScreenPage("");
    }
    int shelfFrom;
    void ShelfPage(){
        Backdrop(.5f);
        Slab(120,96,1200,630,cCream,26,4,8);
        D(156,112,600,48,"Dock Road warehouse",34);
        B(158,158,700,24,"Click to move things. The midnight clean-out never touches these shelves.",15,cMuted);
        var bag=state.finds.Where(o=>o.bag).ToList();var kept=state.finds.Where(o=>o.source==Shelf).ToList();
        D(156,196,400,30,"Bag  "+bag.Count+" / "+state.Capacity,20);
        for(int i=0;i<state.Capacity;i++){
            float x=160+i%4*92,y=236+i/4*92;var o=i<bag.Count?bag[i]:null;var r=new Rect(x,y,80,80);
            Tile(x,y,80,o,false,o!=null&&Over(r));
            if(o!=null&&GUI.Button(r,"",GUIStyle.none)){Sound();Request("store",o.id);}
        }
        D(560,196,400,30,"Shelves  "+kept.Count+" / "+ShelfSpace,20);
        D(980,196,300,30,"Worth "+Cash(kept.Sum(o=>o.Price)),18,cLeafDk,2);
        for(int i=0;i<ShelfSpace;i++){
            float x=564+i%8*90,y=236+i/8*92;var o=i<kept.Count?kept[i]:null;var r=new Rect(x,y,80,80);
            Tile(x,y,80,o,false,o!=null&&Over(r));
            if(o!=null&&GUI.Button(r,"",GUIStyle.none)){Sound();Request("unstore",o.id);}
        }
        if(KeyBar(1180,744,"Esc","Leave")==0)ScreenPage("");
    }

    // ---------- HUD ----------
    void StreetHud(){
        float y=Online?66:22;
        void Line(string tag,string text,string col){
            float tw=Wd(tag,13)+18,w=tw+Min(420,Wd(text,14,roundFont))+30;
            Slab(24,y,w,30,cCream,15,2.5f,4);Round(28,y+4,tw,22,col,11);D(28,y+2,tw,22,tag,13,cLine,1);
            Txt(24+tw+14,y,w-tw-20,30,text,14,cLine,roundFont,0,false);y+=38;
        }
        if(page!="build"){
            y=GuideCard(24,y);
            if(state.headline!=""&&state.Happening!=Trouble.None)Line("NEWS",state.headline,cPink);
            for(int i=0;i<4;i++)if(Online&&Talking(i))Line(OnWalkie(i)?"RADIO":"VOICE",i==ownId?"You":CrewName(i),cLeaf);
            if(askWho>=0)Line("Y","Send everyone to bed for "+Abs(askHours)+" h? "+CrewName(askWho)+" is asking",cLeaf);
        }
        float side=128;
        void Gauge(string glyph,float t,string col,string text){
            float w=196;Slab(1412-w,side,w,32,cCream,16,3,4);Glyph(glyph,1412-w+10,side+7,18,cLine,cCream);
            Meter(1412-w+38,side+10,84,11,t,col);D(1412-w+126,side,62,32,text,13,cLine,2);side+=40;
        }
        if(Weary>=Tired-3)Gauge("moon",Weary/Limit,WearyStage>=2?cBerry:cGrape,FloorToInt(Weary)+" h up");
        if(state.heat>=8)Gauge("search",state.heat/100,state.heat>=60?cBerry:cSun,Hunted?"Run!":state.heat>=60?"Wanted":state.heat>=25?"Watched":"Heat");
        if(Driving||page=="build")return;
        HotBar();
        if(selfDown){
            string s=carriedBy>=0?"Space  Wriggle free   "+Max(0,8-wriggle):Online?"Down   ·   a slap gets you up faster":"Down";
            float w=Wd(s,20)+48;Slab(720-w/2,640,w,46,cCream,23,3.5f,5);D(720-w/2,638,w,46,s,20,cLine,1);
        }
        if(Busy){
            float w=460,x=720-w/2,yy=560;
            Slab(x-22,yy-52,w+44,124,cCream,24,3.5f,6);
            D(x,yy-46,w,34,skillName,21,cLine,1);
            Round(x-3,yy-3,w+6,34,cLine,12);Round(x,yy,w,28,"e3d6bb",10);
            float half=skillWidth*(1-.3f*Clamp01(Tremble));
            Round(x+w*Clamp01(skillZone-half),yy,w*(Min(1,skillZone+half)-Clamp01(skillZone-half)),28,cLeaf,8);
            Round(x+w*SkillMark-5,yy-8,10,44,cLine,5);Round(x+w*SkillMark-2.5f,yy-5,5,38,cSun,2);
            KeyTag(x,yy+38,"E",26,cSun);
            for(int i=0;i<skillNeed;i++)Dot(720-(skillNeed-1)*13+i*26,yy+51,14,i<skillGot?cLeaf:cCream2,2.5f);
            for(int i=0;i<4;i++)Dot(x+w-8-i*18,yy+51,9,i<skillLost?cBerry:cCream2,2);
        }
        if(pour>=0)Pull("Watering",pour/1.2f,pour>1.02f?cBerry:pour>.8f?cLeaf:cSky,.8f/1.2f,1.02f/1.2f);
        AnglerHud();
        if(HurlCharge>0)Pull("Throw",HurlCharge,cSun,0,0);
        if(pry>0&&Hauling==null)Pull("Prying",pry,cSun,0,0);
    }
    void Pull(string name,float t,string col,float from,float to){
        float x=560,y=574;Slab(x-16,y-36,352,72,cCream,20,3.5f,5);D(x,y-34,320,28,name,17,cLine,1);
        Meter(x,y,320,18,t,col);
        if(to>0){Round(x+320*from,y-6,3,30,cLine,1);Round(x+320*to,y-6,3,30,cLine,1);}
    }
    void HotBar(){
        int shown=0;for(int i=1;i<8;i++)if(SlotReady(i))shown++;
        if(shown==0)return;
        float x=720-(shown+1)*33,y=738;
        for(int i=0;i<8;i++){
            if(!SlotReady(i))continue;
            bool on=tool==i;float up=on?-6:0;
            Slab(x,y+up,56,50,on?cSun:cCream,13,3,on?6:4);
            string glyph=i==4&&on?new[]{"cig","cig","cig","cup","can"}[pocket]:new[]{"hand","bat","gun","shotgun","cig","bagged","rod","coil"}[i];
            ToolGlyph(glyph,x+12,y+8+up,32,on?cSun:cCream);
            D(x+3,y-2+up,18,18,(i+1).ToString(),12,cMuted,1);
            int n=i==2?state.ammo:i==3?state.shells:i==4&&on?PocketCount(pocket):i==5?state.bags[strainPick]:-1;
            if(n>=0)D(x+24,y+30+up,30,18,n.ToString(),13,cLine,2);
            x+=66;
        }
        string label=tool==0?null:tool==4?PocketName[pocket]+(puffs>0&&pocket<3?"  ·  hold LMB":pocket<3?"  ·  LMB to light":"  ·  LMB to drink"):tool==5?Strains[strainPick].name+"  ·  LMB to offer":tool==6?"Rod  ·  hold LMB to cast":tool==7?"Detector  ·  follow the beeps":tool==2||tool==3?chamber[tool]+" loaded  ·  R reload":null;
        if(label!=null)Txt(420,706,600,24,label,14,cCream,roundFont,1,false);
    }
    void ToolGlyph(string kind,float x,float y,float s,string bg){
        void R(float a,float b,float w,float h,float r=0,string c=cLine)=>Round(x+a*s,y+b*s,w*s,h*s,c,r*s);
        void Spin(float deg,float a,float b,float w,float h,float r,string c=cLine){var m=Tilt(deg,x+(a+w/2)*s,y+(b+h/2)*s);Round(x+a*s,y+b*s,w*s,h*s,c,r*s);GUI.matrix=m;}
        switch(kind){
            case "hand":R(.26f,.4f,.5f,.5f,.16f);for(int i=0;i<4;i++)R(.26f+i*.13f,.1f+Abs(i-1.4f)*.05f,.1f,.42f,.05f);Spin(-38,.08f,.44f,.13f,.36f,.06f);break;
            case "bat":Spin(-45,.02f,.44f,.96f,.09f,.04f);Spin(-45,.42f,.38f,.56f,.2f,.1f);break;
            case "gun":R(.08f,.26f,.84f,.2f,.04f);Spin(14,.12f,.38f,.22f,.46f,.05f);R(.34f,.42f,.2f,.18f,.08f);R(.38f,.45f,.12f,.1f,.04f,bg);break;
            case "shotgun":Spin(-24,.0f,.42f,1,.09f,.03f);Spin(-24,.34f,.5f,.3f,.09f,.03f,"8a5532");Spin(-24,-.02f,.44f,.32f,.2f,.05f,"8a5532");break;
            case "rod":Spin(-52,.0f,.46f,1.02f,.06f,.03f);Spin(-52,.0f,.43f,.3f,.13f,.05f,"8a5532");R(.2f,.62f,.2f,.2f,.1f);R(.84f,.08f,.035f,.5f,.01f);R(.79f,.56f,.13f,.13f,.065f,"d0402f");break;
            case "coil":Spin(52,.06f,.42f,.8f,.08f,.03f);R(.52f,.7f,.44f,.18f,.09f);R(.62f,.75f,.24f,.07f,.035f,bg);R(.1f,.1f,.26f,.2f,.05f,"d9a63a");break;
            case "cig":Spin(-24,.06f,.46f,.72f,.14f,.03f);Spin(-24,.09f,.49f,.66f,.08f,.02f,"ffffff");Spin(-24,.76f,.32f,.12f,.14f,.05f,"ff7a2e");break;
            case "cup":R(.24f,.2f,.52f,.7f,.08f);R(.18f,.12f,.64f,.14f,.05f);R(.28f,.44f,.44f,.22f,.02f,"8a5532");break;
            case "can":R(.28f,.1f,.44f,.8f,.1f);R(.33f,.34f,.34f,.24f,.02f,"f0c23a");break;
            default:R(.2f,.2f,.6f,.7f,.1f);R(.16f,.1f,.68f,.14f,.04f);R(.3f,.42f,.4f,.36f,.14f,cLeaf);break;
        }
    }
}
