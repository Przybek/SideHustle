using UnityEngine;
using static Scenery;
using static Goods;

// Pinebay street UI kit. No modal boxes: content sits on soft shades over the live world,
// every action shows its key, headers are stickers like the title screen.
public partial class Harbor {
    int pauseIndex, openedFrame, pick, tipShift;
    float openedAt, phoneAt, typedStart;
    string typedText = "";
    Texture2D shadeRamp, shadeRampV;

    // ---------- timing and input ----------
    float EaseIn => Mathf.SmoothStep(0, 1, (Time.unscaledTime - openedAt) * 7);
    float Ease(float since, float speed = 7) => Mathf.SmoothStep(0, 1, (Time.unscaledTime - since) * speed);
    // Keys are read once per frame on the Layout pass, never on OS key repeat,
    // and never on the frame or the first moments after a screen opened.
    bool Press(KeyCode key){
        if (Event.current.type != EventType.Layout) return false;
        if (Time.frameCount == openedFrame || Time.unscaledTime - openedAt < .14f) return false;
        return Input.GetKeyDown(key);
    }
    bool Over(Rect r) => r.Contains(Event.current.mousePosition);

    // ---------- drawing primitives ----------
    float Measure(string s, int size, bool bold){
        textStyle.font = bold ? titleFont : bodyFont; textStyle.fontSize = size; textStyle.wordWrap = false;
        float w = textStyle.CalcSize(new GUIContent(s)).x;
        textStyle.wordWrap = true; return w;
    }
    void Say(float x, float y, float w, float h, string s, int size, string col = foam, int align = 0){
        T(x + 1.5f, y + 2, w, h, s, size, ink, false, align);
        T(x, y, w, h, s, size, col, false, align);
    }
    // side: opaque at the left edge, fading right. Otherwise opaque at the bottom, fading up.
    // Two textures instead of a rotated matrix: RotateAroundPivot drifts under the scaled GUI matrix.
    void Shade(Rect bounds, bool side, bool flip = false){
        if (!shadeRamp){
            shadeRamp = new Texture2D(128, 1, TextureFormat.RGBA32, false){wrapMode = TextureWrapMode.Clamp};
            shadeRampV = new Texture2D(1, 128, TextureFormat.RGBA32, false){wrapMode = TextureWrapMode.Clamp};
            for (int i = 0; i < 128; i++){
                var c = C("0d1420");
                c.a = .97f * (1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.16f, 1, i / 127f)));
                shadeRamp.SetPixel(i, 0, c);
                shadeRampV.SetPixel(0, i, c);
            }
            shadeRamp.Apply(); shadeRampV.Apply();
        }
        GUI.DrawTextureWithTexCoords(bounds, side ? shadeRamp : shadeRampV, flip ? (side ? new Rect(1, 0, -1, 1) : new Rect(0, 1, 1, -1)) : new Rect(0, 0, 1, 1));
    }
    float KeyCap(float x, float y, string key, bool lit = true, float h = 30){
        int size = key.Length == 1 ? 19 : 15;
        float w = Mathf.Max(h, Measure(key, size, true) + 18);
        Round(x, y + 3, w, h, "05080e", 6, .6f);
        Round(x, y, w, h, lit ? yellow : foam, 6);
        Round(x + 3, y + h - 6, w - 6, 3, "000000", 2, .13f);
        T(x, y - 1, w, h, key, size, ink, true, 1);
        return w;
    }
    // A key cap followed by its action. Advances x so hints can be laid out in a row.
    bool Hint(ref float x, float y, string key, string label, KeyCode binding = KeyCode.None, bool lit = false, string col = foam){
        float kw = KeyCap(x, y, key, lit);
        string text = label.ToUpperInvariant();
        float lw = Measure(text, 19, true);
        var r = new Rect(x - 4, y - 5, kw + lw + 22, 40);
        bool over = Over(r);
        ShadowText(x + kw + 11, y - 4, lw + 8, 38, text, 19, over ? yellow : col, 0);
        x += kw + lw + 40;
        bool hit = GUI.Button(r, "", GUIStyle.none) || binding != KeyCode.None && Press(binding);
        if (hit) Sound();
        return hit;
    }
    // Sticker label in the title-screen style: thick ink outline, drop shadow, slight tilt.
    float Decal(float x, float y, string s, int size, string fill, string fg = ink, float angle = -2.5f, float pad = 18){
        float w = Measure(s, size, true) + pad * 2, h = size * 1.42f;
        var m = GUI.matrix;
        GUIUtility.RotateAroundPivot(angle, new Vector2(x + w / 2, y + h / 2));
        Round(x - 5, y + 2, w + 10, h + 10, "05080e", 10, .45f);
        Round(x - 5, y - 5, w + 10, h + 10, ink, 10);
        Round(x, y, w, h, fill, 6);
        T(x + pad, y + 1, w - pad * 2 + 6, h, s, size, fg, true);
        GUI.matrix = m;
        return w;
    }
    void Bar(float x, float y, float w, float h, float t, string fill, float back = .38f){
        Round(x, y, w, h, "05080e", h / 2, back);
        if (t > 0) Round(x, y, Mathf.Max(h, w * Mathf.Clamp01(t)), h, fill, h / 2);
    }
    string WearColor(int wear) => wear >= 75 ? mint : wear >= 45 ? yellow : coral;
    void Pips(float x, float y, int used, int max){
        for (int i = 0; i < max; i++) Round(x + i * 15, y, 11, 11, i < used ? yellow : foam, 3, i < used ? 1 : .3f);
    }
    string Typed(string s, float cps = 80){
        if (s != typedText){ typedText = s; typedStart = Time.unscaledTime; }
        int n = Mathf.Clamp(Mathf.FloorToInt((Time.unscaledTime - typedStart) * cps), 0, s.Length);
        return s.Substring(0, n);
    }

    void CashCorner()=>CashSticker(1412,22,30,false);

    // ---------- notifications ----------
    void Notice(){
        if(!(Time.unscaledTime<toastUntil&&inGame&&notice!=""))return;
        float left=toastUntil-Time.unscaledTime;
        float show=Mathf.SmoothStep(0,1,Mathf.Min(left,2.55f-left)*6);
        bool sale=notice.StartsWith("Sold")||notice.Contains("returned")||notice.StartsWith("Paid");
        bool bad=notice.StartsWith("Need")||notice.StartsWith("Cannot")||notice.Contains("full")||notice.StartsWith("Buy ");
        float w=Mathf.Min(Wd(notice,18,roundFont)+86,780),x=720-w/2;
        bool header=page=="shift"||page=="bag"||page=="phone"||IsApp(page)||page=="search"||page=="bed"||page=="pawn"||page=="bench";
        float top=header?116:24,y=top-80*(1-show);
        Slab(x,y,w,50,cCream,25,3.5f,5);
        Dot(x+27,y+25,30,sale?cLeaf:bad?cBerry:cSun,2.5f);
        if(sale)Glyph("cash",x+16,y+14,22,cLine,cLeaf);else D(x+12,y-1,30,50,"!",20,cLine,1);
        Txt(x+52,y,w-64,50,notice,18,cLine,roundFont,0,false);
    }

    // ---------- dialogue: speech card bottom left, choices and info card on the right ----------
    int choiceCount;float choiceY;
    int QuoteSize(string s){int size=23;while(size>16&&Wrapped(s,size,706).Count*size*1.24f>124)size--;return size;}
    void Dialogue(string who,string role,string quote){
        float e=EaseIn,y=562+40*(1-e);
        Slab(84,y,770,166,cCream,24,3.5f,7);
        float nw=Wd(who,28)+48;
        var m=Tilt(-3,104+nw/2,y-8);
        Slab(104,y-32,nw,50,cSun,15,3.5f,5);
        D(104,y-34,nw,50,who,28,cLine,1);
        GUI.matrix=m;
        float rx=104+nw+22;
        Chip(ref rx,y-22,role,false,14,cPaper,false,false);
        int mood=InTalk&&this.who!=null?state.Mood(MemoryOf(this.who,whoCode)):0;
        if(mood!=0){rx+=8;Chip(ref rx,y-22,Feelings[mood+3].word,false,14,Feelings[mood+3].fill,false,false);}
        string shown=Typed(quote);
        var area=new Rect(112,y+30,714,124);
        B(area.x,area.y,area.width,area.height,shown,QuoteSize(quote),cLine,3);
        if(shown.Length<quote.Length){
            if(Press(KeyCode.Space)||GUI.Button(area,"",GUIStyle.none))typedStart=-99;
        }else{
            float bob=3*Mathf.Sin(Time.unscaledTime*5);
            var tm=Tilt(45,812,y+140+bob);Round(806,y+134+bob,12,12,cMuted,2);GUI.matrix=tm;
        }
        choiceCount=0;choiceY=562;
    }
    bool Choice(string text,string detail="",bool enabled=true,KeyCode extra=KeyCode.None){
        int i=++choiceCount;
        float y=choiceY+(i-1)*58,x=884+30*(1-Ease(openedAt+i*.04f,7)),w=476,h=46;
        var r=new Rect(x,y,w,h);
        bool over=enabled&&Over(r);
        string f=!enabled?"e2d8c4":i==1?cSun:cCream;
        if(over)f=Lift(f,i==1?.25f:.45f);
        float lift=over?-2:0;
        Round(x-3.5f,y-3.5f+5,w+7,h+7,cShadow,19,.8f);
        Round(x-3.5f,y-3.5f+lift,w+7,h+7,cLine,19);
        Round(x,y+lift,w,h,Tone(f,.86f),16);Round(x,y+lift,w,h-4,f,16);
        float kw=KeyTag(x+12,y+10+lift,i.ToString(),26,i==1&&enabled?cCream:cSun);
        D(x+kw+26,y-2+lift,w-kw-150,h,text,19,enabled?cLine:"9a8f86");
        if(detail!=""){
            float dw=Wd(detail,17)+24;
            Round(x+w-dw-12,y+9+lift,dw,28,enabled?cLeaf:"b9ae9c",14);
            DOut(x+w-dw-12,y+7+lift,dw,28,detail,17,"ffffff",1,1.6f);
        }
        bool hit=enabled&&(GUI.Button(r,"",GUIStyle.none)||Press(KeyCode.Alpha1+i-1)||Press(KeyCode.Keypad1+i-1)||extra!=KeyCode.None&&Press(extra));
        if(hit)Sound();
        return hit;
    }
    // Info card above the choices: job, product or lot details. Returns the content origin.
    void CardFrame(float x,float y,float w,float h,float angle)=>TabCard(x,y,w,h,"DETAILS",cSky);
    void InfoCard(string tab,string tabFill,float h=196){TabCard(884,540-h-28,476,h,tab,tabFill);}
    float InfoTop(float h=196)=>540-h-28;

    // ---------- pause ----------
    void PauseMenu(){
        Backdrop(.55f);
        float e=EaseIn,y0=96+24*(1-e);
        var m=Tilt(-3,720,y0+40);
        DOut(420,y0,600,90,Online?"Crew Menu":"Paused",76,cSun,1,4);
        GUI.matrix=m;
        float cx=720;
        string info=Borough.Area(pos)+"  ·  Day "+state.day+"  ·  "+Clock12+"  ·  "+Cash(state.wallet);
        float iw=Wd(info,16,roundFont)+40;
        Slab(cx-iw/2,y0+104,iw,36,cPaper,18,3,4);
        Txt(cx-iw/2,y0+104,iw,36,info,16,cLine,roundFont,1,false);
        if(Online)B(cx-300,y0+146,600,28,"The crew is still playing.",15,cCream,1);
        if(Press(KeyCode.UpArrow)||Press(KeyCode.W))pauseIndex=(pauseIndex+5)%6;
        if(Press(KeyCode.DownArrow)||Press(KeyCode.S))pauseIndex=(pauseIndex+1)%6;
        string[] labels={"Resume",
            "Settings","Keys","Appearance",mute?"Unmute":"Mute",client?"Leave town":"Save & quit to title"};
        string[] fills={cSun,cCream,cCream,cCream,cCream,cBerry};
        for(int i=0;i<6;i++){
            float by=y0+176+i*62;
            var r=new Rect(cx-200,by,400,54);
            var ev=Event.current;
            if((ev.type==EventType.MouseMove||ev.type==EventType.MouseDown)&&r.Contains(ev.mousePosition))pauseIndex=i;
            bool picked=pauseIndex==i;
            bool clicked=ToonBtn(cx-200,by,400,54,labels[i],fills[i],23,KeyCode.None,null,true,null,picked);
            bool keyed=!clicked&&picked&&(Press(KeyCode.Return)||Press(KeyCode.KeypadEnter)||Press(KeyCode.E));
            if(keyed)Sound();
            if(clicked||keyed){
                if(i==0)ScreenPage("");
                if(i==1)ScreenPage("controls");
                if(i==2)ScreenPage("keys");
                if(i==3)OpenCreator(false);
                if(i==4)ToggleSound();
                if(i==5)ExitTown();
                return;
            }
        }
        if(server!=null){
            string host=address+"   PIN "+code+"   ·   "+(peers.Count+1)+" of 4";
            float hw=Wd(host,16,roundFont)+40;
            Slab(cx-hw/2,y0+560,hw,34,cTeal,17,3,4);
            Txt(cx-hw/2,y0+560,hw,34,host,16,cLine,roundFont,1,false);
        }
    }
    float KeyBarWidth(string[] pairs){
        float w=22;
        for(int i=0;i<pairs.Length;i+=2)w+=KeyTagWidth(pairs[i])+10+Wd(pairs[i+1],17)+24;
        return w;
    }
}
