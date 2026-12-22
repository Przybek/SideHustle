using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static Goods;
using static Scenery;
using static UnityEngine.Mathf;

// PEOPLE owner. Appearance and name of the local player. Kept on this machine in PlayerPrefs, never in the
// shared save: every guest in a co-op town brings their own body and pays for their own haircut.
public partial class TownState {
    // What a visit to Second Street Clothing costs. Bits are parts that changed, exclusive pieces add to the bill.
    public static int OutfitPrice(int parts,int exclusive){
        bool On(params Part[] p){foreach(var q in p)if((parts&1<<(int)q)!=0)return true;return false;}
        int sum=(On(Part.Hair,Part.HairColor,Part.Beard)?18:0)+(On(Part.Top,Part.TopColor)?25:0)+(On(Part.Legs,Part.LegColor)?20:0)+
            (On(Part.Shoes)?15:0)+(On(Part.Hat,Part.HatColor)?12:0)+(On(Part.Eyewear)?10:0)+(On(Part.Extra)?15:0)+60*Mathf.Clamp(exclusive,0,6);
        return sum;
    }
    string Boutique(string op,int id,Vector3 a,Vector3 at){
        if(op!="outfit")return null;
        if(!Near(a,Desks[10],4.6f))return "Visit the counter";
        int parts=id&0xffff,cost=OutfitPrice(parts,id>>16);
        if(cost==0)return "Nothing changed";
        if(!Pay(cost,"New outfit"))return "Need "+Cash(cost);
        return "Looking sharp   /   -"+Cash(cost);
    }
}
public partial class Harbor {
    Look myLook=global::Look.Crew(0);
    string myName="";
    // Exclusive pieces: only Odette sells these, and what you bought stays yours.
    static readonly Dictionary<Part,int[]> exclusive=new(){
        [Part.Hair]=new[]{8,9},[Part.Hat]=new[]{4,7},[Part.Top]=new[]{4,7,8},[Part.Eyewear]=new[]{2},[Part.Extra]=new[]{2,4,5}};
    static bool Exclusive(Part p,int v)=>exclusive.TryGetValue(p,out var l)&&System.Array.IndexOf(l,v)>=0;
    HashSet<string> closet;
    HashSet<string> Wardrobe0{get{
        closet??=new HashSet<string>(PlayerPrefs.GetString("pb.closet","").Split(',').Where(q=>q!=""));return closet;}}
    bool Mine(Part p,int v)=>!Exclusive(p,v)||Wardrobe0.Contains((int)p+":"+v)||worn!=null&&worn[p]==v;

    static readonly (string key,string name,string sub,int price,string note,string fill)[] Closet={
        ("hair","Haircut and beard","any cut, any color",18,"A new cut and color costs $18. Mohawks and mullets are only done here.","fffbf1"),
        ("top","Tops","shirts, jackets, one suit",25,"Suits, track jackets and holiday shirts are only sold here.","fffbf1"),
        ("legs","Bottoms and shoes","trousers, shorts, boots",15,"Bottoms are $20 and shoes are $15.","fffbf1"),
        ("hat","Hats","caps, wide brims",12,"Wide brims and officer caps are only sold here.","fffbf1"),
        ("extra","Glasses and extras","shades, chains, headphones",10,"Shades, chains, headphones and badges are only sold here.","fffbf1")};
    static readonly (string name,Part[] parts)[] Rooms={
        ("Body",new[]{Part.Build,Part.Height,Part.Skin}),("Face",new[]{Part.Face,Part.Beard,Part.Eyewear}),("Hair",new[]{Part.Hair,Part.HairColor}),
        ("Clothes",new[]{Part.Top,Part.TopColor,Part.Legs,Part.LegColor,Part.Shoes}),("Extras",new[]{Part.Hat,Part.HatColor,Part.Extra})};

    // ---------- state of the open page ----------
    Look draft,worn,paid;
    string draftName="";
    bool firstLook,fitting,keepTalk;
    int room;
    float turn=-18,turnSpeed,boothZoom;
    Motion strut=Motion.Idle;float strutUntil;int strutAt;
    RenderTexture mirror;
    static readonly Motion[] struts={Motion.Dance,Motion.Nod,Motion.Reach,Motion.Fold,Motion.Talk,Motion.No,Motion.Jump,Motion.Dance};
    public bool CreatorOpen=>page=="creator";
    void LoadIdentity(){
        if(PlayerPrefs.HasKey("pb.look"))myLook=global::Look.Parse(PlayerPrefs.GetString("pb.look"));
        myName=PlayerPrefs.GetString("pb.name","");
    }
    void SaveIdentity(){
        if(!testing){PlayerPrefs.SetString("pb.look",myLook.Code);PlayerPrefs.SetString("pb.name",myName);PlayerPrefs.SetString("pb.closet",string.Join(",",Wardrobe0));PlayerPrefs.Save();}
        if(self)self.Wear(myLook);
        SendName();
    }
    // Called at the end of StartGame. Playtests and returning players go straight to the street.
    void Introduce(){
        LoadIdentity();
        if(!testing&&!PlayerPrefs.HasKey("pb.look"))OpenCreator(true);
    }
    public void OpenCreator(bool first){
        firstLook=first;fitting=false;worn=myLook.Copy();draft=myLook.Copy();draftName=myName==""?"Player":myName;
        room=0;turn=-18;paid=null;if(first&&!PlayerPrefs.HasKey("pb.look"))Shuffle();   // nobody starts as a copy of a friend
        ScreenPage("creator");
    }
    void OpenFitting(string key){
        firstLook=false;fitting=true;worn=myLook.Copy();draft=myLook.Copy();draftName=myName;paid=null;
        room=key=="hair"?2:key=="top"||key=="legs"?3:key=="hat"?4:key=="extra"?4:3;ScreenPage("creator");
    }
    void CloseCreator(bool keep){
        if(fitting){
            if(!keep){paid=null;BackToShop();return;}
            int bits=Changed(worn,draft,out int extra);
            if(bits==0){BackToShop();return;}
            paid=draft.Copy();Request("outfit",bits|extra<<16);return;
        }
        if(keep){
            myLook=draft.Copy();myName=Trimmed(draftName);SaveIdentity();
        }else if(firstLook&&!PlayerPrefs.HasKey("pb.look")&&!testing)SaveIdentity();
        ScreenPage(firstLook?"":"pause");
        if(firstLook)Toast("E   Search the van     /     J   Work");
    }
    void BackToShop(){keepTalk=true;selected=10;ScreenPage("store");}
    static string Trimmed(string s){s=(s??"").Trim();return s.Length>14?s.Substring(0,14):s;}
    int Changed(Look a,Look b,out int extra){
        int bits=0;extra=0;
        for(int i=0;i<16;i++){
            var p=(Part)i;if(a[p]==b[p])continue;
            // A color on something you are not wearing is not a sale.
            if(p==Part.HatColor&&b[Part.Hat]==0||p==Part.HairColor&&b[Part.Hair]==0&&b[Part.Beard]==0)continue;
            bits|=1<<i;if(Exclusive(p,b[p])&&!Mine(p,b[p]))extra++;
        }
        return bits;
    }
    void WardrobeHeard(string msg){
        if(paid==null)return;
        if(msg.StartsWith("Looking sharp")){
            foreach(var p in exclusive.Keys)if(Exclusive(p,paid[p]))Wardrobe0.Add((int)p+":"+paid[p]);
            myLook=paid;paid=null;SaveIdentity();
            if(page=="creator"){soldKey="";BackToShop();Speak(Next("sold"));}
        }else if(msg.StartsWith("Need $"))paid=null;
    }
    // Whole outfits rather than sixteen dice, and nothing the player has not paid for.
    void Shuffle(){
        var r=global::Look.Street(UnityEngine.Random.Range(0,100000));
        if(fitting){for(int i=0;i<16;i++){var p=(Part)i;if(p is Part.Build or Part.Height or Part.Skin or Part.Face)r[p]=draft[p];}}
        else foreach(var p in exclusive.Keys)if(!Mine(p,r[p]))r[p]=p==Part.Hair?7:p==Part.Top?1:0;
        draft=r;Strut(Motion.Dance);
    }
    void Strut(Motion m){strut=m;strutUntil=Time.unscaledTime+2.6f;}
    void CreatorTick(){
        city.Develop();
        if(page!="creator")return;
        if(!mirror)mirror=new RenderTexture(690,810,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB){antiAliasing=4};
        float dt=Min(.05f,Time.unscaledDeltaTime);
        if(Time.unscaledTime>strutUntil){
            // Standing around looking pleased, with something silly every few seconds.
            bool still=strut!=Motion.Idle;
            strut=still?Motion.Idle:struts[strutAt++%struts.Length];strutUntil=Time.unscaledTime+(still?2.2f:2.8f);
        }
        turn+=turnSpeed*dt;turnSpeed=MoveTowards(turnSpeed,0,dt*420);
        boothZoom=MoveTowards(boothZoom,room==1||room==2?.82f:room==4?.5f:0,dt*2.4f);
        city.Pose(mirror,draft,turn,strut,dt,SmoothStep(0,1,boothZoom),"8ec5bd");
    }

    // ---------- the page ----------
    void CreatorPage(){
        Backdrop(.45f);
        float e=EaseIn,y=84+24*(1-e);
        // mirror
        Slab(64,y,500,650,cCream,26,4,8);
        Round(81,y+17,466,546,cLine,20);
        var view=new Rect(84,y+20,460,540);
        if(mirror)GUI.DrawTexture(view,mirror,ScaleMode.ScaleAndCrop,false,0,Color.white,0,17);
        else Round(view.x,view.y,view.width,view.height,"8ec5bd",17);
        var ev=Event.current;
        if(ev.type==EventType.MouseDrag&&view.Contains(ev.mousePosition)){turn-=ev.delta.x*.55f;turnSpeed=-ev.delta.x*26;ev.Use();}
        if(ToonBtn(98,y+504,44,40,"<",cCream,20))turnSpeed=220;
        if(ToonBtn(486,y+504,44,40,">",cCream,20))turnSpeed=-220;
        D(174,y+532,280,22,"Drag to turn",14,cLine,1);
        if(fitting){
            D(84,y+578,220,24,"Fitting room",16,cMuted);
            D(84,y+600,440,38,myName==""?"Player":myName,28);
        }else{
            D(84,y+584,80,44,"Name",18,cMuted);
            Slab(150,y+582,394,48,"ffffff",14,3,3);
            var input=new GUIStyle{font=roundFont,fontSize=23,alignment=TextAnchor.MiddleLeft,padding=new RectOffset(14,10,0,0),clipping=TextClipping.Clip};
            input.normal.textColor=input.focused.textColor=input.hover.textColor=C(cLine).gamma;
            GUI.skin.settings.cursorColor=C(cLine);
            draftName=GUI.TextField(new Rect(150,y+582,394,48),draftName,14,input);
        }
        var m=Tilt(-3,190,y-8);
        string title=fitting?"Second Street Clothing":firstLook?"Who are you?":"Appearance";
        float tw=Wd(title,28)+44;Slab(88,y-32,tw,50,cSun,15,3.5f,5);D(88,y-34,tw,50,title,28,cLine,1);
        GUI.matrix=m;

        // categories
        Slab(596,y,780,566,cCream,26,4,8);
        float cx=622;
        for(int i=0;i<Rooms.Length;i++){
            if(fitting&&i==0)continue;
            string name=fitting&&i==1?"Beard and glasses":Rooms[i].name;
            if(Chip(ref cx,y+22,name,room==i,18)){room=i;Strut(i==3?Motion.Fold:Motion.Nod);}
        }
        float gy=y+78;
        foreach(var p in Rooms[room].parts){
            if(fitting&&p==Part.Face)continue;
            gy=PartRow(p,622,gy,730);
        }

        // what it costs, and the way out
        float by=y+594;
        int bits=Changed(worn,draft,out int extra),cost=fitting?TownState.OutfitPrice(bits,extra):0;
        if(ToonBtn(596,by,170,56,"Surprise me",cGrape,18))Shuffle();
        if(fitting){
            if(ToonBtn(786,by,150,56,"Put it back",cCream,18,KeyCode.None,null,bits!=0)){draft=worn.Copy();Strut(Motion.No);}
            if(ToonBtn(956,by,150,56,"Leave",cCream,18)){CloseCreator(false);return;}
            if(ToonBtn(1126,by,250,56,bits==0?"Nothing changed":"Buy for "+Cash(cost),cLeaf,20,KeyCode.None,null,bits!=0&&state.wallet>=cost&&paid==null)){CloseCreator(true);return;}
            CashCorner();
        }else{
            if(!firstLook&&ToonBtn(786,by,170,56,"Cancel",cCream,18)){CloseCreator(false);return;}
            if(ToonBtn(1126,by,250,56,firstLook?"Step outside":"Done",cLeaf,22)){CloseCreator(true);return;}
        }
    }
    // One part: a label, then every option as a chip or a swatch. Returns where the next one starts.
    float PartRow(Part p,float x,float y,float w){
        string sw=draft.Swatch(p);
        int n=global::Look.Count[(int)p];
        D(x,y,300,24,global::Look.Labels[(int)p],16,cMuted);
        float cy=y+28;
        if(sw!=null){
            string[] tones=p==Part.Skin?global::Look.Skins:p==Part.HairColor?global::Look.Hairs:p==Part.LegColor?global::Look.Denims:global::Look.Cloths;
            float s=n>12?34:38,step=n>12?45:52;
            for(int i=0;i<n;i++){
                float sx=x+4+i*step;var r=new Rect(sx,cy,s,s);
                bool on=draft[p]==i,over=Over(r);
                if(on)Round(sx-6,cy-6,s+12,s+12,cSun,(s+12)/2);
                Dot(sx+s/2,cy+s/2,s+(over?3:0),tones[i],3);
                if(GUI.Button(r,"",GUIStyle.none)){draft[p]=i;Sound();}
            }
            return cy+s+16;
        }
        float cx=x;int keep=draft[p];
        for(int i=0;i<n;i++){
            draft[p]=i;string name=draft.OptionName(p);draft[p]=keep;
            bool shut=!Mine(p,i)&&!fitting,special=Exclusive(p,i)&&fitting&&!Mine(p,i);
            string label=special?name+"  +$60":name;
            float cw=Wd(label,16)+28;
            if(cx+cw>x+w){cx=x;cy+=42;}
            bool hit=Chip(ref cx,cy,label,keep==i,16,keep==i?cSun:shut?"ddd2bf":special?"f6c9d6":cPaper,shut);
            if(hit){
                if(shut)Toast(name+" is sold at Second Street Clothing");
                else{draft[p]=i;Strut(p==Part.Legs||p==Part.Shoes?Motion.Dance:p==Part.Hat||p==Part.Face?Motion.Nod:p==Part.Beard?Motion.No:Motion.Reach);}
            }
        }
        return cy+50;
    }
}
