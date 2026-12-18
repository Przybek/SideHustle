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
    string[] pages={"bank","market","map","jobs","land","guide","flippr","texts"};
    GUIStyle textStyle;
    void LoadUI(){
        MakeAtlas();
        appArt=Resources.Load<Texture2D>("AppArt");
        cover=Resources.Load<Texture2D>("CoastMenu");gear=Resources.Load<Texture2D>("Gear");
        titleFont=Resources.Load<Font>("Title");bodyFont=Resources.Load<Font>("Body");
        displayFont=Resources.Load<Font>("Display");roundFont=Resources.Load<Font>("Rounded");
        WarmFonts();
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
    // Every legacy button now uses the toon button: tinted when active, cream otherwise.
    bool Btn(float x,float y,float w,float h,string s,bool active=true,string tint=yellow,int size=19){
        string fill=!active?cCream:tint==yellow?cSun:tint==mint?cLeaf:tint;
        return ToonBtn(x,y,w,h,s,fill,size+1);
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
            if(notice.StartsWith("Cannot load")){float w=Wd(notice,18,roundFont)+60;Slab(720-w/2,716,w,46,cBerry,23,3.5f,5);Txt(720-w/2,716,w,46,notice,18,cLine,roundFont,1,false);}
            return;
        }
        if(grabbing&&MenuPage(drawn))return;
        if(drawn==""||drawn=="build")Hud();
        else if(drawn=="pause")PauseMenu();
        else if(drawn=="controls")ComfortMenu();
        else if(drawn=="chat"||drawn=="neighbor"||drawn=="store"||drawn=="lot")Other();
        else if(drawn=="search"||drawn=="bed"||drawn=="pawn"||drawn=="bench"||drawn=="bag")Stash();
        else if(drawn=="map")MapApp();
        else if(drawn=="phone"||IsApp(drawn))PhoneHub();
        else if(drawn=="slots"||drawn=="blackjack")CasinoUI();
        else Other();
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
        T(55,750,570,34,"PINEBAY    •    0.7",18,foam,true);
    }
    void Lan(){
        Slab(58,90,565,627,cCream,30,4,8);
        IconSquare(92,118,52,cTeal,"truck");
        D(160,110,420,46,"Local co-op",36);
        B(162,152,420,24,"2–4 players on a trusted local network",15,cMuted);
        Txt(94,188,500,70,"Your crew shares the host's cash, bag, property and save.",16,"4a4050",roundFont,3,true);
        if(ToonBtn(94,250,500,58,"Host your town",cSun,22)){HostGame();return;}
        D(94,334,320,28,"Host IPv4 address",16,cMuted);
        D(450,334,140,28,"6-digit PIN",16,cMuted);
        var input=new GUIStyle(GUI.skin.textField){font=roundFont,fontSize=22,alignment=TextAnchor.MiddleLeft,padding=new RectOffset(14,10,0,0)};
        input.normal.background=input.focused.background=input.hover.background=null;
        input.normal.textColor=input.focused.textColor=input.hover.textColor=C(cLine).gamma;
        GUI.skin.settings.cursorColor=C(cLine);
        Slab(94,366,340,52,"ffffff",14,3,3);Slab(450,366,144,52,"ffffff",14,3,3);
        address=GUI.TextField(new Rect(94,366,340,52),address,15,input);
        code=GUI.TextField(new Rect(450,366,144,52),code,6,input);
        if(ToonBtn(94,446,500,58,"Join town",cLeaf,22)&&!client)JoinGame();
        Txt(94,516,500,60,status,15,cBerry,roundFont,3,true);
        if(ToonBtn(94,640,160,48,"Back",cCream,18)){StopNet();ScreenPage("menu");}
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
        CashSticker(1412,20,30,false);
        if(Online){
            string tag=client?"Crew  ·  guest":"Host  "+address+"   PIN "+code;
            float tw=Wd(tag,15,roundFont)+36;
            Slab(24,22,tw,34,cTeal,17,3,4);Txt(24,22,tw,34,tag,15,cLine,roundFont,1,false);
        }
        if(Driving){
            Slab(1186,660,226,124,cCream,22,3.5f,6);
            string gearText=Riding?"PAX":speed<-.12f?"R":Mathf.Abs(speed)<.1f?"P":"D";
            Dot(1222,700,40,cSun,3);D(1202,680,40,40,gearText,gearText.Length>1?13:19,cLine,1);
            D(1246,662,104,70,Mathf.RoundToInt(Mathf.Abs(speed)*2.237f).ToString("00"),52,cLine,2);
            D(1354,690,54,30,"MPH",16,cMuted);
            for(int j=0;j<16;j++)Round(1204+j*12.4f,738,9,8,j<Mathf.Abs(speed)*1.04f?(j>12?cBerry:cSun):"e3d6bb",3);
            B(1204,752,120,24,"Bed  "+state.CargoCount+" / "+state.CargoMax,14,cMuted);
            D(1290,752,104,24,Cash(state.CargoValue),15,cLeafDk,2);
            if(Mathf.Abs(speed)<1){
                string parked=Riding?"Leave passenger seat":state.InPawnZone?"Park at Pine Pawn":"Leave pickup";
                Prompt("F",parked,null);
            }else if(state.InPawnZone&&!Riding)Prompt("Space","Brake for Pine Pawn",null);
            return;
        }
        if(state.BagCount>0){
            int cap=state.Capacity;float w=60+cap*14;
            Slab(1412-w,86,w,32,cCream,16,3,4);
            D(1412-w+12,86,40,32,"Bag",14);
            for(int i=0;i<cap;i++)Round(1412-w+50+i*14,98,10,10,i<state.BagCount?cSun:"e3d6bb",3);
        }
        if(prompt==null||page=="build"){Round(717,402,6,6,cLine,3,.6f);Round(718,403,4,4,cCream,2);}
        if(page=="build"){
            bool valid=state.Buildable(placement,blueprint,pos)&&state.wallet>=prices[blueprint];
            string label=Goods.builds[blueprint]+"   "+Cash(prices[blueprint]);
            float w=Wd(label,26)+60;
            Slab(720-w/2,628,w,52,valid?cSun:cBerry,20,3.5f,6);
            D(720-w/2,626,w,52,label,26,cLine,1);
            if(!valid)Note(720-w/2,684,w,"can't place it here",15,cBerry,-2,1);
            string[] keys={"1–8","Pick","R","Rotate","LMB","Build","RMB","Salvage","B","Done"};
            KeyBar(720-KeyBarWidth(keys)/2,712,keys);
        }else if(prompt!=null)Prompt(action=="drive"?"F":"E",prompt,aimLabel);
    }
    // Interaction prompt hugs the crosshair like a world label: key cap, verb, then the detail line.
    void Prompt(string key,string label,string note){
        bool low=Driving;
        float kw=KeyTagWidth(key,30);
        float lw=Wd(label,20);
        float nw=note==null?0:Wd(note,14,roundFont);
        float w=Mathf.Max(kw+16+lw,nw)+44,h=note==null?50:78,x=720-w/2,y=low?676:436;
        y+=6*(1-Mathf.SmoothStep(0,1,(Time.unscaledTime-promptAt)*8));
        Slab(x,y,w,h,cCream,22,3.5f,5);
        KeyTag(x+20,y+10,key,30,cSun);
        D(x+20+kw+14,y-1,lw+10,50,label,20);
        if(note!=null)Txt(x+22,y+44,w-40,26,note,14,cMuted,roundFont,0,false);
        if(label!=lastPrompt){lastPrompt=label;promptAt=Time.unscaledTime;}
    }
    string lastPrompt="";float promptAt;
    // Casino tables: cream card with a sticker header and a felt table inside.
    void Panel(string heading,string tag){
        Backdrop(.45f);
        Slab(245,104,950,616,cCream,28,4,8);
        float w=Wd(heading,30)+44;
        var m=Tilt(-2.5f,272+w/2,92);
        Slab(272,66,w,52,cSun,16,3.5f,5);D(272,64,w,52,heading,30,cLine,1);
        GUI.matrix=m;
        B(286,160,866,40,tag,17,cMuted);
        int k=KeyBar(1060,736,"Esc","Leave");
        if(k==0)ScreenPage("");
    }
    void Cards(List<int> hand,bool hide,float y){
        string[] ranks={"A","2","3","4","5","6","7","8","9","10","J","Q","K"};
        string[] suits={"CLUBS","HEARTS","SPADES","DIAMONDS"};
        for(int i=0;i<hand.Count;i++){
            int n=hand[i];string ink=n/13%2==1?cBerry:cLine;
            bool back=hide&&i==1;
            float x=469+i*91;
            var m=Tilt((i-hand.Count/2f)*2.5f,x+41,y+55);
            Slab(x,y,82,109,back?cGrape:cPaper,10,3,4);
            if(back)Dashed(x+8,y+8,66,93,cCream,8);
            D(x,y+6,82,64,back?"?":ranks[n%13],46,back?cCream:ink,1);
            if(!back)Txt(x,y+72,82,25,suits[n/13],12,ink,roundFont,1,false);
            GUI.matrix=m;
        }
    }
    void CasinoUI(){
        bool slots=page=="slots",playing=state.wager>0;
        bool spinning=spinUntil>Time.unscaledTime;
        Panel("Lucky Gull  ·  "+(slots?"Slots":"Blackjack"),"Crew cash  "+Cash(state.wallet)+"   ·   Game currency only. Nobody wins here. Well, the gull.");
        Slab(280,242,879,291,slots?"4a2a48":"1f5a4f",18,3.5f,5);
        if(slots){
            string[] glyphs={"7","GULL","BAR","STAR","GEM","ACE","SUN"};
            for(int i=0;i<3;i++){
                float x=383+i*229;
                int n=spinning?(int)(Time.unscaledTime*21+i*4)%7:state.reels[i];
                Slab(x,263,211,183,cPaper,16,3.5f,4);
                D(x,263+(spinning?Mathf.Sin(Time.unscaledTime*40+i)*6:0),211,183,glyphs[n],64,n%2==0?cBerry:cLine,1);
            }
            D(300,462,841,57,spinning?"Rolling...":state.slotResult,23,cSun,1);
        }else{
            D(307,268,150,55,"Dealer",23,cCream);
            D(307,319,140,30,playing?"?":Total(state.dealer).ToString(),23,cSun);
            D(307,405,150,54,"Crew",23,cCream);
            D(307,455,150,30,Total(state.hand).ToString(),23,cSun);
            Cards(state.dealer,playing,255);Cards(state.hand,false,397);
        }
        D(286,536,888,49,slots?"Two match  2x   ·   Three match  8x":"Bet "+Cash(playing?state.wager:stake)+"     "+state.result,19,cLeafDk);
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