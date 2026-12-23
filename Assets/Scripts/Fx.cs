using System.Collections.Generic;
using UnityEngine;
using static Scenery;
using static UnityEngine.Mathf;

// One pooled system per effect. Callers pass world events and never create particles themselves,
// so a busy street has a fixed ceiling on particle count and no per-shot allocations.
public partial class Scenery {
    // Everything except loose limbs, which live on Ignore Raycast.
    public const int Solid=~(1<<Resident.Layer);
}
public static class Fx {
    sealed class Pool{public ParticleSystem system;public int cap;}
    static readonly Dictionary<string,Pool> pools=new();
    static Material soft,glow;
    static ParticleSystem Get(string name,int cap,bool bright,float gravity,float drag,bool grow){
        if(pools.TryGetValue(name,out var pool)&&pool.system)return pool.system;
        if(!soft){
            soft=new Material(Resources.Load<Shader>("Puff"));
            glow=new Material(soft);glow.SetFloat("_Glow",1);
        }
        var go=new GameObject("FX "+name);
        var p=go.AddComponent<ParticleSystem>();
        p.Stop();
        var main=p.main;
        main.maxParticles=cap;main.simulationSpace=ParticleSystemSimulationSpace.World;main.playOnAwake=false;
        main.loop=false;main.gravityModifier=gravity;
        var emission=p.emission;emission.enabled=false;
        var shape=p.shape;shape.enabled=false;
        if(drag>0){var limit=p.limitVelocityOverLifetime;limit.enabled=true;limit.drag=drag;limit.limit=100;limit.dampen=0;}
        var size=p.sizeOverLifetime;size.enabled=true;
        size.size=new ParticleSystem.MinMaxCurve(1,grow?new AnimationCurve(new Keyframe(0,.35f),new Keyframe(1,1)):new AnimationCurve(new Keyframe(0,1),new Keyframe(1,0)));
        if(grow){
            var tint=p.colorOverLifetime;tint.enabled=true;
            var g=new Gradient();
            g.SetKeys(new[]{new GradientColorKey(Color.white,0),new GradientColorKey(Color.white,1)},
                new[]{new GradientAlphaKey(1,0),new GradientAlphaKey(.7f,.5f),new GradientAlphaKey(0,1)});
            tint.color=g;
        }
        var r=go.GetComponent<ParticleSystemRenderer>();
        r.sharedMaterial=bright?glow:soft;
        r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;r.receiveShadows=false;
        p.Play();
        pools[name]=new Pool{system=p,cap=cap};
        return p;
    }
    static void Emit(ParticleSystem p,Vector3 at,Vector3 v,float size,float life,Color c){
        p.Emit(new ParticleSystem.EmitParams{position=at,velocity=v,startSize=size,startLifetime=life,startColor=c,rotation=Random.Range(0,360f)},1);
    }
    static Color Tint(string hex,float a){var c=C(hex);c.a=a;return c;}
    public static int Alive{get{int n=0;foreach(var p in pools.Values)if(p.system)n+=p.system.particleCount;return n;}}
    public static int Ceiling{get{int n=0;foreach(var p in pools.Values)n+=p.cap;return n;}}

    public static void Smoke(Vector3 at,float size=.1f,string col="dfe3e6"){
        var p=Get("smoke",220,false,-.035f,1.3f,true);
        for(int i=0;i<2;i++)Emit(p,at+Random.insideUnitSphere*.02f,Vector3.up*Random.Range(.16f,.34f)+Random.insideUnitSphere*.09f,size*Random.Range(.8f,1.7f),Random.Range(1.1f,2.1f),Tint(col,.42f));
    }
    // A long exhale in the direction the smoker is facing.
    public static void Exhale(Vector3 at,Vector3 dir,int kind){
        var p=Get("smoke",220,false,-.035f,1.3f,true);
        string col=kind==2?"cfe0c6":kind==1?"cfc7bd":"e3e6e8";
        for(int i=0;i<(kind==0?12:20);i++)
            Emit(p,at,dir*Random.Range(.5f,1.9f)+Random.insideUnitSphere*.22f+Vector3.up*.07f,Random.Range(.1f,.27f)*(kind==0?1:1.35f),Random.Range(1.3f,3.1f),Tint(col,.38f));
    }
    public static void Dust(Vector3 at,Vector3 drift,float amount,bool dirt){
        var p=Get("dust",180,false,-.01f,1.7f,true);
        Emit(p,at+Random.insideUnitSphere*.16f,drift*.25f+Vector3.up*Random.Range(.3f,.8f)+Random.insideUnitSphere*.4f,Random.Range(.35f,.95f)*amount,Random.Range(.6f,1.4f),Tint(dirt?"b8986c":"c9c6c0",dirt?.5f:.3f));
    }
    public static void Exhaust(Vector3 at,Vector3 dir,float load){
        var p=Get("smoke",220,false,-.035f,1.3f,true);
        Emit(p,at,dir*Random.Range(.5f,1.1f)+Vector3.up*.18f,Random.Range(.13f,.3f)*(1+load),Random.Range(.5f,1.1f),Tint("8d929b",.26f+.2f*load));
    }
    public static void Sparks(Vector3 at,Vector3 normal,int count=10){
        var p=Get("sparks",160,true,1.1f,0,false);
        for(int i=0;i<count;i++)Emit(p,at,(normal+Random.insideUnitSphere*.9f)*Random.Range(1.6f,5.2f),Random.Range(.03f,.085f),Random.Range(.25f,.6f),Tint(i%3==0?"fff1b8":"ffae3b",1));
    }
    // The little white pop of a phone.
    public static void Glint(Vector3 at,Vector3 dir){
        var p=Get("flash",40,true,0,0,false);
        for(int i=0;i<4;i++)Emit(p,at+dir*.04f*i,dir*1.2f,.3f-.05f*i,.09f,Tint("ffffff",1));
    }
    public static void Muzzle(Vector3 at,Vector3 dir,float size){
        var p=Get("flash",40,true,0,0,false);
        for(int i=0;i<5;i++)Emit(p,at+dir*(.06f*i*size),dir*2+Random.insideUnitSphere*.7f,Random.Range(.12f,.26f)*size,Random.Range(.045f,.09f),Tint(i%2==0?"fff3bd":"ffb53d",1));
        for(int i=0;i<4;i++)Smoke(at+dir*.1f,.15f*size,"c9ccd2");
    }
    public static void Tracer(Vector3 from,Vector3 to){
        var p=Get("flash",40,true,0,0,false);
        float len=Vector3.Distance(from,to);
        Emit(p,from+(to-from)*Min(.4f,3/Max(3,len)),(to-from).normalized*95,.06f,Min(.16f,len/95),Tint("ffe08a",1));
    }
    public static void Chips(Vector3 at,Vector3 normal,string col,int count=8){
        var p=Get("chips",200,false,1.3f,0,false);
        for(int i=0;i<count;i++)Emit(p,at,(normal*1.1f+Random.insideUnitSphere)*Random.Range(1,3.1f),Random.Range(.03f,.1f),Random.Range(.4f,.9f),Tint(col,1));
    }
    public static void Leaves(Vector3 at,int count=14){Chips(at,Vector3.up,"5f9a3e",count);}
    public static void Splash(Vector3 at,int count=16){
        var p=Get("chips",200,false,1.3f,0,false);
        for(int i=0;i<count;i++)Emit(p,at,Vector3.up*Random.Range(1.4f,3.4f)+Random.insideUnitSphere*.9f,Random.Range(.04f,.1f),Random.Range(.4f,.8f),Tint("a9dcef",.9f));
    }
    // A burst water main: a thick column that breaks up at the top, and rain around it.
    public static void Jet(Vector3 at,float force,int count){
        var p=Get("chips",420,false,1.3f,0,false);
        for(int i=0;i<count;i++)Emit(p,at+Random.insideUnitSphere*.1f,Vector3.up*Random.Range(6.5f,8.6f)*force+Random.insideUnitSphere*.8f,Random.Range(.13f,.3f),Random.Range(.9f,1.35f),Tint(i%3==0?"eef8fb":"9ed3e6",.95f));
        for(int i=0;i<count/2;i++)Emit(p,at+Vector3.up*(2.6f*force),new Vector3(Random.Range(-2.4f,2.4f),Random.Range(.4f,2),Random.Range(-2.4f,2.4f)),Random.Range(.05f,.12f),Random.Range(.7f,1.1f),Tint("c9e9f3",.9f));
    }
    // Bonk stars orbiting a dizzy head.
    public static void Stars(Vector3 at){
        var p=Get("sparks",160,true,1.1f,0,false);
        for(int i=0;i<6;i++)Emit(p,at+Random.insideUnitSphere*.2f,Vector3.up*Random.Range(1.2f,2.4f)+Random.insideUnitSphere*1.2f,Random.Range(.06f,.12f),Random.Range(.4f,.7f),Tint("ffd84a",1));
    }
}
