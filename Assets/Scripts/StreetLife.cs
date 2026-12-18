using UnityEngine;
using static UnityEngine.Mathf;

// Static details only. All positions are in metres, with Y on the supporting surface.
// Keep the two through lanes for pedestrians, the depot exit and shop approaches open.
public partial class Scenery {
    void StreetLife(){
        m.Begin(Group("Sidewalk furniture",Vector3.zero),townMat);
        for(int x=-360;x<=360;x+=80)for(int z=-160;z<=288;z+=64){
            if(x==40&&z==-32||x==280&&z==-32||x==120&&z==160)continue;
            int k=(x+360)/80+3*((z+160)/64);
            int side=(k%2==0?1:-1);
            float curbZ=z+24.82f*side;
            // Keep the centre of each block clear for entrances.
            switch(k%6){
                case 0: StreetProp("ponto_onibus",x-10,.11f,curbZ,side>0?180:0,3.13f);break;
                case 1: StreetProp("bicicletario",x+8,.11f,curbZ,0,2.85f);break;
                case 2: StreetProp("lixeira_seletiva",x+11,.11f,curbZ,side>0?180:0,2.54f);break;
                case 3: StreetProp("orelhao",x-13,.11f,curbZ,side>0?0:180,2.42f);break;
                case 4: StreetProp("banco_praca",x-9,.11f,curbZ,side>0?180:0,2.64f);break;
                default: StreetProp("vaso_planta",x+9,.11f,curbZ,0,2.15f);break;
            }
        }
        m.Finish();

        m.Begin(Group("Old Town lunch cart",Vector3.zero),townMat);
        LunchCart(13,.11f,-7.3f,"eda32e");
        StreetProp("bicicletario",56,.11f,-7.22f,180,2.85f);
        StreetProp("ponto_onibus",63,.11f,-7.22f,180,3.13f);
        StreetProp("orelhao",46,.11f,-7.22f,180,2.45f);
        Model("Croissant",V(29.72f,.846f,-25),35,.16f);
        Model("Bottle2",V(30.1f,.846f,-25),0,.19f);
        m.Finish();
        ParkMarket(40,96);ParkMarket(-120,-32);ParkMarket(120,-160);ParkMarket(-200,224);
        m.Begin(Group("River boardwalk",Vector3.zero),townMat);
        LunchCart(-411,.064f,78,"358775");
        LunchCart(-411,.064f,-41,"b9493b");
        for(int j=-6;j<=6;j++){
            float z=j*46+17;
            if(Abs(z-96)>13){
                StreetProp("banco_praca",-416,.064f,z,90,2.69f);
                StreetProp("vaso_planta",-416,.064f,z+1.9f,0,2.1f);
            }
            Model("boia_rio",V(-438,-1.47f,z+12),0,3.25f,sea);
            Model(j%3==0?"Boat":j%3==1?"canoa":"barco_pesca",
                  V(-425,-1.56f,z),7*j,j%3==0?.86f:j%3==1?4:8,sea);
        }
        for(int j=0;j<5;j++)Model("garca",V(-422-.61f*j,-1.37f,89+2.7f*j),-57+43*j,1.52f,sea);
        for(int j=-2;j<=2;j++){
            int z=32+j*64;
            if(z==-96)continue; // Dock Exchange and its shopfronts
            StreetProp("caminhao",-330,.11f,z-9,0,4.35f);
            StreetProp("lixeira_seletiva",-389,.11f,z-11,90,2.63f);
        }
        m.Finish();
        m.Begin(Group("Camp kitchens",Vector3.zero),townMat);
        CampKitchen(-120,-288);CampKitchen(200,-224);
        m.Finish();
    }

    // Axis-aligned street furniture reuses the actual imported mesh dimensions for collision.
    void StreetProp(string key,float x,float y,float z,int yaw,float scale){
        if(Authored(key,V(x,y,z),yaw,scale))return;
        Model(key,V(x,y,z),yaw,scale);
        var b=streetModels[key].mesh.bounds.size*scale;
        if(yaw%180!=0)b=V(b.z,b.y,b.x);
        m.Solid(V(x,y+b.y*.5f,z),b);
    }

    void Canopy(float x,float y,float z,float radius,string color){
        m.Ring(V(x,y,z),1.39f,.033f,.033f,iron);
        var top=V(x,y+1.46f,z);
        var center=V(x,y+1.05f,z);
        Vector3 Edge(int index)=>center+radius*V(Cos(index*PI/6),0,Sin(index*PI/6));
        for(int i=0;i<12;i++){
            string cloth=(i%2==0?color:"fff0c7");
            var a=Edge(i);var b=Edge(i+1);var lip=Vector3.up*.116f;
            m.Face(top,b,a,top,cloth,0);m.Face(top,a,b,top,cloth,0);
            m.Face(a,b,b-lip,a-lip,cloth,0);m.Face(b,a,a-lip,b-lip,cloth,0);
        }
        m.Ring(top,.075f,.077f,.012f,iron);
    }

    void LunchCart(float x,float y,float z,string paint){
        m.Block(x,y+.597f,z,2.12f,.72f,.82f,paint);
        m.Solid(V(x,y+.566f,z),V(2.2f,.913f,.931f));
        m.Block(x,y+.986f,z,2.26f,.08f,.96f,"ddd9ca");
        m.Block(x,y+.47f,z+.421f,2.05f,.08f,.04f,ivory);
        for(int side=-1;side<=1;side+=2){
            for(int j=-1;j<=1;j+=2)m.Wheel(x+j*.76f,y+.272f,z+side*.482f,.272f,side);
            m.Block(x+side*1.12f,y+.817f,z,.17f,.064f,.52f,iron);
        }
        Canopy(x-.12f,y+1.02f,z-.28f,1.45f,paint);
        m.Block(x-.24f,y+1.049f,z+.12f,.99f,.046f,.47f,iron);
        for(int i=-1;i<=1;i++)Model("Hotdog",V(x-.24f+i*.239f,y+1.073f,z+.12f),0,.217f);
        Model("ketchup",V(x+.81f,y+1.027f,z+.27f),0,.43f);
        Model("mustard",V(x+.63f,y+1.027f,z+.27f),0,.43f);
        Model("Fries",V(x+.38f,y+1.027f,z+.11f),0,.23f);
        Model("menu",V(x-.9f,y+1.027f,z+.28f),180,.63f);
        Model("crate_buns",V(x+.73f,y+1.027f,z-.18f),0,.266f);
    }

    void ParkMarket(int x,int z){
        m.Begin(Group("Park market",V(0,0,0)),townMat);
        float px=x+18,pz=z-3.8f;
        m.Block(px,.93f,pz,4.18f,.12f,.93f,"ba7950",0,true);
        for(int j=-1;j<=1;j+=2){
            float a=px+j*1.95f;
            m.Block(a,.54f,pz,.16f,.836f,.84f,wood,0,true);
            m.Block(a,1.82f,pz-.385f,.087f,1.85f,.087f,iron);
        }
        m.Block(px,.595f,pz+.45f,4.17f,.586f,.032f,"26705d");
        for(int i=-7;i<=7;i++){
            string cloth=i%2==0?"30806a":ivory;
            m.Quad(V(px+i*.31f,2.69f,pz-.32f),V(0,-.17f,1.1f),V(.155f,0,0),cloth);
            m.Quad(V(px+i*.31f,2.69f,pz-.32f),V(.155f,0,0),V(0,-.17f,1.1f),cloth);
            m.Block(px+i*.31f,2.41f,pz+.78f,.31f,.235f,.033f,cloth);
        }
        string[] produce={"crate_tomatoes","crate_carrots","crate_lettuce","crate_potatoes","crate_onions"};
        for(int i=0;i<produce.Length;i++)Model(produce[i],V(px+(i-2)*.764f,.991f,pz+.024f),0,.364f);
        StreetProp("vaso_planta",px-2.95f,.126f,pz,0,2.1f);
        StreetProp("bebedouro",x+14,.126f,z+3.74f,0,2.22f);
        for(int i=0;i<2;i++){
            float a=x-13-3.5f*i,b=z+3.7f;
            Model("table_round_A_small_decorated",V(a,.126f,b),i*180,.77f);
            m.Solid(V(a,.512f,b),V(1.05f,.772f,1.05f));
            for(int j=-1;j<=1;j+=2)StreetProp(i==0?"chair_A":"chair_B",a+j*.96f,.126f,b,-90*j,.9f);
            Model(i==0?"Croissant":"BurgerLarge",V(a-.23f,.898f,b+.04f),34,.152f);
            Model("Bottle2",V(a+.29f,.898f,b+.05f),0,.188f);
        }
        StreetProp("bicicletario",x-21,.126f,z+3.63f,0,2.81f);
        m.Finish();
    }

    void CampKitchen(float x,float z){
        float a=x+.8f,b=z+6;
        m.Block(a,.834f,b,2.16f,.12f,.97f,"a67245",0,true);
        for(int j=-1;j<=1;j+=2)m.Block(a+.89f*j,.45f,b,.113f,.68f,.84f,wood,0,true);
        Model("pot_A_stew",V(a-.31f,.895f,b),0,.72f);
        Model("Bread",V(a+.52f,.895f,b+.08f),0,.25f);
        Model("Bottle2",V(a+.86f,.895f,b-.26f),0,.23f);
        StreetProp("bicicleta",x-2.99f,.11f,z,0,2.85f);
    }
}