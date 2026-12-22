using System;
using System.Collections.Generic;

// Sounds that run for as long as something lasts. Every slow movement inside a loop completes a whole number
// of turns and every filter is run in first, so the end meets the beginning.
public static class SynthLoops {
    public const int Rate=22050;
    static float Sin(float x)=>MathF.Sin(x);
    static float Clamp(float x)=>x<0?0:x>1?1:x;
    static float Smooth(float x){x=Clamp(x);return x*x*(3-2*x);}
    // A closed random curve.
    sealed class Drift {
        readonly float[] p;
        public Drift(Rnd r,int n,float lo,float hi){p=new float[n];for(int i=0;i<n;i++)p[i]=r.R(lo,hi);}
        public float At(float u){float x=(u-MathF.Floor(u))*p.Length;int i=(int)x%p.Length;float f=x-MathF.Floor(x);return p[i]+(p[(i+1)%p.Length]-p[i])*Smooth(f);}
    }
    public static readonly Dictionary<string,Func<Wave>> All=new Dictionary<string,Func<Wave>>{
        {"engine_idle",()=>Engine(2.8f,_=>760,.12f,3,Rate,true).Settle(.16f)},
        {"engine_cruise",()=>Engine(2.2f,_=>2100,.28f,4,Rate,true).Settle(.16f)},
        {"engine_pull",()=>Engine(2.2f,_=>2100,1,5,Rate,true).Settle(.19f)},
        {"skid",Skid},{"road",()=>Road(false)},{"loose",()=>Road(true)},{"siren",Siren},
        {"wind",Wind},{"traffic",Traffic},{"crickets",Crickets},{"sea",Sea},{"rain",Rain}};

    // A 90 degree V6: six uneven pulses in every two turns of the crank, sent down a long pipe into a tired muffler.
    // load opens the throttle: brighter, rougher, more intake roar.
    public static Wave Engine(float seconds,Func<float,float> rpm,float load,int seed,int sr,bool loop=false){
        int cycles=0,n=(int)(seconds*sr);
        if(loop){cycles=Math.Max(2,(int)MathF.Round(seconds*rpm(0)/120));n=(int)MathF.Round(cycles*120f/rpm(0)*sr);}
        var w=new Wave(n/(float)sr+.0001f,seed,sr);if(w.d.Length!=n)w.d=new float[n];
        var r=w.r;
        var noise=new float[n];for(int i=0;i<n;i++)noise[i]=r.N();
        float[] at={0,.151f,.334f,.482f,.667f,.816f},body={1,.86f,1.06f,.9f,1.12f,.94f};
        int fires=cycles>0?cycles*6:4096;var luck=new float[fires];
        float uneven=.16f-.1f*load;for(int i=0;i<fires;i++)luck[i]=1+uneven*r.N();
        int pipe=(int)(.0128f*sr),tail=(int)(.0041f*sr);
        var a=new float[pipe];var b=new float[tail];int pa=0,pb=0;
        float la=0,lb=0,push=0,air=0,phase=0,tick=0,last=0;int next=0,count=0;
        Svf muffler=default,intake=default,hiss=default,rattle=default;
        muffler.Set(760+1500*load,.75f,sr);intake.Set(430+260*load,1.3f,sr);hiss.Set(1700,.6f,sr);rattle.Set(3300,2.2f,sr);
        float fallPush=MathF.Exp(-1/(sr*(.0021f+.0009f*(1-load)))),fallAir=MathF.Exp(-1/(sr*.0062f)),fallTick=MathF.Exp(-1/(sr*.0009f));
        for(int pass=loop?0:1;pass<2;pass++){
            phase=0;next=0;count=0;
            for(int i=0;i<n;i++){
                if(loop)phase=cycles*(i/(float)n);
                else phase+=rpm(i/(float)n)/120f/sr;
                float turn=phase-MathF.Floor(phase);
                int whole=(int)phase;
                while(whole*6+next%6>=0&&phase>=next/6+at[next%6]){
                    float g=body[next%6]*luck[next%fires];
                    push+=g;air+=g*.8f;tick+=.6f+.4f*luck[(next*7+3)%fires];next++;
                }
                push*=fallPush;air*=fallAir;tick*=fallTick;
                float x=push-last;last=push;                       // pressure edge
                float raw=push*.55f+x*(1.6f+3.4f*load)+noise[i]*push*(.08f+.22f*load);
                // Two reflections: tailpipe and downpipe.
                float ra=a[pa],rb=b[pb];
                la+=.38f*(ra-la);lb+=.5f*(rb-lb);
                float into=raw-.5f*la-.34f*lb;
                a[pa]=into;b[pb]=into;if(++pa>=pipe)pa=0;if(++pb>=tail)pb=0;
                muffler.Run(into);
                intake.Run(noise[(i*3+11)%n]);hiss.Run(noise[(i+n/3)%n]);rattle.Run(noise[(i+n/2)%n]);
                float y=muffler.low*.8f+intake.band*air*(.07f+.5f*load)+hiss.band*(.012f+.04f*load)*(.5f+air)+rattle.band*tick*(.085f+.03f*load);
                if(pass==1)w.d[i]=y;
            }
        }
        w.round=loop;
        return w.Hp(34).Peak(118,1.1f,.4f).Peak(290,1.2f,.7f+.4f*load).Peak(620,1.3f,.5f+.4f*load).Low(170,.42f).Drive(1.1f+1.1f*load);
    }
    static Wave Skid(){
        const float len=2.4f;var w=new Wave(len,61,Rate){round=true};var r=w.r;int n=w.d.Length;
        var bend=new Drift(r,34,-.055f,.055f);var gate=new Drift(r,21,.55f,1);
        // Close the phase exactly after one loop.
        double sum=0;for(int i=0;i<n;i++)sum+=840*(1+bend.At(i/(float)n))/Rate;
        double fix=Math.Round(sum)/sum,p=0;
        for(int i=0;i<n;i++){
            float u=i/(float)n;p+=840*(1+bend.At(u))/Rate*fix;double q=p-Math.Floor(p);
            float s=Sin(6.2832f*(float)q);
            w.d[i]=gate.At(u)*(.2f*MathF.Tanh(2.2f*s)+.05f*Sin(18.85f*(float)q));
        }
        var hiss=new Wave(len,62,Rate){round=true};for(int i=0;i<n;i++)hiss.d[i]=.3f*r.N();
        hiss.Hp(500).Lp(3300);
        return w.Mix(hiss,0,.55f).Hp(420).Peak(1700,2,.4f).Settle(.13f);
    }
    static Wave Road(bool loose){
        const float len=4.6f;var w=new Wave(len,loose?72:71,Rate){round=true};int n=w.d.Length;var r=w.r;
        var amp=new Drift(r,loose?60:26,loose?.45f:.75f,1);
        for(int i=0;i<n;i++)w.d[i]=r.N()*amp.At(i/(float)n);
        w.Lp(loose?1500:430,.6f).Hp(loose?110:55);
        if(loose){
            var stones=new Wave(len+.05f,73,Rate);
            for(int k=0;k<300;k++)stones.Grains(len*r.U(),.004f,1,900,5200,.003f,.012f,1.1f,.2f,1.6f);
            w.Mix(stones.Fold(n),0,1);
        }
        return w.Settle(.12f);
    }
    static Wave Siren(){
        // One slow wail, up fast and down slow, heard through a roof speaker.
        const float len=4.2f;var w=new Wave(len,81,Rate){round=true};int n=w.d.Length;
        float F(float u)=>u<.36f?620+830*Smooth(u/.36f):1450-830*MathF.Pow((u-.36f)/.64f,.8f);
        double sum=0;for(int i=0;i<n;i++)sum+=F(i/(float)n)/Rate;
        double fix=Math.Round(sum)/sum,p=0;
        for(int i=0;i<n;i++){p+=F(i/(float)n)/Rate*fix;float s=Sin(6.2832f*(float)(p-Math.Floor(p)));w.d[i]=.4f*MathF.Tanh(2.1f*s);}
        return w.Hp(480).Peak(1300,1.2f,.7f).Lp(3600).Settle(.13f);
    }
    static Wave Wind(){
        const float len=17;var w=new Wave(len,91,Rate){round=true};int n=w.d.Length;var r=w.r;
        var gust=new Drift(r,7,.25f,1);var flutter=new Drift(r,41,.8f,1);var tone=new Drift(r,9,260,720);
        var noise=new float[n];for(int i=0;i<n;i++)noise[i]=r.N();
        Svf f=default,g=default;
        for(int pass=0;pass<2;pass++)for(int i=0;i<n;i++){
            float u=i/(float)n;
            if((i&63)==0){float c=tone.At(u);f.Set(c*.5f,.7f,Rate);g.Set(c,1.6f,Rate);}
            f.Run(noise[i]);g.Run(noise[(i+n/2)%n]);
            w.d[i]=gust.At(u)*flutter.At(u)*(f.low*1.1f+.3f*g.band);
        }
        return w.Hp(70).Settle(.1f);
    }
    static Wave Traffic(){
        // A road a few blocks off. Four cars drift through, none of them close.
        const float len=19;var w=new Wave(len,95,Rate){round=true};int n=w.d.Length;var r=w.r;
        var noise=new float[n];for(int i=0;i<n;i++)noise[i]=r.N();
        float[] at={.08f,.34f,.55f,.82f},wide={.055f,.075f,.05f,.065f},loud={.8f,1,.55f,.75f};
        Svf f=default;
        for(int pass=0;pass<2;pass++)for(int i=0;i<n;i++){
            float u=i/(float)n,e=.3f;
            for(int k=0;k<4;k++){float dist=u-at[k];dist-=MathF.Round(dist);e+=loud[k]*MathF.Exp(-dist*dist/(2*wide[k]*wide[k]));}
            if((i&63)==0)f.Set(110+230*e,.7f,Rate);
            f.Run(noise[i]);w.d[i]=f.low*(.35f+.65f*e);
        }
        return w.Hp(45).Settle(.09f);
    }
    static Wave Crickets(){
        const float len=13;var w=new Wave(len+.3f,97,Rate);var r=w.r;int n=(int)(len*Rate);
        float[] tone={4130,4480,3890,4300},rate={2.31f,1.77f,2.62f,1.38f},loud={.5f,.32f,.22f,.4f};
        for(int c=0;c<4;c++){
            int calls=(int)MathF.Round(len*rate[c]);var mood=new Drift(r,5,-.5f,1);
            for(int k=0;k<calls;k++){
                float t=len*(k+.12f*r.N())/calls;if(t<0)t+=len;
                float g=loud[c]*Clamp(mood.At(t/len)*1.6f);
                if(g<.03f)continue;
                for(int s=0;s<3+c%2;s++){
                    int a=(int)((t+s*.031f)*Rate),m=(int)(.019f*Rate);float f=tone[c]*(1+.004f*s);
                    for(int i=0;i<m&&a+i<w.d.Length;i++){float e=Sin(MathF.PI*i/m);w.d[a+i]+=g*e*e*Sin(6.2832f*f*i/Rate);}
                }
            }
        }
        w.Fold(n);
        // Damp night air underneath so the insects do not hang in silence.
        var air=new Wave(len,98,Rate){round=true};if(air.d.Length!=n)air.d=new float[n];for(int i=0;i<n;i++)air.d[i]=r.N();air.Lp(420).Hp(80);
        return w.Mix(air,0,.09f).Settle(.045f);
    }
    static Wave Sea(){
        const float len=21;var w=new Wave(len,101,Rate){round=true};int n=w.d.Length;var r=w.r;
        var noise=new float[n];for(int i=0;i<n;i++)noise[i]=r.N();
        float[] at={.05f,.31f,.52f,.78f},loud={1,.7f,.9f,.6f};
        Svf body=default,foam=default;
        for(int pass=0;pass<2;pass++)for(int i=0;i<n;i++){
            float u=i/(float)n,swell=.16f,wash=.05f;
            for(int k=0;k<4;k++){
                float x=u-at[k];x-=MathF.Floor(x);                  // time since this wave broke, in loops
                float before=1-x;
                swell+=loud[k]*(x<.12f?MathF.Exp(-x*26):before<.09f?Smooth(1-before/.09f):0);
                wash+=loud[k]*(x<.16f?Smooth(x/.02f)*MathF.Exp(-x*21):0);
            }
            if((i&63)==0){body.Set(140+520*swell,.6f,Rate);foam.Set(1500+1900*wash,.5f,Rate);}
            body.Run(noise[i]);foam.Run(noise[(i+n/3)%n]);
            w.d[i]=body.low*swell+.24f*foam.band*wash;
        }
        return w.Hp(45).Settle(.1f);
    }
    static Wave Rain(){
        const float len=8.5f;var w=new Wave(len,105,Rate){round=true};int n=w.d.Length;var r=w.r;
        var veil=new Drift(r,11,.75f,1);
        for(int i=0;i<n;i++)w.d[i]=r.N()*veil.At(i/(float)n)*.3f;
        w.Hp(700,.6f).Lp(5200,.6f);
        var drops=new Wave(len+.1f,106,Rate);
        for(int k=0;k<900;k++)drops.Grains(len*r.U(),.003f,1,700,5600,.002f,.012f,1,.2f,2.2f);
        for(int k=0;k<120;k++){float t=len*r.U(),f=r.Log(500,1300);drops.Glide(t,.035f,f,f*1.35f,.14f*r.U(),3,.002f);}
        var low=new Wave(len,107,Rate){round=true};for(int i=0;i<n;i++)low.d[i]=r.N();low.Lp(300).Hp(90);
        return w.Mix(drops.Fold(n),0,.5f).Mix(low,0,.3f).Settle(.085f);
    }
}
