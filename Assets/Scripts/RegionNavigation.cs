using UnityEngine;
using System.Collections.Generic;
using static Scenery;
using static UnityEngine.Mathf;

// Cache a road-only distance field to the current destination. Both maps use
// exactly the same samples as the tyre contact test, including curved lanes.
public static class RegionNavigation {
    const int w=Region.NX,h=Region.NZ;
    static readonly byte[] road=new byte[w*h];
    static readonly int[] parent=new int[w*h];
    static readonly int[] queue=new int[w*h];
    static readonly int[] directions={1,-1,w,-w,w+1,w-1,-w+1,-w-1};
    static readonly List<Vector3> polyline=new List<Vector3>();
    static int goal=-1,origin=-1;
    public static readonly Vector3 Centre=V(380,0,20);
    public const float Scale=.434f;
    static Vector3 Point(int i)=>V(Region.West+4*(i%w),0,Region.South+4*(i/w));

    public static void Build(){
        Region.Load();
        for(int z=1;z<h-1;z++)for(int x=1;x<w-1;x++){
            var p=Point(x+z*w);
            if(!Region.Void(p.x,p.z)&&Region.RoadAt(p.x,p.z))road[x+z*w]=1;
        }
    }

    static int Closest(Vector3 v,bool reachable){
        int best=-1;
        float distance=float.PositiveInfinity;
        int x=RoundToInt((v.x-Region.West)*.25f),z=RoundToInt((v.z-Region.South)*.25f);
        for(int r=0;r<=60;r++){
            for(int j=-r;j<=r;j++)for(int i=-r;i<=r;i++){
                if(Abs(i)!=r&&Abs(j)!=r||x+i<1||x+i>=w-1||z+j<1||z+j>=h-1)continue;
                int k=x+i+(z+j)*w;
                if(road[k]==0||reachable&&parent[k]<0)continue;
                var p=Point(k);
                float dd=(p.x-v.x)*(p.x-v.x)+(p.z-v.z)*(p.z-v.z);
                if(dd<distance){distance=dd;best=k;}
            }
            if(distance<(4*r+2)*(4*r+2))break;
        }
        return best;
    }

    public static List<Vector3> Path(Vector3 from,Vector3 to){
        int last=Closest(to,false);
        if(last<0)return null;
        if(last!=goal){
            goal=last;origin=-1;
            System.Array.Fill(parent,-1);
            int count=1;
            parent[goal]=goal;queue[0]=goal;
            for(int i=0;i<count;i++){
                int k=queue[i];
                foreach(int dir in directions){
                    int j=k+dir;
                    if(road[j]==0||parent[j]>=0)continue;
                    parent[j]=k;queue[count++]=j;
                }
            }
        }
        int first=Closest(from,true);
        if(first<0)return null;
        if(first==origin)return polyline;
        polyline.Clear();
        origin=first;
        for(int k=first;k!=goal;k=parent[k]){
            if(k==first||parent[k]-k!=parent[parent[k]]-parent[k])polyline.Add(Point(k));
        }
        polyline.Add(Point(goal));
        return polyline;
    }

    public static Color Paper(int x,int z,Color roadInk,Color trunk,Color sea,Color[] land){
        if(x<Region.West||Region.Void(x,z))return sea;
        if(x>Region.East||z<Region.South||z>Region.North)return land[1]*.86f;
        if(Region.Bridge(x,z))return trunk;
        var mask=Region.Surface.GetPixelBilinear((x-Region.West)/Region.Width,(z-Region.South)/Region.Depth);
        if(mask.r>.4f)return Abs(z)<7||Abs(z-192)<7||Abs(z-416)<7||Abs(x-720)<7?trunk:roadInk;
        if(mask.b>.3f)return land[2];
        bool urban=x>=550&&x<=890&&z>=-261&&z<422||x>=-329&&x<=410&&z>340&&z<550;
        if(urban)return (x+400)%80<14||(z+640)%64<14?land[2]*.94f:land[2];
        return land[1]*(1-.029f*Floor(Region.Ground(x,z)/6));
    }
}
