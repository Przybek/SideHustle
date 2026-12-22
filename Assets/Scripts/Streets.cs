using System.Collections.Generic;
using UnityEngine;
using static Scenery;
using static UnityEngine.Mathf;

// CARS owner. The road net as lanes: straight streets of the old town, the avenues past the river and the
// winding roads in the hills. Built once from the same numbers that paint the roads.
public static class Streets {
    public sealed class Node{public Vector3 at;public readonly List<Edge> exits=new();}
    public sealed class Edge{
        public Node a,b;public Edge back;public Track lane;public float width;
        public float checkedAt=-999;public bool shut;
    }
    // Something to drive along: a lane, or the curve through a crossing.
    public sealed class Track{
        public Vector3[] p;public float[] d;public float length;
        public Edge edge,from,to;           // edge for a lane, from and to for a curve
        public float bend;                  // degrees of turn, 0 for straight on
        public Node node;
        public Track(List<Vector3> line){
            p=line.ToArray();d=new float[p.Length];
            for(int i=1;i<p.Length;i++)d[i]=d[i-1]+Vector3.Distance(p[i],p[i-1]);
            length=d[^1];
        }
        public Vector3 At(float s,out Vector3 dir){
            int i=1;while(i<p.Length-1&&d[i]<s)i++;
            dir=(p[i]-p[i-1]).normalized;
            float u=d[i]>d[i-1]?(s-d[i-1])/(d[i]-d[i-1]):0;
            // Ease the nose round the joints instead of snapping it.
            if(u>.5f&&i<p.Length-1)dir=Vector3.Slerp(dir,(p[i+1]-p[i]).normalized,(u-.5f));
            else if(u<.5f&&i>1)dir=Vector3.Slerp(dir,(p[i-1]-p[i-2]).normalized,(.5f-u));
            return p[i-1]+(p[i]-p[i-1])*u;
        }
        // Closest spot on the track, as distance from its start.
        public float Nearest(Vector3 q){
            float best=1e9f,s=0;
            for(int i=1;i<p.Length;i++){
                var ab=p[i]-p[i-1];ab.y=0;var aq=q-p[i-1];aq.y=0;
                float u=Clamp01(Vector3.Dot(aq,ab)/Max(.001f,ab.sqrMagnitude)),e=(aq-ab*u).sqrMagnitude;
                if(e<best){best=e;s=Mathf.Lerp(d[i-1],d[i],u);}
            }
            return s;
        }
    }
    public static readonly List<Node> nodes=new();
    public static readonly List<Edge> edges=new();
    static readonly Dictionary<(Edge,Edge),Track> curves=new();
    public const float Keep=2.34f,Corner=7.4f;

    public static void Build(){
        if(edges.Count>0)return;
        var straight=new List<(Vector3 a,Vector3 b,float w)>();
        for(int x=-400;x<=240;x+=80)straight.Add((V(x,0,-192),V(x,0,320),12));
        for(int z=-192;z<=320;z+=64)straight.Add((V(-400,0,z),V(240,0,z),12));
        var winding=new List<(List<Vector3> line,float w)>();
        if(Region.Data!=null)foreach(var r in Region.Data.roads){
            if(r.w<9)continue;
            var a=V(r.points[0].x,0,r.points[0].z);var b=V(r.points[^1].x,0,r.points[^1].z);
            if(r.points.Length==2&&(Abs(a.x-b.x)<.5f||Abs(a.z-b.z)<.5f))straight.Add((Min2(a,b),Max2(a,b),r.w));
            else{
                var line=new List<Vector3>();foreach(var q in r.points)line.Add(V(q.x,0,q.z));
                winding.Add((line,r.w));
            }
        }
        // Everything that touches a straight street cuts it there.
        var marks=new List<Vector3>();
        foreach(var s in straight){marks.Add(s.a);marks.Add(s.b);}
        foreach(var w in winding){marks.Add(w.line[0]);marks.Add(w.line[^1]);}
        foreach(var s in straight)foreach(var t in straight){
            bool sv=Abs(s.a.x-s.b.x)<.5f,tv=Abs(t.a.x-t.b.x)<.5f;
            if(!sv||tv)continue;
            if(t.a.x<=s.a.x+.5f&&t.b.x>=s.a.x-.5f&&s.a.z<=t.a.z+.5f&&s.b.z>=t.a.z-.5f)marks.Add(V(s.a.x,0,t.a.z));
        }
        foreach(var s in straight){
            var along=(s.b-s.a).normalized;float len=(s.b-s.a).magnitude;
            var cuts=new List<float>();
            foreach(var q in marks){
                float u=Vector3.Dot(q-s.a,along);
                if(u<-.5f||u>len+.5f||(q-s.a-along*u).sqrMagnitude>1)continue;
                if(!cuts.Exists(c=>Abs(c-u)<1.2f))cuts.Add(u);
            }
            cuts.Sort();
            for(int i=1;i<cuts.Count;i++)Join(new List<Vector3>{s.a+along*cuts[i-1],s.a+along*cuts[i]},s.w);
        }
        foreach(var w in winding)Join(w.line,w.w);
        // No dead ends. A car that has to turn round in one blocks it for the rest of the day.
        for(bool again=true;again;){
            again=false;
            for(int i=edges.Count-1;i>=0;i--){
                var e=edges[i];
                if(e.b.exits.Count>1)continue;
                e.a.exits.Remove(e);e.b.exits.Remove(e.back);edges.Remove(e);edges.Remove(e.back);again=true;break;
            }
        }
    }
    static Vector3 Min2(Vector3 a,Vector3 b)=>a.x+a.z<b.x+b.z?a:b;
    static Vector3 Max2(Vector3 a,Vector3 b)=>a.x+a.z<b.x+b.z?b:a;
    static Node At(Vector3 p){
        foreach(var n in nodes)if((n.at-p).sqrMagnitude<2.3f)return n;
        var made=new Node{at=p};nodes.Add(made);return made;
    }
    static void Join(List<Vector3> line,float w){
        var a=At(line[0]);var b=At(line[^1]);
        if(a==b||a.exits.Exists(e=>e.b==b&&line.Count==2))return;
        var there=new Edge{a=a,b=b,width=w};var back=new Edge{a=b,b=a,width=w,back=there};there.back=back;
        there.lane=Lane(line,w,there);
        var turned=new List<Vector3>(line);turned.Reverse();
        back.lane=Lane(turned,w,back);
        a.exits.Add(there);b.exits.Add(back);edges.Add(there);edges.Add(back);
    }
    // Shifted to the right of the middle line and cut short of both crossings.
    static Track Lane(List<Vector3> line,float w,Edge e){
        float side=Min(Keep,w*.25f);
        var full=new Track(line);
        float cut=Min(Corner,full.length*.36f);
        var points=new List<Vector3>();
        void Add(float s){var q=full.At(s,out var dir);points.Add(q+V(dir.z,0,-dir.x)*side);}
        Add(cut);
        for(int i=1;i<full.p.Length-1;i++)if(full.d[i]>cut+.6f&&full.d[i]<full.length-cut-.6f)Add(full.d[i]);
        Add(full.length-cut);
        return new Track(points){edge=e};
    }
    public static Track Turn(Edge from,Edge to){
        if(curves.TryGetValue((from,to),out var c))return c;
        var a=from.lane.At(from.lane.length,out var u);var b=to.lane.At(0,out var v);
        float det=u.x*v.z-u.z*v.x;
        Vector3 mid=(a+b)*.5f;
        if(Abs(det)>.12f){
            var ab=b-a;float s=(ab.x*v.z-ab.z*v.x)/det;
            if(s>0&&s<30)mid=a+u*s;
        }
        var line=new List<Vector3>();
        for(int i=0;i<=8;i++){float t=i/8f;line.Add(Vector3.Lerp(Vector3.Lerp(a,mid,t),Vector3.Lerp(mid,b,t),t));}
        return curves[(from,to)]=new Track(line){from=from,to=to,node=from.b,bend=Vector3.SignedAngle(u,v,Vector3.up)};
    }
    // Can two cars go through a crossing at once?
    public static bool Cross(Track a,Track b){
        if(a==b||a.from==b.from)return false;
        foreach(var p in a.p)foreach(var q in b.p)if((p-q).sqrMagnitude<6.2f)return true;
        return false;
    }
}
