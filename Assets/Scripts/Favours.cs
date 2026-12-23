using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static TownState;
using static Scenery;
using static UnityEngine.Mathf;

// People with a name want something, once or twice. The text is in CastFavours.cs, the rules are here.
// The host decides whether the thing was really delivered, a guest only asks.
[Serializable] public class Favour{public int who,step,stage,mark,day;}          // stage 0 nothing agreed, 1 agreed, 2 message passed on
public sealed class Ask{
    public string who,need,title,effect,ask="",yes="",no="",wait="",give="",done="",there="";public int pay;
    public string Kind=>need.Split(' ')[0];
    public string Arg=>need.Contains(' ')?need.Split(' ')[1]:"";
    public int Many{get{var q=need.Split(' ');return int.TryParse(q[q.Length-1],out int n)?n:1;}}
}
public static partial class People {
    static Dictionary<string,List<Ask>> asks;
    static readonly List<Ask> nobody=new();
    static void LoadAsks(){
        asks=new();Ask a=null;
        foreach(var raw in Asks.Split('\n')){
            var l=raw.Trim();if(l=="")continue;
            if(l[0]=='@'){
                var f=l.Substring(1).Split('|').Select(q=>q.Trim()).ToArray();
                a=new Ask{who=f[0],need=f[1],pay=int.Parse(f[2]),effect=f[3],title=f[4]};
                if(!asks.TryGetValue(a.who,out var list))asks[a.who]=list=new();
                list.Add(a);continue;
            }
            int cut=l.IndexOf(':');string t=l.Substring(cut+1).Trim();
            switch(l.Substring(0,cut)){case "ask":a.ask=t;break;case "yes":a.yes=t;break;case "no":a.no=t;break;case "wait":a.wait=t;break;case "give":a.give=t;break;case "done":a.done=t;break;case "there":a.there=t;break;}
        }
    }
    public static List<Ask> AsksOf(string key){if(asks==null)LoadAsks();return asks.TryGetValue(key,out var l)?l:nobody;}
    public static IEnumerable<string> Askers{get{if(asks==null)LoadAsks();return asks.Keys;}}
    public static Persona ById(int id)=>All.FirstOrDefault(p=>p.id==id);
}
public partial class TownState {
    public List<Favour> favours=new List<Favour>();
    public int helped;
    public Favour Owed(int who)=>favours?.Find(q=>q.who==who);
    // What this person wants next, or null. After a favour they leave you alone until tomorrow.
    public Ask AskOf(Persona p){
        if(p==null)return null;
        var l=People.AsksOf(p.key);if(l.Count==0)return null;
        var r=Owed(p.id);if(r==null)return l[0];
        return r.step>=l.Count||r.stage==0&&r.step>0&&r.day==day?null:l[r.step];
    }
    public bool Agreed(Persona p){var r=p==null?null:Owed(p.id);return r!=null&&r.stage>0;}
    Find Brought(string type,Vector3 at)=>finds.Where(o=>!o.Watch&&Goods.list[o.kind].type==type&&(o.bag||o.cargo&&Near(truck,at,18))).OrderBy(o=>o.Price).FirstOrDefault();
    Heavy Hauled(int kind,Vector3 at)=>heavy.Find(h=>h.kind==kind&&(h.cargo?Near(truck,at,18):Near(h.pos,at,8)));
    int Tally(string what)=>what=="moves"?moves:what=="flips"?flips:nights;
    // Anything that changes hands is looked at again at the moment it does.
    public bool CanGive(Persona p,Vector3 at){
        var a=AskOf(p);var r=p==null?null:Owed(p.id);
        if(a==null||r==null||r.stage==0)return false;
        return a.Kind switch{
            "type"=>Brought(a.Arg,at)!=null,"haul"=>Hauled(int.Parse(a.Arg),at)!=null,"coffee"=>coffees>0,"cans"=>cans>=a.Many,"parts"=>parts>=a.Many,
            "bag"=>BagTotal>0,"talk"=>r.stage==2,"more"=>Tally(a.Arg)>=r.mark+a.Many,_=>false};
    }
    string FavourAct(string op,int id,Vector3 actor){
        if(!op.StartsWith("favour"))return null;
        favours??=new List<Favour>();
        var p=People.ById(id);var a=AskOf(p);var r=Owed(id);
        if(a==null)return "";
        if(op=="favour-yes"){
            if(r==null)favours.Add(r=new Favour{who=id});
            if(r.stage>0)return "";
            r.stage=1;r.day=day;r.mark=a.Kind=="more"?Tally(a.Arg):0;return "";
        }
        if(r==null||r.stage==0)return "";
        if(op=="favour-told"){if(a.Kind=="talk")r.stage=2;return "";}
        if(!CanGive(p,actor))return "Not yet";
        switch(a.Kind){
            case "type":finds.Remove(Brought(a.Arg,actor));break;
            case "haul":heavy.Remove(Hauled(int.Parse(a.Arg),actor));break;
            case "coffee":coffees--;break;case "cans":cans-=a.Many;break;case "parts":parts-=a.Many;break;
            case "bag":bags[Array.FindIndex(bags,b=>b>0)]--;break;
        }
        foreach(string e in a.effect.Split(' '))switch(e){
            case "mood+":Feel(id,1);break;case "mood++":Feel(id,2);break;case "rep":rep+=2;break;case "ammo":ammo+=6;break;
            case "smokes":smokes+=5;break;case "cigars":cigars+=3;break;case "papers":papers+=5;break;case "part":parts++;break;
        }
        r.step++;r.stage=0;r.day=day;helped++;
        Earn(a.pay,"Favor for "+p.name);
        return "Sold   /   +"+Goods.Cash(a.pay)+"   /   "+p.name+" owes you one";
    }
}

public partial class Harbor {
    bool favourAsked,reacting;
    // One word for the button that starts a chat, so nobody has to try everyone.
    string FavourTag()=>FavourTagOf(who);
    string FavourTagOf(Persona p)=>state.AskOf(p)==null||state.sold==0?"":state.CanGive(p,pos)?"ready":state.Agreed(p)?"":"favor";
    bool MessageFor(string key)=>state.favours!=null&&state.favours.Exists(r=>r.stage==1&&state.AskOf(People.ById(r.who)) is Ask a&&a.Kind=="talk"&&a.Arg==key);
    // Coming with a message for this person beats every greeting.
    string Delivery(){
        foreach(var r in state.favours??new List<Favour>()){
            if(r.stage!=1)continue;
            var from=People.ById(r.who);var a=state.AskOf(from);
            if(a!=null&&a.Kind=="talk"&&a.Arg==who.key){Request("favour-told",r.who);return a.there;}
        }
        return null;
    }
    // 0 nothing drawn or pressed, 1 something was pressed, 2 waiting for a yes or a no.
    int FavourChoice(){
        if(!Named(who))return 0;
        var a=state.AskOf(who);if(a==null){favourAsked=false;return 0;}
        if(favourAsked){
            if(Choice("I'm on it",Goods.Cash(a.pay))){favourAsked=false;Request("favour-yes",who.id);Speak(a.yes);chosenIdea="favour"+who.id;return 1;}
            if(Choice("Not my kind of thing")){favourAsked=false;Speak(a.no);return 1;}
            return 2;
        }
        if(!state.Agreed(who)){
            if(state.sold>0&&Choice("Need a hand with anything?")){favourAsked=true;reacting=false;Speak(a.ask);return 1;}
            return 0;
        }
        if(state.CanGive(who,pos)){
            if(Choice(a.give,"+"+Goods.Cash(a.pay))){Request("favour-give",who.id);Speak(a.done);return 1;}
        }else if(Choice("About that favor...")){Speak(a.wait);return 1;}
        return 0;
    }

    // ---------- saying something back ----------
    static readonly string[][] tones={
        new[]{"That sounds rough.","Good for you.","You're all right, you know that?","I'm on your side.","I'd have done the same.","Tell me more sometime."},
        new[]{"And you just admit that?","Is that legal?","Have you told a doctor?","I've heard better lies.","Should I be writing this down?","That explains the smell."},
        new[]{"Who's making money off that?","And what's that worth?","How do I get paid for that?","So who pays?","Any cash in it?","Sounds expensive."}};
    static readonly string[] toneKey={"re.kind","re.joke","re.cash"};
    static int Taste(string trait)=>trait is "stoner" or "nut" or "bored" or "busker" or "gossip" or "gym" or "tourist" or "night"?1:trait is "boss" or "excop" or "gambler"?2:0;
    readonly HashSet<string> warmed=new();
    void React(int id,int tone){
        reacting=false;Speak(Next(toneKey[tone]));
        // Hitting somebody's tone is worth a little, once a day.
        if(Taste(who.trait)==tone&&warmed.Add(state.day+" "+id)){Request("mood",id,V(1,0,0));PlayUi("coin",.5f,1.3f);}
    }

    // ---------- where they are ----------
    Resident ActorOf(Persona p){
        int i=Array.IndexOf(People.Clerks,p.key);if(i>=0)return city.clerks[i];
        i=Array.IndexOf(People.Neighbors,p.key);if(i>=0&&i<city.neighbors.Length)return city.neighbors[i];
        return p.key switch{"abe"=>city.pawnClerk,"silas"=>city.silas,"ranger"=>city.ranger,"marge"=>city.marge,_=>null};
    }
    void FavourIdeas(Action<string,float,string,string,string,string,string,Vector3> add){
        var s=state;Persona near=null;float best=170;
        foreach(string key in People.Askers){
            var p=People.Of(key);var a=s.AskOf(p);if(a==null)continue;
            var (place,at,here)=WhereIs(p.id);if(!here)continue;
            if(!s.Agreed(p)){float d=Distance(at);if(s.sold>0&&d<best){best=d;near=p;}continue;}
            string id="favour"+p.id,home=p.name+", "+place;
            if(s.CanGive(p,pos)||a.Kind!="type"&&s.CanGive(p,at)){add(id,83,"chat",cGrape,"Go back to "+p.name,"You have what they asked for. "+Goods.Cash(a.pay)+".",home,at);continue;}
            string how="",name=home;var go=at;
            switch(a.Kind){
                case "type":{
                    if(s.finds.Exists(o=>(o.bag||o.cargo)&&!o.Watch&&Goods.list[o.kind].type==a.Arg)){how="You have one. Bring it over, "+Goods.Cash(a.pay)+".";break;}
                    var f=s.finds.Where(o=>o.source>0&&o.source<=Bins.Length&&!o.Watch&&Goods.list[o.kind].type==a.Arg).OrderBy(o=>Distance(Bins[o.source-1])).FirstOrDefault();
                    var y=s.yardOffers?.FirstOrDefault(o=>o!=null&&o.kind!=8&&Goods.list[o.kind].type==a.Arg&&o.Available(s.hour));
                    if(f!=null){how="There is one in the "+BinNames[f.source-1].ToLowerInvariant()+" today.";name=BinNames[f.source-1];go=Bins[f.source-1];}
                    else if(y!=null){how=YardNames[y.Site]+" has one for "+Goods.Cash(y.Price(s.hour))+".";name=YardNames[y.Site];go=YardSites[y.Site];}
                    else how="None around today. Fresh finds every morning.";break;}
                case "haul":{int k=int.Parse(a.Arg);if(s.heavy.Exists(h=>h.kind==k)){how="You have one. Take it over, "+Goods.Cash(a.pay)+".";break;}bool fish=k>=Perch;how=fish?s.Has(6)?"Cast from the pier. "+Heavies[k].name+", fresh.":"You need a rod first. "+StoreNames[8]+" sells them.":"The woods past the camp are full of them.";
                    if(fish){name=s.Has(6)?"The pier":StoreNames[8];go=s.Has(6)?FishStall:Desks[8];}else{name="The woods";go=Dens[0];}break;}
                case "coffee":case "cans":{int k=a.Kind=="coffee"?0:1;var v=Vendors.Where(q=>q.kind==k).OrderBy(q=>Distance(q.at)).First();how=k==0?"The coffee machine takes "+Goods.Cash(DrinkCost[0])+".":"The machine has them for "+Goods.Cash(DrinkCost[1])+" each. You have "+s.cans+".";name=k==0?"Coffee machine":"Drinks machine";go=v.at;break;}
                case "parts":how="You have "+s.parts+" of "+a.Many+". Keller Auto Parts sells them.";name=StoreNames[1];go=Desks[1];break;
                case "bag":how="Grow one, pack one, keep one back.";name="Camper";go=Home;break;
                case "talk":{var q=WhereIs(People.Of(a.Arg).id);how=People.Of(a.Arg).name+" is at "+q.place+".";name=q.place;go=q.at;break;}
                case "more":if(a.Arg=="moves"){how="Take one in the Work app, press J.";name=Addresses[s.moveFrom].name;go=Addresses[s.moveFrom].at;}else{how="Buy a wreck, fix four things, bring it to the lot.";name="Wreck yard";go=WreckBays[1];}break;
            }
            add(id,s.helped==0?68:60,"chat",cGrape,a.title,how,name,go);
        }
        if(near!=null)add("ask"+near.id,s.helped==0?59:50,"chat",cGrape,"See what "+near.name+" needs","Favors pay better than the pawn shop, and people remember them.",near.name+", "+WhereIs(near.id).place,WhereIs(near.id).at);
    }
    // A mark over the head of anybody who wants something, close by only.
    void FavourMarks(){
        if(Event.current.type!=EventType.Repaint||page!=""||state.sold==0)return;
        foreach(string key in People.Askers){
            var p=People.Of(key);var a=ActorOf(p);
            if(!a||!a.gameObject.activeInHierarchy||(a.transform.position-pos).sqrMagnitude>520)continue;
            if(state.AskOf(p)==null)continue;
            bool ready=state.CanGive(p,pos),taken=state.Agreed(p);if(taken&&!ready)continue;
            var v=cam.WorldToViewportPoint(a.Crown+Vector3.up*.42f);if(v.z<1.2f||v.x<.02f||v.x>.98f||v.y<.06f||v.y>.94f)continue;
            float show=Clamp01((23-v.z)/3),size=Lerp(34,22,Clamp01(v.z/20)),x=v.x*1440,y=(1-v.y)*810+2.5f*Sin(Time.unscaledTime*3+p.id);
            Round(x-size/2-3,y-size/2-3,size+6,size+6,cLine,size/2+3,show);Round(x-size/2,y-size/2,size,size,ready?cLeaf:cSun,size/2,show);
            if(show<.5f)continue;
            if(ready)Glyph("check",x-size*.3f,y-size*.3f,size*.6f,cLine,cLeaf);else D(x-size/2,y-size/2-1,size,size,"!",RoundToInt(size*.72f),cLine,1);
        }
    }
}
