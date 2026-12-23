using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static Scenery;
using static TownState;
using static Goods;
using static UnityEngine.Mathf;

// PEOPLE owner. Conversations: who is speaking, what they have already said, what they remember.
// Lines live in Cast*.cs. Anything that changes money, mood or stock goes through PeopleAct on the host.
[Serializable] public class Regard{public int who,mood,day,done;}
public partial class TownState {
    public List<Regard> regards=new List<Regard>();
    // Named people have small fixed numbers, everyone else is known by the place they hold in the world.
    public Regard Know(int who){
        regards??=new List<Regard>();
        var r=regards.Find(q=>q.who==who);
        if(r==null)regards.Add(r=new Regard{who=who});
        return r;
    }
    public bool Met(int who)=>regards!=null&&regards.Exists(q=>q.who==who);
    public int Mood(int who){var r=regards?.Find(q=>q.who==who);return r==null?0:r.mood;}
    public void Feel(int who,int delta){var r=Know(who);r.mood=Mathf.Clamp(r.mood+delta,-3,3);}
    public bool Answered(int who,int scene){var r=regards?.Find(q=>q.who==who);return r!=null&&r.day==day&&(r.done&1<<scene)!=0;}
    // Friends of the house pay a tenth less, people who were knocked over charge a tenth more.
    public int ShelfPrice(int i){
        int m=Mood(People.Clerk(Stock[i].desk).id),cost=Stock[i].cost;
        return m>=2?Mathf.FloorToInt(cost*.9f):m<=-2?Mathf.CeilToInt(cost*1.1f):cost;
    }
    // Null for anything that is not about people, so the older rules keep handling it.
    string PeopleAct(string op,int id,Vector3 a,Vector3 at){
        switch(op){
            case "meet":Know(id);return "";
            case "mood":Feel(id,Mathf.Clamp(Mathf.RoundToInt(at.x),-2,1));return "";
            case "answer":return Answer(id/100,Mathf.RoundToInt(at.x),id/10%10,id%10);
        }
        return FavourAct(op,id,a)??Bargain(op,id,a,at)??Boutique(op,id,a,at);
    }
    // One question per person and day, so nobody can be milked for coffee.
    string Answer(int who,int cast,int scene,int pick){
        if(cast<0||cast>=People.All.Count)return "";
        var p=People.All[cast];
        if(scene>=p.scenes.Count||pick>=p.scenes[scene].answers.Count||Answered(who,scene))return "";
        var r=Know(who);
        if(r.day!=day){r.day=day;r.done=0;}
        r.done|=1<<scene;
        string note="";
        foreach(string e in p.scenes[scene].answers[pick].effect.Split(' '))switch(e){
            case "mood++":Feel(who,2);break;case "mood+":Feel(who,1);break;case "mood-":Feel(who,-1);break;case "mood--":Feel(who,-2);break;
            case "rep":rep++;break;
            case "cool":heat=Mathf.Max(0,heat-12);note="Heat went down a little";break;
            case "hot":heat=Mathf.Min(100,heat+8);break;
            case "coffee":awake=Mathf.Max(0,awake-2);note="Free coffee   /   Two hours less tired";break;
            case "smokes":smokes+=5;note="Got five cigarettes";break;
            case "papers":papers+=5;note="Got five rolling papers";break;
            case "ammo":ammo+=6;note="Got six rounds";break;
            case "part":parts++;note="Got one repair part";break;
            case "joint":joints++;note="Got a joint";break;
            case "bag":int s=Array.FindIndex(bags,b=>b>0);if(s>=0){bags[s]--;Feel(who,1);note="One bag less, one friend more";}break;
            case "cash5":Earn(5,p.name);note="Paid   /   +$5";break;
            case "cash20":Earn(20,p.name);note="Paid   /   +$20";break;
            case "pay5":if(!Pay(5,p.name))return "Need $5";note="$5 lighter";break;
            case "pay10":if(!Pay(10,p.name))return "Need $10";note="$10 lighter";break;
            case "bet5":case "bet10":case "bet20":{
                int n=int.Parse(e.Substring(3));
                if(wallet<n)return "Need "+Cash(n)+" to bet";
                bool win=UnityEngine.Random.value<.48f;
                if(win)Earn(n,"Street bet");else Pay(n,"Street bet");
                note=win?"You won the bet   /   +"+Cash(n):"You lost the bet   /   -"+Cash(n);break;
            }
        }
        return note;
    }
}

public partial class Harbor {
    // ---------- who is who ----------
    // Codes: 490 Silas, 491 ranger, 492 Marge, 500+ officers, 600+ posted people, 700+ neighbours, 800+ customers, 1000+ walkers.
    Resident Someone(int code){
        if(code>=1000)return code-1000<city.people.Count?city.people[code-1000].GetComponent<Resident>():null;
        if(code>=800&&code<900)return city.Buyer(code-800);
        if(code>=700&&code<800)return code-700<6?city.neighbors[code-700]:null;
        if(code>=600&&code<700)return city.Staff(code-600);
        if(code==490)return city.silas;
        if(code==491)return city.ranger;
        if(code==492)return city.marge;
        if(code>=500&&code<502)return officers[code-500].actor;
        return null;
    }
    Persona PersonaOf(int code){
        if(code==490)return People.Of("silas");
        if(code==491)return People.Of("ranger");
        if(code==492)return People.Of("marge");
        if(code>=500&&code<600)return People.Of(code%2==0?"boyd":"tran");
        if(code==Owner)return People.Of(People.TraitName(Seed(4000+state.callWho*37)));
        if(code>=800&&code<900){var o=state.orders.Find(q=>q.spot==code-800);return People.Of(People.Regulars[o==null?0:o.who]);}
        if(code>=700&&code<800)return People.Of(People.Neighbors[(code-700)%6]);
        if(code>=600&&code<700){
            var w=city.Staff(code-600);
            int desk=Array.IndexOf(city.clerks,w);
            if(desk>=0)return People.Clerk(desk);
            if(w&&w==city.pawnClerk)return People.Of("abe");
            if(w&&w==city.silas)return People.Of("silas");
            if(w&&w==city.ranger)return People.Of("ranger");
            if(w&&w==city.marge)return People.Of("marge");
            int near=Array.IndexOf(city.neighbors,w);
            if(near>=0)return People.Of(People.Neighbors[near]);
        }
        return People.Of(People.TraitName(Seed(code)));
    }
    static int Seed(int code)=>code>=1000?code-1000:code-500;
    static bool Named(Persona p)=>p.id<100;
    static int MemoryOf(Persona p,int code)=>Named(p)?p.id:code;
    string PersonName(int code){if(code==Owner)return StrandedOf(state).name;var p=PersonaOf(code);return Named(p)?p.name:People.Name(Seed(code));}
    int DeskCode(int desk)=>600+city.StaffIndex(city.clerks[desk]);

    // ---------- an open conversation ----------
    Persona who;
    bool brought;                       // they just heard a message you carried, nothing may talk over it
    int whoCode=-1,talkFrame=-1,sceneAt=-1,chatMode,askCount;
    string quote="";
    (string text,string name,Vector3 at) rumour;
    readonly Dictionary<string,int> deck=new();
    readonly HashSet<string> greeted=new();
    readonly Dictionary<int,float> lastSeen=new();
    Resident talker;
    bool InTalk=>page=="chat"||page=="store"||page=="neighbor"||page=="haggle"||page=="creator"&&fitting;

    public void TalkTo(int code){focusedLocal=code>=1000?code-1000:-1;selected=code;ScreenPage("chat");}
    // Called while a page with a person on it is drawn. Greets once each time it opens.
    void Meet(int code){
        if(talkFrame==openedFrame&&whoCode==code)return;
        bool back=whoCode==code&&keepTalk;keepTalk=false;
        talkFrame=openedFrame;
        if(back){chatMode=0;return;}
        whoCode=code;who=PersonaOf(code);sceneAt=-1;chatMode=0;favourAsked=reacting=false;askCount=0;rumour=default;
        talker=Someone(code);
        int id=MemoryOf(who,code);
        if(!state.Met(id))Request("meet",id);
        string message=Delivery();brought=message!=null;
        Speak(message??(who.key=="marge"&&state.FishNear(pos).Count>0?Next(Catch()):Greeting(id)));
        lastSeen[id]=Time.unscaledTime;
    }
    // The most remarkable thing about right now that this person has not mentioned today.
    string Greeting(int id){
        int m=state.Mood(id);float h=state.hour;var t=state.Happening;
        var why=new List<string>();
        if(m<=-2)why.Add("sore");
        if(ShownTool>0&&ShownTool<4)why.Add("armed");
        if(state.HeldBy(ownId)!=null)why.Add("load");
        if(Time.time<highUntil)why.Add("smoky");
        if(state.heat>45)why.Add("hot");
        if(t!=Trouble.None)why.Add(t switch{Trouble.PowerCut=>"dark",Trouble.Storm=>"storm",Trouble.LostFreight=>"crate",Trouble.Collector=>"collector",Trouble.Bear=>"bear",_=>"meet"});
        if(state.awake>=Tired)why.Add("tired");
        if(lastSeen.TryGetValue(id,out float seen)&&Time.unscaledTime-seen<240)why.Add("again");
        if(m>=2)why.Add("fond");
        if(state.wallet>=2500)why.Add("rich");
        if(state.wallet<15)why.Add("broke");
        if(h>=6&&h<10)why.Add("am");
        if(h>=17&&h<20)why.Add("eve");
        if(h>=20||h<6)why.Add("night");
        foreach(string w in why)if(who.On(w).Count>0&&greeted.Add(state.day+" "+id+" "+w))return Next(w);
        return Next("hi");
    }
    // Every topic is a shuffled deck: nothing comes back until all of it has been said. People who share
    // a temperament share the deck, so two drunks on two corners never tell the same story.
    string Next(string topic){
        // Named people borrow from their temperament, and everyone borrows from ordinary folk.
        var from=who;var l=from.On(topic);
        if(l.Count==0&&Named(who)){from=People.Of(who.trait);l=from.On(topic);}
        if(l.Count==0){from=People.Of("normal");l=from.On(topic);}
        if(l.Count==0)return topic=="talk"?"...":Next("talk");
        string key="pb.deck."+from.key+"."+topic;
        if(!deck.TryGetValue(key,out int n))deck[key]=n=testing?0:PlayerPrefs.GetInt(key,People.Mix(from.id,topic.Length,97)*l.Count);
        deck[key]=n+1;if(!testing)PlayerPrefs.SetInt(key,n+1);
        return Filled(Shuffled(l,n));
    }
    static string Shuffled(List<string> l,int n){
        int c=l.Count;if(c==1)return l[0];
        // A stride that shares no factor with the length visits every line once per round.
        int step=1+People.Mix(c,n/c,c-1);
        while(Gcd(step,c)!=1||c>2&&step==c-1)step=step%(c-1)+1;
        return l[(n%c*step+n/c)%c];
    }
    static int Gcd(int a,int b)=>b==0?a:Gcd(b,a%b);
    string Filled(string s)=>People.Fill(s,Named(who)?who.id:Seed(whoCode),myName);
    void Speak(string line){
        quote=line;typedText="";speakUntil=Time.unscaledTime+1+line.Length*.05f;
        if(talker){
            var g=Gestures(who.trait);
            city.speaking=talker;city.speakAs=g[askCount++%g.Length];
            Babble(talker.transform.position+Vector3.up*1.6f,Named(who)?who.id*31:Seed(whoCode),line,who.trait);
        }
    }
    static readonly Dictionary<string,Motion[]> gestures=new(){
        ["drunk"]=new[]{Motion.Dance,Motion.Talk,Motion.No},["stoner"]=new[]{Motion.Nod,Motion.Talk},["boss"]=new[]{Motion.Talk,Motion.Fold},["nut"]=new[]{Motion.No,Motion.Talk,Motion.Reach},
        ["bored"]=new[]{Motion.Fold,Motion.Talk},["busker"]=new[]{Motion.Dance,Motion.Talk},["gym"]=new[]{Motion.Reach,Motion.Talk,Motion.Nod},["excop"]=new[]{Motion.No,Motion.Talk,Motion.Fold},
        ["romantic"]=new[]{Motion.Reach,Motion.Talk},["night"]=new[]{Motion.No,Motion.Talk}};
    static readonly Motion[] plain={Motion.Talk,Motion.Nod,Motion.Talk};
    static Motion[] Gestures(string trait)=>gestures.TryGetValue(trait,out var g)?g:plain;

    // ---------- rumours are true: each one points at something in today's town ----------
    (string text,string name,Vector3 at) Rumour(){
        var l=new List<(string,string,Vector3)>();
        if(state.Happening==Trouble.LostFreight)l.Add(("A crate came off a truck and nobody's picked it up yet.","Lost crate",state.troubleAt));
        if(state.Happening==Trouble.Bear)l.Add(("The ranger's paying $400 to get that bear out of the park.",GreenNames[0],state.troubleAt));
        if(state.Happening==Trouble.Collector)l.Add(("That collector pays double for one kind of thing. It's in the news.",Names.Pawn,Pawn));
        if(state.Happening==Trouble.CarMeet)l.Add(("Keller Motors pays a third more for restored cars tonight.","Keller Motors",Desks[11]));
        l.Add((Names.Pawn+" wants a "+Title(new Find{kind=state.job})+" and pays "+Cash(state.Reward)+" for it.",Names.Pawn,Pawn));
        var w=state.wrecks.Where(q=>q.state==0).OrderBy(Asking).FirstOrDefault();
        if(w!=null)l.Add(("There's a "+TownState.Cars[w.model].name+" rusting out by the yard for "+Cash(Asking(w))+".","Wreck yard",w.pos));
        var best=state.finds.Where(f=>f.source>0&&f.source<=Bins.Length&&!f.Watch).GroupBy(f=>f.source).OrderByDescending(g=>g.Sum(f=>f.Price)).FirstOrDefault();
        if(best!=null)l.Add(("Somebody left good stuff at the "+BinNames[best.Key-1].ToLowerInvariant()+". About "+Cash(best.Sum(f=>f.Price)/10*10)+" worth.",BinNames[best.Key-1],Bins[best.Key-1]));
        var watch=state.finds.Find(f=>f.Watch&&f.source>0&&f.source<=Bins.Length);
        if(watch!=null)l.Add(("Someone threw a gold watch in with the "+BinNames[watch.source-1].ToLowerInvariant()+". Could be fake.",BinNames[watch.source-1],Bins[watch.source-1]));
        if(state.move==0&&state.movePay>0)l.Add(("There's a family on "+Addresses[state.moveFrom].name+" who need furniture moved. Pays about "+Cash(state.movePay)+" a piece.",Addresses[state.moveFrom].name,Addresses[state.moveFrom].at));
        for(int i=0;i<Ventures.Length;i++)if(state.Venture(i).level==0){l.Add(("The "+Ventures[i].name+" is looking for an owner. "+Cash(state.VenturePrice(i))+".",Ventures[i].name,Ventures[i].at));break;}
        l.AddRange(YardRumours());
        int n=rumourCount++;
        return l[(state.day*3+n)%l.Count];
    }
    int rumourCount;
    IEnumerable<(string,string,Vector3)> YardRumours(){
        for(int i=0;i<YardSites.Length;i++)if(state.hour>=YardOpen(i)-2&&state.hour<YardClose(i)-.5f&&state.yardOffers.Skip(i*3).Take(3).Any(o=>o.Available(Max(state.hour,YardOpen(i)))))
            yield return (YardNames[i]+(state.hour<YardOpen(i)?" opens later today. ":" is still on. ")+YardHours(i)+", and they do bargain.",YardNames[i],YardSites[i]);
    }
    static readonly string[] openers={"What's new?","How's life?","You alright?","Long day?","Anything on your mind?","Tell me something."};

    // Shared by the street and the counters. Room is how many answers still fit on the screen.
    // Returns true when the player ended the conversation.
    bool TalkChoices(string leave="See you around"){
        int id=MemoryOf(who,whoCode);
        if(sceneAt>=0){
            var e=who.scenes[sceneAt];int scene=sceneAt;
            for(int i=0;i<e.answers.Count;i++)if(Choice(Filled(e.answers[i].say))){
                sceneAt=-1;Speak(Filled(e.answers[i].reply));
                if(e.answers[i].effect!="")Request("answer",id*100+scene*10+i,V(IndexOf(who),0,0));
                if(e.answers[i].effect.Contains("slap"))Slapped();
                return false;
            }
            return false;
        }
        if(reacting){
            for(int k=0;k<3;k++)if(Choice(tones[k][(id+askCount+k)%tones[k].Length])){React(id,k);return false;}
            return Choice(leave,"",true,KeyCode.E);
        }
        int favour=FavourChoice();if(favour>0)return false;
        if(Choice(openers[(id+askCount)%openers.Length],"",true,KeyCode.T)){
            rumour=default;
            int scene=Enumerable.Range(0,who.scenes.Count).Select(k=>(k+state.day)%who.scenes.Count).FirstOrDefault(k=>!state.Answered(id,k)&&!pondered.Contains(state.day+" "+who.key+k));
            bool fresh=who.scenes.Count>0&&!state.Answered(id,scene)&&!pondered.Contains(state.day+" "+who.key+scene);
            if(fresh&&askCount%2==1){pondered.Add(state.day+" "+who.key+scene);sceneAt=scene;Speak(Filled(who.scenes[scene].ask));}
            else{Speak(Next("talk"));reacting=true;}
            return false;
        }
        if(rumour.name!=null){if(Choice("Mark it on my map")){var r=rumour;Track(r.name,r.at);return true;}}
        else if(choiceCount<3&&Choice("Heard anything useful?")){
            if(state.Mood(id)<=-2){Speak(Next("sore"));return false;}
            rumour=Rumour();Speak(Next("tip").Replace("{0}",rumour.text));return false;
        }
        return Choice(leave,"",true,KeyCode.E);
    }
    readonly HashSet<string> pondered=new();
    static int IndexOf(Persona p){for(int i=0;i<People.All.Count;i++)if(People.All[i]==p)return i;return 0;}
    void Slapped(){
        var from=talker?talker.transform.position:pos+Vector3.forward;
        PlayAt("slap",pos+Vector3.up*1.5f);
        var away=pos-from;away.y=0;ScreenPage("");
        Topple(ownId,away.normalized*3+Vector3.up*2,1.6f);
    }
    void Chat(){
        Meet(selected);
        int id=MemoryOf(who,whoCode);
        Dialogue(PersonName(whoCode),Named(who)?who.role:Borough.Area(pos),quote);
        if(whoCode>=1000&&sceneAt<0&&state.BagTotal>0&&!pitched.Contains(state.day*10000+whoCode)&&chatMode==0){
            int s=Array.FindIndex(state.bags,b=>b>0);
            if(Choice("Want to buy a bag?","about "+Cash(state.StreetPrice(s)))){pitched.Add(state.day*10000+whoCode);Pitch(s);return;}
        }
        if(who.key=="abe"&&sceneAt<0&&!favourAsked&&!reacting&&Choice("Let's trade")){ScreenPage("pawn");return;}
        if(who.key=="marge"&&sceneAt<0&&!favourAsked&&!reacting&&!state.CanGive(who,pos)){
            var lot=state.FishNear(pos);
            if(lot.Count>0){if(Choice(lot.Count==1?"Sell the fish":"Sell "+lot.Count+" fish",Cash(lot.Sum(state.FishValue)),true,KeyCode.E)){Request("fishsell");return;}}
            else if(Choice("What do you pay?")){Speak(FishPrices());return;}
        }
        if(TalkChoices()){Farewell();}
    }
    // What she says first depends on what is lying in front of her.
    string Catch(){
        var lot=state.FishNear(pos);
        if(state.FishDemand<.86f)return "fish.slow";
        if(lot.Exists(h=>h.kind==Moonjaw))return "fish.moon";
        if(lot.Count>=4)return "fish.many";
        return lot.Exists(h=>h.kind==Catfish)?"fish.catfish":lot.Exists(h=>h.kind==Pike)?"fish.pike":"fish.perch";
    }
    string FishPrices()=>"Perch, "+Cash(Heavies[Perch].value)+". Pike, "+Cash(Heavies[Pike].value)+". Catfish, "+Cash(Heavies[Catfish].value)+". A moonjaw is "+Cash(Heavies[Moonjaw].value)+", and you'll have earned it. "
        +(state.FishDemand<1?"I've had plenty today, so it's "+RoundToInt(state.FishDemand*100)+" percent of that.":state.landed==0?"The lake's behind you. It's the wet one.":"Dents come off the price.");
    readonly HashSet<int> pitched=new();
    // Some people should never be pondered. The rest decide by the same rules as an offer made in passing.
    void Pitch(int strain){
        if(who.trait=="excop"){Speak(Next("sale.never"));Remember(whoCode,-1);return;}
        Speak(Next("sale"));
        Request("offer",(whoCode-1000)*100+strain*10,pos);
    }
    void Farewell(){
        var line=Next("bye");int code=whoCode;
        if(page!="")ScreenPage("");
        Bark(code,line,3.2f,false);
    }
    // Core calls this when somebody was hit, helped or robbed. Hits are -1 or -2, favours +1.
    public void Remember(int code,int delta){
        if(code<490||code>=900&&code<1000)return;
        Request("mood",MemoryOf(PersonaOf(code),code),V(delta,0,0));
    }
    // Every message that reaches the screen passes here, so a page can react to what the host decided.
    void Heard(string msg){
        if(msg.StartsWith("You won the bet"))Speak(Next("lose"));
        else if(msg.StartsWith("You lost the bet"))Speak(Next("win"));
        else if(page=="chat"&&who?.key=="marge"&&msg.StartsWith("Sold"))Speak(Next("sold.fish"));
        else if(page=="store"&&selected<Desks.Length){
            if(msg.StartsWith("Bought")||msg.StartsWith("It's yours")||msg.StartsWith("Sold")&&selected==11)Speak(who.On("sold."+soldKey).Count>0?Next("sold."+soldKey):Next("sold"));
            else if(msg.StartsWith("Need $"))Speak(Next("poor"));
        }
        WardrobeHeard(msg);HaggleHeard(msg);
    }
    string soldKey="";

    // ---------- speech bubbles ----------
    sealed class Bubble{public int code;public string text;public float from,until;}
    readonly List<Bubble> bubbles=new();
    float nextPass;
    public void Bark(int code,string text)=>Bark(code,text,2.8f,true);
    void Bark(int code,string text,float seconds,bool voice,float wait=0){
        if(string.IsNullOrEmpty(text))return;
        bubbles.RemoveAll(b=>b.code==code);
        while(bubbles.Count>=6)bubbles.RemoveAt(0);
        var b=new Bubble{code=code,text=text,from=Time.time+wait,until=Time.time+wait+seconds+text.Length*.02f};
        bubbles.Add(b);
        if(voice&&wait<=0){var a=Someone(code);var p=PersonaOf(code);if(a)Babble(a.transform.position+Vector3.up*1.6f,Named(p)?p.id*31:Seed(code),text,p.trait);}
    }
    readonly Dictionary<string,float> lastReact=new();
    // kind: shot, carry, down, couch, horn, bump. A few people close by say something, one after another.
    public void CrowdReact(string kind,Vector3 at){
        if(city==null||lastReact.TryGetValue(kind,out float last)&&Time.time-last<(kind=="shot"?2.5f:kind=="bump"?1.6f:5))return;
        lastReact[kind]=Time.time;
        var near=new List<(float d,int code)>();
        void Add(Resident a,int code){if(a&&a.gameObject.activeInHierarchy&&!a.Down){float d=(a.transform.position-at).magnitude;if(d<(kind=="shot"?30:kind=="bump"?2.4f:14)&&(a.transform.position-pos).magnitude<34)near.Add((d,code));}}
        for(int i=0;i<city.people.Count;i++)Add(city.people[i].GetComponent<Resident>(),1000+i);
        for(int i=0;i<city.StaffCount;i++)Add(city.Staff(i),600+i);
        int n=0;
        foreach(var (d,code) in near.OrderBy(q=>q.d).Take(kind=="bump"?1:3)){
            var keep=who;int keepCode=whoCode;who=PersonaOf(code);whoCode=code;
            string line=Next("bark."+kind);
            who=keep;whoCode=keepCode;
            Bark(code,line,2.4f,n==0,n++*.7f);
        }
    }
    // Things worth staring at that nobody has to report: furniture on the move, a friend over a shoulder, a player on the ground.
    float nextSight;readonly Dictionary<int,Vector3> dragged=new();
    void Sights(){
        if(Time.time<nextSight)return;
        nextSight=Time.time+.6f;
        foreach(var h in state.heavy){
            if(h.kind!=1||h.cargo||h.a<0&&h.b<0){dragged.Remove(h.id);continue;}
            if(dragged.TryGetValue(h.id,out var was)&&(h.pos-was).sqrMagnitude>.16f)CrowdReact("couch",h.pos);
            dragged[h.id]=h.pos;
        }
        foreach(var pair in piggyback){var a=Avatar(pair.Value);CrowdReact("carry",a&&pair.Value!=ownId?a.transform.position:pos);break;}
        if(selfDown&&Time.time-downSince>.9f&&Time.time-downSince<6)CrowdReact("down",pos);
    }
    void Passing(){
        if(Time.time<nextPass||Driving)return;
        nextPass=Time.time+UnityEngine.Random.Range(9f,17f);
        for(int i=0;i<city.people.Count;i++){
            var t=city.people[i];
            if(!t.gameObject.activeSelf||(t.position-pos).sqrMagnitude>36||Vector3.Dot(cam.transform.forward,(t.position-pos).normalized)<.55f)continue;
            var keep=who;int keepCode=whoCode;who=PersonaOf(1000+i);whoCode=1000+i;
            string line=Next("bark.pass");who=keep;whoCode=keepCode;
            Bark(1000+i,line);return;
        }
    }
    void Bubbles(){
        if(Event.current.type!=EventType.Repaint)return;
        foreach(var b in bubbles){
            if(Time.time<b.from||Time.time>b.until)continue;
            var a=Someone(b.code);
            if(!a||!a.gameObject.activeInHierarchy)continue;
            var head=a.transform.position+Vector3.up*2.06f*a.transform.localScale.y;
            var v=cam.WorldToViewportPoint(head);
            if(v.z<.4f||v.z>38||v.x<-.05f||v.x>1.05f)continue;
            float pop=SmoothStep(0,1,(Time.time-b.from)*7)*SmoothStep(0,1,(b.until-Time.time)*6);
            int size=v.z<9?16:14;
            string s=b.text;
            var lines=Wrapped(s,size,250);
            float w=lines.Max(q=>Wd(q,size,roundFont))+28,h=lines.Count*(size+5)+16;
            float x=Clamp(v.x*1440-w/2,12,1428-w),y=Clamp((1-v.y)*810-h-14,84,640)+6*(1-pop);
            float tip=Clamp(v.x*1440,x+18,x+w-18);
            var keep=Tilt(45,tip,y+h);Round(tip-8,y+h-8,16,16,cLine,2,pop);GUI.matrix=keep;
            Round(x-3,y-3,w+6,h+6,cLine,14,pop);Round(x,y,w,h,cPaper,11,pop);
            keep=Tilt(45,tip,y+h-4);Round(tip-6,y+h-10,12,12,cPaper,1,pop);GUI.matrix=keep;
            if(pop>.5f)for(int i=0;i<lines.Count;i++)Txt(x,y+7+i*(size+5),w,size+6,lines[i],size,cLine,roundFont,1,false);
        }
    }
    List<string> Wrapped(string s,int size,float max){
        var l=new List<string>();string line="";
        foreach(string w in s.Split(' ')){
            string t=line==""?w:line+" "+w;
            if(Wd(t,size,roundFont)>max&&line!=""){l.Add(line);line=w;}else line=t;
        }
        l.Add(line);return l;
    }

    // ---------- once a frame ----------
    void PeopleTick(){
        city.Photograph();
        if(!InTalk&&city.speaking){city.speaking=null;HushBabble();}
        // Out of words: they stand, breathe and shift about until you answer.
        if(city.speaking&&Time.unscaledTime>speakUntil)city.speakAs=Repeat(Time.time,7.5f)<1.6f?Motion.Nod:Motion.Idle;
        bubbles.RemoveAll(b=>Time.time>b.until);
        if(page==""){Passing();Sights();}
        CreatorTick();
    }
}
public partial class Scenery {
    public readonly Resident[] clerks=new Resident[12];
    public Resident pawnClerk,silas,ranger,marge,speaking;
    public int StaffCount=>workers.Count;
    public Resident Staff(int i)=>i>=0&&i<workers.Count?workers[i].actor:null;
    public int StaffIndex(Resident a)=>workers.FindIndex(w=>w.actor==a);
    public Resident Buyer(int spot)=>customers.TryGetValue(spot,out var r)?r:null;
    public Motion speakAs=Motion.Talk;
    // The person in the conversation stops working, turns round and uses their hands.
    void Converse(Resident a,Vector3 viewer,float dt,bool seated=false){
        var d=viewer-a.transform.position;d.y=0;
        if(!seated&&d.sqrMagnitude>.01f)a.transform.rotation=Quaternion.RotateTowards(a.transform.rotation,Quaternion.LookRotation(d),dt*300);
        a.Play(seated?Motion.SitTalk:speakAs);a.Look(seated?DeltaAngle(a.transform.eulerAngles.y,Atan2(d.x,d.z)*Rad2Deg):0);
    }
}
