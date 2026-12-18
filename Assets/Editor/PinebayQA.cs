using UnityEngine;
using UnityEditor;
using System;
using System.Linq;
using System.Collections.Generic;
using static PinebayLibrary;
using static PinebayEditor;
using Object=UnityEngine.Object;

public static class PinebayQA
{
    internal static List<string> Validate(PinebayLayout map)
    {
        var issues=new List<string>();
        var prefabs=new HashSet<GameObject>();
        var ids=new HashSet<string>();
        var positions=new HashSet<(GameObject,Vector3)>();
        var protectedPoints=TownState.Desks.Select(d=>d-Vector3.forward*3.1f)
            .Concat(new[]{TownState.Spawn,TownState.Pawn,new Vector3(24,0,-12)}).ToArray();
        foreach(var path in AssetDatabase.FindAssets("t:Prefab",new[]{Root}))
            prefabs.Add(AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(path)));
        foreach(var p in map.items){
            if(string.IsNullOrEmpty(p.id)||!ids.Add(p.id))issues.Add("Duplicate or blank id "+p.id);
            if(!p.prefab){issues.Add("Missing prefab "+p.id);continue;}
            if(!positions.Add((p.prefab,p.position)))issues.Add("Duplicate placement "+p.id);
            if(!float.IsFinite(p.position.sqrMagnitude+p.scale+p.yaw)||p.scale<=0)issues.Add("Invalid transform "+p.id);
            prefabs.Add(p.prefab);
            var col=p.prefab.GetComponent<BoxCollider>();
            if(!col)continue;
            var size=Vector3.Scale(col.size,p.prefab.transform.localScale)*p.scale;
            foreach(var point in protectedPoints){
                var local=Quaternion.Euler(0,-p.yaw,0)*(point-p.position)-Vector3.Scale(col.center,p.prefab.transform.localScale)*p.scale;
                if(Mathf.Abs(local.x)<Mathf.Abs(size.x)*.5f+.45f&&Mathf.Abs(local.z)<Mathf.Abs(size.z)*.5f+.45f
                   &&local.y+.02f<size.y*.5f&&local.y+1.75f> -size.y*.5f)
                    issues.Add($"Blocked access {p.id} {p.prefab.name} near {point}");
            }
        }
        foreach(var go in prefabs){
            if(!go){issues.Add("Missing prefab in library");continue;}
            foreach(var t in go.GetComponentsInChildren<Transform>(true))
                if(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)>0)issues.Add("Missing component "+go.name);
            var renderers=go.GetComponentsInChildren<Renderer>(true);
            if(renderers.Length==0)issues.Add("Missing renderer "+go.name);
            foreach(var r in renderers){
                if(r.sharedMaterials.Length==0 || r.sharedMaterials.Any(m=>!m||!m.shader||!m.shader.isSupported))issues.Add("Missing material "+go.name);
                var mesh=r.GetComponent<MeshFilter>();
                if(mesh && (!mesh.sharedMesh || mesh.sharedMesh.subMeshCount>r.sharedMaterials.Length))issues.Add("Invalid mesh "+go.name);
            }
            var boxes=go.GetComponentsInChildren<Collider>(true);
            if(!boxes.Any(c=>c.enabled))issues.Add("No active collider "+go.name);
            foreach(var b in boxes.OfType<BoxCollider>())
                if(b.size.x<=0||b.size.y<=0||b.size.z<=0)issues.Add("Invalid collider "+go.name);
        }
        return issues;
    }
    [MenuItem(PinebayLibrary.Menu+"Validate layout")]
    public static void Check()
    {
        var map=AssetDatabase.LoadAssetAtPath<PinebayLayout>(Layout);
        var issues=Validate(map);
        foreach(var issue in issues.Take(20))Debug.LogWarning(issue);
        if(issues.Count>0)throw new Exception("Pinebay validation issues "+issues.Count);
        Debug.Log($"Pinebay QA • valid layout with {map.items.Count} objects");
    }
    [MenuItem(PinebayLibrary.Menu+"Test editing on scratch copy")]
    public static void Scratch()
    {
        var before=AssetDatabase.LoadAssetAtPath<PinebayLayout>(Layout);
        int n=before.items.Count;
        var test=Object.Instantiate(before);
        try{
            GameObject Prefab(string category,string name)=>AssetDatabase.LoadAssetAtPath<GameObject>($"{Root}/{category}/{name}.prefab");
            var car=Prefab("Vehicles","Taxi");
            var house=Prefab("Buildings","2Story_Balcony_Mat");
            Vector3 a=new Vector3(15,.11f,-16);
            Place(test,house,new Vector3(60,.11f,-32));
            Place(test,car,a);
            Place(test,car,a+Vector3.right*4);
            Undo.IncrementCurrentGroup();
            Record(test,"move scratch");
            test.items[n+1].position=a+Vector3.forward;
            Undo.IncrementCurrentGroup();
            Undo.PerformUndo();
            if(test.items.Count!=n+3||test.items[n+1].position!=a)throw new Exception("Move undo failed");
            Undo.PerformRedo();
            if(test.items[n+1].position!=a+Vector3.forward)throw new Exception("Move redo failed");
            test.items[n].position=TownState.Pawn;
            test.items[n+1].id=test.items[n].id;
            test.items[n+2].prefab=null;
            var issues=Validate(test);
            if(!issues.Any(x=>x.StartsWith("Duplicate or"))||!issues.Any(x=>x.StartsWith("Missing prefab"))||!issues.Any(x=>x.StartsWith("Blocked access")))
                throw new Exception("Invalid placements were not detected");
            if(before.items.Count!=n)throw new Exception("Source map modified");
            Debug.Log("Pinebay QA • house, two vehicles, move, undo, redo, duplicate id, blocked entrance and missing asset passed");
        }finally{Undo.ClearUndo(test);Object.DestroyImmediate(test);}
    }
}