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

    // ---------- cash with a rolling counter and a floating delta ----------
    TownState cashOwner; float shownCash; int lastCash, cashDelta; float deltaAt = -9;
    void CashCorner(){
        if (cashOwner != state){ cashOwner = state; shownCash = lastCash = state.wallet; cashDelta = 0; }
        if (state.wallet != lastCash){ cashDelta = state.wallet - lastCash; lastCash = state.wallet; deltaAt = Time.unscaledTime; }
        if (Event.current.type == EventType.Repaint)
            shownCash = Mathf.MoveTowards(shownCash, state.wallet, Mathf.Max(40, Mathf.Abs(state.wallet - shownCash) * 5) * Time.unscaledDeltaTime);
        float pop = 1 - Ease(deltaAt, 4);
        ShadowText(1060, 19 - 4 * pop, 346, 53, Cash(Mathf.RoundToInt(shownCash)), 43 + Mathf.RoundToInt(5 * pop), cashDelta > 0 && pop > 0 ? "e9ffe8" : "fff5cf");
        float age = Time.unscaledTime - deltaAt;
        if (cashDelta != 0 && age < 1.9f){
            string s = (cashDelta > 0 ? "+" : "-") + Cash(Mathf.Abs(cashDelta));
            ShadowText(1060, 66 - age * 12, 346, 34, s, 27, cashDelta > 0 ? mint : coral);
        }
    }

    // ---------- notifications ----------
    void Notice(){
        if (!(Time.unscaledTime < toastUntil && inGame && notice != "")) return;
        float left = toastUntil - Time.unscaledTime;
        float show = Mathf.SmoothStep(0, 1, Mathf.Min(left, 2.55f - left) * 6);
        bool sale = notice.StartsWith("Sold") || notice.Contains("returned") || notice.StartsWith("Paid");
        bool bad = notice.StartsWith("Need") || notice.StartsWith("Cannot") || notice.Contains("full") || notice.StartsWith("Buy ");
        float w = Mathf.Min(Measure(notice, 19, false) + 82, 760), x = 720 - w / 2, y = 22 - 70 * (1 - show);
        Round(x, y + 4, w, 50, "05080e", 25, .45f);
        Round(x, y, w, 50, ink, 25, .96f);
        Disc(x + 26, y + 25, 32, sale ? mint : bad ? coral : yellow, sale ? "$" : "!", 20, ink);
        T(x + 52, y, w - 66, 50, notice, 19, foam);
    }

    // ---------- dialogue ----------
    int choiceCount; float choiceY;
    void Dialogue(string who, string role, string quote){
        Shade(new Rect(0, 380, 1440, 430), false);
        float e = EaseIn, y = 478 + 18 * (1 - e);
        string name = who.ToUpperInvariant();
        float w = Decal(120, y, name, 34, yellow, ink, -2.5f);
        ShadowText(120 + w + 28, y + 9, 640, 34, role.ToUpperInvariant(), 19, mint, 0);
        string shown = Typed(quote);
        var area = new Rect(118, y + 66, 760, 98);
        Say(area.x, area.y, area.width, area.height, shown, 25);
        if (shown.Length < quote.Length && (Press(KeyCode.Space) || GUI.Button(area, "", GUIStyle.none))) typedStart = -99;
        choiceCount = 0; choiceY = 650;
    }
    bool Choice(string text, string detail = "", bool enabled = true, KeyCode extra = KeyCode.None){
        int i = ++choiceCount;
        float y = choiceY + (i - 1) * 45, x = 120 + 14 * i * (1 - EaseIn);
        var r = new Rect(x - 12, y, 780, 42);
        bool over = enabled && Over(r);
        if (over) Round(x - 12, y + 1, 780, 40, "000000", 8, .3f);
        float kw = KeyCap(x, y + 6, i.ToString(), enabled && (over || i == 1));
        string col = !enabled ? "8b909a" : over ? yellow : foam;
        ShadowText(x + kw + 14, y, 560, 42, text, 23, col, 0);
        if (detail != "") ShadowText(x + kw + 14 + Measure(text, 23, true) + 22, y, 300, 42, detail, 21, enabled ? mint : "8b909a", 0);
        bool hit = enabled && (GUI.Button(r, "", GUIStyle.none) || Press(KeyCode.Alpha1 + i - 1) || Press(KeyCode.Keypad1 + i - 1) || extra != KeyCode.None && Press(extra));
        if (hit) Sound();
        return hit;
    }
    // Taped index card on the right of a conversation: job, product or lot details.
    void CardFrame(float x, float y, float w, float h, float angle){
        Round(x + 7, y + 10, w, h, "05080e", 8, .4f);
        Round(x, y, w, h, paper, 8);
        RectF(x, y, w, 6, orange);
        Round(x + w / 2 - 52, y - 13, 104, 26, "f4df8e", 3, .9f);
    }

    // ---------- pause ----------
    void PauseMenu(){
        Shade(new Rect(0, 0, 850, 810), true);
        float x = 66 - 28 * (1 - EaseIn);
        T(x, 70, 560, 42, "PINEBAY    /    DAY " + state.day + "    •    " + state.Clock, 21, yellow, true);
        T(x - 4, 106, 570, 95, Online ? "CREW MENU" : "PAUSED", 81, foam, true);
        T(x, 205, 600, 32, Online ? "The crew is still playing." : Borough.Area(pos) + "     /     " + Cash(state.wallet), 21, foam);
        if (Press(KeyCode.UpArrow) || Press(KeyCode.W)) pauseIndex = (pauseIndex + 3) % 4;
        if (Press(KeyCode.DownArrow) || Press(KeyCode.S)) pauseIndex = (pauseIndex + 1) % 4;
        for (int i = 0; i < 4; i++){
            string label = i == 0 ? "RESUME" : i == 1 ? "SETTINGS" : i == 2 ? (mute ? "UNMUTE" : "MUTE") : (client ? "LEAVE TOWN" : "SAVE & QUIT TO TITLE");
            var r = new Rect(x, 285 + i * 61, 460, 57);
            var ev = Event.current;
            if ((ev.type == EventType.MouseMove || ev.type == EventType.MouseDown) && r.Contains(ev.mousePosition)) pauseIndex = i;
            bool picked = pauseIndex == i;
            float shift = picked ? 43 * Ease(openedAt + .05f, 9) : 16;
            if (picked){ RectF(x, r.y + 10, 5, 37, yellow); T(x + 15, r.y, 24, 57, ">", 33, yellow, true); }
            T(x + Mathf.Max(16, shift), r.y, 418, 57, label, picked ? 41 : 35, picked ? yellow : foam, true);
            if (GUI.Button(r, "", GUIStyle.none) || picked && (Press(KeyCode.Return) || Press(KeyCode.KeypadEnter) || Press(KeyCode.E))){
                Sound();
                if (i == 0) ScreenPage("");
                if (i == 1) ScreenPage("controls");
                if (i == 2) ToggleSound();
                if (i == 3) ExitTown();
                return;
            }
        }
        if (server != null) T(x, 545, 580, 60, address + "    PIN " + code + "    /    " + (peers.Count + 1) + " of 4", 20, mint, true);
        T(x, 633, 600, 33, "WASD    Move      Shift    Sprint      Space    Jump / brake", 17, foam);
        T(x, 665, 610, 33, "E    Use      F    Ride      G    Load      Tab    Phone      M    Map", 17, foam);
        T(x, 697, 610, 33, "I    Bag      Q    Cycle      H    Stow      B    Build      F11    Fullscreen", 17, foam);
        float hx = x;
        if (Hint(ref hx, 748, "ESC", "Back to town")) ScreenPage("");
    }
}
