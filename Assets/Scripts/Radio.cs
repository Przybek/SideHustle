using UnityEngine;
using static Scenery;
using static UnityEngine.Mathf;

// The only music in Pinebay comes out of this one radio. It can stand anywhere, ride on the dashboard or be
// carried around, and everybody in earshot hears it from where it really is.
public partial class Scenery{
    public Transform radio,radioNeedle;Renderer radioDial;
    public Transform RadioModel(){
        if(radio)return radio;
        const string shell="2f7f7c",dark="1d4a4c",cream="f1e2bd",cloth="2b2a33",wood="8a5638",metal="c3c8c6",red="cf5237";
        // The origin is under the middle of its feet, the front looks along local -Z.
        var t=radio=Group("Portable radio",Vector3.zero);
        Box(t,0,.118f,0,.43f,.212f,.118f,shell);
        foreach(int s in new[]{-1,1}){
            Box(t,s*.221f,.118f,0,.016f,.222f,.128f,wood);
            Box(t,s*.15f,.006f,0,.05f,.013f,.09f,cloth);
        }
        Box(t,0,.226f,0,.426f,.008f,.112f,dark);
        // Speaker: a cream ring, dark cloth and a small cone.
        var ring=Cap(t,-.108f,.106f,-.061f,.083f,.012f,cream,20);
        Cap(t,-.108f,.106f,-.067f,.071f,.012f,cloth,20);
        for(int i=0;i<5;i++)Box(t,-.108f,.058f+i*.024f,-.0745f,i==2?.128f:i%2==0?.082f:.114f,.0055f,.004f,"55525e");
        Cap(t,-.108f,.106f,-.0735f,.019f,.012f,red,12);
        // Dial with a needle that moves to the station.
        Box(t,.092f,.166f,-.0605f,.192f,.062f,.008f,cream);
        radioDial=Box(t,.092f,.166f,-.0645f,.176f,.046f,.006f,"5b5a4c").GetComponent<Renderer>();
        for(int i=0;i<9;i++)Box(t,.02f+i*.018f,.153f,-.0685f,.0024f,i%4==0?.018f:.01f,.002f,cloth);
        radioNeedle=Box(t,.05f,.166f,-.0695f,.0042f,.042f,.003f,red);
        // Two knobs and three buttons.
        for(int s=0;s<2;s++){float x=.036f+s*.112f;Cap(t,x,.094f,-.066f,.025f,.022f,metal,14);Box(t,x,.106f,-.0785f,.004f,.014f,.003f,cloth);}
        for(int i=0;i<3;i++)Box(t,.064f+i*.028f,.04f,-.0635f,.021f,.015f,.012f,i==0?red:cream);
        // Handle and aerial.
        foreach(int s in new[]{-1,1})Beam(t,V(s*.178f,.226f,0),V(s*.166f,.283f,0),.014f,metal);
        Beam(t,V(-.172f,.286f,0),V(.172f,.286f,0),.021f,wood);
        Beam(t,V(.196f,.228f,.034f),V(.262f,.47f,.05f),.0065f,metal);
        Ball(t,.262f,.472f,.05f,.015f,red);
        return t;
    }
    public void RadioLook(bool on,int station){
        radioDial.sharedMaterial=Paint(on?"ffd98a":"5b5a4c");
        radioNeedle.localPosition=new Vector3(.034f+.058f*station,radioNeedle.localPosition.y,radioNeedle.localPosition.z);
    }
}

public partial class Harbor {
    AudioSource music;AudioLowPassFilter musicDull;
    int radioShown=-9,radioSpot=-9;
    float radioWall,radioLost,radioSwell;
    bool radioBehind;
    bool MyRadio=>state.radioHold==2+ownId;
    string Station=>state.radioOn?TownState.Tracks[state.radioMode%TownState.Tracks.Length]:"Off";
    // Coordinator: call from Harbor.Aim before AimStreet().
    bool AimRadio(){
        if(state==null||!city.radio||state.radioHold>=2||Driving)return false;
        var to=city.radio.position+Vector3.up*.14f-cam.transform.position;
        bool cab=state.radioHold==1;                                                // the seat matters more than the radio, so aim carefully there
        if(to.sqrMagnitude>(cab?3.6f:5.3f)||Vector3.Dot(to.normalized,cam.transform.forward)<(cab?.988f:.955f))return false;
        prompt=state.radioOn?"Turn the radio off":"Turn the radio on";
        aimLabel=Station+"   /   R  Next station    G  Carry";
        action="radio";target=-1;return true;
    }
    // Coordinator: call from Harbor.Interact when action=="radio".
    void UseRadio(){if(action=="radio")Request("radio",0);}
    // One key walks through the three stations and then off.
    void TuneRadio(){
        if(state.radioOn&&state.radioMode%3==2)Request("radio",0);
        else if(!state.radioOn&&state.radioMode%3!=2)Request("radio",0);
        else Request("radio",1);
    }
    void RadioKeys(){
        if(page!=""||selfDown||testing)return;
        bool next=Input.GetKeyDown(KeyCode.R),move=Input.GetKeyDown(KeyCode.G);
        if(!next&&!move)return;
        if(Driving){if(next&&state.radioHold==1)TuneRadio();return;}
        if(action=="radio"&&!MyRadio){
            if(next)TuneRadio();
            else if(carrying<0){Request("radio",100+ownId);Toast("G  Put the radio down    /    R  Next station");}
            return;
        }
        if(!MyRadio||action=="bed"||action=="friend"||carrying>=0)return;
        if(next){if(tool!=2&&tool!=3)TuneRadio();return;}
        if(Distance(state.truck)<3.3f){Request("radio",2);return;}
        Request("radio",3+RoundToInt(Repeat(yaw,360)/15)%24,RadioRest());
    }
    // Where it would stand if it was put down now: a table or shelf in view, otherwise the ground ahead.
    Vector3 RadioRest(){
        var eye=cam.transform.position;var way=cam.transform.forward;
        if(Physics.Raycast(eye,way,out var hit,2.3f,Solid,QueryTriggerInteraction.Ignore)&&hit.normal.y>.75f)return hit.point;
        var flat=Quaternion.Euler(0,yaw,0)*Vector3.forward;
        float far=Physics.Raycast(eye,flat,out var wall,1.1f,Solid,QueryTriggerInteraction.Ignore)?Max(.1f,wall.distance-.2f):.9f;
        var from=eye+flat*far;
        return Physics.Raycast(from,Vector3.down,out var floor,4,Solid,QueryTriggerInteraction.Ignore)?floor.point:pos;
    }
    void PlaceRadio(){
        var t=city.RadioModel();
        int hold=state.radioHold;
        if(hold<=0)t.SetPositionAndRotation(state.radioPos,Quaternion.Euler(0,state.radioYaw,0));
        else if(hold==1)t.SetPositionAndRotation(city.pickup.position+city.pickup.rotation*V(0,1.226f,-.955f),city.pickup.rotation*Quaternion.Euler(0,180,0));
        else if(hold==2+ownId){
            // Low on the left, so it never covers what the right hand holds.
            var eye=cam.transform;
            if(third||selfDown)t.SetPositionAndRotation(pos+Quaternion.Euler(0,yaw,0)*V(-.36f,.52f,.05f),Quaternion.Euler(0,yaw+90,0));
            else t.SetPositionAndRotation(eye.position+eye.rotation*V(-.43f,-.52f+.012f*sway*Sin(stepTime),.72f),eye.rotation*Quaternion.Euler(4,-14,3));
        }else{
            var a=Avatar(hold-2);
            if(a&&a.gameObject.activeInHierarchy){
                radioLost=0;var body=a.transform;
                if(a.Down)t.SetPositionAndRotation(a.Pelvis+Vector3.up*.1f,Quaternion.Euler(0,body.eulerAngles.y,0));
                else t.SetPositionAndRotation(body.position+body.rotation*V(-.36f,.52f,.05f),Quaternion.Euler(0,body.eulerAngles.y+90,0));
            }
            // Whoever carried it has left town. It stays where they were last seen.
            else if(!client&&(radioLost+=Time.deltaTime)>2){
                var last=t.position;
                if(Physics.Raycast(last+Vector3.up*.5f,Vector3.down,out var floor,6,Solid,QueryTriggerInteraction.Ignore))last=floor.point;
                state.radioHold=0;state.radioPos=last;radioLost=0;Changed();
            }
        }
    }
    // Seconds into the programme. Taken from the clock, so friends hear the same bar of the same song.
    static float OnAir(float length)=>(float)(System.DateTime.UtcNow.TimeOfDay.TotalSeconds%Max(1,length));
    void RadioTick(float dt){
        if(!state.radioReady)return;
        RadioKeys();PlaceRadio();
        var at=city.radio.position+Vector3.up*.12f;
        if(!music){
            music=Emitter("Radio music",1,46);music.loop=true;music.priority=20;music.spread=40;music.volume=0;
            musicDull=music.gameObject.AddComponent<AudioLowPassFilter>();musicDull.cutoffFrequency=9000;
        }
        music.transform.position=at;
        int now=state.radioOn?state.radioMode%3:-1;
        if(radioSpot!=state.radioHold){
            if(radioSpot!=-9)PlayAt(state.radioHold>=2?"pick":state.radioHold==1?"strap":"put_plastic",at,.8f);
            radioSpot=state.radioHold;
        }
        if(now!=radioShown){
            if(radioShown!=-9){PlayAt("radio_click",at);if(now>=0)PlayAt("static",at,.7f);}
            radioShown=now;music.Stop();music.clip=null;radioSwell=0;city.RadioLook(now>=0,state.radioMode%3);
        }
        if(now<0)return;
        if(!music.clip){
            music.clip=SoundBank.Get("song",now);if(!music.clip)return;
            music.time=OnAir(music.clip.length);music.Play();
        }
        if(Time.time>radioWall){
            radioWall=Time.time+.35f;
            var ear=cam.transform.position;
            radioBehind=(at-ear).sqrMagnitude>1&&(state.radioHold==1&&!Driving||Physics.Linecast(ear,Vector3.MoveTowards(at,ear,.3f),Solid,QueryTriggerInteraction.Ignore));
        }
        radioSwell=MoveTowards(radioSwell,1,dt/.7f);
        float duck=(page=="pause"||page=="controls")&&!Online?.35f:1;
        music.volume=Lerp(music.volume,radioLevel*.62f*radioSwell*duck*(radioBehind?.6f:1),1-Exp(-dt*8));
        musicDull.cutoffFrequency=Lerp(musicDull.cutoffFrequency,radioBehind?1250:9000,1-Exp(-dt*7));
    }
    void HushRadio(){if(music){music.Stop();music.clip=null;music.volume=0;}radioShown=radioSpot=-9;}
}
