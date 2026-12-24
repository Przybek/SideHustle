using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using static Scenery;
using static TownState;
using static UnityEngine.Mathf;

// Photo assignments, taken by a bot: what counts as a picture, who gets paid, and whether the lens comes off clean.
public partial class Harbor {
    partial void PhotoPart(ref IEnumerator run)=>run=PhotoChecks();
    static int PhotoDayFor(int job){for(int d=1;d<20;d++)if(PhotoSlot(d,job)>=0)return d;return -1;}
    static int PhotoShotId(int day,int job,int stars)=>day%1000*1000+job*10+stars;
    // Walks round a subject until the view fits. Only spots where a person really fits count.
    bool PhotoStand(int job,Vector3 target,float face,Func<PhotoVerdict,bool> good,params float[] dists){
        foreach(float d in dists)for(int k=0;k<16;k++){
            float turn=face+(k%2==0?k/2:-(k+1)/2)*22.5f;
            var p=target+Quaternion.Euler(0,turn,0)*Vector3.forward*d;p.y=Region.Ground(p.x,p.z)+.11f;
            if(Wet(p))continue;
            body.enabled=false;Physics.SyncTransforms();
            bool shut=Physics.CheckCapsule(p+Vector3.up*.5f,p+Vector3.up*1.5f,.27f,Solid,QueryTriggerInteraction.Ignore);
            body.enabled=true;if(shut)continue;
            Teleport(p);Face(target);Physics.SyncTransforms();
            if(good(PhotoCheck(job)))return true;
        }
        return false;
    }
    void PhotoRules(){
        // ---------- three a day ----------
        bool distinct=true,fresh=true;var seen=new bool[PhotoList.Length];
        for(int d=1;d<=60;d++)for(int i=0;i<PhotoSlots;i++){
            int job=PhotoPick(d,i);seen[job]|=d<=8;
            distinct&=job==PhotoPick(d,i)&&PhotoSlot(d,job)==i&&PhotoPools[i].Contains(job);fresh&=job!=PhotoPick(d+1,i);
        }
        Must(distinct&&fresh&&seen.All(b=>b),"photo / three different assignments a day, new ones tomorrow, all of them within eight days");
        Must(Headlines.Length==PhotoList.Length&&PhotoFine.Length==PhotoList.Length&&Enumerable.Range(0,PhotoList.Length).All(j=>PhotoPay(j,0)==0&&PhotoPay(j,1)>0&&PhotoPay(j,1)<PhotoPay(j,2)&&PhotoPay(j,2)<PhotoPay(j,3)&&PhotoPay(j,3)==PhotoList[j].pay),"photo / better pictures pay better");
        Must(Enumerable.Range(0,PhotoList.Length).All(j=>(PhotoList[j].place!=null)==(PhotoPlace(j)!=Vector3.zero)),"photo / every named place is on the map");
        // ---------- one payout ----------
        var t=Fresh();int job0=PhotoPick(t.day,0),other=Enumerable.Range(0,PhotoList.Length).First(j=>PhotoSlot(t.day,j)<0),cash=t.wallet;
        t.PhotoSell(job0,1);int one=t.wallet-cash;t.PhotoSell(job0,1);t.PhotoSell(job0,0);
        Must(one==PhotoPay(job0,1)&&t.wallet==cash+one&&t.PhotoBest(0)==1,"photo / the same quality is paid once");
        t.PhotoSell(job0,9);t.PhotoSell(job0,3);t.PhotoSell(job0,2);
        Must(t.wallet==cash+PhotoList[job0].pay&&t.PhotoBest(0)==3&&t.photoSold==1,"photo / a retake pays the difference, stars stop at three");
        t.PhotoSell(other,3);t.PhotoSell(-4,3);t.PhotoSell(99,3);t.PhotoSell(PhotoPick(t.day,1),-5);
        Must(t.wallet==cash+PhotoList[job0].pay,"photo / nothing for pictures nobody asked for");
        var copy=JsonUtility.FromJson<TownState>(JsonUtility.ToJson(t));Must(copy.PhotoBest(0)==3&&copy.photoSold==1,"photo / stars are saved");
        copy.day++;Must(copy.PhotoBest(0)==0,"photo / a new day starts empty");
        cash=copy.wallet;copy.PhotoSell(PhotoPick(copy.day,2),2);Must(copy.wallet>cash&&copy.PhotoBest(2)==2&&copy.PhotoBest(0)==0,"photo / yesterday's stars are cleared by the first sale");
        // ---------- a town from before the paper called ----------
        string json=JsonUtility.ToJson(Fresh());
        foreach(string field in new[]{"\"photoDay\":","\"photoSold\":","\"photoStars\":"}){
            int a=json.IndexOf(field);if(a<0)continue;
            int b=field.Contains("Stars")?json.IndexOf(']',a)+1:json.IndexOfAny(new[]{',','}'},a);
            json=json[b]==','?json.Remove(a,b-a+1):json.Remove(a-1,b-a+1);
        }
        var old=JsonUtility.FromJson<TownState>(json);old.photoStars=null;
        Must(!json.Contains("photo")&&old.PhotoBest(0)==0,"photo / an older save reads as no pictures");
        old.EnsureStreet();cash=old.wallet;old.PhotoSell(PhotoPick(old.day,1),3);Must(old.photoStars.Length==PhotoSlots&&old.wallet>cash,"photo / and can sell its first one");
    }
    IEnumerator PhotoChecks(){
        PhotoRules();
        var keep=state;var back=(pos,yaw,pitch,fov,workTab,tool,third,holstered);
        state=Fresh();state.wallet=500;SyncProps(false);CoreStage();speed=0;
        void Zoom(float z){photoZoom=photoWant=z;cam.fieldOfView=PhotoFov;}
        // ---------- the lens ----------
        fov=70;ApplyControls();Teleport(V(13,.11f,-4.55f));Face(NeighborSites[0]+Vector3.up*1.25f);yield return Beats(.4f);
        third=true;tool=1;PhotoRaise();yield return Beats(.1f);
        Must(photoUp&&!third&&tool==0&&holstered,"photo / the camera takes both hands");
        photoWant=5;yield return Beats(.9f);Must(cam.fieldOfView<17&&cam.fieldOfView>12,"photo / zoom narrows the view to "+cam.fieldOfView.ToString("F1"));
        PhotoLower();Must(!photoUp&&cam.fieldOfView==fov&&third&&tool==1,"photo / lowering it gives everything back");
        third=false;tool=0;fov=84;ApplyControls();PhotoRaise();photoWant=3;yield return Beats(.3f);ScreenPage("map");PhotoTick(.02f);
        Must(!photoUp&&cam.fieldOfView==84,"photo / opening a page puts the camera away");ScreenPage("");
        PhotoRaise();photoWant=4;yield return Beats(.3f);PhotoClear();Must(!photoUp&&cam.fieldOfView==84&&!photoPrint&&!photoEye,"photo / leaving town clears the lens and the print");
        fov=70;ApplyControls();
        var couch=state.SpawnHeavy(1,pos+Vector3.right,0);couch.a=ownId;PhotoRaise();Must(!photoUp,"photo / no camera while carrying a couch");state.heavy.Remove(couch);RefreshHeavy();
        // ---------- judging Ray ----------
        yield return Beats(.2f);notice="";var ray=city.neighbors[0];Vector3 chest=ray.transform.position+Vector3.up*1.25f;
        Teleport(V(13,.11f,-4.55f));Face(chest);Physics.SyncTransforms();
        var v=PhotoCheck(0);Must(v.stars==3,"photo / Ray, close and centred, gets three stars ("+v.stars+" "+v.why+")");
        float aimed=yaw;yaw+=24;Look();v=PhotoCheck(0);Must(v.stars is 1 or 2,"photo / off centre costs a star ("+v.stars+" "+v.why+")");
        yaw=aimed+180;Look();v=PhotoCheck(0);Must(v.stars==0&&v.why==PhotoMiss.Behind,"photo / nothing for what is behind the camera");
        yaw=aimed+75;Look();v=PhotoCheck(0);Must(v.stars==0&&v.why is PhotoMiss.Out or PhotoMiss.Behind,"photo / nothing outside the frame");
        yaw=aimed;Look();
        var wall=new GameObject("Test wall").AddComponent<BoxCollider>();wall.size=V(4,4,.2f);wall.transform.position=V(13,1.6f,-5.6f);Physics.SyncTransforms();
        v=PhotoCheck(0);Must(v.stars==0&&v.why==PhotoMiss.Hidden,"photo / a wall in between ("+v.why+")");wall.enabled=false;Destroy(wall.gameObject);Physics.SyncTransforms();
        var turned=ray.transform.rotation;ray.transform.rotation=turned*Quaternion.Euler(0,180,0);v=PhotoCheck(0);ray.transform.rotation=turned;
        Must(v.back&&v.stars==1,"photo / the back of a head is worth one star");
        Teleport(V(13,.11f,9));Face(chest);Physics.SyncTransforms();v=PhotoCheck(0);
        Must(v.stars==0&&v.why==PhotoMiss.Far,"photo / too far without the zoom ("+v.stars+" "+v.why+")");
        Zoom(4);v=PhotoCheck(0);Must(v.stars>0,"photo / the zoom brings him back ("+v.stars+" "+v.why+")");
        state.hour=23;LightWorld();v=PhotoCheck(0);Must(v.stars==0&&v.why==PhotoMiss.Dark,"photo / the flash does not reach across the street at night ("+v.why+")");
        Zoom(1);Teleport(V(13,.11f,-4.55f));Face(chest);Physics.SyncTransforms();v=PhotoCheck(0);Must(v.stars>0,"photo / but it reaches the counter");
        state.hour=11;LightWorld();
        // ---------- a picture that sells ----------
        state.day=8;int cash=state.wallet;      // Ray, a car alarm and the fish stall: nothing else can wander into this frame
        PhotoRaise();yield return Beats(.45f);notice="";
        Must(photoLive.stars>0&&photoLive.job==0,"photo / the finder recognises the subject");yield return Shot("photo-finder");
        PhotoSnap();int got=photoPrintStars;
        Must(got>=2&&state.wallet==cash+PhotoPay(0,got)&&state.PhotoBest(PhotoSlot(state.day,0))==got&&photoPrint,"photo / printed with "+got+" stars for "+(state.wallet-cash));
        yield return Beats(1);cash=state.wallet;PhotoSnap();Must(state.wallet-cash==PhotoPay(0,Max(got,photoPrintStars))-PhotoPay(0,got),"photo / the second one like it pays nothing");
        yield return Beats(1.9f);PhotoLower();yield return Beats(.2f);notice="";photoPrintAt=Time.unscaledTime-2;Must(cam.fieldOfView==fov,"photo / view is back to normal");yield return Shot("photo-print");
        // ---------- people who say things ----------
        state.photoStars[0]=state.photoStars[1]=state.photoStars[2]=0;cash=state.wallet;var here=pos;int today=state.day;var subject=ray.transform.position;
        string Claim(int job,int stars,Vector3 actor,Vector3 at,int day=0,int who=3)=>ApplyAction("photo-shot",PhotoShotId(day==0?today:day,job,stars),actor,at,0,who);
        int elsewhere=Enumerable.Range(0,PhotoList.Length).First(j=>PhotoSlot(today,j)<0);
        Claim(0,3,here+V(300,0,0),subject);Claim(0,3,here,subject+V(9,0,0));Claim(0,3,V(float.NaN,0,0),subject);Claim(0,3,here,subject,today+1);Claim(elsewhere,3,here,here);Claim(0,0,here,subject);
        ApplyAction("photo-shot",-31,here,subject,0,3);ApplyAction("photo-shot",int.MaxValue,here,subject,0,3);
        Must(state.wallet==cash,"photo / the host turns down far away, wrong place, wrong day and wrong subject");
        Claim(0,9,here,subject);Claim(0,9,here,subject);Must(state.wallet==cash+PhotoList[0].pay&&state.PhotoBest(PhotoSlot(today,0))==3,"photo / nine claimed stars count as three, once");
        // ---------- the rest of the list, on foot and alone ----------
        yield return Beats(.6f);notice="";
        Teleport(V(127,.11f,133));Face(NeighborSites[4]+Vector3.up*1.2f);yield return Beats(.9f);var leon=city.neighbors[4];
        Must(PhotoStand(3,leon.transform.position+Vector3.up*1.25f,180,q=>q.stars>0,4.2f,5.2f),"photo / Leon can be caught dancing ("+PhotoCheck(3).why+")");yield return Shot("photo-dance");
        Teleport(V(127,.11f,137.53f-2.4f));Face(leon.transform.position+Vector3.up*1.25f);yield return Beats(.9f);v=PhotoCheck(3);Must(v.stars>0||v.why==PhotoMiss.Chatty,"photo / up close he stops to talk ("+v.stars+" "+v.why+")");
        Teleport(PhotoPlace(1)+V(-3.6f,0,-1.2f));yield return Beats(.7f);Must(PhotoStand(1,V(26,1.36f,-23),-109,q=>q.stars>0,3.6f,4.6f),"photo / somebody is on the phone by the van ("+PhotoCheck(1).why+")");
        Teleport(V(27,.13f,95.5f));yield return Beats(.7f);
        var sitter=Enumerable.Range(0,city.Workers).Select(i=>city.Worker(i)).Where(a=>PhotoDoes(2,a)&&PhotoGap(a.transform.position,PhotoPlace(2))<8).ToArray();
        Must(sitter.Any(a=>PhotoStand(2,(a.Pelvis+a.Crown)*.5f,a.transform.eulerAngles.y,q=>q.stars>0,3.2f,4.4f)),"photo / the green has somebody sitting down");
        Teleport(V(-192,.11f,6.5f));yield return Beats(.7f);var val=city.neighbors[3];Must(PhotoStand(11,val.transform.position+Vector3.up*1.2f,180,q=>q.stars>0,3.8f,4.8f),"photo / Val can be photographed at the garage ("+PhotoCheck(11).why+")");
        Teleport(FishStall+V(2.4f,.1f,.4f));yield return Beats(.5f);Must(PhotoStand(9,FishStall+V(.16f,1.14f,.55f),90,q=>q.stars>1,1.8f,2.4f),"photo / the fish hold still ("+PhotoCheck(9).why+")");
        notice="";yield return Shot("photo-fish");
        // ---------- the river in the evening ----------
        Teleport(V(-413,.11f,86));yaw=237;pitch=-1;Look();Physics.SyncTransforms();state.hour=12;LightWorld();v=PhotoCheck(10);Must(v.stars==0&&v.why==PhotoMiss.Hour,"photo / noon is not a sunset ("+v.why+")");
        state.hour=18.8f;LightWorld();v=PhotoCheck(10);
        for(int i=0;i<6&&v.stars<2;i++){Teleport(V(-413,.11f,80-i*5));Look();Physics.SyncTransforms();v=PhotoCheck(10);}
        Must(v.stars>=2,"photo / the sun goes down over the water ("+v.stars+" "+v.why+")");PhotoRaise();yield return Beats(.4f);notice="";yield return Shot("photo-sunset");PhotoLower();
        state.day=PhotoDayFor(10);cash=state.wallet;string said=Claim(10,2,pos,v.at,state.day);Must(state.wallet==cash+PhotoPay(10,2),"photo / the host agrees about the hour ("+said+")");
        yaw=90;Look();Must(PhotoCheck(10).stars==0,"photo / the town is not the river");state.hour=11;LightWorld();
        // ---------- the truck ----------
        state.truck=Region.OnLand(V(-400,0,88));state.heading=0;speed=0;city.PlacePickup(state.truck,Heading);Physics.SyncTransforms();
        Must(PhotoStand(7,state.truck+Vector3.up,90,q=>q.stars>0,6.5f,8.5f),"photo / the pickup by the pier ("+PhotoCheck(7).why+")");
        state.truck=Region.OnLand(V(24,0,-12));state.heading=270;city.PlacePickup(state.truck,Heading);Physics.SyncTransforms();
        Must(PhotoStand(7,state.truck+Vector3.up,0,q=>q.why==PhotoMiss.Place,6.5f,8.5f)&&PhotoCheck(7).stars==0,"photo / the same truck elsewhere does not count");
        // ---------- traffic ----------
        var edge=Streets.edges.Where(q=>q.lane.length>50).OrderBy(q=>(q.lane.At(24,out _)-V(60,0,0)).sqrMagnitude).First();
        Send(0,edge,24);pace[0]=8;Physics.SyncTransforms();var car=motors[0].root.position+Vector3.up;
        Must(PhotoStand(4,car,0,q=>q.stars>0,6.5f,8),"photo / a car on the move ("+PhotoCheck(4).why+")");v=PhotoCheck(4);
        state.day=PhotoDayFor(4);cash=state.wallet;Claim(4,3,pos,v.at,state.day);Must(state.wallet==cash+PhotoList[4].pay,"photo / the host saw that car too");
        pace[0]=0;v=PhotoCheck(4);Must(v.stars==0&&v.why==PhotoMiss.Still,"photo / a parked car is not in motion ("+v.why+")");Garage(0);Physics.SyncTransforms();
        state.photoDay=0;cash=state.wallet;Claim(4,3,pos,car,state.day);Must(state.wallet==cash,"photo / no car there, no money");
        // ---------- walkers ----------
        Teleport(V(20,.11f,9.2f));Face(V(40,1.2f,9.2f));yield return Beats(.8f);city.Panic(pos,70);yield return Beats(.7f);
        bool ran=false;foreach(var b in Bodies(pos,45).Where(b=>b.code>=1000).OrderBy(b=>(b.at-pos).sqrMagnitude).ToArray()){var a=Body(b.code);if(!a||!PhotoDoes(5,a))continue;if(PhotoStand(5,(a.Pelvis+a.Crown)*.5f,a.transform.eulerAngles.y+30,q=>q.stars>0,4,5.5f)){ran=true;break;}}
        Must(ran,"photo / somebody runs and can be caught at it");
        var walker=Bodies(pos,40).Where(b=>b.code>=1000).OrderBy(b=>(b.at-pos).sqrMagnitude).Select(b=>b.code).FirstOrDefault();
        Must(walker>=1000,"photo / somebody is out walking");
        if(walker>=1000){
            var a=Body(walker);Teleport(Region.OnLand(a.transform.position-a.transform.forward*3)+Vector3.up*.11f);KnockLocal(walker,V(1.2f,2.6f,0),6);yield return Beats(1.1f);
            Must(a.Down&&PhotoStand(6,a.Pelvis,0,q=>q.stars>0,3.2f,4.2f,5.2f),"photo / a person on the ground is news ("+PhotoCheck(6).why+")");v=PhotoCheck(6);
            state.day=PhotoDayFor(6);cash=state.wallet;PhotoRaise();yield return Beats(.35f);notice="";yield return Shot("photo-down");
            if(a.Down){Face(a.Pelvis);PhotoSnap();Must(state.wallet>cash,"photo / and it sells, "+photoPrintStars+" stars");}
            PhotoLower();a.Wake();
        }
        // ---------- the woods ----------
        Teleport(Region.OnLand(Dens[0]+V(0,0,16))+Vector3.up*.11f);yield return Beats(.2f);
        var deer=Hatch(Deer,Dens[0]);deer.at=Region.OnLand(Dens[0]+V(0,0,5));deer.yaw=20;deer.rig.t.position=deer.at;Zoom(2.5f);
        Must(PhotoStand(8,deer.at+Vector3.up*.95f,20,q=>q.stars>0,9,12),"photo / a deer through the long lens ("+PhotoCheck(8).why+")");v=PhotoCheck(8);
        state.day=PhotoDayFor(8);cash=state.wallet;Claim(8,2,pos,v.at,state.day);Must(state.wallet==cash+PhotoPay(8,2),"photo / the host knows that deer");
        beasts.Remove(deer);Destroy(deer.rig.t.gameObject);Zoom(1);state.photoDay=0;cash=state.wallet;Claim(8,3,pos,v.at,state.day);Must(state.wallet==cash,"photo / an empty clearing pays nothing");
        // ---------- one flash too many ----------
        Teleport(V(13,.11f,-6.05f));Face(NeighborSites[0]+Vector3.up*1.3f);yield return Beats(1.2f);Face(ray.transform.position+Vector3.up*1.3f);PhotoRaise();photoWant=2;yield return Beats(.2f);
        for(int i=0;i<4&&!selfDown;i++)Share(new Packet{op="photo-snap",point=cam.transform.position,actor=cam.transform.forward,rot=i});
        Must(selfDown,"photo / the fourth flash in the face gets an answer");yield return Beats(.1f);
        Must(!photoUp&&cam.fieldOfView==fov,"photo / going down takes the camera down");yield return Until(()=>!selfDown,8);
        // ---------- the phone ----------
        state.day=PhotoDayFor(0);state.photoDay=state.day;state.photoStars[0]=2;state.photoStars[1]=3;state.photoStars[2]=0;notice="";photoPrintAt=-99;
        workTab=3;ScreenPage("jobs");yield return new WaitForSecondsRealtime(.9f);notice="";yield return Shot("photo-work");workTab=0;ScreenPage("");
        // ---------- everything back ----------
        PhotoClear();state=keep;fov=back.fov;ApplyControls();(_,yaw,pitch,_,workTab,tool,third,holstered)=back;
        city.PlacePickup(state.truck,Heading);RefreshHeavy();SyncProps(false);Teleport(back.pos-Vector3.up*.12f);notice="";LightWorld();Look();
        Must(cam.fieldOfView==fov&&!photoUp,"photo / nothing left behind");
    }
}
