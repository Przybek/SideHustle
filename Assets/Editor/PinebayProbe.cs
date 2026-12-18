using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

// Count real scene camera submissions in two extra views, without touching user cameras.
internal static class PinebayProbe
{
    static SceneView first,second;
    static PinebayEditor editor;
    static int phase,frame;
    static readonly int[] draws=new int[3];
    static double next;
    [MenuItem(PinebayLibrary.Menu+"Test 3D suspension")]
    static void Run()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode || first)return;
        PinebayEditor.Open();
        editor=EditorWindow.GetWindow<PinebayEditor>();
        first=New(110);second=New(460);
        editor.Focus();editor.Restore();
        phase=frame=0;System.Array.Clear(draws,0,draws.Length);
        RenderPipelineManager.beginCameraRendering+=Count;
        EditorApplication.update+=Tick;
        AssemblyReloadEvents.beforeAssemblyReload+=End;
        next=EditorApplication.timeSinceStartup+.4;
    }
    static SceneView New(float x)
    {
        var scene=ScriptableObject.CreateInstance<SceneView>();
        scene.titleContent=new GUIContent("Scene probe");
        scene.position=new Rect(x,180,320,280);
        scene.ShowUtility();
        return scene;
    }
    static void Count(ScriptableRenderContext ctx,Camera cam)
    {
        if(frame>0 && first && second && (cam==first.camera||cam==second.camera))draws[phase]++;
    }
    static void Tick()
    {
        if(!editor || !first || !second || EditorApplication.isPlayingOrWillChangePlaymode){ End();return; }
        if(EditorApplication.timeSinceStartup<next)return;
        next=EditorApplication.timeSinceStartup+.08;
        if(++frame>12){
            if(phase==2){
                Debug.Log($"Pinebay render QA • 2 Scene views x 12 repaints • before {draws[0]} • 2D {draws[1]} • restored {draws[2]}");
                End();return;
            }
            phase++;frame=0;
            if(phase==1){editor.Focus();editor.Suspend();}
            else editor.Restore();
        }
        first.Repaint();second.Repaint();
    }
    static void End()
    {
        AssemblyReloadEvents.beforeAssemblyReload-=End;
        EditorApplication.update-=Tick;
        RenderPipelineManager.beginCameraRendering-=Count;
        if(first)first.Close();
        if(second)second.Close();
        if(editor){editor.Focus();editor.Suspend();}
    }
}
