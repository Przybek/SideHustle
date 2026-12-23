using System.Collections.Generic;
using UnityEngine;

// The graphics card draws every copy of a model from one original (GPU Resident Drawer, switched on in Harbor.asset).
// That pays for ferns, trees, lamps and other things that come by the dozen. Terrain and whole city blocks exist once.
// They stay on the ordinary path, which draws near things first and skips what they hide.
public partial class Scenery {
    public int sharedModels,singleModels;
    public void ShareRepeats(int least){
        // Unity's own opt-out component is internal, so it is found by name. Without it everything is shared, which still draws correctly.
        var alone=System.Type.GetType("UnityEngine.Rendering.DisallowGPUDrivenRendering, Unity.RenderPipelines.GPUDriven.Runtime");
        if(alone==null){Debug.LogWarning("Shared drawing: no opt-out in this Unity version, everything is shared");return;}
        var filters=root.GetComponentsInChildren<MeshFilter>(true);
        var count=new Dictionary<Mesh,int>();
        foreach(var f in filters)if(f.sharedMesh){count.TryGetValue(f.sharedMesh,out int n);count[f.sharedMesh]=n+1;}
        foreach(var f in filters){
            if(!f.sharedMesh)continue;
            if(count[f.sharedMesh]>=least){sharedModels++;continue;}
            singleModels++;f.gameObject.AddComponent(alone);
        }
    }
}
