using System.Collections.Generic;
using UnityEngine;
using static Scenery;
using static UnityEngine.Mathf;

// CARS owner. Swaps the bought car meshes for our own everywhere the town parks one. Keys, positions and
// the order of random numbers stay the same, so the hand-made layout does not move.
public partial class Scenery{
    static readonly Dictionary<string,CarMesh.Kind> showroom=new(){
        {"NormalCar1",CarMesh.Kind.Sedan},{"NormalCar2",CarMesh.Kind.Hatch},{"Taxi",CarMesh.Kind.Taxi},{"SUV",CarMesh.Kind.Suv},
        {"SportsCar",CarMesh.Kind.Coupe},{"Cop",CarMesh.Kind.Cruiser},{"SportsCar2",CarMesh.Kind.Gt}};
    void OpenShowroom(){
        int n=0;
        foreach(var car in showroom)if(streetModels.TryGetValue(car.Key,out var old)){
            streetModels[car.Key]=(CarBody(car.Value,n++*3+1,true,false),new[]{townMat});
            Object.Destroy(old.mesh);
        }
    }
    static CarMesh.Kind Variant(string key,Vector3 p,out int paint){
        int h=Abs(RoundToInt(p.x*7.3f+p.z*13.7f));paint=h;
        var kind=showroom[key];
        // The two everyday cars also come as a wagon and a van.
        return h%3!=0?kind:kind==CarMesh.Kind.Sedan?CarMesh.Kind.Wagon:kind==CarMesh.Kind.Hatch?CarMesh.Kind.Van:kind;
    }
    static Vector3 CarSize(CarMesh.Kind kind){var p=CarMesh.Plans[kind];return V(p.width+.08f,p.height,p.length+.2f);}
    // A parked car, no collider. Returns its size.
    Vector3 ParkCar(string key,Vector3 p,float yaw){
        var kind=Variant(key,p,out int paint);
        var t=Group(kind+" / parked",p,yaw);
        t.gameObject.AddComponent<MeshFilter>().sharedMesh=CarBody(kind,paint,true,false);
        t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=townMat;
        return CarSize(kind);
    }
    bool DressCar(PinebayLayout.Placement item,GameObject spawned){
        if(!showroom.ContainsKey(item.prefab.name))return false;
        foreach(var r in spawned.GetComponentsInChildren<MeshRenderer>())r.enabled=false;
        var t=spawned.transform;
        var size=ParkCar(item.prefab.name,t.position,t.eulerAngles.y);
        if(spawned.TryGetComponent<BoxCollider>(out var hull)){
            var s=t.lossyScale;
            hull.size=V(size.x/s.x,(size.y-.06f)/s.y,size.z/s.z);hull.center=V(0,size.y*.5f/s.y,0);
        }
        return true;
    }
}
