using UnityEngine;
using static UnityEngine.Mathf;

// A light electric-piano loop, generated locally without samples.
public partial class Harbor {
    AudioSource music;
    AudioClip gravel,coins;
    float footAt;
    bool mute;
    void MakeSounds(){
        var rng=new System.Random(401);
        const int sr=22050;
        const int beat=15000;
        float[] wave=new float[64*beat];
        void Note(int start,float midi,float length,float level,bool bass=false){
            float f=Pow(2,(midi-69)/12f)*440,omega=2*PI*f/sr;
            for(int j=0;j<beat*length;j++){
                float a=j*omega,u=j/(length*beat);
                float y=Sin(a+.37f*Sin(a*2)*(1-u))+.16f*Sin(2.003f*a)+.061f*Sin(3.01f*a);
                wave[(j+start*beat)%wave.Length]+=level*y*Min(1,j/320f)*Pow(1-u,bass?1.7f:3.6f);
            }
        }
        int[,] chords={{41,57,60,64,67},{40,55,59,62,67},{38,53,57,60,64},{43,55,59,62,69}};
        for(int i=0;i<8;i++){
            int b=i*8,k=i%4;
            Note(b,chords[k,0],5,.22f,true);Note(b+5,chords[k,0]+7,2.1f,.12f,true);
            for(int j=1;j<=4;j++){Note(b,chords[k,j],6,.105f);Note(b+3,chords[k,j],2.7f,.042f);}
            if(i%2==0){
                Note(b+2,chords[k,2]+12,3,.066f);
                Note(b+4,chords[k,1]+12,3,.062f);
                Note(b+7,chords[k,3]+12,4,.063f);
            }
        }
        AudioClip Clip(string label,float[] data){
            var clip=AudioClip.Create(label,data.Length,1,sr,false);clip.SetData(data,0);return clip;
        }
        music=gameObject.AddComponent<AudioSource>();music.clip=Clip("Westbound",wave);
        music.loop=true;music.volume=.16f;music.Play();
        var foot=new float[3600];var cash=new float[9600];
        float smooth=0;
        for(int i=0;i<cash.Length;i++){
            float u=(float)i/sr;
            if(i<foot.Length){
                smooth=Lerp(smooth,(float)rng.NextDouble()-.5f,.14f);
                foot[i]=(.13f*Sin(410*u)+smooth*.67f)*Exp(-29*u)*Min(1,u*190);
            }
            cash[i]=.15f*(Sin(6050*u)+.36f*Sin(12150*u))*Exp(-16*u);
            if(u>.075f)cash[i]+=.15f*Sin(8130*(u-.075f))*Exp(-11*(u-.075f));
        }
        gravel=Clip("Gravel",foot);coins=Clip("Sale",cash);
    }
    void ToggleSound(){mute=!mute;AudioListener.volume=mute?0:master;Toast(mute?"Audio off":"Audio on");}
}