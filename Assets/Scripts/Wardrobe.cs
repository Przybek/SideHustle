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
        var n=Vector3.Cross(c-a,d-b).normalized;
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
    public Mesh Cut(Look k,Matrix4x4[] bind){
        int look=k[Part.Face],build=k[Part.Build],cut=k[Part.Top],extra=k[Part.Extra];
        bool service=cut==2,utility=cut==3,smart=cut==4,tank=cut==6;
        bool jacket=cut==1||cut==7,open=cut==5;
        string skin=Look.Skins[k[Part.Skin]],hair=Look.Hairs[k[Part.HairColor]],denim=Look.Denims[k[Part.LegColor]];
        string shirt=Look.Cloths[k[Part.TopColor]];
        string under=open?(k[Part.TopColor]%2==0?"cfc5ae":"2b2d35"):shirt;
        string accent=utility?"d9a02c":k[Part.TopColor]%2==0?Cream:"d08f3a";
        float width=new[]{.8f,.84f,.93f,1.13f,1.11f,1.2f}[build];
        // Bellies bulge at the hem, beanpoles keep a straight, narrow drop.
        float belly=new[]{0,.03f,.08f,.2f,.37f,.29f}[build];
        Row Trunk(float y,float rx,float rz,int b,float z=0){
            float gut=belly*Clamp01(1-Abs(y-1.04f)/.24f);
            float slim=y>1.3f?.86f:1;
            return new Row(V(0,y,z+gut*.055f),rx*width*slim*(1+gut*.55f),rz*width*(1+gut*1.05f),b);
        }
        var waist=Trunk(.91f,.183f,.144f,1,-.027f);
        var seat=Trunk(.82f,.137f,.106f,1,-.019f);Band(seat,waist,denim);
        Band(Trunk(.775f,.02f,.02f,1,-.019f),seat,denim);          // closed from below
        var belt=Trunk(.983f,.18f,.149f,1,-.018f);Band(waist,belt,denim);
        var hem=Trunk(.94f,.201f,.157f,1,-.019f);string coat=shirt;shirt=under;
        var a=Trunk(1.005f,.208f,.16f,1,-.013f);Band(hem,a,jacket?accent:shirt);
        var b=Trunk(1.18f,.20f,.149f,3);Band(a,b,shirt);
        var c=Trunk(1.36f,.238f,.155f,4);Band(b,c,shirt);
        var d=Trunk(1.456f,.226f,.132f,4);Band(c,d,shirt);
        var neck=Trunk(1.493f,.099f,.097f,4);Band(d,neck,shirt);
        Band(neck,Trunk(1.512f,.102f,.099f,4),jacket?accent:tank?skin:Ink);
        if(tank)for(int e=-1;e<=1;e+=2)Oval(4,skin,V(e*.17f*width,1.44f,0),.085f,.055f,.1f*width,7);
        if(open)for(int e=-1;e<=1;e+=2){
            // Shirt fronts hang open over a tee
            Trim(3,coat,V(e*.135f*width,1.1f,.128f*width+belly*.09f),V(.13f*width,.32f,.03f),e*2,e*24);
            Trim(4,coat,V(e*.14f*width,1.35f,.128f*width),V(.13f*width,.22f,.03f),e*-3,e*20);
            Trim(4,Shaded(coat,.8f),V(e*.085f,1.455f,.112f),V(.055f,.1f,.022f),e*36);
            for(int q=0;q<3;q++)Trim(q<2?3:4,Shaded(coat,.72f),V(e*.137f*width,1.02f+q*.15f,.146f*width+belly*.09f),V(.125f*width,.016f,.012f),0,e*24);
            Trim(3,coat,V(0,1.2f,-.148f*width),V(.36f*width,.5f,.03f));
        }
        if(cut==8)for(int q=0;q<15;q++){
            float ang=q*2.4f,h=.98f+q%5*.1f;int bone=h<1.05f?1:h<1.27f?3:4;
            var r0=Trunk(h,.206f,.156f,bone);
            Oval(bone,q%3==0?"e7c15e":q%3==1?"d3573f":Cream,r0.p+V(Sin(ang)*r0.rx,0,Cos(ang)*r0.rz),.034f,.03f,.02f,5);
        }
        // A long, slightly crooked neck carries the oversized head.
        float neckW=new[]{.05f,.054f,.062f,.1f,.108f,.13f}[build];shirt=coat;
        var throat=new Row(V(0,1.44f,0),neckW*1.12f,neckW*1.05f,4);
        var gullet=new Row(V(0,1.545f,.008f),neckW*.94f,neckW*.92f,5);
        Band(throat,gullet,skin,8);
        Band(gullet,new Row(V(0,1.69f,.018f),neckW*1.04f,neckW,6),skin,8);
        if(neckW<.07f)Oval(5,skin,V(0,1.535f,neckW*.95f),.019f,.028f,.02f,6);
        if(utility||jacket||smart){
            Trim(3,cut==7?Cream:Ink,V(0,1.115f,.146f),V(.019f,.256f,.017f));
            Trim(4,cut==7?Cream:Ink,V(0,1.353f,.148f),V(.019f,.225f,.014f));
            Trim(4,accent,V(.102f*width,1.348f,.14f*width),V(.077f,.047f,.02f),0,17);
        }
        for(int s=-1;s<=1;s+=2){
            int leg=s<0?15:19,arm=s<0?8:12;
            int pants=k[Part.Legs],shoe=k[Part.Shoes];float baggy=pants==2?1.32f:1;
            // Noodle legs that end in oversized shoes.
            Row L(float y,float w,float depth,int joint,float z=0,float blend=0){
                float g=joint==2?1.24f:Lerp(.66f,.84f,InverseLerp(.4f,.92f,y))*(y>.2f?baggy:1);
                return new Row(V(s*.089f,joint==2?y*1.12f:y,joint==2?z*1.3f:z),w*g,depth*g,leg+joint,leg+joint+1,blend);
            }
            var thigh=L(.916f,.111f,.132f,0,-.013f);
            var knee=L(.533f,.084f,.093f,0,0,.5f);
            var shin=L(.38f,.087f,.09f,1,-.016f);
            var ankle=L(.143f,.075f,.077f,1,-.03f);
            string calf=pants==1?skin:denim;
            Band(knee,thigh,denim);
            // A rounded hip on the thigh bone: no pose, kick or fall opens a hole at the waist.
            Oval(leg,denim,V(s*.089f,.905f,-.013f),.096f*baggy,.1f,.114f*baggy,10);
            if(pants==1)Band(L(.47f,.12f,.13f,1,-.004f),L(.6f,.115f,.13f,0,0,.3f),denim);
            Band(shin,knee,calf);Band(ankle,shin,calf);
            Band(L(.125f,.078f,.08f,1,-.032f),L(.191f,.082f,.083f,1,-.029f),shoe==2?Cream:shoe==1?"5a3d28":Ink);
            if(shoe==1)Band(L(.18f,.1f,.1f,1,-.03f),L(.29f,.105f,.105f,1,-.024f),"6d4a30");
            if(shoe==2)Band(L(.18f,.082f,.083f,1,-.03f),L(.27f,.09f,.092f,1,-.026f),Cream);
            // Sneakers, soles, heel tabs and laces
            var sole=L(.012f,.094f,.165f,2,.042f);
            var rim=L(.049f,.096f,.163f,2,.042f);
            Band(L(.01f,.0001f,.0001f,2),sole,Ink);
            Band(sole,rim,Cream);Band(rim,L(.10f,.087f,.154f,2,.041f),shoe==1?"7a5030":shoe==2?Cream:shirt);
            var collar=L(.159f,.079f,.084f,2,-.028f);string lining=shoe==1?"8a5c38":shoe==2?Cream:Ink;
            Band(L(.10f,.087f,.154f,2,.041f),collar,lining);
            Band(collar,L(.176f,.03f,.03f,2,-.03f),Shaded(lining,.75f));   // filled up to the ankle
            if(shoe==2)Trim(leg+2,Shaded(shirt,.8f),V(s*.089f,.125f,.12f),V(.21f,.075f,.11f));
            else for(int j=0;j<3;j++)Trim(leg+2,Cream,V(s*.089f,.126f+j*.008f,.117f-j*.019f),V(.084f,.012f,.009f));
            Trim(leg+2,accent,V(s*.171f,.082f,.018f),V(.018f,.035f,.09f));
            Row A(float x,float r,int joint,float mix=0)=>new Row(V(s*x,1.441f,-.066f),r*.74f,r*.74f,arm+joint,arm+joint+1,mix);
            var elbow=A(.465f,.072f,0,.5f);
            string cap=tank?skin:shirt;float arms=tank?.84f:1;
            Band(A(.117f,.074f,0),A(.208f,.109f*arms,0),cap,9,s);
            Band(A(.208f,.109f*arms,0),A(.36f,.092f*arms,0),cap,9,s);
            Band(A(.36f,.092f*arms,0),A(.398f,.094f*arms,0),tank?skin:open?shirt:accent,9,s);
            string sleeve=jacket||smart||utility||open?shirt:skin;
            if(cut==7)Trim(arm,Cream,V(s*.3f,1.53f,-.066f),V(.24f,.016f,.03f));
            Band(A(.397f,.079f,0),elbow,sleeve,9,s);
            Band(elbow,A(.525f,.078f,1),sleeve,9,s);
            Band(A(.525f,.078f,1),A(.689f,.054f,1),sleeve,9,s);
            Band(A(.689f,.055f,1),A(.723f,.055f,1),sleeve==skin?skin:Ink,9,s);
            Band(A(.723f,.051f,1),A(.753f,.046f,1,.5f),skin,9,s);
            // Mitts: three fat fingers and a thumb.
            Oval(arm+2,skin,V(s*.812f,1.438f,-.064f),.099f,.056f,.078f,7);
            for(int q=0;q<3;q++)Oval(arm+2,skin,V(s*(.921f-.008f*Abs(1-q)),1.421f,-.114f+.047f*q),.066f,.032f,.027f,6);
            Oval(arm+2,skin,V(s*.836f,1.405f,.021f),.062f,.037f,.034f,6);
            if(service||utility)Trim(4,service?Cream:accent,V(s*.112f,1.383f,.122f*width),V(.045f,.20f,.027f),-s*13,15*s);
            if(smart||jacket)Trim(4,Cream,V(s*.055f,1.442f,.135f),V(.059f,.12f,.023f),s*32);
        }
        if(service){
            // The bib follows the belly. Over work boots it is the rubber kind, down to the shins.
            float Front(float y){float gut=belly*Clamp01(1-Abs(y-1.04f)/.24f);return .152f*Max(1,width)*(1+gut*1.05f)+gut*.055f;}
            bool rubber=k[Part.Shoes]==1;string bib=rubber?"d6a531":Cream,skirt=rubber?"c79527":Cream;float broad=Max(1,width);
            Trim(4,bib,V(0,1.29f,Front(1.29f)),V(.29f*broad,.172f,.036f));
            Trim(3,bib,V(0,1.118f,Front(1.118f)),V(.328f*broad,.235f,.037f));
            Trim(1,skirt,V(0,.957f,Front(.957f)),V(.346f*broad,.163f,.035f));
            if(rubber){
                Trim(3,"8f6a1c",V(0,1.02f,Front(1.02f)+.02f),V(.33f*broad,.022f,.012f));
                for(int s=-1;s<=1;s+=2)Trim(s<0?15:19,skirt,V(s*.093f,.72f,.135f),V(.18f,.33f,.032f));
            }else{
                Trim(3,shirt,V(0,1.11f,Front(1.11f)+.024f),V(.215f,.089f,.017f));
                Trim(4,shirt,V(0,1.31f,Front(1.31f)+.024f),V(.058f,.058f,.016f),45);
            }
        }
        if(jacket)Oval(4,shirt,V(0,1.421f,-.114f),.229f,.133f,.144f);
        if(smart)Trim(4,"b63d32",V(0,1.32f,.16f),V(.052f,.235f,.025f));
        if(extra==1){
            Trim(3,"a66037",V(0,1.184f,-.189f),V(.326f,.356f,.155f));
            Trim(3,"d69747",V(0,1.136f,-.269f),V(.269f,.161f,.063f));
            for(int s=-1;s<=1;s+=2)Trim(4,"754333",V(s*.129f,1.366f,.122f),V(.041f,.268f,.047f),0,18*s);
        }
        if(extra==2){
            for(int q=-4;q<=4;q++)Oval(4,Gold,V(q*.024f,1.455f-.1f*Cos(q*.36f)*1.05f+.02f,.142f*width+.012f),.016f,.016f,.012f,5);
            Trim(4,Gold,V(0,1.345f,.152f*width+.012f),V(.052f,.052f,.014f),45);
        }
        if(extra==3){
            string wool=Shaded(accent==Cream?"b5463a":"3f6a66",1);
            Band(new Row(V(0,1.475f,.004f),neckW*1.9f+.03f,neckW*1.8f+.03f,4),new Row(V(0,1.57f,.012f),neckW*1.5f+.035f,neckW*1.45f+.035f,5),wool,9);
            Trim(4,wool,V(.07f,1.35f,.165f*width),V(.085f,.28f,.03f),-6);
        }
        if(extra==5){Oval(4,Gold,V(.105f*width,1.37f,.155f*width),.034f,.04f,.014f,6);Trim(4,Ink,V(-.1f*width,1.38f,.15f*width),V(.07f,.03f,.014f));Trim(1,Ink,V(0,.985f,0),V(.42f*width,.05f,.34f*width));}
        Face(k,skin,hair);
        var mesh=new Mesh{name="Resident "+k.Code};
        mesh.SetVertices(v);mesh.SetNormals(normals);mesh.SetColors(colors);
        mesh.SetUVs(0,new Vector2[v.Count]);mesh.SetTriangles(indices,0);
        mesh.boneWeights=weights.ToArray();mesh.bindposes=bind;
        mesh.AddBlendShapeFrame("Blink",100,blink.ToArray(),null,null);
        mesh.AddBlendShapeFrame("Speech",100,talk.ToArray(),null,null);
        return mesh;
    }
    // Heads are faceted barrels, eggs, bricks and bananas. Every resident gets eyes a size
    // too large, pupils that disagree about where to look, and a nose nobody asked for.
    struct Mug{
        public float jaw,cheek,brow,crown,tall,deep,eye,gap,lid;
        public Vector2 left,right;
        public int nose,mouth;
        public Mug(float jaw,float cheek,float brow,float crown,float tall,float deep,float eye,float gap,float lid,
                   float lx,float ly,float rx,float ry,int nose,int mouth){
            this.jaw=jaw;this.cheek=cheek;this.brow=brow;this.crown=crown;this.tall=tall;this.deep=deep;
            this.eye=eye;this.gap=gap;this.lid=lid;left=new Vector2(lx,ly);right=new Vector2(rx,ry);
            this.nose=nose;this.mouth=mouth;
        }
    }
    static readonly Mug[] Mugs={
        new(.245f,.232f,.176f,.128f,.50f,.182f,.092f,.088f,.30f, .30f,-.10f,-.34f,.16f,0,0), // pear, moustache
        new(.118f,.186f,.232f,.176f,.53f,.176f,.112f,.114f,.12f, .34f,.22f,-.10f,-.30f,3,1), // egg, buck teeth
        new(.252f,.256f,.246f,.206f,.43f,.190f,.080f,.098f,.42f,-.22f,-.05f,-.42f,.05f,2,2), // brick, underbite
        new(.142f,.162f,.166f,.138f,.65f,.170f,.098f,.092f,.22f, .10f,-.38f,.36f,.30f,1,3),  // tall, single tooth
        new(.110f,.150f,.206f,.186f,.57f,.176f,.104f,.108f,.46f,-.30f,.02f,.38f,-.12f,1,0),  // light bulb, sleepy
        new(.176f,.204f,.182f,.132f,.50f,.176f,.108f,.104f,.08f, .16f,.36f,.12f,-.24f,3,1),  // bean, startled
        new(.150f,.158f,.160f,.146f,.70f,.166f,.086f,.084f,.26f, .42f,.12f,.10f,-.34f,2,3),  // plank
        new(.230f,.226f,.232f,.214f,.46f,.184f,.088f,.102f,.38f,-.12f,-.28f,.28f,-.28f,1,2), // cube, stern
        new(.250f,.236f,.190f,.140f,.52f,.186f,.098f,.098f,.18f, .20f,.30f,-.36f,.18f,0,1),  // gumdrop
        new(.134f,.196f,.186f,.144f,.55f,.176f,.106f,.102f,.34f,-.36f,-.18f,-.02f,.32f,2,0), // turnip
        new(.154f,.170f,.172f,.150f,.62f,.170f,.094f,.092f,.36f, .28f,-.26f,-.28f,-.26f,0,2), // grandpa
        new(.124f,.180f,.214f,.166f,.54f,.176f,.116f,.116f,.05f,-.08f,.34f,.30f,.28f,3,3)    // peach
    };
    void Face(Look k,string skin,string hair){
        int id=k[Part.Face],wear=k[Part.Eyewear],beard=k[Part.Beard];
        var f=Mugs[id];
        const float chin=1.565f;
        float top=chin+f.tall,tilt=(id%3-1)*.012f;
        float[] y={0,.13f,.40f,.72f,.93f,1};
        float[] w={f.jaw*.66f,f.jaw,f.cheek,f.brow,f.crown,f.crown*.52f};
        float[] d={f.deep*.62f,f.deep*.92f,f.deep,f.deep*.98f,f.deep*.82f,f.deep*.44f};
        Row H(int i,float grow=1)=>new Row(V(tilt*y[i]*6,chin+y[i]*f.tall,.022f),w[i]*grow,d[i]*grow,6);
        string shade=Shaded(skin,.86f);
        for(int i=0;i<5;i++)Band(H(i),H(i+1),i==0?shade:skin,8);
        var under=H(0);Band(new Row(under.p,.001f,.001f,6),under,shade,8);
        var crown=H(5);Band(crown,new Row(crown.p+Vector3.up*.006f,.001f,.001f,6),skin,8);
        // Width and front depth of the barrel at a height, on the flat of the octagon.
        float At(float[] v,float h){
            float u=Clamp01((h-chin)/f.tall);
            for(int i=1;i<6;i++)if(u<=y[i])return Lerp(v[i-1],v[i],InverseLerp(y[i-1],y[i],u));
            return v[5];
        }
        float Front(float h)=>.022f+At(d,h)*.924f;
        float X(float h)=>tilt*Clamp01((h-chin)/f.tall)*6;

        float gaze=chin+f.tall*.605f,cx=X(gaze),r=f.eye;
        bool specs=wear==1,shades=wear==2;
        for(int s=-1;s<=1;s+=2){
            float grow=s<0?1:id%2==0?1.13f:.88f;             // one eye always wins
            float er=r*grow,ex=cx+s*f.gap,ey=gaze+(s<0?.008f:-.006f),ez=Front(gaze)-er*.18f;
            Vector2 look=s<0?f.left:f.right;
            eyelid=ey;
            Oval(6,"fffaf0",V(ex,ey,ez),er,er*1.06f,er*.86f,8);
            // Small pupil, pushed to the edge of the eyeball it is looking towards.
            float px=look.x*er*.92f,py=look.y*er*.92f;
            float bulge=Sqrt(Max(.05f,1-(px*px+py*py)/(er*er)))*er*.86f;
            Oval(6,Ink,V(ex+px,ey+py,ez+bulge*.95f),er*.27f,er*.31f,er*.15f,7);
            Oval(6,"ffffff",V(ex+px-er*.09f,ey+py+er*.11f,ez+bulge*.95f+er*.12f),er*.075f,er*.085f,er*.05f,5);
            eyelid=0;
            Lid(V(ex,ey,ez),er*1.07f,f.lid*(s<0?1:.62f),shade);
            Lid(V(ex,ey,ez),er*1.055f,-.13f,shade);
            if(specs){
                for(int q=0;q<8;q++){
                    float a=(q+.5f)*PI/4,b=(q+1.5f)*PI/4;
                    var p0=V(ex+Cos(a)*er*1.16f,ey+Sin(a)*er*1.16f,ez+er*.62f);
                    var p1=V(ex+Cos(b)*er*1.16f,ey+Sin(b)*er*1.16f,ez+er*.62f);
                    Trim(6,Ink,(p0+p1)*.5f,V((p1-p0).magnitude*1.08f,.017f,.024f),Atan2(p1.y-p0.y,p1.x-p0.x)*Rad2Deg);
                }
                Trim(6,Ink,V(cx+s*(At(w,ey)+.008f),ey+.01f,.04f),V(.014f,.02f,.24f));
            }
            if(shades){
                Trim(6,"15171e",V(ex,ey+.006f,ez+er*.9f),V(er*2.1f,er*1.5f,.03f),s*-3);
                Trim(6,"3d4656",V(ex-er*.3f,ey+er*.3f,ez+er*.9f+.017f),V(er*.7f,er*.18f,.004f),18);
                Trim(6,Ink,V(cx+s*(At(w,ey)+.008f),ey+.01f,.05f),V(.014f,.024f,.25f));
            }
            // Brows float a little above the eyes and never match.
            float by=ey+er*1.2f+(s<0?.012f:-.004f);
            Trim(6,hair,V(ex,by,Front(by)+er*.30f),V(er*1.5f,id%4==0?.036f:.024f,.03f),s*new[]{-14,12,-24,20,6,26,-8,-20,14,-12,18,22}[id]);
            // Jug-handle ears
            float ear=chin+f.tall*.47f;
            Oval(6,skin,V(X(ear)+s*(At(w,ear)+.02f),ear,.012f),.034f,.074f,.05f,6);
            Oval(6,shade,V(X(ear)+s*(At(w,ear)+.036f),ear-.004f,.026f),.02f,.042f,.026f,6);
            if(id==1||id==5||id==4)Oval(6,Gold,V(X(ear)+s*(At(w,ear)+.03f),ear-.082f,.02f),.017f,.026f,.017f,5);
        }
        if(specs||shades)Trim(6,Ink,V(cx,gaze+.012f,Front(gaze)+r*(shades?.8f:.56f)),V(f.gap*.5f,.018f,.022f));

        float ny=chin+f.tall*.44f,nz=Front(ny),nx=X(ny);
        string blush=Blend(skin,"e2574c",.24f);
        switch(f.nose){
            case 0:Oval(6,blush,V(nx,ny,nz+.034f),.064f,.056f,.062f,7);break;        // potato
            case 1:                                                                  // wedge
                Band(new Row(V(nx,ny-.05f,nz+.052f),.046f,.056f,6),new Row(V(nx,ny+.115f,nz-.004f),.018f,.02f,6),skin,4);
                Band(new Row(V(nx,ny-.064f,nz+.03f),.02f,.02f,6),new Row(V(nx,ny-.05f,nz+.052f),.046f,.056f,6),shade,4);break;
            case 2:                                                                  // drooping hook
                Oval(6,skin,V(nx,ny+.03f,nz+.03f),.032f,.062f,.05f,6);
                Oval(6,blush,V(nx,ny-.022f,nz+.064f),.043f,.036f,.044f,6);break;
            default:Oval(6,blush,V(nx,ny+.012f,nz+.018f),.032f,.027f,.03f,6);break;  // button
        }
        float my=chin+f.tall*.225f,mz=Front(my),mw=At(w,my)*(f.mouth==2?1.2f:f.mouth==1?.86f:1.02f),mx=X(my);
        float bend=new[]{4,-5,0,7,-4,3,-6,0,5,-3,2,-7}[id];
        lip=my;
        Trim(6,"4a2030",V(mx,my,mz+.002f),V(mw,.036f,.022f),bend);
        lip=0;
        const string Enamel="f4ecd2";
        switch(f.mouth){
            case 0:for(int j=-1;j<=1;j++)Trim(6,Enamel,V(mx+j*mw*.21f,my+.009f,mz+.012f),V(mw*.17f,.022f,.014f),bend);break;
            case 1:for(int j=-1;j<=1;j+=2)Trim(6,Enamel,V(mx+j*.021f,my-.004f,mz+.016f),V(.037f,.046f+.006f*j,.018f),bend+j*3);break;
            case 2:for(int j=-2;j<=2;j+=2)Trim(6,Enamel,V(mx+j*mw*.17f,my+.004f,mz+.014f),V(mw*.12f,.034f,.016f),bend+j*2);break;
            default:Trim(6,Enamel,V(mx+mw*.2f,my+.003f,mz+.014f),V(.03f,.032f,.016f),bend);break;
        }
        // Lower lip juts out below the opening.
        Trim(6,shade,V(mx,my-.029f,mz+.007f),V(mw*.92f,.017f,.03f),bend);
        if(beard==1||beard==2||beard==4)for(int s=-1;s<=1;s+=2){
            Oval(6,hair,V(mx+s*.052f,my+.047f,mz+.022f),.066f,.026f,.028f,6);
            if(beard==1)Oval(6,hair,V(mx+s*.112f,my+.034f,mz+.006f),.034f,.02f,.022f,6);
        }
        if(beard==2||beard==4)for(int j=-3;j<=3;j++){
            float jx=At(w,chin+.05f)*.31f;
            Oval(6,hair,V(mx+j*jx,chin+.026f+Abs(j)*.024f,Front(chin+.06f)-Abs(j)*Abs(j)*.012f),jx*.82f,.062f+(beard==4&&Abs(j)<3?.05f:0),.046f,6);
        }
        if(beard==4){Band(new Row(V(mx,chin-.2f,Front(chin)*.7f),.02f,.018f,6),new Row(V(mx,chin+.03f,Front(chin)*.72f),.1f,.055f,6),hair,7);}
        if(beard==3)Oval(6,hair,V(mx,chin+.012f,Front(chin+.04f)-.01f),.05f,.05f,.036f,6);
        Hair(k,hair,chin,top,f,X(top));
    }
    // Upper lid (positive cover) or lower bag (negative) hugging an eyeball.
    void Lid(Vector3 p,float r,float cover,string col){
        bool upper=cover>0;
        float edge=Acos(1-2*Abs(cover));
        Row Slice(float a)=>new Row(p+Vector3.up*(upper?1:-1)*Cos(a)*r*1.06f,Max(.0005f,Sin(a)*r),Max(.0005f,Sin(a)*r*.86f),6);
        for(int i=0;i<3;i++){
            var a=Slice(Lerp(edge,0,i/3f));var b=Slice(Lerp(edge,0,(i+1)/3f));
            if(upper)Band(a,b,col,8);else Band(b,a,col,8);
        }
    }
    static string Shaded(string hex,float k){var c=C(hex);return ColorUtility.ToHtmlStringRGB(new Color(c.r*k,c.g*k*.97f,c.b*k*.95f)).ToLowerInvariant();}
    static string Blend(string a,string b,float t)=>ColorUtility.ToHtmlStringRGB(Color.Lerp(C(a),C(b),t)).ToLowerInvariant();
    void Hair(Look k,string hair,float chin,float top,Mug f,float cx){
        int style=k[Part.Hair],hat=k[Part.Hat];
        string cloth=Look.Cloths[k[Part.HatColor]];
        float w=f.crown,d=f.deep*.82f;
        Row R(float y,float rx,float rz,float x=0,float z=0)=>new Row(V(cx+x,top+y,.022f+z),rx,rz,6);
        void Back(float drop,float wide){
            // Hair hugs the back of the skull so faces stay readable from the front.
            for(int i=0;i<3;i++)
                Oval(6,hair,V(cx,top-.05f-drop*i,-.055f-.012f*i),Lerp(f.crown,f.brow,i*.5f)*wide,.12f,f.deep*.72f,8);
        }
        bool covered=hat!=0&&hat!=6;
        switch(style){
            case 0:break;
            case 1:Back(.09f,1.04f);if(!covered)Band(R(-.03f,w*1.04f,d*1.02f),R(.03f,w*.9f,d*.86f),hair,8);break;
            case 2:                                                 // greased side part
                Back(.09f,1.05f);
                if(!covered){
                    for(int j=-2;j<=2;j++)Oval(6,hair,V(cx+j*w*.42f,top+.012f+.012f*j,.03f),.082f,.052f,d*1.08f,7);
                    Oval(6,hair,V(cx+w*.7f,top+.03f,d*.8f),.075f,.045f,.06f,6);
                }break;
            case 3:                                                 // cloud of curls
                Back(.1f,1.1f);
                for(int j=0;j<9;j++){
                    float a=j*2*PI/9;
                    if(covered&&Cos(a)>.3f)continue;
                    Oval(6,hair,V(cx+w*1.06f*Sin(a),top-(covered?.06f:-.02f)+.02f*Sin(3*a),.01f+d*.94f*Cos(a)),.084f,.086f,.082f,6);
                }
                if(!covered)Oval(6,hair,V(cx,top+.085f,0),w*.98f,.095f,d*.95f,7);break;
            case 4:                                                 // tower bun with stray sides
                Back(.12f,1.08f);
                Oval(6,hair,V(cx,top-.005f,.0f),w*1.12f,.07f,d*1.12f,8);
                Oval(6,hair,V(cx,top+.115f,-.02f),.085f,.09f,.085f,7);
                Oval(6,hair,V(cx+.02f,top+.215f,-.026f),.052f,.05f,.052f,6);
                Trim(6,Gold,V(cx,top+.06f,-.015f),V(.13f,.02f,.13f));
                for(int s=-1;s<=1;s+=2)Oval(6,hair,V(cx+s*f.brow*1.02f,chin+f.tall*.62f,-.015f),.032f,.14f,.07f,6);break;
            case 5:                                                 // flat-top
                Back(.09f,1.05f);
                Band(R(-.03f,w*1.02f,d*1.02f),R(.05f,w*1.16f,d*1.14f),hair,8);
                Band(R(.05f,w*1.16f,d*1.14f),R(.19f,w*1.24f,d*1.2f),hair,8);
                Band(R(.19f,w*1.24f,d*1.2f),R(.2f,.002f,.002f),hair,8);break;
            case 6:                                                 // side tufts and three brave strands
                for(int s=-1;s<=1;s+=2)for(int j=0;j<3;j++)
                    Oval(6,hair,V(cx+s*(f.brow+.012f+.012f*j),chin+f.tall*(.58f+.1f*j),-.03f-.03f*j),.05f,.052f,.06f,6);
                if(!covered)for(int j=-1;j<=1;j++)Trim(6,hair,V(cx+j*.034f,top+.03f,.03f),V(.012f,.07f,.012f),j*-24);break;
            case 7:                                                 // long curtains
                Back(.15f,1.12f);
                for(int s=-1;s<=1;s+=2)for(int j=0;j<4;j++)
                    Oval(6,hair,V(cx+s*(f.brow+.014f),top-.1f-.13f*j,-.02f-.012f*j),.045f,.095f,.085f,6);
                Oval(6,hair,V(cx,chin+.02f,-.13f),f.brow*.9f,.17f,.06f,8);
                if(!covered)for(int s=-1;s<=1;s+=2)Oval(6,hair,V(cx+s*w*.5f,top+.004f,.02f),w*.66f,.052f,d*1.1f,7);break;
            case 8:                                                 // mohawk
                for(int j=0;j<6;j++){float a=-.5f+j*.42f;Oval(6,hair,V(cx,top-.05f+.13f*Cos(a-.35f),.13f-j*.066f),.03f,.115f-.006f*j,.05f,5);}break;
            case 9:                                                 // business in front
                Back(.12f,1.08f);
                Oval(6,hair,V(cx,chin+.04f,-.14f),f.cheek*.82f,.2f,.055f,8);
                if(!covered){Band(R(-.03f,w*1.06f,d*1.04f),R(.05f,w*.92f,d*.88f),hair,8);for(int j=-1;j<=1;j++)Trim(6,hair,V(cx+j*w*.5f,top-.004f,.022f+d*.98f),V(w*.42f,.05f,.03f),j*8);}break;
            default:                                                // bowl cut
                Band(R(-.13f,f.brow*1.09f,f.deep*1.05f),R(-.02f,w*1.2f,d*1.16f),hair,8);
                if(!covered){Band(R(-.02f,w*1.2f,d*1.16f),R(.06f,w*.7f,d*.7f),hair,8);Band(R(.06f,w*.7f,d*.7f),R(.075f,.002f,.002f),hair,8);}break;
        }
        switch(hat){
            case 1:case 7:                                          // cap, one size too small
                string cap=hat==7?"26304a":cloth;
                Band(R(-.045f,w*1.16f,d*1.16f),R(.045f,w*(hat==7?1.22f:1.1f),d*(hat==7?1.22f:1.1f)),cap,8);
                Band(R(.045f,w*(hat==7?1.22f:1.1f),d*(hat==7?1.22f:1.1f)),R(.115f,w*(hat==7?1.14f:.66f),d*(hat==7?1.14f:.7f)),cap,8);
                Band(R(.115f,w*(hat==7?1.14f:.66f),d*(hat==7?1.14f:.7f)),R(.124f,.002f,.002f),cap,8);
                Trim(6,hat==7?Ink:Shaded(cap,.8f),V(cx,top-.034f,.022f+d*1.5f),V(w*1.75f,.02f,d*(hat==7?.8f:1.15f)));
                Trim(6,hat==7?Gold:Cream,V(cx,top+.042f,.022f+d*1.12f),V(.075f,.05f,.014f),hat==7?45:0);
                Oval(6,Shaded(cap,.8f),V(cx,top+.126f,.022f),.02f,.014f,.02f,6);break;
            case 2:                                                 // rolled beanie balanced on the crown
                Band(R(-.07f,w*1.2f,d*1.22f),R(.0f,w*1.22f,d*1.24f),Shaded(cloth,.78f),8);
                Band(R(0,w*1.14f,d*1.15f),R(.1f,w*.86f,d*.88f),cloth,8);
                Band(R(.1f,w*.86f,d*.88f),R(.165f,w*.3f,d*.32f),cloth,8);
                Oval(6,Cream,V(cx+.012f,top+.19f,.02f),.042f,.042f,.042f,6);break;
            case 3:                                                 // bucket hat
                Band(R(-.12f,w*1.75f,d*1.72f),R(-.03f,w*1.16f,d*1.16f),Shaded(cloth,.84f),9);
                Band(R(-.03f,w*1.16f,d*1.16f),R(.12f,w*.94f,d*.94f),cloth,9);
                Band(R(.12f,w*.94f,d*.94f),R(.128f,.002f,.002f),cloth,9);break;
            case 4:                                                 // wide brim
                Band(R(-.05f,w*2.05f,d*2.0f),R(-.03f,w*1.12f,d*1.12f),cloth,10);
                Band(R(-.03f,w*1.12f,d*1.12f),R(-.052f,w*2.05f,d*2.0f),Shaded(cloth,.7f),10);
                Band(R(-.03f,w*1.12f,d*1.12f),R(.03f,w*1.1f,d*1.1f),Ink,9);
                Band(R(.03f,w*1.1f,d*1.1f),R(.16f,w*.82f,d*.7f),cloth,9);
                Band(R(.16f,w*.82f,d*.7f),R(.13f,.002f,.002f),Shaded(cloth,.8f),9);break;
            case 5:                                                 // hard hat
                Band(R(-.05f,w*1.42f,d*1.5f),R(-.03f,w*1.22f,d*1.24f),"d9a02c",10);
                Band(R(-.03f,w*1.22f,d*1.24f),R(.08f,w*1.06f,d*1.06f),"e5ae35",10);
                Band(R(.08f,w*1.06f,d*1.06f),R(.15f,w*.5f,d*.5f),"e5ae35",10);
                Band(R(.15f,w*.5f,d*.5f),R(.16f,.002f,.002f),"e5ae35",10);
                Trim(6,"c48c22",V(cx,top+.1f,.02f),V(.05f,.11f,d*1.9f));break;
            case 6:Band(R(-.09f,w*1.16f+.01f,d*1.2f+.012f),R(-.03f,w*1.1f+.01f,d*1.14f+.012f),cloth,8);break;
        }
        if(k[Part.Extra]==4){
            float ear=chin+f.tall*.47f;
            for(int s=-1;s<=1;s+=2)Oval(6,Ink,V(cx+s*(f.cheek+.045f),ear,.012f),.04f,.085f,.075f,7);
            for(int j=0;j<7;j++){float a=PI*(j+.5f)/7;Trim(6,Shaded(cloth,.9f),V(cx+Cos(a)*(f.cheek+.05f),Lerp(ear+.05f,top+.06f+(covered?.1f:.04f),Sin(a)),.01f),V(.1f,.03f,.05f),a*Rad2Deg+90);}
        }
    }
}
