using UnityEngine;
using System.Collections.Generic;
using static Scenery;
using static UnityEngine.Mathf;

// All product meshes use the same local origin, including the small offsets
// of their handles, feet and lenses. Use those meshes to size the sweep.
public partial class Scenery {
    readonly Dictionary<int,Bounds> silhouettes=new Dictionary<int,Bounds>();
    public Bounds Silhouette(Find item){
        if(silhouettes.TryGetValue(item.kind,out Bounds bounds))return bounds;
        if(!productMeshes.ContainsKey(item.kind)){
            var template=ObjectModel(item);
            template.gameObject.SetActive(false);
            Object.Destroy(template.gameObject);
        }
        var pieces=productMeshes[item.kind];
        bounds=pieces[0].mesh.bounds;
        for(int i=1;i<pieces.Count;i++)bounds.Encapsulate(pieces[i].mesh.bounds);
        silhouettes[item.kind]=bounds;
        return bounds;
    }
}

public partial class Harbor {
    bool Inspecting=>page==""&&!Driving&&hands&&!holstered&&!testing&&Input.GetMouseButton(1);
    bool gearHintShown;
    float throwAt;
    int winding=-1;
    float ThrowCharge=>winding==held&&held>=0?Clamp01((Time.time-throwAt)/.78f):0;
    void HandleGear(){
        if(Inspecting){winding=-1;prompt=aimLabel=null;action="";return;}
        Aim();
        if(Input.GetKeyDown(KeyCode.G)&&action=="bed"){Request("loadall");return;}
        if(Input.GetKeyDown(KeyCode.R)&&action=="bed"){Request("straps");return;}
        if(Input.GetKeyDown(KeyCode.E)){Interact();return;}
        if(!hands||holstered||held!=winding)winding=-1;
        if(!hands||holstered)return;
        if(!gearHintShown&&Time.unscaledTime>=toastUntil){
            gearHintShown=true;
            Toast("RMB  Inspect     /     LMB  Place     /     Hold LMB  Throw");
        }
        if(Input.GetKeyDown(KeyCode.X)){winding=-1;Request("drop",held,pos+cam.transform.forward);return;}
        if(Input.GetMouseButtonDown(0)){winding=held;throwAt=Time.time;}
        if(winding==held){
            prompt=aimLabel=null;
            if(!Input.GetMouseButton(0)&&!Input.GetMouseButtonUp(0))winding=-1;
        }
        if(Input.GetMouseButtonUp(0)&&winding==held){
            float amount=ThrowCharge;
            winding=-1;
            if(amount<.25f)Request("place",held,cam.transform.forward);
            else Request("throw",held,cam.transform.forward*(1+amount));
        }
    }

    // Shared by local input and guest requests. Only the host can move an
    // item between bag, air, ground and truck or commit a sale.
    string ApplyAction(string op,int id,Vector3 actor,Vector3 point,int rot,int who){
        if(op=="throw"||op=="place"||op=="drop"){
            if(who==driver||who==passenger)return "Step out of the pickup first";
            Find item=state.finds.Find(t=>t.id==id);
            if(item==null||!item.bag)return "Item no longer in the bag";
            if(op=="drop")point=Vector3.ProjectOnPlane(point-actor,Vector3.up).normalized;
            if(!(point.sqrMagnitude>.8f&&point.sqrMagnitude<4.1f))return "Look for a clear spot";
            Physics.SyncTransforms();
            var eye=actor+Vector3.up*1.59f;
            Vector3 direction=point.normalized;
            float face=Atan2(direction.x,direction.z)*Rad2Deg;
            Quaternion angle=Quaternion.Euler(0,face,0);
            Bounds b=city.Silhouette(item);
            if(op=="place")return PlaceFromHand(item,b,eye,direction,angle,face);
            bool drop=op=="drop";
            float reach=(drop?.58f:.44f)+b.extents.z;
            Vector3 start=eye-Vector3.up*.14f;
            // A short underarm lob over a parked tailgate starts with a lift
            // above the rail. Limit assistance to a shallow, aimed, short throw.
            Vector3 toward=Vector3.ProjectOnPlane(state.Tail-actor,Vector3.up);
            bool lob=!drop&&driver<0&&state.CargoCount<state.CargoMax&&point.magnitude<=1.55f&&
                toward.sqrMagnitude<10&&Abs(direction.y)<.34f&&Vector3.Dot(toward.normalized,direction)>.90f;
            if(lob){
                float lift=Max(0,city.pickup.position.y+1.62f+b.extents.y-start.y);
                if(SweepItem(start,b,angle,Vector3.up*lift,out _))return "No overhead space";
                start+=Vector3.up*lift;
                direction=toward.normalized;
                reach=Min(reach,toward.magnitude*.55f);
            }
            Vector3 center=start+direction*reach;
            if(!ClearItem(start,b,angle)||!ClearItem(center,b,angle)||SweepItem(start,b,angle,direction*reach,out _))
                return "No room to release it";
            Vector3 momentum=drop?direction*.42f:LaunchSpeed(item,point.magnitude-1)*direction+Vector3.up*1.38f;
            if(lob){
                var target=city.pickup.TransformPoint(V(0,1.44f+b.extents.y,1.34f));
                float flight=Clamp(Vector3.Distance(center,target)/LaunchSpeed(item,point.magnitude-1),.31f,.63f);
                momentum=(target-center)/flight+Vector3.up*(4.905f*flight);
            }
            Launch(item,center-angle*b.center,face,momentum);
            return drop?"Dropped   /   "+item.Name:"";
        }
        if(op=="take"){
            var o=state.finds.Find(f=>f.id==id);
            if(o!=null&&o.source==0&&!o.bag&&!o.cargo&&
               (o.airborne||Physics.Linecast(actor+Vector3.up*1.59f,ItemCenter(o),~0,QueryTriggerInteraction.Ignore)))
                return "Move closer to the item";
        }
        if(op=="remove"){
            var support=state.builds.Find(s=>s.id==id);
            if(support!=null&&state.finds.Exists(f=>!f.bag&&!f.cargo&&f.source==0&&
               Vector3.ProjectOnPlane(f.pos-support.pos,Vector3.up).magnitude<TownState.Radius(support.kind)+.4f))
                return "Move your gear before dismantling this";
        }
        if((op=="load"||op=="loadall"||op=="unload"||op=="straps")&&driver>=0)return "Park and leave the pickup first";
        return state.Act(op,id,actor,point,rot);
    }
    static float Mass(Find o)=>Goods.list[o.kind].type switch {
        "tv"=>29,"case"=>16,"amp"=>12,"phone" or "watch"=>.25f,
        "drill"=>2.8f,"camera"=>1.2f,"guitar"=>3.1f,_=>4
    };
    static float Restitution(Find o)=>Goods.list[o.kind].type switch {
        "camera" or "phone" or "tv"=>.075f, // glass
        "guitar" or "amp"=>.17f,           // wood
        "drill" or "case" or "watch"=>.12f,// metal
        _=>.28f                            // plastic
    };
    float LaunchSpeed(Find item,float power){
        float size=city.Silhouette(item).size.magnitude;
        return Lerp(3.1f,12.5f,Clamp01(power))/(1+.25f*size+.034f*Mass(item));
    }
    static void Launch(Find item,Vector3 pivot,float face,Vector3 velocity){
        item.bag=item.cargo=false;
        item.positioned=item.airborne=true;
        item.source=0;item.pos=pivot;item.facing=face;item.motion=velocity;
    }
    Vector3 ItemCenter(Find o)=>o.positioned?
        o.pos+Quaternion.Euler(0,o.facing,0)*city.Silhouette(o).center:o.pos+Vector3.up*.36f;

    readonly Collider[] itemOverlaps=new Collider[24];
    readonly RaycastHit[] itemHits=new RaycastHit[24];
    bool ClearItem(Vector3 center,Bounds shape,Quaternion rotation){
        int count=Physics.OverlapBoxNonAlloc(center,shape.extents,itemOverlaps,rotation,~0,QueryTriggerInteraction.Ignore);
        for(int i=0;i<count;i++)if(!(itemOverlaps[i] is CharacterController))return false;
        return true;
    }
    bool SweepItem(Vector3 center,Bounds shape,Quaternion angle,Vector3 move,out RaycastHit closest){
        closest=default;
        float len=move.magnitude;
        if(len<.00001f)return false;
        Vector3 dir=move/len;
        int n=Physics.BoxCastNonAlloc(center,shape.extents,dir,itemHits,angle,len+.002f,~0,QueryTriggerInteraction.Ignore);
        for(int i=0;i<n;i++){
            RaycastHit h=itemHits[i];
            if(h.collider is CharacterController||Vector3.Dot(h.normal,dir)>=-.001f)continue;
            if(!closest.collider||h.distance<closest.distance)closest=h;
        }
        return closest.collider;
    }
    bool Occupied(Find self,Vector3 center,Bounds b,Quaternion angle){
        var box=new Bounds(center,RotatedSize(b.size,angle));
        foreach(var f in state.finds){
            if(f==self||f.bag||f.cargo||f.source>0||f.airborne)continue;
            Bounds other=city.Silhouette(f);
            if(box.Intersects(new Bounds(ItemCenter(f),RotatedSize(other.size,Quaternion.Euler(0,f.facing,0)))))return true;
        }
        return false;
    }
    static Vector3 RotatedSize(Vector3 size,Quaternion q){
        var width=q*Vector3.right*size.x;
        var depth=q*Vector3.forward*size.z;
        return V(Abs(width.x)+Abs(depth.x),size.y,Abs(width.z)+Abs(depth.z));
    }
    string PlaceFromHand(Find item,Bounds b,Vector3 eye,Vector3 dir,Quaternion angle,float face){
        bool hit=Physics.Raycast(eye,dir,out var h,2.75f,~0,QueryTriggerInteraction.Ignore);
        if(hit&&h.transform.IsChildOf(city.pickup)){
            if(!OverBed(h.point)||driver>=0)return "Aim at the open truck bed";
            return state.Business("load",item.id,eye-Vector3.up*1.59f);
        }
        if(!hit){
            var flat=Vector3.ProjectOnPlane(dir,Vector3.up).normalized;
            if(!Physics.Raycast(eye+flat*1.28f,Vector3.down,out h,2.12f,~0,QueryTriggerInteraction.Ignore))
                return "Aim at a flat surface";
        }
        if(h.normal.y<.97f||h.transform.IsChildOf(city.pickup)||MovingSupport(h.transform))return "Aim at a flat surface";
        var center=h.point+Vector3.up*(b.extents.y+.009f);
        var pivot=center-angle*b.center;
        if(Abs(pivot.x)>418.9f||Abs(pivot.z)>338.9f||!ClearItem(center,b,angle)||
           Physics.Linecast(eye,center,~0,QueryTriggerInteraction.Ignore)||Occupied(item,center,b,angle))
            return "Find a clear spot";
        // Require support on both sides of the base. A thin rail is not a shelf.
        for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2){
            Vector3 foot=h.point+angle*V(i*b.extents.x*.62f,.055f,j*b.extents.z*.62f);
            if(!Physics.Raycast(foot,Vector3.down,.11f,~0,QueryTriggerInteraction.Ignore))return "Move it away from the edge";
        }
        item.pos=pivot;item.facing=face;item.bag=false;item.positioned=true;
        item.motion=Vector3.zero;item.airborne=false;
        return "Placed   /   "+item.Name;
    }

    bool OverBed(Vector3 at){
        var p=city.pickup.InverseTransformPoint(at);
        return Abs(p.x)<1.02f&&p.z>.47f&&p.z<2.39f;
    }
    bool MovingSupport(Transform surface){
        foreach(var vehicle in drivers)if(vehicle&&surface.IsChildOf(vehicle))return true;
        return false;
    }
    void TickItems(float dt){
        bool settled=false;
        foreach(var f in state.finds){
            if(!f.airborne)continue;
            if(client){
                // Interpolate host snapshots only. A guest cannot grant itself cargo on landing.
                if(props.TryGetValue(f.id,out var view)){
                    var next=f.pos+f.motion*.045f;
                    view.position=Vector3.Lerp(view.position,next,1-Exp(-dt*30));
                }
                continue;
            }
            var b=city.Silhouette(f);
            var q=Quaternion.Euler(0,f.facing,0);
            float left=Min(.12f,dt);
            while(left>0&&f.airborne){
                float h=Min(left,1f/100);
                left-=h;
                f.motion.y-=9.81f*h;
                var delta=f.motion*h;
                if(SweepItem(f.pos+q*b.center,b,q,delta,out var hit)){
                    f.pos+=delta.normalized*Max(0,hit.distance-.004f);
                    float closing=Max(0,-Vector3.Dot(f.motion,hit.normal));
                    bool truck=hit.transform.IsChildOf(city.pickup);
                    if(hit.normal.y>.65f&&truck&&driver<0&&OverBed(f.pos)&&state.CargoCount<state.CargoMax){
                        f.cargo=true;f.airborne=false;f.motion=Vector3.zero;
                        state.loose=true;
                        Toast("Loaded   /   R at the tailgate to strap down");
                    }else{
                        float rebound=closing*Restitution(f);
                        var along=Vector3.ProjectOnPlane(f.motion,hit.normal);
                        f.motion=along*(hit.normal.y>.65f?.38f:.73f)+hit.normal*rebound;
                        if(hit.normal.y>.65f&&rebound<.72f){
                            if(truck||MovingSupport(hit.transform)||Occupied(f,f.pos+q*b.center,b,q)||f.pos.y>2.65f||
                               !Physics.Raycast(f.pos+q*b.center,Vector3.down,b.extents.y+.13f,~0,QueryTriggerInteraction.Ignore))
                                ResolveLanding(f,b,q);
                            f.motion=Vector3.zero;f.airborne=false;
                        }
                    }
                }else f.pos+=delta;
                if(f.pos.y< -1.5f||Abs(f.pos.x)>419||Abs(f.pos.z)>339){
                    ResolveLanding(f,b,q);f.motion=Vector3.zero;f.airborne=false;
                }
            }
            if(props.TryGetValue(f.id,out var model))model.position=f.pos;
            if(!f.airborne){
                settled=true;
                if(!f.cargo&&Distance(f.pos)<18)impact.PlayOneShot(scrub,.14f+.2f*Clamp01(Mass(f)/15));
            }
        }
        if(settled)Changed();
    }
    // A tall roof, a moving cab or the map boundary cannot keep a find
    // permanently. Prefer nearby clear ground, then the shared bag or van.
    void ResolveLanding(Find item,Bounds b,Quaternion q){
        var basePoint=V(Clamp(item.pos.x,-418,418),2.5f,Clamp(item.pos.z,-338,338));
        for(int i=1;i<=36;i++){
            float r=.56f*Sqrt(i);
            var from=basePoint+V(Cos(i*2.4f)*r,0,Sin(i*2.4f)*r);
            if(Abs(from.x)>418.9f||Abs(from.z)>338.9f||
               !Physics.Raycast(from,Vector3.down,out var hit,3.8f,~0,QueryTriggerInteraction.Ignore)||
               hit.normal.y<.95f||hit.transform.IsChildOf(city.pickup)||MovingSupport(hit.transform))continue;
            var c=hit.point+Vector3.up*(b.extents.y+.01f);
            if(!ClearItem(c,b,q)||Occupied(item,c,b,q))continue;
            item.pos=c-q*b.center;
            return;
        }
        if(state.BagCount<state.Capacity){item.bag=true;Toast("No safe landing. Returned to your bag.");}
        else {item.source=1;item.pos=TownState.Bins[0];Toast("No safe landing. Collect at Moving day.");}
    }
}