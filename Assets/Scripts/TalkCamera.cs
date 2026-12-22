using UnityEngine;
using static UnityEngine.Mathf;

// PEOPLE owner. When somebody talks the player looks at them: face and chest above the text, a little to the left so the
// answers and the cards on the right never cover them. Only the lens moves, so walking away starts from the same spot.
public partial class Harbor {
    float lens,lensYaw,lensPitch,lensFov,lensSide,speakUntil;bool lensOn;int lensFrame=-2;
    void TalkCamera(float dt){
        var a=talker;
        bool on=InTalk&&page!="creator"&&a&&a.gameObject.activeInHierarchy&&!a.Down&&!Driving&&!Helpless&&!third;
        lens=MoveTowards(lens,on?1:0,dt*(on?2.8f:4.5f));
        if(lens<=0){if(lensOn){lensOn=false;cam.fieldOfView=fov;lensFrame=-2;}return;}
        lensOn=true;
        if(on){
            var eye=pos+Vector3.up*1.59f;var face=a.Crown+Vector3.up*.14f*a.transform.localScale.y;
            var d=face-eye;float flat=Sqrt(d.x*d.x+d.z*d.z),k=1-Exp(-dt*10);
            yaw=LerpAngle(yaw,Atan2(d.x,d.z)*Rad2Deg,k);pitch=LerpAngle(pitch,-Atan2(d.y,flat)*Rad2Deg,k);
            if(lensFrame!=openedFrame){
                // A post or a till in the way: lean to whichever side can see the face.
                lensFrame=openedFrame;lensSide=0;var side=Vector3.Cross(Vector3.up,d).normalized;
                foreach(float s in new[]{0,.3f,-.3f,.6f,-.6f})if(!Physics.Linecast(eye+side*s,face-d.normalized*.35f,Scenery.Solid,QueryTriggerInteraction.Ignore)){lensSide=s;break;}
            }
            lensFov=Clamp(2*Atan(.96f/Max(.7f,d.magnitude))*Rad2Deg,24,Max(fov,80));
            float half=Tan(lensFov*.5f*Deg2Rad);
            lensYaw=Atan((page=="chat"?.2f:.32f)*half*cam.aspect)*Rad2Deg-Atan2(lensSide,flat)*Rad2Deg;
            lensPitch=Atan(.32f*half)*Rad2Deg;
        }
        Look();
        float e=SmoothStep(0,1,lens);
        var r=cam.transform.eulerAngles;
        cam.transform.position+=Quaternion.Euler(0,yaw,0)*Vector3.right*(lensSide*e);
        cam.transform.rotation=Quaternion.Euler(r.x+lensPitch*e,yaw+lensYaw*e,r.z);
        cam.fieldOfView=Lerp(fov,lensFov,e);
    }
}
