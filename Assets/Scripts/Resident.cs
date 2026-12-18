using System.Collections.Generic;
using System.IO;
using UnityEngine;
using static Scenery;
using static UnityEngine.Mathf;

// Non-root-motion UAL tracks. Blend local rotations before hierarchy evaluation
// so a shoulder turn always carries the forearm, hand and prop with it.
public enum Motion { Idle,Talk,Walk,Formal,Jog,Run,Sit,SitTalk,Dance,Fix,Pick,Reach,Jump,Fold,Phone,Carry,Nod,No }
public sealed class Resident : MonoBehaviour{
    struct Key{
        public Vector3 pos;
        public Quaternion rot;
        public Key(BinaryReader r){
            pos=V(-r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
            rot=new Quaternion(r.ReadSingle(),-r.ReadSingle(),-r.ReadSingle(),r.ReadSingle()).normalized;
        }
    }
    static string[] names;
    static Key[] bind;
    static int[] parents;
    static Key[][] clips;
    static Matrix4x4[] inverse;
    static readonly Dictionary<string,Mesh> clothes=new();
    static void Load(){
        using var r=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("Residents").bytes));
        int n=r.ReadInt32(),m=r.ReadInt32();
        names=new string[n];parents=new int[n];bind=new Key[n];inverse=new Matrix4x4[n];
        for(int j=0;j<n;j++){
            names[j]=r.ReadString();parents[j]=r.ReadInt32();bind[j]=new Key(r);
            var local=Matrix4x4.TRS(bind[j].pos,bind[j].rot,Vector3.one);
            inverse[j]=local.inverse*(parents[j]<0?Matrix4x4.identity:inverse[parents[j]]);
        }
        clips=new Key[m][];
        for(int i=0;i<m;i++){
            string label=r.ReadString();
            var frames=clips[i]=new Key[n*r.ReadInt32()];
            for(int j=0;j<frames.Length;j++)frames[j]=new Key(r);
            Debug.Log("Motion: "+label);
        }
    }
    Transform[] rig;
    SkinnedMeshRenderer body;
    Key[] from;
    public Motion action{get;private set;}
    public float rate=1;
    public float phase;
    public float remoteUntil;
    public Transform parcel,phone;
    float blend=1,beat,lookAt;
    public Transform Joint(int i)=>rig[i];
    public void Dress(Material cloth,int style,string color,int seed){
        if(clips==null)Load();
        rig=new Transform[bind.Length];from=new Key[bind.Length];
        for(int i=0;i<rig.Length;i++){
            var bone=rig[i]=new GameObject(names[i]).transform;
            bone.SetParent(parents[i]<0?transform:rig[parents[i]],false);
            bone.SetLocalPositionAndRotation(bind[i].pos,bind[i].rot);
        }
        var key=style+"/"+color;
        if(!clothes.TryGetValue(key,out var mesh))clothes[key]=mesh=new Wardrobe().Cut(style,color,inverse);
        body=gameObject.AddComponent<SkinnedMeshRenderer>();
        body.sharedMesh=mesh;body.sharedMaterial=cloth;body.bones=rig;body.rootBone=rig[0];
        body.localBounds=new Bounds(Vector3.up,Vector3.one*2.9f);
        body.quality=SkinQuality.Bone2;
        beat=seed*.72181f;
        phase=Repeat(beat,2.4f);
        Sample(0);
    }
    public void Play(Motion next,float speed=1,bool immediate=false){
        rate=speed;
        if(next==action&&!immediate)return;
        for(int i=0;i<rig.Length;i++){
            from[i].pos=rig[i].localPosition;from[i].rot=rig[i].localRotation;
        }
        phase=immediate?Repeat(beat,2):0;
        blend=immediate?1:0;action=next;
        if(immediate)Sample(0);
    }
    public void Look(float angle){lookAt=Clamp(angle,-34,34);}
    public void Sample(float dt){
        var data=clips[(int)action];int n=rig.Length;
        phase+=dt*rate;
        blend=Min(1,blend+dt*4.75f);
        float tick=Repeat(phase*30,data.Length/n-1);
        int start=FloorToInt(tick)*n;
        float frac=tick-Floor(tick),cross=SmoothStep(0,1,blend);
        for(int i=0;i<n;i++){
            var a=data[start+i];var b=data[start+n+i];
            var p=Vector3.LerpUnclamped(a.pos,b.pos,frac);
            var q=Quaternion.SlerpUnclamped(a.rot,b.rot,frac);
            if(i==6)q*=Quaternion.Euler(0,lookAt,0);
            if(cross<1){p=Vector3.LerpUnclamped(from[i].pos,p,cross);q=Quaternion.SlerpUnclamped(from[i].rot,q,cross);}
            rig[i].SetLocalPositionAndRotation(p,q);
        }
        bool talking=action==Motion.Talk||action==Motion.SitTalk||action==Motion.Phone;
        body.SetBlendShapeWeight(0,100*Clamp01(1-Abs(Repeat(Time.time+beat,3.8f)-.15f)*13));
        body.SetBlendShapeWeight(1,talking?Max(0,Sin(phase*21+beat)*70+Cos(phase*9)*30):0);
        if(parcel){
            bool carry=action==Motion.Carry;
            if(parcel.gameObject.activeSelf!=carry)parcel.gameObject.SetActive(carry);
            if(carry){
                var l=rig[10].TransformPoint(Vector3.up*.085f);var r=rig[14].TransformPoint(Vector3.up*.085f);
                parcel.SetPositionAndRotation((l+r)*.5f+transform.forward*.035f+transform.up*.05f,Quaternion.LookRotation(Vector3.Cross(r-l,transform.up),transform.up));
            }
        }
        if(phone){
            bool calling=action==Motion.Phone;
            if(phone.gameObject.activeSelf!=calling)phone.gameObject.SetActive(calling);
            if(calling){
                var ear=rig[6].TransformPoint(V(.192f,.14f,.041f));
                phone.SetPositionAndRotation(Vector3.Lerp(ear,rig[14].TransformPoint(Vector3.up*.108f),.34f),transform.rotation*Quaternion.Euler(-22,-9,-8));
            }
        }
    }
    void LateUpdate(){
        if(remoteUntil>0&&Time.time>remoteUntil){remoteUntil=0;Play(Motion.Idle);}
        Sample(Time.deltaTime);
    }
}
