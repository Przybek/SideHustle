using UnityEngine;
using System.Linq;
using System.Collections;
using static Scenery;
using static Goods;
using static TownState;

// Toon UI kit, drawn from the owner's mockups: cream cards with a thick ink outline and a hard
// drop shadow, pill tabs, a tilted green cash sticker, dark item tiles with rarity dots, chunky
// bevelled buttons and hand-lettered notes. Menus sit on a blurred, tinted copy of the town.
public partial class Harbor {
    const string cCream="fff5df", cCream2="f3e5c6", cPaper="fffbf1", cLine="2a2233", cShadow="17111f", cTile="0e1a29",
        cSun="ffc83d", cLeaf="3fbf5c", cLeafDk="23964a", cBerry="ff6b57", cGrape="8b5cf0", cSky="4fa4f6",
        cTeal="35c2b2", cPink="ff80b5", cLime="b8d94a", cOrange="ff8a3d", cMuted="7a6e80", cNight="1d1828";
    Font displayFont, roundFont;
    GUIStyle toon;

    // ---------- text ----------
    // Sizes snap to a short ladder so the dynamic font atlas holds every glyph without rebuilding
    // mid-frame; a rebuild during OnGUI leaves earlier labels pointing at stale glyphs.
    static readonly int[] TypeLadder={12,14,16,18,20,23,26,30,34,38,46,54,64,76};
    static int TypeSize(int size){int best=TypeLadder[0];foreach(int s in TypeLadder)if(Mathf.Abs(s-size)<Mathf.Abs(best-size))best=s;return best;}
    int fontRebuilds,rebuildFrame=-1;
    void WarmFonts(){
        const string chars=" !\"#$%&'()*+,-./0123456789:;<=>?@ABCDEFGHIJKLMNOPQRSTUVWXYZ[]_abcdefghijklmnopqrstuvwxyz–—·×°…→";
        foreach(var f in new[]{displayFont,roundFont})foreach(int s in TypeLadder)f.RequestCharactersInTexture(chars,s);
        foreach(int s in TypeLadder)titleFont.RequestCharactersInTexture(chars.ToUpperInvariant(),s);
        Font.textureRebuilt+=f=>{fontRebuilds++;if(fontRebuilds<=12||Time.frameCount==rebuildFrame+1)Debug.Log("Font atlas rebuilt: "+f.name+" frame "+Time.frameCount+" total "+fontRebuilds);rebuildFrame=Time.frameCount;};
    }
    void Txt(float x,float y,float w,float h,string s,int size,string col,Font f,int align=0,bool wrap=true){
        if(toon==null)toon=new GUIStyle(GUI.skin.label){padding=new RectOffset(0,0,0,0),richText=false,clipping=TextClipping.Overflow};
        size=TypeSize(size);
        toon.font=f;toon.fontSize=size;toon.wordWrap=wrap;
        var c=C(col);toon.normal.textColor=QualitySettings.activeColorSpace==ColorSpace.Linear?c.gamma:c;
        toon.alignment=align==0?TextAnchor.MiddleLeft:align==1?TextAnchor.MiddleCenter:align==2?TextAnchor.MiddleRight:TextAnchor.UpperLeft;
        GUI.Label(new Rect(x,y,w,h),s,toon);
    }
    void D(float x,float y,float w,float h,string s,int size,string col=cLine,int align=0)=>Txt(x,y,w,h,s,size,col,displayFont,align,false);
    void B(float x,float y,float w,float h,string s,int size,string col=cLine,int align=0)=>Txt(x,y,w,h,s,size,col,roundFont,align,true);
    // Hand-lettered note: condensed italic caps, tilted, like a marker scribble on the card.
    void Note(float x,float y,float w,string s,int size=17,string col=cBerry,float angle=-3,int align=0){
        var m=Tilt(angle,x+w/2,y+size*.7f);
        Txt(x,y,w,size*1.5f,s.ToUpperInvariant(),size,col,titleFont,align,false);
        GUI.matrix=m;
    }
    // White display text with an ink outline, for stickers and buttons on saturated fills.
    void DOut(float x,float y,float w,float h,string s,int size,string col="ffffff",int align=1,float t=2.2f){
        for(int i=0;i<8;i++){
            float a=i*Mathf.PI/4;
            Txt(x+Mathf.Cos(a)*t,y+Mathf.Sin(a)*t,w,h,s,size,cLine,displayFont,align,false);
        }
        Txt(x,y+t*1.4f,w,h,s,size,cLine,displayFont,align,false);
        Txt(x,y,w,h,s,size,col,displayFont,align,false);
    }
    float Wd(string s,int size,Font f=null){
        if(toon==null)toon=new GUIStyle(GUI.skin.label){padding=new RectOffset(0,0,0,0),richText=false};
        toon.font=f??displayFont;toon.fontSize=TypeSize(size);toon.wordWrap=false;
        return toon.CalcSize(new GUIContent(s)).x;
    }

    // ---------- shapes ----------
    Matrix4x4 Tilt(float deg,float px,float py){
        var m=GUI.matrix;
        GUI.matrix=m*Matrix4x4.Translate(V(px,py,0))*Matrix4x4.Rotate(Quaternion.Euler(0,0,deg))*Matrix4x4.Translate(V(-px,-py,0));
        return m;
    }
    string Tone(string hex,float k){var c=C(hex);return ColorUtility.ToHtmlStringRGB(new Color(c.r*k,c.g*k,c.b*k));}
    string Lift(string hex,float t=.2f)=>ColorUtility.ToHtmlStringRGB(Color.Lerp(C(hex),Color.white,t));
    bool Dark(string hex){var c=C(hex);return c.r*.3f+c.g*.59f+c.b*.11f<.42f;}
    // Card: thick ink outline and a hard drop shadow underneath.
    void Slab(float x,float y,float w,float h,string fill,float r=18,float ol=3.5f,float drop=6,float a=1){
        if(drop>0)Round(x-ol,y-ol+drop,w+ol*2,h+ol*2,cShadow,r+ol,.8f*a);
        Round(x-ol,y-ol,w+ol*2,h+ol*2,cLine,r+ol,a);
        Round(x,y,w,h,fill,r,a);
    }
    void Dashed(float x,float y,float w,float h,string col,float dash=9,float gap=6,float t=2.5f){
        for(float i=0;i<w;i+=dash+gap){float d=Mathf.Min(dash,w-i);RectF(x+i,y,d,t,col);RectF(x+i,y+h-t,d,t,col);}
        for(float i=0;i<h;i+=dash+gap){float d=Mathf.Min(dash,h-i);RectF(x,y+i,t,d,col);RectF(x+w-t,y+i,t,d,col);}
    }
    void Dot(float cx,float cy,float d,string fill,float ol=3){
        Round(cx-d/2-ol,cy-d/2-ol,d+ol*2,d+ol*2,cLine,d/2+ol);
        Round(cx-d/2,cy-d/2,d,d,fill,d/2);
    }

    // ---------- glyphs: tiny line icons built from rounded rects ----------
    // Five points with soft corners, baked once.
    static Texture2D starTex;
    void Star(float x,float y,float s,string col){
        if(!starTex){
            const int n=128;starTex=new Texture2D(n,n,TextureFormat.RGBA32,true){name="Star",wrapMode=TextureWrapMode.Clamp};
            var p=new Vector2[10];for(int i=0;i<10;i++){float a=(90+i*36)*Mathf.Deg2Rad,r=i%2==0?.46f:.235f;p[i]=new Vector2(.5f+Mathf.Cos(a)*r,.47f+Mathf.Sin(a)*r);}
            for(int py=0;py<n;py++)for(int px=0;px<n;px++){
                var q=new Vector2((px+.5f)/n,(py+.5f)/n);float d=9;bool inside=false;
                for(int i=0,j=9;i<10;j=i++){
                    Vector2 a=p[i],b=p[j],e=b-a,w=q-a;d=Mathf.Min(d,(w-e*Mathf.Clamp01(Vector2.Dot(w,e)/e.sqrMagnitude)).magnitude);
                    if(a.y>q.y!=b.y>q.y&&q.x<(b.x-a.x)*(q.y-a.y)/(b.y-a.y)+a.x)inside=!inside;
                }
                starTex.SetPixel(px,py,new Color(1,1,1,Mathf.Clamp01((.032f-(inside?-d:d))*n*.8f+.5f)));
            }
            starTex.Apply(true,true);
        }
        GUI.DrawTexture(new Rect(x,y,s,s),starTex,ScaleMode.StretchToFill,true,0,C(col),0,0);
    }
    void Glyph(string kind,float x,float y,float s,string col,string bg){
        void R(float a,float b,float w,float h,float r=0)=>Round(x+a*s,y+b*s,w*s,h*s,col,r*s);
        void H(float a,float b,float w,float h,float r=0)=>Round(x+a*s,y+b*s,w*s,h*s,bg,r*s);
        void Spin(float deg,float a,float b,float w,float h,string c){var m=Tilt(deg,x+(a+w/2)*s,y+(b+h/2)*s);Round(x+a*s,y+b*s,w*s,h*s,c,.04f*s);GUI.matrix=m;}
        switch(kind){
            case "bag": R(.3f,.04f,.4f,.4f,.2f);H(.39f,.13f,.22f,.22f,.11f);R(.12f,.28f,.76f,.66f,.16f);H(.36f,.5f,.28f,.1f,.05f);break;
            case "phone": R(.24f,.02f,.52f,.96f,.14f);H(.32f,.14f,.36f,.64f,.05f);R(.43f,.83f,.14f,.08f,.04f);break;
            case "pin": Spin(45,.32f,.5f,.36f,.36f,col);R(.18f,.02f,.64f,.64f,.32f);H(.37f,.21f,.26f,.26f,.13f);break;
            case "clip": R(.16f,.12f,.68f,.86f,.1f);H(.26f,.28f,.48f,.6f,.05f);R(.34f,.02f,.32f,.18f,.06f);R(.34f,.42f,.32f,.07f,.03f);R(.34f,.58f,.32f,.07f,.03f);R(.34f,.74f,.22f,.07f,.03f);break;
            case "book": R(.16f,.04f,.68f,.92f,.08f);H(.3f,.14f,.46f,.74f,.04f);R(.36f,.26f,.32f,.07f,.03f);R(.36f,.42f,.32f,.07f,.03f);R(.36f,.58f,.2f,.07f,.03f);break;
            case "cart": R(.02f,.14f,.22f,.1f,.05f);R(.16f,.24f,.74f,.44f,.08f);H(.27f,.34f,.52f,.07f,.03f);H(.27f,.48f,.52f,.07f,.03f);R(.24f,.74f,.2f,.2f,.1f);R(.64f,.74f,.2f,.2f,.1f);break;
            case "people":R(.3f,.08f,.4f,.4f,.2f);R(.12f,.54f,.76f,.4f,.2f);break;
            case "paper":R(.08f,.12f,.84f,.76f,.07f);H(.2f,.24f,.3f,.24f,.03f);H(.58f,.24f,.24f,.07f,.02f);H(.58f,.4f,.24f,.07f,.02f);H(.2f,.58f,.62f,.07f,.02f);H(.2f,.72f,.46f,.07f,.02f);break;
            case "chat": Spin(45,.18f,.6f,.22f,.22f,col);R(.06f,.1f,.88f,.64f,.22f);H(.24f,.38f,.12f,.12f,.06f);H(.44f,.38f,.12f,.12f,.06f);H(.64f,.38f,.12f,.12f,.06f);break;
            case "bank": Spin(45,.25f,.08f,.5f,.5f,col);H(.0f,.36f,1,.2f);R(.08f,.36f,.84f,.1f,.03f);R(.16f,.48f,.13f,.32f);R(.435f,.48f,.13f,.32f);R(.71f,.48f,.13f,.32f);R(.06f,.82f,.88f,.12f,.03f);break;
            case "chart": R(.08f,.56f,.2f,.38f,.05f);R(.4f,.38f,.2f,.56f,.05f);R(.72f,.12f,.2f,.82f,.05f);break;
            case "house": Spin(45,.2f,.12f,.6f,.6f,col);R(.18f,.46f,.64f,.5f,.06f);H(.42f,.64f,.16f,.32f,.04f);break;
            case "bulb": R(.2f,.04f,.6f,.6f,.3f);R(.34f,.56f,.32f,.2f,.04f);R(.36f,.8f,.28f,.14f,.07f);H(.42f,.2f,.16f,.3f,.08f);break;
            case "search": Spin(45,.56f,.6f,.36f,.16f,col);R(.06f,.06f,.62f,.62f,.31f);H(.17f,.17f,.4f,.4f,.2f);break;
            case "tag": Spin(-45,.14f,.2f,.72f,.5f,col);H(.62f,.22f,.14f,.14f,.07f);break;
            case "drop": Spin(-45,.2f,.44f,.62f,.14f,col);Spin(0,.46f,.1f,.44f,.14f,col);Spin(0,.76f,.1f,.14f,.44f,col);break;
            case "gear": for(int i=0;i<8;i++)Spin(i*45,.42f,.02f,.16f,.96f,col);R(.14f,.14f,.72f,.72f,.36f);H(.34f,.34f,.32f,.32f,.16f);break;
            case "sun": for(int i=0;i<4;i++)Spin(i*45,.44f,0,.12f,1,col);H(.16f,.16f,.68f,.68f,.34f);R(.24f,.24f,.52f,.52f,.26f);break;
            case "moon": R(.1f,.1f,.8f,.8f,.4f);H(.34f,.02f,.72f,.72f,.36f);break;
            case "box": R(.08f,.22f,.84f,.7f,.08f);R(.02f,.1f,.96f,.2f,.06f);H(.36f,.38f,.28f,.08f,.04f);break;
            case "wrench": Spin(-45,.38f,.1f,.24f,.86f,col);R(.06f,.06f,.36f,.36f,.18f);H(.16f,.02f,.16f,.22f,.06f);break;
            case "truck": R(.02f,.3f,.6f,.44f,.06f);R(.6f,.42f,.36f,.32f,.06f);H(.68f,.48f,.18f,.12f,.03f);R(.14f,.7f,.24f,.24f,.12f);R(.62f,.7f,.24f,.24f,.12f);break;
            case "camera": R(.04f,.24f,.92f,.64f,.12f);R(.32f,.12f,.36f,.18f,.06f);H(.32f,.36f,.36f,.36f,.18f);R(.42f,.46f,.16f,.16f,.08f);break;
            case "cash": R(.02f,.2f,.96f,.6f,.1f);H(.34f,.32f,.32f,.36f,.18f);R(.44f,.42f,.12f,.16f,.06f);break;
            case "pause": R(.2f,.12f,.2f,.76f,.06f);R(.6f,.12f,.2f,.76f,.06f);break;
            case "star": Star(x,y,s,col);break;
            case "check": Spin(45,.18f,.5f,.34f,.14f,col);Spin(-45,.32f,.4f,.6f,.14f,col);break;
            case "cards": Spin(-10,.12f,.14f,.46f,.66f,col);Spin(10,.42f,.18f,.46f,.66f,col);H(.52f,.34f,.24f,.3f,.05f);break;
        }
    }

    // ---------- controls ----------
    float KeyTag(float x,float y,string key,float h=26,string fill=cCream){
        int size=key.Length==1?16:13;
        float w=Mathf.Max(h,Wd(key,size)+14);
        Round(x-2.5f,y-2.5f+3,w+5,h+5,cShadow,8,.75f);
        Round(x-2.5f,y-2.5f,w+5,h+5,cLine,8);
        Round(x,y,w,h,Tone(fill,.84f),6);
        Round(x,y,w,h-3,fill,6);
        D(x,y-2,w,h,key,size,Dark(fill)?cCream:cLine,1);
        return w;
    }
    float KeyTagWidth(string key,float h=26)=>Mathf.Max(h,Wd(key,key.Length==1?16:13)+14);
    // Chunky bevelled button. Lifts on hover; a key badge sits on its corner.
    bool ToonBtn(float x,float y,float w,float h,string label,string fill,int size=20,KeyCode key=KeyCode.None,string cap=null,bool enabled=true,string glyph=null,bool ring=false){
        var r=new Rect(x,y,w,h);
        bool over=enabled&&Over(r);
        float lift=over?-2:0,rad=Mathf.Min(16,h*.3f);
        if(ring)Round(x-9,y-9+lift,w+18,h+18,cSun,rad+9);
        Round(x-3.5f,y-3.5f+6,w+7,h+7,cShadow,rad+3.5f,.85f);
        Round(x-3.5f,y-3.5f+lift,w+7,h+7,cLine,rad+3.5f);
        string f=enabled?fill:"ddd2bf";
        Round(x,y+lift,w,h,Tone(f,.8f),rad);
        Round(x,y+lift,w,h-6,over?Lift(f,.16f):f,rad);
        Round(x+rad*.6f,y+5+lift,w-rad*1.2f,4,"ffffff",2,enabled?.28f:.15f);
        string fg=enabled?(Dark(f)?cCream:cLine):"9a8f86";
        if(glyph!=null){
            float gs=Mathf.Min(24,h*.36f);
            Glyph(glyph,x+w/2-gs/2,y+lift+h*.13f,gs,fg,over?Lift(f,.16f):f);
            D(x,y+lift+h*.46f,w,h*.42f,label,size,fg,1);
        }else D(x,y+lift-3,w,h,label,size,fg,1);
        if(cap!=null)KeyTag(x-10,y-12+lift,cap,24);
        bool hit=enabled&&(GUI.Button(r,"",GUIStyle.none)||key!=KeyCode.None&&Press(key));
        if(hit)Sound();
        return hit;
    }
    bool Chip(ref float x,float y,string label,bool on,int size=16,string fill=null,bool dashed=false,bool click=true){
        float w=Wd(label,size)+28,h=size+16;
        string f=fill??(on?cSun:cCream);
        bool over=click&&Over(new Rect(x,y,w,h));
        if(dashed){Round(x,y,w,h,f,h/2);Dashed(x+h*.3f,y,w-h*.6f,h,cLine,6,4,2);Round(x,y+h*.25f,2,h*.5f,cLine);Round(x+w-2,y+h*.25f,2,h*.5f,cLine);}
        else{
            Round(x-2.5f,y-2.5f+3,w+5,h+5,cShadow,h/2+2.5f,.7f);
            Round(x-2.5f,y-2.5f,w+5,h+5,cLine,h/2+2.5f);
            Round(x,y,w,h,over&&!on?Lift(f,.3f):f,h/2);
        }
        D(x,y-2,w,h,label,size,Dark(f)?"ffffff":cLine,1);
        bool hit=click&&GUI.Button(new Rect(x,y,w,h),"",GUIStyle.none);
        x+=w+12;
        if(hit)Sound();
        return hit;
    }
    void Meter(float x,float y,float w,float h,float t,string fill){
        Round(x-2.5f,y-2.5f,w+5,h+5,cLine,(h+5)/2);
        Round(x,y,w,h,cPaper,h/2);
        t=Mathf.Clamp01(t);
        if(t>0){
            Round(x,y,Mathf.Max(h,w*t),h,fill,h/2);
            if(w*t>h)Round(x+h*.4f,y+h*.18f,w*t-h*.8f,h*.26f,"ffffff",h*.13f,.35f);
        }
    }
    Texture2D stripes;
    void StripeMeter(float x,float y,float w,float h,float t){
        Meter(x,y,w,h,t,cSun);
        if(!stripes){
            stripes=new Texture2D(16,16,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Repeat,filterMode=FilterMode.Bilinear};
            for(int i=0;i<16;i++)for(int j=0;j<16;j++)stripes.SetPixel(i,j,(i+j)%16<6?new Color(.86f,.52f,.06f,.55f):Color.clear);
            stripes.Apply();
        }
        float fw=w*Mathf.Clamp01(t)-h;
        if(fw>2)GUI.DrawTextureWithTexCoords(new Rect(x+h/2,y+1,fw,h-2),stripes,new Rect(-Time.unscaledTime*.5f,0,fw/14f,(h-2)/14f));
    }
    // Dark item tile with the painted icon, a rarity dot and a yellow ring when picked.
    void Tile(float x,float y,float s,Find o,bool sel,bool over,bool locked=false){
        float r=s*.17f;
        if(sel){Round(x-8,y-8+5,s+16,s+16,cShadow,r+8,.85f);Round(x-8,y-8,s+16,s+16,cLine,r+8);Round(x-5,y-5,s+10,s+10,cSun,r+5);}
        else{Round(x-3,y-3+4,s+6,s+6,cShadow,r+3,.7f);Round(x-3,y-3,s+6,s+6,cLine,r+3);}
        if(o==null){
            Round(x,y,s,s,"3a3346",r,.9f);
            Dashed(x+s*.18f,y+s*.18f,s*.64f,s*.64f,"6d6278",5,4,2);
            return;
        }
        Round(x,y,s,s,over&&!sel?"1c2b42":cTile,r);
        Icon(x+s*.08f,y+s*.08f,s*.84f,o.kind);
        if(locked)Round(x,y,s,s,cNight,r,.55f);
        var (dot,_)=Rarity(o);
        Dot(x+s-5,y+4,s>70?17:12,dot,2.5f);
    }
    // Dark strip of key caps for the screen you're on. Clicking a cap does the action.
    int KeyBar(float x,float y,params string[] pairs){
        float w=22;
        for(int i=0;i<pairs.Length;i+=2)w+=KeyTagWidth(pairs[i])+10+Wd(pairs[i+1],17)+24;
        Round(x-3,y-3+4,w+6,50,cShadow,16,.7f);
        Round(x-3,y-3,w+6,50,cLine,16);
        Round(x,y,w,44,cNight,13,.97f);
        float cx=x+16;int hit=-1;
        for(int i=0;i<pairs.Length;i+=2){
            float start=cx;
            float kw=KeyTag(cx,y+9,pairs[i]);
            cx+=kw+10;
            float lw=Wd(pairs[i+1],17);
            var r=new Rect(start-4,y,kw+lw+18,44);
            D(cx,y,lw+4,44,pairs[i+1],17,Over(r)?cSun:cCream);
            cx+=lw+24;
            if(GUI.Button(r,"",GUIStyle.none)){hit=i/2;Sound();}
        }
        return hit;
    }

    // ---------- blurred backdrop for menus ----------
    RenderTexture blur;bool blurReady,grabbing;
    bool MenuPage(string p)=>p=="pause"||p=="letter"||p=="creator"||p=="controls"||p=="keys"||p=="bag"||p=="phone"||IsApp(p)||p=="search"||p=="bed"||p=="pawn"||p=="bench"||p=="slots"||p=="blackjack";
    IEnumerator GrabBackdrop(){
        grabbing=true;
        yield return new WaitForEndOfFrame();
        var shot=ScreenCapture.CaptureScreenshotAsTexture();
        int w=Mathf.Max(64,Screen.width/9),h=Mathf.Max(36,Screen.height/9);
        var mid=RenderTexture.GetTemporary(Mathf.Max(64,Screen.width/3),Mathf.Max(36,Screen.height/3),0);
        if(blur==null||blur.width!=w||blur.height!=h){if(blur)blur.Release();blur=new RenderTexture(w,h,0){filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};}
        Graphics.Blit(shot,mid);Graphics.Blit(mid,blur);
        RenderTexture.ReleaseTemporary(mid);Destroy(shot);
        grabbing=false;blurReady=true;
    }
    void Backdrop(float dim=.5f){
        if(blurReady&&blur){
            GUI.DrawTexture(new Rect(-10,-10,1460,830),blur,ScaleMode.StretchToFill,false);
            var c=GUI.color;GUI.color=new Color(1,1,1,.5f);
            GUI.DrawTexture(new Rect(-22,-14,1476,834),blur,ScaleMode.StretchToFill,false);
            GUI.DrawTexture(new Rect(4,-6,1452,826),blur,ScaleMode.StretchToFill,false);
            GUI.color=c;
        }
        RectF(0,0,1440,810,"221733",dim);
    }

    // ---------- header: rank, tabs, cash, clock ----------
    static readonly int[] RankSteps={0,150,400,750,1200,1800,2600,3600,4800,6300,8000,10000,12500,15500,19000};
    static readonly string[] RankTitles={"Newcomer","Newcomer","Picker","Picker","Reseller","Reseller","Trader","Trader","Dealer","Dealer","Operator","Operator","Business owner","Business owner","Local legend"};
    int Rank(int earned,out int floor,out int next){
        int l=0;while(l<RankSteps.Length-1&&earned>=RankSteps[l+1])l++;
        floor=RankSteps[l];next=l<RankSteps.Length-1?RankSteps[l+1]:floor+4000;
        return l+1;
    }
    void RankCard(float x,float y){
        int level=Rank(state.earnings,out int floor,out int next);
        Slab(x,y,306,80,cCream,18);
        Round(x+12,y+11,58,58,cLine,29);Round(x+15,y+14,52,52,cGrape,26);Round(x+21,y+18,40,14,"ffffff",7,.18f);
        DOut(x+15,y+12,52,52,level.ToString(),level>9?24:28);
        D(x+84,y+8,214,26,RankTitles[Mathf.Min(level-1,RankTitles.Length-1)],19);
        StripeMeter(x+86,y+38,200,14,(state.earnings-floor)/(float)Mathf.Max(1,next-floor));
        B(x+86,y+55,214,20,Cash(state.earnings)+" / "+Cash(next)+" earned",13,cMuted);
    }
    TownState cashOwner;float shownCash;int lastCash,cashDelta;float deltaAt=-9;
    void CashSticker(float right,float y,int size,bool joke){
        if(cashOwner!=state){cashOwner=state;shownCash=lastCash=state.wallet;cashDelta=0;}
        if(state.wallet!=lastCash){cashDelta=state.wallet-lastCash;lastCash=state.wallet;deltaAt=Time.unscaledTime;}
        if(Event.current.type==EventType.Repaint)
            shownCash=Mathf.MoveTowards(shownCash,state.wallet,Mathf.Max(40,Mathf.Abs(state.wallet-shownCash)*5)*Time.unscaledDeltaTime);
        float pop=1-Ease(deltaAt,4);
        string s=Cash(Mathf.RoundToInt(shownCash));
        float w=Wd(s,size)+44,h=size*1.55f,x=right-w;
        var m=Tilt(-2.5f-3*pop,x+w/2,y+h/2);
        Slab(x,y,w,h,cashDelta>0&&pop>0?Lift(cLeaf,.15f):cLeaf,16,3.5f,6);
        Round(x+10,y+6,w-20,6,"ffffff",3,.22f);
        DOut(x,y-3,w,h,s,size+Mathf.RoundToInt(4*pop));
        GUI.matrix=m;
        if(joke&&state.wallet<5000)Note(x+w-120,y+h+6,120,"(for now)",15,cBerry,-4,2);
        float age=Time.unscaledTime-deltaAt;
        if(cashDelta!=0&&age<1.9f){
            string d=(cashDelta>0?"+":"-")+Cash(Mathf.Abs(cashDelta));
            DOut(x-40,y+h+8-age*12,w+40,30,d,22,cashDelta>0?Lift(cLeaf,.3f):cBerry,2);
        }
    }
    static readonly string[] Weekdays={"Mon","Tue","Wed","Thu","Fri","Sat","Sun"};
    string Clock12{get{int h=(int)state.hour%24,m=Mathf.FloorToInt(state.hour%1*60);return (h%12==0?12:h%12)+":"+m.ToString("00")+(h<12?" AM":" PM");}}
    void TimeCard(float x,float y){
        Slab(x,y,190,64,cCream,18);
        bool day=state.hour>=6&&state.hour<19.5f;
        Glyph(day?"sun":"moon",x+14,y+15,34,day?"f2a516":cGrape,cCream);
        B(x+58,y+7,124,22,Weekdays[(state.day-1)%7]+", Day "+state.day,14,cMuted);
        D(x+58,y+25,128,34,Clock12,25);
    }
    static readonly string[] TabNames={"My stuff","Phone","Map","Work","Goals"},TabPages={"bag","phone","map","jobs","goals"},TabGlyphs={"bag","phone","pin","clip","book"},TabKeys={"I","Tab","M","J","L"};
    string ActiveTab(){
        if(page=="bag")return "bag";
        if(page=="map"||page=="jobs"||page=="goals")return page;
        return page=="phone"||IsApp(page)?"phone":"";
    }
    void Header(bool tabs){
        RankCard(24,18);
        TimeCard(1222,20);
        CashSticker(1196,22,34,tabs);
        if(!tabs)return;
        float total=0;
        for(int i=0;i<TabNames.Length;i++)total+=Wd(TabNames[i],19)+66+10;
        float x=716-total/2,y=28;
        Round(x-13,y-11,total+16,66,cLine,33,.9f);
        Round(x-10,y-8,total+10,60,"3b2d4d",30,.85f);
        string on=ActiveTab();
        for(int i=0;i<TabNames.Length;i++){
            float w=Wd(TabNames[i],19)+66;
            bool active=on==TabPages[i];
            var r=new Rect(x,y,w,44);
            bool over=Over(r);
            float lift=over&&!active?-2:0;
            Round(x-3,y-3+5,w+6,50,cShadow,25,.7f);
            Round(x-3,y-3+lift,w+6,50,cLine,25);
            string f=active?cSun:over?Lift(cCream,.4f):cCream;
            Round(x,y+lift,w,44,Tone(f,.84f),22);Round(x,y+lift,w,40,f,22);
            Glyph(TabGlyphs[i],x+18,y+11+lift,20,cLine,f);
            D(x+46,y-2+lift,w-50,44,TabNames[i],19);
            if(i==3&&state.activeRun>0)Dot(x+w-4,y+3,12,cBerry,2.5f);
            if(GUI.Button(r,"",GUIStyle.none)&&!active){Sound();ScreenPage(TabPages[i]);}
            if(i==3&&state.activeRun>0&&state.TipLeft>0)Note(x-10,y+50,w+20,"tip timer running",13,cBerry,-3,1);
            x+=w+10;
        }
    }
    // Panel with a colored tab label sitting on its top edge, like "CURRENT GIG".
    void TabCard(float x,float y,float w,float h,string tab,string tabFill){
        Slab(x,y,w,h,cCream,20);
        float tw=Wd(tab,16)+30;
        Slab(x+22,y-18,tw,32,tabFill,10,3,3);
        D(x+22,y-20,tw,32,tab,16,Dark(tabFill)?"ffffff":cLine,1);
    }
    void IconSquare(float x,float y,float s,string fill,string glyph){
        Slab(x,y,s,s,fill,s*.24f,3,3);
        Glyph(glyph,x+s*.22f,y+s*.22f,s*.56f,cLine,fill);
    }
    // App art from the phone atlas (six painted icons) cropped into a rounded slot.
    void AppArt(float x,float y,float s,int index){
        GUI.DrawTextureWithTexCoords(new Rect(x,y,s,s),appArt,new Rect((index%3)/3f+.02f,.5f-index/3*.5f+.03f,.293f,.44f));
    }
    (string col,string label) Rarity(Find o){
        if(o.Watch)return !o.checkedOut?(cBerry,"Possibly fake"):o.grade>=500?(cSun,"Original"):(cBerry,"Replica");
        int p=list[o.kind].price;
        return p>=250?(cSun,"Valuable"):p>=140?(cGrape,"Good"):(cSky,"Decent");
    }
    static string Category(Find o){
        string t=list[o.kind].type;
        return t=="watch"?"Shiny":t=="guitar"||t=="amp"?"Music":t=="drill"||o.kind==1?"Tools":o.kind==11?"Weird":"Electronics";
    }
    static string Title(Find o){
        string k=Kind(o);
        return Brand(o)+(k.Length>0?" "+char.ToUpperInvariant(k[0])+k.Substring(1):"");
    }
}
