using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static Scenery;
using static UnityEngine.Mathf;

// Everything friends do to each other. Falls, slaps, piggybacks and gestures travel as small events:
// whoever causes one applies it at once, the host relays it, and each machine plays its own tumble.
public partial class Harbor {
    Resident self;
    bool selfDown,third;
    float downSince,upAt=-9,lookBoom=3;
    int carriedBy=-1,carrying=-1,wriggle;
    int act,shownAct;                               // 0 none, 1 dance, 2 sit, 3 wave, 4 point, 5 high five
    float actUntil;
    readonly Dictionary<int,int> piggyback=new();   // carried player -> carrier
    readonly Dictionary<int,string> crewNames=new();
    bool Helpless=>selfDown||carriedBy>=0;

    Resident Avatar(int id){
        if(id==ownId)return Self();
        if(dolls.TryGetValue(id,out var d))return d;
        if(client)return guests.TryGetValue(id,out var g)&&g?g.GetComponent<Resident>():null;
        var p=peers.Find(q=>q.ready&&q.id==id);
        return p?.model?p.model.GetComponent<Resident>():null;
    }
    Resident Self(){
        if(!self){
            self=city.Cast(pos,yaw,myLook);self.name="You";self.gameObject.SetActive(false);
        }
        return self;
    }
    IEnumerable<int> Crewmates(){
        if(client)return guests.Keys;
        return peers.Where(p=>p.ready).Select(p=>p.id);
    }
    string CrewName(int id)=>id==ownId?"You":crewNames.TryGetValue(id,out var n)&&n!=""?n:id==0?"Host":"Crewmate "+id;
    Vector3 CrewPos(int id)=>id==ownId?pos:client?(guests.TryGetValue(id,out var g)&&g?g.position:Vector3.one*9999):peers.Find(p=>p.id==id)?.player??Vector3.one*9999;

    // ---------- events ----------
    void Emit(Packet e,Link except=null){
        e.kind="ev";
        if(client)host.Send(e);
        else foreach(var p in peers)if(p.ready&&p!=except)p.Send(e);
    }
    void Share(Packet e){e.id=ownId;Happen(e);if(Online)Emit(e);}
    void Happen(Packet e){
        var who=e.id==ownId?null:Avatar(e.id);
        switch(e.op){
            case "flop":
                Unseat(e.rot);
                if(e.rot==ownId)KnockSelf(e.point,e.angle);
                else{var a=Avatar(e.rot);if(a&&a.gameObject.activeSelf)a.Flop(e.point,e.angle);}
                break;
            case "slap":
                PlayAt("slap",CrewPos(e.rot),.9f);
                if(e.rot==ownId){
                    if(selfDown)self.Wake();else shake=Max(shake,.5f);
                    Toast(selfDown?CrewName(e.id)+" slapped you awake":CrewName(e.id)+" slapped you");
                }else{var a=Avatar(e.rot);if(a){if(a.Down)a.Wake();else a.Nudge(e.point,1.4f);Fx.Stars(a.Crown);}}
                break;
            case "lift":
                piggyback[e.rot]=e.id;
                if(e.rot==ownId){carriedBy=e.id;wriggle=0;if(!selfDown)KnockSelf(Vector3.zero,1);Toast(CrewName(e.id)+" picked you up   /   Mash Space to wriggle free");}
                if(e.id==ownId)carrying=e.rot;
                break;
            case "drop":
                piggyback.Remove(e.rot);
                if(carrying==e.rot)carrying=-1;
                if(e.rot==ownId){carriedBy=-1;if(self)self.Release(e.point,e.angle);}
                else Avatar(e.rot)?.Release(e.point,e.angle);
                PlayAt("whoosh",CrewPos(e.rot),.6f);
                break;
            case "five":Clap(e);break;
            case "act":
                if(who){who.Raise(Vector3.zero,0);if(e.tool==5)PlayAt("whoosh",who.transform.position+Vector3.up*1.7f,.35f,1.4f);}
                break;
            case "shot":ShowShot(e);break;
            case "swing":if(who){who.Nudge(e.point,1);PlayAt("whoosh",who.transform.position,.7f);}break;
            case "knock":Unseat(e.rot);KnockLocal(e.rot,e.point,e.angle);break;
            case "truck":TruckEvent(e);break;
            case "horn":PlayAt("horn",state.truck,1);CrowdReact("horn",state.truck);break;
            case "lure":SeeLure(e);break;
            case "geyser":Geyser(e.point);break;
            case "splashdown":Fx.Splash(e.point,RoundToInt(46*e.angle));PlayAt("splash",e.point,e.angle,.8f);break;
            case "sound":PlayAt(e.text,e.point,e.angle);break;
            case "puff":Fx.Exhale(e.point,e.actor,e.tool);if(who)PlayAt("exhale",e.point,.5f);break;
            case "light":if(who)who.Smoke(e.tool>0?city.ToolModel(e.tool):null,e.tool==6?1:e.tool==7?2:0);break;
            case "deal":ShowDeal(e);break;
            case "halt":Halted(e);break;
            case "dawn":Morning(e);break;
            case "snooze":SleepAsk(e);break;
            case "name":crewNames[e.id]=e.text.Length>14?e.text.Substring(0,14):e.text;break;
            case "voice":HearVoice(e);break;
            case "flash":Flashed(e);break;
        }
    }
    // Speed in m/s, seconds on the floor. Called for ourselves only, the event has already gone out.
    void KnockSelf(Vector3 velocity,float seconds){
        if(!inGame||selfDown&&Time.time-downSince<.3f)return;
        if(Driving)LeaveSeatFor(ownId);
        Self();
        if(!selfDown){
            var at=pos;
            self.transform.SetPositionAndRotation(at,Quaternion.Euler(0,yaw,0));   // first the place, then the bodies
            self.gameObject.SetActive(true);self.Stand();
            self.Play(Motion.Idle,1,true);
            selfDown=true;downSince=Time.time;act=0;
            body.enabled=false;walkVelocity=Vector3.zero;vertical=0;
            if(page!="")ScreenPage("");
            LetGo();skillDone=null;pour=-1;reloadUntil=0;
            if(hands)hands.gameObject.SetActive(false);
        }
        Physics.SyncTransforms();                       // or the limbs wake up where they fell the last time
        self.Flop(velocity,seconds);
        PlayAt("thud",pos,.7f);PlayAt("grunt",pos,.8f);
    }
    // Knock someone over from here: a crewmate, or ourselves.
    void Topple(int id,Vector3 velocity,float seconds)=>Share(new Packet{op="flop",rot=id,point=velocity,angle=seconds});

    void CrewTick(float dt){
        if(!inGame)return;
        foreach(var pair in piggyback.ToArray()){
            var load=Avatar(pair.Key);
            Vector3 feet=CrewPos(pair.Value);
            float face=pair.Value==ownId?yaw:Avatar(pair.Value)?Avatar(pair.Value).transform.eulerAngles.y:0;
            if(!load||feet.x>9000){piggyback.Remove(pair.Key);if(pair.Key==ownId)carriedBy=-1;if(carrying==pair.Key)carrying=-1;continue;}
            var turn=Quaternion.Euler(0,face,0);
            if(!load.gameObject.activeSelf)load.gameObject.SetActive(true);
            load.Hang(feet+turn*V(.3f,1.52f,-.02f),turn*Quaternion.Euler(94,0,0));
        }
        if(selfDown){
            body.transform.position=self.Pelvis+Vector3.down*.2f;
            if(carriedBy>=0){
                if(Input.GetKeyDown(KeyCode.Space)&&++wriggle>=8)Share(new Packet{op="drop",rot=ownId,point=Vector3.up*2,angle=1.2f});
            }else if(!self.Down){
                selfDown=false;upAt=Time.time;
                yaw=self.transform.eulerAngles.y;pitch=6;
                Teleport(self.transform.position);
                if(!third)self.gameObject.SetActive(false);
                if(hands)hands.gameObject.SetActive(true);
            }
            if(!testing){
                yaw+=Input.GetAxisRaw("Mouse X")*2.15f*sensitivity;
                pitch=Clamp(pitch-Input.GetAxisRaw("Mouse Y")*2.15f*sensitivity*(invertY?-1:1),-35,75);
            }
            if(selfDown)Orbit(self.Pelvis+Vector3.up*.35f,3.4f,dt);
            return;
        }
        if(actUntil>0&&Time.time>actUntil){act=0;actUntil=0;}
        bool show=third&&!Driving;
        if(self&&!Driving&&self.gameObject.activeSelf!=show){self.gameObject.SetActive(show);if(show)self.Stand();}
        if(show){
            Self();
            self.transform.SetPositionAndRotation(pos,Quaternion.Euler(0,self.Heading(yaw,body.velocity,ShownTool>0||Hauling!=null||act>0),0));
            Animate(self,body.velocity,!body.isGrounded&&Abs(vertical)>2.5f,Hauling!=null?6:act,cam.transform.forward,ShownTool);
            Orbit(pos+Vector3.up*1.5f+Quaternion.Euler(0,yaw,0)*Vector3.right*.42f,2.7f,dt);
        }
    }
    void Orbit(Vector3 focus,float distance,float dt){
        var turn=Quaternion.Euler(Clamp(pitch,-70,80),yaw,0);
        var back=turn*Vector3.back;
        float reach=distance;
        if(Physics.SphereCast(focus,.2f,back,out var hit,distance,Solid,QueryTriggerInteraction.Ignore))reach=Max(.3f,hit.distance-.05f);
        lookBoom=Min(reach,Lerp(lookBoom,distance,1-Exp(-dt*6)));
        cam.transform.SetPositionAndRotation(focus+back*lookBoom,turn);
    }
    // One place decides how a crew member looks, for ourselves in third person and for everyone else.
    void Animate(Resident r,Vector3 velocity,bool air,int gesture,Vector3 aim,int held){
        velocity.y=0;float v=velocity.magnitude;
        r.Play(air?Motion.Jump:v>5.8f?Motion.Run:v>4.1f?Motion.Jog:v>.35f?Motion.Walk:
            gesture==1?Motion.Dance:gesture==2?Motion.Sit:gesture==3?Motion.Talk:gesture==6?Motion.Carry:Motion.Idle);
        ShowTool(r,held);r.LetGoAll();r.Lean(0);
        bool armed=held==2||held==3||held==1;
        if(gesture==3)r.Raise((Vector3.up+r.transform.right*(.35f+.35f*Sin(Time.time*11))).normalized,1);
        else if(gesture==4||gesture==5)r.Raise(gesture==4?aim:(Vector3.up*.8f+r.transform.forward).normalized,1);
        else if(gesture==10)r.Raise((aim+Vector3.up*.16f).normalized,1);           // phone up, one eye shut
        else if(gesture==9){r.Raise(Vector3.zero,0);PushPose(r);}
        else r.Raise(held==1?(aim+Vector3.up*.7f).normalized:aim,armed?1:0);
    }
    void ShowTool(Resident r,int kind){
        if(kind==0)kind=-1;
        if(r.toolKind==kind)return;
        r.Equip(kind>0?city.ToolModel(kind):null,kind);
    }

    // ---------- aiming at friends ----------
    int friend=-1;
    bool AimCrew(){
        friend=-1;
        if(!Online&&!testing)return false;
        float best=2.7f;
        foreach(int id in Crewmates()){
            var a=Avatar(id);
            if(!a||!a.gameObject.activeSelf)continue;
            var at=a.Down?a.Pelvis:a.transform.position+Vector3.up*1.2f;
            float d=Vector3.Distance(cam.transform.position,at);
            if(d<best&&Vector3.Dot((at-cam.transform.position).normalized,cam.transform.forward)>.8f){best=d;friend=id;}
        }
        if(friend<0)return false;
        bool down=Avatar(friend).Down;
        action="friend";
        prompt=down?"Slap "+CrewName(friend)+" awake":(Doing(friend)==5?"Hit that hand   ":"High five ")+CrewName(friend);
        aimLabel=carrying<0?"G  Throw over your shoulder":null;target=friend;
        return true;
    }
    void FriendAction(bool lift){
        var a=Avatar(friend);
        if(!a)return;
        if(lift){if(carrying<0&&!piggyback.ContainsKey(friend)&&!piggyback.ContainsKey(ownId)){LetGo();Share(new Packet{op="lift",rot=friend});}return;}
        if(a.Down)Share(new Packet{op="slap",rot=friend,point=cam.transform.forward});
        else if(Doing(friend)==5&&Time.time>fiveAt)Five();
        else Gesture(5);
    }
    // One hand goes up and waits. The other one decides whether it was worth it.
    float fiveAt;
    void Five(){
        var a=Avatar(friend);fiveAt=Time.time+1;
        float fast=Max(walkVelocity.magnitude,a.Speed);
        Share(new Packet{op="five",rot=friend,point=(pos+a.transform.position)*.5f+Vector3.up*1.75f,angle=fast});
        if(fast<5)return;
        var way=Vector3.ProjectOnPlane(a.transform.position-pos,Vector3.up).normalized;
        Topple(ownId,-way*3.4f+Vector3.up*3,1.7f);Topple(friend,way*3.4f+Vector3.up*3,1.7f);
    }
    void Clap(Packet e){
        PlayAt("clap",e.point,1,.8f);PlayAt("slap",e.point,.8f,1.25f);Fx.Stars(e.point);Fx.Sparks(e.point,Vector3.up,18);
        Avatar(e.id)?.Nudge(Vector3.up,.8f);Avatar(e.rot)?.Nudge(Vector3.up,.8f);
        if(e.id!=ownId&&e.rot!=ownId)return;
        act=0;actUntil=0;shake=Max(shake,.55f);tip_.v+=60;Boost(12);PlayUi("success",.5f);
        Toast(e.angle>=5?"High five at full speed   /   Worth it":"High five   /   You both walk faster for a while");
    }
    void ThrowFriend(bool gently){
        if(carrying<0)return;
        var v=gently?cam.transform.forward*1.2f:cam.transform.forward*8.5f+Vector3.up*3.6f;
        Share(new Packet{op="drop",rot=carrying,point=v,angle=gently?.8f:2.4f});
    }
    void Gesture(int kind){
        act=act==kind?0:kind;actUntil=kind==1||kind==2?0:Time.time+(kind==5?3.2f:2.2f);
        if(act!=0)Share(new Packet{op="act",tool=act});
    }
    // Falling hurts pride only. A drop from a roof keeps you down longer.
    float fallSpeed;
    void Landing(){
        if(body.isGrounded){
            if(fallSpeed<-13.5f)Topple(ownId,walkVelocity*.8f+Vector3.up*1.5f,Clamp(-fallSpeed*.17f,2,5));
            else if(fallSpeed<-7)PlayAt("thud",pos,.35f);
            if(fallSpeed<-3){dip_.v+=fallSpeed*.16f;tip_.v-=fallSpeed*5;}
            fallSpeed=0;
        }else fallSpeed=Min(fallSpeed,vertical);
    }
}
