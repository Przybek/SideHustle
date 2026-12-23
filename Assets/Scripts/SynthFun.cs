using System;

// One-shots for the odd jobs, the arcade toys, the photographer and for playing the fool.
public static partial class SynthBank {
    static partial void Fun(){
        Mower();Coop();Camera();Arcade();Fooling();Pigeons();
    }

    // ---------- tools for this page ----------
    // A held note whose pitch and loudness are functions of 0..1. body turns a phase, also 0..1, into a sample.
    static Wave Note(this Wave w,float t,float length,Func<float,float> pitch,Func<float,float> loud,float level,Func<float,float> body){
        int a=(int)(t*w.sr),n=Math.Min(w.d.Length-a,(int)(length*w.sr));float p=0;
        for(int i=0;i<n;i++){float u=i/(float)n;p+=pitch(u)/w.sr;p-=MathF.Floor(p);w.d[a+i]+=level*loud(u)*body(p);}
        return w;
    }
    // Struck detunes every hit a little, which suits junk but not music. This one stays exactly in tune and can bloom late.
    static Wave Ring(this Wave w,float t,float f,float t60,float level,float rise=0){
        int a=(int)(t*w.sr),n=Math.Min(w.d.Length-a,(int)(t60*w.sr));if(f>w.sr*.42f)return w;
        float o=2*MathF.PI*f/w.sr,rr=Exp(-6.9078f/(t60*w.sr)),c=2*rr*MathF.Cos(o),y1=0,y2=-level*Sin(o)/rr;
        float late=1,k=rise>0?Exp(-1/(rise*w.sr)):0;
        for(int i=0;i<n;i++){float y=c*y1-rr*rr*y2;y2=y1;y1=y;late*=k;w.d[a+i]+=y*(1-late);}
        return w;
    }
    static float Turn(float p)=>Sin(6.2831853f*p);
    // One small cylinder and a tin muffler. beat is explosions per second.
    static Wave Putter(this Wave w,float t,float length,Func<float,float> beat,Func<float,float> loud,float level){
        int a=(int)(t*w.sr),n=Math.Min(w.d.Length-a,(int)(length*w.sr));
        float p=1,push=0,tick=0,fp=Exp(-1/(.0062f*w.sr)),ft=Exp(-1/(.0011f*w.sr));Svf pipe=default,tin=default,air=default;
        pipe.Set(205,2.2f,w.sr);tin.Set(690,2.4f,w.sr);air.Set(1900,.8f,w.sr);
        for(int i=0;i<n;i++){
            float u=i/(float)n;p+=beat(u)/w.sr;
            if(p>=1){p-=1;float k=1+.22f*w.r.N();push+=k;tick+=k;}
            push*=fp;tick*=ft;float z=w.r.N();
            pipe.Run(push);tin.Run(push+.35f*z*push);air.Run(z);
            w.d[a+i]+=level*loud(u)*(1.1f*pipe.band+.9f*tin.band+.34f*air.band*(.26f+push+2*tick));
        }
        return w;
    }

    // ---------- mowing ----------
    static void Mower(){
        Add("mower_start",2,45,.75f,v=>{
            // One pull that only coughs, one that catches.
            var w=new Wave(2.15f,Seed("mowerstart",v));
            for(int k=0;k<2;k++){
                float t=.62f*k,gap=.021f,at=t+.015f;
                w.Swell(t,.3f,.45f,500,2600,.16f,900,4200);
                while(at<t+.27f){w.Struck(at,.13f,3400,1180+60*v,.012f,1,2350,.01f,.7f);at+=gap;gap*=.965f;}
                w.Struck(t+.36f,.2f,1800,420,.04f,1,1130,.03f,.6f);
            }
            w.Putter(.13f,.4f,u=>19-13*u,u=>Clamp(u*8)*(1-u),.62f);
            w.Putter(.76f,1.38f,u=>9+22*Clamp(u*3.4f)-4*Clamp(u*2-.7f),u=>Clamp(u*7)*Clamp((1-u)*3.6f),.85f);
            return w.Low(190f,.5f).Drive(1.3f).Room(.3f).Finish(.16f,.05f);
        });
        Add("mower_chug",3,45,.6f,v=>{
            // Thirteen beats in half a second, then a tail that lies under the start of the next one. Played every .5 s the seam disappears.
            var w=new Wave(.58f,Seed("mowerchug",v));
            w.Putter(0,.58f,_=>26,_=>1,.8f).Swell(0,.58f,.5f,900,3400,.012f);
            w.Note(0,.58f,_=>312,_=>1,.018f,p=>Turn(p)+.6f*Turn(2*p)+.4f*Turn(3*p));
            return w.Low(190f,.5f).Drive(1.2f).Shape(t=>MathF.Pow(Clamp(t/.08f)*Clamp((.58f-t)/.08f),.7f)).Finish(.13f);
        });
        Add("mower_cut",3,40,.65f,v=>{
            // The engine sags for a moment while the blade chews through something thick.
            var w=new Wave(.62f,Seed("mowercut",v));
            w.Putter(0,.6f,u=>25-9*Arch(u*1.15f),u=>Clamp(u*18)*Clamp((1-u)*5),.6f);
            w.Swell(.01f,.46f,.25f,1100,5600,.26f,800,3800).Grains(.01f,.42f,90,900,5200,.002f,.009f,.55f,.25f,2);
            w.Shape(t=>.72f+.28f*Sin(t*6.2832f*52)).Hiss(.03f+.02f*v,.002f,.05f,250,1400,.3f);
            return w.Low(190f,.5f).Room(.2f).Finish(.15f,.03f);
        });
        Add("mower_stall",2,45,.75f,v=>{
            // Slower, slower, one last cough after everybody thought it was over.
            var w=new Wave(1.65f,Seed("mowerstall",v));
            w.Putter(0,.92f,u=>25-20.5f*MathF.Pow(u,.7f),u=>Clamp(u*30)*(1-.35f*u),.85f);
            w.Struck(.9f,.35f,1700,208,.09f,.7f,455,.12f,1,940,.08f,.6f).Hiss(.9f,.002f,.05f,300,2400,.2f);
            w.Hiss(1.24f+.05f*v,.004f,.09f,140,1500,.75f).Glide(1.24f+.05f*v,.1f,170,80,.6f,4).Swell(1.3f+.05f*v,.28f,.2f,900,3600,.07f,500,1800);
            return w.Low(190f,.5f).Drive(1.25f).Room(.3f).Finish(.16f,.03f);
        });
    }

    // ---------- hens ----------
    static void Coop(){
        Add("cluck",4,24,.65f,v=>{
            // Short closed notes. The last one of a phrase opens up a little, as if there were something to add.
            var w=new Wave(.8f,Seed("cluck",v));int n=new[]{2,3,1,4}[v];float t=.004f,f=455+35*v;
            for(int i=0;i<n;i++){
                bool end=i==n-1;float len=end?.13f:.06f,top=f*w.r.R(.95f,1.06f)*(end?1.12f:1);
                w.Throat(t,len,u=>top*(1.12f-.42f*u+(end?.3f*Bump(u,.4f,.16f):0)),u=>Clamp(u*14)*Exp(-2.6f*u)*Clamp((1-u)*6),end?"oAa0":"o0",end?.62f:.42f,1.75f,.3f,.045f,3600,.5f);
                w.Hiss(t,.0008f,.008f,1100,4200,.05f);
                t+=len+w.r.R(.055f,.1f);
            }
            return w.Hp(300).Room(.2f).Finish(.1f);
        });
        Add("squawk",3,42,.75f,v=>{
            // Two stuttered notes and then the outrage.
            var w=new Wave(.95f,Seed("squawk",v));float f=560+55*v,t=0;
            for(int i=0;i<2-v/2;i++){w.Throat(t,.055f,u=>f*(1.05f-.3f*u),u=>Clamp(u*12)*Exp(-2*u)*Clamp((1-u)*6),"o0",.3f,1.75f,.3f,.05f,3400,.5f);t+=.1f;}
            w.Throat(t,.52f,u=>f*(1.05f+.85f*Bump(u,.24f,.17f)-.25f*u+.035f*Sin(u*88)),u=>Clamp(u*16)*MathF.Pow(1-u,.8f),"oEaA0",.45f,1.7f,.75f,.13f,4600,.48f);
            return w.Hp(330).Peak(1900,1.6f,.6f).Drive(1.3f).Room(.35f,1.3f).Finish(.15f,.02f);
        });
        Add("flap",3,24,.65f,v=>{
            // Too much bird for too little wing: heavy beats that lose their rhythm.
            var w=new Wave(.85f,Seed("flap",v));float t=0;int n=5+v;
            for(int i=0;i<n;i++){
                float g=(1-.09f*i)*w.r.R(.8f,1.1f);
                w.Swell(t,.085f,.35f,160,1500,.42f*g,240,2300).Hiss(t+.03f,.0015f,.026f,500,3600,.24f*g).Glide(t+.026f,.045f,150,85,.3f*g,4,.004f);
                t+=.092f+.008f*i+w.r.R(0,.014f);
            }
            w.Grains(.03f,.6f,26,1800,6200,.0015f,.005f,.12f,.3f);
            return w.Low(210f,.5f).Room(.2f).Finish(.12f,.02f);
        });
        Add("latch",3,18,.65f,v=>{
            // Bolt sliding, hitting its stop, and the wire door shivering.
            var w=new Wave(.5f,Seed("latch",v));float k=1+.05f*(v-1);
            w.Swell(0,.09f,.7f,1300,4600,.12f).Struck(0,.12f,2600,1240*k,.02f,1,2280*k,.018f,.7f);
            w.Struck(.088f,.42f,2900,512*k,.05f,.7f,1130*k,.075f,1,1970*k,.06f,.8f,3260*k,.035f,.5f).Hiss(.088f,.0007f,.014f,900,5200,.24f).Glide(.088f,.04f,170,110,.22f,4);
            w.Grains(.1f,.26f,16,1500,4300,.012f,.045f,.09f,.08f,1.6f);
            return w.Low(420f,.4f).Room(.25f).Finish(.1f);
        });
    }

    // ---------- the photographer ----------
    static void Camera(){
        Add("shutter",3,16,.65f,v=>{
            // Mirror up, curtain, mirror down.
            var w=new Wave(.24f,Seed("shutter",v));float k=1+.04f*(v-1),b=.062f+.007f*v;
            w.Struck(0,.36f,3000,610*k,.02f,.8f,1490*k,.018f,1,2870*k,.013f,.8f).Hiss(0,.0005f,.011f,900,6200,.26f);
            w.Swell(.012f,.05f,.5f,2600,7600,.05f).Struck(.03f,.1f,5200,2350*k,.012f,1);
            w.Struck(b,.42f,2400,430*k,.03f,.8f,1120*k,.024f,1,2240*k,.016f,.7f).Hiss(b,.0006f,.018f,700,4800,.26f).Glide(b,.035f,190,115,.2f,4);
            return w.Low(500f,.5f).Room(.2f).Finish(.1f);
        });
        Add("film_wind",3,12,.6f,v=>{
            // Two strokes of the thumb lever.
            var w=new Wave(.85f,Seed("filmwind",v));
            for(int k=0;k<2;k++){
                float t=.4f*k,gap=.0165f,end=t+.24f+.02f*v;
                w.Swell(t,.3f,.6f,900,3600,.045f,1300,4800);
                while(t<end){float q=(end-t)/.25f;w.Struck(t,.2f,3600,1420+260*(1-q),.009f,1,2900+300*(1-q),.007f,.7f).Hiss(t,.0004f,.004f,2200,6800,.05f);t+=gap*w.r.R(.94f,1.06f);gap*=1.02f;}
                w.Struck(end+.02f,.26f,2600,740,.024f,1,1810,.02f,.7f).Hiss(end+.02f,.0006f,.01f,900,4600,.1f);
            }
            return w.Finish(.07f);
        });
        Add("flash_pop",2,26,.65f,v=>{
            // The bulb, then the capacitor whining itself full again.
            var w=new Wave(1.75f,Seed("flashpop",v));
            w.Hiss(0,.0004f,.03f,500,7600,.7f).Glide(0,.07f,420,120,.6f,5,.001f).Struck(0,.25f,4200,1720,.03f,1,3010,.02f,.7f).Hiss(.01f,.004f,.12f,2600,8200,.07f);
            w.Note(.12f,1.6f,u=>900+(4100+300*v)*(1-Exp(-2.6f*u)),u=>Clamp(u*9)*MathF.Pow(1-u,1.3f),.03f,p=>Turn(p)+.25f*Turn(2*p));
            return w.Room(.3f).Finish(.12f,.05f);
        });
    }

    // ---------- things that take coins, and things on counters ----------
    static void Arcade(){
        Add("ding",2,24,.65f,v=>{
            // Reception bell. The plunger is part of it.
            var w=new Wave(1.5f,Seed("ding",v));float f=1760;
            w.Struck(0,.2f,2600,520,.018f,1,1340,.014f,.7f).Hiss(0,.0005f,.007f,1500,6200,.1f);
            w.Ring(.002f,f,1.35f,.24f-.03f*v).Ring(.002f,f*1.0022f,1.2f,.13f).Ring(.002f,f*2.71f,.6f,.1f+.02f*v).Ring(.002f,f*4.95f,.25f,.05f);
            return w.Finish(.08f,.05f);
        });
        Add("gong",2,110,.85f,v=>{
            // Every mode is a pair a few hertz apart, so it breathes. The upper ones arrive after the blow, as on real bronze.
            var w=new Wave(4.7f,Seed("gong",v),22050);float k=v==0?1:.944f;
            float[] f={132,217,326,471,668,934,1322,1870},beat={1.3f,1.9f,2.4f,3.1f,3.7f,4.3f,5.2f,6.1f},len={9,8.4f,7.4f,6,4.8f,3.6f,2.6f,1.8f},g={.9f,.85f,.7f,.55f,.42f,.34f,.25f,.16f};
            for(int i=0;i<8;i++){float rise=.004f+.02f*i;w.Ring(0,f[i]*k,len[i],.2f*g[i],rise).Ring(0,f[i]*k+beat[i],len[i],.15f*g[i],rise);}
            w.Hiss(0,.002f,.05f,120,900,.3f).Glide(0,.12f,150,72,.3f,4).Swell(.02f,1.1f,.22f,1600,5600,.025f);
            return w.Low(140f,.7f).Room(.4f,1.8f).Finish(.17f,1.1f);
        });
        Add("boing",3,28,.7f,v=>{
            // A flattened spring let go. The wobble starts wide and slow and ends narrow and fast.
            var w=new Wave(1.15f,Seed("boing",v));float f=new[]{205f,255,168}[v],len=1.1f;
            Func<float,float> sway=u=>{float t=u*len;return Sin(6.2832f*(6.2f+.7f*v)*t*(1+.45f*t))*Exp(-2.1f*t);};
            w.Note(0,len,u=>f*(1+.46f*sway(u)+.22f*u),u=>Clamp(u*180)*Exp(-2.7f*u)*Clamp((1-u)*8)*(1+.25f*sway(u)),.4f,p=>{float s=Turn(p);return .7f*s+.4f*MathF.Tanh(3.5f*s+.8f*Turn(2*p))+.16f*Turn(5*p)+.1f*Turn(7*p);});
            w.Struck(0,.3f,2600,640,.03f,1,1530,.03f,.7f).Hiss(0,.0006f,.012f,800,4600,.14f);
            return w.Hp(120).Peak(900,1.4f,.6f).Room(.25f).Finish(.13f,.02f);
        });
        Add("squeak",4,20,.6f,v=>{
            // A rubber toy: air pressed out through the reed, and a smaller breath back in.
            var w=new Wave(.44f,Seed("squeak",v));float f=1050+130*v;
            Func<float,float> reed=p=>.7f*Turn(p)+.3f*Turn(2*p)+.22f*Turn(3*p)+.1f*Turn(4*p);
            w.Note(.004f,.17f,u=>f*(1+.62f*Arch(u*.8f)+.02f*Sin(u*96)),u=>Clamp(u*10)*Clamp((1-u)*5),.3f,reed);
            w.Note(.215f,.13f,u=>f*(1.34f-.5f*u+.025f*Sin(u*80)),u=>Arch(u),.15f,reed);
            w.Swell(0,.18f,.4f,1800,6200,.05f).Swell(.2f,.17f,.5f,1500,5200,.04f);
            return w.Hp(500).Room(.2f).Finish(.09f);
        });
        Add("phone_ring",1,45,.7f,v=>{
            // One clapper between two brass cups a third apart, twice. Each blow lands in step with the ring before it, so neither cup cancels itself out.
            var w=new Wave(1.75f,Seed("phonering",v));
            for(int b=0;b<2;b++)for(int i=0;i<11;i++){
                float t=.64f*b+.0385f*i,f=i%2==0?1169:1481,g=(i==0?1:.8f)*w.r.R(.9f,1.1f);
                w.Ring(t,f,.5f,.1f*g).Ring(t,f*2.74f,.26f,.055f*g).Ring(t,f*5.1f,.1f,.025f*g).Struck(t,.05f*g,2400,430,.03f,1,910,.02f,.7f).Hiss(t,.0004f,.005f,1800,7000,.04f);
            }
            return w.Room(.25f).Finish(.11f,.04f);
        });
        Add("dial_tone",1,6,.5f,v=>{
            var w=new Wave(1.6f,Seed("dialtone",v));
            w.Struck(0,.25f,2200,840,.016f,1,1900,.012f,.6f);
            foreach(float f in new[]{350f,440})w.Note(.09f,1.48f,_=>f,u=>Clamp(u*70)*Clamp((1-u)*40),.12f,p=>Turn(p)+.12f*Turn(2*p)+.07f*Turn(3*p));
            return w.Swell(.09f,1.48f,.5f,600,3000,.006f).Hp(280).Lp(3300).Finish(.05f);
        });
        Add("phone_hangup",3,16,.65f,v=>{
            // Handset against its cradle, one end first. The bell inside minds.
            var w=new Wave(.7f,Seed("phonehangup",v));float k=1+.05f*(v-1),b=.05f+.018f*v;
            w.Struck(0,.42f,2000,247*k,.045f,.5f,482*k,.045f,1,905*k,.032f,.9f,1690*k,.02f,.7f).Hiss(0,.0008f,.015f,700,4200,.18f);
            w.Struck(b,.5f,2200,221*k,.05f,.5f,437*k,.05f,1,820*k,.034f,.9f,1540*k,.022f,.7f).Hiss(b,.0008f,.018f,700,4600,.22f).Struck(b+.03f,.12f,2600,1180*k,.018f,1);
            w.Ring(b+.002f,1175,.5f,.028f).Ring(b+.002f,1480,.42f,.022f).Ring(b+.002f,3220,.2f,.01f);
            return w.Low(420f,.4f).Room(.25f).Finish(.11f,.02f);
        });
        Add("coin_drop",3,16,.6f,v=>{
            // In at the slot, down the chute, onto the others.
            var w=new Wave(1.05f,Seed("coindrop",v));float t=.09f,f=w.r.R(3300,3900);
            w.Swell(0,.09f,.7f,2600,7600,.05f).Struck(0,.1f,6000,f*.8f,.04f,1,f*1.31f,.03f,.7f);
            for(int i=0;i<5;i++){
                float g=w.r.R(.6f,1);
                w.Struck(t,.17f*g,8000,f,.06f,1,f*1.49f,.05f,.7f,f*2.1f,.03f,.4f).Struck(t,.16f*g,1700,610+45*(i%3),.03f,1,1330,.024f,.7f);
                t+=(.1f-.013f*i)*w.r.R(.85f,1.15f);
            }
            t+=.05f;w.Struck(t,.3f,1500,232,.07f,.6f,486,.07f,1,1010,.04f,.7f).Glide(t,.05f,150,95,.25f,4);
            for(int i=0;i<4;i++){float q=w.r.R(3200,5200);w.Struck(t+.004f+i*.036f,.2f*(1-.22f*i),9000,q,.13f,1,q*1.48f,.1f,.6f);}
            return w.Low(420f,.5f).Room(.2f).Finish(.085f,.02f);
        });
        Add("gumball",3,18,.6f,v=>{
            // Crank, one ball let go, round and round the spiral, into the little door.
            var w=new Wave(1.8f,Seed("gumball",v));float t=0;
            for(int i=0;i<6;i++){w.Struck(t,.3f,2600,560+20*(i%2),.028f,1,1360,.026f,.8f,2480,.016f,.5f).Hiss(t,.0006f,.009f,900,4600,.13f);t+=.064f+w.r.R(0,.012f);}
            t+=.05f;w.Struck(t,.28f,2400,930,.03f,1,2140,.02f,.6f);
            float gap=.088f,at=t+.05f,stop=t+.86f+.05f*v;
            w.Swell(at,stop-at,.75f,700,2600,.05f,1100,3600);
            while(at<stop){float u=(at-t)/(stop-t);w.Struck(at,.1f+.08f*u,3200,(1240+90*v)*(1+.35f*u),.022f,1,(2550+90*v)*(1+.3f*u),.016f,.6f);at+=gap*w.r.R(.88f,1.12f);gap=MathF.Max(.024f,gap*.91f);}
            for(int i=0;i<3;i++)w.Struck(stop+.03f+.075f*i,.46f*(1-.33f*i),2300,318,.05f,.6f,705,.055f,1,1490,.035f,.8f,2700,.02f,.5f).Hiss(stop+.03f+.075f*i,.0008f,.014f,800,4600,.16f*(1-.33f*i));
            return w.Low(480f,.5f).Room(.25f).Finish(.09f,.02f);
        });
        Add("ride_jingle",1,34,.6f,v=>{
            // Four bars of three in exactly four seconds. The last beat is empty, so it can go round again. The F tine has been bent for years.
            var w=new Wave(4,Seed("ridejingle",v));const float step=1/6f;
            int[] tune={88,0,84,86,91,0, 93,0,0,89,84,0, 86,83,89,0,95,91, 88,0,84,0,0,0};
            int[] bass={60,0,67,0,67,0, 65,0,69,0,72,0, 67,0,71,0,74,0, 60,0,67,0,0,0};
            void Tine(float t,float f,float g){
                w.Ring(t,f,.62f,g).Ring(t,f*2.003f,.3f,.3f*g).Ring(t,f*5.4f,.09f,.28f*g).Hiss(t,.0004f,.004f,2600,8000,.16f*g);
            }
            for(int i=0;i<24;i++){
                float t=.002f+i*step+w.r.R(0,.007f);
                if(tune[i]>0)Tine(t,Midi(tune[i])*(tune[i]==89?.982f:1),.2f*w.r.R(.85f,1.1f));
                if(bass[i]>0)Tine(t,Midi(bass[i]+12),(i%6==0?.12f:.07f));
            }
            // The clockwork that turns it.
            w.Swell(0,4,.5f,900,3000,.004f);for(int i=0;i<48;i++)w.Struck(.01f+i/12f,.016f,3000,1650,.012f,1,2700,.009f,.6f);
            w.Hp(420).Peak(2100,1.2f,.5f).Lp(7200).Finish(.07f);
            Array.Resize(ref w.d,4*w.sr);return w;       // Finish trims the quiet end, but the bar has to stay whole
        });
        Add("fortune_chime",2,18,.6f,v=>{
            // Whole tones have no home key, which is all the mystery a cabinet needs.
            var w=new Wave(2.9f,Seed("fortunechime",v));int[] n=v==0?new[]{92,88,90,84,86,80,82,76}:new[]{76,82,80,86,84,90,94,88};float t=0;
            for(int i=0;i<8;i++){float q=Midi(n[i]);w.Ring(t,q,1.7f,.13f,.002f).Ring(t,q*1.004f,1.6f,.09f,.002f).Ring(t,q*2.76f,.5f,.035f);t+=.085f+.012f*i;}
            foreach(float f in new[]{Midi(64),Midi(70),Midi(74)})w.Note(.5f,2.3f,_=>f,u=>Arch(u)*Arch(u),.035f,p=>Turn(p)+.3f*Turn(2*p));
            w.Shape(x=>.8f+.2f*Sin(x*6.2832f*5.5f));
            return w.Room(.45f,2.2f).Finish(.075f,.2f);
        });
    }

    // ---------- playing the fool ----------
    // Four remarks made through a kazoo: note, then length in seconds.
    static readonly float[][] remarks={
        new[]{64,.17f,66,.11f,69,.25f,61,.13f,62,.13f,71,.46f},
        new[]{68,.24f,70,.1f,65,.24f,63,.12f,66,.12f,58,.56f},
        new[]{62,.1f,65,.1f,63,.19f,67,.1f,70,.1f,66,.22f,72,.13f,61,.42f},
        new[]{69,.32f,64,.1f,67,.1f,65,.1f,73,.15f,60,.58f}};
    static void Fooling(){
        Add("kazoo",4,34,.7f,v=>{
            var tune=remarks[v];float total=0;for(int i=1;i<tune.Length;i+=2)total+=tune[i];
            var w=new Wave(total+.1f,Seed("kazoo",v));int at=0;float p=0,f=Midi(tune[0])*.84f;Svf paper=default;paper.Set(3100,1.1f,w.sr);
            for(int k=0;k<tune.Length;k+=2){
                int n=(int)(tune[k+1]*w.sr);float goal=Midi(tune[k]),len=tune[k+1];bool last=k+2==tune.Length;
                for(int i=0;i<n;i++){
                    float t=i/(float)w.sr;
                    // Hummed, not fingered: every note is slid into, long ones wobble and the last one gives up.
                    f+=(goal-f)*(1-Exp(-1/(.014f*w.sr)));
                    float now=f*(1+.013f*Sin(6.2832f*6.1f*t)*Clamp((t-.12f)*8)-(last?.13f*MathF.Pow(Clamp((t-len*.68f)/(len*.32f)),2):0));
                    p+=now/w.sr;p-=MathF.Floor(p);
                    float s=Turn(p)+.35f*Turn(2*p),e=Clamp(t*75)*Clamp((len-t)*(last?16:55));e=.12f*Clamp(t*400+(k>0?1:0))*Clamp((len-t)*400+(last?0:1))+.88f*e;
                    // The skin only rattles while the air pushes it outwards.
                    float open=MathF.Max(0,s);paper.Run(w.r.N()*open*open);
                    w.d[at+i]+=e*(.2f*MathF.Tanh(5*s+1.1f)+.12f*MathF.Tanh(14*(s-.55f))+.3f*paper.band);
                }
                at+=n;
            }
            return w.Hp(620).Peak(1050,1.8f,1.3f).Peak(2700,1.8f,2.2f).Lp(6400).Finish(.13f,.02f);
        });
        Add("burp",4,22,.7f,v=>{
            var len=new[]{.34f,.62f,.95f,1.35f}[v];var w=new Wave(len+.12f,Seed("burp",v));float f=92-7*v;float a=w.r.R(0,6);
            w.Throat(0,len,u=>f*(1.12f+.3f*Arch(u*1.3f)-.34f*u+.1f*Sin(u*len*39+a)),u=>Clamp(u*len*40)*Clamp((1-u)*5)*(.72f+.28f*Sin(u*len*118+a)),v%2==0?"0oAaA0":"uoaAo0",.6f,.94f,.5f,.11f,1700,.42f);
            w.Hiss(0,.003f,.03f,250,1600,.12f).Swell(len*.6f,len*.4f,.4f,300,1700,.05f);
            return w.Peak(520,1.4f,.7f).Low(170f,.6f).Drive(1.5f).Room(.25f).Finish(.14f,.015f);
        });
        Add("raspberry",4,22,.65f,v=>{
            // Lips meeting thirty odd times a second, with a tongue in the way.
            float len=new[]{.55f,.85f,.42f,1.15f}[v],t=.002f;var w=new Wave(len+.12f,Seed("raspberry",v));float drift=0;
            while(t<len){
                float u=t/len,g=Clamp(u*12)*Clamp((1-u)*4+.12f)*w.r.R(.7f,1.05f);drift+=.35f*(w.r.N()-.4f*drift);
                float beat=(47-4*v)*(1-.42f*u+(v==1?.28f*Arch(u*2):0))*(1+.1f*drift);
                w.Glide(t,.7f/beat,310,150,.5f*g,3,.0012f,.5f).Hiss(t,.0012f,.55f/beat,420,3400,.42f*g);
                t+=1/beat;
            }
            return w.Swell(0,len,.4f,1500,5200,.035f).Peak(760,1.5f,.7f).Drive(1.3f).Room(.2f).Finish(.13f,.012f);
        });
        Add("giggle",4,22,.6f,v=>{
            var w=new Wave(1.35f,Seed("giggle",v));float f=new[]{330f,265,410,172}[v],t=.004f,size=new[]{1.18f,1.1f,1.28f,1}[v];int n=5+v%3;
            for(int i=0;i<n;i++){
                float len=.088f,top=f*(1.16f-.055f*i+(i==1?.12f:0))*w.r.R(.97f,1.04f),g=1-.09f*i;
                w.Hiss(t,.008f,.035f,900*size,4200,.09f*g);
                w.Throat(t+.022f,len,u=>top*(1.05f+.12f*Arch(u)-.2f*u),u=>Clamp(u*9)*Clamp((1-u)*3.5f),v==3?"0A0":i%2==0?"iei":"ei0",.4f*g,size,.32f,.02f,2300);
                t+=.142f-.006f*i+(i==n-2?.07f:0);
            }
            // Getting the breath back.
            w.Swell(t+.02f,.24f,.7f,900,3800,.05f,1400,4800);
            return w.Hp(140).Room(.2f).Finish(.1f,.02f);
        });
        Add("clap_big",3,38,.8f,v=>{
            // Cupped hands, meant.
            var w=new Wave(.42f,Seed("clapbig",v));float k=1+.06f*(v-1);
            w.Hiss(0,.0004f,.03f,600,5600,.55f).Hiss(.003f,.0006f,.075f,380,1900,.5f).Glide(0,.075f,330*k,170,.55f,4,.001f).Struck(0,.32f,2100,610*k,.036f,1,1180*k,.024f,.7f);
            w.Hiss(.02f,.01f,.24f,350,2200,.07f);
            return w.Low(230f,.6f).Room(.75f,1.7f).Finish(.19f,.02f);
        });
        Add("party_horn",3,30,.7f,v=>{
            // Blown out to its full length, held, and then the paper curls back on itself.
            var w=new Wave(1.15f,Seed("partyhorn",v));float f=new[]{392f,440,349}[v],len=.8f+.1f*v;
            w.Note(0,len,u=>f*(.7f+.3f*Clamp(u*6)+.012f*Sin(u*len*150)-.4f*MathF.Pow(Clamp((u-.8f)*5),1.5f)),u=>Clamp(u*22)*Clamp((1-u)*7)*(.84f+.16f*Sin(u*len*6.2832f*27)),.3f,p=>{float s=Turn(p);return MathF.Tanh(6*s+1.6f)*.6f+.4f*MathF.Tanh(12*(s-.6f));});
            w.Swell(0,len*.95f,.2f,1400,5600,.06f).Grains(0,.14f,26,1500,6200,.0015f,.006f,.3f,.5f).Grains(len*.82f,.2f,22,1500,5600,.0015f,.006f,.22f,.4f);
            return w.Hp(560).Peak(1250,1.7f,1.3f).Peak(2900,2,1.4f).Lp(6400).Room(.25f).Finish(.14f,.02f);
        });
        Add("finger_snap",4,18,.6f,v=>{
            var w=new Wave(.2f,Seed("fingersnap",v));float k=1+.07f*(v-1.5f),t=.022f;
            w.Swell(0,.026f,.8f,1800,6200,.05f);
            w.Struck(t,.55f,4200,1720*k,.022f,1,2540*k,.018f,.8f,860*k,.02f,.35f).Hiss(t,.0003f,.009f,1300,6400,.45f).Glide(t,.02f,620,380,.16f,3,.001f);
            return w.Hp(300).Room(.6f,1.2f).Finish(.1f);
        });
        Add("sneeze",3,36,.75f,v=>{
            // Two false starts, each higher than the last, and then all of it at once.
            var w=new Wave(1.75f,Seed("sneeze",v));float f=new[]{150f,235,190}[v],size=new[]{1f,1.17f,1.08f}[v],t=0;int tries=v==2?1:2;
            for(int i=0;i<tries;i++){
                float top=f*(1.05f+.22f*i);
                w.Swell(t,.27f,.7f,700,3600,.12f,1100,4600).Throat(t+.05f,.2f,u=>top*(1+.3f*u),u=>Arch(u),"0Aa",.16f,size,.6f,.02f,1600);
                t+=.36f+.05f*i;
            }
            t+=.05f;
            w.Hiss(t,.006f,.07f,2300,8200,.6f).Hiss(t+.03f,.004f,.26f,600,5200,.5f,400,2400);
            w.Throat(t+.05f,.36f,u=>f*(2.05f-1.1f*u),u=>Clamp(u*22)*Exp(-1.6f*u)*Clamp((1-u)*5),"iyuu",.62f,size,.7f,.04f,2300);
            w.Grains(t+.02f,.25f,26,1500,6000,.0015f,.005f,.2f);
            return w.Low(180f,.6f).Room(.4f,1.4f).Finish(.17f,.03f);
        });
        Add("applause",2,45,.6f,v=>{
            // Seven people. Everybody has a pair of hands, a tempo and a different idea of when to stop.
            var w=new Wave(3,Seed("applause",v));
            for(int who=0;who<7;who++){
                float k=w.r.R(.72f,1.35f),near=w.r.R(.45f,1),gap=w.r.R(.185f,.29f),t=.02f+w.r.R(0,.32f),stop=1.7f+.95f*w.r.U();
                var hands=new Wave(.13f,Seed("hands",v*7+who));
                hands.Hiss(0,.0004f,.022f,750*k,5000*k,.5f).Hiss(.0025f,.0006f,.05f,560*k,2300*k,.34f).Struck(0,.2f,2300,930*k,.02f,1,1640*k,.013f,.6f);
                while(t<stop){w.Mix(hands,t,near*w.r.R(.7f,1.05f)*(t>stop-.6f?.6f:1));t+=gap*w.r.R(.93f,1.08f);}
            }
            return w.Low(500f,.6f).Room(.6f,1.8f).Finish(.12f,.05f);
        });
    }

    // ---------- the statue and its tenants ----------
    static void Pigeons(){
        Add("pigeon_coo",3,22,.6f,v=>{
            // Up, a long roll in the throat, and a full stop.
            var w=new Wave(1.55f,Seed("pigeoncoo",v));float f=335+28*v;Func<float,float> breast=p=>Turn(p)+.2f*Turn(2*p)+.07f*Turn(3*p);
            w.Note(.004f,.2f,u=>f*(.94f+.14f*u),u=>Arch(u),.2f,breast);
            float roll=.62f+.07f*v;w.Note(.27f,roll,u=>f*(1.16f+.09f*Arch(u)-.12f*u),u=>MathF.Pow(Arch(MathF.Pow(u,.7f)),.7f)*(.56f+.44f*Sin(u*roll*6.2832f*23)),.34f,breast);
            w.Note(.36f+roll,.3f,u=>f*(1.05f-.16f*u),u=>Arch(MathF.Pow(u,.7f)),.24f,breast);
            return w.Swell(.2f,.9f,.4f,350,1300,.018f).Room(.3f,1.4f).Finish(.075f,.02f);
        });
        Add("pigeon_wings",3,34,.65f,v=>{
            // Clapping off the ledge, then only the whistle of the feathers as it gets away.
            var w=new Wave(1.6f,Seed("pigeonwings",v));float t=0;int n=13+v;
            for(int i=0;i<n;i++){
                float u=i/(float)n,g=(1-u)*(1-.35f*u);
                w.Hiss(t,.0012f,.03f,420,3600,.42f*g).Swell(t,.07f,.35f,260,2000,.24f*g,380,2800);
                w.Note(t+.012f,.05f,x=>(1500+90*v)*(1+.12f*x),x=>Arch(x),.05f*(.4f+.6f*Arch(u)),p=>Turn(p)+.2f*Turn(2*p));
                t+=(.082f+.03f*u)*w.r.R(.93f,1.07f);
            }
            return w.Low(260f,.6f).Room(.35f,1.6f).Finish(.12f,.04f);
        });
        Add("jar_slosh",3,14,.6f,v=>{
            // Liquid thrown from one side of the glass to the other and back.
            var w=new Wave(.95f,Seed("jarslosh",v));
            for(int i=0;i<3;i++){float t=.02f+.23f*i,g=1-.28f*i;w.Swell(t,.22f,.35f,380,2100,.24f*g,650,3000,.9f).Hiss(t+.07f,.006f,.05f,260,1100,.14f*g);}
            for(int i=0;i<18;i++){float t=.05f+.72f*w.r.U(),f=w.r.Log(430,1250);w.Glide(t,.05f+.02f*w.r.U(),f,f*1.4f,.2f*w.r.R(.3f,1)*(1-.8f*t),3,.003f);}
            w.Peak(1180+70*v,5,.8f).Struck(.09f,.05f,5200,2140+60*v,.16f,1,3560,.12f,.6f);
            return w.Room(.15f).Finish(.08f,.02f);
        });
    }
}
