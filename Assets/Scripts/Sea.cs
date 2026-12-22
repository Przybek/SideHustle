using UnityEngine;
using static UnityEngine.Mathf;

// Water you can see moving. The sheet follows the camera in steps of one cell, so its waves stay put in the world.
public partial class Scenery {
    Transform sheet;const float Cell=2.6f;
    void Water(){
        // Even cells around the viewer, then ever wider ones out to the horizon.
        var line=new System.Collections.Generic.List<float>();
        for(int i=0;i<=36;i++)line.Add(i*Cell);
        for(float gap=Cell*1.6f;line[line.Count-1]<1500;gap*=1.5f)line.Add(line[line.Count-1]+gap);
        int half=line.Count-1,n=half*2+1;
        float At(int i)=>i<half?-line[half-i]:line[i-half];
        var v=new Vector3[n*n];var tri=new int[(n-1)*(n-1)*6];
        for(int z=0;z<n;z++)for(int x=0;x<n;x++)v[z*n+x]=new Vector3(At(x),0,At(z));
        int k=0;
        for(int z=0;z<n-1;z++)for(int x=0;x<n-1;x++){
            int a=z*n+x,b=a+1,c=a+n,d=c+1;
            // Alternate the diagonal, otherwise every facet leans the same way.
            if((x+z)%2==0){tri[k++]=a;tri[k++]=c;tri[k++]=d;tri[k++]=a;tri[k++]=d;tri[k++]=b;}
            else{tri[k++]=a;tri[k++]=c;tri[k++]=b;tri[k++]=b;tri[k++]=c;tri[k++]=d;}
        }
        var mesh=new Mesh{name="Tide",indexFormat=UnityEngine.Rendering.IndexFormat.UInt32,vertices=v,triangles=tri,bounds=new Bounds(Vector3.zero,new Vector3(3200,4,3200))};
        sheet=Group("Water",new Vector3(0,-1.29f,0));
        sheet.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
        var r=sheet.gameObject.AddComponent<MeshRenderer>();
        r.sharedMaterial=new Material(Resources.Load<Shader>("Tide"));r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
    }
    public void Drift(Vector3 eye){
        if(sheet)sheet.position=new Vector3(Round(eye.x/Cell/2)*Cell*2,-1.29f,Round(eye.z/Cell/2)*Cell*2);
    }
}
