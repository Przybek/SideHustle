using UnityEngine;
using System.Collections;
using System.Linq;
using static Scenery;
using static TownState;
using static UnityEngine.Mathf;

public partial class Harbor {
    IEnumerator HandlingChecks(){
        // A temporary test state on 7 Summit Lane. Preserve the active quest, backpack and pickup.
        var saved=state;
        var home=pos;
        float backYaw=yaw,backPitch=pitch;
        string original=markerName;
        Vector3 pin=marker;
        state=Fresh();
        state.owned=true;
        var radio=state.finds[0];
        radio.bag=true;radio.source=0;
        var amp=new Find{kind=7,id=++state.seq,bag=true,wear=66};
        var watch=new Find{kind=8,id=++state.seq,bag=true,grade=3456};
        state.finds.Add(amp);state.finds.Add(watch);
        var shed=new Structure{kind=6,pos=Center,id=++state.seq};
        state.builds.Add(shed);
        SyncProps();
        prompt=aimLabel=null;notice="";
        foreach(var f in new[]{radio,watch,amp}){
            HoldItem(f.id);yield return new WaitForSecondsRealtime(.32f);
            InspectPose(1,Vector2.zero);
            var heldProduct=hands.GetChild(0);
            var pose=heldProduct.localRotation;
            InspectPose(1,new Vector2(14,-4));
            var bounds=city.Silhouette(f);
            Must(Quaternion.Angle(pose,heldProduct.localRotation)>12&&
                (heldProduct.TransformPoint(bounds.center)-cam.transform.position).magnitude<.16f,
                "gear / centred inspection and drag "+f.Name);
            yield return Shot("inspect-"+Goods.list[f.kind].type);
            InspectPose(1,new Vector2(143,2));
            if(f==radio)yield return Shot("radio-back");
            InspectPose(0,Vector2.zero);
            Must(heldProduct.localRotation==Quaternion.identity&&heldProduct.localPosition==Vector3.zero&&hands.GetChild(1).gameObject.activeSelf,
                "gear / restored grip "+f.Name);
        }
        Must(LaunchSpeed(watch,1)>LaunchSpeed(radio,1)&&LaunchSpeed(radio,1)>LaunchSpeed(amp,1)&&
            Restitution(amp)!=Restitution(radio),"gear / mass, size and contact material");
        HoldItem(radio.id);
        Teleport(Center+V(-.34f,0,-.65f));yaw=0;pitch=11;Look();
        Vector3 shelf=Center+V(-.34f,.11f+1.377f,.84f);
        Request("place",radio.id,(shelf-cam.transform.position).normalized);
        Debug.Log("Shelf "+notice+" at "+radio.pos);
        Must(!radio.bag&&Abs(radio.pos.y+city.Silhouette(radio).min.y-shelf.y)<.022f,"gear / radio rests on actual upper shed shelf");
        Request("place",amp.id,(shelf-cam.transform.position).normalized);
        Must(amp.bag,"gear / two objects cannot occupy the same space");
        Request("remove",shed.id);Must(state.builds.Contains(shed),"gear / refuse removing occupied shelf");
        var copy=JsonUtility.FromJson<TownState>(JsonUtility.ToJson(state));
        Must(copy.finds[0].positioned&&copy.finds[0].pos==radio.pos&&!copy.finds[0].bag,"gear / shelf survives save roundtrip");
        holstered=true;notice="";yield return new WaitForSecondsRealtime(.37f);
        Aim();Must(action=="take"&&target==radio.id,"gear / target shelved radio");
        prompt=aimLabel=null;yield return Shot("shelf");
        Request("take",radio.id);holstered=false;Must(radio.bag,"gear / pick up from shelf");
        Teleport(Center+V(0,0,-3.3f));yaw=180;pitch=16;Look();Physics.SyncTransforms();
        Request("drop",amp.id,pos+Vector3.back);
        Must(!amp.bag&&amp.airborne,"gear / drop from bag");
        void Settle(){for(int i=0;i<45;i++)TickItems(.08f);}
        Settle();
        Must(!amp.airborne&&!amp.bag&&Abs(amp.pos.y-.11f)<.12f,"gear / gravity settles heavy amp");
        Request("take",amp.id);
        Must(amp.bag,"gear / recover dropped amp");
        var wall=new GameObject("Throw check wall");
        wall.transform.position=pos+V(0,1.3f,-3.7f);
        wall.AddComponent<BoxCollider>().size=V(5,3,.025f);
        Physics.SyncTransforms();
        Request("throw",radio.id,Vector3.back*2);
        Must(radio.airborne&&!radio.bag&&!radio.cargo&&radio.motion.z< -7,"gear / charged throw starts");
        var air=JsonUtility.FromJson<TownState>(JsonUtility.ToJson(state));
        Must(air.finds[0].airborne&&air.finds[0].motion==radio.motion,"gear / motion survives save roundtrip");
        Request("take",radio.id);Must(!radio.bag&&radio.airborne,"gear / no repeat pickup mid-flight");
        TickItems(.09f);TickItems(.09f);
        notice="";prompt=aimLabel=null;yield return Shot("throw");
        Settle();
        Must(!radio.airborne&&radio.pos.z>wall.transform.position.z&&radio.pos.z<pos.z-.55f&&radio.pos.y<.3f,"gear / no tunnelling through 25 mm wall");
        wall.SetActive(false);Destroy(wall);
        Teleport(radio.pos+Vector3.right*.85f);
        Request("take",radio.id);Must(radio.bag,"gear / recover after throw");


        Teleport(state.Tail-Vector3.right*1.72f);yaw=90;pitch=9;Look();
        Request("throw",radio.id,V(1,.018f,0).normalized*1.29f);
        Settle();
        Debug.Log("Catch "+notice+" at "+radio.pos+" vs truck "+state.truck);
        Must(radio.cargo&&state.loose&&state.CargoCount==1,"gear / short throw caught by open bed");
        Request("loadall");
        Must(state.CargoCount==3&&state.loose&&state.BagCount==0,"cargo / unsecured load");
        string remote=state.Business("straps",0,Spawn);
        Must(state.loose&&remote.Contains("tailgate"),"cargo / secure only at tailgate");
        Request("straps");
        var saves=JsonUtility.FromJson<TownState>(JsonUtility.ToJson(state));
        Must(!saves.loose&&saves.CargoCount==3&&saves.CargoValue==state.CargoValue,"cargo / tie-downs and value survive save");
        yield return new WaitForSecondsRealtime(.42f);
        notice="";prompt=aimLabel=null;
        cam.transform.position=state.Tail+V(-2.2f,2.38f,1.28f);
        cam.transform.LookAt(state.Tail+V(.34f,1.32f,0));yield return Shot("secured");
        CargoImpact(19,Vector3.left);
        Must(state.CargoCount==3,"cargo / straps retain full load on hard hit");
        Request("straps");CargoImpact(5,Vector3.left);
        Must(state.CargoCount==3,"cargo / ordinary impact leaves loose gear aboard");
        CargoImpact(15,Vector3.left);
        Must(state.CargoCount==2&&state.finds.Count(o=>o.airborne)==1,"cargo / hard impact spills one loose item");
        CargoImpact(15,Vector3.left);
        Must(state.CargoCount==2,"cargo / continuous contact cannot empty the bed");
        Settle();
        var loss=state.finds.FirstOrDefault(o=>o.source==0&&!o.bag&&!o.cargo);
        Must(loss!=null&&!loss.airborne&&loss.pos.y<.3f,"cargo / spilled item reaches ground");
        if(loss!=null){
            var bill=JsonUtility.FromJson<TownState>(JsonUtility.ToJson(state));
            bill.truck=Pawn-Vector3.forward*6;
            int cash=bill.wallet+bill.CargoValue;
            bill.Business("sellbed",0,Pawn);bill.Business("sellbed",0,Pawn);
            Must(bill.wallet==cash&&bill.sold==2&&bill.finds.Exists(o=>o.id==loss.id),"cargo / payout only once for delivered goods");
            Teleport(loss.pos+Vector3.right*.9f);Look();Request("take",loss.id);
            Must(loss.bag&&state.CargoCount==2&&state.BagCount==1,"cargo / recover spilled item");
        }
        // Exercise the real swept truck solver with a loaded vehicle on the
        // spawn lot, including the contact-to-spill path that a driver uses.
        var crashMotion=(speed,slide,steer,yawKick,recoil,bodyPitch,bodyLean,crashReady,shake);
        var barrier=new GameObject("Cargo proving wall");
        var stop=barrier.AddComponent<BoxCollider>();
        barrier.transform.position=V(29.5f,1.3f,-12);stop.size=V(.25f,2.6f,7);
        foreach(bool tied in new[]{true,false}){
            state=new TownState{loose=!tied};
            for(int i=0;i<8;i++)state.finds.Add(new Find{id=i+1,cargo=true,kind=i,wear=65});
            cargoCooldown=0;
            crashReady=float.PositiveInfinity;
            speed=16;slide=steer=yawKick=recoil=bodyPitch=bodyLean=0;
            SyncProps();Physics.SyncTransforms();
            for(int i=0;i<30&&speed>0;i++)Simulate(1f/60,Vector3.forward);
            Must(speed<0&&state.CargoCount==(tied?8:7)&&state.finds.Count(o=>o.airborne)==(tied?0:1),
                "cargo / full bed into actual barrier at 16 m/s, "+(tied?"secured":"loose"));
            Settle();
            Must(state.finds.Count==8&&state.finds.All(o=>!o.airborne&&(o.cargo||o.pos.y<.3f)),
                "cargo / retained or recoverable after actual crash, "+(tied?"secured":"loose"));
            state.finds.Clear();SyncProps();
        }
        barrier.SetActive(false);Destroy(barrier);
        (speed,slide,steer,yawKick,recoil,bodyPitch,bodyLean,crashReady,shake)=crashMotion;
        cargoCooldown=0;
        state=saved;marker=pin;markerName=original;notice="";
        Teleport(home-Vector3.up*.12f);yaw=backYaw;pitch=backPitch;Look();SyncProps();
        yield return null;
        HoldItem(1);Aim();
    }
}