using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using static Scenery;

// --only=draws. The same places drawn with and without shared copies, in the same run, so a busy PC slows both alike.
public partial class Harbor{
    // How many copies of a model make sharing worth it. --least=n tries another number.
    static int ShareLeast=>int.TryParse(System.Environment.GetCommandLineArgs().FirstOrDefault(a=>a.StartsWith("--least="))?.Substring(8),out int n)?n:8;
    IEnumerator DrawChecks(){
        var pipe=(UniversalRenderPipelineAsset)GraphicsSettings.currentRenderPipeline;
        Must(pipe.gpuResidentDrawerMode==GPUResidentDrawerMode.InstancedDrawing&&pipe.IsGPUResidentDrawerSupportedBySRP(out _,out _),"draws / copies share one model in the shipped settings");
        var all=FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None).Where(r=>r.enabled&&r.GetComponent<MeshFilter>()&&r.GetComponent<MeshFilter>().sharedMesh).ToArray();
        var kinds=all.GroupBy(r=>(r.GetComponent<MeshFilter>().sharedMesh,r.sharedMaterial)).ToArray();
        Must(city.sharedModels>1000&&(ShareLeast<2||city.singleModels>100),"draws / one-off models are left out of the sharing");
        Debug.Log($"DRAWS shared from {ShareLeast} copies up: {city.sharedModels} models, {city.singleModels} on their own");
        Debug.Log($"DRAWS {all.Length} models placed, {kinds.Length} different, {kinds.Count(k=>k.Count()>1)} of those used more than once by {kinds.Where(k=>k.Count()>1).Sum(k=>k.Count())} models");
        foreach(var k in kinds.OrderByDescending(k=>k.Count()).Take(12))Debug.Log($"DRAWS most used: {k.Count()} x {k.Key.sharedMesh.name} / {(k.Key.sharedMaterial?k.Key.sharedMaterial.name:"none")}");
        var views=new (string name,Vector3 at,float yaw,float pitch,float hour)[]{
            ("avenue",V(4,0,-4),67,-8,16.78f),("downtown",V(81,0,86),18,-8,12),("park",V(-183,0,222),10,0,10),("lane",V(292,.1f,-30),170,0,10),("night",V(4,0,-4),67,-4,22.5f)};
        string dir=Path.GetFullPath(Path.Combine(Application.dataPath,"../../Playtest11"));Directory.CreateDirectory(dir);
        int cap=Application.targetFrameRate;Application.targetFrameRate=-1;
        using var draws=ProfilerRecorder.StartNew(ProfilerCategory.Render,"Draw Calls Count");
        using var batches=ProfilerRecorder.StartNew(ProfilerCategory.Render,"Batches Count");
        using var casters=ProfilerRecorder.StartNew(ProfilerCategory.Render,"Shadow Casters Count");
        // The quickest fifth of the frames: what it costs when nothing else on the PC gets in the way.
        float Mid(List<float> l){l.Sort();return l.Count>0?l[l.Count/5]:0;}
        var sum=new float[2];var card=new float[2];var dark=new float[2];
        foreach(var view in views){
            Teleport(view.at);yaw=view.yaw;pitch=view.pitch;state.hour=view.hour;LightWorld();Look();Aim();notice="";city.Crowd(pos,Time.time);
            var shots=new Color32[2][];
            var cost=new[]{new List<float>(),new List<float>()};var main=new[]{new List<float>(),new List<float>()};var render=new[]{new List<float>(),new List<float>()};var gpu=new[]{new List<float>(),new List<float>()};
            var bare=new[]{new List<float>(),new List<float>()};var calls=new long[2];var thrown=new long[2];var groups=new long[2];
            Time.timeScale=0;                                  // leaves and people hold still for the pictures
            for(int round=0;round<8;round++){
                int on=round%4==0||round%4==3?0:1;              // off, on, on, off: slow drift hits both the same
                pipe.gpuResidentDrawerMode=on==1?GPUResidentDrawerMode.InstancedDrawing:GPUResidentDrawerMode.Disabled;
                for(int i=0;i<15;i++)yield return null;
                var sample=new FrameTiming[1];
                for(int i=0;i<45;i++){
                    FrameTimingManager.CaptureFrameTimings();yield return null;
                    cost[on].Add(1000*Time.unscaledDeltaTime);
                    if(FrameTimingManager.GetLatestTimings(1,sample)>0){main[on].Add((float)sample[0].cpuMainThreadFrameTime);render[on].Add((float)sample[0].cpuRenderThreadFrameTime);gpu[on].Add((float)sample[0].gpuFrameTime);if(sample[0].gpuFrameTime<=0)gpu[on].RemoveAt(gpu[on].Count-1);}
                }
                calls[on]=draws.LastValue;groups[on]=batches.LastValue;thrown[on]=casters.LastValue;
                // The same again without the sun's shadows. The difference is what the shadows cost.
                city.sun.shadows=LightShadows.None;for(int i=0;i<5;i++)yield return null;
                for(int i=0;i<30;i++){yield return null;bare[on].Add(1000*Time.unscaledDeltaTime);}
                city.sun.shadows=LightShadows.Soft;for(int i=0;i<5;i++)yield return null;
                if(shots[on]==null){
                    yield return new WaitForEndOfFrame();var tex=ScreenCapture.CaptureScreenshotAsTexture();
                    shots[on]=tex.GetPixels32();File.WriteAllBytes(Path.Combine(dir,"draws-"+view.name+(on==1?"-shared":"-separate")+".png"),tex.EncodeToPNG());Destroy(tex);
                }
            }
            Time.timeScale=1;
            int odd=0;for(int i=0;i<shots[0].Length;i++){var a=shots[0][i];var b=shots[1][i];if(Mathf.Abs(a.r-b.r)+Mathf.Abs(a.g-b.g)+Mathf.Abs(a.b-b.b)>24)odd++;}
            float off=100f*odd/shots[0].Length;float t0=Mid(cost[0]),t1=Mid(cost[1]);sum[0]+=t0;sum[1]+=t1;
            card[0]+=Mid(gpu[0]);card[1]+=Mid(gpu[1]);float s0=t0-Mid(bare[0]),s1=t1-Mid(bare[1]);dark[0]+=s0;dark[1]+=s1;
            Debug.Log($"DRAWS {view.name} shadows alone: separate {s0:F2} ms ({thrown[0]} casters), shared {s1:F2} ms ({thrown[1]} casters)");
            Debug.Log($"DRAWS {view.name}: separate {t0:F2} ms (main {Mid(main[0]):F2} render {Mid(render[0]):F2} gpu {Mid(gpu[0]):F2}, {calls[0]} calls {groups[0]} batches), shared {t1:F2} ms (main {Mid(main[1]):F2} render {Mid(render[1]):F2} gpu {Mid(gpu[1]):F2}, {calls[1]} calls {groups[1]} batches), pictures differ {off:F2} %");
            Must(off<1,$"draws / {view.name} looks the same, {off:F2} % of the picture differs");
        }
        Application.targetFrameRate=cap;
        // Odd jobs, camera, toys and antics together, standing in the avenue.
        Teleport(views[0].at);FunTick(.016f);var ticks=new List<float>();var watch=new System.Diagnostics.Stopwatch();
        for(int i=0;i<300;i++){watch.Restart();FunTick(.016f);watch.Stop();ticks.Add((float)watch.Elapsed.TotalMilliseconds);}
        ticks.Sort();Debug.Log($"DRAWS odd jobs, toys and antics take {ticks[60]:F3} ms a frame, at worst {ticks[299]:F2}");Must(ticks[150]<.4f,"draws / the small stuff stays cheap");
        Debug.Log($"DRAWS graphics card on average: separate {card[0]/views.Length:F2} ms, shared {card[1]/views.Length:F2} ms");
        Debug.Log($"DRAWS shadows on average: separate {dark[0]/views.Length:F2} ms, shared {dark[1]/views.Length:F2} ms");
        Must(pipe.gpuResidentDrawerMode==GPUResidentDrawerMode.Disabled,"draws / comparison ended on the old way");pipe.gpuResidentDrawerMode=GPUResidentDrawerMode.InstancedDrawing;yield return null;
        Must(sum[1]<sum[0],$"draws / sharing is faster, {sum[0]/views.Length:F2} to {sum[1]/views.Length:F2} ms a frame");
    }
}
