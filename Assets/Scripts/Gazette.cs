using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static Goods;
using static Scenery;
using static TownState;
using static UnityEngine.Mathf;

// The second half of the Courier's list. PhotoJobs.cs owns the camera, the judge and the money. Here are the subjects
// that somebody has to set up or run away from, the bonus for a friend in the picture, the front page and the album.
public partial class TownState {
    public int frontPay;public string frontPage="";
    // One headline for every entry of PhotoList. The best paid picture of the day makes the front page.
    public static readonly string[] Headlines={
        "LOCAL MAN STANDS BEHIND PRODUCT","CALL COSTS MORE THAN LAST CALL","TOWN SITS DOWN, FEELS BETTER","MUSIC BLAMED FOR HIPS",
        "CAR EXCEEDS WALKING PACE","WITNESS: THEY WERE ALREADY RUNNING","PAVEMENT CLAIMS ANOTHER VICTIM","TRUCK ADMIRES VIEW",
        "FOREST CONTAINS ANIMAL","FISH ATTENDS MARKET","SUN GOES DOWN, RESIDENTS UNPREPARED","MECHANIC HAS SEEN WORSE",
        "LOCAL FISH STILL LARGEST IN COUNTY","EXPERTS: TOWN CONTAINS PEOPLE","PINE STREET BUSY, SAYS CAR","PAWN SHOP DISCOVERS NIGHT",
        "ALARM ENTERS THIRD HOUR","OFFICER SPOTTED EXERCISING","PHYSICS GIVES LOCAL TRUCK A PASS","CAR FINALLY MOVES, NOT ON ITS OWN",
        "DEER DECLINES INTERVIEW","PHOTOGRAPHER ASKED TO STOP BY BEAR","BOAR BLAMES WEATHER","FISH LEAVES BAY, REGRETS IT"};
    void PrintFront(int job,int pay){if(pay<=frontPay)return;frontPay=pay;frontPage=Headlines[job];}
}

public partial class Harbor {
    // How well one thing sits in the frame, 0 when it is outside, behind a wall or a speck in the distance.
    float Fits(Vector3 at,float size,float near=.05f){
        var v=cam.WorldToViewportPoint(at);
        if(v.z<.4f||Abs(v.x-.5f)>PhotoU*.97f||Abs(v.y-.5f)>PhotoV*.97f)return 0;
        float tall=size/(2*v.z*Tan(cam.fieldOfView*.5f*Deg2Rad));if(tall<near)return 0;
        var eye=cam.transform.position;var way=at-eye;
        if(Physics.Raycast(eye,way.normalized,out var hit,way.magnitude,Solid,QueryTriggerInteraction.Ignore)&&hit.distance<way.magnitude-size*.75f-.3f)return 0;
        float off=new Vector2(v.x-.5f,(v.y-.5f)*.8f).magnitude;
        return .15f+.45f*Clamp01(1-off*2.6f)+.4f*Clamp01(Min(tall/.3f,1.9f-tall));
    }
    (float score,Vector3 at) Together(IEnumerable<Vector3> all,int need,float size){
        var each=all.Select(p=>(fit:Fits(p,size,.02f),p)).Where(q=>q.fit>0).OrderByDescending(q=>q.fit).ToArray();
        return each.Length<need?(0,default):(Min(1,.5f+.12f*(each.Length-need)+each.Take(need).Average(q=>q.fit)*.35f),each[0].p);
    }
    IEnumerable<Vector3> MovingCars(){for(int i=0;i<Cars;i++)if(motors[i]!=null&&motors[i].live)yield return motors[i].at+Vector3.up*.8f;}
    PhotoVerdict PhotoScene(int job){
        var eye=cam.transform.position;var r=new PhotoVerdict{job=job,off=9,at=eye};float top=0;
        void Try(float s,Vector3 at){if(s>top){top=s;r.at=at;}}
        switch(job){
            case 12:{var at=V(Bass.x,8.4f,Bass.z);Try(Fits(at,7,.12f),at);break;}
            case 13:{var g=Together(Bodies(eye,40).Where(b=>b.code>=500&&(b.code<900||b.code>=1000)).Select(b=>b.at),5,1.7f);Try(g.score,g.at);break;}
            case 14:{var g=Together(MovingCars(),4,1.5f);Try(g.score,g.at);break;}
            case 15:{
                var at=V(Pawn.x,2.9f,10.4f);float s=Fits(at,4.5f,.12f);
                if(s>0&&!PhotoLate(state.hour))r.why=PhotoMiss.Hour;else Try(s,at);
                break;
            }
            case 16:foreach(var c in city.still)if(c.alarm>Time.time&&(c.t.position-eye).sqrMagnitude<900)Try(Fits(c.t.position+Vector3.up*.8f,1.8f),c.t.position);break;
            case 17:foreach(var o in officers)if(o.actor&&o.actor.gameObject.activeInHierarchy&&o.actor.Speed>3.4f){var at=o.actor.transform.position+Vector3.up*1.1f;Try(Fits(at,1.8f,.04f),at);}break;
            case 18:if(state.BedUse>=6){var at=city.pickup.position+Vector3.up*1.3f;Try(Fits(at,2.2f,.12f),at);}break;
            case 19:foreach(var w in state.wrecks)if(w.state==2)Try(Fits(w.pos+Vector3.up*.8f,1.7f,.1f),w.pos);break;
            case 20:case 21:case 22:
                foreach(var b in beasts){
                    if(b.kind!=PhotoBeast(job)||job==20&&b.mood>=2)continue;
                    float s=Fits(b.at+Vector3.up*BeastHeight[b.kind-Rabbit],job==21?1.5f:1.2f,.05f);
                    if(job==21)s*=Lerp(1.05f,.5f,InverseLerp(9,26,(b.at-eye).magnitude));
                    if(job==22&&Vector3.Dot(Quaternion.Euler(0,b.yaw,0)*Vector3.forward,(eye-b.at).normalized)<.35f)s*=.55f;
                    Try(s,b.at);
                }
                break;
            case 23:foreach(var h in state.heavy)if(PhotoCatch(h)){var at=h.cargo?city.pickup.position+Vector3.up*1.2f:h.pos+Vector3.up*.3f;Try(Fits(at,1,.06f),at);}break;
        }
        if(top<=0)return r;
        // The flash is as short for these as for everybody else. Shop windows and hazard lights bring their own.
        if(job>=17&&PhotoNight&&(r.at-eye).magnitude>PhotoFlashReach){r.why=PhotoMiss.Dark;return r;}
        r.stars=top>.78f?3:top>.5f?2:1;r.off=1-Min(1,top);return r;
    }
    static bool PhotoLate(float h)=>h>=21||h<4.5f;
    static int PhotoBeast(int job)=>job==20?Deer:job==21?Bear:Boar;
    static bool PhotoCatch(Heavy h)=>h.kind>=12&&h.kind!=14;
    // The host's side of it. Generous with distances, because a guest's town runs a moment behind.
    bool PhotoScenePlausible(int job,Vector3 at)=>job switch{
        12=>PhotoGap(at,Bass)<6,
        14=>MovingCars().Any(c=>PhotoGap(c,at)<40),
        15=>(state.hour>=20.7f||state.hour<4.8f)&&PhotoGap(at,V(Pawn.x,0,10.4f))<8,
        16=>city.still.Any(c=>c.alarm>Time.time-6&&PhotoGap(c.t.position,at)<8),
        17=>officers.Any(o=>o.actor&&PhotoGap(o.actor.transform.position,at)<14),
        18=>state.BedUse>=6&&PhotoGap(state.truck,at)<7,
        19=>state.wrecks.Any(w=>w.state==2&&PhotoGap(w.pos,at)<7),
        20 or 21 or 22=>beasts.Exists(b=>b.kind==PhotoBeast(job)&&PhotoGap(b.at,at)<16),
        23=>state.heavy.Any(h=>PhotoCatch(h)&&PhotoGap(h.cargo?state.truck:h.pos,at)<7),
        _=>true};
    // A friend next to the subject, not next to the photographer.
    bool PhotoCompany(Vector3 at,Vector3 actor,int who){
        bool There(Vector3 p)=>PhotoGap(p,at)<6&&PhotoGap(p,actor)>1.5f;
        if(who!=ownId&&!Driving&&There(pos))return true;
        foreach(int id in testing?Crewmates().Concat(dolls.Keys):Crewmates())if(id!=who&&There(AnticPos(id)))return true;
        return false;
    }

    // ---------- the album ----------
    sealed class Snapshot{public RenderTexture print;public int day;public bool sold;}
    readonly List<Snapshot> album=new();
    void PhotoKeep(bool sold){
        if(!photoPrint)return;
        var t=new RenderTexture(206,Max(1,206*photoPrint.height/photoPrint.width),0,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB){name="Album"};
        Graphics.Blit(photoPrint,t);album.Add(new Snapshot{print=t,day=state.day,sold=sold});
        if(album.Count>4){PhotoBurn(album[0]);album.RemoveAt(0);}
    }
    static void PhotoBurn(Snapshot s){if(s.print){s.print.Release();Destroy(s.print);}}
    void PhotoBurnAll(){foreach(var s in album)PhotoBurn(s);album.Clear();}
    // Work app, fourth tab: what the paper wants today and the last few prints.
    void PhotoDesk(float x,float y,float w){
        PhotoCards(x,y,w);
        float sx=x+24,sw=w-48,ay=y+212;
        if(album.Count==0){
            Slab(sx,ay,sw,112,cPaper,16,3,3);
            Txt(sx+24,ay+8,sw-48,96,"Point, shoot, get paid. A friend next to the subject adds 25%. Nobody checks whether the friend fell over by accident.",16,"4a4050",roundFont,3,true);
        }else for(int k=0;k<album.Count;k++){
            var p=album[album.Count-1-k];if(!p.print)continue;
            float gap=(sw-8)/4,px=sx+4+k*gap,py=ay+4+(k%2)*6;
            var keep=Tilt(k%2==0?-3:2.5f,px+56,py+50);
            Slab(px,py,114,102,"f7f2e4",5,2.5f,4);GUI.DrawTexture(new Rect(px+7,py+7,100,68),p.print,ScaleMode.ScaleAndCrop,false);
            D(px+4,py+75,106,24,p.sold?"Sold":"Day "+p.day,13,p.sold?cLeafDk:cMuted,1);GUI.matrix=keep;
        }
        if(ToonBtn(sx,y+346,sw,48,"Open the camera",cLeaf,20,KeyCode.P,"P")){ScreenPage("");PhotoRaise();}
    }
}
