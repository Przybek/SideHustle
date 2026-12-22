using UnityEngine;
using static Scenery;
using static UnityEngine.Mathf;

public partial class Harbor {
    // Use the real mesh extents, the first avenue car and the same host solver.
    // The test platform sits above the city and never changes the town save.
    void ItemPhysicsChecks(){
        var saved=state;
        var course=new GameObject("Loose gear proving ground");
        var origin=V(0,160,0);
        var taxi=drivers[0];
        var taxiPosition=taxi.position;
        var taxiRotation=taxi.rotation;
        var taxiPace=pace[0];
        bool parked=taxi.gameObject.activeSelf,moving=motors[0].live;
        taxi.gameObject.SetActive(true);motors[0].live=false;      // driven by hand here
        BoxCollider Block(Vector3 center,Vector3 size){
            var box=course.AddComponent<BoxCollider>();
            box.center=origin+center;box.size=size;
            return box;
        }
        Find SpawnGear(int kind,Vector3 center,Vector3 motion,bool flying=true){
            var item=new Find{id=++state.seq,kind=kind};
            Launch(item,origin+center-city.Silhouette(item).center,0,motion);
            item.airborne=flying;
            state.finds.Add(item);
            return item;
        }
        void Run(float dt,float seconds){
            while(seconds>.000001f){
                float elapsed=Min(seconds,dt);
                SimulateGear(elapsed);
                seconds-=elapsed;
            }
        }
        try{
            state=new TownState();
            Block(V(0,-.5f,0),V(24,1,16));
            Block(V(-6,1.6f,1.4f),V(2,3.2f,.006f));
            var hull=taxi.GetComponent<BoxCollider>();
            Physics.SyncTransforms();
            foreach(int fps in new[]{15,30,60,144}){
                float dt=1f/fps;
                string prefix="item physics / "+fps+" fps / ";
                state.finds.Clear();
                var phone=SpawnGear(6,V(-6,1.5f,0),Vector3.forward*28);
                Run(dt,.14f);
                Must(phone.motion.z<0&&ItemCenter(phone).z<1.38f&&phone.motion.magnitude<5,
                    prefix+"thin wall stops 28 m/s phone");

                state.finds.Clear();
                var front=SpawnGear(6,V(0,1.6f,-1.23f),Vector3.forward*22);
                var back=SpawnGear(6,V(0,1.6f,1.23f),Vector3.back*22);
                Run(dt,.16f);
                Must(front.motion.z<0&&back.motion.z>0&&front.pos.z<back.pos.z&&
                    front.motion.magnitude+back.motion.magnitude<7,prefix+"two airborne phones rebound without crossing");
                var reference=front.pos;
                state.finds.Clear();
                SpawnGear(6,V(0,1.6f,1.23f),Vector3.back*22);
                var reversed=SpawnGear(6,V(0,1.6f,-1.23f),Vector3.forward*22);
                Run(dt,.16f);
                Must(Vector3.Distance(reference,reversed.pos)<.008f,prefix+"symmetric impact independent of list order");

                state.finds.Clear();
                var tv=SpawnGear(4,V(-2,.35f,0),Vector3.zero,false);
                tv.pos.y=origin.y-city.Silhouette(tv).min.y+.005f;
                var rest=tv.pos;
                phone=SpawnGear(6,V(-2,.43f,-1.6f),Vector3.forward*20);
                Run(dt,.14f);
                Must(phone.motion.z<0&&phone.pos.z<tv.pos.z&&!tv.airborne&&tv.pos==rest,
                    prefix+"resting CRT blocks thrown phone");

                state.finds.Clear();
                phone=SpawnGear(6,V(6,.65f,.14f),Vector3.left*6);
                taxi.SetPositionAndRotation(origin+V(6,0,0),Quaternion.Euler(0,90,0));
                Physics.SyncTransforms();
                float edge=city.Silhouette(phone).extents.x;
                taxi.position+=Vector3.left*(hull.bounds.max.x-(origin.x+6)+edge+.22f);
                pace[0]=8;
                float left=.11f;
                while(left>.000001f){
                    float frame=Min(dt,left);
                    taxi.position+=Vector3.right*(pace[0]*frame);
                    Physics.SyncTransforms();SimulateGear(frame);
                    left-=frame;
                }
                Must(phone.motion.x>0&&phone.motion.magnitude<14.1f&&ItemCenter(phone).x-edge>=hull.bounds.max.x-.005f,
                    prefix+"approaching taxi deflects throw without clipping");
                taxi.SetPositionAndRotation(taxiPosition,taxiRotation);
                pace[0]=taxiPace;Physics.SyncTransforms();
            }
        }finally{
            taxi.SetPositionAndRotation(taxiPosition,taxiRotation);
            pace[0]=taxiPace;state=saved;
            taxi.gameObject.SetActive(parked);motors[0].live=moving;
            looseGear.Clear();roadBodies.Clear();
            course.SetActive(false);Destroy(course);Physics.SyncTransforms();
        }
    }
}
