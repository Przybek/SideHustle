using System;

// Three original loops for the portable radio, written as notes and played by the plucked string and drum models.
// All of them pass through a small speaker at the end, so they sound like a radio even right next to it.
public static class SynthSongs {
    const int Rate=22050;
    static float Midi(float n)=>440*MathF.Pow(2,(n-69)/12f);
    static Wave Speaker(Wave w,float loud){
        w.Hp(215,.8f).Low(330,.4f).Peak(950,.9f,.5f).Peak(2300,1.3f,.75f).Lp(5800,.8f).Drive(1.25f);
        return w.Settle(loud);
    }
    static void Kick(Wave w,float t,float g,float low=46)=>w.Glide(t,.2f,135,low,g,6,.002f).Hiss(t,.0008f,.012f,900,3600,.09f*g);
    static void Brush(Wave w,float t,float g)=>w.Hiss(t,.004f,.13f,1300,7000,.17f*g).Hiss(t,.002f,.05f,300,1500,.11f*g);
    static void Hat(Wave w,float t,float g,float tail=.045f)=>w.Hiss(t,.0008f,tail,5200,9800,.1f*g);

    public static Wave Make(int station)=>station==0?Night():station==1?Surf():Country();

    // Night Desk: slow, swung and dusty. Minor nines sliding home, a felt-soft keyboard and a few guitar replies.
    static Wave Night(){
        const float bpm=74,beat=60/bpm;const int bars=12;
        int n=(int)(bars*4*beat*Rate);var w=new Wave(n/(float)Rate+4,301,Rate);var r=w.r;
        int[][] chord={new[]{41,56,60,63,67},new[]{34,56,60,62,67},new[]{39,55,58,62,65},new[]{36,58,62,63,67},
            new[]{44,55,60,63,67},new[]{43,53,58,62,65},new[]{41,56,60,63,67},new[]{34,56,59,62,65},
            new[]{39,55,58,62,65},new[]{36,55,58,63,67},new[]{41,56,60,63,68},new[]{40,56,59,63,66}};
        // Melody: bar, beat, note, beats.
        float[] tune={0,2.5f,72,1,0,3.67f,75,.8f,1,1,74,1.6f,1,3,70,.8f, 3,1.5f,67,.6f,3,2,70,.6f,3,2.67f,72,1.6f, 4,3,75,.9f,5,.5f,74,1,5,2,70,1.8f,
            7,1,68,.6f,7,1.67f,71,.6f,7,2.33f,74,1.4f, 8,1.5f,70,2, 9,3,67,.6f,9,3.67f,70,.6f,10,.5f,72,1.2f,10,2,68,1.6f, 11,2.5f,66,.6f,11,3.33f,68,1};
        for(int b=0;b<bars;b++){
            float t=b*4*beat;var c=chord[b];
            void Keys(float at,float g,float hold){
                for(int k=1;k<c.Length;k++){
                    float f=Midi(c[k]),s=at+.016f*k+.006f*r.U();
                    // Struck tine with a slow tremble, almost no attack noise.
                    int a=(int)(s*Rate),len=(int)(hold*Rate);float p=0,q=0;
                    for(int i=0;i<len&&a+i<w.d.Length;i++){
                        float u=i/(float)len,x=i/(float)Rate;p+=6.2832f*f/Rate;q+=6.2832f*f*2.003f/Rate;
                        float e=Math.Min(1,x*110)*MathF.Exp(-2.1f*x)*Math.Min(1,(1-u)*9)*(1+.13f*MathF.Sin(6.2832f*4.6f*x));
                        w.d[a+i]+=g*e*(MathF.Sin(p+.55f*MathF.Exp(-6*x)*MathF.Sin(q))+.11f*MathF.Sin(q));
                    }
                }
            }
            Keys(t+.02f,.075f,3.1f*beat);Keys(t+2.67f*beat,.042f,1.2f*beat);
            void Bass(float at,int note,float len,float g){
                int a=(int)(at*Rate),m=(int)(len*Rate);float p=0,f=Midi(note);
                for(int i=0;i<m&&a+i<w.d.Length;i++){float x=i/(float)Rate,u=i/(float)m;p+=6.2832f*f/Rate;float e=Math.Min(1,x*70)*MathF.Exp(-1.3f*x)*Math.Min(1,(1-u)*12);w.d[a+i]+=g*e*(MathF.Sin(p)+.7f*MathF.Sin(2*p)+.42f*MathF.Sin(3*p)+.18f*MathF.Sin(5*p));}
            }
            Bass(t,c[0],1.4f*beat,.21f);Bass(t+1.67f*beat,c[0]+12,.35f*beat,.12f);Bass(t+2.5f*beat,c[0]+7,1.2f*beat,.17f);
            Kick(w,t,.5f);Kick(w,t+1.67f*beat,.3f);Kick(w,t+2.5f*beat,.42f);
            for(int k=1;k<4;k+=2){Brush(w,t+k*beat+.013f,.9f);w.Struck(t+k*beat+.011f,.05f,2600,410,.05f,1,1240,.03f,.7f);}
            for(int k=0;k<8;k++)Hat(w,t+(k/2+(k%2)*.64f)*beat+.004f*r.U(),(k%2==0?.42f:.27f)*r.R(.8f,1.1f));
            if(b%4==3)Brush(w,t+3.67f*beat,.4f);
        }
        for(int i=0;i<tune.Length;i+=4)w.Pluck((tune[i]*4+tune[i+1])*beat+.012f*r.U(),Midi(tune[i+2]),tune[i+3]*beat+.9f,.2f,.3f,1.7f,.3f);
        for(int k=0;k<210;k++)w.Grains(n/(float)Rate*r.U(),.002f,1,1200,6000,.001f,.004f,.07f,.2f,2.6f);
        w.Fold(n);
        var hush=new Wave(n/(float)Rate,302,Rate){round=true};if(hush.d.Length!=n)hush.d=new float[n];for(int i=0;i<n;i++)hush.d[i]=r.N();
        w.Mix(hush.Lp(3400),0,.006f);
        return Speaker(w.Lp(4300),.17f);
    }

    // Shoreline: fast minor-key surf. Tremolo-picked lead, walking eighths, double hits on the snare.
    static Wave Surf(){
        const float bpm=150,beat=60/bpm,e8=beat/2;const int bars=24;
        int n=(int)(bars*4*beat*Rate);var w=new Wave(n/(float)Rate+3,311,Rate);var r=w.r;
        const int E=40,A=45,B=47,C=48,G=43;
        int[] root={E,E,E,E,A,A,E,E,B,B,E,E,C,C,G,G,A,A,B,B,E,E,A,B};
        // One bar per string, eight eighths. '.' holds, '~' picks the last note in fast sixteenths.
        string[] tune={"0.320.7.","0235 7.7.","87532.3.","0.~.~.~.","5.875.0.","578ac.c.","bcba7.3.","0.~.~.~.",
            "7.b87.5.","23578.7.","3.2.0.z.","0.~.~.~.","8.~.~.7.","8.a.c.~.","a.~.~.7.","7.5.3.~.",
            "5.~.8.~.","c.~.b.a.","b.~.~.~.","e.~.b.~.","c.b.7.3.","0.320.7.","5.8.c.8.","b.7.2.z."};
        int Degree(char ch)=>ch switch{'0'=>64,'2'=>66,'3'=>67,'5'=>69,'7'=>71,'8'=>72,'a'=>74,'b'=>75,'c'=>76,'e'=>78,'z'=>63,_=>-1};
        var lead=new Wave(w.Seconds,312,Rate);
        for(int b=0;b<bars;b++){
            float t=b*4*beat;int hold=0;
            for(int k=0;k<8;k++){
                char ch=tune[b][k];
                float at=t+k*e8;int note=Degree(ch);
                if(ch=='~'){for(int j=0;j<4;j++)lead.Pluck(at+j*e8*.5f,Midi(hold),e8*.9f,j%2==0?.36f:.28f,.72f,.7f,.12f);continue;}
                if(note<0)continue;
                hold=note;int len=1;while(k+len<8&&tune[b][k+len]=='.')len++;
                lead.Pluck(at+.004f*r.U(),Midi(note),(len+.6f)*e8,.42f,.7f,1.3f,.12f);
            }
            int c=root[b];bool minor=c==E||c==A;
            int[] walk={0,0,7,0,12,0,7,minor?3:4};
            for(int k=0;k<8;k++)w.Pluck(t+k*e8,Midi(c+walk[k]-12+(c<45?12:0)-0),e8*1.15f,k%2==0?.42f:.34f,.34f,.9f,.25f);
            for(int k=0;k<4;k++){
                int[] tri={c+12,c+(minor?15:16),c+19};
                foreach(int q in tri)w.Pluck(t+(k+.5f)*beat+.003f*r.U(),Midi(q),.13f,.12f,.55f,.35f,.2f);
            }
            Kick(w,t,.55f,52);Kick(w,t+2*beat,.5f,52);if(b%2==1)Kick(w,t+3.5f*beat,.36f,52);
            foreach(float s in new[]{1f,1.5f,3f}){w.Hiss(t+s*beat,.0008f,.14f,900,8200,(s==1.5f?.17f:.26f)).Glide(t+s*beat,.07f,230,170,.2f,3,.001f);}
            for(int k=0;k<8;k++)Hat(w,t+k*e8,k%2==0?.62f:.4f,.07f);
            if(b==0||b==12)w.Hiss(t,.002f,1.4f,3600,9500,.16f);
            if(b%12==11)for(int k=0;k<8;k++){float f=k<4?210:150;w.Glide(t+2*beat+k*e8*.5f,.12f,f,f*.72f,.42f,3,.001f).Hiss(t+2*beat+k*e8*.5f,.001f,.03f,300,2500,.1f);}
        }
        // Spring reverb: a few smeared, wobbling repeats of the lead only.
        lead.Drive(1.5f);var dry=(float[])lead.d.Clone();
        float[] when={.037f,.071f,.113f,.163f,.229f},gain={.34f,-.28f,.24f,-.18f,.13f};
        for(int k=0;k<5;k++){int off=(int)(when[k]*Rate);float lp=0,hp=0;for(int i=off+40;i<lead.d.Length;i++){int j=i-off-(int)(14+12*MathF.Sin(i*.0021f+k));lp+=.5f*(dry[j]-lp);hp+=.06f*(lp-hp);lead.d[i]+=gain[k]*(lp-hp);}}
        w.Mix(lead,0,1);
        return Speaker(w.Fold(n),.13f);
    }

    // Cedar County: thumb-and-two-fingers guitar, a mandolin tune and brushes.
    static Wave Country(){
        const float bpm=102,beat=60/bpm,e8=beat/2;const int bars=16;
        int n=(int)(bars*4*beat*Rate);var w=new Wave(n/(float)Rate+4,321,Rate);var r=w.r;
        // Bass root, bass fifth, then three treble strings.
        int[] G={43,50,59,62,67},C={48,43,60,64,67},D={50,45,57,62,66},Em={40,47,59,64,67};
        int[][] chord={G,G,C,G,G,Em,D,D,C,C,G,Em,C,D,G,D};
        // Beat positions in eighths, notes as MIDI, zero rests.
        int[] tune={
            67,0,71,74,0,71,69,67, 69,0,71,0,67,0,0,64, 64,0,67,72,0,71,69,67, 71,0,69,0,67,0,62,64,
            67,0,71,74,0,76,74,71, 71,0,69,67,64,0,0,67, 69,0,66,69,0,71,69,66, 69,0,0,0,62,64,66,69,
            72,0,76,0,74,72,71,69, 72,0,67,0,64,0,0,67, 71,0,74,0,72,71,69,67, 71,0,67,0,64,0,62,64,
            64,0,67,72,0,71,69,67, 66,0,69,74,0,72,71,69, 67,0,0,71,0,69,67,64, 62,0,64,66,69,0,66,64};
        for(int b=0;b<bars;b++){
            float t=b*4*beat;var c=chord[b];
            for(int k=0;k<4;k++)w.Pluck(t+k*beat,Midi(c[k%2]),beat*1.7f,.34f,.36f,1.6f,.22f);
            int[] roll={4,2,3,4,2,3,4,3};
            for(int k=0;k<8;k++)if(k!=0)w.Pluck(t+k*e8+(k%2)*.012f+.005f*r.U(),Midi(c[roll[k]]),beat*1.5f,(k%2==1?.2f:.15f)*r.R(.85f,1.1f),.5f,1.5f,.16f);
            // Upright bass on one and three.
            for(int k=0;k<2;k++)w.Pluck(t+k*2*beat,Midi(c[k]-12),beat*1.8f,.4f,.16f,1.1f,.35f);
            Brush(w,t+beat,.55f);Brush(w,t+3*beat,.6f);
            for(int k=0;k<8;k++)w.Hiss(t+k*e8+.01f*(k%2),.012f,.05f,3600,8600,k%2==1?.045f:.028f);
            for(int k=0;k<8;k++){
                int note=tune[b*8+k];if(note==0)continue;
                float at=t+k*e8+(k%2)*.012f+.006f*r.U(),f=Midi(note);
                // Paired strings, a hair apart in time and tuning.
                w.Pluck(at,f*.9988f,e8*2.4f,.24f,.74f,1,.11f).Pluck(at+.007f,f*1.0014f,e8*2.4f,.2f,.7f,1,.13f);
                if(b%4==3&&k<4)w.Pluck(at+.01f,Midi(note-(note%12==11||note%12==4?3:4)),e8*2,.11f,.6f,.9f,.14f);
            }
        }
        return Speaker(w.Fold(n),.12f);
    }
}
