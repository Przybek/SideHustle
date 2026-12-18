using UnityEngine;
using System.Linq;
using static Scenery;
using static TownState;
using static UnityEngine.Mathf;

// Both atlases sample the same street grid in world metres. North is always up.
public partial class Harbor {
    const string paper="f5eace",ink="1d2330",orange="ee623a",teal="157764";
    Texture2D grid,arrow;
    int mapTab;
    void MakeAtlas(){
        const int w=1080,h=920;
        var pixels=new Color32[w*h];
        Color road=C("fff8e4"), trunk=C("ffd28c"),edge=C("928c82"), sea=C("73acc6");
        Color[] land={C("d5baa4"),C("afc998"),C("d5cdb3"),C("b0b7bc"),C("d9cbbb")};
        var rng=new System.Random(828);
        for(int j=0;j<h;j++)for(int i=0;i<w;i++){
            int x=i-w/2,z=j-h/2,dx=Abs(x-RoundToInt(x/80f)*80),dz=Abs(z-RoundToInt(z/64f)*64);
            int k=z < -192?1:x>240?2:x< -240?3:z>=64?0:4;
            int d=Min(dx,dz);
            Color c=land[k];
            if(Abs(x)>420||Abs(z)>340)c=x< -420?sea:land[1]*.86f;
            else if(Abs(x)<=406&&Abs(z)<=326&&d<=7){
                c=d==7?edge:Abs(x)<=6||Abs(z)<=6?trunk:road;
            }else if(d>=11&&d<21&&k!=1&&((dx<21&&dz%17>3)||(dz<21&&dx%19>3))) c*=.897f;
            else if(d>10&&d<14&&k==1)c*=.91f;
            c*=.968f+.064f*(float)rng.NextDouble();c.a=1;
            pixels[j*w+i]=c;
        }
        grid=new Texture2D(w,h,TextureFormat.RGBA32,false);
        grid.wrapMode=TextureWrapMode.Clamp;grid.SetPixels32(pixels);grid.Apply(false,true);
        arrow=new Texture2D(48,48,TextureFormat.RGBA32,false);
        for(int y=0;y<48;y++)for(int x=0;x<48;x++){
            float side=Abs(x-23.5f);
            bool inside=side<(46-y)*.452f&&y>10-side*.42f;
            bool fill=side<(37-y)*.445f&&y>15-side*.42f;
            arrow.SetPixel(x,y,inside?(fill?Color.white:C(ink)):Color.clear);
        }
        arrow.wrapMode=TextureWrapMode.Clamp;arrow.Apply(false,true);
    }
    void Disc(float x,float y,float diameter,string fill,string caption="",int size=15,string fg=foam){
        Round(x-diameter/2,y-diameter/2,diameter,diameter,fill,diameter/2);
        if(caption!="")T(x-diameter/2,y-diameter/2-1,diameter,diameter,caption,size,fg,true,1);
    }
    // Snap to a street segment. Link parallel streets at a junction in the direction
    // of the other endpoint. The last few metres to a doorstep stay a dotted walk.
    static Vector3 Road(Vector3 p,out bool east){
        float x=Clamp(Mathf.Round(p.x/80)*80,-400,400);
        float z=Clamp(Mathf.Round(p.z/64)*64,-320,320);
        east=Abs(p.z-z)<=Abs(p.x-x);
        return east?V(Clamp(p.x,-400,400),0,z):V(x,0,Clamp(p.z,-320,320));
    }
    void Route(Rect rect,Vector3 centre,float scale){
        Vector3 here=pos;
        void Line(Vector3 end,bool walk=false){
            var origin=new Vector2(rect.center.x+(here.x-centre.x)*scale,rect.center.y-(here.z-centre.z)*scale);
            var delta=new Vector2(end.x-here.x,here.z-end.z)*scale;
            here=end;
            float length=delta.magnitude;
            if(length<.01f)return;
            var step=delta/length;
            var clip=new Rect(rect.x+3,rect.y+3,rect.width-6,rect.height-6);
            for(float q=0;q<length;q+=walk?7:3.3f){
                var p=origin+step*q;
                if(clip.Contains(p))Disc(p.x,p.y,walk?3.7f:4.7f,"d64e28");
            }
        }
        var a=Road(pos,out var east);
        var b=Road(marker,out var eastDest);
        if(Distance(marker)<14){Line(marker,true);return;}
        Line(a,true);
        if(east!=eastDest)Line(east?V(b.x,0,a.z):V(a.x,0,b.z));
        else if(east&&a.z!=b.z){
            float j=Clamp(a.x>b.x?Ceil(b.x/80):Floor(b.x/80),-5,5)*80;
            Line(V(j,0,a.z));Line(V(j,0,b.z));
        }else if(!east&&a.x!=b.x){
            float j=Clamp(a.z>b.z?Ceil(b.z/64):Floor(b.z/64),-5,5)*64;
            Line(V(a.x,0,j));Line(V(b.x,0,j));
        }
        Line(b);Line(marker,true);
    }
    void Atlas(Rect r,Vector3 centre,float scale,bool mini,Vector3[] list=null,string[] names=null){
        float X(float x)=>r.center.x+(x-centre.x)*scale;
        float Y(float z)=>r.center.y-(z-centre.z)*scale;
        float ClampX(float x)=>Clamp(x,r.x+10,r.xMax-10);
        float ClampY(float y)=>Clamp(y,r.y+10,r.yMax-10);
        GUI.DrawTextureWithTexCoords(r,grid,new Rect(.5f+(centre.x-r.width/(2*scale))/grid.width,.5f+(centre.z-r.height/(2*scale))/grid.height,
                                                       r.width/(scale*grid.width),r.height/(scale*grid.height)));
        if(markerName!="")Route(r,centre,scale);
        void Dot(Vector3 v,string col,string letter="",int size=18){
            float x=X(v.x),y=Y(v.z);
            if(x!=ClampX(x)||y!=ClampY(y))return;
            Disc(x,y,size+3,foam);
            Disc(x,y,size,col,letter,13);
        }
        if(!mini){
            void Zone(int x,int z,string text){
                T(X(x)-80,Y(z)-11,160,22,text,17,"675f55",true,1);
            }
            Zone(-320,226,"WEST DOCKS"); Zone(120,226,"DOWNTOWN");
            Zone(320,162,"OAK HEIGHTS"); Zone(40,-286,"PINE WOODS");
            for(int i=0;i<list.Length;i++){
                string name=names[i];
                float x=ClampX(X(list[i].x)),y=ClampY(Y(list[i].z));
                if(i>0&&Vector2.Distance(new Vector2(x,y),new Vector2(X(list[i-1].x),Y(list[i-1].z)))<31){
                    x=ClampX(x+31);y=ClampY(y+i%2*12);
                }
                if(name=="Pickup"&&Vector3.Distance(Pawn,state.truck)<43)x=ClampX(x-27);
                var pin=new Rect(x-15,y-15,30,30);
                Disc(x,y,32,foam);
                Disc(x,y,28,pin.Contains(Event.current.mousePosition)||name==markerName?orange:ink,(i+1).ToString(),18);
                if(GUI.Button(pin,"",GUIStyle.none)){Sound();Track(name,list[i]);}
            }
        }else{
            for(int i=0;i<Bins.Length;i++){
                bool has=false;
                foreach(var f in state.finds)if(f.source==i+1){has=true;break;}
                if(has)Dot(Bins[i],teal,"",8);
            }
            foreach(var d in Desks)Dot(d,ink,"",7);
            Dot(Pawn,"b93c26","$");Dot(Table,"754374","7");Dot(Lot,"6b4d2b","L");
            if(!Driving)Dot(state.truck,"1c5588","T");
        }
        foreach(var p in peers)if(p.ready)Dot(p.player,"9e4591","",11);
        foreach(var g in guests)if(g.Value.gameObject.activeSelf)Dot(g.Value.position,"9e4591","",11);
        if(markerName!=""){
            float x=ClampX(X(marker.x)),y=ClampY(Y(marker.z));
            if(mini||!names.Contains(markerName)){
                Disc(x,y,20+2*Sin(Time.unscaledTime*5),foam);Disc(x,y,16,orange);Disc(x,y,6,foam);
            }
        }
        float px=X(pos.x),py=Y(pos.z);
        var saved=GUI.matrix;
        if(!mini){px=ClampX(px);py=ClampY(py);}
        GUI.matrix=saved*Matrix4x4.TRS(V(px,py,0),Quaternion.Euler(0,0,yaw),Vector3.one);
        GUI.DrawTexture(new Rect(-13,-13,26,26),arrow);
        GUI.matrix=saved;
    }
    void Mini(){
        Round(22,578,244,211,ink,8,.35f);
        Round(22,574,244,211,ink,8);
        Atlas(new Rect(27,579,234,140),pos,Driving?.88f:1.55f,true);
        Disc(244,596,23,ink,"N");
        RectF(27,719,234,3,yellow);
        Disc(47,753,28,yellow,"M",18,ink);
        T(70,728,188,25,Borough.Area(pos).ToUpperInvariant(),20,foam,true);
        T(70,753,180,25,"DAY "+state.day+"     "+state.Clock,15,sub);
        if(markerName!=""){
            Round(22,534,244,36,ink,5);
            RectF(22,534,5,36,orange);
            T(34,534,158,36,markerName,16);
            T(188,534,68,36,RoundToInt(Distance(marker))+" m",17,yellow,true,2);
        }
    }
    void MapApp(){
        bool shops=mapTab==1,loot=mapTab==2;
        Vector3[] places=shops?Desks:loot?Bins:new[]{Pawn,Table,Lot,Yard,Pier,state.truck};
        string[] names=shops?StoreNames:loot?BinNames:new[]{"Pine Pawn","Lucky Gull","Lot 07","Salvage","Pier","Pickup"};
        float lift=14*(1-EaseIn);
        Round(81,141+lift,802,620,"05080e",12,.5f);
        Round(80,131+lift,802,620,ink,12);
        Decal(92,52+lift,"PINEBAY STREET MAP",34,yellow,ink,-2);
        ShadowText(724,62+lift,630,40,(Borough.Area(pos)+"     "+state.Clock).ToUpperInvariant(),21,foam);
        Round(884,131+lift,476,620,"0d1420",12,.9f);
        Atlas(new Rect(87,138+lift,788,606),Vector3.zero,.86f,false,places,names);
        for(int i=0;i<3;i++)if(Btn(894+i*153,143,145,44,new[]{"Town","Shops","Finds"}[i],mapTab==i,yellow,18))mapTab=i;
        for(int i=0;i<places.Length;i++){
            float y=202+i*53;
            var hit=new Rect(894,y,451,51);
            bool empty=loot&&!state.finds.Exists(o=>o.source==i+1);
            bool on=hit.Contains(Event.current.mousePosition);
            if(on)Round(890,y+1,462,49,yellow,6);
            Disc(915,y+25,29,names[i]==markerName?orange:on?ink:"f5eace",(i+1).ToString(),18,names[i]==markerName||on?foam:ink);
            T(944,y,310,51,names[i]+(empty?"  •  empty":""),19,on?ink:empty?"7c818b":foam,!empty);
            T(1257,y,81,51,RoundToInt(Distance(places[i]))+" m",17,on?ink:mint,false,2);
            RectF(894,y+51,451,1,"2b3547");
            if(GUI.Button(hit,"",GUIStyle.none)){Sound();Track(names[i],places[i]);}
        }
        if(markerName=="")T(895,690,455,40,"Choose a destination to set a waypoint.",17,sub);
        else if(Btn(894,689,451,43,"Clear   /   "+markerName,false))markerName="";
        float hx=1180;
        if(Hint(ref hx,768,"ESC","Close"))ScreenPage("");
    }
}

