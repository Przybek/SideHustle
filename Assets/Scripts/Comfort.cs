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
        PlayerPrefs.SetFloat(Pref+"view",fov);
        PlayerPrefs.SetFloat(Pref+"look",sensitivity);
        PlayerPrefs.SetFloat(Pref+"bob",sway);
        PlayerPrefs.SetFloat(Pref+"impact",impactMotion);
        PlayerPrefs.SetFloat(Pref+"master",master);
        PlayerPrefs.SetInt(Pref+"invert",invertY?1:0);
        PlayerPrefs.Save();
    }
    static Vector3 Approach(Vector3 current, Vector3 target, bool grounded, float dt){
        float rate=grounded ? (target.sqrMagnitude<.01f?56:39) : 14;
        return Vector3.MoveTowards(current,target,dt*rate);
    }
    bool invertY;
    // Settings share the pause menu layout: left shade over the live town, big condensed title.
    void ComfortMenu(){
        Shade(new Rect(0,0,900,810),true);
        float x=66-28*(1-EaseIn);
        T(x,52,560,40,"PINEBAY    /    SETTINGS",21,yellow,true);
        T(x-4,86,570,86,"SETTINGS",72,foam,true);
        float Slider(int index,string name,float value,float min,float max,string caption){
            float y=184+index*62;
            T(x,y,330,30,name.ToUpperInvariant(),22,foam,true);
            T(x+330,y,226,30,caption,21,yellow,true,2);
            var track=new Rect(x,y+30,556,26);
            var ev=Event.current;
            int id=GUIUtility.GetControlID(FocusType.Passive);
            if(ev.type==EventType.MouseDown&&ev.button==0&&track.Contains(ev.mousePosition)) {GUIUtility.hotControl=id;ev.Use();}
            if(GUIUtility.hotControl==id){
                value=Lerp(min,max,(ev.mousePosition.x-track.x)/track.width);
                if(ev.rawType==EventType.MouseUp){GUIUtility.hotControl=0;if(ev.type!=EventType.Used)ev.Use();}
            }
            float fill=InverseLerp(min,max,value)*track.width;
            bool over=track.Contains(ev.mousePosition)||GUIUtility.hotControl==id;
            Round(track.x,track.y+9,track.width,9,"05080e",5,.55f);
            if(fill>0)Round(track.x,track.y+9,fill,9,yellow,5);
            Round(track.x+fill-11,track.y+2,22,22,ink,11);
            Round(track.x+fill-8,track.y+5,16,16,over?yellow:foam,8);
            return value;
        }
        bool Toggle(int row,string name,string value){
            float y=184+row*62+8;
            var r=new Rect(x-6,y-4,568,44);
            bool over=r.Contains(Event.current.mousePosition);
            if(over)Round(x-8,y-4,572,44,"000000",8,.25f);
            T(x,y,330,36,name.ToUpperInvariant(),22,foam,true);
            T(x+300,y,256,36,"<    "+value+"    >",21,over?yellow:mint,true,2);
            bool hit=GUI.Button(r,"",GUIStyle.none);if(hit)Sound();return hit;
        }
        fov=RoundToInt(Slider(0,"Field of view",fov,55,100,RoundToInt(fov)+"°"));
        sensitivity=Slider(1,"Mouse sensitivity",sensitivity,.2f,3,sensitivity.ToString("0.00")+"×");
        sway=Slider(2,"Head bob",sway,0,1,RoundToInt(sway*100)+"%");
        impactMotion=Slider(3,"Crash shake",impactMotion,0,1,RoundToInt(impactMotion*100)+"%");
        master=Slider(4,"Master volume",master,0,1,mute?"Muted  /  F8":RoundToInt(master*100)+"%");
        if(Toggle(5,"Invert mouse",invertY?"On":"Off"))invertY=!invertY;
        bool windowed=Screen.fullScreenMode==FullScreenMode.Windowed;
        if(Toggle(6,"Display",windowed?"Windowed":"Fullscreen"))
            Screen.fullScreenMode=windowed?FullScreenMode.FullScreenWindow:FullScreenMode.Windowed;
        var modes=System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Distinct(System.Linq.Enumerable.Select(Screen.resolutions,m=>new Vector2Int(m.width,m.height))));
        int current=System.Array.IndexOf(modes,new Vector2Int(Screen.width,Screen.height));
        if(Toggle(7,"Resolution",Screen.width+" x "+Screen.height)&&modes.Length>0){
            var next=modes[(current+1+modes.Length)%modes.Length];
            Screen.SetResolution(next.x,next.y,Screen.fullScreenMode);
        }
        float hx=x;
        if(Hint(ref hx,748,"ESC","Back",KeyCode.None,true))ScreenPage(inGame?"pause":"menu");
        if(Hint(ref hx,748,"R","Reset defaults",KeyCode.R)){fov=70;sensitivity=1;sway=.68f;impactMotion=.65f;master=.8f;mute=false;invertY=false;}
        ApplyControls();
    }
    void Acknowledgements(){
        Shade(new Rect(0,0,980,810),true);
        T(92,92,578,66,"CREDITS",52,yellow,true);
        T(94,159,553,34,"Third-party assets    /    Side Hustle",21,foam);
        void Row(float y,string title,string credit){
            T(94,y,570,35,title,24,mint,true);
            T(94,y+33,574,52,credit,18,foam);
        }
        Row(218,"QUATERNIUS","Vehicles, architecture, food, interiors, vegetation and animation libraries 1 & 2    /    CC0 1.0");
        Row(318,"KAYQUE ROTONDO  +  CLÁUDIA DIAS ROXINOL","Street furniture and waterfront props    /    CC0 1.0");
        Row(415,"KAY LOUSBERG","KayKit Restaurant Bits    /    CC0 1.0");
        Row(514,"TYPEFACES","Lato by Łukasz Dziedzic and collaborators. Barlow by Jeremy Tribby and the Barlow Project Authors. SIL OFL 1.1.");
        T(94,607,572,35,"Full notices in THIRD_PARTY_LICENSES.md",17,sub);
        float hx=94;
        if(Hint(ref hx,676,"ESC","Back",KeyCode.None,true))ScreenPage("menu");
    }
}
