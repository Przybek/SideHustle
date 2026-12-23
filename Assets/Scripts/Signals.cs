using System.Collections.Generic;
using UnityEngine;
using static Scenery;
using static UnityEngine.Mathf;

// Working lights in the old town. One shared clock taken from the game hour, so every machine shows the
// same colour without a single packet. Cars obey them, patrol cars notice who does not.
public partial class Scenery{
    readonly List<(Vector3 at,bool ns,int group)> heads=new();
    readonly HashSet<(int,int)> crossings=new();
    readonly GameObject[] bulbs=new GameObject[12];          // group, axis, colour
    readonly int[] shown={-2,-2,-2,-2};
    public int Crossings=>crossings.Count;
    static (int,int) Spot(Vector3 p)=>(RoundToInt(p.x/8),RoundToInt(p.z/8));
    static int Group(Vector3 crossing)=>Abs(FloorToInt(crossing.x/80)+RoundToInt(crossing.z/64))%2;
    public bool HasLights(Vector3 node)=>crossings.Contains(Spot(node));
    // 0 green, 1 amber, 2 red, 3 flashing: nobody waits for a light at four in the morning.
    public static int Light(float hour,int group,bool ns){
        if(hour>=23||hour<5)return 3;
        float t=Repeat(hour*TownState.HourLength+group*9,20);
        if(!ns)t=Repeat(t-10,20);
        return t<7.4f?0:t<9.2f?1:2;
    }
    public int LightAt(Vector3 node,Vector3 dir,float hour)=>Light(hour,Group(node),Abs(dir.z)>Abs(dir.x));
    void Heads(float x,float z,int s){
        var centre=V(x+8*s,0,z+8*s);crossings.Add(Spot(centre));
        // The second arm reaches over the cross street.
        m.Block(x,5.62f,z+1.91f*s,.13f,.13f,4.11f,iron);m.Rod(V(x,4.6f,z),V(x,5.6f,z+1.66f*s),.052f,iron);
        float pz=z+3.7f*s;m.Block(x,4.97f,pz,.42f,1.32f,.57f,"e8a32e");
        for(int face=-1;face<=1;face+=2){
            m.Block(x+.215f*face,4.97f,pz,.012f,1.22f,.43f,iron);
            for(int j=-1;j<=1;j++){
                m.Quad(V(x+.228f*face,4.97f+j*.38f,pz),V(0,0,-face*.1075f),V(0,.117f,0),j==-1?"24523a":j==1?"4c2321":"54421f");
                m.Block(x+.31f*face,5.12f+j*.38f,pz,.19f,.047f,.28f,iron);
            }
        }
        int g=Group(centre);
        heads.Add((V(x+3.7f*s,5.06f,z),true,g));heads.Add((V(x,4.97f,pz),false,g));
    }
    void Bulbs(){
        string[] colour={"5cff9a","ffc23a","ff4a3a"};
        for(int i=0;i<12;i++){
            int g=i/6,axis=i/3%2,c=i%3;var paint=new StreetMesh();
            var t=Group("Signal "+i,Vector3.zero);paint.Begin(t,townMat);
            foreach(var h in heads)if(h.group==g&&h.ns==(axis==0))for(int face=-1;face<=1;face+=2){
                var p=h.at+V(0,(c-1)*.38f,0);
                if(h.ns)paint.Quad(p+V(0,0,.236f*face),V(face*.116f,0,0),V(0,.126f,0),colour[c],18);
                else paint.Quad(p+V(.236f*face,0,0),V(0,0,-face*.116f),V(0,.126f,0),colour[c],18);
            }
            paint.Finish();bulbs[i]=t.gameObject;t.gameObject.SetActive(false);
        }
    }
    public void Lights(float hour,bool dark){
        if(!bulbs[0])return;
        for(int k=0;k<4;k++){
            int now=dark?-1:Light(hour,k/2,k%2==0);
            if(now==3)now=Time.time%1.2f<.6f?k%2==0?1:2:-1;
            if(now==shown[k])continue;
            shown[k]=now;for(int c=0;c<3;c++)bulbs[k*3+c].SetActive(c==now);
        }
    }
    // Red and blue on the roof of a patrol car.
    Transform[] Beacon(Motor c){
        var p=CarMesh.Plans[c.kind];float z=(p.screenTop+p.roofEnd)*.5f+.1f;var pair=new Transform[2];
        for(int i=0;i<2;i++){
            pair[i]=Group(i==0?"Blue":"Red",Vector3.zero,0,c.body);var paint=new StreetMesh();paint.Begin(pair[i],townMat);
            paint.Block(i==0?-.31f:.31f,p.height+.11f,z,.5f,.14f,.22f,i==0?"5a9cff":"ff4a3a",18);paint.Finish();pair[i].gameObject.SetActive(false);
        }
        return pair;
    }
}
public partial class Harbor{
    float seenAt,ranAt;
    bool Blackout=>state.Happening==TownState.Trouble.PowerCut;
    // Should this car hold at the line? Turning right on red is legal, if the way is free.
    bool RedFor(Motor c,float left){
        if(c.way.edge==null||c.then==null||Blackout||!city.HasLights(c.then.node.at))return false;
        c.way.At(c.way.length,out var dir);
        int light=city.LightAt(c.then.node.at,dir,state.hour);
        if(light==0||light==3||light==1&&left<5)return false;
        return !(c.then.bend>30&&c.then.bend<120&&c.stuck<=0&&left<1.4f&&light==2&&c.waited>1.2f);
    }
    // Everybody: colours and roof lights. Host: patrol cars that are looking.
    void SignalTick(){
        city.Lights(state.hour,Blackout);
        bool angry=state.heat>=60;
        for(int i=0;i<Cars;i++){
            var c=motors[i];if(c?.beacon==null||!c.live)continue;
            bool on=Time.time<c.flash||angry&&(c.at-pos).sqrMagnitude<150*150;int side=Time.time*3.4f%1<.5f?0:1;
            for(int k=0;k<2;k++){bool show=on&&k==side;if(c.beacon[k].gameObject.activeSelf!=show)c.beacon[k].gameObject.SetActive(show);}
        }
        if(client||Time.time<seenAt||driver<0)return;
        seenAt=Time.time+.12f;
        var v=TruckVelocity;if(v.magnitude<4||Time.time<ranAt||Blackout)return;
        var at=state.truck;var node=Vector3.one*9999;
        foreach(var q in Streets.nodes)if((q.at-V(at.x,0,at.z)).sqrMagnitude<30)node=q.at;
        if((V(at.x,0,at.z)-node).sqrMagnitude>30||!city.HasLights(node)||city.LightAt(node,v,state.hour)!=2)return;
        ranAt=Time.time+6;
        if(PatrolSees(at,48)<0)return;
        int who=PatrolSees(at,48);Raise(8);Chirp(who);Announce("A patrol car saw you run that light   /   Heat +8");
    }
    int PatrolSees(Vector3 at,float range){
        for(int i=0;i<Cars;i++){
            var c=motors[i];if(c==null||!c.live||c.beacon==null||(c.at-at).sqrMagnitude>range*range)continue;
            if(!Physics.Linecast(c.at+Vector3.up*2,at+Vector3.up*2.2f,out var h,Solid,QueryTriggerInteraction.Ignore)||h.transform.IsChildOf(city.pickup))return i;
        }
        return -1;
    }
    void Chirp(int car)=>Share(new Packet{op="truck",text="cop",rot=car,point=motors[car].at});
}
