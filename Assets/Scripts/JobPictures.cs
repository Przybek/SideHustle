using System;
using System.Collections.Generic;
using UnityEngine;
using static Goods;
using static Scenery;
using static UnityEngine.Mathf;

// PEOPLE owner. What a job really carries, photographed from models by the same little studio as the shop goods.
public partial class Scenery {
    void Dogs(Transform t){
        Box(t,0,.02f,0,.86f,.04f,.46f,"b8743a");for(int s=-1;s<=1;s+=2){Box(t,0,.06f,s*.225f,.86f,.08f,.02f,"9c5f2e");Box(t,s*.425f,.06f,0,.02f,.08f,.46f,"9c5f2e");}
        for(int i=-1;i<=1;i++)Model("Hotdog",V(i*.25f,.045f,0),0,.24f,t);
    }
    void Teas(Transform t,Vector3 at){
        for(int i=0;i<3;i++){
            var p=at+V((i-1)*.2f,0,i==1?-.06f:.05f);
            Cone(t,p,.058f,.2f,"b8662a",10,1.35f);Cone(t,p+V(0,.2f,0),.084f,.02f,"f7f4ee",10,1);
            Limb(t,p+V(.01f,.2f,0),p+V(.05f,.33f,0),.01f,"d3483b",1);Oval(t,p+V(-.05f,.22f,-.05f),V(.03f,.03f,.012f),"f2d24b");
        }
    }
    // Flat and long things would float in an empty frame, so step in until the corners nearly touch it.
    static void Closer(Camera eye,Bounds b){
        for(int pass=0;pass<2;pass++){
            float most=0;
            for(int i=0;i<8;i++){
                var v=eye.WorldToViewportPoint(b.center+Vector3.Scale(b.extents,V((i&1)*2-1,(i&2)-1,(i&4)/2-1)));
                most=Max(most,Max(Abs(v.x-.5f),Abs(v.y-.5f))*2);
            }
            eye.transform.position=Vector3.LerpUnclamped(b.center,eye.transform.position,Clamp(most*1.03f,.45f,1.3f));
        }
    }
    void JobPictures(Dictionary<string,Action<Transform>> items){
        items["run0"]=Dogs;
        items["run0b"]=t=>{Dogs(t);Teas(t,V(0,0,-.42f));};
        items["run1"]=t=>{var amp=ObjectModel(new Find{kind=7});amp.SetParent(t,false);amp.localScale=Vector3.one*1.4f;Box(t,0,-.03f,0,1f,.05f,.56f,"8a5a34");};
        items["run2"]=t=>{
            // Esme's idea of a birthday cake: a hot dog with candles in it.
            Box(t,0,.015f,0,.98f,.03f,.5f,"c9ccd0");
            for(int s=-1;s<=1;s+=2)Oval(t,V(0,.12f,s*.1f),V(.41f,.095f,.1f),"d9984e");
            Limb(t,V(-.4f,.17f,0),V(.4f,.17f,0),.075f,"b5452f",1);Oval(t,V(-.4f,.17f,0),V(.05f,.075f,.075f),"b5452f");Oval(t,V(.4f,.17f,0),V(.05f,.075f,.075f),"b5452f");
            for(int i=0;i<8;i++)Limb(t,V(-.36f+i*.09f,.25f,i%2==0?-.035f:.035f),V(-.27f+i*.09f,.25f,i%2==0?.035f:-.035f),.016f,"f0b92e",1);
            for(int i=0;i<5;i++){float x=-.28f+i*.14f;Limb(t,V(x,.24f,0),V(x,.4f,0),.013f,i%2==0?"5b9bd0":"e8779b",1);Oval(t,V(x,.43f,0),V(.014f,.028f,.014f),"ffb02e");}
        };
        items["run3"]=t=>{
            Box(t,0,.02f,0,.86f,.04f,.5f,"a87a45");for(int s=-1;s<=1;s+=2){Box(t,0,.13f,s*.24f,.86f,.22f,.025f,"b98a52");Box(t,s*.42f,.13f,0,.025f,.22f,.5f,"b98a52");}
            for(int i=0;i<11;i++)Oval(t,V(-.3f+i%4*.2f+(i/4%2)*.06f,.27f+i/8*.09f,-.14f+i/4%3*.14f),V(.095f,.09f,.095f),i%3==0?"f0a25a":i%3==1?"ee8f52":"f4b66e");
        };
        items["run3b"]=t=>{
            Cone(t,V(0,0,0),.4f,.14f,"c9ccd0",18,1.12f);Oval(t,V(0,.15f,0),V(.41f,.06f,.41f),"d99a4a");
            for(int i=0;i<5;i++){Limb(t,V(-.3f+i*.15f,.2f,-.26f),V(-.3f+i*.15f,.2f,.26f),.022f,"eec27a",1);Limb(t,V(-.26f,.215f,-.3f+i*.15f),V(.26f,.215f,-.3f+i*.15f),.022f,"e8b768",1);}
        };
        items["run4"]=t=>{
            Cone(t,V(0,0,0),.24f,.46f,"a9d4dd",18,1);Cone(t,V(0,.46f,0),.25f,.07f,"5d7b41",18,1);
            Oval(t,V(0,.25f,-.23f),V(.1f,.065f,.05f),"f08a2c");Oval(t,V(.12f,.25f,-.21f),V(.05f,.07f,.02f),"f4a54e");Oval(t,V(-.06f,.27f,-.275f),V(.012f,.012f,.012f),"17191b");
        };
        items["run5"]=t=>{
            Limb(t,V(-.12f,.02f,0),V(-.12f,.3f,0),.03f,"b9bec4",1);Limb(t,V(-.12f,.3f,0),V(-.24f,.36f,0),.03f,"b9bec4",1);Limb(t,V(-.12f,.3f,0),V(0,.36f,0),.03f,"b9bec4",1);
            Limb(t,V(-.24f,.36f,0),V(-.24f,.78f,0),.03f,"b9bec4",1);Limb(t,V(0,.36f,0),V(0,.78f,0),.03f,"b9bec4",1);
        };
        items["run5b"]=t=>{
            Cone(t,V(0,0,0),.24f,.24f,"d3483b",16,.8f);Cone(t,V(0,.25f,0),.17f,.44f,"cfe3e6",16,1.3f);Cone(t,V(0,.69f,0),.23f,.06f,"26221f",16,.9f);
            Limb(t,V(.2f,.34f,0),V(.34f,.4f,0),.025f,"cfe3e6",1);Limb(t,V(.34f,.4f,0),V(.32f,.62f,0),.025f,"cfe3e6",1);Oval(t,V(0,.12f,-.21f),V(.04f,.04f,.02f),"f2d24b");
        };
        items["rod"]=t=>{var r=ToolModel(Rod);r.SetParent(t,false);r.localRotation=Quaternion.Euler(-38,90,0);};
        items["detector"]=t=>{var r=ToolModel(Detector);r.SetParent(t,false);r.localRotation=Quaternion.Euler(18,64,0);};
        items["drip"]=t=>{for(int i=0;i<2;i++){var p=V(i*.2f-.1f,0,i*.07f);Cone(t,p+V(0,.12f,0),.07f,.2f,i==0?"6fa8c9":"86b9d4",10,1);Cone(t,p+V(0,.04f,0),.022f,.08f,"e9e1cf",8,3.1f);Limb(t,p,p+V(0,.05f,0),.014f,"e9e1cf",1);Oval(t,p+V(0,-.03f,0),V(.016f,.024f,.016f),"4f93bd");}};
        for(int i=0;i<=TownState.Pallet;i++){int kind=i;items["heavy"+kind]=t=>{var m=HeavyModel(kind);m.SetParent(t,false);m.localRotation=Quaternion.Euler(0,kind==1||kind==3?170:kind<3?158:-14,0);};}
    }
}
public partial class Harbor {
    static string JobKey(int run,int leg)=>run==0&&leg>1?"run0b":(run==3||run==5)&&leg>1?"run"+run+"b":"run"+run;
    void JobPicture(float x,float y,float s,string key,bool frame=true){
        if(frame)Round(x,y,s,s,"f3e6c8",s*.14f);
        var pic=city.Thumb(key);
        if(pic)GUI.DrawTexture(new Rect(x+s*.03f,y+s*.03f,s*.94f,s*.94f),pic,ScaleMode.ScaleToFit);
    }
}
