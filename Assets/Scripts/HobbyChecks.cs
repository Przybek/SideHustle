using System.Collections;
using System.Linq;
using UnityEngine;
using static Scenery;
using static TownState;
using static UnityEngine.Mathf;

// Fishing, falling into water and metal detecting, played by a bot.
public partial class Harbor {
    IEnumerator HobbyChecks(){
        CoreStage();ScreenPage("");state.hour=14;LightWorld();state.wallet=2000;state.heavy.Clear();
        Teleport(Desks[8]);
        Request("stock",System.Array.FindIndex(Stock,s=>s.key=="rod"));Request("stock",System.Array.FindIndex(Stock,s=>s.key=="detector"));
        Must(state.Has(6)&&state.Has(7)&&state.wallet<2000&&state.wallet>1000,"hobby / rod and detector are for sale, "+state.wallet+" left");
        // ---------- casting from the pier ----------
        Teleport(V(-417.7f,.3f,92.6f));yaw=270;pitch=8;yield return Beats(.4f);var dry=pos;
        PickTool(6);yield return Beats(.5f);Must(gripKind==Rod,"fishing / rod in hand");
        SetRig(Rig.Charge);yield return Beats(.6f);yield return Shot("hobby_charge");Cast(.7f);yield return Beats(.25f);yield return Shot("hobby_cast");
        yield return Until(()=>rig!=Rig.Fly,5);Must(rig==Rig.Float&&Wet(lure),"fishing / the float lands on water "+lure+" "+rig);
        yield return Beats(.6f);yield return Shot("hobby_float");
        Hookset();Must(rig==Rig.Idle,"fishing / striking at nothing loses the cast");
        IEnumerator Hook(int what){
            Cast(.6f);yield return Until(()=>rig!=Rig.Fly,5);onHook=what;biteAt=Time.time+.05f;nibbleAt=biteAt-2;yield return Beats(.2f);Hookset();
        }
        yield return Hook(0);Must(rig==Rig.Fight,"fishing / a bite can be struck");
        botReel=true;float end=Time.time+20;yield return Beats(.7f);yield return Shot("hobby_fight");
        yield return Until(()=>rig!=Rig.Fight,20,()=>botReel=Time.time>=runUntil);botReel=false;
        Must(state.heavy.Count(h=>h.kind==Perch)==1&&state.landed==1,"fishing / a perch comes ashore in "+(20-(end-Time.time)).ToString("F1")+" s");
        yield return Beats(.5f);var perch=state.heavy.Find(h=>h.kind==Perch);
        if(perch!=null&&loads.TryGetValue(perch.id,out var pl)){Face(pl.t.position);yield return Beats(.15f);if(pl.t)Face(pl.t.position);yield return Shot("hobby_perch");}
        // ---------- something bigger than you ----------
        state.heavy.Clear();RefreshHeavy();Teleport(dry);yaw=270;pitch=8;yield return Beats(.2f);
        yield return Hook(2);var stood=pos;runUntil=Time.time+9;runSide=1;botReel=true;bool snapped=false;
        yield return Until(()=>rig!=Rig.Fight,6);snapped=rig==Rig.Idle;Must(snapped,"fishing / reeling against a running catfish breaks the line");
        yield return Until(()=>!selfDown,7);botReel=false;
        Teleport(V(-413,.3f,98.4f));yaw=270;yield return Beats(.2f);
        yield return Hook(2);stood=pos;float pulled=0;bool swam=false;wetAt=-9;
        yield return Until(()=>swam||rig!=Rig.Fight,9,()=>{runUntil=Time.time+1;botReel=tension<.7f;body.Move((shove+Vector3.down*4)*Time.deltaTime);shove*=Exp(-Time.deltaTime*3.4f);pulled=Max(pulled,(pos-stood).magnitude);swam|=Time.time-wetAt<1;});
        botReel=false;Must(pulled>1.2f,"fishing / a catfish drags the angler, "+pulled.ToString("F1")+" m");
        // ---------- in the drink ----------
        ReelIn();yield return Until(()=>!selfDown,7);dryLand=dry;Teleport(V(-421.4f,-.6f,96));wetAt=-9;
        yield return Until(()=>selfDown,3,()=>body.Move(Vector3.down*3*Time.deltaTime));Must(selfDown,"water / falling in throws you back out");
        yield return Beats(.45f);yield return Shot("hobby_swim");yield return Until(()=>!selfDown,8);
        yield return Beats(.4f);Must(!selfDown&&pos.y>-.3f&&(pos-dry).magnitude<14,"water / back on dry land at "+pos);
        // ---------- landing on people ----------
        Teleport(dry+V(3,0,2));yaw=270;yield return Beats(.2f);state.heavy.Clear();RefreshHeavy();
        Request("catch",2,dry+V(-5,-1.4f,0));yield return Beats(.55f);yield return Shot("hobby_catfish");
        float near=99;yield return Until(()=>selfDown,2.5f,()=>{foreach(var h in state.heavy)if(loads.TryGetValue(h.id,out var l))near=Min(near,(l.box.bounds.center-pos-Vector3.up).magnitude);});Must(selfDown,"fishing / a flying catfish bowls the angler over"+(selfDown?"":", closest "+near.ToString("F2")+" m, me "+pos));
        yield return Until(()=>!selfDown,8);yield return Until(()=>state.heavy.Count==0||!loads[state.heavy[0].id].free,20);
        int hits=0;
        for(int k=0;k<4;k++){
            yield return Until(()=>!selfDown,8);state.heavy.Clear();RefreshHeavy();Teleport(dry+V(3,0,2));yield return Beats(.2f);
            Request("catch",2,dry+V(-5+k*.7f,-1.4f,k-1.5f));yield return Until(()=>selfDown,3);if(selfDown)hits++;
        }
        yield return Until(()=>!selfDown,8);Must(hits==4,"fishing / it does so every time, "+hits+" of 4");
        // ---------- market ----------
        state.heavy.Clear();state.SpawnHeavy(Catfish,FishStall+V(2.6f,0,1.4f),40);state.SpawnHeavy(Pike,FishStall+V(2.4f,0,-.7f),80);state.SpawnHeavy(Moonjaw,FishStall+V(4.4f,0,.2f),-30);state.SpawnHeavy(Cart,FishStall+V(3.8f,0,-2.4f),20);RefreshHeavy();
        Teleport(FishStall+V(6.6f,.1f,-1.2f));Face(FishStall+V(.6f,.7f,0));tool=0;yield return Beats(.4f);notice="";yield return Shot("hobby_stall");
        Teleport(FishStall+V(2.2f,.1f,.2f));yield return Beats(.1f);int cash=state.wallet;Request("fishsell");Must(state.wallet>cash+300&&state.heavy.Count==1,"fishing / the stall pays for fish and leaves the cart, +"+(state.wallet-cash));
        // ---------- detector ----------
        state.heavy.Clear();RefreshHeavy();// The one it points at must also be the nearest one, on some days two lie close together.
        int spot=Enumerable.Range(0,12).First(i=>!state.Dug(i)&&Enumerable.Range(0,12).All(j=>j==i||state.Dug(j)||(DigSpot(state.day,j)-DigSpot(state.day,i)-V(7,0,0)).magnitude>9));var gold=DigSpot(state.day,spot);
        Debug.Log("detector spot "+spot+" on day "+state.day+", first one would be "+Enumerable.Range(0,12).First(i=>!state.Dug(i))+" with another "+Enumerable.Range(1,11).Min(j=>(DigSpot(state.day,j)-DigSpot(state.day,0)-V(7,0,0)).magnitude).ToString("F1")+" m from the tester");
        Teleport(gold+V(7,.2f,0));Face(gold);PickTool(7);yield return Beats(.4f);float far=signal;yield return Shot("hobby_detector");
        Teleport(gold+V(1.1f,.2f,0));Face(gold);yield return Beats(.3f);Must(signal>far+.2f&&far>0,"detector / beeps rise from "+far.ToString("F2")+" to "+signal.ToString("F2"));
        Aim();Must(action=="dig"&&target==spot,"detector / the spot can be dug ("+action+")");
        Request("dig",spot);yield return Beats(.3f);Must(state.Dug(spot)&&holes.Count==1,"detector / leaves a hole and nothing more to find");
        yield return Until(()=>!selfDown,8);Teleport(gold+V(2.2f,.2f,0));Face(gold);yield return Beats(.2f);Share(new Packet{op="geyser",point=gold});yield return Beats(.5f);yield return Shot("hobby_geyser");
        tool=0;state.heavy.Clear();RefreshHeavy();
    }
}
