using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static Goods;
using static Scenery;
using static UnityEngine.Mathf;
using Random=UnityEngine.Random;

// The Pinebay Daily buys pictures. Three subjects a day: one you can walk up to, one that somebody has to cause,
// one with teeth. The phone camera scores what is really in the frame, so staging a scene with friends works fine.
public partial class TownState {
    public int briefDay,briefMask,photos,frontPay;public string frontPage="";
    public static readonly (string title,string hint,int pay,string headline)[] Briefs={
        // Standing around waiting for you
        ("The big bass on Pine Street","The fiberglass one over Walt's old shop. Get all of it in.",35,"LOCAL FISH STILL LARGEST IN COUNTY"),
        ("Sunset from the pier","Stand on the pier between 5:30 and 8 PM and point it at the water.",55,"SUN GOES DOWN, RESIDENTS UNPREPARED"),
        ("A crowd","Five people in one frame. Noon works best.",45,"EXPERTS: TOWN CONTAINS PEOPLE"),
        ("Traffic","Four moving cars in one frame.",45,"PINE STREET BUSY, SAYS CAR"),
        ("Pine Street Pawn after dark","After 9 PM, from across the street.",40,"PAWN SHOP DISCOVERS NIGHT"),
        // Somebody has to make it happen
        ("Somebody flat on the pavement","Fresh is better. The paper does not ask how they got there.",80,"PAVEMENT CLAIMS ANOTHER VICTIM"),
        ("A car alarm nobody turns off","Parked cars complain when something bumps them.",70,"ALARM ENTERS THIRD HOUR"),
        ("Police running","They only run when there is somebody to run after.",120,"OFFICER SPOTTED EXERCISING"),
        ("A pickup loaded like a bad idea","Six slots or more in the bed, then step back.",75,"PHYSICS GIVES LOCAL TRUCK A PASS"),
        ("A dead car on a hook","Any project car on the hitch.",80,"CAR FINALLY MOVES, NOT ON ITS OWN"),
        // Things with teeth
        ("A deer that has not noticed you","The woods south of town. Crouching does nothing, walking slowly does.",110,"DEER DECLINES INTERVIEW"),
        ("A bear, closer than is sensible","The closer, the better it pays. Bring somebody slower than you.",220,"PHOTOGRAPHER ASKED TO STOP BY BEAR"),
        ("A wild boar from the front","It will also want a look at you.",150,"BOAR BLAMES WEATHER"),
        ("A proper catch","A fish on dry land. Pike or bigger.",95,"FISH LEAVES BAY, REGRETS IT")};
    public static int BriefOf(int day,int slot){
        // Every subject once per round, in a different order each time.
        int n=slot==2?4:5,round=day/n,from=People.Mix(round*7+slot,31,n),step=n==4?1+2*People.Mix(round,57+slot,2):1+People.Mix(round,57+slot,4);
        return slot*5+(from+day%n*step)%n;
    }
    public int Brief(int slot)=>BriefOf(day,slot);
    public bool PhotoSold(int slot)=>briefDay==day&&(briefMask&(1<<slot))!=0;
    public static int PhotoPay(int brief,int stars,bool friend)=>RoundToInt(Briefs[brief].pay*(stars>=3?1.35f:stars==2?1:.6f)*(friend?1.25f:1)/5)*5;
    // The scoring runs on the machine that held the camera, the way the counter shift does.
    string SellPhoto(int slot,Vector3 at){
        if(slot<0||slot>2)return "Nobody wants that one";
        if(briefDay!=day){briefDay=day;briefMask=0;frontPay=0;}
        if(PhotoSold(slot))return "Already printed today";
        int b=Brief(slot),pay=PhotoPay(b,Clamp(RoundToInt(at.x),1,3),at.y>0);
        briefMask|=1<<slot;photos++;rep++;Earn(pay,"Pinebay Daily, photo");
        if(pay>frontPay){frontPay=pay;frontPage=Briefs[b].headline;}
        return "Sold   /   +"+Cash(pay)+"   /   Pinebay Daily";
    }
}

public partial class Harbor {
    sealed class Shot_{public Texture2D print;public string title;public int stars,slot,day,pay;public bool friend,sent;}
    readonly List<Shot_> album=new();
    bool snapping;float zoom=50,zoomShown=50,snapAt=-9,printAt=-9,frameAt;
    Shot_ print;int framed=-1,framedStars;bool framedFriend;
    void PhotoMode(bool on){
        if(on==snapping)return;
        if(on&&(Driving||selfDown||Hauling!=null||carriedBy>=0)){Toast("Hands free first");return;}
        snapping=on;print=null;framed=-1;PlayUi(on?"tab":"click",.8f);
        if(on){third=false;zoom=zoomShown=50;tool=0;act=10;actUntil=0;Share(new Packet{op="act",tool=10});}
        else{cam.fieldOfView=fov;if(act==10)Gesture(10);}
    }
    void SnapTick(float dt){
        if(!snapping)return;
        if(Driving||selfDown||page!=""||Hauling!=null||carriedBy>=0){PhotoMode(false);return;}
        zoomShown=Lerp(zoomShown,zoom,1-Exp(-dt*12));cam.fieldOfView=zoomShown;
        if(Time.time>frameAt){frameAt=Time.time+.15f;(framed,framedStars,framedFriend)=Judge();}
    }
    // Returns true while the camera owns the mouse.
    bool SnapKeys(){
        if(Input.GetKeyDown(KeyCode.K)||snapping&&(Input.GetMouseButtonDown(1)&&print==null)){PhotoMode(!snapping);return true;}
        if(!snapping)return false;
        zoom=Clamp(zoom-Input.mouseScrollDelta.y*5,16,64);
        if(print!=null){
            if(print.slot>=0&&Input.GetKeyDown(KeyCode.E))SendPrint();
            else if(Input.GetMouseButtonDown(1)||Input.GetMouseButtonDown(0)&&Time.time-snapAt>.7f){print=null;PlayUi("paper",.6f);}
            return true;
        }
        if(Input.GetMouseButtonDown(0)&&Time.time-snapAt>.7f)Expose();
        return true;
    }
    void SendPrint(){
        if(print==null||print.sent||print.slot<0)return;
        print.sent=true;Request("photo",print.slot,V(print.stars,print.friend?1:0,0));print=null;
    }
    // How well one thing sits in the frame, 0 when it is outside, behind a wall or a speck in the distance.
    float Fits(Vector3 at,float size,float near=.05f){
        var v=cam.WorldToViewportPoint(at);
        if(v.z<.4f||v.x<.06f||v.x>.94f||v.y<.05f||v.y>.95f)return 0;
        float tall=size/(2*v.z*Tan(cam.fieldOfView*.5f*Deg2Rad));if(tall<near)return 0;
        var eye=cam.transform.position;var way=at-eye;
        if(Physics.Raycast(eye,way.normalized,out var hit,way.magnitude,Solid,QueryTriggerInteraction.Ignore)&&hit.distance<way.magnitude-size*.75f-.3f)return 0;
        float off=new Vector2(v.x-.5f,(v.y-.5f)*.8f).magnitude;
        return .15f+.45f*Clamp01(1-off*2.6f)+.4f*Clamp01(Min(tall/.3f,1.9f-tall));
    }
    float Group_(IEnumerable<Vector3> all,int need,float size){
        var each=all.Select(p=>Fits(p,size,.02f)).Where(f=>f>0).OrderByDescending(f=>f).ToArray();
        return each.Length<need?0:Min(1,.5f+.12f*(each.Length-need)+each.Take(need).Average()*.35f);
    }
    IEnumerable<Vector3> MovingCars(){for(int i=0;i<Cars;i++)if(motors[i]!=null&&motors[i].live)yield return motors[i].at+Vector3.up*.8f;}
    float Subject(int brief){
        var eye=cam.transform.position;var f=cam.transform.forward;float best=0;
        void Try(float s){if(s>best)best=s;}
        switch(brief){
            case 0:Try(Fits(V(Scenery.Bass.x,8.4f,Scenery.Bass.z),7,.12f));break;
            case 1:if(state.hour>=17.5f&&state.hour<20&&pos.x<-385&&f.x<-.72f&&f.y>-.24f&&f.y<.3f&&!Physics.Raycast(eye,f,30,Solid,QueryTriggerInteraction.Ignore))Try(.55f+.4f*Clamp01(1-Abs(f.y-.02f)*6));break;
            case 2:Try(Group_(Bodies(eye,40).Where(b=>b.code>=500&&(b.code<900||b.code>=1000)).Select(b=>b.at),5,1.7f));break;
            case 3:Try(Group_(MovingCars(),4,1.5f));break;
            case 4:if(state.hour>=21||state.hour<4.5f)Try(Fits(V(TownState.Pawn.x,2.9f,10.4f),4.5f,.12f));break;
            case 5:foreach(var b in Bodies(eye,24))if(b.code!=ownId&&(b.code<900||b.code>=1000)){var a=Body(b.code);if(a&&a.Down)Try(Fits(b.at,1.4f));}break;
            case 6:foreach(var c in city.still)if(c.alarm>Time.time&&(c.t.position-eye).sqrMagnitude<900)Try(Fits(c.t.position+Vector3.up*.8f,1.8f));break;
            case 7:foreach(var o in officers)if(o.actor&&o.actor.gameObject.activeInHierarchy&&o.actor.Speed>3.4f)Try(Fits(o.actor.transform.position+Vector3.up*1.1f,1.8f,.04f));break;
            case 8:if(state.BedUse>=6)Try(Fits(city.pickup.position+Vector3.up*1.3f,2.2f,.12f));break;
            case 9:foreach(var w in state.wrecks)if(w.state==2)Try(Fits(w.pos+Vector3.up*.8f,1.7f,.1f));break;
            case 10:case 11:case 12:
                int want=brief==10?TownState.Deer:brief==11?TownState.Bear:TownState.Boar;
                foreach(var b in beasts){
                    if(b.kind!=want||brief==10&&b.mood>=2)continue;
                    float s=Fits(b.at+Vector3.up*BeastHeight[b.kind-TownState.Rabbit],brief==11?1.5f:1.2f,.05f);
                    if(brief==11&&s>0)s*=Lerp(1.05f,.5f,InverseLerp(9,26,(b.at-eye).magnitude));
                    if(brief==12&&s>0&&Vector3.Dot(Quaternion.Euler(0,b.yaw,0)*Vector3.forward,(eye-b.at).normalized)<.35f)s*=.55f;
                    Try(s);
                }
                break;
            case 13:foreach(var h in state.heavy)if(h.kind>=12&&h.kind!=14)Try(Fits((h.cargo?city.pickup.position+Vector3.up*1.2f:h.pos+Vector3.up*.3f),1,.06f));break;
        }
        return best;
    }
    // The best paying subject in the frame that has not been printed yet.
    (int slot,int stars,bool friend) Judge(){
        int slot=-1,stars=0,best=0;bool friend=Crewmates().Any(id=>{var a=Avatar(id);return a&&a.gameObject.activeInHierarchy&&Fits(a.Down?a.Pelvis:a.transform.position+Vector3.up*1.2f,1.7f,.04f)>0;});
        for(int i=0;i<3;i++){
            if(state.PhotoSold(i))continue;
            float s=Subject(state.Brief(i));if(s<=0)continue;
            int n=s>.78f?3:s>.5f?2:1,pay=TownState.PhotoPay(state.Brief(i),n,friend);
            if(pay>best){best=pay;slot=i;stars=n;}
        }
        return (slot,stars,friend);
    }
    void Expose(){
        snapAt=printAt=Time.time;
        var (slot,stars,friend)=Judge();
        var rt=RenderTexture.GetTemporary(512,342,24);var keep=(cam.targetTexture,RenderTexture.active);
        cam.targetTexture=rt;cam.Render();cam.targetTexture=keep.targetTexture;
        RenderTexture.active=rt;var t=new Texture2D(512,342,TextureFormat.RGB24,false){name="Photo",wrapMode=TextureWrapMode.Clamp};t.ReadPixels(new Rect(0,0,512,342),0,0);t.Apply(false,false);
        RenderTexture.active=keep.active;RenderTexture.ReleaseTemporary(rt);
        print=new Shot_{print=t,slot=slot,stars=stars,friend=friend,day=state.day,title=slot<0?"Nothing the paper asked for":TownState.Briefs[state.Brief(slot)].title,pay=slot<0?0:TownState.PhotoPay(state.Brief(slot),stars,friend)};
        album.Add(print);if(album.Count>12){Destroy(album[0].print);album.RemoveAt(0);}
        // Whoever stands closest to the middle has an opinion about it.
        int code=-1;float near=.2f;
        foreach(var b in Bodies(cam.transform.position,14)){
            if(b.code<500&&!Online||b.code>=900&&b.code<1000)continue;
            var v=cam.WorldToViewportPoint(b.at);if(v.z<.4f)continue;
            float off=new Vector2(v.x-.5f,v.y-.5f).magnitude;if(off<near&&Fits(b.at,1.7f)>0){near=off;code=b.code;}
        }
        Share(new Packet{op="flash",rot=code,point=cam.transform.position+cam.transform.forward*.4f,actor=cam.transform.forward});
    }
    static readonly string[] Posing={"Wait, my good side.","No pictures. Okay, one.","Is this for the paper?","Did I blink?","That one's mine now. Legally.","My sister sells cameras."},
        CopPosing={"Delete that.","Put it down.","That better be for the paper."};
    void Flashed(Packet e){
        PlayAt("shutter",e.point,.9f);Fx.Glint(e.point,e.actor);
        if(e.rot<500)return;
        var a=Body(e.rot);if(!a||a.Down)return;
        int k=Abs(e.rot*31+(int)(state.hour*60))%100;
        if(k<55)Bark(e.rot,e.rot<600?CopPosing[k%CopPosing.Length]:Posing[k%Posing.Length]);
        a.Nudge(e.actor,.8f);
    }

    // ---------- on screen ----------
    void Finder(){
        const float x=250,y=90,w=940,h=628;
        RectF(0,0,1440,y,"0b0912",.62f);RectF(0,y+h,1440,810-y-h,"0b0912",.62f);RectF(0,y,x,h,"0b0912",.62f);RectF(x+w,y,1440-x-w,h,"0b0912",.62f);
        bool hot=framed>=0;string c=hot?cLeaf:cCream;
        for(int i=0;i<2;i++)for(int j=0;j<2;j++){
            float cx=x+i*w,cy=y+j*h;
            Round(cx-(i==0?4:58),cy-(j==0?4:4),62,8,cLine,4);Round(cx-4,cy-(j==0?4:58),8,62,cLine,4);
            Round(cx-(i==0?2:56),cy-2,58,4,c,2);Round(cx-2,cy-(j==0?2:56),4,58,c,2);
        }
        Round(719,403,3,3,cCream,1);Dot(x+34,y+34,14,Repeat(Time.time,1.2f)<.7f?cBerry:cLine,2);DOut(x+48,y+20,200,28,(50/zoomShown).ToString("0.0",System.Globalization.CultureInfo.InvariantCulture)+"x",18,"ffffff",0,1.6f);
        // Today's list
        float ly=y+h-34;
        for(int i=2;i>=0;i--){
            bool sold=state.PhotoSold(i);var b=TownState.Briefs[state.Brief(i)];bool on=framed==i;
            float lw=Wd(b.title,16,roundFont)+118;
            ly-=36;Slab(x+18,ly,lw,30,sold?"9fd8a6":on?cSun:cCream,12,2.5f,on?4:2,on||sold?1:.86f);
            Txt(x+30,ly,lw-80,30,b.title,16,sold?"3b6a44":cLine,roundFont,0,false);
            D(x+18+lw-84,ly,72,30,sold?"Sold":Cash(b.pay),16,sold?"3b6a44":cLeafDk,2);
        }
        if(hot&&print==null){
            string say=framedStars==3?"Front page":framedStars==2?"That works":"Barely. Get closer, or center it";
            float sw=Wd(say,22)+118;Slab(720-sw/2,y+20,sw,46,cSun,18,3,4);D(720-sw/2+18,y+18,sw,46,say,22);
            for(int i=0;i<3;i++)Glyph("star",720+sw/2-94+i*26,y+31,22,i<framedStars?cLine:"d9b45a",cSun);
        }
        float flash=1-(Time.time-snapAt)*5;if(flash>0)RectF(0,0,1440,810,"ffffff",flash);
        if(print!=null)Polaroid(print);
        string[] keys=print==null?new[]{"LMB","Take it","Wheel","Zoom","K","Put away"}:print.slot>=0?new[]{"E","Send to the paper  "+Cash(print.pay),"LMB","Try again"}:new[]{"LMB","Try again","K","Put away"};
        KeyBar(720-KeyBarWidth(keys)/2,744,keys);
    }
    void Polaroid(Shot_ p){
        float t=Clamp01((Time.time-printAt-.12f)*2.6f);if(t<=0)return;
        float e=1-(1-t)*(1-t)*(1-t),x=720-240,y=Lerp(830,150,e);
        var keep=Tilt(-3.5f+6*(1-e),720,y+230);
        Slab(x,y,480,430,"f7f2e4",8,3.5f,9);
        Round(x+17,y+17,446,300,cLine,4);
        GUI.DrawTexture(new Rect(x+20,y+20,440,294),p.print,ScaleMode.ScaleAndCrop,false);
        // The picture comes up slowly, the way they do.
        RectF(x+20,y+20,440,294,"e9dcb8",1-Clamp01((Time.time-printAt-.35f)*1.7f));
        Txt(x+24,y+324,432,48,p.title,21,cLine,titleFont,1,true);
        if(p.slot>=0){
            for(int i=0;i<3;i++){float pop=SmoothStep(0,1,(Time.time-printAt-.7f-i*.16f)*6);if(pop>0)Glyph("star",x+150+i*42-6*(pop-1),y+382,30*pop+2,i<p.stars?cSun:"d8ceb6","f7f2e4");}
            if(p.friend)Note(x+300,y+384,170,"+ a friend in it",16,cBerry,-4);
            else D(x+300,y+380,150,34,Cash(p.pay),24,cLeafDk,1);
        }else Note(x+110,y+382,260,"nice though",20,cMuted,-3,1);
        GUI.matrix=keep;
    }
    // Work tab: what the paper wants today, and the last few prints.
    void PhotosApp(float x,float y,float w){
        float sx=x+24,sw=w-48;
        for(int i=0;i<3;i++){
            var b=TownState.Briefs[state.Brief(i)];bool sold=state.PhotoSold(i);float ry=y+i*92;
            Slab(sx,ry,sw,82,sold?"dff0d8":"ffffff",16,3,4);
            string fill=i==0?cSky:i==1?cOrange:cBerry;
            Slab(sx+14,ry+17,46,46,fill,12,2.5f,0);Glyph(sold?"check":"camera",sx+24,ry+27,26,cLine,fill);
            D(sx+76,ry+6,sw-190,30,Fit(b.title,18,sw-196),18);
            Txt(sx+76,ry+36,sw-96,40,sold?"Printed. Look for it on the kitchen floor of somebody with a dog.":b.hint,13,"4a4050",roundFont,3,true);
            D(sx+sw-120,ry+6,106,30,sold?"Sold":Cash(b.pay),19,cLeafDk,2);
        }
        float ay=y+290;
        if(album.Count==0){
            Slab(sx,ay,sw,122,cPaper,16,3,3);
            Txt(sx+24,ay+12,sw-48,98,"Point, shoot, get paid. A friend in the frame adds 25%. Nobody checks whether the friend fell over by accident.",16,"4a4050",roundFont,3,true);
        }else{
            for(int k=0;k<4&&k<album.Count;k++){
                var p=album[album.Count-1-k];float px=sx+4+k*126,py=ay+4+(k%2)*6;
                var keep=Tilt(k%2==0?-3:2.5f,px+56,py+50);
                Slab(px,py,114,102,"f7f2e4",5,2.5f,4);GUI.DrawTexture(new Rect(px+7,py+7,100,68),p.print,ScaleMode.ScaleAndCrop,false);
                D(px+4,py+75,106,24,p.sent?"Sold":"Day "+p.day,13,p.sent?cLeafDk:cMuted,1);GUI.matrix=keep;
            }
        }
        if(ToonBtn(sx,y+426,sw,48,"Open the camera",cLeaf,20,KeyCode.K,"K")){ScreenPage("");PhotoMode(true);}
    }
}
