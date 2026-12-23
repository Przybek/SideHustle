using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using static Scenery;
using static UnityEngine.Mathf;

// Movement cannot be judged from one picture. These film strips and numbers can.
public partial class Harbor {
    // A row of small frames, evenly spaced in time, in one image. Also keeps the single frames for a clip.
    IEnumerator Film(string name,float seconds,float gap,int wide,int high,Action<float> each){
        var frames=new List<Texture2D>();Time.captureDeltaTime=1/60f;yield return null;float end=Time.time+seconds,next=Time.time;      // same film on every machine, however slow the capture is
        while(Time.time<end){
            each(Time.deltaTime);
            yield return new WaitForEndOfFrame();
            if(Time.time>=next){
                next+=gap;
                var full=ScreenCapture.CaptureScreenshotAsTexture();
                var small=RenderTexture.GetTemporary(wide,high,0,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Linear);
                float sx=(float)wide/high/((float)full.width/full.height);
                full.filterMode=FilterMode.Bilinear;Graphics.Blit(full,small,sx<=1?new Vector2(sx,1):new Vector2(1,1/sx),sx<=1?new Vector2((1-sx)*.5f,0):new Vector2(0,(1-1/sx)*.5f));
                var keep=RenderTexture.active;RenderTexture.active=small;
                var part=new Texture2D(wide,high,TextureFormat.RGB24,false);part.ReadPixels(new Rect(0,0,wide,high),0,0);part.Apply();
                RenderTexture.active=keep;RenderTexture.ReleaseTemporary(small);Destroy(full);frames.Add(part);
            }
            yield return null;
        }
        Time.captureDeltaTime=0;
        var dir=Path.GetFullPath(Path.Combine(Application.dataPath,"../../Playtest10/film_"+name));Directory.CreateDirectory(dir);
        foreach(var old in Directory.GetFiles(dir,"*.png"))File.Delete(old);
        for(int i=0;i<frames.Count;i++){File.WriteAllBytes(Path.Combine(dir,i.ToString("000")+".png"),frames[i].EncodeToPNG());Destroy(frames[i]);}
    }
    IEnumerator WalkChecks(){
        CoreStage();ScreenPage("");state.hour=11;LightWorld();notice="";
        var made=new List<Resident>();
        // Open asphalt, side view. The camera is mine for this part, the HUD stays off.
        float z=0,x0=150;hush=true;
        Teleport(V(x0,.11f,z-7));
        var styles=new[]{0,1,2,3,4,5,6};
        for(int i=0;i<styles.Length;i++){
            var a=city.Cast(V(x0-8,.0f,z+i*1.25f),90,Look2(i));a.stride_=styles[i];made.Add(a);
        }
        var stats=made.Select(_=>new List<Vector3>()).ToArray();var slip=new float[7];var slipN=new int[7];
        var last=new Vector3[7,2];var was=new bool[7,2];
        void Camera(Vector3 at,Vector3 look){cam.transform.SetPositionAndRotation(at,Quaternion.LookRotation(look-at));Resident.Eye=at;}
        void Follow(float dt,float speed,Motion m,int only=-1){
            for(int i=0;i<made.Count;i++){
                var a=made[i];if(only>=0&&i!=only)continue;
                a.transform.position+=V(speed*dt,0,0);a.Play(m);
            }
        }
        void Measure(){
            for(int i=0;i<made.Count;i++){
                var a=made[i];if(!a.Simulated)continue;
                stats[i].Add(V(a.Pelvis.x-a.transform.position.x,a.Pelvis.y,a.Pelvis.z-a.transform.position.z));
                for(int f=0;f<2;f++){
                    var p=a.Sole(f);
                    if(a.Planted(f)&&was[i,f]&&Time.deltaTime>0){slip[i]+=new Vector2(p.x-last[i,f].x,p.z-last[i,f].z).magnitude/Time.deltaTime;slipN[i]++;}
                    last[i,f]=p;was[i,f]=a.Planted(f);
                }
            }
        }
        yield return null;
        yield return Film("line",3.2f,.1f,960,300,dt=>{Follow(dt,1.35f,Motion.Walk);Measure();var c=made[3].transform.position;Camera(c+V(8.6f,1.5f,0),c+V(0,.85f,0));});
        for(int i=0;i<7;i++){
            var s=stats[i];if(s.Count<20){Must(false,"walk / style "+i+" is simulated");continue;}
            float bob=s.Max(p=>p.y)-s.Min(p=>p.y),sway=s.Max(p=>p.z)-s.Min(p=>p.z),surge=s.Max(p=>p.x)-s.Min(p=>p.x),skid=slip[i]/Max(1,slipN[i]);
            Must(bob>.03f&&sway>.05f&&skid<.22f,"walk / style "+i+" bob "+(bob*100).ToString("F0")+" cm, sway "+(sway*100).ToString("F0")+" cm, surge "+(surge*100).ToString("F0")+" cm, planted foot moves "+(skid*100).ToString("F0")+" cm/s");
        }
        // One person close up: walk, run, dead stop, shove, turn, jump.
        for(int i=0;i<7;i++)if(i!=2&&i!=0)made[i].gameObject.SetActive(false);
        var hero=made[2];made[0].gameObject.SetActive(false);hero.transform.position=V(x0,0,z);
        void Close(float side=-3.3f,float ahead=0){var c=hero.transform.position;Camera(c+V(ahead,1.35f,side),c+V(0,.95f,0));}
        yield return Film("side",1.6f,.066f,420,480,dt=>{Follow(dt,1.35f,Motion.Walk,2);Close();});
        yield return Film("front",1.6f,.066f,420,480,dt=>{Follow(dt,1.35f,Motion.Walk,2);Close(-.3f,4.4f);});
        yield return Film("run",1.3f,.05f,420,480,dt=>{Follow(dt,6.2f,Motion.Run,2);Close(-4.8f);});
        yield return Film("stop",1.3f,.066f,420,480,dt=>{Follow(dt,0,Motion.Idle,2);Close();});
        float t0=Time.time;bool pushed=false;
        yield return Film("shove",1.8f,.075f,420,480,dt=>{Follow(dt,0,Motion.Idle,2);if(!pushed&&Time.time-t0>.15f){pushed=true;hero.Shove(V(2.6f,0,.8f));}Close();});
        t0=Time.time;
        yield return Film("turn",1.6f,.066f,420,480,dt=>{float k=(Time.time-t0)/1.6f;hero.transform.rotation=Quaternion.Euler(0,90+300*k,0);hero.transform.position+=hero.transform.forward*3.2f*dt;hero.Play(Motion.Jog);Close(-5);});
        t0=Time.time;float ground=0;
        yield return Film("jump",1f,.05f,420,480,dt=>{float k=(Time.time-t0)/.8f;var p=hero.transform.position;p.y=ground+Max(0,4*k*(1-k))*1.2f;p.x+=dt*2;hero.transform.position=p;hero.transform.rotation=Quaternion.Euler(0,90,0);hero.Play(k<1?Motion.Jump:Motion.Idle);Close(-5);});
        // The real thing: a patrol officer crossing the street on his own rules.
        hero.gameObject.SetActive(false);
        Teleport(V(70,.11f,9.4f));state.heat=0;var o=officers[0];o.at=o.wasAt=V(60,.11f,9.4f);o.yaw=90;o.goal=V(90,.11f,9.4f);o.mood=0;o.suspect=-1;o.bored=0;o.until=Time.time+70;o.actor=city.Officer(o.at,90,0);
        yield return Film("officer",2.4f,.1f,420,480,dt=>{o.goal=V(95,.11f,9.4f);CoreTick(dt);var c=o.actor.transform.position;Camera(c+V(.4f,1.35f,-4.4f),c+V(0,.95f,0));});
        Destroy(o.actor.gameObject);o.actor=null;foreach(var a in made)Destroy(a.gameObject);hush=false;
    }
    bool hush;                                       // no HUD while filming
    static global::Look Look2(int i)=>global::Look.Street(i*5+2);
}
public partial class Harbor {
    // Moonwalking, bumping, running people over, being heavy.
    IEnumerator BumpChecks(){
        CoreStage();ScreenPage("");state.hour=11;state.day=2;LightWorld();notice="";hush=true;
        void Town(float dt,int chat=-1){state.hour+=dt/TownState.HourLength;CoreTick(dt);city.Crowd(pos,StreetClock,chat);}
        Teleport(V(20,.11f,9.2f));yaw=90;Look();
        for(float t=0;t<1;t+=Time.deltaTime){Town(Time.deltaTime);yield return null;}
        // ----- a walker keeps the pace of the pavement -----
        int who=-1;for(int i=0;i<city.people.Count;i++){var a=city.people[i].GetComponent<Resident>();if(a.gameObject.activeSelf&&a.action==Motion.Walk&&!a.phone&&!a.parcel){who=i;break;}}
        Must(who>=0,"street / somebody is walking nearby");if(who<0){hush=false;yield break;}
        var man=city.people[who].GetComponent<Resident>();
        var from=man.transform.position;float gone=0;
        for(;gone<1.5f;gone+=Time.deltaTime){Town(Time.deltaTime);yield return null;}
        float pace=(man.transform.position-from).magnitude/gone;
        Must(man.action!=Motion.Walk||pace>.95f&&pace<2.2f,"street / walks at "+pace.ToString("F2")+" m/s in real time");
        // ----- and stands still while somebody talks to them -----
        void Beside(float gap){var p=man.transform.position;Teleport(V(p.x+gap,p.y,p.z));yaw=gap>0?-90:90;pitch=4;Look();}
        Beside(1.7f);from=man.transform.position;float drift=0;
        for(float t=0;t<3;t+=Time.deltaTime){Town(Time.deltaTime,who);drift=Max(drift,(man.transform.position-from).magnitude);yield return null;}
        Must(drift<.25f,"street / drifts "+(drift*100).ToString("F0")+" cm during three seconds of talk");
        // ----- walking into them: they stumble, both keep standing -----
        void Watch(Vector3 at){var c=at+V(.6f,1.5f,-4.6f);cam.transform.SetPositionAndRotation(c,Quaternion.LookRotation(at+Vector3.up*.9f-c));}
        void Walk(Vector3 v,float dt){walkVelocity=Approach(walkVelocity,v,body.isGrounded,dt);shove*=Exp(-dt*3.4f);vertical=-2;var move=walkVelocity+shove;body.Move((move+Vector3.up*vertical)*dt);WallBump(move,walkVelocity);HeadTick(dt);}
        third=true;
        Beside(-1.9f);from=man.transform.position;walkVelocity=V(WalkPace,0,0);bool fell=false;
        yield return Film("bump",1.5f,.075f,420,480,dt=>{Walk(V(WalkPace,0,0),dt);Town(dt,who);fell|=man.Down;Watch(from);});
        Must(!fell&&(man.transform.position-from).magnitude>.12f,"bump / walking into somebody moves them "+((man.transform.position-from).magnitude*100).ToString("F0")+" cm and they stay up");
        // ----- sprinting: they go down, I lose speed -----
        yield return null;Beside(-3.4f);from=man.transform.position;walkVelocity=V(7,0,0);float after=9;bool light=man.Mass<=1.3f;
        yield return Film("tackle",1.9f,.075f,420,480,dt=>{if(!selfDown)Walk(man.Down?Vector3.zero:V(7.1f,0,0),dt);Town(dt);if((man.Down||selfDown)&&!fell){fell=true;after=walkVelocity.magnitude;}Watch(from);});
        Must(light?man.fallen||fell:selfDown||fell,"bump / sprinting into somebody ends on the ground"+(light?"":" (mine, they are heavy)"));
        Must(after<5.6f,"bump / the hit costs speed, "+after.ToString("F1")+" m/s left");
        for(float t=0;t<4&&(selfDown||man.Down);t+=Time.deltaTime){Town(Time.deltaTime);yield return null;}
        // ----- one flying body takes the next one along -----
        var one=city.Cast(V(150,0,0),90,Look2(1));var two=city.Cast(V(151.6f,0,0),-90,Look2(3));city.people.Add(one.transform);city.people.Add(two.transform);
        Teleport(V(150,.11f,-5));
        for(float t=0;t<.4f;t+=Time.deltaTime){CoreTick(Time.deltaTime);yield return null;}
        one.Flop(V(9,2.4f,0),3);bool domino=false;
        yield return Film("domino",1.7f,.075f,560,400,dt=>{CoreTick(dt);domino|=two.Down;Watch(V(151.6f,0,0));});
        Must(domino,"bump / a flying body knocks over the bystander");
        city.people.Remove(one.transform);city.people.Remove(two.transform);Destroy(one.gameObject);Destroy(two.gameObject);
        // ----- my own body in third person: run, stop dead, turn -----
        Teleport(V(140,.11f,0));yaw=90;walkVelocity=Vector3.zero;float inside=9,high=-9,thrown=-9;bool halt=false;
        void Arms(){
            if(!self||!self.Simulated)return;
            foreach(int j in new[]{10,14}){
                var h=self.Joint(j).position;Vector3 a=self.Joint(1).position,b=self.Joint(4).position,ab=b-a;
                var c=a+ab*Clamp01(Vector3.Dot(h-a,ab)/ab.sqrMagnitude);inside=Min(inside,(h-c).magnitude-self.Girth);
                if(halt)thrown=Max(thrown,h.y-self.Joint(4).position.y);else high=Max(high,h.y-self.Joint(4).position.y);
            }
        }
        void Mine(){var at=self?self.transform.position:pos;var c=at+V(.5f,1.35f,-3.5f);cam.transform.SetPositionAndRotation(c,Quaternion.LookRotation(at+Vector3.up*.95f-c));}
        for(float t=0;t<.5f;t+=Time.deltaTime){Walk(Vector3.zero,Time.deltaTime);CoreTick(Time.deltaTime);yield return null;}
        // Walking and running have to be told apart at a glance, and by numbers: walkers never leave the ground.
        float[] afloat=new float[2],knee=new float[2],bend=new float[2];int[] count=new int[2];
        void Stepping(int k){
            if(!self||!self.Simulated)return;
            count[k]++;if(!self.Planted(0)&&!self.Planted(1))afloat[k]++;
            float low=Min(self.Sole(0).y,self.Sole(1).y);knee[k]=Max(knee[k],Max(self.Sole(0).y,self.Sole(1).y)-low);
            bend[k]+=Vector3.Angle(self.Joint(5).position-self.Joint(1).position,Vector3.up);
        }
        void Near(float side,float fwd){var at=self?self.transform.position:pos;var c=at+V(fwd,1.25f,side);cam.transform.SetPositionAndRotation(c,Quaternion.LookRotation(at+Vector3.up*.88f-c));}
        for(float t=0;t<.6f;t+=Time.deltaTime){Walk(V(WalkPace,0,0),Time.deltaTime);CoreTick(Time.deltaTime);yield return null;}
        yield return Film("me_walk",1.5f,.05f,420,480,dt=>{Walk(V(WalkPace,0,0),dt);CoreTick(dt);Arms();Stepping(0);Near(-3.3f,.3f);});
        yield return Film("me_walkfront",1.5f,.05f,420,480,dt=>{Walk(V(WalkPace,0,0),dt);CoreTick(dt);Stepping(0);Near(-.4f,3.4f);});
        for(float t=0;t<1;t+=Time.deltaTime){Walk(V(SprintPace,0,0),Time.deltaTime);CoreTick(Time.deltaTime);Stepping(1);yield return null;}
        for(int k=0;k<2;k++){afloat[k]/=Max(1,count[k]);bend[k]/=Max(1,count[k]);}
        Must(afloat[0]<.01f&&afloat[1]>.2f,"me / both feet off the ground: walking "+(afloat[0]*100).ToString("F0")+"% of the time, sprinting "+(afloat[1]*100).ToString("F0")+"%");
        Must(knee[0]<.34f&&knee[1]>knee[0]+.12f,"me / highest foot: walking "+(knee[0]*100).ToString("F0")+" cm, sprinting "+(knee[1]*100).ToString("F0")+" cm");
        Must(bend[0]<9,"me / a walker's back leans "+bend[0].ToString("F0")+" degrees, a sprinter's "+bend[1].ToString("F0"));
        Teleport(V(120,.11f,0));yaw=90;walkVelocity=Vector3.zero;
        yield return Film("me_run",1.5f,.05f,420,480,dt=>{Walk(V(7.1f,0,0),dt);CoreTick(dt);Arms();Mine();});
        halt=true;
        yield return Film("me_stop",1.4f,.05f,420,480,dt=>{Walk(Vector3.zero,dt);CoreTick(dt);Arms();Mine();});
        Must(inside>-.02f,"arms / closest hand is "+(inside*100).ToString("F0")+" cm outside the ribs");
        Must(high<.12f,"arms / a runner's hands stay "+(-high*100).ToString("F0")+" cm below the chest joint");
        Must(thrown<.3f,"arms / a sudden stop throws the hands "+(thrown*100).ToString("F0")+" cm above it");
        yield return Film("me_back",1.4f,.05f,420,480,dt=>{Walk(V(-WalkPace,0,0),dt);CoreTick(dt);Mine();});
        Must(self&&Abs(DeltaAngle(self.transform.eulerAngles.y,-90))<25,"me / the body turns to where I walk");
        // ----- a wall -----
        third=false;hush=false;
        for(float t=0;t<.1f;t+=Time.deltaTime){CoreTick(Time.deltaTime);yield return null;}
        CoreStage();
    }
}
