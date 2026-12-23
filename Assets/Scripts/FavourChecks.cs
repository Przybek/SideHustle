using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static TownState;
using static Scenery;
using static UnityEngine.Mathf;

// --only=favours. Everybody who asks for something can be satisfied, once, and the guide knows where to send you.
public partial class Harbor{
    // Puts whatever this favour needs into the town, next to where the person stands.
    static void Fetch(TownState s,Ask a,Vector3 at){
        switch(a.Kind){
            case "type":{var f=s.finds.First(o=>!o.Watch);f.kind=System.Array.FindIndex(Goods.list,g=>g.type==a.Arg);f.source=0;f.bag=true;f.cargo=false;break;}
            case "haul":s.SpawnHeavy(int.Parse(a.Arg),at+Vector3.right,0);break;
            case "coffee":s.coffees=1;break;case "cans":s.cans=a.Many;break;case "parts":s.parts=a.Many;break;case "bag":s.bags[1]=1;break;
            case "talk":s.Act("favour-told",People.Of(a.who).id,at,Vector3.zero);break;
            case "more":if(a.Arg=="moves")s.moves+=a.Many;else s.flips+=a.Many;break;
        }
    }
    void FavourRules(){
        string bad="";int done=0,paid=0;
        foreach(string key in People.Askers){
            var p=People.All.FirstOrDefault(q=>q.key==key);if(p==null){bad+=" nobody called "+key;continue;}
            var s=Fresh();s.sold=1;var list=People.AsksOf(key);
            for(int k=0;k<list.Count;k++){
                var a=list[k];string tag=key+" "+k;var at=Pawn;
                if(a.ask==""||a.yes==""||a.no==""||a.wait==""||a.give==""||a.done==""||a.title==""||a.Kind=="talk"&&(a.there==""||!People.All.Any(q=>q.key==a.Arg)))bad+=" "+tag+" has a hole in its text";
                if(a.Kind=="type"&&!Goods.list.Any(g=>g.type==a.Arg))bad+=" "+tag+" wants a "+a.Arg;
                if(s.AskOf(p)!=a){bad+=" "+tag+" is out of order";break;}
                foreach(string text in new[]{a.ask,a.yes,a.no,a.wait,a.done,a.there})if(Wrapped(text,16,706).Count*16*1.24f>124)bad+=" "+tag+" does not fit the box: "+text.Substring(0,24);
                if(Wd(a.give,19)>476-26-26-24-Wd("+"+Goods.Cash(a.pay),17)-24)bad+=" "+tag+" button too long";
                int cash=s.wallet;
                s.Act("favour-give",p.id,at,Vector3.zero);if(s.wallet!=cash)bad+=" "+tag+" paid without a deal";
                s.coffees=s.cans=s.parts=0;s.Act("favour-yes",p.id,at,Vector3.zero);
                if(s.CanGive(p,at))bad+=" "+tag+" is done before it started";
                Fetch(s,a,at);if(!s.CanGive(p,at)){bad+=" "+tag+" cannot be finished";break;}
                s=JsonUtility.FromJson<TownState>(JsonUtility.ToJson(s));
                s.Act("favour-give",p.id,at,Vector3.zero);
                if(s.wallet!=cash+a.pay)bad+=" "+tag+" paid "+(s.wallet-cash);
                s.Act("favour-give",p.id,at,Vector3.zero);if(s.wallet!=cash+a.pay)bad+=" "+tag+" paid twice";
                if(s.AskOf(p)!=null)bad+=" "+tag+" asks again the same day";
                s.day++;done++;paid+=a.pay;
            }
            if(s.AskOf(p)!=null)bad+=" "+key+" never stops";
        }
        Must(bad=="","favours / "+done+" of them can be done, worth $"+paid+bad);
        var old=Fresh();old.favours=null;Must(old.AskOf(People.Of("abe"))!=null&&!old.Agreed(People.Of("abe")),"favours / an older save has nobody waiting");
        // Reactions exist for every temperament and never fall back on somebody else's voice.
        var mute=People.All.Where(p=>p.id>=100&&toneKey.Any(k=>p.On(k).Count<2)).Select(p=>p.key).ToList();
        Must(mute.Count==0,"favours / every temperament answers all three tones "+string.Join(" ",mute));
        var trait=People.All.Where(p=>p.id<100&&!People.All.Any(q=>q.id>=100&&q.key==p.trait)).Select(p=>p.key).ToList();
        Must(trait.Count==0,"favours / everybody with a name has a temperament to borrow from "+string.Join(" ",trait));
    }
    IEnumerator FavourChecks(){
        CoreStage();calm=true;FavourRules();
        void New(){state=Fresh();ForgetGuide();state.arsenal=0;state.sold=1;markerName="";notice="";pep=0;}
        IEnumerator Beat(int n=4){for(int i=0;i<n;i++){if(i==1)typedStart=-99;city.Crowd(pos,(state.hour+state.day*24)*32,-1);PeopleTick();TalkCamera(.25f);yield return null;}}
        // The guide knows a way for each of them.
        string astray="";
        foreach(string key in People.Askers){
            New();var p=People.Of(key);var a=state.AskOf(p);Teleport(Spawn);
            Request("favour-yes",p.id);chosenIdea="favour"+p.id;Think();
            var q=ideas.FirstOrDefault(i=>i.key=="favour"+p.id);
            if(q==null){astray+=" "+key+" has no card";continue;}
            if(!Region.Inside(q.at,0)||Region.Void(q.at.x,q.at.z))astray+=" "+key+" leads off the map";
            if(a.Kind=="talk")state.Act("favour-told",p.id,pos,Vector3.zero);else Fetch(state,a,WhereIs(p.id).at);
            Think();q=ideas.FirstOrDefault(i=>i.key=="favour"+p.id);
            if(q==null||!q.title.StartsWith("Go back")&&a.Kind!="type")astray+=" "+key+" is not sent back, "+q?.title;
            else if((q.at-WhereIs(p.id).at).sqrMagnitude>1)astray+=" "+key+" is sent back to the wrong place";
        }
        Must(astray=="","favours / the guide leads to all of them"+astray);
        // Abe's radio, the whole way, on screen.
        New();Teleport(Pawn);yaw=0;pitch=0;Look();Physics.SyncTransforms();notice="";yield return Beat();
        ScreenPage("pawn");yield return Beat();yield return Shot("fav_pawn");
        TalkTo(HaggleCodeOf(0));yield return Beat(10);
        Must(who.key=="abe"&&FavourTag()=="favor","favours / Abe wants something");yield return Shot("fav_abe_hi");
        favourAsked=true;Speak(state.AskOf(who).ask);yield return Beat(10);yield return Shot("fav_abe_ask");
        Request("favour-yes",who.id);favourAsked=false;Speak(People.AsksOf("abe")[0].yes);yield return Beat(3);yield return Shot("fav_abe_yes");
        ScreenPage("");Think();chosenIdea="favour"+People.Of("abe").id;Think();Must(idea.key==chosenIdea,"favours / the card shows the favour, "+idea.title);
        Teleport(V(24,.1f,-6));yaw=17;pitch=-4;Look();yield return new WaitForSecondsRealtime(.5f);yield return Shot("fav_card");
        Fetch(state,People.AsksOf("abe")[0],Pawn);Teleport(Pawn);notice="";Think();Aim();
        action="pawn";Interact();yield return Beat(10);Must(page=="chat"&&who.key=="abe","favours / with the radio in the bag Abe talks first");yield return Shot("fav_abe_give");
        int cash=state.wallet;Request("favour-give",who.id);Speak(People.AsksOf("abe")[0].done);yield return Beat(3);
        Must(state.wallet==cash+165&&state.Mood(who.id)>0,"favours / paid and remembered");yield return Shot("fav_abe_done");ScreenPage("");
        // A message is heard by the right person, even one who also has a job to offer.
        state.favours.Clear();state.Act("favour-yes",People.Of("ray").id,pos,Vector3.zero);
        int june=System.Array.IndexOf(People.Neighbors,"june");Stand(ActorOf(People.Of("june")).transform.position+ActorOf(People.Of("june")).transform.forward*2.1f);selected=june;ScreenPage("neighbor");yield return Beat(10);
        Must(quote==People.AsksOf("ray")[0].there&&state.Owed(People.Of("ray").id).stage==2,"favours / June hears what Ray sent you for");yield return Shot("fav_june");ScreenPage("");
        void Stand(Vector3 at){Teleport(at);Face(ActorOf(People.Of("june")).transform.position+Vector3.up*1.5f);Physics.SyncTransforms();}
        // Saying something back to a stranger.
        New();int code=1000+Enumerable.Range(0,city.people.Count).FirstOrDefault(i=>city.people[i].gameObject.activeSelf);
        var one=Someone(code);if(one){Teleport(one.transform.position+one.transform.forward*1.6f);Face(one.transform.position+Vector3.up*1.5f);Physics.SyncTransforms();}
        TalkTo(code);yield return Beat(8);Speak(Next("talk"));reacting=true;yield return Beat(3);yield return Shot("fav_react");
        int id=MemoryOf(who,code),mood=state.Mood(id),like=Taste(who.trait);React(id,like);yield return Beat(3);
        Must(state.Mood(id)==mood+1&&who.On(toneKey[like]).Count>0,"favours / the right tone warms a stranger up once");
        React(id,like);Must(state.Mood(id)==mood+1,"favours / and only once a day");yield return Shot("fav_reacted");ScreenPage("");
        // Marks over heads on the street.
        New();Teleport(NeighborSites[0]+Vector3.back*5);Face(ActorOf(People.Of("ray")).transform.position+Vector3.up*1.4f);notice="";yield return new WaitForSecondsRealtime(.6f);yield return Shot("fav_mark");
        ScreenPage("");
    }
}
