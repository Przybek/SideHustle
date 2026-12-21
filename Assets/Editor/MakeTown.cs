using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEditor.Build.Reporting;
using System.IO;

public static class MakeTown
{
    [MenuItem("Side Hustle/Prepare scene")]
    public static void Prepare()
    {
        const string pipe="Assets/Harbor.asset";
        var config=AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(pipe);
        if(!config){
            var renderer=ScriptableObject.CreateInstance<UniversalRendererData>();
            AssetDatabase.CreateAsset(renderer,"Assets/Forward.asset");
            config=UniversalRenderPipelineAsset.Create(renderer);
            AssetDatabase.CreateAsset(config,pipe);
        }
        config.shadowDistance=68;
        config.mainLightShadowmapResolution=2048;
        config.msaaSampleCount=4;
        GraphicsSettings.defaultRenderPipeline=config;
        for(int i=0;i<QualitySettings.names.Length;i++){
            QualitySettings.SetQualityLevel(i,false);
            QualitySettings.renderPipeline=config;
        }
        PlayerSettings.companyName="Harbor Arcade";
        PlayerSettings.productName="Side Hustle";
        PlayerSettings.bundleVersion="0.7.2";
        PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
        PlayerSettings.defaultScreenWidth=1280;
        PlayerSettings.defaultScreenHeight=720;
        PlayerSettings.resizableWindow=true;
        PlayerSettings.runInBackground=true;
        PlayerSettings.enableFrameTimingStats=true;
        PlayerSettings.colorSpace=ColorSpace.Linear;
        PlayerSettings.SplashScreen.show=false;
        const string scenePath="Assets/Pinebay.unity";
        foreach(string name in new[]{"Gear","CoastMenu","AppArt"}){
            var texture=AssetImporter.GetAtPath("Assets/Resources/"+name+".png") as TextureImporter;
            if(texture!=null && texture.npotScale!=TextureImporterNPOTScale.None){
                texture.npotScale=TextureImporterNPOTScale.None;texture.mipmapEnabled=false;
                texture.textureCompression=TextureImporterCompression.Uncompressed;
                texture.SaveAndReimport();
            }
        }
        if(!File.Exists(scenePath)){
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
            try{
                var game=new GameObject("Side Hustle • Pinebay").AddComponent<Harbor>();
                UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(game.gameObject,scene);
                game.surface=Shader.Find("Universal Render Pipeline/Lit");
                game.lettering=Shader.Find("GUI/Text Shader");
                if(!game.surface || !game.lettering)throw new System.Exception("Missing world shaders");
                if(!EditorSceneManager.SaveScene(scene,scenePath))throw new IOException(scenePath);
            }finally{EditorSceneManager.CloseScene(scene,true);}
        }
        if(EditorBuildSettings.scenes.Length==0)
            EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(scenePath,true)};
        AssetDatabase.SaveAssets();
    }

    [MenuItem("Side Hustle/Build Windows")]
    public static void Build(){
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new System.InvalidOperationException("Exit Play Mode before building.");
        var loaded=UnityEngine.SceneManagement.SceneManager.GetSceneByPath("Assets/Pinebay.unity");
        if(loaded.IsValid() && loaded.isDirty)throw new System.InvalidOperationException("Save Pinebay.unity before building.");
        Prepare();
        string dir=Path.GetFullPath("../SideHustle-0.7.2-Windows");
        Directory.CreateDirectory(dir);
        var report=BuildPipeline.BuildPlayer(new[]{"Assets/Pinebay.unity"},dir+"/Side Hustle.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
        if(report.summary.result!=BuildResult.Succeeded)throw new System.Exception(report.summary.result.ToString());
        // Ship every license notice next to the executable (OFL fonts, CC0 credits).
        foreach(var name in new[]{"PLAY.txt","JOBS.txt"})
            if(File.Exists(name))File.Copy(name,Path.Combine(dir,name),true);
        string legal=Path.Combine(dir,"Licenses");
        Directory.CreateDirectory(legal);
        foreach(var name in new[]{"Lato-OFL.txt","Barlow-OFL.txt","Rubik-OFL.txt","CREDITS.txt","LIFE-CREDITS.txt","MOTION-CREDITS.txt","THIRD_PARTY_LICENSES.md"})
            if(File.Exists(name))File.Copy(name,Path.Combine(legal,name),true);
    }
}
