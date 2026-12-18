using UnityEngine;
using System.Linq;
using static Scenery;
using static TownState;
using static Goods;

// Conversations with locals and shop clerks, and the trade screen used for crates,
// the truck bed, Pine Pawn, the workbench and the bag.
public partial class Harbor {
    static readonly string[] Clerks = {"Dee", "Marco", "Ms. Okafor", "Night clerk", "Vinnie", "Hank", "Rosa"};
    void Other(){
        if (page == "lot") LotOffer();
        else if (page == "neighbor") NeighborDialog();
        else if (page == "store") Store();
        else if (page == "chat"){
            int tip = (selected + tipShift) % tips.Length;
            Dialogue(locals[selected], "Local    /    " + Borough.Area(pos), tips[tip]);
            if (Choice("Got any other tips?")) tipShift++;
            if (Choice("See you around", "", true, KeyCode.E)){ tipShift = 0; ScreenPage(""); }
        }
    }
    void LotOffer(){
        Dialogue("Lot 07", "For sale    /    Harbor View", state.wallet >= LotPrice
            ? "A flat 19 by 19 metre plot with a harbor breeze. Build a cabin, set up a workbench and add a shed for six extra bag slots."
            : "A flat 19 by 19 metre plot with a harbor breeze. The sign says cash only. You need " + Cash(LotPrice - state.wallet) + " more.");
        CardFrame(950, 470, 380, 196, 2);
        T(976, 488, 330, 72, Cash(LotPrice), 62, teal, true);
        T(976, 560, 330, 30, "19 x 19 m    •    Residential", 19, ink);
        T(976, 592, 330, 30, "Freehold    •    Build anything", 19, ink);
        T(976, 624, 330, 30, "CRAFT    REPAIR    STORE", 18, orange, true);
        if (Choice("Buy Lot 07", Cash(LotPrice), state.wallet >= LotPrice, KeyCode.E)){ Request("lot"); ScreenPage(""); }
        if (Choice("Not today")) ScreenPage("");
    }
    void Store(){
        int k = selected;
        string[] lines = {
            "Field bag adds three slots. Surplus boxes hold one used item each, three a day. You never know what's inside.",
            "A bed rack hauls four more items. Respray cycles through five body colors if the teal gets old.",
            "Savings earn one percent at midnight. Cash in your pocket earns nothing but stories.",
            "Sleep until 8 AM. The whole crew rests and every free crate in town restocks.",
            "I can remix the radio, or take the first guitar, amp or speaker in your bag for double.",
            "Bring worn gear. I'll restore the first eligible item in your bag to full condition.",
            "Park within 18 metres. I'll take the first three items off your truck plus a $110 bonus."};
        string[] first = {state.satchel ? "Bag equipped" : "Field bag", state.rack ? "Rack installed" : "Cargo rack", "Deposit all", "Sleep till morning", "Remix the radio", "Repair one item", "Sell three items"};
        string[] firstCost = {state.satchel ? "" : "$135", state.rack ? "" : "$280", Cash(state.wallet), "$50", "$22", "$32", "+$110"};
        string[] second = {"Surplus box", "Respray", "Withdraw all", "", "Trade audio", "", ""};
        string[] secondCost = {"$65", "$45", Cash(state.bank), "", "2x value", "", ""};
        Dialogue(Clerks[k], StoreNames[k] + "    /    " + (k == 2 ? "Savings " + Cash(state.bank) : k == 4 ? "Now playing  " + Tracks[state.radioMode] : "Counter"), lines[k]);
        CardFrame(980, 470, 330, 196, 2);
        Icon(1000, 488, 150, new[]{-1, 9, 6, 11, 3, 1, -1}[k]);
        T(1160, 490, 140, 30, "YOUR CASH", 16, ink, true);
        T(1160, 516, 140, 44, Cash(state.wallet), 34, teal, true);
        T(1160, 566, 140, 26, k == 2 ? "SAVINGS" : "OPEN", 16, ink, true);
        T(1160, 590, 140, 40, k == 2 ? Cash(state.bank) : "9 – 9", 28, orange, true);
        bool owned = k == 0 && state.satchel || k == 1 && state.rack;
        if (Choice(first[k], firstCost[k], !owned, KeyCode.E)) Request("shop", 0);
        if (second[k] != "" && Choice(second[k], secondCost[k])) Request("shop", 1);
        if (Choice("Leave")) ScreenPage("");
    }

    // ---------- trade screen ----------
    static string Brand(Find o){ var p = o.Name.Split('/'); return p[0].Trim(); }
    static string Kind(Find o){ var p = o.Name.Split('/'); return p.Length > 1 ? p[1].Trim() : ""; }
    string Flavor(Find o){
        if (o.Watch) return o.checkedOut
            ? (o.grade < 500 ? "Pine Pawn checked the serial. The movement is a cheap copy. Still ticks." : "Certified original. The serial matches the 1968 run. Handle with gloves.")
            : "Heavy, ticking, no papers. Could be a fortune or $35 of brass. Pine Pawn checks serials for $150.";
        string type = list[o.kind].type;
        string line = type switch {
            "radio" => "Warm tubes, sticky dial. Collectors love the old Trellis badge.",
            "case" => "Scuffed corners, solid latches. Someone kept it for decades.",
            "camera" => "Film door still clicks. Check the lens for fungus before selling.",
            "guitar" => "Needs strings and a little love. Wave Records pays double for music gear.",
            "tv" => "Heavy as a fridge. Fits two in the truck bed, not in your bag.",
            "fan" => "Spins up with a rattle. Easy money after a quick fix.",
            "phone" => "Cracked case, clean screen. Phones move fast at Pine Pawn.",
            "amp" => "Hums at idle, roars at seven. Musicians in town are always hunting these.",
            "drill" => "Battery holds a charge. Contractors around Oak Heights buy tools.",
            _ => "Used, honest, sellable."};
        if (o.wear < 100 && !o.Watch && o.wear < 60) line += " A workbench repair would lift the price.";
        if (o.repaired) line = "Freshly restored. " + line;
        return line;
    }
    void Items(){
        bool pawn = page == "pawn", repair = page == "bench", bed = page == "bed", search = page == "search", mine = page == "bag";
        bool near = state.InPawnZone;
        string label = search ? BinNames[selected] : bed ? "Truck bed" : pawn ? "Pine Pawn" : repair ? "Workbench" : "Crew bag";
        var items = state.finds.Where(x => search ? x.source == selected + 1 : x.bag || x.cargo && (bed || pawn && near))
            .OrderByDescending(x => x.cargo).ThenByDescending(x => x.Price).ToList();
        RectF(0, 0, 1440, 810, "0d1420", .28f);
        Shade(new Rect(0, 0, 1000, 810), true);
        Shade(new Rect(860, 0, 580, 810), true, true);
        float e = EaseIn, sx = 70 - 26 * (1 - e);
        Decal(sx, 42, label.ToUpperInvariant(), 40, yellow, ink, -2);
        string sub = search ? "Free to take    /    restocks at midnight"
            : bed ? "Pickup bed    /    drive it to Pine Pawn"
            : pawn ? "Special order    /    " + list[state.job].name + "    " + Cash(state.Reward)
            : repair ? "Restores full condition    /    $15 per item"
            : "Everything you carry    /    " + (Driving ? "drop it once you park" : "drop items at your feet");
        ShadowText(sx, 112, 880, 30, sub.ToUpperInvariant(), 18, foam, 0);
        ShadowText(sx, 148, 50, 24, "BAG", 16, mint, 0);
        Pips(sx + 46, 155, state.BagCount, state.Capacity);
        float bx = sx + 46 + state.Capacity * 15 + 34;
        ShadowText(bx, 148, 50, 24, "BED", 16, mint, 0);
        Pips(bx + 46, 155, state.CargoCount, state.CargoMax);
        CashCorner();

        if (pick >= items.Count) pick = Mathf.Max(0, items.Count - 1);
        if (Press(KeyCode.W) || Press(KeyCode.UpArrow)) pick = Mathf.Max(0, pick - 1);
        if (Press(KeyCode.S) || Press(KeyCode.DownArrow)) pick = Mathf.Min(items.Count - 1, pick + 1);
        bool primary = false;
        const int rows = 6;
        int top = Mathf.Clamp(pick - 2, 0, Mathf.Max(0, items.Count - rows));
        if (items.Count == 0)
            Say(sx, 205, 540, 130, search ? "Picked clean. New finds land at midnight. Check GoMaps for other spots."
                : bed ? "The bed is empty. Press G at the tailgate to toss your bag in."
                : pawn ? (state.CargoCount > 0 && !near ? "Nothing in your bag. Park the pickup out front to sell the truckload." : "Nothing to sell. Search the free crates around town.")
                : "Your bag is empty. Free crates are marked on GoMaps.", 24);
        for (int i = top; i < Mathf.Min(items.Count, top + rows); i++){
            var o = items[i];
            float y = 198 + (i - top) * 72, x = sx;
            bool sel = i == pick;
            var r = new Rect(x - 8, y, 560, 64);
            bool over = Over(r);
            if (sel){ Round(x - 8, y + 4, 560, 64, "05080e", 8, .4f); Round(x - 8, y, 560, 64, yellow, 8); }
            else Round(x - 8, y, 560, 64, "0d1420", 8, over ? .85f : .6f);
            Round(x, y + 6, 52, 52, sel ? "fff3c4" : "263246", 7);
            Icon(x + 2, y + 8, 48, o.kind);
            T(x + 66, y + 3, 300, 32, Brand(o), 22, sel ? ink : foam, true);
            T(x + 66, y + 32, 200, 26, (o.cargo && !search ? "IN BED    " : "") + Kind(o).ToUpperInvariant(), 15, sel ? ink : sub, true);
            if (o.Watch) T(x + 262, y + 32, 140, 26, o.checkedOut ? (o.grade < 500 ? "REPLICA" : "ORIGINAL") : "UNVERIFIED", 15, sel ? "9c3b1c" : coral, true);
            else Bar(x + 268, y + 41, 110, 8, o.wear / 100f, sel ? teal : WearColor(o.wear), sel ? .18f : .4f);
            T(x + 384, y, 154, 64, Cash(o.Price), 27, sel ? ink : mint, true, 2);
            if (GUI.Button(r, "", GUIStyle.none)){ if (sel) primary = true; else pick = i; Sound(); }
        }
        if (items.Count > rows) ShadowText(sx, 630, 540, 30, (top > 0 ? "MORE ABOVE    " : "") + (top + rows < items.Count ? "+" + (items.Count - top - rows) + " MORE BELOW" : "") + "    /    W  S  TO BROWSE", 16, sub, 0);

        Find item = items.Count > 0 ? items[pick] : null;
        if (item != null) Inspect(item, pawn);

        float hx = sx;
        if (item != null){
            if (search){ if (Hint(ref hx, 752, "E", "Take", KeyCode.E, true) || primary) Request("take", item.id); }
            else if (bed){ if (Hint(ref hx, 752, "E", item.cargo ? "Unload to bag" : "Load into bed", KeyCode.E, true) || primary) Request(item.cargo ? "unload" : "load", item.id); }
            else if (pawn){
                if (Hint(ref hx, 752, "E", "Sell  " + Cash(item.Price), KeyCode.E, true) || primary) Request("sell", item.id);
                else if (item.kind == state.job && Hint(ref hx, 752, "O", "Fill order  " + Cash(state.Reward), KeyCode.O, false, mint)) Request("job", item.id);
                else if (item.Watch && !item.checkedOut && Hint(ref hx, 752, "V", "Verify serial  $150", KeyCode.V, false, mint)) Request("verify", item.id);
            } else if (repair){
                if (!item.Watch && item.wear < 100){ if (Hint(ref hx, 752, "E", "Repair  $15", KeyCode.E, true) || primary) Request("fix", item.id); }
                else ShadowText(hx, 748, 400, 38, item.Watch ? "WATCHES NEED A JEWELER" : "ALREADY IN TOP SHAPE", 19, sub, 0);
            } else if (!Driving && item.bag){
                if (Hint(ref hx, 752, "E", "Drop", KeyCode.E, true) || primary){
                    var front = pos + Quaternion.Euler(0, yaw, 0) * Vector3.forward * 1.35f;
                    Request("drop", item.id, Physics.Linecast(pos + Vector3.up, front + Vector3.up) ? pos : front);
                }
            }
        }
        float gx = sx;
        if (pawn && state.CargoCount > 0){
            if (near){ if (Hint(ref gx, 700, "G", "Sell truckload  " + Cash(state.CargoValue) + (state.CargoCount >= 4 ? "  + $75 bonus" : ""), KeyCode.G, false, yellow)) Request("sellbed"); }
            else ShadowText(gx, 696, 700, 38, "PARK THE PICKUP OUT FRONT TO SELL THE TRUCKLOAD", 18, coral, 0);
        }
        if (bed && state.BagCount > 0 && Hint(ref gx, 700, "G", "Load whole bag", KeyCode.G)) Request("loadall");
        if (search && Hint(ref gx, 700, "T", "Track pickup", KeyCode.T)) Track("Pickup", state.truck);
        if (mine && Hint(ref gx, 700, "T", "Track Pine Pawn", KeyCode.T)) Track("Pine Pawn", Pawn);
        float ex = 1250;
        if (Hint(ref ex, 752, "ESC", "Back")) ScreenPage("");
    }
    void Inspect(Find o, bool pawn){
        float e = EaseIn, dx = 700 + 36 * (1 - e);
        var m = GUI.matrix;
        GUIUtility.RotateAroundPivot(-3, new Vector2(dx + 150, 345));
        Round(dx + 9, 205, 300, 300, "05080e", 16, .4f);
        Round(dx, 195, 300, 300, paper, 16);
        Round(dx + 14, 222, 272, 258, "eadfc3", 10);
        Icon(dx + 26, 228, 248, o.kind);
        Disc(dx + 150, 209, 15, ink);
        Disc(dx + 150, 209, 7, "eadfc3");
        GUI.matrix = m;
        float tx = dx + 336, tw = 1390 - tx;
        ShadowText(tx, 186, tw, 50, Brand(o).ToUpperInvariant(), 42, foam, 0);
        ShadowText(tx, 234, tw, 30, Kind(o).ToUpperInvariant(), 21, mint, 0);
        if (o.Watch){
            ShadowText(tx, 278, tw, 26, "PROVENANCE", 16, sub, 0);
            ShadowText(tx, 300, tw, 36, o.checkedOut ? (o.grade < 500 ? "REPLICA" : "CERTIFIED ORIGINAL") : "UNVERIFIED SERIAL", 26, o.checkedOut && o.grade >= 500 ? mint : coral, 0);
        } else {
            ShadowText(tx, 278, tw, 26, "CONDITION", 16, sub, 0);
            Bar(tx, 310, tw - 70, 12, o.wear / 100f, WearColor(o.wear));
            ShadowText(tx + tw - 64, 296, 64, 36, o.wear + "%", 24, foam);
        }
        bool order = pawn && o.kind == state.job;
        ShadowText(tx, 348, tw, 26, order ? "SPECIAL ORDER PAYS" : "STREET VALUE", 16, sub, 0);
        ShadowText(tx, 370, tw, 66, Cash(order ? state.Reward : o.Price), 58, yellow, 0);
        Say(tx, 440, tw, 120, Flavor(o), 19);
        string from = o.source > 0 ? "FOUND AT  " + BinNames[o.source - 1].ToUpperInvariant() : o.cargo ? "RIDING IN THE TRUCK BED" : "IN YOUR BAG";
        ShadowText(tx, 566, tw, 26, from, 16, sub, 0);
    }
}
