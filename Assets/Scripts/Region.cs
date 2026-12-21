using UnityEngine;
using System;
using static Scenery;
using static UnityEngine.Mathf;

// All distances are metres, north is +Z. This is the same grid that the
// printed contour plan uses. The original city keeps its authored datum.
public static class Region {
    [Serializable] public class Route {public float w;public Point[] points;}
    [Serializable] public class Point {public float x,z;public Vector3 At=>V(x,Ground(x,z),z);}
    [Serializable] public class Block {public float x,z,w,d,h;public int kind;}
    [Serializable] public class Home {public float x,z,px,pz,yaw;public int style;}
    [Serializable] public class Layout {public Route[] roads;public Block[] plots;public Home[] homes;}
    public const float West=-420,East=1180,South=-620,North=660;
    public const int Width=1600,Depth=1280,Step=4,NX=401,NZ=321;
    public static readonly int[] Crossings={-256,0,192,416};
    public static Layout Data{get;private set;}
    public static Texture2D Surface{get;private set;}
    static float[] elevations;
    public static void Load(){
        if(Surface)return;
        Data=JsonUtility.FromJson<Layout>(Resources.Load<TextAsset>("PinebayRegion").text);
        var raw=Resources.Load<TextAsset>("PinebayHeights").bytes;
        if(raw.Length!=NX*NZ*4)throw new FormatException("Pinebay height grid");
        elevations=new float[NX*NZ];
        Buffer.BlockCopy(raw,0,elevations,0,raw.Length);
        Surface=new Texture2D(2,2,TextureFormat.RGBA32,true,true);
        if(!Surface.LoadImage(Resources.Load<TextAsset>("PinebaySurface").bytes))
            throw new FormatException("Pinebay road surface");
        Surface.wrapMode=TextureWrapMode.Clamp;
        Surface.anisoLevel=4;
        Shader.SetGlobalTexture("_PinebayRoad",Surface);
    }
    public static float Channel(float z)=>480+10*Sin(z/100)+5*Sin(z/53);
    public static bool Bridge(float x,float z){
        if(x<424||x>536)return false;
        foreach(int n in Crossings)if(Abs(z-n)<=(n==0||n==192?9:7))return true;
        return false;
    }
    public static bool Void(float x,float z)=>Abs(x-Channel(z))<35&&!Bridge(x,z);
    public static bool Inside(Vector3 v,float border=1)=>v.x>=West+border&&v.x<=East-border&&v.z>=South+border&&v.z<=North-border;
    public static bool Core(float x,float z)=>x<=244&&z>=-196&&z<=340;
    public static bool Retired(float x,float z)=>!Core(x,z)&&!(x<317&&x>=244&&z<0&&z> -128);
    public static float Node(int ix,int iz)=>elevations[ix+iz*NX];
    public static float Ground(float x,float z){
        if(Core(x,z)||elevations==null||Bridge(x,z))return 0;
        float u=Clamp((x-West)/Step,0,NX-1),v=Clamp((z-South)/Step,0,NZ-1);
        int i=Min((int)u,NX-2),j=Min((int)v,NZ-2);
        u-=i;v-=j;
        // Interpolate on the same triangle the PhysX wheels hit.
        return u+v<=1?Node(i,j)*(1-u-v)+Node(i+1,j)*u+Node(i,j+1)*v:
            Node(i+1,j+1)*(u+v-1)+Node(i,j+1)*(1-u)+Node(i+1,j)*(1-v);
    }
    public static Vector3 OnLand(Vector3 p){p.y=Ground(p.x,p.z);return p;}
    public static bool RoadAt(float x,float z){
        if(Core(x,z))return x>=-406&&(Abs(x-Mathf.Round(x/80)*80)<6&&(z<=326||x>=-320)||Abs(z-Mathf.Round(z/64)*64)<6);
        return Surface.GetPixelBilinear((x-West)/Width,(z-South)/Depth).r>.35f;
    }
    public static bool OpenGround(float x,float z,float clearance){
        if(!Inside(V(x,0,z),3)||Abs(x-Channel(z))<41||Core(x,z))return false;
        for(int i=-1;i<=1;i++)for(int j=-1;j<=1;j++){
            var colour=Surface.GetPixelBilinear((x+clearance*i-West)/Width,(z+clearance*j-South)/Depth);
            if(colour.r>.1f||colour.b>.1f)return false;
        }
        foreach(var h in Data.homes)if(Abs(x-h.x)<10&&Abs(z-h.z)<10)return false;
        return true;
    }
    public static Vector3 LayoutPoint(PinebayLayout.Placement p){
        var at=p.position;
        if(p.id.StartsWith("base-")&&at.z< -196&&at.x> -406)at.y=Ground(at.x,at.z);
        return at;
    }
    public static bool Keep(PinebayLayout.Placement p){
        Vector3 at=p.position;
        if(!p.id.StartsWith("base-")||!Retired(at.x,at.z))return true;
        if(at.z< -196&&at.x> -406)return OpenGround(at.x,at.z,2.1f);
        return at.x< -406;
    }
}
