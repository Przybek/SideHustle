using UnityEngine;
using static Scenery;
using static TownState;
using static UnityEngine.Mathf;
using Random=UnityEngine.Random;

public partial class Scenery {
    void House(float x,float z,int s,bool graded=false){
        string wall=Choose("b49983","cfa47b","a4b9b2","789694","f3cd95","d19672");
        float f=z+5*s;
        m.Block(x,2.29f,z,12,4.52f,10,wall,0,true);
        m.Block(x,.38f,z,12.12f,.62f,10.12f,"857468");
        m.Block(x,4.45f,z,12.46f,.28f,10.36f,ivory);
        for(int i=-1;i<=1;i+=2){
            Window(x+3.68f*i,2.16f,f,2.38f,2.21f,s,ivory);
            Window(x+3.68f*i,2.16f,z-5*s,2.08f,1.66f,-s,ivory);
            m.Quad(V(x+3.18f*i,5.63f,z),Vector3.forward*5.42f,V(3.21f,-1.29f*i,0),iron);
            m.Quad(V(x+3.18f*i,5.59f,z),V(3.21f,-1.29f*i,0),Vector3.forward*5.42f,iron);
            for(int j=0;j<12;j++){
                float len=12-j;
                m.Panel(x,4.58f+.195f*j,z+i*5.01f,len,.21f,i,wall);
            }
            m.Block(x+i*1.93f,1.55f,f+s*1.87f,.21f,3.04f,.21f,ivory,0,true);
            m.Quad(V(x+i*6.01f,2.15f,z),Vector3.up*.99f,Vector3.forward*1.34f*i,Pane(),2);
            m.Block(x+3.3f*i,.51f,f+1.23f*s,2.4f,.94f,1.44f,"5d7b41");
        }
        m.Block(x,1.53f,f+.08f*s,1.86f,2.92f,.23f,ivory);
        m.Panel(x,1.48f,f+.21f*s,1.56f,2.77f,s,"743f34");
        m.Panel(x,2.02f,f+.227f*s,1.12f,.97f,s,glass,2);
        m.Block(x-.53f,1.21f,f+s*.28f,.13f,.13f,.12f,gold);
        m.Block(x,3.14f,f+s,4.53f,.21f,2.5f,iron);
        m.Block(x,.18f,f+s,4.52f,.28f,2.32f,"968775",0,true);
        if(!graded)m.Block(x,.116f,f+s*4.54f,1.82f,.022f,8.5f,curb,3);
        m.Block(x+3.7f,5.72f,z,.93f,2.92f,1.15f,"af6843",1);
    }
    void Suburb(int x,int z){
        for(int j=-1;j<=1;j++)for(int s=-1;s<=1;s+=2){
            if(j==0&&s==1)Townhouse(x,z+15,s,z%3==0?"2Story_Wide_Mat":z%3==1?"2Story_GableRoof_Mat":"1Story_GableRoof_Mat",13);
            else House(x+j*20,z+s*10,s);
            Model("Bush_Common_Flowers",V(x+j*20-4,.11f,z+s*18.85f),j*151,.75f,null,false);
            Leafy(x+j*20+6,z+s*19,.86f);
            for(int k=-1;k<=1;k+=2){
                m.Block(x+j*20+k*5.27f,.61f,z+s*21,7,.98f,.15f,"e5d7c0",0,true);
                for(int q=-3;q<=3;q++)m.Block(x+j*20+k*5.27f+q,.65f,z+s*21,.13f,1.2f,.21f,ivory);
            }
        }
        if(z==-160&&x==360||z==96&&x==280){
            for(int i=-2;i<=2;i++)m.Block(x+i*1.45f,.37f,z+2.03f,1.39f,.53f,.92f,wood,0,true);
            m.Block(x-2,.94f,z+2,1.23f,.69f,.56f,glass);
        }
    }
    void Park(int x,int z){
        // The grass itself is laid by BuildLawns once the trees stand.
        m.Block(x,.131f,z,5,.02f,44,curb,3);
        m.Block(x,.144f,z,60,.02f,4,curb,3);
        for(int k=-1;k<=1;k+=2)for(int j=-1;j<=1;j+=2){
            for(int a=0;a<6;a++)Leafy(x+k*Random.Range(6,28),z+j*Random.Range(7,20),Random.Range(.89f,1.57f));
            m.Block(x+8*k,.61f,z+j*3,3,.18f,.61f,"9e6843",0,true);
            m.Block(x+8*k,.98f,z+j*3.27f,3,.63f,.14f,"9e6843",0,true);
            for(int i=-1;i<=1;i+=2)m.Block(x+8*k+i,.34f,z+j*3,.15f,.52f,.61f,iron);
        }
        m.Ring(V(x,.12f,z),.64f,3.54f,3.58f,limestone,16);
        m.Ring(V(x,.76f,z),.02f,3.58f,.01f,"5da7b7",16);
        m.Solid(V(x,.42f,z),V(6,.78f,6));
        m.Ring(V(x,.76f,z),1.96f,.72f,.42f,limestone);
        m.Ring(V(x,2.72f,z),.71f,.42f,1.74f,limestone,12);
        m.Ring(V(x,3.43f,z),.01f,1.74f,.01f,"6fafa9",12);
    }
    void Depot(float x,float z){
        // Open north side of the court leads to the first clearout and the truck.
        for(int i=-1;i<=1;i+=2)Facade(x+15*i,z-20,-1,29,3);
        Facade(x+10,z+20,1,18,3);
        Facade(x+24.8f,z+20,1,11,4);
        for(int i=0;i<6;i++)m.Block(x-26+4*i,.121f,z+19.7f,.083f,.017f,7.21f,"e2dab9");
        float a=15.74f,f=-21.52f;
        m.Block(a,.66f,f,5.69f,.81f,2.45f,iron,0,true);
        m.Block(a-1.97f,1.59f,f,1.79f,1.42f,2.24f,"b9563c",0,true);
        m.Block(a-1.97f,1.89f,f,1.83f,.65f,2.27f,glass);
        m.Block(a+1.02f,2.03f,f,3.91f,2.49f,2.49f,ivory,0,true);
        m.Block(a+1.02f,2.13f,f,3.92f,.54f,2.52f,"cd5238");
        m.Block(a+3,1.99f,f,.13f,2.29f,2.24f,iron);
        for(int i=-1;i<=1;i+=2){
            for(int side=-1;side<=1;side+=2)m.Wheel(a+i*1.85f,.566f,f+side*1.29f,.456f,side);
            for(int j=0;j<2;j++)m.Block(a+3.29f,1.14f+.61f*j,f+i*.45f,.53f,.57f,.81f,"ac7549");
        }
        for(int i=0;i<3;i++)m.Block(21+i*.84f,.46f,-25,.77f,.68f,.65f,"cba47f",0,true);
        m.Block(33,1,-29,3.6f,1.82f,1.97f,"37655a",0,true);
        m.Block(33,1.92f,-29,3.73f,.21f,2.08f,iron);
        m.Block(13.13f,1.21f,-34,3.4f,2.28f,5.1f,"8e4a34",1,true);
        Leafy(30,-23,1.08f);
        Model("Couch_Medium1",V(27,.11f,-25),-20,.59f);
        m.Solid(V(27,.61f,-25),V(2.62f,1.04f,1.23f));
        Model("Table_RoundSmall",V(29.83f,.11f,-25),0,.64f);
        m.Solid(V(29.83f,.47f,-25),V(1.11f,.74f,1.11f));
        Model("Chair_1",V(31,.11f,-24.83f),-70,.84f);
        m.Solid(V(31,.64f,-24.83f),V(.63f,1.24f,.61f));
    }
    void Scrapyard(int x,int z){
        Yard();
        for(int s=-1;s<=1;s+=2){
            m.Block(x+19*s,4.8f,z-1,15,9.6f,31,Brick(),1,true);
            m.Block(x+19*s,9.62f,z-1,15.54f,.39f,31.61f,iron);
            for(int j=-1;j<=1;j++)Window(x+19*s+j*4,7.06f,z+14.5f,3.2f,2.08f,1,iron);
            m.Panel(x+19*s,2.5f,z+14.54f,7.8f,5,1,steel);
        }
        Truck(V(x+8,.1f,z+14),180,"d69b4d");
    }
    readonly System.Collections.Generic.List<Vector3> depots=new();
    void Warehouse(int x,int z){
        depots.Add(V(x,0,z));
        int num=Random.Range(4,9);
        m.Block(x,5,z-5,52,10,24,Brick(),1,true);
        m.Block(x,10.08f,z-5,52.4f,.52f,24.4f,iron);
        for(int i=-3;i<=3;i++){
            Window(x+i*7,7.36f,z+7,5.83f,2.75f,1,iron);
            m.Panel(x+i*7,2.52f,z+7.13f,5,5,1,steel);
            for(int j=0;j<9;j++)m.Panel(x+i*7,.5f+j*.52f,z+7.16f,5,.052f,1,iron);
        }
        for(int i=0;i<num;i++){
            float a=x-24+i*6.22f;
            string col=Choose("865344","9d4937","38605b","4c6275","ce8842");
            m.Block(a,1.65f,z+14,6,3.2f,2.88f,col,0,true);
            for(int j=-6;j<=6;j++)m.Block(a+j*.44f,1.65f,z+15.46f,.13f,2.93f,.08f,col);
        }
        WaterTank(x,10.34f,z-5);
    }
    void Forest(int x,int z){
        bool cabin=x==-120&&z==-288||x==200&&z==-224;
        if(cabin){
            bool main=x<0;
            m.Block(x+18,.118f,z,31,.026f,3.8f,"bc9466",4);
            for(int j=-1;j<=1;j+=2)for(int q=0;q<8;q++){
                Model(q%2==0?"Fern_1":"Bush_Common_Flowers",V(x+3.51f+3.91f*q,.11f,z+(2.41f+q%3*.24f)*j),q*117,q%2==0?.23f:.65f,null,false);
                if(q%3==1)Model("Rock_Medium_1",V(x+3.36f+q*3.91f,.1f,z+3.6f*j),q*34,.39f,null,false);
            }
            Build(new Structure{kind=main?4:6,pos=V(x,.11f,z),rotation=main?3:0});
            if(main){
                m.Block(x+2.67f,2.63f,z,.2f,.46f,3.91f,"295647");
                Sign(root,"PINE  WOODS",x+2.8f,2.64f,z,.35f,ivory,-90);
            }
            for(int i=-1;i<=1;i+=2){
                m.Ring(V(x+7,.1f,z+7*i),2.71f,2.1f,.01f,i==1?"d2823b":"48757b",5);
                m.Solid(V(x+7,1,z+7*i),V(2.74f,1.9f,2.63f));
            }
        }
        for(int a=-5;a<=5;a++)for(int j=-4;j<=4;j++){
            float px=x+a*5.81f+Random.Range(-1.6f,1.6f),pz=z+j*5.13f+Random.Range(-1.5f,1.5f);
            if(Random.value<.32f||cabin&&((Abs(px-x)<11&&Abs(pz-z)<10)||px>x&&Abs(pz-z)<5))continue;
            float size=Random.Range(.78f,1.72f);
            if(Random.value<.14f)Leafy(px,pz,size);
            else {
                var key=j%2==0?"Pine_2":"Pine_4";
                if(!Authored(key,V(px,.11f,pz),a*195+j*26,size*.85f)){
                    PlantTree(px,.06f,pz,(j%2==0?7.1f:9.2f)*size*.85f,true,true);
                    m.Solid(V(px,1.66f,pz),V(.61f*size,3.3f,.61f*size));
                }
            }
            bool grass=Region.OpenGround(px,pz,2);
            for(int k=-2;k<=2;k++){
                float h=Random.Range(.21f,.55f),xg=px+1+k*.17f;
                if(grass&&k==0)Undergrowth(xg,pz,.75f+h);
            }
        }
    }
    void Waterfront(){
        m.Begin(Group("East river span",Vector3.zero),townMat);
        m.Block(-413,.024f,0,13,.08f,678,curb,3);
        m.Block(-414,.115f,96,10,.21f,14,"95704f",0,true);
        for(int i=0;i<15;i++)m.Block(-414,.223f,89.41f+i*.94f,9.96f,.012f,.026f,iron);
        for(int i=-3;i<=3;i++)if(i!=0)m.Block(-416,.79f,96+i*1.76f,1.6f,1.35f,1.46f,"af7957",0,true);
        m.Block(-684,-.68f,0,320,1.8f,1560,curb);
        for(int i=0;i<3;i++)for(int j=-18;j<=18;j++){
            float x=-547-37*i+Random.Range(-4,4),z=j*36+Random.Range(-4,4);
            Highrise(x,z,Random.Range(15,26),22,Random.Range(33,119));
        }
        for(int k=-12;k<=12;k++){
            Highrise(k*34,Random.Range(688,713),24,20,Random.Range(35,119));
            for(int j=0;j<7;j++){
                float a=34*k+j*5.2f;
                m.Ring(V(a,0,-632-j%3*4),Random.Range(13,28),7,.03f,j%2==0?"34463a":"414f38",7);
                m.Ring(V(1195+j%3*4,0,a),Random.Range(8,19),8,.03f,j%2==0?"4a5638":"434f36",7);
            }
        }
        for(int i=-7;i<=7;i+=2){
            float z=i*101+34;
            for(int j=-1;j<=1;j+=2){
                float x=-465+j*9;
                m.Block(x,29,z,6,66,8,"b99a79",1);
                m.Block(x,61,z,7.4f,2.73f,9,"e3ca9e");
            }
            m.Block(-465,51,z,15,7,8,"b7a188");
            m.Block(-465,59,z,18,3,8,limestone);
        }
        m.Block(-465,17,34,22,2,1520,iron);
        for(int j=-1;j<=1;j+=2)for(int i=-150;i<150;i++){
            float z=i*5,x=-465+j*9;
            float Height(float a)=>23+38*Pow((a-202*Round(a/202))/101,2);
            m.Rod(V(x,12.41f,z+34),V(x,12.41f,z+39),.26f,iron);
            m.Rod(V(x,12.41f,z+34),V(x,16,z+39),.19f,iron);
            m.Block(x,18.61f,z+36.5f,.39f,1.41f,5,iron);
            m.Rod(V(x,Height(z),z+34),V(x,Height(z+5),z+39),.28f,iron);
            m.Rod(V(x,18,z+34),V(x,Height(z),z+34),.073f,iron);
        }
        m.Finish();
    }
}
