using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using static UnityEngine.Mathf;
using static Scenery;

public partial class Scenery {
    // All items stand on local y=0 facing -Z. Cache a combined, shared mesh per material.
    readonly Dictionary<int,List<(Mesh mesh, Material material)>> productMeshes = new Dictionary<int,List<(Mesh,Material)>>();
    public Transform ObjectModel(Find o){
        if(!productMeshes.TryGetValue(o.kind,out var pieces)){
            var master=Group("Product pattern",Vector3.zero);
            Product(master,o.kind);
            pieces=new List<(Mesh,Material)>();
            foreach(var batch in master.GetComponentsInChildren<MeshFilter>().GroupBy(m=>m.GetComponent<MeshRenderer>().sharedMaterial)){
                var mesh=new Mesh{name=o.Name};
                mesh.CombineMeshes(batch.Select(m=>new CombineInstance{
                    mesh=m.sharedMesh,transform=master.worldToLocalMatrix*m.transform.localToWorldMatrix
                }).ToArray());
                pieces.Add((mesh,batch.Key));
            }
            productMeshes[o.kind]=pieces;
            master.gameObject.SetActive(false);
            Object.Destroy(master.gameObject);
        }
        var model=Group(o.Name,o.pos+Vector3.up*.085f,(o.id*47)%55-27);
        foreach(var part in pieces){
            var child=Group(part.material.name,Vector3.zero,0,model).gameObject;
            child.AddComponent<MeshFilter>().sharedMesh=part.mesh;
            child.AddComponent<MeshRenderer>().sharedMaterial=part.material;
        }
        return model;
    }
    const string brass="e6a14a",chrome="cdd5de",ink="292430",leather="6d3e2e";
    Transform Cap(Transform t,float x,float y,float z,float r,float depth,string col,int n=16){
        var knob=Cone(t,V(x,y,z),r,depth,col,n,1);
        knob.localEulerAngles=V(-90,0,0);
        return knob;
    }
    void Hoop(Transform t,Vector3 center,float r,float thickness,string col,int n=24){
        Vector3 p=center+Vector3.right*r;
        for(int i=1;i<=n;i++){
            float a=PI*2*i/n;
            var q=center+V(Cos(a),Sin(a),0)*r;
            Beam(t,p,q,thickness,col);p=q;
        }
    }
    void DeskFan(Transform t,int kind){
        string finish=kind==5?"e58d32":"2bb0ac";
        Cone(t,Vector3.zero,.216f,.032f,ink,20,1);
        Cone(t,V(0,.032f,0),.216f,.055f,finish,20,.89f);
        Cone(t,V(0,.087f,0),.19f,.036f,ivory,20,.45f);
        Cone(t,V(0,.12f,.018f),.084f,.29f,finish,12,.57f);
        for(int k=-1;k<=1;k++)Cone(t,V(k*.052f,.10f,-.118f),.019f,.027f,k==1?red:ink,8,1);
        var head=Group("Tilt housing",V(0,.548f,.012f),0,t);
        head.localEulerAngles=V(6,0,0);
        // Enclosed motor, yoke and side pins
        Cap(head,0,0,.183f,.123f,.162f,finish);
        Cap(head,0,0,.194f,.102f,.011f,ink);
        for(int s=-1;s<=1;s+=2){
            Beam(t,V(0,.204f,0),V(s*.297f,.308f,0),.031f,ink);
            Beam(t,V(s*.297f,.308f,0),V(s*.297f,.55f,0),.031f,ink);
            Limb(t,V(s*.252f,.548f,0),V(s*.325f,.548f,0),.046f,finish,.83f);
        }
        for(int k=0;k<5;k++){
            var blade=Group("Paddle",Vector3.zero,0,head);
            blade.localEulerAngles=V(0,0,k*72+16);
            Oval(blade,V(.028f,.138f,0),V(.068f,.119f,.024f),finish).localEulerAngles=V(0,18,-16);
        }
        Cap(head,0,0,.02f,.078f,.087f,ink);
        foreach(float z in new[]{-.055f,.064f})Hoop(head,V(0,0,z),.274f,.016f,ink);
        Hoop(head,V(0,0,-.093f),.212f,.009f,chrome);
        Hoop(head,V(0,0,-.111f),.137f,.008f,chrome);
        for(int j=0;j<20;j++){
            float a=PI*j/10;
            Vector3 n=V(Cos(a),Sin(a),0);
            Vector3 outer=n*.274f;
            Beam(head,outer+V(0,0,.064f),outer+V(0,0,-.055f),.01f,ink);
            Beam(head,outer+V(0,0,-.055f),n*.189f+V(0,0,-.105f),.008f,chrome);
            Beam(head,n*.189f+V(0,0,-.105f),n*.045f+V(0,0,-.127f),.008f,chrome);
        }
        Cap(head,0,0,-.067f,.069f,.068f,ink);
        Cap(head,0,0,-.135f,.054f,.009f,finish);
        Cap(head,0,0,-.144f,.02f,.005f,ivory);
    }
    void Product(Transform t,int k){
        switch(Goods.list[k].type){
            case "fan": DeskFan(t,k); break;
            case "guitar":{
                string body=k==3?"b24532":"e6a55a";
                Oval(t,V(0,.199f,0),V(.213f,.199f,.089f),body);
                Oval(t,V(0,.407f,0),V(.162f,.141f,.082f),body);
                // Keep the headstock clear of the 84 cm opening at the pawn display scale.
                Box(t,0,.65f,0,.082f,.68f,.071f,leather);
                Box(t,0,.68f,-.044f,.086f,.55f,.021f,ink);
                Box(t,0,1.003f,0,.114f,.157f,.063f,body);
                Cap(t,0,.341f,-.035f,.09f,.044f,ivory);
                Cap(t,0,.341f,-.079f,.078f,.007f,ink);
                Box(t,0,.157f,-.087f,.21f,.035f,.018f,leather);
                for(int n=0;n<11;n++)Box(t,0,.48f+n*.041f,-.057f,.084f,.006f,.009f,brass);
                for(int s=-1;s<=1;s+=2)for(int n=1;n<4;n++){
                    Beam(t,V(s*n*.011f,.159f,-.097f),V(s*n*.011f,.989f,-.061f),.003f,ivory);
                    Cap(t,s*.061f,.918f+n*.046f,.013f,.017f,.041f,chrome,8);
                }
                break;
            }
            case "watch":{
                Box(t,0,.041f,0,.46f,.082f,.246f,navy);
                Box(t,0,.068f,0,.468f,.012f,.254f,brass);
                Box(t,0,.262f,.091f,.453f,.383f,.049f,navy);
                Box(t,0,.262f,.063f,.422f,.349f,.015f,ink);
                for(int i=-4;i<=4;i++)Box(t,0,.252f+i*.041f,.029f,.123f,.036f,.056f,brass);
                Cap(t,0,.256f,.058f,.138f,.09f,brass,24);
                Cap(t,0,.256f,-.033f,.118f,.013f,glass,24);
                for(int i=0;i<12;i++){
                    float a=PI*i/6;
                    Box(t,.096f*Sin(a),.256f+.096f*Cos(a),-.051f,.009f,.023f,.01f,ivory).localEulerAngles=V(0,0,-i*30);
                }
                Beam(t,V(0,.256f,-.059f),V(.077f,.295f,-.059f),.009f,ivory);
                Beam(t,V(0,.256f,-.058f),V(-.054f,.291f,-.058f),.013f,ivory);
                break;
            }
            case "phone":{
                Box(t,0,.206f,0,.216f,.412f,.041f,ink);
                Box(t,0,.204f,-.023f,.194f,.363f,.01f,k==6?glass:"6d578f");
                Box(t,0,.377f,-.03f,.061f,.018f,.006f,black);
                for(int i=-1;i<=1;i++)for(int j=0;j<3;j++)
                    Box(t,i*.059f,.091f+j*.059f,-.03f,.039f,.039f,.006f,new[]{gold,red,ivory,aqua,brass,chrome}[(i+1+j*2)%6]);
                Box(t,0,.042f,-.031f,.094f,.006f,.004f,ivory);
                break;
            }
            case "camera":{
                Box(t,0,.162f,0,.553f,.324f,.241f,k==2?ink:ivory);
                Box(t,0,.294f,0,.562f,.078f,.248f,k==2?chrome:"df6138");
                Box(t,.171f,.293f,-.131f,.13f,.043f,.025f,glass);
                Cone(t,V(-.18f,.333f,0),.038f,.032f,red,12,1);
                Cap(t,-.024f,.152f,-.107f,.14f,.078f,steel);
                Cap(t,-.024f,.152f,-.183f,.131f,.066f,black);
                Cap(t,-.024f,.152f,-.249f,.089f,.013f,glass);
                Cap(t,-.024f,.152f,-.262f,.057f,.008f,"123042");
                Cap(t,-.058f,.189f,-.27f,.019f,.004f,"98ecfe");
                break;
            }
            case "drill":{
                Box(t,0,.058f,0,.281f,.116f,.214f,ink);
                Box(t,0,.093f,0,.29f,.036f,.22f,gold);
                Box(t,-.018f,.224f,0,.136f,.263f,.148f,ink).localEulerAngles=V(0,0,12);
                Box(t,.084f,.301f,0,.049f,.077f,.117f,red);
                Limb(t,V(-.218f,.397f,0),V(.224f,.397f,0),.121f,gold,.93f);
                Limb(t,V(.221f,.397f,0),V(.333f,.397f,0),.109f,ink,.51f);
                Limb(t,V(.333f,.397f,0),V(.443f,.397f,0),.024f,chrome,.75f);
                for(int i=0;i<4;i++)Box(t,-.179f+i*.031f,.409f,-.121f,.013f,.051f,.012f,ink);
                break;
            }
            case "case":{
                string shell=k==1?"21ada9":"945035";
                Box(t,0,.179f,0,.697f,.358f,.326f,shell);
                Box(t,0,.251f,0,.708f,.045f,.344f,ink);
                for(int s=-1;s<=1;s+=2){
                    Box(t,s*.23f,.25f,-.179f,.073f,.117f,.031f,chrome);
                    Box(t,s*.23f,.274f,-.198f,.045f,.02f,.013f,ink);
                    Box(t,s*.321f,.175f,0,.03f,.351f,.34f,leather);
                }
                Handle(t,.354f);
                break;
            }
            case "radio": PortableRadio(t,k); break;
            case "tv":{
                Box(t,0,.274f,0,.736f,.484f,.453f,k==4?leather:steel);
                Box(t,0,.28f,-.232f,.709f,.45f,.019f,ink);
                Box(t,-.065f,.28f,-.249f,.531f,.373f,.025f,glass);
                Box(t,-.065f,.28f,-.263f,.506f,.342f,.02f,"579799");
                for(int i=0;i<6;i++)Box(t,.267f,.125f+i*.022f,-.254f,.091f,.009f,.016f,steel);
                for(int s=-1;s<=1;s+=2){
                    Box(t,.267f*s,.017f,0,.091f,.034f,.388f,ink);
                    Cap(t,.267f,.363f+s*.057f,-.245f,.043f,.029f,ivory);
                    Beam(t,V(0,.512f,0),V(.191f*s,.683f,0),.014f,ink);
                }
                break;
            }
            default:{
                Box(t,0,.298f,0,.493f,.596f,.31f,k==7?leather:ink);
                Box(t,0,.298f,-.16f,.453f,.556f,.02f,black);
                Box(t,0,.513f,-.182f,.411f,.085f,.024f,brass);
                for(int i=-2;i<=2;i++)Cap(t,i*.069f,.51f,-.192f,.023f,.026f,black,8);
                Cap(t,0,.244f,-.171f,.201f,.036f,steel,24);
                Cap(t,0,.244f,-.207f,.179f,.012f,ink,24);
                Cap(t,0,.244f,-.219f,.075f,.035f,brass);
                break;
            }
        }
    }
    void PortableRadio(Transform t,int kind){
        string shell=kind==0?"d9443c":"e87522";
        // The narrow sides and rounded shoulders stand out once the player turns it.
        Box(t,0,.204f,0,.615f,.408f,.25f,shell);
        for(int s=-1;s<=1;s+=2){
            Box(t,s*.3255f,.204f,0,.036f,.336f,.25f,shell);
            for(int y=0;y<2;y++)
                Cap(t,s*.3075f,.036f+.336f*y,.124f,.036f,.248f,shell,12);
            Box(t,.343f*s,.204f,.043f,.004f,.307f,.009f,ink);
            Box(t,.126f*s,.448f,0,.032f,.093f,.043f,chrome);
            Box(t,.126f*s,.412f,0,.053f,.011f,.064f,ink);
        }
        Limb(t,V(-.149f,.493f,0),V(.149f,.493f,0),.026f,leather,1);
        for(int s=-1;s<=1;s+=2)
            Limb(t,V(s*.101f,.493f,0),V(s*.116f,.493f,0),.028f,brass,1);
        var mast=V(.224f,.407f,.082f);
        var tip=V(.341f,.652f,.082f);
        var joint=Vector3.Lerp(mast,tip,.56f);
        Cone(t,mast,.026f,.021f,ink,10,.81f);
        Limb(t,mast,joint,.011f,chrome,.88f);
        Limb(t,joint,tip,.006f,chrome,1);
        Ball(t,tip.x,tip.y,tip.z,.022f,ink);

        // Analogue dial, needle, cloth grille and enamel knobs.
        Box(t,0,.325f,-.132f,.616f,.099f,.031f,ivory);
        Box(t,0,.326f,-.152f,.584f,.069f,.014f,ink);
        for(int i=-10;i<=10;i++){
            Box(t,i*.026f,.341f,-.161f,.005f,i%5==0?.034f:.017f,.004f,ivory);
            if(i%2==0)Box(t,i*.026f,.307f,-.161f,.012f,.008f,.004f,aqua);
        }
        Box(t,kind==0?.067f:-.191f,.327f,-.164f,.01f,.071f,.004f,red);
        Box(t,-.081f,.143f,-.132f,.457f,.213f,.016f,ink);
        for(int i=-3;i<=3;i++)Box(t,-.081f,.143f+i*.029f,-.145f,.452f,.012f,.017f,brass);
        Box(t,-.239f,.203f,-.158f,.1f,.041f,.012f,ivory);
        for(int j=0;j<2;j++){
            float y=.087f+j*.118f;
            Cap(t,.235f,y,-.124f,.054f,.039f,ink);
            Cap(t,.235f,y,-.163f,.042f,.014f,ivory);
            Beam(t,V(.235f,y,-.179f),V(.217f+.044f*j,y+.029f,-.179f),.007f,ink);
            Beam(t,V(-.267f+.034f*j,.193f,-.166f),V(-.245f+.034f*j,.213f,-.166f),.009f,shell);
        }
        // Vented rear panel, battery door with thumb grooves and slotted screws.
        Box(t,0,.201f,.127f,.588f,.317f,.009f,leather);
        for(int i=-9;i<=9;i++)Box(t,i*.024f,.277f,.132f,.012f,.105f,.006f,ink);
        Box(t,0,.132f,.132f,.377f,.12f,.006f,ink);
        Box(t,0,.132f,.136f,.363f,.107f,.005f,leather);
        for(int i=0;i<3;i++)Box(t,0,.15f+.011f*i,.14f,.061f,.005f,.005f,ink);
        for(int s=-1;s<=1;s+=2)for(int j=0;j<2;j++){
            float y=.073f+.253f*j;
            Cap(t,s*.261f,y,.139f,.012f,.01f,chrome,8);
            Box(t,s*.261f,y,.14f,.018f,.004f,.003f,ink).localEulerAngles=V(0,0,s*35);
        }
    }
    void Handle(Transform t,float y){
        for(int s=-1;s<=1;s+=2)Box(t,s*.127f,y+.043f,0,.036f,.093f,.043f,chrome);
        Box(t,0,y+.091f,0,.278f,.041f,.052f,ink);
    }
    // Both palms support wide objects. The handset frees the other hand.
    public Transform Carry(Find f,Transform cam){
        var carry=Group("In hand",Vector3.zero,0,cam);
        var item=ObjectModel(f);item.SetParent(carry,false);
        var arms=Group("Arms",Vector3.zero,0,carry);
        item.localPosition=Vector3.zero;item.localRotation=Quaternion.identity;
        (float scale,float half,float front)=Goods.list[f.kind].type switch {
            "fan"=>(.335f,.19f,.142f),
            "phone"=>(.527f,.108f,.026f),
            "camera"=>(.47f,.276f,.13f),
            "guitar"=>(.30f,.19f,.06f),
            "watch"=>(.462f,.23f,.122f),
            "case"=>(.45f,.349f,.163f),
            "tv"=>(.412f,.366f,.229f),
            "drill"=>(.50f,.142f,.11f),
            "radio"=>(.44f,.344f,.127f),
            _=>(.445f,.246f,.161f)
        };
        item.localScale=Vector3.one*scale;
        float width=scale*half,depth=scale*front;
        const string skin="eba36d",warm="d58657";
        bool phone=Goods.list[f.kind].type=="phone";
        for(int s=-1;s<=1;s+=2){
            if(phone&&s<0)continue;
            var arm=Group(s<0?"Left":"Right",Vector3.zero,0,arms);
            bool sideGrip=s==1&&(phone||Goods.list[f.kind].type=="radio");
            var wrist=V(s*(width+.027f),sideGrip?.021f:-.022f,-depth-.037f);
            var elbow=V(s*.31f,-.21f,-.32f);
            Vector3 cuff=Vector3.Lerp(wrist,elbow,.24f);
            // Gesture pivots are in wrist space. Keep the sleeve independent
            // so that opening the thumb doesn't also turn the elbow.
            var palm=Group("Wrist",wrist,0,arm);
            var thumbBase=Group("Thumb",Vector3.zero,0,palm);
            var digits=Group("Knuckles",V(0,sideGrip?.03f:.006f,.049f),0,palm);
            var thumbParts=Group("Skin",-wrist,0,thumbBase);
            var fingers=Group("Skin",-wrist-digits.localPosition,0,digits);
            var grip=Group("Palm",-wrist,0,palm);
            Limb(arm,elbow,cuff,.082f,"304665",.71f);
            Limb(arm,cuff,Vector3.Lerp(cuff,wrist,.32f),.062f,"192944",.96f);
            Limb(arm,cuff,wrist,.046f,warm,.93f);
            if(sideGrip){
                Oval(grip,V(width+.027f,.051f,-depth*.38f),V(.032f,.056f,depth*.7f+.025f),skin);
                for(int j=0;j<4;j++){
                    float y=.024f+.02f*j;
                    var knuckle=V(width+.013f,y,depth+.011f);
                    Limb(fingers,V(width+.019f,y,-.002f),knuckle,.012f,skin,.94f);
                    Limb(fingers,knuckle,V(width-(phone?.052f:.029f),y+.005f,depth+.014f),.011f,skin,.91f);
                }
                var thumb=V(width+.022f,.066f,-depth-.019f);
                var pad=V(width-(phone?.026f:.008f),.097f,-depth-.018f);
                Limb(thumbParts,wrist,thumb,.026f,skin,.78f);
                Limb(thumbParts,thumb,pad,.021f,skin,.82f);
                Ball(thumbParts,pad.x,pad.y,pad.z,.034f,skin);
                continue;
            }
            Oval(grip,V(s*(width+.013f),-.01f,-depth*.62f),V(.038f,.048f,depth*.62f+.041f),skin);
            for(int j=0;j<4;j++){
                var a=V(s*(width+.018f),-.016f,-depth*.58f+j*(depth*.45f+.004f));
                var b=a+V(-s*(.047f+.009f*Sin(j)),0,.004f);
                Limb(fingers,a,b,.014f,skin,.91f);
                Ball(fingers,b.x,b.y,b.z,.024f,skin);
            }
            Vector3 joint=V((width+.007f)*s,.032f,-depth-.019f);
            Vector3 tip=V((width-.026f)*s,.062f,-depth-.016f);
            Limb(thumbParts,wrist,joint,.026f,skin,.79f);
            Limb(thumbParts,joint,tip,.021f,skin,.83f);
            Ball(thumbParts,tip.x,tip.y,tip.z,.034f,skin);
        }
        foreach(var r in carry.GetComponentsInChildren<Renderer>()){
            r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            r.receiveShadows=false;
        }
        return carry;
    }
}

public partial class Harbor {
    bool holstered;
    float wristLift,turnLag,pitchLag,windup,inspectAmount,carryScale,gripWeight;
    Bounds inspectBounds;
    Quaternion inspectRotation;
    readonly HashSet<int> seenBag=new HashSet<int>();
    void HoldItem(int choose=0){
        Find next=null;
        foreach(var item in state.finds){
            if(!item.bag){seenBag.Remove(item.id);continue;}
            if(choose!=0){if(item.id==choose)next=item;}
            else if(next==null||!seenBag.Contains(item.id)||(item.id==held&&seenBag.Contains(next.id)))next=item;
        }
        seenBag.Clear();
        foreach(var item in state.finds)if(item.bag)seenBag.Add(item.id);
        int id=next?.id??-1;
        if(held==id&&hands)return;
        if(hands)ReleaseGrip(state.finds.Find(f=>f.id==held));
        held=id;wristLift=windup=inspectAmount=0;
        if(next==null){hands=null;holstered=false;return;}
        gripWeight=Clamp01(Mass(next)/20);
        hands=city.Carry(next,cam.transform);
        carryScale=hands.GetChild(0).localScale.x;
        inspectBounds=city.Silhouette(next);
        hands.gameObject.SetActive(false);
    }
    // Delta is a signed mouse drag in degrees. Rotate about the visual centre.
    void InspectPose(float amount,Vector2 delta){
        if(!hands||(amount<=0&&inspectAmount<=0))return;
        if(inspectAmount<=0)inspectRotation=Quaternion.Euler(-8,-14,-2);
        inspectAmount=Clamp01(amount);
        var product=hands.GetChild(0);
        var arms=hands.GetChild(1);
        if(inspectAmount<=0){
            product.SetLocalPositionAndRotation(Vector3.zero,Quaternion.identity);
            product.localScale=Vector3.one*carryScale;
            arms.localPosition=Vector3.zero;
            arms.gameObject.SetActive(true);
            return;
        }
        // Release the grip before turning, then re-grip only once aligned on return.
        arms.localPosition=Vector3.down*(.61f*SmoothStep(0,1,inspectAmount*2.5f));
        if(arms.gameObject.activeSelf!=(inspectAmount<.4f))arms.gameObject.SetActive(inspectAmount<.4f);
        if(delta.sqrMagnitude>0)
            inspectRotation=(Quaternion.Euler(delta.y,-delta.x,0)*inspectRotation).normalized;
        float u=SmoothStep(0,1,inspectAmount);
        float turn=SmoothStep(0,1,(inspectAmount-.32f)/.68f);
        // Fit a sphere to the tighter screen axis. At any angle keep its near face
        // beyond the near clip plane and its far face inside the player capsule.
        const float distance=.146f;
        float framing=.90f*Tan(cam.fieldOfView*.5f*Deg2Rad)*Min(1,cam.aspect);
        float radius=Min(distance-cam.nearClipPlane-.006f,distance*Sin(Atan(framing)));
        float reach=hands.localScale.x;
        float scale=Lerp(carryScale,radius/(reach*inspectBounds.extents.magnitude),u);
        var inverse=Quaternion.Inverse(hands.localRotation);
        var centre=inverse*(Vector3.forward*distance-hands.localPosition)/reach;
        var spin=Quaternion.Slerp(Quaternion.identity,inverse,turn)*
                 Quaternion.Slerp(Quaternion.identity,inspectRotation,turn);
        var offset=Vector3.Lerp(inspectBounds.center*carryScale,centre,u)-spin*(inspectBounds.center*scale);
        product.localScale=Vector3.one*scale;
        product.SetLocalPositionAndRotation(offset,spin);
    }
    void AnimateHold(){
        if(!sampleHands)AdvanceHandMotion(Time.deltaTime);
    }
    void AdvanceHandMotion(float dt){
        if(hands&&page==""&&!Driving&&!testing){
            if(Input.GetKeyDown(KeyCode.H)){if(tool>0){tool=0;holstered=false;}else holstered=!holstered;}
            if(Input.GetKeyDown(KeyCode.Q)){
                var items=state.finds.Where(x=>x.bag).ToList();
                int index=items.FindIndex(f=>f.id==held);
                if(index>=0)HoldItem(items[(index+1)%items.Count].id);
                holstered=false;PickSound(state.finds.Find(f=>f.id==held),.5f);
            }
        }
        bool releasing=AdvanceRelease(dt);
        bool usingPhone=AdvanceHandset(dt);
        if(!hands)return;
        bool show=!Driving&&page==""&&!holstered&&!releasing&&!usingPhone&&tool==0&&Hauling==null&&carrying<0&&!third;
        float duration=show?.208f+.074f*gripWeight:.161f;
        wristLift=Driving?0:MoveTowards(wristLift,show?1:0,dt/duration);
        hands.gameObject.SetActive(wristLift>0);
        if(!hands.gameObject.activeSelf){InspectPose(0,Vector2.zero);windup=0;return;}
        float k=1-Exp(-dt*11);
        bool inspect=show&&!testing&&Inspecting;
        var mouse=testing?Vector2.zero:new Vector2(Input.GetAxisRaw("Mouse X"),Input.GetAxisRaw("Mouse Y"));
        turnLag=Lerp(turnLag,inspect?0:Clamp(mouse.x,-4,4),k);
        pitchLag=Lerp(pitchLag,inspect?0:Clamp(mouse.y,-4,4),k);
        float lowered=1-SmoothStep(0,1,wristLift);
        float bob=sway*(.007f*Sin(stepTime)+.0045f*Sin(2.7f*Time.time));
        windup=MoveTowards(windup,show&&!inspect?ThrowCharge:0,dt*7);
        float pull=SmoothStep(0,1,windup);
        float liftArc=Sin(PI*wristLift);
        float settle=Sin(PI*Clamp01((wristLift-.54f)/.46f));
        float reachOut=liftArc*(1-gripWeight*.45f);
        // Keep the entire view model inside the controller radius.
        const float reach=.285f;
        hands.localScale=Vector3.one*reach;
        hands.localPosition=V(.224f+.013f*sway*Sin(stepTime*.5f)-turnLag*.006f+.061f*pull-.108f*reachOut,
            -.266f+bob-.475f*lowered-pitchLag*.005f+.074f*pull+.048f*settle,
            .621f-.053f*pull+.083f*reachOut)*reach;
        hands.localRotation=Quaternion.Euler(-7+pitchLag-16*lowered+8*pull+6*settle,
            13+turnLag-9*pull-11*reachOut,-4+1.4f*sway*Sin(stepTime*.5f)+turnLag-6*pull-8*liftArc);
        float amount=testing?inspectAmount:MoveTowards(inspectAmount,inspect?1:0,dt*4.3f);
        float open=show?1-SmoothStep(0,1,wristLift*1.73f):0;
        FingerPose(hands,Max(open,Clamp01(amount*3)),pull*7);
        InspectPose(amount,inspect?mouse*(3.25f*sensitivity):Vector2.zero);
    }
    // A single layer in both beds. Keep individual item silhouettes clear of adjacent slots.
    void PackModel(Find o,Transform model,int slot){
        int columns=state.rack?4:3;
        model.localPosition=Scenery.BedPosition(slot,columns);
        model.localRotation=Quaternion.Euler(0,180,0);
        var b=city.Silhouette(o);
        float scale=Scenery.BedScale(b,columns);
        model.localScale=Vector3.one*scale;
        model.localPosition-=model.localRotation*V(b.center.x,b.min.y,b.center.z)*scale;
    }
}
