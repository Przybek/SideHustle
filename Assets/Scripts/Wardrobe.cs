using System.Collections.Generic;
using UnityEngine;
using static Scenery;
using static UnityEngine.Mathf;

// Rest-space tailoring, in metres relative to UAL's T-pose. One shaded, skinned
// mesh per outfit. Shared rings at each elbow and knee blend the adjacent bones.
sealed class Wardrobe {
    readonly List<Vector3> v=new(), normals=new(), blink=new(), talk=new();
    readonly List<Color32> colors=new();
    readonly List<BoneWeight> weights=new();
    readonly List<int> indices=new();
    readonly Dictionary<string,Color32> swatch=new();
    float eyelid,lip;
    const string Ink="202336",Cream="ffefd3",Gold="f4ae3b";
    struct Row{
        public Vector3 p;
        public float rx,rz;
        public BoneWeight joint;
        public Row(Vector3 p,float w,float d,int bone,int next=0,float blend=0){
            this.p=p;rx=w;rz=d;
            joint=new BoneWeight{boneIndex0=bone,boneIndex1=next,weight0=1-blend,weight1=blend};
        }
    }
    void Quad(Vector3 a,Vector3 b,Vector3 c,Vector3 d,BoneWeight lower,BoneWeight upper,string tint){
        int i=v.Count;
        var n=Vector3.Cross(b-a,d-a).normalized;
        if(!swatch.TryGetValue(tint,out var color))swatch[tint]=color=C(tint);
        void Point(Vector3 p,BoneWeight j){
            v.Add(p);weights.Add(j);normals.Add(n);colors.Add(color);
            blink.Add(eyelid==0?Vector3.zero:Vector3.up*(eyelid-p.y)*.96f);
            talk.Add(lip==0?Vector3.zero:Vector3.up*((p.y-lip)*2.1f-.011f));
        }
        Point(a,lower);Point(b,lower);Point(c,upper);Point(d,upper);
        indices.Add(i);indices.Add(i+1);indices.Add(i+2);indices.Add(i);indices.Add(i+2);indices.Add(i+3);
    }
    void Band(Row a,Row b,string color,int sides=10,int arm=0){
        Vector3 Pos(Row row,int i){
            float f=(i+.5f)*2*PI/sides;
            float offset=Sin(f)*row.rx;
            var p=row.p+V(0,0,Cos(f)*row.rz);
            return p+(arm==0?V(offset,0,0):V(0,-arm*offset,0));
        }
        for(int i=0;i<sides;i++)Quad(Pos(a,i),Pos(a,i+1),Pos(b,i+1),Pos(b,i),a.joint,b.joint,color);
    }
    void Oval(int bone,string col,Vector3 p,float w,float h,float d,int sides=9){
        var a=new Row(p-Vector3.up*h,.0001f,.0001f,bone);
        for(int i=1;i<=5;i++){
            float r=Max(.001f,Sin(i*PI/5));
            var b=new Row(p-Vector3.up*Cos(i*PI/5)*h,w*r,d*r,bone);
            Band(a,b,col,sides);a=b;
        }
    }
    void Trim(int bone,string col,Vector3 p,Vector3 size,float roll=0,float yaw=0){
        var q=Quaternion.Euler(0,yaw,roll);
        var u=q*V(size.x*.5f,0,0);var w=q*V(0,size.y*.5f,0);var f=q*V(0,0,size.z*.5f);
        var j=new BoneWeight{boneIndex0=bone,weight0=1};
        void Face(Vector3 c,Vector3 a,Vector3 b)=>Quad(c-a-b,c+a-b,c+a+b,c-a+b,j,j,col);
        Face(p+u,w,f);Face(p-u,f,w);Face(p+w,f,u);Face(p-w,u,f);Face(p+f,u,w);Face(p-f,w,u);
    }
    public Mesh Cut(int style,string shirt,Matrix4x4[] bind){
        int look=style%12;
        bool service=look==0||look==1,utility=look==2||look==3,smart=look==7;
        bool jacket=look==4||look==9||look==11;
        string skin=new[]{"d18a60","f1b77d","955641","e8a57b","9d5740","bc7459","f0b879","a9684e","e3a978","844c39","cb8160","ffd29b"}[look];
        string hair=new[]{"473237","8b4231","271f29","372330","291f28","422839","643332","241f2a","ab713b","271e28","ccc0ad","663226"}[look];
        string denim=new[]{"343c55","45628a","323d45","37405b","28344e","415567","715040","2a2a3c","48425c","394354","435366","8d4837"}[look];
        string accent=utility?"fac449":look%2==0?Cream:"f2ab48";
        float width=look==0||look==2||look==10?1.12f:look==1||look==5||look==8?.92f:1;
        Row Trunk(float y,float rx,float rz,int b,float z=0)=>new Row(V(0,y,z),rx*width,rz*width,b);
        var waist=Trunk(.91f,.183f,.144f,1,-.027f);
        Band(Trunk(.82f,.137f,.106f,1,-.019f),waist,denim);
        var belt=Trunk(.983f,.18f,.149f,1,-.018f);Band(waist,belt,denim);
        var hem=Trunk(.94f,.201f,.157f,1,-.019f);
        var a=Trunk(1.005f,.208f,.16f,1,-.013f);Band(hem,a,jacket?accent:shirt);
        var b=Trunk(1.18f,.20f,.149f,3);Band(a,b,shirt);
        var c=Trunk(1.36f,.238f,.155f,4);Band(b,c,shirt);
        var d=Trunk(1.456f,.226f,.132f,4);Band(c,d,shirt);
        var neck=Trunk(1.493f,.099f,.097f,4);Band(d,neck,shirt);
        Band(neck,Trunk(1.512f,.102f,.099f,4),jacket?accent:Ink);
        Band(Trunk(1.45f,.085f,.081f,4),Trunk(1.637f,.077f,.076f,5),skin);
        if(utility||jacket||smart){
            Trim(3,Ink,V(0,1.115f,.146f),V(.019f,.256f,.017f));
            Trim(4,Ink,V(0,1.353f,.148f),V(.019f,.225f,.014f));
            Trim(4,accent,V(.102f*width,1.348f,.14f*width),V(.077f,.047f,.02f),0,17);
        }
        for(int s=-1;s<=1;s+=2){
            int leg=s<0?15:19,arm=s<0?8:12;
            Row L(float y,float w,float depth,int joint,float z=0,float blend=0)=>new Row(V(s*.089f,y,z),w,depth,leg+joint,leg+joint+1,blend);
            var thigh=L(.916f,.111f,.132f,0,-.013f);
            var knee=L(.533f,.084f,.093f,0,0,.5f);
            var shin=L(.38f,.087f,.09f,1,-.016f);
            var ankle=L(.143f,.075f,.077f,1,-.03f);
            Band(knee,thigh,denim);Band(shin,knee,denim);Band(ankle,shin,denim);
            Band(L(.125f,.078f,.08f,1,-.032f),L(.191f,.082f,.083f,1,-.029f),Ink);
            // Sneakers, soles, heel tabs and laces
            var sole=L(.012f,.094f,.165f,2,.042f);
            var rim=L(.049f,.096f,.163f,2,.042f);
            Band(L(.01f,.0001f,.0001f,2),sole,Ink);
            Band(sole,rim,Cream);Band(rim,L(.10f,.087f,.154f,2,.041f),utility?"a96333":Ink);
            Band(L(.10f,.087f,.154f,2,.041f),L(.159f,.079f,.084f,2,-.028f),utility?"bb7840":Ink);
            for(int j=0;j<3;j++)Trim(leg+2,Cream,V(s*.089f,.126f+j*.008f,.117f-j*.019f),V(.084f,.012f,.009f));
            Trim(leg+2,accent,V(s*.171f,.082f,.018f),V(.018f,.035f,.09f));
            Row A(float x,float r,int joint,float mix=0)=>new Row(V(s*x,1.441f,-.066f),r,r,arm+joint,arm+joint+1,mix);
            var elbow=A(.465f,.072f,0,.5f);
            Band(A(.117f,.074f,0),A(.208f,.109f,0),shirt,9,s);
            Band(A(.208f,.109f,0),A(.36f,.092f,0),shirt,9,s);
            Band(A(.36f,.092f,0),A(.398f,.094f,0),accent,9,s);
            string sleeve=jacket||smart||utility?shirt:skin;
            Band(A(.397f,.079f,0),elbow,sleeve,9,s);
            Band(elbow,A(.525f,.078f,1),sleeve,9,s);
            Band(A(.525f,.078f,1),A(.689f,.054f,1),sleeve,9,s);
            Band(A(.689f,.055f,1),A(.723f,.055f,1),sleeve==skin?skin:Ink,9,s);
            Band(A(.723f,.051f,1),A(.753f,.046f,1,.5f),skin,9,s);
            Oval(arm+2,skin,V(s*.807f,1.438f,-.064f),.092f,.046f,.06f,8);
            for(int q=0;q<4;q++)Oval(arm+2,skin,V(s*(.907f-.006f*Abs(1-q)),1.421f,-.108f+.029f*q),.058f,.024f,.018f,6);
            Oval(arm+2,skin,V(s*.831f,1.405f,.002f),.056f,.032f,.029f,7);
            if(service||utility)Trim(4,service?Cream:accent,V(s*.112f,1.383f,.122f*width),V(.045f,.20f,.027f),-s*13,15*s);
            if(smart||jacket)Trim(4,Cream,V(s*.055f,1.442f,.135f),V(.059f,.12f,.023f),s*32);
        }
        if(service){
            Trim(4,Cream,V(0,1.29f,.151f),V(.29f,.172f,.036f));
            Trim(3,Cream,V(0,1.118f,.15f),V(.328f,.235f,.037f));
            Trim(1,Cream,V(0,.957f,.15f),V(.346f,.163f,.033f));
            Trim(3,shirt,V(0,1.11f,.175f),V(.215f,.089f,.017f));
            Trim(4,shirt,V(0,1.31f,.175f),V(.058f,.058f,.016f),45);
        }
        if(jacket)Oval(4,shirt,V(0,1.421f,-.114f),.229f,.133f,.144f);
        if(smart)Trim(4,"b63d32",V(0,1.32f,.16f),V(.052f,.235f,.025f));
        if(look==5||look==6){
            Trim(3,"a66037",V(0,1.184f,-.189f),V(.326f,.356f,.155f));
            Trim(3,"d69747",V(0,1.136f,-.269f),V(.269f,.161f,.063f));
            for(int s=-1;s<=1;s+=2)Trim(4,"754333",V(s*.129f,1.366f,.122f),V(.041f,.268f,.047f),0,18*s);
        }
        Face(look,skin,hair,shirt);
        var mesh=new Mesh{name="Resident "+style};
        mesh.SetVertices(v);mesh.SetNormals(normals);mesh.SetColors(colors);
        mesh.SetUVs(0,new Vector2[v.Count]);mesh.SetTriangles(indices,0);
        mesh.boneWeights=weights.ToArray();mesh.bindposes=bind;
        mesh.AddBlendShapeFrame("Blink",100,blink.ToArray(),null,null);
        mesh.AddBlendShapeFrame("Speech",100,talk.ToArray(),null,null);
        return mesh;
    }
    void Face(int id,string skin,string hair,string shirt){
        float w=id==0||id==10?.182f:id==1||id==5?.153f:.167f;
        const float h=1.722f;
        Row H(float y,float rx,float rz,float z=0)=>new Row(V(0,h+y,.025f+z),w*rx,rz,6);
        var jaw=H(-.155f,.78f,.128f,.017f);
        var mid=H(-.042f,1,.161f);
        var crown=H(.15f,.959f,.156f);
        Band(H(-.189f,.39f,.075f,.024f),jaw,skin,12);Band(jaw,mid,skin,12);Band(mid,crown,skin,12);
        Band(crown,H(.201f,.65f,.11f),skin,12);
        bool glasses=id==4||id==7||id==10;
        for(int s=-1;s<=1;s+=2){
            Oval(6,skin,V(s*w,-.037f+h,.025f),.036f,.059f,.029f,7);
            if(id==1||id==5||id==4)Oval(6,Gold,V(s*(w+.009f),h-.092f,.035f),.015f,.024f,.016f,6);
            if(glasses){
                Trim(6,Ink,V(s*.075f,h+.015f,.178f),V(.143f,.09f,.037f),0,s*13);
                Trim(6,"425770",V(s*.075f,h+.017f,.193f),V(.107f,.065f,.018f),0,s*13);
                Trim(6,"86a6ac",V(s*.087f,h+.031f,.207f),V(.043f,.009f,.009f),22,s*13);
                Trim(6,Ink,V(s*.145f,h+.037f,.104f),V(.017f,.022f,.151f));
                Trim(6,Ink,V(0,h+.033f,.198f),V(.055f,.022f,.02f));
            }else{
                eyelid=h+.019f;
                Oval(6,"fff8e6",V(.063f*s,eyelid,.171f),.062f,.068f,.047f);
                Oval(6,Ink,V(.055f*s,eyelid-.004f,.214f),.026f,.035f,.015f,8);
                Oval(6,"ffffff",V(.055f*s-.007f,eyelid+.008f,.228f),.009f,.011f,.006f,6);
                eyelid=0;
            }
            Trim(6,hair,V(.069f*s,h+.104f,.176f),V(.094f,.021f,.02f),s*(id%3-1)*12,s*15);
        }
        Oval(6,skin,V(0,h-.042f,.189f),.033f,.034f,.046f,7);
        lip=h-.102f;
        Trim(6,"592f33",V(0,lip,.172f),V(.092f,.014f,.019f),id%2==0?4:-3);
        lip=0;
        if(id==0||id==2||id==10){
            for(int s=-1;s<=1;s+=2)Oval(6,hair,V(.049f*s,h-.075f,.179f),.057f,.02f,.017f,7);
            if(id==2)Band(H(-.211f,.65f,.112f),H(-.121f,.96f,.155f),hair,12);
        }
        Oval(6,hair,V(0,h+.145f,-.033f),w*1.14f,.127f,.188f);
        Oval(6,hair,V(0,h+.066f,-.075f),w*1.115f,.174f,.123f);
        if(id==0||id==3||id==6){
            string cap=id==6?Gold:shirt;
            Band(H(.118f,1.15f,.191f),H(.198f,1.13f,.19f),cap,12);
            Band(H(.198f,1.13f,.19f),H(.272f,.71f,.109f),cap,12);
            Band(H(.272f,.71f,.109f),H(.291f,.01f,.001f),cap,12);
            Oval(6,cap,V(0,h+.128f,.196f),.176f,.019f,.144f);
            Trim(6,Cream,V(0,h+.174f,.216f),V(.049f,.049f,.012f),45);
        }else if(id==2||id==9){
            Band(H(.119f,1.21f,.197f),H(.213f,1.205f,.197f),shirt,12);
            Oval(6,shirt,V(0,h+.195f,.025f),.196f,.125f,.192f);
            Trim(6,Cream,V(-.062f,h+.162f,.212f),V(.062f,.043f,.016f),0,-18);
        }else if(id==4||id==5||id==11){
            for(int j=0;j<13;j++){
                float angle=j*2*PI/13;
                Oval(6,hair,V(.146f*Sin(angle),h+.211f+.028f*Sin(4*angle),.121f*Cos(angle)),.088f,.10f,.087f,7);
            }
            Oval(6,hair,V(0,h+.246f,0),.171f,.119f,.154f);
        }else{
            for(int i=-2;i<=2;i++)Oval(6,hair,V(i*.057f,h+.183f+.016f*i,.098f),.081f,.073f,.092f,8);
            if(id==1||id==8){
                Oval(6,hair,V(0,h+.278f,-.111f),.123f,.113f,.124f);
                for(int s=-1;s<=1;s+=2)Oval(6,hair,V(w*s,h-.021f,-.04f),.049f,.173f,.108f);
            }
        }
    }
}
