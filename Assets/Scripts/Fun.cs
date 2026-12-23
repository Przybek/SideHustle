using System.Collections;
using UnityEngine;

// Where the small stuff plugs in: odd jobs (Odd*), photo jobs (Photo*), things on the street (Toy*) and antics (Antic*).
// Every module lives in its own files and implements only the hooks it needs. A hook without a body costs nothing.
// Requests and events carry the module's prefix: odd-, photo-, toy-, antic-.
public partial class TownState {
    // Rules that need only the town. Leave msg null for operations of somebody else.
    partial void OddAct(string op,int id,Vector3 actor,Vector3 at,ref string msg);
    partial void PhotoAct(string op,int id,Vector3 actor,Vector3 at,ref string msg);
    partial void ToyAct(string op,int id,Vector3 actor,Vector3 at,ref string msg);
    partial void AnticAct(string op,int id,Vector3 actor,Vector3 at,ref string msg);
    // Runs when a town is made or loaded. Older saves arrive here with every new field at zero or null.
    partial void OddEnsure();
    partial void PhotoEnsure();
    partial void ToyEnsure();
    partial void AnticEnsure();
    partial void OddMidnight();
    partial void PhotoMidnight();
    partial void ToyMidnight();
    partial void AnticMidnight();
    string FunAct(string op,int id,Vector3 actor,Vector3 at){
        string msg=null;
        if(msg==null)OddAct(op,id,actor,at,ref msg);
        if(msg==null)PhotoAct(op,id,actor,at,ref msg);
        if(msg==null)ToyAct(op,id,actor,at,ref msg);
        if(msg==null)AnticAct(op,id,actor,at,ref msg);
        return msg;
    }
    // A town from disk. Guests get theirs from the host, already complete.
    public void Loaded(){Upgrade();FunEnsure();EnsureYardSales();}
    void FunEnsure(){OddEnsure();PhotoEnsure();ToyEnsure();AnticEnsure();}
    void FunMidnight(){OddMidnight();PhotoMidnight();ToyMidnight();AnticMidnight();}
}
public partial class Scenery {
    // After the seeded town is finished. Never draw from Random here, or the whole town moves.
    partial void OddSites();
    partial void PhotoSites();
    partial void ToySites();
    partial void AnticSites();
    void FunSites(){OddSites();PhotoSites();ToySites();AnticSites();}
}
public partial class Harbor {
    // Host only. For rules that need live bodies or have to know which player asked.
    partial void OddAsk(string op,int id,Vector3 actor,Vector3 at,int who,ref string msg);
    partial void PhotoAsk(string op,int id,Vector3 actor,Vector3 at,int who,ref string msg);
    partial void ToyAsk(string op,int id,Vector3 actor,Vector3 at,int who,ref string msg);
    partial void AnticAsk(string op,int id,Vector3 actor,Vector3 at,int who,ref string msg);
    // What the player looks at. Call Offer("odd-...",label,note,id) and set hit.
    partial void OddAim(ref bool hit);
    partial void PhotoAim(ref bool hit);
    partial void ToyAim(ref bool hit);
    partial void AnticAim(ref bool hit);
    // E was pressed on an action of this module.
    partial void OddUse(ref bool done);
    partial void PhotoUse(ref bool done);
    partial void ToyUse(ref bool done);
    partial void AnticUse(ref bool done);
    // On foot with no page open. Set taken to keep the click away from everything else.
    partial void OddKeys(ref bool taken);
    partial void PhotoKeys(ref bool taken);
    partial void ToyKeys(ref bool taken);
    partial void AnticKeys(ref bool taken);
    partial void OddTick(float dt);
    partial void PhotoTick(float dt);
    partial void ToyTick(float dt);
    partial void AnticTick(float dt);
    // Something happened, here or at a crewmate's. Runs once on every machine.
    partial void OddEvent(Packet e);
    partial void PhotoEvent(Packet e);
    partial void ToyEvent(Packet e);
    partial void AnticEvent(Packet e);
    // 1440 x 810, only while no page is open.
    partial void OddHud();
    partial void PhotoHud();
    partial void ToyHud();
    partial void AnticHud();
    // Leaving town.
    partial void OddClear();
    partial void PhotoClear();
    partial void ToyClear();
    partial void AnticClear();
    partial void OddPart(ref IEnumerator run);
    partial void PhotoPart(ref IEnumerator run);
    partial void ToyPart(ref IEnumerator run);
    partial void AnticPart(ref IEnumerator run);
    // Work app, third tab.
    partial void OddCards(float x,float y,float w);
    partial void PhotoCards(float x,float y,float w);

    string FunAsk(string op,int id,Vector3 actor,Vector3 at,int who){
        string msg=null;
        if(msg==null)OddAsk(op,id,actor,at,who,ref msg);
        if(msg==null)PhotoAsk(op,id,actor,at,who,ref msg);
        if(msg==null)ToyAsk(op,id,actor,at,who,ref msg);
        if(msg==null)AnticAsk(op,id,actor,at,who,ref msg);
        return msg;
    }
    bool AimFun(){bool hit=false;if(!hit)OddAim(ref hit);if(!hit)PhotoAim(ref hit);if(!hit)ToyAim(ref hit);if(!hit)AnticAim(ref hit);return hit;}
    bool UseFun(){bool done=false;if(!done)OddUse(ref done);if(!done)PhotoUse(ref done);if(!done)ToyUse(ref done);if(!done)AnticUse(ref done);return done;}
    bool FunKeys(){bool taken=false;if(!taken)OddKeys(ref taken);if(!taken)PhotoKeys(ref taken);if(!taken)ToyKeys(ref taken);if(!taken)AnticKeys(ref taken);return taken;}
    // The goldfish travels in an open jar, and you can hear how carefully.
    float jarStep;
    void JarTick(float dt){
        if(state.RunIndex!=4||state.runLeg!=2||Driving||selfDown||!body.isGrounded)return;
        float v=new Vector2(walkVelocity.x,walkVelocity.z).magnitude;
        jarStep+=v*dt;
        if(jarStep<3.4f)return;
        jarStep=0;PlayAt("jar_slosh",cam.transform.position+cam.transform.forward*.6f-Vector3.up*.4f,v>5?1:.5f);
    }
    void FunTick(float dt){JarTick(dt);OddTick(dt);PhotoTick(dt);ToyTick(dt);AnticTick(dt);}
    void FunEvent(Packet e){OddEvent(e);PhotoEvent(e);ToyEvent(e);AnticEvent(e);}
    void FunHud(){OddHud();PhotoHud();ToyHud();AnticHud();}
    void FunClear(){OddClear();PhotoClear();ToyClear();AnticClear();}
    void SideApp(float x,float y,float w){OddCards(x,y,w);PhotoCards(x,y+262,w);}
    IEnumerator FunChecks(string part){
        IEnumerator run=null;
        if(part=="odd")OddPart(ref run);else if(part=="photo")PhotoPart(ref run);else if(part=="toys")ToyPart(ref run);else if(part=="antics")AnticPart(ref run);
        Must(run!=null,"part "+part+" exists");
        if(run!=null)yield return run;
    }
}
