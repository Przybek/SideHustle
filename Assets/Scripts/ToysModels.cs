using System.Collections.Generic;
using UnityEngine;
using static Scenery;
using static TownState;
using static UnityEngine.Mathf;

// High striker, coin ride, capsule machines and four loose cans. Moving parts hang below a fixed one.
// The payphones were already standing in town, so they get no model of their own.
public partial class Scenery {
    public readonly List<Transform> toyRoots=new();     // fixed props, in the order striker, ride, capsule machines
    public Transform toyMallet,toyPuck,toyPony,toyCapsule;
    public BoxCollider toyPonyHull;
    public Transform[] toyCans=new Transform[0];
    public const float PuckLow=.66f,PuckHigh=4.14f;     // where the puck rests and where it meets the bell
    public static readonly Vector3 PonyPivot=new(0,.62f,0),Saddle=new(0,.2f,-.06f);

    partial void ToySites(){
        toyRoots.Clear();
        toyRoots.Add(HighStriker());toyRoots.Add(CoinPony());
        foreach(var at in Gumballs)toyRoots.Add(CapsuleMachine(at));
        toyCans=new Transform[CanHomes.Length];
        for(int i=0;i<toyCans.Length;i++)toyCans[i]=LooseCan(i);
        toyCapsule=Group("Capsule",Vector3.zero);m.Begin(toyCapsule,townMat);
        m.Ring(V(0,-.045f,0),.045f,.02f,.05f,"e8e4da",8);m.Ring(Vector3.zero,.045f,.05f,.02f,"d8443c",8);m.Ring(V(0,.045f,0),.004f,.02f,.001f,"d8443c",8);
        m.Finish();toyCapsule.gameObject.SetActive(false);
    }
    Transform Loose(Transform parent,string name,Vector3 at){var t=Group(name,at,0,parent);m.Begin(t,townMat);return t;}

    Transform HighStriker(){
        var t=Site("High striker",Striker,StrikerYaw);
        const string board="d9cfb8",frame="7d3a34",trim="c79a35";
        // Platform, tower and the two struts that keep it standing in the wind
        m.Block(0,.09f,.12f,1.34f,.18f,1.3f,"8a6a4c",16);for(int i=0;i<6;i++)m.Block(0,.183f,-.42f+i*.215f,1.32f,.006f,.014f,"5b4636");
        m.Solid(V(0,.09f,.12f),V(1.34f,.18f,1.3f));
        m.Block(0,2.42f,-.16f,.56f,4.5f,.1f,board);for(int s=-1;s<=1;s+=2)m.Block(s*.31f,2.42f,-.14f,.07f,4.56f,.16f,frame);
        m.Solid(V(0,2.42f,-.15f),V(.7f,4.6f,.2f));
        for(int s=-1;s<=1;s+=2){m.Rod(V(s*.3f,2.7f,-.2f),V(s*.58f,.12f,-.5f),.03f,frame);m.Block(s*.055f,2.4f,-.1f,.022f,3.7f,.03f,galv);}
        // Scale: a stripe every tenth, coloured towards the top, and lamps up both sides
        string[] band={"6f8f62","6f8f62","8a9a55","a8a04c","c0a045","c79a35","c98435","c46a35","b9503a","a8392f"};
        for(int i=0;i<10;i++){
            float y=PuckLow+(i+1)*(PuckHigh-PuckLow)/10;
            m.Block(-.19f,y,-.105f,.12f,.03f,.012f,band[i]);m.Block(.19f,y-.17f,-.106f,.13f,.3f,.01f,band[i]);
            for(int s=-1;s<=1;s+=2)m.Block(s*.31f,y-.1f,-.05f,.035f,.035f,.03f,i%2==0?"ffe0a0":"f2b98a",5);
        }
        // Bell under a small roof
        m.Ring(V(0,4.27f,-.02f),.05f,.19f,.18f,gold,14);m.Ring(V(0,4.32f,-.02f),.09f,.18f,.11f,gold,14);m.Ring(V(0,4.41f,-.02f),.04f,.11f,.01f,gold,14);m.Rod(V(0,4.43f,-.02f),V(0,4.6f,-.02f),.018f,galv);
        m.Block(0,4.64f,-.08f,.86f,.06f,.52f,frame);m.Block(0,4.98f,-.12f,1.5f,.6f,.07f,frame);m.Block(0,4.98f,-.08f,1.42f,.52f,.02f,board);
        // The pad with its lever, and a price board
        m.Ring(V(0,.18f,.34f),.16f,.2f,.18f,"3a3d42",12);m.Ring(V(0,.34f,.34f),.05f,.18f,.17f,"26262b",12);m.Ring(V(0,.39f,.34f),.006f,.17f,.001f,"33353a",12);
        m.Block(0,.26f,.08f,.09f,.06f,.36f,galv);
        m.Block(-.56f,.62f,-.32f,.05f,.9f,.05f,timber,16);m.Block(-.56f,1.02f,-.28f,.44f,.34f,.03f,board);
        m.Finish();
        Letters(t,"HIGH STRIKER",0,4.98f,-.06f,.2f,"7a2f28");Letters(t,"$2 A SWING",-.56f,1.07f,-.255f,.075f,"2b2b2e");Letters(t,"STAND CLEAR",-.56f,.95f,-.255f,.05f,"7a2f28");
        for(int i=2;i<=8;i+=2)Letters(t,(i*10).ToString(),-.19f,PuckLow+i*(PuckHigh-PuckLow)/10+.075f,-.095f,.09f,"2b2b2e");
        lampSpots.Add(t.TransformPoint(V(0,4.4f,1.1f)));
        toyPuck=Loose(t,"Puck",V(0,PuckLow,-.075f));m.Block(0,0,0,.17f,.11f,.06f,"b23a2e");m.Block(0,0,.032f,.17f,.03f,.008f,ivory);m.Finish();
        // The hands are the origin, the head is on +Z.
        toyMallet=Loose(t,"Mallet",Vector3.zero);
        m.Rod(V(0,0,-.12f),V(0,0,.86f),.019f,"b98a55");m.Rod(V(0,0,-.12f),V(0,0,.12f),.023f,"2b2b2e");
        m.Block(0,0,.86f,.17f,.32f,.17f,"8c6d4c",16);for(int s=-1;s<=1;s+=2)m.Block(0,s*.13f,.86f,.185f,.035f,.185f,"4b4f55");m.Finish();
        MalletRest();return t;
    }
    public void MalletRest(){toyMallet.localPosition=V(.33f,.99f,-.03f);toyMallet.localRotation=Quaternion.LookRotation(V(.17f,-.72f,.42f));}

    // Lit panel, coin box, and a pony that has carried smaller people than you.
    Transform CoinPony(){
        var t=Site("Coin ride",Pony,PonyYaw);
        const string coat="b98452",mane="4a3226",tack="a8392f";
        m.Block(0,.13f,0,.58f,.26f,1.16f,"3f6a78");m.Block(0,.268f,0,.52f,.016f,1.1f,"2b2f33");m.Block(0,.05f,0,.62f,.1f,1.2f,"26262b");
        for(int s=-1;s<=1;s+=2)m.Block(s*.292f,.16f,0,.006f,.05f,1.1f,"d9cfb8");
        m.Ring(V(0,.27f,0),.13f,.09f,.06f,"33353a",10);
        // Coin box on its own foot, clear of the nose, slot towards the street
        m.Place(0,0,.8f,-90);m.Block(0,.52f,0,.16f,1.04f,.2f,"d9cfb8");m.Block(0,1.055f,0,.19f,.05f,.23f,"a8392f");m.Block(0,.72f,-.104f,.11f,.16f,.012f,galv);m.Block(0,.74f,-.112f,.012f,.05f,.004f,"17191b");m.Block(0,.52f,-.104f,.09f,.07f,.01f,"f2d9a8",5);m.Block(0,.02f,0,.24f,.04f,.28f,"26262b");m.Reset();
        m.Solid(V(0,.54f,.8f),V(.24f,1.08f,.2f));
        m.Finish();
        toyPonyHull=t.gameObject.AddComponent<BoxCollider>();toyPonyHull.center=V(0,.55f,0);toyPonyHull.size=V(.6f,1.1f,1.2f);
        Letters(Group("Plate",V(.103f,.9f,.8f),90,t),"$1",0,0,.002f,.07f,"7a2f28");
        toyPony=Loose(t,"Pony",PonyPivot);
        void Barrel(float x,float y,float z,float pitch,float len,float a,float b,string col,int sides=10){m.Place(x,y,z,0,pitch);m.Ring(Vector3.zero,len,a,b,col,sides);m.Reset();}
        Barrel(0,0,-.33f,90,.33f,.165f,.18f,coat);Barrel(0,0,0,90,.3f,.18f,.16f,coat);Barrel(0,0,.3f,90,.07f,.16f,.05f,coat);
        m.Place(0,0,-.33f,0,-90);m.Ring(Vector3.zero,.07f,.165f,.05f,coat,10);m.Reset();
        Barrel(0,.06f,.22f,28,.42f,.125f,.085f,coat);                                           // neck, head, muzzle
        Barrel(0,.47f,.36f,112,.17f,.088f,.075f,coat,8);Barrel(0,.405f,.515f,112,.14f,.07f,.055f,"d9b083",8);Barrel(0,.354f,.644f,112,.012f,.055f,.004f,"8a6248",8);
        m.Ring(V(0,.44f,.36f),.09f,.088f,.04f,coat,8);
        for(int s=-1;s<=1;s+=2){
            m.Block(s*.045f,.545f,.365f,.03f,.08f,.02f,coat);m.Block(s*.079f,.47f,.45f,.012f,.03f,.03f,"1b1a1d");
            m.Rod(V(s*.1f,-.08f,.24f),V(s*.11f,-.2f,.4f),.038f,coat);m.Rod(V(s*.11f,-.2f,.4f),V(s*.11f,-.32f,.34f),.03f,coat);m.Block(s*.11f,-.33f,.34f,.065f,.05f,.07f,mane);
            m.Rod(V(s*.1f,-.08f,-.26f),V(s*.11f,-.19f,-.42f),.042f,coat);m.Rod(V(s*.11f,-.19f,-.42f),V(s*.11f,-.31f,-.5f),.03f,coat);m.Block(s*.11f,-.325f,-.5f,.065f,.05f,.07f,mane);
            m.Rod(V(s*.18f,.16f,.02f),V(s*.2f,-.1f,.04f),.012f,"3a2a22");m.Block(s*.2f,-.11f,.04f,.05f,.02f,.09f,galv);
            m.Rod(V(0,.4f,.2f),V(s*.24f,.42f,.2f),.016f,galv);                                    // handle bars
        }
        for(int i=0;i<5;i++)m.Block(0,.2f+i*.078f,.155f+i*.036f,.035f,.1f,.08f,mane);
        m.Rod(V(0,.05f,-.38f),V(0,-.16f,-.54f),.04f,mane);
        m.Block(0,.175f,-.06f,.27f,.05f,.36f,tack);m.Block(0,.23f,-.21f,.24f,.1f,.05f,tack);m.Block(0,.215f,.1f,.13f,.09f,.04f,tack);
        m.Finish();return t;
    }

    Transform CapsuleMachine(Vector3 at){
        var t=Site("Capsule machine",at,180);
        m.Ring(Vector3.zero,.05f,.2f,.17f,"26262b",10);m.Ring(V(0,.05f,0),.5f,.05f,.05f,galv,8);
        m.Block(0,.72f,0,.38f,.36f,.36f,"a8392f");m.Block(0,.915f,0,.42f,.04f,.4f,"d9cfb8");
        for(int a=-1;a<=1;a+=2)for(int b=-1;b<=1;b+=2)m.Block(a*.185f,1.12f,b*.175f,.018f,.4f,.018f,galv);
        // Capsules in the tank, packed the way they fall. The same heap in every machine.
        string[] shell={"d8443c","e8b53a","4a8fc0","5d9a52","e8e4da","c65f8e"};
        for(int y=0;y<4;y++)for(int i=0;i<9;i++){
            int k=y*9+i;if(y==3&&i%4==1)continue;
            float x=(i%3-1)*.108f+(y%2)*.022f-.011f,z=(i/3-1)*.103f+.014f*((k*7)%3-1),h=.955f+y*.078f+.012f*((k*5)%3);string col=shell[(k*5+y)%6];
            m.Ring(V(x,h,z),.045f,.022f,.052f,"e8e4da",7);m.Ring(V(x,h+.045f,z),.045f,.052f,.02f,col,7);m.Ring(V(x,h+.09f,z),.004f,.02f,.001f,col,7);
        }
        m.Block(0,1.34f,0,.42f,.05f,.4f,"a8392f");m.Ring(V(0,1.365f,0),.05f,.12f,.04f,"d9cfb8",8);
        m.Block(0,.79f,.186f,.15f,.15f,.012f,galv);m.Place(0,.79f,.195f,0,90);m.Ring(Vector3.zero,.03f,.045f,.045f,"c9ccd0",10);m.Ring(V(0,.03f,0),.002f,.045f,.001f,"c9ccd0",10);m.Reset();m.Block(0,.79f,.235f,.09f,.022f,.022f,"c9ccd0");
        m.Block(0,.61f,.186f,.13f,.1f,.014f,"26262b");m.Block(0,.645f,.2f,.12f,.03f,.012f,galv);
        m.Solid(V(0,.68f,0),V(.44f,1.36f,.44f));m.Finish();
        Letters(t,"CAPSULES  $1",0,.915f,.203f,.05f,"7a2f28");return t;
    }
    // Loose on purpose: the collider lives with the limbs, so cars, thrown gear and cameras ignore it and feet do not.
    Transform LooseCan(int i){
        var t=Loose(null,"Loose can",CanHomes[i]+Vector3.up*CanTall*.5f);
        string col=i%2==0?"8d9391":"7f8a84";const float h=CanTall,r=CanRadius;
        m.Ring(V(0,-h*.5f,0),h,r*.88f,r,col,12);m.Place(0,-h*.5f,0,0,180);m.Ring(Vector3.zero,.004f,r*.88f,.001f,"5d6260",12);m.Reset();
        for(int k=0;k<3;k++)m.Ring(V(0,-h*.32f+k*h*.29f,0),.022f,r*(.93f+.04f*k),r*(.93f+.04f*k)+.012f,"6d7371",12);
        m.Ring(V(0,h*.5f,0),.03f,r+.016f,r+.016f,"6d7371",12);m.Ring(V(0,h*.5f+.03f,0),.045f,r+.016f,r*.35f,col,12);m.Ring(V(0,h*.5f+.075f,0),.004f,r*.35f,.001f,col,12);
        m.Block(0,h*.5f+.095f,0,.11f,.02f,.025f,"4b4f55");for(int s=-1;s<=1;s+=2)m.Block(s*(r+.012f),h*.24f,0,.02f,.03f,.1f,"4b4f55");
        m.Finish();
        t.gameObject.layer=Resident.Layer;
        var hull=t.gameObject.AddComponent<CapsuleCollider>();hull.radius=r;hull.height=h;
        return t;
    }
}
