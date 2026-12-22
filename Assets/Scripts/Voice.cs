using System.Collections.Generic;
using UnityEngine;
using static Scenery;
using static UnityEngine.Mathf;

// Proximity voice for co-op and the babble that stands in for townspeople's speech.
// The microphone runs only while N is held (or open mic was switched on in settings) and a friend is connected.
// Nothing is ever stored: samples go from the microphone straight into network packets.
public partial class Harbor {
    // ---------- speaking ----------
    AudioClip mic;string micName;int micAt,micRate,voiceTurn,packValue,packIndex;
    readonly float[] voiceFrame=new float[VoiceCode.Frame];
    int voiceFill;float micPhase,micLow,micLow2,micRumble,micGain=1.6f,micOpenUntil,micCheck,sentAt=-9;
    bool micThere,micFar;
    float[] micRead=new float[4096];
    // Settings page: false hides the voice options.
    public bool HasMicrophone{get{if(Time.unscaledTime>micCheck){micCheck=Time.unscaledTime+4;micThere=Microphone.devices.Length>0;}return micThere;}}
    // HUD: true while this player's voice is on the air. Own id works too.
    public bool Talking(int id)=>id==ownId?Time.unscaledTime-sentAt<.25f:lines.TryGetValue(id,out var l)&&Time.unscaledTime-l.heard<.3f;
    public bool OnWalkie(int id)=>id==ownId?micFar&&Talking(id):lines.TryGetValue(id,out var l)&&l.far&&Talking(id);
    void MicTick(){
        bool key=Input.GetKey(KeyCode.N)&&GUIUtility.keyboardControl==0;
        bool want=Online&&!testing&&(key||openMic)&&HasMicrophone;
        if(!want){CloseMic();return;}
        bool far=key&&(Input.GetKey(KeyCode.LeftShift)||Input.GetKey(KeyCode.RightShift));
        if(!mic){
            micName=Microphone.devices[0];Microphone.GetDeviceCaps(micName,out int low,out int high);
            micRate=high==0?VoiceCode.Rate:Clamp(VoiceCode.Rate,low,high);
            mic=Microphone.Start(micName,true,1,micRate);
            if(!mic){micThere=false;micCheck=Time.unscaledTime+10;return;}
            micRate=mic.frequency;micAt=0;voiceFill=0;micPhase=0;micLow=micLow2=micRumble=0;packValue=packIndex=0;micFar=far;
            if(far)PlayUi("radio_click",.7f);
        }
        if(far!=micFar){Flush(true);micFar=far;if(far)PlayUi("radio_click",.7f);}
        int now=Microphone.GetPosition(micName),total=mic.samples,fresh=(now-micAt+total)%total;
        if(fresh<micRate/50)return;
        if(micRead.Length!=fresh)micRead=new float[fresh];
        mic.GetData(micRead,micAt);micAt=now;
        // Down to 8 kHz: take away what will not fit first, then read at the new pace.
        float smooth=1-Exp(-2*PI*Min(3300,micRate*.4f)/micRate),slow=1-Exp(-2*PI*130f/micRate),step=VoiceCode.Rate/(float)micRate;
        foreach(float x in micRead){
            micRumble+=slow*(x-micRumble);
            micLow+=smooth*(x-micRumble-micLow);micLow2+=smooth*(micLow-micLow2);
            micPhase+=step;
            if(micPhase<1)continue;
            micPhase-=1;
            voiceFrame[voiceFill++]=micLow2;
            if(voiceFill==VoiceCode.Frame)SendFrame(key,false);
        }
    }
    void SendFrame(bool key,bool last){
        int n=voiceFill&~1;voiceFill=0;
        float power=0,peak=0;
        for(int i=0;i<n;i++){power+=voiceFrame[i]*voiceFrame[i];peak=Max(peak,Abs(voiceFrame[i]));}
        float level=n>0?Sqrt(power/n):0;
        // Open mic stays silent unless somebody is really speaking.
        if(level>.011f)micOpenUntil=Time.unscaledTime+.45f;
        if(!key&&!last&&Time.unscaledTime>micOpenUntil)return;
        // Quiet and loud microphones end up about equally loud, without pumping up the room between words.
        if(peak>.02f)micGain=Lerp(micGain,Clamp(.55f/peak,.6f,7),peak*micGain>.95f?.6f:.08f);
        for(int i=0;i<n;i++){float x=voiceFrame[i]*micGain;voiceFrame[i]=x/(1+Abs(x)*.35f);}
        if(last)for(int i=0,m=Min(n,80);i<m;i++)voiceFrame[n-1-i]*=i/(float)m;
        sentAt=Time.unscaledTime;
        Share(new Packet{op="voice",text=VoiceCode.Pack(voiceFrame,0,n,ref packValue,ref packIndex),tool=micFar?1:0,act=last?1:0,rot=voiceTurn++});
    }
    void Flush(bool key){if(voiceFill>=2&&Time.unscaledTime-sentAt<.3f)SendFrame(key,true);voiceFill=0;}
    void CloseMic(){
        if(!mic)return;
        Microphone.End(micName);
        if(Online&&inGame){Flush(true);if(micFar)PlayUi("radio_click",.5f);}
        Destroy(mic);mic=null;voiceFill=0;sentAt=-9;micFar=false;
    }

    // ---------- hearing ----------
    sealed class Line{
        public AudioSource source;public AudioLowPassFilter dull;public AudioHighPassFilter thin;public AudioDistortionFilter grit;public AudioClip ring;
        public int write;public float heard=-9,check,wall;public bool on,far;
    }
    readonly Dictionary<int,Line> lines=new();
    const int VoiceRing=VoiceCode.Rate*2,VoiceLead=1040;     // friends are heard 130 ms late, which hides uneven delivery
    void HearVoice(Packet e){
        if(e.id==ownId||voiceLevel<=0||!inGame||!speakers)return;
        var wave=VoiceCode.Unpack(e.text);
        if(wave==null)return;
        if(!lines.TryGetValue(e.id,out var l)){
            var s=Emitter("Voice "+e.id,1,34);s.loop=true;s.priority=8;s.spread=20;
            l=lines[e.id]=new Line{source=s,dull=s.gameObject.AddComponent<AudioLowPassFilter>(),thin=s.gameObject.AddComponent<AudioHighPassFilter>(),grit=s.gameObject.AddComponent<AudioDistortionFilter>()};
            l.dull.cutoffFrequency=6000;l.ring=s.clip=AudioClip.Create("Voice "+e.id,VoiceRing,1,VoiceCode.Rate,false);
        }
        bool walkie=e.tool==1;
        if(l.far!=walkie||!l.on){
            l.far=walkie;l.source.spatialBlend=walkie?0:1;
            l.thin.enabled=l.grit.enabled=walkie;l.thin.cutoffFrequency=480;l.grit.distortionLevel=.42f;
            if(walkie)PlayUi("radio_click",.6f);
        }
        if(!l.on){l.ring.SetData(new float[VoiceRing],0);l.write=VoiceLead;l.source.timeSamples=0;l.source.Play();l.on=true;}
        int ahead=(l.write-l.source.timeSamples+VoiceRing)%VoiceRing;
        if(ahead>VoiceRing/2)l.write=(l.source.timeSamples+VoiceLead)%VoiceRing;      // ran dry, start a new lead
        else if(ahead>5200)return;                                                   // more than 650 ms behind, skip ahead
        // The silence after the new part replaces what was there two seconds ago.
        var part=new float[wave.Length+2600];System.Array.Copy(wave,part,wave.Length);
        l.ring.SetData(part,l.write);l.write=(l.write+wave.Length)%VoiceRing;
        l.heard=Time.unscaledTime;
        if(walkie&&e.act==1)PlayUi("static",.25f,1.2f);
    }
    // Is something solid between the listener and a point? Glass and thin props count too, which is fine for voices.
    bool Walled(Vector3 at){
        var ear=cam.transform.position;
        return (at-ear).sqrMagnitude>1.5f&&Physics.Linecast(ear,Vector3.MoveTowards(at,ear,.45f),Solid,QueryTriggerInteraction.Ignore);
    }
    void VoiceTick(float dt){
        MicTick();
        foreach(var (id,l) in lines){
            if(!l.on)continue;
            if(Time.unscaledTime-l.heard>.45f){l.on=false;l.source.Stop();continue;}
            var a=Avatar(id);
            var at=a?(a.Down?a.Pelvis:a.transform.position+Vector3.up*1.5f):CrewPos(id);
            l.source.transform.position=at;
            if(Time.unscaledTime>l.check){
                l.check=Time.unscaledTime+.3f;
                l.wall=l.far||Seated(id)&&Driving||!Walled(at)?0:1;
            }
            l.source.volume=Lerp(l.source.volume,Clamp01(voiceLevel*(l.far?.5f:1-.5f*l.wall)),1-Exp(-dt*12));
            l.dull.cutoffFrequency=Lerp(l.dull.cutoffFrequency,l.far?2700:l.wall>0?850:6000,1-Exp(-dt*9));
        }
    }
    void HushVoice(){CloseMic();foreach(var l in lines.Values){l.on=false;if(l.source)l.source.Stop();}}

    // ---------- townspeople ----------
    struct Syllable{public float at,pitch,slide,volume;public int kind;}
    readonly List<Syllable> speech=new();
    readonly AudioSource[] mouth=new AudioSource[2];
    readonly float[] mouthPitch=new float[2],mouthSlide=new float[2];
    string mouthBank;int mouthNext;float speechFrom;bool hushed;
    // step seconds, pitch, jumpiness in semitones, extra pause chance, slide in semitones over a syllable, volume
    static (float step,float pitch,float jump,float pause,float slide,float loud) Delivery(string mood){
        mood=(mood??"").ToLowerInvariant();bool Is(string part)=>mood.Contains(part);
        if(Is("drunk"))return(.215f,.93f,1.8f,.17f,-2.6f,1);
        if(Is("stone")||Is("sleep")||Is("tired")||Is("night"))return(.27f,.86f,.5f,.2f,-.9f,.8f);
        if(Is("business")||Is("boss")||Is("cop")||Is("police")||Is("officer"))return(.118f,.97f,.7f,0,0,.95f);
        if(Is("mad")||Is("nut")||Is("paran")||Is("conspir")||Is("crazy"))return(.094f,1.13f,4.4f,.13f,1.6f,1.05f);
        if(Is("goss"))return(.102f,1.1f,2.6f,.02f,.6f,.85f);
        if(Is("coach")||Is("gym")||Is("angry"))return(.142f,.93f,1.4f,.03f,-.5f,1.25f);
        if(Is("artist")||Is("busk"))return(.17f,1.04f,3,.09f,1.3f,.85f);
        if(Is("old")||Is("gran")||Is("fisher")||Is("retire")||Is("vet"))return(.182f,.89f,1.2f,.08f,-.5f,.85f);
        if(Is("roman")||Is("flirt"))return(.18f,.94f,1.4f,.06f,-1,.8f);
        if(Is("gambl"))return(.106f,1.05f,2.2f,.05f,.3f,1);
        if(Is("gloom")||Is("bored")||Is("sad"))return(.2f,.86f,.7f,.08f,-1.7f,.75f);
        if(Is("tour")||Is("new")||Is("nerv"))return(.128f,1.1f,2.2f,.06f,.9f,.9f);
        return(.138f,1,1.3f,.02f,0,.95f);
    }
    // One spoken line. Seed fixes the speaker's voice, mood is one of the archetype names.
    void Babble(Vector3 at,int seed,string line,string mood="normal"){
        speech.Clear();hushed=false;
        if(string.IsNullOrEmpty(line)||!speakers)return;
        var person=new System.Random(seed*7919+13);var now=new System.Random(seed^line.GetHashCode());
        float R(System.Random r,float a,float b)=>a+(b-a)*(float)r.NextDouble();
        mouthBank=person.Next(2)==0?"talk_low":"talk_high";
        float voice=R(person,.84f,1.2f),pace=R(person,.9f,1.12f);
        int habit=person.Next(SynthBank.Syllables);                      // everybody leans on their own few sounds
        var d=Delivery(mood);
        float t=0;bool inVowel=false;int start=0;
        void End(char mark){
            // A question climbs, a statement falls, a shout gets louder.
            for(int i=Max(start,speech.Count-3);i<speech.Count;i++){
                var s=speech[i];float k=(i-speech.Count+4)/3f;
                s.pitch*=mark=='?'?1+.13f*k:mark=='!'?1.05f:1-.07f*k;if(mark=='!')s.volume*=1.15f;speech[i]=s;
            }
            start=speech.Count;
        }
        foreach(char raw in line){
            char c=char.ToLowerInvariant(raw);
            bool vowel="aeiouy".IndexOf(c)>=0||char.IsDigit(c);
            if(vowel&&!inVowel){
                if(speech.Count>=26||t>4.8f)break;
                if(now.NextDouble()<d.pause)t+=R(now,.12f,.42f);
                speech.Add(new Syllable{at=t,kind=(habit+(now.Next(3)==0?now.Next(SynthBank.Syllables):now.Next(5)))%SynthBank.Syllables,
                    pitch=voice*d.pitch*Pow(2,R(now,-1,1)*d.jump/12),slide=d.slide*R(now,.5f,1.3f),volume=d.loud*R(now,.78f,1)});
                t+=d.step*pace*R(now,.86f,1.16f);
            }
            inVowel=vowel;
            if(c==' ')t+=d.step*.16f;
            else if(c==','||c==';'||c==':')t+=.13f;
            else if(c=='.'||c=='?'||c=='!'){End(c);t+=.24f;}
        }
        End('.');
        for(int i=0;i<2;i++){
            if(!mouth[i]){mouth[i]=Emitter("Speech",1,15);mouth[i].priority=30;}
            mouth[i].transform.position=at;
        }
        speechFrom=Time.unscaledTime+.05f;
    }
    void HushBabble(){speech.Clear();hushed=true;}
    void BabbleTick(float dt){
        if(!mouth[0])return;
        for(int i=0;i<2;i++){
            if(!mouth[i].isPlaying)continue;
            mouth[i].pitch=mouthPitch[i]*Pow(2,mouthSlide[i]*mouth[i].time/.2f/12);
            if(hushed&&(mouth[i].volume-=dt*9)<=.01f)mouth[i].Stop();
        }
        while(speech.Count>0&&Time.unscaledTime-speechFrom>=speech[0].at){
            var s=speech[0];speech.RemoveAt(0);
            var clip=SoundBank.Get(mouthBank,s.kind);
            if(!clip)continue;
            int m=mouthNext=1-mouthNext;
            mouth[m].Stop();mouth[m].clip=clip;mouthPitch[m]=mouth[m].pitch=s.pitch;mouthSlide[m]=s.slide;
            mouth[m].volume=Clamp01(.62f*s.volume*effectsLevel);mouth[m].Play();
        }
    }
}
