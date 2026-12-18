using UnityEngine;
using System.IO;
using System.Linq;
using static Goods;
using static Scenery;
using static TownState;
using System.Collections.Generic;

public partial class Harbor {
    Texture2D cover,gear,appArt;
    Font titleFont,bodyFont;
    const string dark="1d2330",dark2="343c4a",foam="fff8e4",mint="83dbb2",yellow="ffbc39",sub="c5c6c7",coral="ff9068";
    string[] locals={"Maya","Al","Jules","Terry","Jo","Lou","Oscar"};
    string[] tips={"Auremont watches turn up at the ranger cabin. Most are fakes, though.","Repair tools at a workbench before selling them.","Over at Pine Pawn, check the special order first.","New finds wash up by the pier every morning.","A storage shed doubles your bag space.","Put cash in Vault to earn 1% at midnight.","The view from the pier is worth the walk."};
    string[] apps={"Vault","BullStreet","GoMaps","QuickJob","Brickly","WorthIt"};
    string[] pages={"bank","market","map","jobs","land","guide"};
    string[] swatches={"93f9d5","ffdc50","70c7fc","fc7f60","ca9fff","c3fb8d"};
    GUIStyle textStyle;
    void LoadUI(){
        MakeAtlas();MakeWallpaper();
        appArt=Resources.Load<Texture2D>("AppArt");
        cover=Resources.Load<Texture2D>("CoastMenu");gear=Resources.Load<Texture2D>("Gear");
        titleFont=Resources.Load<Font>("Title");bodyFont=Resources.Load<Font>("Body");
    }
    bool IsApp(string p)=>pages.Contains(p);
    void Round(float x,float y,float w,float h,string col,float radius=14,float a=1){
        var c=C(col);c.a=a;
        GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,c,0,radius);
    }
    void Icon(float x,float y,float size,int kind){
        int k=kind==15?5:kind==16?4:kind==17?6:kind<0?15:kind;
        GUI.DrawTextureWithTexCoords(new Rect(x,y,size,size),gear,new Rect(k%4*.25f,.75f-k/4*.25f,.25f,.25f));
    }
    void RectF(float x,float y,float w,float h,string color,float alpha=1){
        var c=C(color);c.a=alpha;GUI.color=c;
        GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);
        GUI.color=Color.white;
    }
    void T(float x,float y,float w,float h,string s,int size=20,string col=foam,bool bold=false,int align=0){
        textStyle.font=bold?titleFont:bodyFont;textStyle.fontSize=size;
        textStyle.normal.textColor=QualitySettings.activeColorSpace==ColorSpace.Linear?C(col).gamma:C(col);
        textStyle.alignment=align==0?TextAnchor.MiddleLeft:align==1?TextAnchor.MiddleCenter:TextAnchor.MiddleRight;
        textStyle.wordWrap=true;
        GUI.Label(new Rect(x,y,w,h),s,textStyle);
    }
    // Chunky sticker button: ink outline, hard drop shadow, condensed caps. Lifts on hover.
    bool Btn(float x,float y,float w,float h,string s,bool active=true,string tint=yellow,int size=19){
        var r=new Rect(x,y,w,h);
        bool over=r.Contains(Event.current.mousePosition);
        float lift=over?-2:0;
        Round(x-2,y+3,w+4,h+3,"05080e",8,.5f);
        Round(x-2,y-2+lift,w+4,h+4,ink,8);
        Round(x,y+lift,w,h,active?(over?"fff1c2":tint):(over?"4a5469":dark2),6);
        if(active)Round(x+3,y+h-6+lift,w-6,3,"000000",2,.12f);
        T(x+4,y+lift,w-8,h,s.ToUpperInvariant(),size+2,active?ink:(over?yellow:foam),true,1);
        bool click=GUI.Button(r,"",GUIStyle.none);
        if(click)Sound();return click;
    }
    void OnGUI(){
        if(textStyle==null)textStyle=new GUIStyle(GUI.skin.label){padding=new RectOffset(0,0,0,0),richText=false};
        GUI.matrix=Matrix4x4.Scale(V(Screen.width/1440f,Screen.height/810f,1));
        string drawn=page;
        if(!inGame){
            GUI.DrawTexture(new Rect(0,0,1440,810),cover,ScaleMode.StretchToFill);
            
            if(page=="menu")Menu();
            if(drawn=="lan")Lan();
            if(drawn=="credits")Acknowledgements();
            if(drawn=="controls")ComfortMenu();
            if(notice.StartsWith("Cannot load"))T(440,710,787,52,notice,21,foam,true);
        }else if(drawn==""||drawn=="build")Hud();
        else if(drawn=="pause")PauseMenu();
        else if(drawn=="controls")ComfortMenu();
        else if(drawn=="chat"||drawn=="neighbor"||drawn=="store"||drawn=="lot")Other();
        else if(drawn=="search"||drawn=="bed"||drawn=="pawn"||drawn=="bench"||drawn=="bag")Items();
        else{
            RectF(0,0,1440,810,"0d1420",(page=="phone"||IsApp(page)) ? .22f : .45f);
            if(page=="map")MapApp();
            else if(page=="phone"||IsApp(page))Phone();
            else if(page=="slots"||page=="blackjack")CasinoUI();
            else Other();
        }
        Notice();
    }
    bool Sticker(float x,float y,float w,string s,string color){
        var r=new Rect(x,y,w,63);
        bool over=r.Contains(Event.current.mousePosition);
        x+=over?13:0;
        Round(x-5,y-5,w+10,79,"0a2737",17);
        Round(x,y,w,63,over?"ffffff":color,13);
        T(x+24,y-2,w-48,63,s,35,dark,true);
        T(x+w-56,y-3,42,63,">",33,dark,true,1);
        bool hit=GUI.Button(r,"",GUIStyle.none);if(hit)Sound();return hit;
    }
    void Menu(){
        var saved=GUI.matrix;
        GUIUtility.RotateAroundPivot(-3,new Vector2(117,550));
        if(Sticker(76,461,335,File.Exists(LoadPath)?"CONTINUE SOLO":"PLAY SOLO",yellow))StartGame();
        if(Sticker(76,548,301,"LOCAL CO-OP",foam)){status="";ScreenPage("lan");}
        if(Sticker(76,635,181,"QUIT",coral))Application.Quit();
        GUI.matrix=saved;
        if(Btn(1041,735,172,46,"Settings",false))ScreenPage("controls");
        if(Btn(1225,735,158,46,"Credits",false))ScreenPage("credits");
        T(55,750,570,34,"PINEBAY    •    0.6",18,foam,true);
    }
    void Lan(){
        Round(58,90,565,627,dark,31);
        T(97,115,480,80,"LOCAL CO-OP",53,yellow,true);
        T(97,193,485,92,"2–4 players on a trusted local network. Your crew shares the host's cash, bag, property and save.",21);
        if(Btn(97,301,480,56,"Host your town")){HostGame();return;}
        T(97,382,320,36,"Host IPv4 address",17,sub);
        T(450,382,120,36,"6-digit PIN",17,sub);
        var input=new GUIStyle(GUI.skin.textField){font=bodyFont,fontSize=23,alignment=TextAnchor.MiddleLeft};
        address=GUI.TextField(new Rect(97,425,337,51),address,15,input);
        code=GUI.TextField(new Rect(450,425,127,51),code,6,input);
        if(Btn(97,500,480,54,"Join town",true,mint)&&!client)JoinGame();
        T(97,565,480,50,status,17,coral);
        if(Btn(97,631,158,47,"Back",false)){StopNet();ScreenPage("menu");}
    }
    void ShadowText(float x,float y,float w,float h,string s,int size,string col,int align=2){
        T(x+2,y+3,w,h,s,size,ink,true,align);
        T(x-1,y-1,w,h,s,size,ink,true,align);
        T(x,y,w,h,s,size,col,true,align);
    }
    void Hud(){
        NeighborWaypoint();
        if(markerName=="Pickup")marker=state.truck;
        if(markerName!=""&&Distance(marker)<(markerName=="Pickup"?3.2f:2))markerName="";
        Mini();
        CashCorner();
        if(Online)ShadowText(32,23,470,34,client?"CREW   /   GUEST":"HOST    "+address+"     PIN "+code,19,foam,0);
        if(Driving){
            Round(1194,668,219,116,ink,9,.93f);
            string gearText=Riding?"PAX":speed<-.12f?"R":Mathf.Abs(speed)<.1f?"P":"D";
            Disc(1228,709,34,yellow,gearText,18,ink);
            T(1250,671,94,71,Mathf.RoundToInt(Mathf.Abs(speed)*2.237f).ToString("00"),57,foam,true,2);
            T(1354,699,57,38,"MPH",19,foam,true);
            for(int j=0;j<20;j++)RectF(1212+j*9.2f,743,7,5,j<Mathf.Abs(speed)*1.3f?yellow:"515763");
            T(1212,751,185,29,"BED    "+state.CargoCount+" / "+state.CargoMax,17,foam,true);
            T(1212,751,185,29,Cash(state.CargoValue),17,mint,true,2);
            if(Mathf.Abs(speed)<1){
                string parked=Riding?"Leave passenger seat":state.InPawnZone?"Park at Pine Pawn":"Leave pickup";
                Prompt("F",parked,null);
            }else if(state.InPawnZone&&!Riding)Prompt("SPACE","Brake for Pine Pawn",null);
            return;
        }
        if(state.BagCount>0){
            int cap=state.Capacity;
            ShadowText(1406-cap*15-46,72,44,26,"BAG",16,mint,0);
            for(int i=0;i<cap;i++)Round(1406-(cap-i)*15,79,11,11,i<state.BagCount?yellow:foam,3,i<state.BagCount?1:.35f);
        }
        if(prompt==null||page=="build"){Disc(720,405,7,ink,"",15,foam);Disc(720,405,4,foam);}
        if(page=="build"){
            bool valid=state.Buildable(placement,blueprint,pos)&&state.wallet>=prices[blueprint];
            Shade(new Rect(0,600,1440,210),false);
            ShadowText(0,664,1440,48,Goods.builds[blueprint].ToUpperInvariant()+"    "+Cash(prices[blueprint])+(valid?"":"    •    CANNOT PLACE"),34,valid?yellow:coral,1);
            float hx=330;
            Hint(ref hx,728,"1–8","Select");Hint(ref hx,728,"R","Rotate");Hint(ref hx,728,"LMB","Build",KeyCode.None,true);Hint(ref hx,728,"RMB","Salvage");Hint(ref hx,728,"B","Done");
        }else if(prompt!=null)Prompt(action=="drive"?"F":"E",prompt,aimLabel);
    }
    // Interaction prompt hugs the crosshair like a world label: key cap, verb, then the detail line.
    void Prompt(string key,string label,string note){
        bool low=Driving;
        float kw=Mathf.Max(32,Measure(key,key.Length==1?19:15,true)+18);
        float lw=Measure(label,22,false);
        float nw=note==null?0:Measure(note,17,false);
        float w=Mathf.Max(kw+14+lw,nw)+34,x=720-w/2,y=low?690:432;
        float rise=6*(1-Mathf.SmoothStep(0,1,(Time.unscaledTime-promptAt)*8));
        y+=rise;
        Round(x,y,w,note==null?46:74,"0d1420",12,.62f);
        KeyCap(x+17,y+8,key,true,32);
        Say(x+17+kw+14,y,lw+10,48,label,22);
        if(note!=null)T(x+17,y+42,w-30,28,note,17,mint);
        if(label!=lastPrompt){lastPrompt=label;promptAt=Time.unscaledTime;}
    }
    string lastPrompt="";float promptAt;
    // Casino tables: dark felt with a sticker header. ESC leaves, no window chrome.
    void Panel(string heading,string tag){
        Round(247,106,952,613,"05080e",14,.5f);
        Round(245,99,950,612,"161d2a",14,.97f);
        Decal(272,70,heading,34,yellow,ink,-2);
        T(286,168,866,46,tag,19,foam);
        float hx=1050;
        if(Hint(ref hx,676,"ESC","Leave"))ScreenPage("");
    }
    Texture2D wallpaper;
    void MakeWallpaper(){
        var pixels=new Color32[500*700];
        var sky=C("335780");var horizon=C("fa9653");var lower=C("182032");
        var rng=new System.Random(812);
        for(int y=0;y<700;y++)for(int x=0;x<500;x++){
            Color c=Color.Lerp(horizon,sky,Mathf.Abs(y-390)/285f);
            if((x-385)*(x-385)+(y-535)*(y-535)<59*59)c=C("ffdb75");
            pixels[y*500+x]=c;
        }
        for(int k=0;k<3;k++){
            var fill=Color.Lerp(C("88575e"),lower,k*.5f);
            for(int start=0;start<500;){
                int width=rng.Next(25,65),top=rng.Next(404,528)-k*78;
                for(int y=0;y<top;y++)for(int x=start;x<Mathf.Min(500,start+width);x++){
                    bool lit=y%14<6&&(x-start)%11<4&&y>191&&(x/11+y/14)%4==0;
                    pixels[y*500+x]=lit?Color.Lerp(fill,horizon,.45f):fill;
                }
                start+=width;
            }
        }
        wallpaper=new Texture2D(500,700,TextureFormat.RGBA32,false);
        wallpaper.SetPixels32(pixels);wallpaper.Apply(false,true);
    }
    void Phone(){
        var saved=GUI.matrix;
        float slide=1-Ease(phoneAt,6);
        GUI.matrix=saved*Matrix4x4.Translate(V(508+30*slide,27+260*slide*slide,0))*Matrix4x4.Scale(V(.91f,.925f,1))*Matrix4x4.Translate(V(720,405,0))*Matrix4x4.Rotate(Quaternion.Euler(0,0,6*slide))*Matrix4x4.Translate(V(-720,-405,0));
        Round(435,12,570,793,"0b161f",58);
        Round(440,17,560,783,"6f7988",53);
        Round(444,21,552,775,"070d18",50);Round(453,30,534,757,page=="phone"?"182032":dark,44);
        Round(653,40,130,32,"070d18",16);
        T(490,44,154,32,state.Clock,18);
        T(811,44,137,32,"LTE    100%",16,foam,false,2);
        if(page=="phone"){
            GUI.DrawTexture(new Rect(453,84,534,625),wallpaper);
            ShadowText(486,102,460,43,Borough.Area(pos).ToUpperInvariant(),28,foam,0);
            ShadowText(483,140,446,83,Cash(state.wallet),61,foam,0);
            Round(482,230,475,42,ink,8,.91f);
            T(496,230,448,42,"Savings    "+Cash(state.bank)+"        Shares    "+Cash(state.Equity),18,foam);
            for(int i=0;i<6;i++){
                float x=516+i%3*157,y=321+i/3*146;
                bool over=new Rect(x,y,92,92).Contains(Event.current.mousePosition);
                Round(x,y+5,92,92,"102437",24,.72f);
                Round(x,y,92,92,over?foam:swatches[i],24);
                GUI.DrawTextureWithTexCoords(new Rect(x+8,y+8,76,76),appArt,new Rect((i%3)/3f+.007f,.5f-i/3*.5f+.009f,.319f,.482f));
                if(GUI.Button(new Rect(x-12,y,116,124),"",GUIStyle.none)){Sound();ScreenPage(pages[i]);}
                ShadowText(x-26,y+95,144,35,apps[i],19,foam,1);
            }
            Round(480,615,480,73,"343c4a",12);
            T(499,616,438,71,state.news,18,foam,false,1);
        }else T(479,88,468,68,apps[System.Array.IndexOf(pages,page)].ToUpper(),43,foam,true);
        if(page=="bank"){
            T(480,163,468,78,Cash(state.bank),53,mint,true);
            T(480,244,472,45,"Savings   /   1% daily   •   Cash "+Cash(state.wallet),19);
            if(Btn(480,305,224,53,"Deposit $100"))Request("deposit");
            if(Btn(729,305,224,53,"Withdraw $100",false))Request("withdraw");
            if(Btn(480,367,224,44,"Deposit all",false))Request("deposit",1);
            if(Btn(729,367,224,44,"Withdraw all",false))Request("withdraw",1);
            for(int i=0;i<Mathf.Min(6,state.history.Count);i++)T(480,444+i*39,470,32,state.history[i],18,sub);
        }else if(page=="market"){
            T(480,155,475,42,"Cash "+Cash(state.wallet)+"     /     Portfolio "+Cash(state.Equity),20,mint);
            T(480,197,467,52,state.news,18,sub);
            for(int i=0;i<4;i++){
                float y=264+i*104;RectF(479,y,480,94,dark2);
                int diff=state.prices[i]-state.last[i];
                T(492,y+4,252,38,stocks[i]+"    "+Cash(state.prices[i])+"  "+diff.ToString("+0;-0;0"),21,diff>=0?mint:coral);
                T(492,y+38,221,47,firms[i]+"\n"+state.shares[i]+" owned   P/L "+(state.prices[i]*state.shares[i]-state.basis[i]).ToString("+0;-0;0"),15,sub);
                if(Btn(742,y+22,92,48,"Buy",true,mint))Request("buy",i);
                if(Btn(846,y+22,97,48,"Sell"))Request("trade",i);
            }
        }else if(page=="jobs"){
            if(!NeighborBoard()){
            T(480,188,462,45,"PINE PAWN    /    SPECIAL ORDER",17,yellow);
            Icon(842,238,104,state.job);
            T(480,235,351,84,Goods.list[state.job].name,26);
            T(480,320,470,69,Cash(state.Reward),49,mint,true);
            T(480,394,470,117,"Bring one to the counter and choose Order. Any condition accepted.\n\nOrders filled   "+state.requests,20);
            var order=state.finds.Where(o=>o.kind==state.job).OrderByDescending(o=>o.bag||o.cargo).ThenBy(o=>Distance(o.pos)).FirstOrDefault();
            if(order==null)T(480,528,466,62,"No leads today. Check back after midnight.",19,sub);
            else if(order.bag||order.cargo)T(480,528,466,62,order.bag?"Already in your bag":"In the truck. Park in front of Pine Pawn.",19,mint);
            else {
                string spot=order.source>0?BinNames[order.source-1]:"Dropped gear";
                if(Btn(480,533,470,52,"Lead    /    "+spot,true,mint))Track(spot,order.pos);
            }
            if(Btn(480,598,470,55,"Track Pine Pawn"))Track("Pine Pawn",Pawn);
            }
        }else if(page=="land"){
            T(480,199,476,70,state.owned?"LOT 07   /   OWNED":"LOT 07   /   $800",35,mint,true);
            T(480,285,470,196,"A 19 x 19 m lot in "+Borough.Area(Lot)+".\n\nA workbench lets you repair gear. Storage sheds unlock a 12-slot bag. Press B to build.\n\nStructures    "+state.builds.Count,21);
            if(Btn(480,578,470,55,"Track lot"))Track("Lot 07",Lot);
        }else if(page=="guide"){
            T(480,188,468,421,"AUREMONT MARINER\nOriginals fetch $2,400 to $4,800. Most are replicas worth $35.\n\nPine Pawn pays $120 for an unverified serial, or checks it for $150.\n\nSometimes one turns up at the ranger cabin. Crates restock at midnight.\n\nCrew net worth     "+Cash(state.Worth),21);
        }
        if(Btn(480,704,476,48,page=="phone"?"Close phone":"Home",false))ScreenPage(page=="phone"?"":"phone");
        Round(644,767,153,6,"e4ecfc",3);GUI.matrix=saved;
    }
    void Cards(List<int> hand,bool hide,float y){
        string[] ranks={"A","2","3","4","5","6","7","8","9","10","J","Q","K"};
        string[] suits={"CLUBS","HEARTS","SPADES","DIAMONDS"};
        for(int i=0;i<hand.Count;i++){
            int n=hand[i];string ink=n/13%2==1?"ba354d":dark;
            bool back=hide&&i==1;
            float x=469+i*91;
            Round(x+2,y+4,82,109,"0f262c",6,.61f);
            Round(x,y,82,109,back?"ab375e":foam,7);
            T(x,y+3,82,68,back?"?":ranks[n%13],44,back?foam:ink,true,1);
            if(!back)T(x,y+74,82,25,suits[n/13],11,ink,false,1);
        }
    }
    void CasinoUI(){
        bool slots=page=="slots",playing=state.wager>0;
        bool spinning=spinUntil>Time.unscaledTime;
        Panel("LUCKY GULL    /    "+(slots?"SLOTS":"BLACKJACK"),"Crew cash    "+Cash(state.wallet)+"     •     Game currency only");
        Round(280,242,879,291,"b0864d",10);
        Round(284,246,871,283,slots?"502946":"184b48",9);
        if(slots){
            string[] glyphs={"7","GULL","BAR","STAR","GEM","ACE","SUN"};
            for(int i=0;i<3;i++){
                float x=383+i*229;
                int n=spinning?(int)(Time.unscaledTime*21+i*4)%7:state.reels[i];
                RectF(x,263,211,183,"fff3d3");
                T(x,263,211,183,glyphs[n],64,n%2==0?"c74258":dark,true,1);
            }
            T(300,456,841,57,spinning?"...":state.slotResult,21,yellow,false,1);
        }else{
            T(307,268,150,55,"DEALER",23,foam,true);
            T(307,319,140,30,playing?"?":Total(state.dealer).ToString(),21,mint);
            T(307,405,150,54,"CREW",23,foam,true);
            T(307,455,150,30,Total(state.hand).ToString(),21,mint);
            Cards(state.dealer,playing,255);Cards(state.hand,false,397);
        }
        T(286,536,888,49,slots?"Two match   2x       /       Three match   8x":"Bet "+Cash(playing?state.wager:stake)+"      "+state.result,19,mint);
        if(playing&&!slots){
            if(Btn(285,603,171,56,"Hit"))Request("hit");
            if(Btn(466,603,171,56,"Stand",true,mint))Request("stand");
        }else{
            int i=0;
            foreach(int n in new[]{10,25,50})if(Btn(285+i++*96,603,87,56,"$"+n,n==stake,mint))stake=n;
            if(Btn(586,603,190,56,slots?"Spin":"Deal")&&!spinning){
                if(slots&&state.wallet>=stake)spinUntil=Time.unscaledTime+.68f;
                Request(slots?"spin":"deal",stake);
            }
        }
        if(Btn(878,603,279,56,slots?"Blackjack table":"Slot machines",false))ScreenPage(slots?"blackjack":"slots");
    }
}