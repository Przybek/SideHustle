using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using static UnityEngine.Mathf;
using Random=UnityEngine.Random;

// Local origin at the pavement. Buildings face -Z.
public partial class Scenery {
    public readonly Transform root;
    public readonly Shader shader;
    readonly Font font;
    Material textMaterial;
    readonly Dictionary<string,Material> palette=new Dictionary<string,Material>();
    readonly Dictionary<int,Mesh> cones=new Dictionary<int,Mesh>();
    Shader townShader;
    public Light sun;
    // Every streetlamp head in town. Lighting hands the nearest ones to the shader.
    public readonly List<Vector3> lampSpots=new List<Vector3>(),indoorSpots=new List<Vector3>();
    public List<Light> lamps=new List<Light>();
    public List<Transform> people=new List<Transform>();
    public const string navy="183148",ivory="fff1d2",wood="a15d37",steel="627785",aqua="21b5b1",black="182235",gold="ffb839",red="e54535",glass="266279";
    public static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
    public Scenery(Shader s){
        root=new GameObject("Pinebay").transform;
        shader=s;
        font=Resources.Load<Font>("Title");
        textMaterial=new Material(Resources.Load<Shader>("Sign"));
        textMaterial.mainTexture=font.material.mainTexture;
    }
    public static Color C(string code){ColorUtility.TryParseHtmlString("#"+code,out Color col);return col;}
    Material Paint(string code){
        if(!palette.TryGetValue(code,out var m)){
            // Loose props share the town shader, so haze, lamps and weather treat them like everything else.
            m=new Material(townShader?townShader:townShader=Resources.Load<Shader>("Borough")){name=code};
            m.SetColor("_BaseColor",C(code));
            m.SetFloat("_Plain",1);m.SetFloat("_Smoothness",.13f);
            palette[code]=m;
        }
        return m;
    }
    public Transform Group(string name,Vector3 p,float yaw=0,Transform parent=null){
        var t=new GameObject(name).transform;
        t.SetParent(parent?parent:root,false);
        t.localPosition=p;
        t.localEulerAngles=Vector3.up*yaw;
        return t;
    }
    Transform Piece(Transform parent,PrimitiveType type,Vector3 p,Vector3 size,string color,bool solid=false){
        var o=GameObject.CreatePrimitive(type);
        var t=o.transform;t.SetParent(parent,false);t.localPosition=p;t.localScale=size;
        if(!solid){o.GetComponent<Collider>().enabled=false;Object.Destroy(o.GetComponent<Collider>());}
        o.GetComponent<MeshRenderer>().sharedMaterial=Paint(color);
        return t;
    }
    public Transform Box(Transform t,float x,float y,float z,float w,float h,float d,string col,bool solid=false)
        =>Piece(t,PrimitiveType.Cube,V(x,y,z),V(w,h,d),col,solid);
    Transform Ball(Transform t,float x,float y,float z,float r,string col)
        =>Piece(t,PrimitiveType.Sphere,V(x,y,z),Vector3.one*r,col);
    Transform Beam(Transform t,Vector3 a,Vector3 b,float w,string col){
        var q=Piece(t,PrimitiveType.Cube,(a+b)*.5f,V(w,w,Vector3.Distance(a,b)),col);
        q.localRotation=Quaternion.LookRotation(b-a,Abs((b-a).normalized.y)>.99f?Vector3.right:Vector3.up);return q;
    }
    // A flat-shaded frustum shared across the skyline, trees and props.
    Transform Cone(Transform t,Vector3 p,float r,float h,string col,int sides=8,float ratio=0){
        int key=sides*1000+RoundToInt(ratio*100);
        if(!cones.TryGetValue(key,out var mesh)){
            var vs=new List<Vector3>();
            for(int i=0;i<sides;i++){
                float a=i*PI*2/sides,b=(i+1)*PI*2/sides;
                Vector3 l=V(Cos(a),0,Sin(a)),z=V(Cos(b),0,Sin(b)),u=Vector3.up;
                vs.AddRange(new[]{l,u+l*ratio,z,Vector3.zero,l,z});
                if(ratio>0)vs.AddRange(new[]{z,u+l*ratio,u+z*ratio,u,u+z*ratio,u+l*ratio});
            }
            mesh=new Mesh{name="Facets"};mesh.vertices=vs.ToArray();mesh.triangles=Enumerable.Range(0,vs.Count).ToArray();mesh.RecalculateNormals();
            cones.Add(key,mesh);
        }
        var g=Group(col,p,0,t);
        g.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
        g.gameObject.AddComponent<MeshRenderer>().sharedMaterial=Paint(col);
        g.localScale=V(r,h,r);return g;
    }
    void Sign(Transform t,string words,float x,float y,float z,float scale,string code,float yaw=0){
        var text=Group(words,V(x,y,z),yaw,t).gameObject.AddComponent<TextMesh>();
        text.font=font;text.fontSize=80;text.characterSize=scale/8;
        text.anchor=TextAnchor.MiddleCenter;text.alignment=TextAlignment.Center;
        text.text=words;text.color=C(code);
        text.GetComponent<MeshRenderer>().sharedMaterial=textMaterial;
    }
    public void Create(){
        var oldState=Random.state;
        Random.InitState(474);
        sun=Group("Afternoon sun",Vector3.zero).gameObject.AddComponent<Light>();
        sun.type=LightType.Directional;sun.shadows=LightShadows.Soft;sun.shadowBias=.04f;sun.shadowNormalBias=.23f;
        sun.transform.rotation=Quaternion.Euler(38,-35,0);
        RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.fog=true;RenderSettings.fogMode=FogMode.Linear;RenderSettings.fogStartDistance=28;RenderSettings.fogEndDistance=365;
        layout=Resources.Load<PinebayLayout>("PinebayLayout");
        CreateBorough();
#if UNITY_EDITOR
        if(capture==null)
#endif
        if(layout)layout.Populate(root,DressAuthored);
        BuildSites();Streetscape();Harden();BuildLawns();
        FinishGroves();
        Random.state=oldState;
    }
    void Tree(Transform parent,Vector3 p,float scale){
        var t=Group("Evergreen",p,Random.Range(0,360),parent);
        var trunk=t.gameObject.AddComponent<BoxCollider>();trunk.center=Vector3.up;trunk.size=V(.37f,2,.37f);
        t.localScale=Vector3.one*scale;
        var shape=flora.Tree(Random.value<.55f?Flora.Kind.Spruce:Flora.Kind.Maple,FloorToInt(Repeat(p.x*3+p.z*7+t.localEulerAngles.y,40)));
        var g=Group("Tree",Vector3.zero,0,t);g.localScale=Vector3.one*(5.2f/shape.mesh.bounds.max.y);
        g.gameObject.AddComponent<MeshFilter>().sharedMesh=shape.mesh;g.gameObject.AddComponent<MeshRenderer>().sharedMaterial=townMat;
    }
    void Shop(float x,float z,int yaw,string name,string col,string trim,bool pawn=false){
        var t=Group(name,V(x,.11f,z),yaw);
        Box(t,0,.005f,-.5f,11.9f,.11f,8.35f,"d4c8ab",true);
        Box(t,0,2.26f,2.7f,10.6f,4.6f,.28f,col,true);
        Box(t,0,4.78f,0,10.9f,.29f,6.5f,ivory);
        Box(t,0,5,0,11.04f,.16f,6.55f,trim);
        Box(t,0,3.9f,-3,10.6f,1.69f,.32f,col);
        Box(t,0,3.78f,-3.21f,6.11f,.88f,.2f,trim);
        for(int s=-1;s<=1;s+=2)Box(t,0,3.78f+s*.4f,-3.329f,6,.037f,.05f,limestone);
        Sign(t,name,0,3.78f,-3.34f,.58f*Min(1,15.5f/name.Length),ivory);
        for(int side=-1;side<=1;side+=2){
            Box(t,side*5.2f,2.38f,0,.24f,4.75f,6,col,true);
            Box(t,side*3.65f,.52f,-3,3.13f,1.03f,.25f,col,true);
            Box(t,side*3.63f,2.72f,-2.97f,3.08f,.48f,.14f,glass,true);
            Box(t,side*3.65f,1,-3.12f,3.25f,.11f,.22f,ivory);
            for(float q=2.12f;q<5.4f;q+=1.51f)Box(t,side*q,2,-3.1f,.093f,2,.13f,ivory);
            for(int j=0;j<3;j++)Box(t,side*3.6f+j*.3f,2.69f,-3.06f,.087f,.24f,.021f,"47859a").localEulerAngles=V(0,0,-29);
        }
        for(int a=-1;a<=1;a+=2){
            Box(t,a*1.57f,1.53f,-3,.97f,3.02f,.26f,trim,true);
            Box(t,a*1.57f,1.63f,-3.16f,.74f,2.25f,.07f,glass);
        }
        for(int i=-10;i<=10;i++){
            string stripe=pawn&&i%2!=0?ivory:trim;
            Box(t,i*.5f,3,-3.58f,.505f,.1f,1.24f,stripe).localEulerAngles=V(-16,0,0);
            Box(t,i*.5f,2.78f,-4.16f,.505f,.24f,.08f,stripe);
        }
        Furnish(t,x,z,trim,pawn);
        if(!pawn)return;
        Box(t,0,.58f,-1.54f,9,1.09f,.89f,"614334",true);
        Box(t,0,1.17f,-1.54f,9.22f,.13f,1,ivory);
        Sign(t,"BUY   /   SELL   /   APPRAISE",0,.66f,-2.03f,.26f,ivory);
        for(int i=-1;i<=1;i++){
            Ball(t,3.99f+i*.33f,3.74f-Abs(i)*.26f,-3.44f,.32f,gold);
            Box(t,3.99f+i*.33f,4.11f-Abs(i)*.19f,-3.42f,.057f,.68f,.053f,navy);
        }
        for(int i=-1;i<=1;i++){
            Box(t,0,1.83f+i*.99f,1.6f,9.8f,.14f,1,wood);
            for(int k=-5;k<=5;k++)Display(t,(k+5+(i+1)*4)%16,V(k*.85f,1.91f+i*.99f,1.52f),.74f);
        }
    }
    void Casino(){
        var t=Group("Lucky Gull",TownState.Table+Vector3.up*.11f);
        string pink="ff427a",plum="47224c";
        Box(t,0,.002f,0,11.8f,.1f,9,plum);Box(t,0,5.12f,0,12,.32f,9,plum);
        Box(t,0,2.51f,4.36f,11.8f,5,.31f,navy,true);
        Box(t,0,.07f,-4,4,.07f,4,"ab2456");Velvet(t);
        for(int i=-1;i<=1;i+=2){
            Box(t,5.81f*i,2.5f,0,.25f,5,9,plum,true);
            Box(t,4*i,2,-4.24f,3.8f,4,.28f,plum,true);
            for(int j=0;j<5;j++)Box(t,(2.25f+j*.79f)*i,2,-4.44f,.13f,4,.11f,j%2==0?pink:gold);
            for(int j=0;j<3;j++){
                var a=Group("Jackpot",V(i*4.68f,0,j*1.52f-1.6f),-90*i,t);
                Box(a,0,1,0,1.27f,2,.81f,navy,true);
                Box(a,0,1.67f,-.41f,1.19f,1.06f,.15f,gold);
                Box(a,0,1.65f,-.49f,1.1f,.91f,.08f,black);
                Box(a,0,.97f,-.55f,1.24f,.2f,.43f,pink);
                Sign(a,"7 7 7",0,1.65f,-.56f,.41f,gold);
                Ball(a,.49f,1.2f,-.56f,.14f,red);
            }
            Cone(t,V(i*1.53f,0,-.8f),.34f,.78f,pink,12,.87f);
        }
        Box(t,0,4.52f,-4.45f,12,2.4f,.55f,navy);
        Box(t,0,4.5f,-4.78f,11.58f,2.09f,.16f,plum);
        for(int j=0;j<24;j++)for(int s=-1;s<=1;s+=2)Ball(t,j*.48f-5.52f,4.52f+s*.99f,-4.93f,.116f,gold);
        Sign(t,"LUCKY  GULL",0,5.02f,-4.93f,.82f,"ffc98a");
        Sign(t,"C  A  S  I  N  O",0,4.31f,-4.94f,.39f,gold);
        Model("Light_Chandelier",V(0,3.55f,-1.69f),0,2.52f,t);
        for(int s=-1;s<=1;s+=2)Model("Houseplant_4",V(s*3.59f,.08f,-3.36f),0,1.8f,t);
        Box(t,0,.61f,.96f,4,1.12f,1.66f,wood,true);
        Box(t,0,1.23f,.96f,4.13f,.14f,1.78f,"189572");
        Sign(t,"BLACKJACK",0,.77f,.1f,.5f,ivory);
        for(int i=0;i<7;i++)Cone(t,V(Random.Range(-1,1f),1.32f,Random.Range(.2f,1.5f)),.1f,.07f*i+.05f,i%2==0?red:ivory,12,1f);
        Post(TownState.Table+V(0,.19f,2.5f),180,7,Motion.Reach,plum);
        for(int i=-5;i<=5;i++){
            Box(t,i,2.4f,4.14f,.099f,4.8f,.1f,i%2==0?pink:gold);
            if(i%2==0)Ball(t,i,3.98f,3.84f,.39f,gold);
        }
        Box(t,0,2.72f,3.89f,8.85f,1.56f,.2f,plum);
        Sign(t,"LUCKY  GULL",0,2.86f,3.68f,1.03f,"ff99cb");
        Sign(t,"P I N E B A Y",0,2.24f,3.68f,.36f,gold);
        for(int i=0;i<5;i++){
            var card=Box(t,-.69f+i*.29f,1.312f,.45f,.202f,.012f,.28f,ivory);
            card.localEulerAngles=V(0,i*21,0);
        }
        var light=Group("Neon",V(0,3,-1),0,t).gameObject.AddComponent<Light>();
        light.type=LightType.Point;light.range=9;light.intensity=8;light.color=C("ff87ac");
    }
    void Yard(){
        var t=Group("Salvage",TownState.Yard+Vector3.up*.11f);
        Box(t,0,0,-2,18,.1f,17,"c4a375");
        for(int i=0;i<32;i++){
            Box(t,-8.32f+i*.54f,1,-10,.5f,2,.15f,i%4==0?wood:"bb8550",true);
            if(i%3==0)Box(t,-8.32f+i*.54f,.66f,-8.62f,1.4f,1.25f,1.32f,wood,true);
        }
        for(int i=-1;i<=1;i+=2)Box(t,i*4,2,6,.24f,4,.23f,wood,true);
        Box(t,0,3.78f,6,9,1.24f,.35f,red);
        Sign(t,Names.Recycling.ToUpper(),0,3.8f,6.21f,.5f,ivory,180);Sign(t,Names.Recycling.ToUpper(),0,3.8f,5.79f,.5f,ivory);
        for(int i=0;i<6;i++){
            float x=-7+i*2.44f;
            for(int j=0;j<3;j++)Cone(t,V(x,j*.28f,-4.13f),.67f,.24f,black,16,1);
            Box(t,x,.53f,.12f,1.84f,1.07f,.88f,i%2==1?"64877d":"9a683b",true);
        }
    }
    public Transform lotSign;
    void Lot(){
        var t=Group("Parcel 07",TownState.Center+Vector3.up*.11f);
        for(int side=-1;side<=1;side+=2){
            for(int i=-9;i<=9;i+=3)Box(t,side*9.5f,.5f,i,.16f,1,.16f,wood);
            for(float y=.3f;y<1;y+=.49f)Box(t,side*9.5f,y,0,.11f,.13f,19,wood);
        }
        lotSign=Group("Listing",TownState.Lot+Vector3.up*.11f,180);
        Box(lotSign,0,1,.045f,.17f,2,.17f,wood,true);   // behind the board, or it covers the address
        Box(lotSign,0,1.71f,0,2.42f,1.22f,.12f,ivory);
        Box(lotSign,0,1.93f,-.08f,2.29f,.63f,.08f,red);
        Sign(lotSign,"FOR SALE",0,1.93f,-.141f,.54f,ivory);
        Sign(lotSign,Names.Lot.ToUpper()+"   $800",0,1.4f,-.14f,.25f,navy);
    }
    Transform Truck(Vector3 pos,float yaw,string color)=>PickupModel(pos,yaw,color);
    public Transform Build(Structure s){
        var t=Group(Goods.builds[s.kind],s.pos,s.rotation*90);
        switch(s.kind){
            case 0:for(int i=-4;i<=4;i++)Box(t,i*.3f,.10f,0,.28f,.22f,2.64f,wood,true);break;
            case 1:for(int i=-4;i<=4;i++)Box(t,i*.236f,.55f,0,.203f,1.1f,.13f,ivory,true);break;
            case 2:Tree(t,Vector3.zero,1);break;
            case 3:case 7:
                float h=s.kind==3?.96f:.52f;
                Box(t,0,h,0,2,.15f,.87f,wood,true);
                for(int j=-1;j<=1;j+=2)Box(t,j*.8f,h/2,0,.12f,h,.7f,steel,true);
                if(s.kind==3)Box(t,.5f,1.23f,0,.66f,.41f,.42f,red,true);
                else Box(t,0,.91f,.39f,2,.55f,.14f,wood);
                break;
            case 5:
                Box(t,0,1.14f,0,.14f,2.28f,.14f,black);
                Ball(t,0,2.3f,0,.48f,gold);
                var l=Group("Lantern",V(0,2.31f,0),0,t).gameObject.AddComponent<Light>();
                l.range=6;l.intensity=3;l.color=C("ffda91");break;
            default:
                float w=s.kind==4?2.36f:1.26f;
                Box(t,0,1.28f,w,w*2,2.56f,.12f,wood,true);
                for(int i=0;i<8;i++)Box(t,0,.17f+i*.32f,w+.07f,w*2,.03f,.025f,"754429");
                Box(t,0,1.43f,w+.111f,w*1.24f,1.38f,.085f,ivory);
                Box(t,0,1.43f,w+.19f,w*1.14f,1.21f,.08f,glass);
                Box(t,0,1.43f,w+.25f,.095f,1.26f,.055f,ivory);
                Box(t,0,1.43f,w+.25f,w*1.18f,.086f,.055f,ivory);
                Box(t,0,.73f,w+.24f,w*1.4f,.11f,.34f,ivory);
                Box(t,w*.57f,3.12f,w*.52f,.49f,1.64f,.55f,"9e5241");
                for(int j=-1;j<=1;j+=2){
                    Box(t,j*w,1.28f,w,.18f,2.58f,.24f,ivory);
                    Box(t,j*w,1.28f,0,.16f,2.56f,w*2,wood,true);
                    float center=j*(w+.56f)*.5f;
                    Box(t,center,1.28f,-w,w-.56f,2.56f,.16f,"b87544",true);
                    for(int i=1;i<=8;i++)Box(t,center,.285f*i,-w-.089f,w-.56f,.028f,.023f,"8b5339");
                    Box(t,j*.61f,1.2f,-w-.11f,.115f,2.41f,.12f,ivory);
                    if(s.kind==4){
                        Box(t,center,1.51f,-w-.13f,1.16f,1.28f,.12f,ivory);
                        Box(t,center,1.51f,-w-.207f,1,.99f,.08f,glass);
                        Box(t,center,1.51f,-w-.255f,.067f,1.06f,.04f,ivory);
                        Box(t,center,1.51f,-w-.255f,1.04f,.06f,.044f,ivory);
                        Box(t,center,.86f,-w-.2f,1.25f,.095f,.27f,wood);
                    }
                    float rise=Tan(Deg2Rad*18)*w*.5f;
                    for(int i=0;i<10;i++)Box(t,0,2.9f-rise+(i+.5f)*rise*.2f,j*w,w*2*(1-i*.1f),rise*.218f,.129f,wood);
                    Box(t,j*w*.5f,2.91f,0,w*1.25f,.18f,w*2+.63f,navy).localEulerAngles=V(0,0,-j*18);
                }
                if(s.kind==6){
                    // Two clear, usable shelves along the rear wall of the player's shed.
                    for(int j=-1;j<=1;j+=2)Box(t,j*.98f,1.13f,.87f,.065f,2.26f,.56f,steel,true);
                    foreach(float y in new[]{.49f,1.34f}){
                        Box(t,0,y,.86f,2.04f,.074f,.64f,wood,true);
                        Box(t,0,y,.532f,2.04f,.052f,.023f,gold);
                    }
                }
                Box(t,0,2.51f,-w,1.19f,.38f,.19f,wood,true);
                Box(t,0,2.37f,-w-.095f,1.37f,.14f,.22f,ivory);break;
        }
        return t;
    }
}