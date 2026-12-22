using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Scenery;
using static UnityEngine.Mathf;

// Looks at every finished clip as numbers. Nobody can hear a test run, so this catches broken sound, not ugly sound.
public partial class Harbor {
    static string Fault(string name,AudioClip clip,bool loop,float longest){
        if(!clip)return name+" was never made";
        var d=new float[clip.samples];
        if(!clip.GetData(d,0))return name+" cannot be read back";
        float peak=0,step=0;double sum=0,power=0;
        for(int i=0;i<d.Length;i++){
            float x=d[i];if(float.IsNaN(x)||float.IsInfinity(x))return name+" has a broken sample at "+i;
            peak=Max(peak,Abs(x));sum+=x;power+=x*x;if(i>0)step=Max(step,Abs(x-d[i-1]));
        }
        if(peak<.05f||peak>1)return name+" peak "+peak;
        if(Abs((float)(sum/d.Length))>.01f)return name+" offset "+sum/d.Length;
        if(clip.length<.012f||clip.length>longest)return name+" length "+clip.length;
        if(loop){if(Abs(d[0]-d[d.Length-1])>step*1.05f+.0005f)return name+" clicks where it repeats";}
        else if(Abs(d[0])>.12f||Abs(d[d.Length-1])>.02f)return name+" starts or ends on a click";
        return "";
    }
    IEnumerator AudioChecks(){
        yield return Until(()=>SoundBank.Complete||SoundBank.Fault!="",90);
        Must(SoundBank.Fault=="","audio / workshop threads finish without an exception "+SoundBank.Fault);
        Must(SoundBank.Complete,"audio / every sound is ready, "+SoundBank.Left+" left");
        Debug.Log("audio / synthesis took "+SoundBank.Milliseconds+" ms of background time");
        Must(SoundBank.Milliseconds<80000,"audio / synthesis time is sane");
        var bad=new List<string>();int count=0;
        void Look(string name,int v,bool loop,float longest){count++;var f=Fault(name+" "+v,SoundBank.Get(name,v),loop,longest);if(f!="")bad.Add(f);}
        foreach(var s in SynthBank.All){for(int v=0;v<s.Value.count;v++)Look(s.Key,v,false,9);if(count%40<4)yield return null;}
        foreach(var l in SynthLoops.All.Keys){Look(l,0,true,25);yield return null;}
        for(int i=0;i<SoundBank.Songs;i++){Look("song",i,true,45);Must(SoundBank.Get("song",i)&&SoundBank.Get("song",i).length>25,"audio / station "+i+" plays 25 to 45 s");yield return null;}
        foreach(var b in bad)Debug.Log("audio / "+b);
        Must(bad.Count==0,"audio / "+count+" clips are clean "+(bad.Count>0?bad[0]:""));

        // Voice: a spoken syllable at 8 kHz has to survive the trip.
        var talk=SoundBank.Get("talk_low",1);var full=new float[talk.samples];talk.GetData(full,0);
        var wave=new float[1280];
        for(int i=0;i<wave.Length;i++){float at=i*(float)talk.frequency/VoiceCode.Rate;int k=(int)at;if(k+1<full.Length)wave[i]=Lerp(full[k],full[k+1],at-k);}
        int value=0,index=0;double signal=0,noise=0;int size=0;
        for(int f=0;f<2;f++){
            string text=VoiceCode.Pack(wave,f*VoiceCode.Frame,VoiceCode.Frame,ref value,ref index);size=Max(size,text.Length);
            var back=VoiceCode.Unpack(text);
            Must(back!=null&&back.Length==VoiceCode.Frame,"audio / voice frame "+f+" unpacks to the same length");
            for(int i=0;i<back.Length;i++){float x=wave[f*VoiceCode.Frame+i];signal+=x*x;noise+=(back[i]-x)*(back[i]-x);}
        }
        float clean=10*Log10((float)(signal/noise));
        Debug.Log("audio / voice "+clean.ToString("0.0")+" dB over its noise, "+size+" characters per 80 ms");
        Must(clean>14&&size<1500,"audio / voice survives packing");
        Must(VoiceCode.Unpack("not a packet")==null&&VoiceCode.Unpack("")==null&&VoiceCode.Unpack(null)==null,"audio / junk voice packets are ignored");
        Must(!mic,"audio / microphone stays off during a test");

        // Where feet land.
        Must(Surface(V(0,.05f,0))=="step_stone","audio / street sounds like stone, got "+Surface(V(0,.05f,0)));
        string truck=Surface(city.pickup.position+city.pickup.rotation*V(0,1,1.4f));
        Must(truck=="step_metal","audio / truck bed sounds like metal, got "+truck);
        string pier=Surface(V(-414,.4f,96));
        Must(pier=="step_wood","audio / pier sounds like wood, got "+pier);

        // The one radio.
        bool was=state.radioOn;int hold=state.radioHold,mode=state.radioMode;var spot=state.radioPos;
        state.radioHold=0;state.radioPos=pos+V(2,1,0);state.radioOn=true;state.radioMode=0;
        yield return Beats(1.2f);
        Must(music&&music.isPlaying&&music.clip==SoundBank.Get("song",0),"audio / radio plays its station");
        Must((music.transform.position-state.radioPos).magnitude<.3f,"audio / music comes from the radio");
        Request("radio",1);yield return Beats(.4f);
        Must(state.radioMode==1&&music.clip==SoundBank.Get("song",1),"audio / next station");
        Request("radio",2);yield return Beats(.4f);
        Must((music.transform.position-city.pickup.position).magnitude<3,"audio / radio rides in the truck");
        Request("radio",0);yield return Beats(.4f);
        Must(!state.radioOn&&!music.isPlaying,"audio / silence when the radio is off");
        state.radioOn=was;state.radioHold=hold;state.radioMode=mode;state.radioPos=spot;

        // Speech stops the moment a conversation closes.
        Babble(pos+Vector3.forward,7,"Well now, that is a fine old amplifier. Does it still hum?","drunk");
        Must(speech.Count>8,"audio / a line becomes syllables");
        yield return Beats(.6f);HushBabble();yield return Beats(.3f);
        Must(speech.Count==0&&!mouth[0].isPlaying&&!mouth[1].isPlaying,"audio / speech stops when a dialogue closes");
        var silent=new List<string>();
        foreach(var n in new[]{"slap","thud","grunt","whoosh","clap","horn","step_stone","cash","error","revolver","bear","siren_chirp"})if(!SoundBank.Any(n))silent.Add(n);
        Must(silent.Count==0,"audio / names other code relies on exist");
    }
}
