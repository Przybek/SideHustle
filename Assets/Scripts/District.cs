using UnityEngine;
using System.Linq;
using static UnityEngine.Mathf;
using static TownState;
using Random=UnityEngine.Random;

public partial class Scenery {
    public Transform[] lids=new Transform[Bins.Length];
    public Transform pickup,rack;
    Transform sea;
    public void Tide(float time){
        sea.localPosition=V(Sin(time*.4f),.055f*Sin(time*1.25f),0);
    }
    void Display(Transform t,int kind,Vector3 p,float scale){
        var m=ObjectModel(new Find{kind=kind});m.SetParent(t,false);
        m.localPosition=p;m.localScale=Vector3.one*scale;m.localEulerAngles=Vector3.up*Random.Range(-18,20);
    }
    void Furnish(Transform t,float x,float z,string trim,bool pawn){
        int id=System.Array.FindIndex(Desks,d=>d.x==x&&d.z==z);
        for(int s=-1;s<=1;s+=2){
            for(int i=-1;i<=1;i++){
                Box(t,s*2.85f,4.59f,i*1.7f,1.93f,.1f,.81f,navy);
                Box(t,s*2.85f,4.53f,i*1.7f,1.78f,.05f,.69f,"fff5ce");
            }
            Model(s==1?"Houseplant_6":"Houseplant_8",V(s*1.98f,.062f,-3.69f),s*90,s==1?.95f:.89f,t);
            var pot=Group("Planter",V(s*1.98f,.36f,-3.69f),0,t).gameObject.AddComponent<BoxCollider>();
            pot.size=V(.51f,.61f,.51f);
        }
        var lamp=Group("Lighting",V(0,3,-.59f),0,t).gameObject.AddComponent<Light>();
        lamp.type=LightType.Point;lamp.color=C("ffe2b4");lamp.intensity=8;lamp.range=8;
        float till=pawn?-1.57f:.49f;
        Box(t,1.48f,1.34f,till,.8f,.23f,.58f,black);
        Box(t,1.48f,1.66f,till,.67f,.46f,.11f,navy);
        Box(t,1.48f,1.66f,till-.064f,.58f,.33f,.027f,"47b999");
        Sign(t,"$  0.00",1.48f,1.66f,till-.09f,.13f,ivory);
        if(pawn)return;
        Box(t,0,.076f,0,10,.03f,5.45f,id==3?"b15247":"828b97");
        for(int i=-4;i<=4;i++)Box(t,i,.095f,0,.019f,.009f,5.45f,steel);
        for(int i=-2;i<=2;i++)Box(t,0,.095f,i,10,.009f,.019f,steel);
        Box(t,0,.65f,.49f,5.77f,1.13f,.87f,trim,true);
        Box(t,0,1.22f,.49f,5.87f,.11f,.99f,ivory);
        Box(t,0,.31f,.044f,5.81f,.12f,.09f,gold);
        Sign(t,new[]{"GROCERIES","CUSTOMS","TELLER","CHECK  IN","TRADE  IN","REPAIRS","FREIGHT","TOBACCO","FIREARMS","SEEDS  &  SOIL","FITTING  ROOM","CARS  BOUGHT"}[id],0,.81f,.036f,.268f,ivory);
        clerks[id]=Post(t.TransformPoint(V(0,.1f,1.58f)),t.eulerAngles.y+180,new[]{1,3,7,8,4,6,2,10,0,8,5,9}[id],Motion.Pick,trim);
        clerks[id].Wear(People.Clerk(id).look);
        Box(t,0,2.78f,2.41f,6,.99f,.13f,trim);
        Sign(t,StoreNames[id].ToUpper(),0,2.78f,2.31f,.37f*Min(1,17f/StoreNames[id].Length),ivory);
        for(int s=-1;s<=1;s+=2){
            var shelf=Group("Showcase",V(4.01f*s,0,.07f),s*90,t);
            Box(shelf,0,1.34f,.48f,3.8f,2.63f,.15f,navy,true);
            for(int j=0;j<3;j++){
                float h=.31f+j*.79f;
                Box(shelf,0,h,0,3.88f,.12f,1,wood,true);
                for(int k=-2;k<=2;k++){
                    var a=V(k*.71f,h+.065f,0);
                    if(id>=FirstDesks)Stocked(shelf,id,a,k+2,j);
                    else if(id==0)Merchandise(shelf,a,k+2+j*3+(s>0?4:0));
                    else if(id==1)Cone(shelf,a,.33f,.51f,black,12,1);
                    else if(id==3||id==2){
                        string shade=id==2?steel:new[]{red,gold,aqua,ivory}[(k+2+j)%4];
                        Box(shelf,a.x,a.y+.24f,0,.49f,.48f,.4f,shade);
                        Box(shelf,a.x,a.y+.24f,-.21f,.31f,.14f,.02f,id==2?navy:ivory);
                    }else Display(shelf,id==4?(k==0?3:10):id==5?(k%2==0?9:1):(k+2+j)%5,a,.56f);
                }
            }
        }
        if(id<FirstDesks)Display(t,new[]{6,9,6,0,3,1,11}[id],V(-1.6f,1.28f,.42f),.78f);
        else Counter(t,id);
    }
    void Stocked(Transform shelf,int id,Vector3 a,int k,int j){
        switch(id){
            case 7:
                for(int i=0;i<3;i++)Box(shelf,a.x-.2f+i*.2f,a.y+.14f,a.z-.1f,.16f,.28f,.3f,new[]{"a8392f","d9c9a4","31506b","7a5a2f","3f6a4d"}[(k+i+j*2)%5]);
                if(k%2==0)Box(shelf,a.x,a.y+.36f,a.z-.05f,.5f,.13f,.34f,"6b4128");break;
            case 8:
                if(j==2){var g=ToolModel(k%2==0?3:1);g.SetParent(shelf,false);g.localPosition=a+V(-.3f,.22f,-.2f);g.localRotation=Quaternion.Euler(0,90,0);}
                else if(j==1){var g=ToolModel(2);g.SetParent(shelf,false);g.localPosition=a+V(-.12f,.1f,-.2f);g.localRotation=Quaternion.Euler(0,90,0)*Quaternion.Euler(0,0,8);Box(shelf,a.x,a.y+.02f,a.z-.15f,.5f,.04f,.4f,"4a2f2f");}
                else for(int i=0;i<4;i++)Box(shelf,a.x-.2f+i*.13f,a.y+.08f+(i%2)*.0f,a.z-.15f,.12f,.16f,.26f,i%2==0?"b9833c":"5c6a3c");break;
            case 9:
                if(j==0){Box(shelf,a.x,a.y+.2f,a.z-.1f,.5f,.36f,.4f,k%2==0?"5b4a38":"7a6a3f");Box(shelf,a.x,a.y+.22f,a.z-.31f,.3f,.16f,.01f,ivory);}
                else if(j==1){Cone(shelf,a+V(0,0,-.1f),.15f,.24f,"b4623f",9,1.25f);Oval(shelf,a+V(0,.38f,-.1f),V(.2f,.16f,.18f),k%2==0?"5f8f3f":"7f9a45");}
                else for(int i=0;i<3;i++)Box(shelf,a.x-.18f+i*.18f,a.y+.14f,a.z-.2f,.15f,.26f,.02f,new[]{"5b7f45","c08a2f","56688c"}[(i+k)%3]);break;
            case 10:
                for(int i=0;i<4;i++)Box(shelf,a.x,a.y+.05f+i*.09f,a.z-.1f,.52f-.02f*(i%2),.08f,.4f,jackets[(k*3+i+j*5)%12]);break;
            default:
                if(j==0)Cone(shelf,a+V(0,0,-.1f),.3f,.24f,"23242c",14,1);
                else if(j==1)Box(shelf,a.x,a.y+.15f,a.z-.1f,.44f,.3f,.36f,k%2==0?"8a5a34":"5d6671");
                else Model(TownState.Cars[(k+j)%5].key,a+V(0,.02f,-.1f),90,.12f,shelf);break;
        }
    }
    void Counter(Transform t,int id){
        var spot=Group("Counter goods",V(-1.5f,1.28f,.42f),0,t);
        switch(id){
            case 7:Box(spot,0,.06f,0,.5f,.12f,.32f,"6b4128",true);for(int i=0;i<4;i++)Limb(spot,V(-.2f,.15f,-.1f+i*.065f),V(.2f,.15f,-.1f+i*.065f),.028f,"7d4d30",.95f);break;
            case 8:var g=ToolModel(2);g.SetParent(spot,false);g.localPosition=V(-.1f,.05f,0);g.localRotation=Quaternion.Euler(0,60,90);g.localScale=Vector3.one*1.3f;Box(spot,0,.01f,0,.66f,.02f,.4f,"4a2f2f");break;
            case 9:Cone(spot,Vector3.zero,.16f,.24f,"b4623f",10,1.25f);Plant(Group("Tomato",V(0,.22f,0),0,spot),0,.45f);break;
            case 10:for(int i=0;i<3;i++)Box(spot,-.24f+i*.25f,.05f,0,.22f,.1f,.3f,jackets[i*4+1]);break;
            default:Box(spot,0,.1f,0,.42f,.2f,.3f,"dfe3e4");Sign(spot,"KEYS",0,.1f,-.16f,.1f,navy);break;
        }
    }
    void Velvet(Transform t){
        for(int i=-5;i<=5;i++)for(int j=-4;j<=4;j++){
            Box(t,i,.061f,j,.41f,.013f,.41f,"b45161").localEulerAngles=V(0,45,0);
            Box(t,i,.071f,j,.22f,.013f,.22f,"e3a459").localEulerAngles=V(0,45,0);
        }
        for(int j=-2;j<=2;j++){
            Box(t,j*2.2f,4.88f,0,.12f,.1f,8.48f,"e6a543");
            for(int i=-1;i<=1;i+=2){
                Cone(t,V(j*2.2f,3.98f,i*2.82f),.42f,.38f,plumColor,8,.35f);
                Ball(t,j*2.2f,3.99f,i*2.82f,.35f,gold);
                Box(t,j*2.2f,4.61f,i*2.82f,.04f,.68f,.04f,black);
            }
        }
    }
    const string plumColor="8e2756";
    Transform Limb(Transform t,Vector3 a,Vector3 b,float r,string col,float ratio){
        var f=Cone(t,a,r,(b-a).magnitude,col,8,ratio);
        f.localRotation=Quaternion.FromToRotation(Vector3.up,b-a);return f;
    }
    Transform Oval(Transform t,Vector3 p,Vector3 size,string col){
        var q=Group("Oval",p,0,t);
        q.localScale=size;
        float[] radii={.28f,.78f,1,.95f,.71f,.21f};
        for(int i=0;i<5;i++)Cone(q,V(0,i*.4f-1,0),radii[i],.406f,col,9,radii[i+1]/radii[i]);
        return q;
    }
}