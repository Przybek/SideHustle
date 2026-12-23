using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static TownState;
using static UnityEngine.Mathf;

// Everything the street business shows in the world: the camper, plants, wrecks, tools in hand,
// customers and officers. These are views only. They read TownState and never change it.
public partial class Scenery {
    const string cream="efe3c8",teal="3f8f88",panelDark="3a4350";
    Transform camper;
    readonly Transform[] potViews=new Transform[MaxPots];
    readonly string[] potKeys=new string[MaxPots];
    Transform stashView;string stashKey="";
    Light growLight,houseLight;
    static bool Growing(TownState s,int from,int to){for(int i=from;i<Min(to,s.pots.Count);i++)if(s.pots[i].strain>=0&&s.pots[i].growth<1)return true;return false;}
    readonly Dictionary<int,(Transform t,string key,Material paint)> wreckViews=new();
    readonly Dictionary<int,Resident> customers=new();
    Transform towBar;

    // An old silver-and-cream caravan with one long side folded up as an awning, so the whole
    // crew can reach the bed, the table and the pots without squeezing through a door.
    void Homestead(){
        var t=camper=Group("Camper",Home+Vector3.up*.11f);
        Box(t,0,.13f,-.08f,8.9f,.16f,2.24f,"6b5140",true);
        for(int i=-8;i<=8;i++)Box(t,i*.52f,.214f,-.08f,.5f,.012f,2.2f,i%2==0?"8a6a4c":"7d5f45");
        Box(t,0,1.36f,-1.14f,8.9f,2.32f,.12f,cream,true);
        Box(t,0,.86f,-1.211f,8.94f,.5f,.03f,teal);
        for(int s=-1;s<=1;s+=2){
            Box(t,s*4.4f,1.36f,-.08f,.12f,2.32f,2.24f,cream,true);
            Box(t,s*4.47f,.86f,-.08f,.03f,.5f,2.26f,teal);
            Box(t,s*4.47f,1.7f,-.1f,.03f,.62f,.95f,panelDark);
            Box(t,s*4.485f,1.7f,-.1f,.02f,.5f,.82f,glass);
            Box(t,s*4.12f,1.36f,.98f,.62f,2.32f,.12f,cream,true);
            Box(t,s*4.12f,.86f,1.05f,.64f,.5f,.03f,teal);
        }
        Box(t,0,2.58f,-.08f,9.1f,.14f,2.4f,"d9cfba",true);
        Box(t,0,2.7f,-.08f,8.5f,.12f,1.9f,cream);
        Box(t,2.2f,2.84f,-.2f,.9f,.2f,.7f,"c7bfae");
        // Folded side wall, held up by two struts, doubles as the awning.
        var flap=Group("Awning",V(0,2.52f,1.02f),0,t);flap.localEulerAngles=V(-14,0,0);
        for(int i=-7;i<=7;i++)Box(flap,i*.5f,0,.86f,.5f,.06f,1.72f,i%2==0?teal:cream);
        for(int s=-1;s<=1;s+=2)Beam(t,V(s*3.6f,1.35f,1.0f),V(s*3.6f,2.86f,2.5f),.045f,iron);
        Box(t,0,.06f,1.28f,2.1f,.13f,.5f,"7d5f45",true);
        for(int s=-1;s<=1;s+=2)for(int k=-1;k<=1;k+=2){
            var w=Cone(t,V(s*1.1f+k*.42f,.1f,1.1f),.33f,.16f,"23242c",14,1);w.localEulerAngles=V(90,0,0);
            var h=Cone(t,V(s*1.1f+k*.42f,.1f,1.27f),.16f,.02f,steel,10,1);h.localEulerAngles=V(90,0,0);
        }
        Beam(t,V(-4.5f,.16f,-.08f),V(-5.35f,.2f,-.08f),.11f,iron);Box(t,-5.3f,.02f,-.08f,.1f,.34f,.1f,iron);
        Cone(t,V(-4.86f,.18f,.2f),.14f,.44f,"c9453a",10,.86f);
        // Bed
        Box(t,-3.2f,.42f,-.5f,2.2f,.34f,1.06f,"85603f",true);
        Box(t,-3.2f,.66f,-.5f,2.12f,.17f,1f,"e9e1cf");
        Box(t,-2.86f,.76f,-.5f,1.46f,.07f,1.03f,"b5543f");
        for(int i=0;i<3;i++)Box(t,-3.36f+i*.48f,.8f,-.5f,.1f,.012f,1.035f,"e7b36a");
        var pillow=Box(t,-4f,.8f,-.5f,.46f,.15f,.72f,"f7f1e4");pillow.localEulerAngles=V(0,4,7);
        Box(t,-3.2f,1.86f,-1.03f,1.5f,.05f,.2f,"85603f");
        for(int i=0;i<5;i++)Box(t,-3.72f+i*.17f,2.0f,-1.03f,.12f,.24f+i%2*.05f,.16f,new[]{"b5543f","3f8f88","e0a64b","56688c","d9cfba"}[i]);
        // Packing table and shelf
        Box(t,-.95f,.86f,-.74f,1.62f,.08f,.62f,"a77f55",true);
        for(int s=-1;s<=1;s+=2)Box(t,-.95f+s*.72f,.53f,-.74f,.08f,.62f,.52f,"85603f",true);
        Box(t,-.95f,1.62f,-1.0f,1.6f,.05f,.26f,"85603f");
        Box(t,-1.5f,.95f,-.66f,.34f,.08f,.26f,steel);Box(t,-1.5f,1.01f,-.66f,.27f,.03f,.2f,panelDark);
        // Pots stand on a slatted shelf under a lamp rail.
        Box(t,2.13f,.36f,-.68f,3.86f,.28f,.78f,"6b5140",true);
        Box(t,2.13f,2.28f,-.62f,3.7f,.07f,.3f,panelDark);
        for(int i=0;i<4;i++)Box(t,.75f+i*.92f,2.235f,-.62f,.66f,.03f,.2f,"f0b9ff");
        growLight=Group("Grow lamp",V(2.1f,1.9f,-.3f),0,t).gameObject.AddComponent<Light>();
        growLight.type=LightType.Point;growLight.range=4.6f;growLight.color=C("e29bff");growLight.intensity=1.05f;
        var lamp=Group("Camper light",V(-2,2.2f,.1f),0,t).gameObject.AddComponent<Light>();
        lamp.type=LightType.Point;lamp.range=5.5f;lamp.color=C("ffd9a0");lamp.intensity=1.1f;
        // String lights along the awning edge
        for(int i=0;i<=10;i++){
            float u=i/10f;
            Ball(t,Lerp(-3.6f,3.6f,u),2.78f-.24f*Sin(u*PI),2.56f,.075f,i%3==0?"ffcf6b":i%3==1?"ff8f6b":"9fe0c8");
        }
        for(int i=0;i<10;i++){float a=i/10f,b=(i+1)/10f;Beam(t,V(Lerp(-3.6f,3.6f,a),2.82f-.24f*Sin(a*PI),2.56f),V(Lerp(-3.6f,3.6f,b),2.82f-.24f*Sin(b*PI),2.56f),.014f,iron);}
        // Two folding chairs and a cooler outside
        for(int s=0;s<2;s++){
            var c=Group("Folding chair",V(-2.9f+s*1.25f,0,2.35f),s==0?160:200,t);
            Box(c,0,.43f,0,.56f,.05f,.5f,s==0?"c9553f":"3f8f88");
            var back=Box(c,0,.78f,.27f,.56f,.52f,.04f,s==0?"c9553f":"3f8f88");back.localEulerAngles=V(12,0,0);
            for(int k=-1;k<=1;k+=2){Beam(c,V(k*.27f,0,-.24f),V(k*.27f,.72f,.27f),.03f,steel);Beam(c,V(k*.27f,0,.3f),V(k*.27f,.44f,-.26f),.03f,steel);}
        }
        Box(t,-2.3f,.2f,2.05f,.5f,.36f,.34f,"4f7fb0",true);Box(t,-2.3f,.41f,2.05f,.53f,.08f,.37f,"efe9dc");
    }

    static readonly string[] leafTint={"5fa53f","9aa343","6f9aa6"},budTint={"b7dd6a","e7c65a","b9cfe6"};
    void Plant(Transform t,int strain,float g){
        float h=Lerp(.12f,1.05f,g);
        Limb(t,Vector3.zero,V(.01f,h,0),.022f,"6d7f3b",.5f);
        int tiers=Max(1,CeilToInt(g*6));
        for(int i=0;i<tiers;i++){
            float y=h*(.16f+.78f*i/Max(1,tiers)),r=Lerp(.09f,.34f,g)*(1-.62f*i/6f);
            for(int k=0;k<5;k++){
                var leaf=Group("Leaf",V(0,y,0),k*72+i*37,t);
                var a=Box(leaf,0,r*.18f,r*.62f,r*.34f,.014f,r*1.1f,k%2==0?leafTint[strain]:ColorUtility.ToHtmlStringRGB(C(leafTint[strain])*.82f).ToLowerInvariant());
                a.localEulerAngles=V(-20+i*3,0,k*9-18);
            }
            if(g>.7f)Oval(t,V(Sin(i*2.1f)*r*.42f,y+.05f,Cos(i*2.1f)*r*.42f),V(.045f,.07f,.045f)*InverseLerp(.7f,1,g),budTint[strain]);
        }
        if(g>.7f)Oval(t,V(.01f,h+.03f,0),V(.065f,.12f,.065f)*InverseLerp(.6f,1,g),budTint[strain]);
    }
    public void RefreshHome(TownState s){
        for(int i=0;i<MaxPots;i++){
            Pot p=i<s.pots.Count?s.pots[i]:null;
            string key=p==null?"":p.strain+"/"+(p.strain<0?0:RoundToInt(p.growth*14))+"/"+(p.water<.22f?0:1);
            if(potKeys[i]==key)continue;
            potKeys[i]=key;
            if(potViews[i])Object.Destroy(potViews[i].gameObject);
            potViews[i]=null;
            if(p==null)continue;
            var t=potViews[i]=i<4?Group("Pot",V(.75f+i*.92f,.5f,-.62f),0,camper):Group("Pot",HousePot(i-4)+V(0,Region.Ground(HousePot(i-4).x,HousePot(i-4).z)+.06f,0));
            Cone(t,Vector3.zero,.2f,.3f,"b4623f",10,1.22f);Cone(t,V(0,.27f,0),.262f,.06f,"c9744c",10,1.02f);
            Cone(t,V(0,.31f,0),.22f,.02f,p.strain>=0&&p.water>=.22f?"3d2a20":"7a5b43",10,.9f);
            if(p.strain<0)continue;
            var plant=Group("Plant",V(0,.32f,0),i*63,t);
            Plant(plant,p.strain,p.growth);
            if(p.water<.22f)plant.localEulerAngles=V(9,i*63,12);
        }
        for(int i=0;i<gates.Length;i++)if(gates[i]&&gates[i].gameObject.activeSelf==s.Owns(i))gates[i].gameObject.SetActive(!s.Owns(i));
        growLight.enabled=Growing(s,0,4);
        if(s.Owns(0)&&!houseLight){
            houseLight=Group("House grow lamp",HousePot(1)+V(.6f,Region.Ground(TownState.House.x,TownState.House.z)+2.1f,.65f)).gameObject.AddComponent<Light>();
            houseLight.type=LightType.Point;houseLight.range=5.2f;houseLight.color=C("e29bff");houseLight.intensity=1.05f;
        }
        if(houseLight)houseLight.enabled=Growing(s,4,MaxPots);
        string stash=string.Join("/",s.bags)+"|"+string.Join("/",s.buds)+"|"+s.arsenal;
        if(stash==stashKey)return;
        stashKey=stash;
        if(stashView)Object.Destroy(stashView.gameObject);
        stashView=Group("Stash",Vector3.zero,0,camper);
        int n=0;
        for(int k=0;k<3;k++){
            for(int j=0;j<Min(6,s.bags[k]);j++,n++){
                var bag=Oval(stashView,V(-1.12f+n%6*.13f,.95f+n/6*.06f,-.8f+n/6*.17f),V(.055f,.05f,.045f),leafTint[k]);bag.localEulerAngles=V(0,n*41,0);
                if(n>=17)break;
            }
            if(s.buds[k]>0){
                Cone(stashView,V(-1.55f+k*.3f,1.65f,-1.0f),.085f,.2f,"cfe3e4",10,1);
                Cone(stashView,V(-1.55f+k*.3f,1.66f,-1.0f),.07f,.02f+.17f*Clamp01(s.buds[k]/12f),leafTint[k],10,1);
                Cone(stashView,V(-1.55f+k*.3f,1.85f,-1.0f),.09f,.035f,"b98a4a",10,1);
            }
        }
        for(int w=1;w<=3;w++)if(s.Has(w)){
            var rack=ToolModel(w);rack.SetParent(stashView,false);
            rack.localPosition=V(.35f,1.3f+w*.27f,-1.05f);rack.localRotation=Quaternion.Euler(0,90,0);
        }
    }

    // ---------- things in hand. Grip at the origin, business end towards +Z ----------
    // 1 bat, 2 revolver, 3 shotgun, 4 cigarette, 5 bag, 6 cigar, 7 hand-rolled, 8 coffee, 9 energy can
    public Transform ToolModel(int kind){
        var t=Group("Tool",Vector3.zero);
        switch(kind){
            case 1:
                Limb(t,V(0,0,-.13f),V(0,0,.2f),.021f,"3a2b26",1);
                Cone(t,V(0,0,-.13f),.034f,.03f,"2b201c",8,1).localEulerAngles=V(-90,0,0);
                Limb(t,V(0,0,.2f),V(0,0,.48f),.022f,"d9a765",1.75f);
                Limb(t,V(0,0,.48f),V(0,0,.82f),.0385f,"d9a765",1.06f);
                Limb(t,V(0,0,.82f),V(0,0,.85f),.041f,"c08f52",.6f);
                Limb(t,V(0,0,.55f),V(0,0,.58f),.0415f,"b5463a",1);break;
            case 2:
                Box(t,0,-.045f,-.03f,.036f,.13f,.055f,"7a4a30").localEulerAngles=V(-20,0,0);
                Box(t,0,.045f,.05f,.034f,.062f,.15f,"59626d");
                Limb(t,V(0,.066f,.1f),V(0,.066f,.31f),.019f,"737d88",.96f);
                Box(t,0,.04f,.19f,.02f,.026f,.15f,"59626d");
                var drum=Cone(t,V(0,.046f,.015f),.043f,.085f,"8b95a0",8,1);drum.localEulerAngles=V(90,0,0);
                Box(t,0,.09f,.295f,.008f,.022f,.016f,"d9a63a");Box(t,0,.088f,-.025f,.014f,.036f,.02f,"59626d");
                Box(t,0,-.026f,.05f,.012f,.008f,.075f,"59626d");Box(t,0,-.006f,.088f,.012f,.04f,.008f,"59626d");break;
            case 3:
                var stock=Box(t,0,-.035f,-.2f,.045f,.105f,.31f,"8a5532");stock.localEulerAngles=V(-9,0,0);
                Box(t,0,-.05f,-.36f,.047f,.15f,.03f,"2b2d35");
                Box(t,0,.03f,.05f,.046f,.075f,.24f,"4b535e");
                Limb(t,V(0,.052f,.16f),V(0,.052f,.78f),.018f,"5d6671",1);
                Limb(t,V(0,.014f,.16f),V(0,.014f,.66f),.016f,"4b535e",1);
                Box(t,0,.012f,.42f,.055f,.05f,.2f,"8a5532");
                for(int i=0;i<5;i++)Box(t,0,.012f,.35f+i*.036f,.058f,.053f,.008f,"6d4227");
                Box(t,0,.075f,.77f,.01f,.016f,.014f,"d9a63a");break;
            case Rod:RodModel(t);break;
            case Detector:DetectorModel(t);break;
            case 5:
                Oval(t,V(0,.05f,.05f),V(.062f,.07f,.036f),"8fb56a");
                Oval(t,V(.012f,.04f,.052f),V(.043f,.045f,.03f),"5fa53f");
                Box(t,0,.125f,.05f,.085f,.022f,.012f,"d7e8ea");break;
            case 12:
                Box(t,0,.03f,.03f,.018f,.17f,.085f,"23242c");Box(t,.011f,.03f,.03f,.004f,.15f,.075f,"9ec9f5");Oval(t,V(-.011f,.085f,.052f),V(.005f,.013f,.013f),"0f1016");break;
            case 8:
                Cone(t,V(0,-.05f,0),.034f,.12f,"efe6d4",12,1.25f);Cone(t,V(0,-.01f,0),.039f,.045f,"8a5532",12,1.1f);
                Cone(t,V(0,.07f,0),.045f,.014f,"3a2b26",12,.95f);break;
            case 9:
                Cone(t,V(0,-.06f,0),.031f,.13f,"2f6f8f",12,1);Cone(t,V(0,-.01f,0),.0315f,.04f,"f0c23a",12,1);
                Cone(t,V(0,.07f,0),.028f,.008f,"c9d0d6",12,.9f);break;
            default:
                float r=kind==6?.017f:.0095f,l=kind==6?.15f:.105f;
                string wrap=kind==6?"6b4128":kind==7?"efe8d3":"f7f4ee";
                Limb(t,Vector3.zero,V(0,0,l),r*(kind==7?.6f:.94f),wrap,kind==7?1.7f:1.06f);
                if(kind==4)Limb(t,V(0,0,-.002f),V(0,0,.03f),r*1.02f,"d98e45",1);
                if(kind==6)Limb(t,V(0,0,.035f),V(0,0,.052f),r*1.09f,"d9a63a",1);
                Limb(t,V(0,0,l),V(0,0,l+.009f),r*.95f,"ff7a2e",.8f);
                Limb(t,V(0,0,l-.012f),V(0,0,l),r*1.02f,"9b9a98",1);break;
        }
        return t;
    }
    // Right arm with a loose fist, built like the handset grip but closed around a handle.
    public Transform Grip(int kind,Transform cam,string sleeve){
        var g=Group("Tool grip",Vector3.zero,0,cam);
        var tool=ToolModel(kind);tool.SetParent(g,false);
        const string skin="eba36d",warm="d58657";
        bool two=kind==3||kind==1||kind==Rod;
        for(int s=-1;s<=(1);s+=2){
            if(s<0&&!two)continue;
            var arm=Group(s<0?"Left":"Right",Vector3.zero,0,g);
            Vector3 fist=s>0?V(.004f,-.028f,-.012f):kind==3?V(-.004f,-.024f,.42f):kind==Rod?V(-.05f,-.06f,.09f):V(-.004f,-.012f,-.1f);
            Vector3 elbow=s>0?V(.17f,-.27f,-.42f):V(-.34f,-.31f,-.12f);
            Vector3 cuff=Vector3.Lerp(fist,elbow,.27f);
            Limb(arm,elbow,cuff,.082f,sleeve,.74f);Limb(arm,cuff,Vector3.Lerp(cuff,fist,.24f),.064f,"192944",.96f);
            Limb(arm,cuff,fist,.045f,warm,.95f);
            Oval(arm,fist,V(.047f,.043f,.055f),skin);
            for(int j=0;j<3;j++)Oval(arm,fist+V(-s*.028f,.018f-j*.021f,.036f),V(.03f,.0135f,.026f),skin);
            Oval(arm,fist+V(-s*.012f,.045f,.012f),V(.02f,.018f,.042f),skin);
        }
        foreach(var r in g.GetComponentsInChildren<Renderer>()){r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;r.receiveShadows=false;}
        return g;
    }

    // ---------- wrecks ----------
    public Transform WreckModel(int model,Material paint,out Vector3 size){
        var key=TownState.Cars[model].key;
        size=CarSize(showroom[key]);
        var t=Group("Project car",Vector3.zero);
        var shell=Model(key,Vector3.zero,0,1,t,false);
        if(paint)shell.GetComponent<MeshRenderer>().sharedMaterial=paint;
        return t;
    }
    public void RefreshWrecks(TownState s){
        foreach(int id in wreckViews.Keys.Where(k=>!s.wrecks.Exists(w=>w.id==k)).ToArray()){
            LetGo(id,wreckViews[id].t,wreckViews[id].paint);wreckViews.Remove(id);
        }
        foreach(var w in s.wrecks){
            string key=w.model+"/"+w.state+"/"+w.engine+"/"+w.tires+"/"+w.body+"/"+w.paint;
            if(wreckViews.TryGetValue(w.id,out var view)){
                if(view.key==key){if(w.state!=2)PlaceWreck(view.t,w);continue;}
                Object.Destroy(view.t.gameObject);Object.Destroy(view.paint);
            }
            var paint=new Material(townMat){name="Weathered paint"};
            paint.SetFloat("_Rust",Clamp01(1.05f-.0062f*w.body-.0042f*w.paint));
            var t=WreckModel(w.model,paint,out var size);
            var shell=t.GetChild(0);
            bool bare=w.tires<35&&w.state!=2;               // up on blocks, no wheels
            shell.GetComponent<MeshFilter>().sharedMesh=CarBody(showroom[TownState.Cars[w.model].key],w.id*5+w.model,!bare,false);
            if(w.tires<70&&w.state!=2){
                shell.localPosition+=Vector3.up*(bare?-.02f:.05f);shell.localRotation*=Quaternion.Euler(w.tires<35?2.4f:1,0,w.tires%2==0?2.2f:-2.2f);
                for(int a=-1;a<=1;a+=2)for(int b=-1;b<=1;b+=2)if((a+b+w.id)%3!=0){
                    Box(t,a*size.x*.38f,.1f,b*size.z*.33f,.42f,.2f,.22f,"9c978f");Box(t,a*size.x*.38f,.1f,b*size.z*.33f,.12f,.21f,.1f,"6f6b66");
                }
            }
            if(w.body<60){
                // Mismatched panels, taped window
                Box(t,size.x*.485f,size.y*.4f,size.z*.12f,.03f,size.y*.3f,size.z*.2f,w.id%2==0?"8b9a4a":"b0573f").localEulerAngles=V(3,0,2);
                Box(t,-size.x*.485f,size.y*.38f,-size.z*.16f,.03f,size.y*.26f,size.z*.22f,"6f7d8d").localEulerAngles=V(-4,0,-2);
            }
            var hull=t.gameObject.AddComponent<BoxCollider>();hull.center=V(0,size.y*.5f,0);hull.size=V(size.x*.96f,size.y,size.z*.98f);
            hull.enabled=w.state!=2;
            if(w.state==0){
                var post=Group("Price",V(size.x*.5f+.45f,0,-size.z*.32f),180,t);
                Box(post,0,.7f,0,.06f,1.4f,.06f,wood);
                Box(post,0,1.42f,0,.98f,.52f,.05f,ivory);Box(post,0,1.62f,-.03f,.98f,.13f,.03f,red);
                Sign(post,Goods.Cash(TownState.Asking(w)),0,1.38f,-.04f,.36f,black);
            }
            wreckViews[w.id]=(t,key,paint);PlaceWreck(t,w);
        }
        bool hitched=s.wrecks.Exists(w=>w.state==2);
        if(hitched&&!towBar){
            towBar=Group("Tow bar",Vector3.zero);
            for(int k=-1;k<=1;k+=2)Beam(towBar,V(k*.42f,0,1),V(0,0,0),.07f,"2f343d");
            Cone(towBar,V(0,-.05f,0),.07f,.1f,chrome,8,.8f);
        }
        if(towBar)towBar.gameObject.SetActive(hitched);
    }
    void PlaceWreck(Transform t,Wreck w){
        var at=w.pos;at.y=Region.Ground(at.x,at.z)+(Region.RoadAt(at.x,at.z)?0:.11f);
        if(Physics.Raycast(new Vector3(at.x,at.y+1.9f,at.z),Vector3.down,out var hit,3,Solid,QueryTriggerInteraction.Ignore)&&!hit.transform.IsChildOf(t))at.y=hit.point.y;
        t.SetPositionAndRotation(at,Quaternion.Euler(0,w.facing,0));
    }
    // Simple trailer: the nose follows the hitch and the axle drags behind it.
    public void Tow(Wreck w,Vector3 truck,Quaternion heading,bool snap){
        if(!wreckViews.TryGetValue(w.id,out var view))return;
        var hitch=truck+heading*Vector3.forward*2.62f;
        var delta=w.pos-hitch;delta.y=0;
        const float reach=3.3f;
        if(snap||delta.sqrMagnitude<.3f||delta.sqrMagnitude>90)delta=heading*Vector3.forward;
        // No jackknifing past the bumper
        var straight=heading*Vector3.forward;
        if(Vector3.Angle(straight,delta)>62)delta=Vector3.RotateTowards(straight,delta,62*Deg2Rad,1);
        w.pos=hitch+delta.normalized*reach;
        w.facing=Quaternion.LookRotation(-delta).eulerAngles.y;
        var at=w.pos;at.y=RoadHeight(new Vector3(at.x,truck.y,at.z),out _);
        w.pos.y=at.y;
        float rise=at.y-truck.y;
        view.t.SetPositionAndRotation(at,Quaternion.Euler(Clamp(rise*9,-16,16)-1.5f,w.facing,0));
        towBar.SetPositionAndRotation(hitch+Vector3.up*(.5f+pickup.position.y-truck.y),Quaternion.LookRotation(delta));
    }
    public Transform WreckView(int id)=>wreckViews.TryGetValue(id,out var v)?v.t:null;
    // Sick engines tick over in a small cloud when someone walks past.
    float steamAt;
    public void Steam(TownState s,Vector3 viewer){
        if(Time.time<steamAt)return;
        steamAt=Time.time+.22f;
        foreach(var w in s.wrecks)if(w.engine<40&&(w.pos-viewer).sqrMagnitude<500&&wreckViews.TryGetValue(w.id,out var v))
            Fx.Smoke(v.t.TransformPoint(V(Random.Range(-.3f,.3f),1.02f,1.55f)),.3f,"b9bcc0");
    }

    // ---------- people who come and go ----------
    public Resident Customer(int spot)=>customers.TryGetValue(spot,out var r)?r:null;
    public IEnumerable<KeyValuePair<int,Resident>> Customers=>customers;
    public void RefreshCustomers(TownState s){
        foreach(int spot in customers.Keys.Where(k=>k!=StrandedSpot&&!s.orders.Exists(o=>o.accepted&&o.spot==k)).ToArray()){
            var gone=customers[spot];customers.Remove(spot);Object.Destroy(gone.gameObject,gone.Down?3:.1f);
        }
        foreach(var o in s.orders)if(o.accepted&&!customers.ContainsKey(o.spot)){
            var m=Meets[o.spot];
            var actor=Cast(m.at,m.yaw,People.Of(People.Regulars[o.who]).look);
            actor.name=Regulars[o.who];actor.home=m.at;actor.homeYaw=m.yaw;
            Handset(actor);actor.Play(Motion.Phone,1,true);
            customers[o.spot]=actor;
        }
    }
    public static readonly Look Uniform=new Look(3,3,1,7,1,0,2,1,7,7,3,7,0,4,1,5);
    public Resident Officer(Vector3 p,float yaw,int id){
        var look=Uniform.Copy();look[Part.Face]=id==0?7:3;look[Part.Build]=id==0?4:0;look[Part.Skin]=id*4+1;look[Part.Beard]=id==0?1:0;look[Part.Eyewear]=id==0?2:0;
        var actor=Cast(p,yaw,look);actor.name="Officer";return actor;
    }

    // ---------- shop icons, photographed once from the real models ----------
    readonly Dictionary<string,Texture2D> thumbs=new();
    public Texture2D Thumb(string key)=>thumbs.TryGetValue(key,out var t)?t:null;
    void Packet(Transform t,string col,string tint,bool seed){
        Box(t,0,.16f,0,.24f,.32f,.05f,col);Box(t,0,.27f,-.028f,.24f,.07f,.01f,ivory);
        if(seed){Oval(t,V(0,.14f,-.04f),V(.05f,.07f,.02f),tint);for(int s=-1;s<=1;s+=2)Oval(t,V(s*.05f,.11f,-.04f),V(.035f,.05f,.018f),tint);}
    }
    public void Photograph(){
        if(thumbs.Count>0)return;
        var studio=new Vector3(0,-300,0);
        var eye=new GameObject("Studio").AddComponent<Camera>();
        eye.enabled=false;eye.clearFlags=CameraClearFlags.SolidColor;eye.backgroundColor=C("f3e6c8");
        eye.fieldOfView=22;eye.nearClipPlane=.05f;eye.farClipPlane=20;
        var rt=new RenderTexture(160,160,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB){antiAliasing=4};
        eye.targetTexture=rt;
        var keep=(sun.transform.rotation,sun.color,sun.intensity,RenderSettings.fog,RenderSettings.ambientSkyColor,RenderSettings.ambientEquatorColor,RenderSettings.ambientGroundColor);
        sun.transform.rotation=Quaternion.Euler(38,-24,0);sun.color=Color.white;sun.intensity=1.2f;RenderSettings.fog=false;
        RenderSettings.ambientSkyColor=C("b9c4d0");RenderSettings.ambientEquatorColor=C("b3aea6");RenderSettings.ambientGroundColor=C("9a8c7c");
        Lighting.Studio();
        // The booth sits under the town, so the ground would shade every picture.
        var shade=sun.shadows;sun.shadows=LightShadows.None;
        var items=new Dictionary<string,System.Action<Transform>>{
            ["hand"]=t=>{Oval(t,V(0,.12f,0),V(.1f,.12f,.05f),"eba36d");for(int i=0;i<4;i++)Oval(t,V(-.075f+i*.05f,.27f-Abs(i-1.4f)*.02f,0),V(.024f,.08f,.026f),"eba36d");Oval(t,V(.13f,.13f,0),V(.055f,.028f,.03f),"d58657");Box(t,0,-.02f,0,.16f,.1f,.1f,"304665");},
            ["bat"]=t=>Lay(t,1,-35,20),["revolver"]=t=>Lay(t,2,-90,0),["shotgun"]=t=>Lay(t,3,-90,24),
            ["smokes"]=t=>{Box(t,0,.13f,0,.2f,.26f,.08f,"c44b3c");Box(t,0,.22f,0,.202f,.08f,.082f,ivory);for(int i=0;i<4;i++)Limb(t,V(-.06f+i*.04f,.24f,0),V(-.06f+i*.04f,.31f+i%2*.03f,0),.014f,"f7f4ee",1);},
            ["cigars"]=t=>{Box(t,0,.05f,0,.36f,.1f,.22f,"6b4128");Box(t,0,.105f,0,.37f,.012f,.23f,gold);for(int i=0;i<3;i++)Limb(t,V(-.15f,.14f,-.06f+i*.06f),V(.15f,.14f,-.06f+i*.06f),.026f,"7d4d30",.95f);},
            ["papers"]=t=>{Box(t,0,.09f,0,.3f,.18f,.03f,"3f8f88");Box(t,0,.09f,-.018f,.22f,.05f,.006f,ivory);Box(t,.02f,.18f,.004f,.26f,.05f,.012f,"f7f4ee");},
            ["rounds"]=t=>{Box(t,0,.07f,0,.26f,.14f,.18f,"b9833c");for(int i=0;i<4;i++)for(int j=0;j<2;j++){Limb(t,V(-.09f+i*.06f,.14f,-.04f+j*.08f),V(-.09f+i*.06f,.2f,-.04f+j*.08f),.022f,"e0b24e",1);Limb(t,V(-.09f+i*.06f,.2f,-.04f+j*.08f),V(-.09f+i*.06f,.25f,-.04f+j*.08f),.02f,"a8673f",.4f);}},
            ["shells"]=t=>{for(int i=0;i<3;i++){Limb(t,V(-.11f+i*.11f,0,0),V(-.11f+i*.11f,.06f,0),.045f,"e0b24e",1);Limb(t,V(-.11f+i*.11f,.06f,0),V(-.11f+i*.11f,.25f,0),.042f,"c44b3c",1);}},
            ["seed0"]=t=>Packet(t,"5b7f45",leafTint[0],true),["seed1"]=t=>Packet(t,"c08a2f",leafTint[1],true),["seed2"]=t=>Packet(t,"56688c",budTint[2],true),
            ["baggies"]=t=>{for(int i=2;i>=0;i--)Box(t,i*.03f,.15f+i*.02f,i*.03f,.22f,.28f,.008f,i%2==0?"dfeef0":"c4dde2");Box(t,0,.275f,-.008f,.22f,.022f,.012f,"4f7fb0");},
            ["pot"]=t=>{Cone(t,Vector3.zero,.15f,.22f,"b4623f",10,1.22f);Cone(t,V(0,.2f,0),.195f,.05f,"c9744c",10,1.02f);},
            ["parts"]=t=>{Box(t,0,.08f,0,.34f,.16f,.24f,"8a5a34");Cone(t,V(-.06f,.16f,0),.08f,.05f,steel,10,1);Cone(t,V(-.06f,.21f,0),.035f,.04f,iron,8,1);Limb(t,V(.03f,.17f,-.06f),V(.14f,.24f,.07f),.018f,chrome,1);},
            ["bag0"]=t=>Bagged(t,0),["bag1"]=t=>Bagged(t,1),["bag2"]=t=>Bagged(t,2),
            ["joint"]=t=>Lay(t,7,-60,14,3.2f)
        };
        JobPictures(items);
        foreach(var pair in items){
            var t=Group("Sitter",Vector3.zero);t.position=studio;pair.Value(t);
            var b=new Bounds(studio,Vector3.zero);bool any=false;
            foreach(var r in t.GetComponentsInChildren<Renderer>()){if(any)b.Encapsulate(r.bounds);else b=r.bounds;any=true;}
            float dist=b.extents.magnitude/Tan(11*Deg2Rad)*.98f;
            eye.transform.position=b.center+Quaternion.Euler(18,22,0)*Vector3.back*dist;eye.transform.LookAt(b.center);
            Closer(eye,b);Snap(eye,rt,pair.Key);
            t.gameObject.SetActive(false);Object.Destroy(t.gameObject);
        }
        for(int i=0;i<TownState.Cars.Length;i++){
            var t=WreckModel(i,null,out var size);t.position=studio;t.rotation=Quaternion.Euler(0,148,0);
            eye.transform.position=studio+Quaternion.Euler(14,0,0)*Vector3.back*(size.magnitude*2.55f)+Vector3.up*size.y*.5f;eye.transform.LookAt(studio+Vector3.up*size.y*.48f);
            Snap(eye,rt,"car"+i);
            t.gameObject.SetActive(false);Object.Destroy(t.gameObject);
        }
        sun.shadows=shade;
        eye.targetTexture=null;rt.Release();Object.Destroy(rt);Object.Destroy(eye.gameObject);
        (sun.transform.rotation,sun.color,sun.intensity,RenderSettings.fog,RenderSettings.ambientSkyColor,RenderSettings.ambientEquatorColor,RenderSettings.ambientGroundColor)=keep;
    }
    void Bagged(Transform t,int k){
        Oval(t,V(0,.12f,0),V(.13f,.12f,.07f),"dcebe6");Oval(t,V(0,.1f,-.03f),V(.095f,.085f,.055f),leafTint[k]);Box(t,0,.245f,0,.17f,.04f,.02f,"b9d3d8");
    }
    void Lay(Transform t,int kind,float yaw,float roll,float scale=1){
        var tool=ToolModel(kind);tool.SetParent(t,false);tool.localScale=Vector3.one*scale;tool.localRotation=Quaternion.Euler(0,0,roll)*Quaternion.Euler(0,yaw,0);
    }
    void Snap(Camera eye,RenderTexture rt,string key){
        eye.Render();
        var old=RenderTexture.active;RenderTexture.active=rt;
        var shot=new Texture2D(160,160,TextureFormat.RGBA32,false){name=key,wrapMode=TextureWrapMode.Clamp};
        shot.ReadPixels(new Rect(0,0,160,160),0,0);
        // Knock the backdrop out so the picture sits on any card colour.
        var px=shot.GetPixels32();var back=px[0];
        for(int i=0;i<px.Length;i++)if(Abs(px[i].r-back.r)+Abs(px[i].g-back.g)+Abs(px[i].b-back.b)<9)px[i].a=0;
        shot.SetPixels32(px);shot.Apply(false,true);RenderTexture.active=old;
        thumbs[key]=shot;
    }
}
