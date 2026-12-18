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
        PlayerPrefs.Save();
    }
    static Vector3 Approach(Vector3 current, Vector3 target, bool grounded, float dt){
        float rate=grounded ? (target.sqrMagnitude<.01f?56:39) : 14;
        return Vector3.MoveTowards(current,target,dt*rate);
    }
    void ComfortMenu(){
        Round(55,67,536,668,ink,17,.98f);
        RectF(87,100,58,5,yellow);
        T(87,113,446,69,"CONTROLS",49,foam,true);
        T(89,177,451,36,"Camera, movement and sound",19,sub);
        float Slider(int index,string name,float value,float min,float max,string caption){
            float y=231+index*77;
            T(89,y,327,29,name,21,foam);
            T(419,y,133,29,caption,20,yellow,true,2);
            var track=new Rect(90,y+32,458,28);
            var ev=Event.current;
            int id=GUIUtility.GetControlID(FocusType.Passive);
            if(ev.type==EventType.MouseDown&&ev.button==0&&track.Contains(ev.mousePosition)) {GUIUtility.hotControl=id;ev.Use();}
            if(GUIUtility.hotControl==id){
                value=Lerp(min,max,(ev.mousePosition.x-track.x)/track.width);
                if(ev.rawType==EventType.MouseUp){GUIUtility.hotControl=0;if(ev.type!=EventType.Used)ev.Use();}
            }
            float fill=InverseLerp(min,max,value)*track.width;
            Round(track.x,track.y+11,track.width,6,dark2,3);
            if(fill>0)Round(track.x,track.y+11,fill,6,mint,3);
            Round(track.x+fill-8,track.y+6,16,16,foam,8);
            return value;
        }
        fov=RoundToInt(Slider(0,"Field of view",fov,55,100,RoundToInt(fov)+"°"));
        sensitivity=Slider(1,"Mouse sensitivity",sensitivity,.2f,3,sensitivity.ToString("0.00")+"×");
        sway=Slider(2,"Head bob",sway,0,1,RoundToInt(sway*100)+"%");
        impactMotion=Slider(3,"Crash shake",impactMotion,0,1,RoundToInt(impactMotion*100)+"%");
        master=Slider(4,"Master volume",master,0,1,mute?"Muted  /  F8":RoundToInt(master*100)+"%");
        if(Btn(89,644,201,52,"Reset",false)){fov=70;sensitivity=1;sway=.68f;impactMotion=.65f;master=.8f;mute=false;}
        if(Btn(310,644,239,52,"Done"))ScreenPage(inGame?"pause":"menu");
        ApplyControls();
    }
    void Acknowledgements(){
        Round(54,63,662,685,ink,18,.99f);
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
        if(Btn(94,661,160,50,"Back"))ScreenPage("menu");
    }
}
