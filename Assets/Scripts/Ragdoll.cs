using System.Collections.Generic;
using UnityEngine;
using static Scenery;
using static UnityEngine.Mathf;

// Loose limbs. Every animated pose passes through a few under-damped springs, so bodies waddle,
// heads bobble a beat behind and arms swing like wet noodles. A hard knock hands the skeleton
// to PhysX for a moment, then the same rig blends back into its clip.
public sealed partial class Resident {
    public const int Layer=2;                       // Ignore Raycast. Game queries use Scenery.Solid.
    public struct Spring{
        public float x,v;
        public void Step(float goal,float stiff,float damp,float dt){
            for(float t=dt;t>0;t-=.02f){
                float h=Min(t,.02f);
                v+=((goal-x)*stiff-v*damp)*h;x+=v*h;
            }
        }
    }
    float recover=4.75f;
    public float loose=1;
    Vector3 lastSpot,flow,lastFlow;
    float lastYaw;
    bool primed;
    Spring pitch,roll,twist,nodX,nodZ,armL,armR,foreL,foreR,flare,bounce;
    void Turn(int joint,Vector3 axis,float degrees){
        if(Abs(degrees)>.02f)rig[joint].rotation=Quaternion.AngleAxis(degrees,axis)*rig[joint].rotation;
    }
    void Loosen(float dt){
        var t=transform;
        if(!primed||dt<=0){
            primed=true;lastSpot=t.position;lastYaw=t.eulerAngles.y;flow=lastFlow=Vector3.zero;
            if(dt<=0){Gestures(0);return;}
        }
        dt=Min(dt,.1f);
        var speed=(t.position-lastSpot)/dt;lastSpot=t.position;
        if(speed.sqrMagnitude>500)speed=Vector3.zero;       // teleports are not acceleration
        flow=Vector3.Lerp(flow,speed,1-Exp(-dt*9));
        var push=(flow-lastFlow)/dt;lastFlow=flow;
        float yaw=t.eulerAngles.y,spin=Clamp(DeltaAngle(lastYaw,yaw)/dt,-360,360);lastYaw=yaw;
        Vector3 move=t.InverseTransformDirection(flow),jerk=Vector3.ClampMagnitude(t.InverseTransformDirection(push),22);
        bool seated=action==Motion.Sit||action==Motion.SitTalk;
        float k=loose*(seated?.35f:1),pace=Clamp01(new Vector2(move.x,move.z).magnitude/4.5f);
        // The clip's own feet keep the waddle in step with the walk.
        Vector3 fl=t.InverseTransformPoint(rig[17].position),fr=t.InverseTransformPoint(rig[21].position);
        float lift=Clamp((fl.y-fr.y)*6.5f,-1,1),stride=Clamp((fl.z-fr.z)*1.7f,-1,1);
        float idle=1-pace,beatTime=Time.time+beat*3;
        float going=Clamp01(pace*3);
        pitch.Step(pace*13-jerk.z*.95f+idle*2.2f*Sin(beatTime*1.13f),92,6.5f,dt);
        roll.Step(-lift*10*going-spin*.045f+jerk.x*.8f+idle*2.6f*Sin(beatTime*.71f),88,6.2f,dt);
        twist.Step(stride*13*going,130,9,dt);
        nodX.Step(-pitch.x*.75f+idle*3*Sin(beatTime*.93f+1),46,3.4f,dt);
        nodZ.Step(-roll.x*1.25f+idle*3.4f*Sin(beatTime*.57f),42,3.1f,dt);
        armL.Step(-stride*26*going-jerk.z*1.6f,60,4.2f,dt);
        armR.Step(stride*26*going-jerk.z*1.6f,60,4.2f,dt);
        foreL.Step(armL.v*.11f,54,3.6f,dt);
        foreR.Step(armR.v*.11f,54,3.6f,dt);
        flare.Step(pace*21+Abs(spin)*.08f,50,4.4f,dt);
        bounce.Step(-Abs(lift)*.028f*going,210,11,dt);
        Vector3 right=t.right,ahead=t.forward,up=t.up;
        rig[1].position+=up*bounce.x*k;
        Turn(1,ahead,roll.x*.45f*k);
        Turn(3,right,pitch.x*.55f*k);Turn(3,ahead,roll.x*.45f*k);
        Turn(4,right,pitch.x*.45f*k);Turn(4,up,twist.x*k);
        Turn(5,right,nodX.x*.4f*k);
        Turn(6,right,nodX.x*.6f*k);Turn(6,ahead,nodZ.x*k);Turn(6,up,-twist.x*.7f*k);
        bool busy=action==Motion.Carry||action==Motion.Phone||action==Motion.Fold||action==Motion.Fix||action==Motion.Pick||seated;
        float a=busy?.12f*k:k;
        Turn(8,right,armL.x*a);Turn(8,ahead,-flare.x*a);
        Turn(12,right,armR.x*a);Turn(12,ahead,flare.x*a);
        Turn(9,right,foreL.x*a);Turn(13,right,foreR.x*a);
        Gestures(dt);
    }
    // A shove without losing footing: spring velocities only.
    public void Nudge(Vector3 world,float power){
        var d=transform.InverseTransformDirection(world.normalized)*power;
        Shove(world.normalized*power*1.9f);
        pitch.v+=d.z*210;roll.v-=d.x*210;nodX.v-=d.z*320;nodZ.v+=d.x*320;flare.v+=power*260;
    }

    // ---------- full ragdoll ----------
    sealed class Limb{public int joint,parent;public Rigidbody mass;public Collider hull;public CharacterJoint link;}
    static readonly (int joint,int parent,int tip,float r,float kg)[] Bones={
        (1,-1,3,.15f,14),(4,1,5,.17f,16),(6,4,-1,.2f,6),
        (8,4,9,.055f,2.4f),(9,8,10,.05f,1.8f),(12,4,13,.055f,2.4f),(13,12,14,.05f,1.8f),
        (15,1,16,.075f,5),(16,15,17,.065f,4),(19,1,20,.075f,5),(20,19,21,.065f,4)};
    List<Limb> limbs;
    public bool Down{get;private set;}
    public bool fallen;                              // set by a fall, cleared once a posted worker is back in place
    public float downUntil;
    float downAt;
    public Vector3 Flight=>Down&&limbs!=null?limbs[0].mass.linearVelocity:Vector3.zero;
    public Vector3 Pelvis=>rig[1].position;
    public Vector3 Crown=>rig[6].position;
    void Assemble(){
        limbs=new List<Limb>();
        var slick=new PhysicsMaterial("Limbs"){bounciness=.24f,dynamicFriction=.55f,staticFriction=.6f,bounceCombine=PhysicsMaterialCombine.Maximum};
        foreach(var b in Bones){
            var bone=rig[b.joint];
            var limb=new Limb{joint=b.joint,parent=b.parent};
            var shell=new GameObject("Hull").transform;
            shell.gameObject.layer=Layer;
            shell.SetParent(bone,false);
            if(b.tip<0){
                var ball=shell.gameObject.AddComponent<SphereCollider>();
                ball.radius=b.r;shell.position=bone.position+transform.up*.24f;limb.hull=ball;
            }else{
                Vector3 span=rig[b.tip].position-bone.position;
                shell.SetPositionAndRotation(bone.position+span*.5f,Quaternion.FromToRotation(Vector3.up,span));
                var pill=shell.gameObject.AddComponent<CapsuleCollider>();
                pill.radius=b.r;pill.height=span.magnitude+b.r*1.1f;limb.hull=pill;
            }
            limb.hull.sharedMaterial=slick;limb.hull.enabled=false;
            limb.mass=bone.gameObject.AddComponent<Rigidbody>();
            limb.mass.mass=b.kg;limb.mass.isKinematic=true;limb.mass.angularDamping=.35f;limb.mass.linearDamping=.06f;
            limb.mass.maxAngularVelocity=16;
            limbs.Add(limb);
        }
    }
    public void Flop(Vector3 velocity,float seconds=2.6f){
        if(rig==null)return;
        if(!Down){
            if(limbs==null)Assemble();
            body.updateWhenOffscreen=true;
            // Bodies that just woke up still remember where they fell asleep.
            Physics.SyncTransforms();
            foreach(var l in limbs){
                l.mass.position=rig[l.joint].position;l.mass.rotation=rig[l.joint].rotation;
                l.hull.enabled=true;l.mass.isKinematic=false;
                l.mass.interpolation=RigidbodyInterpolation.Interpolate;
                l.mass.collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic;
                if(l.parent<0)continue;
                var link=l.link=rig[l.joint].gameObject.AddComponent<CharacterJoint>();
                link.connectedBody=rig[l.parent].GetComponent<Rigidbody>();
                bool hinge=l.joint==9||l.joint==13||l.joint==16||l.joint==20;
                link.lowTwistLimit=new SoftJointLimit{limit=hinge?-12:-38};
                link.highTwistLimit=new SoftJointLimit{limit=hinge?12:38};
                link.swing1Limit=new SoftJointLimit{limit=hinge?88:l.joint==4?26:l.joint==6?44:78};
                link.swing2Limit=new SoftJointLimit{limit=hinge?64:l.joint==4?22:l.joint==6?38:60};
                link.enableProjection=true;link.enablePreprocessing=false;
            }
            if(parcel)parcel.gameObject.SetActive(false);
            if(phone)phone.gameObject.SetActive(false);
            var post=GetComponent<CapsuleCollider>();if(post)post.enabled=false;
            Down=fallen=true;downAt=Time.time;
        }
        downUntil=Time.time+seconds;
        velocity=Vector3.ClampMagnitude(velocity,17);
        // The whole body turns around its middle, so a knock becomes a somersault instead of a flying statue.
        var flat=Vector3.ProjectOnPlane(velocity,Vector3.up);
        var tumble=Vector3.ClampMagnitude(Vector3.Cross(Vector3.up,flat)*1.7f,9)+Random.insideUnitSphere*Min(2.6f,.8f+velocity.magnitude*.4f);
        var middle=limbs[1].mass.worldCenterOfMass;
        foreach(var l in limbs){
            l.mass.linearVelocity=velocity+Vector3.Cross(tumble,l.mass.worldCenterOfMass-middle);
            l.mass.angularVelocity=tumble;
            if(l.joint>=8)l.mass.angularVelocity+=Random.insideUnitSphere*Min(7,velocity.magnitude*1.4f);   // flailing
        }
    }
    void TickFlop(){
        body.SetBlendShapeWeight(0,100*Clamp01(1-Abs(Repeat(Time.time*1.7f+beat,1.1f)-.15f)*9));
        body.SetBlendShapeWeight(1,Time.time-downAt<1.1f?92:18);
        if(rig[1].position.y<Region.Ground(rig[1].position.x,rig[1].position.z)-3)downUntil=0;
        if(Hung||Time.time<downUntil)return;
        if(limbs[0].mass.linearVelocity.sqrMagnitude>2.2f&&Time.time<downUntil+2.5f)return;
        Rise();
    }
    public void Rise(){
        if(!Down)return;
        Down=Hung=false;
        var post=GetComponent<CapsuleCollider>();if(post)post.enabled=true;
        var worldP=new Vector3[rig.Length];var worldQ=new Quaternion[rig.Length];
        for(int i=0;i<rig.Length;i++){worldP[i]=rig[i].position;worldQ[i]=rig[i].rotation;}
        foreach(var l in limbs){
            if(l.link)Destroy(l.link);
            l.mass.interpolation=RigidbodyInterpolation.None;
            l.mass.collisionDetectionMode=CollisionDetectionMode.Discrete;
            l.mass.isKinematic=true;l.hull.enabled=false;
        }
        var at=worldP[1];
        float floor=Physics.Raycast(at+Vector3.up*.6f,Vector3.down,out var hit,3,Solid,QueryTriggerInteraction.Ignore)?hit.point.y:Region.Ground(at.x,at.z);
        var facing=Vector3.ProjectOnPlane(worldP[1]-worldP[6],Vector3.up);
        transform.SetPositionAndRotation(new Vector3(at.x,floor,at.z),facing.sqrMagnitude>.01f?Quaternion.LookRotation(facing):transform.rotation);
        for(int i=0;i<rig.Length;i++)rig[i].SetPositionAndRotation(worldP[i],worldQ[i]);
        for(int i=0;i<rig.Length;i++){from[i].pos=rig[i].localPosition;from[i].rot=rig[i].localRotation;}
        body.updateWhenOffscreen=false;
        phase=0;blend=0;recover=1.45f;primed=false;gaitOn=0;roseAt=Time.time;
        pitch=roll=twist=nodX=nodZ=armL=armR=foreL=foreR=flare=bounce=default;
        nodZ.v=260;roll.v=-190;pitch.v=150;            // dizzy on the way up
    }
    void OnDisable(){if(Down)Rise();}

    // ---------- smokes ----------
    Transform smoke;
    float nextPuff;
    int smokeKind=-1;
    // kind: -1 nothing, 0 cigarette, 1 cigar, 2 hand-rolled
    public void Smoke(Transform stick,int kind){
        if(smoke)Destroy(smoke.gameObject);
        smoke=stick;smokeKind=kind;
        if(!smoke)return;
        smoke.SetParent(rig[6],false);
        smoke.position=transform.TransformPoint(V(.05f,0,.21f))+Vector3.up*(rig[6].position.y-transform.position.y+.075f);
        smoke.rotation=transform.rotation*Quaternion.Euler(6,18,0);
        nextPuff=Time.time+1;
    }
    public bool Smoking=>smoke;
    void PuffSmoke(){
        if(!smoke||Time.time<nextPuff)return;
        nextPuff=Time.time+.5f;
        Fx.Smoke(smoke.position+smoke.forward*.12f,smokeKind==1?.16f:.1f);
    }

    // ---------- being handled by other people ----------
    public bool Hung{get;private set;}
    // Pelvis pinned to a shoulder or a hook, everything else dangles.
    public void Hang(Vector3 at,Quaternion turn){
        if(!Down)Flop(Vector3.zero,1);
        if(!Down)return;
        var core=limbs[0].mass;
        if(!Hung){Hung=true;core.isKinematic=true;}
        downUntil=Time.time+1;
        if((core.position-at).sqrMagnitude>16){var shift=at-core.position;foreach(var l in limbs)l.mass.position+=shift;}
        core.MovePosition(at);core.MoveRotation(turn);
    }
    public void Release(Vector3 velocity,float seconds){
        if(!Hung){Flop(velocity,seconds);return;}
        Hung=false;limbs[0].mass.isKinematic=false;
        Flop(velocity,seconds);
    }
    // Other machines simulate their own tumble. Pull it gently towards where the owner says it lies.
    public void Settle(Vector3 pelvis){
        if(!Down||Hung)return;
        var core=limbs[0].mass;var gap=pelvis-core.position;
        if(gap.sqrMagnitude>36)foreach(var l in limbs)l.mass.position+=gap;
        else if(gap.sqrMagnitude>.16f)core.linearVelocity=Vector3.Lerp(core.linearVelocity,gap*4,.25f);
    }
    public void Wake(){if(Down)downUntil=0;}

    // ---------- seats, tools and pointing ----------
    float slump,raise,raiseGoal;
    Vector3 pointAt=Vector3.forward;
    Transform tool;
    public int toolKind=-1;
    // Places the seated pelvis on a cushion. Lean tips the spine sideways, out of the window.
    public void SitAt(Vector3 cushion,Quaternion facing,float lean,Motion pose=Motion.Sit){
        if(Down)return;
        if(action!=pose)Play(pose,1);
        slump=lean;
        var t=transform;
        t.rotation=facing;
        t.position+=cushion-rig[1].position;
    }
    public void Stand(){slump=stoop=0;}
    public Transform Held=>tool;
    public void Equip(Transform model,int kind){
        if(tool)Destroy(tool.gameObject);
        tool=model;toolKind=kind;
        if(!tool)return;
        tool.SetParent(rig[14],false);
        tool.localPosition=Vector3.up*.1f;
    }
    // World direction for the right arm. Zero weight lets it swing again.
    public void Raise(Vector3 direction,float weight){pointAt=direction;raiseGoal=weight;}
    void Gestures(float dt){
        if(slump!=0){
            Turn(3,transform.forward,slump*.4f);Turn(4,transform.forward,slump*.6f);Turn(6,transform.forward,-slump*.55f);
        }
        raise=MoveTowards(raise,raiseGoal,dt*7);
        if(raise>.001f){
            void Point(int joint,int tip){
                var now=(rig[tip].position-rig[joint].position).normalized;
                rig[joint].rotation=Quaternion.Slerp(Quaternion.identity,Quaternion.FromToRotation(now,pointAt),raise)*rig[joint].rotation;
            }
            Point(12,13);Point(13,14);
        }
        SeatLimbs(dt);
        if(tool)tool.rotation=Quaternion.Slerp(transform.rotation*Quaternion.Euler(toolKind==Scenery.Rod?-38:toolKind==Scenery.Detector?34:72,0,0),Quaternion.LookRotation(pointAt),raise);
    }
}
