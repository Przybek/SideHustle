using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static Scenery;
using static TownState;
using static UnityEngine.Mathf;

// CORE owner. Animals of Millbrook Forest. The host moves them, guests draw what the host sends.
public sealed class BeastRig{public Transform t,head;public Transform[] legs;public float step;}
public partial class Scenery {
    public BeastRig BeastModel(int kind){
        var t=Group("Beast",Vector3.zero);var rig=new BeastRig{t=t,legs=new Transform[4]};
        void Leg(int i,float x,float y,float z,float r,string col,string hoof){
            var p=rig.legs[i]=Group("Leg",V(x,y,z),0,t);
            // The joint sits deep in the body and a haunch covers it, so no pose opens a gap.
            float side=Mathf.Sign(x),thick=r*2.1f;
            Oval(p,V(side*r*.15f,-y*.12f,0),V(thick*.8f,y*.27f,thick*1.15f),col);
            Limb(p,V(0,-y*.1f,0),V(0,-y*.56f,-.02f),r*1.5f,col,.72f);Limb(p,V(0,-y*.54f,-.02f),V(0,-y+.04f,0),r*1.04f,col,.8f);
            if(kind==Bear||kind==Rabbit){
                Oval(p,V(0,-y+r*.5f,r*.55f),V(r*1.12f,r*.55f,r*1.5f),col);
                if(kind==Bear)for(int c=-1;c<=1;c++){var claw=Cone(p,V(c*r*.55f,-y+r*.3f,r*1.85f),r*.16f,r*.6f,"d9cdb4",4,.1f);claw.localEulerAngles=V(105,0,0);}
            }else Limb(p,V(0,-y+.07f,0),V(0,-y+.005f,.014f),r*.92f,hoof,1.12f);
        }
        Transform Head(float y,float z){return rig.head=Group("Head",V(0,y,z),0,t);}
        void Eyes(Transform h,float x,float y,float z,float r){for(int s=-1;s<=1;s+=2){Oval(h,V(s*x,y,z),V(r,r,r*.7f),"f3efe4");Oval(h,V(s*x*1.08f,y,z+r*.55f),V(r*.5f,r*.6f,r*.35f),"17151c");}}
        if(kind==Rabbit){
            Oval(t,V(0,.14f,-.02f),V(.09f,.1f,.15f),"a08a72");Oval(t,V(0,.13f,-.18f),V(.045f,.045f,.04f),"efe8da");
            var h=Head(.24f,.12f);Oval(h,Vector3.zero,V(.065f,.065f,.08f),"a08a72");Eyes(h,.05f,.02f,.045f,.022f);Oval(h,V(0,-.01f,.08f),V(.016f,.012f,.012f),"d98f8a");
            for(int s=-1;s<=1;s+=2){var e=Oval(h,V(s*.03f,.13f,-.03f),V(.02f,.1f,.012f),"b59f86");e.localEulerAngles=V(-14,0,s*-9);}
            for(int i=0;i<4;i++)Leg(i,(i%2*2-1)*.05f,.13f,i<2?.08f:-.09f,.02f,"93806a","93806a");
        }else if(kind==Deer){
            Oval(t,V(0,.95f,-.02f),V(.19f,.21f,.46f),"9b7048");Oval(t,V(0,.86f,0),V(.15f,.15f,.38f),"cbb08a");Oval(t,V(0,1.04f,-.47f),V(.05f,.09f,.05f),"efe4cf");
            Limb(t,V(0,1.02f,.34f),V(0,1.42f,.56f),.11f,"9b7048",.72f);
            var h=Head(1.48f,.6f);Oval(h,V(0,0,.05f),V(.085f,.095f,.15f),"a77b52");Oval(h,V(0,-.03f,.18f),V(.05f,.05f,.07f),"6d4d34");Oval(h,V(0,-.015f,.245f),V(.025f,.02f,.015f),"1d1a1f");Eyes(h,.075f,.03f,.07f,.035f);
            for(int s=-1;s<=1;s+=2){
                var e=Oval(h,V(s*.13f,.07f,-.03f),V(.07f,.035f,.02f),"a77b52");e.localEulerAngles=V(0,s*20,s*18);
                Limb(h,V(s*.04f,.08f,0),V(s*.16f,.34f,-.08f),.018f,"d6c5a2",.8f);Limb(h,V(s*.16f,.34f,-.08f),V(s*.2f,.56f,.04f),.015f,"d6c5a2",.6f);
                Limb(h,V(s*.1f,.22f,-.05f),V(s*.13f,.36f,.1f),.013f,"d6c5a2",.6f);Limb(h,V(s*.17f,.38f,-.06f),V(s*.29f,.5f,-.06f),.013f,"d6c5a2",.6f);
            }
            for(int i=0;i<4;i++)Leg(i,(i%2*2-1)*.1f,.95f,i<2?.3f:-.33f,.036f,"8a6240","3a2b26");
        }else if(kind==Boar){
            Oval(t,V(0,.55f,-.04f),V(.25f,.27f,.52f),"5a4a42");Oval(t,V(0,.62f,.2f),V(.23f,.25f,.3f),"4c3e37");
            for(int i=0;i<7;i++)Cone(t,V(0,.79f-.012f*i*i*.3f,.36f-i*.12f),.035f,.12f,"2f2722",5,.1f);
            Limb(t,V(0,.6f,-.52f),V(.05f,.44f,-.62f),.014f,"4c3e37",.6f);
            var h=Head(.52f,.52f);Oval(h,V(0,.02f,.05f),V(.16f,.17f,.2f),"4c3e37");Limb(h,V(0,-.02f,.14f),V(0,-.06f,.34f),.095f,"5a4a42",.75f);Oval(h,V(0,-.06f,.35f),V(.07f,.06f,.02f),"8f6f66");Eyes(h,.1f,.08f,.17f,.034f);
            for(int s=-1;s<=1;s+=2){Limb(h,V(s*.07f,-.09f,.27f),V(s*.12f,.02f,.33f),.018f,"efe4cf",.3f);var e=Cone(h,V(s*.11f,.12f,0),.05f,.12f,"4c3e37",5,.1f);e.localEulerAngles=V(-20,0,s*-24);}
            for(int i=0;i<4;i++)Leg(i,(i%2*2-1)*.14f,.54f,i<2?.24f:-.32f,.05f,"3f332d","1d1a1f");
        }else{
            Oval(t,V(0,.72f,-.12f),V(.4f,.4f,.66f),"3d3029");Oval(t,V(0,.86f,.2f),V(.36f,.36f,.42f),"44362e");Oval(t,V(0,.72f,-.78f),V(.07f,.07f,.05f),"3d3029");
            var h=Head(.92f,.62f);Oval(h,V(0,.02f,.05f),V(.24f,.22f,.24f),"44362e");Oval(h,V(0,-.05f,.27f),V(.115f,.1f,.14f),"a07f5e");Oval(h,V(0,0,.4f),V(.045f,.035f,.025f),"17151c");Eyes(h,.12f,.08f,.23f,.045f);
            Box(h,0,-.12f,.3f,.1f,.015f,.12f,"6d2f2f");
            for(int s=-1;s<=1;s+=2){Oval(h,V(s*.18f,.2f,-.02f),V(.075f,.075f,.035f),"3d3029");Oval(h,V(s*.18f,.2f,.015f),V(.042f,.042f,.015f),"a07f5e");}
            for(int i=0;i<4;i++)Leg(i,(i%2*2-1)*.22f,.72f,i<2?.3f:-.46f,.105f,"352a24","1d1a1f");
        }
        return rig;
    }
}

public partial class Harbor {
    sealed class Beast{
        public int id,kind,hp,mood,prey=-1;         // mood 0 grazing, 1 wary, 2 running away, 3 charging, 4 backing off
        public Vector3 at,home,goal;public float yaw,pace,until,hurtAt=-9,callAt;public BeastRig rig;public bool seen;
    }
    readonly List<Beast> beasts=new();
    static readonly float[] BeastHeight={.16f,.95f,.55f,.8f},BeastRun={8.8f,10.4f,7.2f,7.5f};
    static readonly int[] BeastHp={1,3,4,9};
    static readonly string[] BeastCall={"rabbit","deer","boar","bear"};
    float beastAt;int beastSerial;bool bearOut;
    static bool Wild(Vector3 p)=>p.z<-228||Dens.Any(d=>(d-new Vector3(p.x,0,p.z)).sqrMagnitude<110*110);
    IEnumerable<(int id,Vector3 at)> Players(){
        yield return (ownId,pos);
        foreach(var p in peers)if(p.ready)yield return (p.id,p.player);
    }
    // First clear direction around the wanted one. Trees and walls are the only obstacles that matter.
    Vector3 Steer(Vector3 from,Vector3 want,float reach){
        want.y=0;want=want.normalized;
        foreach(float a in new[]{0f,32,-32,64,-64,105,-105,160}){
            var d=Quaternion.Euler(0,a,0)*want;
            var next=from+d*reach;
            if(!Region.Inside(next,4)||Region.Void(next.x,next.z))continue;
            if(!Physics.Raycast(from+Vector3.up*.75f,d,reach,Solid,QueryTriggerInteraction.Ignore))return d;
        }
        return -want;
    }
    void Startle(Vector3 at,float radius){
        foreach(var b in beasts)if((b.at-at).sqrMagnitude<radius*radius&&b.mood<2&&b.kind!=Bear){b.mood=2;b.until=Time.time+7;b.goal=at;}
    }
    void Breed(){
        if(Time.time<beastAt)return;
        beastAt=Time.time+2.2f;
        beasts.RemoveAll(b=>{
            bool far=Players().All(p=>(p.at-b.at).sqrMagnitude>210*210);
            if(far)Destroy(b.rig.t.gameObject);return far;
        });
        if(state.Happening==Trouble.Bear&&!bearOut){bearOut=true;Hatch(Bear,state.troubleAt+V(4,0,3));}
        if(state.Happening!=Trouble.Bear)bearOut=false;
        if(beasts.Count>=7)return;
        for(int i=0;i<Dens.Length;i++){
            float near=Players().Min(p=>Vector3.Distance(p.at,Dens[i]));
            if(near>170||near<34||beasts.Count(b=>(b.home-Dens[i]).sqrMagnitude<4)>=2)continue;
            // Big animals keep to the far dens and come out more after dark.
            float roll=Random.value-(state.Night?.1f:0);
            Hatch(roll<.09f?Bear:roll<.3f?Boar:roll<.62f?Deer:Rabbit,Dens[i]);return;
        }
    }
    Beast Hatch(int kind,Vector3 home){
        var spot=Region.OnLand(home+Quaternion.Euler(0,Random.Range(0,360f),0)*Vector3.forward*Random.Range(3,12f));
        var b=new Beast{id=++beastSerial,kind=kind,hp=BeastHp[kind-Rabbit],at=spot,home=new Vector3(home.x,0,home.z),yaw=Random.Range(0,360f),rig=city.BeastModel(kind),callAt=Time.time+Random.Range(5,20f)};
        b.goal=spot;b.rig.t.SetPositionAndRotation(spot,Quaternion.Euler(0,b.yaw,0));beasts.Add(b);return b;
    }
    void BeastTick(float dt){
        if(!client){Breed();foreach(var b in beasts.ToArray())Mind(b,dt);}
        foreach(var b in beasts){
            var t=b.rig.t;
            if(client){t.position=Vector3.Lerp(t.position,b.at,1-Exp(-dt*14));t.rotation=Quaternion.Slerp(t.rotation,Quaternion.Euler(0,b.yaw,0),1-Exp(-dt*12));}
            else t.SetPositionAndRotation(b.at,Quaternion.Slerp(t.rotation,Quaternion.Euler(0,b.yaw,0),1-Exp(-dt*9)));
            b.rig.step+=b.pace*dt*(b.kind==Rabbit?6:b.kind==Deer?2.3f:2.9f);
            float swing=Clamp(b.pace*9,0,38);
            for(int i=0;i<4;i++)b.rig.legs[i].localRotation=Quaternion.Euler(swing*Sin(b.rig.step+(i==0||i==3?0:PI)),0,0);
            // Heads bob, a galloping body rocks, a grazing one reaches down.
            b.rig.head.localRotation=Quaternion.Euler(b.pace<.2f&&b.mood==0?34+8*Sin(Time.time*2+b.id):-6+7*Sin(b.rig.step*2),0,b.mood==3?6*Sin(Time.time*17):0);
            if(b.pace>3)t.position+=Vector3.up*Abs(Sin(b.rig.step))*(b.kind==Rabbit?.24f:.12f);
        }
    }
    void Mind(Beast b,float dt){
        int k=b.kind-Rabbit;
        var near=Players().OrderBy(p=>(p.at-b.at).sqrMagnitude).First();
        float gap=Vector3.Distance(near.at,b.at);
        bool prone=near.id==ownId?selfDown:peers.Find(p=>p.id==near.id)?.down??false;
        bool angry=b.kind==Boar||b.kind==Bear;
        float notice=b.kind==Rabbit?9:b.kind==Deer?17:b.kind==Boar?9:13;
        if(Time.time>b.callAt){b.callAt=Time.time+Random.Range(9,26f);if(gap<60)Share(new Packet{op="sound",text=BeastCall[k],point=b.at,angle=.5f});}
        float want=0;
        switch(b.mood){
            case 0:
                if(gap<notice&&!Seated(near.id)){
                    b.mood=angry?1:2;b.until=Time.time+(angry?1.3f:6);b.goal=near.at;
                    if(angry)Share(new Packet{op="sound",text=BeastCall[k],point=b.at,angle=1});
                    break;
                }
                if((b.goal-b.at).sqrMagnitude<1.2f){if(Time.time>b.until){b.until=Time.time+Random.Range(3,9f);b.goal=b.home+Quaternion.Euler(0,Random.Range(0,360f),0)*Vector3.forward*Random.Range(2,16f);b.goal.y=b.at.y;}}
                else if(Time.time>b.until-4)want=1.1f;
                break;
            case 1:                                     // a clear warning before the charge
                b.yaw=Quaternion.LookRotation(Vector3.ProjectOnPlane(near.at-b.at,Vector3.up)+Vector3.forward*.001f).eulerAngles.y;
                if(gap>notice*1.7f)b.mood=0;
                else if(Time.time>b.until){b.mood=3;b.until=Time.time+13;b.prey=near.id;}
                break;
            case 2:
                want=BeastRun[k];
                if(Time.time>b.until&&gap>34)b.mood=0;
                break;
            case 3:
                want=BeastRun[k];b.goal=near.at;
                // Playing dead works. So does a car door.
                if(prone||Seated(near.id)||Time.time>b.until||gap>46){b.mood=4;b.until=Time.time+5;break;}
                if(gap<1.75f&&Time.time-b.hurtAt>1){
                    b.hurtAt=Time.time;
                    var push=Vector3.ProjectOnPlane(near.at-b.at,Vector3.up).normalized;
                    Share(new Packet{op="sound",text=BeastCall[k],point=b.at,angle=1});
                    Strike(near.id,push*(b.kind==Bear?11:8.5f)+Vector3.up*(b.kind==Bear?5:3.6f),b.kind==Bear?4:2.8f,1);
                    b.mood=4;b.until=Time.time+5;
                }
                break;
            case 4:want=2.1f;b.goal=near.at;if(Time.time>b.until)b.mood=0;break;
        }
        b.pace=MoveTowards(b.pace,want,dt*(want>b.pace?16:22));
        if(b.pace<.05f)return;
        var way=b.mood==2||b.mood==4?b.at-b.goal:b.goal-b.at;
        if(b.mood==2)way=Quaternion.Euler(0,24*Sin(Time.time*1.9f+b.id),0)*way;
        if(way.sqrMagnitude<.01f)return;
        var dir=Steer(b.at,way,b.pace>4?3.2f:1.6f);
        b.yaw=Quaternion.LookRotation(dir).eulerAngles.y;
        b.at+=dir*b.pace*dt;b.at.y=Region.Ground(b.at.x,b.at.z);
    }
    // Host. Damage arrives as code*100+points so guests hunt with the same rules.
    string Wound(int packed,Vector3 push){
        int code=packed/100,points=packed%100;
        var b=beasts.Find(q=>900+q.id%100==code);
        if(b==null)return "";
        b.hp-=points;Share(new Packet{op="sound",text="hit",point=b.at,angle=.9f});
        if(b.hp>0){
            bool angry=b.kind==Boar||b.kind==Bear;
            b.mood=angry?3:2;b.until=Time.time+(angry?12:8);if(!angry)b.goal=b.at-push;
            Share(new Packet{op="sound",text=BeastCall[b.kind-Rabbit],point=b.at,angle=1});
            return "";
        }
        beasts.Remove(b);Destroy(b.rig.t.gameObject);
        var h=state.SpawnHeavy(b.kind,b.at+Vector3.up*.1f,b.yaw);
        h.hp=points>=5?72:points>=3?88:100;
        Free(h,b.at+Vector3.up*.35f,Quaternion.Euler(0,b.yaw,0),Vector3.ClampMagnitude(push,6)*.6f+Vector3.up*1.5f);
        if(b.kind==Bear&&state.Happening==Trouble.Bear&&(b.home-new Vector3(state.troubleAt.x,0,state.troubleAt.z)).sqrMagnitude<900){
            state.Reward400();return "Sold   /   +$400 from the ranger. The bear is yours to keep";
        }
        return Heavies[b.kind].name+" down   /   Drag it to the truck. Silas buys game at his cabin";
    }

    // ---------- one compact packet for everything the host moves ----------
    void WriteMob(){
        if(!peers.Any(p=>p.ready)){mobPacket=null;return;}
        var f=new List<float>();
        f.Add(officers.Count(o=>o.actor));
        for(int i=0;i<officers.Length;i++){var o=officers[i];if(o.actor){var p=o.actor.transform.position;f.AddRange(new[]{i,p.x,p.y,p.z,o.actor.transform.eulerAngles.y,(float)o.mood});}}
        f.Add(beasts.Count);
        foreach(var b in beasts)f.AddRange(new[]{b.id,b.kind,b.at.x,b.at.y,b.at.z,b.yaw,b.pace,b.mood});
        var moving=loads.Where(l=>l.Value.free).ToArray();f.Add(moving.Length);
        foreach(var l in moving){var p=l.Value.t.position;var q=l.Value.t.rotation;f.AddRange(new[]{l.Key,p.x,p.y,p.z,q.x,q.y,q.z,q.w});}
        mobPacket=new Packet{kind="mob",mob=f.ToArray(),hour=state.awake};
    }
    void ReadMob(Packet m){
        var f=m.mob;int i=0;
        float Next()=>i<f.Length?f[i++]:0;
        state.awake=m.hour;
        int n=Min(2,(int)Next());var on=new bool[officers.Length];
        for(int k=0;k<n;k++){
            int id=Clamp((int)Next(),0,officers.Length-1);on[id]=true;var at=V(Next(),Next(),Next());float face=Next();int mood=(int)Next();
            var o=officers[id];
            if(!o.actor)o.actor=city.Officer(at,face,id);
            o.mood=mood;o.at=at;o.yaw=face;
        }
        for(int k=0;k<officers.Length;k++)if(!on[k]&&officers[k].actor){Destroy(officers[k].actor.gameObject);officers[k].actor=null;}
        foreach(var b in beasts)b.seen=false;
        n=Min(16,(int)Next());
        for(int k=0;k<n;k++){
            int id=(int)Next(),kind=(int)Next();var at=V(Next(),Next(),Next());float face=Next(),pace=Next();int mood=(int)Next();
            if(kind<Rabbit||kind>Bear)continue;
            var b=beasts.Find(q=>q.id==id);
            if(b==null){b=new Beast{id=id,kind=kind,rig=city.BeastModel(kind)};b.rig.t.position=at;beasts.Add(b);}
            b.at=at;b.yaw=face;b.pace=pace;b.mood=mood;b.seen=true;
        }
        beasts.RemoveAll(b=>{if(b.seen)return false;Destroy(b.rig.t.gameObject);return true;});
        n=Min(40,(int)Next());
        for(int k=0;k<n;k++){
            int id=(int)Next();var at=V(Next(),Next(),Next());var q=new Quaternion(Next(),Next(),Next(),Next());
            if(loads.TryGetValue(id,out var l)&&!l.held&&!l.t.parent){l.goal=at;l.turn=q;l.streamed=true;}
        }
    }
}
