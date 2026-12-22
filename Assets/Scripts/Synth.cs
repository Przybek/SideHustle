using System;
using System.Collections.Generic;

// The whole sound workshop in plain C#. No engine calls in here, so everything runs on a background thread
// and the same source can be compiled into a small console program that writes WAV files for inspection.
public sealed class Rnd {
    uint s;
    public Rnd(int seed){s=(uint)seed*2654435761u^0x9E3779B9u;if(s==0)s=1;for(int i=0;i<4;i++)U();}
    public float U(){s^=s<<13;s^=s>>17;s^=s<<5;return (s>>8)*(1f/16777216f);}
    public float N()=>U()*2-1;
    public float R(float a,float b)=>a+(b-a)*U();
    public float Log(float a,float b)=>a*MathF.Pow(b/a,U());
    public int Pick(int n)=>(int)(U()*n)%n;
}
// State variable filter. Stable while its cutoff moves, which matters for sweeps.
public struct Svf {
    float a1,a2,a3,k,s1,s2;
    public float low,band,high;
    public Svf Set(float f,float q,int sr){
        float g=MathF.Tan(MathF.PI*Math.Min(f,sr*.46f)/sr);
        k=1/q;a1=1/(1+g*(g+k));a2=g*a1;a3=g*a2;return this;
    }
    public void Run(float x){
        x+=1e-18f;                                  // keeps ringing-out filters clear of slow denormal numbers
        float v3=x-s2,v1=a1*s1+a2*v3,v2=s2+a2*s1+a3*v3;
        s1=2*v1-s1;s2=2*v2-s2;low=v2;band=v1*k;high=x-k*v1-v2;
    }
}
public sealed class Wave {
    public const int Hz=44100;
    public float[] d;
    public readonly int sr;
    public readonly Rnd r;
    public Wave(float seconds,int seed,int rate=Hz){sr=rate;d=new float[(int)(seconds*rate)];r=new Rnd(seed);}
    public float Seconds=>d.Length/(float)sr;
    int At(float t)=>Math.Max(0,(int)(t*sr));
    // Per-sample multiplier that falls 60 dB in the given time.
    float Fall(float t60)=>MathF.Exp(-6.9078f/(Math.Max(.0005f,t60)*sr));

    // Band-limited noise with a short attack and an exponential tail. The band can glide.
    public Wave Hiss(float t,float attack,float tail,float lo,float hi,float level,float lo2=0,float hi2=0){
        int a=At(t),na=Math.Max(1,(int)(attack*sr)),n=Math.Min(d.Length-a,na+(int)(tail*sr));
        if(lo2<=0)lo2=lo;if(hi2<=0)hi2=hi;
        Svf h=default,l=default;h.Set(lo,.7f,sr);l.Set(hi,.7f,sr);
        float fall=Fall(tail),env=1,glide=1f/Math.Max(1,n);
        float gain=level*MathF.Sqrt(sr*.5f/Math.Max(60,Math.Min(hi,sr*.45f)-lo))*.8f;
        bool moves=lo2!=lo||hi2!=hi;
        for(int i=0;i<n;i++){
            if(moves&&(i&31)==0){float u=i*glide;h.Set(lo+(lo2-lo)*u,.7f,sr);l.Set(hi+(hi2-hi)*u,.7f,sr);}
            h.Run(r.N());l.Run(h.high);
            float e=i<na?.5f-.5f*MathF.Cos(MathF.PI*i/na):env*=fall;
            d[a+i]+=gain*e*l.low;
        }
        return this;
    }
    // Noise shaped like a breath or a cloth sweep: rises, holds its middle, falls.
    public Wave Swell(float t,float length,float peak,float lo,float hi,float level,float lo2=0,float hi2=0,float q=.7f){
        int a=At(t),n=Math.Min(d.Length-a,(int)(length*sr));
        if(lo2<=0)lo2=lo;if(hi2<=0)hi2=hi;
        Svf h=default,l=default;
        float gain=level*MathF.Sqrt(sr*.5f/Math.Max(60,Math.Min(hi,sr*.45f)-lo))*.8f;
        for(int i=0;i<n;i++){
            float u=i/(float)n;
            if((i&31)==0){h.Set(lo+(lo2-lo)*u,q,sr);l.Set(hi+(hi2-hi)*u,q,sr);}
            h.Run(r.N());l.Run(h.high);
            float e=u<peak?u/peak:(1-u)/(1-peak);
            d[a+i]+=gain*e*e*(3-2*e)*l.low;
        }
        return this;
    }
    // A struck object. Triples of frequency, ring time and strength. Harder contacts excite the upper modes more.
    public Wave Struck(float t,float level,float hard,params float[] modes){
        int a=At(t);
        for(int m=0;m+2<modes.Length;m+=3){
            float f=modes[m]*r.R(.985f,1.015f);
            if(f>sr*.42f)continue;
            float t60=modes[m+1]*r.R(.9f,1.1f),amp=level*modes[m+2]*r.R(.8f,1.2f)/MathF.Sqrt(1+f*f/(hard*hard));
            float w=2*MathF.PI*f/sr,rr=Fall(t60),c=2*rr*MathF.Cos(w),y1=0,y2=-amp*MathF.Sin(w)/rr;
            // Seeded so the ring starts as a clean sine from zero, without a step.
            int n=Math.Min(d.Length-a,(int)(t60*sr));
            int soft=Math.Max(1,(int)(.35f/f*sr));
            for(int i=0;i<n;i++){
                float y=c*y1-rr*rr*y2;y2=y1;y1=y;
                d[a+i]+=i<soft?y*i/soft:y;
            }
        }
        return this;
    }
    // Falling or rising body tone, used for thumps, pops and whoops.
    public Wave Glide(float t,float tail,float f0,float f1,float level,float bend=8,float attack=.002f,float second=0){
        int a=At(t),n=Math.Min(d.Length-a,(int)(tail*sr)),na=Math.Max(1,(int)(attack*sr));
        float ph=0,env=1,fall=Fall(tail),k=1,kf=MathF.Exp(-bend/n);
        for(int i=0;i<n;i++){
            float f=f1+(f0-f1)*k;k*=kf;
            ph+=2*MathF.PI*f/sr;if(ph>MathF.PI*2)ph-=MathF.PI*2;
            env*=fall;
            d[a+i]+=level*env*(i<na?i/(float)na:1)*(MathF.Sin(ph)+second*MathF.Sin(2*ph));
        }
        return this;
    }
    // Many tiny collisions: grit, leaves, coins, paper fibres. Each one is a very short ring.
    public Wave Grains(float t,float length,int count,float lo,float hi,float ringLo,float ringHi,float level,float peak=.2f,float spread=2.2f){
        int a0=At(t);
        for(int g=0;g<count;g++){
            float u=r.U(),e=u<peak?u/peak:MathF.Exp(-3.4f*(u-peak)/(1-peak));
            int a=a0+(int)(u*length*sr);
            float f=r.Log(lo,hi),t60=r.Log(ringLo,ringHi),amp=level*e*MathF.Pow(r.U(),spread)*(r.U()<.5f?-1:1);
            float w=2*MathF.PI*f/sr,rr=Fall(t60),c=2*rr*MathF.Cos(w),y1=0,y2=-amp*MathF.Sin(w)/rr;
            int n=Math.Min(d.Length-a,(int)(t60*sr));
            for(int i=0;i<n;i++){float y=c*y1-rr*rr*y2;y2=y1;y1=y;d[a+i]+=y;}
        }
        return this;
    }
    // Plucked string: a delay line fed with a filtered pick stroke.
    public Wave Pluck(float t,float freq,float length,float level,float bright=.5f,float ring=2.5f,float pick=.18f){
        int a=At(t),n=Math.Min(d.Length-a,(int)(length*sr));
        if(n<=0)return this;
        float period=sr/freq-.5f;int len=(int)period;float frac=period-len;
        if(len<4)return this;
        var line=new float[len+1];
        float lp=0,c=.12f+.86f*bright,sum=0;
        for(int i=0;i<=len;i++){lp+=c*(r.N()-lp);line[i]=lp;sum+=lp;}
        sum/=len+1;
        int comb=Math.Max(1,(int)(len*pick));
        var shaped=new float[len+1];
        for(int i=0;i<=len;i++)shaped[i]=line[i]-sum-.9f*(line[(i+len+1-comb)%(len+1)]-sum);
        float peak=0;foreach(float v in shaped)peak=Math.Max(peak,Math.Abs(v));
        float norm=level/Math.Max(.01f,peak);
        for(int i=0;i<=len;i++)shaped[i]*=norm;
        float loss=MathF.Exp(-6.9078f/(ring*freq)),damp=.5f*(1-bright*.55f),last=0,ap=0,x1=0;
        int p=0;int fade=Math.Min(n/3,(int)(.03f*sr));
        for(int i=0;i<n;i++){
            float x=shaped[p];
            float y=(1-damp)*x+damp*last;last=x;
            // Fractional delay keeps high notes in tune.
            float g=(1-frac)/(1+frac),o=g*(y-ap)+x1;x1=y;ap=o;
            shaped[p]=o*loss;
            if(++p>=len)p=0;
            d[a+i]+=x*(i>n-fade?(n-i)/(float)fade:1)*(i<24?i/24f:1);
        }
        return this;
    }
    // Speech and animals: a glottal pulse train with jitter and breath through a chain of vocal tract resonances.
    // pitch and mouth are functions of 0..1. size below 1 gives a bigger throat.
    public Wave Throat(float t,float length,Func<float,float> pitch,Func<float,float> loud,string mouth,float level,float size=1,float breath=.08f,float rough=.01f,float tilt=1800,float open=.62f){
        int a=At(t),n=Math.Min(d.Length-a,(int)(length*sr));
        if(n<=0)return this;
        float ph=0,f0=100,amp=0,tiltState=0,jit=0,shim=1,prev=0;
        var y1=new float[5];var y2=new float[5];var A=new float[5];var B=new float[5];var C=new float[5];
        float tiltK=1-MathF.Exp(-2*MathF.PI*tilt/sr);
        Svf airy=default;airy.Set(1400,.5f,sr);
        for(int i=0;i<n;i++){
            float u=i/(float)n;
            if((i&31)==0){
                f0=pitch(u);amp=loud(u);
                float w=u*(mouth.Length-1);int k=Math.Min((int)w,mouth.Length-1),k2=Math.Min(k+1,mouth.Length-1);
                float mix=w-k;mix=mix*mix*(3-2*mix);
                var v1=Vowel(mouth[k]);var v2=Vowel(mouth[k2]);
                for(int j=0;j<5;j++){
                    float f=Math.Min((v1[j]+(v2[j]-v1[j])*mix)*size,sr*.44f),bw=(j==0?75:j==1?95:j==2?140:230)*(1+.25f*(size-1));
                    float rad=MathF.Exp(-MathF.PI*bw/sr);
                    C[j]=-rad*rad;B[j]=2*rad*MathF.Cos(2*MathF.PI*f/sr);A[j]=1-B[j]-C[j];
                }
            }
            ph+=f0*(1+jit)/sr;
            if(ph>=1){ph-=1;jit=rough*r.N()*2;shim=1+rough*3*r.N();}
            // Rosenberg pulse, differentiated by the subtraction below.
            float g=ph<open*.66f?.5f-.5f*MathF.Cos(MathF.PI*ph/(open*.66f)):ph<open?MathF.Cos(MathF.PI*.5f*(ph-open*.66f)/(open*.34f)):0;
            float s=(g-prev)*sr/(f0*14f)*shim;prev=g;
            tiltState+=tiltK*(s-tiltState);
            airy.Run(r.N());
            float x=tiltState+breath*airy.band*(.35f+.65f*g)*1.6f;
            for(int j=0;j<5;j++){float y=A[j]*x+B[j]*y1[j]+C[j]*y2[j];y2[j]=y1[j];y1[j]=y;x=y;}
            d[a+i]+=level*amp*x;
        }
        return this;
    }
    static readonly Dictionary<char,float[]> vowels=new Dictionary<char,float[]>{
        {'a',new[]{730f,1090,2440,3400,4300}},{'e',new[]{530f,1840,2480,3500,4400}},{'i',new[]{280f,2250,2990,3600,4500}},
        {'o',new[]{560f,860,2410,3300,4200}},{'u',new[]{310f,870,2240,3200,4200}},{'A',new[]{640f,1190,2390,3400,4300}},
        {'E',new[]{610f,1720,2500,3500,4400}},{'0',new[]{500f,1500,2500,3500,4500}},{'m',new[]{250f,1050,2100,3100,4100}},
        {'w',new[]{290f,640,2200,3200,4100}},{'y',new[]{260f,2150,2900,3500,4400}},{'r',new[]{330f,1150,1500,3100,4000}},
        {'b',new[]{240f,780,2150,3200,4200}},{'d',new[]{260f,1720,2600,3400,4300}},{'g',new[]{250f,1950,2350,3300,4200}},{'n',new[]{270f,1500,2300,3200,4200}}};
    static float[] Vowel(char c)=>vowels.TryGetValue(c,out var v)?v:vowels['0'];

    // ---------- shaping ----------
    // Set for anything that repeats: filters then run once around the loop first, so the seam is inaudible.
    public bool round;
    Svf Tuned(float f,float q){Svf s=default;s.Set(f,q,sr);if(round)for(int i=0;i<d.Length;i++)s.Run(d[i]);return s;}
    public Wave Hp(float f,float q=.7f){var s=Tuned(f,q);for(int i=0;i<d.Length;i++){s.Run(d[i]);d[i]=s.high;}return this;}
    public Wave Lp(float f,float q=.7f){var s=Tuned(f,q);for(int i=0;i<d.Length;i++){s.Run(d[i]);d[i]=s.low;}return this;}
    public Wave Peak(float f,float q,float gain){var s=Tuned(f,q);for(int i=0;i<d.Length;i++){s.Run(d[i]);d[i]+=s.band*gain;}return this;}
    // Keeps only part of everything below f. Small speakers cannot play it and it masks the detail above.
    public Wave Low(float f,float keep){float k=1-MathF.Exp(-2*MathF.PI*f/sr),l=0,l2=0;for(int i=0;i<d.Length;i++){l+=k*(d[i]-l)+1e-18f;l2+=k*(l-l2);d[i]-=(1-keep)*l2;}return this;}
    public Wave Drive(float g){float n=1/MathF.Tanh(g);for(int i=0;i<d.Length;i++)d[i]=MathF.Tanh(d[i]*g)*n;return this;}
    public Wave Mix(Wave o,float t,float gain){int a=At(t);for(int i=0;i<o.d.Length&&a+i<d.Length;i++)d[a+i]+=o.d[i]*gain;return this;}
    public Wave Shape(Func<float,float> f){for(int i=0;i<d.Length;i++)d[i]*=f(i/(float)sr);return this;}
    // A handful of early reflections: enough to sit in a street, too short to hear as an echo.
    public Wave Room(float mix,float size=1){
        var dry=(float[])d.Clone();
        float[] times={.0047f,.0083f,.0131f,.0179f,.0236f,.0311f},gains={.7f,-.55f,.46f,-.36f,.27f,-.2f};
        for(int k=0;k<6;k++){
            int off=(int)(times[k]*size*sr);float g=gains[k]*mix,lp=0;
            for(int i=off;i<d.Length;i++){lp+=.45f*(dry[i-off]-lp)+1e-18f;d[i]+=g*lp;}
        }
        return this;
    }
    // Level by what the ear reacts to, the loudest 50 ms, then round off anything that would clip.
    public Wave Finish(float loud,float fadeOut=.006f){
        Hp(26);
        float peakRms=Loudest(d,sr),g=peakRms>1e-7f?loud/peakRms:0;
        for(int i=0;i<d.Length;i++){
            float x=d[i]*g,m=Math.Abs(x);
            d[i]=m<.6f?x:Math.Sign(x)*(.6f+.37f*MathF.Tanh((m-.6f)/.37f));
        }
        int end=d.Length;
        while(end>sr/50&&Math.Abs(d[end-1])<.0006f)end--;
        if(end<d.Length)Array.Resize(ref d,end);
        int f=Math.Min(d.Length,(int)(fadeOut*sr));
        for(int i=0;i<f;i++)d[d.Length-1-i]*=i/(float)f;
        for(int i=0;i<Math.Min(24,d.Length);i++)d[i]*=i/24f;
        return this;
    }
    // Loops keep their level steady, so they are set by plain RMS and never faded.
    public Wave Settle(float rms){
        Hp(24);double e=0;foreach(float x in d)e+=x*x;
        float g=rms/(float)Math.Max(1e-9,Math.Sqrt(e/d.Length));
        for(int i=0;i<d.Length;i++){float x=d[i]*g,m=Math.Abs(x);d[i]=m<.6f?x:Math.Sign(x)*(.6f+.37f*MathF.Tanh((m-.6f)/.37f));}
        double dc=0;foreach(float x in d)dc+=x;float off=(float)(dc/d.Length);
        for(int i=0;i<d.Length;i++)d[i]-=off;
        return this;
    }
    // Notes that ring past the end of a loop come back in at its start.
    public Wave Fold(int n){
        for(int i=n;i<d.Length;i++)d[i%n]+=d[i];
        Array.Resize(ref d,n);round=true;return this;
    }
    public static float Loudest(float[] d,int sr){
        // Bass below 120 Hz counts for less, presence a little more, much like a loudness meter.
        Svf h=default,p=default;h.Set(120,.7f,sr);p.Set(Math.Min(2600,sr*.3f),.7f,sr);
        int n=Math.Max(1,sr/20);double sum=0,best=0;var ring=new float[n];
        for(int i=0;i<d.Length;i++){
            h.Run(d[i]);p.Run(d[i]);
            float x=.35f*d[i]+.65f*h.high+.6f*p.band,e=x*x;
            sum+=e-ring[i%n];ring[i%n]=e;
            if(sum>best)best=sum;
        }
        return (float)Math.Sqrt(best/n);
    }
}
