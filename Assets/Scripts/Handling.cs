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
        if(Input.GetKeyDown(KeyCode.T)&&action=="bed"&&state.HeavyCargo>0){Request("unheave",0,pos);return;}
        if(action=="sale-item"&&viewingOffer==target&&Input.GetKeyDown(KeyCode.T)){OpenHaggle(1,target);return;}
        if(StreetKeys())return;
        PryTick(Time.deltaTime);
        if(Input.GetKeyDown(KeyCode.E)){Interact();return;}
        bool free=hands&&!holstered&&tool==0&&Hauling==null&&carrying<0;
        if(!free||held!=winding)winding=-1;
        if(!free)return;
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
        if(op=="yardsale")return BuyYardItem(id,actor,who);
        if(op=="haggle"&&Mathf.RoundToInt(point.y)==1&&!AtTable(Mathf.RoundToInt(point.z),actor,who))return "Step up to the sale table";
        if((op=="heave"||op=="unheave")&&driver>=0)return "Park and leave the pickup first";
        if(op=="shop"&&id==0&&Near(actor,TownState.Desks[3],3.2f))op="rest";
        string core=CoreAction(op,id,actor,point,who);
        core??=FunAsk(op,id,actor,point,who);
        if(core!=null)return core;
        if(op=="throw"||op=="place"||op=="drop"){
            if(Seated(who))return "Step out of the pickup first";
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
            if(!ClearItem(start,b,angle)||!ClearItem(center,b,angle)||SweepItem(start,b,angle,direction*reach,out _)||
               Occupied(item,center,b,angle)||Occupied(item,start,b,angle))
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
               (o.airborne||Physics.Linecast(actor+Vector3.up*1.59f,ItemCenter(o),Solid,QueryTriggerInteraction.Ignore)))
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
        int count=Physics.OverlapBoxNonAlloc(center,shape.extents,itemOverlaps,rotation,Solid,QueryTriggerInteraction.Ignore);
        for(int i=0;i<count;i++)if(!(itemOverlaps[i] is CharacterController))return false;
        return true;
    }
    bool SweepItem(Vector3 center,Bounds shape,Quaternion angle,Vector3 move,out RaycastHit closest,bool skipTraffic=false){
        closest=default;
        float len=move.magnitude;
        if(len<.00001f)return false;
        Vector3 dir=move/len;
        int n=Physics.BoxCastNonAlloc(center,shape.extents,dir,itemHits,angle,len+.002f,Solid,QueryTriggerInteraction.Ignore);
        for(int i=0;i<n;i++){
            RaycastHit h=itemHits[i];
            if(h.collider is CharacterController||Vector3.Dot(h.normal,dir)>=-.001f||skipTraffic&&TrafficSurface(h.transform))continue;
            if(!closest.collider||h.distance<closest.distance)closest=h;
        }
        return closest.collider;
    }
    bool Occupied(Find self,Vector3 center,Bounds b,Quaternion angle){
        var box=new Bounds(center,RotatedSize(b.size,angle));
        foreach(var f in state.finds){
            if(f==self||f.bag||f.cargo||f.source>0)continue;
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
        bool hit=Physics.Raycast(eye,dir,out var h,2.75f,Solid,QueryTriggerInteraction.Ignore);
        if(hit&&h.transform.IsChildOf(city.pickup)){
            if(!OverBed(h.point)||driver>=0)return "Aim at the open truck bed";
            return state.Business("load",item.id,eye-Vector3.up*1.59f);
        }
        if(!hit){
            var flat=Vector3.ProjectOnPlane(dir,Vector3.up).normalized;
            if(!Physics.Raycast(eye+flat*1.28f,Vector3.down,out h,2.12f,Solid,QueryTriggerInteraction.Ignore))
                return "Aim at a flat surface";
        }
        if(h.normal.y<.97f||h.transform.IsChildOf(city.pickup)||MovingSupport(h.transform))return "Aim at a flat surface";
        var center=h.point+Vector3.up*(b.extents.y+.009f);
        var pivot=center-angle*b.center;
        if(!Region.Inside(pivot,1.1f)||Region.Void(pivot.x,pivot.z)||!ClearItem(center,b,angle)||
           Physics.Linecast(eye,center,Solid,QueryTriggerInteraction.Ignore)||Occupied(item,center,b,angle)||
           (SweepItem(eye,b,angle,center-eye,out var path)&&path.collider!=h.collider))
            return "Find a clear spot";
        // Require support on both sides of the base. A thin rail is not a shelf.
        for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2){
            Vector3 foot=h.point+angle*V(i*b.extents.x*.62f,.055f,j*b.extents.z*.62f);
            if(!Physics.Raycast(foot,Vector3.down,.11f,Solid,QueryTriggerInteraction.Ignore))return "Move it away from the edge";
        }
        item.pos=pivot;item.facing=face;item.bag=false;item.positioned=true;
        item.motion=Vector3.zero;item.airborne=false;
        return "Placed   /   "+item.Name;
    }

    bool OverBed(Vector3 at){
        var p=city.pickup.InverseTransformPoint(at);
        return Abs(p.x)<1.02f&&p.z>.47f&&p.z<2.39f;
    }
    bool MovingSupport(Transform surface)=>TrafficSurface(surface)||surface.GetComponentInParent<YardFixture>()!=null;
    bool TrafficSurface(Transform surface){
        foreach(var vehicle in drivers)if(vehicle&&surface.IsChildOf(vehicle))return true;
        return false;
    }
    // The host advances all loose finds on one timeline. Resolve the first
    // contact before moving the rest of the step, including on slow frames.
    readonly struct GearBody {
        public readonly Find item;
        public readonly Bounds shape;
        public readonly Quaternion rotation;
        public readonly Vector3 right,forward,offset,trafficSpeed;
        public readonly Transform vehicle;
        public GearBody(Find item,Bounds shape,Quaternion rotation,Transform vehicle=null,Vector3 velocity=default){
            this.item=item;this.shape=shape;this.rotation=rotation;
            this.vehicle=vehicle;trafficSpeed=velocity;
            right=rotation*Vector3.right;forward=rotation*Vector3.forward;offset=rotation*shape.center;
        }
        public Vector3 Center=>item==null?offset:item.pos+offset;
        public Vector3 Velocity=>item==null?trafficSpeed:item.airborne?item.motion:Vector3.zero;
        public float RadiusOn(Vector3 axis){
            var e=shape.extents;
            return e.x*Abs(Vector3.Dot(axis,right))+e.z*Abs(Vector3.Dot(axis,forward))+e.y*Abs(axis.y);
        }
    }
    readonly List<GearBody> looseGear=new List<GearBody>();
    readonly List<GearBody> roadBodies=new List<GearBody>(Cars);
    struct GearContact {
        public GearBody body,other;
        public Transform surface;
        public Vector3 normal;
        public float time;
    }

    // Products have yaw but no roll or pitch in world space. Project the
    // relative path onto the four horizontal face normals plus the vertical.
    static void FindGearContact(GearBody a,GearBody b,float remaining,ref GearContact best){
        var relative=a.Center-b.Center+b.trafficSpeed*remaining;
        if(relative.sqrMagnitude>(b.vehicle?36:9))return;
        Vector3 velocity=a.Velocity-b.Velocity;
        float enter=float.NegativeInfinity,exit=best.time;
        Vector3 normal=Vector3.zero;
        for(int i=0;i<5;i++){
            Vector3 axis=i switch{0=>Vector3.up,1=>a.right,2=>a.forward,3=>b.right,_=>b.forward};
            float r=a.RadiusOn(axis)+b.RadiusOn(axis);
            float p=Vector3.Dot(relative,axis),v=Vector3.Dot(velocity,axis);
            if(Abs(v)<.00001f){
                if(Abs(p)>r)return;
                continue;
            }
            float t=-p/v,span=r/Abs(v);
            if(t-span>enter){enter=t-span;normal=-Sign(v)*axis;}
            exit=Min(exit,t+span);
            if(enter>exit)return;
        }
        // Already separating or initially overlapped. Don't invent an impact
        // normal for spawn overlaps, especially when traffic wraps the map.
        if(enter<-.00001f||exit<0)return;
        best=new GearContact{body=a,other=b,surface=b.vehicle,normal=normal,time=Max(0,enter)};
    }

    GearContact NextGearContact(float horizon,float remaining){
        var best=new GearContact{time=horizon};
        for(int i=0;i<looseGear.Count;i++){
            var a=looseGear[i];
            if(a.item.bag||a.item.cargo||a.item.source>0)continue;
            if(a.item.airborne){
                var delta=a.Velocity*horizon;
                if(SweepItem(a.Center,a.shape,a.rotation,delta,out var hit,true)){
                    float t=hit.distance/a.Velocity.magnitude;
                    if(t<=best.time)best=new GearContact{body=a,surface=hit.transform,normal=hit.normal,time=t};
                }
                for(int j=0;j<looseGear.Count;j++){
                    var b=looseGear[j];
                    if(i==j||b.item.bag||b.item.cargo||b.item.source>0||b.item.airborne&&j<i)continue;
                    FindGearContact(a,b,0,ref best);
                }
            }
            foreach(var car in roadBodies)
                if(a.item.airborne||car.trafficSpeed.sqrMagnitude>.0001f)FindGearContact(a,car,remaining,ref best);
        }
        return best;
    }

    // Wake resting gear only if hit hard enough. Tiny closing speeds at
    // contact should not cause perpetual wake/sleep or incremental drift.
    bool ResolveGearContact(GearContact hit){
        var a=hit.body;
        var f=a.item;
        Vector3 n=hit.normal;
        var other=hit.other.item;
        float closing=Max(0,-Vector3.Dot(a.Velocity-hit.other.Velocity,n));
        f.pos+=n*.003f;
        if(other!=null){
            float restitution=Min(Restitution(f),Restitution(other));
            float impulse=(1+restitution)*closing/(1/Mass(f)+1/Mass(other));
            f.motion+=n*(impulse/Mass(f));
            bool wake=!other.airborne&&impulse/Mass(other)>.3f&&Abs(n.y)<.65f;
            if(wake)other.airborne=true;
            if(other.airborne)other.motion-=n*(impulse/Mass(other));
            // No stacking on a removable item. Settle a gentle vertical hit
            // beside it before it can bounce in place or hang in mid-air.
            if(!other.airborne&&n.y>.65f&&f.motion.y<.72f){
                ResolveLanding(f,a.shape,a.rotation);
                f.motion=Vector3.zero;f.airborne=false;
                return true;
            }
            return wake;
        }
        bool truck=hit.surface.IsChildOf(city.pickup);
        if(n.y>.65f&&truck&&driver<0&&OverBed(f.pos)&&state.CargoCount<state.CargoMax){
            f.cargo=true;f.airborne=false;f.motion=Vector3.zero;
            state.loose=true;
            Toast("Loaded   /   R at the tailgate to strap down");
            return true;
        }
        bool wasFlying=f.airborne;
        float rebound=closing*Restitution(f);
        var along=Vector3.ProjectOnPlane(f.motion,n);
        f.motion=along*(n.y>.65f?.38f:.73f)+n*(rebound+Vector3.Dot(hit.other.trafficSpeed,n));
        if(hit.other.vehicle&&Abs(n.x)>.8f&&closing>.4f){
            // A bumper redirects loose gear toward the near shoulder.
            float side=Sign(a.Center.z-hit.other.Center.z);
            f.motion.z+=side*Min(2.6f,closing*.3f);
            f.motion=Vector3.ClampMagnitude(f.motion,14);
            f.airborne=true;
        }
        if(n.y>.65f&&rebound<.72f){
            if(truck||MovingSupport(hit.surface)||Occupied(f,a.Center,a.shape,a.rotation)||f.pos.y>Region.Ground(f.pos.x,f.pos.z)+2.65f||
               !Physics.Raycast(a.Center,Vector3.down,a.shape.extents.y+.13f,Solid,QueryTriggerInteraction.Ignore))
                ResolveLanding(f,a.shape,a.rotation);
            f.motion=Vector3.zero;f.airborne=false;
            DropSound(f,closing);
            return true;
        }
        return wasFlying!=f.airborne;
    }

    bool SimulateGear(float dt){
        if(dt<=0)return false;
        looseGear.Clear();
        foreach(var f in state.finds)
            if(!f.bag&&!f.cargo&&f.source==0&&(f.airborne||f.positioned))
                looseGear.Add(new GearBody(f,city.Silhouette(f),Quaternion.Euler(0,f.facing,0)));
        if(looseGear.Count==0)return false;
        float remaining=Min(.12f,dt);
        roadBodies.Clear();
        for(int i=0;i<Cars;i++){
            Transform car=drivers[i];
            if(!car||!car.gameObject.activeInHierarchy)continue;
            bool nearby=false;
            foreach(var obj in looseGear)if((obj.Center-car.position).sqrMagnitude<100){nearby=true;break;}
            if(!nearby||!car.TryGetComponent<BoxCollider>(out var hull))continue;
            // Traffic moves once per frame, capped at 75 ms.
            var velocity=CarVelocity(i)*Min(1,.075f/remaining);
            roadBodies.Add(new GearBody(null,hull.bounds,Quaternion.identity,car,velocity));
        }
        bool changed=false;
        while(remaining>.000001f){
            float slice=Min(remaining,.01f);
            foreach(var body in looseGear)if(body.item.airborne)body.item.motion.y-=9.81f*slice;
            // A bounded pass cannot loop forever in a pinched corner.
            for(int contacts=0;contacts<8&&slice>.000001f;contacts++){
                var hit=NextGearContact(slice,remaining);
                foreach(var body in looseGear)if(body.item.airborne)body.item.pos+=body.item.motion*hit.time;
                remaining-=hit.time;
                slice-=hit.time;
                if(hit.body.item==null)break;
                changed|=ResolveGearContact(hit);
            }
            remaining-=slice;
            foreach(var body in looseGear){
                var f=body.item;
                if(f.airborne&&(f.pos.y< -1.5f||!Region.Inside(f.pos)||Region.Void(f.pos.x,f.pos.z))){
                    ResolveLanding(f,body.shape,body.rotation);f.motion=Vector3.zero;f.airborne=false;
                    changed=true;
                }
            }
        }
        return changed;
    }

    void TickItems(float dt){
        if(client){
            // Interpolate host snapshots only. A guest cannot grant itself cargo on landing.
            foreach(var f in state.finds)if(f.airborne&&props.TryGetValue(f.id,out var view)){
                var next=f.pos+f.motion*.045f;
                view.position=Vector3.Lerp(view.position,next,1-Exp(-dt*30));
            }
            return;
        }
        bool changed=SimulateGear(dt);
        foreach(var body in looseGear){
            var f=body.item;
            if(f.airborne&&props.TryGetValue(f.id,out var view))view.position=f.pos;
        }
        if(changed)Changed();
    }
    // A tall roof, a moving cab or the map boundary cannot keep a find
    // permanently. Prefer nearby clear ground, then the shared bag or van.
    void ResolveLanding(Find item,Bounds b,Quaternion q){
        var basePoint=V(Clamp(item.pos.x,Region.West+2,Region.East-2),0,Clamp(item.pos.z,Region.South+2,Region.North-2));
        for(int i=1;i<=36;i++){
            float r=.56f*Sqrt(i);
            var from=basePoint+V(Cos(i*2.4f)*r,0,Sin(i*2.4f)*r);
            from.y=Region.Ground(from.x,from.z)+2.5f;
            if(!Region.Inside(from,1.1f)||Region.Void(from.x,from.z)||
               !Physics.Raycast(from,Vector3.down,out var hit,3.8f,Solid,QueryTriggerInteraction.Ignore)||
               hit.normal.y<.95f||hit.transform.IsChildOf(city.pickup)||MovingSupport(hit.transform))continue;
            var c=hit.point+Vector3.up*(b.extents.y+.01f);
            if(!ClearItem(c,b,q)||Occupied(item,c,b,q))continue;
            item.pos=c-q*b.center;
            return;
        }
        if(state.BagCount<state.Capacity){item.bag=true;Toast("No safe landing. Returned to your bag.");}
        else {item.source=1;item.pos=TownState.Bins[0];Toast("No safe landing. It's waiting at the "+TownState.BinNames[0].ToLowerInvariant()+".");}
    }
}
