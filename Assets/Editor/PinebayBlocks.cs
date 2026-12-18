using UnityEngine;
using UnityEditor;
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using static PinebayLibrary;

// Compact, repeatable placement commands for MCP. Replaying a block keeps hand edits intact.
public static class PinebayBlocks
{
    [Serializable] class Block {public string id; public Row[] items;}
    [Serializable] class Row {public string name; public float x,y,z,yaw,scale;}
    [MenuItem(PinebayLibrary.Menu+"Apply selected block JSON")]
    static void Selected() => Apply(AssetDatabase.GetAssetPath(Selection.activeObject));
    public static void Apply(string path)
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode || !path.StartsWith("Assets/") || !path.EndsWith(".json") || path.Contains(".."))
            throw new ArgumentException("Select a Pinebay block JSON under Assets in Edit Mode.");
        var text=AssetDatabase.LoadAssetAtPath<TextAsset>(path);
        if(!text)throw new IOException(path);
        var block=JsonUtility.FromJson<Block>(text.text);
        if(string.IsNullOrWhiteSpace(block.id)||block.items==null||block.items.Length==0)throw new ArgumentException("Expected id and items.");
        var map=AssetDatabase.LoadAssetAtPath<PinebayLayout>(Layout);
        string prefix=block.id+"/";
        if(map.items.Any(i=>i.id.StartsWith(prefix,StringComparison.Ordinal))){
            Debug.Log("Pinebay • block exists, keeping hand edits / "+block.id);return;
        }
        var prefabs=AssetDatabase.FindAssets("t:Prefab",new[]{Root}).Select(g=>AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(g))).ToDictionary(t=>t.name);
        var copy=UnityEngine.Object.Instantiate(map);
        try{
            int n=0;
            foreach(var r in block.items){
                if(!prefabs.TryGetValue(r.name,out var go))throw new ArgumentException("Unknown prefab "+r.name);
                copy.items.Add(new PinebayLayout.Placement{id=prefix+(n++),position=new Vector3(r.x,r.y,r.z),yaw=r.yaw,scale=r.scale==0?1:r.scale,prefab=go});
            }
            var errors=PinebayQA.Validate(copy);
            if(errors.Count>0)throw new ArgumentException(errors[0]);
            PinebayEditor.Record(map,"add block "+block.id);
            map.items.AddRange(copy.items.Skip(map.items.Count));
            AssetDatabase.SaveAssetIfDirty(map);
            Debug.Log($"Pinebay • placed {n} objects / {block.id}");
        }finally{UnityEngine.Object.DestroyImmediate(copy);}
    }

    [MenuItem("GameObject/Pinebay/Make reusable prefab",false,30)]
    public static void Create()
    {
        GameObject go=Selection.activeGameObject;
        if(!go || EditorApplication.isPlayingOrWillChangePlaymode || !go.scene.IsValid() || EditorUtility.IsPersistent(go))
            throw new InvalidOperationException("Select a scene object in Edit Mode");
        const string folder="Assets/Pinebay/Custom";
        if(!AssetDatabase.IsValidFolder(folder))AssetDatabase.CreateFolder("Assets/Pinebay","Custom");
        string title=string.Join("_",go.name.Split(Path.GetInvalidFileNameChars()));
        string path=AssetDatabase.GenerateUniqueAssetPath(folder+"/"+title+".prefab");
        var copy=UnityEngine.Object.Instantiate(go);
        try{
            copy.name=title;
            copy.transform.SetPositionAndRotation(Vector3.zero,Quaternion.identity);
            if(!copy.GetComponentInChildren<Collider>()){
                var rs=copy.GetComponentsInChildren<Renderer>();
                if(rs.Length>0){
                    var b=rs[0].bounds;
                    foreach(var r in rs)b.Encapsulate(r.bounds);
                    Vector3 size=copy.transform.InverseTransformVector(b.size);
                    var box=copy.AddComponent<BoxCollider>();
                    box.center=copy.transform.InverseTransformPoint(b.center);
                    box.size=new Vector3(Mathf.Abs(size.x),Mathf.Abs(size.y),Mathf.Abs(size.z));
                }
            }
            var prefab=PrefabUtility.SaveAsPrefabAsset(copy,path);
            if(!prefab)throw new IOException(path);
            EditorGUIUtility.PingObject(prefab);
        }finally{UnityEngine.Object.DestroyImmediate(copy);}
    }
}
