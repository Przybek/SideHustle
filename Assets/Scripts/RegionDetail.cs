using UnityEngine;
using static Scenery;
using static UnityEngine.Mathf;
using Random=UnityEngine.Random;

public partial class Scenery {
    // Foundation, path and fence all use the same local axes as the house.
    void FrontGarden(Transform parcel,Region.Home home){
        int side=home.style%2==0?1:-1;
        string woodColour=home.style<2?"dbd6bf":"a97b52";
        Vector3 Local(float x,float z){
            return parcel.InverseTransformPoint(Region.OnLand(parcel.TransformPoint(V(x,0,z))));
        }
        // Short front fences leave a clear gap at the walk. Vary the garden on
        // the opposite side so that successive plots have different silhouettes.
        for(int s=-1;s<=1;s+=2){
            if(s==-side&&home.style!=1){
                var tree=Region.OnLand(parcel.TransformPoint(V(s*6.9f,0,6.6f)));
                var key=home.style==2?"CommonTree_1":"CommonTree_2";
                Model(key,tree-Vector3.up*.11f,Repeat(home.x*7,360),.8f+home.style*.11f,null,false);
                m.Solid(parcel.InverseTransformPoint(tree)+Vector3.up*1.68f,V(.58f,3.8f,.58f));
            }else{
                float z=8.3f+home.style*.3f;
                Vector3 prev=default;
                for(int i=0;i<5;i++){
                    var p=Local((2.38f+i*1.24f)*s,z);
                    m.Block(p.x,p.y+.49f,p.z,.155f,1.08f,.16f,woodColour);
                    if(i>0){
                        var c=(prev+p)*.5f;
                        m.Solid(c+Vector3.up*.42f,V(1.27f,.9f,.18f));
                        for(int j=1;j<=2;j++)m.Rod(prev+Vector3.up*(.38f*j),p+Vector3.up*(.38f*j),.076f,woodColour);
                    }
                    prev=p;
                }
            }
            var plant=Region.OnLand(parcel.TransformPoint(V(4.31f*s,0,7.44f)));
            Model("Bush_Common_Flowers",plant-Vector3.up*.06f,home.yaw+70*s,.72f,null,false);
        }
        var mail=Local(side*2.35f,10.8f);
        m.Block(mail.x,mail.y+.52f,mail.z,.12f,1.15f,.12f,"805744");
        m.Block(mail.x,mail.y+1.12f,mail.z,.41f,.34f,.65f,home.style==0?"a04232":"415568");
        m.Block(mail.x,mail.y+1.15f,mail.z+.33f,.34f,.19f,.03f,ivory);
        m.Block(mail.x+.21f,mail.y+1.39f,mail.z,.05f,.37f,.09f,red);
        m.Solid(mail+Vector3.up*.63f,V(.39f,1.35f,.48f));
        if(home.style==2||home.style==4){
            m.Block(0,6.72f,0,6.1f,2.38f,8.15f,home.style==4?"c99774":"aac2be",0,true);
            m.Block(0,7.98f,0,6.58f,.28f,8.45f,iron);
            for(int j=-1;j<=1;j+=2){
                Window(1.45f*j,6.96f,4.1f,1.54f,1.39f,1,ivory);
                Window(1.45f*j,6.96f,-4.1f,1.54f,1.39f,-1,ivory);
            }
        }
    }

    void KerbParking(Region.Block block){
        // Only use the verge of a 10 m street, always on the west side
        // of a north/south street. The wider boulevard has no parking.
        if(block.x==680||block.x==760&&block.z==-32||block.kind==3)return;
        float x=block.x+33.52f;
        for(int i=0;i<2;i++){
            int variant=Abs(RoundToInt(block.x*.023f+block.z*.073f+i*3))%13;
            if(variant>6)continue;
            string key=parked[variant];
            var b=streetModels[key].mesh.bounds;
            float scale=Min(4.72f/b.size.z,2.02f/b.size.x);
            var p=V(x,.018f,block.z+i*6-6);
            Model(key,p,180,scale);
            m.Solid(p+Vector3.up*(b.size.y*scale*.5f),b.size*scale);
            m.Block(x,.013f,p.z+2.9f,2.49f,.02f,.086f,ivory);
        }
    }

    // Extend the distant skyline past the physical barrier. The river
    // remains open at both ends and the west shore faces the harbour.
    void DistantHills(){
        m.Begin(Group("Distant hills",Vector3.zero),townMat);
        void Ridge(int side,int length){
            Vector3 Bank(float u,int row){
                var p=side==0?V(Region.East,0,Region.South+u):V(Region.West+u,0,side>0?Region.North:Region.South);
                var dir=side==0?Vector3.right:Vector3.forward*side;
                float level=Region.Ground(p.x,p.z);
                float river=side==0?1:SmoothStep(0,1,InverseLerp(30,120,Abs(p.x-Region.Channel(p.z))));
                float hills=PerlinNoise(u/88+side*13+50,row*.29f+29);
                float uplift=row==0?0:row==1?4:row==2?23:row==3?58:row==4?37:80;
                p.y=level+uplift*(.35f+hills)*river;
                return p+dir*(row==0?0:row==1?17:row*42);
            }
            for(int i=0;i<length;i+=4){
                for(int row=0;row<5;row++){
                    var a=Bank(i,row);var b=Bank(i+4,row);
                    var c=Bank(i+4,row+1);var d=Bank(i,row+1);
                    string tint=row==0?"708a57":row<=2?"44705a":"476163";
                    if(side==1)m.Face(d,c,b,a,tint,0);
                    else m.Face(a,b,c,d,tint,0);
                    if(row==0||row==4||i%8!=0||a.y<1)continue;
                    float size=Random.Range(7f,21f);
                    m.Ring(a-Vector3.up*3,size,size*.29f,.08f,Choose("36644f","35594f","3e6c46"),6);
                }
            }
        }
        Ridge(0,Region.Depth);Ridge(1,Region.Width);Ridge(-1,Region.Width);
        m.Finish();
    }
}
