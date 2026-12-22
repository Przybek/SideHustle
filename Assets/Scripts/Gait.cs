using UnityEngine;
using static Scenery;
using static UnityEngine.Mathf;

// Walking as a small balance act instead of a played-back clip. The game moves the root. The body is a mass that
// chases it on a soft spring, feet are nailed to the ground until their next step, the hips vault over the planted
// leg, the trunk and the oversized head are loose pendulums and the arms are ropes with gravity.
// A shove therefore turns into stumbling steps, a sudden stop into a lurch and a fast corner into a skid.
public sealed partial class Resident {
    public static Vector3 Eye=new Vector3(0,9999,0);     // whoever is watching, distant people keep the cheap clips
    public static System.Action<Resident,Vector3,float> Footfall;
    const float Near=46;
    struct Foot{public Vector3 at,from,to;public float t,span,yaw,fromYaw;public bool up;}
    readonly Foot[] feet=new Foot[2];
    readonly Vector3[] lastShoulder=new Vector3[2];
    readonly Vector3[] rope=new Vector3[4],ropeV=new Vector3[4];     // left elbow, left hand, right elbow, right hand
    static bool measured;static float legRest,ankleRest,hipRest;static readonly Quaternion[] soleRest=new Quaternion[2];
    Vector3 mass,massV,goalWas,stream,tilt,tiltV,nod,nodV;
    float sink,sinkV,cadenceClock,twistNow,twistV,hipNow,hipV,gaitOn,wander,airTime;
    bool walking;float roseAt=-9;
    // Numbers for the playtest: does a planted foot stay put, how much does the body move?
    public Vector3 Sole(int i)=>rig[i==0?17:21].position;
    public bool Planted(int i)=>!feet[i].up;
    public Vector3 Tilt=>tilt;public bool Simulated=>gaitOn>.9f;
    // Personal style. Everybody in town keeps their own walk, it follows from the outfit so all machines agree.
    float waddle=1,stomp=1,posture,cadence=1,slack=1,spread=1,bouncy=1,weave=1;
    public int stride_=-1;
    void Style(){
        int h=17;foreach(char c in look.Code)h=h*31+c;
        int kind=stride_>=0?stride_:Abs(h)%7,build=look[Part.Build];
        waddle=stomp=cadence=slack=spread=bouncy=weave=1;posture=.04f;
        switch(kind){
            case 0:waddle=1.75f;spread=1.45f;cadence=1.12f;posture=-.05f;break;                       // penguin
            case 1:stomp=1.9f;bouncy=1.35f;cadence=.92f;break;                                      // marches as if through snow
            case 2:slack=1.6f;posture=-.16f;cadence=.86f;weave=1.7f;waddle=1.2f;break;                  // all noodles, leans back
            case 3:posture=.24f;cadence=1.32f;stomp=.8f;spread=.8f;break;                              // always late
            case 4:waddle=1.5f;cadence=.8f;posture=-.08f;bouncy=1.25f;slack=1.25f;break;              // big shot
            case 5:bouncy=1.9f;stomp=1.25f;waddle=.9f;break;                                          // springs in the shoes
            default:weave=2.4f;waddle=1.3f;slack=1.35f;posture=.08f;break;                          // two beers in
        }
        if(build>=3){waddle*=1.25f;spread*=1.25f;}
        if(build<=1)slack*=1.15f;
    }
    static bool Rooted(Motion m)=>m==Motion.Sit||m==Motion.SitTalk||m==Motion.Dance;
    static bool Striding(Motion m)=>m==Motion.Walk||m==Motion.Formal||m==Motion.Jog||m==Motion.Run;
    bool Gaited=>rig!=null&&!Down&&!Rooted(action)&&slump==0&&(transform.position-Eye).sqrMagnitude<Near*Near;
    // The clip under the simulation: arms and faces of the action, never its feet.
    Motion Under=>gaitOn>0&&Striding(action)||action==Motion.Jump&&gaitOn>0?Motion.Idle:action;

    void Measure(){
        // Idle, first frame, in rig space of a person with scale one.
        measured=true;
        var clip=clips[(int)Motion.Idle];int n=rig.Length;
        var keep=new Vector3[n];var turn=new Quaternion[n];
        for(int i=0;i<n;i++){keep[i]=rig[i].localPosition;turn[i]=rig[i].localRotation;rig[i].SetLocalPositionAndRotation(clip[i].pos,clip[i].rot);}
        float s=transform.lossyScale.y;var inv=Quaternion.Inverse(transform.rotation);
        legRest=((rig[16].position-rig[15].position).magnitude+(rig[17].position-rig[16].position).magnitude)/s;
        ankleRest=Min(rig[17].position.y,rig[21].position.y)-transform.position.y;ankleRest/=s;
        hipRest=(rig[1].position.y-transform.position.y)/s;
        soleRest[0]=inv*rig[17].rotation;soleRest[1]=inv*rig[21].rotation;
        for(int i=0;i<n;i++)rig[i].SetLocalPositionAndRotation(keep[i],turn[i]);
    }
    void Ground(ref Vector3 p){
        float y=transform.position.y;
        if(Physics.Raycast(new Vector3(p.x,y+.75f,p.z),Vector3.down,out var hit,1.5f,Solid,QueryTriggerInteraction.Ignore)&&hit.normal.y>.6f&&!hit.collider.GetComponentInParent<Resident>())y=hit.point.y;
        p.y=y;
    }
    void Stand(Vector3 root,float yaw){
        if(!measured)Measure();
        Style();
        mass=goalWas=root;massV=stream=tilt=tiltV=nod=nodV=Vector3.zero;sink=sinkV=twistNow=twistV=hipNow=hipV=0;
        var side=Quaternion.Euler(0,yaw,0)*Vector3.right*.1f*transform.lossyScale.y;
        for(int i=0;i<2;i++){feet[i]=new Foot{at=root+(i==0?-side:side),yaw=yaw};Ground(ref feet[i].at);}
        for(int a=0;a<2;a++){rope[a*2]=rig[a==0?9:13].position;rope[a*2+1]=rig[a==0?10:14].position;ropeV[a*2]=ropeV[a*2+1]=Vector3.zero;}
        lastShoulder[0]=rig[8].position;lastShoulder[1]=rig[12].position;walking=false;
    }
    // Returns false when this person should keep the plain clip.
    bool Walk(float dt){
        var t=transform;var root=t.position;float yaw=t.eulerAngles.y;
        bool on=dt>0&&Gaited;
        if(!on){gaitOn=0;return false;}
        dt=Min(dt,.1f);
        if(gaitOn<=0||(root-goalWas).sqrMagnitude>9){Stand(root,yaw);gaitOn=Max(gaitOn,.02f);}
        bool still=!Striding(action)&&action!=Motion.Idle&&action!=Motion.Jump&&action!=Motion.Carry;
        Present();
        gaitOn=MoveTowards(gaitOn,1,dt*(Time.time<roseAt+1.3f?.95f:6));
        bool air=action==Motion.Jump;airTime=air?airTime+dt:0;
        int steps=Clamp(CeilToInt(dt/.0125f),1,8);float h=dt/steps;
        var velocity=(root-goalWas)/dt;velocity.y=0;
        for(int k=1;k<=steps;k++)Balance(Vector3.Lerp(goalWas,root,(float)k/steps),velocity,yaw,h,air);
        goalWas=root;
        Pose(yaw,air,still);
        return true;
    }
    void Balance(Vector3 root,Vector3 velocity,float yaw,float h,bool air){
        float s=transform.lossyScale.y,leg=legRest*s;
        var face=Quaternion.Euler(0,yaw,0);Vector3 ahead=face*Vector3.forward,right=face*Vector3.right;
        stream=Vector3.Lerp(stream,velocity,1-Exp(-h*9));
        float v=stream.magnitude/s,pace=Clamp01(v/1.1f);
        var course=v>.2f?stream.normalized:ahead;
        // ----- the mass -----
        wander+=h*(.5f+.5f*pace);
        Vector3 target=root+right*(weave*.05f*s*pace*(PerlinNoise(wander*.8f,beat*7)-.5f)*2);
        float stance=feet[0].up==feet[1].up?0:feet[0].up?1:-1;       // which leg carries, +1 right
        target+=right*(stance*.052f*waddle*s*Clamp01(pace+.2f));
        // Weight drops onto the front foot, then has to be pushed over it again.
        target+=course*(.03f*s*pace*Sin(cadenceClock*4*PI));
        var gap=target-mass;gap.y=0;
        var pull=gap*62-(massV-stream)*8;
        massV+=pull*h;massV.y=0;mass+=massV*h;
        var off=mass-root;off.y=0;
        if(off.magnitude>.38f*s){off=off.normalized*.38f*s;mass=root+off;}
        mass.y=root.y;
        // ----- feet -----
        // Short quick steps. One leg can only cover so much ground while it is planted, whatever is left of
        // the step is spent in the air: below about 2.5 m/s somebody walks, above that they run.
        float step=(.33f+.17f*v)*s/cadence,period=Clamp(step/Max(.3f,v*s),.17f,.5f),round=2*period;
        float cover=Min(v*s*period*1.12f,.86f*leg),duty=Clamp(cover/Max(.05f,v*s*round),.18f,.62f);
        bool go=v>.32f;
        if(go){
            if(!walking){
                // Set off with the leg that hangs back.
                walking=true;cadenceClock=LagFoot(course)==0?duty:Repeat(duty+.5f,1);
            }else cadenceClock=Repeat(cadenceClock+h/round,1);
        }else walking=false;
        for(int i=0;i<2;i++){
            ref var f=ref feet[i];
            float side=i==0?-1:1,wide=side*.088f*spread*s,point=side*9*spread;
            var home=mass+massV*(go?0:.14f)+right*wide;
            if(air){
                // Bicycle kicks until something solid turns up.
                float a=airTime*12+i*PI;
                f.up=false;f.at=mass+right*wide+ahead*(Cos(a)*.2f*s)+Vector3.up*((hipRest-legRest*.88f+.08f*Sin(a))*s+sink);f.yaw=yaw;continue;
            }
            float at=Repeat(cadenceClock+i*.5f,1);
            if(go&&!f.up&&at>=duty&&at<duty+.6f*(1-duty))Lift(i,(1-at)*round);
            if(f.up){
                f.t+=h/f.span;
                if(f.t<.8f){f.to=home+stream*(f.span*Max(0,1-f.t))+course*(go?cover*.47f:0);Settled(ref f.to);}
                if(f.t>=1){
                    f.up=false;f.at=f.to;f.yaw=yaw+point;
                    float weight=.3f+.1f*Min(v,6);
                    sinkV-=weight*stomp;tiltV+=right*(side*.34f*waddle)+ahead*(.05f*v);nodV+=ahead*(.3f*stomp);
                    Footfall?.Invoke(this,f.at,v);
                }else{
                    // Heavy shoes: slow to leave the ground, then dropped onto it.
                    float e=f.t*f.t*(3-2*f.t);
                    f.at=Vector3.Lerp(f.from,f.to,e);
                    f.at.y+=Sin(PI*Pow(f.t,.85f))*(.075f+.03f*Min(v,6))*stomp*s;
                    f.yaw=LerpAngle(f.fromYaw,yaw+point,e);
                }
            }else if(!go){
                // Standing people shuffle when they are pushed, turned or left behind.
                var lag=home-f.at;lag.y=0;float reach=lag.magnitude;
                bool other=feet[1-i].up;
                if(!other&&(reach>.13f*s||Abs(DeltaAngle(f.yaw,yaw+point))>38))Lift(i,Lerp(.28f,.16f,Clamp01(reach*2.2f)));
                else if(reach>leg*.7f)Lift(i,.16f);
            }
        }
        // ----- hips: vault over the planted leg, drop on landing, float while both feet are off -----
        float limit=.03f*s;
        for(int i=0;i<2;i++)if(!feet[i].up&&!air){
            var d=feet[i].at-(mass+right*((i==0?-1:1)*.09f*s));float flat=d.x*d.x+d.z*d.z,full=leg*.995f;
            float up=Sqrt(Max(.6f*full*full,full*full-flat))+ankleRest*s+feet[i].at.y-root.y+(hipRest-legRest-ankleRest)*s;
            limit=Min(limit,up-hipRest*s);
        }
        float crouch=Clamp(limit,-.13f*s,.03f*s)-.018f*s;
        sinkV+=((crouch-sink)*(air?40:210)-sinkV*(air?5:12.5f/bouncy))*h;sink=Clamp(sink+sinkV*h,-.24f*s,.1f*s);
        // ----- trunk and head -----
        var jolt=Vector3.ClampMagnitude(pull,30);
        var lean=course*(.028f*v)+ahead*(posture+(air?-.1f:0))-right*(stance*.06f*waddle*pace);
        var fall=(lean-tilt)*70-tiltV*(6/slack)-jolt*.7f;
        tiltV+=fall*h;tilt+=tiltV*h;tilt=Vector3.ClampMagnitude(tilt,.62f);tilt.y=0;
        var loll=(-tilt*.5f-nod)*55-nodV*(4/slack)-fall*.3f;
        nodV+=loll*h;nod+=nodV*h;nod=Vector3.ClampMagnitude(nod,.5f);nod.y=0;
        float span=Clamp(Vector3.Dot(feet[0].at-feet[1].at,ahead)/(.8f*s),-1,1);
        twistV+=((span*15-twistNow)*120-twistV*10)*h;twistNow+=twistV*h;
        float hike=(feet[0].up?Sin(PI*feet[0].t):0)-(feet[1].up?Sin(PI*feet[1].t):0);
        hipV+=((hike*8*waddle-hipNow)*150-hipV*10)*h;hipNow+=hipV*h;
    }
    void Settled(ref Vector3 p){
        // One ray per frame and foot is plenty, terrain and kerbs only.
        Ground(ref p);
    }
    int LagFoot(Vector3 ahead)=>Vector3.Dot(feet[0].at-feet[1].at,ahead)>0?1:0;
    void Lift(int i,float span){
        ref var f=ref feet[i];
        if(f.up)return;
        f.up=true;f.t=0;f.span=Max(.12f,span);f.from=f.at;f.to=f.at;f.fromYaw=f.yaw;
        sinkV+=.26f*bouncy;                             // push off
    }
    void Aim(int joint,int tip,Vector3 goal,float weight){
        var now=rig[tip].position-rig[joint].position;var want=goal-rig[joint].position;
        if(now.sqrMagnitude<1e-6f||want.sqrMagnitude<1e-6f)return;
        var q=Quaternion.FromToRotation(now,want);
        rig[joint].rotation=(weight<1?Quaternion.Slerp(Quaternion.identity,q,weight):q)*rig[joint].rotation;
    }
    void Pose(float yaw,bool air,bool still){
        float s=transform.lossyScale.y,w=SmoothStep(0,1,gaitOn);
        var face=Quaternion.Euler(0,yaw,0);Vector3 ahead=face*Vector3.forward,right=face*Vector3.right;
        var off=mass-transform.position;off.y=0;
        rig[1].position+=(off+Vector3.up*sink)*w;
        Quaternion Bend(Vector3 a,float k){var axis=Vector3.Cross(Vector3.up,a);return axis.sqrMagnitude<1e-8f?Quaternion.identity:Quaternion.AngleAxis(a.magnitude*Rad2Deg*k*w,axis);}
        rig[1].rotation=Quaternion.AngleAxis(hipNow*w,ahead)*Quaternion.AngleAxis(-twistNow*.5f*w,Vector3.up)*Bend(tilt,.25f)*rig[1].rotation;
        rig[3].rotation=Bend(tilt,.4f)*Quaternion.AngleAxis(-hipNow*.9f*w,ahead)*rig[3].rotation;
        rig[4].rotation=Bend(tilt,.45f)*Quaternion.AngleAxis(twistNow*1.25f*w,Vector3.up)*rig[4].rotation;
        rig[5].rotation=Bend(nod,.45f)*rig[5].rotation;
        rig[6].rotation=Bend(nod,.75f)*Quaternion.AngleAxis(-twistNow*.7f*w,Vector3.up)*rig[6].rotation;
        // ----- legs -----
        for(int i=0;i<2;i++){
            int a=i==0?15:19;var f=feet[i];
            var hip=rig[a].position;var sole=f.at+Vector3.up*ankleRest*s;
            float l1=(rig[a+1].position-hip).magnitude,l2=(rig[a+2].position-rig[a+1].position).magnitude;
            var line=sole-hip;float d=Clamp(line.magnitude,.2f*(l1+l2),(l1+l2)*.999f);
            // A foot the hips have already left hangs on by its toes.
            float tip=0;
            if(line.magnitude>(l1+l2)*.97f)tip=Clamp01((line.magnitude/(l1+l2)-.97f)*5);
            line=line.normalized;
            float cos=Clamp((l1*l1+d*d-l2*l2)/(2*l1*d),-1,1),sin=Sqrt(1-cos*cos);
            var toes=Quaternion.Euler(0,f.yaw,0)*Vector3.forward;
            var pole=Vector3.ProjectOnPlane(toes+right*((i==0?-1:1)*.22f*waddle),line).normalized;
            Aim(a,a+1,hip+line*(cos*l1)+pole*(sin*l1),w);
            Aim(a+1,a+2,hip+line*d,w);
            float pitch=f.up?Lerp(48,-20,SmoothStep(0,1,f.t*1.15f)):tip*48;
            if(air)pitch=30;
            var flat=Quaternion.Euler(0,f.yaw,0)*Quaternion.Euler(pitch,0,0)*soleRest[i];
            rig[a+2].rotation=Quaternion.Slerp(rig[a+2].rotation,flat,w);
        }
        // ----- arms -----
        bool free=Striding(action)||action==Motion.Idle||air;
        if(stream.sqrMagnitude>.4f&&action==Motion.Talk)free=true;
        for(int i=0;i<2;i++)Dangle(i,ahead,right,free?w:0,air);
    }
    float ropeAt;
    void Dangle(int i,Vector3 ahead,Vector3 right,float w,bool air){
        int a=i==0?8:12;float s=transform.lossyScale.y,dt=Min(Time.deltaTime,.05f);
        var root=rig[a].position;float lu=(rig[a+1].position-root).magnitude,lf=(rig[a+2].position-rig[a+1].position).magnitude;
        ref var e=ref rope[i*2];ref var p=ref rope[i*2+1];ref var ev=ref ropeV[i*2];ref var pv=ref ropeV[i*2+1];
        if((e-root).sqrMagnitude>4){e=rig[a+1].position;p=rig[a+2].position;ev=pv=Vector3.zero;}
        var out_=right*(i==0?-1:1);
        var trunk=(rig[4].position-rig[1].position).normalized;
        // Two sacks of sand on strings. Gravity does nearly all of it, the muscles only keep them off the ribs
        // and lift them a little against the opposite leg. In the air they go up like a kid on a slide.
        float counter=Clamp(Vector3.Dot(feet[1-i].at-feet[i].at,ahead)/(.8f*s),-1,1);
        Vector3 hangU=air?Vector3.up*.55f+out_*1.1f+ahead*(Sin(airTime*15+i*2)*.4f):-trunk+out_*(.22f+.03f*waddle)+ahead*(.3f*counter);
        Vector3 hangF=air?Vector3.up*.9f+out_*.5f+ahead*(Sin(airTime*19+i)*.5f):-trunk+ahead*(.3f+.3f*counter);
        int n=Clamp(CeilToInt(dt/.0125f),1,4);float h=dt/n;
        bool close=Close;
        float hold=air?90:11/slack,heavy=air?4:26;          // heavy: they hang, they do not wave
        var before=lastShoulder[i];if((before-root).sqrMagnitude>4)before=root;lastShoulder[i]=root;
        var carried=dt>0?(root-before)/dt:Vector3.zero;                     // drag counts against the body, not the street
        float swing=air?2.4f:Lerp(.55f,.95f,Clamp01(stream.magnitude/6));      // widest angle away from hanging straight down
        for(int k=1;k<=n;k++){
            var joint=Vector3.Lerp(before,root,(float)k/n);
            Vector3 e0=e,p0=p;
            ev+=(Vector3.down*heavy+(joint+hangU.normalized*lu-e)*hold-(ev-carried*.96f)*(5.2f/slack))*h;
            pv+=(Vector3.down*heavy+(e+hangF.normalized*lf-p)*hold*.8f-(pv-carried*.96f)*(4.2f/slack))*h;
            e+=ev*h;p+=pv*h;
            for(int q=0;q<2;q++){
                e=joint+Swung(e-joint,-trunk,swing)*lu;
                p=e+Swung(p-e,-trunk,swing*1.3f)*lf;
                ClearBodies(ref e,.045f*s,out_);ClearBodies(ref p,.05f*s,out_);
                if(close&&k==n){ClearWorld(ref e,.06f*s);ClearWorld(ref p,.075f*s);}
            }
            e=joint+(e-joint).normalized*lu;p=e+(p-e).normalized*lf;
            ev=Vector3.ClampMagnitude((e-e0)/h,16);pv=Vector3.ClampMagnitude((p-p0)/h,20);
        }
        if(w<=0){e=rig[a+1].position;p=rig[a+2].position;return;}
        Aim(a,a+1,e,w);Aim(a+1,a+2,p,w);
    }
    static Vector3 Swung(Vector3 d,Vector3 down,float most){
        d.Normalize();float a=Acos(Clamp(Vector3.Dot(d,down),-1,1));
        return a<=most?d:Vector3.Slerp(down,d,most/a).normalized;
    }
    // A push in world space, metres per second at the hips.
    public void Shove(Vector3 push){
        push.y=0;massV+=push;tiltV-=push*1.1f;nodV-=push*1.6f;sinkV-=push.magnitude*.25f;
    }
}
