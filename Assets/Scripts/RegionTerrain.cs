using UnityEngine;
using System.Collections.Generic;
using static Scenery;
using static UnityEngine.Mathf;
using Random=UnityEngine.Random;

public partial class Scenery {
    readonly HashSet<Collider> landscapes=new HashSet<Collider>();
    public bool Land(Collider c)=>landscapes.Contains(c);
    void TerrainPatch(int x0,int z0){
        const int n=20,side=n+1;
        var tri=new List<int>(n*n*6);
        for(int z=0;z<n;z++)for(int x=0;x<n;x++){
            float a=Region.West+4*(x0+x),b=Region.South+4*(z0+z);
            if(Region.Core(a+2,b+2))continue;
            int k=x+z*side;
            tri.Add(k);tri.Add(k+side);tri.Add(k+1);
            tri.Add(k+1);tri.Add(k+side);tri.Add(k+side+1);
        }
        if(tri.Count==0)return;
        var points=new Vector3[side*side];
        var uv=new Vector2[points.Length];var colours=new Color32[points.Length];
        for(int z=0;z<=n;z++)for(int x=0;x<=n;x++){
            int k=x+z*side;
            float a=Region.West+4*(x0+x),b=Region.South+4*(z0+z);
            points[k]=V(a,Region.Node(x0+x,z0+z),b);
            uv[k]=new Vector2(7,0);
            float variation=PerlinNoise((a+501)/34,(b+721)/34);
            bool urban=(a>550&&a<889&&b> -265&&b<425)||(a> -328&&a<409&&b>=340&&b<551);
            var baseColor=urban?C("aeaba2"):Color.Lerp(C("638553"),C("a4b765"),variation);
            if(Abs(a-Region.Channel(b))<37)baseColor=C("96816b");
            colours[k]=baseColor;
        }
        var ground=Group("Terrain "+x0+" / "+z0,Vector3.zero).gameObject;
        var mesh=new Mesh{name=ground.name,vertices=points,colors32=colours,uv=uv,triangles=tri.ToArray()};
        mesh.RecalculateNormals();
        ground.AddComponent<MeshFilter>().sharedMesh=mesh;
        ground.AddComponent<MeshRenderer>().sharedMaterial=townMat;
        var hull=ground.AddComponent<MeshCollider>();hull.sharedMesh=mesh;
        landscapes.Add(hull);
    }
    void RegionalTree(float x,float z,float size,bool fir){
        float y=Region.Ground(x,z);
        var trunk=V(x,y-.22f,z);
        m.Ring(trunk,3.8f*size,.29f*size,.15f*size,"765141",6);
        m.Solid(trunk+Vector3.up*1.72f*size,V(.48f,3.42f,.48f)*size);
        string col=fir?Choose("357252","34664d","255746","42805c"):Choose("779638","77a743","629546","c78037");
        if(fir){
            m.Ring(trunk+Vector3.up*size*1.42f,4.7f*size,2.1f*size,.23f*size,col,8);
            m.Ring(trunk+Vector3.up*size*3.4f,4.5f*size,1.52f*size,.028f,col,7);
        }else{
            m.Ring(trunk+Vector3.up*size*2.35f,1.58f*size,.73f*size,2.37f*size,col,7);
            m.Ring(trunk+Vector3.up*size*3.93f,2.79f*size,2.37f*size,.38f*size,col,7);
        }
    }
    void Woodlot(int x,int z){
        m.Begin(Group("Grove "+x+" / "+z,Vector3.zero),townMat);
        for(int j=0;j<67;j++){
            float a=x+Random.Range(0,79),b=z+Random.Range(0,79);
            if(Region.Core(a,b)||a<420&&b< -196&&b>=-340||
                a<412&&b>=335&&b<=554||a>=545&&a<895&&b>=-271&&b<428||
                a>=244&&a<321&&b>=-130&&b<0||
                Abs(a-280)<8&&Abs(b-96)<8||Abs(a-360)<9&&Abs(b+160)<9)continue;
            if(!Region.OpenGround(a,b,3.25f))continue;
            bool woods=b< -190||a>940||b>561;
            if(!woods&&j%2!=0)continue;
            if(j%6==0){
                float size=Random.Range(.64f,1.8f);
                m.Ring(V(a,Region.Ground(a,b)-.21f,b),size*.87f,size,.42f*size,"817864",7);
                m.Solid(V(a,Region.Ground(a,b)+size*.26f,b),V(size*1.26f,size*.56f,size*1.26f));
            }else{
                float size=Random.Range(.69f,woods?2.16f:1.29f);
                if(woods&&j%9==1){
                    Model(j%2==0?"Pine_2":"Pine_4",Region.OnLand(V(a,0,b))-Vector3.up*.12f,Repeat(81*j,360),size*.87f,null,false);
                    m.Solid(V(a,Region.Ground(a,b)+1.58f,b),V(.63f*size,3.8f,.63f*size));
                }else RegionalTree(a,b,size,woods&&j%4!=0);
                if(j%3==1){
                    for(int t=0;t<3;t++){
                        float px=a+1.1f+.5f*t,pz=b+Sin(t*2);
                        m.Ring(V(px,Region.Ground(px,pz)-.14f,pz),.53f+.16f*t,.69f,.33f,t==2?"668e40":"517643",6);
                    }
                }
            }
        }
        m.Finish();
    }
    void NewBlock(Region.Block b){
        float x=b.x,z=b.z;
        var patch=Group("Block "+x+" / "+z,Vector3.zero);
        m.Begin(patch,townMat);
        bool park=b.kind==3;
        m.Block(x,-.11f,z,b.w,.44f,b.d,park?"92af64":"c6b5a0",park?0:3,true);
        for(int side=-1;side<=1;side+=2){
            float edge=z+side*b.d*.5f;
            m.Block(x,.115f,edge-1.21f*side,b.w,.018f,2.42f,curb,3);
            m.Block(x,.125f,edge-.09f*side,b.w,.035f,.18f,ivory);
            // Mark a crossing on the eastern end of each block, once per street.
            if(side>0||edge< -246||edge>355&&edge<365){
                for(int stripe=-5;stripe<=5;stripe++)
                    m.Block(x+26,.015f,edge+side*(8+stripe*1.14f),3.12f,.018f,.48f,"eee7d3");
            }
        }
        if(park){
            m.Block(x,.115f,z,b.w,.018f,4.6f,curb,3);
            m.Block(x,.115f,z,4.6f,.023f,b.d,curb,3);
            for(int j=-1;j<=1;j+=2)for(int k=-1;k<=1;k+=2){
                for(int n=0;n<3;n++)RegionalTree(x+j*Random.Range(8,b.w*.41f),z+k*Random.Range(7,b.d*.38f),Random.Range(.83f,1.51f),false);
                m.Block(x+j*7,.55f,z+k*3,3,.14f,.6f,wood,0,true);
                m.Block(x+j*7,.85f,z+k*3.28f,3,.62f,.13f,wood);
            }
        }else{
            for(int i=-1;i<=1;i+=2){
                float a=x+i*(b.w*.236f+Random.Range(-2.2f,2.2f));
                if(b.kind==0){
                    Highrise(a,z+Random.Range(-3.2f,2.8f),Random.Range(17f,23f),b.d*Random.Range(.51f,.72f),b.h*Random.Range(.73f,1.32f));
                }else{
                    for(int j=-1;j<=1;j+=2)
                        Facade(a,z+j*(b.d*.5f-Random.Range(4.5f,6f)),j,Random.Range(20,27),
                            b.kind==1?Random.Range(3,6):Random.Range(2,4),.1f,Random.Range(10,15));
                }
            }
            KerbParking(b);
            // Small street furniture sits back from the kerb on the two sidewalks.
            for(int i=-1;i<=1;i+=2){
                Lamp(x+i*(b.w*.5f-2),z+i*(b.d*.5f-2),-i);
                RegionalTree(x,z-i*(b.d*.5f-3.78f),.84f,false);
            }
        }
        m.Finish();
    }
    void HillsideHome(Region.Home h){
        var at=Region.OnLand(V(h.x,0,h.z));
        var parcel=Group("Oak plot "+h.style,at,h.yaw);
        float size=.79f+h.style*.052f;
        parcel.localScale=Vector3.one*size;
        m.Begin(parcel,townMat);
        m.Block(0,-.55f,0,12.18f,1.37f,10.18f,"73645c",1,true);
        House(0,0,1,true);
        FrontGarden(parcel,h);
        if(h.style==1||h.style==3){
            m.Block(-3.4f,4.67f,3,2.04f,1.64f,2.83f,ivory);
            m.Panel(-3.4f,4.85f,4.45f,1.6f,.96f,1,glass,2);
            m.Block(-3.4f,5.51f,3.12f,2.29f,.19f,3.08f,iron);
        }
        m.Finish();
        // Keep the entire front walk on the actual grade, even for an angled driveway.
        Vector3 start=parcel.TransformPoint(V(0,0,6.8f)),end=V(h.px,0,h.pz);
        Vector3 across=Vector3.Cross(Vector3.up,end-start).normalized*1.25f;
        m.Begin(Group("Driveway",Vector3.zero),townMat);
        for(int j=0;j<8;j++){
            var a=Vector3.Lerp(start,end,j/12f);
            var b=Vector3.Lerp(start,end,(j+1)/12f);
            Vector3 Raise(Vector3 p)=>Region.OnLand(p)+Vector3.up*.053f;
            m.Face(Raise(a-across),Raise(b-across),Raise(b+across),Raise(a+across),curb,3);
        }
        m.Finish();
    }

    void BridgeDeck(int z){
        float edge=z==0||z==192?9:7;
        m.Begin(Group("Channel bridge "+z,Vector3.zero),townMat);
        m.Block(480,-.32f,z,112,.68f,2*edge,"555461",4,true);
        for(int x=425;x<536;x+=6)m.Block(x,.028f,z,3,.012f,.15f,"ffc566");
        for(int j=-1;j<=1;j+=2){
            float side=z+j*(edge-.29f);
            m.Block(480,.22f,side,112,.44f,.53f,limestone,0,true);
            m.Block(480,.88f,side,112,.15f,.16f,iron);
            for(int x=425;x<=535;x+=5)m.Block(x,.62f,side,.135f,.72f,.135f,iron);
            string steelwork=z==0||z==416?"b04737":"397278";
            for(int x=450;x<=510;x+=60){
                m.Block(x,5.3f,side,1.08f,16.3f,1.18f,steelwork,1,true);
                m.Block(x,13.61f,side,1.29f,.42f,1.32f,ivory);
                m.Block(x,14,side,.22f,.39f,.21f,red,5);
                m.Block(x,11.86f,z,1.09f,.95f,edge*2,steelwork);
            }
            float Cable(float x)=>4+8.8f*Pow((x-480)/30,2);
            for(int x=450;x<510;x+=3){
                m.Rod(V(x,Cable(x),side),V(x+3,Cable(x+3),side),.103f,steelwork);
                m.Rod(V(x,.9f,side),V(x,Cable(x),side),.041f,steelwork);
            }
        }
        m.Finish();
    }
    void Embankments(){
        for(int j=-1;j<=1;j+=2){
            m.Begin(Group("River embankment "+j,Vector3.zero),townMat);
            for(int z=-620;z<660;z+=4){
                float f=z+2;
                bool gate=false;
                foreach(int cross in Region.Crossings)if(Abs(f-cross)<(cross==0||cross==192?9:7))gate=true;
                if(gate)continue;
                var a=V(Region.Channel(z)+j*39,0,z);
                var b=V(Region.Channel(z+4)+j*39,0,z+4);
                m.Rod(a+Vector3.up*.71f,b+Vector3.up*.71f,.083f,iron);
                m.Rod(a+Vector3.up*.28f,b+Vector3.up*.28f,.097f,steel);
                m.Block(a.x,.42f,a.z,.17f,1.06f,.19f,iron);
                m.Solid((a+b)*.5f+Vector3.up*.48f,V(.26f+Abs(a.x-b.x),1.04f,4.02f));
            }
            m.Finish();
        }
    }
    void ExpandBorough(){
        var saved=Random.state;
        Random.InitState(92143);
        for(int i=0;i<Region.NX-1;i+=20)for(int j=0;j<Region.NZ-1;j+=20){
            TerrainPatch(i,j);
            Woodlot(-420+i*4,-620+j*4);
        }
        foreach(var b in Region.Data.plots)NewBlock(b);
        foreach(var h in Region.Data.homes)HillsideHome(h);
        foreach(int z in Region.Crossings)BridgeDeck(z);
        Embankments();
        DistantHills();
        var limits=Group("Outer guardrails",Vector3.zero);
        m.Begin(limits,townMat);
        for(int side=-1;side<=1;side+=2){
            void Edge(Vector3 p,Vector3 q){
                float h=Max(p.y,q.y)+.94f;
                m.Rod(p+Vector3.up*.89f,q+Vector3.up*.89f,.13f,steel);
                m.Block(p.x,p.y+.41f,p.z,.23f,1.12f,.23f,iron);
                var box=V(Abs(p.x-q.x)+.22f,h+4,Abs(p.z-q.z)+.22f);
                m.Solid((p+q)*.5f+Vector3.up*((h-4-p.y-q.y)*.5f),box);
            }
            for(int x=-420;x<1180;x+=8){
                float z=20+639*side;
                Edge(Region.OnLand(V(x,0,z)),Region.OnLand(V(x+8,0,z)));
            }
            for(int z=-620;z<660;z+=8){
                float x=380+799*side;
                Edge(Region.OnLand(V(x,0,z)),Region.OnLand(V(x,0,z+8)));
            }
        }
        m.Finish();Random.state=saved;
    }
}
