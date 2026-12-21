using System.Collections;
using UnityEngine;
using static Scenery;
using static UnityEngine.Mathf;

public partial class Harbor {
    enum HandExit { Swap, SetDown, Drop, Throw }
    HandExit handExit;
    Transform outgoingGrip, personalPhone;
    Vector3 releaseStart;
    Quaternion releaseAngle;
    float releaseTime,releaseLength,phoneLift;
    bool phoneRaised,sampleHands;

    // The first child of each sleeve is the wrist, with separate thumb
    // and knuckle pivots. A handset uses the right hand alone.
    static void FingerPose(Transform model,float open,float thumbAngle){
        var arms=model.GetChild(1);
        for(int i=0;i<arms.childCount;i++){
            float sign=i==0&&arms.childCount==2?-1:1;
            var sleeve=arms.GetChild(i);
            var wrist=sleeve.GetChild(0);
            float spread=Clamp01(open*(sign<0?1.18f:1));
            sleeve.localPosition=V(.053f*sign,-.015f,.014f)*spread;
            wrist.localRotation=Quaternion.Euler(13*spread,sign*10*spread,0);
            wrist.GetChild(0).localRotation=Quaternion.Euler(-7*spread,0,sign*(thumbAngle-32*spread));
            wrist.GetChild(1).localRotation=Quaternion.Euler(0,sign*12*spread,sign*38*spread);
        }
    }

    // HoldItem runs after the transaction. Only begin a release when the
    // confirmed state has actually changed, including for a LAN guest.
    void ReleaseGrip(Find old){
        if(!hands.gameObject.activeSelf||Driving||page!=""||inspectAmount>.04f||old==null){
            hands.gameObject.SetActive(false);
            Destroy(hands.gameObject);
            return;
        }
        ClearRelease();
        outgoingGrip=hands;
        releaseStart=hands.localPosition;
        releaseAngle=hands.localRotation;
        releaseTime=0;
        handExit=old.bag?HandExit.Swap:old.airborne?
            (old.motion.sqrMagnitude>1?HandExit.Throw:HandExit.Drop):HandExit.SetDown;
        releaseLength=handExit switch {
            HandExit.Swap=>.11f, HandExit.Drop=>.17f,
            HandExit.Throw=>.21f, _=>.235f+.045f*gripWeight
        };
        // A placed object already has a world model. Never show a second
        // copy travelling with the palm after a sale, toss or drop.
        outgoingGrip.GetChild(0).gameObject.SetActive(handExit==HandExit.Swap);
    }

    void ClearRelease(){
        if(!outgoingGrip)return;
        outgoingGrip.gameObject.SetActive(false);
        Destroy(outgoingGrip.gameObject);
        outgoingGrip=null;
    }

    bool AdvanceRelease(float dt){
        if(!outgoingGrip)return false;
        releaseTime+=dt;
        if(Driving||page!=""||releaseTime>=releaseLength){
            ClearRelease();
            return false;
        }
        float u=releaseTime/releaseLength;
        if(handExit==HandExit.Swap){
            float down=SmoothStep(0,1,u);
            outgoingGrip.localPosition=releaseStart+V(.039f,-.166f,-.012f)*down;
            outgoingGrip.localRotation=releaseAngle*Quaternion.Euler(-19*down,6*down,-16*down);
            return true;
        }
        bool launch=handExit==HandExit.Throw;
        float push=SmoothStep(0,1,u*(launch?3.5f:2.35f));
        float retract=SmoothStep(0,1,(u-.36f)/.64f);
        Vector3 target=launch?V(.006f,-.036f,.217f):
            handExit==HandExit.Drop?V(.055f,-.101f,.167f):V(.016f,-.056f,.204f);
        outgoingGrip.localPosition=Vector3.Lerp(releaseStart,target,push)+V(.023f,-.171f,-.059f)*retract;
        outgoingGrip.localRotation=Quaternion.Slerp(releaseAngle,Quaternion.Euler(launch?-12:6,2,-3),push)
            *Quaternion.Euler(-20*retract,0,8*retract);
        FingerPose(outgoingGrip,push*(1-.45f*retract),0);
        return true;
    }

    // Draw the existing Nimbo as a cosmetic prop, independent of the shared
    // inventory. It never blocks an app, a seat change or a transaction.
    void PhoneGesture(string from,string to){
        if(!inGame){
            ClearRelease();
            if(personalPhone)personalPhone.gameObject.SetActive(false);
            phoneRaised=false;
            phoneLift=0;
            return;
        }
        if(to=="phone"&&!Driving){
            phoneRaised=true;
            if(!personalPhone){
                personalPhone=city.Carry(new Find{kind=6},cam.transform);
                personalPhone.name="Pocket phone";
                personalPhone.gameObject.SetActive(false);
                personalPhone.localScale=Vector3.one*.285f;
            }
        }else if(!IsApp(to)||Driving)phoneRaised=false;
        if(to!=""&&!phoneRaised){
            phoneLift=0;
            if(personalPhone)personalPhone.gameObject.SetActive(false);
        }
    }

    bool AdvanceHandset(float dt){
        if(!personalPhone)return false;
        if(Driving){phoneRaised=false;phoneLift=0;}
        bool draw=phoneRaised&&wristLift<.1f;
        phoneLift=MoveTowards(phoneLift,draw?1:0,dt/(draw?.20f:.235f));
        personalPhone.gameObject.SetActive(phoneLift>0);
        if(phoneLift==0)return false;
        float down=1-SmoothStep(0,1,phoneLift);
        float arc=Sin(PI*phoneLift);
        personalPhone.localPosition=V(.037f+.058f*down,-.069f-.171f*down,.152f+.019f*arc);
        personalPhone.localRotation=Quaternion.Euler(-10-28*down,12+23*arc,-7-25*down);
        FingerPose(personalPhone,.22f*down,17*Sin(PI*Clamp01((phoneLift-.51f)/.49f)));
        return true;
    }

    // Sample the same motion functions at chosen times. Keeping the samples
    // still for Shot makes evidence independent of the player's frame rate.
    IEnumerator HandMotionChecks(){
        var saved=state;
        int previous=held;
        bool stowed=holstered;
        var oldPrompt=prompt;
        var oldLabel=aimLabel;
        state=JsonUtility.FromJson<TownState>(JsonUtility.ToJson(saved));
        sampleHands=true;prompt=aimLabel=null;
        try{
            holstered=true;AdvanceHandMotion(.21f);
            Must(!hands.gameObject.activeSelf,"hands / holster hides both hands");
            holstered=false;AdvanceHandMotion(.095f);
            var wrist=hands.GetChild(1).GetChild(0).GetChild(0);
            var open=wrist.GetChild(1).localRotation;
            var mid=hands.localPosition;
            yield return Shot("grasp");
            AdvanceHandMotion(.3f);
            Must(hands.localPosition.y>mid.y+.025f&&Quaternion.Angle(open,wrist.GetChild(1).localRotation)>2,
                "hands / curl fingers while raising radio");
            var other=new Find{id=++state.seq,kind=7,wear=73,bag=true};
            state.finds.Add(other);HoldItem(other.id);
            AdvanceHandMotion(.047f);
            Must(outgoingGrip&&outgoingGrip.GetChild(0).gameObject.activeSelf&&!hands.gameObject.activeSelf,
                "hands / stow before swapping");
            AdvanceHandMotion(.12f);AdvanceHandMotion(.31f);
            Must(!outgoingGrip&&hands.gameObject.activeSelf&&held==other.id,"hands / draw alternate item");
            other.bag=false;other.positioned=true;
            HoldItem(previous);AdvanceHandMotion(.1f);
            Must(outgoingGrip&&handExit==HandExit.SetDown&&!outgoingGrip.GetChild(0).gameObject.activeSelf&&
                 outgoingGrip.localPosition.z>releaseStart.z,"hands / extend empty grip after placement");
            yield return Shot("set-down");
            AdvanceHandMotion(.4f);
            var standing=hands.localPosition;
            winding=previous;throwAt=Time.time-.8f;
            AdvanceHandMotion(.19f);
            Must(hands.localPosition.z<standing.z-.008f,"hands / brace for throw");
            var radio=state.finds.Find(o=>o.id==previous);
            radio.bag=false;radio.airborne=true;radio.motion=Vector3.forward*8;
            winding=-1;HoldItem();AdvanceHandMotion(.069f);
            Must(!hands&&outgoingGrip&&handExit==HandExit.Throw&&outgoingGrip.localPosition.z>.21f,
                "hands / throw follows through without a carried duplicate");
            yield return Shot("follow-through");
            AdvanceHandMotion(.25f);
            Must(!outgoingGrip,"hands / empty grip retracts");
            int count=state.BagCount;
            ScreenPage("phone");AdvanceHandMotion(.25f);
            Must(page=="phone"&&personalPhone&&personalPhone.gameObject.activeSelf&&phoneLift==1,
                "hands / phone opens immediately");
            ScreenPage("");AdvanceHandMotion(.067f);
            Must(phoneLift>0&&phoneLift<1&&state.BagCount==count,"hands / pocket phone outside bag");
            yield return Shot("phone-away");
            AdvanceHandMotion(.31f);
            Must(!personalPhone.gameObject.activeSelf,"hands / phone holstered");
        }finally{
            if(page!="")ScreenPage("");
            state=saved;sampleHands=false;winding=-1;
            prompt=oldPrompt;aimLabel=oldLabel;
            HoldItem(previous);holstered=stowed;
            AdvanceHandMotion(.4f);
        }
    }
}
