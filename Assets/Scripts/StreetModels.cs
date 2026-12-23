using System.Collections.Generic;
using System.IO;
using UnityEngine;
using static UnityEngine.Mathf;

// Only the selected, credited OBJ geometry is present in the player.
// Read each model once and reuse the mesh, texture and materials across blocks.
public partial class Scenery {
    readonly Dictionary<string,(Mesh mesh,Material[] mats)> streetModels=new Dictionary<string,(Mesh,Material[])>();
    void LoadStreetModels(string name="Streets"){ReadBank(name,townMat,streetModels,true);if(name=="Streets")OpenShowroom();}
    public static void ReadBank(string name, Material townMat, Dictionary<string,(Mesh mesh,Material[] mats)> streetModels, bool discardCPU){
        var bank=Resources.Load<TextAsset>(name);
        var mats=new Dictionary<string,Material>{{"",townMat}};
        using var r=new BinaryReader(new MemoryStream(bank.bytes));
        int count=r.ReadInt32();
        for(int i=0;i<count;i++){
            string key=r.ReadString();
            int len=r.ReadInt32(),parts=r.ReadInt32();
            bool vehicle=System.Array.IndexOf(parked,key)>=0;
            var mesh=new Mesh{name=key};
            var vertices=new Vector3[len];var normals=new Vector3[len];
            var tex=new Vector2[len];var colors=new Color32[len];
            Vector3 Vec()=>V(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
            for(int j=0;j<len;j++){
                vertices[j]=Vec();normals[j]=Vec();
                tex[j]=new Vector2(r.ReadSingle(),r.ReadSingle());
                if(vehicle&&tex[j].x==2)tex[j].x=12; // car windows never light up like a flat
                colors[j]=new Color32(r.ReadByte(),r.ReadByte(),r.ReadByte(),r.ReadByte());
            }
            mesh.vertices=vertices;mesh.normals=normals;mesh.colors32=colors;mesh.uv=tex;
            mesh.subMeshCount=parts;
            var materials=new Material[parts];
            for(int j=0;j<parts;j++){
                string texture=r.ReadString();
                if(!mats.TryGetValue(texture,out var mat)){
                    mat=new Material(Resources.Load<Shader>("Canopy"));
                    mat.SetTexture("_BaseMap",Resources.Load<Texture2D>(texture));
                    mats.Add(texture,mat);
                }
                materials[j]=mat;
                int[] ix=new int[r.ReadInt32()];
                for(int k=0;k<ix.Length;k++)ix[k]=r.ReadUInt16();
                mesh.SetTriangles(ix,j);
            }
            if(key.Contains("Story"))Porch(key,vertices,mesh);
            mesh.RecalculateBounds();if(discardCPU)mesh.UploadMeshData(!StreetMesh.keep);
            streetModels.Add(key,(mesh,materials));
        }
        Debug.Log("Pinebay street models loaded: "+count);
    }
    // Townhouse fronts come with stoops, columns and railings. Their lowest metres become a real collider.
    static readonly Dictionary<string,Mesh> porches=new();
    static void Porch(string key,Vector3[] v,Mesh mesh){
        if(porches.TryGetValue(key,out var old)&&old)return;
        float low=float.MaxValue;foreach(var p in v)low=Min(low,p.y);
        var ix=new List<int>();
        for(int s=0;s<mesh.subMeshCount;s++){var t=mesh.GetTriangles(s);for(int i=0;i+2<t.Length;i+=3)if(Min(v[t[i]].y,Min(v[t[i+1]].y,v[t[i+2]].y))<low+.78f){ix.Add(t[i]);ix.Add(t[i+1]);ix.Add(t[i+2]);}}
        var used=new Dictionary<int,int>();var points=new List<Vector3>();
        for(int i=0;i<ix.Count;i++){if(!used.TryGetValue(ix[i],out int n)){used[ix[i]]=n=points.Count;points.Add(v[ix[i]]);}ix[i]=n;}
        var porch=new Mesh{name=key+" porch"};porch.SetVertices(points);porch.SetTriangles(ix,0);porches[key]=porch;
    }
    Transform Model(string key,Vector3 p,float yaw,float scale,Transform parent=null,bool centered=true){
        var model=streetModels[key];
        var b=model.mesh.bounds;
        var t=Group(key,p,yaw,parent);
        t.localScale=Vector3.one*scale;
        if(centered)t.localPosition-=t.localRotation*V(b.center.x,b.min.y,b.center.z)*scale;
        t.gameObject.AddComponent<MeshFilter>().sharedMesh=model.mesh;
        t.gameObject.AddComponent<MeshRenderer>().sharedMaterials=model.mats;
        return t;
    }
    void Townhouse(float x,float z,int s,string key,float width){
        var b=streetModels[key].mesh.bounds;
        float scale=Min(width/b.size.x,3.54f),depth=b.size.z*scale;
        var at=V(x,.11f,z-s*depth*.5f);
        if(Authored(key,at,s>0?0:180,scale))return;
        Model(key,at,s>0?0:180,scale);
        float h=b.size.y*scale;
        m.Solid(at+V(0,h*.46f,-s*.2f),V(b.size.x*scale*.94f,h*.92f,depth-.55f));
    }
    static readonly string[] parked={"NormalCar1","NormalCar2","Taxi","SUV","Taxi","SportsCar","Cop","SportsCar2"};
    static readonly string[] groceries={"Bread","Apple_Green","Orange","Soda","Donut1","Burger","Bottle1","Pizza"};
    void Merchandise(Transform parent,Vector3 at,int index){
        var key=groceries[index%groceries.Length];
        var dim=streetModels[key].mesh.bounds.size;
        Model(key,at,15*(index%5-2),Min(.48f/Max(dim.x,dim.z),.49f/dim.y),parent);
    }
}