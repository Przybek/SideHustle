using UnityEngine;
using static UnityEngine.Mathf;
using static Scenery;

public partial class Harbor
{
    const string Pref="Pinebay.controls.";
    float fov=70, sensitivity=1, sway=.68f, impactMotion=.65f, master=.8f;
    float jumpUntil=-1,groundUntil=-1,bobWeight;
    Vector3 walkVelocity;
    void ReadControls(){
        if(!testing){
            fov=Clamp(PlayerPrefs.GetFloat(Pref+"view",70),55,100);
            sensitivity=Clamp(PlayerPrefs.GetFloat(Pref+"look",1),.2f,3);
            sway=Clamp01(PlayerPrefs.GetFloat(Pref+"bob",.68f));
            impactMotion=Clamp01(PlayerPrefs.GetFloat(Pref+"impact",.65f));
            master=Clamp01(PlayerPrefs.GetFloat(Pref+"master",.8f));
            invertY=PlayerPrefs.GetInt(Pref+"invert",0)==1;
        }
        ApplyControls();
    }
    void ApplyControls(){
        cam.fieldOfView=fov;
        AudioListener.volume=mute?0:master;
    }
    void SaveControls(){
        ApplyControls();
        if(testing)return;
        SaveSound();
        PlayerPrefs.SetFloat(Pref+"view",fov);
        PlayerPrefs.SetFloat(Pref+"look",sensitivity);
        PlayerPrefs.SetFloat(Pref+"bob",sway);
        PlayerPrefs.SetFloat(Pref+"impact",impactMotion);
        PlayerPrefs.SetFloat(Pref+"master",master);
        PlayerPrefs.SetInt(Pref+"invert",invertY?1:0);
        PlayerPrefs.Save();
    }
    static Vector3 Approach(Vector3 current, Vector3 target, bool grounded, float dt){
        // Sixty-something kilos and sneakers: a sprint has to be built up, a stop takes a step or two and
        // turning round at full speed skids first.
        float now=current.magnitude,rate=!grounded?9:target.sqrMagnitude<.01f?30:Vector3.Dot(current,target)<0&&now>4.6f?19:now>4.3f&&target.sqrMagnitude>19?8.5f:27;
        return Vector3.MoveTowards(current,target,dt*rate);
    }
    bool invertY,soundTab;
    // Settings: one cream card, chunky sliders and segmented toggles.
    void ComfortMenu(){
        if(inGame)Backdrop(.55f);
        float cx=330,cy=48+18*(1-EaseIn),cw=780,ch=704;
        Slab(cx,cy,cw,ch,cCream,28,4,8);
        IconSquare(cx+34,cy+28,54,"b9a7e8","gear");
        D(cx+104,cy+20,400,48,"Settings",38);
        B(cx+106,cy+64,500,22,"Saved the moment you leave this screen.",15,cMuted);
        float Slider(int index,string name,float value,float min,float max,string caption){
            float y=cy+112+index*62;
            D(cx+40,y,260,44,name,19);
            var track=new Rect(cx+300,y+14,330,18);
            var ev=Event.current;
            int id=GUIUtility.GetControlID(FocusType.Passive);
            var grab=new Rect(track.x-14,track.y-14,track.width+28,track.height+28);
            if(ev.type==EventType.MouseDown&&ev.button==0&&grab.Contains(ev.mousePosition)){GUIUtility.hotControl=id;ev.Use();}
            if(GUIUtility.hotControl==id){
                value=Lerp(min,max,(ev.mousePosition.x-track.x)/track.width);
                if(ev.rawType==EventType.MouseUp){GUIUtility.hotControl=0;if(ev.type!=EventType.Used)ev.Use();}
            }
            float t=InverseLerp(min,max,value);
            bool over=grab.Contains(ev.mousePosition)||GUIUtility.hotControl==id;
            Meter(track.x,track.y,track.width,track.height,t,cSun);
            float kx=track.x+t*track.width;
            Round(kx-15,track.y-6+3,30,30,cShadow,15,.6f);
            Round(kx-15,track.y-6,30,30,cLine,15);
            Round(kx-11.5f,track.y-2.5f,23,23,over?cSun:"ffffff",11.5f);
            float vx=cx+654;
            Chip(ref vx,y+6,caption,false,14,cPaper,false,false);
            return value;
        }
        bool Toggle(int row,string name,string[] options,int current){
            float y=cy+112+row*62;
            D(cx+40,y,260,44,name,19);
            float x=cx+300,segW=330f/options.Length;
            Round(x-3,y+2-3,336,46,cLine,23);Round(x,y+2,330,40,cCream2,20);
            bool hit=false;
            for(int i=0;i<options.Length;i++){
                var r=new Rect(x+i*segW,y+2,segW,40);
                bool on=i==current,over=Over(r);
                if(on){Round(x+i*segW+3,y+5,segW-6,34,cLine,17);Round(x+i*segW+5,y+7,segW-10,30,cSun,15);}
                else if(over)Round(x+i*segW+5,y+7,segW-10,30,"ffffff",15,.6f);
                D(x+i*segW,y+1,segW,40,options[i],15,on?cLine:cMuted,1);
                if(GUI.Button(r,"",GUIStyle.none)&&!on){Sound();hit=true;}
            }
            return hit;
        }
        if(ToonBtn(cx+cw-330,cy+30,142,46,"Controls",soundTab?cCream:cSun,17))soundTab=false;
        if(ToonBtn(cx+cw-176,cy+30,142,46,"Sound",soundTab?cSun:cCream,17))soundTab=true;
        if(soundTab){
            string Pct(float v)=>RoundToInt(v*100)+"%";
            master=Slider(0,"Master volume",master,0,1,mute?"Muted":Pct(master));
            effectsLevel=Slider(1,"Effects",effectsLevel,0,1,Pct(effectsLevel));
            ambienceLevel=Slider(2,"City and nature",ambienceLevel,0,1,Pct(ambienceLevel));
            radioLevel=Slider(3,"Radio",radioLevel,0,1,Pct(radioLevel));
            voiceLevel=Slider(4,"Friends' voices",voiceLevel,0,1,Pct(voiceLevel));
            if(Toggle(5,"Microphone",new[]{"Hold N","Always on"},openMic?1:0))openMic=!openMic;
            Note(cx+300,cy+112+6*62,440,HasMicrophone?"Shift + N talks over the walkie-talkie":"no microphone found",15,cMuted,-1);
            Note(cx+40,cy+ch-62,500,mute?"sound muted · F8 toggles":"F8 mutes everything, anytime",14,cMuted,-2);
            if(KeyBar(24,764,"Esc","Back")==0)ScreenPage(inGame?"pause":"menu");
            ApplyControls();return;
        }
        fov=RoundToInt(Slider(0,"Field of view",fov,55,100,RoundToInt(fov)+"°"));
        sensitivity=Slider(1,"Mouse sensitivity",sensitivity,.2f,3,sensitivity.ToString("0.00",System.Globalization.CultureInfo.InvariantCulture)+"×");
        sway=Slider(2,"Head bob",sway,0,1,RoundToInt(sway*100)+"%");
        impactMotion=Slider(3,"Crash shake",impactMotion,0,1,RoundToInt(impactMotion*100)+"%");
        master=Slider(4,"Master volume",master,0,1,mute?"Muted":RoundToInt(master*100)+"%");
        if(Toggle(5,"Invert mouse",new[]{"Off","On"},invertY?1:0))invertY=!invertY;
        bool windowed=Screen.fullScreenMode==FullScreenMode.Windowed;
        if(Toggle(6,"Display",new[]{"Fullscreen","Windowed"},windowed?1:0))
            Screen.fullScreenMode=windowed?FullScreenMode.FullScreenWindow:FullScreenMode.Windowed;
        var modes=System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Distinct(System.Linq.Enumerable.Select(Screen.resolutions,m=>new Vector2Int(m.width,m.height))));
        int current=System.Array.IndexOf(modes,new Vector2Int(Screen.width,Screen.height));
        float ry=cy+112+7*62;
        D(cx+40,ry,260,44,"Resolution",19);
        if(ToonBtn(cx+300,ry+4,44,38,"<",cCream,20)&&modes.Length>0){var p=modes[(current-1+modes.Length*2)%modes.Length];Screen.SetResolution(p.x,p.y,Screen.fullScreenMode);}
        D(cx+352,ry,226,44,Screen.width+" × "+Screen.height,19,cLine,1);
        if(ToonBtn(cx+586,ry+4,44,38,">",cCream,20)&&modes.Length>0){var p=modes[(current+1)%modes.Length];Screen.SetResolution(p.x,p.y,Screen.fullScreenMode);}
        Note(cx+40,cy+ch-62,500,mute?"sound muted · F8 toggles":"F8 mutes everything, anytime",14,cMuted,-2);
        if(ToonBtn(cx+cw-230,cy+ch-74,196,50,"Reset defaults",cCream,17,KeyCode.R,"R")){fov=70;sensitivity=1;sway=.68f;impactMotion=.65f;master=.8f;mute=false;invertY=false;}
        int k=KeyBar(24,764,"Esc","Back","R","Reset");
        if(k==0)ScreenPage(inGame?"pause":"menu");
        if(k==1){fov=70;sensitivity=1;sway=.68f;impactMotion=.65f;master=.8f;mute=false;invertY=false;}
        ApplyControls();
    }
    void Acknowledgements(){
        Slab(70,70,900,640,cCream,28,4,8);
        IconSquare(104,98,54,cSun,"star");
        D(176,90,500,48,"Credits",38);
        B(178,134,600,22,"Side Hustle  ·  third-party assets",15,cMuted);
        void Row(float y,string title,string credit,string fill){
            Slab(104,y,832,88,cPaper,16,3,3);
            Round(116,y+12,8,64,fill,4);
            D(138,y+6,780,32,title,20);
            Txt(138,y+38,780,46,credit,14,"4a4050",roundFont,3,true);
        }
        Row(180,"Quaternius","Vehicles, architecture, food, interiors, vegetation and animation libraries 1 & 2  ·  CC0 1.0",cLeaf);
        Row(282,"Kayque Rotondo + Cláudia Dias Roxinol","Street furniture and waterfront props  ·  CC0 1.0",cSky);
        Row(384,"Kay Lousberg","KayKit Restaurant Bits  ·  CC0 1.0",cOrange);
        Row(486,"Typefaces","Rubik by Hubert & Fischer. Lato by Łukasz Dziedzic. Barlow by Jeremy Tribby and the Barlow Project Authors. SIL OFL 1.1.",cGrape);
        Note(104,590,600,"full notices in THIRD_PARTY_LICENSES.md",15,cMuted,-2);
        int k=KeyBar(24,764,"Esc","Back");
        if(k==0)ScreenPage("menu");
    }
}
