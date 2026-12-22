using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static UnityEngine.Mathf;

// PEOPLE owner. A photo booth far below the street: the character creator, shop pictures and
// contact portraits all use the same resident, camera and light.
public partial class Scenery {
    Camera booth;Resident sitter;Transform plinth;
    RenderTexture snapshot;bool unused=true;
    readonly Dictionary<string,Texture2D> portraits=new();
    readonly List<string> wanted=new();
    static readonly Vector3 boothAt=V(60,-300,0);
    void OpenBooth(){
        if(booth)return;
        booth=new GameObject("Booth").AddComponent<Camera>();
        booth.enabled=false;booth.clearFlags=CameraClearFlags.SolidColor;booth.nearClipPlane=.05f;booth.farClipPlane=30;booth.fieldOfView=24;
        booth.transform.SetParent(root,false);
        sitter=Cast(boothAt,180,Look.Crew(0));sitter.name="Sitter";
        plinth=Group("Plinth",boothAt+V(0,-.09f,0));
        Cone(plinth,Vector3.zero,.62f,.09f,"f3e6c8",28,1);Cone(plinth,V(0,-.05f,0),.7f,.07f,"d9a441",28,1);
    }
    // Studio light for one picture, then the town gets its own weather back.
    void Lit(System.Action shoot){
        var keep=(sun.transform.rotation,sun.color,sun.intensity,sun.shadowStrength,RenderSettings.fog,RenderSettings.ambientSkyColor,RenderSettings.ambientEquatorColor,RenderSettings.ambientGroundColor,Shader.GetGlobalFloat("_CityDay"));
        sun.transform.rotation=Quaternion.Euler(34,-28,0);sun.color=C("fff3dc");sun.intensity=1.5f;sun.shadowStrength=.5f;RenderSettings.fog=false;
        RenderSettings.ambientSkyColor=C("9fb0c4");RenderSettings.ambientEquatorColor=C("948f8a");RenderSettings.ambientGroundColor=C("7d6f64");
        Shader.SetGlobalFloat("_CityDay",1);
        try{shoot();}
        finally{
            (sun.transform.rotation,sun.color,sun.intensity,sun.shadowStrength,RenderSettings.fog,RenderSettings.ambientSkyColor,RenderSettings.ambientEquatorColor,RenderSettings.ambientGroundColor,_)=keep;
            Shader.SetGlobalFloat("_CityDay",keep.Item9);
        }
    }
    // The person on the plinth. Zoom 0 is head to toe, 1 is the face.
    public void Pose(RenderTexture rt,Look look,float yaw,Motion motion,float dt,float zoom,string backdrop){
        OpenBooth();
        booth.gameObject.SetActive(true);sitter.gameObject.SetActive(true);plinth.gameObject.SetActive(true);
        sitter.enabled=false;
        sitter.Wear(look);
        sitter.transform.SetPositionAndRotation(boothAt,Quaternion.Euler(0,180+yaw,0));
        sitter.Play(motion);sitter.Sample(dt);
        float s=look.Scale;
        var aim=boothAt+Vector3.up*Lerp(1.13f*s,1.86f*s,zoom);
        booth.transform.position=aim+V(0,Lerp(.35f,.1f,zoom),-Lerp(6.7f*s,3.2f*s,zoom));booth.transform.LookAt(aim);
        booth.backgroundColor=C(backdrop);booth.targetTexture=rt;
        // The very first picture of a new booth comes out empty.
        Lit(()=>{booth.Render();if(unused){unused=false;sitter.gameObject.SetActive(false);sitter.gameObject.SetActive(true);plinth.gameObject.SetActive(false);plinth.gameObject.SetActive(true);booth.Render();}});
        booth.targetTexture=null;booth.gameObject.SetActive(false);sitter.gameObject.SetActive(false);plinth.gameObject.SetActive(false);
    }
    // Shop pictures are asked for by name, faces by appearance code. Null until the next frame.
    static readonly Dictionary<string,(string code,float zoom,float yaw)> samples=new(){
        ["hair"]=("1312802000780210",1,-24),["top"]=("2363110200884010",.35f,-20),["legs"]=("2351300000071021",0,28),["hat"]=("1331420034510210",1,22),["extra"]=("1302312000b20012",.62f,-18)};
    public Texture2D Portrait(string key){
        if(key==null)return null;
        if(portraits.TryGetValue(key,out var t))return t;
        if((samples.ContainsKey(key)||key.Length==16)&&!wanted.Contains(key))wanted.Add(key);
        return null;
    }
    public void Develop(int count=1){
        while(wanted.Count>0&&count-->0){
            string key=wanted[0];wanted.RemoveAt(0);
            var (code,zoom,yaw)=samples.TryGetValue(key,out var s)?s:(key,1,-14);
            if(!snapshot)snapshot=new RenderTexture(144,144,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB){antiAliasing=4};
            var look=Look.Parse(code);
            Pose(snapshot,look,yaw,Motion.Idle,.5f,zoom,"f3e6c8");
            var old=RenderTexture.active;RenderTexture.active=snapshot;
            var shot=new Texture2D(144,144,TextureFormat.RGB24,false){name=key,wrapMode=TextureWrapMode.Clamp};
            shot.ReadPixels(new Rect(0,0,144,144),0,0);shot.Apply(false,true);RenderTexture.active=old;
            portraits[key]=shot;
        }
    }
}
