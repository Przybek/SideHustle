using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static Scenery;
using static UnityEngine.Mathf;

// Everything with a body touches everything else with a body. Arms slide around trunks, thighs, heads, other
// people, walls and cars. Bodies push each other out of the way, stumble when shoved, go down when somebody
// runs into them, and a person who is flying takes the bystanders along.
public sealed partial class Resident {
    static readonly Collider[] touched=new Collider[12];
    static SphereCollider probe;
    static readonly List<Resident> standing=new();   // simulated people of this frame, for arms and shoulders
    static int standingAt=-1;
    public float Girth=>(.150f+.017f*look[Part.Build])*transform.lossyScale.y;
    // How hard somebody is to move. An average build is one.
    public float Mass=>.62f+.19f*look[Part.Build];
    public Vector3 Drift=>stream;
    public Vector3 pushed;                            // metres the owner of this body still has to move it
    public float touchedAt=-9;
    public Vector3 TakePush(){var p=pushed;pushed=Vector3.zero;return p;}
    float facing=float.NaN,facingV;
    // Outside of aiming, the body turns to where it is going instead of sliding sideways like a chess piece.
    public float Heading(float view,Vector3 velocity,bool locked){
        velocity.y=0;
        if(float.IsNaN(facing))facing=view;
        float want=locked?view:velocity.sqrMagnitude>.6f?Atan2(velocity.x,velocity.z)*Rad2Deg:Abs(DeltaAngle(facing,view))>75?view:facing;
        return facing=SmoothDampAngle(facing,want,ref facingV,locked?.05f:.12f,900);
    }
    // Positions from another machine arrive about 16 times a second. Walk between them instead of hopping.
    Vector3 netAt,netV;float netYaw,netWhen=-9;
    public float Speed=>Time.time-netWhen<.4f?netV.magnitude:0;
    public void Follow(Vector3 at,float yaw){
        float gap=Time.time-netWhen;
        if(gap>.6f||(at-transform.position).sqrMagnitude>16){netV=Vector3.zero;transform.SetPositionAndRotation(at,Quaternion.Euler(0,yaw,0));}
        else if(gap>.001f)netV=Vector3.Lerp(netV,Vector3.ClampMagnitude((at-netAt)/Max(.03f,gap),16),.6f);
        netAt=at;netYaw=yaw;netWhen=Time.time;
    }
    void Glide(float dt){
        float age=Time.time-netWhen;
        if(age>.4f||dt<=0)return;
        var goal=netAt+netV*Min(age,.12f);
        transform.SetPositionAndRotation(Vector3.Lerp(transform.position+netV*dt,goal,1-Exp(-dt*11)),Quaternion.Euler(0,netYaw,0));
    }
    void Present(){
        if(standingAt!=Time.frameCount){standingAt=Time.frameCount;standing.Clear();}
        standing.Add(this);
    }
    static Vector3 OnLine(Vector3 p,Vector3 a,Vector3 b){var ab=b-a;return a+ab*Clamp01(Vector3.Dot(p-a,ab)/Max(.0001f,ab.sqrMagnitude));}
    static bool Out(ref Vector3 p,Vector3 centre,float r,Vector3 spare){
        var d=p-centre;float m=d.magnitude;if(m>=r)return false;
        p=centre+(m>.002f?d/m:spare)*r;return true;
    }
    // Own trunk, head and thighs, then whoever stands close. r is the thickness of the arm at this point.
    void ClearBodies(ref Vector3 p,float r,Vector3 outward){
        float s=transform.lossyScale.y,g=Girth;
        Vector3 hip=rig[1].position,chest=rig[4].position;
        Out(ref p,OnLine(p,hip,chest+(chest-hip)*.35f),g+r,outward);
        Out(ref p,rig[6].position+Vector3.up*.14f*s,.17f*s+r,outward);
        Out(ref p,OnLine(p,rig[15].position,rig[16].position),.075f*s+r,outward);
        Out(ref p,OnLine(p,rig[19].position,rig[20].position),.075f*s+r,outward);
        foreach(var o in standing){
            if(o==this||!o||(o.transform.position-transform.position).sqrMagnitude>1.7f)continue;
            Vector3 a=o.rig[1].position-Vector3.up*.35f,b=o.rig[6].position;
            var c=OnLine(p,a,b);
            if(Out(ref p,c,o.Girth+r,outward))o.nodV+=(c-p)*2;
        }
    }
    void ClearWorld(ref Vector3 p,float r){
        if(!probe){
            probe=new GameObject("Contact probe"){hideFlags=HideFlags.HideAndDontSave}.AddComponent<SphereCollider>();
            probe.isTrigger=true;probe.gameObject.layer=Layer;probe.transform.position=Vector3.down*900;
        }
        int n=Physics.OverlapSphereNonAlloc(p,r,touched,Scenery.Solid,QueryTriggerInteraction.Ignore);
        for(int i=0;i<n;i++){
            var c=touched[i];
            if(c is CharacterController||c.transform.IsChildOf(transform))continue;
            probe.radius=r;
            if(Physics.ComputePenetration(probe,p,Quaternion.identity,c,c.transform.position,c.transform.rotation,out var way,out float deep))p+=way*Min(deep,.25f);
        }
    }
    bool Close=>(transform.position-Eye).sqrMagnitude<15*15;
}

public partial class Harbor {
    readonly List<(int code,Resident who)> crowdNow=new();
    float bargeAt,wallAt;Vector3 lastWalk;
    float ContactRadius=>.31f;
    void ContactTick(float dt){
        Resident.Eye=cam.transform.position;
        crowdNow.Clear();
        foreach(var b in Bodies(pos,17)){
            if(b.code>=900&&b.code<1000)continue;
            var a=Body(b.code);if(a&&a.enabled&&b.code!=ownId)crowdNow.Add((b.code,a));
        }
        if(dt<=0)return;
        for(int i=0;i<crowdNow.Count;i++)for(int j=i+1;j<crowdNow.Count;j++)Meet(crowdNow[i],crowdNow[j]);
        if(!Driving&&!selfDown&&page!="build")Barge();
        ThrownIntoPeople();
    }
    // Two people. Standing ones share the overlap by weight, a flying one takes the other along.
    void Meet((int code,Resident who) a,(int code,Resident who) b){
        if(a.who.Down&&b.who.Down||a.who.Hung||b.who.Hung)return;            // ragdolls meet in the physics engine
        if(a.who.Down||b.who.Down){
            if(client)return;
            var (flying,other)=a.who.Down?(a,b):(b,a);
            var speed=flying.who.Flight;
            if(speed.sqrMagnitude<3.4f*3.4f||Time.time-other.who.touchedAt<1.2f)return;
            var gap=other.who.transform.position+Vector3.up*.9f-flying.who.Pelvis;
            if(gap.sqrMagnitude>.62f||Vector3.Dot(gap,speed)<0)return;
            other.who.touchedAt=Time.time;
            Strike(other.code,speed*.62f+Vector3.up*1.6f,2.6f,0);
            return;
        }
        Vector3 pa=a.who.transform.position,pb=b.who.transform.position;
        if(Abs(pa.y-pb.y)>1.2f)return;
        var d=pb-pa;d.y=0;float m=d.magnitude,room=a.who.Girth+b.who.Girth+.12f;
        if(m>=room||m<.001f)return;
        d/=m;float wa=b.who.Mass/(a.who.Mass+b.who.Mass),over=room-m;
        a.who.pushed-=d*(over*wa);b.who.pushed+=d*(over*(1-wa));
        float closing=Vector3.Dot(a.who.Drift-b.who.Drift,d);
        if(closing>.5f&&Time.time-Max(a.who.touchedAt,b.who.touchedAt)>.7f){
            a.who.touchedAt=b.who.touchedAt=Time.time;
            a.who.Shove(-d*closing*wa);b.who.Shove(d*closing*(1-wa));
        }
    }
    // Me against everybody else. Walking makes them step aside, jogging makes them stumble, sprinting takes
    // them down. Somebody much heavier than me stays up and I am the one on the floor.
    void Barge(){
        var v=walkVelocity+shove;v.y=0;
        foreach(var (code,a) in crowdNow){
            if(a.Down||a.Hung||Time.time-a.touchedAt<.05f)continue;
            var to=a.transform.position-pos;if(Abs(to.y)>1.35f)continue;
            to.y=0;float d=to.magnitude,room=a.Girth+ContactRadius+.08f;
            if(d>=room||d<.001f)continue;
            var n=to/d;float closing=Vector3.Dot(v-a.Drift,n),m=a.Mass;
            var push=n*(room-d);
            bool peer=code<4;
            if(!peer)a.pushed+=push*(1/(1+m));
            Step(-push*(peer?1:m/(1+m)));
            if(closing<.7f||Time.time<bargeAt)continue;
            bargeAt=Time.time+.22f;a.touchedAt=Time.time;
            var chest=a.transform.position+Vector3.up*1.2f;
            if(closing>5.4f){
                bool wall=m>1.3f&&!peer;
                PlayAt("hit",chest,1);PlayAt("grunt",chest,.9f,.9f+code%5*.05f);Fx.Stars(a.Crown);shake=Max(shake,.55f);
                if(wall){
                    a.Shove(n*closing*.5f);
                    Topple(ownId,-n*3.4f+Vector3.up*2,1.7f);
                }else{
                    Strike(code,n*(closing*.72f/Max(.8f,m))+Vector3.up*2.1f,2.7f,0);
                    walkVelocity-=n*Min(closing,closing*.6f*m);tip_.v+=70;roll_.v+=Random.value<.5f?90:-90;
                }
                Witness("barge",chest);
            }else{
                float hard=InverseLerp(.7f,5.4f,closing);
                a.Shove(n*closing*(.55f+.35f*hard)/m);
                if(!peer)a.pushed+=n*(.10f+.35f*hard)/m;
                walkVelocity-=n*(closing*Lerp(.35f,.6f,hard)*Min(1.2f,m));
                tip_.v+=30*hard;shake=Max(shake,.3f*hard);
                PlayAt("jump",chest,.4f+.5f*hard,.8f);
                if(hard>.45f){PlayAt("grunt",chest,.45f,1.05f);Witness("bump",chest);}
            }
        }
    }
    void Step(Vector3 by){if(body.enabled){by.y=0;body.Move(by);}}
    // Running flat into a wall is a dull thud and two steps back.
    void WallBump(Vector3 wanted,Vector3 before){
        wanted.y=0;var got=body.velocity;got.y=0;
        if((body.collisionFlags&CollisionFlags.Sides)==0||wanted.magnitude<5.6f)return;
        float lost=wanted.magnitude-Vector3.Dot(got,wanted.normalized);
        if(lost<4.6f||Time.time<wallAt)return;
        wallAt=Time.time+.7f;
        shove-=wanted.normalized*2.6f;walkVelocity=Vector3.zero;tip_.v+=150;shake=Max(shake,.6f);
        PlayAt("thud",pos+Vector3.up,.8f);PlayAt("grunt",pos+Vector3.up*1.5f,.4f);
    }
    // A thrown toaster is a thrown toaster.
    void ThrownIntoPeople(){
        if(client)return;
        foreach(var o in state.finds){
            if(!o.airborne||o.motion.sqrMagnitude<20)continue;
            foreach(var (code,a) in crowdNow){
                if(a.Down||Time.time-a.touchedAt<.8f)continue;
                var at=ItemCenter(o);
                var near=a.transform.position+Vector3.up*Clamp(at.y-a.transform.position.y,.2f,1.75f);
                if((near-at).sqrMagnitude>.2f||Vector3.Dot(near-at,o.motion)<0)continue;
                a.touchedAt=Time.time;float speed=o.motion.magnitude;
                if(speed>8.5f)Strike(code,o.motion*.45f+Vector3.up*1.8f,2.4f,0);
                else{a.Shove(o.motion*.5f);PlayAt("grunt",near,.6f);PlayAt("hit",near,.6f);}
                o.motion=Vector3.Reflect(o.motion,(at-near).normalized)*.28f+Vector3.up*1.2f;
                break;
            }
        }
    }
    // ---------- a head that weighs something ----------
    Resident.Spring tip_,roll_,dip_;
    void HeadTick(float dt){
        if(dt<=0)return;
        var local=Quaternion.Euler(0,-yaw,0)*walkVelocity;
        var pull=Vector3.ClampMagnitude(Quaternion.Euler(0,-yaw,0)*(walkVelocity-lastWalk)/dt,45);lastWalk=walkVelocity;
        tip_.Step(-pull.z*.075f+local.z*.12f,85,8,dt);                 // stop dead and the view tips forward
        roll_.Step(-local.x*.3f-pull.x*.05f,80,8,dt);
        dip_.Step(0,190,13,dt);
    }
}
