using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static Scenery;
using static TownState;
using static UnityEngine.Mathf;

// Playtest for the antics wheel, the audience, tips, the big high five and the pigeons.
public partial class Harbor {
    void AnticRules(){
        var s=Fresh();int cash=s.wallet;
        Must(s.AnticTip(2)==0&&s.wallet==cash,"antics / two listeners pay nothing");
        int first=s.AnticTip(3);Must(first==2&&s.wallet==cash+2,"antics / three listeners leave $2");
        for(int i=0;i<12;i++)s.AnticTip(9);
        Must(s.wallet==cash+AnticTipCap&&s.anticTips==AnticTipCap,"antics / a day of kazoo earns $"+(s.wallet-cash)+" and no more");
        var copy=JsonUtility.FromJson<TownState>(JsonUtility.ToJson(s));Must(copy.anticTips==AnticTipCap,"antics / the cap survives a save");
        int tried=s.wallet;s.Act("antic-tip",99,Vector3.zero,Vector3.zero);Must(s.wallet==tried,"antics / the town rules alone never pay");
        s.hour=23.999f;s.Advance(1);Must(s.anticTips==0,"antics / the hat is empty again after midnight");
        var old=JsonUtility.FromJson<TownState>("{\"version\":3,\"wallet\":321,\"day\":4,\"hour\":9}");old.Upgrade();old.EnsureStreet();Must(old.anticTips==0&&old.wallet==321,"antics / older towns load");
    }
    void Rested(){anticBusy=0;System.Array.Clear(anticReady,0,8);anticFrom.Clear();}
    IEnumerator AnticChecks(){
        AnticRules();CoreStage();ScreenPage("");
        var old=state;var back=(pos,yaw,pitch,page,third,lastAntic,act,actUntil,sure:splatSure,ready:splatReady,truck:state.truck,heading:state.heading,sprint:walkVelocity);
        state=Fresh();state.hour=11;state.truck=old.truck;state.heading=old.heading;SyncProps(false);notice="";tool=0;third=false;
        var extras=new List<Resident>();var lent=new List<int>();
        Resident Extra(Vector3 at,Vector3 look){
            var a=city.Cast(at,Quaternion.LookRotation(look-at).eulerAngles.y,global::Look.Crew(1+extras.Count%3));a.Play(Motion.Idle,1,true);city.people.Add(a.transform);extras.Add(a);return a;
        }
        void Dismiss(){replies.Clear();foreach(var a in extras){city.people.Remove(a.transform);Destroy(a.gameObject);}extras.Clear();}
        var plaza=PigeonPlazas[0];

        // ---------- pigeons ----------
        Must(city.flocks.Count>=3&&city.flocks.Count<=4&&city.flocks.All(q=>q.birds.Length>=5&&q.birds.Length<=8),"pigeons / "+city.flocks.Count+" small flocks");
        for(int f=0;f<city.flocks.Count;f++){
            var home=city.flocks[f].home;
            var hit=Physics.OverlapBox(home+Vector3.up*1.05f,V(2.1f,.8f,2.1f),Quaternion.identity,Solid,QueryTriggerInteraction.Ignore).Where(c=>!(c is CharacterController)&&!c.transform.IsChildOf(city.pickup)).Select(c=>c.name).Distinct().ToArray();
            bool floor=Physics.Raycast(home+Vector3.up,Vector3.down,out var ground,2,Solid,QueryTriggerInteraction.Ignore);
            Must(hit.Length==0,"pigeons / plaza "+f+" is free "+string.Join(", ",hit));
            Must(floor&&Abs(ground.point.y-home.y)<.12f,"pigeons / plaza "+f+" stands on the paving, "+(floor?ground.point.y.ToString("F2"):"no floor"));
            bool road=false;for(int k=0;k<8;k++)road|=Region.RoadAt(home.x+2.2f*Cos(k*PI/4),home.z+2.2f*Sin(k*PI/4));Must(!road&&!Region.RoadAt(home.x,home.z),"pigeons / plaza "+f+" is off the road");
        }
        foreach(var q in city.flocks)q.upAt=-99;
        Teleport(plaza+V(1.2f,0,-5.2f));Face(plaza+Vector3.up*.3f);yield return Beats(1.2f);
        var near=city.flocks[0];
        Must(near.root.gameObject.activeSelf&&!near.Up&&near.birds.All(b=>Distance2(b.position,near.home)<2.4f&&Abs(b.position.y-near.home.y)<.05f),"pigeons / they stand about on the paving");
        Must(city.flocks.Where(q=>(q.home-pos).magnitude>90).All(q=>!q.root.gameObject.activeSelf),"pigeons / far flocks cost nothing");
        var before=near.birds.Select(b=>b.position).ToArray();yield return Beats(5,()=>state.hour+=Time.deltaTime/HourLength);
        // The clock of a playtest stands still, so it was pushed along above.
        Must(near.birds.Where((b,i)=>(b.position-before[i]).magnitude>.1f).Any()&&!near.Up,"pigeons / they shuffle about and ignore somebody standing still");
        notice="";yield return Shot("antic-pigeons");
        Teleport(plaza+V(0,0,-2.6f));walkVelocity=V(0,0,2);AnticTick(.016f);Must(!near.Up,"pigeons / walking past is fine");
        walkVelocity=V(0,0,7);AnticTick(.016f);walkVelocity=Vector3.zero;Must(near.Up,"pigeons / running through is not");
        Teleport(plaza+V(1.2f,0,-7));Face(plaza+Vector3.up*3);yield return Beats(.7f);notice="";yield return Shot("antic-pigeons-up");yield return Beats(1.7f);
        Must(near.birds.All(b=>b.position.y>5&&Finite(b.position)),"pigeons / all of them are in the air, lowest "+near.birds.Min(b=>b.position.y).ToString("F1")+" m");
        near.upAt=Time.time-near.gone+2.2f;yield return Beats(3);
        Must(!near.Up&&near.birds.All(b=>Abs(b.position.y-near.home.y)<.05f&&Distance2(b.position,near.home)<2.4f),"pigeons / and down again after a while");
        // The horn event is not one of ours, the flock notices it all the same.
        near.upAt=-99;state.truck=plaza+V(12,0,0);lastReact.Remove("horn");CrowdReact("horn",state.truck);AnticTick(.016f);
        Must(near.Up&&city.flocks.Skip(1).All(q=>!q.Up),"pigeons / a horn lifts the flock next to it only");state.truck=old.truck;
        foreach(var (kind,gap,flies) in new[]{(4,9f,true),(3,4f,false),(1,12f,false)}){
            near.upAt=-99;Rested();Teleport(plaza+V(0,0,-gap));DoAntic(kind);Must(near.Up==flies,"pigeons / "+AnticList[kind].name+" at "+gap+" m "+(flies?"scares":"does not scare")+" them");
        }
        near.upAt=-99;AnticClear();replies.Clear();bubbles.Clear();

        // ---------- the wheel ----------
        Teleport(plaza+V(1.2f,0,-6));Face(plaza+Vector3.up*1.2f);yield return Beats(.2f);
        float faceYaw=yaw,facePitch=pitch;var eye=cam.transform.rotation;
        OpenWheel();yaw+=31;pitch-=9;WheelTick(new Vector2(0,4),-1,true);
        Must(wheelPick==0&&Abs(yaw-faceYaw)<.01f&&Abs(pitch-facePitch)<.01f,"wheel / the mouse picks and the view stays put");
        wheelAim=Vector2.zero;WheelTick(new Vector2(4,0),-1,true);Must(wheelPick==2,"wheel / right is "+AnticList[Max(0,wheelPick)].name);
        WheelTick(Vector2.zero,4,true);Must(wheelPick==4&&wheelOpen&&tool==0,"wheel / number five picks the fifth and no weapon");
        wheelSince=Time.time-1;yield return Shot("antic-wheel");
        bool taken=false;wheelPick=1;AnticKeys(ref taken);                                  // K is up by now
        Must(taken&&!wheelOpen&&antics.Count==1&&antics[0].kind==1,"wheel / letting go does it");
        Rested();OpenWheel();WheelTick(Vector2.zero,-1,false);Must(antics.Count==1&&antics[0].kind==1&&lastAntic==1,"wheel / a tap repeats the last one");
        Rested();int serial=anticSerial;OpenWheel();wheelSince=Time.time-1;WheelTick(Vector2.zero,-1,false);Must(anticSerial==serial,"wheel / letting go without a choice does nothing");
        OpenWheel();ScreenPage("phone");AnticTick(.016f);Must(!wheelOpen,"wheel / a page closes it");ScreenPage("");
        Rested();Must(DoAntic(3)&&!DoAntic(3)&&!DoAntic(1),"antics / one at a time, with a rest");
        anticBusy=0;Must(!DoAntic(3)&&DoAntic(1),"antics / each one has its own rest");

        // ---------- crewmates ----------
        dolls[7]=city.Cast(pos+V(0,0,3),180,global::Look.Crew(1));lent.Add(7);var mate=dolls[7];
        serial=anticSerial;Happen(new Packet{op="antic-do",id=7,tool=4});Happen(new Packet{op="antic-do",id=7,tool=1});Happen(new Packet{op="antic-do",id=7,tool=99});Happen(new Packet{op="antic-do",id=7,tool=-3});
        Must(anticSerial==serial+1&&antics.Count(a=>a.who==7)==1,"antics / a flood from a crewmate counts once, nonsense never");
        yield return Beats(.5f);var horn=antics.Find(a=>a.who==7);yield return Until(()=>horn?.prop&&(horn.prop.position-mate.Mouth).magnitude<.1f,1);Must(horn!=null&&horn.prop&&horn.prop.gameObject.activeSelf&&(horn.prop.position-mate.Mouth).magnitude<.1f,"antics / the party horn sits in the mouth");
        yield return Shot("antic-horn");
        yield return Beats(1.4f);Must(antics.All(a=>a.who!=7)&&(horn==null||!horn.prop),"antics / and is put away again");

        // ---------- the street ----------
        AnticClear();bubbles.Clear();Teleport(V(-411,.064f,34));Face(pos+V(4,1.4f,0));yield return Beats(.2f);
        int alone=Audience(pos,50);Must(alone<3,"tips / nobody around on the boardwalk, "+alone);
        void Play(int who){solos[who]=(Time.time-SoloLength-.2f,AnticPos(who));}
        int cash=state.wallet;
        Rested();DoAntic(0);Must(solos.ContainsKey(ownId),"tips / the host hears the solo start");
        Request("antic-tip",50,pos);Must(state.wallet==cash,"tips / not before it is over");
        Play(ownId);Request("antic-tip",50,pos);Must(state.wallet==cash,"tips / a claimed crowd is not a crowd");
        for(int i=0;i<4;i++)Extra(pos+V(2.6f+.3f*(i%2),-.12f,-1.8f+1.2f*i),pos);Physics.SyncTransforms();
        Request("antic-tip",4,pos);Must(state.wallet==cash,"tips / no solo, no money");
        ApplyAction("antic-tip",3,pos,pos,0,7);Must(state.wallet==cash,"tips / a guest cannot simply ask");
        solos[7]=(Time.time-SoloLength-.2f,pos);ApplyAction("antic-tip",3,pos+V(60,0,0),pos,0,7);Must(state.wallet==cash,"tips / nor collect from across town");
        Play(ownId);Request("antic-tip",4,pos);int got=state.wallet-cash;Must(got>=2&&got<=4,"tips / four listeners pay $"+got);
        Request("antic-tip",4,pos);Must(state.wallet==cash+got,"tips / once per solo");
        for(int i=0;i<9;i++){Play(ownId);Request("antic-tip",99,pos);}
        Must(state.wallet==cash+AnticTipCap,"tips / the street has $"+AnticTipCap+" a day for this");
        // ---------- how they take it ----------
        AnticClear();Rested();bubbles.Clear();DoAntic(5);
        Must(replies.Count>=2&&replies.Count<=4&&replies.Count(r=>r.line!=null)<=2,"street / "+replies.Count+" people care about a sneeze, two of them talk");
        Must(replies.Count(r=>r.line!=null&&r.line.StartsWith("Bless you"))>=1,"street / somebody has manners");
        yield return Beats(1.8f);Must(bubbles.Any(b=>b.text.StartsWith("Bless you")),"street / and says so");notice="";yield return Shot("antic-sneeze");
        Rested();int waiting=replies.Count;DoAntic(1);Must(replies.Count<=waiting+Max(0,extras.Count-waiting)&&replies.Select(r=>r.code).Distinct().Count()==replies.Count,"street / nobody reacts to two things at once");
        yield return Beats(4.4f);Must(!replies.Any(r=>extras.Contains(r.a)),"street / they get on with their day");
        Rested();DoAntic(1);Must(!replies.Any(r=>extras.Contains(r.a)),"street / and are not asked again right away");
        foreach(int code in fedUp.Keys.ToArray())fedUp[code]=(3,Time.time-20);
        Rested();DoAntic(2);Must(replies.Any(r=>extras.Contains(r.a))&&replies.Where(r=>extras.Contains(r.a)).All(r=>r.mood==Mood.Leave||r.mood==Mood.No),"street / the fourth time they have had enough");
        Dismiss();bubbles.Clear();
        // ---------- the faint ----------
        AnticClear();Rested();Teleport(plaza+V(1.2f,0,-8));yield return Beats(.2f);DoAntic(7);Must(!selfDown,"faint / there is time for the pose");
        yield return Until(()=>selfDown,2);Must(selfDown,"faint / and then the floor");yield return Until(()=>!selfDown,8);

        // ---------- the big high five ----------
        AnticClear();dolls[7]=mate;third=false;fiveReady=0;
        void Hands(int mine,int theirs){act=mine;guestActs[7]=theirs;actUntil=0;}
        void Meet2(float gap){Teleport(V(plaza.x,.02f,plaza.z-9));yaw=0;pitch=4;Look();mate.transform.SetPositionAndRotation(V(pos.x,.141f,pos.z+gap),Quaternion.Euler(0,180,0));Physics.SyncTransforms();}
        Meet2(1.5f);Hands(0,0);walkVelocity=Vector3.zero;palms.Clear();AnticTick(.016f);AnticTick(.016f);
        int fives=bigFives;Hands(5,0);AnticTick(.016f);Must(bigFives==fives,"five / one hand is not enough");
        Hands(5,5);AnticTick(.016f);AnticTick(.016f);Must(bigFives==fives+1&&shake>.3f,"five / two hands make one big clap");
        Must(!selfDown&&!mate.Down,"five / standing people stay up");
        // Seen from behind, both arms up.
        Hands(0,0);AnticTick(.016f);fiveReady=0;third=true;
        void Greet(){Hands(5,5);Animate(mate,Vector3.zero,false,5,mate.transform.forward,0);}
        Greet();yield return Beats(.45f,Greet);Hands(0,0);palms[ownId].act=palms[7].act=0;fiveReady=0;Greet();yield return Beats(.04f,Greet);notice="";yield return Shot("antic-highfive");
        third=false;Hands(0,0);yield return Beats(.2f);
        fives=bigFives;fiveReady=0;Hands(5,0);AnticTick(.016f);palms[ownId].upAt-=1;Hands(0,5);AnticTick(.016f);Must(bigFives==fives,"five / a hand that came down again is a wave");
        Hands(0,0);AnticTick(.016f);Meet2(4.5f);AnticTick(.016f);Hands(5,5);AnticTick(.016f);Must(bigFives==fives,"five / out of reach does not count");
        Hands(0,0);AnticTick(.016f);Happen(new Packet{op="antic-five",id=7,rot=ownId,tool=7});Must(bigFives==fives,"five / a guest cannot announce one");
        Meet2(1.5f);palms.Clear();walkVelocity=V(0,0,7);AnticTick(.016f);Hands(5,5);AnticTick(.016f);
        Must(bigFives==fives+1&&selfDown&&mate.Down,"five / at a sprint both end up on the ground, me "+selfDown+" them "+mate.Down);
        walkVelocity=Vector3.zero;Hands(0,0);yield return Beats(.35f);yield return Shot("antic-highfive-run");
        yield return Until(()=>!selfDown&&!mate.Down,9);Must(!selfDown&&!mate.Down&&Finite(pos),"five / and get up again");

        // ---------- the splat ----------
        foreach(var q in city.flocks)q.upAt=-99;Teleport(plaza+V(0,0,-6));splatSure=true;splatReady=0;messes.Clear();Scatter(0,pos);
        Must(splatAt>0&&splatReady>Time.time+300,"splat / one bird holds a grudge, then not again for minutes");splatSure=false;
        yield return Until(()=>messes.Count>0,3);Must(messes.Count==1&&messes[0].who==ownId,"splat / a direct hit");
        Happen(new Packet{op="antic-splat",id=7});yield return Beats(1);Must(messes.Count==2&&messes[1].blob,"splat / it shows on a crewmate's head");notice="";yield return Shot("antic-splat");
        var blobs=messes.Select(x=>x.blob).ToArray();foreach(var x in messes)x.at-=3;
        yield return Until(()=>messes.Count==0,4);yield return null;Must(messes.Count==0&&blobs.All(b=>!b),"splat / wiped off");

        // ---------- leaving town ----------
        Rested();Happen(new Packet{op="antic-do",id=7,tool=0});DoAntic(4);OpenWheel();Scatter(0,pos);Splatter(7);var left=antics.Select(a=>a.prop).ToArray();
        AnticClear();yield return null;
        Must(antics.Count==0&&replies.Count==0&&messes.Count==0&&solos.Count==0&&palms.Count==0&&!wheelOpen&&faintAt==0&&soloEnds==0&&left.All(p=>!p)&&city.flocks.All(q=>!q.Up&&!q.root.gameObject.activeSelf),"antics / leaving puts everything away");
        Dismiss();foreach(int id in lent){if(dolls.TryGetValue(id,out var d)&&d)Destroy(d.gameObject);dolls.Remove(id);guestActs.Remove(id);}
        bubbles.Clear();Rested();shake=0;
        state=old;state.truck=back.truck;state.heading=back.heading;third=back.third;lastAntic=back.lastAntic;act=back.act;actUntil=back.actUntil;splatSure=back.sure;splatReady=back.ready;
        SyncProps(false);ScreenPage(back.page);Teleport(back.pos-Vector3.up*.12f);yaw=back.yaw;pitch=back.pitch;walkVelocity=back.sprint;notice="";Look();
        Must(page==back.page&&!wheelOpen&&state==old,"antics / the town is as it was");
    }
    static float Distance2(Vector3 a,Vector3 b)=>new Vector2(a.x-b.x,a.z-b.z).magnitude;
}
