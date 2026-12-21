using UnityEngine;
using static Scenery;
using static UnityEngine.Mathf;

// Sparse one-way traffic on the main avenues. Only the host decides where cars brake.
public partial class Scenery{
    public Transform TrafficCar(int id){
        string key=id%4==0?"Taxi":parked[id%parked.Length];
        var size=streetModels[key].mesh.bounds.size;
        float scale=Min(4.52f/size.z,1.97f/size.x);
        var car=Group(key+" / avenue",Vector3.zero);
        Model(key,Vector3.zero,0,scale,car);
        var solid=car.gameObject.AddComponent<BoxCollider>();
        solid.center=Vector3.up*size.y*scale*.5f;
        solid.size=size*scale;
        return car;
    }
}
public partial class Harbor{
    const int Cars=24;
    readonly Transform[] drivers=new Transform[Cars];
    readonly float[] trafficX=new float[Cars],pace=new float[Cars];
    float[] trafficTarget;
    static float Travel(int i)=>i%2==0?1:-1;
    static float Lane(int i)=>64*((i/2+2)%8-2)-Travel(i)*2.34f;
    void BeginTraffic(){
        trafficTarget=null;
        for(int i=0;i<Cars;i++){
            int d=i%16;
            if(!drivers[i])drivers[i]=city.TrafficCar(i);
            float start=d==0?79:d==1?34:Repeat(121*d,377)-183;
            if(i>=16)start+=start>0?-362:362;
            if(start>228&&i%16!=4&&i%16!=5)start-=180;
            trafficX[i]=start;
            if(Abs(Lane(i)-state.truck.z)<5&&Abs(start-state.truck.x)<9||Abs(Lane(i)-pos.z)<3&&Abs(start-pos.x)<5)trafficX[i]-=16*Travel(i);
            pace[i]=0;
            drivers[i].SetPositionAndRotation(V(trafficX[i],0,Lane(i)),Quaternion.Euler(0,Travel(i)*90,0));
            drivers[i].gameObject.SetActive(!client);
        }
        Physics.SyncTransforms();
    }
    void Avenues(float dt){
        if(client&&(trafficTarget==null||trafficTarget.Length!=Cars))return;
        dt=Min(dt,.075f);
        for(int i=0;i<Cars;i++){
            var model=drivers[i];
            float x=trafficX[i],z=Lane(i),dir=Travel(i);
            if(client){
                if(!model.gameObject.activeSelf)model.gameObject.SetActive(true);
                x=Abs(x-trafficTarget[i])>3?trafficTarget[i]:Lerp(x,trafficTarget[i],1-Exp(-23*dt));
            }else{
                float limit=8.2f+.43f*(i%4);
                void Yield(Vector3 p,float width,float gap){
                    float forward=(p.x-x)*dir;
                    if(Abs(p.z-z)>width||forward<0||forward>18)return;
                    limit=Min(limit,Max(0,(forward-gap)*1.6f));
                }
                Yield(state.truck,3.98f,6.1f);
                Yield(pos,1.53f,3.44f);
                foreach(var peer in peers)if(peer.ready)Yield(peer.player,1.54f,3.47f);
                int other=i<8?i+16:i>=16?i-16:-1;
                if(other>=0)Yield(drivers[other].position,1.7f,6.9f);
                bool crossing=Abs(z)<6||Abs(z-192)<6;
                float end=crossing?866:228;
                float next=dir>0?-389:end;
                bool Near(Vector3 p)=>Abs(p.z-z)<80&&(Abs(p.x+389)<90||Abs(p.x-end)<90);
                if(dir>0?x>=end-1:x<=-388){
                    bool visible=Near(pos)||Near(state.truck)||other>=0&&Abs(trafficX[other]-next)<18;
                    foreach(var peer in peers)visible|=peer.ready&&Near(peer.player);
                    if(visible)limit=0;
                    else x=next;
                }
                pace[i]=limit<pace[i]?limit:MoveTowards(pace[i],limit,3.6f*dt);
                x+=dir*pace[i]*dt;
            }
            trafficX[i]=x;
            model.position=V(x,0,z);
        }
        Physics.SyncTransforms();
    }
}
