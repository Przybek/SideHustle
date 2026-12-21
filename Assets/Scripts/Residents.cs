using UnityEngine;
using System.Collections.Generic;
using static Scenery;
using static TownState;
using static UnityEngine.Mathf;

public partial class TownState {
    public static readonly string[] NeighborNames={"Ray","June","Mo","Val","Leon","Esme"};
    public static readonly Vector3[] NeighborSites={
        V(13,.11f,-8.47f),V(58,.126f,91.1f),V(-353,.11f,10.66f),
        V(-192,.11f,10.71f),V(127,.11f,137.53f),V(-102,.126f,-36.9f)
    };
}
public partial class Scenery{
    readonly string[] jackets={"c54132","146a59","356783","e9882d","ad3270","ec9f3c","258580","354061","8b4356","3b577a","72804c","993d31"};
    public readonly Resident[] neighbors=new Resident[6];
    readonly List<(Resident actor,Motion job,float yaw)> workers=new();
    readonly List<Resident> walkers=new();
    readonly float[] waitTill=new float[36],lostTime=new float[36];
    readonly Vector3[] bypass=new Vector3[36];
    int serial;
    Resident Cast(Vector3 p,float yaw,int style,string col=null){
        var t=Group("Local",p,yaw);
        var actor=t.gameObject.AddComponent<Resident>();
        actor.Dress(townMat,style,col??jackets[style%12],++serial);
        return actor;
    }
    public Transform Person(Vector3 p,float yaw,string color,bool cap){
        var actor=Cast(p,yaw,cap?6:9,color);
        actor.transform.name="Crew";
        return actor.transform;
    }
    Resident Post(Vector3 p,float yaw,int style,Motion motion,string shirt=null,bool solid=false){
        var actor=Cast(p,yaw,style,shirt);
        actor.Play(motion,1,true);
        workers.Add((actor,motion,yaw));
        if(solid){
            var capsule=actor.gameObject.AddComponent<CapsuleCollider>();
            capsule.center=V(0,.88f,0);capsule.radius=.29f;capsule.height=1.76f;
        }
        if(motion==Motion.Phone)Handset(actor);
        return actor;
    }
    void Handset(Resident actor){
        actor.phone=Group("Cell",Vector3.zero,0,actor.transform);
        Box(actor.phone,0,0,0,.027f,.178f,.088f,"273548");
        Box(actor.phone,.016f,.054f,-.015f,.009f,.034f,.036f,steel);
        actor.phone.gameObject.SetActive(false);
    }
    void Parcel(Resident actor){
        actor.parcel=Group("Parcel",Vector3.zero,0,actor.transform);
        Box(actor.parcel,0,0,0,.379f,.271f,.302f,"cb8d50");
        Box(actor.parcel,0,0,0,.066f,.276f,.307f,"eeb862");
        Box(actor.parcel,.078f,.023f,.154f,.137f,.091f,.004f,ivory);
        for(int i=-3;i<=3;i++)Box(actor.parcel,.078f+i*.014f,.014f,.158f,i%2==0?.006f:.009f,.046f,.004f,navy);
        actor.parcel.gameObject.SetActive(false);
    }
    void Residents(){
        var jobs=new[]{Motion.Reach,Motion.Nod,Motion.Fold,Motion.Fix,Motion.Dance,Motion.Idle};
        for(int i=0;i<jobs.Length;i++){
            neighbors[i]=Post(NeighborSites[i],i>=2&&i<=4?180:0,i,jobs[i],null,true);
            neighbors[i].name=NeighborNames[i];
        }
        Model("crate_buns",NeighborSites[2]+V(.88f,0,.21f),25,.41f);
        var tools=ObjectModel(new Find{kind=1});
        tools.position=NeighborSites[3]+V(.096f,0,-.61f);tools.localRotation=Quaternion.Euler(0,153,0);
        var speaker=ObjectModel(new Find{kind=10});
        speaker.position=NeighborSites[4]+V(1.09f,0,.33f);speaker.localRotation=Quaternion.Euler(0,-26,0);
        foreach(var park in new[]{V(40,0,96),V(-120,0,-32),V(120,0,-160),V(-200,0,224)}){
            if(park.z!=96&&park.z!=-32)Post(park+V(18,.126f,-4.9f),0,1,Motion.Pick);
            for(int j=-1;j<=1;j+=2){
                // The authored seated pelvis is 33 cm behind the rig origin.
                Post(park+V(-13+.63f*j,.144f,3.7f),-90*j,j<0?8:9,j<0?Motion.SitTalk:Motion.Sit);
            }
            Post(park+V(-16.5f+.63f,.144f,3.7f),-90,10,Motion.Sit);
            Post(park+V(-5.4f,.154f,-.69f),25,11,Motion.Talk);
            Post(park+V(-4.84f,.154f,.61f),205,5,Motion.Fold);
        }
        Post(V(-411,.064f,76.83f),0,0,Motion.Pick,"287e63");
        Post(V(-411,.064f,-42.17f),0,1,Motion.Idle,"8c4837");
        Post(V(26,.11f,-23),-109,9,Motion.Phone);
        Post(V(57.48f,.11f,-8.36f),-35,5,Motion.Phone);
        Post(V(62.1f,.11f,-8.37f),23,7,Motion.Fold);
        Post(V(-119.1f,.11f,-283.07f),0,2,Motion.Reach);
        Post(V(201,.11f,-219.07f),0,3,Motion.Pick);
        Post(V(114.1f,.11f,137.81f),180,7,Motion.Fold);
        Post(V(125.69f,.11f,136.58f),51,8,Motion.Dance);
        for(int i=0;i<36;i++){
            int style=(i*5+6)%12;
            var actor=Cast(Vector3.zero,0,style,jackets[(style+i/12*3)%12]);
            actor.transform.localScale=Vector3.one*(.929f+i%7*.016f);
            if(i%6==0)Parcel(actor);
            else if(i%4==1)Handset(actor);
            walkers.Add(actor);people.Add(actor.transform);actor.gameObject.SetActive(false);
        }
    }
    public void Crowd(Vector3 viewer,float time,int chatting=-1){
        float dt=Min(.1f,Time.deltaTime);
        foreach(var (a,job,yaw) in workers){
            var t=a.transform;
            var delta=viewer-t.position;delta.y=0;
            bool show=delta.sqrMagnitude<118*118;
            // Do not disable static vendor colliders when the camera is far away.
            if(a.enabled!=show){
                a.enabled=show;
                if(!a.GetComponent<Collider>())a.gameObject.SetActive(show);
            }
            if(!show)continue;
            bool seated=job==Motion.Sit||job==Motion.SitTalk;
            bool front=Vector3.Dot(delta.normalized,Quaternion.Euler(0,yaw,0)*Vector3.forward)>.13f;
            bool greeting=!seated&&front&&delta.sqrMagnitude<3.12f*3.12f;
            float cycle=Repeat(time+t.position.x*.37f,15);
            Motion play=job;
            if(greeting)play=cycle<10?Motion.Talk:Motion.Nod;
            else if(job==Motion.Pick||job==Motion.Reach||job==Motion.Nod)
                play=cycle<3?job:cycle<8?Motion.Idle:Motion.Talk;
            else if(job==Motion.Idle)play=cycle<6?Motion.Fold:cycle<9?Motion.No:Motion.Idle;
            else if(seated)play=(cycle<7)==(job==Motion.SitTalk)?Motion.SitTalk:Motion.Sit;
            if(play!=a.action)a.Play(play);
            float head=greeting?DeltaAngle(yaw,Atan2(delta.x,delta.z)*Rad2Deg):0;
            a.Look(Clamp(head*.64f,-28,28));
            t.rotation=Quaternion.RotateTowards(t.rotation,Quaternion.Euler(0,yaw+Clamp(head*.36f,-32,32),0),dt*126);
        }
        bool east=viewer.x>480,north=!east&&viewer.z>336;
        int bx=FloorToInt(viewer.x/80),bz=RoundToInt((viewer.z-(north?32:0))/64);
        int Nearest(int cell,int slot)=>cell+((slot-cell+16)%3)-1;
        for(int i=0;i<walkers.Count;i++){
            var a=walkers[i];var ped=a.transform;
            int x=80*Nearest(bx,i%3)+40,z=64*Nearest(bz,i/3%3);
            int side=(i/9)%2==0?1:-1;
            if(north)z+=32;
            // The final Glass Yard block is 96 metres deep.
            if(east&&z==384)z=416;
            bool fast=i%7==3,carrying=a.parcel!=null;
            float speed=(fast?2.75f:carrying?.94f:1.13f+(i%5)*.084f)*ped.localScale.x;
            float path=54/speed,pause=carrying?0:fast?1.2f:5.7f;
            float cycle=path+pause;
            bool active=ped.gameObject.activeSelf;
            if(active&&chatting==i)waitTill[i]=Time.time+.35f;
            if(Time.time<waitTill[i])lostTime[i]+=dt;
            float clock=Repeat(time-lostTime[i]+i%18*7.31f+(i>=18?cycle:0),2*cycle);
            int dir=clock<cycle?1:-1;
            float u=Repeat(clock,cycle);
            bool rest=u>=path;
            float px=x+dir*(Min(path,u)*speed-27);
            float lane=side*(east||north?(i<18?8.69f:9.57f):(i<18?8.72f:9.66f));
            // Give service doors and the stand room without moving anyone into traffic.
            float bend=0;
            if(!east&&z==0&&side<0)bend-=1.1f*(1-SmoothStep(0,1,InverseLerp(2,5,Abs(px-13))));
            if(!east&&z==0&&side<0)bend-=.6f*(1-SmoothStep(0,1,InverseLerp(4,7,Abs(px-60))));
            if(z==0&&side>0&&x==-200)bend-=.68f*(1-SmoothStep(0,1,InverseLerp(1,4,Abs(px+192))));
            var p=V(px,.115f,z+lane+bend);
            bool sidewalk=east?x>=600&&x<=840&&p.z>=-249&&p.z<=409&&z<=416:
                north?x>=-280&&x<=360&&p.z>352&&p.z<544:
                x>=-360&&x<=240&&z>=-192&&Abs(p.z)<321;
            bool show=sidewalk&&(p-viewer).sqrMagnitude<110*110;
            if(active!=show)a.gameObject.SetActive(show);
            if(!show)continue;
            bool snap=!active||(ped.position-p).sqrMagnitude>36;
            float truck=Vector3.Distance(p,pickup.position);
            float shift=truck<4.6f?SmoothStep(0,3.4f,InverseLerp(4.6f,2.4f,truck))*Mathf.Sign(p.z-pickup.position.z):0;
            float range=Vector3.Distance(p,viewer);
            if(range<1.6f&&chatting!=i)shift+=SmoothStep(0,.72f,InverseLerp(1.6f,.37f,range))*Mathf.Sign(p.z-viewer.z);
            if(east||north)shift=side*Clamp(shift*side,8.35f-Abs(lane),2.02f+8-Abs(lane));
            var avoid=Vector3.forward*shift;
            bypass[i]=snap?avoid:Vector3.MoveTowards(bypass[i],avoid,3*dt);
            p+=bypass[i];ped.position=p;
            bool greet=Time.time<waitTill[i];
            Motion walk=carrying?Motion.Carry:fast?Motion.Jog:i%3==2?Motion.Formal:Motion.Walk;
            Motion stop=a.phone?Motion.Phone:i%2==1?Motion.Idle:Motion.Fold;
            var goal=greet?Motion.Talk:rest?stop:walk;
            float angle=greet?Atan2(viewer.x-p.x,viewer.z-p.z)*Rad2Deg:rest?(side>0?180:0):dir*90;
            var facing=Quaternion.Euler(0,angle,0);
            ped.rotation=snap?facing:Quaternion.RotateTowards(ped.rotation,facing,dt*283);
            a.Play(goal,greet||rest?1:speed/(fast?2.85f:carrying?.96f:1.23f)/ped.localScale.x,snap);
        }
    }
}
