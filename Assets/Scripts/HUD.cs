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
    int bagPage;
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
    bool Btn(float x,float y,float w,float h,string s,bool active=true,string tint=yellow,int size=19){
        var r=new Rect(x,y,w,h);
        bool over=r.Contains(Event.current.mousePosition);
        Round(x,y+2,w,h,"121720",5,.53f);
        Round(x,y,w,h,active?(over?"ffffff":tint):(over?"555d6c":dark2),5);
        T(x+4,y,w-8,h,s,size,active?ink:foam,false,1);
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
        else{
            RectF(0,0,1440,810,"131825",(page=="phone"||IsApp(page)) ? .27f : .49f);
            if(page=="controls")ComfortMenu();
            else if(page=="map")MapApp();
            else if(page=="phone"||IsApp(page))Phone();
            else if(page=="store")Store();
            else if(page=="search"||page=="bed"||page=="pawn"||page=="bench"||page=="bag")Items();
            else if(page=="slots"||page=="blackjack")CasinoUI();
            else Other();
        }
        if(Time.unscaledTime<toastUntil&&inGame&&notice!=""){
            float left=toastUntil-Time.unscaledTime;
            bool inWorld=page==""||page=="build";
            float y=inWorld?(markerName==""?509:467):22;
            float w=455,x=(inWorld?22:(page=="phone"||IsApp(page))?64:491)-89*(1-Mathf.SmoothStep(0,1,Mathf.Min(left,2.55f-left)*6));
            Round(x,y+3,w,51,ink,6,.35f);
            Round(x,y,w,51,ink,6,.95f);
            bool sale=notice.StartsWith("Sold");
            Disc(x+26,y+25,29,sale?mint:yellow,sale?"$":"!",19,ink);
            T(x+52,y,w-62,51,notice,17,foam);
        }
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
        if(Btn(1041,735,172,46,"Controls",false))ScreenPage("controls");
        if(Btn(1225,735,158,46,"Credits",false))ScreenPage("credits");
        T(55,750,570,34,"PINEBAY    •    0.5",18,foam,true);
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
    bool Ticket=>page=="neighbor"||page=="search"||page=="bed"||page=="pawn"||page=="bench"||page=="bag"||page=="store"||page=="lot"||page=="chat"||page=="pause";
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
        ShadowText(1081,19,325,53,Cash(state.wallet),43,"fff5cf");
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
            string bag="BAG    "+state.BagCount+" / "+state.Capacity;
            ShadowText(1132,73,272,26,bag,19,foam);
        }
        Disc(720,405,8,ink);Disc(720,405,5,foam);
        if(page=="build"){
            bool valid=state.Buildable(placement,blueprint,pos)&&state.wallet>=prices[blueprint];
            Round(303,669,834,105,ink,7,.96f);
            T(315,674,810,50,Goods.builds[blueprint].ToUpper()+"    /    "+Cash(prices[blueprint])+(valid?"     READY":"     CANNOT PLACE"),31,valid?mint:coral,true,1);
            T(313,723,814,40,"1–8    Select       R    Rotate       Left click    Build       Right click    Salvage       B    Done",17,foam,false,1);
        }else if(prompt!=null)Prompt(action=="drive"?"F":"E",prompt,aimLabel);
    }
    void Prompt(string key,string label,string note){
        int keySize=key.Length==1?34:67;
        textStyle.font=bodyFont;textStyle.fontSize=19;
        float w=Mathf.Clamp(textStyle.CalcSize(new GUIContent(label)).x+keySize+48,note==null?175:390,535);
        float x=720-w/2,y=note==null?694:661;
        Round(x,y+3,w,54,ink,6,.45f);
        Round(x,y,w,54,ink,6,.94f);
        Round(x+10,y+10,keySize,34,yellow,5);
        T(x+10,y+10,keySize,34,key,keySize==34?22:17,ink,true,1);
        T(x+keySize+24,y,w-keySize-31,54,label,19);
        if(note!=null){
            Round(x+7,y+57,w-14,32,ink,4,.86f);
            T(x+10,y+57,w-20,32,note,16,foam,false,1);
        }
    }
    void Panel(string heading,string tag){
        bool ticket=Ticket;
        Round(247,106,952,613,ink,9,.6f);
        Round(245,99,950,612,ticket?paper:"352337",9);
        if(ticket){
            RectF(245,105,950,74,ink);
            RectF(245,99,950,7,orange);
            Disc(291,141,42,yellow,heading.Substring(0,1),25,ink);
            T(331,104,731,71,heading,40,foam,true);
            T(285,180,866,46,tag,18,ink);
            for(int i=0;i<78;i++)RectF(253+i*12,228,7,1,"928879");
        }else{
            T(283,108,780,70,heading,43,yellow,true);
            T(285,176,866,46,tag,19,foam);
            for(int i=0;i<30;i++)Disc(270+i*31,229,4,yellow);
        }
        if(Btn(1067,121,96,39,"Close",true,foam,16))ScreenPage("");
    }
    void Other(){
        if(page=="lot"){
            Panel("LOT 07    /    HARBOR VIEW","19 x 19 m    •    Residential    •    Freehold");
            T(286,286,855,86,"$800",71,teal,true);
            T(286,380,810,100,"Build your own cabin, repair gear at a workbench and add storage. A shed unlocks six extra bag slots.",25,ink);
            if(Btn(286,566,325,62,"Purchase with cash")){Request("lot");ScreenPage("");}
        }else if(page=="neighbor")NeighborDialog();
        else if(page=="chat"){
            Panel(locals[selected].ToUpper(),"Local resident   /   Pinebay");
            T(290,274,839,168,tips[selected],32,ink);
            if(Btn(290,574,250,57,"See you around"))ScreenPage("");
        }else if(page=="pause"){
            Panel(Online?"CREW MENU":"PAUSED",Online?"The town stays live while connected.":"Pinebay   /   "+state.Clock+"    •    Day "+state.day);
            T(286,256,853,78,"WASD   Move     Shift   Sprint     Space   Jump     E   Interact     Tab   Phone\nI   Bag     M   Map     B   Build     H   Stow / show     Q   Cycle gear     F11   Fullscreen",19,ink);
            T(286,356,836,73,"Press E to search or open the truck bed. G loads your bag. F gets you in or out. Hold Space to brake. Park by Pine Pawn to sell your haul.",20,ink);
            if(Btn(286,483,346,56,"Resume"))ScreenPage("");
            if(Btn(286,620,346,52,mute?"F8    Turn audio on":"F8    Mute audio",false))ToggleSound();
            if(Btn(286,554,346,54,client?"Leave town":"Save and return to menu",false))ExitTown();
            if(Btn(658,620,322,52,"Controls & sound",false))ScreenPage("controls");
            if(server!=null)T(658,483,470,96,"Host   "+address+"    PIN   "+code+"\n"+(peers.Count+1)+" / 4 players",21,teal);
        }
    }
    void Store(){
        int k=selected;
        string[] info={
            "The field bag adds three slots. Surplus boxes contain one used item each. Three boxes per day.",
            "Haul four extra items with a bed rack. A respray cycles through five body colors.",
            "Move cash between your wallet and savings. Savings earn 1% at midnight.",
            "Skip ahead to 8 AM tomorrow. The whole crew sleeps and all FREE crates restock.",
            "Change the music speed or sell the first guitar, amp or speaker in your bag for twice its value.",
            "Bring worn gear. We'll restore the first eligible item in your bag to 100% condition.",
            "Park within 18 m. We'll take the first three items in your truck and add a $110 bonus."};
        string[] first={state.satchel?"Bag equipped":"Field bag    $135",state.rack?"Rack installed":"Cargo rack    $280","Deposit all","Sleep    $50","Remix    $22","Repair    $32","Sell 3 items"};
        string[] second={"Surplus    $65","Respray    $45","Withdraw all","","Trade audio","",""};
        Panel(StoreNames[k].ToUpper(),Cash(state.wallet)+" cash     •     "+(k==2?"Savings   "+Cash(state.bank):k==4?Tracks[state.radioMode]:"Pinebay"));
        Icon(289,271,242,new[]{-1,9,6,11,3,1,-1}[k]);
        T(576,264,551,230,info[k],26,ink);
        if(Btn(291,586,373,63,first[k]))Request("shop",0);
        if(second[k]!=""&&Btn(685,586,374,63,second[k],true,mint))Request("shop",1);
    }
    void Items(){
        bool pawn=page=="pawn",repair=page=="bench",bed=page=="bed",search=page=="search";
        bool near=state.InPawnZone;
        string label=search?BinNames[selected].ToUpper():bed?"TRUCK BED":pawn?"PINE PAWN":repair?"WORKBENCH":"CREW BAG";
        string info="Bag   "+state.BagCount+"/"+state.Capacity+"      Bed   "+state.CargoCount+"/"+state.CargoMax;
        if(pawn)info+="      Order    "+Goods.list[state.job].name+"    "+Cash(state.Reward);
        else if(search)info+="      Restocks at midnight";
        else info+="      Cash   "+Cash(state.wallet);
        Panel(label,info);
        var bag=state.finds.Where(x=>search?x.source==selected+1:x.bag||x.cargo&&(bed||pawn&&near)).OrderByDescending(x=>x.cargo).ToList();
        if(bag.Count==0)T(285,303,862,100,search?"Picked clean. Try another location on GoMaps.":"Search FREE crates at clearouts, the salvage yard or the ranger cabin.",26,ink);
        if(bagPage*6>=bag.Count)bagPage=0;
        int n=0;
        foreach(var o in bag.Skip(bagPage*6).Take(6)){
            float x=282+(n%2)*445,y=239+128*(n/2);n++;
            Round(x,y,431,119,"e4d7b8",4);
            Icon(x+11,y+11,96,o.kind);
            T(x+119,y+4,303,35,o.Name,19,ink);
            T(x+119,y+36,296,29,(o.cargo?"BED   ":"")+o.Info+"    "+Cash(o.Price),16,o.Watch?"99461e":teal);
            if(pawn){
                if(o.kind==state.job&&Btn(x+119,y+70,147,36,"Order "+Cash(state.Reward),true,mint,16)){Request("job",o.id);break;}
                if(o.Watch&&!o.checkedOut&&Btn(x+119,y+70,147,36,"Verify $150",true,mint,16)){Request("verify",o.id);break;}
                if(Btn(x+279,y+70,134,36,"Sell",true,yellow,17)){Request("sell",o.id);break;}
            }else if(repair){
                if(!o.Watch&&o.wear<100&&Btn(x+119,y+70,184,36,"Repair   $15",true,mint,17))Request("fix",o.id);
            }else if(search||bed){
                if(Btn(x+119,y+70,197,36,search?"Pack":o.cargo?"Unload":"Load",true,o.cargo?mint:yellow,18)){
                    Request(search?"take":o.cargo?"unload":"load",o.id);break;
                }
            }else if(!Driving&&Btn(x+119,y+70,143,36,"Drop",false,yellow,17)){
                var front=pos+Quaternion.Euler(0,yaw,0)*Vector3.forward*1.35f;
                Request("drop",o.id,Physics.Linecast(pos+Vector3.up,front+Vector3.up)?pos:front);break;
            }
        }
        int count=(bag.Count+5)/6;
        if(count>1&&Btn(284,633,187,47,"Next   "+(bagPage+1)+" / "+count,false))bagPage=(bagPage+1)%count;
        if(pawn&&state.CargoCount>0){
            if(near){
                if(Btn(621,634,530,47,"Sell truckload   "+Cash(state.CargoValue)+(state.CargoCount>=4?"   + $75 bonus":"")))Request("sellbed");
            }else T(597,630,550,48,"Park outside to sell your truckload",19,ink,false,2);
        }
        if(bed&&Btn(836,634,315,47,"Load bag",true,mint))Request("loadall");
        if(search&&Btn(836,634,315,47,"Track pickup",false))Track("Pickup",state.truck);
        if(!pawn&&!repair&&!bed&&!search&&Btn(871,633,281,47,"Track Pine Pawn",false))Track("Pine Pawn",Pawn);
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
        GUI.matrix=saved*Matrix4x4.Translate(V(508,27,0))*Matrix4x4.Scale(V(.91f,.925f,1));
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
            T(480,188,468,421,"AUREMONT MARINER\nOriginals sell for $15,000 to $40,000.\nReplicas are worth only $35.\n\nSell unverified for $2,500 or pay Pine Pawn $150 to check the serial.\n\nLook in the ranger cabin. New items appear at midnight.\n\nCrew net worth     "+Cash(state.Worth),21);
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