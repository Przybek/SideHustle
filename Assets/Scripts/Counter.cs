using UnityEngine;
using System.Linq;
using static Scenery;
using static TownState;
using static Goods;

// Conversations with locals and shop clerks, and the trade screen used for crates,
// the truck bed, Pine Street Pawn, the workbench and the bag.
public partial class Harbor {
    void Other(){
        if (page == "lot") LotOffer();
        else if (page == "neighbor") NeighborDialog();
        else if (page == "store") Store();
        else if (page == "chat") Chat();
    }
    void LotOffer(){
        Dialogue(Names.Lot, "For sale  ·  "+Borough.Area(Lot), state.wallet >= LotPrice
            ? "A flat 19 by 19 metre plot with a harbor breeze. Build a cabin, set up a workbench and add a shed for six extra bag slots."
            : "A flat 19 by 19 metre plot with a harbor breeze. The sign says cash only. You need " + Cash(LotPrice - state.wallet) + " more.");
        InfoCard("FOR SALE", cBerry);
        float ox = 884, oy = InfoTop();
        Slab(ox + 330, oy + 22, 122, 122, cPink, 18, 3, 4);
        AppArt(ox + 334, oy + 26, 114, 4);
        D(ox + 26, oy + 18, 300, 64, Cash(LotPrice), 54, cLeafDk);
        B(ox + 28, oy + 78, 290, 24, Borough.Area(Lot)+"  ·  19 × 19 m", 16, cMuted);
        float cx = ox + 26;
        Chip(ref cx, oy + 116, "Craft", false, 14, cSun, false, false);
        Chip(ref cx, oy + 116, "Repair", false, 14, cTeal, false, false);
        Chip(ref cx, oy + 116, "Store", false, 14, cSky, false, false);
        Note(ox + 26, oy + 158, 300, state.wallet >= LotPrice ? "cash only. you have it." : "need " + Cash(LotPrice - state.wallet) + " more", 16, cBerry, -2);
        if (Choice("Buy "+Names.Lot, Cash(LotPrice), state.wallet >= LotPrice, KeyCode.E)){ Request("lot"); ScreenPage(""); }
        if (Choice("Not today")) ScreenPage("");
    }
    void Store(){
        int k = selected;
        Meet(DeskCode(k));
        if (k >= FirstDesks){ ShopPage(k); return; }
        string[] first = {state.satchel ? "Bag equipped" : "Field bag", state.rack ? "Rack installed" : "Cargo rack", "Deposit all", "Sleep till morning", "Remix the radio", "Repair one item", "Sell three items"};
        string[] firstCost = {state.satchel ? "" : "$135", state.rack ? "" : "$280", Cash(state.wallet), "$50", "$22", "$32", "+$110"};
        string[] second = {"Surplus box", "Respray", "Withdraw all", "", "Trade audio", "", ""};
        string[] secondCost = {"$65", "$45", Cash(state.bank), "", "2x value", "", ""};
        string[] facts = {"Field bag: three more slots.\nSurplus box: one used item, three a day.", "Rack: four more items in the bed.\nRespray: next body color.", "Savings earn 1% at midnight.",
            "Sleep until 8 AM. Free crates restock overnight.", "Remix changes the radio station. Trade pays double for one music item.", "Restores the first worn item in your bag to 100%.",
            "Takes three items off a truck parked within 18 m. $110 bonus."};
        Dialogue(who.name, StoreNames[k] + "  ·  " + (k == 2 ? "Savings " + Cash(state.bank) : k == 4 ? "Now playing " + Tracks[state.radioMode] : "Counter"), quote);
        InfoCard(StoreNames[k].ToUpperInvariant(), cTeal);
        float ox = 884, oy = InfoTop();
        Round(ox + 24, oy + 24, 140, 140, cLine, 20);
        Round(ox + 27, oy + 27, 134, 134, cTile, 17);
        Icon(ox + 33, oy + 33, 122, new[]{-1, 9, 6, 11, 3, 1, -1}[k]);
        B(ox + 190, oy + 20, 260, 22, k == 2 ? "Cash  /  savings" : "Your cash", 15, cMuted);
        D(ox + 190, oy + 40, 270, 44, Cash(state.wallet) + (k == 2 ? "  /  " + Cash(state.bank) : ""), k == 2 ? 26 : 36, cLeafDk);
        Txt(ox + 190, oy + 92, 270, 90, facts[k], 15, "4a4050", roundFont, 3, true);
        if (chatMode == 1){ if (TalkChoices("Back to business")){ chatMode = 0; Speak(Next("pitch")); } return; }
        bool owned = k == 0 && state.satchel || k == 1 && state.rack;
        soldKey = "";
        if (Choice(first[k], firstCost[k], !owned, KeyCode.E)) Request("shop", 0);
        if (second[k] != "" && Choice(second[k], secondCost[k])) Request("shop", 1);
        if(Choice("Talk to "+who.name,FavourTag())){chatMode=1;if(FavourTag()=="")Speak(Next("talk"));reacting=FavourTag()=="";}
        if (k == 6 && Choice("Storage unit auction", state.AuctionOpen ? (3 - Enumerable.Range(0, 3).Count(state.LotGone)) + " left today" : "from 8 AM", state.AuctionOpen)){ lotPhase = 0; ScreenPage("auction"); return; }
        if (Choice("Leave")) Farewell();
    }

    // ---------- trade screen ----------
    static string Brand(Find o){ var p = o.Name.Split('/'); return p[0].Trim(); }
    static string Kind(Find o){ var p = o.Name.Split('/'); return p.Length > 1 ? p[1].Trim() : ""; }
    string Flavor(Find o){
        if (o.Watch) return o.checkedOut
            ? (o.grade < 500 ? Names.Pawn+" checked the serial. The movement is a cheap copy. Still ticks." : "Certified original. The serial matches the 1968 run. Handle with gloves.")
            : "Heavy, ticking, no papers. Could be a fortune or $35 of brass. "+Names.Pawn+" checks serials for $150.";
        string type = list[o.kind].type;
        string line = type switch {
            "radio" => "Warm tubes, sticky dial. Collectors love the old Trellis badge.",
            "case" => "Scuffed corners, solid latches. Someone kept it for decades.",
            "camera" => "Film door still clicks. Check the lens for fungus before selling.",
            "guitar" => "Needs strings and a little love. "+Names.Records+" pays double for music gear.",
            "tv" => "Heavy as a fridge. Fits two in the truck bed, not in your bag.",
            "fan" => "Spins up with a rattle. Easy money after a quick fix.",
            "phone" => "Cracked case, clean screen. Phones move fast at "+Names.Pawn+".",
            "amp" => "Hums at idle, roars at seven. Musicians in town are always hunting these.",
            "drill" => "Battery holds a charge. Contractors around Oak Heights buy tools.",
            _ => "Used, honest, sellable."};
        if (o.wear < 100 && !o.Watch && o.wear < 60) line += " A workbench repair would lift the price.";
        if (o.repaired) line = "Freshly restored. " + line;
        return line;
    }
    // ---------- stash screen: bag, crates, truck bed, Pine Street Pawn and the workbench ----------
    int stashFilter;
    static readonly string[] Filters = {"All", "Electronics", "Music", "Tools", "Shiny"};
    static bool InFilter(Find o, int f) => f == 0 || Category(o) == Filters[f] || f == 3 && Category(o) == "Weird";
    void Stash(){
        bool pawn = page == "pawn", repair = page == "bench", bed = page == "bed", search = page == "search", mine = page == "bag";
        bool near = state.InPawnZone;
        Backdrop();
        Header(mine);
        var top = state.finds.Where(x => search ? x.source == selected + 1 : x.bag).Where(x => InFilter(x, stashFilter))
            .OrderByDescending(x => x.Price).ToList();
        bool showLow = search || bed || mine || pawn;
        var low = !showLow ? new System.Collections.Generic.List<Find>() : state.finds.Where(x => search ? x.bag : x.cargo).OrderByDescending(x => x.Price).ToList();
        bool lowLocked = pawn && !near;
        int topSlots = search ? Mathf.Max(6, Mathf.CeilToInt(top.Count / 6f) * 6) : state.Capacity;
        topSlots = Mathf.Min(18, Mathf.Max(topSlots, top.Count));
        int lowSlots = search ? state.Capacity : state.CargoMax;
        int n = top.Count + low.Count;
        if (pick >= n) pick = Mathf.Max(0, n - 1);

        // keyboard: arrows or WASD walk the grid, then drop into the strip below
        if (Press(KeyCode.RightArrow) || Press(KeyCode.D)) pick = Mathf.Min(n - 1, pick + 1);
        if (Press(KeyCode.LeftArrow) || Press(KeyCode.A)) pick = Mathf.Max(0, pick - 1);
        if (Press(KeyCode.DownArrow) || Press(KeyCode.S)){
            if (pick < top.Count){ int np = pick + 6; pick = np < top.Count ? np : low.Count > 0 ? top.Count + Mathf.Min(pick % 6, low.Count - 1) : pick; }
        }
        if (Press(KeyCode.UpArrow) || Press(KeyCode.W)){
            if (pick >= top.Count){ if (top.Count > 0) pick = Mathf.Min(top.Count - 1, (top.Count - 1) / 6 * 6 + (pick - top.Count) % 6); }
            else if (pick >= 6) pick -= 6;
        }
        if (!search && Press(KeyCode.F)){ stashFilter = (stashFilter + 1) % Filters.Length; pick = 0; }

        float cx = 176, cy = 132 + 18 * (1 - EaseIn), cw = 1088, ch = 622;
        Slab(cx, cy, cw, ch, cCream, 26, 4, 8);
        float lx = cx + 34;
        string title = search ? BinNames[selected] : bed ? "Truck Bed" : pawn ? Names.Pawn : repair ? "Workbench" : "Your Backpack";
        string sub = search ? "Free to take  ·  restocks at midnight"
            : bed ? "Load it up, then drive it to "+Names.Pawn
            : pawn ? "Special order: " + Title(new Find{kind = state.job}) + "  ·  pays " + Cash(state.Reward)
            : repair ? "Back to 100% for $15 an item"
            : Driving ? "Everything you carry  ·  park to drop things" : "Everything you carry";
        string tint = search ? cOrange : bed ? cTeal : pawn ? cSun : repair ? cSky : cGrape;
        IconSquare(lx, cy + 28, 52, tint, search ? "box" : bed ? "truck" : pawn ? "tag" : repair ? "wrench" : "bag");
        D(lx + 70, cy + 20, 420, 46, title, 36);
        B(lx + 72, cy + 62, 480, 22, sub, 15, cMuted);
        int used = state.BagCount, cap = state.Capacity;
        D(lx + 440, cy + 22, 120, 26, "Bag", 17);
        D(lx + 530, cy + 22, 120, 26, used + " / " + cap, 17, cLine, 2);
        Meter(lx + 440, cy + 54, 210, 16, used / (float)cap, used >= cap ? cBerry : used >= cap - 1 ? cSun : cLeaf);
        if (used >= cap) Note(lx + 470, cy + 74, 190, "your back hurts", 14, cBerry, -3, 2);

        float fx = lx;
        if (!search) for (int i = 0; i < Filters.Length; i++) if (Chip(ref fx, cy + 98, Filters[i], stashFilter == i, 16)){ stashFilter = i; pick = 0; }
        else if (search) Chip(ref fx, cy + 98, top.Count + (top.Count == 1 ? " thing" : " things") + " inside", true, 16, cSun, false, false);

        if (pawn){
            string tag = FavourTagOf(People.Of("abe"));
            if (ToonBtn(lx + 478, cy + 94, 172, 38, tag == "" ? "Talk to Abe" : tag == "ready" ? "Abe's favor" : "Abe needs you", tag == "" ? cCream : cSun, 16, KeyCode.T, "T")){ TalkTo(HaggleCodeOf(0)); return; }
        }
        bool primary = false;
        float gy = cy + 154, s = 88, gap = 20;
        for (int i = 0; i < topSlots; i++){
            float tx = lx + i % 6 * (s + gap), ty = gy + i / 6 * (s + gap);
            Find o = i < top.Count ? top[i] : null;
            var r = new Rect(tx, ty, s, s);
            bool over = o != null && Over(r);
            Tile(tx, ty, s, o, o != null && pick == i, over);
            if (o != null && GUI.Button(r, "", GUIStyle.none)){ if (pick == i) primary = true; else pick = i; Sound(); }
        }
        int rows = Mathf.CeilToInt(topSlots / 6f);
        float ly = gy + rows * (s + gap) - 4;
        float legend = lx;
        foreach (var (col, name) in new[]{(cSky, "Decent"), (cGrape, "Good"), (cSun, "Valuable"), (cBerry, "Possibly fake")}){
            Dot(legend + 8, ly + 12, 13, col, 2.5f);
            B(legend + 22, ly, 140, 24, name, 14, cMuted);
            legend += 34 + Wd(name, 14, roundFont);
        }
        if (n == 0 || top.Count == 0 && !search){
            string empty = search ? "Picked clean. New finds land at midnight."
                : stashFilter > 0 ? "No " + Filters[stashFilter].ToLower() + " in here. Press F for the next filter."
                : bed || mine || repair || pawn ? "Bag's empty. Free crates are marked on the map." : "";
            if (empty != "") Note(lx + 8, ly + 48, 600, empty, 20, cMuted, -2);
        }

        if (showLow){
            float sy = cy + ch - 128;
            Dashed(lx, sy, 650, 3, Lift(cMuted, .35f), 10, 7, 2.5f);
            D(lx, sy + 12, 300, 30, search ? "Your Bag" : "Truck Bed", 22);
            float lw = Wd(search ? "Your Bag" : "Truck Bed", 22);
            string note = search ? (used >= cap ? "the bag is full" : (cap - used) + " slots free")
                : lowLocked ? "park out front to sell these"
                : state.Bulk.Any() ? "plus " + string.Join(", ", state.Bulk.Select(h => TownState.Heavies[h.kind].name.ToLowerInvariant()).Take(2)) + " " + Cash(state.Bulk.Sum(TownState.BulkValue))
                : low.Count == 0 ? "empty. press G at the tailgate" : low.Count >= 4 ? "pawn adds $75 for 4+" : "drive gently. please.";
            Note(lx + lw + 16, sy + 14, 300, note, 14, lowLocked ? cBerry : cMuted, -3);
            float ts = Mathf.Clamp((650 - (lowSlots - 1) * 14) / (float)lowSlots, 34, 60);
            for (int i = 0; i < lowSlots; i++){
                float tx = lx + i * (ts + 14), ty = sy + 52;
                Find o = i < low.Count ? low[i] : null;
                int idx = top.Count + i;
                var r = new Rect(tx, ty, ts, ts);
                bool over = o != null && Over(r);
                Tile(tx, ty, ts, o, o != null && pick == idx, over, lowLocked);
                if (o != null && GUI.Button(r, "", GUIStyle.none)){ if (pick == idx) primary = true; else pick = idx; Sound(); }
            }
            if (pawn && near && (low.Count > 0 || state.Bulk.Any()))
                if (ToonBtn(lx + 430, sy + 16, 220, 36, "Sell load " + Cash(state.BedValue), cSun, 16, KeyCode.G, "G")) Request("sellbed");
            if (bed && state.BagCount > 0)
                if (ToonBtn(lx + 450, sy + 16, 200, 36, "Load whole bag", cSun, 16, KeyCode.G, "G")) Request("loadall");
        }

        Find item = n > 0 ? (pick < top.Count ? top[pick] : low[pick - top.Count]) : null;
        bool inLow = item != null && pick >= top.Count;
        float dx = cx + 716, dy = cy + 24, dw = 348, dh = ch - 48;
        Slab(dx, dy, dw, dh, cPaper, 20, 3, 0);
        if (item == null){
            Glyph(search ? "box" : "bag", dx + dw / 2 - 40, dy + 150, 80, Lift(cMuted, .45f), cPaper);
            D(dx, dy + 250, dw, 40, "Nothing picked", 24, cMuted, 1);
            B(dx + 30, dy + 290, dw - 60, 60, "Click a tile or use the arrow keys.", 15, cMuted, 1);
        } else Inspect(item, dx, dy, dw, dh, pawn, inLow);

        // actions
        var acts = new System.Collections.Generic.List<(string label, string fill, KeyCode key, string cap, string glyph, int op)>();
        if (item != null){
            if (search && !inLow) acts.Add(("Take", cLeaf, KeyCode.E, "E", "bag", 1));
            if (mine && !inLow){
                acts.Add(("Hold", cCream, KeyCode.R, "R", "search", 2));
                acts.Add(("Sell", cLeaf, KeyCode.T, "T", "tag", 3));
                if (!Driving) acts.Add(("Drop", cBerry, KeyCode.G, "G", "drop", 4));
            }
            if (mine && inLow) acts.Add(("Find truck", cCream, KeyCode.T, "T", "pin", 5));
            if (bed) acts.Add((inLow ? "Unload" : "Load", cLeaf, KeyCode.E, "E", inLow ? "bag" : "truck", 6));
            if (pawn && !(inLow && lowLocked)){
                acts.Add(("Sell " + Cash(item.Price), cLeaf, KeyCode.E, "E", "tag", 7));
                if (item.kind != state.job || item.Watch) acts.Add(("Bargain", cGrape, KeyCode.H, "H", "chat", 11));
                if (item.kind == state.job) acts.Add(("Order " + Cash(state.Reward), cSun, KeyCode.O, "O", "clip", 8));
                if (item.Watch && !item.checkedOut) acts.Add(("Verify $150", cGrape, KeyCode.V, "V", "search", 9));
            }
            if (repair && !inLow) acts.Add(("Repair $15", cLeaf, KeyCode.E, "E", "wrench", item.Watch || item.wear >= 100 ? -10 : 10));
        }
        if (acts.Count > 0){
            float bw = (dw - 36 - (acts.Count - 1) * 14) / acts.Count, bx = dx + 18, by = dy + dh - 82;
            foreach (var a in acts){
                bool enabled = a.op > 0;
                bool hit = ToonBtn(bx, by, bw, 64, a.label, a.fill, acts.Count > 2 ? 16 : 18, a.key, a.cap, enabled, a.glyph);
                if (!hit && enabled && primary && a.key == KeyCode.E){ hit = true; Sound(); }
                if (hit) StashAct(a.op, item);
                bx += bw + 14;
            }
        }
        // key bar
        var keys = new System.Collections.Generic.List<string>{"WASD", "Pick"};
        if (!search){ keys.Add("F"); keys.Add("Filter"); }
        if (search){ keys.Add("T"); keys.Add("Find truck"); }
        keys.Add("Esc"); keys.Add("Close");
        int k = KeyBar(24, 762, keys.ToArray());
        if (search && (k == 1 || Press(KeyCode.T))) Track("Pickup", state.truck);
        if (!search && k == 1){ stashFilter = (stashFilter + 1) % Filters.Length; pick = 0; }
        if (k == keys.Count / 2 - 1) ScreenPage("");
    }
    void StashAct(int op, Find item){
        switch (op){
            case 1: Request("take", item.id); break;
            case 2: HoldItem(item.id); holstered = false; ScreenPage(""); break;
            case 3: Track(Names.Pawn, Pawn); Toast(Names.Pawn+" buys it. Waypoint set."); break;
            case 4:
                var front = pos + Quaternion.Euler(0, yaw, 0) * Vector3.forward * 1.35f;
                Request("drop", item.id, Physics.Linecast(pos + Vector3.up, front + Vector3.up) ? pos : front); break;
            case 5: Track("Pickup", state.truck); break;
            case 6: Request(item.cargo ? "unload" : "load", item.id); break;
            case 7: Request("sell", item.id); break;
            case 8: Request("job", item.id); break;
            case 9: Request("verify", item.id); break;
            case 10: Request("fix", item.id); break;
            case 11: OpenHaggle(0, item.id); break;
        }
    }
    void Inspect(Find o, float dx, float dy, float dw, float dh, bool pawn, bool inLow){
        Round(dx + 18, dy + 22, dw - 36, 158, cLine, 16);
        Round(dx + 21, dy + 25, dw - 42, 152, cTile, 13);
        float bobY = 2 * Mathf.Sin(Time.unscaledTime * 2.2f);
        Icon(dx + dw / 2 - 70, dy + 30 + bobY, 140, o.kind);
        var m = Tilt(-3, dx + dw / 2, dy + 18);
        Round(dx + dw / 2 - 48, dy + 8, 96, 22, "f6e38a", 3, .93f);
        GUI.matrix = m;
        D(dx + 20, dy + 188, dw - 40, 36, Title(o), Title(o).Length > 18 ? 24 : 28);
        float chipX = dx + 20;
        var (rc, rl) = Rarity(o);
        Chip(ref chipX, dy + 228, rl, false, 13, rc, false, false);
        Chip(ref chipX, dy + 228, Category(o), false, 13, cSky, false, false);
        if (o.Watch && !o.checkedOut) Chip(ref chipX, dy + 228, "Unverified", false, 13, cPaper, true, false);
        else if (o.repaired) Chip(ref chipX, dy + 228, "Restored", false, 13, cTeal, false, false);
        Txt(dx + 20, dy + 264, dw - 40, 66, Flavor(o), 14, "4a4050", roundFont, 3, true);
        float ry = dy + 334;
        if (o.Watch){
            D(dx + 20, ry, 160, 24, "Authenticity", 16);
            string v = !o.checkedOut ? "Unknown  ·  get it checked" : o.grade >= 500 ? "Certified original" : "Replica";
            D(dx + 150, ry, dw - 170, 24, v, 15, !o.checkedOut ? cGrape : o.grade >= 500 ? cLeafDk : cBerry, 2);
            B(dx + 20, ry + 30, dw - 40, 22, o.source > 0 ? "Found at " + BinNames[o.source - 1] : o.cargo ? "In the truck bed" : "In your bag", 14, cMuted);
        } else {
            D(dx + 20, ry, 160, 24, "Condition", 16);
            D(dx + 160, ry, dw - 180, 24, o.wear + "%", 16, cLine, 2);
            Meter(dx + 20, ry + 30, dw - 40, 14, o.wear / 100f, o.wear >= 75 ? cLeaf : o.wear >= 45 ? cSun : cBerry);
        }
        bool order = pawn && o.kind == state.job;
        float vy = ry + 64;
        Round(dx + 16, vy, dw - 32, 58, cLine, 14);
        Round(dx + 19, vy + 3, dw - 38, 52, "ffffff", 12);
        D(dx + 34, vy, 140, 58, order ? "Order pays" : "Est. Value", 17);
        string value = o.Watch && !o.checkedOut ? "$35 – $4,800" : Cash(order ? state.Reward : o.Price);
        D(dx + 150, vy - 1, dw - 186, 58, value, value.Length > 8 ? 24 : 30, cLeafDk, 2);
        string note = o.Watch && !o.checkedOut ? Names.Pawn+" pays $120 unchecked"
            : order ? "special order! +35%"
            : !o.Watch && o.wear < 60 ? "fixed up: " + Cash(list[o.kind].price)
            : inLow && pawn && !state.InPawnZone ? "park out front first"
            : "pawn pays this, cash";
        Note(dx + 20, vy + 62, dw - 40, note, 14, cBerry, -2, 2);
    }
}
