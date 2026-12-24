using System;
using System.Collections.Generic;

// Every one-shot in the game. A recipe builds one variant, v picks the seed and small differences.
// reach is how far away the sound can be heard in metres, gain its default volume.
public sealed class Recipe {
    public int count;public float reach,gain;public Func<int,Wave> make;
}
public static partial class SynthBank {
    static float Sin(float x)=>MathF.Sin(x);
    static float Exp(float x)=>MathF.Exp(x);
    static float Clamp(float x)=>x<0?0:x>1?1:x;
    static float Bump(float u,float at,float w)=>Exp(-(u-at)*(u-at)/(2*w*w));
    static float Arch(float u)=>Sin(MathF.PI*Clamp(u));
    static float Midi(float n)=>440*MathF.Pow(2,(n-69)/12f);

    public static readonly Dictionary<string,Recipe> All=new Dictionary<string,Recipe>();
    static void Add(string name,int count,float reach,float gain,Func<int,Wave> make)=>All[name]=new Recipe{count=count,reach=reach,gain=gain,make=make};
    static int Seed(string name,int v){int h=v*7919+17;foreach(char c in name)h=h*31+c;return h;}
    public static Wave Make(string name,int v)=>All[name].make(v);

    static SynthBank(){
        Steps();Goods();Interface();Street();Bodies();Weapons();Vehicles();Animals();Outdoors();Speech();Fun();
    }
    static partial void Fun();                      // SynthFun.cs

    // ---------- footsteps ----------
    // Heel, then toe. The gap and the balance differ per variant so a walk never sounds like a metronome.
    static void Steps(){
        Add("step_stone",5,17,.55f,v=>{
            var w=new Wave(.26f,Seed("stone",v));float gap=.062f+w.r.R(0,.026f);
            w.Glide(0,.075f,128,72,.42f,5,.003f).Hiss(0,.0016f,.05f,170,1250,.30f).Hiss(.001f,.0008f,.018f,1500,4200,.10f);
            w.Struck(.0008f,.12f,1500,410+v*17,.028f,1,930,.018f,.5f,1660,.012f,.35f);
            w.Hiss(gap,.004f,.055f,320,2100,.15f).Hiss(gap+.004f,.008f,.075f,2200,6800,.042f);
            w.Grains(.006f,.13f,16,1800,7000,.002f,.006f,.05f);
            return w.Low(300f,0.42f).Room(.35f).Finish(.12f);
        });
        Add("step_grass",5,13,.5f,v=>{
            var w=new Wave(.34f,Seed("grass",v));float gap=.075f+w.r.R(0,.03f);
            w.Glide(0,.085f,96,58,.34f,5,.006f).Hiss(0,.006f,.07f,110,620,.24f);
            w.Swell(.004f,.13f,.24f,1300,5200,.085f,1000,3800).Swell(gap,.16f,.3f,1700,7200,.075f,1200,4600);
            w.Grains(.004f,.22f,70,1700,7600,.002f,.007f,.11f,.3f,2.6f);
            return w.Finish(.095f);
        });
        Add("step_gravel",5,20,.55f,v=>{
            var w=new Wave(.36f,Seed("gravel",v));float gap=.085f+w.r.R(0,.03f);
            w.Glide(0,.07f,120,66,.3f,5,.004f).Hiss(0,.003f,.05f,200,1100,.2f);
            w.Grains(0,.13f,85,900,5200,.0025f,.011f,.42f,.12f,2);
            w.Grains(gap,.18f,110,1100,6500,.002f,.009f,.34f,.25f,2.4f);
            w.Grains(.1f,.24f,16,1600,5200,.004f,.014f,.16f,.1f,2);
            return w.Finish(.115f);
        });
        Add("step_wood",5,19,.55f,v=>{
            var w=new Wave(.34f,Seed("wood",v));float gap=.07f+w.r.R(0,.025f),k=1+.05f*(v-2);
            w.Struck(0,.5f,2200,96*k,.09f,.4f,172*k,.09f,.75f,268*k,.075f,1,431*k,.055f,.95f,702*k,.036f,.75f,1180*k,.022f,.55f,2050*k,.013f,.35f);
            w.Hiss(0,.001f,.022f,800,4200,.24f).Glide(0,.05f,110,78,.14f,4,.003f);
            w.Struck(gap,.2f,1800,118*k,.07f,.4f,205*k,.06f,.8f,372*k,.05f,1,640*k,.03f,.8f,1310*k,.016f,.5f).Hiss(gap,.003f,.035f,900,4200,.055f);
            return w.Low(330f,0.26f).Room(.3f).Finish(.12f);
        });
        Add("step_metal",4,24,.5f,v=>{
            var w=new Wave(.55f,Seed("metal",v));float gap=.07f+w.r.R(0,.02f),k=1+.04f*(v-1.5f);
            w.Struck(0,.3f,3600,143*k,.12f,.6f,331*k,.2f,.8f,547*k,.24f,1,893*k,.2f,.9f,1420*k,.15f,.8f,2310*k,.09f,.6f,3340*k,.06f,.4f);
            w.Hiss(0,.001f,.03f,500,3200,.14f).Struck(gap,.13f,1400,372*k,.2f,1,910*k,.17f,.7f,1710*k,.1f,.4f);
            return w.Low(520f,0.30f).Room(.25f).Finish(.11f);
        });
        Add("jump",3,14,.55f,v=>{
            var w=new Wave(.3f,Seed("jump",v));
            w.Swell(0,.16f,.35f,300,2300,.15f,500,3400).Hiss(.02f,.004f,.05f,400,2600,.13f).Glide(.018f,.05f,120,84,.2f,4,.004f);
            w.Throat(.03f,.13f,u=>138+v*9-26*u,u=>Arch(u)*Exp(-2*u),"A0",.05f,1,.35f,.02f,900);
            return w.Finish(.075f);
        });
        Add("land",3,20,.7f,v=>{
            var w=new Wave(.36f,Seed("land",v));
            w.Glide(0,.13f,142,54,.7f,5,.002f).Hiss(0,.0015f,.07f,130,900,.4f).Hiss(.022f+.007f*v,.002f,.05f,240,1700,.2f);
            w.Grains(.004f,.14f,22,1500,6000,.002f,.006f,.08f).Swell(.02f,.18f,.2f,700,3000,.05f);
            return w.Low(320f,0.40f).Room(.35f).Finish(.17f);
        });
    }

    // ---------- things you handle ----------
    static void Goods(){
        Add("pick",4,12,.6f,v=>{
            // Fingers closing on a case, then the weight leaving the ground.
            var w=new Wave(.3f,Seed("pick",v));
            w.Hiss(0,.002f,.03f,500,3000,.14f).Struck(.001f,.2f,900,240+v*22,.05f,1,520+v*31,.032f,.5f);
            w.Swell(.03f,.17f,.35f,500,2700,.1f,800,3900).Grains(.03f,.15f,12,1400,5200,.002f,.006f,.06f);
            return w.Finish(.08f);
        });
        Add("put_wood",4,18,.7f,v=>{
            var w=new Wave(.42f,Seed("putwood",v));float k=1+.06f*(v-1.5f),b=.034f+.008f*v;
            w.Struck(0,.6f,2400,118*k,.1f,.4f,214*k,.1f,.8f,329*k,.085f,1,516*k,.062f,1,840*k,.04f,.85f,1330*k,.026f,.6f,2240*k,.015f,.4f);
            w.Hiss(0,.0008f,.016f,900,4600,.24f).Struck(b,.24f,1900,131*k,.07f,.4f,248*k,.07f,.8f,560*k,.045f,1,1090*k,.024f,.7f);
            return w.Low(420f,0.30f).Room(.3f).Finish(.15f);
        });
        Add("put_metal",4,22,.65f,v=>{
            var w=new Wave(.7f,Seed("putmetal",v));float k=1+.05f*(v-1.5f),b=.045f+.01f*v;
            w.Struck(0,.42f,3400,211*k,.1f,.5f,463*k,.2f,.7f,797*k,.26f,1,1310*k,.25f,1,2140*k,.2f,.9f,3270*k,.14f,.7f,4900*k,.08f,.45f);
            w.Hiss(0,.0008f,.018f,900,5200,.16f).Glide(0,.05f,150,92,.3f,4);
            w.Struck(b,.12f,2200,480*k,.18f,1,1340*k,.16f,.7f,2230*k,.12f,.5f).Grains(b,.12f,8,2000,6000,.004f,.02f,.06f);
            return w.Low(1100f,0.20f).Room(.22f).Finish(.13f);
        });
        Add("put_plastic",4,16,.7f,v=>{
            var w=new Wave(.32f,Seed("putplastic",v));float k=1+.07f*(v-1.5f),b=.03f+.009f*v;
            w.Struck(0,.5f,1900,192*k,.04f,.45f,391*k,.042f,.8f,688*k,.034f,1,1090*k,.024f,.95f,1870*k,.016f,.8f,2900*k,.01f,.5f);
            w.Hiss(0,.0008f,.016f,700,3600,.17f).Struck(b,.22f,1200,260*k,.045f,1,720*k,.03f,.7f).Hiss(b,.001f,.014f,900,3800,.06f);
            return w.Low(620f,0.24f).Room(.25f).Finish(.12f);
        });
        Add("put_glass",4,18,.6f,v=>{
            var w=new Wave(.6f,Seed("putglass",v));float k=1+.05f*(v-1.5f);
            w.Struck(0,.2f,1100,176*k,.07f,1,348*k,.055f,.8f,690*k,.04f,.5f).Hiss(0,.0008f,.014f,900,4600,.1f);
            w.Struck(.0012f,.12f,5200,1730*k,.2f,1,2890*k,.17f,.7f,4310*k,.12f,.5f,6120*k,.07f,.3f);
            w.Struck(.038f+.01f*v,.05f,5200,1790*k,.13f,1,3010*k,.1f,.7f);
            return w.Low(900f,0.30f).Room(.2f).Finish(.1f);
        });
        Add("throw",3,16,.6f,v=>{
            var w=new Wave(.34f,Seed("throw",v));
            w.Swell(0,.26f,.42f,260,1400,.3f,520,2600,.9f).Swell(.05f,.17f,.4f,1800,5200,.05f,2400,6800);
            w.Throat(.02f,.14f,u=>150+v*8-30*u,u=>Arch(u),"A0",.05f,1,.4f,.02f,900);
            return w.Finish(.095f);
        });
        Add("whoosh",3,18,.6f,v=>{
            var w=new Wave(.36f,Seed("whoosh",v));
            w.Swell(0,.3f,.5f,330,1300,.3f,680+60*v,3200,1.2f).Swell(.06f,.2f,.5f,1600,4600,.06f,2600,7600);
            return w.Finish(.1f);
        });
        Add("drag",3,20,.55f,v=>{
            var w=new Wave(.62f,Seed("drag",v));float a=w.r.R(0,6),b=w.r.R(19,26);
            w.Swell(0,.6f,.3f,120,820,.4f).Swell(.02f,.56f,.35f,900,3400,.11f).Grains(0,.55f,46,500,3200,.004f,.014f,.16f,.4f,2);
            w.Shape(t=>.62f+.38f*Sin(t*b*6.28f+a)*Sin(t*7.3f*6.28f));
            return w.Finish(.1f);
        });
        Add("heave",3,20,.7f,v=>{
            // One combined effort, then a load dropping on boards.
            var w=new Wave(.8f,Seed("heave",v));
            w.Throat(0,.34f,u=>112+9*v+34*Arch(u),u=>Arch(u)*(.6f+.4f*u),"0Ao",.3f,1.02f,.2f,.04f,1300);
            w.Swell(.2f,.2f,.5f,300,1900,.12f);
            w.Glide(.42f,.17f,120,48,.8f,5).Struck(.42f,.45f,1700,92,.14f,.5f,163,.13f,.9f,271,.1f,1,467,.07f,.8f,860,.04f,.5f).Hiss(.42f,.0015f,.05f,200,2000,.25f);
            w.Grains(.44f,.2f,14,900,4200,.004f,.02f,.1f);
            return w.Low(300f,0.45f).Room(.3f).Finish(.17f);
        });
        Add("strap",3,18,.55f,v=>{
            // Ratchet: a run of pawl clicks that tightens, then webbing creaking under load.
            var w=new Wave(.78f,Seed("strap",v));float t=0,gap=.07f;
            for(int i=0;i<8;i++){
                float k=1+.02f*i;
                w.Struck(t,.3f,3600,960*k,.03f,.7f,1890*k,.036f,1,3120*k,.026f,.7f).Hiss(t,.0006f,.01f,1500,6000,.12f);
                t+=gap;gap*=.93f;
            }
            w.Grains(.42f,.32f,30,320,1100,.004f,.012f,.14f,.5f,1.6f);
            return w.Room(.2f).Finish(.09f);
        });
        Add("zip",3,10,.5f,v=>{
            var w=new Wave(.42f,Seed("zip",v));float t=.01f,gap=.0082f;
            while(t<.33f){float u=t/.33f;w.Struck(t,.22f*(.5f+.5f*Arch(u)),5000,1500+1300*u,.006f,1,3100+1500*u,.005f,.7f);t+=gap*w.r.R(.93f,1.07f);gap*=.993f;}
            w.Swell(0,.36f,.6f,1800,5600,.05f,2500,7600).Struck(.345f,.2f,3500,1250,.02f,1,2600,.016f,.6f);
            return w.Finish(.07f);
        });
        Add("paper",4,10,.55f,v=>{
            var w=new Wave(.36f,Seed("paper",v));
            w.Swell(0,.13f,.3f,1700,6800,.09f).Swell(.1f+.02f*v,.18f,.4f,2100,8200,.08f,1500,6000);
            w.Grains(0,.3f,60,1900,8200,.0012f,.004f,.26f,.35f,2.4f);
            return w.Finish(.07f);
        });
        Add("coin",4,14,.55f,v=>{
            var w=new Wave(.75f,Seed("coin",v));float t=0;int n=3+v%2;
            for(int i=0;i<n;i++){
                float f=w.r.R(3300,4700),a=1-.17f*i;
                w.Struck(t,.24f*a,9000,f,.16f,1,f*1.47f,.13f,.7f,f*2.09f,.09f,.5f,f*.62f,.05f,.35f).Hiss(t,.0004f,.006f,3000,9000,.08f*a);
                t+=w.r.R(.045f,.1f);
            }
            return w.Room(.12f).Finish(.07f);
        });
        Add("cash",3,20,.75f,v=>{
            // Drawer latch, soft bell, coins settling in the tray.
            var w=new Wave(1.15f,Seed("cash",v));
            w.Glide(0,.05f,170,95,.35f,4).Struck(0,.3f,1400,310,.05f,1,720,.04f,.8f,1480,.03f,.5f).Hiss(0,.001f,.03f,700,3600,.16f);
            w.Struck(.055f,.15f,5200,1568+14*v,.75f,1,3140+20*v,.55f,.55f,4230,.4f,.3f,5480,.26f,.16f);
            w.Swell(.05f,.14f,.3f,300,1500,.08f);
            for(int i=0;i<5;i++){float f=w.r.R(3400,5200);w.Struck(.17f+i*.052f+w.r.R(0,.022f),.085f*(1-.13f*i),9000,f,.12f,1,f*1.5f,.09f,.6f);}
            return w.Room(.18f).Finish(.115f);
        });
        Add("snip",3,10,.6f,v=>{
            var w=new Wave(.24f,Seed("snip",v));
            w.Swell(0,.07f,.7f,2600,7600,.13f,3600,9000).Struck(.066f,.3f,5200,2350,.035f,1,3820,.045f,.8f,5700,.03f,.5f).Hiss(.066f,.0005f,.02f,2200,7600,.16f);
            w.Grains(.075f,.09f,14,1400,5000,.002f,.006f,.12f);
            return w.Finish(.075f);
        });
        Add("seed",3,9,.6f,v=>{
            // Two pats on soft soil.
            var w=new Wave(.42f,Seed("seed",v));
            w.Grains(0,.12f,20,1300,4600,.002f,.007f,.16f);
            for(int i=0;i<2;i++){float t=.12f+.13f*i;w.Glide(t,.06f,130,74,.4f,5,.004f).Hiss(t,.003f,.05f,180,1100,.26f).Grains(t,.07f,16,900,3600,.002f,.007f,.13f);}
            return w.Low(320f,0.50f).Finish(.085f);
        });
        Add("water",3,14,.65f,v=>{
            // Pouring: a hiss of thin stream with bubbles rising in pitch as the soil fills.
            var w=new Wave(1.25f,Seed("water",v));
            w.Swell(0,1.2f,.2f,900,5200,.1f,1200,4200);
            for(int i=0;i<44;i++){float t=.05f+1.05f*w.r.U(),f=w.r.Log(420,1500)*(1+.35f*t);w.Glide(t,.045f+.03f*w.r.U(),f,f*1.34f,.13f*w.r.R(.3f,1),3,.003f);}
            return w.Room(.2f).Finish(.08f);
        });
        Add("splash",3,34,.8f,v=>{
            var w=new Wave(1.1f,Seed("splash",v));
            w.Glide(0,.13f,150,52,.6f,5).Hiss(0,.004f,.34f,240,3300,.5f,500,2300).Swell(.05f,.7f,.12f,1300,6500,.16f,900,3400);
            for(int i=0;i<34;i++){float t=.08f+.85f*w.r.U()*w.r.U(),f=w.r.Log(380,1900);w.Glide(t,.05f,f,f*1.4f,.13f*(1-t*.7f),3,.002f);}
            return w.Low(300f,0.60f).Room(.25f).Finish(.17f);
        });
        Add("wrench",3,22,.65f,v=>{
            var w=new Wave(.72f,Seed("wrench",v));float t=0;
            for(int i=0;i<4;i++){w.Struck(t,.26f,3200,1040,.03f,1,1980,.03f,.8f,3260,.02f,.5f).Hiss(t,.0006f,.01f,1300,5200,.12f);t+=.05f;}
            w.Struck(.3f,.42f,2300,392+12*v,.24f,.8f,871,.3f,1,1549,.26f,.7f,2466,.18f,.45f,3710,.1f,.3f).Hiss(.3f,.0008f,.022f,900,4800,.2f);
            w.Struck(.46f,.16f,2600,905,.16f,1,1610,.14f,.7f);
            return w.Low(900f,0.40f).Room(.25f).Finish(.12f);
        });
        Add("door",3,24,.65f,v=>{
            // Latch, a short hinge complaint, then the leaf meeting its frame.
            var w=new Wave(.85f,Seed("door",v));
            w.Struck(0,.22f,2400,620,.03f,1,1410,.03f,.8f,2580,.02f,.5f).Hiss(0,.0008f,.014f,900,4200,.12f);
            float ph=0;var r=new Rnd(77+v);float f=310+30*v;int a=(int)(.09f*w.sr),n=(int)(.27f*w.sr);
            for(int i=0;i<n;i++){float u=i/(float)n;if(i%90==0)f+=r.R(-16,18);ph+=f/w.sr;ph-=MathF.Floor(ph);w.d[a+i]+=.045f*Arch(u)*(ph*2-1);}
            w.Lp(3200);
            w.Struck(.46f,.6f,1900,88,.12f,.6f,157,.12f,.9f,262,.1f,1,455,.07f,.9f,790,.04f,.6f,1420,.02f,.4f).Hiss(.46f,.0012f,.03f,300,3200,.3f).Struck(.482f,.12f,2400,1270,.03f,1,2310,.02f,.6f);
            return w.Low(420f,0.20f).Room(.4f).Finish(.13f);
        });
        Add("cardoor",3,30,.75f,v=>{
            // Handle clack, sheet metal, rubber seal, latch.
            var w=new Wave(.62f,Seed("cardoor",v));
            w.Struck(0,.2f,2600,840,.026f,1,1720,.03f,.8f,2940,.02f,.5f).Hiss(0,.0007f,.012f,1000,4200,.1f);
            w.Glide(.19f,.16f,136,56,.95f,5).Struck(.19f,.42f,1500,124,.12f,.7f,233,.14f,.9f,398,.12f,.9f,771,.08f,.7f,1340,.04f,.4f).Hiss(.19f,.0015f,.05f,160,1900,.34f);
            w.Struck(.207f,.17f,2400,1130,.04f,1,2050,.03f,.7f).Grains(.2f,.14f,10,900,3600,.005f,.02f,.07f);
            return w.Low(360f,0.32f).Room(.3f).Finish(.17f);
        });
        Add("tailgate",2,30,.7f,v=>{
            var w=new Wave(.85f,Seed("tailgate",v));
            w.Struck(0,.2f,2600,760,.04f,1,1650,.04f,.7f).Glide(.12f,.14f,128,60,.7f,5);
            w.Struck(.12f,.42f,3000,104,.12f,.5f,197,.18f,.8f,361,.22f,1,642,.2f,1,1130,.15f,.8f,1960,.1f,.6f,3100,.06f,.4f).Hiss(.12f,.0015f,.05f,200,2600,.28f);
            w.Grains(.16f,.35f,14,900,3800,.01f,.05f,.12f);
            return w.Low(620f,0.25f).Room(.3f).Finish(.15f);
        });
        Add("bell",2,16,.75f,v=>{
            // The little brass bell above a shop door.
            var w=new Wave(1.3f,Seed("bell",v));
            for(int i=0;i<3;i++)w.Struck(.02f+i*.13f,.2f*(1-.28f*i),7000,2093+31*v,.7f,1,4310,.5f,.5f,6260,.3f,.25f);
            return w.Finish(.05f);
        });
        Add("saw",2,26,.6f,v=>{
            // Two hammer blows for anything built or fixed on the lot.
            var w=new Wave(.75f,Seed("saw",v));
            for(int i=0;i<3;i++){float t=.19f*i;w.Struck(t,.42f,900,152,.1f,1,287,.08f,.7f,533,.05f,.5f).Struck(t,.13f,4200,1870,.07f,1,3350,.05f,.6f).Hiss(t,.0006f,.016f,900,5200,.2f);}
            return w.Low(800f,0.30f).Room(.4f).Finish(.13f);
        });
    }

    // ---------- interface: small, dry, wooden ----------
    static void Interface(){
        Add("click",3,0,.5f,v=>{
            var w=new Wave(.09f,Seed("click",v));float k=1+.04f*(v-1);
            w.Struck(0,.4f,3200,690*k,.016f,.3f,1420*k,.016f,1,2650*k,.012f,.95f).Hiss(0,.0005f,.006f,1800,5600,.13f);
            return w.Finish(.055f);
        });
        // Two curtains and a spring that is not really there.
        Add("shutter",3,14,.6f,v=>{
            var w=new Wave(.3f,Seed("shutter",v));float k=1+.05f*(v-1);
            w.Struck(0,.35f,3600,1150*k,.012f,.7f,2300*k,.010f,1,4100*k,.007f,.7f).Hiss(0,.0006f,.016f,1600,7200,.16f);
            w.Swell(.02f,.07f,.4f,1800,5200,.05f);
            w.Struck(.088f,.4f,2900,820*k,.018f,.8f,1730*k,.013f,1,3300*k,.008f,.6f).Hiss(.088f,.0008f,.022f,1200,6400,.17f);
            return w.Finish(.085f);
        });
        Add("tab",2,0,.5f,v=>{
            var w=new Wave(.12f,Seed("tab",v));
            w.Struck(0,.35f,1700,760,.022f,1,1390,.014f,.6f).Swell(.004f,.07f,.3f,1500,4600,.05f);
            return w.Finish(.05f);
        });
        Add("open",2,0,.6f,v=>{
            var w=new Wave(.26f,Seed("open",v));
            w.Swell(0,.16f,.55f,420,2200,.12f,900,4600).Struck(.105f,.26f,900,392,.05f,1,784,.035f,.45f).Struck(.15f,.2f,1100,587,.055f,1,1175,.03f,.35f);
            return w.Finish(.055f);
        });
        Add("close",2,0,.6f,v=>{
            var w=new Wave(.24f,Seed("close",v));
            w.Swell(0,.14f,.4f,900,4000,.1f,380,1900).Struck(.07f,.26f,900,494,.045f,1,988,.03f,.4f).Struck(.115f,.26f,800,330,.055f,1,660,.03f,.35f);
            return w.Finish(.052f);
        });
        Add("error",2,0,.95f,v=>{
            // Knuckles on a hollow box, twice. Says no without shouting.
            var w=new Wave(.34f,Seed("error",v));
            for(int i=0;i<2;i++){float t=.105f*i,k=i==0?1:.86f;w.Struck(t,.5f,520,196*k,.07f,1,392*k,.05f,.4f,561*k,.034f,.3f).Hiss(t,.001f,.012f,400,1900,.07f);}
            return w.Low(330f,0.55f).Finish(.075f);
        });
        Add("success",2,0,.6f,v=>{
            var w=new Wave(.8f,Seed("success",v));
            w.Struck(0,.3f,2600,Midi(67),.32f,1,Midi(67)*2.76f,.12f,.25f,Midi(67)*5.4f,.05f,.1f).Struck(.09f,.3f,2600,Midi(72),.5f,1,Midi(72)*2.76f,.14f,.22f,Midi(72)*5.4f,.05f,.08f);
            w.Hiss(0,.0006f,.008f,1500,5200,.04f).Hiss(.09f,.0006f,.008f,1500,5200,.04f);
            return w.Room(.2f).Finish(.07f);
        });
        Add("levelup",1,0,.75f,v=>{
            var w=new Wave(1.9f,Seed("levelup",v));float[] notes={60,64,67,72,76};
            for(int i=0;i<5;i++){
                float f=Midi(notes[i]),t=.095f*i;
                w.Pluck(t,f,1.4f,.3f,.45f,1.6f).Struck(t,.13f,1800,f,.8f,1,f*2.76f,.2f,.2f);
            }
            w.Pluck(.48f,Midi(48),1.4f,.3f,.3f,1.8f);
            return w.Room(.25f,1.3f).Finish(.1f);
        });
        Add("notify",1,0,.55f,v=>{
            var w=new Wave(.7f,Seed("notify",v));
            w.Struck(0,.25f,1800,Midi(76),.25f,1,Midi(76)*3.9f,.06f,.2f).Struck(.11f,.25f,1800,Midi(71),.38f,1,Midi(71)*3.9f,.07f,.18f);
            return w.Room(.15f).Finish(.06f);
        });
        Add("card",4,10,.6f,v=>{
            var w=new Wave(.14f,Seed("card",v));
            w.Swell(0,.055f,.5f,1500,6500,.13f,2300,8000).Hiss(.045f,.0006f,.02f,700,4600,.16f).Struck(.045f,.12f,1600,430,.02f,1,1250,.012f,.6f);
            return w.Finish(.065f);
        });
        Add("spool",3,10,.5f,v=>{
            var w=new Wave(.34f,Seed("spool",v));float t=0;
            for(int i=0;i<11;i++){w.Struck(t,.13f,2600,1250+i%2*160,.008f,1,2380,.006f,.6f).Hiss(t,.0004f,.004f,2200,6800,.06f);t+=.024f+w.r.R(0,.003f);}
            return w.Finish(.05f);
        });
        Add("linesnap",2,16,.6f,v=>{
            var w=new Wave(.5f,Seed("linesnap",v));
            w.Struck(0,.5f,6200,2100,.018f,1,3300,.014f,.7f).Hiss(0,.0004f,.02f,2600,9000,.3f).Swell(.03f,.22f,.5f,5200,900,.16f,8000,1500);
            return w.Finish(.08f);
        });
        Add("beep",1,8,.5f,v=>{
            var w=new Wave(.12f,Seed("beep",v));
            w.Struck(0,.3f,2400,980,.05f,1,1960,.035f,.35f).Struck(.004f,.12f,2400,2940,.02f);
            return w.Finish(.05f);
        });
        Add("reel",2,14,.6f,v=>{
            var w=new Wave(.95f,Seed("reel",v));float t=0,gap=.034f;
            while(t<.62f){w.Struck(t,.16f,1900,880,.014f,1,1710,.012f,.7f).Hiss(t,.0005f,.007f,1200,4600,.07f);t+=gap;gap*=1.035f;}
            for(int i=0;i<3;i++)w.Struck(.36f+.17f*i,.4f,1200,212,.07f,1,474,.05f,.6f,1120,.03f,.4f).Hiss(.36f+.17f*i,.0008f,.018f,500,3000,.14f);
            return w.Low(620f,0.35f).Finish(.08f);
        });
        Add("win",1,18,.7f,v=>{
            var w=new Wave(1.5f,Seed("win",v));float[] n={72,76,79,84,79,84};
            for(int i=0;i<6;i++){float f=Midi(n[i]);w.Struck(.08f*i,.2f,4200,f,.34f,1,f*2.02f,.22f,.4f,f*3.01f,.14f,.2f);}
            for(int i=0;i<12;i++){float f=w.r.R(3300,5000);w.Struck(.5f+.055f*i+w.r.R(0,.03f),.07f,9000,f,.11f,1,f*1.5f,.08f,.6f);}
            return w.Room(.2f).Finish(.09f);
        });
    }

    // ---------- habits and machines ----------
    static void Street(){
        Add("lighter",3,9,.6f,v=>{
            var w=new Wave(.75f,Seed("lighter",v));
            w.Struck(0,.2f,4200,1450,.03f,1,2900,.03f,.7f);
            w.Grains(.12f,.05f,34,2200,8600,.0012f,.004f,.4f,.3f,1.4f).Hiss(.12f,.002f,.05f,2400,8000,.13f);
            w.Hiss(.165f,.02f,.42f,240,1500,.13f,180,900).Struck(.6f,.15f,3600,1240,.026f,1,2350,.024f,.6f);
            return w.Finish(.06f);
        });
        Add("inhale",3,8,.55f,v=>{
            var w=new Wave(.95f,Seed("inhale",v));
            w.Swell(0,.85f,.72f,900,2600,.12f,1500,4400,1.1f).Grains(.08f,.65f,26,2600,7600,.001f,.004f,.1f,.6f,2.4f);
            return w.Finish(.04f);
        });
        Add("exhale",3,8,.55f,v=>{
            var w=new Wave(1.25f,Seed("exhale",v));
            w.Swell(0,1.15f,.16f,420,2300,.14f,300,1250,1.1f);
            return w.Peak(720,1.6f,.7f).Finish(.045f);
        });
        Add("cough",3,16,.65f,v=>{
            var w=new Wave(.85f,Seed("cough",v));
            for(int i=0;i<2;i++){
                float t=.3f*i;
                w.Hiss(t,.003f,.12f,500,3400,.4f,350,1700).Throat(t+.012f,.17f,u=>158+8*v-58*u,u=>Exp(-3*u)*Clamp(u*14),"aA0",.42f,1,.6f,.09f,1500);
            }
            return w.Peak(900,1.5f,.5f).Finish(.11f);
        });
        Add("gulp",3,8,.6f,v=>{
            var w=new Wave(.62f,Seed("gulp",v));
            for(int i=0;i<2;i++){float t=.02f+.27f*i;w.Glide(t,.075f,210-12*i,430+20*v,.5f,2,.006f,.2f).Hiss(t,.004f,.03f,300,1500,.1f).Glide(t+.075f,.05f,360,190,.22f,3,.004f);}
            return w.Lp(1900).Finish(.075f);
        });
        Add("can",3,13,.65f,v=>{
            // Tab, pressure, tab bending back.
            var w=new Wave(.85f,Seed("can",v));
            w.Struck(0,.2f,3800,1180,.03f,1,2470,.032f,.8f,4100,.02f,.5f);
            w.Struck(.13f,.45f,2400,520,.05f,1,1270,.05f,.8f,2520,.035f,.5f).Hiss(.13f,.0008f,.02f,900,6500,.3f);
            w.Hiss(.135f,.006f,.42f,2600,9000,.24f,3600,9500).Struck(.3f,.12f,3600,930,.03f,1,2010,.03f,.6f);
            return w.Finish(.095f);
        });
        Add("coffee",2,14,.6f,v=>{
            // Pump, thin stream into a paper cup, last drops.
            var w=new Wave(1.9f,Seed("coffee",v));
            w.Struck(0,.25f,1500,340,.05f,1,860,.03f,.6f);
            var hum=new Wave(1.5f,5+v);float p=0;for(int i=0;i<hum.d.Length;i++){p+=2*MathF.PI*98/hum.sr;hum.d[i]=.13f*(Sin(p)+.5f*Sin(2*p)+.3f*Sin(3*p))*Arch(i/(float)hum.d.Length);}
            w.Mix(hum,.08f,1).Swell(.3f,1.3f,.15f,700,4200,.1f,1000,3600);
            for(int i=0;i<34;i++){float t=.35f+1.15f*w.r.U(),f=w.r.Log(480,1200)*(1+.3f*t);w.Glide(t,.04f,f,f*1.3f,.1f*w.r.R(.3f,1),3,.003f);}
            for(int i=0;i<2;i++)w.Glide(1.62f+.13f*i,.05f,760,1150,.12f,3,.002f);
            return w.Finish(.065f);
        });
        Add("vend",2,20,.65f,v=>{
            // Coin through the slot, motor, a can tumbling into the tray.
            var w=new Wave(1.75f,Seed("vend",v));
            for(int i=0;i<3;i++)w.Struck(.07f*i,.14f,7000,w.r.R(3000,4200),.06f,1,w.r.R(4600,6000),.04f,.6f);
            float p=0;for(int i=0;i<(int)(.55f*w.sr);i++){float u=i/(.55f*w.sr);p+=2*MathF.PI*(118+16*u)/w.sr;w.d[(int)(.32f*w.sr)+i]+=.11f*Arch(u)*(Sin(p)+.6f*Sin(2.01f*p)+.35f*Sin(5.02f*p));}
            float[] at={.92f,1.03f,1.12f,1.24f},g={.6f,.35f,.8f,.25f};
            for(int i=0;i<4;i++)w.Struck(at[i],g[i]*.6f,3000,186+20*i,.08f,.5f,427+31*i,.12f,.9f,905,.12f,1,1810,.08f,.7f,3100,.05f,.4f).Hiss(at[i],.001f,.03f,300,3000,.24f*g[i]);
            w.Glide(1.12f,.1f,120,60,.45f,5);
            return w.Low(620f,0.30f).Room(.35f).Finish(.12f);
        });
        Add("radio_click",2,10,.55f,v=>{
            var w=new Wave(.24f,Seed("radioclick",v));
            w.Struck(0,.35f,2200,820+60*v,.018f,1,1770,.014f,.7f).Hiss(0,.0006f,.01f,1000,4200,.12f).Hiss(.02f,.01f,.15f,900,3600,.09f);
            return w.Finish(.055f);
        });
        Add("static",3,12,.5f,v=>{
            var w=new Wave(.55f,Seed("static",v));
            w.Swell(0,.5f,.25f,700,4300,.2f,900,3400).Grains(0,.45f,50,900,4200,.001f,.005f,.4f,.4f,2.2f);
            float f=w.r.R(1.4f,2.4f);int n=(int)(.32f*w.sr);float p=0;
            for(int i=0;i<n;i++){float u=i/(float)n;p+=2*MathF.PI*(1900-1300*u*f*.4f)/w.sr;w.d[(int)(.05f*w.sr)+i]+=.05f*Arch(u)*Sin(p);}
            return w.Finish(.05f);
        });
        Add("alarm",1,20,.55f,v=>{
            // Cheap bedside clock: two soft beeps, twice.
            var w=new Wave(1.25f,Seed("alarm",v));
            for(int g=0;g<2;g++)for(int i=0;i<3;i++){
                int a=(int)((.62f*g+.13f*i)*w.sr),n=(int)(.075f*w.sr);
                for(int k=0;k<n;k++){float t=k/(float)w.sr,e=MathF.Min(1,MathF.Min(k,n-k)/90f);w.d[a+k]+=e*(.22f*Sin(6.2832f*1046*t)+.07f*Sin(6.2832f*3138*t)+.03f*Sin(6.2832f*5230*t));}
            }
            return w.Finish(.06f);
        });
    }

    // ---------- people ----------
    static void Bodies(){
        Add("slap",4,24,.8f,v=>{
            var w=new Wave(.24f,Seed("slap",v));
            w.Hiss(0,.0004f,.028f,700,6500,.6f).Hiss(.0006f,.0006f,.07f,480,2100,.32f).Struck(0,.3f,2100,820+70*v,.022f,1,1580+90*v,.016f,.7f).Glide(0,.05f,230,120,.35f,5,.001f);
            return w.Room(.5f).Finish(.19f);
        });
        Add("clap",4,20,.65f,v=>{
            var w=new Wave(.2f,Seed("clap",v));
            w.Hiss(0,.0004f,.022f,850,5200,.5f).Hiss(.0025f,.0005f,.045f,700,2600,.3f).Struck(0,.22f,2500,1010+80*v,.018f,1,1720,.012f,.6f);
            return w.Low(900f,0.50f).Room(.5f).Finish(.13f);
        });
        Add("thud",4,26,.8f,v=>{
            // A body meeting the pavement: weight first, cloth and elbows right after.
            var w=new Wave(.48f,Seed("thud",v));float b=.06f+.015f*v;
            w.Glide(0,.18f,122,44,.95f,5,.002f).Hiss(0,.002f,.08f,90,680,.55f).Hiss(.002f,.002f,.04f,600,2300,.12f);
            w.Glide(b,.1f,104,54,.4f,5).Hiss(b,.003f,.06f,150,1100,.24f).Swell(.03f,.22f,.25f,600,3000,.07f);
            return w.Low(210f,0.50f).Room(.35f).Finish(.21f);
        });
        Add("grunt",4,20,.65f,v=>{
            var w=new Wave(.42f,Seed("grunt",v));float f=118+13*v;
            w.Throat(0,.26f+.02f*v,u=>f*(1.22f-.42f*u),u=>Clamp(u*16)*Exp(-2.6f*u),v%2==0?"AA0":"aAo",.5f,1,.3f,.05f,1500);
            w.Hiss(0,.004f,.09f,500,2600,.05f);
            return w.Finish(.12f);
        });
        Add("yawn",2,12,.55f,v=>{
            var w=new Wave(2.05f,Seed("yawn",v));float f=v==0?1:1.28f;
            w.Swell(0,.62f,.7f,500,2100,.12f,900,3300,1.1f);
            w.Throat(.55f,1.4f,u=>f*(112+56*Arch(u*1.25f)-22*u),u=>Clamp(u*7)*(1-u*u),"0aaAom",.3f,1/f*.98f+.02f,.42f,.012f,1000);
            return w.Finish(.07f);
        });
        Add("snore",3,12,.5f,v=>{
            var w=new Wave(2.1f,Seed("snore",v));float rate=31+4*v;
            var drawn=new Wave(1.05f,31+v);drawn.Swell(0,1,.55f,130,900,.4f,180,1200,1.2f).Shape(t=>{float p=t*rate;p-=MathF.Floor(p);return .12f+Exp(-5*p);});
            w.Mix(drawn,0,1).Swell(1.15f,.85f,.2f,350,1500,.07f,280,900);
            return w.Peak(320,1.4f,.6f).Finish(.06f);
        });
        Add("whistle",2,45,.6f,v=>{
            var w=new Wave(.75f,Seed("whistle",v));float p=0;int n=(int)(.62f*w.sr);
            for(int i=0;i<n;i++){
                float u=i/(float)n,f=v==0?(u<.38f?1500+620*Clamp(u*5):2060-520*Clamp((u-.44f)*3)):1650+560*Sin(u*3.1f);
                float e=v==0?(Bump(u,.18f,.11f)+Bump(u,.7f,.16f)):Arch(u);
                p+=2*MathF.PI*f*(1+.004f*Sin(38*u))/w.sr;
                w.d[i]+=.3f*Clamp(e)*(Sin(p)+.05f*Sin(2*p));
            }
            return w.Swell(0,.62f,.4f,1300,3300,.05f).Room(.4f,1.6f).Finish(.09f);
        });
        Add("sleep",1,0,.6f,v=>{
            // Settling into a mattress, one long breath out and a low warm chord.
            var w=new Wave(3,Seed("sleep",v));
            w.Swell(0,.4f,.3f,200,1500,.14f).Grains(.05f,.3f,14,300,900,.008f,.02f,.1f).Swell(.55f,1.6f,.25f,350,1300,.08f,260,800);
            foreach(float m in new[]{45f,52,57,61})for(int k=1;k<4;k++){
                float f=Midi(m)*k,q=0;
                for(int i=0;i<w.d.Length;i++){float u=i/(float)w.d.Length;q+=2*MathF.PI*f/w.sr;w.d[i]+=.05f/k/k*Sin(q)*MathF.Pow(Arch(u),1.5f);}
            }
            return w.Finish(.055f,.2f);
        });
    }

    // ---------- weapons, loud but plain ----------
    static void Weapons(){
        Add("revolver",3,320,1,v=>{
            var w=new Wave(1.7f,Seed("revolver",v));
            w.Hiss(0,.0003f,.035f,300,9000,2.4f).Hiss(.0008f,.0008f,.11f,140,2400,1.6f).Glide(0,.16f,190,48,1.7f,6,.0008f);
            w.Hiss(.012f,.008f,.42f,110,1500,.36f,90,700);
            // The report coming back from walls and hills.
            w.Hiss(.13f+.02f*v,.02f,.4f,160,1700,.17f).Hiss(.29f+.03f*v,.03f,.55f,120,1000,.12f).Swell(.05f,1.5f,.06f,90,620,.13f);
            return w.Drive(1.5f).Finish(.36f);
        });
        Add("shotgun",3,340,1,v=>{
            var w=new Wave(1.9f,Seed("shotgun",v));
            w.Hiss(0,.0004f,.06f,180,7000,2.6f).Hiss(.001f,.001f,.19f,90,1700,2).Glide(0,.24f,145,36,2.2f,6,.001f);
            w.Hiss(.02f,.012f,.55f,90,1100,.45f,70,520);
            w.Hiss(.15f+.02f*v,.02f,.45f,120,1400,.2f).Hiss(.33f+.03f*v,.03f,.6f,90,800,.15f).Swell(.05f,1.7f,.06f,70,480,.16f);
            return w.Drive(1.6f).Finish(.4f);
        });
        Add("dryfire",2,12,.6f,v=>{
            var w=new Wave(.14f,Seed("dryfire",v));
            w.Struck(0,.35f,3200,1280,.03f,1,2460,.03f,.7f,3950,.02f,.4f).Hiss(0,.0005f,.01f,1300,6000,.16f).Struck(.045f,.12f,2600,940,.02f,1);
            return w.Finish(.085f);
        });
        Add("reload",3,14,.65f,v=>{
            // Open, three rounds, close.
            var w=new Wave(1.05f,Seed("reload",v));
            w.Struck(0,.26f,3000,980,.04f,1,2130,.05f,.7f,3520,.03f,.4f).Hiss(0,.0006f,.014f,1100,5200,.14f);
            for(int i=0;i<3;i++)w.Struck(.24f+.14f*i,.15f,4200,1650+90*i,.04f,1,3180,.04f,.7f).Hiss(.23f+.14f*i,.004f,.016f,1700,5200,.07f);
            w.Struck(.78f,.38f,2600,610,.05f,1,1370,.06f,.8f,2780,.05f,.6f).Hiss(.78f,.0006f,.02f,900,5200,.22f).Glide(.78f,.04f,170,110,.2f,4);
            return w.Room(.2f).Finish(.09f);
        });
        Add("bat",3,26,.85f,v=>{
            var w=new Wave(.32f,Seed("bat",v));
            w.Struck(0,.7f,2600,171,.05f,.7f,486+20*v,.075f,1,1050,.05f,.6f,1720,.03f,.35f).Hiss(0,.0005f,.02f,600,4200,.3f).Glide(0,.11f,150,60,.8f,5,.001f).Hiss(.001f,.001f,.06f,120,900,.35f);
            return w.Low(600f,0.34f).Room(.4f).Finish(.2f);
        });
        Add("hit",4,24,.8f,v=>{
            var w=new Wave(.3f,Seed("hit",v));
            w.Glide(0,.11f,165,58,.85f,5,.0012f).Hiss(0,.0008f,.05f,150,1300,.5f).Hiss(0,.0005f,.016f,900,4200,.2f).Swell(.015f,.1f,.2f,600,2600,.05f);
            return w.Low(320f,0.42f).Room(.35f).Finish(.19f);
        });
        Add("ricochet",3,70,.55f,v=>{
            var w=new Wave(.7f,Seed("ricochet",v));
            w.Hiss(0,.0004f,.02f,1200,8000,.5f).Struck(0,.16f,5000,1900,.1f,1,3300,.09f,.7f).Glide(.006f,.5f,2900+260*v,1150,.16f,2.4f,.006f,.18f).Grains(.01f,.14f,18,1500,6500,.002f,.007f,.2f);
            return w.Room(.35f,1.6f).Finish(.1f);
        });
    }

    // ---------- the pickup and everything it meets ----------
    static void Vehicles(){
        Add("crash_soft",4,60,.8f,v=>{
            var w=new Wave(.65f,Seed("crashsoft",v));float k=1+.05f*(v-1.5f);
            w.Glide(0,.14f,130,54,.75f,5,.0015f).Hiss(0,.0012f,.07f,150,1700,.42f);
            w.Struck(0,.4f,2100,137*k,.12f,.5f,251*k,.16f,.8f,449*k,.16f,1,803*k,.13f,1,1420*k,.09f,.8f,2380*k,.05f,.5f);
            w.Grains(.012f,.26f,40,800,4600,.005f,.026f,.5f,.12f,2);
            return w.Low(480f,0.34f).Room(.35f).Finish(.2f);
        });
        Add("crash_hard",4,130,1,v=>{
            // Weight, sheet metal folding in three stages, trim and glass raining down afterwards.
            var w=new Wave(1.5f,Seed("crashhard",v));float k=1+.05f*(v-1.5f);
            w.Glide(0,.26f,118,36,1.5f,5,.001f).Hiss(0,.0008f,.1f,110,3600,1.1f).Hiss(.004f,.004f,.22f,160,1300,.6f);
            for(int i=0;i<3;i++){float t=.045f*i+w.r.R(0,.018f),g=1-.24f*i;w.Struck(t,.55f*g,3200,112*k,.16f,.5f,233*k,.24f,.8f,391*k,.28f,1,677*k,.26f,1,1130*k,.2f,.9f,1890*k,.14f,.8f,2950*k,.09f,.6f).Hiss(t,.001f,.05f,500,4600,.5f*g);}
            w.Grains(.01f,.4f,90,500,4200,.004f,.03f,.5f,.1f,2).Grains(.14f,1.05f,46,2300,7600,.01f,.09f,.2f,.12f,2.2f);
            return w.Low(700f,0.30f).Drive(1.25f).Room(.4f,1.4f).Finish(.32f);
        });
        Add("scrape",3,45,.65f,v=>{
            var w=new Wave(.75f,Seed("scrape",v));float a=w.r.R(24,33),b=w.r.R(0,6);
            w.Swell(0,.7f,.25f,500,3600,.5f,700,2700).Struck(0,.12f,1800,430,.5f,1,1070,.45f,.8f,1910,.35f,.6f);
            w.Shape(t=>.5f+.5f*MathF.Abs(Sin(t*a*3.14f+2.2f*Sin(t*9+b))));
            w.Peak(1450+130*v,5,1.1f).Peak(2680,6,.6f);
            return w.Finish(.11f);
        });
        Add("screech",3,75,.6f,v=>{
            var w=new Wave(.85f,Seed("screech",v));Tyre(w,.8f,v);
            return w.Shape(t=>Clamp(t*24)*Clamp((.82f-t)*5)).Finish(.13f);
        });
        Add("bump",4,34,.75f,v=>{
            // Suspension bottoming out and whatever lies in the bed answering.
            var w=new Wave(.5f,Seed("bump",v));
            w.Glide(0,.15f,98,46,.9f,4,.003f).Hiss(0,.003f,.06f,100,800,.35f).Struck(.012f,.4f,2400,172,.08f,.6f,307,.1f,1,618,.08f,.9f,1240,.05f,.6f);
            w.Grains(.03f,.26f,20,700,3600,.008f,.035f,.42f);
            return w.Low(200f,0.50f).Room(.25f).Finish(.17f);
        });
        Add("flat",1,60,.85f,v=>{
            // The burst, then air leaving and rubber slapping the road.
            var w=new Wave(1.7f,Seed("flat",v));
            w.Hiss(0,.0005f,.07f,200,6000,1.3f).Glide(0,.16f,150,46,1.1f,5,.001f).Hiss(.02f,.03f,1.3f,1400,7000,.24f,900,3200);
            for(int i=0;i<8;i++)w.Glide(.35f+.145f*i,.06f,96,58,.42f*(1-.08f*i),4,.004f).Hiss(.35f+.145f*i,.003f,.045f,200,1300,.2f*(1-.08f*i));
            return w.Finish(.2f);
        });
        Add("tow",2,34,.7f,v=>{
            // Chain links running out, then the coupler dropping on its ball.
            var w=new Wave(1.15f,Seed("tow",v));
            for(int i=0;i<15;i++){float f=w.r.R(1500,2900);w.Struck(.042f*i+w.r.R(0,.018f),.13f,5200,f,.05f,1,f*1.62f,.045f,.7f,f*2.6f,.03f,.4f);}
            w.Glide(.72f,.12f,140,62,.7f,5).Struck(.72f,.5f,2000,263,.18f,1,585,.24f,.8f,1090,.2f,.6f,1960,.13f,.4f).Hiss(.72f,.0008f,.03f,500,4600,.3f);
            return w.Room(.3f).Finish(.14f);
        });
        Add("engine_start",2,60,.75f,v=>{
            var w=new Wave(2.05f,Seed("enginestart",v));int crank=(int)(.92f*w.sr);
            // Starter motor labouring against six compressions.
            float p=0,q=0;
            for(int i=0;i<crank;i++){
                float t=i/(float)w.sr,u=i/(float)crank,beat=.5f+.5f*Sin(6.2832f*9.4f*t),f=212+38*(1-beat);
                p+=2*MathF.PI*f/w.sr;q+=2*MathF.PI*f*6.1f/w.sr;
                float e=Clamp(u*30)*Clamp((1-u)*14)*(.55f+.45f*(1-beat));
                w.d[i]+=e*(.13f*Sin(p)+.1f*Sin(2*p+.6f*Sin(q))+.06f*Sin(q)+.07f*Sin(3.02f*p));
            }
            for(int i=0;i<9;i++)w.Glide(.02f+.106f*i,.08f,84,56,.36f,4,.006f).Hiss(.02f+.106f*i,.01f,.07f,150,900,.14f);
            // It catches, flares and settles.
            var run=SynthLoops.Engine(1.2f,u=>560+1750*Clamp(u*7)*Exp(-3.4f*u)+260*Clamp(u*5),.75f,9+v,w.sr);
            run.Shape(t=>Clamp(t*18)*Clamp((1.18f-t)*3.4f));
            w.Mix(run,.84f,1.5f);
            return w.Finish(.15f,.05f);
        });
        Add("engine_off",1,40,.6f,v=>{
            var w=new Wave(.85f,Seed("engineoff",v));
            var run=SynthLoops.Engine(.6f,u=>720-520*u,.2f,21,w.sr);run.Shape(t=>Clamp((.58f-t)*3));
            w.Mix(run,0,1.4f).Struck(.52f,.16f,900,120,.12f,1,283,.09f,.6f).Hiss(.5f,.01f,.16f,300,1500,.07f);
            return w.Finish(.1f);
        });
        Add("horn",1,170,.85f,v=>{
            // Two reeds a third apart, slightly out of tune, through a stamped trumpet.
            var w=new Wave(.78f,Seed("horn",v));float a=0,b=0;int n=(int)(.68f*w.sr);
            for(int i=0;i<n;i++){
                float t=i/(float)w.sr;a+=349.5f*(1-.03f*Exp(-60*t))/w.sr;b+=438f*(1-.03f*Exp(-50*t))/w.sr;a-=MathF.Floor(a);b-=MathF.Floor(b);
                float e=Clamp(t*70)*Clamp((.68f-t)*28);
                w.d[i]+=e*(MathF.Tanh(3.2f*Sin(6.2832f*a)+.8f*Sin(12.566f*a))+MathF.Tanh(3.2f*Sin(6.2832f*b)+.8f*Sin(12.566f*b)))*.3f;
            }
            return w.Hp(260).Peak(1250,1.6f,1.1f).Peak(2500,2,.6f).Lp(5200).Room(.3f,1.5f).Finish(.2f);
        });
        Add("siren_chirp",1,220,.6f,v=>{
            var w=new Wave(.75f,Seed("sirenchirp",v));float p=0;int n=(int)(.62f*w.sr);
            for(int i=0;i<n;i++){float u=i/(float)n,f=560+900*Sin(MathF.PI*MathF.Pow(u,.7f));p+=f/w.sr;p-=MathF.Floor(p);w.d[i]+=.3f*Clamp(u*26)*Clamp((1-u)*9)*MathF.Tanh(2.4f*Sin(6.2832f*p));}
            return w.Hp(420).Peak(1500,1.4f,.8f).Lp(4200).Room(.5f,2).Finish(.13f);
        });
    }
    // Rubber sticking and slipping: a rough reed around 900 Hz whose pitch wanders with the slide.
    internal static void Tyre(Wave w,float seconds,int v){
        float p=0,q=0,wander=0;int n=Math.Min(w.d.Length,(int)(seconds*w.sr));
        for(int i=0;i<n;i++){
            if((i&63)==0)wander+=.09f*(w.r.N()-wander*.5f);
            float t=i/(float)w.sr,f=(820+55*v)*(1+.07f*wander+.02f*Sin(41*t));
            p+=f/w.sr;p-=MathF.Floor(p);q+=f*1.337f/w.sr;q-=MathF.Floor(q);
            w.d[i]+=.17f*MathF.Tanh(2*Sin(6.2832f*p))+.09f*Sin(6.2832f*q);
        }
        w.Hiss(0,.02f,20,900,3600,.13f).Hiss(0,.02f,20,200,900,.08f).Hp(380).Peak(1750,2,.5f);
    }

    // ---------- animals ----------
    static void Animals(){
        Add("bear",3,80,.95f,v=>{
            var w=new Wave(1.5f,Seed("bear",v));float f=52+6*v;
            w.Throat(0,1.35f,u=>f*(1+.55f*Arch(u*1.1f)),u=>Clamp(u*7)*(1-u*u)*(.8f+.2f*Sin(u*47)),"oAaao",.8f,.62f,1.1f,.13f,1500,.5f);
            w.Hiss(0,.12f,1.1f,160,1100,.22f).Shape(t=>.75f+.25f*Sin(t*6.2832f*27));
            return w.Peak(260,1.2f,.7f).Drive(1.3f).Finish(.2f);
        });
        Add("boar",3,45,.8f,v=>{
            var w=new Wave(.85f,Seed("boar",v));
            for(int i=0;i<3;i++){float t=.24f*i+.02f*w.r.U(),f=84+9*v-6*i;w.Throat(t,.16f,u=>f*(1.2f-.4f*u),u=>Clamp(u*12)*Exp(-2.4f*u),"0oA",.6f,.8f,1.3f,.16f,1300,.5f).Hiss(t,.006f,.12f,350,1900,.2f);}
            return w.Peak(620,1.5f,.8f).Finish(.13f);
        });
        Add("deer",3,60,.65f,v=>{
            // Alarm snort first, a short thin bleat after it.
            var w=new Wave(.8f,Seed("deer",v));
            w.Swell(0,.2f,.18f,700,4200,.4f,500,2300,1.2f).Throat(.3f,.36f,u=>470+30*v-150*u+18*Sin(u*50),u=>Clamp(u*9)*(1-u),"EEe",.22f,1.12f,.35f,.03f,2100);
            return w.Finish(.09f);
        });
        Add("rabbit",3,24,.55f,v=>{
            var w=new Wave(.4f,Seed("rabbit",v));
            for(int i=0;i<2;i++)w.Glide(.02f+.11f*i,.08f,1900+140*v,2500,.16f,2,.008f,.35f).Glide(.02f+.11f*i,.05f,130,80,.3f,4);
            return w.Finish(.06f);
        });
    }

    // ---------- outdoors: played now and then around the player, never in a loop ----------
    static void Outdoors(){
        Add("thunder",3,0,.8f,v=>{
            var w=new Wave(5.2f,Seed("thunder",v),22050);
            if(v==0)w.Hiss(0,.002f,.3f,200,5000,.8f);
            w.Swell(.05f,4.9f,.12f+.06f*v,28,260,1,24,110).Hiss(.1f,.05f,1.7f,40,700,.6f,30,240);
            for(int i=0;i<9;i++)w.Hiss(.3f+3.4f*w.r.U()*w.r.U(),.05f+.1f*w.r.U(),.7f,30,320,.55f*w.r.R(.4f,1));
            return w.Drive(1.2f).Finish(.17f,.4f);
        });
        Add("bird",6,55,.7f,v=>{
            // Small whistled phrases. Each variant is a different singer.
            var w=new Wave(1.5f,Seed("bird",v));float t=.02f;int notes=new[]{3,5,2,6,4,3}[v];float baseF=new[]{3100f,3900,2600,4400,3400,2900}[v];
            for(int k=0;k<notes;k++){
                float len=w.r.R(.06f,.17f)*(v==2?1.7f:1),f0=baseF*w.r.R(.88f,1.16f),f1=f0*w.r.R(.78f,1.25f),p=0,trill=v%2==0?0:w.r.R(22,38);
                int a=(int)(t*w.sr),n=Math.Min(w.d.Length-a,(int)(len*w.sr));
                for(int i=0;i<n;i++){float u=i/(float)n,f=(f0+(f1-f0)*u)*(1+(trill>0?.045f*Sin(6.2832f*trill*u*len*2):0));p+=6.2832f*f/w.sr;w.d[a+i]+=.2f*Arch(u)*Arch(u)*(Sin(p)+.06f*Sin(2*p));}
                t+=len+w.r.R(.03f,.13f);
            }
            return w.Room(.6f,2.4f).Finish(.05f);
        });
        Add("gull",3,120,.9f,v=>{
            var w=new Wave(1.6f,Seed("gull",v));int n=2+v;
            for(int k=0;k<n;k++)w.Throat(.34f*k,.28f,u=>(880+60*v)*(1+.32f*Arch(u)-.28f*u),u=>Clamp(u*9)*(1-u),"EaA",.3f*(1-.12f*k),1.9f,.22f,.05f,7200,.5f);
            return w.Room(.6f,2.6f).Finish(.05f);
        });
        Add("crow",2,110,.8f,v=>{
            var w=new Wave(1.3f,Seed("crow",v));
            for(int k=0;k<2+v;k++)w.Throat(.36f*k,.24f,u=>(420+40*v)*(1.05f-.2f*u),u=>Clamp(u*14)*(1-u*u),"aA",.4f,1.25f,.9f,.14f,2600,.45f);
            return w.Room(.6f,2.6f).Finish(.05f);
        });
        Add("dog",3,150,1,v=>{
            // Two or three barks from another street, high end already lost on the way.
            var w=new Wave(1.5f,Seed("dog",v));int n=2+v%2;
            for(int k=0;k<n;k++){float t=.36f*k+.05f*w.r.U();w.Throat(t,.17f,u=>(290+40*v)*(1.25f-.5f*u),u=>Clamp(u*18)*Exp(-3*u),"Aao",.6f,.9f,.5f,.05f,2200).Hiss(t,.004f,.09f,400,1800,.13f);}
            return w.Lp(1700).Room(.8f,3.6f).Finish(.055f);
        });
        Add("owl",2,140,1,v=>{
            var w=new Wave(2.1f,Seed("owl",v));float[] at={0,.42f,.62f,1.12f},len={.26f,.13f,.3f,.42f};
            for(int k=0;k<4;k++){float p=0;int a=(int)(at[k]*w.sr),n=(int)(len[k]*w.sr);for(int i=0;i<n;i++){float u=i/(float)n;p+=6.2832f*(338+22*v)*(1+.03f*Arch(u))/w.sr;w.d[a+i]+=.3f*Arch(u)*(Sin(p)+.12f*Sin(2*p));}}
            return w.Room(.7f,3.2f).Finish(.05f);
        });
        Add("farhorn",2,0,.4f,v=>{
            // A freight train or a ferry somewhere past the hills.
            var w=new Wave(3.4f,Seed("farhorn",v),22050);float[] f=v==0?new[]{277f,329.6f,415.3f}:new[]{116.5f,146.8f};
            foreach(float h in f){float p=0;for(int i=0;i<w.d.Length;i++){float u=i/(float)w.d.Length,e=Clamp(u*9)*Clamp((1-u)*2.4f);p+=h*(1+.0015f*Sin(u*60))/w.sr;p-=MathF.Floor(p);w.d[i]+=.12f*e*MathF.Tanh(2*Sin(6.2832f*p));}}
            return w.Lp(900).Room(.9f,5).Finish(.035f,.3f);
        });
        Add("drip",3,9,.35f,v=>{
            var w=new Wave(.2f,Seed("drip",v));w.Glide(0,.07f,900+160*v,1500+200*v,.3f,3,.002f).Hiss(0,.0006f,.008f,2000,6000,.05f);
            return w.Room(.4f,1.4f).Finish(.04f);
        });
        Add("leaves",3,16,.4f,v=>{
            var w=new Wave(.8f,Seed("leaves",v));
            w.Swell(0,.75f,.35f,1500,6000,.12f,1200,4600).Grains(0,.65f,90,1600,7200,.0015f,.006f,.14f,.4f,2.4f);
            return w.Finish(.05f);
        });
    }

    // ---------- nonsense speech ----------
    public const int Syllables=12;
    static readonly string[] mouths={"wa","mAa","bee","doo","ge","nai","ro","wAe","mi","da","ho","yau"};
    static readonly float[] onset={0,.05f,.12f,.1f,.16f,.04f,0,.0f,.05f,.1f,.2f,0};
    static void Speech(){
        // Two registers. The player's machine transposes and paces them per speaker and per mood.
        for(int g=0;g<2;g++){
            int high=g;
            Add(g==0?"talk_low":"talk_high",Syllables,24,.6f,v=>{
                var w=new Wave(.21f,Seed("talk",v+high*40));float f=high==1?196:112,size=high==1?1.15f:1;
                if(onset[v]>.03f)w.Hiss(0,.002f,.02f,high==1?900:600,high==1?5200:3800,onset[v]);
                w.Throat(.006f,.185f,u=>f*(1.06f+.05f*Arch(u)-.13f*u),u=>Clamp(u*(onset[v]>0?16:8))*Clamp((1-u)*4),mouths[v],.5f,size,.12f,.012f,high==1?2300:1900);
                return w.Finish(.1f,.012f);
            });
        }
    }
}
