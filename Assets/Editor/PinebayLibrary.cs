using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

[InitializeOnLoad]
public static class PinebayLibrary
{
    internal const string Menu = "Side Hustle/Pinebay/";
    internal const string Root = "Assets/Pinebay/Prefabs";
    internal const string Layout = "Assets/Resources/PinebayLayout.asset";
    internal const string Context = "Assets/Editor/PinebayContext.json";
    const string Shared = "Assets/Pinebay/Shared";
    const string Capture = "Pinebay.FirstCapture";
    [Serializable] internal class Survey { public List<Rect> walls = new List<Rect>(); }
    static PinebayLibrary() { EditorApplication.playModeStateChanged += CaptureMode; }

    internal static string Category(string key)
    {
        if (key.Contains("Story_")) return "Buildings";
        if (new[]{"NormalCar1","NormalCar2","Taxi","SUV","Cop","SportsCar","SportsCar2","caminhao"}.Contains(key)) return "Vehicles";
        if (key.StartsWith("CommonTree") || key.StartsWith("Pine_") || key.StartsWith("Rock_") ||
            key.StartsWith("Bush_") || key.StartsWith("Fern_")) return "Nature";
        if (new[]{"Boat","canoa","barco_pesca","boia_rio","garca"}.Contains(key)) return "Harbor";
        if (key.StartsWith("Trashcan") || new[]{"ponto_onibus","bicicletario","bicicleta","banco_praca","vaso_planta","bebedouro","orelhao","lixeira_seletiva"}.Contains(key)) return "Street";
        if (key.StartsWith("Houseplant") || key.StartsWith("Light_") || key.StartsWith("Chair") || key.StartsWith("Table_") ||
            key.StartsWith("Couch") || key.StartsWith("chair_") || key.StartsWith("table_")) return "Interior";
        return "Market";
    }
    static bool Tree(string key) => key.StartsWith("CommonTree") || key.StartsWith("Pine_");
    static float Factor(string key, Vector3 b)
    {
        if (key.Contains("Story_")) {
            float width=key.Contains("4Story_Wide")?23.1f:key.Contains("4Story")?12.5f:key.Contains("Gable")||key.Contains("Wide")?13f:8.65f;
            return Mathf.Min(width/b.x,3.54f);
        }
        switch(key) {
            case "ponto_onibus":return 3.13f;
            case "bicicletario":return 2.85f;
            case "lixeira_seletiva":return 2.54f;
            case "orelhao":return 2.42f;
            case "banco_praca":return 2.64f;
            case "vaso_planta":return 2.15f;
            case "caminhao":return 4.35f;
            case "canoa":return 4;
            case "barco_pesca":return 8;
            case "boia_rio":return 3.25f;
            case "garca":return 1.52f;
            case "Boat":return .86f;
            case "Trashcan_Cylindric":return .91f;
            case "Trashcan_Green":return .62f;
            case "Couch_Medium1":return .59f;
            case "Table_RoundSmall":return .64f;
            case "Chair_1":return .84f;
            case "Rock_Medium_1":return .39f;
            case "Fern_1":return .23f;
            case "Bush_Common_Flowers":return .75f;
            case "bicicleta":return 1.8f/Mathf.Max(b.x,b.z);
        }
        if (Category(key)=="Vehicles") return Mathf.Min(4.79f/b.z,2.13f/b.x);
        if (Tree(key)) return .92f;
        if (key.StartsWith("crate_")) return .364f;
        if (key.StartsWith("table_")) return .77f;
        if (key.StartsWith("chair_")) return .87f/b.y;
        return (Category(key)=="Market"?.31f:1.04f)/Mathf.Max(b.x,b.y,b.z);
    }
    static void Folder(string path)
    {
        if(AssetDatabase.IsValidFolder(path)) return;
        string parent=path.Substring(0,path.LastIndexOf('/'));
        Folder(parent);
        AssetDatabase.CreateFolder(parent,Path.GetFileName(path));
    }
    static T Share<T>(T obj,string path) where T:Object
    {
        var existing=AssetDatabase.LoadAssetAtPath<T>(path);
        if(existing) return existing;
        if(File.Exists(path)) throw new IOException("Asset path occupied " + path);
        AssetDatabase.CreateAsset(obj,path);
        return obj;
    }
    [MenuItem(Menu+"Generate missing prefabs")]
    public static void Generate()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Exit Play Mode first");
        Folder(Root); Folder(Shared);
        var bank=new Dictionary<string,(Mesh mesh, Material[] mats)>();
        var flat=new Material(Resources.Load<Shader>("Borough"));
        var active=SceneManager.GetActiveScene();
        var staging=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
        int made=0;
        try{
            SceneManager.SetActiveScene(staging);
            foreach(string set in new[]{"Streets","StreetLife"}) Scenery.ReadBank(set,flat,bank,false);
            foreach(var pair in bank) {
                var key=pair.Key;
                string group=Category(key),folder=Root+"/"+group;
                Folder(folder);
                string path=folder+"/"+key+".prefab";
                if(File.Exists(path)) continue; // never replace local prefab edits
                var mesh=Share(pair.Value.mesh,Shared+"/"+key+".asset");
                Material Map(Material m) {
                    var tex=m==flat?null:m.GetTexture("_BaseMap");
                    if(m!=flat && !tex) throw new Exception("Missing texture for "+key);
                    return Share(m, Shared+"/"+(tex?tex.name:"Borough")+".mat");
                }
                var root=new GameObject(key);
                try{
                    var model=new GameObject("Model").transform;
                    model.SetParent(root.transform,false);
                    var b=mesh.bounds;
                    float f=Factor(key,b.size);
                    model.localScale=Vector3.one*f;
                    if(!Tree(key))model.localPosition=-new Vector3(b.center.x,b.min.y,b.center.z)*f;
                    model.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
                    model.gameObject.AddComponent<MeshRenderer>().sharedMaterials=pair.Value.mats.Select(Map).ToArray();
                    var box=root.AddComponent<BoxCollider>();
                    Vector3 size=b.size*f;
                    if(Tree(key))size=new Vector3(.66f,3.2f,.66f);
                    if(group=="Buildings"){size.x*=.94f;size.z=Mathf.Max(.1f,size.z-.55f);size.y*=.92f;}
                    if(group=="Vehicles")size.x*=.978f;
                    box.size=size;
                    box.center=Vector3.up*size.y*.5f;
                    if(!PrefabUtility.SaveAsPrefabAsset(root,path))throw new IOException(path);
                    made++;
                }finally{Object.DestroyImmediate(root);}
            }
            Debug.Log($"Pinebay library • {made} created, {bank.Count-made} reused");
        }finally{
            SceneManager.SetActiveScene(active);
            EditorSceneManager.CloseScene(staging,true);
            var temp=bank.Values.SelectMany(p=>p.mats.Cast<Object>().Append(p.mesh)).Append(flat).Distinct().ToList();
            foreach(var obj in temp) if(obj && !EditorUtility.IsPersistent(obj))Object.DestroyImmediate(obj);
        }
    }

    [MenuItem(Menu+"Capture initial street layout")]
    public static void BeginCapture()
    {
        if(File.Exists(Layout)) { Debug.Log("Pinebay • using saved layout. Capture skipped.");return; }
        if(EditorApplication.isPlayingOrWillChangePlaymode || SceneManager.GetActiveScene().path!="Assets/Pinebay.unity" || SceneManager.GetActiveScene().isDirty)
            throw new InvalidOperationException("Open a saved Pinebay scene outside Play Mode first");
        Generate();
        SessionState.SetBool(Capture,true);
        EditorApplication.EnterPlaymode();
    }
    static void CaptureMode(PlayModeStateChange mode)
    {
        if(!SessionState.GetBool(Capture,false)) return;
        if(mode==PlayModeStateChange.EnteredEditMode)SessionState.EraseBool(Capture);
        if(mode!=PlayModeStateChange.EnteredPlayMode)return;
        SessionState.EraseBool(Capture);
        try{
            if(File.Exists(Layout))return;
            var prefs=AssetDatabase.FindAssets("t:Prefab",new[]{Root}).Select(g=>AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(g))).ToDictionary(t=>t.name);
            var map=ScriptableObject.CreateInstance<PinebayLayout>();
            var world=new Scenery(Shader.Find("Universal Render Pipeline/Lit"));
            world.capture=(key,p,yaw,f)=>{
                var go=prefs[key];
                map.items.Add(new PinebayLayout.Placement{
                    id="base-"+map.items.Count, prefab=go, position=p, yaw=yaw,
                    scale=f/go.transform.Find("Model").localScale.x
                });
            };
            world.Create();
            Physics.SyncTransforms();
            var survey=new Survey();
            foreach(var box in world.root.GetComponentsInChildren<BoxCollider>()){
                if(!box.enabled || box.isTrigger)continue;
                var b=box.bounds;
                if(b.max.y<.34f || b.min.y>2.25f || b.size.x>150 || b.size.z>150)continue;
                survey.walls.Add(new Rect(b.min.x,b.min.z,b.size.x,b.size.z));
            }
            if(map.items.Count<100 || survey.walls.Count<100)throw new Exception("Incomplete survey");
            File.WriteAllText(Context,JsonUtility.ToJson(survey));
            AssetDatabase.CreateAsset(map,Layout);
            AssetDatabase.SaveAssetIfDirty(map);
            AssetDatabase.ImportAsset(Context);
            Debug.Log($"Pinebay capture • {map.items.Count} editable, {survey.walls.Count} static footprints");
        }finally{EditorApplication.ExitPlaymode();}
    }
}
