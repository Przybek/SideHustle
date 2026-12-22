using UnityEngine;
using static Scenery;
using static UnityEngine.Mathf;
using static Goods;

// CARS owner. What each seat sees. The driver watches the road, the passenger reads the load and the
// route, the people on the bed watch their own grip. Alone in the truck you get all of it.
public partial class Harbor {
    void DashHud(){
        int seat=SlotOf(ownId);
        bool wheel=seat==0,alone=passenger<0;
        if(seat<2){SpeedCard();FuelDial(1119,734);}
        else GripCard();
        if(seat==1||seat==0&&alone||seat>1)LoadCard();
        float v=Abs(speed)+Abs(slide);
        if(seat>1){
            string[] keys={"Space","Hold on","LMB","Steady the load","F",v>2.2f?"Bail out":"Hop down"};
            KeyBar(720-KeyBarWidth(keys)/2,728,keys);return;
        }
        if(wheel){
            if(DeadEngine)Prompt("F",v<1?"Get out and push":"Out of gas","Friends push with Shift + W, you steer");
            else if(v<1)Prompt("F",state.InPawnZone?"Park at "+Names.Pawn:"Leave pickup",null);
            else if(state.InPawnZone)Prompt("Space","Brake for "+Names.Pawn,null);
        }else if(driver<0)Prompt("W","Grab the wheel","Nobody is driving");
        else if(v<2.2f)Prompt("F","Leave passenger seat",null);
    }
    void SpeedCard(){
        Slab(1186,660,226,124,cCream,22,3.5f,6);
        string gear=Riding?"PAX":speed<-.12f?"R":Abs(speed)<.1f?"P":airborne?"!":"D";
        Dot(1222,700,40,airborne?cBerry:cSun,3);D(1202,680,40,40,gear,gear.Length>1?13:19,cLine,1);
        D(1246,662,104,70,RoundToInt(Abs(speed)*2.237f).ToString("00"),52,cLine,2);
        D(1354,690,54,30,"MPH",16,cMuted);
        for(int j=0;j<16;j++)Round(1204+j*12.4f,738,9,8,j<Abs(speed)*1.04f?(j>12?cBerry:cSun):"e3d6bb",3);
        B(1204,752,120,24,"Bed  "+state.BedUse+" / "+state.CargoMax,14,cMuted);
        D(1290,752,104,24,Cash(state.CargoValue),15,cLeafDk,2);
    }
    float needle=1;
    void FuelDial(float cx,float cy){
        Slab(cx-59,660,118,124,cCream,22,3.5f,6);
        float fuel=Clamp01(state.Fuel*.01f);
        if(Event.current.type==EventType.Repaint)needle=Lerp(needle,fuel+(speed>1?.012f*Sin(Time.time*7):0),1-Exp(-Time.deltaTime*3));
        for(int i=0;i<=8;i++){
            float a=PI*(1-i/8f);
            Round(cx+Cos(a)*43-3.5f,cy-Sin(a)*43-3.5f,7,7,i<2?cBerry:i%4==0?cLine:"cbbd9f",3.5f);
        }
        float n=PI*(1-Clamp01(needle));
        for(int i=0;i<12;i++){float r=i*3.05f,w=6.5f-i*.3f;Round(cx+Cos(n)*r-w/2,cy-Sin(n)*r-w/2,w,w,cBerry,w/2);}
        Round(cx-6,cy-6,12,12,cLine,6);
        D(cx-54,cy+4,24,20,"E",14,cBerry,1);D(cx+30,cy+4,24,20,"F",14,cLine,1);
        bool low=fuel<.18f,blink=Repeat(Time.time*(DeadEngine?3.2f:1.6f),1)<.6f;
        bool flat=state.flat!=0;
        string say=DeadEngine?"EMPTY":flat?"FLAT TIRE":low?"LOW FUEL":"FUEL";
        D(cx-54,cy+22,108,22,say,flat||low?13:14,(flat||low)&&blink?cBerry:cMuted,1);
        if(low||flat)Dot(cx+42,674,13,blink?cBerry:"8d4a45",2.5f);
    }
    // Load and route. One glance: is it tied, is it moving, where to.
    void LoadCard(){
        bool any=state.BedUse>0;
        float x=1060,y=606;
        Slab(x,y,352,46,cPaper,16,3,4);
        string word=!any?"Empty bed":!state.loose?"Tied down":unrest>.7f?"Going over!":unrest>.3f?"Sliding":"Loose";
        D(x+14,y,104,46,word,16,unrest>.3f&&state.loose&&any?cBerry:cLine);
        float hold=!any?1:1-unrest;
        for(int i=0;i<8;i++)Round(x+116+i*9.5f,y+17,7,12,any&&i<CeilToInt(hold*8)?(hold<.45f?cBerry:hold<.75f?cSun:cLeaf):"e3d6bb",2.5f);
        if(markerName==""){B(x+206,y,136,46,"No destination",14,cMuted);return;}
        // The rim dot points where to turn.
        var to=marker-state.truck;to.y=0;
        float turn=Vector3.SignedAngle(Heading*Vector3.back,to,Vector3.up)*Deg2Rad;
        Dot(x+224,y+23,28,cCream,2.5f);
        Round(x+224+Sin(turn)*13-6,y+23-Cos(turn)*13-6,12,12,cBerry,6);
        Txt(x+246,y+3,100,22,markerName,13,cLine,roundFont,0,false);
        D(x+246,y+21,100,20,RoundToInt(Distance(marker))+" m",14,cLeafDk);
    }
    void GripCard(){
        float grip=1-hang[Max(2,SlotOf(ownId))];
        Slab(1186,660,226,124,grip<.4f?cBerry:cCream,22,3.5f,6);
        string ink=grip<.4f?cCream:cLine;
        D(1204,668,190,40,act==8?"Holding on":act==7?"On the load":grip<.4f?"HOLD ON!":"Your grip",24,ink);
        for(int i=0;i<10;i++)Round(1204+i*19.4f,714,15,18,i<CeilToInt(grip*10)?grip<.4f?cSun:cLeaf:"b9ab8d",4);
        B(1204,740,190,32,act==7?"One hand on cargo slips sooner":"Bumps and crashes loosen it",13,grip<.4f?cCream:cMuted);
    }
}
