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
        PlayerSettings.bundleVersion="0.4.0";
        PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
        PlayerSettings.defaultScreenWidth=1280;
        PlayerSettings.defaultScreenHeight=720;
        PlayerSettings.resizableWindow=true;
        PlayerSettings.runInBackground=true;
        PlayerSettings.colorSpace=ColorSpace.Linear;
        PlayerSettings.SplashScreen.show=false;
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        RenderSettings.fog=true;RenderSettings.fogMode=FogMode.Linear;
        foreach(string name in new[]{"Gear","CoastMenu","AppArt"}){
            var texture=AssetImporter.GetAtPath("Assets/Resources/"+name+".png") as TextureImporter;
            if(texture!=null && texture.npotScale!=TextureImporterNPOTScale.None){
                texture.npotScale=TextureImporterNPOTScale.None;texture.mipmapEnabled=false;
                texture.textureCompression=TextureImporterCompression.Uncompressed;
                texture.SaveAndReimport();
            }
        }
        var game=new GameObject("Side Hustle • Pinebay").AddComponent<Harbor>();
        game.surface=Shader.Find("Universal Render Pipeline/Lit");
        game.lettering=Shader.Find("GUI/Text Shader");
        if(!game.surface || !game.lettering)throw new System.Exception("Missing world shaders");
        EditorSceneManager.SaveScene(scene,"Assets/Pinebay.unity");
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/Pinebay.unity",true)};
        AssetDatabase.SaveAssets();
    }

    [MenuItem("Side Hustle/Build Windows")]
    public static void Build(){
        Prepare();
        string dir=Path.GetFullPath("../SideHustle-0.4-Windows");
        Directory.CreateDirectory(dir);
        var report=BuildPipeline.BuildPlayer(new[]{"Assets/Pinebay.unity"},dir+"/Side Hustle.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
        if(report.summary.result!=BuildResult.Succeeded)throw new System.Exception(report.summary.result.ToString());
    }
}