using UnityEngine;
using static Scenery;
using static UnityEngine.Mathf;

public partial class Scenery {
    readonly Transform[] webbing=new Transform[12];
    public static float BedScale(Bounds b,int columns)=>Min(.81f,Min((1.72f/columns-.058f)/b.size.x,.453f/b.size.z));
    public static Vector3 BedPosition(int slot,int columns)=>
        V((slot%columns-(columns-1)*.5f)*(1.72f/columns),1.121f,.77f+(slot/columns)*.52f);

    public void Straps(TownState town){
        int columns=town.rack?4:3,slot=0;
        if(!town.loose)foreach(var f in town.finds){
            if(!f.cargo||slot>=webbing.Length)continue;
            if(!webbing[slot]){
                var strap=webbing[slot]=Group("Ratchet strap",Vector3.zero,0,pickup);
                for(int j=0;j<3;j++)Box(strap,0,0,0,.043f,.015f,1,"ff9724");
                Box(strap,0,0,0,.068f,.067f,.024f,"374654");
                Box(strap,0,0,0,.036f,.039f,.028f,"efdcab");
            }
            var parts=webbing[slot];
            parts.gameObject.SetActive(true);
            var b=Silhouette(f);
            float scale=BedScale(b,columns);
            string type=Goods.list[f.kind].type;
            // Seat the strap on the casing. Don't run it across an aerial.
            float top=scale*(type switch {
                "radio"=>.412f, "tv"=>.516f, "case"=>.36f, "camera"=>.334f,
                _=>b.size.y
            })+.01f;
            float offset=type=="guitar"?0:b.extents.x*scale*.63f;
            parts.localPosition=BedPosition(slot,columns)+Vector3.right*offset;
            float depth=b.extents.z*scale+.009f;
            for(int j=0;j<3;j++){
                var segment=parts.GetChild(j);
                var a=j==0?V(0,0,-.25f):V(0,top,j==1?-depth:depth);
                var end=j==2?V(0,0,.25f):V(0,top,j==1?depth:-depth);
                segment.localPosition=(a+end)*.5f;
                segment.localRotation=Quaternion.FromToRotation(Vector3.forward,end-a);
                segment.localScale=V(.043f,.016f,(end-a).magnitude+.012f);
            }
            for(int j=3;j<=4;j++){
                parts.GetChild(j).localPosition=parts.GetChild(2).localPosition;
                parts.GetChild(j).localRotation=parts.GetChild(2).localRotation*Quaternion.Euler(90,0,0);
            }
            slot++;
        }
        for(int i=slot;i<webbing.Length;i++)if(webbing[i])webbing[i].gameObject.SetActive(false);
    }
}

public partial class Harbor {
    float cargoCooldown;
    // Untied things answer to the same forces as the people next to them: they slide across the boards,
    // lift when the truck drops away under them and rattle before anything leaves.
    void CargoSway(float dt){
        cargoCooldown=Max(0,cargoCooldown-dt);
        if(!state.loose||unrest<.01f&&lurch.sqrMagnitude<.00004f&&floaty<.004f)return;
        int slot=0;float t=Time.time;
        foreach(var f in state.finds)if(f.cargo&&props.TryGetValue(f.id,out var model)){
            PackModel(f,model,slot);
            float light=1/(1+Mass(f)*.035f),jump=.5f+.5f*Repeat(slot*.618f,1);
            float shake=unrest*light;
            var slip=V(Clamp(lurch.x*1.1f*light,-.15f,.15f),Clamp(floaty*1.25f*jump*light,0,.34f)+Abs(Sin(t*23+slot*2.1f))*shake*.05f,Clamp(lurch.z*1.1f*light,-.17f,.17f));
            model.localPosition+=slip;
            model.localRotation*=Quaternion.Euler(Sin(t*27+slot*1.7f)*shake*6+slip.z*70,Sin(t*3.1f+slot)*shake*9+slip.x*50,Sin(t*21+slot*2.9f)*shake*7-slip.x*110);
            slot++;
        }
    }

    // Only an actual, hard collision can lift loose goods over the side rail.
    // The rack helps retain them. Keep one spill per contact and leave the
    // load intact if the escape arc would start inside an obstacle.
    void CargoImpact(float closing,Vector3 normal){
        if(!state.loose||client||closing<7||cargoCooldown>0)return;
        float strongest=0;
        Find candidate=null;
        foreach(var item in state.finds){
            if(!item.cargo)continue;
            float margin=closing-(7.8f+Mass(item)*.14f+(state.rack?3.5f:0)-Restitution(item)*2);
            if(margin>strongest){strongest=margin;candidate=item;}
        }
        if(candidate==null)return;
        Vector3 lateral=Heading*Vector3.right;
        float side=Vector3.Dot(lateral,normal);
        float sign=Abs(side)>.1f?Sign(side):Sign(steer+.001f);
        var b=city.Silhouette(candidate);
        float face=state.heading+180;
        var q=Quaternion.Euler(0,face,0);
        var start=state.truck+Heading*V(.47f*sign,state.rack?2.16f:1.64f,1.44f);
        var center=start+q*b.center;
        if(!ClearItem(center,b,q)||SweepItem(center,b,q,lateral*sign*.9f,out _))return;
        Vector3 velocity=lateral*sign*Clamp(closing*.34f,3.8f,7)+Vector3.up*1.65f;
        Launch(candidate,start,face,velocity);
        cargoCooldown=.85f;
        string alert="Lost cargo   /   "+candidate.Name+"   /   Look beside the truck";
        Toast(alert);
        foreach(var peer in peers)if(peer.ready)peer.Send(new Packet{kind="note",text=alert});
        Changed();
    }
}