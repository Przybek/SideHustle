using System.Collections;
using System.Linq;
using UnityEngine;
using static TownState;
using static Scenery;
using static UnityEngine.Mathf;

// --only=shift. All four counters: nobody stands in a wall, the line is in view, a good hand earns more than a bad one.
public partial class Harbor {
    void Rush(float seconds,float dt=.05f){for(float t=0;t<seconds&&rushAt>=0;t+=dt)ShiftTick(dt);}
    // Serves like a person: one item every `every` seconds, wrong one in `slip` cases.
    void PlayRush(float every,float slip){
        float next=1;
        for(int i=0;i<2400&&rushAt>=0&&!shiftOver;i++){
            ShiftTick(.05f);if(shiftClock<next)continue;
            var p=Current4();if(p==null)continue;
            next=shiftClock+every;ShiftServe(Random.value<slip?(p.order[p.got]+1)%4:p.order[p.got]);
        }
    }
    IEnumerator ShiftChecks(){
        CoreStage();calm=true;state.wallet=0;Random.InitState(5);
        for(int i=0;i<Ventures.Length;i++){
            var v=state.Venture(i);v.level=0;Teleport(Ventures[i].at);Must(!state.ShiftReady(i),$"shift / {Ventures[i].name} has no shift before it is yours");
            v.level=1;v.supply=80;v.rest=0;v.best=0;
            ShiftBegin(i);Must(rushAt==i&&page=="shift",$"shift / {Ventures[i].name} opens");
            Rush(11);yield return null;Physics.SyncTransforms();
            string bad="";
            for(int k=0;k<3;k++){
                var at=ShiftSpot(k);
                if(Physics.CheckCapsule(at+Vector3.up*.45f,at+Vector3.up*1.5f,.2f,Solid,QueryTriggerInteraction.Ignore))bad+=" spot "+k+" is inside something";
                var head=at+Vector3.up*1.55f;var eye=cam.transform.position;
                if(Physics.Raycast(eye,(head-eye).normalized,out var hit,(head-eye).magnitude-.25f,Solid,QueryTriggerInteraction.Ignore))bad+=" spot "+k+" is hidden by "+hit.collider.transform.parent?.name;
                var see=cam.WorldToViewportPoint(head);if(see.z<0||see.x<.12f||see.x>.88f)bad+=" spot "+k+" is off screen";
            }
            foreach(var c in Physics.OverlapSphere(cam.transform.position,.12f,Solid,QueryTriggerInteraction.Ignore))if(c!=body)bad+=" the camera is inside "+c.transform.parent?.name+"/"+c.name;
            Must(bad=="",$"shift / {Ventures[i].name} counter is clear, {punters.Count(p=>p.mode==1)} waiting"+bad);
            var cur=Current4();if(cur!=null){ShiftServe(cur.order[0]);}
            yield return null;yield return Shot("shift_"+i);
            if(i==3){cur=Current4();if(cur!=null)ShiftServe((cur.order[cur.got]+1)%4);yield return null;yield return Shot("shift_wrong");}
            ShiftClose();Must(page==""&&punters.Count==0&&state.Venture(i).rest>state.Now,$"shift / {Ventures[i].name} closes and rests");
        }
        // A quick hand, a slow hand, and nobody at all.
        int[] money=new int[3];int[] sold=new int[3];
        for(int run=0;run<3;run++){
            int sum=0,got=0;
            for(int n=0;n<4;n++){
                state.Venture(3).rest=0;state.Venture(3).supply=90;state.wallet=0;Teleport(Ventures[3].at);ShiftBegin(3);
                if(run==2)for(int i=0;i<2400&&rushAt>=0&&!shiftOver;i++)ShiftTick(.05f);else PlayRush(run==0?.55f:1.25f,run==0?.02f:.12f);
                got+=shiftServed;sum+=state.wallet;
                if(run==0&&n==3){yield return new WaitForSeconds(.3f);yield return Shot("shift_done");}
                if(selfDown){self.Rise();selfDown=false;self.gameObject.SetActive(third);}
                ShiftClose();
            }
            money[run]=sum/4;sold[run]=got/4;
        }
        Must(money[0]>money[1]*1.3f&&money[1]>money[2]&&money[2]==0,$"shift / quick hand ${money[0]} for {sold[0]}, slow hand ${money[1]} for {sold[1]}, nobody ${money[2]}");
        int most=0;for(int i=0;i<4;i++)for(int l=1;l<4;l++){state.Venture(i).level=l;most=Max(most,state.ShiftPay(i,18,40,18*state.ShiftBase(i)/2));}
        Must(most<900,$"shift / the best shop pays at most about ${most} a shift");
        state.Venture(3).level=1;state.wallet=0;state.Venture(3).rest=0;Teleport(Ventures[3].at+new Vector3(40,0,0));
        Must(!state.Act("shift",3,pos,new Vector3(9,9,9)).StartsWith("Sold")&&state.wallet==0,"shift / no pay from across town");
        ScreenPage("");
    }
}
