using System.Collections;
using System.Linq;
using UnityEngine;
using static TownState;
using static Scenery;
using static UnityEngine.Mathf;

// --only=guide. Does somebody who has never seen the town always get a sensible next step, with a way there.
public partial class Harbor{
    IEnumerator GuideChecks(){
        CoreStage();calm=true;
        void New(){state=Fresh();ForgetGuide();state.arsenal=0;Teleport(Spawn);markerName="";pep=0;}
        string Top(){Think();return idea.key;}
        New();letterDue=true;ScreenPage("letter");yield return new WaitForSecondsRealtime(.5f);yield return Shot("guide_letter");letterDue=false;ScreenPage("");
        yaw=17;pitch=-6;Look();notice="";
        Must(Top()=="bin0","guide / a new game points at the moving van, "+idea.title);
        yield return new WaitForSecondsRealtime(.4f);yield return Shot("guide_first");
        // The first hour, played by somebody who does exactly what the card says.
        foreach(var f in state.finds.Where(o=>o.source==1).ToList()){f.source=0;f.bag=true;}
        Must(Top()=="sell","guide / with the van in the bag it says sell, "+idea.title);
        yaw=60;Look();yield return new WaitForSecondsRealtime(.4f);yield return Shot("guide_sell");
        Teleport(Pawn);int cash=state.wallet;foreach(var f in state.finds.Where(o=>o.bag).ToList())Request("sell",f.id);
        Must(state.wallet>cash&&state.sold==3,"guide / the van sells for $"+(state.wallet-cash));
        Celebrate();Must(goalsSeen!=null,"guide / goals are being watched");
        Must(Top()=="yard0","guide / next is Rosa's stall across the street, "+idea.title);
        // A new goal gets a card, once.
        state.satchel=true;Celebrate();Must(doneText=="Buy a field bag at Bayview Market","guide / a finished goal is announced");
        doneSince=Time.unscaledTime;Think();Teleport(V(24,.1f,-6));yaw=250;pitch=2;Look();notice="";yield return new WaitForSecondsRealtime(1);yield return Shot("guide_done");
        string was=doneText;doneSince=-99;Celebrate();Must(doneSince<0&&doneText==was,"guide / and only once");
        // Swapping ideas goes through all of them and comes back.
        Think();var seen=new System.Collections.Generic.HashSet<string>();int n=ideas.Count;for(int i=0;i<n;i++){seen.Add(idea.key);NextIdea();}
        Must(n>=4&&seen.Count==n,"guide / "+n+" different ideas to flip through: "+string.Join(", ",ideas.Select(q=>q.title)));
        NextIdea();string picked=idea.key;Think();Must(idea.key==picked,"guide / keeps the idea the player picked");
        // Trouble comes before business.
        state.awake=26;Must(Top()=="sleep","guide / worn out means bed");state.awake=0;
        state.flat=1;Must(Top()=="flat"&&(idea.at-Desks[1]).sqrMagnitude<1,"guide / a flat sends you for parts");state.parts=1;Think();Must((idea.at-state.truck).sqrMagnitude<1,"guide / then back to the pickup");state.flat=0;state.parts=0;
        state.burned=97;Must(Top()=="fuel","guide / an empty tank means a pump");state.burned=0;
        state.heat=80;Must(Top()=="heat","guide / wanted means hide");state.heat=0;chosenIdea="";
        // Jobs that are running.
        Request("move-take");idea=null;Must(state.move>0&&Top()=="move"&&(idea.at-Addresses[state.moveFrom].at).sqrMagnitude<1,"guide / a moving job leads to the furniture");
        foreach(var h in state.heavy)h.cargo=true;Think();Must((idea.at-Addresses[state.moveTo].at).sqrMagnitude<1,"guide / and then to the new address");
        // Whole careers, thrown together at random: there is always an idea, it is always somewhere you can stand.
        var dice=Random.state;Random.InitState(5);int empty=0,lost=0,dup=0;string bad="";
        for(int k=0;k<400;k++){
            New();var s=state;
            s.day=Random.Range(1,40);s.hour=Random.Range(0f,24f);s.wallet=Random.Range(0,9000);s.sold=Random.Range(0,30);s.earnings=Random.Range(0,20000);s.satchel=Random.value<.5f;s.owned=Random.value<.4f;s.awake=Random.Range(0f,30f);
            s.deeds=Random.Range(0,4);s.arsenal=Random.Range(0,256)&~1;s.rep=Random.Range(0,40);s.streetSales=Random.Range(0,9);s.flips=Random.Range(0,3);s.EnsureStreet();s.EnsureYardSales();
            for(int i=0;i<Ventures.Length;i++)if(Random.value<.4f){s.ventures[i].level=Random.Range(1,4);s.ventures[i].till=Random.Range(0,900);s.ventures[i].supply=Random.Range(0,100);}
            for(int i=0;i<3;i++){s.seeds[i]=Random.Range(0,2);s.buds[i]=Random.Range(0,3);s.bags[i]=Random.Range(0,4);}
            if(s.pots.Count>0&&Random.value<.6f){s.pots[0].strain=0;s.pots[0].growth=Random.value*1.3f;s.pots[0].water=Random.value;}
            if(Random.value<.4f)s.Start((Trouble)Random.Range(1,7));
            foreach(var f in s.finds)if(Random.value<.05f){f.source=0;f.bag=true;}
            if(Random.value<.3f&&s.wrecks.Count>0)s.wrecks[0].state=1;
            Think();if(idea==null)empty++;
            if(ideas.Select(q=>q.key).Distinct().Count()!=ideas.Count)dup++;
            foreach(var q in ideas)if(q.place&&(!Region.Inside(q.at,0)||Region.Void(q.at.x,q.at.z))){lost++;if(bad=="")bad=" ("+q.key+" "+q.at+")";}
        }
        Random.state=dice;
        Must(empty==0&&dup==0,"guide / 400 random towns, "+empty+" without an idea, "+dup+" with the same idea twice");
        Must(lost==0,"guide / "+lost+" ideas lead off the map"+bad);
        New();foreach(var f in state.finds.Where(o=>o.source==1).ToList()){f.source=0;f.bag=true;}Think();
        for(int i=0;i<4;i++){yaw=i*90;pitch=0;Look();notice="";yield return new WaitForSecondsRealtime(.1f);yield return Shot("guide_pin"+i);}
        ScreenPage("keys");yield return new WaitForSecondsRealtime(.4f);yield return Shot("guide_keys");ScreenPage("");
    }
}
