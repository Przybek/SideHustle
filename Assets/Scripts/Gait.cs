using UnityEngine;
using static Scenery;
using static UnityEngine.Mathf;

// An acted walk with real weight on top. The authored steps say what the body wants to do: one clock, measured in
// metres of ground, blends stroll, jog and sprint, so a foot on the floor stays on the floor at every speed.
// Everything above it is mass. The trunk, the oversized head and the arms chase their pose on springs, so people
// lag behind a start, pitch forward on a stop, sag into every step and flap a little when they run.
public sealed partial class Resident {
    public static Vector3 Eye=new Vector3(0,9999,0);     // whoever is watching, distant people keep the cheap clips
    public static System.Action<Resident,Vector3,float> Footfall;
    const float Near=46;
    struct Foot{public Vector3 at,from,to,off;public float t,span,yaw,fromYaw,floor,pitch;public bool up,down;}
    readonly Foot[] feet=new Foot[2];
    readonly Vector3[] lastShoulder=new Vector3[2];
    readonly Vector3[] rope=new Vector3[4],ropeV=new Vector3[4];     // left elbow, left hand, right elbow, right hand
    static bool measured;static float legRest,ankleRest,hipRest;static readonly Quaternion[] soleRest=new Quaternion[2];
    static readonly float[] ground=new float[18];                    // metres one full cycle of a clip covers, read off its standing foot
    Vector3 mass,massV,goalWas,stream,tilt,tiltV,nod,nodV,press;
    float sink,sinkV,clock,going,airTime,low,spinning,yawWas;
    bool walking;float roseAt=-9;
    // Numbers for the playtest: does a planted foot stay put, how much does the body move?
    public Vector3 Sole(int i)=>rig[i==0?17:21].position;
    public bool Planted(int i)=>going>.9f?feet[i].down:!feet[i].up;
    public Vector3 Tilt=>tilt;public bool Simulated=>gaitOn>.9f;
    float gaitOn;
    // Personal style. Everybody in town keeps their own walk, it follows from the outfit so all machines agree.
    float waddle=1,stomp=1,posture,cadence=1,slack=1,spread=1,bouncy=1,swing=1;
    public int stride_=-1;
    void Style(){
        int h=17;foreach(char c in look.Code)h=h*31+c;
        int kind=stride_>=0?stride_:Abs(h)%7,build=look[Part.Build];
        waddle=stomp=cadence=slack=spread=bouncy=swing=1;posture=0;
        switch(kind){
            case 0:waddle=1.6f;spread=1.3f;cadence=1.08f;posture=-.04f;swing=.8f;break;               // penguin
            case 1:stomp=1.5f;bouncy=1.2f;cadence=.95f;swing=1.25f;break;                           // marches
            case 2:slack=1.35f;posture=-.09f;cadence=.92f;swing=1.15f;break;                        // laid back
            case 3:posture=.09f;cadence=1.14f;swing=1.2f;break;                                      // always late
            case 4:waddle=1.35f;cadence=.9f;posture=-.07f;bouncy=1.15f;swing=1.3f;break;              // big shot
            case 5:bouncy=1.6f;stomp=1.15f;break;                                                   // springs in the shoes
            default:waddle=1.2f;slack=1.2f;posture=.03f;break;
        }
        if(build>=3){waddle*=1.25f;spread*=1.2f;stomp*=1.15f;}
    }
    static bool Rooted(Motion m)=>m==Motion.Sit||m==Motion.SitTalk||m==Motion.Dance;
    static bool Striding(Motion m)=>m==Motion.Walk||m==Motion.Formal||m==Motion.Jog||m==Motion.Run;
    bool Gaited=>rig!=null&&!Down&&!Rooted(action)&&slump==0&&(transform.position-Eye).sqrMagnitude<Near*Near;
    // The clip under the simulation: arms and faces of the action, never its feet.
    Motion Under=>gaitOn>0&&Striding(action)?Motion.Idle:action;

    static Key Cycle(Motion clip,float c,int bone){
        var d=clips[(int)clip];int n=parents.Length,f=d.Length/n-1;
        float t=Repeat(c,1)*f;int k=Min((int)t,f-1);float u=t-k;
        var a=d[k*n+bone];var b=d[k*n+n+bone];
        a.pos=Vector3.LerpUnclamped(a.pos,b.pos,u);a.rot=Quaternion.SlerpUnclamped(a.rot,b.rot,u);return a;
    }
    static Vector3 FootIn(Motion clip,float c,int foot){
        Vector3 p=Vector3.zero;
        for(int j=foot;j>=0;j=parents[j]){var k=Cycle(clip,c,j);p=k.pos+k.rot*p;}
        return p;
    }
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
        foreach(var (m,until) in new[]{(Motion.Walk,.46f),(Motion.Formal,.46f),(Motion.Carry,.46f),(Motion.Jog,.16f),(Motion.Run,.16f)})
            ground[(int)m]=(FootIn(m,.03f,17).z-FootIn(m,until,17).z)/(until-.03f);
    }
    float Beneath(Vector3 p){
        float y=transform.position.y;
        if(Physics.Raycast(new Vector3(p.x,y+.62f,p.z),Vector3.down,out var hit,1.25f,Solid,QueryTriggerInteraction.Ignore)&&hit.normal.y>.6f&&!hit.collider.GetComponentInParent<Resident>())y=hit.point.y;
        return y;
    }
    void Stand(Vector3 root,float yaw){
        if(!measured)Measure();
        Style();
        mass=goalWas=root;massV=stream=tilt=tiltV=nod=nodV=press=Vector3.zero;sink=sinkV=low=going=spinning=0;yawWas=yaw;
        for(int i=0;i<2;i++){var p=rig[i==0?17:21].position;float y=Beneath(p);feet[i]=new Foot{at=new Vector3(p.x,y,p.z),yaw=yaw,floor=y};}
        for(int a=0;a<2;a++){rope[a*2]=rig[a==0?9:13].position;rope[a*2+1]=rig[a==0?10:14].position;ropeV[a*2]=ropeV[a*2+1]=Vector3.zero;}
        lastShoulder[0]=rig[8].position;lastShoulder[1]=rig[12].position;walking=false;
    }
    // Short legs, quick feet, but never a sewing machine: cycles per second for a speed in body heights.
    float Beats(float v)=>(v<1.35f?Lerp(.6f,1.04f,InverseLerp(.3f,1.35f,v)):v<Trot?Lerp(1.04f,2.1f,InverseLerp(1.35f,3.1f,v)):Lerp(2.1f,2.4f,InverseLerp(Trot,7.2f,v)))*cadence;
    // Walking and running are two different things, not one thing at two speeds. Up to Trot body heights a second
    // one foot is always on the floor, both of them for a moment at every step. Only a sprint leaves the ground.
    public const float Trot=3.9f;
    static float Hurry(float v)=>SmoothStep(0,1,InverseLerp(Trot,Trot+1.2f,v));
    static float Stance(float v)=>Lerp(Lerp(.63f,.55f,InverseLerp(.6f,3.2f,v)),.19f,Hurry(v));
    // The walking foot. Phase 0 is the heel touching down, duty the toes letting go. Fore runs from 1 to -1.
    static void Tread(float at,float duty,out float fore,out float lift,out float tip,out float wide){
        if(at<duty){
            float u=at/duty;fore=1-2*u;wide=0;
            float peel=Clamp01((u-.62f)/.38f);lift=.115f*peel*peel;                  // heel comes off first
            tip=u<.16f?Lerp(-17,0,u/.16f):40*peel*peel;
        }else{
            float u=(at-duty)/(1-duty),e=u*u*(3-2*u);fore=-1+2*Lerp(u,e,.6f);
            lift=.115f*(1-e)+.055f*Sin(PI*u);wide=Sin(PI*u);                         // low, and round the other leg
            tip=u<.55f?Lerp(40,2,u/.55f):Lerp(2,-17,(u-.55f)/.45f);
        }
    }

    // Returns false when this person should keep the plain clip.
    bool Walk(float dt){
        var t=transform;var root=t.position;float yaw=t.eulerAngles.y;
        if(dt<=0||!Gaited){gaitOn=0;return false;}
        dt=Min(dt,.1f);
        if(gaitOn<=0||(root-goalWas).sqrMagnitude>9){Stand(root,yaw);gaitOn=Max(gaitOn,.02f);}
        Present();
        gaitOn=MoveTowards(gaitOn,1,dt*(Time.time<roseAt+1.3f?.95f:6));
        bool air=action==Motion.Jump;airTime=air?airTime+dt:0;
        float s=t.lossyScale.y,w=SmoothStep(0,1,gaitOn);
        var velocity=(root-goalWas)/dt;velocity.y=0;goalWas=root;
        var was=stream;stream=Vector3.Lerp(stream,velocity,1-Exp(-dt*14));
        spinning=Lerp(spinning,DeltaAngle(yawWas,yaw)/dt,1-Exp(-dt*10));yawWas=yaw;
        var face=Quaternion.Euler(0,yaw,0);Vector3 ahead=face*Vector3.forward,right=face*Vector3.right;
        float v=stream.magnitude/s;
        bool go=v>(walking?.22f:.34f)&&!air;
        going=MoveTowards(going,go?1:0,dt*(go?7:5.5f));
        var course=v>.15f?stream.normalized:ahead;
        // ----- the clock -----
        float duty=Stance(v),beats=Beats(v);
        if(go){
            if(!walking){walking=true;clock=LagFoot(course)==0?duty:Repeat(duty+.5f,1);}      // the leg that hangs back goes first
            else clock=Repeat(clock+dt*beats,1);
        }else walking=false;
        // ----- what the body wants -----
        float jog=Hurry(v),run=SmoothStep(0,1,InverseLerp(5,6.8f,v));
        bool free=Striding(action)||action==Motion.Idle||air;
        if(going>0&&!air){
            var slow=action==Motion.Carry?Motion.Carry:action==Motion.Formal?Motion.Formal:Motion.Walk;
            float legs=going*w,upper=(free?1:action==Motion.Talk?.45f:0)*legs;
            for(int i=1;i<rig.Length;i++){
                float k=i==1||i>=15?legs:upper;if(k<=0)continue;
                Key p;
                if(jog<=0)p=Cycle(slow,clock,i);
                else{
                    p=Cycle(Motion.Jog,clock,i);
                    if(jog<1){var q=Cycle(slow,clock,i);p.pos=Vector3.Lerp(q.pos,p.pos,jog);p.rot=Quaternion.Slerp(q.rot,p.rot,jog);}
                    if(run>0){var q=Cycle(Motion.Run,clock,i);p.pos=Vector3.Lerp(p.pos,q.pos,run);p.rot=Quaternion.Slerp(p.rot,q.rot,run);}
                }
                if(i==6)p.rot*=Quaternion.Euler(0,lookAt,0);
                rig[i].SetLocalPositionAndRotation(Vector3.Lerp(rig[i].localPosition,p.pos,k),Quaternion.Slerp(rig[i].localRotation,p.rot,k));
            }
        }
        float cover=Lerp(Lerp(ground[(int)Motion.Walk],ground[(int)Motion.Jog],jog),ground[(int)Motion.Run],run);
        float scale=Lerp(1,Clamp(v/Max(.1f,beats)/cover,.35f,Lerp(1.25f,1,jog)),going);
        var along=Vector3.Slerp(ahead,Vector3.Dot(course,ahead)<-.98f?-ahead:course,going).normalized;
        // ----- feet -----
        for(int i=0;i<2;i++){
            ref var f=ref feet[i];
            float side=i==0?-1:1,point=side*7*spread;
            var ankle=rig[i==0?17:21].position-root;
            float lift=ankle.y-ankleRest*s,fore=Vector3.Dot(ankle,ahead),lat=Vector3.Dot(ankle,right);
            // A walk is stepped here, metre by metre. Only running borrows its legs from the animator.
            float pitch=0,stepped=going*(1-jog);
            fore*=scale;lat*=Lerp(.82f,1,going)*spread;
            if(stepped>0&&!air){
                Tread(Repeat(clock+i*.5f,1),duty,out float reach,out float up_,out pitch,out float wide);
                float half=Min(.5f*v*duty/Max(.1f,beats),.56f),big=Clamp01(.35f+v*.27f);
                fore=Lerp(fore,(reach*half+.015f)*s,stepped);lift=Lerp(lift,(ankleRest+up_*big*stomp)*s,stepped);
                lat=Lerp(lat,side*(.105f*spread+.045f*wide*waddle)*s,stepped);pitch*=big*stepped;
            }
            f.pitch=pitch;
            var home=root+along*fore+right*lat;
            if(air){f.at=home+Vector3.up*lift;f.floor=root.y;f.up=true;f.down=false;f.off=Vector3.zero;f.yaw=yaw+point;continue;}
            if(going>=1||go){
                float at=Repeat(clock+i*.5f,1);bool stand=at<duty;
                if(f.up&&!f.down&&f.t<1&&f.span>0){f.span=0;}
                f.up=!stand;
                // Running knees come up and heels kick out behind, more than any athlete would.
                float sole=Max(0,lift);if(!stand)sole*=1+jog*(fore<0?.55f:.8f)*bouncy;
                if(stand){
                    if(!f.down){
                        f.down=true;f.floor=Beneath(f.at);f.to=f.at;
                        float hard=(.22f+.085f*Min(v,7))*stomp;
                        sinkV-=hard;tiltV+=right*(side*.26f*waddle*Clamp01(v))+ahead*(.035f*v);nodV+=ahead*(.16f+.09f*v)*stomp;
                        Footfall?.Invoke(this,new Vector3(f.at.x,f.floor,f.at.z),v);
                    }
                    // Nailed down. Let go only if the body is somewhere else entirely.
                    var gap=home-f.to;gap.y=0;if(gap.magnitude>.34f*s)f.to+=gap*(1-.34f*s/gap.magnitude);
                    f.at=new Vector3(f.to.x,f.floor+sole,f.to.z);f.off=f.at-home;f.off.y=0;
                }else{
                    f.down=false;f.off*=Exp(-dt*(7+beats*5));
                    float y=Beneath(home+along*(.2f*s));f.floor=MoveTowards(f.floor,y,dt*2.6f);
                    f.at=home+f.off;f.at.y=Max(f.floor,Beneath(f.at)-.02f)+sole;
                }
                f.yaw=LerpAngle(f.yaw,yaw+point,1-Exp(-dt*(stand?5:16)));f.span=0;f.t=1;
            }else{
                // Standing people shuffle when they are pushed, turned or left behind.
                home+=(mass-root)*1.1f;home.y=0;
                if(f.span<=0){f.up=false;f.span=1;f.t=1;f.down=true;f.at.y=f.floor=Beneath(f.at);}
                if(f.up){
                    f.t+=dt/f.span;float e=SmoothStep(0,1,f.t);
                    f.to=new Vector3(home.x,Beneath(home),home.z);f.floor=f.to.y;
                    f.at=Vector3.Lerp(f.from,f.to,e);f.at.y+=Sin(PI*Clamp01(f.t))*.085f*stomp*s;f.yaw=LerpAngle(f.fromYaw,yaw+point,e);
                    if(f.t>=1){f.up=false;f.at=f.to;sinkV-=.3f*stomp;nodV+=ahead*.15f;Footfall?.Invoke(this,f.at,.6f);}
                }else{
                    var lag=home-f.at;lag.y=0;float reach=lag.magnitude;
                    if(!feet[1-i].up&&(reach>.11f*s||Abs(DeltaAngle(f.yaw,yaw+point))>32)||reach>.42f*s)Lift(i,Lerp(.27f,.17f,Clamp01(reach*2.4f)));
                }
            }
        }
        // ----- weight -----
        int steps=Clamp(CeilToInt(dt/.0125f),1,8);float h=dt/steps;
        var pull=Vector3.ClampMagnitude((stream-was)/dt,34);
        float carries=go?Cos(2*PI*(clock-duty*.5f)):0;                                  // +1 over the left leg, -1 over the right
        for(int k=0;k<steps;k++)Balance(root,ahead,right,course,v,s,pull,carries,air,h);
        Pose(root,ahead,right,yaw,s,w,v,carries,jog,air,free,dt);
        return true;
    }
    void Balance(Vector3 root,Vector3 ahead,Vector3 right,Vector3 course,float v,float s,Vector3 pull,float carries,bool air,float h){
        float pace=Clamp01(v/1.1f);
        // Hips drift behind a start and past a stop, and swing over whichever leg carries.
        var gap=root-mass;gap.y=0;
        massV+=(gap*95-(massV-stream)*12-pull*.42f)*h;massV.y=0;mass+=massV*h;
        var off=mass-root;off.y=0;if(off.magnitude>.24f*s)off=off.normalized*.24f*s;mass=root+off;
        sinkV+=(-sink*230-sinkV*(13/bouncy))*h;sink=Clamp(sink+sinkV*h,-.13f*s,.07f*s);
        var lean=course*Lerp(.006f*v,.1f,Hurry(v))+ahead*(posture+(air?-.12f:0))-right*(carries*Lerp(.085f,.055f,Hurry(v))*waddle*pace)
            +Vector3.Cross(Vector3.up,stream)*Clamp(spinning*.00035f,-.05f,.05f);                                // into the corner
        var fall=(lean-tilt)*88-tiltV*(9.5f/slack)-pull*.42f;
        tiltV+=fall*h;tilt+=tiltV*h;tilt=Vector3.ClampMagnitude(tilt,.42f);tilt.y=0;
        var loll=(-tilt*.42f-nod)*78-nodV*(6.4f/slack)-pull*.34f-tiltV*1.4f;
        nodV+=loll*h;nod+=nodV*h;nod=Vector3.ClampMagnitude(nod,.4f);nod.y=0;
    }
    int LagFoot(Vector3 ahead)=>Vector3.Dot(feet[0].at-feet[1].at,ahead)>0?1:0;
    void Lift(int i,float span){
        ref var f=ref feet[i];
        if(f.up)return;
        f.up=true;f.t=0;f.span=Max(.12f,span);f.from=f.at;f.to=f.at;f.fromYaw=f.yaw;sinkV+=.14f*bouncy;
    }
    void Aim(int joint,int tip,Vector3 goal,float weight){
        var now=rig[tip].position-rig[joint].position;var want=goal-rig[joint].position;
        if(now.sqrMagnitude<1e-6f||want.sqrMagnitude<1e-6f)return;
        var q=Quaternion.FromToRotation(now,want);
        rig[joint].rotation=(weight<1?Quaternion.Slerp(Quaternion.identity,q,weight):q)*rig[joint].rotation;
    }
    void Pose(Vector3 root,Vector3 ahead,Vector3 right,float yaw,float s,float w,float v,float carries,float jog,bool air,bool free,float dt){
        var soles=new Quaternion[2];for(int i=0;i<2;i++)soles[i]=rig[i==0?17:21].rotation;
        // ----- hips -----
        var off=mass-root;off.y=0;
        float swayMore=-Lerp(.038f,.009f,jog)*waddle*Clamp01(v)*carries;
        float bob=going*(rig[1].position.y-root.y-Lerp(.89f,.85f,jog)*s)*(.5f*jog*bouncy);
        rig[1].position=Vector3.Lerp(rig[1].position,new Vector3(rig[1].position.x,root.y+(hipRest+.045f)*s,rig[1].position.z),going*(1-jog)*w);
        var hips=rig[1].position+(off+right*(swayMore*s)+Vector3.up*(sink+bob+(carries*carries-1)*.034f*bouncy*s*Clamp01(v)*(1-jog)))*w;
        // Nobody stands on a leg that does not reach the ground.
        float need=0;
        for(int i=0;i<2&&!air;i++){
            if(going>.5f?!feet[i].down:feet[i].up)continue;
            var hip=hips+rig[i==0?15:19].position-rig[1].position;var d=feet[i].at+Vector3.up*ankleRest*s-hip;
            float flat=d.x*d.x+d.z*d.z,full=legRest*s*.992f,reach=Sqrt(Max(.3f*full*full,full*full-flat));
            need=Min(need,reach+d.y);
        }
        low=need<low?Lerp(low,need,1-Exp(-dt*38)):Lerp(low,need,1-Exp(-dt*Lerp(26,9,jog)));
        // Runners push off and let go of the ground instead of squatting down to keep a foot on it.
        hips.y+=Max(low,-Lerp(.42f,.045f,jog)*s)*w;
        rig[1].position=hips;
        Quaternion Bend(Vector3 a,float k){var axis=Vector3.Cross(Vector3.up,a);return axis.sqrMagnitude<1e-8f?Quaternion.identity:Quaternion.AngleAxis(a.magnitude*Rad2Deg*k*w,axis);}
        float roll=carries*Lerp(5.6f,2.1f,jog)*waddle*Clamp01(v)*w;
        rig[1].rotation=Quaternion.AngleAxis(-roll,ahead)*Bend(tilt,.22f)*rig[1].rotation;
        // The animator bent the runner double. A big head wants to stay on top of its body.
        var up=Quaternion.AngleAxis(-Lerp(6*going,13,jog)*w,right);
        rig[3].rotation=up*Quaternion.AngleAxis(roll*.9f,ahead)*Bend(tilt,.4f)*rig[3].rotation;
        rig[4].rotation=Quaternion.AngleAxis(roll*.5f,ahead)*Bend(tilt,.4f)*rig[4].rotation;
        rig[5].rotation=Bend(nod,.4f)*rig[5].rotation;
        rig[6].rotation=Bend(nod,.75f)*Quaternion.AngleAxis(-roll*.7f,ahead)*rig[6].rotation;
        if(Close)Unwall(s,dt);
        // ----- legs -----
        for(int i=0;i<2;i++){
            int a=i==0?15:19;ref var f=ref feet[i];
            var hip=rig[a].position;var sole=f.at+Vector3.up*ankleRest*s;
            float l1=(rig[a+1].position-hip).magnitude,l2=(rig[a+2].position-rig[a+1].position).magnitude;
            var line=sole-hip;float d=Clamp(line.magnitude,.2f*(l1+l2),(l1+l2)*.999f);line=line.normalized;
            float cos=Clamp((l1*l1+d*d-l2*l2)/(2*l1*d),-1,1),sin=Sqrt(1-cos*cos);
            var toes=Quaternion.Euler(0,f.yaw,0)*Vector3.forward;
            var pole=Vector3.ProjectOnPlane(toes+right*((i==0?-1:1)*.12f*waddle),line).normalized;
            Aim(a,a+1,hip+line*(cos*l1)+pole*(sin*l1),w);
            Aim(a+1,a+2,hip+line*d,w);
            // The foot rolls the way the animator rolled it, a standing one lies flat.
            var acted=Quaternion.Slerp(Quaternion.Euler(f.pitch,f.yaw,0)*soleRest[i],Quaternion.Euler(0,DeltaAngle(yaw,f.yaw)*.6f,0)*soles[i],jog);
            var flat=Quaternion.Euler(f.up&&going<=.5f?24*Sin(PI*Clamp01(f.t)):0,f.yaw,0)*soleRest[i];
            rig[a+2].rotation=Quaternion.Slerp(rig[a+2].rotation,Quaternion.Slerp(flat,acted,air?1:going),w);
        }
        // ----- arms -----
        if(stream.sqrMagnitude>.4f&&action==Motion.Talk)free=true;
        for(int i=0;i<2;i++)Dangle(i,ahead,right,free?w:0,v,jog,air);
    }
    // Head and chest are as solid as the feet. Whatever sticks into a wall pushes the whole upper body back.
    void Unwall(float s,float dt){
        Vector3 out_=Vector3.zero;
        foreach(var (joint,up,r) in Bulk){
            var p=rig[joint].position+press+out_+rig[joint].up*(up*s);var q=p;ClearWorld(ref q,r*s);
            var push=q-p;push.y=0;out_+=push;
        }
        if(out_.sqrMagnitude>1e-7f)press=Vector3.ClampMagnitude(press+out_,.46f*s);
        else{
            // Is there room to come back?
            var back=press*Exp(-dt*9);bool blocked=false;
            foreach(var (joint,up,r) in Bulk){var p=rig[joint].position+back+rig[joint].up*(up*s);var q=p;ClearWorld(ref q,r*s);if((q-p).sqrMagnitude>1e-6f)blocked=true;}
            if(!blocked)press=back;
        }
        if(press.sqrMagnitude<1e-7f)return;
        // Hips give a little, the spine takes the rest, like somebody leaning away from a cupboard.
        rig[1].position+=press*.55f;
        float rise=Max(.25f*s,rig[6].position.y+.12f*s-rig[3].position.y);var axis=Vector3.Cross(Vector3.up,press);
        if(axis.sqrMagnitude>1e-8f)rig[3].rotation=Quaternion.AngleAxis(Atan2(press.magnitude*.55f,rise)*Rad2Deg,axis)*rig[3].rotation;
    }
    static readonly (int joint,float up,float r)[] Bulk={(6,.13f,.215f),(4,.02f,.2f),(1,0,.17f)};
    // Loose muscles: the arm knows where the pose wants it and gets there late, heavy and a bit too far.
    void Dangle(int i,Vector3 ahead,Vector3 right,float w,float v,float jog,bool air){
        int a=i==0?8:12;float s=transform.lossyScale.y,dt=Min(Time.deltaTime,.05f);
        var root=rig[a].position;float lu=(rig[a+1].position-root).magnitude,lf=(rig[a+2].position-rig[a+1].position).magnitude;
        ref var e=ref rope[i*2];ref var p=ref rope[i*2+1];ref var ev=ref ropeV[i*2];ref var pv=ref ropeV[i*2+1];
        if((e-root).sqrMagnitude>4){e=rig[a+1].position;p=rig[a+2].position;ev=pv=Vector3.zero;}
        var out_=right*(i==0?-1:1);
        Vector3 wantU=(rig[a+1].position-root)/lu,wantF=(rig[a+2].position-rig[a+1].position)/lf;
        // Wider swing for a stroll than the clip has, elbows a little off the ribs of these round people.
        if(!air){
            float strolling=going*(1-jog)*(action==Motion.Carry?0:1);
            if(strolling>0){
                float beat=-Cos(2*PI*(clock+i*.5f))*Lerp(8,16,InverseLerp(.4f,3,v))*swing;
                Vector3 Hang(float deg)=>Quaternion.AngleAxis(-deg,right)*Vector3.down;
                wantU=Vector3.Slerp(wantU,(Hang(beat-3)+out_*.13f).normalized,strolling);
                wantF=Vector3.Slerp(wantF,(Hang(beat+10+Max(0,beat)*.45f)+out_*.02f).normalized,strolling);
            }
            float fore=Vector3.Dot(wantU,ahead)*jog;
            wantU=(wantU+ahead*(fore*Lerp(.6f,.3f,jog)*swing*going)+out_*(.05f+.05f*(waddle-1))).normalized;
            wantF=(wantF+Vector3.down*.26f*jog*slack).normalized;                       // forearms too heavy for a sprinter's elbows
            float raised=(wantU*lu+wantF*lf).y+.13f*s;                                   // and never pumped up in front of the face
            if(raised>0&&jog>0)wantF=(wantF+Vector3.down*(raised/lf*jog*1.3f)).normalized;
        }else{
            wantU=Vector3.Slerp(wantU,(Vector3.up*.35f+out_*1.1f+ahead*(Sin(airTime*13+i*2)*.35f)).normalized,.75f);
            wantF=Vector3.Slerp(wantF,(Vector3.up*.75f+out_*.6f+ahead*(Sin(airTime*17+i)*.4f)).normalized,.75f);
        }
        int n=Clamp(CeilToInt(dt/.01f),1,6);float h=dt/n;
        float hold=air?120:210,damp=(air?9:13.5f)/slack,most=air?1.1f:Lerp(.42f,.4f,jog)*slack;
        var before=lastShoulder[i];if((before-root).sqrMagnitude>4)before=root;lastShoulder[i]=root;
        var carried=dt>0?(root-before)/dt:Vector3.zero;                     // drag counts against the body, not the street
        for(int k=1;k<=n;k++){
            var joint=Vector3.Lerp(before,root,(float)k/n);
            Vector3 e0=e,p0=p;
            ev+=(Vector3.down*7+(joint+wantU*lu-e)*hold-(ev-carried)*damp)*h;
            pv+=(Vector3.down*9+(e+wantF*lf-p)*hold*.72f-(pv-carried)*damp*.82f)*h;
            e+=ev*h;p+=pv*h;
            e=joint+Swung(e-joint,wantU,most)*lu;p=e+Swung(p-e,wantF,most*1.35f)*lf;
            if(k==n)for(int q=0;q<2;q++){
                ClearBodies(ref e,.045f*s,out_);ClearBodies(ref p,.05f*s,out_);
                if(Close){ClearWorld(ref e,.06f*s);ClearWorld(ref p,.085f*s);}
                e=joint+(e-joint).normalized*lu;p=e+(p-e).normalized*lf;
            }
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
        push.y=0;massV+=push*1.15f;tiltV+=push*.55f;nodV-=push*1.5f;sinkV-=push.magnitude*.2f;
    }
}
