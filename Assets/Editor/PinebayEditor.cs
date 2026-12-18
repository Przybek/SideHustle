using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using DisplayStyle=UnityEngine.UIElements.DisplayStyle;
using StyleEnum=UnityEngine.UIElements.StyleEnum<UnityEngine.UIElements.DisplayStyle>;
using static UnityEngine.Mathf;
using Entry = PinebayLayout.Placement;
using static PinebayLibrary;

public sealed class PinebayEditor : EditorWindow
{
    const int Rail=256,Top=43,Foot=27;
    static readonly Color Ink=Hex("15232b"), Canvas=Hex("21343d"), Tile=Hex("30464c"), Accent=Hex("ffbd61"), Bright=Hex("f8f6df"), Faint=Hex("99b8be");
    static readonly string[] Groups={"All","Buildings","Vehicles","Street","Nature","Interior","Market","Harbor","Custom"};
    static readonly Color[] Tints=new[]{"b4c9cc","c58468","efb858","7ea8d5","66b78b","c1a8da","ec8d66","56bfc3","a0bdc9"}.Select(Hex).ToArray();
    static Color Hex(string code){ ColorUtility.TryParseHtmlString("#"+code,out var c);return c; }
    static readonly Vector2 Home=new Vector2(30,-3);
    [SerializeField] Vector2 center=Home, scroll;
    [SerializeField] float zoom=9;
    [SerializeField] int group, grid=1;
    [SerializeField] string query="", selected;
    [SerializeField] bool focusMode=true, autoHeight=true;
    readonly float[] snaps={0,.25f,.5f,1,2};
    PinebayLayout map;
    Survey context;
    Rect canvas;
    bool moving, panning, visible;
    Vector2 offset,pressed;
    Vector3 original;
    [NonSerialized] Entry drag;
    bool paletteDrag;
    int dragControl;
    string status;
    double until;
    Texture2D sheet;
    readonly List<GameObject> library=new List<GameObject>();
    readonly Dictionary<GameObject,Info> metadata=new Dictionary<GameObject,Info>();
    readonly Dictionary<SceneView,StyleEnum> hidden=new Dictionary<SceneView,StyleEnum>();
    class Info { public int category,tile=-1; public Vector2 size,offset; public string label; }
    Entry Current => map && selected!=null?map.items.Find(x=>x.id==selected):null;
    static readonly string[] Names={"Free",".25 m",".5 m","1 m","2 m"};
    static string NameOf(GameObject go) => ObjectNames.NicifyVariableName(go.name.Replace("_Mat","").Replace("_"," "));
    [MenuItem(PinebayLibrary.Menu+"Open 2D editor")]
    public static void Open(){
        var editor=GetWindow<PinebayEditor>("Pinebay 2D",true,typeof(SceneView));
        editor.Focus();
        editor.minSize=new Vector2(695,430);
        editor.visible=true;
        editor.focusMode=true;
        editor.Load();
        editor.Full();
    }
    void OnEnable(){
        drag=null;moving=panning=paletteDrag=false;
        wantsMouseMove=true;
        Undo.undoRedoPerformed+=Repaint;
        EditorApplication.playModeStateChanged+=Play;
        AssemblyReloadEvents.beforeAssemblyReload+=Restore;
        Load();
    }
    void OnDisable(){
        Restore();
        Undo.undoRedoPerformed-=Repaint;
        EditorApplication.playModeStateChanged-=Play;
        AssemblyReloadEvents.beforeAssemblyReload-=Restore;
    }
    void OnBecameVisible(){visible=true;Suspend();}
    void OnBecameInvisible(){visible=false;Restore();}
    void OnFocus(){Suspend();}
    void OnLostFocus(){Restore();moving=panning=paletteDrag=false;drag=null;}
    void Play(PlayModeStateChange s){
        Restore();
        if(s==PlayModeStateChange.ExitingEditMode && maximized)maximized=false;
        if(s==PlayModeStateChange.EnteredEditMode){Load();Suspend();}
    }
    void Full(){
        if(focusMode && docked && !maximized)maximized=true;
        Suspend();
    }
    // Hide the content of other Scene tabs, even on a second monitor.
    // No camera, render pipeline, layer visibility or play settings are changed.
    internal void Suspend(){
        if(!focusMode || !visible || focusedWindow!=this || EditorApplication.isPlayingOrWillChangePlaymode)return;
        foreach(SceneView v in SceneView.sceneViews){
            if(!v || hidden.ContainsKey(v))continue;
            hidden.Add(v,v.rootVisualElement.style.display);
            v.rootVisualElement.style.display=DisplayStyle.None;
        }
    }
    internal void Restore(){
        foreach(var pair in hidden)if(pair.Key){
            pair.Key.rootVisualElement.style.display=pair.Value;
            pair.Key.Repaint();
        }
        hidden.Clear();
    }
    void Load(){
        map=AssetDatabase.LoadAssetAtPath<PinebayLayout>(Layout);
        context=File.Exists(Context)?JsonUtility.FromJson<Survey>(File.ReadAllText(Context)):new Survey();
        library.Clear();metadata.Clear();
        sheet=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Editor/PinebayTiles.png");
        foreach(var id in AssetDatabase.FindAssets("t:Prefab",new[]{"Assets"})){
            var path=AssetDatabase.GUIDToAssetPath(id);
            if(!path.EndsWith(".prefab",StringComparison.OrdinalIgnoreCase))continue;
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if(prefab) library.Add(prefab);
        }
        library.Sort((a,b)=>string.CompareOrdinal(AssetDatabase.GetAssetPath(a),AssetDatabase.GetAssetPath(b)));
        int tile=0;
        foreach(var p in library){
            var info=Meta(p);
            if(info.category!=8)info.tile=tile++;
        }
    }
    Info Meta(GameObject p){
        if(!p)return new Info{label="Missing asset",size=Vector2.one};
        if(metadata.TryGetValue(p,out Info data))return data;
        string path=AssetDatabase.GetAssetPath(p);
        int k=path.StartsWith(Root+"/",StringComparison.Ordinal)?Array.IndexOf(Groups,Path.GetFileName(Path.GetDirectoryName(path))):8;
        var box=p.GetComponent<BoxCollider>();
        Vector3 size=Vector3.one,shift=Vector3.zero;
        if(box){
            size=Vector3.Scale(box.size,p.transform.localScale);shift=Vector3.Scale(box.center,p.transform.localScale);
        }else{
            var renderers=p.GetComponentsInChildren<Renderer>();
            if(renderers.Length>0){
                var bounds=renderers[0].bounds;
                foreach(var r in renderers)bounds.Encapsulate(r.bounds);
                size=bounds.size;shift=bounds.center-p.transform.position;
            }
        }
        data=new Info{category=k<1?8:k,label=NameOf(p),size=new Vector2(Abs(size.x),Abs(size.z)),offset=new Vector2(shift.x,shift.z)};
        metadata[p]=data;return data;
    }
    static void Fill(Rect r,Color color){if(Event.current.type==EventType.Repaint)EditorGUI.DrawRect(r,color);}
    static void Text(Rect rect,string value,Color color,int size=12,bool bold=false,TextAnchor anchor=TextAnchor.MiddleLeft){
        if(Event.current.type!=EventType.Repaint)return;
        var style=new GUIStyle(EditorStyles.label){fontSize=size,alignment=anchor,fontStyle=bold?FontStyle.Bold:FontStyle.Normal,clipping=TextClipping.Clip};
        style.normal.textColor=color;GUI.Label(rect,value,style);
    }
    void Message(string value){status=value;until=EditorApplication.timeSinceStartup+4;Repaint();}
    Vector2 ScreenPoint(Vector2 at)=>canvas.center+Vector2.Scale(at-center,new Vector2(zoom,-zoom));
    Vector2 World(Vector2 point)=>center+Vector2.Scale(point-canvas.center,new Vector2(1/zoom,-1/zoom));
    static Vector2 Flat(Vector3 p)=>new Vector2(p.x,p.z);
    Rect Bounds2D(float x,float z,float w,float h){
        var a=ScreenPoint(new Vector2(x,z+h));
        return new Rect(a.x,a.y,w*zoom,h*zoom);
    }
    void Ground(float x,float z,float w,float h,Color color){
        var r=Bounds2D(x,z,w,h);
        if(canvas.Overlaps(r))Fill(r,color);
    }
    void BaseMap(){
        Fill(canvas,Hex("184357"));
        Ground(-420,-340,840,680,Canvas);
        for(int x=-360;x<=360;x+=80)for(int z=-288;z<=288;z+=64)
            Ground(x-34,z-26,68,52,z< -192||x>240?Hex("2d514b"):Tile);
        for(int i=-5;i<=5;i++){
            Ground(i*80-.11f,-320,.22f,640,Hex("537079"));
            Ground(-400,i*64-.11f,800,.22f,Hex("537079"));
        }
        float stride=Max(snaps[grid],zoom>24?.5f:zoom>9?2:zoom>3?5:zoom>1?10:40);
        var nw=World(canvas.min);var se=World(canvas.max);
        var gridCol=new Color(.8f,.9f,.93f,.05f);
        if(grid!=0){
            for(float x=Ceil(nw.x/stride)*stride;x<se.x;x+=stride)Fill(new Rect(ScreenPoint(new Vector2(x,0)).x,canvas.y,1,canvas.height),gridCol);
            for(float z=Ceil(se.y/stride)*stride;z<nw.y;z+=stride)Fill(new Rect(canvas.x,ScreenPoint(new Vector2(0,z)).y,canvas.width,1),gridCol);
        }
        var wall=Hex("51636b");
        foreach(var r in context.walls)Ground(r.x,r.y,r.width,r.height,wall);
    }
    void Mark(Vector3 pos,string label){
        var q=ScreenPoint(Flat(pos));
        if(!canvas.Contains(q))return;
        Fill(new Rect(q.x-3,q.y-3,6,6),Bright);
        if(zoom<3)return;
        var r=new Rect(q.x+6,q.y-10,label.Length*7+14,20);
        Fill(r,Ink);Text(r,label,Bright,10,true,TextAnchor.MiddleCenter);
    }
    static Vector2 Turn(Vector2 p,float yaw){
        float a=yaw*Deg2Rad;
        return new Vector2(p.x*Cos(a)+p.y*Sin(a),-p.x*Sin(a)+p.y*Cos(a));
    }
    void Draw(Entry item,bool active){
        var data=Meta(item.prefab);
        var at=ScreenPoint(Flat(item.position)+Turn(data.offset*item.scale,item.yaw));
        var s=data.size*zoom*item.scale;
        float radius=s.magnitude*.5f+6;
        if(!canvas.Overlaps(new Rect(at.x-radius,at.y-radius,2*radius,2*radius)))return;
        float w=Max(active?7:3,s.x),h=Max(active?7:3,s.y);
        var r=new Rect(at.x-w/2,at.y-h/2,w,h);
        var col=item.prefab?Tints[data.category]:Color.red;
        Matrix4x4 old=GUI.matrix;
        if(w+h>9)GUIUtility.RotateAroundPivot(item.yaw,at);
        if(active){Fill(new Rect(r.x-3,r.y-3,w+6,h+6),Bright);Fill(new Rect(r.x-1,r.y-1,w+2,h+2),Ink);}
        Fill(r,col);
        if(w>=8&&h>=8){
            Fill(new Rect(r.x+1,r.y+1,w-2,h-2),Color.Lerp(col,Ink,.28f));
            Fill(new Rect(at.x-w*.24f,r.y,w*.48f,Min(h*.3f,3)),active?Bright:col);
        }
        GUI.matrix=old;
    }
    Entry Hit(Vector2 world){
        for(int i=map.items.Count-1;i>=0;i--){
            var item=map.items[i];var data=Meta(item.prefab);
            var p=Turn(world-Flat(item.position),-item.yaw)-data.offset*item.scale;
            var size=data.size*item.scale*.5f;
            if(Abs(p.x)<=Max(4/zoom,size.x)&&Abs(p.y)<=Max(4/zoom,size.y))return item;
        }
        return null;
    }
    Vector3 Position(Vector2 world,float height){
        float snap=snaps[grid];
        if(snap>0&&!Event.current.alt)world=new Vector2(Round(world.x/snap)*snap,Round(world.y/snap)*snap);
        float x=Clamp(world.x,-446,418),z=Clamp(world.y,-338,338);
        if(autoHeight)height=x< -420?-1.35f:x< -406?.064f:Abs(x)<=400&&Abs(z)<=320&&Abs(x%80)>=6&&Abs(z%64)>=6&&Abs(x%80)<=74&&Abs(z%64)<=58?.11f:0;
        return new Vector3(x,height,z);
    }
    internal static void Record(PinebayLayout layout,string op){
        Undo.RegisterCompleteObjectUndo(layout,"Pinebay "+op);
        EditorUtility.SetDirty(layout);
    }
    internal static Entry Place(PinebayLayout layout,GameObject prefab,Vector3 point,float angle=0,float scale=1){
        if(!prefab || !PrefabUtility.IsPartOfPrefabAsset(prefab))throw new ArgumentException("Expected a prefab");
        Record(layout,"place "+prefab.name);
        var item=new Entry{id=Guid.NewGuid().ToString("N"),prefab=prefab,position=point,yaw=angle,scale=scale};
        layout.items.Add(item);return item;
    }
    void Delete(Entry item){Record(map,"delete");map.items.Remove(item);selected=null;}
    void Duplicate(Entry item){selected=Place(map,item.prefab,item.position+Vector3.right*(Meta(item.prefab).size.x*item.scale+.5f),item.yaw,item.scale).id;}
    void Rotate(Entry item,float degrees){Record(map,"rotate");item.yaw=Repeat(item.yaw+degrees,360);}
    void Save(){AssetDatabase.SaveAssetIfDirty(map);Message("Street layout saved");}
    void Handle(Event e){
        Vector2 mouse=e.mousePosition;
        bool inside=canvas.Contains(mouse);
        var item=Current;
        if(paletteDrag && drag!=null){
            if(e.type==EventType.MouseDrag||e.type==EventType.MouseMove){
                drag.position=Position(World(mouse),0);
                Repaint();e.Use();return;
            }
            if(e.type==EventType.MouseUp && e.button==0){
                if(inside)selected=Place(map,drag.prefab,Position(World(mouse),0),drag.yaw).id;
                GUIUtility.hotControl=0;
                paletteDrag=false;drag=null;Repaint();e.Use();return;
            }
            if(e.type==EventType.KeyDown && e.keyCode==KeyCode.Escape){
                GUIUtility.hotControl=0;paletteDrag=false;drag=null;Repaint();e.Use();return;
            }
        }
        if(e.type==EventType.DragExited){drag=null;Repaint();return;}
        if(e.type==EventType.DragUpdated || e.type==EventType.DragPerform){
            if(!inside){drag=null;return;}
            var go=DragAndDrop.objectReferences.FirstOrDefault() as GameObject;
            if(!go || !AssetDatabase.GetAssetPath(go).EndsWith(".prefab",StringComparison.OrdinalIgnoreCase)){
                DragAndDrop.visualMode=DragAndDropVisualMode.Rejected;return;
            }
            if(drag==null || drag.prefab!=go)drag=new Entry{prefab=go};
            drag.position=Position(World(mouse),0);
            DragAndDrop.visualMode=DragAndDropVisualMode.Copy;
            if(e.type==EventType.DragPerform){
                DragAndDrop.AcceptDrag();
                selected=Place(map,go,drag.position,drag.yaw).id;drag=null;
            }
            Repaint();e.Use();return;
        }
        if(e.type==EventType.ScrollWheel && inside){
            var before=World(mouse);
            zoom=Clamp(zoom*Pow(1.11f,-e.delta.y),.56f,85);
            center+=before-World(mouse);e.Use();Repaint();
        }
        if(e.type==EventType.MouseDown && inside){
            GUI.FocusControl(null);
            if(e.button==0){
                item=Hit(World(mouse));selected=item?.id;
                if(item!=null){
                    pressed=mouse;offset=Flat(item.position)-World(mouse);
                    original=item.position;moving=true;
                }
            }else panning=true;
            e.Use();Repaint();
        }
        if(e.type==EventType.MouseDrag && (moving||panning)){
            if(panning)center+=new Vector2(-e.delta.x,e.delta.y)/zoom;
            else if(item!=null && inside && (mouse-pressed).sqrMagnitude>4){
                if(item.position==original)Record(map,"move");
                item.position=Position(World(mouse)+offset,original.y);
                EditorUtility.SetDirty(map);
            }
            e.Use();Repaint();
        }
        if(e.type==EventType.MouseUp && (moving||panning)){
            if(!inside && moving && item!=null)item.position=original;
            panning=moving=false;e.Use();Repaint();
        }
        if(e.type!=EventType.KeyDown||EditorGUIUtility.editingTextField)return;
        if(e.keyCode==KeyCode.Escape){
            if(moving&&item!=null)item.position=original;
            moving=panning=false;selected=null;drag=null;
        }else if(e.keyCode==KeyCode.S&&(e.control||e.command))Save();
        else if(e.keyCode==KeyCode.Home){center=Home;zoom=9;}
        else if(drag!=null && e.keyCode==KeyCode.R)drag.yaw+=90;
        else if(item==null)return;
        else if(e.keyCode==KeyCode.Delete||e.keyCode==KeyCode.Backspace)Delete(item);
        else if(e.keyCode==KeyCode.R)Rotate(item,e.shift?15:90);
        else if(e.keyCode==KeyCode.F)center=Flat(item.position);
        else if(e.keyCode==KeyCode.D&&(e.control||e.command))Duplicate(item);
        else return;
        e.Use();Repaint();
    }
    void Shelf(float h){
        var e=Event.current;
        float bottom=h-Foot-(Current!=null?165:0);
        Fill(new Rect(0,Top,Rail,h-Top),Ink);
        Text(new Rect(14,Top+6,150,22),"PREFABS   /   "+library.Count,Faint,11,true);
        if(GUI.Button(new Rect(176,Top+6,66,21),"Refresh",EditorStyles.miniButton))Load();
        string q=EditorGUI.TextField(new Rect(12,Top+34,230,21),query,EditorStyles.toolbarSearchField);
        int k=EditorGUI.Popup(new Rect(12,Top+60,230,21),group,Groups);
        if(q!=query || k!=group)scroll=Vector2.zero;
        query=q;group=k;
        var list=library.Where(p=>p && (group==0||group==Meta(p).category) &&
            (p.name+" "+Meta(p).label).IndexOf(query,StringComparison.OrdinalIgnoreCase)>=0).ToArray();
        var view=new Rect(0,Top+88,Rail,Max(44,bottom-Top-88));
        scroll=GUI.BeginScrollView(view,scroll,new Rect(0,0,Rail-19,Max(1,list.Length*49)));
        if(list.Length==0)Text(new Rect(14,4,216,30),"No matching prefabs",Faint);
        for(int i=Max(0,FloorToInt(scroll.y/49));i<Min(list.Length,CeilToInt((scroll.y+view.height)/49));i++){
            var go=list[i];var data=Meta(go);var rect=new Rect(9,i*49,226,46);
            bool hover=rect.Contains(e.mousePosition);
            Fill(rect,hover?Hex("3b535c"):Canvas);
            Fill(new Rect(rect.x,rect.y,3,46),Tints[data.category]);
            if(sheet && data.tile>=0 && data.tile<80)
                GUI.DrawTextureWithTexCoords(new Rect(15,rect.y+2,42,42),sheet,new Rect((data.tile%10)*.1f,(7-data.tile/10)*.125f,.1f,.125f));
            else GUI.Label(new Rect(23,rect.y+12,23,23),EditorGUIUtility.IconContent("Prefab Icon"));
            Text(new Rect(60,rect.y+2,171,21),data.label,Bright,11,true);
            string kind=data.category==2?"Parked":data.category==1?"Facade":Groups[data.category];
            Text(new Rect(60,rect.y+21,171,21),$"{kind}    {data.size.x:0.#} × {data.size.y:0.#} m",Faint,10);
            if(hover && e.type==EventType.MouseDown && e.button==0){
                GUI.FocusControl(null);
                if(e.clickCount==2){EditorGUIUtility.PingObject(go);Selection.activeObject=go;}
                else{
                    paletteDrag=true;
                    GUIUtility.hotControl=dragControl;
                    drag=new Entry{prefab=go};
                }
                e.Use();
            }
        }
        GUI.EndScrollView();
        if(Current is Entry item)Inspector(item,bottom);
    }
    void Inspector(Entry item,float y){
        var data=Meta(item.prefab);
        Fill(new Rect(0,y,Rail,165),Canvas);
        Fill(new Rect(0,y,Rail,2),Accent);
        Text(new Rect(11,y+7,176,21),data.label,Bright,12,true);
        if(GUI.Button(new Rect(192,y+7,52,21),"Find"))EditorGUIUtility.PingObject(item.prefab);
        EditorGUI.BeginChangeCheck();
        float Field(float x,float row,string name,float value){
            Text(new Rect(x,y+row,39,20),name,Faint,11);
            return EditorGUI.FloatField(new Rect(x+39,y+row,72,20),value);
        }
        var point=item.position;
        point.x=Field(11,35,"X",point.x);point.z=Field(131,35,"Z",point.z);
        point.y=Field(11,60,"Y",point.y);float yaw=Field(131,60,"Yaw",item.yaw);
        float factor=Field(11,85,"Scale",item.scale);
        if(EditorGUI.EndChangeCheck()){
            Record(map,"transform");item.position=point;item.yaw=yaw;item.scale=Clamp(factor,.05f,20);
        }
        if(GUI.Button(new Rect(131,y+84,111,21),"Turn 90°   R"))Rotate(item,90);
        if(GUI.Button(new Rect(11,y+111,112,21),"Duplicate"))Duplicate(item);
        if(GUI.Button(new Rect(131,y+111,111,21),"Remove"))Delete(item);
        Text(new Rect(11,y+135,226,22),$"{data.size.x*item.scale:0.00} × {data.size.y*item.scale:0.00} m   /   {Groups[data.category]}",Faint,11);
    }
    void OnGUI(){
        float w=position.width,h=position.height;
        if(EditorApplication.isPlayingOrWillChangePlaymode){EditorGUILayout.HelpBox("Stop Play Mode to edit Pinebay.",MessageType.Info);return;}
        if(!map){
            if(GUILayout.Button("Capture initial Pinebay layout"))BeginCapture();
            if(GUILayout.Button("Reload saved plan"))Load();
            return;
        }
        canvas=new Rect(Rail,Top,Max(w-Rail,100),Max(h-Top-Foot,130));
        var e=Event.current;
        if(e.type==EventType.MouseMove)Repaint();
        dragControl=GUIUtility.GetControlID(FocusType.Passive);
        Handle(e);
        var pointer=World(e.mousePosition);
        if(e.type==EventType.Repaint){
            BaseMap();
            foreach(var p in map.items)if(p.id!=selected)Draw(p,false);
            Mark(TownState.Spawn,"START");Mark(TownState.Pawn,"PINE PAWN");Mark(TownState.Lot,"LOT");
            Mark(TownState.Table,"LUCKY GULL");Mark(TownState.Yard,"SCRAP");Mark(TownState.Pier,"PIER");
            if(Current is Entry item)Draw(item,true);
            if(drag!=null && canvas.Contains(e.mousePosition))Draw(drag,true);
            Text(new Rect(w-60,Top+10,45,24),"N  ↑",Bright,15,true);
            float metres=zoom<2?50:zoom<10?10:zoom<32?3:1;
            Fill(new Rect(Rail+14,h-Foot-12,metres*zoom,2),Bright);
            Text(new Rect(Rail+14,h-Foot-36,120,21),metres+" m",Bright,11,true);
        }
        Shelf(h);
        Fill(new Rect(0,0,w,Top),Ink);
        Text(new Rect(13,0,155,Top),"PINEBAY   /   2D",Accent,15,true);
        if(GUI.Button(new Rect(163,10,75,23),EditorUtility.IsDirty(map)?"Save  *":"Save"))Save();
        if(GUI.Button(new Rect(Rail+10,10,52,23),"Start")){center=Home;zoom=9;}
        if(GUI.Button(new Rect(Rail+66,10,48,23),"Fit")){center=Vector2.zero;zoom=Min(canvas.width/910,canvas.height/735);}
        grid=EditorGUI.Popup(new Rect(Rail+123,12,65,21),grid,Names);
        autoHeight=GUI.Toggle(new Rect(Rail+198,12,67,22),autoHeight,"Auto Y");
        if(GUI.Button(new Rect(Rail+268,10,68,23),"Check")){
            var warnings=PinebayQA.Validate(map);
            Message(warnings.Count==0?"Layout passed":warnings.Count+" issues • see Console");
            foreach(string warning in warnings.Take(16))Debug.LogWarning(warning);
        }
        if(w>786 && GUI.Button(new Rect(Rail+340,10,48,23),"Undo"))Undo.PerformUndo();
        if(w>786 && GUI.Button(new Rect(Rail+392,10,48,23),"Redo"))Undo.PerformRedo();
        if(GUI.Button(new Rect(w-94,10,82,23),focusMode?"Exit 2D":"Focus 2D")){
            if(focusMode){
                focusMode=false;Restore();
                if(maximized)maximized=false;
                SceneView.lastActiveSceneView?.Focus();
            }else{ focusMode=true;Full(); }
            GUIUtility.ExitGUI();
        }
        Fill(new Rect(0,h-Foot,w,Foot),Ink);
        string info=EditorApplication.timeSinceStartup<until?status:map.items.Count+" objects     •     Drag to place    /    RMB pan    /    Wheel zoom    /    R rotate    /    Alt free";
        Text(new Rect(12,h-Foot,w-235,Foot),info,Faint,11);
        Text(new Rect(w-218,h-Foot,206,Foot),$"X {pointer.x:0.00}    Z {pointer.y:0.00}     {zoom:0.0} px/m",Bright,11,true,TextAnchor.MiddleRight);
    }
}